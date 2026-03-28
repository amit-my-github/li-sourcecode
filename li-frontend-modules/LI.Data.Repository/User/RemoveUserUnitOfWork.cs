using LI.Data.Repository.Awareness;
using LI.Data.Repository.Company;
using LI.Data.Repository.Dossier;
using LI.Data.Repository.PersonalHomepage;
using LI.Data.Repository.Settings;

namespace LI.Data.Repository.User
{
    /// <summary>
    /// Remove user unit of work class
    /// </summary>
    public class RemoveUserUnitOfWork : IRemoveUserUnitOfWork
    {
        #region Member variables

        /// <summary>
        /// The app user repository
        /// </summary>
        private readonly IAppUserRepository _appUserRepository;

        /// <summary>
        /// The app user role repository
        /// </summary>
        private readonly IAppUserRoleRepository _appUserRoleRepository;

        /// <summary>
        /// The dossier repository
        /// </summary>
        private readonly IDossierRepository _dossierRepository;

        /// <summary>
        /// The customer sso details repository
        /// </summary>
        private readonly ICustomerSsoDetailsRepository _customerSsoDetailsRepository;

        /// <summary>
        /// The alert repository
        /// </summary>
        private readonly IAlertRepository _alertRepository;

        /// <summary>
        /// The homepage awareness repository
        /// </summary>
        private readonly IHomepageAwarenessRepository _homepageAwarenessRepository;

        /// <summary>
        /// The home page dossier repository
        /// </summary>
        private readonly IHomepageDossierRepository _homepageDossierRepository;

        /// <summary>
        /// The access rights details repository
        /// </summary>
        private readonly IAccessRightsDetailsRepository _accessRightsDetailsRepository;

        /// <summary>
        /// The recent search repository
        /// </summary>
        private readonly IRecentSearchRepository _recentSearchRepository;

        /// <summary>
        /// The search result email history repository
        /// </summary>
        private readonly ISearchResultEmailHistoryRepository _searchResultEmailHistoryRepository;

        /// <summary>
        /// The user access repository
        /// </summary>
        private readonly IUserAccessRepository _userAccessRepository;

        /// <summary>
        /// The shared dossier repository
        /// </summary>
        private readonly ISharedDossierRepository _sharedDossierRepository;

        /// <summary>
        /// The pre selection profiles repository
        /// </summary>
        private readonly IPreSelectionProfilesRepository _preSelectionProfilesRepository;

        /// <summary>
        /// The feature user access repository
        /// </summary>
        private readonly IFeatureUserAccessRepository _featureUserAccessRepository;

        /// <summary>
        /// The homepage widget position repository
        /// </summary>
        private readonly IHomepageWidgetPositionRepository _homepageWidgetPositionRepository;

        /// <summary>
        /// The homepage RSS feed repository
        /// </summary>
        private readonly IHomepageRssFeedRepository _homepageRssFeedRepository;

        /// <summary>
        /// The homepage bronnen repository
        /// </summary>
        private readonly IHomepageBronnenRepository _homepageBronnenRepository;

        /// <summary>
        /// The custom link repository
        /// </summary>
        private readonly IHomepageCustomLinkRepository _customLinkRepository;
        
        /// <summary>
        /// The homepage knowhow filter repository
        /// </summary>
        private readonly IHomepageKnowhowFilterRepository _homepageKnowhowFilterRepository;

        #endregion

        #region Properties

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
        /// Gets the dossier repository.
        /// </summary>
        /// <value>
        /// The dossier repository.
        /// </value>
        public IDossierRepository DossierRepository
        {
            get { return _dossierRepository; }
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
        /// Gets the alert repository.
        /// </summary>
        /// <value>
        /// The alert repository.
        /// </value>
        public IAlertRepository AlertRepository
        {
            get { return _alertRepository; }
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
        /// Gets the dossier home page repository.
        /// </summary>
        /// <value>
        /// The dossier home page repository.
        /// </value>
        public IHomepageDossierRepository HomepageDossierRepository
        {
            get { return _homepageDossierRepository; }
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
        /// Gets the search result email history repository.
        /// </summary>
        /// <value>
        /// The search result email history repository.
        /// </value>
        public ISearchResultEmailHistoryRepository SearchResultEmailHistoryRepository
        {
            get { return _searchResultEmailHistoryRepository; }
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
        /// Gets the homepage knowhow filter repository.
        /// </summary>
        /// <value>
        /// The homepage knowhow filter repository.
        /// </value>
        public IHomepageKnowhowFilterRepository HomepageKnowhowFilterRepository
        {
            get { return _homepageKnowhowFilterRepository; }
        }

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="RemoveUserUnitOfWork" /> class.
        /// </summary>
        /// <param name="appUserRepository">The application user repository.</param>
        /// <param name="appUserRoleRepository">The application user role repository.</param>
        /// <param name="dossierRepository">The dossier repository.</param>
        /// <param name="customerSsoDetailsRepository">The customer sso details repository.</param>
        /// <param name="alertRepository">The alert repository.</param>
        /// <param name="homepageAwarenessRepository">The homepage awareness repository.</param>
        /// <param name="homepageDossierRepository">The dossier home page repository.</param>
        /// <param name="accessRightsDetailsRepository">The access rights details repository.</param>
        /// <param name="recentSearchRepository">The recent search repository.</param>
        /// <param name="searchResultEmailHistoryRepository">The search result email history repository.</param>
        /// <param name="userAccessRepository">The user access repository.</param>
        /// <param name="sharedDossierRepository">The shared dossier repository.</param>
        /// <param name="preSelectionProfilesRepository">The pre selection profiles repository.</param>
        /// <param name="featureUserAccessRepository">The feature user access repository.</param>
        /// <param name="homepageWidgetPositionRepository">The homepage widget position repository.</param>
        /// <param name="homepageRssFeedRepository">The homepage RSS feed repository.</param>
        /// <param name="homepageBronnenRepository">The homepage bronnen repository.</param>
        /// <param name="customLinkRepository">The custom link repository.</param>
        /// <param name="homepageKnowhowFilterRepository">The homepage knowhow filter repository.</param>
        public RemoveUserUnitOfWork(IAppUserRepository appUserRepository, IAppUserRoleRepository appUserRoleRepository, IDossierRepository dossierRepository, ICustomerSsoDetailsRepository customerSsoDetailsRepository, IAlertRepository alertRepository, IHomepageAwarenessRepository homepageAwarenessRepository, IHomepageDossierRepository homepageDossierRepository, IAccessRightsDetailsRepository accessRightsDetailsRepository, IRecentSearchRepository recentSearchRepository, ISearchResultEmailHistoryRepository searchResultEmailHistoryRepository, IUserAccessRepository userAccessRepository, ISharedDossierRepository sharedDossierRepository, IPreSelectionProfilesRepository preSelectionProfilesRepository, IFeatureUserAccessRepository featureUserAccessRepository, IHomepageWidgetPositionRepository homepageWidgetPositionRepository, IHomepageRssFeedRepository homepageRssFeedRepository, IHomepageBronnenRepository homepageBronnenRepository, IHomepageCustomLinkRepository customLinkRepository, IHomepageKnowhowFilterRepository homepageKnowhowFilterRepository)
        {
            _appUserRepository = appUserRepository;
            _appUserRoleRepository = appUserRoleRepository;
            _dossierRepository = dossierRepository;
            _customerSsoDetailsRepository = customerSsoDetailsRepository;
            _alertRepository = alertRepository;
            _homepageAwarenessRepository = homepageAwarenessRepository;
            _homepageDossierRepository = homepageDossierRepository;
            _accessRightsDetailsRepository = accessRightsDetailsRepository;
            _recentSearchRepository = recentSearchRepository;
            _searchResultEmailHistoryRepository = searchResultEmailHistoryRepository;
            _userAccessRepository = userAccessRepository;
            _sharedDossierRepository = sharedDossierRepository;
            _preSelectionProfilesRepository = preSelectionProfilesRepository;
            _featureUserAccessRepository = featureUserAccessRepository;
            _homepageWidgetPositionRepository = homepageWidgetPositionRepository;
            _homepageRssFeedRepository = homepageRssFeedRepository;
            _homepageBronnenRepository = homepageBronnenRepository;
            _customLinkRepository = customLinkRepository;
            _homepageKnowhowFilterRepository = homepageKnowhowFilterRepository;
        }

        #endregion
    }
}