using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Dossier;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.Dossier;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Company;
using LI.Logging.Log4NetLogger;
using LI.Model.BusinessModel.Company;
using LI.Model.BusinessModel.Dossier;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;

namespace LI.BusinessLayer.Company.Cleanup
{
    /// <summary>
    /// User cleanup class
    /// </summary>
    public class UserCleanup : BusinessBase, IUserCleanup
    {
        #region Member variables

        /// <summary>
        /// The user management
        /// </summary>
        private readonly ICompanyCleanupUnitOfWork _companyCleanupUnitOfWork;

        /// <summary>
        /// The cleanup logger
        /// </summary>
        private readonly ICleanupLogger _cleanupLogger;

        /// <summary>
        /// The dossier logger
        /// </summary>
        private readonly IDossierLogger _dossierLogger;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="CompanyManagement" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="companyCleanupUnitOfWork">The user cleanup unit of work.</param>
        /// <param name="cleanupLogger">The cleanup logger.</param>
        /// <param name="dossierLogger">The dossier logger.</param>
        public UserCleanup(string subSiteCode, ICompanyCleanupUnitOfWork companyCleanupUnitOfWork, ICleanupLogger cleanupLogger, IDossierLogger dossierLogger)
        {
            _companyCleanupUnitOfWork = companyCleanupUnitOfWork;
            _cleanupLogger = cleanupLogger;
            _dossierLogger = dossierLogger;
            SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when sub site code changed.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        public override void OnSubSiteCodeChange(string subSiteCode)
        {
            base.OnSubSiteCodeChange(subSiteCode);
            _cleanupLogger.SubSiteCode = subSiteCode;
            _dossierLogger.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _cleanupLogger.UiCultureCode = uiCultureCode;
            _dossierLogger.UiCultureCode = uiCultureCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Soft delete the users.
        /// </summary>
        /// <param name="mode">The mode.</param>
        /// <returns>Return the cleanup user details</returns>
        public ICollection<CleanupDetails> SoftDelete(string mode)
        {
            ApplicationLogManager.Logger.Info("Soft delete processing (Mark deleted='Y') for users started");
            _companyCleanupUnitOfWork.AppUserRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            var softDeleteUserIds = _companyCleanupUnitOfWork.AppUserRepository.GetUserForSoftDeletion();
            var messageDetails = new List<CleanupDetails>();
            var softDeleteDetails = new List<CleanupDetails>();
            if (softDeleteUserIds?.Tables[0].Rows.Count > 0)
            {
                foreach (DataRow item in softDeleteUserIds.Tables[0].Rows)
                {
                    var messageDetail = new CleanupDetails { UserId = item.Field<int>("Id"), CompanyId = item.Field<int>("CompID"), CompanyName = item.Field<string>("Name"), UserEmail = item.Field<string>("Email") };
                    switch (item.Field<string>("DeleteReason"))
                    {
                        case CleanupMessageConstants.SoftDeleteUserDeactivated:
                            messageDetail.DeletedReason = MessageCleanupConstants.SoftDelUserR1;
                            break;
                        case CleanupMessageConstants.SoftDeleteNotLogOnUser:
                            messageDetail.DeletedReason = MessageCleanupConstants.SoftDelUserR2;
                            break;
                        case CleanupMessageConstants.SoftDeleteSinceYearNotLogOnUser:
                            messageDetail.DeletedReason = MessageCleanupConstants.SoftDelUserR3;
                            break;
                        case CleanupMessageConstants.SoftDeleteBlockedUser:
                            messageDetail.DeletedReason = MessageCleanupConstants.SoftDelUserR4;
                            break;
                        case CleanupMessageConstants.SoftDeleteContractExpireUser:
                            messageDetail.DeletedReason = MessageCleanupConstants.SoftDelUserR5;
                            break;
                    }
                    softDeleteDetails.Add(messageDetail);
                    ApplicationLogManager.Logger.Info(" Users found for soft deletion. [User Ids]: " + messageDetail.UserId.ToString(CultureInfo.InvariantCulture) + "  and reason for deletion is : " + messageDetail.DeletedReason);
                    if (string.Equals(mode, CleanupMode.Process, StringComparison.OrdinalIgnoreCase))
                    {
                        _companyCleanupUnitOfWork.AppUserRepository.DeleteUsers(softDeleteDetails.Select(x => x.UserId).ToList());
                        _cleanupLogger.LogForDeleteUser(messageDetail.UserId, CleanupType.SoftDelete, item.Field<string>("DeleteReason"), messageDetail.UserEmail);
                    }
                    messageDetail.Status = ResponseStatus.Success;
                    messageDetails.Add(messageDetail);
                    softDeleteDetails.Clear();
                }
            }
            else
            {
                ApplicationLogManager.Logger.Info("No users found for soft deletion");
            }
            ApplicationLogManager.Logger.Info("Soft delete processing (Mark deleted='Y') for users completed");
            return messageDetails;
        }

        /// <summary>
        /// Hard delete.
        /// </summary>
        /// <param name="mode">The mode.</param>
        /// <returns>Return hard delete user details </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes")]
        public ICollection<CleanupDetails> HardDelete(string mode)
        {
            ApplicationLogManager.Logger.Info("Hard delete processing for user is started");
            _companyCleanupUnitOfWork.InitializeUserDatabaseConnection(ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode));
            var hardDeleteUserData = _companyCleanupUnitOfWork.AppUserRepository.GetHardDeleteUserIds();
            var messageDetails = new List<CleanupDetails>();
            if (hardDeleteUserData?.Tables[0].Rows.Count > 0)
            {
                foreach (var item in hardDeleteUserData.Tables[0].AsEnumerable())
                {
                    var messageDetail = new CleanupDetails
                    {
                        UserId = item.Field<int>("Id"),
                        DeletedReason = MessageCleanupConstants.HardDelUser,
                        CompanyId = item.Field<int>("CompID"),
                        UserEmail = item.Field<string>("Email"),
                        CompanyName = item.Field<string>("Name"),
                        DeletedType = CleanupType.HardDelete
                    };
                    ApplicationLogManager.Logger.Info(" Users found for hard deletion. [User Ids]: " + messageDetail.UserId.ToString(CultureInfo.InvariantCulture) + " and Reason for deletion is : " + messageDetail.DeletedReason);
                    var hardDeleteUserIds = new List<int> { messageDetail.UserId };
                    if (hardDeleteUserIds.Count > 0)
                    {
                        try
                        {
                            if (string.Equals(mode, CleanupMode.Process, StringComparison.OrdinalIgnoreCase))
                            {
                                CleanupAlertDependency(hardDeleteUserIds);
                                CleanupDossierDependency(hardDeleteUserIds);
                                CleanupCustomFilterDependency(hardDeleteUserIds);
                                CleanupAppUserRole(hardDeleteUserIds);
                                CleanupWebsiteTour(hardDeleteUserIds);
                                CleanupUserPreference(hardDeleteUserIds);
                                CleanupLibraryDependency(hardDeleteUserIds);
                                CleanupHomepageTemplate(hardDeleteUserIds);
                                CleanupNpsFeedbackCampaign(hardDeleteUserIds);
                                CleanupNews(hardDeleteUserIds);
                                CleanupUserLevelAccess(hardDeleteUserIds);
                                CleanupNotification(hardDeleteUserIds);
                                CleanupCitationAcknowledgment(hardDeleteUserIds);
                                CleanupUserField(hardDeleteUserIds);
                                CleanupUserProfessionalRole(hardDeleteUserIds);
                                CleanupBookshopDependency(hardDeleteUserIds);
                                CleanupUser(hardDeleteUserIds);
                                _cleanupLogger.LogForDeleteUser(messageDetail.UserId, CleanupType.HardDelete, CleanupMessageConstants.HardDeleteUser, messageDetail.UserEmail);
                            }
                            messageDetail.Status = ResponseStatus.Success;
                            messageDetails.Add(messageDetail);
                        }
                        catch (Exception ex)
                        {
                            ApplicationLogManager.Logger.Error("Hard delete user : Exception Error : " + ex.Message + CleanupConstants.LineBreak + ex.StackTrace);
                            messageDetail.Error = ex.ToString();
                            messageDetail.Status = ResponseStatus.Failure;
                            messageDetails.Add(messageDetail);
                        }
                    }
                    ApplicationLogManager.Logger.Info("Hard delete processing for user is completed");
                }
            }
            else
            {
                ApplicationLogManager.Logger.Info("No users records found for processing hard delete");
            }
            return messageDetails;
        }

        /// <summary>
        /// Alerts the specified hard delete user ids.
        /// </summary>
        /// <param name="hardDeleteUserIds">The hard delete user ids.</param>
        private void CleanupAlertDependency(ICollection<int> hardDeleteUserIds)
        {
            ApplicationLogManager.Logger.Info("Alerts cleanup is started");
            _companyCleanupUnitOfWork.AwarenessSentRepository.RemoveAwarenessSentByUserIds(hardDeleteUserIds);
            _companyCleanupUnitOfWork.AlertPreSelectionProfileMappingRepository.DeleteByUserId(hardDeleteUserIds);
            _companyCleanupUnitOfWork.AlertTagMappingRepository.DeleteByUserId(hardDeleteUserIds);
            LogDossierHeaderAlertUnlinking(_companyCleanupUnitOfWork.DossierHeaderAlertMappingRepository.DeleteAlertByUserId(hardDeleteUserIds));
            _companyCleanupUnitOfWork.SharedAlertRepository.DeleteByUserId(hardDeleteUserIds);
            _companyCleanupUnitOfWork.SharedAlertRepository.Delete(hardDeleteUserIds);
            _companyCleanupUnitOfWork.AlertRepository.DeleteAlertByUserId(hardDeleteUserIds);
            ApplicationLogManager.Logger.Info("Alerts cleanup is completed");
        }

        /// <summary>
        /// Dossiers the specified hard delete user ids.
        /// </summary>
        /// <param name="hardDeleteUserIds">The hard delete user ids.</param>
        private void CleanupDossierDependency(ICollection<int> hardDeleteUserIds)
        {
            ApplicationLogManager.Logger.Info("Dossier cleanup is started");
            LogDossierHeaderAlertUnlinking(_companyCleanupUnitOfWork.DossierHeaderAlertMappingRepository.DeleteDossierByUserId(hardDeleteUserIds));
            LogDossierHeaderAlertUnlinking(_companyCleanupUnitOfWork.DossierHeaderAlertMappingRepository.DeleteMappedDossierByUserId(hardDeleteUserIds));
            _companyCleanupUnitOfWork.DossierTagMappingRepository.DeleteByUserId(hardDeleteUserIds);
            _companyCleanupUnitOfWork.HomepageDossierRepository.DeleteDossierByUserId(hardDeleteUserIds);
            _companyCleanupUnitOfWork.HomepageTemplateDossierRepository.DeleteDossierByUserId(hardDeleteUserIds);
            _companyCleanupUnitOfWork.DocumentAnnotationRepository.DeleteDocumentAnnotationDossierNoteMappingByUserIds(hardDeleteUserIds);
            _companyCleanupUnitOfWork.DossierNoteRepository.DeleteByUserId(hardDeleteUserIds);
            _companyCleanupUnitOfWork.DossierDocTagRepository.DeleteByUserId(hardDeleteUserIds);
            _companyCleanupUnitOfWork.DossierTagMappingRepository.DeleteDossierTagMappingByUserId(hardDeleteUserIds);
            _companyCleanupUnitOfWork.DossierDocRepository.DeleteDossierDocTagReferenceByUserId(hardDeleteUserIds);
            _companyCleanupUnitOfWork.DossierNoteRepository.DeleteDossierAttachedNoteReferenceByUserId(hardDeleteUserIds);
            _companyCleanupUnitOfWork.DossierDocRepository.DeleteDossierStandaloneNoteReferenceByUserId(hardDeleteUserIds);
            _companyCleanupUnitOfWork.DossierDocRepository.DeleteDossierDocByUserId(hardDeleteUserIds);
            _companyCleanupUnitOfWork.DossierNoteRepository.DeleteDossierNoteByUserId(hardDeleteUserIds);
            _companyCleanupUnitOfWork.DossierDocTagRepository.DeleteByUserId(hardDeleteUserIds);
            _companyCleanupUnitOfWork.DossierDocRepository.DeleteByUserId(hardDeleteUserIds);
            _companyCleanupUnitOfWork.NewsletterRecipientRepository.DeleteDossierByUserId(hardDeleteUserIds);
            _companyCleanupUnitOfWork.NewsletterExternalRecipientRepository.DeleteDossierByUserId(hardDeleteUserIds);
            _companyCleanupUnitOfWork.NewsletterRecipientRepository.DeleteDepartmentByUserId(hardDeleteUserIds);
            _companyCleanupUnitOfWork.DossierDocRepository.DeleteArchiveByUserId(hardDeleteUserIds);
            _companyCleanupUnitOfWork.DossierDocRepository.DeleteByArchiveCreatedBy(hardDeleteUserIds);
            _companyCleanupUnitOfWork.SharedDossierRepository.DeleteDossierByUserId(hardDeleteUserIds);
            _companyCleanupUnitOfWork.DossierRepository.DeleteArchiveDossierByUserId(hardDeleteUserIds);
            _companyCleanupUnitOfWork.DossierRepository.DeleteDossierByArchiveCreatedBy(hardDeleteUserIds);
            _companyCleanupUnitOfWork.DossierRepository.DeleteByUserId(hardDeleteUserIds);
            _companyCleanupUnitOfWork.SharedDossierRepository.DeleteByUserId(hardDeleteUserIds);
            _companyCleanupUnitOfWork.SharedDossierRepository.DeleteByApprovalStatusChangedUserId(hardDeleteUserIds);
            _companyCleanupUnitOfWork.NewsletterExternalRecipientRepository.DeleteByUserId(hardDeleteUserIds);
            ApplicationLogManager.Logger.Info("Dossier cleanup is completed");
        }

        /// <summary>
        /// Customs the filter.
        /// </summary>
        /// <param name="hardDeleteUserIds">The hard delete user ids.</param>
        private void CleanupCustomFilterDependency(ICollection<int> hardDeleteUserIds)
        {
            ApplicationLogManager.Logger.Info("Custom filter cleanup is started");
            _companyCleanupUnitOfWork.AlertPreSelectionProfileMappingRepository.DeleteCustomFilterMappingByUserId(hardDeleteUserIds);
            _companyCleanupUnitOfWork.PreSelectionProfilesRepository.DeletePreSelectionProfileSiteMappingByUserId(hardDeleteUserIds);
            _companyCleanupUnitOfWork.PreSelectionProfilesRepository.DeleteShareCustomFilterProfileDepartmentByUserId(hardDeleteUserIds);
            _companyCleanupUnitOfWork.PreSelectionProfilesRepository.DeleteSharePreSelectionProfilesByUserId(hardDeleteUserIds);
            _companyCleanupUnitOfWork.PreSelectionProfilesRepository.DeleteSharePreSelectionProfilesUserByCustomFilterId(hardDeleteUserIds);
            _companyCleanupUnitOfWork.PreSelectionProfilesRepository.DeleteCustomFilterByUserId(hardDeleteUserIds);
            ApplicationLogManager.Logger.Info("Custom filter cleanup is completed");
        }

        /// <summary>
        /// Applications the user.
        /// </summary>
        /// <param name="hardDeleteUserIds">The hard delete user ids.</param>
        private void CleanupAppUserRole(ICollection<int> hardDeleteUserIds)
        {
            ApplicationLogManager.Logger.Info("App user cleanup is started");
            _companyCleanupUnitOfWork.AppUserRepository.DeleteAppUserRoleByUserId(hardDeleteUserIds);
            ApplicationLogManager.Logger.Info("App user cleanup is completed");
        }

        /// <summary>
        /// Websites the tour.
        /// </summary>
        /// <param name="hardDeleteUserIds">The hard delete user ids.</param>
        private void CleanupWebsiteTour(ICollection<int> hardDeleteUserIds)
        {
            ApplicationLogManager.Logger.Info("Website tour cleanup is started");
            _companyCleanupUnitOfWork.WebsiteTourRepository.DeleteByUserId(hardDeleteUserIds);
            ApplicationLogManager.Logger.Info("Website tour cleanup is completed");

        }

        /// <summary>
        /// Users the preferences.
        /// </summary>
        /// <param name="hardDeleteUserIds">The hard delete user ids.</param>
        private void CleanupUserPreference(ICollection<int> hardDeleteUserIds)
        {
            ApplicationLogManager.Logger.Info("User preferences cleanup is started");
            _companyCleanupUnitOfWork.UserPreferencesRepository.DeleteByUserId(hardDeleteUserIds);
            ApplicationLogManager.Logger.Info("User preferences cleanup is completed");
        }

        /// <summary>
        /// Books the license.
        /// </summary>
        /// <param name="hardDeleteUserIds">The hard delete user ids.</param>
        private void CleanupLibraryDependency(ICollection<int> hardDeleteUserIds)
        {
            ApplicationLogManager.Logger.Info("Book license cleanup is started");
            _companyCleanupUnitOfWork.BookLicenseRepository.DeleteBookReadingLockByUserId(hardDeleteUserIds);
            ApplicationLogManager.Logger.Info("Book license cleanup is completed");
        }

        /// <summary>
        /// Homepages the templates.
        /// </summary>
        /// <param name="hardDeleteUserIds">The hard delete user ids.</param>
        private void CleanupHomepageTemplate(ICollection<int> hardDeleteUserIds)
        {
            ApplicationLogManager.Logger.Info("Homepage templates cleanup is started");
            _companyCleanupUnitOfWork.HomepageAwarenessRepository.DeleteByUserId(hardDeleteUserIds);
            _companyCleanupUnitOfWork.HomepageBronnenRepository.DeleteBronnenByUserId(hardDeleteUserIds);
            _companyCleanupUnitOfWork.CustomLinkRepository.DeleteByUserId(hardDeleteUserIds);
            _companyCleanupUnitOfWork.HomepageDossierRepository.DeleteByUserId(hardDeleteUserIds);
            _companyCleanupUnitOfWork.HomepageKnowhowFilterRepository.DeleteByUserId(hardDeleteUserIds);
            _companyCleanupUnitOfWork.HomepageRssFeedRepository.DeleteRssFeedsByUserId(hardDeleteUserIds);
            _companyCleanupUnitOfWork.HomepageWidgetPositionRepository.DeleteWidgetPositionByUserId(hardDeleteUserIds);
            _companyCleanupUnitOfWork.NewsletterRecipientRepository.DeleteByUserId(hardDeleteUserIds);
            _companyCleanupUnitOfWork.ShareHomepageTemplateIndividualRepository.DeleteByUserId(hardDeleteUserIds);
            _companyCleanupUnitOfWork.HomepageLibraryCatalogRepository.DeleteByUserId(hardDeleteUserIds);
            ApplicationLogManager.Logger.Info("Homepage templates cleanup is completed");
        }

        /// <summary>
        /// Nps the feedback campaign.
        /// </summary>
        /// <param name="hardDeleteUserIds">The hard delete user ids.</param>
        private void CleanupNpsFeedbackCampaign(ICollection<int> hardDeleteUserIds)
        {
            ApplicationLogManager.Logger.Info("Nps feedback campaign log cleanup is started");
            _companyCleanupUnitOfWork.NpsFeedbackCampaignLogRepository.DeleteByUserId(hardDeleteUserIds);
            _companyCleanupUnitOfWork.NpsFeedbackCampaignRepository.DeleteByUserId(hardDeleteUserIds);
            ApplicationLogManager.Logger.Info("Nps feedback campaign log cleanup is completed");
        }

        /// <summary>
        /// Cleanups the news.
        /// </summary>
        /// <param name="hardDeleteUserIds">The hard delete user ids.</param>
        private void CleanupNews(ICollection<int> hardDeleteUserIds)
        {
            ApplicationLogManager.Logger.Info("News-User mapping cleanup is started");
            _companyCleanupUnitOfWork.NewsUserMappingRepository.DeleteByUserId(hardDeleteUserIds);
            ApplicationLogManager.Logger.Info("News-User mapping cleanup is completed");
        }

        /// <summary>
        /// Cleanups the user level access.
        /// </summary>
        /// <param name="hardDeleteUserIds">The hard delete user ids.</param>
        private void CleanupUserLevelAccess(ICollection<int> hardDeleteUserIds)
        {
            ApplicationLogManager.Logger.Info("User level access cleanup is started");
            _companyCleanupUnitOfWork.UserLevelAccessRepository.DeleteByUserIds(hardDeleteUserIds);
            ApplicationLogManager.Logger.Info("User level access cleanup is completed");
        }

        /// <summary>
        /// Users the specified hard delete user ids.
        /// </summary>
        /// <param name="hardDeleteUserIds">The hard delete user ids.</param>
        private void CleanupUser(ICollection<int> hardDeleteUserIds)
        {
            ApplicationLogManager.Logger.Info("Users cleanup is started");
            _companyCleanupUnitOfWork.DocumentBookmarkRepository.DeleteByUserId(hardDeleteUserIds);
            _companyCleanupUnitOfWork.DocumentAnnotationRepository.DeleteByUserId(hardDeleteUserIds);
            _companyCleanupUnitOfWork.DocumentAnnotationHighlightedTextRepository.DeleteByUserId(hardDeleteUserIds);
            _companyCleanupUnitOfWork.BookReadingLockRepository.DeleteByUserId(hardDeleteUserIds);
            _companyCleanupUnitOfWork.AppUserRoleRepository.DeleteAppUserRoleByUserId(hardDeleteUserIds);
            _companyCleanupUnitOfWork.RecentlyViewedCompanyRepository.DeleteByUserId(hardDeleteUserIds);
            _companyCleanupUnitOfWork.HelpCenterFeedbackRepository.DeleteByUserId(hardDeleteUserIds);
            _companyCleanupUnitOfWork.SharedDossierRepository.DeleteByApprovalStatusChangedUserId(hardDeleteUserIds);
            _companyCleanupUnitOfWork.DossierRepository.DeleteDossierByArchiveCreatedBy(hardDeleteUserIds);
            _companyCleanupUnitOfWork.AppUserRepository.HardDeleteUsers(hardDeleteUserIds);
            ApplicationLogManager.Logger.Info("Users cleanup is completed");
        }

        /// <summary>
        /// Logs the dossier header alert unlinking.
        /// </summary>
        /// <param name="dossierHeaderAlertMapping">The dossier header alert mapping.</param>
        private void LogDossierHeaderAlertUnlinking(ICollection<DossierHeaderAlertMappingDTO> dossierHeaderAlertMapping)
        {
            if (dossierHeaderAlertMapping.Count > 0)
            {
                foreach (var mapping in dossierHeaderAlertMapping)
                {
                    _dossierLogger.LogDossierAlertMapping(new DossierHeaderAlertMappingLog { EventId = EventType.RemoveAlertMappingFromDossier, DossierId = mapping.DossierID, DossierHeaderId = mapping.DossierHeaderID, AlertId = mapping.AlertID, Reason = DossierHeaderAlertMappingReason.UserCleanupService });
                }
            }
        }

        /// <summary>
        /// Cleanups the bookshop dependency.
        /// </summary>
        /// <param name="hardDeleteUserIds">The hard delete user ids.</param>
        private void CleanupBookshopDependency(ICollection<int> hardDeleteUserIds)
        {
            ApplicationLogManager.Logger.Info("Bookshop cleanup is started");
            _companyCleanupUnitOfWork.BookshopBasketRepository.DeleteByUserIds(hardDeleteUserIds);
            _companyCleanupUnitOfWork.BookshopBookPurchaseQuestionnaireRepository.DeleteByUserIds(hardDeleteUserIds);
            ApplicationLogManager.Logger.Info("Bookshop cleanup is completed");
        }

        /// <summary>
        /// Cleanups the notification.
        /// </summary>
        /// <param name="hardDeleteUserIds">The hard delete user ids.</param>
        private void CleanupNotification(ICollection<int> hardDeleteUserIds)
        {
            ApplicationLogManager.Logger.Info("Notification cleanup is started");
            _companyCleanupUnitOfWork.NotificationRepository.DeleteByUserIds(hardDeleteUserIds);
            ApplicationLogManager.Logger.Info("Notification cleanup is completed");
        }

        /// <summary>
        /// Cleanups the citation acknowledgment.
        /// </summary>
        /// <param name="hardDeleteUserIds">The hard delete user ids.</param>
        private void CleanupCitationAcknowledgment(ICollection<int> hardDeleteUserIds)
        {
            ApplicationLogManager.Logger.Info("Citation acknowledgment cleanup is started");
            _companyCleanupUnitOfWork.CitationAcknowledgmentRepository.DeleteByUserIds(hardDeleteUserIds);
            ApplicationLogManager.Logger.Info("Citation acknowledgment cleanup is completed");
        }

        /// <summary>
        /// Cleanups the user field.
        /// </summary>
        /// <param name="hardDeleteUserIds">The hard delete user ids.</param>
        private void CleanupUserField(ICollection<int> hardDeleteUserIds)
        {
            ApplicationLogManager.Logger.Info("User field cleanup is started");
            _companyCleanupUnitOfWork.UserFieldRepository.DeleteByUserIds(hardDeleteUserIds);
            ApplicationLogManager.Logger.Info("User field cleanup is completed");
        }

        /// <summary>
        /// Cleanups the user professional role.
        /// </summary>
        /// <param name="hardDeleteUserIds">The hard delete user ids.</param>
        private void CleanupUserProfessionalRole(ICollection<int> hardDeleteUserIds)
        {
            ApplicationLogManager.Logger.Info("User professional role cleanup is started");
            _companyCleanupUnitOfWork.UserProfessionalRoleRepository.DeleteByUserIds(hardDeleteUserIds);
            ApplicationLogManager.Logger.Info("User professional role cleanup is completed");
        }

        #endregion
    }
}
