using LI.Data.Repository.Document;
using LI.Model.BusinessModel.Documents;

namespace LI.BusinessLayer.Document
{
    /// <summary>
    /// Document annotation provider class
    /// </summary>
    public class DocumentAnnotationProvider: BusinessBase, IDocumentAnnotationProvider
    {
        #region Member variables

        /// <summary>
        /// The document annotation repository
        /// </summary>
        private readonly IDocumentAnnotationRepository _documentAnnotationRepository;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="DocumentAnnotationProvider"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="documentAnnotationRepository">The document annotation repository.</param>
        public DocumentAnnotationProvider(string subSiteCode, IDocumentAnnotationRepository documentAnnotationRepository)
        {
            SubSiteCode = subSiteCode;
            _documentAnnotationRepository = documentAnnotationRepository;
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
            return sourceId > 0 && userId > 0 ? _documentAnnotationRepository.GetDocumentAnnotation(sourceId, userId)?.XFDF : null;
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
            var response = new DocumentAnnotationDossierNoteMappingResponse();
            if (!string.IsNullOrWhiteSpace(annotationId) && sourceId > 0 && userId > 0)
            {
                var dossierDocId = _documentAnnotationRepository.GetDossierDocId(annotationId, sourceId, userId);
                var documentAnnotationDossierNoteDetails = _documentAnnotationRepository.GetDocumentAnnotationDossierNoteDetails(annotationId, sourceId, userId, dossierDocId);
                if (documentAnnotationDossierNoteDetails != null)
                {
                    response.DossierNoteId = documentAnnotationDossierNoteDetails.DossierNoteId;
                    response.DossierId = documentAnnotationDossierNoteDetails.DossierId;
                }
            }
            return response;
        }

        #endregion
    }
}
