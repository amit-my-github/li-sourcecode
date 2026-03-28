using LI.Model.BusinessModel.AccessRights;

namespace LI.ServiceProxy.AccessRights
{
    /// <summary>
    /// Access rights profile management service proxy class.
    /// </summary>
    public class AccessRightsProfileManagementServiceProxy : ServiceProxyBase, IAccessRightsProfileManagementServiceProxy
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the AccessRightsServiceProxy class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        public AccessRightsProfileManagementServiceProxy(string subSiteCode)
        {
            ServiceUrlPrefix = "api/AccessRights/AccessRightsProfileManagement/";
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Saves the access rights profile.
        /// </summary>
        /// <param name="accessRightProfileRequest">The access right profile request.</param>
        /// <returns>
        /// Returns the response status.
        /// </returns>
        public string SaveAccessRightsProfile(AccessRightProfileRequest accessRightProfileRequest)
        {
            return MakeRequest<string, AccessRightProfileRequest>("SaveAccessRightsProfile", ServiceRequestType.Post, accessRightProfileRequest);
        }

        /// <summary>
        /// Deletes the access rights profile.
        /// </summary>
        /// <param name="deleteAccessRightProfileRequest">The delete access right profile request.</param>
        /// <returns>
        /// Returns the response status.
        /// </returns>
        public string DeleteAccessRightsProfile(DeleteAccessRightProfileRequest deleteAccessRightProfileRequest)
        {
            return MakeRequest<string, DeleteAccessRightProfileRequest>("DeleteAccessRightsProfile", ServiceRequestType.Post, deleteAccessRightProfileRequest);
        }

        #endregion
    }
}
