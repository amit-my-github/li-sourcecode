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
    /// Interface for the cleanup company unit of work.
    /// </summary>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
    public interface ICompanyCleanupUnitOfWork
    {
        #region Properties

        /// <summary>
        /// Gets the application user repository.
        /// </summary>
        /// <value>
        /// The application user repository.
        /// </value>
        IAppUserRepository AppUserRepository { get; }

        /// <summary>
        /// Gets the customer sso details repository.
        /// </summary>
        /// <value>
        /// The customer sso details repository.
        /// </value>
        ICustomerSsoDetailsRepository CustomerSsoDetailsRepository { get; }

        /// <summary>
        /// Gets the application user role repository.
        /// </summary>
        /// <value>
        /// The application user role repository.
        /// </value>
        IAppUserRoleRepository AppUserRoleRepository { get; }

        /// <summary>
        /// Gets the user preferences repository.
        /// </summary>
        /// <value>
        /// The user preferences repository.
        /// </value>
        IUserPreferencesRepository UserPreferencesRepository { get; }

        /// <summary>
        /// Gets the user preferences repository.
        /// </summary>
        /// <value>
        /// The user preferences repository.
        /// </value>
        IDossierRepository DossierRepository { get; }

        /// <summary>
        /// Gets the user level access repository.
        /// </summary>
        /// <value>
        /// The user level access repository.
        /// </value>
        IUserLevelAccessRepository UserLevelAccessRepository { get; }

        /// <summary>
        /// Gets the user preferences repository.
        /// </summary>
        /// <value>
        /// The user preferences repository.
        /// </value>
        IAlertRepository AlertRepository { get; }

        /// <summary>
        /// Gets the user PreSelection ProfilesRepository repository.
        /// </summary>
        /// <value>
        /// The user PreSelection ProfilesRepository repository.
        /// </value>
        IPreSelectionProfilesRepository PreSelectionProfilesRepository { get; }

        /// <summary>
        /// The access code repository
        /// </summary>
        IAccessCodeRepository AccessCodeRepository { get; }

        /// <summary>
        /// The ExcludedPublicSource Repository 
        /// </summary>
        IExcludedPublicSourceRepository ExcludedPublicSourceRepository { get; }

        /// <summary>
        /// The InternalDocumentSource Repository  
        /// </summary>
        IInternalDocumentSourceRepository InternalDocumentSourceRepository { get; }

        /// <summary>
        /// The PublisherContract Repository  
        /// </summary>
        IPublisherContractRepository PublisherContractRepository { get; }

        /// <summary>
        /// The PubTitleContract Repository 
        /// </summary>
        IPubTitleContractRepository PubTitleContractRepository { get; }

        /// <summary>
        /// The BookLicense Repository
        /// </summary>
        IBookLicenseRepository BookLicenseRepository { get; }

        /// <summary>
        /// The BookPurchase Repository
        /// </summary>
        IBookPurchaseRepository BookPurchaseRepository { get; }

        /// <summary>
        /// The CompanySso Repository
        /// </summary>
        ICompanySsoRepository CompanySsoRepository { get; }

        /// <summary>
        /// The CustomerSsoConfiguration Repository
        /// </summary>
        ICustomerSsoConfigurationRepository CustomerSsoConfigurationRepository { get; }

        /// <summary>
        /// The FeatureRoleAccess Repository
        /// </summary>
        IFeatureRoleAccessRepository FeatureRoleAccessRepository { get; }

        /// <summary>
        /// The CustomLink Repository
        /// </summary>
        IHomepageCustomLinkRepository CustomLinkRepository { get; }

        /// <summary>
        /// The KnowhowCustomer Repository
        /// </summary>
        IKnowhowCustomerRepository KnowhowCustomerRepository { get; }

        /// <summary>
        /// The News Repository
        /// </summary>
        INewsRepository NewsRepository { get; }

        /// <summary>
        /// Gets the news user mapping repository.
        /// </summary>
        /// <value>
        /// The news user mapping repository.
        /// </value>
        INewsUserMappingRepository NewsUserMappingRepository { get; }

        /// <summary>
        /// Gets the news language mapping repository.
        /// </summary>
        /// <value>
        /// The news language mapping repository.
        /// </value>
        INewsLanguageMappingRepository NewsLanguageMappingRepository { get; }

        /// <summary>
        /// The SyncProgramRegistrationCode Repository
        /// </summary>
        ISyncProgramRegistrationCodeRepository SyncProgramRegistrationCodeRepository { get; }

        /// <summary>
        /// The WebsiteTour Repository
        /// </summary>
        IWebsiteTourRepository WebsiteTourRepository { get; }

        /// <summary>
        /// The WebsiteTour Repository
        /// </summary>
        ISourceAccessRightsChangeRepository SourceAccessRightsChangeRepository { get; }

        // Company

        /// <summary>
        /// Gets the company access repository.
        /// </summary>
        /// <value>
        /// The company access repository.
        /// </value>
        ICompanyAccessRepository CompanyAccessRepository { get; }

        /// <summary>
        /// Gets the company repository.
        /// </summary>
        /// <value>
        /// The company repository.
        /// </value>
        ICompanyRepository CompanyRepository { get; }

        /// <summary>
        /// Gets the company sso saml data repository.
        /// </summary>
        /// <value>
        /// The company sso saml data repository.
        /// </value>
        ICompanySsoSamlDataRepository CompanySsoSamlDataRepository { get; }

        /// <summary>
        /// Gets the customer email suffix repository.
        /// </summary>
        /// <value>
        /// The customer email suffix repository.
        /// </value>
        ICustomerEmailSuffixRepository CustomerEmailSuffixRepository { get; }

        /// <summary>
        /// Gets the customer ip repository.
        /// </summary>
        /// <value>
        /// The customer ip repository.
        /// </value>
        ICustomerIpRepository CustomerIpRepository { get; }

        /// <summary>
        /// Gets the self service email suffix repository.
        /// </summary>
        /// <value>
        /// The self service email suffix repository.
        /// </value>
        ISelfServiceEmailSuffixRepository SelfServiceEmailSuffixRepository { get; }

        /// <summary>
        /// Gets the recently viewed company repository.
        /// </summary>
        /// <value>
        /// The recently viewed company repository.
        /// </value>
        IRecentlyViewedCompanyRepository RecentlyViewedCompanyRepository { get; }

        /// <summary>
        /// Gets the shared dossier repository.
        /// </summary>
        /// <value>
        /// The shared dossier repository.
        /// </value>
        ISharedDossierRepository SharedDossierRepository { get; }

        /// <summary>
        /// Gets the homepage awareness repository.
        /// </summary>
        /// <value>
        /// The homepage awareness repository.
        /// </value>
        IHomepageAwarenessRepository HomepageAwarenessRepository { get; }

        /// <summary>
        /// Gets the homepage dossier repository.
        /// </summary>
        /// <value>
        /// The homepage dossier repository.
        /// </value>
        IHomepageDossierRepository HomepageDossierRepository { get; }

        /// <summary>
        /// Gets the homepage template awareness repository.
        /// </summary>
        /// <value>
        /// The homepage template awareness repository.
        /// </value>
        IHomepageTemplateAwarenessRepository HomepageTemplateAwarenessRepository { get; }

        /// <summary>
        /// Gets the homepage template dossier repository.
        /// </summary>
        /// <value>
        /// The homepage template dossier repository.
        /// </value>
        IHomepageTemplateDossierRepository HomepageTemplateDossierRepository { get; }

        /// <summary>
        /// Gets the homepage template repository.
        /// </summary>
        /// <value>
        /// The homepage template repository.
        /// </value>
        IHomepageTemplateRepository HomepageTemplateRepository { get; }

        /// <summary>
        /// Gets the homepage template source repository.
        /// </summary>
        /// <value>
        /// The homepage template source repository.
        /// </value>
        IHomepageTemplateSourceRepository HomepageTemplateSourceRepository { get; }

        /// <summary>
        /// Gets the share homepage template department repository.
        /// </summary>
        /// <value>
        /// The share homepage template department repository.
        /// </value>
        IShareHomepageTemplateDepartmentRepository ShareHomepageTemplateDepartmentRepository { get; }

        /// <summary>
        /// Gets the share homepage template individual repository.
        /// </summary>
        /// <value>
        /// The share homepage template individual repository.
        /// </value>
        IShareHomepageTemplateIndividualRepository ShareHomepageTemplateIndividualRepository { get; }

        /// <summary>
        /// Gets the access rights details repository.
        /// </summary>
        /// <value>
        /// The access rights details repository.
        /// </value>
        IAccessRightsDetailsRepository AccessRightsDetailsRepository { get; }

        /// <summary>
        /// Gets the recent search repository.
        /// </summary>
        /// <value>
        /// The recent search repository.
        /// </value>
        IRecentSearchRepository RecentSearchRepository { get; }

        /// <summary>
        /// Gets the user access repository.
        /// </summary>
        /// <value>
        /// The user access repository.
        /// </value>
        IUserAccessRepository UserAccessRepository { get; }

        /// <summary>
        /// Gets the company site access repository.
        /// </summary>
        /// <value>
        /// The company site access repository.
        /// </value>
        ICompanySiteAccessRepository CompanySiteAccessRepository { get; }

        /// <summary>
        /// Gets the feature user access repository.
        /// </summary>
        /// <value>
        /// The feature user access repository.
        /// </value>
        IFeatureUserAccessRepository FeatureUserAccessRepository { get; }

        /// <summary>
        /// Gets the homepage widget position repository.
        /// </summary>
        /// <value>
        /// The homepage widget position repository.
        /// </value>
        IHomepageWidgetPositionRepository HomepageWidgetPositionRepository { get; }

        /// <summary>
        /// Gets the homepage RSS feed repository.
        /// </summary>
        /// <value>
        /// The homepage RSS feed repository.
        /// </value>
        IHomepageRssFeedRepository HomepageRssFeedRepository { get; }

        /// <summary>
        /// Gets the homepage RSS feed repository.
        /// </summary>
        /// <value>
        /// The homepage RSS feed repository.
        /// </value>
        IHomepageTemplateRssRepository HomepageTemplateRssRepository { get; }

        /// <summary>
        /// Gets the homepage bronnen repository.
        /// </summary>
        /// <value>
        /// The homepage bronnen repository.
        /// </value>
        IHomepageBronnenRepository HomepageBronnenRepository { get; }

        /// <summary>
        /// Gets the custom link repository.
        /// </summary>
        /// <value>
        /// The custom link repository.
        /// </value>
        IHomepageTemplateCustomLinkRepository HomepageTemplateCustomLinkRepository { get; }

        /// <summary>
        /// Gets the publisher repository.
        /// </summary>
        /// <value>
        /// The user preferred publisher repository.
        /// </value>
        IPublisherRepository PublisherRepository { get; }

        /// <summary>
        /// Gets the homepage knowhow filter repository.
        /// </summary>
        /// <value>
        /// The homepage knowhow filter repository.
        /// </value>
        IHomepageKnowhowFilterRepository HomepageKnowhowFilterRepository { get; }

        /// <summary>
        /// Gets the newsletter repository.
        /// </summary>
        /// <value>
        /// The newsletter repository.
        /// </value>
        INewsletterRecipientRepository NewsletterRecipientRepository { get; }

        /// <summary>
        /// Gets the newsletter external repository.
        /// </summary>
        /// <value>
        /// The newsletter external repository.
        /// </value>
        INewsletterExternalRecipientRepository NewsletterExternalRecipientRepository { get; }

        /// <summary>
        /// Gets the nps feedbakc campaign recording log repository.
        /// </summary>
        /// <value>
        /// The nps feedbakc campaign recording log repository.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
        INpsFeedbackCampaignLogRepository NpsFeedbackCampaignLogRepository { get; }

        /// <summary>
        /// Gets the dossier document tag repository.
        /// </summary>
        /// <value>
        /// The dossier document tag repository.
        /// </value>
        IDossierDocTagRepository DossierDocTagRepository { get; }

        /// <summary>
        /// Gets the dossier note repository.
        /// </summary>
        /// <value>
        /// The dossier note repository.
        /// </value>
        IDossierNoteRepository DossierNoteRepository { get; }

        /// <summary>
        /// Gets the dossier header alert mapping repository.
        /// </summary>
        /// <value>
        /// The dossier header alert mapping repository.
        /// </value>
        IDossierHeaderAlertMappingRepository DossierHeaderAlertMappingRepository { get; }

        /// <summary>
        /// Gets the dossier document repository.
        /// </summary>
        /// <value>
        /// The dossier document repository.
        /// </value>
        IDossierDocRepository DossierDocRepository { get; }

        /// <summary>
        /// Gets the dossier tag mapping repository.
        /// </summary>
        /// <value>
        /// The dossier tag mapping repository.
        /// </value>
        IDossierTagMappingRepository DossierTagMappingRepository { get; }

        /// <summary>
        /// Gets the dossier header repository.
        /// </summary>
        /// <value>
        /// The dossier header repository.
        /// </value>
        IDossierHeaderRepository DossierHeaderRepository { get; }

        /// <summary>
        /// Gets the alert pre selection profile mapping repository.
        /// </summary>
        /// <value>
        /// The alert pre selection profile mapping repository.
        /// </value>
        IAlertPreSelectionProfileMappingRepository AlertPreSelectionProfileMappingRepository { get; }

        /// <summary>
        /// Gets the alert tag mapping repository.
        /// </summary>
        /// <value>
        /// The alert tag mapping repository.
        /// </value>
        IAlertTagMappingRepository AlertTagMappingRepository { get; }

        /// <summary>
        /// Gets the shared alert repository.
        /// </summary>
        /// <value>
        /// The shared alert repository.
        /// </value>
        ISharedAlertRepository SharedAlertRepository { get; }

        /// <summary>
        /// Gets the news access code repository.
        /// </summary>
        /// <value>
        /// The news access code repository.
        /// </value>
        INewsAccessCodeRepository NewsAccessCodeRepository { get; }

        /// <summary>
        /// Gets the news security role repository.
        /// </summary>
        /// <value>
        /// The news security role repository.
        /// </value>
        INewsSecurityRoleRepository NewsSecurityRoleRepository { get; }

        /// <summary>
        /// Gets the company statistics repository.
        /// </summary>
        /// <value>
        /// The company statistics repository.
        /// </value>
        ICompanyStatisticsRepository CompanyStatisticsRepository { get; }

        /// <summary>
        /// Gets the document bookmark repository.
        /// </summary>
        /// <value>
        /// The document bookmark repository.
        /// </value>
        IDocumentBookmarkRepository DocumentBookmarkRepository { get; }

        /// <summary>
        /// Gets the i book reading lock repository.
        /// </summary>
        /// <value>
        /// The i book reading lock repository.
        /// </value>
        IBookReadingLockRepository BookReadingLockRepository { get; }

        /// <summary>
        /// Gets the publisher sso URL prefix repository.
        /// </summary>
        /// <value>
        /// The publisher sso URL prefix repository.
        /// </value>
        IPublisherSsoUrlPrefixRepository PublisherSsoUrlPrefixRepository { get; }

        /// <summary>
        /// Gets the external dossier email domain whitelist repository.
        /// </summary>
        /// <value>
        /// The external dossier email domain whitelist repository.
        /// </value>
        IExternalDossierEmailDomainWhitelistRepository ExternalDossierEmailDomainWhitelistRepository { get; }

        /// <summary>
        /// Gets the share pre selection profile repository.
        /// </summary>
        /// <value>
        /// The share pre selection profile repository.
        /// </value>
        ISharePreSelectionProfileRepository SharePreSelectionProfileRepository { get; }

        /// <summary>
        /// Gets the help center feedback repository.
        /// </summary>
        /// <value>
        /// The help center feedback repository.
        /// </value>
        IHelpCenterFeedbackRepository HelpCenterFeedbackRepository { get; }

        /// <summary>
        /// Gets the book contract repository.
        /// </summary>
        /// <value>
        /// The book contract repository.
        /// </value>
        IBookContractRepository BookContractRepository { get; }

        /// <summary>
        /// Gets the library credit repository.
        /// </summary>
        /// <value>
        /// The library credit repository.
        /// </value>
        ILibraryCreditRepository LibraryCreditRepository { get; }

        /// <summary>
        /// Gets the library credit transaction repository.
        /// </summary>
        /// <value>
        /// The library credit transaction repository.
        /// </value>
        ILibraryCreditTransactionRepository LibraryCreditTransactionRepository { get; }

        /// <summary>
        /// Gets the book purchase credit transaction mapping repository.
        /// </summary>
        /// <value>
        /// The book purchase credit transaction mapping repository.
        /// </value>
        IBookPurchaseCreditTransactionMappingRepository BookPurchaseCreditTransactionMappingRepository { get; }

        /// <summary>
        /// Gets the library book repository.
        /// </summary>
        /// <value>
        /// The library book repository.
        /// </value>
        ILibraryBookRepository LibraryBookRepository { get; }

        /// <summary>
        /// Gets the library catalog repository.
        /// </summary>
        /// <value>
        /// The library catalog repository.
        /// </value>
        ILibraryCatalogRepository LibraryCatalogRepository { get; }

        /// <summary>
        /// Gets the content API publisher access repository.
        /// </summary>
        /// <value>
        /// The content API publisher access repository.
        /// </value>
        IContentApiPublisherAccessRepository ContentApiPublisherAccessRepository { get; }

        /// <summary>
        /// Gets the content API whitelisted ip address repository.
        /// </summary>
        /// <value>
        /// The content API whitelisted ip address repository.
        /// </value>
        IContentApiWhitelistedIpAddressRepository ContentApiWhitelistedIpAddressRepository { get; }

        /// <summary>
        /// Gets the awareness sent repository.
        /// </summary>
        /// <value>
        /// The awareness sent repository.
        /// </value>
        IAwarenessSentRepository AwarenessSentRepository { get; }

        /// <summary>
        /// Gets the homepage template widget position repository.
        /// </summary>
        /// <value>
        /// The homepage template widget position repository.
        /// </value>
        IHomepageTemplateWidgetPositionRepository HomepageTemplateWidgetPositionRepository { get; }

        /// <summary>
        /// Gets the homepage library catalog repository.
        /// </summary>
        /// <value>
        /// The homepage library catalog repository.
        /// </value>
        IHomepageLibraryCatalogRepository HomepageLibraryCatalogRepository { get; }

        /// <summary>
        /// Gets the NPS feedback campaign repository.
        /// </summary>
        /// <value>
        /// The NPS feedback campaign repository.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
        INpsFeedbackCampaignRepository NpsFeedbackCampaignRepository { get; }

        /// <summary>
        /// Gets the NPS feedback campaign statistic repository.
        /// </summary>
        /// <value>
        /// The NPS feedback campaign statistic repository.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
        INpsFeedbackCampaignStatisticRepository NpsFeedbackCampaignStatisticRepository { get; }

        /// <summary>
        /// Gets the company language access repository.
        /// </summary>
        /// <value>
        /// The company language access repository.
        /// </value>
        ICompanyLanguageAccessRepository CompanyLanguageAccessRepository { get; }

        /// <summary>
        /// Gets the library catalog topic repository.
        /// </summary>
        /// <value>
        /// The library catalog topic repository.
        /// </value>
        ILibraryCatalogTopicRepository LibraryCatalogTopicRepository { get; }

        /// <summary>
        /// Gets the bookshop basket repository.
        /// </summary>
        /// <value>
        /// The bookshop basket repository.
        /// </value>
        IBookshopBasketRepository BookshopBasketRepository { get; }

        /// <summary>
        /// Gets the notification repository.
        /// </summary>
        /// <value>
        /// The notification repository.
        /// </value>
        INotificationRepository NotificationRepository { get; }

        /// <summary>
        /// Gets the citation acknowledgment repository.
        /// </summary>
        /// <value>
        /// The citation acknowledgment repository.
        /// </value>
        ICitationAcknowledgmentRepository CitationAcknowledgmentRepository { get; }

        /// <summary>
        /// Gets the user field repository.
        /// </summary>
        /// <value>
        /// The user field repository.
        /// </value>
        IUserFieldRepository UserFieldRepository { get; }

        /// <summary>
        /// Gets the user professional role repository.
        /// </summary>
        /// <value>
        /// The user professional role repository.
        /// </value>
        IUserProfessionalRoleRepository UserProfessionalRoleRepository { get; }

        /// <summary>
        /// Gets the document annotation repository.
        /// </summary>
        /// <value>
        /// The document annotation repository.
        /// </value>
        IDocumentAnnotationRepository DocumentAnnotationRepository { get; }

        /// <summary>
        /// Gets the document annotation highlighted text repository.
        /// </summary>
        /// <value>
        /// The document annotation highlighted text repository.
        /// </value>
        IDocumentAnnotationHighlightedTextRepository DocumentAnnotationHighlightedTextRepository { get; }

        /// <summary>
        /// Gets the bookshop book purchase questionnaire repository.
        /// </summary>
        /// <value>
        /// The bookshop book purchase questionnaire repository.
        /// </value>
        IBookshopBookPurchaseQuestionnaireRepository BookshopBookPurchaseQuestionnaireRepository { get; }

        /// <summary>
        /// Gets the internal content repository.
        /// </summary>
        /// <value>
        /// The internal content repository.
        /// </value>
        IInternalContentRepository InternalContentRepository { get; }

        #endregion

        #region Method

        /// <summary>
        /// Initializes the user database connection.
        /// </summary>
        /// <param name="connectionString">The connection string.</param>
        void InitializeUserDatabaseConnection(string connectionString);

        /// <summary>
        /// Initializes the company database connection.
        /// </summary>
        /// <param name="connectionString">The connection string.</param>
        void InitializeDatabaseConnection(string connectionString);

        #endregion
    }
}