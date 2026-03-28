using AutoMapper;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Core.Text;
using LI.Model.BusinessModel.Awareness;
using LI.Model.BusinessModel.Awareness.SourceSearch;
using LI.Model.BusinessModel.Logging;
using LI.Model.BusinessModel.PersonalHomepage;
using LI.Model.BusinessModel.Search;
using LI.Model.BusinessModel.Search.SourceSearch;
using LI.Model.BusinessModel.SearchV2;
using LI.Model.BusinessModel.Source;
using LI.Model.BusinessModel.User;
using LI.Resources.Localization;
using LI.ServiceProxy.Awareness;
using LI.ServiceProxy.Content;
using LI.ServiceProxy.Extensions;
using LI.ServiceProxy.Ioc;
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
using LI.Web.Core.Resources;
using LI.Web.Infrastructure.Attributes;
using LI.Web.Infrastructure.Results;
using LI.Web.Model;
using LI.Web.ViewModel;
using StructureMap;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Text;
using System.Web;
using System.Web.Mvc;
using System.Web.SessionState;
using SearchType = LI.Core.Common.Constants.SearchType;
using SourcePreviewRequest = LI.Model.BusinessModel.Search.SourceSearch.SourcePreviewRequest;
using SourcePreviewWebRequest = LI.Web.Model.SourcePreviewRequest;
using SourceRequest = LI.Web.Model.SourceRequest;

namespace LI.Web.Controllers.Source
{
    /// <summary>
    /// Sources controller class
    /// </summary>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
    public class SourcesController : BaseController
    {
        #region Member variables

        /// <summary>
        /// The source service proxy
        /// </summary>
        private ISourceServiceProxy _sourceService;

        /// <summary>
        /// The alert service proxy
        /// </summary>
        private IAlertServiceProxy _alertServiceProxy;

        /// <summary>
        /// The user preference service proxy
        /// </summary>
        private IUserPreferencesServiceProxy _userPreferenceServiceProxy;

        /// <summary>
        /// The _homepage source service proxy
        /// </summary>
        private IHomepageSourceServiceProxy _homepageSourceService;

        /// <summary>
        /// The website tour service proxy
        /// </summary>
        private IWebsiteTourServiceProxy _websiteTourServiceProxy;

        /// <summary>
        /// The log manager
        /// </summary>
        private ILoggingManager _logManager;

        /// <summary>
        /// The homepage library catalog service
        /// </summary>
        private IHomepageLibraryCatalogServiceProxy _homepageLibraryCatalogService;

        /// <summary>
        /// The result service proxy
        /// </summary>
        private IResultServiceProxy _resultService;

        /// <summary>
        /// The logging service proxy
        /// </summary>
        private ILoggingServiceProxy _loggingServiceProxy;

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the source service.
        /// </summary>
        /// <value>
        /// The source service.
        /// </value>
        public ISourceServiceProxy SourceService
        {
            get
            {
                return _sourceService ?? (_sourceService = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<ISourceServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode }));
            }
            set { _sourceService = value; }
        }

        /// <summary>
        /// Gets or sets the alert service.
        /// </summary>
        /// <value>
        /// The alert service.
        /// </value>
        public IAlertServiceProxy AlertService
        {
            get
            {
                return _alertServiceProxy ?? (_alertServiceProxy = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IAlertServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode }));
            }
            set { _alertServiceProxy = value; }
        }

        /// <summary>
        /// Gets or sets the user preferences service proxy.
        /// </summary>
        /// <value>
        /// The user preferences service proxy.
        /// </value>
        public IUserPreferencesServiceProxy UserPreferencesServiceProxy
        {
            get
            {
                return _userPreferenceServiceProxy ?? (_userPreferenceServiceProxy = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IUserPreferencesServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode }));
            }
            set { _userPreferenceServiceProxy = value; }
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
                return _homepageSourceService ?? (_homepageSourceService = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IHomepageSourceServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode }));
            }
            set { _homepageSourceService = value; }
        }

        /// <summary>
        /// Gets or sets the website tour service.
        /// </summary>
        /// <value>
        /// The website tour service.
        /// </value>
        public IWebsiteTourServiceProxy WebsiteTourService
        {
            get { return _websiteTourServiceProxy ?? (_websiteTourServiceProxy = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IWebsiteTourServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode })); }
            set { _websiteTourServiceProxy = value; }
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
        /// Gets or sets the homepage library catalog service.
        /// </summary>
        /// <value>
        /// The homepage library catalog service.
        /// </value>
        public IHomepageLibraryCatalogServiceProxy HomepageLibraryCatalogService
        {
            get
            {
                return _homepageLibraryCatalogService ?? (_homepageLibraryCatalogService = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IHomepageLibraryCatalogServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode }));
            }
            set { _homepageLibraryCatalogService = value; }
        }

        /// <summary>
        /// Gets or sets the result service.
        /// </summary>
        /// <value>
        /// The result service.
        /// </value>
        public IResultServiceProxy ResultService
        {
            get
            {
                return _resultService ?? (_resultService = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IResultServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode }));
            }
            set { _resultService = value; }
        }

        /// <summary>
        /// Gets or sets the logging service.
        /// </summary>
        /// <value>
        /// The logging service.
        /// </value>
        public ILoggingServiceProxy LoggingService
        {
            get
            {
                return _loggingServiceProxy ?? (_loggingServiceProxy = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<ILoggingServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode }));
            }
            set { _loggingServiceProxy = value; }
        }

        #endregion

        #region Actions

        /// <summary>
        /// Default method for sources index page
        /// </summary>
        /// <returns>Returns Sources view</returns>
        public ActionResult Index(SourceRequest request)
        {
            var sourceListRequestViewModel = new SourceRequestViewModel();
            if (request != null)
            {
                sourceListRequestViewModel.SearchText = CommonFunction.RemoveUnsafeCharacters(request.SearchText);
                sourceListRequestViewModel.SortBy = GetSortingPreference(CommonFunction.RemoveUnsafeCharacters(request.SortBy), sourceListRequestViewModel.SearchText);
                sourceListRequestViewModel.NavigationFilters = request.NavigationFilters;
                sourceListRequestViewModel.AlertId = request.AlertId;
                sourceListRequestViewModel.IsSourceLogEnable = CommonFunction.IsLogVisitedDocumentAndSource();
                sourceListRequestViewModel.LoggedInUser = SessionManager.UserId ?? 0;
                sourceListRequestViewModel.AlphabeticalFilters.AddRange(request.AlphabeticalFilters);
                sourceListRequestViewModel.ExecutionMode = request.ExecutionMode;
                sourceListRequestViewModel.InitiatedFrom = request.InitiatedFrom;
                sourceListRequestViewModel.LastSearchDate = request.LastSearchDate;
                sourceListRequestViewModel.ViewId = CommonFunction.RemoveUnsafeCharacters(request.ViewId);
                sourceListRequestViewModel.Days = request.Days;
                if (UserRoleManagement.IsAccessible(new List<string> { UserRole.LegalIntelligenceAdministrator }))
                {
                    sourceListRequestViewModel.IsTriggeredManually = request.EnableNpsManually;
                    sourceListRequestViewModel.NpsUsageType = CommonFunction.GetNpsUsageTypeSanitized(request.NpsUsageType);
                    sourceListRequestViewModel.IsNpsStored = request.IsNpsStored;
                }
                SetTourSetting(sourceListRequestViewModel);
                CommonFunction.SetUserEligibleForNpsFeedbackCampaign();
                if (request.AlertId.HasValue)
                {
                    var alertInformation = AlertService.GetDetails(request.AlertId.Value, SessionManager.UserId ?? 0);
                    if (alertInformation != null)
                    {
                        sourceListRequestViewModel.SearchType = alertInformation.SearchType;
                        if (string.Equals(alertInformation.SearchType, SearchType.SourceAndCatalog, StringComparison.OrdinalIgnoreCase))
                        {
                            SetAlertDetails(alertInformation, sourceListRequestViewModel);
                        }
                        else
                        {
                            var requestData = new SourcesByAlertRequest
                            {
                                AlertId = request.AlertId.Value,
                                UserId = SessionManager.UserId ?? 0
                            };
                            var response = AlertService.GetSourcesByAlert(requestData);
                            if (response != null && string.Equals(response.Status, ResponseStatus.Success, StringComparison.OrdinalIgnoreCase))
                            {
                                sourceListRequestViewModel.ContainerSources = response.Sources;
                            }
                            else
                            {
                                return new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
                            }
                        }
                    }
                }
            }
            return View(sourceListRequestViewModel);
        }

        /// <summary>
        /// performs the source search.
        /// </summary>
        /// <param name="sourceRequestViewModel">The source request view model.</param>
        /// <returns>
        /// Returns source search result list
        /// </returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        public JsonResult SearchSource(SourceRequestViewModel sourceRequestViewModel)
        {
            JsonResult searchSourceActionResult = null;
            if (sourceRequestViewModel != null)
            {
                if (!string.IsNullOrWhiteSpace(sourceRequestViewModel.SearchAction) && string.Equals(sourceRequestViewModel.SearchAction, SearchAction.Sorting, StringComparison.OrdinalIgnoreCase))
                {
                    SaveSortingPreference(sourceRequestViewModel.SortBy);
                }
                var sourceListRequest = new SourceListRequest
                {
                    StartOffset = sourceRequestViewModel.StartOffset,
                    SortBy = sourceRequestViewModel.SortBy,
                    SearchText = CommonFunction.RemoveUnsafeCharacters(sourceRequestViewModel.SearchText ?? string.Empty),
                    UserId = SessionManager.UserId ?? 0,
                    AlertId = sourceRequestViewModel.AlertId ?? 0,
                    ExecutionMode = sourceRequestViewModel.ExecutionMode,
                    InitiatedFrom = sourceRequestViewModel.InitiatedFrom,
                    LastSearchDate = sourceRequestViewModel.LastSearchDate,
                    Days = sourceRequestViewModel.Days
                };
                if (sourceRequestViewModel.NavigationFilters != null)
                {
                    sourceListRequest.NavigationFilters.AddRange(sourceRequestViewModel.NavigationFilters);
                }
                if (sourceRequestViewModel.AlphabeticalFilters != null && sourceRequestViewModel.AlphabeticalFilters.Count > 0)
                {
                    sourceListRequest.AlphabeticalFilters.AddRange(sourceRequestViewModel.AlphabeticalFilters);
                }
                sourceListRequest.SearchTextIndex = sourceRequestViewModel.SearchTextIndex;
                sourceListRequest.SearchAction = sourceRequestViewModel.SearchAction;
                if (!string.IsNullOrWhiteSpace(sourceRequestViewModel.ViewId))
                {
                    searchSourceActionResult = SourceAndCatalogAlertReplayResponse(sourceRequestViewModel);
                }
                else
                {
                    try
                    {
                        var sourceListResponse = SourceService.PerformSearch(sourceListRequest);
                        searchSourceActionResult = sourceListResponse != null && string.Equals(sourceListResponse.Status, ResponseStatus.Success, StringComparison.OrdinalIgnoreCase)
                            ? Json(new { success = true, response = sourceListResponse }, ContentType.ApplicationJson, Encoding.UTF8)
                            : Json(new { success = false }, ContentType.ApplicationJson, Encoding.UTF8);
                    }
                    catch (HttpException ex)
                    {
                        var errorId = LoggingManager.AddErrorId(ex);
                        LogManager.LogException(ex, ControllerContext.HttpContext);
                        string searchErrorMessage = ex.ToString().Contains("org.apache.lucene.queryparser.classic.ParseException") || ex.ToString().Contains("org.apache.solr.search.SyntaxError")
                            ? TextResources.SolrSearchParseErrorMessage + "[" + TextResources.ErrorId + "]:" + " " + errorId + " [" + TextResources.Timestamp + "]:" + " " + CultureManager.GetLongDateTime(DateTime.Now)
                            : TextResources.ClientSideApplicationErrorMessage + "[" + TextResources.ErrorId + "]:" + " " + errorId + " [" + TextResources.Timestamp + "]:" + " " + CultureManager.GetLongDateTime(DateTime.Now);
                        searchSourceActionResult = Json(
                            new
                            {
                                success = false,
                                valmessage = "",
                                errorMessage = searchErrorMessage
                            }, ContentType.ApplicationJson, Encoding.UTF8);
                    }
                }
            }
            return searchSourceActionResult;
        }

        /// <summary>
        /// Gets the source preview.
        /// </summary>
        /// <param name="previewRequest">The preview request.</param>
        /// <returns>
        /// Returns Json result
        /// </returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public JsonResult GetSourcePreview(SourcePreviewWebRequest previewRequest)
        {
            JsonResult sourcePreviewActionResult;
            var request = Mapper.Map<SourcePreviewWebRequest, SourcePreviewRequest>(previewRequest);
            request.ShowSnippet = !string.IsNullOrWhiteSpace(SessionManager.MultiviewOptionPreference) && string.Equals(SessionManager.MultiviewOptionPreference, MultiviewType.Regular, StringComparison.OrdinalIgnoreCase);
            request.UserId = SessionManager.UserId ?? 0;
            var previewResponse = SourceService.GetPreview(request);
            if (previewResponse != null)
            {
                var lawAreas = new List<string>();
                var issueNumber = string.Empty;
                var lastAdditionDate = string.Empty;
                var title = string.Empty;
                var features = string.Empty;
                var hierarchyBreadcrumb = string.Empty;
                if (previewResponse.LawAreas != null && previewResponse.LawAreas.Count > 0)
                {
                    lawAreas.AddRange(previewResponse.LawAreas.Select(area => StringHelper.CheckMaxLengthAndApplyFormatText(area, ConfigurationParameter.SourcePreviewLawAreaMaxLength, false, ConfigurationParameter.IncreaseCharMaxLengthBy)).Select(lawAreaFormatedDetails => lawAreaFormatedDetails.Item1));
                }
                if (!string.IsNullOrWhiteSpace(previewResponse.Title))
                {
                    var titleFormattedDetails = StringHelper.CheckMaxLengthAndApplyFormatText(previewResponse.Title, ConfigurationParameter.SourcePreviewTitleMaxLength, false, ConfigurationParameter.IncreaseCharMaxLengthBy);
                    title = titleFormattedDetails.Item1;
                }
                if (!string.IsNullOrWhiteSpace(previewResponse.FormattedIssueNumber) && !string.IsNullOrWhiteSpace(previewResponse.FormattedPublicationDate))
                {
                    issueNumber = previewResponse.FormattedIssueNumber;
                    lastAdditionDate = previewResponse.FormattedPublicationDate;
                }
                if (previewResponse.HierarchyBreadcrumb != null && previewResponse.HierarchyBreadcrumb.Count > 0)
                {
                    hierarchyBreadcrumb = string.Join(" > ", previewResponse.HierarchyBreadcrumb);
                }

                if (previewRequest != null)
                {
                    if (string.Equals(previewRequest.ResultDocumentType, ResultDocumentType.Catalog, StringComparison.OrdinalIgnoreCase))
                    {
                        LogCatalogPreviewButtonClick(previewRequest.DisplayCode, previewRequest.SearchText);
                    }
                    else
                    {
                        LogSourcePreviewButtonClick(previewResponse.Id, previewRequest.SearchText);
                    }
                }

                sourcePreviewActionResult =
                    Json(
                        new
                        {
                            success = true,
                            previewResponse.Id,
                            previewResponse.Publisher,
                            IssueNumber = issueNumber,
                            LastAdditionDate = lastAdditionDate,
                            Title = title,
                            LawAreas = lawAreas,
                            PubSpecFeatures = features,
                            previewResponse.ShowAlertLink,
                            previewResponse.ShowAllResultsLink,
                            PermalinkUrl = WebsiteUrlManager.WebsiteBaseAddress + "PermaLink?sourceId=" + previewResponse.SourceId.ToUrlEncode(),
                            previewResponse.Summary,
                            TotalAvailability = GetAvailabilityText(previewResponse.PublicationStart, previewResponse.PublicationEnd),
                            HierarchyBreadcrumb = hierarchyBreadcrumb,
                            previewResponse.RelatedCollections,
                            DossierLinkDisplayLimit = ConfigurationParameter.DossierAndTagDisplayLinkLimit,
                            previewResponse.IsFallbackOn,
                            previewResponse.IsBook,
                            previewResponse.IsbnIssn,
                            previewResponse.Authors,
                            previewResponse.Snippets
                        });
            }
            else
            {
                sourcePreviewActionResult = Json(Core.Results.LightBoxResult.GetResult(false, false, false), ContentType.ApplicationJson, Encoding.UTF8);
            }
            return sourcePreviewActionResult;
        }

        /// <summary>
        /// Gets the source option.
        /// </summary>
        /// <param name="sourceOptionViewModel">The source option view model.</param>
        /// <returns>
        /// Returns source option result list
        /// </returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public ActionResult GetSourceOption(SourceOptionViewModel sourceOptionViewModel)
        {
            ActionResult sourceOptionResult;
            if (sourceOptionViewModel != null && sourceOptionViewModel.SourceOptionMetadata.Count > 0)
            {
                sourceOptionViewModel.UserId = SessionManager.UserId ?? 0;
                sourceOptionViewModel.CompanyId = SessionManager.CompanyId ?? 0;
                var sourceOptionRequest = Mapper.Map<SourceOptionViewModel, SourceOptionRequest>(sourceOptionViewModel);
                var sourcePreview = SourceService.GetSourceOption(sourceOptionRequest);
                sourceOptionResult = sourcePreview != null ? Json(new
                {
                    success = true,
                    SourcePreview = sourcePreview,
                    PermalinkUrl = WebsiteUrlManager.WebsiteBaseAddress + "PermaLink?sourceId="
                }, ContentType.ApplicationJson, Encoding.UTF8) : Json(new { success = false }, ContentType.ApplicationJson, Encoding.UTF8);
            }
            else
            {
                sourceOptionResult = new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
            }
            return sourceOptionResult;
        }

        /// <summary>
        /// Performs the search on source items.
        /// </summary>
        /// <param name="sources">The sources.</param>
        /// <returns>
        /// Returns Action result
        /// </returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult PerformSearchOnSourceItems(ICollection<string> sources)
        {
            ActionResult sourceItemActionResult;
            if (sources != null)
            {
                var searchUrl = Url.Content(string.Concat("~/search", "?st=")) + Core.General.WebConstants.SearchType.SourcesSearch;
                if (sources.Any() && sources.All(item => item != null))
                {
                    searchUrl += sources.Aggregate(string.Empty, (current, nextSource) => current + "&source=" + nextSource.ToUrlEncode());
                }
                sourceItemActionResult = Json(Core.Results.LightBoxResult.GetResult(true, false, false, Url.Content(searchUrl)), ContentType.ApplicationJson, Encoding.UTF8);
            }
            else
            {
                sourceItemActionResult = Json(Core.Results.LightBoxResult.GetResult(false, false, false), ContentType.ApplicationJson, Encoding.UTF8);
            }
            return sourceItemActionResult;
        }

        /// <summary>
        /// open copy document information light box.
        /// </summary>
        /// <param name="url">The URL.</param>
        /// <param name="reference">The reference.</param>
        /// <returns>copy document information partial view</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1054:UriParametersShouldNotBeStrings", MessageId = "0#")]
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        public ActionResult SourceCopyDocumentInfo(string url, string reference)
        {
            var model = new CopyDocumentInfoViewModel
            {
                DocumentInfo = url,
                Reference = reference
            };
            return PartialView(PartialViewPath.SourceCopyDocumentInfo, model);
        }

        /// <summary>
        /// Loads the selection container.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        /// <returns>
        /// Returns selection container partial view
        /// </returns>
        public ActionResult LoadSelectionContainer(int? alertId)
        {
            var model = new SelectionContainerViewModel { AlertId = alertId };
            return PartialView(PartialViewPath.SelectionContainer, model);
        }

        /// <summary>
        /// Gets the visited source.
        /// </summary>
        /// <param name="sources">The sources.</param>
        /// <returns>
        /// Returns the visited sources
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public JsonResult GetVisitedSourceByUser(ICollection<string> sources)
        {
            ICollection<VisitedSourceResponse> visitedSources = new List<VisitedSourceResponse>();
            if (sources.HasItem())
            {
                var visitedSourceRequest = new VisitedSourceRequest
                {
                    UserId = SessionManager.UserId ?? 0
                };
                visitedSourceRequest.Sources.AddRange(sources);
                visitedSources = SourceService.GetVisitedSourceByUser(visitedSourceRequest);
                return Json(visitedSources, ContentType.ApplicationJson, Encoding.UTF8);
            }
            return Json(visitedSources, ContentType.ApplicationJson, Encoding.UTF8);
        }

        /// <summary>
        /// Loads the remove selected source from homepage.
        /// </summary>
        /// <param name="removeSourceFromHomepage">The remove source from homepage.</param>
        /// <returns>Returns partial view.</returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        public ActionResult LoadRemoveSelectedSourceFromHomepage(RemoveSourceFromHomepage removeSourceFromHomepage)
        {
            if (removeSourceFromHomepage != null && removeSourceFromHomepage.SourceId > 0 && !string.IsNullOrWhiteSpace(removeSourceFromHomepage.Title))
            {
                var removeSourceFromHomepageViewModel = new RemoveSourceFromHomepageViewModel
                {
                    SourceId = removeSourceFromHomepage.SourceId,
                    Title = removeSourceFromHomepage.Title
                };
                return PartialView(PartialViewPath.RemoveSelectedSourceFromHomepage, removeSourceFromHomepageViewModel);
            }
            return new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
        }

        /// <summary>
        /// Loads the add sources on homepage.
        /// </summary>
        /// <param name="titleIds">The title identifiers.</param>
        /// <returns>
        /// Returns Action result
        /// </returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        public ActionResult LoadAddSourcesOnHomepage(ICollection<int> titleIds)
        {
            ActionResult homepageActionResult;
            if (titleIds != null && titleIds.Count > 0)
            {
                var addSourceOnHomepageRequest = new HomepageSourceRequest
                {
                    UserId = SessionManager.UserId ?? 0,
                    TitleIds = titleIds,
                    CompanyId = SessionManager.CompanyId ?? 0,
                    Department = SessionManager.UserDepartment,
                    FunctionArea = SessionManager.UserFunctionArea,
                    IsPinned = true,
                    ModifiedDate = DateTime.Now
                };
                var response = HomepageSourceService.CheckSourcesAddOnHomepage(addSourceOnHomepageRequest);
                if (response != null && string.Equals(response.Status, ResponseStatus.NoAccess))
                {
                    return new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
                }
                if (response != null)
                {
                    var addSelectedSourcesOnHomepageViewModel = new AddSelectedSourceOnHomepageViewModel();
                    addSelectedSourcesOnHomepageViewModel.AlreadyAddedSourceItems.AddRange(response.IsAddSourceOnHomepages.Where(p => string.Equals(p.Status, ResponseStatus.SourceAlreadyExist, StringComparison.OrdinalIgnoreCase)).ToDictionary(p => p.Id, p => p.Name));
                    addSelectedSourcesOnHomepageViewModel.NewSourceItems.AddRange(response.IsAddSourceOnHomepages.Where(p => string.Equals(p.Status, ResponseStatus.Confirm, StringComparison.OrdinalIgnoreCase)).ToDictionary(p => p.Id, p => p.Name));
                    addSelectedSourcesOnHomepageViewModel.Status = response.Status;
                    homepageActionResult = PartialView(PartialViewPath.AddSelectedSourceOnHomepage, addSelectedSourcesOnHomepageViewModel);
                }
                else
                {
                    homepageActionResult = new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
                }
            }
            else
            {
                homepageActionResult = new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
            }
            return homepageActionResult;
        }

        /// <summary>
        /// Adds the selected sources on homepage.
        /// </summary>
        /// <param name="titleIds">The title ids.</param>
        /// <returns>
        /// Returns Action result
        /// </returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult AddSelectedSourcesOnHomepage(ICollection<int> titleIds)
        {
            ActionResult homepageActionResult;
            if (titleIds != null && titleIds.Count > 0)
            {
                var addSourceOnHomepageRequest = new HomepageSourceRequest
                {
                    UserId = SessionManager.UserId ?? 0,
                    TitleIds = titleIds,
                    CompanyId = SessionManager.CompanyId ?? 0,
                    Department = SessionManager.UserDepartment,
                    FunctionArea = SessionManager.UserFunctionArea,
                    IsPinned = true,
                    ModifiedDate = DateTime.Now
                };
                var status = HomepageSourceService.SaveSourceOnHomepage(addSourceOnHomepageRequest);
                if (string.Equals(status, ResponseStatus.Success, StringComparison.OrdinalIgnoreCase))
                {
                    homepageActionResult = Json(Core.Results.LightBoxResult.GetResult(true, false, false), ContentType.ApplicationJson, Encoding.UTF8);
                }
                else if (string.Equals(status, ResponseStatus.InvalidSourceId, StringComparison.OrdinalIgnoreCase))
                {
                    var frontEndActionMessageViewModel = new FrontEndActionMessageViewModel { MessageType = MessageType.Error, Message = TextResources.InvalidSource };
                    homepageActionResult = Json(Core.Results.LightBoxResult.GetResult(false, false, false, frontEndActionMessageViewModel), ContentType.ApplicationJson, Encoding.UTF8);
                }
                else
                {
                    homepageActionResult = new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
                }

            }
            else
            {
                homepageActionResult = Json(Core.Results.LightBoxResult.GetResult(false, false, false), ContentType.ApplicationJson, Encoding.UTF8);
            }
            return homepageActionResult;
        }

        /// <summary>
        /// Removes the selected source from homepage.
        /// </summary>
        /// <param name="removeSourceFromHomepageViewModel">The remove source from homepage view model.</param>
        /// <returns>Returns Action Result.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult RemoveSelectedSourceFromHomepage(RemoveSourceFromHomepageViewModel removeSourceFromHomepageViewModel)
        {
            if (removeSourceFromHomepageViewModel != null && removeSourceFromHomepageViewModel.SourceId > 0)
            {
                var removeSourceFromHomepageRequest = new RemoveSourceFromHomepageRequest
                {
                    UserId = SessionManager.UserId ?? 0,
                    SourceId = removeSourceFromHomepageViewModel.SourceId
                };
                var status = HomepageSourceService.RemoveSelectedSourceFromHomepage(removeSourceFromHomepageRequest);
                if (string.Equals(status, ResponseStatus.Success, StringComparison.OrdinalIgnoreCase))
                {
                    return Json(true, JsonRequestBehavior.AllowGet);
                }
            }
            return new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
        }

        /// <summary>
        /// Loads the remove selected catalog from homepage.
        /// </summary>
        /// <param name="removeCatalogFromHomepage">The remove source from homepage.</param>
        /// <returns>
        /// Returns Action result
        /// </returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        public ActionResult LoadRemoveSelectedCatalogFromHomepage(RemoveCatalogFromHomepage removeCatalogFromHomepage)
        {
            if (removeCatalogFromHomepage != null && !string.IsNullOrWhiteSpace(removeCatalogFromHomepage.DocumentId) && !string.IsNullOrWhiteSpace(removeCatalogFromHomepage.Title))
            {
                var removeCatalogFromHomePageViewModel = new RemoveCatalogFromHomepageViewModel
                {
                    DocumentId = removeCatalogFromHomepage.DocumentId,
                    Title = removeCatalogFromHomepage.Title
                };
                return PartialView(PartialViewPath.RemoveSelectedCatalogFromHomepage, removeCatalogFromHomePageViewModel);
            }
            return new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
        }

        /// <summary>
        /// Loads the add catalog on homepage.
        /// </summary>
        /// <param name="documentId">The document identifier.</param>
        /// <returns>
        /// Returns Action result
        /// </returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        public ActionResult LoadAddCatalogOnHomepage(string documentId)
        {
            ActionResult homepageActionResult = null;
            if (!string.IsNullOrWhiteSpace(documentId))
            {
                var addSourceOnHomepageRequest = new HomepageCatalogRequest
                {
                    UserId = SessionManager.UserId ?? 0,
                    DocumentId = documentId,
                    CompanyId = SessionManager.CompanyId ?? 0,
                    IsPinned = true,
                    ModifiedDate = DateTime.Now,
                    Department = SessionManager.UserDepartment,
                    FunctionArea = SessionManager.UserFunctionArea
                };
                var response = HomepageLibraryCatalogService.CheckCatalogAddOnHomepage(addSourceOnHomepageRequest);
                var addSelectedCatalogOnHomepageViewModel = new AddSelectedCatalogOnHomepageViewModel();
                if (response != null)
                {
                    if (string.Equals(response.Status, ResponseStatus.NoAccess, StringComparison.OrdinalIgnoreCase))
                    {
                        return new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
                    }
                    if (!string.Equals(response.Status, ResponseStatus.MaxLimitReached, StringComparison.OrdinalIgnoreCase))
                    {
                        addSelectedCatalogOnHomepageViewModel.NewCatalogItems.Add(response.IsCatalogAddedOnHomepages.Id, response.IsCatalogAddedOnHomepages.Name);
                    }
                    else
                    {
                        addSelectedCatalogOnHomepageViewModel.Status = response.Status;
                    }
                    homepageActionResult = PartialView(PartialViewPath.AddSelectedCatalogOnHomepage, addSelectedCatalogOnHomepageViewModel);
                }
            }
            else
            {
                homepageActionResult = new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
            }
            return homepageActionResult;
        }

        /// <summary>
        /// Adds the selected catalog on homepage.
        /// </summary>
        /// <param name="documentId">The document identifier.</param>
        /// <returns>
        /// Returns Action result
        /// </returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult AddSelectedCatalogOnHomepage(string documentId)
        {
            ActionResult homepageActionResult;
            if (!string.IsNullOrWhiteSpace(documentId))
            {
                var homepageCatalogRequest = new HomepageCatalogRequest
                {
                    UserId = SessionManager.UserId ?? 0,
                    DocumentId = documentId,
                    CompanyId = SessionManager.CompanyId ?? 0,
                    Department = SessionManager.UserDepartment,
                    FunctionArea = SessionManager.UserFunctionArea,
                    IsPinned = true,
                    ModifiedDate = DateTime.Now
                };
                var status = HomepageLibraryCatalogService.SaveCatalogOnHomepage(homepageCatalogRequest);
                homepageActionResult = string.Equals(status, ResponseStatus.Success, StringComparison.OrdinalIgnoreCase) ? (ActionResult)Json(Core.Results.LightBoxResult.GetResult(true, false, false), ContentType.ApplicationJson, Encoding.UTF8) : new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
            }
            else
            {
                homepageActionResult = Json(Core.Results.LightBoxResult.GetResult(false, false, false), ContentType.ApplicationJson, Encoding.UTF8);
            }
            return homepageActionResult;
        }

        /// <summary>
        /// Removes the selected catalog from homepage.
        /// </summary>
        /// <param name="removeCatalogFromHomepageViewModel">The remove catalog from homepage view model.</param>
        /// <returns>
        /// Returns Action result
        /// </returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult RemoveSelectedCatalogFromHomepage(RemoveCatalogFromHomepageViewModel removeCatalogFromHomepageViewModel)
        {
            if (removeCatalogFromHomepageViewModel != null)
            {
                var removeCatalogFromHomepageRequest = new RemoveCatalogFromHomepageRequest
                {
                    UserId = SessionManager.UserId ?? 0,
                    DocumentId = removeCatalogFromHomepageViewModel.DocumentId
                };
                var status = HomepageLibraryCatalogService.RemoveSelectedCatalogFromHomepage(removeCatalogFromHomepageRequest);
                if (string.Equals(status, ResponseStatus.Success, StringComparison.OrdinalIgnoreCase))
                {
                    return Json(true, JsonRequestBehavior.AllowGet);
                }
            }
            return new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
        }

        /// <summary>
        /// Auto complete source suggestions.
        /// </summary>
        /// <param name="query">The query.</param>
        /// <returns>
        /// Returns list of auto complete source suggestions.
        /// </returns>
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public ActionResult SourceAutoCompleteSuggestions(string query)
        {
            var safeQuery = CommonFunction.RemoveUnsafeCharacters(query);
            var result = new TextSearchAutoCompleteResults
            {
                Query = safeQuery
            };
            if (!string.IsNullOrWhiteSpace(safeQuery))
            {
                var autoCompleteSuggestionRequest = new AutoCompleteSuggestionRequest
                {
                    SearchText = safeQuery,
                    UserId = SessionManager.UserId ?? 0,
                    CompanyId = SessionManager.CompanyId ?? 0,
                    IsSourceRequest = true
                };
                var sourceAutocompleteSuggestions = Mapper.Map<ICollection<AutoCompleteGroup>, ICollection<TextSearchAutoCompleteGroup>>(ResultService.GetTextSearchAutoCompleteSuggestions(autoCompleteSuggestionRequest));
                if (sourceAutocompleteSuggestions?.Count > 0)
                {
                    foreach (var sourceAutocompleteSuggestion in sourceAutocompleteSuggestions)
                    {
                        sourceAutocompleteSuggestion.Label = TextResourceManager.GetResource(string.Format(CultureInfo.InvariantCulture, "Source_AutoComplete_Group_{0}", sourceAutocompleteSuggestion.Name), UiCultureCode);
                    }
                    result.Suggestions.AddRange(sourceAutocompleteSuggestions);
                }
            }
            return new JsonNetActionResult(result);
        }

        /// <summary>
        /// Source and catalog alert replay response.
        /// </summary>
        /// <param name="sourceRequestViewModel">The source request view model.</param>
        /// <returns>Returns source and catalog alert replay response.</returns>
        private JsonResult SourceAndCatalogAlertReplayResponse(SourceRequestViewModel sourceRequestViewModel)
        {
            JsonResult searchSourceActionResult;
            var replayResponse = SourceAndCatalogAlertReplay(sourceRequestViewModel);
            ParseAlertDetail(replayResponse, sourceRequestViewModel);
            searchSourceActionResult = replayResponse != null && string.Equals(replayResponse.Status, ResponseStatus.Success, StringComparison.OrdinalIgnoreCase)
                ? Json(new { success = true, response = replayResponse }, ContentType.ApplicationJson, Encoding.UTF8)
                : Json(new { success = false, response = replayResponse }, ContentType.ApplicationJson, Encoding.UTF8);
            return searchSourceActionResult;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the sorting preference.
        /// </summary>
        /// <param name="sortBy">The sort by.</param>
        /// <param name="searchText">The search text.</param>
        /// <returns>
        /// Returns sorting preference
        /// </returns>
        private static string GetSortingPreference(string sortBy, string searchText)
        {
            var sourceSorting = string.Empty;
            if (!string.IsNullOrWhiteSpace(sortBy))
            {
                sourceSorting = sortBy;
            }
            else if (!string.IsNullOrWhiteSpace(SessionManager.SourcePageSortingPreference))
            {
                sourceSorting = SessionManager.SourcePageSortingPreference;
            }
            if (string.IsNullOrWhiteSpace(searchText) && string.Equals(sourceSorting, SourceSortOrder.RelevanceDesc, StringComparison.OrdinalIgnoreCase))
            {
                sourceSorting = SourceSortOrder.Name;
            }
            return sourceSorting;
        }

        /// <summary>
        /// Save sorting preference.
        /// </summary>
        /// <param name="sortBy">The sort by.</param>
        private void SaveSortingPreference(string sortBy)
        {
            if (string.IsNullOrWhiteSpace(sortBy) || string.Equals(sortBy, SessionManager.SourcePageSortingPreference, StringComparison.OrdinalIgnoreCase)) return;
            var request = new UserPreferenceRequest { UserId = SessionManager.UserId ?? 0, SortingBronnen = sortBy };
            UserPreferencesServiceProxy.SaveSourcePageSortingPreference(request);
            SessionManager.SourcePageSortingPreference = sortBy;
        }

        /// <summary>
        /// Gets the availability text.
        /// </summary>
        /// <param name="publicationStart">The publication start.</param>
        /// <param name="publicationEnd">The publication end.</param>
        /// <returns>
        /// Returns availability text
        /// </returns>
        private static string GetAvailabilityText(string publicationStart, string publicationEnd)
        {
            var availabilityText = string.Empty;
            if (!string.IsNullOrWhiteSpace(publicationStart))
            {
                availabilityText = TextResources.SourcePreviewAccessFrom + " " + publicationStart;
                if (!string.IsNullOrWhiteSpace(publicationEnd))
                {
                    availabilityText = availabilityText + " " + TextResources.SourcePreviewUpToAndIncluding + " " + publicationEnd;
                }
            }
            return availabilityText;
        }

        /// <summary>
        /// Sets the tour setting.
        /// </summary>
        /// <param name="model">The model.</param>
        private void SetTourSetting(SourceRequestViewModel model)
        {
            if (!(SessionManager.IsAutoLaunchSourcesTourCheckDone.HasValue && SessionManager.IsAutoLaunchSourcesTourCheckDone.Value))
            {
                SessionManager.IsAutoLaunchSourcesTourCheckDone = true;
                model.AutoLaunchSourcesTour = WebsiteTourService.IsAutoTriggerTour(SessionManager.UserId ?? 0, WebsiteTourCode.Sources);
            }
        }

        /// <summary>
        /// Sets the alert details.
        /// </summary>
        /// <param name="alertInformation">The alert information.</param>
        /// <param name="searchRequestViewModel">The search request view model.</param>
        private static void SetAlertDetails(AlertDetails alertInformation, SourceRequestViewModel searchRequestViewModel)
        {
            if (alertInformation != null)
            {
                searchRequestViewModel.SearchText = alertInformation.SearchText;
                searchRequestViewModel.SortBy = !string.IsNullOrWhiteSpace(alertInformation.SortBy) ? alertInformation.SortBy : searchRequestViewModel.SortBy;
                searchRequestViewModel.AlertDetail = new AlertDetail
                {
                    Name = alertInformation.Name,
                    SearchType = SearchHelper.GetResourceTextForSearchType(alertInformation.SearchType),
                    Note = alertInformation.Note
                };
                searchRequestViewModel.AlertId = alertInformation.AlertId;
                searchRequestViewModel.NavigationFilters = new List<string>();
                searchRequestViewModel.NavigationFilters.AddRange(alertInformation.FilterQueriesItem);
                searchRequestViewModel.NavigationFilters.AddRange(alertInformation.ExcludedFilterQueries);
            }
        }

        /// <summary>
        /// Sources the and catalog alert replay.
        /// </summary>
        /// <param name="sourceRequestViewModel">The source request view model.</param>
        /// <returns>Returns source and catalog replay response</returns>
        private SourceAndCatalogAlertReplayResponse SourceAndCatalogAlertReplay(SourceRequestViewModel sourceRequestViewModel)
        {
            var sourceAndCatalogAlertReplayRequest = new SourceAndCatalogAlertReplayRequest
            {
                Sort = sourceRequestViewModel.SortBy,
                UserId = SessionManager.UserId ?? 0,
                AlertSearch = new AlertSearch
                {
                    ViewId = sourceRequestViewModel.ViewId
                },
                SearchText = sourceRequestViewModel.SearchText,
                StartOffset = sourceRequestViewModel.StartOffset,
                SearchTextIndex = sourceRequestViewModel.SearchTextIndex,
                SearchOption = new SearchOption
                {
                    IncludeSearchTypeInUrl = true
                }
            };
            sourceAndCatalogAlertReplayRequest.Filters.AddRange(sourceRequestViewModel.NavigationFilters);
            return SourceService.SourceAndCatalogAlertReplay(sourceAndCatalogAlertReplayRequest);
        }

        /// <summary>
        /// Parses the alert detail.
        /// </summary>
        /// <param name="response">The response.</param>
        /// <param name="sourceRequestViewModel">The source request view model.</param>
        private static void ParseAlertDetail(SourceAndCatalogAlertReplayResponse response, SourceRequestViewModel sourceRequestViewModel)
        {
            if (response.AlertDetail != null)
            {
                if (!string.IsNullOrWhiteSpace(response.AlertDetail?.SearchType))
                {
                    response.AlertDetail.ExecutionSearchType = SearchHelper.GetSearchTypeAbbreviation(response.AlertDetail.SearchType);
                    response.AlertDetail.SearchType = SearchHelper.GetResourceTextForSearchType(response.AlertDetail.SearchType);
                }
                if (response.AlertDetail.IsSiteChanged.HasValue && response.AlertDetail.IsSiteChanged.Value)
                {
                    response.ValidationMessage = TextResources.SearchResultsReplayAlertSiteChanged;
                }
                if (response.AlertDetail.IsAlertCriteriaChanged.HasValue && response.AlertDetail.IsAlertCriteriaChanged.Value)
                {
                    response.ValidationMessage = TextResources.SearchResultsReplayAlertCriteriaChanged;
                }
            }
            else if (sourceRequestViewModel.StartOffset == 0 && response.Status == ResponseStatus.NoAccess)
            {
                response.ValidationMessage = TextResources.SearchResultsReplayAlertDenied;
            }
        }

        /// <summary>
        /// Logs the source preview button click.
        /// </summary>
        /// <param name="sourceId">The source identifier.</param>
        /// <param name="searchText">The search text.</param>
        private void LogSourcePreviewButtonClick(int sourceId, string searchText)
        {
            var logRequest = new AppUsageLogRequest
            {
                EventId = EventType.SourcePreviewButtonClick,
                UserId = SessionManager.UserId ?? 0,
                CompanyId = SessionManager.CompanyId ?? 0,
                LanguageCode = UiCultureCode,
                Remarks = "[Source Id]: " + sourceId.ToString(CultureInfo.InvariantCulture)
            };
            if (!string.IsNullOrWhiteSpace(searchText))
            {
                logRequest.SearchText = searchText;
            }

            LoggingService.LogAppUsageEvent(logRequest);
        }

        /// <summary>
        /// Logs the catalog preview button click.
        /// </summary>
        /// <param name="documentId">The document identifier.</param>
        /// <param name="searchText">The search text.</param>
        private void LogCatalogPreviewButtonClick(string documentId, string searchText)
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

        #endregion

    }
}