using System;
using System.Collections.Generic;

namespace LI.Data.Repository.Performance
{
    /// <summary>
    /// Performance metric repository interface
    /// </summary>
    public interface IPerformanceMetricRepository
    {
        #region Methods

        /// <summary>
        /// Gets the pending performance metric of specific dates or yesterday.
        /// </summary>
        /// <param name="requestedMetricDate">The requested metric date.</param>
        /// <returns>
        /// Return pending to import performance metric sources of specific dates or yesterday.
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        ICollection<string> GetPendingPerformanceMetricSources(DateTime requestedMetricDate);

        /// <summary>
        /// Gets the pending performance metrics of specific dates or yesterday.
        /// </summary>
        /// <param name="source">The source.</param>
        /// <param name="requestedMetricDate">The requested metric date.</param>
        /// <returns>
        /// Return pending to import performance metrics of specific dates or yesterday
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        ICollection<Entity.PerformanceMetric> GetPendingPerformanceMetrics(string source, DateTime requestedMetricDate);

        #endregion
    }
}
