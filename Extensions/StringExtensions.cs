using System.Globalization;
using System.Net;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace DotnetApiTemplatev10.Extensions
{
    public static class StringExtensions
    {
        private static readonly Dictionary<string, string> LanguageMap =
        new(StringComparer.OrdinalIgnoreCase)
        {
            ["English"] = "en",
            ["Hindi"] = "hi",
            ["Arabic"] = "ar",
            ["Spanish"] = "es"
        };
        public static string DecodeUrl(this string url)
        {
            return WebUtility.UrlDecode(url);
        }
        public static string RemoveAllSpecialCharacters(this string Input)
        {
            return Regex.Replace(Input, "[^a-zA-Z0-9]", "");
        }
        public static string Serialize<T>(this T obj)
        {
            return JsonSerializer.Serialize(obj);
        }
        public static T? DeSerialize<T>(this string str)
        {
            return JsonSerializer.Deserialize<T>(str);
        }
        public static string GetCashCreditPaymentTypeInString(this int? Id)
        {
            return Id == 1 ? "Cash" : Id == 2 ? "Credit" : "";
        }
        public static bool IsValidEmail(this string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return false;

            try
            {
                email = Regex.Replace(email, @"(@)(.+)$", DomainMapper, RegexOptions.None, TimeSpan.FromMilliseconds(200));

                return Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.IgnoreCase, TimeSpan.FromMilliseconds(250));
            }
            catch (RegexMatchTimeoutException)
            {
                return false;
            }
            catch (ArgumentException)
            {
                return false;
            }

            static string DomainMapper(Match match)
            {
                var idn = new IdnMapping();

                string domainName = match.Groups[2].Value;
                try
                {
                    domainName = idn.GetAscii(domainName);
                }
                catch (ArgumentException)
                {
                    throw new Exception("Invalid email format");
                }
                return match.Groups[1].Value + domainName;
            }
        }
        public static bool IsValidMobileNumber(this string mobileNumber)
        {
            if (string.IsNullOrWhiteSpace(mobileNumber))
                return false;

            return Regex.IsMatch(mobileNumber, @"^\+\d{1,3}\d{10}$");
        }
        public static string GetTranslationEmbeddedLanguage(this string FullLanguageName)
        {
            if (string.IsNullOrWhiteSpace(FullLanguageName))
                throw new ArgumentException("Language cannot be null or empty");

            if (LanguageMap.TryGetValue(FullLanguageName, out var code))
                return code;

            throw new NotSupportedException($"{FullLanguageName} is currently not supported");
        }
    }
}
