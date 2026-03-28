using LI.Data.Repository.Company;
using LI.Data.Repository.Dossier;
using LI.Data.Repository.PersonalHomepage;

namespace LI.Data.Repository.User
{
    /// <summary>
    /// Dossier adjustment unit of work class
    /// </summary>
    public class DossierAdjustmentUnitOfWork : IDossierAdjustmentUnitOfWork
    {

        #region Member variables

        /// <summary>
        /// The dossier repository
        /// </summary>
        private readonly IDossierRepository _dossierRepository;

        /// <summary>
        /// The shared dossier repository
        /// </summary>
        private readonly ISharedDossierRepository _sharedDossierRepository;

        /// <summary>
        /// The dossier note repository
        /// </summary>
        private readonly IDossierNoteRepository _dossierNoteRepository;

        /// <summary>
        /// The company repository
        /// </summary>
        private readonly ICompanyRepository _companyRepository;

        /// <summary>
        /// The newsletter recipient repository
        /// </summary>
        private readonly INewsletterRecipientRepository _newsletterRecipientRepository;

        /// <summary>
        /// The homepage dossier repository
        /// </summary>
        private readonly IHomepageDossierRepository _homepageDossierRepository;

        #endregion

        #region Properties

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
        /// Gets the newsletter recipient repository.
        /// </summary>
        /// <value>
        /// The newsletter recipient repository.
        /// </value>
        public INewsletterRecipientRepository NewsletterRecipientRepository
        {
            get { return _newsletterRecipientRepository; }
        }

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


        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="DossierAdjustmentUnitOfWork"/> class.
        /// </summary>
        /// <param name="dossierRepository">The dossier repository.</param>
        /// <param name="sharedDossierRepository">The shared dossier repository.</param>
        /// <param name="dossierNoteRepository">The dossier note repository.</param>
        /// <param name="companyRepository">The company repository.</param>
        /// <param name="newsletterRecipientRepository">The newsletter recipient repository.</param>
        /// <param name="homepageDossierRepository">The homepage dossier repository.</param>
        public DossierAdjustmentUnitOfWork(IDossierRepository dossierRepository, ISharedDossierRepository sharedDossierRepository, IDossierNoteRepository dossierNoteRepository, ICompanyRepository companyRepository, INewsletterRecipientRepository newsletterRecipientRepository, IHomepageDossierRepository homepageDossierRepository)
        {
            _dossierRepository = dossierRepository;
            _sharedDossierRepository = sharedDossierRepository;
            _dossierNoteRepository = dossierNoteRepository;
            _companyRepository = companyRepository;
            _newsletterRecipientRepository = newsletterRecipientRepository;
            _homepageDossierRepository = homepageDossierRepository;
        }

        #endregion

    }
}
