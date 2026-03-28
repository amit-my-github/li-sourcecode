using LI.Data.Repository.User;

namespace LI.Data.Repository.Library
{
    /// <summary>
    /// Interface for the library catalog unit of work.
    /// </summary>
    public interface ILibraryCatalogUnitOfWork
    {
        #region Properties

        /// <summary>
        /// Gets the library catalog repository.
        /// </summary>
        /// <value>
        /// The library catalog repository.
        /// </value>
        ILibraryCatalogRepository LibraryCatalogRepository { get; }

        /// <summary>
        /// Gets the library catalog author repository.
        /// </summary>
        /// <value>
        /// The library catalog author repository.
        /// </value>
        ILibraryCatalogAuthorRepository LibraryCatalogAuthorRepository { get; }

        /// <summary>
        /// Gets the library catalog information repository.
        /// </summary>
        /// <value>
        /// The library catalog information repository.
        /// </value>
        ILibraryCatalogInformationRepository LibraryCatalogInformationRepository { get; }

        /// <summary>
        /// Gets the library catalog log repository.
        /// </summary>
        /// <value>
        /// The library catalog log repository.
        /// </value>
        ILibraryCatalogLogRepository LibraryCatalogLogRepository { get; }

        /// <summary>
        /// Gets the application user repository.
        /// </summary>
        /// <value>
        /// The application user repository.
        /// </value>
        IAppUserRepository AppUserRepository { get; }

        /// <summary>
        /// Gets the library catalog keyword repository.
        /// </summary>
        /// <value>
        /// The library catalog keyword repository.
        /// </value>
        ILibraryCatalogKeywordRepository LibraryCatalogKeywordRepository { get; }

        /// <summary>
        /// Gets the library catalog URL repository.
        /// </summary>
        /// <value>
        /// The library catalog URL repository.
        /// </value>
        ILibraryCatalogUrlRepository LibraryCatalogUrlRepository { get; }

        /// <summary>
        /// Gets the library catalog law area repository.
        /// </summary>
        /// <value>
        /// The library catalog law area repository.
        /// </value>
        ILibraryCatalogLawAreaRepository LibraryCatalogLawAreaRepository { get; }

        /// <summary>
        /// Gets the library catalog topic repository.
        /// </summary>
        /// <value>
        /// The library catalog topic repository.
        /// </value>
        ILibraryCatalogTopicRepository LibraryCatalogTopicRepository { get; }

        #endregion
    }
}
