using LI.Core.Extensions;
using LI.Core.Globalization;
using LI.Model.BusinessModel.Publisher;
using LI.Resources.Localization;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using System.Collections.Generic;
using System.Linq;
using PublisherConstant = LI.Core.Common.Constants.PublisherContract;

namespace LI.BusinessLayer.Company
{
    /// <summary>
    /// Publisher contract report generator class
    /// </summary>
    /// <seealso cref="BusinessBase" />
    /// <seealso cref="IPublisherContractReportGenerator" />
    public class PublisherContractReportGenerator : BusinessBase, IPublisherContractReportGenerator
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the PublisherContractReportGenerator class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        public PublisherContractReportGenerator(string subSiteCode)
        {
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Exports the specified export data.
        /// </summary>
        /// <param name="exportData">The export data.</param>
        /// <returns>
        /// Byte array of alerts.
        /// </returns>
        public byte[] Export(ICollection<PublisherContractReportData> exportData)
        {
            if (!exportData.HasItem()) { return new byte[0]; }
            using (var package = new ExcelPackage())
            {

                var publishers = exportData.Select(x => x.Name).Distinct().ToList();
                if (publishers.HasItem())
                {
                    SetWorkbookProperties(package, TextResourceManager.GetResource(TextResourceKeys.PublisherContractExportReportTitle, UiCultureCode));
                    var sheet = 1;
                    foreach (var item in publishers)
                    {
                        var publisher = exportData.Where(x => x.Name == item).Select(x => x).ToList();
                        CreateSheet(package, string.Equals(item, PublisherConstant.AlternativeValue, System.StringComparison.OrdinalIgnoreCase) ? TextResourceManager.GetResource(TextResourceKeys.Unassigned, UiCultureCode) : item, sheet);
                        CreateHeader(package, sheet);
                        if (publisher.HasItem())
                        {
                            CreateData(package, 1, publisher, sheet);
                        }
                        sheet = sheet + 1;
                    }
                }
                return package.GetAsByteArray();
            }
        }

        /// <summary>
        /// Sets the workbook properties.
        /// </summary>
        /// <param name="package">The package.</param>
        /// <param name="fileName">Name of the file.</param>
        private static void SetWorkbookProperties(ExcelPackage package, string fileName)
        {
            package.Workbook.Properties.Author = Core.Common.Constants.Export.FileAuthor;
            package.Workbook.Properties.Title = fileName;
        }

        /// <summary>
        /// Creates the sheet.
        /// </summary>
        /// <param name="package">The package.</param>
        /// <param name="sheetName">Name of the sheet.</param>
        /// <param name="sheet">The work sheet.</param>
        private static void CreateSheet(ExcelPackage package, string sheetName, int sheet)
        {
            package.Workbook.Worksheets.Add(sheetName);
            var workSheet = package.Workbook.Worksheets[sheet];
            workSheet.Name = sheetName;
            workSheet.Cells.Style.Font.Size = 11;
            workSheet.Cells.Style.Font.Name = "Calibri";
        }

        /// <summary>
        /// Creates the header.
        /// </summary>
        /// <param name="package">The package.</param>
        /// <param name="workSheet">The workSheet.</param>
        private void CreateHeader(ExcelPackage package, int workSheet)
        {
            GenerateHeader(package, TextResourceManager.GetResource(TextResourceKeys.PublisherContractReportPublisherHeader, UiCultureCode), 1, workSheet);
            GenerateHeader(package, TextResourceManager.GetResource(TextResourceKeys.PublisherContractReportEditionHeader, UiCultureCode), 2, workSheet);
            GenerateHeader(package, TextResourceManager.GetResource(TextResourceKeys.PublisherContractReportCodeHeader, UiCultureCode), 3, workSheet);
            GenerateHeader(package, TextResourceManager.GetResource(TextResourceKeys.PublisherContractReportStartHeader, UiCultureCode), 4, workSheet);
            GenerateHeader(package, TextResourceManager.GetResource(TextResourceKeys.PublisherContractReportEndHeader, UiCultureCode), 5, workSheet);
        }

        /// <summary>
        /// Generates the header.
        /// </summary>
        /// <param name="package">The package.</param>
        /// <param name="colName">Name of the col.</param>
        /// <param name="colIndex">Index of the col.</param>
        /// <param name="workSheet">The workSheet.</param>
        private static void GenerateHeader(ExcelPackage package, string colName, int colIndex, int workSheet)
        {
            const int rowIndex = 1;
            var cell = package.Workbook.Worksheets[workSheet].Cells[rowIndex, colIndex];
            cell.Value = colName;
            cell.AutoFitColumns(25);
            cell.Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
            cell.Style.Font.Bold = true;
        }

        /// <summary>
        /// Creates the data.
        /// </summary>
        /// <param name="package">The package.</param>
        /// <param name="rowIndex">Index of the row.</param>
        /// <param name="exportData">The export data.</param>
        /// <param name="sheet">The sheet.</param>
        private void CreateData(ExcelPackage package, int rowIndex, IEnumerable<PublisherContractReportData> exportData, int sheet)
        {
            rowIndex++;
            foreach (var item in exportData)
            {
                var workSheet = package.Workbook.Worksheets[sheet];
                var cell = workSheet.Cells[rowIndex, 1];
                var cell2 = workSheet.Cells[rowIndex, 2];
                var cell3 = workSheet.Cells[rowIndex, 3];
                var cell4 = workSheet.Cells[rowIndex, 4];
                var cell5 = workSheet.Cells[rowIndex, 5];
                cell.Value = string.Equals(item.Name, PublisherConstant.AlternativeValue, System.StringComparison.OrdinalIgnoreCase) ? TextResourceManager.GetResource(TextResourceKeys.Unassigned, UiCultureCode) : item.Name;
                cell2.Value = string.Equals(item.Title, PublisherConstant.AlternativeValue + ",", System.StringComparison.OrdinalIgnoreCase) ? PublisherConstant.AlternativeValue : item.Title;
                cell3.Value = item.Code;
                cell4.Value = item.StartDate.HasValue ? CultureHelper.GetShortDate(UiCultureCode, item.StartDate.Value) : string.Empty;
                cell5.Value = item.EndDate.HasValue ? CultureHelper.GetShortDate(UiCultureCode, item.EndDate.Value) : string.Empty;
                cell.Style.WrapText = true;
                cell2.Style.WrapText = true;
                cell3.Style.WrapText = true;
                rowIndex++;
            }
        }

        /// <summary>
        /// Generates the publisher contract report.
        /// </summary>
        /// <param name="exportData">The export data.</param>
        /// <param name="fileName">Name of the file.</param>
        /// <returns>
        /// Returns array of byte;
        /// </returns>
        public byte[] GeneratePublisherContractReport(ICollection<PublisherContractItem> exportData, string fileName)
        {
            if (!exportData.HasItem()) { return new byte[0]; }
            using (var package = new ExcelPackage())
            {
                const int sheet = 1;
                SetWorkbookProperties(package, fileName);
                CreateSheet(package, PublisherConstant.ExportExcelSheetName, sheet);
                var colNames = new[] { TextResourceManager.GetResource(TextResourceKeys.PublisherContractReportCompanyHeader, UiCultureCode), TextResourceManager.GetResource(TextResourceKeys.PublisherContractReportPublicationTitleHeader, UiCultureCode), TextResourceManager.GetResource(TextResourceKeys.PublisherContractReportAccessCodeHeader, UiCultureCode), TextResourceManager.GetResource(TextResourceKeys.PublisherContractReportAccessCodeIdHeader, UiCultureCode), TextResourceManager.GetResource(TextResourceKeys.PublisherContractReportSiteNameHeader, UiCultureCode), TextResourceManager.GetResource(TextResourceKeys.PublisherContractReportStartDateHeader, UiCultureCode), TextResourceManager.GetResource(TextResourceKeys.PublisherContractReportEndDateHeader, UiCultureCode), TextResourceManager.GetResource(TextResourceKeys.PublisherContractReportRemarksHeader, UiCultureCode) };
                CreateHeader(package, colNames, sheet);
                GenerateData(package, 2, exportData, sheet);
                return package.GetAsByteArray();
            }
        }

        /// <summary>
        /// Generates the header.
        /// </summary>
        /// <param name="package">The package.</param>
        /// <param name="colNames">The col names.</param>
        /// <param name="workSheet">The workSheet.</param>
        private static void CreateHeader(ExcelPackage package, IReadOnlyList<string> colNames, int workSheet)
        {
            const int rowIndex = 1;
            for (var colIndex = 1; colIndex <= colNames.Count; colIndex++)
            {
                var cell = package.Workbook.Worksheets[workSheet].Cells[rowIndex, colIndex];
                cell.Value = colNames[colIndex - 1];
                cell.AutoFitColumns(10, 50);
                cell.Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                cell.Style.Font.Bold = true;
            }
        }

        /// <summary>
        /// Generates the data.
        /// </summary>
        /// <param name="package">The package.</param>
        /// <param name="rowIndex">Index of the row.</param>
        /// <param name="exportData">The export data.</param>
        /// <param name="sheet">The sheet.</param>
        private static void GenerateData(ExcelPackage package, int rowIndex, ICollection<PublisherContractItem> exportData, int sheet)
        {
            foreach (var item in exportData)
            {
                var propertiesName = item.GetType().GetProperties().Select(x => x.Name).ToArray();
                for (var i = 1; i <= propertiesName.Length; i++)
                {
                    var workSheet = package.Workbook.Worksheets[sheet];
                    var cells = workSheet.Cells[rowIndex, i];
                    var nameOfProperty = propertiesName[i - 1];
                    var propertyInfo = item.GetType().GetProperty(nameOfProperty);
                    cells.Value = propertyInfo?.GetValue(item, null);
                    cells.Style.WrapText = false;
                    cells.Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                }
                rowIndex++;
            }
        }

        #endregion
    }
}