using LI.Data.Repository.Company;
using LI.Data.Repository.Publisher;
using LI.Data.Repository.User;

namespace LI.Data.Repository.Library
{
    /// <summary>
    /// Library book unit of work class
    /// </summary>
    /// <seealso cref="ILibraryBookUnitOfWork" />
    public class LibraryBookUnitOfWork : ILibraryBookUnitOfWork
    {
        #region Member variables

        /// <summary>
        /// The library book repository
        /// </summary>
        private readonly ILibraryBookRepository _libraryBookRepository;

        /// <summary>
        /// The library book author repository
        /// </summary>
        private readonly ILibraryBookAuthorRepository _libraryBookAuthorRepository;

        /// <summary>
        /// The application user repository
        /// </summary>
        private readonly IAppUserRepository _appUserRepository;

        /// <summary>
        /// The knowhow customer integration repository
        /// </summary>
        private readonly IKnowhowCustomerIntegrationRepository _knowhowCustomerIntegrationRepository;

        /// <summary>
        /// The publisher repository
        /// </summary>
        private readonly IPublisherRepository _publisherRepository;

        /// <summary>
        /// The publication titles repository
        /// </summary>
        private readonly IPublicationTitlesRepository _publicationTitlesRepository;

        #endregion

        #region Properties

        /// <summary>
        /// Gets the library book repository.
        /// </summary>
        /// <value>
        /// The library book repository.
        /// </value>
        public ILibraryBookRepository LibraryBookRepository => _libraryBookRepository;

        /// <summary>
        /// Gets the library book author repository.
        /// </summary>
        /// <value>
        /// The library book author repository.
        /// </value>
        public ILibraryBookAuthorRepository LibraryBookAuthorRepository => _libraryBookAuthorRepository;

        /// <summary>
        /// Gets the application user repository.
        /// </summary>
        /// <value>
        /// The application user repository.
        /// </value>
        public IAppUserRepository AppUserRepository => _appUserRepository;

        /// <summary>
        /// Gets the knowhow customer integration repository.
        /// </summary>
        /// <value>
        /// The knowhow customer integration repository.
        /// </value>
        public IKnowhowCustomerIntegrationRepository KnowhowCustomerIntegrationRepository => _knowhowCustomerIntegrationRepository;

        /// <summary>
        /// Gets the publisher repository.
        /// </summary>
        /// <value>
        /// The publisher repository.
        /// </value>
        public IPublisherRepository PublisherRepository => _publisherRepository;

        /// <summary>
        /// Gets the publication titles repository.
        /// </summary>
        /// <value>
        /// The publication titles repository.
        /// </value>
        public IPublicationTitlesRepository PublicationTitlesRepository => _publicationTitlesRepository;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="LibraryBookUnitOfWork" /> class.
        /// </summary>
        /// <param name="libraryBookRepository">The library book repository.</param>
        /// <param name="libraryBookAuthorRepository">The library book author repository.</param>
        /// <param name="appUserRepository">The application user repository.</param>
        /// <param name="knowhowCustomerIntegrationRepository">The knowhow customer integration repository.</param>
        /// <param name="publisherRepository">The publisher repository.</param>
        /// <param name="publicationTitlesRepository">The publication titles repository.</param>
        public LibraryBookUnitOfWork(ILibraryBookRepository libraryBookRepository, ILibraryBookAuthorRepository libraryBookAuthorRepository, IAppUserRepository appUserRepository, IKnowhowCustomerIntegrationRepository knowhowCustomerIntegrationRepository, IPublisherRepository publisherRepository, IPublicationTitlesRepository publicationTitlesRepository)
        {
            _libraryBookRepository = libraryBookRepository;
            _libraryBookAuthorRepository = libraryBookAuthorRepository;
            _appUserRepository = appUserRepository;
            _knowhowCustomerIntegrationRepository = knowhowCustomerIntegrationRepository;
            _publisherRepository = publisherRepository;
            _publicationTitlesRepository = publicationTitlesRepository;
        }

        #endregion
    }
}
