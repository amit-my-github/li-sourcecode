using LI.Data.Entity;
using LI.Data.Entity.DTO;
using System;
using System.Collections.Generic;

namespace LI.Data.Repository.Document
{
    /// <summary>
    /// Interface for the book reading lock repository.
    /// </summary>
    public interface IBookReadingLockRepository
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
        /// Adds the specified book reading lock.
        /// </summary>
        /// <param name="bookReadingLock">The book reading lock.</param>
        void Add(BookReadingLock bookReadingLock);

        /// <summary>
        /// Updates the specified book reading lock data.
        /// </summary>
        /// <param name="sourceId">The source identifier.</param>
        /// <param name="userId">The user identifier.</param>
        void Update(int? sourceId, int userId);

        /// <summary>
        /// Deletes the specified book reading lock.
        /// </summary>
        /// <param name="sourceId">The source identifier.</param>
        /// <param name="userId">The user identifier.</param>
        void Delete(int? sourceId, int userId);

        /// <summary>
        /// Gets the locked book count.
        /// </summary>
        /// <param name="sourceId">The source identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns locked book count
        /// </returns>
        int GetLockedBookCount(int? sourceId, int companyId);


        /// <summary>
        /// Determines whether the book is exist or not.
        /// </summary>
        /// <param name="sourceId">The source identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>if the book lock exist then returns true</returns>
        bool IsBookLockExist(int? sourceId, int userId);

        /// <summary>
        /// Gets the book reading lock data.
        /// </summary>
        /// <param name="sourceId">The source identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns the book reading lock
        /// </returns>
        BookReadingLock GetBookReadingLock(int? sourceId, int companyId);

        /// <summary>
        /// Gets the users.
        /// </summary>
        /// <param name="sourceId">The source identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="top">The top.</param>
        /// <returns>
        /// Returns the users.
        /// </returns>
        ICollection<AppUserDTO> GetUsers(int? sourceId, int companyId, int top);

        /// <summary>
        /// Gets the locked book lock data.
        /// </summary>
        /// <param name="sourceId">The source identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="top">The top.</param>
        /// <returns>
        /// Returns the locked book lock data.
        /// </returns>
        ICollection<BookReadingLock> GetLockedBookLockData(int? sourceId, int companyId, int top);

        /// <summary>
        /// Gets the locked book by company.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="lockPeriod">The lock period.</param>
        /// <returns>
        /// Returns the locked book details.
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures")]
        ICollection<int?> GetLockedBookByCompany(int companyId, DateTime lockPeriod);

        /// <summary>
        /// Gets the locked book users.
        /// </summary>
        /// <param name="sourceId">The source identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="lockPeriod">The lock period.</param>
        /// <returns>
        /// Returns the locked book users.
        /// </returns>
        ICollection<AppUserDTO> GetLockedBookUsers(int? sourceId, int companyId, DateTime lockPeriod);

        /// <summary>
        /// Unlocks the books.
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        /// <param name="sourceId">The source identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        void UnlockBooks(ICollection<int> userIds, int? sourceId, int companyId);

        /// <summary>
        /// Deletes the book user lock by sources.
        /// </summary>
        /// <param name="sourcesIds">The sources ids.</param>
        /// <param name="companyId">The company identifier.</param>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures")]
        void DeleteBookUserLockBySources(ICollection<int?> sourcesIds, int companyId);

        /// <summary>
        /// Gets the book unlock time.
        /// </summary>
        /// <param name="sourceId">The source identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns the book unlock time.
        /// </returns>
        DateTime? GetBookUnlockTime(int? sourceId, int userId);

        /// <summary>
        /// Deletes the by-user identifier.
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        void DeleteByUserId(ICollection<int> userIds);

        /// <summary>
        /// Removes the duplicate data.
        /// </summary>
        /// <param name="sourceId">The source identifier.</param>
        /// <param name="userId">The user identifier.</param>
        void RemoveDuplicateData(int? sourceId, int userId);

        /// <summary>
        /// Gets the book reading locks.
        /// </summary>
        /// <param name="sourceId">The source identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns list of the book reading locks.
        /// </returns>
        ICollection<BookReadingLock> GetBookReadingLocks(int? sourceId, int userId);
        
        #endregion
    }
}
