using LI.Model.BusinessModel.Reports;
using LI.Model.BusinessModel.Reports.AutoComplete;
using LI.Model.BusinessModel.Reports.Search;
using LI.Model.BusinessModel.Reports.WoltersKluwerCollections;
using System.Collections.Generic;
using System.Globalization;

namespace LI.ServiceProxy.Reports
{
    /// <summary>
    /// Default criteria provider class.
    /// </summary>
    public class DefaultCriteriaProviderServiceProxy : ServiceProxyBase, IDefaultCriteriaProviderServiceProxy
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="DefaultCriteriaProviderServiceProxy"/> class.
        /// </summary>
        /// <param name="siteCode">The site code.</param>
        public DefaultCriteriaProviderServiceProxy(string siteCode)
        {
            ServiceUrlPrefix = "api/Reports/DefaultCriteriaProvider/";
            SubSiteCode = siteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the source usage report data.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns the source usage report data.
        /// </returns>
        public SourceUsageReportCriteria GetSourceUsageReportData(int? companyId)
        {
            var queryParam = new Dictionary<string, string>
                {
                    {"companyId", companyId.HasValue ? companyId.Value.ToString(CultureInfo.InvariantCulture) : null }
                };
            return GetRequest<SourceUsageReportCriteria>("GetSourceUsageReportData", queryParam);
        }

        /// <summary>
        /// Gets the application report data.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns application report data.
        /// </returns>
        public ApplicationUsageReportData GetApplicationReportData(int? companyId)
        {
            var queryParam = new Dictionary<string, string>
                {
                      {"companyId", companyId.HasValue ? companyId.Value.ToString(CultureInfo.InvariantCulture) : null }
                };
            return GetRequest<ApplicationUsageReportData>("GetApplicationReportData", queryParam);
        }

        /// <summary>
        /// Gets the visit report data.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns></returns>
        public VisitUsageReportData GetVisitReportData(int? companyId)
        {
            var queryParam = new Dictionary<string, string>
                {
                      {"companyId", companyId.HasValue ? companyId.Value.ToString(CultureInfo.InvariantCulture) : null }
                };
            return GetRequest<VisitUsageReportData>("GetVisitReportData", queryParam);
        }

        /// <summary>
        /// Gets the search report general filters.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns Search report data
        /// </returns>
        public SearchReportData GetSearchReportGeneralFilters(int? companyId)
        {
            var queryParam = new Dictionary<string, string>
            {
                {"companyId", companyId?.ToString(CultureInfo.InvariantCulture) }
            };
            return GetRequest<SearchReportData>("GetSearchReportGeneralFilters", queryParam);
        }

        /// <summary>
        /// Gets the automatic complete report general filters.
        /// </summary>
        /// <returns>
        /// Returns Search report data
        /// </returns>
        public AutoCompleteReportData GetAutoCompleteReportGeneralFilters()
        {
            return GetRequest<AutoCompleteReportData>("GetAutoCompleteReportGeneralFilters", null);
        }

        /// <summary>
        /// Gets the source usage report general filters.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="fromSalesReportPage">From sales report page.</param>
        /// <returns>
        /// Returns Source usage report data
        /// </returns>
        public Model.BusinessModel.Reports.SourceUsage.SourceUsageReportData GetSourceUsageReportGeneralFilters(int? companyId, bool? fromSalesReportPage)
        {
            var queryParam = new Dictionary<string, string>
            {
                {"companyId", companyId?.ToString(CultureInfo.InvariantCulture) },
                {"fromSalesReportPage", fromSalesReportPage?.ToString(CultureInfo.InvariantCulture)  }
            };
            return GetRequest<Model.BusinessModel.Reports.SourceUsage.SourceUsageReportData>("GetSourceUsageReportGeneralFilters", queryParam);
        }

        /// <summary>
        /// Gets the general report filters.
        /// </summary>
        /// <returns>
        /// Returns general report data
        /// </returns>
        public Model.BusinessModel.Reports.GeneralReport.GeneralReportData GetGeneralReportFilters()
        {
            return GetRequest<Model.BusinessModel.Reports.GeneralReport.GeneralReportData>("GetGeneralReportFilters", null);
        }

        /// <summary>
        /// Gets the account managers.
        /// </summary>
        /// <returns>Return account managers list.</returns>
        public ICollection<string> GetAccountManagers()
        {
            return GetRequest<ICollection<string>>("GetAccountManagers", null);
        }

        /// <summary>
        /// Gets the library report general filters.
        /// </summary>
        /// <returns>Returns library report data </returns>
        public Model.BusinessModel.Reports.Library.LibraryReportData GetLibraryReportGeneralFilters()
        {
            return GetRequest<Model.BusinessModel.Reports.Library.LibraryReportData>("GetLibraryReportGeneralFilters", null);
        }

        /// <summary>
        /// Gets the catalog usage report general filters.
        /// </summary>
        /// <returns>
        /// Returns Catalog usage report data
        /// </returns>
        public Model.BusinessModel.Reports.CatalogUsage.CatalogUsageReportData GetCatalogUsageReportGeneralFilters()
        {
            return GetRequest<Model.BusinessModel.Reports.CatalogUsage.CatalogUsageReportData>("GetCatalogUsageReportGeneralFilters", null);
        }

        /// <summary>
        /// Gets the bookshop report general filters.
        /// </summary>
        /// <returns>
        /// Returns bookshop report general filters
        /// </returns>
        public Model.BusinessModel.Reports.AcademicBookshop.BookshopReportData GetBookshopReportGeneralFilters()
        {
            return GetRequest<Model.BusinessModel.Reports.AcademicBookshop.BookshopReportData>("GetBookshopReportGeneralFilters", null);
        }

        /// <summary>
        /// Gets the product overview report filters.
        /// </summary>
        /// <returns>
        /// Returns product overview report filters.
        /// </returns>
        public Model.BusinessModel.Reports.ProductOverview.ProductOverviewReportFilterData GetProductOverviewReportFilters(int? companyId, bool? fromSalesReportPage)
        {
            var queryParam = new Dictionary<string, string>
            {
                {"companyId", companyId?.ToString(CultureInfo.InvariantCulture) },
                {"fromSalesReportPage", fromSalesReportPage?.ToString(CultureInfo.InvariantCulture)  }
            };
            return GetRequest<Model.BusinessModel.Reports.ProductOverview.ProductOverviewReportFilterData>("GetProductOverviewReportFilters", queryParam);
        }

        /// <summary>
        /// Gets the users report general filters.
        /// </summary>
        /// <returns>
        /// Returns Users report data
        /// </returns>
        public Model.BusinessModel.Reports.Users.UsersReportData GetUsersReportGeneralFilters()
        {
            return GetRequest<Model.BusinessModel.Reports.Users.UsersReportData>("GetUsersReportGeneralFilters", null);
        }

        /// <summary>
        /// Gets the NPS report general filters.
        /// </summary>
        /// <returns>
        /// Returns NPS report data
        /// </returns>
        public Model.BusinessModel.Reports.Nps.NpsReportData GetNpsReportGeneralFilters()
        {
            return GetRequest<Model.BusinessModel.Reports.Nps.NpsReportData>("GetNpsReportGeneralFilters", null);
        }

        /// <summary>
        /// Gets the wolters kluwer collections report filters.
        /// </summary>
        /// <param name="woltersKluwerCollectionsReportFilterRequest">The wolters kluwer collections report filter request.</param>
        /// <returns>
        /// Returns Wolters kluwer collections report data
        /// </returns>
        public WoltersKluwerCollectionsReportFilterData GetWoltersKluwerCollectionsReportFilters(WoltersKluwerCollectionsReportFilterRequest woltersKluwerCollectionsReportFilterRequest)
        {
            return MakeRequest<WoltersKluwerCollectionsReportFilterData, WoltersKluwerCollectionsReportFilterRequest>("GetWoltersKluwerCollectionsReportFilters", ServiceRequestType.Post, woltersKluwerCollectionsReportFilterRequest);
        }

        /// <summary>
        /// Gets the user satisfaction score report general filters.
        /// </summary>
        /// <returns>
        /// Returns User satisfaction score data
        /// </returns>
        public Model.BusinessModel.Reports.UserSatisfactionScore.UserSatisfactionScoreData GetUserSatisfactionScoreReportGeneralFilters()
        {
            return GetRequest<Model.BusinessModel.Reports.UserSatisfactionScore.UserSatisfactionScoreData>("GetUserSatisfactionScoreReportGeneralFilters", null);
        }

        #endregion
    }
}
