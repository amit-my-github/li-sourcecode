using LI.Model.BusinessModel.Search.SourceSearch;

namespace LI.BusinessLayer.Search.Source
{
    /// <summary>
    /// Interface for the source preview provider.
    /// </summary>
    public interface ISourcePreviewProvider : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Gets the preview details.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns Source preview details.
        /// </returns>
        SourcePreviewResponse GetPreviewDetails(SourcePreviewRequest request);
        
        #endregion
    }
}
