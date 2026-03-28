using LI.BusinessLayer.SubSite;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Core.Solr.Field;
using LI.Model.BusinessModel.Reports;
using LI.SolrClient.Query;
using LI.SolrClient.Search;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;

namespace LI.BusinessLayer.Report.ApplicationUsage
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

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="QueryGenerator" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="subSiteInformation">The sub site information.</param>
        public QueryGenerator(string subSiteCode, ISubSiteInformation subSiteInformation)
        {
            _subSiteInformation = subSiteInformation;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods
        
        /// <summary>
        /// Gets the query.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns solr query to get data
        /// </returns>
        public QueryBuilder Generate(ApplicationUsageReportRequest request)
        {
            if (request == null)
            {
                return null;
            }
            if (request.CompanyIds.HasItem())
            {
                var companyIds = request.CompanyIds.Select(q => q.ToString(CultureInfo.InvariantCulture));
                var solrQuery = new SolrMultipleValueFieldQuery(AppUsageIndex.CompanyId, companyIds);
                var query = new QueryBuilder(solrQuery)
                {
                    Rows = 0,
                    Start = 0,
                    FilterQueries = GetFilterQueries(request)
                };
                return query;
            }
            else
            {
                var query = new QueryBuilder(SolrQuery.All)
                {
                    Rows = 0,
                    Start = 0,
                    FilterQueries = GetFilterQueries(request)
                };
                return query;
            }

        }

        /// <summary>
        /// Gets the filter queries.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns List of filter queries
        /// </returns>
        private List<ISolrQuery> GetFilterQueries(ApplicationUsageReportRequest request)
        {
            var filterQueries = new List<ISolrQuery>();
            var subSites = GetSubSites(request.SubSiteId);
            if (subSites.HasItem())
            {
                filterQueries.Add(ReportUtility.GetFilterQueryForSites(subSites));
            }
            if (request.ApplicationId.HasValue && request.ApplicationId.Value != 0)
            {
                filterQueries.Add(ReportUtility.GetFilterQueryForApplicationId(request.ApplicationId.Value));
            }
            var query = ReportUtility.GetFilterQueryForDepartmentAndFunction(request.DepartmentName, request.FunctionName);
            if (query != null && query.Count > 0)
            {
                filterQueries.AddRange(query);
            }
            if (request.SearchTypeIds != null && request.SearchTypeIds.Count > 0)
            {
                var searchTypeIds = request.SearchTypeIds.Select(q => q.ToString(CultureInfo.InvariantCulture));
                filterQueries.AddRange(GetFilterQueryForSearchTypeIds(searchTypeIds, request.ApplicationId, request.SearchTypeName));
            }
            var convertStartDate = request.StartDate.Date;
            var startDate = convertStartDate.ToString(DateFormat.YearMonthDay, CultureInfo.InvariantCulture);
            var convertEndDate = request.EndDate.Date;
            var endDate = convertEndDate.ToString(DateFormat.YearMonthDay, CultureInfo.InvariantCulture);
            filterQueries.Add(ReportUtility.GetFilterQueryForDateRange(Convert.ToInt32(startDate, CultureInfo.InvariantCulture), Convert.ToInt32(endDate, CultureInfo.InvariantCulture)));
            return filterQueries;
        }

        /// <summary>
        /// Get filters the query for search type ids.
        /// </summary>
        /// <param name="searchTypeIds">The search type ids.</param>
        /// <param name="applicationId">The application identifier.</param>
        /// <param name="searchTypeName">Name of the search type.</param>
        /// <returns>
        /// Returns facet query for search types
        /// </returns>
        private static IEnumerable<ISolrQuery> GetFilterQueryForSearchTypeIds(IEnumerable<string> searchTypeIds, int? applicationId, string searchTypeName)
        {
            var query = new List<ISolrQuery>{ new SolrMultipleValueFieldQuery(AppUsageIndex.SearchTypeId, searchTypeIds) };
            var searchEvents = new List<int>();
            var isRequestForCrossReferenceSearchUsage = !string.IsNullOrWhiteSpace(searchTypeName) && searchTypeName.Equals(ReportSearchType.CrossReferenceType, StringComparison.OrdinalIgnoreCase);
            switch (applicationId)
            {
                case 1:
                    searchEvents.AddRange(isRequestForCrossReferenceSearchUsage ? new Collection<int> {EventType.CrossReferenceQuery} : new Collection<int> {EventType.SearchData, EventType.PublisherSubscriptionApiInvoked, EventType.WordClusterAdditionBySruXmlOperation});
                    break;
                case 2:
                    searchEvents.Add(isRequestForCrossReferenceSearchUsage ? EventType.IpadOpenCrossReferencePage : EventType.SearchFromIpad);
                    break;
                case 3:
                    searchEvents.Add(isRequestForCrossReferenceSearchUsage ? EventType.InValid: EventType.SearchDataFromApi);
                    break;
                default:
                    searchEvents.AddRange(isRequestForCrossReferenceSearchUsage ? new Collection<int> { EventType.CrossReferenceQuery, EventType.IpadOpenCrossReferencePage } : new Collection <int> { EventType.SearchData, EventType.PublisherSubscriptionApiInvoked, EventType.WordClusterAdditionBySruXmlOperation, EventType.SearchFromIpad, EventType.SearchDataFromApi });
                    break;
            }
            if (searchEvents.Count > 0)
            {
                query.Add(new SolrMultipleValueFieldQuery(AppUsageIndex.EventId, searchEvents.Select(q => q.ToString(CultureInfo.InvariantCulture))));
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
            return subSiteId.HasValue && subSiteId.Value > 0 ? new List<string> { subSiteId.Value.ToString(CultureInfo.InvariantCulture) } : _subSiteInformation.GetAllSubSites().Select(item => item.Id.ToString(CultureInfo.InvariantCulture)).ToList();
        }

        #endregion
    }
}