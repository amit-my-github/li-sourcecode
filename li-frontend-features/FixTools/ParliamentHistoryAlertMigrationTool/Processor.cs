using AutoMapper;
using LI.Core.Extensions;
using ParliamentHistoryAlertMigrationTool.Configuration;
using ParliamentHistoryAlertMigrationTool.Data;
using ParliamentHistoryAlertMigrationTool.Logging;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Xml.Linq;

namespace ParliamentHistoryAlertMigrationTool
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
        /// The special feature migration data
        /// </summary>
        private static readonly ICollection<SpecialFeatureMigration> SpecialFeatureMigrationData = new List<SpecialFeatureMigration>
        {
            new SpecialFeatureMigration{DocumentLinkTypeId = "0", NewLinkName = "LAW_HISTORY"},
            new SpecialFeatureMigration{DocumentLinkTypeId = "1", NewLinkName = "LAW_COMMENT"},
            new SpecialFeatureMigration{DocumentLinkTypeId = "2", NewLinkName = "LAW_BASE"},
            new SpecialFeatureMigration{DocumentLinkTypeId = "3", NewLinkName = "LAW_DELEGATED"},
            new SpecialFeatureMigration{DocumentLinkTypeId = "4", NewLinkName = "LAW_POLICY"},
            new SpecialFeatureMigration{DocumentLinkTypeId = "5", NewLinkName = "LAW_REFERENCE"},
            new SpecialFeatureMigration{DocumentLinkTypeId = "6", OldLinkName = "LAW_JURISDICTION", ReasonForNotMigrate = "It is not supported with special feature."},
            new SpecialFeatureMigration{DocumentLinkTypeId = "7", OldLinkName = "LAW_PARLEMENT", ReasonForNotMigrate = "It is not supported with special feature."},
            new SpecialFeatureMigration{DocumentLinkTypeId = "8", NewLinkName = "OP_DOSSIER"},
            new SpecialFeatureMigration{DocumentLinkTypeId = "9", NewLinkName = "OP_PUBLICATION"},
            new SpecialFeatureMigration{DocumentLinkTypeId = "10", NewLinkName = "OP_JOURNAL"},
            new SpecialFeatureMigration{DocumentLinkTypeId = "11", NewLinkName = "OP_AGENDA"},
            new SpecialFeatureMigration{DocumentLinkTypeId = "12", NewLinkName = "ECLI"},
            new SpecialFeatureMigration{DocumentLinkTypeId = "13", OldLinkName = "EU_OTHER_PUBL", ReasonForNotMigrate = "It is not supported with special feature."},
            new SpecialFeatureMigration{DocumentLinkTypeId = "14", NewLinkName = "LAW_CASES"},
            new SpecialFeatureMigration{DocumentLinkTypeId = "15", OldLinkName = "CASE_LAWS", ReasonForNotMigrate = "It is not supported with special feature."},
            new SpecialFeatureMigration{DocumentLinkTypeId = "16", NewLinkName = "WHAT"},
            new SpecialFeatureMigration{DocumentLinkTypeId = "17", OldLinkName = "EU_DIRECT_LINK", ReasonForNotMigrate = "It is not supported with special feature."},
            new SpecialFeatureMigration{DocumentLinkTypeId = "18", NewLinkName = "TREATY"},
            new SpecialFeatureMigration{DocumentLinkTypeId = "19", NewLinkName = "NL_VERSION_LINK"}
        };
        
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

                var parliamentHistoryAlerts = GetParliamentHistoryAlerts();
                if (parliamentHistoryAlerts.HasData())
                {
                    var success = 0;
                    var failedIds = new List<int>();
                    _logger.Info(new LogData { Message = string.Format(CultureInfo.InvariantCulture,"Request Parameters => Process: {0}   Companies: {1}   Users: {2}   Alerts: {3}"
                        , CommandLineArgument.IsProcessMode ? "true" : "false"
                        , CommandLineArgument.CompanyIds.HasItem() ? string.Join(", ", CommandLineArgument.CompanyIds.ToList()) : "Not Set"
                        , CommandLineArgument.UserIds.HasItem() ? string.Join(", ", CommandLineArgument.UserIds.ToList()) : "Not Set"
                        , CommandLineArgument.AlertIds.HasItem() ? string.Join(", ", CommandLineArgument.AlertIds.ToList()) : "Not Set")});
                    _logger.Info(new LogData { Message = "Total " + parliamentHistoryAlerts.Tables[0].Rows.Count + " parliament history alert(s) found for processing." });
                    foreach (DataRow dataRow in parliamentHistoryAlerts.Tables[0].Rows)
                    {
                        if (MigrateAlerts(dataRow))
                        {
                            success++;
                        }
                        else
                        {
                            failedIds.Add(dataRow.Field<int>("ID"));
                        }
                    }
                    _logger.Info(new LogData { Message = "Total " + success + " parliament history alert(s) "+ (CommandLineArgument.IsProcessMode ? "are" : "will be") +" migrated." });
                    _logger.Info(new LogData { Message = "Total " + failedIds.Count + " parliament history alert(s) are failed." + (failedIds.HasItem() ? " Failed parliament history alert identifiers are " + string.Join(", ", failedIds) : "")});
                }
                else
                {
                    _logger.Warning(new LogData { Message = "No parliament history alert found for migration." });
                }
            }
            catch (Exception ex)
            {
                _logger.Error(new LogData { Message = ex.ToString() });
            }
        }

        /// <summary>
        /// Gets the parliament history alerts.
        /// </summary>
        /// <returns>
        /// Returns Data set
        /// </returns>
        private DataSet GetParliamentHistoryAlerts()
        {
            _logger.Info(new LogData { Message = "Fetching parliament history alerts...." });
            var sql = new StringBuilder("SELECT Alert.ID, Alert.UserID, Alert.Name, Alert.SearchInfo FROM Alert ");
            sql.Append(" INNER JOIN AppUser ON Alert.UserID = AppUser.UserID ");
            sql.Append(" WHERE Alert.MarkDeleted = 0 AND Alert.SearchType = 'ParliamentHistory' ");
            sql.Append(" AND Alert.SearchInfo IS NOT NULL AND NOT Alert.SearchInfo LIKE '%<SpecialFeatureName>%' ");
            if (CommandLineArgument.AlertIds.Count > 0)
            {
                sql.Append(string.Format(CultureInfo.InvariantCulture, " AND Alert.Id IN ({0}) ", string.Join(",", CommandLineArgument.AlertIds)));
            }
            if (CommandLineArgument.UserIds.Count > 0)
            {
                sql.Append(string.Format(CultureInfo.InvariantCulture, " AND Alert.UserId IN ({0}) ", string.Join(",", CommandLineArgument.UserIds)));
            }
            if (CommandLineArgument.CompanyIds.Count > 0)
            {
                sql.Append(string.Format(CultureInfo.InvariantCulture, " AND AppUser.CompID IN ({0}) ", string.Join(",", CommandLineArgument.CompanyIds)));
            }
            return DatabaseHelper.GetDataSet(sql.ToString(), ApplicationSetting.DatabaseConnectionString);
        }

        /// <summary>
        /// Migrates the alerts.
        /// </summary>
        /// <param name="dataRow">The data row.</param>
        /// <returns>
        /// Returns Boolean
        /// </returns>
        private bool MigrateAlerts(DataRow dataRow)
        {
            var alertId = dataRow.Field<int>("ID");
            _logger.Info(new LogData { Message = "Migration is started for [AlertID]: " + alertId + " [UserID]:" + dataRow.Field<int>("UserID") + " [Name]:" + dataRow.Field<string>("Name") });
            var oldSearchInfo = dataRow.Field<string>("SearchInfo");
            var newSearchInfo = string.Empty;
            if (!string.IsNullOrWhiteSpace(oldSearchInfo))
            {
                var searchInformation = GetSearchInformation(oldSearchInfo);
                if (searchInformation != null)
                {
                    var specialFeatureMigrationInformation = SpecialFeatureMigrationData.FirstOrDefault(x => string.Equals(x.DocumentLinkTypeId, searchInformation.DocumentLinkTypeId, StringComparison.OrdinalIgnoreCase));
                    if (specialFeatureMigrationInformation != null)
                    {
                        if (!string.IsNullOrWhiteSpace(specialFeatureMigrationInformation.NewLinkName))
                        {
                            newSearchInfo = MigrateLegitimateDocumentLink(searchInformation, alertId, oldSearchInfo, specialFeatureMigrationInformation.NewLinkName);
                        }
                        else if (!string.IsNullOrWhiteSpace(specialFeatureMigrationInformation.OldLinkName) && !string.IsNullOrWhiteSpace(specialFeatureMigrationInformation.ReasonForNotMigrate))
                        {
                            _logger.Warning(new LogData { Message = "[Code]: NOT_SUPPORTED_WITH_SF"+" [AlertID]: " + alertId + " [Document Link]: " + specialFeatureMigrationInformation.OldLinkName + " [Message]: " + specialFeatureMigrationInformation.ReasonForNotMigrate + " [SearchInfo]: " + oldSearchInfo });
                            return false;
                        }
                    }
                    else
                    {
                        _logger.Warning(new LogData { Message = "[AlertID]: " + alertId + " [Message]: DocLinkTypeID is missing in search information." + " [SearchInfo]: " + oldSearchInfo });
                        return false;
                    }
                }
                else
                {
                    _logger.Warning(new LogData { Message = "[AlertID]: " + alertId + " [Message]: Not able to parse alert searchInfo." + " [SearchInfo]: " + oldSearchInfo });
                    return false;
                }
            }
            else
            {
                _logger.Warning(new LogData { Message = "[AlertID]: " + alertId + "[Message]: Alert SearchInfo is empty" });
                return false;
            }
            UpdateAlertSearchInfo(alertId, oldSearchInfo, newSearchInfo);
            _logger.Info(new LogData { Message = "[AlertID]: " + alertId + " [Message]: Migration is completed." });
            return true;
        }

        /// <summary>
        /// Migrates the legitimate document link.
        /// </summary>
        /// <param name="searchInformation">The search information.</param>
        /// <param name="alertId">The alert identifier.</param>
        /// <param name="oldSearchInfo">The old search information.</param>
        /// <param name="newSpecialFeatureName">New name of the special feature.</param>
        /// <returns>
        /// Returns new search information.
        /// </returns>
        private string MigrateLegitimateDocumentLink(AlertSearchInformation searchInformation, int alertId, string oldSearchInfo, string newSpecialFeatureName)
        {
            var newParliamentHistorySearchInfo = new ParliamentHistorySearchInfo
            {
                SearchText = searchInformation.SearchText,
                ParliamentHistoryText = searchInformation.ParliamentHistoryText,
                DocumentId = searchInformation.DocumentId,
                SpecialFeatureName = newSpecialFeatureName,
                Breadcrumb = searchInformation.Breadcrumb
            };
            var newSearchInfo = newParliamentHistorySearchInfo.ToString();
            if (!string.IsNullOrWhiteSpace(newSearchInfo))
            {
                _logger.Info(new LogData { Message = "[AlertID]: " + alertId + " [Message]: Successfully Migrated SearchInfo. " + " [SearchInfo]: " + oldSearchInfo + " => " + newSearchInfo });
            }
            return newSearchInfo;
        }

        /// <summary>
        /// Gets the search information.
        /// </summary>
        /// <param name="searchInfo">The search information.</param>
        /// <returns>Returns search information</returns>
        private static AlertSearchInformation GetSearchInformation(string searchInfo)
        {
            return !string.IsNullOrWhiteSpace(searchInfo) ? Mapper.Map<XElement, AlertSearchInformation>(XElement.Parse(searchInfo)) : null;
        }

        /// <summary>
        /// Updates the alert search information.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        /// <param name="oldSearchInfo">The old search information.</param>
        /// <param name="newSearchInfo">The new search information.</param>
        private void UpdateAlertSearchInfo(int alertId, string oldSearchInfo, string newSearchInfo)
        {
            if (!CommandLineArgument.IsProcessMode) return;
            if (alertId > 0 && !string.IsNullOrWhiteSpace(oldSearchInfo) && !string.IsNullOrWhiteSpace(newSearchInfo))
            {
                var sql = "UPDATE Alert Set SearchInfo = @NewSearchInfo, SearchInfo_Backup_V1 = @OldSearchInfo WHERE Id = @Id";
                var parameters = new List<SqlParameter>
                {
                    new SqlParameter("@Id", alertId),
                    new SqlParameter("@NewSearchInfo", newSearchInfo),
                    new SqlParameter("@OldSearchInfo", oldSearchInfo)
                };
                DatabaseHelper.ExecuteNonQuery(sql, ApplicationSetting.DatabaseConnectionString, parameters);
                _logger.Info(new LogData { Message = "[AlertID]: " + alertId + " [Message]: Alert is updated." });
            }
        }

        #endregion
    }
}