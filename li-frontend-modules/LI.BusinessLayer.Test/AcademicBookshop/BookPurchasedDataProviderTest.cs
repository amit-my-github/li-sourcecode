using LI.BusinessLayer.AcademicBookshop;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Solr.Field;
using LI.Data.Repository.AcademicBookshop;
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

namespace LI.BusinessLayer.Test.AcademicBookshop
{
    /// <summary>
    /// Book purchased data provider test class
    /// </summary>
    [TestClass]
    public class BookPurchasedDataProviderTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IBookPurchasedDataProvider _target;

        /// <summary>
        /// The mock book purchase repository
        /// </summary>
        private Mock<IBookshopOrderRepository> _mockBookshopOrderRepository;

        /// <summary>
        /// The mock solr searcher
        /// </summary>
        private Mock<ISolrSearcher> _mockSolrSearcher;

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
            _mockBookshopOrderRepository = new Mock<IBookshopOrderRepository>();
            _mockSolrSearcher = new Mock<ISolrSearcher>();
            _target = new BookPurchasedDataProvider(SubSiteCode.LegalIntelligence, _mockBookshopOrderRepository.Object, _mockSolrSearcher.Object)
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
        /// Scenario: Test method to get book data.
        /// Expectation: Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void GetBookDataTest()
        {
            //Arrange 
            var publishers = new List<string> { "Wolters Kluwer" };
            _mockBookshopOrderRepository.Setup(x => x.GetBooksByPublisher(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<ICollection<string>>())).Returns(Books);
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(SolrResult);

            //Act
            var actual = _target.GetBookData(0, 0, publishers);

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual("1", actual.Tables[0].Rows[0].Field<string>("DocumentId"));
            Assert.AreEqual("Sfeerovergangen in de winstsfeer - druk: 1 - 2022", actual.Tables[0].Rows[0].Field<string>("Source"));
            Assert.AreEqual("9789013150991", actual.Tables[0].Rows[0].Field<string>("Isbn"));
            Assert.AreEqual(77.52m, actual.Tables[0].Rows[0].Field<decimal>("RegularPrice"));
            Assert.AreEqual(80.27m, actual.Tables[0].Rows[0].Field<decimal>("ActualTotalPrice"));
            Assert.AreEqual(73.64m, actual.Tables[0].Rows[0].Field<decimal>("ActualPrice"));
            Assert.AreEqual("User-1@commpany-1.comx", actual.Tables[0].Rows[0].Field<string>("EmailAddress"));
            Assert.AreEqual("User-1", actual.Tables[0].Rows[0].Field<string>("UserName"));
            Assert.AreEqual("Company-1", actual.Tables[0].Rows[0].Field<string>("CompanyName"));
            Assert.AreEqual("2", actual.Tables[1].Rows[0].Field<string>("DocumentId"));
            Assert.AreEqual("Sfeerovergangen in de winstsfeer - druk: 1 - 2021", actual.Tables[1].Rows[0].Field<string>("Source"));
            Assert.AreEqual("9789013150992", actual.Tables[1].Rows[0].Field<string>("Isbn"));
            Assert.AreEqual("LI00004001", actual.Tables[1].Rows[0].Field<string>("CustomerOrderReference"));
            Assert.AreEqual("Wolters Kluwer", actual.Tables[1].Rows[0].Field<string>("Publisher"));
            Assert.AreEqual(UniversityAffiliationType.Employee, actual.Tables[1].Rows[0].Field<string>("UniversityUserType"));
            Assert.AreEqual("User-1@commpany-1.comx", actual.Tables[1].Rows[0].Field<string>("EmailAddress"));
            Assert.AreEqual("User-1", actual.Tables[1].Rows[0].Field<string>("UserName"));
            Assert.AreEqual("Company-1", actual.Tables[1].Rows[0].Field<string>("CompanyName"));
            _mockSolrSearcher.Verify(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>()), Times.Exactly(2));
        }

        /// <summary>
        /// Scenario: Test method to get book data.
        /// Expectation: Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void GetBookDataWhenNoDataFoundInSolrTest()
        {
            //Arrange 
            var publishers = new List<string> { "Wolters Kluwer" };
            _mockBookshopOrderRepository.Setup(x => x.GetBooksByPublisher(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<ICollection<string>>())).Returns(Books);
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns((SolrResult)null);

            //Act
            var actual = _target.GetBookData(0, 0, publishers);

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual("1", actual.Tables[0].Rows[0].Field<string>("DocumentId"));
            Assert.AreEqual("Sfeerovergangen in de winstsfeer - druk: 1 - 2022", actual.Tables[0].Rows[0].Field<string>("Source"));
            Assert.AreEqual("9789013150991", actual.Tables[0].Rows[0].Field<string>("Isbn"));
            Assert.AreEqual(77.52m, actual.Tables[0].Rows[0].Field<decimal>("RegularPrice"));
            Assert.AreEqual(80.27m, actual.Tables[0].Rows[0].Field<decimal>("ActualTotalPrice"));
            Assert.AreEqual(73.64m, actual.Tables[0].Rows[0].Field<decimal>("ActualPrice"));
            Assert.AreEqual("User-1@commpany-1.comx", actual.Tables[0].Rows[0].Field<string>("EmailAddress"));
            Assert.AreEqual("User-1", actual.Tables[0].Rows[0].Field<string>("UserName"));
            Assert.AreEqual("Company-1", actual.Tables[0].Rows[0].Field<string>("CompanyName"));
            Assert.AreEqual("2", actual.Tables[1].Rows[0].Field<string>("DocumentId"));
            Assert.AreEqual("Sfeerovergangen in de winstsfeer - druk: 1 - 2021", actual.Tables[1].Rows[0].Field<string>("Source"));
            Assert.AreEqual("9789013150992", actual.Tables[1].Rows[0].Field<string>("Isbn"));
            Assert.AreEqual("LI00004001", actual.Tables[1].Rows[0].Field<string>("CustomerOrderReference"));
            Assert.AreEqual("Wolters Kluwer", actual.Tables[1].Rows[0].Field<string>("Publisher"));
            Assert.AreEqual(UniversityAffiliationType.Employee, actual.Tables[1].Rows[0].Field<string>("UniversityUserType"));
            Assert.AreEqual("User-1@commpany-1.comx", actual.Tables[1].Rows[0].Field<string>("EmailAddress"));
            Assert.AreEqual("User-1", actual.Tables[1].Rows[0].Field<string>("UserName"));
            Assert.AreEqual("Company-1", actual.Tables[1].Rows[0].Field<string>("CompanyName"));
            _mockSolrSearcher.Verify(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>()), Times.Exactly(2));
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Purchased books.
        /// </summary>
        /// <returns>
        /// Returns purchased books
        /// </returns>
        private static DataSet PurchasedBooks()
        {
            var purchasedBooks = new DataSet { Locale = CultureInfo.InvariantCulture };
            var dataTable = new DataTable { Locale = CultureInfo.InvariantCulture };
            dataTable.Columns.Add("OrderDate", typeof(DateTime));
            dataTable.Columns.Add("Source", typeof(string));
            dataTable.Columns.Add("Isbn", typeof(string));
            dataTable.Columns.Add("RegularPrice", typeof(decimal));
            dataTable.Columns.Add("ActualTotalPrice", typeof(decimal));
            dataTable.Columns.Add("Quantity", typeof(int));
            dataTable.Columns.Add("CompanyName", typeof(string));
            dataTable.Columns.Add("EmailAddress", typeof(string));
            dataTable.Columns.Add("ActualPrice", typeof(decimal));
            dataTable.Columns.Add("DocumentId", typeof(string));
            dataTable.Columns.Add("UserName", typeof(string));

            var dataRow = dataTable.NewRow();
            dataRow["OrderDate"] = new DateTime(2022, 08, 17);
            dataRow["Source"] = "Sfeerovergangen in de winstsfeer - druk: 1 - 2022";
            dataRow["Isbn"] = "9789013150991";
            dataRow["RegularPrice"] = 77.52;
            dataRow["ActualTotalPrice"] = 80.27;
            dataRow["Quantity"] = 1;
            dataRow["CompanyName"] = "Company-1";
            dataRow["EmailAddress"] = "User-1@commpany-1.comx";
            dataRow["ActualPrice"] = 73.64;
            dataRow["DocumentId"] = "1";
            dataRow["UserName"] = "User-1";
            dataTable.Rows.Add(dataRow);

            purchasedBooks.Tables.Add(dataTable);
            return purchasedBooks;
        }

        /// <summary>
        /// Opens access books.
        /// </summary>
        /// <returns>
        /// Returns opens access books
        /// </returns>
        private static DataSet OpenAccessBooks()
        {
            var openAccessBooks = new DataSet { Locale = CultureInfo.InvariantCulture };
            var dataTable = new DataTable { Locale = CultureInfo.InvariantCulture };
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

            var dataRow = dataTable.NewRow();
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

            openAccessBooks.Tables.Add(dataTable);
            return openAccessBooks;
        }

        /// <summary>
        /// Books.
        /// </summary>
        /// <returns>
        /// Returns books
        /// </returns>
        private static DataSet Books()
        {
            var books = new DataSet { Locale = CultureInfo.InvariantCulture };
            var purchasedBooks = PurchasedBooks().Tables[0].Copy();
            purchasedBooks.TableName = "PurchasedBooks";
            books.Tables.Add(purchasedBooks);
            var openAccessBooks = OpenAccessBooks().Tables[0].Copy();
            openAccessBooks.TableName = "OpenAccessBooks";
            books.Tables.Add(openAccessBooks);
            return books;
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
                                new DocumentField(SearchIndex.Id, "1"),
                            }
                        },
                        new SolrDocument
                        {
                            Fields = new List<DocumentField>
                            {
                                new DocumentField(SearchIndex.Source, new[] {"Sfeerovergangen in de winstsfeer - druk: 1 - 2021"}),
                                new DocumentField(SearchIndex.IsbnIssn, "9789013150992"),
                                new DocumentField(SearchIndex.PublicationNumber, "NP/FAKE2-BI16"),
                                new DocumentField(SearchIndex.Id, "2"),
                            }
                        }
                    }
                };
            }
        }

        #endregion
    }
}