using LI.BusinessLayer.SubSite;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.Library;
using LI.Core.Common.Constants.Report;
using LI.Core.Extensions;
using LI.Core.Solr.Field;
using LI.Data.Repository.Company;
using LI.Model.BusinessModel.Reports.CatalogUsage;
using LI.SolrClient.Query;
using LI.SolrClient.Search;
using LI.SolrClient.Search.Parameters;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace LI.BusinessLayer.Report.CatalogUsage
{
    /// <summary>
    /// Catalog usage report query generator class
    /// </summary>
    public class CatalogUsageReportQueryGenerator : BusinessBase, ICatalogUsageReportQueryGenerator
    {
        #region Member variables

        /// <summary>
        /// The sub-site information
        /// </summary>
        private readonly ISubSiteInformation _subSiteInformation;

        /// <summary>
        /// The report unit of work
        /// </summary>
        private readonly IReportUnitOfWork _reportUnitOfWork;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="CatalogUsageReportQueryGenerator" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="subSiteInformation">The sub site information.</param>
        /// <param name="reportUnitOfWork">The report unit of work.</param>
        public CatalogUsageReportQueryGenerator(string subSiteCode, ISubSiteInformation subSiteInformation, IReportUnitOfWork reportUnitOfWork)
        {
            _subSiteInformation = subSiteInformation;
            _reportUnitOfWork = reportUnitOfWork;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Generate solr query builder.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>Returns solr query to get data</returns>
        public QueryBuilder Generate(CatalogUsageReportRequest request)
        {
            if (request != null)
            {
                ISolrQuery solrQuery = request.CompanyIds.HasItem() ? new SolrMultipleValueFieldQuery(AppUsageIndex.CompanyId, request.CompanyIds.Select(q => q.ToString(CultureInfo.InvariantCulture))) : SolrQuery.All;
                return new QueryBuilder(solrQuery)
                {
                    Rows = 0,
                    Start = 0,
                    FilterQueries = GetFilterQueries(request),
                    Facet = new FacetParameters { Facets = ReportUtility.GetChartFacetsForSearch(request.ReportPeriod, false) }
                };
            }
            return null;
        }

        /// <summary>
        /// Gets the filter queries.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns solr query filters List
        /// </returns>
        private List<ISolrQuery> GetFilterQueries(CatalogUsageReportRequest request)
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
            if (request.CustomerSegmentIds.HasItem())
            {
                var customerSegmentNames = _reportUnitOfWork.CustomerSegmentRepository.GetCustomerSegmentNames(request.CustomerSegmentIds);
                if (customerSegmentNames.HasItem())
                {
                    filterQueries.Add(new SolrMultipleValueFieldQuery(AppUsageIndex.CustomerSegment, customerSegmentNames));
                }
            }
            else if (request.CustomerSegmentUnitIds.HasItem() && !request.CustomerSegmentIds.HasItem())
            {
                var customerSegmentUnitNames = _reportUnitOfWork.CustomerSegmentUnitRepository.GetCustomerSegmentUnitNames(request.CustomerSegmentUnitIds);
                if (customerSegmentUnitNames.HasItem())
                {
                    filterQueries.Add(new SolrMultipleValueFieldQuery(AppUsageIndex.CustomerSegmentUnit, customerSegmentUnitNames));
                }
            }
            filterQueries.AddRange(GetCatalogReportMainQuery(request));
            filterQueries.AddRange(ReportUtility.GetFilterQueryForDateTimeRange(request.StartDate, request.EndDate, request.ReportOption));
            filterQueries.AddRange(ReportUtility.GetChartPeriodQuery(request.ReportPeriod));
            return filterQueries;
        }

        /// <summary>
        /// Gets the catalog report main query.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns main query for report
        /// </returns>
        private static IEnumerable<ISolrQuery> GetCatalogReportMainQuery(CatalogUsageReportRequest request)
        {
            var mainFilterQueries = new List<ISolrQuery>();
            switch (request.ReportType)
            {
                case CatalogUsageReportType.DocumentUsageReport:
                    mainFilterQueries.Add(new SolrFieldQuery(AppUsageIndex.EventId, EventType.LibraryCatalog.ToString(CultureInfo.InvariantCulture)));
                    mainFilterQueries.AddRange(GetFilterQueryForPublisher(request.Publishers));
                    break;
                case CatalogUsageReportType.CheckInCheckOutReport:
                    mainFilterQueries.Add(GetCheckInCheckOutTypeSpecificQuery(request.CatalogTransactionType));
                    break;
            }
            return mainFilterQueries;
        }

        /// <summary>
        /// Gets the filter query for publisher and publication titles.
        /// </summary>
        /// <param name="publishers">The publishers.</param>
        /// <returns>
        /// Returns query for publisher
        /// </returns>
        private static IEnumerable<ISolrQuery> GetFilterQueryForPublisher(IEnumerable<string> publishers)
        {
            var query = new List<ISolrQuery>();
            var filteredPublishers = publishers.Where(x => !string.IsNullOrWhiteSpace(x)).ToList();
            if (filteredPublishers.HasItem())
            {
                query.Add(new SolrMultipleValueFieldQuery(AppUsageIndex.PublisherSearch, filteredPublishers));
            }
            else
            {
                query.Add(new SolrHasValueQuery(AppUsageIndex.PublisherSearch));
            }
            return query;
        }

        /// <summary>
        /// Gets the check-in check-out type specific query.
        /// </summary>
        /// <param name="transactionType">Type of the transaction.</param>
        /// <returns>
        /// Returns solr query for check-in/out event
        /// </returns>
        private static ISolrQuery GetCheckInCheckOutTypeSpecificQuery(string transactionType)
        {
            var checkInEventQuery = new SolrFieldQuery(AppUsageIndex.EventId, EventType.LibraryCatalogCheckIn.ToString(CultureInfo.InvariantCulture));
            var checkOutEventQuery = new SolrFieldQuery(AppUsageIndex.EventId, EventType.LibraryCatalogCheckout.ToString(CultureInfo.InvariantCulture));
            switch (transactionType)
            {
                case LibraryCatalogBorrowAction.CheckIn:
                    return checkInEventQuery;

                case LibraryCatalogBorrowAction.Checkout:
                    return checkOutEventQuery;

                default:
                    return new SolrMultipleCriteriaQuery(new List<ISolrQuery> { checkInEventQuery, checkOutEventQuery }, QueryOperator.Or);
            }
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
