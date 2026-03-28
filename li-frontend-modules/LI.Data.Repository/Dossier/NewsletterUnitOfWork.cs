using LI.Data.Repository.Company;
using LI.Data.Repository.Document;
using IAppUserRepository = LI.Data.Repository.User.IAppUserRepository;

namespace LI.Data.Repository.Dossier
{
    /// <summary>
    /// Newsletter unit of work class
    /// </summary>
    public class NewsletterUnitOfWork : INewsletterUnitOfWork
    {
        #region Member variables
        
        /// <summary>
        /// The dossier repository
        /// </summary>
        private readonly IDossierRepository _dossierRepository;

        /// <summary>
        /// The newsletter recipient repository
        /// </summary>
        private readonly INewsletterRecipientRepository _newsletterRecipientRepository;

        /// <summary>
        /// The application user repository
        /// </summary>
        private readonly IAppUserRepository _appUserRepository;

        /// <summary>
        /// The dossier document repository
        /// </summary>
        private readonly IDossierDocRepository _dossierDocRepository;

        /// <summary>
        /// The newsletter external recipient repository
        /// </summary>
        private readonly INewsletterExternalRecipientRepository _newsletterExternalRecipientRepository;

        /// <summary>
        /// The company repository
        /// </summary>
        private readonly ICompanyRepository _companyRepository;

        /// <summary>
        /// The dossier note repository
        /// </summary>
        private readonly IDossierNoteRepository _dossierNoteRepository;

        /// <summary>
        /// The dossier header alert mapping repository
        /// </summary>
        private readonly IDossierHeaderAlertMappingRepository _dossierHeaderAlertMappingRepository;

        /// <summary>
        /// The newsletter recipient dept repository
        /// </summary>
        private readonly INewsletterRecipientDeptRepository _newsletterRecipientDeptRepository;

        /// <summary>
        /// The document annotation repository
        /// </summary>
        private readonly IDocumentAnnotationRepository _documentAnnotationRepository;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="NewsletterUnitOfWork" /> class.
        /// </summary>
        /// <param name="dossierRepository">The dossier repository.</param>
        /// <param name="newsletterRecipientRepository">The newsletter recipient repository.</param>
        /// <param name="appUserRepository">The application user repository.</param>
        /// <param name="dossierDocRepository">The dossier document repository.</param>
        /// <param name="newsletterExternalRecipientRepository">The newsletter external recipient repository.</param>
        /// <param name="companyRepository">The company repository.</param>
        /// <param name="dossierNoteRepository">The dossier note repository.</param>
        /// <param name="dossierHeaderAlertMappingRepository">The dossier header alert mapping repository.</param>
        /// <param name="newsletterRecipientDeptRepository">The newsletter recipient dept repository.</param>
        /// <param name="documentAnnotationRepository">The document annotation repository.</param>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Dept")]
        public NewsletterUnitOfWork(IDossierRepository dossierRepository, INewsletterRecipientRepository newsletterRecipientRepository, IAppUserRepository appUserRepository, IDossierDocRepository dossierDocRepository, INewsletterExternalRecipientRepository newsletterExternalRecipientRepository, ICompanyRepository companyRepository, IDossierNoteRepository dossierNoteRepository, IDossierHeaderAlertMappingRepository dossierHeaderAlertMappingRepository, INewsletterRecipientDeptRepository newsletterRecipientDeptRepository, IDocumentAnnotationRepository documentAnnotationRepository)
        {
            _dossierRepository = dossierRepository;
            _newsletterRecipientRepository = newsletterRecipientRepository;
            _appUserRepository = appUserRepository;
            _dossierDocRepository = dossierDocRepository;
            _newsletterExternalRecipientRepository = newsletterExternalRecipientRepository;
            _companyRepository = companyRepository;
            _dossierNoteRepository = dossierNoteRepository;
            _dossierHeaderAlertMappingRepository = dossierHeaderAlertMappingRepository;
            _newsletterRecipientDeptRepository = newsletterRecipientDeptRepository;
            _documentAnnotationRepository = documentAnnotationRepository;
        }

        #endregion

        #region Properties

        /// <summary>
        /// The dossier repository
        /// </summary>
        public IDossierRepository DossierRepository
        {
            get { return _dossierRepository; }
        }

        /// <summary>
        /// The newsletterrecipient repository
        /// </summary>
        public INewsletterRecipientRepository NewsletterRecipientRepository
        {
            get { return _newsletterRecipientRepository; }
        }

        /// <summary>
        /// The appuser repository
        /// </summary>
        public IAppUserRepository AppUserRepository
        {
            get { return _appUserRepository; }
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

        /// <summary>
        /// Gets the newsletter external recipient repository.
        /// </summary>
        /// <value>
        /// The newsletter external recipient repository.
        /// </value>
        public INewsletterExternalRecipientRepository NewsletterExternalRecipientRepository
        {
            get { return _newsletterExternalRecipientRepository; }
        }

        /// <summary>
        /// Gets the company repository.
        /// </summary>
        /// <value>
        /// The company repository.
        /// </value>
        public ICompanyRepository CompanyRepository
        {
            get { return _companyRepository; }
        }

        /// <summary>
        /// Gets the dossier note repository.
        /// </summary>
        /// <value>
        /// The dossier note repository.
        /// </value>
        public IDossierNoteRepository DossierNoteRepository
        {
            get { return _dossierNoteRepository; }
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
        /// Gets the newsletter recipient dept repository.
        /// </summary>
        /// <value>
        /// The newsletter recipient dept repository.
        /// </value>
        public INewsletterRecipientDeptRepository NewsletterRecipientDeptRepository
        {
            get { return _newsletterRecipientDeptRepository; }
        }

        /// <summary>
        /// Gets the document annotation repository.
        /// </summary>
        /// <value>
        /// The document annotation repository.
        /// </value>
        public IDocumentAnnotationRepository DocumentAnnotationRepository
        {
            get { return _documentAnnotationRepository; }
        }

        #endregion
    }
}