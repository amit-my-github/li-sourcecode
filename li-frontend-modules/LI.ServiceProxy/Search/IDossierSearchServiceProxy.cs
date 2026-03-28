using LI.Model.BusinessModel.Dossier;
using LI.Model.BusinessModel.SearchV2;
using System.Collections.Generic;

namespace LI.ServiceProxy.Search
{
    /// <summary>
    /// Interface for dossier search service proxy.
    /// </summary>
    public interface IDossierSearchServiceProxy : IServiceProxyBase
    {
        #region Methods

        /// <summary>
        /// Executes the specified request.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>Returns search response</returns>
        SearchResponse Execute(SearchRequest request);

        /// <summary>
        /// Gets the pending documents.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>Returns pending documents of dossier</returns>
        ICollection<Model.BusinessModel.SearchV2.Document> GetPendingDocuments(long dossierId, int userId);

        /// <summary>
        /// Gets the sub dossier document count.
        /// </summary>
        /// <param name="searchRequest">The search request.</param>
        /// <returns>
        /// Returns sub dossier document count response.
        /// </returns>
        SubDossierDocumentCountResponse GetSubDossierDocumentCount(SearchRequest searchRequest);

        #endregion
    }
}
