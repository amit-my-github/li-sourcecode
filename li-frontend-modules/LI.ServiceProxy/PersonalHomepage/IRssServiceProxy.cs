using LI.Model.BusinessModel.PersonalHomepage;
using System.Collections.Generic;

namespace LI.ServiceProxy.PersonalHomepage
{
    /// <summary>
    /// Interface for the RSS service proxy.
    /// </summary>
    public interface IRssServiceProxy : IServiceProxyBase
    {
        #region Methods

        /// <summary>
        /// Saves the RSS feed.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        string Save(HomepageRssFeedRequest requestData);

        /// <summary>
        /// Deletes the RSS feed.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>Return delete RSS operation status.</returns>
        string Delete(HomepageRssFeedDeleteRequest requestData);

        /// <summary>
        /// Gets the RSS feed.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns List of rss details
        /// </returns>
        List<RssFeedResponse> GetRssFeed(int userId);

        /// <summary>
        /// Gets the RSS feed detail.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="rssFeedId">The RSS feed identifier.</param>
        /// <returns>Returns the detail of rss feed w.r.t user identifier and RSS feed identifier</returns>
        RssFeedDetail GetRssFeedDetail(int userId, int rssFeedId);

        #endregion
    }
}