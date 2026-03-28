using LI.BusinessLayer.Company.Cleanup;
using LI.BusinessLayer.Dossier;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Data.Entity.DTO;
using LI.Data.Repository.AcademicBookshop;
using LI.Data.Repository.AccessCode;
using LI.Data.Repository.Awareness;
using LI.Data.Repository.Citation;
using LI.Data.Repository.Company;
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
using LI.Model.BusinessModel.Company;
using LI.Model.BusinessModel.Dossier;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Runtime.Serialization;

namespace LI.BusinessLayer.Test.Company.Cleanup
{
    /// <summary>
    /// Company cleanup test class
    /// </summary>
    [TestClass]
    [SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
    public class CompanyCleanupTest : TestBase
    {
        #region Member Variables

        /// <summary>
        /// The target
        /// </summary>
        private ICompanyCleanup _target;

        /// <summary>
        /// The mock company repository
        /// </summary>
        private Mock<ICompanyRepository> _mockCompanyRepository;

        /// <summary>
        /// The mock company access repository
        /// </summary>
        private Mock<ICompanyAccessRepository> _mockCompanyAccessRepository;

        /// <summary>
        /// The mock company sso saml data repository
        /// </summary>
        private Mock<ICompanySsoSamlDataRepository> _mockCompanySsoSamlDataRepository;

        /// <summary>
        /// The mock customer email suffix repository
        /// </summary>
        private Mock<ICustomerEmailSuffixRepository> _mockCustomerEmailSuffixRepository;

        /// <summary>
        /// The mock customer ip repository
        /// </summary>
        private Mock<ICustomerIpRepository> _mockCustomerIpRepository;

        /// <summary>
        /// The mock self service email suffix repository
        /// </summary>
        private Mock<ISelfServiceEmailSuffixRepository> _mockSelfServiceEmailSuffixRepository;

        /// <summary>
        /// The mock recently viewed company repository
        /// </summary>
        private Mock<IRecentlyViewedCompanyRepository> _mockRecentlyViewedCompanyRepository;

        /// <summary>
        /// The mock pre selection profiles repository
        /// </summary>
        private Mock<IPreSelectionProfilesRepository> _mockPreSelectionProfilesRepository;

        /// <summary>
        /// The mock shared dossier repository
        /// </summary>
        private Mock<ISharedDossierRepository> _mockSharedDossierRepository;

        /// <summary>
        /// The mock homepage awareness repository
        /// </summary>
        private Mock<IHomepageAwarenessRepository> _mockHomepageAwarenessRepository;

        /// <summary>
        /// The mock homepage dossier repository
        /// </summary>
        private Mock<IHomepageDossierRepository> _mockHomepageDossierRepository;

        /// <summary>
        /// The mock homepage template awareness repository
        /// </summary>
        private Mock<IHomepageTemplateAwarenessRepository> _mockHomepageTemplateAwarenessRepository;

        /// <summary>
        /// The mock homepage template dossier repository
        /// </summary>
        private Mock<IHomepageTemplateDossierRepository> _mockHomepageTemplateDossierRepository;

        /// <summary>
        /// The mock homepage template repository
        /// </summary>
        private Mock<IHomepageTemplateRepository> _mockHomepageTemplateRepository;

        /// <summary>
        /// The mock homepage template source repository
        /// </summary>
        private Mock<IHomepageTemplateSourceRepository> _mockHomepageTemplateSourceRepository;

        /// <summary>
        /// The mock share homepage template department repository
        /// </summary>
        private Mock<IShareHomepageTemplateDepartmentRepository> _mockShareHomepageTemplateDepartmentRepository;

        /// <summary>
        /// The mock share homepage template individual repository
        /// </summary>
        private Mock<IShareHomepageTemplateIndividualRepository> _mockShareHomepageTemplateIndividualRepository;

        /// <summary>
        /// The mock access rights details repository
        /// </summary>
        private Mock<IAccessRightsDetailsRepository> _mockAccessRightsDetailsRepository;

        /// <summary>
        /// The mock application user repository
        /// </summary>
        private Mock<IAppUserRepository> _mockAppUserRepository;

        /// <summary>
        /// The mock recent search repository
        /// </summary>
        private Mock<IRecentSearchRepository> _mockRecentSearchRepository;

        /// <summary>
        /// The mock user access repository
        /// </summary>
        private Mock<IUserAccessRepository> _mockUserAccessRepository;

        /// <summary>
        /// The mock company site access repository
        /// </summary>
        private Mock<ICompanySiteAccessRepository> _mockCompanySiteAccessRepository;

        /// <summary>
        /// The mock customer sso details repository
        /// </summary>
        private Mock<ICustomerSsoDetailsRepository> _mockCustomerSsoDetailsRepository;

        /// <summary>
        /// The mock feature user access repository
        /// </summary>
        private Mock<IFeatureUserAccessRepository> _mockFeatureUserAccessRepository;

        /// <summary>
        /// The mock feature role access repository
        /// </summary>
        private Mock<IFeatureRoleAccessRepository> _mockFeatureRoleAccessRepository;

        /// <summary>
        /// The mock homepage widget position repository
        /// </summary>
        private Mock<IHomepageWidgetPositionRepository> _mockHomepageWidgetPositionRepository;

        /// <summary>
        /// The mock homepage RSS feed repository
        /// </summary>
        private Mock<IHomepageRssFeedRepository> _mockHomepageRssFeedRepository;

        /// <summary>
        /// The mock homepage template RSS feed repository
        /// </summary>
        private Mock<IHomepageTemplateRssRepository> _mockHomepageTemplateRssRepository;

        /// <summary>
        /// The mock homepage bronnen repository
        /// </summary>
        private Mock<IHomepageBronnenRepository> _mockHomepageBronnenRepository;

        /// <summary>
        /// The mock custom link repository
        /// </summary>
        private Mock<IHomepageCustomLinkRepository> _mockCustomLinkRepository;

        /// <summary>
        /// The mock custom link template repository
        /// </summary>
        private Mock<IHomepageTemplateCustomLinkRepository> _mockHomepageTemplateCustomLinkRepository;

        /// <summary>
        /// The mock user preferences repository
        /// </summary>
        private Mock<IUserPreferencesRepository> _mockUserPreferencesRepository;

        /// <summary>
        /// The mock Publisher repository
        /// </summary>
        private Mock<IPublisherRepository> _mockPublisherRepository;

        /// <summary>
        /// The mock homepage knowhow filter repository
        /// </summary>
        private Mock<IHomepageKnowhowFilterRepository> _mockHomepageKnowhowFilterRepository;

        /// <summary>
        /// The mock cleanup management
        /// </summary>
        private ICompanyCleanupUnitOfWork _mockCompanyCleanupUnitOfWork;

        /// <summary>
        /// The AppUserRoleRepository repository
        /// </summary>
        private Mock<IAppUserRoleRepository> _mockAppUserRoleRepository;

        /// <summary>
        /// The homepage dossier repository
        /// </summary>
        private Mock<IDossierRepository> _mockDossierRepository;

        /// <summary>
        /// The homepage alert repository
        /// </summary>
        private Mock<IAlertRepository> _mockAlertRepository;

        /// <summary>
        /// The homepage accessCode repository
        /// </summary>
        private Mock<IAccessCodeRepository> _mockAccessCodeRepository;

        /// <summary>
        /// The excluded source repository.
        /// </summary>
        private Mock<IExcludedPublicSourceRepository> _mockExcludedPublicSourceRepository;

        /// <summary>
        /// The document source repository.
        /// </summary>
        private Mock<IInternalDocumentSourceRepository> _mockInternalDocumentSourceRepository;

        /// <summary>
        /// The document publisher contract repository.
        /// </summary>
        private Mock<IPublisherContractRepository> _mockPublisherContractRepository;

        /// <summary>
        /// The document publisher title repository.
        /// </summary>
        private Mock<IPubTitleContractRepository> _mockPubTitleContractRepository;

        /// <summary>
        /// The book license repository.
        /// </summary>
        private Mock<IBookLicenseRepository> _mockBookLicenseRepository;

        /// <summary>
        /// The book purchase repository.
        /// </summary>
        private Mock<IBookPurchaseRepository> _mockBookPurchaseRepository;

        /// <summary>
        /// The company sso repository.
        /// </summary>
        private Mock<ICompanySsoRepository> _mockCompanySsoRepository;

        /// <summary>
        /// The customer sso repository.
        /// </summary>
        private Mock<ICustomerSsoConfigurationRepository> _mockCustomerSsoConfigurationRepository;

        /// <summary>
        /// The knowhow customer repository.
        /// </summary>
        private Mock<IKnowhowCustomerRepository> _mockKnowhowCustomerRepository;

        /// <summary>
        /// The knowhow customer repository.
        /// </summary>
        private Mock<ISyncProgramRegistrationCodeRepository> _mockSyncProgramRegistrationCodeRepository;

        /// <summary>
        /// The knowhow customer repository.
        /// </summary>
        private Mock<INewsRepository> _mockNewsRepository;

        /// <summary>
        /// The mock news user mapping repository
        /// </summary>
        private Mock<INewsUserMappingRepository> _mockNewsUserMappingRepository;

        /// <summary>
        /// The website tour repository.
        /// </summary>
        private Mock<IWebsiteTourRepository> _mockWebsiteTourRepository;

        /// <summary>
        /// The SourceAccessRightsChange repository.
        /// </summary>
        private Mock<ISourceAccessRightsChangeRepository> _mockSourceAccessRightsChangeRepository;

        /// <summary>
        /// The news letter repository
        /// </summary>
        private Mock<INewsletterRecipientRepository> _mockNewsletterRecipientRepository;

        /// <summary>
        /// The news letter external repository
        /// </summary>
        private Mock<INewsletterExternalRecipientRepository> _mockNewsletterExternalRecipientRepository;

        /// <summary>
        /// The mock cleanup logger
        /// </summary>
        private Mock<ICleanupLogger> _mockCleanupLogger;

        /// <summary>
        /// The mock nps feedback campaign log repository
        /// </summary>
        private Mock<INpsFeedbackCampaignLogRepository> _mockNpsFeedbackCampaignLogRepository;

        /// <summary>
        /// The mock dossier document tag repository
        /// </summary>
        private Mock<IDossierDocTagRepository> _mockDossierDocTagRepository;

        /// <summary>
        /// The mock dossier note repository
        /// </summary>
        private Mock<IDossierNoteRepository> _mockDossierNoteRepository;

        /// <summary>
        /// The mock dossier header alert mapping repository
        /// </summary>
        private Mock<IDossierHeaderAlertMappingRepository> _mockDossierHeaderAlertMappingRepository;

        /// <summary>
        /// The mock dossier document repository
        /// </summary>
        private Mock<IDossierDocRepository> _mockDossierDocRepository;

        /// <summary>
        /// The dossier tag mapping repository
        /// </summary>
        private Mock<IDossierTagMappingRepository> _mockDossierTagMappingRepository;

        /// <summary>
        /// The dossier header repository
        /// </summary>
        private Mock<IDossierHeaderRepository> _mockDossierHeaderRepository;

        /// <summary>
        /// The mock share pre selection profile repository
        /// </summary>
        private Mock<ISharePreSelectionProfileRepository> _mockSharePreSelectionProfileRepository;

        /// <summary>
        /// The mock alert pre selection profile mapping repository
        /// </summary>
        private Mock<IAlertPreSelectionProfileMappingRepository> _mockAlertPreSelectionProfileMappingRepository;

        /// <summary>
        /// The mock alert tag mapping repository
        /// </summary>
        private Mock<IAlertTagMappingRepository> _mockAlertTagMappingRepository;

        /// <summary>
        /// The mock shared alert repository/
        /// </summary>
        private Mock<ISharedAlertRepository> _mockSharedAlertRepository;

        /// <summary>
        /// The mock news access code repository
        /// </summary>
        private Mock<INewsAccessCodeRepository> _mockNewsAccessCodeRepository;

        /// <summary>
        /// The mock news security role repository
        /// </summary>
        private Mock<INewsSecurityRoleRepository> _mockNewsSecurityRoleRepository;

        /// <summary>
        /// The mock company statistics repository
        /// </summary>
        private Mock<ICompanyStatisticsRepository> _mockCompanyStatisticsRepository;

        /// <summary>
        /// The mock publisher sso URL prefix repository
        /// </summary>
        private Mock<IPublisherSsoUrlPrefixRepository> _mockPublisherSsoUrlPrefixRepository;

        /// <summary>
        /// The mock external dossier email domain whitelist repository
        /// </summary>
        private Mock<IExternalDossierEmailDomainWhitelistRepository> _mockExternalDossierEmailDomainWhitelistRepository;

        /// <summary>
        /// The mock document bookmark repository
        /// </summary>
        private Mock<IDocumentBookmarkRepository> _mockDocumentBookmarkRepository;

        /// <summary>
        /// The mock book reading lock repository
        /// </summary>
        private Mock<IBookReadingLockRepository> _mockBookReadingLockRepository;

        /// <summary>
        /// The mock help center feedback repository
        /// </summary>
        private Mock<IHelpCenterFeedbackRepository> _mockHelpCenterFeedbackRepository;

        /// <summary>
        /// The mock book contract repository
        /// </summary>
        private Mock<IBookContractRepository> _mockBookContractRepository;

        /// <summary>
        /// The mock library credit repository
        /// </summary>
        private Mock<ILibraryCreditRepository> _mockLibraryCreditRepository;

        /// <summary>
        /// The mock library credit transaction repository
        /// </summary>
        private Mock<ILibraryCreditTransactionRepository> _mockLibraryCreditTransactionRepository;

        /// <summary>
        /// The mock book purchase credit transaction mapping repository
        /// </summary>
        private Mock<IBookPurchaseCreditTransactionMappingRepository> _mockBookPurchaseCreditTransactionMappingRepository;

        /// <summary>
        /// The mock library book repository
        /// </summary>
        private Mock<ILibraryBookRepository> _mockLibraryBookRepository;

        /// <summary>
        /// The mock library catalog repository
        /// </summary>
        private Mock<ILibraryCatalogRepository> _mockLibraryCatalogRepository;

        /// <summary>
        /// The mock content API whitelisted ip address repository
        /// </summary>
        private Mock<IContentApiWhitelistedIpAddressRepository> _mockContentApiWhitelistedIpAddressRepository;

        /// <summary>
        /// The mock i content API publisher access repository
        /// </summary>
        private Mock<IContentApiPublisherAccessRepository> _mockIContentApiPublisherAccessRepository;

        /// <summary>
        /// The mock awareness sent repository
        /// </summary>
        private Mock<IAwarenessSentRepository> _mockAwarenessSentRepository;

        /// <summary>
        /// The mock homepage template widget position repository
        /// </summary>
        private Mock<IHomepageTemplateWidgetPositionRepository> _mockHomepageTemplateWidgetPositionRepository;

        /// <summary>
        /// The mock homepage library catalog repository
        /// </summary>
        private Mock<IHomepageLibraryCatalogRepository> _mockHomepageLibraryCatalogRepository;

        /// <summary>
        /// The mock NPS feedback campaign repository
        /// </summary>
        private Mock<INpsFeedbackCampaignRepository> _mockNpsFeedbackCampaignRepository;

        /// <summary>
        /// The mock NPS feedback campaign statistic repository
        /// </summary>
        private Mock<INpsFeedbackCampaignStatisticRepository> _mockNpsFeedbackCampaignStatisticRepository;

        /// <summary>
        /// The mock company language access repository
        /// </summary>
        private Mock<ICompanyLanguageAccessRepository> _mockCompanyLanguageAccessRepository;

        /// <summary>
        /// The mock library catalog topic repository
        /// </summary>
        private Mock<ILibraryCatalogTopicRepository> _mockLibraryCatalogTopicRepository;

        /// <summary>
        /// The mock news language mapping repository
        /// </summary>
        private Mock<INewsLanguageMappingRepository> _mockNewsLanguageMappingRepository;

        /// <summary>
        /// The mock user level access repository
        /// </summary>
        private Mock<IUserLevelAccessRepository> _mockUserLevelAccessRepository;

        /// <summary>
        /// The mock dossier logger
        /// </summary>
        private Mock<IDossierLogger> _mockDossierLogger;

        /// <summary>
        /// The mock bookshop basket repository
        /// </summary>
        private Mock<IBookshopBasketRepository> _mockBookshopBasketRepository;

        /// <summary>
        /// The mock notification repository
        /// </summary>
        private Mock<INotificationRepository> _mockNotificationRepository;

        /// <summary>
        /// The mock citation acknowledgment repository
        /// </summary>
        private Mock<ICitationAcknowledgmentRepository> _mockCitationAcknowledgmentRepository;

        /// <summary>
        /// The mock user field repository
        /// </summary>
        private Mock<IUserFieldRepository> _mockUserFieldRepository;

        /// <summary>
        /// The mock professional user role repository
        /// </summary>
        private Mock<IUserProfessionalRoleRepository> _mockUserProfessionalRoleRepository;

        /// <summary>
        /// The mock document annotation repository
        /// </summary>
        private Mock<IDocumentAnnotationRepository> _mockDocumentAnnotationRepository;

        /// <summary>
        /// The mock document annotation highlighted text repository
        /// </summary>
        private Mock<IDocumentAnnotationHighlightedTextRepository> _mockDocumentAnnotationHighlightedTextRepository;

        /// <summary>
        /// The mock bookshop book purchase questionnaire repository
        /// </summary>
        private Mock<IBookshopBookPurchaseQuestionnaireRepository> _mockBookshopBookPurchaseQuestionnaireRepository;

        /// <summary>
        /// The mock internal content repository
        /// </summary>
        private Mock<IInternalContentRepository> _mockInternalContentRepository;

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the test context.
        /// </summary>
        /// <value>
        /// The test context.
        /// </value>
        [CLSCompliant(false)]
        public TestContext TestContext { get; set; }

        #endregion

        #region Additional test attributes

        /// <summary>
        /// Initializes the test
        /// </summary>
        [SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestInitialize]
        public void MyTestInitialize()
        {
            _mockCompanyRepository = new Mock<ICompanyRepository>();
            _mockCompanyAccessRepository = new Mock<ICompanyAccessRepository>();
            _mockCompanySsoSamlDataRepository = new Mock<ICompanySsoSamlDataRepository>();
            _mockCustomerEmailSuffixRepository = new Mock<ICustomerEmailSuffixRepository>();
            _mockCustomerIpRepository = new Mock<ICustomerIpRepository>();
            _mockSelfServiceEmailSuffixRepository = new Mock<ISelfServiceEmailSuffixRepository>();
            _mockRecentlyViewedCompanyRepository = new Mock<IRecentlyViewedCompanyRepository>();
            _mockPreSelectionProfilesRepository = new Mock<IPreSelectionProfilesRepository>();
            _mockSharedDossierRepository = new Mock<ISharedDossierRepository>();
            _mockHomepageAwarenessRepository = new Mock<IHomepageAwarenessRepository>();
            _mockHomepageDossierRepository = new Mock<IHomepageDossierRepository>();
            _mockHomepageTemplateAwarenessRepository = new Mock<IHomepageTemplateAwarenessRepository>();
            _mockHomepageTemplateDossierRepository = new Mock<IHomepageTemplateDossierRepository>();
            _mockHomepageTemplateRepository = new Mock<IHomepageTemplateRepository>();
            _mockHomepageTemplateSourceRepository = new Mock<IHomepageTemplateSourceRepository>();
            _mockShareHomepageTemplateDepartmentRepository = new Mock<IShareHomepageTemplateDepartmentRepository>();
            _mockShareHomepageTemplateIndividualRepository = new Mock<IShareHomepageTemplateIndividualRepository>();
            _mockAccessRightsDetailsRepository = new Mock<IAccessRightsDetailsRepository>();
            _mockAppUserRepository = new Mock<IAppUserRepository>();
            _mockRecentSearchRepository = new Mock<IRecentSearchRepository>();
            _mockUserAccessRepository = new Mock<IUserAccessRepository>();
            _mockCompanySiteAccessRepository = new Mock<ICompanySiteAccessRepository>();
            _mockCustomerSsoDetailsRepository = new Mock<ICustomerSsoDetailsRepository>();
            _mockFeatureUserAccessRepository = new Mock<IFeatureUserAccessRepository>();
            _mockFeatureRoleAccessRepository = new Mock<IFeatureRoleAccessRepository>();
            _mockHomepageWidgetPositionRepository = new Mock<IHomepageWidgetPositionRepository>();
            _mockHomepageRssFeedRepository = new Mock<IHomepageRssFeedRepository>();
            _mockHomepageBronnenRepository = new Mock<IHomepageBronnenRepository>();
            _mockCustomLinkRepository = new Mock<IHomepageCustomLinkRepository>();
            _mockUserPreferencesRepository = new Mock<IUserPreferencesRepository>();
            _mockPublisherRepository = new Mock<IPublisherRepository>();
            _mockHomepageTemplateRssRepository = new Mock<IHomepageTemplateRssRepository>();
            _mockHomepageTemplateCustomLinkRepository = new Mock<IHomepageTemplateCustomLinkRepository>();
            _mockHomepageKnowhowFilterRepository = new Mock<IHomepageKnowhowFilterRepository>();
            _mockCompanyRepository = new Mock<ICompanyRepository>();
            _mockAppUserRoleRepository = new Mock<IAppUserRoleRepository>();
            _mockDossierRepository = new Mock<IDossierRepository>();
            _mockAlertRepository = new Mock<IAlertRepository>();
            _mockAccessCodeRepository = new Mock<IAccessCodeRepository>();
            _mockInternalDocumentSourceRepository = new Mock<IInternalDocumentSourceRepository>();
            _mockPublisherContractRepository = new Mock<IPublisherContractRepository>();
            _mockPubTitleContractRepository = new Mock<IPubTitleContractRepository>();
            _mockBookLicenseRepository = new Mock<IBookLicenseRepository>();
            _mockBookPurchaseRepository = new Mock<IBookPurchaseRepository>();
            _mockExcludedPublicSourceRepository = new Mock<IExcludedPublicSourceRepository>();
            _mockCompanySsoRepository = new Mock<ICompanySsoRepository>();
            _mockCustomerSsoConfigurationRepository = new Mock<ICustomerSsoConfigurationRepository>();
            _mockKnowhowCustomerRepository = new Mock<IKnowhowCustomerRepository>();
            _mockSyncProgramRegistrationCodeRepository = new Mock<ISyncProgramRegistrationCodeRepository>();
            _mockNewsRepository = new Mock<INewsRepository>();
            _mockNewsUserMappingRepository = new Mock<INewsUserMappingRepository>();
            _mockWebsiteTourRepository = new Mock<IWebsiteTourRepository>();
            _mockSourceAccessRightsChangeRepository = new Mock<ISourceAccessRightsChangeRepository>();
            _mockNewsletterRecipientRepository = new Mock<INewsletterRecipientRepository>();
            _mockNewsletterExternalRecipientRepository = new Mock<INewsletterExternalRecipientRepository>();
            _mockNpsFeedbackCampaignLogRepository = new Mock<INpsFeedbackCampaignLogRepository>();
            _mockCleanupLogger = new Mock<ICleanupLogger>();
            _mockDossierDocTagRepository = new Mock<IDossierDocTagRepository>();
            _mockDossierNoteRepository = new Mock<IDossierNoteRepository>();
            _mockDossierHeaderAlertMappingRepository = new Mock<IDossierHeaderAlertMappingRepository>();
            _mockDossierDocRepository = new Mock<IDossierDocRepository>();
            _mockDossierTagMappingRepository = new Mock<IDossierTagMappingRepository>();
            _mockDossierHeaderRepository = new Mock<IDossierHeaderRepository>();
            _mockSharePreSelectionProfileRepository = new Mock<ISharePreSelectionProfileRepository>();
            _mockAlertPreSelectionProfileMappingRepository = new Mock<IAlertPreSelectionProfileMappingRepository>();
            _mockAlertTagMappingRepository = new Mock<IAlertTagMappingRepository>();
            _mockSharedAlertRepository = new Mock<ISharedAlertRepository>();
            _mockNewsAccessCodeRepository = new Mock<INewsAccessCodeRepository>();
            _mockNewsSecurityRoleRepository = new Mock<INewsSecurityRoleRepository>();
            _mockCompanyStatisticsRepository = new Mock<ICompanyStatisticsRepository>();
            _mockPublisherSsoUrlPrefixRepository = new Mock<IPublisherSsoUrlPrefixRepository>();
            _mockDocumentBookmarkRepository = new Mock<IDocumentBookmarkRepository>();
            _mockBookReadingLockRepository = new Mock<IBookReadingLockRepository>();
            _mockExternalDossierEmailDomainWhitelistRepository = new Mock<IExternalDossierEmailDomainWhitelistRepository>();
            _mockCleanupLogger = new Mock<ICleanupLogger>();
            _mockHelpCenterFeedbackRepository = new Mock<IHelpCenterFeedbackRepository>();
            _mockBookContractRepository = new Mock<IBookContractRepository>();
            _mockBookPurchaseCreditTransactionMappingRepository = new Mock<IBookPurchaseCreditTransactionMappingRepository>();
            _mockLibraryCreditTransactionRepository = new Mock<ILibraryCreditTransactionRepository>();
            _mockLibraryCreditRepository = new Mock<ILibraryCreditRepository>();
            _mockLibraryBookRepository = new Mock<ILibraryBookRepository>();
            _mockLibraryCatalogRepository = new Mock<ILibraryCatalogRepository>();
            _mockContentApiWhitelistedIpAddressRepository = new Mock<IContentApiWhitelistedIpAddressRepository>();
            _mockIContentApiPublisherAccessRepository = new Mock<IContentApiPublisherAccessRepository>();
            _mockAwarenessSentRepository = new Mock<IAwarenessSentRepository>();
            _mockHomepageTemplateWidgetPositionRepository = new Mock<IHomepageTemplateWidgetPositionRepository>();
            _mockHomepageLibraryCatalogRepository = new Mock<IHomepageLibraryCatalogRepository>();
            _mockNpsFeedbackCampaignRepository = new Mock<INpsFeedbackCampaignRepository>();
            _mockNpsFeedbackCampaignStatisticRepository = new Mock<INpsFeedbackCampaignStatisticRepository>();
            _mockCompanyLanguageAccessRepository = new Mock<ICompanyLanguageAccessRepository>();
            _mockLibraryCatalogTopicRepository = new Mock<ILibraryCatalogTopicRepository>();
            _mockNewsLanguageMappingRepository = new Mock<INewsLanguageMappingRepository>();
            _mockUserLevelAccessRepository = new Mock<IUserLevelAccessRepository>();
            _mockDossierLogger = new Mock<IDossierLogger>();
            _mockBookshopBasketRepository = new Mock<IBookshopBasketRepository>();
            _mockNotificationRepository = new Mock<INotificationRepository>();
            _mockCitationAcknowledgmentRepository = new Mock<ICitationAcknowledgmentRepository>();
            _mockUserFieldRepository = new Mock<IUserFieldRepository>();
            _mockUserProfessionalRoleRepository = new Mock<IUserProfessionalRoleRepository>();
            _mockDocumentAnnotationRepository = new Mock<IDocumentAnnotationRepository>();
            _mockDocumentAnnotationHighlightedTextRepository = new Mock<IDocumentAnnotationHighlightedTextRepository>();
            _mockBookshopBookPurchaseQuestionnaireRepository = new Mock<IBookshopBookPurchaseQuestionnaireRepository>();
            _mockInternalContentRepository = new Mock<IInternalContentRepository>();
            _mockCompanyCleanupUnitOfWork = new CompanyCleanupUnitOfWork(_mockAppUserRepository.Object, _mockCustomerSsoDetailsRepository.Object, _mockCompanyRepository.Object, _mockAppUserRoleRepository.Object, _mockUserPreferencesRepository.Object, _mockDossierRepository.Object, _mockAlertRepository.Object, _mockPreSelectionProfilesRepository.Object, _mockAccessCodeRepository.Object, _mockExcludedPublicSourceRepository.Object, _mockInternalDocumentSourceRepository.Object, _mockPublisherContractRepository.Object, _mockPubTitleContractRepository.Object, _mockBookLicenseRepository.Object, _mockBookPurchaseRepository.Object, _mockCompanySsoRepository.Object, _mockCustomerSsoConfigurationRepository.Object, _mockFeatureRoleAccessRepository.Object, _mockCustomLinkRepository.Object, _mockKnowhowCustomerRepository.Object, _mockSyncProgramRegistrationCodeRepository.Object, _mockNewsRepository.Object, _mockNewsUserMappingRepository.Object, _mockWebsiteTourRepository.Object, _mockSourceAccessRightsChangeRepository.Object,
                _mockCompanyAccessRepository.Object, _mockCompanySsoSamlDataRepository.Object,
                _mockCustomerEmailSuffixRepository.Object, _mockRecentlyViewedCompanyRepository.Object, _mockCustomerIpRepository.Object,
                _mockSelfServiceEmailSuffixRepository.Object,
                _mockSharedDossierRepository.Object,
                _mockHomepageAwarenessRepository.Object, _mockHomepageDossierRepository.Object,
                _mockHomepageTemplateAwarenessRepository.Object,
                _mockHomepageTemplateDossierRepository.Object, _mockHomepageTemplateRepository.Object,
                _mockHomepageTemplateSourceRepository.Object,
                _mockShareHomepageTemplateDepartmentRepository.Object,
                _mockShareHomepageTemplateIndividualRepository.Object,
                _mockAccessRightsDetailsRepository.Object,
                _mockRecentSearchRepository.Object, _mockUserAccessRepository.Object, _mockCompanySiteAccessRepository.Object,
                _mockFeatureUserAccessRepository.Object, _mockHomepageWidgetPositionRepository.Object,
                _mockHomepageRssFeedRepository.Object, _mockHomepageBronnenRepository.Object, _mockPublisherRepository.Object,
                _mockHomepageTemplateRssRepository.Object, _mockHomepageTemplateCustomLinkRepository.Object,
                _mockHomepageKnowhowFilterRepository.Object, _mockNewsletterRecipientRepository.Object, _mockNewsletterExternalRecipientRepository.Object, _mockNpsFeedbackCampaignLogRepository.Object,
                 _mockDossierDocTagRepository.Object, _mockDossierNoteRepository.Object, _mockDossierHeaderAlertMappingRepository.Object,
                _mockDossierDocRepository.Object, _mockDossierTagMappingRepository.Object, _mockDossierHeaderRepository.Object, _mockSharePreSelectionProfileRepository.Object,
                _mockAlertPreSelectionProfileMappingRepository.Object, _mockAlertTagMappingRepository.Object, _mockSharedAlertRepository.Object,
                _mockNewsAccessCodeRepository.Object, _mockNewsSecurityRoleRepository.Object, _mockCompanyStatisticsRepository.Object, _mockPublisherSsoUrlPrefixRepository.Object,
                _mockExternalDossierEmailDomainWhitelistRepository.Object, _mockDocumentBookmarkRepository.Object, _mockBookReadingLockRepository.Object, _mockHelpCenterFeedbackRepository.Object, _mockBookContractRepository.Object,
                _mockLibraryCreditRepository.Object, _mockLibraryCreditTransactionRepository.Object, _mockBookPurchaseCreditTransactionMappingRepository.Object, _mockLibraryBookRepository.Object, _mockLibraryCatalogRepository.Object, _mockIContentApiPublisherAccessRepository.Object, _mockContentApiWhitelistedIpAddressRepository.Object, _mockAwarenessSentRepository.Object, _mockHomepageTemplateWidgetPositionRepository.Object, _mockHomepageLibraryCatalogRepository.Object, _mockNpsFeedbackCampaignRepository.Object, _mockNpsFeedbackCampaignStatisticRepository.Object, _mockCompanyLanguageAccessRepository.Object, _mockLibraryCatalogTopicRepository.Object, _mockNewsLanguageMappingRepository.Object,
                _mockUserLevelAccessRepository.Object, _mockBookshopBasketRepository.Object, _mockNotificationRepository.Object, _mockCitationAcknowledgmentRepository.Object,
                _mockUserFieldRepository.Object, _mockUserProfessionalRoleRepository.Object, _mockDocumentAnnotationRepository.Object, _mockDocumentAnnotationHighlightedTextRepository.Object, _mockBookshopBookPurchaseQuestionnaireRepository.Object, _mockInternalContentRepository.Object);
            _target = new CompanyCleanup(SubSiteCode.LegalIntelligence, _mockCompanyCleanupUnitOfWork, _mockCleanupLogger.Object, _mockDossierLogger.Object)
            {
                UiCultureCode = CultureCode.DutchNetherlands
            };
            InitializeTest();
        }
        #endregion

        #region Methods

        /// <summary>
        /// Scenario: Request to no companies records found for processing hard delete
        /// Expectation: The DeleteCompanies function should call methods from repositories and InsertLog from business
        /// </summary>
        [TestMethod]
        public void HardDeleteCompaniesFoundTest()
        {
            //Arrange
            _mockCompanyRepository.Setup(x => x.GetHardDeleteCompanyIds()).Verifiable();

            //Act
            _target.HardDelete(CleanupMode.Process);

            //Assert
            _mockCompanyRepository.Verify();

        }

        /// <summary>
        /// Scenario: Request to no companies records found for processing hard delete
        /// Expectation: The DeleteCompanies function should call methods from repositories and InsertLog from business
        /// </summary>
        [TestMethod]
        public void HardDeleteNoCompaniesFoundTest()
        {
            //Arrange
            _mockCompanyRepository.Setup(x => x.GetHardDeleteCompanyIds()).Verifiable();
            _mockCompanyRepository.Setup(x => x.GetCompaniesForSoftDeletion()).Verifiable();

            //Act
            var actual = _target.HardDelete(CleanupMode.Process);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Request to hard delete process during throws sql exceptions
        /// Expectation: Log the exception details and assert message and stack trace
        /// </summary>
        [TestMethod]
        public void HardDeleteSqlExceptionTest()
        {
            //Arrange
            _mockCompanyRepository.Setup(x => x.GetHardDeleteCompanyIds()).Returns(Data);
            var exception = FormatterServices.GetUninitializedObject(typeof(SqlException)) as SqlException;
            _mockCustomerSsoDetailsRepository.Setup(x => x.Delete(It.IsAny<List<int>>())).Throws(exception);

            //Act
            var actual = _target.HardDelete(CleanupMode.Process);

            //Assert
            _mockCompanyRepository.Verify();
            _mockCustomerSsoDetailsRepository.Verify();
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Request to hard delete process during throws exceptions
        /// Expectation: Log the exception details and assert message and stack trace
        /// </summary>
        [TestMethod]
        public void HardDeleteExceptionTest()
        {
            //Arrange
            _mockCompanyRepository.Setup(x => x.GetHardDeleteCompanyIds()).Returns(Data);
            var exception = FormatterServices.GetUninitializedObject(typeof(Exception)) as Exception;
            _mockAlertRepository.Setup(x => x.DeleteAlertByCompanyId(It.IsAny<List<int>>())).Throws(exception);

            //Act
            var actual = _target.HardDelete(CleanupMode.Process);

            //Assert
            _mockCompanyRepository.Verify();
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Request to remove companies with  parameters
        /// Expectation: The DeleteCompanies function should call methods from repositories and InsertLog from business
        /// </summary>
        [SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void HardDeleteTest()
        {
            //Arrange
            _mockCompanyRepository.Setup(x => x.GetHardDeleteCompanyIds()).Returns(Data);
            _mockAppUserRepository.Setup(x => x.GetUsersByCompanyId(It.IsAny<List<int>>())).Returns(Users);
            _mockAccessRightsDetailsRepository.Setup(x => x.DeleteByCompanyId(It.IsAny<List<int>>())).Verifiable();
            _mockCompanyAccessRepository.Setup(x => x.DeleteByCompanyId(It.IsAny<List<int>>())).Verifiable();
            _mockCompanyRepository.Setup(x => x.DeleteCompanySiteAccesses(It.IsAny<List<int>>())).Verifiable();
            _mockCompanySsoSamlDataRepository.Setup(x => x.DeleteByCompanyId(It.IsAny<List<int>>())).Verifiable();
            _mockCompanyRepository.Setup(x => x.DeleteCompanyStatisticsByCompanyId(It.IsAny<List<int>>())).Verifiable();
            _mockCustomerEmailSuffixRepository.Setup(x => x.DeleteByCompanyId(It.IsAny<List<int>>())).Verifiable();
            _mockCustomerIpRepository.Setup(x => x.DeleteByCompanyId(It.IsAny<List<int>>())).Verifiable();
            _mockCustomerSsoDetailsRepository.Setup(x => x.DeletePublisherSsoUrlPrefixByCompanyId(It.IsAny<List<int>>())).Verifiable();
            _mockCustomerSsoDetailsRepository.Setup(x => x.DeleteSsoDataPrefixByCompanyId(It.IsAny<List<int>>())).Verifiable();
            _mockCustomerSsoDetailsRepository.Setup(x => x.DeleteCompanySsoDataByCompanyId(It.IsAny<List<int>>())).Verifiable();
            _mockCustomerSsoDetailsRepository.Setup(x => x.Delete(It.IsAny<List<int>>())).Verifiable();

            _mockExcludedPublicSourceRepository.Setup(x => x.Delete(It.IsAny<List<int>>())).Verifiable();
            _mockInternalDocumentSourceRepository.Setup(x => x.DeleteByCompanyId(It.IsAny<List<int>>())).Verifiable();
            _mockPublisherContractRepository.Setup(x => x.DeleteByCompanyId(It.IsAny<List<int>>())).Verifiable();
            _mockPubTitleContractRepository.Setup(x => x.DeleteByCompanyId(It.IsAny<List<int>>())).Verifiable();
            _mockCustomerSsoDetailsRepository.Setup(x => x.Delete(It.IsAny<List<int>>())).Verifiable();

            _mockCustomerSsoConfigurationRepository.Setup(x => x.DeleteCustomerSsoSetupByCompanyId(It.IsAny<List<int>>())).Verifiable();
            _mockCustomerSsoConfigurationRepository.Setup(x => x.DeleteByCompanyId(It.IsAny<List<int>>())).Verifiable();
            _mockDossierRepository.Setup(x => x.DeleteExternalDossierEmailByCompanyId(It.IsAny<List<int>>())).Verifiable();
            _mockCompanyRepository.Setup(x => x.DeleteRecentlyViewCompany(It.IsAny<List<int>>())).Verifiable();
            _mockCompanyRepository.Setup(x => x.DeleteSelfServiceEmailSuffix(It.IsAny<List<int>>())).Verifiable();

            _mockFeatureRoleAccessRepository.Setup(x => x.DeleteByCompanyId(It.IsAny<List<int>>())).Verifiable();
            _mockFeatureUserAccessRepository.Setup(x => x.DeleteFeatureCompanyAndUserAccessByCompanyIds(It.IsAny<List<int>>())).Verifiable();

            _mockHomepageAwarenessRepository.Setup(x => x.DeleteByUserId(It.IsAny<List<int>>())).Verifiable();
            _mockHomepageTemplateAwarenessRepository.Setup(x => x.DeleteByUserId(It.IsAny<List<int>>())).Verifiable();
            _mockHomepageDossierRepository.Setup(x => x.DeleteByUserId(It.IsAny<List<int>>())).Verifiable();
            _mockHomepageTemplateRssRepository.Setup(x => x.DeleteByUserId(It.IsAny<List<int>>())).Verifiable();
            _mockCustomLinkRepository.Setup(x => x.DeleteByUserId(It.IsAny<List<int>>())).Verifiable();
            _mockHomepageTemplateCustomLinkRepository.Setup(x => x.DeleteByUserId(It.IsAny<List<int>>())).Verifiable();
            _mockHomepageBronnenRepository.Setup(x => x.DeleteBronnenByUserId(It.IsAny<List<int>>())).Verifiable();
            _mockShareHomepageTemplateIndividualRepository.Setup(x => x.DeleteByUserId(It.IsAny<List<int>>())).Verifiable();
            _mockHomepageTemplateRepository.Setup(x => x.DeleteTemplateSourceByUserId(It.IsAny<List<int>>())).Verifiable();
            _mockKnowhowCustomerRepository.Setup(x => x.DeleteKnowhowCustomerIntegrationByUserId(It.IsAny<List<int>>())).Verifiable();
            _mockKnowhowCustomerRepository.Setup(x => x.DeleteByUserId(It.IsAny<List<int>>())).Verifiable();
            _mockHomepageLibraryCatalogRepository.Setup(x => x.DeleteByUserId(It.IsAny<List<int>>())).Verifiable();

            _mockNewsAccessCodeRepository.Setup(x => x.DeleteByCompanyId(It.IsAny<List<int>>())).Verifiable();
            _mockNewsSecurityRoleRepository.Setup(x => x.DeleteByCompanyId(It.IsAny<List<int>>())).Verifiable();
            _mockNewsUserMappingRepository.Setup(x => x.DeleteByCompanyId(It.IsAny<List<int>>())).Verifiable();
            _mockNewsLanguageMappingRepository.Setup(x => x.DeleteByCompanyId(It.IsAny<List<int>>())).Verifiable();
            _mockNewsRepository.Setup(x => x.DeleteByCompanyId(It.IsAny<List<int>>())).Verifiable();

            _mockSyncProgramRegistrationCodeRepository.Setup(x => x.DeallocateRegistrationCode(It.IsAny<List<int>>())).Verifiable();

            _mockAlertPreSelectionProfileMappingRepository.Setup(x => x.DeleteByUserId(It.IsAny<List<int>>())).Verifiable();
            _mockAlertTagMappingRepository.Setup(x => x.DeleteByUserId(It.IsAny<List<int>>())).Verifiable();
            _mockSharedAlertRepository.Setup(x => x.DeleteByUserId(It.IsAny<List<int>>())).Verifiable();
            _mockAlertRepository.Setup(x => x.DeleteAlertByUserId(It.IsAny<List<int>>())).Verifiable();

            _mockDossierDocTagRepository.Setup(x => x.DeleteByUserId(It.IsAny<List<int>>())).Verifiable();
            _mockDossierNoteRepository.Setup(x => x.DeleteByUserId(It.IsAny<List<int>>())).Verifiable();
            _mockDossierHeaderAlertMappingRepository.Setup(x => x.DeleteAlertByUserId(It.IsAny<List<int>>())).Verifiable();
            _mockHomepageTemplateDossierRepository.Setup(x => x.DeleteByUserId(It.IsAny<List<int>>())).Verifiable();
            _mockNewsletterRecipientRepository.Setup(x => x.DeleteByCompanyId(It.IsAny<List<int>>())).Verifiable();
            _mockNewsletterRecipientRepository.Setup(x => x.DeleteDepartmentByCompanyId(It.IsAny<List<int>>())).Verifiable();
            _mockDossierDocRepository.Setup(x => x.DeleteArchiveByUserId(It.IsAny<List<int>>())).Verifiable();
            _mockDossierRepository.Setup(x => x.DeleteArchiveDossierByUserId(It.IsAny<List<int>>())).Verifiable();
            _mockDossierRepository.Setup(x => x.DeleteArchiveDossierByUserId(It.IsAny<List<int>>())).Verifiable();

            _mockPreSelectionProfilesRepository.Setup(x => x.DeletePreSelectionProfileSiteMappingByUserId(It.IsAny<List<int>>())).Verifiable();
            _mockPreSelectionProfilesRepository.Setup(x => x.DeleteShareCustomFilterProfileDepartmentByUserId(It.IsAny<List<int>>())).Verifiable();
            _mockPreSelectionProfilesRepository.Setup(x => x.DeleteSharePreSelectionProfilesByUserId(It.IsAny<List<int>>())).Verifiable();
            _mockPreSelectionProfilesRepository.Setup(x => x.DeleteSharePreSelectionProfilesUserByCustomFilterId(It.IsAny<List<int>>())).Verifiable();
            _mockPreSelectionProfilesRepository.Setup(x => x.DeleteCustomFilterByUserId(It.IsAny<List<int>>())).Verifiable();

            _mockNpsFeedbackCampaignLogRepository.Setup(x => x.DeleteByCompanyId(It.IsAny<List<int>>())).Verifiable();

            _mockAppUserRoleRepository.Setup(x => x.DeleteAppUserRoleByCompanyId(It.IsAny<List<int>>())).Verifiable();
            _mockWebsiteTourRepository.Setup(x => x.DeleteByCompanyId(It.IsAny<List<int>>())).Verifiable();
            _mockUserPreferencesRepository.Setup(x => x.DeleteByCompanyId(It.IsAny<List<int>>())).Verifiable();
            _mockBookLicenseRepository.Setup(x => x.DeleteBookReadingLockByCompanyId(It.IsAny<List<int>>())).Verifiable();
            _mockBookContractRepository.Setup(x => x.DeleteByCompanyIds(It.IsAny<List<int>>())).Verifiable();
            _mockBookPurchaseCreditTransactionMappingRepository.Setup(x => x.DeleteByCompanyIds(It.IsAny<List<int>>())).Verifiable();
            _mockLibraryCreditTransactionRepository.Setup(x => x.DeleteByCompanyIds(It.IsAny<List<int>>())).Verifiable();
            _mockLibraryCreditRepository.Setup(x => x.DeleteByCompanyIds(It.IsAny<List<int>>())).Verifiable();
            _mockCompanyRepository.Setup(x => x.DeleteCompanyDataByCompanyId(It.IsAny<List<int>>())).Verifiable();
            _mockCompanyRepository.Setup(x => x.HardDeleteCompanies(It.IsAny<List<int>>())).Verifiable();

            _mockAppUserRepository.Setup(x => x.DeleteHomepageWidgetPositionByUserId(It.IsAny<List<int>>())).Verifiable();
            _mockAppUserRepository.Setup(x => x.DeleteHomepageKnowhowFilterByUserId(It.IsAny<List<int>>())).Verifiable();
            _mockAppUserRepository.Setup(x => x.DeleteNewsletterRecipientByUserId(It.IsAny<List<int>>())).Verifiable();
            _mockAwarenessSentRepository.Setup(x => x.RemoveAwarenessSentByUserIds(It.IsAny<List<int>>())).Verifiable();
            _mockCompanyLanguageAccessRepository.Setup(x => x.DeleteByCompanyIds(It.IsAny<List<int>>())).Verifiable();
            _mockLibraryCatalogRepository.Setup(x => x.DeleteByCompanyIds(It.IsAny<List<int>>())).Verifiable();
            _mockLibraryCatalogTopicRepository.Setup(x => x.DeleteByCompanyId(It.IsAny<ICollection<int>>())).Verifiable();

            _mockDossierHeaderAlertMappingRepository.Setup(x => x.DeleteAlertByUserId(It.IsAny<List<int>>())).Returns(DossierAlertMappingList);
            _mockDossierHeaderAlertMappingRepository.Setup(x => x.DeleteDossierByUserId(It.IsAny<List<int>>())).Returns(DossierAlertMappingList);
            _mockDossierHeaderAlertMappingRepository.Setup(x => x.DeleteMappedDossierByUserId(It.IsAny<List<int>>())).Returns(DossierAlertMappingList);
            _mockDossierLogger.Setup(x => x.LogDossierAlertMapping(It.IsAny<DossierHeaderAlertMappingLog>())).Verifiable();
            _mockBookshopBasketRepository.Setup(x => x.DeleteByUserIds(It.IsAny<List<int>>())).Verifiable();
            _mockNotificationRepository.Setup(x => x.DeleteByCompanyIds(It.IsAny<List<int>>())).Verifiable();
            _mockCitationAcknowledgmentRepository.Setup(x => x.DeleteByCompanyIds(It.IsAny<List<int>>())).Verifiable();
            _mockUserFieldRepository.Setup(x => x.DeleteByCompanyIds(It.IsAny<List<int>>())).Verifiable();
            _mockUserProfessionalRoleRepository.Setup(x => x.DeleteByCompanyIds(It.IsAny<List<int>>())).Verifiable();
            _mockBookshopBookPurchaseQuestionnaireRepository.Setup(x => x.DeleteByUserIds(It.IsAny<List<int>>())).Verifiable();
            _mockInternalContentRepository.Setup(x => x.DeleteByCompanyIds(It.IsAny<List<int>>())).Verifiable();
            _mockDocumentAnnotationRepository.Setup(x=>x.DeleteByUserId(It.IsAny<List<int>>())).Verifiable();
            _mockDocumentAnnotationHighlightedTextRepository.Setup(x => x.DeleteByUserId(It.IsAny<List<int>>())).Verifiable();
            _mockDocumentAnnotationRepository.Setup(x => x.DeleteDocumentAnnotationDossierNoteMappingByUserIds(It.IsAny<List<int>>())).Verifiable();

            //Act
            _target.HardDelete(CleanupMode.Process);

            //Assert
            _mockAccessRightsDetailsRepository.Verify();
            _mockCompanyRepository.Verify();
            _mockCompanySsoSamlDataRepository.Verify();
            _mockCustomerEmailSuffixRepository.Verify();
            _mockCustomerIpRepository.Verify();
            _mockCustomerSsoDetailsRepository.Verify();
            _mockExcludedPublicSourceRepository.Verify();
            _mockInternalDocumentSourceRepository.Verify();
            _mockPublisherContractRepository.Verify();
            _mockCustomerSsoDetailsRepository.Verify();
            _mockPubTitleContractRepository.Verify();
            _mockCustomerSsoConfigurationRepository.Verify();
            _mockDossierRepository.Verify();
            _mockFeatureRoleAccessRepository.Verify();
            _mockFeatureUserAccessRepository.Verify();
            _mockHomepageAwarenessRepository.Verify();
            _mockHomepageTemplateAwarenessRepository.Verify();
            _mockHomepageDossierRepository.Verify();
            _mockHomepageTemplateDossierRepository.Verify();
            _mockPreSelectionProfilesRepository.Verify();
            _mockHomepageTemplateRssRepository.Verify();
            _mockCustomLinkRepository.Verify();
            _mockHomepageTemplateCustomLinkRepository.Verify();
            _mockHomepageBronnenRepository.Verify();
            _mockShareHomepageTemplateIndividualRepository.Verify();
            _mockHomepageTemplateRepository.Verify();
            _mockKnowhowCustomerRepository.Verify();
            _mockNewsRepository.Verify();
            _mockSyncProgramRegistrationCodeRepository.Verify();
            _mockAlertRepository.Verify();
            _mockAppUserRoleRepository.Verify();
            _mockWebsiteTourRepository.Verify();
            _mockBookLicenseRepository.Verify();
            _mockNpsFeedbackCampaignLogRepository.Verify();
            _mockAppUserRepository.Verify();
            _mockDossierDocTagRepository.Verify();
            _mockDossierNoteRepository.Verify();
            _mockDossierHeaderAlertMappingRepository.Verify();
            _mockDossierDocRepository.Verify();
            _mockAlertPreSelectionProfileMappingRepository.Verify();
            _mockAlertTagMappingRepository.Verify();
            _mockSharedAlertRepository.Verify();
            _mockNewsAccessCodeRepository.Verify();
            _mockNewsSecurityRoleRepository.Verify();
            _mockBookContractRepository.Verify();
            _mockBookPurchaseCreditTransactionMappingRepository.Verify();
            _mockLibraryCreditTransactionRepository.Verify();
            _mockLibraryCreditRepository.Verify();
            _mockAwarenessSentRepository.Verify();
            _mockHomepageLibraryCatalogRepository.Verify();
            _mockCompanyLanguageAccessRepository.Verify();
            _mockLibraryCatalogRepository.Verify();
            _mockLibraryCatalogTopicRepository.Verify();
            _mockDossierLogger.Verify(x => x.LogDossierAlertMapping(It.IsAny<DossierHeaderAlertMappingLog>()));
            _mockBookshopBasketRepository.Verify();
            _mockNotificationRepository.Verify();
            _mockCitationAcknowledgmentRepository.Verify();
            _mockUserFieldRepository.Verify();
            _mockUserProfessionalRoleRepository.Verify();
            _mockBookshopBookPurchaseQuestionnaireRepository.Verify();
            _mockInternalContentRepository.Verify();
            _mockDocumentAnnotationRepository.Verify();
            _mockDocumentAnnotationHighlightedTextRepository.Verify();
         }

        /// <summary>
        /// Scenario: Request to cleanup companies
        /// Expectation: The DeleteCompanies function should call methods from repositories
        /// </summary>
        [TestMethod]
        public void SoftDeleteTest()
        {
            //Arrange
            _mockCompanyRepository.Setup(x => x.GetCompaniesForSoftDeletion()).Returns(Data).Verifiable();
            _mockAppUserRepository.Setup(x => x.GetUserDataForDeleteCompany(It.IsAny<List<int>>())).Returns(AppUserDatAppUserDtos);

            //Act
            var actual = _target.SoftDelete(CleanupMode.Process);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Request to no soft delete cleanup companies found.
        /// Expectation: The no  deleteCompanies function should call methods from repositories 
        /// </summary>
        [TestMethod]
        public void SoftDeleteNoCompanyFoundTest()
        {
            //Arrange
            _mockCompanyRepository.Setup(x => x.GetCompaniesForSoftDeletion()).Verifiable();

            //Act
            var actual = _target.SoftDelete(CleanupMode.Process);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Softs the delete SQL exception test.
        /// Expectation: Error and status return 
        /// </summary>
        [TestMethod]
        public void SoftDeleteSqlExceptionTest()
        {
            //Arrange
            _mockCompanyRepository.Setup(x => x.GetCompaniesForSoftDeletion()).Returns(Data).Verifiable();
            _mockAppUserRepository.Setup(x => x.GetUserDataForDeleteCompany(It.IsAny<List<int>>())).Returns(AppUserDatAppUserDtos);
            var exception = FormatterServices.GetUninitializedObject(typeof(SqlException)) as SqlException;
            _mockHomepageAwarenessRepository.Setup(x => x.DeleteByCompanyId(It.IsAny<List<int>>())).Throws(exception);

            //Act
            var actual = _target.SoftDelete(CleanupMode.Process);

            //Assert
            _mockHomepageAwarenessRepository.Verify();
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Softs the delete exception test.
        /// Expectation: Error and status return 
        /// </summary>
        [TestMethod]
        public void SoftDeleteExceptionTest()
        {
            //Arrange
            _mockCompanyRepository.Setup(x => x.GetCompaniesForSoftDeletion()).Returns(Data).Verifiable();
            _mockAppUserRepository.Setup(x => x.GetUserDataForDeleteCompany(It.IsAny<List<int>>())).Returns(AppUserDatAppUserDtos);
            var exception = FormatterServices.GetUninitializedObject(typeof(Exception)) as Exception;
            _mockHomepageAwarenessRepository.Setup(x => x.DeleteByCompanyId(It.IsAny<List<int>>())).Throws(exception);

            //Act
            var actual = _target.SoftDelete(CleanupMode.Process);

            //Assert
            _mockHomepageAwarenessRepository.Verify();
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Request to no soft delete cleanup companies found.
        /// Expectation: The no  deleteCompanies function should call methods from repositories 
        /// </summary>
        [TestMethod]
        public void GetSoftDeleteCompanyUserDataTest()
        {
            //Arrange
            _mockAppUserRepository.Setup(x => x.GetSoftDeleteUsers()).Returns(Data);

            //Act
            var actual = _target.GetSoftDeleteUserData(DeletedUsersData, CompanyData);

            //Assert
            Assert.IsNotNull(actual);

        }

        /// <summary>
        /// Scenario: Request to no soft delete cleanup companies null test.
        /// Expectation: The no data found when it should call methods from repositories 
        /// </summary>
        [TestMethod]
        public void GetSoftDeleteCompanyUserNullDataTest()
        {
            //Arrange
            _mockAppUserRepository.Setup(x => x.GetSoftDeleteUsers()).Returns(Data);

            //Act
            var actual = _target.GetSoftDeleteUserData(DeletedUsersData, null);

            //Assert
            Assert.IsNotNull(actual);

        }

        #endregion

        #region TestData

        /// <summary>
        /// Gets the users.
        /// </summary>
        /// <value>
        /// The users.
        /// </value>
        public static ICollection<int> Users
        {
            get
            {
                var selectedIdValue = new List<int>
                    {
                        842,
                        753,
                        900,
                        1111,
                        1731
                    };
                return selectedIdValue;
            }
        }

        /// <summary>
        /// Gets the application user dat application user dtos.
        /// </summary>
        /// <value>
        /// The application user dat application user dtos.
        /// </value>
        private static List<AppUserDTO> AppUserDatAppUserDtos => new List<AppUserDTO>
        {
            new AppUserDTO{UserID = 1},
              new AppUserDTO{UserID = 2}
        };

        /// <summary>
        /// Gets the logged in company data.
        /// </summary>
        /// <value>
        /// The logged in company data.
        /// </value>
        private static List<CleanupDeleteReason> CompanyData => new List<CleanupDeleteReason>
        {
            new CleanupDeleteReason{Id = 1,DeletedReason = "Deleted from expire",DeletedUsers = DeletedUsersData},
              new CleanupDeleteReason{Id = 2,DeletedReason = "Deleted from date",DeletedUsers=DeletedUsersData},
        };

        /// <summary>
        /// Gets the deleted data.
        /// </summary>
        /// <value>
        /// The data.
        /// </value>
        [SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        public static DataSet Data
        {
            get
            {
                var data = new DataSet { Locale = CultureInfo.InvariantCulture };
                DataTable dt = new DataTable { TableName = "Data", Locale = CultureInfo.InvariantCulture };
                dt.Columns.Add("Id", typeof(int));
                dt.Columns.Add("DeleteReason", typeof(string));
                dt.Columns.Add("Name", typeof(string));
                dt.Rows.Add(101, CleanupMessageConstants.HardDeleteMessage, "abc test");
                dt.Rows.Add(102, "Deleted from date", "test");
                data.Tables.Add(dt);
                return data;
            }
        }

        /// <summary>
        /// Gets the deleted users.
        /// </summary>
        /// <value>
        /// The deleted users.
        /// </value>
        private static List<CleanupDetails> DeletedUsersData => new List<CleanupDetails>
        {
            new CleanupDetails{ UserId= 1,UserEmail = "test@test.com",CompanyId = 23,DeletedReason = "Deleted from expire"},
             new CleanupDetails{ UserId= 2,UserEmail = "test@test.com",CompanyId = 233,DeletedReason = "Deleted from expire"},
        };

        /// <summary>
        /// Gets the dossier alert mapping list.
        /// </summary>
        /// <value>
        /// The dossier alert mapping list.
        /// </value>
        private static ICollection<DossierHeaderAlertMappingDTO> DossierAlertMappingList => new List<DossierHeaderAlertMappingDTO>
        {
            new DossierHeaderAlertMappingDTO { DossierID = 1, DossierHeaderID = 1, AlertID = 1 },
            new DossierHeaderAlertMappingDTO { DossierID = 2, DossierHeaderID = 2, AlertID = 2 }
        };

        #endregion
    }
}
