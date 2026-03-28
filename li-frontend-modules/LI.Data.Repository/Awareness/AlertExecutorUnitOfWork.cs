using LI.Data.Repository.Company;
using LI.Data.Repository.Dossier;
using LI.Data.Repository.Publisher;
using LI.Data.Repository.User;

namespace LI.Data.Repository.Awareness
{
    /// <summary>
    /// Alert executor unit of work class
    /// </summary>
    public class AlertExecutorUnitOfWork : IAlertExecutorUnitOfWork
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="AlertExecutorUnitOfWork" /> class.
        /// </summary>
        /// <param name="alertRepository">The alert repository.</param>
        /// <param name="appUserRepository">The application user repository.</param>
        /// <param name="sharedAlertRepository">The shared alert repository.</param>
        /// <param name="userPreferencesRepository">The user preferences repository.</param>
        /// <param name="appUserRoleRepository">The application user role repository.</param>
        /// <param name="awarenessSentRepository">The awareness sent repository.</param>
        /// <param name="publicationTitlesRepository">The publication titles repository.</param>
        /// <param name="dossierRepository">The dossier repository.</param>
        /// <param name="bookLicenseRepository">The book license repository.</param>
        /// <param name="companyAccessRepository">The company access repository.</param>
        /// <param name="userLevelAccessRepository">The user level access repository.</param>
        public AlertExecutorUnitOfWork(IAlertRepository alertRepository, IAppUserRepository appUserRepository, ISharedAlertRepository sharedAlertRepository, IUserPreferencesRepository userPreferencesRepository, IAppUserRoleRepository appUserRoleRepository, IAwarenessSentRepository awarenessSentRepository, IPublicationTitlesRepository publicationTitlesRepository, IDossierRepository dossierRepository, IBookLicenseRepository bookLicenseRepository,ICompanyAccessRepository companyAccessRepository, IUserLevelAccessRepository userLevelAccessRepository)
        {
            AlertRepository = alertRepository;
            AppUserRepository = appUserRepository;
            SharedAlertRepository = sharedAlertRepository;
            UserPreferencesRepository = userPreferencesRepository;
            AppUserRoleRepository = appUserRoleRepository;
            AwarenessSentRepository = awarenessSentRepository;
            PublicationTitlesRepository = publicationTitlesRepository;
            DossierRepository = dossierRepository;
            BookLicenseRepository = bookLicenseRepository;
            CompanyAccessRepository = companyAccessRepository;
            UserLevelAccessRepository = userLevelAccessRepository;
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets the alert repository.
        /// </summary>
        /// <value>
        /// The alert repository.
        /// </value>
        public IAlertRepository AlertRepository { get; }

        /// <summary>
        /// Gets the application user repository.
        /// </summary>
        /// <value>
        /// The application user repository.
        /// </value>
        public IAppUserRepository AppUserRepository { get; }

        /// <summary>
        /// Gets the shared alert repository.
        /// </summary>
        /// <value>
        /// The shared alert repository.
        /// </value>
        public ISharedAlertRepository SharedAlertRepository { get; }

        /// <summary>
        /// Gets the user preferences repository.
        /// </summary>
        /// <value>
        /// The user preferences repository.
        /// </value>
        public IUserPreferencesRepository UserPreferencesRepository { get; }

        /// <summary>
        /// Gets the application user role repository.
        /// </summary>
        /// <value>
        /// The application user role repository.
        /// </value>
        public IAppUserRoleRepository AppUserRoleRepository { get; }

        /// <summary>
        /// Gets the awareness sent repository.
        /// </summary>
        /// <value>
        /// The awareness sent repository.
        /// </value>
        public IAwarenessSentRepository AwarenessSentRepository { get; }

        /// <summary>
        /// Gets the publication title repository.
        /// </summary>
        /// <value>
        /// The publication title repository.
        /// </value>
        public IPublicationTitlesRepository PublicationTitlesRepository { get; }

        /// <summary>
        /// Gets the dossier repository.
        /// </summary>
        /// <value>
        /// The dossier repository.
        /// </value>
        public IDossierRepository DossierRepository { get; }

        /// <summary>
        /// Gets the book license repository.
        /// </summary>
        /// <value>
        /// The book license repository.
        /// </value>
        public IBookLicenseRepository BookLicenseRepository { get; }

        /// <summary>
        /// Gets the company access repository.
        /// </summary>
        /// <value>
        /// The company access repository.
        /// </value>
        public ICompanyAccessRepository CompanyAccessRepository { get; }

        /// <summary>
        /// Gets the user level access repository.
        /// </summary>
        /// <value>
        /// The user level access repository.
        /// </value>
        public IUserLevelAccessRepository UserLevelAccessRepository { get; }

        #endregion
    }
}
