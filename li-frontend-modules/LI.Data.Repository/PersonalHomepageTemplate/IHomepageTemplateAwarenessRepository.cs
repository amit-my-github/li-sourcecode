using LI.Data.Entity;
using LI.Data.Entity.DTO;
using System.Collections.Generic;
using System.Data;

namespace LI.Data.Repository.PersonalHomepageTemplate
{
    /// <summary>
    /// Interface for homepage template awareness repository
    /// </summary>
    public interface IHomepageTemplateAwarenessRepository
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
        /// Adds the homepage template awareness.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        void AddHomepageTemplateAwareness(HomepageTemplateAwareness requestData);

        /// <summary>
        /// Deletes the homepage template awareness.
        /// </summary>
        /// <param name="homepageTemplateAwarenessId">The homepage template awareness identifier.</param>
        void DeleteHomepageTemplateAwareness(int homepageTemplateAwarenessId);

        /// <summary>
        /// Gets the homepage template awareness list.
        /// </summary>
        /// <param name="homepageTemplateId">The homepage template identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Return Homepage template awareness DTO list with alert data
        /// </returns>
        ICollection<HomepageTemplateAwarenessDTO> GetHomepageTemplateAwarenessList(int homepageTemplateId, int companyId);

        /// <summary>
        /// Gets the add to homepage template awareness list by li admin user.
        /// </summary>
        /// <param name="homepageTemplateRequest">The homepage template request.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="siteId">The site identifier.</param>
        /// <returns>
        /// Returns alert name and id in dataset which are accessible for li admin user
        /// </returns>
        DataSet GetAddToHomepageTemplateAwarenessListByLiAdminUser(HomepageTemplateDTO homepageTemplateRequest, int userId, int siteId);

        /// <summary>
        /// Gets the add to homepage template awareness list by company admin user.
        /// </summary>
        /// <param name="homepageTemplateRequest">The homepage template request.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="siteId">The site identifier.</param>
        /// <returns>
        /// Returns alert name and id in dataset which are accessible for company admin user
        /// </returns>
        DataSet GetAddToHomepageTemplateAwarenessListByCompanyAdminUser(HomepageTemplateDTO homepageTemplateRequest, int userId, int siteId);

        /// <summary>
        /// Gets the add to homepage template custom filter list by company admin user.
        /// </summary>
        /// <param name="homepageTemplateRequest">The homepage template request.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="siteId">The site identifier.</param>
        /// <returns>
        /// Returns customfilter name and id in dataset which are accessible for company admin user
        /// </returns>
        DataSet GetAddToHomepageTemplateCustomFilterListByCompanyAdminUser(HomepageTemplateDTO homepageTemplateRequest, int userId, int siteId);

        /// <summary>
        /// Gets the added homepage template awareness count.
        /// </summary>
        /// <param name="homepageTemplateId">The homepage template identifier.</param>
        /// <returns>
        /// Returns homepage template awareness count by homepage template id
        /// </returns>
        int GetAddedHomepageTemplateAwarenessCount(int homepageTemplateId);

        /// <summary>
        /// Gets the add to awareness count.
        /// </summary>
        /// <param name="awarenessIds">The awareness ids.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns awareness count
        /// </returns>
        int GetAddToAwarenessCount(ICollection<int> awarenessIds, int companyId);

        /// <summary>
        /// Gets the delete awareness count check.
        /// </summary>
        /// <param name="awarenessIds">The awareness ids.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="homepageTemplateAwarenessId">The homepage template awareness identifier.</param>
        /// <returns>
        /// Returns awareness count
        /// </returns>
        int GetDeleteAwarenessCountCheck(ICollection<int> awarenessIds, int companyId, int homepageTemplateAwarenessId);

        /// <summary>
        /// Gets the add to custom filter count.
        /// </summary>
        /// <param name="awarenessIds">The awareness ids.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns custom filter count
        /// </returns>
        int GetAddToCustomFilterCount(ICollection<int> awarenessIds, int companyId);

        /// <summary>
        /// Gets the delete custom filter count check.
        /// </summary>
        /// <param name="awarenessIds">The awareness ids.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="homepageTemplateAwarenessId">The homepage template awareness identifier.</param>
        /// <returns>
        /// Returns custom filter count
        /// </returns>
        int GetDeleteCustomFilterCountCheck(ICollection<int> awarenessIds, int companyId, int homepageTemplateAwarenessId);

        /// <summary>
        /// Deletes by company identifier.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        void DeleteByCompanyId(ICollection<int> companyIds);

        /// <summary>
        /// Deletes by custom filter identifier.
        /// </summary>
        /// <param name="customFilterId">The custom filter identifier.</param>
        void DeleteByCustomFilterId(int customFilterId);

        /// <summary>
        /// Deletes the by alert identifier.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        void DeleteByAlertId(int alertId);

        /// <summary>
        /// Adds the homepage template customFilter.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        void CustomFilter(HomepageTemplateAwareness requestData);

        /// <summary>
        /// Gets the added homepage template awareness count.
        /// </summary>
        /// <param name="homepageTemplateId">The homepage template identifier.</param>
        /// <returns>
        /// Returns homepage template customFilter count by homepage template id
        /// </returns>
        int GetCustomFilterCount(int homepageTemplateId);

        /// <summary>
        /// Gets the homepage template customFilter list.
        /// </summary>
        /// <param name="homepageTemplateId">The homepage template identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Return Homepage template customFilter DTO list with alert data
        /// </returns>
        ICollection<HomepageTemplateAwarenessDTO> GetHomepageTemplateCustomFilters(int homepageTemplateId, int companyId);

        /// <summary>
        /// Adds the homepage template customFilter.
        /// </summary>
        /// <param name="id">The request data.</param>
        void DeleteCustomFilter(int id);

        /// <summary>
        /// Gets the add to homepage template custom filter list by li admin user.
        /// </summary>
        /// <param name="homepageTemplateRequest">The homepage template request.</param>
        /// <param name="siteId">The site identifier.</param>
        /// <returns>
        /// Returns customfilter name and id in dataset which are accessible for li admin user
        /// </returns>
        DataSet GetCustomFiltersByLiAdmin(HomepageTemplateDTO homepageTemplateRequest, int siteId);

        /// <summary>
        /// Gets the added homepage template awareness count.
        /// </summary>
        /// <param name="homepageTemplateId">The homepage template identifier.</param>
        /// <returns>
        /// Returns homepage template awareness count by homepage template id
        /// </returns>
        int GetAddedHomepageTemplateCustomFilterCount(int homepageTemplateId);

        /// <summary>
        /// Gets the homepage template alert list.
        /// </summary>
        /// <param name="homepageTemplateId">The homepage template identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Return Homepage template alert DTO list with alert data
        /// </returns>
        ICollection<HomepageTemplateAwarenessDTO> GetHomepageTemplateAlertList(int homepageTemplateId, int companyId);

        /// <summary>
        /// Gets the added homepage template awareness count.
        /// </summary>
        /// <param name="homepageTemplateId">The homepage template identifier.</param>
        /// <param name="type">The homepage template identifier.</param>
        /// <returns>
        /// Returns homepage template awareness count by homepage template id
        /// </returns>
        int GetHomepageTemplateAwarenessCount(int homepageTemplateId, string type);

        /// <summary>
        /// Deletes the by user identifier.
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        void DeleteByUserId(ICollection<int> userIds);

        #endregion
    }
}
