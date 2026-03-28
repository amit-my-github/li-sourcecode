using LI.BusinessLayer.Search.Data;
using LI.BusinessLayer.Search.Navigation;
using LI.Model.BusinessModel.Search.Navigation;
using LI.Model.BusinessModel.SearchV2;
using LI.SolrClient.Results;
using System.Collections.Generic;

namespace LI.BusinessLayer.Search.SpecialFeature
{
    /// <summary>
    /// Special feature search helper interface.
    /// </summary>
    public interface ISpecialFeatureSearchHelper : IBusinessBase
    {
        #region Method

        /// <summary>
        /// Gets the special feature search data.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="preventMetadata">if set to <c>true</c> prevent metadata.</param>
        /// <returns>
        /// Returns special feature search data and set new filters.
        /// </returns>
        SpecialFeatureSearchData GetSpecialFeatureSearchData(SearchRequest request, int companyId, bool preventMetadata);
        
        /// <summary>
        /// Gets the navigation.
        /// </summary>
        /// <param name="specialFeatureSearchData">The special feature search data.</param>
        /// <param name="navigationGroups">The navigation groups.</param>
        /// <returns></returns>
        ICollection<NavigationGroup> GetNavigation(SpecialFeatureSearchData specialFeatureSearchData, ICollection<NavigationGroup> navigationGroups);

        /// <summary>
        /// Parses the navigation.
        /// </summary>
        /// <param name="result">The result.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>Returns navigation parse result</returns>
        NavigationParseResult ParseNavigation(SolrResult result, int? userId);

        #endregion
    }
}