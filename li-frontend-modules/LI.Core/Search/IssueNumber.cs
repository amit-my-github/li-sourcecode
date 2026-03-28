using LI.Core.Extensions;
using System;
using System.Collections.Generic;
using System.Globalization;

namespace LI.Core.Search
{
    /// <summary>
    /// Issue number class
    /// </summary>
    public static class IssueNumber
    {
        #region Methods

        /// <summary>
        /// Formats the specified issue number.
        /// </summary>
        /// <param name="issueNumber">The issue number.</param>
        /// <returns>Return formatted issue number if structure is valid; otherwise return original value</returns>
        public static string Format(string issueNumber)
        {
            var formattedIssue = string.Empty;
            if (!string.IsNullOrWhiteSpace(issueNumber) && IsValidIssueNumber(issueNumber))
            {
                var parts = issueNumber.Split(Convert.ToChar("/", CultureInfo.InvariantCulture));
                if (parts.Length > 2)
                {
                    var issues = new List<string>();
                    for (var i = 2; i < parts.Length; i++)
                    {
                        var issue = parts[i];
                        if (issue.IsNumeric())
                        {
                            issue = Convert.ToInt32(issue, CultureInfo.InvariantCulture).ToString(CultureInfo.InvariantCulture);
                        }
                        issues.Add(issue.PadLeft(2, Convert.ToChar("0", CultureInfo.InvariantCulture)));
                    }
                    if (issues.Count > 0)
                    {
                        formattedIssue = string.Format(CultureInfo.InvariantCulture, "{0}/{1}", parts[1], string.Join("-", issues));
                    }
                }
            }
            return !string.IsNullOrWhiteSpace(formattedIssue) ? formattedIssue : issueNumber;
        }

        /// <summary>
        /// Determines whether issue number is valid or not.
        /// </summary>
        /// <param name="issueNumber">The issue number.</param>
        /// <returns>Status</returns>
        private static bool IsValidIssueNumber(string issueNumber)
        {
            return !string.IsNullOrWhiteSpace(issueNumber) && issueNumber.Length >= 11 && issueNumber.Contains("/");
        }

        #endregion
    }
}
