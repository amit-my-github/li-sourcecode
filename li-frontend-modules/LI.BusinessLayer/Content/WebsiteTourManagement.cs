using AutoMapper;
using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Solr;
using LI.BusinessLayer.SubSite;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Core.Solr.Field;
using LI.Data.Entity;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Content;
using LI.Model.BusinessModel.Content;
using LI.SolrClient;
using LI.SolrClient.Configuration;
using LI.SolrClient.Query;
using LI.SolrClient.Search;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using WebsiteTour = LI.Model.BusinessModel.Content.WebsiteTour;

namespace LI.BusinessLayer.Content
{
    /// <summary>
    /// Website tour management class
    /// </summary>
    /// <seealso cref="BusinessBase" />
    /// <seealso cref="IWebsiteTourManagement" />
    public class WebsiteTourManagement : BusinessBase, IWebsiteTourManagement
    {
        #region Member variables

        /// <summary>
        /// The website tour repository
        /// </summary>
        private readonly IWebsiteTourRepository _websiteTourRepository;

        /// <summary>
        /// The website tour visit repository
        /// </summary>
        private readonly IWebsiteTourVisitRepository _websiteTourVisitRepository;

        /// <summary>
        /// The solr searcher
        /// </summary>
        private readonly ISolrSearcher _solrSearcher;

        /// <summary>
        /// Gets the tour sorting.
        /// </summary>
        /// <value>
        /// The tour sorting.
        /// </value>
        private static readonly Dictionary<string, int> TourSorting = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase)
        {
            {WebsiteTourCategory.General, 1},
            {WebsiteTourCategory.Search, 2},
            {WebsiteTourCategory.Sources, 3},
            {WebsiteTourCategory.Alerts, 4},
            {WebsiteTourCategory.Dossiers, 5}
        };

        /// <summary>
        /// The website tour unit of work
        /// </summary>
        private readonly IWebsiteTourUnitOfWork _websiteTourUnitOfWork;

        /// <summary>
        /// The sub site information
        /// </summary>
        private readonly ISubSiteInformation _subSiteInformation;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="WebsiteTourManagement" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="websiteTourRepository">The website tour repository.</param>
        /// <param name="websiteTourVisitRepository">The website tour visit repository.</param>
        /// <param name="subSiteInformation">The sub site information.</param>
        /// <param name="websiteTourUnitOfWork">The website tour unit of work.</param>
        /// <param name="solrSearcher">The solr searcher.</param>
        public WebsiteTourManagement(string subSiteCode, IWebsiteTourRepository websiteTourRepository, IWebsiteTourVisitRepository websiteTourVisitRepository, ISubSiteInformation subSiteInformation, IWebsiteTourUnitOfWork websiteTourUnitOfWork, ISolrSearcher solrSearcher)
        {
            _websiteTourRepository = websiteTourRepository;
            _websiteTourVisitRepository = websiteTourVisitRepository;
            _subSiteInformation = subSiteInformation;
            _websiteTourUnitOfWork = websiteTourUnitOfWork;
            _solrSearcher = solrSearcher;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the tours.
        /// </summary>
        /// <returns>
        /// Returns tours.
        /// </returns>
        public ICollection<WebsiteTourVisitDetail> GetTours()
        {
            var tours = _websiteTourRepository.GetTours();
            var tour = Mapper.Map<ICollection<WebsiteTourDTO>, ICollection<WebsiteTourVisitDetail>>(tours);
            var sortedTours = tour.Select(t => new WebsiteTourVisitDetail
            {
                SortingPriority = ((TourSorting.ContainsKey(t.Category) ? TourSorting[t.Category] : 0) * 100) + t.SortingPriority,
                Category = t.Category,
            });
            return sortedTours.OrderBy(x => x.SortingPriority).ToList();
        }

        /// <summary>
        /// Gets the tours by category.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="category">The category.</param>
        /// <returns>
        /// Returns tours by category.
        /// </returns>
        public ICollection<WebsiteTourVisitDetail> GetToursByCategory(int userId, string category)
        {
            var tours = _websiteTourRepository.GetToursByCategory(userId, category);
            var tour = Mapper.Map<ICollection<WebsiteTourDTO>, ICollection<WebsiteTourVisitDetail>>(tours);
            var sortedTours = tour.Select(t => new WebsiteTourVisitDetail
            {
                SortingPriority = ((TourSorting.ContainsKey(t.Category) ? TourSorting[t.Category] : 0) * 100) + t.SortingPriority,
                Code = t.Code,
                Category = t.Category,
                TourVisitStartDate = t.TourVisitStartDate,
                TourVisitEndDate = t.TourVisitEndDate
            });
            return sortedTours.OrderBy(x => x.SortingPriority).ToList();
        }

        /// <summary>
        /// Starts the website tour.
        /// </summary>
        /// <param name="request">The request.</param>
        public void StartWebsiteTour(WebsiteTourVisitRequest request)
        {
            if (request == null) return;
            var tour = _websiteTourRepository.GetActiveTourByCode(request.WebsiteTourCode);
            if (tour != null)
            {
                _websiteTourVisitRepository.MarkStarted(new WebsiteTourVisit { WebsiteTourId = tour.Id, UserId = request.UserId, StartDate = DateTime.Now });
            }
        }

        /// <summary>
        /// Completes the website tour.
        /// </summary>
        /// <param name="request">The request.</param>
        public void CompleteWebsiteTour(WebsiteTourVisitRequest request)
        {
            if (request == null) return;
            var tour = _websiteTourRepository.GetActiveTourByCode(request.WebsiteTourCode);
            if (tour != null)
            {
                _websiteTourVisitRepository.MarkCompleted(new WebsiteTourVisit { WebsiteTourId = tour.Id, UserId = request.UserId, EndDate = DateTime.Now });
            }
        }

        /// <summary>
        /// Sets the tour reminder.
        /// </summary>
        /// <param name="request">The request.</param>
        public void SetTourReminder(WebsiteTourVisitRequest request)
        {
            if (request == null) return;
            var tour = _websiteTourRepository.GetActiveTourByCode(request.WebsiteTourCode);
            if (tour != null)
            {
                _websiteTourVisitRepository.SetTourReminder(new WebsiteTourVisit { WebsiteTourId = tour.Id, UserId = request.UserId, RemindMe = request.RemindMe, RemindMeOn = DateTime.Today.AddDays(1).Date });
            }
        }

        /// <summary>
        /// Determines whether is automatic trigger tour for the specified user identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="websiteTourCode">The website tour code.</param>
        /// <param name="now">The now.</param>
        /// <returns>
        /// True if automatic trigger tour; otherwise, false.
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity")]
        public bool IsAutoTriggerTour(int userId, string websiteTourCode, DateTime now)
        {
            var tour = _websiteTourRepository.GetActiveTourByCode(websiteTourCode);
            if (tour != null)
            {
                var visitData = _websiteTourVisitRepository.GetVisitByUserId(userId, tour.Id);
                var isAutoTrigger = false;
                var isNewFeature = tour.IsNewFeature && visitData != null && !visitData.HasRecord;
                if (visitData == null || !visitData.HasRecord)
                {
                    isAutoTrigger = (tour.AutoTrigger || string.Equals(tour.Code, WebsiteTourCode.MainPage, StringComparison.Ordinal)) && visitData != null && visitData.UserCreatedOn.HasValue && visitData.UserCreatedOn.Value >= tour.StartDate.Date;
                    if (tour.AutoTrigger)
                    {
                        bool previousTourCheckResult;
                        bool allowAutoTrigger;
                        switch (tour.Code)
                        {
                            case WebsiteTourCode.Dossiers:
                                allowAutoTrigger = IsEligibleForAutoTrigger(userId, now, WebsiteTourCode.Dossiers);
                                var isDossierExist = !IsDossierExist(userId);
                                isAutoTrigger = allowAutoTrigger && isDossierExist;
                                break;
                            case WebsiteTourCode.AlertPage:
                                allowAutoTrigger = IsEligibleForAutoTrigger(userId, now, WebsiteTourCode.AlertPage);
                                var isPrivateAlert = !IsAlertExist(userId);
                                previousTourCheckResult = GetPreviousTourStatusForAutoTrigger(WebsiteTourCode.Dossiers, userId, now);
                                isAutoTrigger = allowAutoTrigger && isPrivateAlert && previousTourCheckResult;
                                break;
                            case WebsiteTourCode.AdvancedSearch:
                                isAutoTrigger = GetPreviousTourStatusForAutoTrigger(WebsiteTourCode.Search, userId, now);
                                break;
                            case WebsiteTourCode.PersonalHomepage:
                                allowAutoTrigger = IsEligibleForAutoTrigger(userId, now, tour.Code);
                                var isPinnedItems = !IsPinnedItemInPersonalHomepage(userId);
                                previousTourCheckResult = GetPreviousTourStatusForAutoTrigger(WebsiteTourCode.Sources, userId, now);
                                isAutoTrigger = allowAutoTrigger && isPinnedItems && previousTourCheckResult;
                                break;
                            case WebsiteTourCode.Search:
                                allowAutoTrigger = IsEligibleForAutoTrigger(userId, now, WebsiteTourCode.Search);
                                previousTourCheckResult = GetPreviousTourStatusForAutoTrigger(WebsiteTourCode.MainPage, userId, now);
                                isAutoTrigger = allowAutoTrigger && previousTourCheckResult;
                                break;
                            case WebsiteTourCode.Sources:
                                allowAutoTrigger = IsEligibleForAutoTrigger(userId, now, WebsiteTourCode.Sources);
                                previousTourCheckResult = GetPreviousTourStatusForAutoTrigger(WebsiteTourCode.AlertPage, userId, now);
                                isAutoTrigger = allowAutoTrigger && previousTourCheckResult;
                                break;
                            case WebsiteTourCode.Newsletters:
                                previousTourCheckResult = GetPreviousTourStatusForAutoTrigger(WebsiteTourCode.Dossiers, userId, now);
                                allowAutoTrigger = IsEligibleForAutoTrigger(userId, now, WebsiteTourCode.Newsletters);
                                isAutoTrigger = allowAutoTrigger && previousTourCheckResult;
                                break;
                            case WebsiteTourCode.InfoPanel:
                                allowAutoTrigger = IsAutoTriggerInfoPanel(userId, now);
                                isAutoTrigger = isNewFeature && isAutoTrigger && allowAutoTrigger;
                                break;
                            case WebsiteTourCode.AcademicBookshopBasic:
                                previousTourCheckResult = HasUserAccessedWebsiteTour(WebsiteTourCode.AcademicBookshop, userId);
                                isAutoTrigger = isAutoTrigger && previousTourCheckResult;
                                break;
                            case WebsiteTourCode.JustiBot:
                                previousTourCheckResult = HasUserAccessedWebsiteTour(WebsiteTourCode.JustiBot, userId);
                                isAutoTrigger = isAutoTrigger && previousTourCheckResult;
                                break;
                        }
                    }
                }
                if (isNewFeature && string.Equals(tour.Code, WebsiteTourCode.AcademicBookshopBasic, StringComparison.CurrentCulture))
                {
                    isNewFeature = HasUserAccessedWebsiteTour(WebsiteTourCode.AcademicBookshop, userId);
                }
                var remindMe = visitData != null && visitData.RemindMe && (now.Date >= visitData.RemindMeOn || visitData.RemindMeOn == null);
                return isAutoTrigger || remindMe || isNewFeature;
            }
            return false;
        }

        /// <summary>
        /// Gets the website tours.
        /// </summary>
        /// <param name="startOffset">The start offset.</param>
        /// <returns>
        /// Returns website tour response
        /// </returns>
        public WebsiteTourListResponse GetWebsiteTours(int startOffset)
        {
            var websiteTourData = _websiteTourRepository.GetWebsiteTours(startOffset, ConfigurationParameter.PageSizeForAdminModule);
            var response = new WebsiteTourListResponse
            {
                TotalResult = _websiteTourRepository.GetWebsiteToursCount()
            };
            response.WebsiteTours.AddRange(Mapper.Map<ICollection<LI.Data.Entity.WebsiteTour>, ICollection<WebsiteTour>>(websiteTourData).OrderBy(x => x.Category).ThenBy(x => x.Title).ToList());
            return response;
        }

        /// <summary>
        /// Determines whether tour is enable and  active for the specified website tour code.
        /// </summary>
        /// <param name="websiteTourCode">The website tour code.</param>
        /// <returns>
        ///   <c>true</c> if tour is active ; otherwise, <c>false</c>.
        /// </returns>
        public bool IsActiveTour(string websiteTourCode)
        {
            var tour = _websiteTourRepository.GetActiveTourByCode(websiteTourCode);
            return tour != null;
        }

        /// <summary>
        /// Updates the specified website tour.
        /// </summary>
        /// <param name="websiteTour">The website tour.</param>
        /// <returns>
        /// Returns status of update.
        /// </returns>
        public string Update(WebsiteTour websiteTour)
        {
            var websiteTourData = Mapper.Map<WebsiteTour, LI.Data.Entity.WebsiteTour>(websiteTour);
            var isUpdated = _websiteTourRepository.Update(websiteTourData);
            return isUpdated ? ResponseStatus.Success : ResponseStatus.NotFound;
        }

        /// <summary>
        /// Gets the unvisited tours count.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns unvisited and new tours count.
        /// </returns>
        public int GetUnvisitedToursCount(int userId)
        {
            var lastVisited = _websiteTourUnitOfWork.UserPreferencesRepository.GetWebsiteTourPageLastVisitedOn(userId);
            return _websiteTourRepository.GetUnvisitedToursCount(userId, lastVisited);
        }

        /// <summary>
        /// Updates the specified user identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        public void UpdateWebsiteTourPageLastVisitedOn(int userId)
        {
            _websiteTourUnitOfWork.UserPreferencesRepository.UpdateWebsiteTourPageLastVisitedOn(userId);
        }

        /// <summary>
        /// Determines whether is automatic trigger information panel the specified user identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="now">The now.</param>
        /// <returns>
        ///  <c>true</c> if is automatic trigger information panel the specified user identifier; otherwise, <c>false</c>.
        /// </returns>
        private bool IsAutoTriggerInfoPanel(int userId, DateTime now)
        {
            var previousTourCheckResult = GetPreviousTourStatusForAutoTrigger(WebsiteTourCode.InfoPanel, userId, now);
            var allowAutoTrigger = IsEligibleForAutoTrigger(userId, now, WebsiteTourCode.InfoPanel);
            return allowAutoTrigger && previousTourCheckResult;
        }

        /// <summary>
        /// Gets the previous tour status for automatic trigger.
        /// </summary>
        /// <param name="websiteTourCode">The website tour code.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="now">The now.</param>
        /// <returns>
        /// Returns  True if is previous tour status is allow to auto trigger for the specified website tour code otherwise false.
        /// </returns>
        private bool GetPreviousTourStatusForAutoTrigger(string websiteTourCode, int userId, DateTime now)
        {
            var tour = _websiteTourRepository.GetActiveTourByCode(websiteTourCode);
            if (tour == null) { return true; }
            var visitData = _websiteTourVisitRepository.GetVisitByUserId(userId, tour.Id);
            var isTrigger = false;
            if (!visitData.HasRecord || (visitData.HasRecord && !visitData.EndDate.HasValue))
            {
                isTrigger = true;
            }
            else if (visitData.HasRecord && visitData.EndDate.HasValue && visitData.EndDate.Value.Date <= now.Date.AddDays(-1) && tour.StartDate.Date <= now.Date)
            {
                isTrigger = true;
            }
            return isTrigger;
        }

        /// <summary>
        /// Determines whether is eligible for automatic trigger  the specified user identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="now">The now.</param>
        /// <param name="websiteTourCode">The website tour code.</param>
        /// <returns>
        /// True if is user eligible for automatic trigger the specified user identifier otherwise false.
        /// </returns>
        private bool IsEligibleForAutoTrigger(int userId, DateTime now, string websiteTourCode)
        {
            var userDetail = _websiteTourUnitOfWork.AppUserRepository.GetUserDetailsByUserId(userId);
            var isUserAccess = false;
            var isUserCreateDateCompleted = userDetail.CreateDate.Date.AddDays(30) >= now.Date;
            switch (websiteTourCode)
            {
                case WebsiteTourCode.PersonalHomepage:
                    var tour = _websiteTourRepository.GetActiveTourByCode(WebsiteTourCode.MainPage);
                    if (tour == null) { return isUserCreateDateCompleted && userDetail.LogOnCount > 1; }
                    var visitData = _websiteTourVisitRepository.GetVisitByUserId(userId, tour.Id);
                    if (visitData != null && tour.StartDate.Date <= now.Date)
                    {
                        isUserAccess = visitData.HasRecord && visitData.StartDate.HasValue && !visitData.EndDate.HasValue
                            ? userDetail.LastLogIn.HasValue && visitData.StartDate.Value.Date <= userDetail.LastLogIn.Value.Date && userDetail.LastLogIn.Value.Date <= now.Date && userDetail.LogOnCount > 1
                            : userDetail.LastLogIn.HasValue && userDetail.LastLogIn.Value.Date <= now.Date && userDetail.LogOnCount > 1;
                    }
                    return isUserCreateDateCompleted && isUserAccess;
                case WebsiteTourCode.Search:
                case WebsiteTourCode.Sources:
                    return isUserCreateDateCompleted && userDetail.LogOnCount < 20;
                case WebsiteTourCode.Newsletters:
                    return IsUserAccessWebsiteTour(userId, now, WebsiteTourCode.Dossiers);
                case WebsiteTourCode.InfoPanel:
                    return IsEligibleForInfoPanelAutoTrigger(userDetail, isUserCreateDateCompleted);
                default:
                    return isUserCreateDateCompleted;
            }
        }

        /// <summary>
        /// Determines whether User is eligible for information panel automatic trigger.
        /// </summary>
        /// <param name="userDetail">The user detail.</param>
        /// <param name="isUserCreatedRecently">User is created not more than 30 days ago</param>
        /// <returns>
        /// True if User is eligible for information panel automatic trigger; otherwise, False.
        /// </returns>
        private bool IsEligibleForInfoPanelAutoTrigger(AppUser userDetail, bool isUserCreatedRecently)
        {
            return ((isUserCreatedRecently && userDetail.LogOnCount < 3) || (userDetail.LastLogIn.HasValue && userDetail.CurrentLogIn.HasValue && (userDetail.CurrentLogIn.Value - userDetail.LastLogIn.Value).TotalDays >= 30) || (userDetail.LastLogOnBySso.HasValue && userDetail.CurrentLogIn.HasValue && (userDetail.CurrentLogIn.Value - userDetail.LastLogOnBySso.Value).TotalDays >= 30)) && HasUserClickedInfoPanel(userDetail.UserID);
        }

        /// <summary>
        /// Determines whether pinned item in personal homepage the specified user identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// True if is pinned item in personal homepage the specified user identifier otherwise false.
        /// </returns>
        private bool IsPinnedItemInPersonalHomepage(int userId)
        {
            return _websiteTourUnitOfWork.HomepageAwarenessRepository.GetHomepageAwarenessCount(userId) > 0 || _websiteTourUnitOfWork.HomepageDossierRepository.GetAddedDossierOnHomepageCount(userId) > 0 ||
                    _websiteTourUnitOfWork.HomepageBronnenRepository.GetAddedSourceOnHomepageCount(userId, _subSiteInformation.GetSiteByCode(SubSiteCode).ID) > 0 ||
                    _websiteTourUnitOfWork.HomepageAwarenessRepository.GetPinnedCustomFilterCountForUser(userId) > 0 || _websiteTourUnitOfWork.HomepageRssFeedRepository.GetRssFeedsCount(userId) > 0;
        }

        /// <summary>
        /// Determines whether alert exist the specified user identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// True if alert exist the specified user identifier; otherwise, false.
        /// </returns>
        private bool IsAlertExist(int userId)
        {
            return _websiteTourUnitOfWork.AlertRepository.GetAlertsCountByUserId(userId) > 0;
        }

        /// <summary>
        /// Determines whether dossier exist the specified user identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// True if dossier exist the specified user identifier otherwise, false.
        /// </returns>
        private bool IsDossierExist(int userId)
        {
            return _websiteTourUnitOfWork.DossierRepository.GetCountOfDossiersByUserId(userId) > 0;
        }

        /// <summary>
        /// Determines whether is user access website tour the specified user identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="now">The now.</param>
        /// <param name="websiteTourCode">The website tour code.</param>
        /// <returns>
        /// True if is user access website tour the specified user identifier otherwise, false.
        /// </returns>
        private bool IsUserAccessWebsiteTour(int userId, DateTime now, string websiteTourCode)
        {
            var tour = _websiteTourRepository.GetActiveTourByCode(websiteTourCode);
            if (tour == null) { return false; }
            var visitData = _websiteTourVisitRepository.GetVisitByUserId(userId, tour.Id);
            if (visitData == null || tour.StartDate.Date > now.Date) { return false; }
            var hasAccess = visitData.HasRecord && visitData.StartDate.HasValue && !visitData.EndDate.HasValue
                ? visitData.StartDate.Value.Date <= now.Date.AddDays(-3)
                : visitData.HasRecord && visitData.EndDate.HasValue && visitData.EndDate.Value.Date <= now.Date.AddDays(-3);
            return hasAccess;
        }

        /// <summary>
        /// Determines whether has user clicked information panel the specified user identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// True if has user clicked information panel the specified user identifier otherwise, false.
        /// </returns>
        public bool HasUserClickedInfoPanel(int userId)
        {
            var solrConfiguration = new SolrConfiguration(SolrUrlProvider.GetUsageLogUrl(SubSiteCode), ConfigurationParameter.SolrRequestTimeout);
            var queryBuilder = new QueryBuilder(new SolrFieldQuery(AppUsageIndex.UserId, userId.ToString(CultureInfo.InvariantCulture)))
            {
                Rows = 0,
                Fields = new[] { AppUsageIndex.EventId },
                FilterQueries = new List<ISolrQuery>
                {
                    new SolrFieldQuery(AppUsageIndex.EventId, EventType.InfoPanelClick.ToString(CultureInfo.InvariantCulture))
                }
            };
            var result = _solrSearcher.Search(solrConfiguration, queryBuilder);
            return result?.NumberFound == 0;
        }

        /// <summary>
        /// Determines whether has user accessed website tour the specified website tour code.
        /// </summary>
        /// <param name="websiteTourCode">The website tour code.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        ///  True if has user accessed website tour the specified website tour code otherwise, false.
        /// </returns>
        private bool HasUserAccessedWebsiteTour(string websiteTourCode, int userId)
        {
            var tour = _websiteTourRepository.GetActiveTourByCode(websiteTourCode);
            if (tour == null) { return true; }
            var visitData = _websiteTourVisitRepository.GetVisitByUserId(userId, tour.Id);
            return visitData != null && !visitData.HasRecord;
        }

        #endregion
    }
}