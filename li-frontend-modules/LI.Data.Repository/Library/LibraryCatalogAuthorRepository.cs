using LI.Data.Entity;
using LI.Data.Entity.DTO;
using LI.Data.Framework;
using System.Collections.Generic;
using System.Linq;

namespace LI.Data.Repository.Library
{
    /// <summary>
    /// Library catalog author repository class
    /// </summary>
    /// <seealso cref="RepositoryBase" />
    /// <seealso cref="ILibraryCatalogAuthorRepository" />
    public class LibraryCatalogAuthorRepository : RepositoryBase, ILibraryCatalogAuthorRepository
    {
        #region Methods

        /// <summary>
        /// Gets the authors.
        /// </summary>
        /// <param name="catalogId">The catalog identifier.</param>
        /// <returns>
        /// Returns authors
        /// </returns>
        public ICollection<LibraryCatalogAuthorDTO> GetAuthors(long catalogId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.LibraryCatalogAuthors.Where(x => x.LibraryCatalogId == catalogId).Select(x => new LibraryCatalogAuthorDTO {Id = x.Id, Author = x.Author}).ToList();
            }
        }

        /// <summary>
        /// Adds the specified library catalog authors.
        /// </summary>
        /// <param name="libraryCatalogAuthors">The library catalog authors.</param>
        public void Add(ICollection<LibraryCatalogAuthor> libraryCatalogAuthors)
        {
            if (libraryCatalogAuthors != null && libraryCatalogAuthors.Count > 0)
            {
                using (var ctx = new LegalIntelligenceEntitiesExtended())
                {
                    ctx.LibraryCatalogAuthors.AddRange(libraryCatalogAuthors);
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Deletes the specified ids.
        /// </summary>
        /// <param name="ids">The ids.</param>
        public void Delete(ICollection<long> ids)
        {
            if (ids != null && ids.Count > 0)
            {
                using (var ctx = new LegalIntelligenceEntitiesExtended())
                {
                    var libraryCatalogAuthors = ctx.LibraryCatalogAuthors.Where(x => ids.Contains(x.Id)).ToList();
                    if (libraryCatalogAuthors.Count > 0)
                    {
                        ctx.LibraryCatalogAuthors.RemoveRange(libraryCatalogAuthors);
                        ctx.SaveChanges();
                    }
                }
            }
        }

        #endregion
    }
}
