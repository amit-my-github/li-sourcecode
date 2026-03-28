using LI.Data.Entity;
using System.Collections.Generic;

namespace LI.Data.Repository.Content
{
    /// <summary>
    /// Interface for news security roles
    /// </summary>
    public interface INewsSecurityRoleRepository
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
        /// Deletes the by news identifier.
        /// </summary>
        /// <param name="newsId">The news identifier.</param>
        void DeleteByNewsId(int newsId);

        /// <summary>
        /// Saves the specified news security role.
        /// </summary>
        /// <param name="newsSecurityRole">The news security role.</param>
        void Save(NewsSecurityRole newsSecurityRole);

        /// <summary>
        /// Gets the news security roles.
        /// </summary>
        /// <param name="newsId">The news identifier.</param>
        /// <returns>Returns all news security roles</returns>
        ICollection<string> GetNewsSecurityRoles(int newsId);

        /// <summary>
        /// Deletes the by company identifier.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        void DeleteByCompanyId(ICollection<int> companyIds);

        #endregion
    }
}
