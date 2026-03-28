using LI.Model.BusinessModel.Content;
using LI.Model.BusinessModel.Source;

namespace LI.BusinessLayer.Source
{
    /// <summary>
    /// Interface for the thumbnail provider.
    /// </summary>
    public interface IThumbnailProvider : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Gets the source thumbnail image.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns source thumbnail images
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "isbn")]
        DocumentContent GetSourceThumbnail(SourceThumbnailRequest request);

        #endregion
    }
}
