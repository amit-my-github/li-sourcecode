using LI.Model.BusinessModel.Documents;
using System.Collections.Generic;

namespace LI.ServiceProxy.Document
{
    /// <summary>
    /// Interface for the scoped searcher service proxy.
    /// </summary>
    public interface IScopedSearcherServiceProxy : IServiceProxyBase
    {
        #region Methods

        /// <summary>
        /// Executes the specified scoped search request.
        /// </summary>
        /// <param name="scopedSearchRequest">The scoped search request.</param>
        /// <returns>
        /// Returns search result.
        /// </returns>
        ICollection<ScopedSearcherResult> Execute(ScopedSearcherRequest scopedSearchRequest);

        /// <summary>
        /// Gets the highlight terms.
        /// </summary>
        /// <param name="scopedSearchRequest">The scoped search request.</param>
        /// <returns>
        /// Returns the highlight terms.
        /// </returns>
        ICollection<string> GetHighlightTerms(ScopedSearcherRequest scopedSearchRequest);

        /// <summary>
        /// Gets the reference documents.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns reference documents
        /// </returns>
        ICollection<ReferenceSearchDocument> GetReferenceDocuments(ReferenceSearchRequest request);

        /// <summary>
        /// Gets the document Search2Fc filter.
        /// </summary>
        /// <param name="documentId">The document identifier.</param>
        /// <returns>Solr document Search2Fc filter</returns>
        string GetDocumentSearchFcFilter(string documentId);

        #endregion
    }
}
