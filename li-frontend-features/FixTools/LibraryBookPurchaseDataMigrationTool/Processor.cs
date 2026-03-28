using LI.Core.Extensions;
using LI.SolrClient;
using LI.SolrClient.Configuration;
using LibraryBookPurchaseDataMigrationTool.Configuration;
using LibraryBookPurchaseDataMigrationTool.Logging;
using System;
using System.Data;
using System.Diagnostics;
using System.Text;

namespace LibraryBookPurchaseDataMigrationTool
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
        /// The application usage log processor
        /// </summary>
        private readonly IApplicationUsageLogProcessor _applicationUsageLogProcessor;

        /// <summary>
        /// The solr indexer
        /// </summary>
        private readonly ISolrIndexer _solrIndexer;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="Processor" /> class.
        /// <param name="logger">The logger.</param>
        /// <param name="applicationUsageLogProcessor">The application usage log processor.</param>
        /// <param name="solrIndexer">The solr indexer.</param>
        /// </summary>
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
                _logger.Info(new LogData { Message = "Library book purchased records migration process has been started." });
                var libraryBookPurchaseTotalCount = GetLibraryBookPurchaseTotalCounts();
                if (libraryBookPurchaseTotalCount.HasData())
                {
                    var startRow = 1;
                    var fetchedRecords = 0;
                    var endRow = ApplicationSetting.BunchSize;
                    var totalRecords = Convert.ToInt32(libraryBookPurchaseTotalCount.Tables[0].Rows[0]["TotalRecords"]);
                    if (totalRecords > 0)
                    {
                        _logger.Info(new LogData { Message = $"Total: [{totalRecords}] book purchased records found." });
                        do
                        {
                            try
                            {
                                var libraryBookPurchaseDetails = GetLibraryBookPurchaseDetails(startRow, endRow);
                                if (libraryBookPurchaseDetails.HasData())
                                {
                                    fetchedRecords += libraryBookPurchaseDetails.Tables[0].Rows.Count;
                                    _applicationUsageLogProcessor.Process(libraryBookPurchaseDetails, fetchedRecords, totalRecords);
                                    startRow += ApplicationSetting.BunchSize;
                                    endRow += ApplicationSetting.BunchSize;
                                }
                            }
                            catch (Exception ex)
                            {
                                _logger.Error(new LogData { Message = ex.ToString() });
                            }
                        } while (totalRecords > fetchedRecords);
                        if (_applicationUsageLogProcessor.InvalidLicenses > 0)
                        {
                            _logger.Warning(new LogData { Message = $"Total: [{_applicationUsageLogProcessor.InvalidLicenses}/{totalRecords}] records can not be migrated due to invalid licenses (Invalid licenses are those whose value is 0 or less than 0)." });
                        }
                    }
                    else
                    {
                        _logger.Warning(new LogData {Message = "No book purchased record found from database to migrate it's info into solr."});
                    }
                }
                else
                {
                    _logger.Warning(new LogData { Message = "No book purchased record found from database to migrate it's info into solr." });
                }
                _logger.Info(new LogData { Message = "Library book purchased records migration process has been completed." });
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
            _logger.Info(new LogData { Message = "Solr final commit process has been started." });
            _solrIndexer.Commit(new SolrConfiguration(ApplicationSetting.SolrAppUsageMasterUrl, ApplicationSetting.SolrRequestTimeout));
            _logger.Info(new LogData { Message = "Solr final commit process has been completed" });
        }

        /// <summary>
        /// Gets the library book purchase total counts.
        /// </summary>
        /// <returns>Returns the library book purchase total counts.</returns>
        private static DataSet GetLibraryBookPurchaseTotalCounts()
        {
            var sqlQuery = new StringBuilder();
            sqlQuery.Append(" SELECT COUNT(*) AS TotalRecords FROM BookPurchase WHERE Remarks!='REMOVE' AND PurchasedDate < '" + ApplicationSetting.MigrateTillProductionRelease + "' ");
            using (var objDb = new DatabaseHelper(ApplicationSetting.DatabaseConnectionString))
            {
                return objDb.ExecuteDataSet(sqlQuery.ToString());
            }
        }

        /// <summary>
        /// Gets the library book purchase details.
        /// </summary>
        /// <param name="startRow">The start row.</param>
        /// <param name="endRow">The end row.</param>
        /// <returns>
        /// Returns the library book purchase details.
        /// </returns>
        private static DataSet GetLibraryBookPurchaseDetails(int startRow, int endRow)
        {
            var sqlQuery = new StringBuilder();
            sqlQuery.Append(" SELECT * FROM");
            sqlQuery.Append(" (SELECT ROW_NUMBER() OVER(ORDER BY BookPurchase.PurchasedDate) AS Row_Num,");
            sqlQuery.Append(" BookPurchase.PurchasedDate, BookPurchase.CompanyId, BookPurchase.SourceId, BookPurchase.Publisher, BookPurchase.AddedFrom AS BookPurchasedFrom, BookPurchase.AddedBy AS UserID,");
            sqlQuery.Append(" BookPurchase.License, AppUser.Department, AppUser.FunctionArea, IsNull(UserPreferences.DefaultLanguage,'nl-NL') AS LanguageCode, CustomerSegment.Name AS CustomerSegment, CustomerSegmentUnit.Name AS CustomerSegmentUnit, PublicationTitles.Displaycode AS Source");
            sqlQuery.Append(" FROM BookPurchase");
            sqlQuery.Append(" LEFT JOIN AppUser ON AppUser.UserID=BookPurchase.AddedBy");
            sqlQuery.Append(" LEFT JOIN UserPreferences ON AppUser.UserID=UserPreferences.UserID");
            sqlQuery.Append(" LEFT JOIN Company ON BookPurchase.CompanyId=Company.CompID");
            sqlQuery.Append(" LEFT JOIN CustomerSegment ON Company.CustomerSegmentId=CustomerSegment.Id");
            sqlQuery.Append(" LEFT JOIN CustomerSegmentUnit ON CustomerSegment.CustomerSegmentUnitId=CustomerSegmentUnit.Id");
            sqlQuery.Append(" LEFT JOIN PublicationTitles ON BookPurchase.SourceId=PublicationTitles.ID");
            sqlQuery.Append(" WHERE BookPurchase.Remarks NOT IN ('REMOVE') AND BookPurchase.PurchasedDate < '" + ApplicationSetting.MigrateTillProductionRelease + "' ");
            sqlQuery.Append(" ) AS SubQuery WHERE Row_Num BETWEEN @StartRow AND @EndRow");

            using (var objDb = new DatabaseHelper(ApplicationSetting.DatabaseConnectionString))
            {
                objDb.AddParameter("@StartRow", startRow);
                objDb.AddParameter("@EndRow", endRow);
                return objDb.ExecuteDataSet(sqlQuery.ToString());
            }
        }

        #endregion
    }
}
