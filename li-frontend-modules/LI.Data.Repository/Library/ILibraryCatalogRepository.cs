using LI.Data.Entity;
using LI.Data.Entity.DTO;
using System.Collections.Generic;
using System.Data;

namespace LI.Data.Repository.Library
{
    /// <summary>
    /// Interface for the library catalog repository.
    /// </summary>
    public interface ILibraryCatalogRepository
    {

        #region Properties

        /// <summary>
        /// Gets or sets the connection string.
        /// </summary>
        /// <value>
        /// The connection string.
        /// </value>
        string ConnectionString { get; set; }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the library catalog by document identifier.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>Return the catalog details</returns>
        LibraryCatalogDTO GetLibraryCatalogByDocumentId(string id, int companyId);

        /// <summary>
        /// Gets the document catalog cover image by document identifier.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>Return the file name</returns>
        string GetCatalogDocumentCoverImageByCatalogId(long id);

        /// <summary>
        /// Gets the library catalog.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns Library catalog
        /// </returns>
        LibraryCatalogDTO GetLibraryCatalog(long id, int companyId);

        /// <summary>
        /// Gets the library catalog identifier.
        /// </summary>
        /// <param name="title">The title.</param>
        /// <param name="isbn">The isbn.</param>
        /// <param name="publisher">The publisher.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="bibisCode">The bibis code.</param>
        /// <returns>
        /// Returns library catalog Id
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "isbn")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "bibis")]
        LibraryCatalogDTO GetLibraryCatalog(string title, string isbn, string publisher, int companyId, string bibisCode);

        /// <summary>
        /// Gets the library catalog cover detail.
        /// </summary>
        /// <param name="documentId">The document identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns the library catalog detail.
        /// </returns>
        LibraryCatalogDTO GetLibraryCatalogCoverDetail(string documentId, int? companyId);

        /// <summary>
        /// Adds the specified library catalog.
        /// </summary>
        /// <param name="libraryCatalog">The library catalog.</param>
        /// <returns>Returns catalog id</returns>
        long? Add(LibraryCatalog libraryCatalog);

        /// <summary>
        /// Updates the specified library catalog.
        /// </summary>
        /// <param name="libraryCatalog">The library catalog.</param>
        /// <returns>Returns true if success; otherwise false.</returns>
        bool Update(LibraryCatalog libraryCatalog);

        /// <summary>
        /// Updates the cover image.
        /// </summary>
        /// <param name="libraryCatalog">The library catalog.</param>
        void UpdateCoverImage(LibraryCatalog libraryCatalog);

        /// <summary>
        /// Updates the upload status.
        /// </summary>
        /// <param name="libraryCatalog">The library catalog.</param>
        void UpdateUploadStatus(LibraryCatalog libraryCatalog);

        /// <summary>
        /// Determines whether the specified identifier is accessible.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        ///   <c>true</c> if the specified identifier is accessible; otherwise, <c>false</c>.
        /// </returns>
        bool IsAccessible(long id, int companyId);

        /// <summary>
        /// Deletes the by company ids.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        void DeleteByCompanyIds(ICollection<int> companyIds);

        /// <summary>
        /// Gets the library catalog ids associated with document ids.
        /// </summary>
        /// <param name="documentIds">The document ids.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns dictionary of documentId and associated catalog id.
        /// </returns>
        IDictionary<string, long> GetLibraryCatalogIds(ICollection<string> documentIds, int companyId);

        /// <summary>
        /// Gets the library catalog ids.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns the library catalog ids.
        /// </returns>
        ICollection<long> GetLibraryCatalogIds(int companyId);

        /// <summary>
        /// Deletes the library catalog by document identifier.
        /// </summary>
        /// <param name="documentId">The document identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        void DeleteByDocumentId(string documentId, int companyId);

        /// <summary>
        /// Gets the cover image files name by document ids.
        /// </summary>
        /// <param name="documentIds">The document ids.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns cover image files name by document ids.
        /// </returns>
        ICollection<string> GetCoverImageFilesNameByDocumentIds(ICollection<string> documentIds, int companyId);

        /// <summary>
        /// Gets the check in document ids.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="excludeDepotCatalogMaterial">if set to True when exclude depot catalog material.</param>
        /// <returns>
        /// Return the checkIn document ids
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        ICollection<string> GetCheckInDocumentIds(int companyId, bool excludeDepotCatalogMaterial);

        /// <summary>
        /// Gets the checkout book document ids.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="excludeDepotCatalogMaterial">if set to True when exclude depot catalog material.</param>
        /// <returns>
        /// Return the available document ids
        /// </returns>
        DataSet GetCheckoutDocumentIds(int companyId, bool excludeDepotCatalogMaterial);

        /// <summary>
        /// Gets the library catalogs ids.
        /// </summary>
        /// <param name="catalogId">The catalog identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>Return catalog Id</returns>
        ICollection<long> GetLibraryCatalogsIds(long catalogId, int companyId);

        /// <summary>
        /// Updates the document id.
        /// </summary>
        /// <param name="oldDocumentId">The old document identifier.</param>
        /// <param name="newDocumentId">The new document identifier.</param>
        void UpdateDocumentId(string oldDocumentId, string newDocumentId);

        /// <summary>
        /// Gets the library catalog details.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="documentIds">The document ids.</param>
        /// <returns>
        /// Returns the library catalog details.
        /// </returns>
        ICollection<LibraryCatalogDTO> GetLibraryCatalogDetails(int companyId, ICollection<string> documentIds);

        /// <summary>
        /// Gets the homepage catalog details.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="documentIds">The document ids.</param>
        /// <returns>
        /// Returns collection of homepage catalog.
        /// </returns>
        ICollection<LibraryCatalogDTO> GetHomepageCatalogDetails(int companyId, ICollection<string> documentIds);

        /// <summary>
        /// Removes the file.
        /// </summary>
        /// <param name="libraryCatalog">The library catalog.</param>
        void RemoveFile(LibraryCatalog libraryCatalog);

        /// <summary>
        /// Gets the library catalog details by document identifier.
        /// </summary>
        /// <param name="documentId">The document identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns the library catalog details.
        /// </returns>
        LibraryCatalogDTO GetLibraryCatalogDetailsByDocumentId(string documentId, int companyId);

        /// <summary>
        /// Updates the library catalog document identifier.
        /// </summary>
        /// <param name="catalogId">The catalog identifier.</param>
        /// <param name="documentId">The document identifier.</param>
        void UpdateLibraryCatalogDocumentId(long catalogId, string documentId);

        /// <summary>
        /// Deletes the unprocessed catalog documents.
        /// </summary>
        /// <param name="catalogIds">The catalog ids.</param>
        void DeleteUnprocessedCatalogDocuments(ICollection<long> catalogIds);

        /// <summary>
        /// Gets the company ids for unprocessed catalogs.
        /// </summary>
        /// <returns>
        /// Returns the company ids for unprocessed catalogs.
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        ICollection<int> GetCompanyIdsForUnprocessedCatalogs();

        /// <summary>
        /// Gets the catalog ids for unprocessed catalogs.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns the catalog ids for unprocessed catalogs
        /// </returns>
        ICollection<long> GetCatalogIdsForUnprocessedCatalogs(int companyId);

        #endregion
    }
}
