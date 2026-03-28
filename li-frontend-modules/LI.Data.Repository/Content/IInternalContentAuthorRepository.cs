using LI.Data.Entity;
using System.Collections.Generic;

namespace LI.Data.Repository.Content
{
    /// <summary>
    /// Interface for the library uploaded document author repository.
    /// </summary>
    public interface IInternalContentAuthorRepository
    {
        #region Methods

        /// <summary>
        /// Gets the authors.
        /// </summary>
        /// <param name="internalContentId">The internal content identifier.</param>
        /// <returns>Return authors</returns>
        ICollection<InternalContentAuthor> GetAuthors(long internalContentId);

        /// <summary>
        /// Adds the specified library uploaded document authors.
        /// </summary>
        /// <param name="libraryCatalogAuthors">The library uploaded document authors.</param>
        void Add(ICollection<InternalContentAuthor> libraryCatalogAuthors);

        /// <summary>
        /// Deletes the specified ids.
        /// </summary>
        /// <param name="ids">The ids.</param>
        void Delete(ICollection<long> ids);

        #endregion
    }
}