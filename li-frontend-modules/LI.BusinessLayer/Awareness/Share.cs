using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Dossier;
using LI.BusinessLayer.Logging;
using LI.BusinessLayer.PersonalHomepage;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.Dossier;
using LI.Core.Common.Enums;
using LI.Core.Common.RegularExpressions;
using LI.Core.Extensions;
using LI.Data.Entity;
using LI.Data.Entity.DTO;
using LI.Model.BusinessModel.Awareness;
using LI.Model.BusinessModel.Dossier;
using LI.Model.BusinessModel.Logging;
using LI.Model.BusinessModel.User;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text.RegularExpressions;
using static System.FormattableString;
using IShareUnitOfWork = LI.Data.Repository.Awareness.IShareUnitOfWork;
using SendSharingAssignedNotificationEmail = LI.Model.BusinessModel.Awareness.SendSharingAssignedNotificationEmail;
using SendSharingRemovedNotificationEmail = LI.Model.BusinessModel.Awareness.SendSharingRemovedNotificationEmail;

namespace LI.BusinessLayer.Awareness
{
    /// <summary>
    /// Alert sharing class
    /// </summary>
    /// <seealso cref="BusinessBase" />
    /// <seealso cref="IShare" />
    public class Share : BusinessBase, IShare
    {
        #region Member variables

        /// <summary>
        /// The alert authorization
        /// </summary>
        private readonly IAlertAuthorization _alertAuthorization;

        /// <summary>
        /// The alert notification sender
        /// </summary>
        private readonly IAlertNotificationSender _alertNotificationSender;

        /// <summary>
        /// The awareness widget manager
        /// </summary>
        private readonly IAwarenessWidgetManager _awarenessWidgetManager;

        /// <summary>
        /// The share unit of work
        /// </summary>
        private readonly IShareUnitOfWork _shareUnitOfWork;

        /// <summary>
        /// The assign
        /// </summary>
        private const string Assign = "A";

        /// <summary>
        /// The remove
        /// </summary>
        private const string Remove = "R";

        /// <summary>
        /// The logger
        /// </summary>
        private readonly ILogger _logger;

        /// <summary>
        /// The dossier logger
        /// </summary>
        private readonly IDossierLogger _dossierLogger;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="Share" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="alertAuthorization">The alert authorization.</param>
        /// <param name="alertNotificationSender">The alert notification sender.</param>
        /// <param name="awarenessWidgetManager">The awareness widget manager.</param>
        /// <param name="shareUnitOfWork">The share unit of work.</param>
        /// <param name="logger">The logger.</param>
        /// <param name="dossierLogger">The dossier logger.</param>
        public Share(string subSiteCode, IAlertAuthorization alertAuthorization, IAlertNotificationSender alertNotificationSender, IAwarenessWidgetManager awarenessWidgetManager, IShareUnitOfWork shareUnitOfWork, ILogger logger, IDossierLogger dossierLogger)
        {
            _alertAuthorization = alertAuthorization;
            _alertNotificationSender = alertNotificationSender;
            _awarenessWidgetManager = awarenessWidgetManager;
            _shareUnitOfWork = shareUnitOfWork;
            _logger = logger;
            _dossierLogger = dossierLogger;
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
            _alertAuthorization.SubSiteCode = subSiteCode;
            _alertNotificationSender.SubSiteCode = subSiteCode;
            _awarenessWidgetManager.SubSiteCode = subSiteCode;
            _dossierLogger.SubSiteCode = subSiteCode;
            base.OnSubSiteCodeChange(subSiteCode);
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            _alertAuthorization.UiCultureCode = uiCultureCode;
            _alertNotificationSender.UiCultureCode = uiCultureCode;
            _awarenessWidgetManager.UiCultureCode = uiCultureCode;
            _dossierLogger.UiCultureCode = uiCultureCode;
            base.OnUiCultureCodeChange(uiCultureCode);
        }

        /// <summary>
        /// Saves the specified request.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns the operation status.
        /// </returns>
        public string Save(SharedAlertRequest requestData)
        {
            var companyAccessRights = string.Empty;
            var alertName = string.Empty;
            if (requestData == null)
            {
                return ResponseStatus.Invalid;
            }
            if (!_alertAuthorization.AuthorizeAlertAccess(requestData.UserId, new List<int> { requestData.AlertId }, AlertAuthorizationMode.Owner))
            {
                return ResponseStatus.NoAccess;
            }
            var alertInfo = _shareUnitOfWork.AlertRepository.GetAlertDetails(requestData.AlertId);
            if (alertInfo != null)
            {
                if (alertInfo.UserID != requestData.UserId)
                {
                    return ResponseStatus.NoAccess;
                }

                if (alertInfo.Type.HasValue && alertInfo.Type == SharingTypes.Company && !string.IsNullOrWhiteSpace(requestData.CompanyAccessType))
                {
                    companyAccessRights = string.Equals(requestData.CompanyAccessType, SharingAccessType.Write, StringComparison.OrdinalIgnoreCase) ? SharingAccessType.Write : SharingAccessType.Read;
                }
                alertName = alertInfo.Name;
            }
            switch (requestData.SharingType)
            {
                case SharingTypes.Group:
                    var isNoSharedUser = false;
                    var isNoSharedDept = false;
                    var saveSharedAlert = SaveIndividual(companyAccessRights, alertName, requestData, ref isNoSharedUser, ref isNoSharedDept);
                    if (isNoSharedDept && isNoSharedUser)
                    {
                        ChangeAlertToPrivate(requestData.AlertId);
                    }
                    if (saveSharedAlert != null)
                    {
                        _alertNotificationSender.SendSharingAssignedNotificationEmail(saveSharedAlert.SendSharingAssignedNotificationEmail, requestData.Email);
                        _alertNotificationSender.SendSharingRemovedNotificationEmail(saveSharedAlert.SendSharingRemovedNotificationEmail, requestData.Email);
                    }
                    break;
                case SharingTypes.Company:
                    ShareForCompany(alertName, requestData);
                    break;
                default:
                    ProcessPrivateSharing(requestData, alertName);
                    break;
            }
            var homepageAwareness = new HomepageAwareness
            {
                UserId = requestData.UserId,
                AwarenessId = requestData.AlertId,
                IsPinned = false,
                ModifiedDate = DateTime.Now,
                AwarenessType = AwarenessFixFilterType.Alert
            };
            _awarenessWidgetManager.AddUnpinnedAwareness(homepageAwareness, false);
            return ResponseStatus.Success;
        }

        /// <summary>
        /// Saves the individual.
        /// </summary>
        /// <param name="companyAccessRights">The company access rights.</param>
        /// <param name="alertName">Name of the alert.</param>
        /// <param name="requestData">The request data.</param>
        /// <param name="isNoSharedUser">if set to <c>true</c> if no shared user.</param>
        /// <param name="isNoSharedDept">if set to <c>true</c> if no shared dept.</param>
        /// <returns>
        /// Returns Save shared alert
        /// </returns>
        private SaveSharedAlert SaveIndividual(string companyAccessRights, string alertName, SharedAlertRequest requestData, ref bool isNoSharedUser, ref bool isNoSharedDept)
        {
            var sharedAlertUserInformation = new List<SharedAlertUserInformation>();
            var sharedAlertEmailInformation = new List<SharedAlertEmailInformation>();
            SaveIndividualUsers(ref isNoSharedUser, requestData, sharedAlertUserInformation, sharedAlertEmailInformation);
            SaveDepartments(ref isNoSharedDept, requestData, sharedAlertUserInformation, sharedAlertEmailInformation);
            return SaveSharingAndSendMail(companyAccessRights, alertName, sharedAlertUserInformation, sharedAlertEmailInformation, requestData);
        }

        /// <summary>
        /// Processes the private sharing.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <param name="alertName">Name of the alert.</param>
        private void ProcessPrivateSharing(SharedAlertRequest requestData, string alertName)
        {
            var sharedAlertUserEmails = _shareUnitOfWork.SharedAlertRepository.GetAlertSharedUserEmails(requestData.AlertId);
            if (sharedAlertUserEmails.HasItem() && requestData.SendNotification)
            {
                var sendShareAlertEmail = new SendShareAlertEmail { AlertName = alertName, Owner = requestData.UserName, Email = requestData.Email };
                sendShareAlertEmail.UserEmails.AddRange(sharedAlertUserEmails);
                if (requestData.EmailTemplateData != null)
                {
                    sendShareAlertEmail.Placeholder.AddRange(requestData.EmailTemplateData.GlobalPlaceholders);
                }
                var sendSharingRemovedNotificationEmail = SendSharingRemovedNotificationMail(sendShareAlertEmail);
                _alertNotificationSender.SendSharingRemovedNotificationEmail(sendSharingRemovedNotificationEmail, requestData.Email);
            }
            RemoveSharing(requestData.AlertId, requestData.UserId);
            var alert = new LI.Data.Entity.Alert
            {
                ID = requestData.AlertId,
                Type = SharingTypes.Private,
                CompanyAccessRights = null,
                SendNotification = requestData.SendNotification,
                NoAlertToOwner = requestData.IsNoAlertsToOwner,
                CopyTo = requestData.CopyToItem.ToSeparateString(";")
            };
            var alertDetails = _shareUnitOfWork.AlertRepository.GetAlertDetails(requestData.AlertId);
            _shareUnitOfWork.AlertRepository.UpdateSharedAlert(alert);
            if (alertDetails != null)
            {
                LogAlertModified(alert, requestData.UserId, alertDetails);
            }
        }

        /// <summary>
        /// Sends the sharing removed notification mail.
        /// </summary>
        /// <param name="sendShareAlertEmail">The send share alert email.</param>
        /// <returns>
        /// Return send sharing removed notification email class
        /// </returns>
        private static SendSharingRemovedNotificationEmail SendSharingRemovedNotificationMail(SendShareAlertEmail sendShareAlertEmail)
        {
            var sendSharingRemovedNotificationEmail = new SendSharingRemovedNotificationEmail();
            if (sendShareAlertEmail.UserEmails.HasItem())
            {
                var templatePlaceholder = new Dictionary<string, string> { { Placeholder.OwnerName, sendShareAlertEmail.Owner }, { Placeholder.AlertName, sendShareAlertEmail.AlertName } };
                sendSharingRemovedNotificationEmail.GlobalPlaceholders.AddRange(sendShareAlertEmail.Placeholder);
                sendSharingRemovedNotificationEmail.TemplatePlaceholders.AddRange(templatePlaceholder);
                sendSharingRemovedNotificationEmail.TemplateKey = Template.AlertSharingRemoved;
                sendSharingRemovedNotificationEmail.RemoveShareEmails.AddRange(sendShareAlertEmail.UserEmails);
            }
            return sendSharingRemovedNotificationEmail;
        }

        /// <summary>
        /// Removes the sharing.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        /// <param name="userId">The user identifier.</param>
        private void RemoveSharing(int alertId, int userId)
        {
            _shareUnitOfWork.SharedAlertRepository.DeleteByAlertId(alertId);
            _shareUnitOfWork.ShareAlertDeptRepository.DeleteByAlertId(alertId);
            var dossierHeaderAlertMappings = _shareUnitOfWork.DossierHeaderAlertMappingRepository.RemoveHeaderMappingForUnsharedAlerts(alertId, null);
            if (dossierHeaderAlertMappings.Count > 0)
            {
                foreach (var mapping in dossierHeaderAlertMappings)
                {
                    _dossierLogger.LogDossierAlertMapping(new DossierHeaderAlertMappingLog { EventId = EventType.RemoveAlertMappingFromDossier, DossierId = mapping.DossierID, DossierHeaderId = mapping.DossierHeaderID, AlertId = alertId, UserId = userId, Reason = DossierHeaderAlertMappingReason.SharingAlertChanges });
                }
            }
        }

        /// <summary>
        /// Shares for company.
        /// </summary>
        /// <param name="alertName">Name of the alert.</param>
        /// <param name="requestData">The request data.</param>
        private void ShareForCompany(string alertName, SharedAlertRequest requestData)
        {
            var sharedAlertData = new SharedAlertData
            {
                AlertType = SharingTypes.Company,
                CompanyAccessRights = requestData.CompanyAccessType,
                AlertId = requestData.AlertId,
                IsSendNotification = requestData.SendNotification,
                IsNoAlertToOwner = requestData.IsNoAlertsToOwner,
                CopyTo = requestData.CopyToItem.ToSeparateString(";"),
                UserId = requestData.UserId,
                CompanyId = requestData.CompanyId
            };
            UpdateAlertInformation(sharedAlertData);
            if (requestData.SendNotification)
            {
                var sendSharingAssignedNotificationEmail = SendNotificationMailsForCompany(alertName, requestData);
                _alertNotificationSender.SendSharingAssignedNotificationEmail(sendSharingAssignedNotificationEmail, requestData.Email);
            }
        }

        /// <summary>
        /// Updates the alert information.
        /// </summary>
        /// <param name="sharedAlertData">The shared alert data.</param>
        private void UpdateAlertInformation(SharedAlertData sharedAlertData)
        {
            if (sharedAlertData.AlertType == SharingTypes.Company)
            {
                var oldSharedAlertData = _shareUnitOfWork.SharedAlertRepository.GetSharedAlertsByAlertId(sharedAlertData.AlertId);
                _shareUnitOfWork.SharedAlertRepository.DeleteByAlertId(sharedAlertData.AlertId);
                _shareUnitOfWork.ShareAlertDeptRepository.DeleteByAlertId(sharedAlertData.AlertId);
                _shareUnitOfWork.AppUserRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
                var companyUserDetails = _shareUnitOfWork.AppUserRepository.GetCompanyUserDetails(sharedAlertData.UserId, sharedAlertData.CompanyId);
                if (companyUserDetails.HasData(0))
                {
                    var sharedAlerts = new List<SharedAlert>();
                    foreach (DataRow companyUserDetail in companyUserDetails.Tables[0].Rows)
                    {
                        DateTime? lastSearchDate = null;
                        var isSubscribedForEmail = true;
                        if (oldSharedAlertData.HasItem())
                        {
                            var item = oldSharedAlertData.FirstOrDefault(x => x.UserID == companyUserDetail.Field<int>("UserId"));
                            if (item != null)
                            {
                                lastSearchDate = item.LastSearchDate;
                                isSubscribedForEmail = item.IsSubscribedForEmail;
                            }
                        }
                        var sharedAlert = new SharedAlert
                        {
                            AlertID = sharedAlertData.AlertId,
                            UserID = companyUserDetail.Field<int>("UserId"),
                            AccessRights = sharedAlertData.CompanyAccessRights,
                            AddedFrom = AlertSharingAddedFromType.Company,
                            LastSearchDate = lastSearchDate,
                            IsSubscribedForEmail = isSubscribedForEmail
                        };
                        sharedAlerts.Add(sharedAlert);
                    }
                    _shareUnitOfWork.SharedAlertRepository.Add(sharedAlerts);
                }
                var sharedAlertUserIds = _shareUnitOfWork.SharedAlertRepository.GetSharedAlertUserIds(sharedAlertData.AlertId);
                if (sharedAlertUserIds.HasItem())
                {
                    var dossierHeaderAlertMappings = _shareUnitOfWork.DossierHeaderAlertMappingRepository.RemoveHeaderMappingForUnsharedAlerts(sharedAlertData.AlertId, sharedAlertUserIds);
                    if (dossierHeaderAlertMappings.Count > 0)
                    {
                        foreach (var mapping in dossierHeaderAlertMappings)
                        {
                            _dossierLogger.LogDossierAlertMapping(new DossierHeaderAlertMappingLog { EventId = EventType.RemoveAlertMappingFromDossier, DossierId = mapping.DossierID, DossierHeaderId = mapping.DossierHeaderID, AlertId = sharedAlertData.AlertId, UserId = sharedAlertData.UserId, Reason = DossierHeaderAlertMappingReason.SharingAlertChanges });
                        }
                    }
                }
            }
            var alert = new LI.Data.Entity.Alert
            {
                ID = sharedAlertData.AlertId,
                CompanyAccessRights = sharedAlertData.CompanyAccessRights,
                Type = sharedAlertData.AlertType,
                SendNotification = sharedAlertData.IsSendNotification,
                NoAlertToOwner = sharedAlertData.IsNoAlertToOwner,
                CopyTo = sharedAlertData.CopyTo
            };
            var alertDetails = _shareUnitOfWork.AlertRepository.GetAlertDetails(sharedAlertData.AlertId);
            _shareUnitOfWork.AlertRepository.UpdateSharedAlert(alert);
            if (alertDetails != null)
            {
                LogAlertModified(alert, sharedAlertData.UserId, alertDetails);

            }
        }

        /// <summary>
        /// Sends the notification mails for company.
        /// </summary>
        /// <param name="alertName">Name of the alert.</param>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Return send sharing assigned notification email class to whom access is assign at company level sharing
        /// </returns>
        private SendSharingAssignedNotificationEmail SendNotificationMailsForCompany(string alertName, SharedAlertRequest requestData)
        {
            var responseData = new SendSharingAssignedNotificationEmail();
            var companyUsers = _shareUnitOfWork.AppUserRepository.GetCompanyUserDetails(requestData.UserId, requestData.CompanyId);
            if (companyUsers.HasData(0))
            {
                var reEmail = new Regex(EmailAddressRegex.Email, RegexOptions.None, TimeSpan.FromSeconds(60));
                var accessAssignUsers = companyUsers.Tables[0].AsEnumerable().Where(x => !string.IsNullOrWhiteSpace(x.Field<string>("Email")) && reEmail.IsMatch(x.Field<string>("Email"))).Select(x => new SharedAlertEmailInformation { Email = x.Field<string>("Email"), AccessRights = requestData.CompanyAccessType }).ToList();
                var shareAlertSendEmailRequest = new SendShareAlertEmail { AlertName = alertName, Owner = requestData.UserName, Email = requestData.Email };
                if (requestData.EmailTemplateData != null)
                {
                    shareAlertSendEmailRequest.Placeholder.AddRange(requestData.EmailTemplateData.GlobalPlaceholders);
                }
                responseData = SendSharingAssignedNotificationMail(accessAssignUsers, shareAlertSendEmailRequest);
            }
            return responseData;
        }

        /// <summary>
        /// Sends the sharing assigned notification mail.
        /// </summary>
        /// <param name="accessAssignUsers">The access assign users.</param>
        /// <param name="shareAlertSendEmail">The share alert send email.</param>
        /// <returns>
        /// Returns Send sharing assigned notification email
        /// </returns>
        private static SendSharingAssignedNotificationEmail SendSharingAssignedNotificationMail(ICollection<SharedAlertEmailInformation> accessAssignUsers, SendShareAlertEmail shareAlertSendEmail)
        {
            var sendSharedAlertEmail = new SendSharingAssignedNotificationEmail();
            var reEmail = new Regex(EmailAddressRegex.Email, RegexOptions.None, TimeSpan.FromSeconds(60));
            var readAccessMailingList = new List<string>();
            var writeAccessMailingList = new List<string>();
            if (accessAssignUsers.HasItem())
            {
                foreach (var userInfo in accessAssignUsers.Where(userInfo => userInfo.Email != null && reEmail.IsMatch(userInfo.Email)))
                {
                    if (string.Equals(userInfo.AccessRights, SharingAccessType.Read, StringComparison.OrdinalIgnoreCase))
                    {
                        readAccessMailingList.Add(userInfo.Email);
                    }
                    else if (string.Equals(userInfo.AccessRights, SharingAccessType.Write, StringComparison.OrdinalIgnoreCase))
                    {
                        writeAccessMailingList.Add(userInfo.Email);
                    }
                }
            }
            var templatePlaceholder = new Dictionary<string, string> { { Placeholder.OwnerName, shareAlertSendEmail.Owner }, { Placeholder.AlertName, shareAlertSendEmail.AlertName } };
            sendSharedAlertEmail.GlobalPlaceholders.AddRange(shareAlertSendEmail.Placeholder);
            sendSharedAlertEmail.TemplatePlaceholders.AddRange(templatePlaceholder);
            sendSharedAlertEmail.TemplateKey = Template.AlertSharingGranted;
            sendSharedAlertEmail.ReadAccessMailingList.AddRange(readAccessMailingList);
            sendSharedAlertEmail.WriteAccessMailingList.AddRange(writeAccessMailingList);
            return sendSharedAlertEmail;
        }

        /// <summary>
        /// Saves the individual users.
        /// </summary>
        /// <param name="isNoSharedUser">if set to <c>true</c> if no shared user.</param>
        /// <param name="requestData">The request data.</param>
        /// <param name="sharedAlertUserInformation">The shared alert user information.</param>
        /// <param name="sharedAlertEmailInformation">The shared alert email information.</param>
        private void SaveIndividualUsers(ref bool isNoSharedUser, SharedAlertRequest requestData, ICollection<SharedAlertUserInformation> sharedAlertUserInformation, ICollection<SharedAlertEmailInformation> sharedAlertEmailInformation)
        {
            var tempUsers = new List<UserSharingData>();
            var dsInitialUsers = _shareUnitOfWork.SharedAlertRepository.GetAlertSharedUsers(requestData.AlertId);
            if (requestData.SharingList.HasItem())
            {
                var userIdsToShare = requestData.SharingList.Where(itm => string.Equals(itm.ItemType, SharingTypeFilter.User, StringComparison.Ordinal)).Select(u => u.UserId).ToList();
                if (userIdsToShare.Count > 0)
                {
                    var users = _shareUnitOfWork.AppUserRepository.GetUserOfCompanyByUserId(requestData.UserId, userIdsToShare);
                    if (users != null && users.Count > 0)
                    {
                        tempUsers = requestData.SharingList.Where(itm => string.Equals(itm.ItemType, SharingTypeFilter.User, StringComparison.Ordinal) && users.Contains(itm.UserId)).Select(itm => new UserSharingData
                        {
                            UserId = itm.UserId,
                            AccessType = itm.AccessType,
                            ItemType = itm.ItemType,
                            Department = string.Empty
                        }).ToList();
                    }
                }
            }
            if (tempUsers.HasItem())
            {
                foreach (var item in tempUsers)
                {
                    var sharedUserInfo = new SharedAlertUserInformation { UserId = item.UserId, AccessRights = item.AccessType == SharingAccessType.Read ? SharingAccessType.Read : SharingAccessType.Write, AddedFrom = AlertSharingAddedFromType.Individual };
                    sharedAlertUserInformation.Add(sharedUserInfo);
                    var sharedEmailInfo = new SharedAlertEmailInformation { UserId = item.UserId, AccessRights = item.AccessType == SharingAccessType.Read ? SharingAccessType.Read : SharingAccessType.Write };
                    sharedAlertEmailInformation.Add(sharedEmailInfo);
                }
            }
            else
            {
                var departments = requestData.SharingList.Where(itm => string.Equals(itm.ItemType, SharingTypeFilter.Department, StringComparison.Ordinal)).Select(x => x.Department).ToList();
                _shareUnitOfWork.SharedAlertRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
                _shareUnitOfWork.SharedAlertRepository.DeleteIndividualUserSharingFromAlert(departments, requestData.CompanyId, requestData.AlertId);
                var sharedAlertUserIds = _shareUnitOfWork.SharedAlertRepository.GetSharedAlertUserIds(requestData.AlertId);
                if (sharedAlertUserIds.HasItem())
                {
                    var dossierHeaderAlertMappings = _shareUnitOfWork.DossierHeaderAlertMappingRepository.RemoveHeaderMappingForUnsharedAlerts(requestData.AlertId, sharedAlertUserIds);
                    if (dossierHeaderAlertMappings.Count > 0)
                    {
                        foreach (var mapping in dossierHeaderAlertMappings)
                        {
                            _dossierLogger.LogDossierAlertMapping(new DossierHeaderAlertMappingLog { EventId = EventType.RemoveAlertMappingFromDossier, DossierId = mapping.DossierID, DossierHeaderId = mapping.DossierHeaderID, AlertId = requestData.AlertId, UserId = requestData.UserId, Reason = DossierHeaderAlertMappingReason.SharingAlertChanges });
                        }
                    }
                }
                isNoSharedUser = true;
            }
            RemoveDossierHeaderMapping(requestData.AlertId, sharedAlertUserInformation, dsInitialUsers, requestData.UserId);
            GetFilteredUsers(sharedAlertEmailInformation, dsInitialUsers);
        }

        /// <summary>
        /// Gets the filtered users.
        /// </summary>
        /// <param name="sharedAlertEmailInformation">The shared alert email information.</param>
        /// <param name="dsInitialUsers">The ds initial users.</param>
        private void GetFilteredUsers(ICollection<SharedAlertEmailInformation> sharedAlertEmailInformation, ICollection<SharedAlertDTO> dsInitialUsers)
        {
            var userIdForSend = new List<int>();
            var userIdForRemove = new List<int>();

            if (dsInitialUsers.HasItem())
            {
                if (sharedAlertEmailInformation.HasItem())
                {
                    userIdForSend.AddRange(from alertEmailInformation in sharedAlertEmailInformation where !dsInitialUsers.Any(x => x.UserID == alertEmailInformation.UserId && x.AccessRights == alertEmailInformation.AccessRights) select alertEmailInformation.UserId);
                }
                foreach (var userId in dsInitialUsers.Select(x => x.UserID))
                {
                    if (sharedAlertEmailInformation.HasItem())
                    {
                        var selectedUserIdList = sharedAlertEmailInformation.Select(emailInfo => emailInfo.UserId).ToList();
                        if (!selectedUserIdList.Contains(userId))
                        {
                            userIdForRemove.Add(userId);
                        }
                    }
                    else
                    {
                        userIdForRemove.Add(userId);
                    }
                }
            }
            else
            {
                userIdForSend.AddRange(sharedAlertEmailInformation.Select(item => item.UserId));
            }
            GetAssignedUsers(userIdForSend, sharedAlertEmailInformation);
            GetRemovedUsers(userIdForRemove, sharedAlertEmailInformation);
        }

        /// <summary>
        /// Gets the assigned users.
        /// </summary>
        /// <param name="userIdForSend">The user identifier for send.</param>
        /// <param name="sharedAlertEmailInformation">The shared alert email information.</param>
        private void GetAssignedUsers(ICollection<int> userIdForSend, ICollection<SharedAlertEmailInformation> sharedAlertEmailInformation)
        {
            if (userIdForSend != null && userIdForSend.Count == 0)
            {
                return;
            }
            _shareUnitOfWork.AppUserRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            var dsSharedUserEmail = _shareUnitOfWork.AppUserRepository.GetUserEmailAddress(userIdForSend);
            if (dsSharedUserEmail.HasData(0))
            {
                foreach (DataRow dr in dsSharedUserEmail.Tables[0].Rows)
                {
                    var sharedEmailInfo = sharedAlertEmailInformation.FirstOrDefault(f => f.UserId == dr.Field<int>("UserId"));
                    if (sharedEmailInfo != null)
                    {
                        sharedEmailInfo.Email = dr.Field<string>("Email");
                        sharedEmailInfo.RemoveOrAssign = Assign;
                    }
                }
            }
        }

        /// <summary>
        /// Gets the removed users.
        /// </summary>
        /// <param name="userIdRemoved">The user identifier removed.</param>
        /// <param name="sharedAlertEmailInformation">The shared alert email information.</param>
        private void GetRemovedUsers(ICollection<int> userIdRemoved, ICollection<SharedAlertEmailInformation> sharedAlertEmailInformation)
        {
            if (userIdRemoved != null && userIdRemoved.Count == 0) return;
            _shareUnitOfWork.AppUserRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            var dsSharedUserEmail = _shareUnitOfWork.AppUserRepository.GetUserEmailAddress(userIdRemoved);
            if (dsSharedUserEmail.HasData())
            {
                foreach (DataRow sharedUserEmail in dsSharedUserEmail.Tables[0].Rows)
                {
                    var isExist = sharedAlertEmailInformation.Any(x => x.UserId == sharedUserEmail.Field<int>("UserId"));
                    if (!isExist)
                    {
                        var sharedAlertInformation = new SharedAlertEmailInformation
                        {
                            UserId = sharedUserEmail.Field<int>("UserId"),
                            Email = sharedUserEmail.Field<string>("Email"),
                            AccessRights = string.Empty,
                            RemoveOrAssign = Remove
                        };
                        sharedAlertEmailInformation.Add(sharedAlertInformation);
                    }
                }
            }
        }

        /// <summary>
        /// Saves the departments.
        /// </summary>
        /// <param name="isNoSharedDept">if set to <c>true</c> [is no shared dept].</param>
        /// <param name="requestData">The request data.</param>
        /// <param name="sharedAlertUserInformation">The shared alert user information.</param>
        /// <param name="sharedAlertEmailInformation">The shared alert email information.</param>
        private void SaveDepartments(ref bool isNoSharedDept, SharedAlertRequest requestData, ICollection<SharedAlertUserInformation> sharedAlertUserInformation, ICollection<SharedAlertEmailInformation> sharedAlertEmailInformation)
        {
            var tempDepartment = new List<UserSharingData>();
            _shareUnitOfWork.SharedAlertRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            var dsSharedDepartment = _shareUnitOfWork.SharedAlertRepository.GetSharedAlertDepartments(requestData.AlertId, requestData.CompanyId);
            if (requestData.SharingList.HasItem())
            {
                tempDepartment = requestData.SharingList.Where(itm => itm.ItemType == SharingTypeFilter.Department).Select(itm => new UserSharingData
                {
                    UserId = 0,
                    AccessType = itm.AccessType,
                    ItemType = itm.ItemType,
                    Department = itm.Department
                }).ToList();
            }
            var sharedAlertData = new SharedAlertData { AlertId = requestData.AlertId };
            var departments = new List<string>();
            if (tempDepartment.HasItem())
            {
                foreach (var item in tempDepartment)
                {
                    var sharedDepartmentAccessRight = new SharedDepartmentAccessRight
                    {
                        AccessRight = item.AccessType == SharingAccessType.Read ? SharingAccessType.Read : SharingAccessType.Write,
                        Department = item.Department
                    };
                    sharedAlertData.SharedDepartmentAccessRight.Add(sharedDepartmentAccessRight);
                    departments.Add(item.Department);
                }
            }
            else
            {
                _shareUnitOfWork.ShareAlertDeptRepository.DeleteByAlertId(requestData.AlertId);
                isNoSharedDept = true;
            }
            UpdateDepartmentAccessRights(sharedAlertData);
            FillDepartmentUsers(departments, requestData, sharedAlertUserInformation, sharedAlertEmailInformation);
            GetFilteredDepartmentUser(sharedAlertData, requestData, sharedAlertEmailInformation, ref dsSharedDepartment);
        }

        /// <summary>
        /// Updates the department access rights.
        /// </summary>
        /// <param name="sharedAlertData">The shared alert data.</param>
        private void UpdateDepartmentAccessRights(SharedAlertData sharedAlertData)
        {
            _shareUnitOfWork.ShareAlertDeptRepository.DeleteByAlertId(sharedAlertData.AlertId);
            if (sharedAlertData.SharedDepartmentAccessRight.HasItem())
            {
                var shareAlertDepartments = new List<ShareAlertDept>();
                foreach (var sharedDepartmentAccessRight in sharedAlertData.SharedDepartmentAccessRight)
                {
                    var sharedDepartmentDetail = new ShareAlertDept { AlertID = sharedAlertData.AlertId, DepartmentName = sharedDepartmentAccessRight.Department, AccessRights = sharedDepartmentAccessRight.AccessRight };
                    shareAlertDepartments.Add(sharedDepartmentDetail);
                }
                _shareUnitOfWork.ShareAlertDeptRepository.Add(shareAlertDepartments);
            }
        }

        /// <summary>
        /// Fills the department users.
        /// </summary>
        /// <param name="departmentList">The department list.</param>
        /// <param name="requestData">The request data.</param>
        /// <param name="sharedAlertUserInformation">The shared alert user information.</param>
        /// <param name="sharedAlertEmailInformation">The shared alert email information.</param>
        private void FillDepartmentUsers(ICollection<string> departmentList, SharedAlertRequest requestData, ICollection<SharedAlertUserInformation> sharedAlertUserInformation, ICollection<SharedAlertEmailInformation> sharedAlertEmailInformation)
        {
            if (departmentList != null && departmentList.Count == 0) return;
            _shareUnitOfWork.AppUserRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            var dsSharedDeptUsers = _shareUnitOfWork.AppUserRepository.GetSharedUserEmailDepartment(departmentList, requestData.AlertId, requestData.CompanyId, requestData.UserId);
            if (dsSharedDeptUsers.HasData())
            {
                foreach (DataRow item in dsSharedDeptUsers.Tables[0].Rows)
                {
                    var currentUserId = item.Field<int>("UserId");
                    var alreadySelectedUser = from sharedAlert in sharedAlertUserInformation where sharedAlert.UserId == currentUserId select sharedAlert.UserId;
                    if (!alreadySelectedUser.Any())
                    {
                        var sharedEmailInfo = sharedAlertEmailInformation.FirstOrDefault(f => f.UserId == currentUserId && f.RemoveOrAssign == Remove);
                        if (sharedEmailInfo != null)
                        {
                            continue;
                        }

                        var userInfo = new SharedAlertUserInformation { UserId = currentUserId, AccessRights = item.Field<string>("AccessRights"), AddedFrom = AlertSharingAddedFromType.Department };
                        sharedAlertUserInformation.Add(userInfo);
                    }
                }
            }
        }

        /// <summary>
        /// Gets the filtered department user.
        /// </summary>
        /// <param name="sharedAlertData">The shared alert data.</param>
        /// <param name="requestData">The request data.</param>
        /// <param name="sharedAlertEmailInformation">The shared alert email information.</param>
        /// <param name="dsSharedDepartment">The ds shared department.</param>
        private void GetFilteredDepartmentUser(SharedAlertData sharedAlertData, SharedAlertRequest requestData, ICollection<SharedAlertEmailInformation> sharedAlertEmailInformation, ref DataSet dsSharedDepartment)
        {
            var departmentToSend = new List<string>();
            var departmentToRemove = new List<string>();
            var departments = new List<string>();
            if (sharedAlertData.SharedDepartmentAccessRight.HasItem())
            {
                departments.AddRange(sharedAlertData.SharedDepartmentAccessRight.Select(sharedDepartmentAccessRight => sharedDepartmentAccessRight.Department));
            }
            if (dsSharedDepartment.HasData())
            {
                if (sharedAlertData.SharedDepartmentAccessRight.HasItem())
                {
                    foreach (var sharedDepartmentAccessRight in sharedAlertData.SharedDepartmentAccessRight)
                    {
                        if (!string.IsNullOrWhiteSpace(sharedDepartmentAccessRight.Department))
                        {
                            var alreadyAddedDepartment = dsSharedDepartment.Tables[0].AsEnumerable().FirstOrDefault(dept => string.Equals(dept["DepartmentName"].ToString(), sharedDepartmentAccessRight.Department, StringComparison.OrdinalIgnoreCase) && string.Equals(dept["AccessRights"].ToString(), sharedDepartmentAccessRight.AccessRight, StringComparison.OrdinalIgnoreCase));
                            if (alreadyAddedDepartment == null)
                            {
                                departmentToSend.Add(sharedDepartmentAccessRight.Department);
                            }
                        }
                        departments.Add(sharedDepartmentAccessRight.Department);
                    }
                }
                foreach (DataRow dr in dsSharedDepartment.Tables[0].Rows)
                {
                    if (departments.Count > 0 && !departments.Contains(dr["DepartmentName"].ToString()))
                    {
                        departmentToRemove.Add(dr["DepartmentName"].ToString());
                    }
                    else if (!departments.HasItem())
                    {
                        departmentToRemove.Add(dr["DepartmentName"].ToString());
                    }
                }
            }
            else
            {
                departmentToSend = departments.ToList();
            }
            SetUsersAssignedDepartments(departmentToSend, requestData, sharedAlertEmailInformation);
            SetUsersRemovedDepartment(departmentToRemove, requestData.CompanyId, requestData.UserId, sharedAlertEmailInformation);
        }

        /// <summary>
        /// Sets the users assigned departments.
        /// </summary>
        /// <param name="department">The department.</param>
        /// <param name="requestData">The request data.</param>
        /// <param name="sharedAlertEmailInformation">The shared alert email information.</param>
        private void SetUsersAssignedDepartments(ICollection<string> department, SharedAlertRequest requestData, ICollection<SharedAlertEmailInformation> sharedAlertEmailInformation)
        {
            if (!department.HasItem()) return;
            _shareUnitOfWork.AppUserRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            var dsSharedUserEmail = _shareUnitOfWork.AppUserRepository.GetSharedUserEmailDepartment(department, requestData.AlertId, requestData.CompanyId, requestData.UserId);
            if (dsSharedUserEmail.HasData(0))
            {
                foreach (DataRow dr in dsSharedUserEmail.Tables[0].Rows)
                {
                    var currentUserId = dr.Field<int>("UserId");
                    var alreadySelectedUser = from sharedAlertEmail in sharedAlertEmailInformation where sharedAlertEmail.UserId == currentUserId select sharedAlertEmail.UserId;
                    if (alreadySelectedUser.Any())
                    {
                        continue;
                    }
                    var sharedEmailInfo = sharedAlertEmailInformation.FirstOrDefault(f => f.UserId == currentUserId && f.RemoveOrAssign == Remove);
                    if (sharedEmailInfo == null)
                    {
                        var emailInfo = new SharedAlertEmailInformation { UserId = currentUserId, AccessRights = dr.Field<string>("AccessRights"), RemoveOrAssign = Assign, Email = dr.Field<string>("Email") };
                        sharedAlertEmailInformation.Add(emailInfo);
                    }
                }
            }
        }

        /// <summary>
        /// Sets the users removed department.
        /// </summary>
        /// <param name="department">The department.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="ownerId">The owner identifier.</param>
        /// <param name="sharedAlertEmailInformation">The shared alert email information.</param>
        private void SetUsersRemovedDepartment(ICollection<string> department, int companyId, int ownerId, ICollection<SharedAlertEmailInformation> sharedAlertEmailInformation)
        {
            if (!department.HasItem()) return;
            _shareUnitOfWork.AppUserRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            var dsSharedUserEmail = _shareUnitOfWork.AppUserRepository.GetRemoveSharedUserEmailDepartment(department, companyId, ownerId);
            if (dsSharedUserEmail.HasData())
            {
                foreach (DataRow dr in dsSharedUserEmail.Tables[0].Rows)
                {
                    var alertEmailInformation = new SharedAlertEmailInformation { UserId = Convert.ToInt32(dr.Field<int>("UserId")), AccessRights = string.Empty, Email = dr.Field<string>("Email"), RemoveOrAssign = Remove };
                    sharedAlertEmailInformation.Add(alertEmailInformation);
                }
            }
        }

        /// <summary>
        /// Saves the sharing and send mail.
        /// </summary>
        /// <param name="accessRights">The access rights.</param>
        /// <param name="alertName">Name of the alert.</param>
        /// <param name="sharedAlertUserInformation">The shared alert user information.</param>
        /// <param name="sharedAlertEmailInformation">The shared alert email information.</param>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns Save shared alert
        /// </returns>
        private SaveSharedAlert SaveSharingAndSendMail(string accessRights, string alertName, ICollection<SharedAlertUserInformation> sharedAlertUserInformation, ICollection<SharedAlertEmailInformation> sharedAlertEmailInformation, SharedAlertRequest requestData)
        {
            SaveSharedAlert responseData = null;
            var sharedUsersAndDepartment = GetUserAndDepartments(requestData);
            var alertDetails = _shareUnitOfWork.AlertRepository.GetAlertDetails(requestData.AlertId);
            if (sharedAlertUserInformation != null && sharedAlertUserInformation.Count > 0)
            {
                var updatedSharedAlertUserInformation = sharedAlertUserInformation.GroupBy(f => new { f.UserId, f.AccessRights, f.AddedFrom }).Select(x => new SharedAlertUserInformation { UserId = x.Key.UserId, AccessRights = x.Key.AccessRights, AddedFrom = x.Key.AddedFrom }).ToList();
                var alert = new LI.Data.Entity.Alert
                {
                    ID = requestData.AlertId,
                    CompanyAccessRights = requestData.CompanyAccessType,
                    Type = SharingTypes.Group,
                    SendNotification = requestData.SendNotification,
                    NoAlertToOwner = requestData.IsNoAlertsToOwner,
                    CopyTo = requestData.CopyToItem.ToSeparateString(";")
                };
                UpdateAccessRights(alert, sharedUsersAndDepartment, updatedSharedAlertUserInformation, requestData.UserId);
                if (alertDetails != null)
                {
                    LogAlertModified(alert, requestData.UserId, alertDetails);
                }
                if (requestData.SendNotification)
                {
                    responseData = SendMailWithGroupSharingOrToIndividualUser(accessRights, alertName, requestData, sharedAlertEmailInformation);
                }
            }
            else
            {
                var alert = new LI.Data.Entity.Alert
                {
                    ID = requestData.AlertId,
                    Type = SharingTypes.Group,
                    SendNotification = requestData.SendNotification,
                    NoAlertToOwner = requestData.IsNoAlertsToOwner,
                    CopyTo = requestData.CopyToItem.ToSeparateString(";")
                };
                _shareUnitOfWork.AlertRepository.UpdateSharedAlert(alert);
                if (alertDetails != null)
                {
                    LogAlertModified(alert, requestData.UserId, alertDetails);
                }
                if (requestData.SendNotification)
                {
                    responseData = SendMailWithGroupSharingOrToIndividualUser(accessRights, alertName, requestData, sharedAlertEmailInformation);
                }
            }
            return responseData;
        }

        /// <summary>
        /// Gets the user and departments.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns the user and departments.
        /// </returns>
        private ICollection<SharedAlertData> GetUserAndDepartments(SharedAlertRequest requestData)
        {
            var sharedAlertDetails = new List<SharedAlertData>();
            var sharedAlertUsers = _shareUnitOfWork.SharedAlertRepository.GetAlertSharedUsers(requestData.AlertId);
            if (sharedAlertUsers.HasItem())
            {
                foreach (var sharedAlertUser in sharedAlertUsers)
                {
                    var sharedAlertData = new SharedAlertData
                    {
                        UserId = sharedAlertUser.UserID,
                        IsSubscribedForEmail = sharedAlertUser.IsSubscribedForEmail,
                        LastSearchDate = sharedAlertUser.LastSearchDate
                    };
                    sharedAlertDetails.Add(sharedAlertData);
                }
            }
            _shareUnitOfWork.SharedAlertRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            var sharedAlertDepartment = _shareUnitOfWork.SharedAlertRepository.GetSharedAlertDepartments(requestData.AlertId, requestData.CompanyId);
            if (sharedAlertDepartment.HasData(0))
            {
                var departments = sharedAlertDepartment.Tables[0].AsEnumerable().Select(x => x.Field<string>("DepartmentName")).ToList();
                if (departments.HasItem())
                {
                    var departmentUsers = _shareUnitOfWork.AppUserRepository.GetSharedUserEmailDepartment(departments, requestData.AlertId, requestData.CompanyId, requestData.UserId);
                    if (departmentUsers.HasData(0))
                    {
                        foreach (DataRow departmentUser in departmentUsers.Tables[0].Rows)
                        {
                            var isAdd = true;
                            if (sharedAlertDetails.HasItem())
                            {
                                var row = sharedAlertDetails.Where(x => x.UserId == departmentUser.Field<int>("UserId"));
                                if (row.Any())
                                {
                                    isAdd = false;
                                }
                            }
                            if (isAdd)
                            {
                                var sharedAlertData = new SharedAlertData
                                {
                                    UserId = departmentUser.Field<int>("UserId"),
                                    IsSubscribedForEmail = departmentUser.Field<bool?>("IsSubscribedForEmail"),
                                    LastSearchDate = departmentUser.Field<DateTime?>("LastSearchDate")
                                };
                                sharedAlertDetails.Add(sharedAlertData);
                            }
                        }
                    }
                }
            }
            return sharedAlertDetails;
        }

        /// <summary>
        /// Updates the access rights.
        /// </summary>
        /// <param name="alert">The alert.</param>
        /// <param name="sharedAlertData">The shared alert data.</param>
        /// <param name="updatedSharedAlertUserInformation">The updated shared alert user information.</param>
        /// <param name="userId">The user identifier.</param>
        private void UpdateAccessRights(LI.Data.Entity.Alert alert, ICollection<SharedAlertData> sharedAlertData, ICollection<SharedAlertUserInformation> updatedSharedAlertUserInformation, int userId)
        {
            _shareUnitOfWork.AlertRepository.UpdateSharedAlert(alert);
            _shareUnitOfWork.SharedAlertRepository.DeleteByAlertId(alert.ID);
            if (updatedSharedAlertUserInformation.HasItem())
            {
                var sharedAlerts = new List<SharedAlert>();
                foreach (var sharedAlertUserInformation in updatedSharedAlertUserInformation)
                {
                    DateTime? lastSearchDate = null;
                    var isSubscribedForEmail = true;
                    if (sharedAlertData.HasItem())
                    {
                        var item = sharedAlertData.FirstOrDefault(x => x.UserId == sharedAlertUserInformation.UserId);
                        if (item != null)
                        {
                            lastSearchDate = item.LastSearchDate;
                            isSubscribedForEmail = item.IsSubscribedForEmail ?? true;
                        }
                    }
                    var sharedAlert = new SharedAlert
                    {
                        AlertID = alert.ID,
                        UserID = sharedAlertUserInformation.UserId,
                        AccessRights = sharedAlertUserInformation.AccessRights,
                        AddedFrom = sharedAlertUserInformation.AddedFrom,
                        LastSearchDate = lastSearchDate,
                        IsSubscribedForEmail = isSubscribedForEmail
                    };
                    sharedAlerts.Add(sharedAlert);
                }
                _shareUnitOfWork.SharedAlertRepository.Add(sharedAlerts);
            }
            var sharedAlertUserIds = _shareUnitOfWork.SharedAlertRepository.GetSharedAlertUserIds(alert.ID);
            if (sharedAlertUserIds.HasItem())
            {
                var dossierHeaderAlertMappings = _shareUnitOfWork.DossierHeaderAlertMappingRepository.RemoveHeaderMappingForUnsharedAlerts(alert.ID, sharedAlertUserIds);
                if (dossierHeaderAlertMappings.Count > 0)
                {
                    foreach (var mapping in dossierHeaderAlertMappings)
                    {
                        _dossierLogger.LogDossierAlertMapping(new DossierHeaderAlertMappingLog { EventId = EventType.RemoveAlertMappingFromDossier, DossierId = mapping.DossierID, DossierHeaderId = mapping.DossierHeaderID, AlertId = alert.ID, UserId = userId, Reason = DossierHeaderAlertMappingReason.SharingAlertChanges });
                    }
                }
            }
        }

        /// <summary>
        /// Sends the mail with group sharing or to individual user.
        /// </summary>
        /// <param name="accessRights">The access rights.</param>
        /// <param name="alertName">Name of the alert.</param>
        /// <param name="requestData">The request data.</param>
        /// <param name="sharedAlertEmailInformation">The shared alert email information.</param>
        /// <returns>
        /// Returns Save shared alert
        /// </returns>
        private SaveSharedAlert SendMailWithGroupSharingOrToIndividualUser(string accessRights, string alertName, SharedAlertRequest requestData, ICollection<SharedAlertEmailInformation> sharedAlertEmailInformation)
        {
            var sharedAccessAssign = new List<SharedAlertEmailInformation>();
            var sharedAccessRemove = new List<SharedAlertEmailInformation>();
            var assignAccessEmailInfo = sharedAlertEmailInformation.Where(f => f.RemoveOrAssign == Assign).Select(f => f).ToList();
            if (assignAccessEmailInfo.HasItem())
            {
                sharedAccessAssign = assignAccessEmailInfo;
            }
            var removeAccessEmailInfo = sharedAlertEmailInformation.Where(f => f.RemoveOrAssign == Remove).Select(f => f).ToList();
            if (removeAccessEmailInfo.HasItem())
            {
                sharedAccessRemove = removeAccessEmailInfo;
            }
            if (!string.IsNullOrWhiteSpace(accessRights))
            {
                var dsGetCompUsers = _shareUnitOfWork.AppUserRepository.GetCompanyUserDetails(requestData.CompanyId, requestData.UserId);
                if (dsGetCompUsers.HasData())
                {
                    var alreadyAssignedUserList = (from DataRow drR in dsGetCompUsers.Tables[0].Rows let userId = drR.Field<int>("UserId") let tempRemoveAccessEmail = sharedAccessRemove.Find(f => f.UserId == userId) where tempRemoveAccessEmail == null select new SharedAlertEmailInformation { UserId = userId, Email = drR.Field<string>("Email"), AccessRights = string.Empty, RemoveOrAssign = Remove }).ToList();
                    sharedAccessRemove.AddRange(alreadyAssignedUserList);
                }
            }
            return SendEmailToUsers(requestData, sharedAccessAssign, sharedAccessRemove, alertName);
        }

        /// <summary>
        /// Sends the email to users.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <param name="sharedAccessAssign">The shared access assign.</param>
        /// <param name="sharedAccessRemove">The shared access remove.</param>
        /// <param name="alertName">Name of the alert.</param>
        /// <returns>
        /// Returns Save shared alert
        /// </returns>
        private static SaveSharedAlert SendEmailToUsers(SharedAlertRequest requestData, ICollection<SharedAlertEmailInformation> sharedAccessAssign, ICollection<SharedAlertEmailInformation> sharedAccessRemove, string alertName)
        {
            var saveSharedAlert = new SaveSharedAlert();
            if (sharedAccessAssign.HasItem())
            {
                var shareAlertAssignUserSendEmail = new SendShareAlertEmail { Owner = requestData.UserName, AlertName = alertName, AlertId = requestData.AlertId };
                shareAlertAssignUserSendEmail.Placeholder.AddRange(requestData.EmailTemplateData?.GlobalPlaceholders);
                saveSharedAlert.SendSharingAssignedNotificationEmail = SendSharingAssignedNotificationMail(sharedAccessAssign, shareAlertAssignUserSendEmail);
            }
            var removeAccessEmailList = sharedAccessRemove.Select(emailItem => emailItem.Email).ToList();
            if (removeAccessEmailList.HasItem())
            {
                var shareAlertSendEmailRequest = new SendShareAlertEmail { Owner = requestData.UserName, AlertName = alertName };
                shareAlertSendEmailRequest.UserEmails.AddRange(removeAccessEmailList);
                shareAlertSendEmailRequest.Placeholder.AddRange(requestData.EmailTemplateData?.GlobalPlaceholders);
                saveSharedAlert.SendSharingRemovedNotificationEmail = SendSharingRemovedNotificationMail(shareAlertSendEmailRequest);
            }
            return saveSharedAlert;
        }

        /// <summary>
        /// Changes the alert to private.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        private void ChangeAlertToPrivate(int alertId)
        {
            _shareUnitOfWork.AlertRepository.ChangeAlertToPrivate(alertId);
        }

        /// <summary>
        /// Removes the dossier header mapping.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        /// <param name="sharedAlertUserInformation">The shared alert user information.</param>
        /// <param name="users">The users.</param>
        /// <param name="userId">The user identifier.</param>
        private void RemoveDossierHeaderMapping(int alertId, ICollection<SharedAlertUserInformation> sharedAlertUserInformation, ICollection<SharedAlertDTO> users, int userId)
        {
            var userIdToRemove = new List<int>();
            if (users != null && users.Count > 0)
            {
                foreach (var id in users.Select(x => x.UserID))
                {
                    if (sharedAlertUserInformation != null && sharedAlertUserInformation.Count > 0)
                    {
                        var selectedUserIdList = sharedAlertUserInformation.Select(userInfo => userInfo.UserId).ToList();
                        if (!selectedUserIdList.Contains(id))
                        {
                            userIdToRemove.Add(id);
                        }
                    }
                    else
                    {
                        userIdToRemove.Add(id);
                    }
                }

                if (userIdToRemove.Count > 0)
                {
                    var dossierHeaderAlertMappings = _shareUnitOfWork.DossierHeaderAlertMappingRepository.DeleteDossierHeaderAlertMapping(userIdToRemove, alertId);
                    if (dossierHeaderAlertMappings.Count > 0)
                    {
                        foreach (var mapping in dossierHeaderAlertMappings)
                        {
                            _dossierLogger.LogDossierAlertMapping(new DossierHeaderAlertMappingLog { EventId = EventType.RemoveAlertMappingFromDossier, DossierId = mapping.DossierID, DossierHeaderId = mapping.DossierHeaderID, AlertId = alertId, UserId = userId, Reason = DossierHeaderAlertMappingReason.SharingAlertChanges });
                        }
                    }
                }
            }
        }

        /// <summary>
        /// Logs the alert modified.
        /// </summary>
        /// <param name="alert">The alert.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="alertDetails">The alert details.</param>
        private void LogAlertModified(LI.Data.Entity.Alert alert, int userId, AlertDTO alertDetails)
        {
            if (alert.NoAlertToOwner != alertDetails.NoAlertToOwner || !string.Equals(alert.CopyTo, alertDetails.CopyTo, StringComparison.OrdinalIgnoreCase) || !string.Equals(alert.Day, alertDetails.Day, StringComparison.OrdinalIgnoreCase))
            {
                var appUsageLog = new AppUsageLogRequest
                {
                    EventId = EventType.ModifyAlert,
                    UserId = userId,
                    ChangesMade = Invariant($"[AlertId]: {alert.ID}, [IsSeparateCC]: {alertDetails.IsSeparateCC}, [Frequency]: {alertDetails.Frequency}, [SendAlertEmail]: {alertDetails.SendAlertEmail}, [CopyTo]: {alert.CopyTo}, [NoAlertToOwner]: {alert.NoAlertToOwner}, [Day]: {alertDetails.Day}"),
                    LanguageCode = UiCultureCode
                };
                _logger.LogApplicationUsage(appUsageLog);
            }
        }

        #endregion
    }
}
