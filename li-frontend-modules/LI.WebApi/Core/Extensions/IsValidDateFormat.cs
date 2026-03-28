using System;
using System.Globalization;

namespace LI.WebApi.Core.Extensions
{
    /// <summary>
    /// String extension class
    /// </summary>
    public static class StringExtension
    {
        #region Methods
        
        /// <summary>
        /// Determines whether given date string is valid date format for the specified allowed format.
        /// </summary>
        /// <param name="date">The date.</param>
        /// <param name="allowedDateFormat">The allowed date format.</param>
        /// <returns>
        ///   <c>true</c> if given date string is valid date format for the specified allowed format; otherwise, <c>false</c>.
        /// </returns>
        public static bool IsValidDateFormat(this string date, string[] allowedDateFormat)
        {
            return DateTime.TryParseExact(date, allowedDateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out var parsedFromDate);
        }

        /// <summary>
        /// Determines whether given date string is valid date format for the specified allowed format.
        /// </summary>
        /// <param name="date">The date.</param>
        /// <param name="allowedDateFormat">The allowed date format.</param>
        /// <param name="parsedFromDate">The parsed from date.</param>
        /// <returns>
        ///   <c>true</c> if given date string is valid date format for the specified allowed format; otherwise, <c>false</c>.
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1021:AvoidOutParameters", MessageId = "2#")]
        public static bool IsValidDateFormat(this string date, string[] allowedDateFormat, out DateTime parsedFromDate)
        {
            return DateTime.TryParseExact(date, allowedDateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out parsedFromDate);
        }

        #endregion
    }
}