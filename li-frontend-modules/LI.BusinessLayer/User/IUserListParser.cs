using LI.Data.Entity.DTO;
using LI.Model.BusinessModel.User;
using System.Collections.Generic;
using System.Data;

namespace LI.BusinessLayer.User
{
    /// <summary>
    /// Interface for the i user list parser.
    /// </summary>
    public interface IUserListParser : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Parses the specified user list data.
        /// </summary>
        /// <param name="userListData">The user list data.</param>
        /// <returns>Returns parse user data list.</returns>
        ICollection<UserData> Parse(DataTable userListData);

        /// <summary>
        /// Parses the users for unblocking.
        /// </summary>
        /// <param name="appUsers">The application users.</param>
        /// <returns>
        /// Returns parsed user list along with SSO details.
        /// </returns>
        ICollection<AppUser> ParseUsersWithSsoDetails(ICollection<AppUserDTO> appUsers);

        /// <summary>
        /// Alls the company users parse.
        /// </summary>
        /// <param name="userListData">The user list data.</param>
        /// <returns>Returns parse all company user data list.</returns>
        ICollection<AllCompanyUserData> AllCompanyUsersParse(DataTable userListData);

        #endregion
    }
}
