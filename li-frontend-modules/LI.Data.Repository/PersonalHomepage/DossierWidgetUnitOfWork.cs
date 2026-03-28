using LI.Data.Repository.Company;
using LI.Data.Repository.Dossier;
using LI.Data.Repository.User;

namespace LI.Data.Repository.PersonalHomepage
{
    /// <summary>
    /// Dossier widget unit of work class
    /// </summary>
    public class DossierWidgetUnitOfWork : IDossierWidgetUnitOfWork
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="DossierWidgetUnitOfWork"/> class.
        /// </summary>
        /// <param name="dossierRepository">The dossier repository.</param>
        /// <param name="companyRepository">The company repository.</param>
        /// <param name="homepageDossierRepository">The homepage dossier repository.</param>
        /// <param name="userPreferencesRepository">The user preferences repository.</param>
        /// <param name="appUserRepository">The application user repository.</param>
        public DossierWidgetUnitOfWork(IDossierRepository dossierRepository,  ICompanyRepository companyRepository, IHomepageDossierRepository homepageDossierRepository, IUserPreferencesRepository userPreferencesRepository, IAppUserRepository appUserRepository)
        {
            DossierRepository = dossierRepository;
            CompanyRepository = companyRepository;
            HomepageDossierRepository = homepageDossierRepository;
            UserPreferencesRepository = userPreferencesRepository;
            AppUserRepository = appUserRepository;
        }
        #endregion

        #region Properties

        /// <summary>
        /// Gets the dossier repository.
        /// </summary>
        /// <value>
        /// The dossier repository.
        /// </value>
        public IDossierRepository DossierRepository { get; }

        /// <summary>
        /// Gets the company repository.
        /// </summary>
        /// <value>
        /// The company repository.
        /// </value>
        public ICompanyRepository CompanyRepository { get; }

        /// <summary>
        /// Gets the homepage dossier repository.
        /// </summary>
        /// <value>
        /// The homepage dossier repository.
        /// </value>
        public IHomepageDossierRepository HomepageDossierRepository { get; }

        /// <summary>
        /// Gets the user preferences repository.
        /// </summary>
        /// <value>
        /// The user preferences repository.
        /// </value>
        public IUserPreferencesRepository UserPreferencesRepository { get; }

        /// <summary>
        /// Gets the application user repository.
        /// </summary>
        /// <value>
        /// The application user repository.
        /// </value>
        public IAppUserRepository AppUserRepository { get; }

        #endregion
    }
}
