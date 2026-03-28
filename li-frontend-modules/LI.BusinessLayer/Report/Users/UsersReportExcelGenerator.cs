using LI.Core.Common.Constants.Report;
using LI.Core.Extensions;
using LI.Core.Solr.Field;
using LI.Model.BusinessModel.Reports.Users;
using LI.Resources.Localization;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;

namespace LI.BusinessLayer.Report.Users
{
    /// <summary>
    /// Users report excel generator class
    /// </summary>
    public class UsersReportExcelGenerator : BusinessBase, IUsersReportExcelGenerator
    {
        #region Constructors & Finalizers        

        /// <summary>
        /// Initializes a new instance of the <see cref="UsersReportExcelGenerator"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        public UsersReportExcelGenerator(string subSiteCode)
        {
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Exports.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="exportReportData">The export report data.</param>
        /// <returns>
        /// Returns the export data.
        /// </returns>
        public byte[] Export(UsersReportRequest request, UsersReportResponse exportReportData)
        {
            if (request == null || exportReportData == null || !exportReportData.Years.HasItem())
            {
                return new byte[0];
            }
            using (var package = new ExcelPackage())
            {
                if (exportReportData.Years.HasItem())
                {
                    SetWorkbookProperties(package, TextResourceManager.GetResource(TextResourceKeys.Users, UiCultureCode));
                    SetExportWebSubSiteUsersData(request, exportReportData, 1, package, false, UiCultureCode);
                    if (!string.IsNullOrWhiteSpace(request.ReportOption) && string.Equals(request.ReportOption, SearchReportGroup.PreviousYear, StringComparison.OrdinalIgnoreCase))
                    {
                        SetExportWebSubSiteUsersData(request, exportReportData, 2, package, true, UiCultureCode);
                    }
                }
                return package.GetAsByteArray();
            }
        }

        /// <summary>
        /// Exports the user activity metrics.
        /// </summary>
        /// <param name="userActivityMetricsSummary">The user activity metrics summary.</param>
        /// <param name="userActivityMetricsDetails">The user activity metrics details.</param>
        /// <returns>
        /// Returns the user activity metrics
        /// </returns>
        public byte[] ExportUserActivityMetrics(DataSet userActivityMetricsSummary, DataSet userActivityMetricsDetails)
        {
            var data = new byte[0];
            var sheetNumber = 1;
            if (userActivityMetricsSummary.HasData() || userActivityMetricsDetails.HasData())
            {
                using (var package = new ExcelPackage())
                {
                    SetWorkbookProperties(package, TextResourceManager.GetResource(TextResourceKeys.UserActivityMetricsReportTitle, UiCultureCode));
                    if (userActivityMetricsSummary.HasData())
                    {
                        ExportUserActivityMetrics(userActivityMetricsSummary, sheetNumber, package, TextResourceManager.GetResource(TextResourceKeys.UserActivityMetricsReportSheetNameSummary, UiCultureCode), false);
                        sheetNumber += 1;
                    }
                    if (userActivityMetricsDetails.HasData())
                    {
                        ExportUserActivityMetrics(userActivityMetricsDetails, sheetNumber, package, TextResourceManager.GetResource(TextResourceKeys.UserActivityMetricsReportSheetNameDetail, UiCultureCode), true);
                    }
                    data = package.GetAsByteArray();
                }
            }
            return data;
        }

        /// <summary>
        /// Sets the workbook properties.
        /// </summary>
        /// <param name="package">The package.</param>
        /// <param name="title">The title.</param>
        private static void SetWorkbookProperties(ExcelPackage package, string title)
        {
            package.Workbook.Properties.Author = Core.Common.Constants.Export.FileAuthor;
            package.Workbook.Properties.Title = title;
        }

        /// <summary>
        /// Sets the export web sub site users data.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="exportReportData">The export report data.</param>
        /// <param name="i">The i.</param>
        /// <param name="package">The package.</param>
        /// <param name="isPreviousYearOption">if set to true it is previous year option.</param>>
        /// <param name="uiCultureCode">The UI culture code.</param>
        private static void SetExportWebSubSiteUsersData(UsersReportRequest request, UsersReportResponse exportReportData, int i, ExcelPackage package, bool isPreviousYearOption, string uiCultureCode)
        {
            ExcelWorksheet workSheet;
            const int rowIndex = 1;
            var headerName = string.Equals(request.ReportPeriod, AppUsageIndex.Year, StringComparison.OrdinalIgnoreCase) ? GetReportPeriod(AppUsageIndex.Year, uiCultureCode) : string.Format(CultureInfo.InvariantCulture, "{0}-{1}", GetReportPeriod(AppUsageIndex.Year, uiCultureCode), GetReportPeriod(request.ReportPeriod, uiCultureCode));
            var sheetName = string.Format(CultureInfo.InvariantCulture, "{0}", isPreviousYearOption ? TextResourceManager.GetResource(TextResourceKeys.PreviousPeriod, uiCultureCode) : TextResourceManager.GetResource(TextResourceKeys.CurrentPeriod, uiCultureCode));
            workSheet = CreateSheet(package, sheetName, i);
            CreateHeader(workSheet, rowIndex, headerName, exportReportData.SubSites);
            if (!isPreviousYearOption)
            {
                if (exportReportData.ChartData.Any())
                {
                    CreateData(workSheet, rowIndex, exportReportData.ChartData, exportReportData.SubSites);
                }
            }
            else
            {
                if (exportReportData.PreviousYearChartData.Any())
                {
                    CreateData(workSheet, rowIndex, exportReportData.PreviousYearChartData, exportReportData.SubSites);
                }
            }
        }

        /// <summary>
        /// Creates the data.
        /// </summary>
        /// <param name="workSheet">The work sheet.</param>
        /// <param name="rowIndex">Index of the row.</param>
        /// <param name="exportData">The export data.</param>
        /// <param name="subSites">The sub sites.</param>
        private static void CreateData(ExcelWorksheet workSheet, int rowIndex, IEnumerable<UsersReportChartData> exportData, ICollection<string> subSites)
        {
            rowIndex++;
            foreach (var export in exportData)
            {
                var cell = workSheet.Cells[rowIndex, 1];
                cell.Value = string.Format(CultureInfo.InvariantCulture, "{0}{1}{2}", export.Year, "-", export.Period);
                var j = 1;
                foreach (var item in subSites)
                {
                    j++;
                    workSheet.Cells[rowIndex, j].Value = !export.SubSiteUsers.ContainsKey(item) ? 0 : export.SubSiteUsers[item];
                }
                cell.Style.WrapText = true;
                rowIndex++;
            }
        }

        /// <summary>
        /// Creates the header.
        /// </summary>
        /// <param name="workSheet">The work sheet.</param>
        /// <param name="rowIndex">Index of the row.</param>
        /// <param name="sheetName">Name of the sheet.</param>
        /// <param name="subSites">The sub sites.</param>
        private static void CreateHeader(ExcelWorksheet workSheet, int rowIndex, string sheetName, ICollection<string> subSites)
        {
            GenerateHeader(workSheet, rowIndex, sheetName, 1, false);
            if (subSites is List<string> headerName)
            {
                for (var i = 0; i < headerName.Count; i++)
                {
                    var j = i + 2;
                    GenerateHeader(workSheet, rowIndex, headerName[i], j, false);
                }
            }
        }

        /// <summary>
        /// Generates the header.
        /// </summary>
        /// <param name="workSheet">The workSheet.</param>
        /// <param name="rowIndex">Index of the row.</param>
        /// <param name="colName">Name of the col.</param>
        /// <param name="colIndex">Index of the col.</param>
        /// <param name="wrapText">if set to true then wrap text.</param>
        private static void GenerateHeader(ExcelWorksheet workSheet, int rowIndex, string colName, int colIndex, bool wrapText)
        {
            var cell = workSheet.Cells[rowIndex, colIndex];
            cell.Value = colName;
            cell.AutoFitColumns(15);
            cell.Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
            if (wrapText)
            {
                cell.Style.VerticalAlignment = ExcelVerticalAlignment.Top;
                cell.Style.WrapText = true;
            }
            cell.Style.Font.Bold = true;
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
        /// Gets the report period.
        /// </summary>
        /// <param name="reportPeriod">The report period.</param>
        /// <param name="uiCultureCode">The UI culture code.</param>
        /// <returns>
        /// Returns the report period
        /// </returns>
        private static string GetReportPeriod(string reportPeriod, string uiCultureCode)
        {
            var reportPeriodText = TextResourceManager.GetResource(TextResourceKeys.ReportPeriodYear, uiCultureCode);
            if (string.Equals(reportPeriod, AppUsageIndex.Week, StringComparison.OrdinalIgnoreCase))
            {
                reportPeriodText = TextResourceManager.GetResource(TextResourceKeys.ReportPeriodWeek, uiCultureCode);
            }
            else if (string.Equals(reportPeriod, AppUsageIndex.Month, StringComparison.OrdinalIgnoreCase))
            {
                reportPeriodText = TextResourceManager.GetResource(TextResourceKeys.ReportPeriodMonth, uiCultureCode);
            }
            else if (string.Equals(reportPeriod, AppUsageIndex.Quarter, StringComparison.OrdinalIgnoreCase))
            {
                reportPeriodText = TextResourceManager.GetResource(TextResourceKeys.ReportPeriodQuarter, uiCultureCode);
            }
            return reportPeriodText;
        }

        /// <summary>
        /// Sets the data.
        /// </summary>
        /// <param name="worksheet">The worksheet.</param>
        /// <param name="userActivityMetrics">The user activity metrics.</param>
        /// <param name="uiCultureCode">The UI culture code.</param>
        /// <param name="perCompany">if set to true, it is per company.</param>
        private static void SetData(ExcelWorksheet worksheet, DataTable userActivityMetrics, string uiCultureCode, bool perCompany)
        {
            SetHeader(worksheet, uiCultureCode, perCompany);
            var rowIndex = 2;
            foreach (DataRow metrics in userActivityMetrics.Rows)
            {
                var columnIndex = 1;
                if (perCompany)
                {
                    var cell = worksheet.Cells[rowIndex, columnIndex++];
                    cell.Value = metrics.Field<string>("CompanyName");
                    cell.AutoFitColumns(45);
                }
                var cell1 = worksheet.Cells[rowIndex, columnIndex++];
                cell1.Value = metrics.Field<int>("TotalUsers");
                cell1.AutoFitColumns(20);
                var cell2 = worksheet.Cells[rowIndex, columnIndex++];
                cell2.Value = metrics.Field<double>("NonusersPercentage");
                cell2.AutoFitColumns(20);
                var cell3 = worksheet.Cells[rowIndex, columnIndex++];
                cell3.Value = metrics.Field<double>("NonusersBetweenSixToTwelveMonthsPercentage");
                cell3.AutoFitColumns(20);
                var cell4 = worksheet.Cells[rowIndex, columnIndex++];
                cell4.Value = metrics.Field<double>("NonusersBetweenThreeToSixMonthsPercentage");
                cell4.AutoFitColumns(20);
                var cell5 = worksheet.Cells[rowIndex, columnIndex++];
                cell5.Value = metrics.Field<double>("NonusersMoreThanTwelveMonthsPercentage");
                cell5.AutoFitColumns(20);
                var cell6 = worksheet.Cells[rowIndex, columnIndex];
                cell6.Value = metrics.Field<double>("FirstThreeMonthsUsagePercentage");
                cell6.AutoFitColumns(20);
                rowIndex++;
            }
        }

        /// <summary>
        /// Sets the header.
        /// </summary>
        /// <param name="worksheet">The worksheet.</param>
        /// <param name="uiCultureCode">The UI culture code.</param>
        /// <param name="perCompany">if set to true, it is per company.</param>
        private static void SetHeader(ExcelWorksheet worksheet, string uiCultureCode, bool perCompany)
        {
            var rowIndex = 1;
            var columnIndex = 1;
            if (perCompany)
            {
                GenerateHeader(worksheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.Customer, uiCultureCode), columnIndex++, true);
            }
            GenerateHeader(worksheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.UserActivityMetricsReportTotalUsersHeader, uiCultureCode), columnIndex++, true);
            GenerateHeader(worksheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.UserActivityMetricsReportNonusersHeader, uiCultureCode), columnIndex++, true);
            GenerateHeader(worksheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.UserActivityMetricsReportNonusersBetweenSixToTwelveMonthsHeader, uiCultureCode), columnIndex++, true);
            GenerateHeader(worksheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.UserActivityMetricsReportNonusersBetweenThreeToSixMonthsHeader, uiCultureCode), columnIndex++, true);
            GenerateHeader(worksheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.UserActivityMetricsReportNonusersMoreThanTwelveMonthsHeader, uiCultureCode), columnIndex++, true);
            GenerateHeader(worksheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.UserActivityMetricsReportFirstThreeMonthsUsageHeader, uiCultureCode), columnIndex, true);
        }

        /// <summary>
        /// Exports the user activity metrics.
        /// </summary>
        /// <param name="userActivityMetricsSummary">The user activity metrics summary.</param>
        /// <param name="sheetNumber">The sheet number.</param>
        /// <param name="package">The package.</param>
        /// <param name="sheetName">Name of the sheet.</param>
        /// <param name="perCompany">if set to true, it is per company.</param>
        private void ExportUserActivityMetrics(DataSet userActivityMetricsSummary, int sheetNumber, ExcelPackage package, string sheetName, bool perCompany)
        {
            var worksheet = CreateSheet(package, sheetName, sheetNumber);
            SetData(worksheet, userActivityMetricsSummary.Tables[0], UiCultureCode, perCompany);
        }

        #endregion
    }
}
