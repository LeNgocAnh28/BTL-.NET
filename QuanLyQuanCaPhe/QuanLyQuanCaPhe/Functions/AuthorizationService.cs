using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyQuanCaPhe.Functions
{
    // Khai báo các vai trò trong hệ thống
    public enum UserRole
    {
        Admin,
        ThuNgan,
        PhucVu,
        QuanLyKho
    }

    // Khai báo các quyền của hệ thống
    public enum Permission
    {
        ManageEmployees,
        ManageAccounts,
        ManageMenuGroups,
        ManageShiftTypes,
        ViewShiftSessions,
        ManageTables,
        ViewTableStatus,
        ManageIngredients,
        ManageRecipes,
        LookupRecipes,
        ManageUnconfirmedReceipts,
        CreateOrUpdateOrders,
        LookupOrders,
        ConfirmPreparation,
        CancelUnpreparedItems,
        CancelPreparedItems,
        CancelOrdersWithPreparedItems,
        PayInvoices,
        LookupInvoices,
        ViewRevenueByCashierAndShift,
        ViewWholeRestaurantRevenue,
        ViewBestSellingItems,
        ViewIngredientReports,
        OpenCloseShift,
        ViewInventoryWasteReports,
        ManageStocktaking,
        ViewStocktakingHistory
    }

    public static class AuthorizationService
    {
        // Danh sách quyền của Thu ngân
        private static readonly HashSet<Permission> CashierPermissions =
            new HashSet<Permission>
            {
                Permission.ViewShiftSessions,
                Permission.ViewTableStatus,
                Permission.LookupOrders,
                Permission.PayInvoices,
                Permission.LookupInvoices,
                Permission.ViewRevenueByCashierAndShift,
                Permission.OpenCloseShift
            };

        // Danh sách quyền của Phục vụ
        private static readonly HashSet<Permission> ServicePermissions =
            new HashSet<Permission>
            {
                Permission.ViewTableStatus,
                Permission.CreateOrUpdateOrders,
                Permission.LookupOrders,
                Permission.ConfirmPreparation,
                Permission.CancelUnpreparedItems
            };

        // Danh sách quyền của Quản lý kho
        private static readonly HashSet<Permission> WarehousePermissions =
            new HashSet<Permission>
            {
                Permission.ManageIngredients,
                Permission.LookupRecipes,
                Permission.ManageUnconfirmedReceipts,
                Permission.ViewIngredientReports,
                Permission.ViewInventoryWasteReports,
                Permission.ManageStocktaking,
                Permission.ViewStocktakingHistory
            };

        // Chuẩn hóa tên vai trò
        // Giúp nhận diện cả "Thu ngân", "THU NGAN", "thu ngân"
        private static string NormalizeRoleName(string roleName)
        {
            if (string.IsNullOrWhiteSpace(roleName))
                return "";

            string normalized = roleName.Trim().Normalize(
                NormalizationForm.FormD);

            StringBuilder result = new StringBuilder();

            foreach (char c in normalized)
            {
                if (CharUnicodeInfo.GetUnicodeCategory(c)
                    != UnicodeCategory.NonSpacingMark
                    && char.IsLetterOrDigit(c))
                {
                    result.Append(char.ToLowerInvariant(c));
                }
            }

            return result.ToString();
        }

        // Xác định vai trò của người đang đăng nhập
        private static bool TryGetCurrentRole(out UserRole role)
        {
            role = UserRole.Admin;

            if (!UserSession.IsLoggedIn)
                return false;

            return TryParseRole(UserSession.TenVaiTro, out role);
        }

        // Vai trò (theo tên) có được hệ thống hỗ trợ không - dùng cho màn hình đăng nhập
        public static bool IsKnownRole(string tenVaiTro)
        {
            UserRole role;
            return TryParseRole(tenVaiTro, out role);
        }

        // Chuyển tên vai trò thành UserRole (một nơi duy nhất để đăng nhập và phân quyền dùng chung)
        private static bool TryParseRole(string tenVaiTro, out UserRole role)
        {
            role = UserRole.Admin;

            string roleName = NormalizeRoleName(tenVaiTro);

            switch (roleName)
            {
                case "admin":
                case "quantrivien":
                    role = UserRole.Admin;
                    return true;

                case "thungan":
                case "nhanvienthungan":
                    role = UserRole.ThuNgan;
                    return true;

                case "phucvu":
                case "nhanvienphucvu":
                    role = UserRole.PhucVu;
                    return true;

                case "quanlykho":
                case "nhanvienquanlykho":
                    role = UserRole.QuanLyKho;
                    return true;

                default:
                    return false;
            }
        }

        // Hàm kiểm tra quyền
        public static bool HasPermission(Permission permission)
        {
            // Kiểm tra quyền có hợp lệ không
            if (!Enum.IsDefined(typeof(Permission), permission))
                return false;

            UserRole currentRole;

            // Chưa đăng nhập hoặc không xác định được vai trò
            if (!TryGetCurrentRole(out currentRole))
                return false;

            // Admin có toàn bộ quyền
            if (currentRole == UserRole.Admin)
                return true;

            // Kiểm tra quyền theo vai trò
            switch (currentRole)
            {
                case UserRole.ThuNgan:
                    return CashierPermissions.Contains(permission);

                case UserRole.PhucVu:
                    return ServicePermissions.Contains(permission);

                case UserRole.QuanLyKho:
                    return WarehousePermissions.Contains(permission);

                default:
                    return false;
            }
        }

        // Bắt buộc phải có quyền mới được thực hiện
        public static void RequirePermission(Permission permission)
        {
            if (!HasPermission(permission))
            {
                throw new UnauthorizedAccessException(
                    "Bạn không có quyền thực hiện chức năng này!"
                );
            }
        }

        // Kiểm tra nhiều quyền: Có ít nhất một quyền
        public static bool HasAnyPermission(
            params Permission[] permissions)
        {
            if (permissions == null || permissions.Length == 0)
                return false;

            foreach (Permission permission in permissions)
            {
                if (HasPermission(permission))
                    return true;
            }

            return false;
        }

        // Kiểm tra có tất cả các quyền
        public static bool HasAllPermissions(
            params Permission[] permissions)
        {
            if (permissions == null || permissions.Length == 0)
                return false;

            foreach (Permission permission in permissions)
            {
                if (!HasPermission(permission))
                    return false;
            }

            return true;
        }
    }
}
