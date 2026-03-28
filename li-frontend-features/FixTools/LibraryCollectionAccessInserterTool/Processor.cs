using LI.Core.Extensions;
using LibraryCollectionAccessInserterTool.Configuration;
using LibraryCollectionAccessInserterTool.Logging;
using OfficeOpenXml;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;

namespace LibraryCollectionAccessInserterTool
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
        /// The skipped rows
        /// </summary>
        private int _skippedRows;

        /// <summary>
        /// The total rows
        /// </summary>
        private int _totalRows;

        /// <summary>
        /// The excel columns
        /// </summary>
        private IDictionary<string, string> _excelColumns;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="Processor" /> class.
        /// </summary>
        /// <param name="logger">The logger.</param>
        public Processor(ILogger logger)
        {
            _logger = logger;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Processes the specified file path.
        /// </summary>
        /// <param name="filePath">The file path.</param>
        public void Process(string filePath)
        {
            try
            {
                _logger.Info(new LogData { Message = "Library collection access insertion process has been started." });
                var libraryCollectionAccess = Parse(filePath);
                if (libraryCollectionAccess.HasItem())
                {
                    foreach (var collectionAccess in libraryCollectionAccess)
                    {
                        if (collectionAccess.CompanyId > 0 && !string.IsNullOrWhiteSpace(collectionAccess.AccessCode) && !string.IsNullOrWhiteSpace(collectionAccess.CollectionAccessCode))
                        {
                            var sites = GetAccessibleSites(collectionAccess.AccessCode, collectionAccess.CompanyId);
                            if (sites.HasItem())
                            {
                                var libraryCollectionAccessSaveRequest = SetLibraryCollectionAccessSaveRequest(collectionAccess, sites);
                                if (libraryCollectionAccessSaveRequest.HasItem())
                                {
                                    SaveLibraryCollectionAccess(libraryCollectionAccessSaveRequest);
                                }
                            }
                            else
                            {
                                _logger.Warning(new LogData { Message = string.Format(CultureInfo.InvariantCulture, "[Row number: {0}] has been skipped as no site access found for [CompanyId: {1}] with [AccessCode: {2}].", collectionAccess.RowId, collectionAccess.CompanyId, collectionAccess.AccessCode) });
                                _skippedRows++;
                            }
                        }
                        else
                        {
                            _skippedRows++;
                        }
                    }
                    if (_skippedRows > 0)
                    {
                        _logger.Warning(new LogData { Message = $"Total: [{_skippedRows}/{_totalRows}] records have been skipped." });
                    }
                    _logger.Info(new LogData { Message = string.Format(CultureInfo.InvariantCulture, "Total:[{0}/{1}] records have been processed successfully.", _totalRows - _skippedRows, _totalRows) });
                }
                _logger.Info(new LogData { Message = "Library collection access insertion process has been completed." });
            }
            catch (Exception ex)
            {
                _logger.Error(new LogData { Message = ex.ToString() });
            }
        }

        /// <summary>
        /// Parses the specified file path.
        /// </summary>
        /// <param name="filePath">The file path.</param>
        /// <returns>Returns the list of library collection access.</returns>
        private ICollection<LibraryCollectionAccess> Parse(string filePath)
        {
            var file = new FileInfo(filePath);
            using (var package = new ExcelPackage(file))
            {
                if (package.Workbook.Worksheets.Count > 0)
                {
                    var workbook = package.Workbook;
                    return RowScanner(workbook.Worksheets);
                }
            }
            return new List<LibraryCollectionAccess>();
        }

        /// <summary>
        /// Rows the scanner.
        /// </summary>
        /// <param name="worksheets">The worksheets.</param>
        /// <returns>Returns the list of library collection access.</returns>
        private ICollection<LibraryCollectionAccess> RowScanner(ExcelWorksheets worksheets)
        {
            var worksheet = worksheets.FirstOrDefault();
            var libraryCollectionAccess = new List<LibraryCollectionAccess>();
            if (worksheet != null)
            {
                _logger.Info(new LogData { Message = "Row scanning process has been started." });
                InitializeMappings();
                var start = worksheet.Dimension.Start;
                var end = worksheet.Dimension.End;
                var startCol = start.Column;
                var startRow = start.Row;
                var endCol = end.Column;
                var endRow = end.Row;
                _totalRows = endRow - 1;
                var columns = GetExcelMaps(startCol, endCol, worksheet, startRow);
                GetLibraryCollectionAccessInfo(startRow, endRow, columns, worksheet, libraryCollectionAccess);
                if (libraryCollectionAccess.HasItem())
                {
                    _logger.Info(new LogData { Message = string.Format(CultureInfo.InvariantCulture, "Total:[{0}/{1}] records found for insertion.", libraryCollectionAccess.Count, _totalRows) });
                }
                _logger.Info(new LogData { Message = "Row scanning process has been completed." });
            }
            return libraryCollectionAccess;
        }

        /// <summary>
        /// Sets the library collection access save request.
        /// </summary>
        /// <param name="libraryCollectionAccess">The library collection access.</param>
        /// <param name="siteIds">The site ids.</param>
        /// <returns>Returns the library collection access save request.</returns>
        private ICollection<LibraryCollectionAccessSaveRequest> SetLibraryCollectionAccessSaveRequest(LibraryCollectionAccess libraryCollectionAccess, IEnumerable<int> siteIds)
        {
            var libraryCollectionAccessSaveRequest = new List<LibraryCollectionAccessSaveRequest>();
            var libraryCollectionId = GetLibraryCollectionId(libraryCollectionAccess.CollectionAccessCode);
            if (libraryCollectionId.HasData())
            {
                var collectionId = Convert.ToInt32(libraryCollectionId.Tables[0].Rows[0]["CollectionId"]);
                if (collectionId > 0)
                {
                    var duplicateLibraryCollectionAccessSiteIds = new List<int>();
                    foreach (var siteId in siteIds)
                    {
                        var duplicateLibraryCollectionAccess = LibraryCollectionAccessExistCheck(collectionId, libraryCollectionAccess.CompanyId, siteId);
                        if (duplicateLibraryCollectionAccess.HasData())
                        {
                            var duplicateLibraryCollectionAccessCount = Convert.ToInt32(duplicateLibraryCollectionAccess.Tables[0].Rows[0]["LibraryCollectionAccessCount"]);
                            if (duplicateLibraryCollectionAccessCount == 0)
                            {
                                var request = new LibraryCollectionAccessSaveRequest
                                {
                                    LibraryCollectionId = collectionId,
                                    CompanyId = libraryCollectionAccess.CompanyId,
                                    SiteId = siteId,
                                    License = 99,
                                    DateCreated = DateTime.Now
                                };
                                libraryCollectionAccessSaveRequest.Add(request);
                            }
                            else
                            {
                                duplicateLibraryCollectionAccessSiteIds.Add(siteId);
                            }
                        }
                    }
                    if (duplicateLibraryCollectionAccessSiteIds.Count > 0)
                    {
                        var duplicateCollectionAccessSiteIds = string.Join(", ", duplicateLibraryCollectionAccessSiteIds);
                        if (!string.IsNullOrWhiteSpace(duplicateCollectionAccessSiteIds))
                        {
                            _logger.Warning(new LogData { Message = string.Format(CultureInfo.InvariantCulture, "[Row number: {0}]: Record already exists with [LibraryCollectionId: {1}], [LibraryCollectionAccessCode: {2}], [CompanyId: {3}], [SiteId: {4}]", libraryCollectionAccess.RowId, collectionId, libraryCollectionAccess.CollectionAccessCode, libraryCollectionAccess.CompanyId, duplicateCollectionAccessSiteIds) });
                        }
                    }
                }
                else
                {
                    _logger.Warning(new LogData { Message = string.Format(CultureInfo.InvariantCulture, "[Row number: {0}] has been skipped as [LibraryCollectionAccessCode: {1}] does not exists.", libraryCollectionAccess.RowId, libraryCollectionAccess.CollectionAccessCode) });
                    _skippedRows++;
                }
            }
            else
            {
                _logger.Warning(new LogData { Message = string.Format(CultureInfo.InvariantCulture, "[Row number: {0}] has been skipped as [LibraryCollectionAccessCode: {1}] does not exists.", libraryCollectionAccess.RowId, libraryCollectionAccess.CollectionAccessCode) });
                _skippedRows++;
            }
            return libraryCollectionAccessSaveRequest;
        }

        /// <summary>
        /// Gets the accessible sub sites.
        /// </summary>
        /// <returns>Returns the accessible sub sites.</returns>
        private static DataSet GetAccessibleSubSites(string accessCode, int companyId)
        {
            var id = GetAccessCodeId(accessCode);
            if (id.HasData())
            {
                var accessCodeId = Convert.ToInt32(id.Tables[0].Rows[0]["AccessCodeID"]);
                if (accessCodeId > 0)
                {
                    var sqlQuery = new StringBuilder();
                    sqlQuery.Append(" SELECT SiteID FROM CompanyAccess WHERE AccessCodeID=@AccessCodeID AND CompID=@CompID ");
                    using (var objDb = new DatabaseHelper(ApplicationSetting.DatabaseConnectionString))
                    {
                        objDb.AddParameter("@AccessCodeID", accessCodeId);
                        objDb.AddParameter("@CompID", companyId);
                        return objDb.ExecuteDataSet(sqlQuery.ToString());
                    }
                }
            }
            return new DataSet();
        }

        /// <summary>
        /// Gets the access code identifier.
        /// </summary>
        /// <param name="accessCode">The access code.</param>
        /// <returns>Returns the access code identifier.</returns>
        private static DataSet GetAccessCodeId(string accessCode)
        {
            var sqlQuery = new StringBuilder();
            sqlQuery.Append(" SELECT AccessCodeID FROM AccessCodes WHERE AccessCode=@AccessCode ");
            using (var objDb = new DatabaseHelper(ApplicationSetting.DatabaseConnectionString))
            {
                objDb.AddParameter("@AccessCode", accessCode);
                return objDb.ExecuteDataSet(sqlQuery.ToString());
            }
        }

        /// <summary>
        /// Gets the library collection identifier.
        /// </summary>
        /// <param name="collectionAccessCode">The collection access code.</param>
        /// <returns>Returns the library collection identifier.</returns>
        private static DataSet GetLibraryCollectionId(string collectionAccessCode)
        {
            var sqlQuery = new StringBuilder();
            sqlQuery.Append(" SELECT Id AS CollectionId FROM LibraryCollection WHERE AccessCode=@AccessCode ");
            using (var objDb = new DatabaseHelper(ApplicationSetting.DatabaseConnectionString))
            {
                objDb.AddParameter("@AccessCode", collectionAccessCode);
                return objDb.ExecuteDataSet(sqlQuery.ToString());
            }
        }

        /// <summary>
        /// Gets the accessible sites.
        /// </summary>
        /// <param name="accessCode">The access code.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>Returns the accessible sites.</returns>
        private static ICollection<int> GetAccessibleSites(string accessCode, int companyId)
        {
            var subSites = new List<int>();
            var sites = GetAccessibleSubSites(accessCode, companyId);
            if (sites.HasData())
            {
                foreach (DataRow site in sites.Tables[0].Rows)
                {
                    subSites.Add(Convert.ToInt32(site["SiteID"]));
                }
            }
            return subSites;
        }

        /// <summary>
        /// Saves the library collection access.
        /// </summary>
        /// <param name="libraryCollectionAccessSaveRequest">The library collection access save request.</param>
        private static void SaveLibraryCollectionAccess(ICollection<LibraryCollectionAccessSaveRequest> libraryCollectionAccessSaveRequest)
        {
            if (libraryCollectionAccessSaveRequest != null && libraryCollectionAccessSaveRequest.Count > 0)
            {
                var sqlQuery = new StringBuilder();
                using (var objDb = new DatabaseHelper(ApplicationSetting.DatabaseConnectionString))
                {
                    sqlQuery.Append(" INSERT INTO LibraryCollectionAccess ([LibraryCollectionId],[CompanyId],[SiteId],[License],[DateCreated],[DateModified]) VALUES (@LibraryCollectionId,@CompanyId,@SiteId,@License,@DateCreated,@DateModified)");
                    foreach (var libraryCollectionAccess in libraryCollectionAccessSaveRequest)
                    {
                        objDb.AddParameter("@LibraryCollectionId", libraryCollectionAccess.LibraryCollectionId);
                        objDb.AddParameter("@CompanyId", libraryCollectionAccess.CompanyId);
                        objDb.AddParameter("@SiteId", libraryCollectionAccess.SiteId);
                        objDb.AddParameter("@License", libraryCollectionAccess.License);
                        objDb.AddParameter("@DateCreated", libraryCollectionAccess.DateCreated);
                        objDb.AddParameter("@DateModified", DBNull.Value);
                        objDb.ExecuteNonQuery(sqlQuery.ToString());
                    }
                }
            }
        }

        /// <summary>
        /// Determines the existing library collection access in database.
        /// </summary>
        /// <param name="libraryCollectionId">The library collection identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="siteId">The site identifier.</param>
        /// <returns>Returns the count of existing library collection access in database.</returns>
        private static DataSet LibraryCollectionAccessExistCheck(long libraryCollectionId, int companyId, int siteId)
        {
            var sqlQuery = new StringBuilder();
            sqlQuery.Append(" SELECT COUNT(*) AS LibraryCollectionAccessCount FROM LibraryCollectionAccess WHERE LibraryCollectionId=@LibraryCollectionId AND CompanyId=@CompanyId AND SiteId=@SiteId ");
            using (var objDb = new DatabaseHelper(ApplicationSetting.DatabaseConnectionString))
            {
                objDb.AddParameter("@LibraryCollectionId", libraryCollectionId);
                objDb.AddParameter("@CompanyId", companyId);
                objDb.AddParameter("@SiteId", siteId);
                return objDb.ExecuteDataSet(sqlQuery.ToString());
            }
        }

        /// <summary>
        /// Initializes the mappings.
        /// </summary>
        private void InitializeMappings()
        {
            _excelColumns = new Dictionary<string, string>
            {
                {ExcelColumnName.CompanyId, "CompanyId"},
                {ExcelColumnName.AccessCode, "AccessCode"},
                {ExcelColumnName.LibraryCollectionAccessCode, "CollectionAccessCode"},
            };
        }

        /// <summary>
        /// Gets the excel maps.
        /// </summary>
        /// <param name="startCol">The start col.</param>
        /// <param name="endCol">The end col.</param>
        /// <param name="worksheet">The worksheet.</param>
        /// <param name="startRow">The start row.</param>
        /// <returns>Returns the list of excel map.</returns>
        private List<ExcelMap> GetExcelMaps(int startCol, int endCol, ExcelWorksheet worksheet, int startRow)
        {
            var mapColumn = new List<ExcelMap>();
            for (var col = startCol; col <= endCol; col++)
            {
                var cellValue = (worksheet.Cells[startRow, col].Value ?? string.Empty).ToString().Trim();
                if (!string.IsNullOrWhiteSpace(cellValue) && _excelColumns.Count > 0 && _excelColumns.ContainsKey(cellValue))
                {
                    mapColumn.Add(new ExcelMap
                    {
                        Name = cellValue,
                        MappedTo = _excelColumns[cellValue],
                        Index = col,
                    });
                }
            }
            return mapColumn;
        }

        /// <summary>
        /// Gets the library collection access information.
        /// </summary>
        /// <param name="startRow">The start row.</param>
        /// <param name="endRow">The end row.</param>
        /// <param name="columns">The columns.</param>
        /// <param name="worksheet">The worksheet.</param>
        /// <param name="libraryCollectionAccess">The library collection access.</param>
        private void GetLibraryCollectionAccessInfo(int startRow, int endRow, IReadOnlyCollection<ExcelMap> columns, ExcelWorksheet worksheet, ICollection<LibraryCollectionAccess> libraryCollectionAccess)
        {
            var props = typeof(LibraryCollectionAccess).GetProperties()
                .Select(prop =>
                {
                    return new
                    {
                        prop.Name,
                        DisplayName = _excelColumns.Where(x => x.Value == prop.Name).Select(x => x.Key).FirstOrDefault() ?? string.Empty,
                        PropertyInfo = prop,
                        prop.PropertyType,
                    };
                }).Where(prop => !string.IsNullOrWhiteSpace(prop.DisplayName)).ToList();
            for (var rowIndex = startRow + 1; rowIndex <= endRow; rowIndex++)
            {
                var collectionAccess = new LibraryCollectionAccess
                {
                    RowId = rowIndex
                };
                try
                {
                    var skipRow = false;
                    foreach (var column in columns)
                    {
                        collectionAccess.ColumnName = column.Name;
                        var value = worksheet.Cells[rowIndex, column.Index].Value;
                        var valueStr = value == null ? string.Empty : value.ToString().Trim();
                        var prop = string.IsNullOrWhiteSpace(column.MappedTo) ? null : props.First(p => p.Name.Equals(column.MappedTo, StringComparison.OrdinalIgnoreCase));
                        if (prop != null)
                        {
                            if (string.Equals(column.Name, ExcelColumnName.CompanyId, StringComparison.OrdinalIgnoreCase) && string.IsNullOrWhiteSpace(valueStr))
                            {
                                _logger.Warning(new LogData { Message = GetMandatoryMessage(rowIndex, ExcelColumnName.CompanyId, worksheet.Cells[rowIndex, column.Index].Address) });
                                skipRow = true;
                                continue;
                            }
                            if (string.Equals(column.Name, ExcelColumnName.AccessCode, StringComparison.OrdinalIgnoreCase) && string.IsNullOrWhiteSpace(valueStr))
                            {
                                _logger.Warning(new LogData { Message = GetMandatoryMessage(rowIndex, ExcelColumnName.AccessCode, worksheet.Cells[rowIndex, column.Index].Address) });
                                skipRow = true;
                                continue;
                            }
                            if (string.Equals(column.Name, ExcelColumnName.LibraryCollectionAccessCode, StringComparison.OrdinalIgnoreCase) && string.IsNullOrWhiteSpace(valueStr))
                            {
                                _logger.Warning(new LogData { Message = GetMandatoryMessage(rowIndex, ExcelColumnName.LibraryCollectionAccessCode, worksheet.Cells[rowIndex, column.Index].Address) });
                                skipRow = true;
                                continue;
                            }
                            var propertyType = prop.PropertyType;
                            var parsedValue = GetParsedValue(propertyType, valueStr);
                            prop.PropertyInfo.SetValue(collectionAccess, parsedValue);
                        }
                    }
                    if (!skipRow)
                    {
                        libraryCollectionAccess.Add(collectionAccess);
                    }
                    else
                    {
                        _skippedRows++;
                    }
                }
                catch (Exception ex)
                {
                    _logger.Error(new LogData { Message = string.Format(CultureInfo.InvariantCulture, "Error: {0} occurred at [row number: {1}] and [column: {2}].", ex.Message, rowIndex, collectionAccess.ColumnName) });
                }
            }
        }

        /// <summary>
        /// Gets the mandatory message.
        /// </summary>
        /// <param name="row">The row.</param>
        /// <param name="column">The column.</param>
        /// <param name="cellAddress">The cell address.</param>
        /// <returns>
        /// Returns mandatory missing message
        /// </returns>
        private static string GetMandatoryMessage(int row, string column, string cellAddress)
        {
            return string.Format(CultureInfo.InvariantCulture, "[Row number: {0}]: Mandatory column [{1}] value is missing at [Cell: {2}]. So, row has been skipped.", row, column, cellAddress);
        }

        /// <summary>
        /// Gets the parsed value.
        /// </summary>
        /// <param name="propertyType">Type of the property.</param>
        /// <param name="valueStr">The value string.</param>
        /// <returns>Returns the parsed value.</returns>
        private static object GetParsedValue(Type propertyType, string valueStr)
        {
            object parsedValue = null;
            if (propertyType == typeof(int?) || propertyType == typeof(int))
            {
                if (!int.TryParse(valueStr, out var val))
                {
                    val = default(int);
                }
                parsedValue = val;
            }
            else if (propertyType == typeof(string))
            {
                parsedValue = valueStr;
            }
            return parsedValue;
        }

        #endregion
    }
}