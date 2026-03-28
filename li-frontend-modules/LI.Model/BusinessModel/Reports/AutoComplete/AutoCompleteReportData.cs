using LI.Model.BusinessModel.SubSite;
using System.Collections.Generic;

namespace LI.Model.BusinessModel.Reports.AutoComplete
{
    /// <summary>
    /// Automatic complete report data class
    /// </summary>
    public class AutoCompleteReportData
    {
        #region Constructor 

        /// <summary>
        /// Initializes a new instance of the <see cref="AutoCompleteReportData" /> class.
        /// </summary>
        public AutoCompleteReportData()
        {
            SubSiteInformation = new List<SubSiteInformation>();
            ChartData = new List<TotalClicksReportData>();
            Years = new List<string>();
            PreviousYearChartData = new List<TotalClicksReportData>();
            CustomerSegmentItems = new List<CustomerSegment>();
            Categories = new List<string>();
            CustomerSegmentUnitItems = new List<CustomerSegmentUnit>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the sub site information.
        /// </summary>
        /// <value>
        /// The sub site information.
        /// </value>
        public ICollection<SubSiteInformation> SubSiteInformation { get; private set; }

        /// <summary>
        /// Gets or sets the chart data.
        /// </summary>
        /// <value>
        /// The chart data.
        /// </value>
        public ICollection<TotalClicksReportData> ChartData { get; private set; }

        /// <summary>
        /// Gets the previous year chart data.
        /// </summary>
        /// <value>
        /// The previous year chart data.
        /// </value>
        public ICollection<TotalClicksReportData> PreviousYearChartData { get; private set; }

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
        /// Gets the categories.
        /// </summary>
        /// <value>
        /// The categories.
        /// </value>
        public ICollection<string> Categories { get; private set; }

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
