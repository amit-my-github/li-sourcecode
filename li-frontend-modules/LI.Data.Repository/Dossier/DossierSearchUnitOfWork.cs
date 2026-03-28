using LI.Data.Repository.User;

namespace LI.Data.Repository.Dossier
{
    /// <summary>
    /// Dossier search unit of work class
    /// </summary>
    public class DossierSearchUnitOfWork : IDossierSearchUnitOfWork
    {
        #region Member variables

        /// <summary>
        /// The dossier repository
        /// </summary>
        private readonly IDossierRepository _dossierRepository;

        /// <summary>
        /// The application user repository
        /// </summary>
        private readonly IAppUserRepository _appUserRepository;

        /// <summary>
        /// The user preferences repository
        /// </summary>
        private readonly IUserPreferencesRepository _userPreferencesRepository;

        /// <summary>
        /// The dossier document repository
        /// </summary>
        private readonly IDossierDocRepository _dossierDocRepository;

        /// <summary>
        /// The dossier note repository
        /// </summary>
        private readonly IDossierNoteRepository _dossierNoteRepository;

        /// <summary>
        /// The dossier document tag repository
        /// </summary>
        private readonly IDossierDocTagRepository _dossierDocTagRepository;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="DossierSearchUnitOfWork" /> class.
        /// </summary>
        /// <param name="dossierRepository">The dossier repository.</param>
        /// <param name="appUserRepository">The application user repository.</param>
        /// <param name="userPreferencesRepository">The user preferences repository.</param>
        /// <param name="dossierDocRepository">The dossier document repository.</param>
        /// <param name="dossierNoteRepository">The dossier note repository.</param>
        /// <param name="dossierDocTagRepository">The dossier document tag repository.</param>
        public DossierSearchUnitOfWork(IDossierRepository dossierRepository, IAppUserRepository appUserRepository, IUserPreferencesRepository userPreferencesRepository, IDossierDocRepository dossierDocRepository, IDossierNoteRepository dossierNoteRepository, IDossierDocTagRepository dossierDocTagRepository)
        {
            _dossierRepository = dossierRepository;
            _appUserRepository = appUserRepository;
            _userPreferencesRepository = userPreferencesRepository;
            _dossierDocRepository = dossierDocRepository;
            _dossierNoteRepository = dossierNoteRepository;
            _dossierDocTagRepository = dossierDocTagRepository;
        }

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

        #endregion
    }
}