using CatalogDocumentOpenLogUpdater.Configuration;
using CatalogDocumentOpenLogUpdater.Logging;
using LI.Core.Extensions;
using LI.Core.Solr.Field;
using LI.SolrClient;
using LI.SolrClient.Commands;
using LI.SolrClient.Configuration;
using LI.SolrClient.Results;
using System.Collections.Generic;
using System.Net;

namespace CatalogDocumentOpenLogUpdater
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
        /// <param name="catalogDocuments">The catalog documents.</param>
        /// <param name="totalDocuments">The total documents.</param>
        /// <returns>Return http status</returns>
        public HttpStatusCode UpdateLog(IEnumerable<CatalogDocumentInformation> catalogDocuments, int totalDocuments)
        {
            HttpStatusCode httpStatus = 0;
            var updateDocuments = new List<SolrDocument>();
            if (catalogDocuments != null)
            {
                var solrConfiguration = new SolrConfiguration(ApplicationSetting.SolrAppUsageMasterUrl, ApplicationSetting.SolrRequestTimeout);
                foreach (var document in catalogDocuments)
                {
                    _logger.Info(new LogData { Message = "Update process is started.", Id = document.Id, Department = document.Department, FunctionArea = document.FunctionArea, Publisher = document.Publisher, LanguageCode = document.LanguageCode });
                    var fields = new List<DocumentField> { new DocumentField(AppUsageIndex.Id, document.Id) };
                    if (!string.IsNullOrWhiteSpace(document.Publisher))
                    {
                        fields.Add(new DocumentField(AppUsageIndex.Publisher, document.Publisher) { FieldUpdateMode = UpdateMode.Set });
                    }
                    if (!string.IsNullOrWhiteSpace(document.Department))
                    {
                        fields.Add(new DocumentField(AppUsageIndex.Department, document.Department) { FieldUpdateMode = UpdateMode.Set });
                    }
                    if (!string.IsNullOrWhiteSpace(document.FunctionArea))
                    {
                        fields.Add(new DocumentField(AppUsageIndex.FunctionArea, document.FunctionArea) { FieldUpdateMode = UpdateMode.Set });
                    }
                    if (document.UserId.HasValue && document.UserId.Value > 0)
                    {
                        fields.Add(new DocumentField(AppUsageIndex.UserId, document.UserId) { FieldUpdateMode = UpdateMode.Set });
                    }
                    if (!string.IsNullOrWhiteSpace(document.LanguageCode))
                    {
                        fields.Add(new DocumentField(AppUsageIndex.LanguageCode, document.LanguageCode) { FieldUpdateMode = UpdateMode.Set });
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
                    _logger.Info(new LogData { Message = $"Total: [{BatchDocumentCount}/{totalDocuments}] log's has been update successfully." });
                    return httpStatus;
                }
            }
            return httpStatus;
        }
    }
}