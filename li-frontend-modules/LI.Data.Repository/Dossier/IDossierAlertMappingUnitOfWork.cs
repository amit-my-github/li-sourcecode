using LI.Data.Repository.Awareness;

namespace LI.Data.Repository.Dossier
{
    /// <summary>
    /// Dossier alert mapping unit of work interface class
    /// </summary>
    public interface IDossierAlertMappingUnitOfWork
    {
        #region Properties

        /// <summary>
        /// Gets the dossier repository.
        /// </summary>
        /// <value>
        /// The dossier repository.
        /// </value>
        IDossierRepository DossierRepository { get; }

        /// <summary>
        /// Gets the alert repository.
        /// </summary>
        /// <value>
        /// The alert repository.
        /// </value>
        IAlertRepository AlertRepository { get; }

        /// <summary>
        /// Gets the dossier document repository.
        /// </summary>
        /// <value>
        /// The dossier document repository.
        /// </value>
        IDossierDocRepository DossierDocRepository { get; }

        /// <summary>
        /// Gets the dossier header alert mapping repository.
        /// </summary>
        /// <value>
        /// The dossier header alert mapping repository.
        /// </value>
        IDossierHeaderAlertMappingRepository DossierHeaderAlertMappingRepository { get; }

        /// <summary>
        /// Gets the dossier header repository.
        /// </summary>
        /// <value>
        /// The dossier header repository.
        /// </value>
        IDossierHeaderRepository DossierHeaderRepository { get; }

        #endregion
    }
}