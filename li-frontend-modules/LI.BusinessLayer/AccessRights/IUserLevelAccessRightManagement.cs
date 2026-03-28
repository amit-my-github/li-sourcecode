using LI.Model.BusinessModel.AccessRights;

namespace LI.BusinessLayer.AccessRights
{
    /// <summary>
    /// Interface for user level access right management.
    /// </summary>
    public interface IUserLevelAccessRightManagement : IBusinessBase
    {
      
        #region Methods

        /// <summary>
        /// Saves the access codes for user.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns status
        /// </returns>
        string SaveAccessCodesForUser(SaveUserLevelAccessRightRequest requestData);

        /// <summary>
        /// Adds the access codes for user.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns status
        /// </returns>
        string AddAccessCodesForUser(SaveUserLevelAccessRightRequest requestData);

        /// <summary>
        /// Deletes the user access codes.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>Return status of delete access codes.</returns>
        string DeleteUserAccessCodes(SaveUserLevelAccessRightRequest requestData);

        #endregion
    }
}