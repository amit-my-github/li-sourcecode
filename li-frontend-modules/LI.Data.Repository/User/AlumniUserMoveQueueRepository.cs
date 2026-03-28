using LI.Core.Common.Constants.User;
using LI.Data.Entity;
using LI.Data.Entity.DTO;
using LI.Data.Framework;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace LI.Data.Repository.User
{
    /// <summary>
    /// Alumni user move queue repository class
    /// </summary>
    /// <seealso cref="RepositoryBase" />
    /// <seealso cref="IAlumniUserMoveQueueRepository" />
    public class AlumniUserMoveQueueRepository : RepositoryBase, IAlumniUserMoveQueueRepository
    {
        #region Methods

        /// <summary>
        /// Gets the pending request status.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns Alumni user move queue
        /// </returns>
        public AlumniUserMoveQueueDto GetPendingRequestStatus(int userId)
        {
            var statuses = new List<string> { AlumniUserMoveQueueStatus.Pending, AlumniUserMoveQueueStatus.Verified };
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.AlumniUserMoveQueues.Where(x => x.UserId == userId && statuses.Contains(x.Status)).Select(x => new AlumniUserMoveQueueDto { TriggerType = x.TriggerType, Status = x.Status }).FirstOrDefault();
            }
        }

        /// <summary>
        /// Adds the specified queue.
        /// </summary>
        /// <param name="queue">The queue.</param>
        /// <returns>
        /// Returns ID
        /// </returns>
        public long? Add(AlumniUserMoveQueue queue)
        {
            if(queue != null)
            {
                using (var ctx = new LegalIntelligenceEntitiesExtended())
                {
                    ctx.AlumniUserMoveQueues.Add(queue);
                    ctx.SaveChanges();
                    return queue.Id;
                }
            }
            return null;
        }

        /// <summary>
        /// Gets the queue.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>
        /// Returns Alumni user move queue
        /// </returns>
        public AlumniUserMoveQueue GetQueue(long id)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.AlumniUserMoveQueues.FirstOrDefault(x => x.Id == id);
            }
        }

        /// <summary>
        /// Updates the status.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <param name="status">The status.</param>
        public void UpdateStatus(long id, string status)
        {
            if(id > 0 && !string.IsNullOrWhiteSpace(status))
            {
                using (var ctx = new LegalIntelligenceEntitiesExtended())
                {
                    var data = ctx.AlumniUserMoveQueues.FirstOrDefault(x => x.Id == id);
                    if (data != null)
                    {
                        data.Status = status;
                        ctx.SaveChanges();
                    }
                }
            }            
        }

        /// <summary>
        /// Gets the scheduled queues.
        /// </summary>
        /// <returns>
        /// Returns queues
        /// </returns>
        public ICollection<AlumniUserMoveQueue> GetScheduledQueues()
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var expiryDate = DateTime.Now.AddHours(-24);
                return ctx.AlumniUserMoveQueues.Where(x => x.Status == AlumniUserMoveQueueStatus.Verified && ((x.TriggerType == MoveUserScheduleType.Schedule && x.ScheduleDate <= DateTime.Now) || (x.TriggerType == MoveUserScheduleType.Now && x.RequestedOn < expiryDate))).Select(x => x).ToList();
            }
        }

        /// <summary>
        /// Gets the expired queues.
        /// </summary>
        /// <returns>
        /// Returns queues
        /// </returns>
        public ICollection<AlumniUserMoveQueue> GetExpiredQueues()
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var expiryDate = DateTime.Now.AddHours(-24);
                return ctx.AlumniUserMoveQueues.Where(x => x.Status == AlumniUserMoveQueueStatus.Pending && x.RequestedOn < expiryDate).Select(x => x).ToList();
            }
        }

        /// <summary>
        /// Cancels the move to alumni company.
        /// </summary>
        /// <param name="id">The identifier.</param>
        public void CancelMoveToAlumniCompany(int id)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var alumniUserMoveQueue = ctx.AlumniUserMoveQueues.Where(x=>x.UserId == id && (x.Status == AlumniUserMoveQueueStatus.Pending || x.Status == AlumniUserMoveQueueStatus.Verified)).FirstOrDefault();
                if (alumniUserMoveQueue != null)
                {
                    alumniUserMoveQueue.Status = AlumniUserMoveQueueStatus.CancelByUser;
                    ctx.SaveChanges();
                }
            }
        }

        #endregion
    }
}
