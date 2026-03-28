using LI.Model.BusinessModel.Documents;

namespace LI.BusinessLayer.Document
{
    /// <summary>
    /// Interface for the document view logger.
    /// </summary>
    public interface IDocumentViewLogger : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Documents the view log usage.
        /// </summary>
        /// <param name="request">The request.</param>
        void DocumentViewLogUsage(DocumentViewLoggerRequest request);

        #endregion
    }
}
