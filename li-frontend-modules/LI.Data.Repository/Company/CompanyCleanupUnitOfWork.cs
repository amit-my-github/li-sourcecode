using LI.Data.Repository.AcademicBookshop;
using LI.Data.Repository.AccessCode;
using LI.Data.Repository.Awareness;
using LI.Data.Repository.Citation;
using LI.Data.Repository.Content;
using LI.Data.Repository.Document;
using LI.Data.Repository.Dossier;
using LI.Data.Repository.HelpCenter;
using LI.Data.Repository.Library;
using LI.Data.Repository.Messaging.Communication;
using LI.Data.Repository.Nps;
using LI.Data.Repository.PersonalHomepage;
using LI.Data.Repository.PersonalHomepageTemplate;
using LI.Data.Repository.Publisher;
using LI.Data.Repository.Settings;
using LI.Data.Repository.Source;
using LI.Data.Repository.User;

namespace LI.Data.Repository.Company
{
    /// <summary>
    /// Company Cleanup.
    /// </summary>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
    public class CompanyCleanupUnitOfWork : ICompanyCleanupUnitOfWork
    {
        #region Member variables

        /// <summary>
        /// The app user repository
        /// </summary>
        private readonly IAppUserRepository _appUserRepository;

        /// <summary>
        /// The customer sso details repository
        /// </summary>
        private readonly ICustomerSsoDetailsRepository _customerSsoDetailsRepository;

        /// <summary>
        /// The company repository
        /// </summary>
        private readonly ICompanyRepository _companyRepository;

        /// <summary>
        /// The app user role repository
        /// </summary>
        private readonly IAppUserRoleRepository _appUserRoleRepository;

        /// <summary>
        /// The user preferences repository
        /// </summary>
        private readonly IUserPreferencesRepository _userPreferencesRepository;

        /// <summary>
        /// The user preferences repository
        /// </summary>
        private readonly IDossierRepository _userDossierRepository;

        /// <summary>
        /// The user level access repository
        /// </summary>
        private readonly IUserLevelAccessRepository _userLevelAccessRepository;

        /// <summary>
        /// The user preferences repository
        /// </summary>
        private readonly IAlertRepository _userAlertRepository;

        /// <summary>
        /// The user preferences repository
        /// </summary>
        private readonly IPreSelectionProfilesRepository _userPreSelectionProfilesRepository;

        /// <summary>
        /// The access code repository
        /// </summary>
        private readonly IAccessCodeRepository _accessCodeRepository;

        /// <summary>
        /// The excluded source repository.
        /// </summary>
        private readonly IExcludedPublicSourceRepository _selfExcludedPublicSourceRepository;

        /// <summary>
        /// The document source repository.
        /// </summary>
        private readonly IInternalDocumentSourceRepository _selfInternalDocumentSourceRepository;

        /// <summary>
        /// The document publisher contract repository.
        /// </summary>
        private readonly IPublisherContractRepository _selfPublisherContractRepository;

        /// <summary>
        /// The document publisher title repository.
        /// </summary>
        private readonly IPubTitleContractRepository _selfPubTitleContractRepository;

        /// <summary>
        /// The book license repository.
        /// </summary>
        private readonly IBookLicenseRepository _selfBookLicenseRepository;

        /// <summary>
        /// The book purchase repository.
        /// </summary>
        private readonly IBookPurchaseRepository _selfBookPurchaseRepository;

        /// <summary>
        /// The company sso repository.
        /// </summary>
        private readonly ICompanySsoRepository _selfCompanySsoRepository;

        /// <summary>
        /// The customer sso repository.
        /// </summary>
        private readonly ICustomerSsoConfigurationRepository _selfCustomerSsoConfigurationRepository;

        /// <summary>
        /// The custom link repository.
        /// </summary>
        private readonly IHomepageCustomLinkRepository _selfCustomLinkRepository;

        /// <summary>
        /// The knowhow customer repository.
        /// </summary>
        private readonly IKnowhowCustomerRepository _selfKnowhowCustomerRepository;

        /// <summary>
        /// The knowhow customer repository.
        /// </summary>
        private readonly ISyncProgramRegistrationCodeRepository _selfSyncProgramRegistrationCodeRepository;

        /// <summary>
        /// The knowhow customer repository.
        /// </summary>
        private readonly INewsRepository _selfNewsRepository;

        /// <summary>
        /// The news user mapping repository
        /// </summary>
        private readonly INewsUserMappingRepository _newsUserMappingRepository;

        /// <summary>
        /// The news language mapping repository
        /// </summary>
        private readonly INewsLanguageMappingRepository _newsLanguageMappingRepository;

        /// <summary>
        /// The website tour repository.
        /// </summary>
        private readonly IWebsiteTourRepository _selfWebsiteTourRepository;

        /// <summary>
        /// The SourceAccessRightsChange repository.
        /// </summary>
        private readonly ISourceAccessRightsChangeRepository _selfSourceAccessRightsChangeRepository;

        //company
        /// <summary>
        /// The company access repository
        /// </summary>
        private readonly ICompanyAccessRepository _companyAccessRepository;

        /// <summary>
        /// The company sso saml data repository
        /// </summary>
        private readonly ICompanySsoSamlDataRepository _companySsoSamlDataRepository;

        /// <summary>
        /// The customer email suffix repository
        /// </summary>
        private readonly ICustomerEmailSuffixRepository _customerEmailSuffixRepository;

        /// <summary>
        /// The customer ip repository
        /// </summary>
        private readonly ICustomerIpRepository _customerIpRepository;

        /// <summary>
        /// The self service email suffix repository
        /// </summary>
        private readonly ISelfServiceEmailSuffixRepository _selfServiceEmailSuffixRepository;

        /// <summary>
        /// The recently viewed company repository
        /// </summary>
        private readonly IRecentlyViewedCompanyRepository _recentlyViewedCompanyRepository;

        /// <summary>
        /// The shared dossier repository
        /// </summary>
        private readonly ISharedDossierRepository _sharedDossierRepository;

        /// <summary>
        /// The homepage awareness repository
        /// </summary>
        private readonly IHomepageAwarenessRepository _homepageAwarenessRepository;

        /// <summary>
        /// The homepage dossier repository
        /// </summary>
        private readonly IHomepageDossierRepository _homepageDossierRepository;

        /// <summary>
        /// The homepage template awareness repository
        /// </summary>
        private readonly IHomepageTemplateAwarenessRepository _homepageTemplateAwarenessRepository;

        /// <summary>
        /// The homepage template dossier repository
        /// </summary>
        private readonly IHomepageTemplateDossierRepository _homepageTemplateDossierRepository;

        /// <summary>
        /// The homepage template repository
        /// </summary>
        private readonly IHomepageTemplateRepository _homepageTemplateRepository;

        /// <summary>
        /// The homepage template source repository
        /// </summary>
        private readonly IHomepageTemplateSourceRepository _homepageTemplateSourceRepository;

        /// <summary>
        /// The share homepage template department repository
        /// </summary>
        private readonly IShareHomepageTemplateDepartmentRepository _shareHomepageTemplateDepartmentRepository;

        /// <summary>
        /// The share homepage template individual repository
        /// </summary>
        private readonly IShareHomepageTemplateIndividualRepository _shareHomepageTemplateIndividualRepository;

        /// <summary>
        /// The access rights details repository
        /// </summary>
        private readonly IAccessRightsDetailsRepository _accessRightsDetailsRepository;

        /// <summary>
        /// The recent search repository
        /// </summary>
        private readonly IRecentSearchRepository _recentSearchRepository;

        /// <summary>
        /// The user access repository
        /// </summary>
        private readonly IUserAccessRepository _userAccessRepository;

        /// <summary>
        /// The company site access repository
        /// </summary>
        private readonly ICompanySiteAccessRepository _companySiteAccessRepository;

        /// <summary>
        /// The feature user access repository
        /// </summary>
        private readonly IFeatureUserAccessRepository _featureUserAccessRepository;

        /// <summary>
        /// The feature role access repository
        /// </summary>
        private readonly IFeatureRoleAccessRepository _featureRoleAccessRepository;

        /// <summary>
        /// The homepage widget position repository
        /// </summary>
        private readonly IHomepageWidgetPositionRepository _homepageWidgetPositionRepository;

        /// <summary>
        /// The homepage RSS feed repository
        /// </summary>
        private readonly IHomepageRssFeedRepository _homepageRssFeedRepository;

        /// <summary>
        /// The homepage RSS feed repository
        /// </summary>
        private readonly IHomepageTemplateRssRepository _homepageTemplateRssRepository;

        /// <summary>
        /// The homepage bronnen repository
        /// </summary>
        private readonly IHomepageBronnenRepository _homepageBronnenRepository;

        /// <summary>
        /// The custom link repository
        /// </summary>
        private readonly IHomepageTemplateCustomLinkRepository _homepageTemplateCustomLinkRepository;

        /// <summary>
        /// The publisher repository.
        /// </summary>
        private readonly IPublisherRepository _publisherRepository;

        /// <summary>
        /// The homepage knowhow filter repository
        /// </summary>
        private readonly IHomepageKnowhowFilterRepository _homepageKnowhowFilterRepository;

        /// <summary>
        /// The news letter repository
        /// </summary>
        private readonly INewsletterRecipientRepository _newsletterRecipientRepository;

        /// <summary>
        /// The news letter external repository
        /// </summary>
        private readonly INewsletterExternalRecipientRepository _newsletterExternalRecipientRepository;

        /// <summary>
        /// The Nps feedback campaign log repository
        /// </summary>
        private readonly INpsFeedbackCampaignLogRepository _npsFeedbackCampaignLogRepository;

        /// <summary>
        /// The dossier doc tag repository
        /// </summary>
        private readonly IDossierDocTagRepository _dossierDocTagRepository;

        /// <summary>
        /// The dossier note repository
        /// </summary>
        private readonly IDossierNoteRepository _dossierNoteRepository;

        /// <summary>
        /// The dossier header alert mapping repository
        /// </summary>
        private readonly IDossierHeaderAlertMappingRepository _dossierHeaderAlertMappingRepository;

        /// <summary>
        /// The dossier document repository
        /// </summary>
        private readonly IDossierDocRepository _dossierDocRepository;

        /// <summary>
        /// The dossier tag mapping repository
        /// </summary>
        private readonly IDossierTagMappingRepository _dossierTagMappingRepository;

        /// <summary>
        /// The dossier header repository
        /// </summary>
        private readonly IDossierHeaderRepository _dossierHeaderRepository;

        /// <summary>
        /// The share pre selection profile repository
        /// </summary>
        private readonly ISharePreSelectionProfileRepository _sharePreSelectionProfileRepository;

        /// <summary>
        /// The alert pre selection profile mapping repository
        /// </summary>
        private readonly IAlertPreSelectionProfileMappingRepository _alertPreSelectionProfileMappingRepository;

        /// <summary>
        /// The alert tag mapping repository
        /// </summary>
        private readonly IAlertTagMappingRepository _alertTagMappingRepository;

        /// <summary>
        /// The shared alert repository
        /// </summary>
        private readonly ISharedAlertRepository _sharedAlertRepository;

        /// <summary>
        /// The news access code repository
        /// </summary>
        private readonly INewsAccessCodeRepository _newsAccessCodeRepository;

        /// <summary>
        /// The news security role repository
        /// </summary>
        private readonly INewsSecurityRoleRepository _newsSecurityRoleRepository;

        /// <summary>
        /// The company statistics repository
        /// </summary>
        private readonly ICompanyStatisticsRepository _companyStatisticsRepository;

        /// <summary>
        /// The publisher sso URL prefix repository
        /// </summary>
        private readonly IPublisherSsoUrlPrefixRepository _publisherSsoUrlPrefixRepository;

        /// <summary>
        /// The external dossier email domain whitelist repository
        /// </summary>
        private readonly IExternalDossierEmailDomainWhitelistRepository _externalDossierEmailDomainWhitelistRepository;

        /// <summary>
        /// The book reading lock repository
        /// </summary>
        private readonly IBookReadingLockRepository _bookReadingLockRepository;

        /// <summary>
        /// The document bookmark repository
        /// </summary>
        private readonly IDocumentBookmarkRepository _documentBookmarkRepository;

        /// <summary>
        /// The help center feedback repository
        /// </summary>
        private readonly IHelpCenterFeedbackRepository _helpCenterFeedbackRepository;

        /// <summary>
        /// The book contract repository
        /// </summary>
        private readonly IBookContractRepository _bookContractRepository;

        /// <summary>
        /// The library credit repository
        /// </summary>
        private readonly ILibraryCreditRepository _libraryCreditRepository;

        /// <summary>
        /// The library credit transaction repository
        /// </summary>
        private readonly ILibraryCreditTransactionRepository _libraryCreditTransactionRepository;

        /// <summary>
        /// The book purchase credit transaction mapping repository
        /// </summary>
        private readonly IBookPurchaseCreditTransactionMappingRepository _bookPurchaseCreditTransactionMappingRepository;

        /// <summary>
        /// The library book repository
        /// </summary>
        private readonly ILibraryBookRepository _libraryBookRepository;

        /// <summary>
        /// The library catalog repository
        /// </summary>
        private readonly ILibraryCatalogRepository _libraryCatalogRepository;

        /// <summary>
        /// The content API publisher access repository
        /// </summary>
        private readonly IContentApiPublisherAccessRepository _contentApiPublisherAccessRepository;

        /// <summary>
        /// The content API whitelisted ip address repository
        /// </summary>
        private readonly IContentApiWhitelistedIpAddressRepository _contentApiWhitelistedIpAddressRepository;

        /// <summary>
        /// The awareness sent repository
        /// </summary>
        private readonly IAwarenessSentRepository _awarenessSentRepository;

        /// <summary>
        /// The homepage template widget position repository
        /// </summary>
        private readonly IHomepageTemplateWidgetPositionRepository _homepageTemplateWidgetPositionRepository;

        /// <summary>
        /// The homepage library catalog repository
        /// </summary>
        private readonly IHomepageLibraryCatalogRepository _homepageLibraryCatalogRepository;

        /// <summary>
        /// The NPS feedback campaign repository
        /// </summary>
        private readonly INpsFeedbackCampaignRepository _npsFeedbackCampaignRepository;

        /// <summary>
        /// The NPS feedback campaign statistic repository
        /// </summary>
        private readonly INpsFeedbackCampaignStatisticRepository _npsFeedbackCampaignStatisticRepository;

        /// <summary>
        /// The company language access repository
        /// </summary>
        private readonly ICompanyLanguageAccessRepository _companyLanguageAccessRepository;

        /// <summary>
        /// The library catalog topic repository
        /// </summary>
        private readonly ILibraryCatalogTopicRepository _libraryCatalogTopicRepository;

        /// <summary>
        /// The bookshop basket repository
        /// </summary>
        private readonly IBookshopBasketRepository _bookshopBasketRepository;

        /// <summary>
        /// The notification repository
        /// </summary>
        private readonly INotificationRepository _notificationRepository;

        /// <summary>
        /// The citation acknowledgment repository
        /// </summary>
        private readonly ICitationAcknowledgmentRepository _citationAcknowledgmentRepository;

        /// <summary>
        /// The user field repository
        /// </summary>
        private readonly IUserFieldRepository _userFieldRepository;

        /// <summary>
        /// The user professional role repository
        /// </summary>
        private readonly IUserProfessionalRoleRepository _userProfessionalRoleRepository;

        /// <summary>
        /// The document annotation repository
        /// </summary>
        private readonly IDocumentAnnotationRepository _documentAnnotationRepository;

        /// <summary>
        /// The document annotation highlighted text repository
        /// </summary>
        private readonly IDocumentAnnotationHighlightedTextRepository _documentAnnotationHighlightedTextRepository;

        /// <summary>
        /// The bookshop book purchase questionnaire repository
        /// </summary>
        private readonly IBookshopBookPurchaseQuestionnaireRepository _bookshopBookPurchaseQuestionnaireRepository;

        /// <summary>
        /// The internal content repository
        /// </summary>
        private readonly IInternalContentRepository _internalContentRepository;

        #endregion

        #region Properties

        /// <summary>
        /// Gets the homepage template widget position repository.
        /// </summary>
        /// <value>
        /// The homepage template widget position repository.
        /// </value>
        public IHomepageTemplateWidgetPositionRepository HomepageTemplateWidgetPositionRepository
        {
            get { return _homepageTemplateWidgetPositionRepository; }
        }

        /// <summary>
        /// Gets the document bookmark repository.
        /// </summary>
        /// <value>
        /// The document bookmark repository.
        /// </value>
        public IDocumentBookmarkRepository DocumentBookmarkRepository
        {
            get { return _documentBookmarkRepository; }
        }

        /// <summary>
        /// Gets the i book reading lock repository.
        /// </summary>
        /// <value>
        /// The i book reading lock repository.
        /// </value>
        public IBookReadingLockRepository BookReadingLockRepository
        {
            get { return _bookReadingLockRepository; }
        }

        /// <summary>
        /// Gets the news access code repository.
        /// </summary>
        /// <value>
        /// The news access code repository.
        /// </value>
        public INewsAccessCodeRepository NewsAccessCodeRepository
        {
            get { return _newsAccessCodeRepository; }
        }

        /// <summary>
        /// Gets the news security role repository.
        /// </summary>
        /// <value>
        /// The news security role repository.
        /// </value>
        public INewsSecurityRoleRepository NewsSecurityRoleRepository
        {
            get { return _newsSecurityRoleRepository; }
        }

        /// <summary>
        /// Gets the company statistics repository.
        /// </summary>
        /// <value>
        /// The company statistics repository.
        /// </value>
        public ICompanyStatisticsRepository CompanyStatisticsRepository
        {
            get { return _companyStatisticsRepository; }
        }

        /// <summary>
        /// Gets the publisher sso URL prefix repository.
        /// </summary>
        /// <value>
        /// The publisher sso URL prefix repository.
        /// </value>
        public IPublisherSsoUrlPrefixRepository PublisherSsoUrlPrefixRepository
        {
            get { return _publisherSsoUrlPrefixRepository; }
        }

        /// <summary>
        /// Gets the external dossier email domain whitelist repository.
        /// </summary>
        /// <value>
        /// The external dossier email domain whitelist repository.
        /// </value>
        public IExternalDossierEmailDomainWhitelistRepository ExternalDossierEmailDomainWhitelistRepository
        {
            get { return _externalDossierEmailDomainWhitelistRepository; }
        }

        /// <summary>
        /// Gets the alert pre selection profile mapping repository.
        /// </summary>
        /// <value>
        /// The alert pre selection profile mapping repository.
        /// </value>
        public IAlertPreSelectionProfileMappingRepository AlertPreSelectionProfileMappingRepository
        {
            get { return _alertPreSelectionProfileMappingRepository; }
        }

        /// <summary>
        /// Gets the alert tag mapping repository.
        /// </summary>
        /// <value>
        /// The alert tag mapping repository.
        /// </value>
        public IAlertTagMappingRepository AlertTagMappingRepository
        {
            get { return _alertTagMappingRepository; }
        }

        /// <summary>
        /// Gets the shared alert repository.
        /// </summary>
        /// <value>
        /// The shared alert repository.
        /// </value>
        public ISharedAlertRepository SharedAlertRepository
        {
            get { return _sharedAlertRepository; }
        }

        /// <summary>
        /// Gets the share pre selection profile repository.
        /// </summary>
        /// <value>
        /// The share pre selection profile repository.
        /// </value>
        public ISharePreSelectionProfileRepository SharePreSelectionProfileRepository
        {
            get { return _sharePreSelectionProfileRepository; }
        }

        /// <summary>
        /// Gets the dossier header repository.
        /// </summary>
        /// <value>
        /// The dossier header repository.
        /// </value>
        public IDossierHeaderRepository DossierHeaderRepository
        {
            get { return _dossierHeaderRepository; }
        }

        /// <summary>
        /// Gets the dossier tag mapping repository.
        /// </summary>
        /// <value>
        /// The dossier tag mapping repository.
        /// </value>
        public IDossierTagMappingRepository DossierTagMappingRepository
        {
            get { return _dossierTagMappingRepository; }
        }

        /// <summary>
        /// Gets the dossier document repository.
        /// </summary>
        /// <value>
        /// The dossier document repository.
        /// </value>
        public IDossierDocRepository DossierDocRepository
        {
            get { return _dossierDocRepository; }
        }

        /// <summary>
        /// Gets the dossier header alert mapping repository.
        /// </summary>
        /// <value>
        /// The dossier header alert mapping repository.
        /// </value>
        public IDossierHeaderAlertMappingRepository DossierHeaderAlertMappingRepository
        {
            get { return _dossierHeaderAlertMappingRepository; }
        }

        /// <summary>
        /// Gets the dossier note repository.
        /// </summary>
        /// <value>
        /// The dossier note repository.
        /// </value>
        public IDossierNoteRepository DossierNoteRepository
        {
            get { return _dossierNoteRepository; }
        }

        /// <summary>
        /// Gets the dossier document tag repository.
        /// </summary>
        /// <value>
        /// The dossier document tag repository.
        /// </value>
        public IDossierDocTagRepository DossierDocTagRepository
        {
            get { return _dossierDocTagRepository; }
        }

        /// <summary>
        /// Gets the news letter external repository.
        /// </summary>
        /// <value>
        /// The news letter external repository.
        /// </value>
        public INewsletterExternalRecipientRepository NewsletterExternalRecipientRepository
        {
            get { return _newsletterExternalRecipientRepository; }
        }

        /// <summary>
        /// Gets the news letter repository.
        /// </summary>
        /// <value>
        /// The news letter repository.
        /// </value>
        public INewsletterRecipientRepository NewsletterRecipientRepository
        {
            get { return _newsletterRecipientRepository; }
        }

        /// <summary>
        /// Gets the website tour repository.
        /// </summary>
        /// <value>
        /// The website tour repository.
        /// </value>
        public ISourceAccessRightsChangeRepository SourceAccessRightsChangeRepository
        {
            get { return _selfSourceAccessRightsChangeRepository; }
        }

        /// <summary>
        /// Gets the website tour repository.
        /// </summary>
        /// <value>
        /// The website tour repository.
        /// </value>
        public IWebsiteTourRepository WebsiteTourRepository
        {
            get { return _selfWebsiteTourRepository; }
        }

        /// <summary>
        /// Gets the news repository.
        /// </summary>
        /// <value>
        /// The news repository.
        /// </value>
        public INewsRepository NewsRepository
        {
            get { return _selfNewsRepository; }
        }

        /// <summary>
        /// Gets the news user mapping repository.
        /// </summary>
        /// <value>
        /// The news user mapping repository.
        /// </value>
        public INewsUserMappingRepository NewsUserMappingRepository
        {
            get { return _newsUserMappingRepository; }
        }

        /// <summary>
        /// Gets the news language mapping repository.
        /// </summary>
        /// <value>
        /// The news language mapping repository.
        /// </value>
        public INewsLanguageMappingRepository NewsLanguageMappingRepository
        {
            get { return _newsLanguageMappingRepository; }
        }

        /// <summary>
        /// Gets the sync program registration code repository.
        /// </summary>
        /// <value>
        /// The sync program registration code repository.
        /// </value>
        public ISyncProgramRegistrationCodeRepository SyncProgramRegistrationCodeRepository
        {
            get { return _selfSyncProgramRegistrationCodeRepository; }
        }

        /// <summary>
        /// Gets the knowhow customer repository.
        /// </summary>
        /// <value>
        /// The knowhow customer repository.
        /// </value>
        public IKnowhowCustomerRepository KnowhowCustomerRepository
        {
            get { return _selfKnowhowCustomerRepository; }
        }

        /// <summary>
        /// Gets the custom link repository.
        /// </summary>
        /// <value>
        /// The application custom link repository.
        /// </value>
        public IHomepageCustomLinkRepository CustomLinkRepository
        {
            get { return _selfCustomLinkRepository; }
        }

        /// <summary>
        /// Gets the customer sso repository.
        /// </summary>
        /// <value>
        /// The application customer sso repository.
        /// </value>
        public ICustomerSsoConfigurationRepository CustomerSsoConfigurationRepository
        {
            get { return _selfCustomerSsoConfigurationRepository; }
        }

        /// <summary>
        /// Gets the company sso repository.
        /// </summary>
        /// <value>
        /// The application company sso repository.
        /// </value>
        public ICompanySsoRepository CompanySsoRepository
        {
            get { return _selfCompanySsoRepository; }
        }

        /// <summary>
        /// Gets the book purchase repository.
        /// </summary>
        /// <value>
        /// The application  book purchase repository.
        /// </value>
        public IBookPurchaseRepository BookPurchaseRepository
        {
            get { return _selfBookPurchaseRepository; }
        }

        /// <summary>
        /// Gets the book license repository.
        /// </summary>
        /// <value>
        /// The application  book license repository.
        /// </value>
        public IBookLicenseRepository BookLicenseRepository
        {
            get { return _selfBookLicenseRepository; }
        }

        /// <summary>
        /// Gets the application publisher contract repository.
        /// </summary>
        /// <value>
        /// The application  publisher contract repository.
        /// </value>
        public IPubTitleContractRepository PubTitleContractRepository
        {
            get { return _selfPubTitleContractRepository; }
        }

        /// <summary>
        /// Gets the application publisher contract repository.
        /// </summary>
        /// <value>
        /// The application  publisher contract repository.
        /// </value>
        public IPublisherContractRepository PublisherContractRepository
        {
            get { return _selfPublisherContractRepository; }
        }

        /// <summary>
        /// Gets the application excluded public source repository.
        /// </summary>
        /// <value>
        /// The application  excluded public source repository.
        /// </value>
        public IInternalDocumentSourceRepository InternalDocumentSourceRepository
        {
            get { return _selfInternalDocumentSourceRepository; }
        }

        /// <summary>
        /// Gets the application excluded public source repository.
        /// </summary>
        /// <value>
        /// The application  excluded public source repository.
        /// </value>
        public IExcludedPublicSourceRepository ExcludedPublicSourceRepository
        {
            get { return _selfExcludedPublicSourceRepository; }
        }

        /// <summary>
        /// Gets the application access code repository.
        /// </summary>
        /// <value>
        /// The application  access code repository.
        /// </value>
        public IAccessCodeRepository AccessCodeRepository
        {
            get { return _accessCodeRepository; }
        }

        /// <summary>
        /// Gets the application user role repository.
        /// </summary>
        /// <value>
        /// The application user role repository.
        /// </value>
        public IAppUserRoleRepository AppUserRoleRepository
        {
            get { return _appUserRoleRepository; }
        }

        /// <summary>
        /// Gets the user preferences repository.
        /// </summary>
        /// <value>
        /// The user preferences repository.
        /// </value>
        public IUserPreferencesRepository UserPreferencesRepository
        {
            get { return _userPreferencesRepository; }
        }

        /// <summary>
        /// Gets the user preferences repository.
        /// </summary>
        /// <value>
        /// The user preferences repository.
        /// </value>
        public IDossierRepository DossierRepository
        {
            get { return _userDossierRepository; }
        }

        /// <summary>
        /// Gets the user level access repository.
        /// </summary>
        /// <value>
        /// The user level access repository.
        /// </value>
        public IUserLevelAccessRepository UserLevelAccessRepository
        {
            get { return _userLevelAccessRepository; }
        }

        /// <summary>
        /// Gets the user preferences repository.
        /// </summary>
        /// <value>
        /// The user preferences repository.
        /// </value>
        public IAlertRepository AlertRepository
        {
            get { return _userAlertRepository; }
        }

        /// <summary>
        /// Gets the company access repository.
        /// </summary>
        /// <value>
        /// The company access repository.
        /// </value>
        public ICompanyAccessRepository CompanyAccessRepository
        {
            get { return _companyAccessRepository; }
        }

        /// <summary>
        /// Gets the company repository.
        /// </summary>
        /// <value>
        /// The company repository.
        /// </value>
        public ICompanyRepository CompanyRepository
        {
            get { return _companyRepository; }
        }

        /// <summary>
        /// Gets the company sso saml data repository.
        /// </summary>
        /// <value>
        /// The company sso saml data repository.
        /// </value>
        public ICompanySsoSamlDataRepository CompanySsoSamlDataRepository
        {
            get { return _companySsoSamlDataRepository; }
        }

        /// <summary>
        /// Gets the customer email suffix repository.
        /// </summary>
        /// <value>
        /// The customer email suffix repository.
        /// </value>
        public ICustomerEmailSuffixRepository CustomerEmailSuffixRepository
        {
            get { return _customerEmailSuffixRepository; }
        }

        /// <summary>
        /// Gets the customer ip repository.
        /// </summary>
        /// <value>
        /// The customer ip repository.
        /// </value>
        public ICustomerIpRepository CustomerIpRepository
        {
            get { return _customerIpRepository; }
        }

        /// <summary>
        /// Gets the self service email suffix repository.
        /// </summary>
        /// <value>
        /// The self service email suffix repository.
        /// </value>
        public ISelfServiceEmailSuffixRepository SelfServiceEmailSuffixRepository
        {
            get { return _selfServiceEmailSuffixRepository; }
        }

        /// <summary>
        /// Gets the recently viewed company repository.
        /// </summary>
        /// <value>
        /// The recently viewed company repository.
        /// </value>
        public IRecentlyViewedCompanyRepository RecentlyViewedCompanyRepository
        {
            get { return _recentlyViewedCompanyRepository; }
        }

        /// <summary>
        /// Gets the pre selection profiles repository.
        /// </summary>
        /// <value>
        /// The pre selection profiles repository.
        /// </value>
        public IPreSelectionProfilesRepository PreSelectionProfilesRepository
        {
            get { return _userPreSelectionProfilesRepository; }
        }

        /// <summary>
        /// Gets the shared dossier repository.
        /// </summary>
        /// <value>
        /// The shared dossier repository.
        /// </value>
        public ISharedDossierRepository SharedDossierRepository
        {
            get { return _sharedDossierRepository; }
        }

        /// <summary>
        /// Gets the homepage awareness repository.
        /// </summary>
        /// <value>
        /// The homepage awareness repository.
        /// </value>
        public IHomepageAwarenessRepository HomepageAwarenessRepository
        {
            get { return _homepageAwarenessRepository; }
        }

        /// <summary>
        /// Gets the homepage dossier repository.
        /// </summary>
        /// <value>
        /// The homepage dossier repository.
        /// </value>
        public IHomepageDossierRepository HomepageDossierRepository
        {
            get { return _homepageDossierRepository; }
        }

        /// <summary>
        /// Gets the homepage template awareness repository.
        /// </summary>
        /// <value>
        /// The homepage template awareness repository.
        /// </value>
        public IHomepageTemplateAwarenessRepository HomepageTemplateAwarenessRepository
        {
            get { return _homepageTemplateAwarenessRepository; }
        }

        /// <summary>
        /// Gets the homepage template dossier repository.
        /// </summary>
        /// <value>
        /// The homepage template dossier repository.
        /// </value>
        public IHomepageTemplateDossierRepository HomepageTemplateDossierRepository
        {
            get { return _homepageTemplateDossierRepository; }
        }

        /// <summary>
        /// Gets the homepage template repository.
        /// </summary>
        /// <value>
        /// The homepage template repository.
        /// </value>
        public IHomepageTemplateRepository HomepageTemplateRepository
        {
            get { return _homepageTemplateRepository; }
        }

        /// <summary>
        /// Gets the homepage template source repository.
        /// </summary>
        /// <value>
        /// The homepage template source repository.
        /// </value>
        public IHomepageTemplateSourceRepository HomepageTemplateSourceRepository
        {
            get { return _homepageTemplateSourceRepository; }
        }

        /// <summary>
        /// Gets the share homepage template department repository.
        /// </summary>
        /// <value>
        /// The share homepage template department repository.
        /// </value>
        public IShareHomepageTemplateDepartmentRepository ShareHomepageTemplateDepartmentRepository
        {
            get { return _shareHomepageTemplateDepartmentRepository; }
        }

        /// <summary>
        /// Gets the share homepage template individual repository.
        /// </summary>
        /// <value>
        /// The share homepage template individual repository.
        /// </value>
        public IShareHomepageTemplateIndividualRepository ShareHomepageTemplateIndividualRepository
        {
            get { return _shareHomepageTemplateIndividualRepository; }
        }

        /// <summary>
        /// Gets the access rights details repository.
        /// </summary>
        /// <value>
        /// The access rights details repository.
        /// </value>
        public IAccessRightsDetailsRepository AccessRightsDetailsRepository
        {
            get { return _accessRightsDetailsRepository; }
        }

        /// <summary>
        /// Gets the application user repository.
        /// </summary>
        /// <value>
        /// The application user repository.
        /// </value>
        public IAppUserRepository AppUserRepository
        {
            get { return _appUserRepository; }
        }

        /// <summary>
        /// Gets the recent search repository.
        /// </summary>
        /// <value>
        /// The recent search repository.
        /// </value>
        public IRecentSearchRepository RecentSearchRepository
        {
            get { return _recentSearchRepository; }
        }

        /// <summary>
        /// Gets the user access repository.
        /// </summary>
        /// <value>
        /// The user access repository.
        /// </value>
        public IUserAccessRepository UserAccessRepository
        {
            get { return _userAccessRepository; }
        }

        /// <summary>
        /// Gets the company site access repository.
        /// </summary>
        /// <value>
        /// The company site access repository.
        /// </value>
        public ICompanySiteAccessRepository CompanySiteAccessRepository
        {
            get { return _companySiteAccessRepository; }
        }

        /// <summary>
        /// Gets the customer sso details repository.
        /// </summary>
        /// <value>
        /// The customer sso details repository.
        /// </value>
        public ICustomerSsoDetailsRepository CustomerSsoDetailsRepository
        {
            get { return _customerSsoDetailsRepository; }
        }

        /// <summary>
        /// Gets the feature user access repository.
        /// </summary>
        /// <value>
        /// The feature user access repository.
        /// </value>
        public IFeatureUserAccessRepository FeatureUserAccessRepository
        {
            get { return _featureUserAccessRepository; }
        }

        /// <summary>
        /// Gets the feature role access repository.
        /// </summary>
        /// <value>
        /// The feature role access repository.
        /// </value>
        public IFeatureRoleAccessRepository FeatureRoleAccessRepository
        {
            get { return _featureRoleAccessRepository; }
        }

        /// <summary>
        /// Gets the homepage widget position repository.
        /// </summary>
        /// <value>
        /// The homepage widget position repository.
        /// </value>
        public IHomepageWidgetPositionRepository HomepageWidgetPositionRepository
        {
            get { return _homepageWidgetPositionRepository; }
        }

        /// <summary>
        /// Gets the homepage RSS feed repository.
        /// </summary>
        /// <value>
        /// The homepage RSS feed repository.
        /// </value>
        public IHomepageRssFeedRepository HomepageRssFeedRepository
        {
            get { return _homepageRssFeedRepository; }
        }

        /// <summary>
        /// Gets the homepage RSS feed repository.
        /// </summary>
        /// <value>
        /// The homepage RSS feed repository.
        /// </value>
        public IHomepageTemplateRssRepository HomepageTemplateRssRepository
        {
            get { return _homepageTemplateRssRepository; }
        }

        /// <summary>
        /// Gets the homepage bronnen repository.
        /// </summary>
        /// <value>
        /// The homepage bronnen repository.
        /// </value>
        public IHomepageBronnenRepository HomepageBronnenRepository
        {
            get { return _homepageBronnenRepository; }
        }

        /// <summary>
        /// Gets the custom link repository.
        /// </summary>
        /// <value>
        /// The custom link repository.
        /// </value>
        public IHomepageTemplateCustomLinkRepository HomepageTemplateCustomLinkRepository
        {
            get { return _homepageTemplateCustomLinkRepository; }
        }

        /// <summary>
        /// Gets the publisher repository.
        /// </summary>
        /// <value>
        /// The publisher repository.
        /// </value>
        public IPublisherRepository PublisherRepository
        {
            get { return _publisherRepository; }
        }

        /// <summary>
        /// Gets the homepage knowhow filter repository.
        /// </summary>
        /// <value>
        /// The homepage knowhow filter repository.
        /// </value>
        public IHomepageKnowhowFilterRepository HomepageKnowhowFilterRepository
        {
            get { return _homepageKnowhowFilterRepository; }
        }

        /// <summary>
        /// Gets the Nps recording log repository.
        /// </summary>
        /// <value>
        /// The Nps recording log repository.
        /// </value>
        public INpsFeedbackCampaignLogRepository NpsFeedbackCampaignLogRepository
        {
            get { return _npsFeedbackCampaignLogRepository; }
        }

        /// <summary>
        /// Gets the help center feedback repository.
        /// </summary>
        /// <value>
        /// The help center feedback repository.
        /// </value>
        public IHelpCenterFeedbackRepository HelpCenterFeedbackRepository
        {
            get { return _helpCenterFeedbackRepository; }
        }

        /// <summary>
        /// Gets the book contract repository.
        /// </summary>
        /// <value>
        /// The book contract repository.
        /// </value>
        public IBookContractRepository BookContractRepository
        {
            get { return _bookContractRepository; }
        }

        /// <summary>
        /// Gets the library credit repository.
        /// </summary>
        /// <value>
        /// The library credit repository.
        /// </value>
        public ILibraryCreditRepository LibraryCreditRepository
        {
            get { return _libraryCreditRepository; }
        }

        /// <summary>
        /// Gets the library credit transaction repository.
        /// </summary>
        /// <value>
        /// The library credit transaction repository.
        /// </value>
        public ILibraryCreditTransactionRepository LibraryCreditTransactionRepository
        {
            get { return _libraryCreditTransactionRepository; }
        }

        /// <summary>
        /// Gets the book purchase credit transaction mapping repository.
        /// </summary>
        /// <value>
        /// The book purchase credit transaction mapping repository.
        /// </value>
        public IBookPurchaseCreditTransactionMappingRepository BookPurchaseCreditTransactionMappingRepository
        {
            get { return _bookPurchaseCreditTransactionMappingRepository; }
        }

        /// <summary>
        /// Gets the library book repository.
        /// </summary>
        /// <value>
        /// The library book repository.
        /// </value>
        public ILibraryBookRepository LibraryBookRepository => _libraryBookRepository;

        /// <summary>
        /// Gets the library catalog repository.
        /// </summary>
        /// <value>
        /// The library catalog repository.
        /// </value>
        public ILibraryCatalogRepository LibraryCatalogRepository => _libraryCatalogRepository;

        /// <summary>
        /// Gets the content API publisher access repository.
        /// </summary>
        /// <value>
        /// The content API publisher access repository.
        /// </value>
        public IContentApiPublisherAccessRepository ContentApiPublisherAccessRepository => _contentApiPublisherAccessRepository;

        /// <summary>
        /// Gets the content API whitelisted ip address repository.
        /// </summary>
        /// <value>
        /// The content API whitelisted ip address repository.
        /// </value>
        public IContentApiWhitelistedIpAddressRepository ContentApiWhitelistedIpAddressRepository => _contentApiWhitelistedIpAddressRepository;

        /// <summary>
        /// Gets the awareness sent repository.
        /// </summary>
        /// <value>
        /// The awareness sent repository.
        /// </value>
        public IAwarenessSentRepository AwarenessSentRepository => _awarenessSentRepository;

        /// <summary>
        /// Gets the homepage awareness repository.
        /// </summary>
        /// <value>
        /// The homepage awareness repository.
        /// </value>
        public IHomepageLibraryCatalogRepository HomepageLibraryCatalogRepository
        {
            get { return _homepageLibraryCatalogRepository; }
        }

        /// <summary>
        /// Gets the NPS feedback campaign repository.
        /// </summary>
        /// <value>
        /// The NPS feedback campaign repository.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
        public INpsFeedbackCampaignRepository NpsFeedbackCampaignRepository => _npsFeedbackCampaignRepository;

        /// <summary>
        /// Gets the NPS feedback campaign statistic repository.
        /// </summary>
        /// <value>
        /// The NPS feedback campaign statistic repository.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
        public INpsFeedbackCampaignStatisticRepository NpsFeedbackCampaignStatisticRepository => _npsFeedbackCampaignStatisticRepository;

        /// <summary>
        /// Gets the company language access repository.
        /// </summary>
        /// <value>
        /// The company language access repository.
        /// </value>
        public ICompanyLanguageAccessRepository CompanyLanguageAccessRepository => _companyLanguageAccessRepository;

        /// <summary>
        /// Gets the library catalog topic repository.
        /// </summary>
        /// <value>
        /// The library catalog topic repository.
        /// </value>
        public ILibraryCatalogTopicRepository LibraryCatalogTopicRepository => _libraryCatalogTopicRepository;

        /// <summary>
        /// Gets the bookshop basket repository.
        /// </summary>
        /// <value>
        /// The bookshop basket repository.
        /// </value>
        public IBookshopBasketRepository BookshopBasketRepository => _bookshopBasketRepository;

        /// <summary>
        /// Gets the notification repository.
        /// </summary>
        /// <value>
        /// The notification repository.
        /// </value>
        public INotificationRepository NotificationRepository => _notificationRepository;

        /// <summary>
        /// Gets the citation acknowledgment repository.
        /// </summary>
        /// <value>
        /// The citation acknowledgment repository.
        /// </value>
        public ICitationAcknowledgmentRepository CitationAcknowledgmentRepository => _citationAcknowledgmentRepository;

        /// <summary>
        /// Gets the user field repository.
        /// </summary>
        /// <value>
        /// The user field repository.
        /// </value>
        public IUserFieldRepository UserFieldRepository => _userFieldRepository;

        /// <summary>
        /// Gets the user professional role repository.
        /// </summary>
        /// <value>
        /// The user professional role repository.
        /// </value>
        public IUserProfessionalRoleRepository UserProfessionalRoleRepository => _userProfessionalRoleRepository;

        /// <summary>
        /// Gets the document annotation repository.
        /// </summary>
        /// <value>
        /// The document annotation repository.
        /// </value>
        public IDocumentAnnotationRepository DocumentAnnotationRepository => _documentAnnotationRepository;

        /// <summary>
        /// Gets the bookshop book purchase questionnaire repository.
        /// </summary>
        /// <value>
        /// The bookshop book purchase questionnaire repository.
        /// </value>
        public IBookshopBookPurchaseQuestionnaireRepository BookshopBookPurchaseQuestionnaireRepository => _bookshopBookPurchaseQuestionnaireRepository;

        /// <summary>
        /// Gets the internal content repository.
        /// </summary>
        /// <value>
        /// The internal content repository.
        /// </value>
        public IInternalContentRepository InternalContentRepository => _internalContentRepository;

        /// <summary>
        /// Gets the document annotation highlighted text repository.
        /// </summary>
        /// <value>
        /// The document annotation highlighted text repository.
        /// </value>
        public IDocumentAnnotationHighlightedTextRepository DocumentAnnotationHighlightedTextRepository => _documentAnnotationHighlightedTextRepository;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="CompanyCleanupUnitOfWork"/> class.
        /// </summary>
        /// <param name="appUserRepository">The application user repository.</param>
        /// <param name="customerSsoDetailsRepository">The customer sso details repository.</param>
        /// <param name="companyRepository">The company repository.</param>
        /// <param name="appUserRoleRepository">The application user role repository.</param>
        /// <param name="userPreferencesRepository">The user preferences repository.</param>
        /// <param name="userDossierRepository">The user dossier repository.</param>
        /// <param name="userAlertRepository">The user alert repository.</param>
        /// <param name="userPreSelectionProfilesRepository">The user pre selection profiles repository.</param>
        /// <param name="accessCodeRepository">The access code repository.</param>
        /// <param name="excludedPublicSourceRepository">The excluded public source repository.</param>
        /// <param name="internalDocumentSourceRepository">The internal document source repository.</param>
        /// <param name="publisherContractRepository">The publisher contract repository.</param>
        /// <param name="pubTitleContractRepository">The pub title contract repository.</param>
        /// <param name="bookLicenseRepository">The book license repository.</param>
        /// <param name="bookPurchaseRepository">The book purchase repository.</param>
        /// <param name="companySsoRepository">The company sso repository.</param>
        /// <param name="customerSsoConfigurationRepository">The customer sso configuration repository.</param>
        /// <param name="featureRoleAccessRepository">The feature role access repository.</param>
        /// <param name="customLinkRepository">The custom link repository.</param>
        /// <param name="knowhowCustomerRepository">The knowhow customer repository.</param>
        /// <param name="syncProgramRegistrationCodeRepository">The synchronize program registration code repository.</param>
        /// <param name="newsRepository">The news repository.</param>
        /// <param name="newsUserMappingRepository">The news user mapping repository.</param>
        /// <param name="websiteTourRepository">The website tour repository.</param>
        /// <param name="sourceAccessRightsChangeRepository">The source access rights change repository.</param>
        /// <param name="companyAccessRepository">The company access repository.</param>
        /// <param name="companySsoSamlDataRepository">The company sso saml data repository.</param>
        /// <param name="customerEmailSuffixRepository">The customer email suffix repository.</param>
        /// <param name="recentlyViewedCompanyRepository">The recently viewed company repository.</param>
        /// <param name="customerIpRepository">The customer ip repository.</param>
        /// <param name="selfServiceEmailSuffixRepository">The self service email suffix repository.</param>
        /// <param name="sharedDossierRepository">The shared dossier repository.</param>
        /// <param name="homepageAwarenessRepository">The homepage awareness repository.</param>
        /// <param name="homepageDossierRepository">The homepage dossier repository.</param>
        /// <param name="homepageTemplateAwarenessRepository">The homepage template awareness repository.</param>
        /// <param name="homepageTemplateDossierRepository">The homepage template dossier repository.</param>
        /// <param name="homepageTemplateRepository">The homepage template repository.</param>
        /// <param name="homepageTemplateSourceRepository">The homepage template source repository.</param>
        /// <param name="shareHomepageTemplateDepartmentRepository">The share homepage template department repository.</param>
        /// <param name="shareHomepageTemplateIndividualRepository">The share homepage template individual repository.</param>
        /// <param name="accessRightsDetailsRepository">The access rights details repository.</param>
        /// <param name="recentSearchRepository">The recent search repository.</param>
        /// <param name="userAccessRepository">The user access repository.</param>
        /// <param name="companySiteAccessRepository">The company site access repository.</param>
        /// <param name="featureUserAccessRepository">The feature user access repository.</param>
        /// <param name="homepageWidgetPositionRepository">The homepage widget position repository.</param>
        /// <param name="homepageRssFeedRepository">The homepage RSS feed repository.</param>
        /// <param name="homepageBronnenRepository">The homepage bronnen repository.</param>
        /// <param name="publisherRepository">The publisher repository.</param>
        /// <param name="homepageTemplateRssRepository">The homepage template RSS repository.</param>
        /// <param name="homepageTemplateCustomLinkRepository">The homepage template custom link repository.</param>
        /// <param name="homepageKnowhowFilterRepository">The homepage knowhow filter repository.</param>
        /// <param name="newsletterRecipientRepository">The newsletter recipient repository.</param>
        /// <param name="newsletterExternalRecipientRepository">The newsletter external recipient repository.</param>
        /// <param name="npsFeedbackCampaignLogRepository">The NPS feedback campaign log repository.</param>
        /// <param name="dossierDocTagRepository">The dossier document tag repository.</param>
        /// <param name="dossierNoteRepository">The dossier note repository.</param>
        /// <param name="dossierHeaderAlertMappingRepository">The dossier header alert mapping repository.</param>
        /// <param name="dossierDocRepository">The dossier document repository.</param>
        /// <param name="dossierTagMappingRepository">The dossier tag mapping repository.</param>
        /// <param name="dossierHeaderRepository">The dossier header repository.</param>
        /// <param name="sharePreSelectionProfileRepository">The share pre selection profile repository.</param>
        /// <param name="alertPreSelectionProfileMappingRepository">The alert pre selection profile mapping repository.</param>
        /// <param name="alertTagMappingRepository">The alert tag mapping repository.</param>
        /// <param name="sharedAlertRepository">The shared alert repository.</param>
        /// <param name="newsAccessCodeRepository">The news access code repository.</param>
        /// <param name="newsSecurityRoleRepository">The news security role repository.</param>
        /// <param name="companyStatisticsRepository">The company statistics repository.</param>
        /// <param name="publisherSsoUrlPrefixRepository">The publisher sso URL prefix repository.</param>
        /// <param name="externalDossierEmailDomainWhitelistRepository">The external dossier email domain whitelist repository.</param>
        /// <param name="documentBookmarkRepository">The document bookmark repository.</param>
        /// <param name="bookReadingLockRepository">The book reading lock repository.</param>
        /// <param name="helpCenterFeedbackRepository">The help center feedback repository.</param>
        /// <param name="bookContractRepository">The book contract repository.</param>
        /// <param name="libraryCreditRepository">The library credit repository.</param>
        /// <param name="libraryCreditTransactionRepository">The library credit transaction repository.</param>
        /// <param name="bookPurchaseCreditTransactionMappingRepository">The book purchase credit transaction mapping repository.</param>
        /// <param name="libraryBookRepository">The library book repository.</param>
        /// <param name="libraryCatalogRepository">The library catalog repository.</param>
        /// <param name="contentApiPublisherAccessRepository">The content API publisher access repository.</param>
        /// <param name="contentApiWhitelistedIpAddressRepository">The content API whitelisted ip address repository.</param>
        /// <param name="awarenessSentRepository">The awareness sent repository.</param>
        /// <param name="homepageTemplateWidgetPositionRepository">The homepage template widget position repository.</param>
        /// <param name="homepageLibraryCatalogRepository">The homepage library catalog repository.</param>
        /// <param name="npsFeedbackCampaignRepository">The NPS feedback campaign repository.</param>
        /// <param name="npsFeedbackCampaignStatisticRepository">The NPS feedback campaign statistic repository.</param>
        /// <param name="companyLanguageAccessRepository">The company language access repository.</param>
        /// <param name="libraryCatalogTopicRepository">The library catalog topic repository.</param>
        /// <param name="newsLanguageMappingRepository">The news language mapping repository.</param>
        /// <param name="userLevelAccessRepository">The user level access repository.</param>
        /// <param name="bookshopBasketRepository">The bookshop basket repository.</param>
        /// <param name="notificationRepository">The notification repository.</param>
        /// <param name="citationAcknowledgmentRepository">The citation acknowledgment repository.</param>
        /// <param name="userFieldRepository">The user field repository.</param>
        /// <param name="userProfessionalRoleRepository">The user professional role repository.</param>
        /// <param name="documentAnnotationRepository">The document annotation repository.</param>
        /// <param name="documentAnnotationHighlightedTextRepository">The document annotation highlighted text repository.</param>
        /// <param name="bookshopBookPurchaseQuestionnaireRepository">The bookshop book purchase questionnaire repository.</param>
        /// <param name="internalContentRepository">The internal content repository.</param>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "nps")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        public CompanyCleanupUnitOfWork(IAppUserRepository appUserRepository, ICustomerSsoDetailsRepository customerSsoDetailsRepository, ICompanyRepository companyRepository,
            IAppUserRoleRepository appUserRoleRepository, IUserPreferencesRepository userPreferencesRepository,
            IDossierRepository userDossierRepository, IAlertRepository userAlertRepository, IPreSelectionProfilesRepository userPreSelectionProfilesRepository, IAccessCodeRepository accessCodeRepository,
            IExcludedPublicSourceRepository excludedPublicSourceRepository, IInternalDocumentSourceRepository internalDocumentSourceRepository, IPublisherContractRepository publisherContractRepository,
            IPubTitleContractRepository pubTitleContractRepository, IBookLicenseRepository bookLicenseRepository,
            IBookPurchaseRepository bookPurchaseRepository, ICompanySsoRepository companySsoRepository, ICustomerSsoConfigurationRepository customerSsoConfigurationRepository, IFeatureRoleAccessRepository featureRoleAccessRepository, IHomepageCustomLinkRepository customLinkRepository,
            IKnowhowCustomerRepository knowhowCustomerRepository, ISyncProgramRegistrationCodeRepository syncProgramRegistrationCodeRepository, INewsRepository newsRepository, INewsUserMappingRepository newsUserMappingRepository,
            IWebsiteTourRepository websiteTourRepository, ISourceAccessRightsChangeRepository sourceAccessRightsChangeRepository,
            ICompanyAccessRepository companyAccessRepository,
            ICompanySsoSamlDataRepository companySsoSamlDataRepository, ICustomerEmailSuffixRepository customerEmailSuffixRepository, IRecentlyViewedCompanyRepository recentlyViewedCompanyRepository, ICustomerIpRepository customerIpRepository,
            ISelfServiceEmailSuffixRepository selfServiceEmailSuffixRepository, ISharedDossierRepository sharedDossierRepository,
            IHomepageAwarenessRepository homepageAwarenessRepository, IHomepageDossierRepository homepageDossierRepository, IHomepageTemplateAwarenessRepository homepageTemplateAwarenessRepository,
            IHomepageTemplateDossierRepository homepageTemplateDossierRepository, IHomepageTemplateRepository homepageTemplateRepository, IHomepageTemplateSourceRepository homepageTemplateSourceRepository,
            IShareHomepageTemplateDepartmentRepository shareHomepageTemplateDepartmentRepository, IShareHomepageTemplateIndividualRepository shareHomepageTemplateIndividualRepository,
            IAccessRightsDetailsRepository accessRightsDetailsRepository,
            IRecentSearchRepository recentSearchRepository, IUserAccessRepository userAccessRepository, ICompanySiteAccessRepository companySiteAccessRepository,
            IFeatureUserAccessRepository featureUserAccessRepository, IHomepageWidgetPositionRepository homepageWidgetPositionRepository, IHomepageRssFeedRepository homepageRssFeedRepository, IHomepageBronnenRepository homepageBronnenRepository, IPublisherRepository publisherRepository,
            IHomepageTemplateRssRepository homepageTemplateRssRepository, IHomepageTemplateCustomLinkRepository homepageTemplateCustomLinkRepository, IHomepageKnowhowFilterRepository homepageKnowhowFilterRepository, INewsletterRecipientRepository newsletterRecipientRepository, INewsletterExternalRecipientRepository newsletterExternalRecipientRepository,
            INpsFeedbackCampaignLogRepository npsFeedbackCampaignLogRepository, IDossierDocTagRepository dossierDocTagRepository, IDossierNoteRepository dossierNoteRepository, IDossierHeaderAlertMappingRepository dossierHeaderAlertMappingRepository,
            IDossierDocRepository dossierDocRepository, IDossierTagMappingRepository dossierTagMappingRepository, IDossierHeaderRepository dossierHeaderRepository, ISharePreSelectionProfileRepository sharePreSelectionProfileRepository,
            IAlertPreSelectionProfileMappingRepository alertPreSelectionProfileMappingRepository, IAlertTagMappingRepository alertTagMappingRepository, ISharedAlertRepository sharedAlertRepository,
            INewsAccessCodeRepository newsAccessCodeRepository, INewsSecurityRoleRepository newsSecurityRoleRepository, ICompanyStatisticsRepository companyStatisticsRepository,
            IPublisherSsoUrlPrefixRepository publisherSsoUrlPrefixRepository, IExternalDossierEmailDomainWhitelistRepository externalDossierEmailDomainWhitelistRepository,
            IDocumentBookmarkRepository documentBookmarkRepository, IBookReadingLockRepository bookReadingLockRepository, IHelpCenterFeedbackRepository helpCenterFeedbackRepository, IBookContractRepository bookContractRepository,
            ILibraryCreditRepository libraryCreditRepository, ILibraryCreditTransactionRepository libraryCreditTransactionRepository, IBookPurchaseCreditTransactionMappingRepository bookPurchaseCreditTransactionMappingRepository, ILibraryBookRepository libraryBookRepository, ILibraryCatalogRepository libraryCatalogRepository,
            IContentApiPublisherAccessRepository contentApiPublisherAccessRepository, IContentApiWhitelistedIpAddressRepository contentApiWhitelistedIpAddressRepository, IAwarenessSentRepository awarenessSentRepository, IHomepageTemplateWidgetPositionRepository homepageTemplateWidgetPositionRepository, IHomepageLibraryCatalogRepository homepageLibraryCatalogRepository,
            INpsFeedbackCampaignRepository npsFeedbackCampaignRepository, INpsFeedbackCampaignStatisticRepository npsFeedbackCampaignStatisticRepository, ICompanyLanguageAccessRepository companyLanguageAccessRepository, ILibraryCatalogTopicRepository libraryCatalogTopicRepository, INewsLanguageMappingRepository newsLanguageMappingRepository, IUserLevelAccessRepository userLevelAccessRepository, IBookshopBasketRepository bookshopBasketRepository,
            INotificationRepository notificationRepository, ICitationAcknowledgmentRepository citationAcknowledgmentRepository, IUserFieldRepository userFieldRepository, IUserProfessionalRoleRepository userProfessionalRoleRepository,
            IDocumentAnnotationRepository documentAnnotationRepository, IDocumentAnnotationHighlightedTextRepository documentAnnotationHighlightedTextRepository, IBookshopBookPurchaseQuestionnaireRepository bookshopBookPurchaseQuestionnaireRepository, IInternalContentRepository internalContentRepository)
        {
            _helpCenterFeedbackRepository = helpCenterFeedbackRepository;
            _documentBookmarkRepository = documentBookmarkRepository;
            _bookReadingLockRepository = bookReadingLockRepository;
            _appUserRepository = appUserRepository;
            _customerSsoDetailsRepository = customerSsoDetailsRepository;
            _companyRepository = companyRepository;
            _appUserRoleRepository = appUserRoleRepository;
            _userPreferencesRepository = userPreferencesRepository;
            _userDossierRepository = userDossierRepository;
            _userAlertRepository = userAlertRepository;
            _userPreSelectionProfilesRepository = userPreSelectionProfilesRepository;
            _accessCodeRepository = accessCodeRepository;
            _selfExcludedPublicSourceRepository = excludedPublicSourceRepository;
            _selfInternalDocumentSourceRepository = internalDocumentSourceRepository;
            _selfPublisherContractRepository = publisherContractRepository;
            _selfPubTitleContractRepository = pubTitleContractRepository;
            _selfBookLicenseRepository = bookLicenseRepository;
            _selfBookPurchaseRepository = bookPurchaseRepository;
            _selfCompanySsoRepository = companySsoRepository;
            _selfCustomerSsoConfigurationRepository = customerSsoConfigurationRepository;
            _featureRoleAccessRepository = featureRoleAccessRepository;
            _selfCustomLinkRepository = customLinkRepository;
            _selfKnowhowCustomerRepository = knowhowCustomerRepository;
            _selfSyncProgramRegistrationCodeRepository = syncProgramRegistrationCodeRepository;
            _selfNewsRepository = newsRepository;
            _newsUserMappingRepository = newsUserMappingRepository;
            _selfWebsiteTourRepository = websiteTourRepository;
            _selfSourceAccessRightsChangeRepository = sourceAccessRightsChangeRepository;
            _companyAccessRepository = companyAccessRepository;
            _companyRepository = companyRepository;
            _companySsoSamlDataRepository = companySsoSamlDataRepository;
            _customerEmailSuffixRepository = customerEmailSuffixRepository;
            _customerIpRepository = customerIpRepository;
            _selfServiceEmailSuffixRepository = selfServiceEmailSuffixRepository;
            _recentlyViewedCompanyRepository = recentlyViewedCompanyRepository;
            _sharedDossierRepository = sharedDossierRepository;
            _homepageAwarenessRepository = homepageAwarenessRepository;
            _homepageDossierRepository = homepageDossierRepository;
            _homepageTemplateAwarenessRepository = homepageTemplateAwarenessRepository;
            _homepageTemplateDossierRepository = homepageTemplateDossierRepository;
            _homepageTemplateRepository = homepageTemplateRepository;
            _homepageTemplateSourceRepository = homepageTemplateSourceRepository;
            _shareHomepageTemplateDepartmentRepository = shareHomepageTemplateDepartmentRepository;
            _shareHomepageTemplateIndividualRepository = shareHomepageTemplateIndividualRepository;
            _accessRightsDetailsRepository = accessRightsDetailsRepository;
            _appUserRepository = appUserRepository;
            _recentSearchRepository = recentSearchRepository;
            _userAccessRepository = userAccessRepository;
            _companySiteAccessRepository = companySiteAccessRepository;
            _customerSsoDetailsRepository = customerSsoDetailsRepository;
            _featureUserAccessRepository = featureUserAccessRepository;
            _featureRoleAccessRepository = featureRoleAccessRepository;
            _homepageWidgetPositionRepository = homepageWidgetPositionRepository;
            _homepageRssFeedRepository = homepageRssFeedRepository;
            _homepageBronnenRepository = homepageBronnenRepository;
            _selfCustomLinkRepository = customLinkRepository;
            _publisherRepository = publisherRepository;
            _homepageTemplateRssRepository = homepageTemplateRssRepository;
            _homepageTemplateCustomLinkRepository = homepageTemplateCustomLinkRepository;
            _homepageKnowhowFilterRepository = homepageKnowhowFilterRepository;
            _newsletterRecipientRepository = newsletterRecipientRepository;
            _newsletterExternalRecipientRepository = newsletterExternalRecipientRepository;
            _npsFeedbackCampaignLogRepository = npsFeedbackCampaignLogRepository;
            _dossierDocTagRepository = dossierDocTagRepository;
            _dossierNoteRepository = dossierNoteRepository;
            _dossierHeaderAlertMappingRepository = dossierHeaderAlertMappingRepository;
            _dossierDocRepository = dossierDocRepository;
            _dossierTagMappingRepository = dossierTagMappingRepository;
            _dossierHeaderRepository = dossierHeaderRepository;
            _sharePreSelectionProfileRepository = sharePreSelectionProfileRepository;
            _alertPreSelectionProfileMappingRepository = alertPreSelectionProfileMappingRepository;
            _alertTagMappingRepository = alertTagMappingRepository;
            _sharedAlertRepository = sharedAlertRepository;
            _newsAccessCodeRepository = newsAccessCodeRepository;
            _newsSecurityRoleRepository = newsSecurityRoleRepository;
            _companyStatisticsRepository = companyStatisticsRepository;
            _publisherSsoUrlPrefixRepository = publisherSsoUrlPrefixRepository;
            _externalDossierEmailDomainWhitelistRepository = externalDossierEmailDomainWhitelistRepository;
            _bookContractRepository = bookContractRepository;
            _libraryCreditRepository = libraryCreditRepository;
            _libraryCreditTransactionRepository = libraryCreditTransactionRepository;
            _bookPurchaseCreditTransactionMappingRepository = bookPurchaseCreditTransactionMappingRepository;
            _libraryBookRepository = libraryBookRepository;
            _libraryCatalogRepository = libraryCatalogRepository;
            _contentApiPublisherAccessRepository = contentApiPublisherAccessRepository;
            _contentApiWhitelistedIpAddressRepository = contentApiWhitelistedIpAddressRepository;
            _awarenessSentRepository = awarenessSentRepository;
            _homepageTemplateWidgetPositionRepository = homepageTemplateWidgetPositionRepository;
            _homepageLibraryCatalogRepository = homepageLibraryCatalogRepository;
            _npsFeedbackCampaignRepository = npsFeedbackCampaignRepository;
            _npsFeedbackCampaignStatisticRepository = npsFeedbackCampaignStatisticRepository;
            _companyLanguageAccessRepository = companyLanguageAccessRepository;
            _libraryCatalogTopicRepository = libraryCatalogTopicRepository;
            _newsLanguageMappingRepository = newsLanguageMappingRepository;
            _userLevelAccessRepository = userLevelAccessRepository;
            _bookshopBasketRepository = bookshopBasketRepository;
            _notificationRepository = notificationRepository;
            _citationAcknowledgmentRepository = citationAcknowledgmentRepository;
            _userFieldRepository = userFieldRepository;
            _userProfessionalRoleRepository = userProfessionalRoleRepository;
            _documentAnnotationHighlightedTextRepository= documentAnnotationHighlightedTextRepository;
            _documentAnnotationRepository = documentAnnotationRepository;
            _bookshopBookPurchaseQuestionnaireRepository = bookshopBookPurchaseQuestionnaireRepository;
            _internalContentRepository = internalContentRepository;
        }

        #endregion

        #region  Methods

        /// <summary>
        /// Initializes the user database connection.
        /// </summary>
        /// <param name="connectionString">The connection string.</param>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        public void InitializeUserDatabaseConnection(string connectionString)
        {
            CustomLinkRepository.ConnectionString = connectionString;
            AlertRepository.ConnectionString = connectionString;
            DossierRepository.ConnectionString = connectionString;
            PreSelectionProfilesRepository.ConnectionString = connectionString;
            AppUserRepository.ConnectionString = connectionString;
            WebsiteTourRepository.ConnectionString = connectionString;
            UserPreferencesRepository.ConnectionString = connectionString;
            BookLicenseRepository.ConnectionString = connectionString;
            AppUserRoleRepository.ConnectionString = connectionString;
            HomepageAwarenessRepository.ConnectionString = connectionString;
            HomepageBronnenRepository.ConnectionString = connectionString;
            HomepageDossierRepository.ConnectionString = connectionString;
            HomepageKnowhowFilterRepository.ConnectionString = connectionString;
            HomepageRssFeedRepository.ConnectionString = connectionString;
            HomepageWidgetPositionRepository.ConnectionString = connectionString;
            NewsletterRecipientRepository.ConnectionString = connectionString;
            RecentlyViewedCompanyRepository.ConnectionString = connectionString;
            HomepageTemplateRepository.ConnectionString = connectionString;
            ShareHomepageTemplateIndividualRepository.ConnectionString = connectionString;
            SourceAccessRightsChangeRepository.ConnectionString = connectionString;
            NewsletterExternalRecipientRepository.ConnectionString = connectionString;
            NpsFeedbackCampaignLogRepository.ConnectionString = connectionString;
            NpsFeedbackCampaignRepository.ConnectionString = connectionString;
            NpsFeedbackCampaignStatisticRepository.ConnectionString = connectionString;
            DossierDocRepository.ConnectionString = connectionString;
            DossierHeaderRepository.ConnectionString = connectionString;
            DossierDocTagRepository.ConnectionString = connectionString;
            DossierNoteRepository.ConnectionString = connectionString;
            DossierHeaderAlertMappingRepository.ConnectionString = connectionString;
            DossierTagMappingRepository.ConnectionString = connectionString;
            AlertPreSelectionProfileMappingRepository.ConnectionString = connectionString;
            AlertTagMappingRepository.ConnectionString = connectionString;
            SharedAlertRepository.ConnectionString = connectionString;
            NewsAccessCodeRepository.ConnectionString = connectionString;
            NewsSecurityRoleRepository.ConnectionString = connectionString;
            CompanyStatisticsRepository.ConnectionString = connectionString;
            PublisherSsoUrlPrefixRepository.ConnectionString = connectionString;
            ExternalDossierEmailDomainWhitelistRepository.ConnectionString = connectionString;
            DocumentBookmarkRepository.ConnectionString = connectionString;
            BookReadingLockRepository.ConnectionString = connectionString;
            HelpCenterFeedbackRepository.ConnectionString = connectionString;
            BookPurchaseCreditTransactionMappingRepository.ConnectionString = connectionString;
            LibraryCreditTransactionRepository.ConnectionString = connectionString;
            LibraryCreditRepository.ConnectionString = connectionString;
            LibraryBookRepository.ConnectionString = connectionString;
            AwarenessSentRepository.ConnectionString = connectionString;
            HomepageTemplateWidgetPositionRepository.ConnectionString = connectionString;
            HomepageLibraryCatalogRepository.ConnectionString = connectionString;
            NewsUserMappingRepository.ConnectionString = connectionString;
            HomepageTemplateDossierRepository.ConnectionString = connectionString;
            SharedDossierRepository.ConnectionString = connectionString;
            NewsUserMappingRepository.ConnectionString = connectionString;
            NewsLanguageMappingRepository.ConnectionString = connectionString;
            UserAccessRepository.ConnectionString = connectionString;
            UserLevelAccessRepository.ConnectionString = connectionString;
            NotificationRepository.ConnectionString = connectionString;
            CitationAcknowledgmentRepository.ConnectionString = connectionString;
            UserFieldRepository.ConnectionString = connectionString;
            UserProfessionalRoleRepository.ConnectionString = connectionString;
            DocumentAnnotationRepository.ConnectionString = connectionString;
            DocumentAnnotationHighlightedTextRepository.ConnectionString = connectionString;
            BookshopBookPurchaseQuestionnaireRepository.ConnectionString = connectionString;
        }

        /// <summary>
        /// Initializes the company database connection.
        /// </summary>
        /// <param name="connectionString">The connection string.</param>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        public void InitializeDatabaseConnection(string connectionString)
        {
            HomepageAwarenessRepository.ConnectionString = connectionString;
            HomepageDossierRepository.ConnectionString = connectionString;
            RecentSearchRepository.ConnectionString = connectionString;
            HomepageTemplateAwarenessRepository.ConnectionString = connectionString;
            HomepageTemplateDossierRepository.ConnectionString = connectionString;
            HomepageTemplateSourceRepository.ConnectionString = connectionString;
            ShareHomepageTemplateDepartmentRepository.ConnectionString = connectionString;
            ShareHomepageTemplateIndividualRepository.ConnectionString = connectionString;
            CompanyAccessRepository.ConnectionString = connectionString;
            UserAccessRepository.ConnectionString = connectionString;
            SharedDossierRepository.ConnectionString = connectionString;
            HomepageWidgetPositionRepository.ConnectionString = connectionString;
            HomepageRssFeedRepository.ConnectionString = connectionString;
            HomepageTemplateRssRepository.ConnectionString = connectionString;
            HomepageBronnenRepository.ConnectionString = connectionString;
            CustomLinkRepository.ConnectionString = connectionString;
            AccessCodeRepository.ConnectionString = connectionString;
            CompanyRepository.ConnectionString = connectionString;
            CustomerSsoDetailsRepository.ConnectionString = connectionString;
            ExcludedPublicSourceRepository.ConnectionString = connectionString;
            InternalDocumentSourceRepository.ConnectionString = connectionString;
            PublisherContractRepository.ConnectionString = connectionString;
            PubTitleContractRepository.ConnectionString = connectionString;
            BookLicenseRepository.ConnectionString = connectionString;
            BookPurchaseRepository.ConnectionString = connectionString;
            CompanySsoRepository.ConnectionString = connectionString;
            CustomerSsoConfigurationRepository.ConnectionString = connectionString;
            DossierRepository.ConnectionString = connectionString;
            FeatureRoleAccessRepository.ConnectionString = connectionString;
            PreSelectionProfilesRepository.ConnectionString = connectionString;
            HomepageTemplateRssRepository.ConnectionString = connectionString;
            CustomLinkRepository.ConnectionString = connectionString;
            HomepageTemplateCustomLinkRepository.ConnectionString = connectionString;
            KnowhowCustomerRepository.ConnectionString = connectionString;
            NewsRepository.ConnectionString = connectionString;
            SyncProgramRegistrationCodeRepository.ConnectionString = connectionString;
            AlertRepository.ConnectionString = connectionString;
            AppUserRoleRepository.ConnectionString = connectionString;
            WebsiteTourRepository.ConnectionString = connectionString;
            UserPreferencesRepository.ConnectionString = connectionString;
            HomepageTemplateRepository.ConnectionString = connectionString;
            SourceAccessRightsChangeRepository.ConnectionString = connectionString;
            AppUserRepository.ConnectionString = connectionString;
            NpsFeedbackCampaignLogRepository.ConnectionString = connectionString;
            NpsFeedbackCampaignRepository.ConnectionString = connectionString;
            NpsFeedbackCampaignStatisticRepository.ConnectionString = connectionString;
            DossierDocRepository.ConnectionString = connectionString;
            DossierHeaderRepository.ConnectionString = connectionString;
            DossierDocTagRepository.ConnectionString = connectionString;
            DossierNoteRepository.ConnectionString = connectionString;
            DossierHeaderAlertMappingRepository.ConnectionString = connectionString;
            DossierTagMappingRepository.ConnectionString = connectionString;
            AlertPreSelectionProfileMappingRepository.ConnectionString = connectionString;
            AlertTagMappingRepository.ConnectionString = connectionString;
            SharedAlertRepository.ConnectionString = connectionString;
            NewsletterRecipientRepository.ConnectionString = connectionString;
            NewsletterExternalRecipientRepository.ConnectionString = connectionString;
            NewsAccessCodeRepository.ConnectionString = connectionString;
            NewsSecurityRoleRepository.ConnectionString = connectionString;
            CompanyStatisticsRepository.ConnectionString = connectionString;
            PublisherSsoUrlPrefixRepository.ConnectionString = connectionString;
            ExternalDossierEmailDomainWhitelistRepository.ConnectionString = connectionString;
            HomepageKnowhowFilterRepository.ConnectionString = connectionString;
            DocumentBookmarkRepository.ConnectionString = connectionString;
            BookReadingLockRepository.ConnectionString = connectionString;
            HelpCenterFeedbackRepository.ConnectionString = connectionString;
            BookPurchaseCreditTransactionMappingRepository.ConnectionString = connectionString;
            LibraryCreditTransactionRepository.ConnectionString = connectionString;
            LibraryCreditRepository.ConnectionString = connectionString;
            HomepageTemplateWidgetPositionRepository.ConnectionString = connectionString;
            HomepageLibraryCatalogRepository.ConnectionString = connectionString;
            NewsUserMappingRepository.ConnectionString = connectionString;
            NewsLanguageMappingRepository.ConnectionString = connectionString;
            UserLevelAccessRepository.ConnectionString = connectionString;
            NotificationRepository.ConnectionString = connectionString;
            CitationAcknowledgmentRepository.ConnectionString = connectionString;
            UserFieldRepository.ConnectionString = connectionString;
            UserProfessionalRoleRepository.ConnectionString = connectionString;
            DocumentAnnotationRepository.ConnectionString = connectionString;
            DocumentAnnotationHighlightedTextRepository.ConnectionString = connectionString;
            BookshopBookPurchaseQuestionnaireRepository.ConnectionString = connectionString;
        }

        #endregion
    }
}