using LI.BusinessLayer.Mail;
using LI.BusinessLayer.Messaging.Producers;
using LI.BusinessLayer.Report.CatalogUsage;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.Report;
using LI.Core.Extensions;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.Mail;
using LI.Model.BusinessModel.Reports;
using LI.Model.BusinessModel.Reports.CatalogUsage;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;

namespace LI.BusinessLayer.Test.Report.CatalogUsage
{
    /// <summary>
    /// Catalog usage report sender test class
    /// </summary>
    [TestClass]
    public class CatalogUsageReportSenderTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private CatalogUsageReportSender _target;

        /// <summary>
        /// The mock event producer
        /// </summary>
        private Mock<IEventProducer> _mockEventProducer;

        /// <summary>
        /// The mock mail manager
        /// </summary>
        private Mock<IMailManager> _mockMailManager;

        /// <summary>
        /// The mock application user repository
        /// </summary>
        private Mock<IAppUserRepository> _mockAppUserRepository;

        /// <summary>
        /// The mock catalog usage report chart provider
        /// </summary>
        private Mock<ICatalogUsageReportChartProvider> _mockCatalogUsageReportChartProvider;

        /// <summary>
        /// The mock catalog usage report excel generator
        /// </summary>
        private Mock<ICatalogUsageReportExcelGenerator> _mockCatalogUsageReportExcelGenerator;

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
            _mockMailManager = new Mock<IMailManager>();
            _mockAppUserRepository = new Mock<IAppUserRepository>();
            _mockCatalogUsageReportChartProvider = new Mock<ICatalogUsageReportChartProvider>();
            _mockCatalogUsageReportExcelGenerator = new Mock<ICatalogUsageReportExcelGenerator>();
            _target = new CatalogUsageReportSender("LI",
                _mockEventProducer.Object, _mockMailManager.Object, _mockAppUserRepository.Object, _mockCatalogUsageReportChartProvider.Object, _mockCatalogUsageReportExcelGenerator.Object)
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
        /// Scenario: Test method of send the catalog usage report.
        /// Expectation: Result should not be null and should return data for export
        /// </summary>
        [TestMethod]
        public void SendCatalogUsageReportDataTest()
        {
            //Arrange
            _mockEventProducer.Setup(x => x.Produce(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<BusinessLayer.Messaging.Models.Reports.ExportCatalogUsageReportEvent>())).Verifiable();

            //Act
            _target.SendCatalogUsageReportData(CatalogUsageReportRequest);

            //Assert
            _mockEventProducer.Verify(x => x.Produce(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<BusinessLayer.Messaging.Models.Reports.ExportCatalogUsageReportEvent>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method for verifying null request. 
        /// Expectation: Result should not be null and response as expected.
        ///</summary>
        [TestMethod]
        public void SendCatalogUsageNullRequestTest()
        {
            //Arrange
            _mockCatalogUsageReportChartProvider.Setup(x => x.GetChart(It.IsAny<CatalogUsageReportRequest>())).Verifiable();
            _mockCatalogUsageReportExcelGenerator.Setup(x => x.GetCatalogUsageReportData(It.IsAny<CatalogUsageReportRequest>(), It.IsAny<CatalogUsageReportResponse>(), It.IsAny<bool>())).Verifiable();

            //Act
            _target.SendCatalogUsageReport(null);

            //Assert
            _mockCatalogUsageReportChartProvider.Verify(x => x.GetChart(It.IsAny<CatalogUsageReportRequest>()), Times.Never);
            _mockCatalogUsageReportExcelGenerator.Verify(x => x.GetCatalogUsageReportData(It.IsAny<CatalogUsageReportRequest>(), It.IsAny<CatalogUsageReportResponse>(), It.IsAny<bool>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test method for sending catalog usage report data
        /// Expectation: Result should not be null and should return data for send
        /// </summary>
        [TestMethod]
        public void SendCatalogUsageReportTest()
        {
            //Arrange
            _mockCatalogUsageReportChartProvider.Setup(x => x.GetChart(It.IsAny<CatalogUsageReportRequest>())).Returns(CatalogUsageReportResponse);
            _mockCatalogUsageReportExcelGenerator.Setup(x => x.GetCatalogUsageReportData(It.IsAny<CatalogUsageReportRequest>(), It.IsAny<CatalogUsageReportResponse>(), It.IsAny<bool>())).Returns(GetBytes);

            //Act
            _target.SendCatalogUsageReport(CatalogUsageReportRequest);

            //Assert
            _mockCatalogUsageReportExcelGenerator.Verify(x => x.GetCatalogUsageReportData(It.IsAny<CatalogUsageReportRequest>(), It.IsAny<CatalogUsageReportResponse>(), It.IsAny<bool>()), Times.Once);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Exactly(1));
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method for sending catalog usage report null data
        /// Expectation: Result should not be null and should return data for send
        /// </summary>
        [TestMethod]
        public void SendCatalogUsageReportNullDataTest()
        {
            //Arrange
            _mockCatalogUsageReportChartProvider.Setup(x => x.GetChart(It.IsAny<CatalogUsageReportRequest>())).Returns(CatalogUsageReportResponse);
            _mockCatalogUsageReportExcelGenerator.Setup(x => x.GetCatalogUsageReportData(It.IsAny<CatalogUsageReportRequest>(), It.IsAny<CatalogUsageReportResponse>(), It.IsAny<bool>())).Returns((byte[])null);

            //Act
            _target.SendCatalogUsageReport(CatalogUsageReportRequest);

            //Assert
            _mockCatalogUsageReportExcelGenerator.Verify(x => x.GetCatalogUsageReportData(It.IsAny<CatalogUsageReportRequest>(), It.IsAny<CatalogUsageReportResponse>(), It.IsAny<bool>()), Times.Once);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Never);
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Never);
        }

        /// <summary>
        /// Scenario: Test method for sending catalog checkIn checkout report data
        /// Expectation: Result should not be null and should return data for send
        /// </summary>
        [TestMethod]
        public void SendCatalogCheckInCheckoutUsageReportTest()
        {
            //Arrange
            _mockCatalogUsageReportChartProvider.Setup(x => x.GetChart(It.IsAny<CatalogUsageReportRequest>())).Returns(CatalogUsageReportResponse);
            _mockCatalogUsageReportExcelGenerator.Setup(x => x.GetCatalogUsageReportData(It.IsAny<CatalogUsageReportRequest>(), It.IsAny<CatalogUsageReportResponse>(), It.IsAny<bool>())).Returns(GetBytes);

            //Act
            _target.SendCatalogUsageReport(CatalogCheckInCheckoutUsageReportRequest);

            //Assert
            _mockCatalogUsageReportExcelGenerator.Verify(x => x.GetCatalogUsageReportData(It.IsAny<CatalogUsageReportRequest>(), It.IsAny<CatalogUsageReportResponse>(), It.IsAny<bool>()), Times.Once);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Exactly(1));
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method to send catalog usage report when no data found.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void SendCatalogUsageReportWhenNoDataFound()
        {
            //Arrange
            _mockCatalogUsageReportChartProvider.Setup(x => x.GetChart(It.IsAny<CatalogUsageReportRequest>())).Returns((CatalogUsageReportResponse)null);
            _mockAppUserRepository.Setup(x => x.GetEmailByUserId(It.IsAny<int>())).Returns("admin@li.comx");
            _mockMailManager.Setup(x => x.SendMail(It.IsAny<MailData>())).Returns(true).Verifiable();

            //Act
            _target.SendCatalogUsageReport(CatalogUsageReportRequest);

            //Assert
            _mockAppUserRepository.Verify(x => x.GetEmailByUserId(It.IsAny<int>()), Times.Once);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Once);
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method to send catalog checkIn checkout report when no data found.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void SendCatalogCheckInCheckoutUsageReportWhenNoDataFound()
        {
            //Arrange
            _mockCatalogUsageReportChartProvider.Setup(x => x.GetChart(It.IsAny<CatalogUsageReportRequest>())).Returns((CatalogUsageReportResponse)null);
            _mockAppUserRepository.Setup(x => x.GetEmailByUserId(It.IsAny<int>())).Returns("admin@li.comx");
            _mockMailManager.Setup(x => x.SendMail(It.IsAny<MailData>())).Returns(true).Verifiable();

            //Act
            _target.SendCatalogUsageReport(CatalogCheckInCheckoutUsageReportRequest);

            //Assert
            _mockAppUserRepository.Verify(x => x.GetEmailByUserId(It.IsAny<int>()), Times.Once);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Once);
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Once);
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the catalog usage report request.
        /// </summary>
        /// <value>
        /// The catalog usage report request.
        /// </value>
        private static CatalogUsageReportRequest CatalogUsageReportRequest =>
            new CatalogUsageReportRequest
            {
                UserId = 115,
                StartDate = new DateTime(2021, 05, 12, 13, 24, 34, DateTimeKind.Unspecified),
                EndDate = new DateTime(2022, 05, 12, 13, 24, 34, DateTimeKind.Unspecified),
                ReportOption = SearchReportGroup.CurrentPeriod,
                ReportPeriod = ReportPeriod.Week,
                ReportType = CatalogUsageReportType.DocumentUsageReport
            };

        /// <summary>
        /// Gets the catalog check in checkout usage report request.
        /// </summary>
        /// <value>
        /// The catalog check in checkout usage report request.
        /// </value>
        private static CatalogUsageReportRequest CatalogCheckInCheckoutUsageReportRequest =>
            new CatalogUsageReportRequest
            {
                UserId = 115,
                StartDate = new DateTime(2021, 05, 12, 13, 24, 34, DateTimeKind.Unspecified),
                EndDate = new DateTime(2022, 05, 12, 13, 24, 34, DateTimeKind.Unspecified),
                ReportOption = SearchReportGroup.CurrentPeriod,
                ReportPeriod = ReportPeriod.Week,
                ReportType = CatalogUsageReportType.CheckInCheckOutReport
            };

        /// <summary>
        /// Gets the get bytes.
        /// </summary>
        /// <value>
        /// The get bytes.
        /// </value>
        private static byte[] GetBytes => Convert.FromBase64String("R0lGODlhAQABAIAAAAAAAAAAACH5BAAAAAAALAAAAAABAAEAAAICTAEAOw==");

        /// <summary>
        /// Catalogs the usage report response.
        /// </summary>
        /// <returns>
        /// Returns Catalog usage report response
        /// </returns>
        private static CatalogUsageReportResponse CatalogUsageReportResponse()
        {
            var catalogUsageResponse = new CatalogUsageReportResponse();
            catalogUsageResponse.Charts.AddRange(ChartData);
            catalogUsageResponse.Years.Add("2022");
            return catalogUsageResponse;
        }

        /// <summary>
        /// Gets the chart data.
        /// </summary>
        /// <value>
        /// The chart data.
        /// </value>
        private static ICollection<ChartData> ChartData =>
            new List<ChartData>
            {
                new ChartData {Name = "2022-5", Count = 10},
                new ChartData {Name = "2022-6", Count = 10},
                new ChartData {Name = "2022-7", Count = 10},
                new ChartData {Name = "2022-8", Count = 10}
            };

        #endregion

    }
}
