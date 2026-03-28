using LI.Model.BusinessModel.Settings;
using System;

namespace LI.BusinessLayer.Settings
{
    /// <summary>
    /// Interface for the batch job management.
    /// </summary>
    public interface IBatchJobManagement : IBusinessBase
    {
        #region Method

        /// <summary>
        /// Changes the status.
        /// </summary>
        /// <param name="batchJobStatus">The batch job status.</param>
        /// <returns>
        /// Returns last updated on
        /// </returns>
        DateTime? ChangeStatus(BatchJobStatusUpdateRequest batchJobStatus);

        /// <summary>
        /// Saves the batch job details.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns response status.
        /// </returns>
        string SaveBatchJobDetails(BatchJobData requestData);

        #endregion
    }
}
