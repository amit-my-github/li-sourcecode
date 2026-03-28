using LI.Core.Common.Constants;
using LI.Model.BusinessModel.Reports;
using LI.Resources.Localization;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace LI.BusinessLayer.Report.UserVisit
{
    /// <summary>
    /// Excel generator class.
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
        /// Exports the specified user visit report request.
        /// </summary>
        /// <param name="exportRequest">The export request.</param>
        /// <returns>
        /// Returns the export data.
        /// </returns>
        public byte[] Export(ExportRequest exportRequest)
        {
            if (exportRequest == null)
            {
                return new byte[0];
            }
            using (var package = new ExcelPackage())
            {
                var dataCount = 3;
                if (!exportRequest.IsWeeklyExport)
                {
                    dataCount = 5;
                }
                for (var i = 1; i < dataCount; i++)
                {
                    SetWorkbookProperties(package, UiCultureCode);
                    const int rowIndex = 1;
                    if (exportRequest.IsWeeklyExport)
                    {
                        ExportDataWeekly(i, package, rowIndex, exportRequest, UiCultureCode);
                    }
                    else
                    {
                        ExportDataMonthly(i, package, rowIndex, exportRequest, UiCultureCode);
                    }
                }
                return package.GetAsByteArray();
            }
        }

        /// <summary>
        /// Exports the data weekly.
        /// </summary>
        /// <param name="count">The count.</param>
        /// <param name="package">The package.</param>
        /// <param name="rowIndex">Index of the row.</param>
        /// <param name="exportRequest">The export request.</param>
        /// <param name="uiCultureCode">The UI culture code.</param>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        private static void ExportDataWeekly(int count, ExcelPackage package, int rowIndex, ExportRequest exportRequest, string uiCultureCode)
        {
            ExcelWorksheet workSheet;
            if (count == 1)
            {
                workSheet = CreateSheet(package, TextResourceManager.GetResource(TextResourceKeys.ExportReportWeeklyViewSheetName, uiCultureCode), count);
                if (exportRequest.UserVisitReportExportData != null && exportRequest.UserVisitReportExportData.ExportWeeklyViewData != null && exportRequest.UserVisitReportExportData.ExportWeeklyViewData.Any())
                {
                    CreateMonthOrWeekViewHeader(workSheet, rowIndex, exportRequest, uiCultureCode);
                    CreateYearOrMonthOrWeekViewData(workSheet, rowIndex, exportRequest.UserVisitReportExportData.ExportWeeklyViewData, false, exportRequest);
                }
            }
            if (count == 2)
            {
                workSheet = CreateSheet(package, TextResourceManager.GetResource(TextResourceKeys.ExportReportWeeklyUserSheetName, uiCultureCode), count);
                if (exportRequest.UserVisitReportExportData != null && exportRequest.UserVisitReportExportData.ExportWeeklyUserData != null && exportRequest.UserVisitReportExportData.ExportWeeklyUserData.Any())
                {
                    CreateMonthOrWeekViewHeader(workSheet, rowIndex, exportRequest, uiCultureCode);
                    CreateYearOrMonthOrWeekViewData(workSheet, rowIndex, exportRequest.UserVisitReportExportData.ExportWeeklyUserData, false, exportRequest);
                }
            }
        }

        /// <summary>
        /// Exports the data monthly.
        /// </summary>
        /// <param name="count">The count.</param>
        /// <param name="package">The package.</param>
        /// <param name="rowIndex">Index of the row.</param>
        /// <param name="exportRequest">The export request.</param>
        /// <param name="uiCultureCode">The UI culture code.</param>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        private static void ExportDataMonthly(int count, ExcelPackage package, int rowIndex, ExportRequest exportRequest, string uiCultureCode)
        {
            ExcelWorksheet workSheet;
            if (count == 1)
            {
                workSheet = CreateSheet(package, TextResourceManager.GetResource(TextResourceKeys.ExportReportMonthlyViewSheetName, uiCultureCode), count);
                if (exportRequest.UserVisitReportExportData != null && exportRequest.UserVisitReportExportData.ExportMonthlyViewData != null && exportRequest.UserVisitReportExportData.ExportMonthlyViewData.Any())
                {
                    CreateMonthOrWeekViewHeader(workSheet, rowIndex, exportRequest, uiCultureCode);
                    CreateYearOrMonthOrWeekViewData(workSheet, rowIndex, exportRequest.UserVisitReportExportData.ExportMonthlyViewData, false, exportRequest);
                }
            }
            if (count == 2)
            {
                workSheet = CreateSheet(package, TextResourceManager.GetResource(TextResourceKeys.ExportReportMonthlyUserSheetName, uiCultureCode), count);
                if (exportRequest.UserVisitReportExportData != null && exportRequest.UserVisitReportExportData.ExportMonthlyUserData != null && exportRequest.UserVisitReportExportData.ExportMonthlyUserData.Any())
                {
                    CreateMonthOrWeekViewHeader(workSheet, rowIndex, exportRequest, uiCultureCode);
                    CreateYearOrMonthOrWeekViewData(workSheet, rowIndex, exportRequest.UserVisitReportExportData.ExportMonthlyUserData, false, exportRequest);
                }
            }
            if (count == 3)
            {
                workSheet = CreateSheet(package, TextResourceManager.GetResource(TextResourceKeys.ExportReportYearlyViewSheetName, uiCultureCode), count);
                if (exportRequest.UserVisitReportExportData != null && exportRequest.UserVisitReportExportData.ExportYearlyViewData != null && exportRequest.UserVisitReportExportData.ExportYearlyViewData.Any())
                {
                    CreateYearViewHeader(workSheet, rowIndex, exportRequest, uiCultureCode);
                    CreateYearOrMonthOrWeekViewData(workSheet, rowIndex, exportRequest.UserVisitReportExportData.ExportYearlyViewData, true, exportRequest);
                }
            }
            if (count == 4)
            {
                workSheet = CreateSheet(package, TextResourceManager.GetResource(TextResourceKeys.ExportReportYearlyUserSheetName, uiCultureCode), count);
                if (exportRequest.UserVisitReportExportData != null && exportRequest.UserVisitReportExportData.ExportYearlyUserData != null && exportRequest.UserVisitReportExportData.ExportYearlyUserData.Any())
                {
                    CreateYearViewHeader(workSheet, rowIndex, exportRequest, uiCultureCode);
                    CreateYearOrMonthOrWeekViewData(workSheet, rowIndex, exportRequest.UserVisitReportExportData.ExportYearlyUserData, true, exportRequest);
                }
            }
        }

        /// <summary>
        /// Creates the year or month or week view data.
        /// </summary>
        /// <param name="workSheet">The work sheet.</param>
        /// <param name="rowIndex">Index of the row.</param>
        /// <param name="userVisitExportDatas">The source usage export datas.</param>
        /// <param name="isYearlyView">if set to <c>true</c> is yearly view.</param>
        /// <param name="exportRequest">The export request.</param>
        private static void CreateYearOrMonthOrWeekViewData(ExcelWorksheet workSheet, int rowIndex, IEnumerable<UserVisitExportData> userVisitExportDatas, bool isYearlyView, ExportRequest exportRequest)
        {
            rowIndex++;
            var usageExportData = userVisitExportDatas as List<UserVisitExportData>;
            if (usageExportData != null)
            {
                var exportYearOrMonthOrWeekViewData = exportRequest.IsSingleCompanySelectedWithMultipleDepartment ? ExportDataForAllDepartments(usageExportData) : ExportDataForCompany(usageExportData);
                var exportDataForPublicationTitle = userVisitExportDatas.Where(item => item.Company == CompanyFilterType.AllCompanies).ToList();
                exportYearOrMonthOrWeekViewData.AddRange(exportDataForPublicationTitle);
                List<UserVisitExportData> geenSegment = new List<UserVisitExportData>();
                for (int i = 0; i < exportYearOrMonthOrWeekViewData.Count; i++)
                {
                    if (exportYearOrMonthOrWeekViewData[i].Segment != null && exportYearOrMonthOrWeekViewData[i].Segment.Contains(ReportVisit.Geen))
                    {
                        geenSegment.Add(exportYearOrMonthOrWeekViewData[i]);
                        exportYearOrMonthOrWeekViewData.RemoveAt(i);
                    }
                }
                if (geenSegment.Count > 0)
                {
                    exportYearOrMonthOrWeekViewData.Add(geenSegment[0]);
                }
                foreach (var export in exportYearOrMonthOrWeekViewData)
                {
                    ExcelRange cell;
                    var j = 1;
                    cell = workSheet.Cells[rowIndex, 1];
                    cell.Value = export.Segment;
                    var totalSearchTypes = isYearlyView ? exportRequest.UserVisitReportExportData.YearViewHeader : exportRequest.UserVisitReportExportData.MonthOrWeekViewHeader;
                    foreach (var item in totalSearchTypes)
                    {
                        j++;
                        if (export.TotalSearchTypes != null)
                        {
                            if (!export.TotalSearchTypes.ContainsKey(item.Key))
                            {
                                workSheet.Cells[rowIndex, j].Value = 0;
                                continue;
                            }
                            workSheet.Cells[rowIndex, j].Value = !string.IsNullOrWhiteSpace(export.TotalSearchTypes[item.Key])
                                ? Convert.ToInt32(export.TotalSearchTypes[item.Key], CultureInfo.InvariantCulture)
                                : (object)export.TotalSearchTypes[item.Key];
                        }
                        else
                        {
                            workSheet.Cells[rowIndex, j].Value = 0;
                        }
                    }
                    cell.Style.WrapText = true;
                    rowIndex++;
                }
            }
        }

        /// <summary>
        /// Exports the data for company.
        /// </summary>
        /// <param name="userVisitExportDatas">The usage export datas.</param>
        /// <returns>
        /// Returns List
        /// </returns>
        private static List<UserVisitExportData> ExportDataForCompany(IEnumerable<UserVisitExportData> userVisitExportDatas)
        {
            return userVisitExportDatas.Where(item => item.Company != CompanyFilterType.AllCompanies).OrderBy(item => item.Company).ThenByDescending(item => !string.IsNullOrWhiteSpace(item.Segment)).ThenBy(item => item.Segment).ToList();
        }

        /// <summary>
        /// Exports the data for all departments.
        /// </summary>
        /// <param name="usageExportData">The usage export datas.</param>
        /// <returns>
        /// Returns List
        /// </returns>
        private static List<UserVisitExportData> ExportDataForAllDepartments(ICollection<UserVisitExportData> usageExportData)
        {
            return usageExportData.ToList();
        }

        /// <summary>
        /// Sets the workbook properties.
        /// </summary>
        /// <param name="package">The package.</param>
        /// <param name="uiCultureCode">The UI culture code.</param>
        private static void SetWorkbookProperties(ExcelPackage package, string uiCultureCode)
        {
            package.Workbook.Properties.Author = Core.Common.Constants.Export.FileAuthor;
            package.Workbook.Properties.Title = TextResourceManager.GetResource(TextResourceKeys.UserVisitExportReportTitle, uiCultureCode);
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
        /// Creates the year view header.
        /// </summary>
        /// <param name="workSheet">The work sheet.</param>
        /// <param name="rowIndex">Index of the row.</param>
        /// <param name="exportRequest">The export request.</param>
        /// <param name="uiCultureCode">The UI culture code.</param>
        private static void CreateYearViewHeader(ExcelWorksheet workSheet, int rowIndex, ExportRequest exportRequest, string uiCultureCode)
        {
            GenerateHeaderFormat(workSheet, rowIndex, exportRequest, uiCultureCode);
            var totalSearchTypes = exportRequest.UserVisitReportExportData.YearViewHeader.Keys;
            for (var i = 0; i < totalSearchTypes.Count; i++)
            {
                int j;
                j = i + 2;
                GenerateHeader(workSheet, rowIndex, totalSearchTypes.ElementAt(i), j);
            }
        }

        /// <summary>
        /// Creates the month or week view header.
        /// </summary>
        /// <param name="workSheet">The work sheet.</param>
        /// <param name="rowIndex">Index of the row.</param>
        /// <param name="exportRequest">The export request.</param>
        /// <param name="uiCultureCode">The UI culture code.</param>
        private static void CreateMonthOrWeekViewHeader(ExcelWorksheet workSheet, int rowIndex, ExportRequest exportRequest, string uiCultureCode)
        {
            GenerateHeaderFormat(workSheet, rowIndex, exportRequest, uiCultureCode);
            var totalSearchTypes = exportRequest.UserVisitReportExportData.MonthOrWeekViewHeader.Keys;
            for (var i = 0; i < totalSearchTypes.Count; i++)
            {
                int j;
                j = i + 2;
                GenerateHeader(workSheet, rowIndex, totalSearchTypes.ElementAt(i), j);
            }
        }

        /// <summary>
        /// Generates the header format.
        /// </summary>
        /// <param name="workSheet">The work sheet.</param>
        /// <param name="rowIndex">Index of the row.</param>
        /// <param name="exportRequest">The export request.</param>
        /// <param name="uiCultureCode">The UI culture code.</param>
        private static void GenerateHeaderFormat(ExcelWorksheet workSheet, int rowIndex, ExportRequest exportRequest, string uiCultureCode)
        {
            if (exportRequest != null)
            {
                GenerateHeader(workSheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.UserVisitExportReportSegmentHeader, uiCultureCode), 1);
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
            cell.Value = colName;
            cell.AutoFitColumns(colIndex == 0 ? 50 : 15);
            cell.Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
            cell.Style.Font.Bold = true;
        }

        #endregion
    }
}
