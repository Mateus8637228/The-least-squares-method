using System;
using System.Globalization;
using System.Text.RegularExpressions;

namespace The_least_squares_method.Services
{
    /// <summary>
    /// Разбор чисел, введённых пользователем или прочитанных из файла.
    /// Поддерживает точку и запятую в качестве десятичного разделителя.
    /// </summary>
    public static class NumberParser
    {
        private static readonly Regex StrictInputPattern = new Regex(
            @"^-?\d+(?:[.,]\d+)?$",
            RegexOptions.Compiled | RegexOptions.CultureInvariant);

        /// <summary>
        /// Строгий разбор ручного ввода: только число вида "-12.5", "3,75", "0".
        /// Без пробелов, букв, экспоненты, плюса и лишних разделителей.
        /// </summary>
        public static bool TryParseStrict(string text, out double value)
        {
            value = 0;

            if (string.IsNullOrEmpty(text))
            {
                return false;
            }

            if (!StrictInputPattern.IsMatch(text))
            {
                return false;
            }

            string normalized = text.Replace(',', '.');

            if (!double.TryParse(
                    normalized,
                    NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint,
                    CultureInfo.InvariantCulture,
                    out value))
            {
                value = 0;
                return false;
            }

            if (double.IsNaN(value) || double.IsInfinity(value))
            {
                value = 0;
                return false;
            }

            return true;
        }

        public static bool TryParse(string text, out double value)
        {
            value = 0;

            if (text == null)
            {
                return false;
            }

            string s = text.Trim();

            // Неразрывные и тонкие пробелы, которые часто встречаются при копировании из Excel.
            s = s.Replace('\u00A0', ' ').Replace('\u202F', ' ').Replace('\u2009', ' ');
            s = s.Replace(" ", string.Empty);

            if (s.Length == 0)
            {
                return false;
            }

            bool hasComma = s.IndexOf(',') >= 0;
            bool hasDot = s.IndexOf('.') >= 0;

            if (hasComma && hasDot)
            {
                // Формат вида 1.234,56 (европейский) или 1,234.56 (английский).
                if (s.LastIndexOf(',') > s.LastIndexOf('.'))
                {
                    s = s.Replace(".", string.Empty).Replace(',', '.');
                }
                else
                {
                    s = s.Replace(",", string.Empty);
                }
            }
            else if (hasComma)
            {
                s = s.Replace(',', '.');
            }

            if (!double.TryParse(
                    s,
                    NumberStyles.Float,
                    CultureInfo.InvariantCulture,
                    out value))
            {
                return false;
            }

            if (double.IsNaN(value) || double.IsInfinity(value))
            {
                value = 0;
                return false;
            }

            return true;
        }
    }
}
