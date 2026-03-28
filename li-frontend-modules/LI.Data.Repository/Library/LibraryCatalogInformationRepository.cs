using LI.Core.Common.Constants;
using LI.Data.Entity;
using LI.Data.Entity.DTO;
using LI.Data.Framework;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

namespace LI.Data.Repository.Library
{
    /// <summary>
    /// Library catalog information repository class
    /// </summary>
    /// <seealso cref="RepositoryBase" />
    /// <seealso cref="ILibraryCatalogInformationRepository" />
    public class LibraryCatalogInformationRepository : RepositoryBase, ILibraryCatalogInformationRepository
    {
        #region Methods

        /// <summary>
        /// Gets the library catalog information by document identifier.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>Returns catalog information</returns>
        public ICollection<LibraryCatalogInformationDTO> GetLibraryCatalogInformation(string id, int companyId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.LibraryCatalogInformations
                    .Join(ctx.LibraryCatalogs, lci => lci.LibraryCatalogId, lc => lc.Id, (lc, lci) => new { LibraryCatalog = lci, LibraryCatalogInformations = lc })
                    .Where(x => x.LibraryCatalog.DocumentId == id && x.LibraryCatalog.CompanyId == companyId)
                    .Select(x => new LibraryCatalogInformationDTO
                    {
                        Id = x.LibraryCatalogInformations.Id,
                        PlaceCode = x.LibraryCatalogInformations.PlaceCode,
                        Material = x.LibraryCatalogInformations.Material,
                        BorrowedOn = x.LibraryCatalogInformations.BorrowedOn,
                        BorrowedByUserId = x.LibraryCatalogInformations.BorrowedByUserId,
                        Location = x.LibraryCatalogInformations.Location,
                        BookCode = x.LibraryCatalogInformations.BookCode,
                        Place = x.LibraryCatalogInformations.Place,
                        Depot = x.LibraryCatalogInformations.Depot
                    }).ToList();
            }
        }

        /// <summary>
        /// Checks the is borrow.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>Return check in status</returns>
        public bool IsCheckIn(long id)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.LibraryCatalogInformations.Count(x => x.Id == id && x.BorrowedByUserId.Equals(null)) > 0;
            }
        }

        /// <summary>
        /// Is Book taken login user or not
        /// </summary>
        /// <param name="id">Catalog information id</param>
        /// <param name="userId">Login userid</param>
        /// <returns>Return true if book taken by current user otherwise false</returns>
        public bool BookIsTakenCurrentUser(long id, int userId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.LibraryCatalogInformations.Count(x => x.Id == id && x.BorrowedByUserId == userId) > 0;
            }
        }

        /// <summary>
        /// Checks the is check out user.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Return true if check out user otherwise,false
        /// </returns>
        public bool IsCheckout(long id, int userId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.LibraryCatalogInformations.Count(x => x.Id == id && x.BorrowedByUserId == userId) > 0;
            }
        }

        /// <summary>
        /// Updates the borrow status.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <param name="userId">The user identifier.</param>
        public void UpdateBorrowStatus(long id, int? userId)
        {
            if (id > 0)
            {
                using (var ctx = new LegalIntelligenceEntitiesExtended())
                {
                    var catalog = ctx.LibraryCatalogInformations.FirstOrDefault(x => x.Id == id);
                    if (catalog != null)
                    {
                        catalog.BorrowedByUserId = userId;
                        catalog.BorrowedOn = userId.HasValue && userId > 0 ? DateTime.Now : (DateTime?)null;
                        ctx.SaveChanges();
                    }
                }
            }
        }

        /// <summary>
        /// Gets the catalog book information.
        /// </summary>
        /// <param name="catalogId">The catalog identifier.</param>
        /// <returns>Returns catalog information</returns>
        public ICollection<LibraryCatalogInformationDTO> GetCatalogBookInformation(long catalogId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.LibraryCatalogs.Join(ctx.LibraryCatalogInformations, lc => lc.Id, lci => lci.LibraryCatalogId, (lc, lci) => new { libaryCatalog = lc, libaryCatalogInfo = lci })
                    .Where(x => x.libaryCatalog.Id == catalogId).Select(x => new LibraryCatalogInformationDTO
                    {
                        PlaceCode = x.libaryCatalogInfo.PlaceCode,
                        Material = x.libaryCatalogInfo.Material,
                        Location = x.libaryCatalogInfo.Location,
                        BorrowedByUserId = x.libaryCatalogInfo.BorrowedByUserId,
                        Isbn = x.libaryCatalog.Isbn,
                        Title = x.libaryCatalog.Title,
                        Id = x.libaryCatalogInfo.Id,
                        BookCode = x.libaryCatalogInfo.BookCode,
                        BorrowedOn = x.libaryCatalogInfo.BorrowedOn,
                        DocumentId = x.libaryCatalog.DocumentId,
                        Place = x.libaryCatalogInfo.Place,
                        Depot = x.libaryCatalogInfo.Depot
                    }).ToList();
            }
        }

        /// <summary>
        /// Gets the catalog information by identifier.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns></returns>
        public LibraryCatalogInformationDTO GetCatalogInformationById(long id)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.LibraryCatalogInformations.Where(item => item.Id == id).Select(item => new LibraryCatalogInformationDTO { Id = item.Id, BorrowedOn = item.BorrowedOn, BorrowedByUserId = item.BorrowedByUserId }).FirstOrDefault();
            }
        }

        /// <summary>
        /// Adds the specified library catalog information.
        /// </summary>
        /// <param name="libraryCatalogInformation">The library catalog information.</param>
        public void Add(LibraryCatalogInformation libraryCatalogInformation)
        {
            if (libraryCatalogInformation != null)
            {
                using (var ctx = new LegalIntelligenceEntitiesExtended())
                {
                    ctx.LibraryCatalogInformations.Add(libraryCatalogInformation);
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Updates the specified library catalog information.
        /// </summary>
        /// <param name="libraryCatalogInformation">The library catalog information.</param>
        public void Update(LibraryCatalogInformation libraryCatalogInformation)
        {
            if (libraryCatalogInformation != null)
            {
                using (var ctx = new LegalIntelligenceEntitiesExtended())
                {
                    var item = ctx.LibraryCatalogInformations.Where(x => x.Id == libraryCatalogInformation.Id && x.LibraryCatalogId == libraryCatalogInformation.LibraryCatalogId).Select(x => x).FirstOrDefault();
                    if (item != null)
                    {
                        item.PlaceCode = libraryCatalogInformation.PlaceCode;
                        item.Location = libraryCatalogInformation.Location;
                        item.Material = libraryCatalogInformation.Material;
                        item.DateModified = libraryCatalogInformation.DateModified;
                        item.ModifiedByUserId = libraryCatalogInformation.ModifiedByUserId;
                        item.BookCode = libraryCatalogInformation.BookCode;
                        item.Place = libraryCatalogInformation.Place;
                        item.Depot = libraryCatalogInformation.Depot;
                        ctx.SaveChanges();
                    }
                }
            }
        }

        /// <summary>
        /// Deletes the specified catalog identifier.
        /// </summary>
        /// <param name="catalogId">The catalog identifier.</param>
        /// <param name="excludedIds">The excluded ids.</param>
        public void Delete(long catalogId, ICollection<long> excludedIds)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var query = ctx.LibraryCatalogInformations.Where(x => x.LibraryCatalogId == catalogId);
                if (excludedIds != null && excludedIds.Count > 0)
                {
                    query = query.Where(x => !excludedIds.Contains(x.Id));
                }
                var items = query.Select(x => x).ToList();
                if (items.Count > 0)
                {
                    ctx.LibraryCatalogInformations.RemoveRange(items);
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Totals the library catalog book.
        /// </summary>
        /// <param name="libraryCatalogId">The library catalog identifier.</param>
        /// <returns></returns>
        public int TotalLibraryCatalogBook(long libraryCatalogId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.LibraryCatalogInformations.Count(x => x.LibraryCatalogId == libraryCatalogId);
            }
        }

        /// <summary>
        /// Totals the borrowed book.
        /// </summary>
        /// <param name="libraryCatalogId">The library catalog identifier.</param>
        /// <returns></returns>
        public int TotalBorrowedLibraryCatalogBook(long libraryCatalogId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.LibraryCatalogInformations.Count(x => x.LibraryCatalogId == libraryCatalogId && x.BorrowedByUserId != null);
            }
        }

        /// <summary>
        /// Gets the library catalog by identifier.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>Return library catalog info</returns>
        public LibraryCatalogDTO GetLibraryCatalogById(long id)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.LibraryCatalogs.Join(ctx.LibraryCatalogInformations, lc => lc.Id, lci => lci.LibraryCatalogId, (lc, lci) => new { libaryCatalog = lc, libaryCatalogInfo = lci })
                    .Where(x => x.libaryCatalogInfo.Id == id)
                    .Select(x => new LibraryCatalogDTO
                    {
                        DocumentId = x.libaryCatalog.DocumentId,
                        CompanyId = x.libaryCatalog.CompanyId
                    }).FirstOrDefault();
            }
        }

        /// <summary>
        /// Gets the duplicate book codes.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="currentCatalogId">The current catalog identifier.</param>
        /// <param name="bookCodes">The book codes.</param>
        /// <param name="catalogIds">The catalog ids.</param>
        /// <returns>Return Duplicate book code</returns>
        public ICollection<string> GetDuplicateBookCodes(int companyId, long currentCatalogId, ICollection<string> bookCodes, ICollection<long> catalogIds)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.LibraryCatalogInformations.Where(x => x.LibraryCatalogId != currentCatalogId && catalogIds.Contains(x.LibraryCatalogId) && bookCodes.Contains(x.BookCode) && x.BookCode != null).Select(x => x.BookCode).ToList();
            }
        }

        /// <summary>
        /// Gets the library catalog information by book code.
        /// </summary>
        /// <param name="bookCode">The book code.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>Return book code information</returns>
        public LibraryCatalogInformationDTO GetLibraryCatalogInformationByBookCode(string bookCode, int companyId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.LibraryCatalogs.Join(ctx.LibraryCatalogInformations, lc => lc.Id, lci => lci.LibraryCatalogId, (lc, lci) => new { libaryCatalog = lc, libaryCatalogInfo = lci })
                    .Where(x => x.libaryCatalog.CompanyId == companyId && x.libaryCatalogInfo.BookCode.Equals(bookCode, StringComparison.OrdinalIgnoreCase) && !x.libaryCatalogInfo.Depot).Select(x => new LibraryCatalogInformationDTO
                    {
                        PlaceCode = x.libaryCatalogInfo.PlaceCode,
                        Material = x.libaryCatalogInfo.Material,
                        Location = x.libaryCatalogInfo.Location,
                        BorrowedByUserId = x.libaryCatalogInfo.BorrowedByUserId,
                        Isbn = x.libaryCatalog.Isbn,
                        Title = x.libaryCatalog.Title,
                        Id = x.libaryCatalogInfo.Id,
                        BorrowedOn = x.libaryCatalogInfo.BorrowedOn,
                        Place = x.libaryCatalogInfo.Place
                    }).FirstOrDefault();
            }
        }

        /// <summary>
        /// Gets the library catalog document identifiers by book code.
        /// </summary>
        /// <param name="bookCode">The book code.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>Return catalog document identifiers by book code</returns>
        public ICollection<string> GetLibraryCatalogDocumentIdsByBookCode(string bookCode, int companyId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.LibraryCatalogs.Join(ctx.LibraryCatalogInformations, lc => lc.Id, lci => lci.LibraryCatalogId, (lc, lci) => new { libaryCatalog = lc, libaryCatalogInfo = lci })
                    .Where(x => x.libaryCatalog.CompanyId == companyId && x.libaryCatalogInfo.BookCode.Contains(bookCode) && !x.libaryCatalog.MarkDeleted).Select(x => x.libaryCatalog.DocumentId).Distinct().ToList();
            }
        }

        /// <summary>
        /// Gets the checkout identifier.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>Return checkout id</returns>
        public int GetCheckoutId(long id)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.LibraryCatalogInformations.Where(c => c.Id.Equals(id)).Select(x => x.BorrowedByUserId).FirstOrDefault() ?? 0;
            }
        }

        /// <summary>
        /// Determines whether is checkout book or not.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>
        ///   true, if is checkout book otherwise, false.
        /// </returns>
        public bool IsCheckoutBook(long id)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.LibraryCatalogInformations.Count(x => x.Id == id && x.BorrowedByUserId == null) > 0;
            }
        }

        /// <summary>
        /// Automatics the fill book code.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Return maximum book code value.
        /// </returns>
        public long? GetMaximumBookCode(int companyId)
        {
            var sqlQuery = new StringBuilder();
            sqlQuery.Append("SELECT ISNULL(MAX(CASE WHEN TRY_CAST(BookCode AS BIGINT) IS NOT NULL THEN CAST(BookCode AS BIGINT) ELSE 0 END),0) AS BookCode FROM LibraryCatalogInformation ");
            sqlQuery.Append("JOIN LibraryCatalog ON LibraryCatalogInformation.LibraryCatalogId = LibraryCatalog.Id ");
            sqlQuery.Append("WHERE BookCode NOT LIKE '%[a-z]%' ");
            sqlQuery.Append("AND ISNUMERIC(BookCode) = 1 AND LibraryCatalog.CompanyId=@CompanyId AND LibraryCatalog.MarkDeleted=0");
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@CompanyId", companyId);
                return (long?)objDb.ExecuteScalar(string.Format(CultureInfo.InvariantCulture, sqlQuery.ToString()));
            }
        }

        /// <summary>
        /// Gets the list of library catalog document identifier.
        /// </summary>
        /// <param name="borrower">The borrower.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns the list of library catalog document identifier
        /// </returns>
        public ICollection<string> GetLibraryCatalogDocumentIds(string borrower, int companyId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.LibraryCatalogs.Join(ctx.LibraryCatalogInformations, lc => lc.Id, lci => lci.LibraryCatalogId, (lc, lci) => new { libaryCatalog = lc, libaryCatalogInfo = lci }).
                    Join(ctx.AppUsers, item => item.libaryCatalogInfo.BorrowedByUserId, user => user.UserID, (item, user) => new { item, user })
                    .Where(x => x.item.libaryCatalog.CompanyId == companyId && x.user.FullName.Contains(borrower) && !x.item.libaryCatalog.MarkDeleted && x.user.MarkDeleted != DeleteStatus.Yes).Select(x => x.item.libaryCatalog.DocumentId).ToList();
            }
        }

        /// <summary>
        /// Gets the book codes.
        /// </summary>
        /// <param name="catalogId">The catalog identifier.</param>
        /// <returns>
        /// Returns the book codes
        /// </returns>
        public ICollection<string> GetBookCodes(long catalogId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.LibraryCatalogInformations.Where(x => x.LibraryCatalogId == catalogId).Select(x => x.BookCode).ToList();
            }
        }

        #endregion
    }
}
