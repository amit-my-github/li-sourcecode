using System;

namespace LI.Model.BusinessModel.Performance
{

    /// <summary>
    /// Performance metric detail response
    /// </summary>
    public class PerformanceMetricDetailResponse
    {
        #region Properties
        
        /// <summary>
        /// Gets or sets the performance metric identifier.
        /// </summary>
        /// <value>
        /// The performance metric identifier.
        /// </value>
        public long PerformanceMetricId { get; set; }

        /// <summary>
        /// Gets or sets the metric value.
        /// </summary>
        /// <value>
        /// The metric value.
        /// </value>
        public decimal MetricValue { get; set; }

        /// <summary>
        /// Gets or sets the percentile level.
        /// </summary>
        /// <value>
        /// The percentile level.
        /// </value>
        public short PercentileLevel { get; set; }

        /// <summary>
        /// Gets or sets the percentile.
        /// </summary>
        /// <value>
        /// The percentile.
        /// </value>
        public decimal Percentile { get; set; }

        /// <summary>
        /// Gets or sets the metric date.
        /// </summary>
        /// <value>
        /// The metric date.
        /// </value>
        public DateTime MetricDate { get; set; }

        /// <summary>
        /// Gets or sets the date added.
        /// </summary>
        /// <value>
        /// The date added.
        /// </value>
        public DateTime DateAdded { get; set; }

        #endregion
    }
}
