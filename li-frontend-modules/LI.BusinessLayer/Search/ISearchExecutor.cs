using LI.Model.BusinessModel.SearchV2;

namespace LI.BusinessLayer.Search
{
    /// <summary>
    /// Interface for the search executor.
    /// </summary>
    public interface ISearchExecutor : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Executes the specified request.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>Returns result of search</returns>
        SearchResponse Execute(SearchRequest request);

        #endregion
    }
}
