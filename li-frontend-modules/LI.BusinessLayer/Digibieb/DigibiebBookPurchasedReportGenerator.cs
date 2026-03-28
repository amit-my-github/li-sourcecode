using CsvHelper;
using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Mapping;
using LI.Core.Common.Constants;
using LI.Core.Globalization;
using LI.Core.IO;
using LI.Model.BusinessModel.Digibieb;
using LI.Resources.Localization;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.IO;

namespace LI.BusinessLayer.Digibieb
{
    /// <summary>
    /// Digibieb book purchased report generator class
    /// </summary>
    public class DigibiebBookPurchasedReportGenerator : BusinessBase, IDigibiebBookPurchasedReportGenerator
    {

        #region Member variables

        /// <summary>
        /// The directory wrapper
        /// </summary>
        private readonly IDirectoryWrapper _directoryWrapper;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="DigibiebExcelGenerator" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="directory">The directory.</param>
        public DigibiebBookPurchasedReportGenerator(string subSiteCode, IDirectoryWrapper directory)
        {
            _directoryWrapper = directory;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Exports the books.
        /// </summary>
        /// <param name="purchasedBooks">The purchased books.</param>
        /// <param name="cultureCode">The culture code.</param>
        /// <returns>
        /// Return byte array of books data.
        /// </returns>
        [SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        public byte[] ExportToExcel(DataSet purchasedBooks, string cultureCode)
        {
            byte[] reportData = null;
            var sheetNumber = 1;
            using (var package = new ExcelPackage())
            {
                if (purchasedBooks != null && purchasedBooks.Tables.Count > 0)
                {
                    SetWorkbookProperties(package, cultureCode);
                    foreach (DataTable dataTable in purchasedBooks.Tables)
                    {
                        if (dataTable != null && dataTable.Rows.Count > 0)
                        {
                            var addedFrom = dataTable.Rows[0].Field<string>("AddedFrom");
                            var excelWorksheet = CreateSheet(package, addedFrom, sheetNumber, cultureCode);
                            sheetNumber = sheetNumber + 1;
                            CreateHeader(addedFrom, excelWorksheet, cultureCode);
                            CreateData(excelWorksheet, dataTable, cultureCode);
                        }
                    }
                    reportData = package.GetAsByteArray();
                }
            }
            return reportData;
        }

        /// <summary>
        /// Exports to CSV.
        /// </summary>
        /// <param name="purchasedBooks">The purchased books.</param>
        /// <returns>
        /// Returns status
        /// </returns>
        [ExcludeFromCodeCoverage]
        public string ExportToCsv(ICollection<LibraryBookPurchasedReportDetails> purchasedBooks)
        {
            StreamWriter writer = null;
            CsvWriter csv = null;
            var filePath = string.Empty;
            if (purchasedBooks != null && purchasedBooks.Count > 0)
            {
                var fileName = string.Format(CultureInfo.InvariantCulture, "{0}_{1}{2}", "LILibrary_Monthly_BookOrder_Report", DateTime.Now.ToString(DateFormat.TimestampForFile, CultureInfo.InvariantCulture), ".csv");
                var directoryLocation = ApplicationConfigurationManager.GetKey(ConfigKeys.AdminOperationReportSavePath, SubSiteCode, string.Empty);
                if (string.IsNullOrWhiteSpace(directoryLocation)) return filePath;
                if (!directoryLocation.EndsWith(@"\", StringComparison.Ordinal))
                {
                    directoryLocation += @"\";
                }
                if (!_directoryWrapper.Exists(directoryLocation))
                {
                    _directoryWrapper.CreateDirectory(directoryLocation);
                }
                filePath = directoryLocation + fileName;
                try
                {
                    writer = new StreamWriter(directoryLocation + fileName);
                    csv = new CsvWriter(writer, CultureInfo.InvariantCulture);
                    writer = null;
                    csv.Context.RegisterClassMap<LibraryBookPurchasedReportMap>();
                    csv.WriteHeader<LibraryBookPurchasedReportDetails>();
                    csv.NextRecord();
                    foreach (var record in purchasedBooks)
                    {
                        record.FormattedDate = CultureHelper.GetLongDateTime(UiCultureCode, record.PurchasedDate);
                        if (string.Equals(record.AddedFrom, DigibiebAddedFromType.Shopping, StringComparison.OrdinalIgnoreCase))
                        {
                            record.AddedFrom = TextResourceManager.GetResource(TextResourceKeys.TransactionTypeRegular, UiCultureCode);
                        }
                        csv.WriteRecord(record);
                        csv.NextRecord();
                    }
                }
                finally
                {
                    csv?.Dispose();
                    writer?.Dispose();
                }
            }
            return filePath;
        }

        /// <summary>
        ///  Creates the sheet.
        /// </summary>
        /// <param name="package"></param>
        /// <param name="addedFrom"></param>
        /// <param name="sheetNumber"></param>
        /// <param name="uiCultureCode"></param>
        /// <returns>
        /// Returns Excel worksheet
        /// </returns>
        private static ExcelWorksheet CreateSheet(ExcelPackage package, string addedFrom, int sheetNumber, string uiCultureCode)
        {
            var sheetName = GetSheetName(addedFrom, uiCultureCode);
            package.Workbook.Worksheets.Add(sheetName);
            var workSheet = package.Workbook.Worksheets[sheetNumber];
            workSheet.Name = sheetName;
            workSheet.Cells.Style.Font.Size = 11;
            workSheet.Cells.Style.Font.Name = "Calibri";
            return workSheet;
        }

        /// <summary>
        /// Gets the name of the sheet.
        /// </summary>
        /// <param name="addedFrom">The added from.</param>
        /// <param name="uiCultureCode">The UI culture code.</param>
        /// <returns>
        /// Return sheet name
        /// </returns>
        private static string GetSheetName(string addedFrom, string uiCultureCode)
        {
            string sheetName;
            switch (addedFrom)
            {
                case DigibiebAddedFromType.Shopping:
                    sheetName = TextResourceManager.GetResource(TextResourceKeys.TransactionTypeRegular, uiCultureCode);
                    break;
                case DigibiebAddedFromType.ShoppingCredit:
                    sheetName = TextResourceManager.GetResource(TextResourceKeys.TransactionTypeCredit, uiCultureCode);
                    break;
                default:
                    sheetName = TextResourceManager.GetResource(TextResourceKeys.TransactionTypeAllIn, uiCultureCode);
                    break;
            }
            return sheetName;
        }

        /// <summary>
        /// Sets the workbook properties.
        /// </summary>
        /// <param name="package">The package.</param>
        /// <param name="uiCultureCode">The UI culture code.</param>
        private static void SetWorkbookProperties(ExcelPackage package, string uiCultureCode)
        {
            package.Workbook.Properties.Author = Export.FileAuthor;
            package.Workbook.Properties.Title = TextResourceManager.GetResource(TextResourceKeys.AdminDigibiebExportReportName, uiCultureCode);
        }

        /// <summary>
        /// Creates the header.
        /// </summary>
        /// <param name="addedFrom">The added from.</param>
        /// <param name="workSheet">The work sheet.</param>
        /// <param name="uiCultureCode">The UI culture code.</param>
        private static void CreateHeader(string addedFrom, ExcelWorksheet workSheet, string uiCultureCode)
        {
            int rowIndex = 1;
            var columnIndex = 1;
            GenerateHeader(workSheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.SalesReportPurchasedDateHeader, uiCultureCode), columnIndex++);
            GenerateHeader(workSheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.SalesReportTitleHeader, uiCultureCode), columnIndex++);
            GenerateHeader(workSheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.SalesReportIsbnHeader, uiCultureCode), columnIndex++);
            GenerateHeader(workSheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.SalesReportPriceHeader, uiCultureCode), columnIndex++);
            GenerateHeader(workSheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.SalesReportOrderQuantityHeader, uiCultureCode), columnIndex++);
            if (addedFrom == DigibiebAddedFromType.Shopping)
            {
                GenerateHeader(workSheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.SalesReportReferenceHeader, uiCultureCode), columnIndex++);
            }
            GenerateHeader(workSheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.SalesReportExternalCodeHeader, uiCultureCode), columnIndex++);
            GenerateHeader(workSheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.SalesReportSapIdSoldToHeader, uiCultureCode), columnIndex++);
            GenerateHeader(workSheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.SalesReportSapIdBillingHeader, uiCultureCode), columnIndex++);
            GenerateHeader(workSheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.SalesReportCompanyHeader, uiCultureCode), columnIndex++);
            GenerateHeader(workSheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.SalesReportSapIdHoldingHeader, uiCultureCode), columnIndex++);
            GenerateHeader(workSheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.SalesReportSapIdContactPersonHeader, uiCultureCode), columnIndex++);
            GenerateHeader(workSheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.SalesReportContactPersonHeader, uiCultureCode), columnIndex++);
            if (addedFrom != DigibiebAddedFromType.AccessAllIn)
            {
                GenerateHeader(workSheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.SalesReportEmailHeader, uiCultureCode), columnIndex++);
            }
            GenerateHeader(workSheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.SalesReportCompanyAddressHeader, uiCultureCode), columnIndex++);
            GenerateHeader(workSheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.SalesReportPostcodeHeader, uiCultureCode), columnIndex++);
            GenerateHeader(workSheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.SalesReportCityHeader, uiCultureCode), columnIndex++);
            GenerateHeader(workSheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.BillingEmailAddress, uiCultureCode), columnIndex++);
            GenerateHeader(workSheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.SalesReportCompanyPhoneHeader, uiCultureCode), columnIndex++);
            GenerateHeader(workSheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.SalesReportTransactionTypeHeader, uiCultureCode), columnIndex++);
            GenerateHeader(workSheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.AdminDigibiebTotalAmount, uiCultureCode), columnIndex++);
            if (addedFrom == DigibiebAddedFromType.ShoppingCredit)
            {
                GenerateHeader(workSheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.AdminDigibiebCreditUsed, uiCultureCode), columnIndex++);
            }
            GenerateHeader(workSheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.AdminDigibiebNetAmount, uiCultureCode), columnIndex);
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
        /// Creates the data.
        /// </summary>
        /// <param name="worksheet">The worksheet.</param>
        /// <param name="purchasedBooks">The purchased books.</param>
        /// <param name="cultureCode">The culture code.</param>
        private static void CreateData(ExcelWorksheet worksheet, DataTable purchasedBooks, string cultureCode)
        {
            var rowIndex = 1;
            rowIndex++;
            foreach (DataRow book in purchasedBooks.Rows)
            {
                var columnIndex = 1;
                // Adding Data into rows
                var cell = worksheet.Cells[rowIndex, columnIndex++];
                cell.Value = CultureHelper.GetLongDateTime(cultureCode, book.Field<DateTime>("PurchasedDate"));
                cell.AutoFitColumns(20);
                var cell2 = worksheet.Cells[rowIndex, columnIndex++];
                cell2.Value = book.Field<string>("Source");
                cell2.AutoFitColumns(100);
                var cell3 = worksheet.Cells[rowIndex, columnIndex++];
                cell3.Value = book.Field<string>("Isbn");
                cell3.AutoFitColumns();
                var cell4 = worksheet.Cells[rowIndex, columnIndex++];
                cell4.Value = book.Field<decimal>("Price");
                cell4.AutoFitColumns();
                var cell5 = worksheet.Cells[rowIndex, columnIndex++];
                cell5.Value = book.Field<int>("License");
                cell5.AutoFitColumns();
                if (string.Equals(book.Field<string>("AddedFrom"), DigibiebAddedFromType.Shopping, StringComparison.OrdinalIgnoreCase))
                {
                    var cell6 = worksheet.Cells[rowIndex, columnIndex++];
                    cell6.Value = book.Field<string>("Reference");
                    cell6.AutoFitColumns(35);
                }
                var cell7 = worksheet.Cells[rowIndex, columnIndex++];
                cell7.Value = book.Field<string>("PublicationNumber");
                var cell8 = worksheet.Cells[rowIndex, columnIndex++];
                cell8.Value = book.Field<string>("SAPIdSoldTo");
                cell8.AutoFitColumns(25);
                var cell9 = worksheet.Cells[rowIndex, columnIndex++];
                cell9.Value = book.Field<string>("SAPIdBilling");
                cell9.AutoFitColumns(25);
                var cell10 = worksheet.Cells[rowIndex, columnIndex++];
                cell10.Value = book.Field<string>("Name");
                cell10.AutoFitColumns(35);
                var cell11 = worksheet.Cells[rowIndex, columnIndex++];
                cell11.Value = book.Field<string>("SAPId");
                cell11.AutoFitColumns(25);
                var cell12 = worksheet.Cells[rowIndex, columnIndex++];
                cell12.Value = book.Field<string>("SAPIdContactPerson");
                cell12.AutoFitColumns(35);
                var cell13 = worksheet.Cells[rowIndex, columnIndex++];
                cell13.Value = book.Field<string>("ConPerName");
                cell13.AutoFitColumns(35);
                if (!string.Equals(book.Field<string>("AddedFrom"), DigibiebAddedFromType.AccessAllIn, StringComparison.OrdinalIgnoreCase))
                {
                    var cell14 = worksheet.Cells[rowIndex, columnIndex++];
                    cell14.Value = book.Field<string>("Email");
                    cell14.AutoFitColumns(35);
                }
                var cell15 = worksheet.Cells[rowIndex, columnIndex++];
                cell15.Value = book.Field<string>("InvoiceAddress");
                cell15.AutoFitColumns(35);
                var cell16 = worksheet.Cells[rowIndex, columnIndex++];
                cell16.Value = book.Field<string>("Postcode");
                var cell17 = worksheet.Cells[rowIndex, columnIndex++];
                cell17.Value = book.Field<string>("City");
                cell17.AutoFitColumns(20);
                var cell18 = worksheet.Cells[rowIndex, columnIndex++];
                cell18.Value = book.Field<string>("InvoiceEmailAddress");
                cell18.AutoFitColumns(35);
                var cell19 = worksheet.Cells[rowIndex, columnIndex++];
                cell19.Value = book.Field<string>("PhoneNo");
                cell19.AutoFitColumns(20);
                var cell20 = worksheet.Cells[rowIndex, columnIndex++];
                if (string.Equals(book.Field<string>("AddedFrom"), DigibiebAddedFromType.Shopping, StringComparison.OrdinalIgnoreCase))
                {
                    cell20.Value = TextResourceManager.GetResource(TextResourceKeys.TransactionTypeRegular, cultureCode);
                }
                else if (string.Equals(book.Field<string>("AddedFrom"), DigibiebAddedFromType.ShoppingCredit, StringComparison.OrdinalIgnoreCase))
                {
                    cell20.Value = TextResourceManager.GetResource(TextResourceKeys.TransactionTypeCredit, cultureCode);
                }
                else if (string.Equals(book.Field<string>("AddedFrom"), DigibiebAddedFromType.AccessAllIn, StringComparison.OrdinalIgnoreCase))
                {
                    cell20.Value = TextResourceManager.GetResource(TextResourceKeys.TransactionTypeAllIn, cultureCode);
                }
                cell20.AutoFitColumns(20);
                var cell21 = worksheet.Cells[rowIndex, columnIndex++];
                cell21.Value = book.Field<decimal>("TotalAmount");
                if (string.Equals(book.Field<string>("AddedFrom"), DigibiebAddedFromType.ShoppingCredit, StringComparison.OrdinalIgnoreCase))
                {
                    var cell22 = worksheet.Cells[rowIndex, columnIndex++];
                    cell22.Value = book.Field<decimal>("CreditUsed");
                    cell22.Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                }
                var cell23 = worksheet.Cells[rowIndex, columnIndex];
                cell23.Value = book.Field<decimal>("NetAmount");
                cell5.Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                cell19.Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                rowIndex++;
            }
        }

        #endregion
    }
}