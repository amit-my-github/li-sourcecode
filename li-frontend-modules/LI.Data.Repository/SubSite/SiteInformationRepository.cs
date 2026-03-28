using LI.Data.Entity.DTO;
using LI.Data.Framework;
using System.Collections.Generic;
using System.Linq;

namespace LI.Data.Repository.SubSite
{
    /// <summary>
    /// Site information repository class
    /// </summary>
    public class SiteInformationRepository : ISiteInformationRepository
    {
        #region Methods

        /// <summary>
        /// Gets the sub sites.
        /// </summary>
        /// <returns>
        /// Returns sub sites
        /// </returns>
        public ICollection<SiteInformationDTO> GetSubSites()
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.SiteInformations.OrderBy(s => s.Name).Select(s => new SiteInformationDTO
                {
                    ID = s.ID,
                    Name = s.Name,
                    Code = s.Code,
                    DefaultTheme = s.DefaultTheme,
                    IsDefault = s.IsDefault
                }).ToList();
            }
        }
        
        #endregion
    }
}