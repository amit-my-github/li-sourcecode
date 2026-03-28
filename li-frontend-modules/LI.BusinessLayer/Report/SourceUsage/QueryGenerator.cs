using LI.BusinessLayer.Digibieb;
using LI.BusinessLayer.SubSite;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.Report;
using LI.Core.Extensions;
using LI.Core.Solr.Field;
using LI.Data.Repository.Company;
using LI.Model.BusinessModel.Reports;
using LI.SolrClient.Query;
using LI.SolrClient.Search;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace LI.BusinessLayer.Report.SourceUsage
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
        /// The source provider
        /// </summary>
        private readonly ISourceProvider _sourceProvider;

        /// <summary>
        /// The report unit of work
        /// </summary>
        private readonly IReportUnitOfWork _reportUnitOfWork;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="QueryGenerator" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="subSiteInformation">The sub site information.</param>
        /// <param name="sourceProvider">The source provider.</param>
        /// <param name="reportUnitOfWork">The report unit of work.</param>
        public QueryGenerator(string subSiteCode, ISubSiteInformation subSiteInformation, ISourceProvider sourceProvider, IReportUnitOfWork reportUnitOfWork)
        {
            _subSiteInformation = subSiteInformation;
            _sourceProvider = sourceProvider;
            _reportUnitOfWork = reportUnitOfWork;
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
            _sourceProvider.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _sourceProvider.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Gets the query.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns solr query to get data
        /// </returns>
        public QueryBuilder Generate(SourceUsageReportRequest request)
        {
            if (request == null) return null;
            if (request.CompanyIds != null && request.CompanyIds.Count > 0)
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
        /// Generate the specified request.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>Returns solr query to get data</returns>
        public QueryBuilder Generate(Model.BusinessModel.Reports.SourceUsage.SourceUsageReportRequest request)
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
        /// Gets the filter queries.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns List of filter queries
        /// </returns>
        private List<ISolrQuery> GetFilterQueries(SourceUsageReportRequest request)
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
            if (request.IsPublisher)
            {
                var sources = _sourceProvider.GetSources(request.Publisher, request.UserId);
                if (sources.Count > 0)
                {
                    filterQueries.Add(new SolrNotQuery(new SolrMultipleValueFieldQuery(AppUsageIndex.DocumentSource, sources) { Operator = QueryOperator.Or }));
                }
            }

            var publicSourceAccessCodes = GetPublicSourceAccessCodes(new List<string> { request.PublicationTitle });
            if (request.SourceTypes.HasItem() || publicSourceAccessCodes.HasItem())
            {
                var sources = _sourceProvider.GetSources(request.SourceTypes, request.UserId, publicSourceAccessCodes);
                if (sources.Count > 0)
                {
                    filterQueries.Add(new SolrMultipleValueFieldQuery(AppUsageIndex.DocumentSource, sources) { Operator = QueryOperator.Or });
                }
            }
            filterQueries.Add(new SolrNotQuery(new SolrMultipleValueFieldQuery(AppUsageIndex.DocumentSource, ExcludedSources.Sources) { Operator = QueryOperator.Or }));
            filterQueries.AddRange(GetFilterQueryForPublisherAndPublicationTitles(request.Publisher, request.PublicationTitle));
            filterQueries.AddRange(GetEventIdFilters(request.ApplicationId, false));
            var convertStartDate = request.StartDate.Date;
            var startDate = convertStartDate.ToString(DateFormat.YearMonthDay, CultureInfo.InvariantCulture);
            var convertEndDate = request.EndDate.Date;
            var endDate = convertEndDate.ToString(DateFormat.YearMonthDay, CultureInfo.InvariantCulture);
            filterQueries.Add(ReportUtility.GetFilterQueryForDateRange(Convert.ToInt32(startDate, CultureInfo.InvariantCulture), Convert.ToInt32(endDate, CultureInfo.InvariantCulture)));
            return filterQueries;
        }

        /// <summary>
        /// Gets the filter queries.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns filter list 
        /// </returns>
        private List<ISolrQuery> GetFilterQueries(Model.BusinessModel.Reports.SourceUsage.SourceUsageReportRequest request)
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
            if (request.EmailDomains.HasItem())
            {
                var queries = request.EmailDomains.Select(x => new SolrContainQuery(AppUsageIndex.UserEmailAddressSearch, x)).ToList();
                filterQueries.Add(new SolrMultipleCriteriaQuery(queries, QueryOperator.Or));
            }
            var publicSourceAccessCodes = GetPublicSourceAccessCodes(request.OtherFilters);
            if (request.SourceTypes.HasItem() || publicSourceAccessCodes.HasItem())
            {
                var sources = _sourceProvider.GetSources(request.SourceTypes, request.UserId, publicSourceAccessCodes);
                if (sources.Count > 0)
                {
                    filterQueries.Add(new SolrMultipleValueFieldQuery(AppUsageIndex.DocumentSource, sources) { Operator = QueryOperator.Or });
                }
            }
            filterQueries.Add(new SolrNotQuery(new SolrMultipleValueFieldQuery(AppUsageIndex.DocumentSource, ExcludedSources.Sources) { Operator = QueryOperator.Or }));
            filterQueries.AddRange(GetFilterQueryForPublisherAndPublicationTitles(request.Publishers, request.PublicationTitles));
            filterQueries.AddRange(GetEventIdFilters(request.ApplicationId, true));
            filterQueries.AddRange(ReportUtility.GetFilterQueryForDateTimeRange(request.StartDate, request.EndDate, request.ReportOption));
            return filterQueries;
        }

        /// <summary>
        /// Gets the public source access codes.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Return public source access codes
        /// </returns>
        private ICollection<string> GetPublicSourceAccessCodes(ICollection<string> request)
        {
            var publicSourceAccessCodes = new List<string>();
            if (request.Contains(PublicationTitleFilter.Public))
            {
                var accessCodes = _reportUnitOfWork.AccessCodeRepository.GetFreeAccessCodes();
                if (accessCodes.HasItem())
                {
                    publicSourceAccessCodes.AddRange(accessCodes);
                }
            }
            return publicSourceAccessCodes;
        }

        /// <summary>
        /// Gets the filter query for publisher and publication titles.
        /// </summary>
        /// <param name="publisher">The publisher.</param>
        /// <param name="publicationTitle">The publication title.</param>
        /// <returns>
        /// Returns filter query for publisher and publication title
        /// </returns>
        private static IEnumerable<ISolrQuery> GetFilterQueryForPublisherAndPublicationTitles(string publisher, string publicationTitle)
        {
            var query = new List<ISolrQuery>();
            if (!string.IsNullOrWhiteSpace(publisher) && !string.IsNullOrWhiteSpace(publicationTitle))
            {
                var allPublicationTitleFilters = new[] { PublicationTitleFilter.All, PublicationTitleFilter.Public };
                if (string.Equals(publisher, "0", StringComparison.OrdinalIgnoreCase) && allPublicationTitleFilters.Contains(publicationTitle, StringComparer.OrdinalIgnoreCase))
                {
                    query.Add(new SolrHasValueQuery(AppUsageIndex.PublisherSearch));
                    query.Add(new SolrHasValueQuery(AppUsageIndex.DocumentSourceSearch));
                }
                else if (string.Equals(publisher, "0", StringComparison.OrdinalIgnoreCase) && !allPublicationTitleFilters.Contains(publicationTitle, StringComparer.OrdinalIgnoreCase))
                {
                    query.Add(new SolrHasValueQuery(AppUsageIndex.PublisherSearch));
                    query.Add(new SolrFieldQuery(AppUsageIndex.DocumentSourceSearch, publicationTitle));
                }
                else if (!string.Equals(publisher, "0", StringComparison.OrdinalIgnoreCase) && allPublicationTitleFilters.Contains(publicationTitle, StringComparer.OrdinalIgnoreCase))
                {
                    query.Add(new SolrFieldQuery(AppUsageIndex.PublisherSearch, publisher));
                    query.Add(new SolrHasValueQuery(AppUsageIndex.DocumentSourceSearch));
                }
                else if (!string.Equals(publisher, "0", StringComparison.OrdinalIgnoreCase) && !allPublicationTitleFilters.Contains(publicationTitle, StringComparer.OrdinalIgnoreCase))
                {
                    query.Add(new SolrFieldQuery(AppUsageIndex.PublisherSearch, publisher));
                    query.Add(new SolrFieldQuery(AppUsageIndex.DocumentSourceSearch, publicationTitle));
                }
            }
            return query;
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
        /// Get filter query for event ids.
        /// </summary>
        /// <param name="applicationId">The application identifier.</param>
        /// <param name="isNewReportRequest">if set to <c>true</c> then exclude ipad event identifier for report request.</param>
        /// <returns>
        /// Returns facet query for events
        /// </returns>
        private static IEnumerable<ISolrQuery> GetEventIdFilters(int? applicationId, bool isNewReportRequest)
        {
            var events = new List<string>();
            if (applicationId != null && applicationId > 0)
            {
                if (applicationId == Core.Common.Constants.ApplicationId.Web)
                {
                    events.AddRange(new List<string> { EventType.DocumentAccessed.ToString(CultureInfo.InvariantCulture), EventType.SearchData.ToString(CultureInfo.InvariantCulture) });
                    if (!isNewReportRequest)
                    {
                        events.Add(EventType.IpadOpenDocument.ToString(CultureInfo.InvariantCulture));
                    }
                }
                else if (applicationId == Core.Common.Constants.ApplicationId.Api)
                {
                    events.Add(EventType.DocumentAccessedFromApi.ToString(CultureInfo.InvariantCulture));
                }
            }
            else
            {
                events.AddRange(new List<string>() { EventType.DocumentAccessed.ToString(CultureInfo.InvariantCulture), EventType.SearchData.ToString(CultureInfo.InvariantCulture), EventType.DocumentAccessedFromApi.ToString(CultureInfo.InvariantCulture) });
                if (!isNewReportRequest)
                {
                    events.Add(EventType.IpadOpenDocument.ToString(CultureInfo.InvariantCulture));
                }
            }
            return new List<ISolrQuery> { new SolrMultipleValueFieldQuery(AppUsageIndex.EventId, events) };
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