using LI.Data.Entity.DTO;
using LI.Data.Repository.Company;
using LI.Resources.Localization;
using OfficeOpenXml;
using System.Collections.Generic;

namespace LI.BusinessLayer.Company
{
    /// <summary>
    /// Export invoice report provider class
    /// </summary>
    public class ExportInvoiceReportProvider : BusinessBase, IExportInvoiceReportProvider
    {
        #region Member variables

        /// <summary>
        /// The access rights detail repository
        /// </summary>
        private readonly IAccessRightsDetailRepository _accessRightsDetailRepository;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="ExportInvoiceReportProvider"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="accessRightsDetailRepository">The access rights detail repository.</param>
        public ExportInvoiceReportProvider(string subSiteCode, IAccessRightsDetailRepository accessRightsDetailRepository)
        {
            _accessRightsDetailRepository = accessRightsDetailRepository;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Exports invoices in bytes.
        /// </summary>
        /// <returns>
        /// Byte array of invoices
        /// </returns>
        public byte[] Export()
        {
            byte[] reportData = null;
            var reportList = _accessRightsDetailRepository.GetInvoiceReportData(null, null);
            if (reportList != null)
            {
                using (var package = new ExcelPackage())
                {
                    SetWorkbookProperties(package, UiCultureCode);
                    var workSheet = CreateSheet(package, TextResourceManager.GetResource(TextResourceKeys.ExportInvoiceReportName, UiCultureCode));
                    const int rowIndex = 1;
                    CreateHeader(workSheet, rowIndex, UiCultureCode);
                    if (reportList.Count > 0)
                    {
                        CreateData(workSheet, rowIndex, reportList);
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
            package.Workbook.Properties.Title = TextResourceManager.GetResource(TextResourceKeys.ExportInvoiceReportName, uiCultureCode);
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
            GenerateHeader(workSheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.ExportInvoiceReportCustomerHeader, uiCultureCode), 1);
            GenerateHeader(workSheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.ExportInvoiceReportPublisherHeader, uiCultureCode), 2);
            GenerateHeader(workSheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.ExportInvoiceReportBillingMethodHeader, uiCultureCode), 3);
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
            cell.AutoFitColumns(colIndex == 1 ? 50 : 40);
            cell.Style.Font.Bold = true;
        }

        /// <summary>
        /// Creates the data.
        /// </summary>
        /// <param name="workSheet">The work sheet.</param>
        /// <param name="rowIndex">Index of the row.</param>
        /// <param name="invoices">The invoices.</param>
        private static void CreateData(ExcelWorksheet workSheet, int rowIndex, IEnumerable<AccessRightDetailDTO> invoices)
        {
            rowIndex++;
            foreach (var invoice in invoices)
            {
                // Adding Data into rows
                var cell = workSheet.Cells[rowIndex, 1];
                var cell3 = workSheet.Cells[rowIndex, 2];
                var cell4 = workSheet.Cells[rowIndex, 3];
                cell.Value = invoice.CompanyName;
                cell3.Value = invoice.PublisherName;
                cell4.Value = invoice.InvoicingMethod;
                rowIndex++;
            }
        }
        #endregion

    }
}
