
using System;
using System.Data;
using System.Data.SqlClient;

namespace QuanLyQuanCaPhe.Functions
{
    public class ThongKeBaoCaoService
    {
        private readonly Func<SqlConnection> _connectionFactory;

        // Khoi tao ket noi CSDL
        public ThongKeBaoCaoService(Func<SqlConnection> connectionFactory)
        {
            if (connectionFactory == null)
                throw new ArgumentNullException("connectionFactory");

            _connectionFactory = connectionFactory;
        }

        // Ham dung chung de truy van du lieu
        private DataTable GetData(string sql,
            params SqlParameter[] parameters)
        {
            using (SqlConnection connection = _connectionFactory())
            {
                if (connection == null)
                    throw new InvalidOperationException(
                        "Không thể tạo kết nối CSDL.");

                using (SqlCommand command =
                    new SqlCommand(sql, connection))
                {
                    if (parameters != null)
                        command.Parameters.AddRange(parameters);

                    using (SqlDataAdapter adapter =
                        new SqlDataAdapter(command))
                    {
                        DataTable dt = new DataTable();

                        adapter.Fill(dt);

                        return dt;
                    }
                }
            }
        }

        // 1. Lay danh sach ca lam viec
        public DataTable LayDanhSachCa()
        {
            string sql = @"
                SELECT MaCa, TenCa
                FROM dbo.CaLamViec
                ORDER BY MaCa";

            return GetData(sql);
        }

        // 2. Lay danh sach thu ngan
        public DataTable LayDanhSachThuNgan()
        {
            string sql = @"
                SELECT DISTINCT
                    NV.MaNhanVien,
                    NV.HoTen
                FROM dbo.NhanVien NV
                INNER JOIN dbo.TaiKhoan TK
                    ON NV.MaNhanVien = TK.MaNhanVien
                INNER JOIN dbo.VaiTro VT
                    ON TK.MaVaiTro = VT.MaVaiTro
                WHERE VT.TenVaiTro = N'Thu ngân'
                    AND NV.TrangThaiLamViec = 'DANG_LAM'
                    AND TK.TrangThaiTaiKhoan = 1
                ORDER BY NV.HoTen";

            return GetData(sql);
        }

        // 3. Lay danh sach nhom mon
        public DataTable LayDanhSachNhomMon()
        {
            string sql = @"
                SELECT MaNhom, TenNhom
                FROM dbo.NhomMon
                ORDER BY TenNhom";

            return GetData(sql);
        }
        // 4. THONG KE DOANH THU THEO NGAY, CA VA THU NGAN
        public DataTable LayDoanhThuTheoNgay(
            DateTime tuNgay,
            DateTime denNgay,
            string maCa,
            string maThuNgan)
        {
            // Kiem tra quyen xem doanh thu
            bool xemDoanhThuToanQuan =
                AuthorizationService.HasPermission(
                    Permission.ViewWholeRestaurantRevenue);

            bool xemDoanhThuTheoCa =
                AuthorizationService.HasPermission(
                    Permission.ViewRevenueByCashierAndShift);

            if (!xemDoanhThuToanQuan && !xemDoanhThuTheoCa)
            {
                throw new UnauthorizedAccessException(
                    "Bạn không có quyền xem báo cáo doanh thu.");
            }

            // Thu ngan chi duoc xem doanh thu cua chinh minh
            if (!xemDoanhThuToanQuan)
            {
                maThuNgan = UserSession.MaNhanVien;
            }

            if (tuNgay.Date > denNgay.Date)
            {
                throw new ArgumentException(
                    "Ngày bắt đầu không được lớn hơn ngày kết thúc.");
            }

            string sql = @"
            SELECT
                CAST(hd.ThoiGianThanhToan AS DATE) AS Ngay,
                ISNULL(c.TenCa, N'Không xác định') AS TenCa,
                ISNULL(nv.HoTen, N'Không xác định') AS ThuNgan,
                COUNT(hd.MaHoaDon) AS SoHoaDon,
                SUM(hd.TongTien) AS TongDoanhThu,
                AVG(hd.TongTien) AS DoanhThuTrungBinh
            FROM dbo.HoaDon hd
            LEFT JOIN dbo.PhienCa pc
                ON hd.MaPhienCa = pc.MaPhienCa
            LEFT JOIN dbo.CaLamViec c
                ON pc.MaCa = c.MaCa
            LEFT JOIN dbo.NhanVien nv
                ON hd.MaNhanVien = nv.MaNhanVien
            WHERE hd.TrangThaiThanhToan = 'DA_THANH_TOAN'
                AND hd.ThoiGianThanhToan >= @TuNgay
                AND hd.ThoiGianThanhToan < @DenNgay
                AND (@MaCa = '' OR pc.MaCa = @MaCa)
                AND (@MaThuNgan = '' OR hd.MaNhanVien = @MaThuNgan)
            GROUP BY
                CAST(hd.ThoiGianThanhToan AS DATE),
                c.TenCa,
                nv.HoTen
            ORDER BY
                Ngay,
                TenCa,
                ThuNgan";

            return GetData(
                sql,
                new SqlParameter("@TuNgay", SqlDbType.DateTime)
                {
                    Value = tuNgay.Date
                },
                new SqlParameter("@DenNgay", SqlDbType.DateTime)
                {
                    Value = denNgay.Date.AddDays(1)
                },
                new SqlParameter("@MaCa", SqlDbType.VarChar, 20)
                {
                    Value = maCa ?? ""
                },
                new SqlParameter("@MaThuNgan", SqlDbType.VarChar, 20)
                {
                    Value = maThuNgan ?? ""
                });
        }
        // 5. THONG KE MON BAN CHAY
        public DataTable LayMonBanChay(
            DateTime tuNgay,
            DateTime denNgay,
            string maNhom,
            int topN)
        {
            // Kiem tra quyen
            if (!AuthorizationService.HasPermission(
                Permission.ViewBestSellingItems))
            {
                throw new UnauthorizedAccessException(
                    "Bạn không có quyền xem thống kê món bán chạy.");
            }

            // Kiem tra khoang ngay
            if (tuNgay.Date > denNgay.Date)
            {
                throw new ArgumentException(
                    "Ngày bắt đầu không được lớn hơn ngày kết thúc.");
            }

            // Chi chap nhan Top 5, 10 hoac 20
            if (topN != 5 && topN != 10 && topN != 20)
            {
                throw new ArgumentException(
                    "Số lượng Top phải là 5, 10 hoặc 20.");
            }

            string sql = @"
        ;WITH ThongKe AS
        (
            SELECT
                m.MaMon,
                m.TenMon,
                nm.TenNhom,
                SUM(ct.SoLuong) AS TongSoLuongBan,
                COUNT(DISTINCT hd.MaHoaDon) AS SoHoaDon,
                SUM(ct.SoLuong * ct.DonGia) AS TongDoanhThu
            FROM dbo.HoaDon hd
            INNER JOIN dbo.ChiTietMon ct
                ON hd.MaPhieu = ct.MaPhieu
            INNER JOIN dbo.Mon m
                ON ct.MaMon = m.MaMon
            LEFT JOIN dbo.NhomMon nm
                ON m.MaNhom = nm.MaNhom
            WHERE hd.TrangThaiThanhToan = 'DA_THANH_TOAN'
                AND hd.ThoiGianThanhToan >= @TuNgay
                AND hd.ThoiGianThanhToan < @DenNgay
                AND ct.TrangThaiCheBien = 'DA_CHE_BIEN'
                AND (@MaNhom = '' OR m.MaNhom = @MaNhom)
            GROUP BY
                m.MaMon,
                m.TenMon,
                nm.TenNhom
        ),
        XepHang AS
        (
            SELECT
                *,
                SUM(TongSoLuongBan) OVER () AS TongSoLuongTatCa,
                COUNT(*) OVER () AS SoLoaiMonDaBan,
                ROW_NUMBER() OVER (
                    ORDER BY TongSoLuongBan DESC, TenMon ASC
                ) AS ThuTu
            FROM ThongKe
        )
        SELECT
            MaMon,
            TenMon,
            TenNhom,
            TongSoLuongBan,
            SoHoaDon,
            TongDoanhThu,
            TongSoLuongTatCa,
            SoLoaiMonDaBan
        FROM XepHang
        WHERE ThuTu <= @TopN
        ORDER BY ThuTu";

            return GetData(
                sql,
                new SqlParameter("@TuNgay", SqlDbType.DateTime)
                {
                    Value = tuNgay.Date
                },
                new SqlParameter("@DenNgay", SqlDbType.DateTime)
                {
                    Value = denNgay.Date.AddDays(1)
                },
                new SqlParameter("@MaNhom", SqlDbType.VarChar, 20)
                {
                    Value = maNhom ?? ""
                },
                new SqlParameter("@TopN", SqlDbType.Int)
                {
                    Value = topN
                });
        }
        // 6. LAY DANH SACH HOA DON THEO TRANG THAI
        public DataTable LayDanhSachHoaDon(
            DateTime tuNgay,
            DateTime denNgay,
            string trangThai,
            string maCa,
            string maThuNgan)
        {
            // Kiem tra quyen tra cuu hoa don
            if (!AuthorizationService.HasPermission(Permission.LookupInvoices))
            {
                throw new UnauthorizedAccessException(
                    "Bạn không có quyền tra cứu hóa đơn.");
            }

            // Kiem tra khoang ngay
            if (tuNgay.Date > denNgay.Date)
            {
                throw new ArgumentException(
                    "Ngày bắt đầu không được lớn hơn ngày kết thúc.");
            }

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
        LEFT JOIN dbo.NhanVien nv
            ON hd.MaNhanVien = nv.MaNhanVien
        LEFT JOIN dbo.PhienCa pc
            ON hd.MaPhienCa = pc.MaPhienCa
        LEFT JOIN dbo.CaLamViec c
            ON pc.MaCa = c.MaCa
        WHERE hd.ThoiGianLap >= @TuNgay
            AND hd.ThoiGianLap < @DenNgay
            AND (@TrangThai = ''
                OR hd.TrangThaiThanhToan = @TrangThai)
            AND (@MaCa = ''
                OR pc.MaCa = @MaCa)
            AND (@MaThuNgan = ''
                OR hd.MaNhanVien = @MaThuNgan)
        ORDER BY hd.ThoiGianLap DESC";

            return GetData(
                sql,
                new SqlParameter("@TuNgay", SqlDbType.DateTime)
                {
                    Value = tuNgay.Date
                },
                new SqlParameter("@DenNgay", SqlDbType.DateTime)
                {
                    Value = denNgay.Date.AddDays(1)
                },
                new SqlParameter("@TrangThai", SqlDbType.VarChar, 30)
                {
                    Value = trangThai ?? ""
                },
                new SqlParameter("@MaCa", SqlDbType.VarChar, 20)
                {
                    Value = maCa ?? ""
                },
                new SqlParameter("@MaThuNgan", SqlDbType.VarChar, 20)
                {
                    Value = maThuNgan ?? ""
                });
        }
        // 7. DEM SO LUONG HOA DON THEO TRANG THAI
        public DataTable DemHoaDonTheoTrangThai(
            DateTime tuNgay,
            DateTime denNgay,
            string maCa,
            string maThuNgan)
        {
            if (!AuthorizationService.HasPermission(Permission.LookupInvoices))
            {
                throw new UnauthorizedAccessException(
                    "Bạn không có quyền tra cứu hóa đơn.");
            }

            if (tuNgay.Date > denNgay.Date)
            {
                throw new ArgumentException(
                    "Ngày bắt đầu không được lớn hơn ngày kết thúc.");
            }

            string sql = @"
        SELECT
            SUM(CASE
                WHEN hd.TrangThaiThanhToan = 'DA_THANH_TOAN'
                THEN 1 ELSE 0
            END) AS SoHoaDonDaTT,

            SUM(CASE
                WHEN hd.TrangThaiThanhToan = 'CHUA_THANH_TOAN'
                THEN 1 ELSE 0
            END) AS SoHoaDonChuaTT,

            SUM(CASE
                WHEN hd.TrangThaiThanhToan = 'DA_HUY'
                THEN 1 ELSE 0
            END) AS SoHoaDonDaHuy

        FROM dbo.HoaDon hd
        LEFT JOIN dbo.PhienCa pc
            ON hd.MaPhienCa = pc.MaPhienCa

        WHERE hd.ThoiGianLap >= @TuNgay
            AND hd.ThoiGianLap < @DenNgay
            AND (@MaCa = ''
                OR pc.MaCa = @MaCa)
            AND (@MaThuNgan = ''
                OR hd.MaNhanVien = @MaThuNgan)";

            return GetData(
                sql,
                new SqlParameter("@TuNgay", SqlDbType.DateTime)
                {
                    Value = tuNgay.Date
                },
                new SqlParameter("@DenNgay", SqlDbType.DateTime)
                {
                    Value = denNgay.Date.AddDays(1)
                },
                new SqlParameter("@MaCa", SqlDbType.VarChar, 20)
                {
                    Value = maCa ?? ""
                },
                new SqlParameter("@MaThuNgan", SqlDbType.VarChar, 20)
                {
                    Value = maThuNgan ?? ""
                });
        }
        // 8. LAY DANH SACH NGUYEN LIEU THEO MUC CANH BAO
        public DataTable LayBaoCaoNguyenLieu(
        string maNguyenLieu,
        int mucCanhBao,
        int trangThaiSuDung)
        {
            // Kiem tra quyen xem bao cao nguyen lieu
            if (!AuthorizationService.HasPermission(
                Permission.ViewIngredientReports))
            {
                throw new UnauthorizedAccessException(
                    "Bạn không có quyền xem báo cáo nguyên liệu.");
            }

            string sql = @"
        SELECT
            MaNguyenLieu,
            TenNguyenLieu,
            DonViTinh,
            SoLuongTon,
            MucTonToiThieu,

            CASE
                WHEN SoLuongTon <= 0
                    THEN N'Hết hàng'
                WHEN SoLuongTon <= MucTonToiThieu
                    THEN N'Sắp hết'
                ELSE N'Đủ tồn kho'
            END AS MucCanhBao,

            CASE
                WHEN TrangThaiSuDung = 1
                    THEN N'Đang sử dụng'
                ELSE N'Ngừng sử dụng'
            END AS TrangThai

        FROM dbo.NguyenLieu

        WHERE
            (
                @MaNguyenLieu = ''
                OR MaNguyenLieu = @MaNguyenLieu
            )

            AND
            (
                @TrangThai = -1
                OR TrangThaiSuDung = @TrangThai
            )

            AND
            (
                @MucCanhBao = 0

                OR (
                    @MucCanhBao = 1
                    AND SoLuongTon > MucTonToiThieu
                )

                OR (
                    @MucCanhBao = 2
                    AND SoLuongTon > 0
                    AND SoLuongTon <= MucTonToiThieu
                )

                OR (
                    @MucCanhBao = 3
                    AND SoLuongTon <= 0
                )
            )

        ORDER BY
            CASE
                WHEN SoLuongTon <= 0 THEN 1
                WHEN SoLuongTon <= MucTonToiThieu THEN 2
                ELSE 3
            END,
            TenNguyenLieu";

            return GetData(
                sql,
                new SqlParameter("@MaNguyenLieu", SqlDbType.VarChar, 20)
                {
                    Value = maNguyenLieu ?? ""
                },
                new SqlParameter("@MucCanhBao", SqlDbType.Int)
                {
                    Value = mucCanhBao
                },
                new SqlParameter("@TrangThai", SqlDbType.Int)
                {
                    Value = trangThaiSuDung
                });
        }
        // 9. THONG KE SO LUONG NGUYEN LIEU
        public DataTable DemThongKeNguyenLieu(int trangThaiSuDung)
        {
            // Kiem tra quyen
            if (!AuthorizationService.HasPermission(
                Permission.ViewIngredientReports))
            {
                throw new UnauthorizedAccessException(
                    "Bạn không có quyền xem báo cáo nguyên liệu.");
            }

            string sql = @"
        SELECT
            COUNT(*) AS TongNguyenLieu,

            SUM(
                CASE
                    WHEN SoLuongTon > 0
                     AND SoLuongTon <= MucTonToiThieu
                    THEN 1 ELSE 0
                END
            ) AS SoNLCanNhap,

            SUM(
                CASE
                    WHEN SoLuongTon <= 0
                    THEN 1 ELSE 0
                END
            ) AS SoNLHetHang

        FROM dbo.NguyenLieu

        WHERE
            @TrangThai = -1
            OR TrangThaiSuDung = @TrangThai";

            return GetData(
                sql,
                new SqlParameter("@TrangThai", SqlDbType.Int)
                {
                    Value = trangThaiSuDung
                });
        }
        // Lay danh sach nguyen lieu cho ComboBox
        public DataTable LayDanhSachNguyenLieu()
        {
            string sql = @"
        SELECT
            MaNguyenLieu,
            TenNguyenLieu,
            TenNguyenLieu + N' (' +
                CAST(MaNguyenLieu AS NVARCHAR(20)) + N')'
                AS TenHienThi
        FROM dbo.NguyenLieu
        ORDER BY TenNguyenLieu";

            return GetData(sql);
        }
    }
}
