using LI.Data.Entity;
using LI.Data.Framework;
using System.Collections.Generic;
using System.Linq;

namespace LI.Data.Repository.Source
{
    /// <summary>
    /// Public sources language access repository class.
    /// </summary>
    /// <seealso cref="RepositoryBase" />
    /// <seealso cref="IPublicSourcesLanguageAccessRepository" />
    public class PublicSourcesLanguageAccessRepository : RepositoryBase, IPublicSourcesLanguageAccessRepository
    {
        #region Methods

        /// <summary>
        /// Gets the public sources languages mapping data.
        /// </summary>
        /// <returns>
        /// Returns the mapped data
        /// </returns>
        public ICollection<PublicSourcesLanguageAccess> GetPublicSourcesLanguagesMappingData()
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.PublicSourcesLanguageAccesses.Select(p => p).ToList();
            }
        }

        /// <summary>
        /// Adds the specified public sources language accesses.
        /// </summary>
        /// <param name="publicSourcesLanguageAccesses">The public sources language accesses.</param>
        public void Add(ICollection<PublicSourcesLanguageAccess> publicSourcesLanguageAccesses)
        {
            if (publicSourcesLanguageAccesses != null && publicSourcesLanguageAccesses.Count > 0) 
            {
                using (var ctx = new LegalIntelligenceEntitiesExtended())
                {
                    ctx.PublicSourcesLanguageAccesses.AddRange(publicSourcesLanguageAccesses);
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Deletes the specified public sources language accesses.
        /// </summary>
        /// <param name="publicSourcesLanguageAccesses">The public sources language accesses.</param>
        public void Delete(ICollection<PublicSourcesLanguageAccess> publicSourcesLanguageAccesses)
        {
            if (publicSourcesLanguageAccesses != null && publicSourcesLanguageAccesses.Count > 0)
            {
                using (var ctx = new LegalIntelligenceEntitiesExtended())
                {
                    foreach (var item in publicSourcesLanguageAccesses)
                    {
                        var sourcesLanguageAccess = ctx.PublicSourcesLanguageAccesses.FirstOrDefault(p => p.PublicationTitleId == item.PublicationTitleId && p.LanguageId == item.LanguageId);
                        if (sourcesLanguageAccess != null)
                        {
                            ctx.PublicSourcesLanguageAccesses.Remove(sourcesLanguageAccess);
                        }
                    }
                    ctx.SaveChanges();
                }
            }
        }

        #endregion
    }
}
