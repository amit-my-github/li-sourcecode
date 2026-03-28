using LI.Data.Entity;
using System.Collections.Generic;

namespace LI.Data.Repository.PersonalHomepage
{
    /// <summary>
    /// Interface for the home page awareness.
    /// </summary>
    public interface IHomepageAwarenessRepository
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
        /// Deletes the specified user identifier.
        /// Employee is moved to another company
        /// Delete all previous company-alert access 
        /// Delete home page alert
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>Retruns true if successfully deleted data else false.</returns>
        bool Delete(int userId);

        /// <summary>
        /// Deletes the by department.
        /// Employee is moved to another dept. of the same company
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="department">The department.</param>
        void DeleteByDepartment(int userId, string department);

        /// <summary>
        /// Deletes by company identifier.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        void DeleteByCompanyId(ICollection<int> companyIds);

        /// <summary>
        /// Removes the unpinned homepage awareness suggestion.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        void RemoveUnpinnedHomepageAwarenessSuggestion(int userId);

        /// <summary>
        /// Determines whether is pinned awareness exist on homepage the specified user identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="awarenessId">The awareness identifier.</param>
        /// <returns>Return true if alert is pinned on php else false.</returns>
        bool IsPinnedAwarenessExistOnHomepage(int userId, int awarenessId);

        /// <summary>
        /// Deletes by custom filter identifier.
        /// </summary>
        /// <param name="customFilterId">The custom filter identifier.</param>
        void DeleteByCustomFilterId(int customFilterId);

        /// <summary>
        /// Deletes the by custom filter identifier.
        /// </summary>
        /// <param name="profileId">The profile identifier.</param>
        /// <param name="userId">The user identifier.</param>
        void DeleteByCustomFilterId(int profileId, int userId);

        /// <summary>
        /// Adds the awareness on homepage.
        /// </summary>
        /// <param name="homepageAwareness">The homepage awareness.</param>
        void AddAwarenessOnHomepage(HomepageAwareness homepageAwareness);

        /// <summary>
        /// Gets the selected awareness item user identifier list.
        /// </summary>
        /// <param name="awarenessId">The awareness identifier.</param>
        /// <param name="awarenessType">Type of the awareness.</param>
        /// <returns>
        /// Return userid list
        /// </returns>
        ICollection<int> GetSelectedAwarenessItemUserIdList(int awarenessId, string awarenessType);

        /// <summary>
        /// Adds the awareness on homepage from template.
        /// </summary>
        /// <param name="userIds">The userIds identifier.</param>
        /// <param name="awarenessId">The awareness identifier.</param>
        /// <param name="awarenessType">Type of the awareness.</param>
        /// <param name="maxLimitForAwareness">The maximum limit for awareness.</param>
        /// <returns>
        /// Return userIds
        /// </returns>
        ICollection<int> AddAwarenessOnHomepageFromTemplate(ICollection<int> userIds, int awarenessId, string awarenessType, int maxLimitForAwareness);

        /// <summary>
        /// Deletes the homepage awareness.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        void DeleteHomepageAwareness(int userId);

        /// <summary>
        /// Changes the pinned awareness status of personal homepage.
        /// </summary>
        /// <param name="pinnedUnpinnedAwarenessFromHomepageRequest">The pinned unpinned awareness from homepage request.</param>
        void ChangePinnedAwarenessStatusOfPersonalHomepage(HomepageAwareness pinnedUnpinnedAwarenessFromHomepageRequest);

        /// <summary>
        /// Gets the un pinned awareness item count for user.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="type">The type.</param>
        /// <returns>
        /// Return the unpinned count.
        /// </returns>
        int GetUnpinnedAwarenessItemCountForUser(int userId, string type);

        /// <summary>
        /// Determines whether is awareness exist on homepage
        /// </summary>
        /// <param name="awarenessId">The awareness identifier.</param>
        /// <param name="awarenessType">Type of the awareness.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns true if awareness exists on homepage else false
        /// </returns>
        bool IsAwarenessExistOnHomepage(int awarenessId, string awarenessType, int userId);

        /// <summary>
        /// Updates the awareness on homepage.
        /// </summary>
        /// <param name="homepageAwareness">The homepage awareness.</param>
        /// <param name="isEditAwarenessOnHomepage">if set to <c>true</c> is edit awareness on homepage.</param>
        void UpdateAwarenessOnHomepage(HomepageAwareness homepageAwareness, bool isEditAwarenessOnHomepage);

        /// <summary>
        /// Updates the unpinned item.
        /// </summary>
        /// <param name="homepageAwareness">The homepage awareness.</param>
        void UpdateUnpinnedItem(HomepageAwareness homepageAwareness);

        /// <summary>
        /// Determines whether [is un pinned awareness deleted] [the specified homepage awareness].
        /// </summary>
        /// <param name="homepageAwareness">The homepage awareness.</param>
        /// <returns>
        /// Returns the status of deleted awareness exist or not.
        /// </returns>
        bool IsUnpinnedAwarenessDeleted(HomepageAwareness homepageAwareness);

        /// <summary>
        /// Removes the unused unpinned awareness items.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>Returns the list of all removal homepage awareness Ids.</returns>
        ICollection<int> RemoveUnusedUnpinnedAwarenessItems(int userId);

        /// <summary>
        /// Gets the custom filters count for user.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns already added custom filters count
        /// </returns>
        int GetCustomFiltersCountForUser(int userId);

        /// <summary>
        /// Gets the homepage awareness count.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns the homepage awareness count.
        /// </returns>
        int GetHomepageAwarenessCount(int userId);

        /// <summary>
        /// Gets the pinned custom filter count for user.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns pinned custom filter count for user.
        /// </returns>
        int GetPinnedCustomFilterCountForUser(int userId);

        /// <summary>
        /// Deletes the alert from homepage awareness.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        /// <param name="userId">The user identifier.</param>
        void DeleteAlertFromHomepageAwareness(int alertId, int userId);

        /// <summary>
        /// Deletes the homepage awareness by alert identifier.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        void DeleteHomepageAwarenessByAlertId(int alertId);

        /// <summary>
        /// Deletes by user identifier.
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        void DeleteByUserId(ICollection<int> userIds);

        /// <summary>
        /// Gets the pinned homepage item identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="customFilterId">The custom filter identifier.</param>
        /// <param name="awarenessType">Type of the awareness.</param>
        /// <returns>
        /// Returns id of pinned item on homepage.
        /// </returns>
        int GetPinnedHomepageItemId(int userId, int customFilterId, string awarenessType);

        #endregion
    }
}