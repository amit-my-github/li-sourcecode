using LI.Data.Entity;
using System.Collections.Generic;

namespace LI.Data.Repository.Content
{
    /// <summary>
    /// Interface for the library uploaded document law area repository.
    /// </summary>
    public interface IInternalContentLawAreaRepository
    {
        #region Methods

        /// <summary>
        /// Gets the law areas.
        /// </summary>
        /// <param name="internalContentId">The internal content identifier.</param>
        /// <returns>
        /// Returns the law areas.
        /// </returns>
        ICollection<InternalContentLawArea> GetLawAreas(long internalContentId);

        /// <summary>
        /// Adds the specified library uploaded document law areas.
        /// </summary>
        /// <param name="libraryCatalogLawAreas">The library uploaded document law areas.</param>
        void Add(ICollection<InternalContentLawArea> libraryCatalogLawAreas);

        /// <summary>
        /// Deletes the specified ids.
        /// </summary>
        /// <param name="ids">The ids.</param>
        void Delete(ICollection<long> ids);

        #endregion
    }
}