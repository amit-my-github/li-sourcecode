using LI.Core.Common.Constants;
using LI.Core.Common.Constants.Report;
using LI.Core.Extensions;
using LI.Model.BusinessModel.Reports.AcademicBookshop;
using LI.Resources.Localization;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using System;
using System.Collections.Generic;
using System.Globalization;

namespace LI.BusinessLayer.Report.AcademicBookshop
{
    /// <summary>
    /// Bookshop report excel generator.
    /// </summary>
    public class BookshopReportExcelGenerator : BusinessBase, IBookshopReportExcelGenerator
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="BookshopReportExcelGenerator" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        public BookshopReportExcelGenerator(string subSiteCode)
        {
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the report data.
        /// </summary>
        /// <param name="bookshopReportData">The bookshop report data.</param>
        /// <returns>
        /// Byte array of shop transaction report.
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        public byte[] GetReportData(BookshopReportData bookshopReportData)
        {
            using (var package = new ExcelPackage())
            {
                SetWorkbookProperties(package, TextResourceManager.GetResource(TextResourceKeys.ExportShopTransactionReportName, UiCultureCode));
                var workSheet = CreateSheet(package, TextResourceManager.GetResource(TextResourceKeys.ExportShopTransactionReportName, UiCultureCode), 1);
                const int rowIndex = 1;
                CreateHeader(workSheet, rowIndex, UiCultureCode);
                if (bookshopReportData != null && bookshopReportData.BookshopTransactionDetails != null && bookshopReportData.BookshopTransactionDetails.Count > 0)
                {
                    CreateData(workSheet, rowIndex, bookshopReportData.BookshopTransactionDetails);
                }
                return package.GetAsByteArray();
            }
        }

        /// <summary>
        /// Gets the shop purchase report data.
        /// </summary>
        /// <param name="bookshopReportDataRequest">The bookshop report data request.</param>
        /// <param name="bookshopReportResponse">The bookshop report response.</param>
        /// <returns>
        /// Byte array of shop purchase report.
        /// </returns>
        public byte[] GetShopPurchaseReportData(BookshopReportDataRequest bookshopReportDataRequest, BookshopReportResponse bookshopReportResponse)
        {
            using (var package = new ExcelPackage())
            {
                SetWorkbookProperties(package, TextResourceManager.GetResource(TextResourceKeys.ExportShopPurchaseReportName, UiCultureCode));
                SetExportData(bookshopReportDataRequest, bookshopReportResponse, 1, package, false);
                if (bookshopReportDataRequest != null && !string.IsNullOrWhiteSpace(bookshopReportDataRequest.ReportOption) && string.Equals(bookshopReportDataRequest.ReportOption, SearchReportGroup.PreviousYear, StringComparison.OrdinalIgnoreCase))
                {
                    SetExportData(bookshopReportDataRequest, bookshopReportResponse, 2, package, true);
                }
                return package.GetAsByteArray();
            }
        }

        /// <summary>
        /// Gets the shop earning report data.
        /// </summary>
        /// <param name="bookshopReportDataRequest">The bookshop report data request.</param>
        /// <param name="bookshopReportResponse">The bookshop report response.</param>
        /// <returns>
        /// Byte array of shop earning report.
        /// </returns>
        public byte[] GetShopEarningReportData(BookshopReportDataRequest bookshopReportDataRequest, BookshopReportResponse bookshopReportResponse)
        {
            using (var package = new ExcelPackage())
            {
                SetWorkbookProperties(package, TextResourceManager.GetResource(TextResourceKeys.ExportShopEarningReportName, UiCultureCode));
                SetExportDataForShopEarnings(bookshopReportDataRequest, bookshopReportResponse, 1, package, false);
                if (bookshopReportDataRequest != null && !string.IsNullOrWhiteSpace(bookshopReportDataRequest.ReportOption) && string.Equals(bookshopReportDataRequest.ReportOption, SearchReportGroup.PreviousYear, StringComparison.OrdinalIgnoreCase))
                {
                    SetExportDataForShopEarnings(bookshopReportDataRequest, bookshopReportResponse, 2, package, true);
                }
                return package.GetAsByteArray();
            }
        }

        /// <summary>
        /// Gets the teacher questionnaire report data.
        /// </summary>
        /// <param name="bookshopReportData">The bookshop report data.</param>
        /// <returns>
        /// Byte array of teacher questionnaire report.
        /// </returns>
        public byte[] GetTeacherQuestionnaireReportData(BookshopQuestionnaireReportData bookshopReportData)
        {
            if (bookshopReportData != null && bookshopReportData.BookshopTeacherQuestionnaireDetails.HasItem())
            {
                using (var package = new ExcelPackage())
                {
                    SetWorkbookProperties(package, TextResourceManager.GetResource(TextResourceKeys.ExportTeacherQuestionnaireReportName, UiCultureCode));
                    var workSheet = CreateSheet(package, TextResourceManager.GetResource(TextResourceKeys.ExportTeacherQuestionnaireReportName, UiCultureCode), 1);
                    const int rowIndex = 1;
                    CreateHeaderForTeacherQuestionnaireReport(workSheet, rowIndex, UiCultureCode);
                    SetTeacherQuestionnaireReportData(workSheet, rowIndex, bookshopReportData.BookshopTeacherQuestionnaireDetails);
                    return package.GetAsByteArray();
                }
            }
            return new byte[0];
        }

        /// <summary>
        /// Sets the workbook properties.
        /// </summary>
        /// <param name="package">The package.</param>
        /// <param name="reportName">Name of the file.</param>
        private static void SetWorkbookProperties(ExcelPackage package, string reportName)
        {
            package.Workbook.Properties.Author = Export.FileAuthor;
            package.Workbook.Properties.Title = reportName;
        }

        /// <summary>
        /// Creates the sheet.
        /// </summary>
        /// <param name="package">The package.</param>
        /// <param name="sheetName">Name of the sheet.</param>
        /// <param name="series">The series.</param>
        /// <returns>
        /// Returns Excel worksheet
        /// </returns>
        private static ExcelWorksheet CreateSheet(ExcelPackage package, string sheetName, int series)
        {
            package.Workbook.Worksheets.Add(sheetName);
            ExcelWorksheet workSheet = package.Workbook.Worksheets[series];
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
            GenerateHeader(workSheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.OrderDate, uiCultureCode), 1);
            GenerateHeader(workSheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.CompanyName, uiCultureCode), 2);
            GenerateHeader(workSheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.UserId, uiCultureCode), 3);
            GenerateHeader(workSheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.UserNameText, uiCultureCode), 4);
            GenerateHeader(workSheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.EmailAddress, uiCultureCode), 5);
            GenerateHeader(workSheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.OrderNumber, uiCultureCode), 6);
            GenerateHeader(workSheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.BookTitle, uiCultureCode), 7);
            GenerateHeader(workSheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.Publisher, uiCultureCode), 8);
            GenerateHeader(workSheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.BookshopIsbnTitle, uiCultureCode), 9);
            GenerateHeader(workSheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.BookPrice, uiCultureCode) + " (" + TextResourceManager.GetResource(TextResourceKeys.IncludingVAT, uiCultureCode) + ")", 10);
            GenerateHeader(workSheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.OrderPrice, uiCultureCode) + " (" + TextResourceManager.GetResource(TextResourceKeys.IncludingVAT, uiCultureCode) + ")", 11);
            GenerateHeader(workSheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.BookshopOrderHistoryOrderStatus, uiCultureCode), 12);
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
            var width = (colIndex == 5 || colIndex == 2 || colIndex == 12) ? 40 : 15;
            cell.Value = colName;
            cell.AutoFitColumns(colIndex == 7 ? 60 : width);
            cell.Style.WrapText = true;
            cell.Style.Font.Bold = true;
        }

        /// <summary>
        /// Creates the data.
        /// </summary>
        /// <param name="workSheet">The work sheet.</param>
        /// <param name="rowIndex">Index of the row.</param>
        /// <param name="bookshopTransactionDetails">The bookshop transaction details.</param>
        private static void CreateData(ExcelWorksheet workSheet, int rowIndex, ICollection<BookshopTransactionDetails> bookshopTransactionDetails)
        {
            rowIndex++;

            foreach (var transactionDetail in bookshopTransactionDetails)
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
                var cell11 = workSheet.Cells[rowIndex, 11];
                var cell12 = workSheet.Cells[rowIndex, 12];

                cell.Value = transactionDetail.FormattedOrderDate;
                cell2.Value = transactionDetail.CompanyName;
                cell3.Value = transactionDetail.UserId;
                cell4.Value = transactionDetail.FullName;
                cell5.Value = transactionDetail.EmailAddress;
                cell6.Value = transactionDetail.CustomerOrderReference;
                cell7.Value = transactionDetail.BookTitle;
                cell8.Value = transactionDetail.Publisher;
                cell9.Value = transactionDetail.Isbn;
                cell10.Value = string.Format(CultureInfo.InvariantCulture, "{0} {1}", transactionDetail.OrderCurrency, transactionDetail.BookPrice);
                cell11.Value = string.Format(CultureInfo.InvariantCulture, "{0} {1}", transactionDetail.OrderCurrency, transactionDetail.OrderTotal);
                cell12.Value = transactionDetail.OrderStatus;

                cell2.Style.WrapText = true;
                cell5.Style.WrapText = true;
                cell7.Style.WrapText = true;
                cell12.Style.WrapText = true;
                cell7.Style.ShrinkToFit = true;
                cell3.Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                cell10.Style.HorizontalAlignment = ExcelHorizontalAlignment.Right;
                cell11.Style.HorizontalAlignment = ExcelHorizontalAlignment.Right;
                rowIndex++;
            }
        }

        /// <summary>
        /// Sets the export data.
        /// </summary>
        /// <param name="bookshopReportDataRequest">The bookshop report data request.</param>
        /// <param name="bookshopReportResponse">The bookshop report response.</param>
        /// <param name="series">The series.</param>
        /// <param name="package">The package.</param>
        /// <param name="isPreviousYearOption">if set to <c>true</c> [is previous year option].</param>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        private void SetExportData(BookshopReportDataRequest bookshopReportDataRequest, BookshopReportResponse bookshopReportResponse, int series, ExcelPackage package, bool isPreviousYearOption)
        {
            const int rowIndex = 1;
            var sheetName = isPreviousYearOption ? TextResourceManager.GetResource(TextResourceKeys.PreviousPeriod, UiCultureCode) : TextResourceManager.GetResource(TextResourceKeys.CurrentPeriod, UiCultureCode);
            var worksheet = CreateSheet(package, sheetName, series);
            CreateHeaderForShopPurchaseReport(bookshopReportDataRequest, worksheet, rowIndex);
            if (bookshopReportResponse != null)
            {
                SetData(worksheet, rowIndex, isPreviousYearOption && bookshopReportResponse.PreviousYearChartData != null ? bookshopReportResponse.PreviousYearChartData : bookshopReportResponse.Charts);
            }
        }

        /// <summary>
        /// Creates the header for shop purchase report.
        /// </summary>
        /// <param name="bookshopReportDataRequest">The bookshop report data request.</param>
        /// <param name="workSheet">The work sheet.</param>
        /// <param name="rowIndex">Index of the row.</param>
        private void CreateHeaderForShopPurchaseReport(BookshopReportDataRequest bookshopReportDataRequest, ExcelWorksheet workSheet, int rowIndex)
        {
            var headerName = string.Equals(bookshopReportDataRequest.ReportPeriod, ReportPeriod.Year, StringComparison.OrdinalIgnoreCase) ? GetReportPeriod(ReportPeriod.Year) : string.Format(CultureInfo.InvariantCulture, "{0}-{1}", GetReportPeriod(ReportPeriod.Year), GetReportPeriod(bookshopReportDataRequest.ReportPeriod));
            GenerateHeader(workSheet, rowIndex, headerName, 1);
            GenerateHeader(workSheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.BookshopReportTotalPurchaseCountText, UiCultureCode), 2);
        }

        /// <summary>
        /// Sets the export data for shop earnings.
        /// </summary>
        /// <param name="bookshopReportDataRequest">The bookshop report data request.</param>
        /// <param name="bookshopReportResponse">The bookshop report response.</param>
        /// <param name="series">The series.</param>
        /// <param name="package">The package.</param>
        /// <param name="isPreviousYearOption">if set to true if is previous year option enable</param>
        private void SetExportDataForShopEarnings(BookshopReportDataRequest bookshopReportDataRequest, BookshopReportResponse bookshopReportResponse, int series, ExcelPackage package, bool isPreviousYearOption)
        {
            const int rowIndex = 1;
            var sheetName = isPreviousYearOption ? TextResourceManager.GetResource(TextResourceKeys.PreviousPeriod, UiCultureCode) : TextResourceManager.GetResource(TextResourceKeys.CurrentPeriod, UiCultureCode);
            var worksheet = CreateSheet(package, sheetName, series);
            SetHeaderForShopEarningReport(bookshopReportDataRequest, worksheet, rowIndex);
            if (bookshopReportResponse != null)
            {
                SetData(worksheet, rowIndex, isPreviousYearOption && bookshopReportResponse.PreviousYearChartData != null ? bookshopReportResponse.PreviousYearChartData : bookshopReportResponse.Charts);
            }
        }

        /// <summary>
        /// Creates the header for shop earning report.
        /// </summary>
        /// <param name="bookshopReportDataRequest">The bookshop report data request.</param>
        /// <param name="workSheet">The work sheet.</param>
        /// <param name="rowIndex">Index of the row.</param>
        private void SetHeaderForShopEarningReport(BookshopReportDataRequest bookshopReportDataRequest, ExcelWorksheet workSheet, int rowIndex)
        {
            var headerName = string.Equals(bookshopReportDataRequest.ReportPeriod, ReportPeriod.Year, StringComparison.OrdinalIgnoreCase) ? GetReportPeriod(ReportPeriod.Year) : string.Format(CultureInfo.InvariantCulture, "{0}-{1}", GetReportPeriod(ReportPeriod.Year), GetReportPeriod(bookshopReportDataRequest.ReportPeriod));
            GenerateHeader(workSheet, rowIndex, headerName, 1);
            GenerateHeader(workSheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.BookshopReportTotalAmount, UiCultureCode), 2);
        }

        /// <summary>
        /// Gets the report period.
        /// </summary>
        /// <param name="reportPeriod">The report period.</param>
        /// <returns>
        /// Returns report period
        /// </returns>
        private string GetReportPeriod(string reportPeriod)
        {
            string reportPeriodText;
            reportPeriodText = string.Equals(reportPeriod, ReportPeriod.Quarter, StringComparison.OrdinalIgnoreCase)
                   ? TextResourceManager.GetResource(TextResourceKeys.ReportPeriodQuarter, UiCultureCode)
                   : TextResourceManager.GetResource(TextResourceKeys.ReportPeriodYear, UiCultureCode);
            if (string.Equals(reportPeriod, ReportPeriod.Week, StringComparison.OrdinalIgnoreCase))
            {
                reportPeriodText = TextResourceManager.GetResource(TextResourceKeys.ReportPeriodWeek, UiCultureCode);
            }
            else if (string.Equals(reportPeriod, ReportPeriod.Month, StringComparison.OrdinalIgnoreCase))
            {
                reportPeriodText = TextResourceManager.GetResource(TextResourceKeys.ReportPeriodMonth, UiCultureCode);
            }
            return reportPeriodText;
        }

        /// <summary>
        /// Creates the data.
        /// </summary>
        /// <param name="workSheet">The work sheet.</param>
        /// <param name="rowIndex">Index of the row.</param>
        /// <param name="bookshopChartData">The bookshop chart data.</param>
        private static void SetData(ExcelWorksheet workSheet, int rowIndex, IEnumerable<BookshopChartData> bookshopChartData)
        {
            rowIndex++;
            foreach (var chartData in bookshopChartData)
            {
                // Adding Data into rows
                var cell = workSheet.Cells[rowIndex, 1];
                cell.Value = chartData.Name;
                var cell2 = workSheet.Cells[rowIndex, 2];
                cell2.Value = chartData.Count;
                rowIndex++;
            }
        }

        /// <summary>
        /// Creates the header for teacher questionnaire report.
        /// </summary>
        /// <param name="workSheet">The work sheet.</param>
        /// <param name="rowIndex">Index of the row.</param>
        /// <param name="uiCultureCode">The UI culture code.</param>
        private static void CreateHeaderForTeacherQuestionnaireReport(ExcelWorksheet workSheet, int rowIndex, string uiCultureCode)
        {
            GenerateHeader(workSheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.Name, uiCultureCode), 1);
            GenerateHeader(workSheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.EmailAddress, uiCultureCode), 2);
            GenerateHeader(workSheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.Customer, uiCultureCode), 3);
            GenerateHeader(workSheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.BookshopTeacherQuestionnaireReportHeaderQuestion, uiCultureCode), 4);
            GenerateHeader(workSheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.BookshopTeacherQuestionnaireReportHeaderAnswer, uiCultureCode), 5);
            GenerateHeader(workSheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.BookshopTeacherQuestionnaireReportHeaderProductID, uiCultureCode), 6);
            GenerateHeader(workSheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.BookshopTeacherQuestionnaireReportHeaderBookTitle, uiCultureCode), 7);
            GenerateHeader(workSheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.Publisher, uiCultureCode), 8);
            GenerateHeader(workSheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.Date, uiCultureCode), 9);
        }

        /// <summary>
        /// Sets the teacher questionnaire report data.
        /// </summary>
        /// <param name="workSheet">The work sheet.</param>
        /// <param name="rowIndex">Index of the row.</param>
        /// <param name="bookshopTeacherQuestionnaireDetails">The bookshop teacher questionnaire details.</param>
        private static void SetTeacherQuestionnaireReportData(ExcelWorksheet workSheet, int rowIndex, ICollection<BookshopTeacherQuestionnaireDetails> bookshopTeacherQuestionnaireDetails)
        {
            rowIndex++;
            foreach (var bookshopTeacherQuestionnaire in bookshopTeacherQuestionnaireDetails)
            {
                var cell1 = workSheet.Cells[rowIndex, 1];
                var cell2 = workSheet.Cells[rowIndex, 2];
                var cell3 = workSheet.Cells[rowIndex, 3];
                var cell4 = workSheet.Cells[rowIndex, 4];
                var cell5 = workSheet.Cells[rowIndex, 5];
                var cell6 = workSheet.Cells[rowIndex, 6];
                var cell7 = workSheet.Cells[rowIndex, 7];
                var cell8 = workSheet.Cells[rowIndex, 8];
                var cell9 = workSheet.Cells[rowIndex, 9];

                cell1.Value = bookshopTeacherQuestionnaire.FullName;
                cell2.Value = bookshopTeacherQuestionnaire.EmailAddress;
                cell3.Value = bookshopTeacherQuestionnaire.CompanyName;
                cell4.Value = bookshopTeacherQuestionnaire.Question;
                cell5.Value = bookshopTeacherQuestionnaire.Answer;
                cell6.Value = bookshopTeacherQuestionnaire.ProductId;
                cell7.Value = bookshopTeacherQuestionnaire.ProductName;
                cell8.Value = bookshopTeacherQuestionnaire.Publisher;
                cell9.Value = bookshopTeacherQuestionnaire.DateAdded;

                cell2.Style.WrapText = true;
                cell7.Style.WrapText = true;
                rowIndex++;
            }
        }

        #endregion
    }
}
