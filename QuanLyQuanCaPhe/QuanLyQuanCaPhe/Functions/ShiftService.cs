using System;
using System.Data;
using System.Data.SqlClient;
using System.Text.RegularExpressions;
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

    // Xử lý phiên ca và danh mục loại ca (FrmQuanLyCa).
    // Lớp thanh toán gọi GetCurrentShift() để lấy MaPhienCa khi lập hóa đơn.
    internal static class ShiftService
    {
        // ---------- Phiên ca đang mở (dùng chung cho thanh toán) ----------
        // Trả về null nếu hiện không có ca nào đang mở
        public static ShiftInfo GetCurrentShift()
        {
            DataTable dt = DatabaseHelper.GetData(
                @"SELECT TOP 1 p.MaPhienCa, p.MaCa, c.TenCa, p.ThoiGianMo, n.HoTen AS TenNhanVienMo,
                         (SELECT COUNT(*) FROM dbo.HoaDon h
                           WHERE h.MaPhienCa = p.MaPhienCa AND h.TrangThaiThanhToan = 'DA_THANH_TOAN') AS SoHD,
                         (SELECT ISNULL(SUM(h.TongTien), 0) FROM dbo.HoaDon h
                           WHERE h.MaPhienCa = p.MaPhienCa AND h.TrangThaiThanhToan = 'DA_THANH_TOAN') AS DoanhThu
                  FROM dbo.PhienCa p
                  JOIN dbo.CaLamViec c ON c.MaCa = p.MaCa
                  JOIN dbo.NhanVien n ON n.MaNhanVien = p.MaNhanVienMoCa
                  WHERE p.TrangThaiPhien = 'DANG_MO'");

            if (dt.Rows.Count == 0)
                return null;

            DataRow r = dt.Rows[0];
            return new ShiftInfo
            {
                MaPhienCa = (string)r["MaPhienCa"],
                MaCa = (string)r["MaCa"],
                TenCa = (string)r["TenCa"],
                TenNhanVienMo = (string)r["TenNhanVienMo"],
                ThoiGianMo = (DateTime)r["ThoiGianMo"],
                SoHoaDon = Convert.ToInt32(r["SoHD"]),
                DoanhThu = Convert.ToDecimal(r["DoanhThu"])
            };
        }

        public static bool HasOpenShift()
        {
            return GetCurrentShift() != null;
        }

        // Số phiếu gọi món chưa thanh toán (để cảnh báo khi đóng ca)
        public static int CountOpenOrders()
        {
            return Convert.ToInt32(DatabaseHelper.ExecuteScalar(
                "SELECT COUNT(*) FROM dbo.PhieuGoiMon WHERE TrangThaiPhieu = 'DANG_MO'"));
        }

        // ---------- Lịch sử phiên ca ----------
        public static DataTable GetSessions()
        {
            return DatabaseHelper.GetData(
                @"SELECT p.MaPhienCa, c.TenCa, nm.HoTen AS MoCa, p.ThoiGianMo,
                         ISNULL(nd.HoTen, N'-') AS DongCa, p.ThoiGianDong, p.TrangThaiPhien,
                         COUNT(h.MaHoaDon) AS SoHD, ISNULL(SUM(h.TongTien), 0) AS DoanhThu
                  FROM dbo.PhienCa p
                  JOIN dbo.CaLamViec c ON c.MaCa = p.MaCa
                  JOIN dbo.NhanVien nm ON nm.MaNhanVien = p.MaNhanVienMoCa
                  LEFT JOIN dbo.NhanVien nd ON nd.MaNhanVien = p.MaNhanVienDongCa
                  LEFT JOIN dbo.HoaDon h ON h.MaPhienCa = p.MaPhienCa AND h.TrangThaiThanhToan = 'DA_THANH_TOAN'
                  GROUP BY p.MaPhienCa, c.TenCa, nm.HoTen, p.ThoiGianMo, nd.HoTen, p.ThoiGianDong, p.TrangThaiPhien
                  ORDER BY p.ThoiGianMo DESC");
        }

        // ---------- Mở ca ----------
        // Quy tắc: chỉ một ca được mở tại một thời điểm; người mở ca phải có quyền mở/đóng ca (Admin, Thu ngân)
        public static string OpenShift(string maCa)
        {
            if (!AuthorizationService.HasPermission(Permission.OpenCloseShift))
                throw new BusinessException("Bạn không có quyền mở ca.");
            if (!UserSession.IsLoggedIn)
                throw new BusinessException("Bạn chưa đăng nhập.");
            if (string.IsNullOrEmpty(maCa))
                throw new BusinessException("Vui lòng chọn loại ca cần mở.");

            if (Convert.ToInt32(DatabaseHelper.ExecuteScalar(
                    "SELECT COUNT(1) FROM dbo.CaLamViec WHERE MaCa = @ca",
                    new SqlParameter("@ca", maCa))) == 0)
                throw new BusinessException("Loại ca không tồn tại.");

            ShiftInfo current = GetCurrentShift();
            if (current != null)
                throw new BusinessException(string.Format(
                    "Đang có ca {0} ({1}) mở từ {2:HH:mm dd/MM/yyyy}. Hãy đóng ca này trước khi mở ca mới.",
                    current.MaPhienCa, current.TenCa, current.ThoiGianMo));

            // Phiên mới không được bắt đầu trước thời điểm đóng của phiên trước (tránh chồng lấn)
            object lastClose = DatabaseHelper.ExecuteScalar(
                "SELECT MAX(ThoiGianDong) FROM dbo.PhienCa");
            if (lastClose != null && lastClose != DBNull.Value &&
                (DateTime)lastClose > DateTime.Now.AddMinutes(1))
                throw new BusinessException("Thời gian hệ thống sớm hơn thời điểm đóng ca gần nhất, không thể mở ca mới.");

            string id = GenerateSessionId(maCa);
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
                // Hai máy cùng bấm mở ca một lúc: chỉ mục UX_PhienCa_MotCaMo chặn lại
                if (ex.Number == 2601 || ex.Number == 2627)
                    throw new BusinessException("Đã có ca khác vừa được mở. Hãy làm mới để xem ca hiện tại.");
                throw;
            }
            return id;
        }

        private static string GenerateSessionId(string maCa)
        {
            string digits = Regex.Replace(maCa, "[^0-9]", "");
            string baseId = "PC" + Convert.ToString(DatabaseHelper.ExecuteScalar(
                "SELECT CONVERT(VARCHAR(8), GETDATE(), 112)")) + digits;

            int used = Convert.ToInt32(DatabaseHelper.ExecuteScalar(
                "SELECT COUNT(1) FROM dbo.PhienCa WHERE MaPhienCa = @b OR MaPhienCa LIKE @b + '-%'",
                new SqlParameter("@b", baseId)));
            return used == 0 ? baseId : baseId + "-" + (used + 1);
        }

        // ---------- Đóng ca ----------
        public static void CloseShift(string maPhienCa)
        {
            if (!AuthorizationService.HasPermission(Permission.OpenCloseShift))
                throw new BusinessException("Bạn không có quyền đóng ca.");
            if (!UserSession.IsLoggedIn)
                throw new BusinessException("Bạn chưa đăng nhập.");

            int rows = DatabaseHelper.ExecuteNonQuery(
                @"UPDATE dbo.PhienCa
                  SET TrangThaiPhien = 'DA_DONG', ThoiGianDong = GETDATE(), MaNhanVienDongCa = @nv
                  WHERE MaPhienCa = @id AND TrangThaiPhien = 'DANG_MO' AND GETDATE() >= ThoiGianMo",
                new SqlParameter("@id", maPhienCa ?? ""),
                new SqlParameter("@nv", UserSession.MaNhanVien));

            if (rows == 0)
                throw new BusinessException("Phiên ca này không còn ở trạng thái đang mở (có thể đã được đóng).");
        }

        // ---------- Danh mục loại ca ----------
        // GioBatDau/GioKetThuc trả về dạng chuỗi HH:mm để hiển thị
        public static DataTable GetShiftTypes()
        {
            return DatabaseHelper.GetData(
                @"SELECT MaCa, TenCa,
                         LEFT(CONVERT(VARCHAR(8), GioBatDau, 108), 5) AS GioBatDau,
                         LEFT(CONVERT(VARCHAR(8), GioKetThuc, 108), 5) AS GioKetThuc,
                         TenCa + N' (' + LEFT(CONVERT(VARCHAR(8), GioBatDau, 108), 5) + N' - '
                               + LEFT(CONVERT(VARCHAR(8), GioKetThuc, 108), 5) + N')' AS HienThi
                  FROM dbo.CaLamViec
                  ORDER BY GioBatDau");
        }

        // Thêm mới (isNew = true, maCa bỏ qua) hoặc cập nhật. Trả về mã ca.
        public static string SaveShiftType(string maCa, string tenCa,
                                           TimeSpan gioBatDau, TimeSpan gioKetThuc, bool isNew)
        {
            RequireManageTypes();

            tenCa = Regex.Replace((tenCa ?? "").Trim(), @"\s+", " ");
            if (tenCa.Length == 0)
                throw new BusinessException("Vui lòng nhập tên ca.");
            if (tenCa.Length > 50)
                throw new BusinessException("Tên ca tối đa 50 ký tự.");
            if (gioBatDau >= gioKetThuc)
                throw new BusinessException("Giờ bắt đầu phải nhỏ hơn giờ kết thúc.");

            string excludeId = isNew ? "" : (maCa ?? "");

            if (Convert.ToInt32(DatabaseHelper.ExecuteScalar(
                    "SELECT COUNT(1) FROM dbo.CaLamViec WHERE TenCa = @ten AND MaCa <> @id",
                    new SqlParameter("@ten", tenCa),
                    new SqlParameter("@id", excludeId))) > 0)
                throw new BusinessException("Tên ca đã tồn tại.");

            // Các khung giờ không được chồng lấn nhau
            DataTable dt = DatabaseHelper.GetData(
                "SELECT MaCa, TenCa, GioBatDau, GioKetThuc FROM dbo.CaLamViec WHERE MaCa <> @id",
                new SqlParameter("@id", excludeId));
            foreach (DataRow r in dt.Rows)
            {
                TimeSpan s = (TimeSpan)r["GioBatDau"];
                TimeSpan e = (TimeSpan)r["GioKetThuc"];
                if (gioBatDau < e && s < gioKetThuc)
                    throw new BusinessException(string.Format(
                        "Khung giờ bị trùng với {0} ({1:hh\\:mm} - {2:hh\\:mm}).", r["TenCa"], s, e));
            }

            if (isNew)
            {
                int next = Convert.ToInt32(DatabaseHelper.ExecuteScalar(
                    "SELECT ISNULL(MAX(TRY_CAST(SUBSTRING(MaCa, 3, 18) AS INT)), 0) + 1 FROM dbo.CaLamViec"));
                string id = "CA" + next.ToString("00");
                DatabaseHelper.ExecuteNonQuery(
                    "INSERT INTO dbo.CaLamViec (MaCa, TenCa, GioBatDau, GioKetThuc) VALUES (@id, @ten, @s, @e)",
                    new SqlParameter("@id", id),
                    new SqlParameter("@ten", tenCa),
                    new SqlParameter("@s", gioBatDau),
                    new SqlParameter("@e", gioKetThuc));
                return id;
            }

            if (Convert.ToInt32(DatabaseHelper.ExecuteScalar(
                    "SELECT COUNT(1) FROM dbo.PhienCa WHERE MaCa = @id AND TrangThaiPhien = 'DANG_MO'",
                    new SqlParameter("@id", excludeId))) > 0)
                throw new BusinessException("Loại ca đang có phiên mở, hãy đóng ca trước khi sửa.");

            int rows = DatabaseHelper.ExecuteNonQuery(
                "UPDATE dbo.CaLamViec SET TenCa = @ten, GioBatDau = @s, GioKetThuc = @e WHERE MaCa = @id",
                new SqlParameter("@id", excludeId),
                new SqlParameter("@ten", tenCa),
                new SqlParameter("@s", gioBatDau),
                new SqlParameter("@e", gioKetThuc));
            if (rows == 0)
                throw new BusinessException("Không tìm thấy loại ca " + maCa + ".");
            return excludeId;
        }

        // Chỉ xóa được loại ca chưa từng có phiên làm việc
        public static void DeleteShiftType(string maCa)
        {
            RequireManageTypes();

            if (Convert.ToInt32(DatabaseHelper.ExecuteScalar(
                    "SELECT COUNT(1) FROM dbo.PhienCa WHERE MaCa = @id",
                    new SqlParameter("@id", maCa ?? ""))) > 0)
                throw new BusinessException("Loại ca đã có phiên làm việc nên không thể xóa.");

            int rows = DatabaseHelper.ExecuteNonQuery(
                "DELETE FROM dbo.CaLamViec WHERE MaCa = @id",
                new SqlParameter("@id", maCa ?? ""));
            if (rows == 0)
                throw new BusinessException("Không tìm thấy loại ca cần xóa.");
        }

        private static void RequireManageTypes()
        {
            if (!AuthorizationService.HasPermission(Permission.ManageShiftTypes))
                throw new BusinessException("Chỉ Admin mới được quản lý danh mục loại ca.");
        }
    }
}
