using LI.Model.BusinessModel.Company;
using LI.Model.BusinessModel.SubSite;
using System.Collections.Generic;

namespace LI.Model.BusinessModel.Reports.Library
{
    /// <summary>
    /// Library report data class.
    /// </summary>
    public class LibraryReportData
    {
        #region Constructor

        /// <summary>
        /// Initializes a new instance of the <see cref="LibraryReportData"/> class.
        /// </summary>
        public LibraryReportData()
        {
            Applications = new List<Application>();
            SubSiteInformation = new List<SubSiteInformation>();
            CustomerSegmentItems = new List<CustomerSegment>();
            Publishers = new List<string>();
            Companies = new List<CompanyData>();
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
        /// The sub site information.
        /// </value>
        public ICollection<SubSiteInformation> SubSiteInformation { get; private set; }

        /// <summary>
        /// Gets the customer segment items.
        /// </summary>
        /// <value>
        /// The customer segment items.
        /// </value>
        public ICollection<CustomerSegment> CustomerSegmentItems { get; private set; }

        /// <summary>
        /// Gets the publishers.
        /// </summary>
        /// <value>
        /// The publishers.
        /// </value>
        public ICollection<string> Publishers { get; private set; }

        /// <summary>
        /// Gets the companies.
        /// </summary>
        /// <value>
        /// The companies.
        /// </value>
        public ICollection<CompanyData> Companies { get; private set; }

        /// <summary>
        /// Gets the customer segment unit items.
        /// </summary>
        /// <value>
        /// The customer segment unit items.
        /// </value>
        public ICollection<CustomerSegmentUnit> CustomerSegmentUnitItems { get; private set; }

        #endregion
    }
}
