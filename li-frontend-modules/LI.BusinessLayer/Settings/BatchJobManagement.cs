using AutoMapper;
using LI.Core.Common.Constants;
using LI.Data.Entity;
using LI.Data.Repository.Settings;
using LI.Model.BusinessModel.Logging;
using LI.Model.BusinessModel.Settings;
using System;

namespace LI.BusinessLayer.Settings
{
    /// <summary>
    /// Batch job management class
    /// </summary>
    public class BatchJobManagement : BusinessBase, IBatchJobManagement
    {
        #region Member variables
        
        /// <summary>
        /// The batch job repository
        /// </summary>
        private readonly IBatchJobRepository _batchJobRepository;

        /// <summary>
        /// The logger
        /// </summary>
        private readonly Logging.ILogger _log;

        #endregion

        #region Constructors & Finalizers    

        /// <summary>
        /// Initializes a new instance of the <see cref="BatchJobManagement"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="batchJobRepository">The batch job repository.</param>
        /// <param name="log">The log.</param>
        public BatchJobManagement(string subSiteCode,  IBatchJobRepository batchJobRepository, Logging.ILogger log)
        {
            _batchJobRepository = batchJobRepository;
            _log = log;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods        

        /// <summary>
        /// Called when sub site code changed.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        public override void OnSubSiteCodeChange(string subSiteCode)
        {
            base.OnSubSiteCodeChange(subSiteCode);
            _log.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _log.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Changes the status.
        /// </summary>
        /// <param name="batchJobStatus">The batch job status.</param>
        /// <returns>
        /// Returns last updated on
        /// </returns>
        public DateTime? ChangeStatus(BatchJobStatusUpdateRequest batchJobStatus)
        {
            DateTime? lastUpdatedOn = null;
            if (batchJobStatus?.Id > 0)
            {
                lastUpdatedOn = _batchJobRepository.ChangeStatus(batchJobStatus.Id, batchJobStatus.Status);
                var jobCode = _batchJobRepository.GetJobCodeById(batchJobStatus.Id);
                LogBatchJobOnOff(batchJobStatus.Status ? EventType.BatchJobOn : EventType.BatchJobOff, batchJobStatus.UserId, jobCode);
            }
            return lastUpdatedOn;
        }

        /// <summary>
        /// Logs the batch job on off.
        /// </summary>
        /// <param name="eventId">The event identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="jobCode">The job code.</param>
        private void LogBatchJobOnOff(int eventId, int userId, string jobCode)
        {
            var changesMade = "Job code: " + jobCode;
            var logRequestData = new AppUsageLogRequest
            {
                EventId = eventId,
                ChangesMade = changesMade,
                ChangeByUserId = userId
            };
            _log.LogApplicationUsage(logRequestData);
        }

        /// <summary>
        /// Saves the batch job details.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns response status.
        /// </returns>
        public string SaveBatchJobDetails(BatchJobData requestData)
        {
            if (requestData != null)
            {
                var batchJobData = Mapper.Map<BatchJobData, BatchJob>(requestData);
                if (batchJobData != null)
                {
                    _batchJobRepository.SaveBatchJobDetails(batchJobData);
                    return  ResponseStatus.Success;
                }
            }
            return ResponseStatus.NoAccess;
        }

        #endregion
    }
}
