
using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace QuanLyQuanCaPhe.Data
{
    public static class NguyenLieuDAL
    {
        // 1. LẤY CHUỖI KẾT NỐI TỪ APP.CONFIG
        private static string ConnectionString
        {
            get
            {
                var cs = ConfigurationManager
                    .ConnectionStrings["QuanLyQuanCaPhe"];

                if (cs == null)
                {
                    throw new Exception(
                        "Không tìm thấy chuỗi kết nối trong App.config."
                    );
                }

                return cs.ConnectionString;
            }
        }

        // 2. LẤY DANH SÁCH, TÌM KIẾM VÀ LỌC NGUYÊN LIỆU
        public static DataTable LayDanhSach(
            string tuKhoa,
            bool chiSapHet)
        {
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
                            WHEN SoLuongTon <= MucTonToiThieu
                            THEN 1
                            ELSE 0
                        END AS BIT
                    ) AS SapHet
                FROM dbo.NguyenLieu
                WHERE
                    (@TuKhoa = N''
                     OR MaNguyenLieu LIKE N'%' + @TuKhoa + N'%'
                     OR TenNguyenLieu LIKE N'%' + @TuKhoa + N'%')
                    AND
                    (@ChiSapHet = 0
                     OR SoLuongTon <= MucTonToiThieu)
                ORDER BY MaNguyenLieu;
            ";

            using (SqlConnection conn =
                new SqlConnection(ConnectionString))
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add(
                    "@TuKhoa", SqlDbType.NVarChar, 100
                ).Value = tuKhoa ?? "";

                cmd.Parameters.Add(
                    "@ChiSapHet", SqlDbType.Bit
                ).Value = chiSapHet;

                DataTable dt = new DataTable();

                using (SqlDataAdapter adapter =
                    new SqlDataAdapter(cmd))
                {
                    adapter.Fill(dt);
                }

                return dt;
            }
        }

        // 3. TẠO MÃ NGUYÊN LIỆU TỰ ĐỘNG
        public static string TaoMaMoi()
        {
            string sql = @"
                SELECT ISNULL(
                    MAX(TRY_CONVERT(
                        INT,
                        SUBSTRING(MaNguyenLieu, 3, 18)
                    )), 0)
                FROM dbo.NguyenLieu
                WHERE MaNguyenLieu LIKE 'NL[0-9]%';
            ";

            using (SqlConnection conn =
                new SqlConnection(ConnectionString))
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                conn.Open();

                int soLonNhat =
                    Convert.ToInt32(cmd.ExecuteScalar());

                return "NL" + (soLonNhat + 1).ToString("D3");
            }
        }

        // 4. THÊM NGUYÊN LIỆU
        public static void Them(
            string ma,
            string ten,
            string donVi,
            decimal soLuongTon,
            decimal mucToiThieu,
            bool trangThai)
        {
            string sql = @"
                INSERT INTO dbo.NguyenLieu
                (
                    MaNguyenLieu,
                    TenNguyenLieu,
                    DonViTinh,
                    SoLuongTon,
                    MucTonToiThieu,
                    TrangThaiSuDung
                )
                VALUES
                (
                    @Ma,
                    @Ten,
                    @DonVi,
                    @SoLuongTon,
                    @MucToiThieu,
                    @TrangThai
                );
            ";

            using (SqlConnection conn =
                new SqlConnection(ConnectionString))
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add(
                    "@Ma", SqlDbType.VarChar, 20
                ).Value = ma;

                cmd.Parameters.Add(
                    "@Ten", SqlDbType.NVarChar, 100
                ).Value = ten;

                cmd.Parameters.Add(
                    "@DonVi", SqlDbType.NVarChar, 20
                ).Value = donVi;

                AddDecimal(cmd, "@SoLuongTon", soLuongTon);
                AddDecimal(cmd, "@MucToiThieu", mucToiThieu);

                cmd.Parameters.Add(
                    "@TrangThai", SqlDbType.Bit
                ).Value = trangThai;

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        // 5. CẬP NHẬT THÔNG TIN NGUYÊN LIỆU
        public static void CapNhat(
            string ma,
            string ten,
            string donVi,
            decimal mucToiThieu,
            bool trangThai)
        {
            string sql = @"
                UPDATE dbo.NguyenLieu
                SET
                    TenNguyenLieu = @Ten,
                    DonViTinh = @DonVi,
                    MucTonToiThieu = @MucToiThieu,
                    TrangThaiSuDung = @TrangThai
                WHERE MaNguyenLieu = @Ma;
            ";

            using (SqlConnection conn =
                new SqlConnection(ConnectionString))
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add(
                    "@Ma", SqlDbType.VarChar, 20
                ).Value = ma;

                cmd.Parameters.Add(
                    "@Ten", SqlDbType.NVarChar, 100
                ).Value = ten;

                cmd.Parameters.Add(
                    "@DonVi", SqlDbType.NVarChar, 20
                ).Value = donVi;

                AddDecimal(cmd, "@MucToiThieu", mucToiThieu);

                cmd.Parameters.Add(
                    "@TrangThai", SqlDbType.Bit
                ).Value = trangThai;

                conn.Open();

                int rows = cmd.ExecuteNonQuery();

                if (rows == 0)
                {
                    throw new Exception(
                        "Không tìm thấy nguyên liệu cần cập nhật."
                    );
                }
            }
        }

        // 6. NGỪNG SỬ DỤNG NGUYÊN LIỆU
        public static void NgungSuDung(string ma)
        {
            string sql = @"
                UPDATE dbo.NguyenLieu
                SET TrangThaiSuDung = 0
                WHERE MaNguyenLieu = @Ma;
            ";

            using (SqlConnection conn =
                new SqlConnection(ConnectionString))
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add(
                    "@Ma", SqlDbType.VarChar, 20
                ).Value = ma;

                conn.Open();

                int rows = cmd.ExecuteNonQuery();

                if (rows == 0)
                {
                    throw new Exception(
                        "Không tìm thấy nguyên liệu cần ngừng sử dụng."
                    );
                }
            }
        }

        // 7. HÀM HỖ TRỢ TRUYỀN DỮ LIỆU DECIMAL
        private static void AddDecimal(
            SqlCommand cmd,
            string parameterName,
            decimal value)
        {
            SqlParameter p = cmd.Parameters.Add(
                parameterName,
                SqlDbType.Decimal
            );

            p.Precision = 18;
            p.Scale = 3;
            p.Value = value;
        }
    }
}
