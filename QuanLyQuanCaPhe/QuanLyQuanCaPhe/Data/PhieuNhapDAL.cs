using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Data;
using System.Data.SqlClient;

namespace QuanLyQuanCaPhe.Data
{
    public static class PhieuNhapDAL
    {
        // ==========================================
        // 1. LẤY DANH SÁCH PHIẾU NHẬP
        // ==========================================
        public static DataTable LayDanhSachPhieuNhap(string trangThai)
        {
            string sql = @"
                SELECT
                    p.MaPhieuNhap,
                    p.NgayLap,
                    p.MaNhanVien,
                    p.TrangThaiPhieu,
                    p.GhiChu,
                    ISNULL(SUM(ct.SoLuong * ct.DonGiaNhap), 0) AS TongTien
                FROM dbo.PhieuNhap p
                LEFT JOIN dbo.ChiTietPhieuNhap ct
                    ON p.MaPhieuNhap = ct.MaPhieuNhap
                WHERE
                    (@TrangThai = ''
                     OR p.TrangThaiPhieu = @TrangThai)
                GROUP BY
                    p.MaPhieuNhap,
                    p.NgayLap,
                    p.MaNhanVien,
                    p.TrangThaiPhieu,
                    p.GhiChu
                ORDER BY p.NgayLap DESC;
            ";

            return DatabaseHelper.GetData(
                sql,
                new SqlParameter("@TrangThai", SqlDbType.VarChar, 20)
                {
                    Value = trangThai ?? ""
                }
            );
        }

        // ==========================================
        // 2. LẤY DANH SÁCH TRẠNG THÁI PHIẾU ĐÃ CÓ
        // ==========================================
        public static DataTable LayDanhSachTrangThai()
        {
            string sql = @"
                SELECT DISTINCT TrangThaiPhieu
                FROM dbo.PhieuNhap
                WHERE TrangThaiPhieu IS NOT NULL
                ORDER BY TrangThaiPhieu;
            ";

            return DatabaseHelper.GetData(sql);
        }

        // ==========================================
        // 3. LẤY DANH SÁCH NGUYÊN LIỆU ĐANG SỬ DỤNG
        // ==========================================
        public static DataTable LayDanhSachNguyenLieu()
        {
            string sql = @"
                SELECT
                    MaNguyenLieu,
                    TenNguyenLieu,
                    DonViTinh,
                    CONCAT(MaNguyenLieu, ' - ', TenNguyenLieu) AS TenHienThi
                FROM dbo.NguyenLieu
                WHERE TrangThaiSuDung = 1
                ORDER BY TenNguyenLieu;
            ";

            return DatabaseHelper.GetData(sql);
        }

        // ==========================================
        // 4. TẠO PHIẾU NHẬP MỚI
        // Sinh mã và lưu phiếu ở trạng thái NHAP
        // ==========================================
        public static string TaoPhieuNhapMoi(
            string maNhanVien,
            string ghiChu)
        {
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                conn.Open();

                using (SqlTransaction tran = conn.BeginTransaction())
                {
                    try
                    {
                        // Tìm số phiếu lớn nhất hiện tại
                        string sqlMa = @"
                            SELECT ISNULL(
                                MAX(TRY_CONVERT(
                                    INT,
                                    SUBSTRING(MaPhieuNhap, 3, 18)
                                )), 0)
                            FROM dbo.PhieuNhap WITH (UPDLOCK, HOLDLOCK)
                            WHERE MaPhieuNhap LIKE 'PN[0-9]%';
                        ";

                        int soLonNhat;

                        using (SqlCommand cmdMa =
                            new SqlCommand(sqlMa, conn, tran))
                        {
                            soLonNhat = Convert.ToInt32(
                                cmdMa.ExecuteScalar()
                            );
                        }

                        string maPhieu =
                            "PN" + (soLonNhat + 1).ToString("D3");

                        // Thêm phiếu nhập
                        string sqlThem = @"
                            INSERT INTO dbo.PhieuNhap
                            (
                                MaPhieuNhap,
                                NgayLap,
                                NgayHuy,
                                NgayXacNhan,
                                TrangThaiPhieu,
                                GhiChu,
                                MaNhanVien
                            )
                            VALUES
                            (
                                @MaPhieu,
                                GETDATE(),
                                NULL,
                                NULL,
                                @TrangThai,
                                @GhiChu,
                                @MaNhanVien
                            );
                        ";

                        using (SqlCommand cmd =
                            new SqlCommand(sqlThem, conn, tran))
                        {
                            cmd.Parameters.Add(
                                "@MaPhieu",
                                SqlDbType.VarChar,
                                20
                            ).Value = maPhieu;

                            cmd.Parameters.Add(
                                "@TrangThai",
                                SqlDbType.VarChar,
                                20
                            ).Value = "NHAP";

                            cmd.Parameters.Add(
                                "@GhiChu",
                                SqlDbType.NVarChar,
                                255
                            ).Value = (object)ghiChu ?? DBNull.Value;

                            cmd.Parameters.Add(
                                "@MaNhanVien",
                                SqlDbType.VarChar,
                                20
                            ).Value = maNhanVien;

                            cmd.ExecuteNonQuery();
                        }

                        tran.Commit();

                        return maPhieu;
                    }
                    catch
                    {
                        tran.Rollback();
                        throw;
                    }
                }
            }
        }

        // ==========================================
        // 5. LẤY CHI TIẾT MỘT PHIẾU NHẬP
        // ==========================================
        public static DataTable LayChiTietPhieuNhap(
            string maPhieuNhap)
        {
            string sql = @"
                SELECT
                    ct.MaNguyenLieu,
                    nl.TenNguyenLieu,
                    nl.DonViTinh,
                    ct.SoLuong,
                    ct.DonGiaNhap,
                    ct.SoLuong * ct.DonGiaNhap AS ThanhTien
                FROM dbo.ChiTietPhieuNhap ct
                INNER JOIN dbo.NguyenLieu nl
                    ON ct.MaNguyenLieu = nl.MaNguyenLieu
                WHERE ct.MaPhieuNhap = @MaPhieu;
            ";

            return DatabaseHelper.GetData(
                sql,
                new SqlParameter("@MaPhieu", SqlDbType.VarChar, 20)
                {
                    Value = maPhieuNhap
                }
            );
        }

        // ==========================================
        // 6. THÊM NGUYÊN LIỆU VÀO CHI TIẾT PHIẾU
        // ==========================================
        public static void ThemChiTiet(
            string maPhieuNhap,
            string maNguyenLieu,
            decimal soLuong,
            decimal donGia)
        {
            if (soLuong <= 0)
                throw new Exception("Số lượng nhập phải lớn hơn 0.");

            if (donGia < 0)
                throw new Exception("Đơn giá không được âm.");

            string sql = @"
                INSERT INTO dbo.ChiTietPhieuNhap
                (
                    MaPhieuNhap,
                    MaNguyenLieu,
                    SoLuong,
                    DonGiaNhap
                )
                VALUES
                (
                    @MaPhieu,
                    @MaNguyenLieu,
                    @SoLuong,
                    @DonGia
                );
            ";

            using (SqlConnection conn = DatabaseHelper.GetConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add(
                    "@MaPhieu",
                    SqlDbType.VarChar,
                    20
                ).Value = maPhieuNhap;

                cmd.Parameters.Add(
                    "@MaNguyenLieu",
                    SqlDbType.VarChar,
                    20
                ).Value = maNguyenLieu;

                SqlParameter pSoLuong = cmd.Parameters.Add(
                    "@SoLuong",
                    SqlDbType.Decimal
                );

                pSoLuong.Precision = 18;
                pSoLuong.Scale = 3;
                pSoLuong.Value = soLuong;

                SqlParameter pDonGia = cmd.Parameters.Add(
                    "@DonGia",
                    SqlDbType.Decimal
                );

                pDonGia.Precision = 18;
                pDonGia.Scale = 2;
                pDonGia.Value = donGia;

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        // ==========================================
        // 7. XÓA MỘT NGUYÊN LIỆU KHỎI PHIẾU
        // ==========================================
        public static void XoaChiTiet(
            string maPhieuNhap,
            string maNguyenLieu)
        {
            string sql = @"
                DELETE FROM dbo.ChiTietPhieuNhap
                WHERE MaPhieuNhap = @MaPhieu
                    AND MaNguyenLieu = @MaNguyenLieu;
            ";

            using (SqlConnection conn = DatabaseHelper.GetConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add(
                    "@MaPhieu",
                    SqlDbType.VarChar,
                    20
                ).Value = maPhieuNhap;

                cmd.Parameters.Add(
                    "@MaNguyenLieu",
                    SqlDbType.VarChar,
                    20
                ).Value = maNguyenLieu;

                conn.Open();

                int rows = cmd.ExecuteNonQuery();

                if (rows == 0)
                {
                    throw new Exception(
                        "Không tìm thấy nguyên liệu trong phiếu nhập."
                    );
                }
            }
        }
        // CẬP NHẬT GHI CHÚ PHIẾU NHẬP
        public static void CapNhatGhiChu(
            string maPhieuNhap,
            string ghiChu)
        {
            string sql = @"
        UPDATE dbo.PhieuNhap
        SET GhiChu = @GhiChu
        WHERE MaPhieuNhap = @MaPhieu
          AND TrangThaiPhieu = 'NHAP';
    ";

            int rows = DatabaseHelper.ExecuteNonQuery(
                sql,
                new SqlParameter("@GhiChu", SqlDbType.NVarChar, 255)
                {
                    Value = string.IsNullOrWhiteSpace(ghiChu)
                        ? (object)DBNull.Value
                        : ghiChu
                },
                new SqlParameter("@MaPhieu", SqlDbType.VarChar, 20)
                {
                    Value = maPhieuNhap
                }
            );

            if (rows == 0)
            {
                throw new Exception(
                    "Không thể cập nhật ghi chú. Phiếu có thể đã được xác nhận hoặc hủy."
                );
            }
        }
        public static bool KiemTraPhieuNhapDangNhap(string maPhieuNhap)
        {
            string sql = @"
        SELECT COUNT(1)
        FROM dbo.PhieuNhap
        WHERE MaPhieuNhap = @MaPhieu
          AND TrangThaiPhieu = 'NHAP';
    ";

            object result = DatabaseHelper.ExecuteScalar(
                sql,
                new SqlParameter("@MaPhieu", SqlDbType.VarChar, 20)
                {
                    Value = maPhieuNhap
                }
            );

            return Convert.ToInt32(result) > 0;
        }
    }
}

