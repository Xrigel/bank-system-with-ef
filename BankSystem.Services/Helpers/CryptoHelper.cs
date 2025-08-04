using System.Security.Cryptography;
using System.Text;
using System.Globalization;

namespace BankSystem.Services.Helpers
{
    public static class CryptoHelper
    {
        public static string GenerateHash(this string input)
        {
            byte[] bytes = SHA256.HashData(Encoding.UTF8.GetBytes(input));
            StringBuilder builder = new StringBuilder();
            for (int i = 0; i < bytes.Length; i++)
            {
                builder.Append(bytes[i].ToString("x2", CultureInfo.InvariantCulture));
            }
            return builder.ToString();
        }
    }
}
