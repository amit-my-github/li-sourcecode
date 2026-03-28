using System;
using System.Text.RegularExpressions;

namespace LI.BusinessLayer.Search.Query
{
    /// <summary>
    /// Query term utility class
    /// </summary>
    public static class QueryTermUtility
    {
        #region Methods
        
        /// <summary>
        /// Cleanups the term.
        /// </summary>
        /// <param name="term">The term.</param>
        /// <returns>
        /// Return term after cleanup
        /// </returns>
        public static string CleanupTerm(string term)
        {
            if (!string.IsNullOrWhiteSpace(term))
            {
                term = Regex.Replace(term, @"DOCREF:\w+:", string.Empty, RegexOptions.IgnoreCase, TimeSpan.FromSeconds(60));
            }
            return term;
        }

        #endregion
    }
}
