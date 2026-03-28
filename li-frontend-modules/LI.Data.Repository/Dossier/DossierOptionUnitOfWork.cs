using LI.Data.Repository.Company;
using LI.Data.Repository.PersonalHomepage;
using LI.Data.Repository.User;

namespace LI.Data.Repository.Dossier
{
    /// <summary>
    /// Dossier option unit of work class
    /// </summary>
    public class DossierOptionUnitOfWork : IDossierOptionUnitOfWork
    {
        #region Member variables

        /// <summary>
        /// The dossier repository
        /// </summary>
        private readonly IDossierRepository _dossierRepository;

        /// <summary>
        /// The shared dossier repository
        /// </summary>
        private readonly ISharedDossierRepository _sharedDossierRepository;

        /// <summary>
        /// The application user role repository
        /// </summary>
        private readonly IAppUserRoleRepository _appUserRoleRepository;

        /// <summary>
        /// The homepage dossier repository
        /// </summary>
        private readonly IHomepageDossierRepository _homepageDossierRepository;

        /// <summary>
        /// The dossier header alert mapping repository
        /// </summary>
        private readonly IDossierHeaderAlertMappingRepository _dossierHeaderAlertMappingRepository;

        /// <summary>
        /// The company repository
        /// </summary>
        private readonly ICompanyRepository _companyRepository;

        /// <summary>
        /// The application user repository
        /// </summary>
        private readonly IAppUserRepository _appUserRepository;

        #endregion

        #region Properties

        /// <summary>
        /// Gets the dossier repository.
        /// </summary>
        /// <value>
        /// The dossier repository.
        /// </value>
        public IDossierRepository DossierRepository => _dossierRepository;

        /// <summary>
        /// Gets the shared dossier repository.
        /// </summary>
        /// <value>
        /// The shared dossier repository.
        /// </value>
        public ISharedDossierRepository SharedDossierRepository => _sharedDossierRepository;

        /// <summary>
        /// Gets the application user role repository.
        /// </summary>
        /// <value>
        /// The application user role repository.
        /// </value>
        public IAppUserRoleRepository AppUserRoleRepository => _appUserRoleRepository;

        /// <summary>
        /// Gets the homepage dossier repository.
        /// </summary>
        /// <value>
        /// The homepage dossier repository.
        /// </value>
        public IHomepageDossierRepository HomepageDossierRepository => _homepageDossierRepository;

        /// <summary>
        /// Gets the dossier header alert mapping repository.
        /// </summary>
        /// <value>
        /// The dossier header alert mapping repository.
        /// </value>
        public IDossierHeaderAlertMappingRepository DossierHeaderAlertMappingRepository => _dossierHeaderAlertMappingRepository;

        /// <summary>
        /// Gets the company repository.
        /// </summary>
        /// <value>
        /// The company repository.
        /// </value>
        public ICompanyRepository CompanyRepository => _companyRepository;

        /// <summary>
        /// Gets the application user repository.
        /// </summary>
        /// <value>
        /// The application user repository.
        /// </value>
        public IAppUserRepository AppUserRepository => _appUserRepository;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="DossierOptionUnitOfWork" /> class.
        /// </summary>
        /// <param name="dossierRepository">The dossier repository.</param>
        /// <param name="sharedDossierRepository">The shared dossier repository.</param>
        /// <param name="appUserRoleRepository">The application user role repository.</param>
        /// <param name="homepageDossierRepository">The homepage dossier repository.</param>
        /// <param name="dossierHeaderAlertMappingRepository">The dossier header alert mapping repository.</param>
        /// <param name="companyRepository">The company repository.</param>
        /// <param name="appUserRepository">The application user repository.</param>
        public DossierOptionUnitOfWork(IDossierRepository dossierRepository, ISharedDossierRepository sharedDossierRepository, IAppUserRoleRepository appUserRoleRepository, IHomepageDossierRepository homepageDossierRepository, IDossierHeaderAlertMappingRepository dossierHeaderAlertMappingRepository, ICompanyRepository companyRepository, IAppUserRepository appUserRepository)
        {
            _dossierRepository = dossierRepository;
            _sharedDossierRepository = sharedDossierRepository;
            _appUserRoleRepository = appUserRoleRepository;
            _homepageDossierRepository = homepageDossierRepository;
            _dossierHeaderAlertMappingRepository = dossierHeaderAlertMappingRepository;
            _companyRepository = companyRepository;
            _appUserRepository = appUserRepository;
        } 

        #endregion
    }
}