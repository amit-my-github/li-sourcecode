using LI.Data.Entity;
using System.Collections.Generic;

namespace LI.Data.Repository.PersonalHomepage
{
    /// <summary>
    /// Interface for homepage knowhow filter repository
    /// </summary>
    public interface IHomepageKnowhowFilterRepository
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
        /// Deletes the by user identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        void DeleteByUserId(int userId);

        /// <summary>
        /// Deletes the by user identifier.
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        void DeleteByUserId(ICollection<int> userIds);

        /// <summary>
        /// Deletes the by filter identifier.
        /// </summary>
        /// <param name="filterId">The filter identifier.</param>
        /// <param name="userId">The user identifier.</param>
        void DeleteByFilterId(long filterId, int userId);

        /// <summary>
        /// Determines whether filter is already exist to the specified user identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="filter">The filter.</param>
        /// <param name="filterId">The filter identifier.</param>
        /// <returns>True, if already exist; otherwise, false.</returns>
        bool IsAlreadyExist(int userId, string filter, long filterId);

        /// <summary>
        /// Gets the filter count by user identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>Returns the count of filters added by user.</returns>
        int GetFilterCountByUserId(int userId);

        /// <summary>
        /// Gets the homepage filters.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>Returns homepage knowhow filters</returns>
        ICollection<HomepageKnowhowFilter> GetHomepageFilters(int userId);

        /// <summary>
        /// Gets the filter.
        /// </summary>
        /// <param name="filterId">The filter identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>Returns filter with all its details.</returns>
        HomepageKnowhowFilter GetFilter(long filterId, int userId);

        /// <summary>
        /// Saves the specified homepage knowhow filter.
        /// </summary>
        /// <param name="homepageKnowhowFilter">The homepage knowhow filter.</param>
        void Save(HomepageKnowhowFilter homepageKnowhowFilter);

        /// <summary>
        /// Deletes the by company identifier.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        void DeleteByCompanyId(ICollection<int> companyIds);

        /// <summary>
        /// Updates the visited date.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="filterId">The filter identifier.</param>
        void UpdateVisitedDate(int userId, long filterId);

        #endregion
    }
}