using LI.Model.BusinessModel.PersonalHomepageTemplate;
using System.Collections.Generic;
namespace LI.ServiceProxy.PersonalHomepageTemplate
{
    /// <summary>
    /// RSS service proxy class
    /// </summary>
    public class HomepageTemplateRssServiceProxy : ServiceProxyBase, IHomepageTemplateRssServiceProxy
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="HomepageTemplateRssServiceProxy"/> class.
        /// </summary>
        /// <param name="siteCode">The site code.</param>
        public HomepageTemplateRssServiceProxy(string siteCode)
        {
            ServiceUrlPrefix = "api/PersonalHomepageTemplate/HomepageTemplateRss/";
            SubSiteCode = siteCode;
        }

        #endregion

        #region Methods
        /// <summary>
        /// Saves the RSS feed.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        public string Save(HomepageRssFeedTemplateRequest requestData)
        {
            return MakeRequest<string, HomepageRssFeedTemplateRequest>("Save", ServiceRequestType.Post, requestData);
        }

        /// <summary>
        /// Gets the homepage template Rss list.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns Homepage template Rss list
        /// </returns>
        public ICollection<HomepageTemplateRssListResponse> GetRssFeeds(HomepageRssFeedTemplateRequest requestData)
        {
            return MakeRequest<List<HomepageTemplateRssListResponse>, HomepageRssFeedTemplateRequest>("GetRssFeeds", ServiceRequestType.Post, requestData);
        }

        /// <summary>
        /// Delete the homepage template Rss.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns delete Rss status
        /// </returns>
        public string Delete(HomepageRssFeedTemplateRequest requestData)
        {
            return MakeRequest<string, HomepageRssFeedTemplateRequest>("Delete", ServiceRequestType.Post, requestData);
        }

        #endregion
    }
}
