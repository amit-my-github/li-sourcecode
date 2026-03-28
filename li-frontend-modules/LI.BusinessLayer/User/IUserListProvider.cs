using LI.Data.Entity.DTO;
using LI.Model.BusinessModel.User;
using System.Collections.Generic;

namespace LI.BusinessLayer.User
{
    /// <summary>
    /// Interface for the i user list provider.
    /// </summary>
    public interface IUserListProvider : IBusinessBase
    {
        /// <summary>
        /// Gets the user counts.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="currentLoggedInUserId">The current logged in user identifier.</param>
        /// <returns>
        /// Returns Company data with user counts
        /// </returns>
        CompanyDataWithUserCounts GetUserCounts(int companyId, int currentLoggedInUserId);

        /// <summary>
        /// Gets the user list.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns User list response
        /// </returns>
        UserListResponse GetUsers(UserListRequest requestData);

        /// <summary>
        /// Gets the emails by user ids.
        /// </summary>
        /// <param name="groupEmailRequest">The group email request.</param>
        /// <returns>Returns status of operation and list of users containing their name and email address</returns>
        GroupEmailResponse GetEmailsByUserIds(GroupEmailRequest groupEmailRequest);

        /// <summary>
        /// Gets the company admin email details by user email.
        /// </summary>
        /// <param name="emailAddress">The email address.</param>
        /// <returns>
        /// Returns list of company admin email addresses
        /// </returns>
        ICollection<string> GetCompanyAdminEmailDetailsByUserEmail(string emailAddress);

        /// <summary>
        /// Gets all company users.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>Returns all company users response.</returns>
        AllCompanyUserListResponse GetAllCompanyUsers(UserListRequest requestData);

        /// <summary>
        /// Gets the emails for all company admin.
        /// </summary>
        /// <returns>Returns status of operation and list of company admin users containing their name and email address</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        GroupEmailResponse GetEmailsForAllCompanyAdmin();

        /// <summary>
        /// Gets the emails for all company admin.
        /// </summary>
        /// <returns>Returns status of operation and list of users containing their name and email address having IncludeInMailings true.</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        GroupEmailResponse GetEmailsForUserMailing();

        /// <summary>
        /// Exports the specified request data.
        /// </summary>
        /// <param name="requestData">request data.</param>
        /// <returns>
        /// Byte array of user details.
        /// </returns>
        byte[] Export(UserListRequest requestData);

        /// <summary>
        /// Gets the user automatic complete list.
        /// </summary>
        /// <param name="searchText">The search text.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="featureId">The feature identifier.</param>
        /// <returns> Returns the list of users for the given company id</returns>
        ICollection<AppUser> GetUserAutoCompleteListForFeatureAccess(string searchText, int companyId, int featureId);

        /// <summary>
        /// Gets the user details by user identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns the user details.
        /// </returns>
        AppUserDTO GetUserDetailsByUserId(int userId);
    }
}