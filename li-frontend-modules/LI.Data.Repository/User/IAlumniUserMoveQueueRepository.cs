using LI.Data.Entity;
using LI.Data.Entity.DTO;
using System.Collections.Generic;

namespace LI.Data.Repository.User
{
    /// <summary>
    /// Interface for the alumni user move queue repository.
    /// </summary>
    public interface IAlumniUserMoveQueueRepository
    {        
        #region Methods

        /// <summary>
        /// Gets the pending request status.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns Alumni user move queue
        /// </returns>
        AlumniUserMoveQueueDto GetPendingRequestStatus(int userId);

        /// <summary>
        /// Adds the specified queue.
        /// </summary>
        /// <param name="queue">The queue.</param>
        /// <returns>Returns ID</returns>
        long? Add(AlumniUserMoveQueue queue);

        /// <summary>
        /// Gets the queue.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>
        /// Returns Alumni user move queue
        /// </returns>
        AlumniUserMoveQueue GetQueue(long id);

        /// <summary>
        /// Updates the status.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <param name="status">The status.</param>
        void UpdateStatus(long id, string status);

        /// <summary>
        /// Gets the scheduled queues.
        /// </summary>
        /// <returns>
        /// Returns queues
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        ICollection<AlumniUserMoveQueue> GetScheduledQueues();

        /// <summary>
        /// Gets the expired queues.
        /// </summary>
        /// <returns>
        /// Returns queues
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        ICollection<AlumniUserMoveQueue> GetExpiredQueues();

        /// <summary>
        /// Cancels the move to alumni company.
        /// </summary>
        /// <param name="id">The identifier.</param>
        void CancelMoveToAlumniCompany(int id);

        #endregion
    }
}
