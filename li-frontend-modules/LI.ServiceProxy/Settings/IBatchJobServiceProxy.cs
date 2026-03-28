using LI.Model.BusinessModel.Settings;
using System;
using System.Collections.Generic;

namespace LI.ServiceProxy.Settings
{
    /// <summary>
    /// Interface for Batch job service proxy.
    /// </summary>
    public interface IBatchJobServiceProxy : IServiceProxyBase
    {
        /// <summary>
        /// Gets the job data.
        /// </summary>
        /// <returns>
        /// Returns list of job
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        ICollection<BatchJobData> GetBatchJobs();

        /// <summary>
        /// Changes the status.
        /// </summary>
        /// <param name="batchJobData">The batch job data.</param>
        /// <returns>
        /// Returns last updated on
        /// </returns>
        DateTime? ChangeStatus(BatchJobStatusUpdateRequest batchJobData);

        /// <summary>
        /// Gets the batch job run details.
        /// </summary>
        /// <param name="batchJobId">The batch job identifier.</param>
        /// <param name="startOffset">The start offset.</param>
        /// <returns>
        /// Returns batch job run details.
        /// </returns>
        BatchJobRunHistoryResponse GetBatchJobRunDetails(long batchJobId, int startOffset);

        /// <summary>
        /// Gets the batch job details.
        /// </summary>
        /// <param name="batchJobId">The batch job identifier.</param>
        /// <returns>
        /// Returns batch job details.
        /// </returns>
        BatchJobData GetBatchJobDetails(long batchJobId);

        /// <summary>
        /// Saves the batch job details.
        /// </summary>
        /// <param name="batchJobData">The batch job data.</param>
        /// <returns>
        /// Returns the status of operation.
        /// </returns>
        string SaveBatchJobDetails(BatchJobData batchJobData);

        /// <summary>
        /// Gets the batch job code.
        /// </summary>
        /// <param name="batchJobId">The batch job identifier.</param>
        /// <returns>
        /// Returns the batch job code.
        /// </returns>
        string GetBatchJobCode(long batchJobId);

    }
}
