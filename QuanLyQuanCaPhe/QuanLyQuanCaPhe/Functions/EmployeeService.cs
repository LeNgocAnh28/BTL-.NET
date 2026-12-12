using System;
using System.Data;
using System.Data.SqlClient;
using System.Text.RegularExpressions;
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

    // Nghiệp vụ nhân viên (FrmNhanVien). Nhân viên không bị xóa vì còn liên kết dữ liệu;
    // muốn ngừng sử dụng thì chuyển trạng thái NGHI_VIEC.
    internal static class EmployeeService
    {
        public const string DangLam = "DANG_LAM";
        public const string TamNghi = "TAM_NGHI";
        public const string NghiViec = "NGHI_VIEC";
        public static readonly string[] Statuses = { DangLam, TamNghi, NghiViec };

        private const string AdminRoleId = "VT01";

        // Tìm kiếm theo mã / họ tên / số điện thoại và lọc theo trạng thái
        public static DataTable Search(string keyword, string status)
        {
            keyword = (keyword ?? "").Trim();
            string like = "%" + keyword.Replace("[", "[[]")
                                       .Replace("%", "[%]")
                                       .Replace("_", "[_]") + "%";

            return DatabaseHelper.GetData(
                @"SELECT MaNhanVien, HoTen, SoDienThoai, NgaySinh, NgayVaoLam, TrangThaiLamViec
                  FROM dbo.NhanVien
                  WHERE (@kw = N'' OR MaNhanVien LIKE @like OR HoTen LIKE @like OR SoDienThoai LIKE @like)
                    AND (@st = '' OR TrangThaiLamViec = @st)
                  ORDER BY MaNhanVien",
                new SqlParameter("@kw", keyword),
                new SqlParameter("@like", like),
                new SqlParameter("@st", status ?? ""));
        }

        // Thêm mới hoặc cập nhật. Trả về mã nhân viên.
        public static string Save(EmployeeInfo e, bool isNew)
        {
            if (!AuthorizationService.HasPermission(Permission.ManageEmployees))
                throw new BusinessException("Bạn không có quyền quản lý nhân viên.");

            Validate(e);

            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                using (SqlTransaction tx = conn.BeginTransaction(IsolationLevel.Serializable))
                {
                    try
                    {
                        string id = isNew ? Insert(conn, tx, e) : Update(conn, tx, e);
                        tx.Commit();
                        return id;
                    }
                    catch (SqlException ex)
                    {
                        tx.Rollback();
                        if (ex.Number == 2627 || ex.Number == 2601)
                            throw new BusinessException("Số điện thoại đã được nhân viên khác sử dụng.");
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

        // ---------- Kiểm tra dữ liệu đầu vào ----------
        private static void Validate(EmployeeInfo e)
        {
            e.HoTen = Regex.Replace((e.HoTen ?? "").Trim(), @"\s+", " ");
            e.SoDienThoai = (e.SoDienThoai ?? "").Trim();

            if (e.HoTen.Length == 0)
                throw new BusinessException("Vui lòng nhập họ tên nhân viên.");
            if (e.HoTen.Length < 2 || e.HoTen.Length > 100 ||
                !Regex.IsMatch(e.HoTen, @"^[\p{L} .'-]+$"))
                throw new BusinessException("Họ tên không hợp lệ (chỉ gồm chữ cái và khoảng trắng, tối đa 100 ký tự).");

            if (!Regex.IsMatch(e.SoDienThoai, @"^0\d{9}$"))
                throw new BusinessException("Số điện thoại phải gồm 10 chữ số và bắt đầu bằng 0.");

            DateTime today = DateTime.Today;
            if (e.NgaySinh.Date > today.AddYears(-16))
                throw new BusinessException("Nhân viên phải đủ 16 tuổi trở lên.");
            if (e.NgayVaoLam.Date > today)
                throw new BusinessException("Ngày vào làm không được lớn hơn ngày hiện tại.");
            if (e.NgayVaoLam.Date < e.NgaySinh.Date.AddYears(16))
                throw new BusinessException("Ngày vào làm phải sau ngày nhân viên đủ 16 tuổi.");

            if (Array.IndexOf(Statuses, e.TrangThaiLamViec) < 0)
                throw new BusinessException("Trạng thái làm việc không hợp lệ.");
        }

        // ---------- Thêm / sửa (cùng một transaction) ----------
        private static string Insert(SqlConnection conn, SqlTransaction tx, EmployeeInfo e)
        {
            if (Scalar<int>(conn, tx,
                "SELECT COUNT(1) FROM dbo.NhanVien WITH (UPDLOCK, HOLDLOCK) WHERE SoDienThoai = @sdt",
                new SqlParameter("@sdt", e.SoDienThoai)) > 0)
                throw new BusinessException("Số điện thoại đã được nhân viên khác sử dụng.");

            int next = Scalar<int>(conn, tx,
                @"SELECT ISNULL(MAX(TRY_CAST(SUBSTRING(MaNhanVien, 3, 18) AS INT)), 0) + 1
                  FROM dbo.NhanVien WITH (UPDLOCK, HOLDLOCK)");
            string id = "NV" + next.ToString("000");

            Exec(conn, tx,
                @"INSERT INTO dbo.NhanVien (MaNhanVien, HoTen, SoDienThoai, NgaySinh, NgayVaoLam, TrangThaiLamViec)
                  VALUES (@id, @ten, @sdt, @ns, @nvl, @tt)",
                new SqlParameter("@id", id),
                new SqlParameter("@ten", e.HoTen),
                new SqlParameter("@sdt", e.SoDienThoai),
                new SqlParameter("@ns", e.NgaySinh.Date),
                new SqlParameter("@nvl", e.NgayVaoLam.Date),
                new SqlParameter("@tt", e.TrangThaiLamViec));
            return id;
        }

        private static string Update(SqlConnection conn, SqlTransaction tx, EmployeeInfo e)
        {
            if (Scalar<int>(conn, tx,
                "SELECT COUNT(1) FROM dbo.NhanVien WHERE MaNhanVien = @id",
                new SqlParameter("@id", e.MaNhanVien)) == 0)
                throw new BusinessException("Không tìm thấy nhân viên " + e.MaNhanVien + ".");

            if (Scalar<int>(conn, tx,
                "SELECT COUNT(1) FROM dbo.NhanVien WITH (UPDLOCK, HOLDLOCK) WHERE SoDienThoai = @sdt AND MaNhanVien <> @id",
                new SqlParameter("@sdt", e.SoDienThoai),
                new SqlParameter("@id", e.MaNhanVien)) > 0)
                throw new BusinessException("Số điện thoại đã được nhân viên khác sử dụng.");

            bool leaving = e.TrangThaiLamViec != DangLam;
            if (leaving)
            {
                if (e.MaNhanVien == UserSession.MaNhanVien)
                    throw new BusinessException("Không thể chuyển chính tài khoản đang đăng nhập sang trạng thái nghỉ.");

                // Không được làm mất Admin cuối cùng đang hoạt động
                bool isActiveAdmin = Scalar<int>(conn, tx,
                    @"SELECT COUNT(1) FROM dbo.TaiKhoan
                      WHERE MaNhanVien = @id AND MaVaiTro = @admin AND TrangThaiTaiKhoan = 1",
                    new SqlParameter("@id", e.MaNhanVien),
                    new SqlParameter("@admin", AdminRoleId)) > 0;
                if (isActiveAdmin)
                {
                    int others = Scalar<int>(conn, tx,
                        @"SELECT COUNT(1) FROM dbo.TaiKhoan
                          WHERE MaVaiTro = @admin AND TrangThaiTaiKhoan = 1 AND MaNhanVien <> @id",
                        new SqlParameter("@admin", AdminRoleId),
                        new SqlParameter("@id", e.MaNhanVien));
                    if (others == 0)
                        throw new BusinessException("Đây là Admin đang hoạt động cuối cùng, không thể cho nghỉ.");
                }
            }

            Exec(conn, tx,
                @"UPDATE dbo.NhanVien
                  SET HoTen = @ten, SoDienThoai = @sdt, NgaySinh = @ns, NgayVaoLam = @nvl, TrangThaiLamViec = @tt
                  WHERE MaNhanVien = @id",
                new SqlParameter("@id", e.MaNhanVien),
                new SqlParameter("@ten", e.HoTen),
                new SqlParameter("@sdt", e.SoDienThoai),
                new SqlParameter("@ns", e.NgaySinh.Date),
                new SqlParameter("@nvl", e.NgayVaoLam.Date),
                new SqlParameter("@tt", e.TrangThaiLamViec));

            // Nhân viên tạm nghỉ / nghỉ việc thì khóa luôn tài khoản (mở lại do Admin thực hiện ở tab Tài khoản)
            if (leaving)
                Exec(conn, tx,
                    "UPDATE dbo.TaiKhoan SET TrangThaiTaiKhoan = 0 WHERE MaNhanVien = @id",
                    new SqlParameter("@id", e.MaNhanVien));

            return e.MaNhanVien;
        }

        // ---------- Hàm trợ giúp chạy lệnh trong transaction ----------
        private static T Scalar<T>(SqlConnection conn, SqlTransaction tx, string sql, params SqlParameter[] p)
        {
            using (SqlCommand cmd = new SqlCommand(sql, conn, tx))
            {
                cmd.Parameters.AddRange(p);
                return (T)Convert.ChangeType(cmd.ExecuteScalar(), typeof(T));
            }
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
