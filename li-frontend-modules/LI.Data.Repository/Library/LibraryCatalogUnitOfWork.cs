using LI.Data.Repository.User;

namespace LI.Data.Repository.Library
{
    /// <summary>
    /// Library catalog unit of work class
    /// </summary>
    /// <seealso cref="ILibraryCatalogUnitOfWork" />
    public class LibraryCatalogUnitOfWork : ILibraryCatalogUnitOfWork
    {
        #region Member variables

        /// <summary>
        /// The library catalog repository
        /// </summary>
        private readonly ILibraryCatalogRepository _libraryCatalogRepository;

        /// <summary>
        /// The library catalog author repository
        /// </summary>
        private readonly ILibraryCatalogAuthorRepository _libraryCatalogAuthorRepository;

        /// <summary>
        /// The library catalog information repository
        /// </summary>
        private readonly ILibraryCatalogInformationRepository _libraryCatalogInformationRepository;

        /// <summary>
        /// The library catalog log repository
        /// </summary>
        private readonly ILibraryCatalogLogRepository _libraryCatalogLogRepository;

        /// <summary>
        /// The application user repository
        /// </summary>
        private readonly IAppUserRepository _appUserRepository;

        /// <summary>
        /// The library catalog keyword repository
        /// </summary>
        private readonly ILibraryCatalogKeywordRepository _libraryCatalogKeywordRepository;

        /// <summary>
        /// The library catalog URL repository
        /// </summary>
        private readonly ILibraryCatalogUrlRepository _libraryCatalogUrlRepository;

        /// <summary>
        /// The library catalog law area repository
        /// </summary>
        private readonly ILibraryCatalogLawAreaRepository _libraryCatalogLawAreaRepository;

        /// <summary>
        /// The library catalog topic repository
        /// </summary>
        private readonly ILibraryCatalogTopicRepository _libraryCatalogTopicRepository;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="LibraryCatalogUnitOfWork" /> class.
        /// </summary>
        /// <param name="libraryCatalogRepository">The library catalog repository.</param>
        /// <param name="libraryCatalogAuthorRepository">The library catalog author repository.</param>
        /// <param name="libraryCatalogInformationRepository">The library catalog information repository.</param>
        /// <param name="libraryCatalogLogRepository">The library catalog log repository.</param>
        /// <param name="appUserRepository">The application user repository.</param>
        /// <param name="libraryCatalogKeywordRepository">The library catalog keyword repository.</param>
        /// <param name="libraryCatalogUrlRepository">The library catalog URL repository.</param>
        /// <param name="libraryCatalogLawAreaRepository">The library catalog law area repository.</param>
        /// <param name="libraryCatalogTopicRepository">The library catalog topic repository.</param>
        public LibraryCatalogUnitOfWork(ILibraryCatalogRepository libraryCatalogRepository, ILibraryCatalogAuthorRepository libraryCatalogAuthorRepository, ILibraryCatalogInformationRepository libraryCatalogInformationRepository, ILibraryCatalogLogRepository libraryCatalogLogRepository, IAppUserRepository appUserRepository, ILibraryCatalogKeywordRepository libraryCatalogKeywordRepository, ILibraryCatalogUrlRepository libraryCatalogUrlRepository, ILibraryCatalogLawAreaRepository libraryCatalogLawAreaRepository, ILibraryCatalogTopicRepository libraryCatalogTopicRepository)
        {
            _libraryCatalogRepository = libraryCatalogRepository;
            _libraryCatalogAuthorRepository = libraryCatalogAuthorRepository;
            _libraryCatalogInformationRepository = libraryCatalogInformationRepository;
            _libraryCatalogLogRepository = libraryCatalogLogRepository;
            _appUserRepository = appUserRepository;
            _libraryCatalogKeywordRepository = libraryCatalogKeywordRepository;
            _libraryCatalogUrlRepository = libraryCatalogUrlRepository;
            _libraryCatalogLawAreaRepository = libraryCatalogLawAreaRepository;
            _libraryCatalogTopicRepository = libraryCatalogTopicRepository;
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets the library catalog repository.
        /// </summary>
        /// <value>
        /// The library catalog repository.
        /// </value>
        public ILibraryCatalogRepository LibraryCatalogRepository => _libraryCatalogRepository;

        /// <summary>
        /// Gets the library catalog author repository.
        /// </summary>
        /// <value>
        /// The library catalog author repository.
        /// </value>
        public ILibraryCatalogAuthorRepository LibraryCatalogAuthorRepository => _libraryCatalogAuthorRepository;

        /// <summary>
        /// Gets the library catalog information repository.
        /// </summary>
        /// <value>
        /// The library catalog information repository.
        /// </value>
        public ILibraryCatalogInformationRepository LibraryCatalogInformationRepository => _libraryCatalogInformationRepository;

        /// <summary>
        /// Gets the library catalog log repository.
        /// </summary>
        /// <value>
        /// The library catalog log repository.
        /// </value>
        public ILibraryCatalogLogRepository LibraryCatalogLogRepository => _libraryCatalogLogRepository;

        /// <summary>
        /// Gets the application user repository.
        /// </summary>
        /// <value>
        /// The application user repository.
        /// </value>
        public IAppUserRepository AppUserRepository => _appUserRepository;

        /// <summary>
        /// Gets the library catalog keyword repository.
        /// </summary>
        /// <value>
        /// The library catalog keyword repository.
        /// </value>
        public ILibraryCatalogKeywordRepository LibraryCatalogKeywordRepository => _libraryCatalogKeywordRepository;

        /// <summary>
        /// Gets the library catalog URL repository.
        /// </summary>
        /// <value>
        /// The library catalog URL repository.
        /// </value>
        public ILibraryCatalogUrlRepository LibraryCatalogUrlRepository => _libraryCatalogUrlRepository;

        /// <summary>
        /// Gets the library catalog law area repository.
        /// </summary>
        /// <value>
        /// The library catalog law area repository.
        /// </value>
        public ILibraryCatalogLawAreaRepository LibraryCatalogLawAreaRepository => _libraryCatalogLawAreaRepository;

        /// <summary>
        /// Gets the library catalog topic repository.
        /// </summary>
        /// <value>
        /// The library catalog topic repository.
        /// </value>
        public ILibraryCatalogTopicRepository LibraryCatalogTopicRepository => _libraryCatalogTopicRepository;

        #endregion
    }
}
