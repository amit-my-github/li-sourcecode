using CatalogDocumentOpenLogUpdater.Configuration;
using CatalogDocumentOpenLogUpdater.Logging;
using LI.Core.Extensions;
using LI.SolrClient;
using LI.SolrClient.Configuration;
using System;
using System.Data;
using System.Diagnostics;
using System.Text;

namespace CatalogDocumentOpenLogUpdater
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
                _logger.Info(new LogData { Message = "Catalog document Open log's update process is started." });
                var catalogDocument = GetCatalogDocumentDetails();
                if (catalogDocument.HasData())
                {
                    _logger.Info(new LogData { Message = $"Total: [{catalogDocument.Tables[0].Rows.Count}] documents found." });
                    try
                    {
                        _applicationUsageLogProcessor.Process(catalogDocument);
                    }
                    catch (Exception ex)
                    {
                        _logger.Error(new LogData { Message = ex.ToString() });
                    }
                }
                else
                {
                    _logger.Warning(new LogData { Message = "No of Document found from database to update catalog document open log's info into solr." });
                }

                _logger.Info(new LogData { Message = "Catalog document open log's update process is completed." });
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
        /// Gets the catalog document details.
        /// </summary>
        /// <returns>Return catalog document details</returns>
        private static DataSet GetCatalogDocumentDetails()
        {
            var sqlQuery = new StringBuilder();
            sqlQuery.Append("SELECT LibraryCatalog.CompanyId, LibraryCatalog.DocumentId, LibraryCatalog.Publisher, LibraryCatalogLog.ActionByUserId AS UserID, AppUser.Department, AppUser.FunctionArea, IsNull(UserPreferences.DefaultLanguage,'nl-NL') AS LanguageCode FROM LibraryCatalog  ");
            sqlQuery.Append("LEFT OUTER JOIN LibraryCatalogLog ON LibraryCatalogLog.LibraryCatalogId=LibraryCatalog.Id AND LibraryCatalogLog.Action='add' ");
            sqlQuery.Append("LEFT OUTER JOIN AppUser ON AppUser.UserID=LibraryCatalogLog.ActionByUserId ");
            sqlQuery.Append("LEFT OUTER JOIN UserPreferences ON AppUser.UserID=UserPreferences.UserID ");
            using (var objDb = new DatabaseHelper(ApplicationSetting.DatabaseConnectionString))
            {
                return objDb.ExecuteDataSet(sqlQuery.ToString());
            }
        }

        #endregion
    }
}