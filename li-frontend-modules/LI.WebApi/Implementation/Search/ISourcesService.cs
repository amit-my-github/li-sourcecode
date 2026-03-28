using LI.WebApi.Models.Version1.Search.Source;

namespace LI.WebApi.Implementation.Search
{
    /// <summary>
    /// Interface for the sources service.
    /// </summary>
    public interface ISourcesService : IImplementationBase
    {
        #region Methods

        /// <summary>
        /// Gets the sources.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns Source list response
        /// </returns>
        SourceListResponse GetSources(SourceListRequest request);

        /// <summary>
        /// Gets the source detail.
        /// </summary>
        /// <param name="source">The source.</param>
        /// <returns>
        /// Returns Source preview response
        /// </returns>
        SourcePreviewResponse GetSource(string source);

        #endregion
    }
}
