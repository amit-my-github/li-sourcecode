using LI.Core.Extensions;
using System;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace LI.Core.Search
{
    /// <summary>
    /// Case number class
    /// </summary>
    public static class CaseNumber
    {
        #region Methods

        /// <summary>
        /// Standardizes the specified case number.
        /// </summary>
        /// <param name="caseNumber">The case number.</param>
        /// <returns>Return standardize case number.</returns>
        public static string Standardize(string caseNumber)
        {
            var standardizeCaseNumber = string.Empty;
            if (!string.IsNullOrWhiteSpace(caseNumber))
            {
                caseNumber = caseNumber.Trim();
                var cleanupCaseNumber = RemoveSpecialCharacters(caseNumber);
                cleanupCaseNumber = RemovePartWithAllZero(cleanupCaseNumber);
                cleanupCaseNumber = CleanupMultipleLeadingZero(cleanupCaseNumber);
                standardizeCaseNumber = Regex.Replace(cleanupCaseNumber, "[/]{2,}", "/", RegexOptions.None, TimeSpan.FromSeconds(60)).ToUpper(CultureInfo.CurrentCulture);
            }
            return standardizeCaseNumber;
        }

        /// <summary>
        /// Cleanups the multiple leading zero.
        /// </summary>
        /// <param name="caseNumber">The case number.</param>
        /// <returns>
        /// Returns case number
        /// </returns>
        private static string CleanupMultipleLeadingZero(string caseNumber)
        {
            var cleanupCaseNumber = new StringBuilder();
            var parts = caseNumber.Split(new[] { '/' }, StringSplitOptions.RemoveEmptyEntries);
            foreach (var part in parts)
            {
                var isMatch = false;
                var cleanupPart = string.Empty;
                if (!part.Substring(0, 1).IsNumeric())
                {
                    for (var i = 0; i <= part.Length - 1; i++)
                    {
                        if (!part.Substring(i, 1).IsNumeric()) continue;
                        isMatch = true;
                        var prefix = part.Substring(0, i);
                        cleanupPart = part.Substring(i).IsNumeric() ? prefix + part.Substring(i).TrimStart('0') : prefix + part.Substring(i);
                        break;
                    }
                    if (!isMatch)
                    {
                        cleanupPart = part;
                    }
                }
                else
                {
                    cleanupPart = part;
                }
                if (!string.IsNullOrWhiteSpace(cleanupPart))
                {
                    cleanupCaseNumber.Append(cleanupPart + "/");
                }
            }
            return cleanupCaseNumber.ToString().Trim().TrimEnd('/');
        }

        /// <summary>
        /// Removes the part with all zero.
        /// </summary>
        /// <param name="caseNumber">The case number.</param>
        /// <returns>
        /// Returns case number
        /// </returns>
        private static string RemovePartWithAllZero(string caseNumber)
        {
            var cleanupCaseNumber = new StringBuilder();
            var parts = caseNumber.Split('/');
            foreach (var part in parts)
            {
                if (!string.IsNullOrWhiteSpace(part.TrimStart('0')))
                {
                    cleanupCaseNumber.Append(part.TrimStart('0') + "/");
                }
                else
                {
                    cleanupCaseNumber.Append(string.IsNullOrWhiteSpace(part) ? "/" : "0/");
                }
            }
            return cleanupCaseNumber.ToString().Trim().TrimEnd('/');
        }

        /// <summary>
        /// Removes the special characters.
        /// </summary>
        /// <param name="caseNumber">The case number.</param>
        /// <returns>
        /// Returns case number
        /// </returns>
        private static string RemoveSpecialCharacters(string caseNumber)
        {
            var cleanupCaseNumber = Regex.Replace(caseNumber, "[.,;:\\ -]", "/", RegexOptions.None, TimeSpan.FromSeconds(60));
            return Regex.Replace(cleanupCaseNumber, "[/]{2,}", "/", RegexOptions.None, TimeSpan.FromSeconds(60)).Trim();
        }

        #endregion
    }
}
