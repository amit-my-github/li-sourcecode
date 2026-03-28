using LI.Data.Repository.Company;
using LI.Data.Repository.Publisher;
using LI.Data.Repository.User;

namespace LI.Data.Repository.Library
{
    /// <summary>
    /// Interface for the library book unit of work.
    /// </summary>
    public interface ILibraryBookUnitOfWork
    {
        #region Properties

        /// <summary>
        /// Gets the library book repository.
        /// </summary>
        /// <value>
        /// The library book repository.
        /// </value>
        ILibraryBookRepository LibraryBookRepository { get; }

        /// <summary>
        /// Gets the library book author repository.
        /// </summary>
        /// <value>
        /// The library book author repository.
        /// </value>
        ILibraryBookAuthorRepository LibraryBookAuthorRepository { get; }

        /// <summary>
        /// Gets the application user repository.
        /// </summary>
        /// <value>
        /// The application user repository.
        /// </value>
        IAppUserRepository AppUserRepository { get; }

        /// <summary>
        /// Gets the knowhow customer integration repository.
        /// </summary>
        /// <value>
        /// The knowhow customer integration repository.
        /// </value>
        IKnowhowCustomerIntegrationRepository KnowhowCustomerIntegrationRepository { get; }

        /// <summary>
        /// Gets the publisher repository.
        /// </summary>
        /// <value>
        /// The publisher repository.
        /// </value>
        IPublisherRepository PublisherRepository { get; }

        /// <summary>
        /// Gets the publication titles repository.
        /// </summary>
        /// <value>
        /// The publication titles repository.
        /// </value>
        IPublicationTitlesRepository PublicationTitlesRepository { get; }

        #endregion
    }
}