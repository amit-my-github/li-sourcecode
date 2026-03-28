using LI.WebApi.Models.Version1.Search;

namespace LI.WebApi.Implementation.Search
{
    /// <summary>
    /// Interface for the search service.
    /// </summary>
    public interface ISearchService : IImplementationBase
    {
        #region Methods
        
        /// <summary>
        /// Executes the search
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>Returns Search response</returns>
        SearchResponse ExecuteSearch(SearchRequest request);

        /// <summary>
        /// Creates the request.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>Returns Search request.</returns>
        Model.BusinessModel.SearchV2.SearchRequest CreateRequest(SearchRequest request);

        /// <summary>
        /// Creates the response.
        /// </summary>
        /// <param name="serviceResponse">The service response.</param>
        /// <param name="searchText">The search text.</param>
        /// <param name="includeSpecialFeatures">if set to <c>true</c> include special features.</param>
        /// <returns>
        /// Returns Search response
        /// </returns>
        SearchResponse CreateResponse(Model.BusinessModel.SearchV2.SearchResponse serviceResponse, string searchText, bool includeSpecialFeatures);
        
        #endregion
    }
}