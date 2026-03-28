using LI.BusinessLayer.SubSite;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Core.Solr.Field;
using LI.Data.Repository.Company;
using LI.Model.BusinessModel.Reports.Users;
using LI.SolrClient.Query;
using LI.SolrClient.Search;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace LI.BusinessLayer.Report.Users
{
    /// <summary>
    /// The users report query generator class.
    /// </summary>
    public class UsersReportQueryGenerator : BusinessBase, IUsersReportQueryGenerator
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
        /// Initializes a new instance of the <see cref="UsersReportQueryGenerator" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="subSiteInformation">The sub site information.</param>
        /// <param name="reportUnitOfWork">The report unit of work.</param>
        public UsersReportQueryGenerator(string subSiteCode, ISubSiteInformation subSiteInformation, IReportUnitOfWork reportUnitOfWork)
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
        public QueryBuilder Generate(UsersReportRequest request)
        {
            QueryBuilder queryBuilder = null;
            if (request != null)
            {
                ISolrQuery solrQuery = request.CompanyIds.HasItem() ? new SolrMultipleValueFieldQuery(AppUsageIndex.CompanyId, request.CompanyIds.Select(x => x.ToString(CultureInfo.InvariantCulture))) : SolrQuery.All;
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
        private ICollection<ISolrQuery> GetFilterQueries(UsersReportRequest request)
        {
            var filterQueries = new List<ISolrQuery>();
            var subSites = GetSubSites(request.SubSiteId);
            if (subSites.HasItem())
            {
                filterQueries.Add(ReportUtility.GetFilterQueryForSites(subSites));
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
            filterQueries.AddRange(GetEventIds());
            filterQueries.AddRange(ReportUtility.GetFilterQueryForDateTimeRange(request.StartDate, request.EndDate, request.ReportOption));
            return filterQueries;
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

        /// <summary>
        /// Get filter query for event ids.
        /// </summary>
        /// <returns>
        /// Returns facet query for events
        /// </returns>
        private static IEnumerable<ISolrQuery> GetEventIds()
        {
            var eventIds = new List<string>();
            eventIds.AddRange(new List<string>()
            {
                EventType.DocumentAccessed.ToString(CultureInfo.InvariantCulture),
                EventType.DocumentAccessedFromApi.ToString(CultureInfo.InvariantCulture),
                EventType.SearchData.ToString(CultureInfo.InvariantCulture)
            });
            return new List<ISolrQuery> { new SolrMultipleValueFieldQuery(AppUsageIndex.EventId, eventIds) };
        }

        #endregion

    }
}
