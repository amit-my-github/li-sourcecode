using LI.Model.BusinessModel.Documents;
using LI.Model.BusinessModel.Search.SpecialFeature;
using LI.Model.BusinessModel.SearchV2;
using System.Collections.Generic;

namespace LI.ServiceProxy.Search
{
    /// <summary>
    /// Special feature search service proxy class.
    /// </summary>
    /// <seealso cref="ISpecialFeatureSearchServiceProxy" />
    public class SpecialFeatureSearchServiceProxy : ServiceProxyBase, ISpecialFeatureSearchServiceProxy
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="SpecialFeatureSearchServiceProxy"/> class.
        /// </summary>
        /// <param name="siteCode">The site code.</param>
        public SpecialFeatureSearchServiceProxy(string siteCode)
        {
            ServiceUrlPrefix = "api/Search/SpecialFeatureSearch/";
            SubSiteCode = siteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the document URL.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>Returns Url.</returns>
        public string GetUrl(SpecialFeatureDataRequest requestData)
        {
            return MakeRequest<string, SpecialFeatureDataRequest>("GetUrl", ServiceRequestType.Post, requestData);
        }

        /// <summary>
        /// Executes the specified request.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns search response
        /// </returns>
        public SearchResponse Execute(SearchRequest request)
        {
            return MakeRequest<SearchResponse, SearchRequest>("Execute", ServiceRequestType.Post, request);
        }

        /// <summary>
        /// Gets the law browser special features.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>Returns special feature links of law browser document.</returns>
        public LawBrowserSpecialFeatureResponse GetLawBrowserSpecialFeatures(LawBrowserSpecialFeatureRequest requestData)
        {
            return MakeRequest<LawBrowserSpecialFeatureResponse, LawBrowserSpecialFeatureRequest>("GetSpecialFeaturesForLawBrowser", ServiceRequestType.Post, requestData);
        }

        /// <summary>
        /// Gets the parliament summary.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns autocomplete suggestions
        /// </returns>
        public ParliamentSummaryResponse GetParliamentSummary(ParliamentSummaryRequest requestData)
        {
            return MakeRequest<ParliamentSummaryResponse, ParliamentSummaryRequest>("GetParliamentSummary", ServiceRequestType.Post, requestData);
        }

        /// <summary>
        /// Gets the special features.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>Returns special features of documents.</returns>
        public ICollection<DocumentSpecialFeature> GetSpecialFeatures(SpecialFeatureOptionRequest request)
        {
            return MakeRequest<ICollection<DocumentSpecialFeature>, SpecialFeatureOptionRequest>("GetSpecialFeatures", ServiceRequestType.Post, request);
        }

        /// <summary>
        /// Gets the law conversion table.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns Law conversion response
        /// </returns>
        public LawConversionResponse GetLawConversionTable(LawConversionRequest request)
        {
            return MakeRequest<LawConversionResponse, LawConversionRequest>("GetLawConversionTable", ServiceRequestType.Post, request);
        }

        #endregion
    }
}
