using LI.Core.Common.Constants;
using LI.Core.Common.RegularExpressions;
using LI.Core.Extensions;
using LI.Core.Text;
using LI.Model.BusinessModel.Awareness;
using LI.Model.BusinessModel.Dossier;
using LI.Model.BusinessModel.Logging;
using LI.Model.BusinessModel.PersonalHomepage;
using LI.Model.BusinessModel.Search;
using LI.Model.BusinessModel.Source;
using LI.Model.BusinessModel.User;
using LI.ServiceProxy.Content;
using LI.ServiceProxy.Extensions;
using LI.ServiceProxy.Ioc;
using LI.ServiceProxy.Logging;
using LI.ServiceProxy.PersonalHomepage;
using LI.ServiceProxy.User;
using LI.Web.Core.Attributes;
using LI.Web.Core.Configuration;
using LI.Web.Core.Controllers;
using LI.Web.Core.Extension;
using LI.Web.Core.General;
using LI.Web.Core.General.WebConstants;
using LI.Web.Core.General.WebEnums;
using LI.Web.Core.Resources;
using LI.Web.Core.Results;
using LI.Web.Infrastructure.Attributes;
using LI.Web.Model;
using LI.Web.ViewModel;
using StructureMap;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using System.Web.Mvc;
using System.Web.SessionState;
using AlertSearchInformation = LI.Core.Common.Constants.AlertSearchInformation;

namespace LI.Web.Controllers.User
{
    /// <summary>
    /// Personal home controller class
    /// </summary>
    [SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
    public class PersonalHomeController : BaseController
    {
        #region Member variables

        /// <summary>
        /// The RSS service proxy
        /// </summary>
        private IRssServiceProxy _rssService;

        /// <summary>
        /// The Awareness service proxy
        /// </summary>
        private IAwarenessServiceProxy _awarenessService;

        /// <summary>
        /// The Dossier service proxy
        /// </summary>
        private IDossierServiceProxy _dossierService;

        /// <summary>
        /// The _homepage source service proxy
        /// </summary>
        private IHomepageSourceServiceProxy _homepageSourceService;

        /// <summary>
        /// The suggestion service proxy
        /// </summary>
        private ISuggestionServiceProxy _suggestionServiceProxy;

        /// <summary>
        /// The Homepage news service proxy
        /// </summary>
        private IHomepageNewsServiceProxy _homepageNewsServiceProxy;

        /// <summary>
        /// The logging service proxy
        /// </summary>
        private ILoggingServiceProxy _loggingServiceProxy;

        /// <summary>
        /// The homepage knowhow service proxy
        /// </summary>
        private IHomepageKnowhowServiceProxy _homepageKnowhowServiceProxy;

        /// <summary>
        /// The user preference service proxy
        /// </summary>
        private IUserPreferencesServiceProxy _userPreferenceServiceProxy;

        /// <summary>
        /// The custom filter widget manager service
        /// </summary>
        private ICustomFilterWidgetManagerServiceProxy _customFilterWidgetManagerService;

        /// <summary>
        /// The homepage widget position service proxy
        /// </summary>
        private IHomepageWidgetPositionServiceProxy _homepageWidgetPositionServiceProxy;

        /// <summary>
        /// The custom link service
        /// </summary>
        private ICustomLinkServiceProxy _customLinkService;

        /// <summary>
        /// The website tour service proxy
        /// </summary>
        private IWebsiteTourServiceProxy _websiteTourServiceProxy;

        /// <summary>
        /// The homepage library catalog service
        /// </summary>
        private IHomepageLibraryCatalogServiceProxy _homepageLibraryCatalogService;

        /// <summary>
        /// The recently opened documents provider service
        /// </summary>
        private IRecentlyOpenedDocumentsProviderServiceProxy _recentlyOpenedDocumentsProviderService;

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the RSS service.
        /// </summary>
        /// <value>
        /// The RSS service.
        /// </value>
        public IRssServiceProxy RssService
        {
            get { return _rssService ?? (_rssService = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IRssServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode })); }
            set { _rssService = value; }
        }

        /// <summary>
        /// Gets or sets the awareness service.
        /// </summary>
        /// <value>
        /// The awareness service.
        /// </value>
        public IAwarenessServiceProxy AwarenessService
        {
            get { return _awarenessService ?? (_awarenessService = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IAwarenessServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode })); }
            set { _awarenessService = value; }
        }

        /// <summary>
        /// Gets or sets the dossier service.
        /// </summary>
        /// <value>
        /// The dossier service.
        /// </value>
        public IDossierServiceProxy DossierService
        {
            get { return _dossierService ?? (_dossierService = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IDossierServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode })); }
            set { _dossierService = value; }
        }

        /// <summary>
        /// Gets or sets the homepage source service.
        /// </summary>
        /// <value>
        /// The homepage source service.
        /// </value>
        public IHomepageSourceServiceProxy HomepageSourceService
        {
            get { return _homepageSourceService ?? (_homepageSourceService = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IHomepageSourceServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode })); }
            set { _homepageSourceService = value; }
        }

        /// <summary>
        /// Gets or sets the suggestion service.
        /// </summary>
        /// <value>
        /// The suggestion service.
        /// </value>
        public ISuggestionServiceProxy SuggestionService
        {
            get { return _suggestionServiceProxy ?? (_suggestionServiceProxy = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<ISuggestionServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode })); }
            set { _suggestionServiceProxy = value; }
        }

        /// <summary>
        /// Gets or sets the news service.
        /// </summary>
        /// <value>
        /// The news service.
        /// </value>
        public IHomepageNewsServiceProxy NewsService
        {
            get { return _homepageNewsServiceProxy ?? (_homepageNewsServiceProxy = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IHomepageNewsServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode })); }
            set { _homepageNewsServiceProxy = value; }
        }

        /// <summary>
        /// Gets or sets the logging service.
        /// </summary>
        /// <value>
        /// The logging service.
        /// </value>
        public ILoggingServiceProxy LoggingService
        {
            get { return _loggingServiceProxy ?? ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<ILoggingServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode }); }
            set { _loggingServiceProxy = value; }
        }

        /// <summary>
        /// Gets or sets the homepage knowhow service proxy.
        /// </summary>
        /// <value>
        /// The homepage knowhow service proxy.
        /// </value>
        public IHomepageKnowhowServiceProxy HomepageKnowhowServiceProxy
        {
            get { return _homepageKnowhowServiceProxy ?? ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IHomepageKnowhowServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode }); }
            set { _homepageKnowhowServiceProxy = value; }
        }

        /// <summary>
        /// Gets or sets the user preferences service proxy.
        /// </summary>
        /// <value>
        /// The user preferences service proxy.
        /// </value>
        public IUserPreferencesServiceProxy UserPreferencesServiceProxy
        {
            get { return _userPreferenceServiceProxy ?? (_userPreferenceServiceProxy = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IUserPreferencesServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode })); }
            set { _userPreferenceServiceProxy = value; }
        }

        /// <summary>
        /// Gets or sets the custom filter widget manager service.
        /// </summary>
        /// <value>
        /// The custom filter widget manager service.
        /// </value>
        public ICustomFilterWidgetManagerServiceProxy CustomFilterWidgetManagerService
        {
            get { return _customFilterWidgetManagerService ?? (_customFilterWidgetManagerService = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<ICustomFilterWidgetManagerServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode })); }
            set { _customFilterWidgetManagerService = value; }
        }

        /// <summary>
        /// Gets or sets the homepage widget position service proxy.
        /// </summary>
        /// <value>
        /// The homepage widget position service proxy.
        /// </value>
        public IHomepageWidgetPositionServiceProxy HomepageWidgetPositionServiceProxy
        {
            get { return _homepageWidgetPositionServiceProxy ?? (_homepageWidgetPositionServiceProxy = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IHomepageWidgetPositionServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode })); }
            set { _homepageWidgetPositionServiceProxy = value; }
        }

        /// <summary>
        /// Gets or sets the custom link service.
        /// </summary>
        /// <value>
        /// The custom link service.
        /// </value>
        public ICustomLinkServiceProxy CustomLinkService
        {
            get { return _customLinkService ?? (_customLinkService = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<ICustomLinkServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode })); }
            set { _customLinkService = value; }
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
        /// Gets or sets the homepage library catalog service.
        /// </summary>
        /// <value>
        /// The homepage library catalog service.
        /// </value>
        public IHomepageLibraryCatalogServiceProxy HomepageLibraryCatalogService
        {
            get { return _homepageLibraryCatalogService ?? (_homepageLibraryCatalogService = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IHomepageLibraryCatalogServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode })); }
            set { _homepageLibraryCatalogService = value; }
        }

        /// <summary>
        /// Gets or sets the homepage library catalog service.
        /// </summary>
        /// <value>
        /// The homepage library catalog service.
        /// </value>
        public IRecentlyOpenedDocumentsProviderServiceProxy RecentlyOpenedDocumentsProviderService
        {
            get { return _recentlyOpenedDocumentsProviderService ?? (_recentlyOpenedDocumentsProviderService = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IRecentlyOpenedDocumentsProviderServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode })); }
            set { _recentlyOpenedDocumentsProviderService = value; }
        }

        #endregion

        #region Actions

        /// <summary>
        /// default method for front end home page
        /// </summary>
        /// <returns>view of front end home page</returns>
        public ActionResult Index()
        {
            var model = new PersonalHomeViewModel();
            SetTourSetting(model);
            model.UserPreferredContent = GetWidgetsOnPhpList();
            model.HomepageWidgetsPosition.AddRange(GetWidgetsPosition());
            ViewBag.ShowCompanyLogo = true;
            return View(model);
        }

        /// <summary>
        /// Gets the RSS feed list.
        /// </summary>
        /// <returns>
        /// Returns Json result
        /// </returns>
        [SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate", Justification = "This is an action method"), ActionSessionState(SessionStateBehavior.ReadOnly)]
        public JsonResult GetRssFeedList()
        {
            JsonResult rssActionResult;
            var response = RssService.GetRssFeed(SessionManager.UserId ?? 0);
            rssActionResult = response != null && response.Count > 0
                ? Json(LightBoxResult.GetResult(true, false, false, response), ContentType.ApplicationJson, Encoding.UTF8, JsonRequestBehavior.AllowGet)
                : Json(LightBoxResult.GetResult(false, false, false), ContentType.ApplicationJson, Encoding.UTF8, JsonRequestBehavior.AllowGet);
            return rssActionResult;
        }

        /// <summary>
        /// Gets the homepage dossiers.
        /// </summary>
        /// <returns>
        /// Returns Json result.
        /// </returns>
        [SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate", Justification = "This is an action method"), ActionSessionState(SessionStateBehavior.ReadOnly)]
        public JsonResult GetHomepageDossiers()
        {
            JsonResult dossierActionResult;
            var response = DossierService.GetHomepageDossiers(SessionManager.UserId ?? 0);
            if (response != null)
            {
                if (response.PinnedDossiers != null && response.PinnedDossiers.Count > 0)
                {
                    GetDossierResponse(response.PinnedDossiers);
                }
                if (response.UnpinnedDossiers != null && response.UnpinnedDossiers.Count > 0)
                {
                    GetDossierResponse(response.UnpinnedDossiers);
                }
                dossierActionResult = Json(LightBoxResult.GetResult(true, false, false, response), ContentType.ApplicationJson, Encoding.UTF8, JsonRequestBehavior.AllowGet);
            }
            else
            {
                dossierActionResult = Json(LightBoxResult.GetResult(false, false, false), ContentType.ApplicationJson, Encoding.UTF8, JsonRequestBehavior.AllowGet);
            }
            return dossierActionResult;
        }

        /// <summary>
        /// Gets the source list for new homepage.
        /// </summary>
        /// <returns>
        /// Returns Json result
        /// </returns>
        [SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate", Justification = "This is an action method"), ActionSessionState(SessionStateBehavior.ReadOnly)]
        public JsonResult GetSourceListForHomepage()
        {
            JsonResult sourceActionResult;
            var requestData = new HomepageSourceListRequest
            {
                UserId = SessionManager.UserId ?? 0,
                SiteId = SubSiteManager.GetSubSiteId(SubSiteCode)
            };
            var response = HomepageSourceService.GetSourcesForHomepage(requestData);
            if (response != null && response.Count > 0)
            {
                var result = new HomepageSourceListResponse();
                result.PinnedSources.AddRange(response.Where(p => p.IsPinned.HasValue && p.IsPinned.Value).ToList());
                result.UnpinnedSources.AddRange(response.Where(p => !p.IsPinned.HasValue || !p.IsPinned.Value).ToList());
                sourceActionResult = Json(LightBoxResult.GetResult(true, false, false, result), ContentType.ApplicationJson, Encoding.UTF8, JsonRequestBehavior.AllowGet);
            }
            else
            {
                sourceActionResult = Json(LightBoxResult.GetResult(false, false, false), ContentType.ApplicationJson, Encoding.UTF8, JsonRequestBehavior.AllowGet);
            }
            return sourceActionResult;
        }

        /// <summary>
        /// Gets the new homepage suggestion list.
        /// </summary>
        /// <returns>
        /// Returns Json result
        /// </returns>
        [SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate", Justification = "This is an action method"), ActionSessionState(SessionStateBehavior.ReadOnly)]
        public JsonResult GetHomepageSuggestionList()
        {
            JsonResult suggestionActionResult;
            var response = SuggestionService.GetHomepageSuggestions(SessionManager.UserId ?? 0);
            suggestionActionResult = response != null && response.Count > 0
                ? Json(new HomepageSuggestionResult { IsSuccess = true, Suggestions = response }, ContentType.ApplicationJson, Encoding.UTF8, JsonRequestBehavior.AllowGet)
                : Json(new HomepageSuggestionResult { IsSuccess = false }, ContentType.ApplicationJson, Encoding.UTF8, JsonRequestBehavior.AllowGet);
            return suggestionActionResult;
        }

        /// <summary>
        /// Gets the source list for new homepage.
        /// </summary>
        /// <returns>
        /// Returns Json result
        /// </returns>
        [SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate", Justification = "This is an action method"), ActionSessionState(SessionStateBehavior.ReadOnly)]
        public JsonResult GetCatalogListForHomepage()
        {
            JsonResult catalogActionResult;
            var request = new HomepageCatalogRequest
            {
                UserId = SessionManager.UserId ?? 0
            };
            var response = HomepageLibraryCatalogService.GetCatalogsForHomepage(request);
            if (response != null && response.Count > 0)
            {
                var pinnedCatalogs = new List<HomepageCatalogResponse>();
                pinnedCatalogs.AddRange(response.Where(p => p.IsPinned).ToList());
                catalogActionResult = Json(LightBoxResult.GetResult(true, false, false, pinnedCatalogs), ContentType.ApplicationJson, Encoding.UTF8, JsonRequestBehavior.AllowGet);
            }
            else
            {
                catalogActionResult = Json(LightBoxResult.GetResult(false, false, false), ContentType.ApplicationJson, Encoding.UTF8, JsonRequestBehavior.AllowGet);
            }
            return catalogActionResult;
        }

        /// <summary>
        /// Gets the news list.
        /// </summary>
        /// <returns>
        /// Returns Json result
        /// </returns>
        [SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate", Justification = "This is an action method"), ActionSessionState(SessionStateBehavior.ReadOnly)]
        public JsonResult GetNewsList()
        {
            return GetNews(false);
        }

        /// <summary>
        /// Gets the company news list.
        /// </summary>
        /// <returns>
        /// Returns Json result
        /// </returns>
        [SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        public JsonResult GetCompanyNewsList()
        {
            return GetNews(true);
        }


        /// <summary>
        /// Gets the recently opened documents.
        /// </summary>
        /// <returns>
        /// Returns recently opened documents.
        /// </returns>
        [SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate", Justification = "This is an action method"), ActionSessionState(SessionStateBehavior.ReadOnly)]
        public JsonResult GetRecentlyOpenedDocuments()
        {
            JsonResult openedDocuments;
            var response = RecentlyOpenedDocumentsProviderService.GetRecentlyOpenedDocuments(SessionManager.UserId ?? 0);
            openedDocuments = response != null && response.Documents.Count > 0
                ? Json(LightBoxResult.GetResult(true, false, false, response), ContentType.ApplicationJson, Encoding.UTF8, JsonRequestBehavior.AllowGet)
                : Json(LightBoxResult.GetResult(false, false, false), ContentType.ApplicationJson, Encoding.UTF8, JsonRequestBehavior.AllowGet);
            return openedDocuments;
        }

        /// <summary>
        /// Gets the news.
        /// </summary>
        /// <param name="isGetNewsForCompanyWidget">if set to true it will returns the company internal news else returns the regular news.</param>
        /// <returns>
        /// Returns Json result
        /// </returns>
        private JsonResult GetNews(bool isGetNewsForCompanyWidget)
        {
            JsonResult newsActionResult;
            ICollection<HomepageNews> response = isGetNewsForCompanyWidget ? NewsService.GetHomepageCompanyNews(SessionManager.UserId ?? 0) : NewsService.GetHomepageNews(SessionManager.UserId ?? 0);
            if (response != null && response.Count > 0)
            {
                foreach (var category in response)
                {
                    category.Category = GetCategoryText(category.Category);
                }
                newsActionResult = Json(LightBoxResult.GetResult(true, false, false, response), ContentType.ApplicationJson, Encoding.UTF8, JsonRequestBehavior.AllowGet);
            }
            else
            {
                newsActionResult = Json(LightBoxResult.GetResult(false, false, false), ContentType.ApplicationJson, Encoding.UTF8, JsonRequestBehavior.AllowGet);
            }
            return newsActionResult;
        }

        /// <summary>
        /// Opens the add RSS Feed lightbox.
        /// </summary>
        /// <returns>add RSS Feed partial view</returns>
        public ActionResult LoadAddRssFeedOnPersonalHomepage()
        {
            var addRssFeedViewModel = new AddRssFeedOnPersonalHomepageViewModel
            {
                RssFeedCount = RssFeedCountOptions
            };
            return PartialView(PartialViewPath.AddRssFeedOnPersonalHomepage, addRssFeedViewModel);
        }

        /// <summary>
        /// Loads the edit RSS feed on personal home page.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>Returns Rss Feed partial view for edit</returns>
        public ActionResult LoadEditRssFeedOnPersonalHomepage(int id)
        {
            if (id > 0)
            {
                var response = RssService.GetRssFeedDetail(SessionManager.UserId ?? 0, id);
                var addRssFeedViewModel = new AddRssFeedOnPersonalHomepageViewModel
                {
                    RssFeedCount = RssFeedCountOptions,
                    Id = id,
                    FeedUrl = response.FeedUrl,
                    FeedCount = response.MaxFeeds,
                    Name = response.Name
                };
                return PartialView(PartialViewPath.AddRssFeedOnPersonalHomepage, addRssFeedViewModel);
            }
            return new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
        }

        /// <summary>
        /// Saves the changes for add RSS feed.
        /// </summary>
        /// <returns>Action Messages respectively.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SaveAddRssFeedOnPersonalHomepage(AddRssFeedOnPersonalHomepageViewModel addRssFeedOnPersonalHomepageViewModel)
        {
            ActionResult rssFeedOnActionResult;
            if (ModelState.IsValid && SessionManager.UserId.HasValue && addRssFeedOnPersonalHomepageViewModel != null)
            {
                var feedUrl = addRssFeedOnPersonalHomepageViewModel.FeedUrl.Replace(" ", "+");
                if (Regex.IsMatch(feedUrl, UrlRegex.Rss, RegexOptions.IgnoreCase, TimeSpan.FromSeconds(60)))
                {
                    var requestData = new HomepageRssFeedRequest
                    {
                        UserId = SessionManager.UserId.Value,
                        FeedUrl = feedUrl,
                        MaxFeed = RssFeedCountOptions.Contains(addRssFeedOnPersonalHomepageViewModel.MaxFeed) ? addRssFeedOnPersonalHomepageViewModel.MaxFeed : RssFeedCountOptions.Select(x => x).FirstOrDefault(),
                        CompanyId = SessionManager.CompanyId ?? 0,
                        Department = SessionManager.UserDepartment,
                        FunctionArea = SessionManager.UserFunctionArea,
                        Id = addRssFeedOnPersonalHomepageViewModel.Id ?? 0,
                        Name = !string.IsNullOrWhiteSpace(addRssFeedOnPersonalHomepageViewModel.Name) ? addRssFeedOnPersonalHomepageViewModel.Name.Trim() : null
                    };
                    var response = RssService.Save(requestData);
                    if (response.IsEqualWithoutCase(ResponseStatus.RssFeedUrlAlreadyExist))
                    {
                        addRssFeedOnPersonalHomepageViewModel.FrontEndActionMessageViewModel = new FrontEndActionMessageViewModel
                        {
                            MessageType = MessageType.Error,
                            Message = TextResources.AddRssFeedUrlAlreadyExistMessage
                        };
                        addRssFeedOnPersonalHomepageViewModel.RssFeedCount = RssFeedCountOptions;
                        rssFeedOnActionResult = PartialView(PartialViewPath.AddRssFeedOnPersonalHomepage, addRssFeedOnPersonalHomepageViewModel);
                    }
                    else if (response.IsEqualWithoutCase(ResponseStatus.InError))
                    {
                        addRssFeedOnPersonalHomepageViewModel.FrontEndActionMessageViewModel = new FrontEndActionMessageViewModel
                        {
                            MessageType = MessageType.Error,
                            Message = TextResources.AddRssFeedInvalidUrl
                        };
                        addRssFeedOnPersonalHomepageViewModel.RssFeedCount = RssFeedCountOptions;
                        rssFeedOnActionResult = PartialView(PartialViewPath.AddRssFeedOnPersonalHomepage, addRssFeedOnPersonalHomepageViewModel);
                    }
                    else if (response.IsEqualWithoutCase(ResponseStatus.RssMaximumLimitReached))
                    {
                        addRssFeedOnPersonalHomepageViewModel.FrontEndActionMessageViewModel = new FrontEndActionMessageViewModel
                        {
                            MessageType = MessageType.Error,
                            Message = TextResources.AddRssFeedMaximumLimitReachedMessage
                        };
                        addRssFeedOnPersonalHomepageViewModel.RssFeedCount = RssFeedCountOptions;
                        rssFeedOnActionResult = PartialView(PartialViewPath.AddRssFeedOnPersonalHomepage, addRssFeedOnPersonalHomepageViewModel);
                    }
                    else
                    {
                        rssFeedOnActionResult = Json(LightBoxResult.GetResult(true, false, true, FrontEndHomepageSection.Rss.ToString()), ContentType.ApplicationJson, Encoding.UTF8);
                    }
                }
                else
                {
                    addRssFeedOnPersonalHomepageViewModel.FrontEndActionMessageViewModel = new FrontEndActionMessageViewModel
                    {
                        MessageType = MessageType.Error,
                        Message = TextResources.AddRssFeedInvalidUrlMessage
                    };
                    addRssFeedOnPersonalHomepageViewModel.RssFeedCount = RssFeedCountOptions;
                    rssFeedOnActionResult = PartialView(PartialViewPath.AddRssFeedOnPersonalHomepage, addRssFeedOnPersonalHomepageViewModel);
                }
            }
            else
            {
                rssFeedOnActionResult = Json(LightBoxResult.GetResult(false, false, false));
            }
            return rssFeedOnActionResult;
        }

        /// <summary>
        /// Saves changes for delete RSS feed.
        /// </summary>
        /// <param name="rssFeedId">The RSS feed identifier.</param>
        /// Returns Action Messages respectively.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SaveDeleteRssFeedOfPersonalHomepage(int rssFeedId)
        {
            var request = new HomepageRssFeedDeleteRequest
            {
                UserId = SessionManager.UserId ?? 0,
                CompanyId = SessionManager.CompanyId ?? 0,
                Department = SessionManager.UserDepartment,
                FunctionArea = SessionManager.UserFunctionArea,
                HomepageRssFeedId = rssFeedId
            };

            var status = RssService.Delete(request);
            return string.Equals(status, ResponseStatus.Success, StringComparison.OrdinalIgnoreCase)
                ? Json(new { success = true })
                : (ActionResult)new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
        }

        /// <summary>
        /// Adds the dossier on home page.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="subDossierId">The sub dossier identifier.</param>
        /// <returns>
        /// Returns Action Messages respectively.
        /// </returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult AddDossierOnHomepage(long dossierId, long? subDossierId)
        {
            ActionResult dossierActionResult;
            var addDossierOnHomepageRequest = new AddDossierOnHomepageRequest
            {
                UserId = SessionManager.UserId ?? 0,
                CompanyId = SessionManager.CompanyId ?? 0,
                Department = SessionManager.UserDepartment,
                FunctionArea = SessionManager.UserFunctionArea,
                SubDossierDocId = subDossierId,
                IsPinned = true,
                ModifiedDate = DateTime.Now
            };
            addDossierOnHomepageRequest.DossierItems.Add(dossierId);
            var response = DossierService.AddDossierOnHomepage(addDossierOnHomepageRequest);
            if (response.IsEqualWithoutCase(ResponseStatus.MaxLimitReached) && SessionManager.UserId.HasValue)
            {
                var addDossierOnPersonalHomepageViewModel = new AddDossierOnPersonalHomepageViewModel
                {
                    FrontEndActionMessageViewModel = new FrontEndActionMessageViewModel
                    {
                        MessageType = MessageType.Error,
                        Message = TextResources.HomepageMaximumLimitForDossierReachedMessage
                    }
                };
                dossierActionResult = Json(LightBoxResult.GetResult(false, false, false, addDossierOnPersonalHomepageViewModel), ContentType.ApplicationJson, Encoding.UTF8);
            }
            else if (!string.IsNullOrWhiteSpace(response) && string.Equals(response, ResponseStatus.NoAccess))
            {
                dossierActionResult = new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
            }
            else
            {
                var addDossierOnPersonalHomepageViewModel = new AddDossierOnPersonalHomepageViewModel
                {
                    FrontEndActionMessageViewModel = new FrontEndActionMessageViewModel
                    {
                        MessageType = MessageType.Success,
                        Message = TextResources.HomepageDossierSuccessMessage
                    }
                };
                dossierActionResult = Json(LightBoxResult.GetResult(true, false, true, addDossierOnPersonalHomepageViewModel), ContentType.ApplicationJson, Encoding.UTF8);
            }
            return dossierActionResult;
        }

        /// <summary>
        /// Loads the add dossier on personal home page.
        /// </summary>
        /// <returns>
        /// List of dossier on personal home page partial view.
        /// </returns>
        public ActionResult LoadAddDossierOnPersonalHomepage()
        {
            ActionResult dossierActionResult;
            var dossierDetails = DossierService.GetAddToHomepageDossiers(SessionManager.UserId ?? 0, SessionManager.CompanyId ?? 0);
            if (string.Equals(dossierDetails.Status, ResponseStatus.MaxLimitReached, StringComparison.OrdinalIgnoreCase))
            {
                dossierActionResult = PartialView(PartialViewPath.MaxLimitReachOnPersonalHomepage, PersonalHomepageHelper.GetMaximumPinnedLimitReachedViewModel(WidgetType.Dossier));
            }
            else
            {
                var addDossierOnPersonalHomePageViewModel = new AddDossierOnPersonalHomepageViewModel();
                addDossierOnPersonalHomePageViewModel.DossierInfo.AddRange(dossierDetails.AddToHomepageDossierListResponse);
                if (addDossierOnPersonalHomePageViewModel.DossierInfo.HasItem() && addDossierOnPersonalHomePageViewModel.DossierInfo.Count > 0)
                {
                    dossierActionResult = PartialView(PartialViewPath.AddDossierOnPersonalHomepage, addDossierOnPersonalHomePageViewModel);
                }
                else
                {
                    addDossierOnPersonalHomePageViewModel = new AddDossierOnPersonalHomepageViewModel { FrontEndActionMessageViewModel = new FrontEndActionMessageViewModel { MessageType = MessageType.Error, Message = TextResources.HomepageNoDossierFoundMessage } };
                    dossierActionResult = PartialView(PartialViewPath.AddDossierOnPersonalHomepage, addDossierOnPersonalHomePageViewModel);
                }
            }
            return dossierActionResult;
        }

        /// <summary>
        /// Loads the sources on personal home page.
        /// </summary>
        /// <returns>
        /// List of sources to add on personal home page partial view.
        /// </returns>
        public ActionResult LoadBronnenOnPersonalHomepage()
        {
            ActionResult result;
            var sourcesResponse = new AddSourceOnPersonalHomepageViewModel { SearchText = TextResources.Search, IsAllowSearchText = true };
            if (SessionManager.UserId.HasValue)
            {
                var status = HomepageSourceService.CheckMaxLimitReachToAddSourceOnHomepage(SessionManager.UserId.Value);
                result = status.IsEqualWithoutCase(ResponseStatus.MaxLimitReached) ? PartialView(PartialViewPath.MaxLimitReachOnPersonalHomepage, PersonalHomepageHelper.GetMaximumPinnedLimitReachedViewModel(WidgetType.Bronnen)) : PartialView(PartialViewPath.AddSourceOnPersonalHomepage, sourcesResponse);
            }
            else
            {
                result = Json(LightBoxResult.GetResult(false, false, false), ContentType.ApplicationJson, Encoding.UTF8, JsonRequestBehavior.AllowGet);
            }
            return result;
        }

        /// <summary>
        /// Gets the selected sources data by search text.
        /// </summary>
        /// <param name="searchText">The search text.</param>
        /// <returns>
        /// Return selected sources data by search text
        /// </returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult GetSelectedBronnenDataBySearchText(string searchText)
        {
            var request = new SourceDataRequest { SearchText = searchText };
            var model = PersonalHomepageHelper.GetSelectedSourceDataBySearchText(request, UiCultureCode);
            return PartialView(PartialViewPath.AddSourceOnPersonalHomepage, model);
        }

        /// <summary>
        /// Adds the source on homepage.
        /// </summary>
        /// <param name="titleId">The title identifier.</param>
        /// <returns>
        /// Returns Action Messages respectively.
        /// </returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult AddSourceOnHomepage(int titleId)
        {
            ActionResult sourceActionResult = null;
            var requestData = new HomepageSourceRequest
            {
                UserId = SessionManager.UserId ?? 0,
                TitleIds = new[] { titleId },
                CompanyId = SessionManager.CompanyId ?? 0,
                Department = SessionManager.UserDepartment,
                FunctionArea = SessionManager.UserFunctionArea,
                IsPinned = true,
                ModifiedDate = DateTime.Now
            };
            var response = HomepageSourceService.SaveSourceOnHomepage(requestData);
            var addSourceOnPersonalHomepageViewModel = new AddSourceOnPersonalHomepageViewModel();
            if (response.IsEqualWithoutCase(ResponseStatus.MaxLimitReached) && SessionManager.UserId.HasValue)
            {
                addSourceOnPersonalHomepageViewModel.FrontEndActionMessageViewModel = new FrontEndActionMessageViewModel
                {
                    MessageType = MessageType.Error,
                    Message = TextResources.HomepageMaximumLimitForSourceReachedMessage
                };
                sourceActionResult = Json(LightBoxResult.GetResult(false, false, false, addSourceOnPersonalHomepageViewModel), ContentType.ApplicationJson, Encoding.UTF8);
            }
            else if (response.IsEqualWithoutCase(ResponseStatus.SourceAlreadyExist) && SessionManager.UserId.HasValue)
            {
                addSourceOnPersonalHomepageViewModel.FrontEndActionMessageViewModel = new FrontEndActionMessageViewModel
                {
                    MessageType = MessageType.Error,
                    Message = TextResources.HomepageSourceAlreadyAddedMessage
                };
                sourceActionResult = Json(LightBoxResult.GetResult(false, false, false, addSourceOnPersonalHomepageViewModel), ContentType.ApplicationJson, Encoding.UTF8);
            }
            else if (response.IsEqualWithoutCase(ResponseStatus.Invalid) && SessionManager.UserId.HasValue)
            {
                addSourceOnPersonalHomepageViewModel.FrontEndActionMessageViewModel = new FrontEndActionMessageViewModel
                {
                    MessageType = MessageType.Error,
                    Message = TextResources.InvalidData
                };
                sourceActionResult = Json(LightBoxResult.GetResult(false, false, false, addSourceOnPersonalHomepageViewModel), ContentType.ApplicationJson, Encoding.UTF8);
            }
            else if (string.Equals(response, ResponseStatus.Success) && SessionManager.UserId.HasValue)
            {
                addSourceOnPersonalHomepageViewModel.FrontEndActionMessageViewModel = new FrontEndActionMessageViewModel
                {
                    MessageType = MessageType.Success,
                    Message = TextResources.HomepageSourceSuccessMessage
                };
                sourceActionResult = Json(LightBoxResult.GetResult(true, false, false, addSourceOnPersonalHomepageViewModel), ContentType.ApplicationJson, Encoding.UTF8);
            }
            return sourceActionResult;
        }

        /// <summary>
        /// Gets the selected sources type data.
        /// </summary>
        /// <param name="displayMode">The display mode.</param>
        /// <returns>
        /// Return selected sources data by display mode
        /// </returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult GetSelectedBronnenTypeData(string displayMode)
        {
            var request = new SourceDataRequest { DisplayMode = displayMode };
            var model = PersonalHomepageHelper.GetSelectedSourceTypeData(request, UiCultureCode);
            return PartialView(PartialViewPath.AddSourceOnPersonalHomepage, model);
        }

        /// <summary>
        /// Gets the selected sources data by group identifier and display mode.
        /// </summary>
        /// <param name="displayMode">The display mode.</param>
        /// <param name="groupNavigation">The group navigation.</param>
        /// <returns>
        /// Return selected sources data by group navigation and display mode
        /// </returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public JsonResult GetSelectedBronnenDataByGroupIdAndDisplayMode(string displayMode, string groupNavigation)
        {
            var request = new SourceDataRequest { DisplayMode = displayMode, GroupNavigationFilter = groupNavigation };
            var sourcesResponse = PersonalHomepageHelper.GetSourceData(request, UiCultureCode);
            return Json(LightBoxResult.GetResult(true, false, false, sourcesResponse), ContentType.ApplicationJson, Encoding.UTF8);
        }

        /// <summary>
        /// changed pinned source status.
        /// </summary>
        /// <param name="titleId">The title identifier.</param>
        /// <param name="isPinned">Set true if pinned otherwise false.</param>
        /// <returns>
        /// Returns Action result
        /// </returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ChangePinnedSourceStatusOfPersonalHomepage(int titleId, bool isPinned)
        {
            var request = new PinnedUnpinnedSourceFromHomepageRequest
            {
                UserId = SessionManager.UserId ?? 0,
                CompanyId = SessionManager.CompanyId ?? 0,
                Department = SessionManager.UserDepartment,
                FunctionArea = SessionManager.UserFunctionArea,
                HomepageSourceId = titleId,
                IsPinned = isPinned
            };
            var status = HomepageSourceService.ChangePinnedSourceStatusOfPersonalHomepage(request);
            if (string.Equals(status, ResponseStatus.MaxLimitReached, StringComparison.OrdinalIgnoreCase))
            {
                return Json(LightBoxResult.GetResult(false, false, false, TextResources.HomepageMaximumLimitForPinnedSourceReachedMessage), ContentType.ApplicationJson, Encoding.UTF8);
            }
            else if (string.Equals(status, ResponseStatus.NotFound, StringComparison.OrdinalIgnoreCase))
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
            }
            return Json(new { success = true });
        }

        /// <summary>
        /// changed pinned dossier status.
        /// </summary>
        /// <param name="homepageDossierId">The homepage dossier identifier.</param>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="isPinned">Set true if pinned otherwise false.</param>
        /// <returns>
        /// Returns Action result
        /// </returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ChangePinnedDossierStatusOfPersonalHomepage(int homepageDossierId, int dossierId, bool isPinned)
        {
            var request = new PinnedUnpinnedDossierFromHomepageRequest
            {
                UserId = SessionManager.UserId ?? 0,
                CompanyId = SessionManager.CompanyId ?? 0,
                Department = SessionManager.UserDepartment,
                FunctionArea = SessionManager.UserFunctionArea,
                HomepageDossierId = homepageDossierId,
                DossierId = dossierId,
                IsPinned = isPinned
            };
            var status = DossierService.ChangePinnedDossierStatusOfPersonalHomepage(request);
            if (string.Equals(status, ResponseStatus.NoAccess, StringComparison.OrdinalIgnoreCase))
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
            }
            else if (string.Equals(status, ResponseStatus.MaxLimitReached, StringComparison.OrdinalIgnoreCase))
            {
                return Json(LightBoxResult.GetResult(false, false, false, TextResources.HomepageMaximumLimitForPinnedDossierReachedMessage), ContentType.ApplicationJson, Encoding.UTF8);
            }
            return Json(new { success = true });
        }

        /// <summary>
        /// Changes the pinned catalog status of personal homepage.
        /// </summary>
        /// <param name="documentId">The document identifier.</param>
        /// <param name="isPinned">if set to <c>true</c> [is pinned].</param>
        /// <returns>
        /// Returns Action result
        /// </returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ChangePinnedCatalogStatusOfPersonalHomepage(string documentId, bool isPinned)
        {
            var request = new PinnedUnpinnedCatalogFromHomepageRequest
            {
                UserId = SessionManager.UserId ?? 0,
                CompanyId = SessionManager.CompanyId ?? 0,
                Department = SessionManager.UserDepartment,
                FunctionArea = SessionManager.UserFunctionArea,
                DocumentId = documentId,
                IsPinned = isPinned
            };
            var status = HomepageLibraryCatalogService.ChangePinnedCatalogStatusOfPersonalHomepage(request);
            if (string.Equals(status, ResponseStatus.MaxLimitReached, StringComparison.OrdinalIgnoreCase))
            {
                return Json(LightBoxResult.GetResult(false, false, false, TextResources.HomepageMaximumLimitForPinnedSourceReachedMessage), ContentType.ApplicationJson, Encoding.UTF8);
            }
            else if (string.Equals(status, ResponseStatus.NotFound, StringComparison.OrdinalIgnoreCase))
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
            }
            return Json(new { success = true });
        }

        /// <summary>
        /// Logs the PHP click usage event.
        /// </summary>
        /// <param name="itemId">The item identifier.</param>
        /// <param name="item">The item.</param>
        /// <returns>
        /// Returns Action result
        /// </returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public EmptyResult LogPhpClickUsageEvent(string itemId, string item)
        {
            var changesMade = "<phpdetails><itemtype>" + item + "</itemtype><itemid>" + itemId + "</itemid></phpdetails>";
            var logRequest = new AppUsageLogRequest
            {
                EventId = EventType.PhpClickItem,
                ChangesMade = changesMade,
                LanguageCode = UiCultureCode
            };
            SetUserDataForAppUsageLogRequest(logRequest);
            LoggingService.LogAppUsageEvent(logRequest);
            return null;
        }

        /// <summary>
        /// Updates the last search date of source.
        /// </summary>
        /// <param name="source">The source.</param>
        /// <returns></returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public EmptyResult UpdateLastSearchDate(string source)
        {
            var visitedSourceUpdateRequest = new VisitedSourceUpdateRequest
            {
                UserId = SessionManager.UserId ?? 0,
                SiteId = SubSiteManager.GetSubSiteId()
            };
            visitedSourceUpdateRequest.Sources.Add(source);
            HomepageSourceService.UpdateLastSearchDate(visitedSourceUpdateRequest);
            return null;
        }

        /// <summary>
        /// Gets the user knowhow filters.
        /// </summary>
        /// <returns>Returns user knowhow filters</returns>
        [SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate", Justification = "This is an action method"), ActionSessionState(SessionStateBehavior.ReadOnly)]
        [HttpGet]
        public JsonResult GetUserKnowhowFilters()
        {
            var homepageKnowhowFilterRequest = new HomepageKnowhowFilterRequest
            {
                UserId = SessionManager.UserId ?? 0
            };
            var response = HomepageKnowhowServiceProxy.GetUserKnowhowFilters(homepageKnowhowFilterRequest);
            return response != null && response.Count > 0 ? Json(response, ContentType.ApplicationJson, Encoding.UTF8, JsonRequestBehavior.AllowGet) : null;
        }

        /// <summary>
        /// Opens the add awareness on personal home page light box.
        /// </summary>
        /// <returns>add awareness on personal home page partial view.</returns>
        [HttpGet]
        public ActionResult LoadAwarenessToAddOnHomepage()
        {
            ActionResult awarenessActionResult;
            var response = AwarenessService.GetAwarenessToAddOnHomepage(SessionManager.UserId ?? 0);
            if (string.Equals(response.Status, ResponseStatus.MaxLimitReached, StringComparison.OrdinalIgnoreCase))
            {
                awarenessActionResult = PartialView(PartialViewPath.MaxLimitReachOnPersonalHomepage, PersonalHomepageHelper.GetMaximumPinnedLimitReachedViewModel(WidgetType.Awareness));
            }
            else
            {
                var addAwarenessOnPersonalHomePageViewModel = new List<AddAwarenessOnPersonalHomepageViewModel>();
                if (response.AddToHomepageAwarenessListResponse.HasItem())
                {
                    addAwarenessOnPersonalHomePageViewModel = response.AddToHomepageAwarenessListResponse.Select(responseItem => new AddAwarenessOnPersonalHomepageViewModel
                    {
                        Id = responseItem.Id,
                        Name = responseItem.Name,
                        AlertInfo = GetAlertDetails(responseItem.AlertInfo)
                    }).ToList();
                }
                awarenessActionResult = PartialView(PartialViewPath.AddAwarenessOnHomepage, addAwarenessOnPersonalHomePageViewModel);
            }
            return awarenessActionResult;
        }

        /// <summary>
        /// Adds the awareness on personal homepage.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>
        /// Returns action result
        /// </returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult AddAwarenessOnPersonalHomepage(int id)
        {
            ActionResult awarenessActionResult;
            var addAwarenessOnHomepageRequest = new AddAwarenessOnHomepageRequest
            {
                UserId = SessionManager.UserId ?? 0,
                CompanyId = SessionManager.CompanyId ?? 0,
                Department = SessionManager.UserDepartment,
                FunctionArea = SessionManager.UserFunctionArea,
                AwarenessItems = new List<int> { id },
                IsPinned = true,
                ModifiedDate = DateTime.Now
            };
            var response = AwarenessService.AddAwarenessOnPersonalHomepage(addAwarenessOnHomepageRequest);
            awarenessActionResult = Json(LightBoxResult.GetResult(true, false, false, TextResources.HomepageAwarenessSuccessMessage), ContentType.ApplicationJson, Encoding.UTF8);
            if (!string.IsNullOrWhiteSpace(response) && response.IsEqualWithoutCase(ResponseStatus.MaxAwarenessForHomepageLimitReached))
            {
                awarenessActionResult = Json(LightBoxResult.GetResult(false, false, false, TextResources.PersonalHomepageMaximumLimitForAwarenessReachedMessage), ContentType.ApplicationJson, Encoding.UTF8);
            }
            else if (!string.IsNullOrWhiteSpace(response) && string.Equals(response, ResponseStatus.NoAccess))
            {
                awarenessActionResult = new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
            }
            return awarenessActionResult;
        }

        /// <summary>
        /// Gets the homepage awareness.
        /// </summary>
        /// <returns>
        /// Returns json result.
        /// </returns>
        [SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public JsonResult GetHomepageAwareness()
        {
            JsonResult awarenessActionResult;
            var response = AwarenessService.GetAwarenessForHomepage(SessionManager.UserId ?? 0, SessionManager.CompanyId ?? 0);
            if (response.HasItem())
            {
                var homepageAwarenessResponse = new AwarenessHomepageViewModel();
                foreach (var awareness in response)
                {
                    var homepageAwarenessDetails = new HomepageAwarenessDetailViewModel
                    {
                        HomepageAwarenessId = awareness.HomepageAwarenessId,
                        AwarenessId = awareness.AwarenessId,
                        Name = awareness.Name,
                        IsPinned = awareness.IsPinned,
                        SearchType = awareness.SearchType
                    };
                    if (awareness.IsPinned)
                    {
                        homepageAwarenessResponse.PinnedAwareness.Add(homepageAwarenessDetails);
                    }
                    else
                    {
                        homepageAwarenessResponse.UnpinnedAwareness.Add(homepageAwarenessDetails);
                    }
                }
                awarenessActionResult = Json(LightBoxResult.GetResult(true, false, false, homepageAwarenessResponse), ContentType.ApplicationJson, Encoding.UTF8, JsonRequestBehavior.AllowGet);
            }
            else
            {
                awarenessActionResult = Json(LightBoxResult.GetResult(false, false, false), ContentType.ApplicationJson, Encoding.UTF8, JsonRequestBehavior.AllowGet);
            }
            return awarenessActionResult;
        }

        /// <summary>
        /// Gets the homepage awareness preview.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        /// <returns>
        /// Returns Json result of homepage awareness preview response
        /// </returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public ActionResult GetHomepageAwarenessPreview(int alertId)
        {
            ActionResult homepageAwarenessResult;
            var response = AwarenessService.GetPreview(alertId, SessionManager.UserId ?? 0);
            if (response != null)
            {
                var homepageAwarenessPreview = new HomepageAwarenessPreviewViewModel
                {
                    AwarenessId = response.AwarenessId,
                    LastEmailSendDate = response.LastAlertSentDate.HasValue ? CultureManager.GetShortDate(response.LastAlertSentDate.Value) : string.Empty,
                    Description = response.Description
                };
                homepageAwarenessPreview.Filters.AddRange(response.Filters);
                homepageAwarenessPreview.SearchQuery = GetAlertMetadata(response.AlertSearchInformation);
                homepageAwarenessPreview.SearchType = SearchHelper.GetResourceTextForSearchType(response.SearchType);
                homepageAwarenessPreview.SharingType = GetSharingTypeName(response.SharingType);
                homepageAwarenessPreview.Frequency = GetFrequencyText(response.Frequency);
                homepageAwarenessResult = Json(LightBoxResult.GetResult(true, false, false, homepageAwarenessPreview), ContentType.ApplicationJson, Encoding.UTF8, JsonRequestBehavior.AllowGet);
            }
            else
            {
                homepageAwarenessResult = new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
            }
            return homepageAwarenessResult;
        }

        /// <summary>
        /// Opens the add awareness on personal home page light box.
        /// </summary>
        /// <returns>add awareness on personal home page partial view.</returns>
        public ActionResult LoadAddCustomFilterOnPersonalHomepage()
        {
            ActionResult customFilterActionResult;
            var response = CustomFilterWidgetManagerService.GetAddToHomepageCustomFilters(SessionManager.UserId ?? 0, SessionManager.CompanyId ?? 0);
            if (string.Equals(response.Status, ResponseStatus.MaxLimitReached, StringComparison.OrdinalIgnoreCase))
            {
                customFilterActionResult = PartialView(PartialViewPath.MaxLimitReachOnPersonalHomepage, PersonalHomepageHelper.GetMaximumPinnedLimitReachedViewModel(WidgetType.CustomFilter));
            }
            else
            {
                var addCustomFilterOnPersonalHomepageViewModel = new List<AddCustomFilterOnPersonalHomepageViewModel>();
                if (response.AddToHomepageCustomFilters.HasItem() && response.AddToHomepageCustomFilters.Count > 0)
                {
                    addCustomFilterOnPersonalHomepageViewModel = response.AddToHomepageCustomFilters.Select(responseItem =>
                    {
                        var addCustomFilterOnPersonalHomepage = new AddCustomFilterOnPersonalHomepageViewModel
                        {
                            Id = responseItem.Id,
                            Name = responseItem.Name
                        };
                        addCustomFilterOnPersonalHomepage.CustomFilterInfo.AddRange(GetCustomFilterDetails(responseItem.MainFilters.ToList(), responseItem.AdvancePreSelectionFilters.ToList()).ToList());
                        return addCustomFilterOnPersonalHomepage;
                    }).ToList();


                }
                customFilterActionResult = PartialView(PartialViewPath.CustomFilterOnPersonalHomepage, addCustomFilterOnPersonalHomepageViewModel);
            }
            return customFilterActionResult;
        }

        /// <summary>
        /// Gets the homepage custom filters.
        /// </summary>
        /// <returns>
        /// Returns Json result
        /// </returns>
        [SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate", Justification = "This is an action method"), ActionSessionState(SessionStateBehavior.ReadOnly)]
        [HttpGet]
        public JsonResult GetHomepageCustomFilters()
        {
            var response = CustomFilterWidgetManagerService.GetCustomFiltersForHomepage(SessionManager.UserId ?? 0, SessionManager.CompanyId ?? 0);
            var customFilterJsonResult = Json(response, ContentType.ApplicationJson, Encoding.UTF8, JsonRequestBehavior.AllowGet);
            return customFilterJsonResult;
        }


        /// <summary>
        /// Saves the add custom filter on personal homepage.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>
        /// Returns Action result
        /// </returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SaveAddCustomFilterOnPersonalHomepage(int id)
        {
            ActionResult customFilterActionResult;
            var addCustomFilterOnHomepageRequest = new AddCustomFilterOnHomepageRequest
            {
                UserId = SessionManager.UserId ?? 0,
                CompanyId = SessionManager.CompanyId ?? 0,
                Department = SessionManager.UserDepartment,
                FunctionArea = SessionManager.UserFunctionArea,
                CustomFilterIds = new[] { id }
            };
            var response = CustomFilterWidgetManagerService.AddCustomFilterOnHomepage(addCustomFilterOnHomepageRequest);
            customFilterActionResult = Json(LightBoxResult.GetResult(true, false, false, TextResources.HomepageCustomFilterSuccessMessage), ContentType.ApplicationJson, Encoding.UTF8);
            if (!string.IsNullOrWhiteSpace(response) && response.IsEqualWithoutCase(ResponseStatus.MaxLimitReached))
            {
                customFilterActionResult = Json(LightBoxResult.GetResult(false, false, false, TextResources.PersonalHomepageMaximumLimitForCustomFilterReachedMessage), ContentType.ApplicationJson, Encoding.UTF8);
            }
            else if (!string.IsNullOrWhiteSpace(response) && string.Equals(response, ResponseStatus.NoAccess))
            {
                customFilterActionResult = new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
            }
            return customFilterActionResult;
        }

        /// <summary>
        /// Changes the awareness status on personal homepage.
        /// </summary>
        /// <param name="changePinnedHomepageAwarenessViewModel">The change pinned homepage awareness view model.</param>
        /// <returns>
        /// Returns action result
        /// </returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ChangeAwarenessStatusOnPersonalHomepage(ChangePinnedHomepageAwarenessViewModel changePinnedHomepageAwarenessViewModel)
        {
            if (changePinnedHomepageAwarenessViewModel != null)
            {
                var request = new PinnedUnpinnedAwarenessFromHomepageRequest
                {
                    UserId = SessionManager.UserId ?? 0,
                    CompanyId = SessionManager.CompanyId ?? 0,
                    HomepageAwarenessId = changePinnedHomepageAwarenessViewModel.HomepageAwarenessId,
                    AwarenessId = changePinnedHomepageAwarenessViewModel.AwarenessId,
                    AwarenessType = changePinnedHomepageAwarenessViewModel.AwarenessType,
                    IsPinned = changePinnedHomepageAwarenessViewModel.IsPinned,
                    Department = SessionManager.UserDepartment,
                    FunctionArea = SessionManager.UserFunctionArea
                };
                var status = AwarenessService.ChangeAwarenessStatusOnPersonalHomepage(request);
                if (string.Equals(status, ResponseStatus.NoAccess, StringComparison.OrdinalIgnoreCase))
                {
                    return new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
                }
                else if (string.Equals(status, ResponseStatus.MaxLimitReached, StringComparison.OrdinalIgnoreCase))
                {
                    return Json(LightBoxResult.GetResult(false, false, false, TextResources.HomepageMaximumLimitForPinnedAwarenessReachedMessage), ContentType.ApplicationJson, Encoding.UTF8);
                }
                return Json(new { success = true });
            }
            return Json(new { success = false });
        }

        /// <summary>
        /// Changes the pinned custom filter status of personal homepage.
        /// </summary>
        /// <param name="changePinnedHomepageAwarenessViewModel">The change pinned homepage awareness view model.</param>
        /// <returns></returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ChangePinnedCustomFilterStatusOfPersonalHomepage(ChangePinnedHomepageAwarenessViewModel changePinnedHomepageAwarenessViewModel)
        {
            if (changePinnedHomepageAwarenessViewModel != null)
            {
                var request = new PinnedUnpinnedAwarenessFromHomepageRequest
                {
                    UserId = SessionManager.UserId ?? 0,
                    CompanyId = SessionManager.CompanyId ?? 0,
                    HomepageAwarenessId = changePinnedHomepageAwarenessViewModel.HomepageAwarenessId,
                    AwarenessId = changePinnedHomepageAwarenessViewModel.AwarenessId,
                    IsPinned = changePinnedHomepageAwarenessViewModel.IsPinned,
                    Department = SessionManager.UserDepartment,
                    FunctionArea = SessionManager.UserFunctionArea
                };
                var status = CustomFilterWidgetManagerService.ChangePinnedCustomFilterStatusOfPersonalHomepage(request);
                if (string.Equals(status, ResponseStatus.NoAccess, StringComparison.OrdinalIgnoreCase))
                {
                    return new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
                }
                else if (string.Equals(status, ResponseStatus.MaxLimitReached, StringComparison.OrdinalIgnoreCase))
                {
                    return Json(LightBoxResult.GetResult(false, false, false, TextResources.HomepageMaximumLimitForPinnedCustomFilterReachedMessage), ContentType.ApplicationJson, Encoding.UTF8);
                }
                return Json(new { success = true });
            }
            return Json(new { success = false });
        }

        /// <summary>
        /// Loads the configuration widgets for personal homepage.
        /// </summary>
        /// <returns>Returns the lightbox</returns>
        [HttpGet]
        public ActionResult LoadConfigWidgetsForPersonalHomepage()
        {
            var widgetPositionConfigureViewModel = new WidgetPositionConfigureViewModel
            {
                HomepageLayout = HomepageWidgetPositionServiceProxy.GetHomepageLayoutByUserId(SessionManager.UserId ?? 0)
            };
            return PartialView(PartialViewPath.ConfigureWidgetsOnPersonalHomepage, widgetPositionConfigureViewModel);
        }

        /// <summary>
        /// Gets the homepage widgets position by user identifier.
        /// </summary>
        /// <returns>Returns the widgets with row and column value</returns>
        [SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        public ActionResult GetHomepageWidgetsPositionByUserId()
        {
            var homepageWidgetsPosition = GetWidgetsPosition();
            return homepageWidgetsPosition.HasItem()
                ? Json(homepageWidgetsPosition, ContentType.ApplicationJson, Encoding.UTF8, JsonRequestBehavior.AllowGet)
                : (ActionResult)Json(false, ContentType.ApplicationJson, Encoding.UTF8, JsonRequestBehavior.AllowGet);
        }

        /// <summary>
        /// Saves the widgets position.
        /// </summary>
        /// <returns>Return the action result</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SaveWidgetsPosition(ICollection<HomepageWidgetPosition> homepageWidgetPositions)
        {
            if (homepageWidgetPositions.HasItem())
            {
                var configureWidgetsPositionRequest = new ConfigureWidgetsPositionRequest
                {
                    UserId = SessionManager.UserId ?? 0
                };
                configureWidgetsPositionRequest.HomepageWidgetsPosition.AddRange(homepageWidgetPositions);
                HomepageWidgetPositionServiceProxy.SaveWidgetsPosition(configureWidgetsPositionRequest);
                return Json(true, ContentType.ApplicationJson, Encoding.UTF8, JsonRequestBehavior.AllowGet);
            }
            return new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
        }

        /// <summary>
        /// Gets the new documents.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        /// <returns>
        /// Returns response
        /// </returns>
        [HttpGet]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public ActionResult GetNewDocumentsCount(int alertId)
        {
            var request = new AwarenessNewDocumentsRequest
            {
                AlertId = alertId,
                UserId = SessionManager.UserId ?? 0
            };
            var response = AwarenessService.GetInformationOfNewlyAddedDocuments(request);
            return response != null
                ? Json(response, ContentType.ApplicationJson, Encoding.UTF8, JsonRequestBehavior.AllowGet)
                : (ActionResult)new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
        }

        /// <summary>
        /// Loads the add custom link lightbox.
        /// </summary>
        /// <param name="customLinkId">The custom link identifier.</param>
        /// <returns>Returns partial view for add/edit custom link</returns>
        public ActionResult LoadAddCustomLinkLightBox(long customLinkId)
        {
            var customLinkViewModel = new CustomLinkViewModel();
            if (customLinkId > 0)
            {
                var response = CustomLinkService.GetCustomLinkDetail(SessionManager.UserId ?? 0, customLinkId);
                customLinkViewModel.Id = response.Id;
                customLinkViewModel.Name = response.Name;
                customLinkViewModel.Url = response.Url;
            }
            return PartialView(PartialViewPath.AddCustomLinkOnPersonalHomepage, customLinkViewModel);
        }

        /// <summary>
        /// Gets the custom links.
        /// </summary>
        /// <returns>Returns all the custom links of the logged in user and return as json result</returns>
        [SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public JsonResult GetCustomLinks()
        {
            var response = CustomLinkService.GetCustomLinksByUserId(SessionManager.UserId ?? 0);
            return response != null && response.Count > 0 ? Json(response, ContentType.ApplicationJson, Encoding.UTF8, JsonRequestBehavior.AllowGet) : Json(false, ContentType.ApplicationJson, Encoding.UTF8, JsonRequestBehavior.AllowGet);
        }

        /// <summary>
        /// Deletes the custom link by identifier.
        /// </summary>
        /// <param name="customLinkId">The custom link identifier.</param>
        /// <param name="customLinkUrl">The custom link URL.</param>
        /// <returns>
        /// Returns action result
        /// </returns>
        [SuppressMessage("Microsoft.Design", "CA1054:UriParametersShouldNotBeStrings", MessageId = "1#")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteCustomLinkById(long customLinkId, string customLinkUrl)
        {
            if (customLinkId > 0 && !string.IsNullOrWhiteSpace(customLinkUrl))
            {
                var customLinkRequest = new CustomLinkRequest
                {
                    Id = customLinkId,
                    Url = customLinkUrl,
                    UserId = SessionManager.UserId ?? 0,
                    CompanyId = SessionManager.CompanyId ?? 0,
                    Department = SessionManager.UserDepartment,
                    FunctionArea = SessionManager.UserFunctionArea
                };
                var status = CustomLinkService.Delete(customLinkRequest);
                if (string.Equals(status, ResponseStatus.Success, StringComparison.OrdinalIgnoreCase))
                {
                    return Json(new { success = true });
                }
            }
            return new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
        }

        /// <summary>
        /// Saves the custom link.
        /// </summary>
        /// <param name="customLinkViewModel">The custom link view model.</param>
        /// <returns>Returns action result</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SaveCustomLink(CustomLinkViewModel customLinkViewModel)
        {
            if (customLinkViewModel != null && ModelState.IsValid)
            {
                var customLinkUrl = customLinkViewModel.Url.Replace(" ", "+");
                if (Regex.IsMatch(customLinkUrl, UrlRegex.Url, RegexOptions.IgnoreCase, TimeSpan.FromSeconds(60)))
                {
                    var requestData = new CustomLinkRequest
                    {
                        Id = customLinkViewModel.Id,
                        Name = customLinkViewModel.Name.Trim(),
                        Url = customLinkViewModel.Url,
                        UserId = SessionManager.UserId ?? 0,
                        CompanyId = SessionManager.CompanyId ?? 0,
                        Department = SessionManager.UserDepartment,
                        FunctionArea = SessionManager.UserFunctionArea
                    };
                    var response = CustomLinkService.Save(requestData);
                    if (response != null && string.Equals(response, ResponseStatus.CustomLinkMaximumLimitReached, StringComparison.OrdinalIgnoreCase))
                    {
                        var frontEndActionMessageViewModel = new FrontEndActionMessageViewModel { MessageType = MessageType.Error, Message = TextResources.CustomLinkMaximumLimitReachedMessage };
                        customLinkViewModel.FrontEndActionMessageViewModel = frontEndActionMessageViewModel;
                        return PartialView(PartialViewPath.AddCustomLinkOnPersonalHomepage, customLinkViewModel);
                    }
                    if (response != null && string.Equals(response, ResponseStatus.Success, StringComparison.OrdinalIgnoreCase))
                    {
                        return Json(LightBoxResult.GetResult(true, false, true, FrontEndHomepageSection.CustomLink.ToString()), ContentType.ApplicationJson, Encoding.UTF8);
                    }
                }
                else
                {
                    customLinkViewModel.FrontEndActionMessageViewModel = new FrontEndActionMessageViewModel
                    {
                        MessageType = MessageType.Error,
                        Message = TextResources.CustomLinkUrlInvalidMessage
                    };
                    return PartialView(PartialViewPath.AddCustomLinkOnPersonalHomepage, customLinkViewModel);
                }
            }
            return new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
        }

        /// <summary>
        /// Loads the add knowhow filter on personal homepage.
        /// </summary>
        /// <returns>Return partial view for knowhow filter.</returns>
        [HttpGet]
        public ActionResult LoadAddKnowhowFilterOnPersonalHomepage()
        {
            return PartialView(PartialViewPath.AddKnowhowFilterOnPersonalHomepage);
        }

        /// <summary>
        /// Gets the knowhow filters.
        /// </summary>
        /// <returns>Returns knowhow filters.</returns>
        [SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        [HttpGet]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public JsonResult GetKnowhowFilters(string filter, string filterType)
        {
            var homepageKnowhowFilterRequest = new HomepageKnowhowFilterRequest
            {
                UserId = SessionManager.UserId ?? 0,
                Filter = filter,
                FilterType = filterType
            };
            var response = HomepageKnowhowServiceProxy.GetKnowhowFilters(homepageKnowhowFilterRequest);
            return response != null && response.Count > 0 ? Json(response, ContentType.ApplicationJson, Encoding.UTF8, JsonRequestBehavior.AllowGet) : null;
        }

        /// <summary>
        /// Saves the knowhow filter.
        /// </summary>
        /// <param name="filter">The filter.</param>
        /// <param name="filterType"></param>
        /// <returns>Returns the status after of saving filter.</returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public JsonResult SaveKnowhowFilter(string filter, string filterType)
        {
            if (!string.IsNullOrWhiteSpace(filter))
            {
                var homepageKnowhowFilterRequest = new HomepageKnowhowFilterRequest
                {
                    UserId = SessionManager.UserId ?? 0,
                    Filter = filter,
                    FilterType = filterType
                };
                var response = HomepageKnowhowServiceProxy.SaveFilter(homepageKnowhowFilterRequest);
                if (response.Equals(ResponseStatus.Success, StringComparison.OrdinalIgnoreCase))
                {
                    return Json(true, ContentType.ApplicationJson, Encoding.UTF8, JsonRequestBehavior.AllowGet);
                }
                else if (response.Equals(ResponseStatus.AlreadyExist, StringComparison.OrdinalIgnoreCase))
                {
                    return Json(TextResources.PersonalHomepageKnowhowFilterAlreadyExist, ContentType.ApplicationJson, Encoding.UTF8, JsonRequestBehavior.AllowGet);
                }
                else if (response.Equals(ResponseStatus.MaxKnowhowFilterReached, StringComparison.OrdinalIgnoreCase))
                {
                    return Json(TextResources.PersonalHomepageKnowhowFilterMaximumLimitReached, ContentType.ApplicationJson, Encoding.UTF8, JsonRequestBehavior.AllowGet);
                }
                return Json(false, ContentType.ApplicationJson, Encoding.UTF8, JsonRequestBehavior.AllowGet);
            }
            return null;
        }

        /// <summary>
        /// Gets the newly added document count.
        /// </summary>
        /// <param name="filterId">The filter identifier.</param>
        /// <returns>Returns the total number of newly added document count.</returns>
        [HttpGet]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public JsonResult GetNewlyAddedDocumentCount(int filterId)
        {
            if (filterId > 0)
            {
                var homepageKnowhowFilterRequest = new HomepageKnowhowFilterRequest
                {
                    UserId = SessionManager.UserId ?? 0,
                    FilterId = filterId
                };
                var response = HomepageKnowhowServiceProxy.GetNewlyAddedDocumentCount(homepageKnowhowFilterRequest);
                if (response != null)
                {
                    return Json(response, ContentType.ApplicationJson, Encoding.UTF8, JsonRequestBehavior.AllowGet);
                }
            }
            return null;
        }

        /// <summary>
        /// Deletes the knowhow filter.
        /// </summary>
        /// <param name="filterId">The filter identifier.</param>
        /// <returns>Returns the status after deleting the knowhow filter.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public JsonResult DeleteKnowhowFilter(int filterId)
        {
            if (filterId > 0)
            {
                var homepageKnowhowFilterRequest = new HomepageKnowhowFilterRequest
                {
                    UserId = SessionManager.UserId ?? 0,
                    FilterId = filterId
                };
                var response = HomepageKnowhowServiceProxy.DeleteFilter(homepageKnowhowFilterRequest);
                return Json(response, ContentType.ApplicationJson, Encoding.UTF8, JsonRequestBehavior.AllowGet);
            }
            return null;
        }

        /// <summary>
        /// Updates the visited date.
        /// </summary>
        /// <param name="filterId">The filter identifier.</param>
        /// <returns>Returns the status after updating visited date.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public JsonResult UpdateVisitedDate(int filterId)
        {
            if (filterId > 0)
            {
                var homepageKnowhowFilterRequest = new HomepageKnowhowFilterRequest
                {
                    UserId = SessionManager.UserId ?? 0,
                    FilterId = filterId
                };
                var response = HomepageKnowhowServiceProxy.UpdateVisitedDate(homepageKnowhowFilterRequest);
                return Json(response, ContentType.ApplicationJson, Encoding.UTF8, JsonRequestBehavior.AllowGet);
            }
            return null;
        }

        /// <summary>
        /// Gets the total document count by filter.
        /// </summary>
        /// <param name="filterId">The filter identifier.</param>
        /// <returns>Returns total document count by filter.</returns>
        [HttpGet]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public JsonResult GetTotalDocumentCountByFilter(int filterId)
        {
            if (filterId > 0)
            {
                var homepageKnowhowFilterRequest = new HomepageKnowhowFilterRequest
                {
                    UserId = SessionManager.UserId ?? 0,
                    FilterId = filterId
                };
                var response = HomepageKnowhowServiceProxy.GetTotalDocumentCountByFilter(homepageKnowhowFilterRequest);
                if (response != null)
                {
                    return Json(response, ContentType.ApplicationJson, Encoding.UTF8, JsonRequestBehavior.AllowGet);
                }
            }
            return null;
        }

        /// <summary>
        /// Gets the new source documents count.
        /// </summary>
        /// <param name="titleId">The title identifier.</param>
        /// <param name="displayCode">The display code.</param>
        /// <returns>
        /// Returns the new source documents count
        /// </returns>
        [HttpGet]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public ActionResult GetNewSourceDocumentsCount(int titleId, string displayCode)
        {
            var requestData = new SourceNewDocumentsRequest
            {
                UserId = SessionManager.UserId ?? 0,
                TitleId = titleId,
                SubSiteId = SubSiteManager.GetSubSiteId(SubSiteCode),
                DisplayCode = displayCode
            };
            var response = HomepageSourceService.GetNewSourceDocumentsCount(requestData);
            return response != null
                ? Json(response, ContentType.ApplicationJson, Encoding.UTF8, JsonRequestBehavior.AllowGet)
                : (ActionResult)new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the widgets position.
        /// </summary>
        /// <returns>Returns the widgets position</returns>
        private ICollection<HomepageWidgetPosition> GetWidgetsPosition()
        {
            return HomepageWidgetPositionServiceProxy.GetHomepageWidgetsPositionByUserId(SessionManager.UserId ?? 0);
        }

        /// <summary>
        /// Gets the alert details.
        /// </summary>
        /// <returns>list of alert details</returns>
        private static List<string> GetAlertDetails(IDictionary<string, ICollection<string>> alertInfo)
        {
            var alertDetail = new List<string>();
            if (alertInfo != null)
            {
                var alertSearchQueryList = new List<string>();
                foreach (var info in alertInfo)
                {
                    if (info.Value == null || info.Value.Count == 0) continue;
                    var alertPreviewSharedInfoMaxLength = ConfigurationParameter.AlertPreviewSharedInfoMaxLength;
                    var increaseCharMaxLengthBy = ConfigurationParameter.IncreaseCharMaxLengthBy;
                    var infoValue = info.Value.Where(values => !string.IsNullOrWhiteSpace(values)).Aggregate(string.Empty, (current, values) => current + ", " + values.GetDisplayText(alertPreviewSharedInfoMaxLength, false, increaseCharMaxLengthBy));
                    if (!string.IsNullOrWhiteSpace(infoValue))
                    {
                        var keyName = GetAlertInfoResourceText(info.Key);
                        if (keyName.IsEqualWithoutCase(TextResources.Filters))
                        {
                            var alertFilter = SubSiteManager.GetSubSiteName() + " > " + infoValue.Substring(1) + "(" + keyName + ")";
                            alertDetail.Add(alertFilter);
                        }
                        else
                        {
                            const int maxLengthForInfoText = 80;
                            if (infoValue.Length > maxLengthForInfoText)
                            {
                                infoValue = infoValue.Substring(0, maxLengthForInfoText) + "..";
                            }
                            infoValue = infoValue.Substring(1) + " (" + keyName + ") ";
                            alertSearchQueryList.Add(infoValue);
                        }
                    }
                }
                var alertSearchQuery = string.Join("/", alertSearchQueryList);
                alertDetail.Add(alertSearchQuery);
                if (alertDetail.Count > 1)
                {
                    alertDetail.Reverse(0, 2);
                }
            }
            return alertDetail;
        }

        /// <summary>
        /// Gets the alert information resource text.
        /// </summary>
        /// <returns></returns>
        private static string GetAlertInfoResourceText(string key)
        {
            var keyName = string.Empty;
            switch (key)
            {
                case AlertSearchInformation.SearchType:
                    keyName = TextResources.SearchType;
                    break;
                case AlertSearchInformation.SearchFor:
                    keyName = TextResources.SearchedOn;
                    break;
                case AlertSearchInformation.Filters:
                    keyName = TextResources.Filters;
                    break;
                case AlertSearchInformation.Sources:
                    keyName = TextResources.Sources;
                    break;
                case AlertSearchInformation.Dossier:
                    keyName = TextResources.Dossier;
                    break;
            }
            return keyName;
        }

        /// <summary>
        /// Gets the custom filter details.
        /// </summary>
        /// <param name="mainFilters">The main filters.</param>
        /// <param name="advancePreselectionFilters">The advance preselections.</param>
        /// <returns></returns>
        private static List<string> GetCustomFilterDetails(ICollection<string> mainFilters, ICollection<CustomFilterPreviewMetadata> advancePreselectionFilters)
        {
            var customFilterInfo = new List<string>();
            if (mainFilters != null && mainFilters.Count > 0)
            {
                const int maxLengthForFirstFilter = 100;
                var firstFilter = mainFilters.FirstOrDefault();
                if (firstFilter != null && firstFilter.Length > maxLengthForFirstFilter)
                {
                    customFilterInfo.Add(firstFilter.Substring(0, maxLengthForFirstFilter) + "&" + TextResources.MoreOptions);
                }
                else
                {
                    customFilterInfo.Add(mainFilters.FirstOrDefault());
                }
            }
            else if (advancePreselectionFilters != null && advancePreselectionFilters.Count > 0)
            {
                var advancePreselectionFilterList = new List<string>();
                foreach (var advancePreselectionFilter in advancePreselectionFilters)
                {
                    if (advancePreselectionFilter.ShowFilterWithOptionText.Equals(true))
                    {
                        advancePreselectionFilterList.Add(advancePreselectionFilter.Value.GetDisplayText(ConfigurationParameter.AlertPreviewSharedInfoMaxLength, false, ConfigurationParameter.IncreaseCharMaxLengthBy) + TextResources.CustomFilterPreviewAdvancePreSelectionFiltersWithOptions);
                    }
                    else
                    {
                        advancePreselectionFilterList.Add(advancePreselectionFilter.Value.GetDisplayText(ConfigurationParameter.AlertPreviewSharedInfoMaxLength, false, ConfigurationParameter.IncreaseCharMaxLengthBy));
                    }
                }
                customFilterInfo.Add(string.Join(",", advancePreselectionFilterList));
            }
            return customFilterInfo;
        }

        /// <summary>
        /// Sets the user data for application usage log request.
        /// </summary>
        /// <param name="logRequest">The log request.</param>
        private static void SetUserDataForAppUsageLogRequest(AppUsageLogRequest logRequest)
        {
            logRequest.UserId = SessionManager.UserId ?? 0;
            logRequest.CompanyId = SessionManager.CompanyId ?? 0;
            logRequest.Department = SessionManager.UserDepartment;
            logRequest.FunctionArea = SessionManager.UserFunctionArea;
            logRequest.IsUserDataSet = true;
        }

        /// <summary>
        /// Gets the number of feeds a user can add on php page
        /// </summary>
        /// <value>
        /// The number of feeds a user can add on php page
        /// </value>
        private static List<int> RssFeedCountOptions
        {
            get { return new List<int> { 5, 10, 15, 20, 25 }; }
        }

        /// <summary>
        /// Gets the widget on PHP list.
        /// </summary>
        /// <returns>
        /// Returns User preference response
        /// </returns>
        [SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        public UserPreferenceResponse GetWidgetsOnPhpList()
        {
            return UserPreferencesServiceProxy.GetWidgetsOnPhpList(SessionManager.UserId ?? 0);
        }

        /// <summary>
        /// Gets the name of the sharing type.
        /// </summary>
        /// <param name="sharingType">Type of the sharing.</param>
        /// <returns>
        /// Returns sharing type.
        /// </returns>
        private static string GetSharingTypeName(int sharingType)
        {
            string type = string.Empty;
            if (sharingType.Equals(SharingTypes.Private))
            {
                type = TextResources.SharingTypePrivateText;
            }
            else if (sharingType.Equals(SharingTypes.Group))
            {
                type = TextResources.Group;
            }
            else if (sharingType.Equals(SharingTypes.Company))
            {
                type = TextResources.Company;
            }
            return type;
        }

        /// <summary>
        /// Gets the dossier response.
        /// </summary>
        /// <param name="dossiers">The dossiers.</param>
        private static void GetDossierResponse(ICollection<HomepageDossierListResponse> dossiers)
        {
            foreach (var dossier in dossiers)
            {
                if (!string.IsNullOrWhiteSpace(dossier.DossierNote))
                {
                    var note = StringHelper.CheckMaxLengthAndApplyFormatText(dossier.DossierNote,
                                                                               ConfigurationParameter.MaxDossOverviewRemarksLength,
                                                                               false,
                                                                               ConfigurationParameter.IncreaseCharMaxLengthBy);
                    dossier.DossierNote = note.Item1;
                }
                dossier.DossierType = GetSharingTypeName(Convert.ToInt32(dossier.DossierType, CultureInfo.InvariantCulture));
            }
        }

        /// <summary>
        /// Gets the alert metadata.
        /// </summary>
        /// <param name="alertSearchInformation">The alert search information.</param>
        /// <returns>
        /// Returns search information text
        /// </returns>
        private static string GetAlertMetadata(IDictionary<string, ICollection<string>> alertSearchInformation)
        {
            var alertInfo = string.Empty;
            if (alertSearchInformation.ContainsKey(AlertSearchInformation.SearchFor))
            {
                alertInfo = alertSearchInformation[AlertSearchInformation.SearchFor].ElementAt(0) + " (" + TextResources.SearchedOn + ") ";
            }
            else if (alertSearchInformation.ContainsKey(AlertSearchInformation.Dossier))
            {
                alertInfo = alertSearchInformation[AlertSearchInformation.Dossier].ElementAt(0) + " (" + TextResources.Dossier + ") ";
            }
            else if (alertSearchInformation.ContainsKey(AlertSearchInformation.Sources))
            {
                alertInfo = alertSearchInformation[AlertSearchInformation.Sources].ElementAt(0) + " (" + TextResources.Sources + ") ";
            }
            return alertInfo;
        }

        /// <summary>
        /// Gets the frequency text.
        /// </summary>
        /// <param name="frequency">The frequency.</param>
        /// <returns>
        /// Returns frequency text
        /// </returns>
        private static string GetFrequencyText(string frequency)
        {
            var frequencyText = TextResources.AlertPreviewWeekly;
            if (string.Equals(frequency, AlertFrequency.Intraday, StringComparison.OrdinalIgnoreCase))
            {
                frequencyText = TextResources.AlertPreviewByTheDay;
            }
            else if (string.Equals(frequency, AlertFrequency.Daily, StringComparison.OrdinalIgnoreCase))
            {
                frequencyText = TextResources.AlertPreviewDaily;
            }
            return frequencyText;
        }

        /// <summary>
        /// Sets the tour setting.
        /// </summary>
        /// <param name="model">The model.</param>
        private void SetTourSetting(PersonalHomeViewModel model)
        {
            if (!(SessionManager.IsAutoLaunchMainPageTourCheckDone.HasValue && SessionManager.IsAutoLaunchMainPageTourCheckDone.Value))
            {
                model.AutoLaunchMainPageTour = WebsiteTourService.IsAutoTriggerTour(SessionManager.UserId ?? 0, WebsiteTourCode.MainPage);
                SessionManager.IsAutoLaunchMainPageTourCheckDone = true;
            }
            if (!model.AutoLaunchMainPageTour && !(SessionManager.IsAutoLaunchSearchTourCheckDone.HasValue && SessionManager.IsAutoLaunchSearchTourCheckDone.Value))
            {
                model.AutoLaunchSearchTour = WebsiteTourService.IsAutoTriggerTour(SessionManager.UserId ?? 0, WebsiteTourCode.Search);
                SessionManager.IsAutoLaunchSearchTourCheckDone = true;
            }
            if (!model.AutoLaunchSearchTour && !model.AutoLaunchMainPageTour && !(SessionManager.IsAutoLaunchPersonalHomepageTourCheckDone.HasValue && SessionManager.IsAutoLaunchPersonalHomepageTourCheckDone.Value))
            {
                model.AutoLaunchPersonalHomepageTour = WebsiteTourService.IsAutoTriggerTour(SessionManager.UserId ?? 0, WebsiteTourCode.PersonalHomepage);
                SessionManager.IsAutoLaunchPersonalHomepageTourCheckDone = true;
            }
            if (!model.AutoLaunchSearchTour && !model.AutoLaunchMainPageTour && !model.AutoLaunchPersonalHomepageTour && !(SessionManager.IsAutoLaunchInfoPanelTour.HasValue && SessionManager.IsAutoLaunchInfoPanelTour.Value))
            {
                model.AutoLaunchInfoPanelTour = WebsiteTourService.IsAutoTriggerTour(SessionManager.UserId ?? 0, WebsiteTourCode.InfoPanel);
                SessionManager.IsAutoLaunchInfoPanelTour = true;
            }
            SetAutoLaunchTourSetting(model);
        }

        /// <summary>
        /// Gets the category text.
        /// </summary>
        /// <param name="category">The category.</param>
        /// <returns>
        /// Returns text
        /// </returns>
        private static string GetCategoryText(string category)
        {
            var text = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                {NewsCategory.News, TextResources.News},
                {NewsCategory.Content, TextResources.ContentType},
                {NewsCategory.Website, TextResources.Website},
                {NewsCategory.ReleaseInformation, TextResources.ReleaseInformation}
            };
            return !string.IsNullOrWhiteSpace(category) && text.ContainsKey(category) ? text[category] : TextResources.News;
        }

        /// <summary>
        /// Sets the automatic launch tour setting.
        /// </summary>
        /// <param name="model">The model.</param>
        private void SetAutoLaunchTourSetting(PersonalHomeViewModel model)
        {
            if ((CommonFunction.IsUniversityUser() || CommonFunction.IsAlumniCompanyUser()) && !model.AutoLaunchMainPageTour && !model.AutoLaunchSearchTour && !model.AutoLaunchPersonalHomepageTour && !model.AutoLaunchInfoPanelTour 
                && !(SessionManager.IsAutoLaunchAcademicBookshopBasicTour.HasValue && SessionManager.IsAutoLaunchAcademicBookshopBasicTour.Value))
            {
                model.AutoLaunchAcademicBookshopBasicTour = WebsiteTourService.IsAutoTriggerTour(SessionManager.UserId ?? 0, WebsiteTourCode.AcademicBookshopBasic);
                SessionManager.IsAutoLaunchAcademicBookshopBasicTour = true;
            }
            if (CommonFunction.IsEnableJustiBotFeature() && !model.AutoLaunchMainPageTour && !model.AutoLaunchSearchTour && !model.AutoLaunchPersonalHomepageTour && !model.AutoLaunchInfoPanelTour && !model.AutoLaunchAcademicBookshopBasicTour
                && !(SessionManager.IsAutoLaunchJustiBotTour.HasValue && SessionManager.IsAutoLaunchJustiBotTour.Value))
            {
                model.AutoLaunchJustiBotTour = WebsiteTourService.IsAutoTriggerTour(SessionManager.UserId ?? 0, WebsiteTourCode.JustiBot);
                SessionManager.IsAutoLaunchJustiBotTour = true;
            }
        }

        #endregion
    }
}