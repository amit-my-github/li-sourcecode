using LI.Model.BusinessModel.Documents;

namespace LI.BusinessLayer.Document
{
    /// <summary>
    /// Interface for the document annotation management.
    /// </summary>
    public interface IDocumentAnnotationManagement : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Saves the document annotation.
        /// </summary>
        /// <param name="documentAnnotationRequest">The document annotation request.</param>
        /// <returns>
        /// Returns Boolean
        /// </returns>
        bool SaveDocumentAnnotation(DocumentAnnotationRequest documentAnnotationRequest);

        /// <summary>
        /// Saves the document annotation dossier note mapping.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns true, if success; otherwise, false.
        /// </returns>
        bool SaveDocumentAnnotationDossierNoteMapping(DocumentAnnotationDossierNoteMappingRequest request);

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
