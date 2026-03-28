using System.Collections.Generic;

namespace LI.Data.Repository.Library
{
    /// <summary>
    /// Interface for the library book author repository.
    /// </summary>
    public interface ILibraryBookAuthorRepository 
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
        /// <param name="bookAuthors">The book authors.</param>
        void Save(ICollection<Entity.LibraryBookAuthor> bookAuthors);

        #endregion
    }
}