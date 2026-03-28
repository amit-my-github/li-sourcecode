using LI.Core.Common.Constants;
using LI.Core.Common.Constants.Report;
using LI.Model.BusinessModel.Reports;
using LI.Model.BusinessModel.Reports.CatalogUsage;
using LI.Resources.Localization;
using OfficeOpenXml;
using System;
using System.Collections.Generic;
using System.Globalization;

namespace LI.BusinessLayer.Report.CatalogUsage
{
    /// <summary>
    /// Catalog usage report excel generator class
    /// </summary>
    public class CatalogUsageReportExcelGenerator : BusinessBase, ICatalogUsageReportExcelGenerator
    {

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="CatalogUsageReportExcelGenerator"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        public CatalogUsageReportExcelGenerator(string subSiteCode)
        {
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the catalog usage report data.
        /// </summary>
        /// <param name="catalogUsageReportRequest">The catalog usage report request.</param>
        /// <param name="catalogUsageReportResponse">The catalog usage report response.</param>
        /// <param name="isTotalUsageReport">if total usage report, is set to True.</param>
        /// <returns>
        /// Returns catalog usage report data.
        /// </returns>
        public byte[] GetCatalogUsageReportData(CatalogUsageReportRequest catalogUsageReportRequest, CatalogUsageReportResponse catalogUsageReportResponse, bool isTotalUsageReport)
        {
            using (var package = new ExcelPackage())
            {
                var reportName = isTotalUsageReport ? TextResourceManager.GetResource(TextResourceKeys.TotalUsageReportTitle, UiCultureCode) : TextResourceManager.GetResource(TextResourceKeys.CatalogCheckInCheckOutReportTitle, UiCultureCode);
                SetWorkbookProperties(package, reportName);
                SetExportData(catalogUsageReportRequest, catalogUsageReportResponse, 1, package, false, isTotalUsageReport);
                if (catalogUsageReportRequest != null && !string.IsNullOrWhiteSpace(catalogUsageReportRequest.ReportOption) && string.Equals(catalogUsageReportRequest.ReportOption, SearchReportGroup.PreviousYear, StringComparison.OrdinalIgnoreCase))
                {
                    SetExportData(catalogUsageReportRequest, catalogUsageReportResponse, 2, package, true, isTotalUsageReport);
                }
                return package.GetAsByteArray();
            }
        }

        /// <summary>
        /// Sets the workbook properties.
        /// </summary>
        /// <param name="package">The package.</param>
        /// <param name="reportName">Name of the file.</param>
        private static void SetWorkbookProperties(ExcelPackage package, string reportName)
        {
            package.Workbook.Properties.Author = Export.FileAuthor;
            package.Workbook.Properties.Title = reportName;
        }

        /// <summary>
        /// Sets the export data.
        /// </summary>
        /// <param name="catalogUsageReportRequest">The catalog usage report request.</param>
        /// <param name="catalogUsageReportResponse">The catalog usage report response.</param>
        /// <param name="series">The series.</param>
        /// <param name="package">The package.</param>
        /// <param name="isPreviousYearOption">If previous year option, is set to true.</param>
        /// <param name="isTotalUsageReport">If total usage report, is set to true.</param>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        private void SetExportData(CatalogUsageReportRequest catalogUsageReportRequest, CatalogUsageReportResponse catalogUsageReportResponse, int series, ExcelPackage package, bool isPreviousYearOption, bool isTotalUsageReport)
        {
            const int rowIndex = 1;
            var sheetName = isPreviousYearOption ? TextResourceManager.GetResource(TextResourceKeys.PreviousPeriod, UiCultureCode) : TextResourceManager.GetResource(TextResourceKeys.CurrentPeriod, UiCultureCode);
            var worksheet = CreateSheet(package, sheetName, series);
            CreateHeaderForCatalogUsageReport(catalogUsageReportRequest, worksheet, rowIndex, isTotalUsageReport);
            if (catalogUsageReportRequest != null)
            {
                SetData(worksheet, rowIndex, isPreviousYearOption && catalogUsageReportResponse.PreviousYearChartData != null ? catalogUsageReportResponse.PreviousYearChartData : catalogUsageReportResponse.Charts);
            }
        }

        /// <summary>
        /// Creates the sheet.
        /// </summary>
        /// <param name="package">The package.</param>
        /// <param name="sheetName">Name of the sheet.</param>
        /// <param name="series">The series.</param>
        /// <returns>
        /// Returns Excel worksheet
        /// </returns>
        private static ExcelWorksheet CreateSheet(ExcelPackage package, string sheetName, int series)
        {
            package.Workbook.Worksheets.Add(sheetName);
            ExcelWorksheet workSheet = package.Workbook.Worksheets[series];
            workSheet.Name = sheetName;
            workSheet.Cells.Style.Font.Size = 11;
            workSheet.Cells.Style.Font.Name = "Calibri";
            return workSheet;
        }

        /// <summary>
        /// Creates the header for catalog usage report.
        /// </summary>
        /// <param name="catalogUsageReportRequest">The catalog usage report request.</param>
        /// <param name="workSheet">The work sheet.</param>
        /// <param name="rowIndex">Index of the row.</param>
        /// <param name="isTotalUsageReport">If total usage report, is set to true.</param>
        private void CreateHeaderForCatalogUsageReport(CatalogUsageReportRequest catalogUsageReportRequest, ExcelWorksheet workSheet, int rowIndex, bool isTotalUsageReport)
        {
            var columnName = isTotalUsageReport ? TextResourceManager.GetResource(TextResourceKeys.TotalUsageReportTitle, UiCultureCode) : TextResourceManager.GetResource(TextResourceKeys.CatalogCheckInCheckOutReportTitle, UiCultureCode);
            var headerName = string.Equals(catalogUsageReportRequest.ReportPeriod, ReportPeriod.Year, StringComparison.OrdinalIgnoreCase) ? GetReportPeriod(ReportPeriod.Year) : string.Format(CultureInfo.InvariantCulture, "{0}-{1}", GetReportPeriod(ReportPeriod.Year), GetReportPeriod(catalogUsageReportRequest.ReportPeriod));
            GenerateHeader(workSheet, rowIndex, headerName, 1);
            GenerateHeader(workSheet, rowIndex, columnName, 2);
        }

        /// <summary>
        /// Sets the data.
        /// </summary>
        /// <param name="workSheet">The work sheet.</param>
        /// <param name="rowIndex">Index of the row.</param>
        /// <param name="chartData">The chart data.</param>
        private static void SetData(ExcelWorksheet workSheet, int rowIndex, IEnumerable<ChartData> chartData)
        {
            rowIndex++;
            foreach (var data in chartData)
            {
                // Adding Data into rows
                var cell = workSheet.Cells[rowIndex, 1];
                cell.Value = data.Name;
                var cell2 = workSheet.Cells[rowIndex, 2];
                cell2.Value = data.Count;
                rowIndex++;
            }
        }

        /// <summary>
        /// Generates the header.
        /// </summary>
        /// <param name="workSheet">The workSheet.</param>
        /// <param name="rowIndex">Index of the row.</param>
        /// <param name="colName">Name of the col.</param>
        /// <param name="colIndex">Index of the col.</param>
        private static void GenerateHeader(ExcelWorksheet workSheet, int rowIndex, string colName, int colIndex)
        {
            var cell = workSheet.Cells[rowIndex, colIndex];
            var width = (colIndex == 5 || colIndex == 2 || colIndex == 12) ? 40 : 15;
            cell.Value = colName;
            cell.AutoFitColumns(colIndex == 7 ? 60 : width);
            cell.Style.WrapText = true;
            cell.Style.Font.Bold = true;
        }

        /// <summary>
        /// Gets the report period.
        /// </summary>
        /// <param name="reportPeriod">The report period.</param>
        /// <returns>
        /// Returns report period
        /// </returns>
        private string GetReportPeriod(string reportPeriod)
        {
            string reportPeriodText;
            reportPeriodText = string.Equals(reportPeriod, ReportPeriod.Quarter, StringComparison.OrdinalIgnoreCase)
                   ? TextResourceManager.GetResource(TextResourceKeys.ReportPeriodQuarter, UiCultureCode)
                   : TextResourceManager.GetResource(TextResourceKeys.ReportPeriodYear, UiCultureCode);
            if (string.Equals(reportPeriod, ReportPeriod.Week, StringComparison.OrdinalIgnoreCase))
            {
                reportPeriodText = TextResourceManager.GetResource(TextResourceKeys.ReportPeriodWeek, UiCultureCode);
            }
            else if (string.Equals(reportPeriod, ReportPeriod.Month, StringComparison.OrdinalIgnoreCase))
            {
                reportPeriodText = TextResourceManager.GetResource(TextResourceKeys.ReportPeriodMonth, UiCultureCode);
            }
            return reportPeriodText;
        }

        #endregion
    }
}
