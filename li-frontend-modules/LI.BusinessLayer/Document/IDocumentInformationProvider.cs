using LI.Model.BusinessModel.Documents;
using System.Collections.Generic;

namespace LI.BusinessLayer.Document
{
    /// <summary>
    /// Interface for the document information provider.
    /// </summary>
    public interface IDocumentInformationProvider : IBusinessBase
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
        /// Gets the document identifier by URL.
        /// </summary>
        /// <param name="url">The URL.</param>
        /// <returns>Returns the document id</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1055:UriReturnValuesShouldNotBeStrings")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1054:UriParametersShouldNotBeStrings", MessageId = "0#")]
        string GetDocumentIdByUrl(string url);

        /// <summary>
        /// Gets the document by identifier.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>
        /// Returns Document
        /// </returns>
        DocumentResponse GetDocumentById(string id);

        /// <summary>
        /// Gets the document data.
        /// </summary>
        /// <param name="url">The URL.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns Document data response
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1054:UriParametersShouldNotBeStrings", MessageId = "0#")]
        DocumentResponse GetDocumentData(string url, int userId);

        /// <summary>
        /// Gets the document identifier by source.
        /// </summary>
        /// <param name="source">The source.</param>
        /// <returns>
        /// Returns the document id.
        /// </returns>
        string GetDocumentIdBySource(string source);

        /// <summary>
        /// Gets the document URL by identifier.
        /// </summary>
        /// <param name="documentId">The document identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns document url.
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1055:UriReturnValuesShouldNotBeStrings")]
        string GetDocumentUrlById(string documentId, int userId);

        /// <summary>
        /// Gets the document URL by identifier.
        /// </summary>
        /// <param name="documentId">The document identifier.</param>
        /// <param name="url">The URL.</param>
        /// <returns>
        /// Returns document url.
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1054:UriParametersShouldNotBeStrings", MessageId = "1#")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1055:UriReturnValuesShouldNotBeStrings")]
        string GetDocumentUrlById(string documentId, string url);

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
        /// Gets the source identifier by source.
        /// </summary>
        /// <param name="source">The source.</param>
        /// <returns>
        /// Returns the source id.
        /// </returns>
        int? GetSourceIdBySource(string source);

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

        /// <summary>
        /// Gets the special feature URL.
        /// </summary>
        /// <param name="documentId">The document identifier.</param>
        /// <param name="specialFeatureName">Name of the special feature.</param>
        /// <returns>
        /// Returns special feature URL
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1055:UriReturnValuesShouldNotBeStrings")]
        string GetSpecialFeatureUrl(string documentId, string specialFeatureName);

        #endregion
    }
}
