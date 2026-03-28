using LI.BusinessLayer.Configuration;
using LI.Core.Common.Constants;
using LI.Core.Common.Enums;
using LI.Core.Extensions;
using LI.Data.Entity;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.Awareness;
using LI.Model.BusinessModel.Search;
using LI.Model.BusinessModel.User;
using LI.Resources.Localization;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace LI.BusinessLayer.Awareness
{
    /// <summary>
    /// Custom filter sharing handler class.
    /// </summary>
    public class CustomFilterSharingHandler : BusinessBase, ICustomFilterSharingHandler
    {
        #region Member variables

        /// <summary>
        /// The remove
        /// </summary>
        public const int Remove = 0;

        /// <summary>
        /// The custom filter manager unit of work
        /// </summary>
        private readonly ICustomFilterManagerUnitOfWork _customFilterManagerUnitOfWork;

        /// <summary>
        /// The custom filter mail sender
        /// </summary>
        private readonly ICustomFilterNotificationSender _customFilterNotificationSender;

        /// <summary>
        /// The custom filter authorization
        /// </summary>
        private readonly ICustomFilterAuthorization _customFilterAuthorization;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="CustomFilterSharingHandler"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="customFilterManagerUnitOfWork">The custom filter manager unit of work.</param>
        /// <param name="customFilterNotificationSender">The custom filter notification sender.</param>
        /// <param name="customFilterAuthorization">The custom filter authorization.</param>
        public CustomFilterSharingHandler(string subSiteCode, ICustomFilterManagerUnitOfWork customFilterManagerUnitOfWork, ICustomFilterNotificationSender customFilterNotificationSender, ICustomFilterAuthorization customFilterAuthorization)
        {
            _customFilterManagerUnitOfWork = customFilterManagerUnitOfWork;
            _customFilterNotificationSender = customFilterNotificationSender;
            _customFilterAuthorization = customFilterAuthorization;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Method

        /// <summary>
        /// Called when sub site code changed.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        public override void OnSubSiteCodeChange(string subSiteCode)
        {
            base.OnSubSiteCodeChange(subSiteCode);
            _customFilterNotificationSender.SubSiteCode = subSiteCode;
            _customFilterAuthorization.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _customFilterAuthorization.UiCultureCode = uiCultureCode;
            _customFilterNotificationSender.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Saves the shared custom filter.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>Return the status</returns>
        public string SaveSharedCustomFilter(SharedCustomFilterRequest requestData)
        {
            if (requestData != null)
            {
                var profileName = string.Empty;
                if (!_customFilterAuthorization.Authenticate(requestData.UserId, requestData.ProfileId, requestData.CompanyId, CustomFilterAuthorizationMode.Owner))
                {
                    return ResponseStatus.NoAccess;
                }
                var preSelectionProfileDetail = _customFilterManagerUnitOfWork.PreSelectionProfilesRepository.GetPreSelectionProfile(requestData.ProfileId);
                var sharingType = SharingTypes.Private;
                if (preSelectionProfileDetail != null)
                {
                    if (requestData.UserId != preSelectionProfileDetail.UserID)
                    {
                        return ResponseStatus.NoAccess;
                    }
                    profileName = preSelectionProfileDetail.Name;
                    sharingType = preSelectionProfileDetail.SharingType;
                }
                if (requestData.SharingType == SharingTypes.Group)
                {
                    SaveForGroupUsers(profileName, requestData);
                }
                else if (requestData.SharingType == SharingTypes.Company)
                {
                    SaveForEntireCompany(profileName, requestData);
                }
                else if (requestData.SharingType == SharingTypes.Private)
                {
                    SavePrivate(profileName, requestData, sharingType);
                }
                return ResponseStatus.Success;
            }
            return ResponseStatus.Failure;
        }

        /// <summary>
        /// Gets the shared custom filter details.
        /// </summary>
        /// <param name="profileId">The profile identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>Return the shred custom filter details</returns>
        public SharedCustomFilterResponse GetSharedCustomFilterDetails(int profileId, int companyId, int userId)
        {
            var responseData = new SharedCustomFilterResponse();
            if (profileId > 0 && companyId > 0 && userId > 0 && !_customFilterAuthorization.Authenticate(userId, profileId, companyId, CustomFilterAuthorizationMode.Access))
            {
                responseData.Status = ResponseStatus.NoAccess;
                return responseData;
            }
            var preSelectionProfileDetail = _customFilterManagerUnitOfWork.PreSelectionProfilesRepository.GetPreSelectionProfile(profileId);
            if (preSelectionProfileDetail != null)
            {
                if (companyId > 0)
                {
                    var companyType = _customFilterManagerUnitOfWork.CompanyRepository.GetCompanyType(companyId);
                    if (!string.IsNullOrWhiteSpace(companyType))
                    {
                        responseData.IsUniversity = string.Equals(companyType, CompanyType.University, StringComparison.Ordinal);
                        responseData.IsGovernmentCompany = string.Equals(companyType, CompanyType.Government, StringComparison.Ordinal);
                    }
                }
                responseData.FilterName = preSelectionProfileDetail.Name;
                var remark = preSelectionProfileDetail.Remarks;
                if (!string.IsNullOrWhiteSpace(remark))
                {
                    responseData.Remark = remark;
                }
                var customFilterProfileDetail = _customFilterManagerUnitOfWork.PreSelectionProfilesRepository.GetCustomFilterSharingInfo(profileId);
                if (customFilterProfileDetail != null)
                {
                    responseData.CompanyAccessType = customFilterProfileDetail.CompanyAccessRights;
                    responseData.SharingType = customFilterProfileDetail.SharingType;
                    responseData.SendEmail = customFilterProfileDetail.SendNotification;
                }
                if (profileId > 0 && companyId > 0)
                {
                    responseData.SharingList = GetUserSharingDetails(profileId, companyId).ToList();
                }
            }
            return responseData;
        }

        /// <summary>
        /// Gets the user sharing details.
        /// </summary>
        /// <param name="profileId">The profile identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>Return user sharing details</returns>
        private ICollection<UserSharingData> GetUserSharingDetails(int profileId, int companyId)
        {
            var sharedUserDetails = _customFilterManagerUnitOfWork.SharePreSelectionProfilesRepository.GetCustomFilterSharedUser(profileId, companyId);
            var userSharingDetails = new List<UserSharingData>();
            if (sharedUserDetails != null && sharedUserDetails.Count > 0)
            {
                userSharingDetails.AddRange(sharedUserDetails.Select(item => new UserSharingData
                {
                    UserId = item.UserID,
                    UserName = item.UserFullName,
                    Email = item.Email,
                    ItemType = SharingTypeFilter.User,
                    AccessType = item.AccessRights
                }));
            }
            _customFilterManagerUnitOfWork.PreSelectionProfilesRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            var sharedDepartment = _customFilterManagerUnitOfWork.PreSelectionProfilesRepository.GetDepartment(profileId, companyId);
            if (sharedDepartment.HasData())
            {
                foreach (DataRow dataRow in sharedDepartment.Tables[0].Rows)
                {
                    var displayText = dataRow.Field<string>("DepartmentName");
                    if (string.Equals(displayText, DepartmentType.NoDepartmentv2, StringComparison.OrdinalIgnoreCase))
                    {
                        displayText = TextResourceManager.GetResource(TextResourceKeys.NoDepartmentName, UiCultureCode);
                    }
                    var sharedData = new UserSharingData
                    {
                        Department = dataRow.Field<string>("DepartmentName"),
                        ItemType = SharingTypeFilter.Department,
                        AccessType = dataRow.Field<string>("AccessRights"),
                        DisplayText = displayText
                    };
                    userSharingDetails.Add(sharedData);
                }
            }
            return userSharingDetails.HasItem() ? userSharingDetails.Select(itm => itm).ToList() : userSharingDetails;
        }

        /// <summary>
        /// Saves the in share pre selection profile and mail send.
        /// </summary>
        /// <param name="profileName">Name of the profile.</param>
        /// <param name="users">The temporary users.</param>
        /// <param name="emails">The temporary email.</param>
        /// <param name="requestData">The request data.</param>
        private void SaveInSharePreSelectionProfileAndMailSend(string profileName, ICollection<CustomFilterUserDetail> users, ICollection<CustomFilterEmailDetail> emails, SharedCustomFilterRequest requestData)
        {
            var accessRemove = new List<CustomFilterEmailDetail>();
            var accessAssign = new List<CustomFilterEmailDetail>();
            if (users != null && users.Count > 0)
            {
                UpdatePreSelectionProfile(users, requestData);
                var assign = emails.Where(x => !x.IsRemove).ToList();
                if (assign.Count > 0)
                {
                    accessAssign.AddRange(assign);
                }
                var remove = emails.Where(x => x.IsRemove).ToList();
                if (remove.Count > 0)
                {
                    accessRemove.AddRange(remove);
                }
                SendEmailNotification(requestData, accessAssign, accessRemove, profileName);
            }
            else
            {
                UpdatePreSelectionProfile(users, requestData);
                var removeDataRow = emails.Where(x => x.IsRemove).ToList();
                if (removeDataRow.Count > 0)
                {
                    accessRemove.AddRange(removeDataRow);
                }
                SendEmailNotification(requestData, accessAssign, accessRemove, profileName);
            }
            RemoveAccessForProfile(accessRemove, requestData.ProfileId);
        }

        /// <summary>
        /// Sends the email notification.
        /// </summary>
        /// <param name="requestData">The requestData.</param>
        /// <param name="accessAssign">The access assign.</param>
        /// <param name="accessRemove">The access remove.</param>
        /// <param name="profileName">Name of the profile.</param>
        private void SendEmailNotification(SharedCustomFilterRequest requestData, ICollection<CustomFilterEmailDetail> accessAssign, ICollection<CustomFilterEmailDetail> accessRemove, string profileName)
        {
            if (requestData.SendEmail)
            {
                _customFilterNotificationSender.SendSharingAssignedNotificationMail(accessAssign, requestData.UserName, profileName, string.Empty, requestData.EmailTemplateData?.GlobalPlaceholders);
                _customFilterNotificationSender.SendSharingRemovedNotificationMail(accessRemove, requestData.UserName, profileName, string.Empty, requestData.EmailTemplateData?.GlobalPlaceholders);
            }
        }

        /// <summary>
        /// Updates the pre selection profile.
        /// </summary>
        /// <param name="users">The users.</param>
        /// <param name="requestData">The request data.</param>
        private void UpdatePreSelectionProfile(ICollection<CustomFilterUserDetail> users, SharedCustomFilterRequest requestData)
        {
            var preSelectionProfileRequest = new PreSelectionProfileRequest();
            var userIds = new List<int>();
            var accessRights = new List<string>();
            if (users != null && users.Count > 0)
            {
                var lastCheck = new List<int>();
                var userDetails = users.Where(x => x.AddedFrom != CustomFilterSharingAddedFromType.Department).ToList();
                if (userDetails.Count > 0)
                {
                    foreach (var data in userDetails)
                    {
                        if (!lastCheck.Contains(data.UserId))
                        {
                            accessRights.Add(data.AccessRight == SharingAccessType.Write ? SharingAccessType.Write : SharingAccessType.Read);
                            userIds.Add(data.UserId);
                            lastCheck.Add(data.UserId);
                        }
                    }
                }
                lastCheck.Clear();
                preSelectionProfileRequest.Id = requestData.ProfileId;
                preSelectionProfileRequest.SelectedUsers = userIds;
                preSelectionProfileRequest.SendNotification = requestData.SendEmail;
                preSelectionProfileRequest.SharingType = SharingTypes.Group;
                preSelectionProfileRequest.AccessRights = accessRights;
                UpdatePreSelectionProfileShare(preSelectionProfileRequest);
            }
            else
            {
                preSelectionProfileRequest.Id = requestData.ProfileId;
                preSelectionProfileRequest.SelectedUsers = userIds;
                preSelectionProfileRequest.SendNotification = requestData.SendEmail;
                preSelectionProfileRequest.SharingType = SharingTypes.Group;
                UpdatePreSelectionProfileInformation(preSelectionProfileRequest);
            }
        }

        /// <summary>
        /// Updates the pre selection profile share.
        /// </summary>
        /// <param name="profileData">The profile data.</param>
        private void UpdatePreSelectionProfileShare(PreSelectionProfileRequest profileData)
        {
            UpdatePreSelectionProfileInformation(profileData);
            _customFilterManagerUnitOfWork.SharePreSelectionProfileRepository.DeletePreSelectionProfile(profileData.Id);
            if (profileData.SelectedUsers != null && profileData.SelectedUsers.Count > 0)
            {
                _customFilterManagerUnitOfWork.SharePreSelectionProfilesRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
                _customFilterManagerUnitOfWork.SharePreSelectionProfilesRepository.Save(GetSharePreSelectionProfile(profileData));
            }
        }

        /// <summary>
        /// Gets the share pre selection profile.
        /// </summary>
        /// <param name="profileData">The profile data.</param>
        /// <returns>Return sharePreSelectionProfile</returns>
        private static ICollection<SharePreSelectionProfile> GetSharePreSelectionProfile(PreSelectionProfileRequest profileData)
        {
            var sharePreSelectionProfiles = new List<SharePreSelectionProfile>();
            if (profileData.SelectedUsers != null && profileData.SelectedUsers.Count > 0)
            {
                sharePreSelectionProfiles.AddRange(profileData.SelectedUsers.Select((t, i) => new SharePreSelectionProfile { PreSelectionProfileID = profileData.Id, UserID = profileData.SelectedUsers.ToArray()[i], AccessRights = profileData.AccessRights.ToArray()[i], IsAccess = true }));
            }
            return sharePreSelectionProfiles;
        }

        /// <summary>
        /// Removes the access for profile.
        /// </summary>
        /// <param name="removeData">The remove data.</param>
        /// <param name="profileId">The profile identifier.</param>
        private void RemoveAccessForProfile(ICollection<CustomFilterEmailDetail> removeData, int profileId)
        {
            if (removeData != null && removeData.Count > 0)
            {
                foreach (var data in removeData)
                {
                    DeletePreSelectionDataAndAlertUpdate(profileId, data.UserId, Remove);
                }
            }
        }

        /// <summary>
        /// Saves for entire company.
        /// </summary>
        /// <param name="profileName">Name of the profile.</param>
        /// <param name="requestData">The request data.</param>
        private void SaveForEntireCompany(string profileName, SharedCustomFilterRequest requestData)
        {
            var profileData = new PreSelectionProfileRequest
            {
                SharingType = SharingTypes.Company,
                Id = requestData.ProfileId,
                SendNotification = requestData.SendEmail,
                CompanyAccessType = requestData.CompanyAccessType
            };
            UpdatePreSelectionProfileInformation(profileData);
            if (requestData.SendEmail)
            {
                var emailDetails = GetEmailDetails(requestData, profileData.CompanyAccessType);
                _customFilterNotificationSender.SendSharingAssignedNotificationMail(emailDetails, requestData.UserName, profileName, requestData.Email, requestData.EmailTemplateData?.GlobalPlaceholders);
            }
        }

        /// <summary>
        /// Get email details
        /// </summary>
        /// <param name="requestData"></param>
        /// <param name="companyAccessType"></param>
        /// <returns>Return email details</returns>
        private ICollection<CustomFilterEmailDetail> GetEmailDetails(SharedCustomFilterRequest requestData, string companyAccessType)
        {
            var emailDetails = new List<CustomFilterEmailDetail>();
            _customFilterManagerUnitOfWork.AppUserRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            var companyUserDetails = _customFilterManagerUnitOfWork.AppUserRepository.GetCompanyUsers(requestData.CompanyId, companyAccessType, requestData.UserId);
            if (companyUserDetails.HasData())
            {
                foreach (DataRow dataRow in companyUserDetails.Tables[0].Rows)
                {
                    var data = new CustomFilterEmailDetail
                    {
                        EmailAddress = dataRow.Field<string>("Email"),
                        AccessRight = dataRow.Field<string>("AccessRights")
                    };
                    emailDetails.Add(data);
                }
            }
            return emailDetails;
        }

        /// <summary>
        /// Saves the private.
        /// </summary>
        /// <param name="profileName">Name of the profile.</param>
        /// <param name="requestData">The request data.</param>
        /// <param name="sharingType">The sharingType data.</param>
        private void SavePrivate(string profileName, SharedCustomFilterRequest requestData, int sharingType)
        {
            if (requestData != null)
            {
                var preSelectionProfileRequest = new PreSelectionProfileRequest
                {
                    SharingType = SharingTypes.Private,
                    Id = requestData.ProfileId,
                    SendNotification = requestData.SendEmail,
                    UserId = requestData.UserId
                };
                var emails = _customFilterManagerUnitOfWork.AppUserRepository.GetSharedCustomFilterUserDetails(requestData.ProfileId);
                if (emails != null && requestData.SendEmail)
                {
                    foreach (var email in emails)
                    {
                        _customFilterNotificationSender.SendEmailNotification(requestData.UserName, profileName, requestData.Email, email, requestData.EmailTemplateData.GlobalPlaceholders);
                    }
                }
                var sharedDepartments = _customFilterManagerUnitOfWork.SharePreSelectionProfileDepartmentRepository.GetSharedDepartment(requestData.ProfileId);
                if (sharedDepartments != null && sharedDepartments.Count > 0 && requestData.SendEmail)
                {
                    _customFilterManagerUnitOfWork.AppUserRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
                    var dsSharedDeptUsers = _customFilterManagerUnitOfWork.AppUserRepository.GetShareUserEmailDepartment(sharedDepartments, requestData.UserId, requestData.CompanyId, requestData.ProfileId);
                    foreach (DataRow item in dsSharedDeptUsers.Tables[0].Rows)
                    {
                        _customFilterNotificationSender.SendEmailNotification(requestData.UserName, profileName, requestData.Email, item["email"].ToString(), requestData.EmailTemplateData.GlobalPlaceholders);
                    }
                }
                if (sharingType != SharingTypes.Private)
                {
                    _customFilterManagerUnitOfWork.AppUserRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
                    var companySharingEmail = _customFilterManagerUnitOfWork.AppUserRepository.GetCompanySharingEmailAddress(requestData.UserId, requestData.CompanyId);
                    if (companySharingEmail.HasData() && requestData.SendEmail && !emails.HasItem() && !sharedDepartments.HasItem())
                    {
                        foreach (DataRow item in companySharingEmail.Tables[0].Rows)
                        {
                            _customFilterNotificationSender.SendEmailNotification(requestData.UserName, profileName, requestData.Email, item["email"].ToString(), requestData.EmailTemplateData.GlobalPlaceholders);
                        }
                    }
                }
                UpdatePreSelectionProfileInformation(preSelectionProfileRequest);
            }
        }

        /// <summary>
        /// Updates the pre selection profile information.
        /// </summary>
        /// <param name="preSelProfileData">The pre sel profile data.</param>
        private void UpdatePreSelectionProfileInformation(PreSelectionProfileRequest preSelProfileData)
        {
            if (preSelProfileData.SharingType == SharingTypes.Company)
            {
                DeletePreSelectionDataAndAlertUpdate(preSelProfileData.Id, preSelProfileData.UserId, SharingTypes.Company);
            }
            else if (preSelProfileData.SharingType == SharingTypes.Private)
            {
                DeletePreSelectionDataAndAlertUpdate(preSelProfileData.Id, preSelProfileData.UserId, SharingTypes.Private);
            }
            _customFilterManagerUnitOfWork.PreSelectionProfilesRepository.UpdatePreSelectionProfiles(preSelProfileData.SharingType, preSelProfileData.SendNotification, preSelProfileData.CompanyAccessType, preSelProfileData.Id);
        }

        /// <summary>
        /// Deletes the pre sel data and alert update.
        /// </summary>
        /// <param name="preSelectionProfileId">The pre selection profile identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="sharingType">Type of the sharing.</param>
        private void DeletePreSelectionDataAndAlertUpdate(int preSelectionProfileId, int userId, int sharingType)
        {
            if (sharingType == SharingTypes.Private || sharingType == Remove)
            {
                var preSelectionProfileData = GetPreSelectionProfile(preSelectionProfileId);
                _customFilterManagerUnitOfWork.AlertRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
                var alertProfileMapping = _customFilterManagerUnitOfWork.AlertRepository.GetAlertProfileMapping(preSelectionProfileId, userId, sharingType);
                if (alertProfileMapping != null && alertProfileMapping.Tables[0].Rows.Count > 0)
                {
                    var pastDataHistory = new Dictionary<int, string>();
                    foreach (DataRow dr in alertProfileMapping.Tables[0].Rows)
                    {
                        var updatedPastProfileData = dr.Field<string>("PastPreselectionProfileData");
                        if (pastDataHistory.ContainsKey(dr.Field<int>("ID")))
                        {
                            updatedPastProfileData = pastDataHistory[dr.Field<int>("ID")];
                        }
                        if (!string.IsNullOrWhiteSpace(preSelectionProfileData))
                        {
                            updatedPastProfileData = string.IsNullOrWhiteSpace(updatedPastProfileData)
                                ? "<PastProfiles>" + preSelectionProfileData + "</PastProfiles>"
                                : updatedPastProfileData.Insert(updatedPastProfileData.IndexOf("</PastProfiles>", StringComparison.Ordinal), preSelectionProfileData);
                        }
                        _customFilterManagerUnitOfWork.AlertRepository.UpdatePastPreSelectionProfileData(dr.Field<int>("ID"), updatedPastProfileData);
                        _customFilterManagerUnitOfWork.AlertPreSelectionProfileMappingRepository.DeleteAlertPreSelectionProfileMapping(dr.Field<int>("ID"), preSelectionProfileId);
                        if (pastDataHistory.ContainsKey(dr.Field<int>("ID")))
                        {
                            pastDataHistory[dr.Field<int>("ID")] = updatedPastProfileData;
                        }
                        else
                        {
                            pastDataHistory.Add(dr.Field<int>("ID"), updatedPastProfileData);
                        }
                    }
                }
                AlertUpdate(preSelectionProfileData, preSelectionProfileId, userId, sharingType);
            }
            RemoveSharing(sharingType, preSelectionProfileId, userId);
        }

        /// <summary>
        /// Gets the pre selection profile.
        /// </summary>
        /// <param name="preSelectionProfileId">The pre selection profile identifier.</param>
        /// <returns>Return preSelection Profile</returns>
        private string GetPreSelectionProfile(int preSelectionProfileId)
        {
            var preSelectionProfileData = string.Empty;
            var profileData = _customFilterManagerUnitOfWork.PreSelectionProfilesRepository.GetPreSelectionProfileData(preSelectionProfileId);
            if (profileData != null)
            {
                var metaFilterData = string.Empty;
                var textFilterData = string.Empty;
                if (!string.IsNullOrWhiteSpace(profileData.ProfileData))
                {
                    metaFilterData = profileData.ProfileData;
                }
                if (!string.IsNullOrWhiteSpace(profileData.TextFilterData))
                {
                    textFilterData = profileData.TextFilterData;
                }
                preSelectionProfileData = PastPreSelectionProfileDataXml.Generate(metaFilterData, textFilterData);
            }
            return preSelectionProfileData;
        }

        /// <summary>
        /// Alerts the update.
        /// </summary>
        /// <param name="preSelectionProfileData">The pre selection profile data.</param>
        /// <param name="preSelectionProfileId">The pre selection profile identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="sharingType">Type of the sharing.</param>
        private void AlertUpdate(string preSelectionProfileData, int preSelectionProfileId, int userId, int sharingType)
        {
            _customFilterManagerUnitOfWork.AlertRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            var alertDetails = _customFilterManagerUnitOfWork.AlertRepository.GetAlertDetails(preSelectionProfileId, userId, sharingType);
            if (alertDetails != null && alertDetails.Tables.Count > 0 && alertDetails.Tables[0].Rows.Count > 0)
            {
                var pastDataHistory = new Dictionary<int, string>();
                foreach (DataRow data in alertDetails.Tables[0].Rows)
                {
                    var updatedProfileData = data.Field<string>("PastPreselectionProfileData");
                    if (pastDataHistory.ContainsKey(data.Field<int>("ID")))
                    {
                        updatedProfileData = pastDataHistory[data.Field<int>("ID")];
                    }
                    if (!string.IsNullOrWhiteSpace(preSelectionProfileData))
                    {
                        updatedProfileData = string.IsNullOrWhiteSpace(updatedProfileData)
                            ? "<PastProfiles>" + preSelectionProfileData + "</PastProfiles>"
                            : updatedProfileData.Insert(updatedProfileData.IndexOf("</PastProfiles>", StringComparison.Ordinal), preSelectionProfileData);
                    }
                    _customFilterManagerUnitOfWork.AlertPreSelectionProfileMappingRepository.DeleteAlertPreSelectionProfileMapping(data.Field<int>("ID"), preSelectionProfileId);
                    if (!string.IsNullOrWhiteSpace(updatedProfileData))
                    {
                        _customFilterManagerUnitOfWork.AlertRepository.UpdatePastPreSelectionProfileData(data.Field<int>("ID"), updatedProfileData);
                    }
                    if (!string.IsNullOrWhiteSpace(updatedProfileData))
                    {
                        if (pastDataHistory.ContainsKey(data.Field<int>("ID")))
                        {
                            pastDataHistory[data.Field<int>("ID")] = updatedProfileData;
                        }
                        else
                        {
                            pastDataHistory.Add(data.Field<int>("ID"), updatedProfileData);
                        }
                    }
                }
            }
        }

        /// <summary>
        /// Removes the sharing.
        /// </summary>
        /// <param name="sharingType">Type of the sharing.</param>
        /// <param name="preSelectionProfileId">The pre selection profile identifier.</param>
        /// <param name="userId">The user identifier.</param>
        private void RemoveSharing(int sharingType, int preSelectionProfileId, int userId)
        {
            if (sharingType == Remove)
            {
                _customFilterManagerUnitOfWork.SharePreSelectionProfilesRepository.DeleteByPreSelectionProfileUser(preSelectionProfileId, userId, sharingType);
            }
            else
            {
                _customFilterManagerUnitOfWork.SharePreSelectionProfilesRepository.DeleteSharePreSelectionProfiles(preSelectionProfileId);
                _customFilterManagerUnitOfWork.SharePreSelectionProfileDepartmentRepository.DeletePreSelectionProfileDepartment(preSelectionProfileId);
            }
        }

        /// <summary>
        /// Saves for group users.
        /// </summary>
        /// <param name="profileName">Name of the profile.</param>
        /// <param name="requestData">The request data.</param>
        private void SaveForGroupUsers(string profileName, SharedCustomFilterRequest requestData)
        {
            var emails = new List<CustomFilterEmailDetail>();
            var users = new List<CustomFilterUserDetail>();
            SaveIndividualUsers(requestData, users, emails);
            SaveDepartments(requestData, users, emails);
            SaveInSharePreSelectionProfileAndMailSend(profileName, users, emails, requestData);
        }

        /// <summary>
        /// Save individual users method
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <param name="users">The users.</param>
        /// <param name="emails">The emails.</param>
        private void SaveIndividualUsers(SharedCustomFilterRequest requestData, ICollection<CustomFilterUserDetail> users, ICollection<CustomFilterEmailDetail> emails)
        {
            var userSharingData = new List<UserSharingData>();
            var initialUserDetails = _customFilterManagerUnitOfWork.AppUserRepository.GetSharedUsers(requestData.ProfileId);
            if (requestData.SharingList != null && requestData.SharingList.Count > 0)
            {
                var sharedUserIds = requestData.SharingList.Where(itm => string.Equals(itm.ItemType, SharingTypeFilter.User, StringComparison.OrdinalIgnoreCase)).Select(itm => itm.UserId).ToList();
                if (sharedUserIds.Count > 0)
                {
                    var userDetails = _customFilterManagerUnitOfWork.AppUserRepository.GetUserOfCompanyByUserId(requestData.UserId, sharedUserIds);
                    if (userDetails?.Count > 0)
                    {
                        userSharingData = requestData.SharingList.Where(itm => string.Equals(itm.ItemType, SharingTypeFilter.User, StringComparison.OrdinalIgnoreCase) && userDetails.Contains(itm.UserId)).Select(itm => new UserSharingData { UserId = itm.UserId, AccessType = itm.AccessType, ItemType = itm.ItemType, Department = string.Empty }).ToList();
                    }
                }
            }
            var alertAccessRights = new List<string>();
            if (userSharingData.HasItem())
            {
                foreach (var item in userSharingData)
                {
                    alertAccessRights.Add(item.AccessType == SharingAccessType.Write ? SharingAccessType.Write : SharingAccessType.Read);
                    users.Add(new CustomFilterUserDetail { UserId = item.UserId, AddedFrom = CustomFilterSharingAddedFromType.Individual, AccessRight = item.AccessType });
                    emails.Add(new CustomFilterEmailDetail { UserId = item.UserId, AccessRight = item.AccessType });
                }
            }
            else
            {
                _customFilterManagerUnitOfWork.SharePreSelectionProfilesRepository.DeleteSharedProfileByProfileId(requestData.ProfileId);
            }
            FilteredUsers(users.Select(x => x.UserId).ToList(), alertAccessRights, emails, initialUserDetails);
        }

        /// <summary>
        /// Filtered users.
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        /// <param name="accessRights">The access rights.</param>
        /// <param name="emails">The email.</param>
        /// <param name="initialUserDetails">The initialUserDetails.</param>
        private void FilteredUsers(ICollection<int> userIds, ICollection<string> accessRights, ICollection<CustomFilterEmailDetail> emails, ICollection<LI.Data.Entity.DTO.AppUserDTO> initialUserDetails)
        {
            var userIdForSend = new List<int>();
            var userIdForRemove = new List<int>();
            if (initialUserDetails != null && initialUserDetails.Count > 0)
            {
                if (userIds != null && userIds.Count > 0)
                {
                    var cnt = 0;
                    foreach (var userId in userIds)
                    {
                        if (accessRights != null && accessRights.Count > 0)
                        {
                            var userDetail = initialUserDetails.Where(x => x.UserID == userId && x.AccessRights == accessRights.ToArray()[cnt]).ToList();
                            cnt += 1;
                            if (userDetail.Count == 0)
                            {
                                userIdForSend.Add(userId);
                            }
                        }
                    }
                }
                foreach (var item in initialUserDetails)
                {
                    if (userIds != null && userIds.Count > 0 && Array.IndexOf(userIds.ToArray(), item.UserID) == -1)
                    {
                        userIdForRemove.Add(item.UserID);
                    }
                    else if (userIds == null || userIds.Count == 0)
                    {
                        userIdForRemove.Add(item.UserID);
                    }
                }
            }
            else
            {
                if (userIds != null)
                {
                    userIdForSend.AddRange(userIds);
                }
            }
            AssignAndRemoveUsers(userIdForSend, userIdForRemove, emails);
        }

        /// <summary>
        /// Assign the and remove users.
        /// </summary>
        /// <param name="userIdForSend">The user identifier for send.</param>
        /// <param name="userIdForRemove">The user identifier for remove.</param>
        /// <param name="emails">The emails.</param>
        private void AssignAndRemoveUsers(ICollection<int> userIdForSend, ICollection<int> userIdForRemove, ICollection<CustomFilterEmailDetail> emails)
        {
            AssignedUsers(userIdForSend, emails);
            RemovedUsers(userIdForRemove, emails);
        }

        /// <summary>
        /// Assigned users
        /// </summary>
        /// <param name="userIds"></param>
        /// <param name="usersEmailDetail"></param>
        private void AssignedUsers(ICollection<int> userIds, ICollection<CustomFilterEmailDetail> usersEmailDetail)
        {
            if (userIds != null && userIds.Count > 0)
            {
                _customFilterManagerUnitOfWork.AppUserRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
                var sharedUserEmail = _customFilterManagerUnitOfWork.AppUserRepository.GetUserEmailAdd(userIds);
                if (sharedUserEmail.HasData())
                {
                    foreach (DataRow dataRow in sharedUserEmail.Tables[0].Rows)
                    {
                        var userDetail = usersEmailDetail.Where(x => x.UserId == dataRow.Field<int>("userid")).ToList();
                        if (userDetail.Count > 0)
                        {
                            foreach (var data in userDetail)
                            {
                                data.EmailAddress = dataRow.Field<string>("email");
                                data.IsRemove = false;
                            }
                        }
                    }
                }
            }
        }

        /// <summary>
        /// Removed users.
        /// </summary>
        /// <param name="userIds">The userIds for removed.</param>
        /// <param name="userEmailDetail">The temporary email.</param>
        private void RemovedUsers(ICollection<int> userIds, ICollection<CustomFilterEmailDetail> userEmailDetail)
        {
            if (userIds != null && userIds.Count > 0)
            {
                _customFilterManagerUnitOfWork.AppUserRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
                var sharedUserEmail = _customFilterManagerUnitOfWork.AppUserRepository.GetUserEmailAdd(userIds);
                if (sharedUserEmail.HasData())
                {
                    foreach (DataRow dataRow in sharedUserEmail.Tables[0].Rows)
                    {
                        var userDetail = userEmailDetail.Where(x => x.UserId == dataRow.Field<int>("userid")).ToList();
                        if (userDetail.Count > 0)
                        {
                            foreach (var data in userDetail)
                            {
                                data.EmailAddress = dataRow.Field<string>("email");
                                data.IsRemove = true;
                                data.AccessRight = string.Empty;
                            }
                        }
                        else
                        {
                            var data = new CustomFilterEmailDetail
                            {
                                UserId = dataRow.Field<int>("userid"),
                                EmailAddress = dataRow.Field<string>("email"),
                                IsRemove = true,
                                AccessRight = string.Empty
                            };
                            userEmailDetail.Add(data);
                        }
                    }
                }
            }
        }

        /// <summary>
        /// Saves the departments.
        /// </summary>
        /// <param name="requestData">The requestData identifier.</param>
        /// <param name="users">The temporary users.</param>
        /// <param name="emails">The temporary email.</param>
        private void SaveDepartments(SharedCustomFilterRequest requestData, ICollection<CustomFilterUserDetail> users, ICollection<CustomFilterEmailDetail> emails)
        {
            _customFilterManagerUnitOfWork.SharePreSelectionProfileDepartmentRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            var initialDepartment = _customFilterManagerUnitOfWork.SharePreSelectionProfileDepartmentRepository.GetDepartmentList(requestData.ProfileId, requestData.CompanyId);
            var userSharingData = new List<UserSharingData>();
            if (requestData.SharingList.HasItem())
            {
                userSharingData = requestData.SharingList.Where(itm => string.Equals(itm.ItemType, SharingTypeFilter.Department)).Select(itm => new UserSharingData { UserId = 0, AccessType = itm.AccessType, ItemType = itm.ItemType, Department = itm.Department }).ToList();
            }
            var accessRights = new List<string>();
            var departments = new List<string>();
            var profileData = new PreSelectionProfileRequest();
            if (userSharingData.HasItem())
            {
                foreach (var item in userSharingData)
                {
                    accessRights.Add(item.AccessType == SharingAccessType.Read ? SharingAccessType.Read : SharingAccessType.Write);
                    departments.Add(item.Department);
                }
            }
            else
            {
                _customFilterManagerUnitOfWork.SharePreSelectionProfileDepartmentRepository.DeleteByCustomFilterId(requestData.ProfileId);
            }
            profileData.Id = requestData.ProfileId;
            profileData.SelectedDepartment = departments;
            profileData.AccessRights = accessRights;
            FillDepartmentUsers(requestData, departments, users, emails);
            var removedDepartments = GetFilteredDepartmentUser(requestData, profileData, emails, initialDepartment);
            UpdateProfileDepartmentSharing(profileData, requestData.CompanyId, removedDepartments, emails);
        }

        /// <summary>
        /// Fills the department users.
        /// </summary>
        /// <param name="requestData">The requestData.</param>
        /// <param name="departments">The department.</param>
        /// <param name="users">The users.</param>
        /// <param name="emails">The email.</param>
        private void FillDepartmentUsers(SharedCustomFilterRequest requestData, ICollection<string> departments, ICollection<CustomFilterUserDetail> users, ICollection<CustomFilterEmailDetail> emails)
        {
            if (departments != null && departments.Count > 0)
            {
                _customFilterManagerUnitOfWork.AppUserRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
                var dsSharedDeptUsers = _customFilterManagerUnitOfWork.AppUserRepository.GetShareUserEmailDepartment(departments, requestData.UserId, requestData.CompanyId, requestData.ProfileId);
                if (dsSharedDeptUsers.HasData())
                {
                    foreach (DataRow dataRow in dsSharedDeptUsers.Tables[0].Rows)
                    {
                        var userDetail = users.Where(x => x.UserId == dataRow.Field<int>("userid")).ToList();
                        var email = emails.Where(x => x.UserId == dataRow.Field<int>("userid")).ToList();
                        if (userDetail.Count == 0 && email.Count == 0)
                        {
                            var user = new CustomFilterUserDetail { UserId = dataRow.Field<int>("userid"), AddedFrom = CustomFilterSharingAddedFromType.Department };
                            users.Add(user);
                        }
                    }
                }
            }
        }

        /// <summary>
        /// Updates the profile dept sharing.
        /// </summary>
        /// <param name="profileData">The profile data.</param>
        /// <param name="companyId">The companyId identifier.</param>
        /// <param name="removedDepartments">The removed department.</param>
        /// <param name="emails">The email.</param>
        private void UpdateProfileDepartmentSharing(PreSelectionProfileRequest profileData, int companyId, ICollection<string> removedDepartments, ICollection<CustomFilterEmailDetail> emails)
        {
            _customFilterManagerUnitOfWork.SharePreSelectionProfileDepartmentRepository.DeleteByCustomFilterId(profileData.Id);
            _customFilterManagerUnitOfWork.SharePreSelectionProfileRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            if (removedDepartments != null && removedDepartments.Count > 0)
            {
                _customFilterManagerUnitOfWork.SharePreSelectionProfileRepository.DeleteSharePreSelectionProfiles(companyId, profileData.Id, removedDepartments);
            }
            if (profileData.SelectedDepartment.Count > 0)
            {
                _customFilterManagerUnitOfWork.SharePreSelectionProfileDepartmentRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
                _customFilterManagerUnitOfWork.SharePreSelectionProfileDepartmentRepository.Save(GetSharePreSelectionProfileDepartment(profileData));
            }
            for (var i = 0; i < profileData.SelectedDepartment.Count; i++)
            {
                var departmentDetails = emails.Where(x => x.Department == profileData.SelectedDepartment[i].Trim()).ToList();
                foreach (var item in departmentDetails)
                {
                    item.AccessRight = profileData.AccessRights[i];
                }
            }
        }

        /// <summary>
        /// Gets the share pre selection profile department.
        /// </summary>
        /// <param name="profileData">The profile data.</param>
        /// <returns>Return sharePreSelectionProfile Department</returns>
        private static ICollection<SharePreSelectionProfileDept> GetSharePreSelectionProfileDepartment(PreSelectionProfileRequest profileData)
        {
            var sharePreSelectionProfiles = new List<SharePreSelectionProfileDept>();
            if (profileData.SelectedDepartment != null && profileData.SelectedDepartment.Count > 0)
            {
                sharePreSelectionProfiles.AddRange(profileData.SelectedDepartment.Select((t, i) => new SharePreSelectionProfileDept { PreSelectionProfileID = profileData.Id, DepartmentName = profileData.SelectedDepartment[i], AccessRights = profileData.AccessRights[i] }));
            }
            return sharePreSelectionProfiles;
        }

        /// <summary>
        /// Gets the filtered department user.
        /// </summary>
        /// <param name="preSelectionProfileRequest">The preSelectionProfileRequest.</param>
        /// <param name="requestData">The requestData identifier.</param>
        /// <param name="emails">The emails.</param>
        /// <param name="initialDepartments">The initialDepartments.</param>
        /// <returns>Return filter department users</returns>
        private ICollection<string> GetFilteredDepartmentUser(SharedCustomFilterRequest requestData, PreSelectionProfileRequest preSelectionProfileRequest, ICollection<CustomFilterEmailDetail> emails, DataSet initialDepartments)
        {
            var cnt = 0;
            var initialDepartment = initialDepartments;
            var departmentToSend = new List<string>();
            var departmentToRemove = new List<string>();
            if (initialDepartment.HasData())
            {
                if (preSelectionProfileRequest.SelectedDepartment != null && preSelectionProfileRequest.SelectedDepartment.Count > 0)
                {
                    for (int i = 0; i < preSelectionProfileRequest.SelectedDepartment.Count; i++)
                    {

                        var departmentRow = initialDepartment.Tables[0].Select("DepartmentName='" + preSelectionProfileRequest.SelectedDepartment[i].Trim().Replace("'", "''") + "'AND AccessRights='" + preSelectionProfileRequest.AccessRights[i] + "'");
                        cnt = cnt + 1;
                        if (departmentRow.Length == 0)
                        {
                            departmentToSend.Add(preSelectionProfileRequest.SelectedDepartment[i]);
                        }

                    }
                }
                foreach (DataRow dr in initialDepartment.Tables[0].Rows)
                {
                    if (preSelectionProfileRequest.SelectedDepartment != null && preSelectionProfileRequest.SelectedDepartment.Count > 0 && Array.IndexOf(preSelectionProfileRequest.SelectedDepartment.ToArray(), dr.Field<string>("DepartmentName")) == -1)
                    {
                        departmentToRemove.Add(dr.Field<string>("DepartmentName"));
                    }
                    else if (preSelectionProfileRequest.SelectedDepartment != null && preSelectionProfileRequest.SelectedDepartment.Count == 0)
                    {
                        departmentToRemove.Add(dr.Field<string>("DepartmentName"));
                    }
                }
            }
            else
            {
                if (preSelectionProfileRequest.SelectedDepartment != null && preSelectionProfileRequest.SelectedDepartment.Count > 0)
                {
                    departmentToSend.AddRange(preSelectionProfileRequest.SelectedDepartment);
                }
            }
            AssignedDepartmentsUser(departmentToSend, requestData.ProfileId, requestData.CompanyId, requestData.UserId, emails);
            RemovedDepartmentUsers(departmentToRemove, requestData.CompanyId, requestData.UserId, emails);
            return departmentToRemove;
        }

        /// <summary>
        /// Assigned departments.
        /// </summary>
        /// <param name="deptToSend">The dept to send.</param>
        /// <param name="profileId">The profile identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="ownerId">The owner identifier.</param>
        /// <param name="emails">The emails.</param>
        private void AssignedDepartmentsUser(ICollection<string> deptToSend, int profileId, int companyId, int ownerId, ICollection<CustomFilterEmailDetail> emails)
        {
            if (deptToSend != null && deptToSend.Count > 0)
            {
                _customFilterManagerUnitOfWork.AppUserRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
                var dsSharedUserEmail = _customFilterManagerUnitOfWork.AppUserRepository.GetShareUserEmailDepartment(deptToSend, ownerId, companyId, profileId);
                if (dsSharedUserEmail != null && dsSharedUserEmail.Tables[0].Rows.Count > 0)
                {
                    foreach (DataRow dataRow in dsSharedUserEmail.Tables[0].Rows)
                    {
                        var emailDetails = emails.Where(x => x.UserId == dataRow.Field<int>("userid") && !x.IsRemove).ToList();
                        if (emailDetails.Count == 0)
                        {
                            var customFilterDetail = new CustomFilterEmailDetail
                            {
                                UserId = dataRow.Field<int>("userid"),
                                EmailAddress = dataRow.Field<string>("email"),
                                IsRemove = false,
                                Department = dataRow.Field<string>("Department")
                            };
                            emails.Add(customFilterDetail);
                        }
                    }
                }
            }
        }

        /// <summary>
        /// Removed departments user.
        /// </summary>
        /// <param name="departments">The departments identifier send.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="ownerId">The owner identifier.</param>
        /// <param name="emails">The emails.</param>
        private void RemovedDepartmentUsers(ICollection<string> departments, int companyId, int ownerId, ICollection<CustomFilterEmailDetail> emails)
        {
            if (departments != null && departments.Count > 0)
            {
                _customFilterManagerUnitOfWork.AppUserRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
                var dsSharedUserEmail = _customFilterManagerUnitOfWork.AppUserRepository.GetRemoveSharedUserDetailsForDepartment(departments, ownerId, companyId);
                if (dsSharedUserEmail.HasData())
                {
                    foreach (DataRow dataRow in dsSharedUserEmail.Tables[0].Rows)
                    {
                        var customFilterEmailDetail = emails.Where(x => x.UserId == dataRow.Field<int>("userid")).ToList();
                        if (customFilterEmailDetail.Count == 0)
                        {
                            var emailDetail = new CustomFilterEmailDetail
                            {
                                UserId = dataRow.Field<int>("userid"),
                                EmailAddress = dataRow.Field<string>("email"),
                                IsRemove = true
                            };
                            emails.Add(emailDetail);
                        }
                    }
                }
            }
        }

        #endregion
    }
}