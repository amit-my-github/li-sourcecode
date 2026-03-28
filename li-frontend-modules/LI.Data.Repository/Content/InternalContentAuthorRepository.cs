using LI.Data.Entity;
using LI.Data.Framework;
using System.Collections.Generic;
using System.Linq;

namespace LI.Data.Repository.Content
{
    /// <summary>
    /// Internal content author repository class
    /// </summary>
    /// <seealso cref="RepositoryBase" />
    /// <seealso cref="IInternalContentAuthorRepository" />
    public class InternalContentAuthorRepository : RepositoryBase, IInternalContentAuthorRepository
    {
        #region Methods

        /// <summary>
        /// Gets the authors.
        /// </summary>
        /// <param name="internalContentId">The internal content identifier.</param>
        /// <returns>Return authors</returns>
        public ICollection<InternalContentAuthor> GetAuthors(long internalContentId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.InternalContentAuthors.Where(x => x.InternalContentId == internalContentId).ToList();
            }
        }

        /// <summary>
        /// Adds the specified library uploaded document authors.
        /// </summary>
        /// <param name="libraryCatalogAuthors">The library uploaded document authors.</param>
        public void Add(ICollection<InternalContentAuthor> libraryCatalogAuthors)
        {
            if (libraryCatalogAuthors != null && libraryCatalogAuthors.Count > 0)
            {
                using (var ctx = new LegalIntelligenceEntitiesExtended())
                {
                    ctx.InternalContentAuthors.AddRange(libraryCatalogAuthors);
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
                    var libraryCatalogAuthors = ctx.InternalContentAuthors.Where(x => ids.Contains(x.Id)).ToList();
                    if (libraryCatalogAuthors.Count > 0)
                    {
                        ctx.InternalContentAuthors.RemoveRange(libraryCatalogAuthors);
                        ctx.SaveChanges();
                    }
                }
            }
        }

        #endregion
    }
}
