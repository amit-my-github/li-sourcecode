using LI.BusinessLayer.SubSite;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Core.Solr.Field;
using LI.Data.Repository.Company;
using LI.SolrClient.Query;
using LI.SolrClient.Search;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace LI.BusinessLayer.Report.Library
{
    /// <summary>
    /// Library report query generator class
    /// </summary>
    public class LibraryReportQueryGenerator : BusinessBase, ILibraryReportQueryGenerator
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
        /// Initializes a new instance of the <see cref="LibraryReportQueryGenerator" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="subSiteInformation">The sub site information.</param>
        /// <param name="reportUnitOfWork">The report unit of work.</param>
        public LibraryReportQueryGenerator(string subSiteCode, ISubSiteInformation subSiteInformation, IReportUnitOfWork reportUnitOfWork)
        {
            _subSiteInformation = subSiteInformation;
            _reportUnitOfWork = reportUnitOfWork;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Generate the specified request.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>Returns solr query to get data</returns>
        public QueryBuilder Generate(Model.BusinessModel.Reports.Library.LibraryReportRequest request)
        {
            QueryBuilder queryBuilder = null;
            if (request != null)
            {
                ISolrQuery solrQuery = request.CompanyIds.HasItem() ? new SolrMultipleValueFieldQuery(AppUsageIndex.CompanyId, request.CompanyIds.Select(q => q.ToString(CultureInfo.InvariantCulture))) : SolrQuery.All;
                queryBuilder = new QueryBuilder(solrQuery)
                {
                    Rows = 0,
                    Start = 0,
                    FilterQueries = GetFilterQueries(request)
                };
            }
            return queryBuilder;
        }

        /// <summary>
        /// Generates for shop purchases.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>Returns solr query to get data</returns>
        public QueryBuilder GenerateForShopPurchases(Model.BusinessModel.Reports.Library.LibraryReportRequest request)
        {
            QueryBuilder queryBuilder = null;
            if (request != null)
            {
                ISolrQuery solrQuery = request.CompanyIds.HasItem() ? new SolrMultipleValueFieldQuery(AppUsageIndex.CompanyId, request.CompanyIds.Select(q => q.ToString(CultureInfo.InvariantCulture))) : SolrQuery.All;
                queryBuilder = new QueryBuilder(solrQuery)
                {
                    Rows = 0,
                    Start = 0,
                    FilterQueries = GetFilterQueriesForShopPurchases(request)
                };
            }
            return queryBuilder;
        }

        /// <summary>
        /// Gets the filter queries.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns filter list 
        /// </returns>
        private List<ISolrQuery> GetFilterQueries(Model.BusinessModel.Reports.Library.LibraryReportRequest request)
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
            filterQueries.Add(new SolrFieldQuery(AppUsageIndex.EventId, EventType.OpenLibraryBook.ToString(CultureInfo.InvariantCulture)));
            filterQueries.AddRange(GetFilterQueryForPublisherAndPublicationTitles(request.Publishers, request.PublicationTitles));
            filterQueries.AddRange(ReportUtility.GetFilterQueryForDateTimeRange(request.StartDate, request.EndDate, request.ReportOption));
            return filterQueries;
        }

        /// <summary>
        /// Gets the filter queries for shop purchases.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Return filter queries.
        /// </returns>
        private List<ISolrQuery> GetFilterQueriesForShopPurchases(Model.BusinessModel.Reports.Library.LibraryReportRequest request)
        {
            var filterQueries = new List<ISolrQuery>
            {
                new SolrFieldQuery(AppUsageIndex.EventId, EventType.LibraryBookPurchase.ToString(CultureInfo.InvariantCulture))
            };
            if (request.OrderTypes.HasItem())
            {
                filterQueries.Add(new SolrMultipleValueFieldQuery(AppUsageIndex.BookPurchasedFrom, request.OrderTypes.Where(s => !string.IsNullOrWhiteSpace(s)).Distinct().ToList()));
            }
            if (request.CustomerSegmentIds.HasItem())
            {
                var customerSegmentNames = _reportUnitOfWork.CustomerSegmentRepository.GetCustomerSegmentNames(request.CustomerSegmentIds);
                if (customerSegmentNames.HasItem())
                {
                    filterQueries.Add(new SolrMultipleValueFieldQuery(AppUsageIndex.CustomerSegment, customerSegmentNames));
                }
            }
            else if (request.CustomerSegmentUnitIds.HasItem())
            {
                var customerSegmentUnitNames = _reportUnitOfWork.CustomerSegmentUnitRepository.GetCustomerSegmentUnitNames(request.CustomerSegmentUnitIds);
                if (customerSegmentUnitNames.HasItem())
                {
                    filterQueries.Add(new SolrMultipleValueFieldQuery(AppUsageIndex.CustomerSegmentUnit, customerSegmentUnitNames));
                }
            }
            filterQueries.AddRange(GetFilterQueryForPublisherAndPublicationTitles(request.Publishers, request.PublicationTitles));
            filterQueries.AddRange(ReportUtility.GetFilterQueryForDateTimeRange(request.StartDate, request.EndDate, request.ReportOption));
            return filterQueries;
        }

        /// <summary>
        /// Gets the filter queries for publisher and publication titles.
        /// </summary>
        /// <param name="publishers">The publishers.</param>
        /// <param name="publicationTitles">The publication titles.</param>
        /// <returns>
        /// Returns filter queries for publisher and publication titles
        /// </returns>
        private static IEnumerable<ISolrQuery> GetFilterQueryForPublisherAndPublicationTitles(IEnumerable<string> publishers, IEnumerable<string> publicationTitles)
        {
            var query = new List<ISolrQuery>();
            var filteredPublishers = publishers.Where(x => !string.IsNullOrWhiteSpace(x)).ToList();
            if (filteredPublishers.HasItem())
            {
                query.Add(new SolrMultipleValueFieldQuery(AppUsageIndex.PublisherSearch, filteredPublishers));
                var filteredPublicationTitles = publicationTitles.Where(x => !string.IsNullOrWhiteSpace(x)).ToList();
                if (filteredPublicationTitles.HasItem())
                {
                    query.Add(new SolrMultipleValueFieldQuery(AppUsageIndex.DocumentSourceSearch, filteredPublicationTitles));
                }
                else
                {
                    query.Add(new SolrHasValueQuery(AppUsageIndex.DocumentSourceSearch));
                }
            }
            else
            {
                query.Add(new SolrHasValueQuery(AppUsageIndex.PublisherSearch));
                query.Add(new SolrHasValueQuery(AppUsageIndex.DocumentSourceSearch));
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
