using LI.Data.Entity;
using LI.Data.Framework;
using System.Collections.Generic;
using System.Linq;

namespace LI.Data.Repository.Content
{
    /// <summary>
    /// Internal content law area repository class
    /// </summary>
    /// <seealso cref="RepositoryBase" />
    /// <seealso cref="IInternalContentLawAreaRepository" />
    public class InternalContentLawAreaRepository : RepositoryBase, IInternalContentLawAreaRepository
    {
        #region Methods

        /// <summary>
        /// Gets the law areas.
        /// </summary>
        /// <param name="internalContentId">The internal content identifier.</param>
        /// <returns>
        /// Returns the law areas.
        /// </returns>
        public ICollection<InternalContentLawArea> GetLawAreas(long internalContentId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.InternalContentLawAreas.Where(x => x.InternalContentId == internalContentId).ToList();
            }
        }

        /// <summary>
        /// Adds the specified library uploaded document law areas.
        /// </summary>
        /// <param name="libraryCatalogLawAreas">The library uploaded document law areas.</param>
        public void Add(ICollection<InternalContentLawArea> libraryCatalogLawAreas)
        {
            if (libraryCatalogLawAreas != null && libraryCatalogLawAreas.Count > 0)
            {
                using (var ctx = new LegalIntelligenceEntitiesExtended())
                {
                    ctx.InternalContentLawAreas.AddRange(libraryCatalogLawAreas);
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
                    var libraryCatalogLawAreas = ctx.InternalContentLawAreas.Where(x => ids.Contains(x.Id)).ToList();
                    if (libraryCatalogLawAreas.Count > 0)
                    {
                        ctx.InternalContentLawAreas.RemoveRange(libraryCatalogLawAreas);
                        ctx.SaveChanges();
                    }
                }
            }
        }

        #endregion
    }
}
