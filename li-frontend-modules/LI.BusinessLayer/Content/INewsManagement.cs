using LI.Model.BusinessModel.Content;
using System.Collections.Generic;

namespace LI.BusinessLayer.Content
{
    /// <summary>
    /// Interface for the news management.
    /// </summary>
    public interface INewsManagement : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Deletes the specified identifier.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <param name="loggedInUserId">The logged in user identifier.</param>
        /// <returns>Returns status of operation.</returns>
        string Delete(int id, int loggedInUserId);

        /// <summary>
        /// Gets the news by identifier.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <param name="loggedInUserId"></param>
        /// <returns>Returns news data.</returns>
        News GetNewsById(int id, int loggedInUserId);

        /// <summary>
        /// Saves the specified news.
        /// </summary>
        /// <param name="news">The news.</param>
        /// <returns>Returns status of operation</returns>
        NewsResponse Save(News news);

        /// <summary>
        /// Gets the sub site access by company identifier.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>Returns sub-site access list by company id.</returns>
        ICollection<Model.BusinessModel.SubSite.SubSiteInformation> GetSubSiteAccessByCompanyId(int companyId);

        #endregion
    }
}