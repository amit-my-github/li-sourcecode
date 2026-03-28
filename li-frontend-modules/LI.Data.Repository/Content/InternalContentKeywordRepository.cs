using LI.Data.Entity;
using LI.Data.Framework;
using System.Collections.Generic;
using System.Linq;

namespace LI.Data.Repository.Content
{
    /// <summary>
    /// Internal content keyword repository class
    /// </summary>
    /// <seealso cref="RepositoryBase" />
    /// <seealso cref="IInternalContentKeywordRepository" />
    public class InternalContentKeywordRepository : RepositoryBase, IInternalContentKeywordRepository
    {
        #region Methods

        /// <summary>
        /// Gets the keywords.
        /// </summary>
        /// <param name="internalContentId">The internal content identifier.</param>
        /// <returns>
        /// Returns library uploaded document keywords of specified uploaded document
        /// </returns>
        public ICollection<InternalContentKeyword> GetKeywords(long internalContentId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.InternalContentKeywords.Where(x => x.InternalContentId == internalContentId).ToList();
            }
        }

        /// <summary>
        /// Adds the specified keywords.
        /// </summary>
        /// <param name="keywords">The keywords.</param>
        public void Add(ICollection<InternalContentKeyword> keywords)
        {
            if (keywords != null && keywords.Count > 0)
            {
                using (var ctx = new LegalIntelligenceEntitiesExtended())
                {
                    ctx.InternalContentKeywords.AddRange(keywords);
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
                    var libraryCatalogKeywords = ctx.InternalContentKeywords.Where(x => keywordIds.Contains(x.Id)).ToList();
                    if (libraryCatalogKeywords.Count > 0)
                    {
                        ctx.InternalContentKeywords.RemoveRange(libraryCatalogKeywords);
                        ctx.SaveChanges();
                    }
                }
            }
        }

        #endregion

    }
}
