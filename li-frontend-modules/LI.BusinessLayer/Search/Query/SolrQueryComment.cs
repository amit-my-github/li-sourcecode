using LI.Core.Common.RegularExpressions;
using System;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;

namespace LI.BusinessLayer.Search.Query
{
    /// <summary>
    /// Solr query comment class
    /// </summary>
    public static class SolrQueryComment
    {
        #region Methods

        /// <summary>
        /// Determines whether the specified query has comment.
        /// </summary>
        /// <param name="query">The query.</param>
        /// <returns>
        ///   <c>true</c> if the specified query has comment; otherwise, <c>false</c>.
        /// </returns>
        public static bool HasComment(string query)
        {
            var finder = new Regex(SolrRegex.Comment, RegexOptions.None, TimeSpan.FromSeconds(60));
            return !string.IsNullOrWhiteSpace(query) && finder.IsMatch(query);
        }

        /// <summary>
        /// Extracts comment from the specified query.
        /// </summary>
        /// <param name="query">The query.</param>
        /// <returns>Return extracted comments and query without comment</returns>
        public static SolrQueryCommentExtractResult Extract(string query)
        {
            var result = new SolrQueryCommentExtractResult {Query = query};
            if (!string.IsNullOrWhiteSpace(query))
            {
                var finder = new Regex(SolrRegex.Comment, RegexOptions.None, TimeSpan.FromSeconds(60));
                foreach (var match in finder.Matches(query).Cast<Match>().Where(match => match.Groups.Count > 1))
                {
                    result.Comments.Add(match.Groups[1].Value);
                }
                result.Query = finder.Replace(query, string.Empty);
            }
            return result;
        }

        /// <summary>
        /// Prepends the comment.
        /// </summary>
        /// <param name="query">The query.</param>
        /// <param name="comment">The comment.</param>
        /// <returns>Returns query with comment</returns>
        public static string PrependComment(string query, string comment)
        {
            return !string.IsNullOrWhiteSpace(query) && !string.IsNullOrWhiteSpace(comment) ? string.Format(CultureInfo.InvariantCulture, "/*{0}*/{1}", comment, query) : query;
        }

        #endregion
    }
}
