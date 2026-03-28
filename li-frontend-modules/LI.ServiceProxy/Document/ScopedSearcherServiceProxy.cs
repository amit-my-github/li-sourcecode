using LI.Model.BusinessModel.Documents;
using System.Collections.Generic;
using System.Globalization;

namespace LI.ServiceProxy.Document
{
    /// <summary>
    /// Scoped searcher service proxy class
    /// </summary>
    public class ScopedSearcherServiceProxy : ServiceProxyBase, IScopedSearcherServiceProxy
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the ScopedSearcherServiceProxy class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        public ScopedSearcherServiceProxy(string subSiteCode)
        {
            ServiceUrlPrefix = "api/Document/ScopedSearcher/";
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Executes the specified scoped searcher request.
        /// </summary>
        /// <param name="scopedSearchRequest">The scoped search request.</param>
        /// <returns>
        /// Returns search result.
        /// </returns>
        public ICollection<ScopedSearcherResult> Execute(ScopedSearcherRequest scopedSearchRequest)
        {
            return MakeRequest<ICollection<ScopedSearcherResult>, ScopedSearcherRequest>("Execute", ServiceRequestType.Post, scopedSearchRequest);
        }

        /// <summary>
        /// Gets the highlight terms.
        /// </summary>
        /// <param name="scopedSearchRequest">The scoped search request.</param>
        /// <returns>
        /// Returns the highlight terms.
        /// </returns>
        public ICollection<string> GetHighlightTerms(ScopedSearcherRequest scopedSearchRequest)
        {
            return MakeRequest<ICollection<string>, ScopedSearcherRequest>("GetHighlightTerms", ServiceRequestType.Post, scopedSearchRequest);
        }

        /// <summary>
        /// Gets the reference documents.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns reference documents
        /// </returns>
        public ICollection<ReferenceSearchDocument> GetReferenceDocuments(ReferenceSearchRequest request)
        {
            return MakeRequest<ICollection<ReferenceSearchDocument>, ReferenceSearchRequest>("GetReferenceDocuments", ServiceRequestType.Post, request);
        }

        /// <summary>
        /// Gets the document search fc.
        /// </summary>
        /// <param name="documentId">The document identifier.</param>
        /// <returns>Solr document Search2Fc value</returns>
        public string GetDocumentSearchFcFilter(string documentId)
        {
            var queryParam = new Dictionary<string, string>
                {
                    {"documentId", documentId.ToString(CultureInfo.InvariantCulture)}
                };
            return GetRequest<string>("GetDocumentSearchFcFilter", queryParam);
        }

        #endregion
    }
}
