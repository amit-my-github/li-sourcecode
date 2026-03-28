using LI.Core.Common.Constants;
using LI.Core.Globalization;
using LI.Model.BusinessModel.Reports.AuditTrail;
using LI.Resources.Localization;
using OfficeOpenXml;
using System;
using System.Collections.Generic;
using System.Linq;

namespace LI.BusinessLayer.Report.AuditTrail
{
    /// <summary>
    /// Exporter class
    /// </summary>
    public class Exporter : BusinessBase, IExporter
    {
        #region Member variables

        /// <summary>
        /// The report provider
        /// </summary>
        private readonly IReportProvider _reportProvider;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="Exporter"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="reportProvider">The report provider.</param>
        public Exporter(string subSiteCode, IReportProvider reportProvider)
        {
            _reportProvider = reportProvider;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Exports the byte array of audit trails.
        /// </summary>
        /// <param name="auditTrailRequest">The audit trail request.</param>
        /// <returns>
        /// Byte array of audit trails
        /// </returns>
        public byte[] Export(AuditTrailRequest auditTrailRequest)
        {
            byte[] reportData = null;
            var reportList = _reportProvider.GetAuditTrailsForExport(auditTrailRequest);
            if (reportList != null)
            {
                using (var package = new ExcelPackage())
                {
                    SetWorkbookProperties(package, UiCultureCode);
                    var workSheet = CreateSheet(package, TextResourceManager.GetResource(TextResourceKeys.AuditTrailExportReportSheetName, UiCultureCode));
                    const int rowIndex = 1;
                    CreateHeader(workSheet, rowIndex, UiCultureCode);
                    if (reportList.AuditTrails.Any())
                    {
                        CreateData(workSheet, rowIndex, reportList.AuditTrails, UiCultureCode);
                    }
                    reportData = package.GetAsByteArray();
                }
            }
            return reportData;
        }

        /// <summary>
        /// Sets the workbook properties.
        /// </summary>
        /// <param name="package">The package.</param>
        /// <param name="uiCultureCode">The UI culture code.</param>
        private static void SetWorkbookProperties(ExcelPackage package, string uiCultureCode)
        {

            package.Workbook.Properties.Author = Core.Common.Constants.Export.FileAuthor;
            package.Workbook.Properties.Title = TextResourceManager.GetResource(TextResourceKeys.AuditTrailExportReportTitle, uiCultureCode);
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
            var workSheet = package.Workbook.Worksheets[1];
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
            GenerateHeader(workSheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.AuditTrailExportReportAdminHeader, uiCultureCode), 1);
            GenerateHeader(workSheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.AuditTrailExportReportAdminCompanyHeader, uiCultureCode), 2);
            GenerateHeader(workSheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.AuditTrailExportReportActionHeader, uiCultureCode), 3);
            GenerateHeader(workSheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.AuditTrailExportReportDateHeader, uiCultureCode), 4);
        }

        /// <summary>
        /// Generates the header.
        /// </summary>
        /// <param name="workSheet">The workSheet.</param>
        /// <param name="rowIndex">Index of the row.</param>
        /// <param name="columnName">Name of the column.</param>
        /// <param name="columnIndex">Index of the column.</param>
        private static void GenerateHeader(ExcelWorksheet workSheet, int rowIndex, string columnName, int columnIndex)
        {
            var cell = workSheet.Cells[rowIndex, columnIndex];
            cell.Value = columnName;
            cell.AutoFitColumns(columnIndex == 3 ? 60 : 40);
            cell.Style.Font.Bold = true;
        }

        /// <summary>
        /// Creates the data.
        /// </summary>
        /// <param name="workSheet">The work sheet.</param>
        /// <param name="rowIndex">Index of the row.</param>
        /// <param name="auditTrailItems">The audit trail items.</param>
        /// <param name="uiCultureCode">The UI culture code.</param>
        private static void CreateData(ExcelWorksheet workSheet, int rowIndex, IEnumerable<AuditTrailItem> auditTrailItems, string uiCultureCode)
        {
            rowIndex++;
            foreach (var auditTrail in auditTrailItems)
            {
                // Adding Data into rows
                var cell = workSheet.Cells[rowIndex, 1];
                var cell2 = workSheet.Cells[rowIndex, 2];
                var cell3 = workSheet.Cells[rowIndex, 3];
                var cell4 = workSheet.Cells[rowIndex, 4];
                cell.Value = auditTrail.AdminName;
                cell2.Value = auditTrail.AdminCompanyName;
                if (auditTrail.ChangedMade != null)
                {
                    cell3.Value = auditTrail.ChangedMade.Replace(TextSymbol.Linefeed, Environment.NewLine);
                }
                if (auditTrail.Timestamp != null) cell4.Value = CultureHelper.GetLongDateTime(uiCultureCode, auditTrail.Timestamp.Value);
                rowIndex++;
            }
        }

        #endregion
    }
}
