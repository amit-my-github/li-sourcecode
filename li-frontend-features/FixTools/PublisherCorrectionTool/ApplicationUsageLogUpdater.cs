using LI.Core.Extensions;
using LI.SolrClient;
using LI.SolrClient.Commands;
using LI.SolrClient.Configuration;
using LI.SolrClient.Extensions;
using LI.SolrClient.Results;
using PublisherCorrectionTool.Configuration;
using PublisherCorrectionTool.Logging;
using System.Collections.Generic;
using System.Net;

namespace PublisherCorrectionTool
{
    /// <summary>
    /// Segment Updater Class.
    /// </summary>
    public class ApplicationUsageLogUpdater : IApplicationUsageLogUpdater
    {
        /// <summary>
        /// The solr indexer
        /// </summary>
        private readonly ISolrIndexer _solrIndexer;

        /// <summary>
        /// The logger
        /// </summary>
        private readonly ILogger _logger;


        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="Processor" /> class.
        /// </summary>
        /// <param name="solrIndexer">The solr indexer.</param>
        /// <param name="logger">The logger.</param>
        public ApplicationUsageLogUpdater(ISolrIndexer solrIndexer, ILogger logger)
        {
            _solrIndexer = solrIndexer;
            _logger = logger;
        }

        #endregion

        /// <summary>
        /// Gets or sets the batch document count.
        /// </summary>
        /// <value>
        /// The batch document count.
        /// </value>
        public int BatchDocumentCount { get; set; }

        /// <summary>
        /// Responsible for updating customer segments.
        /// </summary>
        /// <param name="solrUsageDocuments">The solr documents.</param>
        /// <param name="totalDocuments">The total documents.</param>
        /// <returns></returns>
        public HttpStatusCode UpdateLog(IEnumerable<SolrDocument> solrUsageDocuments, int totalDocuments)
        {
            HttpStatusCode httpStatus = 0;
            var updateDocuments = new List<SolrDocument>();
            if (solrUsageDocuments != null)
            {
                var solrConfiguration = new SolrConfiguration(ApplicationSetting.LoggingMasterSolrInstanceUrl, ApplicationSetting.SolrRequestTimeout);
                foreach (var document in solrUsageDocuments)
                {
                    updateDocuments.Add(new SolrDocument
                    {
                        Fields = new List<DocumentField>
                        {
                            new DocumentField(AppUsageIndex.Id, document.GetValue<string>(AppUsageIndex.Id)),
                            new DocumentField(AppUsageIndex.Publisher, ApplicationSetting.NewPublisherName) {FieldUpdateMode = UpdateMode.Set}
                        }
                    });
                }
                if (updateDocuments.HasItem())
                {
                    BatchDocumentCount += updateDocuments.Count;
                    httpStatus = _solrIndexer.Update(solrConfiguration, updateDocuments);
                    _logger.Info(new LogData { Message = $"Total: [{BatchDocumentCount}/{totalDocuments}] log's has been update successfully." });
                    return httpStatus;
                }
            }
            return httpStatus;
        }
    }
}