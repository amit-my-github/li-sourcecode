using System.Collections.Generic;

namespace LI.Web.Areas.Administrator.Models.Report
{
    /// <summary>
    /// NPS report response class
    /// </summary>
    public class NpsReportResponse
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="NpsReportResponse"/> class.
        /// </summary>
        public NpsReportResponse()
        {
            PreviousYearNpsScore = new List<NpsReportChartData>();
            Years = new List<string>();
            NpsScore = new List<NpsReportChartData>();
            NpsDrivers = new List<NpsReportChartData>();
            NpsResponseDetails = new List<NpsResponsesReportData>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets the NPS score.
        /// </summary>
        /// <value>
        /// The NPS score.
        /// </value>
        public ICollection<NpsReportChartData> NpsScore { get; private set; }

        /// <summary>
        /// Gets the previous year NPS data.
        /// </summary>
        /// <value>
        /// The previous year NPS data.
        /// </value>
        public ICollection<NpsReportChartData> PreviousYearNpsScore { get; private set; }

        /// <summary>
        /// Gets or sets the years.
        /// </summary>
        /// <value>
        /// The years.
        /// </value>
        public ICollection<string> Years { get; private set; }

        /// <summary>
        /// Gets the name of the NPS driver.
        /// </summary>
        /// <value>
        /// The name of the NPS driver.
        /// </value>
        public ICollection<NpsReportChartData> NpsDrivers { get; private set; }


        /// <summary>
        /// Gets or sets the total rows.
        /// </summary>
        /// <value>
        /// The total rows.
        /// </value>
        public int TotalRows { get; set; }

        /// <summary>
        /// Gets the NPS response details.
        /// </summary>
        /// <value>
        /// The NPS response details.
        /// </value>
        public ICollection<NpsResponsesReportData> NpsResponseDetails { get; private set; }

        #endregion
    }
}