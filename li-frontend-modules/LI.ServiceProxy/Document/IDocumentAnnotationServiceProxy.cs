using LI.Model.BusinessModel.Documents;

namespace LI.ServiceProxy.Document
{
    /// <summary>
    /// Interface for the document annotation service proxy.
    /// </summary>
    public interface IDocumentAnnotationServiceProxy : IServiceProxyBase
    {
        #region Methods

        /// <summary>
        /// Saves the document annotation.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns Boolean
        /// </returns>
        bool SaveDocumentAnnotation(DocumentAnnotationRequest request);

        /// <summary>
        /// Gets the document annotation.
        /// </summary>
        /// <param name="sourceId">The source identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns XML forms data format string.
        /// </returns>
        string GetDocumentAnnotation(int sourceId, int userId);

        /// <summary>
        /// Saves the document annotation dossier note mapping.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns true, if success; otherwise, false.
        /// </returns>
        bool SaveDocumentAnnotationDossierNoteMapping(DocumentAnnotationDossierNoteMappingRequest request);

        /// <summary>
        /// Gets the document annotation dossier note details.
        /// </summary>
        /// <param name="annotationId">The annotation identifier.</param>
        /// <param name="sourceId">The source identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns Document annotation dossier note mapping response
        /// </returns>
        DocumentAnnotationDossierNoteMappingResponse GetDocumentAnnotationDossierNoteDetails(string annotationId, int sourceId, int userId);

        /// <summary>
        /// Deletes the document annotation dossier note mapping.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns true, if success; otherwise, false.
        /// </returns>
        bool DeleteDocumentAnnotationDossierNoteMapping(DeleteDocumentAnnotationDossierNoteMappingRequest request);

        #endregion
    }
}
