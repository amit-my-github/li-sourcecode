using System.Collections.Generic;

namespace LI.Data.Repository.User
{
    /// <summary>
    /// Interface for the application user role repository.
    /// </summary>
    public interface IAppUserRoleRepository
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
        /// Gets the user roles by user identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns roles
        /// </returns>
        ICollection<string> GetUserRolesByUserId(int userId);

        /// <summary>
        /// Adds the user role.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="authority">The authority.</param>
        void AddUserRole(int userId, string authority);

        /// <summary>
        /// Deletes the user role.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="authority">The authority.</param>
        void DeleteUserRole(int userId, string authority);

        /// <summary>
        /// Deletes all user roles by user identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        void DeleteAllUserRolesByUserId(int userId);

        /// <summary>
        /// Counts the admin roles from user list.
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        /// <returns>
        /// Returns number of legal intelligence administrators.
        /// </returns>
        int CountAdminRolesFromUserList(List<int> userIds);

        /// <summary>
        /// Deletes the App UserRole.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        void DeleteAppUserRoleByCompanyId(ICollection<int> companyIds);

        /// <summary>
        /// Deletes the App UserRole.
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        void DeleteAppUserRoleByUserId(ICollection<int> userIds);

        /// <summary>
        /// Deletes the user role by company identifier.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="authorities">The authorities.</param>
        void DeleteUserRoleByCompanyId(int companyId, ICollection<string> authorities);

        /// <summary>
        /// Gets the LI admin identifier.
        /// </summary>
        /// <returns>
        /// Returns LI admin user id.
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        int GetLiAdminUserId();
        

        #endregion
    }
}
