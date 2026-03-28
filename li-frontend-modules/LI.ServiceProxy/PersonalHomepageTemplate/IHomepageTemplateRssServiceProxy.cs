using LI.Model.BusinessModel.PersonalHomepageTemplate;

using System.Collections.Generic;

namespace LI.ServiceProxy.PersonalHomepageTemplate
{
    /// <summary>
    /// Interface for the RSS service proxy.
    /// </summary>
    public interface IHomepageTemplateRssServiceProxy : IServiceProxyBase
    {
        #region Methods

        /// <summary>
        /// Saves the RSS feed.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        string Save(HomepageRssFeedTemplateRequest requestData);

        /// <summary>
        /// Gets the homepage template rss list.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Return Homepage template rss list response model list
        /// </returns>
        ICollection<HomepageTemplateRssListResponse> GetRssFeeds(HomepageRssFeedTemplateRequest requestData);

        /// <summary>
        /// Delete the rss template.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Return Homepage delete status
        /// </returns>
        string Delete(HomepageRssFeedTemplateRequest requestData);

        #endregion

    }
}
