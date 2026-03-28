using LI.Core.Common.Constants;
using LI.Core.Common.Constants.AcademicBookshop;
using LI.Core.Extensions;
using LI.Data.Entity;
using LI.Data.Entity.DTO;
using LI.Data.Framework;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace LI.Data.Repository.AcademicBookshop
{
    /// <summary>
    /// Open access book repository class
    /// </summary>
    public class OpenAccessBookRepository : RepositoryBase, IOpenAccessBookRepository
    {
        #region Methods

        /// <summary>
        /// Gets the open access books.
        /// </summary>
        /// <returns>
        /// Returns open access books.
        /// </returns>
        public ICollection<OpenAccessBookDTO> GetOpenAccessBooks()
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.OpenAccessBooks.Select(item => new OpenAccessBookDTO() { Id = item.Id, Isbn = item.Isbn, AccessType = item.AccessType }).OrderBy(m => m.Id).ToList();
            }
        }

        /// <summary>
        /// Gets the open access books.
        /// </summary>
        /// <param name="openAccessType">Type of the affiliation.</param>
        /// <returns>
        /// Returns open access books lists.
        /// </returns>
        public ICollection<OpenAccessBookDTO> GetOpenAccessBooks(string openAccessType)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                openAccessType = !string.IsNullOrWhiteSpace(openAccessType) ? openAccessType : OpenAccessType.All;
                return ctx.OpenAccessBooks.Where(x => x.AccessType == OpenAccessType.All || x.AccessType == openAccessType).Select(x => new OpenAccessBookDTO() { Isbn = x.Isbn.Trim(), AccessType = x.AccessType }).ToList();
            }
        }

        /// <summary>
        /// Gets the open access book by identifier.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>
        /// Returns Open access book.
        /// </returns>
        public OpenAccessBookDTO GetOpenAccessBookById(long id)
        {
            var openAccessBook = new OpenAccessBookDTO();
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var book = ctx.OpenAccessBooks.FirstOrDefault(item => item.Id == id);
                if (book != null)
                {
                    openAccessBook.Isbn = book.Isbn;
                    openAccessBook.AccessType = book.AccessType;
                }
            }

            return openAccessBook;
        }

        /// <summary>
        /// Deletes the open access book with specified identifier.
        /// </summary>
        /// <param name="id">The identifier.</param>
        public void Delete(long id)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var openAccessBook = ctx.OpenAccessBooks.FirstOrDefault(item => item.Id == id);
                if (openAccessBook != null)
                {
                    ctx.OpenAccessBooks.Remove(openAccessBook);
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Saves the specified open access book.
        /// </summary>
        /// <param name="openAccessBook">The open access book.</param>
        /// <returns>
        /// Returns status.
        /// </returns>
        public string Save(OpenAccessBook openAccessBook)
        {
            if (openAccessBook != null)
            {
                using (var ctx = new LegalIntelligenceEntitiesExtended())
                {
                    var book = ctx.OpenAccessBooks.FirstOrDefault(item => string.Equals(item.Isbn, openAccessBook.Isbn) && string.Equals(item.AccessType, openAccessBook.AccessType));
                    if (book == null)
                    {
                        ctx.OpenAccessBooks.Add(openAccessBook);
                        ctx.SaveChanges();
                        return ResponseStatus.Success;
                    }
                    return ResponseStatus.AlreadyExist;
                }
            }
            return ResponseStatus.NotFound;
        }

        /// <summary>
        /// Gets the type of the access.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>
        /// Returns access type.
        /// </returns>
        public string GetAccessType(long id)
        {
            var accessType = string.Empty;
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var book = ctx.OpenAccessBooks.FirstOrDefault(item => item.Id == id);
                if (book != null)
                {
                    accessType = book.AccessType;
                }
            }

            return accessType;
        }

        #endregion
    }
}
