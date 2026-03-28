using FixSearchSuggestionLogTool.Configuration;
using FixSearchSuggestionLogTool.Logging;
using FixSearchSuggestionLogTool.Support;
using LI.SolrClient;
using LI.SolrClient.Commands;
using LI.SolrClient.Configuration;
using LI.SolrClient.Results;
using System;
using System.Collections.Generic;

namespace FixSearchSuggestionLogTool
{
    /// <summary>
    /// Processor class
    /// </summary>
    /// <seealso cref="FixSearchSuggestionLogTool.IProcessor" />
    public class Processor : IProcessor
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
        /// The application usage log provider
        /// </summary>
        private readonly IApplicationUsageLogProvider _applicationUsageLogProvider;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="Processor" /> class.
        /// </summary>
        /// <param name="logger">The logger.</param>
        /// <param name="solrIndexer">The solr indexer.</param>
        /// <param name="applicationUsageLogProvider">The application usage log provider.</param>
        public Processor(ILogger logger, ISolrIndexer solrIndexer, IApplicationUsageLogProvider applicationUsageLogProvider)
        {
            _logger = logger;
            _solrIndexer = solrIndexer;
            _applicationUsageLogProvider = applicationUsageLogProvider;
            _isPerformCommitInSolr = false;
        }

        #endregion

        #region Properties
        
        /// <summary>
        /// The is perform commit in solr
        /// </summary>
        private bool _isPerformCommitInSolr;

        #endregion

        #region Methods

        /// <summary>
        /// Processes this instance.
        /// </summary>
        public void Process()
        {
            _logger.InitializeLogging();
            try
            {
                _logger.Info(new LogData { Message = "Fix search suggestion log(s) process start." });
                foreach (var category in Categories)
                {
                    var applicationUsageIds = _applicationUsageLogProvider.Provide(category.Key);
                    if (applicationUsageIds.Count > 0)
                    {
                        Fix(applicationUsageIds, category.Value);
                    }
                }
                PerformSolrCommit();
                _logger.Info(new LogData { Message = "Fix search suggestion log(s) process complete." });
            }
            catch (Exception ex)
            {
                _logger.Error(new LogData { Message = ex.ToString() });
            }
        }

        /// <summary>
        /// Fixes the specified application usage log ids.
        /// </summary>
        /// <param name="applicationUsageLogIds">The application usage log ids.</param>
        /// <param name="newCategory">The new category.</param>
        private void Fix(IEnumerable<string> applicationUsageLogIds, string newCategory)
        {
            var batchDocuments = new List<SolrDocument>();
            var solrConfiguration = new SolrConfiguration(ApplicationSetting.LoggingMasterSolrInstanceUrl, ApplicationSetting.SolrRequestTimeout);
            _logger.Info(new LogData { Message = "Update application usage log(s) operation is start." });
            var documentCounter = 0;
            foreach (var applicationUsageLogId in applicationUsageLogIds)
            {
                documentCounter += 1;
                if (!string.IsNullOrWhiteSpace(applicationUsageLogId))
                {
                    batchDocuments.Add(new SolrDocument
                    {
                        Fields = new List<DocumentField>
                        {
                            new DocumentField("ID", applicationUsageLogId),
                            new DocumentField("Category_AC", newCategory) {FieldUpdateMode = UpdateMode.Set}
                        }
                    });
                }
                if (batchDocuments.Count >= ApplicationSetting.UpdateBatchSize)
                {
                    _solrIndexer.Update(solrConfiguration, batchDocuments);
                    batchDocuments.Clear();
                    _isPerformCommitInSolr = true;
                }
            }
            if (batchDocuments.Count > 0)
            {
                _solrIndexer.Update(solrConfiguration, batchDocuments);
                batchDocuments.Clear();
                _isPerformCommitInSolr = true;
            }
            _logger.Info(new LogData { Message = $"Total {documentCounter} application usage log(s) updated to [CATEGORY={newCategory}]." });
            _logger.Info(new LogData { Message = "Update application usage log(s) operation is complete." });
        }

        /// <summary>
        /// Performs the solr commit.
        /// </summary>
        private void PerformSolrCommit()
        {
            if (_isPerformCommitInSolr)
            {
                _logger.Info(new LogData { Message = "Solr commit process start." });
                _solrIndexer.Commit(new SolrConfiguration(ApplicationSetting.LoggingMasterSolrInstanceUrl, ApplicationSetting.SolrRequestTimeout));
                _logger.Info(new LogData { Message = "All the changes are committed in Solr" });
            }
        }
        
        /// <summary>
        /// Gets the categories.
        /// </summary>
        /// <returns>
        /// Returns categories with it's new value.
        /// </returns>
        private static Dictionary<string, string> Categories => new Dictionary<string, string>
        {
            { "Wet", "NL_LAW" },
            { "Auteur", "AUTHOR" },
            { "Wetsartikel", "NL_LAW_ARTICLE" },
            { "Brontitel", "SOURCE" },
            { "Bron", "SOURCE"},
            { "Source title", "SOURCE"},
            { "Instantie", "INSTITUTION" },
            { "Authority", "INSTITUTION"},
            { "Publicatie", "PUBLICATION" },
            { "Documenttype", "DOCUMENT_TYPE" },
            { "", "LITH" }
        };

        #endregion
    }
}
