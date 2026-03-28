using LI.Data.Entity;
using LI.Data.Entity.DTO;
using LI.Data.Framework;
using System.Collections.Generic;
using System.Linq;

namespace LI.Data.Repository.Library
{
    /// <summary>
    /// Library catalog URL repository class
    /// </summary>
    /// <seealso cref="RepositoryBase" />
    /// <seealso cref="ILibraryCatalogUrlRepository" />
    public class LibraryCatalogUrlRepository : RepositoryBase, ILibraryCatalogUrlRepository
    {
        #region Methods

        /// <summary>
        /// Gets the urls.
        /// </summary>
        /// <param name="libraryCatalogId">The library catalog identifier.</param>
        /// <returns>
        /// Returns library catalog urls
        /// </returns>
        public ICollection<LibraryCatalogUrlDTO> GetUrls(long libraryCatalogId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.LibraryCatalogUrls.Where(x => x.LibraryCatalogId == libraryCatalogId).Select(x => new LibraryCatalogUrlDTO {Id = x.Id, Title = x.Title, Url = x.Url, LibraryCatalogId = x.LibraryCatalogId}).ToList();
            }
        }

        /// <summary>
        /// Adds the specified library catalog urls.
        /// </summary>
        /// <param name="libraryCatalogUrls">The library catalog urls.</param>
        public void Add(ICollection<LibraryCatalogUrl> libraryCatalogUrls)
        {
            if (libraryCatalogUrls != null && libraryCatalogUrls.Count > 0)
            {
                using (var ctx = new LegalIntelligenceEntitiesExtended())
                {
                    ctx.LibraryCatalogUrls.AddRange(libraryCatalogUrls);
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Deletes the specified library catalog ids.
        /// </summary>
        /// <param name="libraryCatalogIds">The library catalog ids.</param>
        public void Delete(ICollection<long> libraryCatalogIds)
        {
            if (libraryCatalogIds != null && libraryCatalogIds.Count > 0)
            {
                using (var ctx = new LegalIntelligenceEntitiesExtended())
                {
                    var existingLibraryCatalogUrls = ctx.LibraryCatalogUrls.Where(x => libraryCatalogIds.Contains(x.Id)).ToList();
                    if (existingLibraryCatalogUrls.Count > 0)
                    {
                        ctx.LibraryCatalogUrls.RemoveRange(existingLibraryCatalogUrls);
                        ctx.SaveChanges();
                    }
                }
            }
        }

        #endregion
    }
}
