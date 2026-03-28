using LI.Data.Repository.AcademicBookshop;
using LI.Data.Repository.Awareness;
using LI.Data.Repository.Company;
using LI.Data.Repository.Dossier;
using LI.Data.Repository.Settings;

namespace LI.Data.Repository.User
{
    /// <summary>
    /// Move to alumni company unit of work class
    /// </summary>
    /// <seealso cref="IMoveToAlumniCompanyUnitOfWork" />
    public class MoveToAlumniCompanyUnitOfWork : IMoveToAlumniCompanyUnitOfWork
    {
        #region Member variables

        /// <summary>
        /// The app user repository
        /// </summary>
        private readonly IAppUserRepository _appUserRepository;

        /// <summary>
        /// The company repository
        /// </summary>
        private readonly ICompanyRepository _companyRepository;

        /// <summary>
        /// The alumni user move queue repository
        /// </summary>
        private readonly IAlumniUserMoveQueueRepository _alumniUserMoveQueueRepository;

        /// <summary>
        /// The feature user access repository
        /// </summary>
        private readonly IFeatureUserAccessRepository _featureUserAccessRepository;

        /// <summary>
        /// The application user role repository
        /// </summary>
        private readonly IAppUserRoleRepository _appUserRoleRepository;

        /// <summary>
        /// The shared dossier repository
        /// </summary>
        private readonly ISharedDossierRepository _sharedDossierRepository;

        /// <summary>
        /// The newsletter recipient repository
        /// </summary>
        private readonly INewsletterRecipientRepository _newsletterRecipientRepository;

        /// <summary>
        /// The newsletter external recipient repository
        /// </summary>
        private readonly INewsletterExternalRecipientRepository _newsletterExternalRecipientRepository;

        /// <summary>
        /// The dossier repository
        /// </summary>
        private readonly IDossierRepository _dossierRepository;

        /// <summary>
        /// The shared alert repository
        /// </summary>
        private readonly ISharedAlertRepository _sharedAlertRepository;

        /// <summary>
        /// The share alert dept repository
        /// </summary>
        private readonly IShareAlertDeptRepository _shareAlertDeptRepository;

        /// <summary>
        /// The alert repository
        /// </summary>
        private readonly IAlertRepository _alertRepository;

        /// <summary>
        /// The pre-selection profiles repository
        /// </summary>
        private readonly IPreSelectionProfilesRepository _preSelectionProfilesRepository;

        /// <summary>
        /// The bookshop order repository
        /// </summary>
        private readonly IBookshopOrderRepository _bookshopOrderRepository;

        /// <summary>
        /// The company language access repository
        /// </summary>
        private readonly ICompanyLanguageAccessRepository _companyLanguageAccessRepository;

        /// <summary>
        /// The user preferences repository
        /// </summary>
        private readonly IUserPreferencesRepository _userPreferencesRepository;

        /// <summary>
        /// The user field repository
        /// </summary>
        private readonly IUserFieldRepository _userFieldRepository;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="MoveToAlumniCompanyUnitOfWork" /> class.
        /// </summary>
        /// <param name="appUserRepository">The application user repository.</param>
        /// <param name="companyRepository">The company repository.</param>
        /// <param name="alumniUserMoveQueueRepository">The alumni user move queue repository.</param>
        /// <param name="featureUserAccessRepository">The feature user access repository.</param>
        /// <param name="appUserRoleRepository">The application user role repository.</param>
        /// <param name="sharedDossierRepository">The shared dossier repository.</param>
        /// <param name="newsletterRecipientRepository">The newsletter recipient repository.</param>
        /// <param name="newsletterExternalRecipientRepository">The newsletter external recipient repository.</param>
        /// <param name="dossierRepository">The dossier repository.</param>
        /// <param name="sharedAlertRepository">The shared alert repository.</param>
        /// <param name="shareAlertDeptRepository">The share alert dept repository.</param>
        /// <param name="alertRepository">The alert repository.</param>
        /// <param name="preSelectionProfilesRepository">The pre-selection profiles repository.</param>
        /// <param name="bookshopOrderRepository">The bookshop order repository.</param>
        /// <param name="companyLanguageAccessRepository">The company language access repository.</param>
        /// <param name="userPreferencesRepository">The user preferences repository.</param>
        /// <param name="userFieldRepository">The user field repository.</param>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Dept")]
#pragma warning disable S107 // Methods should not have too many parameters
        public MoveToAlumniCompanyUnitOfWork(IAppUserRepository appUserRepository, ICompanyRepository companyRepository, IAlumniUserMoveQueueRepository alumniUserMoveQueueRepository, IFeatureUserAccessRepository featureUserAccessRepository, 
            IAppUserRoleRepository appUserRoleRepository, ISharedDossierRepository sharedDossierRepository, INewsletterRecipientRepository newsletterRecipientRepository, INewsletterExternalRecipientRepository newsletterExternalRecipientRepository, 
            IDossierRepository dossierRepository, ISharedAlertRepository sharedAlertRepository, IShareAlertDeptRepository shareAlertDeptRepository, IAlertRepository alertRepository, IPreSelectionProfilesRepository preSelectionProfilesRepository,
            IBookshopOrderRepository bookshopOrderRepository, ICompanyLanguageAccessRepository companyLanguageAccessRepository, IUserPreferencesRepository userPreferencesRepository, IUserFieldRepository userFieldRepository)
#pragma warning restore S107 // Methods should not have too many parameters
        {
            _appUserRepository = appUserRepository;
            _companyRepository = companyRepository;
            _alumniUserMoveQueueRepository = alumniUserMoveQueueRepository;
            _featureUserAccessRepository = featureUserAccessRepository;
            _appUserRoleRepository = appUserRoleRepository;
            _sharedDossierRepository = sharedDossierRepository;
            _newsletterRecipientRepository = newsletterRecipientRepository;
            _newsletterExternalRecipientRepository = newsletterExternalRecipientRepository;
            _dossierRepository = dossierRepository;
            _sharedAlertRepository = sharedAlertRepository;
            _shareAlertDeptRepository = shareAlertDeptRepository;
            _alertRepository = alertRepository;
            _preSelectionProfilesRepository = preSelectionProfilesRepository;
            _bookshopOrderRepository = bookshopOrderRepository;
            _companyLanguageAccessRepository = companyLanguageAccessRepository;
            _userPreferencesRepository = userPreferencesRepository;
            _userFieldRepository = userFieldRepository;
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
        /// Gets the alumni user move queue repository.
        /// </summary>
        /// <value>
        /// The alumni user move queue repository.
        /// </value>
        public IAlumniUserMoveQueueRepository AlumniUserMoveQueueRepository
        {
            get { return _alumniUserMoveQueueRepository; }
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
        /// Gets the newsletter recipient repository.
        /// </summary>
        /// <value>
        /// The newsletter recipient repository.
        /// </value>
        public INewsletterRecipientRepository NewsletterRecipientRepository
        {
            get { return _newsletterRecipientRepository; }
        }

        /// <summary>
        /// Gets the newsletter external recipient repository.
        /// </summary>
        /// <value>
        /// The newsletter external recipient repository.
        /// </value>
        public INewsletterExternalRecipientRepository NewsletterExternalRecipientRepository
        {
            get { return _newsletterExternalRecipientRepository; }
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
        /// Gets the share alert dept repository.
        /// </summary>
        /// <value>
        /// The share alert dept repository.
        /// </value>
        public IShareAlertDeptRepository ShareAlertDeptRepository
        {
            get { return _shareAlertDeptRepository; }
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
        /// Gets the pre-selection profiles repository.
        /// </summary>
        /// <value>
        /// The pre-selection profiles repository.
        /// </value>
        public IPreSelectionProfilesRepository PreSelectionProfilesRepository
        {
            get { return _preSelectionProfilesRepository; }
        }

        /// <summary>
        /// Gets the bookshop order repository.
        /// </summary>
        /// <value>
        /// The bookshop order repository.
        /// </value>
        public IBookshopOrderRepository BookshopOrderRepository
        {
            get { return _bookshopOrderRepository; }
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
        /// Gets the user field repository.
        /// </summary>
        /// <value>
        /// The user field repository.
        /// </value>
        public IUserFieldRepository UserFieldRepository
        {
            get { return _userFieldRepository; }
        }

        #endregion
    }
}
