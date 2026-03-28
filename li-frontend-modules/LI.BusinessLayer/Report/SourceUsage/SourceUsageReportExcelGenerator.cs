using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Core.Solr.Field;
using LI.Model.BusinessModel.Reports;
using LI.Resources.Localization;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using NewExportRequest = LI.Model.BusinessModel.Reports.SourceUsage.ExportRequest;

namespace LI.BusinessLayer.Report.SourceUsage
{
    /// <summary>
    /// Source usage report excel generator class
    /// </summary>
    /// <seealso cref="BusinessBase" />
    /// <seealso cref="ISourceUsageReportExcelGenerator" />
    public class SourceUsageReportExcelGenerator : BusinessBase, ISourceUsageReportExcelGenerator
    {
        #region Properties

        /// <summary>
        /// Gets the index of the column.
        /// </summary>
        /// <value>
        /// The index of the column.
        /// </value>
        private static Dictionary<string, int> ColumnIndex => new Dictionary<string, int>
        {
            {ExportColumn.Publisher, 1},
            {ExportColumn.Title, 2},
            {ExportColumn.Sources, 3},
            {ExportColumn.SourceType, 4},
            {ExportColumn.Isbn, 5}
        };

        /// <summary>
        /// Gets the column index for publication title.
        /// </summary>
        /// <value>
        /// The column index for publication title.
        /// </value>
        private static Dictionary<string, int> ColumnIndexForPublicationTitle => new Dictionary<string, int>
        {
            {ExportColumn.Company, 1},
            {ExportColumn.CompanyType, 2},
            {ExportColumn.Publisher, 3},
            {ExportColumn.Title, 4},
            {ExportColumn.Sources, 5},
            {ExportColumn.SourceType, 6},
            {ExportColumn.Isbn, 7}
        };

        /// <summary>
        /// Gets the column index for company.
        /// </summary>
        /// <value>
        /// The column index for company.
        /// </value>
        private static Dictionary<string, int> ColumnIndexForCompany => new Dictionary<string, int>
        {
            {ExportColumn.Department, 1},
            {ExportColumn.Publisher, 2},
            {ExportColumn.Title, 3},
            {ExportColumn.Sources, 4},
            {ExportColumn.SourceType, 5},
            {ExportColumn.Isbn, 6}
        };

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="SourceUsageReportExcelGenerator" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        public SourceUsageReportExcelGenerator(string subSiteCode)
        {
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Exports the specified application usage report request.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns the export data.
        /// </returns>
        public byte[] Export(NewExportRequest request)
        {
            if (request == null)
            {
                return new byte[0];
            }
            using (var package = new ExcelPackage())
            {
                SetWorkbookProperties(package, UiCultureCode);
                ExportData(1, package, 1, request, UiCultureCode);
                return package.GetAsByteArray();
            }
        }

        /// <summary>
        /// Exports the data.
        /// </summary>
        /// <param name="count">The count.</param>
        /// <param name="package">The package.</param>
        /// <param name="rowIndex">Index of the row.</param>
        /// <param name="request">The request.</param>
        /// <param name="uiCultureCode">The UI culture code.</param>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        private static void ExportData(int count, ExcelPackage package, int rowIndex, NewExportRequest request, string uiCultureCode)
        {
            ExcelWorksheet workSheet;
            var sheetName = GetSheetName(request.SourceUsageReportRequest.ReportPeriod, uiCultureCode, request.IsApplyUniqueUser);
            if (request.IsApplyUniqueUser)
            {
                workSheet = CreateSheet(package, sheetName, count);
                if (request.SourceUsageReportExportData?.ExportUserData != null && request.SourceUsageReportExportData.ExportUserData.Any())
                {
                    CreateHeader(workSheet, rowIndex, request, uiCultureCode);
                    CreateViewData(workSheet, rowIndex, request.SourceUsageReportExportData.ExportUserData, request, uiCultureCode);
                }
            }
            else
            {
                workSheet = CreateSheet(package, sheetName, count);
                if (request.SourceUsageReportExportData?.ExportViewData != null && request.SourceUsageReportExportData.ExportViewData.Any())
                {
                    CreateHeader(workSheet, rowIndex, request, uiCultureCode);
                    CreateViewData(workSheet, rowIndex, request.SourceUsageReportExportData.ExportViewData, request, uiCultureCode);
                }
            }
        }

        /// <summary>
        /// Creates the view data.
        /// </summary>
        /// <param name="workSheet">The work sheet.</param>
        /// <param name="rowIndex">Index of the row.</param>
        /// <param name="sourceUsageExportData">The source usage export data.</param>
        /// <param name="request">The request.</param>
        /// <param name="uiCultureCode">The UI culture code.</param>
        private static void CreateViewData(ExcelWorksheet workSheet, int rowIndex, ICollection<SourceUsageExportData> sourceUsageExportData, NewExportRequest request, string uiCultureCode)
        {
            rowIndex++;
            var usageExportData = sourceUsageExportData as List<SourceUsageExportData>;
            if (sourceUsageExportData != null)
            {
                var exportYearOrMonthOrWeekViewData = request.IsCompanySelected ? ExportDataForAllDepartments(usageExportData, uiCultureCode) : ExportDataForCompany(usageExportData);
                if (request.IsPublicationTitleAvailable)
                {
                    var exportDataForPublicationTitle = sourceUsageExportData.Where(item => item.Company == CompanyFilterType.AllCompanies).ToList();
                    exportYearOrMonthOrWeekViewData.AddRange(exportDataForPublicationTitle);
                }
                foreach (var export in exportYearOrMonthOrWeekViewData)
                {
                    ExcelRange cell;
                    var j = 5;
                    if (request.IsPublicationTitleAvailable)
                    {
                        cell = workSheet.Cells[rowIndex, ColumnIndexForPublicationTitle[ExportColumn.Company]];
                        cell.Value = string.Equals(export.Company, CompanyFilterType.AllCompanies, StringComparison.OrdinalIgnoreCase) ? TextResourceManager.GetResource(TextResourceKeys.AdminSourceUsageCompany, uiCultureCode) : export.Company;
                        var cell1 = workSheet.Cells[rowIndex, ColumnIndexForPublicationTitle[ExportColumn.CompanyType]];
                        cell1.Value = export.CompanyType;
                        var cell2 = workSheet.Cells[rowIndex, ColumnIndexForPublicationTitle[ExportColumn.Publisher]];
                        cell2.Value = export.Publisher;
                        var cell3 = workSheet.Cells[rowIndex, ColumnIndexForPublicationTitle[ExportColumn.Title]];
                        cell3.Value = export.Title;
                        var cell4 = workSheet.Cells[rowIndex, ColumnIndexForPublicationTitle[ExportColumn.Sources]];
                        cell4.Value = export.Sources;
                        var cell5 = workSheet.Cells[rowIndex, ColumnIndexForPublicationTitle[ExportColumn.SourceType]];
                        cell5.Value = Source.SourceUtility.GetText(export.SourceType, uiCultureCode);
                        var cell6 = workSheet.Cells[rowIndex, ColumnIndexForPublicationTitle[ExportColumn.Isbn]];
                        cell6.Value = export.Isbn;
                        j = 7;
                    }
                    else if (request.IsCompanySelected)
                    {
                        cell = workSheet.Cells[rowIndex, ColumnIndexForCompany[ExportColumn.Department]];
                        cell.Value = export.Department;
                        var cell1 = workSheet.Cells[rowIndex, ColumnIndexForCompany[ExportColumn.Publisher]];
                        cell1.Value = export.Publisher;
                        var cell2 = workSheet.Cells[rowIndex, ColumnIndexForCompany[ExportColumn.Title]];
                        cell2.Value = export.Title;
                        var cell3 = workSheet.Cells[rowIndex, ColumnIndexForCompany[ExportColumn.Sources]];
                        cell3.Value = export.Sources;
                        var cell4 = workSheet.Cells[rowIndex, ColumnIndexForCompany[ExportColumn.SourceType]];
                        cell4.Value = Source.SourceUtility.GetText(export.SourceType, uiCultureCode);
                        var cell5 = workSheet.Cells[rowIndex, ColumnIndexForCompany[ExportColumn.Isbn]];
                        cell5.Value = export.Isbn;
                        j = 6;
                    }
                    else
                    {
                        cell = workSheet.Cells[rowIndex, ColumnIndex[ExportColumn.Publisher]];
                        cell.Value = export.Publisher;
                        var cell1 = workSheet.Cells[rowIndex, ColumnIndex[ExportColumn.Title]];
                        cell1.Value = export.Title;
                        var cell2 = workSheet.Cells[rowIndex, ColumnIndex[ExportColumn.Sources]];
                        cell2.Value = export.Sources;
                        var cell3 = workSheet.Cells[rowIndex, ColumnIndex[ExportColumn.SourceType]];
                        cell3.Value = Source.SourceUtility.GetText(export.SourceType, uiCultureCode);
                        var cell4 = workSheet.Cells[rowIndex, ColumnIndex[ExportColumn.Isbn]];
                        cell4.Value = export.Isbn;
                    }
                    var totalSearchTypes = request.SourceUsageReportExportData.ViewHeader;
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
                            if (!string.IsNullOrWhiteSpace(export.TotalSearchTypes[item.Key]))
                            {
                                workSheet.Cells[rowIndex, j].Value = Convert.ToInt32(export.TotalSearchTypes[item.Key], CultureInfo.InvariantCulture);
                            }
                            else
                            {
                                workSheet.Cells[rowIndex, j].Value = export.TotalSearchTypes[item.Key];
                            }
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
        /// <param name="usageExportData">The usage export data.</param>
        /// <returns>
        /// Returns List
        /// </returns>
        private static List<SourceUsageExportData> ExportDataForCompany(IEnumerable<SourceUsageExportData> usageExportData)
        {
            return usageExportData.Where(item => item.Company != CompanyFilterType.AllCompanies).OrderBy(item => item.Company).ThenByDescending(item => !string.IsNullOrWhiteSpace(item.Publisher)).ThenBy(item => item.Publisher).ThenByDescending(item => !string.IsNullOrWhiteSpace(item.Title)).ThenBy(item => item.Title).ToList();
        }

        /// <summary>
        /// Exports the data for all departments.
        /// </summary>
        /// <param name="usageExportData">The usage export data.</param>
        /// <param name="uiCultureCode">The UI culture code.</param>
        /// <returns>
        /// Returns List
        /// </returns>
        private static List<SourceUsageExportData> ExportDataForAllDepartments(ICollection<SourceUsageExportData> usageExportData, string uiCultureCode)
        {
            var usageExportDataForOnlyAccessRightSources = usageExportData.Where(x => string.Equals(x.Department, TextResourceManager.GetResource(TextResourceKeys.AdminSourceUsageAllDepartment, uiCultureCode), StringComparison.OrdinalIgnoreCase) && !x.IsSourceUsage).OrderBy(x => x.Title).ThenBy(x => x.Publisher).ThenBy(x => x.Department).ToList();
            var usageExportDataForUsedSources = usageExportData.Where(x => x.IsSourceUsage).OrderBy(x => x.Title).ThenBy(x => string.Equals(x.Department, TextResourceManager.GetResource(TextResourceKeys.AdminSourceUsageAllDepartment, uiCultureCode), StringComparison.OrdinalIgnoreCase)).ThenBy(x => x.Publisher).ThenBy(x => x.Department).ToList();
            usageExportDataForUsedSources.AddRange(usageExportDataForOnlyAccessRightSources);
            if (usageExportDataForUsedSources.HasItem())
            {
                var exportWeeklyViewAllDepartment = usageExportDataForUsedSources.Where(x => string.Equals(x.Department, TextResourceManager.GetResource(TextResourceKeys.AdminSourceUsageAllDepartment, uiCultureCode), StringComparison.OrdinalIgnoreCase)).ToList();
                if (exportWeeklyViewAllDepartment.HasItem())
                {
                    foreach (var item in exportWeeklyViewAllDepartment)
                    {
                        item.Department = TextResourceManager.GetResource(TextResourceKeys.AdminSourceUsageAllDepartment, uiCultureCode);
                    }
                }
            }
            usageExportData = usageExportDataForUsedSources;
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
            package.Workbook.Properties.Title = TextResourceManager.GetResource(TextResourceKeys.ApplicationUsageExportReportTitle, uiCultureCode);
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
        /// Creates the header.
        /// </summary>
        /// <param name="workSheet">The work sheet.</param>
        /// <param name="rowIndex">Index of the row.</param>
        /// <param name="request">The request.</param>
        /// <param name="uiCultureCode">The UI culture code.</param>
        private static void CreateHeader(ExcelWorksheet workSheet, int rowIndex, NewExportRequest request, string uiCultureCode)
        {
            GenerateHeaderFormat(workSheet, rowIndex, request, uiCultureCode);
            var totalSearchTypes = request.SourceUsageReportExportData.ViewHeader.Keys;
            for (var i = 0; i < totalSearchTypes.Count; i++)
            {
                int j;
                if (request.IsCompanySelected)
                {
                    j = i + 7;
                }
                else
                    j = request.IsPublicationTitleAvailable ? i + 8 : i + 6;
                GenerateHeader(workSheet, rowIndex, totalSearchTypes.ElementAt(i), j);
            }
        }

        /// <summary>
        /// Generates the header format.
        /// </summary>
        /// <param name="workSheet">The work sheet.</param>
        /// <param name="rowIndex">Index of the row.</param>
        /// <param name="request">The export request.</param>
        /// <param name="uiCultureCode">The UI culture code.</param>
        private static void GenerateHeaderFormat(ExcelWorksheet workSheet, int rowIndex, NewExportRequest request, string uiCultureCode)
        {
            if (request.IsPublicationTitleAvailable)
            {
                GenerateHeader(workSheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.SourceUsageExportReportCompanyHeader, uiCultureCode), ColumnIndexForPublicationTitle[ExportColumn.Company]);
                GenerateHeader(workSheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.SourceUsageExportReportCompanyContractHeader, uiCultureCode), ColumnIndexForPublicationTitle[ExportColumn.CompanyType]);
                GenerateHeader(workSheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.SourceUsageExportReportPublisherHeader, uiCultureCode), ColumnIndexForPublicationTitle[ExportColumn.Publisher]);
                GenerateHeader(workSheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.SourceUsageExportReportTitleHeader, uiCultureCode), ColumnIndexForPublicationTitle[ExportColumn.Title]);
                GenerateHeader(workSheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.SourceUsageExportReportSourcesHeader, uiCultureCode), ColumnIndexForPublicationTitle[ExportColumn.Sources]);
                GenerateHeader(workSheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.SourceUsageExportReportSourceTypeHeader, uiCultureCode), ColumnIndexForPublicationTitle[ExportColumn.SourceType]);
                GenerateHeader(workSheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.SourceUsageExportReportIsbnHeader, uiCultureCode), ColumnIndexForPublicationTitle[ExportColumn.Isbn]);
            }
            else if (request.IsCompanySelected)
            {
                GenerateHeader(workSheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.SourceUsageExportReportDepartmentHeader, uiCultureCode), ColumnIndexForCompany[ExportColumn.Department]);
                GenerateHeader(workSheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.SourceUsageExportReportPublisherHeader, uiCultureCode), ColumnIndexForCompany[ExportColumn.Publisher]);
                GenerateHeader(workSheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.SourceUsageExportReportTitleHeader, uiCultureCode), ColumnIndexForCompany[ExportColumn.Title]);
                GenerateHeader(workSheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.SourceUsageExportReportSourcesHeader, uiCultureCode), ColumnIndexForCompany[ExportColumn.Sources]);
                GenerateHeader(workSheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.SourceUsageExportReportSourceTypeHeader, uiCultureCode), ColumnIndexForCompany[ExportColumn.SourceType]);
                GenerateHeader(workSheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.SourceUsageExportReportIsbnHeader, uiCultureCode), ColumnIndexForCompany[ExportColumn.Isbn]);
            }
            else
            {
                GenerateHeader(workSheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.SourceUsageExportReportPublisherHeader, uiCultureCode), ColumnIndex[ExportColumn.Publisher]);
                GenerateHeader(workSheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.SourceUsageExportReportTitleHeader, uiCultureCode), ColumnIndex[ExportColumn.Title]);
                GenerateHeader(workSheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.SourceUsageExportReportSourcesHeader, uiCultureCode), ColumnIndex[ExportColumn.Sources]);
                GenerateHeader(workSheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.SourceUsageExportReportSourceTypeHeader, uiCultureCode), ColumnIndex[ExportColumn.SourceType]);
                GenerateHeader(workSheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.SourceUsageExportReportIsbnHeader, uiCultureCode), ColumnIndex[ExportColumn.Isbn]);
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
            int index;
            switch (colIndex)
            {
                case 1:
                    index = 60;
                    break;
                default:
                    index = colIndex == 2 ? 50 : 15;
                    break;
            }
            cell.Value = colName;
            cell.AutoFitColumns(index);
            cell.Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
            cell.Style.Font.Bold = true;
        }

        /// <summary>
        /// Gets the name of the sheet.
        /// </summary>
        /// <param name="reportPeriod">The report period.</param>
        /// <param name="uiCultureCode">The UI culture code.</param>
        /// <param name="isApplyUniqueUser">if set to <c>true</c> [is apply unique user].</param>
        /// <returns>
        /// Return sheet name.
        /// </returns>
        private static string GetSheetName(string reportPeriod, string uiCultureCode, bool isApplyUniqueUser)
        {
            var sheetName = string.Empty;
            if (reportPeriod == AppUsageIndex.Week)
            {
                sheetName = !isApplyUniqueUser ? TextResourceManager.GetResource(TextResourceKeys.ExportReportWeeklyViewSheetName, uiCultureCode) : TextResourceManager.GetResource(TextResourceKeys.ExportReportWeeklyUserSheetName, uiCultureCode);
            }
            else if (reportPeriod == AppUsageIndex.Month)
            {
                sheetName = !isApplyUniqueUser ? TextResourceManager.GetResource(TextResourceKeys.ExportReportMonthlyViewSheetName, uiCultureCode) : TextResourceManager.GetResource(TextResourceKeys.ExportReportMonthlyUserSheetName, uiCultureCode);
            }
            else if (reportPeriod == AppUsageIndex.Quarter)
            {
                sheetName = !isApplyUniqueUser ? TextResourceManager.GetResource(TextResourceKeys.ExportReportQuarterlyViewSheetName, uiCultureCode) : TextResourceManager.GetResource(TextResourceKeys.ExportReportQuarterlyUserSheetName, uiCultureCode);
            }
            else if (reportPeriod == AppUsageIndex.Year)
            {
                sheetName = !isApplyUniqueUser ? TextResourceManager.GetResource(TextResourceKeys.ExportReportYearlyViewSheetName, uiCultureCode) : TextResourceManager.GetResource(TextResourceKeys.ExportReportYearlyUserSheetName, uiCultureCode);
            }
            return sheetName;
        }

        #endregion
    }
}
