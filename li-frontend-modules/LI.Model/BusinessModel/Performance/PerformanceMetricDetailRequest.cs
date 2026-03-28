using System;
using System.Collections.Generic;

namespace LI.Model.BusinessModel.Performance
{

    /// <summary>
    /// Performance metric request
    /// </summary>
    public class PerformanceMetricDetailRequest
    {
        #region Constructor and finalizers
        
        /// <summary>
        /// Initializes a new instance of the <see cref="PerformanceMetricDetailRequest"/> class.
        /// </summary>
        public PerformanceMetricDetailRequest()
        {
            PerformanceMetrics = new List<PerformanceMetric>();
        }

        #endregion

        #region Properties
        
        /// <summary>
        /// Gets or sets from date.
        /// </summary>
        /// <value>
        /// From date.
        /// </value>
        public DateTime FromDate { get; set; }

        /// <summary>
        /// Converts to date.
        /// </summary>
        /// <value>
        /// To date.
        /// </value>
        public DateTime ToDate { get; set; }

        /// <summary>
        /// Gets the performance metrics.
        /// </summary>
        /// <value>
        /// The performance metrics.
        /// </value>
        public ICollection<PerformanceMetric> PerformanceMetrics { get; private set; }

        #endregion

    }
}
