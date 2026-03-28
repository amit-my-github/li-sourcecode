using LI.Data.Entity;
using LI.Data.Entity.DTO;
using System.Collections.Generic;

namespace LI.Data.Repository.PersonalHomepage
{
    /// <summary>
    /// Interface for the Rss feeds
    /// </summary>
    public interface IHomepageRssFeedRepository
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
        /// Determines whether the specified user identifier's URL already exist
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="urlFeed">The URL feed.</param>
        /// <param name="rssFeedId">The RSS feed identifier.</param>
        /// <returns>
        ///   <c>Return true</c> if URL already exist for the specified user identifier; otherwise <c>false</c>.
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1054:UriParametersShouldNotBeStrings", MessageId = "1#")]
        bool IsUrlAlreadyExist(int userId, string urlFeed, int rssFeedId);

        /// <summary>
        /// Gets the RSS feeds count.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>Return total number of RSS feeds</returns>
        int GetRssFeedsCount(int userId);

        /// <summary>
        /// Save RSS feed 
        /// </summary>
        /// <param name="rssFeedData">The RSS feed identifier.</param>
        void Save(HomepageRssFeed rssFeedData);

        /// <summary>
        /// Delete RSS feed
        /// </summary>
        /// <param name="rssFeedId">The RSS feed identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        ///   <c>Return true</c> if RSS exist for the specified user identifier; otherwise <c>false</c>.
        /// </returns>
        bool DeleteRssFeedById(int rssFeedId, int userId);

        /// <summary>
        /// Update the last checked date of RSS feed.
        /// </summary>
        /// <param name="rssFeedId">The RSS feed identifier.</param>
        void UpdateRssLastCheckOnDate(int rssFeedId);

        /// <summary>
        /// Get all the RSS feeds with respect to userId
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>Return Collections of HomepageRssFeedDTO</returns>
        ICollection<HomepageRssFeedDTO> GetRssFeed(int userId);

        /// <summary>
        /// Gets the RSS feed detail.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="rssFeedId">The RSS feed identifier.</param>
        /// <returns>Returns the detail of RSS feed w.r.t user identifier and RSS feed identifier</returns>
        HomepageRssFeedDTO GetRssFeedDetail(int userId ,int rssFeedId );

        /// <summary>
        /// Deletes the RSS feeds by user identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        void DeleteRssFeedsByUserId(int userId);

        /// <summary>
        /// Deletes the RSS feeds by user identifier.
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        void DeleteRssFeedsByUserId(ICollection<int> userIds);

        /// <summary>
        /// Deletes the RSS feeds by company identifier.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        void DeleteRssFeedsByCompanyId(ICollection<int> companyIds);

        /// <summary>
        /// Adds the rss link on homepage from template.
        /// </summary>
        /// <param name="userIds">The userIds identifier.</param>
        /// <param name="feedUrl">The FeedUrl identifier.</param>
        /// <param name="maxFeed">The MaxFeed identifier.</param>
        /// <param name="name">The MaxFeed identifier.</param>
        /// <param name="maxLimitForRss">The maximum limit for rss.</param>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1054:UriParametersShouldNotBeStrings", MessageId = "1#")]
        void AddRssLinkOnHomepageFromTemplate(ICollection<int> userIds, string feedUrl, int maxFeed, string name, int maxLimitForRss);

        /// <summary>
        /// Updates the last failure of RSS feed.
        /// </summary>
        /// <param name="rssFeedId">The RSS feed identifier.</param>
        void UpdateRssLastFailure(int rssFeedId);

        /// <summary>
        /// Resets the RSS failure.
        /// </summary>
        /// <param name="rssFeedId">The RSS feed identifier.</param>
        void ResetRssFailure(int rssFeedId);

        /// <summary>
        /// Gets the failure count.
        /// </summary>
        /// <param name="rssFeedId">The RSS feed identifier.</param>
        /// <returns>
        /// Returns failure count.
        /// </returns>
        int GetFailureCount(int rssFeedId);

        /// <summary>
        /// Disables the RSS feed.
        /// </summary>
        /// <param name="rssFeedId">The RSS feed identifier.</param>
        void DisableRssFeed(int rssFeedId);

        #endregion
    }
}