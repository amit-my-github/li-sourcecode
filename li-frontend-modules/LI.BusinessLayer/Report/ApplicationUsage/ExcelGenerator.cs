using LI.Core.Common.Constants;
using LI.Model.BusinessModel.Reports;
using LI.Resources.Localization;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using SearchType = LI.Data.Entity.SearchType;

namespace LI.BusinessLayer.Report.ApplicationUsage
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
        /// Exports the specified application usage report request.
        /// </summary>
        /// <param name="applicationUsageReportRequest">The application usage report request.</param>
        /// <param name="exportReportData">The export report data.</param>
        /// <param name="searchType">The search type.</param>
        /// <returns>
        /// Returns the export data.
        /// </returns>
        public byte[] Export(ApplicationUsageReportRequest applicationUsageReportRequest, ExportReportData exportReportData, List<SearchType> searchType)
        {
            if (applicationUsageReportRequest == null)
            {
                return new byte[0];
            }
            using (var package = new ExcelPackage())
            {
                for (var i = 1; i < 9; i++)
                {
                    SetWorkbookProperties(package);
                    GetExportData(exportReportData, searchType, i, package, applicationUsageReportRequest.SearchTypeName, UiCultureCode);
                }
                return package.GetAsByteArray();
            }
        }

        /// <summary>
        /// Gets the export data.
        /// </summary>
        /// <param name="exportReportData">The export report data.</param>
        /// <param name="searchType">Type of the search.</param>
        /// <param name="i">The i.</param>
        /// <param name="package">The package.</param>
        /// <param name="searchTypeName">Name of the search type.</param>
        /// <param name="uiCultureCode">The UI culture code.</param>
        private static void GetExportData(ExportReportData exportReportData, List<SearchType> searchType, int i, ExcelPackage package, string searchTypeName, string uiCultureCode)
        {
            ExcelWorksheet workSheet;
            const int rowIndex = 1;
            var searchTypeText = GetSearchTypeText(searchTypeName, uiCultureCode);
            var searchTypeDetails = GetSearchTypeName(searchType, uiCultureCode);
            if (i == 1)
            {
                workSheet = CreateSheet(package, string.Format(CultureInfo.InvariantCulture, "{0}{1}{2}{3}", searchTypeText, " (", TextResourceManager.GetResource(TextResourceKeys.ApplicationUsageExportReportWeeklySheetName, uiCultureCode), ")"), i);
                CreateHeader(workSheet, rowIndex, string.Format(CultureInfo.InvariantCulture, "{0}{1}{2}", Core.Solr.Field.AppUsageIndex.Year, "-", Core.Solr.Field.AppUsageIndex.Week), searchTypeDetails);
                if (exportReportData != null && exportReportData.ExportWeeklyData.Any())
                {
                    CreateData(workSheet, rowIndex, exportReportData.ExportWeeklyData, searchType);
                }
            }
            if (i == 2)
            {
                workSheet = CreateSheet(package, TextResourceManager.GetResource(TextResourceKeys.ExportReportWeeklyUserSheetName, uiCultureCode), i);
                CreateHeader(workSheet, rowIndex, string.Format(CultureInfo.InvariantCulture, "{0}{1}{2}", Core.Solr.Field.AppUsageIndex.Year, "-", Core.Solr.Field.AppUsageIndex.Week), searchTypeDetails);
                if (exportReportData != null && exportReportData.ExportWeeklyUserData.Any())
                {
                    CreateData(workSheet, rowIndex, exportReportData.ExportWeeklyUserData, searchType);
                }
            }
            if (i == 3)
            {
                workSheet = CreateSheet(package, string.Format(CultureInfo.InvariantCulture, "{0}{1}{2}{3}", searchTypeText, " (", TextResourceManager.GetResource(TextResourceKeys.ApplicationUsageExportReportMonthlySheetName, uiCultureCode), ")"), i);
                CreateHeader(workSheet, rowIndex, string.Format(CultureInfo.InvariantCulture, "{0}{1}{2}", Core.Solr.Field.AppUsageIndex.Year, "-", Core.Solr.Field.AppUsageIndex.Month), searchTypeDetails);
                if (exportReportData != null && exportReportData.ExportMonthlyData.Any())
                {
                    CreateData(workSheet, rowIndex, exportReportData.ExportMonthlyData, searchType);
                }
            }
            if (i == 4)
            {
                workSheet = CreateSheet(package, TextResourceManager.GetResource(TextResourceKeys.ExportReportMonthlyUserSheetName, uiCultureCode), i);
                CreateHeader(workSheet, rowIndex, string.Format(CultureInfo.InvariantCulture, "{0}{1}{2}", Core.Solr.Field.AppUsageIndex.Year, "-", Core.Solr.Field.AppUsageIndex.Month), searchTypeDetails);
                if (exportReportData != null && exportReportData.ExportMonthlyUserData.Any())
                {
                    CreateData(workSheet, rowIndex, exportReportData.ExportMonthlyUserData, searchType);
                }
            }
            if (i == 5)
            {
                workSheet = CreateSheet(package, string.Format(CultureInfo.InvariantCulture, "{0}{1}{2}{3}", searchTypeText, " (", TextResourceManager.GetResource(TextResourceKeys.ApplicationUsageExportReportQuarterlySheetName, uiCultureCode), ")"), i);
                CreateHeader(workSheet, rowIndex, string.Format(CultureInfo.InvariantCulture, "{0}{1}{2}", Core.Solr.Field.AppUsageIndex.Year, "-", Core.Solr.Field.AppUsageIndex.Quarter), searchTypeDetails);
                if (exportReportData != null && exportReportData.ExportQuarterlyData.Any())
                {
                    CreateData(workSheet, rowIndex, exportReportData.ExportQuarterlyData, searchType);
                }
            }
            if (i == 6)
            {
                workSheet = CreateSheet(package, TextResourceManager.GetResource(TextResourceKeys.ApplicationUsageExportReportQuarterlyUserSheetName, uiCultureCode), i);
                CreateHeader(workSheet, rowIndex, string.Format(CultureInfo.InvariantCulture, "{0}{1}{2}", Core.Solr.Field.AppUsageIndex.Year, "-", Core.Solr.Field.AppUsageIndex.Quarter), searchTypeDetails);
                if (exportReportData != null && exportReportData.ExportQuarterlyUserData.Any())
                {
                    CreateData(workSheet, rowIndex, exportReportData.ExportQuarterlyUserData, searchType);
                }
            }
            if (i == 7)
            {
                workSheet = CreateSheet(package, string.Format(CultureInfo.InvariantCulture, "{0}{1}{2}{3}", searchTypeText, " (", TextResourceManager.GetResource(TextResourceKeys.ApplicationUsageExportReportYearlySheetName, uiCultureCode), ")"), i);
                CreateHeader(workSheet, rowIndex, Core.Solr.Field.AppUsageIndex.Year, searchTypeDetails);
                if (exportReportData != null && exportReportData.ExportYearlyData.Any())
                {
                    CreateData(workSheet, rowIndex, exportReportData.ExportYearlyData, searchType);
                }
            }
            if (i == 8)
            {
                workSheet = CreateSheet(package, TextResourceManager.GetResource(TextResourceKeys.ApplicationUsageExportReportYearlyUserSheetName, uiCultureCode), i);
                CreateHeader(workSheet, rowIndex, Core.Solr.Field.AppUsageIndex.Year, searchTypeDetails);
                if (exportReportData != null && exportReportData.ExportYearlyUserData.Any())
                {
                    CreateData(workSheet, rowIndex, exportReportData.ExportYearlyUserData, searchType);
                }
            }
        }

        /// <summary>
        /// Gets the name of the search type.
        /// </summary>
        /// <param name="searchType">Type of the search.</param>
        /// <param name="uiCultureCode">The UI culture code.</param>
        /// <returns></returns>
        private static ICollection<SearchType> GetSearchTypeName(List<SearchType> searchType, string uiCultureCode)
        {
            var searchTypes = new List<SearchType>();
            foreach (var data in searchType)
            {
                var item = new SearchType
                {
                    SearchTypeID = data.SearchTypeID,
                    Name = GetHeaderBySearchType(data.SearchTypeID, uiCultureCode)
                };
                searchTypes.Add(item);
            }
            return searchTypes;
        }

        /// <summary>
        /// Gets the type of the header by search.
        /// </summary>
        /// <param name="searchTypeId">The search type identifier.</param>
        /// <param name="uiCultureCode">The UI culture code.</param>
        /// <returns></returns>
        public static string GetHeaderBySearchType(decimal searchTypeId, string uiCultureCode)
        {
            var headerDetails = new Dictionary<decimal, string>
            {
                {1,  TextResourceManager.GetResource(TextResourceKeys.ApplicationUsageExportReportSearchesSimpleSearch, uiCultureCode) },
                {22, TextResourceManager.GetResource(TextResourceKeys.ApplicationUsageExportReportSearchesAdvancedSearch, uiCultureCode)},
                {23, TextResourceManager.GetResource(TextResourceKeys.ApplicationUsageExportReportSearchesCustomize, uiCultureCode) },
                {54, TextResourceManager.GetResource(TextResourceKeys.ApplicationUsageExportReportSearchesInterfaceSearch, uiCultureCode)},
                {37, TextResourceManager.GetResource(TextResourceKeys.ApplicationUsageExportReportReferencesReferencesSearch, uiCultureCode) },
                {38, TextResourceManager.GetResource(TextResourceKeys.ApplicationUsageExportReportReferencesNumber, uiCultureCode)},
                {40, TextResourceManager.GetResource(TextResourceKeys.ApplicationUsageExportReportReferencesContent, uiCultureCode) },
                {41, TextResourceManager.GetResource(TextResourceKeys.ApplicationUsageExportReportReferencesDocument, uiCultureCode)},
                {49, TextResourceManager.GetResource(TextResourceKeys.ApplicationUsageExportReportReferencesAdvancedSearch, uiCultureCode)}
            };
            return searchTypeId > 0 ? headerDetails[searchTypeId] : string.Empty;
        }

        /// <summary>
        /// Gets the search type text.
        /// </summary>
        /// <param name="searchTypeName">Name of the search type.</param>
        /// <param name="uiCultureCode">The UI culture code.</param>
        /// <returns>
        /// Returns text
        /// </returns>
        private static string GetSearchTypeText(string searchTypeName, string uiCultureCode)
        {
            var searchTypes = new Dictionary<string, string>
            {
                { ReportSearchType.TextSearchType, TextResourceManager.GetResource(TextResourceKeys.AdminApplicationUsageReportSearchTypeTextSearchType, uiCultureCode) },
                { ReportSearchType.CrossReferenceType, TextResourceManager.GetResource(TextResourceKeys.References, uiCultureCode) }
            };
            return !string.IsNullOrWhiteSpace(searchTypeName) && searchTypes.ContainsKey(searchTypeName) ? searchTypes[searchTypeName] : searchTypeName;
        }

        /// <summary>
        /// Sets the workbook properties.
        /// </summary>
        /// <param name="package">The package.</param>
        private static void SetWorkbookProperties(ExcelPackage package)
        {
            package.Workbook.Properties.Author = Core.Common.Constants.Export.FileAuthor;
            package.Workbook.Properties.Title = "ApplicationUsageReport";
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
        /// Creates the data.
        /// </summary>
        /// <param name="workSheet">The workSheet.</param>
        /// <param name="rowIndex">Index of the row.</param>
        /// <param name="exportDatas">The export datas.</param>
        /// <param name="searchTypes">The search types.</param>
        private static void CreateData(ExcelWorksheet workSheet, int rowIndex, IEnumerable<ExportData> exportDatas, ICollection<SearchType> searchTypes)
        {
            rowIndex++;

            foreach (var export in exportDatas)
            {
                // Adding Data into rows
                var cell = workSheet.Cells[rowIndex, 1];
                cell.Value = export.ReportType;
                var j = 1;
                foreach (var item in searchTypes)
                {
                    j = j + 1;
                    if (!export.TotalSearchTypes.ContainsKey(item.Name)) continue;
                    workSheet.Cells[rowIndex, j].Value = export.TotalSearchTypes[item.Name];
                }
                cell.Style.WrapText = true;
                rowIndex++;
            }
        }

        /// <summary>
        /// Creates the header.
        /// </summary>
        /// <param name="workSheet">The workSheet.</param>
        /// <param name="rowIndex">Index of the row.</param>
        /// <param name="sheetName">Name of the sheet.</param>
        /// <param name="searchType">SearchType of the header.</param>
        private static void CreateHeader(ExcelWorksheet workSheet, int rowIndex, string sheetName, ICollection<SearchType> searchType)
        {
            GenerateHeader(workSheet, rowIndex, sheetName, 1);
            if (searchType is List<SearchType> headerName)
            {
                for (var i = 0; i < headerName.Count; i++)
                {
                    var j = i + 2;
                    GenerateHeader(workSheet, rowIndex, headerName[i].Name, j);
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
        private static void GenerateHeader(ExcelWorksheet workSheet, int rowIndex, string colName, int colIndex)
        {
            var cell = workSheet.Cells[rowIndex, colIndex];
            var width = colIndex == 2 ? 50 : 15;
            cell.Value = colName;
            cell.AutoFitColumns(colIndex == 1 ? 60 : width);

            cell.Style.HorizontalAlignment = (colIndex == 3 || colIndex == 5) ? ExcelHorizontalAlignment.Right : ExcelHorizontalAlignment.Left;
            cell.Style.Font.Bold = true;
        }

        #endregion
    }
}
