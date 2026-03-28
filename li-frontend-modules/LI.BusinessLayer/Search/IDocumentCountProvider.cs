using LI.Model.BusinessModel.Search;

namespace LI.BusinessLayer.Search
{

    /// <summary>
    /// Interface for the document count provider.
    /// </summary>
    public interface IDocumentCountProvider : IBusinessBase
    {

        #region Methods

        /// <summary>
        /// Gets the count by sources for homepage.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns document counts
        /// </returns>
        int GetCountBySourcesForHomepage(SourceListCountRequest request);

        #endregion

    }
}
