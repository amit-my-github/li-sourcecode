using LI.Data.Repository.Document;
using LI.Data.Repository.PersonalHomepageTemplate;
using LI.Data.Repository.User;
using IHomepageDossierRepository = LI.Data.Repository.PersonalHomepage.IHomepageDossierRepository;

namespace LI.Data.Repository.Dossier
{
    /// <summary>
    /// Sub dossier unit of work class
    /// </summary>
    /// <seealso cref="ISubDossierUnitOfWork" />
    public class SubDossierUnitOfWork : ISubDossierUnitOfWork
    {
        #region Member variables

        /// <summary>
        /// The dossier repository
        /// </summary>
        private readonly IDossierRepository _dossierRepository;

        /// <summary>
        /// The dossier document repository
        /// </summary>
        private readonly IDossierDocRepository _dossierDocRepository;

        /// <summary>
        /// The dossier header repository
        /// </summary>
        private readonly IDossierHeaderRepository _dossierHeaderRepository;

        /// <summary>
        /// The dossier header alert mapping repository
        /// </summary>
        private readonly IDossierHeaderAlertMappingRepository _dossierHeaderAlertMappingRepository;

        /// <summary>
        /// The homepage dossier repository
        /// </summary>
        private readonly IHomepageDossierRepository _homepageDossierRepository;

        /// <summary>
        /// The homepage template dossier repository
        /// </summary>
        private readonly IHomepageTemplateDossierRepository _homepageTemplateDossierRepository;

        /// <summary>
        /// The dossier note repository
        /// </summary>
        private readonly IDossierNoteRepository _dossierNoteRepository;

        /// <summary>
        /// The dossier document repository
        /// </summary>
        private readonly IDossierDocTagRepository _dossierDocTagRepository;

        /// <summary>
        /// The application user repository
        /// </summary>
        private readonly IAppUserRepository _appUserRepository;

        /// <summary>
        /// The document annotation repository
        /// </summary>
        private readonly IDocumentAnnotationRepository _documentAnnotationRepository;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="SubDossierUnitOfWork" /> class.
        /// </summary>
        /// <param name="dossierRepository">The dossier repository.</param>
        /// <param name="dossierDocRepository">The dossier document repository.</param>
        /// <param name="dossierHeaderRepository">The dossier header repository.</param>
        /// <param name="dossierHeaderAlertMappingRepository">The dossier header alert mapping repository.</param>
        /// <param name="homepageDossierRepository">The homepage dossier repository.</param>
        /// <param name="homepageTemplateDossierRepository">The homepage template dossier repository.</param>
        /// <param name="dossierNoteRepository">The dossier note repository.</param>
        /// <param name="dossierDocTagRepository">The dossier document tag repository.</param>
        /// <param name="appUserRepository">The application user repository.</param>
        /// <param name="documentAnnotationRepository">The document annotation repository.</param>
        public SubDossierUnitOfWork(IDossierRepository dossierRepository, IDossierDocRepository dossierDocRepository, IDossierHeaderRepository dossierHeaderRepository, IDossierHeaderAlertMappingRepository dossierHeaderAlertMappingRepository, IHomepageDossierRepository homepageDossierRepository, IHomepageTemplateDossierRepository homepageTemplateDossierRepository, IDossierNoteRepository dossierNoteRepository, IDossierDocTagRepository dossierDocTagRepository, IAppUserRepository appUserRepository, IDocumentAnnotationRepository documentAnnotationRepository)
        {
            _dossierRepository = dossierRepository;
            _dossierDocRepository = dossierDocRepository;
            _dossierHeaderRepository = dossierHeaderRepository;
            _dossierHeaderAlertMappingRepository = dossierHeaderAlertMappingRepository;
            _homepageDossierRepository = homepageDossierRepository;
            _homepageTemplateDossierRepository = homepageTemplateDossierRepository;
            _dossierNoteRepository = dossierNoteRepository;
            _dossierDocTagRepository = dossierDocTagRepository;
            _appUserRepository = appUserRepository;
            _documentAnnotationRepository = documentAnnotationRepository;
        }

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
        /// Gets the dossier document repository.
        /// </summary>
        /// <value>
        /// The dossier document repository.
        /// </value>
        public IDossierDocRepository DossierDocRepository => _dossierDocRepository;

        /// <summary>
        /// Gets the dossier header repository.
        /// </summary>
        /// <value>
        /// The dossier header repository.
        /// </value>
        public IDossierHeaderRepository DossierHeaderRepository => _dossierHeaderRepository;

        /// <summary>
        /// Gets the dossier header alert mapping repository.
        /// </summary>
        /// <value>
        /// The dossier header alert mapping repository.
        /// </value>
        public IDossierHeaderAlertMappingRepository DossierHeaderAlertMappingRepository => _dossierHeaderAlertMappingRepository;

        /// <summary>
        /// Gets the homepage dossier repository.
        /// </summary>
        /// <value>
        /// The homepage dossier repository.
        /// </value>
        public IHomepageDossierRepository HomepageDossierRepository => _homepageDossierRepository;

        /// <summary>
        /// Gets the homepage template dossier repository.
        /// </summary>
        /// <value>
        /// The homepage template dossier repository.
        /// </value>
        public IHomepageTemplateDossierRepository HomepageTemplateDossierRepository => _homepageTemplateDossierRepository;

        /// <summary>
        /// Gets the dossier note repository.
        /// </summary>
        /// <value>
        /// The dossier note repository.
        /// </value>
        public IDossierNoteRepository DossierNoteRepository => _dossierNoteRepository;

        /// <summary>
        /// Gets the dossier document tag repository.
        /// </summary>
        /// <value>
        /// The dossier document tag repository.
        /// </value>
        public IDossierDocTagRepository DossierDocTagRepository => _dossierDocTagRepository;

        /// <summary>
        /// Gets the application user repository.
        /// </summary>
        /// <value>
        /// The application user repository.
        /// </value>
        public IAppUserRepository AppUserRepository => _appUserRepository;

        /// <summary>
        /// Gets the document annotation repository.
        /// </summary>
        /// <value>
        /// The document annotation repository.
        /// </value>
        public IDocumentAnnotationRepository DocumentAnnotationRepository => _documentAnnotationRepository;

        #endregion
    }
}
