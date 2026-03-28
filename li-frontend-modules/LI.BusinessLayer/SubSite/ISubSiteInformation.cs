using LI.Data.Entity.DTO;
using System.Collections.Generic;

namespace LI.BusinessLayer.SubSite
{
    /// <summary>
    /// Interface for the sub site information.
    /// </summary>
    public interface ISubSiteInformation
    {
        /// <summary>
        /// Gets all sub sites.
        /// </summary>
        /// <returns>
        /// Returns list sub site information
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        ICollection<Model.BusinessModel.SubSite.SubSiteInformation> GetAllSubSites();
        
        /// <summary>
        /// Gets the default site.
        /// </summary>
        /// <returns>
        /// Returns Site information DTO
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        SiteInformationDTO GetDefaultSite();

        /// <summary>
        /// Gets the site by code.
        /// </summary>
        /// <param name="subSiteCode">The code.</param>
        /// <returns>
        /// Returns Site information DTO
        /// </returns>
        SiteInformationDTO GetSiteByCode(string subSiteCode);

        /// <summary>
        /// Gets the site by identifier.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>
        /// Returns Site information DTO
        /// </returns>
        SiteInformationDTO GetSiteById(int id);

        /// <summary>
        /// Determines whether specified code is default site.
        /// </summary>
        /// <param name="subSiteCode">The code.</param>
        /// <returns>
        /// return true if it's a default site code otherwise, return false.
        /// </returns>
        bool IsDefaultSite(string subSiteCode);
        
        /// <summary>
        /// Gets the site name by code.
        /// </summary>
        /// <param name="code">The code.</param>
        /// <returns>
        /// Returns site name
        /// </returns>
        string GetSiteNameByCode(string code);
    }
}