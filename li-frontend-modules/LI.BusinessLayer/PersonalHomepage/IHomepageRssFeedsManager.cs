using LI.Model.BusinessModel.PersonalHomepage;
using System.Collections.Generic;

namespace LI.BusinessLayer.PersonalHomepage
{
    /// <summary>
    /// Interface for Home page RSS feeds Manager.
    /// </summary>
    public interface IHomepageRssFeedsManager : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Saves the RSS feed.
        /// </summary>
        /// <param name="requestData">The request data for saving.</param>
        /// <returns>Success if saved else another message</returns>
        string Save(HomepageRssFeedRequest requestData);

        /// <summary>
        /// Deletes the RSS feed.
        /// </summary>
        /// <param name="requestData">The request data for delete.</param>
        /// <returns>Return delete RSS operation status.</returns>
        string Delete(HomepageRssFeedDeleteRequest requestData);

        /// <summary>
        /// Gets the RSS feed.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>Return ICollection of RssFeedResponse</returns>
        ICollection<RssFeedResponse> GetRssFeed(int userId);

        /// <summary>
        /// Gets the RSS feed detail.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="rssFeedId">The RSS feed identifier.</param>
        /// <returns>Returns the details of RSS feed w.r.t user identifier and RSS feed identifier</returns>
        RssFeedDetail GetRssFeedDetail(int userId, int rssFeedId);

        #endregion
    }
}
