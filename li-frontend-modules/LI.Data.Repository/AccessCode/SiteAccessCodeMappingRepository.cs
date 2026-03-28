using LI.Data.Entity;
using LI.Data.Entity.DTO;
using LI.Data.Framework;
using System.Collections.Generic;
using System.Linq;

namespace LI.Data.Repository.AccessCode
{
    /// <summary>
    /// Site access code mapping repository class
    /// </summary>
    /// <seealso cref="RepositoryBase" />
    /// <seealso cref="ISiteAccessCodeMappingRepository" />
    public class SiteAccessCodeMappingRepository : RepositoryBase, ISiteAccessCodeMappingRepository
    {
        #region Methods

        /// <summary>
        /// Gets the site access code mapping.
        /// </summary>
        /// <returns>
        /// Returns site access code mapping information
        /// </returns>
        public ICollection<SiteAccessCodeMappingDTO> GetSiteAccessCodeMapping()
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.SiteAccessCodeMappings.Join(ctx.SiteInformations, scm => scm.SiteID, siteInfo => siteInfo.ID, (siteInfo, scm) => new { SiteInformation = siteInfo, SiteAccessCodeMapping = scm }).Select(x => new SiteAccessCodeMappingDTO { Code = x.SiteAccessCodeMapping.Code, AccessCodeID = x.SiteInformation.AccessCodeID }).ToList();
            }
        }

        /// <summary>
        /// Gets the access code sub site mapping data.
        /// </summary>
        /// <returns>
        /// Returns access code sub-site mapping data.
        /// </returns>
        public ICollection<SiteAccessCodeMapping> GetAccessCodeSubSiteMappingData()
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.SiteAccessCodeMappings.Join(ctx.SiteInformations, scm => scm.SiteID, siteInfo => siteInfo.ID, (scm, siteInfo) => new {SiteAccessCodeMapping = scm, SiteInformation = siteInfo}).Select(s => s.SiteAccessCodeMapping).ToList();
            }
        }

        /// <summary>
        /// Adds the specified site access code mappings.
        /// </summary>
        /// <param name="siteAccessCodeMappings">The site access code mappings.</param>
        public void Add(ICollection<SiteAccessCodeMapping> siteAccessCodeMappings)
        {
            if (siteAccessCodeMappings != null && siteAccessCodeMappings.Count > 0)
            {
                using (var ctx = new LegalIntelligenceEntitiesExtended())
                {
                    foreach (var siteAccessCodeMapping in siteAccessCodeMappings)
                    {
                        ctx.SiteAccessCodeMappings.Add(siteAccessCodeMapping);
                        ctx.SaveChanges();
                    }
                }
            }
        }

        /// <summary>
        /// Deletes the specified site access code mappings.
        /// </summary>
        /// <param name="siteAccessCodeMappings">The site access code mappings.</param>
        public void Delete(ICollection<SiteAccessCodeMapping> siteAccessCodeMappings)
        {
            if (siteAccessCodeMappings != null && siteAccessCodeMappings.Count > 0)
            {
                using (var ctx = new LegalIntelligenceEntitiesExtended())
                {
                    foreach (var siteAccessCodeMapping in siteAccessCodeMappings)
                    {
                        var siteAccessCodeMappingData = ctx.SiteAccessCodeMappings.FirstOrDefault(x => x.AccessCodeID == siteAccessCodeMapping.AccessCodeID && x.SiteID == siteAccessCodeMapping.SiteID);
                        if (siteAccessCodeMappingData != null)
                        {
                            ctx.SiteAccessCodeMappings.Remove(siteAccessCodeMappingData);
                            ctx.SaveChanges();
                        }
                    }
                }
            }
        }

        #endregion
    }
}