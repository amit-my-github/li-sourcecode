using LI.Core.Extensions;
using LI.Data.Entity;
using LI.Data.Entity.DTO;
using LI.Data.Framework;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace LI.Data.Repository.Publisher
{
    /// <summary>
    /// Book license repository class
    /// </summary>
    public class BookLicenseRepository : RepositoryBase, IBookLicenseRepository
    {

        #region Methods

        /// <summary>
        /// Gets the book license by company.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>
        /// Returns a list of digibieb book license details
        /// </returns>
        public ICollection<BookLicenseDTO> GetBookLicenseByCompany(int id)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.BookLicenses.Where(x => x.CompanyId == id && !x.MarkDeleted).Select(x => new BookLicenseDTO
                {
                    Id = x.Id,
                    SourceId = x.SourceId,
                    CompanyId = x.CompanyId,
                    License = x.License,
                    AddedBy = x.AddedBy,
                    DateAdded = x.DateAdded,
                    MarkDeleted = x.MarkDeleted,
                    DateModified = x.DateModified
                }).ToList();
            }
        }

        /// <summary>
        /// Gets all book title by company clone.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns></returns>
        public ICollection<int> GetBookLicensesSourceIds(int id)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.BookLicenses.Where(x => x.CompanyId == id && !x.MarkDeleted && x.SourceId.HasValue).Select(x => x.SourceId.Value).Distinct().ToList();
            }
        }

        /// <summary>
        /// Gets the book title by user identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="lastCheckDate">The last check date.</param>
        /// <returns>
        /// Returns purchased books titles
        /// </returns>
        public ICollection<int?> GetPurchasedBookTitlesIds(int userId, DateTime? lastCheckDate)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return lastCheckDate.HasValue ? ctx.BookLicenses.Where(x => !x.MarkDeleted && x.AddedBy == userId && x.DateAdded > lastCheckDate.Value && x.SourceId.HasValue).OrderByDescending(x => x.DateModified).ThenByDescending(x => x.DateAdded).Select(x => x.SourceId).ToList() : ctx.BookLicenses.Where(x => !x.MarkDeleted && x.AddedBy == userId && x.SourceId.HasValue).OrderByDescending(x => x.DateModified).ThenByDescending(x => x.DateAdded).Select(x => x.SourceId).ToList();
            }
        }

        /// <summary>
        /// Adds the book license by company.
        /// </summary>
        /// <param name="addedBy">The added by.</param>
        /// <param name="bookLicenses">The book licenses.</param>
        public void AddBookLicense(int? addedBy, ICollection<BookLicenseDTO> bookLicenses)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                if (bookLicenses != null)
                {
                    foreach (var item in bookLicenses)
                    {
                        var bookLicense = new BookLicense
                        {
                            CompanyId = item.CompanyId,
                            License = item.License,
                            DateAdded = DateTime.Now,
                            AddedBy = addedBy,
                            MarkDeleted = item.IsExcluded,
                            SourceId = item.SourceId
                        };
                        ctx.BookLicenses.Add(bookLicense);
                    }
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Updates the book license.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="addedBy">The added by.</param>
        /// <param name="bookLicenses">The book licenses.</param>
        public void UpdateBookLicense(int companyId, int addedBy, ICollection<BookLicenseDTO> bookLicenses)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                if (bookLicenses != null && bookLicenses.HasItem())
                {
                    foreach (var item in bookLicenses)
                    {
                        var book = ctx.BookLicenses.FirstOrDefault(x => x.CompanyId == companyId && x.Id == item.Id && !x.MarkDeleted);
                        if (book != null)
                        {
                            book.DateModified = DateTime.Now;
                            book.AddedBy = addedBy;
                            book.License = book.License + item.License;
                            ctx.SaveChanges();
                        }
                    }
                }

            }
        }

        /// <summary>
        /// Remove the book license.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="bookIds">The book ids.</param>
        public void RemoveBookLicense(int companyId, ICollection<long> bookIds)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var bookLicenses = ctx.BookLicenses.Where(x => !x.MarkDeleted && x.CompanyId == companyId && bookIds.Contains(x.Id)).Select(x => x).ToList();
                if (bookLicenses.HasItem())
                {
                    foreach (var bookLicense in bookLicenses)
                    {
                        bookLicense.MarkDeleted = true;
                    }
                }
                ctx.SaveChanges();
            }
        }

        /// <summary>
        /// Remove the book license.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="sourceIds">The sources ids.</param>
        public void RemoveLicense(int companyId, ICollection<int?> sourceIds)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var bookLicenses = ctx.BookLicenses.Where(x => !x.MarkDeleted && x.CompanyId == companyId && sourceIds.Contains(x.SourceId)).Select(x => x).ToList();
                if (bookLicenses.HasItem())
                {
                    foreach (var bookLicense in bookLicenses)
                    {
                        bookLicense.MarkDeleted = true;
                    }
                }
                ctx.SaveChanges();
            }
        }
        
        /// <summary>
        /// Gets the book license by source.
        /// </summary>
        /// <param name="sourceId">The source identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns license value based on source
        /// </returns>
        public int GetBookLicenseBySource(int? sourceId, int companyId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.BookLicenses.Where(x => x.CompanyId == companyId && x.SourceId == sourceId && !x.MarkDeleted).Select(x => x.License).FirstOrDefault();
            }
        }

        /// <summary>
        /// Deletes the by company identifier.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        public void DeleteByCompanyId(ICollection<int> companyIds)
        {
            const string sqlQuery = "DELETE FROM BookLicense WHERE CompanyId IN ({0})";
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                var param = objDb.AddParameters("c", (List<int>)companyIds);
                objDb.ExecuteNonQuery(string.Format(CultureInfo.InvariantCulture, sqlQuery, param));
            }
        }

        /// <summary>
        /// Deletes the book reading lock.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        public void DeleteBookReadingLockByCompanyId(ICollection<int> companyIds)
        {
            const string sqlQuery = "DELETE FROM BookReadingLock where userID in (select UserID from AppUser where CompID IN ({0}))";
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                var param = objDb.AddParameters("c", (List<int>)companyIds);
                objDb.ExecuteNonQuery(string.Format(CultureInfo.InvariantCulture, sqlQuery, param));
            }
        }

        /// <summary>
        /// Deletes user book reading lock.
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        public void DeleteBookReadingLockByUserId(ICollection<int> userIds)
        {
            const string sqlQuery = "DELETE FROM BookReadingLock where userID IN ({0})";
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                var param = objDb.AddParameters("c", (List<int>)userIds);
                objDb.ExecuteNonQuery(string.Format(CultureInfo.InvariantCulture, sqlQuery, param));
            }
        }

        /// <summary>
        /// Gets the invalid book license.
        /// </summary>
        /// <returns>
        /// Return Invalid books license.
        /// </returns>
        public ICollection<BookLicenseDTO> GetInvalidBookLicense()
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.BookLicenses.Join(ctx.Companies, bl => bl.CompanyId, c => c.CompID, (bl, c) => new { bl, c }).Where(x => x.bl.License <= 0 && !x.bl.MarkDeleted).Select(x => new BookLicenseDTO
                {
                    CompanyName = x.c.Name,
                    SourceId = x.bl.SourceId
                }).ToList();
            }
        }

        #endregion
    }
}
