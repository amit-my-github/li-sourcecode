using AutoMapper;
using LI.Data.Entity;
using LI.Data.Repository.Settings;
using LI.Model.BusinessModel.Settings;
using System.Collections.Generic;

namespace LI.BusinessLayer.Settings
{
    /// <summary>
    /// Batch job management class
    /// </summary>
    public class BatchJobProvider : BusinessBase, IBatchJobProvider
    {
        #region Member variables        

        /// <summary>
        /// The batch job repository
        /// </summary>
        private readonly IBatchJobRepository _batchJobRepository;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="BatchJobProvider" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="batchJobRepository">The batch job repository.</param>
        public BatchJobProvider(string subSiteCode, IBatchJobRepository batchJobRepository)
        {
            _batchJobRepository = batchJobRepository;
            SubSiteCode = subSiteCode;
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
            return Mapper.Map<ICollection<BatchJob>, ICollection<BatchJobData>>(_batchJobRepository.GetBatchJobs());
        }

        /// <summary>
        /// Gets the status.
        /// </summary>
        /// <param name="jobCode">The job code.</param>
        /// <returns>
        /// Returns true if batch job active; otherwise false.
        /// </returns>
        public bool GetStatus(string jobCode)
        {
            return _batchJobRepository.GetStatus(jobCode);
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
            var batchJobData = new BatchJobData();
            var batchJobDetails = _batchJobRepository.GetBatchJobDetails(batchJobId);
            if (batchJobDetails != null)
            {
                batchJobData = Mapper.Map<BatchJob, BatchJobData>(batchJobDetails);
            }
            return batchJobData;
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
            var batchJobCode = string.Empty;
            if (batchJobId > 0)
            {
                batchJobCode = _batchJobRepository.GetJobCodeById(batchJobId);
            }
            return batchJobCode;
        }

        #endregion
    }
}
