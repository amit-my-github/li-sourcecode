using LI.Data.Entity;
using System.Collections.Generic;

namespace LI.Data.Repository.Content
{
    /// <summary>
    /// Interface for the library uploaded document keyword repository.
    /// </summary>
    public interface IInternalContentKeywordRepository
    {
        #region Methods

        /// <summary>
        /// Gets the keywords.
        /// </summary>
        /// <param name="internalContentId">The internal content identifier.</param>
        /// <returns>
        /// Returns library uploaded document keywords of specified uploaded document
        /// </returns>
        ICollection<InternalContentKeyword> GetKeywords(long internalContentId);

        /// <summary>
        /// Adds the specified keywords.
        /// </summary>
        /// <param name="keywords">The keywords.</param>
        void Add(ICollection<InternalContentKeyword> keywords);

        /// <summary>
        /// Deletes the specified keyword ids.
        /// </summary>
        /// <param name="keywordIds">The keyword ids.</param>
        void Delete(ICollection<long> keywordIds);

        #endregion
    }
}