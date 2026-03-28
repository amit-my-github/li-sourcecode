using LI.Core.Extensions;
using LI.Data.Entity.DTO;
using LI.Data.Framework;
using System.Collections.Generic;
using System.Linq;

namespace LI.Data.Repository.Source
{
    /// <summary>
    /// Excluded public source repository class.
    /// </summary>
    public class ExcludedPublicSourceRepository : RepositoryBase, IExcludedPublicSourceRepository
    {
        #region Methods

        /// <summary>
        /// Gets the excluded public sources.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="subSiteId">The sub site identifier.</param>
        /// <returns>
        /// Returns excluded public sources.
        /// </returns>
        public ICollection<int> GetExcludedPublicSources(int companyId, int subSiteId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.ExcludedPublicSources.Where(x => x.SiteID == subSiteId && x.CompID == companyId).Select(x => x.PubTitleID).ToList();
            }
        }

        /// <summary>
        /// Deletes the specified company identifier.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="subSiteId">The sub site identifier.</param>
        public void Delete(int companyId, int subSiteId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var excludedPublicSources = ctx.ExcludedPublicSources.Where(x => x.CompID == companyId && x.SiteID == subSiteId).ToList();
                if (!excludedPublicSources.HasItem()) return;
                foreach (var excludedPublicSource in excludedPublicSources)
                {
                    ctx.ExcludedPublicSources.Remove(excludedPublicSource);
                }
                ctx.SaveChanges();
            }
        }

        /// <summary>
        /// Deletes by publisher sso details identifier.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        public void Delete(ICollection<int> companyIds)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var customerPublicSources = ctx.ExcludedPublicSources.Where(x => companyIds.Contains(x.CompID));
                foreach (var customer in customerPublicSources)
                {
                    ctx.ExcludedPublicSources.Remove(customer);
                }
                ctx.SaveChanges();
            }
        }

        /// <summary>
        /// Adds the specified publication title ids.
        /// </summary>
        /// <param name="publicationTitleIds">The publication title ids.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="subSiteId">The sub site identifier.</param>
        public void Add(ICollection<int> publicationTitleIds, int companyId, int subSiteId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                foreach (var excludedPublicSource in publicationTitleIds.Select(publicationTitleId => new Entity.ExcludedPublicSource
                    {
                        CompID = companyId,
                        PubTitleID = publicationTitleId,
                        SiteID = subSiteId
                    }))
                {
                    ctx.ExcludedPublicSources.Add(excludedPublicSource);
                }
                ctx.SaveChanges();
            }
        }

        /// <summary>
        /// Get excluded publisher source details
        /// </summary>
        /// <param name="companyId"></param>
        /// <returns>
        /// Returns excluded public source details
        /// </returns>
        public ICollection<ExcludedPublicSourceDTO> GetExcludedPublicSourceDetails(int companyId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.ExcludedPublicSources.Join(ctx.PublicationTitles, excludedPublicSources => excludedPublicSources.PubTitleID, publicationTitle => publicationTitle.ID, (excludedPublicSources, publicationTitle) => new {excludedPublicSources, publicationTitle}).Where(x => x.excludedPublicSources.CompID == companyId).Select(x =>
                    new ExcludedPublicSourceDTO
                    {
                        PublicationTitleName = x.publicationTitle.Name,
                        DisplayCode = x.publicationTitle.Displaycode
                    }).ToList();
            }
        }

        #endregion
    }
}
