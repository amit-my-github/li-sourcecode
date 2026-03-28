using LI.Core.Common.RegularExpressions;
using System;
using System.Text.RegularExpressions;

namespace LI.Core.Search
{
    /// <summary>
    /// Case law number class
    /// </summary>
    public static class CaseLawNumber
    {
        /// <summary>
        /// Determines whether the specified value is case law number
        /// </summary>
        /// <param name="value">The value.</param>
        /// <returns>
        /// Returns true if the specified value is valid case law number; otherwise, false.
        /// </returns>
        public static bool IsMatch(string value)
        {
            return !string.IsNullOrWhiteSpace(value) && (Regex.IsMatch(value, NumberSearchRegex.EcliNumber, RegexOptions.None, TimeSpan.FromSeconds(60)) || Regex.IsMatch(value, NumberSearchRegex.VindplaatsNumber, RegexOptions.None, TimeSpan.FromSeconds(60)));
        }
    }
}
