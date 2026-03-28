using LI.Model.BusinessModel.PersonalHomepage;
using System.Collections.Generic;
using System.Globalization;

namespace LI.ServiceProxy.PersonalHomepage
{
    /// <summary>
    /// Homepage News service proxy class
    /// </summary>
    public class HomepageNewsServiceProxy : ServiceProxyBase, IHomepageNewsServiceProxy
    {

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="HomepageNewsServiceProxy"/> class.
        /// </summary>
        /// <param name="siteCode">The site code.</param>
        public HomepageNewsServiceProxy(string siteCode)
        {
            ServiceUrlPrefix = "api/PersonalHomepage/HomepageNews/";
            SubSiteCode = siteCode;
        }

      #endregion

        #region Methods

        /// <summary>
        /// Gets the homepage news.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns list of news
        /// </returns>
        public ICollection<HomepageNews> GetHomepageNews(int userId)
        {
            var queryParam = new Dictionary<string, string>
                {
                    {"userId", userId.ToString(CultureInfo.InvariantCulture)}
                };
            return GetRequest<ICollection<HomepageNews>>("GetHomepageNews", queryParam);
        }

        /// <summary>
        /// Gets the company homepage news.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>Returns list of company news</returns>
        public ICollection<HomepageNews> GetHomepageCompanyNews(int userId)
        {
            var queryParam = new Dictionary<string,string>
            {
                {"userId",userId.ToString(CultureInfo.InvariantCulture)}
            };
            return GetRequest<ICollection<HomepageNews>>("GetHomepageCompanyNews", queryParam);
        }

        #endregion
    }
}
