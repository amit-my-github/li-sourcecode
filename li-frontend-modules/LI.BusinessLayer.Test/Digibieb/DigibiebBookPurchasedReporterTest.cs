using LI.BusinessLayer.Digibieb;
using LI.BusinessLayer.Ftp;
using LI.BusinessLayer.Settings;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Solr.Field;
using LI.Data.Repository.Company;
using LI.Data.Repository.Publisher;
using LI.Model.BusinessModel.Digibieb;
using LI.Model.BusinessModel.Settings;
using LI.SolrClient;
using LI.SolrClient.Configuration;
using LI.SolrClient.Results;
using LI.SolrClient.Search;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;

namespace LI.BusinessLayer.Test.Digibieb
{

    /// <summary>
    /// Digibieb book purchased reporter test class
    /// </summary>
    [TestClass]
    public class DigibiebBookPurchasedReporterTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IDigibiebBookPurchasedReporter _target;

        /// <summary>
        /// The mock mail sender
        /// </summary>
        private Mock<IDigibiebMailSender> _mockMailSender;

        /// <summary>
        /// The mock book purchase repository
        /// </summary>
        private Mock<IBookPurchaseRepository> _mockBookPurchaseRepository;

        /// <summary>
        /// The mock knowhow customer integration repository
        /// </summary>
        private Mock<IKnowhowCustomerIntegrationRepository> _mockKnowhowCustomerIntegrationRepository;

        /// <summary>
        /// The mock digibieb book purchased report generator
        /// </summary>
        private Mock<IDigibiebBookPurchasedReportGenerator> _mockDigibiebBookPurchasedReportGenerator;

        /// <summary>
        /// The mock batch job provider
        /// </summary>
        private Mock<IBatchJobProvider> _mockBatchJobProvider;

        /// <summary>
        /// The mock file wrapper
        /// </summary>
        private Mock<ISftpUploader> _mockSftpUploader;

        /// <summary>
        /// The mock batch job manager
        /// </summary>
        private Mock<IBatchJobManager> _mockBatchJobManager;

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
            _mockMailSender = new Mock<IDigibiebMailSender>();
            _mockBookPurchaseRepository = new Mock<IBookPurchaseRepository>();
            _mockKnowhowCustomerIntegrationRepository = new Mock<IKnowhowCustomerIntegrationRepository>();
            _mockDigibiebBookPurchasedReportGenerator = new Mock<IDigibiebBookPurchasedReportGenerator>();
            MockSolrSearcher = new Mock<ISolrSearcher>();
            _mockBatchJobProvider = new Mock<IBatchJobProvider>();
            _mockSftpUploader = new Mock<ISftpUploader>();
            _mockBatchJobManager = new Mock<IBatchJobManager>();
            _target = new DigibiebBookPurchasedReporter(SubSiteCode.LegalIntelligence, _mockBookPurchaseRepository.Object, _mockMailSender.Object, _mockKnowhowCustomerIntegrationRepository.Object, _mockDigibiebBookPurchasedReportGenerator.Object, MockSolrSearcher.Object, _mockBatchJobProvider.Object, _mockSftpUploader.Object, _mockBatchJobManager.Object)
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
        /// Scenario: Test method is verifying, send mail to publisher .
        /// Expectation: Expected result should be no publisher found.
        /// </summary>
        [TestMethod]
        public void SendToPublisherTest()
        {
            //Arrange 
            var month = 0;
            var year = 0;
            _mockBookPurchaseRepository.Setup(x => x.GetPublishers()).Returns(new List<string>());
            _mockBookPurchaseRepository.Setup(x => x.GetBooksByPublisher(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>())).Returns(BookSalesReport.Clone);
            _mockBatchJobProvider.Setup(x => x.GetStatus(It.IsAny<string>())).Returns(true);
            _mockBatchJobManager.Setup(x => x.AddBatchJobExecutionDetails(It.IsAny<BatchJobRunData>())).Verifiable();
            _mockBatchJobManager.Setup(x => x.UpdateBatchJobExecutionDetails(It.IsAny<BatchJobRunData>())).Verifiable();

            //Act
            var actual = _target.SendToPublisher(month, year);


            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(ResponseStatus.PublisherNotFound, actual, "Result should not be null");
            _mockBatchJobManager.Verify(x => x.AddBatchJobExecutionDetails(It.IsAny<BatchJobRunData>()), Times.Once);
            _mockBatchJobManager.Verify(x => x.UpdateBatchJobExecutionDetails(It.IsAny<BatchJobRunData>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method is verifying, send mail to publisher .
        /// Expectation: Expected result should be sales report sent successfully.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void SalesReportTest()
        {
            //Arrange 
            var month = 0;
            var year = 0;
            var purchasedBooks = BookSalesReport;
            _mockBookPurchaseRepository.Setup(x => x.GetPublishers()).Returns(new List<string> { "Kluwer" });
            _mockBookPurchaseRepository.Setup(x => x.GetBooksByPublisher(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>())).Returns(BookSalesReport);
            _mockDigibiebBookPurchasedReportGenerator.Setup(x => x.ExportToExcel(It.IsAny<DataSet>(), It.IsAny<string>())).Returns(GetBytes);
            _mockKnowhowCustomerIntegrationRepository.Setup(x => x.GetPublisherInfo(It.IsAny<string>())).Returns(PublisherInfo);
            MockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(Isbn);
            _mockMailSender.Setup(x => x.SendReportToPublisher(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<byte[]>()));
            _mockBatchJobProvider.Setup(x => x.GetStatus(It.IsAny<string>())).Returns(true);
            _mockBatchJobManager.Setup(x => x.AddBatchJobExecutionDetails(It.IsAny<BatchJobRunData>())).Verifiable();
            _mockBatchJobManager.Setup(x => x.UpdateBatchJobExecutionDetails(It.IsAny<BatchJobRunData>())).Verifiable();

            //Act
            var actual = _target.SendToPublisher(month, year);

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(12345, purchasedBooks.Tables[0].Rows[0].Field<int>("SourceId"), "Source should be same");
            Assert.AreEqual("9789013150991", purchasedBooks.Tables[0].Rows[0].Field<string>("Isbn"), "Isbn should be same");
            Assert.AreEqual("NP/FAKE2-BI15", purchasedBooks.Tables[0].Rows[0].Field<string>("PublicationNumber"), "PublicationNumber should be same");
            Assert.AreEqual("Near-Pandupura", purchasedBooks.Tables[0].Rows[0].Field<string>("Address"), "Address should be same");
            Assert.AreEqual("123456", purchasedBooks.Tables[0].Rows[0].Field<string>("PhoneNo"), "PhoneNo should be same");
            Assert.AreEqual("123456789", purchasedBooks.Tables[0].Rows[0].Field<string>("SAPIdSoldTo"), "SAPIdSoldTo should be same");
            Assert.AreEqual(ResponseStatus.Success, actual, "Result should not be null");
            _mockBatchJobManager.Verify(x => x.AddBatchJobExecutionDetails(It.IsAny<BatchJobRunData>()), Times.Once);
            _mockBatchJobManager.Verify(x => x.UpdateBatchJobExecutionDetails(It.IsAny<BatchJobRunData>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method is verifying, send mail to publisher .
        /// Expectation: Expected result no sales record found.
        /// </summary>
        [TestMethod]
        public void NoSalesRecordFoundTest()
        {
            //Arrange 
            var month = 0;
            var year = 0;
            _mockBookPurchaseRepository.Setup(x => x.GetPublishers()).Returns(new List<string> { "Kluwer" });
            _mockBookPurchaseRepository.Setup(x => x.GetBooksByPublisher(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>())).Returns(BookSalesReport.Clone);
            _mockBatchJobProvider.Setup(x => x.GetStatus(It.IsAny<string>())).Returns(true);
            _mockBatchJobManager.Setup(x => x.AddBatchJobExecutionDetails(It.IsAny<BatchJobRunData>())).Verifiable();
            _mockBatchJobManager.Setup(x => x.UpdateBatchJobExecutionDetails(It.IsAny<BatchJobRunData>())).Verifiable();

            //Act
            var actual = _target.SendToPublisher(month, year);


            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(ResponseStatus.Success, actual, "Result should not be null");
            _mockBatchJobManager.Verify(x => x.AddBatchJobExecutionDetails(It.IsAny<BatchJobRunData>()), Times.Once);
            _mockBatchJobManager.Verify(x => x.UpdateBatchJobExecutionDetails(It.IsAny<BatchJobRunData>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method is verifying, send mail to publisher .
        /// Expectation: Expected result no sales record found.
        /// </summary>
        [TestMethod]
        public void MonthlySalesReportTest()
        {
            //Arrange 
            var month = 5;
            var year = 0;
            _mockBookPurchaseRepository.Setup(x => x.GetPublishers()).Returns(new List<string> { "Kluwer" });
            _mockBookPurchaseRepository.Setup(x => x.GetBooksByPublisher(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>())).Returns(BookSalesReport);
            _mockDigibiebBookPurchasedReportGenerator.Setup(x => x.ExportToExcel(It.IsAny<DataSet>(), It.IsAny<string>())).Returns((byte[])null);
            _mockBatchJobProvider.Setup(x => x.GetStatus(It.IsAny<string>())).Returns(true);
            _mockBatchJobManager.Setup(x => x.AddBatchJobExecutionDetails(It.IsAny<BatchJobRunData>())).Verifiable();
            _mockBatchJobManager.Setup(x => x.UpdateBatchJobExecutionDetails(It.IsAny<BatchJobRunData>())).Verifiable();

            //Act
            var actual = _target.SendToPublisher(month, year);


            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(ResponseStatus.Success, actual, "Result should not be null");
            _mockBatchJobManager.Verify(x => x.AddBatchJobExecutionDetails(It.IsAny<BatchJobRunData>()), Times.Once);
            _mockBatchJobManager.Verify(x => x.UpdateBatchJobExecutionDetails(It.IsAny<BatchJobRunData>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method is verifying, send mail to publisher .
        /// Expectation: Expected result should be same.
        /// </summary>
        [TestMethod]
        public void SqlExceptionHandlingTest()
        {
            //Arrange 
            var month = 0;
            var year = 0;
            _mockBookPurchaseRepository.Setup(x => x.GetPublishers()).Returns(new List<string> { "BJU", "Kluwer" });
            _mockBookPurchaseRepository.SetupSequence(x => x.GetBooksByPublisher(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>())).Returns(BookSalesReport).Throws(MakeSqlException());
            _mockDigibiebBookPurchasedReportGenerator.SetupSequence(x => x.ExportToExcel(It.IsAny<DataSet>(), It.IsAny<string>())).Returns(GetBytes).Returns((byte[])null);
            _mockBatchJobProvider.Setup(x => x.GetStatus(It.IsAny<string>())).Returns(true);
            _mockBatchJobManager.Setup(x => x.AddBatchJobExecutionDetails(It.IsAny<BatchJobRunData>())).Verifiable();
            _mockBatchJobManager.Setup(x => x.UpdateBatchJobExecutionDetails(It.IsAny<BatchJobRunData>())).Verifiable();

            //Act
            var actual = _target.SendToPublisher(month, year);


            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(ResponseStatus.Failure, actual, "Result should not be null");
            _mockBatchJobManager.Verify(x => x.AddBatchJobExecutionDetails(It.IsAny<BatchJobRunData>()), Times.Once);
            _mockBatchJobManager.Verify(x => x.UpdateBatchJobExecutionDetails(It.IsAny<BatchJobRunData>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method is verifying, send mail to publisher .
        /// Expectation: Expected result should be same.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2201:DoNotRaiseReservedExceptionTypes")]
        [TestMethod]
        public void ExceptionHandlingTest()
        {
            //Arrange 
            var month = 0;
            var year = 0;
            _mockBookPurchaseRepository.Setup(x => x.GetPublishers()).Returns(new List<string> { "BJU", "Kluwer" });
            _mockBookPurchaseRepository.SetupSequence(x => x.GetBooksByPublisher(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>())).Returns(BookSalesReport).Throws(new Exception());
            _mockDigibiebBookPurchasedReportGenerator.SetupSequence(x => x.ExportToExcel(It.IsAny<DataSet>(), It.IsAny<string>())).Returns(GetBytes).Returns((byte[])null);
            _mockBatchJobProvider.Setup(x => x.GetStatus(It.IsAny<string>())).Returns(true);
            _mockBatchJobManager.Setup(x => x.AddBatchJobExecutionDetails(It.IsAny<BatchJobRunData>())).Verifiable();
            _mockBatchJobManager.Setup(x => x.UpdateBatchJobExecutionDetails(It.IsAny<BatchJobRunData>())).Verifiable();

            //Act
            var actual = _target.SendToPublisher(month, year);

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(ResponseStatus.Failure, actual, "Result should not be null");
            _mockBatchJobManager.Verify(x => x.AddBatchJobExecutionDetails(It.IsAny<BatchJobRunData>()), Times.Once);
            _mockBatchJobManager.Verify(x => x.UpdateBatchJobExecutionDetails(It.IsAny<BatchJobRunData>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method to send publisher report when batch job is not active.
        /// Expectation: Result should be batch job not active status.
        /// </summary>
        [TestMethod]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        public void SendToPublisherForBatchJobNotActiveTest()
        {
            //Arrange 
            _mockBatchJobProvider.Setup(x => x.GetStatus(It.IsAny<string>())).Returns(false);
            _mockBatchJobManager.Setup(x => x.AddBatchJobExecutionDetails(It.IsAny<BatchJobRunData>())).Verifiable();
            _mockBatchJobManager.Setup(x => x.UpdateBatchJobExecutionDetails(It.IsAny<BatchJobRunData>())).Verifiable();

            //Act
            var actual = _target.SendToPublisher(0, 0);

            //Assert
            Assert.AreEqual(ResponseStatus.BatchJobNotActive, actual);
            _mockBookPurchaseRepository.Verify(x => x.GetPublishers(), Times.Never);
            _mockBookPurchaseRepository.Verify(x => x.GetBooksByPublisher(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>()), Times.Never);
            _mockDigibiebBookPurchasedReportGenerator.Verify(x => x.ExportToExcel(It.IsAny<DataSet>(), It.IsAny<string>()), Times.Never);
            _mockKnowhowCustomerIntegrationRepository.Verify(x => x.GetPublisherInfo(It.IsAny<string>()), Times.Never);
            MockSolrSearcher.Verify(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>()), Times.Never);
            _mockMailSender.Verify(x => x.SendReportToPublisher(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<byte[]>()), Times.Never);
            _mockBatchJobManager.Verify(x => x.AddBatchJobExecutionDetails(It.IsAny<BatchJobRunData>()), Times.Once);
            _mockBatchJobManager.Verify(x => x.UpdateBatchJobExecutionDetails(It.IsAny<BatchJobRunData>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method is verifying last year december month sale.
        /// Expectation: Expected result should contain sale of december month.
        /// </summary>
        [TestMethod]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        public void MonthlySalesReportForLastMonthOfPreviousYearTest()
        {
            //Arrange 
            var month = 12;
            var year = 2020;
            var expectedMonth = 0;
            var expectedYear = 0;
            var expectedPublisher = "";
            _mockBookPurchaseRepository.Setup(x => x.GetPublishers()).Returns(new List<string> { "Kluwer" });
            _mockBookPurchaseRepository.Setup(x => x.GetBooksByPublisher(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>())).Callback((int m, int y, string publisher) =>
            {
                expectedMonth = m;
                expectedYear = y;
                expectedPublisher = publisher;
            }).Returns(DecemberSales);
            _mockDigibiebBookPurchasedReportGenerator.Setup(x => x.ExportToExcel(It.IsAny<DataSet>(), It.IsAny<string>())).Returns(GetBytes);
            _mockKnowhowCustomerIntegrationRepository.Setup(x => x.GetPublisherInfo(It.IsAny<string>())).Returns(PublisherInfo);
            MockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(Isbn);
            _mockMailSender.Setup(x => x.SendReportToPublisher(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<byte[]>()));
            _mockBatchJobProvider.Setup(x => x.GetStatus(It.IsAny<string>())).Returns(true);
            _mockBatchJobManager.Setup(x => x.AddBatchJobExecutionDetails(It.IsAny<BatchJobRunData>())).Verifiable();
            _mockBatchJobManager.Setup(x => x.UpdateBatchJobExecutionDetails(It.IsAny<BatchJobRunData>())).Verifiable();

            //Act
            var actual = _target.SendToPublisher(month, year);

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(12, expectedMonth, "Expected month should be same ");
            Assert.AreEqual(2020, expectedYear, "Expected year should be same");
            Assert.AreEqual("Kluwer", expectedPublisher, "Expected year should be same");
            Assert.AreEqual(ResponseStatus.Success, actual, "Result should not be null");
            _mockBatchJobManager.Verify(x => x.AddBatchJobExecutionDetails(It.IsAny<BatchJobRunData>()), Times.Once);
            _mockBatchJobManager.Verify(x => x.UpdateBatchJobExecutionDetails(It.IsAny<BatchJobRunData>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method is verifying creation of CSV file of kluwer publisher.
        /// Expectation: Expected result should contain sale of december month.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void CsvReportTest()
        {
            //Arrange 
            var month = 12;
            var year = 2020;
            var expectedMonth = 0;
            var expectedYear = 0;
            var expectedPublisher = "";
            _mockBookPurchaseRepository.Setup(x => x.GetPublishers()).Returns(new List<string> { "Kluwer" });
            _mockBookPurchaseRepository.Setup(x => x.GetBooksByPublisher(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>())).Callback((int m, int y, string publisher) =>
            {
                expectedMonth = m;
                expectedYear = y;
                expectedPublisher = publisher;
            }).Returns(DecemberSales);
            _mockDigibiebBookPurchasedReportGenerator.Setup(x => x.ExportToExcel(It.IsAny<DataSet>(), It.IsAny<string>())).Returns(GetBytes);
            _mockKnowhowCustomerIntegrationRepository.Setup(x => x.GetPublisherInfo(It.IsAny<string>())).Returns(PublisherInfo);
            MockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(Isbn);
            _mockMailSender.Setup(x => x.SendReportToPublisher(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<byte[]>()));
            _mockBatchJobProvider.Setup(x => x.GetStatus(It.IsAny<string>())).Returns(true);
            _mockDigibiebBookPurchasedReportGenerator.Setup(x => x.ExportToCsv(It.IsAny<ICollection<LibraryBookPurchasedReportDetails>>())).Returns(@"D:\Temp\LILibrary_Monthly_BookOrder_Report_20210512_155858612.csv");
            _mockSftpUploader.Setup(x => x.Upload(It.IsAny<string>())).Verifiable();
            _mockBatchJobManager.Setup(x => x.AddBatchJobExecutionDetails(It.IsAny<BatchJobRunData>())).Verifiable();
            _mockBatchJobManager.Setup(x => x.UpdateBatchJobExecutionDetails(It.IsAny<BatchJobRunData>())).Verifiable();

            //Act
            var actual = _target.SendToPublisher(month, year);

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(12, expectedMonth, "Expected month should be same ");
            Assert.AreEqual(2020, expectedYear, "Expected year should be same");
            Assert.AreEqual("Kluwer", expectedPublisher, "Expected year should be same");
            Assert.AreEqual(ResponseStatus.Success, actual, "Result should not be null");
            _mockSftpUploader.Verify(x => x.Upload(It.IsAny<string>()), Times.Once);
            _mockBatchJobManager.Verify(x => x.AddBatchJobExecutionDetails(It.IsAny<BatchJobRunData>()), Times.Once);
            _mockBatchJobManager.Verify(x => x.UpdateBatchJobExecutionDetails(It.IsAny<BatchJobRunData>()), Times.Once);
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the book sales report.
        /// </summary>
        /// <value>
        /// The book sales report.
        /// </value>
        private static DataSet BookSalesReport
        {
            get
            {
                var salesReport = new DataSet("Book")
                {
                    Locale = CultureInfo.InvariantCulture
                };
                var dataTable = new DataTable("BookSales")
                {
                    Locale = CultureInfo.InvariantCulture
                };
                dataTable.Clear();
                dataTable.Columns.Add("PurchasedDate", typeof(string));
                dataTable.Columns.Add("Source", typeof(string));
                dataTable.Columns.Add("Price", typeof(decimal));
                dataTable.Columns.Add("Isbn", typeof(string));
                dataTable.Columns.Add("PublicationNumber", typeof(string));
                dataTable.Columns.Add("License", typeof(int));
                dataTable.Columns.Add("Reference", typeof(string));
                dataTable.Columns.Add("SAPIdSoldTo", typeof(string));
                dataTable.Columns.Add("Name", typeof(string));
                dataTable.Columns.Add("SAPId", typeof(string));
                dataTable.Columns.Add("ConPerName", typeof(string));
                dataTable.Columns.Add("Email", typeof(string));
                dataTable.Columns.Add("Postcode", typeof(string));
                dataTable.Columns.Add("City", typeof(string));
                dataTable.Columns.Add("Address", typeof(string));
                dataTable.Columns.Add("PhoneNo", typeof(string));
                dataTable.Columns.Add("AddedFrom", typeof(string));
                dataTable.Columns.Add("SourceId", typeof(int));
                var dataRow = dataTable.NewRow();
                dataRow["PurchasedDate"] = "11-06-19";
                dataRow["Source"] = "";
                dataRow["Price"] = 30.50;
                dataRow["Isbn"] = "9789013150991";
                dataRow["PublicationNumber"] = "NP/FAKE2-BI15";
                dataRow["License"] = 10;
                dataRow["Reference"] = "Ref-1";
                dataRow["SAPIdSoldTo"] = "123456789";
                dataRow["Name"] = "Company-1";
                dataRow["SAPId"] = "987654321";
                dataRow["ConPerName"] = "User-1";
                dataRow["Email"] = "User@commpany-1.comx";
                dataRow["Postcode"] = "12365478";
                dataRow["City"] = "city-1";
                dataRow["Address"] = "Near-Pandupura";
                dataRow["PhoneNo"] = "123456";
                dataRow["AddedFrom"] = DigibiebAddedFromType.Shopping;
                dataRow["SourceId"] = 12345;
                dataTable.Rows.Add(dataRow);
                salesReport.Tables.Add(dataTable);
                return salesReport;
            }
        }

        /// <summary>
        /// Gets the publisher information.
        /// </summary>
        /// <value>
        /// The publisher information.
        /// </value>
        private static DataSet PublisherInfo
        {
            get
            {
                var salesReport = new DataSet("Publisher")
                {
                    Locale = CultureInfo.InvariantCulture
                };
                var dataTable = new DataTable("Piblsiher")
                {
                    Locale = CultureInfo.InvariantCulture
                };
                dataTable.Clear();
                dataTable.Columns.Add("BillingEmailAddress", typeof(string));
                dataTable.Columns.Add("BillingMethod", typeof(string));
                dataTable.Columns.Add("DefaultLanguage", typeof(string));
                var dataRow = dataTable.NewRow();
                dataRow["BillingEmailAddress"] = "publisher@li.comx";
                dataRow["BillingMethod"] = KnowhowBillingMethodType.Monthly;
                dataRow["DefaultLanguage"] = CultureCode.DutchNetherlands;
                dataTable.Rows.Add(dataRow);
                salesReport.Tables.Add(dataTable);
                return salesReport;
            }
        }

        /// <summary>
        /// Gets the isbn.
        /// </summary>
        /// <value>
        /// The isbn.
        /// </value>
        private static SolrResult Isbn
        {
            get
            {
                return new SolrResult
                {
                    NumberFound = 1,
                    Documents = new List<SolrDocument>
                    {
                        new SolrDocument
                        {
                            Fields = new List<DocumentField>
                            {
                                new DocumentField(SearchIndex.Source, new[] {"Source-1"}),
                                new DocumentField(SearchIndex.IsbnIssn, "9789013150991"),
                                new DocumentField(SearchIndex.PublicationNumber, "NP/FAKE2-BI15"),
                                new DocumentField(SearchIndex.SourceId, 12345),
                            }
                        }
                    }
                };
            }
        }


        /// <summary>
        /// Gets the get bytes.
        /// </summary>
        /// <value>
        /// The get bytes.
        /// </value>
        private static byte[] GetBytes
        {
            get
            {
                const string someScenario = "R0lGODlhAQABAIAAAAAAAAAAACH5BAAAAAAALAAAAAABAAEAAAICTAEAOw==";
                return Convert.FromBase64String(someScenario);
            }
        }

        /// <summary>
        /// Makes the SQL exception.
        /// </summary>
        /// <returns>
        /// Returns SQL exception
        /// </returns>
        private static SqlException MakeSqlException()
        {
            SqlException exception = null;
            try
            {
                using (var conn = new SqlConnection(@"Data Source=.;Database=GUARANTEED_TO_FAIL;Connection Timeout=1"))
                {
                    conn.Open();
                }
            }
            catch (SqlException ex)
            {
                exception = ex;
            }
            return exception;
        }

        /// <summary>
        /// Gets the december sales.
        /// </summary>
        /// <value>
        /// The december sales.
        /// </value>
        private static DataSet DecemberSales
        {
            get
            {
                var salesReport = new DataSet("Book")
                {
                    Locale = CultureInfo.InvariantCulture
                };
                var dataTable = new DataTable("BookSales")
                {
                    Locale = CultureInfo.InvariantCulture
                };
                dataTable.Clear();
                dataTable.Columns.Add("PurchasedDate", typeof(string));
                dataTable.Columns.Add("Source", typeof(string));
                dataTable.Columns.Add("Price", typeof(decimal));
                dataTable.Columns.Add("Isbn", typeof(string));
                dataTable.Columns.Add("PublicationNumber", typeof(string));
                dataTable.Columns.Add("License", typeof(int));
                dataTable.Columns.Add("Reference", typeof(string));
                dataTable.Columns.Add("Name", typeof(string));
                dataTable.Columns.Add("SAPId", typeof(string));
                dataTable.Columns.Add("ConPerName", typeof(string));
                dataTable.Columns.Add("Email", typeof(string));
                dataTable.Columns.Add("Postcode", typeof(string));
                dataTable.Columns.Add("City", typeof(string));
                dataTable.Columns.Add("Address", typeof(string));
                dataTable.Columns.Add("PhoneNo", typeof(string));
                dataTable.Columns.Add("AddedFrom", typeof(string));
                dataTable.Columns.Add("SourceId", typeof(int));
                var dataRow = dataTable.NewRow();
                dataRow["PurchasedDate"] = "01-12-2020";
                dataRow["Source"] = "";
                dataRow["Price"] = 30.50;
                dataRow["Isbn"] = "9789013150991";
                dataRow["PublicationNumber"] = "NP/FAKE2-BI15";
                dataRow["License"] = 10;
                dataRow["Reference"] = "Ref-1";
                dataRow["Name"] = "Company-1";
                dataRow["SAPId"] = "987654321";
                dataRow["ConPerName"] = "User-1";
                dataRow["Email"] = "User@commpany-1.comx";
                dataRow["Postcode"] = "12365478";
                dataRow["City"] = "city-1";
                dataRow["Address"] = "Near-Pandupura";
                dataRow["PhoneNo"] = "123456";
                dataRow["AddedFrom"] = DigibiebAddedFromType.Shopping;
                dataRow["SourceId"] = 12345;
                dataTable.Rows.Add(dataRow);
                salesReport.Tables.Add(dataTable);
                return salesReport;
            }
        }

        #endregion

    }
}