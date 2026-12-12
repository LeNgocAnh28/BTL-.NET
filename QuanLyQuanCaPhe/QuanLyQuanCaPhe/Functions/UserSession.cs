using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyQuanCaPhe.Functions
{
    public static class UserSession
    {
        public static string MaNhanVien { get; set; }
        public static string TenNhanVien { get; set; }
        public static string TenTaiKhoan { get; set; }
        public static string MaVaiTro { get; set; }
        public static string TenVaiTro { get; set; }

        // Kiểm tra đã đăng nhập chưa
        public static bool IsLoggedIn
        {
            get 
            { 
                return !string.IsNullOrWhiteSpace(MaNhanVien); 
            }
        }

        // Xóa thông tin khi đăng xuất
        public static void Clear()
        {
            MaNhanVien = null;
            TenNhanVien = null;
            TenTaiKhoan = null;
            MaVaiTro = null;
            TenVaiTro = null;
        }
    }
}
