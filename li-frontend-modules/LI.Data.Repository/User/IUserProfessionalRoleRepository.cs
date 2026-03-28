using System.Collections.Generic;

namespace LI.Data.Repository.User
{
    /// <summary>
    /// Interface for the user professional role repository.
    /// </summary>
    public interface IUserProfessionalRoleRepository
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
        /// Adds the specified roles.
        /// </summary>
        /// <param name="roles">The roles.</param>
        /// <param name="userId">The user identifier.</param>
        void Add(ICollection<string> roles, int userId);

        /// <summary>
        /// Deletes the user roles by company ids.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        void DeleteByCompanyIds(ICollection<int> companyIds);

        /// <summary>
        /// Deletes the user roles by user ids.
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        void DeleteByUserIds(ICollection<int> userIds);

        #endregion
    }
}
