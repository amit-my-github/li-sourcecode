using AutoMapper;
using LI.Core.Extensions;
using LI.Data.Entity;
using LI.Data.Repository.Document;
using LI.Model.BusinessModel.Documents;

namespace LI.BusinessLayer.Document
{
    /// <summary>
    /// Document annotation management class
    /// </summary>
    public class DocumentAnnotationManagement : BusinessBase, IDocumentAnnotationManagement
    {
        #region Member variables

        /// <summary>
        /// The document annotation repository
        /// </summary>
        private readonly IDocumentAnnotationRepository _documentAnnotationRepository;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="DocumentAnnotationManagement"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="documentAnnotationRepository">The document annotation repository.</param>
        public DocumentAnnotationManagement(string subSiteCode, IDocumentAnnotationRepository documentAnnotationRepository)
        {
            SubSiteCode = subSiteCode;
            _documentAnnotationRepository = documentAnnotationRepository;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Saves the document annotation.
        /// </summary>
        /// <param name="documentAnnotationRequest">The document annotation request.</param>
        /// <returns>
        /// Returns Boolean
        /// </returns>
        public bool SaveDocumentAnnotation(DocumentAnnotationRequest documentAnnotationRequest)
        {
            if (documentAnnotationRequest != null && documentAnnotationRequest.SourceId > 0)
            {
                var documentAnnotation = Mapper.Map<DocumentAnnotationRequest, DocumentAnnotation>(documentAnnotationRequest);
                documentAnnotation.XFDF = documentAnnotationRequest.Xfdf.RemoveASCIIControlCharacters();
                return _documentAnnotationRepository.Save(documentAnnotation);
            }
            return false;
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
            if (request != null && request.SourceId > 0 && !string.IsNullOrWhiteSpace(request.AnnotationId) && request.PageNumber > 0 && request.UserId > 0)
            {
                var documentAnnotationDossierNoteMapping = Mapper.Map<DocumentAnnotationDossierNoteMappingRequest, DocumentAnnotationDossierNoteMapping>(request);
                return _documentAnnotationRepository.SaveDocumentAnnotationDossierNoteMapping(documentAnnotationDossierNoteMapping);
            }
            return false;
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
            return request != null && request.SourceId > 0 && request.UserId > 0 && !string.IsNullOrWhiteSpace(request.AnnotationId) && _documentAnnotationRepository.DeleteDocumentAnnotationDossierNoteMapping(request.AnnotationId, request.SourceId, request.UserId);
        }

        #endregion
    }
}
