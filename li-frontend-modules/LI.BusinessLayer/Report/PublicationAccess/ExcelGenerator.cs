using LI.Core.Globalization;
using LI.Resources.Localization;
using OfficeOpenXml;
using System.Collections.Generic;

namespace LI.BusinessLayer.Report.PublicationAccess
{
    /// <summary>
    /// Excel generator class
    /// </summary>
    public class ExcelGenerator : BusinessBase, IExcelGenerator
    {
        #region Member variables

        /// <summary>
        /// The is publisher admin request
        /// </summary>
        private bool _isPublisherAdminRequest;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the ExcelGenerator class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        public ExcelGenerator(string subSiteCode)
        {
            SubSiteCode = subSiteCode;
            _isPublisherAdminRequest = false;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Exports the report.
        /// </summary>
        /// <param name="exportReportData">The export report data.</param>
        /// <returns>
        /// Returns report data
        /// </returns>
        public byte[] Export(ExportReportData exportReportData)
        {
            _isPublisherAdminRequest = false;
            using (var package = new ExcelPackage())
            {
                _isPublisherAdminRequest = exportReportData.IsPublisherAdminRequest;
                SetWorkbookProperties(package, UiCultureCode);
                SetExportData(exportReportData, package, UiCultureCode);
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
            package.Workbook.Properties.Title = TextResourceManager.GetResource(TextResourceKeys.PublicationAccessReportName, uiCultureCode);
        }

        /// <summary>
        /// Sets the export data.
        /// </summary>
        /// <param name="exportReportData">The export report data.</param>
        /// <param name="package">The package.</param>
        /// <param name="uiCultureCode">The UI culture code.</param>
        private void SetExportData(ExportReportData exportReportData, ExcelPackage package, string uiCultureCode)
        {
            ExcelWorksheet paidPublicationWorkSheet = CreateSheet(package, TextResourceManager.GetResource(TextResourceKeys.PublicationAccessReportPaidSheetName, uiCultureCode));
            CreatePaidPublicationSheetHeader(paidPublicationWorkSheet, uiCultureCode);
            if (exportReportData != null)
            {
                if (exportReportData.PaidPublicationAccessDetail.Count > 0)
                {
                    CreatePaidPublicationSheetData(paidPublicationWorkSheet, exportReportData.PaidPublicationAccessDetail);
                }
                if (!_isPublisherAdminRequest)
                {
                    ExcelWorksheet freePublicationWorkSheet = CreateSheet(package, TextResourceManager.GetResource(TextResourceKeys.PublicationAccessReportFreeSheetName, uiCultureCode));
                    CreateFreePublicationSheetHeader(freePublicationWorkSheet, uiCultureCode);
                    if (exportReportData.FreePublicationAccessDetail.Count > 0)
                    {
                        CreateFreePublicationSheetData(freePublicationWorkSheet, exportReportData.FreePublicationAccessDetail);
                    }
                }
            }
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
            ExcelWorksheet workSheet = package.Workbook.Worksheets[sheetName];
            workSheet.Name = sheetName;
            workSheet.Cells.Style.Font.Size = 11;
            workSheet.Cells.Style.Font.Name = "Calibri";
            return workSheet;
        }

        /// <summary>
        /// Creates the paid publication sheet header.
        /// </summary>
        /// <param name="workSheet">The work sheet.</param>
        /// <param name="uiCultureCode">The UI culture code.</param>
        private void CreatePaidPublicationSheetHeader(ExcelWorksheet workSheet, string uiCultureCode)
        {
            GenerateHeader(workSheet, TextResourceManager.GetResource(TextResourceKeys.PublicationAccessReportPublisherHeader, uiCultureCode), 1);
            GenerateHeader(workSheet, TextResourceManager.GetResource(TextResourceKeys.PublicationAccessReportPublisherContractHeader, uiCultureCode), 2);
            GenerateHeader(workSheet, TextResourceManager.GetResource(TextResourceKeys.PublicationAccessReportPublicationHeader, uiCultureCode), 3);
            GenerateHeader(workSheet, TextResourceManager.GetResource(TextResourceKeys.PublicationAccessReportDisplayCodeHeader, uiCultureCode), 4);
            GenerateHeader(workSheet, TextResourceManager.GetResource(TextResourceKeys.PublicationAccessReportCustomerHeader, uiCultureCode), 5);
            GenerateHeader(workSheet, TextResourceManager.GetResource(TextResourceKeys.PublicationAccessReportPublicationTitleContractExpiredOn, uiCultureCode), 6);
            if (!_isPublisherAdminRequest)
            {
                GenerateHeader(workSheet, TextResourceManager.GetResource(TextResourceKeys.PublicationAccessReportContractHeader, uiCultureCode), 7);
            }
        }



        /// <summary>
        /// Creates the free publication sheet header.
        /// </summary>
        /// <param name="workSheet">The work sheet.</param>
        /// <param name="uiCultureCode">The UI culture code.</param>
        private static void CreateFreePublicationSheetHeader(ExcelWorksheet workSheet, string uiCultureCode)
        {
            GenerateHeader(workSheet, TextResourceManager.GetResource(TextResourceKeys.PublicationAccessReportPublisherHeader, uiCultureCode), 1);
            GenerateHeader(workSheet, TextResourceManager.GetResource(TextResourceKeys.PublicationAccessReportPublicationHeader, uiCultureCode), 2);
            GenerateHeader(workSheet, TextResourceManager.GetResource(TextResourceKeys.PublicationAccessReportDisplayCodeHeader, uiCultureCode), 3);
            GenerateHeader(workSheet, TextResourceManager.GetResource(TextResourceKeys.PublicationAccessReportCustomerHeader, uiCultureCode), 4);
            GenerateHeader(workSheet, TextResourceManager.GetResource(TextResourceKeys.PublicationAccessReportAccessHeader, uiCultureCode), 5);
            GenerateHeader(workSheet, TextResourceManager.GetResource(TextResourceKeys.PublicationAccessReportContractHeader, uiCultureCode), 6);
        }

        /// <summary>
        /// Generates the header.
        /// </summary>
        /// <param name="workSheet">The work sheet.</param>
        /// <param name="columnName">Name of the column.</param>
        /// <param name="columnIndex">Index of the column.</param>
        private static void GenerateHeader(ExcelWorksheet workSheet, string columnName, int columnIndex)
        {
            var cell = workSheet.Cells[1, columnIndex];
            cell.Value = columnName;
            cell.Style.Font.Bold = true;
        }

        /// <summary>
        /// Creates the paid publication sheet data.
        /// </summary>
        /// <param name="workSheet">The work sheet.</param>
        /// <param name="exportData">The export data.</param>
        private void CreatePaidPublicationSheetData(ExcelWorksheet workSheet, IEnumerable<PublicationAccessDetail> exportData)
        {
            var rowIndex = 2;
            foreach (var exportItem in exportData)
            {
                workSheet.Cells[rowIndex, 1].Value = exportItem.PublisherName;
                workSheet.Cells[rowIndex, 2].Value = exportItem.PublisherContract;
                workSheet.Cells[rowIndex, 3].Value = exportItem.PublicationTitleName;
                workSheet.Cells[rowIndex, 4].Value = exportItem.DisplayCode;
                workSheet.Cells[rowIndex, 5].Value = exportItem.CompanyName;
                workSheet.Cells[rowIndex, 6].Value = exportItem.PublisherContractEndDate.HasValue ? CultureHelper.GetShortDate(UiCultureCode, exportItem.PublisherContractEndDate.Value) : string.Empty;
                if (!_isPublisherAdminRequest)
                {
                    workSheet.Cells[rowIndex, 7].Value = exportItem.Contract;
                }
                rowIndex++;
            }
        }

        /// <summary>
        /// Creates the free publication sheet data.
        /// </summary>
        /// <param name="workSheet">The work sheet.</param>
        /// <param name="exportData">The export data.</param>
        private static void CreateFreePublicationSheetData(ExcelWorksheet workSheet, IEnumerable<PublicationAccessDetail> exportData)
        {
            var rowIndex = 2;
            foreach (var exportItem in exportData)
            {
                workSheet.Cells[rowIndex, 1].Value = exportItem.PublisherName;
                workSheet.Cells[rowIndex, 2].Value = exportItem.PublicationTitleName;
                workSheet.Cells[rowIndex, 3].Value = exportItem.DisplayCode;
                workSheet.Cells[rowIndex, 4].Value = exportItem.CompanyName;
                workSheet.Cells[rowIndex, 5].Value = exportItem.Access;
                workSheet.Cells[rowIndex, 6].Value = exportItem.Contract;
                rowIndex++;
            }
        }

        #endregion

    }
}
