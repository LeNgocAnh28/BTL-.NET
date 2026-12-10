using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace QuanLyQuanCaPhe.Data
{
    public static class DatabaseHelper
    {
        // Lấy chuỗi kết nối
        private static string GetConnectionString()
        {
            return ConfigurationManager
                .ConnectionStrings["QuanLyQuanCaPhe"]
                .ConnectionString;
        }

        // Tạo kết nối CSDL
        public static SqlConnection GetConnection()
        {
            return new SqlConnection(GetConnectionString());
        }

        // Kiểm tra kết nối CSDL
        public static bool TestConnection()
        {
            try
            {
                using (SqlConnection conn = GetConnection())
                {
                    conn.Open();
                    return true;
                }
            }
            catch (Exception ex)
            {
                throw new Exception(
                    "Không thể kết nối CSDL: " + ex.Message);
            }
        }

        // Lấy dữ liệu dạng DataTable
        public static DataTable GetData(string sql,
            params SqlParameter[] parameters)
        {
            using (SqlConnection conn = GetConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
            {
                if (parameters != null)
                    cmd.Parameters.AddRange(parameters);

                DataTable dt = new DataTable();
                adapter.Fill(dt);

                return dt;
            }
        }

        // Thực hiện INSERT, UPDATE, DELETE
        public static int ExecuteNonQuery(string sql,
            params SqlParameter[] parameters)
        {
            using (SqlConnection conn = GetConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                if (parameters != null)
                    cmd.Parameters.AddRange(parameters);

                conn.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        // Thực hiện truy vấn trả về một giá trị
        public static object ExecuteScalar(string sql,
            params SqlParameter[] parameters)
        {
            using (SqlConnection conn = GetConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                if (parameters != null)
                    cmd.Parameters.AddRange(parameters);

                conn.Open();
                return cmd.ExecuteScalar();
            }
        }
    }
}
