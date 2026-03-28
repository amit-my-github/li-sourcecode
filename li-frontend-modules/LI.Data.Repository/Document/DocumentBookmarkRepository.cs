using LI.Data.Entity;
using LI.Data.Framework;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace LI.Data.Repository.Document
{
    /// <summary>
    /// Document bookmark repository class
    /// </summary>
    public class DocumentBookmarkRepository : RepositoryBase, IDocumentBookmarkRepository
    {
        #region Methods

        /// <summary>
        /// Adds the specified document bookmark.
        /// </summary>
        /// <param name="documentBookmark">The document bookmark.</param>
        public void Add(DocumentBookmark documentBookmark)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                ctx.DocumentBookmarks.Add(documentBookmark);
                ctx.SaveChanges();
            }
        }

        /// <summary>
        /// Deletes the specified user identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="id">The identifier.</param>
        public void Delete(int userId, long id)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var documentBookmark = ctx.DocumentBookmarks.FirstOrDefault(item => item.UserId == userId && item.Id == id);
                if (documentBookmark != null)
                {
                    ctx.DocumentBookmarks.Remove(documentBookmark);
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Deletes the specified user identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="sourceId">The source identifier.</param>
        /// <param name="pageNumber">The page number.</param>
        public void Delete(int userId, int sourceId, int pageNumber)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var documentBookmark = ctx.DocumentBookmarks.FirstOrDefault(item => item.UserId == userId && item.PageNumber == pageNumber && item.SourceId == sourceId);
                if (documentBookmark != null)
                {
                    ctx.DocumentBookmarks.Remove(documentBookmark);
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Gets the document bookmarks.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="sourceId">The source identifier.</param>
        /// <returns>
        /// Returns the document bookmarks.
        /// </returns>
        public ICollection<DocumentBookmark> GetDocumentBookmarks(int userId, int sourceId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.DocumentBookmarks.Where(item => item.UserId == userId && item.SourceId == sourceId).OrderBy(x => x.PageNumber).ToList();
            }
        }

        /// <summary>
        /// Gets the bookmark count.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="sourceId">The source identifier.</param>
        /// <returns>
        /// Returns the bookmark count.
        /// </returns>
        public int GetBookmarkCount(int userId, int sourceId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.DocumentBookmarks.Count(item => item.UserId == userId && item.SourceId == sourceId);
            }
        }

        /// <summary>
        /// Deletes the by user identifier.
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        public void DeleteByUserId(ICollection<int> userIds)
        {
            const string sqlQuery = "DELETE FROM DocumentBookmark WHERE userId IN ({0})";
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                var param = objDb.AddParameters("c", (List<int>)userIds);
                objDb.ExecuteNonQuery(string.Format(CultureInfo.InvariantCulture, sqlQuery, param));
            }
        }

        /// <summary>
        /// Updates the name of the bookmark.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <param name="name">The name.</param>
        public void UpdateBookmarkName(long id, string name)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var documentBookmark = ctx.DocumentBookmarks.FirstOrDefault(item => item.Id == id);
                if (documentBookmark != null)
                {
                    documentBookmark.Name = name;
                    ctx.SaveChanges();
                }
            }
        }

        #endregion
    }
}
