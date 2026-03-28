using LI.Data.Entity.DTO;
using LI.Data.Framework;
using System.Collections.Generic;
using System.Linq;

namespace LI.Data.Repository.Content
{
    /// <summary>
    /// Site Statistics Repository Class.
    /// </summary>
    public class SiteStatisticsRepository : RepositoryBase, ISiteStatisticsRepository
    {
        #region Methods

        /// <summary>
        /// Gets the site statistics.
        /// </summary>
        /// <returns>
        /// Returns site statistics
        /// </returns>
        public ICollection<SiteStatisticDTO> GetSiteStatistics()
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.SiteStatistics.Select(s => new SiteStatisticDTO{ID = s.ID, Name = s.Name, Text = s.Text}).ToList();
            }
        }

        #endregion
    }
}