using LI.Model.BusinessModel.AccessRights;

namespace LI.ServiceProxy.AccessRights
{
    /// <summary>
    /// Access rights profile management service proxy interface. 
    /// </summary>
    public interface IAccessRightsProfileManagementServiceProxy : IServiceProxyBase
    {
        #region Methods

        /// <summary>
        /// Saves the access rights profile.
        /// </summary>
        /// <param name="accessRightProfileRequest">The access right profile request.</param>
        /// <returns>Returns the response status.</returns>
        string SaveAccessRightsProfile(AccessRightProfileRequest accessRightProfileRequest);

        /// <summary>
        /// Deletes the access rights profile.
        /// </summary>
        /// <param name="deleteAccessRightProfileRequest">The delete access right profile request.</param>
        /// <returns>
        /// Returns the response status.
        /// </returns>
        string DeleteAccessRightsProfile(DeleteAccessRightProfileRequest deleteAccessRightProfileRequest);

        #endregion
    }
}
