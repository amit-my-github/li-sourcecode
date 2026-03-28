using LI.SolrClient.Core.DataType;
using LI.SolrClient.Query;
using System;

namespace LI.BusinessLayer.Search
{
    /// <summary>
    /// Date range filter generator class
    /// </summary>
    public static class DateRangeFilterGenerator
    {
        #region Methods

        /// <summary>
        /// Gets the filter.
        /// </summary>
        /// <param name="field">The field.</param>
        /// <param name="start">The start.</param>
        /// <param name="end">The end.</param>
        /// <returns>Returns date range filter</returns>
        public static ISolrQuery GetFilter(string field, DateTime? start, DateTime? end)
        {
            ISolrQuery query = null;
            if (!string.IsNullOrWhiteSpace(field) && IsValidRange(start, end))
            {
                query = new SolrRangeQuery<SolrDate?>(field, start.HasValue ? new SolrDate(start.Value.Date, true) : (SolrDate?)null, end.HasValue ? new SolrDate(end.Value.Date, true) : (SolrDate?)null);
            }
            return query;
        }

        /// <summary>
        /// Determines whether the specified date range is valid.
        /// </summary>
        /// <param name="start">The start date.</param>
        /// <param name="end">The end date.</param>
        /// <returns>
        ///   <c>true</c> if specified date range is valid; otherwise, <c>false</c>.
        /// </returns>
        private static bool IsValidRange(DateTime? start, DateTime? end)
        {
            return (start.HasValue && !end.HasValue) || (!start.HasValue && end.HasValue) || (start.HasValue && end.Value.Date >= start.Value.Date);
        }

        #endregion
    }
}
