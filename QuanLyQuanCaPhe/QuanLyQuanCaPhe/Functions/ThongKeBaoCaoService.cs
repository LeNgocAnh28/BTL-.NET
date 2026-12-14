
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
    }
}
