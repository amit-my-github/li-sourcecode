using LI.BusinessLayer.Search;
using LI.Core.Common.Constants;
using LI.Core.Solr.Field;
using LI.Model.BusinessModel.Reports.AuditTrail;
using LI.SolrClient.Query;
using System;
using System.Collections.Generic;
using System.Globalization;

namespace LI.BusinessLayer.Report.AuditTrail
{
    /// <summary>
    /// Filter generator class
    /// </summary>
    public class FilterGenerator : BusinessBase, IFilterGenerator
    {
        #region Member variables

        /// <summary>
        /// The search text analyzer
        /// </summary>
        private readonly ISearchTextAnalyzer _searchTextAnalyzer;

        /// <summary>
        /// The filters
        /// </summary>
        private readonly List<ISolrQuery> _filters;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="FilterGenerator"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="searchTextAnalyzer">The search text analyzer.</param>
        public FilterGenerator(string subSiteCode, ISearchTextAnalyzer searchTextAnalyzer)
        {
            _searchTextAnalyzer = searchTextAnalyzer;
            _filters = new List<ISolrQuery>();
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Generates the specified search text.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns></returns>
        public List<ISolrQuery> Generate(AuditTrailRequest request)
        {
            if (request == null)
            {
                return new List<ISolrQuery>();
            }
            _filters.Add(new SolrFieldQuery(AppUsageIndex.CustomerCompanyId, request.CompanyId.ToString(CultureInfo.InvariantCulture)));
            var eventIds = new List<string>
            {
                EventType.CompanyCreated.ToString(CultureInfo.InvariantCulture),
                EventType.CompanyDeleted.ToString(CultureInfo.InvariantCulture),
                EventType.UserCreated.ToString(CultureInfo.InvariantCulture),
                EventType.UserDeleted.ToString(CultureInfo.InvariantCulture),
                EventType.UserEdited.ToString(CultureInfo.InvariantCulture),
                EventType.ChangeContractDetails.ToString(CultureInfo.InvariantCulture),
                EventType.ChangePrimaryContactDetails.ToString(CultureInfo.InvariantCulture),
                EventType.ChangePublisherContract.ToString(CultureInfo.InvariantCulture),
                EventType.ChangePublicationTitleContract.ToString(CultureInfo.InvariantCulture),
                EventType.ChangeCompanyAccessRights.ToString(CultureInfo.InvariantCulture),
                EventType.ChangeUserAccessRights.ToString(CultureInfo.InvariantCulture),
                EventType.ChangeCompanyOptionsDetails.ToString(CultureInfo.InvariantCulture),
                EventType.CustomerSsoSettingsUpdated.ToString(CultureInfo.InvariantCulture),
                EventType.LibraryCredit.ToString(CultureInfo.InvariantCulture)
            };
            AddSearchTextQuery(request.SearchText);
            _filters.Add(new SolrMultipleValueFieldQuery(AppUsageIndex.EventId, eventIds) { Operator = QueryOperator.Or });
            var convertStartDate = request.StartDate.Date;
            var startDate = convertStartDate.ToString(DateFormat.YearMonthDay, CultureInfo.InvariantCulture);
            var convertEndDate = request.EndDate.HasValue ? request.EndDate.Value.Date : DateTime.Now.Date;
            var endDate = convertEndDate.ToString(DateFormat.YearMonthDay, CultureInfo.InvariantCulture);
            _filters.Add(ReportUtility.GetFilterQueryForDateRange(Convert.ToInt32(startDate, CultureInfo.InvariantCulture), Convert.ToInt32(endDate, CultureInfo.InvariantCulture)));
            return _filters;
        }

        /// <summary>
        /// Adds the search text query.
        /// </summary>
        /// <param name="searchText">The search text.</param>
        private void AddSearchTextQuery(string searchText)
        {
            if (string.IsNullOrWhiteSpace(searchText)) return;
            _searchTextAnalyzer.Execute(searchText);
            var queries = new List<ISolrQuery>();
            if (_searchTextAnalyzer.Words.Count > 0)
            {
                queries.Add(new SolrMultipleValueFieldQuery(AppUsageIndex.ChangesMadeSearch, _searchTextAnalyzer.Words) { Operator = QueryOperator.And });
            }
            if (_searchTextAnalyzer.NegativeWords.Count > 0)
            {
                queries.Add(new SolrMultipleValueFieldQuery(AppUsageIndex.ChangesMadeSearch, _searchTextAnalyzer.NegativeWords) { Operator = QueryOperator.And }.Not());
            }
            if (_searchTextAnalyzer.Phrases.Count > 0)
            {
                queries.Add(new SolrMultipleValueFieldQuery(AppUsageIndex.ChangesMadeSearch, _searchTextAnalyzer.Phrases) { Operator = QueryOperator.And });
            }
            if (_searchTextAnalyzer.NegativePhrases.Count > 0)
            {
                queries.Add(new SolrMultipleValueFieldQuery(AppUsageIndex.ChangesMadeSearch, _searchTextAnalyzer.NegativePhrases) { Operator = QueryOperator.And }.Not());
            }
            if (queries.Count > 0)
            {
                _filters.Add(new SolrMultipleCriteriaQuery(queries, QueryOperator.And));
            }
        }

        #endregion
    }
}
