using System.Collections.Generic;

namespace LI.Web.Areas.Administrator.Models.Report
{
    /// <summary>
    /// Source usage report response class
    /// </summary>
    public class SourceUsageReportResponse
    {
        #region Constructor and Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="SourceUsageReportResponse" /> class.
        /// </summary>
        public SourceUsageReportResponse()
        {
            Charts = new List<ChartData>();
            PreviousYearChartData = new List<ChartData>();
            UniqueUsers = new List<ChartData>();
            Years = new List<string>();
        }

        #endregion

        #region Properties
        
        /// <summary>
        /// Gets or sets the charts.
        /// </summary>
        /// <value>
        /// The charts.
        /// </value>
        public ICollection<ChartData> Charts { get; }

        /// <summary>
        /// Gets the previous year chart data.
        /// </summary>
        /// <value>
        /// The previous year chart data.
        /// </value>
        public ICollection<ChartData> PreviousYearChartData { get; }

        /// <summary>
        /// Gets or sets the unique users.
        /// </summary>
        /// <value>
        /// The unique users.
        /// </value>
        public ICollection<ChartData> UniqueUsers { get; }

        /// <summary>
        /// Gets or sets the years.
        /// </summary>
        /// <value>
        /// The years.
        /// </value>
        public ICollection<string> Years { get; }

        /// <summary>
        /// Gets or sets the total search type.
        /// </summary>
        /// <value>
        /// The total search type.
        /// </value>
        public string TotalSearchType { get; set; } 
 
        #endregion
    }
}