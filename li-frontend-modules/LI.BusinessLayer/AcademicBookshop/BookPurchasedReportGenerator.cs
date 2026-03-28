using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Core.Globalization;
using LI.Resources.Localization;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics.CodeAnalysis;
using System.Linq;

namespace LI.BusinessLayer.AcademicBookshop
{
    /// <summary>
    /// Book purchased report generator class
    /// </summary>
    public class BookPurchasedReportGenerator : BusinessBase, IBookPurchasedReportGenerator
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="BookPurchasedReportGenerator"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        public BookPurchasedReportGenerator(string subSiteCode)
        {
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Exports the books.
        /// </summary>
        /// <param name="purchasedBooks">The purchased books.</param>
        /// <param name="cultureCode">The culture code.</param>
        /// <param name="fileName">Name of the file.</param>
        /// <returns>
        /// Returns the byte array of books data.
        /// </returns>
        [SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        public byte[] ExportToExcel(DataSet purchasedBooks, string cultureCode, string fileName)
        {
            var reportData = new byte[0];
            var sheetNumber = 1;
            cultureCode = string.IsNullOrWhiteSpace(cultureCode) ? UiCultureCode : cultureCode;
            if (purchasedBooks != null && purchasedBooks.Tables.Count > 0)
            {
                using (var package = new ExcelPackage())
                {
                    SetWorkbookProperties(package, fileName);
                    foreach (DataTable dataTable in purchasedBooks.Tables)
                    {
                        if (dataTable != null && dataTable.Rows.Count > 0)
                        {
                            var isTableOpenAccessBooks = string.Equals("OpenAccessBooks", dataTable.TableName, StringComparison.OrdinalIgnoreCase);
                            var workSheet = CreateSheet(package, isTableOpenAccessBooks ? TextResourceManager.GetResource(TextResourceKeys.BookshopReportSheetNameForOpenAccessBooks, cultureCode) : TextResourceManager.GetResource(TextResourceKeys.BookshopReportTitle, cultureCode), sheetNumber);
                            sheetNumber += 1;
                            SetData(workSheet, dataTable, cultureCode, isTableOpenAccessBooks, false);
                        }
                    }
                    reportData = package.GetAsByteArray();
                }
            }
            return reportData;
        }

        /// <summary>
        /// Exports the books for Wolters kluwer.
        /// </summary>
        /// <param name="purchasedBooks">The purchased books.</param>
        /// <param name="cultureCode">The culture code.</param>
        /// <param name="fileName">Name of the file.</param>
        /// <param name="publishers">The publishers.</param>
        /// <returns>
        /// Returns the byte array of books data.
        /// </returns>
        [SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        public byte[] WoltersKluwerExport(DataSet purchasedBooks, string cultureCode, string fileName, ICollection<string> publishers)
        {
            var reportData = new byte[0];
            var sheetNumber = 1;
            cultureCode = string.IsNullOrWhiteSpace(cultureCode) ? UiCultureCode : cultureCode;
            if (purchasedBooks != null && purchasedBooks.Tables.Count > 0 && publishers != null && publishers.Count > 0)
            {
                using (var package = new ExcelPackage())
                {
                    SetWorkbookProperties(package, fileName);
                    foreach (DataTable dataTable in purchasedBooks.Tables)
                    {
                        if (dataTable != null && dataTable.Rows.Count > 0)
                        {
                            var isTableOpenAccessBooks = string.Equals("OpenAccessBooks", dataTable.TableName, StringComparison.OrdinalIgnoreCase);
                            if (!isTableOpenAccessBooks)
                            {
                                foreach (var publisher in publishers)
                                {
                                    var drPublisher = purchasedBooks.Tables[0].AsEnumerable().Where(x => string.Equals(x["Publisher"].ToString(), publisher, StringComparison.OrdinalIgnoreCase)).Select(y => y).ToArray();
                                    if (drPublisher.HasItem())
                                    {
                                        var excelWorksheet = CreateSheet(package, publisher, sheetNumber);
                                        sheetNumber += 1;
                                        SetData(excelWorksheet, drPublisher.CopyToDataTable(), cultureCode, false, false);
                                    }
                                }
                            }
                            else
                            {
                                var excelWorksheet = CreateSheet(package, TextResourceManager.GetResource(TextResourceKeys.BookshopReportSheetNameForOpenAccessBooks, cultureCode), sheetNumber);
                                sheetNumber += 1;
                                SetData(excelWorksheet, dataTable, cultureCode, true, true);
                            }
                        }
                    }
                    reportData = package.GetAsByteArray();
                }
            }
            return reportData;
        }

        /// <summary>
        /// Creates the sheet.
        /// </summary>
        /// <param name="package">The package.</param>
        /// <param name="sheetName">Name of the sheet.</param>
        /// <param name="sheetNumber">The sheet number.</param>
        /// <returns>
        /// Returns Excel worksheet
        /// </returns>
        private static ExcelWorksheet CreateSheet(ExcelPackage package, string sheetName, int sheetNumber)
        {
            package.Workbook.Worksheets.Add(sheetName);
            var workSheet = package.Workbook.Worksheets[sheetNumber];
            workSheet.Name = sheetName;
            workSheet.Cells.Style.Font.Size = 11;
            workSheet.Cells.Style.Font.Name = "Calibri";
            return workSheet;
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
        /// Sets the header.
        /// </summary>
        /// <param name="workSheet">The work sheet.</param>
        /// <param name="uiCultureCode">The UI culture code.</param>
        /// <param name="isTableOpenAccessBooks">if set to true, it is table open access books.</param>
        /// <param name="isShowPublisher">if set to true, is show publisher.</param>
        private static void SetHeader(ExcelWorksheet workSheet, string uiCultureCode, bool isTableOpenAccessBooks, bool isShowPublisher)
        {
            var rowIndex = 1;
            var columnIndex = 1;
            if (isShowPublisher)
            {
                GenerateHeader(workSheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.Publisher, uiCultureCode), columnIndex++);
            }
            GenerateHeader(workSheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.BookshopReportPurchasedDateHeader, uiCultureCode), columnIndex++);
            GenerateHeader(workSheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.Title, uiCultureCode), columnIndex++);
            GenerateHeader(workSheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.Isbn, uiCultureCode), columnIndex++);
            if (!isTableOpenAccessBooks)
            {
                GenerateHeader(workSheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.BookshopReportPriceHeader, uiCultureCode), columnIndex++);
                GenerateHeader(workSheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.BookshopReportAmountReceivedHeader, uiCultureCode), columnIndex++);
                GenerateHeader(workSheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.BookshopReportQuantityHeader, uiCultureCode), columnIndex++);
                GenerateHeader(workSheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.BookshopReportExternalCodeHeader, uiCultureCode), columnIndex++);
            }
            GenerateHeader(workSheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.Customer, uiCultureCode), columnIndex++);
            GenerateHeader(workSheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.Email, uiCultureCode), columnIndex++);
            GenerateHeader(workSheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.UserName, uiCultureCode), columnIndex++);
            GenerateHeader(workSheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.BookshopReportTransactionTypeHeader, uiCultureCode), columnIndex++);
            GenerateHeader(workSheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.BookshopReportOrderNumberHeader, uiCultureCode), columnIndex++);
            if (!isTableOpenAccessBooks)
            {
                GenerateHeader(workSheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.BookshopReportTotalAmount, uiCultureCode), columnIndex++);
                GenerateHeader(workSheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.BookshopReportNetAmount, uiCultureCode), columnIndex);
            }
            else
            {
                GenerateHeader(workSheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.BookshopReportFreeForHeader, uiCultureCode), columnIndex);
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
            cell.AutoFitColumns();

            cell.Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
            cell.Style.Font.Bold = true;
        }

        /// <summary>
        /// Sets the data.
        /// </summary>
        /// <param name="worksheet">The worksheet.</param>
        /// <param name="purchasedBooks">The purchased books.</param>
        /// <param name="cultureCode">The culture code.</param>
        /// <param name="isTableOpenAccessBooks">if set to true, it is table open access books.</param>
        /// <param name="isShowPublisher">if set to true, is show publisher.</param>
        private static void SetData(ExcelWorksheet worksheet, DataTable purchasedBooks, string cultureCode, bool isTableOpenAccessBooks, bool isShowPublisher)
        {
            SetHeader(worksheet, cultureCode, isTableOpenAccessBooks, isShowPublisher);
            var rowIndex = 1;
            rowIndex++;
            foreach (DataRow book in purchasedBooks.Rows)
            {
                var columnIndex = 1;
                if (isShowPublisher)
                {
                    var cell = worksheet.Cells[rowIndex, columnIndex++];
                    cell.Value = book.Field<string>("Publisher");
                    cell.AutoFitColumns(20);
                }
                var cell1 = worksheet.Cells[rowIndex, columnIndex++];
                cell1.Value = CultureHelper.GetLongDateTime(cultureCode, book.Field<DateTime>("OrderDate"));
                cell1.AutoFitColumns(20);
                var cell2 = worksheet.Cells[rowIndex, columnIndex++];
                cell2.Value = book.Field<string>("Source");
                cell2.AutoFitColumns(100);
                var cell3 = worksheet.Cells[rowIndex, columnIndex++];
                cell3.Value = book.Field<string>("Isbn");
                cell3.AutoFitColumns();
                if (!isTableOpenAccessBooks)
                {
                    var cell4 = worksheet.Cells[rowIndex, columnIndex++];
                    cell4.Value = book.Field<decimal>("RegularPrice");
                    cell4.AutoFitColumns();
                    var cell5 = worksheet.Cells[rowIndex, columnIndex++];
                    cell5.Value = book.Field<decimal>("ActualTotalPrice");
                    cell5.AutoFitColumns();
                    var cell6 = worksheet.Cells[rowIndex, columnIndex++];
                    cell6.Value = book.Field<int>("Quantity");
                    cell6.AutoFitColumns();
                    var cell7 = worksheet.Cells[rowIndex, columnIndex++];
                    cell7.Value = book.Field<string>("PublicationNumber");
                }
                var cell8 = worksheet.Cells[rowIndex, columnIndex++];
                cell8.Value = book.Field<string>("CompanyName");
                cell8.AutoFitColumns(35);
                var cell9 = worksheet.Cells[rowIndex, columnIndex++];
                cell9.Value = book.Field<string>("EmailAddress");
                cell9.AutoFitColumns(35);
                var cell10 = worksheet.Cells[rowIndex, columnIndex++];
                cell10.Value = book.Field<string>("UserName");
                cell10.AutoFitColumns(35);
                var cell11 = worksheet.Cells[rowIndex, columnIndex++];
                cell11.Value = TextResourceManager.GetResource(TextResourceKeys.TransactionTypeAcademicBookshop, cultureCode);
                cell11.AutoFitColumns(20);
                var cell12 = worksheet.Cells[rowIndex, columnIndex++];
                cell12.Value = book.Field<string>("CustomerOrderReference");
                if (!isTableOpenAccessBooks)
                {
                    var cell13 = worksheet.Cells[rowIndex, columnIndex++];
                    cell13.Value = book.Field<decimal>("ActualTotalPrice");
                    var cell14 = worksheet.Cells[rowIndex, columnIndex];
                    cell14.Value = book.Field<decimal>("ActualPrice");
                }
                else
                {
                    var cell13 = worksheet.Cells[rowIndex, columnIndex];
                    cell13.Value = book.Field<string>("UniversityUserType");
                }
                rowIndex++;
            }
        }

        #endregion
    }
}