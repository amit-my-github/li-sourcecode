using LI.Data.Entity;
using LI.Data.Entity.DTO;
using System.Collections.Generic;

namespace LI.Data.Repository.Library
{
    /// <summary>
    /// Interface for the library catalog URL repository.
    /// </summary>
    public interface ILibraryCatalogUrlRepository
    {
        #region Methods

        /// <summary>
        /// Gets the urls.
        /// </summary>
        /// <param name="libraryCatalogId">The library catalog identifier.</param>
        /// <returns>
        /// Returns library catalog urls
        /// </returns>
        ICollection<LibraryCatalogUrlDTO> GetUrls(long libraryCatalogId);

        /// <summary>
        /// Adds the specified library catalog urls.
        /// </summary>
        /// <param name="libraryCatalogUrls">The library catalog urls.</param>
        void Add(ICollection<LibraryCatalogUrl> libraryCatalogUrls);

        /// <summary>
        /// Deletes the specified library catalog ids.
        /// </summary>
        /// <param name="libraryCatalogIds">The library catalog ids.</param>
        void Delete(ICollection<long> libraryCatalogIds);

        #endregion
    }
}