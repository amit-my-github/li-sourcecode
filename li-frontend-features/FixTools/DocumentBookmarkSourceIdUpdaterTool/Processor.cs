using DocumentBookmarkSourceIdUpdaterTool.Configuration;
using DocumentBookmarkSourceIdUpdaterTool.Logging;
using LI.Core.Extensions;
using LI.Core.Solr.Data;
using LI.Core.Solr.Field;
using LI.SolrClient;
using LI.SolrClient.Configuration;
using LI.SolrClient.Extensions;
using LI.SolrClient.Query;
using LI.SolrClient.Results;
using LI.SolrClient.Search;
using MoreLinq;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;

namespace DocumentBookmarkSourceIdUpdaterTool
{
    public class Processor : IProcessor
    {
        #region Member variable

        /// <summary>
        /// The logger
        /// </summary>
        private readonly ILogger _logger;

        /// <summary>
        /// The solr searcher
        /// </summary>
        private readonly ISolrSearcher _solrSearcher;

        #endregion

        #region Constructor & Finalizer

        /// <summary>
        /// Initializes a new instance of the <see cref="Processor"/> class.
        /// </summary>
        /// <param name="logger">The logger.</param>
        /// <param name="solrSearcher">The solr searcher.</param>
        public Processor(ILogger logger, ISolrSearcher solrSearcher)
        {
            _logger = logger;
            _solrSearcher = solrSearcher;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Processes the specified source identifier.
        /// </summary>
        public void Process()
        {
            var timer = Stopwatch.StartNew();
            _logger.InitializeLogging();
            try
            {
                _logger.Info(new LogData { Message = "Document bookmark source id update process is started." });
                var documentBookmarks = GetDocumentBookmarks();
                if (documentBookmarks.HasData())
                {
                    _logger.Info(new LogData { Message = "Total " + documentBookmarks.Tables[0].Rows.Count + " document bookmark(s) found for processing." });
                    var documentIds = GetDocumentIds(documentBookmarks);
                    if (documentIds.HasItem())
                    {
                        var solrDocuments = GetDocumentDataFromSolr(documentIds);
                        if (solrDocuments.HasItem())
                        {
                            UpdateSourceIdFromSolrDocument(documentIds, solrDocuments);
                        }
                        else
                        {
                            _logger.Warning(new LogData { Message = "No record found from the solr." });
                        }
                    }
                }
                else
                {
                    _logger.Warning(new LogData { Message = "No documentId(s) found from database." });
                }
                _logger.Info(new LogData { Message = "Document bookmark source id update process is completed." });
            }
            catch (Exception ex)
            {
                _logger.Error(new LogData { Message = ex.ToString() });
            }
            finally
            {
                _logger.Info(new LogData { Message = $"Total Time Elapsed: {timer.ElapsedMilliseconds}" });
            }
        }

        /// <summary>
        /// Gets the document bookmarks from table
        /// </summary>
        /// <returns>
        /// Returns Data set
        /// </returns>
        public DataSet GetDocumentBookmarks()
        {
            const string query = "SELECT DISTINCT(DocumentId) FROM DocumentBookmark WHERE SourceId IS NULL";
            using (var objDb = new DatabaseHelper(ApplicationSetting.DatabaseConnectionString))
            {
                return objDb.ExecuteDataSet(query);
            }
        }

        /// <summary>
        /// Gets the document data from solr.
        /// </summary>
        /// <param name="documentIds">The document ids.</param>
        /// <returns>
        /// Returns document details
        /// </returns>
        private IList<SolrDocument> GetDocumentDataFromSolr(ICollection<string> documentIds)
        {
            var solrConfiguration = new SolrConfiguration(ApplicationSetting.SolrCloudSearchCoreUrl,
                ApplicationSetting.SolrRequestTimeout);
            var solrDocuments = new List<SolrDocument>();
            var totalDocuments = 0;
            var queryBuilder = new QueryBuilder(SolrQuery.All)
            {
                Start = 0,
                Rows = ApplicationSetting.SourceBatchSize,
                Fields = new[] { SearchIndex.Id, SearchIndex.SourceId },
                FilterQueries = new List<ISolrQuery>()
            };
            foreach (var ids in documentIds.Batch(ApplicationSetting.SourceBatchSize))
            {
                try
                {
                    queryBuilder.FilterQueries.Clear();
                    queryBuilder.FilterQueries.AddRange(new List<ISolrQuery> { new SolrMultipleValueFieldQuery(SearchIndex.Id, ids), new SolrFieldQuery(SearchIndex.DocumentVisibility, DocumentVisibility.Source) });
                    var result = _solrSearcher.Search(solrConfiguration, queryBuilder);
                    if (result != null && result.Documents.HasItem())
                    {
                        solrDocuments.AddRange(result.Documents);
                        totalDocuments += result.NumberFound;
                    }
                }
                catch (Exception ex)
                {
                    _logger.Error(new LogData { Message = ex.ToString() });
                }
            }
            _logger.Info(new LogData { Message = $"totalDocuments: {totalDocuments} found from Solr and totalDocumentIds {documentIds.Count} passed to get sourceid from solr." });
            return solrDocuments;
        }

        /// <summary>
        /// Gets the document ids.
        /// </summary>
        /// <param name="documentBookmarks"></param>
        /// <returns>Returns list of document id.</returns>
        private static ICollection<string> GetDocumentIds(DataSet documentBookmarks)
        {
            var documentIds = new List<string>();
            foreach (DataRow dataRow in documentBookmarks.Tables[0].Rows)
            {
                documentIds.Add(dataRow.Field<string>("DocumentId"));
            }
            return documentIds;
        }

        /// <summary>
        /// Updates source id from Solr document
        /// </summary>
        /// <param name="documentIds">The document ids</param>
        /// <param name="solrDocuments">The solr documents.</param>
        private void UpdateSourceIdFromSolrDocument(ICollection<string> documentIds, IList<SolrDocument> solrDocuments)
        {
            if (documentIds.HasItem() && solrDocuments.HasItem())
            {
                var documentDictionary = ConvertToDocumentDictionary(solrDocuments);
                foreach (var documentId in documentIds)
                {
                    try
                    {
                        if (!string.IsNullOrWhiteSpace(documentId))
                        {
                            if (documentDictionary.ContainsKey(documentId))
                            {
                                var sourceId = documentDictionary[key: documentId];
                                if (sourceId.HasValue && sourceId.Value > 0)
                                {
                                    Update(documentId, sourceId.Value);
                                    _logger.Info(new LogData { Message = "SourceId updated successfully.", SourceId = sourceId, DocumentId = documentId });
                                }
                                else
                                {
                                    _logger.Warning(new LogData { Message = $"No sourceId found from solr by stored database documentId.", DocumentId = documentId });
                                }
                            }
                            else
                            {
                                _logger.Warning(new LogData { Message = $"No document ID found from solr by stored database documentId.", DocumentId = documentId });
                            }
                        }
                        else
                        {
                            _logger.Warning(new LogData { Message = "No documentId found from database." });
                        }
                    }
                    catch (Exception ex)
                    {
                        _logger.Error(new LogData { Message = ex.ToString(), DocumentId = documentId });
                    }
                }
            }
        }

        /// <summary>
        /// Updates 
        /// </summary>
        /// <param name="documentId">The document Id</param>
        /// <param name="sourceId">The source id</param>
        private static void Update(string documentId, int sourceId)
        {
            const string sql = "UPDATE DocumentBookmark SET SourceID=@SourceID WHERE DocumentId=@DocumentId";
            using (var objDb = new DatabaseHelper(ApplicationSetting.DatabaseConnectionString))
            {
                objDb.AddParameter("@SourceID", sourceId);
                objDb.AddParameter("@DocumentId", documentId);
                objDb.ExecuteNonQuery(sql);
            }
        }

        /// <summary>
        /// Converts to document dictionary.
        /// </summary>
        /// <param name="solrDocuments">The solr documents.</param>
        /// <returns>
        /// Returns Dictionary
        /// </returns>
        private static Dictionary<string, int?> ConvertToDocumentDictionary(IList<SolrDocument> solrDocuments)
        {
            var solrSource = new Dictionary<string, int?>(StringComparer.OrdinalIgnoreCase);
            if (solrDocuments.HasItem())
            {
                foreach (var source in solrDocuments)
                {
                    var key = source.GetValue<string>(SearchIndex.Id);
                    if (!solrSource.ContainsKey(key))
                    {
                        solrSource.Add(key, source.GetValue<int?>(SearchIndex.SourceId));
                    }
                }
            }
            return solrSource;
        }

        #endregion
    }
}
