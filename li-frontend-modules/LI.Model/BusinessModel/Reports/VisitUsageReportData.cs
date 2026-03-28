using LI.Model.BusinessModel.SubSite;
using System.Collections.Generic;

namespace LI.Model.BusinessModel.Reports
{
    /// <summary>
    /// Visit ReportCriteria class.
    /// </summary>
    public class VisitUsageReportData
    {
        #region Constructor 

        /// <summary>
        /// Initializes a new instance of the <see cref="VisitUsageReportData"/> class.
        /// </summary>
        public VisitUsageReportData()
        {
            Applications = new List<Application>();
            SubSiteInformation = new List<SubSiteInformation>();
            ChartData = new List<ChartData>();
            UniqueUserData = new List<ChartData>();
            Years = new List<string>();
            CustomerSegmentName = new LinkedList<CustomerSegment>();
            PreviousYearChartData = new List<ChartData>();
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
        /// Gets or sets the name of the customer segment.
        /// </summary>
        /// <value>
        /// The name of the customer segment.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public ICollection<CustomerSegment> CustomerSegmentName { get; set; }

        /// <summary>
        /// Gets or sets the total search type.
        /// </summary>
        /// <value>
        /// The total search type.
        /// </value>
        public string TotalSearchType { get; set; }

        /// <summary>
        /// Gets the previous year chart data.
        /// </summary>
        /// <value>
        /// The previous year chart data.
        /// </value>
        public ICollection<ChartData> PreviousYearChartData { get; private set; }

        #endregion
    }
}
