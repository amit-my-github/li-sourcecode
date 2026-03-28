using LI.Model.BusinessModel.PersonalHomepageTemplate;
using System.Collections.Generic;

namespace LI.BusinessLayer.PersonalHomepageTemplate
{
    /// <summary>
    /// Interface for Home page RSS feeds Manager.
    /// </summary>
    public interface IHomepageTemplateRssManager : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Saves the RSS feed.
        /// </summary>
        /// <param name="requestData">The request data for saving.</param>
        /// <returns>Success if saved else another message</returns>
        string Save(HomepageRssFeedTemplateRequest requestData);

        /// <summary>
        /// Gets the homepage template awareness list.
        /// </summary>
        /// <param name="homepageTemplateId">The homepage template identifier.</param>
        /// <returns>
        /// Return Homepage template awareness list response model list
        /// </returns>
        ICollection<HomepageTemplateRssListResponse> GetRssFeeds(int? homepageTemplateId);

        /// <summary>
        /// Deletes the homepage template awareness.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns delete event status
        /// </returns>
        string Delete(HomepageRssFeedTemplateRequest requestData);

        #endregion
    }
}
