using LI.Data.Entity.DTO;
using System.Collections.Generic;

namespace LI.Data.Repository.SubSite
{
    /// <summary>
    /// Interface for site information repository
    /// </summary>
    public interface ISiteInformationRepository
    {
        #region Methods

        /// <summary>
        /// Gets the sub sites.
        /// </summary>
        /// <returns>
        /// Returns sub sites
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        ICollection<SiteInformationDTO> GetSubSites();
        
        #endregion
    }
}