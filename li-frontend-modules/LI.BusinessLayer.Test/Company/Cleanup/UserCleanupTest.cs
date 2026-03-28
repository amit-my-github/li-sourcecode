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
using LI.Model.BusinessModel.Dossier;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Runtime.Serialization;

namespace LI.BusinessLayer.Test.Company.Cleanup
{
    /// <summary>
    /// User cleanup test class
    /// </summary>
    [SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
    [TestClass]
    public class UserCleanupTest : TestBase
    {
        #region Member Variables

        /// <summary>
        /// The target
        /// </summary>
        private IUserCleanup _target;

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
        /// The mock user professional role repository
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
            _mockCleanupLogger = new Mock<ICleanupLogger>();
            _mockNpsFeedbackCampaignLogRepository = new Mock<INpsFeedbackCampaignLogRepository>();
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
            _mockExternalDossierEmailDomainWhitelistRepository = new Mock<IExternalDossierEmailDomainWhitelistRepository>();
            _mockDocumentBookmarkRepository = new Mock<IDocumentBookmarkRepository>();
            _mockBookReadingLockRepository = new Mock<IBookReadingLockRepository>();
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
                _mockRecentSearchRepository.Object, _mockUserAccessRepository.Object, _mockCompanySiteAccessRepository.Object, _mockFeatureUserAccessRepository.Object, _mockHomepageWidgetPositionRepository.Object,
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
            _target = new UserCleanup(SubSiteCode.LegalIntelligence, _mockCompanyCleanupUnitOfWork, _mockCleanupLogger.Object, _mockDossierLogger.Object)
            {
                UiCultureCode = CultureCode.DutchNetherlands
            };
            InitializeTest();
        }
        #endregion

        #region Methods

        /// <summary>
        /// Scenario: Request to soft delete user
        /// Expectation: Return the soft delete no of users 
        /// </summary>
        [TestMethod]
        public void SoftDeleteUsersTest()
        {
            _mockAppUserRepository.Setup(x => x.GetUserForSoftDeletion()).Returns(UserInformation).Verifiable();
            //Act
            var actual = _target.SoftDelete(CleanupMode.Process);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Request to no users found soft delete no users  
        /// Expectation: The soft delete no of users zero
        /// </summary>
        [TestMethod]
        public void SoftDeleteNoUsersTest()
        {
            _mockAppUserRepository.Setup(x => x.GetUserForSoftDeletion()).Verifiable();
            //Act
            var actual = _target.SoftDelete(CleanupMode.Process);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Request to no users found hard delete no users 
        /// Expectation: The hard delete no of users zero
        /// </summary>
        [TestMethod]
        public void HardDeleteNoUsersTest()
        {
            _mockAppUserRepository.Setup(x => x.GetHardDeleteUserIds()).Verifiable();
            //Act
            var actual = _target.HardDelete(CleanupMode.Process);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Request to hard delete process during throws exceptions
        /// Expectation: Log the exception details and assert message and stack trace
        /// </summary>
        [TestMethod]
        public void HardDeleteExceptionTest()
        {
            _mockAppUserRepository.Setup(x => x.GetHardDeleteUserIds()).Returns(UserInformation);
            var exception = FormatterServices.GetUninitializedObject(typeof(Exception)) as Exception;
            _mockAlertPreSelectionProfileMappingRepository.Setup(x => x.DeleteByUserId(It.IsAny<List<int>>())).Throws(exception);

            //Act
            var actual = _target.HardDelete(CleanupMode.Process);

            //Assert
            _mockCompanyRepository.Verify();
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Request to hard delete users data.
        /// Expectation: The hard delete uses must be deleted
        /// </summary>
        [SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void HardDeleteUsersTest()
        {
            _mockAppUserRepository.Setup(x => x.GetHardDeleteUserIds()).Returns(UserInformation).Verifiable();
            _mockAlertPreSelectionProfileMappingRepository.Setup(x => x.DeleteByUserId(It.IsAny<List<int>>())).Verifiable();
            _mockAlertTagMappingRepository.Setup(x => x.DeleteByUserId(It.IsAny<List<int>>())).Verifiable();
            _mockDossierHeaderAlertMappingRepository.Setup(x => x.DeleteAlertByUserId(It.IsAny<List<int>>())).Verifiable();
            _mockSharedAlertRepository.Setup(x => x.Delete(It.IsAny<List<int>>())).Verifiable();
            _mockAlertRepository.Setup(x => x.DeleteAlertByUserId(It.IsAny<List<int>>())).Verifiable();
            _mockDossierDocRepository.Setup(x => x.DeleteByUserId(It.IsAny<List<int>>())).Verifiable();
            _mockDossierHeaderAlertMappingRepository.Setup(x => x.DeleteDossierByUserId(It.IsAny<List<int>>())).Verifiable();
            _mockDossierTagMappingRepository.Setup(x => x.DeleteByUserId(It.IsAny<List<int>>())).Verifiable();
            _mockHomepageTemplateDossierRepository.Setup(x => x.DeleteDossierByUserId(It.IsAny<List<int>>())).Verifiable();
            _mockNewsletterRecipientRepository.Setup(x => x.DeleteDossierByUserId(It.IsAny<List<int>>())).Verifiable();
            _mockSharedDossierRepository.Setup(x => x.DeleteDossierByUserId(It.IsAny<List<int>>())).Verifiable();
            _mockSharedDossierRepository.Setup(x => x.DeleteByUserId(It.IsAny<List<int>>())).Verifiable();
            _mockDossierRepository.Setup(x => x.DeleteByUserId(It.IsAny<List<int>>())).Verifiable();
            _mockAlertPreSelectionProfileMappingRepository.Setup(x => x.DeleteCustomFilterMappingByUserId(It.IsAny<List<int>>())).Verifiable();
            _mockPreSelectionProfilesRepository.Setup(x => x.DeletePreSelectionProfileSiteMappingByUserId(It.IsAny<List<int>>())).Verifiable();
            _mockPreSelectionProfilesRepository.Setup(x => x.DeleteShareCustomFilterProfileDepartmentByUserId(It.IsAny<List<int>>())).Verifiable();
            _mockPreSelectionProfilesRepository.Setup(x => x.DeleteSharePreSelectionProfilesByUserId(It.IsAny<List<int>>())).Verifiable();
            _mockPreSelectionProfilesRepository.Setup(x => x.DeleteCustomFilterByUserId(It.IsAny<List<int>>())).Verifiable();
            _mockAppUserRepository.Setup(x => x.DeleteAppUserRoleByUserId(It.IsAny<List<int>>())).Verifiable();
            _mockWebsiteTourRepository.Setup(x => x.DeleteByUserId(It.IsAny<List<int>>())).Verifiable();
            _mockUserPreferencesRepository.Setup(x => x.DeleteByUserId(It.IsAny<List<int>>())).Verifiable();
            _mockBookLicenseRepository.Setup(x => x.DeleteBookReadingLockByUserId(It.IsAny<List<int>>())).Verifiable();
            _mockAppUserRepository.Setup(x => x.HardDeleteUsers(It.IsAny<List<int>>())).Verifiable();
            _mockHomepageAwarenessRepository.Setup(x => x.DeleteByUserId(It.IsAny<List<int>>())).Verifiable();
            _mockHomepageBronnenRepository.Setup(x => x.DeleteBronnenByUserId(It.IsAny<List<int>>())).Verifiable();
            _mockCustomLinkRepository.Setup(x => x.DeleteByUserId(It.IsAny<List<int>>())).Verifiable();
            _mockHomepageDossierRepository.Setup(x => x.DeleteByUserId(It.IsAny<List<int>>())).Verifiable();
            _mockHomepageKnowhowFilterRepository.Setup(x => x.DeleteByUserId(It.IsAny<List<int>>())).Verifiable();
            _mockHomepageRssFeedRepository.Setup(x => x.DeleteRssFeedsByUserId(It.IsAny<List<int>>())).Verifiable();
            _mockHomepageWidgetPositionRepository.Setup(x => x.DeleteWidgetPositionByUserId(It.IsAny<List<int>>())).Verifiable();
            _mockNewsletterRecipientRepository.Setup(x => x.DeleteByUserId(It.IsAny<List<int>>())).Verifiable();
            _mockRecentlyViewedCompanyRepository.Setup(x => x.DeleteByUserId(It.IsAny<List<int>>())).Verifiable();
            _mockShareHomepageTemplateIndividualRepository.Setup(x => x.DeleteByUserId(It.IsAny<List<int>>())).Verifiable();
            _mockNpsFeedbackCampaignLogRepository.Setup(x => x.DeleteByUserId(It.IsAny<List<int>>())).Verifiable();
            _mockAppUserRoleRepository.Setup(x => x.DeleteAppUserRoleByUserId(It.IsAny<List<int>>())).Verifiable();
            _mockSharedAlertRepository.Setup(x => x.DeleteByUserId(It.IsAny<List<int>>())).Verifiable();
            _mockHomepageLibraryCatalogRepository.Setup(x => x.DeleteByUserId(It.IsAny<List<int>>())).Verifiable();
            _mockUserLevelAccessRepository.Setup(x => x.DeleteByUserIds(It.IsAny<List<int>>())).Verifiable();
            _mockDossierHeaderAlertMappingRepository.Setup(x => x.DeleteAlertByUserId(It.IsAny<List<int>>())).Returns(DossierAlertMappingList);
            _mockDossierHeaderAlertMappingRepository.Setup(x => x.DeleteDossierByUserId(It.IsAny<List<int>>())).Returns(DossierAlertMappingList);
            _mockDossierHeaderAlertMappingRepository.Setup(x => x.DeleteMappedDossierByUserId(It.IsAny<List<int>>())).Returns(DossierAlertMappingList);
            _mockDossierLogger.Setup(x => x.LogDossierAlertMapping(It.IsAny<DossierHeaderAlertMappingLog>())).Verifiable();
            _mockBookshopBasketRepository.Setup(x => x.DeleteByUserIds(It.IsAny<List<int>>())).Verifiable();
            _mockNotificationRepository.Setup(x => x.DeleteByUserIds(It.IsAny<List<int>>())).Verifiable();
            _mockCitationAcknowledgmentRepository.Setup(x => x.DeleteByUserIds(It.IsAny<List<int>>())).Verifiable();
            _mockUserFieldRepository.Setup(x => x.DeleteByUserIds(It.IsAny<List<int>>())).Verifiable();
            _mockUserProfessionalRoleRepository.Setup(x => x.DeleteByUserIds(It.IsAny<List<int>>())).Verifiable();
            _mockBookshopBookPurchaseQuestionnaireRepository.Setup(x => x.DeleteByUserIds(It.IsAny<List<int>>())).Verifiable();
            _mockDocumentAnnotationRepository.Setup(x => x.DeleteByUserId(It.IsAny<List<int>>())).Verifiable();
            _mockDocumentAnnotationHighlightedTextRepository.Setup(x => x.DeleteByUserId(It.IsAny<List<int>>())).Verifiable();
            _mockDocumentAnnotationRepository.Setup(x => x.DeleteDocumentAnnotationDossierNoteMappingByUserIds(It.IsAny<List<int>>())).Verifiable();

            //Act
            _target.HardDelete(CleanupMode.Process);

            //Assert
            _mockAppUserRepository.Verify();
            _mockAlertRepository.Verify();
            _mockDossierRepository.Verify();
            _mockPreSelectionProfilesRepository.Verify();
            _mockWebsiteTourRepository.Verify();
            _mockUserPreferencesRepository.Verify();
            _mockBookLicenseRepository.Verify();
            _mockHomepageAwarenessRepository.Verify();
            _mockHomepageBronnenRepository.Verify();
            _mockCustomLinkRepository.Verify();
            _mockHomepageDossierRepository.Verify();
            _mockHomepageKnowhowFilterRepository.Verify();
            _mockHomepageRssFeedRepository.Verify();
            _mockHomepageWidgetPositionRepository.Verify();
            _mockNewsletterRecipientRepository.Verify();
            _mockRecentlyViewedCompanyRepository.Verify();
            _mockShareHomepageTemplateIndividualRepository.Verify();
            _mockNpsFeedbackCampaignLogRepository.Verify();
            _mockAppUserRoleRepository.Verify();
            _mockDossierDocTagRepository.Verify();
            _mockDossierNoteRepository.Verify();
            _mockDossierHeaderAlertMappingRepository.Verify();
            _mockDossierDocRepository.Verify();
            _mockAlertPreSelectionProfileMappingRepository.Verify();
            _mockAlertTagMappingRepository.Verify();
            _mockSharedAlertRepository.Verify();
            _mockAwarenessSentRepository.Verify();
            _mockHomepageLibraryCatalogRepository.Verify();
            _mockDossierLogger.Verify(x => x.LogDossierAlertMapping(It.IsAny<DossierHeaderAlertMappingLog>()));
            _mockBookshopBasketRepository.Verify();
            _mockNotificationRepository.Verify();
            _mockCitationAcknowledgmentRepository.Verify();
            _mockUserFieldRepository.Verify();
            _mockUserProfessionalRoleRepository.Verify();
            _mockBookshopBookPurchaseQuestionnaireRepository.Verify();
            _mockDocumentAnnotationRepository.Verify();
            _mockDocumentAnnotationHighlightedTextRepository.Verify();
        }

        #endregion

        #region TestData

        /// <summary>
        /// Gets the logged in company data.
        /// </summary>
        /// <value>
        /// The logged in company data.
        /// </value>
        [SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        public static DataSet UserInformation
        {
            get
            {
                var data = new DataSet { Locale = CultureInfo.InvariantCulture };
                var dt = new DataTable { TableName = "User", Locale = CultureInfo.InvariantCulture };
                dt.Columns.Add("Id", typeof(int));
                dt.Columns.Add("DeleteReason", typeof(string));
                dt.Columns.Add("CompID", typeof(int));
                dt.Columns.Add("Email", typeof(string));
                dt.Columns.Add("Name", typeof(string));
                dt.Rows.Add(101, "Deleted from date", 223, "test@test.com", "testCompany");
                dt.Rows.Add(102, CleanupMessageConstants.SoftDeleteUserDeactivated, 203, "test@test.com", "testCompany");
                dt.Rows.Add(103, CleanupMessageConstants.SoftDeleteNotLogOnUser, 204, "test@test.com", "testCompany");
                dt.Rows.Add(104, CleanupMessageConstants.SoftDeleteSinceYearNotLogOnUser, 205, "test@test.com", "testCompany");
                dt.Rows.Add(105, CleanupMessageConstants.SoftDeleteBlockedUser, 206, "test@test.com", "testCompany");
                dt.Rows.Add(108, CleanupMessageConstants.SoftDeleteContractExpireUser, 209, "test@test.com", "testCompany");
                data.Tables.Add(dt);
                return data;
            }
        }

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
