using LI.Model.BusinessModel.Content;
using LI.Model.BusinessModel.Source;

namespace LI.ServiceProxy.Source
{
    /// <summary>
    /// Interface for Thumbnail Provider Service Proxy.
    /// </summary>
    public interface IThumbnailProviderServiceProxy : IServiceProxyBase
    {
        #region Methods

        /// <summary>
        /// Gets the source thumbnail.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>Returns sources thumbnails</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "isbn")]
        DocumentContent GetSourceThumbnail(SourceThumbnailRequest request);

        #endregion
    }
}
