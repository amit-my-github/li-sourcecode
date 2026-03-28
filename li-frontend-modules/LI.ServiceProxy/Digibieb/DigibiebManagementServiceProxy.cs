using LI.Model.BusinessModel.AccessRights;
using LI.Model.BusinessModel.Digibieb;
using LI.Model.BusinessModel.User;
using System.Collections.Generic;
using System.Globalization;

namespace LI.ServiceProxy.Digibieb
{
    /// <summary>
    /// Digibieb management service proxy class
    /// </summary>
    public class DigibiebManagementServiceProxy : ServiceProxyBase, IDigibiebManagementServiceProxy
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the AccessRightsServiceProxy class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        public DigibiebManagementServiceProxy(string subSiteCode)
        {
            ServiceUrlPrefix = "api/Digibieb/DigibiebManagement/";
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the books.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns all buyable or non buyable collection
        /// </returns>
        public DigibiebBooklistResponse GetBooks(DigibiebBookListRequest request)
        {
            return MakeRequest<DigibiebBooklistResponse, DigibiebBookListRequest>("GetBooks", ServiceRequestType.Post, request);
        }

        /// <summary>
        /// Exports the books data.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns byte array of book data.
        /// </returns>
        public byte[] Export(DigibiebBookListRequest request)
        {
            return MakeRequest<byte[], DigibiebBookListRequest>("Export", ServiceRequestType.Post, request);
        }

        /// <summary>
        /// Removes the access codes.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns response status
        /// </returns>
        public string RemoveAccessCodes(RemoveDigibiebAccessCodeRequest request)
        {
            return MakeRequest<string, RemoveDigibiebAccessCodeRequest>("RemoveAccessCodes", ServiceRequestType.Post, request);
        }

        /// <summary>
        /// Gets the locked book users.
        /// </summary>
        /// <param name="sourceId">The source identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns the locked book users.
        /// </returns>
        public ICollection<AppUser> GetUsersOfLockedBook(int? sourceId, int companyId)
        {
            var queryParam = new Dictionary<string, string>
            {
                {"sourceId", sourceId.HasValue ? sourceId.Value.ToString(CultureInfo.InvariantCulture) : string.Empty},
                {"companyId", companyId.ToString(CultureInfo.InvariantCulture)}
            };
            return GetRequest<ICollection<AppUser>>("GetUsersOfLockedBook", queryParam);
        }

        /// <summary>
        /// Releases the lock.
        /// </summary>
        /// <param name="releaseBookUserLock">The release book user lock.</param>
        public void ReleaseLock(ReleaseBookUserLock releaseBookUserLock)
        {
            MakeRequest<object, ReleaseBookUserLock>("ReleaseLock", ServiceRequestType.Post, releaseBookUserLock);
        }

        /// <summary>
        /// Gets the buyable books.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns Digibieb bookshop response
        /// </returns>
        public DigibiebBookshopResponse GetBuyableBooks(DigibiebBookshopRequest request)
        {
            return MakeRequest<DigibiebBookshopResponse, DigibiebBookshopRequest>("GetBuyableBooks", ServiceRequestType.Post, request);
        }

        /// <summary>
        /// Saves the order.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns response string
        /// </returns>
        public string Extend(SaveCompanyAccessRightRequest requestData)
        {
            return MakeRequest<string, SaveCompanyAccessRightRequest>("Extend", ServiceRequestType.Post, requestData);
        }

        /// <summary>
        /// Gets the book transaction history.
        /// </summary>
        /// <param name="sourceId">The source identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="startOffset">The start offset</param>
        /// <param name="pageSize">Size of the page.</param>
        /// <returns>
        /// Returns book transaction history of allocated book
        /// </returns>
        public TransactionHistoryOverview GetBookTransactionHistory(int? sourceId, int companyId, int startOffset, int pageSize)
        {
            var queryParam = new Dictionary<string, string>
            {
                {"companyId", companyId.ToString(CultureInfo.InvariantCulture) },
                {"startOffset", startOffset.ToString(CultureInfo.InvariantCulture) },
                {"pageSize", pageSize.ToString(CultureInfo.InvariantCulture) }
            };
            if (sourceId.HasValue)
            {
                queryParam.Add("sourceId", sourceId.Value.ToString(CultureInfo.InvariantCulture));
            }
            return GetRequest<TransactionHistoryOverview>("GetBookTransactionHistory", queryParam);
        }

        /// <summary>
        /// Gets the books.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns Digibieb publisher booklist responce
        /// </returns>
        public DigibiebPublisherBooksProviderResponse GetPublisherBooks(DigibiebPublisherBooksProviderRequest request)
        {
            return MakeRequest<DigibiebPublisherBooksProviderResponse, DigibiebPublisherBooksProviderRequest>("GetPublisherBooks", ServiceRequestType.Post, request);
        }

        /// <summary>
        /// Gets the book transaction history for publisher.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns book transaction history of allocated book
        /// </returns>
        public TransactionHistoryOverview GetBookTransactionHistoryForPublisher(BookTransactionHistoryRequest request)
        {
            return MakeRequest<TransactionHistoryOverview, BookTransactionHistoryRequest>("GetBookTransactionHistoryForPublisher", ServiceRequestType.Post, request);
        }

        /// <summary>
        /// Exports the publisher books.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns byte array of books items.
        /// </returns>
        public byte[] ExportPublisherBooks(DigibiebPublisherBooksProviderRequest request)
        {
            return MakeRequest<byte[], DigibiebPublisherBooksProviderRequest>("ExportPublisherBooks", ServiceRequestType.Post, request);
        }


        /// <summary>
        /// Gets the book.
        /// </summary>
        /// <param name="isbn">The isbn.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns Digibieb bookshop response
        /// </returns>
        public DigibiebBookshopResponse GetBook(string isbn, int companyId, int userId)
        {
            var queryParam = new Dictionary<string, string>
            {
                {"isbn", isbn},
                {"companyId", companyId.ToString(CultureInfo.InvariantCulture)},
                {"userId", userId.ToString(CultureInfo.InvariantCulture)},
            };
            return GetRequest<DigibiebBookshopResponse>("GetBook", queryParam);
        }

        /// <summary>
        /// Gets the library shop filter count.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns the library shop filter count.
        /// </returns>
        public DigibiebBooklistResponse GetLibraryShopFilterCount(DigibiebBookListRequest request)
        {
            return MakeRequest<DigibiebBooklistResponse, DigibiebBookListRequest>("GetLibraryShopFilterCount", ServiceRequestType.Post, request);
        }

    }

    #endregion
}