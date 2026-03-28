using LI.Model.BusinessModel.Performance;
using System;
using System.Collections.Generic;

namespace LI.BusinessLayer.Performance
{
    /// <summary>
    /// Performance metric provider interface
    /// </summary>
    /// <seealso cref="IBusinessBase" />
    public interface IPerformanceMetricProvider : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Gets the pending performance metric sources of specific dates or yesterday.
        /// </summary>
        /// <param name="requestedMetricDate">The requested metric date.</param>
        /// <returns>
        /// Return pending to import performance metric sources of specific dates or yesterday
        /// </returns>
        ICollection<string> GetPendingPerformanceMetricSources(DateTime requestedMetricDate);

        /// <summary>
        /// Gets the pending performance metrics of specific dates or yesterday.
        /// </summary>
        /// <param name="source">The source.</param>
        /// <param name="requestedMetricDate">The requested metric date.</param>
        /// <returns>
        /// Return pending to import performance metrics of specific dates or yesterday.
        /// </returns>
        ICollection<PerformanceMetric> GetPendingPerformanceMetrics(string source, DateTime requestedMetricDate);

        #endregion
    }
}
