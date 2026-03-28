using LI.Model.BusinessModel.PersonalHomepage;
using System.Collections.Generic;

namespace LI.ServiceProxy.PersonalHomepage
{
    /// <summary>
    /// Interface for the news service proxy.
    /// </summary>
    public interface IHomepageNewsServiceProxy : IServiceProxyBase
    {
        #region Methods

        /// <summary>
        /// Gets the homepage news.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns list of news
        /// </returns>
        ICollection<HomepageNews> GetHomepageNews(int userId);

        /// <summary>
        /// Gets the company news.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>Returns list of company news.</returns>
        ICollection<HomepageNews> GetHomepageCompanyNews(int userId);

 

        #endregion
    }
}
