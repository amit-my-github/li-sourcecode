using AutoMapper;
using LI.Data.Entity;
using LI.Data.Repository.Document;
using LI.Model.BusinessModel.Documents.DocumentAnnotationHighlightedText;

namespace LI.BusinessLayer.Document.HighlightedAnnotation
{
    /// <summary>
    /// Document annotation highlighted text management class
    /// </summary>
    public class DocumentAnnotationHighlightedTextManagement : BusinessBase, IDocumentAnnotationHighlightedTextManagement
    {
        #region Member variables

        /// <summary>
        /// The document annotation highlighted text repository
        /// </summary>
        private readonly IDocumentAnnotationHighlightedTextRepository _documentAnnotationHighlightedTextRepository;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="DocumentAnnotationHighlightedTextManagement"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="documentAnnotationHighlightedTextRepository">The document annotation highlighted text repository.</param>
        public DocumentAnnotationHighlightedTextManagement(string subSiteCode, IDocumentAnnotationHighlightedTextRepository documentAnnotationHighlightedTextRepository)
        {
            _documentAnnotationHighlightedTextRepository = documentAnnotationHighlightedTextRepository;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Deletes the specified user identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="sourceId">The source identifier.</param>
        /// <param name="annotationId">The annotation identifier.</param>
        public void Delete(int userId, int sourceId, string annotationId)
        {
            if (userId > 0 && sourceId > 0 && !string.IsNullOrWhiteSpace(annotationId))
            {
                _documentAnnotationHighlightedTextRepository.Delete(userId, sourceId, annotationId);
            }
        }

        /// <summary>
        /// Saves the specified request.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns true if saved; false otherwise.
        /// </returns>
        public bool Save(DocumentAnnotationHighlightedTextRequest request)
        {
            if (request != null && request.SourceId > 0 && request.UserId > 0 && !string.IsNullOrWhiteSpace(request.AnnotationId) && !string.IsNullOrWhiteSpace(request.HighlightedText))
            {
                var documentAnnotationHighlightedTextRequest = Mapper.Map<DocumentAnnotationHighlightedTextRequest, DocumentAnnotationHighlightedText>(request);
                return _documentAnnotationHighlightedTextRepository.Save(documentAnnotationHighlightedTextRequest);
            }
            return false;
        }

        #endregion
    }
}
