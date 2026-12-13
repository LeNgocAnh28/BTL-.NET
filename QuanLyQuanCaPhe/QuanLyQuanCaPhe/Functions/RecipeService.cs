using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace QuanLyQuanCaPhe.Functions
{
    public class RecipeService
    {
        private readonly Func<SqlConnection> _connectionFactory;

        // Theo dữ liệu VaiTro của nhóm: VT01 = Admin, VT02 = Thu ngân,
        // VT03 = Phục vụ, VT04 = Quản lý kho.
        private const string ROLE_ADMIN = "VT01";
        private const string ROLE_SERVICE = "VT03";
        private const string ROLE_STOCK = "VT04";

        public RecipeService(Func<SqlConnection> connectionFactory)
        {
            if (connectionFactory == null)
                throw new ArgumentNullException("connectionFactory");

            _connectionFactory = connectionFactory;
        }

        // ============================================================
        // 1. ĐỌC CÔNG THỨC ĐỂ HIỂN THỊ TRÊN GIAO DIỆN
        // ============================================================


        public DataTable GetRecipeByMaMon(string maMon, string maVaiTro)
        {
            ValidateMaMon(maMon);
            EnsureCanReadRecipe(maVaiTro);

            using (SqlConnection connection = _connectionFactory())
            {
                if (connection == null)
                    throw new InvalidOperationException("DatabaseHelper không tạo được kết nối SQL Server.");

                connection.Open();
                return GetRecipeByMaMon(maMon, maVaiTro, connection, null);
            }
        }

        public DataTable GetRecipeByMaMon(
            string maMon,
            string maVaiTro,
            SqlConnection connection,
            SqlTransaction transaction)
        {
            ValidateMaMon(maMon);
            EnsureCanReadRecipe(maVaiTro);
            ValidateConnection(connection, transaction, false);

            const string sql = @"
            SELECT
                ct.MaCongThuc,
                ct.MaMon,
                m.TenMon,
                ctc.MaNguyenLieu,
                nl.TenNguyenLieu,
                nl.DonViTinh,
                ctc.DinhLuong,
                nl.TrangThaiSuDung,
                nl.SoLuongTon
            FROM dbo.CongThuc AS ct
            INNER JOIN dbo.Mon AS m
                ON m.MaMon = ct.MaMon
            INNER JOIN dbo.ChiTietCongThuc AS ctc
                ON ctc.MaCongThuc = ct.MaCongThuc
            INNER JOIN dbo.NguyenLieu AS nl
                ON nl.MaNguyenLieu = ctc.MaNguyenLieu
            WHERE ct.MaMon = @MaMon
            ORDER BY ctc.MaNguyenLieu;";

            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                command.Transaction = transaction;
                command.Parameters.Add("@MaMon", SqlDbType.VarChar, 20).Value = maMon.Trim();

                DataTable result = new DataTable("CongThuc");
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    result.Load(reader);
                }
                return result;
            }
        }


        public DataTable GetRecipeForProcessing(
            string maMon,
            int soLuongMon,
            string maVaiTro,
            SqlConnection connection,
            SqlTransaction transaction)
        {
            ValidateMaMon(maMon);
            if (soLuongMon <= 0)
                throw new ArgumentOutOfRangeException("soLuongMon", "Số lượng món phải lớn hơn 0.");

            EnsureCanReadRecipe(maVaiTro);
            ValidateConnection(connection, transaction, true);

            const string sql = @"
            SELECT
                ct.MaCongThuc,
                ct.MaMon,
                ctc.MaNguyenLieu,
                nl.TenNguyenLieu,
                nl.DonViTinh,
                ctc.DinhLuong AS DinhLuongMotDonVi,
                CAST(ctc.DinhLuong * @SoLuongMon AS DECIMAL(18,3)) AS SoLuongCanDung,
                nl.SoLuongTon,
                nl.TrangThaiSuDung
            FROM dbo.CongThuc AS ct WITH (HOLDLOCK)
            INNER JOIN dbo.ChiTietCongThuc AS ctc WITH (HOLDLOCK)
                ON ctc.MaCongThuc = ct.MaCongThuc
            INNER JOIN dbo.NguyenLieu AS nl WITH (HOLDLOCK)
                ON nl.MaNguyenLieu = ctc.MaNguyenLieu
            WHERE ct.MaMon = @MaMon
            ORDER BY ctc.MaNguyenLieu;";

            using (SqlCommand command = new SqlCommand(sql, connection, transaction))
            {
                command.Parameters.Add("@MaMon", SqlDbType.VarChar, 20).Value = maMon.Trim();
                command.Parameters.Add("@SoLuongMon", SqlDbType.Int).Value = soLuongMon;

                DataTable result = new DataTable("NguyenLieuCanDung");
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    result.Load(reader);
                }
                return result;
            }
        }


        public DataTable GetActiveIngredients(string maVaiTro)
        {
            EnsureCanManageRecipe(maVaiTro);

            const string sql = @"
            SELECT
                MaNguyenLieu,
                TenNguyenLieu,
                DonViTinh,
                SoLuongTon,
                MucTonToiThieu
            FROM dbo.NguyenLieu
            WHERE TrangThaiSuDung = 1
            ORDER BY TenNguyenLieu;";

            using (SqlConnection connection = _connectionFactory())
            {
                if (connection == null)
                    throw new InvalidOperationException("DatabaseHelper không tạo được kết nối SQL Server.");

                connection.Open();
                using (SqlCommand command = new SqlCommand(sql, connection))
                {
                    DataTable result = new DataTable("NguyenLieu");
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        result.Load(reader);
                    }
                    return result;
                }
            }
        }

        // ============================================================
        // 2. LƯU / TẠO / CẬP NHẬT CÔNG THỨC
        // ============================================================


        public string SaveRecipe(string maMon, DataTable chiTietCongThuc, string maVaiTro)
        {
            EnsureCanManageRecipe(maVaiTro);
            ValidateMaMon(maMon);
            ReadAndValidateRecipeLines(chiTietCongThuc);

            using (SqlConnection connection = _connectionFactory())
            {
                if (connection == null)
                    throw new InvalidOperationException("DatabaseHelper không tạo được kết nối SQL Server.");

                connection.Open();
                using (SqlTransaction transaction = connection.BeginTransaction(IsolationLevel.Serializable))
                {
                    try
                    {
                        string maCongThuc = SaveRecipe(
                            maMon, chiTietCongThuc, maVaiTro, connection, transaction);

                        transaction.Commit();
                        return maCongThuc;
                    }
                    catch
                    {
                        try
                        {
                            if (transaction.Connection != null)
                                transaction.Rollback();
                        }
                        catch
                        {
                            // Giữ nguyên lỗi gốc để UI ghi nhận nguyên nhân chính.
                        }
                        throw;
                    }
                }
            }
        }


        public string SaveRecipe(
            string maMon,
            DataTable chiTietCongThuc,
            string maVaiTro,
            SqlConnection connection,
            SqlTransaction transaction)
        {
            EnsureCanManageRecipe(maVaiTro);
            ValidateMaMon(maMon);
            ValidateConnection(connection, transaction, true);

            List<RecipeLine> lines = ReadAndValidateRecipeLines(chiTietCongThuc);
            EnsureMenuExists(maMon, connection, transaction);

            string maCongThuc = GetRecipeIdByMaMon(maMon, connection, transaction);

            if (String.IsNullOrEmpty(maCongThuc))
            {
                maCongThuc = GenerateNextRecipeId(connection, transaction);

                const string insertHeader = @"
                INSERT INTO dbo.CongThuc (MaCongThuc, MaMon)
                VALUES (@MaCongThuc, @MaMon);";

                using (SqlCommand command = new SqlCommand(insertHeader, connection, transaction))
                {
                    command.Parameters.Add("@MaCongThuc", SqlDbType.VarChar, 20).Value = maCongThuc;
                    command.Parameters.Add("@MaMon", SqlDbType.VarChar, 20).Value = maMon.Trim();
                    command.ExecuteNonQuery();
                }
            }
            else
            {
                // Xóa các dòng cũ trong cùng transaction, sau đó thêm lại danh sách mới.
                // Nếu có lỗi ở bất kỳ dòng nào, transaction bên ngoài phải Rollback.
                const string deleteDetails = @"
                DELETE FROM dbo.ChiTietCongThuc
                WHERE MaCongThuc = @MaCongThuc;";

                using (SqlCommand command = new SqlCommand(deleteDetails, connection, transaction))
                {
                    command.Parameters.Add("@MaCongThuc", SqlDbType.VarChar, 20).Value = maCongThuc;
                    command.ExecuteNonQuery();
                }
            }

            const string insertDetail = @"
            INSERT INTO dbo.ChiTietCongThuc (MaCongThuc, MaNguyenLieu, DinhLuong)
            VALUES (@MaCongThuc, @MaNguyenLieu, @DinhLuong);";

            foreach (RecipeLine line in lines)
            {
                EnsureIngredientIsActive(line.MaNguyenLieu, connection, transaction);

                using (SqlCommand command = new SqlCommand(insertDetail, connection, transaction))
                {
                    command.Parameters.Add("@MaCongThuc", SqlDbType.VarChar, 20).Value = maCongThuc;
                    command.Parameters.Add("@MaNguyenLieu", SqlDbType.VarChar, 20).Value = line.MaNguyenLieu;

                    SqlParameter quantityParameter = command.Parameters.Add("@DinhLuong", SqlDbType.Decimal);
                    quantityParameter.Precision = 18;
                    quantityParameter.Scale = 3;
                    quantityParameter.Value = line.DinhLuong;

                    command.ExecuteNonQuery();
                }
            }

            return maCongThuc;
        }

        // ============================================================
        // 3. HÀM KIỂM TRA / SINH MÃ / VALIDATION NỘI BỘ
        // ============================================================

        private static string GetRecipeIdByMaMon(
            string maMon,
            SqlConnection connection,
            SqlTransaction transaction)
        {
            const string sql = @"
            SELECT MaCongThuc
            FROM dbo.CongThuc WITH (UPDLOCK, HOLDLOCK)
            WHERE MaMon = @MaMon;";

            using (SqlCommand command = new SqlCommand(sql, connection, transaction))
            {
                command.Parameters.Add("@MaMon", SqlDbType.VarChar, 20).Value = maMon.Trim();
                object value = command.ExecuteScalar();
                return value == null || value == DBNull.Value ? null : Convert.ToString(value);
            }
        }

        private static string GenerateNextRecipeId(
            SqlConnection connection,
            SqlTransaction transaction)
        {
            // Dữ liệu mẫu của nhóm đang dùng CT001, CT002... CT040.
            // Khóa range trong transaction Serializable để giảm nguy cơ sinh trùng mã.
            const string sql = @"
            SELECT ISNULL(MAX(TRY_CONVERT(INT, SUBSTRING(MaCongThuc, 3, 18))), 0) + 1
            FROM dbo.CongThuc WITH (UPDLOCK, HOLDLOCK)
            WHERE MaCongThuc LIKE 'CT[0-9]%';";

            using (SqlCommand command = new SqlCommand(sql, connection, transaction))
            {
                int nextNumber = Convert.ToInt32(command.ExecuteScalar());
                return "CT" + nextNumber.ToString("D3");
            }
        }

        private static void EnsureMenuExists(
            string maMon,
            SqlConnection connection,
            SqlTransaction transaction)
        {
            const string sql = @"
            SELECT COUNT(1)
            FROM dbo.Mon WITH (UPDLOCK, HOLDLOCK)
            WHERE MaMon = @MaMon;";

            using (SqlCommand command = new SqlCommand(sql, connection, transaction))
            {
                command.Parameters.Add("@MaMon", SqlDbType.VarChar, 20).Value = maMon.Trim();
                int count = Convert.ToInt32(command.ExecuteScalar());
                if (count == 0)
                    throw new InvalidOperationException("Mã món không tồn tại trong bảng Mon.");
            }
        }

        private static void EnsureIngredientIsActive(
            string maNguyenLieu,
            SqlConnection connection,
            SqlTransaction transaction)
        {
            const string sql = @"
            SELECT TrangThaiSuDung
            FROM dbo.NguyenLieu WITH (UPDLOCK, HOLDLOCK)
            WHERE MaNguyenLieu = @MaNguyenLieu;";

            using (SqlCommand command = new SqlCommand(sql, connection, transaction))
            {
                command.Parameters.Add("@MaNguyenLieu", SqlDbType.VarChar, 20).Value = maNguyenLieu;
                object value = command.ExecuteScalar();

                if (value == null || value == DBNull.Value)
                    throw new InvalidOperationException("Nguyên liệu " + maNguyenLieu + " không tồn tại.");

                if (!Convert.ToBoolean(value))
                    throw new InvalidOperationException("Nguyên liệu " + maNguyenLieu + " đã ngừng sử dụng.");
            }
        }

        private static List<RecipeLine> ReadAndValidateRecipeLines(DataTable details)
        {
            if (details == null)
                throw new ArgumentNullException("chiTietCongThuc");

            if (!details.Columns.Contains("MaNguyenLieu") || !details.Columns.Contains("DinhLuong"))
            {
                throw new ArgumentException(
                    "DataTable công thức phải có hai cột MaNguyenLieu và DinhLuong.",
                    "chiTietCongThuc");
            }

            List<RecipeLine> lines = new List<RecipeLine>();
            HashSet<string> seenIngredients = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            foreach (DataRow row in details.Rows)
            {
                if (row.RowState == DataRowState.Deleted)
                    continue;

                string maNguyenLieu = Convert.ToString(row["MaNguyenLieu"]);
                if (String.IsNullOrWhiteSpace(maNguyenLieu))
                    throw new ArgumentException("Mỗi dòng công thức phải chọn nguyên liệu.");

                maNguyenLieu = maNguyenLieu.Trim();
                if (!seenIngredients.Add(maNguyenLieu))
                    throw new ArgumentException("Nguyên liệu " + maNguyenLieu + " bị chọn trùng trong cùng công thức.");

                decimal dinhLuong;
                try
                {
                    dinhLuong = Convert.ToDecimal(row["DinhLuong"]);
                }
                catch (Exception)
                {
                    throw new ArgumentException("Định lượng của nguyên liệu " + maNguyenLieu + " không hợp lệ.");
                }

                if (dinhLuong <= 0)
                    throw new ArgumentException("Định lượng nguyên liệu phải lớn hơn 0.");

                lines.Add(new RecipeLine(maNguyenLieu, dinhLuong));
            }

            if (lines.Count == 0)
                throw new ArgumentException("Một công thức phải có ít nhất một dòng nguyên liệu hợp lệ.");

            return lines;
        }

        private static void ValidateMaMon(string maMon)
        {
            if (String.IsNullOrWhiteSpace(maMon))
                throw new ArgumentException("Mã món không được để trống.", "maMon");
        }

        private static void EnsureCanReadRecipe(string maVaiTro)
        {
            string role = (maVaiTro ?? String.Empty).Trim().ToUpperInvariant();
            if (role != ROLE_ADMIN && role != ROLE_SERVICE && role != ROLE_STOCK)
            {
                throw new UnauthorizedAccessException(
                    "Vai trò hiện tại không có quyền tra cứu công thức chế biến.");
            }
        }

        private static void EnsureCanManageRecipe(string maVaiTro)
        {
            string role = (maVaiTro ?? String.Empty).Trim().ToUpperInvariant();
            if (role != ROLE_ADMIN)
            {
                throw new UnauthorizedAccessException(
                    "Chỉ Admin (VT01) được tạo hoặc cập nhật công thức chế biến.");
            }
        }

        private static void ValidateConnection(
            SqlConnection connection,
            SqlTransaction transaction,
            bool transactionRequired)
        {
            if (connection == null)
                throw new ArgumentNullException("connection");

            if (connection.State != ConnectionState.Open)
                throw new InvalidOperationException("SqlConnection phải được mở trước khi gọi RecipeService.");

            if (transactionRequired && transaction == null)
                throw new ArgumentNullException("transaction", "Nghiệp vụ này phải dùng transaction chung.");

            if (transaction != null && transaction.Connection != connection)
                throw new ArgumentException("SqlTransaction phải thuộc đúng SqlConnection được truyền vào.");
        }

        private class RecipeLine
        {
            public string MaNguyenLieu { get; private set; }
            public decimal DinhLuong { get; private set; }

            public RecipeLine(string maNguyenLieu, decimal dinhLuong)
            {
                MaNguyenLieu = maNguyenLieu;
                DinhLuong = dinhLuong;
            }
        }
    }
}
