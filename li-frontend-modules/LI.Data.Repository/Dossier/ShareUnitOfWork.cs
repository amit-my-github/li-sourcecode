using LI.Data.Repository.Company;
using LI.Data.Repository.PersonalHomepage;
using LI.Data.Repository.User;

namespace LI.Data.Repository.Dossier
{
    /// <summary>
    /// Share unit of work class
    /// </summary>
    public class ShareUnitOfWork : IShareUnitOfWork
    {
        #region Member variables

        /// <summary>
        /// The  dossier repository
        /// </summary>
        private readonly IDossierRepository _dossierRepository;

        /// <summary>
        /// The shared dossier repository
        /// </summary>
        private readonly ISharedDossierRepository _sharedDossierRepository;

        /// <summary>
        /// The external dossier email domain whitelist repository
        /// </summary>
        private readonly IExternalDossierEmailDomainWhitelistRepository _externalDossierEmailDomainWhitelistRepository;

        /// <summary>
        /// The application user repository
        /// </summary>
        private readonly IAppUserRepository _appUserRepository;

        /// <summary>
        /// The dossier home page repository
        /// </summary>
        private readonly IHomepageDossierRepository _homepageDossierRepository;

        /// <summary>
        /// The user preferences repository
        /// </summary>
        private readonly IUserPreferencesRepository _userPreferencesRepository;

        #endregion

        #region Properties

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
        /// Gets the dossier widget repository.
        /// </summary>
        /// <value>
        /// The dossier widget repository.
        /// </value>
        public IHomepageDossierRepository HomepageDossierRepository
        {
            get { return _homepageDossierRepository; }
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

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the ShareUnitOfWork class.
        /// </summary>
        /// <param name="dossierRepository">The dossier repository.</param>
        /// <param name="sharedDossierRepository">The shared dossier repository.</param>
        /// <param name="externalDossierEmailDomainWhitelistRepository">The external dossier email domain whitelist repository.</param>
        /// <param name="appUserRepository">The application user repository.</param>
        /// <param name="homepageDossierRepository">The dossier home page repository.</param>
        /// <param name="userPreferencesRepository">The user preferences repository.</param>
        public ShareUnitOfWork(IDossierRepository dossierRepository, ISharedDossierRepository sharedDossierRepository, IExternalDossierEmailDomainWhitelistRepository externalDossierEmailDomainWhitelistRepository, IAppUserRepository appUserRepository, IHomepageDossierRepository homepageDossierRepository, IUserPreferencesRepository userPreferencesRepository)
        {
            _dossierRepository = dossierRepository;
            _sharedDossierRepository = sharedDossierRepository;
            _externalDossierEmailDomainWhitelistRepository = externalDossierEmailDomainWhitelistRepository;
            _appUserRepository = appUserRepository;
            _homepageDossierRepository = homepageDossierRepository;
            _userPreferencesRepository = userPreferencesRepository;
        }

        #endregion

    }
}
