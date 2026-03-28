using LI.Model.BusinessModel.Library;
using System.Collections.Generic;

namespace LI.BusinessLayer.Library
{
    /// <summary>
    /// Interface for the library catalog provider.
    /// </summary>
    /// <seealso cref="IBusinessBase" />
    public interface ILibraryCatalogProvider : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Gets the document catalog cover image.
        /// </summary>
        /// <param name="catalogId">The catalog id identifier.</param>
        /// <returns>Return the cover image</returns>
        string GetCatalogDocumentCoverImage(long catalogId);

        /// <summary>
        /// Gets the library catalog.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns Library catalog detail
        /// </returns>
        LibraryCatalogDetail GetLibraryCatalog(long id, int companyId);

        /// <summary>
        /// Gets the library catalog.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>Returns Library catalog detail</returns>
        LibraryCatalogDetail GetLibraryCatalog(LibraryCatalogExistingRequest request);

        /// <summary>
        /// Gets the library catalog cover details.
        /// </summary>
        /// <param name="documentId">The document identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns Library catalog cover details.
        /// </returns>
        LibraryCatalogDetail GetLibraryCatalogCoverDetail(string documentId, int? companyId);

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
        /// Gets the catalog information.
        /// </summary>
        /// <param name="catalogId">The catalog identifier.</param>
        /// <returns>
        /// Returns catalog information
        /// </returns>
        ICollection<LibraryCatalogInformation> GetCatalogInformation(long catalogId);

        /// <summary>
        /// Gets the library catalog ids associated with document ids.
        /// </summary>
        /// <param name="documentIds">The document ids.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns dictionary of documentId and associated catalog id.
        /// </returns>
        IDictionary<string, long> GetDocumentAssociatedCatalogIds(ICollection<string> documentIds, int companyId);

        /// <summary>
        /// Gets the cover image files name by document ids.
        /// </summary>
        /// <param name="deleteCatalogsRequest">The delete catalogs request.</param>
        /// <returns>
        /// Returns cover image files name by document ids.
        /// </returns>
        ICollection<string> GetCoverImageFilesNameByDocumentIds(DeleteCatalogsRequest deleteCatalogsRequest);

        /// <summary>
        /// Libraries the catalog book availability.
        /// </summary>
        /// <param name="libraryCatalogId">The library catalog identifier.</param>
        /// <returns>Return status</returns>
        string LibraryCatalogBookAvailabilityStatus(long libraryCatalogId);

        /// <summary>
        /// Gets the library catalog details.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns library catalog details.
        /// </returns>
        ICollection<LibraryCatalogExportItem> GetLibraryCatalogDetails(LibraryCatalogExportRequest requestData);

        /// <summary>
        /// Gets the is allow to automatic generate book code.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Return Is allow to auto generate book code value
        /// </returns>
        bool GetIsAllowToAutoGenerateBookCode(int userId);

        /// <summary>
        /// Gets the library catalog document identifiers.
        /// </summary>
        /// <param name="bookCode">The book code.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>Return library catalog document identifiers</returns>
        ICollection<string> GetLibraryCatalogDocumentIds(string bookCode, int companyId);

        #endregion

    }
}
