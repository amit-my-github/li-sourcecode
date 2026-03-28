using LI.Core.Common.Constants;
using LI.Core.Common.Constants.Report;
using LI.Model.BusinessModel.Reports;
using LI.Model.BusinessModel.Reports.UserSatisfactionScore;
using LI.Resources.Localization;
using OfficeOpenXml;
using System;
using System.Collections.Generic;
using System.Globalization;

namespace LI.BusinessLayer.Report.UserSatisfactionScore
{
    /// <summary>
    /// Excel generator class
    /// </summary>
    public class ExcelGenerator : BusinessBase, IExcelGenerator
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="ExcelGenerator"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        public ExcelGenerator(string subSiteCode)
        {
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the report data.
        /// </summary>
        /// <param name="userSatisfactionScoreReportRequest">The user satisfaction score report request.</param>
        /// <param name="userSatisfactionScoreData">The user satisfaction score data.</param>
        /// <returns>
        /// Returns Byte[]
        /// </returns>
        public byte[] GetReportData(UserSatisfactionScoreReportRequest userSatisfactionScoreReportRequest, UserSatisfactionScoreData userSatisfactionScoreData)
        {
            using (var package = new ExcelPackage())
            {
                SetWorkbookProperties(package, TextResourceManager.GetResource(TextResourceKeys.UserSatisfactionScoreReportTitle, UiCultureCode));
                SetExportData(userSatisfactionScoreReportRequest, userSatisfactionScoreData, 1, package, false, false);
                if (userSatisfactionScoreReportRequest != null && !string.IsNullOrWhiteSpace(userSatisfactionScoreReportRequest.ReportOption))
                {
                    if (string.Equals(userSatisfactionScoreReportRequest.ReportOption, SearchReportGroup.PreviousYear, StringComparison.OrdinalIgnoreCase))
                    {
                        SetExportData(userSatisfactionScoreReportRequest, userSatisfactionScoreData, 2, package, true, false);
                    }
                    else if (string.Equals(userSatisfactionScoreReportRequest.ReportOption, SearchReportGroup.NpsScore, StringComparison.OrdinalIgnoreCase))
                    {
                        SetExportData(userSatisfactionScoreReportRequest, userSatisfactionScoreData, 2, package, false, true);
                    }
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
        /// <param name="userSatisfactionScoreReportRequest">The user satisfaction score report request.</param>
        /// <param name="userSatisfactionScoreData">The user satisfaction score data.</param>
        /// <param name="series">The series.</param>
        /// <param name="package">The package.</param>
        /// <param name="isPreviousYearOption">Set to true, is it is previous year option.</param>
        /// <param name="isCompareWithNpsScoreOption">Set to true, if it is compare with NPS score option.</param>
        /// <returns>
        /// Returns excel data
        /// </returns>
        private void SetExportData(UserSatisfactionScoreReportRequest userSatisfactionScoreReportRequest, UserSatisfactionScoreData userSatisfactionScoreData, int series, ExcelPackage package, bool isPreviousYearOption, bool isCompareWithNpsScoreOption)
        {
            const int rowIndex = 1;
            string sheetName;
            var chartData = new List<ChartData>();
            if (isPreviousYearOption)
            {
                sheetName = TextResourceManager.GetResource(TextResourceKeys.PreviousPeriod, UiCultureCode);
                if (userSatisfactionScoreData.PreviousYearChartData != null)
                {
                    chartData.AddRange(userSatisfactionScoreData.PreviousYearChartData);
                }
            }
            else if (isCompareWithNpsScoreOption)
            {
                sheetName = TextResourceManager.GetResource(TextResourceKeys.NpsScore, UiCultureCode);
                if (userSatisfactionScoreData.NpsScoreData != null)
                {
                    chartData.AddRange(userSatisfactionScoreData.NpsScoreData);
                }
            }
            else
            {
                sheetName = TextResourceManager.GetResource(TextResourceKeys.CurrentPeriod, UiCultureCode);
                chartData.AddRange(userSatisfactionScoreData.Charts);
            }
            var worksheet = CreateSheet(package, sheetName, series);
            CreateHeader(userSatisfactionScoreReportRequest, worksheet, rowIndex);
            SetData(worksheet, rowIndex, chartData);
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
        /// Creates the header.
        /// </summary>
        /// <param name="userSatisfactionScoreReportRequest">The user satisfaction score report request.</param>
        /// <param name="worksheet">The worksheet.</param>
        /// <param name="rowIndex">Index of the row.</param>
        private void CreateHeader(UserSatisfactionScoreReportRequest userSatisfactionScoreReportRequest, ExcelWorksheet worksheet, int rowIndex)
        {
            var headerName = string.Equals(userSatisfactionScoreReportRequest.ReportPeriod, ReportPeriod.Year, StringComparison.OrdinalIgnoreCase) ? GetReportPeriod(ReportPeriod.Year) : string.Format(CultureInfo.InvariantCulture, "{0}-{1}", GetReportPeriod(ReportPeriod.Year), GetReportPeriod(userSatisfactionScoreReportRequest.ReportPeriod.ToUpper(CultureInfo.InvariantCulture)));
            GenerateHeader(worksheet, rowIndex, headerName, 1);
            GenerateHeader(worksheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.UserSatisfactionScoreReportTitle, UiCultureCode), 2);
        }

        /// <summary>
        /// Creates the data.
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
        /// Gets the report period.
        /// </summary>
        /// <param name="reportPeriod">The report period.</param>
        /// <returns>
        /// Returns the report period.
        /// </returns>
        private string GetReportPeriod(string reportPeriod)
        {
            var period = string.Empty;
            switch (reportPeriod)
            {
                case ReportPeriod.Week:
                    period = TextResourceManager.GetResource(TextResourceKeys.ReportPeriodWeek, UiCultureCode);
                    break;
                case ReportPeriod.Month:
                    period =  TextResourceManager.GetResource(TextResourceKeys.ReportPeriodMonth, UiCultureCode);
                    break;
                case ReportPeriod.Quarter:
                    period =  TextResourceManager.GetResource(TextResourceKeys.ReportPeriodQuarter, UiCultureCode);
                    break;
                case ReportPeriod.Year:
                    period =  TextResourceManager.GetResource(TextResourceKeys.ReportPeriodYear, UiCultureCode);
                    break;
            }
            return period;
        }

        #endregion
    }
}
