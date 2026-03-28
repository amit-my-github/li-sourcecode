using AlertOspToNspMigrationTool.Configuration;
using AlertOspToNspMigrationTool.Logging;
using AutoMapper;
using LI.Core.Extensions;
using LI.DataAccess;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Text;
using System.Xml.Linq;

namespace AlertOspToNspMigrationTool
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
        
        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="Processor" /> class.
        /// </summary>
        /// <param name="logger">The logger.</param>
        /// <param name="commandLineParser">The command line parser.</param>
        public Processor(ILogger logger, ICommandLineParser commandLineParser)
        {
            _logger = logger;
            _commandLineParser = commandLineParser;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Processes the specified command line arguments.
        /// </summary>
        /// <param name="commandLineArguments">The command line arguments.</param>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes", Justification = "To log error catch block needed.")]
        public void Process(IEnumerable<string> commandLineArguments)
        {
            _logger.InitializeLogging();
            try
            {
                if (!_commandLineParser.Parse(commandLineArguments))
                {
                    return;
                }
                var alerts = GetAllAlerts();
                if (alerts.HasData())
                {
                    _logger.Info(new LogData {Message = "Total " + alerts.Tables[0].Rows.Count + " alert(s) found for processing."});
                    foreach (DataRow dataRow in alerts.Tables[0].Rows)
                    {
                        MigrateAlert(dataRow);
                    }
                }
                else
                {
                    _logger.Warning(new LogData {Message = "No alert found for migration."});
                }
            }
            catch (Exception ex)
            {
                _logger.Error(new LogData { Message = ex.ToString() });
            }
        }

        /// <summary>
        /// Gets all alerts.
        /// </summary>
        /// <returns>Returns alerts</returns>
        private static DataSet GetAllAlerts()
        {
            var sql = new StringBuilder();
            sql.Append("SELECT Alert.ID, Alert.UserID, Alert.Name, Alert.SearchType, Alert.SearchInfo, Alert.NSP_Migration_1, Alert.SearchInfo_Backup_V1 FROM Alert ");
            sql.Append("INNER JOIN AppUser ON Alert.UserID=AppUser.UserID ");
            sql.Append("Where Alert.MarkDeleted=0 ");
            if (CommandLineArgument.IsRemigrateMode)
            {
                sql.Append("AND (IsNull(Alert.IsSaveFromNewSearch,0)=0 OR (IsNull(Alert.IsSaveFromNewSearch,0)=1 AND IsNull(Alert.NSP_Migration_1,0)=1 AND Alert.SearchInfo_Backup_V1 IS NOT NULL)) ");
            }
            else
            {
                sql.Append("AND IsNull(Alert.IsSaveFromNewSearch,0)=0 ");
            }
            sql.Append("AND (IsNull(Alert.FilterQueries,'') LIKE '' OR Alert.FilterQueries LIKE '<filterqueries></filterqueries>' OR Alert.FilterQueries LIKE '<filterqueries />' OR Alert.FilterQueries LIKE '<filterqueries/>') ");
            sql.Append("AND (Alert.SearchType='basic search' OR (Alert.SearchType='comprehensive search' ");
            sql.Append("AND Alert.SearchInfo NOT LIKE '%<IsExtended>True</IsExtended>%' ");
            sql.Append("AND Alert.SearchInfo NOT LIKE '%<IsBooleanWildCard>true</IsBooleanWildCard>%' ");
            sql.Append("AND Alert.SearchInfo NOT LIKE '%<IsExcludeThesaurus>1</IsExcludeThesaurus>%' ");
            sql.Append("AND Alert.SearchInfo NOT LIKE '%<Nottext>%' ");
            sql.Append("AND Alert.SearchInfo NOT LIKE '%<CSBreadcrumb>%')) ");
            if (CommandLineArgument.AlertIds.Count > 0)
            {
                sql.Append("AND Alert.Id IN (");
                sql.Append(string.Join(",", CommandLineArgument.AlertIds));
                sql.Append(") ");
            }
            if (CommandLineArgument.UserIds.Count > 0)
            {
                sql.Append("AND Alert.UserId IN (");
                sql.Append(string.Join(",", CommandLineArgument.UserIds));
                sql.Append(") ");
            }
            if (CommandLineArgument.CompanyIds.Count > 0)
            {
                sql.Append("AND AppUser.CompID IN (");
                sql.Append(string.Join(",", CommandLineArgument.CompanyIds));
                sql.Append(")");
            }
            
            using (var db = new DatabaseHelper(ApplicationSetting.DatabaseConnectionString))
            {
                return db.ExecuteDataSet(sql.ToString());
            }
        }

        /// <summary>
        /// Migrates the alert.
        /// </summary>
        /// <param name="dataRow">The data row.</param>
        private void MigrateAlert(DataRow dataRow)
        {
            _logger.Info(new LogData {Message = "Migration is started for [AlertID]: " + dataRow.Field<int>("ID") + " [UserID]:" + dataRow.Field<int>("UserID") + " [Name]:" + dataRow.Field<string>("Name") });
            if (string.Equals(dataRow.Field<string>("SearchType"), "basic search", StringComparison.OrdinalIgnoreCase))
            {
                MigrateBasicSearchAlert(dataRow);
            }
            else if (string.Equals(dataRow.Field<string>("SearchType"), "comprehensive search", StringComparison.OrdinalIgnoreCase))
            {
                MigrateComprehensiveSearchAlert(dataRow);
            }
            else
            {
                _logger.Warning(new LogData {Message = "Unknown search type. [AlertID]: " + dataRow.Field<int>("ID") + " [SearchType]: " + dataRow.Field<string>("SearchType")});
            }
            _logger.Info(new LogData {Message = "Migration is completed for [AlertID]: " + dataRow.Field<int>("ID")});
        }

        /// <summary>
        /// Migrates the basic search alert.
        /// </summary>
        /// <param name="dataRow">The data row.</param>
        private void MigrateBasicSearchAlert(DataRow dataRow)
        {
            var isMigrated = dataRow.Field<bool?>("NSP_Migration_1");
            var searchInfo = GetSearchInfo(dataRow, isMigrated);
            var searchInformation = GetSearchInformation(searchInfo);
            if (searchInfo != null)
            {
                var basicSearchInfo = new BasicSearchInfo
                {
                    SearchText = searchInformation.SearchText,
                    SortBy = SortOrderMapper.GetMappingForOldSearch(searchInformation.SortBy),
                    Breadcrumb = searchInformation.Breadcrumb
                };
                var newSearchInfo = basicSearchInfo.ToString();
                _logger.Info(new LogData { Message = "[AlertID]: " + dataRow.Field<int>("ID") + " [SearchInfo]: " + searchInfo + " => " + newSearchInfo });
                Update(dataRow.Field<int>("ID"), searchInfo, newSearchInfo);
            }
            else
            {
                _logger.Warning(new LogData {Message = "Empty SearchInfo. [AlertID]: " + dataRow.Field<int>("ID")});
            }
        }

        /// <summary>
        /// Migrates the comprehensive search alert.
        /// </summary>
        /// <param name="dataRow">The data row.</param>
        private void MigrateComprehensiveSearchAlert(DataRow dataRow)
        {
            var isMigrated = dataRow.Field<bool?>("NSP_Migration_1");
            var searchInfo = GetSearchInfo(dataRow, isMigrated);
            var searchInformation = GetSearchInformation(searchInfo);
            if (searchInfo != null)
            {
                var comprehensiveSearchInfo = new ComprehensiveSearchInfo
                {
                    SearchText = searchInformation.SearchText,
                    SortBy = SortOrderMapper.GetMappingForOldSearch(searchInformation.SortBy),
                    NotText = searchInformation.NotText,
                    TitleText = searchInformation.TitleText,
                    AuthorText = searchInformation.AuthorText,
                    Breadcrumb = searchInformation.Breadcrumb,
                    IsExtended = searchInformation.IsExtended,
                    ComprehensiveSearchBreadcrumb = searchInformation.ComprehensiveSearchBreadcrumb
                };
                if (!string.IsNullOrWhiteSpace(searchInformation.DateFilterOption))
                {
                    comprehensiveSearchInfo.DateFilterOption = searchInformation.DateFilterOption;
                    comprehensiveSearchInfo.FromDate = ConvertDate(searchInformation.FromDate);
                    comprehensiveSearchInfo.ToDate = ConvertDate(searchInformation.ToDate);
                }
                var newSearchInfo = comprehensiveSearchInfo.ToString();
                _logger.Info(new LogData { Message = "[AlertID]: " + dataRow.Field<int>("ID") + "[SearchInfo]: " + searchInfo + " => " + newSearchInfo });
                Update(dataRow.Field<int>("ID"), searchInfo, newSearchInfo);
            }
            else
            {
                _logger.Warning(new LogData { Message = "Empty SearchInfo. [AlertID]: " + dataRow.Field<int>("ID") });
            }
        }
        
        /// <summary>
        /// Gets the search information.
        /// </summary>
        /// <param name="dataRow">The data row.</param>
        /// <param name="isMigrated">The is migrated.</param>
        /// <returns>Returns search information</returns>
        private static string GetSearchInfo(DataRow dataRow, bool? isMigrated)
        {
            var backupSearchInfo = dataRow.Field<string>("SearchInfo_Backup_V1");
            return isMigrated.HasValue && isMigrated.Value && !string.IsNullOrWhiteSpace(backupSearchInfo) ? backupSearchInfo : dataRow.Field<string>("SearchInfo");
        }
        
        /// <summary>
        /// Gets the search information.
        /// </summary>
        /// <param name="searchInfo">The search information.</param>
        /// <returns>Returns search information</returns>
        private static SearchInformation GetSearchInformation(string searchInfo)
        {
            return !string.IsNullOrWhiteSpace(searchInfo) ? Mapper.Map<XElement, SearchInformation>(XElement.Parse(searchInfo)) : null;
        }

        /// <summary>
        /// Converts the date.
        /// </summary>
        /// <param name="dateInOldFormat">The date in old format.</param>
        /// <returns>Returns date in dd-MM-yyyy format</returns>
        private static string ConvertDate(string dateInOldFormat)
        {
            if (!string.IsNullOrWhiteSpace(dateInOldFormat))
            {
                DateTime parsedDate;
                if (DateTime.TryParseExact(dateInOldFormat, "yyyyMMdd", CultureInfo.InvariantCulture, DateTimeStyles.None, out parsedDate))
                {
                    return parsedDate.ToString("dd-MM-yyyy", CultureInfo.InvariantCulture);
                }
            }
            return null;
        }

        /// <summary>
        /// Updates the specified alert identifier.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        /// <param name="oldSearchInfo">The old search information.</param>
        /// <param name="newSearchInfo">The new search information.</param>
        private void Update(int alertId, string oldSearchInfo, string newSearchInfo)
        {
            if(!CommandLineArgument.IsProcessMode) return;
            var sql = "UPDATE Alert Set SearchInfo=@NewSearchInfo, SearchInfo_Backup_V1=@OldSearchInfo, NSP_Migration_1=1, IsSaveFromNewSearch=1 WHERE Id=@Id";
            using (var db = new DatabaseHelper(ApplicationSetting.DatabaseConnectionString))
            {
                db.AddParameter("@Id", alertId);
                db.AddParameter("@NewSearchInfo", newSearchInfo);
                db.AddParameter("@OldSearchInfo", oldSearchInfo);
                db.ExecuteNonQuery(sql);
            }
            _logger.Info(new LogData {Message = "Alert information is updated. [AlertID]: " + alertId});
        }

        #endregion
    }
}
