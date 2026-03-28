using LI.Data.Repository.Company;
using LI.Data.Repository.Document;
using LI.Data.Repository.Dossier;
using LI.Data.Repository.PersonalHomepage;

namespace LI.Data.Repository.Source
{
    /// <summary>
    /// The source option unit of work class
    /// </summary>
    public class SourceOptionUnitOfWork : ISourceOptionUnitOfWork
    {
        #region Member variables

        /// <summary>
        /// The alert repository
        /// </summary>
        private readonly ICompanyRepository _companyRepository;

        /// <summary>
        /// The dossier repository
        /// </summary>
        private readonly IDossierRepository _dossierRepository;

        /// <summary>
        /// The homepage bronnen repository
        /// </summary>
        private readonly IHomepageBronnenRepository _homepageBronnenRepository;

        /// <summary>
        /// The document bookmark repository
        /// </summary>
        private readonly IDocumentBookmarkRepository _documentBookmarkRepository;

        /// <summary>
        /// The homepage library catalog repository
        /// </summary>
        private readonly IHomepageLibraryCatalogRepository _homepageLibraryCatalogRepository;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="SourceOptionUnitOfWork" /> class.
        /// </summary>
        /// <param name="homepageBronnenRepository">The homepage bronnen repository.</param>
        /// <param name="dossierRepository">The dossier repository.</param>
        /// <param name="companyRepository">The company repository.</param>
        /// <param name="documentBookmarkRepository">The document bookmark repository.</param>
        /// <param name="homepageLibraryCatalogRepository">The homepage library catalog repository.</param>
        public SourceOptionUnitOfWork(IHomepageBronnenRepository homepageBronnenRepository, IDossierRepository dossierRepository, ICompanyRepository companyRepository, IDocumentBookmarkRepository documentBookmarkRepository, IHomepageLibraryCatalogRepository homepageLibraryCatalogRepository)
        {
            _homepageBronnenRepository = homepageBronnenRepository;
            _companyRepository = companyRepository;
            _dossierRepository = dossierRepository;
            _documentBookmarkRepository = documentBookmarkRepository;
            _homepageLibraryCatalogRepository = homepageLibraryCatalogRepository;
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
        /// The company repository.
        /// </summary>
        public ICompanyRepository CompanyRepository
        {
            get { return _companyRepository; }
        }

        /// <summary>
        /// The homepage bronnen repository.
        /// </summary>
        public IHomepageBronnenRepository HomepageBronnenRepository
        {
            get { return _homepageBronnenRepository; }
        }

        /// <summary>
        /// Gets the document bookmark repository.
        /// </summary>
        /// <value>
        /// The document bookmark repository.
        /// </value>
        public IDocumentBookmarkRepository DocumentBookmarkRepository
        {
            get { return _documentBookmarkRepository; }
        }

        /// <summary>
        /// Gets the homepage library catalog repository.
        /// </summary>
        /// <value>
        /// The homepage library catalog repository.
        /// </value>
        public IHomepageLibraryCatalogRepository HomepageLibraryCatalogRepository
        {
            get { return _homepageLibraryCatalogRepository; }
        }

        #endregion
    }
}
