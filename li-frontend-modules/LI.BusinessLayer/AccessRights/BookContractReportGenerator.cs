using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Model.BusinessModel.Digibieb;
using LI.Resources.Localization;
using OfficeOpenXml;
using System.Collections.Generic;

namespace LI.BusinessLayer.AccessRights
{
    /// <summary>
    /// Book contract report generator class
    /// </summary>
    /// <seealso cref="BusinessBase" />
    /// <seealso cref="IBookContractReportGenerator" />
    public class BookContractReportGenerator : BusinessBase, IBookContractReportGenerator
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="BookContractReportGenerator"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        public BookContractReportGenerator(string subSiteCode)
        {
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the report file.
        /// </summary>
        /// <param name="bookContractDocuments">The book contract documents.</param>
        /// <param name="fileName">Name of the file.</param>
        /// <returns>
        /// Returns byte array.
        /// </returns>
        public byte[] GetReportFile(ICollection<BookContractDocument> bookContractDocuments, string fileName)
        {
            byte[] reportData = null;
            if (bookContractDocuments.HasItem())
            {
                using (var package = new ExcelPackage())
                {
                    SetWorkbookProperties(package, fileName);
                    using (var workSheet = CreateSheet(package, TextResourceManager.GetResource(TextResourceKeys.BookContractReportName, UiCultureCode)))
                    {
                        const int rowIndex = 1;
                        CreateHeader(workSheet, rowIndex, UiCultureCode);
                        CreateData(workSheet, rowIndex, bookContractDocuments);
                        reportData = package.GetAsByteArray();
                    }
                }
            }
            return reportData;
        }

        /// <summary>
        /// Creates the data.
        /// </summary>
        /// <param name="workSheet">The work sheet.</param>
        /// <param name="rowIndex">Index of the row.</param>
        /// <param name="bookContractDocuments">The book contract documents.</param>
        private static void CreateData(ExcelWorksheet workSheet, int rowIndex, ICollection<BookContractDocument> bookContractDocuments)
        {
            rowIndex++;
            foreach (var bookContractDocument in bookContractDocuments)
            {
                var cell1 = workSheet.Cells[rowIndex, 1];
                var cell2 = workSheet.Cells[rowIndex, 2];
                var cell3 = workSheet.Cells[rowIndex, 3];
                var cell4 = workSheet.Cells[rowIndex, 4];
                var cell5 = workSheet.Cells[rowIndex, 5];
                var cell6 = workSheet.Cells[rowIndex, 6];
                cell1.Value = bookContractDocument.CompanyName;
                cell2.Value = bookContractDocument.Publisher;
                cell3.Value = bookContractDocument.Source;
                cell4.Value = bookContractDocument.AccessCode;
                cell5.Value = bookContractDocument.SubSiteName;
                cell6.Value = bookContractDocument.Price;
                rowIndex++;
            }
        }

        /// <summary>
        /// Sets the workbook properties.
        /// </summary>
        /// <param name="package">The package.</param>
        /// <param name="fileName">Name of the file.</param>
        private static void SetWorkbookProperties(ExcelPackage package, string fileName)
        {
            package.Workbook.Properties.Author = Export.FileAuthor;
            package.Workbook.Properties.Title = fileName;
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
            GenerateHeader(workSheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.CompanyName, uiCultureCode), 1);
            GenerateHeader(workSheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.Publisher, uiCultureCode), 2);
            GenerateHeader(workSheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.Source, uiCultureCode), 3);
            GenerateHeader(workSheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.AccessCode, uiCultureCode), 4);
            GenerateHeader(workSheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.SiteName, uiCultureCode), 5);
            GenerateHeader(workSheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.SalesReportPriceHeader, uiCultureCode), 6);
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
            int minimumWidth;
            if (colIndex == 3)
            {
                minimumWidth = 40;
            }
            else if (colIndex == 4)
            {
                minimumWidth = 50;
            }
            else
            {
                minimumWidth = 15;
            }
            cell.AutoFitColumns(minimumWidth);
            cell.Style.Font.Bold = true;
        }

        #endregion
    }
}
