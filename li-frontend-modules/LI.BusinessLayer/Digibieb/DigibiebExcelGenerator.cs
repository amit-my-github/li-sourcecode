using LI.Core.Extensions;
using LI.Logging.Log4NetLogger;
using LI.Model.BusinessModel.Digibieb;
using LI.Resources.Localization;
using OfficeOpenXml;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace LI.BusinessLayer.Digibieb
{
    /// <summary>
    /// Digibieb excel generator class
    /// </summary>
    public class DigibiebExcelGenerator : BusinessBase, IDigibiebExcelGenerator
    {
        /// <summary>
        /// The excel worksheet
        /// </summary>
        private ExcelWorksheet _excelWorksheet;

        /// <summary>
        /// Gets or sets the excel data.
        /// </summary>
        /// <value>
        /// The excel data.
        /// </value>
        public ICollection<DigibiebBook> ExcelData { get; } = new List<DigibiebBook>();

        /// <summary>
        /// Gets or sets the header.
        /// </summary>
        /// <value>
        /// The header.
        /// </value>
        public IDictionary<string, string> Header { get; } = new Dictionary<string, string>();

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="DigibiebExcelGenerator" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        public DigibiebExcelGenerator(string subSiteCode)
        {
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Resets this instance.
        /// </summary>
        public void Reset()
        {
            ExcelData.Clear();
            Header.Clear();
        }

        /// <summary>
        /// Exports the books.
        /// </summary>
        /// <returns>
        /// Return byte array of books data.
        /// </returns>
        public byte[] Export()
        {
            var timer = new System.Diagnostics.Stopwatch();
            timer.Start();
            try
            {
                byte[] reportData;
                using (var package = new ExcelPackage())
                {
                    SetWorkbookProperties(package, UiCultureCode);
                    using (_excelWorksheet = CreateSheet(package, TextResourceManager.GetResource(TextResourceKeys.AdminDigibiebExportReportName, UiCultureCode)))
                    {
                        if (Header.HasItem())
                        {
                            GenerateHeader();
                        }
                        if (ExcelData.HasItem())
                        {
                            CreateData(ExcelData);
                        }
                        reportData = package.GetAsByteArray();
                    }
                }
                return reportData;
            }
            finally
            {
                timer.Stop();
                ApplicationLogManager.Logger.Info("DigibiebExporterLog - [Export-GenerateExcel]: " + timer.ElapsedMilliseconds.ToString(CultureInfo.InvariantCulture));
            }

        }

        /// <summary>
        /// Creates the sheet.
        /// </summary>
        /// <param name="package">The package.</param>
        /// <param name="sheetName">Name of the sheet.</param>
        /// <returns>
        /// Returns Excel worksheet
        /// </returns>
        private static ExcelWorksheet CreateSheet(ExcelPackage package, string sheetName)
        {
            package.Workbook.Worksheets.Add(sheetName);
            var workSheet = package.Workbook.Worksheets[1];
            workSheet.Name = sheetName;
            workSheet.Cells.Style.Font.Size = 11;
            workSheet.Cells.Style.Font.Name = "Calibri";
            return workSheet;
        }

        /// <summary>
        /// Sets the workbook properties.
        /// </summary>
        /// <param name="package">The package.</param>
        /// <param name="uiCultureCode">The UI culture code.</param>
        private static void SetWorkbookProperties(ExcelPackage package, string uiCultureCode)
        {
            package.Workbook.Properties.Author = Core.Common.Constants.Export.FileAuthor;
            package.Workbook.Properties.Title = TextResourceManager.GetResource(TextResourceKeys.AdminDigibiebExportReportName, uiCultureCode);
        }

        /// <summary>
        /// Creates the header.
        /// </summary>
        private void GenerateHeader()
        {
            var colIndex = 1;
            foreach (var headerItem in Header)
            {
                GenerateHeader(1, headerItem.Value, colIndex);
                colIndex++;
            }
        }

        /// <summary>
        /// Generates the header.
        /// </summary>
        /// <param name="rowIndex">Index of the row.</param>
        /// <param name="colName">Name of the col.</param>
        /// <param name="colIndex">Index of the col.</param>
        private void GenerateHeader(int rowIndex, string colName, int colIndex)
        {
            var cell = _excelWorksheet.Cells[rowIndex, colIndex];
            cell.Value = colName;
            cell.AutoFitColumns(colIndex == 1 ? 50 : 40);
            cell.Style.Font.Bold = true;
        }

        /// <summary>
        /// Creates the data.
        /// </summary>
        /// <param name="digibiebBooks">The user data.</param>
        private void CreateData(IEnumerable<DigibiebBook> digibiebBooks)
        {
            var rowIndex = 2;
            var colIndex = 1;
            foreach (var book in digibiebBooks)
            {
                Type bookType = book.GetType();
                foreach (var headerItem in Header)
                {
                    switch (headerItem.Key)
                    {
                        case Core.Common.Constants.SubSiteCode.LegalIntelligence:
                            _excelWorksheet.Cells[rowIndex, colIndex].Value = book.SubSites.Any(x => x.SubSiteId.Equals(1) && x.HasAccess) ? "1" : "0";
                            break;
                        case Core.Common.Constants.SubSiteCode.PublicIntelligence:
                            _excelWorksheet.Cells[rowIndex, colIndex].Value = book.SubSites.Any(x => x.SubSiteId.Equals(2) && x.HasAccess) ? "1" : "0";
                            break;
                        case Core.Common.Constants.SubSiteCode.TaxIntelligence:
                            _excelWorksheet.Cells[rowIndex, colIndex].Value = book.SubSites.Any(x => x.SubSiteId.Equals(3) && x.HasAccess) ? "1" : "0";
                            break;
                        default:
                            var objValue = bookType.GetProperty(headerItem.Key)?.GetValue(book)?.ToString();
                            if (!string.IsNullOrWhiteSpace(objValue))
                            {
                                _excelWorksheet.Cells[rowIndex, colIndex].Value = objValue;
                            }
                            break;
                    }
                    colIndex++;
                }
                rowIndex++;
                colIndex = 1;
            }
        }

        #endregion
    }
}
