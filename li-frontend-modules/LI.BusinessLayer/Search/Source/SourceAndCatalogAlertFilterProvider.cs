using LI.BusinessLayer.AccessCode;
using LI.BusinessLayer.Awareness;
using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Search.TextSearch;
using LI.BusinessLayer.Solr;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Core.Solr.Data;
using LI.Core.Solr.Field;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Awareness;
using LI.Model.BusinessModel.Awareness;
using LI.Model.BusinessModel.Search;
using LI.Model.BusinessModel.Search.SourceSearch;
using LI.SolrClient.Core.DataType;
using LI.SolrClient.Query;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace LI.BusinessLayer.Search.Source
{

    /// <summary>
    /// Source And Catalog Alert Executor Class
    /// </summary>
    public class SourceAndCatalogAlertFilterProvider : BusinessBase, ISourceAndCatalogAlertFilterProvider
    {
        #region Member variables


        /// <summary>
        /// The alert executor unit of work
        /// </summary>
        private readonly IAlertExecutorUnitOfWork _alertExecutorUnitOfWork;

        /// <summary>
        /// The awareness sent provider
        /// </summary>
        private readonly IAwarenessSentProvider _awarenessSentProvider;

        /// <summary>
        /// The access code filter provider
        /// </summary>
        private readonly IAccessCodeFilterProvider _accessCodeFilterProvider;

        /// <summary>
        /// The source list filter generator
        /// </summary>
        private readonly ISourceListFilterGenerator _sourceFilterGenerator;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="SourceAndCatalogAlertFilterProvider" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="alertExecutorUnitOfWork">The alert executor unit of work.</param>
        /// <param name="awarenessSentProvider">The awareness sent provider.</param>
        /// <param name="accessCodeFilterProvider">The access code filter provider.</param>
        /// <param name="sourceFilterGenerator">The source filter generator.</param>
        public SourceAndCatalogAlertFilterProvider(string subSiteCode, IAlertExecutorUnitOfWork alertExecutorUnitOfWork, IAwarenessSentProvider awarenessSentProvider, IAccessCodeFilterProvider accessCodeFilterProvider, ISourceListFilterGenerator sourceFilterGenerator)
        {
            _alertExecutorUnitOfWork = alertExecutorUnitOfWork;
            _awarenessSentProvider = awarenessSentProvider;
            _accessCodeFilterProvider = accessCodeFilterProvider;
            _sourceFilterGenerator = sourceFilterGenerator;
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
            _awarenessSentProvider.SubSiteCode = subSiteCode;
            _accessCodeFilterProvider.SubSiteCode = subSiteCode;
            _sourceFilterGenerator.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _awarenessSentProvider.UiCultureCode = uiCultureCode;
            _accessCodeFilterProvider.UiCultureCode = uiCultureCode;
            _sourceFilterGenerator.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Gets the filters.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="alertInfo">The alert information.</param>
        /// <param name="alertSearch">The alert search.</param>
        /// <returns>
        /// Returns solr filters queries
        /// </returns>
        public ICollection<ISolrQuery> GetFilters(int userId, int companyId, Alert alertInfo, AlertSearch alertSearch)
        {
            ICollection<ISolrQuery> filters = new List<ISolrQuery>();
            InitializesDbConnectionString(ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode));
            GetNavigationFilters(alertInfo, userId, filters);
            GetAccessCodeFilter(userId, companyId, filters);
            GetOtherFilters(userId, companyId, alertInfo, alertSearch, filters);
            return filters;
        }

        /// <summary>
        /// Adds the date filters.
        /// </summary>
        /// <param name="alertInfo">The alert information.</param>
        /// <param name="alertSearch">The alert search.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns Filters for source and catalog alert
        /// </returns>
        public ICollection<ISolrQuery> GetFilters(Alert alertInfo, AlertSearch alertSearch, int userId)
        {
            var filters = new List<ISolrQuery>
            {
                new SolrMultipleCriteriaQuery(new ISolrQuery[] { new SolrFieldQuery(SearchIndex.DocumentVisibility, DocumentVisibility.Source), new SolrFieldQuery(SearchIndex.DocumentVisibility, DocumentVisibility.Catalog) }, QueryOperator.Or)
            };
            if (alertSearch != null)
            {
                if (string.Equals(alertSearch.ExecutionMode, AwarenessExecutionMode.New, StringComparison.OrdinalIgnoreCase) || string.Equals(alertSearch.ExecutionMode, AwarenessExecutionMode.Days, StringComparison.OrdinalIgnoreCase))
                {
                    AddFiltersForExecutionModeNew(alertInfo, alertSearch, filters);
                }
                else if (string.Equals(alertSearch.ExecutionMode, AwarenessExecutionMode.NewSinceLastAlertSent, StringComparison.OrdinalIgnoreCase))
                {
                    AddFiltersForExecutionModeNewSinceLastAlertSent(alertInfo, alertSearch, userId, filters);
                }
            }
            return filters;
        }

        /// <summary>
        /// Gets the access code.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="filters">The filters.</param>
        private void GetAccessCodeFilter(int userId, int companyId, ICollection<ISolrQuery> filters)
        {
            var accessCodes = _accessCodeFilterProvider.GetFilterByUser(userId, companyId);
            if (!string.IsNullOrWhiteSpace(accessCodes))
            {
                filters.Add(new SolrQuery(accessCodes));
            }
        }

        /// <summary>
        /// Gets the navigation filters.
        /// </summary>
        /// <param name="alertInfo">The alert information.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="filters">The filters.</param>
        private void GetNavigationFilters(Alert alertInfo, int userId, ICollection<ISolrQuery> filters)
        {
            var sourceListRequest = new SourceListRequest
            {
                UserId = userId,
                StartOffset = 1
            };
            sourceListRequest.NavigationFilters.AddRange(alertInfo.FilterQueriesItem);
            var navFilters = _sourceFilterGenerator.Generate(sourceListRequest);
            if (navFilters != null && navFilters.Count > 0)
            {
                filters.AddRange(navFilters);
            }
        }

        /// <summary>
        /// Gets the other filters.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="alertInfo">The alert information.</param>
        /// <param name="alertSearch">The alert search.</param>
        /// <param name="filters">The filters.</param>
        private void GetOtherFilters(int userId, int companyId, Alert alertInfo, AlertSearch alertSearch, ICollection<ISolrQuery> filters)
        {
            ICollection<ISolrQuery> solrQuery = new List<ISolrQuery>();
            ICollection<ISolrQuery> dateFilters = new List<ISolrQuery>();
            if (string.Equals(alertSearch.ExecutionMode, AwarenessExecutionMode.Selector, StringComparison.OrdinalIgnoreCase))
            {
                var currentDate = DateTime.Now;
                var lastDocumentAddedDate = _awarenessSentProvider.GetLastDocumentAddedDate(alertInfo.AlertId);
                var searchDate = lastDocumentAddedDate ?? alertSearch.LastCheckDate;
                if (searchDate.HasValue)
                {
                    dateFilters.Add(new SolrRangeQuery<SolrDate?>(SearchIndex.Timestamp, new SolrDate(searchDate.Value), null));
                }
                var minimumDateAdded = AlertExecutor.GetMinimumDate(currentDate, ConfigurationParameter.DateAddedLimit);
                var dateAdded = AlertExecutor.GetLatestDate(alertInfo.DateCreated, minimumDateAdded);
                if (dateAdded.HasValue)
                {
                    dateFilters.Add(new SolrRangeQuery<SolrDate?>(SearchIndex.DateAdd, new SolrDate(dateAdded.Value.Date, true), null));
                }
                if (dateFilters.Count > 0)
                {
                    solrQuery.Add(new SolrMultipleCriteriaQuery(dateFilters, QueryOperator.And));
                }

                var recentlyAddedAccessCodes = GetRecentlyAddedAccessCodes(userId, companyId, alertInfo.SiteId, searchDate);
                if (recentlyAddedAccessCodes != null && recentlyAddedAccessCodes.Count > 0)
                {
                    solrQuery.Add(new SolrMultipleValueFieldQuery(SearchIndex.AccessCode, recentlyAddedAccessCodes));
                }

                if (solrQuery.Count > 0)
                {
                    filters.Add(new SolrNoCacheQuery(new SolrMultipleCriteriaQuery(solrQuery, QueryOperator.Or)));
                }
            }
        }

        /// <summary>
        /// Gets the recently added access codes.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="siteId">The site identifier.</param>
        /// <param name="searchDate">The search date.</param>
        /// <returns>Return recently added access codes</returns>
        private ICollection<string> GetRecentlyAddedAccessCodes(int userId, int companyId, int siteId, DateTime? searchDate)
        {
            var recentlyAddedAccessCodes = new List<string>();
            if (searchDate.HasValue && searchDate.Value != DateTime.MinValue)
            {
                var recentlyAddedAccessCodesInCompany = _alertExecutorUnitOfWork.CompanyAccessRepository.GetRecentlyAddedAccessCodesByCompany(companyId, siteId, searchDate.Value);
                if (recentlyAddedAccessCodesInCompany != null && recentlyAddedAccessCodesInCompany.Count > 0)
                {
                    recentlyAddedAccessCodes.AddRange(recentlyAddedAccessCodesInCompany);
                }

                var recentlyAddedAccessCodesAtUserLevel = _alertExecutorUnitOfWork.UserLevelAccessRepository.GetRecentlyAddedAccessCodes(userId, siteId, searchDate.Value);
                if (recentlyAddedAccessCodesAtUserLevel != null && recentlyAddedAccessCodesAtUserLevel.Count > 0)
                {
                    recentlyAddedAccessCodes.AddRange(recentlyAddedAccessCodesAtUserLevel);
                }
            }
            return recentlyAddedAccessCodes.Distinct().ToList();
        }


        /// <summary>
        /// Initializes the database connection string.
        /// </summary>
        /// <param name="connectionString">The connection string.</param>
        private void InitializesDbConnectionString(string connectionString)
        {
           _alertExecutorUnitOfWork.CompanyAccessRepository.ConnectionString = connectionString;
        }
        
        /// <summary>
        /// Adds the filters for execution mode new.
        /// </summary>
        /// <param name="alertInfo">The alert information.</param>
        /// <param name="alertSearch">The alert search.</param>
        /// <param name="filters">The filters.</param>
        private static void AddFiltersForExecutionModeNew(Alert alertInfo, AlertSearch alertSearch, ICollection<ISolrQuery> filters)
        {
            var dateAdded = DateTime.Now;
            if (string.Equals(alertSearch.ExecutionMode, AwarenessExecutionMode.Days, StringComparison.OrdinalIgnoreCase) && alertSearch.Days.HasValue)
            {
                dateAdded = DateTime.Now.AddDays(alertSearch.Days.Value * -1);
            }
            else if (string.Equals(alertSearch.ExecutionMode, AwarenessExecutionMode.New, StringComparison.OrdinalIgnoreCase) && alertInfo.LastSearchDate.HasValue && alertInfo.LastSearchDate.Value != DateTime.MinValue)
            {
                dateAdded = alertInfo.LastSearchDate.Value;
                if (alertSearch.IsCallFromPhp)
                {
                    if (alertSearch.LastSearchDate.HasValue) dateAdded = alertSearch.LastSearchDate.Value;
                    filters.Add(new SolrNoCacheQuery(new SolrRangeQuery<SolrDate?>(SearchIndex.Timestamp, new SolrDate(dateAdded), null)));
                }
            }
            filters.Add(new SolrNoCacheQuery(new SolrRangeQuery<SolrDate?>(SearchIndex.DateAdd, new SolrDate(dateAdded.Date, true), null)));
        }

        /// <summary>
        /// Adds the filters for execution mode new since last alert sent.
        /// </summary>
        /// <param name="alertInfo">The alert information.</param>
        /// <param name="alertSearch">The alert search.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="filters">The filters.</param>
        private void AddFiltersForExecutionModeNewSinceLastAlertSent(Alert alertInfo, AlertSearch alertSearch, int userId, ICollection<ISolrQuery> filters)
        {
            var currentDate = DateTime.Now;
            AwarenessSentDTO latestAwarenessSent = null;
            if (alertSearch.LastSearchDate.HasValue)
            {
                filters.Add(new SolrNoCacheQuery(new SolrRangeQuery<SolrDate?>(SearchIndex.Timestamp, new SolrDate(alertSearch.LastSearchDate.Value), null)));
            }
            else
            {
                var dateCreatedOrModified = alertInfo.CriteriaModifiedOn.HasValue && alertInfo.CriteriaModifiedOn.Value > alertInfo.DateCreated ? alertInfo.CriteriaModifiedOn.Value : alertInfo.DateCreated;
                if (alertSearch.IsCallFromPhp)
                {
                    dateCreatedOrModified = alertInfo.LastSearchDate.HasValue && alertInfo.LastSearchDate.Value > dateCreatedOrModified ? alertInfo.LastSearchDate.Value : dateCreatedOrModified;
                }
                latestAwarenessSent = _awarenessSentProvider.GetLatestViewId(userId, alertInfo.AlertId);
                var response = !string.IsNullOrWhiteSpace(latestAwarenessSent?.ViewId) ? _awarenessSentProvider.GetAwarenessLastTimeChecked(latestAwarenessSent.ViewId) : _awarenessSentProvider.GetOldAwarenessLastTimeChecked(userId, alertInfo.AlertId);
                var timeChecked = response.HasValue && response.Value > dateCreatedOrModified ? response.Value.AddMilliseconds(1) : dateCreatedOrModified;
                filters.Add(new SolrNoCacheQuery(new SolrRangeQuery<SolrDate?>(SearchIndex.Timestamp, new SolrDate(timeChecked), null)));
            }
            AddDateAddFilter(alertInfo.DateCreated, currentDate, filters);
            AddSentDocumentFilter(alertInfo, userId, filters, latestAwarenessSent);
        }

        /// <summary>
        /// Adds the DateAdd date filter.
        /// </summary>
        /// <param name="dateCreatedOrModified">The date created or modified.</param>
        /// <param name="currentDate">The current date.</param>
        /// <param name="filters"></param>
        private static void AddDateAddFilter(DateTime dateCreatedOrModified, DateTime currentDate, ICollection<ISolrQuery> filters)
        {
            var minimumDateAdded = AlertExecutor.GetMinimumDate(currentDate, ConfigurationParameter.DateAddedLimit);
            var dateAdded = AlertExecutor.GetLatestDate(dateCreatedOrModified, minimumDateAdded);
            if (dateAdded.HasValue)
            {
                var queries = new List<ISolrQuery>
                {
                    new SolrRangeQuery<SolrDate?>(SearchIndex.DateAdd, new SolrDate(dateAdded.Value.Date, true), null)
                };
                filters.Add(new SolrNoCacheQuery(new SolrMultipleCriteriaQuery(queries, QueryOperator.And)));
            }
        }

        /// <summary>
        /// Adds the sent document filter.
        /// </summary>
        /// <param name="alertInfo">The alert information.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="filters">The filters.</param>
        /// <param name="latestAwarenessSent">The latest awareness sent.</param>
        private void AddSentDocumentFilter(Alert alertInfo, int userId, ICollection<ISolrQuery> filters, AwarenessSentDTO latestAwarenessSent)
        {
            var sentItemQuery = GetSentItemQuery(latestAwarenessSent);
            filters.Add(
                new SolrJoinQuery(
                    new SolrMultipleCriteriaQuery(
                        new List<ISolrQuery>
                        {
                            new SolrFieldQuery(AwarenessBoxIndex.UserId, userId.ToString(CultureInfo.InvariantCulture)),
                            new SolrFieldQuery(AwarenessBoxIndex.AwarenessId, alertInfo.AlertId.ToString(CultureInfo.InvariantCulture)),
                            sentItemQuery
                        }, QueryOperator.And
                    ),
                    AwarenessBoxIndex.DocumentId,
                    SearchIndex.Id,
                    SolrUrlProvider.GetAwarenessBoxCollectionName(SubSiteCode)
                )
                {
                    Negation = true,
                    Score = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.SolrJoinScoreLocalParameter, SubSiteCode)
                }
            );
        }

        /// <summary>
        /// Gets the sent item query.
        /// </summary>
        /// <param name="latestAwarenessSent">The latest awareness sent.</param>
        /// <returns>
        /// Returns sent item query
        /// </returns>
        private static SolrMultipleCriteriaQuery GetSentItemQuery(AwarenessSentDTO latestAwarenessSent)
        {
            var multipleCriteriaQueries = new List<ISolrQuery>
            {
                new SolrMultipleCriteriaQuery(
                    new List<ISolrQuery>
                    {
                        new SolrFieldQuery(AwarenessBoxIndex.AwarenessType, AwarenessType.Alert),
                        new SolrHasValueQuery(AwarenessBoxIndex.ViewId),
                        new SolrHasValueQuery(AwarenessBoxIndex.TimeSent)
                    }, QueryOperator.And)
            };
            if (latestAwarenessSent?.TimeSent != null && latestAwarenessSent.TimeSent.Value != DateTime.MinValue)
            {
                multipleCriteriaQueries.Add(new SolrMultipleCriteriaQuery(
                    new List<ISolrQuery>
                    {
                        new SolrFieldQuery(AwarenessBoxIndex.AwarenessType, AwarenessType.Alert),
                        new SolrRangeQuery<SolrDate?>(AwarenessBoxIndex.TimeCreated, null, new SolrDate(latestAwarenessSent.TimeSent.Value, true))
                    }, QueryOperator.And));
            }
            return new SolrMultipleCriteriaQuery(multipleCriteriaQueries);
        }

        #endregion

    }
}