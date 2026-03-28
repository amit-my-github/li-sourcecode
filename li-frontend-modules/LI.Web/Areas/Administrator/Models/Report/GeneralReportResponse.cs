using System.Collections.Generic;

namespace LI.Web.Areas.Administrator.Models.Report
{
    /// <summary>
    /// 
    /// </summary>
    public class GeneralReportResponse
    {

        #region Constructor and Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="GeneralReportResponse" /> class.
        /// </summary>
        public GeneralReportResponse()
        {
            Charts = new List<ChartData>();
            PreviousYearChartData = new List<ChartData>();
            UniqueUsers = new List<ChartData>();
            Years = new List<string>();
            Scores = new List<int>();
            PreviousYearScores = new List<int>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets the scores.
        /// </summary>
        /// <value>
        /// The scores.
        /// </value>
        public ICollection<int> Scores { get; private set; }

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

        /// <summary>
        /// Gets the previous year scores.
        /// </summary>
        /// <value>
        /// The previous year scores.
        /// </value>
        public ICollection<int> PreviousYearScores { get; private set; }

        #endregion

    }
}