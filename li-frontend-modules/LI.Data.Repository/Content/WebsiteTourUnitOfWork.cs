using LI.Data.Repository.Awareness;
using LI.Data.Repository.Dossier;
using LI.Data.Repository.PersonalHomepage;
using LI.Data.Repository.User;

namespace LI.Data.Repository.Content
{
    /// <summary>
    /// Website tour unit of work class
    /// </summary>
    /// <seealso cref="IWebsiteTourUnitOfWork" />
    public class WebsiteTourUnitOfWork : IWebsiteTourUnitOfWork
    {
        #region Member variables

        /// <summary>
        /// The alert repository
        /// </summary>
        private readonly IAlertRepository _alertRepository;

        /// <summary>
        /// The dossier repository
        /// </summary>
        private readonly IDossierRepository _dossierRepository;

        /// <summary>
        /// The dossier home page repository
        /// </summary>
        private readonly IHomepageDossierRepository _homepageDossierRepository;

        /// <summary>
        /// The homepage bronnen repository
        /// </summary>
        private readonly IHomepageBronnenRepository _homepageBronnenRepository;

        /// <summary>
        /// The homepage awareness repository
        /// </summary>
        private readonly IHomepageAwarenessRepository _homepageAwarenessRepository;

        /// <summary>
        /// The homepage RSS feed repository
        /// </summary>
        private readonly IHomepageRssFeedRepository _homepageRssFeedRepository;

        /// <summary>
        /// The user preferences repository
        /// </summary>
        private readonly IUserPreferencesRepository _userPreferencesRepository;

        /// <summary>
        /// The application user repository
        /// </summary>
        private readonly IAppUserRepository _appUserRepository;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="WebsiteTourUnitOfWork"/> class.
        /// </summary>
        /// <param name="homepageDossierRepository">The dossier home page repository.</param>
        /// <param name="homepageBronnenRepository">The homepage bronnen repository.</param>
        /// <param name="homepageAwarenessRepository">The homepage awareness repository.</param>
        /// <param name="homepageRssFeedRepository">The homepage RSS feed repository.</param>
        /// <param name="dossierRepository">The dossier repository.</param>
        /// <param name="alertRepository">The alert repository.</param>
        /// <param name="appUserRepository">The application user repository.</param>
        /// <param name="userPreferencesRepository">The user preferences repository.</param>
        public WebsiteTourUnitOfWork(IHomepageDossierRepository homepageDossierRepository, IHomepageBronnenRepository homepageBronnenRepository, IHomepageAwarenessRepository homepageAwarenessRepository, IHomepageRssFeedRepository homepageRssFeedRepository, IDossierRepository dossierRepository, IAlertRepository alertRepository, IAppUserRepository appUserRepository, IUserPreferencesRepository userPreferencesRepository)
        {
            _homepageBronnenRepository = homepageBronnenRepository;
            _alertRepository = alertRepository;
            _homepageDossierRepository = homepageDossierRepository;
            _homepageAwarenessRepository = homepageAwarenessRepository;
            _homepageRssFeedRepository = homepageRssFeedRepository;
            _dossierRepository = dossierRepository;
            _userPreferencesRepository = userPreferencesRepository;
            _appUserRepository = appUserRepository;
        }

        #endregion

        #region Properties

        /// <summary>
        /// The dossier repository
        /// </summary>
        public IDossierRepository DossierRepository
        {
            get { return _dossierRepository; }
        }

        /// <summary>
        /// The alert repository.
        /// </summary>
        public IAlertRepository AlertRepository
        {
            get { return _alertRepository; }
        }

        /// <summary>
        /// The dossier home page repository.
        /// </summary>
        public IHomepageDossierRepository HomepageDossierRepository
        {
            get { return _homepageDossierRepository; }
        }

        /// <summary>
        /// The homepage bronnen repository.
        /// </summary>
        public IHomepageBronnenRepository HomepageBronnenRepository
        {
            get { return _homepageBronnenRepository; }
        }

        /// <summary>
        /// The homepage awareness repository.
        /// </summary>
        public IHomepageAwarenessRepository HomepageAwarenessRepository
        {
            get { return _homepageAwarenessRepository; }
        }

        /// <summary>
        /// The homepage RSS feed repository.
        /// </summary>
        public IHomepageRssFeedRepository HomepageRssFeedRepository
        {
            get { return _homepageRssFeedRepository; }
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
        /// Gets the application user repository.
        /// </summary>
        /// <value>
        /// The application user repository.
        /// </value>
        public IAppUserRepository AppUserRepository
        {
            get { return _appUserRepository; }
        }

        #endregion
    }
}
