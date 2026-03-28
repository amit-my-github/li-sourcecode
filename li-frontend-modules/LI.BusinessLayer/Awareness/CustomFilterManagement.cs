using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Logging;
using LI.BusinessLayer.PersonalHomepage;
using LI.Core.Common.Constants;
using LI.Core.Common.Enums;
using LI.Core.Extensions;
using LI.Data.Entity;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.Search;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace LI.BusinessLayer.Awareness
{
    /// <summary>
    /// Custom filter management class
    /// </summary>
    /// <seealso cref="BusinessBase" />
    /// <seealso cref="ICustomFilterManagement" />
    public class CustomFilterManagement : BusinessBase, ICustomFilterManagement
    {
        #region Member variables

        /// <summary>
        /// The custom filter authorization
        /// </summary>
        private readonly ICustomFilterAuthorization _customFilterAuthorization;

        /// <summary>
        /// The awareness widget manager
        /// </summary>
        private readonly IAwarenessWidgetManager _awarenessWidgetManager;

        /// <summary>
        /// The logger
        /// </summary>
        private readonly ILogger _logger;

        /// <summary>
        /// The custom filter manager unit of work
        /// </summary>
        private readonly ICustomFilterManagerUnitOfWork _customFilterManagerUnitOfWork;

        #endregion

        #region Constructors & Finalizers
        /// <summary>
        /// Initializes a new instance of the <see cref="CustomFilterManagement"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="customFilterManagerUnitOfWork">The custom filter manager unit of work.</param>
        /// <param name="customFilterAuthorization">The custom filter authorization.</param>
        /// <param name="logger">The logger.</param>
        /// <param name="awarenessWidgetManager">The awareness widget manager.</param>
        public CustomFilterManagement(string subSiteCode, ICustomFilterManagerUnitOfWork customFilterManagerUnitOfWork, ICustomFilterAuthorization customFilterAuthorization, ILogger logger, IAwarenessWidgetManager awarenessWidgetManager)
        {
            _customFilterManagerUnitOfWork = customFilterManagerUnitOfWork;
            _customFilterAuthorization = customFilterAuthorization;
            _awarenessWidgetManager = awarenessWidgetManager;
            _logger = logger;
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
            _customFilterAuthorization.SubSiteCode = subSiteCode;
            _awarenessWidgetManager.SubSiteCode = subSiteCode;
            _logger.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _customFilterAuthorization.UiCultureCode = uiCultureCode;
            _awarenessWidgetManager.UiCultureCode = uiCultureCode;
            _logger.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Saves the custom filter.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>Return the status</returns>
        public string SaveCustomFilter(CustomFilterRequest requestData)
        {
            if (requestData != null)
            {
                if (requestData.Id.HasValue && !_customFilterAuthorization.Authenticate(requestData.UserId, requestData.Id.Value, requestData.CompanyId, CustomFilterAuthorizationMode.WriteAccess))
                {
                    return ResponseStatus.NoAccess;
                }
                if (!requestData.Id.HasValue && _customFilterManagerUnitOfWork.PreSelectionProfilesRepository.GetCustomFilterCountByUser(requestData.UserId) >= ConfigurationParameter.MaxCustomFilters)
                {
                    return ResponseStatus.MaxLimitReached;
                }
                var customFilterData = new PreSelectionProfile
                {
                    Name = requestData.Name,
                    Remarks = requestData.Remarks,
                    SortingPrio = requestData.SortingPriority
                };
                if (!requestData.GroupId.HasValue && !string.IsNullOrWhiteSpace(requestData.GroupName))
                {
                    _customFilterManagerUnitOfWork.PreSelectionProfileGroupRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
                    var preSelectionGroupData = _customFilterManagerUnitOfWork.PreSelectionProfileGroupRepository.GetPreSelectionProfileGroup(requestData.GroupName.Trim());
                    if (preSelectionGroupData != null && preSelectionGroupData.Tables.Count > 0 && preSelectionGroupData.Tables[0].Rows.Count > 0)
                    {
                        customFilterData.GroupID = preSelectionGroupData.Tables[0].Rows[0].Field<int>("ID");
                    }
                    else
                    {
                        customFilterData.GroupID = _customFilterManagerUnitOfWork.PreSelectionProfileGroupRepository.Save(new PreselectionProfileGroup { Name = requestData.GroupName.Trim(), SortingPrio = requestData.GroupSortingPriority ?? 0 });
                    }
                }
                else if (requestData.GroupId.HasValue)
                {
                    _customFilterManagerUnitOfWork.PreSelectionProfileGroupRepository.UpdateCustomFilterGroupSortingPriority(requestData.GroupId.Value, requestData.GroupSortingPriority ?? 0);
                    customFilterData.GroupID = requestData.GroupId.Value;
                }
                if (!string.IsNullOrWhiteSpace(requestData.ProfileData))
                {
                    customFilterData.ProfileData = requestData.ProfileData;
                }
                var preSelectionProfileTextFilter = ConvertTextFilterToPreSelectionProfileTextFilter(requestData.TextFilterData);
                if (preSelectionProfileTextFilter.HasItem())
                {
                    customFilterData.TextFilterData = JsonConvert.SerializeObject(preSelectionProfileTextFilter);
                }
                if (!requestData.Id.HasValue)
                {
                    customFilterData.UserID = requestData.UserId;
                    customFilterData.CreateDate = DateTime.Now;
                    customFilterData.SharingType = SharingTypes.Private;
                    customFilterData.ID = _customFilterManagerUnitOfWork.PreSelectionProfilesRepository.AddCustomFilter(customFilterData);
                    LogCustomFilterCreation(customFilterData);
                }
                else
                {
                    customFilterData.ID = requestData.Id.Value;
                    customFilterData.LastUpdateDate = DateTime.Now;
                    _customFilterManagerUnitOfWork.PreSelectionProfilesRepository.UpdateCustomFilter(customFilterData, requestData.IsOverwrite);
                }
                if (customFilterData.ID > 0 && requestData.CustomFilterSiteMapping.HasItem())
                {
                    var siteMappings = requestData.CustomFilterSiteMapping.Select(site => new PreSelectionProfileSiteMapping { PreSelectionProfileID = customFilterData.ID, SiteID = site }).ToList();
                    SavePreSelectionProfileSiteMapping(siteMappings, requestData.CustomFilterSiteMapping, customFilterData.ID);
                }
                AddUnPinnedAwarenessOnHomepage(requestData.UserId, customFilterData.ID);
                return ResponseStatus.Success;
            }
            return ResponseStatus.Failure;
        }

        /// <summary>
        /// Saves the pre selection profile site mapping.
        /// </summary>
        /// <param name="preSelectionProfileSiteMapping">The pre selection profile site mapping.</param>
        /// <param name="siteIds">The site ids.</param>
        /// <param name="profileId">The profile identifier.</param>
        public void SavePreSelectionProfileSiteMapping(ICollection<PreSelectionProfileSiteMapping> preSelectionProfileSiteMapping, ICollection<int> siteIds, int profileId)
        {
            if (preSelectionProfileSiteMapping != null && preSelectionProfileSiteMapping.Count > 0)
            {
                if (siteIds != null && siteIds.Count > 0)
                {
                    var preSelectionProfiles = _customFilterManagerUnitOfWork.PreSelectionProfilesRepository.GetPreSelectionProfileSiteMappings(siteIds, profileId);
                    if (preSelectionProfiles != null && preSelectionProfiles.Count > 0)
                    {
                        _customFilterManagerUnitOfWork.PreSelectionProfilesRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
                        _customFilterManagerUnitOfWork.PreSelectionProfilesRepository.DeletePreSelectionProfileSiteMappings(preSelectionProfiles);
                        AddPastPreSelectionProfileData(profileId, preSelectionProfiles.Select(data => data.SiteID).ToList());
                    }
                }
                foreach (var preSelectionProfile in preSelectionProfileSiteMapping)
                {
                    var profileSiteMapping = _customFilterManagerUnitOfWork.PreSelectionProfilesRepository.GetProfileSiteMapping(preSelectionProfile.SiteID, preSelectionProfile.PreSelectionProfileID);
                    if (profileSiteMapping == null)
                    {
                        _customFilterManagerUnitOfWork.PreSelectionProfilesRepository.AddProfileSiteMapping(preSelectionProfile);
                    }
                }
            }
        }

        /// <summary>
        /// Adds the past pre selection profile data.
        /// </summary>
        /// <param name="profileId">The profile identifier.</param>
        /// <param name="siteIds">The site ids.</param>
        private void AddPastPreSelectionProfileData(int profileId, ICollection<int> siteIds)
        {
            var preSelectionProfileData = string.Empty;
            var preSelectionProfile = _customFilterManagerUnitOfWork.PreSelectionProfilesRepository.GetCustomFilterById(profileId);
            if (preSelectionProfile != null)
            {
                preSelectionProfileData = PastPreSelectionProfileDataXml.Generate(preSelectionProfile.ProfileData, preSelectionProfile.TextFilterData);
            }
            if (siteIds != null && siteIds.Count > 0)
            {
                foreach (var siteId in siteIds)
                {
                    var alertDetails = _customFilterManagerUnitOfWork.AlertRepository.GetAlertMappingDetails(siteId, profileId);
                    if (alertDetails != null && alertDetails.Count > 0)
                    {
                        var pastDataHistory = new Dictionary<int, string>();
                        var pastExternalHistory = new Dictionary<int, bool>();
                        foreach (var item in alertDetails)
                        {
                            var updatedPastPreSelectionProfileData = item.PastPreselectionProfileData;
                            if (pastDataHistory.ContainsKey(item.ID))
                            {
                                updatedPastPreSelectionProfileData = pastDataHistory[item.ID];
                            }
                            if (!string.IsNullOrWhiteSpace(preSelectionProfileData))
                            {
                                updatedPastPreSelectionProfileData = string.IsNullOrWhiteSpace(updatedPastPreSelectionProfileData)
                                    ? "<PastProfiles>" + preSelectionProfileData + "</PastProfiles>"
                                    : updatedPastPreSelectionProfileData.Insert(updatedPastPreSelectionProfileData.IndexOf("</PastProfiles>", StringComparison.Ordinal), preSelectionProfileData);
                            }
                            var isExternal = false;
                            if (preSelectionProfile != null && preSelectionProfile.CompanyId != item.CompanyId)
                            {
                                isExternal = true;
                            }
                            else if (item.IsExternalPreSelectionProfileUsed)
                            {
                                isExternal = true;
                            }
                            else if (pastExternalHistory.ContainsKey(item.ID))
                            {
                                isExternal = true;
                            }
                            _customFilterManagerUnitOfWork.AlertRepository.UpdatePastPreSelectionProfile(item.ID, siteId, isExternal, updatedPastPreSelectionProfileData);
                            _customFilterManagerUnitOfWork.AlertPreSelectionProfileMappingRepository.DeleteCustomFilterMapping(item.ID, profileId);
                            if (pastDataHistory.ContainsKey(item.ID))
                            {
                                pastDataHistory[item.ID] = updatedPastPreSelectionProfileData;
                            }
                            else
                            {
                                pastDataHistory.Add(item.ID, updatedPastPreSelectionProfileData);
                            }
                            if (isExternal && !pastExternalHistory.ContainsKey(item.ID))
                            {
                                pastExternalHistory.Add(item.ID, true);
                            }
                        }
                    }
                }

            }
        }

        /// <summary>
        /// Adds the un pinned awareness on homepage.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="customFilterId">The customFilterId identifier.</param>
        private void AddUnPinnedAwarenessOnHomepage(int userId, int customFilterId)
        {
            if (_customFilterManagerUnitOfWork.UserPreferencesRepository.GetShowSuggestionPreference(userId))
            {
                var homepageAwareness = new HomepageAwareness
                {
                    UserId = userId,
                    AwarenessId = customFilterId,
                    AwarenessType = AwarenessFixFilterType.CustomFilter,
                    IsPinned = false,
                    ModifiedDate = DateTime.Now
                };
                _awarenessWidgetManager.AddUnpinnedAwareness(homepageAwareness, false);
            }
        }

        /// <summary>
        /// Logs the custom filter creation.
        /// </summary>
        /// <param name="customFilterData">The custom filter data.</param>
        private void LogCustomFilterCreation(PreSelectionProfile customFilterData)
        {
            var data = new Logging.Data.ApplicationUsageLog
            {
                EventId = EventType.CustomFilterCreated,
                UserId = customFilterData.UserID,
                ChangesMade = string.Concat("CustomFilterId:", customFilterData.ID),
                LanguageCode = UiCultureCode
            };
            _logger.LogApplicationUsage(data);
        }

        /// <summary>
        /// Converts the text filter to pre selection profile text filter.
        /// </summary>
        /// <param name="textFilters">The text filters.</param>
        /// <returns>Return the text filter dictionary data</returns>
        private static Dictionary<int, TextFilterData> ConvertTextFilterToPreSelectionProfileTextFilter(ICollection<TextFilter> textFilters)
        {
            var preSelectionProfileTextFilter = new Dictionary<int, TextFilterData>();
            if (textFilters != null && textFilters.Count > 0)
            {
                foreach (var textFilter in textFilters)
                {
                    if (textFilter != null)
                    {
                        var textFilterDetail = new TextFilterData
                        {
                            SearchText = textFilter.SearchText,
                            NotText = textFilter.NotText,
                            ThesaurusOption = textFilter.ThesaurusOption,
                            IsExtendedSearch = textFilter.IsExtendedSearch
                        };
                        preSelectionProfileTextFilter.Add(preSelectionProfileTextFilter.Count + 1, textFilterDetail);
                    }
                }
                return preSelectionProfileTextFilter;
            }
            return preSelectionProfileTextFilter;
        }

        #endregion
    }
}