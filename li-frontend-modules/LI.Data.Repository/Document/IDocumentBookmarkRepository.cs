using LI.Data.Entity;
using System.Collections.Generic;

namespace LI.Data.Repository.Document
{
    /// <summary>
    /// Interface for the document bookmark repository.
    /// </summary>
    public interface IDocumentBookmarkRepository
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
        /// Adds the specified document bookmark.
        /// </summary>
        /// <param name="documentBookmark">The document bookmark.</param>
        void Add(DocumentBookmark documentBookmark);

        /// <summary>
        /// Gets the document bookmarks.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="sourceId">The source identifier.</param>
        /// <returns>
        /// Returns the document bookmarks.
        /// </returns>
        ICollection<DocumentBookmark> GetDocumentBookmarks(int userId, int sourceId);

        /// <summary>
        /// Gets the bookmark count.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="sourceId">The source identifier.</param>
        /// <returns>
        /// Returns the bookmark count.
        /// </returns>
        int GetBookmarkCount(int userId, int sourceId);

        /// <summary>
        /// Deletes the specified user identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="id">The identifier.</param>
        void Delete(int userId, long id);

        /// <summary>
        /// Deletes the specified user identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="sourceId">The source identifier.</param>
        /// <param name="pageNumber">The page number.</param>
        void Delete(int userId, int sourceId, int pageNumber);

        /// <summary>
        /// Deletes the by user identifier.
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        void DeleteByUserId(ICollection<int> userIds);

        /// <summary>
        /// Updates the name of the bookmark.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <param name="name">The name.</param>
        void UpdateBookmarkName(long id, string name);

        #endregion
    }
}
