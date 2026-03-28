using LI.BusinessLayer.Mail;
using LI.BusinessLayer.Messaging.Producers;
using LI.BusinessLayer.Report.Library;
using LI.BusinessLayer.Test.Common;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.Report;
using LI.Core.Extensions;
using LI.Data.Repository.Publisher;
using LI.Model.BusinessModel.Mail;
using LI.Model.BusinessModel.Reports.Library;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;

namespace LI.BusinessLayer.Test.Report.Library
{
    /// <summary>
    /// Library report sender test.
    /// </summary>
    [TestClass]
    public class LibraryReportSenderTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target.
        /// </summary>
        private LibraryReportSender _target;

        /// <summary>
        /// The mock event producer
        /// </summary>
        private Mock<IEventProducer> _mockEventProducer;

        /// <summary>
        /// The mock library report excel generator
        /// </summary>
        private Mock<ILibraryReportExcelGenerator> _mockLibraryReportExcelGenerator;

        /// <summary>
        /// The mock mail manager
        /// </summary>
        private Mock<IMailManager> _mockMailManager;

        /// <summary>
        /// The mock digibieb unit of work
        /// </summary>
        private Mock<IDigibiebUnitOfWork> _mockDigibiebUnitOfWork;

        /// <summary>
        /// The mock library report exporter
        /// </summary>
        private Mock<ILibraryReportExporter> _mockLibraryReportExporter;

        /// <summary>
        /// The mock library report data provider
        /// </summary>
        private Mock<ILibraryReportDataProvider> _mockLibraryReportDataProvider;

        #endregion

        #region Additional test attributes

        /// <summary>
        /// Use TestInitialize to run code before running each test
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _mockEventProducer = new Mock<IEventProducer>();
            _mockLibraryReportExcelGenerator = new Mock<ILibraryReportExcelGenerator>();
            _mockMailManager = new Mock<IMailManager>();
            _mockDigibiebUnitOfWork = new Mock<IDigibiebUnitOfWork>();
            _mockLibraryReportExporter = new Mock<ILibraryReportExporter>();
            _mockLibraryReportDataProvider = new Mock<ILibraryReportDataProvider>();
            _target = new LibraryReportSender("LI", _mockEventProducer.Object, _mockDigibiebUnitOfWork.Object, _mockLibraryReportExcelGenerator.Object, _mockMailManager.Object, _mockLibraryReportExporter.Object, _mockLibraryReportDataProvider.Object)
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
        /// Scenario: Test method to send book sales statistics report data.
        /// Expectation: Result should be same as expected
        /// </summary>
        [TestMethod]
        public void SendLibraryBookSalesStatisticsTest()
        {
            //Arrange
            _mockEventProducer.Setup(x => x.Produce(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<BusinessLayer.Messaging.Models.Reports.ExportLibraryBookSalesStatisticsReportEvent>())).Verifiable();

            //Act
            _target.SendLibraryBookSalesStatisticsReportData(LibraryBookSalesStatisticsReportRequest);

            //Assert
            _mockEventProducer.Verify(x => x.Produce(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<BusinessLayer.Messaging.Models.Reports.ExportLibraryBookSalesStatisticsReportEvent>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method to send book sales statistics when no company has been selected.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void SendLibraryBookSalesStatisticsReportWithAllCompanyTest()
        {
            //Arrange
            _mockDigibiebUnitOfWork.Setup(x => x.BookPurchaseRepository.GetLibraryBookSalesStatistics(It.IsAny<Data.Repository.Publisher.Request.LibraryBookSalesStatisticsReportRequest>(), It.IsAny<int?>())).Returns(BookSalesStatistics);
            _mockDigibiebUnitOfWork.Setup(x => x.CompanyRepository.GetCompaniesByName(string.Empty, 0, false)).Returns(CompanyData);
            _mockLibraryReportExcelGenerator.Setup(x => x.GetReportData(It.IsAny<DataSet>())).Returns(Bytes);
            _mockDigibiebUnitOfWork.Setup(x => x.AppUserRepository.GetEmailByUserId(It.IsAny<int>())).Returns("admin@li.comx");
            _mockMailManager.Setup(x => x.SendMail(It.IsAny<MailData>())).Returns(true).Verifiable();

            //Act
            _target.SendLibraryBookSalesStatistics(LibraryBookSalesStatisticsReportRequest);

            //Assert
            _mockLibraryReportExcelGenerator.Verify(x => x.GetReportData(It.IsAny<DataSet>()), Times.Once);
            _mockDigibiebUnitOfWork.Verify(x => x.CompanyRepository.GetCompaniesByName(string.Empty, 0, false), Times.Once);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method to send book sales statistics with selected company.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void SendLibraryBookSalesStatisticsReportWithSelectedCompanyTest()
        {
            //Arrange
            var request = LibraryBookSalesStatisticsReportRequest;
            request.CompanyIds.AddRange(new List<int> { 1, 2 });
            _mockDigibiebUnitOfWork.Setup(x => x.BookPurchaseRepository.GetLibraryBookSalesStatistics(It.IsAny<Data.Repository.Publisher.Request.LibraryBookSalesStatisticsReportRequest>(), It.IsAny<int?>())).Returns(BookSalesStatistics);
            _mockLibraryReportExcelGenerator.Setup(x => x.GetReportData(It.IsAny<DataSet>())).Returns(Bytes);
            _mockDigibiebUnitOfWork.Setup(x => x.AppUserRepository.GetEmailByUserId(It.IsAny<int>())).Returns("admin@li.comx");
            _mockMailManager.Setup(x => x.SendMail(It.IsAny<MailData>())).Returns(true).Verifiable();

            //Act
            _target.SendLibraryBookSalesStatistics(request);

            //Assert
            _mockLibraryReportExcelGenerator.Verify(x => x.GetReportData(It.IsAny<DataSet>()), Times.Once);
            _mockDigibiebUnitOfWork.Verify(x => x.CompanyRepository.GetCompaniesByName(string.Empty, 0, false), Times.Never);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method to send book sales statistics when no data found.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void SendLibraryBookSalesStatisticsReportWhenNoDataFoundTest()
        {
            //Arrange
            var request = LibraryBookSalesStatisticsReportRequest;
            request.StartOffset = 0;
            _mockDigibiebUnitOfWork.Setup(x => x.BookPurchaseRepository.GetLibraryBookSalesStatistics(It.IsAny<Data.Repository.Publisher.Request.LibraryBookSalesStatisticsReportRequest>(), It.IsAny<int?>())).Returns((DataSet)null);
            _mockDigibiebUnitOfWork.Setup(x => x.AppUserRepository.GetEmailByUserId(It.IsAny<int>())).Returns("admin@li.comx");
            _mockDigibiebUnitOfWork.Setup(x => x.CompanyRepository.GetCompaniesByName(string.Empty, 0, false)).Returns((List<Data.Entity.DTO.CompanyDTO>)null);

            //Act
            _target.SendLibraryBookSalesStatistics(request);

            //Assert
            _mockLibraryReportExcelGenerator.Verify(x => x.GetReportData(It.IsAny<DataSet>()), Times.Never);
            _mockDigibiebUnitOfWork.Verify(x => x.CompanyRepository.GetCompaniesByName(string.Empty, 0, false), Times.Once);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method to send book sales statistics with null request.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void SendLibraryBookSalesStatisticsReportWithNullRequestTest()
        {
            //Act
            _target.SendLibraryBookSalesStatistics(null);

            //Assert
            _mockLibraryReportExcelGenerator.Verify(x => x.GetReportData(It.IsAny<DataSet>()), Times.Never);
            _mockDigibiebUnitOfWork.Verify(x => x.CompanyRepository.GetCompaniesByName(string.Empty, 0, false), Times.Never);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test method to send book sales statistics with zero byte in report.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void SendLibraryBookSalesStatisticsReportWithZeroByteInReportTest()
        {
            //Arrange
            _mockDigibiebUnitOfWork.Setup(x => x.BookPurchaseRepository.GetLibraryBookSalesStatistics(It.IsAny<Data.Repository.Publisher.Request.LibraryBookSalesStatisticsReportRequest>(), It.IsAny<int?>())).Returns(BookSalesStatistics);
            _mockDigibiebUnitOfWork.Setup(x => x.CompanyRepository.GetCompaniesByName(string.Empty, 0, false)).Returns(CompanyData);
            _mockLibraryReportExcelGenerator.Setup(x => x.GetReportData(It.IsAny<DataSet>())).Returns((byte[])null);

            //Act
            _target.SendLibraryBookSalesStatistics(LibraryBookSalesStatisticsReportRequest);

            //Assert
            _mockLibraryReportExcelGenerator.Verify(x => x.GetReportData(It.IsAny<DataSet>()), Times.Once);
            _mockDigibiebUnitOfWork.Verify(x => x.CompanyRepository.GetCompaniesByName(string.Empty, 0, false), Times.Once);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test method for verifying nullable. 
        /// Expectation: Result should not be null and response as expected.
        ///</summary>
        [TestMethod]
        public void SendReportDataNullTest()
        {
            //Act
            _target.SendReportData(null);

            //Assert
            _mockEventProducer.Verify(x => x.Produce(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<BusinessLayer.Messaging.Models.Reports.ExportLibraryBookTotalUsageReportEvent>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method of send the library book total usage report .
        /// Expectation: Result should not be null and should return data for export
        /// </summary>
        [TestMethod]
        public void SendReportDataForLibraryBookTotalUsageReportTest()
        {
            //Arrange
            _mockEventProducer.Setup(x => x.Produce(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<BusinessLayer.Messaging.Models.Reports.ExportLibraryBookTotalUsageReportEvent>())).Verifiable();

            //Act
            _target.SendReportData(LibraryBookTotalUsageReportRequest);

            //Assert
            _mockEventProducer.Verify(x => x.Produce(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<BusinessLayer.Messaging.Models.Reports.ExportLibraryBookTotalUsageReportEvent>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method with null request.
        /// Expectation: Result should not be null and response as expected.
        ///</summary>
        [TestMethod]
        public void SendTotalUsageOfLibraryBooksReportNullRequestTest()
        {
            //Act
            _target.SendTotalUsageOfLibraryBooksReport(null);

            //Assert
            _mockLibraryReportExporter.Verify(x => x.GetTotalUsageOfLibraryBooksDataToExport(It.IsAny<LibraryReportRequest>()), Times.Never);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Never);
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Never);
        }

        /// <summary>
        /// Scenario: Test method to send total usage of library books with zero byte in report.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void SendTotalUsageOfLibraryBooksReportWithZeroByteInReportTest()
        {
            //Arrange
            _mockLibraryReportExporter.Setup(x => x.GetTotalUsageOfLibraryBooksDataToExport(It.IsAny<LibraryReportRequest>())).Returns((byte[])null);
            _mockDigibiebUnitOfWork.Setup(x => x.AppUserRepository.GetEmailByUserId(It.IsAny<int>())).Returns("admin@li.comx");
            _mockMailManager.Setup(x => x.SendMail(It.IsAny<MailData>())).Returns(true).Verifiable();

            //Act
            _target.SendTotalUsageOfLibraryBooksReport(LibraryBookTotalUsageReportRequest);

            //Assert
            _mockLibraryReportExporter.Verify(x => x.GetTotalUsageOfLibraryBooksDataToExport(It.IsAny<LibraryReportRequest>()), Times.Once);
            _mockDigibiebUnitOfWork.Verify(x => x.AppUserRepository.GetEmailByUserId(It.IsAny<int>()), Times.Once);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method for sending the total usage of library books report data.
        /// Expectation: Result should not be null and should return data for send
        /// </summary>
        [TestMethod]
        public void SendTotalUsageOfLibraryBooksReportTest()
        {
            //Arrange
            _mockLibraryReportExporter.Setup(x => x.GetTotalUsageOfLibraryBooksDataToExport(It.IsAny<LibraryReportRequest>())).Returns(TestData.GetBytes);
            _mockDigibiebUnitOfWork.Setup(x => x.AppUserRepository.GetEmailByUserId(It.IsAny<int>())).Returns("admin@li.comx");
            _mockMailManager.Setup(x => x.SendMail(It.IsAny<MailData>())).Returns(true).Verifiable();

            //Act
            _target.SendTotalUsageOfLibraryBooksReport(LibraryBookTotalUsageReportRequest);

            //Assert
            _mockLibraryReportExporter.Verify(x => x.GetTotalUsageOfLibraryBooksDataToExport(It.IsAny<LibraryReportRequest>()), Times.Once);
            _mockDigibiebUnitOfWork.Verify(x => x.AppUserRepository.GetEmailByUserId(It.IsAny<int>()), Times.Once);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Once);
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method for sending the total usage of library books report data without pass company Id
        /// Expectation: Result should not be null and should return data for send
        /// </summary>
        [TestMethod]
        public void SendTotalUsageOfLibraryBooksReportWithoutCompanyTest()
        {
            //Arrange
            var request = LibraryBookTotalUsageReportRequest;
            request.CompanyIds.Clear();
            _mockLibraryReportExporter.Setup(x => x.GetTotalUsageOfLibraryBooksDataToExport(It.IsAny<LibraryReportRequest>())).Returns(TestData.GetBytes);
            _mockDigibiebUnitOfWork.Setup(x => x.AppUserRepository.GetEmailByUserId(It.IsAny<int>())).Returns("admin@li.comx");
            _mockMailManager.Setup(x => x.SendMail(It.IsAny<MailData>())).Returns(true).Verifiable();

            //Act
            _target.SendTotalUsageOfLibraryBooksReport(request);

            //Assert
            _mockLibraryReportExporter.Verify(x => x.GetTotalUsageOfLibraryBooksDataToExport(It.IsAny<LibraryReportRequest>()), Times.Once);
            _mockDigibiebUnitOfWork.Verify(x => x.AppUserRepository.GetEmailByUserId(It.IsAny<int>()), Times.Once);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Once);
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method for sending the total usage of library books report data with customer segment
        /// Expectation: Result should not be null
        /// </summary>
        [TestMethod]
        public void SendTotalUsageOfLibraryBooksReportWithCustomerSegmentTest()
        {
            //Arrange
            var request = LibraryBookTotalUsageReportRequest;
            request.CompanyIds.Clear();
            request.CustomerSegmentIds.AddRange(new List<long> { 1, 2, 3 });
            _mockLibraryReportExporter.Setup(x => x.GetTotalUsageOfLibraryBooksDataToExport(It.IsAny<LibraryReportRequest>())).Returns(TestData.GetBytes);
            _mockDigibiebUnitOfWork.Setup(x => x.AppUserRepository.GetEmailByUserId(It.IsAny<int>())).Returns("admin@li.comx");
            _mockMailManager.Setup(x => x.SendMail(It.IsAny<MailData>())).Returns(true).Verifiable();

            //Act
            _target.SendTotalUsageOfLibraryBooksReport(request);

            //Assert
            _mockLibraryReportExporter.Verify(x => x.GetTotalUsageOfLibraryBooksDataToExport(It.IsAny<LibraryReportRequest>()), Times.Once);
            _mockDigibiebUnitOfWork.Verify(x => x.AppUserRepository.GetEmailByUserId(It.IsAny<int>()), Times.Once);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Once);
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method for sending the total usage of library books report data with customer segment unit.
        /// Expectation: Result should not be null
        /// </summary>
        [TestMethod]
        public void SendTotalUsageOfLibraryBooksReportDataWithCustomerSegmentUnitTest()
        {
            //Arrange
            var request = LibraryBookTotalUsageReportRequest;
            request.CompanyIds.Clear();
            request.CustomerSegmentIds.Clear();
            request.CustomerSegmentUnitIds.AddRange(new List<long> { 1, 2, 3 });
            _mockLibraryReportExporter.Setup(x => x.GetTotalUsageOfLibraryBooksDataToExport(It.IsAny<LibraryReportRequest>())).Returns(TestData.GetBytes);
            _mockDigibiebUnitOfWork.Setup(x => x.AppUserRepository.GetEmailByUserId(It.IsAny<int>())).Returns("admin@li.comx");
            _mockMailManager.Setup(x => x.SendMail(It.IsAny<MailData>())).Returns(true).Verifiable();

            //Act
            _target.SendTotalUsageOfLibraryBooksReport(request);

            //Assert
            _mockLibraryReportExporter.Verify(x => x.GetTotalUsageOfLibraryBooksDataToExport(It.IsAny<LibraryReportRequest>()), Times.Once);
            _mockDigibiebUnitOfWork.Verify(x => x.AppUserRepository.GetEmailByUserId(It.IsAny<int>()), Times.Once);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Once);
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method to send shop purchase report data.
        /// Expectation: Result should be same as expected
        /// </summary>
        [TestMethod]
        public void SendShopPurchasesTest()
        {
            //Arrange
            _mockEventProducer.Setup(x => x.Produce(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<BusinessLayer.Messaging.Models.Reports.ExportLibraryShopPurchaseReportEvent>())).Verifiable();

            //Act
            _target.SendShopPurchases(LibraryShopPurchaseReportRequest);

            //Assert
            _mockEventProducer.Verify(x => x.Produce(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<BusinessLayer.Messaging.Models.Reports.ExportLibraryShopPurchaseReportEvent>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method to send shop purchase report.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void SendLibraryShopPurchaseReportTest()
        {
            //Arrange
            _mockLibraryReportDataProvider.Setup(x => x.GetShopPurchases(It.IsAny<LibraryShopPurchaseReportRequest>())).Returns(ShopPurchases);
            _mockLibraryReportExcelGenerator.Setup(x => x.ExportShopPurchases(It.IsAny<DataSet>())).Returns(Bytes);
            _mockDigibiebUnitOfWork.Setup(x => x.AppUserRepository.GetEmailByUserId(It.IsAny<int>())).Returns("admin@li.comx");
            _mockMailManager.Setup(x => x.SendMail(It.IsAny<MailData>())).Returns(true).Verifiable();
            _mockDigibiebUnitOfWork.Setup(x => x.CompanyRepository.GetCompaniesByName(string.Empty, 0, false)).Returns(CompanyData);

            //Act
            _target.SendShopPurchaseReport(LibraryShopPurchaseReportRequest);

            //Assert
            _mockLibraryReportExcelGenerator.Verify(x => x.ExportShopPurchases(It.IsAny<DataSet>()), Times.Once);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method to send shop purchases with null request.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void SendLibraryShopPurchaseReportWithNullRequestTest()
        {
            //Act
            _target.SendShopPurchaseReport(null);

            //Assert
            _mockLibraryReportExcelGenerator.Verify(x => x.ExportShopPurchases(It.IsAny<DataSet>()), Times.Never);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test method to send shop purchases when no data found.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void SendLibraryShopPurchaseReportWhenNoDataFoundTest()
        {
            //Arrange
            _mockLibraryReportDataProvider.Setup(x => x.GetShopPurchases(It.IsAny<LibraryShopPurchaseReportRequest>())).Returns((DataSet)null);
            _mockDigibiebUnitOfWork.Setup(x => x.AppUserRepository.GetEmailByUserId(It.IsAny<int>())).Returns("admin@li.comx");
            _mockMailManager.Setup(x => x.SendMail(It.IsAny<MailData>())).Returns(true).Verifiable();
            _mockDigibiebUnitOfWork.Setup(x => x.CompanyRepository.GetCompaniesByName(string.Empty, 0, false)).Returns(CompanyData);

            //Act
            _target.SendShopPurchaseReport(LibraryShopPurchaseReportRequest);

            //Assert
            _mockLibraryReportDataProvider.Verify(x => x.GetShopPurchases(It.IsAny<LibraryShopPurchaseReportRequest>()), Times.Once);
            _mockLibraryReportExcelGenerator.Verify(x => x.ExportShopPurchases(It.IsAny<DataSet>()), Times.Never);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Once);
        }

        #endregion

        #region TestData

        /// <summary>
        /// Gets the book sales statistics report request.
        /// </summary>
        /// <value>
        /// The book sales statistics report request.
        /// </value>
        private static LibraryBookSalesStatisticsReportRequest LibraryBookSalesStatisticsReportRequest
        {
            get
            {
                var request = new LibraryBookSalesStatisticsReportRequest
                {
                    StartDate = DateTime.Now.AddDays(-365).Date,
                    EndDate = DateTime.Now.Date,
                    PageSize = 50,
                    StartOffset = 1
                };
                request.Publishers.Add("Wolters Kluwer");
                request.PublicationTitles.Add("25 jaar Awb In eenheid en verscheidenheid - druk: 1 - 2019");
                return request;
            }
        }

        /// <summary>
        /// book sales statistics.
        /// </summary>
        /// <returns>
        /// Returns book sales statistics
        /// </returns>
        private static DataSet BookSalesStatistics()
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
        /// Gets the company data.
        /// </summary>
        /// <value>
        /// The company data.
        /// </value>
        private static List<Data.Entity.DTO.CompanyDTO> CompanyData => new List<Data.Entity.DTO.CompanyDTO>
        {
            new Data.Entity.DTO.CompanyDTO{CompID = 1, Name = "Test company 1"},
            new Data.Entity.DTO.CompanyDTO{CompID = 2, Name = "Test company 2"},
            new Data.Entity.DTO.CompanyDTO{CompID = 3, Name = "Test company 3"}
        };

        /// <summary>
        /// Gets the bytes.
        /// </summary>
        /// <value>
        /// The bytes.
        /// </value>
        private static byte[] Bytes
        {
            get
            {
                const string bytes = "R0lGODlhAQABAIAAAAAAAAAAACH5BAAAAAAALAAAAAABAAEAAAICTAEAOw==";
                return Convert.FromBase64String(bytes);
            }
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
                var request = new LibraryReportRequest
                {
                    StartDate = DateTime.Now.AddDays(-365).Date,
                    EndDate = DateTime.Now.Date,
                    ApplicationId = 1,
                    ReportPeriod = ReportPeriod.Year,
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
                request.OrderTypes.AddRange(new List<string> { DigibiebAddedFromType.Access, DigibiebAddedFromType.Shopping, DigibiebAddedFromType.ShoppingCredit });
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
            dataRow["PurchasedDate"] = new DateTime(2019, 06, 11, 13, 34, 23, DateTimeKind.Unspecified);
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
            dataRow["PurchasedDate"] = new DateTime(2019, 06, 11, 13, 34, 23, DateTimeKind.Unspecified);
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
            dataRow1["PurchasedDate"] = new DateTime(2019, 06, 11, 13, 34, 23, DateTimeKind.Unspecified);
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
            dataRow1["AddedFrom"] = DigibiebAddedFromType.AccessAllIn;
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
