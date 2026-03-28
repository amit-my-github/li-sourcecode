using LI.Data.Entity.DTO;
using System.Collections.Generic;

namespace LI.BusinessLayer.Cache
{
    /// <summary>
    /// Interface for the site information cache.
    /// </summary>
    /// <seealso cref="IBusinessBase" />
    public interface ISiteInformationCache : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Gets all sites.
        /// </summary>
        /// <returns>
        /// Returns sites
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        ICollection<SiteInformationDTO> GetAllSites();

        /// <summary>
        /// Gets the default site.
        /// </summary>
        /// <returns>
        /// Returns Site information
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        SiteInformationDTO GetDefaultSite();

        /// <summary>
        /// Gets the site by code.
        /// </summary>
        /// <param name="code">The code.</param>
        /// <returns>
        /// Returns Site information
        /// </returns>
        SiteInformationDTO GetSiteByCode(string code);

        /// <summary>
        /// Gets the site by identifier.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>
        /// Returns Site information
        /// </returns>
        SiteInformationDTO GetSiteById(int id);

        /// <summary>
        /// Determines whether the specified code is default site.
        /// </summary>
        /// <param name="code">The code.</param>
        /// <returns>
        ///   <c>true</c> if the specified code is default site; otherwise, <c>false</c>.
        /// </returns>
        bool IsDefaultSite(string code);

        /// <summary>
        /// Gets the site name by code.
        /// </summary>
        /// <param name="code">The code.</param>
        /// <returns>
        /// Returns site name
        /// </returns>
        string GetSiteNameByCode(string code);

        /// <summary>
        /// Expires cache.
        /// </summary>
        void Expire();

        #endregion
    }
}
