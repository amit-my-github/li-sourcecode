using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Logging;
using LI.BusinessLayer.Logging.Data;
using LI.BusinessLayer.Mail;
using LI.BusinessLayer.PersonalHomepage;
using LI.Core.Common.Constants;
using LI.Core.Common.Enums;
using LI.Core.Extensions;
using LI.Data.Entity;
using LI.Data.Repository.Dossier;
using LI.Model.BusinessModel.Dossier;
using LI.Model.BusinessModel.Mail;
using System;
using System.Collections.Generic;
using System.Linq;

namespace LI.BusinessLayer.Dossier
{
    /// <summary>
    /// Dossier feature assistant class
    /// </summary>
    /// <seealso cref="BusinessBase" />
    /// <seealso cref="IDossierFeatureAssistant" />
    public class DossierFeatureAssistant : BusinessBase, IDossierFeatureAssistant
    {
        #region Member variables

        /// <summary>
        /// The dossier authorization
        /// </summary>
        private readonly IDossierAuthorization _dossierAuthorization;

        /// <summary>
        /// The dossier widget manager
        /// </summary>
        private readonly IDossierWidgetManager _dossierWidgetManager;

        /// <summary>
        /// The mail manager
        /// </summary>
        private readonly IMailManager _mailManager;

        /// <summary>
        /// The dossier management unit of work
        /// </summary>
        private readonly IDossierManagementUnitOfWork _dossierManagementUnitOfWork;

        /// <summary>
        /// The logger
        /// </summary>
        private readonly ILogger _logger;

        #endregion

        #region Constructor and Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="DossierFeatureAssistant" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="dossierAuthorization">The dossier authorization.</param>
        /// <param name="dossierWidgetManager">The dossier widget manager.</param>
        /// <param name="mailManager">The mail manager.</param>
        /// <param name="logger">The logger.</param>
        /// <param name="dossierManagementUnitOfWork">The dossier management unit of work.</param>
        public DossierFeatureAssistant(string subSiteCode, IDossierAuthorization dossierAuthorization, IDossierWidgetManager dossierWidgetManager, IMailManager mailManager, ILogger logger, IDossierManagementUnitOfWork dossierManagementUnitOfWork)
        {
            _dossierAuthorization = dossierAuthorization;
            _dossierWidgetManager = dossierWidgetManager;
            _mailManager = mailManager;
            _logger = logger;
            _dossierManagementUnitOfWork = dossierManagementUnitOfWork;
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
            _dossierAuthorization.SubSiteCode = subSiteCode;
            _dossierWidgetManager.SubSiteCode = subSiteCode;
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
            _dossierAuthorization.UiCultureCode = uiCultureCode;
            _dossierWidgetManager.UiCultureCode = uiCultureCode;
            _mailManager.UiCultureCode = uiCultureCode;
            _logger.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Authorizes the dossier access.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="dossierIds">The dossier ids.</param>
        /// <param name="dossierAuthorizationMode">The dossier authorization mode.</param>
        /// <returns>
        /// Returns status of dossier access
        /// </returns>
        public bool AuthorizeDossierAccess(int userId, ICollection<long> dossierIds, DossierAuthorizationMode dossierAuthorizationMode)
        {
            var status = false;
            if (userId > 0 && dossierIds != null && dossierIds.Count > 0)
            {
                status = _dossierAuthorization.AuthorizeDossierAccess(userId, dossierIds, dossierAuthorizationMode);
            }
            return status;
        }

        /// <summary>
        /// Changes the dossier owner.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>Returns response status</returns>
        public string ChangeDossierOwner(ChangeDossierOwnerRequest requestData)
        {
            if (requestData != null)
            {
                var ownersDossierIds = requestData.DossierOwners.Select(a => a.DossierId).ToList();
                if (!_dossierAuthorization.AuthorizeDossierAccess(requestData.UserId, ownersDossierIds, DossierAuthorizationMode.Owner))
                {
                    return ResponseStatus.NoAccess;
                }
                foreach (var dossierRowData in requestData.DossierOwners)
                {
                    if (!_dossierManagementUnitOfWork.SharedDossierRepository.HasIndividualWriteAccess(dossierRowData.NewOwnerId, dossierRowData.DossierId))
                    {
                        if (ownersDossierIds.Count == 1)
                        {
                            return ResponseStatus.NoAccess;
                        }
                    }
                    else
                    {
                        UpdateDossierOwner(requestData, dossierRowData, ownersDossierIds);
                    }
                }
                return ResponseStatus.Success;
            }
            return ResponseStatus.NotFound;
        }

        /// <summary>
        /// Changes the dossier owner by administrator.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>Return updated dossier detail</returns>
        public ChangeDossierOwnerResponse ChangeDossierOwnerByAdmin(ChangeDossierOwnerRequest requestData)
        {
            var response = new ChangeDossierOwnerResponse();
            if (requestData != null)
            {
                var userRoles = _dossierManagementUnitOfWork.AppUserRoleRepository.GetUserRolesByUserId(requestData.UserId);
                if (requestData.CompanyId > 0 && userRoles != null && userRoles.Contains(UserRole.CompanyAdministrator) && ValidateUser(requestData))
                {
                    response = UpdateDossierOwner(requestData, requestData.DossierOwners.ElementAt(0), requestData.DossierOwners.Select(a => a.DossierId).ToList());
                }
            }
            return response;
        }

        /// <summary>
        /// Adds the unpinned dossier on homepage.
        /// </summary>
        /// <param name="changeDossierRequest">The change dossier request.</param>
        public void AddUnpinnedDossierOnHomepage(ChangeDossierRequest changeDossierRequest)
        {
            if (changeDossierRequest != null && changeDossierRequest.UserId > 0)
            {
                AddUnpinnedDossier(new HomepageDossier
                {
                    DossierId = changeDossierRequest.DossierId,
                    UserId = changeDossierRequest.UserId,
                    SubDossierDocId = changeDossierRequest.SubDossierDocId,
                    IsPinned = false,
                    ModifiedDate = DateTime.Now
                });
            }
        }

        /// <summary>
        /// Validates the user.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns> true, if the requested user and new dossier owner is in same company otherwise return false.</returns>
        private bool ValidateUser(ChangeDossierOwnerRequest requestData)
        {
            return _dossierManagementUnitOfWork.AppUserRepository.CheckUserBelongToSameCompany(requestData.CompanyId, requestData.UserId) && _dossierManagementUnitOfWork.AppUserRepository.CheckUserBelongToSameCompany(requestData.CompanyId, requestData.DossierOwners.ElementAt(0).NewOwnerId);
        }

        /// <summary>
        /// Updates the dossier owner.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <param name="dossierRowData">The dossier row data.</param>
        /// <param name="ownersDossierIds">The owners dossier ids.</param>
        private ChangeDossierOwnerResponse UpdateDossierOwner(ChangeDossierOwnerRequest requestData, DossierOwner dossierRowData, ICollection<long> ownersDossierIds)
        {
            var response = new ChangeDossierOwnerResponse();
            var userInfo = _dossierManagementUnitOfWork.AppUserRepository.GetBasicInformation(requestData.UserId);
            var previousDossierOwnerDetail = _dossierManagementUnitOfWork.DossierRepository.GetDossierOwnerDetailByDossierId(ownersDossierIds);
            _dossierManagementUnitOfWork.DossierRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            var dossierData = _dossierManagementUnitOfWork.DossierRepository.GetDossierNamesWithId(ownersDossierIds);
            _dossierManagementUnitOfWork.DossierRepository.UpdateDossierOwnerInformation(dossierRowData.DossierId, requestData.IsAdminRequest ? previousDossierOwnerDetail.UserID : requestData.UserId, dossierRowData.NewOwnerId, ownersDossierIds.Count == 1 ? dossierRowData.MappedAlertIds : null, requestData.IsAdminRequest);
            var toEmailId = _dossierManagementUnitOfWork.AppUserRepository.GetEmailByActiveUserId(dossierRowData.NewOwnerId);
            var templatePlaceholder = new Dictionary<string, string>
            {
                {Core.Common.Constants.Placeholder.DossierName, dossierData[dossierRowData.DossierId]},
                {Core.Common.Constants.Placeholder.PreviousOwnerName, requestData.IsAdminRequest? previousDossierOwnerDetail.UserFullName: userInfo.FullName}
            };
            var mailData = new MailData
            {
                FromEmail = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.NoReplyFromEmailAddress, SubSiteCode),
                FromName = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.FromEmailName, SubSiteCode),
                ReplyToEmail = userInfo.Email,
                ReplyToName = requestData.IsAdminRequest ? previousDossierOwnerDetail.UserFullName : userInfo.FullName,
                ToEmail = toEmailId,
                IsHtmlBody = true
            };
            _mailManager.TemplateKey = Core.Common.Constants.Template.DossierOwnerChanged;
            _mailManager.GlobalPlaceholders = requestData.EmailTemplateData?.GlobalPlaceholders;
            _mailManager.TemplatePlaceholders = templatePlaceholder;
            _mailManager.SetTemplate();
            _mailManager.SendMail(mailData);
            if (!requestData.IsAdminRequest)
            {
                AddUnpinnedDossierOnHomepage(new ChangeDossierRequest { UserId = requestData.UserId, DossierId = dossierRowData.DossierId });
            }
            _dossierManagementUnitOfWork.SharedDossierRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            var newOwnerDetail = _dossierManagementUnitOfWork.AppUserRepository.GetBasicInformation(dossierRowData.NewOwnerId);
            response.DossierId = dossierRowData.DossierId;
            response.UserFullName = newOwnerDetail.FullName;
            response.SharedCount = _dossierManagementUnitOfWork.SharedDossierRepository.GetSharedUsersCount(dossierRowData.DossierId);
            LogDossierOwnershipChange(userInfo.UserID, requestData.IsAdminRequest ? FormattableString.Invariant($"DossierId: {dossierRowData.DossierId}, PreviousOwner: {previousDossierOwnerDetail.UserEmail}, PreviousOwnerId: {previousDossierOwnerDetail.UserID} , NewOwner: {newOwnerDetail.Email}, NewOwnerId: {newOwnerDetail.UserID}, ChangeOwnershipByUserId: {userInfo.UserID}, ChangeOwnershipBy: {userInfo.Email} ") : FormattableString.Invariant($"DossierId: {dossierRowData.DossierId}, PreviousOwner: {userInfo.Email}, PreviousOwnerId: {userInfo.UserID} , NewOwner: {newOwnerDetail.Email}, NewOwnerId: {newOwnerDetail.UserID}, ChangeOwnershipByUserId: {userInfo.UserID}, ChangeOwnershipBy: {userInfo.Email} "));
            return response;
        }

        /// <summary>
        /// Adds the unpinned dossier.
        /// </summary>
        /// <param name="homepageDossier">The homepage dossier.</param>
        private void AddUnpinnedDossier(HomepageDossier homepageDossier)
        {
            if (_dossierManagementUnitOfWork.UserPreferencesRepository.GetShowSuggestionPreference(homepageDossier.UserId))
            {
                _dossierWidgetManager.AddUnpinnedDossier(homepageDossier);
            }
        }

        /// <summary>
        /// Logs the dossier ownership change.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="changesMade">The changes made.</param>
        private void LogDossierOwnershipChange(int userId, string changesMade)
        {
            var logRequestData = new ApplicationUsageLog
            {
                EventId = EventType.DossierOwnershipChange,
                Timestamp = DateTime.Now,
                LanguageCode = UiCultureCode,
                UserId = userId,
                ChangesMade = changesMade
            };
            _logger.LogApplicationUsage(logRequestData);
        }

        #endregion

    }
}
