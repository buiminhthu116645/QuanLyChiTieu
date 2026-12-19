using System.Security.Cryptography;
using System.Text;

namespace QuanLyChiTieu.Common
{
    public static class SecurityHelper
    {
        // "123456" -> "8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92"
        public static string HashPassword(string password)
        {
            using (var sha = SHA256.Create())
            {
                byte[] bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(password));
                var sb = new StringBuilder();
                foreach (byte b in bytes) sb.Append(b.ToString("x2"));   // x2 = chữ thường
                return sb.ToString();
            }
        }
    }
}
