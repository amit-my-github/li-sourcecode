using LI.Model.BusinessModel.Documents;
using LI.Model.BusinessModel.Library;
using LI.Model.BusinessModel.User;
using System.Collections.Generic;
using System.Globalization;

namespace LI.ServiceProxy.Library
{
    /// <summary>
    /// Library catalog service proxy class
    /// </summary>
    /// <seealso cref="ServiceProxyBase" />
    /// <seealso cref="ILibraryCatalogServiceProxy" />
    public class LibraryCatalogServiceProxy : ServiceProxyBase, ILibraryCatalogServiceProxy
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="LibraryCatalogServiceProxy" /> class.
        /// </summary>
        /// <param name="siteCode">The site code.</param>
        public LibraryCatalogServiceProxy(string siteCode)
        {
            ServiceUrlPrefix = "api/Library/LibraryCatalog/";
            SubSiteCode = siteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the document catalog details by document identifier.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="userId">The userId identifier.</param>
        /// <returns>Return catalog details</returns>
        public LibraryCatalogDocumentResponse GetCatalogDocumentDetailsById(string id, int companyId, int userId)
        {
            var queryParam = new Dictionary<string, string>
            {
                {"id", id.ToString(CultureInfo.InvariantCulture)},
                {"companyId", companyId.ToString(CultureInfo.InvariantCulture)},
                {"userId", userId.ToString(CultureInfo.InvariantCulture)}
            };
            return GetRequest<LibraryCatalogDocumentResponse>("GetCatalogDocumentDetailsById", queryParam);
        }

        /// <summary>
        /// Gets the check in document identifier.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="excludeDepotCatalogMaterial">if set to True when exclude depot catalog material.</param>
        /// <returns>
        /// Return CheckIn documents Id
        /// </returns>
        public ICollection<string> GetCheckInDocumentIds(int companyId, bool excludeDepotCatalogMaterial)
        {
            var queryParam = new Dictionary<string, string>
            {
                {"companyId", companyId.ToString(CultureInfo.InvariantCulture)},
                {"excludeDepotCatalogMaterial", excludeDepotCatalogMaterial.ToString(CultureInfo.InvariantCulture)}
            };
            return GetRequest<List<string>>("GetCheckInDocumentIds", queryParam);
        }

        /// <summary>
        /// Gets the checkout document ids.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="excludeDepotCatalogMaterial">if set to True when exclude depot catalog material.</param>
        /// <returns>
        /// Return the checkout documents Id
        /// </returns>
        public ICollection<string> GetCheckoutDocumentIds(int companyId, bool excludeDepotCatalogMaterial)
        {
            var queryParam = new Dictionary<string, string>
            {
                {"companyId", companyId.ToString(CultureInfo.InvariantCulture)},
                {"excludeDepotCatalogMaterial", excludeDepotCatalogMaterial.ToString(CultureInfo.InvariantCulture)}
            };
            return GetRequest<List<string>>("GetCheckoutDocumentIds", queryParam);
        }

        /// <summary>
        /// Gets the document catalog cover image.
        /// </summary>
        /// <param name="catalogId">The identifier.</param>
        /// <returns>Return catalog cover image</returns>
        public string GetCatalogDocumentCoverImage(long catalogId)
        {
            var queryParam = new Dictionary<string, string>
            {
                {"catalogId", catalogId.ToString(CultureInfo.InvariantCulture)}
            };
            return GetRequest<string>("GetCatalogDocumentCoverImage", queryParam);
        }

        /// <summary>
        /// Gets the library catalog.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns Library catalog detail
        /// </returns>
        public LibraryCatalogDetail GetLibraryCatalog(long id, int companyId)
        {
            var queryParam = new Dictionary<string, string>
            {
                {"id", id.ToString(CultureInfo.InvariantCulture)},
                {"companyId", companyId.ToString(CultureInfo.InvariantCulture)}
            };
            return GetRequest<LibraryCatalogDetail>("GetLibraryCatalog", queryParam);
        }

        /// <summary>
        /// Gets the and updated borrow status.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>Update the check in check out status</returns>
        public LibraryCatalogBorrowResponse UpdateBorrowStatus(LibraryCatalogBorrowRequest request)
        {
            return MakeRequest<LibraryCatalogBorrowResponse, LibraryCatalogBorrowRequest>("UpdateBorrowStatus", ServiceRequestType.Post, request);
        }

        /// <summary>
        /// Saves the specified request.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns operation status with id
        /// </returns>
        public LibraryCatalogSaveResponse Save(LibraryCatalogSaveRequest request)
        {
            return MakeRequest<LibraryCatalogSaveResponse, LibraryCatalogSaveRequest>("Save", ServiceRequestType.Post, request);
        }

        /// <summary>
        /// Removes the cover image.
        /// </summary>
        /// <param name="request">The request.</param>
        public void RemoveCoverImage(RemoveCoverImageRequest request)
        {
            MakeRequest<object, RemoveCoverImageRequest>("RemoveCoverImage", ServiceRequestType.Post, request);
        }

        /// <summary>
        /// Updates the check in status.
        /// </summary>
        /// <param name="request">The request.</param>
        public void UpdateCheckInStatus(LibraryCatalogBorrowRequest request)
        {
            MakeRequest<object, LibraryCatalogBorrowRequest>("UpdateCheckInStatus", ServiceRequestType.Post, request);
        }

        /// <summary>
        /// Determines whether the specified identifier is accessible.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        ///   <c>true</c> if the specified identifier is accessible; otherwise, <c>false</c>.
        /// </returns>
        public bool IsAccessible(long id, int companyId)
        {
            var queryParam = new Dictionary<string, string>
            {
                {"id", id.ToString(CultureInfo.InvariantCulture)},
                {"companyId", companyId.ToString(CultureInfo.InvariantCulture)}
            };
            return GetRequest<bool>("IsAccessible", queryParam);
        }

        /// <summary>
        /// Gets the catalog information.
        /// </summary>
        /// <param name="catalogId">The catalog identifier.</param>
        /// <returns>
        /// Returns catalog information
        /// </returns>
        public ICollection<LibraryCatalogInformation> GetCatalogInformation(long catalogId)
        {
            var queryParam = new Dictionary<string, string>
            {
                {"catalogId", catalogId.ToString(CultureInfo.InvariantCulture)}
            };
            return GetRequest<ICollection<LibraryCatalogInformation>>("GetCatalogInformation", queryParam);
        }

        /// <summary>
        /// Saves the library catalog information.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns Library catalog information save response
        /// </returns>
        public LibraryCatalogInformationSaveResponse SaveLibraryCatalogInformation(LibraryCatalogInformationSaveRequest request)
        {
            return MakeRequest<LibraryCatalogInformationSaveResponse, LibraryCatalogInformationSaveRequest>("SaveLibraryCatalogInformation", ServiceRequestType.Post, request);
        }

        /// <summary>
        /// Checks the duplicate book code.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>Return status and duplicate book code</returns>
        public LibraryCatalogInformationSaveResponse CheckDuplicateBookCode(LibraryCatalogBookCodeValidationRequest request)
        {
            return MakeRequest<LibraryCatalogInformationSaveResponse, LibraryCatalogBookCodeValidationRequest>("CheckDuplicateBookCode", ServiceRequestType.Post, request);
        }

        /// <summary>
        /// Validates the catalog document access.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns status of validating catalog document access.
        /// </returns>
        public ICollection<string> GetCoverImageFilesNameByDocumentIds(DeleteCatalogsRequest request)
        {
            return MakeRequest<ICollection<string>, DeleteCatalogsRequest>("GetCoverImageFilesNameByDocumentIds", ServiceRequestType.Post, request);
        }

        /// <summary>
        /// Deletes the specified catalogs.
        /// </summary>
        /// <param name="deleteCatalogsRequest">The delete catalogs request.</param>
        /// <returns>
        /// Returns list of document ids
        /// </returns>
        public ICollection<string> Delete(DeleteCatalogsRequest deleteCatalogsRequest)
        {
            return MakeRequest<ICollection<string>, DeleteCatalogsRequest>("Delete", ServiceRequestType.Post, deleteCatalogsRequest);
        }

        /// <summary>
        /// Searches the book information.
        /// </summary>
        /// <param name="bookCode">The book code.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns></returns>
        public LibraryCatalogSearchInformation SearchBookInformation(string bookCode, int companyId)
        {
            var queryParam = new Dictionary<string, string>
            {
                {"bookCode", bookCode},
                {"companyId", companyId.ToString(CultureInfo.InvariantCulture)}
            };
            return GetRequest<LibraryCatalogSearchInformation>("SearchBookInformation", queryParam);
        }

        /// <summary>
        /// Gets the user automatic complete list for catalog.
        /// </summary>
        /// <param name="searchText">The search text.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>Return auto complete user list</returns>
        public ICollection<LibraryCatalogAutoCompleteData> GetUserAutoCompleteListForCatalog(string searchText, int companyId)
        {
            var queryParam = new Dictionary<string, string>
            {
                {"searchText", searchText},
                {"companyId", companyId.ToString(CultureInfo.InvariantCulture)},
            };
            return GetRequest<ICollection<LibraryCatalogAutoCompleteData>>("GetUserAutoCompleteListForCatalog", queryParam);
        }

        /// <summary>
        /// Checks the in checkout.
        /// </summary>
        /// <param name="request">The request.</param>
        public void CheckInCheckout(LibraryCatalogCheckInCheckoutRequest request)
        {
            MakeRequest<object, LibraryCatalogCheckInCheckoutRequest>("CheckInCheckout", ServiceRequestType.Post, request);
        }

        /// <summary>
        /// Gets the checkout identifier.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>Return checkout id</returns>
        public int GetCheckoutId(long id)
        {
            var queryParam = new Dictionary<string, string>
            {
                {"id", id.ToString(CultureInfo.InvariantCulture)}
            };
            return GetRequest<int>("GetCheckoutId", queryParam);
        }

        /// <summary>
        /// Gets the auto-complete authors.
        /// </summary>
        /// <param name="authorSearchText">The author search text.</param>
        /// <returns>
        /// Returns the auto-complete authors.
        /// </returns>
        public ICollection<string> GetAutoCompleteAuthors(string authorSearchText)
        {
            var queryParam = new Dictionary<string, string>
            {
                {"authorSearchText", authorSearchText}
            };
            return GetRequest<List<string>>("GetAutoCompleteAuthors", queryParam);
        }

        /// <summary>
        /// Gets the book metadata.
        /// </summary>
        /// <param name="isbn">The isbn.</param>
        /// <returns>
        /// Returns Book metadata
        /// </returns>
        public BookMetadata GetBookMetadata(string isbn)
        {
            return MakeRequest<BookMetadata, string>("GetBookMetadata", ServiceRequestType.Post, isbn);
        }

        /// <summary>
        /// Exports the library catalog data for specified request.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns the status.
        /// </returns>
        public string Export(LibraryCatalogExportRequest request)
        {
            return MakeRequest<string, LibraryCatalogExportRequest>("Export", ServiceRequestType.Post, request);
        }

        /// <summary>
        /// Gets the image document identifier.
        /// </summary>
        /// <param name="isbn">The isbn.</param>
        /// <returns>
        /// Returns document id
        /// </returns>
        public string GetImageDocumentId(string isbn)
        {
            return MakeRequest<string, string>("GetImageDocumentId", ServiceRequestType.Post, isbn);
        }

        /// <summary>
        /// Gets the is allow to automatic generate book code.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Return Is allow to auto generate book code value
        /// </returns>
        public bool GetIsAllowToAutoGenerateBookCode(int userId)
        {
            var queryParam = new Dictionary<string, string>
            {
                {"userId", userId.ToString(CultureInfo.InvariantCulture)}
            };
            return GetRequest<bool>("GetIsAllowToAutoGenerateBookCode", queryParam);
        }

        /// <summary>
        /// Gets the library catalog document identifiers.
        /// </summary>
        /// <param name="bookCode">The book code.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>Library catalog document identifiers</returns>
        public ICollection<string> GetLibraryCatalogDocumentIds(string bookCode, int companyId)
        {
            var queryParam = new Dictionary<string, string>
            {
                {"bookCode", bookCode.ToString(CultureInfo.InvariantCulture)},
                {"companyId", companyId.ToString(CultureInfo.InvariantCulture)}
            };
            return GetRequest<ICollection<string>>("GetLibraryCatalogDocumentIds", queryParam);
        }


        /// <summary>
        /// Saves the library catalog topic.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        ///  Returns the response after saving topic.
        /// </returns>
        public string SaveLibraryCatalogTopic(LibraryCatalogTopicRequest request)
        {
            return MakeRequest<string, LibraryCatalogTopicRequest>("SaveLibraryCatalogTopic", ServiceRequestType.Post, request);
        }

        /// <summary>
        /// Deletes the library catalog topic.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns the response after deleting topic.
        /// </returns>
        public string DeleteLibraryCatalogTopic(int id, int companyId)
        {
            var queryParam = new Dictionary<string, string>
            {
                {"id", id.ToString(CultureInfo.InvariantCulture)},
                {"companyId", companyId.ToString(CultureInfo.InvariantCulture)}
            };
            return GetRequest<string>("DeleteLibraryCatalogTopic", queryParam);
        }

        /// <summary>
        /// Gets the topics.
        /// </summary>
        /// <param name="startOffset">The start offset.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns the collection of topics data.
        /// </returns>
        public LibraryCatalogTopicResponse GetTopics(int startOffset, int companyId)
        {
            var queryParam = new Dictionary<string, string>
            {
                {"startOffset", startOffset.ToString(CultureInfo.InvariantCulture)},
                {"companyId", companyId.ToString(CultureInfo.InvariantCulture)}
            };
            return GetRequest<LibraryCatalogTopicResponse>("GetTopics", queryParam);
        }

        /// <summary>
        /// Gets the topics by company identifier.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns the topics
        /// </returns>
        public ICollection<string> GetTopicsByCompanyId(int companyId)
        {
            var queryParam = new Dictionary<string, string>
            {
                {"companyId", companyId.ToString(CultureInfo.InvariantCulture)}
            };
            return GetRequest<List<string>>("GetTopicsByCompanyId", queryParam);
        }

        /// <summary>
        /// Removes the file.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns true if file has been removed; Otherwise, false.
        /// </returns>
        public bool RemoveFile(RemoveFileRequest request)
        {
            return MakeRequest<bool, RemoveFileRequest>("RemoveFile", ServiceRequestType.Post, request);
        }

        /// <summary>
        /// Sends the crab request.
        /// </summary>
        /// <param name="request">The request.</param>
        public void SendCrabRequest(LibraryCatalogCrabRequest request)
        {
            MakeRequest<object, LibraryCatalogCrabRequest>("SendCrabRequest", ServiceRequestType.Post, request);
        }

        /// <summary>
        /// Removes the catalog documents.
        /// </summary>
        /// <param name="deleteCatalogsRequest">The delete catalogs request.</param>
        public void RemoveCatalogDocuments(DeleteCatalogsRequest deleteCatalogsRequest)
        {
            MakeRequest<object, DeleteCatalogsRequest>("RemoveCatalogDocuments", ServiceRequestType.Post, deleteCatalogsRequest);
        }

        #endregion
    }
}
