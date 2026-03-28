using System.Collections.Generic;

namespace LI.Web.Areas.Administrator.Models.Report
{
    /// <summary>
    /// Users report response class
    /// </summary>
    public class UsersReportResponse
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="UsersReportResponse"/> class.
        /// </summary>
        public UsersReportResponse()
        {
            PreviousYearChartData = new List<UsersReportChartData>();
            Years = new List<string>();
            ChartData = new List<UsersReportChartData>();
            SubSites = new List<string>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the charts.
        /// </summary>
        /// <value>
        /// The charts.
        /// </value>
        public ICollection<UsersReportChartData> ChartData { get; private set; }

        /// <summary>
        /// Gets the previous year chart data.
        /// </summary>
        /// <value>
        /// The previous year chart data.
        /// </value>
        public ICollection<UsersReportChartData> PreviousYearChartData { get; private set; }

        /// <summary>
        /// Gets or sets the years.
        /// </summary>
        /// <value>
        /// The years.
        /// </value>
        public ICollection<string> Years { get; private set; }

        /// <summary>
        /// Gets the sub sites.
        /// </summary>
        /// <value>
        /// The sub sites.
        /// </value>
        public ICollection<string> SubSites { get; private set; }

        #endregion
    }
}