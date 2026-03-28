using LI.Model.BusinessModel.Settings;

namespace LI.BusinessLayer.Settings
{
    /// <summary>
    /// Interface for batch job manager class.
    /// </summary>
    /// <seealso cref="IBusinessBase" />
    public interface IBatchJobManager : IBusinessBase
    {
        #region Methods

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
        /// Adds the batch job execution details.
        /// </summary>
        /// <param name="batchJobRunData">The batch job run data.</param>
        /// <returns>
        /// Returns batch job run detail id.
        /// </returns>
        long AddBatchJobExecutionDetails(BatchJobRunData batchJobRunData);

        /// <summary>
        /// Updates the batch job execution details.
        /// </summary>
        /// <param name="batchJobRunData">The batch job run data.</param>
        void UpdateBatchJobExecutionDetails(BatchJobRunData batchJobRunData);

        #endregion
    }
}
