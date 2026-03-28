using AutoMapper;
using LI.BusinessLayer.Awareness;
using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Logging.Data;
using LI.BusinessLayer.Search.Navigation;
using LI.BusinessLayer.SubSite;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.PersonalHomepage;
using LI.Core.Common.Enums;
using LI.Core.Extensions;
using LI.Data.Entity;
using LI.Data.Entity.DTO;
using LI.Data.Repository.PersonalHomepage;
using LI.Model.BusinessModel.Awareness;
using LI.Model.BusinessModel.PersonalHomepage;
using LI.Model.BusinessModel.Search;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Xml.Linq;
using ILogger = LI.BusinessLayer.Logging.ILogger;

namespace LI.BusinessLayer.PersonalHomepage
{
    /// <summary>
    /// Awareness widget manager class
    /// </summary>
    public class AwarenessWidgetManager : BusinessBase, IAwarenessWidgetManager
    {
        #region Member variables

        /// <summary>
        /// The _alert authorization
        /// </summary>
        private readonly IAlertAuthorization _alertAuthorization;

        /// <summary>
        /// The sub-site information
        /// </summary>
        private readonly ISubSiteInformation _subSiteInformation;

        /// <summary>
        /// The logger
        /// </summary>
        private readonly ILogger _log;

        /// <summary>
        /// The alert search information parser
        /// </summary>
        private readonly IAlertSearchInformationParser _alertSearchInformationParser;

        /// <summary>
        /// The awareness widget unit of work
        /// </summary>
        private readonly IAwarenessWidgetUnitOfWork _awarenessWidgetUnitOfWork;

        /// <summary>
        /// The breadcrumb text generator
        /// </summary>
        private readonly IBreadcrumbTextGenerator _breadcrumbTextGenerator;

        /// <summary>
        /// The awareness sent provider
        /// </summary>
        private readonly IAwarenessSentProvider _awarenessSentProvider;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="AwarenessWidgetManager" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="awarenessWidgetUnitOfWork">The awareness widget unit of work.</param>
        /// <param name="alertAuthorization">The alert authorization.</param>
        /// <param name="subSiteInformation">The sub site information.</param>
        /// <param name="log">The log.</param>
        /// <param name="alertSearchInformationParser">The alert search information parser.</param>
        /// <param name="breadcrumbTextGenerator">The breadcrumb text generator.</param>
        /// <param name="awarenessSentProvider">The awareness sent provider.</param>
        public AwarenessWidgetManager(string subSiteCode, IAwarenessWidgetUnitOfWork awarenessWidgetUnitOfWork, IAlertAuthorization alertAuthorization, ISubSiteInformation subSiteInformation, ILogger log, IAlertSearchInformationParser alertSearchInformationParser, IBreadcrumbTextGenerator breadcrumbTextGenerator, IAwarenessSentProvider awarenessSentProvider)
        {
            _awarenessWidgetUnitOfWork = awarenessWidgetUnitOfWork;
            _alertAuthorization = alertAuthorization;
            _subSiteInformation = subSiteInformation;
            _log = log;
            _alertSearchInformationParser = alertSearchInformationParser;
            _breadcrumbTextGenerator = breadcrumbTextGenerator;
            _awarenessSentProvider = awarenessSentProvider;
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
            _log.SubSiteCode = subSiteCode;
            _alertSearchInformationParser.SubSiteCode = subSiteCode;
            _breadcrumbTextGenerator.SubSiteCode = subSiteCode;
            _awarenessSentProvider.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _log.UiCultureCode = uiCultureCode;
            _alertSearchInformationParser.UiCultureCode = uiCultureCode;
            _breadcrumbTextGenerator.UiCultureCode = uiCultureCode;
            _awarenessSentProvider.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Checks the maximum limit status for awareness.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Return max limit status for awareness
        /// </returns>
        public string CheckMaxLimitStatusForAwareness(int userId)
        {
            var alReadyAddedSourceCount = GetAwarenessCountOnHomepage(userId);
            return alReadyAddedSourceCount >= ConfigurationParameter.MaxPinnedAwarenessOnHomepage ? ResponseStatus.MaxLimitReached : ResponseStatus.Success;
        }

        /// <summary>
        /// Gets the awareness count on homepage.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Return awareness count
        /// </returns>
        public int GetAwarenessCountOnHomepage(int userId)
        {
            return _awarenessWidgetUnitOfWork.HomepageAwarenessRepository.GetHomepageAwarenessCount(userId);
        }

        /// <summary>
        /// Adds the awareness on homepage.
        /// </summary>
        /// <param name="homepageAwareness">The homepage awareness.</param>
        public void AddAwarenessOnHomepage(HomepageAwareness homepageAwareness)
        {
            _awarenessWidgetUnitOfWork.HomepageAwarenessRepository.AddAwarenessOnHomepage(homepageAwareness);
        }

        /// <summary>
        /// Adds the unpinned awareness.
        /// </summary>
        /// <param name="homepageAwareness">The homepage awareness.</param>
        /// <param name="isEditAwarenessOnHomepage">if set to <c>true</c> is edit awareness on homepage.</param>
        public void AddUnpinnedAwareness(HomepageAwareness homepageAwareness, bool isEditAwarenessOnHomepage)
        {
            if (homepageAwareness == null || _awarenessWidgetUnitOfWork.HomepageAwarenessRepository.IsUnpinnedAwarenessDeleted(homepageAwareness)) return;
            if (_awarenessWidgetUnitOfWork.HomepageAwarenessRepository.IsAwarenessExistOnHomepage(homepageAwareness.AwarenessId, homepageAwareness.AwarenessType, homepageAwareness.UserId))
            {
                _awarenessWidgetUnitOfWork.HomepageAwarenessRepository.UpdateAwarenessOnHomepage(homepageAwareness, isEditAwarenessOnHomepage);
            }
            else
            {
                if (CheckMaxLimitStatusForUnpinnedAwareness(homepageAwareness.UserId, homepageAwareness.AwarenessType) == ResponseStatus.MaxLimitReached)
                {
                    _awarenessWidgetUnitOfWork.HomepageAwarenessRepository.UpdateUnpinnedItem(homepageAwareness);
                }
                else
                {
                    AddAwarenessOnHomepage(homepageAwareness);
                    LogApplicationUsageForUnpinnedAwareness(homepageAwareness);
                }
            }
        }

        /// <summary>
        /// Adds the un pinned awareness on homepage.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="awarenessId">The awareness identifier.</param>
        /// <param name="awarenessType">Type of the awareness.</param>
        public void AddUnpinnedAwarenessOnHomepage(int userId, int awarenessId, string awarenessType)
        {
            if (userId > 0 && awarenessId > 0 && !string.IsNullOrWhiteSpace(awarenessType) && _awarenessWidgetUnitOfWork.UserPreferencesRepository.GetShowSuggestionPreference(userId))
            {
                var homepageAwareness = new HomepageAwareness
                {
                    UserId = userId,
                    AwarenessId = awarenessId,
                    AwarenessType = awarenessType,
                    IsPinned = false,
                    ModifiedDate = DateTime.Now
                };
                AddUnpinnedAwareness(homepageAwareness, false);
            }
        }

        /// <summary>
        /// Removes the unused unpinned items.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        public void RemoveUnusedUnpinnedItems(int userId, int companyId)
        {
            var awarenessIds = _awarenessWidgetUnitOfWork.HomepageAwarenessRepository.RemoveUnusedUnpinnedAwarenessItems(userId);
            if (awarenessIds != null && awarenessIds.Count > 0)
            {
                var pinnedUnpinnedAwarenessFromHomepageRequest = new PinnedUnpinnedAwarenessFromHomepageRequest { UserId = userId, CompanyId = companyId };
                foreach (var awarenessId in awarenessIds)
                {
                    pinnedUnpinnedAwarenessFromHomepageRequest.AwarenessId = awarenessId;
                    LogApplicationUsage(pinnedUnpinnedAwarenessFromHomepageRequest, true);
                }
            }

        }

        /// <summary>
        /// Gets the awareness to add on homepage.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns add awareness to homepage response
        /// </returns>
        public AddAwarenessToHomepageResponse GetAwarenessToAddOnHomepage(int userId)
        {
            AddAwarenessToHomepageResponse response = null;
            if (userId > 0)
            {
                response = new AddAwarenessToHomepageResponse();
                var alreadyAddedAwareness = _awarenessWidgetUnitOfWork.HomepageAwarenessRepository.GetHomepageAwarenessCount(userId);
                if (alreadyAddedAwareness >= ConfigurationParameter.MaxPinnedAwarenessOnHomepage)
                {
                    response.Status = ResponseStatus.MaxLimitReached;
                }
                else
                {
                    var subsiteId = _subSiteInformation.GetSiteByCode(SubSiteCode).ID;
                    response.AddToHomepageAwarenessListResponse = GetAwarenessToAddOnHomepage(userId, subsiteId);
                    response.Status = ResponseStatus.Success;
                }
            }
            return response;
        }

        /// <summary>
        /// Gets the awareness for homepage.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns awareness for homepage
        /// </returns>
        public ICollection<HomepageAwarenessItem> GetAwarenessForHomepage(int userId, int companyId)
        {
            RemoveUnusedUnpinnedItems(userId, companyId);
            _awarenessWidgetUnitOfWork.AlertRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            var alerts = _awarenessWidgetUnitOfWork.AlertRepository.GetAwarenessDataForHomepage(userId, _subSiteInformation.GetSiteByCode(SubSiteCode).ID);
            if (alerts.HasData())
            {
                var homepageAwareness = new List<HomepageAwarenessItem>();
                foreach (DataRow alert in alerts.Tables[0].Rows)
                {
                    var awareness = new HomepageAwarenessItem
                    {
                        AwarenessId = alert.Field<int>("AwarenessId"),
                        HomepageAwarenessId = alert.Field<int>("HomepageAwarenessId"),
                        Name = alert.Field<string>("Name"),
                        IsPinned = alert.Field<bool>("IsPinned"),
                        SearchType = alert.Field<string>("SearchType")
                    };
                    homepageAwareness.Add(awareness);
                }
                return homepageAwareness.OrderBy(x => x.Name).ToList();
            }
            return Enumerable.Empty<HomepageAwarenessItem>().ToList();
        }

        /// <summary>
        /// Adds the awareness on personal homepage.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns status
        /// </returns>
        public string AddAwarenessOnPersonalHomepage(AddAwarenessOnHomepageRequest request)
        {
            var status = ResponseStatus.NoAccess;
            if (request != null && _alertAuthorization.AuthorizeAlertAccess(request.UserId, request.AwarenessItems, AlertAuthorizationMode.Access))
            {
                foreach (var alertId in request.AwarenessItems)
                {
                    var alreadyAddedAwareness = _awarenessWidgetUnitOfWork.HomepageAwarenessRepository.GetHomepageAwarenessCount(request.UserId);
                    if (alreadyAddedAwareness >= ConfigurationParameter.MaxPinnedAwarenessOnHomepage)
                    {
                        status = ResponseStatus.MaxAwarenessForHomepageLimitReached;
                    }
                    else
                    {
                        var homepageAwareness = new HomepageAwareness
                        {
                            UserId = request.UserId,
                            AwarenessId = alertId,
                            AwarenessType = AwarenessFixFilterType.Alert,
                            IsPinned = request.IsPinned,
                            ModifiedDate = DateTime.Now
                        };
                        AddAwarenessOnHomepage(homepageAwareness);
                        AddHomepageAwarenessLog(request);
                        status = ResponseStatus.Success;
                    }
                }
            }

            return status;
        }

        /// <summary>
        /// Changes the awareness status on personal homepage.
        /// </summary>
        /// <param name="pinnedUnpinnedAwarenessFromHomepageRequest">The pinned unpinned awareness from homepage request.</param>
        /// <returns>
        /// Returns status
        /// </returns>
        public string ChangeAwarenessStatusOnPersonalHomepage(PinnedUnpinnedAwarenessFromHomepageRequest pinnedUnpinnedAwarenessFromHomepageRequest)
        {
            if (pinnedUnpinnedAwarenessFromHomepageRequest == null || !AuthorizeAlertAccess(pinnedUnpinnedAwarenessFromHomepageRequest))
            {
                return ResponseStatus.NoAccess;
            }
            if (!pinnedUnpinnedAwarenessFromHomepageRequest.IsPinned)
            {
                var alreadyAddedAwareness = _awarenessWidgetUnitOfWork.HomepageAwarenessRepository.GetHomepageAwarenessCount(pinnedUnpinnedAwarenessFromHomepageRequest.UserId);
                if (alreadyAddedAwareness >= ConfigurationParameter.MaxPinnedAwarenessOnHomepage)
                {
                    return ResponseStatus.MaxLimitReached;
                }
            }
            else
            {
                pinnedUnpinnedAwarenessFromHomepageRequest.IsDeleted = true;
            }
            var pinnedUnpinnedAwarenessFromHomepageRequestData = Mapper.Map<PinnedUnpinnedAwarenessFromHomepageRequest, HomepageAwareness>(pinnedUnpinnedAwarenessFromHomepageRequest);
            _awarenessWidgetUnitOfWork.HomepageAwarenessRepository.ChangePinnedAwarenessStatusOfPersonalHomepage(pinnedUnpinnedAwarenessFromHomepageRequestData);
            LogApplicationUsage(pinnedUnpinnedAwarenessFromHomepageRequest, false);
            return ResponseStatus.Success;
        }

        /// <summary>
        /// Gets the awareness execution details.
        /// </summary>
        /// <param name="awarenessId">The awareness identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns awareness execution details.
        /// </returns>
        public AwarenessExecutionDetails GetAwarenessExecutionDetails(int awarenessId, int userId)
        {
            AwarenessExecutionDetails executeAlert = null;
            if (awarenessId > 0 && userId > 0 && _alertAuthorization.AuthorizeAlertAccess(userId, new List<int> { awarenessId }, AlertAuthorizationMode.Access))
            {
                var alertDetails = _awarenessWidgetUnitOfWork.AlertRepository.GetAlertDetailsForExecute(awarenessId);
                if (alertDetails != null)
                {
                    executeAlert = new AwarenessExecutionDetails
                    {
                        AwarenessId = alertDetails.ID,
                        SearchType = alertDetails.SearchType,
                        SendAlertEmail = alertDetails.SendAlertEmail,
                        ViewId = GetLatestViewIdForAlert(awarenessId, userId),
                        LastSearchDate = GetLastSearchDate(alertDetails, userId)
                    };
                    if (string.Equals(executeAlert.SearchType, Core.Common.Constants.SearchType.Dossier, StringComparison.OrdinalIgnoreCase))
                    {
                        var alertInfo = Mapper.Map<XElement, Model.BusinessModel.Awareness.AlertSearchInformation>(XElement.Parse(alertDetails.SearchInfo));
                        if (alertInfo.DossierId > 0)
                        {
                            executeAlert.SearchType = _awarenessWidgetUnitOfWork.DossierRepository.IsDossierCollectionType(alertInfo.DossierId) ? Core.Common.Constants.SearchType.Collection : alertDetails.SearchType;
                        }
                    }
                }
            }
            return executeAlert;
        }

        /// <summary>
        /// Gets the filters.
        /// </summary>
        /// <param name="searchInformation">The search information.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns filters
        /// </returns>
        public ICollection<string> GetFilters(string searchInformation, int userId)
        {
            var filters = new List<string>();
            var advanceFilters = JsonConvert.DeserializeObject<List<AdvanceFilter>>(searchInformation);
            _breadcrumbTextGenerator.UserId = userId;
            foreach (var advanceFilter in advanceFilters)
            {
                _breadcrumbTextGenerator.Filters.AddRange(advanceFilter.Filters);
                filters.Add(_breadcrumbTextGenerator.GetBreadcrumbText());
                _breadcrumbTextGenerator.Filters.Clear();
            }
            return filters;
        }

        /// <summary>
        /// Determines whether is awareness added  on homepage the specified request.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>returns response of is awareness added on home page</returns>
        public AddAwarenessOnHomepageResponse CheckAwarenessAddedOnHomepage(AddAwarenessOnHomepageRequest request)
        {
            var response = new AddAwarenessOnHomepageResponse();
            if (request != null)
            {
                if (!_alertAuthorization.AuthorizeAlertAccess(request.UserId, request.AwarenessItems, AlertAuthorizationMode.Access))
                {
                    response.Status = ResponseStatus.NoAccess;
                    return response;
                }
                var siteId = _subSiteInformation.GetSiteByCode(SubSiteCode).ID;
                var alertInformation = _awarenessWidgetUnitOfWork.AlertRepository.GetAlertsData(request.AwarenessItems, siteId);
                var alreadyExistAwareness = CheckAwarenessAlreadyExist(request.UserId, request.AwarenessItems, siteId);
                var alreadyExistAwarenessCount = alreadyExistAwareness?.Count ?? 0;
                var homepageAwarenessCount = _awarenessWidgetUnitOfWork.HomepageAwarenessRepository.GetHomepageAwarenessCount(request.UserId);
                if (homepageAwarenessCount + (request.AwarenessItems.Count - alreadyExistAwarenessCount) > ConfigurationParameter.MaxPinnedAwarenessOnHomepage)
                {
                    response.Status = ResponseStatus.MaxLimitReached;
                    return response;
                }
                response.IsAddAwarenessOnHomepage.AddRange(alertInformation.Where(p => alreadyExistAwareness != null && alreadyExistAwareness.Contains(p.ID)).Select(p => new IsItemAddOnHomepageResponse
                {
                    Id = p.ID,
                    Name = p.Name,
                    Status = ResponseStatus.AlreadyExist
                }).ToList());
                response.IsAddAwarenessOnHomepage.AddRange((alreadyExistAwarenessCount > 0 ? alertInformation.Where(p => alreadyExistAwareness != null && !alreadyExistAwareness.Contains(p.ID)) : alertInformation).Select(p => new IsItemAddOnHomepageResponse
                {
                    Id = p.ID,
                    Name = p.Name,
                    Status = ResponseStatus.Confirm
                }).ToList());
            }

            return response;
        }

        /// <summary>
        /// Removes the awareness from homepage.
        /// </summary>
        /// <param name="removeAwarenessFromHomepageRequest">The remove awareness from homepage request.</param>
        /// <returns>
        /// Returns status for removing awareness from homepage.
        /// </returns>
        public string RemoveAwarenessFromHomepage(RemoveAwarenessFromHomepageRequest removeAwarenessFromHomepageRequest)
        {
            if (removeAwarenessFromHomepageRequest != null && removeAwarenessFromHomepageRequest.UserId > 0 && removeAwarenessFromHomepageRequest.AlertId > 0)
            {
                var appUserDetails = _awarenessWidgetUnitOfWork.AppUserRepository.GetBasicInformation(removeAwarenessFromHomepageRequest.UserId);
                var homepageAlertId = _awarenessWidgetUnitOfWork.HomepageAwarenessRepository.GetPinnedHomepageItemId(removeAwarenessFromHomepageRequest.UserId, removeAwarenessFromHomepageRequest.AlertId, AwarenessFixFilterType.Alert);
                if (homepageAlertId > 0)
                {
                    var pinnedUnpinnedAwarenessFromHomepageRequest = new PinnedUnpinnedAwarenessFromHomepageRequest
                    {
                        UserId = removeAwarenessFromHomepageRequest.UserId,
                        CompanyId = appUserDetails.CompID,
                        AwarenessId = removeAwarenessFromHomepageRequest.AlertId,
                        AwarenessType = AwarenessFixFilterType.Alert,
                        Department = appUserDetails.Department,
                        FunctionArea = appUserDetails.FunctionArea,
                        HomepageAwarenessId = homepageAlertId,
                        IsPinned = true
                    };
                    return ChangeAwarenessStatusOnPersonalHomepage(pinnedUnpinnedAwarenessFromHomepageRequest);
                }
            }

            return null;
        }

        /// <summary>
        /// Checks the awareness already exist.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="alertIds">The alert ids.</param>
        /// <param name="siteId">The site identifier.</param>
        /// <returns>
        /// Returns the alert id.
        /// </returns>
        private ICollection<int> CheckAwarenessAlreadyExist(int userId, ICollection<int> alertIds, int siteId)
        {
            _awarenessWidgetUnitOfWork.AlertRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            var alertData = _awarenessWidgetUnitOfWork.AlertRepository.GetAwarenessDataForHomepage(userId, siteId);
            return alertData.HasData() ? alertData.Tables[0].AsEnumerable().Where(x => { var isPinned = x.Field<bool>("IsPinned"); var isDeleted = x.Field<bool?>("IsDeleted"); return (isDeleted == null || (!isDeleted.Value)) && isPinned && alertIds.Contains(x.Field<int>("AwarenessId")); }).Select(x => x.Field<int>("AwarenessId")).ToList() : new List<int>();
        }

        /// <summary>
        /// Authorizes the alert access.
        /// </summary>
        /// <param name="pinnedUnpinnedAwarenessFromHomepageRequest">The pinned unpinned awareness from homepage request.</param>
        /// <returns>
        /// Returns authorization status</returns>
        private bool AuthorizeAlertAccess(PinnedUnpinnedAwarenessFromHomepageRequest pinnedUnpinnedAwarenessFromHomepageRequest)
        {
            return _alertAuthorization.AuthorizeAlertAccess(pinnedUnpinnedAwarenessFromHomepageRequest.UserId, new List<int> { pinnedUnpinnedAwarenessFromHomepageRequest.AwarenessId }, AlertAuthorizationMode.Access);
        }

        /// <summary>
        /// Application usage log.
        /// </summary>
        /// <param name="pinnedUnpinnedAwarenessFromHomepageRequest">The pinned unpinned awareness from homepage request.</param>
        /// <param name="isAutomaticUnpinnedRemovalEvent">Set to true if is automatic unpinned removal event else false.</param>
        private void LogApplicationUsage(PinnedUnpinnedAwarenessFromHomepageRequest pinnedUnpinnedAwarenessFromHomepageRequest, bool isAutomaticUnpinnedRemovalEvent)
        {
            var applicationUsageLogData = new ApplicationUsageLog
            {
                EventId = isAutomaticUnpinnedRemovalEvent ? EventType.PhpAutomaticUnpinnedItemRemoved : CheckPinnedORunPinned(pinnedUnpinnedAwarenessFromHomepageRequest.IsPinned),
                UserId = pinnedUnpinnedAwarenessFromHomepageRequest.UserId,
                CompanyId = pinnedUnpinnedAwarenessFromHomepageRequest.CompanyId,
                ChangesMade = string.Format(CultureInfo.InvariantCulture, "<phpdetails><itemtype>{0}</itemtype><itemid>{1}</itemid></phpdetails>", ItemType.Awareness, pinnedUnpinnedAwarenessFromHomepageRequest.AwarenessId),
                Timestamp = DateTime.Now,
                SubSiteId = _subSiteInformation.GetSiteByCode(SubSiteCode).ID,
                LanguageCode = UiCultureCode
            };
            if (!isAutomaticUnpinnedRemovalEvent)
            {
                applicationUsageLogData.Department = pinnedUnpinnedAwarenessFromHomepageRequest.Department;
                applicationUsageLogData.FunctionArea = pinnedUnpinnedAwarenessFromHomepageRequest.FunctionArea;
            }
            _log.LogApplicationUsage(applicationUsageLogData);
        }

        /// <summary>
        /// Application usage log.
        /// </summary>
        /// <param name="unpinnedAwarenessFromHomepageRequest">The unpinned awareness from homepage request.</param>
        private void LogApplicationUsageForUnpinnedAwareness(HomepageAwareness unpinnedAwarenessFromHomepageRequest)
        {
            var companyId = _awarenessWidgetUnitOfWork.AppUserRepository.GetCompanyIdByUserId(unpinnedAwarenessFromHomepageRequest.UserId);
            var phpItemType = string.Equals(unpinnedAwarenessFromHomepageRequest.AwarenessType, AwarenessType.Alert, StringComparison.OrdinalIgnoreCase) ? ItemType.Awareness : ItemType.CustomFilter;
            var applicationUsageLogdata = new ApplicationUsageLog
            {
                EventId = EventType.PhpUnpinnedItem,
                UserId = unpinnedAwarenessFromHomepageRequest.UserId,
                CompanyId = companyId,
                ChangesMade = string.Format(CultureInfo.InvariantCulture, "<phpdetails><itemtype>{0}</itemtype><itemid>{1}</itemid></phpdetails>", phpItemType, unpinnedAwarenessFromHomepageRequest.AwarenessId),
                Timestamp = DateTime.Now,
                SubSiteId = _subSiteInformation.GetSiteByCode(SubSiteCode).ID,
                LanguageCode = UiCultureCode
            };
            _log.LogApplicationUsage(applicationUsageLogdata);
        }

        /// <summary>
        /// Checks the pinned o run pinned.
        /// </summary>
        /// <param name="isPinned">if set to true for is pinned.</param>
        /// <returns>Return pinned or not</returns>
        private static int CheckPinnedORunPinned(bool isPinned)
        {
            return isPinned ? EventType.PhpRemoveItem : EventType.PhpPinnedItem;
        }

        /// <summary>
        /// Checks the maximum limit status for un pinned awareness.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="type">The type.</param>
        /// <returns>Returns status after checking max limit of unpinned awareness</returns>
        private string CheckMaxLimitStatusForUnpinnedAwareness(int userId, string type)
        {
            var alReadyAddedUnpinnedAwarenessCount = _awarenessWidgetUnitOfWork.HomepageAwarenessRepository.GetUnpinnedAwarenessItemCountForUser(userId, type);
            return alReadyAddedUnpinnedAwarenessCount >= ConfigurationParameter.MaxUnpinnedAwarenessOnHomepage ? ResponseStatus.MaxLimitReached : ResponseStatus.Success;
        }

        /// <summary>
        /// Gets the awareness to add on homepage.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="subsiteId">The subsite identifier.</param>
        /// <returns>
        /// Returns list of awareness details for homepage
        /// </returns>
        private ICollection<AddToHomepageAwarenessListResponse> GetAwarenessToAddOnHomepage(int userId, int subsiteId)
        {
            _awarenessWidgetUnitOfWork.AlertRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            var awarenessData = _awarenessWidgetUnitOfWork.AlertRepository.GetAwarenessForHomepage(userId, subsiteId);
            List<AddToHomepageAwarenessListResponse> awarenessHomepage = null;
            if (awarenessData.HasData())
            {
                awarenessHomepage = new List<AddToHomepageAwarenessListResponse>();
                foreach (DataRow item in awarenessData.Tables[0].Rows)
                {
                    var addToHomepageAwarenessListResponse = new AddToHomepageAwarenessListResponse
                    {
                        Id = item.Field<int>("ID"),
                        Name = item.Field<string>("Name")
                    };
                    addToHomepageAwarenessListResponse.AlertInfo.AddRange(_alertSearchInformationParser.Parse(item.Field<string>("SearchInfo"), item.Field<string>("SearchType")));
                    awarenessHomepage.Add(addToHomepageAwarenessListResponse);
                }
            }
            return awarenessHomepage;
        }

        /// <summary>
        /// Adds the homepage awareness log.
        /// </summary>
        /// <param name="request">The request.</param>
        private void AddHomepageAwarenessLog(AddAwarenessOnHomepageRequest request)
        {
            var applicationUsageLogData = new ApplicationUsageLog
            {
                EventId = EventType.PhpAddNewItem,
                UserId = request.UserId,
                CompanyId = request.CompanyId,
                Department = request.Department,
                FunctionArea = request.FunctionArea,
                ChangesMade = "<phpdetails><itemtype>" + ItemType.Awareness + "</itemtype><itemid>" + request.AwarenessItems.ElementAt(0).ToString(CultureInfo.InvariantCulture) + "</itemid></phpdetails>",
                Timestamp = DateTime.Now,
                IsUserDataSet = true,
                SubSiteId = _subSiteInformation.GetSiteByCode(SubSiteCode).ID,
                LanguageCode = UiCultureCode
            };
            _log.LogApplicationUsage(applicationUsageLogData);
        }

        /// <summary>
        /// Gets the latest view identifier for alert.
        /// </summary>
        /// <param name="awarenessId">The awareness identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns latest view identifier.
        /// </returns>
        public string GetLatestViewIdForAlert(int awarenessId, int userId)
        {
            return _awarenessSentProvider.GetLatestViewIdForAlert(awarenessId, userId);
        }

        /// <summary>
        /// Gets the alert last search date.
        /// </summary>
        /// <param name="alertInfo">The alert information.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns alert last search date
        /// </returns>
        private DateTime GetLastSearchDate(AlertDTO alertInfo, int userId)
        {
            var dateCreatedOrModified = alertInfo.CriteriaModifiedOn.HasValue && alertInfo.CriteriaModifiedOn.Value > alertInfo.DateCreated ? alertInfo.CriteriaModifiedOn.Value : alertInfo.DateCreated;
            dateCreatedOrModified = alertInfo.LastSearchDate.HasValue && alertInfo.LastSearchDate.Value > dateCreatedOrModified ? alertInfo.LastSearchDate.Value : dateCreatedOrModified;
            var lastView = _awarenessWidgetUnitOfWork.AwarenessSentRepository.GetLatestViewId(userId, alertInfo.ID);
            var response = !string.IsNullOrWhiteSpace(lastView?.ViewId) ? _awarenessSentProvider.GetAwarenessLastTimeChecked(lastView.ViewId) : _awarenessSentProvider.GetOldAwarenessLastTimeChecked(userId, alertInfo.ID);
            var timeChecked = response.HasValue && response.Value > dateCreatedOrModified ? response.Value.AddMilliseconds(1) : dateCreatedOrModified;
            return timeChecked;
        }


        #endregion
    }
}
