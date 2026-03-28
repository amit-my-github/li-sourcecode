using LI.BusinessLayer.Awareness;
using LI.BusinessLayer.Configuration;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.Dossier;
using LI.Model.BusinessModel.User;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;

namespace LI.BusinessLayer.User
{
    /// <summary>
    /// Remove user manager class
    /// </summary>
    public class RemoveUserManager : BusinessBase, IRemoveUserManager
    {
        #region Memeber variables

        /// <summary>
        /// The remove user logger
        /// </summary>
        private readonly IRemoveUserLogger _removeUserLogger;

        /// <summary>
        /// The remove user unit of work
        /// </summary>
        private readonly IRemoveUserUnitOfWork _removeUserUnitOfWork;

        /// <summary>
        /// The _dependency adjustment
        /// </summary>
        private readonly IDependencyAdjustment _dependencyAdjustment;

        /// <summary>
        /// The authorizer
        /// </summary>
        private readonly IAuthorizer _authorizer;

        /// <summary>
        /// The custom filter manager
        /// </summary>
        private readonly ICustomFilterManager _customFilterManager;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="RemoveUserManager" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="removeUserLogger">The remove user logger.</param>
        /// <param name="removeUserUnitOfWork">The remove user unit of work.</param>
        /// <param name="dependencyAdjustment">The dependency adjustment.</param>
        /// <param name="authorizer">The authorizer.</param>
        /// <param name="customFilterManager">The custom filter manager.</param>
        public RemoveUserManager(string subSiteCode, IRemoveUserLogger removeUserLogger, IRemoveUserUnitOfWork removeUserUnitOfWork, IDependencyAdjustment dependencyAdjustment, IAuthorizer authorizer, ICustomFilterManager customFilterManager)
        {
            _removeUserLogger = removeUserLogger;
            _removeUserUnitOfWork = removeUserUnitOfWork;
            _dependencyAdjustment = dependencyAdjustment;
            _authorizer = authorizer;
            _customFilterManager = customFilterManager;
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
            _removeUserLogger.SubSiteCode = subSiteCode;
            _dependencyAdjustment.SubSiteCode = subSiteCode;
            _authorizer.SubSiteCode = subSiteCode;
            _customFilterManager.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _removeUserLogger.UiCultureCode = uiCultureCode;
            _dependencyAdjustment.UiCultureCode = uiCultureCode;
            _authorizer.UiCultureCode = uiCultureCode;
            _customFilterManager.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Gets the admin and dossier details.
        /// </summary>
        /// <param name="removeUserRequest">The remove user request.</param>
        /// <returns>
        /// Returns Remove user response data
        /// </returns>
        public RemoveUserResponse GetAdminAndDossierDetails(RemoveUserRequest removeUserRequest)
        {
            if (removeUserRequest != null)
            {
                var removeUserResponse = new RemoveUserResponse
                {
                    HasUsers = _removeUserUnitOfWork.AppUserRepository.GetUsersForChangeOwnership(removeUserRequest.CompanyId, removeUserRequest.UserIds, string.Empty).Any(),
                    DossierTypeDetails = GetSharedPadoListByUserIds(removeUserRequest.UserIds),
                    HasSsoUser = IsSsoUser(removeUserRequest.UserIds, removeUserRequest.CompanyId),
                    HasAdminUser = HasAdminUser(removeUserRequest.UserIds)
                };
                return removeUserResponse;
            }
            return null;
        }

        /// <summary>
        /// Removes the users.
        /// </summary>
        /// <param name="removeUserRequest">The remove user request.</param>
        /// <returns>
        /// Returns status of operation.
        /// </returns>
        public string RemoveUsers(RemoveUserRequest removeUserRequest)
        {
            if (removeUserRequest != null)
            {
                if (_authorizer.AuthorizeEditUserAccess(removeUserRequest.CurrentLoggedInUserId, removeUserRequest.UserIds.ToList()) && _authorizer.AuthorizeAdjustOwnership(removeUserRequest))
                {
                    var alertIds = new List<int>();
                    if (removeUserRequest.AlertIds != null)
                    {
                        foreach (var alert in removeUserRequest.AlertIds.Select(alert => alert.Value))
                        {
                            if (alert != null)
                            {
                                alertIds.AddRange(alert);
                            }
                        }
                    }
                    //Add profile for handover list which is used in selected alerts for handover
                    _removeUserUnitOfWork.AlertRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
                    if (alertIds.Count > 0)
                    {
                        var alertDetails = _removeUserUnitOfWork.AlertRepository.GetPreSelectionProfileForAlert(alertIds);
                        var alertPreselectionProfileMappingDetailsList = new List<AlertPreselectionProfileMapping>();
                        if (alertDetails != null && alertDetails.Tables.Count > 0)
                        {
                            alertPreselectionProfileMappingDetailsList = ParseAlertPreselectionProfileMappingDetailsList(alertDetails.Tables[0]);
                        }
                        alertPreselectionProfileMappingDetailsList = alertPreselectionProfileMappingDetailsList.Where(x => x.SharingType == SharingTypes.Private && removeUserRequest.UserIds.Contains(x.ProfileOwnerId)).ToList();
                        if (alertPreselectionProfileMappingDetailsList.Any())
                        {
                            removeUserRequest = alertPreselectionProfileMappingDetailsList.Aggregate(removeUserRequest, GetSharedProfileIds);
                        }
                    }
                    //Handover process of Alerts, Dossiers, PreSelection Profiles
                    _dependencyAdjustment.AdjustOwnership(removeUserRequest);
                    DeleteUserDetails(removeUserRequest);
                    return ResponseStatus.Success;
                }
                return ResponseStatus.NoAccess;
            }
            return null;
        }

        /// <summary>
        /// Gets the users for change ownership.
        /// </summary>
        /// <param name="autoCompleteUserRequest">The automatic complete user request.</param>
        /// <returns>
        /// Returns users for change ownership.
        /// </returns>
        public ICollection<AutoCompleteUserData> GetUsersForChangeOwnership(AutoCompleteUserRequest autoCompleteUserRequest)
        {
            var userData = new List<AutoCompleteUserData>();
            if (autoCompleteUserRequest != null)
            {
                var users = _removeUserUnitOfWork.AppUserRepository.GetUsersForChangeOwnership(autoCompleteUserRequest.CompanyId, autoCompleteUserRequest.UserIds, autoCompleteUserRequest.Prefix);
                if (users.HasItem())
                {
                    return users.Select(user => new AutoCompleteUserData
                    {
                        UserId = user.UserID,
                        FullName = user.FullName,
                        IsAdmin = user.AdminUserId.HasValue
                    }).ToList();
                }
            }
            return userData;
        }

        /// <summary>
        /// Gets the shared profile ids.
        /// </summary>
        /// <param name="removeUserRequest">The remove user request.</param>
        /// <param name="alertPreselectionProfileMapping">The alert preselection profile mapping.</param>
        /// <returns>
        /// Returns Remove user request
        /// </returns>
        private RemoveUserRequest GetSharedProfileIds(RemoveUserRequest removeUserRequest, AlertPreselectionProfileMapping alertPreselectionProfileMapping)
        {
            var preselectionProfileIds = new List<int>();
            if (removeUserRequest.ShareProfileIds.ContainsKey(alertPreselectionProfileMapping.AlertOwnerId))
            {
                preselectionProfileIds.Add(alertPreselectionProfileMapping.PreSelectionProfileId);
                removeUserRequest.ShareProfileIds[alertPreselectionProfileMapping.PreSelectionProfileId] = preselectionProfileIds;
            }
            else
            {
                preselectionProfileIds.Add(alertPreselectionProfileMapping.PreSelectionProfileId);
                removeUserRequest.ShareProfileIds.Add(alertPreselectionProfileMapping.PreSelectionProfileId, preselectionProfileIds);
            }
            return removeUserRequest;
        }

        /// <summary>
        /// Deletes the user details.
        /// </summary>
        /// <param name="removeUserRequest">The remove user request.</param>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        private void DeleteUserDetails(RemoveUserRequest removeUserRequest)
        {
            foreach (var userId in removeUserRequest.UserIds)
            {
                var userRoles = _removeUserUnitOfWork.AppUserRoleRepository.GetUserRolesByUserId(userId);
                UserManagement.AddDefaultRoles(userRoles);
                if (!UserRoleManagement.IsAccessible(userRoles, new List<string>(new[] { UserRole.LegalIntelligenceAdministrator }), null))
                {
                    //Invoking the function to update the user (Marked as deleted) in DB
                    _removeUserUnitOfWork.HomepageAwarenessRepository.DeleteHomepageAwareness(userId);
                    _removeUserUnitOfWork.HomepageDossierRepository.DeleteHomepageDossier(userId);
                    _removeUserUnitOfWork.AccessRightsDetailsRepository.DeleteAccessRightDetailsByUserId(userId);
                    _removeUserUnitOfWork.RecentSearchRepository.DeleteRecentSearches(userId);
                    _removeUserUnitOfWork.SearchResultEmailHistoryRepository.DeleteSearchResultEmailHistories(userId);
                    _removeUserUnitOfWork.HomepageWidgetPositionRepository.DeleteAllWidgetPositionByUserId(userId);
                    _removeUserUnitOfWork.HomepageRssFeedRepository.DeleteRssFeedsByUserId(userId);
                    _removeUserUnitOfWork.HomepageBronnenRepository.DeleteBronnenByUserId(userId);
                    _removeUserUnitOfWork.CustomLinkRepository.DeleteByUserId(userId);
                    _removeUserUnitOfWork.HomepageKnowhowFilterRepository.DeleteByUserId(userId);
                    var shareProfileIds = new List<int>();
                    if (removeUserRequest.ShareProfileIds != null && removeUserRequest.ShareProfileIds.Any() && removeUserRequest.ShareProfileIds.ContainsKey(userId) && removeUserRequest.ShareProfileIds[userId] != null)
                    {
                        shareProfileIds.AddRange(removeUserRequest.ShareProfileIds[userId]);
                    }
                    var customFilterIds = _removeUserUnitOfWork.PreSelectionProfilesRepository.GetCustomFilterIds(userId, shareProfileIds);
                    if (customFilterIds.HasItem())
                    {
                        foreach (var customFilterId in customFilterIds)
                        {
                            _customFilterManager.Delete(customFilterId);
                        }
                    }
                    _removeUserUnitOfWork.AppUserRepository.DeleteUser(userId);
                    var alertIds = new List<int>();
                    if (removeUserRequest.AlertIds != null && removeUserRequest.AlertIds.Any() && removeUserRequest.AlertIds.ContainsKey(userId) && removeUserRequest.AlertIds[userId] != null)
                    {
                        alertIds = removeUserRequest.AlertIds[userId].ToList();
                    }
                    _removeUserUnitOfWork.AlertRepository.DeleteAlerts(userId, alertIds);

                    var dossierIds = new List<long>();
                    if (removeUserRequest.DossierIds != null && removeUserRequest.DossierIds.Any() && removeUserRequest.DossierIds.ContainsKey(userId) && removeUserRequest.DossierIds[userId] != null)
                    {
                        dossierIds = removeUserRequest.DossierIds[userId].ToList();
                    }
                    _removeUserUnitOfWork.DossierRepository.DeleteDossiers(userId, dossierIds);
                    _removeUserUnitOfWork.UserAccessRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
                    _removeUserUnitOfWork.UserAccessRepository.DeleteUserAccessByUserId(userId);

                    _removeUserUnitOfWork.SharedDossierRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
                    if (dossierIds.Any())
                    {
                        _removeUserUnitOfWork.SharedDossierRepository.DeleteSharedDossiers(userId, dossierIds);
                    }

                    //Start logging event
                    _removeUserLogger.Log(removeUserRequest.CurrentLoggedInUserId, removeUserRequest.CompanyId, userId);
                }
            }
            _removeUserUnitOfWork.FeatureUserAccessRepository.DeleteFeatureUserAccessByUserIds(removeUserRequest.UserIds);
        }

        /// <summary>
        /// Parses the alert preselection profile mapping details list.
        /// </summary>
        /// <param name="dataTable">The data table.</param>
        /// <returns>
        /// Returns List
        /// </returns>
        private static List<AlertPreselectionProfileMapping> ParseAlertPreselectionProfileMappingDetailsList(DataTable dataTable)
        {
            var alertPreselectioProfileMappingList = new List<AlertPreselectionProfileMapping>();
            if (dataTable != null && dataTable.Rows.Count > 0)
            {
                alertPreselectioProfileMappingList.AddRange(from DataRow dataRow in dataTable.Rows select ParseAlertPreselectionProfileMappingDetails(dataRow));
            }
            return alertPreselectioProfileMappingList;
        }

        /// <summary>
        /// Parses the alert preselection profile mapping details.
        /// </summary>
        /// <param name="row">The row.</param>
        /// <returns>
        /// Returns Alert preselection profile mapping
        /// </returns>
        private static AlertPreselectionProfileMapping ParseAlertPreselectionProfileMappingDetails(DataRow row)
        {
            var alertPreselectionProfileMapping = new AlertPreselectionProfileMapping
            {
                AlertId = Convert.ToInt32(row["AlertID"], CultureInfo.InvariantCulture),
                AlertOwnerId = Convert.ToInt32(row["AlertOwnerID"], CultureInfo.InvariantCulture),
                PreSelectionProfileId = Convert.ToInt32(row["PreSelectionProfileID"], CultureInfo.InvariantCulture),
                ProfileOwnerId = Convert.ToInt32(row["ProfileOwnerID"], CultureInfo.InvariantCulture),
                SharingType = Convert.ToInt32(row["SharingType"], CultureInfo.InvariantCulture)
            };
            return alertPreselectionProfileMapping;
        }

        /// <summary>
        /// Determines whether is company sso the specified company identifier.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns></returns>
        private bool IsCompanySso(int companyId)
        {
            var customerSsoDetails = _removeUserUnitOfWork.CustomerSsoDetailsRepository.GetCustomerSsoDetails(companyId);
            return customerSsoDetails != null && !string.IsNullOrWhiteSpace(customerSsoDetails.SubscriptionType) && customerSsoDetails.SubscriptionType == SubscriptionTypeCode.Sso && customerSsoDetails.SSOStatus;
        }

        /// <summary>
        /// Determines whether is sso user the specified user ids.
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>Return if sso user else return false.</returns>
        private bool IsSsoUser(ICollection<int> userIds, int companyId)
        {
            var isCompanySso = IsCompanySso(companyId);
            var userDetailsList = _removeUserUnitOfWork.AppUserRepository.GetUserWithSsoDetails(userIds);
            return userDetailsList != null && userDetailsList.Count > 0 && userDetailsList.Where(userDetails => isCompanySso).Any(userDetails => !string.IsNullOrWhiteSpace(userDetails.SSOStatus) && (userDetails.SSOStatus == CompanySsoStatusCode.MigratedSso || userDetails.SSOStatus == CompanySsoStatusCode.AutomaticSso));
        }

        /// <summary>
        /// Determines whether has admin user the specified user ids.
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        /// <returns>Return true if user is amdin else return false.</returns>
        private bool HasAdminUser(ICollection<int> userIds)
        {
            return _removeUserUnitOfWork.AppUserRoleRepository.CountAdminRolesFromUserList(userIds.ToList()) > 0;
        }

        /// <summary>
        /// Gets the shared pado list by user ids.
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        /// <returns>
        /// Returns List
        /// </returns>
        private List<DossierTypeDetails> GetSharedPadoListByUserIds(ICollection<int> userIds)
        {
            _removeUserUnitOfWork.DossierRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            var result = _removeUserUnitOfWork.DossierRepository.GetSharedPadoListByUserIds(userIds.ToList());
            var dossierTypeDetailsList = new List<DossierTypeDetails>();
            if (result != null && result.Tables.Count > 0 && result.Tables[0] != null && result.Tables[0].Rows.Count > 0)
            {
                dossierTypeDetailsList.AddRange(from DataRow dataRow in result.Tables[0].Rows select ParseDossierTypeDetails(dataRow));
            }
            return dossierTypeDetailsList;
        }

        /// <summary>
        /// Parses the dossier type details.
        /// </summary>
        /// <param name="row">The row.</param>
        /// <returns>
        /// Returns Dossier type details
        /// </returns>
        private static DossierTypeDetails ParseDossierTypeDetails(DataRow row)
        {
            var dossierTypeDetails = new DossierTypeDetails
            {
                Id = Convert.ToInt32(row["ID"], CultureInfo.InvariantCulture),
                Name = Convert.ToString(row["Name"], CultureInfo.InvariantCulture),
                TypeFlag = Convert.ToChar(row["TypeFlag"], CultureInfo.InvariantCulture),
                TypeName = Convert.ToString(row["TypeName"], CultureInfo.InvariantCulture),
                UserId = Convert.ToInt32(row["UserId"], CultureInfo.InvariantCulture)
            };
            return dossierTypeDetails;
        }

        #endregion

    }
}
