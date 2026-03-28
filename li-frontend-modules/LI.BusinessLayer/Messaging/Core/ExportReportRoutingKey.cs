using System;
using System.Text.RegularExpressions;

namespace LI.BusinessLayer.Messaging.Core
{
    /// <summary>
    /// Export report routing key class
    /// </summary>
    public static class ExportReportRoutingKey
    {
        #region Member variables

        /// <summary>
        /// The prefix
        /// </summary>
        private const string Prefix = "export.report";

        #endregion

        #region Methods

        /// <summary>
        /// Gets the match expression.
        /// </summary>
        /// <returns>
        /// Returns match expression
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        public static string GetMatchExpression()
        {
            return $"{Prefix}.*";
        }

        /// <summary>
        /// Gets the key.
        /// </summary>
        /// <param name="name">The name.</param>
        /// <returns>
        /// Returns routing key
        /// </returns>
        public static string GetKey(string name)
        {
            return $"{Prefix}.{name}";
        }

        /// <summary>
        /// Gets the suffix.
        /// </summary>
        /// <param name="routingKey">The routing key.</param>
        /// <returns>
        /// Returns suffix
        /// </returns>
        public static string GetName(string routingKey)
        {
            string suffix = null;
            if (!string.IsNullOrWhiteSpace(routingKey))
            {
                var matches = Regex.Matches(routingKey, "^export\\.report\\.(?<Key>.+?)$", RegexOptions.Compiled | RegexOptions.IgnoreCase, TimeSpan.FromSeconds(60));
                if (matches.Count > 0)
                {
                    var group = matches[0].Groups["Key"];
                    if (group != null && !string.IsNullOrWhiteSpace(group.Value))
                    {
                        suffix = group.Value.Trim();
                    }
                }
            }
            return suffix;
        }

        #endregion
    }
}
