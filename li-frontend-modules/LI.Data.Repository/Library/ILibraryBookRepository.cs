using System.Collections.Generic;

namespace LI.Data.Repository.Library
{
    /// <summary>
    /// Interface for the library book repository.
    /// </summary>
    public interface ILibraryBookRepository
    {

        #region Properties

        /// <summary>
        /// Gets or sets the connection string.
        /// </summary>
        /// <value>
        /// The connection string.
        /// </value>
        string ConnectionString { get; set; }

        #endregion

        #region Methods

        /// <summary>
        /// Saves the specified book.
        /// </summary>
        /// <param name="book">The book.</param>
        long? Save(Entity.LibraryBook book);

        /// <summary>
        /// Updates the book upload status.
        /// </summary>
        /// <param name="libraryBookId">The library book identifier.</param>
        void UpdateBookUploadStatus(long libraryBookId);

        /// <summary>
        /// Deletes the by company ids.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        void DeleteByCompanyIds(ICollection<int> companyIds);

        #endregion

    }
}