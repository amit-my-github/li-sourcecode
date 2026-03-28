using LI.Core.Common.Constants.Report;
using LI.Core.Extensions;
using LI.Model.BusinessModel.Reports.AutoComplete;
using LI.Resources.Localization;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using System;
using System.Collections.Generic;
using System.Globalization;

namespace LI.BusinessLayer.Report.AutoComplete
{
    /// <summary>
    /// Excel generator class
    /// </summary>
    public class ExcelGenerator : BusinessBase, IExcelGenerator
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="ExcelGenerator" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        public ExcelGenerator(string subSiteCode)
        {
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Exports the specified request.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="exportReportData">The export report data.</param>
        /// <param name="reportType">Type of the report.</param>
        /// <returns>
        /// Returns the export data.
        /// </returns>
        public byte[] Export(AutoCompleteReportRequest request, AutoCompleteReportData exportReportData, string reportType)
        {
            if (request == null || exportReportData == null || !exportReportData.Years.HasItem())
            {
                return new byte[0];
            }
            using (var package = new ExcelPackage())
            {
                if (exportReportData.Years.HasItem())
                {
                    SetWorkbookProperties(package, GetFileName(reportType));
                    CreateSheet(package, TextResourceManager.GetResource(TextResourceKeys.CurrentPeriod, UiCultureCode), 1);
                    var reportPeriod = TextResourceManager.GetResource(request.ReportPeriod == Core.Solr.Field.AppUsageIndex.Month ? TextResourceKeys.ReportPeriodMonth : TextResourceKeys.ReportPeriodWeek, UiCultureCode);
                    CreateHeader(package, 1, reportPeriod, reportType);
                    if (exportReportData.ChartData.HasItem())
                    {
                        if (string.Equals(reportType, AutoCompleteReportType.TotalKeystrokesSaved))
                        {
                            SetTotalKeystrokesSavedData(package, 1, exportReportData.ChartData, 1);
                        }
                        else
                        {
                            CreateData(package, 1, exportReportData.ChartData, 1, reportType);
                        }
                    }
                    if (exportReportData.PreviousYearChartData.HasItem())
                    {
                        CreateSheet(package, TextResourceManager.GetResource(TextResourceKeys.PreviousPeriod, UiCultureCode), 2);
                        CreateHeader(package, 2, reportPeriod, reportType);
                        if (exportReportData.ChartData.HasItem())
                        {
                            if (string.Equals(reportType, AutoCompleteReportType.TotalKeystrokesSaved))
                            {
                                SetTotalKeystrokesSavedData(package, 1, exportReportData.PreviousYearChartData, 2);
                            }
                            else
                            {
                                CreateData(package, 1, exportReportData.PreviousYearChartData, 2, reportType);
                            }
                        }
                    }
                }
                return package.GetAsByteArray();
            }
        }

        private static void SetWorkbookProperties(ExcelPackage package, string fileName)
        {
            package.Workbook.Properties.Author = Core.Common.Constants.Export.FileAuthor;
            package.Workbook.Properties.Title = fileName;
        }

        /// <summary>
        /// Creates the sheet.
        /// </summary>
        /// <param name="package">The package.</param>
        /// <param name="sheetName">Name of the sheet.</param>
        /// <param name="sheet">The work sheet.</param>
        private static void CreateSheet(ExcelPackage package, string sheetName, int sheet)
        {
            package.Workbook.Worksheets.Add(sheetName);
            var workSheet = package.Workbook.Worksheets[sheet];
            workSheet.Name = sheetName;
            workSheet.Cells.Style.Font.Size = 11;
            workSheet.Cells.Style.Font.Name = "Calibri";
        }

        /// <summary>
        /// Creates the header.
        /// </summary>
        /// <param name="package">The package.</param>
        /// <param name="workSheet">The workSheet.</param>
        /// <param name="reportPeriod">The report period.</param>
        /// <param name="reportType">Type of the report.</param>
        private void CreateHeader(ExcelPackage package, int workSheet, string reportPeriod, string reportType)
        {
            var columnIndex = 1;
            GenerateHeader(package, string.Format(CultureInfo.InvariantCulture, "{0}{1}{2}", TextResourceManager.GetResource(TextResourceKeys.ReportPeriodYear, UiCultureCode), "-", reportPeriod), columnIndex++, workSheet);
            if (reportType != AutoCompleteReportType.TotalKeystrokesSaved)
            {
                GenerateHeader(package, GetReportType(reportType), columnIndex++, workSheet);
            }
            GenerateHeader(package, GetHeaderText(reportType), columnIndex, workSheet);
        }

        /// <summary>
        /// Generates the header.
        /// </summary>
        /// <param name="package">The package.</param>
        /// <param name="colName">Name of the col.</param>
        /// <param name="colIndex">Index of the col.</param>
        /// <param name="workSheet">The workSheet.</param>
        private static void GenerateHeader(ExcelPackage package, string colName, int colIndex, int workSheet)
        {
            const int rowIndex = 1;
            var cell = package.Workbook.Worksheets[workSheet].Cells[rowIndex, colIndex];
            cell.Value = colName;
            cell.AutoFitColumns(25);
            cell.Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
            cell.Style.Font.Bold = true;
        }

        /// <summary>
        /// Creates the data.
        /// </summary>
        /// <param name="package">The package.</param>
        /// <param name="rowIndex">Index of the row.</param>
        /// <param name="exportData">The export data.</param>
        /// <param name="sheet">The sheet.</param>
        /// <param name="reportType">Type of the report.</param>
        private static void CreateData(ExcelPackage package, int rowIndex, ICollection<TotalClicksReportData> exportData, int sheet, string reportType)
        {
            rowIndex++;
            foreach (var item in exportData)
            {
                var workSheet = package.Workbook.Worksheets[sheet];
                var cell = workSheet.Cells[rowIndex, 1];
                var cell2 = workSheet.Cells[rowIndex, 2];
                var cell3 = workSheet.Cells[rowIndex, 3];
                cell.Value = string.Format(CultureInfo.InvariantCulture, "{0}{1}{2}", item.Year, "-", item.Period);
                if (string.Equals(AutoCompleteReportType.PositionClickedHistogram, reportType))
                {
                    cell2.Value = Convert.ToInt32(item.Name, CultureInfo.InvariantCulture);
                }
                else
                {
                    cell2.Value = item.Name;
                }
                cell3.Value = item.TotalCount;
                cell.Style.WrapText = true;
                cell2.Style.WrapText = true;
                cell3.Style.WrapText = true;
                rowIndex++;
            }
        }

        /// <summary>
        /// Gets the name of the file.
        /// </summary>
        /// <param name="reportType">Type of the report.</param>
        /// <returns>Returns file name.</returns>
        private string GetFileName(string reportType)
        {
            var fileName = string.Empty;
            switch (reportType)
            {
                case AutoCompleteReportType.TotalClicks:
                    fileName = TextResourceManager.GetResource(TextResourceKeys.AutoCompleteReportTotalClicksFilterHeaderText, UiCultureCode);
                    break;
                case AutoCompleteReportType.PositionClickedHistogram:
                    fileName = TextResourceManager.GetResource(TextResourceKeys.AutoCompleteReportPositionClickedHistogramFilterHeaderText, UiCultureCode);
                    break;
                case AutoCompleteReportType.TotalKeystrokesSaved:
                    fileName = TextResourceManager.GetResource(TextResourceKeys.AutoCompleteReportTotalKeystrokesSavedTitle, UiCultureCode);
                    break;
                case AutoCompleteReportType.UniqueUsers:
                    fileName = TextResourceManager.GetResource(TextResourceKeys.UniqueUsersReportChartHeaderText, UiCultureCode);
                    break;
            }
            return fileName;
        }

        /// <summary>
        /// Gets the type of the report.
        /// </summary>
        /// <param name="reportType">Type of the report.</param>
        /// <returns>Returns type of the report.</returns>
        private string GetReportType(string reportType)
        {
            return string.Equals(reportType, AutoCompleteReportType.TotalClicks) || string.Equals(reportType, AutoCompleteReportType.UniqueUsers)
                ? TextResourceManager.GetResource(TextResourceKeys.Category, UiCultureCode)
                : TextResourceManager.GetResource(TextResourceKeys.PositionClicked, UiCultureCode);
        }

        /// <summary>
        /// Gets the header text.
        /// </summary>
        /// <param name="reportType">Type of the report.</param>
        /// <returns>
        /// Returns header text.
        /// </returns>
        private string GetHeaderText(string reportType)
        {
            var headerText = string.Empty;
            switch (reportType)
            {
                case AutoCompleteReportType.TotalClicks:
                    headerText = TextResourceManager.GetResource(TextResourceKeys.AutoCompleteReportTotalClicksFilterHeaderText, UiCultureCode);
                    break;
                case AutoCompleteReportType.PositionClickedHistogram:
                    headerText = TextResourceManager.GetResource(TextResourceKeys.AutoCompleteReportPositionClickedHistogramFilterHeaderText, UiCultureCode);
                    break;
                case AutoCompleteReportType.TotalKeystrokesSaved:
                    headerText = TextResourceManager.GetResource(TextResourceKeys.AutoCompleteReportTotalKeystrokesSavedTitle, UiCultureCode);
                    break;
                case AutoCompleteReportType.UniqueUsers:
                    headerText = TextResourceManager.GetResource(TextResourceKeys.UniqueUsersReportChartHeaderText, UiCultureCode);
                    break;
            }
            return headerText;
        }

        /// <summary>
        /// Creates the data for keystroke saved report.
        /// </summary>
        /// <param name="package">The package.</param>
        /// <param name="rowIndex">Index of the row.</param>
        /// <param name="exportData">The export data.</param>
        /// <param name="sheet">The sheet.</param>
        private static void SetTotalKeystrokesSavedData(ExcelPackage package, int rowIndex, ICollection<TotalClicksReportData> exportData, int sheet)
        {
            rowIndex++;
            foreach (var item in exportData)
            {
                var workSheet = package.Workbook.Worksheets[sheet];
                var cell = workSheet.Cells[rowIndex, 1];
                var cell2 = workSheet.Cells[rowIndex, 2];
                cell.Value = item.Name;
                cell2.Value = item.TotalKeystrokesSavedCount;
                cell.Style.WrapText = true;
                cell2.Style.WrapText = true;
                rowIndex++;
            }
        }

        #endregion
    }
}
