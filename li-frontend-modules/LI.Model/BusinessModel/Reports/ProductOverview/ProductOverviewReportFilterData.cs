using LI.Model.BusinessModel.Company;
using LI.Model.BusinessModel.SubSite;
using System.Collections.Generic;

namespace LI.Model.BusinessModel.Reports.ProductOverview
{
    /// <summary>
    /// Product overview report data class.
    /// </summary>
    public class ProductOverviewReportFilterData
    {
        #region Constructor and Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="ProductOverviewReportFilterData"/> class.
        /// </summary>
        public ProductOverviewReportFilterData()
        {
            SubSiteInformation = new List<SubSiteInformation>();
            LawAreas = new List<string>();
            SourceTypes = new List<SourceTypeData>();
            Companies = new List<CompanyData>();
            SourceAccessRightsChangeData = new List<SourceAccessRightsChangeData>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the sub site information.
        /// </summary>
        /// <value>
        /// The sub site information.
        /// </value>
        public ICollection<SubSiteInformation> SubSiteInformation { get; }

        /// <summary>
        /// Gets the law area.
        /// </summary>
        /// <value>
        /// The law area.
        /// </value>
        public ICollection<string> LawAreas { get; }

        /// <summary>
        /// Gets the source types.
        /// </summary>
        /// <value>
        /// The source types.
        /// </value>
        public ICollection<SourceTypeData> SourceTypes { get; }

        /// <summary>
        /// Gets the companies.
        /// </summary>
        /// <value>
        /// The companies.
        /// </value>
        public ICollection<CompanyData> Companies { get; }

        /// <summary>
        /// Gets or sets the name of the company.
        /// </summary>
        /// <value>
        /// The name of the company.
        /// </value>
        public string CompanyName { get; set; }

        /// <summary>
        /// Gets or sets the source access rights changes.
        /// </summary>
        /// <value>
        /// The source access rights changes.
        /// </value>
        public ICollection<SourceAccessRightsChangeData> SourceAccessRightsChangeData { get; private set; }

        #endregion
    }
}
