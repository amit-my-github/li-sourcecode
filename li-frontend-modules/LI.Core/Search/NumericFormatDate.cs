using System;
using System.Globalization;
using System.Text.RegularExpressions;

namespace LI.Core.Search
{
    /// <summary>
    /// Numeric format date class
    /// </summary>
    public static class NumericFormatDate
    {
        #region Member variables

        /// <summary>
        /// The date format regex
        /// </summary>
        internal const string DateFormatRegex = "^([1-9]\\d{3})(((0[13578]|10|12)(0[1-9]|[12][0-9]|3[01]))|((0[469]|11)(0[1-9]|[12][0-9]|30))|((02)(0[1-9]|[12][0-9])))$";

        #endregion

        #region Methods

        /// <summary>
        /// Determines whether the specified publication date is valid.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <returns>
        /// Returns true if valid; otherwise false.
        /// </returns>
        public static bool IsValid(int value)
        {
            return Regex.IsMatch(value.ToString(CultureInfo.InvariantCulture), DateFormatRegex, RegexOptions.None, TimeSpan.FromSeconds(60));
        }

        #endregion

    }
}
