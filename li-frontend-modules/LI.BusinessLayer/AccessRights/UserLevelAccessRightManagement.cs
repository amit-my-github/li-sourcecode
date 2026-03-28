using LI.BusinessLayer.Cache;
using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Logging;
using LI.BusinessLayer.Logging.Data;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Data.Entity;
using LI.Data.Repository.AccessRights;
using LI.Model.BusinessModel.AccessRights;
using System;
using System.Data;
using System.Linq;
using System.Text;

namespace LI.BusinessLayer.AccessRights
{
    /// <summary>
    /// User level access right management class
    /// </summary>
    public class UserLevelAccessRightManagement : BusinessBase, IUserLevelAccessRightManagement
    {
        #region Member variables

        /// <summary>
        /// The access code unit of work
        /// </summary>
        private readonly IAccessRightUnitOfWork _accessRightUnitOfWork;

        /// <summary>
        /// The access code cache
        /// </summary>
        private readonly IAccessCodeCache _accessCodeCache;

        /// <summary>
        /// The logger
        /// </summary>
        private readonly ILogger _log;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the UserLevelAccessRightManagement class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="accessRightUnitOfWork">The access right unit of work.</param>
        /// <param name="accessCodeCache">The access code cache.</param>
        /// <param name="log">The log.</param>
        public UserLevelAccessRightManagement(string subSiteCode, IAccessRightUnitOfWork accessRightUnitOfWork, IAccessCodeCache accessCodeCache, ILogger log)
        {
            _accessRightUnitOfWork = accessRightUnitOfWork;
            _accessCodeCache = accessCodeCache;
            _log = log;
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
            _accessCodeCache.SubSiteCode = subSiteCode;
            _log.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _accessCodeCache.UiCultureCode = uiCultureCode;
            _log.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Saves the access codes for user.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns status
        /// </returns>
        public string SaveAccessCodesForUser(SaveUserLevelAccessRightRequest requestData)
        {
            if (requestData != null)
            {
                var deleteAccessCodeResult = DeleteAccessCodes(requestData);
                var deleteAccessCodeSubSiteResult = DeleteAccessCodeSubSites(requestData);
                var addAccessCodeSubSiteResult = AddAccessCodeSubSites(requestData);

                if (string.Equals(deleteAccessCodeResult, AccessRightResponseStatus.Success, StringComparison.Ordinal) && string.Equals(deleteAccessCodeSubSiteResult, AccessRightResponseStatus.Success, StringComparison.Ordinal) && string.Equals(addAccessCodeSubSiteResult, AccessRightResponseStatus.Success, StringComparison.Ordinal))
                {
                    _accessCodeCache.ExpireUserAccessCodeCache(requestData.UserId);
                    _accessCodeCache.ExpireUserAccessCodeSolrFilterCache(requestData.UserId);
                    _accessCodeCache.ExpireUserDeviationCache(requestData.UserId);
                    return AccessRightResponseStatus.Success;
                }
            }
            return AccessRightResponseStatus.UnSuccess;
        }

        /// <summary>
        /// Adds the access codes for user.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns status
        /// </returns>
        public string AddAccessCodesForUser(SaveUserLevelAccessRightRequest requestData)
        {
            if (requestData != null)
            {
                var result = AddAccessCodeSubSites(requestData);
                if (string.Equals(result, AccessRightResponseStatus.Success, StringComparison.Ordinal))
                {
                    _accessCodeCache.ExpireUserAccessCodeCache(requestData.UserId);
                    _accessCodeCache.ExpireUserAccessCodeSolrFilterCache(requestData.UserId);
                    _accessCodeCache.ExpireUserDeviationCache(requestData.UserId);
                    return result;
                }
            }
            return AccessRightResponseStatus.UnSuccess;
        }

        /// <summary>
        /// Deletes the user access codes.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>Return status of delete access codes.</returns>
        public string DeleteUserAccessCodes(SaveUserLevelAccessRightRequest requestData)
        {
            if (requestData != null)
            {
                var result = DeleteAccessCodes(requestData);
                if (string.Equals(result, AccessRightResponseStatus.Success, StringComparison.Ordinal))
                {
                    _accessCodeCache.ExpireUserAccessCodeCache(requestData.UserId);
                    _accessCodeCache.ExpireUserAccessCodeSolrFilterCache(requestData.UserId);
                    _accessCodeCache.ExpireUserDeviationCache(requestData.UserId);
                    return result;
                }
            }
            return AccessRightResponseStatus.UnSuccess;
        }

        /// <summary>
        /// Delete user level access codes
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns status
        /// </returns>
        private string DeleteAccessCodes(SaveUserLevelAccessRightRequest requestData)
        {
            var accessCodes = requestData.UserAccessCodes.Where(x => x.HasAccess.Equals(false)).Select(x =>
            {
                var userLevelAccessCode = new UserLevelAccessCode { Id = x.Id, AccessCode = x.AccessCode, Publisher = x.Publisher, PublicationTitle = x.PublicationTitle, HasAccess = x.HasAccess };
                userLevelAccessCode.SubSites.AddRange(x.SubSites);
                return userLevelAccessCode;
            }).ToList();

            var accessCodeIds = accessCodes.Select(x => x.Id).ToList();
            _accessRightUnitOfWork.UserLevelAccessRepository.DeleteAccessCodes(requestData.UserId, accessCodeIds);
            var changeMade = new StringBuilder();
            foreach (var accessCode in accessCodes)
            {
                changeMade.Append(GetAccessCodeChangesForUser(accessCode));
            }
            GenerateLog(changeMade.ToString(), requestData);
            return AccessRightResponseStatus.Success;
        }

        /// <summary>
        /// Delete user level access codes for sub sites
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns status
        /// </returns>
        private string DeleteAccessCodeSubSites(SaveUserLevelAccessRightRequest requestData)
        {
            _accessRightUnitOfWork.SetDatabaseConnectionString(ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode));
            var dbUserLevelAccesses = _accessRightUnitOfWork.UserLevelAccessRepository.GetAccessCodesByUser(requestData.UserId);
            if (dbUserLevelAccesses.HasData())
            {
                var userLevelAccesses = dbUserLevelAccesses.Tables[0].AsEnumerable();
                var accessCodes = requestData.UserAccessCodes.Where(x => x.HasAccess).Select(x =>
                {
                    var userLevelAccessCode = new UserLevelAccessCode { Id = x.Id, AccessCode = x.AccessCode, Publisher = x.Publisher, PublicationTitle = x.PublicationTitle, HasAccess = x.HasAccess };
                    userLevelAccessCode.SubSites.AddRange(x.SubSites);
                    return userLevelAccessCode;
                }).ToList();
                var changeMade = new StringBuilder();
                foreach (var accessCode in accessCodes)
                {
                    foreach (var subSite in accessCode.SubSites)
                    {
                        if (!subSite.HasAccess && userLevelAccesses.Any(x => x.Field<int>("AccessCodeID").Equals(accessCode.Id) && x.Field<int>("SiteID").Equals(subSite.SubSiteId)))
                        {
                            _accessRightUnitOfWork.UserLevelAccessRepository.DeleteAccessCodeSubSites(requestData.UserId, accessCode.Id, subSite.SubSiteId);
                            changeMade.Append(GetAccessCodeChangesForUser(accessCode, subSite.SubSiteCode));
                        }
                    }
                }
                GenerateLog(changeMade.ToString(), requestData);
            }
            return AccessRightResponseStatus.Success;
        }

        /// <summary>
        /// Add user level access codes for sub sites
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns status
        /// </returns>
        private string AddAccessCodeSubSites(SaveUserLevelAccessRightRequest requestData)
        {
            _accessRightUnitOfWork.SetDatabaseConnectionString(ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode));
            var accessCodes = requestData.UserAccessCodes.Where(x => x.HasAccess).Select(x =>
            {
                var userLevelAccessCode = new UserLevelAccessCode { Id = x.Id, AccessCode = x.AccessCode, Publisher = x.Publisher, PublicationTitle = x.PublicationTitle, HasAccess = x.HasAccess };
                userLevelAccessCode.SubSites.AddRange(x.SubSites);
                return userLevelAccessCode;
            }).ToList();
            var dbUserLevelAccesses = _accessRightUnitOfWork.UserLevelAccessRepository.GetAccessCodesByUser(requestData.UserId);
            var changeMade = new StringBuilder();
            var addedFrom = !string.IsNullOrWhiteSpace(requestData.RequestedFrom) ? requestData.RequestedFrom : UserLevelAccessAddedFrom.AccessRightsPage;
            var addedBy = requestData.AdminId > 0 ? (int?)requestData.AdminId : null;
            if (dbUserLevelAccesses.HasData())
            {
                var userLevelAccesses = dbUserLevelAccesses.Tables[0].AsEnumerable();
                foreach (var accessCode in accessCodes)
                {
                    foreach (var subSite in accessCode.SubSites)
                    {
                        if (subSite.HasAccess && !userLevelAccesses.Any(x => x.Field<int>("AccessCodeID").Equals(accessCode.Id) && x.Field<int>("SiteID").Equals(subSite.SubSiteId)))
                        {
                            var userLevelAccess = new UserLevelAccess
                            {
                                UserId = requestData.UserId,
                                AccessCodeId = accessCode.Id,
                                SiteId = subSite.SubSiteId,
                                AddedFrom = addedFrom,
                                AddedBy = addedBy,
                                DateAdded = DateTime.Now
                            };
                            _accessRightUnitOfWork.UserLevelAccessRepository.AddAccessCodeSubSites(userLevelAccess);
                            changeMade.Append(GetAccessCodeChangesForUser(accessCode, subSite.SubSiteCode));
                        }
                    }
                }
                GenerateLog(changeMade.ToString(), requestData);
            }
            else
            {
                foreach (var accessCode in accessCodes)
                {
                    foreach (var subSite in accessCode.SubSites)
                    {
                        if (subSite.HasAccess)
                        {
                            var userLevelAccess = new UserLevelAccess
                            {
                                UserId = requestData.UserId,
                                AccessCodeId = accessCode.Id,
                                SiteId = subSite.SubSiteId,
                                AddedFrom = addedFrom,
                                AddedBy = requestData.AdminId,
                                DateAdded = DateTime.Now
                            };
                            _accessRightUnitOfWork.UserLevelAccessRepository.AddAccessCodeSubSites(userLevelAccess);
                            changeMade.Append(GetAccessCodeChangesForUser(accessCode, subSite.SubSiteCode));
                        }
                    }
                }
                GenerateLog(changeMade.ToString(), requestData);
            }
            return AccessRightResponseStatus.Success;
        }

        /// <summary>
        /// Gets the access code changes for user.
        /// </summary>
        /// <param name="accessCode">The access code.</param>
        /// <returns>
        /// Returns access code change details
        /// </returns>
        private static string GetAccessCodeChangesForUser(UserLevelAccessCode accessCode)
        {
            var changeMade = new StringBuilder();
            if (accessCode != null)
            {
                changeMade.Append(AuditTrail.PublisherName + accessCode.Publisher + ", ");
                changeMade.Append(AuditTrail.PublicationTitleName + accessCode.PublicationTitle + ", ");
                changeMade.Append(CompanyLoggingInfo.AccessIndicator + (accessCode.HasAccess ? CompanyLoggingInfo.UserAccessOn : CompanyLoggingInfo.UserAccessOff) + ", ");
            }
            return changeMade.ToString();
        }

        /// <summary>
        /// Gets the access code changes for user.
        /// </summary>
        /// <param name="accessCode">The access code.</param>
        /// <param name="siteCode">The site code.</param>
        /// <returns>
        /// Returns access code change details
        /// </returns>
        private static string GetAccessCodeChangesForUser(UserLevelAccessCode accessCode, string siteCode)
        {
            var changeMade = new StringBuilder();
            if (accessCode != null)
            {
                changeMade.Append(AuditTrail.SubSiteCode + siteCode + ", ");
                changeMade.Append(AuditTrail.PublisherName + accessCode.Publisher + ", ");
                changeMade.Append(AuditTrail.PublicationTitleName + accessCode.PublicationTitle + ", ");
                var code = accessCode.SubSites.FirstOrDefault(x => string.Equals(x.SubSiteCode, siteCode, StringComparison.OrdinalIgnoreCase));
                if (code != null)
                {
                    changeMade.Append(CompanyLoggingInfo.AccessIndicator + (code.HasAccess ? CompanyLoggingInfo.UserAccessOn : CompanyLoggingInfo.UserAccessOff) + ", ");
                }
            }
            return changeMade.ToString();
        }

        /// <summary>
        /// Generates log for user level access
        /// </summary>
        /// <param name="changesMade"></param>
        /// <param name="requestData"></param>
        private void GenerateLog(string changesMade, SaveUserLevelAccessRightRequest requestData)
        {
            if (!string.IsNullOrWhiteSpace(changesMade))
            {
                changesMade = AuditTrail.UserAccessToSource + " " + changesMade;
                var log = new ApplicationUsageLog { EventId = EventType.ChangeUserAccessRights, ChangesMade = changesMade, UserId = requestData.UserId, ChangesMadeByUserId = requestData.AdminId, AdministratorName = requestData.AdminName, AdministratorCompanyName = requestData.AdminCompanyName, CustomerCompanyName = requestData.CompanyName, CompanyId = requestData.CompanyId, Remarks = !string.IsNullOrWhiteSpace(requestData.RequestedFrom) ? requestData.RequestedFrom : UserLevelAccessAddedFrom.AccessRightsPage };
                LogAccessCodeChange(log);
            }
        }

        /// <summary>
        /// Logs the access code change.
        /// </summary>
        /// <param name="log">The log.</param>
        private void LogAccessCodeChange(ApplicationUsageLog log)
        {
            var logRequestData = new ApplicationUsageLog
            {
                Timestamp = DateTime.Now,
                EventId = log.EventId,
                ChangesMade = log.ChangesMade,
                ChangesMadeByUserId = log.ChangesMadeByUserId,
                UserId = log.UserId,
                AdministratorName = log.AdministratorName,
                AdministratorCompanyName = log.AdministratorCompanyName,
                CustomerCompanyName = log.CustomerCompanyName,
                CustomerCompanyId = log.CompanyId,
                SubSiteId = log.SubSiteId,
                Remarks = log.Remarks
            };
            _log.LogApplicationUsage(logRequestData);
        }

        #endregion
    }
}
