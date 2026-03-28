using AutoMapper;
using LI.BusinessLayer.Configuration;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Data.Entity;
using LI.Data.Repository.Settings;
using LI.Model.BusinessModel.Settings;
using System;
using System.Globalization;

namespace LI.BusinessLayer.Settings
{
    /// <summary>
    /// Batch job manager class.
    /// </summary>
    /// <seealso cref="BusinessBase" />
    /// <seealso cref="IBatchJobManager" />
    public class BatchJobManager : BusinessBase, IBatchJobManager
    {
        #region Member variables

        /// <summary>
        /// The batch job repository
        /// </summary>
        private readonly IBatchJobRepository _batchJobRepository;

        /// <summary>
        /// The batch job run detail repository;
        /// </summary>
        private readonly IBatchJobRunDetailRepository _batchJobRunDetailRepository;

        #endregion

        #region Constructors & Finalizers    

        /// <summary>
        /// Initializes a new instance of the <see cref="BatchJobManager" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="batchJobRepository">The batch job repository.</param>
        /// <param name="batchJobRunDetailRepository">The batch job run detail repository.</param>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Dav")]
        public BatchJobManager(string subSiteCode, IBatchJobRepository batchJobRepository, IBatchJobRunDetailRepository batchJobRunDetailRepository)
        {
            _batchJobRepository = batchJobRepository;
            _batchJobRunDetailRepository = batchJobRunDetailRepository;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods 

        /// <summary>
        /// Gets the batch job run details.
        /// </summary>
        /// <param name="batchJobId">The batch job identifier.</param>
        /// <param name="startOffset"></param>
        /// <returns>
        /// Returns batch job run details.
        /// </returns>
        public BatchJobRunHistoryResponse GetBatchJobRunDetails(long batchJobId, int startOffset)
        {
            var response = new BatchJobRunHistoryResponse();
            var batchJobRunDetails = _batchJobRunDetailRepository.GetBatchJobRunDetails(batchJobId, startOffset, ConfigurationParameter.PageSizeForAdminModule);
            if (batchJobRunDetails.HasItem())
            {
                var reportBasePath = ApplicationConfigurationManager.GetKey(ConfigKeys.OwnCloudWebBaseUrlForBatchJobReport, SubSiteCode, string.Empty);
                foreach (var batchJobRunDetail in batchJobRunDetails)
                {
                    var batchJobData = new BatchJobRunData
                    {
                        Id = batchJobRunDetail.Id,
                        BatchJobId = batchJobRunDetail.BatchJobId,
                        StartTime = batchJobRunDetail.StartTime,
                        EndTime = batchJobRunDetail.EndTime,
                        Status = batchJobRunDetail.Status
                    };
                    if (!string.IsNullOrWhiteSpace(batchJobRunDetail.ReportUploadPath))
                    {
                        batchJobData.ReportUploadPath = string.Concat(reportBasePath, batchJobRunDetail.ReportUploadPath);
                        var data = batchJobRunDetail.ReportUploadPath.Split('/');
                        batchJobData.DisplayPath = data[data.Length - 1];
                    }
                    response.BatchJobRunDetails.Add(batchJobData);
                }
            }
            response.TotalResult = _batchJobRunDetailRepository.GetTotalRunHistoryCount(batchJobId);
            response.BatchJobCode = _batchJobRepository.GetJobCodeById(batchJobId);
            return response;
        }

        /// <summary>
        /// Adds the batch job execution details.
        /// </summary>
        /// <param name="batchJobRunData">The batch job run data.</param>
        public long AddBatchJobExecutionDetails(BatchJobRunData batchJobRunData)
        {
            long batchJobRunDetailId = 0;
            if (batchJobRunData == null) return batchJobRunDetailId;
            batchJobRunData.BatchJobId = _batchJobRepository.GetJobId(batchJobRunData.BatchJobCode) ?? 0;
            var batchJobRunDetails = Mapper.Map<BatchJobRunData, BatchJobRunDetail>(batchJobRunData);
            batchJobRunDetailId = _batchJobRunDetailRepository.Add(batchJobRunDetails);
            return batchJobRunDetailId;
        }

        /// <summary>
        /// Updates the batch job execution details.
        /// </summary>
        /// <param name="batchJobRunData">The batch job run data.</param>
        public void UpdateBatchJobExecutionDetails(BatchJobRunData batchJobRunData)
        {
            if (batchJobRunData != null)
            {
                var batchJobRunDetails = Mapper.Map<BatchJobRunData, BatchJobRunDetail>(batchJobRunData);
                if (batchJobRunData.IsFileUploaded)
                {
                    var date = DateTime.Now;
                    batchJobRunDetails.ReportUploadPath = string.Format(CultureInfo.InvariantCulture, "/{0}/{1}/{2}/{3}/{4}", batchJobRunData.BatchJobCode.ToUpper(CultureInfo.InvariantCulture), date.Year, date.Month, date.ToString(DateFormat.ApplicationDefaultShortDateReverse, CultureInfo.InvariantCulture), batchJobRunData.FileName);
                }
                _batchJobRunDetailRepository.Update(batchJobRunDetails);
            }
        }

        #endregion
    }
}
