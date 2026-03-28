using LI.Model.BusinessModel.Documents;

namespace LI.ServiceProxy.Document
{
    /// <summary>
    /// Interface for document option service proxy
    /// </summary>
    public interface IDocumentOptionServiceProxy : IServiceProxyBase
    {
        #region Methods

        /// <summary>
        /// Gets the document option.
        /// </summary>
        /// <param name="documentOptionRequest">The document option request.</param>
        /// <returns>Returns the  documents option response</returns>
        DocumentOptionResponse GetDocumentOption(DocumentOptionRequest documentOptionRequest);

        #endregion
    }
}
