namespace LI.BusinessLayer.User
{
    /// <summary>
    /// Interface for the remove user log manager.
    /// </summary>
    public interface IRemoveUserLogger : IBusinessBase
    {
        /// <summary>
        /// Inserts the log.
        /// </summary>
        /// <param name="currentLoggedInUserId">The current logged in user identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="userId">The user identifier.</param>
        void Log(int currentLoggedInUserId, int companyId, int userId);
    }
}
