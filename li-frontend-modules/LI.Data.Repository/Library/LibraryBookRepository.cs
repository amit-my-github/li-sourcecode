using LI.Data.Framework;
using System.Collections.Generic;
using System.Linq;

namespace LI.Data.Repository.Library
{
    /// <summary>
    /// Library book repository class
    /// </summary>
    /// <seealso cref="ILibraryBookRepository" />
    public class LibraryBookRepository : RepositoryBase, ILibraryBookRepository
    {
        #region Methods

        /// <summary>
        /// Saves the specified book.
        /// </summary>
        /// <param name="book">The book.</param>
        public long? Save(Entity.LibraryBook book)
        {
            if (book != null)
            {
                using (var ctx = new LegalIntelligenceEntitiesExtended())
                {
                    ctx.LibraryBooks.Add(book);
                    ctx.SaveChanges();
                    return book.Id;
                }
            }
            return null;
        }

        /// <summary>
        /// Updates the book upload status.
        /// </summary>
        /// <param name="libraryBookId">The library book identifier.</param>
        public void UpdateBookUploadStatus(long libraryBookId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var libraryBook = ctx.LibraryBooks.FirstOrDefault(x => x.Id == libraryBookId);
                if (libraryBook != null)
                {
                    libraryBook.IsUploaded = true;
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Deletes the by company ids.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        public void DeleteByCompanyIds(ICollection<int> companyIds)
        {
            if (companyIds != null && companyIds.Count > 0)
            {
                using (var ctx = new LegalIntelligenceEntitiesExtended())
                {
                    var libraryBooks = ctx.LibraryBooks.Where(x => companyIds.Contains(x.PublisherCompanyId)).ToList();
                    foreach (var libraryBook in libraryBooks)
                    {
                        var libraryBookAuthors = ctx.LibraryBookAuthors.Where(x => x.LibraryBookId == libraryBook.Id).ToList();
                        foreach (var libraryBookAuthor in libraryBookAuthors)
                        {
                            ctx.LibraryBookAuthors.Remove(libraryBookAuthor);
                        }
                        ctx.LibraryBooks.Remove(libraryBook);
                    }
                    ctx.SaveChanges();
                }
            }
        }

        #endregion
    }
}
