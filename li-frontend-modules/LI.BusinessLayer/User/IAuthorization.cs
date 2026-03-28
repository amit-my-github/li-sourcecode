using LI.Model.BusinessModel.User;
using System.Collections.Generic;

namespace LI.BusinessLayer.User
{
    /// <summary>
    /// Interface for authorizer.
    /// </summary>
    public interface IAuthorizer : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Authorizes the edit user access.
        /// </summary>
        /// <param name="loggedInUserId">The logged in user identifier.</param>
        /// <param name="userIds">The user ids.</param>
        /// <returns>Returns true if having access else false.</returns>
        bool AuthorizeEditUserAccess(int loggedInUserId, ICollection<int> userIds);

        /// <summary>
        /// Authorizes the add user access.
        /// </summary>
        /// <param name="loggedInUserId">The logged in user identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>Returns true if having access else false.</returns>
        bool AuthorizeAdminAccess(int loggedInUserId, int companyId);

        /// <summary>
        /// Authorizes the adjust ownership.
        /// </summary>
        /// <param name="removeUserRequest">The remove user request.</param>
        /// <returns>Returns true if having access else false.</returns>
        bool AuthorizeAdjustOwnership(RemoveUserRequest removeUserRequest);

        /// <summary>
        /// Authorizes the shop owner access.
        /// </summary>
        /// <param name="loggedInUserId">The logged in user identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns true if having an access else false.
        /// </returns>
        bool AuthorizeShopOwnerAccess(int loggedInUserId, int companyId);

        #endregion
    }
}
