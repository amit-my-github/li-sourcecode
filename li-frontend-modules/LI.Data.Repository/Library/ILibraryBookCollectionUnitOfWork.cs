using LI.Data.Repository.Company;
using LI.Data.Repository.Publisher;

namespace LI.Data.Repository.Library
{
    /// <summary>
    /// Interface for the library book collection unit of work.
    /// </summary>
    public interface ILibraryBookCollectionUnitOfWork
    {
        #region Properties

        /// <summary>
        /// Gets the library collection access repository.
        /// </summary>
        /// <value>
        /// The library collection access repository.
        /// </value>
        ILibraryCollectionAccessRepository LibraryCollectionAccessRepository { get; }

        /// <summary>
        /// Gets the company site access repository.
        /// </summary>
        /// <value>
        /// The company site access repository.
        /// </value>
        ICompanySiteAccessRepository CompanySiteAccessRepository { get; }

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