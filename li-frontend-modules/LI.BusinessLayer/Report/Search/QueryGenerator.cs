using LI.BusinessLayer.Company;
using LI.BusinessLayer.SubSite;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Core.Solr.Field;
using LI.Model.BusinessModel.Reports.Search;
using LI.SolrClient.Query;
using LI.SolrClient.Search;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace LI.BusinessLayer.Report.Search
{
    /// <summary>
    /// Query generator class
    /// </summary>
    public class QueryGenerator : BusinessBase, IQueryGenerator
    {
        #region Member variables

        /// <summary>
        /// The sub-site information
        /// </summary>
        private readonly ISubSiteInformation _subSiteInformation;

        /// <summary>
        /// The company list provider
        /// </summary>
        private readonly ICompanyListProvider _companyListProvider;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="QueryGenerator" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="subSiteInformation">The sub site information.</param>
        /// <param name="companyListProvider">The company list provider.</param>
        public QueryGenerator(string subSiteCode, ISubSiteInformation subSiteInformation, ICompanyListProvider companyListProvider)
        {
            _subSiteInformation = subSiteInformation;
            _companyListProvider = companyListProvider;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Called when sub site code changed.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        public override void OnSubSiteCodeChange(string subSiteCode)
        {
            base.OnSubSiteCodeChange(subSiteCode);
            _companyListProvider.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _companyListProvider.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Gets the query.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns solr query to get data
        /// </returns>
        public QueryBuilder Generate(SearchReportRequest requestData)
        {
            if (requestData == null)
            {
                return null;
            }
            var query = new QueryBuilder(!string.IsNullOrWhiteSpace(requestData.SearchQuery) ? new SolrQuery(requestData.SearchQuery) : SolrQuery.All)
            {
                Rows = 0,
                Start = 0,
                FilterQueries = GetFilterQueries(requestData)
            };
            return query;
        }

        /// <summary>
        /// Gets the filter queries.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns List of filter queries
        /// </returns>
        private List<ISolrQuery> GetFilterQueries(SearchReportRequest requestData)
        {
            var filterQueries = new List<ISolrQuery>();
            var subSites = GetSubSites(requestData.SubSiteId);
            if (subSites.HasItem())
            {
                filterQueries.Add(ReportUtility.GetFilterQueryForSites(subSites));
            }
            if (requestData.ApplicationId.HasValue && requestData.ApplicationId.Value != 0)
            {
                filterQueries.Add(ReportUtility.GetFilterQueryForApplicationId(requestData.ApplicationId.Value));
            }
            filterQueries.AddRange(ReportUtility.GetFilterQueryForDateTimeRange(requestData.StartDate, requestData.EndDate, requestData.ReportOption));
            SetCompanyIds(requestData);
            if (requestData.CompanyIds.HasItem())
            {
                var companies = requestData.CompanyIds.Select(q => q.ToString(CultureInfo.InvariantCulture));
                filterQueries.Add(new SolrMultipleValueFieldQuery(AppUsageIndex.CompanyId, companies));
            }
            if (requestData.IsApplySearchPerformance)
            {
                filterQueries.Add(new SolrFieldQuery(AppUsageIndex.EventId, EventType.PerformSearch.ToString(CultureInfo.InvariantCulture)));
            }
            else
            {
                filterQueries.AddRange(GetFilterQueryForSearchTypeIds(requestData.ApplicationId));
                if (requestData.CustomerSegmentNames.HasItem())
                {
                    var customerSegments = requestData.CustomerSegmentNames.Where(s => !string.IsNullOrWhiteSpace(s)).Distinct().ToList();
                    filterQueries.Add(new SolrMultipleValueFieldQuery(AppUsageIndex.CustomerSegment, customerSegments));
                }
                else if (requestData.CustomerSegmentUnitNames.HasItem() && !requestData.CustomerSegmentNames.HasItem())
                {
                    var customerSegmentUnits = requestData.CustomerSegmentUnitNames.Where(s => !string.IsNullOrWhiteSpace(s)).Distinct().ToList();
                    filterQueries.Add(new SolrMultipleValueFieldQuery(AppUsageIndex.CustomerSegmentUnit, customerSegmentUnits));
                }
                else if (requestData.AccountManagers.HasItem() && !requestData.CustomerSegmentUnitNames.HasItem() && !requestData.CustomerSegmentNames.HasItem())
                {
                    var companyIds = _companyListProvider.GetCompanyIdsByAccountManagers(requestData.AccountManagers);
                    if (companyIds.HasItem())
                    {
                        filterQueries.Add(new SolrMultipleValueFieldQuery(AppUsageIndex.CompanyId, companyIds.Select(q => q.ToString(CultureInfo.InvariantCulture))));
                    }
                }
                filterQueries.AddRange(GetEmailDomains(requestData));
            }
            return filterQueries;
        }

        /// <summary>
        /// Gets the email domains.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>/// Returns facet query for email domains</returns>
        private static IEnumerable<ISolrQuery> GetEmailDomains(SearchReportRequest requestData)
        {
            var query = new List<ISolrQuery>();
            if (requestData.EmailDomains.HasItem())
            {
                var queries = requestData.EmailDomains.Select(x => new SolrContainQuery(AppUsageIndex.UserEmailAddressSearch, x)).ToList();
                query.Add(new SolrMultipleCriteriaQuery(queries, QueryOperator.Or));
            }
            return query;
        }

        /// <summary>
        /// Get filters the query for search type ids.
        /// </summary>
        /// <param name="applicationId">The application identifier.</param>
        /// <returns>
        /// Returns facet query for search types
        /// </returns>
        private static IEnumerable<ISolrQuery> GetFilterQueryForSearchTypeIds(int? applicationId)
        {
            var query = new List<ISolrQuery>();
            var searchTypeIdForWeb = new List<long>();
            var searchTypeIdForApi = new List<long>();
            switch (applicationId)
            {
                case 1:
                    searchTypeIdForWeb.AddRange(new List<long> { LoggingSearchType.SimpleSearch, LoggingSearchType.ComprehensiveSearch, LoggingSearchType.SearchInCrossReference });
                    query.AddRange(new List<ISolrQuery> { new SolrMultipleCriteriaQuery(new List<ISolrQuery> { new SolrFieldQuery(AppUsageIndex.EventId, EventType.PerformSearch.ToString(CultureInfo.InvariantCulture)), new SolrMultipleValueFieldQuery(AppUsageIndex.SearchTypeId, searchTypeIdForWeb.Select(q => q.ToString(CultureInfo.InvariantCulture))) }, QueryOperator.And) });
                    break;
                case 3:
                    searchTypeIdForApi.Add(LoggingSearchType.SimpleSearch);
                    query.AddRange(new List<ISolrQuery> { new SolrMultipleCriteriaQuery(new List<ISolrQuery> { new SolrFieldQuery(AppUsageIndex.EventId, EventType.SearchDataFromApi.ToString(CultureInfo.InvariantCulture)), new SolrMultipleValueFieldQuery(AppUsageIndex.SearchTypeId, searchTypeIdForApi.Select(q => q.ToString(CultureInfo.InvariantCulture))) }, QueryOperator.And) });
                    break;
                default:
                    searchTypeIdForWeb.AddRange(new List<long> { LoggingSearchType.SimpleSearch, LoggingSearchType.ComprehensiveSearch, LoggingSearchType.SearchInCrossReference });
                    searchTypeIdForApi.Add(LoggingSearchType.SimpleSearch);
                    query.AddRange(new List<ISolrQuery>
                    {
                        new SolrMultipleCriteriaQuery(new List<ISolrQuery>
                        {
                            new SolrMultipleCriteriaQuery(new List<ISolrQuery> {new SolrFieldQuery(AppUsageIndex.EventId, EventType.PerformSearch.ToString(CultureInfo.InvariantCulture)), new SolrMultipleValueFieldQuery(AppUsageIndex.SearchTypeId, searchTypeIdForWeb.Select(q => q.ToString(CultureInfo.InvariantCulture)))}, QueryOperator.And),
                            new SolrMultipleCriteriaQuery(new List<ISolrQuery> {new SolrFieldQuery(AppUsageIndex.EventId, EventType.SearchDataFromApi.ToString(CultureInfo.InvariantCulture)), new SolrMultipleValueFieldQuery(AppUsageIndex.SearchTypeId, searchTypeIdForApi.Select(q => q.ToString(CultureInfo.InvariantCulture)))}, QueryOperator.And)
                        }, QueryOperator.Or)
                    });
                    break;
            }
            return query;
        }

        /// <summary>
        /// Gets the sub sites.
        /// </summary>
        /// <param name="subSiteId">The sub site identifier.</param>
        /// <returns>
        /// Returns sub sites.
        /// </returns>
        private ICollection<string> GetSubSites(int? subSiteId)
        {
            return subSiteId.HasValue && subSiteId.Value > 0 ? new List<string> { subSiteId.Value.ToString(CultureInfo.InvariantCulture) } : _subSiteInformation.GetAllSubSites().Select(x => x.Id.ToString(CultureInfo.InvariantCulture)).ToList();
        }

        /// <summary>
        /// Sets the company ids and report period.
        /// </summary>
        /// <param name="request">The request.</param>
        private void SetCompanyIds(SearchReportRequest request)
        {
            if (!request.AccountManagers.HasItem() && !request.CompanyIds.HasItem())
            {
                var companyData = _companyListProvider.GetCompaniesByName(string.Empty, false, 0, false);
                if (companyData.HasItem())
                {
                    request.CompanyIds.AddRange(companyData.Select(item => item.CompanyId).ToList());
                }
            }
        }

        #endregion
    }
}
