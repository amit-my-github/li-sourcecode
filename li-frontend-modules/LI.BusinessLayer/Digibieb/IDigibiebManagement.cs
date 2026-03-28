using LI.Model.BusinessModel.Digibieb;
using LI.Model.BusinessModel.User;
using System.Collections.Generic;

namespace LI.BusinessLayer.Digibieb
{
    /// <summary>
    /// Interface for the digibieb management.
    /// </summary>
    public interface IDigibiebManagement : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Gets the books.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns the books.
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
        /// Removes the acces codes.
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
        /// Gets the book transaction history.
        /// </summary>
        /// <param name="sourceId">The source identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="startOffset">The start offset</param>
        /// <param name="pageSize">Size of the page.</param>
        /// <returns>
        /// Returns book transaction history
        /// </returns>
        TransactionHistoryOverview GetBookTransactionHistory(int? sourceId, int companyId, int startOffset, int pageSize);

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