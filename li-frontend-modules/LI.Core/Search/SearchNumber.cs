using System;
using System.Globalization;

namespace LI.Core.Search
{
    /// <summary>
    /// Search number class
    /// </summary>
    public static class SearchNumber
    {
        #region Methods

        /// <summary>
        /// Formats the specified value.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <returns>Return formatted search number if structure is valid; otherwise empty string</returns>
        public static string Format(string value)
        {
            var formattedNumber = string.Empty;
            if (!string.IsNullOrWhiteSpace(value))
            {
                var parts = value.Split(Convert.ToChar(".", CultureInfo.InvariantCulture));
                if (parts.Length > 1)
                {
                    var innerParts = parts[parts.Length - 1].Trim().Split(Convert.ToChar(",", CultureInfo.InvariantCulture));
                    if (innerParts.Length > 1)
                    {
                        var year = innerParts[0].Trim();
                        var number = innerParts[1].Trim().Split(Convert.ToChar(" ", CultureInfo.InvariantCulture))[0].Trim();
                        formattedNumber = string.Format(CultureInfo.InvariantCulture, "{0}/{1}/{2}", parts[0].Trim().ToUpper(CultureInfo.InvariantCulture), year, number.PadLeft(6, Convert.ToChar("0", CultureInfo.InvariantCulture)));
                    }
                }
            }
            return formattedNumber;
        }
        
        #endregion
    }
}
