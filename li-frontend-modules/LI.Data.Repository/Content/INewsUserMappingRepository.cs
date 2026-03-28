using LI.Data.Entity;
using System.Collections.Generic;

namespace LI.Data.Repository.Content
{
    /// <summary>
    /// News user mapping repository interface
    /// </summary>
    public interface INewsUserMappingRepository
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
        /// Saves the specified news user mappings.
        /// </summary>
        /// <param name="newsUserMappings">The news user mappings.</param>
        void Save(ICollection<NewsUserMapping> newsUserMappings);

        /// <summary>
        /// Deletes the news by news identifier.
        /// </summary>
        /// <param name="newsId">The news identifier.</param>
        void DeleteByNewsId(int newsId);

        /// <summary>
        /// Deletes the by company identifier.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        void DeleteByCompanyId(ICollection<int> companyIds);

        /// <summary>
        /// Deletes the by user identifier.
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        void DeleteByUserId(ICollection<int> userIds);

        #endregion
    }
}