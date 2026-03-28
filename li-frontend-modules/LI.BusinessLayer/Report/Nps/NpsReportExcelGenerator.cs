using LI.Core.Common.Constants;
using LI.Core.Common.Constants.FeedbackCampaign;
using LI.Core.Common.Constants.Report;
using LI.Core.Extensions;
using LI.Model.BusinessModel.Reports.Nps;
using LI.Resources.Localization;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace LI.BusinessLayer.Report.Nps
{
    /// <summary>
    /// NPS report excel generator class
    /// </summary>
    public class NpsReportExcelGenerator : BusinessBase, INpsReportExcelGenerator
    {
        #region Constructors & Finalizers        

        /// <summary>
        /// Initializes a new instance of the <see cref="NpsReportExcelGenerator"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        public NpsReportExcelGenerator(string subSiteCode)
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
        public byte[] Export(NpsReportRequest request, NpsReportResponse exportReportData)
        {
            if (request == null || exportReportData == null || !exportReportData.Years.HasItem())
            {
                return new byte[0];
            }
            using (var package = new ExcelPackage())
            {
                if (exportReportData.Years.HasItem())
                {
                    SetWorkbookProperties(package, TextResourceManager.GetResource(TextResourceKeys.NpsScore, UiCultureCode));
                    SetExportWebSubSiteNpsData(request, exportReportData, 1, package, false, UiCultureCode);
                    if (string.Equals(request.ReportOption, SearchReportGroup.PreviousYear, StringComparison.OrdinalIgnoreCase))
                    {
                        SetExportWebSubSiteNpsData(request, exportReportData, 2, package, true, UiCultureCode);
                    }
                }
                return package.GetAsByteArray();
            }
        }

        /// <summary>
        /// Exports the monthly data.
        /// </summary>
        /// <param name="npsMonthlyDataList">The NPS monthly data list.</param>
        /// <returns>
        /// Returns the export data of monthly data
        /// </returns>
        public byte[] ExportMonthlyData(ICollection<NpsMonthlyReportData> npsMonthlyDataList)
        {
            if (npsMonthlyDataList == null || npsMonthlyDataList.Count <= 0)
            {
                return new byte[0];
            }
            using (var package = new ExcelPackage())
            {
                SetWorkbookProperties(package, TextResourceManager.GetResource(TextResourceKeys.NpsMonthlyData, UiCultureCode));
                var workSheet = CreateSheet(package, TextResourceManager.GetResource(TextResourceKeys.NpsMonthlyData, UiCultureCode), 1);
                const int rowIndex = 1;
                CreateHeaderForNpsMonthlyDataReport(workSheet, rowIndex, UiCultureCode);
                CreateDataForNpsMonthlyDataReport(workSheet, rowIndex, npsMonthlyDataList);
                return package.GetAsByteArray();
            }
        }

        /// <summary>
        /// Exports the NPS responses data.
        /// </summary>
        /// <param name="exportReportData">The export report data.</param>
        /// <returns>
        /// Returns the export data of NPS responses.
        /// </returns>
        public byte[] ExportNpsResponsesData(NpsReportResponse exportReportData)
        {
            if (exportReportData == null || !exportReportData.NpsResponseDetails.HasItem())
            {
                return new byte[0];
            }
            using (var package = new ExcelPackage())
            {
                SetWorkbookProperties(package, TextResourceManager.GetResource(TextResourceKeys.NpsResponses, UiCultureCode));
                var workSheet = CreateSheet(package, TextResourceManager.GetResource(TextResourceKeys.NpsResponses, UiCultureCode), 1);
                const int rowIndex = 1;
                CreateHeaderForNpsResponsesDataReport(workSheet, rowIndex, UiCultureCode);
                CreateDataForNpsResponsesDataReport(workSheet, rowIndex, exportReportData);
                return package.GetAsByteArray();
            }
        }

        /// <summary>
        /// Exports the driver data.
        /// </summary>
        /// <param name="exportReportData">The export report data.</param>
        /// <returns>
        /// Returns driver export data
        /// </returns>
        public byte[] ExportDriversData(NpsDriverExportReportResponse exportReportData)
        {
            if (exportReportData == null)
            {
                return new byte[0];
            }
            using (var package = new ExcelPackage())
            {
                if (exportReportData.NpsDriverExportData.HasItem())
                {
                    SetWorkbookProperties(package, TextResourceManager.GetResource(TextResourceKeys.NpsDriverText, UiCultureCode));
                    var seriesNumber = 1;
                    seriesNumber = GetFirstUsageTypeData(exportReportData, package, seriesNumber, UiCultureCode);
                    seriesNumber = GetIntermediateUsageTypeData(exportReportData, package, seriesNumber, UiCultureCode);
                    GetMatureUsageTypeData(exportReportData, package, seriesNumber, UiCultureCode);
                }
                return package.GetAsByteArray();
            }
        }

        /// <summary>
        /// Exports the usage type data.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="exportReportData">The export report data.</param>
        /// <returns>
        /// Returns the export data of usage types.
        /// </returns>
        public byte[] ExportUsageTypeData(NpsReportRequest request, NpsUsageTypeReportResponse exportReportData)
        {
            if (request == null || exportReportData == null || !exportReportData.Years.HasItem())
            {
                return new byte[0];
            }
            using (var package = new ExcelPackage())
            {
                if (exportReportData.Years.HasItem())
                {
                    SetWorkbookProperties(package, TextResourceManager.GetResource(TextResourceKeys.NpsUsageTypeReportHeader, UiCultureCode));
                    SetDataForNpsUsageTypes(request, exportReportData, 1, package, false, UiCultureCode);
                    if (string.Equals(request.ReportOption, SearchReportGroup.PreviousYear, StringComparison.OrdinalIgnoreCase))
                    {
                        SetDataForNpsUsageTypes(request, exportReportData, 2, package, true, UiCultureCode);
                    }
                }
                return package.GetAsByteArray();
            }
        }

        /// <summary>
        /// Creates the header for NPS responses data report.
        /// </summary>
        /// <param name="workSheet">The work sheet.</param>
        /// <param name="rowIndex">Index of the row.</param>
        /// <param name="uiCultureCode">The UI culture code.</param>
        private static void CreateHeaderForNpsResponsesDataReport(ExcelWorksheet workSheet, int rowIndex, string uiCultureCode)
        {
            GenerateHeaderForNpsResponses(workSheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.Date, uiCultureCode), 1);
            GenerateHeaderForNpsResponses(workSheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.CompanyName, uiCultureCode), 2);
            GenerateHeaderForNpsResponses(workSheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.User, uiCultureCode), 3);
            GenerateHeaderForNpsResponses(workSheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.NpsScore, uiCultureCode), 4);
            GenerateHeaderForNpsResponses(workSheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.Comments, uiCultureCode), 5);
            GenerateHeaderForNpsResponses(workSheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.NpsDriverReportHeader, uiCultureCode), 6);
            GenerateHeaderForNpsResponses(workSheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.Contact, uiCultureCode), 7);
            GenerateHeaderForNpsResponses(workSheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.Remarks, uiCultureCode), 8);
            GenerateHeaderForNpsResponses(workSheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.NpsUsageType, uiCultureCode), 9);
            GenerateHeaderForNpsResponses(workSheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.NpsUserTypeExportReportHeader, uiCultureCode), 10);
        }

        /// <summary>
        /// Generates the header for NPS responses.
        /// </summary>
        /// <param name="workSheet">The work sheet.</param>
        /// <param name="rowIndex">Index of the row.</param>
        /// <param name="colName">Name of the col.</param>
        /// <param name="colIndex">Index of the col.</param>
        private static void GenerateHeaderForNpsResponses(ExcelWorksheet workSheet, int rowIndex, string colName, int colIndex)
        {
            var cell = workSheet.Cells[rowIndex, colIndex];
            var width = colIndex == 6 ? 60 : 15;
            cell.Value = colName;
            cell.AutoFitColumns(width);
            cell.Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
            cell.Style.Font.Bold = true;
        }

        /// <summary>
        /// Creates the data for NPS responses data report.
        /// </summary>
        /// <param name="workSheet">The work sheet.</param>
        /// <param name="rowIndex">Index of the row.</param>
        /// <param name="exportReportData">The export report data.</param>
        private static void CreateDataForNpsResponsesDataReport(ExcelWorksheet workSheet, int rowIndex, NpsReportResponse exportReportData)
        {
            rowIndex++;
            foreach (var export in exportReportData.NpsResponseDetails)
            {
                workSheet.Cells[rowIndex, 1].Value = export.CampaignDate;
                workSheet.Cells[rowIndex, 2].Value = export.CompanyName;
                workSheet.Cells[rowIndex, 3].Value = export.UserName;
                var cell = workSheet.Cells[rowIndex, 4];
                cell.Value = export.Score;
                cell.Style.WrapText = true;
                cell.Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                workSheet.Cells[rowIndex, 5].Value = export.Comment;
                var cell1 = workSheet.Cells[rowIndex, 6];
                cell1.Value = export.SurveyDrivers;
                cell1.Style.WrapText = true;
                workSheet.Cells[rowIndex, 7].Value = export.Contact;
                workSheet.Cells[rowIndex, 8].Value = export.Remarks;
                workSheet.Cells[rowIndex, 9].Value = export.UsageType;
                workSheet.Cells[rowIndex, 10].Value = export.UserType;
                rowIndex++;
            }
        }

        /// <summary>
        /// Sets the workbook properties.
        /// </summary>
        /// <param name="package">The package.</param>
        /// <param name="reportName">Name of the report.</param>
        private static void SetWorkbookProperties(ExcelPackage package, string reportName)
        {
            package.Workbook.Properties.Author = Core.Common.Constants.Export.FileAuthor;
            package.Workbook.Properties.Title = reportName;
        }

        /// <summary>
        /// Sets the export web sub site Nps data.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="exportReportData">The export report data.</param>
        /// <param name="i">The i.</param>
        /// <param name="package">The package.</param>
        /// <param name="isPreviousYearOption">if set to true it is previous year option.</param>>
        /// <param name="uiCultureCode">The UI culture code.</param>
        private static void SetExportWebSubSiteNpsData(NpsReportRequest request, NpsReportResponse exportReportData, int i, ExcelPackage package, bool isPreviousYearOption, string uiCultureCode)
        {
            ExcelWorksheet workSheet;
            const int rowIndex = 1;
            var sheetName = string.Format(CultureInfo.InvariantCulture, "{0}", isPreviousYearOption ? TextResourceManager.GetResource(TextResourceKeys.PreviousPeriod, uiCultureCode) : TextResourceManager.GetResource(TextResourceKeys.CurrentPeriod, uiCultureCode));
            workSheet = CreateSheet(package, sheetName, i);
            CreateHeader(workSheet, rowIndex, request.ReportPeriod, uiCultureCode);
            if (!isPreviousYearOption)
            {
                if (exportReportData.NpsScore.Any())
                {
                    CreateData(workSheet, rowIndex, exportReportData.NpsScore);
                }
            }
            else
            {
                if (exportReportData.PreviousYearNpsScore.Any())
                {
                    CreateData(workSheet, rowIndex, exportReportData.PreviousYearNpsScore);
                }
            }
        }

        /// <summary>
        /// Creates the data.
        /// </summary>
        /// <param name="workSheet">The work sheet.</param>
        /// <param name="rowIndex">Index of the row.</param>
        /// <param name="exportDatas">The export datas.</param>
        private static void CreateData(ExcelWorksheet workSheet, int rowIndex, IEnumerable<NpsReportChartData> exportDatas)
        {
            rowIndex++;
            foreach (var export in exportDatas)
            {
                var cell = workSheet.Cells[rowIndex, 1];
                cell.Value = export.Year;
                workSheet.Cells[rowIndex, 2].Value = export.Score;
                cell.Style.WrapText = true;
                rowIndex++;
            }
        }

        /// <summary>
        /// Creates the header.
        /// </summary>
        /// <param name="workSheet">The work sheet.</param>
        /// <param name="rowIndex">Index of the row.</param>
        /// <param name="reportPeriod">The report period.</param>
        /// <param name="uiCultureCode">The UI culture code.</param>
        private static void CreateHeader(ExcelWorksheet workSheet, int rowIndex, string reportPeriod, string uiCultureCode)
        {
            var headerName = string.Equals(reportPeriod, ReportPeriod.Year, StringComparison.Ordinal) ? GetReportPeriod(ReportPeriod.Year, uiCultureCode) : string.Format(CultureInfo.InvariantCulture, "{0}-{1}", GetReportPeriod(ReportPeriod.Year, uiCultureCode), GetReportPeriod(reportPeriod, uiCultureCode));
            GenerateHeader(workSheet, rowIndex, headerName, 1);
            GenerateHeader(workSheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.NpsScore, uiCultureCode), 2);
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
            cell.Value = colName;
            cell.AutoFitColumns(15);
            cell.Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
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
            var period = TextResourceManager.GetResource(TextResourceKeys.ReportPeriodYear, uiCultureCode);
            if (string.Equals(reportPeriod, ReportPeriod.Quarter, StringComparison.Ordinal))
            {
                period = TextResourceManager.GetResource(TextResourceKeys.ReportPeriodQuarter, uiCultureCode);
            }
            else if (string.Equals(reportPeriod, ReportPeriod.Week, StringComparison.Ordinal))
            {
                period = TextResourceManager.GetResource(TextResourceKeys.ReportPeriodWeek, uiCultureCode);
            }
            else if (string.Equals(reportPeriod, ReportPeriod.Month, StringComparison.Ordinal))
            {
                period = TextResourceManager.GetResource(TextResourceKeys.ReportPeriodMonth, uiCultureCode);
            }
            return period;
        }

        /// <summary>
        /// Creates the header for NPS monthly data report.
        /// </summary>
        /// <param name="workSheet">The work sheet.</param>
        /// <param name="rowIndex">Index of the row.</param>
        /// <param name="uiCultureCode">The UI culture code.</param>
        private static void CreateHeaderForNpsMonthlyDataReport(ExcelWorksheet workSheet, int rowIndex, string uiCultureCode)
        {
            GenerateHeader(workSheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.NpsMonthlyDataReportTableHeaderMonth, uiCultureCode), 1);
            GenerateHeader(workSheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.NpsMonthlyDataReportTableHeaderNps, uiCultureCode), 2);
            GenerateHeader(workSheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.NpsMonthlyDataReportTableHeaderImpressions, uiCultureCode), 3);
            GenerateHeader(workSheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.NpsMonthlyDataReportTableHeaderResponses, uiCultureCode), 4);
            GenerateHeader(workSheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.NpsMonthlyDataReportTableHeaderPromoters, uiCultureCode), 5);
            GenerateHeader(workSheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.NpsMonthlyDataReportTableHeaderPassives, uiCultureCode), 6);
            GenerateHeader(workSheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.NpsMonthlyDataReportTableHeaderDetractors, uiCultureCode), 7);
            GenerateHeader(workSheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.NpsMonthlyDataReportTableHeaderFirstUsers, uiCultureCode), 8);
            GenerateHeader(workSheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.NpsMonthlyDataReportTableHeaderIntermediateUsers, uiCultureCode), 9);
            GenerateHeader(workSheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.NpsMonthlyDataReportTableHeaderMaturedUsers, uiCultureCode), 10);
        }

        /// <summary>
        /// Creates the data for NPS monthly data report.
        /// </summary>
        /// <param name="workSheet">The work sheet.</param>
        /// <param name="rowIndex">Index of the row.</param>
        /// <param name="npsMonthlyDataList">The NPS monthly data list.</param>
        private static void CreateDataForNpsMonthlyDataReport(ExcelWorksheet workSheet, int rowIndex, ICollection<NpsMonthlyReportData> npsMonthlyDataList)
        {
            rowIndex++;
            foreach (var npsMonthlyData in npsMonthlyDataList)
            {
                // Adding Data into rows
                var cell1 = workSheet.Cells[rowIndex, 1];
                var cell2 = workSheet.Cells[rowIndex, 2];
                var cell3 = workSheet.Cells[rowIndex, 3];
                var cell4 = workSheet.Cells[rowIndex, 4];
                var cell5 = workSheet.Cells[rowIndex, 5];
                var cell6 = workSheet.Cells[rowIndex, 6];
                var cell7 = workSheet.Cells[rowIndex, 7];
                var cell8 = workSheet.Cells[rowIndex, 8];
                var cell9 = workSheet.Cells[rowIndex, 9];
                var cell10 = workSheet.Cells[rowIndex, 10];

                cell1.Value = npsMonthlyData.Month;
                cell2.Value = npsMonthlyData.Score;
                cell3.Value = npsMonthlyData.Impressions;
                cell4.Value = npsMonthlyData.Responses;
                cell5.Value = npsMonthlyData.Promoters;
                cell6.Value = npsMonthlyData.Passives;
                cell7.Value = npsMonthlyData.Detractors;
                cell8.Value = npsMonthlyData.FirstUsers;
                cell9.Value = npsMonthlyData.IntermediateUsers;
                cell10.Value = npsMonthlyData.MatureUsers;

                cell2.Style.HorizontalAlignment = ExcelHorizontalAlignment.Right;
                cell3.Style.HorizontalAlignment = ExcelHorizontalAlignment.Right;
                cell4.Style.HorizontalAlignment = ExcelHorizontalAlignment.Right;
                cell5.Style.HorizontalAlignment = ExcelHorizontalAlignment.Right;
                cell6.Style.HorizontalAlignment = ExcelHorizontalAlignment.Right;
                cell7.Style.HorizontalAlignment = ExcelHorizontalAlignment.Right;
                cell8.Style.HorizontalAlignment = ExcelHorizontalAlignment.Right;
                cell9.Style.HorizontalAlignment = ExcelHorizontalAlignment.Right;
                cell10.Style.HorizontalAlignment = ExcelHorizontalAlignment.Right;

                rowIndex++;
            }
        }

        /// <summary>
        /// Sets the export data for NPS drivers.
        /// </summary>
        /// <param name="exportReportData">The export report data.</param>
        /// <param name="package">The package.</param>
        /// <param name="uiCultureCode">The UI culture code.</param>
        /// <param name="workSheetName">Name of the work sheet.</param>
        /// <param name="series">The series.</param>
        /// <param name="drivers">The drivers.</param>
        private static void SetDataForNpsDrivers(ICollection<NpsReportChartData> exportReportData, ExcelPackage package, string uiCultureCode, string workSheetName, int series, ICollection<string> drivers)
        {
            ExcelWorksheet workSheet;
            const int rowIndex = 1;
            workSheet = CreateSheet(package, workSheetName, series);
            SetHeaderForNpsDriversReport(workSheet, rowIndex, uiCultureCode);
            SetDataForNpsDriversReport(workSheet, rowIndex, exportReportData, drivers, uiCultureCode);
        }

        /// <summary>
        /// Creates the header for NPS driver report.
        /// </summary>
        /// <param name="workSheet">The work sheet.</param>
        /// <param name="rowIndex">Index of the row.</param>
        /// <param name="uiCultureCode">The UI culture code.</param>
        private static void SetHeaderForNpsDriversReport(ExcelWorksheet workSheet, int rowIndex, string uiCultureCode)
        {
            GenerateHeaderForDriverReport(workSheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.NpsDriverText, uiCultureCode), 1);
            GenerateHeaderForDriverReport(workSheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.Count, uiCultureCode), 2);
        }

        /// <summary>
        /// Creates the data for NPS driver report.
        /// </summary>
        /// <param name="workSheet">The work sheet.</param>
        /// <param name="rowIndex">Index of the row.</param>
        /// <param name="exportData">The export data.</param>
        /// <param name="drivers">The drivers.</param>
        /// <param name="uiCultureCode">The UI culture code.</param>
        private static void SetDataForNpsDriversReport(ExcelWorksheet workSheet, int rowIndex, ICollection<NpsReportChartData> exportData, ICollection<string> drivers, string uiCultureCode)
        {
            rowIndex++;
            foreach (var driver in drivers)
            {
                var cell = workSheet.Cells[rowIndex, 1];
                cell.Value = ReportUtility.GetNpsDriverName(driver, uiCultureCode);
                workSheet.Cells[rowIndex, 2].Value = exportData.FirstOrDefault(x => string.Equals(x.DriverCode, driver, StringComparison.OrdinalIgnoreCase))?.Count ?? 0;
                cell.Style.WrapText = true;
                rowIndex++;
            }
        }

        /// <summary>
        /// Generates the header for driver report.
        /// </summary>
        /// <param name="workSheet">The work sheet.</param>
        /// <param name="rowIndex">Index of the row.</param>
        /// <param name="colName">Name of the col.</param>
        /// <param name="colIndex">Index of the col.</param>
        private static void GenerateHeaderForDriverReport(ExcelWorksheet workSheet, int rowIndex, string colName, int colIndex)
        {
            var cell = workSheet.Cells[rowIndex, colIndex];
            var width = (colIndex == 1) ? 80 : 7;
            cell.Value = colName;
            cell.AutoFitColumns(width);
            cell.Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
            cell.Style.Font.Bold = true;
        }

        /// <summary>
        /// Sets the data for NPS usage types.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="exportReportData">The export report data.</param>
        /// <param name="i">The i.</param>
        /// <param name="package">The package.</param>
        /// <param name="isPreviousYearOption">if set to true if is previous year option enable </param>
        /// <param name="uiCultureCode">The UI culture code.</param>
        private static void SetDataForNpsUsageTypes(NpsReportRequest request, NpsUsageTypeReportResponse exportReportData, int i, ExcelPackage package, bool isPreviousYearOption, string uiCultureCode)
        {
            ExcelWorksheet workSheet;
            const int rowIndex = 1;
            var headerName = string.Equals(request.ReportPeriod, ReportPeriod.Year, StringComparison.Ordinal) ? GetReportPeriod(ReportPeriod.Year, uiCultureCode) : string.Format(CultureInfo.InvariantCulture, "{0}-{1}", GetReportPeriod(ReportPeriod.Year, uiCultureCode), GetReportPeriod(request.ReportPeriod, uiCultureCode));
            var sheetName = string.Format(CultureInfo.InvariantCulture, "{0}", isPreviousYearOption ? TextResourceManager.GetResource(TextResourceKeys.PreviousPeriod, uiCultureCode) : TextResourceManager.GetResource(TextResourceKeys.CurrentPeriod, uiCultureCode));
            workSheet = CreateSheet(package, sheetName, i);
            SetHeaderForNpsUsageTypeReport(workSheet, rowIndex, headerName, exportReportData.UsageTypes, uiCultureCode);
            if (!isPreviousYearOption)
            {
                if (exportReportData.NpsUsageType.Any())
                {
                    SetDataForNpsUsageTypeReport(workSheet, rowIndex, exportReportData.NpsUsageType, exportReportData.UsageTypes);
                }
            }
            else
            {
                if (exportReportData.PreviousYearNpsUsageType.Any())
                {
                    SetDataForNpsUsageTypeReport(workSheet, rowIndex, exportReportData.PreviousYearNpsUsageType, exportReportData.UsageTypes);
                }
            }
        }

        /// <summary>
        /// Sets the header for NPS usage type report.
        /// </summary>
        /// <param name="workSheet">The work sheet.</param>
        /// <param name="rowIndex">Index of the row.</param>
        /// <param name="sheetName">Name of the sheet.</param>
        /// <param name="usageTypes">The usage types.</param>
        /// <param name="UiCultureCode">The UI culture code.</param>
        private static void SetHeaderForNpsUsageTypeReport(ExcelWorksheet workSheet, int rowIndex, string sheetName, ICollection<string> usageTypes, string UiCultureCode)
        {
            GenerateHeader(workSheet, rowIndex, sheetName, 1);
            if (usageTypes is List<string> headerName)
            {
                for (var i = 0; i < headerName.Count; i++)
                {
                    var j = i + 2;
                    if (string.Equals(headerName[i], NpsUsageType.First, StringComparison.OrdinalIgnoreCase))
                    {
                        GenerateHeader(workSheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.NpsUsageTypeFirst, UiCultureCode), j);
                    }
                    if (string.Equals(headerName[i], NpsUsageType.Intermediate, StringComparison.OrdinalIgnoreCase))
                    {
                        GenerateHeader(workSheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.NpsUsageTypeIntermediate, UiCultureCode), j);

                    }
                    if (string.Equals(headerName[i], NpsUsageType.Mature, StringComparison.OrdinalIgnoreCase))
                    {
                        GenerateHeader(workSheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.NpsUsageTypeMature, UiCultureCode), j);

                    }
                }
            }

        }

        /// <summary>
        /// Sets the data for NPS usage type report.
        /// </summary>
        /// <param name="workSheet">The work sheet.</param>
        /// <param name="rowIndex">Index of the row.</param>
        /// <param name="exportDatas">The export data.</param>
        /// <param name="usageTypes">The usage types.</param>
        private static void SetDataForNpsUsageTypeReport(ExcelWorksheet workSheet, int rowIndex, IEnumerable<NpsReportChartData> exportDatas, ICollection<string> usageTypes)
        {
            List<string> years = new List<string>();
            rowIndex++;
            foreach (var year in exportDatas.Select(x => x.Year))
            {
                if (years.FindIndex(x => x == year) == -1)
                {
                    years.Add(year);
                    var cell = workSheet.Cells[rowIndex, 1];
                    cell.Value = year;
                    var j = 1;
                    foreach (var item in usageTypes)
                    {
                        j++;
                        var test = exportDatas.Where(x => x.UsageType == item && x.Year == year).ToList();
                        workSheet.Cells[rowIndex, j].Value = test.Count > 0 ? test[0].Count : 0;
                    }
                    cell.Style.WrapText = true;
                    rowIndex++;
                }

            }
        }

        /// <summary>
        /// Gets the first usage type data.
        /// </summary>
        /// <param name="exportReportData">The export report data.</param>
        /// <param name="package">The package.</param>
        /// <param name="seriesNumber">The series number.</param>
        /// <param name="uiCultureCode">The UI culture code.</param>
        /// <returns>
        /// Returns seriesNumber
        /// </returns>
        private static int GetFirstUsageTypeData(NpsDriverExportReportResponse exportReportData, ExcelPackage package, int seriesNumber, string uiCultureCode)
        {
            var drivers = ReportUtility.GetNpsFirstUsageTypeDriverCodes().ToList();
            var firstPromotors = exportReportData.NpsDriverExportData.Where(x => x.FirstPromoterCount > 0).Select(x => new NpsReportChartData { DriverCode = x.DriverCode, Count = x.FirstPromoterCount }).ToList();
            if (firstPromotors.HasItem())
            {
                SetDataForNpsDrivers(firstPromotors, package, uiCultureCode, string.Format(CultureInfo.InvariantCulture, "{0}-{1}", TextResourceManager.GetResource(TextResourceKeys.NpsUsageTypeFirst, uiCultureCode), TextResourceManager.GetResource(TextResourceKeys.NpsUserTypePromoter, uiCultureCode)), seriesNumber, drivers);
                seriesNumber++;
            }
            var firstPassives = exportReportData.NpsDriverExportData.Where(x => x.FirstPassiveCount > 0).Select(x => new NpsReportChartData { DriverCode = x.DriverCode, Count = x.FirstPassiveCount }).ToList();
            if (firstPassives.HasItem())
            {
                SetDataForNpsDrivers(firstPassives, package, uiCultureCode, string.Format(CultureInfo.InvariantCulture, "{0}-{1}", TextResourceManager.GetResource(TextResourceKeys.NpsUsageTypeFirst, uiCultureCode), TextResourceManager.GetResource(TextResourceKeys.NpsUserTypePassive, uiCultureCode)), seriesNumber, drivers);
                seriesNumber++;
            }
            var firstDetractors = exportReportData.NpsDriverExportData.Where(x => x.FirstDetractorsCount > 0).Select(x => new NpsReportChartData { DriverCode = x.DriverCode, Count = x.FirstDetractorsCount }).ToList();
            if (firstDetractors.HasItem())
            {
                SetDataForNpsDrivers(firstDetractors, package, uiCultureCode, string.Format(CultureInfo.InvariantCulture, "{0}-{1}", TextResourceManager.GetResource(TextResourceKeys.NpsUsageTypeFirst, uiCultureCode), TextResourceManager.GetResource(TextResourceKeys.NpsUserTypeDetractor, uiCultureCode)), seriesNumber, drivers);
                seriesNumber++;
            }
            return seriesNumber;
        }

        /// <summary>
        /// Gets the intermediate usage type data.
        /// </summary>
        /// <param name="exportReportData">The export report data.</param>
        /// <param name="package">The package.</param>
        /// <param name="seriesNumber">The series number.</param>
        /// <param name="uiCultureCode">The UI culture code.</param>
        /// <returns>
        /// Returns seriesNumber;
        /// </returns>
        private static int GetIntermediateUsageTypeData(NpsDriverExportReportResponse exportReportData, ExcelPackage package, int seriesNumber, string uiCultureCode)
        {
            var intermediatePromoters = exportReportData.NpsDriverExportData.Where(x => x.IntermediatePromoterCount > 0).Select(x => new NpsReportChartData { DriverCode = x.DriverCode, Count = x.IntermediatePromoterCount }).ToList();
            if (intermediatePromoters.HasItem())
            {
                var drivers = ReportUtility.GetNpsPromotersDriverCodes().ToList();
                SetDataForNpsDrivers(intermediatePromoters, package, uiCultureCode, string.Format(CultureInfo.InvariantCulture, "{0}-{1}", TextResourceManager.GetResource(TextResourceKeys.NpsUsageTypeIntermediate, uiCultureCode), TextResourceManager.GetResource(TextResourceKeys.NpsUserTypePromoter, uiCultureCode)), seriesNumber, drivers);
                seriesNumber++;
            }

            var intermediatePassives = exportReportData.NpsDriverExportData.Where(x => x.IntermediatePassiveCount > 0).Select(x => new NpsReportChartData { DriverCode = x.DriverCode, Count = x.IntermediatePassiveCount }).ToList();
            if (intermediatePassives.HasItem())
            {
                var drivers = ReportUtility.GetNpsDetractorsDriverCodes().ToList();
                SetDataForNpsDrivers(intermediatePassives, package, uiCultureCode, string.Format(CultureInfo.InvariantCulture, "{0}-{1}", TextResourceManager.GetResource(TextResourceKeys.NpsUsageTypeIntermediate, uiCultureCode), TextResourceManager.GetResource(TextResourceKeys.NpsUserTypePassive, uiCultureCode)), seriesNumber, drivers);
                seriesNumber++;
            }

            var intermediateDetractors = exportReportData.NpsDriverExportData.Where(x => x.IntermediateDetractorsCount > 0).Select(x => new NpsReportChartData { DriverCode = x.DriverCode, Count = x.IntermediateDetractorsCount }).ToList();
            if (intermediateDetractors.HasItem())
            {
                var drivers = ReportUtility.GetNpsDetractorsDriverCodes().ToList();
                SetDataForNpsDrivers(intermediateDetractors, package, uiCultureCode, string.Format(CultureInfo.InvariantCulture, "{0}-{1}", TextResourceManager.GetResource(TextResourceKeys.NpsUsageTypeIntermediate, uiCultureCode), TextResourceManager.GetResource(TextResourceKeys.NpsUserTypeDetractor, uiCultureCode)), seriesNumber, drivers);
                seriesNumber++;
            }
            return seriesNumber;
        }

        /// <summary>
        /// Gets the mature usage type data.
        /// </summary>
        /// <param name="exportReportData">The export report data.</param>
        /// <param name="package">The package.</param>
        /// <param name="seriesNumber">The series number.</param>
        /// <param name="uiCultureCode">The UI culture code.</param>
        private static void GetMatureUsageTypeData(NpsDriverExportReportResponse exportReportData, ExcelPackage package, int seriesNumber, string uiCultureCode)
        {
            var maturePromotors = exportReportData.NpsDriverExportData.Where(x => x.MaturePromoterCount > 0).Select(x => new NpsReportChartData { DriverCode = x.DriverCode, Count = x.MaturePromoterCount }).ToList();
            if (maturePromotors.HasItem())
            {
                var drivers = ReportUtility.GetNpsPromotersDriverCodes().ToList();
                SetDataForNpsDrivers(maturePromotors, package, uiCultureCode, string.Format(CultureInfo.InvariantCulture, "{0}-{1}", TextResourceManager.GetResource(TextResourceKeys.NpsUsageTypeMature, uiCultureCode), TextResourceManager.GetResource(TextResourceKeys.NpsUserTypePromoter, uiCultureCode)), seriesNumber, drivers);
                seriesNumber++;
            }
            var maturePassives = exportReportData.NpsDriverExportData.Where(x => x.MaturePassiveCount > 0).Select(x => new NpsReportChartData { DriverCode = x.DriverCode, Count = x.MaturePassiveCount }).ToList();
            if (maturePassives.HasItem())
            {
                var drivers = ReportUtility.GetNpsDetractorsDriverCodes().ToList();
                SetDataForNpsDrivers(maturePassives, package, uiCultureCode, string.Format(CultureInfo.InvariantCulture, "{0}-{1}", TextResourceManager.GetResource(TextResourceKeys.NpsUsageTypeMature, uiCultureCode), TextResourceManager.GetResource(TextResourceKeys.NpsUserTypePassive, uiCultureCode)), seriesNumber, drivers);
                seriesNumber++;
            }
            var matureDetractors = exportReportData.NpsDriverExportData.Where(x => x.MatureDetractorsCount > 0).Select(x => new NpsReportChartData { DriverCode = x.DriverCode, Count = x.MatureDetractorsCount }).ToList();
            if (matureDetractors.HasItem())
            {
                var drivers = ReportUtility.GetNpsDetractorsDriverCodes().ToList();
                SetDataForNpsDrivers(matureDetractors, package, uiCultureCode, string.Format(CultureInfo.InvariantCulture, "{0}-{1}", TextResourceManager.GetResource(TextResourceKeys.NpsUsageTypeMature, uiCultureCode), TextResourceManager.GetResource(TextResourceKeys.NpsUserTypeDetractor, uiCultureCode)), seriesNumber, drivers);
            }
        }

        #endregion
    }
}
