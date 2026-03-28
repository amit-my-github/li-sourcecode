using LI.Model.BusinessModel.SubSite;
using System.Collections.Generic;

namespace LI.Model.BusinessModel.Reports.Search
{
    /// <summary>
    /// Search report data class
    /// </summary>
    public class SearchReportData
    {
        #region Constructor 

        /// <summary>
        /// Initializes a new instance of the <see cref="SearchReportData"/> class.
        /// </summary>
        public SearchReportData()
        {
            Applications = new List<Application>();
            SubSiteInformation = new List<SubSiteInformation>();
            ChartData = new List<ChartData>();
            UniqueUserData = new List<ChartData>();
            Years = new List<string>();
            PreviousYearChartData = new List<ChartData>();
            CustomerSegmentItems = new List<CustomerSegment>();
            SearchData = new List<SearchData>();
            CustomerSegmentUnitItems = new List<CustomerSegmentUnit>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the applications.
        /// </summary>
        /// <value>
        /// The applications.
        /// </value>
        public ICollection<Application> Applications { get; private set; }

        /// <summary>
        /// Gets or sets the sub site information.
        /// </summary>
        /// <value>
        /// The sub site informations.
        /// </value>
        public ICollection<SubSiteInformation> SubSiteInformation { get; private set; }

        /// <summary>
        /// Gets or sets the chart data.
        /// </summary>
        /// <value>
        /// The chart data.
        /// </value>
        public ICollection<ChartData> ChartData { get; private set; }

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
        public ICollection<ChartData> UniqueUserData { get; private set; }

        /// <summary>
        /// Gets or sets the years.
        /// </summary>
        /// <value>
        /// The years.
        /// </value>
        public ICollection<string> Years { get; private set; }

        /// <summary>
        /// Gets the customer segment items.
        /// </summary>
        /// <value>
        /// The customer segment items.
        /// </value>
        public ICollection<CustomerSegment> CustomerSegmentItems { get; }

        /// <summary>
        /// Gets the search data.
        /// </summary>
        /// <value>
        /// The search data.
        /// </value>
        public ICollection<SearchData> SearchData { get; private set; }

        /// <summary>
        /// Gets the customer segment unit items.
        /// </summary>
        /// <value>
        /// The customer segment unit items.
        /// </value>
        public ICollection<CustomerSegmentUnit> CustomerSegmentUnitItems { get; }

        #endregion
    }
}
