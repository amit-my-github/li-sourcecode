using AutoMapper;
using CustomerSegmentUpdaterTool.Configuration;
using CustomerSegmentUpdaterTool.Logging;
using LI.Core.Extensions;
using LI.SolrClient;
using LI.SolrClient.Configuration;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;

namespace CustomerSegmentUpdaterTool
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
        /// The solr indexer
        /// </summary>
        private readonly ISolrIndexer _solrIndexer;

        /// <summary>
        /// The application usage log processor
        /// </summary>
        private readonly IApplicationUsageLogProcessor _applicationUsageLogProcessor;

        /// <summary>
        /// The command line parser
        /// </summary>
        private readonly ICommandLineParser _commandLineParser;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="Processor" /> class.
        /// </summary>
        /// <param name="logger">The logger.</param>
        /// <param name="applicationUsageLogProcessor">The application usage log processor.</param>
        /// <param name="solrIndexer">The solr indexer.</param>
        /// <param name="commandLineParser">The command line parser.</param>
        public Processor(ILogger logger, IApplicationUsageLogProcessor applicationUsageLogProcessor, ISolrIndexer solrIndexer, ICommandLineParser commandLineParser)
        {
            _logger = logger;
            _applicationUsageLogProcessor = applicationUsageLogProcessor;
            _solrIndexer = solrIndexer;
            _commandLineParser = commandLineParser;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Processes this instance.
        /// </summary>
        public void Process(IEnumerable<string> commandLineArguments)
        {
            var timer = Stopwatch.StartNew();
            _logger.InitializeLogging();
            try

            {
                if (!_commandLineParser.Parse(commandLineArguments))
                {
                    return;
                }
                _logger.Info(new LogData { Message = "Customer segment log's update process is started." });
                var customersSegment = GetCustomersSegment();
                if (customersSegment.HasData())
                {
                    _logger.Info(new LogData { Message = $"Total: [{customersSegment.Tables[0].Rows.Count}] companies found." });
                    foreach (DataRow drCustomerSegment in customersSegment.Tables[0].AsEnumerable())
                    {
                        try
                        {
                            var customerSegment = Mapper.Map<DataRow, CustomerSegmentInfo>(drCustomerSegment);
                            if (customerSegment != null && customerSegment.CompanyId > 0)
                            {
                                _applicationUsageLogProcessor.Process(customerSegment);
                            }
                        }
                        catch (Exception ex)
                        {
                            _logger.Error(new LogData {Message = ex.ToString(), CompanyId = drCustomerSegment.Field<int>("CompanyId").ToString()});
                        }
                    }
                }
                else
                {
                    _logger.Warning(new LogData { Message = "No company found from database to update customer segment log's info into solr." });
                }

                _logger.Info(new LogData { Message = "Customer segment log's update process is completed." });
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
        /// Gets the customers segment.
        /// </summary>
        /// <returns>
        /// Returns customers segment. 
        /// </returns>
        private static DataSet GetCustomersSegment()
        {
            const string query = "SELECT Company.CompID AS CompanyId,Company.Name,CustomerSegmentUnit.Name AS CustomerSegmentUnit,CustomerSegment.Name AS CustomerSegment FROM CustomerSegmentUnit Inner join CustomerSegment ON CustomerSegmentUnit.Id = CustomerSegment.CustomerSegmentUnitId INNER JOIN Company ON Company.CustomerSegmentId = CustomerSegment.Id AND Company.MarkDeleted='N'" +
                " ORDER BY CompID";
            using (var objDb = new DatabaseHelper(ApplicationSetting.DatabaseConnectionString))
            {
                return objDb.ExecuteDataSet(query);
            }
        }

        #endregion

    }
}
