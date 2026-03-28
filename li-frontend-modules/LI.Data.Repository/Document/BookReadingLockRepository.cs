using LI.Core.Extensions;
using LI.Data.Entity;
using LI.Data.Entity.DTO;
using LI.Data.Framework;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace LI.Data.Repository.Document
{
    /// <summary>
    /// Book reading lock repository class
    /// </summary>
    public class BookReadingLockRepository : RepositoryBase, IBookReadingLockRepository
    {
        #region Methods

        /// <summary>
        /// Adds the specified book reading lock.
        /// </summary>
        /// <param name="bookReadingLock">The book reading lock.</param>
        public void Add(BookReadingLock bookReadingLock)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                ctx.BookReadingLocks.Add(bookReadingLock);
                ctx.SaveChanges();
            }
        }

        /// <summary>
        /// Updates the specified book reading lock data.
        /// </summary>
        /// <param name="sourceId">The source identifier.</param>
        /// <param name="userId">The user identifier.</param>
        public void Update(int? sourceId, int userId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var bookReadingLockData = ctx.BookReadingLocks.FirstOrDefault(m => m.UserId == userId && m.SourceId == sourceId);
                if (bookReadingLockData != null)
                {
                    bookReadingLockData.LastVisitedDate = DateTime.Now;
                    bookReadingLockData.UnlockTime = null;
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Deletes the specified book reading lock.
        /// </summary>
        /// <param name="sourceId">The source identifier.</param>
        /// <param name="userId">The user identifier.</param>
        public void Delete(int? sourceId, int userId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var bookReadingLocks = ctx.BookReadingLocks.Where(item => item.UserId == userId && item.SourceId == sourceId).ToList();
                if (bookReadingLocks.HasItem())
                {
                    ctx.BookReadingLocks.RemoveRange(bookReadingLocks);
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Gets the locked book count.
        /// </summary>
        /// <param name="sourceId">The source identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns locked book count
        /// </returns>
        public int GetLockedBookCount(int? sourceId, int companyId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.BookReadingLocks.Join(ctx.AppUsers, br => br.UserId, u => u.UserID, (br, u) => new { BookReadingLocks = br, AppUsers = u }).Count(item => item.BookReadingLocks.SourceId == sourceId && item.AppUsers.CompID == companyId && item.BookReadingLocks.UnlockTime.Equals(null));
            }
        }

        /// <summary>
        /// Determines whether the book lock exist.
        /// </summary>
        /// <param name="sourceId">The source identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        ///   <c>true</c> if the book lock exist; otherwise, <c>false</c>.
        /// </returns>
        public bool IsBookLockExist(int? sourceId, int userId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.BookReadingLocks.Any(x => x.SourceId == sourceId && x.UserId == userId);
            }
        }

        /// <summary>
        /// Gets the book reading lock data.
        /// </summary>
        /// <param name="sourceId">The source identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns the book reading lock
        /// </returns>
        public BookReadingLock GetBookReadingLock(int? sourceId, int companyId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.BookReadingLocks.Join(ctx.AppUsers, br => br.UserId, u => u.UserID, (br, u) => new { BookReadingLocks = br, AppUsers = u }).Where(item => item.BookReadingLocks.SourceId == sourceId && item.AppUsers.CompID == companyId).OrderBy(x => x.BookReadingLocks.LastVisitedDate).Select(x => x.BookReadingLocks).FirstOrDefault();
            }
        }

        /// <summary>
        /// Gets the users.
        /// </summary>
        /// <param name="sourceId">The source identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="top">The top.</param>
        /// <returns>
        /// Returns the users.
        /// </returns>
        public ICollection<AppUserDTO> GetUsers(int? sourceId, int companyId, int top)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.BookReadingLocks.Join(ctx.AppUsers, br => br.UserId, u => u.UserID, (br, u) => new { BookReadingLocks = br, AppUsers = u }).Where(item => item.BookReadingLocks.SourceId == sourceId && item.AppUsers.CompID == companyId).OrderByDescending(x => x.BookReadingLocks.LastVisitedDate).Select(x => new AppUserDTO { FullName = x.AppUsers.FullName, Email = x.AppUsers.Email }).Take(top).ToList();
            }
        }

        /// <summary>
        /// Gets the locked book lock data.
        /// </summary>
        /// <param name="sourceId">The source identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="top">The top.</param>
        /// <returns>
        /// Returns the locked book lock data.
        /// </returns>
        public ICollection<BookReadingLock> GetLockedBookLockData(int? sourceId, int companyId, int top)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.BookReadingLocks.Join(ctx.AppUsers, br => br.UserId, u => u.UserID, (br, u) => new { BookReadingLocks = br, AppUsers = u }).Where(item => item.BookReadingLocks.SourceId == sourceId && item.AppUsers.CompID == companyId).OrderByDescending(x => x.BookReadingLocks.LastVisitedDate).Select(x => x.BookReadingLocks).Take(top).ToList();
            }
        }

        /// <summary>
        /// Gets the locked book by company.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="lockPeriod">The lock period.</param>
        /// <returns>
        /// Returns the locked book details.
        /// </returns>
        public ICollection<int?> GetLockedBookByCompany(int companyId, DateTime lockPeriod)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.BookReadingLocks.Join(ctx.AppUsers, br => br.UserId, u => u.UserID, (br, u) => new { BookReadingLocks = br, AppUsers = u }).Where(item => item.AppUsers.CompID == companyId && item.BookReadingLocks.LastVisitedDate >= lockPeriod && item.BookReadingLocks.UnlockTime.Equals(null)).OrderByDescending(x => x.BookReadingLocks.LastVisitedDate).Select(x => x.BookReadingLocks.SourceId).ToList();
            }
        }

        /// <summary>
        /// Gets the locked book users.
        /// </summary>
        /// <param name="sourceId">The source identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="lockPeriod">The lock period.</param>
        /// <returns>
        /// Returns the locked book users.
        /// </returns>
        public ICollection<AppUserDTO> GetLockedBookUsers(int? sourceId, int companyId, DateTime lockPeriod)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.BookReadingLocks.Join(ctx.AppUsers, br => br.UserId, u => u.UserID, (br, u) => new { BookReadingLocks = br, AppUsers = u }).Where(item => item.BookReadingLocks.SourceId == sourceId && item.AppUsers.CompID == companyId && item.BookReadingLocks.LastVisitedDate >= lockPeriod && item.BookReadingLocks.UnlockTime.Equals(null)).OrderByDescending(x => x.BookReadingLocks.LastVisitedDate).Select(x => new AppUserDTO { UserID = x.BookReadingLocks.UserId, Email = x.AppUsers.Email }).ToList();
            }
        }


        /// <summary>
        /// Unlocks the books.
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        /// <param name="sourceId">The source identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        public void UnlockBooks(ICollection<int> userIds, int? sourceId, int companyId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var bookReadingLocks = ctx.BookReadingLocks.Join(ctx.AppUsers, br => br.UserId, u => u.UserID, (br, u) => new { BookReadingLocks = br, AppUsers = u }).Where(item => item.BookReadingLocks.SourceId == sourceId && item.AppUsers.CompID == companyId && userIds.Contains(item.BookReadingLocks.UserId)).Select(x => x.BookReadingLocks).ToList();
                foreach (var bookReadingLock in bookReadingLocks)
                {
                    bookReadingLock.UnlockTime = DateTime.Now;
                }
                ctx.SaveChanges();
            }
        }

        /// <summary>
        /// Deletes the book user lock by sources.
        /// </summary>
        /// <param name="sourcesIds">The sources ids.</param>
        /// <param name="companyId">The company identifier.</param>
        public void DeleteBookUserLockBySources(ICollection<int?> sourcesIds, int companyId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var bookReadingLocks = ctx.BookReadingLocks.Join(ctx.AppUsers, br => br.UserId, u => u.UserID, (br, u) => new { BookReadingLocks = br, AppUsers = u }).Where(item => item.AppUsers.CompID == companyId && sourcesIds.Contains(item.BookReadingLocks.SourceId)).Select(x => x.BookReadingLocks).ToList();
                if (bookReadingLocks.Count > 0)
                {
                    ctx.BookReadingLocks.RemoveRange(bookReadingLocks);
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Gets the book unlock time.
        /// </summary>
        /// <param name="sourceId">The source identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns the book unlock time.
        /// </returns>
        public DateTime? GetBookUnlockTime(int? sourceId, int userId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.BookReadingLocks.Where(item => item.SourceId == sourceId && item.UserId == userId).Select(x => x.UnlockTime).FirstOrDefault();
            }
        }

        /// <summary>
        /// Deletes the byuser identifier.
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        public void DeleteByUserId(ICollection<int> userIds)
        {
            const string sqlQuery = "DELETE FROM BookReadingLock WHERE userId IN ({0})";
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                var param = objDb.AddParameters("c", (List<int>)userIds);
                objDb.ExecuteNonQuery(string.Format(CultureInfo.InvariantCulture, sqlQuery, param));
            }
        }

        /// <summary>
        /// Removes the duplicate data.
        /// </summary>
        /// <param name="sourceId">The source identifier.</param>
        /// <param name="userId">The user identifier.</param>
        public void RemoveDuplicateData(int? sourceId, int userId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var bookReadingLocks = ctx.BookReadingLocks.OrderByDescending(x => x.Id).Where(item => item.UserId == userId && item.SourceId == sourceId).Skip(1).ToList();
                if (bookReadingLocks.HasItem())
                {
                    ctx.BookReadingLocks.RemoveRange(bookReadingLocks);
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Gets the book reading locks.
        /// </summary>
        /// <param name="sourceId">The source identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns list of the book reading locks.
        /// </returns>
        public ICollection<BookReadingLock> GetBookReadingLocks(int? sourceId, int userId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.BookReadingLocks.OrderByDescending(x => x.Id).Where(x => x.SourceId == sourceId && x.UserId == userId).Select(x => x).ToList();
            }
        }

        #endregion
    }
}
