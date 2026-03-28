using LI.Model.BusinessModel.Company;
using LI.Model.BusinessModel.SubSite;
using System.Collections.Generic;

namespace LI.Model.BusinessModel.Reports.WoltersKluwerCollections
{
    /// <summary>
    /// Wolters kluwer collections report filter data class
    /// </summary>
    public class WoltersKluwerCollectionsReportFilterData
    {
        #region Constructor and Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="WoltersKluwerCollectionsReportFilterData"/> class.
        /// </summary>
        public WoltersKluwerCollectionsReportFilterData()
        {
            SubSiteInformation = new List<SubSiteInformation>();
            LawAreas = new List<string>();
            SourceTypes = new List<SourceTypeData>();
            Collections = new List<PublicationTitlesData>();
            Companies = new List<CompanyData>();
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
        /// Gets the law areas.
        /// </summary>
        /// <value>
        /// The law areas.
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
        /// Gets the collections.
        /// </summary>
        /// <value>
        /// The collections.
        /// </value>
        public ICollection<PublicationTitlesData> Collections { get; }

        /// <summary>
        /// Gets the companies.
        /// </summary>
        /// <value>
        /// The companies.
        /// </value>
        public ICollection<CompanyData> Companies { get; }

        #endregion
    }
}
