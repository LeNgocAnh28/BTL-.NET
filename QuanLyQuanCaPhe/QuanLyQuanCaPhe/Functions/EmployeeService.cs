using System;
using System.Data;
using System.Data.SqlClient;
using QuanLyQuanCaPhe.Data;

namespace QuanLyQuanCaPhe.Functions
{
    internal class EmployeeInfo
    {
        public string MaNhanVien { get; set; }
        public string HoTen { get; set; }
        public string SoDienThoai { get; set; }
        public DateTime NgaySinh { get; set; }
        public DateTime NgayVaoLam { get; set; }
        public string TrangThaiLamViec { get; set; }
    }

    // Nghiệp vụ nhân viên: tìm kiếm, thêm mới, cập nhật và khóa tài khoản khi nhân viên nghỉ
    internal static class EmployeeService
    {
        public const string DangLam = "DANG_LAM";
        public const string TamNghi = "TAM_NGHI";
        public const string NghiViec = "NGHI_VIEC";

        private const string AdminRoleId = AccountService.AdminRoleId;

        // Tìm kiếm theo mã, họ tên hoặc số điện thoại và lọc theo trạng thái
        public static DataTable Search(string keyword, string status)
        {
            if (keyword == null)
                keyword = "";
            else
                keyword = keyword.Trim();

            if (status == null)
                status = "";

            string sql = @"SELECT MaNhanVien, HoTen, SoDienThoai, NgaySinh, NgayVaoLam, TrangThaiLamViec
                           FROM dbo.NhanVien
                           WHERE (@kw = N'' OR MaNhanVien LIKE N'%' + @kw + N'%'
                                            OR HoTen LIKE N'%' + @kw + N'%'
                                            OR SoDienThoai LIKE '%' + @kw + '%')
                             AND (@st = '' OR TrangThaiLamViec = @st)
                           ORDER BY MaNhanVien";

            return DatabaseHelper.GetData(sql,
                new SqlParameter("@kw", keyword),
                new SqlParameter("@st", status));
        }

        // Thêm mới hoặc cập nhật thông tin nhân viên (trả về mã nhân viên)
        public static string Save(EmployeeInfo nv, bool isNew)
        {
            if (AuthorizationService.HasPermission(Permission.ManageEmployees) == false)
                throw new Exception("Bạn không có quyền quản lý nhân viên.");
            AccountService.RequireValidSession();

            KiemTraDuLieu(nv);

            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                SqlTransaction tx = conn.BeginTransaction();
                try
                {
                    string maNV;
                    if (isNew == true)
                        maNV = ThemMoi(conn, tx, nv);
                    else
                        maNV = CapNhat(conn, tx, nv);

                    tx.Commit();
                    return maNV;
                }
                catch (SqlException ex)
                {
                    tx.Rollback();
                    if (ex.Number == 2627 || ex.Number == 2601)
                        throw new Exception("Số điện thoại đã được nhân viên khác sử dụng.");
                    throw;
                }
                catch
                {
                    tx.Rollback();
                    throw;
                }
            }
        }

        // Kiểm tra họ tên, số điện thoại, ngày sinh, ngày vào làm và trạng thái
        private static void KiemTraDuLieu(EmployeeInfo nv)
        {
            if (nv.HoTen == null)
                nv.HoTen = "";
            else
                nv.HoTen = nv.HoTen.Trim();

            if (nv.SoDienThoai == null)
                nv.SoDienThoai = "";
            else
                nv.SoDienThoai = nv.SoDienThoai.Trim();

            if (nv.HoTen.Length < 2 || nv.HoTen.Length > 100)
                throw new Exception("Họ tên nhân viên phải từ 2 đến 100 ký tự.");

            for (int i = 0; i < nv.HoTen.Length; i++)
            {
                char c = nv.HoTen[i];
                if (!char.IsLetter(c) && c != ' ' && c != '.' && c != '-' && c != '\'')
                    throw new Exception("Họ tên chỉ được chứa chữ cái và khoảng trắng.");
            }

            if (nv.SoDienThoai.Length != 10 || nv.SoDienThoai[0] != '0')
                throw new Exception("Số điện thoại phải gồm 10 chữ số và bắt đầu bằng số 0.");

            for (int i = 0; i < nv.SoDienThoai.Length; i++)
            {
                if (!char.IsDigit(nv.SoDienThoai[i]))
                    throw new Exception("Số điện thoại chỉ được chứa chữ số.");
            }

            DateTime today = DateTime.Today;
            if (nv.NgaySinh.Date > today.AddYears(-16))
                throw new Exception("Nhân viên phải đủ 16 tuổi trở lên.");
            if (nv.NgayVaoLam.Date > today)
                throw new Exception("Ngày vào làm không được lớn hơn ngày hiện tại.");
            if (nv.NgayVaoLam.Date < nv.NgaySinh.Date.AddYears(16))
                throw new Exception("Ngày vào làm phải sau ngày nhân viên đủ 16 tuổi.");

            if (nv.TrangThaiLamViec != DangLam && nv.TrangThaiLamViec != TamNghi && nv.TrangThaiLamViec != NghiViec)
                throw new Exception("Trạng thái làm việc không hợp lệ.");
        }

        public static string GetNextEmployeeId()
        {
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand(
                    "SELECT ISNULL(MAX(TRY_CAST(SUBSTRING(MaNhanVien, 3, 18) AS INT)), 0) + 1 " +
                    "FROM dbo.NhanVien WHERE MaNhanVien LIKE 'NV[0-9]%'",
                    conn);
                int next = Convert.ToInt32(cmd.ExecuteScalar());
                return "NV" + next.ToString("000");
            }
        }

        private static string ThemMoi(SqlConnection conn, SqlTransaction tx, EmployeeInfo nv)
        {
            SqlCommand cmdCheckSDT = new SqlCommand(
                "SELECT COUNT(1) FROM dbo.NhanVien WITH (UPDLOCK, HOLDLOCK) WHERE SoDienThoai = @sdt",
                conn, tx);
            cmdCheckSDT.Parameters.AddWithValue("@sdt", nv.SoDienThoai);
            if (Convert.ToInt32(cmdCheckSDT.ExecuteScalar()) > 0)
                throw new Exception("Số điện thoại đã được nhân viên khác sử dụng.");

            SqlCommand cmdMax = new SqlCommand(
                "SELECT ISNULL(MAX(TRY_CAST(SUBSTRING(MaNhanVien, 3, 18) AS INT)), 0) + 1 FROM dbo.NhanVien WITH (UPDLOCK, HOLDLOCK)",
                conn, tx);
            int next = Convert.ToInt32(cmdMax.ExecuteScalar());
            string id = "NV" + next.ToString("000");

            SqlCommand cmdInsert = new SqlCommand(
                @"INSERT INTO dbo.NhanVien (MaNhanVien, HoTen, SoDienThoai, NgaySinh, NgayVaoLam, TrangThaiLamViec)
                  VALUES (@id, @ten, @sdt, @ns, @nvl, @tt)",
                conn, tx);
            cmdInsert.Parameters.AddWithValue("@id", id);
            cmdInsert.Parameters.AddWithValue("@ten", nv.HoTen);
            cmdInsert.Parameters.AddWithValue("@sdt", nv.SoDienThoai);
            cmdInsert.Parameters.AddWithValue("@ns", nv.NgaySinh.Date);
            cmdInsert.Parameters.AddWithValue("@nvl", nv.NgayVaoLam.Date);
            cmdInsert.Parameters.AddWithValue("@tt", nv.TrangThaiLamViec);
            cmdInsert.ExecuteNonQuery();

            return id;
        }

        private static string CapNhat(SqlConnection conn, SqlTransaction tx, EmployeeInfo nv)
        {
            SqlCommand cmdTonTai = new SqlCommand(
                "SELECT COUNT(1) FROM dbo.NhanVien WHERE MaNhanVien = @id",
                conn, tx);
            cmdTonTai.Parameters.AddWithValue("@id", nv.MaNhanVien);
            if (Convert.ToInt32(cmdTonTai.ExecuteScalar()) == 0)
                throw new Exception("Không tìm thấy nhân viên " + nv.MaNhanVien + ".");

            SqlCommand cmdTrungSDT = new SqlCommand(
                "SELECT COUNT(1) FROM dbo.NhanVien WITH (UPDLOCK, HOLDLOCK) WHERE SoDienThoai = @sdt AND MaNhanVien <> @id",
                conn, tx);
            cmdTrungSDT.Parameters.AddWithValue("@sdt", nv.SoDienThoai);
            cmdTrungSDT.Parameters.AddWithValue("@id", nv.MaNhanVien);
            if (Convert.ToInt32(cmdTrungSDT.ExecuteScalar()) > 0)
                throw new Exception("Số điện thoại đã được nhân viên khác sử dụng.");

            bool nghiLam = (nv.TrangThaiLamViec != DangLam);
            if (nghiLam == true)
            {
                if (nv.MaNhanVien == UserSession.MaNhanVien)
                    throw new Exception("Không thể chuyển chính tài khoản đang đăng nhập sang trạng thái nghỉ.");

                SqlCommand cmdIsAdmin = new SqlCommand(
                    "SELECT COUNT(1) FROM dbo.TaiKhoan WHERE MaNhanVien = @id AND MaVaiTro = @admin AND TrangThaiTaiKhoan = 1",
                    conn, tx);
                cmdIsAdmin.Parameters.AddWithValue("@id", nv.MaNhanVien);
                cmdIsAdmin.Parameters.AddWithValue("@admin", AdminRoleId);
                bool laAdmin = Convert.ToInt32(cmdIsAdmin.ExecuteScalar()) > 0;

                if (laAdmin == true)
                {
                    SqlCommand cmdOtherAdmin = new SqlCommand(
                        "SELECT COUNT(1) FROM dbo.TaiKhoan WHERE MaVaiTro = @admin AND TrangThaiTaiKhoan = 1 AND MaNhanVien <> @id",
                        conn, tx);
                    cmdOtherAdmin.Parameters.AddWithValue("@admin", AdminRoleId);
                    cmdOtherAdmin.Parameters.AddWithValue("@id", nv.MaNhanVien);
                    if (Convert.ToInt32(cmdOtherAdmin.ExecuteScalar()) == 0)
                        throw new Exception("Đây là Admin đang hoạt động cuối cùng, không thể cho nghỉ.");
                }
            }

            SqlCommand cmdUpdate = new SqlCommand(
                @"UPDATE dbo.NhanVien
                  SET HoTen = @ten, SoDienThoai = @sdt, NgaySinh = @ns, NgayVaoLam = @nvl, TrangThaiLamViec = @tt
                  WHERE MaNhanVien = @id",
                conn, tx);
            cmdUpdate.Parameters.AddWithValue("@id", nv.MaNhanVien);
            cmdUpdate.Parameters.AddWithValue("@ten", nv.HoTen);
            cmdUpdate.Parameters.AddWithValue("@sdt", nv.SoDienThoai);
            cmdUpdate.Parameters.AddWithValue("@ns", nv.NgaySinh.Date);
            cmdUpdate.Parameters.AddWithValue("@nvl", nv.NgayVaoLam.Date);
            cmdUpdate.Parameters.AddWithValue("@tt", nv.TrangThaiLamViec);
            cmdUpdate.ExecuteNonQuery();

            // Nếu nhân viên nghỉ việc/tạm nghỉ thì tự khóa tài khoản đăng nhập
            if (nghiLam == true)
            {
                SqlCommand cmdKhoaTK = new SqlCommand(
                    "UPDATE dbo.TaiKhoan SET TrangThaiTaiKhoan = 0 WHERE MaNhanVien = @id",
                    conn, tx);
                cmdKhoaTK.Parameters.AddWithValue("@id", nv.MaNhanVien);
                cmdKhoaTK.ExecuteNonQuery();
            }

            return nv.MaNhanVien;
        }
    }
}
