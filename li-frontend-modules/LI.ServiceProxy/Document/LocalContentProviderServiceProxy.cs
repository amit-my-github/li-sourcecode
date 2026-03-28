using LI.Model.BusinessModel.Content;
using System.Collections.Generic;

namespace LI.ServiceProxy.Document
{
    /// <summary>
    /// Local content provider service proxy class.
    /// </summary>
    public class LocalContentProviderServiceProxy : ServiceProxyBase, ILocalContentProviderServiceProxy
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="LocalContentProviderServiceProxy"/> class.
        /// </summary>
        /// <param name="siteCode">The site code.</param>
        public LocalContentProviderServiceProxy(string siteCode)
        {
            ServiceUrlPrefix = "api/Document/LocalContentProvider";
            SubSiteCode = siteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the content.
        /// </summary>
        /// <param name="documentId">The document identifier.</param>
        /// <returns>
        /// Returns document content
        /// </returns>
        public DocumentContent GetContent(string documentId)
        {
            var queryParam = new Dictionary<string, string>
                {
                    {"documentId", documentId}
                };
            return GetRequest<DocumentContent>("GetContent", queryParam);
        }

        /// <summary>
        /// Gets the thumbnail image.
        /// </summary>
        /// <param name="documentId">The document identifier.</param>
        /// <param name="isbn">The isbn.</param>
        /// <returns>
        /// Returns Document content
        /// </returns>
        public DocumentContent GetThumbnailImage(string documentId, string isbn)
        {
            var queryParam = new Dictionary<string, string>
            {
                {"documentId", documentId},{"isbn", isbn}
            };
            return GetRequest<DocumentContent>("GetThumbnailImage", queryParam);
        }

        #endregion
    }
}
