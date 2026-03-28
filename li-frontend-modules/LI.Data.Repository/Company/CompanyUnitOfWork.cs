using LI.Data.Repository.Awareness;
using LI.Data.Repository.Dossier;
using LI.Data.Repository.PersonalHomepage;
using LI.Data.Repository.PersonalHomepageTemplate;
using LI.Data.Repository.Publisher;
using LI.Data.Repository.Settings;
using LI.Data.Repository.Source;
using LI.Data.Repository.User;

namespace LI.Data.Repository.Company
{
    /// <summary>
    /// Company unit of work class.
    /// </summary>
    public class CompanyUnitOfWork : ICompanyUnitOfWork
    {
        #region Member variables

        /// <summary>
        /// The company access repository
        /// </summary>
        private readonly ICompanyAccessRepository _companyAccessRepository;

        /// <summary>
        /// The company repository
        /// </summary>
        private readonly ICompanyRepository _companyRepository;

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
        /// The pre selection profiles repository
        /// </summary>
        private readonly IPreSelectionProfilesRepository _preSelectionProfilesRepository;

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
        /// The app user repository
        /// </summary>
        private readonly IAppUserRepository _appUserRepository;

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
        /// The customer sso details repository
        /// </summary>
        private readonly ICustomerSsoDetailsRepository _customerSsoDetailsRepository;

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
        private readonly IHomepageCustomLinkRepository _customLinkRepository;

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
        /// The source access rights change repository
        /// </summary>
        private readonly ISourceAccessRightsChangeRepository _sourceAccessRightsChangeRepository;

        /// <summary>
        /// The application user role repository
        /// </summary>
        private readonly IAppUserRoleRepository _appUserRoleRepository;

        /// <summary>
        /// The knowhowCustomer IntegrationRepository
        /// </summary>
        private readonly IKnowhowCustomerIntegrationRepository _knowhowCustomerIntegrationRepository;

        /// <summary>
        /// The customer segment repository
        /// </summary>
        private readonly ICustomerSegmentRepository _customerSegmentRepository;

        /// <summary>
        /// The homepage template widget position repository
        /// </summary>
        private readonly IHomepageTemplateWidgetPositionRepository _homepageTemplateWidgetPositionRepository;

        /// <summary>
        /// The homepage library catalog repository
        /// </summary>
        private readonly IHomepageLibraryCatalogRepository _homepageLibraryCatalogRepository;

        /// <summary>
        /// The company language access repository
        /// </summary>
        private readonly ICompanyLanguageAccessRepository _companyLanguageAccessRepository;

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
        /// The knowhowCustomer IntegrationRepository
        /// </summary>
        public IKnowhowCustomerIntegrationRepository KnowhowCustomerIntegrationRepository
        {
            get { return _knowhowCustomerIntegrationRepository; }
        }

        /// <summary>
        /// The customer segment repository
        /// </summary>
        public ICustomerSegmentRepository CustomerSegmentRepository
        {
            get { return _customerSegmentRepository; }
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
            get { return _preSelectionProfilesRepository; }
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
        public IHomepageCustomLinkRepository CustomLinkRepository
        {
            get { return _customLinkRepository; }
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
        /// Gets the source access rights change repository.
        /// </summary>
        /// <value>
        /// The source access rights change repository.
        /// </value>
        public ISourceAccessRightsChangeRepository SourceAccessRightsChangeRepository
        {
            get { return _sourceAccessRightsChangeRepository; }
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
        /// Gets the homepage library catalog repository.
        /// </summary>
        /// <value>
        /// The homepage library catalog repository.
        /// </value>
        public IHomepageLibraryCatalogRepository HomepageLibraryCatalogRepository
        {
            get { return _homepageLibraryCatalogRepository; }
        }

        /// <summary>
        /// Gets the company language access repository.
        /// </summary>
        /// <value>
        /// The company language access repository.
        /// </value>
        public ICompanyLanguageAccessRepository CompanyLanguageAccessRepository
        {
            get { return _companyLanguageAccessRepository; }
        }

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="CompanyUnitOfWork" /> class.
        /// </summary>
        /// <param name="companyAccessRepository">The company access repository.</param>
        /// <param name="companyRepository">The company repository.</param>
        /// <param name="companySsoSamlDataRepository">The company sso saml data repository.</param>
        /// <param name="customerEmailSuffixRepository">The customer email suffix repository.</param>
        /// <param name="recentlyViewedCompanyRepository">The recently viewed company repository.</param>
        /// <param name="customerIpRepository">The customer ip repository.</param>
        /// <param name="selfServiceEmailSuffixRepository">The self service email suffix repository.</param>
        /// <param name="preSelectionProfilesRepository">The pre selection profiles repository.</param>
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
        /// <param name="appUserRepository">The application user repository.</param>
        /// <param name="recentSearchRepository">The recent search repository.</param>
        /// <param name="userAccessRepository">The user access repository.</param>
        /// <param name="companySiteAccessRepository">The company site access repository.</param>
        /// <param name="customerSsoDetailsRepository">The customer sso details repository.</param>
        /// <param name="featureUserAccessRepository">The feature user access repository.</param>
        /// <param name="featureRoleAccessRepository">The feature role access repository.</param>
        /// <param name="homepageWidgetPositionRepository">The homepage widget position repository.</param>
        /// <param name="homepageRssFeedRepository">The homepage RSS feed repository.</param>
        /// <param name="homepageBronnenRepository">The homepage bronnen repository.</param>
        /// <param name="customLinkRepository">The custom link repository.</param>
        /// <param name="publisherRepository">The publisher repository.</param>
        /// <param name="homepageTemplateRssRepository">The rss template repository.</param>
        /// <param name="homepageTemplateCustomLinkRepository">The custom link template repository.</param>
        /// <param name="homepageKnowhowFilterRepository">The homepage knowhow filter repository.</param>
        /// <param name="sourceAccessRightsChangeRepository">The source access rights change repository.</param>
        /// <param name="appUserRoleRepository">The application user role repository.</param>
        /// <param name="knowhowCustomerIntegrationRepository">The knowhowCustomer IntegrationRepository.</param>
        /// <param name="customerSegmentRepository">The customer segment repository.</param>
        /// <param name="homepageTemplateWidgetPositionRepository">The homepageTemplateWidgetPosition repository.</param>
        /// <param name="homepageLibraryCatalogRepository">The homepage library catalog repository.</param>
        /// <param name="companyLanguageAccessRepository">The company language access repository.</param>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        public CompanyUnitOfWork(ICompanyAccessRepository companyAccessRepository, ICompanyRepository companyRepository, ICompanySsoSamlDataRepository companySsoSamlDataRepository, ICustomerEmailSuffixRepository customerEmailSuffixRepository, IRecentlyViewedCompanyRepository recentlyViewedCompanyRepository, ICustomerIpRepository customerIpRepository,
                                        ISelfServiceEmailSuffixRepository selfServiceEmailSuffixRepository, IPreSelectionProfilesRepository preSelectionProfilesRepository, ISharedDossierRepository sharedDossierRepository,
                                        IHomepageAwarenessRepository homepageAwarenessRepository, IHomepageDossierRepository homepageDossierRepository, IHomepageTemplateAwarenessRepository homepageTemplateAwarenessRepository,
                                        IHomepageTemplateDossierRepository homepageTemplateDossierRepository, IHomepageTemplateRepository homepageTemplateRepository, IHomepageTemplateSourceRepository homepageTemplateSourceRepository,
                                        IShareHomepageTemplateDepartmentRepository shareHomepageTemplateDepartmentRepository, IShareHomepageTemplateIndividualRepository shareHomepageTemplateIndividualRepository,
                                        IAccessRightsDetailsRepository accessRightsDetailsRepository, IAppUserRepository appUserRepository,
                                        IRecentSearchRepository recentSearchRepository, IUserAccessRepository userAccessRepository, ICompanySiteAccessRepository companySiteAccessRepository, ICustomerSsoDetailsRepository customerSsoDetailsRepository, IFeatureUserAccessRepository featureUserAccessRepository, IFeatureRoleAccessRepository featureRoleAccessRepository, IHomepageWidgetPositionRepository homepageWidgetPositionRepository, IHomepageRssFeedRepository homepageRssFeedRepository, IHomepageBronnenRepository homepageBronnenRepository, IHomepageCustomLinkRepository customLinkRepository, IPublisherRepository publisherRepository,
                                        IHomepageTemplateRssRepository homepageTemplateRssRepository,IHomepageTemplateCustomLinkRepository homepageTemplateCustomLinkRepository, IHomepageKnowhowFilterRepository homepageKnowhowFilterRepository, ISourceAccessRightsChangeRepository sourceAccessRightsChangeRepository, IAppUserRoleRepository appUserRoleRepository,
                                        IKnowhowCustomerIntegrationRepository knowhowCustomerIntegrationRepository, ICustomerSegmentRepository customerSegmentRepository, IHomepageTemplateWidgetPositionRepository homepageTemplateWidgetPositionRepository, IHomepageLibraryCatalogRepository homepageLibraryCatalogRepository, ICompanyLanguageAccessRepository companyLanguageAccessRepository)
                                        

        {
            _companyAccessRepository = companyAccessRepository;
            _companyRepository = companyRepository;
            _companySsoSamlDataRepository = companySsoSamlDataRepository;
            _customerEmailSuffixRepository = customerEmailSuffixRepository;
            _customerIpRepository = customerIpRepository;
            _selfServiceEmailSuffixRepository = selfServiceEmailSuffixRepository;
            _recentlyViewedCompanyRepository = recentlyViewedCompanyRepository;
            _preSelectionProfilesRepository = preSelectionProfilesRepository;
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
            _customLinkRepository = customLinkRepository;
            _publisherRepository = publisherRepository;
            _homepageTemplateRssRepository = homepageTemplateRssRepository;
            _homepageTemplateCustomLinkRepository = homepageTemplateCustomLinkRepository;
            _homepageKnowhowFilterRepository = homepageKnowhowFilterRepository;
            _sourceAccessRightsChangeRepository = sourceAccessRightsChangeRepository;
            _appUserRoleRepository = appUserRoleRepository;
            _knowhowCustomerIntegrationRepository = knowhowCustomerIntegrationRepository;
            _customerSegmentRepository = customerSegmentRepository;
            _homepageTemplateWidgetPositionRepository = homepageTemplateWidgetPositionRepository;
            _homepageLibraryCatalogRepository = homepageLibraryCatalogRepository;
            _companyLanguageAccessRepository = companyLanguageAccessRepository;
        }

        #endregion
    }
}