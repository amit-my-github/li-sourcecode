using LI.Model.BusinessModel.Documents;

namespace LI.BusinessLayer.Document
{
    /// <summary>
    /// Interface for the i document annotation provider.
    /// </summary>
    public interface IDocumentAnnotationProvider : IBusinessBase
    {
        #region Methods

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
        /// Gets the document annotation dossier note details.
        /// </summary>
        /// <param name="annotationId">The annotation identifier.</param>
        /// <param name="sourceId">The source identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns Document annotation dossier note mapping response
        /// </returns>
        DocumentAnnotationDossierNoteMappingResponse GetDocumentAnnotationDossierNoteDetails(string annotationId, int sourceId, int userId);

        #endregion
    }
}
