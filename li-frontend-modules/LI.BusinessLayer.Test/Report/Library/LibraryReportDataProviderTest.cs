using LI.BusinessLayer.Report.Library;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.Report;
using LI.Core.Solr.Field;
using LI.Data.Repository.Publisher;
using LI.Model.BusinessModel.Reports.Library;
using LI.SolrClient;
using LI.SolrClient.Configuration;
using LI.SolrClient.Results;
using LI.SolrClient.Search;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;

namespace LI.BusinessLayer.Test.Report.Library
{
	/// <summary>
	/// Library report data provider test.
	/// </summary>
	[TestClass]
	public class LibraryReportDataProviderTest : TestBase
	{
		#region Member variables

		/// <summary>
		/// The target.
		/// </summary>
		private LibraryReportDataProvider _target;

		/// <summary>
		/// The mock solr searcher
		/// </summary>
		private Mock<ISolrSearcher> _mockSolrSearcher;

		/// <summary>
		/// The mock book purchase repository
		/// </summary>
		private Mock<IBookPurchaseRepository> _mockBookPurchaseRepository;

		#endregion

		#region Additional test attributes

		/// <summary>
		/// Use TestInitialize to run code before running each test
		/// </summary>
		[TestInitialize]
		public void MyTestInitialize()
		{
			InitializeTest();
			_mockSolrSearcher = new Mock<ISolrSearcher>();
			_mockBookPurchaseRepository = new Mock<IBookPurchaseRepository>();
			_target = new LibraryReportDataProvider(SubSiteCode.LegalIntelligence, _mockBookPurchaseRepository.Object, _mockSolrSearcher.Object)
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
		/// Scenario: Test method to get shop purchases.
		/// Expectation: Result should be same as expected.
		/// </summary>
		[TestMethod]
		public void GetShopPurchasesTest()
		{
			//Arrange 
			_mockBookPurchaseRepository.Setup(x => x.GetShopPurchases(It.IsAny<Data.Repository.Publisher.Request.LibraryShopPurchaseReportRequest>())).Returns(ShopPurchases);
			_mockSolrSearcher.SetupSequence(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(SolrResult).Returns((SolrResult)null);

			//Act
			var actual = _target.GetShopPurchases(LibraryShopPurchaseReportRequest);

			//Assert
			Assert.IsNotNull(actual, "Result should not be null");
			Assert.AreEqual(1, actual.Tables[0].Rows[0].Field<int>("SourceId"));
			Assert.AreEqual("Sfeerovergangen in de winstsfeer - druk: 1 - 2022", actual.Tables[0].Rows[0].Field<string>("Source"));
			Assert.AreEqual("9789013150991", actual.Tables[0].Rows[0].Field<string>("Isbn"));
			Assert.AreEqual("Wolters Kluwer", actual.Tables[0].Rows[0].Field<string>("Publisher"));
			Assert.AreEqual("user@company-1.comx", actual.Tables[0].Rows[0].Field<string>("Email"));
			Assert.AreEqual(DigibiebAddedFromType.Shopping, actual.Tables[0].Rows[0].Field<string>("AddedFrom"));
			Assert.AreEqual("Company-1", actual.Tables[0].Rows[0].Field<string>("Name"));
			Assert.AreEqual(2, actual.Tables[0].Rows[1].Field<int>("SourceId"));
			Assert.AreEqual("Sfeerovergangen in de winstsfeer - druk: 1 - 2021", actual.Tables[0].Rows[1].Field<string>("Source"));
			Assert.AreEqual("9789013150992", actual.Tables[0].Rows[1].Field<string>("Isbn"));
			Assert.AreEqual("Wolters Kluwer", actual.Tables[0].Rows[1].Field<string>("Publisher"));
			Assert.AreEqual("user@company-1.comx", actual.Tables[0].Rows[1].Field<string>("Email"));
			Assert.AreEqual(DigibiebAddedFromType.Shopping, actual.Tables[0].Rows[1].Field<string>("AddedFrom"));
			Assert.AreEqual("Company-1", actual.Tables[0].Rows[1].Field<string>("Name"));
			_mockSolrSearcher.Verify(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>()), Times.Exactly(2));
		}

		#endregion

		#region TestData

		/// <summary>
		/// Gets the library shop purchase report request.
		/// </summary>
		/// <value>
		/// The library shop purchase report request.
		/// </value>
		private static LibraryShopPurchaseReportRequest LibraryShopPurchaseReportRequest
		{
			get
			{
				var request = new LibraryShopPurchaseReportRequest
				{
					StartDate = DateTime.Now.AddDays(-365).Date,
					EndDate = DateTime.Now.Date,
					ReportOption = SearchReportGroup.CurrentPeriod,
					UserId = 1
				};
				request.Publishers.Add("Wolters Kluwer");
				request.PublicationTitles.Add("25 jaar Awb In eenheid en verscheidenheid - druk: 1 - 2019");
				request.OrderTypes.Add(DigibiebAddedFromType.Shopping);
				return request;
			}
		}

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
			dataTable.Columns.Add("Price", typeof(decimal));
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
			dataTable.Columns.Add("SourceId", typeof(int));

			var dataRow = dataTable.NewRow();
			dataRow["PurchasedDate"] = new DateTime(2019, 06, 11);
			dataRow["Price"] = 30.50;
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
			dataRow["SourceId"] = 1;
			dataTable.Rows.Add(dataRow);

			dataRow = dataTable.NewRow();
			dataRow["PurchasedDate"] = new DateTime(2019, 06, 11);
			dataRow["Price"] = 30.50;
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
			dataRow["SourceId"] = 2;
			dataTable.Rows.Add(dataRow);
			dataTable.TableName = "CurrentYearShopPurchases";

			dataTable1.Columns.Add("PurchasedDate", typeof(DateTime));
			dataTable1.Columns.Add("Price", typeof(decimal));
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
			dataTable1.Columns.Add("SourceId", typeof(int));

			var dataRow1 = dataTable1.NewRow();
			dataRow1["PurchasedDate"] = new DateTime(2019, 06, 11);
			dataRow1["Price"] = 30.50;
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
			dataRow1["AddedFrom"] = DigibiebAddedFromType.Shopping;
			dataRow1["TotalAmount"] = 300.50;
			dataRow1["CreditUsed"] = 300;
			dataRow1["NetAmount"] = 0.50;
			dataRow1["InvoiceEmailAddress"] = "user@testcompany.comx";
			dataRow1["Publisher"] = "Ars Aequi";
			dataRow1["Segment"] = "Law mid";
			dataRow1["SourceId"] = 1;
			dataTable1.Rows.Add(dataRow1);
			dataTable.TableName = "PreviousYearShopPurchases";

			shopPurchaseReport.Tables.Add(dataTable);
			shopPurchaseReport.Tables.Add(dataTable1);
			return shopPurchaseReport;
		}

		/// <summary>
		/// Gets the solr result.
		/// </summary>
		/// <value>
		/// The solr result.
		/// </value>
		private static SolrResult SolrResult
		{
			get
			{
				return new SolrResult
				{
					NumberFound = 2,
					Documents = new List<SolrDocument>
					{
						new SolrDocument
						{
							Fields = new List<DocumentField>
							{
								new DocumentField(SearchIndex.Source, new[] {"Sfeerovergangen in de winstsfeer - druk: 1 - 2022"}),
								new DocumentField(SearchIndex.IsbnIssn, "9789013150991"),
								new DocumentField(SearchIndex.PublicationNumber, "NP/FAKE2-BI15"),
								new DocumentField(SearchIndex.SourceId, 1),
							}
						},
						new SolrDocument
						{
							Fields = new List<DocumentField>
							{
								new DocumentField(SearchIndex.Source, new[] {"Sfeerovergangen in de winstsfeer - druk: 1 - 2021"}),
								new DocumentField(SearchIndex.IsbnIssn, "9789013150992"),
								new DocumentField(SearchIndex.PublicationNumber, "NP/FAKE2-BI16"),
								new DocumentField(SearchIndex.SourceId, 2)
							}
						}
					}
				};
			}
		}

		#endregion
	}
}
