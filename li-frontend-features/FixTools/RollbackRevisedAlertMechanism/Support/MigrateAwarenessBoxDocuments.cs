using LI.Core.Common.Constants;
using LI.Core.Solr.Field;
using LI.SolrClient;
using LI.SolrClient.Commands;
using LI.SolrClient.Configuration;
using LI.SolrClient.Core.DataType;
using LI.SolrClient.Extensions;
using LI.SolrClient.Query;
using LI.SolrClient.Results;
using LI.SolrClient.Search;
using RollbackRevisedAlertMechanism.Data;
using RollbackRevisedAlertMechanism.Logging;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using ApplicationSetting = RollbackRevisedAlertMechanism.Configuration.ApplicationSetting;

namespace RollbackRevisedAlertMechanism.Support
{
    /// <summary>
    /// Migrate awareness box documents class
    /// </summary>
    /// <seealso cref="RollbackRevisedAlertMechanism.Support.IMigrateAwarenessBoxDocuments" />
    /// <seealso cref="IMigrateAwarenessBoxDocuments" />
    public class MigrateAwarenessBoxDocuments : IMigrateAwarenessBoxDocuments
    {

        #region Member variables

        /// <summary>
        /// The logger
        /// </summary>
        private readonly ILogger _logger;

        /// <summary>
        /// The solr searcher
        /// </summary>
        private readonly ISolrSearcher _solrSearcher;

        /// <summary>
        /// The solr indexer
        /// </summary>
        private readonly ISolrIndexer _solrIndexer;

        /// <summary>
        /// The updated view ids
        /// </summary>
        private ICollection<string> _updatedViewIds;

        /// <summary>
        /// The total views to be migrate
        /// </summary>
        private long _totalViewsToBeMigrate;
        
        /// <summary>
        /// The total views migrated
        /// </summary>
        private long _totalViewsMigrated;

        /// <summary>
        /// The is perform commit in solr
        /// </summary>
        private bool _isPerformCommitInSolr;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="MigrateAwarenessBoxDocuments" /> class.
        /// </summary>
        /// <param name="logger">The logger.</param>
        /// <param name="solrSearcher">The solr searcher.</param>
        /// <param name="solrIndexer">The solr indexer.</param>
        public MigrateAwarenessBoxDocuments(ILogger logger, ISolrSearcher solrSearcher, ISolrIndexer solrIndexer)
        {
            _logger = logger;
            _solrSearcher = solrSearcher;
            _solrIndexer = solrIndexer;
            _isPerformCommitInSolr = false;
            _updatedViewIds = new List<string>();
            _totalViewsToBeMigrate = 0;
            _totalViewsMigrated = 0;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Migrates the revised mechanism processed alerts.
        /// </summary>
        /// <param name="awarenessSentItems">The awareness sent items.</param>
        public void Migrate(ICollection<AwarenessSent> awarenessSentItems)
        {
            _updatedViewIds.Clear();
            _totalViewsToBeMigrate = awarenessSentItems.Count;
            var maxDegreeOfParallelism = ApplicationSetting.MaxDegreeOfParallelismForUser;
            Parallel.ForEach(awarenessSentItems, new ParallelOptions { MaxDegreeOfParallelism = maxDegreeOfParallelism == 0 ? -1 : maxDegreeOfParallelism }, MigrateAwarenessSentItem);
            PerformSolrCommit();
            ShowMigratedAwarenessSentViewIdInformation();
        }

        /// <summary>
        /// Migrates the awareness sent item.
        /// </summary>
        /// <param name="awarenessSentItem">The awareness sent item.</param>
        private void MigrateAwarenessSentItem(AwarenessSent awarenessSentItem)
        {
            var logData = new LogData {AlertId = awarenessSentItem.AlertId, UserId = awarenessSentItem.UserId, Source = awarenessSentItem.Source, ViewId = awarenessSentItem.ViewId};
            LogInformation(logData, "Migration process start.");
            UpdateAwarenessBoxDocuments(awarenessSentItem, logData);
            Interlocked.Increment(ref _totalViewsMigrated);
            _logger.Info(new LogData {Message = $"Overall {Interlocked.Read(ref _totalViewsMigrated)} view(s)/{_totalViewsToBeMigrate} view(s) = {Interlocked.Read(ref _totalViewsMigrated) * 100 / _totalViewsToBeMigrate}% revised alert mechanism rollback process complete." });
            LogInformation(logData, "Migration process complete.");
        }

        /// <summary>
        /// Updates the awareness box documents.
        /// </summary>
        /// <param name="awarenessSentItem">The awareness sent item.</param>
        /// <param name="logData">The log data.</param>
        private void UpdateAwarenessBoxDocuments(AwarenessSent awarenessSentItem, LogData logData)
        {
            var awarenessBoxIds = GetAwarenessBoxIds(awarenessSentItem.ViewId, logData);
            if (awarenessBoxIds != null && awarenessBoxIds.Count > 0)
            {
                LogInformation(logData, "Update awareness-box documents process start.");
                var solrConfiguration = new SolrConfiguration(ApplicationSetting.SolrAwarenessBoxUrlMaster, ApplicationSetting.SolrRequestTimeout);
                var solrDocuments = new List<SolrDocument>();
                var counter = 0;
                var documentCounter = 0;
                var modifiedField = awarenessSentItem.TimeSent.HasValue
                    ? new DocumentField(AwarenessBoxIndex.TimeSent, new SolrDate(awarenessSentItem.TimeSent.Value)) { FieldUpdateMode = UpdateMode.Set }
                    : new DocumentField(AwarenessBoxIndex.ViewId, awarenessSentItem.ViewId) { FieldUpdateMode = "remove" };
                LogInformation(logData, $"Total {awarenessBoxIds.Count} awareness-box documents needs to be update. ");
                foreach (var id in awarenessBoxIds)
                {
                    documentCounter += 1;
                    var fields = new List<DocumentField> {new DocumentField(AwarenessBoxIndex.Id, id), modifiedField};
                    counter += 1;
                    solrDocuments.Add(new SolrDocument { Fields = fields });
                    if (counter == ApplicationSetting.BunchSize)
                    {
                        _solrIndexer.Update(solrConfiguration, solrDocuments);
                        solrDocuments.Clear();
                        counter = 0;
                        LogInformation(logData, $"Updating awareness-box documents progress : {documentCounter} / {awarenessBoxIds.Count} = {(documentCounter * 100 / awarenessBoxIds.Count)}%.");
                    }
                }
                if (solrDocuments.Count > 0)
                {
                    _solrIndexer.Update(solrConfiguration, solrDocuments);
                    solrDocuments.Clear();
                    LogInformation(logData, $"Updating awareness-box documents progress : {documentCounter} / {awarenessBoxIds.Count} = {(documentCounter * 100 / awarenessBoxIds.Count)}%.");
                }
                if (!_isPerformCommitInSolr && documentCounter > 0)
                {
                    _isPerformCommitInSolr = true;
                }
                _updatedViewIds.Add($"\"{awarenessSentItem.ViewId}\"");
                LogInformation(logData, $"Total {documentCounter} awareness-box documents updated.");
                LogInformation(logData, "Update awareness-box documents process complete.");
                awarenessBoxIds.Clear();
            }
            else
            {
                LogWarning(logData, "Associated awareness-box documents not found.");
            }
        }

        /// <summary>
        /// Gets the unsent awareness box identifiers.
        /// </summary>
        /// <param name="viewId">The view identifier.</param>
        /// <param name="logData">The log data.</param>
        /// <returns>
        /// Returns unsent awareness box identifiers
        /// </returns>
        private ICollection<string> GetAwarenessBoxIds(string viewId, LogData logData)
        {
            LogInformation(logData, "Fetching awareness-box identifiers process start.");
            var solrConfiguration = new SolrConfiguration(ApplicationSetting.SolrAwarenessBoxUrlMaster, ApplicationSetting.SolrRequestTimeout);
            var documents = new List<SolrDocument>();
            var start = 0;
            var totalDocuments = 0;
            var fetchedDocuments = 0;
            var queryBuilder = new QueryBuilder(new SolrFieldQuery(AwarenessBoxIndex.ViewId, viewId))
            {
                Rows = ApplicationSetting.BunchSize,
                Fields = new[] { AwarenessBoxIndex.Id },
                FilterQueries = new List<ISolrQuery>{
                    new SolrFieldQuery(AwarenessBoxIndex.AwarenessType, AwarenessType.Alert),
                    new SolrHasValueQuery(AwarenessBoxIndex.TimeSent).Not()
                }
            };
            do
            {
                queryBuilder.Start = start;
                var result = _solrSearcher.Search(solrConfiguration, queryBuilder);
                if (result?.Documents == null || result.Documents.Count == 0 || result.NumberFound == 0)
                {
                    break;
                }
                documents.AddRange(result.Documents);
                if (start == 0)
                {
                    totalDocuments = result.NumberFound;
                }
                fetchedDocuments += result.Documents.Count;
                start += ApplicationSetting.BunchSize;
                LogInformation(logData, $"Fetching awareness-box identifiers progress : {fetchedDocuments} / {totalDocuments} = {fetchedDocuments * 100 / totalDocuments}%.");
            } while (totalDocuments > fetchedDocuments);
            LogInformation(logData, $"Total {documents.Count} awareness-box document(s) will be updated.");
            LogInformation(logData, "Fetching awareness-box identifiers process complete.");
            return ParseAwarenessBoxDocuments(documents);
        }

        /// <summary>
        /// Parses the awareness box document ids.
        /// </summary>
        /// <param name="documents">The documents.</param>
        /// <returns>
        /// Returns unsent awareness box documents ids
        /// </returns>
        private static ICollection<string> ParseAwarenessBoxDocuments(ICollection<SolrDocument> documents)
        {
            var awarenessBoxIds = new List<string>();
            if (documents.Count > 0)
            {
                var validDocumentIds = documents.Select(document => document.GetValue<string>(AwarenessBoxIndex.Id)).ToList();
                if (validDocumentIds.Count > 0)
                {
                    awarenessBoxIds.AddRange(validDocumentIds);
                }
            }
            return awarenessBoxIds;
        }

        /// <summary>
        /// Perform commit for the Solr instance.
        /// </summary>
        private void PerformSolrCommit()
        {
            if (_isPerformCommitInSolr)
            {
                _solrIndexer.Commit(new SolrConfiguration(ApplicationSetting.SolrAwarenessBoxUrlMaster, ApplicationSetting.SolrRequestTimeout));
                _logger.Info(new LogData { Message = @"Solr commit done." });
            }
        }

        /// <summary>
        /// Shows the migrated awareness sent view identifier information.
        /// </summary>
        private void ShowMigratedAwarenessSentViewIdInformation()
        {
            if (_updatedViewIds.Count > 0)
            {
                _logger.Info(new LogData{Message = $"Migrated view identifier(s) are/is {string.Join(",", _updatedViewIds)}."});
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
