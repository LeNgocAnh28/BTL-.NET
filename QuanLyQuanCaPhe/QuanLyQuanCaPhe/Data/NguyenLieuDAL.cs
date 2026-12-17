using System;
using System.Data;
using System.Data.SqlClient;
using QuanLyQuanCaPhe.Functions;

namespace QuanLyQuanCaPhe.Data
{
    public static class NguyenLieuDAL
    {
        private static void KiemTraQuyenXem()
        {
            AccountService.RequireValidSession();
            if (!AuthorizationService.HasAnyPermission(Permission.ViewIngredients, Permission.ManageIngredients))
            {
                throw new UnauthorizedAccessException("Bạn không có quyền xem danh sách nguyên liệu.");
            }
        }

        private static void KiemTraQuyenQuanLy()
        {
            AccountService.RequireValidSession();
            AuthorizationService.RequirePermission(Permission.ManageIngredients);
        }
        // Lấy danh sách, tìm kiếm và lọc nguyên liệu sắp hết
        public static DataTable LayDanhSach(string tuKhoa, bool chiSapHet)
        {
            KiemTraQuyenXem();
            if (tuKhoa == null)
                tuKhoa = "";
            else
                tuKhoa = tuKhoa.Trim();

            string sql = @"
                SELECT
                    MaNguyenLieu,
                    TenNguyenLieu,
                    DonViTinh,
                    SoLuongTon,
                    MucTonToiThieu,
                    TrangThaiSuDung,
                    CAST(
                        CASE
                            WHEN SoLuongTon <= MucTonToiThieu THEN 1
                            ELSE 0
                        END AS BIT
                    ) AS SapHet
                FROM dbo.NguyenLieu
                WHERE (@TuKhoa = N'' OR MaNguyenLieu LIKE N'%' + @TuKhoa + N'%' OR TenNguyenLieu LIKE N'%' + @TuKhoa + N'%')
                  AND (@ChiSapHet = 0 OR SoLuongTon <= MucTonToiThieu)
                ORDER BY MaNguyenLieu";

            return DatabaseHelper.GetData(sql,
                new SqlParameter("@TuKhoa", tuKhoa),
                new SqlParameter("@ChiSapHet", chiSapHet));
        }

        // Tạo mã nguyên liệu tự động dạng NL001, NL002...
        public static string TaoMaMoi()
        {
            KiemTraQuyenQuanLy();
            string sql = @"
                SELECT ISNULL(MAX(TRY_CONVERT(INT, SUBSTRING(MaNguyenLieu, 3, 18))), 0)
                FROM dbo.NguyenLieu
                WHERE MaNguyenLieu LIKE 'NL[0-9]%'";

            int soLonNhat = Convert.ToInt32(DatabaseHelper.ExecuteScalar(sql));
            return "NL" + (soLonNhat + 1).ToString("D3");
        }

        // Thêm nguyên liệu mới
        public static void Them(string ma, string ten, string donVi, decimal soLuongTon, decimal mucToiThieu, bool trangThai)
        {
            KiemTraQuyenQuanLy();
            string sql = @"
                INSERT INTO dbo.NguyenLieu
                    (MaNguyenLieu, TenNguyenLieu, DonViTinh, SoLuongTon, MucTonToiThieu, TrangThaiSuDung)
                VALUES
                    (@Ma, @Ten, @DonVi, @SoLuongTon, @MucToiThieu, @TrangThai)";

            using (SqlConnection conn = DatabaseHelper.GetConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@Ma", SqlDbType.VarChar, 20).Value = ma;
                cmd.Parameters.Add("@Ten", SqlDbType.NVarChar, 100).Value = ten;
                cmd.Parameters.Add("@DonVi", SqlDbType.NVarChar, 20).Value = donVi;
                AddDecimal(cmd, "@SoLuongTon", soLuongTon);
                AddDecimal(cmd, "@MucToiThieu", mucToiThieu);
                cmd.Parameters.Add("@TrangThai", SqlDbType.Bit).Value = trangThai;

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        // Cập nhật thông tin nguyên liệu (không sửa tồn kho trực tiếp)
        public static void CapNhat(string ma, string ten, string donVi, decimal mucToiThieu, bool trangThai)
        {
            KiemTraQuyenQuanLy();
            string sql = @"
                UPDATE dbo.NguyenLieu
                SET TenNguyenLieu = @Ten,
                    DonViTinh = @DonVi,
                    MucTonToiThieu = @MucToiThieu,
                    TrangThaiSuDung = @TrangThai
                WHERE MaNguyenLieu = @Ma";

            using (SqlConnection conn = DatabaseHelper.GetConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@Ma", SqlDbType.VarChar, 20).Value = ma;
                cmd.Parameters.Add("@Ten", SqlDbType.NVarChar, 100).Value = ten;
                cmd.Parameters.Add("@DonVi", SqlDbType.NVarChar, 20).Value = donVi;
                AddDecimal(cmd, "@MucToiThieu", mucToiThieu);
                cmd.Parameters.Add("@TrangThai", SqlDbType.Bit).Value = trangThai;

                conn.Open();
                int rows = cmd.ExecuteNonQuery();
                if (rows == 0)
                    throw new Exception("Không tìm thấy nguyên liệu cần cập nhật.");
            }
        }

        // Chuyển nguyên liệu sang trạng thái ngừng sử dụng
        public static void NgungSuDung(string ma)
        {
            KiemTraQuyenQuanLy();
            string sql = "UPDATE dbo.NguyenLieu SET TrangThaiSuDung = 0 WHERE MaNguyenLieu = @Ma";

            int rows = DatabaseHelper.ExecuteNonQuery(sql, new SqlParameter("@Ma", ma));
            if (rows == 0)
                throw new Exception("Không tìm thấy nguyên liệu cần ngừng sử dụng.");
        }

        private static void AddDecimal(SqlCommand cmd, string parameterName, decimal value)
        {
            SqlParameter p = cmd.Parameters.Add(parameterName, SqlDbType.Decimal);
            p.Precision = 18;
            p.Scale = 3;
            p.Value = value;
        }
    }
}
