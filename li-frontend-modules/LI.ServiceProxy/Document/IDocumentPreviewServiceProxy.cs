using LI.Model.BusinessModel.Documents;

namespace LI.ServiceProxy.Document
{
    /// <summary>
    /// Interface for the document preview service proxy.
    /// </summary>
    public interface IDocumentPreviewServiceProxy : IServiceProxyBase
    {
        #region Methods

        /// <summary>
        /// Gets the preview.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns Preview response
        /// </returns>
        PreviewResponse GetPreview(PreviewRequest request);

        #endregion
    }
}
