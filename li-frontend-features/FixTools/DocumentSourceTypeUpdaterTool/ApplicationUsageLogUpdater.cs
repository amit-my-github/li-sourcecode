using DocumentSourceTypeUpdaterTool.Configuration;
using DocumentSourceTypeUpdaterTool.Logging;
using DocumentSourceTypeUpdaterTool.Model;
using LI.Core.Extensions;
using LI.Core.Solr.Field;
using LI.SolrClient;
using LI.SolrClient.Commands;
using LI.SolrClient.Configuration;
using LI.SolrClient.Extensions;
using LI.SolrClient.Results;
using System.Collections.Generic;
using System.Net;

namespace DocumentSourceTypeUpdaterTool
{
    public class ApplicationUsageLogUpdater: IApplicationUsageLogUpdater
    {
        #region Member variables

        /// <summary>
        /// The solr indexer
        /// </summary>
        private readonly ISolrIndexer _solrIndexer;

        /// <summary>
        /// The logger
        /// </summary>
        private readonly ILogger _logger;

        /// <summary>
        /// Gets or sets the batch document count.
        /// </summary>
        /// <value>
        /// The batch document count.
        /// </value>
        public int BatchDocumentCount { get; set; }

        #endregion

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

        #region Methods

        /// <summary>
        /// Responsible for updating source log.
        /// </summary>
        /// <param name="sourceDetails">The source details.</param>
        /// <param name="applicationUsageDocuments">The application usage documents.</param>
        /// <param name="totalDocuments">The total documents.</param>
        /// <returns>Return the http status code.</returns>
        public HttpStatusCode UpdateLog(SourceData sourceDetails, IEnumerable<SolrDocument> applicationUsageDocuments, int totalDocuments)
        {
            HttpStatusCode httpStatus = 0;
            var updateDocuments = new List<SolrDocument>();
            if (applicationUsageDocuments != null)
            {
                var solrConfiguration = new SolrConfiguration(ApplicationSetting.SolrAppUsageMasterUrl, ApplicationSetting.SolrRequestTimeout);
                foreach (var document in applicationUsageDocuments)
                {
                    var fields = new List<DocumentField> { new DocumentField(AppUsageIndex.Id, document.GetValue<string>(AppUsageIndex.Id)) };
                    if (!string.IsNullOrWhiteSpace(sourceDetails.SourceType))
                    {
                        fields.Add(new DocumentField(AppUsageIndex.SourceType, sourceDetails.SourceType) { FieldUpdateMode = UpdateMode.Set });
                    }
                    if (!string.IsNullOrWhiteSpace(sourceDetails.IsbnIssn))
                    {
                        fields.Add(new DocumentField(AppUsageIndex.IsbnIssn, sourceDetails.IsbnIssn) { FieldUpdateMode = UpdateMode.Set });
                    }
                    updateDocuments.Add(new SolrDocument
                    {
                        Fields = fields
                    });
                }
                if (updateDocuments.HasItem())
                {
                    BatchDocumentCount += updateDocuments.Count;
                    httpStatus = _solrIndexer.Update(solrConfiguration, updateDocuments);
                    _logger.Info(new LogData { Message = $"Total: [{BatchDocumentCount}/{totalDocuments}] log(s) has/have been update successfully.", Source = sourceDetails.Source });
                    return httpStatus;
                }
            }
            return httpStatus;
        }

        #endregion
    }
}
