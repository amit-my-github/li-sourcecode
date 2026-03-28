using LI.Data.Entity;
using LI.Data.Entity.DTO;
using System.Collections.Generic;

namespace LI.Data.Repository.PersonalHomepageTemplate
{
    /// <summary>
    /// Interface for homepage template source repository
    /// </summary>
    public interface IHomepageTemplateSourceRepository
    {
        #region Properties

        /// <summary>
        /// Gets or sets the connection string.
        /// </summary>
        /// <value>
        /// The connection string.
        /// </value>
        string ConnectionString { get; set; }

        #endregion

        #region Methods

        /// <summary>
        /// Adds the homepage template source.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        void AddHomepageTemplateSource(HomepageTemplateSource requestData);

        /// <summary>
        /// Deletes the homepage template source.
        /// </summary>
        /// <param name="titleId">The title identifier.</param>
        /// <param name="homepageTemplateId">The homepage template identifier.</param>
        /// <param name="siteId">The site identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        void DeleteHomepageTemplateSource(int titleId, int homepageTemplateId, int siteId, int companyId);

        /// <summary>
        /// Gets the homepage template source list.
        /// </summary>
        /// <param name="titleIds">The title ids.</param>
        /// <param name="homepageTemplateId">The homepage template identifier.</param>
        /// <returns>
        /// Returns Homepage template source DTO list
        /// </returns>
        ICollection<HomepageTemplateSourceDTO> GetHomepageTemplateSourceList(ICollection<int> titleIds, int homepageTemplateId);

        /// <summary>
        /// Gets the title identifier by homepage template identifier.
        /// </summary>
        /// <param name="homepageTemplateId">The homepage template identifier.</param>
        /// <returns>
        /// Return list of title id
        /// </returns>
        ICollection<int> GetTitleIdByHomepageTemplateId(int homepageTemplateId);

        /// <summary>
        /// Gets the homepage template source list by template identifier.
        /// </summary>
        /// <param name="homepageTemplateId">The homepage template identifier.</param>
        /// <returns>
        /// Return list of HomepageTemplateSourceDTO
        /// </returns>
        ICollection<HomepageTemplateSourceDTO> GetHomepageTemplateSourceListByTemplateId(int homepageTemplateId);

        /// <summary>
        /// Gets the source count added on homepage template.
        /// </summary>
        /// <param name="homepageTemplateId">The homepage template identifier.</param>
        /// <returns>
        /// Returns source count from homepage template source table by homepage template id
        /// </returns>
        int GetSourceCountAddedOnHomepageTemplate(int homepageTemplateId);

        /// <summary>
        /// Determines whether source already exist in homepage template source table.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns true if source already exist else return false
        /// </returns>
        bool IsSourceAlreadyExist(HomepageTemplateSource requestData);
        
        /// <summary>
        /// Gets the title ids.
        /// </summary>
        /// <param name="homepageTemplateId">The homepage template identifier.</param>
        /// <param name="siteId">The site identifier.</param>
        /// <returns>
        /// Returns title ids.
        /// </returns>
        ICollection<int> GetTitleIds(int homepageTemplateId, int siteId);

        /// <summary>
        /// Gets the titles information.
        /// </summary>
        /// <param name="homepageTemplateId">The homepage template identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns titles information
        /// </returns>
        ICollection<HomepageTemplateSourceDTO> GetTitlesInformation(int homepageTemplateId, int companyId);

        /// <summary>
        /// Deletes by company identifier.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        void DeleteByCompanyId(ICollection<int> companyIds);
        
        #endregion
    }
}
