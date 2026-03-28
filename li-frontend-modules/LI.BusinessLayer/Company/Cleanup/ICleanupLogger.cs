namespace LI.BusinessLayer.Company.Cleanup
{
    /// <summary>
    /// Interface for the cleanup logger detail.
    /// </summary>
    public interface ICleanupLogger : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Logs for delete user.
        /// </summary>
        /// <param name="usersId">The users identifier.</param>
        /// <param name="deleteType">Type of the delete.</param>
        /// <param name="deleteReason">The delete reason.</param>
        /// <param name="emailAddress">The email address.</param>
        void LogForDeleteUser(int usersId, string deleteType, string deleteReason, string emailAddress);

        /// <summary>
        /// Logs for multiple delete company.
        /// </summary>
        /// <param name="companyId">The users data.</param>
        /// <param name="deleteType">The cleanup deletion type soft/hard.</param>
        /// <param name="deleteReason">The deleted reason</param>
        void LogForDeleteCompany(int companyId, string deleteType, string deleteReason);

        #endregion
    }
}
