using LI.Data.Framework;
using System.Collections.Generic;

namespace LI.Data.Repository.Library
{
    /// <summary>
    /// Library book author repository class
    /// </summary>
    /// <seealso cref="RepositoryBase" />
    /// <seealso cref="ILibraryBookAuthorRepository" />
    public class LibraryBookAuthorRepository : RepositoryBase, ILibraryBookAuthorRepository
    {
        #region Methods

        /// <summary>
        /// Saves the specified authors for book.
        /// </summary>
        /// <param name="bookAuthors">The book authors.</param>
        public void Save(ICollection<Entity.LibraryBookAuthor> bookAuthors)
        {
            if (bookAuthors != null && bookAuthors.Count > 0)
            {
                using (var ctx = new LegalIntelligenceEntitiesExtended())
                {
                    foreach (var author in bookAuthors)
                    {
                        ctx.LibraryBookAuthors.Add(author);
                    }
                    ctx.SaveChanges();
                }
            }
        }

        #endregion
    }
}
