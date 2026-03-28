using LI.Data.Repository.AcademicBookshop;
using LI.Data.Repository.AccessCode;
using LI.Data.Repository.AccessRights;
using LI.Data.Repository.Application;
using LI.Data.Repository.Awareness;
using LI.Data.Repository.Citation;
using LI.Data.Repository.Company;
using LI.Data.Repository.Content;
using LI.Data.Repository.Document;
using LI.Data.Repository.Dossier;
using LI.Data.Repository.HelpCenter;
using LI.Data.Repository.Language;
using LI.Data.Repository.Library;
using LI.Data.Repository.Logging;
using LI.Data.Repository.Mail;
using LI.Data.Repository.Messaging.Communication;
using LI.Data.Repository.Nps;
using LI.Data.Repository.OpenAI;
using LI.Data.Repository.Performance;
using LI.Data.Repository.PersonalHomepage;
using LI.Data.Repository.PersonalHomepageTemplate;
using LI.Data.Repository.Publisher;
using LI.Data.Repository.Settings;
using LI.Data.Repository.Source;
using LI.Data.Repository.SubSite;
using LI.Data.Repository.User;
using StructureMap.Configuration.DSL;
using IShareUnitOfWork = LI.Data.Repository.Awareness.IShareUnitOfWork;

namespace LI.Data.Repository.Ioc
{
    /// <summary>
    /// Default registry class
    /// </summary>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
    public class DefaultRegistry : Registry
    {

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the DefaultRegistry class.
        /// </summary>
        public DefaultRegistry()
        {
            RegisterCompanyRepositories();
            RegisterUserRepositories();
            RegisterSearchRepositories();
            RegisterDossierRepositories();
            RegisterPersonalHomepageRepositories();
            RegisterKnowhowRepositories();
            RegisterPersonalHomepageTemplateRepositories();
            RegisterDocumentRepositories();
            RegisterApplicationRepositories();
            RegisterUserPreferencesRepositories();
            RegisterEmailTemplateRepositories();
            RegisterEmailPlaceHolderRepositories();
            RegisterNewsRepositories();
            RegisterRecentSearchRepositories();
            RegisterAwarenessRepositories();
            RegisterApplicationSettingsRepositories();
            RegisterTextContentRepositories();
            RegisterSsoDetailRepositories();
            RegisterLoggingRepositories();
            RegisterSourceRepositories();
            RegisterCompanySiteAccessRepositories();
            RegisterSecurityRoleRepositories();
            RegisterCustomerSsoDetailsRepositories();
            RegisterCustomerSsoConfigurationsRepositories();
            RegisterCustomerSsoSetupsRepositories();
            RegisterAccessRightsDetailsRepositories();
            RegisterUserAccessRepositories();
            RegisterUserLevelAccessRightRepositories();
            RegisterSearchResultEmailHistoryRepositories();
            RegisterDossierShareRepository();
            RegisterAccessCodeRepositories();
            RegisterPublisherRepositories();
            RegisterInternalContent();
            RegisterPublisherContractRepositories();
            RegisterAccessRightRepositories();
            RegisterNewsletterRepositories();
            RegisterSiteAccessCodeMappingRepositories();
            RegisterAccessRightsProfileRepository();
            RegisterAccessRightsProfileDetailsRepository();
            RegisterPublicationAccessReportRepository();
            RegisterPublicationTitlesRepository();
            RegisterRssFeedsRepository();
            RegisterFeaturesRepository();
            RegisterHomepageWidgetPositionRepository();
            RegisterSiteInformationRepository();
            RegisterCustomLinkRepository();
            RegisterWebsiteTourRepositories();
            RegisterSiteStatisticsRepositories();
            RegisterNpsFeedbackCampaign();
            RegisterCustomerSegment();
            RegisterHelpCenterRepositories();
            RegisterBatchJobRepositories();
            RegisterLanguageRepositories();
            RegisterLibraryBookRepositories();
            RegisterLibraryCatalogRepositories();
            RegisterReportRepositories();
            RegisterLibraryBookCollectionRepositories();
            RegisterExcludedPublisherCodesRepositories();
            RegisterCompanyLanguageAccessRepositories();
            RegisterPerformanceMetricsRepositories();
            RegisterBookshopRepositories();
            RegisterMessagingRepositories();
            RegisterOpenAccessBookRepository();
            RegisterCitationRepositories();
            RegisterDocumentAnnotationRepositories();
            RegisterDocumentAnnotationHighlightedTextRepository();
            RegisterOpenAIRepositories();
        }

        #endregion

        #region Methods

        /// <summary>
        /// Registers the company repositories.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        private void RegisterCompanyRepositories()
        {
            For<ICompanyRepository>().Use<CompanyRepository>().AlwaysUnique();
            For<ICompanySiteAccessRepository>().Use<CompanySiteAccessRepository>().AlwaysUnique();
            For<ICompanySsoRepository>().Use<CompanySsoRepository>().AlwaysUnique();
            For<ICompanySsoSamlDataRepository>().Use<CompanySsoSamlDataRepository>().AlwaysUnique();
            For<IAccessRightsDetailRepository>().Use<AccessRightsDetailRepository>().AlwaysUnique();
            For<IExternalDossierEmailDomainWhitelistRepository>().Use<ExternalDossierEmailDomainWhitelistRepository>().AlwaysUnique();
            For<ICompanyAccessRepository>().Use<CompanyAccessRepository>().AlwaysUnique();
            For<ICompanyUnitOfWork>().Use<CompanyUnitOfWork>().AlwaysUnique();
            For<ICustomerEmailSuffixRepository>().Use<CustomerEmailSuffixRepository>().AlwaysUnique();
            For<ICustomerIpRepository>().Use<CustomerIpRepository>().AlwaysUnique();
            For<ISelfServiceEmailSuffixRepository>().Use<SelfServiceEmailSuffixRepository>().AlwaysUnique();
            For<IRecentlyViewedCompanyRepository>().Use<RecentlyViewedCompanyRepository>().AlwaysUnique();
            For<ICompanySsoRepository>().Use<CompanySsoRepository>().AlwaysUnique();
            For<ICompanySsoRepository>().Use<CompanySsoRepository>().AlwaysUnique();
            For<ICompanySsoUnitOfWork>().Use<CustomerSsoUnitOfWork>().AlwaysUnique();
            For<ICompanyStatisticsRepository>().Use<CompanyStatisticsRepository>().AlwaysUnique();
            For<ICompanyCleanupUnitOfWork>().Use<CompanyCleanupUnitOfWork>().AlwaysUnique();
            For<IContentApiPublisherAccessRepository>().Use<ContentApiPublisherAccessRepository>().AlwaysUnique();
            For<IContentApiWhitelistedIpAddressRepository>().Use<ContentApiWhitelistedIpAddressRepository>().AlwaysUnique();
            For<IAccessCheckUnitOfWork>().Use<AccessCheckUnitOfWork>().AlwaysUnique();
        }

        /// <summary>
        /// Registers the user repositories.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        private void RegisterUserRepositories()
        {
            For<IAppUserRepository>().Use<AppUserRepository>().AlwaysUnique();
            For<IAppUserRoleRepository>().Use<AppUserRoleRepository>();
            For<ISharePreSelectionProfileDepartmentRepository>().Use<SharePreSelectionProfileDepartmentRepository>().AlwaysUnique();
            For<ISharePreSelectionProfilesRepository>().Use<SharePreSelectionProfilesRepository>().AlwaysUnique();
            For<IMoveUserUnitOfWork>().Use<MoveUserUnitOfWork>().AlwaysUnique();
            For<IRemoveUserUnitOfWork>().Use<RemoveUserUnitOfWork>().AlwaysUnique();
            For<IUserManagementUnitOfWork>().Use<UserManagementUnitOfWork>().AlwaysUnique();
            For<ICustomFilterAdjustmentUnitOfWork>().Use<CustomFilterAdjustmentUnitOfWork>().AlwaysUnique();
            For<IDossierAdjustmentUnitOfWork>().Use<DossierAdjustmentUnitOfWork>().AlwaysUnique();
            For<IAppUserExtraDataRepository>().Use<AppUserExtraDataRepository>().AlwaysUnique();
            For<IPreSelectionProfileGroupRepository>().Use<PreSelectionProfileGroupRepository>().AlwaysUnique();
            For<IActivateUserAccountUnitOfWork>().Use<ActivateUserAccountUnitOfWork>().AlwaysUnique();
            For<ICustomFilterManagerUnitOfWork>().Use<CustomFilterManagerUnitOfWork>().AlwaysUnique();
            For<IAuthenticationUnitOfWork>().Use<AuthenticationUnitOfWork>().AlwaysUnique();
            For<IUserFieldRepository>().Use<UserFieldRepository>().AlwaysUnique();
            For<IUserDisciplineRepository>().Use<UserDisciplineRepository>().AlwaysUnique();
            For<IUserProfessionalRoleRepository>().Use<UserProfessionalRoleRepository>().AlwaysUnique();
            For<IAlumniUserMoveQueueRepository>().Use<AlumniUserMoveQueueRepository>().AlwaysUnique();
            For<IMoveToAlumniCompanyUnitOfWork>().Use<MoveToAlumniCompanyUnitOfWork>().AlwaysUnique();
        }

        /// <summary>
        /// Registers the search repositories.
        /// </summary>
        private void RegisterSearchRepositories()
        {
            For<IDossierSearchUnitOfWork>().Use<DossierSearchUnitOfWork>().AlwaysUnique();
        }

        /// <summary>
        /// Registers the dossier repositories.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        private void RegisterDossierRepositories()
        {
            For<IDossierRepository>().Use<DossierRepository>().AlwaysUnique();
            For<INewsletterRecipientRepository>().Use<NewsletterRecipientRepository>().AlwaysUnique();
            For<IDossierNoteRepository>().Use<DossierNoteRepository>().AlwaysUnique();
            For<IDossierDocRepository>().Use<DossierDocRepository>().AlwaysUnique();
            For<IDossierDocTagRepository>().Use<DossierDocTagRepository>().AlwaysUnique();
            For<IDossierHeaderAlertMappingRepository>().Use<DossierHeaderAlertMappingRepository>().AlwaysUnique();
            For<IDossierTagMappingRepository>().Use<DossierTagMappingRepository>().AlwaysUnique();
            For<IDeleteDossierManagerUnitOfWork>().Use<DeleteDossierManagerUnitOfWork>().AlwaysUnique();
            For<IDossierTagRepository>().Use<DossierTagRepository>().AlwaysUnique();
            For<IDossierAlertMappingUnitOfWork>().Use<DossierAlertMappingUnitOfWork>().AlwaysUnique();
            For<IDossierHeaderRepository>().Use<DossierHeaderRepository>().AlwaysUnique();
            For<IDossierOptionUnitOfWork>().Use<DossierOptionUnitOfWork>().AlwaysUnique();
            For<ISubDossierUnitOfWork>().Use<SubDossierUnitOfWork>().AlwaysUnique();
            For<IDossierManagementUnitOfWork>().Use<DossierManagementUnitOfWork>().AlwaysUnique();
        }

        /// <summary>
        /// Registers the personal homepage repositories.
        /// </summary>
        private void RegisterPersonalHomepageRepositories()
        {
            For<IHomepageAwarenessRepository>().Use<HomepageAwarenessRepository>().AlwaysUnique();
            For<IHomepageDossierRepository>().Use<HomepageDossierRepository>().AlwaysUnique();
            For<IHomepageBronnenRepository>().Use<HomepageBronnenRepository>().AlwaysUnique();
            For<IAwarenessWidgetUnitOfWork>().Use<AwarenessWidgetUnitOfWork>().AlwaysUnique();
            For<IDossierWidgetUnitOfWork>().Use<DossierWidgetUnitOfWork>().AlwaysUnique();
            For<ICustomFilterWidgetUnitOfWork>().Use<CustomFilterWidgetUnitOfWork>().AlwaysUnique();
            For<IHomepageKnowhowFilterRepository>().Use<HomepageKnowhowFilterRepository>().AlwaysUnique();
            For<IHomepageLibraryCatalogRepository>().Use<HomepageLibraryCatalogRepository>().AlwaysUnique();
            For<ICatalogWidgetUnitOfWork>().Use<CatalogWidgetUnitOfWork>().AlwaysUnique();
        }

        /// <summary>
        /// Registers the personal homepage template repositories.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        private void RegisterPersonalHomepageTemplateRepositories()
        {
            For<IHomepageTemplateRepository>().Use<HomepageTemplateRepository>().AlwaysUnique();
            For<IHomepageTemplateAwarenessRepository>().Use<HomepageTemplateAwarenessRepository>().AlwaysUnique();
            For<IHomepageTemplateRssRepository>().Use<HomepageTemplateRssRepository>().AlwaysUnique();
            For<IHomepageTemplateCustomLinkRepository>().Use<HomepageTemplateCustomLinkRepository>().AlwaysUnique();
            For<IHomepageTemplateDossierRepository>().Use<HomepageTemplateDossierRepository>().AlwaysUnique();
            For<IHomepageTemplateSourceRepository>().Use<HomepageTemplateSourceRepository>().AlwaysUnique();
            For<ISharedAlertRepository>().Use<SharedAlertRepository>().AlwaysUnique();
            For<IPreSelectionProfilesRepository>().Use<PreSelectionProfilesRepository>().AlwaysUnique();
            For<IShareHomepageTemplateIndividualRepository>().Use<ShareHomepageTemplateIndividualRepository>().AlwaysUnique();
            For<ISharedDossierRepository>().Use<SharedDossierRepository>().AlwaysUnique();
            For<IDossierRepository>().Use<DossierRepository>().AlwaysUnique();
            For<IHomepageBronnenRepository>().Use<HomepageBronnenRepository>().AlwaysUnique();
            For<IShareHomepageTemplateDepartmentRepository>().Use<ShareHomepageTemplateDepartmentRepository>().AlwaysUnique();
            For<IHomepageTemplateWidgetPositionRepository>().Use<HomepageTemplateWidgetPositionRepository>().AlwaysUnique();
            For<IShareAlertDeptRepository>().Use<ShareAlertDeptRepository>().AlwaysUnique();
        }

        /// <summary>
        /// Registers the document repositories.
        /// </summary>
        private void RegisterDocumentRepositories()
        {
            For<IDocumentFallbackRepository>().Use<DocumentFallbackRepository>().AlwaysUnique();
            For<IBookReadingLockRepository>().Use<BookReadingLockRepository>().AlwaysUnique();
            For<IDocumentBookmarkRepository>().Use<DocumentBookmarkRepository>().AlwaysUnique();
            For<IDocumentOptionUnitOfWork>().Use<DocumentOptionUnitOfWork>().AlwaysUnique();
            For<IDocumentUrlFallbackRepository>().Use<DocumentUrlFallbackRepository>().AlwaysUnique();
            For<IDocumentUnitOfWork>().Use<DocumentUnitOfWork>().AlwaysUnique();
            For<IDocumentSearcherUnitOfWork>().Use<DocumentSearcherUnitOfWork>().AlwaysUnique();
            For<IDocumentMetadataRepository>().Use<DocumentMetadataRepository>().AlwaysUnique();
            For<IHighlightDocumentRepository>().Use<HighlightDocumentRepository>().AlwaysUnique();
        }

        /// <summary>
        /// Registers the application repositories.
        /// </summary>
        private void RegisterApplicationRepositories()
        {
            For<IApplicationRepository>().Use<ApplicationRepository>().AlwaysUnique();
        }

        /// <summary>
        /// Registers the batch job repositories.
        /// </summary>
        private void RegisterBatchJobRepositories()
        {
            For<IBatchJobRepository>().Use<BatchJobRepository>().AlwaysUnique();
            For<IBatchJobRunDetailRepository>().Use<BatchJobRunDetailRepository>().AlwaysUnique();
        }

        /// <summary>
        /// Registers the knowhow repositories.
        /// </summary>
        private void RegisterKnowhowRepositories()
        {
            For<IKnowhowCustomerIntegrationRepository>().Use<KnowhowCustomerIntegrationRepository>().AlwaysUnique();
            For<IKnowhowLibrarySystemRepository>().Use<KnowhowLibrarySystemRepository>().AlwaysUnique();
            For<IKnowhowCustomerRepository>().Use<KnowhowCustomerRepository>().AlwaysUnique();
            For<ISyncProgramRegistrationCodeRepository>().Use<SyncProgramRegistrationCodeRepository>().AlwaysUnique();
        }

        /// <summary>
        /// Registers the user preferences repositories.
        /// </summary>
        private void RegisterUserPreferencesRepositories()
        {
            For<IUserPreferenceUnitOfWork>().Use<UserPreferenceUnitOfWork>().AlwaysUnique();
            For<IUserPreferencesRepository>().Use<UserPreferencesRepository>().AlwaysUnique();
        }

        /// <summary>
        /// Registers the email template repositories.
        /// </summary>
        private void RegisterEmailTemplateRepositories()
        {
            For<IEmailTemplateRepository>().Use<EmailTemplateRepository>().AlwaysUnique();
        }

        /// <summary>
        /// Registers the email place holder repositories.
        /// </summary>
        private void RegisterEmailPlaceHolderRepositories()
        {
            For<IEmailPlaceholderRepository>().Use<EmailPlaceholderRepository>().AlwaysUnique();
        }

        /// <summary>
        /// Registers the news repositories.
        /// </summary>
        private void RegisterNewsRepositories()
        {
            For<INewsRepository>().Use<NewsRepository>().AlwaysUnique();
            For<INewsSecurityRoleRepository>().Use<NewsSecurityRoleRepository>().AlwaysUnique();
            For<INewsAccessCodeRepository>().Use<NewsAccessCodeRepository>().AlwaysUnique();
            For<INewsAccessUnitOfWork>().Use<NewsAccessUnitOfWork>().AlwaysUnique();
            For<INewsCustomerSegmentRepository>().Use<NewsCustomerSegmentRepository>().AlwaysUnique();
            For<INewsUserMappingRepository>().Use<NewsUserMappingRepository>().AlwaysUnique();
            For<INewsLanguageMappingRepository>().Use<NewsLanguageMappingRepository>().AlwaysUnique();
        }

        /// <summary>
        /// Registers the recent search repositories.
        /// </summary>
        private void RegisterRecentSearchRepositories()
        {
            For<IRecentSearchRepository>().Use<RecentSearchRepository>().AlwaysUnique();
        }

        /// <summary>
        /// Registers the awareness repositories.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        private void RegisterAwarenessRepositories()
        {
            For<IAlertRepository>().Use<AlertRepository>();
            For<ISharePreSelectionProfileRepository>().Use<SharePreSelectionProfileRepository>().AlwaysUnique();
            For<IAwarenessSentRepository>().Use<AwarenessSentRepository>().AlwaysUnique();
            For<IChangeOwnerUnitOfWork>().Use<ChangeOwnerUnitOfWork>().AlwaysUnique();
            For<IChangeAlertOwnerUnitOfWork>().Use<ChangeAlertOwnerUnitOfWork>().AlwaysUnique();
            For<IAlertExecutorUnitOfWork>().Use<AlertExecutorUnitOfWork>().AlwaysUnique();
            For<IAlertPreSelectionProfileMappingRepository>().Use<AlertPreSelectionProfileMappingRepository>().AlwaysUnique();
            For<IRemoveAlertUnitOfWork>().Use<RemoveAlertUnitOfWork>().AlwaysUnique();
            For<IAlertTagMappingRepository>().Use<AlertTagMappingRepository>().AlwaysUnique();
            For<IAlertTagRepository>().Use<AlertTagRepository>().AlwaysUnique();
            For<IAlertSenderUnitOfWork>().Use<AlertSenderUnitOfWork>().AlwaysUnique();
            For<IAlertProviderUnitOfWork>().Use<AlertProviderUnitOfWork>().AlwaysUnique();
            For<IShareUnitOfWork>().Use<Awareness.ShareUnitOfWork>().AlwaysUnique();
            For<IAlertPreviewUnitOfWork>().Use<AlertPreviewUnitOfWork>().AlwaysUnique();
            For<ICustomFilterOptionProviderUnitOfWork>().Use<CustomFilterOptionProviderUnitOfWork>().AlwaysUnique();
        }

        /// <summary>
        /// Registers the application settings repositories.
        /// </summary>
        private void RegisterApplicationSettingsRepositories()
        {
            For<IApplicationSettingsRepository>().Use<ApplicationSettingsRepository>().AlwaysUnique();
        }

        /// <summary>
        /// Registers the awareness repositories.
        /// </summary>
        private void RegisterTextContentRepositories()
        {
            For<IContentRepository>().Use<ContentRepository>().AlwaysUnique();
        }

        /// <summary>
        /// Registers the sso detail repositories.
        /// </summary>
        private void RegisterSsoDetailRepositories()
        {
            For<ISsoDetailRepository>().Use<SsoDetailRepository>().AlwaysUnique();
            For<IPublisherSsoUrlPrefixRepository>().Use<PublisherSsoUrlPrefixRepository>().AlwaysUnique();
            For<ISsoSamlDataRepository>().Use<SsoSamlDataRepository>().AlwaysUnique();
            For<IPublisherSsoDependencyRemoverUnitOfWork>().Use<PublisherSsoDependencyRemoverUnitOfWork>().AlwaysUnique();
            For<IPublisherSsoManagementUnitOfWork>().Use<PublisherSsoManagementUnitOfWork>().AlwaysUnique();
            For<IPublisherSsoAuthenticationUnitOfWork>().Use<PublisherSsoAuthenticationUnitOfWork>().AlwaysUnique();
        }

        /// <summary>
        /// Registers the logging repositories.
        /// </summary>
        private void RegisterLoggingRepositories()
        {
            For<IEventRepository>().Use<EventRepository>().AlwaysUnique();
            For<ISearchTypeRepository>().Use<SearchTypeRepository>().AlwaysUnique();
        }

        /// <summary>
        /// Registers the source repositories.
        /// </summary>
        private void RegisterSourceRepositories()
        {
            For<IPublicationTitleRepository>().Use<PublicationTitleRepository>().AlwaysUnique();
            For<IExcludedPublicSourceUnitOfWork>().Use<ExcludedPublicSourceUnitOfWork>().AlwaysUnique();
            For<IInternalDocumentSourceRepository>().Use<InternalDocumentSourceRepository>().AlwaysUnique();
            For<IExcludedPublicSourceRepository>().Use<ExcludedPublicSourceRepository>().AlwaysUnique();
            For<IPublicSourcesAccessRepository>().Use<PublicSourcesAccessRepository>().AlwaysUnique();
            For<ISourceAccessRightsChangeRepository>().Use<SourceAccessRightsChangeRepository>().AlwaysUnique();
            For<ISourceListSearcherUnitOfWork>().Use<SourceListSearcherUnitOfWork>().AlwaysUnique();
            For<ISourceOptionUnitOfWork>().Use<SourceOptionUnitOfWork>().AlwaysUnique();
            For<ISourceAccessRightsChangeUnitOfWork>().Use<SourceAccessRightsChangeUnitOfWork>().AlwaysUnique();
            For<IPublicSourcesLanguageAccessRepository>().Use<PublicSourcesLanguageAccessRepository>().AlwaysUnique();
            For<ISourceWidgetUnitOfWork>().Use<SourceWidgetUnitOfWork>().AlwaysUnique();
        }

        /// <summary>
        /// Registers the company site access repositories.
        /// </summary>
        private void RegisterCompanySiteAccessRepositories()
        {
            For<ICompanySiteAccessRepository>().Use<CompanySiteAccessRepository>().AlwaysUnique();
        }

        /// <summary>
        /// Registers the security role repositories.
        /// </summary>
        private void RegisterSecurityRoleRepositories()
        {
            For<ISecurityRoleRepository>().Use<SecurityRoleRepository>().AlwaysUnique();
        }

        /// <summary>
        /// Registers the customer sso details repositories.
        /// </summary>
        private void RegisterCustomerSsoDetailsRepositories()
        {
            For<ICustomerSsoDetailsRepository>().Use<CustomerSsoDetailsRepository>().AlwaysUnique();
        }

        /// <summary>
        /// Registers the customer sso configurations repositories.
        /// </summary>
        private void RegisterCustomerSsoConfigurationsRepositories()
        {
            For<ICustomerSsoConfigurationRepository>().Use<CustomerSsoConfigurationRepository>().AlwaysUnique();
        }

        /// <summary>
        /// Registers the customer sso setups repositories.
        /// </summary>
        private void RegisterCustomerSsoSetupsRepositories()
        {
            For<ICustomerSsoSetupRepository>().Use<CustomerSsoSetupRepository>().AlwaysUnique();
        }

        /// <summary>
        /// Registers the access rights details repositories.
        /// </summary>
        private void RegisterAccessRightsDetailsRepositories()
        {
            For<IAccessRightsDetailsRepository>().Use<AccessRightsDetailsRepository>().AlwaysUnique();
        }

        /// <summary>
        /// Registers the user access repositories.
        /// </summary>
        private void RegisterUserAccessRepositories()
        {
            For<IUserAccessRepository>().Use<UserAccessRepository>().AlwaysUnique();
        }

        /// <summary>
        /// Registers the user level access right repositories.
        /// </summary>
        private void RegisterUserLevelAccessRightRepositories()
        {
            For<IUserLevelAccessRepository>().Use<UserLevelAccessRepository>().AlwaysUnique();
        }

        /// <summary>
        /// Registers the search result email history repositories.
        /// </summary>
        private void RegisterSearchResultEmailHistoryRepositories()
        {
            For<ISearchResultEmailHistoryRepository>().Use<SearchResultEmailHistoryRepository>().AlwaysUnique();
        }

        /// <summary>
        /// Registers the dossier share repository.
        /// </summary>
        private void RegisterDossierShareRepository()
        {
            For<IExternalDossierEmailDomainWhitelistRepository>().Use<ExternalDossierEmailDomainWhitelistRepository>().AlwaysUnique();
        }

        /// <summary>
        /// Registers the access code repositories.
        /// </summary>
        private void RegisterAccessCodeRepositories()
        {
            For<IAccessCodeRepository>().Use<AccessCodeRepository>().AlwaysUnique();
            For<IAccessCodeUnitOfWork>().Use<AccessCodeUnitOfWork>().AlwaysUnique();
        }

        /// <summary>
        /// Registers the publisher repositories.
        /// </summary>
        private void RegisterPublisherRepositories()
        {
            For<IPublisherRepository>().Use<PublisherRepository>().AlwaysUnique();
            For<IPublisherUnitOfWork>().Use<PublisherUnitOfWork>().AlwaysUnique();
            For<IPubTitleContractRepository>().Use<PubTitleContractRepository>().AlwaysUnique();
            For<IBookLicenseRepository>().Use<BookLicenseRepository>().AlwaysUnique();
            For<IBookPurchaseRepository>().Use<BookPurchaseRepository>().AlwaysUnique();
            For<IBookContractRepository>().Use<BookContractRepository>().AlwaysUnique();
            For<IDigibiebUnitOfWork>().Use<DigibiebUnitOfWork>().AlwaysUnique();
            For<IBookContractUnitOfWork>().Use<BookContractUnitOfWork>().AlwaysUnique();
            For<ILibraryCreditRepository>().Use<LibraryCreditRepository>().AlwaysUnique();
            For<ILibraryCreditTransactionRepository>().Use<LibraryCreditTransactionRepository>().AlwaysUnique();
            For<IBookPurchaseCreditTransactionMappingRepository>().Use<BookPurchaseCreditTransactionMappingRepository>().AlwaysUnique();
        }

        /// <summary>
        /// Registers the internal contents.
        /// </summary>
        private void RegisterInternalContent()
        {
            For<IInternalContentRepository>().Use<InternalContentRepository>().AlwaysUnique();
            For<IInternalContentAuthorRepository>().Use<InternalContentAuthorRepository>().AlwaysUnique();
            For<IInternalContentKeywordRepository>().Use<InternalContentKeywordRepository>().AlwaysUnique();
            For<IInternalContentLawAreaRepository>().Use<InternalContentLawAreaRepository>().AlwaysUnique();
            For<IInternalContentUnitOfWork>().Use<InternalContentUnitOfWork>().AlwaysUnique();
        }

        /// <summary>
        /// Registers the publisher contract repositories.
        /// </summary>
        private void RegisterPublisherContractRepositories()
        {
            For<IPublisherContractRepository>().Use<PublisherContractRepository>().AlwaysUnique();
        }
        /// <summary>
        /// Registers the newsletter repositories.
        /// </summary>
        private void RegisterNewsletterRepositories()
        {
            For<INewsletterExternalRecipientRepository>().Use<NewsletterExternalRecipientRepository>().AlwaysUnique();
            For<INewsletterUnitOfWork>().Use<NewsletterUnitOfWork>().AlwaysUnique();
            For<INewsletterRecipientDeptRepository>().Use<NewsletterRecipientDeptRepository>().AlwaysUnique();
        }

        /// <summary>
        /// Registers the access right repositories.
        /// </summary>
        private void RegisterAccessRightRepositories()
        {
            For<IAccessRightUnitOfWork>().Use<AccessRightUnitOfWork>().AlwaysUnique();
            For<IWoltersKluwerAccessRightUnitOfWork>().Use<WoltersKluwerAccessRightUnitOfWork>().AlwaysUnique();
        }

        /// <summary>
        /// Registers the site accesss code mapping repositories.
        /// </summary>
        private void RegisterSiteAccessCodeMappingRepositories()
        {
            For<ISiteAccessCodeMappingRepository>().Use<SiteAccessCodeMappingRepository>().AlwaysUnique();
        }

        /// <summary>
        /// Registers the access rights profile repository.
        /// </summary>
        private void RegisterAccessRightsProfileRepository()
        {
            For<IAccessRightsProfileRepository>().Use<AccessRightsProfileRepository>().AlwaysUnique();
        }

        /// <summary>
        /// Registers the access rights profile details repository.
        /// </summary>
        private void RegisterAccessRightsProfileDetailsRepository()
        {
            For<IAccessRightsProfileDetailRepository>().Use<AccessRightsProfileDetailRepository>().AlwaysUnique();
        }

        /// <summary>
        /// Registers the publication access report repository.
        /// </summary>
        private void RegisterPublicationAccessReportRepository()
        {
            For<IPublicationAccessReportUnitOfWork>().Use<PublicationAccessReportUnitOfWork>().AlwaysUnique();
        }

        /// <summary>
        /// Registers the publication titles repository.
        /// </summary>
        private void RegisterPublicationTitlesRepository()
        {
            For<IPublicationTitlesRepository>().Use<PublicationTitlesRepository>().AlwaysUnique();
            For<IPublicationTitleCodeRepository>().Use<PublicationTitleCodeRepository>().AlwaysUnique();
        }

        /// <summary>
        /// Registers the RSS feeds repository.
        /// </summary>
        private void RegisterRssFeedsRepository()
        {
            For<IHomepageRssFeedRepository>().Use<HomepageRssFeedRepository>().AlwaysUnique();
        }

        /// <summary>
        /// Registers the features repository.
        /// </summary>
        private void RegisterFeaturesRepository()
        {
            For<IFeatureRepository>().Use<FeatureRepository>();
            For<IFeatureUserAccessRepository>().Use<FeatureUserAccessRepository>().AlwaysUnique();
            For<IFeatureRoleAccessRepository>().Use<FeatureRoleAccessRepository>().AlwaysUnique();
        }

        /// <summary>
        /// Registers the homepage widget position repository.
        /// </summary>
        private void RegisterHomepageWidgetPositionRepository()
        {
            For<IHomepageWidgetPositionRepository>().Use<HomepageWidgetPositionRepository>().AlwaysUnique();
        }

        /// <summary>
        /// Registers the site information repository.
        /// </summary>
        private void RegisterSiteInformationRepository()
        {
            For<ISiteInformationRepository>().Use<SiteInformationRepository>().AlwaysUnique();
        }

        /// <summary>
        /// Registers the custom link repository.
        /// </summary>
        private void RegisterCustomLinkRepository()
        {
            For<IHomepageCustomLinkRepository>().Use<HomepageCustomLinkRepository>().AlwaysUnique();
        }

        /// <summary>
        /// Registers the website tour repositories.
        /// </summary>
        private void RegisterWebsiteTourRepositories()
        {
            For<IWebsiteTourRepository>().Use<WebsiteTourRepository>().AlwaysUnique();
            For<IWebsiteTourVisitRepository>().Use<WebsiteTourVisitRepository>().AlwaysUnique();
            For<IWebsiteTourUnitOfWork>().Use<WebsiteTourUnitOfWork>().AlwaysUnique();
        }

        /// <summary>
        /// Registers the site statistics repositories.
        /// </summary>
        private void RegisterSiteStatisticsRepositories()
        {
            For<ISiteStatisticsRepository>().Use<SiteStatisticsRepository>().AlwaysUnique();
        }

        /// <summary>
        /// Registers the nps feedback campaign.
        /// </summary>
        private void RegisterNpsFeedbackCampaign()
        {
            For<INpsFeedbackCampaignLogRepository>().Use<NpsFeedbackCampaignLogRepository>().AlwaysUnique();
            For<INpsFeedbackCampaignStatisticRepository>().Use<NpsFeedbackCampaignStatisticRepository>().AlwaysUnique();
            For<INpsFeedbackCampaignRepository>().Use<NpsFeedbackCampaignRepository>().AlwaysUnique();
            For<IFeedbackCampaignRepository>().Use<FeedbackCampaignRepository>().AlwaysUnique();
            For<INpsFeedbackCampaignUnitOfWork>().Use<NpsFeedbackCampaignUnitOfWork>().AlwaysUnique();
            For<INpsFeedbackCampaignDriversRepository>().Use<NpsFeedbackCampaignDriversRepository>().AlwaysUnique();
        }

        /// <summary>
        /// Registers the customer segment.
        /// </summary>
        private void RegisterCustomerSegment()
        {
            For<ICustomerSegmentUnitRepository>().Use<CustomerSegmentUnitRepository>().AlwaysUnique();
            For<ICustomerSegmentRepository>().Use<CustomerSegmentRepository>().AlwaysUnique();
            For<IReportUnitOfWork>().Use<ReportUnitOfWork>().AlwaysUnique();
        }

        /// <summary>
        /// Registers the help center repositories.
        /// </summary>
        private void RegisterHelpCenterRepositories()
        {
            For<IHelpCenterTopicRepository>().Use<HelpCenterTopicRepository>().AlwaysUnique();
            For<IHelpCenterSubtopicRepository>().Use<HelpCenterSubtopicRepository>().AlwaysUnique();
            For<IHelpCenterStepRepository>().Use<HelpCenterStepRepository>().AlwaysUnique();
            For<IHelpCenterFeedbackRepository>().Use<HelpCenterFeedbackRepository>().AlwaysUnique();
        }

        /// <summary>
        /// Registers the language repositories.
        /// </summary>
        private void RegisterLanguageRepositories()
        {
            For<ILanguageRepository>().Use<LanguageRepository>().AlwaysUnique();
        }

        /// <summary>
        /// Registers the library book repositories.
        /// </summary>
        private void RegisterLibraryBookRepositories()
        {
            For<ILibraryBookUnitOfWork>().Use<LibraryBookUnitOfWork>().AlwaysUnique();
            For<ILibraryBookRepository>().Use<LibraryBookRepository>().AlwaysUnique();
            For<ILibraryBookAuthorRepository>().Use<LibraryBookAuthorRepository>().AlwaysUnique();
            For<ILibraryBookCollectionAccessUnitOfWork>().Use<LibraryBookCollectionAccessUnitOfWork>().AlwaysUnique();
        }

        /// <summary>
        /// Registers the library catalog repositories.
        /// </summary>
        private void RegisterLibraryCatalogRepositories()
        {
            For<ILibraryCatalogUrlRepository>().Use<LibraryCatalogUrlRepository>().AlwaysUnique();
            For<ILibraryCatalogKeywordRepository>().Use<LibraryCatalogKeywordRepository>().AlwaysUnique();
            For<ILibraryCatalogAuthorRepository>().Use<LibraryCatalogAuthorRepository>().AlwaysUnique();
            For<ILibraryCatalogInformationRepository>().Use<LibraryCatalogInformationRepository>().AlwaysUnique();
            For<ILibraryCatalogLogRepository>().Use<LibraryCatalogLogRepository>().AlwaysUnique();
            For<ILibraryCatalogRepository>().Use<LibraryCatalogRepository>().AlwaysUnique();
            For<ILibraryCatalogUnitOfWork>().Use<LibraryCatalogUnitOfWork>().AlwaysUnique();
            For<ILibraryCatalogKeywordRepository>().Use<LibraryCatalogKeywordRepository>().AlwaysUnique();
            For<ILibraryCatalogUrlRepository>().Use<LibraryCatalogUrlRepository>().AlwaysUnique();
            For<ILibraryCatalogTopicRepository>().Use<LibraryCatalogTopicRepository>().AlwaysUnique();
            For<ILibraryCatalogLawAreaRepository>().Use<LibraryCatalogLawAreaRepository>().AlwaysUnique();
        }

        /// <summary>
        /// Registers the report repositories.
        /// </summary>
        private void RegisterReportRepositories()
        {
            For<Report.IReportUnitOfWork>().Use<Report.ReportUnitOfWork>().AlwaysUnique();
            For<Report.IBookshopReportSenderUnitOfWork>().Use<Report.BookshopReportSenderUnitOfWork>().AlwaysUnique();
            For<Report.IScheduledReportRepository>().Use<Report.ScheduledReportRepository>().AlwaysUnique();
        }

        /// <summary>
        /// Registers the library book repositories.
        /// </summary>
        private void RegisterLibraryBookCollectionRepositories()
        {
            For<ILibraryCollectionAccessRepository>().Use<LibraryCollectionAccessRepository>().AlwaysUnique();
            For<ILibraryBookCollectionUnitOfWork>().Use<LibraryBookCollectionUnitOfWork>().AlwaysUnique();
        }

        /// <summary>
        /// Registers the excluded publisher codes repositories.
        /// </summary>
        private void RegisterExcludedPublisherCodesRepositories()
        {
            For<IExcludedPublisherCodesRepository>().Use<ExcludedPublisherCodesRepository>().AlwaysUnique();
        }

        /// <summary>
        /// Registers the company language access repositories.
        /// </summary>
        private void RegisterCompanyLanguageAccessRepositories()
        {
            For<ICompanyLanguageAccessRepository>().Use<CompanyLanguageAccessRepository>().AlwaysUnique();
        }

        /// <summary>
        /// Registers the performance metrics repositories.
        /// </summary>
        private void RegisterPerformanceMetricsRepositories()
        {
            For<IPerformanceMetricRepository>().Use<PerformanceMetricRepository>().AlwaysUnique();
            For<IPerformanceMetricDetailRepository>().Use<PerformanceMetricDetailRepository>().AlwaysUnique();
        }

        /// <summary>
        /// Registers the bookshop repositories.
        /// </summary>
        private void RegisterBookshopRepositories()
        {
            For<IBookshopBasketRepository>().Use<BookshopBasketRepository>().AlwaysUnique();
            For<IBookshopBasketItemRepository>().Use<BookshopBasketItemRepository>().AlwaysUnique();
            For<IBookshopOrderRepository>().Use<BookshopOrderRepository>().AlwaysUnique();
            For<IBookshopOrderItemRepository>().Use<BookshopOrderItemRepository>().AlwaysUnique();
            For<IBookshopPaymentCallbackTrackerRepository>().Use<BookshopPaymentCallbackTrackerRepository>().AlwaysUnique();
            For<IBookshopUnitOfWork>().Use<BookshopUnitOfWork>().AlwaysUnique();
            For<IBookshopProviderUnitOfWork>().Use<BookshopProviderUnitOfWork>().AlwaysUnique();
            For<IBookshopBookPurchaseQuestionnaireRepository>().Use<BookshopBookPurchaseQuestionnaireRepository>().AlwaysUnique();
        }

        /// <summary>
        /// Registers the messaging repositories.
        /// </summary>
        private void RegisterMessagingRepositories()
        {
            For<INotificationRepository>().Use<NotificationRepository>().AlwaysUnique();
        }

        /// <summary>
        /// Registers the open access book repository.
        /// </summary>
        private void RegisterOpenAccessBookRepository()
        {
            For<IOpenAccessBookRepository>().Use<OpenAccessBookRepository>().AlwaysUnique();
        }

        /// <summary>
        /// Registers the citation repositories.
        /// </summary>
        private void RegisterCitationRepositories()
        {
            For<ICitationAcknowledgmentRepository>().Use<CitationAcknowledgmentRepository>().AlwaysUnique();
            For<ICitationAcknowledgmentUnitOfWork>().Use<CitationAcknowledgmentUnitOfWork>().AlwaysUnique();
        }

        /// <summary>
        /// Registers the document annotation repositories.
        /// </summary>
        private void RegisterDocumentAnnotationRepositories()
        {
            For<IDocumentAnnotationRepository>().Use<DocumentAnnotationRepository>().AlwaysUnique();
        }

        /// <summary>
        /// Registers the document annotation highlighted text repository.
        /// </summary>
        private void RegisterDocumentAnnotationHighlightedTextRepository()
        {
            For<IDocumentAnnotationHighlightedTextRepository>().Use<DocumentAnnotationHighlightedTextRepository>().AlwaysUnique();
        }

        /// <summary>
        /// Registers the open ai repositories.
        /// </summary>
        private void RegisterOpenAIRepositories()
        {
            For<IQueryAssistantConfigurationRepository>().Use<QueryAssistantConfigurationRepository>().AlwaysUnique();
        }

        #endregion
    }
}