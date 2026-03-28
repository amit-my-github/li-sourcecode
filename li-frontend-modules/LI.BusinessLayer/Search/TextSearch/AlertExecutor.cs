using LI.BusinessLayer.Awareness;
using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.PersonalHomepage;
using LI.BusinessLayer.Search.CustomFilter;
using LI.BusinessLayer.Search.Data;
using LI.BusinessLayer.Search.Dossier;
using LI.BusinessLayer.Search.Navigation;
using LI.BusinessLayer.Search.Source;
using LI.BusinessLayer.Search.SpecialFeature;
using LI.BusinessLayer.Solr;
using LI.Core.Common.Constants;
using LI.Core.Common.RegularExpressions;
using LI.Core.Extensions;
using LI.Core.Search.Navigation;
using LI.Core.Solr.Field;
using LI.Core.Source;
using LI.Data.Entity;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Awareness;
using LI.Model.BusinessModel.Search;
using LI.Model.BusinessModel.Search.SpecialFeature;
using LI.Model.BusinessModel.SearchV2;
using LI.SolrClient.Core.DataType;
using LI.SolrClient.Query;
using LI.SolrClient.Results;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using Alert = LI.Model.BusinessModel.Awareness.Alert;
using NavigationGroup = LI.Model.BusinessModel.Search.Navigation.NavigationGroup;
using SearchRequest = LI.Model.BusinessModel.SearchV2.SearchRequest;

namespace LI.BusinessLayer.Search.TextSearch
{
    /// <summary>
    /// Alert executor class
    /// </summary>
    /// <seealso cref="BusinessBase" />
    /// <seealso cref="ISearchExecutor" />
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
    public class AlertExecutor : BusinessBase, ISearchExecutor
    {
        #region Member variables

        /// <summary>
        /// The text searcher
        /// </summary>
        private readonly ITextSearcher _textSearcher;

        /// <summary>
        /// The solr document parser
        /// </summary>
        private readonly ISolrDocumentParser _solrDocumentParser;

        /// <summary>
        /// The navigation parser
        /// </summary>
        private readonly INavigationParser _navigationParser;

        /// <summary>
        /// The custom filter request processor
        /// </summary>
        private readonly ICustomFilterRequestProcessor _customFilterRequestProcessor;

        /// <summary>
        /// The alert executor unit of work
        /// </summary>
        private readonly IAlertExecutorUnitOfWork _alertExecutorUnitOfWork;

        /// <summary>
        /// The awareness widget manager
        /// </summary>
        private readonly IAwarenessWidgetManager _awarenessWidgetManager;

        /// <summary>
        /// The awareness sent provider
        /// </summary>
        private readonly IAwarenessSentProvider _awarenessSentProvider;

        /// <summary>
        /// The source information provider
        /// </summary>
        private readonly ISourceInformationProvider _sourceInformationProvider;

        /// <summary>
        /// The dossier alert executor helper
        /// </summary>
        private readonly IAlertExecutorHelper _dossierAlertExecutorHelper;

        /// <summary>
        /// The special feature search helper
        /// </summary>
        private readonly ISpecialFeatureSearchHelper _specialFeatureSearchHelper;

        /// <summary>
        /// Gets or sets the tag navigation group.
        /// </summary>
        /// <value>
        /// The tag navigation group.
        /// </value>
        private NavigationGroup TagNavigationGroup { get; set; }

        /// <summary>
        /// The special feature search data
        /// </summary>
        private SpecialFeatureSearchData _specialFeatureSearchData;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="AlertExecutor" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="textSearcher">The text searcher.</param>
        /// <param name="solrDocumentParser">The solr document parser.</param>
        /// <param name="customFilterRequestProcessor">The custom filter request processor.</param>
        /// <param name="navigationParser">The navigation parser.</param>
        /// <param name="alertExecutorUnitOfWork">The alert executor unit of work.</param>
        /// <param name="awarenessWidgetManager">The awareness widget manager.</param>
        /// <param name="awarenessSentProvider">The awareness sent provider.</param>
        /// <param name="sourceInformationProvider">The source information provider.</param>
        /// <param name="dossierAlertExecutorHelper">The dossier alert executor helper.</param>
        /// <param name="specialFeatureSearchHelper">The special feature search helper.</param>
        public AlertExecutor(string subSiteCode, ITextSearcher textSearcher, ISolrDocumentParser solrDocumentParser, ICustomFilterRequestProcessor customFilterRequestProcessor, INavigationParser navigationParser, IAlertExecutorUnitOfWork alertExecutorUnitOfWork, IAwarenessWidgetManager awarenessWidgetManager, IAwarenessSentProvider awarenessSentProvider, ISourceInformationProvider sourceInformationProvider, IAlertExecutorHelper dossierAlertExecutorHelper, ISpecialFeatureSearchHelper specialFeatureSearchHelper)
        {
            _textSearcher = textSearcher;
            _solrDocumentParser = solrDocumentParser;
            _navigationParser = navigationParser;
            _customFilterRequestProcessor = customFilterRequestProcessor;
            _alertExecutorUnitOfWork = alertExecutorUnitOfWork;
            _awarenessWidgetManager = awarenessWidgetManager;
            _awarenessSentProvider = awarenessSentProvider;
            _sourceInformationProvider = sourceInformationProvider;
            _dossierAlertExecutorHelper = dossierAlertExecutorHelper;
            _specialFeatureSearchHelper = specialFeatureSearchHelper;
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
            _textSearcher.SubSiteCode = subSiteCode;
            _navigationParser.SubSiteCode = subSiteCode;
            _solrDocumentParser.SubSiteCode = subSiteCode;
            _customFilterRequestProcessor.SubSiteCode = subSiteCode;
            _awarenessWidgetManager.SubSiteCode = subSiteCode;
            _awarenessSentProvider.SubSiteCode = subSiteCode;
            _sourceInformationProvider.SubSiteCode = subSiteCode;
            _dossierAlertExecutorHelper.SubSiteCode = subSiteCode;
            _specialFeatureSearchHelper.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _textSearcher.UiCultureCode = uiCultureCode;
            _navigationParser.UiCultureCode = uiCultureCode;
            _solrDocumentParser.UiCultureCode = uiCultureCode;
            _customFilterRequestProcessor.UiCultureCode = uiCultureCode;
            _awarenessWidgetManager.UiCultureCode = uiCultureCode;
            _awarenessSentProvider.UiCultureCode = uiCultureCode;
            _sourceInformationProvider.UiCultureCode = uiCultureCode;
            _dossierAlertExecutorHelper.UiCultureCode = uiCultureCode;
            _specialFeatureSearchHelper.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Executes the specified request.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns result of search
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1062:Validate arguments of public methods", MessageId = "0", Justification = "FxCop is unable to detect c# 6 syntax")]
        public SearchResponse Execute(SearchRequest request)
        {
            var response = new SearchResponse();
            if (request?.AlertSearch != null)
            {
                Reset();
                _alertExecutorUnitOfWork.AlertRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
                var alert = _alertExecutorUnitOfWork.AlertRepository.GetAlertDetailWithAccessData(request.AlertSearch.AlertId, request.UserId);
                if (alert.HasData())
                {
                    _textSearcher.UserId = request.UserId;
                    var userData = _alertExecutorUnitOfWork.AppUserRepository.GetBasicInformation(request.UserId);
                    if (userData != null)
                    {
                        _textSearcher.CompanyId = userData.CompID;
                    }
                    SetSearchOption(request);
                    var alertInfo = AlertDataRowToObjectConvertor.Convert(alert.Tables[0].Rows[0]);
                    if (alertInfo != null)
                    {
                        SetSearchInformation(request, alertInfo, _textSearcher.CompanyId);
                        if (string.Equals(request.SearchType, Core.Common.Constants.SearchType.Dossier, StringComparison.OrdinalIgnoreCase) || (string.Equals(request.SearchType, Core.Common.Constants.SearchType.Collection, StringComparison.OrdinalIgnoreCase) && (request.Sources == null || request.Sources.Count == 0)))
                        {
                            _dossierAlertExecutorHelper.UpdateDossierNoteStatus(alertInfo.SearchInfo.DossierId);
                            SetDossierSearchParameters(request, alertInfo);
                        }
                        else
                        {
                            SetCustomFilter(request);
                            AddDateFilters(alertInfo, request.AlertSearch, request.UserId, request.AlertSearch.IsCallFromPhp);
                        }
                        SetShardParameter(request);
                        var status = true;
                        if (string.Equals(request.SearchType, Core.Common.Constants.SearchType.ParliamentHistory, StringComparison.OrdinalIgnoreCase))
                        {
                            status = SetSpecialFeatureSearchInformation(request);
                        }
                        if (status)
                        {
                            response = Execute(request, response, alertInfo);
                            SetNavigation(alertInfo, request, response);
                        }
                        UpdateLastSearchDate(request, alertInfo);
                        SetAlertDetail(request, alertInfo, response);
                        _dossierAlertExecutorHelper.SetDossierDetail(request, response);
                        AddUnPinnedAwarenessOnHomepage(request);
                        SetSourceInformation(request, response);
                    }
                }
            }
            return response;
        }

        /// <summary>
        /// Executes the specified request.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="response">The response.</param>
        /// <param name="alertInfo">The alert information.</param>
        /// <returns>
        /// Returns result of search
        /// </returns>
        private SearchResponse Execute(SearchRequest request, SearchResponse response, Alert alertInfo)
        {
            _textSearcher.Caller = GetCaller(request);
            var result = _textSearcher.Search(request);
            response.Count = result.NumberFound;
            if (result.NumberFound > 0)
            {
                _solrDocumentParser.SearchType = request.SearchType;
                _solrDocumentParser.ExpandedResults.Clear();
                _solrDocumentParser.TopResults.Clear();
                _solrDocumentParser.CompanyId = _textSearcher.CompanyId;
                _solrDocumentParser.UserId = request.UserId;
                if (request.DossierId.HasValue && request.DossierId.Value > 0)
                {
                    _solrDocumentParser.DossierId = request.DossierId;
                }
                response.Documents.Clear();
                var documents = _solrDocumentParser.Parse(result.Documents);
                if (request.DossierId.HasValue && request.DossierId.Value > 0 && string.Equals(request.SearchType, Core.Common.Constants.SearchType.Dossier, StringComparison.OrdinalIgnoreCase))
                {
                    _dossierAlertExecutorHelper.ParseDossierDocuments(documents, request.DossierId.Value);
                    if (!(request.SearchOption != null && request.SearchOption.PreventNavigation) && request.StartOffset == 0 && !string.Equals(request.AlertSearch.ExecutionMode, AwarenessExecutionMode.Selector, StringComparison.OrdinalIgnoreCase))
                    {
                        var documentsId = documents.Select(x => x.Id).ToList();
                        TagNavigationGroup = _dossierAlertExecutorHelper.GetTagNavigation(request, documentsId, alertInfo);
                    }
                }
                response.Documents.AddRange(documents);
                ParseNavigation(result, request.UserId, response);
            }
            return response;
        }

        /// <summary>
        /// Resets this instance.
        /// </summary>
        private void Reset()
        {
            _textSearcher.Reset();
            _specialFeatureSearchData = null;
        }

        /// <summary>
        /// Parses the navigation.
        /// </summary>
        /// <param name="result">The result.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="response">The response.</param>
        private void ParseNavigation(SolrResult result, int? userId, SearchResponse response)
        {
            if (_navigationParser.GroupSortingPriority.Count == 0)
            {
                _navigationParser.GroupSortingPriority.AddRange(NavigationUtility.GetGroupSortingPriority());
            }
            response.NavigationGroups.Clear();
            var navigationParseResult = _navigationParser.Parse(result, userId);
            if (navigationParseResult != null)
            {
                response.NavigationGroups.AddRange(navigationParseResult.NavigationGroups);
            }
            if (TagNavigationGroup?.NavigationItems != null && TagNavigationGroup.NavigationItems.Any() && !(TagNavigationGroup.NavigationItems.Count == 1 && TagNavigationGroup.NavigationItems.Count == response.Count))
            {
                response.NavigationGroups.Add(TagNavigationGroup);
                var navigationGroups = response.NavigationGroups.OrderBy(x => x.SortingPriority).ToList();
                response.NavigationGroups.Clear();
                response.NavigationGroups.AddRange(navigationGroups);
            }
        }

        /// <summary>
        /// Sets the search option.
        /// </summary>
        /// <param name="request">The request.</param>
        private void SetSearchOption(SearchRequest request)
        {
            if (request.SearchOption == null)
            {
                request.SearchOption = new SearchOption();
            }
            if (string.Equals(request.AlertSearch.ExecutionMode, AwarenessExecutionMode.Selector, StringComparison.OrdinalIgnoreCase))
            {
                request.SearchOption.PreventNavigation = _textSearcher.PreventFaceting = true;
                request.SearchOption.PreventCustomTitle = _solrDocumentParser.PreventCustomTitle = true;
                request.SearchOption.PreventAlternativePublications = _solrDocumentParser.PreventAlternativePublications = true;
                request.SearchOption.PreventDocumentLinks = _solrDocumentParser.PreventDocumentLinks = true;
                request.SearchOption.IncludeSearchTypeInUrl = _solrDocumentParser.IncludeSearchTypeInUrl = true;
                _textSearcher.Fields.AddRange(new List<string> { SearchIndex.Id, SearchIndex.DocumentVisibility, SearchIndex.Source, SearchIndex.Timestamp });
            }
            else
            {
                _textSearcher.PreventFaceting = request.SearchOption.PreventNavigation;
                _solrDocumentParser.PreventCustomTitle = request.SearchOption.PreventCustomTitle;
                _solrDocumentParser.IncludeSearchTypeInUrl = request.SearchOption.IncludeSearchTypeInUrl;
                _solrDocumentParser.PreventDocumentLinks = request.SearchOption.PreventDocumentLinks;
                _solrDocumentParser.PreventAlternativePublications = request.SearchOption.PreventAlternativePublications;
            }
            request.SearchOption.PreventScenarioSearch = true;
            request.SearchOption.PreventGrouping = true;
        }

        /// <summary>
        /// Sets the search information.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="alertInfo">The alert information.</param>
        /// <param name="companyId">The company identifier.</param>
        private void SetSearchInformation(SearchRequest request, Alert alertInfo, int companyId)
        {
            if (alertInfo.SearchInfo != null)
            {
                request.SearchText = alertInfo.SearchInfo.SearchText;
                request.SearchType = alertInfo.SearchType;
                if (string.Equals(request.SearchType, Core.Common.Constants.SearchType.Dossier, StringComparison.OrdinalIgnoreCase))
                {
                    var dossierType = _alertExecutorUnitOfWork.DossierRepository.GetDossierType(alertInfo.SearchInfo.DossierId);
                    if (string.Equals(dossierType, DossierType.Collection, StringComparison.OrdinalIgnoreCase))
                    {
                        if (request.Sources == null || request.Sources.Count == 0)
                        {
                            request.DossierId = alertInfo.SearchInfo.DossierId;
                            request.SubDossierId = alertInfo.SearchInfo.SubDossierId;
                        }
                        request.SearchType = Core.Common.Constants.SearchType.Collection;
                    }
                    else
                    {
                        request.DossierId = alertInfo.SearchInfo.DossierId;
                        request.SubDossierId = alertInfo.SearchInfo.SubDossierId;
                        _textSearcher.DossierType = dossierType;
                    }
                }
                else if (string.Equals(request.SearchType, Core.Common.Constants.SearchType.ParliamentHistory, StringComparison.OrdinalIgnoreCase))
                {
                    SetParliamentHistorySearchInformation(request, alertInfo);
                }
                request.AdvanceSearch = new AdvanceSearch
                {
                    TitleSearchText = alertInfo.SearchInfo.TitleText,
                    NotSearchText = alertInfo.SearchInfo.NotText,
                    AuthorSearchText = alertInfo.SearchInfo.AuthorText,
                    IsBooleanWildcardSearch = string.Equals(alertInfo.SearchInfo.IsBooleanWildcard, true.ToString(CultureInfo.InvariantCulture), StringComparison.OrdinalIgnoreCase),
                    QueryOperator = alertInfo.SearchInfo.IsExtended ? QueryOperator.Or : string.Empty
                };
                if (!string.IsNullOrWhiteSpace(alertInfo.SearchInfo.DateFilterOption))
                {
                    request.AdvanceSearch.DateFilterField = alertInfo.SearchInfo.DateFilterOption;
                    request.AdvanceSearch.DateFilterStartValue = ConvertToDateTime(alertInfo.SearchInfo.FromDate);
                    request.AdvanceSearch.DateFilterEndValue = ConvertToDateTime(alertInfo.SearchInfo.ToDate);
                }
                if (!string.IsNullOrWhiteSpace(alertInfo.SearchInfo.ComprehensiveSearchBreadcrumb))
                {
                    var advanceFilters = JsonConvert.DeserializeObject<ICollection<AdvanceFilter>>(alertInfo.SearchInfo.ComprehensiveSearchBreadcrumb);
                    request.AdvanceSearch.AdvanceFilters.AddRange(advanceFilters);
                }
                if (!string.Equals(request.AlertSearch.ExecutionMode, AwarenessExecutionMode.Selector, StringComparison.OrdinalIgnoreCase) && (string.Equals(alertInfo.SearchType, Core.Common.Constants.SearchType.DocumentBrowserWithBron, StringComparison.OrdinalIgnoreCase) || string.Equals(alertInfo.SearchType, Core.Common.Constants.SearchType.CurrentContent, StringComparison.OrdinalIgnoreCase)))
                {
                    // ReSharper disable once PossibleNullReferenceException
                    request.Sources.Clear();
                    request.Sources.AddRange(GetSources(alertInfo));
                }
                SetSortParameter(request, alertInfo);
            }
            if (alertInfo.FilterQueriesItem != null && alertInfo.FilterQueriesItem.Count > 0)
            {
                request.Filters.AddRange(alertInfo.FilterQueriesItem);
            }
            if (alertInfo.ExcludedFilterQueries != null && alertInfo.ExcludedFilterQueries.Count > 0)
            {
                request.ExcludedFilters.AddRange(alertInfo.ExcludedFilterQueries);
            }
            ProcessPastPreSelectionProfileData(request, alertInfo, companyId);
        }

        /// <summary>
        /// Sets the parliament history search information.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="alertInfo">The alert information.</param>
        private static void SetParliamentHistorySearchInformation(SearchRequest request, Alert alertInfo)
        {
            request.SpecialFeatureSearch = new SpecialFeatureSearch
            {
                DocumentId = alertInfo.SearchInfo.DocumentId,
                SpecialFeatureName = alertInfo.SearchInfo.SpecialFeatureName
            };
        }

        /// <summary>
        /// Sets the shard parameter.
        /// </summary>
        /// <param name="request">The request.</param>
        private void SetShardParameter(SearchRequest request)
        {
            if (!string.Equals(request.AlertSearch.ExecutionMode, AwarenessExecutionMode.Selector, StringComparison.OrdinalIgnoreCase)) return;
            _textSearcher.SetShardParameter();
        }

        /// <summary>
        /// Converts to date time.
        /// </summary>
        /// <param name="date">The date.</param>
        /// <returns>Return converted date</returns>
        private static DateTime? ConvertToDateTime(string date)
        {
            return IsValidDate(date) ? (DateTime?)DateTime.ParseExact(date, DateFormat.InputDateFormat, CultureInfo.InvariantCulture).Date : null;
        }

        /// <summary>
        /// Sets the custom filter.
        /// </summary>
        /// <param name="request">The request.</param>
        private void SetCustomFilter(SearchRequest request)
        {
            if (string.Equals(request.SearchType, Core.Common.Constants.SearchType.Basic, StringComparison.OrdinalIgnoreCase) || string.Equals(request.SearchType, Core.Common.Constants.SearchType.Comprehensive, StringComparison.OrdinalIgnoreCase))
            {
                var customFilters = _alertExecutorUnitOfWork.AlertRepository.GetPreSelectionProfileForAlert(new List<int> { request.AlertSearch.AlertId });
                if (customFilters.HasData())
                {
                    var filter = string.Format(CultureInfo.InvariantCulture, "{0}:{1}", CustomNavigations.CustomFilters, string.Join(NavigationSeparator.MultipleFilterValueSeparator, customFilters.Tables[0].AsEnumerable().Select(dr => Convert.ToInt32(dr["PreSelectionProfileID"], CultureInfo.InvariantCulture)).ToList()));
                    request.Filters.Add(filter);
                }
            }
        }

        /// <summary>
        /// Adds the date filters.
        /// </summary>
        /// <param name="alertInfo">The alert information.</param>
        /// <param name="alertSearch">The alert search.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="isCallFromPhp">The is call from PHP.</param>
        private void AddDateFilters(Alert alertInfo, AlertSearch alertSearch, int userId, bool isCallFromPhp)
        {
            var currentDate = DateTime.Now;
            if (string.Equals(alertSearch.ExecutionMode, AwarenessExecutionMode.Selector, StringComparison.OrdinalIgnoreCase))
            {
                if (alertSearch.LastCheckDate.HasValue)
                {
                    _textSearcher.Filters.Add(new SolrNoCacheQuery(new SolrRangeQuery<SolrDate?>(SearchIndex.Timestamp, new SolrDate(alertSearch.LastCheckDate.Value), null)));
                }
                AddPublicationDateFilter(alertInfo.DateCreated, currentDate);
            }
            else if (string.Equals(alertSearch.ExecutionMode, AwarenessExecutionMode.New, StringComparison.OrdinalIgnoreCase) || string.Equals(alertSearch.ExecutionMode, AwarenessExecutionMode.Days, StringComparison.OrdinalIgnoreCase))
            {
                var dateAdded = DateTime.Now;
                if (string.Equals(alertSearch.ExecutionMode, AwarenessExecutionMode.Days, StringComparison.OrdinalIgnoreCase) && alertSearch.Days.HasValue)
                {
                    dateAdded = DateTime.Now.AddDays(alertSearch.Days.Value * -1);
                }
                else if (string.Equals(alertSearch.ExecutionMode, AwarenessExecutionMode.New, StringComparison.OrdinalIgnoreCase) && alertInfo.LastSearchDate.HasValue && alertInfo.LastSearchDate.Value != DateTime.MinValue)
                {
                    dateAdded = alertInfo.LastSearchDate.Value;
                    if (isCallFromPhp)
                    {
                        if (alertSearch.LastSearchDate.HasValue) dateAdded = alertSearch.LastSearchDate.Value;
                        _textSearcher.Filters.Add(new SolrNoCacheQuery(new SolrRangeQuery<SolrDate?>(SearchIndex.Timestamp, new SolrDate(dateAdded), null)));
                    }
                }
                _textSearcher.Filters.Add(new SolrNoCacheQuery(new SolrRangeQuery<SolrDate?>(SearchIndex.DateAdd, new SolrDate(dateAdded.Date, true), null)));
            }
            else if (string.Equals(alertSearch.ExecutionMode, AwarenessExecutionMode.NewSinceLastAlertSent, StringComparison.OrdinalIgnoreCase))
            {
                AwarenessSentDTO latestAwarenessSent = null;
                if (alertSearch.LastSearchDate.HasValue)
                {
                    _textSearcher.Filters.Add(new SolrNoCacheQuery(new SolrRangeQuery<SolrDate?>(SearchIndex.Timestamp, new SolrDate(alertSearch.LastSearchDate.Value), null)));
                }
                else
                {
                    var dateCreatedOrModified = alertInfo.CriteriaModifiedOn.HasValue && alertInfo.CriteriaModifiedOn.Value > alertInfo.DateCreated ? alertInfo.CriteriaModifiedOn.Value : alertInfo.DateCreated;
                    if (isCallFromPhp)
                    {
                        dateCreatedOrModified = alertInfo.LastSearchDate.HasValue && alertInfo.LastSearchDate.Value > dateCreatedOrModified ? alertInfo.LastSearchDate.Value : dateCreatedOrModified;
                    }
                    latestAwarenessSent = _alertExecutorUnitOfWork.AwarenessSentRepository.GetLatestViewId(userId, alertInfo.AlertId);
                    var response = !string.IsNullOrWhiteSpace(latestAwarenessSent?.ViewId) ? _awarenessSentProvider.GetAwarenessLastTimeChecked(latestAwarenessSent.ViewId) : _awarenessSentProvider.GetOldAwarenessLastTimeChecked(userId, alertInfo.AlertId);
                    var timeChecked = response.HasValue && response.Value > dateCreatedOrModified ? response.Value.AddMilliseconds(1) : dateCreatedOrModified;
                    _textSearcher.Filters.Add(new SolrNoCacheQuery(new SolrRangeQuery<SolrDate?>(SearchIndex.Timestamp, new SolrDate(timeChecked), null)));
                }
                AddPublicationDateFilter(alertInfo.DateCreated, currentDate);
                AddSentDocumentFilter(alertInfo, userId, latestAwarenessSent);
            }
        }

        /// <summary>
        /// Adds the sent document filter.
        /// </summary>
        /// <param name="alertInfo">The alert information.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="latestAwarenessSent">The latest awareness sent.</param>
        private void AddSentDocumentFilter(Alert alertInfo, int userId, AwarenessSentDTO latestAwarenessSent)
        {
            var sentItemQuery = GetSentItemQuery(latestAwarenessSent);
            _textSearcher.Filters.Add(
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

        /// <summary>
        /// Adds the publication date filter.
        /// </summary>
        /// <param name="dateCreatedOrModified">The date created or modified.</param>
        /// <param name="currentDate">The current date.</param>
        private void AddPublicationDateFilter(DateTime dateCreatedOrModified, DateTime currentDate)
        {
            var minimumPublicationDate = GetMinimumDate(currentDate, ConfigurationParameter.PublicationDateLimit);
            var publicationDate = GetLatestDate(dateCreatedOrModified, minimumPublicationDate);
            if (publicationDate.HasValue)
            {
                var minimumDateAdded = GetMinimumDate(currentDate, ConfigurationParameter.DateAddedLimit);
                var dateAdded = GetLatestDate(dateCreatedOrModified, minimumDateAdded);
                if (dateAdded.HasValue)
                {
                    var queries = new List<ISolrQuery>
                    {
                        new SolrMultipleCriteriaQuery(new List<ISolrQuery>
                        {
                            new SolrRangeQuery<SolrDate?>(SearchIndex.DatePublication, new SolrDate(publicationDate.Value.Date, true), null),
                            new SolrRangeQuery<SolrDate?>(SearchIndex.DateAdd, new SolrDate(dateAdded.Value.Date, true), null)
                        }, QueryOperator.And),
                        new SolrMultipleCriteriaQuery(new List<ISolrQuery>
                        {
                            new SolrFieldQuery(SearchIndex.Source, SourceName.RechtspraakSource),
                            new SolrRangeQuery<SolrDate?>(SearchIndex.DatePublication, new SolrDate(publicationDate.Value.Date, true), null),
                            new SolrQuery(string.Format(CultureInfo.InvariantCulture, "_query_:\"{{!frange l=1 u=1}}if (lt({0}, {1}),1,0)\"", SearchIndex.DateAdd, SearchIndex.DatePublication))
                        }, QueryOperator.And)
                    };
                    _textSearcher.Filters.Add(new SolrNoCacheQuery(new SolrMultipleCriteriaQuery(queries, QueryOperator.Or)));
                }
            }
        }

        /// <summary>
        /// Gets the minimum date.
        /// </summary>
        /// <param name="currentDate">The current date.</param>
        /// <param name="dateLimit">The date limit.</param>
        /// <returns>
        /// Returns minimum date
        /// </returns>
        public static DateTime? GetMinimumDate(DateTime currentDate, int dateLimit)
        {
            return dateLimit != 0 && dateLimit < int.MaxValue ? (DateTime?)currentDate.AddDays(Convert.ToDouble(dateLimit * -1)) : null;
        }

        /// <summary>
        /// Gets the latest date.
        /// </summary>
        /// <param name="dateCreatedOrModified">The date created or modified.</param>
        /// <param name="minimumDate">The minimum date.</param>
        /// <returns>
        /// Returns latest date
        /// </returns>
        public static DateTime? GetLatestDate(DateTime dateCreatedOrModified, DateTime? minimumDate)
        {
            return dateCreatedOrModified != DateTime.MinValue && (!minimumDate.HasValue || dateCreatedOrModified > minimumDate.Value) ? dateCreatedOrModified : minimumDate;
        }

        /// <summary>
        /// Determines whether the specified date is valid date.
        /// </summary>
        /// <param name="date">The date.</param>
        /// <returns>
        ///   <c>true</c> if the specified date is valid date; otherwise, <c>false</c>.
        /// </returns>
        private static bool IsValidDate(string date)
        {
            var regexDate = new Regex(DateRegex.Date, RegexOptions.None, TimeSpan.FromSeconds(60));
            return !string.IsNullOrWhiteSpace(date) && regexDate.IsMatch(date);
        }

        /// <summary>
        /// Sets the alert detail.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="alertInfo">The alert information.</param>
        /// <param name="response">The response.</param>
        private static void SetAlertDetail(SearchRequest request, Alert alertInfo, SearchResponse response)
        {
            if (string.Equals(request.AlertSearch.ExecutionMode, AwarenessExecutionMode.Selector, StringComparison.OrdinalIgnoreCase) || request.StartOffset != 0) return;
            response.AlertDetail = new AlertDetail
            {
                Name = alertInfo.Name,
                Note = alertInfo.Remarks,
                SearchType = alertInfo.SearchType
            };
            if (alertInfo.SearchInfo != null)
            {
                response.AlertDetail.SearchText = alertInfo.SearchInfo.SearchText;
                response.AlertDetail.TitleText = alertInfo.SearchInfo.TitleText;
                response.AlertDetail.NotText = alertInfo.SearchInfo.NotText;
                response.AlertDetail.AuthorText = alertInfo.SearchInfo.AuthorText;
            }
        }

        /// <summary>
        /// Sets the source information.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="response">The response.</param>
        private void SetSourceInformation(SearchRequest request, SearchResponse response)
        {
            if (string.Equals(request.AlertSearch.ExecutionMode, AwarenessExecutionMode.Selector, StringComparison.OrdinalIgnoreCase) || request.StartOffset != 0) return;
            if (request.Sources.Count > 0)
            {
                _sourceInformationProvider.UserId = request.UserId;
                _sourceInformationProvider.CompanyId = _textSearcher.CompanyId;
                _sourceInformationProvider.Sources.Clear();
                _sourceInformationProvider.Sources.AddRange(request.Sources);
                var sourceList = _sourceInformationProvider.GetSourceInformation();
                response.AlertDetail.SourceDetail.Clear();
                if (response.AlertDetail != null && sourceList?.Count > 0)
                {
                    response.AlertDetail.SourceDetail.AddRange(sourceList.Select(s => s.Title).ToList());
                }
            }
        }

        /// <summary>
        /// Updates the last search date.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="alertInfo">The alert information.</param>
        private void UpdateLastSearchDate(SearchRequest request, Alert alertInfo)
        {
            if (!request.SearchOption.PreventLastSearchUpdate && (string.Equals(request.AlertSearch.ExecutionMode, AwarenessExecutionMode.New, StringComparison.OrdinalIgnoreCase) || string.Equals(request.AlertSearch.ExecutionMode, AwarenessExecutionMode.NewSinceLastAlertSent, StringComparison.OrdinalIgnoreCase)))
            {
                if (alertInfo.UserId == request.UserId)
                {
                    _alertExecutorUnitOfWork.AlertRepository.UpdateLastSearchDate(request.AlertSearch.AlertId);
                }
                else
                {
                    _alertExecutorUnitOfWork.SharedAlertRepository.UpdateLastSearchDate(request.AlertSearch.AlertId, request.UserId);
                }
            }
        }

        /// <summary>
        /// Adds the un pinned awareness on homepage.
        /// </summary>
        /// <param name="request">The request.</param>
        private void AddUnPinnedAwarenessOnHomepage(SearchRequest request)
        {
            if (string.Equals(request.AlertSearch.ExecutionMode, AwarenessExecutionMode.Selector, StringComparison.OrdinalIgnoreCase) || request.StartOffset != 0) return;
            if (_alertExecutorUnitOfWork.UserPreferencesRepository.GetShowSuggestionPreference(request.UserId))
            {
                var homepageAwareness = new HomepageAwareness
                {
                    UserId = request.UserId,
                    AwarenessId = request.AlertSearch.AlertId,
                    AwarenessType = AwarenessFixFilterType.Alert,
                    ModifiedDate = DateTime.Now
                };
                _awarenessWidgetManager.AddUnpinnedAwareness(homepageAwareness, false);
            }
        }

        /// <summary>
        /// Sets the sort parameter.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="alertInfo">The alert information.</param>
        private static void SetSortParameter(SearchRequest request, Alert alertInfo)
        {
            if (string.IsNullOrWhiteSpace(request.Sort) || string.Equals(request.AlertSearch.ExecutionMode, AwarenessExecutionMode.Selector, StringComparison.OrdinalIgnoreCase))
            {
                request.Sort = alertInfo.SearchInfo.SortBy;
                if (string.Equals(alertInfo.SearchType, Core.Common.Constants.SearchType.DocumentBrowserWithBron, StringComparison.OrdinalIgnoreCase) || string.Equals(alertInfo.SearchType, Core.Common.Constants.SearchType.CurrentContent, StringComparison.OrdinalIgnoreCase))
                {
                    request.Sort = SourceSearchSortOrder.PublicationDateDesc;
                }
                else if (string.Equals(alertInfo.SearchType, Core.Common.Constants.SearchType.ParliamentHistory, StringComparison.OrdinalIgnoreCase))
                {
                    request.Sort = !string.IsNullOrWhiteSpace(request.SearchText) ? SpecialFeatureSearchSortOrder.DefaultWithScore : SpecialFeatureSearchSortOrder.Default;
                }
            }
        }

        /// <summary>
        /// Processes the past pre selection profile data.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="alertInfo">The alert information.</param>
        /// <param name="companyId">The company identifier.</param>
        private void ProcessPastPreSelectionProfileData(SearchRequest request, Alert alertInfo, int companyId)
        {
            if (!string.IsNullOrWhiteSpace(alertInfo.PastPreSelectionProfileData))
            {
                _customFilterRequestProcessor.UserId = request.UserId;
                _customFilterRequestProcessor.CompanyId = companyId;
                _customFilterRequestProcessor.KeyPrefix = "ALERT";
                _customFilterRequestProcessor.Process(alertInfo.PastPreSelectionProfileData, alertInfo.IsExternalPreSelectionProfileUsed);
                if (_customFilterRequestProcessor.FilterQuery != null)
                {
                    _textSearcher.Filters.Add(_customFilterRequestProcessor.FilterQuery);
                    _textSearcher.ExtraParams.AddRange(_customFilterRequestProcessor.QueryParameters);
                    _textSearcher.UseSearchConfiguration = true;
                }
            }
        }

        /// <summary>
        /// Gets the sources.
        /// </summary>
        /// <param name="alertInformation">The alert information.</param>
        /// <returns>Returns sources based on publication title ids</returns>
        private ICollection<string> GetSources(Alert alertInformation)
        {
            var sources = new List<string>();
            _alertExecutorUnitOfWork.PublicationTitlesRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            if (string.Equals(alertInformation.SearchType, Core.Common.Constants.SearchType.DocumentBrowserWithBron, StringComparison.OrdinalIgnoreCase) && !string.IsNullOrWhiteSpace(alertInformation.SearchInfo.SourceSelectedNodes))
            {
                var publicationTitleIds = AlertSourceSelectionParser.GetPublicationTitleIds(alertInformation.SearchInfo.SourceSelectedNodes);
                if (publicationTitleIds.Count > 0)
                {
                    var publicationSources = _alertExecutorUnitOfWork.PublicationTitlesRepository.GetPublicationDisplayCodes(publicationTitleIds);
                    if (publicationSources != null && publicationSources.Count > 0)
                    {
                        sources.AddRange(publicationSources);
                    }
                }
            }
            if (string.Equals(alertInformation.SearchType, Core.Common.Constants.SearchType.CurrentContent, StringComparison.OrdinalIgnoreCase) && !string.IsNullOrWhiteSpace(alertInformation.SearchInfo.PublicationId))
            {
                var publicationTitleIds = AlertSourceSelectionParser.GetValidPublicationTitleIds(alertInformation.SearchInfo.PublicationId.ToUniqueList(","));
                if (publicationTitleIds.Count > 0)
                {
                    sources.AddRange(_alertExecutorUnitOfWork.PublicationTitlesRepository.GetPublicationTitlesForCurrentContent(publicationTitleIds));
                }
            }
            return sources;
        }

        /// <summary>
        /// Gets the dossier search parameters.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="alertInfo">The alert information.</param>
        private void SetDossierSearchParameters(SearchRequest request, Alert alertInfo)
        {
            var dossierInformation = _dossierAlertExecutorHelper.GetDossierInformation(request, alertInfo);
            if (dossierInformation.Documents.HasItem())
            {
                _textSearcher.DossierDocuments.Clear();
                _textSearcher.DossierDocuments.AddRange(dossierInformation.Documents);
            }
            if (dossierInformation.DocumentHavingAttachedNotes.HasItem())
            {
                _textSearcher.DocumentHavingAttachedNotes.Clear();
                _textSearcher.DocumentHavingAttachedNotes.AddRange(dossierInformation.DocumentHavingAttachedNotes);
            }
        }

        /// <summary>
        /// Sets the special feature search information.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>Returns status of special feature information setup.</returns>
        private bool SetSpecialFeatureSearchInformation(SearchRequest request)
        {
            var status = false;
            _specialFeatureSearchData = _specialFeatureSearchHelper.GetSpecialFeatureSearchData(request, _textSearcher.CompanyId, true);
            if (_specialFeatureSearchData?.Query != null)
            {
                _textSearcher.SpecialFeatureQuery = _specialFeatureSearchData.Query;
                _textSearcher.ShowParliamentDossierFacet = _specialFeatureSearchData.ShowParliamentDossierNumberNavigation;
                status = true;
            }
            return status;
        }

        /// <summary>
        /// Sets the navigation.
        /// </summary>
        /// <param name="alertInfo">The alert information.</param>
        /// <param name="request">The request.</param>
        /// <param name="response">The response.</param>
        private void SetNavigation(Alert alertInfo, SearchRequest request, SearchResponse response)
        {
            if (request.SearchOption.PreventNavigation) return;
            if (string.Equals(alertInfo.SearchType, Core.Common.Constants.SearchType.ParliamentHistory, StringComparison.OrdinalIgnoreCase) && response.Count > 0 && _specialFeatureSearchData != null)
            {
                var navigationGroups = _specialFeatureSearchHelper.GetNavigation(_specialFeatureSearchData, response.NavigationGroups);
                response.NavigationGroups.Clear();
                response.NavigationGroups.AddRange(navigationGroups);
            }
        }

        /// <summary>
        /// Gets the caller.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns caller
        /// </returns>
        private static string GetCaller(SearchRequest request)
        {
            var caller = string.Empty;
            if (!string.IsNullOrWhiteSpace(request.SearchType))
            {
                if (string.Equals(request.SearchType, Core.Common.Constants.SearchType.Basic, StringComparison.OrdinalIgnoreCase))
                {
                    caller = SolrQueryCaller.BasicSearch;
                }
                else if (string.Equals(request.SearchType, Core.Common.Constants.SearchType.Comprehensive, StringComparison.OrdinalIgnoreCase))
                {
                    caller = SolrQueryCaller.ComprehensiveSearch;
                }
                else if (string.Equals(request.SearchType, Core.Common.Constants.SearchType.DocumentBrowserWithBron, StringComparison.OrdinalIgnoreCase) || string.Equals(request.SearchType, Core.Common.Constants.SearchType.CurrentContent, StringComparison.OrdinalIgnoreCase))
                {
                    caller = SolrQueryCaller.SourceSearch;
                }
                else if (string.Equals(request.SearchType, Core.Common.Constants.SearchType.Dossier, StringComparison.OrdinalIgnoreCase) || string.Equals(request.SearchType, Core.Common.Constants.SearchType.Collection, StringComparison.OrdinalIgnoreCase))
                {
                    caller = SolrQueryCaller.DossierSearch;
                }
                else if (string.Equals(request.SearchType, Core.Common.Constants.SearchType.ParliamentHistory, StringComparison.OrdinalIgnoreCase))
                {
                    caller = SolrQueryCaller.ParliamentHistorySearch;
                }
            }
            return caller;
        }

        #endregion
    }
}
