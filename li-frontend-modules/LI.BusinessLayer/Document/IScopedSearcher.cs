using LI.Model.BusinessModel.Documents;
using System.Collections.Generic;

namespace LI.BusinessLayer.Document
{
    /// <summary>
    /// Interface for the scoped searcher.
    /// </summary>
    public interface IScopedSearcher : IBusinessBase
    {
        /// <summary>
        /// Executes the specified scoped search request.
        /// </summary>
        /// <param name="scopedSearcherRequest">The scoped searcher request.</param>
        /// <returns>
        /// Returns result of search.
        /// </returns>
        ICollection<ScopedSearcherResult> Execute(ScopedSearcherRequest scopedSearcherRequest);

        /// <summary>
        /// Gets the reference documents.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns reference documents
        /// </returns>
        ICollection<ReferenceSearchDocument> GetReferenceDocuments(ReferenceSearchRequest request);

        /// <summary>
        /// Gets the Solr document Search2Fc filter.
        /// </summary>
        /// <param name="documentId">The document identifier.</param>
        /// <returns>Solr document Search2Fc filter</returns>
        string GetDocumentSearchFcFilter(string documentId);

    }
}
