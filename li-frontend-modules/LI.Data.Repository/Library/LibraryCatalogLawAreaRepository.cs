using LI.Data.Entity;
using LI.Data.Entity.DTO;
using LI.Data.Framework;
using System.Collections.Generic;
using System.Linq;

namespace LI.Data.Repository.Library
{
    /// <summary>
    /// Library catalog law area repository class
    /// </summary>
    /// <seealso cref="RepositoryBase" />
    /// <seealso cref="ILibraryCatalogLawAreaRepository" />
    public class LibraryCatalogLawAreaRepository : RepositoryBase, ILibraryCatalogLawAreaRepository
    {
        #region Methods

        /// <summary>
        /// Gets the law areas.
        /// </summary>
        /// <param name="catalogId">The catalog identifier.</param>
        /// <returns>
        /// Returns the law areas.
        /// </returns>
        public ICollection<LibraryCatalogLawAreaDTO> GetLawAreas(long catalogId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.LibraryCatalogLawAreas.Where(x => x.LibraryCatalogId == catalogId).Select(x => new LibraryCatalogLawAreaDTO { Id = x.Id, LawArea = x.LawArea}).ToList();
            }
        }

        /// <summary>
        /// Adds the specified library catalog law areas.
        /// </summary>
        /// <param name="libraryCatalogLawAreas">The library catalog law areas.</param>
        public void Add(ICollection<LibraryCatalogLawArea> libraryCatalogLawAreas)
        {
            if (libraryCatalogLawAreas != null && libraryCatalogLawAreas.Count > 0)
            {
                using (var ctx = new LegalIntelligenceEntitiesExtended())
                {
                    ctx.LibraryCatalogLawAreas.AddRange(libraryCatalogLawAreas);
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
                    var libraryCatalogLawAreas = ctx.LibraryCatalogLawAreas.Where(x => ids.Contains(x.Id)).ToList();
                    if (libraryCatalogLawAreas.Count > 0)
                    {
                        ctx.LibraryCatalogLawAreas.RemoveRange(libraryCatalogLawAreas);
                        ctx.SaveChanges();
                    }
                }
            }
        }

        #endregion
    }
}
