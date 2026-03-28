using LI.Data.Entity;
using LI.Data.Entity.DTO;
using LI.Data.Framework;
using System.Collections.Generic;
using System.Linq;

namespace LI.Data.Repository.Library
{
    /// <summary>
    /// Library catalog keyword repository class
    /// </summary>
    /// <seealso cref="RepositoryBase" />
    /// <seealso cref="ILibraryCatalogKeywordRepository" />
    public class LibraryCatalogKeywordRepository : RepositoryBase, ILibraryCatalogKeywordRepository
    {
        #region Methods

        /// <summary>
        /// Gets the keywords.
        /// </summary>
        /// <param name="libraryCatalogId">The library catalog identifier.</param>
        /// <returns>
        /// Returns library catalog keywords of specified catalog
        /// </returns>
        public ICollection<LibraryCatalogKeywordDTO> GetKeywords(long libraryCatalogId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.LibraryCatalogKeywords.Where(x => x.LibraryCatalogId == libraryCatalogId).Select(x => new LibraryCatalogKeywordDTO { Id = x.Id, Keyword = x.Keyword }).ToList();
            }
        }

        /// <summary>
        /// Adds the specified keywords.
        /// </summary>
        /// <param name="keywords">The keywords.</param>
        public void Add(ICollection<LibraryCatalogKeyword> keywords)
        {
            if (keywords != null && keywords.Count > 0)
            {
                using (var ctx = new LegalIntelligenceEntitiesExtended())
                {
                    ctx.LibraryCatalogKeywords.AddRange(keywords);
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Deletes the specified keyword ids.
        /// </summary>
        /// <param name="keywordIds">The keyword ids.</param>
        public void Delete(ICollection<long> keywordIds)
        {
            if (keywordIds != null && keywordIds.Count > 0)
            {
                using (var ctx = new LegalIntelligenceEntitiesExtended())
                {
                    var libraryCatalogKeywords = ctx.LibraryCatalogKeywords.Where(x => keywordIds.Contains(x.Id)).ToList();
                    if (libraryCatalogKeywords.Count > 0)
                    {
                        ctx.LibraryCatalogKeywords.RemoveRange(libraryCatalogKeywords);
                        ctx.SaveChanges();
                    }
                }
            }
        }

        #endregion

    }
}
