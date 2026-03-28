using LI.Data.Entity;
using LI.Data.Entity.DTO;
using System.Collections.Generic;

namespace LI.Data.Repository.PersonalHomepageTemplate
{
    /// <summary>
    /// Interface for the Rss feeds
    /// </summary>
    public interface IHomepageTemplateRssRepository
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
        /// <param name="urlFeed">The URL feed.</param>
        /// <param name="rssFeedId">The RSS feed identifier.</param>
        /// <returns>
        ///   <c>Return true</c> if URL already exist for the specified user identifier; otherwise <c>false</c>.
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1054:UriParametersShouldNotBeStrings", MessageId = "0#")]
        bool IsUrlAlreadyExist(string urlFeed, int? rssFeedId);

        /// <summary>
        /// Gets the RSS feeds count.
        /// </summary>
        /// <param name="homepageTemplateId">The user identifier.</param>
        /// <returns>
        /// Total number of RSS feeds
        /// </returns>
        int GetRssFeedsCount(int? homepageTemplateId);

        /// <summary>
        /// Save RSS feed 
        /// </summary>
        /// <param name="rssFeedData">The RSS feed identifier.</param>
        void Save(HomepageTemplateRssFeed rssFeedData);

        /// <summary>
        /// Gets the homepage template Rss list.
        /// </summary>
        /// <param name="homepageTemplateId">The homepage template identifier.</param>
        /// <returns>
        /// Return Homepage template customFilter DTO list with alert data
        /// </returns>
        ICollection<HomepageTemplateRssFeedDTO> GetRssFeeds(int? homepageTemplateId);

        /// <summary>
        /// Deletes the homepage template Rss.
        /// </summary>
        /// <param name="id">The homepage template Rss identifier.</param>
        void Delete(int id);

        /// <summary>
        /// Gets the homepage template rss list by template identifier.
        /// </summary>
        /// <param name="homepageTemplateId">The homepage template identifier.</param>
        /// <returns>
        /// Return list of HomepageTemplateRssFeedDTO
        /// </returns>
        ICollection<HomepageTemplateRssFeedDTO> GetRssFeedsByTemplateId(int homepageTemplateId);

        /// <summary>
        /// Deletes by company identifier.HomepageTemplateSource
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
