using LI.BusinessLayer.Awareness;
using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Dossier;
using LI.BusinessLayer.Logging.Data;
using LI.BusinessLayer.PersonalHomepage;
using LI.BusinessLayer.Search.Data;
using LI.BusinessLayer.Search.Dossier;
using LI.BusinessLayer.Search.Navigation;
using LI.BusinessLayer.Search.Source;
using LI.BusinessLayer.Search.TextSearch;
using LI.BusinessLayer.Solr;
using LI.BusinessLayer.SubSite;
using LI.Core.Common.Constants;
using LI.Core.Common.Enums;
using LI.Core.Extensions;
using LI.Core.Globalization;
using LI.Core.Solr.Field;
using LI.Data.Entity;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Awareness;
using LI.Model.BusinessModel.Search;
using LI.Model.BusinessModel.SearchV2;
using LI.SolrClient.Query;
using LI.SolrClient.Results;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Alert = LI.Model.BusinessModel.Awareness.Alert;
using NavigationGroup = LI.Model.BusinessModel.Search.Navigation.NavigationGroup;
using SearchRequest = LI.Model.BusinessModel.SearchV2.SearchRequest;

namespace LI.BusinessLayer.Search.Awareness
{
    /// <summary>
    /// Replay executor class
    /// </summary>
    /// <seealso cref="BusinessBase" />
    /// <seealso cref="ISearchExecutor" />
    public class ReplayExecutor : BusinessBase, ISearchExecutor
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
        /// The alert replay
        /// </summary>
        private readonly IAlertReplay _alertReplay;

        /// <summary>
        /// The alert executor unit of work
        /// </summary>
        private readonly IAlertExecutorUnitOfWork _alertExecutorUnitOfWork;

        /// <summary>
        /// The awareness widget manager
        /// </summary>
        private readonly IAwarenessWidgetManager _awarenessWidgetManager;

        /// <summary>
        /// The alert authorization
        /// </summary>
        private readonly IAlertAuthorization _alertAuthorization;

        /// <summary>
        /// The source information provider
        /// </summary>
        private readonly ISourceInformationProvider _sourceInformationProvider;

        /// <summary>
        /// The dossier authorization
        /// </summary>
        private readonly IDossierAuthorization _dossierAuthorization;

        /// <summary>
        /// The document searcher
        /// </summary>
        private readonly IDocumentSearcher _documentSearcher;

        /// <summary>
        /// The dossier information provider
        /// </summary>
        private readonly IDossierInformationProvider _dossierInformationProvider;

        /// <summary>
        /// The dossier document parser
        /// </summary>
        private readonly IDossierDocumentParser _dossierDocumentParser;

        /// <summary>
        /// The dossier tag navigation provider
        /// </summary>
        private readonly IDossierTagNavigationProvider _dossierTagNavigationProvider;

        /// <summary>
        /// The application usage logger
        /// </summary>
        private readonly Logging.ILogger _applicationUsageLogger;

        /// <summary>
        /// The sub site information
        /// </summary>
        private readonly ISubSiteInformation _subSiteInformation;

        /// <summary>
        /// Gets or sets the tag navigation group.
        /// </summary>
        /// <value>
        /// The tag navigation group.
        /// </value>
        private NavigationGroup TagNavigationGroup { get; set; }

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="ReplayExecutor" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="textSearcher">The text searcher.</param>
        /// <param name="solrDocumentParser">The solr document parser.</param>
        /// <param name="navigationParser">The navigation parser.</param>
        /// <param name="alertReplay">The alert replay.</param>
        /// <param name="awarenessWidgetManager">The awareness widget manager.</param>
        /// <param name="alertAuthorization">The alert authorization.</param>
        /// <param name="alertExecutorUnitOfWork">The alert executor unit of work.</param>
        /// <param name="sourceInformationProvider">The source information provider.</param>
        /// <param name="dossierAuthorization">The dossier authorization.</param>
        /// <param name="documentSearcher">The document searcher.</param>
        /// <param name="dossierInformationProvider">The dossier information provider.</param>
        /// <param name="dossierDocumentParser">The dossier document parser.</param>
        /// <param name="dossierTagNavigationProvider">The dossier tag navigation provider.</param>
        /// <param name="applicationLogger">The application logger.</param>
        /// <param name="subSiteInformation">The sub site information.</param>
        public ReplayExecutor(string subSiteCode, ITextSearcher textSearcher, ISolrDocumentParser solrDocumentParser, INavigationParser navigationParser, IAlertReplay alertReplay, IAwarenessWidgetManager awarenessWidgetManager, IAlertAuthorization alertAuthorization, IAlertExecutorUnitOfWork alertExecutorUnitOfWork, ISourceInformationProvider sourceInformationProvider, IDossierAuthorization dossierAuthorization, IDocumentSearcher documentSearcher, IDossierInformationProvider dossierInformationProvider, IDossierDocumentParser dossierDocumentParser, IDossierTagNavigationProvider dossierTagNavigationProvider, Logging.ILogger applicationLogger, ISubSiteInformation subSiteInformation)
        {
            _textSearcher = textSearcher;
            _solrDocumentParser = solrDocumentParser;
            _navigationParser = navigationParser;
            _alertReplay = alertReplay;
            _awarenessWidgetManager = awarenessWidgetManager;
            _alertExecutorUnitOfWork = alertExecutorUnitOfWork;
            _alertAuthorization = alertAuthorization;
            _sourceInformationProvider = sourceInformationProvider;
            _dossierAuthorization = dossierAuthorization;
            _documentSearcher = documentSearcher;
            _dossierInformationProvider = dossierInformationProvider;
            _dossierDocumentParser = dossierDocumentParser;
            _dossierTagNavigationProvider = dossierTagNavigationProvider;
            _applicationUsageLogger = applicationLogger;
            _subSiteInformation = subSiteInformation;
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
            _alertReplay.SubSiteCode = subSiteCode;
            _awarenessWidgetManager.SubSiteCode = subSiteCode;
            _alertAuthorization.SubSiteCode = subSiteCode;
            _sourceInformationProvider.SubSiteCode = subSiteCode;
            _dossierAuthorization.SubSiteCode = subSiteCode;
            _documentSearcher.SubSiteCode = subSiteCode;
            _dossierInformationProvider.SubSiteCode = subSiteCode;
            _dossierDocumentParser.SubSiteCode = subSiteCode;
            _dossierTagNavigationProvider.SubSiteCode = subSiteCode;
            _applicationUsageLogger.SubSiteCode = subSiteCode;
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
            _alertReplay.UiCultureCode = uiCultureCode;
            _awarenessWidgetManager.UiCultureCode = uiCultureCode;
            _alertAuthorization.UiCultureCode = uiCultureCode;
            _sourceInformationProvider.UiCultureCode = uiCultureCode;
            _dossierAuthorization.UiCultureCode = uiCultureCode;
            _documentSearcher.UiCultureCode = uiCultureCode;
            _dossierInformationProvider.UiCultureCode = uiCultureCode;
            _dossierDocumentParser.UiCultureCode = uiCultureCode;
            _dossierTagNavigationProvider.UiCultureCode = uiCultureCode;
            _applicationUsageLogger.UiCultureCode = uiCultureCode;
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
            if (!string.IsNullOrWhiteSpace(request?.AlertSearch?.ViewId))
            {
                _textSearcher.Reset();
                var alertDetail = GetAlertDetailByViewId(request.AlertSearch.ViewId);
                if (alertDetail != null)
                {
                    var userData = _alertExecutorUnitOfWork.AppUserRepository.GetBasicInformation(request.UserId);
                    if (userData != null && HasAccess(request.UserId, userData.CompID, alertDetail))
                    {
                        _textSearcher.UserId = request.UserId;
                        _textSearcher.CompanyId = userData.CompID;
                        SetSearchOption(request);
                        SetSearchInformation(request, alertDetail);
                        response = Execute(request, response, alertDetail);
                        SetAlertDetail(request, alertDetail, response);
                        SetDossierDetail(request, response);
                        AddUnPinnedAwarenessOnHomepage(request, alertDetail);
                        if (!(request.SearchOption != null && request.SearchOption.PreventLogging))
                        {
                            userData.UserID = request.UserId;
                            LogReplayAlertSearchAction(userData, alertDetail.AlertId);
                        }
                        response.Status = ResponseStatus.Success;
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
            _textSearcher.Caller = SolrQueryCaller.AlertReplay;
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
                    _dossierDocumentParser.ParseDossierDocuments(documents, request.DossierId.Value);
                    if (!(request.SearchOption != null && request.SearchOption.PreventNavigation) && request.StartOffset == 0)
                    {
                        var documentsId = documents.Select(x => x.Id).ToList();
                        SetTagNavigation(request, documentsId, alertInfo);
                    }
                }
                response.Documents.AddRange(documents);
                ParseNavigation(result, request.UserId, response);
            }
            return response;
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
        /// Gets the alert detail by view identifier.
        /// </summary>
        /// <param name="viewId">The view identifier.</param>
        /// <returns>Returns alert detail</returns>
        private Alert GetAlertDetailByViewId(string viewId)
        {
            Alert alertDetail = null;
            var alertId = _alertReplay.GetAlertIdByViewId(viewId);
            if (alertId.HasValue)
            {
                _alertExecutorUnitOfWork.AlertRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
                var data = _alertExecutorUnitOfWork.AlertRepository.GetAlertDetailForReplay(alertId.Value);
                if (data.HasData())
                {
                    alertDetail = AlertDataRowToObjectConvertor.Convert(data.Tables[0].Rows[0]);
                }
            }
            return alertDetail;
        }

        /// <summary>
        /// Determines whether the specified user has access.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="alertDetail">The alert detail.</param>
        /// <returns>
        ///  True, if the specified user has access; otherwise, false.
        /// </returns>
        private bool HasAccess(int userId, int companyId, Alert alertDetail)
        {
            var access = companyId == alertDetail.CompanyId;
            if (!access)
            {
                var roles = _alertExecutorUnitOfWork.AppUserRoleRepository.GetUserRolesByUserId(userId);
                access = roles != null && roles.Contains(UserRole.LegalIntelligenceAdministrator);
                if (string.Equals(alertDetail.SearchType, Core.Common.Constants.SearchType.Dossier, StringComparison.OrdinalIgnoreCase) && alertDetail.SearchInfo.DossierId > 0)
                {
                    access = access && _dossierAuthorization.AuthorizeDossierAccess(userId, new List<long> { alertDetail.SearchInfo.DossierId }, DossierAuthorizationMode.Access);
                }
            }
            return access;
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
            _textSearcher.PreventFaceting = request.SearchOption.PreventNavigation;
            _solrDocumentParser.PreventCustomTitle = request.SearchOption.PreventCustomTitle;
            _solrDocumentParser.IncludeSearchTypeInUrl = request.SearchOption.IncludeSearchTypeInUrl;
            _solrDocumentParser.PreventDocumentLinks = request.SearchOption.PreventDocumentLinks;
            _solrDocumentParser.PreventAlternativePublications = request.SearchOption.PreventAlternativePublications;
            request.SearchOption.PreventScenarioSearch = true;
            request.SearchOption.PreventGrouping = true;
        }

        /// <summary>
        /// Sets the search information.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="alertInfo">The alert information.</param>
        private void SetSearchInformation(SearchRequest request, Alert alertInfo)
        {
            request.SearchType = alertInfo.SearchType;
            if (alertInfo.SearchInfo != null)
            {
                string sortBy;
                if (string.Equals(alertInfo.SearchType, Core.Common.Constants.SearchType.Dossier, StringComparison.OrdinalIgnoreCase))
                {
                    SetDossierSearchParameters(request, alertInfo);
                }
                if (string.Equals(alertInfo.SearchType, Core.Common.Constants.SearchType.DocumentBrowserWithBron, StringComparison.OrdinalIgnoreCase) || string.Equals(alertInfo.SearchType, Core.Common.Constants.SearchType.CurrentContent, StringComparison.OrdinalIgnoreCase) || string.Equals(request.SearchType, Core.Common.Constants.SearchType.Collection, StringComparison.OrdinalIgnoreCase))
                {
                    var sourceSortOptions = new[] { SourceSearchSortOrder.PublicationDateDesc, SourceSearchSortOrder.EnactmentDateDesc, SourceSearchSortOrder.PublicationDateAsc };
                    if (string.IsNullOrWhiteSpace(request.Sort) || !sourceSortOptions.Contains(request.Sort))
                    {
                        request.Sort = SourceSearchSortOrder.PublicationDateDesc;
                    }
                }
                else if (string.Equals(alertInfo.SearchType, Core.Common.Constants.SearchType.ParliamentHistory, StringComparison.OrdinalIgnoreCase))
                {
                    request.Sort = SourceSearchSortOrder.PublicationDateDesc;
                }
                sortBy = string.IsNullOrWhiteSpace(request.Sort) ? alertInfo.SearchInfo.SortBy : request.Sort;
                request.Sort = string.IsNullOrWhiteSpace(sortBy) ? TextSearchSortOrder.PublicationDateDesc : sortBy;
            }
            _textSearcher.Filters.Add(new SolrJoinQuery(new SolrFieldQuery(AwarenessBoxIndex.ViewId, request.AlertSearch.ViewId), AwarenessBoxIndex.DocumentId, SearchIndex.Id, SolrUrlProvider.GetAwarenessBoxCollectionName(SubSiteCode)));
        }

        /// <summary>
        /// Sets the dossier search parameters.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="alertInfo">The alert information.</param>
        private void SetDossierSearchParameters(SearchRequest request, Alert alertInfo)
        {
            if (alertInfo.SearchInfo.DossierId > 0)
            {
                var dossierId = alertInfo.SearchInfo.DossierId;
                var dossierType = _alertExecutorUnitOfWork.DossierRepository.GetDossierType(dossierId);
                if (string.Equals(dossierType, DossierType.Collection, StringComparison.OrdinalIgnoreCase))
                {
                    request.SearchType = Core.Common.Constants.SearchType.Collection;
                }
                else
                {
                    request.Sort = SearchIndex.Score;
                    request.DossierId = dossierId;
                    _textSearcher.DossierType = dossierType;
                    var documents = _alertReplay.GetDocumentsForDossier(request.UserId, request.AlertSearch.ViewId);
                    if (documents != null && documents.Count > 0)
                    {
                        var dossierDocumentSearchRequest = new DossierDocumentSearchRequest { DossierId = dossierId, SubDossierId = request.SubDossierId, UserId = request.UserId, SearchText = request.SearchText, IsReplayAlertCall = true };
                        if (!string.IsNullOrWhiteSpace(alertInfo.SearchInfo.ClickedTagIds))
                        {
                            var clickedTagIds = alertInfo.SearchInfo.ClickedTagIds.Split('|');
                            foreach (var clickedTagId in clickedTagIds)
                            {
                                var tagIds = new List<long>();
                                if (clickedTagId.Contains(','))
                                {
                                    tagIds.AddRange(clickedTagId.Split(',').Select(x => Convert.ToInt64(x, CultureInfo.InvariantCulture)).ToList());
                                }
                                else
                                {
                                    var tagId = Convert.ToInt64(clickedTagId, CultureInfo.InvariantCulture);
                                    tagIds.Add(tagId);
                                }
                                dossierDocumentSearchRequest.IncludedTags.Add(tagIds);
                            }
                        }
                        if (!string.IsNullOrWhiteSpace(alertInfo.SearchInfo.ExcludedTagIds))
                        {
                            dossierDocumentSearchRequest.ExcludedTags.AddRange(alertInfo.SearchInfo.ExcludedTagIds.Split(',').Select(x => Convert.ToInt64(x, CultureInfo.InvariantCulture)).ToList());
                        }
                        var tagFilters = _dossierTagNavigationProvider.ParseTagsSelectionFilter(request.Filters);
                        var includedTags = tagFilters.IncludedTags.Count > 0 ? tagFilters.IncludedTags : new List<ICollection<long>>();
                        var excludedTags = tagFilters.ExcludedTags.Count > 0 ? tagFilters.ExcludedTags : new List<long>();
                        if (includedTags.HasItem())
                        {
                            dossierDocumentSearchRequest.IncludedTags.AddRange(includedTags);
                        }
                        if (excludedTags.HasItem())
                        {
                            dossierDocumentSearchRequest.ExcludedTags.AddRange(excludedTags);
                        }                        
                        dossierDocumentSearchRequest.DocumentFilter.AddRange(documents);
                        var dossierDocuments = _documentSearcher.GetDossierDocuments(dossierDocumentSearchRequest);
                        _textSearcher.DossierDocuments.Clear();
                        _textSearcher.DossierDocuments.AddRange(dossierDocuments);
                    }
                }
            }
        }

        /// <summary>
        /// Sets the alert detail.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="alertInfo">The alert information.</param>
        /// <param name="response">The response.</param>
        private void SetAlertDetail(SearchRequest request, Alert alertInfo, SearchResponse response)
        {
            if (request.StartOffset != 0) return;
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
            var alertReplay = _alertReplay.GetAwarenessDetail(request.AlertSearch.ViewId);
            if (alertReplay != null)
            {
                if (alertReplay.TimeCreated == null)
                {
                    alertReplay.TimeCreated = _alertReplay.GetLatestAwarenessBoxDocumentTimeCreated(request.AlertSearch.ViewId);
                }
                if (alertReplay.TimeCreated != null)
                {
                    if (alertInfo.DateCreated > alertReplay.TimeCreated)
                    {
                        response.AlertDetail.IsAlertCriteriaChanged = true;
                    }
                    response.AlertDetail.FromDate = CultureHelper.GetShortDateTime(UiCultureCode, alertReplay.TimeCreated.Value);
                }
                if (alertReplay.TimeSent == null)
                {
                    alertReplay.TimeSent = _alertExecutorUnitOfWork.AwarenessSentRepository.GetAwarenessSent(request.AlertSearch.ViewId);
                }
                if (alertReplay.TimeSent != null)
                {
                    response.AlertDetail.AlertSent = alertReplay.TimeSent;
                }
                if (string.Equals(alertInfo.SearchType, Core.Common.Constants.SearchType.DocumentBrowserWithBron, StringComparison.OrdinalIgnoreCase) || string.Equals(alertInfo.SearchType, Core.Common.Constants.SearchType.CurrentContent, StringComparison.OrdinalIgnoreCase))
                {
                    request.Sources.Clear();
                    var sourceList = _alertReplay.GetSourcesByViewId(request.AlertSearch.ViewId);
                    if (sourceList != null && sourceList.Any())
                    {
                        request.Sources.AddRange(sourceList);
                    }
                    SetSourceInformation(request, response);
                }
            }
            response.AlertDetail.IsSiteChanged = !string.Equals(alertInfo.SiteCode, SubSiteCode, StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>
        /// Adds the un pinned awareness on homepage.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="alertInfo">The alert information.</param>
        private void AddUnPinnedAwarenessOnHomepage(SearchRequest request, Alert alertInfo)
        {
            if (request.StartOffset != 0 || !_alertAuthorization.AuthorizeAlertAccess(request.UserId, new List<int> { alertInfo.AlertId }, AlertAuthorizationMode.Access)) return;
            if (_alertExecutorUnitOfWork.UserPreferencesRepository.GetShowSuggestionPreference(request.UserId))
            {
                var homepageAwareness = new HomepageAwareness
                {
                    UserId = request.UserId,
                    AwarenessId = alertInfo.AlertId,
                    AwarenessType = AwarenessFixFilterType.Alert,
                    ModifiedDate = DateTime.Now
                };
                _awarenessWidgetManager.AddUnpinnedAwareness(homepageAwareness, false);
            }
        }

        /// <summary>
        /// Sets the source information.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="response">The response.</param>
        private void SetSourceInformation(SearchRequest request, SearchResponse response)
        {
            if (request?.Sources?.Count > 0)
            {
                _sourceInformationProvider.UserId = request.UserId;
                _sourceInformationProvider.CompanyId = _textSearcher.CompanyId;
                _sourceInformationProvider.Sources.Clear();
                _sourceInformationProvider.Sources.AddRange(request.Sources);
                var sourceList = _sourceInformationProvider.GetSourceInformation();
                response.AlertDetail.SourceDetail.Clear();
                if (response.AlertDetail != null && sourceList.Any())
                {
                    response.AlertDetail.SourceDetail.AddRange(sourceList.Select(s => s.Title).ToList());
                }
            }
        }

        /// <summary>
        /// Sets the dossier detail.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="response">The response.</param>
        private void SetDossierDetail(SearchRequest request, SearchResponse response)
        {
            if (string.Equals(request.SearchType, Core.Common.Constants.SearchType.Dossier, StringComparison.OrdinalIgnoreCase))
            {
                GetDossierData(request, response);
                SetAttachedNotes(request, response);
            }
        }

        /// <summary>
        /// Gets the dossier data.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="response">The response.</param>
        private void GetDossierData(SearchRequest request, SearchResponse response)
        {
            if (request?.DossierId != null && request.DossierId.Value > 0)
            {
                var dossierId = request.DossierId.Value;
                var subDossierId = request.SubDossierId.HasValue && request.SubDossierId.Value > 0 ? request.SubDossierId.Value : 0;
                _dossierInformationProvider.GetDossierInformation(request.UserId, dossierId, subDossierId);
                response.DossierData = _dossierInformationProvider.DossierData;
                response.SubDossierData = _dossierInformationProvider.SubDossierData;
            }
        }

        /// <summary>
        /// Sets the attached notes.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="response">The response.</param>
        private void SetAttachedNotes(SearchRequest request, SearchResponse response)
        {
            if (request.DossierId.HasValue && request.DossierId > 0 && response.Documents != null && response.Documents.Count > 0)
            {
                var documentSearchRequest = new DossierDocumentSearchRequest { UserId = request.UserId, DossierId = request.DossierId.Value, IsExportDossierCall = request.SearchOption.IsExportDossierCall };
                documentSearchRequest.Documents.Clear();
                documentSearchRequest.Documents.AddRange(response.Documents);
                _documentSearcher.SetAttachedNotes(documentSearchRequest);
            }
        }

        /// <summary>
        /// Gets the tag navigation.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="documentsId">The documents identifier.</param>
        /// <param name="alertInfo">The alert information.</param>
        private void SetTagNavigation(SearchRequest request, ICollection<string> documentsId, Alert alertInfo)
        {
            if (request.DossierId.HasValue && request.DossierId > 0 && documentsId.Count > 0)
            {
                var dossierTagNavigationRequest = new DossierTagNavigationRequest { DossierId = request.DossierId.Value, SearchText = request.SearchText };
                dossierTagNavigationRequest.Documents.Clear();
                dossierTagNavigationRequest.Documents.AddRange(documentsId);
                dossierTagNavigationRequest.Filters.Clear();
                dossierTagNavigationRequest.Filters.AddRange(request.Filters);
                var clickedTagIds = new List<long>();
                if (!string.IsNullOrWhiteSpace(alertInfo.SearchInfo.ClickedTagIds))
                {
                    var clickedTags = alertInfo.SearchInfo.ClickedTagIds.Split('|');
                    foreach (var clickedTag in clickedTags)
                    {
                        if (clickedTag.Contains(','))
                        {
                            clickedTagIds.AddRange(clickedTag.Split(',').Select(x => Convert.ToInt64(x, CultureInfo.InvariantCulture)).ToList());
                        }
                        else
                        {
                            var tagId = Convert.ToInt64(clickedTag, CultureInfo.InvariantCulture);
                            clickedTagIds.Add(tagId);
                        }
                    }
                }
                var tagNavigationGroup = _dossierTagNavigationProvider.GetTagNavigations(dossierTagNavigationRequest, clickedTagIds);
                if (tagNavigationGroup != null && tagNavigationGroup.NavigationItems != null && tagNavigationGroup.NavigationItems.Count > 0)
                {
                    TagNavigationGroup = tagNavigationGroup;
                }
            }
        }

        /// <summary>
        /// Logs the replay alert search action with various parameters including alertId.
        /// </summary>
        /// <param name="appUserDTO">The application user dto.</param>
        /// <param name="alertId">The alert identifier.</param>
        private void LogReplayAlertSearchAction(AppUserDTO appUserDTO, int alertId)
        {
            var logData = new ApplicationUsageLog
            {
                EventId = EventType.AlertReplay,
                Timestamp = DateTime.Now,
                UserId = appUserDTO.UserID,
                CompanyId = appUserDTO.CompID,
                Department = appUserDTO.Department,
                FunctionArea = appUserDTO.FunctionArea,
                IsUserDataSet = true,
                SubSiteId = _subSiteInformation.GetSiteByCode(SubSiteCode).ID,
                ChangesMade = string.Format(CultureInfo.InvariantCulture, "AlertId={0}", alertId),
                LanguageCode = UiCultureCode
            };
            _applicationUsageLogger.LogApplicationUsage(logData);
        }

        #endregion
    }
}
