using System.Collections.Generic;

namespace LI.Web.Areas.Administrator.Models.Report
{
    /// <summary>
    /// User satisfaction score report response class
    /// </summary>
    public class UserSatisfactionScoreReportResponse
    {
        #region Constructor and Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="UserSatisfactionScoreReportResponse" /> class.
        /// </summary>
        public UserSatisfactionScoreReportResponse()
        {
            Charts = new List<ChartData>();
            PreviousYearChartData = new List<ChartData>();
            Years = new List<string>();
            NpsScoreData = new List<ChartData>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the charts.
        /// </summary>
        /// <value>
        /// The charts.
        /// </value>
        public ICollection<ChartData> Charts { get; private set; }

        /// <summary>
        /// Gets the previous year chart data.
        /// </summary>
        /// <value>
        /// The previous year chart data.
        /// </value>
        public ICollection<ChartData> PreviousYearChartData { get; private set; }

        /// <summary>
        /// Gets the NPS score data.
        /// </summary>
        /// <value>
        /// The NPS score data.
        /// </value>
        public ICollection<ChartData> NpsScoreData { get; private set; }

        /// <summary>
        /// Gets or sets the years.
        /// </summary>
        /// <value>
        /// The years.
        /// </value>
        public ICollection<string> Years { get; private set; }

        #endregion
    }
}