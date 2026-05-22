using System.Globalization;

namespace DotnetApiTemplatev10.Extensions
{
    public static class DateTimeExtensions
    {
        public static long? GetTimestamp(this DateTime? dateTime)
        {
            if (dateTime == null) return null;

            long? timestamp = GetTimeStampValue(dateTime.Value);

            return timestamp;
        }
        public static long? GetTimestamp(this DateTime dateTime)
        {
            long? timestamp = GetTimeStampValue(dateTime);

            return timestamp;
        }
        private static long? GetTimeStampValue(DateTime dateTime)
        {
            DateTime utcDateTime = dateTime.ToUniversalTime();
            DateTime epoch = new(1970, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc);
            long timestamp = Convert.ToInt64((utcDateTime - epoch).TotalMilliseconds);

            return timestamp;
        }
        public static string? GetDateInString(this DateTime? dt, string format = "dd-MMM-yyyy")
        {
            if (dt == null)
            {
                return null;
            }
            return Convert.ToDateTime(dt).ToString(format);
        }
        public static string? GetDateTimeInString(this DateTime? dt)
        {
            if (dt == null)
            {
                return null;
            }
            return Convert.ToDateTime(dt).ToString("dd-MMM-yyyy hh:mm tt", new CultureInfo("en-US"));
        }
        public static string? GetTimeInString(this DateTime? dt)
        {
            if (dt == null)
            {
                return null;
            }
            return Convert.ToDateTime(dt).ToString("hh:mm tt");
        }
        public static string GetDateInString(this DateTime dt)
        {
            return Convert.ToDateTime(dt).ToString("dd-MMM-yyyy");
        }
        public static string GetDateTimeInString(this DateTime dt)
        {
            return Convert.ToDateTime(dt).ToString("dd-MMM-yyyy hh:mm tt");
        }
        public static string GetTimeInString(this DateTime dt)
        {
            return Convert.ToDateTime(dt).ToString("hh:mm tt");
        }
        public static DateTime? ConvertToLocalDateTime(this DateTime? UTC)
        {
            if (UTC == null) return null;

            TimeZoneInfo localZone = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");
            DateTime localDateTime = TimeZoneInfo.ConvertTimeFromUtc(UTC ?? default, localZone);
            return localDateTime;
        }
        public static string? GetAgeString(this DateTime? dob)
        {
            if (!dob.HasValue)
                return null;

            var birthDate = dob.Value;
            var now = DateTime.UtcNow;

            int years = now.Year - birthDate.Year;
            int months = now.Month - birthDate.Month;
            int days = now.Day - birthDate.Day;

            if (days < 0)
            {
                months--;
                days += DateTime.DaysInMonth(now.Year, now.Month - 1);
            }

            if (months < 0)
            {
                years--;
                months += 12;
            }

            var ageParts = new List<string>();
            if (years > 0) ageParts.Add($"{years} years");
            if (months > 0) ageParts.Add($"{months} months");
            if (days > 0) ageParts.Add($"{days} days");

            return string.Join(" ", ageParts);
        }
    }
}
