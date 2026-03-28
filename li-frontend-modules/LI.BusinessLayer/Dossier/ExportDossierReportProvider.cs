using LI.BusinessLayer.Report;
using LI.Core.Globalization;
using LI.Model.BusinessModel.Reports.Dossier;
using LI.Resources.Localization;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using System.Collections.Generic;
using System.Linq;

namespace LI.BusinessLayer.Dossier
{
    /// <summary>
    /// Export dossier report provider class
    /// </summary>
    public class ExportDossierReportProvider : BusinessBase, IExportDossierReportProvider
    {

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="ExportDossierReportProvider"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        public ExportDossierReportProvider(string subSiteCode)
        {
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Exports the specified report response.
        /// </summary>
        /// <param name="dossiersData">The report response.</param>
        /// <returns>
        /// Byte array of dossiers.
        /// </returns>
        public byte[] Export(ReportResponse dossiersData)
        {
            using (var package = new ExcelPackage())
            {
                SetWorkbookProperties(package, UiCultureCode);
                var workSheet = CreateSheet(package, TextResourceManager.GetResource(TextResourceKeys.ExportDossierReportReportName, UiCultureCode));
                const int rowIndex = 1;
                CreateHeader(workSheet, rowIndex, UiCultureCode);
                if (dossiersData != null && dossiersData.Dossiers != null && dossiersData.Dossiers.Any())
                {
                    CreateData(workSheet, rowIndex, dossiersData.Dossiers, UiCultureCode);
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
            package.Workbook.Properties.Title = TextResourceManager.GetResource(TextResourceKeys.ExportDossierReportReportName, uiCultureCode);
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
            GenerateHeader(workSheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.ExportDossierReportDossierNameHeader, uiCultureCode), 1);
            GenerateHeader(workSheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.ExportDossierReportOwnerNameHeader, uiCultureCode), 2);
            GenerateHeader(workSheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.ExportDossierReportDocumentsHeader, uiCultureCode), 3);
            GenerateHeader(workSheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.ExportDossierReportTypeHeader, uiCultureCode), 4);
            GenerateHeader(workSheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.ExportDossierReportSharedWithHeader, uiCultureCode), 5);
            GenerateHeader(workSheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.ExportDossierReportLastUpdateHeader, uiCultureCode), 6);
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
        /// Creates the data.
        /// </summary>
        /// <param name="workSheet">The workSheet.</param>
        /// <param name="rowIndex">Index of the row.</param>
        /// <param name="dossiers">The dossiers.</param>
        /// <param name="uiCultureCode">The UI culture code.</param>
        private static void CreateData(ExcelWorksheet workSheet, int rowIndex, IEnumerable<DossierReport> dossiers, string uiCultureCode)
        {
            rowIndex++;

            foreach (var dossier in dossiers)
            {
                // Adding Data into rows
                var cell = workSheet.Cells[rowIndex, 1];
                var cell2 = workSheet.Cells[rowIndex, 2];
                var cell3 = workSheet.Cells[rowIndex, 3];
                var cell4 = workSheet.Cells[rowIndex, 4];
                var cell5 = workSheet.Cells[rowIndex, 5];
                var cell6 = workSheet.Cells[rowIndex, 6];

                cell.Value = dossier.Name;
                cell2.Value = dossier.Owner;
                cell3.Value = dossier.TotalDocuments;
                cell4.Value = !string.IsNullOrWhiteSpace(dossier.SharingType) ? ReportUtility.ParseSharingType(dossier.SharingType, uiCultureCode) : string.Empty;
                cell5.Value = dossier.SharedUserCount;
                cell6.Value = dossier.LastChangedDate.HasValue ? CultureHelper.GetShortDate(uiCultureCode, dossier.LastChangedDate.Value) : string.Empty;

                cell.Style.WrapText = true;
                cell2.Style.WrapText = true;

                rowIndex++;
            }
        }

       

        #endregion
    }
}
