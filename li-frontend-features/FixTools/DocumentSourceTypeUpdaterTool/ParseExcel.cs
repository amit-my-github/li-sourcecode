using DocumentSourceTypeUpdaterTool.Logging;
using DocumentSourceTypeUpdaterTool.Model;
using LI.Core.Extensions;
using OfficeOpenXml;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;

namespace DocumentSourceTypeUpdaterTool
{
    /// <summary>
    /// Parse excel class
    /// </summary>
    /// <seealso cref="IParseExcel" />
    public class ParseExcel: IParseExcel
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
        /// Initializes a new instance of the <see cref="ParseExcel" /> class.
        /// </summary>
        /// <param name="logger">The logger.</param>
        public ParseExcel(ILogger logger)
        {
            _logger = logger;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Processes this instance.
        /// </summary>
        /// <returns>
        /// Returns the list of source data.
        /// </returns>
        public ICollection<SourceData> Process()
        {
            var sourceData = new List<SourceData>();
            try
            {
                _logger.Info(new LogData { Message = "Parse excel process has been started." });
                sourceData = Parse(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"Empty_SourceType_Of_Sources.xlsx")).ToList();
                if (sourceData.HasItem())
                {
                    _logger.Info(new LogData { Message = string.Format(CultureInfo.InvariantCulture, "Total:[{0}/{1}] records have been processed successfully.", _totalRows - _skippedRows, _totalRows) });
                }
                _logger.Info(new LogData { Message = "Parse excel process has been completed." });
            }
            catch (Exception ex)
            {
                _logger.Error(new LogData { Message = ex.ToString() });
            }
            return sourceData;
        }

        /// <summary>
        /// Parses the specified file path.
        /// </summary>
        /// <param name="filePath">The file path.</param>
        /// <returns>Returns the list of source data.</returns>
        private ICollection<SourceData> Parse(string filePath)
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
            return new List<SourceData>();
        }

        /// <summary>
        /// Rows the scanner.
        /// </summary>
        /// <param name="worksheets">The worksheets.</param>
        /// <returns>Returns the list of source data.</returns>
        private ICollection<SourceData> RowScanner(ExcelWorksheets worksheets)
        {
            var worksheet = worksheets.FirstOrDefault();
            var sourceData = new List<SourceData>();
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
                GetSourceDataInfo(startRow, endRow, columns, worksheet, sourceData);
                if (sourceData.HasItem())
                {
                    _logger.Info(new LogData { Message = string.Format(CultureInfo.InvariantCulture, "Total:[{0}/{1}] records found for insertion.", sourceData.Count, _totalRows) });
                }
                _logger.Info(new LogData { Message = "Row scanning process has been completed." });
            }
            return sourceData;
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
        /// Initializes the mappings.
        /// </summary>
        private void InitializeMappings()
        {
            _excelColumns = new Dictionary<string, string>
            {
                {"Publisher", "Publisher"},
                {"Source", "Source"},
                {"SourceType", "SourceType"},
                {"IsbnIssn", "IsbnIssn"}
            };
        }

        /// <summary>
        /// Gets the source data information.
        /// </summary>
        /// <param name="startRow">The start row.</param>
        /// <param name="endRow">The end row.</param>
        /// <param name="columns">The columns.</param>
        /// <param name="worksheet">The worksheet.</param>
        /// <param name="sourceData">The source data.</param>
        private void GetSourceDataInfo(int startRow, int endRow, IReadOnlyCollection<ExcelMap> columns, ExcelWorksheet worksheet, ICollection<SourceData> sourceData)
        {
            var columnName = string.Empty;
            var props = typeof(SourceData).GetProperties()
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
                var sourceDetail = new SourceData();
                try
                {
                    var skipRow = false;
                    foreach (var column in columns)
                    {
                        columnName = column.Name;
                        var value = worksheet.Cells[rowIndex, column.Index].Value;
                        var valueStr = value == null ? string.Empty : value.ToString().Trim();
                        var prop = string.IsNullOrWhiteSpace(column.MappedTo) ? null : props.First(p => p.Name.Equals(column.MappedTo, StringComparison.OrdinalIgnoreCase));
                        if (prop != null)
                        {
                            if (string.Equals(column.Name, "Publisher", StringComparison.OrdinalIgnoreCase) && string.IsNullOrWhiteSpace(valueStr))
                            {
                                _logger.Warning(new LogData { Message = GetMandatoryMessage(rowIndex, "Publisher", worksheet.Cells[rowIndex, column.Index].Address) });
                                skipRow = true;
                                continue;
                            }
                            if (string.Equals(column.Name, "Source", StringComparison.OrdinalIgnoreCase) && string.IsNullOrWhiteSpace(valueStr))
                            {
                                _logger.Warning(new LogData { Message = GetMandatoryMessage(rowIndex, "Source", worksheet.Cells[rowIndex, column.Index].Address) });
                                skipRow = true;
                                continue;
                            }
                            if (string.Equals(column.Name, "SourceType", StringComparison.OrdinalIgnoreCase) && string.IsNullOrWhiteSpace(valueStr))
                            {
                                _logger.Warning(new LogData { Message = GetMandatoryMessage(rowIndex, "SourceType", worksheet.Cells[rowIndex, column.Index].Address) });
                                skipRow = true;
                                continue;
                            }
                            var propertyType = prop.PropertyType;
                            var parsedValue = GetParsedValue(propertyType, valueStr);
                            prop.PropertyInfo.SetValue(sourceDetail, parsedValue);
                        }
                    }
                    if (!skipRow)
                    {
                        sourceData.Add(sourceDetail);
                    }
                    else
                    {
                        _skippedRows++;
                    }
                }
                catch (Exception ex)
                {
                    _logger.Error(new LogData { Message = string.Format(CultureInfo.InvariantCulture, "Error: {0} occurred at [row number: {1}] and [column: {2}].", ex.Message, rowIndex, columnName) });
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
