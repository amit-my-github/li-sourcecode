using System.Collections.Generic;

namespace LI.Model.BusinessModel.Reports
{
    /// <summary>
    /// Source usage report data class.
    /// </summary>
    public class SourceUsageReportData
    {
        #region Constructor and Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="SourceUsageReportData"/> class.
        /// </summary>
        public SourceUsageReportData()
        {
            PreviousYearChartData = new List<ChartData>();
        }

        #endregion

        /// <summary>
        /// Gets or sets the charts.
        /// </summary>
        /// <value>
        /// The charts.
        /// </value>
        public ICollection<ChartData> Charts { get; set; }

        /// <summary>
        /// Gets the previous year chart data.
        /// </summary>
        /// <value>
        /// The previous year chart data.
        /// </value>
        public ICollection<ChartData> PreviousYearChartData { get;}

        /// <summary>
        /// Gets or sets the unique users.
        /// </summary>
        /// <value>
        /// The unique users.
        /// </value>
        public ICollection<ChartData> UniqueUsers { get; set; }

        /// <summary>
        /// Gets or sets the years.
        /// </summary>
        /// <value>
        /// The years.
        /// </value>
        public ICollection<string> Years { get; set; }

        /// <summary>
        /// Gets or sets the total search type.
        /// </summary>
        /// <value>
        /// The total search type.
        /// </value>
        public string TotalSearchType { get; set; }

    }
}
