using LI.Data.Entity.DTO;
using LI.Data.Repository.Dossier;
using LI.Data.Repository.PersonalHomepage;
using LI.Data.Repository.PersonalHomepageTemplate;
using System.Collections.Generic;

namespace LI.Data.Repository.Awareness
{
    /// <summary>
    /// Remove alert unit of work class.
    /// </summary>
    public class RemoveAlertUnitOfWork : IRemoveAlertUnitOfWork
    {
        #region Member variables

        /// <summary>
        /// The homepage awareness repository
        /// </summary>
        private readonly IHomepageAwarenessRepository _homepageAwarenessRepository;

        /// <summary>
        /// The homepage template awareness repository
        /// </summary>
        private readonly IHomepageTemplateAwarenessRepository _homepageTemplateAwarenessRepository;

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
        /// The alert tag mapping repository
        /// </summary>
        private readonly IAlertTagMappingRepository _alertTagMappingRepository;

        #endregion

        #region Properties

        /// <summary>
        /// Gets the homepage awareness repository.
        /// </summary>
        /// <value>
        /// The homepage awareness repository.
        /// </value>
        public IHomepageAwarenessRepository HomepageAwarenessRepository
        {
            get { return _homepageAwarenessRepository; }
        }

        /// <summary>
        /// Gets the homepage template awareness repository.
        /// </summary>
        /// <value>
        /// The homepage template awareness repository.
        /// </value>
        public IHomepageTemplateAwarenessRepository HomepageTemplateAwarenessRepository
        {
            get { return _homepageTemplateAwarenessRepository; }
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
        /// Gets the alert tag mapping repository.
        /// </summary>
        /// <value>
        /// The alert tag mapping repository.
        /// </value>
        public IAlertTagMappingRepository AlertTagMappingRepository
        {
            get { return _alertTagMappingRepository; }
        }

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="RemoveAlertUnitOfWork" /> class.
        /// </summary>
        /// <param name="homepageAwarenessRepository">The homepage awareness repository.</param>
        /// <param name="homepageTemplateAwarenessRepository">The homepage template awareness repository.</param>
        /// <param name="sharedAlertRepository">The shared alert repository.</param>
        /// <param name="alertRepository">The alert repository.</param>
        /// <param name="dossierHeaderAlertMappingRepository">The dossier header alert mapping repository.</param>
        /// <param name="alertTagMappingRepository">The alert tag mapping repository.</param>
        public RemoveAlertUnitOfWork(IHomepageAwarenessRepository homepageAwarenessRepository, IHomepageTemplateAwarenessRepository homepageTemplateAwarenessRepository, ISharedAlertRepository sharedAlertRepository, IAlertRepository alertRepository, IDossierHeaderAlertMappingRepository dossierHeaderAlertMappingRepository, IAlertTagMappingRepository alertTagMappingRepository)
        {
            _homepageAwarenessRepository = homepageAwarenessRepository;
            _homepageTemplateAwarenessRepository = homepageTemplateAwarenessRepository;
            _sharedAlertRepository = sharedAlertRepository;
            _alertRepository = alertRepository;
            _dossierHeaderAlertMappingRepository = dossierHeaderAlertMappingRepository;
            _alertTagMappingRepository = alertTagMappingRepository;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Removes the alert access.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        /// <param name="userId">The user identifier.</param>
        public void RemoveAlertAccess(int alertId, int userId)
        {
            _homepageAwarenessRepository.DeleteAlertFromHomepageAwareness(alertId, userId);
            _sharedAlertRepository.DeleteFromSharedAlert(alertId, userId);
            _sharedAlertRepository.RemoveHeaderMappingForUnsharedAlerts(alertId);
        }

        /// <summary>
        /// Deletes the alert.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        /// <returns>
        /// Returns list of dossier alert mapping.
        /// </returns>
        public ICollection<DossierHeaderAlertMappingDTO> DeleteAlert(int alertId)
        {
            _homepageAwarenessRepository.DeleteHomepageAwarenessByAlertId(alertId);
            _homepageTemplateAwarenessRepository.DeleteByAlertId(alertId);
            _alertRepository.UpdateAlert(alertId);
            _alertTagMappingRepository.RemoveAllAlertTagsMapping(alertId);
            var dossierHeaderAlertMappings = _dossierHeaderAlertMappingRepository.RemoveHeaderMappingOnDeleteAlert(alertId);
            return dossierHeaderAlertMappings;
        }

        #endregion

    }
}
