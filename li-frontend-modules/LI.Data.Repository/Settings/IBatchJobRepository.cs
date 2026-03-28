using LI.Data.Entity;
using System;
using System.Collections.Generic;
using LI.Data.Entity.DTO;

namespace LI.Data.Repository.Settings
{
    /// <summary>
    /// Interface of batch job repository.
    /// </summary>
    public interface IBatchJobRepository
    {
        #region Methods

        /// <summary>
        /// Get the jobs.
        /// </summary>
        /// <returns>
        /// Returns list of jobs
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        ICollection<BatchJob> GetBatchJobs();

        /// <summary>
        /// Gets the batch job by identifier.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>
        /// Returns String
        /// </returns>
        string GetJobCodeById(long id);

        /// <summary>
        /// Gets the status.
        /// </summary>
        /// <param name="jobCode">The job code.</param>
        /// <returns>
        /// Returns status of batch job.
        /// </returns>
        bool GetStatus(string jobCode);

        /// <summary>
        /// Changes the status.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <param name="status">if set to <c>true</c> when status is on.</param>
        /// <returns>
        /// Returns last updated on
        /// </returns>
        DateTime? ChangeStatus(long id, bool status);

        /// <summary>
        /// Gets the batch job details.
        /// </summary>
        /// <param name="batchJobId">The batch job identifier.</param>
        /// <returns>
        /// Returns batch job details.
        /// </returns>
        BatchJob GetBatchJobDetails(long batchJobId);

        /// <summary>
        /// Gets the batch job details.
        /// </summary>
        /// <param name="jobCode">The job code.</param>
        /// <returns>
        /// Returns batch job details.
        /// </returns>
        BatchJob GetBatchJobDetails(string jobCode);

        /// <summary>
        /// Saves the batch job details.
        /// </summary>
        /// <param name="batchJobData">The batch job data.</param>
        void SaveBatchJobDetails(BatchJob batchJobData);

        /// <summary>
        /// Gets the job identifier.
        /// </summary>
        /// <param name="jobCode">The job code.</param>
        /// <returns>
        /// Returns the job identifier.
        /// </returns>
        long? GetJobId(string jobCode);

        /// <summary>
        /// Gets the recipients.
        /// </summary>
        /// <param name="jobCode">The job code.</param>
        /// <returns>
        /// Returns recipients e-mail address
        /// </returns>
        BatchJobDTO GetRecipients(string jobCode);

        #endregion
    }
}
