using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Logging;
using LI.BusinessLayer.Logging.Data;
using LI.BusinessLayer.Mail;
using LI.BusinessLayer.PersonalHomepage;
using LI.Core.Common.Constants;
using LI.Core.Common.Enums;
using LI.Core.Extensions;
using LI.Data.Entity;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Awareness;
using LI.Model.BusinessModel.Awareness;
using LI.Model.BusinessModel.Mail;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using Placeholder = LI.Core.Common.Constants.Placeholder;
using Template = LI.Core.Common.Constants.Template;

namespace LI.BusinessLayer.Awareness
{
    /// <summary>
    /// Change alert owner provider class.
    /// </summary>
    public class AlertOwnerChangeManagement : BusinessBase, IAlertOwnerChangeManagement
    {
        #region Member variables

        /// <summary>
        /// The pre selection profiles repository
        /// </summary>
        private readonly IChangeAlertOwnerUnitOfWork _changeOwnerUnitOfWork;

        /// <summary>
        /// The alert authorization.
        /// </summary>
        private readonly IAlertAuthorization _alertAuthorization;

        /// <summary>
        /// The mail manager.
        /// </summary>
        private readonly IMailManager _mailManager;

        /// <summary>
        /// The awareness widget manager
        /// </summary>
        private readonly IAwarenessWidgetManager _awarenessWidgetManager;

        /// <summary>
        /// The logger
        /// </summary>
        private readonly ILogger _logger;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="AlertOwnerChangeManagement"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="changeOwnerUnitOfWork">The change owner unit of work.</param>
        /// <param name="alertAuthorization">The alert authorization.</param>
        /// <param name="mailManager">The mail manager.</param>
        /// <param name="awarenessWidgetManager">The awareness widget manager.</param>
        /// <param name="logger">The logger.</param>
        public AlertOwnerChangeManagement(string subSiteCode, IChangeAlertOwnerUnitOfWork changeOwnerUnitOfWork, IAlertAuthorization alertAuthorization, IMailManager mailManager, IAwarenessWidgetManager awarenessWidgetManager, ILogger logger)
        {
            _changeOwnerUnitOfWork = changeOwnerUnitOfWork;
            _alertAuthorization = alertAuthorization;
            _awarenessWidgetManager = awarenessWidgetManager;
            _mailManager = mailManager;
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
            _alertAuthorization.SubSiteCode = subSiteCode;
            _awarenessWidgetManager.SubSiteCode = subSiteCode;
            _mailManager.SubSiteCode = subSiteCode;
            _logger.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _alertAuthorization.UiCultureCode = uiCultureCode;
            _awarenessWidgetManager.UiCultureCode = uiCultureCode;
            _mailManager.UiCultureCode = uiCultureCode;
            _logger.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Get the alert owner details.
        /// </summary>
        /// <param name="requestData">The alert owner detail.</param>
        /// <returns>
        /// Returns alert owner.
        /// </returns>
        public AlertOwnerListResponse GetAlertOwner(AlertOwnerRequest requestData)
        {
            var alertOwners = new List<AlertOwnerResponse>();
            var alertOwnerListResponse = new AlertOwnerListResponse();
            if (requestData != null)
            {
                if (!_alertAuthorization.AuthorizeAlertAccess(requestData.UserId, requestData.AlertIds, AlertAuthorizationMode.Access) && requestData.CompanyId == 0)
                {
                    alertOwnerListResponse.Status = ResponseStatus.NoAccess;
                    return alertOwnerListResponse;
                }
                _changeOwnerUnitOfWork.AlertRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
                var userRoles = _changeOwnerUnitOfWork.AppUserRoleRepository.GetUserRolesByUserId(requestData.UserId);
                var alertData = requestData.CompanyId > 0 && userRoles != null && userRoles.Contains(UserRole.CompanyAdministrator) ? _changeOwnerUnitOfWork.AlertRepository.GetAlertDetails(requestData.AlertIds) : _changeOwnerUnitOfWork.AlertRepository.GetAlertsInformation(requestData.AlertIds, requestData.UserId);
                if (alertData.HasData())
                {
                    _changeOwnerUnitOfWork.AppUserRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
                    foreach (DataRow row in alertData.Tables[0].Rows)
                    {
                        var alertOwnerResponse = new AlertOwnerResponse();
                        var changeOwnerData = requestData.CompanyId > 0 && userRoles != null && userRoles.Contains(UserRole.CompanyAdministrator) ? _changeOwnerUnitOfWork.AppUserRepository.GetChangeOwnershipUsersForAlert(requestData.CompanyId, row.Field<int>("UserID")) : _changeOwnerUnitOfWork.AppUserRepository.GetUsersForChangeAlertOwner(Convert.ToInt32(row["ID"], CultureInfo.InvariantCulture));
                        if ((row["IsSharedUser"] != DBNull.Value && !Convert.ToBoolean(row.Field<int>("IsSharedUser"), CultureInfo.InvariantCulture) && requestData.UserId == Convert.ToInt32(row.Field<int>("UserID"), CultureInfo.InvariantCulture)) || requestData.CompanyId > 0)
                        {
                            alertOwnerResponse.AlertId = Convert.ToInt32(row["ID"], CultureInfo.InvariantCulture);
                            alertOwnerResponse.Name = Convert.ToString(row["Name"], CultureInfo.InvariantCulture);
                            if (changeOwnerData.HasData())
                            {
                                alertOwnerResponse.Owners = changeOwnerData.Tables[0].AsEnumerable().ToDictionary(rowData => Convert.ToInt32(rowData["UserId"], CultureInfo.InvariantCulture), rowData => Convert.ToString(rowData["OwnerName"], CultureInfo.InvariantCulture));
                            }
                            alertOwnerResponse.HasWriteAccess = true;
                        }
                        else
                        {
                            alertOwnerResponse.AlertId = Convert.ToInt32(row["ID"], CultureInfo.InvariantCulture);
                            alertOwnerResponse.Name = Convert.ToString(row["Name"], CultureInfo.InvariantCulture);
                            alertOwnerResponse.HasWriteAccess = false;
                        }
                        alertOwners.Add(alertOwnerResponse);
                    }
                    alertOwnerListResponse.AlertOwners = alertOwners;
                    alertOwnerListResponse.Status = ResponseStatus.Success;
                }
                return alertOwnerListResponse;
            }
            alertOwnerListResponse.Status = ResponseStatus.NoAccess;
            return alertOwnerListResponse;
        }

        /// <summary>
        /// Initializes the connection string.
        /// </summary>
        /// <param name="connectionString">The connection.</param>
        private void InitializeDatabaseConnection(string connectionString)
        {
            _changeOwnerUnitOfWork.AppUserRepository.ConnectionString = connectionString;
            _changeOwnerUnitOfWork.AlertRepository.ConnectionString = connectionString;
        }

        /// <summary>
        /// Changes the alert owner.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns response status.
        /// </returns>
        public ChangeAlertOwnerResponse ChangeAlertOwner(ChangeAlertOwnerRequest requestData)
        {
            var response = new ChangeAlertOwnerResponse();
            if (requestData != null)
            {
                InitializeDatabaseConnection(ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode));
                if (!requestData.IsRequestFromAdmin && !_alertAuthorization.AuthorizeAlertAccess(requestData.UserId, requestData.AlertOwners.Select(x => x.AlertId).ToList(), AlertAuthorizationMode.Access))
                {
                    response.Status = ResponseStatus.NoAccess;
                    return response;
                }
                else if (requestData.IsRequestFromAdmin)
                {
                    var userRoles = _changeOwnerUnitOfWork.AppUserRoleRepository.GetUserRolesByUserId(requestData.UserId);
                    if (!(userRoles != null && userRoles.Contains(UserRole.CompanyAdministrator)))
                    {
                        response.Status = ResponseStatus.NoAccess;
                        return response;
                    }
                }
                var alertIds = requestData.AlertOwners.Select(itm => itm.AlertId);
                var ownerData = _changeOwnerUnitOfWork.AlertRepository.GetOwners(alertIds.ToList());
                if (!requestData.IsRequestFromAdmin && ownerData.Any(userId => userId != requestData.UserId))
                {
                    response.Status = ResponseStatus.NoAccess;
                    return response;
                }
                foreach (var alertOwner in requestData.AlertOwners)
                {
                    if (!requestData.IsRequestFromAdmin && !_changeOwnerUnitOfWork.SharedAlertRepository.HasIndividualWriteAccess(alertOwner.NewOwnerId, alertOwner.AlertId) && requestData.AlertOwners.Count == 1)
                    {
                        response.Status = ResponseStatus.NoAccess;
                        return response;
                    }
                    ChangeAlertOwner(requestData, alertOwner, ownerData);
                }
                response.AlertId = requestData.IsRequestFromAdmin ? requestData.AlertOwners.Select(x => x.AlertId).FirstOrDefault() : 0;
                response.UserName = requestData.IsRequestFromAdmin ? _changeOwnerUnitOfWork.AppUserRepository.GetUserDataById(requestData.AlertOwners.Select(x => x.NewOwnerId).FirstOrDefault()).FullName : string.Empty;
                response.Status = ResponseStatus.Success;
                return response;
            }
            response.Status = ResponseStatus.NoAccess;
            return response;
        }

        /// <summary>
        /// Changes the alert owner.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <param name="alertOwner">The alert owner.</param>
        /// <param name="ownerData">The owner data identifier.</param>
        private void ChangeAlertOwner(ChangeAlertOwnerRequest requestData, AlertOwner alertOwner, ICollection<int> ownerData)
        {
            var alertOwnerId = ownerData.Select(x => x).FirstOrDefault();
            var previousOwnerUserDetail = _changeOwnerUnitOfWork.AppUserRepository.GetUserDetailByAlertId(alertOwner.AlertId);
            _changeOwnerUnitOfWork.AlertRepository.ChangeAlertOwner(alertOwner.AlertId, requestData.IsRequestFromAdmin ? alertOwnerId : requestData.UserId, alertOwner.NewOwnerId, requestData.IsRequestFromAdmin);
            SendEmail(requestData, alertOwner.NewOwnerId, alertOwner.AlertId, alertOwnerId);
            var homepageAwareness = new HomepageAwareness
            {
                UserId = requestData.IsRequestFromAdmin ? alertOwnerId : requestData.UserId,
                AwarenessId = alertOwner.AlertId,
                AwarenessType = AwarenessFixFilterType.Alert,
                IsPinned = false,
                ModifiedDate = DateTime.Now
            };
            if (_changeOwnerUnitOfWork.UserPreferencesRepository.GetShowSuggestionPreference(requestData.IsRequestFromAdmin ? alertOwnerId : requestData.UserId))
            {
                _awarenessWidgetManager.AddUnpinnedAwareness(homepageAwareness, false);
            }
            LogAlertOwnershipChange(requestData, alertOwner, previousOwnerUserDetail);
        }

        /// <summary>
        /// Sends the email.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <param name="newOwnerId">The new owner identifier.</param>
        /// <param name="alertId">The alert identifier.</param>
        /// <param name="alertOwnerUserId">The alert owner user identifier.</param>
        private void SendEmail(ChangeAlertOwnerRequest requestData, int newOwnerId, int alertId, int alertOwnerUserId)
        {
            var replyToName = string.Empty;
            var replyToEmail = string.Empty;
            var usersEmailDetails = _changeOwnerUnitOfWork.AppUserRepository.GetUsersEmailDetails(requestData.IsRequestFromAdmin ? alertOwnerUserId : requestData.UserId);
            if (usersEmailDetails != null)
            {
                replyToName = usersEmailDetails.FullName;
                replyToEmail = usersEmailDetails.Email;
            }
            var alertData = _changeOwnerUnitOfWork.AlertRepository.GetAlertsName(requestData.AlertOwners.Select(x => x.AlertId).ToList());
            var toEmail = _changeOwnerUnitOfWork.AppUserRepository.GetEmailByUserId(newOwnerId);
            var templatePlaceholder = new Dictionary<string, string> { { Placeholder.AlertName, alertData[alertId] }, { Placeholder.PreviousOwnerName, replyToName } };
            var mail = new MailData
            {
                FromEmail = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.NoReplyFromEmailAddress, SubSiteCode),
                FromName = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.FromEmailName, SubSiteCode),
                ReplyToEmail = replyToEmail,
                ReplyToName = replyToName,
                Cc = string.Empty,
                IsHtmlBody = true,
                ToEmail = toEmail
            };
            _mailManager.TemplateKey = Template.AlertOwnerChanged;
            _mailManager.GlobalPlaceholders = requestData.EmailTemplateData?.GlobalPlaceholders;
            _mailManager.TemplatePlaceholders = templatePlaceholder;
            _mailManager.SetTemplate();
            _mailManager.SendMail(mail);
        }

        /// <summary>
        /// Logs the alert ownership change.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <param name="alertOwner">The alert owner.</param>
        /// <param name="previousOwnerUserDetail">The previous owner user detail.</param>
        private void LogAlertOwnershipChange(ChangeAlertOwnerRequest requestData, AlertOwner alertOwner, AppUserDTO previousOwnerUserDetail)
        {
            var userInfo = _changeOwnerUnitOfWork.AppUserRepository.GetBasicInformation(requestData.UserId);
            var newOwnerUserDetail = _changeOwnerUnitOfWork.AppUserRepository.GetUserDetailByAlertId(alertOwner.AlertId);
            var logRequestData = new ApplicationUsageLog
            {
                EventId = EventType.AlertOwnershipChange,
                Timestamp = DateTime.Now,
                LanguageCode = UiCultureCode,
                UserId = requestData.UserId,
                ChangesMade = FormattableString.Invariant(requestData.IsRequestFromAdmin ? $"AlertId: {alertOwner.AlertId}, PreviousOwner: {previousOwnerUserDetail.Email}, PreviousOwnerId: {previousOwnerUserDetail.UserID} , NewOwner: {newOwnerUserDetail.Email}, NewOwnerId: {newOwnerUserDetail.UserID}, ChangeOwnershipByUserId: {requestData.UserId}, ChangeOwnershipBy: {userInfo.Email} " : (FormattableString)$"AlertId: {alertOwner.AlertId}, PreviousOwner: {userInfo.Email}, PreviousOwnerId: {userInfo.UserID} , NewOwner: {newOwnerUserDetail.Email}, NewOwnerId: {newOwnerUserDetail.UserID}, ChangeOwnershipByUserId: {userInfo.UserID}, ChangeOwnershipBy: {userInfo.Email} ")
            };
            _logger.LogApplicationUsage(logRequestData);
        }

        #endregion
    }
}