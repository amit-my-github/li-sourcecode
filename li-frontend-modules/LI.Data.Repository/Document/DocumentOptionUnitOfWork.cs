using LI.Data.Repository.Company;
using LI.Data.Repository.Content;
using LI.Data.Repository.Dossier;
using LI.Data.Repository.User;

namespace LI.Data.Repository.Document
{
    /// <summary>
    /// Document option unit of work class
    /// </summary>
    /// <seealso cref="IDocumentOptionUnitOfWork" />
    public class DocumentOptionUnitOfWork : IDocumentOptionUnitOfWork
    {
        #region Member variables

        /// <summary>
        /// The company repository
        /// </summary>
        private readonly ICompanyRepository _companyRepository;

        /// <summary>
        /// The dossier repository
        /// </summary>
        private readonly IDossierRepository _dossierRepository;

        /// <summary>
        /// The document bookmark repository
        /// </summary>
        private readonly IDocumentBookmarkRepository _documentBookmarkRepository;
        
        /// <summary>
        /// The application user repository
        /// </summary>
        private readonly IAppUserRepository _appUserRepository;

        /// <summary>
        /// The internal content repository
        /// </summary>
        private readonly IInternalContentRepository _internalContentRepository;

        #endregion

        #region Properties

        /// <summary>
        /// Gets the company repository.
        /// </summary>
        /// <value>
        /// The company repository.
        /// </value>
        public ICompanyRepository CompanyRepository => _companyRepository;

        /// <summary>
        /// Gets the dossier repository.
        /// </summary>
        /// <value>
        /// The dossier repository.
        /// </value>
        public IDossierRepository DossierRepository => _dossierRepository;

        /// <summary>
        /// Gets the document bookmark repository.
        /// </summary>
        /// <value>
        /// The document bookmark repository.
        /// </value>
        public IDocumentBookmarkRepository DocumentBookmarkRepository => _documentBookmarkRepository;

        /// <summary>
        /// Gets the application user repository.
        /// </summary>
        /// <value>
        /// The application user repository.
        /// </value>
        public IAppUserRepository AppUserRepository => _appUserRepository;

        /// <summary>
        /// Gets the internal content repository.
        /// </summary>
        /// <value>
        /// The internal content repository.
        /// </value>
        public IInternalContentRepository InternalContentRepository => _internalContentRepository;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="DocumentOptionUnitOfWork" /> class.
        /// </summary>
        /// <param name="companyRepository">The company repository.</param>
        /// <param name="dossierRepository">The dossier repository.</param>
        /// <param name="documentBookmarkRepository">The document bookmark repository.</param>
        /// <param name="appUserRepository">The application user repository.</param>
        /// <param name="internalContentRepository">The internal content repository.</param>
        public DocumentOptionUnitOfWork(ICompanyRepository companyRepository, IDossierRepository dossierRepository, IDocumentBookmarkRepository documentBookmarkRepository, IAppUserRepository appUserRepository, IInternalContentRepository internalContentRepository)
        {
            _companyRepository = companyRepository;
            _dossierRepository = dossierRepository;
            _documentBookmarkRepository = documentBookmarkRepository;
            _appUserRepository = appUserRepository;
            _internalContentRepository = internalContentRepository;
        }

        #endregion
    }
}
