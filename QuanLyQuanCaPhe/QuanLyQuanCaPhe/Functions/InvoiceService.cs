using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;
using QuanLyQuanCaPhe.Data;

namespace QuanLyQuanCaPhe.Functions
{
    // Lớp xử lý nghiệp vụ thanh toán và tra cứu hóa đơn (do Quỳnh Anh phụ trách)
    public static class InvoiceService
    {
        // Lấy danh sách các bàn / phiếu gọi món đang mở để chọn nhanh trên màn hình thanh toán
        public static DataTable LayDanhSachPhieuDangMo()
        {
            string sql = @"SELECT p.MaPhieu, p.MaBan, b.TenBan,
                                  (b.TenBan + N' (' + p.MaPhieu + N')') AS HienThi
                           FROM dbo.PhieuGoiMon p
                           INNER JOIN dbo.Ban b ON p.MaBan = b.MaBan
                           WHERE p.TrangThaiPhieu = 'DANG_MO'
                           ORDER BY b.MaBan, p.MaPhieu";

            return DatabaseHelper.GetData(sql);
        }

        // Lấy thông tin phiếu gọi món và trạng thái hóa đơn hiện tại (nếu có)
        public static DataRow LayThongTinThanhToan(string maPhieu)
        {
            string sql = @"SELECT p.MaPhieu, p.ThoiGianLap, p.TrangThaiPhieu, p.MaBan, b.TenBan,
                                  nv.HoTen AS TenNhanVienLap,
                                  hd.MaHoaDon, hd.TrangThaiThanhToan, hd.PhuongThucThanhToan, hd.ThoiGianThanhToan
                           FROM dbo.PhieuGoiMon p
                           INNER JOIN dbo.Ban b ON p.MaBan = b.MaBan
                           INNER JOIN dbo.NhanVien nv ON p.MaNhanVien = nv.MaNhanVien
                           LEFT JOIN dbo.HoaDon hd ON hd.MaPhieu = p.MaPhieu
                           WHERE p.MaPhieu = @MaPhieu";

            DataTable dt = DatabaseHelper.GetData(sql, new SqlParameter("@MaPhieu", maPhieu));
            if (dt.Rows.Count == 0)
                return null;

            return dt.Rows[0];
        }

        // Lấy danh sách món trong phiếu để kiểm tra và hiển thị trước khi thanh toán
        public static DataTable LayChiTietThanhToan(string maPhieu)
        {
            string sql = @"SELECT ct.MaMon,
                                  m.TenMon,
                                  ct.LanGoi,
                                  ct.SoLuong,
                                  ct.DonGia,
                                  (ct.SoLuong * ct.DonGia) AS ThanhTien,
                                  CASE ct.TrangThaiCheBien
                                      WHEN 'DA_CHE_BIEN' THEN N'Đã chế biến'
                                      WHEN 'CHO_CHE_BIEN' THEN N'Chờ chế biến'
                                      WHEN 'HUY_TRUOC_CHE_BIEN' THEN N'Hủy trước CB'
                                      ELSE N'Hủy sau CB'
                                  END AS TrangThaiText,
                                  ct.TrangThaiCheBien
                           FROM dbo.ChiTietMon ct
                           INNER JOIN dbo.Mon m ON ct.MaMon = m.MaMon
                           WHERE ct.MaPhieu = @MaPhieu
                             AND ct.TrangThaiCheBien IN ('CHO_CHE_BIEN', 'DA_CHE_BIEN')
                           ORDER BY ct.LanGoi, m.TenMon";

            return DatabaseHelper.GetData(sql, new SqlParameter("@MaPhieu", maPhieu));
        }

        // Sinh mã hóa đơn mới nối tiếp dạng HD029, HD030...
        private static string TaoMaHoaDonMoi(SqlConnection conn, SqlTransaction trans)
        {
            SqlCommand cmd = new SqlCommand(
                "SELECT MaHoaDon FROM dbo.HoaDon WITH (HOLDLOCK) WHERE MaHoaDon LIKE 'HD%'",
                conn, trans);

            DataTable dt = new DataTable();
            using (SqlDataReader rd = cmd.ExecuteReader())
            {
                dt.Load(rd);
            }

            int max = 0;
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                string ma = dt.Rows[i]["MaHoaDon"].ToString();
                if (ma.Length > 2)
                {
                    int so;
                    if (int.TryParse(ma.Substring(2), out so) && so > max)
                        max = so;
                }
            }

            return "HD" + (max + 1).ToString("D3");
        }

        // Xác nhận thanh toán cho phiếu gọi món, lập/cập nhật HoaDon và trả bàn về Trống
        public static string XacNhanThanhToan(string maPhieu, string phuongThuc, string maNhanVien)
        {
            if (AuthorizationService.HasPermission(Permission.PayInvoices) == false)
                throw new Exception("Bạn không có quyền thanh toán hóa đơn.");

            if (string.IsNullOrWhiteSpace(maPhieu))
                throw new Exception("Chưa xác định phiếu gọi món cần thanh toán.");

            if (phuongThuc != "TIEN_MAT" && phuongThuc != "CHUYEN_KHOAN" && phuongThuc != "THE")
                throw new Exception("Vui lòng chọn phương thức thanh toán hợp lệ.");

            ShiftInfo caHienTai = ShiftService.GetCurrentShift();
            if (caHienTai == null)
                throw new Exception("Chưa có ca làm việc nào đang mở! Hãy mở ca trước khi thanh toán.");

            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                SqlTransaction trans = conn.BeginTransaction();
                try
                {
                    // Kiểm tra phiếu gọi món còn đang mở hay không
                    SqlCommand cmdPhieu = new SqlCommand(
                        "SELECT TrangThaiPhieu, MaBan FROM dbo.PhieuGoiMon WHERE MaPhieu = @MaPhieu",
                        conn, trans);
                    cmdPhieu.Parameters.AddWithValue("@MaPhieu", maPhieu);

                    DataTable dtPhieu = new DataTable();
                    using (SqlDataReader rd = cmdPhieu.ExecuteReader())
                    {
                        dtPhieu.Load(rd);
                    }

                    if (dtPhieu.Rows.Count == 0)
                        throw new Exception("Không tìm thấy phiếu gọi món này.");

                    if (dtPhieu.Rows[0]["TrangThaiPhieu"].ToString() != "DANG_MO")
                        throw new Exception("Phiếu gọi món này đã thanh toán hoặc đã bị hủy.");

                    string maBan = dtPhieu.Rows[0]["MaBan"].ToString();

                    // Kiểm tra xem còn món đang chờ chế biến không
                    SqlCommand cmdCho = new SqlCommand(
                        "SELECT COUNT(*) FROM dbo.ChiTietMon WHERE MaPhieu = @MaPhieu AND TrangThaiCheBien = 'CHO_CHE_BIEN'",
                        conn, trans);
                    cmdCho.Parameters.AddWithValue("@MaPhieu", maPhieu);
                    int soMonCho = Convert.ToInt32(cmdCho.ExecuteScalar());
                    if (soMonCho > 0)
                        throw new Exception("Phiếu vẫn còn món 'Chờ chế biến'. Hãy xác nhận chế biến hoặc hủy món chờ trước khi thanh toán.");

                    // Tính tổng tiền các món đã chế biến
                    SqlCommand cmdTong = new SqlCommand(
                        "SELECT ISNULL(SUM(SoLuong * DonGia), 0) FROM dbo.ChiTietMon WHERE MaPhieu = @MaPhieu AND TrangThaiCheBien = 'DA_CHE_BIEN'",
                        conn, trans);
                    cmdTong.Parameters.AddWithValue("@MaPhieu", maPhieu);
                    decimal tongTien = Convert.ToDecimal(cmdTong.ExecuteScalar());

                    if (tongTien <= 0)
                        throw new Exception("Phiếu chưa có món nào đã chế biến để thanh toán.");

                    // Kiểm tra xem phiếu đã có dòng HoaDon nào chưa
                    SqlCommand cmdTimHD = new SqlCommand(
                        "SELECT MaHoaDon, TrangThaiThanhToan FROM dbo.HoaDon WHERE MaPhieu = @MaPhieu",
                        conn, trans);
                    cmdTimHD.Parameters.AddWithValue("@MaPhieu", maPhieu);

                    DataTable dtHD = new DataTable();
                    using (SqlDataReader rd = cmdTimHD.ExecuteReader())
                    {
                        dtHD.Load(rd);
                    }

                    string maHoaDon = "";
                    if (dtHD.Rows.Count > 0)
                    {
                        string ttHD = dtHD.Rows[0]["TrangThaiThanhToan"].ToString();
                        if (ttHD == "DA_THANH_TOAN")
                            throw new Exception("Phiếu gọi món này đã được thanh toán trước đó.");
                        if (ttHD == "DA_HUY")
                            throw new Exception("Hóa đơn của phiếu này đã bị hủy.");

                        maHoaDon = dtHD.Rows[0]["MaHoaDon"].ToString();

                        SqlCommand cmdSuaHD = new SqlCommand(
                            @"UPDATE dbo.HoaDon
                              SET TongTien = @TongTien,
                                  PhuongThucThanhToan = @PhuongThuc,
                                  TrangThaiThanhToan = 'DA_THANH_TOAN',
                                  ThoiGianThanhToan = CASE WHEN GETDATE() < ThoiGianLap THEN ThoiGianLap ELSE GETDATE() END,
                                  MaNhanVien = @MaNhanVien,
                                  MaPhienCa = @MaPhienCa
                              WHERE MaHoaDon = @MaHoaDon",
                            conn, trans);
                        cmdSuaHD.Parameters.AddWithValue("@TongTien", tongTien);
                        cmdSuaHD.Parameters.AddWithValue("@PhuongThuc", phuongThuc);
                        cmdSuaHD.Parameters.AddWithValue("@MaNhanVien", maNhanVien);
                        cmdSuaHD.Parameters.AddWithValue("@MaPhienCa", caHienTai.MaPhienCa);
                        cmdSuaHD.Parameters.AddWithValue("@MaHoaDon", maHoaDon);
                        cmdSuaHD.ExecuteNonQuery();
                    }
                    else
                    {
                        maHoaDon = TaoMaHoaDonMoi(conn, trans);

                        SqlCommand cmdThemHD = new SqlCommand(
                            @"INSERT INTO dbo.HoaDon
                                  (MaHoaDon, ThoiGianLap, ThoiGianThanhToan, TongTien, PhuongThucThanhToan,
                                   TrangThaiThanhToan, MaPhieu, MaNhanVien, MaPhienCa)
                              VALUES
                                  (@MaHoaDon, GETDATE(), GETDATE(), @TongTien, @PhuongThuc,
                                   'DA_THANH_TOAN', @MaPhieu, @MaNhanVien, @MaPhienCa)",
                            conn, trans);
                        cmdThemHD.Parameters.AddWithValue("@MaHoaDon", maHoaDon);
                        cmdThemHD.Parameters.AddWithValue("@TongTien", tongTien);
                        cmdThemHD.Parameters.AddWithValue("@PhuongThuc", phuongThuc);
                        cmdThemHD.Parameters.AddWithValue("@MaPhieu", maPhieu);
                        cmdThemHD.Parameters.AddWithValue("@MaNhanVien", maNhanVien);
                        cmdThemHD.Parameters.AddWithValue("@MaPhienCa", caHienTai.MaPhienCa);
                        cmdThemHD.ExecuteNonQuery();
                    }

                    // Cập nhật phiếu gọi món sang đã thanh toán (đúng ràng buộc CK_PhieuGoiMon_TrangThai)
                    SqlCommand cmdDongPhieu = new SqlCommand(
                        @"UPDATE dbo.PhieuGoiMon
                          SET TrangThaiPhieu = 'DA_THANH_TOAN',
                              ThoiGianKetThuc = CASE WHEN GETDATE() < ThoiGianLap THEN ThoiGianLap ELSE GETDATE() END,
                              MaNhanVienHuy = NULL,
                              LyDoHuy = NULL
                          WHERE MaPhieu = @MaPhieu",
                        conn, trans);
                    cmdDongPhieu.Parameters.AddWithValue("@MaPhieu", maPhieu);
                    cmdDongPhieu.ExecuteNonQuery();

                    // Trả bàn về trạng thái Trống
                    SqlCommand cmdBan = new SqlCommand(
                        "UPDATE dbo.Ban SET TrangThaiSuDung = 0 WHERE MaBan = @MaBan",
                        conn, trans);
                    cmdBan.Parameters.AddWithValue("@MaBan", maBan);
                    cmdBan.ExecuteNonQuery();

                    trans.Commit();
                    return maHoaDon;
                }
                catch
                {
                    trans.Rollback();
                    throw;
                }
            }
        }

        // Tìm kiếm danh sách hóa đơn theo mã, khoảng ngày, phương thức và trạng thái
        public static DataTable TimKiemHoaDon(string maHD, DateTime tuNgay, DateTime denNgay, string phuongThuc, string trangThai)
        {
            if (AuthorizationService.HasPermission(Permission.LookupInvoices) == false)
                throw new Exception("Bạn không có quyền tra cứu hóa đơn.");

            if (maHD == null)
                maHD = "";
            else
                maHD = maHD.Trim();

            if (phuongThuc == null)
                phuongThuc = "";

            if (trangThai == null)
                trangThai = "";

            string sql = @"SELECT hd.MaHoaDon,
                                  hd.MaPhieu,
                                  b.TenBan,
                                  hd.ThoiGianLap,
                                  hd.ThoiGianThanhToan,
                                  hd.TongTien,
                                  CASE hd.PhuongThucThanhToan
                                      WHEN 'TIEN_MAT' THEN N'Tiền mặt'
                                      WHEN 'CHUYEN_KHOAN' THEN N'Chuyển khoản'
                                      WHEN 'THE' THEN N'Thẻ'
                                      ELSE N'Chưa có'
                                  END AS PhuongThucText,
                                  CASE hd.TrangThaiThanhToan
                                      WHEN 'DA_THANH_TOAN' THEN N'Đã thanh toán'
                                      WHEN 'CHUA_THANH_TOAN' THEN N'Chưa thanh toán'
                                      ELSE N'Đã hủy'
                                  END AS TrangThaiText,
                                  ISNULL(nv.HoTen, N'') AS ThuNgan
                           FROM dbo.HoaDon hd
                           INNER JOIN dbo.PhieuGoiMon p ON hd.MaPhieu = p.MaPhieu
                           INNER JOIN dbo.Ban b ON p.MaBan = b.MaBan
                           LEFT JOIN dbo.NhanVien nv ON hd.MaNhanVien = nv.MaNhanVien
                           WHERE (@MaHD = '' OR hd.MaHoaDon LIKE '%' + @MaHD + '%' OR hd.MaPhieu LIKE '%' + @MaHD + '%')
                             AND hd.ThoiGianLap >= @TuNgay
                             AND hd.ThoiGianLap < DATEADD(DAY, 1, @DenNgay)
                             AND (@PhuongThuc = '' OR hd.PhuongThucThanhToan = @PhuongThuc)
                             AND (@TrangThai = '' OR hd.TrangThaiThanhToan = @TrangThai)
                           ORDER BY hd.ThoiGianLap DESC";

            return DatabaseHelper.GetData(sql,
                new SqlParameter("@MaHD", maHD),
                new SqlParameter("@TuNgay", tuNgay.Date),
                new SqlParameter("@DenNgay", denNgay.Date),
                new SqlParameter("@PhuongThuc", phuongThuc),
                new SqlParameter("@TrangThai", trangThai));
        }

        // Lấy toàn bộ chi tiết món của 1 hóa đơn (kể cả lịch sử món đã hủy để đối chiếu khi tra cứu)
        public static DataTable LayChiTietHoaDon(string maPhieu)
        {
            string sql = @"SELECT m.TenMon,
                                  ct.LanGoi,
                                  ct.SoLuong,
                                  ct.DonGia,
                                  (ct.SoLuong * ct.DonGia) AS ThanhTien,
                                  CASE ct.TrangThaiCheBien
                                      WHEN 'DA_CHE_BIEN' THEN N'Đã chế biến'
                                      WHEN 'CHO_CHE_BIEN' THEN N'Chờ chế biến'
                                      WHEN 'HUY_TRUOC_CHE_BIEN' THEN N'Hủy trước CB'
                                      ELSE N'Hủy sau CB'
                                  END AS TrangThaiText
                           FROM dbo.ChiTietMon ct
                           INNER JOIN dbo.Mon m ON ct.MaMon = m.MaMon
                           WHERE ct.MaPhieu = @MaPhieu
                           ORDER BY ct.LanGoi, m.TenMon";

            return DatabaseHelper.GetData(sql, new SqlParameter("@MaPhieu", maPhieu));
        }
    }
}

