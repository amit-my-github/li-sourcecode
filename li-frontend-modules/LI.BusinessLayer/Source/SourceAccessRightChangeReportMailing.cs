using LI.BusinessLayer.Settings;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Data.Repository.Company;
using LI.Logging.Log4NetLogger;
using LI.Model.BusinessModel.Settings;
using StructureMap;
using System;
using System.Globalization;
using System.Text;
using System.Threading.Tasks;

namespace LI.BusinessLayer.Source
{
    /// <summary>
    /// Source access right change report mailing class
    /// </summary>
    public class SourceAccessRightChangeReportMailing : BusinessBase, ISourceAccessRightChangeReportMailing
    {
        #region Member variables

        /// <summary>
        /// The parallel source access right change processor
        /// </summary>
        private ISourceAccessRightChangeProcessor _parallelSourceAccessRightChangeProcessor;

        /// <summary>
        /// The company repository
        /// </summary>
        private readonly ICompanyRepository _companyRepository;

        /// <summary>
        /// The batch job provider
        /// </summary>
        private readonly IBatchJobProvider _batchJobProvider;

        /// <summary>
        /// The batch job manager
        /// </summary>
        private readonly IBatchJobManager _batchJobManager;

        /// <summary>
        /// Gets or sets the source access right change processor.
        /// </summary>
        /// <value>
        /// The source access right change processor.
        /// </value>
        public ISourceAccessRightChangeProcessor SourceAccessRightChangeProcessor
        {
            get { return _parallelSourceAccessRightChangeProcessor ?? ObjectFactory.GetInstance<ISourceAccessRightChangeProcessor>(); }
            set { _parallelSourceAccessRightChangeProcessor = value; }
        }

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="SourceAccessRightChangeReportMailing"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="companyRepository">The company repository.</param>
        /// <param name="batchJobProvider">The batch job provider.</param>
        /// <param name="batchJobManager">The batch job manager.</param>
        public SourceAccessRightChangeReportMailing(string subSiteCode, ICompanyRepository companyRepository, IBatchJobProvider batchJobProvider, IBatchJobManager batchJobManager)
        {
            _companyRepository = companyRepository;
            _batchJobProvider = batchJobProvider;
            _batchJobManager = batchJobManager;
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
            _batchJobProvider.SubSiteCode = subSiteCode;
            _batchJobManager.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _batchJobProvider.UiCultureCode = uiCultureCode;
            _batchJobManager.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Perform user-wise process on source access rights change.
        /// </summary>
        /// <returns>
        /// Returns response status.
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes")]
        public string Process()
        {
            if (_batchJobProvider.GetStatus(BatchJobCodes.SourceAccessRightsChangeReportService))
            {
                var batchJobRunData = new BatchJobRunData { StartTime = DateTime.Now, BatchJobCode = BatchJobCodes.SourceAccessRightsChangeReportService };
                batchJobRunData.Id = _batchJobManager.AddBatchJobExecutionDetails(batchJobRunData);
                try
                {
                    var status = BatchJobExecutionStatus.Success;
                    var companyIds = _companyRepository.GetCompanyIdsForSendSourceAccessRightsChangeReport();
                    if (companyIds.HasItem())
                    {
                        ApplicationLogManager.Logger.Info(string.Format(CultureInfo.InvariantCulture, "{0} company data are found for source access rights change report.", companyIds.Count));
                        const int maxDegreeOfParallelism = 3;
                        Parallel.ForEach(companyIds, new ParallelOptions { MaxDegreeOfParallelism = maxDegreeOfParallelism }, companyId =>
                        {
                            try
                            {
                                SourceAccessRightChangeProcessor.ProcessSourceAccessRightChange(companyId);
                            }
                            catch (Exception exception)
                            {
                                var stackTrace = exception.Data["SourceAccessRights"] + exception.GetStackTrace();
                                ApplicationLogManager.Logger.Error(stackTrace);
                                status = BatchJobExecutionStatus.Failed;
                            }
                        });
                    }
                    else
                    {
                        ApplicationLogManager.Logger.Warn("No company data found to proceed for source access rights change report.");
                    }
                    UpdateBatchJobExecutionDetails(batchJobRunData, status);
                    return ResponseStatus.Success;
                }
                catch (Exception exception)
                {
                    var stackTrace = new StringBuilder(exception.Message + Environment.NewLine + exception.StackTrace);
                    while (exception.InnerException != null)
                    {
                        exception = exception.InnerException;
                        stackTrace.Insert(0, exception.Message + Environment.NewLine + exception.StackTrace + Environment.NewLine);
                    }
                    ApplicationLogManager.Logger.Error(stackTrace.ToString());
                    UpdateBatchJobExecutionDetails(batchJobRunData, BatchJobExecutionStatus.Failed);
                    return ResponseStatus.Failure;
                }
            }
            _batchJobManager.AddBatchJobExecutionDetails(new BatchJobRunData { StartTime = DateTime.Now, BatchJobCode = BatchJobCodes.SourceAccessRightsChangeReportService, Status = BatchJobExecutionStatus.Inactive, EndTime = DateTime.Now });
            return ResponseStatus.BatchJobNotActive;
        }

        /// <summary>
        /// Updates the batch job execution details.
        /// </summary>
        /// <param name="batchJobRunData">The batch job run data.</param>
        /// <param name="status">The status.</param>
        private void UpdateBatchJobExecutionDetails(BatchJobRunData batchJobRunData, string status)
        {
            batchJobRunData.Status = status;
            batchJobRunData.EndTime = DateTime.Now;
            _batchJobManager.UpdateBatchJobExecutionDetails(batchJobRunData);
        }

        #endregion

    }
}
