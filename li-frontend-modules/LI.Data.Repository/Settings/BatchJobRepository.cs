using LI.Data.Entity;
using LI.Data.Entity.DTO;
using LI.Data.Framework;
using System;
using System.Collections.Generic;
using System.Linq;

namespace LI.Data.Repository.Settings
{
    /// <summary>
    /// Batch job repository class
    /// </summary>
    public class BatchJobRepository : RepositoryBase, IBatchJobRepository
    {
        #region Methods     

        /// <summary>
        /// Get the jobs.
        /// </summary>
        /// <returns>
        /// Returns list of jobs
        /// </returns>
        public ICollection<BatchJob> GetBatchJobs()
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.BatchJobs.OrderBy(x => x.JobCode).ToList();
            }
        }

        /// <summary>
        /// Gets the batch job by identifier.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>
        /// Returns String
        /// </returns>
        public string GetJobCodeById(long id)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.BatchJobs.FirstOrDefault(x => x.Id == id)?.JobCode;
            }
        }

        /// <summary>
        /// Gets the status.
        /// </summary>
        /// <param name="jobCode">The job code.</param>
        /// <returns>
        /// Returns status of batch job.
        /// </returns>
        public bool GetStatus(string jobCode)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.BatchJobs.Where(x => x.JobCode == jobCode).Select(x => x.Status).FirstOrDefault();
            }
        }

        /// <summary>
        /// Changes the status.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <param name="status">if set to <c>true</c> when status is on.</param>
        /// <returns>
        /// Returns last updated on
        /// </returns>
        public DateTime? ChangeStatus(long id, bool status)
        {
            DateTime? lastUpdatedOn = null;
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var batchJob = ctx.BatchJobs.FirstOrDefault(x => x.Id == id);
                if (batchJob != null)
                {
                    batchJob.Status = status;
                    batchJob.LastUpdatedOn = DateTime.Now;
                    ctx.SaveChanges();
                    lastUpdatedOn = batchJob.LastUpdatedOn;
                }
            }
            return lastUpdatedOn;
        }

        /// <summary>
        /// Gets the batch job details.
        /// </summary>
        /// <param name="batchJobId">The batch job identifier.</param>
        /// <returns>
        /// Returns batch job details.
        /// </returns>
        public BatchJob GetBatchJobDetails(long batchJobId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.BatchJobs.FirstOrDefault(x => x.Id == batchJobId);
            }
        }

        /// <summary>
        /// Gets the batch job details.
        /// </summary>
        /// <param name="jobCode">The job code.</param>
        /// <returns>
        /// Returns batch job details.
        /// </returns>
        public BatchJob GetBatchJobDetails(string jobCode)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.BatchJobs.FirstOrDefault(x => x.JobCode == jobCode);
            }
        }

        /// <summary>
        /// Saves the batch job details.
        /// </summary>
        /// <param name="batchJobData">The batch job data.</param>
        public void SaveBatchJobDetails(BatchJob batchJobData)
        {
            if (batchJobData != null)
            {
                using (var ctx = new LegalIntelligenceEntitiesExtended())
                {
                    var batchJobDetails = ctx.BatchJobs.FirstOrDefault(x => x.Id == batchJobData.Id);
                    if (batchJobDetails != null)
                    {
                        batchJobDetails.ToRecipients = batchJobData.ToRecipients;
                        batchJobDetails.CcRecipients = batchJobData.CcRecipients;
                        ctx.SaveChanges();
                    }
                }
            }
        }

        /// <summary>
        /// Gets the recipients.
        /// </summary>
        /// <param name="jobCode">The job code.</param>
        /// <returns>
        /// Returns recipients e-mail address
        /// </returns>
        public BatchJobDTO GetRecipients(string jobCode)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.BatchJobs.Where(x => x.JobCode == jobCode).Select(x => new BatchJobDTO { ToRecipients = x.ToRecipients, CcRecipients = x.CcRecipients }).FirstOrDefault();
            }
        }


        /// <summary>
        /// Gets the job identifier.
        /// </summary>
        /// <param name="jobCode">The job code.</param>
        /// <returns>
        /// Returns the job identifier.
        /// </returns>
        public long? GetJobId(string jobCode)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.BatchJobs.FirstOrDefault(x => x.JobCode == jobCode)?.Id;
            }
        }

        #endregion
    }
}
