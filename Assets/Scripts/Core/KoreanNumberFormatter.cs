using System;
using System.Globalization;

namespace OfficeWorker.Core
{
    public static class KoreanNumberFormatter
    {
        private static readonly string[] Units =
        {
            "", "만", "억", "조", "경", "해", "자", "양", "구", "간", "정", "재", "극"
        };

        public static string Format(double value, bool withWon = true)
        {
            string suffix = withWon ? "원" : string.Empty;
            if (double.IsNaN(value) || double.IsInfinity(value))
            {
                return "0" + suffix;
            }

            if (value == 0d)
            {
                return "0" + suffix;
            }

            string sign = value < 0d ? "-" : string.Empty;
            double abs = Math.Abs(value);

            if (abs < 10000d)
            {
                return sign + Math.Floor(abs).ToString("N0", CultureInfo.InvariantCulture) + suffix;
            }

            int unitIndex = (int)Math.Floor(Math.Log(abs, 10000d));
            if (unitIndex >= Units.Length)
            {
                return sign + abs.ToString("0.##E+0", CultureInfo.InvariantCulture) + suffix;
            }

            double scaled = abs / Math.Pow(10000d, unitIndex);
            if (scaled >= 10000d && unitIndex + 1 < Units.Length)
            {
                unitIndex++;
                scaled /= 10000d;
            }

            string numberPart = scaled >= 100d
                ? Math.Floor(scaled).ToString("N0", CultureInfo.InvariantCulture)
                : scaled.ToString("0.##", CultureInfo.InvariantCulture);

            return sign + numberPart + Units[unitIndex] + suffix;
        }
    }
}
