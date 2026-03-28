using LI.Model.BusinessModel.Settings;
using System.Collections.Generic;

namespace LI.BusinessLayer.Settings
{
    /// <summary>
    /// Interface for the batch job management.
    /// </summary>
    public interface IBatchJobProvider : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Gets the job data.
        /// </summary>
        /// <returns>
        /// Returns list of job
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        ICollection<BatchJobData> GetBatchJobs();

        /// <summary>
        /// Gets the status.
        /// </summary>
        /// <param name="jobCode">The job code.</param>
        /// <returns>
        /// Returns true if batch job active; otherwise false.
        /// </returns>
        bool GetStatus(string jobCode);

        /// <summary>
        /// Gets the batch job details.
        /// </summary>
        /// <param name="batchJobId">The batch job identifier.</param>
        /// <returns>
        /// Returns batch job details.
        /// </returns>
        BatchJobData GetBatchJobDetails(long batchJobId);

        /// <summary>
        /// Gets the batch job code.
        /// </summary>
        /// <param name="batchJobId">The batch job identifier.</param>
        /// <returns>
        /// Returns the batch job code.
        /// </returns>
        string GetBatchJobCode(long batchJobId);

        #endregion
    }
}
