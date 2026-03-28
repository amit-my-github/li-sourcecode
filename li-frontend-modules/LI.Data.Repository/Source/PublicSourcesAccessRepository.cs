using LI.Data.Framework;
using System.Collections.Generic;
using System.Linq;

namespace LI.Data.Repository.Source
{
    /// <summary>
    /// Public source access repository class.
    /// </summary>
    public class PublicSourcesAccessRepository : RepositoryBase, IPublicSourcesAccessRepository
    {
        #region Methods

        /// <summary>
        /// Gets the public sources mapping data.
        /// </summary>
        /// <returns>
        /// Returns publication sources mapping data.
        /// </returns>
        public ICollection<Entity.PublicSourcesAccess> GetPublicSourcesMappingData()
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.PublicSourcesAccesses.Select(p => p).ToList();
            }
        }

        /// <summary>
        /// Adds the specified public sources accesses.
        /// </summary>
        /// <param name="publicSourcesAccesses">The public sources accesses.</param>
        public void Add(ICollection<Entity.PublicSourcesAccess> publicSourcesAccesses)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                foreach (var item in publicSourcesAccesses)
                {
                    ctx.PublicSourcesAccesses.Add(item);
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Deletes the specified public sources accesses.
        /// </summary>
        /// <param name="publicSourcesAccesses">The public sources accesses.</param>
        public void Delete(ICollection<Entity.PublicSourcesAccess> publicSourcesAccesses)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                foreach (var item in publicSourcesAccesses)
                {
                    var publicSourcesAccess = ctx.PublicSourcesAccesses.FirstOrDefault(p => p.PubTitleID == item.PubTitleID && p.SiteID == item.SiteID);
                    if (publicSourcesAccess != null)
                    {
                        ctx.PublicSourcesAccesses.Remove(publicSourcesAccess);
                    }
                }
                ctx.SaveChanges();
            }
        }

        #endregion
    }
}