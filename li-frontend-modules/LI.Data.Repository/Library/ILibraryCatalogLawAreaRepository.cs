using LI.Data.Entity;
using LI.Data.Entity.DTO;
using System.Collections.Generic;

namespace LI.Data.Repository.Library
{
    /// <summary>
    /// Interface for the library catalog law area repository.
    /// </summary>
    public interface ILibraryCatalogLawAreaRepository
    {
        #region Methods

        /// <summary>
        /// Gets the law areas.
        /// </summary>
        /// <param name="catalogId">The catalog identifier.</param>
        /// <returns>Returns the law areas.</returns>
        ICollection<LibraryCatalogLawAreaDTO> GetLawAreas(long catalogId);

        /// <summary>
        /// Adds the specified library catalog law areas.
        /// </summary>
        /// <param name="libraryCatalogLawAreas">The library catalog law areas.</param>
        void Add(ICollection<LibraryCatalogLawArea> libraryCatalogLawAreas);

        /// <summary>
        /// Deletes the specified ids.
        /// </summary>
        /// <param name="ids">The ids.</param>
        void Delete(ICollection<long> ids);

        #endregion
    }
}
