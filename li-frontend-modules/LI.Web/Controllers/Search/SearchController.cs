using AutoMapper;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.FeedbackCampaign;
using LI.Core.Common.Constants.Search;
using LI.Core.Common.RegularExpressions;
using LI.Core.Database.Tables;
using LI.Core.Extensions;
using LI.Core.Search;
using LI.Core.Search.Navigation;
using LI.Core.Solr.Field;
using LI.Core.Text;
using LI.Model.BusinessModel.Awareness;
using LI.Model.BusinessModel.Documents;
using LI.Model.BusinessModel.Logging;
using LI.Model.BusinessModel.Nps;
using LI.Model.BusinessModel.PersonalHomepage;
using LI.Model.BusinessModel.Search;
using LI.Model.BusinessModel.Search.Lexicon;
using LI.Model.BusinessModel.Search.QueryAssistant;
using LI.Model.BusinessModel.Search.SpecialFeature;
using LI.Model.BusinessModel.Search.Suggestion;
using LI.Model.BusinessModel.SearchV2;
using LI.Model.BusinessModel.SearchV2.Profile;
using LI.Model.BusinessModel.Source;
using LI.Model.BusinessModel.User;
using LI.Resources.Localization;
using LI.ServiceProxy.Awareness;
using LI.ServiceProxy.Document;
using LI.ServiceProxy.Dossier;
using LI.ServiceProxy.Extensions;
using LI.ServiceProxy.Ioc;
using LI.ServiceProxy.Library;
using LI.ServiceProxy.Logging;
using LI.ServiceProxy.PersonalHomepage;
using LI.ServiceProxy.Search;
using LI.ServiceProxy.User;
using LI.Web.Core.Attributes;
using LI.Web.Core.Configuration;
using LI.Web.Core.Controllers;
using LI.Web.Core.General;
using LI.Web.Core.General.WebConstants;
using LI.Web.Core.General.WebEnums;
using LI.Web.Core.Logging;
using LI.Web.Core.Resources;
using LI.Web.Core.Results;
using LI.Web.Core.Security;
using LI.Web.Infrastructure.Attributes;
using LI.Web.Model;
using LI.Web.ViewModel;
using LI.Web.ViewModel.Document;
using LI.Web.ViewModel.Lexicon;
using LI.Web.ViewModel.Search;
using StructureMap;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using System.Web.SessionState;
using ICustomFilterServiceProxy = LI.ServiceProxy.Search.ICustomFilterServiceProxy;
using SearchRequest = LI.Web.Model.SearchRequest;
using SearchRequestViewModel = LI.Web.ViewModel.Search.SearchRequestViewModel;
using SearchResultViewModel = LI.Web.ViewModel.Search.SearchResultViewModel;
using UserRoleManagement = LI.Web.Core.General.UserRoleManagement;

namespace LI.Web.Controllers.Search
{
    /// <summary>
    /// Search controller class
    /// </summary>
    [SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
    public class SearchController : BaseController
    {
        #region Member variables

        /// <summary>
        /// The text search service
        /// </summary>
        private ITextSearchServiceProxy _textSearchService;

        /// <summary>
        /// The special feature search service proxy
        /// </summary>
        private ISpecialFeatureSearchServiceProxy _specialFeatureSearchServiceProxy;

        /// <summary>
        /// The document preview service
        /// </summary>
        private IDocumentPreviewServiceProxy _documentPreviewService;

        /// <summary>
        /// The log manager
        /// </summary>
        private ILoggingManager _logManager;

        /// <summary>
        /// The search result resource manager
        /// </summary>
        private SearchResultResourceManager _searchResultResourceManager;

        /// <summary>
        /// The custom filter service
        /// </summary>
        private ICustomFilterServiceProxy _customFilterService;

        /// <summary>
        /// The search profile service
        /// </summary>
        private IProfileServiceProxy _searchProfileService;

        /// <summary>
        /// The alert service
        /// </summary>
        private IAlertServiceProxy _alertService;

        /// <summary>
        /// The document visited service
        /// </summary>
        private IDocumentVisitedServiceProxy _documentVisitedService;

        /// <summary>
        /// The homepage source service proxy
        /// </summary>
        private IHomepageSourceServiceProxy _homepageSourceService;

        /// <summary>
        /// The document option service
        /// </summary>
        private IDocumentOptionServiceProxy _documentOptionService;

        /// <summary>
        /// The logging service proxy
        /// </summary>
        private ILoggingServiceProxy _loggingServiceProxy;

        /// <summary>
        /// The valid search types
        /// </summary>
        private static readonly string[] ValidSearchTypes = { Core.General.WebConstants.SearchType.BasicSearch, Core.General.WebConstants.SearchType.ComprehensiveSearch, Core.General.WebConstants.SearchType.InternalContents, Core.General.WebConstants.SearchType.SourcesSearch, Core.General.WebConstants.SearchType.ParliamentHistorySearch, Core.General.WebConstants.SearchType.LibraryCatalog, Core.General.WebConstants.SearchType.QueryAssistantSearch };

        /// <summary>
        /// The visited source
        /// </summary>
        private IVisitedSource _visitedSource;

        /// <summary>
        /// The term suggestion service proxy
        /// </summary>
        private ITermSuggestionServiceProxy _termSuggestionServiceProxy;

        /// <summary>
        /// The document bookmark service
        /// </summary>
        private IDocumentBookmarkServiceProxy _documentBookmarkService;

        /// <summary>
        /// The library catalog service proxy
        /// </summary>
        private ILibraryCatalogServiceProxy _libraryCatalogServiceProxy;

        /// <summary>
        /// The Nps feedback campaign manager
        /// </summary>
        private INpsFeedbackCampaignManager _npsFeedbackCampaignManager;

        /// <summary>
        /// The decaf information service
        /// </summary>
        private IDecafInformationServiceProxy _decafInformationService;

        /// <summary>
        /// The dossier management service proxy
        /// </summary>
        private IDossierManagementServiceProxy _dossierManagementServiceProxy;

        /// <summary>
        /// The law name
        /// </summary>
        private const string LawName = "Omgevingswet";

        #endregion

        #region Properties

        /// <summary>
        /// The user preferences service proxy
        /// </summary>
        private IUserPreferencesServiceProxy _userPreferencesServiceProxy;

        /// <summary>
        /// Gets or sets the library catalog service proxy.
        /// </summary>
        /// <value>
        /// The library catalog service proxy.
        /// </value>
        public ILibraryCatalogServiceProxy LibraryCatalogServiceProxy
        {
            get { return _libraryCatalogServiceProxy ?? (_libraryCatalogServiceProxy = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<ILibraryCatalogServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode })); }
            set { _libraryCatalogServiceProxy = value; }
        }

        /// <summary>
        /// Gets or sets the text search service.
        /// </summary>
        /// <value>
        /// The text search service.
        /// </value>
        public ITextSearchServiceProxy TextSearchService
        {
            get { return _textSearchService ?? (_textSearchService = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<ITextSearchServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode })); }
            set { _textSearchService = value; }
        }

        /// <summary>
        /// Gets or sets the special feature search service proxy.
        /// </summary>
        /// <value>
        /// The special feature search service proxy.
        /// </value>
        public ISpecialFeatureSearchServiceProxy SpecialFeatureSearchServiceProxy
        {
            get { return _specialFeatureSearchServiceProxy ?? (_specialFeatureSearchServiceProxy = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<ISpecialFeatureSearchServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode })); }
            set { _specialFeatureSearchServiceProxy = value; }
        }

        /// <summary>
        /// Gets or sets the log manager.
        /// </summary>
        /// <value>
        /// The log manager.
        /// </value>
        public ILoggingManager LogManager
        {
            get { return _logManager ?? (_logManager = new LoggingManager()); }
            set { _logManager = value; }
        }

        /// <summary>
        /// Gets or sets the resource manager.
        /// </summary>
        /// <value>
        /// The resource manager.
        /// </value>
        public SearchResultResourceManager ResourceManager
        {
            get { return _searchResultResourceManager ?? (_searchResultResourceManager = new SearchResultResourceManager()); }
            set { _searchResultResourceManager = value; }
        }

        /// <summary>
        /// Gets or sets the document preview service.
        /// </summary>
        /// <value>
        /// The document preview service.
        /// </value>
        public IDocumentPreviewServiceProxy DocumentPreviewService
        {
            get { return _documentPreviewService ?? (_documentPreviewService = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IDocumentPreviewServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode })); }
            set { _documentPreviewService = value; }
        }

        /// <summary>
        /// Gets or sets the custom filter service.
        /// </summary>
        /// <value>
        /// The custom filter service.
        /// </value>
        public ICustomFilterServiceProxy CustomFilterService
        {
            get { return _customFilterService ?? (_customFilterService = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<ICustomFilterServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode })); }
            set { _customFilterService = value; }
        }

        /// <summary>
        /// Gets or sets the search profile service.
        /// </summary>
        /// <value>
        /// The search profile service.
        /// </value>
        public IProfileServiceProxy SearchProfileService
        {
            get { return _searchProfileService ?? (_searchProfileService = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IProfileServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode })); }
            set { _searchProfileService = value; }
        }

        /// <summary>
        /// Gets or sets the alert service.
        /// </summary>
        /// <value>
        /// The alert service.
        /// </value>
        public IAlertServiceProxy AlertService
        {
            get { return _alertService ?? (_alertService = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IAlertServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode })); }
            set { _alertService = value; }
        }

        /// <summary>
        /// Gets or sets the document visited service.
        /// </summary>
        /// <value>
        /// The document visited service.
        /// </value>
        public IDocumentVisitedServiceProxy DocumentVisitedService
        {
            get { return _documentVisitedService ?? (_documentVisitedService = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IDocumentVisitedServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode })); }
            set { _documentVisitedService = value; }
        }

        /// <summary>
        /// Gets or sets the homepage source service.
        /// </summary>
        /// <value>
        /// The homepage source service.
        /// </value>
        public IHomepageSourceServiceProxy HomepageSourceService
        {
            get
            {
                return _homepageSourceService ??
                       (_homepageSourceService = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IHomepageSourceServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode }));
            }
            set { _homepageSourceService = value; }
        }

        /// <summary>
        /// Gets or sets the document option service.
        /// </summary>
        /// <value>
        /// The document option service.
        /// </value>
        public IDocumentOptionServiceProxy DocumentOptionService
        {
            get { return _documentOptionService ?? (_documentOptionService = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IDocumentOptionServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode })); }
            set { _documentOptionService = value; }
        }

        /// <summary>
        /// Gets or sets the logging service.
        /// </summary>
        /// <value>
        /// The logging service.
        /// </value>
        public ILoggingServiceProxy LoggingService
        {
            get { return _loggingServiceProxy ?? (_loggingServiceProxy = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<ILoggingServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode })); }
            set { _loggingServiceProxy = value; }
        }

        /// <summary>
        /// Gets or sets the visited source.
        /// </summary>
        /// <value>
        /// The visited source.
        /// </value>
        public IVisitedSource VisitedSource
        {
            get { return _visitedSource ?? (_visitedSource = new VisitedSource()); }
            set { _visitedSource = value; }
        }

        /// <summary>
        /// Gets or sets the term suggestion service.
        /// </summary>
        /// <value>
        /// The term suggestion service.
        /// </value>
        public ITermSuggestionServiceProxy TermSuggestionServiceProxy
        {
            get { return _termSuggestionServiceProxy ?? (_termSuggestionServiceProxy = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<ITermSuggestionServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode })); }
            set { _termSuggestionServiceProxy = value; }
        }

        /// <summary>
        /// Gets or sets the document bookmark service.
        /// </summary>
        /// <value>
        /// The document bookmark service.
        /// </value>
        public IDocumentBookmarkServiceProxy DocumentBookmarkService
        {
            get { return _documentBookmarkService ?? (_documentBookmarkService = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IDocumentBookmarkServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode })); }
            set { _documentBookmarkService = value; }
        }

        /// <summary>
        /// Gets or sets the user preferences service proxy.
        /// </summary>
        /// <value>
        /// The user preferences service proxy.
        /// </value>
        public IUserPreferencesServiceProxy UserPreferencesServiceProxy
        {
            get { return _userPreferencesServiceProxy ?? (_userPreferencesServiceProxy = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IUserPreferencesServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode })); }
            set { _userPreferencesServiceProxy = value; }
        }

        /// <summary>
        /// Gets or sets the Nps Nps manager.
        /// </summary>
        /// <value>
        /// The Nps Nps manager.
        /// </value>
        [SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
        public INpsFeedbackCampaignManager NpsFeedbackCampaignManager
        {
            get { return _npsFeedbackCampaignManager ?? (_npsFeedbackCampaignManager = new NpsFeedbackCampaignManager()); }
            set { _npsFeedbackCampaignManager = value; }
        }

        /// <summary>
        /// Gets or sets the decaf information service.
        /// </summary>
        /// <value>
        /// The decaf information service.
        /// </value>
        public IDecafInformationServiceProxy DecafInformationService
        {
            get { return _decafInformationService ?? (_decafInformationService = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IDecafInformationServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode })); }
            set { _decafInformationService = value; }
        }

        /// <summary>
        /// The dossier management service proxy
        /// </summary>
        /// <value>
        /// The dossier management service proxy.
        /// </value>
        public IDossierManagementServiceProxy DossierManagementServiceProxy
        {
            get { return _dossierManagementServiceProxy ?? (_dossierManagementServiceProxy = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IDossierManagementServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode })); }
            set { _dossierManagementServiceProxy = value; }
        }

        #endregion

        #region Actions

        /// <summary>
        /// Default action of search page
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns search result view
        /// </returns>
        public ActionResult Index(SearchRequest request)
        {
            var searchViewModel = new SearchViewModel
            {
                NavigationLabels = new Collection<KeyValuePair<string, string>>(),
                IsDocumentVisitedLogEnabled = CommonFunction.IsLogVisitedDocumentAndSource(),
                MultiviewPreference = SessionManager.MultiviewOptionPreference
            };
            searchViewModel.NavigationLabels.AddRange(GetNavigationLabels());
            if (request != null)
            {
                var feedbackCampaignCode = GetFeedbackCampaignCode(request);
                SetSearchType(request);
                if (!IsAuthorizedSearch(request.SearchType))
                {
                    return new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
                }

                var alertDetails = request.AlertId.HasValue && request.AlertId.Value > 0 && !string.Equals(request.ExecutionMode, AwarenessExecutionMode.Edit, StringComparison.OrdinalIgnoreCase) ? AlertService.GetAlertDetails(request.AlertId.Value, SessionManager.UserId ?? 0) : null;
                ParseSorting(request, alertDetails);
                var searchRequestViewModel = new SearchRequestViewModel
                {
                    SearchType = request.SearchType,
                    SearchText = CommonFunction.RemoveUnsafeCharacters(request.SearchText ?? string.Empty).ReplaceNewLine(" ").RemoveASCIIControlCharacters(),
                    Sort = request.Sort,
                    AlertId = request.AlertId,
                    ExecutionMode = CommonFunction.RemoveUnsafeCharacters(request.ExecutionMode),
                    Days = request.Days,
                    InitiatedFrom = CommonFunction.RemoveUnsafeCharacters(request.InitiatedFrom),
                    PersonalHomeWidget = CommonFunction.RemoveUnsafeCharacters(request.PersonalHomeWidget),
                    SearchAction = CommonFunction.RemoveUnsafeCharacters(request.SearchAction),
                    ViewId = CommonFunction.RemoveUnsafeCharacters(request.ViewId),
                    LastSearchDate = request.LastSearchDate,
                    SearchTypeOfAlert = alertDetails?.SearchType != null ? SearchHelper.GetSearchTypeAbbreviation(alertDetails.SearchType) : null,
                    DisableGrouping = request.DisableGrouping
                };
                searchRequestViewModel.Filters.AddRange(request.Filters);
                searchRequestViewModel.ExcludedFilters.AddRange(request.ExcludedFilters);
                if (string.Equals(request.SearchType, Core.General.WebConstants.SearchType.SourcesSearch, StringComparison.OrdinalIgnoreCase))
                {
                    searchRequestViewModel.Sources.AddRange(request.Sources.Select(CommonFunction.RemoveUnsafeCharacters).ToList());
                    if (request.Sources != null && request.Sources.Count == 1)
                    {
                        AddUnpinnedSource(request.Sources.FirstOrDefault());
                    }
                }
                SetQueryAssistantSearchText(searchRequestViewModel);
                SetReferenceSearchCriteria(request, searchRequestViewModel);
                SetSimilarCaseSearchViewModel(request, searchRequestViewModel);
                if (searchRequestViewModel.Sources.HasItem())
                {
                    if (CommonFunction.IsLogVisitedDocumentAndSource())
                    {
                        VisitedSource.LogUsageForVisitedSource(searchRequestViewModel.Sources);
                    }

                    if (!string.Equals(request.InitiatedFrom, "PHP"))
                    {
                        var visitedSourceUpdateRequest = new VisitedSourceUpdateRequest
                        {
                            UserId = SessionManager.UserId ?? 0,
                            SiteId = SubSiteManager.GetSubSiteId()
                        };
                        visitedSourceUpdateRequest.Sources.AddRange(request.Sources);
                        HomepageSourceService.UpdateLastSearchDate(visitedSourceUpdateRequest);
                    }
                }

                SetAdvanceSearchCriteria(searchRequestViewModel, request);
                if (request.AlertId.HasValue && request.AlertId.Value > 0 && string.Equals(request.ExecutionMode, AwarenessExecutionMode.Edit, StringComparison.OrdinalIgnoreCase))
                {
                    GetAlertDetails(request.AlertId.Value, searchRequestViewModel);
                    if (searchRequestViewModel.AlertDetail == null)
                    {
                        return new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
                    }
                }

                if (string.Equals(searchRequestViewModel.SearchType, Core.General.WebConstants.SearchType.BasicSearch, StringComparison.OrdinalIgnoreCase) || string.Equals(searchRequestViewModel.SearchType, Core.General.WebConstants.SearchType.ComprehensiveSearch, StringComparison.OrdinalIgnoreCase))
                {
                    searchViewModel.ValidationMessage = ValidateSearchRequest(searchRequestViewModel);
                }

                SetFeedbackMechanismDetails(feedbackCampaignCode, request, searchRequestViewModel);
                CheckUserHasSetWettenDocumentOpenPreference();
                searchViewModel.SearchRequest = searchRequestViewModel;
            }

            return View("Index", searchViewModel);
        }

        /// <summary>
        /// Searches the documents.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns search result
        /// </returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public JsonResult SearchDocuments(SearchRequestViewModel request)
        {
            var searchResultViewModel = new SearchResultViewModel
            {
                IsSuccess = true,
                LoggedInUser = SessionManager.UserId,
                IsWettenDocumentOpenPreferenceSet = SessionManager.IsWettenDocumentOpenPreferenceSet
            };
            if (request != null)
            {
                if (!string.IsNullOrWhiteSpace(request.ViewId))
                {
                    searchResultViewModel.SearchResponse = ReplayAlert(request);
                    ParseAlertDetail(request, searchResultViewModel);
                }
                else if (request.AlertId.HasValue && request.AlertId.Value > 0 && !string.IsNullOrWhiteSpace(request.ExecutionMode) && !string.Equals(request.ExecutionMode, AwarenessExecutionMode.Edit, StringComparison.OrdinalIgnoreCase))
                {
                    searchResultViewModel.SearchResponse = ExecuteAlert(request);
                    ParseAlertDetail(request, searchResultViewModel);
                }
                else
                {
                    request.SearchType = GetSearchType(request.SearchType, request.Sources, CommonFunction.RemoveUnsafeCharacters(request.SpecialFeatureSearch?.DocumentId));
                    ProcessSearchRequest(request, searchResultViewModel);
                    if (searchResultViewModel.IsSuccess && ValidSearchTypes.Contains(request.SearchType, StringComparer.OrdinalIgnoreCase))
                    {
                        PerformSearch(request, searchResultViewModel);
                    }
                }
            }
            else
            {
                searchResultViewModel.IsSuccess = false;
            }

            return Json(searchResultViewModel, ContentType.ApplicationJson, Encoding.UTF8);
        }

        /// <summary>
        /// Gets the document preview.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns preview result
        /// </returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public JsonResult GetDocumentPreview(PreviewRequestViewModel request)
        {
            PreviewViewModel previewViewModel = null;
            if (request != null)
            {
                var previewRequest = new PreviewRequest
                {
                    DocumentIdForSnippet = request.DocumentIdForSnippet,
                    DocumentId = request.DocumentId,
                    UserId = SessionManager.UserId ?? 0,
                    SearchType = SearchHelper.GetValidSearchType(request.SearchType),
                    DocumentIndexInResult = request.DocumentIndex,
                    SearchText = request.SearchText,
                    DossierId = request.DossierId,
                    IsGroupDocumentCall = request.IsGroupDocumentCall,
                    IsBooleanWildcardSearch = request.IsBooleanWildcardSearch,
                    DocumentGroupType = request.DocumentGroupType,
                    ShowSnippet = !string.IsNullOrWhiteSpace(SessionManager.MultiviewOptionPreference) && string.Equals(SessionManager.MultiviewOptionPreference, MultiviewType.Regular, StringComparison.OrdinalIgnoreCase)
                };
                previewRequest.ExcludedFilters.AddRange(request.ExcludedFilters);
                var response = DocumentPreviewService.GetPreview(previewRequest);
                if (response != null)
                {
                    previewViewModel = GetPreviewViewModel(response);
                }

                LogDocumentPreviewButtonClick(request.DocumentId, request.SearchText);
            }

            return Json(previewViewModel, ContentType.ApplicationJson, Encoding.UTF8);
        }

        /// <summary>
        /// Copies the document information.
        /// </summary>
        /// <param name="title">The title.</param>
        /// <param name="url">The URL.</param>
        /// <param name="sourceUrl">The source URL.</param>
        /// <returns>
        /// Returns copy document info view
        /// </returns>
        [SuppressMessage("Microsoft.Design", "CA1054:UriParametersShouldNotBeStrings", MessageId = "1#"), SuppressMessage("Microsoft.Design", "CA1054:UriParametersShouldNotBeStrings", MessageId = "2#")]
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public ActionResult CopyDocumentInfo(string title, string url, string sourceUrl)
        {
            var model = new CopyDocumentInfoViewModel
            {
                Title = title,
                Url = WebsiteUrlManager.WebsiteBaseAddress + url,
                SourceUrl = sourceUrl
            };
            return PartialView(PartialViewPath.CopyDocumentInfo, model);
        }

        /// <summary>
        /// Prints the search result.
        /// </summary>
        /// <returns>Returns print result view.</returns>
        [HttpGet]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public ActionResult PrintSearchResult()
        {
            return PartialView(PartialViewPath.PrintResult);
        }

        /// <summary>
        /// Determines whether the specified custom filter/search text has date field.
        /// </summary>
        /// <param name="customFilterIds">The custom filter ids.</param>
        /// <param name="searchText">The search text.</param>
        /// <returns>Returns true if it has date field; otherwise false.</returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public JsonResult HasDateField(ICollection<int> customFilterIds, string searchText)
        {
            var dateFields = ConfigurationParameter.DateFields.Split(',').Select(field => field + ":").ToList();
            if (customFilterIds != null && customFilterIds.Count > 0)
            {
                var request = new GetCustomFilterFieldsRequest { CustomFilterIds = customFilterIds, UserId = SessionManager.UserId ?? 0, CompanyId = SessionManager.CompanyId ?? 0 };
                var customFilterFields = CustomFilterService.GetCustomFilterQueryFields(request);
                if (customFilterFields.Any(filter => dateFields.Exists(item => filter.IndexOf(item, StringComparison.OrdinalIgnoreCase) > -1)))
                {
                    return Json(true, ContentType.ApplicationJson, Encoding.UTF8);
                }
            }

            if (!string.IsNullOrWhiteSpace(searchText))
            {
                var request = new ProfileRequest
                {
                    SearchText = searchText
                };
                var autoFilters = SearchProfileService.GetAutoFilters(request);
                if (autoFilters != null && autoFilters.Count > 0 && autoFilters.Any(filter => dateFields.Exists(item => filter.IndexOf(item, StringComparison.OrdinalIgnoreCase) > -1)))
                {
                    return Json(true, ContentType.ApplicationJson, Encoding.UTF8);
                }
            }

            return Json(false, ContentType.ApplicationJson, Encoding.UTF8);
        }

        /// <summary>
        /// Back to comprehensive search page
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>Returns Json response of comprehensive search page url </returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        public ActionResult BackToComprehensiveSearch(ComprehensiveSearchViewModel request)
        {
            SetAdvanceFilters(request?.AdvanceFilters);
            return Json(LightBoxResult.GetResult(true, false, false, Url.Content(string.Concat("~/search/comprehensive", SearchHelper.GetComprehensiveSearchQueryString(request, false)))), ContentType.ApplicationJson, Encoding.UTF8);
        }

        /// <summary>
        /// Sets the advance search filters.
        /// </summary>
        /// <param name="advanceFilters">The advance search filters.</param>
        /// <returns>Returns advance search filter setup status.</returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        public ActionResult SetAdvanceSearchFilters(ICollection<AdvanceFilterViewModel> advanceFilters)
        {
            SetAdvanceFilters(advanceFilters);
            return Json(true, ContentType.ApplicationJson, Encoding.UTF8);
        }

        /// <summary>
        /// Gets the search profile.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns Action result
        /// </returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public ActionResult GetSearchProfile(ProfileRequestViewModel request)
        {
            ProfileResponseViewModel profileResponse = null;
            if (request != null)
            {
                var profileRequest = new ProfileRequest
                {
                    SearchText = request.SearchText
                };
                profileRequest.ExcludedFilters.AddRange(request.ExcludedFilters);
                var response = SearchProfileService.GetProfileData(profileRequest);
                profileResponse = new ProfileResponseViewModel
                {
                    SearchText = request.SearchText,
                    NegativeSearchText = request.NegativeSearchText,
                    Breadcrumb = request.Breadcrumb,
                    IsAdvanceSearch = request.IsAdvanceSearch,
                    ProfileData = response,
                    IsBooleanWildcardSearch = request.IsBooleanWildcardSearch
                };
            }

            return PartialView(PartialViewPath.SearchProfileV2, profileResponse);
        }

        /// <summary>
        /// Gets the visited documents by search text.
        /// </summary>
        /// <param name="documents">The documents.</param>
        /// <returns>Returns the list of visited documents in Json format</returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public JsonResult GetVisitedDocuments(ICollection<string> documents)
        {
            if (documents.HasItem())
            {
                var documentVisitedRequest = new DocumentVisitedRequest
                {
                    UserId = SessionManager.UserId ?? 0
                };
                documentVisitedRequest.Documents.AddRange(documents);
                var response = DocumentVisitedService.GetVisitedDocuments(documentVisitedRequest);
                return Json(response, ContentType.ApplicationJson, Encoding.UTF8);
            }

            return Json(false, ContentType.ApplicationJson, Encoding.UTF8);
        }

        /// <summary>
        /// Gets the document option.
        /// </summary>
        /// <param name="documentOptionViewModel">The document option view model.</param>
        /// <returns>Returns the  documents options</returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public JsonResult GetDocumentOption(DocumentOptionViewModel documentOptionViewModel)
        {
            if (documentOptionViewModel?.DocumentOptionMetadata.Count > 0)
            {
                foreach (var item in documentOptionViewModel.DocumentOptionMetadata)
                {
                    item.DocumentId = CommonFunction.RemoveUnsafeCharacters(item.DocumentId);
                }
                documentOptionViewModel.SearchType = SearchHelper.GetValidSearchType(documentOptionViewModel.SearchType);
                documentOptionViewModel.UserId = SessionManager.UserId ?? 0;
                documentOptionViewModel.CompanyId = SessionManager.CompanyId ?? 0;
                var documentOptionList = Mapper.Map<DocumentOptionViewModel, DocumentOptionRequest>(documentOptionViewModel);
                var response = DocumentOptionService.GetDocumentOption(documentOptionList);
                return Json(response, ContentType.ApplicationJson, Encoding.UTF8);
            }

            return Json(false, ContentType.ApplicationJson, Encoding.UTF8);
        }

        /// <summary>
        /// Gets the interesting terms.
        /// </summary>
        /// <param name="termRequest">The term request.</param>
        /// <returns></returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public JsonResult GetInterestingTerm(InterestingTermViewModel termRequest)
        {
            if (!string.IsNullOrWhiteSpace(termRequest?.DocumentId))
            {
                var request = Mapper.Map<InterestingTermViewModel, InterestingTermRequest>(termRequest);
                request.UserId = SessionManager.UserId ?? 0;
                var response = TermSuggestionServiceProxy.GetInterestingTerm(request);
                return Json(response, ContentType.ApplicationJson, Encoding.UTF8);
            }

            return Json(false, ContentType.ApplicationJson, Encoding.UTF8);
        }

        /// <summary>
        /// Loads the bookmarks.
        /// </summary>
        /// <param name="source">The source.</param>
        /// <returns>
        /// Returns the bookmarks.
        /// </returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public ActionResult LoadBookmarks(string source)
        {
            DocumentBookmarksViewModel documentBookmarksViewModel = null;
            if (!string.IsNullOrWhiteSpace(source))
            {
                documentBookmarksViewModel = new DocumentBookmarksViewModel
                {
                    Source = source
                };
                var documentBookmarks = DocumentBookmarkService.GetDocumentBookmarks(SessionManager.UserId ?? 0, source);
                if (documentBookmarks.HasItem())
                {
                    foreach (var documentBookmark in documentBookmarks.Where(documentBookmark => string.IsNullOrWhiteSpace(documentBookmark.Name)))
                    {
                        documentBookmark.Name = TextResources.ContentViewerDefaultBookmarkName + " " + documentBookmark.PageNumber.ToString(CultureInfo.InvariantCulture);
                    }

                    var bookmarks = Mapper.Map<ICollection<DocumentBookmark>, ICollection<DocumentBookmarkViewModel>>(documentBookmarks);
                    documentBookmarksViewModel.Bookmarks.AddRange(bookmarks);
                }
            }

            return PartialView(PartialViewPath.DocumentBookmarkPage, documentBookmarksViewModel);
        }

        /// <summary>
        /// Deletes the bookmark.
        /// </summary>
        /// <param name="bookmarkId">The bookmark identifier.</param>
        /// <returns></returns>
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public JsonResult DeleteBookmark(long bookmarkId)
        {
            if (bookmarkId > 0)
            {
                var documentBookmark = new RemoveDocumentBookmark
                {
                    Id = bookmarkId,
                    UserId = SessionManager.UserId ?? 0
                };
                DocumentBookmarkService.Delete(documentBookmark);
            }

            return Json(false, ContentType.ApplicationJson, Encoding.UTF8);
        }

        /// <summary>
        /// open the parliament summary light box.
        /// </summary>
        /// <param name="documentId">The document identifier.</param>
        /// <returns>
        /// parliament summary partial view
        /// </returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public ActionResult GetParliamentSummary(string documentId)
        {
            var request = new ParliamentSummaryRequest
            {
                DocumentId = documentId,
                UserId = SessionManager.UserId ?? 0
            };
            var response = SpecialFeatureSearchServiceProxy.GetParliamentSummary(request);
            var model = new ParliamentSummaryViewModel
            {
                SummaryResponse = response
            };
            return PartialView(PartialViewPath.ParliamentSummary, model);
        }

        /// <summary>
        /// Gets the special features.
        /// </summary>
        /// <param name="documentIds">The document ids.</param>
        /// <returns>Return special features of documents.</returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public JsonResult GetSpecialFeatures(ICollection<string> documentIds)
        {
            if (documentIds.HasItem())
            {
                var request = new SpecialFeatureOptionRequest { UserId = SessionManager.UserId ?? 0 };
                request.DocumentIds.AddRange(documentIds.Where(x => !string.IsNullOrWhiteSpace(x)).Select(x => x.Trim()).ToList());
                if (request.DocumentIds.HasItem())
                {
                    var response = SpecialFeatureSearchServiceProxy.GetSpecialFeatures(request);
                    return Json(response, ContentType.ApplicationJson, Encoding.UTF8);
                }
            }

            return Json(false, ContentType.ApplicationJson, Encoding.UTF8);
        }

        /// <summary>
        /// Updates the multi view selection.
        /// </summary>
        /// <param name="multiViewOption"></param>
        /// <returns></returns>
        [SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "multi")]
        [SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "multiView")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SaveMultiviewSelectionPreference(string multiViewOption)
        {
            var request = new UserPreferenceRequest
            {
                UserId = SessionManager.UserId ?? 0,
                MultiviewOptionPreference = multiViewOption
            };
            var status = UserPreferencesServiceProxy.SaveMultiviewOptionPreference(request);
            if (string.Equals(status, ResponseStatus.Success, StringComparison.OrdinalIgnoreCase))
            {
                SessionManager.MultiviewOptionPreference = multiViewOption;
                LogMultipleViewSelection(multiViewOption);
            }

            return Json(LightBoxResult.GetResult(true, false, false, status), ContentType.ApplicationJson, Encoding.UTF8);
        }

        /// <summary>
        /// Loads the jel text suggestions.
        /// </summary>
        /// <param name="searchText">The search text.</param>
        /// <returns>
        /// Returns the partial view of jel.
        /// </returns>
        [SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Jel")]
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public ActionResult LoadJelTextSuggestions(string searchText)
        {
            var jelTextSearchSuggestionViewModel = new JelTextSearchSuggestionViewModel();
            if (!string.IsNullOrWhiteSpace(searchText) && !string.Equals(Highlight.AllDocumentSearchText, searchText, StringComparison.Ordinal))
            {
                if (Regex.IsMatch(searchText, TextAnalysisRegex.RomanNumbers, RegexOptions.IgnoreCase, TimeSpan.FromSeconds(60)) || Regex.IsMatch(searchText, TextAnalysisRegex.DigitOrSpecialCharacters, RegexOptions.IgnoreCase, TimeSpan.FromSeconds(60)))
                {
                    searchText = Regex.Replace(searchText, TextAnalysisRegex.RomanNumbers, " ", RegexOptions.IgnoreCase, TimeSpan.FromSeconds(60));
                    searchText = Regex.Replace(searchText, TextAnalysisRegex.DigitOrSpecialCharacters, " ", RegexOptions.IgnoreCase, TimeSpan.FromSeconds(60));
                }

                jelTextSearchSuggestionViewModel.SearchTexts = searchText.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries).Where(t => t.Length > 2).Select(x => x).ToList();
            }

            return PartialView(PartialViewPath.OpenJelTextSuggestions, jelTextSearchSuggestionViewModel);
        }

        /// <summary>
        /// Gets the search text suggestions.
        /// </summary>
        /// <param name="searchText">The search text.</param>
        /// <returns>
        /// Returns Action result
        /// </returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public ActionResult GetSearchTextSuggestions(string searchText)
        {
            var jelTextSearchSuggestionViewModel = new JelTextSearchSuggestionViewModel();
            if (!string.IsNullOrWhiteSpace(searchText) && !string.Equals(Highlight.AllDocumentSearchText, searchText, StringComparison.Ordinal))
            {
                var userId = SessionManager.UserId ?? 0;
                var response = TextSearchService.GetSearchTextSuggestions(searchText, userId);

                if (response != null && response.JelResult.Count > 0)
                {
                    foreach (var jelResult in response.JelResult)
                    {
                        foreach (var dictionary in jelResult.Dictionaries)
                        {
                            var resourceKey = string.Format(CultureInfo.InvariantCulture, "Dictionary_{0}", dictionary.Dictionary);
                            var resourceValue = TextResourceManager.GetResource(resourceKey, CultureManager.GetCurrentUiCultureCode());
                            dictionary.DisplayDictionary = resourceValue;
                        }
                    }

                    jelTextSearchSuggestionViewModel = Mapper.Map<JelTextSearchSuggestionResponse, JelTextSearchSuggestionViewModel>(response);
                }
                else
                {
                    jelTextSearchSuggestionViewModel.FrontEndActionMessageViewModel = new FrontEndActionMessageViewModel { Message = TextResources.NoResultFound, MessageType = MessageType.Warning };
                }
            }
            else
            {
                jelTextSearchSuggestionViewModel.FrontEndActionMessageViewModel = new FrontEndActionMessageViewModel { Message = TextResources.NoResultFound, MessageType = MessageType.Warning };
            }

            return Json(LightBoxResult.GetResult(true, false, false, jelTextSearchSuggestionViewModel), ContentType.ApplicationJson, Encoding.UTF8);
        }

        /// <summary>
        /// Gets the document snippets.
        /// </summary>
        /// <param name="documentIds">The document ids.</param>
        /// <param name="searchText">The search text.</param>
        /// <param name="isBooleanWildcardSearch">True if boolean wildcard search.</param>
        /// <param name="excludedFilters">The excluded filters.</param>
        /// <returns>
        /// Returns documents snippets
        /// </returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public JsonResult GetDocumentSnippets(ICollection<string> documentIds, string searchText, bool? isBooleanWildcardSearch, ICollection<string> excludedFilters)
        {
            if (documentIds != null && documentIds.Count > 0)
            {
                var request = new DocumentSnippetsRequest { CompanyId = SessionManager.CompanyId ?? 0, SearchText = searchText, UserId = SessionManager.UserId ?? 0, IsBooleanWildcardSearch = isBooleanWildcardSearch.HasValue && isBooleanWildcardSearch.Value };
                request.ExcludedFilters.AddRange(excludedFilters);
                request.DocumentIds.AddRange(documentIds.Where(x => !string.IsNullOrWhiteSpace(x)).Select(x => x.Trim()).ToList());
                if (request.DocumentIds.Count > 0 && !string.IsNullOrWhiteSpace(searchText))
                {
                    var response = TextSearchService.GetDocumentSnippets(request);
                    return Json(response, ContentType.ApplicationJson, Encoding.UTF8);
                }
            }

            return Json(false, ContentType.ApplicationJson, Encoding.UTF8);
        }

        /// <summary>
        /// Opens the transaction information.
        /// </summary>
        /// <returns>
        /// Returns Action result
        /// </returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public ActionResult OpenTransactionInformation(ICollection<TransactionInformation> transactions)
        {
            return PartialView(PartialViewPath.OpenTransactionInformation, transactions);
        }

        /// <summary>
        /// Saves the NPS feedback.
        /// </summary>
        /// <param name="npsFeedbackViewModel"></param>
        /// <returns></returns>
        [SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "nps")]
        [SuppressMessage("Microsoft.Design", "CA1054:UriParametersShouldNotBeStrings", MessageId = "0#")]
        [SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public JsonResult SaveNpsFeedback(NpsFeedbackViewModel npsFeedbackViewModel)
        {
            if (npsFeedbackViewModel != null && ((!npsFeedbackViewModel.IsTriggeredManually) || (npsFeedbackViewModel.IsTriggeredManually && npsFeedbackViewModel.IsNpsStored)))
            {
                var request = new NpsFeedbackRequest
                {
                    UserId = SessionManager.UserId ?? 0,
                    CompanyId = SessionManager.CompanyId ?? 0,
                    Url = npsFeedbackViewModel.Url,
                    Comment = !string.IsNullOrWhiteSpace(npsFeedbackViewModel.Comment) && npsFeedbackViewModel.Comment.Length > NpsFeedbackCampaign.Comment ? npsFeedbackViewModel.Comment.Substring(0, NpsFeedbackCampaign.Comment) : npsFeedbackViewModel.Comment,
                    AllowContactToUser = npsFeedbackViewModel.AllowContactToUser,
                    Score = npsFeedbackViewModel.Score,
                    AddedDate = DateTime.Now,
                    ContactInfo = string.IsNullOrWhiteSpace(npsFeedbackViewModel.Contact) ? null : npsFeedbackViewModel.Contact,
                    Language = CultureManager.GetCurrentUiCultureCode(),
                    Country = new RegionInfo(CultureManager.GetCurrentUiCultureCode()).TwoLetterISORegionName,
                    TrackingId = npsFeedbackViewModel.TrackingId,
                    UsageCriteriaTriggeredPoint = npsFeedbackViewModel.UsageCriteriaTriggeredPoint,
                    IsTriggeredManually = npsFeedbackViewModel.IsTriggeredManually,
                    UsageType = npsFeedbackViewModel.UsageType,
                    Telephone = !string.IsNullOrWhiteSpace(npsFeedbackViewModel.Telephone) && npsFeedbackViewModel.Telephone.Length > NpsFeedbackCampaign.Telephone ? npsFeedbackViewModel.Telephone?.Substring(0, NpsFeedbackCampaign.Telephone) : npsFeedbackViewModel.Telephone,
                    EmailAddress = !string.IsNullOrWhiteSpace(npsFeedbackViewModel.EmailAddress) && npsFeedbackViewModel.EmailAddress.Length > NpsFeedbackCampaign.EmailAddress ? npsFeedbackViewModel.EmailAddress.Substring(0, NpsFeedbackCampaign.EmailAddress) : npsFeedbackViewModel.EmailAddress,
                    Remarks = !string.IsNullOrWhiteSpace(npsFeedbackViewModel.Remarks) && npsFeedbackViewModel.Remarks.Length > NpsFeedbackCampaign.Remarks ? npsFeedbackViewModel.Remarks.Substring(0, NpsFeedbackCampaign.Remarks) : npsFeedbackViewModel.Remarks,
                    IsNpsDisabled = npsFeedbackViewModel.IsNpsDisabled,
                    TriggeredFrom = npsFeedbackViewModel.TriggeredFrom,
                    FeedbackCampaignCode = !string.IsNullOrWhiteSpace(npsFeedbackViewModel.FeedbackCampaignCode) ? npsFeedbackViewModel.FeedbackCampaignCode : FeedbackCampaignCode.NPS
                };
                
                var campaignDriverMetadata = Mapper.Map<ICollection<NpsFeedbackCampaignDriverData>, ICollection<NpsFeedbackCampaignDriverMetadata>>(npsFeedbackViewModel.SurveyDrivers);
                if (campaignDriverMetadata.HasItem())
                {
                    campaignDriverMetadata.ToList().ForEach(driver => driver.Remarks = !string.IsNullOrWhiteSpace(driver.Remarks) && driver.Remarks.Length > NpsFeedbackCampaignDrivers.Remarks ? driver.Remarks.Substring(0, NpsFeedbackCampaignDrivers.Remarks) : driver.Remarks);
                    FillSurveyDrivers(npsFeedbackViewModel, request, campaignDriverMetadata);
                }
                NpsFeedbackCampaignManager.SaveFeedbackCampaign(request);
            }
            return Json(true, ContentType.ApplicationJson, Encoding.UTF8);
        }
        
        /// <summary>
        /// Gets the law conversion table.
        /// </summary>
        /// <param name="documentId">The document identifier.</param>
        /// <returns>
        /// Returns law conversion table view
        /// </returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public ActionResult GetLawConversionTable(string documentId)
        {
            var request = new LawConversionRequest
            {
                DocumentId = documentId,
                UserId = SessionManager.UserId ?? 0
            };
            var response = SpecialFeatureSearchServiceProxy.GetLawConversionTable(request);
            var model = new LawConversionTableViewModel { Response = new LawConversionResponse { LawConversionText = TextResources.LawConversionHeader } };
            if (response != null)
            {
                model.Response = response;
                model.ShowNavigatorLink = string.Equals(LawName, response.ToLawName, StringComparison.OrdinalIgnoreCase);
            }
            return PartialView(PartialViewPath.LawConversionTable, model);
        }

        /// <summary>
        /// Gets the decaf information.
        /// </summary>
        /// <param name="documentIds">The document ids.</param>
        /// <returns>
        /// Returns the response of decaf.
        /// </returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public JsonResult GetDecafInformation(ICollection<string> documentIds)
        {
            var decafResponse = new DecafResponse();
            if (documentIds != null && documentIds.Count > 0)
            {
                var request = new DecafRequest
                {
                    CompanyId = SessionManager.CompanyId ?? 0,
                    UserId = SessionManager.UserId ?? 0
                };
                request.DocumentIds.AddRange(documentIds);
                var response = DecafInformationService.GetDecafInformation(request);
                if (response != null && response.IsAccessible)
                {
                    decafResponse.IsAccessible = response.IsAccessible;
                    if (response.DecafMetadata != null && response.DecafMetadata.Count > 0)
                    {
                        var decafInformation = new List<Model.DecafInformation>();
                        foreach (var decaf in response.DecafMetadata)
                        {
                            var decafMetadata = new Model.DecafInformation();
                            var claims = Mapper.Map<ICollection<DecafData>, ICollection<Model.DecafMetadata>>(decaf.Claims).ToList();
                            var legalGrounds = Mapper.Map<ICollection<DecafData>, ICollection<Model.DecafMetadata>>(decaf.LegalGrounds).ToList();
                            var particularities = Mapper.Map<ICollection<DecafData>, ICollection<Model.DecafMetadata>>(decaf.Particularities).ToList();

                            if (claims.HasItem())
                            {
                                decafMetadata.DecafMetadata.AddRange(claims);
                            }
                            if (legalGrounds.HasItem())
                            {
                                decafMetadata.DecafMetadata.AddRange(legalGrounds);
                            }
                            if (particularities.HasItem())
                            {
                                decafMetadata.DecafMetadata.AddRange(particularities);
                            }
                            decafMetadata.InViewRequestUrl = decaf.InViewRequestUrl;
                            decafMetadata.DocumentId = decaf.DocumentId;
                            decafInformation.Add(decafMetadata);
                        }
                        decafResponse.DecafInformation.AddRange(decafInformation);
                    }
                }
            }
            return Json(decafResponse, ContentType.ApplicationJson, Encoding.UTF8);
        }

        /// <summary>
        /// Gets the custom filters.
        /// </summary>
        /// <returns>
        /// Returns custom filters.
        /// </returns>
        [SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        [HttpGet]
        public JsonResult GetCustomFilters()
        {
            var companyId = SessionManager.CompanyId ?? 0;
            var userId = SessionManager.UserId ?? 0;
            var customFilterSearchNavigationDetails = CustomFilterService.GetCustomFilterNavigationFilters(companyId, userId);
            if (customFilterSearchNavigationDetails.HasItem())
            {
                var response = Mapper.Map<ICollection<CustomFilterSearchNavigation>, ICollection<CustomFilterSearchNavigationViewModel>>(customFilterSearchNavigationDetails);
                return Json(response, ContentType.ApplicationJson, Encoding.UTF8, JsonRequestBehavior.AllowGet);
            }
            return Json(null, ContentType.ApplicationJson, Encoding.UTF8, JsonRequestBehavior.AllowGet);
        }

        /// <summary>
        /// Gets the collections.
        /// </summary>
        /// <returns>
        /// Returns collections 
        /// </returns>
        [SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        [HttpGet]
        public JsonResult GetCollectionNavigationFilters()
        {
            var userId = SessionManager.UserId ?? 0;
            var collectionNavigationFilterDetails = DossierManagementServiceProxy.GetCollectionNavigationFilters(userId);
            if (collectionNavigationFilterDetails != null)
            {
                var response = Mapper.Map<ICollection<CollectionNavigationFilterDetail>, ICollection<CollectionNavigationFilterViewModel>>(collectionNavigationFilterDetails);
                return Json(response, ContentType.ApplicationJson, Encoding.UTF8, JsonRequestBehavior.AllowGet);
            }
            return Json(null, ContentType.ApplicationJson, Encoding.UTF8, JsonRequestBehavior.AllowGet);
        }

        /// <summary>
        /// Gets the telephone number.
        /// </summary>
        /// <returns>
        /// Returns the telephone number.
        /// </returns>
        [SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        [HttpPost]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public JsonResult GetTelephoneNumber()
        {
            var userId = SessionManager.UserId ?? 0;
            var response = NpsFeedbackCampaignManager.GetTelephoneNumber(userId);
            return Json(response, ContentType.ApplicationJson, Encoding.UTF8);
        }

        /// <summary>
        /// Gets the type of the usage.
        /// </summary>
        /// <returns>
        /// Returns usage type.
        /// </returns>
        [SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public JsonResult GetUsageType()
        {
            var userId = SessionManager.UserId ?? 0;
            var response = NpsFeedbackCampaignManager.GetUsageType(userId);
            return Json(response, ContentType.ApplicationJson, Encoding.UTF8, JsonRequestBehavior.AllowGet);
        }

        /// <summary>
        /// Opens the wetten document open preference.
        /// </summary>
        /// <returns>
        /// Returns Action result
        /// </returns>        
        [SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Wetten")]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public ActionResult OpenWettenDocumentOpenPreference()
        {
            var model = new SaveWettenDocumentOpenPreferenceViewModel { DocumentOpenPreference = UserPreferencesServiceProxy.GetWettenDocumentOpenPreference(SessionManager.UserId ?? 0) ?? DocumentOpenPreferenceType.InView };
            model.DocumentOpenPreferences.AddRange(GetDocumentOpenPreferences());
            return PartialView(PartialViewPath.OpenWettenDocumentOpenPreference, model);
        }

        /// <summary>
        /// Saves the user preference to open wetten document.
        /// </summary>
        /// <param name="documentOpenPreferenceViewModel">The save wetten document open preference view model.</param>
        /// <returns>
        /// Returns response of save user preference to open wetten document
        /// </returns>
        [SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Wetten")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SaveUserPreferenceToOpenWettenDocument(SaveWettenDocumentOpenPreferenceViewModel documentOpenPreferenceViewModel)
        {
            var isSuccess = false;
            if (documentOpenPreferenceViewModel != null && !string.IsNullOrWhiteSpace(documentOpenPreferenceViewModel.DocumentOpenPreference))
            {
                var documentOpenPreference = new DocumentOpenPreferenceRequest
                {
                    UserId = SessionManager.UserId ?? 0,
                    Preference = documentOpenPreferenceViewModel.DocumentOpenPreference
                };
                var response = UserPreferencesServiceProxy.UpdateWettenDocumentOpenPreference(documentOpenPreference);
                if (string.Equals(ResponseStatus.Success, response, StringComparison.OrdinalIgnoreCase))
                {
                    SessionManager.IsWettenDocumentOpenPreferenceSet = true;
                    documentOpenPreferenceViewModel.FrontEndActionMessageViewModel = new FrontEndActionMessageViewModel { Message = TextResources.WettenDocumentOpenPreferenceSaveSuccessMessage, MessageType = MessageType.Success };
                    isSuccess = true;
                }
            }

            if (!isSuccess)
            {
                if (documentOpenPreferenceViewModel == null) documentOpenPreferenceViewModel = new SaveWettenDocumentOpenPreferenceViewModel();
                documentOpenPreferenceViewModel.FrontEndActionMessageViewModel = new FrontEndActionMessageViewModel { Message = TextResources.InvalidRequestMessage, MessageType = MessageType.Warning };
            }
            documentOpenPreferenceViewModel.DocumentOpenPreferences.Clear();
            documentOpenPreferenceViewModel.DocumentOpenPreferences.AddRange(GetDocumentOpenPreferences());
            return PartialView(PartialViewPath.OpenWettenDocumentOpenPreference, documentOpenPreferenceViewModel);
        }

        /// <summary>
        /// Set the wetten document open preference.
        /// </summary>
        /// <returns>
        /// Returns response of update wetter document preference for user.
        /// </returns>
        [SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Wetten")]
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        public ActionResult SetWettenDocumentOpenPreference()
        {
            UserPreferencesServiceProxy.SetWettenDocumentOpenPreference(SessionManager.UserId ?? 0);
            SessionManager.IsWettenDocumentOpenPreferenceSet = true;
            return Json(true, ContentType.ApplicationJson, Encoding.UTF8);
        }

        /// <summary>
        /// Loads the query assistant.
        /// </summary>
        /// <returns>
        /// Returns Query assistant data.
        /// </returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public JsonResult LoadQueryAssistant()
        {
            QueryAssistantViewModel queryAssistantModel = null;
            if (!string.IsNullOrWhiteSpace(SessionManager.QueryAssistantSearchSessionId))
            {
                var queryAssistantSearch = SessionManager.QueryAssistantSearch;
                if (queryAssistantSearch != null)
                {
                    queryAssistantModel = new QueryAssistantViewModel { Query = queryAssistantSearch.Query, SearchDescription = queryAssistantSearch.SearchDescription };
                    queryAssistantModel.QueryTerms.AddRange(SearchTextProcessor.GetQueryTerms(queryAssistantSearch.Query));
                    queryAssistantModel.LawAreas.AddRange(queryAssistantSearch.LawAreas);
                }
            }
            return Json(queryAssistantModel, ContentType.ApplicationJson, Encoding.UTF8);
        }

        /// <summary>
        /// Save the query assistant search.
        /// </summary>
        /// <param name="queryAssistantViewModel">The query assistant view model.</param>
        /// <returns>
        /// Returns status of save information.
        /// </returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        public JsonResult SaveQueryAssistantSearch(QueryAssistantViewModel queryAssistantViewModel)
        {
            if (queryAssistantViewModel != null && !string.IsNullOrWhiteSpace(queryAssistantViewModel.Query))
            {
                if (queryAssistantViewModel.DeletedQueryTerms != null && queryAssistantViewModel.DeletedQueryTerms.Count > 0)
                {
                    queryAssistantViewModel.Query = SearchTextProcessor.RemovePhrases(queryAssistantViewModel.Query, queryAssistantViewModel.DeletedQueryTerms);
                }
                SaveQueryAssistantSearchSession(queryAssistantViewModel.SearchDescription, queryAssistantViewModel.Query, queryAssistantViewModel.LawAreas, false);
            }
            return Json(true, ContentType.ApplicationJson, Encoding.UTF8);
        }

        /// <summary>
        /// Resets the query assistant.
        /// </summary>
        [SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic")]
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        public void ResetQueryAssistant()
        {
            SessionManager.QueryAssistantSearch = null;
            SessionManager.QueryAssistantSearchSessionId = null;
            TempData[GeneralTempDataKeyName.AutoOpenQueryAssistant] = true;
        }

        /// <summary>
        /// Gets the query assistant suggestions.
        /// </summary>
        /// <param name="searchDescription">The search description.</param>
        /// <returns>
        /// Returns query assistant suggestions
        /// </returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        public JsonResult GetQueryAssistantSuggestions(string searchDescription)
        {
            QueryAssistantViewModel queryAssistantModel = null;
            var message = string.Empty;
            if (!string.IsNullOrWhiteSpace(searchDescription))
            {
                searchDescription = CommonFunction.RemoveUnsafeCharacters(searchDescription).RemoveASCIIControlCharacters();
                if (searchDescription.Length <= QueryAssistantSearchSetting.MaxAllowedCharacters)
                {
                    var response = TextSearchService.GetQueryFromQueryAssistant(new QueryAssistantRequest { Text = searchDescription, UserId = SessionManager.UserId ?? 0 });
                    if (response != null && !string.IsNullOrWhiteSpace(response.Query))
                    {
                        SessionManager.QueryAssistantSearchSessionId = response.SessionId;
                        queryAssistantModel = new QueryAssistantViewModel { Query = response.Query };
                        queryAssistantModel.QueryTerms.AddRange(SearchTextProcessor.GetQueryTerms(response.Query));
                        queryAssistantModel.LawAreas.AddRange(response.LawAreas);
                        SaveQueryAssistantSearchSession(searchDescription, response.Query, response.LawAreas, false);
                    }
                    else
                    {
                        message = TextResources.QueryAssistantNoTermDerivedMessage;
                    }
                }
                else
                {
                    message = string.Format(CultureInfo.InvariantCulture, TextResources.ExceededMaxAllowedCharactersMessage, QueryAssistantSearchSetting.MaxAllowedCharacters);
                }
            }
            else
            {
                message = TextResources.QueryAssistantAddYourStoryMessage;
            }
            if (TempData.ContainsKey(GeneralTempDataKeyName.AutoOpenQueryAssistant))
            {
                TempData[GeneralTempDataKeyName.AutoOpenQueryAssistant] = false;
            }   
            return Json(new { Message = message, Data = queryAssistantModel }, ContentType.ApplicationJson, Encoding.UTF8);
        }

        /// <summary>
        /// Reconstructs the boolean query.
        /// </summary>
        /// <param name="query">The query.</param>
        /// <param name="addKeyword">The add keyword.</param>
        /// <param name="removeKeywords">The remove keywords.</param>
        /// <returns>
        /// Returns new boolean query
        /// </returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public JsonResult ReconstructBooleanQuery(string query, string addKeyword, ICollection<string> removeKeywords)
        {
            var validationMessage = string.Empty;
            var reconstructedQuery = CommonFunction.RemoveUnsafeCharacters(query).RemoveASCIIControlCharacters();
            if (removeKeywords != null && removeKeywords.Count > 0)
            {
                reconstructedQuery = SearchTextProcessor.RemovePhrases(reconstructedQuery, removeKeywords);
            }
            if (!string.IsNullOrWhiteSpace(addKeyword))
            {
                var newKeyword = CommonFunction.RemoveUnsafeCharacters(addKeyword).RemoveASCIIControlCharacters();
                var newGeneratedQuery = SearchTextProcessor.AddPhrase(reconstructedQuery, newKeyword);
                if (newGeneratedQuery.Length > QueryAssistantSearchSetting.MaxAllowedCharacters)
                {
                    validationMessage = string.Format(CultureInfo.InvariantCulture, TextResources.ExceededMaxAllowedCharactersMessage, QueryAssistantSearchSetting.MaxAllowedCharacters);
                }
                else
                {
                    reconstructedQuery = newGeneratedQuery;
                }
            }
            return Json(new { Query = reconstructedQuery.Trim(), QueryTerms = SearchTextProcessor.GetQueryTerms(reconstructedQuery), Message = validationMessage }, ContentType.ApplicationJson, Encoding.UTF8);
        }

        /// <summary>
        /// Validates the boolean query.
        /// </summary>
        /// <param name="query">The query.</param>
        /// <returns>
        /// Returns result of validation of boolean query.
        /// </returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public JsonResult ValidateBooleanQuery(string query)
        {
            var newFilters = new List<string>();
            var validationMessage = string.Empty;
            if (!string.IsNullOrWhiteSpace(query))
            {
                if (query.Length <= QueryAssistantSearchSetting.MaxAllowedCharacters)
                {
                    query = CommonFunction.RemoveUnsafeCharacters(query).RemoveASCIIControlCharacters();
                    if (SearchTextValidator.ValidateQuerySyntax(query))
                    {
                        var filters = SearchTextProcessor.GetQueryTerms(query);
                        if (filters.Count > 0)
                        {
                            newFilters.AddRange(filters);
                        }
                    }
                    else
                    {
                        validationMessage = TextResources.SearchResultBooleanWildcardIncorrectSyntax;
                    }
                }
                else
                {
                    validationMessage = string.Format(CultureInfo.InvariantCulture, TextResources.ExceededMaxAllowedCharactersMessage, QueryAssistantSearchSetting.MaxAllowedCharacters);
                }
            }
            return Json(new { IsValid = string.IsNullOrWhiteSpace(validationMessage), Message = validationMessage, NewFilters = newFilters }, ContentType.ApplicationJson, Encoding.UTF8);
        }

        /// <summary>
        /// Performs the query assistant search.
        /// </summary>
        /// <param name="queryAssistantViewModel">The query assistant view model.</param>
        /// <returns>
        /// Returns response for query assistant search
        /// </returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        public JsonResult PerformQueryAssistantSearch(QueryAssistantViewModel queryAssistantViewModel)
        {
            var validationMessage = TextResources.InvalidRequestMessage;
            if (queryAssistantViewModel != null && !string.IsNullOrWhiteSpace(SessionManager.QueryAssistantSearchSessionId))
            {
                if (queryAssistantViewModel.DeletedQueryTerms != null && queryAssistantViewModel.DeletedQueryTerms.Count > 0)
                {
                    queryAssistantViewModel.Query = SearchTextProcessor.RemovePhrases(queryAssistantViewModel.Query, queryAssistantViewModel.DeletedQueryTerms);
                }
                validationMessage = ValidateQueryAssistantSearch(queryAssistantViewModel);
                if (string.IsNullOrWhiteSpace(validationMessage))
                {
                    SaveQueryAssistantSearchSession(queryAssistantViewModel.SearchDescription, queryAssistantViewModel.Query, queryAssistantViewModel.LawAreas, true);
                    return Json(new { IsValid = true, RedirectUrl = $"{Url.Content("~/search")}?st={Core.General.WebConstants.SearchType.QueryAssistantSearch}" }, ContentType.ApplicationJson, Encoding.UTF8);
                }
            }
            return Json(new { IsValid = false, Message = validationMessage }, ContentType.ApplicationJson, Encoding.UTF8);
        }

        #endregion

        #region Methods

        /// <summary>
        /// Logs the multiple view selection.
        /// </summary>
        /// <param name="multipleViewOption">The multiple view option.</param>
        private void LogMultipleViewSelection(string multipleViewOption)
        {
            var logRequest = new AppUsageLogRequest
            {
                UserId = SessionManager.UserId ?? 0,
                CompanyId = SessionManager.CompanyId ?? 0,
                EventId = string.Equals(multipleViewOption, MultiviewType.Regular, StringComparison.OrdinalIgnoreCase) ? EventType.RegularViewSelected : EventType.LargeViewSelected,
                LanguageCode = CultureManager.GetCurrentUiCultureCode()
            };
            LoggingService.LogAppUsageEvent(logRequest);
        }

        /// <summary>
        /// Performs the search.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="searchResultViewModel">The search result view model.</param>
        private void PerformSearch(SearchRequestViewModel request, SearchResultViewModel searchResultViewModel)
        {
            var showTransactionInformation = IsShowTransactionInformation(request);
            var searchRequest = new LI.Model.BusinessModel.SearchV2.SearchRequest
            {
                StartOffset = request.StartOffset,
                Sort = request.Sort,
                SearchText = CommonFunction.RemoveUnsafeCharacters(request.SearchText ?? string.Empty).ReplaceNewLine(" ").RemoveASCIIControlCharacters(),
                UserId = SessionManager.UserId ?? 0,
                SearchType = SearchHelper.GetValidSearchType(request.SearchType),
                AdvanceSearch = string.Equals(request.SearchType, Core.General.WebConstants.SearchType.ComprehensiveSearch, StringComparison.OrdinalIgnoreCase) ? GetAdvanceSearchRequestData(request) : null,
                SearchOption = new SearchOption
                {
                    IncludeSearchTypeInUrl = true,
                    IsInternalContentSearch = string.Equals(request.SearchType, Core.General.WebConstants.SearchType.InternalContents, StringComparison.OrdinalIgnoreCase),
                    IsLibraryCatalogSearch = string.Equals(request.SearchType, Core.General.WebConstants.SearchType.LibraryCatalog, StringComparison.OrdinalIgnoreCase),
                    ShowSnippet = !string.IsNullOrWhiteSpace(SessionManager.MultiviewOptionPreference) && string.Equals(SessionManager.MultiviewOptionPreference, MultiviewType.Large, StringComparison.OrdinalIgnoreCase),
                    PreventGrouping = request.DisableGrouping,
                    PreventNavigation = IsLibraryCatalogSearch(request) && string.Equals(request.SearchBy, SearchByOption.BookCode, StringComparison.OrdinalIgnoreCase),
                    IsLibraryCatalogBorrowerSearch = IsLibraryCatalogSearch(request) && string.Equals(request.SearchBy, SearchByOption.Borrower, StringComparison.OrdinalIgnoreCase),
                    IsTitleSearch = IsTitleSearch(request),
                },
                SearchLogging = new SearchLogging
                {
                    SearchAction = request.SearchAction,
                    InitiatedFrom = request.InitiatedFrom,
                    PersonalHomeWidget = request.PersonalHomeWidget
                },
                ShowTransactionInformation = showTransactionInformation
            };
            if (string.Equals(searchRequest.SearchType, LI.Core.Common.Constants.SearchType.Basic, StringComparison.OrdinalIgnoreCase) || string.Equals(searchRequest.SearchType, LI.Core.Common.Constants.SearchType.Comprehensive, StringComparison.OrdinalIgnoreCase))
            {
                searchRequest.SearchRequestId = !string.IsNullOrWhiteSpace(request.SearchRequestId) ? request.SearchRequestId : Guid.NewGuid().ToString();
            }

            SetQueryAssistantSearch(searchRequest);
            SetLibraryCatalogFilters(request, searchRequest);
            SetSimilarCaseSearch(request, searchRequest);
            searchRequest.Filters.AddRange(request.Filters);
            searchRequest.ExcludedFilters.AddRange(request.ExcludedFilters);
            searchRequest.Sources.AddRange(request.Sources);
            SetParliamentHistoryInformation(request, searchRequest);
            searchResultViewModel.IsShowMultiviewOptions = !string.IsNullOrWhiteSpace(request.SearchText) && !string.Equals(Highlight.AllDocumentSearchText, request.SearchText, StringComparison.Ordinal);
            searchResultViewModel.ShowJelTextSuggestions = IsShowJelTextSuggestions(request);
            SpellcheckResult suggestions = null;
            TransactionInformation spellcheckTransactions = null;
            Parallel.Invoke(
                () =>
                {
                    try
                    {
                        searchResultViewModel.SearchResponse = string.Equals(searchRequest.SearchType, LI.Core.Common.Constants.SearchType.ParliamentHistory, StringComparison.OrdinalIgnoreCase) ? SpecialFeatureSearchServiceProxy.Execute(searchRequest) : TextSearchService.Execute(searchRequest);
                        searchResultViewModel.ShowTransactionInformation = showTransactionInformation;
                    }
                    catch (HttpException ex)
                    {
                        var errorId = LoggingManager.AddErrorId(ex);
                        LogException(request.CurrentUrl, ex);
                        searchResultViewModel.IsSuccess = false;
                        searchResultViewModel.ErrorMessage = ex.ToString().Contains("org.apache.lucene.queryparser.classic.ParseException") || ex.ToString().Contains("org.apache.solr.search.SyntaxError")
                            ? ResourceManager.SolrSearchParseErrorMessage + TextResources.ErrorId + ":" + " " + errorId + "<br/>" + TextResources.Timestamp + ":" + " " + CultureManager.GetLongDateTime(DateTime.Now)
                            : ResourceManager.SearchResultErrorDesc + TextResources.ErrorId + ":" + " " + errorId + "<br/>" + TextResources.Timestamp + ":" + " " + CultureManager.GetLongDateTime(DateTime.Now);
                    }
                },
                () =>
                {
                    try
                    {
                        if (AllowSpellcheck(searchRequest))
                        {
                            var timer = Stopwatch.StartNew();
                            suggestions = GetSuggestions(searchRequest.SearchText);
                            timer.Stop();
                            spellcheckTransactions = new TransactionInformation { TransactionType = SearchTransactionType.SpellSuggestion, Duration = timer.ElapsedMilliseconds };
                        }
                    }
                    catch (HttpException ex)
                    {
                        LogException(request.CurrentUrl, ex);
                    }
                });
            if (searchResultViewModel.SearchResponse != null && suggestions != null)
            {
                searchResultViewModel.SearchResponse.SpellSuggestion = suggestions;
            }

            if (searchResultViewModel.SearchResponse != null && spellcheckTransactions != null)
            {
                searchResultViewModel.SearchResponse.Transactions.Add(spellcheckTransactions);
            }
        }

        /// <summary>
        /// Sets the query assistant search.
        /// </summary>
        /// <param name="searchRequest">The search request.</param>
        private static void SetQueryAssistantSearch(LI.Model.BusinessModel.SearchV2.SearchRequest searchRequest)
        {
            var queryAssistantSearchSessionId = SessionManager.QueryAssistantSearchSessionId;
            var queryAssistantSearch = SessionManager.QueryAssistantSearch;
            if (string.Equals(searchRequest.SearchType, LI.Core.Common.Constants.SearchType.QueryAssistantSearch, StringComparison.OrdinalIgnoreCase) && !string.IsNullOrWhiteSpace(queryAssistantSearchSessionId) && queryAssistantSearch != null)
            {
                searchRequest.SearchText = queryAssistantSearch.Query;
                searchRequest.SearchRequestId = queryAssistantSearchSessionId;
                if (queryAssistantSearch.LawAreas != null && queryAssistantSearch.LawAreas.Count > 0)
                {
                    searchRequest.LawAreas.AddRange(queryAssistantSearch.LawAreas);
                }
            }
        }

        /// <summary>
        /// Determines whether to show transaction information.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        ///   <c>true</c> if show transaction information; otherwise, <c>false</c>.
        /// </returns>
        private static bool IsShowTransactionInformation(SearchRequestViewModel request)
        {
            return (string.Equals(request.SearchType, Core.General.WebConstants.SearchType.BasicSearch, StringComparison.OrdinalIgnoreCase) || string.Equals(request.SearchType, Core.General.WebConstants.SearchType.ComprehensiveSearch, StringComparison.OrdinalIgnoreCase)) && UserRoleManagement.IsAccessible(new List<string> { UserRole.LegalIntelligenceAdministrator, UserRole.LegalIntelligenceDeveloper });
        }

        /// <summary>
        /// Sets the library catalog filters.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="searchRequest">The search request.</param>
        private void SetLibraryCatalogFilters(SearchRequestViewModel request, LI.Model.BusinessModel.SearchV2.SearchRequest searchRequest)
        {
            if (searchRequest.SearchType == LI.Core.Common.Constants.SearchType.LibraryCatalogs)
            {
                if (string.Equals(request.CatalogFilter, CatalogFilter.CheckIn, StringComparison.OrdinalIgnoreCase))
                {
                    var checkInDocumentIds = LibraryCatalogServiceProxy.GetCheckInDocumentIds(SessionManager.CompanyId ?? 0, request.IsPublicLibraryCatalogOverviewRequest);
                    if (checkInDocumentIds.HasItem())
                    {
                        request.Filters.Add(SearchIndex.Id + NavigationSeparator.FieldValueSeparator + string.Join(NavigationSeparator.MultipleFilterValueSeparator, checkInDocumentIds));
                    }
                }
                else if (string.Equals(request.CatalogFilter, CatalogFilter.Checkout, StringComparison.OrdinalIgnoreCase))
                {
                    var checkOuDocumentIds = LibraryCatalogServiceProxy.GetCheckoutDocumentIds(SessionManager.CompanyId ?? 0, request.IsPublicLibraryCatalogOverviewRequest);
                    if (checkOuDocumentIds.HasItem())
                    {
                        request.Filters.Add(SearchIndex.Id + NavigationSeparator.FieldValueSeparator + string.Join(NavigationSeparator.MultipleFilterValueSeparator, checkOuDocumentIds));
                    }
                }
            }
        }


        /// <summary>
        /// Sets the parliament history information.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="searchRequest">The search request.</param>
        private static void SetParliamentHistoryInformation(SearchRequestViewModel request, LI.Model.BusinessModel.SearchV2.SearchRequest searchRequest)
        {
            if (string.Equals(searchRequest.SearchType, LI.Core.Common.Constants.SearchType.ParliamentHistory, StringComparison.OrdinalIgnoreCase) && request.SpecialFeatureSearch != null)
            {
                searchRequest.SpecialFeatureSearch = Mapper.Map<SpecialFeatureSearchViewModel, SpecialFeatureSearch>(request.SpecialFeatureSearch);
                searchRequest.RankingSearchText = CommonFunction.RemoveUnsafeCharacters(request.RankingSearchText ?? string.Empty).ReplaceNewLine(" ").RemoveASCIIControlCharacters();
                searchRequest.SearchOption.PreventGrouping = !string.IsNullOrWhiteSpace(searchRequest.SpecialFeatureSearch?.SpecialFeatureName) && string.Equals(searchRequest.SpecialFeatureSearch.SpecialFeatureName, SpecialFeatureLinkType.Ecli, StringComparison.OrdinalIgnoreCase);
            }
        }

        /// <summary>
        /// Logs the exception.
        /// </summary>
        /// <param name="currentUrl">The current URL.</param>
        /// <param name="exception">The exception.</param>
        private void LogException(string currentUrl, Exception exception)
        {
            if (!string.IsNullOrWhiteSpace(currentUrl))
            {
                exception.Data.Add("BaseUrl", currentUrl);
            }

            LogManager.LogException(exception, ControllerContext.HttpContext);
        }

        /// <summary>
        /// Gets the advance search request data.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>Returns advance search request data</returns>
        private static AdvanceSearch GetAdvanceSearchRequestData(SearchRequestViewModel request)
        {
            AdvanceSearch advanceSearch = null;
            if (request?.AdvanceSearch != null)
            {
                advanceSearch = new AdvanceSearch
                {
                    TitleSearchText = CommonFunction.RemoveUnsafeCharacters(request.AdvanceSearch.TitleSearchText ?? string.Empty),
                    AuthorSearchText = CommonFunction.RemoveUnsafeCharacters(request.AdvanceSearch.AuthorSearchText ?? string.Empty),
                    DateFilterField = CommonFunction.RemoveUnsafeCharacters(request.AdvanceSearch.DateFilterField ?? string.Empty),
                    IsBooleanWildcardSearch = request.AdvanceSearch.IsBooleanWildcardSearch
                };
                if (!string.IsNullOrWhiteSpace(advanceSearch.DateFilterField))
                {
                    advanceSearch.DateFilterStartValue = IsValidDate(request.AdvanceSearch.DateFilterStartValue) ? (DateTime?)DateTime.ParseExact(request.AdvanceSearch.DateFilterStartValue, DateFormat.InputDateFormat, CultureInfo.InvariantCulture).Date : null;
                    advanceSearch.DateFilterEndValue = IsValidDate(request.AdvanceSearch.DateFilterEndValue) ? (DateTime?)DateTime.ParseExact(request.AdvanceSearch.DateFilterEndValue, DateFormat.InputDateFormat, CultureInfo.InvariantCulture).Date : null;
                }

                if (request.AdvanceSearch.AdvanceFilters.HasItem())
                {
                    var advanceFilters = Mapper.Map<ICollection<AdvanceFilterViewModel>, ICollection<AdvanceFilter>>(request.AdvanceSearch.AdvanceFilters);
                    advanceSearch.AdvanceFilters.AddRange(advanceFilters);
                }
            }

            return advanceSearch;
        }

        /// <summary>
        /// Gets the type of the search.
        /// </summary>
        /// <param name="searchType">Type of the search.</param>
        /// <param name="sources">The sources.</param>
        /// <param name="specialFeatureDocumentId">The special feature document identifier.</param>
        /// <returns>
        /// Returns search type after validation
        /// </returns>
        private static string GetSearchType(string searchType, ICollection<string> sources, string specialFeatureDocumentId)
        {
            if (string.IsNullOrWhiteSpace(searchType) || !ValidSearchTypes.Contains(searchType))
            {
#pragma warning disable IDE0045 // Convert to conditional expression
                if (sources.HasItem())
                {
                    searchType = Core.General.WebConstants.SearchType.SourcesSearch;
                }
                else
                {
                    searchType = !string.IsNullOrWhiteSpace(specialFeatureDocumentId)
                        ? Core.General.WebConstants.SearchType.ParliamentHistorySearch
                        : Core.General.WebConstants.SearchType.BasicSearch;
                }
#pragma warning restore IDE0045 // Convert to conditional expression
            }
            else
            {
                if (string.Equals(searchType, Core.General.WebConstants.SearchType.SourcesSearch, StringComparison.OrdinalIgnoreCase) && sources == null)
                {
                    searchType = Core.General.WebConstants.SearchType.BasicSearch;
                }
                else if (!string.Equals(searchType, Core.General.WebConstants.SearchType.SourcesSearch, StringComparison.OrdinalIgnoreCase) && sources?.Count > 0)
                {
                    searchType = Core.General.WebConstants.SearchType.SourcesSearch;
                }
                else if (!string.Equals(searchType, Core.General.WebConstants.SearchType.ParliamentHistorySearch, StringComparison.OrdinalIgnoreCase) && !string.IsNullOrWhiteSpace(specialFeatureDocumentId))
                {
                    searchType = Core.General.WebConstants.SearchType.ParliamentHistorySearch;
                }
            }

            return searchType;
        }

        /// <summary>
        /// Parses the sorting.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="alertDetails">The alert details.</param>
        private static void ParseSorting(SearchRequest request, AlertDetails alertDetails)
        {
            if (request.AlertId.HasValue && request.AlertId.Value > 0 && !string.Equals(request.ExecutionMode, AwarenessExecutionMode.Edit, StringComparison.OrdinalIgnoreCase) && alertDetails != null)
            {
                request.Sort = alertDetails.SortBy;
                if (string.Equals(alertDetails.SearchType, LI.Core.Common.Constants.SearchType.DocumentBrowserWithBron, StringComparison.OrdinalIgnoreCase))
                {
                    request.Sort = SourceSearchSortOrder.PublicationDateDesc;
                }
                else if (string.Equals(alertDetails.SearchType, LI.Core.Common.Constants.SearchType.ParliamentHistory, StringComparison.OrdinalIgnoreCase))
                {
                    request.Sort = SpecialFeatureSearchSortOrder.Default;
                }
            }
            else if (!string.IsNullOrWhiteSpace(request.ViewId))
            {
                request.Sort = TextSearchSortOrder.PublicationDateAsc;
            }
            else if (string.Equals(request.SearchType, Core.General.WebConstants.SearchType.BasicSearch, StringComparison.OrdinalIgnoreCase) || string.Equals(request.SearchType, Core.General.WebConstants.SearchType.ComprehensiveSearch, StringComparison.OrdinalIgnoreCase) || string.Equals(request.SearchType, Core.General.WebConstants.SearchType.QueryAssistantSearch, StringComparison.OrdinalIgnoreCase))
            {
                var preference = GetSortingPreference();
                var validSorting = new List<string> { TextSearchSortOrder.RelevanceDesc, TextSearchSortOrder.PublicationDateDesc, TextSearchSortOrder.EnactmentDateDesc, TextSearchSortOrder.PublicationDateAsc };
                if (!(!string.IsNullOrWhiteSpace(request.Sort) && validSorting.Contains(request.Sort)))
                {
                    request.Sort = !string.IsNullOrWhiteSpace(preference) ? preference : TextSearchSortOrder.RelevanceDesc;
                }
            }
            else if (string.Equals(request.SearchType, Core.General.WebConstants.SearchType.SourcesSearch, StringComparison.OrdinalIgnoreCase))
            {
                var validSorting = new[] { SourceSearchSortOrder.PublicationDateDesc, SourceSearchSortOrder.EnactmentDateDesc, SourceSearchSortOrder.PublicationDateAsc };
                if (!(!string.IsNullOrWhiteSpace(request.Sort) && validSorting.Contains(request.Sort)))
                {
                    request.Sort = SourceSearchSortOrder.PublicationDateDesc;
                }
            }
            else if (string.Equals(request.SearchType, Core.General.WebConstants.SearchType.ParliamentHistorySearch, StringComparison.OrdinalIgnoreCase))
            {
                request.Sort = SpecialFeatureSearchSortOrder.Default;
            }
            else if (string.IsNullOrWhiteSpace(request.Sort))
            {
                request.Sort = TextSearchSortOrder.RelevanceDesc;
            }
        }

        /// <summary>
        /// Gets the navigation labels.
        /// </summary>
        [SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures")]
        [SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        [NonAction]
        public static ICollection<KeyValuePair<string, string>> GetNavigationLabels()
        {
            return new List<KeyValuePair<string, string>>
            {
                new KeyValuePair<string, string>(SearchIndex.SourceHf, TextResources.Source),
                new KeyValuePair<string, string>(SearchIndex.SourceHfDutchBelgium, TextResources.Source),
                new KeyValuePair<string, string>(SearchIndex.SourceHfFrenchBelgium, TextResources.Source),
                new KeyValuePair<string, string>(SearchIndex.JurisdictionHf, TextResources.Type),
                new KeyValuePair<string, string>(SearchIndex.JurisdictionHfDutchBelgium, TextResources.Type),
                new KeyValuePair<string, string>(SearchIndex.JurisdictionHfFrenchBelgium, TextResources.Type),
                new KeyValuePair<string, string>(SearchIndex.IssuingInstitutionHf, TextResources.Institution),
                new KeyValuePair<string, string>(SearchIndex.IssuingInstitutionHfDutchBelgium, TextResources.Institution),
                new KeyValuePair<string, string>(SearchIndex.IssuingInstitutionHfFrenchBelgium, TextResources.Institution),
                new KeyValuePair<string, string>(CustomNavigations.PublicationYearGroup, TextResources.SearchNavigationGroupPublicationYear),
                new KeyValuePair<string, string>(CustomNavigations.PublicationDateYear, TextResources.SearchNavigationGroupPublicationYear),
                new KeyValuePair<string, string>(SearchIndex.Topic, TextResources.SearchNavigationGroupTopic),
                new KeyValuePair<string, string>(SearchIndex.TopicDutchBelgium, TextResources.SearchNavigationGroupTopic),
                new KeyValuePair<string, string>(SearchIndex.TopicFrenchBelgium, TextResources.SearchNavigationGroupTopic),
                new KeyValuePair<string, string>(SearchIndex.Status, TextResources.Status),
                new KeyValuePair<string, string>(SearchIndex.StatusDutchBelgium, TextResources.Status),
                new KeyValuePair<string, string>(SearchIndex.StatusFrenchBelgium, TextResources.Status),
                new KeyValuePair<string, string>(SearchIndex.CategoriesHf, TextResources.Category),
                new KeyValuePair<string, string>(SearchIndex.CategoriesHfDutchBelgium, TextResources.Category),
                new KeyValuePair<string, string>(SearchIndex.CategoriesHfFrenchBelgium, TextResources.Category),
                new KeyValuePair<string, string>(SearchIndex.LawArea, TextResources.LawArea),
                new KeyValuePair<string, string>(SearchIndex.LawAreaDutchBelgium, TextResources.LawArea),
                new KeyValuePair<string, string>(SearchIndex.LawAreaFrenchBelgium, TextResources.LawArea),
                new KeyValuePair<string, string>(SearchIndex.Annotated, TextResources.Annotated),
                new KeyValuePair<string, string>(SearchIndex.Authors, TextResources.Author),
                new KeyValuePair<string, string>(SearchIndex.Publisher, TextResources.Publisher),
                new KeyValuePair<string, string>(CustomNavigations.DossierTags, TextResources.DossierListTag)
            };
        }

        /// <summary>
        /// Gets the sorting preference.
        /// </summary>
        /// <returns>
        /// Returns sorting preference
        /// </returns>
        private static string GetSortingPreference()
        {
            var preference = string.Empty;
            if (!string.IsNullOrWhiteSpace(SessionManager.SortingPreference))
            {
                switch (SessionManager.SortingPreference.ToUpper(CultureInfo.InvariantCulture))
                {
                    case "SCORE":
                        preference = TextSearchSortOrder.RelevanceDesc;
                        break;
                    case "PUBLICATIONDATE":
                        preference = TextSearchSortOrder.PublicationDateDesc;
                        break;
                    case "ENACTMENTDATE":
                        preference = TextSearchSortOrder.EnactmentDateDesc;
                        break;
                    case "PUBLICATIONDATE ASC":
                        preference = TextSearchSortOrder.PublicationDateAsc;
                        break;
                }
            }

            return preference;
        }

        /// <summary>
        /// Gets the preview view model.
        /// </summary>
        /// <param name="response">The response.</param>
        /// <returns>
        /// Returns Preview view model
        /// </returns>
        [SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic")]
        private PreviewViewModel GetPreviewViewModel(PreviewResponse response)
        {
            var previewViewModel = new PreviewViewModel
            {
                Title = response.Title,
                Summary = response.Summary,
                Metadata = response.Metadata,
                DossierDocumentId = response.DossierDocumentId,
                IsLawBrowserDocument = response.IsLawBrowserDocument,
                PermalinkUrl = response.PermalinkUrl,
                WithoutFallbackUrl = response.WithoutFallbackUrl,
                WithoutHighlightingUrl = response.WithoutHighlightingUrl,
                IsFallbackOn = response.IsFallbackOn,
                IsBook = response.IsBook,
                Url = response.Url,
                Snippets = response.Snippets
            };
            if (!string.IsNullOrWhiteSpace(response.Summary) && response.Summary.Length > ConfigurationParameter.DocumentPreviewSummaryLength1)
            {
                var formattedSummary = StringHelper.CheckMaxLengthAndApplyFormatText(response.Summary, ConfigurationParameter.DocumentPreviewSummaryLength1, false, ConfigurationParameter.IncreaseCharMaxLengthBy);
                if (formattedSummary.Item2)
                {
                    previewViewModel.TruncatedSummary = formattedSummary.Item1;
                    previewViewModel.IsDisplayMoreSummaryLink = true;
                    if (response.Summary.Length > ConfigurationParameter.DocumentPreviewSummaryLength2)
                    {
                        formattedSummary = StringHelper.CheckMaxLengthAndApplyFormatText(response.Summary, ConfigurationParameter.DocumentPreviewSummaryLength2, false, ConfigurationParameter.IncreaseCharMaxLengthBy);
                        previewViewModel.Summary = formattedSummary.Item1;
                    }
                }
            }

            if (response.RelatedDossiers.HasItem())
            {
                previewViewModel.RelatedDossiers = new List<RelatedDossier>();
                foreach (var dossier in response.RelatedDossiers)
                {
                    previewViewModel.RelatedDossiers.Add(new RelatedDossier { Name = dossier.Name, Id = dossier.Id, DocumentAddedDate = dossier.DocumentAddedDate });
                }

                previewViewModel.IsDisplayMoreDossierLink = response.RelatedDossiers.Count > ConfigurationParameter.DossierAndTagDisplayLinkLimit;
            }

            if (response.SpecialFeatureLinks.HasItem())
            {
                previewViewModel.SpecialFeatureLinks.Clear();
                previewViewModel.SpecialFeatureLinks.AddRange(response.SpecialFeatureLinks);
            }

            if (response.Tags.HasItem())
            {
                previewViewModel.Tags = response.Tags;
            }

            if (!SessionManager.UserRoles.Contains(UserRole.LegalIntelligenceDeveloper))
            {
                var item = previewViewModel.Metadata.FirstOrDefault(x => string.Equals(x.Label, PreviewMetadataKey.SearchNumbers, StringComparison.OrdinalIgnoreCase));
                if (item != null)
                {
                    previewViewModel.Metadata.Remove(item);
                }
            }

            return previewViewModel;
        }

        /// <summary>
        /// Sets the advance search criteria.
        /// </summary>
        /// <param name="searchRequestViewModel">The search request view model.</param>
        /// <param name="request">The request.</param>
        private void SetAdvanceSearchCriteria(SearchRequestViewModel searchRequestViewModel, SearchRequest request)
        {
            searchRequestViewModel.AdvanceSearch.TitleSearchText = CommonFunction.RemoveUnsafeCharacters(request.TitleSearchText ?? string.Empty);
            searchRequestViewModel.AdvanceSearch.AuthorSearchText = CommonFunction.RemoveUnsafeCharacters(request.AuthorSearchText ?? string.Empty);
            searchRequestViewModel.AdvanceSearch.DateFilterField = CommonFunction.RemoveUnsafeCharacters(request.DateFilterField ?? string.Empty);
            searchRequestViewModel.AdvanceSearch.DateFilterStartValue = !string.IsNullOrWhiteSpace(searchRequestViewModel.AdvanceSearch.DateFilterField) && IsValidDate(request.DateFilterStartValue) ? request.DateFilterStartValue : string.Empty;
            searchRequestViewModel.AdvanceSearch.DateFilterEndValue = !string.IsNullOrWhiteSpace(searchRequestViewModel.AdvanceSearch.DateFilterField) && IsValidDate(request.DateFilterEndValue) ? request.DateFilterEndValue : string.Empty;
            searchRequestViewModel.AdvanceSearch.IsBooleanWildcardSearch = request.IsBooleanWildcardSearch;
            if (TempData.ContainsKey(GeneralTempDataKeyName.AdvanceFilters))
            {
                searchRequestViewModel.AdvanceSearch.AdvanceFilters.AddRange((ICollection<AdvanceFilterViewModel>)TempData[GeneralTempDataKeyName.AdvanceFilters]);
            }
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
        /// Validates the search request.
        /// </summary>
        /// <param name="searchRequestViewModel">The search request view model.</param>
        /// <returns>
        /// Returns validation message if fail otherwise empty string.
        /// </returns>
        private static string ValidateSearchRequest(SearchRequestViewModel searchRequestViewModel)
        {
            var validationMessage = string.Empty;
            if (!string.IsNullOrWhiteSpace(searchRequestViewModel.AdvanceSearch.TitleSearchText))
            {
                validationMessage = searchRequestViewModel.AdvanceSearch.IsBooleanWildcardSearch ? SearchValidations.ValidateBooleanWildcardSearchText(searchRequestViewModel.AdvanceSearch.TitleSearchText) : SearchValidations.ValidateTitleSearchText(searchRequestViewModel.AdvanceSearch.TitleSearchText);
            }
            if (string.IsNullOrWhiteSpace(validationMessage) && !string.IsNullOrWhiteSpace(searchRequestViewModel.AdvanceSearch.AuthorSearchText) && searchRequestViewModel.AdvanceSearch.AuthorSearchText.Length <= 1)
            {
                validationMessage = TextResources.ComprehensiveSearchInvalidAuthorText;
            }
            if (string.IsNullOrWhiteSpace(validationMessage) && searchRequestViewModel.AdvanceSearch.IsBooleanWildcardSearch && !string.IsNullOrWhiteSpace(searchRequestViewModel.SearchText))
            {
                validationMessage = SearchValidations.ValidateBooleanWildcardSearchText(searchRequestViewModel.SearchText);
            }
            if (string.IsNullOrWhiteSpace(validationMessage) && !string.IsNullOrWhiteSpace(searchRequestViewModel.AdvanceSearch.DateFilterField))
            {
                validationMessage = SearchValidations.ValidateComprehensiveSearchDate(searchRequestViewModel.AdvanceSearch.DateFilterField, searchRequestViewModel.AdvanceSearch.DateFilterStartValue, searchRequestViewModel.AdvanceSearch.DateFilterEndValue);
            }
            return validationMessage;
        }

        /// <summary>
        /// Gets the suggestions.
        /// </summary>
        /// <param name="searchText">The search text.</param>
        /// <returns>
        /// Returns spellcheck result
        /// </returns>
        private SpellcheckResult GetSuggestions(string searchText)
        {
            var suggestion = TextSearchService.GetSuggestions(searchText);
            if (suggestion != null)
            {
                suggestion.DisplayText = suggestion.DisplayText.Replace(SpellcheckHighlight.StartTag, "<strong>").Replace(SpellcheckHighlight.EndTag, "</strong>");
            }

            return suggestion;
        }

        /// <summary>
        /// Allows the spellcheck.
        /// </summary>
        /// <param name="searchRequest">The search request.</param>
        /// <returns>
        /// Returns true if spellcheck allowed otherwise false
        /// </returns>
        private static bool AllowSpellcheck(LI.Model.BusinessModel.SearchV2.SearchRequest searchRequest)
        {
            return !string.IsNullOrWhiteSpace(searchRequest.SearchText) && !string.Equals(searchRequest.SearchText, "*", StringComparison.OrdinalIgnoreCase) && searchRequest.StartOffset == 0 && !searchRequest.Filters.HasItem() && (string.Equals(searchRequest.SearchType, LI.Core.Common.Constants.SearchType.Basic, StringComparison.OrdinalIgnoreCase) || string.Equals(searchRequest.SearchType, LI.Core.Common.Constants.SearchType.Comprehensive, StringComparison.OrdinalIgnoreCase));
        }

        /// <summary>
        /// Determines whether the specified request is from comprehensive search.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns true if request is from comprehensive search else false 
        /// </returns>
        private bool IsComprehensiveSearch(SearchRequest request)
        {
            return !string.IsNullOrWhiteSpace(request.TitleSearchText) || !string.IsNullOrWhiteSpace(request.AuthorSearchText) ||
                   request.IsBooleanWildcardSearch ||
                   !string.IsNullOrWhiteSpace(request.DateFilterField) || (TempData.ContainsKey(GeneralTempDataKeyName.AdvanceFilters) && ((ICollection<AdvanceFilterViewModel>)TempData[GeneralTempDataKeyName.AdvanceFilters]).Count > 0);
        }

        /// <summary>
        /// Executes the alert.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns search response
        /// </returns>
        private SearchResponse ExecuteAlert(SearchRequestViewModel request)
        {
            var searchRequest = new LI.Model.BusinessModel.SearchV2.SearchRequest
            {
                Sort = request.Sort,
                UserId = SessionManager.UserId ?? 0,
                AlertSearch = new AlertSearch
                {
                    AlertId = request.AlertId ?? 0,
                    Days = request.Days,
                    ExecutionMode = request.ExecutionMode,
                    IsCallFromPhp = string.Equals(request.InitiatedFrom, RequestInitiator.PersonalHomepage, StringComparison.OrdinalIgnoreCase)
                },
                StartOffset = request.StartOffset,
                SearchOption = new SearchOption
                {
                    IncludeSearchTypeInUrl = true
                },
                SearchLogging = new SearchLogging
                {
                    SearchAction = request.SearchAction
                }
            };
            searchRequest.Filters.AddRange(request.Filters);
            if (searchRequest.AlertSearch.IsCallFromPhp)
            {
                searchRequest.AlertSearch.LastSearchDate = request.LastSearchDate;
            }

            return TextSearchService.ExecuteAlert(searchRequest);
        }

        /// <summary>
        /// Gets the alert details.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        /// <param name="searchRequestViewModel">The search request view model.</param>
        private void GetAlertDetails(int alertId, SearchRequestViewModel searchRequestViewModel)
        {
            var alertInformation = AlertService.GetDetails(alertId, SessionManager.UserId ?? 0);
            if (alertInformation != null)
            {
                searchRequestViewModel.SearchText = alertInformation.SearchText;
                searchRequestViewModel.Sort = !string.IsNullOrWhiteSpace(alertInformation.SortBy) ? alertInformation.SortBy : searchRequestViewModel.Sort;
                searchRequestViewModel.SearchType = SearchHelper.GetSearchTypeAbbreviation(alertInformation.SearchType);
                searchRequestViewModel.AlertDetail = new AlertDetail
                {
                    Name = alertInformation.Name,
                    SearchType = SearchHelper.GetResourceTextForSearchType(alertInformation.SearchType),
                    Note = alertInformation.Note
                };
                foreach (var filter in alertInformation.FilterQueriesItem)
                {
                    if (searchRequestViewModel.Filters.Contains(filter))
                    {
                        continue;
                    }

                    searchRequestViewModel.Filters.Add(filter);
                }

                foreach (var excludeFilter in alertInformation.ExcludedFilterQueries)
                {
                    if (searchRequestViewModel.ExcludedFilters.Contains(excludeFilter))
                    {
                        continue;
                    }

                    searchRequestViewModel.ExcludedFilters.Add(excludeFilter);
                }
            }
        }

        /// <summary>
        /// Parses the alert detail.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="searchResultViewModel">The search result view model.</param>
        private static void ParseAlertDetail(SearchRequestViewModel request, SearchResultViewModel searchResultViewModel)
        {
            if (searchResultViewModel.SearchResponse?.AlertDetail != null)
            {
                if (!string.IsNullOrWhiteSpace(searchResultViewModel.SearchResponse.AlertDetail?.SearchType))
                {
                    if (!string.IsNullOrWhiteSpace(request?.ViewId))
                    {
                        searchResultViewModel.SearchResponse.AlertDetail.ExecutionSearchType = SearchHelper.GetSearchTypeAbbreviation(searchResultViewModel.SearchResponse.AlertDetail.SearchType);
                    }

                    searchResultViewModel.SearchResponse.AlertDetail.SearchType = SearchHelper.GetResourceTextForSearchType(searchResultViewModel.SearchResponse.AlertDetail.SearchType);
                }

                if (searchResultViewModel.SearchResponse.AlertDetail.IsSiteChanged.HasValue && searchResultViewModel.SearchResponse.AlertDetail.IsSiteChanged.Value)
                {
                    searchResultViewModel.ValidationMessage = TextResources.SearchResultsReplayAlertSiteChanged;
                }

                if (searchResultViewModel.SearchResponse.AlertDetail.IsAlertCriteriaChanged.HasValue && searchResultViewModel.SearchResponse.AlertDetail.IsAlertCriteriaChanged.Value)
                {
                    searchResultViewModel.ValidationMessage = TextResources.SearchResultsReplayAlertCriteriaChanged;
                }
            }
            else if (request.StartOffset == 0)
            {
                searchResultViewModel.IsSuccess = false;
                searchResultViewModel.ValidationMessage = TextResources.SearchResultsReplayAlertDenied;
            }
        }

        /// <summary>
        /// Replays the alert.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>Returns search response</returns>
        private SearchResponse ReplayAlert(SearchRequestViewModel request)
        {
            var searchRequest = new LI.Model.BusinessModel.SearchV2.SearchRequest
            {
                Sort = request.Sort,
                UserId = SessionManager.UserId ?? 0,
                AlertSearch = new AlertSearch
                {
                    ViewId = request.ViewId
                },
                StartOffset = request.StartOffset,
                SearchOption = new SearchOption
                {
                    IncludeSearchTypeInUrl = true
                },
                SearchLogging = new SearchLogging
                {
                    SearchAction = request.SearchAction
                }
            };
            searchRequest.Filters.AddRange(request.Filters);

            return TextSearchService.ReplayAlert(searchRequest);
        }

        /// <summary>
        /// Adds the unpinned source.
        /// </summary>
        /// <param name="source">The source.</param>
        private void AddUnpinnedSource(string source)
        {
            var addUnpinnedSourceRequest = new AddUnpinnedSourceRequest
            {
                UserId = SessionManager.UserId ?? 0,
                SiteId = SubSiteManager.GetSubSiteId(SubSiteCode),
                Source = source
            };
            HomepageSourceService.AddUnpinnedSource(addUnpinnedSourceRequest);
        }

        /// <summary>
        /// Sets the reference search criteria.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="searchRequestViewModel">The search request view model.</param>
        private void SetReferenceSearchCriteria(SearchRequest request, SearchRequestViewModel searchRequestViewModel)
        {
            SetSpecialFeatureSearchCriteria(request, searchRequestViewModel);
            if (!string.IsNullOrWhiteSpace(request.BackUrl))
            {
                var backUrl = OpenRedirectValidator.ParseUrl(Request, request.BackUrl);
                searchRequestViewModel.BackUrl = CommonFunction.RemoveUnsafeCharacters(backUrl);
            }
        }

        /// <summary>
        /// Sets the cross reference search criteria.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="searchRequestViewModel">The search request view model.</param>
        private static void SetSpecialFeatureSearchCriteria(SearchRequest request, SearchRequestViewModel searchRequestViewModel)
        {
            if (string.Equals(request.SearchType, Core.General.WebConstants.SearchType.ParliamentHistorySearch, StringComparison.OrdinalIgnoreCase))
            {
                searchRequestViewModel.SpecialFeatureSearch = new SpecialFeatureSearchViewModel
                {
                    DocumentId = CommonFunction.RemoveUnsafeCharacters(request.SpecialFeatureDocumentId),
                    SpecialFeatureName = CommonFunction.RemoveUnsafeCharacters(request.SpecialFeatureName)
                };
                searchRequestViewModel.RankingSearchText = CommonFunction.RemoveUnsafeCharacters(request.RankingSearchText ?? string.Empty).ReplaceNewLine(" ").RemoveASCIIControlCharacters();
            }
        }

        /// <summary>
        /// Determines whether is authorized search for specified search type.
        /// </summary>
        /// <param name="searchType">Type of the search.</param>
        /// <returns>
        ///   <c>true</c> if is authorized search for specified search type; otherwise, <c>false</c>.
        /// </returns>
        private static bool IsAuthorizedSearch(string searchType)
        {
            var isAuthorizedAccess = true;
            if (!string.IsNullOrWhiteSpace(searchType))
            {
                if (string.Equals(searchType, Core.General.WebConstants.SearchType.InternalContents, StringComparison.OrdinalIgnoreCase) && !UserRoleManagement.IsAccessible(new List<string> { UserRole.InternalContentAdministrator }))
                {
                    isAuthorizedAccess = false;
                }
                else if (string.Equals(searchType, Core.General.WebConstants.SearchType.LibraryCatalog, StringComparison.OrdinalIgnoreCase) && !UserRoleManagement.IsAccessible(new List<string> { UserRole.LibraryCatalogAdministrator }))
                {
                    isAuthorizedAccess = false;
                }
                else if (string.Equals(searchType, Core.General.WebConstants.SearchType.QueryAssistantSearch, StringComparison.OrdinalIgnoreCase))
                {
                    var queryAssistantSearch = SessionManager.QueryAssistantSearch;
                    if (string.IsNullOrWhiteSpace(SessionManager.QueryAssistantSearchSessionId) || queryAssistantSearch == null || string.IsNullOrWhiteSpace(queryAssistantSearch.Query))
                    {
                        isAuthorizedAccess = false;
                    }
                }
            }

            return isAuthorizedAccess;
        }

        /// <summary>
        /// Sets the type of the search.
        /// </summary>
        /// <param name="request">The request.</param>
        private void SetSearchType(SearchRequest request)
        {
#pragma warning disable IDE0045 // Convert to conditional expression
            if (IsComprehensiveSearch(request))
            {
                request.SearchType = Core.General.WebConstants.SearchType.ComprehensiveSearch;
            }
            else if (string.IsNullOrWhiteSpace(request.ViewId) && !request.AlertId.HasValue)
            {
                request.SearchType = GetSearchType(request.SearchType, request.Sources, request.SpecialFeatureDocumentId);
            }
            else
            {
                request.SearchType = string.Empty;
            }
#pragma warning restore IDE0045 // Convert to conditional expression
        }

        /// <summary>
        /// Sets the advance filters.
        /// </summary>
        /// <param name="advanceFilters">The advance filters.</param>
        private void SetAdvanceFilters(ICollection<AdvanceFilterViewModel> advanceFilters)
        {
            if (advanceFilters != null && advanceFilters.Any() && advanceFilters.All(af => af != null))
            {
                TempData[GeneralTempDataKeyName.AdvanceFilters] = advanceFilters;
            }
        }

        /// <summary>
        /// Processes the search request.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="searchResultViewModel">The search result view model.</param>
        private void ProcessSearchRequest(SearchRequestViewModel request, SearchResultViewModel searchResultViewModel)
        {
            if (string.Equals(request.SearchType, Core.General.WebConstants.SearchType.LibraryCatalog) || string.Equals(request.SearchType, Core.General.WebConstants.SearchType.InternalContents))
            {
                request.SearchBy = SearchByOption.IsValid(request.SearchBy) ? request.SearchBy.ToUpper(CultureInfo.InvariantCulture) : null;
            }

            if (string.Equals(request.SearchType, Core.General.WebConstants.SearchType.BasicSearch, StringComparison.OrdinalIgnoreCase) || string.Equals(request.SearchType, Core.General.WebConstants.SearchType.ComprehensiveSearch, StringComparison.OrdinalIgnoreCase))
            {
                searchResultViewModel.ValidationMessage = ValidateSearchRequest(request);
                searchResultViewModel.IsSuccess = string.IsNullOrWhiteSpace(searchResultViewModel.ValidationMessage);
                SetExpandGroupSearchParameters(request, searchResultViewModel);
            }
            else if (string.Equals(request.SearchType, Core.General.WebConstants.SearchType.QueryAssistantSearch, StringComparison.OrdinalIgnoreCase))
            {
                if (string.IsNullOrWhiteSpace(SessionManager.QueryAssistantSearchSessionId) || SessionManager.QueryAssistantSearch == null)
                {
                    searchResultViewModel.ValidationMessage = TextResources.InvalidRequestMessage;
                    searchResultViewModel.IsSuccess = false;
                }
                else
                {
                    SetExpandGroupSearchParameters(request, searchResultViewModel);
                }
            }
            else if (!string.IsNullOrWhiteSpace(request.SearchText) && IsLibraryCatalogSearch(request) && string.Equals(request.SearchBy, SearchByOption.BookCode, StringComparison.OrdinalIgnoreCase))
            {
                var catalogDocumentIds = LibraryCatalogServiceProxy.GetLibraryCatalogDocumentIds(request.SearchText, SessionManager.CompanyId ?? 0);
                if (catalogDocumentIds.HasItem())
                {
                    request.SearchText = string.Empty;
                    request.Filters.Add(SearchIndex.Id + NavigationSeparator.FieldValueSeparator + string.Join(NavigationSeparator.MultipleFilterValueSeparator, catalogDocumentIds));
                }
                else
                {
                    searchResultViewModel.IsSuccess = false;
                }
            }
        }

        /// <summary>
        /// Sets the expand group search parameters.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="searchResultViewModel">The search result view model.</param>
        private static void SetExpandGroupSearchParameters(SearchRequestViewModel request, SearchResultViewModel searchResultViewModel)
        {
            if ((!SearchTextValidator.IsAllSearchText(request.SearchText) || string.Equals(request.SearchType, Core.General.WebConstants.SearchType.QueryAssistantSearch, StringComparison.OrdinalIgnoreCase)) && request.Filters != null && request.IsNewSearch)
            {
                var group = request.Filters.FirstOrDefault(DocumentGroupHelper.IsGroupFilter);
                if (!string.IsNullOrWhiteSpace(group))
                {
                    var groupData = DocumentGroupHelper.ParseGroupValue(DocumentGroupHelper.GetGroup(group));
                    if (string.Equals(groupData.Item1, DocumentGroupType.Book, StringComparison.OrdinalIgnoreCase))
                    {
                        searchResultViewModel.ShowExpandBookGroupWarning = true;
                    }
                    else if (string.Equals(groupData.Item1, DocumentGroupType.Ecli, StringComparison.OrdinalIgnoreCase))
                    {
                        searchResultViewModel.ShowExpandEcliGroupWarning = true;
                    }
                }
            }
        }

        /// <summary>
        /// Determines whether it is library catalog search request.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        ///   <c>true</c> if it is library catalog search request; otherwise, <c>false</c>.
        /// </returns>
        private static bool IsLibraryCatalogSearch(SearchRequestViewModel request)
        {
            return string.Equals(request.SearchType, Core.General.WebConstants.SearchType.LibraryCatalog, StringComparison.OrdinalIgnoreCase) && SessionManager.UserRoles.Contains(UserRole.LibraryCatalogAdministrator);
        }

        /// <summary>
        /// Determines whether it is shows jel text suggestions for the specified request.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// <c>true</c> if it shows jel text suggestions for the specified request; otherwise, <c>false</c>.
        /// </returns>
        private bool IsShowJelTextSuggestions(SearchRequestViewModel request)
        {
            if ((string.Equals(request.SearchType, Core.General.WebConstants.SearchType.BasicSearch, StringComparison.OrdinalIgnoreCase) || string.Equals(request.SearchType, Core.General.WebConstants.SearchType.ComprehensiveSearch, StringComparison.OrdinalIgnoreCase)) && !string.IsNullOrWhiteSpace(request.SearchText) && !string.Equals(Highlight.AllDocumentSearchText, request.SearchText, StringComparison.Ordinal))
            {
                var dictionaries = TextSearchService.GetJelDictionaries(SessionManager.UserId ?? 0);
                return dictionaries != null && dictionaries.Count > 0;
            }

            return false;
        }

        /// <summary>
        /// Logs the document preview button click.
        /// </summary>
        /// <param name="documentId">The document identifier.</param>
        /// <param name="searchText">The search text.</param>
        private void LogDocumentPreviewButtonClick(string documentId, string searchText)
        {
            if (!string.IsNullOrWhiteSpace(documentId))
            {
                var logRequest = new AppUsageLogRequest
                {
                    DocumentId = documentId,
                    UserId = SessionManager.UserId ?? 0,
                    CompanyId = SessionManager.CompanyId ?? 0,
                    EventId = EventType.DocumentPreviewButtonClick,
                    LanguageCode = UiCultureCode
                };
                if (!string.IsNullOrWhiteSpace(searchText))
                {
                    logRequest.SearchText = searchText;
                }

                LoggingService.LogAppUsageEvent(logRequest);
            }
        }

        /// <summary>
        /// Determines whether is title search.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        ///   <c>true</c> if is title search; otherwise, <c>false</c>.
        /// </returns>
        private static bool IsTitleSearch(SearchRequestViewModel request)
        {
            return (IsLibraryCatalogSearch(request) || string.Equals(request.SearchType, Core.General.WebConstants.SearchType.InternalContents, StringComparison.OrdinalIgnoreCase)) && string.Equals(request.SearchBy, SearchByOption.Title, StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>
        /// Gets the document open preferences.
        /// </summary>
        /// <returns>
        /// Returns Dictionary
        /// </returns>
        private static Dictionary<string, string> GetDocumentOpenPreferences()
        {
            return new Dictionary<string, string>
            {
                { DocumentOpenPreferenceType.LegalIntelligence, TextResources.WettenDocumentOpenPreferenceLI },
                { DocumentOpenPreferenceType.InView, CommonFunction.IsEnableInViewLabelChangeFeature() ? TextResources.WettenDocumentOpenPreferenceInView : TextResources.WettenDocumentOpenPreferenceNavigator },
                { DocumentOpenPreferenceType.Source, TextResources.WettenDocumentOpenPreferenceSource }
            };
        }

        /// <summary>
        /// Checks the user has set wetten document open preference.
        /// </summary>        
        private void CheckUserHasSetWettenDocumentOpenPreference()
        {
            if (!SessionManager.IsWettenDocumentOpenPreferenceSet.HasValue && CommonFunction.IsEnableLawDocumentOpenPreference())
            {
                SessionManager.IsWettenDocumentOpenPreferenceSet = UserPreferencesServiceProxy.IsWettenDocumentOpenPreferenceSet(SessionManager.UserId ?? 0);
            }
        }

        /// <summary>
        /// Validates the query assistant search.
        /// </summary>
        /// <param name="queryAssistantViewModel">The query assistant view model.</param>
        /// <returns>
        /// Returns validation message
        /// </returns>
        private static string ValidateQueryAssistantSearch(QueryAssistantViewModel queryAssistantViewModel)
        {
            var message = string.Empty;
            if (string.IsNullOrWhiteSpace(queryAssistantViewModel.SearchDescription))
            {
                message = TextResources.QueryAssistantAddYourStoryMessage;
            }
            else if (string.IsNullOrWhiteSpace(queryAssistantViewModel.Query))
            {
                message = TextResources.QueryAssistantRequiredBooleanQueryMessage;
            }
            else if (queryAssistantViewModel.SearchDescription.Length > QueryAssistantSearchSetting.MaxAllowedCharacters || queryAssistantViewModel.Query.Length > QueryAssistantSearchSetting.MaxAllowedCharacters)
            {
                message = string.Format(CultureInfo.InvariantCulture, TextResources.ExceededMaxAllowedCharactersMessage, QueryAssistantSearchSetting.MaxAllowedCharacters);
            }
            else if (!SearchTextValidator.ValidateQuerySyntax(queryAssistantViewModel.Query))
            {
                message = TextResources.SearchResultBooleanWildcardIncorrectSyntax;
            }
            return message;
        }

        /// <summary>
        /// Saves the query assistant search session.
        /// </summary>
        /// <param name="searchDescription">The search description.</param>
        /// <param name="booleanQuery">The boolean query.</param>
        /// <param name="lawAreas">The law areas.</param>
        /// <param name="logChange">if set to <c>true</c> log change.</param>
        private void SaveQueryAssistantSearchSession(string searchDescription, string booleanQuery, ICollection<string> lawAreas, bool logChange)
        {
            var queryAssistantSearch = new QueryAssistantSearch
            {
                Query = CommonFunction.RemoveUnsafeCharacters(booleanQuery).RemoveASCIIControlCharacters(),
                SearchDescription = CommonFunction.RemoveUnsafeCharacters(searchDescription).RemoveASCIIControlCharacters()
            };
            if (lawAreas != null && lawAreas.Count > 0)
            {
                queryAssistantSearch.LawAreas.AddRange(lawAreas.Select(x => CommonFunction.RemoveUnsafeCharacters(x).RemoveASCIIControlCharacters()).ToList());
            }
            if (logChange)
            {
                LogQueryAssistantSearchChange(SessionManager.QueryAssistantSearch, queryAssistantSearch);
            }
            SessionManager.QueryAssistantSearch = queryAssistantSearch;
        }

        /// <summary>
        /// Sets the query assistant search text.
        /// </summary>
        /// <param name="searchRequestViewModel">The search request view model.</param>
        private void SetQueryAssistantSearchText(SearchRequestViewModel searchRequestViewModel)
        {
            if (string.Equals(searchRequestViewModel.SearchType, Core.General.WebConstants.SearchType.QueryAssistantSearch, StringComparison.OrdinalIgnoreCase) && !string.IsNullOrWhiteSpace(SessionManager.QueryAssistantSearchSessionId))
            {
                var queryAssistantSearch = SessionManager.QueryAssistantSearch;
                if (queryAssistantSearch != null && !string.IsNullOrWhiteSpace(queryAssistantSearch.Query))
                {
                    searchRequestViewModel.QueryAssistantSearchText = CommonFunction.RemoveUnsafeCharacters(queryAssistantSearch.Query ?? string.Empty).ReplaceNewLine(" ").RemoveASCIIControlCharacters();
                }
            }
            if (TempData.ContainsKey(GeneralTempDataKeyName.AutoOpenQueryAssistant))
            {
                searchRequestViewModel.AutoOpenQueryAssistant = (bool)TempData[GeneralTempDataKeyName.AutoOpenQueryAssistant];
            }
        }

        /// <summary>
        /// Logs the query assistant search change.
        /// </summary>
        /// <param name="oldQueryAssistantSearch">The old query assistant search.</param>
        /// <param name="newQueryAssistantSearch">The new query assistant search.</param>
        private void LogQueryAssistantSearchChange(QueryAssistantSearch oldQueryAssistantSearch, QueryAssistantSearch newQueryAssistantSearch)
        {
            if (oldQueryAssistantSearch != null && newQueryAssistantSearch != null)
            {
                var hasChange = false;
                var request = new AppUsageLogRequest
                {
                    UserId = SessionManager.UserId ?? 0,
                    CompanyId = SessionManager.CompanyId ?? 0,
                    EventId = EventType.QueryAssistantModifyApiOutput,
                    LanguageCode = UiCultureCode,
                    SearchSessionId = SessionManager.QueryAssistantSearchSessionId,
                    Query = oldQueryAssistantSearch.Query
                };
                request.LawAreas.AddRange(oldQueryAssistantSearch.LawAreas);
                if (!string.Equals(oldQueryAssistantSearch.Query, newQueryAssistantSearch.Query, StringComparison.Ordinal))
                {
                    request.ModifiedQuery = newQueryAssistantSearch.Query;
                    hasChange = true;
                }
                if (oldQueryAssistantSearch.LawAreas.Count != newQueryAssistantSearch.LawAreas.Count)
                {
                    request.ModifiedLawAreas.AddRange(newQueryAssistantSearch.LawAreas);
                    hasChange = true;
                }
                if (hasChange)
                {
                    LoggingService.LogAppUsageEvent(request);
                }
            }
        }

        /// <summary>
        /// Sets the similar case search view model.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="searchRequestViewModel">The search request view model.</param>
        private void SetSimilarCaseSearchViewModel(SearchRequest request, SearchRequestViewModel searchRequestViewModel)
        {
            if (!string.IsNullOrWhiteSpace(request.ParallelPrecedentsDocumentId) && CommonFunction.IsEnableEnhancedJurisprudenceViewerFeature())
            {
                searchRequestViewModel.SimilarCaseSearch = new SimilarCaseSearchViewModel
                {
                    SourceDocumentId = CommonFunction.RemoveUnsafeCharacters(request.ParallelPrecedentsDocumentId ?? string.Empty),
                    SearchSessionId = !string.IsNullOrWhiteSpace(request.ParallelPrecedentsSearchSessionId) ? CommonFunction.RemoveUnsafeCharacters(request.ParallelPrecedentsSearchSessionId) : Guid.NewGuid().ToString()
                };
                if (TempData.ContainsKey(GeneralTempDataKeyName.SimilarDocumentChunkIds))
                {
                    searchRequestViewModel.SimilarCaseSearch.ChunkIds.AddRange((ICollection<string>)TempData[GeneralTempDataKeyName.SimilarDocumentChunkIds]);
                }
            }
        }

        /// <summary>
        /// Sets the similar case search.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="searchRequest">The search request.</param>
        private static void SetSimilarCaseSearch(SearchRequestViewModel request, LI.Model.BusinessModel.SearchV2.SearchRequest searchRequest)
        {
            if (request.SimilarCaseSearch != null && !string.IsNullOrWhiteSpace(request.SimilarCaseSearch.SourceDocumentId) && CommonFunction.IsEnableEnhancedJurisprudenceViewerFeature())
            {
                searchRequest.SimilarCaseSearch = new SimilarCaseSearch { SourceDocumentId = request.SimilarCaseSearch.SourceDocumentId };
                searchRequest.SimilarCaseSearch.ChunkIds.AddRange(request.SimilarCaseSearch.ChunkIds);
                searchRequest.SearchRequestId = !string.IsNullOrWhiteSpace(request.SimilarCaseSearch.SearchSessionId) ? request.SimilarCaseSearch.SearchSessionId : searchRequest.SearchRequestId;
                searchRequest.SearchOption.PreventGrouping = true;
                searchRequest.SearchOption.PreventScenarioSearch = true;
                searchRequest.SearchOption.PreventNavigation = true;
            }
        }

        /// <summary>
        /// Sets the feedback mechanism details.
        /// </summary>
        /// <param name="feedbackCampaignCode">The feedback campaign code.</param>
        /// <param name="request">The request.</param>
        /// <param name="searchRequestViewModel">The search request view model.</param>
        private static void SetFeedbackMechanismDetails(string feedbackCampaignCode, SearchRequest request, SearchRequestViewModel searchRequestViewModel)
        {
            if (!string.IsNullOrWhiteSpace(feedbackCampaignCode))
            {
                searchRequestViewModel.FeedbackCampaignCode = feedbackCampaignCode;
                if (string.Equals(feedbackCampaignCode, FeedbackCampaignCode.QueryAssistant, StringComparison.OrdinalIgnoreCase) || string.Equals(feedbackCampaignCode, FeedbackCampaignCode.ParallelPrecedents, StringComparison.OrdinalIgnoreCase))
                {
                    searchRequestViewModel.TriggeredFrom = feedbackCampaignCode;
                }
                else
                {
                    if (UserRoleManagement.IsAccessible(new List<string> { UserRole.LegalIntelligenceAdministrator }))
                    {
                        searchRequestViewModel.IsTriggeredManually = request.EnableNpsManually;
                        searchRequestViewModel.NpsUsageType = CommonFunction.GetNpsUsageTypeSanitized(request.NpsUsageType);
                        searchRequestViewModel.IsNpsStored = request.IsNpsStored;
                    }                    
                    searchRequestViewModel.TriggeredFrom = NpsTriggerType.Search;
                }
            }
        }

        /// <summary>
        /// Determines whether is valid query assistant driver the specified code.
        /// </summary>
        /// <param name="code">The code.</param>
        /// <returns>
        ///   <c>true</c> if is valid query assistant driver the specified code; otherwise, <c>false</c>.
        /// </returns>
        private static bool IsValidQueryAssistantDriver(string code)
        {
            var validDrivers = new[] { QueryAssistantFeedbackCode.TooSpecific, QueryAssistantFeedbackCode.NotSpecific, QueryAssistantFeedbackCode.ExactlyRight };            
            return validDrivers.Contains(code);
        }

        /// <summary>
        /// Gets the feedback campaign code.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns feedback campaign code.
        /// </returns>
        private static string GetFeedbackCampaignCode(SearchRequest request)
        {
            var feebackCampaignCode = FeedbackCampaignCode.NPS;
            if (!request.EnableNpsManually)
            {
                if (string.Equals(request.SearchType, Core.General.WebConstants.SearchType.QueryAssistantSearch, StringComparison.OrdinalIgnoreCase) && CommonFunction.IsEnableJustiBotFeature())
                {
                    feebackCampaignCode = FeedbackCampaignCode.QueryAssistant;
                }
                else if (!string.IsNullOrWhiteSpace(request.ParallelPrecedentsDocumentId) && CommonFunction.IsEnableEnhancedJurisprudenceViewerFeature())
                {
                    feebackCampaignCode = FeedbackCampaignCode.ParallelPrecedents;
                }
            }
            if (string.Equals(feebackCampaignCode, FeedbackCampaignCode.NPS, StringComparison.OrdinalIgnoreCase))
            {
                CommonFunction.SetUserEligibleForNpsFeedbackCampaign();
            }
            return feebackCampaignCode;
        }

        /// <summary>
        /// Fills the survey drivers.
        /// </summary>
        /// <param name="npsFeedbackViewModel">The NPS feedback view model.</param>
        /// <param name="request">The request.</param>
        /// <param name="campaignDriverMetadata">The campaign driver metadata.</param>
        private static void FillSurveyDrivers(NpsFeedbackViewModel npsFeedbackViewModel, NpsFeedbackRequest request, ICollection<NpsFeedbackCampaignDriverMetadata> campaignDriverMetadata)
        {
            if (string.Equals(npsFeedbackViewModel.FeedbackCampaignCode, FeedbackCampaignCode.QueryAssistant, StringComparison.OrdinalIgnoreCase))
            {
                if (IsValidQueryAssistantDriver(campaignDriverMetadata.ElementAt(0).Code))
                {
                    request.SurveyDrivers.Add(campaignDriverMetadata.First());
                }
            }
            else
            {
                request.SurveyDrivers.AddRange(campaignDriverMetadata);
            }
        }

        #endregion
    }
}