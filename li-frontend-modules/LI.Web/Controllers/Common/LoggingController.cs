using LI.Core.Common.Constants;
using LI.Model.BusinessModel.Content;
using LI.Model.BusinessModel.Logging;
using LI.ServiceProxy.Content;
using LI.ServiceProxy.Extensions;
using LI.ServiceProxy.Ioc;
using LI.ServiceProxy.Logging;
using LI.Web.Core.Controllers;
using LI.Web.Core.General;
using LI.Web.Core.General.WebConstants;
using LI.Web.Core.Logging;
using LI.Web.Infrastructure.Attributes;
using LI.Web.ViewModel.Logging;
using LI.Web.ViewModel.Logging.SearchSession;
using StructureMap;
using System;
using System.Text;
using System.Web.Mvc;
using System.Web.SessionState;

namespace LI.Web.Controllers.Common
{
    /// <summary>
    /// Logging controller class.
    /// </summary>
    public class LoggingController : BaseController
    {
        #region Member variables

        /// <summary>
        /// The logging service proxy
        /// </summary>
        private ILoggingServiceProxy _loggingServiceProxy;

        /// <summary>
        /// The website tour service proxy
        /// </summary>
        private IWebsiteTourServiceProxy _websiteTourServiceProxy;

        /// <summary>
        /// The search session log
        /// </summary>
        private ISearchSessionLog _searchSessionLog;

        /// <summary>
        /// The nps feedback campaign manager
        /// </summary>
        private INpsFeedbackCampaignManager _npsFeedbackCampaignManager;

        #endregion

        #region Property

        /// <summary>
        /// Gets or sets the result service.
        /// </summary>
        /// <value>
        /// The result service.
        /// </value>
        public ILoggingServiceProxy LoggingService
        {
            get
            {
                return _loggingServiceProxy ?? (_loggingServiceProxy = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<ILoggingServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode }));
            }
            set { _loggingServiceProxy = value; }
        }

        /// <summary>
        /// Gets or sets the website tour service.
        /// </summary>
        /// <value>
        /// The website tour service.
        /// </value>
        public IWebsiteTourServiceProxy WebsiteTourService
        {
            get
            {
                return _websiteTourServiceProxy ?? (_websiteTourServiceProxy = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IWebsiteTourServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode }));
            }
            set { _websiteTourServiceProxy = value; }
        }

        /// <summary>
        /// Gets or sets the search session log.
        /// </summary>
        /// <value>
        /// The search session log.
        /// </value>
        public ISearchSessionLog SearchSessionLog
        {
            get { return _searchSessionLog ?? (_searchSessionLog = new SearchSessionLog()); }
            set { _searchSessionLog = value; }
        }

        /// <summary>
        /// Gets or sets the nps feedback campaign manager.
        /// </summary>
        /// <value>
        /// The nps feedback campaign manager.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
        public INpsFeedbackCampaignManager NpsFeedbackCampaignManager
        {
            get { return _npsFeedbackCampaignManager ?? ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<INpsFeedbackCampaignManager>(); }
            set { _npsFeedbackCampaignManager = value; }
        }

        #endregion

        #region Action

        /// <summary>
        /// Logs the start tour detail.
        /// </summary>
        /// <param name="tourCode">The tour code.</param>
        /// <returns>
        /// Returns status
        /// </returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public ActionResult LogStartTour(string tourCode)
        {
            if (!string.IsNullOrWhiteSpace(tourCode))
            {
                var request = new WebsiteTourVisitRequest
                {
                    WebsiteTourCode = tourCode,
                    UserId = SessionManager.UserId ?? 0
                };
                WebsiteTourService.StartWebsiteTour(request);
                return Json(true, ContentType.ApplicationJson, Encoding.UTF8);
            }
            return Json(false, ContentType.ApplicationJson, Encoding.UTF8);
        }

        /// <summary>
        /// Logs the complete tour detail.
        /// </summary>
        /// <param name="tourCode">The tour code.</param>
        /// <returns>Returns status</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public ActionResult LogCompleteTour(string tourCode)
        {
            if (!string.IsNullOrWhiteSpace(tourCode))
            {
                var request = new WebsiteTourVisitRequest
                {
                    WebsiteTourCode = tourCode,
                    UserId = SessionManager.UserId ?? 0
                };
                WebsiteTourService.CompleteWebsiteTour(request);
                return Json(true, ContentType.ApplicationJson, Encoding.UTF8);
            }
            return Json(false, ContentType.ApplicationJson, Encoding.UTF8);
        }

        /// <summary>
        /// Sets the tour reminder.
        /// </summary>
        /// <param name="tourCode">The tour code.</param>
        /// <param name="remindMe">if set to <c>true</c> remind me.</param>
        /// <returns>Returns status</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public ActionResult SetTourReminder(string tourCode, bool remindMe)
        {
            if (!string.IsNullOrWhiteSpace(tourCode))
            {
                var request = new WebsiteTourVisitRequest
                {
                    WebsiteTourCode = tourCode,
                    UserId = SessionManager.UserId ?? 0,
                    RemindMe = remindMe
                };
                WebsiteTourService.SetTourReminder(request);
                return Json(true, ContentType.ApplicationJson, Encoding.UTF8);
            }
            return Json(false, ContentType.ApplicationJson, Encoding.UTF8);
        }

        /// <summary>
        /// Logs for search session.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns status
        /// </returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public ActionResult LogUsageForSearchQuery(SearchQueryViewModel request)
        {
            if (request != null && !string.IsNullOrWhiteSpace(request.SearchText) && !string.IsNullOrWhiteSpace(request.SearchSessionId))
            {
                SearchSessionLog.LogUsageForSearchQuery(request);
                return Json(true, ContentType.ApplicationJson, Encoding.UTF8);
            }
            return Json(false, ContentType.ApplicationJson, Encoding.UTF8);
        }

        /// <summary>
        /// Logs the usage for pagination.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns status
        /// </returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public ActionResult LogUsageForPagination(PaginationViewModel request)
        {
            if (request != null && !string.IsNullOrWhiteSpace(request.SearchSessionId))
            {
                SearchSessionLog.LogUsageForPagination(request);
                return Json(true, ContentType.ApplicationJson, Encoding.UTF8);
            }
            return Json(false, ContentType.ApplicationJson, Encoding.UTF8);
        }

        /// <summary>
        /// Logs the usage for filter.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns status
        /// </returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public ActionResult LogUsageForFilter(FilterViewModel request)
        {
            if (request != null && !string.IsNullOrWhiteSpace(request.SearchSessionId))
            {
                SearchSessionLog.LogUsageForFilter(request);
                return Json(true, ContentType.ApplicationJson, Encoding.UTF8);
            }
            return Json(false, ContentType.ApplicationJson, Encoding.UTF8);
        }

        /// <summary>
        /// Logs the usage for click.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns status
        /// </returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public ActionResult LogUsageForClick(ClickViewModel request)
        {
            if (request != null && !string.IsNullOrWhiteSpace(request.SearchSessionId))
            {
                SearchSessionLog.LogUsageForClick(request);
                return Json(true, ContentType.ApplicationJson, Encoding.UTF8);
            }
            return Json(false, ContentType.ApplicationJson, Encoding.UTF8);
        }

        /// <summary>
        /// Logs the usage for click dwell start.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns status
        /// </returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public ActionResult LogUsageForClickDwellStart(ClickDwellStartViewModel request)
        {
            if (request != null && !string.IsNullOrWhiteSpace(request.SearchSessionId))
            {
                SearchSessionLog.LogUsageForClickDwellStart(request);
                return Json(true, ContentType.ApplicationJson, Encoding.UTF8);
            }
            return Json(false, ContentType.ApplicationJson, Encoding.UTF8);
        }

        /// <summary>
        /// Logs the usage for click dwell end.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns status
        /// </returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public ActionResult LogUsageForClickDwellEnd(ClickDwellEndViewModel request)
        {
            if (request != null && !string.IsNullOrWhiteSpace(request.SearchSessionId))
            {
                SearchSessionLog.LogUsageForClickDwellEnd(request);
                return Json(true, ContentType.ApplicationJson, Encoding.UTF8);
            }
            return Json(false, ContentType.ApplicationJson, Encoding.UTF8);
        }

        /// <summary>
        /// Logs the usage for query reformulation.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="newSearchSessionId">The new search session identifier.</param>
        /// <returns>
        /// Returns status
        /// </returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public ActionResult LogUsageForQueryReformulation(QueryReformulationViewModel request, string newSearchSessionId)
        {
            return request != null && !string.IsNullOrWhiteSpace(request.SearchText) && !string.IsNullOrWhiteSpace(request.SearchSessionId)
                ? Json(SearchSessionLog.LogUsageForQueryReformulation(request, newSearchSessionId), ContentType.ApplicationJson, Encoding.UTF8)
                : Json(false, ContentType.ApplicationJson, Encoding.UTF8);
        }

        /// <summary>
        /// Logs the usage for interesting term.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns></returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public ActionResult LogUsageForInterestingTerm(InterestingTermUsageLogViewModel request)
        {
            if (request != null && !string.IsNullOrWhiteSpace(request.DocumentId) && !string.IsNullOrWhiteSpace(request.SearchText) && !string.IsNullOrWhiteSpace(request.ChangesMade))
            {
                var logRequest = new AppUsageLogRequest
                {
                    UserId = SessionManager.UserId ?? 0,
                    CompanyId = SessionManager.CompanyId ?? 0,
                    DocumentId = request.DocumentId,
                    DocumentPosition = request.DocumentPosition,
                    SearchTypeId = GetSearchTypeId(request.SearchType),
                    ChangesMade = request.ChangesMade,
                    SearchText = request.SearchText,
                    EventId = EventType.SearchWithMoreLikeThisTerm,
                    SearchSessionId = request.SearchSessionId,
                    LanguageCode = UiCultureCode
                };
                LoggingService.LogAppUsageEvent(logRequest);
                return Json(true, ContentType.ApplicationJson, Encoding.UTF8);
            }
            return Json(false, ContentType.ApplicationJson, Encoding.UTF8);
        }

        /// <summary>
        /// Logs the usage for autocomplete.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns></returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public ActionResult LogUsageForAutoComplete(AutoCompleteUsageLogViewModel request)
        {
            if (request != null && !string.IsNullOrWhiteSpace(request.AutoCompleteSearchText) && (request.AutoCompleteResultPosition > 0))
            {
                var logRequest = new AppUsageLogRequest
                {
                    AutoCompleteSearchText = request.AutoCompleteSearchText,
                    AutoCompleteResultPosition = request.AutoCompleteResultPosition,
                    AutoCompleteCategory = request.AutoCompleteCategory,
                    CompanyId = SessionManager.CompanyId ?? 0,
                    UserId = SessionManager.UserId ?? 0,
                    EventId = EventType.AutoCompleteUsageLog,
                    AutoCompletePreSearchText = request.AutoCompletePreSearchText,
                    AutoCompleteKeystrokesSaved = request.AutoCompleteSearchText.Length - request.AutoCompletePreSearchText.Length,
                    LanguageCode = UiCultureCode
                };
                LoggingService.LogAppUsageEvent(logRequest);
                return Json(true, ContentType.ApplicationJson, Encoding.UTF8);
            }
            return Json(false, ContentType.ApplicationJson, Encoding.UTF8);
        }

        /// <summary>
        /// Logs for feedback campaign triggered.
        /// </summary>
        /// <param name="npsFeedbackCampaignLogViewModel">The NPS feedback campaign log view model.</param>
        /// <returns>
        /// Returns status
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1054:UriParametersShouldNotBeStrings", MessageId = "0#")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public ActionResult LogForFeedbackCampaignTriggered(NpsFeedbackCampaignLogViewModel npsFeedbackCampaignLogViewModel)
        {
            if (npsFeedbackCampaignLogViewModel != null && ModelState.IsValid)
            {
                NpsFeedbackCampaignManager.LogForNpsFeedbackCampaignTriggered(npsFeedbackCampaignLogViewModel);
                return Json(true, ContentType.ApplicationJson, Encoding.UTF8);
            }
            return Json(false, ContentType.ApplicationJson, Encoding.UTF8);
        }

        /// <summary>
        /// Determines whether the user is eligible under usage criteria.
        /// </summary>
        /// <param name="feedbackCampaignCode">The feedback campaign code.</param>
        /// <param name="triggeredFrom">The triggered from.</param>
        /// <returns>
        /// Returns true if the user is eligible under usage criteria.
        /// </returns>
        [HttpGet]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public ActionResult IsEligibleUnderUsageCriteria(string feedbackCampaignCode, string triggeredFrom)
        {
            var isEligible = false;
            if (!string.IsNullOrWhiteSpace(feedbackCampaignCode) && !string.IsNullOrWhiteSpace(triggeredFrom))
            {
                isEligible = NpsFeedbackCampaignManager.IsEligibleUnderUsageCriteria(SessionManager.UserId ?? 0, feedbackCampaignCode, triggeredFrom);
            }
            return Json(isEligible, ContentType.ApplicationJson, Encoding.UTF8, JsonRequestBehavior.AllowGet);
        }

        /// <summary>
        /// Logs the usage for user satisfaction score.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns true if the user eligible for search session and it has date field; otherwise false.
        /// </returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public ActionResult LogUsageForUserSatisfactionScore(UserSatisfactionScoreViewModel request)
        {
            if (request != null && !string.IsNullOrWhiteSpace(request.SearchSessionId))
            {
                SearchSessionLog.LogUsageForUserSatisfactionScore(request);
                return Json(true, ContentType.ApplicationJson, Encoding.UTF8);
            }
            return Json(false, ContentType.ApplicationJson, Encoding.UTF8);
        }

        /// <summary>
        /// Logs the lexicon button click.
        /// </summary>
        /// <param name="searchText">The search text.</param>
        /// <returns>
        /// Returns Action result
        /// </returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public ActionResult LogLexiconButtonClick(string searchText)
        {
            if (!string.IsNullOrWhiteSpace(searchText))
            {
                var logRequest = new AppUsageLogRequest
                {
                    EventId = EventType.LexiconButtonClick,
                    UserId = SessionManager.UserId ?? 0,
                    CompanyId = SessionManager.CompanyId ?? 0,
                    SearchText = searchText,
                };
                LoggingService.LogAppUsageEvent(logRequest);
                return Json(true, ContentType.ApplicationJson, Encoding.UTF8);
            }
            return Json(false, ContentType.ApplicationJson, Encoding.UTF8);
        }

        /// <summary>
        /// Logs the relevance profile button click.
        /// </summary>
        /// <param name="documentId">The document identifier.</param>
        /// <param name="searchText">The search text.</param>
        /// <returns>
        /// Returns Action result
        /// </returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public ActionResult LogRelevanceProfileButtonClick(string documentId, string searchText)
        {
            if (!string.IsNullOrWhiteSpace(documentId) && !string.IsNullOrWhiteSpace(searchText))
            {
                var logRequest = new AppUsageLogRequest
                {
                    EventId = EventType.RelevanceProfileUsage,
                    UserId = SessionManager.UserId ?? 0,
                    CompanyId = SessionManager.CompanyId ?? 0,
                    SearchText = searchText,
                    DocumentId = documentId,
                    LanguageCode = UiCultureCode
                };
                LoggingService.LogAppUsageEvent(logRequest);
                return Json(true, ContentType.ApplicationJson, Encoding.UTF8);
            }
            return Json(false, ContentType.ApplicationJson, Encoding.UTF8);
        }

        /// <summary>
        /// Logs the decaf inView link click.
        /// </summary>
        /// <param name="documentId">The document identifier.</param>
        /// <param name="searchText">The search text.</param>
        /// <returns>
        /// Returns true if link clicked event is logged.
        /// </returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public ActionResult LogDecafInViewLinkClick(string documentId, string searchText)
        {
            if (!string.IsNullOrWhiteSpace(documentId))
            {
                var logRequest = new AppUsageLogRequest
                {
                    SearchText = searchText,
                    DocumentId = documentId,
                    UserId = SessionManager.UserId ?? 0,
                    CompanyId = SessionManager.CompanyId ?? 0,
                    EventId = EventType.DecafInViewLinkClick,
                    LanguageCode = UiCultureCode
                };
                LoggingService.LogAppUsageEvent(logRequest);
                return Json(true, ContentType.ApplicationJson, Encoding.UTF8);
            }
            return Json(false, ContentType.ApplicationJson, Encoding.UTF8);
        }

        /// <summary>
        /// Logs the combine filters usage.
        /// </summary>
        /// <returns>
        /// Returns true if clicked event is logged.
        /// </returns>
        [HttpPost]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public ActionResult LogCombineFiltersUsage(string currentPage)
        {
            var eventId = 0;
            switch (currentPage)
            {
                case ResultPage.Search:
                    eventId = EventType.SearchResultPageCombineFiltersClick;
                    break;

                case ResultPage.Dossier:
                    eventId = EventType.DossierResultPageCombineFiltersClick;
                    break;

                case ResultPage.Source:
                    eventId = EventType.SourcesPageCombineFiltersClick;
                    break;
            }
            var logRequest = new AppUsageLogRequest
            {
                UserId = SessionManager.UserId ?? 0,
                CompanyId = SessionManager.CompanyId ?? 0,
                EventId = eventId,
                LanguageCode = UiCultureCode
            };
            LoggingService.LogAppUsageEvent(logRequest);
            return Json(true, ContentType.ApplicationJson, Encoding.UTF8);
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the search type identifier.
        /// </summary>
        /// <param name="searchType">Type of the search.</param>
        /// <returns></returns>
        private static long GetSearchTypeId(string searchType)
        {
            var searchTypeId = LoggingSearchType.SimpleSearch;
            if (string.Equals(searchType, Core.General.WebConstants.SearchType.ComprehensiveSearch, StringComparison.OrdinalIgnoreCase))
            {
                searchTypeId = LoggingSearchType.ComprehensiveSearch;
            }
            else if (string.Equals(searchType, Core.General.WebConstants.SearchType.DossierSearch, StringComparison.OrdinalIgnoreCase))
            {
                searchTypeId = LoggingSearchType.SearchInDossier;
            }
            else if (string.Equals(searchType, Core.General.WebConstants.SearchType.ParliamentHistorySearch, StringComparison.OrdinalIgnoreCase))
            {
                searchTypeId = LoggingSearchType.SearchInCrossReference;
            }
            return searchTypeId;
        }

        #endregion

    }
}