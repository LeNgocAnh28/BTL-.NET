using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyQuanCaPhe.Functions
{
    internal class PasswordHelper
    {
        // Băm mật khẩu trước khi lưu vào CSDL
        public static string HashPassword(string password)
        {
            if (string.IsNullOrEmpty(password))
            {
                throw new ArgumentException("Mật khẩu không được để trống!");
            }
            return BCrypt.Net.BCrypt.HashPassword(password);
        }

        // Xác minh mật khẩu
        public static bool VerifyPassword(
            string password,
            string hashedPassword)
        {
            if (string.IsNullOrEmpty(password) ||
                string.IsNullOrEmpty(hashedPassword))
                return false;

            return BCrypt.Net.BCrypt.Verify(
                password, hashedPassword);
        }
    }
}
