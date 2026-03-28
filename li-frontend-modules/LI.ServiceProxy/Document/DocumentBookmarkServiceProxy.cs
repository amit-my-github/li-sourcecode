using LI.Model.BusinessModel.Documents;
using System.Collections.Generic;
using System.Globalization;

namespace LI.ServiceProxy.Document
{
    /// <summary>
    /// Document bookmark service proxy class
    /// </summary>
    public class DocumentBookmarkServiceProxy : ServiceProxyBase, IDocumentBookmarkServiceProxy
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="DocumentBookmarkServiceProxy"/> class.
        /// </summary>
        /// <param name="siteCode">The site code.</param>
        public DocumentBookmarkServiceProxy(string siteCode)
        {
            ServiceUrlPrefix = "api/Document/DocumentBookmark";
            SubSiteCode = siteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Adds the specified document bookmark.
        /// </summary>
        /// <param name="documentBookmark">The document bookmark.</param>
        public void Add(DocumentBookmark documentBookmark)
        {
            MakeRequest<object, DocumentBookmark>("Add", ServiceRequestType.Post, documentBookmark);
        }

        /// <summary>
        /// Deletes the specified document bookmark.
        /// </summary>
        /// <param name="documentBookmark">The document bookmark.</param>
        public void Delete(RemoveDocumentBookmark documentBookmark)
        {
            MakeRequest<object, RemoveDocumentBookmark>("Delete", ServiceRequestType.Post, documentBookmark);
        }

        /// <summary>
        /// Deletes the specified document bookmark.
        /// </summary>
        /// <param name="documentBookmark">The document bookmark.</param>
        public void Delete(DocumentBookmark documentBookmark)
        {
            MakeRequest<object, DocumentBookmark>("DeleteBookmarkFromBook", ServiceRequestType.Post, documentBookmark);
        }

        /// <summary>
        /// Updates the name of the bookmark.
        /// </summary>
        /// <param name="documentBookmark">The document bookmark.</param>
        public void UpdateBookmarkName(DocumentBookmark documentBookmark)
        {
            MakeRequest<object, DocumentBookmark>("UpdateBookmarkName", ServiceRequestType.Post, documentBookmark);
        }

        /// <summary>
        /// Gets the document bookmarks.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="source">The source.</param>
        /// <returns>
        /// Returns the document bookmarks.
        /// </returns>
        public ICollection<DocumentBookmark> GetDocumentBookmarks(int userId, string source)
        {
            var queryParam = new Dictionary<string, string>
            {
                {"userId",userId.ToString(CultureInfo.InvariantCulture) },
                {"source",source}
            };
            return GetRequest<ICollection<DocumentBookmark>>("GetDocumentBookmarks", queryParam);
        }

        #endregion

    }
}
