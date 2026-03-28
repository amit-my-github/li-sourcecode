using LI.Model.BusinessModel.User;

namespace LI.ServiceProxy.User
{
    /// <summary>
    /// User status handler service proxy class
    /// </summary>
    public class UserStatusHandlerServiceProxy : ServiceProxyBase, IUserStatusHandlerServiceProxy
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="UserStatusHandlerServiceProxy"/> class.
        /// </summary>
        /// <param name="siteCode">The site code.</param>
        public UserStatusHandlerServiceProxy(string siteCode)
        {
            ServiceUrlPrefix = "api/User/UserStatusHandler/";
            SubSiteCode = siteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Unblocks the user.
        /// </summary>
        /// <param name="unblockUserRequest">The unblock user request.</param>
        /// <returns>Unblock user and return unblock user response.</returns>
        public UnblockUserResponse Unblock(UnblockUserRequest unblockUserRequest)
        {
            return MakeRequest<UnblockUserResponse, UnblockUserRequest>("Unblock", ServiceRequestType.Post, unblockUserRequest);
        }

        #endregion
    }
}
