using LI.Core.Common.Constants.Report;
using LI.Model.BusinessModel.Reports;
using LI.Model.BusinessModel.Reports.Search;
using LI.Resources.Localization;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using SearchType = LI.Data.Entity.SearchType;

namespace LI.BusinessLayer.Report.Search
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
        /// <param name="request">The request.</param>
        /// <param name="exportReportData">The exportreport data.</param>
        /// <param name="searchType">The search type.</param>
        /// <returns>
        /// Returns the export data.
        /// </returns>
        public byte[] Export(SearchReportRequest request, ExportReport exportReportData, ICollection<SearchType> searchType)
        {
            if (request == null)
            {
                return new byte[0];
            }
            using (var package = new ExcelPackage())
            {
                SetWorkbookProperties(package);
                if (request.IsApplyUniqueUser)
                {
                    GetExportUniqueUserData(request, exportReportData, searchType, 1, package, false);
                    if (!string.IsNullOrWhiteSpace(request.ReportOption) && string.Equals(request.ReportOption, SearchReportGroup.PreviousYear, StringComparison.OrdinalIgnoreCase))
                    {
                        GetExportUniqueUserData(request, exportReportData, searchType, 2, package, true);
                    }
                }
                else
                {
                    SetExportData(request, exportReportData, searchType, 1, package, false);
                    if (!string.IsNullOrWhiteSpace(request.ReportOption) && string.Equals(request.ReportOption, SearchReportGroup.PreviousYear, StringComparison.OrdinalIgnoreCase))
                    {
                        SetExportData(request, exportReportData, searchType, 2, package, true);
                    }
                }
                return package.GetAsByteArray();
            }
        }

        /// <summary>
        /// Exports the frequent searches.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="exportReportData">The export report data.</param>
        /// <returns>
        /// Returns the export data.
        /// </returns>
        public byte[] ExportFrequentSearches(SearchReportRequest request, ExportReport exportReportData)
        {
            if (request == null)
            {
                return new byte[0];
            }
            using (var package = new ExcelPackage())
            {
                SetWorkbookProperties(package);
                SetExportData(exportReportData, package);
                return package.GetAsByteArray();
            }
        }

        /// <summary>
        /// Exports the search performance.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="exportReportData">The export report data.</param>
        /// <returns>
        /// Returns the export data.
        /// </returns>
        public byte[] ExportSearchPerformance(SearchReportRequest request, ExportReport exportReportData)
        {
            if (request == null)
            {
                return new byte[0];
            }
            using (var package = new ExcelPackage())
            {
                SetWorkbookProperties(package);
                SetExportDataForSearchPerformance(request, exportReportData, package, 1, false);
                if (!string.IsNullOrWhiteSpace(request.ReportOption) && string.Equals(request.ReportOption, SearchReportGroup.PreviousYear, StringComparison.OrdinalIgnoreCase))
                {
                    SetExportDataForSearchPerformance(request, exportReportData, package, 2, true);
                }
                return package.GetAsByteArray();
            }
        }

        /// <summary>
        /// Exports the total searches per segment.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="exportReportData">The export report data.</param>
        /// <returns>
        /// Returns the export data.
        /// </returns>
        public byte[] ExportTotalSearchesPerSegment(SearchReportRequest request, ExportReport exportReportData)
        {
            if (request == null)
            {
                return new byte[0];
            }
            using (var package = new ExcelPackage())
            {
                SetWorkbookProperties(package);
                SetExportDataForTotalSearchesPerSegment(exportReportData, package);
                return package.GetAsByteArray();
            }
        }

        /// <summary>
        /// Sets the export data.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="exportReportData">The export report data.</param>
        /// <param name="searchType">Type of the search.</param>
        /// <param name="series">The series.</param>
        /// <param name="package">The package.</param>
        /// <param name="isPreviousYearOption">if set to true it is previous year option.</param>
        private void SetExportData(SearchReportRequest request, ExportReport exportReportData, ICollection<SearchType> searchType, int series, ExcelPackage package, bool isPreviousYearOption)
        {
            ExcelWorksheet workSheet;
            const int rowIndex = 1;
            var headerName = string.Equals(request.ReportPeriod, Core.Solr.Field.AppUsageIndex.Year, StringComparison.Ordinal) ? GetReportPeriod(Core.Solr.Field.AppUsageIndex.Year) : string.Format(CultureInfo.InvariantCulture, "{0}-{1}", GetReportPeriod(Core.Solr.Field.AppUsageIndex.Year), GetReportPeriod(request.ReportPeriod));
            var searchTypeDetails = GetSearchTypeName(searchType);
            var sheetName = string.Format(CultureInfo.InvariantCulture, "{0}", isPreviousYearOption ? TextResourceManager.GetResource(TextResourceKeys.PreviousPeriod, UiCultureCode) : TextResourceManager.GetResource(TextResourceKeys.CurrentPeriod, UiCultureCode));
            workSheet = CreateSheet(package, sheetName, series);
            CreateHeader(workSheet, rowIndex, headerName, searchTypeDetails);
            if (!isPreviousYearOption)
            {
                if (exportReportData != null && exportReportData.ExportReportData.Any())
                {
                    CreateData(workSheet, rowIndex, exportReportData.ExportReportData, searchType);
                }
            }
            else
            {
                if (exportReportData != null && exportReportData.ExportPreviousYearReportData.Any())
                {
                    CreateData(workSheet, rowIndex, exportReportData.ExportPreviousYearReportData, searchType);
                }
            }
        }

        /// <summary>
        /// Sets the export data.
        /// </summary>
        /// <param name="exportReportData">The export report data.</param>
        /// <param name="package">The package.</param>
        private void SetExportData(ExportReport exportReportData, ExcelPackage package)
        {
            ExcelWorksheet workSheet;
            workSheet = CreateSheet(package, TextResourceManager.GetResource(TextResourceKeys.SearchReportFrequentSearchesHeaderText, UiCultureCode), 1);
            CreateHeader(workSheet, 1, TextResourceManager.GetResource(TextResourceKeys.SearchReportFrequentSearchesHeaderText, UiCultureCode), 1);
            CreateHeader(workSheet, 1, TextResourceManager.GetResource(TextResourceKeys.Count, UiCultureCode), 2);
            if (exportReportData != null && exportReportData.SearchData.Any())
            {
                CreateDataForFrequentSearches(workSheet, 1, exportReportData.SearchData);
            }
        }

        /// <summary>
        /// Gets the export unique user data.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="exportReportData">The export report data.</param>
        /// <param name="searchType">Type of the search.</param>
        /// <param name="i">The i.</param>
        /// <param name="package">The package.</param>
        /// <param name="isPreviousYearOption">if set to true it is previous year option.</param>>
        private void GetExportUniqueUserData(SearchReportRequest request, ExportReport exportReportData, ICollection<SearchType> searchType, int i, ExcelPackage package, bool isPreviousYearOption)
        {
            ExcelWorksheet workSheet;
            const int rowIndex = 1;
            var headerName = string.Equals(request.ReportPeriod, Core.Solr.Field.AppUsageIndex.Year, StringComparison.Ordinal) ? GetReportPeriod(Core.Solr.Field.AppUsageIndex.Year) : string.Format(CultureInfo.InvariantCulture, "{0}-{1}", GetReportPeriod(Core.Solr.Field.AppUsageIndex.Year), GetReportPeriod(request.ReportPeriod));
            var searchTypeDetails = GetSearchTypeName(searchType);
            var sheetName = string.Format(CultureInfo.InvariantCulture, "{0}", isPreviousYearOption ? TextResourceManager.GetResource(TextResourceKeys.PreviousPeriod, UiCultureCode) : TextResourceManager.GetResource(TextResourceKeys.CurrentPeriod, UiCultureCode));
            workSheet = CreateSheet(package, sheetName, i);
            CreateHeader(workSheet, rowIndex, headerName, searchTypeDetails);
            if (!isPreviousYearOption)
            {
                if (exportReportData != null && exportReportData.ExportUniqueUserData.Any())
                {
                    CreateData(workSheet, rowIndex, exportReportData.ExportUniqueUserData, searchType);
                }
            }
            else
            {
                if (exportReportData != null && exportReportData.ExportPreviousYearUniqueUserData.Any())
                {
                    CreateData(workSheet, rowIndex, exportReportData.ExportPreviousYearUniqueUserData, searchType);
                }
            }
        }

        /// <summary>
        /// Gets the name of the search type.
        /// </summary>
        /// <param name="searchType">Type of the search.</param>
        /// <returns>Returns search types</returns>
        private ICollection<SearchType> GetSearchTypeName(ICollection<SearchType> searchType)
        {
            var searchTypes = new List<SearchType>();
            foreach (var data in searchType)
            {
                var item = new SearchType
                {
                    SearchTypeID = data.SearchTypeID,
                    Name = GetHeaderBySearchType(data.SearchTypeID)
                };
                searchTypes.Add(item);
            }
            return searchTypes;
        }

        /// <summary>
        /// Gets the type of the header by search.
        /// </summary>
        /// <param name="searchTypeId">The search type identifier.</param>
        /// <returns>Returns search types </returns>
        public string GetHeaderBySearchType(decimal searchTypeId)
        {
            var headerDetails = new Dictionary<decimal, string>
            {
                {1,  TextResourceManager.GetResource(TextResourceKeys.ApplicationUsageExportReportSearchesSimpleSearch, UiCultureCode) },
                {22, TextResourceManager.GetResource(TextResourceKeys.ApplicationUsageExportReportSearchesAdvancedSearch, UiCultureCode)},
                {52, TextResourceManager.GetResource(TextResourceKeys.ApplicationUsageExportReportReferencesReferencesSearch, UiCultureCode)}
            };
            return searchTypeId > 0 ? headerDetails[searchTypeId] : string.Empty;
        }

        /// <summary>
        /// Sets the workbook properties.
        /// </summary>
        /// <param name="package">The package.</param>
        private static void SetWorkbookProperties(ExcelPackage package)
        {
            package.Workbook.Properties.Author = Core.Common.Constants.Export.FileAuthor;
            package.Workbook.Properties.Title = "Search Report";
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
                    j++;
                    if (!export.TotalSearchTypes.ContainsKey(item.Name)) continue;
                    workSheet.Cells[rowIndex, j].Value = export.TotalSearchTypes[item.Name];
                }
                cell.Style.WrapText = true;
                rowIndex++;
            }
        }

        /// <summary>
        /// Sets the export data for search performance.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="exportReportData">The export report data.</param>
        /// <param name="package">The package.</param>
        /// <param name="series">The series.</param>
        /// <param name="isPreviousYearOption">if set to true it is previous year option.</param>
        private void SetExportDataForSearchPerformance(SearchReportRequest request, ExportReport exportReportData, ExcelPackage package, int series, bool isPreviousYearOption)
        {
            ExcelWorksheet workSheet;
            var headerName = string.Equals(request.ReportPeriod, Core.Solr.Field.AppUsageIndex.Year, StringComparison.Ordinal) ? GetReportPeriod(Core.Solr.Field.AppUsageIndex.Year) : string.Format(CultureInfo.InvariantCulture, "{0}-{1}", GetReportPeriod(Core.Solr.Field.AppUsageIndex.Year), GetReportPeriod(request.ReportPeriod));
            var sheetName = string.Format(CultureInfo.InvariantCulture, "{0}", isPreviousYearOption ? TextResourceManager.GetResource(TextResourceKeys.PreviousPeriod, UiCultureCode) : TextResourceManager.GetResource(TextResourceKeys.CurrentPeriod, UiCultureCode));
            workSheet = CreateSheet(package, sheetName, series);
            CreateHeader(workSheet, 1, headerName, 1);
            CreateHeader(workSheet, 1, TextResourceManager.GetResource(TextResourceKeys.Count, UiCultureCode), 2);
            if (!isPreviousYearOption)
            {
                if (exportReportData != null && exportReportData.ExportChartData.Any())
                {
                    CreateDataForSearchPerformance(workSheet, 1, exportReportData.ExportChartData);
                }
            }
            else
            {
                if (exportReportData != null && exportReportData.PreviousYearExportChartData.Any())
                {
                    CreateDataForSearchPerformance(workSheet, 1, exportReportData.PreviousYearExportChartData);
                }
            }

        }

        /// <summary>
        /// Creates the data for search performance.
        /// </summary>
        /// <param name="workSheet">The work sheet.</param>
        /// <param name="rowIndex">Index of the row.</param>
        /// <param name="exportDatas">The export datas.</param>
        private static void CreateDataForSearchPerformance(ExcelWorksheet workSheet, int rowIndex, ICollection<ChartData> exportDatas)
        {
            rowIndex++;
            foreach (var export in exportDatas)
            {
                var cell = workSheet.Cells[rowIndex, 1];
                cell.Value = export.Name;
                cell[rowIndex, 2].Value = export.Count;
                cell.Style.WrapText = true;
                rowIndex++;
            }
        }

        /// <summary>
        /// Creates the data for frequent searches.
        /// </summary>
        /// <param name="workSheet">The work sheet.</param>
        /// <param name="rowIndex">Index of the row.</param>
        /// <param name="exportDatas">The export datas.</param>
        private static void CreateDataForFrequentSearches(ExcelWorksheet workSheet, int rowIndex, ICollection<SearchData> exportDatas)
        {
            rowIndex++;
            foreach (var export in exportDatas)
            {
                var cell = workSheet.Cells[rowIndex, 1];
                cell.Value = export.SearchText;
                cell[rowIndex, 2].Value = export.Count;
                cell.Style.WrapText = true;
                rowIndex++;
            }
        }

        /// <summary>
        /// Sets the export data for total searches per segment.
        /// </summary>
        /// <param name="exportReportData">The export report data.</param>
        /// <param name="package">The package.</param>
        private void SetExportDataForTotalSearchesPerSegment(ExportReport exportReportData, ExcelPackage package)
        {
            ExcelWorksheet workSheet;

            workSheet = CreateSheet(package, TextResourceManager.GetResource(TextResourceKeys.SearchReportTotalSearchSegmentFilterHeaderText, UiCultureCode), 1);
            CreateHeader(workSheet, 1, TextResourceManager.GetResource(TextResourceKeys.SearchReportTotalSearchSegmentFilterHeaderText, UiCultureCode), 1);
            CreateHeader(workSheet, 1, TextResourceManager.GetResource(TextResourceKeys.Count, UiCultureCode), 2);
            if (exportReportData != null && exportReportData.ExportSegmentChartData.Any())
            {
                CreateDataForTotalSearchesPerSegment(workSheet, 1, exportReportData.ExportSegmentChartData);
            }
        }

        /// <summary>
        /// Creates the data for total searches per segment.
        /// </summary>
        /// <param name="workSheet">The work sheet.</param>
        /// <param name="rowIndex">Index of the row.</param>
        /// <param name="exportDatas">The export datas.</param>
        private static void CreateDataForTotalSearchesPerSegment(ExcelWorksheet workSheet, int rowIndex, ICollection<SegmentChartData> exportDatas)
        {
            rowIndex++;
            foreach (var export in exportDatas)
            {
                var cell = workSheet.Cells[rowIndex, 1];
                cell.Value = export.Name;
                cell[rowIndex, 2].Value = export.Count;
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
        /// Creates the header for frequent searches.
        /// </summary>
        /// <param name="workSheet">The work sheet.</param>
        /// <param name="rowIndex">Index of the row.</param>
        /// <param name="sheetName">Name of the sheet.</param>
        /// <param name="colIndex">Index of the col.</param>
        private static void CreateHeader(ExcelWorksheet workSheet, int rowIndex, string sheetName, int colIndex)
        {
            GenerateHeader(workSheet, rowIndex, sheetName, colIndex);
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

        /// <summary>
        /// Gets the report period.
        /// </summary>
        /// <param name="reportPeriod">The report period.</param>
        /// <returns>
        /// Returns the report period.
        /// </returns>
        private string GetReportPeriod(string reportPeriod)
        {
            if (string.Equals(reportPeriod, Core.Solr.Field.AppUsageIndex.Week, StringComparison.Ordinal))
            {
                return TextResourceManager.GetResource(TextResourceKeys.ReportPeriodWeek, UiCultureCode);
            }
            else if (string.Equals(reportPeriod, Core.Solr.Field.AppUsageIndex.Month, StringComparison.Ordinal))
            {
                return TextResourceManager.GetResource(TextResourceKeys.ReportPeriodMonth, UiCultureCode);
            }
            else
            {
                return string.Equals(reportPeriod, Core.Solr.Field.AppUsageIndex.Quarter, StringComparison.Ordinal)
                    ? TextResourceManager.GetResource(TextResourceKeys.ReportPeriodQuarter, UiCultureCode)
                    : TextResourceManager.GetResource(TextResourceKeys.ReportPeriodYear, UiCultureCode);
            }
        }

        #endregion
    }
}