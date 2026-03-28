using LI.Model.BusinessModel.Documents;
using System.Collections.Generic;

namespace LI.ServiceProxy.Document
{
    /// <summary>
    /// Interface for the document bookmark service proxy.
    /// </summary>
    public interface IDocumentBookmarkServiceProxy : IServiceProxyBase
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
        /// Deletes the specified document bookmark from book.
        /// </summary>
        /// <param name="documentBookmark">The document bookmark.</param>
        void Delete(DocumentBookmark documentBookmark);

        /// <summary>
        /// Updates the name of the bookmark.
        /// </summary>
        /// <param name="documentBookmark">The document bookmark.</param>
        void UpdateBookmarkName(DocumentBookmark documentBookmark);

        #endregion
    }
}
