using System;
using System.Text.RegularExpressions;

namespace LI.BusinessLayer.Digibieb
{
    /// <summary>
    /// Library helper class
    /// </summary>
    public static class LibraryHelper
    {

        /// <summary>
        /// Determines whether the specified value is isbn.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <returns>
        /// Return true if it is 13 digit isbn number otherwise false
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Isbn")]
        public static bool IsIsbn(string value)
        {
            var r = new Regex(Core.Common.RegularExpressions.NumericRegex.IsbnNumber, RegexOptions.None, TimeSpan.FromSeconds(60));
            return !string.IsNullOrWhiteSpace(value) && r.IsMatch(value.Trim());
        }
    }
}
