using LI.Data.Repository.PersonalHomepage;
using LI.Data.Repository.PersonalHomepageTemplate;

namespace LI.Data.Repository.Dossier
{
    /// <summary>
    /// Dossier management unit of work class.
    /// </summary>
    public class DeleteDossierManagerUnitOfWork : IDeleteDossierManagerUnitOfWork
    {
        #region Member variables
        
        /// <summary>
        /// The homepage dossier repository
        /// </summary>
        private readonly IHomepageDossierRepository _homepageDossierRepository;

        /// <summary>
        /// The shared dossier repository
        /// </summary>
        private readonly ISharedDossierRepository _sharedDossierRepository;

        /// <summary>
        /// The homepage template dossier repository
        /// </summary>
        private readonly IHomepageTemplateDossierRepository _homepageTemplateDossierRepository;

        /// <summary>
        /// The dossier tag mapping repository
        /// </summary>
        private readonly IDossierTagMappingRepository _dossierTagMappingRepository;

        /// <summary>
        /// The dossier header alert mapping repository
        /// </summary>
        private readonly IDossierHeaderAlertMappingRepository _dossierHeaderAlertMappingRepository;

        /// <summary>
        /// The dossier repository
        /// </summary>
        private readonly IDossierRepository _dossierRepository;

        /// <summary>
        /// The dossier document repository
        /// </summary>
        private readonly IDossierDocRepository _dossierDocRepository;

        #endregion

        #region Properties

        /// <summary>
        /// Gets the homepage dossier repository.
        /// </summary>
        /// <value>
        /// The homepage dossier repository.
        /// </value>
        public IHomepageDossierRepository HomepageDossierRepository
        {
            get { return _homepageDossierRepository; }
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
        /// Gets the homepage template dossier repository.
        /// </summary>
        /// <value>
        /// The homepage template dossier repository.
        /// </value>
        public IHomepageTemplateDossierRepository HomepageTemplateDossierRepository
        {
            get { return _homepageTemplateDossierRepository; }
        }

        /// <summary>
        /// Gets the dossier tag mapping repository.
        /// </summary>
        /// <value>
        /// The dossier tag mapping repository.
        /// </value>
        public IDossierTagMappingRepository DossierTagMappingRepository
        {
            get { return _dossierTagMappingRepository; }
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
        /// Gets the dossier document repository.
        /// </summary>
        /// <value>
        /// The dossier document repository.
        /// </value>
        public IDossierDocRepository DossierDocRepository
        {
            get { return _dossierDocRepository; }
        }

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="DeleteDossierManagerUnitOfWork" /> class.
        /// </summary>
        /// <param name="homepageDossierRepository">The homepage dossier repository.</param>
        /// <param name="sharedDossierRepository">The shared dossier repository.</param>
        /// <param name="homepageTemplateDossierRepository">The homepage template dossier repository.</param>
        /// <param name="dossierTagMappingRepository">The dossier tag mapping repository.</param>
        /// <param name="dossierHeaderAlertMappingRepository">The dossier header alert mapping repository.</param>
        /// <param name="dossierRepository">The dossier repository.</param>
        /// <param name="dossierDocRepository">The dossier document repository.</param>
        public DeleteDossierManagerUnitOfWork(IHomepageDossierRepository homepageDossierRepository, ISharedDossierRepository sharedDossierRepository, IHomepageTemplateDossierRepository homepageTemplateDossierRepository, IDossierTagMappingRepository dossierTagMappingRepository, IDossierHeaderAlertMappingRepository dossierHeaderAlertMappingRepository, IDossierRepository dossierRepository, IDossierDocRepository dossierDocRepository)
        {
            _homepageDossierRepository = homepageDossierRepository;
            _sharedDossierRepository = sharedDossierRepository;
            _homepageTemplateDossierRepository = homepageTemplateDossierRepository;
            _dossierTagMappingRepository = dossierTagMappingRepository;
            _dossierHeaderAlertMappingRepository = dossierHeaderAlertMappingRepository;
            _dossierRepository = dossierRepository;
            _dossierDocRepository = dossierDocRepository;
        }

        #endregion

    }
}
