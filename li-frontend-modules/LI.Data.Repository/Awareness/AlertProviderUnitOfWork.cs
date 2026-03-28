using LI.Data.Repository.Company;
using LI.Data.Repository.Dossier;
using LI.Data.Repository.PersonalHomepage;
using LI.Data.Repository.User;

namespace LI.Data.Repository.Awareness
{
    /// <summary>
    /// Alert provider unit of work class
    /// </summary>
    /// <seealso cref="IAlertProviderUnitOfWork" />
    public class AlertProviderUnitOfWork : IAlertProviderUnitOfWork
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="AlertProviderUnitOfWork" /> class.
        /// </summary>
        /// <param name="alertRepository">The alert repository.</param>
        /// <param name="alertPreSelectionProfileMappingRepository">The alert pre selection profile mapping repository.</param>
        /// <param name="dossierRepository">The dossier repository.</param>
        /// <param name="appUserRepository">The application user repository.</param>
        /// <param name="companyRepository">The company repository.</param>
        /// <param name="sharedAlertRepository">The shared alert repository.</param>
        /// <param name="homepageAwarenessRepository">The homepage awareness repository.</param>
        public AlertProviderUnitOfWork(IAlertRepository alertRepository, IAlertPreSelectionProfileMappingRepository alertPreSelectionProfileMappingRepository, IDossierRepository dossierRepository, IAppUserRepository appUserRepository, ICompanyRepository companyRepository, ISharedAlertRepository sharedAlertRepository,IHomepageAwarenessRepository homepageAwarenessRepository)
        {
            AlertRepository = alertRepository;
            AlertPreSelectionProfileMappingRepository = alertPreSelectionProfileMappingRepository;
            DossierRepository = dossierRepository;
            AppUserRepository = appUserRepository;
            CompanyRepository = companyRepository;
            SharedAlertRepository = sharedAlertRepository;
            HomepageAwarenessRepository = homepageAwarenessRepository;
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
        /// Gets the alert pre selection profile mapping repository.
        /// </summary>
        /// <value>
        /// The alert pre selection profile mapping repository.
        /// </value>
        public IAlertPreSelectionProfileMappingRepository AlertPreSelectionProfileMappingRepository { get; }

        /// <summary>
        /// Gets the dossier repository.
        /// </summary>
        /// <value>
        /// The dossier repository.
        /// </value>
        public IDossierRepository DossierRepository { get; }

        /// <summary>
        /// Gets the application user repository.
        /// </summary>
        /// <value>
        /// The application user repository.
        /// </value>
        public IAppUserRepository AppUserRepository { get; }

        /// <summary>
        /// Gets the company repository.
        /// </summary>
        /// <value>
        /// The company repository.
        /// </value>
        public ICompanyRepository CompanyRepository { get; }

        /// <summary>
        /// Gets the shared alert repository.
        /// </summary>
        /// <value>
        /// The shared alert repository.
        /// </value>
        public ISharedAlertRepository SharedAlertRepository { get; }

        /// <summary>
        /// Gets the homepage awareness repository.
        /// </summary>
        /// <value>
        /// The homepage awareness repository.
        /// </value>
        public IHomepageAwarenessRepository HomepageAwarenessRepository { get; }

        #endregion
    }
}
