using LI.Model.BusinessModel.Dossier;
using LI.Model.BusinessModel.SearchV2;
using System.Collections.Generic;
using System.Globalization;

namespace LI.ServiceProxy.Search
{
    /// <summary>
    /// Dossier search service proxy class
    /// </summary>
    public class DossierSearchServiceProxy : ServiceProxyBase, IDossierSearchServiceProxy
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="TextSearchServiceProxy"/> class.
        /// </summary>
        /// <param name="siteCode">The site code.</param>
        public DossierSearchServiceProxy(string siteCode)
        {
            ServiceUrlPrefix = "api/Search/DossierSearch/";
            SubSiteCode = siteCode;
        }

        #endregion

        #region Methods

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
        /// Gets the pending documents.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>Returns pending documents of dossier</returns>
        public ICollection<Model.BusinessModel.SearchV2.Document> GetPendingDocuments(long dossierId, int userId)
        {
            var queryParam = new Dictionary<string, string>
                {
                    {"dossierId", dossierId.ToString(CultureInfo.InvariantCulture)},
                    {"userId", userId.ToString(CultureInfo.InvariantCulture)}
                };
            return GetRequest<ICollection<Model.BusinessModel.SearchV2.Document>>("GetPendingDocuments", queryParam);
        }

        /// <summary>
        /// Gets the sub dossier document count.
        /// </summary>
        /// <param name="searchRequest">The search request.</param>
        /// <returns>
        /// Returns sub dossier document count response.
        /// </returns>
        public SubDossierDocumentCountResponse GetSubDossierDocumentCount(SearchRequest searchRequest)
        {
            return MakeRequest<SubDossierDocumentCountResponse, SearchRequest>("GetSubDossierDocumentCount", ServiceRequestType.Post, searchRequest);
        }

        #endregion
    }
}
