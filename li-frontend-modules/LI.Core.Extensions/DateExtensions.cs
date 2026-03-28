using System;
using System.Globalization;

namespace LI.Core.Extensions
{
    /// <summary>
    /// Date extensions class
    /// </summary>
    public static class DateExtensions
    {
        #region Methods

        /// <summary>
        /// To the solr date.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <returns>
        /// Returns solr date format
        /// </returns>
        public static string ToSolrFormat(this DateTime value)
        {
            return value.ToUniversalTime().ToString("yyyy-MM-ddTHH:mm:ss.fffZ", CultureInfo.InvariantCulture);
        }

        #endregion
    }
}
