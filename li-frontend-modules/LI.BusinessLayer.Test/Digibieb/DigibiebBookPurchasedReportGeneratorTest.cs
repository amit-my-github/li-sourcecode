using LI.BusinessLayer.Digibieb;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.IO;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Data;
using System.Globalization;

namespace LI.BusinessLayer.Test.Digibieb
{
    /// <summary>
    /// Digibieb excel generator test class
    /// </summary>
    [TestClass]
    public class DigibiebBookPurchasedReportGeneratorTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The mock directory wrapper
        /// </summary>
        private Mock<IDirectoryWrapper> _mockDirectoryWrapper;

        /// <summary>
        /// The target
        /// </summary>
        private IDigibiebBookPurchasedReportGenerator _target;

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the test context.
        /// </summary>
        /// <value>
        /// The test context.
        /// </value>
        [CLSCompliant(false)]
        public TestContext TestContext { get; set; }

        #endregion

        #region Additional test attributes

        /// <summary>
        /// Initializes the test
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _mockDirectoryWrapper = new Mock<IDirectoryWrapper>();
            _target = new DigibiebBookPurchasedReportGenerator(SubSiteCode.LegalIntelligence, _mockDirectoryWrapper.Object)
            {
                UiCultureCode = CultureCode.DutchNetherlands
            };
        }

        /// <summary>
        /// Clean up the test
        /// </summary>
        [TestCleanup]
        public void MyTestCleanup()
        {
            CleanupTest();
        }

        #endregion

        #region Methods

        /// <summary>
        /// Scenario: Generate monthly sales reports for credit.
        /// Expectation: Expected result should not be null and contain credit type transaction .
        /// </summary>
        [TestMethod]
        public void GenerateMonthlySalesForCreditTest()
        {
            //Act
            var actual = _target.ExportToExcel(BookSalesCreditReport(), CultureCode.EnglishUnitedStates);

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreNotSame(0, actual.Length, "Result should not be null");
        }

        /// <summary>
        /// Scenario: Generate monthly sales reports for publishers for allin type transaction.
        /// Expectation: Expected result should not be null and contain data for AllIn type transaction.
        /// </summary>
        [TestMethod]
        public void GenerateMonthlySalesForAllInTest()
        {
            //Act
            var actual = _target.ExportToExcel(BookSalesAllInReport(), CultureCode.EnglishUnitedStates);

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreNotSame(0, actual.Length, "Result should not be null");
        }


        /// <summary>
        /// Scenario: Generate monthly sales reports for publishers.
        /// Expectation: Expected result should not be null and contain transaction details of buyable books.
        /// </summary>
        [TestMethod]
        public void GenerateMonthlySalesTest()
        {
            //Act
            var actual = _target.ExportToExcel(BookSalesReport(), CultureCode.EnglishUnitedStates);

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreNotSame(0, actual.Length, "Result should not be null");
        }


        /// <summary>
        /// Scenario: Generate monly sales reports for publishers.
        /// Expectation: Expected result should not be null.
        /// </summary>
        [TestMethod]
        public void MonthlySalesNullableTest()
        {
            //Act
            var actual = _target.ExportToExcel(null, CultureCode.EnglishUnitedStates);

            //Assert
            Assert.IsNull(actual, "Result should not be null");
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the book sales credit report.
        /// </summary>
        /// <value>
        /// The book sales credit report.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        private static DataSet BookSalesCreditReport()
        {
            var salesReport = new DataSet { Locale = CultureInfo.InvariantCulture };
            var dataTable1 = new DataTable { Locale = CultureInfo.InvariantCulture };
            dataTable1.Columns.Add("PurchasedDate", typeof(DateTime));
            dataTable1.Columns.Add("Source", typeof(string));
            dataTable1.Columns.Add("Price", typeof(decimal));
            dataTable1.Columns.Add("Isbn", typeof(string));
            dataTable1.Columns.Add("PublicationNumber", typeof(string));
            dataTable1.Columns.Add("License", typeof(int));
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
            var dataRow = dataTable1.NewRow();
            dataRow["PurchasedDate"] = new DateTime(2019, 06, 11);
            dataRow["Source"] = "Source-1";
            dataRow["Price"] = 30.50;
            dataRow["Isbn"] = "9789013150991";
            dataRow["PublicationNumber"] = "NP/FAKE2-BI15";
            dataRow["License"] = 10;
            dataRow["SAPIdSoldTo"] = "123456789";
            dataRow["Name"] = "Company-1";
            dataRow["SAPId"] = "987654321";
            dataRow["SAPIdBilling"] = "123446789";
            dataRow["SAPIdContactPerson"] = "123446789";
            dataRow["ConPerName"] = "User-1";
            dataRow["Email"] = "User@commpany-1.comx";
            dataRow["Postcode"] = "12365478";
            dataRow["City"] = "city-1";
            dataRow["InvoiceAddress"] = "Near-Pandupura";
            dataRow["PhoneNo"] = "123456";
            dataRow["AddedFrom"] = DigibiebAddedFromType.ShoppingCredit;
            dataRow["TotalAmount"] = 300.50;
            dataRow["CreditUsed"] = 300;
            dataRow["NetAmount"] = 0.50;
            dataRow["InvoiceEmailAddress"] = "user@testcompany.comx";
            dataTable1.Rows.Add(dataRow);
            salesReport.Tables.Add(dataTable1);
            return salesReport;
        }

        /// <summary>
        /// Gets the book sales all in report.
        /// </summary>
        /// <value>
        /// The book sales all in report.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        private static DataSet BookSalesAllInReport()
        {
            var salesReport = new DataSet { Locale = CultureInfo.InvariantCulture };
            var dataTable2 = new DataTable { Locale = CultureInfo.InvariantCulture };
            dataTable2.Columns.Add("PurchasedDate", typeof(DateTime));
            dataTable2.Columns.Add("Source", typeof(string));
            dataTable2.Columns.Add("Price", typeof(decimal));
            dataTable2.Columns.Add("Isbn", typeof(string));
            dataTable2.Columns.Add("PublicationNumber", typeof(string));
            dataTable2.Columns.Add("License", typeof(int));
            dataTable2.Columns.Add("SAPIdSoldTo", typeof(string));
            dataTable2.Columns.Add("Name", typeof(string));
            dataTable2.Columns.Add("SAPId", typeof(string));
            dataTable2.Columns.Add("SAPIdBilling", typeof(string));
            dataTable2.Columns.Add("SAPIdContactPerson", typeof(string));
            dataTable2.Columns.Add("ConPerName", typeof(string));
            dataTable2.Columns.Add("Postcode", typeof(string));
            dataTable2.Columns.Add("City", typeof(string));
            dataTable2.Columns.Add("InvoiceAddress", typeof(string));
            dataTable2.Columns.Add("PhoneNo", typeof(string));
            dataTable2.Columns.Add("AddedFrom", typeof(string));
            dataTable2.Columns.Add("TotalAmount", typeof(decimal));
            dataTable2.Columns.Add("NetAmount", typeof(decimal));
            dataTable2.Columns.Add("InvoiceEmailAddress", typeof(string));
            var dataRow = dataTable2.NewRow();
            dataRow["PurchasedDate"] = new DateTime(2019, 06, 11);
            dataRow["Source"] = "Source-1";
            dataRow["Price"] = 30.50;
            dataRow["Isbn"] = "9789013150991";
            dataRow["PublicationNumber"] = "NP/FAKE2-BI15";
            dataRow["License"] = 10;
            dataRow["SAPIdSoldTo"] = "123456789";
            dataRow["Name"] = "Company-1";
            dataRow["SAPId"] = "987654321";
            dataRow["SAPIdBilling"] = "987654331";
            dataRow["SAPIdContactPerson"] = "987654331";
            dataRow["ConPerName"] = "User-1";
            dataRow["Postcode"] = "12365478";
            dataRow["City"] = "city-1";
            dataRow["InvoiceAddress"] = "Near-Pandupura";
            dataRow["PhoneNo"] = "123456";
            dataRow["AddedFrom"] = DigibiebAddedFromType.AccessAllIn;
            dataRow["TotalAmount"] = 300.50;
            dataRow["NetAmount"] = 0.50;
            dataRow["InvoiceEmailAddress"] = "user@testcompany.comx";
            dataTable2.Rows.Add(dataRow);
            salesReport.Tables.Add(dataTable2);
            return salesReport;
        }


        /// <summary>
        /// Gets the book sales report.
        /// </summary>
        /// <value>
        /// The book sales report.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        private static DataSet BookSalesReport()
        {
            var salesReport = new DataSet { Locale = CultureInfo.InvariantCulture };
            var dataTable = new DataTable { Locale = CultureInfo.InvariantCulture };
            var dataTable1 = new DataTable { Locale = CultureInfo.InvariantCulture };
            var dataTable2 = new DataTable { Locale = CultureInfo.InvariantCulture };
            dataTable.Clear();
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
            dataRow["Email"] = "User@commpany-1.comx";
            dataRow["Postcode"] = "12365478";
            dataRow["City"] = "city-1";
            dataRow["InvoiceAddress"] = "Near-Pandupura";
            dataRow["PhoneNo"] = "123456";
            dataRow["AddedFrom"] = DigibiebAddedFromType.Shopping;
            dataRow["TotalAmount"] = 300.50;
            dataRow["CreditUsed"] = 300;
            dataRow["NetAmount"] = 0.50;
            dataRow["InvoiceEmailAddress"] = "user@testcompany.comx";
            dataTable.Rows.Add(dataRow);
            dataTable1.Clear();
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
            var dataRow1 = dataTable1.NewRow();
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
            dataRow1["Email"] = "User@commpany-1.comx";
            dataRow1["Postcode"] = "12365478";
            dataRow1["City"] = "city-1";
            dataRow1["InvoiceAddress"] = "Near-Pandupura";
            dataRow1["PhoneNo"] = "123456";
            dataRow1["AddedFrom"] = DigibiebAddedFromType.ShoppingCredit;
            dataRow1["TotalAmount"] = 300.50;
            dataRow1["CreditUsed"] = 300;
            dataRow1["NetAmount"] = 0.50;
            dataRow1["InvoiceEmailAddress"] = "user@testcompany.comx";
            dataTable2.Clear();
            dataTable2.Columns.Add("PurchasedDate", typeof(DateTime));
            dataTable2.Columns.Add("Source", typeof(string));
            dataTable2.Columns.Add("Price", typeof(decimal));
            dataTable2.Columns.Add("Isbn", typeof(string));
            dataTable2.Columns.Add("PublicationNumber", typeof(string));
            dataTable2.Columns.Add("License", typeof(int));
            dataTable2.Columns.Add("Reference", typeof(string));
            dataTable2.Columns.Add("SAPIdSoldTo", typeof(string));
            dataTable2.Columns.Add("Name", typeof(string));
            dataTable2.Columns.Add("SAPId", typeof(string));
            dataTable2.Columns.Add("SAPIdBilling", typeof(string));
            dataTable2.Columns.Add("SAPIdContactPerson", typeof(string));
            dataTable2.Columns.Add("ConPerName", typeof(string));
            dataTable2.Columns.Add("Email", typeof(string));
            dataTable2.Columns.Add("Postcode", typeof(string));
            dataTable2.Columns.Add("City", typeof(string));
            dataTable2.Columns.Add("InvoiceAddress", typeof(string));
            dataTable2.Columns.Add("PhoneNo", typeof(string));
            dataTable2.Columns.Add("AddedFrom", typeof(string));
            dataTable2.Columns.Add("TotalAmount", typeof(decimal));
            dataTable2.Columns.Add("CreditUsed", typeof(decimal));
            dataTable2.Columns.Add("NetAmount", typeof(decimal));
            dataTable2.Columns.Add("InvoiceEmailAddress", typeof(string));
            var dataRow2 = dataTable2.NewRow();
            dataRow2["PurchasedDate"] = new DateTime(2019, 06, 11);
            dataRow2["Source"] = "Source-1";
            dataRow2["Price"] = 30.50;
            dataRow2["Isbn"] = "9789013150991";
            dataRow2["PublicationNumber"] = "NP/FAKE2-BI15";
            dataRow2["License"] = 10;
            dataRow2["Reference"] = "Ref-1";
            dataRow2["SAPIdSoldTo"] = "123456789";
            dataRow2["Name"] = "Company-1";
            dataRow2["SAPId"] = "987654321";
            dataRow2["SAPIdBilling"] = "987654331";
            dataRow2["SAPIdContactPerson"] = "987654331";
            dataRow2["ConPerName"] = "User-1";
            dataRow2["Email"] = "User@commpany-1.comx";
            dataRow2["Postcode"] = "12365478";
            dataRow2["City"] = "city-1";
            dataRow2["InvoiceAddress"] = "Near-Pandupura";
            dataRow2["PhoneNo"] = "123456";
            dataRow2["AddedFrom"] = DigibiebAddedFromType.AccessAllIn;
            dataRow2["TotalAmount"] = 300.50;
            dataRow2["CreditUsed"] = 300;
            dataRow2["NetAmount"] = 0.50;
            dataRow2["InvoiceEmailAddress"] = "user@testcompany.comx";
            dataTable1.Rows.Add(dataRow1);
            dataTable2.Rows.Add(dataRow2);
            salesReport.Tables.Add(dataTable);
            salesReport.Tables.Add(dataTable1);
            salesReport.Tables.Add(dataTable2);
            return salesReport;
        }

        #endregion
    }
}