using LI.Data.Repository.Company;
using LI.Data.Repository.Library;
using LI.Data.Repository.User;

namespace LI.Data.Repository.PersonalHomepage
{
    /// <summary>
    /// Catalog widget unit of work class
    /// </summary>
    /// <seealso cref="ICatalogWidgetUnitOfWork" />
    public class CatalogWidgetUnitOfWork : ICatalogWidgetUnitOfWork
    {
        #region Member variables

        /// <summary>
        /// The homepage library catalog repository
        /// </summary>
        private readonly IHomepageLibraryCatalogRepository _homepageLibraryCatalogRepository;

        /// <summary>
        /// The library catalog repository
        /// </summary>
        private readonly ILibraryCatalogRepository _libraryCatalogRepository;

        /// <summary>
        /// The app user repository
        /// </summary>
        private readonly IAppUserRepository _appUserRepository;

        /// <summary>
        /// The company repository
        /// </summary>
        private readonly ICompanyRepository _companyRepository;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="CatalogWidgetUnitOfWork"/> class.
        /// </summary>
        /// <param name="homepageLibraryCatalogRepository">The homepage library catalog repository.</param>
        /// <param name="libraryCatalogRepository">The library catalog repository.</param>
        /// <param name="appUserRepository">The application user repository.</param>
        /// <param name="companyRepository">The company repository.</param>
        public CatalogWidgetUnitOfWork(IHomepageLibraryCatalogRepository homepageLibraryCatalogRepository, ILibraryCatalogRepository libraryCatalogRepository, IAppUserRepository appUserRepository, ICompanyRepository companyRepository)
        {
            _homepageLibraryCatalogRepository = homepageLibraryCatalogRepository;
            _libraryCatalogRepository = libraryCatalogRepository;
            _appUserRepository = appUserRepository;
            _companyRepository = companyRepository;
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets the homepage library catalog repository.
        /// </summary>
        /// <value>
        /// The homepage library catalog repository.
        /// </value>
        public IHomepageLibraryCatalogRepository HomepageLibraryCatalogRepository => _homepageLibraryCatalogRepository;

        /// <summary>
        /// Gets the library catalog repository.
        /// </summary>
        /// <value>
        /// The library catalog repository.
        /// </value>
        public ILibraryCatalogRepository LibraryCatalogRepository => _libraryCatalogRepository;

        /// <summary>
        /// Gets the application user repository.
        /// </summary>
        /// <value>
        /// The application user repository.
        /// </value>
        public IAppUserRepository AppUserRepository => _appUserRepository;

        /// <summary>
        /// Gets the company repository.
        /// </summary>
        /// <value>
        /// The company repository.
        /// </value>
        public ICompanyRepository CompanyRepository => _companyRepository;

        #endregion

    }
}
