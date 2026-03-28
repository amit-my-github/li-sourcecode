using LI.Model.BusinessModel.User;

namespace LI.BusinessLayer.User
{
    /// <summary>
    /// Interface for the user status handler.
    /// </summary>
    public interface IUserStatusHandler : IBusinessBase
    {

        #region Methods

        /// <summary>
        /// Unblocks the user.
        /// </summary>
        /// <param name="unblockUserRequest">The unblock user request.</param>
        /// <returns>Unblock user and return unblock user response.</returns>
        UnblockUserResponse Unblock(UnblockUserRequest unblockUserRequest);

        /// <summary>
        /// Processes the log off stuff.
        /// </summary>
        /// <param name="logOffRequest">The log off request.</param>
        /// <returns>Returns Log off response</returns>
        LogOffResponse ProcessLogOffStuff(LogOffRequest logOffRequest);

        /// <summary>
        /// Forces the log off 
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        void ForceLogOff(int userId);

        #endregion

    }
}
