using LI.Model.BusinessModel.AccessRights;
using LI.Model.BusinessModel.Digibieb;
using LI.Model.BusinessModel.User;
using System.Collections.Generic;

namespace LI.ServiceProxy.Digibieb
{

    /// <summary>
    /// Interface for the digibieb management service proxy.
    /// </summary>
    public interface IDigibiebManagementServiceProxy : IServiceProxyBase
    {
        #region Methods

        /// <summary>
        /// Gets the books.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns all buyable or non buyable collection
        /// </returns>
        DigibiebBooklistResponse GetBooks(DigibiebBookListRequest request);

        /// <summary>
        /// Exports the books data.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns byte array of book data.
        /// </returns>
        byte[] Export(DigibiebBookListRequest request);

        /// <summary>
        /// Removes the access codes.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns response status
        /// </returns>
        string RemoveAccessCodes(RemoveDigibiebAccessCodeRequest request);

        /// <summary>
        /// Gets the users of locked book.
        /// </summary>
        /// <param name="sourceId">The source identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns the users of locked book.
        /// </returns>
        ICollection<AppUser> GetUsersOfLockedBook(int? sourceId, int companyId);

        /// <summary>
        /// Releases the lock.
        /// </summary>
        /// <param name="releaseBookUserLock">The release book user lock.</param>
        void ReleaseLock(ReleaseBookUserLock releaseBookUserLock);

        /// <summary>
        /// Gets the buyable books.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns Digibieb bookshop response
        /// </returns>
        DigibiebBookshopResponse GetBuyableBooks(DigibiebBookshopRequest request);

        /// <summary>
        /// Saves the order.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns response string
        /// </returns>
        string Extend(SaveCompanyAccessRightRequest requestData);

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
        TransactionHistoryOverview GetBookTransactionHistory(int? sourceId, int companyId, int startOffset, int pageSize);

        /// <summary>
        /// Gets the books.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns Digibieb publisher booklist responce
        /// </returns>
        DigibiebPublisherBooksProviderResponse GetPublisherBooks(DigibiebPublisherBooksProviderRequest request);

        /// <summary>
        /// Gets the book transaction history for publisher.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns book transaction history of allocated book
        /// </returns>
        TransactionHistoryOverview GetBookTransactionHistoryForPublisher(BookTransactionHistoryRequest request);

        /// <summary>
        /// Exports the publisher books.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns byte array of books items.
        /// </returns>
        byte[] ExportPublisherBooks(DigibiebPublisherBooksProviderRequest request);

        /// <summary>
        /// Gets the book.
        /// </summary>
        /// <param name="isbn">The isbn.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns Digibieb bookshop response
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "isbn")]
        DigibiebBookshopResponse GetBook(string isbn, int companyId, int userId);

        /// <summary>
        /// Gets the library shop filter count.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns the library shop filter count.
        /// </returns>
        DigibiebBooklistResponse GetLibraryShopFilterCount(DigibiebBookListRequest request);

        #endregion
    }
}