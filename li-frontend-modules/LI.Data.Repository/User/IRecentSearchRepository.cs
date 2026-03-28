using LI.Data.Entity;
using System.Collections.Generic;

namespace LI.Data.Repository.User
{
    /// <summary>
    /// Interface for the recent search repository.
    /// </summary>
    public interface IRecentSearchRepository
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
        /// Gets the recent search by user identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="recordLimit">The record limit.</param>
        /// <returns>
        /// Returns list of recent search term userwise
        /// </returns>
        List<RecentSearch> GetRecentSearchByUserId(int userId, int recordLimit);

        /// <summary>
        /// Deletes the recent searches.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        void DeleteRecentSearches(int userId);

        /// <summary>
        /// Deletes by company identifier.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        void DeleteByCompanyId(ICollection<int> companyIds);
        
        /// <summary>
        /// Gets the recent searches.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>Returns the lit of recent search</returns>
        ICollection<RecentSearch> GetRecentSearches(int userId);

        /// <summary>
        /// Updates the duplicate search.
        /// </summary>
        /// <param name="id">The identifier.</param>
        void UpdateDuplicateSearch(int id);

        /// <summary>
        /// Updates the oldest search.
        /// </summary>
        /// <param name="recentSearch">The recent search.</param>
        void UpdateOldestSearch(RecentSearch recentSearch);

        /// <summary>
        /// Saves the specified recent search.
        /// </summary>
        /// <param name="recentSearch">The recent search.</param>
        void Save(RecentSearch recentSearch);

        /// <summary>
        /// Deletes the oldest search.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="maximumSearch">The maximum search.</param>
        void DeleteOldestSearch(int userId, int maximumSearch);

        /// <summary>
        /// Gets the recent search suggestions by user identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="searchText">The search text.</param>
        /// <param name="recordLimit">The record limit.</param>
        /// <returns>Returns the list of recent search suggestions</returns>
        ICollection<string> GetRecentSearchSuggestionsByUserId(int userId, string searchText, int recordLimit);

        #endregion
    }
}