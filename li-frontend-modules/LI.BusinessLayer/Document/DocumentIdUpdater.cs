using LI.Data.Repository.Document;

namespace LI.BusinessLayer.Document
{
    /// <summary>
    /// Document identifier updater class
    /// </summary>
    /// <seealso cref="IDocumentIdUpdater" />
    public class DocumentIdUpdater : BusinessBase, IDocumentIdUpdater
    {
        #region Member variables

        /// <summary>
        /// The document unit of work
        /// </summary>
        private readonly IDocumentUnitOfWork _documentUnitOfWork;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="DocumentIdUpdater"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="documentUnitOfWork">The document unit of work.</param>
        public DocumentIdUpdater(string subSiteCode, IDocumentUnitOfWork documentUnitOfWork)
        {
            _documentUnitOfWork = documentUnitOfWork;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Updates the document id.
        /// </summary>
        /// <param name="oldDocumentId">The old document identifier.</param>
        /// <param name="newDocumentId">The new document identifier.</param>
        public void UpdateDocumentId(string oldDocumentId, string newDocumentId)
        {
            _documentUnitOfWork.DossierDocRepository.UpdateDocumentId(oldDocumentId, newDocumentId);
            _documentUnitOfWork.DossierNoteRepository.UpdateDocumentId(oldDocumentId, newDocumentId);
            _documentUnitOfWork.LibraryCatalogRepository.UpdateDocumentId(oldDocumentId, newDocumentId);
            _documentUnitOfWork.InternalContentRepository.UpdateDocumentId(oldDocumentId, newDocumentId);
        }

        #endregion
    }
}
