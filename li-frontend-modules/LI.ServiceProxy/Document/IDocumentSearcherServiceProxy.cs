using LI.Model.BusinessModel.Documents;

namespace LI.ServiceProxy.Document
{
    /// <summary>
    /// Interface for the document searcher service proxy.
    /// </summary>
    /// <seealso cref="IServiceProxyBase" />
    public interface IDocumentSearcherServiceProxy : IServiceProxyBase
    {
        #region Methods

        /// <summary>
        /// Gets the content of the modified.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>Return modified content response</returns>
        ModifiedContentResponse GetModifiedContent(ModifiedContentRequest request);

        /// <summary>
        /// Gets the content of the deleted.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Return deleted content response
        /// </returns>
        DeletedContentResponse GetDeletedContent(DeletedContentRequest request);

        #endregion
    }
}