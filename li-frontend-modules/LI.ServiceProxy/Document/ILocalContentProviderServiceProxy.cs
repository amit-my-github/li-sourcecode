using LI.Model.BusinessModel.Content;

namespace LI.ServiceProxy.Document
{
    /// <summary>
    /// Interface for local content provider service proxy.
    /// </summary>
    public interface ILocalContentProviderServiceProxy : IServiceProxyBase
    {
        #region Methods

        /// <summary>
        /// Gets the content.
        /// </summary>
        /// <param name="documentId">The document identifier.</param>
        /// <returns>Returns document content</returns>
        DocumentContent GetContent(string documentId);

        /// <summary>
        /// Gets the thumbnail image.
        /// </summary>
        /// <param name="documentId">The document identifier.</param>
        /// <param name="isbn">The isbn.</param>
        /// <returns>
        /// Returns Document content
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "isbn")]
        DocumentContent GetThumbnailImage(string documentId,string isbn);

        #endregion
    }
}
