using LI.BusinessLayer.AcademicBookshop;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;

namespace LI.BusinessLayer.Test.AcademicBookshop
{
    /// <summary>
    /// Book purchased report generator test class
    /// </summary>
    [TestClass]
    public class BookPurchasedReportGeneratorTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IBookPurchasedReportGenerator _target;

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
            _target = new BookPurchasedReportGenerator(SubSiteCode.LegalIntelligence)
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
        /// Scenario: Generate monthly sales reports for publishers.
        /// Expectation: Expected result should not be null and contain transaction details of academic books.
        /// </summary>
        [TestMethod]
        public void GenerateMonthlySalesTest()
        {
            //Arrange
            const string fileName = "Academic_eBookshop_Monthly_BookOrder_Report_20220816_124350603.xlsx";
            var books = BooksData();

            //Act
            var actual = _target.ExportToExcel(books, CultureCode.EnglishUnitedStates, fileName);

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreNotSame(0, actual.Length, "Result should not be null");
        }

        /// <summary>
        /// Scenario: Generate monthly sales reports for publishers.
        /// Expectation: Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void MonthlySalesNullableTest()
        {
            //Arrange
            const string fileName = "Academic_eBookshop_Monthly_BookOrder_Report_20220816_124350603.xlsx";

            //Act
            var actual = _target.ExportToExcel(null, CultureCode.EnglishUnitedStates, fileName);

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(0, actual.Length, "Result should not be null");
        }

        /// <summary>
        /// Scenario: Test method to test WoltersKluwerExport method.
        /// Expectation: Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void WoltersKluwerExportTest()
        {
            //Arrange
            var books = BooksData();
            const string fileName = "Internal_Academic_eBookshop_Monthly_BookOrder_Report_20220816_124350603.xlsx";

            //Act
            var actual = _target.WoltersKluwerExport(books, CultureCode.EnglishUnitedStates, fileName, Publishers);

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreNotSame(0, actual.Length, "Result should not be null");
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Books data.
        /// </summary>
        /// <returns>
        /// Returns books data
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        private static DataSet BooksData()
        {
            var booksData = new DataSet { Locale = CultureInfo.InvariantCulture };
            var dataTable = new DataTable { Locale = CultureInfo.InvariantCulture };
            dataTable.Columns.Add("OrderDate", typeof(DateTime));
            dataTable.Columns.Add("Source", typeof(string));
            dataTable.Columns.Add("Isbn", typeof(string));
            dataTable.Columns.Add("RegularPrice", typeof(decimal));
            dataTable.Columns.Add("ActualTotalPrice", typeof(decimal));
            dataTable.Columns.Add("Quantity", typeof(int));
            dataTable.Columns.Add("PublicationNumber", typeof(string));
            dataTable.Columns.Add("CompanyName", typeof(string));
            dataTable.Columns.Add("EmailAddress", typeof(string));
            dataTable.Columns.Add("ActualPrice", typeof(decimal));
            dataTable.Columns.Add("DocumentId", typeof(string));
            dataTable.Columns.Add("UserName", typeof(string));
            dataTable.Columns.Add("Publisher", typeof(string));
            dataTable.Columns.Add("CustomerOrderReference", typeof(string));

            var dataRow = dataTable.NewRow();
            dataRow["OrderDate"] = new DateTime(2022, 08, 17);
            dataRow["Source"] = "Sfeerovergangen in de winstsfeer - druk: 1 - 2022";
            dataRow["Isbn"] = "9789013150991";
            dataRow["RegularPrice"] = 77.52;
            dataRow["ActualTotalPrice"] = 80.27;
            dataRow["Quantity"] = 1;
            dataRow["PublicationNumber"] = "NP/FAKE2-BI15";
            dataRow["CompanyName"] = "Company-1";
            dataRow["EmailAddress"] = "User-1@commpany-1.comx";
            dataRow["ActualPrice"] = 73.64;
            dataRow["DocumentId"] = "1";
            dataRow["UserName"] = "User-1";
            dataRow["Publisher"] = "Wolters Kluwer";
            dataRow["CustomerOrderReference"] = "00001051";
            dataTable.Rows.Add(dataRow);
            dataTable.TableName = "PurchasedBooks";

            booksData.Tables.Add(dataTable);

            dataTable = new DataTable { Locale = CultureInfo.InvariantCulture };
            dataTable.Columns.Add("OrderDate", typeof(DateTime));
            dataTable.Columns.Add("Source", typeof(string));
            dataTable.Columns.Add("Isbn", typeof(string));
            dataTable.Columns.Add("CustomerOrderReference", typeof(string));
            dataTable.Columns.Add("Publisher", typeof(string));
            dataTable.Columns.Add("CompanyName", typeof(string));
            dataTable.Columns.Add("EmailAddress", typeof(string));
            dataTable.Columns.Add("UniversityUserType", typeof(string));
            dataTable.Columns.Add("DocumentId", typeof(string));
            dataTable.Columns.Add("UserName", typeof(string));

            dataRow = dataTable.NewRow();
            dataRow["OrderDate"] = new DateTime(2022, 08, 17);
            dataRow["Source"] = "Sfeerovergangen in de winstsfeer - druk: 1 - 2021";
            dataRow["Isbn"] = "9789013150992";
            dataRow["CustomerOrderReference"] = "LI00004001";
            dataRow["Publisher"] = "Wolters Kluwer";
            dataRow["CompanyName"] = "Company-1";
            dataRow["EmailAddress"] = "User-1@commpany-1.comx";
            dataRow["UniversityUserType"] = UniversityAffiliationType.Employee;
            dataRow["DocumentId"] = "2";
            dataRow["UserName"] = "User-1";
            dataTable.Rows.Add(dataRow);
            dataTable.TableName = "OpenAccessBooks";

            booksData.Tables.Add(dataTable);
            return booksData;
        }

        /// <summary>
        /// Gets the publishers.
        /// </summary>
        /// <value>
        /// The publishers.
        /// </value>
        private static ICollection<string> Publishers => new List<string> { "Wolters Kluwer" };

        #endregion
    }
}