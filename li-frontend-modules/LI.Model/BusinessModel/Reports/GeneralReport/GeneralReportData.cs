using LI.Model.BusinessModel.Company;
using LI.Model.BusinessModel.SubSite;
using System.Collections.Generic;

namespace LI.Model.BusinessModel.Reports.GeneralReport
{
    /// <summary>
    /// General report data class
    /// </summary>
    public class GeneralReportData
    {

        #region Constructor and Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="GeneralReportData" /> class.
        /// </summary>
        public GeneralReportData()
        {
            Applications = new List<Application>();
            SubSiteInformation = new List<SubSiteInformation>();
            CustomerSegmentItems = new List<CustomerSegment>();
            Companies = new List<CompanyData>();
            Charts = new List<ChartData>();
            UniqueUsers = new List<ChartData>();
            Years = new List<string>();
            PreviousYearChartData = new List<ChartData>();
            CustomerSegmentUnitItems = new List<CustomerSegmentUnit>();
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
        /// Gets or sets the applications.
        /// </summary>
        /// <value>
        /// The applications.
        /// </value>
        public ICollection<Application> Applications { get; }

        /// <summary>
        /// Gets or sets the sub site information.
        /// </summary>
        /// <value>
        /// The sub site information.
        /// </value>
        public ICollection<SubSiteInformation> SubSiteInformation { get; }

        /// <summary>
        /// Gets the customer segment items.
        /// </summary>
        /// <value>
        /// The customer segment items.
        /// </value>
        public ICollection<CustomerSegment> CustomerSegmentItems { get; }

        /// <summary>
        /// Gets the companies.
        /// </summary>
        /// <value>
        /// The companies.
        /// </value>
        public ICollection<CompanyData> Companies { get; }

        /// <summary>
        /// Gets or sets the chart data.
        /// </summary>
        /// <value>
        /// The chart data.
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
        /// Gets or sets the unique user data.
        /// </summary>
        /// <value>
        /// The unique user data.
        /// </value>
        public ICollection<ChartData> UniqueUsers { get; private set; }

        /// <summary>
        /// Gets or sets the years.
        /// </summary>
        /// <value>
        /// The years.
        /// </value>
        public ICollection<string> Years { get; private set; }

        /// <summary>
        /// Gets the customer segment unit items.
        /// </summary>
        /// <value>
        /// The customer segment unit items.
        /// </value>
        public ICollection<CustomerSegmentUnit> CustomerSegmentUnitItems { get; }

        /// <summary>
        /// Gets or sets the total rows.
        /// </summary>
        /// <value>
        /// The total rows.
        /// </value>
        public int TotalRows { get; set; }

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