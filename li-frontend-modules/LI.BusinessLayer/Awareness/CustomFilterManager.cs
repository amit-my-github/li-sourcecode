using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.PersonalHomepage;
using LI.Core.Common.Constants;
using LI.Core.Common.Enums;
using LI.Core.Extensions;
using LI.Data.Entity;
using LI.Data.Entity.DTO;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.Awareness;
using LI.Model.BusinessModel.Search;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;

namespace LI.BusinessLayer.Awareness
{
    /// <summary>
    /// Custom filter manager class
    /// </summary>
    public class CustomFilterManager : BusinessBase, ICustomFilterManager
    {
        #region Member variables

        /// <summary>
        /// The custom filter manager unit of work
        /// </summary>
        private readonly ICustomFilterManagerUnitOfWork _customFilterManagerUnitOfWork;

        /// <summary>
        /// The custom filter authorization
        /// </summary>
        private readonly ICustomFilterAuthorization _customFilterAuthorization;

        /// <summary>
        /// The application user repository
        /// </summary>
        private readonly IAppUserRepository _appUserRepository;

        /// <summary>
        /// The custom filter notification sender
        /// </summary>
        private readonly ICustomFilterNotificationSender _customFilterNotificationSender;

        /// <summary>
        /// The user preferences repository
        /// </summary>
        private readonly IUserPreferencesRepository _userPreferencesRepository;

        /// <summary>
        /// The awareness widget manager
        /// </summary>
        private readonly IAwarenessWidgetManager _awarenessWidgetManager;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="CustomFilterManager" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="customFilterManagerUnitOfWork">The custom filter manager unit of work.</param>
        /// <param name="customFilterAuthorization">The custom filter authorization.</param>
        /// <param name="appUserRepository">The application user repository.</param>
        /// <param name="customFilterNotificationSender">The custom filter notification sender.</param>
        /// <param name="userPreferencesRepository">The user preferences repository.</param>
        /// <param name="awarenessWidgetManager">The awareness widget manager.</param>
        public CustomFilterManager(string subSiteCode, ICustomFilterManagerUnitOfWork customFilterManagerUnitOfWork, ICustomFilterAuthorization customFilterAuthorization, IAppUserRepository appUserRepository, ICustomFilterNotificationSender customFilterNotificationSender, IUserPreferencesRepository userPreferencesRepository, IAwarenessWidgetManager awarenessWidgetManager)
        {
            _customFilterManagerUnitOfWork = customFilterManagerUnitOfWork;
            _customFilterAuthorization = customFilterAuthorization;
            _appUserRepository = appUserRepository;
            _customFilterNotificationSender = customFilterNotificationSender;
            _userPreferencesRepository = userPreferencesRepository;
            _awarenessWidgetManager = awarenessWidgetManager;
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
            _customFilterNotificationSender.SubSiteCode = subSiteCode;
            _customFilterAuthorization.SubSiteCode = subSiteCode;
            _awarenessWidgetManager.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _customFilterNotificationSender.UiCultureCode = uiCultureCode;
            _customFilterAuthorization.UiCultureCode = uiCultureCode;
            _awarenessWidgetManager.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Deletes custom filter.
        /// </summary>
        /// <param name="customFilterId">The custom filter identifier.</param>
        public void Delete(int customFilterId)
        {
            _customFilterManagerUnitOfWork.HomepageAwarenessRepository.DeleteByCustomFilterId(customFilterId);
            _customFilterManagerUnitOfWork.HomepageTemplateAwarenessRepository.DeleteByCustomFilterId(customFilterId);
            _customFilterManagerUnitOfWork.PreSelectionProfilesRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            var profileData = _customFilterManagerUnitOfWork.PreSelectionProfilesRepository.GetCustomFilterById(customFilterId);
            var preselectionProfileData = string.Empty;
            var profileCompanyId = 0;
            if (profileData != null)
            {
                profileCompanyId = profileData.CompanyId;
                preselectionProfileData = PastPreSelectionProfileDataXml.Generate(profileData.ProfileData, profileData.TextFilterData);
            }
            _customFilterManagerUnitOfWork.AlertRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            var alertProfileMapping = _customFilterManagerUnitOfWork.AlertRepository.GetAlertProfileMappingData(customFilterId);
            if (alertProfileMapping.HasData())
            {
                UpdateAlertData(alertProfileMapping, preselectionProfileData, profileCompanyId, customFilterId);
            }
            _customFilterManagerUnitOfWork.SharePreSelectionProfilesRepository.DeleteByCustomFilterId(customFilterId);
            _customFilterManagerUnitOfWork.SharePreSelectionProfileDepartmentRepository.DeleteByCustomFilterId(customFilterId);
            _customFilterManagerUnitOfWork.PreSelectionProfilesRepository.UpdateByCustomFilterId(customFilterId);
        }

        /// <summary>
        /// Saves the alert custom filter mapping.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="preSelectionIdentifiers">The pre selection identifier ids.</param>
        /// <param name="alertId">The alert identifier.</param>
        public void SaveAlertCustomFilterMapping(SaveAlertRequest request, ICollection<int> preSelectionIdentifiers, int alertId)
        {
            if (request != null)
            {
                if (preSelectionIdentifiers.HasItem() && (string.Equals(request.SearchType, Core.Common.Constants.SearchType.Basic, StringComparison.OrdinalIgnoreCase) || string.Equals(request.SearchType, Core.Common.Constants.SearchType.Comprehensive, StringComparison.OrdinalIgnoreCase)))
                {
                    if (request.IsEditSearchProfile)
                    {
                        var customFilters = _customFilterManagerUnitOfWork.AlertPreSelectionProfileMappingRepository.GetCustomFilterIds(alertId);
                        if (customFilters.HasItem())
                        {
                            var newCustomFilterIds = preSelectionIdentifiers.Except(customFilters).ToList();
                            var removeCustomFilterIds = customFilters.Except(preSelectionIdentifiers).ToList();
                            if (newCustomFilterIds.HasItem())
                            {
                                _customFilterManagerUnitOfWork.AlertPreSelectionProfileMappingRepository.SaveAlertCustomFilterMapping(alertId, newCustomFilterIds);
                            }
                            if (removeCustomFilterIds.HasItem())
                            {
                                _customFilterManagerUnitOfWork.AlertPreSelectionProfileMappingRepository.DeleteCustomFilterMappings(alertId, removeCustomFilterIds);
                            }
                        }
                        else
                        {
                            _customFilterManagerUnitOfWork.AlertPreSelectionProfileMappingRepository.SaveAlertCustomFilterMapping(alertId, preSelectionIdentifiers);
                        }
                    }
                    else
                    {
                        _customFilterManagerUnitOfWork.AlertPreSelectionProfileMappingRepository.SaveAlertCustomFilterMapping(alertId, preSelectionIdentifiers);
                    }
                }
                else if (request.IsEditSearchProfile)
                {
                    var customFilterIds = _customFilterManagerUnitOfWork.AlertPreSelectionProfileMappingRepository.GetCustomFilterIds(alertId);
                    if (customFilterIds.HasItem())
                    {
                        _customFilterManagerUnitOfWork.AlertPreSelectionProfileMappingRepository.DeleteAlertCustomFilterMapping(alertId);
                    }
                }
            }
        }

        /// <summary>
        /// Updates the alert data.
        /// </summary>
        /// <param name="alertProfileMapping">The alert profile mapping.</param>
        /// <param name="preSelectionProfileData">The pre selection profile data.</param>
        /// <param name="profileCompanyId">The profile company identifier.</param>
        /// <param name="customFilterId">The custom filter identifier.</param>
        private void UpdateAlertData(DataSet alertProfileMapping, string preSelectionProfileData, int profileCompanyId, int customFilterId)
        {
            var pastDataHistory = new Dictionary<int, string>();
            var pastExternalHistory = new Dictionary<int, bool>();
            foreach (DataRow dr in alertProfileMapping.Tables[0].Rows)
            {
                var updatedPastPreSelectionProfileData = dr["PastPreselectionProfileData"].ToString();
                if (pastDataHistory.ContainsKey(Convert.ToInt32(dr["ID"], CultureInfo.InvariantCulture)))
                {
                    updatedPastPreSelectionProfileData = pastDataHistory[Convert.ToInt32(dr["ID"], CultureInfo.InvariantCulture)];
                }
                if (!string.IsNullOrWhiteSpace(preSelectionProfileData))
                {
                    updatedPastPreSelectionProfileData = !string.IsNullOrWhiteSpace(updatedPastPreSelectionProfileData)
                        ? updatedPastPreSelectionProfileData.Insert(updatedPastPreSelectionProfileData.IndexOf("</PastProfiles>", StringComparison.Ordinal), preSelectionProfileData)
                        : "<PastProfiles>" + preSelectionProfileData + "</PastProfiles>";
                }
                var isExternal = (profileCompanyId != Convert.ToInt32(dr["CompId"], CultureInfo.InvariantCulture)) || (dr["IsExternalPreSelectionProfileUsed"] != DBNull.Value && Convert.ToBoolean(dr["IsExternalPreSelectionProfileUsed"], CultureInfo.InvariantCulture)) || pastExternalHistory.ContainsKey(Convert.ToInt32(dr["ID"], CultureInfo.InvariantCulture));
                _customFilterManagerUnitOfWork.AlertRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
                _customFilterManagerUnitOfWork.AlertRepository.UpdateAlertData(updatedPastPreSelectionProfileData, isExternal, Convert.ToInt32(dr["Id"], CultureInfo.InvariantCulture));
                _customFilterManagerUnitOfWork.AlertRepository.DeleteAlertPreSelectionProfileMapping(Convert.ToInt32(dr["Id"], CultureInfo.InvariantCulture), customFilterId);

                if (pastDataHistory.ContainsKey(Convert.ToInt32(dr["Id"], CultureInfo.InvariantCulture)))
                {
                    pastDataHistory[Convert.ToInt32(dr["Id"], CultureInfo.InvariantCulture)] = updatedPastPreSelectionProfileData;
                }
                else
                {
                    pastDataHistory.Add(Convert.ToInt32(dr["Id"], CultureInfo.InvariantCulture), updatedPastPreSelectionProfileData);
                }
                if (isExternal && !pastExternalHistory.ContainsKey(Convert.ToInt32(dr["Id"], CultureInfo.InvariantCulture)))
                {
                    pastExternalHistory.Add(Convert.ToInt32(dr["Id"], CultureInfo.InvariantCulture), true);
                }
            }
        }

        /// <summary>
        /// Deletes the custom filter.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Return response status
        /// </returns>
        public string DeleteCustomFilter(DeleteCustomFilterRequest requestData)
        {
            if (requestData != null)
            {
                if (!_customFilterAuthorization.AuthorizeMultipleCustomFilters(requestData.UserId, requestData.CompanyId, requestData.CustomFilterIds))
                {
                    return ResponseStatus.NoAccess;
                }
                var customFilterData = _customFilterManagerUnitOfWork.PreSelectionProfilesRepository.GetPreSelectionProfileList(requestData.CustomFilterIds);
                _appUserRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
                foreach (var customFilterDetail in customFilterData)
                {
                    if (requestData.UserId == customFilterDetail.UserID)
                    {
                        DataSet userEmail = null;
                        var sharingInformation = _customFilterManagerUnitOfWork.PreSelectionProfilesRepository.GetSharingInformation(customFilterDetail.ID);
                        if (sharingInformation.SharingType == SharingTypes.Group || sharingInformation.SharingType == SharingTypes.Company)
                        {
                            userEmail = _appUserRepository.GetUserEmails(sharingInformation.SharingType, requestData.UserId, requestData.CompanyId, customFilterDetail.ID);
                        }
                        DeletePreSelectionProfileBySharedUser(customFilterDetail.ID, true, 0);
                        if (requestData.IsSendNotificationEmailToSharedUsers && userEmail.HasData())
                        {
                            var sharedUserEmails = userEmail?.Tables[0].AsEnumerable().Select(p => p.Field<string>("Email")).ToList();
                            _customFilterNotificationSender.MailToSharedUsers(customFilterDetail.ID, sharedUserEmails);
                        }
                    }
                    else
                    {
                        DeletePreSelectionProfileBySharedUser(customFilterDetail.ID, false, requestData.UserId);
                    }
                }
            }
            return ResponseStatus.Success;
        }

        /// <summary>
        /// Deletes the pre selection profile.
        /// </summary>
        /// <param name="profileId">The profile identifier.</param>
        /// <param name="isDeletedByOwner">if set to <c>true</c> [is deleted by owner].</param>
        /// <param name="requestedByUserId">The requested by user identifier.</param>
        private void DeletePreSelectionProfileBySharedUser(int profileId, bool isDeletedByOwner, int requestedByUserId)
        {
            _customFilterManagerUnitOfWork.SharePreSelectionProfileDepartmentRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            var customFilterData = _customFilterManagerUnitOfWork.PreSelectionProfilesRepository.GetPreSelectionProfileData(profileId);
            var preSelectionProfileData = "";
            var profileCompanyId = 0;
            if (customFilterData != null)
            {
                profileCompanyId = customFilterData.CompanyId;
                string metaFilterData = null;
                string textFilterData = null;
                if (customFilterData.ProfileData != null)
                {
                    metaFilterData = customFilterData.ProfileData;
                }
                if (customFilterData.TextFilterData != null)
                {
                    textFilterData = customFilterData.TextFilterData;
                }
                preSelectionProfileData = PastPreSelectionProfileDataXml.Generate(metaFilterData, textFilterData);
            }
            var alertProfileMappingData = _customFilterManagerUnitOfWork.AlertRepository.GetAlertProfileMappingData(profileId);
            if (alertProfileMappingData.HasData())
            {
                var pastDataHistory = new Dictionary<int, string>();
                var pastExtHistory = new Dictionary<int, bool>();
                foreach (DataRow dataRow in alertProfileMappingData.Tables[0].Rows)
                {
                    var pastPreselectionProfileData = dataRow.Field<string>("PastPreselectionProfileData");
                    if (pastDataHistory.ContainsKey(dataRow.Field<int>("Id")))
                    {
                        pastPreselectionProfileData = pastDataHistory[dataRow.Field<int>("Id")];
                    }
                    if (!string.IsNullOrWhiteSpace(preSelectionProfileData))
                    {
                        pastPreselectionProfileData = string.IsNullOrWhiteSpace(pastPreselectionProfileData)
                            ? "<PastProfiles>" + preSelectionProfileData + "</PastProfiles>"
                            : pastPreselectionProfileData.Insert(pastPreselectionProfileData.IndexOf("</PastProfiles>", StringComparison.Ordinal), preSelectionProfileData);
                    }
                    var isExternal = false;
                    if (profileCompanyId != dataRow.Field<int>("CompId"))
                    {
                        isExternal = true;
                    }
                    else if (dataRow.Field<bool>("IsExternalPreSelectionProfileUsed"))
                    {
                        isExternal = true;
                    }
                    else if (pastExtHistory.ContainsKey(dataRow.Field<int>("Id")))
                    {
                        isExternal = true;
                    }
                    _customFilterManagerUnitOfWork.AlertRepository.UpdateAlertData(pastPreselectionProfileData, isExternal, dataRow.Field<int>("Id"));
                    _customFilterManagerUnitOfWork.AlertRepository.DeleteAlertPreSelectionProfileMapping(dataRow.Field<int>("Id"), profileId);
                    if (pastDataHistory.ContainsKey(dataRow.Field<int>("ID")))
                    {
                        pastDataHistory[dataRow.Field<int>("ID")] = pastPreselectionProfileData;
                    }
                    else
                    {
                        pastDataHistory.Add(dataRow.Field<int>("ID"), pastPreselectionProfileData);
                    }
                    if (isExternal && !pastExtHistory.ContainsKey(dataRow.Field<int>("ID")))
                    {
                        pastExtHistory.Add(dataRow.Field<int>("ID"), true);
                    }
                }
            }
            if (isDeletedByOwner)
            {
                _customFilterManagerUnitOfWork.HomepageAwarenessRepository.DeleteByCustomFilterId(profileId);
                _customFilterManagerUnitOfWork.HomepageTemplateAwarenessRepository.DeleteCustomFilter(profileId);
                _customFilterManagerUnitOfWork.SharePreSelectionProfilesRepository.DeleteByCustomFilterId(profileId);
                _customFilterManagerUnitOfWork.SharePreSelectionProfileDepartmentRepository.DeleteByCustomFilterId(profileId);
                _customFilterManagerUnitOfWork.PreSelectionProfilesRepository.UpdateByCustomFilterId(profileId);
            }
            else
            {
                _customFilterManagerUnitOfWork.HomepageAwarenessRepository.DeleteByCustomFilterId(profileId, requestedByUserId);
                _customFilterManagerUnitOfWork.SharePreSelectionProfileRepository.Delete(profileId, requestedByUserId);
                var sharingDetails = _customFilterManagerUnitOfWork.SharePreSelectionProfileDepartmentRepository.GetSharePreSelectionProfileDepartmentData(requestedByUserId, profileId);
                if (sharingDetails.HasData() && sharingDetails.Tables.Count > 1 && sharingDetails.Tables[0].Rows.Count > 0 && sharingDetails.Tables[1].Rows.Count > 0 && (sharingDetails.Tables[0].Rows[0].Field<int>("CT") > 0 || sharingDetails.Tables[1].Rows[0].Field<int>("SharingType") == SharingTypes.Company))
                {
                    _customFilterManagerUnitOfWork.SharePreSelectionProfilesRepository.AddExcludeSharingData(profileId, requestedByUserId);
                }
            }
        }

        /// <summary>
        /// Gets the custom filter profile data.
        /// </summary>
        /// <param name="customFilterId">The custom filter identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns Custom filter profile data
        /// </returns>
        public CustomFilterProfile GetCustomFilterProfileData(int customFilterId, int userId)
        {
            var customFilterProfile = new CustomFilterProfile();
            var customFilterData = _customFilterManagerUnitOfWork.PreSelectionProfilesRepository.GetCustomFilterById(customFilterId);
            if (customFilterData != null)
            {
                var preSelectionProfileDTO = new PreSelectionProfileDTO
                {
                    AwarenessId = customFilterId,
                    UserID = userId,
                    CompanyId = _appUserRepository.GetCompanyId(userId) ?? 0
                };
                if (!_customFilterAuthorization.AuthorizeCustomFilter(preSelectionProfileDTO, CustomFilterAuthorizationMode.WriteAccess))
                {
                    customFilterProfile.Status = ResponseStatus.NoAccess;
                    return customFilterProfile;
                }
                customFilterProfile.Name = customFilterData.Name;
                if (!string.IsNullOrWhiteSpace(customFilterData.ProfileData))
                {
                    customFilterProfile.ProfileDataFromNewSearch = customFilterData.ProfileData;
                }
                if (!string.IsNullOrWhiteSpace(customFilterData.TextFilterData))
                {
                    var filterData = JsonConvert.DeserializeObject<Dictionary<int, TextFilterData>>(customFilterData.TextFilterData);
                    var textFilters = new List<TextFilter>();
                    if (filterData != null && filterData.Count > 0)
                    {
                        foreach (var textFilter in filterData.Values)
                        {
                            textFilters.Add(new TextFilter
                            {
                                SearchText = textFilter.SearchText,
                                NotText = textFilter.NotText,
                                ThesaurusOption = textFilter.ThesaurusOption,
                                IsExtendedSearch = textFilter.IsExtendedSearch
                            });
                        }
                    }
                    customFilterProfile.TextFilterData.AddRange(textFilters);
                }
                customFilterProfile.Status = ResponseStatus.Success;
            }
            else
            {
                customFilterProfile.Status = ResponseStatus.NotFound;
            }

            return customFilterProfile;
        }

        /// <summary>
        /// Updates the custom filter profile data.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns the Status.
        /// </returns>
        public string UpdateCustomFilterProfileData(CustomFilterRequest requestData)
        {
            if (requestData != null)
            {
                var preSelectionProfileDTO = new PreSelectionProfileDTO
                {
                    AwarenessId = requestData.Id ?? 0,
                    UserID = requestData.UserId,
                    CompanyId = requestData.CompanyId
                };
                if (!_customFilterAuthorization.AuthorizeCustomFilter(preSelectionProfileDTO, CustomFilterAuthorizationMode.WriteAccess))
                {
                    return ResponseStatus.NoAccess;
                }
                var customFilterData = new PreSelectionProfile
                {
                    ID = requestData.Id ?? 0
                };
                if (!string.IsNullOrWhiteSpace(requestData.ProfileData))
                {
                    customFilterData.ProfileData = requestData.ProfileData;
                }
                if (requestData.TextFilterData.HasItem())
                {
                    var textFilterData = GetTextFilters(requestData.TextFilterData);
                    if (textFilterData.HasItem())
                    {
                        customFilterData.TextFilterData = JsonConvert.SerializeObject(textFilterData);
                    }
                }
                _customFilterManagerUnitOfWork.PreSelectionProfilesRepository.UpdateCustomFilterProfileData(customFilterData.ID, customFilterData.ProfileData, customFilterData.TextFilterData);
                AddUnpinnedAwarenessOnHomepage(requestData.UserId, requestData.Id ?? 0, AwarenessFixFilterType.CustomFilter);
            }
            return ResponseStatus.Success;
        }

        /// <summary>
        /// Gets the text filters.
        /// </summary>
        /// <param name="textFilters">The text filters.</param>
        /// <returns>
        /// Returns the text filters
        /// </returns>
        private static Dictionary<int, TextFilterData> GetTextFilters(ICollection<TextFilter> textFilters)
        {
            var filters = new Dictionary<int, TextFilterData>();
            if (textFilters != null && textFilters.HasItem())
            {
                foreach (var filterData in textFilters)
                {
                    filters.Add(filters.Count + 1, new TextFilterData { SearchText = filterData.SearchText, NotText = filterData.NotText, ThesaurusOption = filterData.ThesaurusOption, IsExtendedSearch = filterData.IsExtendedSearch });
                }
            }
            return filters;
        }

        /// <summary>
        /// Adds the un pinned awareness on homepage.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="awarenessId">The awareness identifier.</param>
        /// <param name="awarenessType">Type of the awareness.</param>
        private void AddUnpinnedAwarenessOnHomepage(int userId, int awarenessId, string awarenessType)
        {
            if (userId > 0 && awarenessId > 0 && !string.IsNullOrWhiteSpace(awarenessType) && _userPreferencesRepository.GetShowSuggestionPreference(userId))
            {
                var homepageAwareness = new HomepageAwareness
                {
                    UserId = userId,
                    AwarenessId = awarenessId,
                    AwarenessType = awarenessType,
                    IsPinned = false,
                    ModifiedDate = DateTime.Now
                };
                _awarenessWidgetManager.AddUnpinnedAwareness(homepageAwareness, false);
            }
        }

        #endregion

    }
}
