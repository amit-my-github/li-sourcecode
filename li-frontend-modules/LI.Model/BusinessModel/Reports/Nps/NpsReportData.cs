using LI.Model.BusinessModel.Company;
using LI.Model.BusinessModel.SubSite;
using System.Collections.Generic;

namespace LI.Model.BusinessModel.Reports.Nps
{
    /// <summary>
    /// NPS report data class
    /// </summary>
    public class NpsReportData
    {
        #region Constructor

        /// <summary>
        /// Initializes a new instance of the <see cref="NpsReportData"/> class.
        /// </summary>
        public NpsReportData()
        {
            SubSiteInformation = new List<SubSiteInformation>();
            CustomerSegmentItems = new List<CustomerSegment>();
            Companies = new List<CompanyData>();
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
        /// Gets the customer segment items.
        /// </summary>
        /// <value>
        /// The customer segment items.
        /// </value>
        public ICollection<CustomerSegment> CustomerSegmentItems { get; private set; }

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
