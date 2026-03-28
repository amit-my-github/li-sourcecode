using LI.Model.BusinessModel.Documents;
using LI.Model.BusinessModel.Search.SpecialFeature;
using LI.Model.BusinessModel.SearchV2;
using System.Collections.Generic;
using ParliamentSummaryRequest = LI.Model.BusinessModel.Search.SpecialFeature.ParliamentSummaryRequest;

namespace LI.ServiceProxy.Search
{
    /// <summary>
    /// Special feature search service proxy.
    /// </summary>
    public interface ISpecialFeatureSearchServiceProxy : IServiceProxyBase
    {
        #region Member variables

        /// <summary>
        /// Gets the document URL.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>Returns url.</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1055:UriReturnValuesShouldNotBeStrings")]
        string GetUrl(SpecialFeatureDataRequest requestData);

        /// <summary>
        /// Executes the specified request.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns></returns>
        SearchResponse Execute(SearchRequest request);

        /// <summary>
        /// Gets the law browser special features.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>Returns special feature links of law browser document.</returns>
        LawBrowserSpecialFeatureResponse GetLawBrowserSpecialFeatures(LawBrowserSpecialFeatureRequest requestData);

        /// <summary>
        /// Gets the parliament summary.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns autocomplete suggestions
        /// </returns>
        ParliamentSummaryResponse GetParliamentSummary(ParliamentSummaryRequest requestData);

        /// <summary>
        /// Gets the special features.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns></returns>
        ICollection<DocumentSpecialFeature> GetSpecialFeatures(SpecialFeatureOptionRequest request);

        /// <summary>
        /// Gets the law conversion table.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns Law conversion response
        /// </returns>
        LawConversionResponse GetLawConversionTable(LawConversionRequest request);

        #endregion
    }
}