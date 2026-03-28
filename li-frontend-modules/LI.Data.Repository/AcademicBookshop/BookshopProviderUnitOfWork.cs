using LI.Data.Repository.Company;
using LI.Data.Repository.Publisher;
using LI.Data.Repository.User;

namespace LI.Data.Repository.AcademicBookshop
{
    /// <summary>
    /// Book shop Provider Unit Of Work
    /// </summary>
    /// <seealso cref="IBookshopUnitOfWork" />
    public class BookshopProviderUnitOfWork : IBookshopProviderUnitOfWork
    {
        #region Member variables

        /// <summary>
        /// The bookshop basket repository
        /// </summary>
        private readonly IPublisherRepository _publisherRepository;

        /// <summary>
        /// The application user repository
        /// </summary>
        private readonly IAppUserRepository _appUserRepository;

        /// <summary>
        /// The open access book repository
        /// </summary>
        private readonly IOpenAccessBookRepository _openAccessBookRepository;

        /// <summary>
        /// The company repository
        /// </summary>
        private readonly ICompanyRepository _companyRepository;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="BookshopProviderUnitOfWork"/> class.
        /// </summary>
        /// <param name="publisherRepository">The publisher repository.</param>
        /// <param name="appUserRepository">The application user repository.</param>
        /// <param name="openAccessBookRepository">The open access book repository.</param>
        /// <param name="companyRepository">The company repository.</param>
        public BookshopProviderUnitOfWork(IPublisherRepository publisherRepository, IAppUserRepository appUserRepository, IOpenAccessBookRepository openAccessBookRepository, ICompanyRepository companyRepository)
        {
            _publisherRepository = publisherRepository;
            _appUserRepository = appUserRepository;
            _openAccessBookRepository = openAccessBookRepository;
            _companyRepository = companyRepository;
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets the publisher repository.
        /// </summary>
        /// <value>
        /// The publisher repository.
        /// </value>
        public IPublisherRepository PublisherRepository => _publisherRepository;

        /// <summary>
        /// Gets the application user repository.
        /// </summary>
        /// <value>
        /// The application user repository.
        /// </value>
        public IAppUserRepository AppUserRepository => _appUserRepository;

        /// <summary>
        /// Gets the open access book repository.
        /// </summary>
        /// <value>
        /// The open access book repository.
        /// </value>
        public IOpenAccessBookRepository OpenAccessBookRepository => _openAccessBookRepository;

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
