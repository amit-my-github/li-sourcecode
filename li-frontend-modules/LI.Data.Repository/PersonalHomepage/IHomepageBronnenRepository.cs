using LI.Data.Entity;
using LI.Data.Entity.DTO;
using System;
using System.Collections.Generic;

namespace LI.Data.Repository.PersonalHomepage
{

    /// <summary>
    /// Interface for the homepage source repository.
    /// </summary>
    public interface IHomepageBronnenRepository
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
        /// Gets the added source on homepage count.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="siteId">The site identifier.</param>
        /// <returns>
        /// Return source count which are added to personal home page
        /// </returns>
        int GetAddedSourceOnHomepageCount(int userId, int siteId);

        /// <summary>
        /// Determines whether source already exist with the specified user identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="sourceIds">The sources identifier.</param>
        /// <param name="siteId">The site identifier.</param>
        /// <returns>
        /// Return true if source exist else return false
        /// </returns>
        ICollection<int> CheckSourcesAlreadyExist(int userId, ICollection<int> sourceIds, int siteId);

        /// <summary>
        /// Adds the source on homepage.
        /// </summary>
        /// <param name="sourceData">The source data.</param>
        void AddSourceOnHomepage(HomepageBronnen sourceData);

        /// <summary>
        /// Adds the source on homepage from template.
        /// </summary>
        /// <param name="userIds">The userIds identifier.</param>
        /// <param name="sourceId">The source identifier.</param>
        /// <param name="siteId">The site identifier.</param>
        /// <param name="maxLimitForSource">The maximum limit for source.</param>
        void AddSourceOnHomepageFromTemplate(ICollection<int> userIds, int sourceId, int siteId, int maxLimitForSource);

        /// <summary>
        /// Gets the homepage bronnen.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="siteId">The site identifier.</param>
        /// <param name="maximumLimit">The maximum limit.</param>
        /// <returns>Returns the list of homepage bronnen.</returns>
        List<HomepageBronnenDTO> GetHomepageBronnen(int userId, int siteId, int maximumLimit);

        /// <summary>
        /// changed pinned dossier status.
        /// </summary>
        /// <param name="homepageBronnen">The homepage bronnen.</param>
        /// <param name="subSiteId">The sub site identifier.</param>
        void ChangePinnedSourceStatusOfPersonalHomepage(HomepageBronnen homepageBronnen, int subSiteId);

        /// <summary>
        /// Gets the un pinned added source on homepage count.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="siteId">The site identifier.</param>
        /// <returns>
        /// Return source count which are added to personal home page
        /// </returns>
        int GetUnpinnedAddedSourceOnHomepageCount(int userId, int siteId);

        /// <summary>
        /// Updates the source on homepage.
        /// </summary>
        /// <param name="sourceData">The source data.</param>
        void UpdateSource(HomepageBronnen sourceData);

        /// <summary>
        /// Determines whether source already exist with the specified user identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="sourceId">The source identifier.</param>
        /// <param name="siteId">The site identifier.</param>
        /// <returns>
        /// Return true if source exist else return false
        /// </returns>
        bool IsSourceAlreadyExistBySiteId(int userId, int sourceId, int siteId);

        /// <summary>
        /// Updates the unpinned item.
        /// </summary>
        /// <param name="homepageBronnen">The homepage bronnen.</param>
        /// <param name="subSiteId">The sub site identifier.</param>
        void UpdateUnpinnedItem(HomepageBronnen homepageBronnen, int subSiteId);

        /// <summary>
        /// Removes the unpinned homepage bronnen suggestion.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        void RemoveUnpinnedHomepageBronnenSuggestion(int userId);

        /// <summary>
        /// Determines whether [is un pinned bronnen deleted] [the specified homepage bronnen].
        /// </summary>
        /// <param name="homepageBronnen">The homepage bronnen.</param>
        /// <returns>
        /// Returns the status of deleted bronnen exist or not.
        /// </returns>
        bool IsUnpinnedBronnenDeleted(HomepageBronnen homepageBronnen);

        /// <summary>
        /// Removes the unused unpinned source items.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="siteId">The site identifier.</param>
        /// <returns>
        /// Returns the list of all removal homepage source Ids.
        /// </returns>
        ICollection<int> RemoveUnusedUnpinnedSourceItems(int userId, int siteId);

        /// <summary>
        /// Deletes the bronnen by user identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        void DeleteBronnenByUserId(int userId);

        /// <summary>
        /// Deletes the bronnen by user identifier.
        /// </summary>
        /// <param name="userIds">The company ids.</param>
        void DeleteBronnenByUserId(ICollection<int> userIds);

        /// <summary>
        /// Deletes the bronnen by company identifier.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        void DeleteBronnenByCompanyId(ICollection<int> companyIds);

        /// <summary>
        /// Updates the last search date of source.
        /// </summary>
        /// <param name="sourceData">The source data.</param>
        void UpdateLastSearchDateOfSource(HomepageBronnen sourceData);

        /// <summary>
        /// Gets the homepage pinned source identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="titleId">The title identifier.</param>
        /// <param name="siteId">The site identifier.</param>
        /// <returns>Returns the source id of pinned source on homepage.</returns>
        int GetHomepagePinnedSourceId(int userId, int titleId, int siteId);

        /// <summary>
        /// Gets the last search date.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="titleId">The title identifier.</param>
        /// <param name="subSiteId">The sub site identifier.</param>
        /// <returns>
        /// Returns last search date.
        /// </returns>
        DateTime? GetLastSearchDate(int userId, int titleId, int subSiteId);

        #endregion
    }
}