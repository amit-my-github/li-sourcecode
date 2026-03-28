using LI.Model.BusinessModel.AccessRights;

namespace LI.BusinessLayer.AccessRights
{
    /// <summary>
    /// Access rights profile management interface.
    /// </summary>
    public interface IAccessRightsProfileManagement : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Saves the access rights profile.
        /// </summary>
        /// <param name="accessRightProfileRequest">The access right profile request.</param>
        /// <returns>Returns response status.</returns>
        string SaveAccessRightsProfile(AccessRightProfileRequest accessRightProfileRequest);

        /// <summary>
        /// Deletes the access rights profile.
        /// </summary>
        /// <param name="deleteAccessRightProfileRequest">The delete access right profile request.</param>
        /// <returns>
        /// Returns response status.
        /// </returns>
        string DeleteAccessRightsProfile(DeleteAccessRightProfileRequest deleteAccessRightProfileRequest);

        #endregion
    }
}
