using LI.Data.Entity.DTO;
using System.Collections.Generic;

namespace LI.Data.Repository.AccessCode
{
    /// <summary>
    /// Interface for the site access code mapping repository.
    /// </summary>
    public interface ISiteAccessCodeMappingRepository
    {
        #region Methods

        /// <summary>
        /// Gets the site access code mapping.
        /// </summary>
        /// <returns>
        /// Returns site access code mapping information
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        ICollection<SiteAccessCodeMappingDTO> GetSiteAccessCodeMapping();

        /// <summary>
        /// Gets the access code sub site mapping data.
        /// </summary>
        /// <returns>
        /// Returns access code subsite mapping data.
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        ICollection<Entity.SiteAccessCodeMapping> GetAccessCodeSubSiteMappingData();

        /// <summary>
        /// Adds the specified site access code mappings.
        /// </summary>
        /// <param name="siteAccessCodeMappings">The site access code mappings.</param>
        void Add(ICollection<Entity.SiteAccessCodeMapping> siteAccessCodeMappings);

        /// <summary>
        /// Deletes the specified site access code mappings.
        /// </summary>
        /// <param name="siteAccessCodeMappings">The site access code mappings.</param>
        void Delete(ICollection<Entity.SiteAccessCodeMapping> siteAccessCodeMappings);

        #endregion
    }
}