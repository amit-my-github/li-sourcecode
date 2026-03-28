using LI.Data.Entity.DTO;
using System.Collections.Generic;

namespace LI.Data.Repository.Content
{
    /// <summary>
    /// Interface for the SiteStatistics class.
    /// </summary>
    public interface ISiteStatisticsRepository
    {
        /// <summary>
        /// Gets the site statistics.
        /// </summary>
        /// <returns>
        /// Returns site statistics
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        ICollection<SiteStatisticDTO> GetSiteStatistics();
    }
}