using DocumentSourceTypeUpdaterTool.Logging;
using DocumentSourceTypeUpdaterTool.Model;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Core.Solr.Data;
using LI.Core.Solr.Field;
using LI.SolrClient;
using LI.SolrClient.Configuration;
using LI.SolrClient.Core.DataType;
using LI.SolrClient.Extensions;
using LI.SolrClient.Query;
using LI.SolrClient.Results;
using LI.SolrClient.Search;
using LI.SolrClient.Search.Facet;
using LI.SolrClient.Search.Parameters;
using MoreLinq;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using ApplicationSetting = DocumentSourceTypeUpdaterTool.Configuration.ApplicationSetting;

namespace DocumentSourceTypeUpdaterTool
{
    /// <summary>
    /// Processor class
    /// </summary>
    /// <seealso cref="IProcessor" />
    public class Processor : IProcessor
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
        /// The application usage log processor
        /// </summary>
        private readonly IApplicationUsageLogProcessor _applicationUsageLogProcessor;

        /// <summary>
        /// The parse excel
        /// </summary>
        private readonly IParseExcel _parseExcel;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="Processor"/> class.
        /// </summary>
        /// <param name="logger">The logger.</param>
        /// <param name="solrSearcher">The solr searcher.</param>
        /// <param name="applicationUsageLogProcessor">The application usage log processor.</param>
        /// <param name="solrIndexer">The solr indexer.</param>
        /// <param name="parseExcel">The parse excel.</param>
        public Processor(ILogger logger, ISolrSearcher solrSearcher, IApplicationUsageLogProcessor applicationUsageLogProcessor, ISolrIndexer solrIndexer, IParseExcel parseExcel)
        {
            _logger = logger;
            _solrSearcher = solrSearcher;
            _applicationUsageLogProcessor = applicationUsageLogProcessor;
            _solrIndexer = solrIndexer;
            _parseExcel = parseExcel;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Processes the specified sources.
        /// </summary>
        public void Process()
        {
            var timer = Stopwatch.StartNew();
            _logger.InitializeLogging();
            try
            {
                _logger.Info(new LogData { Message = "SourceType log's update process is started." });
                var result = GetDocumentSources();
                var sourceData = ParseSourceResult(result);
                if (sourceData.HasItem())
                {
                    _logger.Info(new LogData { Message = $"Total: [{sourceData.Count}] source found." });
                    foreach (var sourceDetail in sourceData)
                    {
                        try
                        {
                            if (sourceDetail != null && !string.IsNullOrWhiteSpace(sourceDetail.SourceType))
                            {
                                _applicationUsageLogProcessor.Process(sourceDetail);
                            }
                        }
                        catch (Exception ex)
                        {
                            _logger.Error(new LogData { Message = ex.ToString(), Source = sourceDetail?.Source });
                        }
                    }
                }
                else
                {
                    _logger.Warning(new LogData { Message = "No source found from solr to update SourceType log's info into solr." });
                }
                _logger.Info(new LogData { Message = "SourceType log's update process is completed." });
            }
            catch (Exception ex)
            {
                _logger.Error(new LogData { Message = ex.ToString() });
            }
            finally
            {
                PerformSolrCommit();
                _logger.Info(new LogData { Message = $"Total Time Elapsed: { timer.ElapsedMilliseconds}" });
            }
        }

        /// <summary>
        /// Gets the document sources.
        /// </summary>
        /// <returns>
        /// Returns Solr result
        /// </returns>
        private SolrResult GetDocumentSources()
        {
            var solrConfiguration = new SolrConfiguration(ApplicationSetting.SolrAppUsageMasterUrl, ApplicationSetting.SolrRequestTimeout);
            var queryBuilder = new QueryBuilder(SolrQuery.All)
            {
                Start = 0,
                Rows = 0,
                Facet = new FacetParameters
                {
                    Facets = new ISolrFacet[]
                    {
                        new SolrFacetPivot
                        {
                            Fields = new[] {new PivotFieldCollection(AppUsageIndex.Publisher, AppUsageIndex.DocumentSource ) }
                        }
                    },
                    MinCount = 1,
                    Limit = -1
                },
                FilterQueries = new List<ISolrQuery>
                {
                    new SolrHasValueQuery(AppUsageIndex.DocumentSource),
                    new SolrHasValueQuery(AppUsageIndex.Publisher)
                }
            };
            return _solrSearcher.Search(solrConfiguration, queryBuilder);
        }

        /// <summary>
        /// Performs the solr commit.
        /// </summary>
        private void PerformSolrCommit()
        {
            if (!_applicationUsageLogProcessor.IsSolrCommit) return;
            _logger.Info(new LogData { Message = "Solr final commit process is started." });
            _solrIndexer.Commit(new SolrConfiguration(ApplicationSetting.SolrAppUsageMasterUrl, ApplicationSetting.SolrRequestTimeout));
            _logger.Info(new LogData { Message = "Solr final commit process is completed" });
        }

        /// <summary>
        /// Parses all source result.
        /// </summary>
        /// <param name="result">The result.</param>
        /// <returns>Returns the solr list of source result.</returns>
        private ICollection<SourceData> ParseSourceResult(SolrResult result)
        {
            var sourceData = new List<SourceData>();
            if (result.FacetPivots != null && result.FacetPivots.Count > 0)
            {
                var solrFacetData = (from item in result.FacetPivots["Publisher,DocumentSource"] select item).ToList();
                if (solrFacetData.Any())
                {
                    var pivotData = solrFacetData.Where(x => x.ChildPivots != null && x.ChildPivots.Count > 0).Select(x => x).ToList();
                    var sources = pivotData.SelectMany(x => x.ChildPivots.Where(doc => !string.IsNullOrWhiteSpace(doc.Value)).Select(doc => doc.Value).ToList()).Distinct().ToList();
                    if (sources.HasItem())
                    {
                        _logger.Info(new LogData { Message = $"{ Environment.NewLine }" });
                        _logger.Info(new LogData { Message = $" =======================================" });
                        _logger.Info(new LogData { Message = $"Start: Fetch sources details from solr Index " });
                        _logger.Info(new LogData { Message = $" =======================================" });
                        var sourceDataFromSolr = GetSourceDataFromSolr(sources);
                        sourceData.AddRange(GetSourceData(pivotData, sourceDataFromSolr));
                        _logger.Info(new LogData { Message = $"End: Fetch sources details from solr Index " });
                        _logger.Info(new LogData { Message = $"{ Environment.NewLine }" });
                        var newSources = sourceData.Where(x => string.IsNullOrWhiteSpace(x.SourceType)).Select(x => x.Source).ToList();
                        if (newSources.HasItem())
                        {
                            _logger.Info(new LogData { Message = $"Total empty sourcetype of sources : {newSources.Count}" });
                            _logger.Info(new LogData { Message = $"{ Environment.NewLine }" });
                            _logger.Info(new LogData { Message = $" =======================================" });
                            _logger.Info(new LogData { Message = $"Start: Fetch sources details from PublicationTitles Table " });
                            _logger.Info(new LogData { Message = $" =======================================" });
                            _logger.Info(new LogData { Message = $"{ Environment.NewLine }" });
                            foreach (var source in BuildBatchWithRange(sources, BatchSize.News))
                            {
                                var dataSet = GetPublicationTitles(source.ToList());
                                SetSourceData(dataSet, sourceData);
                            }
                            _logger.Info(new LogData { Message = $"End: Fetch sources details from PublicationTitles Table " });
                        }
                        var sourceDataFromExcel = _parseExcel.Process();
                        if (sourceDataFromExcel.HasItem())
                        {
                            MapSourceDataWithExcel(sourceDataFromExcel, sourceData);
                        }
                    }
                    return sourceData;
                }
            }
            return sourceData;
        }

        /// <summary>
        /// Maps the source data with excel.
        /// </summary>
        /// <param name="sourceDataFromExcel">The source data from excel.</param>
        /// <param name="sourceData">The source data.</param>
        /// <returns>
        /// Returns the source data
        /// </returns>
        private static void MapSourceDataWithExcel(ICollection<SourceData> sourceDataFromExcel, ICollection<SourceData> sourceData)
        {
            foreach (var sourceInfo in sourceDataFromExcel)
            {
                var sourceDetail = sourceData.Where(x => string.Equals(x.Source, sourceInfo.Source, StringComparison.OrdinalIgnoreCase) && string.Equals(x.Publisher, sourceInfo.Publisher, StringComparison.OrdinalIgnoreCase) && string.IsNullOrWhiteSpace(x.SourceType)).Select(x => x).FirstOrDefault();
                if (sourceDetail != null)
                {
                    sourceDetail.SourceType = sourceInfo.SourceType;
                    sourceDetail.IsbnIssn = sourceInfo.IsbnIssn;
                }
            }
        }

        /// <summary>
        /// Gets the source data from solr.
        /// </summary>
        /// <param name="sources">The sources.</param>
        /// <returns>
        /// Returns source details
        /// </returns>
        private IList<SolrDocument> GetSourceDataFromSolr(ICollection<string> sources)
        {
            var totalDocuments = 0;
            var solrConfiguration = new SolrConfiguration(ApplicationSetting.SolrCloudSearchCoreUrl, ApplicationSetting.SolrRequestTimeout);
            var solrDocuments = new List<SolrDocument>();
            var queryBuilder = new QueryBuilder(SolrQuery.All)
            {
                Start = 0,
                Rows = ApplicationSetting.SourceBatchSize,
                Fields = new[] { SearchIndex.SourceType, SearchIndex.Source, SearchIndex.IsbnIssn },
                FilterQueries = new List<ISolrQuery>()
            };
            foreach (var documentSources in sources.Batch(ApplicationSetting.SourceBatchSize))
            {
                try
                {
                    queryBuilder.FilterQueries.Clear();
                    queryBuilder.FilterQueries.AddRange( new List<ISolrQuery> { new SolrMultipleValueFieldQuery(SearchIndex.Source, documentSources), new SolrFieldQuery(SearchIndex.DocumentVisibility, DocumentVisibility.Source) });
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
            _logger.Info(new LogData { Message = $"totalSources: { sources.Count }, totalDocuments: { totalDocuments } " });
            return solrDocuments;
        }

        /// <summary>
        /// Gets the source data.
        /// </summary>
        /// <param name="solrFacetData">The solr facet data.</param>
        /// <param name="sourceDataFromSolr">The source data from solr.</param>
        /// <returns>
        /// Returns the source data.
        /// </returns>
        private ICollection<SourceData> GetSourceData(ICollection<Pivot> solrFacetData, IList<SolrDocument> sourceDataFromSolr)
        {
            var sourceData = new List<SourceData>();
            var sourcesFromSolr = ConvertToSourcesDictionary(sourceDataFromSolr);
            if (solrFacetData.HasItem())
            {
                foreach (var item in solrFacetData)
                {
                    var sources = item.ChildPivots.Where(doc => !string.IsNullOrWhiteSpace(doc.Value)).Select(doc => doc.Value).Distinct().ToList();
                    if (sources.HasItem())
                    {
                        foreach (var source in sources)
                        {
                            if (!string.IsNullOrWhiteSpace(source))
                            {
                                var sourceDetail = new SourceData { Publisher = item.Value, Source = source };
                                if (sourcesFromSolr.ContainsKey(source))
                                {
                                    var data = sourcesFromSolr[key: source];
                                    if (data != null)
                                    {
                                        sourceDetail.SourceType = data.GetValue<string>(SearchIndex.SourceType);
                                        sourceDetail.IsbnIssn = data.GetValue<string>(SearchIndex.IsbnIssn);
                                        _logger.Info(new LogData { Source = sourceDetail.Source, SourceType = sourceDetail.SourceType });
                                    }
                                }
                                sourceData.Add(sourceDetail);
                            }
                        }
                    }
                }
            }
            return sourceData;
        }

        /// <summary>
        /// Convert to sources dictionary.
        /// </summary>
        /// <param name="sourceDataFromSolr">The source data from solr</param>
        /// <returns>Returns sources dictionary</returns>
        private static Dictionary<string, SolrDocument> ConvertToSourcesDictionary(IList<SolrDocument> sourceDataFromSolr)
        {
            var solrSource = new Dictionary<string, SolrDocument>(StringComparer.OrdinalIgnoreCase);
            if (sourceDataFromSolr.HasItem())
            {
                foreach (var source in sourceDataFromSolr)
                {
                    var key = source.GetValue<string[]>(SearchIndex.Source).First();
                    if (!solrSource.ContainsKey(key))
                    {
                        solrSource.Add(key, source);
                    }
                }
            }
            return solrSource;
        }

        /// <summary>
        /// Gets the publication titles.
        /// </summary>
        /// <param name="sources">The sources.</param>
        /// <returns>
        /// Returns Data set
        /// </returns>
        private static DataSet GetPublicationTitles(ICollection<string> sources)
        {
            string param = null;
            const string query = "Select Displaycode, Type, IsbnIssn FROM PublicationTitles WHERE PublicationTitles.Displaycode IN ({0})";
            using (var objDb = new DatabaseHelper(ApplicationSetting.DatabaseConnectionString))
            {
                if (sources.HasItem())
                {
                    param = objDb.AddParameters("p", sources, DbType.AnsiString);
                }
                return objDb.ExecuteDataSet(string.Format(CultureInfo.InvariantCulture, query, param));
            }
        }

        /// <summary>
        /// Sets the source data.
        /// </summary>
        /// <param name="publication">The publication.</param>
        /// <param name="sourceData">The source data.</param>
        private void SetSourceData(DataSet publication, ICollection<SourceData> sourceData)
        {
            foreach (DataRow dr in publication.Tables[0].AsEnumerable())
            {
                try
                {
                    var sourceDetail = sourceData.Where(x => string.Equals(x.Source, dr.Field<string>("Displaycode"), StringComparison.OrdinalIgnoreCase) && string.IsNullOrWhiteSpace(x.SourceType)).Select(x => x).FirstOrDefault();
                    if (sourceDetail != null)
                    {
                        sourceDetail.SourceType = dr.Field<string>("Type");
                        sourceDetail.IsbnIssn = dr.Field<string>("IsbnIssn");
                        _logger.Info(new LogData { Source = sourceDetail.Source, SourceType = sourceDetail.SourceType });
                    }
                }
                catch (Exception ex)
                {
                    _logger.Error(new LogData { Message = ex.ToString(), Source = dr.Field<string>("Displaycode") });
                }
            }
        }

        /// <summary>
        /// Builds the batch with range.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="fullList">The full list.</param>
        /// <param name="batchSize">Size of the batch.</param>
        /// <returns>
        /// Returns the batch with range.
        /// </returns>
        private static IEnumerable<IEnumerable<T>> BuildBatchWithRange<T>(List<T> fullList, int batchSize)
        {
            var chunkedList = new List<List<T>>();
            var index = 0;
            while (index < fullList.Count)
            {
                var rest = fullList.Count - index;
                chunkedList.Add(rest >= batchSize ? fullList.GetRange(index, batchSize) : fullList.GetRange(index, rest));
                index += batchSize;
            }
            return chunkedList;
        }

        #endregion
    }
}
