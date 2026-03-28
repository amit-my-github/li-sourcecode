using LI.Data.Entity;
using LI.Data.Entity.DTO;
using System.Collections.Generic;

namespace LI.Data.Repository.AcademicBookshop
{
    /// <summary>
    /// Interface of open access book repository.
    /// </summary>
    public interface IOpenAccessBookRepository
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
        /// Gets the open access books.
        /// </summary>
        /// <returns>
        /// Returns open access books.
        /// </returns>
        ICollection<OpenAccessBookDTO> GetOpenAccessBooks();

        /// <summary>
        /// Gets the open access books.
        /// </summary>
        /// <param name="openAccessType">Type of the affiliation.</param>
        /// <returns>
        /// Returns open access books lists
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        ICollection<OpenAccessBookDTO> GetOpenAccessBooks(string openAccessType);

        /// <summary>
        /// Gets the open access book by identifier.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>
        /// Returns Open access book.
        /// </returns>
        OpenAccessBookDTO GetOpenAccessBookById(long id);

        /// <summary>
        /// Deletes the open access book with specified identifier.
        /// </summary>
        /// <param name="id">The identifier.</param>
        void Delete(long id);

        /// <summary>
        /// Saves the specified open access book.
        /// </summary>
        /// <param name="openAccessBook">The open access book.</param>
        /// <returns>
        /// Returns status.
        /// </returns>
        string Save(OpenAccessBook openAccessBook);

        /// <summary>
        /// Gets the type of the access.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>
        /// Returns access type.
        /// </returns>
        string GetAccessType(long id);

        #endregion
    }
}
