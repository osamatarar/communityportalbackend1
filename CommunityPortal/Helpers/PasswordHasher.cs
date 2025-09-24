using System.Text;
using System.Security.Cryptography;
namespace CommunityPortal.Helpers
{
    public static class PasswordHasher
    {
        public static string GenerateRandomPassword(int length = 12)
        {
            const string validChars = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ1234567890!@#$%^&*()";
            var password = new StringBuilder();
            using (var rng = RandomNumberGenerator.Create())
            {
                var byteBuffer = new byte[sizeof(uint)];

                while (password.Length < length)
                {
                    rng.GetBytes(byteBuffer);
                    var num = BitConverter.ToUInt32(byteBuffer, 0);
                    var idx = num % validChars.Length;
                    password.Append(validChars[(int)idx]);
                }
            }
            return password.ToString();
        }
        public static string HashPassword(string password)
        {
            using var sha256 = SHA256.Create();
            var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
            return Convert.ToBase64String(bytes);
        }

        public static bool VerifyPassword(string password, string storedHash)
        {
            var hashOfInput = HashPassword(password);
            return hashOfInput == storedHash;
        }
    }
}
