using LI.Core.Common.Constants;
using LI.Core.Extensions;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace LI.Core.Globalization
{
    /// <summary>
    /// Culture helper class
    /// </summary>
    public static class CultureHelper
    {
        #region Member variables

        /// <summary>
        /// The valid culture code
        /// </summary>
        private static readonly List<string> ValidCultureCode = new List<string> { CultureCode.DutchNetherlands, CultureCode.EnglishUnitedStates, CultureCode.FrenchBelgium, CultureCode.DutchBelgium };

        #endregion

        #region Methods

        /// <summary>
        /// Determines whether the specified code is valid culture code.
        /// </summary>
        /// <param name="code">The code.</param>
        /// <returns>
        ///   <c>true</c> if the specified code is valid culture code; otherwise, <c>false</c>.
        /// </returns>
        public static bool IsValidCultureCode(string code)
        {
            return ValidCultureCode.Exists(x => string.Equals(x, code, StringComparison.OrdinalIgnoreCase));
        }

        /// <summary>
        /// Gets the name of the two letter ISO language.
        /// </summary>
        /// <param name="code">The code.</param>
        /// <returns>Returns two letter ISO language</returns>
        public static string GetTwoLetterIsoLanguageName(string code)
        {
            var cultureInfo = new CultureInfo(code, false);
            return cultureInfo.TwoLetterISOLanguageName;
        }

        /// <summary>
        /// Formats the number.
        /// </summary>
        /// <param name="cultureCode">The culture code.</param>
        /// <param name="number">The number.</param>
        /// <returns>Returns culture specific number format</returns>
        public static string FormatNumber(string cultureCode, int number)
        {
            return FormatNumber(cultureCode, number, null);
        }

        /// <summary>
        /// Formats the number.
        /// </summary>
        /// <param name="cultureCode">The culture code.</param>
        /// <param name="number">The number.</param>
        /// <param name="numberDecimalDigits">The number decimal digits.</param>
        /// <returns>Returns culture specific number format</returns>
        public static string FormatNumber(string cultureCode, int number, int? numberDecimalDigits)
        {
            var nfi = new CultureInfo(cultureCode, false).NumberFormat;
            nfi.NumberDecimalDigits = numberDecimalDigits ?? 0;
            return number.ToString("N", nfi);
        }

        /// <summary>
        /// Formats the number.
        /// </summary>
        /// <param name="cultureCode">The culture code.</param>
        /// <param name="number">The number.</param>
        /// <returns>
        /// Returns culture specific number format
        /// </returns>
        public static string FormatNumber(string cultureCode, decimal number)
        {
            return FormatNumber(cultureCode, number, null);
        }

        /// <summary>
        /// Formats the number.
        /// </summary>
        /// <param name="cultureCode">The culture code.</param>
        /// <param name="number">The number.</param>
        /// <param name="numberDecimalDigits">The number decimal digits.</param>
        /// <returns>Returns culture specific number format</returns>
        public static string FormatNumber(string cultureCode, decimal number, int? numberDecimalDigits)
        {
            NumberFormatInfo nfi = new CultureInfo(cultureCode, false).NumberFormat;
            nfi.NumberDecimalDigits = numberDecimalDigits ?? 2;
            return number.ToString("N", nfi);
        }

        /// <summary>
        /// Formats the number.
        /// </summary>
        /// <param name="cultureCode">The culture code.</param>
        /// <param name="number">The number.</param>
        /// <returns>
        /// Returns culture specific number format
        /// </returns>
        public static string FormatNumber(string cultureCode, float number)
        {
            return FormatNumber(cultureCode, number, null);
        }

        /// <summary>
        /// Formats the number.
        /// </summary>
        /// <param name="cultureCode">The culture code.</param>
        /// <param name="number">The number.</param>
        /// <param name="numberDecimalDigits">The number decimal digits.</param>
        /// <returns>Returns culture specific number format</returns>
        public static string FormatNumber(string cultureCode, float number, int? numberDecimalDigits)
        {
            NumberFormatInfo nfi = new CultureInfo(cultureCode, false).NumberFormat;
            nfi.NumberDecimalDigits = numberDecimalDigits ?? 2;
            return number.ToString("N", nfi);
        }

        /// <summary>
        /// Gets the short date.
        /// </summary>
        /// <param name="cultureCode">The culture code.</param>
        /// <param name="date">The date.</param>
        /// <returns>
        /// Returns culture specific short date
        /// </returns>
        public static string GetShortDate(string cultureCode, DateTime date)
        {
            return GetDateTime(cultureCode, date, "d");
        }

        /// <summary>
        /// Gets the short date time.
        /// </summary>
        /// <param name="cultureCode">The culture code.</param>
        /// <param name="date">The date.</param>
        /// <returns>
        /// Returns culture specific short date time
        /// </returns>
        public static string GetShortDateTime(string cultureCode, DateTime date)
        {
            return GetDateTime(cultureCode, date, "g");
        }

        /// <summary>
        /// Gets the long date time.
        /// </summary>
        /// <param name="cultureCode">The culture code.</param>
        /// <param name="date">The date.</param>
        /// <returns>
        /// Returns culture specific long date time
        /// </returns>
        public static string GetLongDateTime(string cultureCode, DateTime date)
        {
            return GetDateTime(cultureCode, date, "G");
        }

        /// <summary>
        /// Gets the abbreviated day names.
        /// </summary>
        /// <param name="cultureCode">The culture code.</param>
        /// <returns>
        /// Returns abbreviated day names
        /// </returns>
        public static ICollection<string> GetAbbreviatedDayNames(string cultureCode)
        {
            var dfi = GetDateTimeFormatInfo(cultureCode);
            return dfi.AbbreviatedDayNames;
        }

        /// <summary>
        /// Gets the date time.
        /// </summary>
        /// <param name="cultureCode">The culture code.</param>
        /// <param name="date">The date.</param>
        /// <param name="format">The format.</param>
        /// <returns>
        /// Returns culture specific date time format
        /// </returns>
        private static string GetDateTime(string cultureCode, DateTime date, string format)
        {
            //https://docs.microsoft.com/en-us/dotnet/standard/base-types/standard-date-and-time-format-strings?view=netcore-3.1
            var dfi = GetDateTimeFormatInfo(cultureCode);
            return date.ToString(format, dfi);
        }

        /// <summary>
        /// Gets the date time format information.
        /// </summary>
        /// <param name="cultureCode">The culture code.</param>
        /// <returns>
        /// Returns Date time format information
        /// </returns>
        private static DateTimeFormatInfo GetDateTimeFormatInfo(string cultureCode)
        {
            return new CultureInfo(cultureCode, false).DateTimeFormat;
        }

        /// <summary>
        /// Gets the currency symbol.
        /// </summary>
        /// <param name="cultureCode">The culture code.</param>
        /// <returns>
        /// Return currency symbol
        /// </returns>
        public static string GetCurrencySymbol(string cultureCode)
        {
            return new CultureInfo(cultureCode, false).NumberFormat.CurrencySymbol;
        }

        /// <summary>
        /// Gets the month names.
        /// </summary>
        /// <param name="cultureCode">The culture code.</param>
        /// <param name="monthNumbers">The month numbers.</param>
        /// <returns>
        /// Returns Dictionary
        /// </returns>
        public static Dictionary<short, string> GetMonthNames(string cultureCode, ICollection<short> monthNumbers)
        {
            var monthNames = new Dictionary<short, string>();
            var monthList = monthNumbers.Distinct();
            if (monthNumbers.HasItem())
            {
                for (short i = 1; i <= 12; i++)
                {
                    if (monthList.Contains(i))
                    {
                        var dateTimeFormatInfo = GetDateTimeFormatInfo(cultureCode);
                        foreach (var month in monthNumbers)
                        {
                            monthNames.Add(month, dateTimeFormatInfo.GetMonthName(month));

                        }
                    }
                }
            }
            return monthNames;
        }

        #endregion
    }
}
