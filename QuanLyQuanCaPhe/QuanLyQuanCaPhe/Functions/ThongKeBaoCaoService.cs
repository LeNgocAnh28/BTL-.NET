using System;
using System.Data;
using System.Data.SqlClient;
using QuanLyQuanCaPhe.Data;

namespace QuanLyQuanCaPhe.Functions
{
    public class ThongKeBaoCaoService
    {
        // 1. Lấy danh sách ca làm việc
        public DataTable LayDanhSachCa()
        {
            string sql = @"
                SELECT MaCa, TenCa
                FROM dbo.CaLamViec
                ORDER BY MaCa";

            return DatabaseHelper.GetData(sql);
        }

        // 2. Lấy danh sách thu ngân
        public DataTable LayDanhSachThuNgan()
        {
            AccountService.RequireValidSession();
            bool xemToanQuan = AuthorizationService.HasPermission(Permission.ViewWholeRestaurantRevenue);
            bool xemTheoCa = AuthorizationService.HasPermission(Permission.ViewRevenueByCashierAndShift);
            if (!xemToanQuan && !xemTheoCa)
            {
                throw new UnauthorizedAccessException("Bạn không có quyền xem danh sách thu ngân.");
            }
            string maNV = UserSession.MaNhanVien;
            if (!xemToanQuan && string.IsNullOrWhiteSpace(maNV))
            {
                throw new UnauthorizedAccessException("Không xác định được thu ngân đang đăng nhập.");
            }
            string sql = @"
        SELECT DISTINCT NV.MaNhanVien, NV.HoTen
        FROM dbo.NhanVien NV
        INNER JOIN dbo.TaiKhoan TK ON NV.MaNhanVien = TK.MaNhanVien
        INNER JOIN dbo.VaiTro VT ON TK.MaVaiTro = VT.MaVaiTro
        WHERE VT.TenVaiTro = N'Thu ngân'
          AND NV.TrangThaiLamViec = 'DANG_LAM'
          AND TK.TrangThaiTaiKhoan = 1
          AND (@XemToanQuan = 1 OR NV.MaNhanVien = @MaNhanVien)
        ORDER BY NV.HoTen";

            return DatabaseHelper.GetData(sql, new SqlParameter("@XemToanQuan", xemToanQuan), new SqlParameter("@MaNhanVien", maNV ?? ""));
        }

        // 3. Lấy danh sách nhóm món
        public DataTable LayDanhSachNhomMon()
        {
            string sql = @"
                SELECT MaNhom, TenNhom
                FROM dbo.NhomMon
                ORDER BY TenNhom";

            return DatabaseHelper.GetData(sql);
        }

        // 4. Thống kê doanh thu theo ngày, ca và thu ngân
        public DataTable LayDoanhThuTheoNgay(DateTime tuNgay, DateTime denNgay, string maCa, string maThuNgan)
        {
            bool xemToanQuan = AuthorizationService.HasPermission(Permission.ViewWholeRestaurantRevenue);
            bool xemTheoCa = AuthorizationService.HasPermission(Permission.ViewRevenueByCashierAndShift);

            if (!xemToanQuan && !xemTheoCa)
                throw new UnauthorizedAccessException("Bạn không có quyền xem báo cáo doanh thu.");

            if (!xemToanQuan)
                maThuNgan = UserSession.MaNhanVien;

            if (tuNgay.Date > denNgay.Date)
                throw new Exception("Ngày bắt đầu không được lớn hơn ngày kết thúc.");

            string sql = @"
                SELECT
                    CAST(hd.ThoiGianThanhToan AS DATE) AS Ngay,
                    ISNULL(c.TenCa, N'Không xác định') AS TenCa,
                    ISNULL(nv.HoTen, N'Không xác định') AS ThuNgan,
                    COUNT(hd.MaHoaDon) AS SoHoaDon,
                    SUM(hd.TongTien) AS TongDoanhThu,
                    AVG(hd.TongTien) AS DoanhThuTrungBinh
                FROM dbo.HoaDon hd
                LEFT JOIN dbo.PhienCa pc ON hd.MaPhienCa = pc.MaPhienCa
                LEFT JOIN dbo.CaLamViec c ON pc.MaCa = c.MaCa
                LEFT JOIN dbo.NhanVien nv ON hd.MaNhanVien = nv.MaNhanVien
                WHERE hd.TrangThaiThanhToan = 'DA_THANH_TOAN'
                  AND hd.ThoiGianThanhToan >= @TuNgay
                  AND hd.ThoiGianThanhToan < @DenNgay
                  AND (@MaCa = '' OR pc.MaCa = @MaCa)
                  AND (@MaThuNgan = '' OR hd.MaNhanVien = @MaThuNgan)
                GROUP BY CAST(hd.ThoiGianThanhToan AS DATE), c.TenCa, nv.HoTen
                ORDER BY Ngay, TenCa, ThuNgan";

            if (maCa == null) maCa = "";
            if (maThuNgan == null) maThuNgan = "";

            return DatabaseHelper.GetData(
                sql,
                new SqlParameter("@TuNgay", tuNgay.Date),
                new SqlParameter("@DenNgay", denNgay.Date.AddDays(1)),
                new SqlParameter("@MaCa", maCa),
                new SqlParameter("@MaThuNgan", maThuNgan));
        }

        // 5. Thống kê top món bán chạy
        public DataTable LayMonBanChay(DateTime tuNgay, DateTime denNgay, string maNhom, int topN)
        {
            if (!AuthorizationService.HasPermission(Permission.ViewBestSellingItems))
                throw new UnauthorizedAccessException("Bạn không có quyền xem thống kê món bán chạy.");

            if (tuNgay.Date > denNgay.Date)
                throw new Exception("Ngày bắt đầu không được lớn hơn ngày kết thúc.");

            if (topN != 5 && topN != 10 && topN != 20)
                throw new Exception("Số lượng Top phải là 5, 10 hoặc 20.");

            string sql = @"
                SELECT TOP (@TopN)
                    m.MaMon,
                    m.TenMon,
                    nm.TenNhom,
                    SUM(ct.SoLuong) AS TongSoLuongBan,
                    COUNT(DISTINCT hd.MaHoaDon) AS SoHoaDon,
                    SUM(ct.SoLuong * ct.DonGia) AS TongDoanhThu
                FROM dbo.HoaDon hd
                INNER JOIN dbo.ChiTietMon ct ON hd.MaPhieu = ct.MaPhieu
                INNER JOIN dbo.Mon m ON ct.MaMon = m.MaMon
                LEFT JOIN dbo.NhomMon nm ON m.MaNhom = nm.MaNhom
                WHERE hd.TrangThaiThanhToan = 'DA_THANH_TOAN'
                  AND hd.ThoiGianThanhToan >= @TuNgay
                  AND hd.ThoiGianThanhToan < @DenNgay
                  AND ct.TrangThaiCheBien = 'DA_CHE_BIEN'
                  AND (@MaNhom = '' OR m.MaNhom = @MaNhom)
                GROUP BY m.MaMon, m.TenMon, nm.TenNhom
                ORDER BY TongSoLuongBan DESC, m.TenMon ASC";

            if (maNhom == null) maNhom = "";

            return DatabaseHelper.GetData(
                sql,
                new SqlParameter("@TuNgay", tuNgay.Date),
                new SqlParameter("@DenNgay", denNgay.Date.AddDays(1)),
                new SqlParameter("@MaNhom", maNhom),
                new SqlParameter("@TopN", topN));
        }

        // Đếm tổng số lượng bán và số loại món đã bán (hiển thị lên thẻ tổng hợp)
        public DataTable LayTongHopMonBanChay(DateTime tuNgay, DateTime denNgay, string maNhom)
        {
            if (!AuthorizationService.HasPermission(Permission.ViewBestSellingItems))
                throw new UnauthorizedAccessException("Bạn không có quyền xem thống kê món bán chạy.");

            string sql = @"
                SELECT
                    ISNULL(SUM(ct.SoLuong), 0) AS TongSoLuongTatCa,
                    COUNT(DISTINCT m.MaMon) AS SoLoaiMonDaBan
                FROM dbo.HoaDon hd
                INNER JOIN dbo.ChiTietMon ct ON hd.MaPhieu = ct.MaPhieu
                INNER JOIN dbo.Mon m ON ct.MaMon = m.MaMon
                WHERE hd.TrangThaiThanhToan = 'DA_THANH_TOAN'
                  AND hd.ThoiGianThanhToan >= @TuNgay
                  AND hd.ThoiGianThanhToan < @DenNgay
                  AND ct.TrangThaiCheBien = 'DA_CHE_BIEN'
                  AND (@MaNhom = '' OR m.MaNhom = @MaNhom)";

            if (maNhom == null) maNhom = "";

            return DatabaseHelper.GetData(
                sql,
                new SqlParameter("@TuNgay", tuNgay.Date),
                new SqlParameter("@DenNgay", denNgay.Date.AddDays(1)),
                new SqlParameter("@MaNhom", maNhom));
        }

        // 6. Lấy danh sách hóa đơn theo trạng thái
        public DataTable LayDanhSachHoaDon(DateTime tuNgay, DateTime denNgay, string trangThai, string maCa, string maThuNgan)
        {
            if (!AuthorizationService.HasPermission(Permission.LookupInvoices))
                throw new UnauthorizedAccessException("Bạn không có quyền tra cứu hóa đơn.");

            if (tuNgay.Date > denNgay.Date)
                throw new Exception("Ngày bắt đầu không được lớn hơn ngày kết thúc.");

            string sql = @"
                SELECT
                    hd.MaHoaDon,
                    hd.MaPhieu,
                    hd.ThoiGianLap,
                    hd.ThoiGianThanhToan,
                    ISNULL(nv.HoTen, N'-') AS ThuNgan,
                    ISNULL(c.TenCa, N'-') AS TenCa,
                    hd.TongTien,
                    hd.PhuongThucThanhToan,
                    CASE hd.TrangThaiThanhToan
                        WHEN 'CHUA_THANH_TOAN' THEN N'Chưa thanh toán'
                        WHEN 'DA_THANH_TOAN' THEN N'Đã thanh toán'
                        WHEN 'DA_HUY' THEN N'Đã hủy'
                        ELSE hd.TrangThaiThanhToan
                    END AS TrangThai
                FROM dbo.HoaDon hd
                LEFT JOIN dbo.NhanVien nv ON hd.MaNhanVien = nv.MaNhanVien
                LEFT JOIN dbo.PhienCa pc ON hd.MaPhienCa = pc.MaPhienCa
                LEFT JOIN dbo.CaLamViec c ON pc.MaCa = c.MaCa
                WHERE hd.ThoiGianLap >= @TuNgay
                  AND hd.ThoiGianLap < @DenNgay
                  AND (@TrangThai = '' OR hd.TrangThaiThanhToan = @TrangThai)
                  AND (@MaCa = '' OR pc.MaCa = @MaCa)
                  AND (@MaThuNgan = '' OR hd.MaNhanVien = @MaThuNgan)
                ORDER BY hd.ThoiGianLap DESC";

            if (trangThai == null) trangThai = "";
            if (maCa == null) maCa = "";
            if (maThuNgan == null) maThuNgan = "";

            return DatabaseHelper.GetData(
                sql,
                new SqlParameter("@TuNgay", tuNgay.Date),
                new SqlParameter("@DenNgay", denNgay.Date.AddDays(1)),
                new SqlParameter("@TrangThai", trangThai),
                new SqlParameter("@MaCa", maCa),
                new SqlParameter("@MaThuNgan", maThuNgan));
        }

        // 7. Đếm số lượng hóa đơn theo trạng thái
        public DataTable DemHoaDonTheoTrangThai(DateTime tuNgay, DateTime denNgay, string maCa, string maThuNgan)
        {
            if (!AuthorizationService.HasPermission(Permission.LookupInvoices))
                throw new UnauthorizedAccessException("Bạn không có quyền tra cứu hóa đơn.");

            if (tuNgay.Date > denNgay.Date)
                throw new Exception("Ngày bắt đầu không được lớn hơn ngày kết thúc.");

            string sql = @"
                SELECT
                    SUM(CASE WHEN hd.TrangThaiThanhToan = 'DA_THANH_TOAN' THEN 1 ELSE 0 END) AS SoHoaDonDaTT,
                    SUM(CASE WHEN hd.TrangThaiThanhToan = 'CHUA_THANH_TOAN' THEN 1 ELSE 0 END) AS SoHoaDonChuaTT,
                    SUM(CASE WHEN hd.TrangThaiThanhToan = 'DA_HUY' THEN 1 ELSE 0 END) AS SoHoaDonDaHuy
                FROM dbo.HoaDon hd
                LEFT JOIN dbo.PhienCa pc ON hd.MaPhienCa = pc.MaPhienCa
                WHERE hd.ThoiGianLap >= @TuNgay
                  AND hd.ThoiGianLap < @DenNgay
                  AND (@MaCa = '' OR pc.MaCa = @MaCa)
                  AND (@MaThuNgan = '' OR hd.MaNhanVien = @MaThuNgan)";

            if (maCa == null) maCa = "";
            if (maThuNgan == null) maThuNgan = "";

            return DatabaseHelper.GetData(
                sql,
                new SqlParameter("@TuNgay", tuNgay.Date),
                new SqlParameter("@DenNgay", denNgay.Date.AddDays(1)),
                new SqlParameter("@MaCa", maCa),
                new SqlParameter("@MaThuNgan", maThuNgan));
        }

        // 8. Lấy danh sách nguyên liệu theo mức cảnh báo
        public DataTable LayBaoCaoNguyenLieu(string maNguyenLieu, int mucCanhBao, int trangThaiSuDung)
        {
            if (!AuthorizationService.HasPermission(Permission.ViewIngredientReports))
                throw new UnauthorizedAccessException("Bạn không có quyền xem báo cáo nguyên liệu.");

            string sql = @"
                SELECT
                    MaNguyenLieu,
                    TenNguyenLieu,
                    DonViTinh,
                    SoLuongTon,
                    MucTonToiThieu,
                    CASE
                        WHEN SoLuongTon <= 0 THEN N'Hết hàng'
                        WHEN SoLuongTon <= MucTonToiThieu THEN N'Sắp hết'
                        ELSE N'Đủ tồn kho'
                    END AS MucCanhBao,
                    CASE
                        WHEN TrangThaiSuDung = 1 THEN N'Đang sử dụng'
                        ELSE N'Ngừng sử dụng'
                    END AS TrangThai
                FROM dbo.NguyenLieu
                WHERE (@MaNguyenLieu = '' OR MaNguyenLieu = @MaNguyenLieu)
                  AND (@TrangThai = -1 OR TrangThaiSuDung = @TrangThai)
                  AND (
                        @MucCanhBao = 0
                        OR (@MucCanhBao = 1 AND SoLuongTon > MucTonToiThieu)
                        OR (@MucCanhBao = 2 AND SoLuongTon > 0 AND SoLuongTon <= MucTonToiThieu)
                        OR (@MucCanhBao = 3 AND SoLuongTon <= 0)
                      )
                ORDER BY
                    CASE
                        WHEN SoLuongTon <= 0 THEN 1
                        WHEN SoLuongTon <= MucTonToiThieu THEN 2
                        ELSE 3
                    END,
                    TenNguyenLieu";

            if (maNguyenLieu == null) maNguyenLieu = "";

            return DatabaseHelper.GetData(
                sql,
                new SqlParameter("@MaNguyenLieu", maNguyenLieu),
                new SqlParameter("@MucCanhBao", mucCanhBao),
                new SqlParameter("@TrangThai", trangThaiSuDung));
        }

        // 9. Thống kê số lượng nguyên liệu
        public DataTable DemThongKeNguyenLieu(int trangThaiSuDung)
        {
            if (!AuthorizationService.HasPermission(Permission.ViewIngredientReports))
                throw new UnauthorizedAccessException("Bạn không có quyền xem báo cáo nguyên liệu.");

            string sql = @"
                SELECT
                    COUNT(*) AS TongNguyenLieu,
                    SUM(CASE WHEN SoLuongTon > 0 AND SoLuongTon <= MucTonToiThieu THEN 1 ELSE 0 END) AS SoNLCanNhap,
                    SUM(CASE WHEN SoLuongTon <= 0 THEN 1 ELSE 0 END) AS SoNLHetHang
                FROM dbo.NguyenLieu
                WHERE @TrangThai = -1 OR TrangThaiSuDung = @TrangThai";

            return DatabaseHelper.GetData(sql, new SqlParameter("@TrangThai", trangThaiSuDung));
        }

        // 10. Lấy danh sách nguyên liệu cho ComboBox
        public DataTable LayDanhSachNguyenLieu()
        {
            string sql = @"
                SELECT
                    MaNguyenLieu,
                    TenNguyenLieu,
                    TenNguyenLieu + N' (' + CAST(MaNguyenLieu AS NVARCHAR(20)) + N')' AS TenHienThi
                FROM dbo.NguyenLieu
                ORDER BY TenNguyenLieu";

            return DatabaseHelper.GetData(sql);
        }
    }
}
