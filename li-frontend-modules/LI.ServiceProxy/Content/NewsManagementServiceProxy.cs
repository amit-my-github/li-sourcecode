using LI.Model.BusinessModel.Content;
using LI.Model.BusinessModel.SubSite;
using System.Collections.Generic;
using System.Globalization;

namespace LI.ServiceProxy.Content
{
    /// <summary>
    /// News management service proxy class.
    /// </summary>
    public class NewsManagementServiceProxy : ServiceProxyBase, INewsManagementServiceProxy
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="NewsManagementServiceProxy"/> class.
        /// </summary>
        /// <param name="siteCode">The site code.</param>
        public NewsManagementServiceProxy(string siteCode)
        {
            ServiceUrlPrefix = "api/Content/NewsManagement/";
            SubSiteCode = siteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the news.
        /// </summary>
        /// <param name="newsListRequest">The news list request.</param>
        /// <returns>
        /// Returns news list.
        /// </returns>
        public NewsListResponse GetNews(NewsListRequest newsListRequest)
        {
            return MakeRequest<NewsListResponse, NewsListRequest>("GetNews", ServiceRequestType.Post, newsListRequest);
        }

        /// <summary>
        /// Deletes the specified identifier.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <param name="loggedInUserId">The logged in user identifier.</param>
        /// <returns>
        /// Returns status of operation.
        /// </returns>
        public string Delete(int id, int loggedInUserId)
        {
            var queryParam = new Dictionary<string, string>
                {
                    {"id", id.ToString(CultureInfo.InvariantCulture)},
                    {"loggedInUserId", loggedInUserId.ToString(CultureInfo.InvariantCulture)}
                };
            return GetRequest<string>("Delete", queryParam);
        }

        /// <summary>
        /// Gets the news by identifier.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <param name="loggedInUserId"></param>
        /// <returns>
        /// Returns news by news id.
        /// </returns>
        public News GetNewsById(int id, int loggedInUserId)
        {
            var queryParam = new Dictionary<string, string>
                {
                    {"id", id.ToString(CultureInfo.InvariantCulture)},
                    {"loggedInUserId", loggedInUserId.ToString(CultureInfo.InvariantCulture)}
                };
            return GetRequest<News>("GetNewsById", queryParam);
        }

        /// <summary>
        /// Saves the specified news.
        /// </summary>
        /// <param name="news">The news.</param>
        /// <returns>
        /// Returns status of operation
        /// </returns>
        public NewsResponse Save(News news)
        {
            return MakeRequest<NewsResponse, News>("Save", ServiceRequestType.Post, news);
        }

        /// <summary>
        /// Gets the sub site access by company identifier.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>Returns sub-site access list by company id</returns>
        public ICollection<SubSiteInformation> GetSubSiteAccessByCompanyId(int companyId)
        {
            var queryParam = new Dictionary<string, string>
                {
                    {"companyId", companyId.ToString(CultureInfo.InvariantCulture)}
                };
            return GetRequest<ICollection<SubSiteInformation>>("GetSubSiteAccessByCompanyId", queryParam);
        }

        #endregion

    }
}
