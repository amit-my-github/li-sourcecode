using LI.Data.Repository.Dossier;
using LI.Data.Repository.User;

namespace LI.Data.Repository.Awareness
{
    /// <summary>
    /// Share unit of work class
    /// </summary>
    public class ShareUnitOfWork : IShareUnitOfWork
    {
        #region Member variables

        /// <summary>
        /// The alert repository
        /// </summary>
        private readonly IAlertRepository _alertRepository;

        /// <summary>
        /// The shared alert repository
        /// </summary>
        private readonly ISharedAlertRepository _sharedAlertRepository;

        /// <summary>
        /// The dossier header alert mapping repository
        /// </summary>
        private readonly IDossierHeaderAlertMappingRepository _dossierHeaderAlertMappingRepository;

        /// <summary>
        /// The share alert dept repository
        /// </summary>
        private readonly IShareAlertDeptRepository _shareAlertDeptRepository;

        /// <summary>
        /// The application user repository
        /// </summary>
        private readonly IAppUserRepository _appUserRepository;

        #endregion

        #region Properties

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
        /// Gets the dossier header alert mapping repository.
        /// </summary>
        /// <value>
        /// The dossier header alert mapping repository.
        /// </value>
        public IDossierHeaderAlertMappingRepository DossierHeaderAlertMappingRepository
        {
            get { return _dossierHeaderAlertMappingRepository; }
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

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="ShareUnitOfWork"/> class.
        /// </summary>
        /// <param name="alertRepository">The alert repository.</param>
        /// <param name="sharedAlertRepository">The shared alert repository.</param>
        /// <param name="dossierHeaderAlertMappingRepository">The dossier header alert mapping repository.</param>
        /// <param name="shareAlertDeptRepository">The share alert dept repository.</param>
        /// <param name="appUserRepository">The application user repository.</param>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Dept")]
        public ShareUnitOfWork(IAlertRepository alertRepository, ISharedAlertRepository sharedAlertRepository, IDossierHeaderAlertMappingRepository dossierHeaderAlertMappingRepository, IShareAlertDeptRepository shareAlertDeptRepository, IAppUserRepository appUserRepository)
        {
            _alertRepository = alertRepository;
            _sharedAlertRepository = sharedAlertRepository;
            _dossierHeaderAlertMappingRepository = dossierHeaderAlertMappingRepository;
            _shareAlertDeptRepository = shareAlertDeptRepository;
            _appUserRepository = appUserRepository;
        }

        #endregion
    }
}
