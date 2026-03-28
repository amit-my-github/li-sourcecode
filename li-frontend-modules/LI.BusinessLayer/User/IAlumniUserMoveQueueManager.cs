using LI.Model.BusinessModel.User;

namespace LI.BusinessLayer.User
{
    /// <summary>
    /// Interface for the alumni user move queue manager.
    /// </summary>
    /// <seealso cref="IBusinessBase" />
    public interface IAlumniUserMoveQueueManager : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Gets the pending request status.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns status
        /// </returns>
        string GetPendingRequestStatus(int userId);

        /// <summary>
        /// Determines whether alumni company exist.
        /// </summary>
        /// <returns>
        ///   <c>true</c> if alumni company exist; otherwise, <c>false</c>.
        /// </returns>
        bool IsAlumniCompanyExist();

        /// <summary>
        /// Determines whether the specified email address exist.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="emailAddress">The email address.</param>
        /// <returns>
        ///   <c>true</c> if the specified email address exist; otherwise, <c>false</c>.
        /// </returns>
        bool IsEmailAddressExist(int userId, string emailAddress);

        /// <summary>
        /// Moves to alumni company.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns status
        /// </returns>
        string MoveToAlumniCompany(MoveToAlumniCompanyRequest request);
        
        /// <summary>
        /// Validates the specified queue.
        /// </summary>
        /// <param name="queueId">The queue identifier.</param>
        /// <returns>Returns status</returns>
        string Validate(long queueId);

        /// <summary>
        /// Processes the move to alumni company queue.
        /// </summary>
        /// <returns>
        /// Returns Move to alumni company queue process response
        /// </returns>
        MoveToAlumniCompanyQueueProcessResponse ProcessMoveToAlumniCompanyQueue();

        /// <summary>
        /// Cancels the move to alumni company.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>
        /// Returns True if Move to alumni company cancels; otherwise false
        /// </returns>
        bool CancelMoveToAlumniCompany(int id);

        #endregion
    }
}
