using DocumentSourceCorrectionTool.Logging;
using LI.SolrClient;
using LI.SolrClient.Commands;
using LI.SolrClient.Configuration;
using LI.SolrClient.Extensions;
using LI.SolrClient.Query;
using LI.SolrClient.Results;
using LI.SolrClient.Search;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;

namespace DocumentSourceCorrectionTool
{
    /// <summary>
    /// Processor class
    /// </summary>
    public class Processor : IProcessor
    {
        #region Member variables

        /// <summary>
        /// The logger
        /// </summary>
        private readonly ILogger _logger;

        /// <summary>
        /// The command line parser
        /// </summary>
        private readonly ICommandLineParser _commandLineParser;

        /// <summary>
        /// The solr searcher
        /// </summary>
        private readonly ISolrSearcher _solrSearcher;

        private readonly ISolrIndexer _solrIndexer;

        /// <summary>
        /// The update batchsize
        /// </summary>
        private const int UpdateBatchsize = 10;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="Processor" /> class.
        /// </summary>
        /// <param name="logger">The logger.</param>
        /// <param name="commandLineParser">The command line parser.</param>
        /// <param name="solrSearcher">The solr searcher.</param>
        /// <param name="solrIndexer">The solr indexer.</param>
        public Processor(ILogger logger, ICommandLineParser commandLineParser, ISolrSearcher solrSearcher, ISolrIndexer solrIndexer)
        {
            _logger = logger;
            _commandLineParser = commandLineParser;
            _solrSearcher = solrSearcher;
            _solrIndexer = solrIndexer;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Processes the specified command line arguments.
        /// </summary>
        /// <param name="commandLineArguments">The command line arguments.</param>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes")]
        public void Process(IEnumerable<string> commandLineArguments)
        {
            _logger.InitializeLogging();
            try
            {
                _logger.Info(new LogData { Message = "Process started." });
                if (!_commandLineParser.Parse(commandLineArguments))
                {
                    return;
                }
                var documents = GetDocuments();
                _logger.Info(new LogData { Message = string.Format("Total {0} solr document(s) found for lookup.", documents.Count) });
                if (documents.Count > 0)
                {
                    FixSourceField(documents);
                }
                _logger.Info(new LogData { Message = "Process finished." });
            }
            catch (Exception ex)
            {
                _logger.Error(new LogData { Message = ex.ToString() });
            }
        }

        /// <summary>
        /// Gets the documents.
        /// </summary>
        /// <returns>
        /// Returns documents
        /// </returns>
        private List<SolrDocument> GetDocuments()
        {
            var documents = new List<SolrDocument>();
            var start = 0;
            var totalDocument = 0;
            var fechedDocument = 0;
            const int rows = 100;
            do
            {
                var query = new SolrFieldQuery("AppID", "2") && new SolrHasValueQuery("DocumentSource") && new SolrFieldQuery("DocumentSource", "").Not();
                var queryBuilder = new QueryBuilder(query)
                {
                    Start = start,
                    Rows = rows,
                    Fields = new[] { "ID", "DocumentSource" }
                };
                var result = _solrSearcher.Search(new SolrConfiguration(Configuration.ApplicationSetting.AppUsageSolrInstanceUrl, 1000 * 120), queryBuilder);
                if (result == null || result.Documents == null || result.Documents.Count == 0 || result.NumberFound == 0)
                {
                    break;
                }
                documents.AddRange(result.Documents);
                if (start == 0)
                {
                    totalDocument = result.NumberFound;
                }
                fechedDocument += result.Documents.Count;
                start += rows;
            } while (totalDocument > fechedDocument);
            return documents;
        }

        private void FixSourceField(List<SolrDocument> documents)
        {
            var batchDocuments = new List<SolrDocument>();
            var doCommit = false;
            foreach (var solrDocument in documents)
            {
                var source = solrDocument.GetValue<string>("DocumentSource");
                var id = solrDocument.GetValue<string>("ID");
                if (!string.IsNullOrWhiteSpace(source) && source.Contains("ñ"))
                {
                    var newValue = source.Split("ñ".ToCharArray(), StringSplitOptions.RemoveEmptyEntries).First();
                    _logger.Info(new LogData { Message = string.Format("[OLD VALUE]:{0} [NEW VALUE]:{1} [DOCUMENT ID]:{2}", source, newValue, id) });
                    batchDocuments.Add(new SolrDocument
                        {
                            Fields = new List<DocumentField>
                                {
                                    new DocumentField("ID", id),
                                    new DocumentField("DocumentSource", newValue) {FieldUpdateMode = UpdateMode.Set}
                                }
                        });
                }
                if (CommandLineData.ProcessData && batchDocuments.Count >= UpdateBatchsize)
                {
                    UpdateDocuments(batchDocuments);
                    batchDocuments.Clear();
                    doCommit = true;
                }
            }
            if (CommandLineData.ProcessData && batchDocuments.Count > 0)
            {
                UpdateDocuments(batchDocuments);
                batchDocuments.Clear();
                doCommit = true;
            }
            if (doCommit)
            {
                _solrIndexer.Commit(new SolrConfiguration(Configuration.ApplicationSetting.AppUsageSolrInstanceUrl, 1000*120));
            }
        }

        private void UpdateDocuments(List<SolrDocument> batchDocuments)
        {
            var status = _solrIndexer.Update(new SolrConfiguration(Configuration.ApplicationSetting.AppUsageSolrInstanceUrl, 1000*120), batchDocuments);
            if (status == HttpStatusCode.OK)
            {
                _logger.Info(new LogData {Message = string.Format("Documents updated successfully. [ID]: {0}", string.Join(", ", batchDocuments.Select(x => x.GetValue<string>("ID")).ToArray()))});
            }
            else
            {
                _logger.Warning(new LogData { Message = string.Format("Update fail. [ID]: {0}", string.Join(", ", batchDocuments.Select(x => x.GetValue<string>("ID")).ToArray())) });
            }
        }

        #endregion
    }
}
