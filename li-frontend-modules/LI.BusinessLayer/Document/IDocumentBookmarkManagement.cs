using LI.Model.BusinessModel.Documents;
using System.Collections.Generic;

namespace LI.BusinessLayer.Document
{
    /// <summary>
    /// Interface for the document bookmark management.
    /// </summary>
    public interface IDocumentBookmarkManagement : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Adds the specified document bookmark.
        /// </summary>
        /// <param name="documentBookmark">The document bookmark.</param>
        void Add(DocumentBookmark documentBookmark);

        /// <summary>
        /// Gets the document bookmarks.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="source">The source.</param>
        /// <returns>
        /// Returns the document bookmarks.
        /// </returns>
        ICollection<DocumentBookmark> GetDocumentBookmarks(int userId, string source);

        /// <summary>
        /// Deletes the specified document bookmark.
        /// </summary>
        /// <param name="documentBookmark">The document bookmark.</param>
        void Delete(RemoveDocumentBookmark documentBookmark);

        /// <summary>
        /// Deletes the specified user identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="sourceId">The source identifier.</param>
        /// <param name="pageNumber">The page number.</param>
        void Delete(int userId, int sourceId, int pageNumber);

        /// <summary>
        /// Updates the name of the bookmark.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <param name="name">The name.</param>
        void UpdateBookmarkName(long id, string name);

        #endregion
    }
}
