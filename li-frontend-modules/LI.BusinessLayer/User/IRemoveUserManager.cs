using LI.Model.BusinessModel.User;
using System.Collections.Generic;

namespace LI.BusinessLayer.User
{
    /// <summary>
    /// Interface for the remove user manager.
    /// </summary>
    public interface IRemoveUserManager : IBusinessBase
    {
        /// <summary>
        /// Gets the admin and dossier details.
        /// </summary>
        /// <param name="removeUserRequest">The remove user request.</param>
        /// <returns>
        /// Returns Remove user response data
        /// </returns>
        RemoveUserResponse GetAdminAndDossierDetails(RemoveUserRequest removeUserRequest);

        /// <summary>
        /// Removes the users.
        /// </summary>
        /// <param name="removeUserRequest">The remove user request.</param>
        /// <returns>Returns status of operation.</returns>
        string RemoveUsers(RemoveUserRequest removeUserRequest);

        /// <summary>
        /// Gets the users for change ownership.
        /// </summary>
        /// <param name="autoCompleteUserRequest">The automatic complete user request.</param>
        /// <returns>
        /// Returns users for change ownership.
        /// </returns>
        ICollection<AutoCompleteUserData> GetUsersForChangeOwnership(AutoCompleteUserRequest autoCompleteUserRequest);
    }
}
