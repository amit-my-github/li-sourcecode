using LI.BusinessLayer.SubSite;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Core.Solr.Field;
using LI.Data.Repository.Company;
using LI.Model.BusinessModel.Reports;
using LI.SolrClient.Query;
using LI.SolrClient.Search;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;

namespace LI.BusinessLayer.Report.UserVisit
{
    /// <summary>
    /// Query generator class
    /// </summary>
    public class QueryGenerator : BusinessBase, IQueryGenerator
    {
        #region Constructors & Finalizers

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

        /// <summary>
        /// Initializes a new instance of the <see cref="QueryGenerator" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="subSiteInformation">The sub site information.</param>
        /// <param name="reportUnitOfWork">The report unit of work.</param>
        public QueryGenerator(string subSiteCode, ISubSiteInformation subSiteInformation, IReportUnitOfWork reportUnitOfWork)
        {
            _subSiteInformation = subSiteInformation;
            _reportUnitOfWork = reportUnitOfWork;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the query.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns solr query to get data
        /// </returns>
        public QueryBuilder Generate(UserVisitReportRequest requestData)
        {
            if (requestData == null)
            {
                return null;
            }
            if (requestData.CompanyIds.HasItem())
            {
                var companyIds = requestData.CompanyIds.Select(q => q.ToString(CultureInfo.InvariantCulture));
                var solrQuery = new SolrMultipleValueFieldQuery(AppUsageIndex.CompanyId, companyIds);
                var query = new QueryBuilder(solrQuery)
                {
                    Rows = 0,
                    Start = 0,
                    FilterQueries = GetFilterQueries(requestData)
                };
                return query;
            }
            else
            {
                var query = new QueryBuilder(SolrQuery.All)
                {
                    Rows = 0,
                    Start = 0,
                    FilterQueries = GetFilterQueries(requestData)
                };
                return query;
            }

        }

        /// <summary>
        /// Generate the specified request.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>Returns solr query to get data</returns>
        public QueryBuilder Generate(Model.BusinessModel.Reports.GeneralReport.UserVisitReportRequest request)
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
        /// Returns filter list 
        /// </returns>
        private List<ISolrQuery> GetFilterQueries(Model.BusinessModel.Reports.GeneralReport.UserVisitReportRequest request)
        {
            var filterQueries = new List<ISolrQuery>();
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
            filterQueries.AddRange(new List<ISolrQuery> { new SolrMultipleValueFieldQuery(AppUsageIndex.EventId, EventType.UserVisits.ToString(CultureInfo.InvariantCulture)) });
            filterQueries.AddRange(ReportUtility.GetFilterQueryForDateTimeRange(request.StartDate, request.EndDate, request.ReportOption));
            return filterQueries;
        }

        /// <summary>
        /// Gets the filter queries.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns List of filter queries
        /// </returns>
        private List<ISolrQuery> GetFilterQueries(UserVisitReportRequest requestData)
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
            if (requestData.SegmentName != null)
            {
                filterQueries.Add(ReportUtility.GetFilterQueryForSegmentName(requestData.SegmentName));
            }
            var query = ReportUtility.GetFilterQueryForDepartmentAndFunction(requestData.DepartmentName, requestData.FunctionName);
            if (query != null && query.Count > 0)
            {
                filterQueries.AddRange(query);
            }
            filterQueries.AddRange(GetEventId());
            var convertStartDate = requestData.StartDate.Date;
            var startDate = convertStartDate.ToString(DateFormat.YearMonthDay, CultureInfo.InvariantCulture);
            var convertEndDate = requestData.EndDate.Date;
            var endDate = convertEndDate.ToString(DateFormat.YearMonthDay, CultureInfo.InvariantCulture);
            filterQueries.Add(ReportUtility.GetFilterQueryForDateRange(Convert.ToInt32(startDate, CultureInfo.InvariantCulture), Convert.ToInt32(endDate, CultureInfo.InvariantCulture)));
            return filterQueries;
        }

        /// <summary>
        /// Gets the event identifier.
        /// </summary>
        /// <returns></returns>
        private static IEnumerable<ISolrQuery> GetEventId()
        {
            var query = new List<ISolrQuery>();
            var searchEvents = new List<int>();
            searchEvents.AddRange(new Collection<int> { EventType.UserVisits });
            query.Add(new SolrMultipleValueFieldQuery(AppUsageIndex.EventId, searchEvents.Select(q => q.ToString(CultureInfo.InvariantCulture))));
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