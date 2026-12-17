using System;
using System.Configuration;
using System.Security.Cryptography;
using System.Text;

namespace QuanLyQuanCaPhe.Functions
{
    // Mã hóa hai chiều (AES-256) để admin xem lại được mật khẩu.
    // Chỉ dùng để HIỂN THỊ cho admin; đăng nhập vẫn kiểm tra bằng BCrypt (PasswordHelper).
    internal static class PasswordVault
    {
        private const int KichThuocIV = 16;

        // Khóa mặc định dùng chung cho cả nhóm, nên không bắt buộc ai phải sửa App.config
        private const string KhoaMacDinh = "QuanLyQuanCaPhe-KhoaMacDinh-DoiNeuCan";

        // Ưu tiên khóa trong App.config (appSettings: PasswordVaultKey) nếu có, không có thì dùng khóa mặc định.
        // Khóa được băm SHA-256 thành 32 byte
        private static byte[] LayKhoa()
        {
            string bimat = ConfigurationManager.AppSettings["PasswordVaultKey"];
            if (string.IsNullOrEmpty(bimat))
                bimat = KhoaMacDinh;

            using (SHA256 sha = SHA256.Create())
                return sha.ComputeHash(Encoding.UTF8.GetBytes(bimat));
        }

        // Trả về Base64 của (IV + dữ liệu mã hóa). IV ngẫu nhiên mỗi lần nên cùng mật khẩu vẫn ra chuỗi khác nhau
        public static string Encrypt(string plain)
        {
            if (string.IsNullOrEmpty(plain))
                throw new ArgumentException("Mật khẩu không được để trống!");

            using (Aes aes = Aes.Create())
            {
                aes.Key = LayKhoa();
                aes.GenerateIV();

                byte[] data = Encoding.UTF8.GetBytes(plain);
                byte[] cipher;
                using (ICryptoTransform enc = aes.CreateEncryptor())
                    cipher = enc.TransformFinalBlock(data, 0, data.Length);

                byte[] kq = new byte[KichThuocIV + cipher.Length];
                Buffer.BlockCopy(aes.IV, 0, kq, 0, KichThuocIV);
                Buffer.BlockCopy(cipher, 0, kq, KichThuocIV, cipher.Length);
                return Convert.ToBase64String(kq);
            }
        }

        // Trả về null nếu rỗng, sai khóa hoặc dữ liệu hỏng
        public static string Decrypt(string base64)
        {
            if (string.IsNullOrEmpty(base64))
                return null;

            try
            {
                byte[] all = Convert.FromBase64String(base64);
                if (all.Length <= KichThuocIV)
                    return null;

                byte[] iv = new byte[KichThuocIV];
                Buffer.BlockCopy(all, 0, iv, 0, KichThuocIV);

                using (Aes aes = Aes.Create())
                {
                    aes.Key = LayKhoa();
                    aes.IV = iv;
                    using (ICryptoTransform dec = aes.CreateDecryptor())
                    {
                        byte[] plain = dec.TransformFinalBlock(all, KichThuocIV, all.Length - KichThuocIV);
                        return Encoding.UTF8.GetString(plain);
                    }
                }
            }
            catch (CryptographicException) { return null; }
            catch (FormatException) { return null; }
        }
    }
}
