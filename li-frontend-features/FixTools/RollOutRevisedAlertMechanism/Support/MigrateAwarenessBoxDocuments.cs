using LI.Core.Solr.Field;
using LI.SolrClient;
using LI.SolrClient.Commands;
using LI.SolrClient.Configuration;
using LI.SolrClient.Results;
using RollOutRevisedAlertMechanism.Configuration;
using RollOutRevisedAlertMechanism.Data;
using RollOutRevisedAlertMechanism.Logging;
using System;
using System.Collections.Generic;
using System.Linq;

namespace RollOutRevisedAlertMechanism.Support
{
    /// <summary>
    /// Migrate awareness box documents class
    /// </summary>
    public class MigrateAwarenessBoxDocuments : IMigrateAwarenessBoxDocuments
    {

        #region Member variables

        /// <summary>
        /// The logger
        /// </summary>
        private readonly ILogger _logger;

        /// <summary>
        /// The solr indexer
        /// </summary>
        private readonly ISolrIndexer _solrIndexer;

        /// <summary>
        /// The is perform commit in solr
        /// </summary>
        private bool _isPerformCommitInSolr;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="MigrateAwarenessBoxDocuments" /> class.
        /// </summary>
        /// <param name="solrIndexer">The solr indexer.</param>
        /// <param name="logger">The logger.</param>
        public MigrateAwarenessBoxDocuments(ISolrIndexer solrIndexer, ILogger logger)
        {
            _solrIndexer = solrIndexer;
            _logger = logger;
            _isPerformCommitInSolr = false;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Migrates the specified unsent documents.
        /// </summary>
        /// <param name="unsentDocuments">The unsent documents.</param>
        /// <param name="userId">The user identifier.</param>
        public void Migrate(ICollection<AwarenessBoxDocument> unsentDocuments, int userId)
        {
            if (userId > 0)
            {
                _logger.Info(new LogData { Message = "Migration process is start.", UserId = userId });
                var isCombinedEmailPreference = IsCombinedEmailPreference(userId);
                var unsentDocumentAlertIds = unsentDocuments.Select(x => x.AlertId).Distinct().ToList();
                var totalUnsentDocumentAlertProcessed = 0;
                foreach (var alertId in unsentDocumentAlertIds)
                {
                    var sources = unsentDocuments.Where(x =>x.AlertId == alertId && !string.IsNullOrWhiteSpace(x.Source)).Select(x => x.Source).Distinct().ToList();
                    if (sources.Count > 0 && (isCombinedEmailPreference || IsSeparateIssueForEachSource(alertId)))
                    {
                        foreach (var source in sources)
                        {
                            var viewId = GetUnsentAlertViewId(userId, alertId, source);
                            var awarenessBoxIds = unsentDocuments.Where(x => x.AlertId == alertId && string.Equals(x.Source, source, StringComparison.OrdinalIgnoreCase)).Select(x => x.Id).ToList();
                            UpdateUnsentAwarenessBoxDocuments(userId, alertId, source, viewId, awarenessBoxIds);
                        }
                    }
                    else
                    {
                        var viewId = GetUnsentAlertViewId(userId, alertId, null);
                        var awarenessBoxIds = unsentDocuments.Where(x => x.AlertId == alertId).Select(x => x.Id).ToList();
                        UpdateUnsentAwarenessBoxDocuments(userId, alertId, null, viewId, awarenessBoxIds);
                    }
                    ++totalUnsentDocumentAlertProcessed;
                    _logger.Info(new LogData { Message = $"Migration process : {totalUnsentDocumentAlertProcessed} / {unsentDocumentAlertIds.Count} = {(totalUnsentDocumentAlertProcessed * 100 / unsentDocumentAlertIds.Count)}%.", UserId = userId, AlertId = alertId});
                }
                _logger.Info(new LogData { Message = "Migration process complete.", UserId = userId });
            }
        }

        /// <summary>
        /// Perform commit for the Solr instance.
        /// </summary>
        public void PerformSolrCommit()
        {
            if (_isPerformCommitInSolr)
            {
                _solrIndexer.Commit(new SolrConfiguration(ApplicationSetting.SolrAwarenessBoxUrlMaster, ApplicationSetting.SolrRequestTimeout));
                _logger.Info(new LogData { OtherDetails = @"Solr commit done." });
            }
        }

        /// <summary>
        /// Determines whether user has combined email preference setup.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        ///   <c>true</c> if  user has combined email preference setup; otherwise, <c>false</c>.
        /// </returns>
        private static bool IsCombinedEmailPreference(int userId)
        {
            var query = "SELECT ISNULL(SendCombineAlertEmail, 0) FROM UserPreferences WHERE UserID = @UserId";
            using (var objDb = new DatabaseHelper(ApplicationSetting.DatabaseConnectionString))
            {
                objDb.AddParameter("@UserId", userId);
                var result = objDb.ExecuteScalar(query);
                return result != null && Convert.ToBoolean(result);
            }
        }
        
        /// <summary>
        /// Determines whether alert has setting for separate issue for each source.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        /// <returns>
        ///   <c>true</c> if alert has setting for separate issue for each source; otherwise, <c>false</c>.
        /// </returns>
        private static bool IsSeparateIssueForEachSource(int alertId)
        {
            var query = "SELECT ISNULL(IsSeparateCC, 0) FROM Alert WHERE ID =  @AlertId AND SearchType IN ('DocumentBrowserWithBron', 'current content')";
            using (var objDb = new DatabaseHelper(ApplicationSetting.DatabaseConnectionString))
            {
                objDb.AddParameter("@AlertId", alertId);
                var result = objDb.ExecuteScalar(query);
                return result != null && Convert.ToBoolean(result);
            }
        }

        /// <summary>
        /// Gets the unsent alert view identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="alertId">The alert identifier.</param>
        /// <param name="source">The source.</param>
        /// <returns>
        /// Returns String
        /// </returns>
        private static string GetUnsentAlertViewId(int userId, int alertId, string source)
        {
            var viewId = Guid.NewGuid().ToString();
            var query = !string.IsNullOrWhiteSpace(source) ? "INSERT INTO AwarenessSent (ViewId, UserId, AlertId, Source) VALUES (@ViewId, @UserId, @AlertId, @Source)" : "INSERT INTO AwarenessSent (ViewId, UserId, AlertId) VALUES (@ViewId, @UserId, @AlertId)";
            using (var objDb = new DatabaseHelper(ApplicationSetting.DatabaseConnectionString))
            {
                objDb.AddParameter("@ViewId", viewId);
                objDb.AddParameter("@UserId", userId);
                objDb.AddParameter("@AlertId", alertId);
                if (!string.IsNullOrWhiteSpace(source))
                {
                    objDb.AddParameter("@Source", source);
                }
                objDb.ExecuteNonQuery(query);
            }
            return viewId;
        }

        /// <summary>
        /// Updates the unsent awareness box documents.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="alertId">The alert identifier.</param>
        /// <param name="source">The source.</param>
        /// <param name="viewId">The view identifier.</param>
        /// <param name="awarenessBoxIds">The awareness box identifiers.</param>
        private void UpdateUnsentAwarenessBoxDocuments(int userId, int alertId, string source, string viewId, ICollection<string> awarenessBoxIds)
        {
            var logData = new LogData {AlertId = alertId, UserId = userId, Source = source};
            if (awarenessBoxIds != null && awarenessBoxIds.Count > 0)
            {
                LogInformation(logData, "Update awareness-box operation is start.");
                var solrConfiguration = new SolrConfiguration(ApplicationSetting.SolrAwarenessBoxUrlMaster, ApplicationSetting.SolrRequestTimeout);
                var solrDocuments = new List<SolrDocument>();
                var counter = 0;
                var documentCounter = 0;
                foreach (var id in awarenessBoxIds)
                {
                    documentCounter += 1;
                    var fields = new List<DocumentField>
                    {
                        new DocumentField(AwarenessBoxIndex.Id, id),
                        new DocumentField(AwarenessBoxIndex.ViewId, viewId) {FieldUpdateMode = UpdateMode.Set}
                    };
                    counter += 1;
                    solrDocuments.Add(new SolrDocument { Fields = fields });
                    if (counter == ApplicationSetting.BunchSize)
                    {
                        _solrIndexer.Update(solrConfiguration, solrDocuments);
                        solrDocuments.Clear();
                        counter = 0;
                        LogInformation(logData, $"Updating awareness-box documents  progress : {documentCounter} / {awarenessBoxIds.Count} = {(documentCounter * 100 / awarenessBoxIds.Count)}%.");
                    }
                }
                if (solrDocuments.Count > 0)
                {
                    _solrIndexer.Update(solrConfiguration, solrDocuments);
                    solrDocuments.Clear();
                    LogInformation(logData, $"Updating awareness-box documents  progress : {documentCounter} / {awarenessBoxIds.Count} = {(documentCounter * 100 / awarenessBoxIds.Count)}%.");
                }
                if (!_isPerformCommitInSolr && documentCounter > 0)
                {
                    _isPerformCommitInSolr = true;
                }
                LogInformation(logData, $"Total {documentCounter} awareness documents updated.");
                LogInformation(logData, "Update awareness-box operation is complete.");
            }
            else
            {
                LogWarning(logData, "Awareness-box documents not found.");
            }
        }

        /// <summary>
        /// Logs the information.
        /// </summary>
        /// <param name="logData">The log data.</param>
        /// <param name="message">The message.</param>
        private void LogInformation(LogData logData, string message)
        {
            if (!string.IsNullOrWhiteSpace(message))
            {
                logData.Message = message;
            }
            _logger.Info(logData);
        }

        /// <summary>
        /// Logs the warning.
        /// </summary>
        /// <param name="logData">The log data.</param>
        /// <param name="message">The message.</param>
        private void LogWarning(LogData logData, string message)
        {
            if (!string.IsNullOrWhiteSpace(message))
            {
                logData.Message = message;
            }
            _logger.Warning(logData);
        }

        #endregion
    }
}
