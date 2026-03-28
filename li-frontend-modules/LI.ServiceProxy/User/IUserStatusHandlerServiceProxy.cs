using LI.Model.BusinessModel.User;

namespace LI.ServiceProxy.User
{
    /// <summary>
    /// Interface for the user status handler service proxy.
    /// </summary>
    public interface IUserStatusHandlerServiceProxy : IServiceProxyBase
    {
        #region Methods

        /// <summary>
        /// Unblocks the user.
        /// </summary>
        /// <param name="unblockUserRequest">The unblock user request.</param>
        /// <returns>Unblock user and return unblock user response.</returns>
        UnblockUserResponse Unblock(UnblockUserRequest unblockUserRequest);

        #endregion
    }
}
