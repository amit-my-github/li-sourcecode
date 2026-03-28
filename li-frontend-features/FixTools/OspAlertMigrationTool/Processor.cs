using AutoMapper;
using LI.Core.Extensions;
using Newtonsoft.Json;
using OspAlertMigrationTool.Analysis;
using OspAlertMigrationTool.Configuration;
using OspAlertMigrationTool.Logging;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Xml;
using System.Xml.Linq;

namespace OspAlertMigrationTool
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
        /// The migration datas
        /// </summary>
        private static ICollection<MigrationData> _migrationDatas = new List<MigrationData>();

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
                if (SetMigrationData())
                {
                    var alerts = GetAllAlerts();
                    if (alerts.HasData())
                    {
                        var success = 0;
                        var failed = 0;
                        var failedIds = new List<int>();
                        _logger.Info(new LogData { Message = "Total " + alerts.Tables[0].Rows.Count + " alert(s) found for processing." });
                        foreach (DataRow dataRow in alerts.Tables[0].Rows)
                        {
                            if (MigrateAlert(dataRow))
                            {
                                success++;
                            }
                            else
                            {
                                failed++;
                                failedIds.Add(dataRow.Field<int>("ID"));
                            }
                        }
                        _logger.Info(new LogData { Message = "Total " + success + " alert(s) are migrated. Total " + failed + " alert(s) are failed." });
                        _logger.Info(new LogData {Message = "Failed Alert Ids: " + string.Join(",", failedIds)});
                    }
                    else
                    {
                        _logger.Warning(new LogData { Message = "No alert found for migration." });
                    }
                }
                
            }
            catch (Exception ex)
            {
                _logger.Error(new LogData { Message = ex.ToString() });
            }
        }

        private bool SetMigrationData()
        {
            var filePath = AppDomain.CurrentDomain.BaseDirectory.TrimEnd('/') + "/mapping_data.json";
            if (File.Exists(filePath))
            {
                var data = File.ReadAllText(filePath);
                _migrationDatas = JsonConvert.DeserializeObject<ICollection<MigrationData>>(data);
                return true;
            }
            _logger.Warning(new LogData { Message = "mapping_data.json file is not found." });
            return false;
        }

        /// <summary>
        /// Gets all alerts.
        /// </summary>
        /// <returns>Returns alerts</returns>
        private DataSet GetAllAlerts()
        {
            _logger.Info(new LogData { Message = "Fetching alerts...." });
            var sql = new StringBuilder();
            sql.Append("SELECT Alert.ID, Alert.UserID, Alert.Name, Alert.SearchType, Alert.SearchInfo, Alert.FilterQueries, Alert.PastPreselectionProfileData, Alert.NSP_Migration_2, Alert.SearchInfo_Backup_V1, Alert.FilterQueries_Backup_V1 FROM Alert ");
            //sql.Append("SELECT Alert.ID, Alert.UserID, Alert.Name, Alert.SearchType, Alert.SearchInfo, Alert.FilterQueries, Alert.PastPreselectionProfileData, 0 AS NSP_Migration_2, Alert.SearchInfo_Backup_V1, '' AS FilterQueries_Backup_V1 FROM Alert ");
            sql.Append("INNER JOIN AppUser ON Alert.UserID=AppUser.UserID ");
            sql.Append("Where Alert.MarkDeleted=0 ");
            if (CommandLineArgument.IsRemigrateMode)
            {
                sql.Append("AND (IsNull(Alert.IsSaveFromNewSearch,0)=0 OR (IsNull(Alert.IsSaveFromNewSearch,0)=1 AND IsNull(Alert.NSP_Migration_2,0)=1)) ");
            }
            else
            {
                sql.Append("AND IsNull(Alert.IsSaveFromNewSearch,0)=0 ");
            }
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
            return DatabaseHelper.GetDataSet(sql.ToString(), ApplicationSetting.DatabaseConnectionString);
        }

        /// <summary>
        /// Migrates the alert.
        /// </summary>
        /// <param name="dataRow">The data row.</param>
        private bool MigrateAlert(DataRow dataRow)
        {
            var alertId = dataRow.Field<int>("ID");
            _logger.Info(new LogData {Message = "Migration is started for [AlertID]: " + alertId + " [UserID]:" + dataRow.Field<int>("UserID") + " [Name]:" + dataRow.Field<string>("Name")});
            var searchType = dataRow.Field<string>("SearchType") ?? string.Empty;
            var oldFilterQueries = GetFilterQueries(dataRow);
            var oldSearchInfo = GetSearchInfo(dataRow);
            var migratedFilterQueries = string.Empty;
            var migratedSearchInfo = string.Empty;
            if (string.IsNullOrWhiteSpace(searchType))
            {
                _logger.Warning(new LogData { Message = "Empty search type. [AlertID]: " + alertId });
                return false;
            }
            if (!string.IsNullOrWhiteSpace(dataRow.Field<string>("PastPreselectionProfileData")))
            {
                _logger.Warning(new LogData { Message = "Unable to migrate PastPreselectionProfileData. [AlertID]: " + alertId + " [SearchType]: " + searchType });
                return false;
            }
            if (!string.IsNullOrWhiteSpace(oldFilterQueries))
            {
                var queries = GetAlertFilterQueries(oldFilterQueries);
                var finalQueries = new List<string>();
                if (queries != null && queries.Count > 0)
                {
                    var convertedQueries = new List<ConvertedQuery>();
                    foreach (var query in queries)
                    {
                        var analyzedQuery = QueryParser.Parse(query);
                        var convertedQuery = QueryConverter.Convert(analyzedQuery, _migrationDatas);
                        convertedQueries.Add(convertedQuery);
                        if (convertedQuery.Status == ConvertStatus.Failed)
                        {
                            break;
                        }
                    }
                    var failedQueries = convertedQueries.Where(x => x.Status == ConvertStatus.Failed).ToList();
                    if (failedQueries.Count > 0)
                    {
                        _logger.Warning(new LogData { Message = "Migration of filter failed for [AlertID]: " + alertId + " [Filters]: " + string.Join(" ", failedQueries.Select(x => "<<" + x.OldQuery + ">>").ToList()) + " [Main Filter]: " + oldFilterQueries });
                        return false;
                    }
                    else
                    {

                        foreach (var convertedQuery in convertedQueries)
                        {
                            if (convertedQuery.Status == ConvertStatus.Success)
                            {
                                finalQueries.AddRange(convertedQuery.Queries);
                            }
                            else if (convertedQuery.Status == ConvertStatus.Skiped)
                            {
                                _logger.Info(new LogData {Message = "Migration of filter Skiped for [AlertID]: " + alertId + " [Filter]: " + convertedQuery.OldQuery});
                            }
                        }
                    }
                }
                migratedFilterQueries = GenerateAlertFilter(finalQueries);
                _logger.Info(new LogData { Message = "Successfully Migrated filters for [AlertID]: " + alertId + " [Old Filter]: " + oldFilterQueries + " [New Filter]: " + migratedFilterQueries });
            }
            if (!string.IsNullOrWhiteSpace(oldSearchInfo))
            {
                var searchInformation = GetSearchInformation(oldSearchInfo);
                if (searchInformation != null)
                {
                    if (string.Equals(searchType, "basic search", StringComparison.OrdinalIgnoreCase))
                    {
                        var basicSearchInfo = new BasicSearchInfo
                        {
                            SearchText = searchInformation.SearchText,
                            SortBy = SortOrderMapper.GetMappingForOldSearch(searchInformation.SortBy, searchType),
                            Breadcrumb = searchInformation.Breadcrumb
                        };
                        migratedSearchInfo = basicSearchInfo.ToString();
                    }
                    else if (string.Equals(searchType, "comprehensive search", StringComparison.OrdinalIgnoreCase))
                    {
                        var comprehensiveSearchInfo = new ComprehensiveSearchInfo
                        {
                            SearchText = searchInformation.SearchText,
                            SortBy = SortOrderMapper.GetMappingForOldSearch(searchInformation.SortBy, searchType),
                            NotText = searchInformation.NotText,
                            TitleText = searchInformation.TitleText,
                            AuthorText = searchInformation.AuthorText,
                            Breadcrumb = searchInformation.Breadcrumb,
                            IsExtended = searchInformation.IsExtended,
                            IsBooleanWildcard = searchInformation.IsBooleanWildcard
                        };
                        if (!string.IsNullOrWhiteSpace(searchInformation.DateFilterOption))
                        {
                            comprehensiveSearchInfo.DateFilterOption = searchInformation.DateFilterOption;
                            comprehensiveSearchInfo.FromDate = ConvertDate(searchInformation.FromDate);
                            comprehensiveSearchInfo.ToDate = ConvertDate(searchInformation.ToDate);
                        }
                        migratedSearchInfo = comprehensiveSearchInfo.ToString();
                    }
                    else if (string.Equals(searchType, "DocumentBrowserWithBron", StringComparison.OrdinalIgnoreCase))
                    {
                        var sourceSearchInfo = new SourceSearchInfo
                        {
                            SourceSelectedNodes = searchInformation.SourceSelectedNodes,
                            Bron = searchInformation.Sources,
                            Breadcrumb = searchInformation.Breadcrumb
                        };
                        migratedSearchInfo = sourceSearchInfo.ToString();
                    }
                    else if (string.Equals(searchType, "current content", StringComparison.OrdinalIgnoreCase))
                    {
                        var sourceSearchInfo = new SourceSearchInfo
                        {
                            PublicationId = searchInformation.PublicationId,
                            SelectedCc = searchInformation.SelectedCc,
                            Breadcrumb = searchInformation.Breadcrumb
                        };
                        migratedSearchInfo = sourceSearchInfo.ToString();
                    }
                    else if (string.Equals(searchType, "Dossiers", StringComparison.OrdinalIgnoreCase))
                    {
                        var dossierSearchInfo = new DossierSearchInfo
                        {
                            SearchText = searchInformation.SearchText,
                            DossierId = searchInformation.DossierId,
                            SubDossierId = searchInformation.SubDossierId,
                            ClickedTagIds = searchInformation.ClickedTagIds,
                            ExcludedTagIds = searchInformation.ExcludedTagIds,
                            Breadcrumb = searchInformation.Breadcrumb
                        };
                        migratedSearchInfo = dossierSearchInfo.ToString();
                    }
                    else if (string.Equals(searchType, "ParliamentHistory", StringComparison.OrdinalIgnoreCase))
                    {
                        var parliamentHistorySearchInfo = new ParliamentHistorySearchInfo
                        {
                            SearchText = searchInformation.SearchText,
                            ParliamentHistoryText = searchInformation.ParliamentHistoryText,
                            DocumentId = searchInformation.DocumentId,
                            DocumentLinkTypeId = searchInformation.DocumentLinkTypeId,
                            IsTopLevel = searchInformation.IsTopLevel,
                            Breadcrumb = searchInformation.Breadcrumb
                        };
                        migratedSearchInfo = parliamentHistorySearchInfo.ToString();
                    }
                    else
                    {
                        _logger.Warning(new LogData { Message = "Unknown search type. [AlertID]: " + alertId + " [SearchType]: " + searchType });
                        return false;
                    }
                }
                if (!string.IsNullOrWhiteSpace(migratedSearchInfo))
                {
                    _logger.Info(new LogData { Message = "Successfully Migrated SearchInfo for [AlertID]: " + alertId + " [SearchType]: " + searchType + " [SearchInfo]: " + oldSearchInfo + " => " + migratedSearchInfo });
                }
            }
            Update(alertId, oldSearchInfo, migratedSearchInfo, oldFilterQueries, migratedFilterQueries);
            _logger.Info(new LogData {Message = "Migration is completed for [AlertID]: " + alertId});
            return true;
        }

        /// <summary>
        /// Gets the search information.
        /// </summary>
        /// <param name="dataRow">The data row.</param>
        /// <returns>
        /// Returns search information
        /// </returns>
        private static string GetSearchInfo(DataRow dataRow)
        {
            //return dataRow.Field<string>("SearchInfo");
            var isMigrated = dataRow.Field<bool?>("NSP_Migration_2");
            var backupSearchInfo = dataRow.Field<string>("SearchInfo_Backup_V1");
            return isMigrated.HasValue && isMigrated.Value && !string.IsNullOrWhiteSpace(backupSearchInfo) ? backupSearchInfo : dataRow.Field<string>("SearchInfo");
        }

        /// <summary>
        /// Gets the search information.
        /// </summary>
        /// <param name="dataRow">The data row.</param>
        /// <returns>
        /// Returns search information
        /// </returns>
        private static string GetFilterQueries(DataRow dataRow)
        {
            //return dataRow.Field<string>("FilterQueries") ?? string.Empty;
            var isMigrated = dataRow.Field<bool?>("NSP_Migration_2");
            var backupFilterQueries = dataRow.Field<string>("FilterQueries_Backup_V1");
            return isMigrated.HasValue && isMigrated.Value && !string.IsNullOrWhiteSpace(backupFilterQueries) ? backupFilterQueries : (dataRow.Field<string>("FilterQueries") ?? string.Empty);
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
        /// Gets the alert filter queries.
        /// </summary>
        /// <param name="filterQuery">The filter query.</param>
        /// <returns></returns>
        private static ICollection<string> GetAlertFilterQueries(string filterQuery)
        {
            if (!string.IsNullOrWhiteSpace(filterQuery))
            {
                var dsFilterQuery = new DataSet();
                var xmlDoc = new XmlDocument();
                xmlDoc.LoadXml(filterQuery);
                var xmlReader = new XmlNodeReader(xmlDoc);
                dsFilterQuery.ReadXml(xmlReader);
                if (dsFilterQuery.Tables.Count > 0 && dsFilterQuery.Tables[0].Columns.Contains("FQ"))
                {
                    return (from DataRow dr in dsFilterQuery.Tables[0].Rows where !string.IsNullOrWhiteSpace(dr["FQ"].ToString()) select WebUtility.UrlDecode(dr["FQ"].ToString().Trim())).ToList();
                }
            }
            return null;
        }

        private static string GenerateAlertFilter(ICollection<string> filters)
        {
            var addElement = new XElement("filterqueries");
            if (filters != null && filters.Count > 0)
            {
                foreach (var filterRecord in filters)
                {
                    var filterQueryTextElement = new XElement("query");
                    filterQueryTextElement.Add(new XElement("fq", new XCData(filterRecord)));
                    addElement.Add(filterQueryTextElement);
                }
            }
            return addElement.ToString(SaveOptions.DisableFormatting);
        }

        /// <summary>
        /// Updates the specified alert identifier.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        /// <param name="oldSearchInfo">The old search information.</param>
        /// <param name="newSearchInfo">The new search information.</param>
        /// <param name="oldFilterQueries">The old filter queries.</param>
        /// <param name="newFilterQueries">The new filter queries.</param>
        private void Update(int alertId, string oldSearchInfo, string newSearchInfo, string oldFilterQueries, string newFilterQueries)
        {
            if (!CommandLineArgument.IsProcessMode) return;
            var sql = "UPDATE Alert Set SearchInfo=@NewSearchInfo, SearchInfo_Backup_V1=@OldSearchInfo, FilterQueries=@NewFilterQueries, FilterQueries_Backup_V1=@OldFilterQueries, NSP_Migration_2=1, IsSaveFromNewSearch=1 WHERE Id=@Id";
            var parameters = new List<SqlParameter>
            {
                new SqlParameter("@Id", alertId),
                new SqlParameter("@NewSearchInfo", newSearchInfo),
                new SqlParameter("@OldSearchInfo", oldSearchInfo),
                new SqlParameter("@NewFilterQueries", newFilterQueries),
                new SqlParameter("@OldFilterQueries", oldFilterQueries)
            };
            DatabaseHelper.ExecuteNonQuery(sql, ApplicationSetting.DatabaseConnectionString, parameters);
            _logger.Info(new LogData { Message = "Alert is updated. [AlertID]: " + alertId });
        }

        #endregion
    }
}
