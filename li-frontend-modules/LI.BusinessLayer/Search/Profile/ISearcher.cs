using LI.Model.BusinessModel.SearchV2.Profile;
using LI.SolrClient.Results;

namespace LI.BusinessLayer.Search.Profile
{
    /// <summary>
    /// Interface for the profile searcher.
    /// </summary>
    public interface ISearcher : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Searches the specified request.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns search result
        /// </returns>
        SolrResult Search(ProfileRequest request);

        #endregion
    }
}
