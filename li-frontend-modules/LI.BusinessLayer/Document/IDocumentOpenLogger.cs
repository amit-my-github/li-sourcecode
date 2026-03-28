using LI.Model.BusinessModel.Documents;

namespace LI.BusinessLayer.Document
{
    /// <summary>
    /// Interface for document open logger.
    /// </summary>
    /// <seealso cref="IBusinessBase" />
    public interface IDocumentOpenLogger : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Logs the request.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="documentData">The document data.</param>
        void LogRequest(LogRequest request, DocumentData documentData);

        #endregion
    }
}