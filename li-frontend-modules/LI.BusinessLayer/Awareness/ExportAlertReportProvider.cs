using LI.BusinessLayer.Report;
using LI.Core.Globalization;
using LI.Model.BusinessModel.Reports.Alert;
using LI.Resources.Localization;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using System.Collections.Generic;
using System.Linq;

namespace LI.BusinessLayer.Awareness
{
    /// <summary>
    /// Export alert report provider class
    /// </summary>
    public class ExportAlertReportProvider : BusinessBase, IExportAlertReportProvider
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="ExportAlertReportProvider"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        public ExportAlertReportProvider(string subSiteCode)
        {
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Exports the specified report request.
        /// </summary>
        /// <param name="reportResponse">The report request.</param>
        /// <returns>
        /// Byte array of alerts.
        /// </returns>
        public byte[] Export(ReportResponse reportResponse)
        {
            using (var package = new ExcelPackage())
            {
                SetWorkbookProperties(package, UiCultureCode);
                var workSheet = CreateSheet(package, TextResourceManager.GetResource(TextResourceKeys.ExportAlertOverviewReportName, UiCultureCode));

                const int rowIndex = 1;
                CreateHeader(workSheet, rowIndex, UiCultureCode);
                if (reportResponse != null && reportResponse.Alerts != null && reportResponse.Alerts.Any())
                {
                    CreateData(workSheet, rowIndex, reportResponse.Alerts, UiCultureCode);
                }
                return package.GetAsByteArray();
            }
        }

        /// <summary>
        /// Sets the workbook properties.
        /// </summary>
        /// <param name="package">The package.</param>
        /// <param name="uiCultureCode">The UI culture code.</param>
        private static void SetWorkbookProperties(ExcelPackage package, string uiCultureCode)
        {
            package.Workbook.Properties.Author = Core.Common.Constants.Export.FileAuthor;
            package.Workbook.Properties.Title = TextResourceManager.GetResource(TextResourceKeys.ExportAlertOverviewReportName, uiCultureCode);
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
            ExcelWorksheet workSheet = package.Workbook.Worksheets[1];
            workSheet.Name = sheetName;
            workSheet.Cells.Style.Font.Size = 11;
            workSheet.Cells.Style.Font.Name = "Calibri";
            return workSheet;
        }

        /// <summary>
        /// Creates the header.
        /// </summary>
        /// <param name="workSheet">The workSheet.</param>
        /// <param name="rowIndex">Index of the row.</param>
        /// <param name="uiCultureCode">The UI culture code.</param>
        private static void CreateHeader(ExcelWorksheet workSheet, int rowIndex, string uiCultureCode)
        {
            GenerateHeader(workSheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.ExportAlertReportIdHeader, uiCultureCode), 1, 15);
            GenerateHeader(workSheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.ExportAlertReportDepartmentHeader, uiCultureCode), 2, 15);
            GenerateHeader(workSheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.ExportAlertReportOwnerHeader, uiCultureCode), 3, 40);
            GenerateHeader(workSheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.ExportAlertReportAlertNameHeader, uiCultureCode), 4, 50);
            GenerateHeader(workSheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.ExportAlertReportSharedWithHeader, uiCultureCode), 5, 15);
            GenerateHeader(workSheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.ExportAlertReportTypeHeader, uiCultureCode), 6, 15);
            GenerateHeader(workSheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.ExportAlertReportLatestUpdateHeader, uiCultureCode), 7, 15);
            GenerateHeader(workSheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.ExportAlertReportActiveHeader, uiCultureCode), 8, 15);
            GenerateHeader(workSheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.ExportAlertReportStatusHeader, uiCultureCode), 9, 15);
            GenerateHeader(workSheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.ExportAlertReportSiteHeader, uiCultureCode), 10, 15);
        }

        /// <summary>
        /// Generates the header.
        /// </summary>
        /// <param name="workSheet">The workSheet.</param>
        /// <param name="rowIndex">Index of the row.</param>
        /// <param name="colName">Name of the col.</param>
        /// <param name="colIndex">Index of the col.</param>
        /// <param name="minimumWidth">The minimum width.</param>
        private static void GenerateHeader(ExcelWorksheet workSheet, int rowIndex, string colName, int colIndex, int minimumWidth)
        {
            var cell = workSheet.Cells[rowIndex, colIndex];
            cell.Value = colName;
            cell.AutoFitColumns(minimumWidth);
            cell.Style.HorizontalAlignment = (colIndex == 1 || colIndex == 5) ? ExcelHorizontalAlignment.Right : ExcelHorizontalAlignment.Left;
            cell.Style.Font.Bold = true;
        }

        /// <summary>
        /// Creates the data.
        /// </summary>
        /// <param name="workSheet">The workSheet.</param>
        /// <param name="rowIndex">Index of the row.</param>
        /// <param name="alerts">The alerts.</param>
        /// <param name="uiCultureCode">The UI culture code.</param>
        private static void CreateData(ExcelWorksheet workSheet, int rowIndex, IEnumerable<AlertReport> alerts, string uiCultureCode)
        {
            rowIndex++;

            foreach (var alert in alerts)
            {
                // Adding Data into rows
                var cell = workSheet.Cells[rowIndex, 1];
                var cell2 = workSheet.Cells[rowIndex, 2];
                var cell3 = workSheet.Cells[rowIndex, 3];
                var cell4 = workSheet.Cells[rowIndex, 4];
                var cell5 = workSheet.Cells[rowIndex, 5];
                var cell6 = workSheet.Cells[rowIndex, 6];
                var cell7 = workSheet.Cells[rowIndex, 7];
                var cell8 = workSheet.Cells[rowIndex, 8];
                var cell9 = workSheet.Cells[rowIndex, 9];
                var cell10 = workSheet.Cells[rowIndex, 10];

                cell.Value = alert.Id;
                cell2.Value = string.IsNullOrWhiteSpace(alert.Department) ? TextResourceManager.GetResource(TextResourceKeys.None, uiCultureCode) : alert.Department;
                cell3.Value = alert.FullName;
                cell4.Value = alert.Name;
                cell5.Value = alert.TotalSharedDocuments;
                cell6.Value = !string.IsNullOrWhiteSpace(alert.SharingType) ? ReportUtility.ParseSharingType(alert.SharingType, uiCultureCode) : string.Empty;
                cell7.Value = alert.CriteriaModifiedOn.HasValue ? CultureHelper.GetShortDate(uiCultureCode, alert.CriteriaModifiedOn.Value) : CultureHelper.GetShortDate(uiCultureCode, alert.DateCreated);
                cell8.Value = alert.Active ? TextResourceManager.GetResource(TextResourceKeys.Yes, uiCultureCode) : TextResourceManager.GetResource(TextResourceKeys.No, uiCultureCode);
                cell9.Value = alert.Status;
                cell10.Value = alert.Site;

                cell3.Style.WrapText = true;
                cell4.Style.WrapText = true;

                rowIndex++;
            }
        }

        #endregion
    }
}
