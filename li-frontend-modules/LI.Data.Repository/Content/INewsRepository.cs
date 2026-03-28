using LI.Data.Entity;
using LI.Data.Entity.DTO;
using System.Collections.Generic;
using System.Data;

namespace LI.Data.Repository.Content
{
    /// <summary>
    /// Interface for the news repository.
    /// </summary>
    public interface INewsRepository
    {
        #region Properties

        /// <summary>
        /// Gets or sets the connection string.
        /// </summary>
        /// <value>
        /// The connection string.
        /// </value>
        string ConnectionString { get; set; }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the news.
        /// </summary>
        /// <param name="startOffset">The start offset.</param>
        /// <param name="pageSize">Size of the page.</param>
        /// <param name="subSiteId">The sub site identifier.</param>
        /// <returns>Returns news data.</returns>
        ICollection<NewsDTO> GetNews(int startOffset, int pageSize, int? subSiteId);

        /// <summary>
        /// Gets the company news.
        /// </summary>
        /// <param name="startOffset">The start offset.</param>
        /// <param name="pageSize">Size of the page.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>Returns company news.</returns>
        ICollection<NewsDTO> GetCompanyNews(int startOffset, int pageSize, int companyId);

        /// <summary>
        /// Gets the total news.
        /// </summary>
        /// <param name="subSiteId">The sub site identifier.</param>
        /// <returns>Returns total</returns>
        int GetTotalNews(int? subSiteId);

        /// <summary>
        /// Gets the total company news.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>Returns company news total.</returns>
        int GetTotalCompanyNews(int companyId);

        /// <summary>
        /// Deletes the specified identifier.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>Returns true if success; otherwise false.</returns>
        bool Delete(int id);

        /// <summary>
        /// Gets the news by identifier.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>Returns news by news id.</returns>
        News GetNewsById(int id);

        /// <summary>
        /// Saves the specified news data.
        /// </summary>
        /// <param name="newsData">The news data.</param>
        int Save(News newsData);

        /// <summary>
        /// Gets the user list for internal news email.
        /// </summary>
        /// <param name="newsData">The news data.</param>
        /// <param name="selectedRoles">The selected roles.</param>
        /// <param name="selectedAccessCodes">The selected access codes.</param>
        /// <param name="selectedCustomerSegments">The selected customer segments.</param>
        /// <param name="selectedLanguageCodes">The selected language codes.</param>
        /// Returns dataSet of user list for internal news email
        DataSet GetUserListForInternalNewsEmail(News newsData, ICollection<string> selectedRoles, ICollection<int> selectedAccessCodes, ICollection<long> selectedCustomerSegments, ICollection<long> selectedLanguageCodes);

        /// <summary>
        /// Gets the company identifier by news identifier.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>Returns companyid by newsid.</returns>
        int? GetCompanyIdByNewsId(int id);

        /// <summary>
        /// Gets the homepage news.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="userCompanyData">The user company data.</param>
        /// <param name="siteInformation">The site information.</param>
        /// <param name="maxNewsShownOnHomepage">The maximum news shown on homepage.</param>
        /// <param name="companyType">Type of the company.</param>
        /// <param name="isSeparateCompanyInternalNewsEnable">The separate company internal news flag;filters the news added by company admin,if true shows only news added by LI admin else shows the news added by Company admin and LI admin.</param>
        /// <returns>
        /// Returns Data set
        /// </returns>
        DataSet GetHomepageNews(int userId, AppUserDTO userCompanyData, SiteInformationDTO siteInformation, int maxNewsShownOnHomepage, int? companyType, bool isSeparateCompanyInternalNewsEnable);

        /// <summary>
        /// Gets the company news on hompe page.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="userCompanyData">The user company data.</param>
        /// <param name="siteInformation">The site information.</param>
        /// <param name="maxNewsShownOnHomepage">The maximum news shown on homepage.</param>
        /// <param name="companyType">Type of the company.</param>
        /// <returns>
        /// Returns Data set
        /// </returns>
        DataSet GetCompanyNewsHomepage(int userId, AppUserDTO userCompanyData, SiteInformationDTO siteInformation, int maxNewsShownOnHomepage, int? companyType);

        /// <summary>
        /// Deletes the news.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        void DeleteByCompanyId(ICollection<int> companyIds);

        #endregion
    }
}