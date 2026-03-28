using LI.Model.BusinessModel.Documents;

namespace LI.BusinessLayer.Document
{
    /// <summary>
    /// Interface for the preview provider.
    /// </summary>
    public interface IPreviewProvider : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Gets the preview.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns preview data
        /// </returns>
        PreviewResponse GetPreview(PreviewRequest request);

        #endregion
    }
}
