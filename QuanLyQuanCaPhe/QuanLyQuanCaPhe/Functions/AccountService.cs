using System;
using System.Data;
using System.Data.SqlClient;
using QuanLyQuanCaPhe.Data;

namespace QuanLyQuanCaPhe.Functions
{
    // Nghiệp vụ tài khoản: cấp tài khoản, đổi vai trò, khóa/mở khóa, đặt lại mật khẩu
    internal static class AccountService
    {
        private const string AdminRoleId = "VT01";

        public static DataTable GetAccounts(string keyword, string maVaiTro)
        {
            if (keyword == null)
                keyword = "";
            else
                keyword = keyword.Trim();

            if (maVaiTro == null)
                maVaiTro = "";

            string sql = @"SELECT t.MaTaiKhoan, t.TenDangNhap, t.MatKhau, n.MaNhanVien, n.HoTen, v.TenVaiTro,
                                  CASE WHEN t.TrangThaiTaiKhoan = 1 THEN N'Hoạt động' ELSE N'Bị khóa' END AS TrangThai,
                                  t.MaVaiTro, t.TrangThaiTaiKhoan
                           FROM dbo.TaiKhoan t
                           INNER JOIN dbo.NhanVien n ON n.MaNhanVien = t.MaNhanVien
                           INNER JOIN dbo.VaiTro v ON v.MaVaiTro = t.MaVaiTro
                           WHERE (@kw = N'' OR t.MaTaiKhoan LIKE N'%' + @kw + N'%'
                                            OR t.TenDangNhap LIKE N'%' + @kw + N'%'
                                            OR n.HoTen LIKE N'%' + @kw + N'%'
                                            OR n.MaNhanVien LIKE N'%' + @kw + N'%')
                             AND (@vt = '' OR t.MaVaiTro = @vt)
                           ORDER BY t.MaTaiKhoan";

            return DatabaseHelper.GetData(sql,
                new SqlParameter("@kw", keyword),
                new SqlParameter("@vt", maVaiTro));
        }

        public static DataTable GetRoles()
        {
            return DatabaseHelper.GetData("SELECT MaVaiTro, TenVaiTro FROM dbo.VaiTro ORDER BY MaVaiTro");
        }

        // Lấy danh sách nhân viên đang làm việc và chưa có tài khoản
        public static DataTable GetEmployeesWithoutAccount()
        {
            string sql = @"SELECT n.MaNhanVien, n.MaNhanVien + N' - ' + n.HoTen AS HienThi
                           FROM dbo.NhanVien n
                           WHERE n.TrangThaiLamViec = 'DANG_LAM'
                             AND NOT EXISTS (SELECT 1 FROM dbo.TaiKhoan t WHERE t.MaNhanVien = n.MaNhanVien)
                           ORDER BY n.MaNhanVien";

            return DatabaseHelper.GetData(sql);
        }

        // Kiểm tra tên đăng nhập hợp lệ (4-50 ký tự chữ thường, số, dấu chấm hoặc gạch dưới)
        private static bool TenDangNhapHopLe(string tenDN)
        {
            if (tenDN.Length < 4 || tenDN.Length > 50)
                return false;

            for (int i = 0; i < tenDN.Length; i++)
            {
                char c = tenDN[i];
                bool laChuThuong = (c >= 'a' && c <= 'z');
                bool laSo = (c >= '0' && c <= '9');
                if (!laChuThuong && !laSo && c != '.' && c != '_')
                    return false;
            }
            return true;
        }

        // Cấp tài khoản mới
        public static string CreateAccount(string maNhanVien, string tenDangNhap, string matKhau, string maVaiTro)
        {
            KiemTraQuyenQuanLy();

            if (tenDangNhap == null)
                tenDangNhap = "";
            else
                tenDangNhap = tenDangNhap.Trim().ToLower();

            if (string.IsNullOrEmpty(maNhanVien))
                throw new Exception("Vui lòng chọn nhân viên cần cấp tài khoản.");
            if (TenDangNhapHopLe(tenDangNhap) == false)
                throw new Exception("Tên đăng nhập gồm 4–50 ký tự: chữ thường không dấu, số, dấu chấm hoặc gạch dưới.");
            if (string.IsNullOrEmpty(maVaiTro))
                throw new Exception("Vui lòng chọn vai trò.");

            KiemTraMatKhau(matKhau);
            string hash = PasswordHelper.HashPassword(matKhau);

            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                SqlTransaction tx = conn.BeginTransaction();
                try
                {
                    SqlCommand cmdNV = new SqlCommand(
                        "SELECT TrangThaiLamViec FROM dbo.NhanVien WHERE MaNhanVien = @id",
                        conn, tx);
                    cmdNV.Parameters.AddWithValue("@id", maNhanVien);
                    object status = cmdNV.ExecuteScalar();

                    if (status == null || status == DBNull.Value)
                        throw new Exception("Không tìm thấy nhân viên " + maNhanVien + ".");
                    if (status.ToString() != EmployeeService.DangLam)
                        throw new Exception("Chỉ cấp tài khoản cho nhân viên đang làm việc.");

                    SqlCommand cmdCheckNV = new SqlCommand(
                        "SELECT COUNT(1) FROM dbo.TaiKhoan WITH (UPDLOCK, HOLDLOCK) WHERE MaNhanVien = @id",
                        conn, tx);
                    cmdCheckNV.Parameters.AddWithValue("@id", maNhanVien);
                    if (Convert.ToInt32(cmdCheckNV.ExecuteScalar()) > 0)
                        throw new Exception("Nhân viên này đã có tài khoản.");

                    SqlCommand cmdCheckUser = new SqlCommand(
                        "SELECT COUNT(1) FROM dbo.TaiKhoan WITH (UPDLOCK, HOLDLOCK) WHERE TenDangNhap = @u",
                        conn, tx);
                    cmdCheckUser.Parameters.AddWithValue("@u", tenDangNhap);
                    if (Convert.ToInt32(cmdCheckUser.ExecuteScalar()) > 0)
                        throw new Exception("Tên đăng nhập đã tồn tại.");

                    SqlCommand cmdCheckRole = new SqlCommand(
                        "SELECT COUNT(1) FROM dbo.VaiTro WHERE MaVaiTro = @r",
                        conn, tx);
                    cmdCheckRole.Parameters.AddWithValue("@r", maVaiTro);
                    if (Convert.ToInt32(cmdCheckRole.ExecuteScalar()) == 0)
                        throw new Exception("Vai trò không tồn tại.");

                    SqlCommand cmdMax = new SqlCommand(
                        "SELECT ISNULL(MAX(TRY_CAST(SUBSTRING(MaTaiKhoan, 3, 18) AS INT)), 0) + 1 FROM dbo.TaiKhoan WITH (UPDLOCK, HOLDLOCK)",
                        conn, tx);
                    int next = Convert.ToInt32(cmdMax.ExecuteScalar());
                    string maTK = "TK" + next.ToString("000");

                    SqlCommand cmdInsert = new SqlCommand(
                        @"INSERT INTO dbo.TaiKhoan (MaTaiKhoan, TenDangNhap, MatKhau, TrangThaiTaiKhoan, MaNhanVien, MaVaiTro)
                          VALUES (@tk, @u, @h, 1, @nv, @vt)",
                        conn, tx);
                    cmdInsert.Parameters.AddWithValue("@tk", maTK);
                    cmdInsert.Parameters.AddWithValue("@u", tenDangNhap);
                    cmdInsert.Parameters.AddWithValue("@h", hash);
                    cmdInsert.Parameters.AddWithValue("@nv", maNhanVien);
                    cmdInsert.Parameters.AddWithValue("@vt", maVaiTro);
                    cmdInsert.ExecuteNonQuery();

                    tx.Commit();
                    return maTK;
                }
                catch (SqlException ex)
                {
                    tx.Rollback();
                    if (ex.Number == 2627 || ex.Number == 2601)
                        throw new Exception("Tên đăng nhập hoặc nhân viên này đã có tài khoản.");
                    throw;
                }
                catch
                {
                    tx.Rollback();
                    throw;
                }
            }
        }

        // Đổi vai trò tài khoản
        public static void ChangeRole(string maTaiKhoan, string maVaiTro)
        {
            KiemTraQuyenQuanLy();
            DataRow acc = LayThongTinTaiKhoan(maTaiKhoan);

            int coVaiTro = Convert.ToInt32(DatabaseHelper.ExecuteScalar(
                "SELECT COUNT(1) FROM dbo.VaiTro WHERE MaVaiTro = @r",
                new SqlParameter("@r", maVaiTro)));
            if (coVaiTro == 0)
                throw new Exception("Vai trò không tồn tại.");

            if (acc["MaVaiTro"].ToString() == maVaiTro)
                throw new Exception("Tài khoản đã có vai trò này.");
            if (acc["MaNhanVien"].ToString() == UserSession.MaNhanVien)
                throw new Exception("Không thể tự đổi vai trò của chính mình.");
            if (acc["MaVaiTro"].ToString() == AdminRoleId && Convert.ToBoolean(acc["TrangThaiTaiKhoan"]) == true)
                KiemTraConAdminKhac(maTaiKhoan);

            DatabaseHelper.ExecuteNonQuery(
                "UPDATE dbo.TaiKhoan SET MaVaiTro = @r WHERE MaTaiKhoan = @tk",
                new SqlParameter("@r", maVaiTro),
                new SqlParameter("@tk", maTaiKhoan));
        }

        // Khóa hoặc mở khóa tài khoản
        public static void SetActive(string maTaiKhoan, bool active)
        {
            KiemTraQuyenQuanLy();
            DataRow acc = LayThongTinTaiKhoan(maTaiKhoan);

            if (active == true)
            {
                object st = DatabaseHelper.ExecuteScalar(
                    "SELECT TrangThaiLamViec FROM dbo.NhanVien WHERE MaNhanVien = @id",
                    new SqlParameter("@id", acc["MaNhanVien"].ToString()));
                if (st == null || st.ToString() != EmployeeService.DangLam)
                    throw new Exception("Nhân viên đang tạm nghỉ/nghỉ việc, hãy chuyển trạng thái về DANG_LAM trước khi mở khóa.");
            }
            else
            {
                if (acc["MaNhanVien"].ToString() == UserSession.MaNhanVien)
                    throw new Exception("Không thể tự khóa tài khoản đang đăng nhập.");
                if (acc["MaVaiTro"].ToString() == AdminRoleId && Convert.ToBoolean(acc["TrangThaiTaiKhoan"]) == true)
                    KiemTraConAdminKhac(maTaiKhoan);
            }

            DatabaseHelper.ExecuteNonQuery(
                "UPDATE dbo.TaiKhoan SET TrangThaiTaiKhoan = @a WHERE MaTaiKhoan = @tk",
                new SqlParameter("@a", active),
                new SqlParameter("@tk", maTaiKhoan));
        }

        // Admin đặt lại mật khẩu
        public static void ResetPassword(string maTaiKhoan, string matKhauMoi)
        {
            KiemTraQuyenQuanLy();
            LayThongTinTaiKhoan(maTaiKhoan);
            KiemTraMatKhau(matKhauMoi);

            DatabaseHelper.ExecuteNonQuery(
                "UPDATE dbo.TaiKhoan SET MatKhau = @h WHERE MaTaiKhoan = @tk",
                new SqlParameter("@h", PasswordHelper.HashPassword(matKhauMoi)),
                new SqlParameter("@tk", maTaiKhoan));
        }

        // Nhân viên tự đổi mật khẩu của mình
        public static void ChangeOwnPassword(string matKhauCu, string matKhauMoi)
        {
            if (UserSession.IsLoggedIn == false)
                throw new Exception("Bạn chưa đăng nhập.");

            object hash = DatabaseHelper.ExecuteScalar(
                "SELECT MatKhau FROM dbo.TaiKhoan WHERE MaNhanVien = @nv AND TrangThaiTaiKhoan = 1",
                new SqlParameter("@nv", UserSession.MaNhanVien));

            if (hash == null || !PasswordHelper.VerifyPassword(matKhauCu, hash.ToString()))
                throw new Exception("Mật khẩu hiện tại không đúng.");
            if (matKhauCu == matKhauMoi)
                throw new Exception("Mật khẩu mới phải khác mật khẩu hiện tại.");

            KiemTraMatKhau(matKhauMoi);

            DatabaseHelper.ExecuteNonQuery(
                "UPDATE dbo.TaiKhoan SET MatKhau = @h WHERE MaNhanVien = @nv",
                new SqlParameter("@h", PasswordHelper.HashPassword(matKhauMoi)),
                new SqlParameter("@nv", UserSession.MaNhanVien));
        }

        private static void KiemTraQuyenQuanLy()
        {
            if (AuthorizationService.HasPermission(Permission.ManageAccounts) == false)
                throw new Exception("Bạn không có quyền quản lý tài khoản.");
        }

        private static void KiemTraMatKhau(string password)
        {
            if (string.IsNullOrWhiteSpace(password) || password.Length < 6)
                throw new Exception("Mật khẩu phải có ít nhất 6 ký tự.");
        }

        private static DataRow LayThongTinTaiKhoan(string maTaiKhoan)
        {
            if (maTaiKhoan == null)
                maTaiKhoan = "";

            DataTable dt = DatabaseHelper.GetData(
                "SELECT MaTaiKhoan, MaNhanVien, MaVaiTro, TrangThaiTaiKhoan FROM dbo.TaiKhoan WHERE MaTaiKhoan = @tk",
                new SqlParameter("@tk", maTaiKhoan));
            if (dt.Rows.Count == 0)
                throw new Exception("Không tìm thấy tài khoản.");

            return dt.Rows[0];
        }

        private static void KiemTraConAdminKhac(string maTaiKhoanLoaiTru)
        {
            int soAdminKhac = Convert.ToInt32(DatabaseHelper.ExecuteScalar(
                @"SELECT COUNT(1) FROM dbo.TaiKhoan
                  WHERE MaVaiTro = @admin AND TrangThaiTaiKhoan = 1 AND MaTaiKhoan <> @tk",
                new SqlParameter("@admin", AdminRoleId),
                new SqlParameter("@tk", maTaiKhoanLoaiTru)));

            if (soAdminKhac == 0)
                throw new Exception("Đây là Admin đang hoạt động cuối cùng, không thể khóa hoặc hạ quyền.");
        }
    }
}
