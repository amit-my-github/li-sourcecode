using LI.Model.BusinessModel.Documents;
using System.Collections.Generic;

namespace LI.ServiceProxy.Document
{
    /// <summary>
    /// Interface for the document information service proxy.
    /// </summary>
    public interface IDocumentInformationServiceProxy : IServiceProxyBase
    {
        #region Methods

        /// <summary>
        /// Gets the law detail.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns Law detail 
        /// </returns>
        LawDetailResponse GetLawDetail(LawDetailRequest request);

        /// <summary>
        /// Gets the document by identifier.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>
        /// Returns Document
        /// </returns>
        DocumentResponse GetDocumentById(string id);

        /// <summary>
        /// Gets the document metadata.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns Document metadata
        /// </returns>
        DocumentMetadata GetDocumentMetadata(DocumentMetadataRequest request);

        /// <summary>
        /// Gets the document identifier by search number.
        /// </summary>
        /// <param name="searchNumber">The search number.</param>
        /// <returns>
        /// Returns the document id
        /// </returns>
        string GetDocumentIdBySearchNumber(string searchNumber);

        /// <summary>
        /// Gets the document chapter detail by source.
        /// </summary>
        /// <param name="source">The source.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>Returns document chapter details</returns>
        ICollection<DocumentChapterDetail> GetDocumentChapterDetailBySource(string source, int userId);

        /// <summary>
        /// Gets the document by source.
        /// </summary>
        /// <param name="source">The source.</param>
        /// <returns>
        /// Returns Document response
        /// </returns>
        DocumentResponse GetDocumentBySource(string source);


        /// <summary>
        /// Determines whether an ecli number exist in solr document.
        /// </summary>
        /// <param name="searchText">The search text.</param>
        /// <returns>
        ///   <c>true</c> if an ecli number exist in solr document; otherwise, <c>false</c>.
        /// </returns>
        bool IsEcliNumberExist(string searchText);

        #endregion
    }
}