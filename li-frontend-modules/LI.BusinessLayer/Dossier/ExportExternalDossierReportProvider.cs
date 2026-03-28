using LI.Model.BusinessModel.Reports.Dossier;
using LI.Resources.Localization;
using OfficeOpenXml;
using System.Collections.Generic;
using System.Linq;

namespace LI.BusinessLayer.Dossier
{
    /// <summary>
    /// Export external dossier report provider class
    /// </summary>
    public class ExportExternalDossierReportProvider : BusinessBase, IExportExternalDossierReportProvider
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="ExportDossierReportProvider"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        public ExportExternalDossierReportProvider(string subSiteCode)
        {
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Exports the specified report response.
        /// </summary>
        /// <param name="dossiersData">The report response.</param>
        /// <param name="reportHeader">The report header.</param>
        /// <returns>
        /// Byte array of dossiers.
        /// </returns>
        public byte[] Export(ExternalDossierReportResponse dossiersData, List<string> reportHeader)
        {
            using (var package = new ExcelPackage())
            {
                SetWorkbookProperties(package, UiCultureCode);
                var workSheet = CreateSheet(package, TextResourceManager.GetResource(TextResourceKeys.ExportExternalDossierReportName, UiCultureCode));
                const int rowIndex = 1;
                CreateHeader(workSheet, rowIndex, reportHeader);
                if (dossiersData != null && dossiersData.Dossiers != null && dossiersData.Dossiers.Any())
                {
                    CreateData(workSheet, rowIndex, dossiersData.Dossiers);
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
            package.Workbook.Properties.Title = TextResourceManager.GetResource(TextResourceKeys.ExportExternalDossierReportName, uiCultureCode);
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
        /// <param name="reportHeader">The report header.</param>
        private static void CreateHeader(ExcelWorksheet workSheet, int rowIndex, IEnumerable<string> reportHeader)
        {
            int i = 1;
            foreach (var item in reportHeader)
            {
                GenerateHeader(workSheet, rowIndex, item, i);
                i++;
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
            cell.Style.Font.Bold = true;
        }

        /// <summary>
        /// Creates the data.
        /// </summary>
        /// <param name="workSheet">The workSheet.</param>
        /// <param name="rowIndex">Index of the row.</param>
        /// <param name="dossiers">The dossiers.</param>
        private static void CreateData(ExcelWorksheet workSheet, int rowIndex, IEnumerable<ExternalDossierReport> dossiers)
        {
            rowIndex++;
            foreach (var dossier in dossiers)
            {
                if (!string.IsNullOrWhiteSpace(dossier.DossierName))
                {
                    var cell = workSheet.Cells[rowIndex, 1];
                    cell.Value = dossier.DossierName;
                    cell.Style.WrapText = true;
                }
                if (!string.IsNullOrWhiteSpace(dossier.Owner))
                {
                    var cell2 = workSheet.Cells[rowIndex, 2];
                    cell2.Value = dossier.Owner;
                    cell2.Style.WrapText = true;
                }
                if (!string.IsNullOrWhiteSpace(dossier.SharedUserEmail))
                {
                    var cell3 = workSheet.Cells[rowIndex, 3];
                    cell3.Value = dossier.SharedUserEmail;
                    cell3.Style.WrapText = true;
                }
                if (!string.IsNullOrWhiteSpace(dossier.ApprovalStatus))
                {
                    var cell4 = workSheet.Cells[rowIndex, 4];
                    cell4.Value = dossier.ApprovalStatus;
                    cell4.Style.WrapText = true;
                }
                if (!string.IsNullOrWhiteSpace(dossier.CompanyName))
                {
                    var cell5 = workSheet.Cells[rowIndex, 5];
                    cell5.Value = dossier.CompanyName;
                    cell5.Style.WrapText = true;
                }
                rowIndex++;
            }
        }

        #endregion
    }
}