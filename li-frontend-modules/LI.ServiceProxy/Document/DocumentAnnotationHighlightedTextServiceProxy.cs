using LI.Model.BusinessModel.Documents.DocumentAnnotationHighlightedText;
using System.Collections.Generic;
using System.Globalization;

namespace LI.ServiceProxy.Document
{
    /// <summary>
    /// Document annotation highlighted text service proxy class
    /// </summary>
    public class DocumentAnnotationHighlightedTextServiceProxy : ServiceProxyBase, IDocumentAnnotationHighlightedTextServiceProxy
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="DocumentAnnotationHighlightedTextServiceProxy"/> class.
        /// </summary>
        /// <param name="siteCode">The site code.</param>
        public DocumentAnnotationHighlightedTextServiceProxy(string siteCode)
        {
            ServiceUrlPrefix = "api/Document/DocumentAnnotationHighlightedText";
            SubSiteCode = siteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the document annotation highlighted texts.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns Document annotation highlighted text response
        /// </returns>
        public DocumentAnnotationHighlightedTextResponse GetDocumentAnnotationHighlightedTexts(DocumentAnnotationHighlightedTextRequest request)
        {
            return MakeRequest<DocumentAnnotationHighlightedTextResponse, DocumentAnnotationHighlightedTextRequest>("GetDocumentAnnotationHighlightedTexts", ServiceRequestType.Post, request);
        }

        /// <summary>
        /// Saves the document annotation.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns true if saved; false otherwise.
        /// </returns>
        public bool Save(DocumentAnnotationHighlightedTextRequest request)
        {
            return MakeRequest<bool, DocumentAnnotationHighlightedTextRequest>("Save", ServiceRequestType.Post, request);
        }

        /// <summary>
        /// Deletes the specified user identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="sourceId">The source identifier.</param>
        /// <param name="annotationId">The annotation identifier.</param>
        public void Delete(int userId, int sourceId, string annotationId)
        {
            var queryParam = new Dictionary<string, string>
            {
                {"userId", userId.ToString(CultureInfo.InvariantCulture)},
                {"sourceId" , sourceId.ToString(CultureInfo.InvariantCulture)},
                {"annotationId", annotationId }
            };
            GetRequest<object>("Delete", queryParam);
        }

        /// <summary>
        /// Gets the preview.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns Document highlighted annotation response
        /// </returns>
        public DocumentAnnotationHighlightedTextPreviewResponse GetPreview(DocumentAnnotationHighlightedTextPreviewRequest request)
        {
            return MakeRequest<DocumentAnnotationHighlightedTextPreviewResponse, DocumentAnnotationHighlightedTextPreviewRequest>("GetPreview", ServiceRequestType.Post, request);
        }

        /// <summary>
        /// Gets the source identifier by source.
        /// </summary>
        /// <param name="source">The source.</param>
        /// <returns>
        /// Returns the source id.
        /// </returns>
        public int? GetSourceIdBySource(string source)
        {
            var queryParam = new Dictionary<string, string>
            {
                {"source", source}
            };
            return GetRequest<int?>("GetSourceIdBySource", queryParam);
        }

        #endregion
    }
}
