using System;

namespace Tinkering.Utils
{
    public static class DateTimeHelper
    {
        public static DateTime NormalizeToUtc(DateTime value)
        {
            return value.Kind switch
            {
                DateTimeKind.Utc => value,
                DateTimeKind.Local => value.ToUniversalTime(),
                _ => DateTime.SpecifyKind(value, DateTimeKind.Utc)
            };
        }

        public static DateTime StartOfDayUtc(DateTime utcDateTime)
        {
            var normalized = NormalizeToUtc(utcDateTime);
            return new DateTime(normalized.Year, normalized.Month, normalized.Day, 0, 0, 0, DateTimeKind.Utc);
        }

        public static DateTime StartOfMonthUtc(int year, int month)
        {
            return new DateTime(year, month, 1, 0, 0, 0, DateTimeKind.Utc);
        }
    }
}

