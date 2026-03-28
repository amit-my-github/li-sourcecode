using LI.Core.Extensions;
using LI.SolrClient;
using LI.SolrClient.Configuration;
using LI.SolrClient.Query;
using LI.SolrClient.Search;
using LI.SolrClient.Search.Facet;
using LI.SolrClient.Search.Parameters;
using PublisherCorrectionTool.Configuration;
using PublisherCorrectionTool.Logging;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace PublisherCorrectionTool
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

        /// <summary>
        /// The solr indexer
        /// </summary>
        private readonly ISolrIndexer _solrIndexer;

        /// <summary>
        /// The application usage log processor
        /// </summary>
        private readonly IApplicationUsageLogProcessor _applicationUsageLogProcessor;

        /// <summary>
        /// Gets or sets a value indicating whether this instance is solr commit.
        /// </summary>
        /// <value>
        /// true if this instance is solr commit otherwise false.
        /// </value>
        public bool IsSolrCommit { get; set; }

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="Processor" /> class.
        /// </summary>
        /// <param name="logger">The logger.</param>
        /// <param name="commandLineParser">The command line parser.</param>
        /// <param name="solrSearcher">The solr searcher.</param>
        /// <param name="solrIndexer">The solr indexer.</param>
        /// <param name="applicationUsageLogProcessor">The application usage log processor.</param>
        public Processor(ILogger logger, ICommandLineParser commandLineParser, ISolrSearcher solrSearcher, ISolrIndexer solrIndexer, IApplicationUsageLogProcessor applicationUsageLogProcessor)
        {
            _logger = logger;
            _commandLineParser = commandLineParser;
            _solrSearcher = solrSearcher;
            _solrIndexer = solrIndexer;
            _applicationUsageLogProcessor = applicationUsageLogProcessor;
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
            long totalCount = 0;
            _logger.InitializeLogging();
            try
            {

                if (!_commandLineParser.Parse(commandLineArguments))
                {
                    return;
                }
                var mode = CommandLineData.ProcessData ? "process" : "display";
                _logger.Info(new LogData { Message = $"Publisher rename process started tool is running in {mode} mode" });
                _logger.Info(new LogData { Message = $"Old Publisher Name:{ApplicationSetting.OldPublisherName} New Publisher Name:{ApplicationSetting.NewPublisherName}" });
                var years = GetYears();
                if (years != null && years.Count > 0)
                {
                    foreach (var year in years)
                    {
                        try
                        {
                            var months = GetMonths(year);
                            if (months != null && months.Count > 0)
                            {
                                foreach (var month in months)
                                {
                                    try
                                    {
                                        totalCount += month.Count;
                                        _logger.Info(new LogData { Message = $"Year:{year} Month:{month.Month} Number of Records:{month.Count}" });
                                        if (CommandLineData.ProcessData)
                                        {
                                            _applicationUsageLogProcessor.Process(year, month.Month, month.Count);
                                        }
                                    }
                                    catch (Exception e)
                                    {
                                        _logger.Error(new LogData { Message = "Year: " + year + "Month: " + month + "Exception:  " + e });
                                    }
                                }
                            }
                            else
                            {
                                _logger.Info(new LogData { Message = "No month data found for Year: " + year });
                            }
                        }
                        catch (Exception e)
                        {
                            _logger.Error(new LogData { Message = "Year: " + year + "Exception:  " + e });
                        }
                    }
                }
                else
                {
                    _logger.Info(new LogData { Message = "No years data found for" });
                }
                _logger.Info(new LogData { Message = "Publisher rename process finished." });
            }
            catch (Exception ex)
            {
                _logger.Error(new LogData { Message = ex.ToString() });
            }
            finally
            {
                PerformSolrCommit();
                _logger.Info(new LogData { Message = CommandLineData.ProcessData ? $"Total Records Updated : {totalCount}" : $"Total records is required to update : {totalCount}" });
            }
        }

        /// <summary>
        /// Gets the years.
        /// </summary>
        /// <returns>
        ///  Returns years
        /// </returns>
        private ICollection<string> GetYears()
        {
            var years = new List<string>();
            var queryBuilder = new QueryBuilder(SolrQuery.All)
            {
                Start = 0,
                Rows = 0,
                Facet = new FacetParameters
                {
                    Facets = new ISolrFacet[]
                    {
                        new SolrFacetField(AppUsageIndex.Year)
                    },
                    MinCount = 1,
                    Limit = -1
                },
                FilterQueries = new List<ISolrQuery>
                {
                    new SolrFieldQuery(AppUsageIndex.Publisher, ApplicationSetting.OldPublisherName)
                }
            };
            var result = _solrSearcher.Search(new SolrConfiguration(ApplicationSetting.LoggingMasterSolrInstanceUrl, ApplicationSetting.SolrRequestTimeout), queryBuilder);
            if (result?.FacetFields != null && result.FacetFields.HasItem() && result.FacetFields.ContainsKey(AppUsageIndex.Year))
            {
                years.AddRange(result.FacetFields[AppUsageIndex.Year].Select(item => item.Key));
            }
            return years.Count > 0 ? years.OrderBy(x => x).ToList() : years;
        }

        /// <summary>
        /// Gets the months.
        /// </summary>
        /// <param name="year">The year.</param>
        /// <returns>
        /// returns Months
        /// </returns>
        private ICollection<PublisherDetails> GetMonths(string year)
        {
            var months = new List<PublisherDetails>();
            var queryBuilder = new QueryBuilder(SolrQuery.All)
            {
                Start = 0,
                Rows = 0,
                Facet = new FacetParameters
                {
                    Facets = new ISolrFacet[]
                    {
                        new SolrFacetField(AppUsageIndex.Month)
                    },
                    MinCount = 1,
                    Limit = -1
                },
                FilterQueries = new List<ISolrQuery>
                {
                    new SolrFieldQuery(AppUsageIndex.Publisher, ApplicationSetting.OldPublisherName), new SolrFieldQuery(AppUsageIndex.Year, year)
                },
            };
            var result = _solrSearcher.Search(new SolrConfiguration(ApplicationSetting.LoggingMasterSolrInstanceUrl, ApplicationSetting.SolrRequestTimeout), queryBuilder);
            if (result?.FacetFields != null && result.FacetFields.HasItem() && result.FacetFields.ContainsKey(AppUsageIndex.Month))
            {
                months.AddRange(result.FacetFields[AppUsageIndex.Month].Select(item => new PublisherDetails {Month = item.Key, Count = item.Value, Sort = Convert.ToInt16(item.Key, CultureInfo.InvariantCulture)}));
            }
            return months.Count > 0 ? months.OrderBy(x => x.Sort).ToList() : months;
        }

        /// <summary>
        /// Performs the solr commit.
        /// </summary>
        private void PerformSolrCommit()
        {
            if (!_applicationUsageLogProcessor.IsSolrCommit) return;
            _logger.Info(new LogData { Message = "Solr final commit process is started." });
            _solrIndexer.Commit(new SolrConfiguration(ApplicationSetting.LoggingMasterSolrInstanceUrl, ApplicationSetting.SolrRequestTimeout));
            _logger.Info(new LogData { Message = "Solr final commit process is completed" });
        }

        #endregion
    }
}
