using LI.Data.Repository.Dossier;
using LI.Data.Repository.Language;
using LI.Data.Repository.PersonalHomepage;

namespace LI.Data.Repository.Awareness
{
    /// <summary>
    /// Save Alert Unit Of Work Class
    /// </summary>
    public class SaveAlertUnitOfWork : ISaveAlertUnitOfWork
    {
        /// <summary>
        /// The preselection profiles repository
        /// </summary>
        private readonly IAlertRepository _alertRepository;

        /// <summary>
        /// The pre selection profiles repository
        /// </summary>
        private readonly IPreSelectionProfilesRepository _preSelectionProfilesRepository;

        /// <summary>
        /// The alert pre selection profile mapping repository
        /// </summary>
        private readonly IAlertPreSelectionProfileMappingRepository _alertPreSelectionProfileMappingRepository;

        /// <summary>
        /// The dossier header alert mapping repository
        /// </summary>
        private readonly IDossierHeaderAlertMappingRepository _dossierHeaderAlertMappingRepository;

        /// <summary>
        /// The homepage awareness repository
        /// </summary>
        private readonly IHomepageAwarenessRepository _homepageAwarenessRepository;

        /// <summary>
        /// The dossier repository
        /// </summary>
        private readonly IDossierRepository _dossierRepository;

        /// <summary>
        /// The language repository
        /// </summary>
        private readonly ILanguageRepository _languageRepository;

        /// <summary>
        /// Initializes a new instance of the <see cref="SaveAlertUnitOfWork" /> class.
        /// </summary>
        /// <param name="alertRepository">The alert repository.</param>
        /// <param name="preSelectionProfilesRepository">The pre selection profiles repository.</param>
        /// <param name="alertPreSelectionProfileMappingRepository">The alert pre selection profile mapping repository.</param>
        /// <param name="dossierHeaderAlertMappingRepository">The dossier header alert mapping repository.</param>
        /// <param name="homepageAwarenessRepository">The homepage awareness repository.</param>
        /// <param name="dossierRepository">The dossier repository.</param>
        /// <param name="languageRepository">The language repository.</param>
        public SaveAlertUnitOfWork(IAlertRepository alertRepository, IPreSelectionProfilesRepository preSelectionProfilesRepository, IAlertPreSelectionProfileMappingRepository alertPreSelectionProfileMappingRepository, IDossierHeaderAlertMappingRepository dossierHeaderAlertMappingRepository, IHomepageAwarenessRepository homepageAwarenessRepository, IDossierRepository dossierRepository, ILanguageRepository languageRepository)
        {
            _alertRepository = alertRepository;
            _preSelectionProfilesRepository = preSelectionProfilesRepository;
            _alertPreSelectionProfileMappingRepository = alertPreSelectionProfileMappingRepository;
            _dossierHeaderAlertMappingRepository = dossierHeaderAlertMappingRepository;
            _homepageAwarenessRepository = homepageAwarenessRepository;
            _dossierRepository = dossierRepository;
            _languageRepository = languageRepository;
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
        /// Gets the pre selection profiles repository.
        /// </summary>
        /// <value>
        /// The pre selection profiles repository.
        /// </value>
        public IPreSelectionProfilesRepository PreSelectionProfilesRepository
        {
            get { return _preSelectionProfilesRepository; }
        }

        /// <summary>
        /// Gets the alert pre selection profile mapping repository.
        /// </summary>
        /// <value>
        /// The alert pre selection profile mapping repository.
        /// </value>
        public IAlertPreSelectionProfileMappingRepository AlertPreSelectionProfileMappingRepository
        {
            get { return _alertPreSelectionProfileMappingRepository; }
        }

        /// <summary>
        /// Gets the dossier header alert mapping repository.
        /// </summary>
        /// <value>
        /// The dossier header alert mapping repository.
        /// </value>
        public IDossierHeaderAlertMappingRepository DossierHeaderAlertMappingRepository
        {
            get
            {
                return _dossierHeaderAlertMappingRepository;
            }
        }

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
        /// Gets the language repository.
        /// </summary>
        /// <value>
        /// The language repository.
        /// </value>
        public ILanguageRepository LanguageRepository
        {
            get { return _languageRepository; }
        }

    }
}