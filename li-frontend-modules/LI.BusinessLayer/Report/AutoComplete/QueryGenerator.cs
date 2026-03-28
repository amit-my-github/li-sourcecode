using LI.BusinessLayer.Company;
using LI.BusinessLayer.SubSite;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.Report;
using LI.Core.Extensions;
using LI.Core.Solr.Field;
using LI.Model.BusinessModel.Reports.AutoComplete;
using LI.SolrClient.Query;
using LI.SolrClient.Search;
using LI.SolrClient.Search.Facet;
using LI.SolrClient.Search.Parameters;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace LI.BusinessLayer.Report.AutoComplete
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
        public QueryBuilder Generate(AutoCompleteReportRequest requestData)
        {
            if (requestData == null)
            {
                return null;
            }
            ISolrQuery solrQuery = requestData.CompanyIds.HasItem() ? new SolrMultipleValueFieldQuery(AppUsageIndex.CompanyId, requestData.CompanyIds.Select(q => q.ToString(CultureInfo.InvariantCulture))) : SolrQuery.All;
            var query = new QueryBuilder(solrQuery)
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
        private List<ISolrQuery> GetFilterQueries(AutoCompleteReportRequest requestData)
        {
            var filterQueries = new List<ISolrQuery>();
            var subSites = GetSubSites(requestData.SubSiteId);
            if (subSites.HasItem())
            {
                filterQueries.Add(ReportUtility.GetFilterQueryForSites(subSites));
            }
            filterQueries.AddRange(GetFilterQueryForAutoCompleteUsage());
            var isPreviousYearOption = !string.IsNullOrWhiteSpace(requestData.ReportOption) && string.Equals(requestData.ReportOption, SearchReportGroup.PreviousYear, StringComparison.OrdinalIgnoreCase);
            filterQueries.AddRange(GetFilterQueryForDateTimeRange(requestData.StartDate, requestData.EndDate, isPreviousYearOption));
            if (requestData.CustomerSegmentNames.HasItem())
            {
                var customerSegments = requestData.CustomerSegmentNames.Where(s => !string.IsNullOrWhiteSpace(s)).Distinct().ToList();
                filterQueries.Add(new SolrMultipleValueFieldQuery(AppUsageIndex.CustomerSegment, customerSegments));
            }
            else if (requestData.CustomerSegmentUnitNames.HasItem() && !requestData.CustomerSegmentNames.HasItem())
            {
                var customerUnitSegments = requestData.CustomerSegmentUnitNames.Where(s => !string.IsNullOrWhiteSpace(s)).Distinct().ToList();
                filterQueries.Add(new SolrMultipleValueFieldQuery(AppUsageIndex.CustomerSegmentUnit, customerUnitSegments));
            }
            return filterQueries;
        }

        /// <summary>
        /// Gets the filter query for date time range.
        /// </summary>
        /// <param name="startDateTime">The start date time.</param>
        /// <param name="endDateTime">The end date time.</param>
        /// <param name="isPreviousYearOption">if set to true is previous year option.</param>
        /// <returns>
        /// Returns facet query for date time range.
        /// </returns>
        private static IEnumerable<ISolrQuery> GetFilterQueryForDateTimeRange(DateTime startDateTime, DateTime endDateTime, bool isPreviousYearOption)
        {
            var query = new List<ISolrQuery>();
            var startDate = startDateTime.Date.ToString(DateFormat.YearMonthDay, CultureInfo.InvariantCulture);
            var endDate = endDateTime.Date.ToString(DateFormat.YearMonthDay, CultureInfo.InvariantCulture);
            if (isPreviousYearOption)
            {
                var previousStartDate = startDateTime.AddYears(-1);
                var previousEndDate = endDateTime.AddYears(-1);
                query.AddRange(new List<ISolrQuery>
                {
                    new SolrMultipleCriteriaQuery(new[] { ReportUtility.GetFilterQueryForDateRange(Convert.ToInt32(previousStartDate.Date.ToString(DateFormat.YearMonthDay, CultureInfo.InvariantCulture), CultureInfo.InvariantCulture),Convert.ToInt32(previousEndDate.Date.ToString(DateFormat.YearMonthDay, CultureInfo.InvariantCulture), CultureInfo.InvariantCulture)),
                        ReportUtility.GetFilterQueryForDateRange(Convert.ToInt32(startDate, CultureInfo.InvariantCulture), Convert.ToInt32(endDate, CultureInfo.InvariantCulture)) } , QueryOperator.Or)
                });
            }
            else
            {
                query.Add(ReportUtility.GetFilterQueryForDateRange(Convert.ToInt32(startDate, CultureInfo.InvariantCulture), Convert.ToInt32(endDate, CultureInfo.InvariantCulture)));
            }
            return query;
        }


        /// <summary>
        /// Gets the filter query for automatic complete usage.
        /// </summary>
        /// <returns>
        /// Returns filter query for automatic complete usage.
        /// </returns>
        private static IEnumerable<ISolrQuery> GetFilterQueryForAutoCompleteUsage()
        {
            return new List<ISolrQuery> { new SolrFieldQuery(AppUsageIndex.EventId, EventType.AutoCompleteUsageLog.ToString(CultureInfo.InvariantCulture)) };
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
        /// Gets the facets query.
        /// </summary>
        /// <param name="fieldName">Name of the field.</param>
        /// <returns>
        /// Returns Query builder
        /// </returns>
        public QueryBuilder GetFacetsQuery(string fieldName)
        {
            var query = new QueryBuilder(SolrQuery.All)
            {
                Rows = 0,
                Start = 0,
                Facet = new FacetParameters { Facets = new ISolrFacet[] { new SolrFacetField(fieldName) }, Limit = -1, MinCount = 1 },
                FilterQueries = new List<ISolrQuery> { new SolrFieldQuery(AppUsageIndex.EventId, EventType.AutoCompleteUsageLog.ToString(CultureInfo.InvariantCulture)) }
            };
            return query;
        }

        #endregion
    }

}
