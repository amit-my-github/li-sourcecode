using System;

namespace LI.PerformanceMetricDataCollector.DataCollector
{
    /// <summary>
    /// Data collector interface
    /// </summary>
    public interface IDataCollector
    {
        #region Methods

        /// <summary>
        /// Collects this instance.
        /// </summary>
        /// <param name="metricDate">The metric date.</param>
        void Collect(DateTime metricDate);

        #endregion
    }
}
