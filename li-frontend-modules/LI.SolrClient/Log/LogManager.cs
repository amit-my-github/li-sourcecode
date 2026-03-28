using LI.Logging.Log4NetLogger;
using System;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Text.RegularExpressions;
using static System.FormattableString;

namespace LI.SolrClient.Log
{
    /// <summary>
    /// Log manager class
    /// </summary>
    [ExcludeFromCodeCoverage]
    internal static class LogManager
    {
        #region Member variables

        /// <summary>
        /// The logger instance
        /// </summary>
        private static readonly ILog Logger = LogFactoryManager.GetLogger("SolrClientLogger");

        /// <summary>
        /// The tab
        /// </summary>
        private const string Tab = "\t";

        #endregion

        #region Methods

        /// <summary>
        /// Logs the query.
        /// </summary>
        /// <param name="url">The URL.</param>
        /// <param name="query">The query.</param>
        /// <param name="queryTime">The query time.</param>
        public static void LogQuery(string url, string query, int? queryTime)
        {
            if (queryTime >= 15000)
            {
                Logger.Warn(GetQueryLogMessage(url, query, queryTime));
            }
            else if (Logger.IsDebugEnabled)
            {
                Logger.Debug(GetQueryLogMessage(url, query, queryTime));
            }
        }

        /// <summary>
        /// Logs the error.
        /// </summary>
        /// <param name="url">The URL.</param>
        /// <param name="query">The query.</param>
        /// <param name="exception">The exception.</param>
        public static void LogError(string url, string query, Exception exception)
        {
            var message = Invariant($"[URL]: {url ?? string.Empty}{Tab}{Tab}[Exception]: {GetErrorLogMessage(query, exception)}");
            Logger.Error(message);
        }

        /// <summary>
        /// Gets the query log message.
        /// </summary>
        /// <param name="url">The URL.</param>
        /// <param name="query">The query.</param>
        /// <param name="queryTime">The query time.</param>
        /// <returns>
        /// Return message
        /// </returns>
        private static string GetQueryLogMessage(string url, string query, int? queryTime)
        {
            return Invariant($"[URL]: {url ?? string.Empty}{Tab}[QueryTime]: {queryTime?.ToString(CultureInfo.InvariantCulture) ?? string.Empty}{Tab}[Query]: {Cleanup(query)}");
        }

        /// <summary>
        /// Gets the error log message.
        /// </summary>
        /// <param name="query">The query.</param>
        /// <param name="exception">The exception.</param>
        /// <returns>Return message</returns>
        private static string GetErrorLogMessage(string query, Exception exception)
        {
            return Cleanup(Invariant($"[{exception?.ToString() ?? string.Empty}][{query ?? string.Empty}]"));
        }

        /// <summary>
        /// Cleanups the specified value.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <returns>Return string after removing tab and new line</returns>
        private static string Cleanup(string value)
        {
            return value != null ? Regex.Replace(value, @"\t|\r\n|\n", " ", RegexOptions.None, TimeSpan.FromSeconds(60)) : string.Empty;
        }

        #endregion
    }
}
