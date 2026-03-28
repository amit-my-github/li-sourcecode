using LI.Data.Entity;
using LI.Data.Entity.DTO;
using System.Collections.Generic;

namespace LI.Data.Repository.Library
{
    /// <summary>
    /// Interface for the library catalog author repository.
    /// </summary>
    public interface ILibraryCatalogAuthorRepository
    {
        #region Methods

        /// <summary>
        /// Gets the authors.
        /// </summary>
        /// <param name="catalogId">The catalog identifier.</param>
        /// <returns>
        /// Returns authors
        /// </returns>
        ICollection<LibraryCatalogAuthorDTO> GetAuthors(long catalogId);

        /// <summary>
        /// Adds the specified library catalog authors.
        /// </summary>
        /// <param name="libraryCatalogAuthors">The library catalog authors.</param>
        void Add(ICollection<LibraryCatalogAuthor> libraryCatalogAuthors);

        /// <summary>
        /// Deletes the specified ids.
        /// </summary>
        /// <param name="ids">The ids.</param>
        void Delete(ICollection<long> ids);

        #endregion
    }
}
