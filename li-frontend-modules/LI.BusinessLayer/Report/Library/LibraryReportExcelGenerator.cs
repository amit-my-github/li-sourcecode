using LI.Core.Common.Constants;
using LI.Core.Common.Constants.Report;
using LI.Core.Extensions;
using LI.Core.Globalization;
using LI.Model.BusinessModel.Reports;
using LI.Model.BusinessModel.Reports.Library;
using LI.Resources.Localization;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;

namespace LI.BusinessLayer.Report.Library
{
	/// <summary>
	/// Library report excel generator.
	/// </summary>
	public class LibraryReportExcelGenerator : BusinessBase, ILibraryReportExcelGenerator
	{
		#region Constructors & Finalizers

		/// <summary>
		/// Initializes a new instance of the <see cref="LibraryReportExcelGenerator" /> class.
		/// </summary>
		/// <param name="subSiteCode">The sub site code.</param>
		public LibraryReportExcelGenerator(string subSiteCode)
		{
			SubSiteCode = subSiteCode;
		}

		#endregion

		#region Methods

		/// <summary>
		/// Gets the report data.
		/// </summary>
		/// <param name="libraryBookSalesStatistics">The library book sales statistics.</param>
		/// <returns>
		/// Returns byte array of library book sales statistics.
		/// </returns>
		public byte[] GetReportData(DataSet libraryBookSalesStatistics)
		{
			var reportData = new byte[0];
			if (libraryBookSalesStatistics != null && libraryBookSalesStatistics.Tables.Count > 0)
			{
				using (var package = new ExcelPackage())
				{
					SetWorkbookProperties(package, TextResourceManager.GetResource(TextResourceKeys.LibraryBookSalesStatisticsReportTitle, UiCultureCode));
					foreach (DataTable dataTable in libraryBookSalesStatistics.Tables)
					{
						if (dataTable != null && dataTable.Rows.Count > 0)
						{
							var workSheet = CreateSheet(package, TextResourceManager.GetResource(TextResourceKeys.LibraryBookSalesStatisticsReportTitle, UiCultureCode), 1);
							CreateHeader(workSheet);
							CreateData(workSheet, dataTable);
						}
					}
					reportData = package.GetAsByteArray();
				}
			}
			return reportData;
		}

		/// <summary>
		/// Exports the total usage.
		/// </summary>
		/// <param name="request">The request.</param>
		/// <param name="libraryReportData">The library report data.</param>
		/// <returns>
		/// Returns byte array of library book total usage.
		/// </returns>
		public byte[] ExportTotalUsage(LibraryReportRequest request, Model.BusinessModel.Reports.LibraryReportData libraryReportData)
		{
			if (request == null || libraryReportData == null || !libraryReportData.Years.HasItem())
			{
				return new byte[0];
			}
			using (var package = new ExcelPackage())
			{
				if (libraryReportData.Years.HasItem())
				{
					SetWorkbookProperties(package, TextResourceManager.GetResource(TextResourceKeys.LILibraryBooksUsageReportTitle, UiCultureCode));
					SetExportData(request, libraryReportData, 1, package, false, UiCultureCode);
					if (string.Equals(request.ReportOption, SearchReportGroup.PreviousYear, StringComparison.OrdinalIgnoreCase))
					{
						SetExportData(request, libraryReportData, 2, package, true, UiCultureCode);
					}
				}
				return package.GetAsByteArray();
			}
		}

		/// <summary>
		/// Exports the shop purchases.
		/// </summary>
		/// <param name="shopPurchases">The shop purchases.</param>
		/// <returns>
		/// Returns byte array of shop purchases.
		/// </returns>
		public byte[] ExportShopPurchases(DataSet shopPurchases)
		{
			var reportData = new byte[0];
			var sheetNumber = 1;
			if (shopPurchases != null && shopPurchases.Tables.Count > 0)
			{
				using (var package = new ExcelPackage())
				{
					SetWorkbookProperties(package, TextResourceManager.GetResource(TextResourceKeys.ShopPurchasesReportTitle, UiCultureCode));
					foreach (DataTable dataTable in shopPurchases.Tables)
					{
						if (dataTable != null && dataTable.Rows.Count > 0)
						{
							var isPreviousYearShopPurchases = string.Equals("PreviousYearShopPurchases", dataTable.TableName, StringComparison.OrdinalIgnoreCase);
							var workSheet = CreateSheet(package, isPreviousYearShopPurchases ? TextResourceManager.GetResource(TextResourceKeys.LibraryShopPurchasesReportPreviousYearSheetName, UiCultureCode) : TextResourceManager.GetResource(TextResourceKeys.LibraryShopPurchasesReportCurrentYearSheetName, UiCultureCode), sheetNumber);
							sheetNumber += 1;
							SetData(workSheet, dataTable);
						}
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
		/// <param name="title">The title.</param>
		private static void SetWorkbookProperties(ExcelPackage package, string title)
		{
			package.Workbook.Properties.Author = Export.FileAuthor;
			package.Workbook.Properties.Title = title;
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
		/// Creates the header.
		/// </summary>
		/// <param name="workSheet">The work sheet.</param>
		private void CreateHeader(ExcelWorksheet workSheet)
		{
			var rowIndex = 1;
			var columnIndex = 1;
			GenerateHeader(workSheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.LibraryBookSalesStatisticsReportCompanyNameHeader, UiCultureCode), columnIndex++);
			GenerateHeader(workSheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.LibraryBookSalesStatisticsReportPurchasedViaShopHeader, UiCultureCode), columnIndex++);
			GenerateHeader(workSheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.LibraryBookSalesStatisticsReportAccessRightHeader, UiCultureCode), columnIndex++);
			GenerateHeader(workSheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.LibraryBookSalesStatisticsReportAllInHeader, UiCultureCode), columnIndex++);
			GenerateHeader(workSheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.LibraryBookSalesStatisticsReportCollectionAccessHeader, UiCultureCode), columnIndex++);
			GenerateHeader(workSheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.LibraryBookSalesStatisticsReportYearPackageHeader, UiCultureCode), columnIndex);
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
			cell.AutoFitColumns(25);
			cell.Style.WrapText = true;
			cell.Style.Font.Bold = true;
		}

		/// <summary>
		/// Creates the data.
		/// </summary>
		/// <param name="worksheet">The worksheet.</param>
		/// <param name="libraryBookSalesStatistics">The library book sales statistics.</param>
		private void CreateData(ExcelWorksheet worksheet, DataTable libraryBookSalesStatistics)
		{
			var rowIndex = 1;
			rowIndex++;
			foreach (DataRow row in libraryBookSalesStatistics.Rows)
			{
				var columnIndex = 1;
				var cell = worksheet.Cells[rowIndex, columnIndex++];
				cell.Value = row.Field<string>("CompanyName");
				cell.AutoFitColumns(35);
				var cell1 = worksheet.Cells[rowIndex, columnIndex++];
				cell1.Value = CultureHelper.FormatNumber(UiCultureCode, row.Field<int>("TotalBooksPurchasedFromShop"));
				cell1.AutoFitColumns(25);
				var cell2 = worksheet.Cells[rowIndex, columnIndex++];
				cell2.Value = CultureHelper.FormatNumber(UiCultureCode, row.Field<int>("TotalLibraryConverterBooks"));
				cell2.AutoFitColumns(35);
				var cell3 = worksheet.Cells[rowIndex, columnIndex++];
				cell3.Value = CultureHelper.FormatNumber(UiCultureCode, row.Field<int>("TotalAllInBooks"));
				cell3.AutoFitColumns(25);
				var cell4 = worksheet.Cells[rowIndex, columnIndex++];
				cell4.Value = CultureHelper.FormatNumber(UiCultureCode, row.Field<int>("TotalCollectionAccessBooks"));
				cell4.AutoFitColumns(30);
				var cell5 = worksheet.Cells[rowIndex, columnIndex];
				cell5.Value = CultureHelper.FormatNumber(UiCultureCode, row.Field<int>("TotalAnnualPackageBooks"));
				cell5.AutoFitColumns(25);
				rowIndex++;
			}
		}

		/// <summary>
		/// Sets the export data.
		/// </summary>
		/// <param name="request">The request.</param>
		/// <param name="libraryReportData">The library report data.</param>
		/// <param name="i">The i.</param>
		/// <param name="package">The package.</param>
		/// <param name="isPreviousYearOption">if set to true it is previous year option.</param>>
		/// <param name="uiCultureCode">The UI culture code.</param>
		private static void SetExportData(LibraryReportRequest request, Model.BusinessModel.Reports.LibraryReportData libraryReportData, int i, ExcelPackage package, bool isPreviousYearOption, string uiCultureCode)
		{
			ExcelWorksheet workSheet;
			const int rowIndex = 1;
			var sheetName = string.Format(CultureInfo.InvariantCulture, "{0}", isPreviousYearOption ? TextResourceManager.GetResource(TextResourceKeys.PreviousPeriod, uiCultureCode) : TextResourceManager.GetResource(TextResourceKeys.CurrentPeriod, uiCultureCode));
			workSheet = CreateSheet(package, sheetName, i);
			CreateHeader(workSheet, rowIndex, request.ReportPeriod, uiCultureCode);
			if (!isPreviousYearOption)
			{
				if (libraryReportData.Charts.Any())
				{
					CreateData(workSheet, rowIndex, libraryReportData.Charts);
				}
			}
			else
			{
				if (libraryReportData.PreviousYearChartData.Any())
				{
					CreateData(workSheet, rowIndex, libraryReportData.PreviousYearChartData);
				}
			}
		}

		/// <summary>
		/// Creates the header.
		/// </summary>
		/// <param name="workSheet">The work sheet.</param>
		/// <param name="rowIndex">Index of the row.</param>
		/// <param name="reportPeriod">The report period.</param>
		/// <param name="uiCultureCode">The UI culture code.</param>
		private static void CreateHeader(ExcelWorksheet workSheet, int rowIndex, string reportPeriod, string uiCultureCode)
		{
			var headerName = string.Equals(reportPeriod, ReportPeriod.Year, StringComparison.Ordinal) ? GetReportPeriod(ReportPeriod.Year, uiCultureCode) : string.Format(CultureInfo.InvariantCulture, "{0}-{1}", GetReportPeriod(ReportPeriod.Year, uiCultureCode), GetReportPeriod(reportPeriod.ToUpper(CultureInfo.InvariantCulture), uiCultureCode));
			GenerateHeader(workSheet, rowIndex, headerName, 1);
			GenerateHeader(workSheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.LILibraryBooksUsageReportTitle, uiCultureCode), 2);
		}

		/// <summary>
		/// Creates the data.
		/// </summary>
		/// <param name="workSheet">The workSheet.</param>
		/// <param name="rowIndex">Index of the row.</param>
		/// <param name="exportDatas">The export datas.</param>
		private static void CreateData(ExcelWorksheet workSheet, int rowIndex, ICollection<ChartData> exportDatas)
		{
			rowIndex++;
			foreach (var export in exportDatas)
			{
				// Adding Data into rows
				var cell = workSheet.Cells[rowIndex, 1];
				cell.Value = export.Name;
				cell[rowIndex, 2].Value = export.Count;
				cell.Style.WrapText = true;
				rowIndex++;
			}
		}

		/// <summary>
		/// Gets the report period.
		/// </summary>
		/// <param name="reportPeriod">The report period.</param>
		/// <param name="uiCultureCode">The UI culture code.</param>
		/// <returns>
		/// Returns the report period
		/// </returns>
		private static string GetReportPeriod(string reportPeriod, string uiCultureCode)
		{
			var period = TextResourceManager.GetResource(TextResourceKeys.ReportPeriodYear, uiCultureCode);
			if (string.Equals(reportPeriod, ReportPeriod.Quarter, StringComparison.Ordinal))
			{
				period = TextResourceManager.GetResource(TextResourceKeys.ReportPeriodQuarter, uiCultureCode);
			}
			else if (string.Equals(reportPeriod, ReportPeriod.Week, StringComparison.Ordinal))
			{
				period = TextResourceManager.GetResource(TextResourceKeys.ReportPeriodWeek, uiCultureCode);
			}
			else if (string.Equals(reportPeriod, ReportPeriod.Month, StringComparison.Ordinal))
			{
				period = TextResourceManager.GetResource(TextResourceKeys.ReportPeriodMonth, uiCultureCode);
			}
			return period;
		}

		/// <summary>
		/// Sets the data.
		/// </summary>
		/// <param name="worksheet">The worksheet.</param>
		/// <param name="shopPurchases">The shop purchases.</param>
		private void SetData(ExcelWorksheet worksheet, DataTable shopPurchases)
		{
			SetHeader(worksheet);
			var rowIndex = 2;
			foreach (DataRow item in shopPurchases.Rows)
			{
				var columnIndex = 1;
				var cell1 = worksheet.Cells[rowIndex, columnIndex++];
				cell1.Value = CultureHelper.GetLongDateTime(UiCultureCode, item.Field<DateTime>("PurchasedDate"));
				cell1.AutoFitColumns(20);
				var cell2 = worksheet.Cells[rowIndex, columnIndex++];
				cell2.Value = item.Field<string>("Source");
				cell2.AutoFitColumns(100);
				var cell3 = worksheet.Cells[rowIndex, columnIndex++];
				cell3.Value = item.Field<string>("Isbn");
				cell3.AutoFitColumns();
				var cell4 = worksheet.Cells[rowIndex, columnIndex++];
				cell4.Value = item.Field<decimal>("Price");
				cell4.AutoFitColumns();
				var cell5 = worksheet.Cells[rowIndex, columnIndex++];
				cell5.Value = item.Field<string>("Publisher");
				cell5.AutoFitColumns(35);
				var cell6 = worksheet.Cells[rowIndex, columnIndex++];
				cell6.Value = item.Field<string>("Segment");
				cell6.AutoFitColumns(35);
				var cell7 = worksheet.Cells[rowIndex, columnIndex++];
				cell7.Value = item.Field<int>("License");
				cell7.AutoFitColumns();
				cell7.Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
				var cell8 = worksheet.Cells[rowIndex, columnIndex++];
				cell8.Value = item.Field<string>("Reference");
				cell8.AutoFitColumns(35);
				var cell9 = worksheet.Cells[rowIndex, columnIndex++];
				cell9.Value = item.Field<string>("PublicationNumber");
				var cell10 = worksheet.Cells[rowIndex, columnIndex++];
				cell10.Value = item.Field<string>("SAPIdSoldTo");
				cell10.AutoFitColumns(25);
				var cell11 = worksheet.Cells[rowIndex, columnIndex++];
				cell11.Value = item.Field<string>("SAPIdBilling");
				cell11.AutoFitColumns(25);
				var cell12 = worksheet.Cells[rowIndex, columnIndex++];
				cell12.Value = item.Field<string>("Name");
				cell12.AutoFitColumns(35);
				var cell13 = worksheet.Cells[rowIndex, columnIndex++];
				cell13.Value = item.Field<string>("SAPId");
				cell13.AutoFitColumns(25);
				var cell14 = worksheet.Cells[rowIndex, columnIndex++];
				cell14.Value = item.Field<string>("SAPIdContactPerson");
				cell14.AutoFitColumns(35);
				var cell15 = worksheet.Cells[rowIndex, columnIndex++];
				cell15.Value = item.Field<string>("ConPerName");
				cell15.AutoFitColumns(35);
				var cell16 = worksheet.Cells[rowIndex, columnIndex++];
				cell16.Value = item.Field<string>("Email");
				cell16.AutoFitColumns(35);
				var cell17 = worksheet.Cells[rowIndex, columnIndex++];
				cell17.Value = item.Field<string>("InvoiceAddress");
				cell17.AutoFitColumns(35);
				var cell18 = worksheet.Cells[rowIndex, columnIndex++];
				cell18.Value = item.Field<string>("Postcode");
				var cell19 = worksheet.Cells[rowIndex, columnIndex++];
				cell19.Value = item.Field<string>("City");
				cell19.AutoFitColumns(20);
				var cell20 = worksheet.Cells[rowIndex, columnIndex++];
				cell20.Value = item.Field<string>("InvoiceEmailAddress");
				cell20.AutoFitColumns(35);
				var cell21 = worksheet.Cells[rowIndex, columnIndex++];
				cell21.Value = item.Field<string>("PhoneNo");
				cell21.AutoFitColumns(20);
				var cell22 = worksheet.Cells[rowIndex, columnIndex++];
				if (string.Equals(item.Field<string>("AddedFrom"), DigibiebAddedFromType.Shopping, StringComparison.OrdinalIgnoreCase))
				{
					cell22.Value = TextResourceManager.GetResource(TextResourceKeys.TransactionTypeRegular, UiCultureCode);
				}
				else if (string.Equals(item.Field<string>("AddedFrom"), DigibiebAddedFromType.ShoppingCredit, StringComparison.OrdinalIgnoreCase))
				{
					cell22.Value = TextResourceManager.GetResource(TextResourceKeys.TransactionTypeCredit, UiCultureCode);
				}
				else if (string.Equals(item.Field<string>("AddedFrom"), DigibiebAddedFromType.AccessAllIn, StringComparison.OrdinalIgnoreCase))
				{
					cell22.Value = TextResourceManager.GetResource(TextResourceKeys.TransactionTypeAllIn, UiCultureCode);
				}
				else if (string.Equals(item.Field<string>("AddedFrom"), DigibiebAddedFromType.Access, StringComparison.OrdinalIgnoreCase))
				{
					cell22.Value = TextResourceManager.GetResource(TextResourceKeys.OrderTypeAccess, UiCultureCode);
				}
				else if (string.Equals(item.Field<string>("AddedFrom"), DigibiebAddedFromType.AnnualPackage, StringComparison.OrdinalIgnoreCase))
				{
					cell22.Value = TextResourceManager.GetResource(TextResourceKeys.OrderTypeAnnualPackage, UiCultureCode);
				}
				cell22.AutoFitColumns(20);
				var cell23 = worksheet.Cells[rowIndex, columnIndex++];
				cell23.Value = item.Field<decimal>("TotalAmount");
				var cell24 = worksheet.Cells[rowIndex, columnIndex++];
				cell24.Value = item.Field<decimal>("CreditUsed");
				var cell25 = worksheet.Cells[rowIndex, columnIndex];
				cell25.Value = item.Field<decimal>("NetAmount");
				rowIndex++;
			}
		}

		/// <summary>
		/// Sets the header.
		/// </summary>
		/// <param name="worksheet">The worksheet.</param>
		private void SetHeader(ExcelWorksheet worksheet)
		{
			var rowIndex = 1;
			var columnIndex = 1;
			GenerateHeader(worksheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.SalesReportPurchasedDateHeader, UiCultureCode), columnIndex++);
			GenerateHeader(worksheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.SalesReportTitleHeader, UiCultureCode), columnIndex++);
			GenerateHeader(worksheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.SalesReportIsbnHeader, UiCultureCode), columnIndex++);
			GenerateHeader(worksheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.SalesReportPriceHeader, UiCultureCode), columnIndex++);
			GenerateHeader(worksheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.Publisher, UiCultureCode), columnIndex++);
			GenerateHeader(worksheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.Segment, UiCultureCode), columnIndex++);
			GenerateHeader(worksheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.SalesReportOrderQuantityHeader, UiCultureCode), columnIndex++);
			GenerateHeader(worksheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.SalesReportReferenceHeader, UiCultureCode), columnIndex++);
			GenerateHeader(worksheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.SalesReportExternalCodeHeader, UiCultureCode), columnIndex++);
			GenerateHeader(worksheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.SalesReportSapIdSoldToHeader, UiCultureCode), columnIndex++);
			GenerateHeader(worksheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.SalesReportSapIdBillingHeader, UiCultureCode), columnIndex++);
			GenerateHeader(worksheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.SalesReportCompanyHeader, UiCultureCode), columnIndex++);
			GenerateHeader(worksheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.SalesReportSapIdHoldingHeader, UiCultureCode), columnIndex++);
			GenerateHeader(worksheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.SalesReportSapIdContactPersonHeader, UiCultureCode), columnIndex++);
			GenerateHeader(worksheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.SalesReportContactPersonHeader, UiCultureCode), columnIndex++);
			GenerateHeader(worksheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.SalesReportEmailHeader, UiCultureCode), columnIndex++);
			GenerateHeader(worksheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.SalesReportCompanyAddressHeader, UiCultureCode), columnIndex++);
			GenerateHeader(worksheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.SalesReportPostcodeHeader, UiCultureCode), columnIndex++);
			GenerateHeader(worksheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.SalesReportCityHeader, UiCultureCode), columnIndex++);
			GenerateHeader(worksheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.BillingEmailAddress, UiCultureCode), columnIndex++);
			GenerateHeader(worksheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.SalesReportCompanyPhoneHeader, UiCultureCode), columnIndex++);
			GenerateHeader(worksheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.SalesReportTransactionTypeHeader, UiCultureCode), columnIndex++);
			GenerateHeader(worksheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.AdminDigibiebTotalAmount, UiCultureCode), columnIndex++);
			GenerateHeader(worksheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.AdminDigibiebCreditUsed, UiCultureCode), columnIndex++);
			GenerateHeader(worksheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.AdminDigibiebNetAmount, UiCultureCode), columnIndex);
		}

		#endregion
	}
}
