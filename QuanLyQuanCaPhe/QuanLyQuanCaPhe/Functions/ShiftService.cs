using System;
using System.Data;
using System.Data.SqlClient;
using QuanLyQuanCaPhe.Data;

namespace QuanLyQuanCaPhe.Functions
{
    internal class ShiftInfo
    {
        public string MaPhienCa { get; set; }
        public string MaCa { get; set; }
        public string TenCa { get; set; }
        public string TenNhanVienMo { get; set; }
        public DateTime ThoiGianMo { get; set; }
        public int SoHoaDon { get; set; }
        public decimal DoanhThu { get; set; }
    }

    // Xử lý phiên ca và danh mục loại ca (lớp thanh toán gọi GetCurrentShift để lấy MaPhienCa)
    internal static class ShiftService
    {
        // Lấy thông tin phiên ca đang mở hiện tại (trả về null nếu chưa có ca nào mở)
        public static ShiftInfo GetCurrentShift()
        {
            AccountService.RequireValidSession();
            if (!AuthorizationService.HasAnyPermission(Permission.OpenCloseShift, Permission.ViewShiftSessions))
            {
                throw new UnauthorizedAccessException("Bạn không có quyền xem phiên ca.");
            }
            string sql = @"SELECT TOP 1 p.MaPhienCa, p.MaCa, c.TenCa, p.ThoiGianMo, n.HoTen AS TenNhanVienMo,
                                  (SELECT COUNT(*) FROM dbo.HoaDon h
                                   WHERE h.MaPhienCa = p.MaPhienCa AND h.TrangThaiThanhToan = 'DA_THANH_TOAN') AS SoHD,
                                  (SELECT ISNULL(SUM(h.TongTien), 0) FROM dbo.HoaDon h
                                   WHERE h.MaPhienCa = p.MaPhienCa AND h.TrangThaiThanhToan = 'DA_THANH_TOAN') AS DoanhThu
                           FROM dbo.PhienCa p
                           INNER JOIN dbo.CaLamViec c ON c.MaCa = p.MaCa
                           INNER JOIN dbo.NhanVien n ON n.MaNhanVien = p.MaNhanVienMoCa
                           WHERE p.TrangThaiPhien = 'DANG_MO'";

            DataTable dt = DatabaseHelper.GetData(sql);
            if (dt.Rows.Count == 0)
                return null;

            DataRow r = dt.Rows[0];
            ShiftInfo info = new ShiftInfo();
            info.MaPhienCa = r["MaPhienCa"].ToString();
            info.MaCa = r["MaCa"].ToString();
            info.TenCa = r["TenCa"].ToString();
            info.TenNhanVienMo = r["TenNhanVienMo"].ToString();
            info.ThoiGianMo = Convert.ToDateTime(r["ThoiGianMo"]);
            info.SoHoaDon = Convert.ToInt32(r["SoHD"]);
            info.DoanhThu = Convert.ToDecimal(r["DoanhThu"]);
            return info;
        }

        public static bool HasOpenShift()
        {
            if (GetCurrentShift() != null)
                return true;
            return false;
        }

        // Đếm số phiếu gọi món chưa thanh toán (dùng để cảnh báo khi đóng ca)
        public static int CountOpenOrders()
        {
            object kq = DatabaseHelper.ExecuteScalar("SELECT COUNT(*) FROM dbo.PhieuGoiMon WHERE TrangThaiPhieu = 'DANG_MO'");
            return Convert.ToInt32(kq);
        }

        // Lấy danh sách lịch sử phiên ca
        public static DataTable GetSessions()
        {
            AccountService.RequireValidSession();
            AuthorizationService.RequirePermission(Permission.ViewShiftSessions);

            string sql = @"SELECT p.MaPhienCa, c.TenCa, nm.HoTen AS MoCa, p.ThoiGianMo,
                                  ISNULL(nd.HoTen, N'-') AS DongCa, p.ThoiGianDong, p.TrangThaiPhien,
                                  COUNT(h.MaHoaDon) AS SoHD, ISNULL(SUM(h.TongTien), 0) AS DoanhThu
                           FROM dbo.PhienCa p
                           INNER JOIN dbo.CaLamViec c ON c.MaCa = p.MaCa
                           INNER JOIN dbo.NhanVien nm ON nm.MaNhanVien = p.MaNhanVienMoCa
                           LEFT JOIN dbo.NhanVien nd ON nd.MaNhanVien = p.MaNhanVienDongCa
                           LEFT JOIN dbo.HoaDon h ON h.MaPhienCa = p.MaPhienCa AND h.TrangThaiThanhToan = 'DA_THANH_TOAN'
                           GROUP BY p.MaPhienCa, c.TenCa, nm.HoTen, p.ThoiGianMo, nd.HoTen, p.ThoiGianDong, p.TrangThaiPhien
                           ORDER BY p.ThoiGianMo DESC";

            return DatabaseHelper.GetData(sql);
        }

        // Mở phiên ca mới (tại 1 thời điểm chỉ mở tối đa 1 ca)
        public static string OpenShift(string maCa)
        {
            if (AuthorizationService.HasPermission(Permission.OpenCloseShift) == false)
                throw new Exception("Bạn không có quyền mở ca.");
            if (UserSession.IsLoggedIn == false)
                throw new Exception("Bạn chưa đăng nhập.");
            AccountService.RequireValidSession();
            if (string.IsNullOrEmpty(maCa))
                throw new Exception("Vui lòng chọn loại ca cần mở.");

            int tonTaiCa = Convert.ToInt32(DatabaseHelper.ExecuteScalar(
                "SELECT COUNT(1) FROM dbo.CaLamViec WHERE MaCa = @ca",
                new SqlParameter("@ca", maCa)));
            if (tonTaiCa == 0)
                throw new Exception("Loại ca không tồn tại.");

            ShiftInfo current = GetCurrentShift();
            if (current != null)
            {
                throw new Exception("Đang có ca " + current.MaPhienCa + " (" + current.TenCa
                    + ") mở từ " + current.ThoiGianMo.ToString("HH:mm dd/MM/yyyy")
                    + ". Hãy đóng ca này trước khi mở ca mới.");
            }

            // So sánh ngay trong SQL để cùng một đồng hồ (giờ server) với lúc đóng/mở ca
            int dongCaTuongLai = Convert.ToInt32(DatabaseHelper.ExecuteScalar(
                "SELECT COUNT(1) FROM dbo.PhienCa WHERE ThoiGianDong > DATEADD(MINUTE, 1, GETDATE())"));
            if (dongCaTuongLai > 0)
                throw new Exception("Thời gian hệ thống sớm hơn thời điểm đóng ca gần nhất, không thể mở ca mới.");

            string id = TaoMaPhienCa(maCa);
            try
            {
                DatabaseHelper.ExecuteNonQuery(
                    @"INSERT INTO dbo.PhienCa (MaPhienCa, MaCa, MaNhanVienMoCa, ThoiGianMo, TrangThaiPhien)
                      VALUES (@id, @ca, @nv, GETDATE(), 'DANG_MO')",
                    new SqlParameter("@id", id),
                    new SqlParameter("@ca", maCa),
                    new SqlParameter("@nv", UserSession.MaNhanVien));
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2601 || ex.Number == 2627)
                    throw new Exception("Đã có ca khác vừa được mở. Hãy làm mới để xem ca hiện tại.");
                throw;
            }
            return id;
        }

        private static string TaoMaPhienCa(string maCa)
        {
            string digits = "";
            for (int i = 0; i < maCa.Length; i++)
            {
                if (char.IsDigit(maCa[i]))
                    digits = digits + maCa[i];
            }

            string ngay = Convert.ToString(DatabaseHelper.ExecuteScalar("SELECT CONVERT(VARCHAR(8), GETDATE(), 112)"));
            string baseId = "PC" + ngay + digits;

            int used = Convert.ToInt32(DatabaseHelper.ExecuteScalar(
                "SELECT COUNT(1) FROM dbo.PhienCa WHERE MaPhienCa = @b OR MaPhienCa LIKE @b + '-%'",
                new SqlParameter("@b", baseId)));

            if (used == 0)
                return baseId;
            return baseId + "-" + (used + 1);
        }

        // Đóng phiên ca đang mở
        public static void CloseShift(string maPhienCa)
        {
            if (AuthorizationService.HasPermission(Permission.OpenCloseShift) == false)
                throw new Exception("Bạn không có quyền đóng ca.");
            if (UserSession.IsLoggedIn == false)
                throw new Exception("Bạn chưa đăng nhập.");
            AccountService.RequireValidSession();

            if (maPhienCa == null)
                maPhienCa = "";

            int rows = DatabaseHelper.ExecuteNonQuery(
                @"UPDATE dbo.PhienCa
                  SET TrangThaiPhien = 'DA_DONG', ThoiGianDong = GETDATE(), MaNhanVienDongCa = @nv
                  WHERE MaPhienCa = @id AND TrangThaiPhien = 'DANG_MO' AND GETDATE() >= ThoiGianMo",
                new SqlParameter("@id", maPhienCa),
                new SqlParameter("@nv", UserSession.MaNhanVien));

            if (rows == 0)
                throw new Exception("Phiên ca này không còn ở trạng thái đang mở (có thể đã được đóng).");
        }

        // Lấy danh sách loại ca
        public static DataTable GetShiftTypes()
        {
            string sql = @"SELECT MaCa, TenCa,
                                  LEFT(CONVERT(VARCHAR(8), GioBatDau, 108), 5) AS GioBatDau,
                                  LEFT(CONVERT(VARCHAR(8), GioKetThuc, 108), 5) AS GioKetThuc,
                                  TenCa + N' (' + LEFT(CONVERT(VARCHAR(8), GioBatDau, 108), 5) + N' - '
                                        + LEFT(CONVERT(VARCHAR(8), GioKetThuc, 108), 5) + N')' AS HienThi
                           FROM dbo.CaLamViec
                           ORDER BY GioBatDau";
            return DatabaseHelper.GetData(sql);
        }

        // Tự động sinh mã loại ca tiếp theo dạng CA04, CA05...
        public static string GetNextShiftTypeId()
        {
            int next = Convert.ToInt32(DatabaseHelper.ExecuteScalar(
                "SELECT ISNULL(MAX(TRY_CAST(SUBSTRING(MaCa, 3, 18) AS INT)), 0) + 1 FROM dbo.CaLamViec WHERE MaCa LIKE 'CA[0-9]%'"));
            return "CA" + next.ToString("00");
        }

        // Thêm mới hoặc cập nhật loại ca
        public static string SaveShiftType(string maCa, string tenCa, TimeSpan gioBatDau, TimeSpan gioKetThuc, bool isNew)
        {
            KiemTraQuyenLoaiCa();

            if (tenCa == null)
                tenCa = "";
            else
                tenCa = tenCa.Trim();

            if (tenCa.Length == 0)
                throw new Exception("Vui lòng nhập tên ca.");
            if (tenCa.Length > 50)
                throw new Exception("Tên ca tối đa 50 ký tự.");
            if (gioBatDau >= gioKetThuc)
                throw new Exception("Giờ bắt đầu phải nhỏ hơn giờ kết thúc.");

            string maLoaiTru = "";
            if (isNew == false && maCa != null)
                maLoaiTru = maCa;

            int trungTen = Convert.ToInt32(DatabaseHelper.ExecuteScalar(
                "SELECT COUNT(1) FROM dbo.CaLamViec WHERE TenCa = @ten AND MaCa <> @id",
                new SqlParameter("@ten", tenCa),
                new SqlParameter("@id", maLoaiTru)));
            if (trungTen > 0)
                throw new Exception("Tên ca đã tồn tại.");

            // Kiểm tra không chồng lấn khung giờ với các loại ca khác
            DataTable dt = DatabaseHelper.GetData(
                "SELECT MaCa, TenCa, GioBatDau, GioKetThuc FROM dbo.CaLamViec WHERE MaCa <> @id",
                new SqlParameter("@id", maLoaiTru));

            for (int i = 0; i < dt.Rows.Count; i++)
            {
                TimeSpan s = (TimeSpan)dt.Rows[i]["GioBatDau"];
                TimeSpan e = (TimeSpan)dt.Rows[i]["GioKetThuc"];
                if (gioBatDau < e && s < gioKetThuc)
                {
                    throw new Exception("Khung giờ bị trùng với " + dt.Rows[i]["TenCa"].ToString()
                        + " (" + s.ToString(@"hh\:mm") + " - " + e.ToString(@"hh\:mm") + ").");
                }
            }

            if (isNew == true)
            {
                string id = GetNextShiftTypeId();

                DatabaseHelper.ExecuteNonQuery(
                    "INSERT INTO dbo.CaLamViec (MaCa, TenCa, GioBatDau, GioKetThuc) VALUES (@id, @ten, @s, @e)",
                    new SqlParameter("@id", id),
                    new SqlParameter("@ten", tenCa),
                    new SqlParameter("@s", gioBatDau),
                    new SqlParameter("@e", gioKetThuc));
                return id;
            }

            int dangMo = Convert.ToInt32(DatabaseHelper.ExecuteScalar(
                "SELECT COUNT(1) FROM dbo.PhienCa WHERE MaCa = @id AND TrangThaiPhien = 'DANG_MO'",
                new SqlParameter("@id", maLoaiTru)));
            if (dangMo > 0)
                throw new Exception("Loại ca đang có phiên mở, hãy đóng ca trước khi sửa.");

            int rows = DatabaseHelper.ExecuteNonQuery(
                "UPDATE dbo.CaLamViec SET TenCa = @ten, GioBatDau = @s, GioKetThuc = @e WHERE MaCa = @id",
                new SqlParameter("@id", maLoaiTru),
                new SqlParameter("@ten", tenCa),
                new SqlParameter("@s", gioBatDau),
                new SqlParameter("@e", gioKetThuc));

            if (rows == 0)
                throw new Exception("Không tìm thấy loại ca " + maCa + ".");

            return maLoaiTru;
        }

        // Xóa loại ca chưa từng có phiên làm việc
        public static void DeleteShiftType(string maCa)
        {
            KiemTraQuyenLoaiCa();

            if (maCa == null)
                maCa = "";

            int daCoPhien = Convert.ToInt32(DatabaseHelper.ExecuteScalar(
                "SELECT COUNT(1) FROM dbo.PhienCa WHERE MaCa = @id",
                new SqlParameter("@id", maCa)));
            if (daCoPhien > 0)
                throw new Exception("Loại ca đã có phiên làm việc nên không thể xóa.");

            int rows = DatabaseHelper.ExecuteNonQuery(
                "DELETE FROM dbo.CaLamViec WHERE MaCa = @id",
                new SqlParameter("@id", maCa));
            if (rows == 0)
                throw new Exception("Không tìm thấy loại ca cần xóa.");
        }

        private static void KiemTraQuyenLoaiCa()
        {
            if (AuthorizationService.HasPermission(Permission.ManageShiftTypes) == false)
                throw new Exception("Chỉ Admin mới được quản lý danh mục loại ca.");
            AccountService.RequireValidSession();
        }
    }
}
