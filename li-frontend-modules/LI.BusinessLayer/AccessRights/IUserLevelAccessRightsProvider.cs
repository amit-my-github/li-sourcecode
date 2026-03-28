using LI.Model.BusinessModel.AccessRights;
using System.Collections.Generic;

namespace LI.BusinessLayer.AccessRights
{
    /// <summary>
    /// Interface for the user level access rights provider.
    /// </summary>
    public interface IUserLevelAccessRightsProvider : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Gets the access codes by user.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="searchText">The search text.</param>
        /// <returns>
        /// Returns access codes mapped to user
        /// </returns>
        ICollection<UserLevelAccessCode> GetAccessCodesByUser(int companyId, int userId, string searchText);

        /// <summary>
        /// Gets the access codes.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="searchText">The search text.</param>
        /// <returns>
        /// Returns searched access codes response
        /// </returns>
        SearchAccessCodeResponse GetAccessCodes(int companyId, int userId, string searchText);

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
