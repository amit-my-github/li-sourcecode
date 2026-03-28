using LI.Data.Entity;
using LI.Data.Entity.DTO;
using System.Collections.Generic;

namespace LI.Data.Repository.PersonalHomepage
{
    /// <summary>
    /// Interface for custom link repository
    /// </summary>
    public interface IHomepageCustomLinkRepository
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
        /// Deletes the custom links by company identifier.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        void DeleteByCompanyId(ICollection<int> companyIds);

        /// <summary>
        /// Deletes the custom links by user identifier.
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        void DeleteByUserId(ICollection<int> userIds);

        /// <summary>
        /// Deletes the custom links by user identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        void DeleteByUserId(int userId);

        /// <summary>
        /// Deletes the custom links by custom link identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="customLinkId">The custom link identifier.</param>
        /// <returns>Returns true if deleted else false</returns>
        bool DeleteByCustomLinkId(int userId, long customLinkId);

        /// <summary>
        /// Gets the custom link detail.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="customLinkId">The custom link identifier.</param>
        /// <returns>Returns custom link detail with respect to given user identifier and custom link id</returns>
        HomepageCustomLinkDTO GetCustomLinkDetail(int userId, long customLinkId);

        /// <summary>
        /// Gets the custom links by user identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>Return all the custom links with respect to given user identifier</returns>
        ICollection<HomepageCustomLinkDTO> GetCustomLinksByUserId(int userId);

        /// <summary>
        /// Gets the count by user identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>Returns the total number of custom links saved with respect to the user identifier</returns>
        int GetCountByUserId(int userId);

        /// <summary>
        /// Saves the specified homepage custom link.
        /// </summary>
        /// <param name="homepageCustomLink">The homepage custom link.</param>
        void Save(HomepageCustomLink homepageCustomLink);

        /// <summary>
        /// Adds the rss link on homepage from template.
        /// </summary>
        /// <param name="userIds">The user ids identifier.</param>
        /// <param name="customUrl">The customUrl identifier.</param>
        /// <param name="name">The MaxFeed identifier.</param>
        /// <param name="maxLimitForCustomLink">The maximum limit for custom link.</param>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1054:UriParametersShouldNotBeStrings", MessageId = "1#")]
        void AddCustomLinkOnHomepageFromTemplate(ICollection<int> userIds, string customUrl, string name, int maxLimitForCustomLink);

        #endregion
    }
}