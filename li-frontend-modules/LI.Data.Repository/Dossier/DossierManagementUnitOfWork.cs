using LI.Data.Repository.Company;
using LI.Data.Repository.Document;
using LI.Data.Repository.User;

namespace LI.Data.Repository.Dossier
{
    /// <summary>
    /// Dossier management unit of work class
    /// </summary>
    /// <seealso cref="IDossierManagementUnitOfWork" />
    public class DossierManagementUnitOfWork : IDossierManagementUnitOfWork
    {

        #region Member variables

        /// <summary>
        /// The dossier repository
        /// </summary>
        private readonly IDossierRepository _dossierRepository;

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

        /// <summary>
        /// The company repository
        /// </summary>
        private readonly ICompanyRepository _companyRepository;

        /// <summary>
        /// The application user role repository
        /// </summary>
        private readonly IAppUserRoleRepository _appUserRoleRepository;

        /// <summary>
        /// The shared dossier repository
        /// </summary>
        private readonly ISharedDossierRepository _sharedDossierRepository;

        /// <summary>
        /// The app user repository
        /// </summary>
        private readonly IAppUserRepository _appUserRepository;

        /// <summary>
        /// The user preferences repository
        /// </summary>
        private readonly IUserPreferencesRepository _userPreferencesRepository;

        /// <summary>
        /// The document annotation repository
        /// </summary>
        private readonly IDocumentAnnotationRepository _documentAnnotationRepository;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="DossierManagementUnitOfWork" /> class.
        /// </summary>
        /// <param name="dossierRepository">The dossier repository.</param>
        /// <param name="dossierDocRepository">The dossier document repository.</param>
        /// <param name="dossierNoteRepository">The dossier note repository.</param>
        /// <param name="dossierDocTagRepository">The dossier document tag repository.</param>
        /// <param name="companyRepository">The company repository.</param>
        /// <param name="appUserRoleRepository">The application user role repository.</param>
        /// <param name="sharedDossierRepository">The shared dossier repository.</param>
        /// <param name="appUserRepository">The application user repository.</param>
        /// <param name="userPreferencesRepository">The user preferences repository.</param>
        /// <param name="documentAnnotationRepository">The document annotation repository.</param>
        public DossierManagementUnitOfWork(IDossierRepository dossierRepository, IDossierDocRepository dossierDocRepository, IDossierNoteRepository dossierNoteRepository, IDossierDocTagRepository dossierDocTagRepository, ICompanyRepository companyRepository, IAppUserRoleRepository appUserRoleRepository, ISharedDossierRepository sharedDossierRepository, IAppUserRepository appUserRepository, IUserPreferencesRepository userPreferencesRepository, IDocumentAnnotationRepository documentAnnotationRepository)
        {
            _dossierRepository = dossierRepository;
            _dossierDocRepository = dossierDocRepository;
            _dossierNoteRepository = dossierNoteRepository;
            _dossierDocTagRepository = dossierDocTagRepository;
            _companyRepository = companyRepository;
            _appUserRoleRepository = appUserRoleRepository;
            _sharedDossierRepository = sharedDossierRepository;
            _appUserRepository = appUserRepository;
            _userPreferencesRepository = userPreferencesRepository;
            _documentAnnotationRepository = documentAnnotationRepository;
        }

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
        /// Gets the document annotation repository.
        /// </summary>
        /// <value>
        /// The document annotation repository.
        /// </value>
        public IDocumentAnnotationRepository DocumentAnnotationRepository
        {
            get { return _documentAnnotationRepository; }
        }

        #endregion
    }
}
