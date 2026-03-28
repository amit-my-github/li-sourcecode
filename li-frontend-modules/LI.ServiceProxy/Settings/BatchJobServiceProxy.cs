using LI.Model.BusinessModel.Settings;
using System;
using System.Collections.Generic;
using System.Globalization;

namespace LI.ServiceProxy.Settings
{
    /// <summary>
    /// Batch job service proxy class
    /// </summary>
    public class BatchJobServiceProxy : ServiceProxyBase, IBatchJobServiceProxy
    {
        #region Constructors & Finalizers        
        /// <summary>
        /// Initializes a new instance of the <see cref="BatchJobServiceProxy"/> class.
        /// </summary>
        /// <param name="siteCode">The site code.</param>
        public BatchJobServiceProxy(string siteCode)
        {
            ServiceUrlPrefix = "api/Settings/BatchJob/";
            SubSiteCode = siteCode;
        }
        #endregion

        #region Methods

        /// <summary>
        /// Gets the job data.
        /// </summary>
        /// <returns>
        /// Returns list of job
        /// </returns>
        public ICollection<BatchJobData> GetBatchJobs()
        {
            return GetRequest<ICollection<BatchJobData>>("GetBatchJobs", null);
        }

        /// <summary>
        /// Changes the status.
        /// </summary>
        /// <param name="batchJobData">The batch job data.</param>
        /// <returns>
        /// Returns last updated on
        /// </returns>
        public DateTime? ChangeStatus(BatchJobStatusUpdateRequest batchJobData)
        {
            return MakeRequest<DateTime?, BatchJobStatusUpdateRequest>("ChangeStatus", ServiceRequestType.Post, batchJobData);
        }

        /// <summary>
        /// Gets the batch job run details.
        /// </summary>
        /// <param name="batchJobId">The batch job identifier.</param>
        /// <param name="startOffset">The start offset.</param>
        /// <returns>
        /// Returns batch job run details.
        /// </returns>
        public BatchJobRunHistoryResponse GetBatchJobRunDetails(long batchJobId, int startOffset)
        {
            var queryParam = new Dictionary<string, string>
            {
                {"batchJobId", batchJobId.ToString(CultureInfo.InvariantCulture)},
                {"startOffset", startOffset.ToString(CultureInfo.InvariantCulture)}
            };
            return GetRequest<BatchJobRunHistoryResponse>("GetBatchJobRunDetails", queryParam);
        }

        /// <summary>
        /// Gets the batch job details.
        /// </summary>
        /// <param name="batchJobId">The batch job identifier.</param>
        /// <returns>
        /// Returns batch job details.
        /// </returns>
        public BatchJobData GetBatchJobDetails(long batchJobId)
        {
            var queryParam = new Dictionary<string, string>
            {
                {"batchJobId", batchJobId.ToString(CultureInfo.InvariantCulture)}
            };
            return GetRequest<BatchJobData>("GetBatchJobDetails", queryParam);
        }

        /// <summary>
        /// Saves the batch job details.
        /// </summary>
        /// <param name="batchJobData">The batch job data.</param>
        /// <returns>
        /// Returns the status of operation.
        /// </returns>
        public string SaveBatchJobDetails(BatchJobData batchJobData)
        {
            return MakeRequest<string, BatchJobData>("SaveBatchJobDetails", ServiceRequestType.Post, batchJobData);
        }

        /// <summary>
        /// Gets the batch job code.
        /// </summary>
        /// <param name="batchJobId">The batch job identifier.</param>
        /// <returns>
        /// Returns the batch job code.
        /// </returns>
        public string GetBatchJobCode(long batchJobId)
        {
            var queryParam = new Dictionary<string, string>
            {
                {"batchJobId", batchJobId.ToString(CultureInfo.InvariantCulture)}
            };
            return GetRequest<string>("GetBatchJobCode", queryParam);
        }

        #endregion

    }
}
