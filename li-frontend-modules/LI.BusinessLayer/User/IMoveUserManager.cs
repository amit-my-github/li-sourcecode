using LI.Model.BusinessModel.User;

namespace LI.BusinessLayer.User
{
    /// <summary>
    /// Interface for the move user manager.
    /// </summary>
    public interface IMoveUserManager : IBusinessBase
    {        
        #region Methods

        /// <summary>
        /// Moves the users.
        /// </summary>
        /// <param name="moveUserRequest">The move user request.</param>
        /// <returns>Returns response status</returns>
        string MoveUsers(MoveUserRequest moveUserRequest);

        /// <summary>
        /// Deletes the previous details of user.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        void DeletePreviousDetailsOfUser(int userId);

        /// <summary>
        /// Clears the cache of user.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        void ExpireUserCache(int userId);

        #endregion
    }
}
