using LI.Data.Entity;
using LI.Data.Entity.DTO;
using System.Collections.Generic;

namespace LI.Data.Repository.Library
{
    /// <summary>
    /// Interface for the library catalog keyword repository.
    /// </summary>
    public interface ILibraryCatalogKeywordRepository
    {
        #region Methods

        /// <summary>
        /// Gets the keywords.
        /// </summary>
        /// <param name="libraryCatalogId">The library catalog identifier.</param>
        /// <returns>
        /// Returns library catalog keywords of specified catalog
        /// </returns>
        ICollection<LibraryCatalogKeywordDTO> GetKeywords(long libraryCatalogId);

        /// <summary>
        /// Adds the specified keywords.
        /// </summary>
        /// <param name="keywords">The keywords.</param>
        void Add(ICollection<LibraryCatalogKeyword> keywords);

        /// <summary>
        /// Deletes the specified keyword ids.
        /// </summary>
        /// <param name="keywordIds">The keyword ids.</param>
        void Delete(ICollection<long> keywordIds);

        #endregion
    }
}