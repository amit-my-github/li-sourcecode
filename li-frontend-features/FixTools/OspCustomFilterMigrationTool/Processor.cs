using LI.Core.Extensions;
using Newtonsoft.Json;
using OspCustomFilterMigrationTool.Analysis;
using OspCustomFilterMigrationTool.Configuration;
using OspCustomFilterMigrationTool.Data;
using OspCustomFilterMigrationTool.Logging;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace OspCustomFilterMigrationTool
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

        /// <summary>
        /// All characters with space regex
        /// </summary>
        private static readonly Regex AllCharactersWithSpaceRegex = new Regex("(\\+|\\&\\&|\\|\\||\\!|\\(|\\)|\\{|\\}|\\[|\\]|\\^|\\\"|\\~|\\*|\\?|\\:|\\\\|\\-|\\ |\\/)", RegexOptions.Compiled);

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
                    var customFilters = GetCustomFilters();
                    if (customFilters.HasData())
                    {
                        var success = 0;
                        var failed = 0;
                        var failedIds = new List<int>();
                        _logger.Info(new LogData { Message = "Total " + customFilters.Tables[0].Rows.Count + " custom filter(s) found for processing." });
                        foreach (DataRow dataRow in customFilters.Tables[0].Rows)
                        {
                            if (MigrateCustomFilter(dataRow))
                            {
                                success++;
                            }
                            else
                            {
                                failed++;
                                failedIds.Add(dataRow.Field<int>("ID"));
                            }
                        }
                        _logger.Info(new LogData { Message = "Total " + success + " custom filter(s) are migrated. Total " + failed + " custom filter(s) are failed." });
                        _logger.Info(new LogData { Message = "Failed custom filter Ids: " + string.Join(",", failedIds) });
                    }
                    else
                    {
                        _logger.Warning(new LogData { Message = "No custom filter found for migration." });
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
        /// Gets custom filters.
        /// </summary>
        /// <returns>Returns custom filters</returns>
        private DataSet GetCustomFilters()
        {
            _logger.Info(new LogData { Message = "Fetching custom filters...." });
            var sql = new StringBuilder();
            sql.Append("SELECT PreSelectionProfiles.ID, PreSelectionProfiles.UserID, PreSelectionProfiles.Name, PreSelectionProfiles.ProfileData, PreSelectionProfiles.TextFilterData, PreSelectionProfiles.NSP_Migration_1, PreSelectionProfiles.ProfileData_Backup_V1, PreSelectionProfiles.TextFilterData_Backup_V1 FROM PreSelectionProfiles ");
            //sql.Append("SELECT PreSelectionProfiles.ID, PreSelectionProfiles.UserID, PreSelectionProfiles.Name, PreSelectionProfiles.ProfileData, PreSelectionProfiles.TextFilterData FROM PreSelectionProfiles ");
            sql.Append("INNER JOIN AppUser ON PreSelectionProfiles.UserID=AppUser.UserID ");
            sql.Append("Where PreSelectionProfiles.MarkDeleted=0 ");
            if (CommandLineArgument.IsRemigrateMode)
            {
                sql.Append("AND (IsNull(PreSelectionProfiles.IsNewSearchFormat,0)=0 OR (IsNull(PreSelectionProfiles.IsNewSearchFormat,0)=1 AND IsNull(PreSelectionProfiles.NSP_Migration_1,0)=1)) ");
            }
            else
            {
                sql.Append("AND IsNull(PreSelectionProfiles.IsNewSearchFormat,0)=0 ");
            }
            if (CommandLineArgument.CustomFilterIds.Count > 0)
            {
                sql.Append("AND PreSelectionProfiles.Id IN (");
                sql.Append(string.Join(",", CommandLineArgument.CustomFilterIds));
                sql.Append(") ");
            }
            if (CommandLineArgument.UserIds.Count > 0)
            {
                sql.Append("AND PreSelectionProfiles.UserId IN (");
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
        /// Migrates the custom filter.
        /// </summary>
        /// <param name="dataRow">The data row.</param>
        /// <returns>Returs true if success; otherwise false.</returns>
        private bool MigrateCustomFilter(DataRow dataRow)
        {
            var customFilterId = dataRow.Field<int>("ID");
            _logger.Info(new LogData { Message = "Migration is started for [CustomFilterID]: " + customFilterId + " [UserID]:" + dataRow.Field<int>("UserID") + " [Name]:" + dataRow.Field<string>("Name") });
            var oldProfileData = GetProfileData(dataRow);
            var oldTextFilterData = GetTextFilterData(dataRow);
            var migratedProfileData = string.Empty;
            var migratedTextFilterData = string.Empty;
            if (!string.IsNullOrWhiteSpace(oldProfileData))
            {
                var navigationFilters = JsonConvert.DeserializeObject<Dictionary<int, CSBreadcrumbData>>(oldProfileData);
                var advanceFilters = new List<AdvanceFilter>();
                if (navigationFilters != null && navigationFilters.Count > 0)
                {
                    foreach (var navigationFilter in navigationFilters)
                    {
                        var finalQueries = new List<string>();
                        if (navigationFilter.Value.CSFillterDataList != null && navigationFilter.Value.CSFillterDataList.Count > 0)
                        {
                            var convertedQueries = new List<ConvertedQuery>();
                            foreach (var filter in navigationFilter.Value.CSFillterDataList.Where(itemSub => itemSub.Value != null))
                            {
                                switch (filter.Value.FilterType)
                                {
                                    case CSFillterData.CSFilterType.Bron:
                                        var bronQueries = GetSourceFilterQuery(filter);
                                        if (bronQueries != null)
                                        {
                                            convertedQueries.AddRange(bronQueries);
                                        }
                                        break;
                                    case CSFillterData.CSFilterType.Navigation:
                                        var queries = GetNavigationFilterQuery(navigationFilters, filter, navigationFilter);
                                        if (queries != null)
                                        {
                                            convertedQueries.AddRange(queries);
                                        }
                                        break;
                                }
                            }
                            var failedQueries = convertedQueries.Where(x => x.Status == ConvertStatus.Failed).ToList();
                            if (failedQueries.Count > 0)
                            {
                                _logger.Warning(new LogData { Message = "Migration of filter failed for [CustomFilterID]: " + customFilterId + " [Filters]: " + string.Join(" ", failedQueries.Select(x => "<<" + x.OldQuery + ">>").ToList()) + " [ProfileData]: " + oldProfileData });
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
                                        _logger.Info(new LogData { Message = "Migration of filter Skiped for [CustomFilterID]: " + customFilterId + " [Filter]: " + convertedQuery.OldQuery });
                                    }
                                }
                            }
                        }
                        if (finalQueries.Count > 0)
                        {
                            var advanceFilter = new AdvanceFilter();
                            advanceFilter.Filters.AddRange(finalQueries);
                            advanceFilters.Add(advanceFilter);
                        }
                    }
                }
                if (advanceFilters.Count > 0)
                {
                    migratedProfileData = JsonConvert.SerializeObject(advanceFilters);
                }
                _logger.Info(new LogData { Message = "Successfully Migrated filters for [CustomFilterID]: " + customFilterId + " [Old Data]: " + oldProfileData + " [New Data]: " + migratedProfileData });
            }
            if (!string.IsNullOrWhiteSpace(oldTextFilterData))
            {
                var textFilters = JsonConvert.DeserializeObject<Dictionary<int, TextFilterData>>(oldTextFilterData);
                var newTextFilters = new Dictionary<int, TextFilterData>();
                if (textFilters != null && textFilters.Count > 0)
                {
                    foreach (var textFilter in textFilters)
                    {
                        if (textFilter.Value != null)
                        {
                            if (string.Equals(textFilter.Value.ThesaurusOption, "BOOLEAN_WILDCARD", StringComparison.OrdinalIgnoreCase))
                            {
                                _logger.Warning(new LogData { Message = "Migration of text filter failed due to BOOLEAN_WILDCARD query. [CustomFilterID]: " + customFilterId + " [TextFilterData]: " + oldTextFilterData });
                                return false;
                            }
                            var textFilterData = new TextFilterData();
                            if (!string.IsNullOrWhiteSpace(textFilter.Value.SearchText) && !string.IsNullOrWhiteSpace(textFilter.Value.NotText))
                            {
                                textFilterData.SearchText = $"+({textFilter.Value.SearchText.Trim()}) -({textFilter.Value.NotText.Trim()})";
                            }
                            else if(!string.IsNullOrWhiteSpace(textFilter.Value.SearchText))
                            {
                                textFilterData.SearchText = textFilter.Value.SearchText.Trim();
                            }
                            else if (!string.IsNullOrWhiteSpace(textFilter.Value.NotText))
                            {
                                textFilterData.SearchText = $"-({textFilter.Value.NotText.Trim()})";
                            }
                            newTextFilters.Add(newTextFilters.Count + 1, textFilterData);
                        }
                    }
                }
                if (newTextFilters.Count > 0)
                {
                    migratedTextFilterData = JsonConvert.SerializeObject(newTextFilters);
                }
                _logger.Info(new LogData { Message = "Successfully Migrated text filter data for [CustomFilterID]: " + customFilterId + " [Old Data]: " + oldTextFilterData + " [New Data]: " + migratedTextFilterData });
            }
            if (string.IsNullOrWhiteSpace(migratedProfileData) && string.IsNullOrWhiteSpace(migratedTextFilterData))
            {
                _logger.Warning(new LogData {Message = "Migration of custom filter failed due to NULL data. [CustomFilterID]: " + customFilterId + " [TextFilterData]: " + (oldTextFilterData ?? string.Empty) + " [ProfileData]: " + (oldProfileData ?? string.Empty)});
                return false;
            }
            Update(customFilterId, oldProfileData, migratedProfileData, oldTextFilterData, migratedTextFilterData);
            _logger.Info(new LogData { Message = "Migration is completed for [CustomFilterID]: " + customFilterId });
            return true;
        }

        private List<ConvertedQuery> GetNavigationFilterQuery(Dictionary<int, CSBreadcrumbData> breadcrumb, KeyValuePair<int, CSFillterData> itemSub, KeyValuePair<int, CSBreadcrumbData> itemMain)
        {
            var convertedQueries = new List<ConvertedQuery>();
            var parameters = itemSub.Value.NavData;
            if (parameters != null)
            {
                if (parameters.IsSpecialFilterUsed)
                {
                    if (!string.IsNullOrWhiteSpace(parameters.SpecialFilter))
                    {
                        var specialFilter = parameters.SpecialFilter.Trim();
                        var analyzedQuery = QueryParser.Parse(specialFilter);
                        var convertedQuery = QueryConverter.Convert(analyzedQuery, _migrationDatas);
                        convertedQueries.Add(convertedQuery);
                    }
                }
                else if (parameters.IsAdvance)
                {
                    if (!string.IsNullOrWhiteSpace(parameters.SolrFilter))
                    {
                        foreach (var filter in parameters.SolrFilter.Split(Convert.ToChar("&", CultureInfo.InvariantCulture)))
                        {
                            var filterItem = filter;
                            if (!string.IsNullOrWhiteSpace(filterItem))
                            {
                                if (filterItem.Trim().StartsWith("fq=", StringComparison.OrdinalIgnoreCase))
                                {
                                    filterItem = filterItem.Trim().Substring(3);
                                }
                                if ((string.Equals(parameters.FacetType, "AdvanceExclude", StringComparison.OrdinalIgnoreCase) || filterItem.Trim().StartsWith("NOT ", StringComparison.OrdinalIgnoreCase)) && breadcrumb.Count > 1 && itemMain.Value.CSFillterDataList.Count == 1)
                                {
                                    convertedQueries.Add(new ConvertedQuery {Status = ConvertStatus.Failed, OldQuery = filterItem });
                                }
                                else
                                {
                                    var decodedFilterItem = filterItem.ToUrlDecode();
                                    var analyzedQuery = QueryParser.Parse(decodedFilterItem);
                                    var convertedQuery = QueryConverter.Convert(analyzedQuery, _migrationDatas);
                                    convertedQueries.Add(convertedQuery);
                                }
                            }
                        }
                    }
                }
                else
                {
                    if (!string.IsNullOrWhiteSpace(parameters.SolrFilter))
                    {
                        foreach (var filterItem in parameters.SolrFilter.Split(Convert.ToChar("Ñ", CultureInfo.InvariantCulture)))
                        {
                            var filterParameter = filterItem.Split(Convert.ToChar(":", CultureInfo.InvariantCulture));
                            if (filterParameter.Length > 1)
                            {
                                var analyzedQuery = QueryParser.Parse(filterParameter[0].Trim()+ ":" + GetDecodedNavigationFilterValue(filterParameter[1].Trim()));
                                var convertedQuery = QueryConverter.Convert(analyzedQuery, _migrationDatas);
                                convertedQueries.Add(convertedQuery);
                            }
                        }
                    }
                }
            }
            return convertedQueries;
        }
        
        private List<ConvertedQuery> GetSourceFilterQuery(KeyValuePair<int, CSFillterData> itemSub)
        {
            var convertedQueries = new List<ConvertedQuery>();
            if (itemSub.Value.BronData != null)
            {
                var sources = new List<string>();
                var oldQueries = new List<string>();
                if (itemSub.Value.BronData.IsAdvanceSelection)
                {
                    if (itemSub.Value.BronData.AllBronData != null && itemSub.Value.BronData.AllBronData.Count > 0)
                    {
                        foreach (var bronData in itemSub.Value.BronData.AllBronData)
                        {
                            if (bronData.IsInternalBron == false && !string.IsNullOrWhiteSpace(bronData.DisplayCode))
                            {
                                sources.Add(bronData.DisplayCode);
                                if (!string.IsNullOrWhiteSpace(bronData.SolrFilter))
                                {
                                    oldQueries.Add(bronData.SolrFilter);
                                }
                            }
                        }
                    }
                }
                else if (itemSub.Value.BronData.IsInternalBron == false && !string.IsNullOrWhiteSpace(itemSub.Value.BronData.DisplayCode))
                {
                    sources.Add(itemSub.Value.BronData.DisplayCode);
                    if (!string.IsNullOrWhiteSpace(itemSub.Value.BronData.SolrFilter))
                    {
                        oldQueries.Add(itemSub.Value.BronData.SolrFilter);
                    }
                }
                if (sources.Count > 0)
                {
                    convertedQueries.Add(new ConvertedQuery
                    {
                        Status = ConvertStatus.Success,
                        Queries = new List<string> {QueryConverter.GetQuery("Source", sources)},
                        OldQuery = string.Join("##", oldQueries)
                    });
                }
            }
            return convertedQueries;
        }

        /// <summary>
        /// Gets the decoded navigation filter value.
        /// </summary>
        /// <param name="filterValue">The filter value.</param>
        /// <returns>
        /// Returns decoded value of navigation filter
        /// </returns>
        private static string GetDecodedNavigationFilterValue(string filterValue)
        {
            if (!string.IsNullOrWhiteSpace(filterValue))
            {
                filterValue = filterValue.Replace("@~@", ":");
                filterValue = AllCharactersWithSpaceRegex.Replace(filterValue, "\\$1");
            }
            return filterValue;
        }

        /// <summary>
        /// Gets the text filter data.
        /// </summary>
        /// <param name="dataRow">The data row.</param>
        /// <returns>Returns text filter data</returns>
        private static string GetTextFilterData(DataRow dataRow)
        {
            //return dataRow.Field<string>("TextFilterData");
            var isMigrated = dataRow.Field<bool?>("NSP_Migration_1");
            var backupTextFilterData = dataRow.Field<string>("TextFilterData_Backup_V1");
            return isMigrated.HasValue && isMigrated.Value && !string.IsNullOrWhiteSpace(backupTextFilterData) ? backupTextFilterData : dataRow.Field<string>("TextFilterData");
        }

        /// <summary>
        /// Gets the profile data.
        /// </summary>
        /// <param name="dataRow">The data row.</param>
        /// <returns>Returns profile data</returns>
        private static string GetProfileData(DataRow dataRow)
        {
            //return dataRow.Field<string>("ProfileData") ?? string.Empty;
            var isMigrated = dataRow.Field<bool?>("NSP_Migration_1");
            var backupProfileData = dataRow.Field<string>("ProfileData_Backup_V1");
            return isMigrated.HasValue && isMigrated.Value && !string.IsNullOrWhiteSpace(backupProfileData) ? backupProfileData : (dataRow.Field<string>("ProfileData") ?? string.Empty);
        }

        /// <summary>
        /// Updates the specified custom filter identifier.
        /// </summary>
        /// <param name="customFilterId">The custom filter identifier.</param>
        /// <param name="oldProfileData">The old profile data.</param>
        /// <param name="migratedProfileData">The migrated profile data.</param>
        /// <param name="oldTextFilterData">The old text filter data.</param>
        /// <param name="migratedTextFilterData">The migrated text filter data.</param>
        private void Update(int customFilterId, string oldProfileData, string migratedProfileData, string oldTextFilterData, string migratedTextFilterData)
        {
            if (!CommandLineArgument.IsProcessMode) return;
            var sql = "UPDATE PreSelectionProfiles Set ProfileData=@NewProfileData, ProfileData_Backup_V1=@OldProfileData, TextFilterData=@NewTextFilterData, TextFilterData_Backup_V1=@OldTextFilterData, NSP_Migration_1=1, IsNewSearchFormat=1 WHERE Id=@Id";
            var parameters = new List<SqlParameter>
            {
                new SqlParameter("@Id", customFilterId)
            };
            parameters.Add(!string.IsNullOrWhiteSpace(migratedProfileData) ? new SqlParameter("@NewProfileData", migratedProfileData) : new SqlParameter("@NewProfileData", DBNull.Value));
            parameters.Add(!string.IsNullOrWhiteSpace(oldProfileData) ? new SqlParameter("@OldProfileData", oldProfileData) : new SqlParameter("@OldProfileData", DBNull.Value));
            parameters.Add(!string.IsNullOrWhiteSpace(migratedTextFilterData) ? new SqlParameter("@NewTextFilterData", migratedTextFilterData) : new SqlParameter("@NewTextFilterData", DBNull.Value));
            parameters.Add(!string.IsNullOrWhiteSpace(oldTextFilterData) ? new SqlParameter("@OldTextFilterData", oldTextFilterData) : new SqlParameter("@OldTextFilterData", DBNull.Value));
            DatabaseHelper.ExecuteNonQuery(sql, ApplicationSetting.DatabaseConnectionString, parameters);
            _logger.Info(new LogData { Message = "Custom filter is updated. [CustomFilterID]: " + customFilterId });
        }

        #endregion
    }
}
