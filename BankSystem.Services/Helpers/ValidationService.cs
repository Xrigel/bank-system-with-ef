using System.Globalization;
using System.Text.RegularExpressions;

namespace BankSystem.Services.Helpers
{
    public static class ValidatorService
    {
        public static bool IsCurrencyValid(this string currencyCode)
        {
            if (string.IsNullOrWhiteSpace(currencyCode))
            {
                return false;
            }

            return CultureInfo.GetCultures(CultureTypes.SpecificCultures)
                              .Select(culture => new RegionInfo(culture.LCID))
                              .Any(region => region.ISOCurrencySymbol.Equals(currencyCode, StringComparison.OrdinalIgnoreCase));
        }

        public static bool IsEmailValid(this string email)
        {
            if (string.IsNullOrWhiteSpace(email))
            {
                return false;
            }

            string emailPattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
            return Regex.IsMatch(email, emailPattern, RegexOptions.IgnoreCase);
        }
    }
}
