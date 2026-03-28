using LI.Data.Entity;
using LI.Data.Entity.DTO;
using System.Collections.Generic;

namespace LI.Data.Repository.PersonalHomepageTemplate
{
    /// <summary>
    /// Interface for custom link repository
    /// </summary>
    public interface IHomepageTemplateCustomLinkRepository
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
        /// Saves the specified homepage custom link.
        /// </summary>
        /// <param name="homepageCustomLink">The homepage custom link.</param>
        void Save(HomepageTemplateCustomLink homepageCustomLink);

        /// <summary>
        /// Gets the homepage template Rss list.
        /// </summary>
        /// <param name="homepageTemplateId">The homepage template identifier.</param>
        /// <returns>
        /// Return Homepage template customFilter DTO list with alert data
        /// </returns>
        ICollection<HomepageTemplateCustomLinkDTO> GetCustomLinks(int? homepageTemplateId);

        /// <summary>
        /// Deletes the homepage template custom link.
        /// </summary>
        /// <param name="id">The homepage template custom link identifier.</param>
        void Delete(long id);

        /// <summary>
        /// Gets the count by template id identifier.
        /// </summary>
        /// <param name="homepageTemplateId">The user identifier.</param>
        /// <returns>Returns the total number of custom links saved with respect to the user identifier</returns>
        int GetCountByTemplateId(int? homepageTemplateId);

        /// <summary>
        /// Deletes by company identifier.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        void DeleteByCompanyId(ICollection<int> companyIds);

        /// <summary>
        /// Deletes the by user identifier.
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        void DeleteByUserId(ICollection<int> userIds);

        #endregion
    }
}
