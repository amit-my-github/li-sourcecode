using AutoMapper;
using EmailDomainUpdaterTool.Configuration;
using EmailDomainUpdaterTool.Logging;
using LI.Core.Extensions;
using LI.SolrClient;
using LI.SolrClient.Configuration;
using System;
using System.Data;
using System.Diagnostics;

namespace EmailDomainUpdaterTool
{
    /// <summary>
    /// Processor class.
    /// </summary>
    /// <seealso cref="EmailDomainUpdaterTool.IProcessor" />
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

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="Processor" /> class.
        /// </summary>
        /// <param name="logger">The logger.</param>
        /// <param name="applicationUsageLogProcessor">The application usage log processor.</param>
        /// <param name="solrIndexer">The solr indexer.</param>
        public Processor(ILogger logger, IApplicationUsageLogProcessor applicationUsageLogProcessor, ISolrIndexer solrIndexer)
        {
            _logger = logger;
            _applicationUsageLogProcessor = applicationUsageLogProcessor;
            _solrIndexer = solrIndexer;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Processes this instance.
        /// </summary>
        public void Process()
        {
            var timer = Stopwatch.StartNew();
            _logger.InitializeLogging();
            try
            {
                _logger.Info(new LogData { Message = "Email domain log's update process is started." });
                var userEmails = GetUserEmails();
                if (userEmails.HasData())
                {
                    _logger.Info(new LogData { Message = $"Total: [{userEmails.Tables[0].Rows.Count}] users found." });
                    foreach (DataRow drUserEmails in userEmails.Tables[0].AsEnumerable())
                    {
                        try
                        {
                            var emailDomain = Mapper.Map<DataRow, EmailDomainInfo>(drUserEmails);
                            if (emailDomain != null && emailDomain.UserId > 0)
                            {
                                _applicationUsageLogProcessor.Process(emailDomain);
                            }
                        }
                        catch (Exception ex)
                        {
                            _logger.Error(new LogData { Message = ex.ToString(), UserId = drUserEmails.Field<int>("UserId").ToString() });
                        }
                    }
                }
                else
                {
                    _logger.Warning(new LogData { Message = "No user found from database to update email domain log's info into solr." });
                }
                _logger.Info(new LogData { Message = "Email domain log's update process is completed." });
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
        /// Gets the user emails.
        /// </summary>
        /// <returns>
        /// Return user emails
        /// </returns>
        private static DataSet GetUserEmails()
        {
            const string query = "SELECT A.UserID, A.Email FROM AppUser AS A ORDER BY A.UserID";
            using (var objDb = new DatabaseHelper(ApplicationSetting.DatabaseConnectionString))
            {
                return objDb.ExecuteDataSet(query);
            }
        }

        #endregion
    }
}
