using System;
using System.Data;
using System.Data.SqlClient;
using QuanLyQuanCaPhe.Data;

namespace QuanLyQuanCaPhe.Functions
{
    // Lớp xử lý hủy món và hủy toàn bộ phiếu gọi món (do Ắn phụ trách)
    public static class CancellationService
    {
        // Tìm số thứ tự lớn nhất của mã lịch sử hủy món (LS001, LS002...)
        private static int LaySoLichSuLonNhat(SqlConnection conn, SqlTransaction trans)
        {
            SqlCommand cmd = new SqlCommand(
                "SELECT MaLichSu FROM dbo.LichSuHuyMon WITH (HOLDLOCK) WHERE MaLichSu LIKE 'LS%'",
                conn, trans);
            DataTable dt = new DataTable();
            using (SqlDataReader rd = cmd.ExecuteReader())
            {
                dt.Load(rd);
            }

            int max = 0;
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                string ma = dt.Rows[i]["MaLichSu"].ToString();
                if (ma.Length > 2)
                {
                    int so;
                    if (int.TryParse(ma.Substring(2), out so) && so > max)
                        max = so;
                }
            }
            return max;
        }

        // Hủy 1 dòng món trong phiếu gọi món (tự phân biệt trước hay sau chế biến)
        public static void CancelOrderItem(string maPhieu, string maMon, int lanGoi, string maNhanVien, string lyDoHuy)
        {
            AccountService.RequireValidSession();
            if (string.IsNullOrWhiteSpace(lyDoHuy))
                throw new Exception("Bạn phải nhập lý do hủy món.");

            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                SqlTransaction trans = conn.BeginTransaction();
                try
                {
                    // Kiểm tra phiếu còn đang mở không
                    SqlCommand cmdPhieu = new SqlCommand(
                        "SELECT TrangThaiPhieu FROM dbo.PhieuGoiMon WHERE MaPhieu = @MaPhieu",
                        conn, trans);
                    cmdPhieu.Parameters.AddWithValue("@MaPhieu", maPhieu);
                    object ttPhieu = cmdPhieu.ExecuteScalar();
                    if (ttPhieu == null || ttPhieu.ToString() != "DANG_MO")
                        throw new Exception("Phiếu gọi món không còn ở trạng thái 'Đang mở'.");

                    // Kiểm tra trạng thái hiện tại của dòng món
                    SqlCommand cmdDong = new SqlCommand(
                        "SELECT TrangThaiCheBien FROM dbo.ChiTietMon WHERE MaPhieu = @MaPhieu AND MaMon = @MaMon AND LanGoi = @LanGoi",
                        conn, trans);
                    cmdDong.Parameters.AddWithValue("@MaPhieu", maPhieu);
                    cmdDong.Parameters.AddWithValue("@MaMon", maMon);
                    cmdDong.Parameters.AddWithValue("@LanGoi", lanGoi);
                    object kq = cmdDong.ExecuteScalar();

                    if (kq == null)
                        throw new Exception("Không tìm thấy dòng món cần hủy.");

                    string trangThaiCu = kq.ToString();
                    string trangThaiMoi = "";
                    string loaiHuy = "";

                    if (trangThaiCu == "CHO_CHE_BIEN")
                    {
                        if (AuthorizationService.HasPermission(Permission.CancelUnpreparedItems) == false)
                            throw new Exception("Bạn không có quyền hủy món trước chế biến.");

                        trangThaiMoi = "HUY_TRUOC_CHE_BIEN";
                        loaiHuy = "TRUOC_CHE_BIEN";
                    }
                    else if (trangThaiCu == "DA_CHE_BIEN")
                    {
                        if (AuthorizationService.HasPermission(Permission.CancelPreparedItems) == false)
                            throw new Exception("Chỉ Admin mới có quyền hủy món sau chế biến.");

                        trangThaiMoi = "HUY_SAU_CHE_BIEN";
                        loaiHuy = "SAU_CHE_BIEN";
                    }
                    else
                    {
                        throw new Exception("Dòng món này đã được hủy trước đó rồi.");
                    }

                    // Cập nhật trạng thái dòng món (giữ ThoiGianXacNhan đúng ràng buộc CHECK)
                    string sqlCapNhat;
                    if (trangThaiMoi == "HUY_TRUOC_CHE_BIEN")
                    {
                        sqlCapNhat = @"UPDATE dbo.ChiTietMon
                                       SET TrangThaiCheBien = 'HUY_TRUOC_CHE_BIEN', ThoiGianXacNhan = NULL
                                       WHERE MaPhieu = @MaPhieu AND MaMon = @MaMon AND LanGoi = @LanGoi";
                    }
                    else
                    {
                        sqlCapNhat = @"UPDATE dbo.ChiTietMon
                                       SET TrangThaiCheBien = 'HUY_SAU_CHE_BIEN', ThoiGianXacNhan = ISNULL(ThoiGianXacNhan, GETDATE())
                                       WHERE MaPhieu = @MaPhieu AND MaMon = @MaMon AND LanGoi = @LanGoi";
                    }

                    SqlCommand cmdUpdate = new SqlCommand(sqlCapNhat, conn, trans);
                    cmdUpdate.Parameters.AddWithValue("@MaPhieu", maPhieu);
                    cmdUpdate.Parameters.AddWithValue("@MaMon", maMon);
                    cmdUpdate.Parameters.AddWithValue("@LanGoi", lanGoi);
                    cmdUpdate.ExecuteNonQuery();

                    // Ghi vào bảng LichSuHuyMon
                    int soLS = LaySoLichSuLonNhat(conn, trans) + 1;
                    string maLichSu = "LS" + soLS.ToString("D3");

                    SqlCommand cmdGhiLS = new SqlCommand(
                        @"INSERT INTO dbo.LichSuHuyMon (MaLichSu, LyDoHuy, LoaiHuy, ThoiGianHuy, MaPhieu, MaMon, LanGoi, MaNhanVien)
                          VALUES (@MaLichSu, @LyDoHuy, @LoaiHuy, GETDATE(), @MaPhieu, @MaMon, @LanGoi, @MaNhanVien)",
                        conn, trans);
                    cmdGhiLS.Parameters.AddWithValue("@MaLichSu", maLichSu);
                    cmdGhiLS.Parameters.AddWithValue("@LyDoHuy", lyDoHuy.Trim());
                    cmdGhiLS.Parameters.AddWithValue("@LoaiHuy", loaiHuy);
                    cmdGhiLS.Parameters.AddWithValue("@MaPhieu", maPhieu);
                    cmdGhiLS.Parameters.AddWithValue("@MaMon", maMon);
                    cmdGhiLS.Parameters.AddWithValue("@LanGoi", lanGoi);
                    cmdGhiLS.Parameters.AddWithValue("@MaNhanVien", maNhanVien);
                    cmdGhiLS.ExecuteNonQuery();

                    // [ĐÃ SỬA 1] Cập nhật lại tổng tiền nếu phiếu đã có hóa đơn ở trạng thái CHUA_THANH_TOAN
                    SqlCommand cmdCapNhatHD = new SqlCommand(
                        @"UPDATE dbo.HoaDon
                          SET TongTien = (
                              SELECT ISNULL(SUM(SoLuong * DonGia), 0)
                              FROM dbo.ChiTietMon
                              WHERE MaPhieu = @MaPhieu
                                AND TrangThaiCheBien = 'DA_CHE_BIEN'
                          )
                          WHERE MaPhieu = @MaPhieu
                            AND TrangThaiThanhToan = 'CHUA_THANH_TOAN'",
                        conn, trans);
                    cmdCapNhatHD.Parameters.AddWithValue("@MaPhieu", maPhieu);
                    cmdCapNhatHD.ExecuteNonQuery();

                    trans.Commit();
                }
                catch
                {
                    trans.Rollback();
                    throw;
                }
            }
        }

        // Hủy toàn bộ phiếu gọi món và trả bàn về trạng thái Trống
        public static void CancelOrder(string maPhieu, string maNhanVien, string lyDoHuy)
        {
            AccountService.RequireValidSession();
            if (string.IsNullOrWhiteSpace(lyDoHuy))
                throw new Exception("Bạn phải nhập lý do hủy toàn bộ phiếu.");

            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                SqlTransaction trans = conn.BeginTransaction();
                try
                {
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
                        throw new Exception("Không tìm thấy phiếu gọi món.");

                    string trangThaiPhieu = dtPhieu.Rows[0]["TrangThaiPhieu"].ToString();
                    string maBan = dtPhieu.Rows[0]["MaBan"].ToString();

                    if (trangThaiPhieu != "DANG_MO")
                        throw new Exception("Chỉ hủy được phiếu đang mở.");

                    // Lấy các dòng món chưa hủy của phiếu
                    SqlCommand cmdMon = new SqlCommand(
                        @"SELECT MaMon, LanGoi, TrangThaiCheBien
                          FROM dbo.ChiTietMon
                          WHERE MaPhieu = @MaPhieu AND TrangThaiCheBien IN ('CHO_CHE_BIEN', 'DA_CHE_BIEN')",
                        conn, trans);
                    cmdMon.Parameters.AddWithValue("@MaPhieu", maPhieu);

                    DataTable dtMon = new DataTable();
                    using (SqlDataReader rd = cmdMon.ExecuteReader())
                    {
                        dtMon.Load(rd);
                    }

                    // [ĐÃ SỬA 2] Kiểm tra phiếu đã từng phát sinh chế biến chưa (gồm cả DA_CHE_BIEN và HUY_SAU_CHE_BIEN)
                    SqlCommand cmdCheckDaCB = new SqlCommand(
                        @"SELECT COUNT(*)
                          FROM dbo.ChiTietMon
                          WHERE MaPhieu = @MaPhieu
                            AND TrangThaiCheBien IN ('DA_CHE_BIEN', 'HUY_SAU_CHE_BIEN')",
                        conn, trans);
                    cmdCheckDaCB.Parameters.AddWithValue("@MaPhieu", maPhieu);
                    bool coMonDaCheBien = Convert.ToInt32(cmdCheckDaCB.ExecuteScalar()) > 0;

                    if (coMonDaCheBien == true)
                    {
                        if (AuthorizationService.HasPermission(Permission.CancelOrdersWithPreparedItems) == false)
                            throw new Exception("Phiếu đã từng phát sinh món chế biến, chỉ Admin mới có quyền hủy toàn bộ phiếu.");
                    }
                    else
                    {
                        if (AuthorizationService.HasPermission(Permission.CancelUnpreparedItems) == false)
                            throw new Exception("Bạn không có quyền hủy phiếu gọi món.");
                    }

                    int soLS = LaySoLichSuLonNhat(conn, trans);

                    // Hủy từng dòng món còn hiệu lực và ghi lịch sử hủy
                    for (int i = 0; i < dtMon.Rows.Count; i++)
                    {
                        string maMon = dtMon.Rows[i]["MaMon"].ToString();
                        int lanGoi = Convert.ToInt32(dtMon.Rows[i]["LanGoi"]);
                        string tt = dtMon.Rows[i]["TrangThaiCheBien"].ToString();

                        string loaiHuy;
                        string sqlUpMon;
                        if (tt == "CHO_CHE_BIEN")
                        {
                            loaiHuy = "TRUOC_CHE_BIEN";
                            sqlUpMon = @"UPDATE dbo.ChiTietMon
                                         SET TrangThaiCheBien = 'HUY_TRUOC_CHE_BIEN', ThoiGianXacNhan = NULL
                                         WHERE MaPhieu = @MaPhieu AND MaMon = @MaMon AND LanGoi = @LanGoi";
                        }
                        else
                        {
                            loaiHuy = "SAU_CHE_BIEN";
                            sqlUpMon = @"UPDATE dbo.ChiTietMon
                                         SET TrangThaiCheBien = 'HUY_SAU_CHE_BIEN', ThoiGianXacNhan = ISNULL(ThoiGianXacNhan, GETDATE())
                                         WHERE MaPhieu = @MaPhieu AND MaMon = @MaMon AND LanGoi = @LanGoi";
                        }

                        SqlCommand cmdUpMon = new SqlCommand(sqlUpMon, conn, trans);
                        cmdUpMon.Parameters.AddWithValue("@MaPhieu", maPhieu);
                        cmdUpMon.Parameters.AddWithValue("@MaMon", maMon);
                        cmdUpMon.Parameters.AddWithValue("@LanGoi", lanGoi);
                        cmdUpMon.ExecuteNonQuery();

                        soLS++;
                        string maLichSu = "LS" + soLS.ToString("D3");

                        SqlCommand cmdLS = new SqlCommand(
                            @"INSERT INTO dbo.LichSuHuyMon (MaLichSu, LyDoHuy, LoaiHuy, ThoiGianHuy, MaPhieu, MaMon, LanGoi, MaNhanVien)
                              VALUES (@MaLichSu, @LyDoHuy, @LoaiHuy, GETDATE(), @MaPhieu, @MaMon, @LanGoi, @MaNhanVien)",
                            conn, trans);
                        cmdLS.Parameters.AddWithValue("@MaLichSu", maLichSu);
                        cmdLS.Parameters.AddWithValue("@LyDoHuy", lyDoHuy.Trim());
                        cmdLS.Parameters.AddWithValue("@LoaiHuy", loaiHuy);
                        cmdLS.Parameters.AddWithValue("@MaPhieu", maPhieu);
                        cmdLS.Parameters.AddWithValue("@MaMon", maMon);
                        cmdLS.Parameters.AddWithValue("@LanGoi", lanGoi);
                        cmdLS.Parameters.AddWithValue("@MaNhanVien", maNhanVien);
                        cmdLS.ExecuteNonQuery();
                    }

                    // Đổi trạng thái phiếu sang DA_HUY
                    SqlCommand cmdHuyPhieu = new SqlCommand(
                        @"UPDATE dbo.PhieuGoiMon
                          SET TrangThaiPhieu = 'DA_HUY',
                              ThoiGianKetThuc = GETDATE(),
                              MaNhanVienHuy = @MaNV,
                              LyDoHuy = @LyDoHuy
                          WHERE MaPhieu = @MaPhieu",
                        conn, trans);
                    cmdHuyPhieu.Parameters.AddWithValue("@MaNV", maNhanVien);
                    cmdHuyPhieu.Parameters.AddWithValue("@LyDoHuy", lyDoHuy.Trim());
                    cmdHuyPhieu.Parameters.AddWithValue("@MaPhieu", maPhieu);
                    cmdHuyPhieu.ExecuteNonQuery();

                    // Nếu phiếu đã tạo sẵn hóa đơn chưa thanh toán thì cập nhật hủy hóa đơn
                    SqlCommand cmdHuyHD = new SqlCommand(
                        @"UPDATE dbo.HoaDon
                          SET TrangThaiThanhToan = 'DA_HUY', TongTien = 0
                          WHERE MaPhieu = @MaPhieu AND TrangThaiThanhToan = 'CHUA_THANH_TOAN'",
                        conn, trans);
                    cmdHuyHD.Parameters.AddWithValue("@MaPhieu", maPhieu);
                    cmdHuyHD.ExecuteNonQuery();

                    // Trả bàn về Trống
                    SqlCommand cmdBan = new SqlCommand(
                        "UPDATE dbo.Ban SET TrangThaiSuDung = 0 WHERE MaBan = @MaBan",
                        conn, trans);
                    cmdBan.Parameters.AddWithValue("@MaBan", maBan);
                    cmdBan.ExecuteNonQuery();

                    trans.Commit();
                }
                catch
                {
                    trans.Rollback();
                    throw;
                }
            }
        }
    }
}