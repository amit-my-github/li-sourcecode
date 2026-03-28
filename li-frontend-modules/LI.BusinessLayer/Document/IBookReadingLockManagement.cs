using LI.Model.BusinessModel.Documents;
using LI.Model.BusinessModel.User;
using System.Collections.Generic;

namespace LI.BusinessLayer.Document
{
    /// <summary>
    /// Interface for the book reading lock management.
    /// </summary>
    public interface IBookReadingLockManagement : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Updates the specified book reading lock data.
        /// </summary>
        /// <param name="bookReadingLock">The book reading lock.</param>
        /// <returns>
        /// Returns update operation status.
        /// </returns>
        string Update(BookReadingLock bookReadingLock);

        /// <summary>
        /// Gets the book lock status.
        /// </summary>
        /// <param name="source">The source.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns the book lock status.
        /// </returns>
        string GetBookLockStatus(string source, int userId);

        /// <summary>
        /// Gets the users.
        /// </summary>
        /// <param name="source">The source.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns the users.
        /// </returns>
        ICollection<AppUser> GetUsers(string source, int userId);

        /// <summary>
        /// Deletes the specified book reading lock data.
        /// </summary>
        /// <param name="bookReadingLock">The book reading lock.</param>
        /// <returns>
        /// Returns delete operation status.
        /// </returns>
        bool Delete(BookReadingLock bookReadingLock);

        #endregion
    }
}
