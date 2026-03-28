using LI.Model.BusinessModel.Documents;
using LI.Model.BusinessModel.Library;
using LI.Model.BusinessModel.User;
using System.Collections.Generic;

namespace LI.ServiceProxy.Library
{
    /// <summary>
    /// Interface for the library catalog service proxy.
    /// </summary>
    /// <seealso cref="IServiceProxyBase" />
    public interface ILibraryCatalogServiceProxy : IServiceProxyBase
    {
        #region Methods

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
        /// Gets the document catalog details by document identifier.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="userId">The userId identifier.</param>
        /// <returns>Return catalog details</returns>
        LibraryCatalogDocumentResponse GetCatalogDocumentDetailsById(string id, int companyId, int userId);

        /// <summary>
        /// Gets the document catalog cover image.
        /// </summary>
        /// <param name="catalogId">The identifier.</param>
        /// <returns>Return catalog cover image</returns>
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
        /// Saves the specified request.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>Returns operation status with id</returns>
        LibraryCatalogSaveResponse Save(LibraryCatalogSaveRequest request);

        /// <summary>
        /// Removes the cover image.
        /// </summary>
        /// <param name="request">The request.</param>
        void RemoveCoverImage(RemoveCoverImageRequest request);

        /// <summary>
        /// Updates the check in status.
        /// </summary>
        /// <param name="request">The request.</param>
        void UpdateCheckInStatus(LibraryCatalogBorrowRequest request);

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
        /// Saves the library catalog information.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns Library catalog information save response
        /// </returns>
        LibraryCatalogInformationSaveResponse SaveLibraryCatalogInformation(LibraryCatalogInformationSaveRequest request);

        /// <summary>
        /// Validates the catalog document access.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns status of validating catalog document access.
        /// </returns>
        ICollection<string> GetCoverImageFilesNameByDocumentIds(DeleteCatalogsRequest request);

        /// <summary>
        /// Deletes the specified catalogs.
        /// </summary>
        /// <param name="deleteCatalogsRequest">The delete catalogs request.</param>
        /// <returns>
        /// Returns list of document ids
        /// </returns>
        ICollection<string> Delete(DeleteCatalogsRequest deleteCatalogsRequest);

        /// <summary>
        /// Gets the and updated borrow status.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>Update the check in check out status</returns>
        LibraryCatalogBorrowResponse UpdateBorrowStatus(LibraryCatalogBorrowRequest request);

        /// <summary>
        /// Gets the checkout document identifier.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="excludeDepotCatalogMaterial">if set to True when exclude depot catalog material.</param>
        /// <returns>
        /// Return the checkout documents Id
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        ICollection<string> GetCheckoutDocumentIds(int companyId, bool excludeDepotCatalogMaterial);

        /// <summary>
        /// Checks the duplicate book code.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>Return status and duplicate book code</returns>
        LibraryCatalogInformationSaveResponse CheckDuplicateBookCode(LibraryCatalogBookCodeValidationRequest request);

        /// <summary>
        /// Searches the book information.
        /// </summary>
        /// <param name="bookCode">The book code.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns></returns>
        LibraryCatalogSearchInformation SearchBookInformation(string bookCode, int companyId);

        /// <summary>
        /// Gets the user automatic complete list for catalog.
        /// </summary>
        /// <param name="searchText">The search text.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>Return auto complete user list</returns>
        ICollection<LibraryCatalogAutoCompleteData> GetUserAutoCompleteListForCatalog(string searchText, int companyId);

        /// <summary>
        /// Checks the in checkout.
        /// </summary>
        /// <param name="request">The request.</param>
        void CheckInCheckout(LibraryCatalogCheckInCheckoutRequest request);

        /// <summary>
        /// Gets the checkout identifier.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>Return checkout id</returns>
        int GetCheckoutId(long id);

        /// <summary>
        /// Gets the auto-complete authors.
        /// </summary>
        /// <param name="authorSearchText">The author search text.</param>
        /// <returns>
        /// Returns the auto-complete authors.
        /// </returns>
        ICollection<string> GetAutoCompleteAuthors(string authorSearchText);

        /// <summary>
        /// Gets the book metadata.
        /// </summary>
        /// <param name="isbn">The isbn.</param>
        /// <returns>
        /// Returns Book metadata
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "isbn")]
        BookMetadata GetBookMetadata(string isbn);

        /// <summary>
        /// Exports the library catalog data for specified request.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns the status.
        /// </returns>
        string Export(LibraryCatalogExportRequest request);

        /// <summary>
        /// Gets the image document identifier.
        /// </summary>
        /// <param name="isbn">The isbn.</param>
        /// <returns>
        /// Returns document id.
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "isbn")]
        string GetImageDocumentId(string isbn);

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
        /// <returns>Library catalog document identifiers</returns>
        ICollection<string> GetLibraryCatalogDocumentIds(string bookCode, int companyId);

        /// <summary>
        /// Saves the library catalog topic.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        ///  Returns the response after saving topic.
        /// </returns>
        string SaveLibraryCatalogTopic(LibraryCatalogTopicRequest request);

        /// <summary>
        /// Deletes the library catalog topic.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns the response after deleting topic.
        /// </returns>
        string DeleteLibraryCatalogTopic(int id, int companyId);

        /// <summary>
        /// Gets the topics.
        /// </summary>
        /// <param name="startOffset">The start offset.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns the collection of topics data.
        /// </returns>
        LibraryCatalogTopicResponse GetTopics(int startOffset, int companyId);

        /// <summary>
        /// Gets the topics by company identifier.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns the topics
        /// </returns>
        ICollection<string> GetTopicsByCompanyId(int companyId);

        /// <summary>
        /// Removes the file.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns true if file has been removed; Otherwise, false.
        /// </returns>
        bool RemoveFile(RemoveFileRequest request);

        /// <summary>
        /// Sends the crab request.
        /// </summary>
        /// <param name="request">The request.</param>
        void SendCrabRequest(LibraryCatalogCrabRequest request);

        /// <summary>
        /// Removes the catalog documents.
        /// </summary>
        /// <param name="deleteCatalogsRequest">The delete catalogs request.</param>
        void RemoveCatalogDocuments(DeleteCatalogsRequest deleteCatalogsRequest);

        #endregion
    }
}
