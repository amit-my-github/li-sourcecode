using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Dossier;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.Dossier;
using LI.Core.Extensions;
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
    /// Company cleanup class
    /// </summary>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
    public class CompanyCleanup : BusinessBase, ICompanyCleanup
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
        /// <param name="companyCleanupUnitOfWork">The company cleanup unit of work.</param>
        /// <param name="cleanupLogger">The cleanup logger.</param>
        /// <param name="dossierLogger">The dossier logger.</param>
        public CompanyCleanup(string subSiteCode, ICompanyCleanupUnitOfWork companyCleanupUnitOfWork, ICleanupLogger cleanupLogger, IDossierLogger dossierLogger)
        {
            _companyCleanupUnitOfWork = companyCleanupUnitOfWork;
            _cleanupLogger = cleanupLogger;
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

        /// <summary>
        /// Softs the delete.
        /// </summary>
        /// <param name="mode">The mode.</param>
        /// <returns></returns>
        //[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes")]
        public ICollection<CleanupDeleteReason> SoftDelete(string mode)
        {
            ApplicationLogManager.Logger.Info("Soft delete processing for companies is started");
            _companyCleanupUnitOfWork.InitializeDatabaseConnection(ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode));
            var messageDetails = new List<CleanupDeleteReason>();
            var softDeleteCompany = _companyCleanupUnitOfWork.CompanyRepository.GetCompaniesForSoftDeletion();
            if (softDeleteCompany?.Tables[0].Rows.Count > 0)
            {
                foreach (DataRow item in softDeleteCompany.Tables[0].Rows)
                {
                    var messageDetail = new CleanupDeleteReason
                    {
                        Id = item.Field<int>("Id"),
                        DeletedReason = MessageCleanupConstants.SoftDelCompany,
                        CompanyName = item.Field<string>("Name")
                    };
                    ApplicationLogManager.Logger.Info(" Company found for soft deletion. [Company Ids]: " + messageDetail.Id.ToString(CultureInfo.InvariantCulture) + " and reason for deletion is : " + messageDetail.DeletedReason);
                    var softDeleteCompanyIds = new List<int> { messageDetail.Id };
                    try
                    {
                        if (string.Equals(mode, CleanupMode.Process, StringComparison.OrdinalIgnoreCase))
                        {
                            CleanupHomepageTemplatesDependency(softDeleteCompanyIds);
                            CleanupRecentSearchDependency(softDeleteCompanyIds);
                            CleanupEmailSuffixAndCustomerIpDependency(softDeleteCompanyIds);
                            CleanupAccessRightDependency(softDeleteCompanyIds);
                            CleanupCustomFiltersDependency(softDeleteCompanyIds);
                            CleanupCompanySsoSamlDataDependency(softDeleteCompanyIds);
                        }
                        ApplicationLogManager.Logger.Info("AppUser cleanup is started");
                        var users = _companyCleanupUnitOfWork.AppUserRepository.GetUserDataForDeleteCompany(softDeleteCompanyIds);
                        foreach (var userDetails in users)
                        {
                            if (string.Equals(mode, CleanupMode.Process, StringComparison.OrdinalIgnoreCase))
                            {
                                _companyCleanupUnitOfWork.AppUserRepository.DeleteUsers(new List<int> { userDetails.UserID });
                                _cleanupLogger.LogForDeleteUser(userDetails.UserID, CleanupType.SoftDelete, CleanupMessageConstants.SoftDeleteCompanyDeletedUser, userDetails.Email);
                            }
                            ApplicationLogManager.Logger.Info(" Users found for soft deletion. [UserId]: " + userDetails.UserID.ToString(CultureInfo.InvariantCulture) + " and reason for deletion is : " + MessageCleanupConstants.SoftDelUserR6);
                            messageDetail.DeletedUsers.Add(new CleanupDetails { UserId = userDetails.UserID, UserEmail = userDetails.Email, DeletedReason = MessageCleanupConstants.SoftDelUserR6, CompanyId = messageDetail.Id, CompanyName = messageDetail.CompanyName, Status = ResponseStatus.Success });
                        }
                        ApplicationLogManager.Logger.Info("AppUser cleanup is completed");
                        if (string.Equals(mode, CleanupMode.Process, StringComparison.OrdinalIgnoreCase))
                        {
                            CleanupCompanyDependency(softDeleteCompanyIds);
                            _cleanupLogger.LogForDeleteCompany(messageDetail.Id, CleanupType.SoftDelete, messageDetail.DeletedReason);
                        }
                        messageDetail.Status = ResponseStatus.Success;
                        messageDetails.Add(messageDetail);

                    }
                    catch (Exception ex)
                    {
                        ApplicationLogManager.Logger.Error("Soft delete company : Exception ERROR : " + ex.Message + CleanupConstants.LineBreak + ex.StackTrace);
                        messageDetail.Error = ex.Message + ex.StackTrace;
                        messageDetail.Status = ResponseStatus.Failure;
                        messageDetails.Add(messageDetail);
                    }
                }
            }
            else
            {
                ApplicationLogManager.Logger.Info("No companies found for soft deletion");
            }
            ApplicationLogManager.Logger.Info("Soft delete processing for companies completed");
            return messageDetails;
        }

        /// <summary>
        /// Gets the soft delete user data.
        /// </summary>
        /// <param name="softDeleteUsers">The soft delete users.</param>
        /// <param name="softDeleteCompanyUsers">The soft delete company users.</param>
        /// <returns></returns>
        public ICollection<CleanupDeleteReason> GetSoftDeleteUserData(ICollection<CleanupDetails> softDeleteUsers, ICollection<CleanupDeleteReason> softDeleteCompanyUsers)
        {
            var messageDetails = new List<CleanupDeleteReason>();
            if (softDeleteCompanyUsers == null) return messageDetails;

            foreach (var company in softDeleteCompanyUsers.Where(company => company.DeletedUsers.Count > 0))
            {
                messageDetails.AddRange(company.DeletedUsers.Select(user => new CleanupDeleteReason
                {
                    Id = user.UserId
                }));
            }
            messageDetails.AddRange(softDeleteUsers.Select(users => new CleanupDeleteReason { Id = users.UserId }));
            return messageDetails;
        }

        /// <summary>
        /// Hards the delete.
        /// </summary>
        /// <param name="mode">The mode.</param>
        /// <returns></returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes")]
        public ICollection<CleanupDeleteReason> HardDelete(string mode)
        {
            ApplicationLogManager.Logger.Info("Hard delete processing for companies is started");
            _companyCleanupUnitOfWork.InitializeDatabaseConnection(ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode));
            var hardDeleteCompanyData = _companyCleanupUnitOfWork.CompanyRepository.GetHardDeleteCompanyIds();
            var messageDetails = new List<CleanupDeleteReason>();
            var companyDetails = new List<CleanupDeleteReason>();
            if (hardDeleteCompanyData?.Tables[0].Rows.Count > 0)
            {
                if (hardDeleteCompanyData.Tables[0].Rows.Count > 0)
                {
                    foreach (var item in hardDeleteCompanyData.Tables[0].AsEnumerable())
                    {
                        var messageDetail = new CleanupDeleteReason { Id = item.Field<int>("Id"), DeletedReason = item.Field<string>("DeleteReason"), CompanyName = item.Field<string>("Name") };
                        switch (item.Field<string>("DeleteReason"))
                        {
                            case CleanupMessageConstants.HardDeleteMessage:
                                messageDetail.DeletedReason = MessageCleanupConstants.HardDeleteCompany;
                                break;
                        }
                        ApplicationLogManager.Logger.Info(" Company found for hard deletion. [Company Ids]: " + messageDetail.Id.ToString(CultureInfo.InvariantCulture) + " and reason for deletion is : " + messageDetail.DeletedReason);
                        companyDetails.Add(messageDetail);
                        var hardDeleteCompanyIds = companyDetails.Select(x => x.Id).ToList();
                        if (hardDeleteCompanyIds.HasItem())
                        {
                            try
                            {
                                if (string.Equals(mode, CleanupMode.Process, StringComparison.OrdinalIgnoreCase))
                                {
                                    CleanupAccessRightsDependency(hardDeleteCompanyIds);
                                    CleanupCustomerEmailDependency(hardDeleteCompanyIds);
                                    CleanupSsoDetailsDependency(hardDeleteCompanyIds);
                                    CleanupSsoConfigurationDependency(hardDeleteCompanyIds);
                                    CleanupUploadDocumentDependency(hardDeleteCompanyIds);
                                    CleanupExternalDossierEmailDomainWhitelistDependency(hardDeleteCompanyIds);
                                    CleanupFeatureAccessRoleDependency(hardDeleteCompanyIds);
                                    CleanupNewsDependency(hardDeleteCompanyIds);
                                    CleanupSyncProgramRegistrationCodeDependency(hardDeleteCompanyIds);
                                    CleanupSourceAccessRightsChangeDependency(hardDeleteCompanyIds);
                                    CleanupKnowHowCustomerDependency(hardDeleteCompanyIds);
                                    CleanupCompanyLanguageAccessDataDependency(hardDeleteCompanyIds);
                                }
                                var users = _companyCleanupUnitOfWork.AppUserRepository.GetUsersByCompanyId(hardDeleteCompanyIds);
                                foreach (var hardDeleteIds in users.Select(hardDeleteUserId => new List<int> { hardDeleteUserId }).Where(hardDeleteIds => string.Equals(mode, CleanupMode.Process, StringComparison.OrdinalIgnoreCase)))
                                {
                                    CleanupUsersHomepageTemplatesDependency(hardDeleteIds);
                                    CleanupUsersAlertDependency(hardDeleteIds);
                                    CleanupUsersDossierDependency(hardDeleteIds);
                                    CleanupUsersCustomFilterDependency(hardDeleteIds);
                                    CleanupUsersBookshopDependency(hardDeleteIds);
                                }
                                if (string.Equals(mode, CleanupMode.Process, StringComparison.OrdinalIgnoreCase))
                                {
                                    CleanupWebsiteTourDependency(hardDeleteCompanyIds);
                                    CleanupUserPreferencesDependency(hardDeleteCompanyIds);
                                    CleanupBookReadingLockDependency(hardDeleteCompanyIds);
                                    CleanupNpsFeedbackCampaignDependency(hardDeleteCompanyIds);
                                    CleanupAppUserRoleDependency(hardDeleteCompanyIds);
                                    CleanupUserLevelAccessDependency(hardDeleteCompanyIds);
                                    CleanupNotificationDependency(hardDeleteCompanyIds);
                                    CleanupCitationAcknowledgmentDependency(hardDeleteCompanyIds);
                                    CleanupUserFieldDependency(hardDeleteCompanyIds);
                                    CleanupUserProfessionalRoleDependency(hardDeleteCompanyIds);
                                }
                                ApplicationLogManager.Logger.Info("App user deletion is started");
                                foreach (var user in users)
                                {
                                    var hardDeleteUserId = new List<int> { user };
                                    var emailAddress = _companyCleanupUnitOfWork.AppUserRepository.GetUserNameByUserId(user);
                                    if (string.Equals(mode, CleanupMode.Process, StringComparison.OrdinalIgnoreCase))
                                    {
                                        _companyCleanupUnitOfWork.DocumentBookmarkRepository.DeleteByUserId(hardDeleteUserId);
                                        _companyCleanupUnitOfWork.DocumentAnnotationRepository.DeleteByUserId(hardDeleteUserId);
                                        _companyCleanupUnitOfWork.DocumentAnnotationHighlightedTextRepository.DeleteByUserId(hardDeleteUserId);
                                        _companyCleanupUnitOfWork.BookReadingLockRepository.DeleteByUserId(hardDeleteUserId);
                                        _companyCleanupUnitOfWork.HelpCenterFeedbackRepository.DeleteByUserId(hardDeleteUserId);
                                        _companyCleanupUnitOfWork.SharedDossierRepository.DeleteByApprovalStatusChangedUserId(hardDeleteUserId);
                                        _companyCleanupUnitOfWork.DossierRepository.DeleteDossierByArchiveCreatedBy(hardDeleteUserId);
                                        _companyCleanupUnitOfWork.NpsFeedbackCampaignLogRepository.DeleteByUserId(hardDeleteUserId);
                                        _companyCleanupUnitOfWork.NpsFeedbackCampaignRepository.DeleteByUserId(hardDeleteUserId);
                                        _companyCleanupUnitOfWork.NewsUserMappingRepository.DeleteByUserId(hardDeleteUserId);
                                        _companyCleanupUnitOfWork.AppUserRepository.HardDeleteUsers(hardDeleteUserId);
                                        _cleanupLogger.LogForDeleteUser(user, CleanupType.HardDelete, CleanupMessageConstants.HardDeleteCompanyUser, emailAddress);
                                    }
                                    ApplicationLogManager.Logger.Info(" Users found for hard deletion. [UserId]: " + user.ToString(CultureInfo.InvariantCulture) + " and reason for deletion is : " + MessageCleanupConstants.HardDelCompanyUser);
                                    messageDetail.DeletedUsers.Add(new CleanupDetails { UserId = user, UserEmail = emailAddress, DeletedReason = MessageCleanupConstants.HardDelCompanyUser, CompanyId = messageDetail.Id, CompanyName = messageDetail.CompanyName, Status = ResponseStatus.Success, Error = messageDetail.Error });
                                    hardDeleteUserId.Clear();
                                }
                                ApplicationLogManager.Logger.Info("App user deletion is completed");
                                if (string.Equals(mode, CleanupMode.Process, StringComparison.OrdinalIgnoreCase))
                                {
                                    CleanupCompany(hardDeleteCompanyIds);
                                    _cleanupLogger.LogForDeleteCompany(messageDetail.Id, CleanupType.HardDelete, messageDetail.DeletedReason);
                                }
                                messageDetail.Status = ResponseStatus.Success;
                                messageDetails.Add(messageDetail);
                            }
                            catch (Exception ex)
                            {
                                ApplicationLogManager.Logger.Error("Hard delete company : Exception ERROR : " + ex.Message + CleanupConstants.LineBreak + ex.StackTrace);
                                messageDetail.Error = ex.Message + ex.StackTrace;
                                messageDetail.Status = ResponseStatus.Failure;
                                messageDetails.Add(messageDetail);
                            }
                        }
                        ApplicationLogManager.Logger.Info("Hard delete processing for companies is completed");
                        companyDetails.Clear();
                    }
                }
            }
            else
            {
                ApplicationLogManager.Logger.Info("No companies records found for processing hard delete");
            }
            return messageDetails;
        }

        /// <summary>
        /// Accesses the rights operation.
        /// </summary>
        /// <param name="hardDeleteCompanyIds">The hard delete company ids.</param>
        private void CleanupAccessRightsDependency(ICollection<int> hardDeleteCompanyIds)
        {
            ApplicationLogManager.Logger.Info("Access rights cleanup is started");
            _companyCleanupUnitOfWork.AccessRightsDetailsRepository.DeleteByCompanyId(hardDeleteCompanyIds);
            _companyCleanupUnitOfWork.CompanyAccessRepository.DeleteByCompanyId(hardDeleteCompanyIds);
            _companyCleanupUnitOfWork.CompanyRepository.DeleteCompanySiteAccesses(hardDeleteCompanyIds);
            _companyCleanupUnitOfWork.CompanySsoSamlDataRepository.DeleteByCompanyId(hardDeleteCompanyIds);
            _companyCleanupUnitOfWork.CompanyRepository.DeleteCompanyStatisticsByCompanyId(hardDeleteCompanyIds);
            _companyCleanupUnitOfWork.ContentApiPublisherAccessRepository.CleanupContentApiPublisherAccess(hardDeleteCompanyIds);
            _companyCleanupUnitOfWork.ContentApiWhitelistedIpAddressRepository.CleanupContentApiIpAccess(hardDeleteCompanyIds);
            ApplicationLogManager.Logger.Info("Access rights cleanup is completed");
        }

        /// <summary>
        /// Customers the email.
        /// </summary>
        /// <param name="hardDeleteCompanyIds">The hard delete company ids.</param>
        private void CleanupCustomerEmailDependency(ICollection<int> hardDeleteCompanyIds)
        {
            ApplicationLogManager.Logger.Info("Customer email suffix and customerIP cleanup is started");
            _companyCleanupUnitOfWork.CustomerEmailSuffixRepository.DeleteByCompanyId(hardDeleteCompanyIds);
            _companyCleanupUnitOfWork.CustomerIpRepository.DeleteByCompanyId(hardDeleteCompanyIds);
            ApplicationLogManager.Logger.Info("Customer email suffix and customerIP cleanup is completed");
        }

        /// <summary>
        /// Ssoes the details.
        /// </summary>
        /// <param name="hardDeleteCompanyIds">The hard delete company ids.</param>
        private void CleanupSsoDetailsDependency(ICollection<int> hardDeleteCompanyIds)
        {
            ApplicationLogManager.Logger.Info("SSO details cleanup is started");
            _companyCleanupUnitOfWork.CustomerSsoDetailsRepository.DeletePublisherSsoUrlPrefixByCompanyId(hardDeleteCompanyIds);
            _companyCleanupUnitOfWork.CustomerSsoDetailsRepository.DeleteSsoDataPrefixByCompanyId(hardDeleteCompanyIds);
            _companyCleanupUnitOfWork.CustomerSsoDetailsRepository.DeleteCompanySsoDataByCompanyId(hardDeleteCompanyIds);
            _companyCleanupUnitOfWork.CustomerSsoDetailsRepository.Delete(hardDeleteCompanyIds);
            _companyCleanupUnitOfWork.ExcludedPublicSourceRepository.Delete(hardDeleteCompanyIds);
            _companyCleanupUnitOfWork.InternalDocumentSourceRepository.DeleteByCompanyId(hardDeleteCompanyIds);
            _companyCleanupUnitOfWork.PublisherContractRepository.DeleteByCompanyId(hardDeleteCompanyIds);
            _companyCleanupUnitOfWork.PubTitleContractRepository.DeleteByCompanyId(hardDeleteCompanyIds);
            ApplicationLogManager.Logger.Info("SSO details cleanup is completed");
        }

        /// <summary>
        /// Ssoes the configuration.
        /// </summary>
        /// <param name="hardDeleteCompanyIds">The hard delete company ids.</param>
        private void CleanupSsoConfigurationDependency(ICollection<int> hardDeleteCompanyIds)
        {
            ApplicationLogManager.Logger.Info("SSO configuration cleanup is started");
            _companyCleanupUnitOfWork.CustomerSsoConfigurationRepository.DeleteByCompanyId(hardDeleteCompanyIds);
            _companyCleanupUnitOfWork.CustomerSsoConfigurationRepository.DeleteCustomerSsoSetupByCompanyId(hardDeleteCompanyIds);
            ApplicationLogManager.Logger.Info("SSO configuration cleanup is completed");
        }

        /// <summary>
        /// Uploads the document.
        /// </summary>
        /// <param name="hardDeleteCompanyIds">The hard delete company ids.</param>
        private void CleanupUploadDocumentDependency(ICollection<int> hardDeleteCompanyIds)
        {
            ApplicationLogManager.Logger.Info("Upload document and book license, purchase cleanup is started");
            _companyCleanupUnitOfWork.InternalContentRepository.DeleteByCompanyIds(hardDeleteCompanyIds);
            _companyCleanupUnitOfWork.BookPurchaseCreditTransactionMappingRepository.DeleteByCompanyIds(hardDeleteCompanyIds);
            _companyCleanupUnitOfWork.BookLicenseRepository.DeleteByCompanyId(hardDeleteCompanyIds);
            _companyCleanupUnitOfWork.BookPurchaseRepository.DeleteByCompanyId(hardDeleteCompanyIds);
            _companyCleanupUnitOfWork.CompanySsoRepository.DeleteByCompanyIds(hardDeleteCompanyIds);
            _companyCleanupUnitOfWork.BookContractRepository.DeleteByCompanyIds(hardDeleteCompanyIds);
            _companyCleanupUnitOfWork.LibraryCreditTransactionRepository.DeleteByCompanyIds(hardDeleteCompanyIds);
            _companyCleanupUnitOfWork.LibraryCreditRepository.DeleteByCompanyIds(hardDeleteCompanyIds);
            _companyCleanupUnitOfWork.LibraryBookRepository.DeleteByCompanyIds(hardDeleteCompanyIds);
            _companyCleanupUnitOfWork.LibraryCatalogRepository.DeleteByCompanyIds(hardDeleteCompanyIds);
            ApplicationLogManager.Logger.Info("Upload document and book license, purchase cleanup is completed");
        }

        /// <summary>
        /// Externals the dossier email domain whitelist.
        /// </summary>
        /// <param name="hardDeleteCompanyIds">The hard delete company ids.</param>
        private void CleanupExternalDossierEmailDomainWhitelistDependency(ICollection<int> hardDeleteCompanyIds)
        {
            ApplicationLogManager.Logger.Info("External dossier email domain whitelist cleanup is started");
            _companyCleanupUnitOfWork.DossierRepository.DeleteExternalDossierEmailByCompanyId(hardDeleteCompanyIds);
            ApplicationLogManager.Logger.Info("External dossier email domain whitelist cleanup is completed");
        }

        /// <summary>
        /// Features the access role.
        /// </summary>
        /// <param name="hardDeleteCompanyIds">The hard delete company ids.</param>
        private void CleanupFeatureAccessRoleDependency(ICollection<int> hardDeleteCompanyIds)
        {
            ApplicationLogManager.Logger.Info("Feature access role and user cleanup is started");
            _companyCleanupUnitOfWork.FeatureRoleAccessRepository.DeleteByCompanyId(hardDeleteCompanyIds);
            _companyCleanupUnitOfWork.FeatureUserAccessRepository.DeleteFeatureCompanyAndUserAccessByCompanyIds(hardDeleteCompanyIds);
            ApplicationLogManager.Logger.Info("Feature access role and user cleanup is completed");
        }

        /// <summary>
        /// Cleanups the knowhow customer dependency.
        /// </summary>
        /// <param name="hardDeleteCompanyIds">The hard delete company ids.</param>
        private void CleanupKnowHowCustomerDependency(ICollection<int> hardDeleteCompanyIds)
        {
            ApplicationLogManager.Logger.Info("KnowhowCustomer cleanup is started");

            _companyCleanupUnitOfWork.KnowhowCustomerRepository.DeleteKnowhowCustomerIntegrationByCompanyId(hardDeleteCompanyIds);
            _companyCleanupUnitOfWork.KnowhowCustomerRepository.DeleteByCompanyId(hardDeleteCompanyIds);
            ApplicationLogManager.Logger.Info("KnowhowCustomer cleanup is completed");
        }

        /// <summary>
        /// Cleanups the homepage users homepage templates dependency.
        /// </summary>
        /// <param name="hardDeleteUserIds">The hard delete user ids.</param>
        private void CleanupUsersHomepageTemplatesDependency(ICollection<int> hardDeleteUserIds)
        {
            ApplicationLogManager.Logger.Info("Homepage templates cleanup is started");
            _companyCleanupUnitOfWork.HomepageAwarenessRepository.DeleteByUserId(hardDeleteUserIds);
            _companyCleanupUnitOfWork.HomepageTemplateAwarenessRepository.DeleteByUserId(hardDeleteUserIds);
            _companyCleanupUnitOfWork.HomepageBronnenRepository.DeleteBronnenByUserId(hardDeleteUserIds);
            _companyCleanupUnitOfWork.CustomLinkRepository.DeleteByUserId(hardDeleteUserIds);
            _companyCleanupUnitOfWork.HomepageTemplateCustomLinkRepository.DeleteByUserId(hardDeleteUserIds);
            _companyCleanupUnitOfWork.HomepageDossierRepository.DeleteByUserId(hardDeleteUserIds);
            _companyCleanupUnitOfWork.HomepageTemplateDossierRepository.DeleteByUserId(hardDeleteUserIds);
            _companyCleanupUnitOfWork.HomepageTemplateRssRepository.DeleteByUserId(hardDeleteUserIds);
            _companyCleanupUnitOfWork.HomepageKnowhowFilterRepository.DeleteByUserId(hardDeleteUserIds);
            _companyCleanupUnitOfWork.HomepageRssFeedRepository.DeleteRssFeedsByUserId(hardDeleteUserIds);
            _companyCleanupUnitOfWork.HomepageWidgetPositionRepository.DeleteWidgetPositionByUserId(hardDeleteUserIds);
            _companyCleanupUnitOfWork.NewsletterRecipientRepository.DeleteByUserId(hardDeleteUserIds);
            _companyCleanupUnitOfWork.ShareHomepageTemplateIndividualRepository.DeleteByUserId(hardDeleteUserIds);
            _companyCleanupUnitOfWork.HomepageTemplateRepository.DeleteTemplateSourceByUserId(hardDeleteUserIds);
            _companyCleanupUnitOfWork.KnowhowCustomerRepository.DeleteKnowhowCustomerIntegrationByUserId(hardDeleteUserIds);
            _companyCleanupUnitOfWork.KnowhowCustomerRepository.DeleteByUserId(hardDeleteUserIds);
            _companyCleanupUnitOfWork.HomepageLibraryCatalogRepository.DeleteByUserId(hardDeleteUserIds);
            ApplicationLogManager.Logger.Info("Homepage templates cleanup is completed");
        }

        /// <summary>
        /// Newses the specified hard delete company ids.
        /// </summary>
        /// <param name="hardDeleteCompanyIds">The hard delete company ids.</param>
        private void CleanupNewsDependency(ICollection<int> hardDeleteCompanyIds)
        {
            ApplicationLogManager.Logger.Info("News cleanup is started");
            _companyCleanupUnitOfWork.NewsSecurityRoleRepository.DeleteByCompanyId(hardDeleteCompanyIds);
            _companyCleanupUnitOfWork.NewsAccessCodeRepository.DeleteByCompanyId(hardDeleteCompanyIds);
            _companyCleanupUnitOfWork.NewsUserMappingRepository.DeleteByCompanyId(hardDeleteCompanyIds);
            _companyCleanupUnitOfWork.NewsLanguageMappingRepository.DeleteByCompanyId(hardDeleteCompanyIds);
            _companyCleanupUnitOfWork.NewsRepository.DeleteByCompanyId(hardDeleteCompanyIds);
            ApplicationLogManager.Logger.Info("News cleanup is completed");
        }

        /// <summary>
        /// Synchronizes the program registration code.
        /// </summary>
        /// <param name="hardDeleteCompanyIds">The hard delete company ids.</param>
        private void CleanupSyncProgramRegistrationCodeDependency(ICollection<int> hardDeleteCompanyIds)
        {
            ApplicationLogManager.Logger.Info("SyncProgramRegistrationCode cleanup is started");
            _companyCleanupUnitOfWork.SyncProgramRegistrationCodeRepository.DeallocateRegistrationCode(hardDeleteCompanyIds);
            ApplicationLogManager.Logger.Info("SyncProgramRegistrationCode cleanup is completed");
        }

        /// <summary>
        /// Sources the access rights change.
        /// </summary>
        /// <param name="hardDeleteCompanyIds">The hard delete company ids.</param>
        private void CleanupSourceAccessRightsChangeDependency(ICollection<int> hardDeleteCompanyIds)
        {
            ApplicationLogManager.Logger.Info("SourceAccessRightsChange cleanup is started");
            _companyCleanupUnitOfWork.SourceAccessRightsChangeRepository.DeleteByCompanyId(hardDeleteCompanyIds);
            ApplicationLogManager.Logger.Info("SourceAccessRightsChange cleanup is completed");
        }

        /// <summary>
        /// Websites the tour.
        /// </summary>
        /// <param name="hardDeleteCompanyIds">The hard delete company ids.</param>
        private void CleanupWebsiteTourDependency(ICollection<int> hardDeleteCompanyIds)
        {
            ApplicationLogManager.Logger.Info("Website tour cleanup is started");
            _companyCleanupUnitOfWork.WebsiteTourRepository.DeleteByCompanyId(hardDeleteCompanyIds);
            ApplicationLogManager.Logger.Info("Website tour cleanup is completed");
        }

        /// <summary>
        /// Users the preferences.
        /// </summary>
        /// <param name="hardDeleteCompanyIds">The hard delete company ids.</param>
        private void CleanupUserPreferencesDependency(ICollection<int> hardDeleteCompanyIds)
        {
            ApplicationLogManager.Logger.Info("User preferences cleanup is started");
            _companyCleanupUnitOfWork.UserPreferencesRepository.DeleteByCompanyId(hardDeleteCompanyIds);
            ApplicationLogManager.Logger.Info("User preferences cleanup is completed");
        }

        /// <summary>
        /// Books the reading lock.
        /// </summary>
        /// <param name="hardDeleteCompanyIds">The hard delete company ids.</param>
        private void CleanupBookReadingLockDependency(ICollection<int> hardDeleteCompanyIds)
        {
            ApplicationLogManager.Logger.Info("BookReadingLock and company cleanup is started");
            _companyCleanupUnitOfWork.BookLicenseRepository.DeleteBookReadingLockByCompanyId(hardDeleteCompanyIds);
            _companyCleanupUnitOfWork.CompanyRepository.DeleteCompanyDataByCompanyId(hardDeleteCompanyIds);
            _companyCleanupUnitOfWork.CompanyRepository.DeleteRecentlyViewCompany(hardDeleteCompanyIds);
            _companyCleanupUnitOfWork.CompanyRepository.DeleteSelfServiceEmailSuffix(hardDeleteCompanyIds);
            ApplicationLogManager.Logger.Info("BookReadingLock and company cleanup is completed");
        }

        /// <summary>
        /// Cleanups the company.
        /// </summary>
        /// <param name="hardDeleteCompanyIds">The hard delete company ids.</param>
        private void CleanupCompany(ICollection<int> hardDeleteCompanyIds)
        {
            ApplicationLogManager.Logger.Info("Company cleanup is started");
            _companyCleanupUnitOfWork.ShareHomepageTemplateIndividualRepository.DeleteByCompanyId(hardDeleteCompanyIds);
            _companyCleanupUnitOfWork.HomepageTemplateWidgetPositionRepository.DeleteTemplateWidgetPositionByCompanyId(hardDeleteCompanyIds);
            _companyCleanupUnitOfWork.HomepageTemplateRepository.DeleteByCompanyId(hardDeleteCompanyIds);
            _companyCleanupUnitOfWork.CompanyRepository.DeleteRecentlyViewCompany(hardDeleteCompanyIds);
            _companyCleanupUnitOfWork.CompanyRepository.DeleteSelfServiceEmailSuffix(hardDeleteCompanyIds);
            _companyCleanupUnitOfWork.ShareHomepageTemplateIndividualRepository.DeleteByCompanyId(hardDeleteCompanyIds);
            _companyCleanupUnitOfWork.LibraryCatalogTopicRepository.DeleteByCompanyId(hardDeleteCompanyIds);
            _companyCleanupUnitOfWork.CompanyRepository.HardDeleteCompanies(hardDeleteCompanyIds);
            ApplicationLogManager.Logger.Info("Company cleanup is completed");
        }

        /// <summary>
        /// Nps the feedback campaign.
        /// </summary>
        /// <param name="hardDeleteCompanyIds">The hard delete company ids.</param>
        private void CleanupNpsFeedbackCampaignDependency(ICollection<int> hardDeleteCompanyIds)
        {
            ApplicationLogManager.Logger.Info("Nps feedback campaign log cleanup is started");
            _companyCleanupUnitOfWork.NpsFeedbackCampaignLogRepository.DeleteByCompanyId(hardDeleteCompanyIds);
            _companyCleanupUnitOfWork.NpsFeedbackCampaignRepository.DeleteByCompanyId(hardDeleteCompanyIds);
            _companyCleanupUnitOfWork.NpsFeedbackCampaignStatisticRepository.DeleteByCompanyId(hardDeleteCompanyIds);
            ApplicationLogManager.Logger.Info("Nps feedback campaign log cleanup is completed");
        }

        /// <summary>
        /// Applications the user role.
        /// </summary>
        /// <param name="hardDeleteCompanyIds">The hard delete company ids.</param>
        private void CleanupAppUserRoleDependency(ICollection<int> hardDeleteCompanyIds)
        {
            ApplicationLogManager.Logger.Info("App user role cleanup is started");
            _companyCleanupUnitOfWork.AppUserRoleRepository.DeleteAppUserRoleByCompanyId(hardDeleteCompanyIds);
            _companyCleanupUnitOfWork.CompanyRepository.DeleteRecentlyViewUsers(hardDeleteCompanyIds);
            _companyCleanupUnitOfWork.AppUserRepository.DeleteHomepageWidgetPositionByUserId(hardDeleteCompanyIds);
            _companyCleanupUnitOfWork.AppUserRepository.DeleteHomepageKnowhowFilterByUserId(hardDeleteCompanyIds);
            _companyCleanupUnitOfWork.AppUserRepository.DeleteNewsletterRecipientByUserId(hardDeleteCompanyIds);
            ApplicationLogManager.Logger.Info("App user role cleanup is completed");
        }

        /// <summary>
        /// Cleanups the users alert dependency.
        /// </summary>
        /// <param name="hardDeleteUserIds">The hard delete user ids.</param>
        private void CleanupUsersAlertDependency(ICollection<int> hardDeleteUserIds)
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
        /// Cleanups the users dossier dependency.
        /// </summary>
        /// <param name="hardDeleteUserIds">The hard delete user ids.</param>
        private void CleanupUsersDossierDependency(ICollection<int> hardDeleteUserIds)
        {
            ApplicationLogManager.Logger.Info("Dossier cleanup is started");
            _companyCleanupUnitOfWork.DossierDocTagRepository.DeleteByUserId(hardDeleteUserIds);
            _companyCleanupUnitOfWork.DocumentAnnotationRepository.DeleteDocumentAnnotationDossierNoteMappingByUserIds(hardDeleteUserIds);
            _companyCleanupUnitOfWork.DossierNoteRepository.DeleteByUserId(hardDeleteUserIds);
            _companyCleanupUnitOfWork.DossierDocRepository.DeleteByUserId(hardDeleteUserIds);
            LogDossierHeaderAlertUnlinking(_companyCleanupUnitOfWork.DossierHeaderAlertMappingRepository.DeleteDossierByUserId(hardDeleteUserIds));
            LogDossierHeaderAlertUnlinking(_companyCleanupUnitOfWork.DossierHeaderAlertMappingRepository.DeleteMappedDossierByUserId(hardDeleteUserIds));
            _companyCleanupUnitOfWork.DossierTagMappingRepository.DeleteByUserId(hardDeleteUserIds);
            _companyCleanupUnitOfWork.HomepageTemplateDossierRepository.DeleteDossierByUserId(hardDeleteUserIds);
            _companyCleanupUnitOfWork.HomepageDossierRepository.DeleteDossierByUserId(hardDeleteUserIds);
            _companyCleanupUnitOfWork.NewsletterRecipientRepository.DeleteDossierByUserId(hardDeleteUserIds);
            _companyCleanupUnitOfWork.NewsletterExternalRecipientRepository.DeleteDossierByUserId(hardDeleteUserIds);
            _companyCleanupUnitOfWork.NewsletterRecipientRepository.DeleteDepartmentByUserId(hardDeleteUserIds);
            _companyCleanupUnitOfWork.DossierDocRepository.DeleteArchiveByUserId(hardDeleteUserIds);
            _companyCleanupUnitOfWork.SharedDossierRepository.DeleteDossierByUserId(hardDeleteUserIds);
            _companyCleanupUnitOfWork.SharedDossierRepository.DeleteByUserId(hardDeleteUserIds);
            _companyCleanupUnitOfWork.DossierRepository.DeleteArchiveDossierByUserId(hardDeleteUserIds);
            _companyCleanupUnitOfWork.DossierRepository.DeleteByUserId(hardDeleteUserIds);
            ApplicationLogManager.Logger.Info("Dossier cleanup is completed");
        }

        /// <summary>
        /// Cleanups the users custom filter dependency.
        /// </summary>
        /// <param name="hardDeleteUserIds">The hard delete user ids.</param>
        private void CleanupUsersCustomFilterDependency(ICollection<int> hardDeleteUserIds)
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
        /// Homepages the templates.
        /// </summary>
        /// <param name="softDeleteCompanyIds">The soft delete company ids.</param>
        private void CleanupHomepageTemplatesDependency(ICollection<int> softDeleteCompanyIds)
        {
            ApplicationLogManager.Logger.Info("Homepage cleanup is started");
            _companyCleanupUnitOfWork.HomepageAwarenessRepository.DeleteByCompanyId(softDeleteCompanyIds);
            _companyCleanupUnitOfWork.HomepageDossierRepository.DeleteByCompanyId(softDeleteCompanyIds);
            _companyCleanupUnitOfWork.HomepageTemplateAwarenessRepository.DeleteByCompanyId(softDeleteCompanyIds);
            _companyCleanupUnitOfWork.HomepageTemplateDossierRepository.DeleteByCompanyId(softDeleteCompanyIds);
            _companyCleanupUnitOfWork.HomepageTemplateSourceRepository.DeleteByCompanyId(softDeleteCompanyIds);
            _companyCleanupUnitOfWork.HomepageRssFeedRepository.DeleteRssFeedsByCompanyId(softDeleteCompanyIds);
            _companyCleanupUnitOfWork.HomepageTemplateRssRepository.DeleteByCompanyId(softDeleteCompanyIds);
            _companyCleanupUnitOfWork.HomepageBronnenRepository.DeleteBronnenByCompanyId(softDeleteCompanyIds);
            _companyCleanupUnitOfWork.ShareHomepageTemplateDepartmentRepository.DeleteByCompanyId(softDeleteCompanyIds);
            _companyCleanupUnitOfWork.ShareHomepageTemplateIndividualRepository.DeleteByCompanyId(softDeleteCompanyIds);
            _companyCleanupUnitOfWork.HomepageTemplateCustomLinkRepository.DeleteByCompanyId(softDeleteCompanyIds);
            _companyCleanupUnitOfWork.HomepageTemplateWidgetPositionRepository.DeleteTemplateWidgetPositionByCompanyId(softDeleteCompanyIds);
            _companyCleanupUnitOfWork.HomepageTemplateRepository.DeleteByCompanyId(softDeleteCompanyIds);
            _companyCleanupUnitOfWork.HomepageWidgetPositionRepository.DeleteWidgetPositionByCompanyId(softDeleteCompanyIds);
            _companyCleanupUnitOfWork.CustomLinkRepository.DeleteByCompanyId(softDeleteCompanyIds);
            _companyCleanupUnitOfWork.HomepageLibraryCatalogRepository.DeleteByCompanyId(softDeleteCompanyIds);
            ApplicationLogManager.Logger.Info("Homepage cleanup is completed");
        }

        /// <summary>
        /// Cleanups the recent search dependency.
        /// </summary>
        /// <param name="softDeleteCompanyIds">The soft delete company ids.</param>
        private void CleanupRecentSearchDependency(ICollection<int> softDeleteCompanyIds)
        {
            ApplicationLogManager.Logger.Info("Recent searches cleanup is started");
            _companyCleanupUnitOfWork.RecentSearchRepository.DeleteByCompanyId(softDeleteCompanyIds);
            ApplicationLogManager.Logger.Info("Recent searches cleanup is completed");
        }

        /// <summary>
        /// Cleanups the email suffix andcustomer ip dependency.
        /// </summary>
        /// <param name="softDeleteCompanyIds">The soft delete company ids.</param>
        private void CleanupEmailSuffixAndCustomerIpDependency(ICollection<int> softDeleteCompanyIds)
        {
            ApplicationLogManager.Logger.Info("Email-suffix,customerIP cleanup is started");
            _companyCleanupUnitOfWork.CustomerEmailSuffixRepository.DeleteByCompanyId(softDeleteCompanyIds);
            _companyCleanupUnitOfWork.CustomerIpRepository.DeleteByCompanyId(softDeleteCompanyIds);
            ApplicationLogManager.Logger.Info("Email-suffix,customerIP cleanup is completed");
        }

        /// <summary>
        /// Accesses the rights.
        /// </summary>
        /// <param name="softDeleteCompanyIds">The soft delete company ids.</param>
        private void CleanupAccessRightDependency(ICollection<int> softDeleteCompanyIds)
        {
            ApplicationLogManager.Logger.Info("Access rights cleanup is started");
            _companyCleanupUnitOfWork.AccessRightsDetailsRepository.DeleteByCompanyId(softDeleteCompanyIds);
            _companyCleanupUnitOfWork.CompanyAccessRepository.DeleteByCompanyId(softDeleteCompanyIds);
            _companyCleanupUnitOfWork.UserAccessRepository.DeleteByCompanyId(softDeleteCompanyIds);
            _companyCleanupUnitOfWork.FeatureUserAccessRepository.DeleteFeatureCompanyAndUserAccessByCompanyIds(softDeleteCompanyIds);
            _companyCleanupUnitOfWork.FeatureRoleAccessRepository.DeleteFeatureRoleAccessByCompanyIds(softDeleteCompanyIds);
            ApplicationLogManager.Logger.Info("Access rights cleanup is completed");
        }

        /// <summary>
        /// Cleanups the custom filter dependency.
        /// </summary>
        /// <param name="softDeleteCompanyIds">The soft delete company ids.</param>
        private void CleanupCustomFiltersDependency(ICollection<int> softDeleteCompanyIds)
        {
            ApplicationLogManager.Logger.Info("Custom filter cleanup is started");
            _companyCleanupUnitOfWork.PreSelectionProfilesRepository.UpdateByCompanyId(softDeleteCompanyIds);
            ApplicationLogManager.Logger.Info("Custom filter cleanup is completed");
        }

        /// <summary>
        /// Cleanups the company ssosaml datas dependency.
        /// </summary>
        /// <param name="softDeleteCompanyIds">The soft delete company ids.</param>
        private void CleanupCompanySsoSamlDataDependency(ICollection<int> softDeleteCompanyIds)
        {
            ApplicationLogManager.Logger.Info("companySSOSAMLDatas cleanup is started");
            _companyCleanupUnitOfWork.CompanySsoSamlDataRepository.DeleteByCompanyId(softDeleteCompanyIds);
            ApplicationLogManager.Logger.Info("companySSOSAMLDatas cleanup is completed");
        }

        /// <summary>
        /// Cleanups the company dependency.
        /// </summary>
        /// <param name="softDeleteCompanyIds">The soft delete company ids.</param>
        private void CleanupCompanyDependency(ICollection<int> softDeleteCompanyIds)
        {
            ApplicationLogManager.Logger.Info("Company cleanup is started");
            _companyCleanupUnitOfWork.CompanyRepository.DeleteCompanies(softDeleteCompanyIds);
            ApplicationLogManager.Logger.Info("Company cleanup is completed");
        }

        /// <summary>
        /// Cleanups the company language access data dependency.
        /// </summary>
        /// <param name="hardDeleteCompanyIds">The hard delete company ids.</param>
        private void CleanupCompanyLanguageAccessDataDependency(ICollection<int> hardDeleteCompanyIds)
        {
            ApplicationLogManager.Logger.Info("company language access data cleanup is started");
            _companyCleanupUnitOfWork.CompanyLanguageAccessRepository.DeleteByCompanyIds(hardDeleteCompanyIds);
            ApplicationLogManager.Logger.Info("company language access data cleanup is completed");
        }

        /// <summary>
        /// Cleanups the user level access dependency.
        /// </summary>
        /// <param name="hardDeleteCompanyIds">The hard delete company ids.</param>
        private void CleanupUserLevelAccessDependency(ICollection<int> hardDeleteCompanyIds)
        {
            ApplicationLogManager.Logger.Info("User level access cleanup is started");
            _companyCleanupUnitOfWork.UserLevelAccessRepository.DeleteByCompanyIds(hardDeleteCompanyIds);
            ApplicationLogManager.Logger.Info("User level access cleanup is completed");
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
                    _dossierLogger.LogDossierAlertMapping(new DossierHeaderAlertMappingLog { EventId = EventType.RemoveAlertMappingFromDossier, DossierId = mapping.DossierID, DossierHeaderId = mapping.DossierHeaderID, AlertId = mapping.AlertID, Reason = DossierHeaderAlertMappingReason.CompanyCleanupService });
                }
            }
        }

        /// <summary>
        /// Cleanups the users bookshop dependency.
        /// </summary>
        /// <param name="hardDeleteUserIds">The hard delete user ids.</param>
        private void CleanupUsersBookshopDependency(ICollection<int> hardDeleteUserIds)
        {
            ApplicationLogManager.Logger.Info("Bookshop cleanup is started");
            _companyCleanupUnitOfWork.BookshopBasketRepository.DeleteByUserIds(hardDeleteUserIds);
            _companyCleanupUnitOfWork.BookshopBookPurchaseQuestionnaireRepository.DeleteByUserIds(hardDeleteUserIds);
            ApplicationLogManager.Logger.Info("Bookshop cleanup is completed");
        }

        /// <summary>
        /// Cleanups the notification dependency.
        /// </summary>
        /// <param name="hardDeleteCompanyIds">The hard delete company ids.</param>
        private void CleanupNotificationDependency(ICollection<int> hardDeleteCompanyIds)
        {
            ApplicationLogManager.Logger.Info("Notification cleanup is started");
            _companyCleanupUnitOfWork.NotificationRepository.DeleteByCompanyIds(hardDeleteCompanyIds);
            ApplicationLogManager.Logger.Info("Notification cleanup is completed");
        }

        /// <summary>
        /// Cleanups the citation acknowledgment dependency.
        /// </summary>
        /// <param name="hardDeleteCompanyIds">The hard delete company ids.</param>
        private void CleanupCitationAcknowledgmentDependency(ICollection<int> hardDeleteCompanyIds)
        {
            ApplicationLogManager.Logger.Info("Citation acknowledgment cleanup is started");
            _companyCleanupUnitOfWork.CitationAcknowledgmentRepository.DeleteByCompanyIds(hardDeleteCompanyIds);
            ApplicationLogManager.Logger.Info("Citation acknowledgment cleanup is completed");
        }

        /// <summary>
        /// Cleanups the user field dependency.
        /// </summary>
        /// <param name="hardDeleteCompanyIds">The hard delete company ids.</param>
        private void CleanupUserFieldDependency(ICollection<int> hardDeleteCompanyIds)
        {
            ApplicationLogManager.Logger.Info("User field cleanup is started");
            _companyCleanupUnitOfWork.UserFieldRepository.DeleteByCompanyIds(hardDeleteCompanyIds);
            ApplicationLogManager.Logger.Info("User field cleanup is completed");
        }

        /// <summary>
        /// Cleanups the user professional role dependency.
        /// </summary>
        /// <param name="hardDeleteCompanyIds">The hard delete company ids.</param>
        private void CleanupUserProfessionalRoleDependency(ICollection<int> hardDeleteCompanyIds)
        {
            ApplicationLogManager.Logger.Info("User professional role cleanup is started");
            _companyCleanupUnitOfWork.UserProfessionalRoleRepository.DeleteByCompanyIds(hardDeleteCompanyIds);
            ApplicationLogManager.Logger.Info("User professional role cleanup is completed");
        }

        #endregion
    }
}