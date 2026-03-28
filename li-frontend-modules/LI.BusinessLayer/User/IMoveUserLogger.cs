using LI.Model.BusinessModel.User;

namespace LI.BusinessLayer.User
{
    /// <summary>
    /// Interface for the move user logger.
    /// </summary>
    public interface IMoveUserLogger : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Sets the log details..
        /// </summary>
        /// <param name="moveUserRequest">The move user request.</param>
        void Log(MoveUserRequest moveUserRequest);

        #endregion
    }
}
