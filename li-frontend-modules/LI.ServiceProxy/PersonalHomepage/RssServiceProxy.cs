using LI.Model.BusinessModel.PersonalHomepage;
using System.Collections.Generic;
using System.Globalization;

namespace LI.ServiceProxy.PersonalHomepage
{
    /// <summary>
    /// RSS service proxy class
    /// </summary>
    public class RssServiceProxy : ServiceProxyBase, IRssServiceProxy
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="RssServiceProxy"/> class.
        /// </summary>
        /// <param name="siteCode">The site code.</param>
        public RssServiceProxy(string siteCode)
        {
            ServiceUrlPrefix = "api/PersonalHomepage/Rss/";
            SubSiteCode = siteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Saves the RSS feed.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        public string Save(HomepageRssFeedRequest requestData)
        {
            return MakeRequest<string, HomepageRssFeedRequest>("Save", ServiceRequestType.Post, requestData);
        }

        /// <summary>
        /// Deletes the RSS feed.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Return delete RSS operation status.
        /// </returns>
        public string Delete(HomepageRssFeedDeleteRequest requestData)
        {
            return MakeRequest<string, HomepageRssFeedDeleteRequest>("Delete", ServiceRequestType.Post, requestData);
        }

        /// <summary>
        /// Gets the RSS feed.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns List of rss details
        /// </returns>
        public List<RssFeedResponse> GetRssFeed(int userId)
        {
            var queryParam = new Dictionary<string, string>
                {
                    {"userId", userId.ToString(CultureInfo.InvariantCulture)}
                };
            return GetRequest<List<RssFeedResponse>>("GetRssFeed", queryParam);
        }

        /// <summary>
        /// Gets the RSS feed detail.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="rssFeedId">The RSS feed identifier.</param>
        /// <returns>Returns the detail of rss feed w.r.t user identifier and RSS feed identifier</returns>
        public RssFeedDetail GetRssFeedDetail(int userId, int rssFeedId)
        {
            var queryParam = new Dictionary<string, string>
                {
                    {"userId", userId.ToString(CultureInfo.InvariantCulture)},
                    {"rssFeedId", rssFeedId.ToString(CultureInfo.InvariantCulture)}
                };
            return GetRequest<RssFeedDetail>("GetRssFeedDetail", queryParam);
        }

        #endregion
    }
}