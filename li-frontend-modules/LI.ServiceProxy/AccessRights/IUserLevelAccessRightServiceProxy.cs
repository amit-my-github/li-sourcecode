using LI.Model.BusinessModel.AccessRights;
using System.Collections.Generic;

namespace LI.ServiceProxy.AccessRights
{
    /// <summary>
    /// Interface for the user access right service proxy.
    /// </summary>
    public interface IUserLevelAccessRightServiceProxy : IServiceProxyBase
    {
        #region Methods

        /// <summary>
        /// Gets the access codes by user.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="searchText">The search text.</param>
        /// <returns>
        /// Returns access code based on user
        /// </returns>
        ICollection<UserLevelAccessCode> GetAccessCodesByUser(int companyId, int userId, string searchText);

        /// <summary>
        /// Gets the access codes.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="searchText">The search text.</param>
        /// <returns>
        /// Returns access code information based on user Id
        /// </returns>
        SearchAccessCodeResponse GetAccessCodes(int companyId, int userId, string searchText);

        /// <summary>
        /// Saves the access codes.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns status
        /// </returns>
        string SaveAccessCodes(SaveUserLevelAccessRightRequest requestData);

        /// <summary>
        /// Adds the access codes.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns status
        /// </returns>
        string AddAccessCodes(SaveUserLevelAccessRightRequest requestData);

        /// <summary>
        /// Determines whether the user has access based on user level.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="source">The source.</param>
        /// <returns>
        /// Returns true if exists; otherwise false.
        /// </returns>
        bool HasAccessBasedOnUserLevel(int userId, string source);

        #endregion
    }
}
