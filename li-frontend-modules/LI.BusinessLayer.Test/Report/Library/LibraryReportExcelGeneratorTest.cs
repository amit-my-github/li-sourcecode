using LI.BusinessLayer.Report.Library;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.Report;
using LI.Core.Extensions;
using LI.Model.BusinessModel.Reports;
using LI.Model.BusinessModel.Reports.Library;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;

namespace LI.BusinessLayer.Test.Report.Library
{
	/// <summary>
	/// Library report excel generator test.
	/// </summary>
	[TestClass]
	public class LibraryReportExcelGeneratorTest : TestBase
	{
		#region Member variables

		/// <summary>
		/// The target.
		/// </summary>
		private LibraryReportExcelGenerator _target;

		#endregion

		#region Additional test attributes

		/// <summary>
		/// Use TestInitialize to run code before running each test
		/// </summary>
		[TestInitialize]
		public void MyTestInitialize()
		{
			InitializeTest();
			_target = new LibraryReportExcelGenerator(SubSiteCode.LegalIntelligence)
			{
				UiCultureCode = CultureCode.DutchNetherlands
			};
		}

		/// <summary>
		/// Use TestCleanup to run code after running each test
		/// </summary>
		[TestCleanup]
		public void MyTestCleanup()
		{
			CleanupTest();
		}

		#endregion

		#region Methods

		/// <summary>
		/// Scenario: Test method to get report data for library book sales statistics.
		/// Expectation: Expected result should not be null and contain library book sales statistics.
		/// </summary>
		[TestMethod]
		public void GetReportDataTest()
		{
			//Act
			var actual = _target.GetReportData(LibraryBookSalesStatistics());

			//Assert
			Assert.IsNotNull(actual, "Result should not be null");
			Assert.IsTrue(actual.Length > 0);
		}

		/// <summary>
		/// Scenario: Test method to get report data for library book sales statistics.
		/// Expectation: Result should be same as expected.
		/// </summary>
		[TestMethod]
		public void GetReportDataNullableTest()
		{
			//Act
			var actual = _target.GetReportData(null);

			//Assert
			Assert.IsNotNull(actual, "Result should not be null");
			Assert.AreEqual(0, actual.Length);
		}

		/// <summary>
		/// Scenario: Test method with null request.
		/// Expectation: Result should be return empty.
		/// </summary>
		[TestMethod]
		public void ExportTotalUsageForNullRequestTest()
		{
			//Act
			var actual = _target.ExportTotalUsage(null, LibraryBookTotalUsageData());

			//Assert
			Assert.IsNotNull(actual);
			Assert.AreEqual(0, actual.Length);
		}

		/// <summary>
		/// Scenario: Test method for getting quarterly export total usage data for previous year
		/// Expectation: Result should not be null and should return data for export
		/// </summary>
		[TestMethod]
		public void GetQuarterlyExportTotalUsagePreviousYearTest()
		{
			//Arrange
			var request = LibraryBookTotalUsageReportRequest;
			request.ReportPeriod = ReportPeriod.Quarter;
			request.ReportOption = SearchReportGroup.PreviousYear;

			//Act
			var actual = _target.ExportTotalUsage(request, LibraryBookTotalUsageReportPreviousYearChartData());

			//Assert
			Assert.IsNotNull(actual);
			Assert.IsTrue(actual.Length > 0);
		}

		/// <summary>
		/// Scenario: Test method for getting weekly export total usage data
		/// Expectation: Result should not be null and should return data for export
		/// </summary>
		[TestMethod]
		public void GetWeeklyExportTotalUsageTest()
		{
			//Act
			var actual = _target.ExportTotalUsage(LibraryBookTotalUsageReportRequest, LibraryBookTotalUsageData());

			//Assert
			Assert.IsNotNull(actual);
			Assert.IsTrue(actual.Length > 0);
		}

		/// <summary>
		/// Scenario: Test method for getting monthly export total usage data
		/// Expectation: Result should not be null and should return data for export
		/// </summary>
		[TestMethod]
		public void GetMonthlyExportTotalUsageTest()
		{
			//Arrange
			var request = LibraryBookTotalUsageReportRequest;
			request.ReportPeriod = ReportPeriod.Month;
			request.ReportOption = SearchReportGroup.CurrentPeriod;

			//Act
			var actual = _target.ExportTotalUsage(request, LibraryBookTotalUsageData());

			//Assert
			Assert.IsNotNull(actual);
			Assert.IsTrue(actual.Length > 0);
		}

		/// <summary>
		/// Scenario: Test method for getting yearly export total usage data
		/// Expectation: Result should not be null and should return data for export
		/// </summary>
		[TestMethod]
		public void GetYearlyExportTotalUsageTest()
		{
			//Arrange
			var request = LibraryBookTotalUsageReportRequest;
			request.ReportPeriod = ReportPeriod.Year;
			request.ReportOption = SearchReportGroup.CurrentPeriod;

			//Act
			var actual = _target.ExportTotalUsage(request, LibraryBookTotalUsageData());

			//Assert
			Assert.IsNotNull(actual);
			Assert.IsTrue(actual.Length > 0);
		}

		/// <summary>
		/// Scenario: Test method for getting quarterly export total usage data
		/// Expectation: Result should not be null and should return data for export
		/// </summary>
		[TestMethod]
		public void GetQuarterlyExportTotalUsageTest()
		{
			//Arrange
			var request = LibraryBookTotalUsageReportRequest;
			request.ReportPeriod = ReportPeriod.Quarter;
			request.ReportOption = SearchReportGroup.CurrentPeriod;

			//Act
			var actual = _target.ExportTotalUsage(request, LibraryBookTotalUsageData());

			//Assert
			Assert.IsNotNull(actual);
			Assert.IsTrue(actual.Length > 0);
		}

		/// <summary>
		/// Scenario: Test method for export total usage data without pass company Id(s).
		/// Expectation: Result should not be null and should return data for export
		/// </summary>
		[TestMethod]
		public void ExportTotalUsageWithoutCompanyTest()
		{
			//Arrange
			var request = LibraryBookTotalUsageReportRequest;
			request.CompanyIds.Clear();

			//Act
			var actual = _target.ExportTotalUsage(request, LibraryBookTotalUsageData());

			//Assert
			Assert.IsNotNull(actual);
			Assert.IsTrue(actual.Length > 0);
		}

		/// <summary>
		/// Scenario: Test method for export total usage data with customer segment.
		/// Expectation: Result should not be null and should return data for export
		/// </summary>
		[TestMethod]
		public void ExportTotalUsageWithCustomerSegmentTest()
		{
			//Arrange
			var request = LibraryBookTotalUsageReportRequest;
			request.CompanyIds.Clear();
			request.CustomerSegmentIds.AddRange(new List<long> { 1, 2, 3 });

			//Act
			var actual = _target.ExportTotalUsage(request, LibraryBookTotalUsageData());

			//Assert
			Assert.IsNotNull(actual);
			Assert.IsTrue(actual.Length > 0);
		}

		/// <summary>
		/// Scenario: Test method for export total usage data with customer segment unit.
		/// Expectation: Result should not be null and should return data for export
		/// </summary>
		[TestMethod]
		public void ExportTotalUsageWithCustomerSegmentUnitTest()
		{
			//Arrange
			var request = LibraryBookTotalUsageReportRequest;
			request.CompanyIds.Clear();
			request.CustomerSegmentIds.Clear();
			request.CustomerSegmentUnitIds.AddRange(new List<long> { 1, 2, 3 });

			//Act
			var actual = _target.ExportTotalUsage(request, LibraryBookTotalUsageData());

			//Assert
			Assert.IsNotNull(actual);
			Assert.IsTrue(actual.Length > 0);
		}

		/// <summary>
		/// Scenario: Test method to export shop purchases.
		/// Expectation: Result should be same as expected.
		/// </summary>
		[TestMethod]
		public void ExportShopPurchasesTest()
		{
			//Act
			var actual = _target.ExportShopPurchases(ShopPurchases());

			//Assert
			Assert.IsNotNull(actual, "Result should not be null");
			Assert.IsTrue(actual.Length > 0);
		}

		/// <summary>
		/// Scenario: Test method to export shop purchases.
		/// Expectation: Result should be same as expected.
		/// </summary>
		[TestMethod]
		public void ExportShopPurchasesNullableTest()
		{
			//Act
			var actual = _target.ExportShopPurchases(null);

			//Assert
			Assert.IsNotNull(actual, "Result should not be null");
			Assert.AreEqual(0, actual.Length);
		}

		#endregion

		#region TestData

		/// <summary>
		/// The library book sales statistics.
		/// </summary>
		/// <returns>
		/// Returns Data set
		/// </returns>
		private static DataSet LibraryBookSalesStatistics()
		{
			var LibraryBookSalesStatisticsReport = new DataSet { Locale = CultureInfo.InvariantCulture };
			var dataTable = new DataTable { Locale = CultureInfo.InvariantCulture };
			dataTable.Columns.Add("CompanyName", typeof(string));
			dataTable.Columns.Add("TotalBooksPurchasedFromShop", typeof(int));
			dataTable.Columns.Add("TotalLibraryConverterBooks", typeof(int));
			dataTable.Columns.Add("TotalAllInBooks", typeof(int));
			dataTable.Columns.Add("TotalCollectionAccessBooks", typeof(int));
			dataTable.Columns.Add("TotalAnnualPackageBooks", typeof(int));
			dataTable.Columns.Add("TotalRows", typeof(int));

			var dataRow = dataTable.NewRow();
			dataRow["CompanyName"] = "Test company - 1";
			dataRow["TotalBooksPurchasedFromShop"] = 20;
			dataRow["TotalLibraryConverterBooks"] = 1;
			dataRow["TotalAllInBooks"] = 5;
			dataRow["TotalCollectionAccessBooks"] = 0;
			dataRow["TotalAnnualPackageBooks"] = 0;
			dataRow["TotalRows"] = 2;
			dataTable.Rows.Add(dataRow);

			dataRow = dataTable.NewRow();
			dataRow["CompanyName"] = "Test company - 2";
			dataRow["TotalBooksPurchasedFromShop"] = 10;
			dataRow["TotalLibraryConverterBooks"] = 5;
			dataRow["TotalAllInBooks"] = 15;
			dataRow["TotalCollectionAccessBooks"] = 10;
			dataRow["TotalAnnualPackageBooks"] = 2;
			dataRow["TotalRows"] = 2;
			dataTable.Rows.Add(dataRow);

			LibraryBookSalesStatisticsReport.Tables.Add(dataTable);
			return LibraryBookSalesStatisticsReport;
		}

		/// <summary>
		/// Gets the library book total usage report request.
		/// </summary>
		/// <value>
		/// The library book total usage report request.
		/// </value>
		private static LibraryReportRequest LibraryBookTotalUsageReportRequest
		{
			get
			{
				const string startDate = "01-01-2023";
				const string endDate = "03-13-2023";
				var request = new LibraryReportRequest
				{
					StartDate = Convert.ToDateTime(startDate, CultureInfo.InvariantCulture).Date,
					EndDate = Convert.ToDateTime(endDate, CultureInfo.InvariantCulture).Date,
					ApplicationId = 1,
					ReportPeriod = ReportPeriod.Week,
					SubSiteId = 1,
					ReportOption = SearchReportGroup.CurrentPeriod
				};
				request.CompanyIds.AddRange(new List<int> { 1, 2, 3 });
				request.Publishers.Add("Wolters Kluwer");
				request.PublicationTitles.Add("25 jaar Awb In eenheid en verscheidenheid - druk: 1 - 2019");
				return request;
			}
		}

		/// <summary>
		/// Libraries the book total usage data.
		/// </summary>
		/// <returns>
		/// Returns Library report data
		/// </returns>
		private static Model.BusinessModel.Reports.LibraryReportData LibraryBookTotalUsageData()
		{
			var libraryReportData = new Model.BusinessModel.Reports.LibraryReportData();
			libraryReportData.Charts.AddRange(ChartData);
			libraryReportData.Years.AddRange(Years);
			return libraryReportData;
		}

		/// <summary>
		/// Gets the years.
		/// </summary>
		/// <value>
		/// The years.
		/// </value>
		private static ICollection<string> Years => new List<string> { "2023-01", "2023-02", "2023-03", "2023-04", "2023-05" };

		/// <summary>
		/// Gets the chart data.
		/// </summary>
		/// <value>
		/// The chart data.
		/// </value>
		private static List<ChartData> ChartData => new List<ChartData>
		{
			new ChartData {Name = "2023-01", Count = 10},
			new ChartData {Name = "2023-02", Count = 12},
			new ChartData {Name = "2023-03", Count = 11},
			new ChartData {Name = "2023-04", Count = 16},
			new ChartData {Name = "2023-05", Count = 12}
		};

		/// <summary>
		/// Libraries the book total usage report previous year chart data.
		/// </summary>
		/// <returns>
		/// Returns Library report data
		/// </returns>
		private static Model.BusinessModel.Reports.LibraryReportData LibraryBookTotalUsageReportPreviousYearChartData()
		{
			var libraryReportData = new Model.BusinessModel.Reports.LibraryReportData();
			libraryReportData.Charts.AddRange(ChartData);
			libraryReportData.Years.AddRange(Years);
			libraryReportData.PreviousYearChartData.AddRange(PreviousYearLibraryBookTotalUsage);
			return libraryReportData;
		}

		/// <summary>
		/// Gets the previous year library book total usage.
		/// </summary>
		/// <value>
		/// The previous year library book total usage.
		/// </value>
		public static ICollection<ChartData> PreviousYearLibraryBookTotalUsage => new List<ChartData>
		{
			new ChartData { Name ="2022-4", Count = 1 },
			new ChartData { Name ="2022-2", Count = 0 },
			new ChartData { Name ="2022-1", Count = 1 },
			new ChartData { Name ="2022-3", Count = 3 },
			new ChartData { Name ="2022-5", Count = 1 }
		};

		/// <summary>
		/// Gets the shop purchases.
		/// </summary>
		/// <returns>
		/// Returns shop purchases
		/// </returns>
		private static DataSet ShopPurchases()
		{
			var shopPurchaseReport = new DataSet { Locale = CultureInfo.InvariantCulture };
			var dataTable = new DataTable { Locale = CultureInfo.InvariantCulture };
			var dataTable1 = new DataTable { Locale = CultureInfo.InvariantCulture };
			dataTable.Columns.Add("PurchasedDate", typeof(DateTime));
			dataTable.Columns.Add("Source", typeof(string));
			dataTable.Columns.Add("Price", typeof(decimal));
			dataTable.Columns.Add("Isbn", typeof(string));
			dataTable.Columns.Add("PublicationNumber", typeof(string));
			dataTable.Columns.Add("License", typeof(int));
			dataTable.Columns.Add("Reference", typeof(string));
			dataTable.Columns.Add("SAPIdSoldTo", typeof(string));
			dataTable.Columns.Add("Name", typeof(string));
			dataTable.Columns.Add("SAPId", typeof(string));
			dataTable.Columns.Add("SAPIdBilling", typeof(string));
			dataTable.Columns.Add("SAPIdContactPerson", typeof(string));
			dataTable.Columns.Add("ConPerName", typeof(string));
			dataTable.Columns.Add("Email", typeof(string));
			dataTable.Columns.Add("Postcode", typeof(string));
			dataTable.Columns.Add("City", typeof(string));
			dataTable.Columns.Add("InvoiceAddress", typeof(string));
			dataTable.Columns.Add("PhoneNo", typeof(string));
			dataTable.Columns.Add("AddedFrom", typeof(string));
			dataTable.Columns.Add("TotalAmount", typeof(decimal));
			dataTable.Columns.Add("CreditUsed", typeof(decimal));
			dataTable.Columns.Add("NetAmount", typeof(decimal));
			dataTable.Columns.Add("InvoiceEmailAddress", typeof(string));
			dataTable.Columns.Add("Publisher", typeof(string));
			dataTable.Columns.Add("Segment", typeof(string));

			var dataRow = dataTable.NewRow();
			dataRow["PurchasedDate"] = new DateTime(2019, 06, 11);
			dataRow["Source"] = "Source-1";
			dataRow["Price"] = 30.50;
			dataRow["Isbn"] = "9789013150991";
			dataRow["PublicationNumber"] = "NP/FAKE2-BI15";
			dataRow["License"] = 10;
			dataRow["Reference"] = "Ref-1";
			dataRow["SAPIdSoldTo"] = "123456789";
			dataRow["Name"] = "Company-1";
			dataRow["SAPId"] = "987654321";
			dataRow["SAPIdBilling"] = "987654331";
			dataRow["SAPIdContactPerson"] = "987654331";
			dataRow["ConPerName"] = "User-1";
			dataRow["Email"] = "user@company-1.comx";
			dataRow["Postcode"] = "12365478";
			dataRow["City"] = "city-1";
			dataRow["InvoiceAddress"] = "test address";
			dataRow["PhoneNo"] = "123456";
			dataRow["AddedFrom"] = DigibiebAddedFromType.Shopping;
			dataRow["TotalAmount"] = 300.50;
			dataRow["CreditUsed"] = 300;
			dataRow["NetAmount"] = 0.50;
			dataRow["InvoiceEmailAddress"] = "user@testcompany.comx";
			dataRow["Publisher"] = "Wolters Kluwer";
			dataRow["Segment"] = "Law large";
			dataTable.Rows.Add(dataRow);

			dataRow = dataTable.NewRow();
			dataRow["PurchasedDate"] = new DateTime(2019, 06, 11);
			dataRow["Source"] = "Source-2";
			dataRow["Price"] = 30.50;
			dataRow["Isbn"] = "9789013150992";
			dataRow["PublicationNumber"] = "NP/FAKE2-BI16";
			dataRow["License"] = 10;
			dataRow["Reference"] = "Ref-1";
			dataRow["SAPIdSoldTo"] = "123456789";
			dataRow["Name"] = "Company-1";
			dataRow["SAPId"] = "987654321";
			dataRow["SAPIdBilling"] = "987654331";
			dataRow["SAPIdContactPerson"] = "987654331";
			dataRow["ConPerName"] = "User-1";
			dataRow["Email"] = "user@company-1.comx";
			dataRow["Postcode"] = "12365478";
			dataRow["City"] = "city-1";
			dataRow["InvoiceAddress"] = "test address";
			dataRow["PhoneNo"] = "123456";
			dataRow["AddedFrom"] = DigibiebAddedFromType.ShoppingCredit;
			dataRow["TotalAmount"] = 300.50;
			dataRow["CreditUsed"] = 300;
			dataRow["NetAmount"] = 0.50;
			dataRow["InvoiceEmailAddress"] = "user@testcompany.comx";
			dataRow["Publisher"] = "Wolters Kluwer";
			dataRow["Segment"] = "Law large";
			dataTable.Rows.Add(dataRow);
			dataTable.TableName = "CurrentYearShopPurchases";

			dataTable1.Columns.Add("PurchasedDate", typeof(DateTime));
			dataTable1.Columns.Add("Source", typeof(string));
			dataTable1.Columns.Add("Price", typeof(decimal));
			dataTable1.Columns.Add("Isbn", typeof(string));
			dataTable1.Columns.Add("PublicationNumber", typeof(string));
			dataTable1.Columns.Add("License", typeof(int));
			dataTable1.Columns.Add("Reference", typeof(string));
			dataTable1.Columns.Add("SAPIdSoldTo", typeof(string));
			dataTable1.Columns.Add("Name", typeof(string));
			dataTable1.Columns.Add("SAPId", typeof(string));
			dataTable1.Columns.Add("SAPIdBilling", typeof(string));
			dataTable1.Columns.Add("SAPIdContactPerson", typeof(string));
			dataTable1.Columns.Add("ConPerName", typeof(string));
			dataTable1.Columns.Add("Email", typeof(string));
			dataTable1.Columns.Add("Postcode", typeof(string));
			dataTable1.Columns.Add("City", typeof(string));
			dataTable1.Columns.Add("InvoiceAddress", typeof(string));
			dataTable1.Columns.Add("PhoneNo", typeof(string));
			dataTable1.Columns.Add("AddedFrom", typeof(string));
			dataTable1.Columns.Add("TotalAmount", typeof(decimal));
			dataTable1.Columns.Add("CreditUsed", typeof(decimal));
			dataTable1.Columns.Add("NetAmount", typeof(decimal));
			dataTable1.Columns.Add("InvoiceEmailAddress", typeof(string));
			dataTable1.Columns.Add("Publisher", typeof(string));
			dataTable1.Columns.Add("Segment", typeof(string));

			var dataRow1 = dataTable1.NewRow();
			dataRow1["PurchasedDate"] = new DateTime(2019, 06, 11);
			dataRow1["Source"] = "Source-3";
			dataRow1["Price"] = 30.50;
			dataRow1["Isbn"] = "9789013150993";
			dataRow1["PublicationNumber"] = "NP/FAKE2-BI17";
			dataRow1["License"] = 10;
			dataRow1["Reference"] = "Ref-1";
			dataRow1["SAPIdSoldTo"] = "123456789";
			dataRow1["Name"] = "Company-1";
			dataRow1["SAPId"] = "987654321";
			dataRow1["SAPIdBilling"] = "987654331";
			dataRow1["SAPIdContactPerson"] = "987654331";
			dataRow1["ConPerName"] = "User-1";
			dataRow1["Email"] = "user@company-1.comx";
			dataRow1["Postcode"] = "12365478";
			dataRow1["City"] = "city-1";
			dataRow1["InvoiceAddress"] = "test address";
			dataRow1["PhoneNo"] = "123456";
			dataRow1["AddedFrom"] = DigibiebAddedFromType.AccessAllIn;
			dataRow1["TotalAmount"] = 300.50;
			dataRow1["CreditUsed"] = 300;
			dataRow1["NetAmount"] = 0.50;
			dataRow1["InvoiceEmailAddress"] = "user@testcompany.comx";
			dataRow1["Publisher"] = "Ars Aequi";
			dataRow1["Segment"] = "Law mid";
			dataTable1.Rows.Add(dataRow1);

			dataRow1 = dataTable1.NewRow();
			dataRow1["PurchasedDate"] = new DateTime(2019, 06, 11);
			dataRow1["Source"] = "Source-1";
			dataRow1["Price"] = 30.50;
			dataRow1["Isbn"] = "9789013150991";
			dataRow1["PublicationNumber"] = "NP/FAKE2-BI15";
			dataRow1["License"] = 10;
			dataRow1["Reference"] = "Ref-1";
			dataRow1["SAPIdSoldTo"] = "123456789";
			dataRow1["Name"] = "Company-1";
			dataRow1["SAPId"] = "987654321";
			dataRow1["SAPIdBilling"] = "987654331";
			dataRow1["SAPIdContactPerson"] = "987654331";
			dataRow1["ConPerName"] = "User-1";
			dataRow1["Email"] = "user@company-1.comx";
			dataRow1["Postcode"] = "12365478";
			dataRow1["City"] = "city-1";
			dataRow1["InvoiceAddress"] = "test address";
			dataRow1["PhoneNo"] = "123456";
			dataRow1["AddedFrom"] = DigibiebAddedFromType.Access;
			dataRow1["TotalAmount"] = 300.50;
			dataRow1["CreditUsed"] = 300;
			dataRow1["NetAmount"] = 0.50;
			dataRow1["InvoiceEmailAddress"] = "user@testcompany.comx";
			dataRow1["Publisher"] = "Ars Aequi";
			dataRow1["Segment"] = "Law mid";
			dataTable1.Rows.Add(dataRow1);

			dataRow1 = dataTable1.NewRow();
			dataRow1["PurchasedDate"] = new DateTime(2019, 06, 11);
			dataRow1["Source"] = "Source-4";
			dataRow1["Price"] = 30.50;
			dataRow1["Isbn"] = "9789013150996";
			dataRow1["PublicationNumber"] = "NP/FAKE2-BI19";
			dataRow1["License"] = 10;
			dataRow1["Reference"] = "Ref-1";
			dataRow1["SAPIdSoldTo"] = "123456789";
			dataRow1["Name"] = "Company-1";
			dataRow1["SAPId"] = "987654321";
			dataRow1["SAPIdBilling"] = "987654331";
			dataRow1["SAPIdContactPerson"] = "987654331";
			dataRow1["ConPerName"] = "User-1";
			dataRow1["Email"] = "user@company-1.comx";
			dataRow1["Postcode"] = "12365478";
			dataRow1["City"] = "city-1";
			dataRow1["InvoiceAddress"] = "test address";
			dataRow1["PhoneNo"] = "123456";
			dataRow1["AddedFrom"] = DigibiebAddedFromType.AnnualPackage;
			dataRow1["TotalAmount"] = 300.50;
			dataRow1["CreditUsed"] = 300;
			dataRow1["NetAmount"] = 0.50;
			dataRow1["InvoiceEmailAddress"] = "user@testcompany.comx";
			dataRow1["Publisher"] = "Ars Aequi";
			dataRow1["Segment"] = "Law mid";
			dataTable1.Rows.Add(dataRow1);
			dataTable.TableName = "PreviousYearShopPurchases";

			shopPurchaseReport.Tables.Add(dataTable);
			shopPurchaseReport.Tables.Add(dataTable1);
			return shopPurchaseReport;
		}

		#endregion
	}
}
