using LI.Model.BusinessModel.User;
using System.Collections.Generic;

namespace LI.BusinessLayer.User
{
    /// <summary>
    /// Interface for the user role management.
    /// </summary>
    public interface IUserRoleManagement : IBusinessBase
    {
        /// <summary>
        /// Gets the user role assignment details.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="loggedInUserId">The login user identifier.</param>
        /// <returns>
        /// Returns List
        /// </returns>
        ICollection<SecurityRole> GetUserRoleAssignments(int userId, int loggedInUserId);

        /// <summary>
        /// Saves the specified user identifier.
        /// </summary>
        /// <param name="userRoleAssignmentRequest">The user role assignment request.</param>
        /// <returns>
        /// status as success if successfully insert in database otherwise invalid.
        /// </returns>
        string Save(UserRoleAssignmentRequest userRoleAssignmentRequest);

        /// <summary>
        /// Gets all roles.
        /// </summary>
        /// <returns>Returns all roles</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        ICollection<SecurityRole> GetAllRoles();
    }
}
