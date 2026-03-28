using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Logging.Cleanup;
using LI.BusinessLayer.Settings;
using LI.BusinessLayer.Solr;
using LI.Core.Common.Constants;
using LI.Logging.Log4NetLogger;
using LI.Model.BusinessModel.Settings;
using LI.SolrClient;
using LI.SolrClient.Configuration;
using LI.SolrClient.Query;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Net;

namespace LI.BusinessLayer.Logging
{
    /// <summary>
    /// Log cleaner class.
    /// </summary>
    /// <seealso cref="BusinessBase" />
    /// <seealso cref="ILogCleaner" />
    public class LogCleaner : BusinessBase, ILogCleaner
    {

        #region Member variables

        /// <summary>
        /// The security log query provider
        /// </summary>
        private readonly ISecurityLogQueryProvider _securityLogQueryProvider;

        /// <summary>
        /// The usage log query provider
        /// </summary>
        private readonly IUsageLogQueryProvider _usageLogQueryProvider;

        /// <summary>
        /// The solr indexer
        /// </summary>
        private readonly ISolrIndexer _solrIndexer;

        /// <summary>
        /// The batch job provider
        /// </summary>
        private readonly IBatchJobProvider _batchJobProvider;

        /// <summary>
        /// The batch job manager
        /// </summary>
        private readonly IBatchJobManager _batchJobManager;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="LogCleaner"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="securityLogQueryProvider">The security log query provider.</param>
        /// <param name="usageLogQueryProvider">The usage log query provider.</param>
        /// <param name="solrIndexer">The solr indexer.</param>
        /// <param name="batchJobProvider">The batch job provider.</param>
        /// <param name="batchJobManager">The batch job manager.</param>
        public LogCleaner(string subSiteCode, ISecurityLogQueryProvider securityLogQueryProvider, IUsageLogQueryProvider usageLogQueryProvider, ISolrIndexer solrIndexer, IBatchJobProvider batchJobProvider, IBatchJobManager batchJobManager)
        {
            _securityLogQueryProvider = securityLogQueryProvider;
            _usageLogQueryProvider = usageLogQueryProvider;
            _solrIndexer = solrIndexer;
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
            _securityLogQueryProvider.SubSiteCode = subSiteCode;
            _usageLogQueryProvider.SubSiteCode = subSiteCode;
            _batchJobManager.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _securityLogQueryProvider.UiCultureCode = uiCultureCode;
            _usageLogQueryProvider.UiCultureCode = uiCultureCode;
            _batchJobManager.UiCultureCode = uiCultureCode;
        }
        
        /// <summary>
        /// Cleanups this instance.
        /// </summary>
        /// <returns>
        /// Return status of cleanup log process.
        /// </returns>
        public string Cleanup()
        {
            string status;
            if (_batchJobProvider.GetStatus(BatchJobCodes.AppUsageAndSecurityLogCleanupService))
            {
                ApplicationLogManager.Logger.Info(message: "Logs cleanup process is started.");
                var batchJobRunData = new BatchJobRunData
                {
                    StartTime = DateTime.Now,
                    BatchJobCode = BatchJobCodes.AppUsageAndSecurityLogCleanupService
                };
                batchJobRunData.Id = _batchJobManager.AddBatchJobExecutionDetails(batchJobRunData);
                ApplicationLogManager.Logger.Info("Usage logs cleanup process is started.");
                var cleanupStatusOfUsageLogs = CleanupUsageLogs();
                ApplicationLogManager.Logger.Info(cleanupStatusOfUsageLogs == HttpStatusCode.OK ? "Usage logs cleanup process is completed." : string.Format(CultureInfo.InvariantCulture, "Usage logs cleanup process is aborted. Status - {0}", cleanupStatusOfUsageLogs));

                ApplicationLogManager.Logger.Info("Security logs cleanup process is started.");
                var cleanupStatusOfSecurityLogs = CleanupSecurityLogs();
                ApplicationLogManager.Logger.Info(cleanupStatusOfSecurityLogs == HttpStatusCode.OK ? "Security logs cleanup process is completed." : string.Format(CultureInfo.InvariantCulture, "Security logs cleanup process is aborted. Status - {0}", cleanupStatusOfSecurityLogs));
                ApplicationLogManager.Logger.Info("Logs cleanup process is completed.");
                status = cleanupStatusOfSecurityLogs == HttpStatusCode.OK ? ResponseStatus.Success : ResponseStatus.Failure;
                batchJobRunData.Status = string.Equals(status, ResponseStatus.Success) ? BatchJobExecutionStatus.Success : BatchJobExecutionStatus.Failed;
                batchJobRunData.EndTime = DateTime.Now;
                _batchJobManager.UpdateBatchJobExecutionDetails(batchJobRunData);
            }
            else
            {
                var batchJobRunData = new BatchJobRunData
                {
                    StartTime = DateTime.Now,
                    BatchJobCode = BatchJobCodes.AppUsageAndSecurityLogCleanupService,
                    Status = BatchJobExecutionStatus.Inactive,
                    EndTime = DateTime.Now
                };
                ApplicationLogManager.Logger.Info(message: ResponseStatus.BatchJobNotActive);
                status = ResponseStatus.BatchJobNotActive;
                _batchJobManager.AddBatchJobExecutionDetails(batchJobRunData);
            }
            return status;
        }

        /// <summary>
        /// Cleanups the usage logs.
        /// </summary>
        /// <returns>
        /// Returns status of usage logs cleanup.
        /// </returns>
        private HttpStatusCode CleanupUsageLogs()
        {
            var queries = _usageLogQueryProvider.GetQueries();
            return DeleteLogs(SolrUrlProvider.GetUsageLogUrl(SubSiteCode), queries);
        }

        /// <summary>
        /// Cleanups the security logs.
        /// </summary>
        /// <returns>
        /// Returns status of security logs cleanup.
        /// </returns>
        private HttpStatusCode CleanupSecurityLogs()
        {
            var queries = _securityLogQueryProvider.GetQueries();
            return DeleteLogs(SolrUrlProvider.GetSecurityLogUrl(SubSiteCode), queries);
        }

        /// <summary>
        /// Deletes the logs.
        /// </summary>
        /// <param name="solrUrl">The solr URL.</param>
        /// <param name="queries">The queries.</param>
        /// <returns>
        /// Returns status of delete logs.
        /// </returns>
        private HttpStatusCode DeleteLogs(string solrUrl, IEnumerable<ISolrQuery> queries)
        {
            var configuration = new SolrConfiguration(solrUrl, ConfigurationParameter.SolrRequestTimeout);
            var status = _solrIndexer.Delete(configuration, null, new List<ISolrQuery> { new SolrMultipleCriteriaQuery(queries, QueryOperator.Or) });
            _solrIndexer.Commit(configuration);
            return status;
        }

        #endregion

    }
}
