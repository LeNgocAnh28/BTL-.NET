using System;
using System.Data;
using System.Data.SqlClient;
using System.Text.RegularExpressions;
using QuanLyQuanCaPhe.Data;

namespace QuanLyQuanCaPhe.Functions
{
    // Nghiệp vụ tài khoản (FrmTaiKhoan): cấp tài khoản, đổi vai trò, khóa/mở, đặt lại mật khẩu.
    // Mọi thao tác đều kiểm tra quyền ở đây, không chỉ ẩn nút trên giao diện.
    internal static class AccountService
    {
        private const string AdminRoleId = "VT01";

        // ---------- Truy vấn ----------
        public static DataTable GetAccounts(string keyword, string maVaiTro)
        {
            keyword = (keyword ?? "").Trim();
            string like = "%" + keyword.Replace("[", "[[]")
                                       .Replace("%", "[%]")
                                       .Replace("_", "[_]") + "%";

            return DatabaseHelper.GetData(
                @"SELECT t.MaTaiKhoan, t.TenDangNhap, n.MaNhanVien, n.HoTen, v.TenVaiTro,
                         CASE WHEN t.TrangThaiTaiKhoan = 1 THEN N'Hoạt động' ELSE N'Bị khóa' END AS TrangThai,
                         t.MaVaiTro, t.TrangThaiTaiKhoan
                  FROM dbo.TaiKhoan t
                  JOIN dbo.NhanVien n ON n.MaNhanVien = t.MaNhanVien
                  JOIN dbo.VaiTro v ON v.MaVaiTro = t.MaVaiTro
                  WHERE (@kw = N'' OR t.MaTaiKhoan LIKE @like OR t.TenDangNhap LIKE @like
                         OR n.HoTen LIKE @like OR n.MaNhanVien LIKE @like)
                    AND (@vt = '' OR t.MaVaiTro = @vt)
                  ORDER BY t.MaTaiKhoan",
                new SqlParameter("@kw", keyword),
                new SqlParameter("@like", like),
                new SqlParameter("@vt", maVaiTro ?? ""));
        }

        public static DataTable GetRoles()
        {
            return DatabaseHelper.GetData(
                "SELECT MaVaiTro, TenVaiTro FROM dbo.VaiTro ORDER BY MaVaiTro");
        }

        // Nhân viên đang làm việc và chưa có tài khoản
        public static DataTable GetEmployeesWithoutAccount()
        {
            return DatabaseHelper.GetData(
                @"SELECT n.MaNhanVien, n.MaNhanVien + N' - ' + n.HoTen AS HienThi
                  FROM dbo.NhanVien n
                  WHERE n.TrangThaiLamViec = 'DANG_LAM'
                    AND NOT EXISTS (SELECT 1 FROM dbo.TaiKhoan t WHERE t.MaNhanVien = n.MaNhanVien)
                  ORDER BY n.MaNhanVien");
        }

        // ---------- Cấp tài khoản ----------
        public static string CreateAccount(string maNhanVien, string tenDangNhap,
                                           string matKhau, string maVaiTro)
        {
            RequireManage();

            tenDangNhap = (tenDangNhap ?? "").Trim().ToLowerInvariant();
            if (string.IsNullOrEmpty(maNhanVien))
                throw new BusinessException("Vui lòng chọn nhân viên cần cấp tài khoản.");
            if (!Regex.IsMatch(tenDangNhap, @"^[a-z0-9._]{4,50}$"))
                throw new BusinessException("Tên đăng nhập gồm 4–50 ký tự: chữ thường không dấu, số, dấu chấm hoặc gạch dưới.");
            if (string.IsNullOrEmpty(maVaiTro))
                throw new BusinessException("Vui lòng chọn vai trò.");
            CheckPassword(matKhau);

            string hash = PasswordHelper.HashPassword(matKhau);

            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                using (SqlTransaction tx = conn.BeginTransaction(IsolationLevel.Serializable))
                {
                    try
                    {
                        object status = Scalar(conn, tx,
                            "SELECT TrangThaiLamViec FROM dbo.NhanVien WHERE MaNhanVien = @id",
                            new SqlParameter("@id", maNhanVien));
                        if (status == null || status == DBNull.Value)
                            throw new BusinessException("Không tìm thấy nhân viên " + maNhanVien + ".");
                        if ((string)status != EmployeeService.DangLam)
                            throw new BusinessException("Chỉ cấp tài khoản cho nhân viên đang làm việc.");

                        if (Count(conn, tx, "SELECT COUNT(1) FROM dbo.TaiKhoan WITH (UPDLOCK, HOLDLOCK) WHERE MaNhanVien = @id",
                                new SqlParameter("@id", maNhanVien)) > 0)
                            throw new BusinessException("Nhân viên này đã có tài khoản.");
                        if (Count(conn, tx, "SELECT COUNT(1) FROM dbo.TaiKhoan WITH (UPDLOCK, HOLDLOCK) WHERE TenDangNhap = @u",
                                new SqlParameter("@u", tenDangNhap)) > 0)
                            throw new BusinessException("Tên đăng nhập đã tồn tại.");
                        if (Count(conn, tx, "SELECT COUNT(1) FROM dbo.VaiTro WHERE MaVaiTro = @r",
                                new SqlParameter("@r", maVaiTro)) == 0)
                            throw new BusinessException("Vai trò không tồn tại.");

                        int next = Count(conn, tx,
                            @"SELECT ISNULL(MAX(TRY_CAST(SUBSTRING(MaTaiKhoan, 3, 18) AS INT)), 0) + 1
                              FROM dbo.TaiKhoan WITH (UPDLOCK, HOLDLOCK)");
                        string maTK = "TK" + next.ToString("000");

                        Exec(conn, tx,
                            @"INSERT INTO dbo.TaiKhoan (MaTaiKhoan, TenDangNhap, MatKhau, TrangThaiTaiKhoan, MaNhanVien, MaVaiTro)
                              VALUES (@tk, @u, @h, 1, @nv, @vt)",
                            new SqlParameter("@tk", maTK),
                            new SqlParameter("@u", tenDangNhap),
                            new SqlParameter("@h", hash),
                            new SqlParameter("@nv", maNhanVien),
                            new SqlParameter("@vt", maVaiTro));

                        tx.Commit();
                        return maTK;
                    }
                    catch (SqlException ex)
                    {
                        tx.Rollback();
                        if (ex.Number == 2627 || ex.Number == 2601)
                            throw new BusinessException("Tên đăng nhập hoặc nhân viên này đã có tài khoản.");
                        throw;
                    }
                    catch (Exception)
                    {
                        tx.Rollback();
                        throw;
                    }
                }
            }
        }

        // ---------- Đổi vai trò ----------
        public static void ChangeRole(string maTaiKhoan, string maVaiTro)
        {
            RequireManage();
            DataRow acc = GetAccountRow(maTaiKhoan);

            if (Count("SELECT COUNT(1) FROM dbo.VaiTro WHERE MaVaiTro = @r", new SqlParameter("@r", maVaiTro)) == 0)
                throw new BusinessException("Vai trò không tồn tại.");
            if ((string)acc["MaVaiTro"] == maVaiTro)
                throw new BusinessException("Tài khoản đã có vai trò này.");
            if ((string)acc["MaNhanVien"] == UserSession.MaNhanVien)
                throw new BusinessException("Không thể tự đổi vai trò của chính mình.");
            if ((string)acc["MaVaiTro"] == AdminRoleId && (bool)acc["TrangThaiTaiKhoan"])
                EnsureAnotherActiveAdmin(maTaiKhoan);

            DatabaseHelper.ExecuteNonQuery(
                "UPDATE dbo.TaiKhoan SET MaVaiTro = @r WHERE MaTaiKhoan = @tk",
                new SqlParameter("@r", maVaiTro),
                new SqlParameter("@tk", maTaiKhoan));
        }

        // ---------- Khóa / mở khóa ----------
        public static void SetActive(string maTaiKhoan, bool active)
        {
            RequireManage();
            DataRow acc = GetAccountRow(maTaiKhoan);

            if (active)
            {
                object st = DatabaseHelper.ExecuteScalar(
                    "SELECT TrangThaiLamViec FROM dbo.NhanVien WHERE MaNhanVien = @id",
                    new SqlParameter("@id", (string)acc["MaNhanVien"]));
                if ((string)st != EmployeeService.DangLam)
                    throw new BusinessException("Nhân viên đang tạm nghỉ/nghỉ việc, hãy chuyển trạng thái về DANG_LAM trước khi mở khóa.");
            }
            else
            {
                if ((string)acc["MaNhanVien"] == UserSession.MaNhanVien)
                    throw new BusinessException("Không thể tự khóa tài khoản đang đăng nhập.");
                if ((string)acc["MaVaiTro"] == AdminRoleId && (bool)acc["TrangThaiTaiKhoan"])
                    EnsureAnotherActiveAdmin(maTaiKhoan);
            }

            DatabaseHelper.ExecuteNonQuery(
                "UPDATE dbo.TaiKhoan SET TrangThaiTaiKhoan = @a WHERE MaTaiKhoan = @tk",
                new SqlParameter("@a", active),
                new SqlParameter("@tk", maTaiKhoan));
        }

        // ---------- Đặt lại mật khẩu (Admin) ----------
        public static void ResetPassword(string maTaiKhoan, string matKhauMoi)
        {
            RequireManage();
            GetAccountRow(maTaiKhoan);
            CheckPassword(matKhauMoi);

            DatabaseHelper.ExecuteNonQuery(
                "UPDATE dbo.TaiKhoan SET MatKhau = @h WHERE MaTaiKhoan = @tk",
                new SqlParameter("@h", PasswordHelper.HashPassword(matKhauMoi)),
                new SqlParameter("@tk", maTaiKhoan));
        }

        // ---------- Tự đổi mật khẩu (nút "Đổi mật khẩu" ở FrmMain gọi hàm này) ----------
        public static void ChangeOwnPassword(string matKhauCu, string matKhauMoi)
        {
            if (!UserSession.IsLoggedIn)
                throw new BusinessException("Bạn chưa đăng nhập.");

            object hash = DatabaseHelper.ExecuteScalar(
                "SELECT MatKhau FROM dbo.TaiKhoan WHERE MaNhanVien = @nv AND TrangThaiTaiKhoan = 1",
                new SqlParameter("@nv", UserSession.MaNhanVien));
            if (hash == null || !PasswordHelper.VerifyPassword(matKhauCu, (string)hash))
                throw new BusinessException("Mật khẩu hiện tại không đúng.");
            if (matKhauCu == matKhauMoi)
                throw new BusinessException("Mật khẩu mới phải khác mật khẩu hiện tại.");
            CheckPassword(matKhauMoi);

            DatabaseHelper.ExecuteNonQuery(
                "UPDATE dbo.TaiKhoan SET MatKhau = @h WHERE MaNhanVien = @nv",
                new SqlParameter("@h", PasswordHelper.HashPassword(matKhauMoi)),
                new SqlParameter("@nv", UserSession.MaNhanVien));
        }

        // ---------- Hàm nội bộ ----------
        private static void RequireManage()
        {
            if (!AuthorizationService.HasPermission(Permission.ManageAccounts))
                throw new BusinessException("Bạn không có quyền quản lý tài khoản.");
        }

        private static void CheckPassword(string password)
        {S
            string msg;
            if (string.IsNullOrWhiteSpace(password) || password.Length < 6)
            {
                throw new BusinessException("Mật khẩu phải có ít nhất 6 ký tự.");
            }
        }

        private static DataRow GetAccountRow(string maTaiKhoan)
        {
            DataTable dt = DatabaseHelper.GetData(
                "SELECT MaTaiKhoan, MaNhanVien, MaVaiTro, TrangThaiTaiKhoan FROM dbo.TaiKhoan WHERE MaTaiKhoan = @tk",
                new SqlParameter("@tk", maTaiKhoan ?? ""));
            if (dt.Rows.Count == 0)
                throw new BusinessException("Không tìm thấy tài khoản.");
            return dt.Rows[0];
        }

        private static void EnsureAnotherActiveAdmin(string excludeMaTaiKhoan)
        {
            int others = Count(
                @"SELECT COUNT(1) FROM dbo.TaiKhoan
                  WHERE MaVaiTro = @admin AND TrangThaiTaiKhoan = 1 AND MaTaiKhoan <> @tk",
                new SqlParameter("@admin", AdminRoleId),
                new SqlParameter("@tk", excludeMaTaiKhoan));
            if (others == 0)
                throw new BusinessException("Đây là Admin đang hoạt động cuối cùng, không thể khóa hoặc hạ quyền.");
        }

        private static int Count(string sql, params SqlParameter[] p)
        {
            return Convert.ToInt32(DatabaseHelper.ExecuteScalar(sql, p));
        }

        private static object Scalar(SqlConnection conn, SqlTransaction tx, string sql, params SqlParameter[] p)
        {
            using (SqlCommand cmd = new SqlCommand(sql, conn, tx))
            {
                cmd.Parameters.AddRange(p);
                return cmd.ExecuteScalar();
            }
        }

        private static int Count(SqlConnection conn, SqlTransaction tx, string sql, params SqlParameter[] p)
        {
            return Convert.ToInt32(Scalar(conn, tx, sql, p));
        }

        private static void Exec(SqlConnection conn, SqlTransaction tx, string sql, params SqlParameter[] p)
        {
            using (SqlCommand cmd = new SqlCommand(sql, conn, tx))
            {
                cmd.Parameters.AddRange(p);
                cmd.ExecuteNonQuery();
            }
        }
    }
}
