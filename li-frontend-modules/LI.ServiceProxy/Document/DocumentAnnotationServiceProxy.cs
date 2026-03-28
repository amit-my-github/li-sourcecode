using LI.Model.BusinessModel.Documents;
using System.Collections.Generic;
using System.Globalization;

namespace LI.ServiceProxy.Document
{
    /// <summary>
    /// Document annotation service proxy class
    /// </summary>
    public class DocumentAnnotationServiceProxy : ServiceProxyBase, IDocumentAnnotationServiceProxy
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="DocumentAnnotationServiceProxy"/> class.
        /// </summary>
        /// <param name="siteCode">The site code.</param>
        public DocumentAnnotationServiceProxy(string siteCode)
        {
            ServiceUrlPrefix = "api/Document/DocumentAnnotation";
            SubSiteCode = siteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the document annotation.
        /// </summary>
        /// <param name="sourceId">The source identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns XML forms data format string.
        /// </returns>
        public string GetDocumentAnnotation(int sourceId, int userId)
        {
            var queryParam = new Dictionary<string, string>
            {
                {"sourceId", sourceId.ToString(CultureInfo.InvariantCulture)},
                {"userId", userId.ToString(CultureInfo.InvariantCulture) }
            };
            return GetRequest<string>("GetDocumentAnnotation", queryParam);
        }

        /// <summary>
        /// Saves the document annotation.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns Boolean
        /// </returns>
        public bool SaveDocumentAnnotation(DocumentAnnotationRequest request)
        {
            return MakeRequest<bool, DocumentAnnotationRequest>("SaveDocumentAnnotation", ServiceRequestType.Post, request);
        }

        /// <summary>
        /// Saves the document annotation dossier note mapping.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns true, if success; otherwise, false.
        /// </returns>
        public bool SaveDocumentAnnotationDossierNoteMapping(DocumentAnnotationDossierNoteMappingRequest request)
        {
            return MakeRequest<bool, DocumentAnnotationDossierNoteMappingRequest>("SaveDocumentAnnotationDossierNoteMapping", ServiceRequestType.Post, request);
        }

        /// <summary>
        /// Gets the document annotation dossier note details.
        /// </summary>
        /// <param name="annotationId">The annotation identifier.</param>
        /// <param name="sourceId">The source identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns Document annotation dossier note mapping response
        /// </returns>
        public DocumentAnnotationDossierNoteMappingResponse GetDocumentAnnotationDossierNoteDetails(string annotationId, int sourceId, int userId)
        {
            var queryParam = new Dictionary<string, string>
            {
                {"annotationId", annotationId},
                {"sourceId", sourceId.ToString(CultureInfo.InvariantCulture)},
                {"userId", userId.ToString(CultureInfo.InvariantCulture)}
            };
            return GetRequest<DocumentAnnotationDossierNoteMappingResponse>("GetDocumentAnnotationDossierNoteDetails", queryParam);
        }

        /// <summary>
        /// Deletes the document annotation dossier note mapping.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns true, if success; otherwise, false.
        /// </returns>
        public bool DeleteDocumentAnnotationDossierNoteMapping(DeleteDocumentAnnotationDossierNoteMappingRequest request)
        {
            return MakeRequest<bool, DeleteDocumentAnnotationDossierNoteMappingRequest>("DeleteDocumentAnnotationDossierNoteMapping", ServiceRequestType.Post, request);
        }

        #endregion
    }
}
