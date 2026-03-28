using LI.Model.BusinessModel.Company;
using LI.Model.BusinessModel.SubSite;
using System.Collections.Generic;

namespace LI.Model.BusinessModel.Reports.SourceUsage
{
    /// <summary>
    /// Source usage report data class
    /// </summary>
    public class SourceUsageReportData
    {
        #region Constructor

        /// <summary>
        /// Initializes a new instance of the <see cref="SourceUsageReportData"/> class.
        /// </summary>
        public SourceUsageReportData()
        {
            Applications = new List<Application>();
            SubSiteInformation = new List<SubSiteInformation>();
            CustomerSegmentItems = new List<CustomerSegment>();
            Publishers = new List<string>();
            Companies = new List<CompanyData>();
            CustomerSegmentUnitItems = new List<CustomerSegmentUnit>();
            SourceTypes = new List<SourceTypeData>();
        }

        #endregion

        #region Properties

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
        /// Gets the publishers.
        /// </summary>
        /// <value>
        /// The publishers.
        /// </value>
        public ICollection<string> Publishers { get; }

        /// <summary>
        /// Gets the companies.
        /// </summary>
        /// <value>
        /// The companies.
        /// </value>
        public ICollection<CompanyData> Companies { get; }

        /// <summary>
        /// Gets the customer segment unit items.
        /// </summary>
        /// <value>
        /// The customer segment unit items.
        /// </value>
        public ICollection<CustomerSegmentUnit> CustomerSegmentUnitItems { get; }

        /// <summary>
        /// Gets the source types.
        /// </summary>
        /// <value>
        /// The source types.
        /// </value>
        public ICollection<SourceTypeData> SourceTypes { get; private set; }

        #endregion

    }
}
