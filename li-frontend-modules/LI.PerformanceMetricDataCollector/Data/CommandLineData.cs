using System;
using System.Collections.Generic;

namespace LI.PerformanceMetricDataCollector.Data
{
    /// <summary>
    /// Command line data
    /// </summary>
    public static class CommandLineData
    {

        #region Properties

        /// <summary>
        /// Gets or sets the transaction dates.
        /// </summary>
        /// <value>
        /// The transaction dates.
        /// </value>
        public static ICollection<DateTime> TransactionDates { get; set; }

        #endregion
    }
}
