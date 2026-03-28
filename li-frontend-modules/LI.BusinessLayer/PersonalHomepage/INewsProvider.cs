using LI.Model.BusinessModel.PersonalHomepage;
using System.Collections.Generic;

namespace LI.BusinessLayer.PersonalHomepage
{
    /// <summary>
    /// Interface for the news provider.
    /// </summary>
    /// <seealso cref="IBusinessBase" />
    public interface INewsProvider : IBusinessBase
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
        /// Gets the homepage company news.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>Returns list of company news.</returns>
        ICollection<HomepageNews> GetHomepageCompanyNews(int userId);

        #endregion
    }
}
