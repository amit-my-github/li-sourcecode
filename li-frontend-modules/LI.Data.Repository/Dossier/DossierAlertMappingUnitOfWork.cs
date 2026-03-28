using LI.Data.Repository.Awareness;

namespace LI.Data.Repository.Dossier
{
    /// <summary>
    /// Dossier alert mapping unit of work class
    /// </summary>
    public class DossierAlertMappingUnitOfWork : IDossierAlertMappingUnitOfWork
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
        /// The dossier document repository
        /// </summary>
        private readonly IDossierDocRepository _dossierDocRepository;

        /// <summary>
        /// The dossier header alert mapping repository
        /// </summary>
        private readonly IDossierHeaderAlertMappingRepository _dossierHeaderAlertMappingRepository;

        /// <summary>
        /// The dossier header repository
        /// </summary>
        private readonly IDossierHeaderRepository _dossierHeaderRepository;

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
        /// Gets the alert repository.
        /// </summary>
        /// <value>
        /// The alert repository.
        /// </value>
        public IAlertRepository AlertRepository => _alertRepository;

        /// <summary>
        /// Gets the dossier document repository.
        /// </summary>
        /// <value>
        /// The dossier document repository.
        /// </value>
        public IDossierDocRepository DossierDocRepository => _dossierDocRepository;

        /// <summary>
        /// Gets the dossier header alert mapping repository.
        /// </summary>
        /// <value>
        /// The dossier header alert mapping repository.
        /// </value>
        public IDossierHeaderAlertMappingRepository DossierHeaderAlertMappingRepository => _dossierHeaderAlertMappingRepository;

        /// <summary>
        /// Gets the dossier header repository.
        /// </summary>
        /// <value>
        /// The dossier header repository.
        /// </value>
        public IDossierHeaderRepository DossierHeaderRepository => _dossierHeaderRepository;

        #endregion

        #region Constructors & Finalizers
        /// <summary>
        /// Initializes a new instance of the <see cref="DossierAlertMappingUnitOfWork" /> class.
        /// </summary>
        /// <param name="alertRepository">The alert repository.</param>
        /// <param name="dossierRepository">The dossier repository.</param>
        /// <param name="dossierDocRepository">The dossier document repository.</param>
        /// <param name="dossierHeaderAlertMappingRepository">The dossier header alert mapping repository.</param>
        /// <param name="dossierHeaderRepository">The dossier header repository.</param>
        public DossierAlertMappingUnitOfWork(IAlertRepository alertRepository, IDossierRepository dossierRepository, IDossierDocRepository dossierDocRepository, IDossierHeaderAlertMappingRepository dossierHeaderAlertMappingRepository, IDossierHeaderRepository dossierHeaderRepository)
        {
            _alertRepository = alertRepository;
            _dossierRepository = dossierRepository;
            _dossierDocRepository = dossierDocRepository;
            _dossierHeaderAlertMappingRepository = dossierHeaderAlertMappingRepository;
            _dossierHeaderRepository = dossierHeaderRepository;
        }
        #endregion

    }
}
