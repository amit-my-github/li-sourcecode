using LI.Model.BusinessModel.Search.SourceSearch;

namespace LI.BusinessLayer.Search.Source
{
    /// <summary>
    /// Interface for the source URL provider.
    /// </summary>
    public interface ISourceUrlProvider : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Gets the source URL.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns Source URL response
        /// </returns>
        SourceUrlResponse GetSourceUrl(SourceUrlRequest request);

        #endregion
    }
}
