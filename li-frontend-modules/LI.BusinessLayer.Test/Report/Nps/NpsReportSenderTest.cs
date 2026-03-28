using LI.BusinessLayer.Mail;
using LI.BusinessLayer.Messaging.Producers;
using LI.BusinessLayer.Report.Nps;
using LI.BusinessLayer.Test.Common;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.FeedbackCampaign;
using LI.Core.Common.Constants.Report;
using LI.Core.Extensions;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.Mail;
using LI.Model.BusinessModel.Reports.Nps;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Globalization;

namespace LI.BusinessLayer.Test.Report.Nps
{
    /// <summary>
    /// NPS report sender test class
    /// </summary>
    [TestClass]
    public class NpsReportSenderTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private INpsReportSender _target;

        /// <summary>
        /// The mock NPS report exporter
        /// </summary>
        private Mock<INpsReportExporter> _mockNpsReportExporter;

        /// <summary>
        /// The mock mail manager
        /// </summary>
        private Mock<IMailManager> _mockMailManager;

        /// <summary>
        /// The mock application user repository
        /// </summary>
        private Mock<IAppUserRepository> _mockAppUserRepository;

        /// <summary>
        /// The mock event producer
        /// </summary>
        private Mock<IEventProducer> _mockEventProducer;

        /// <summary>
        /// The mock NPS report data provider
        /// </summary>
        private Mock<INpsReportDataProvider> _mockNpsReportDataProvider;

        /// <summary>
        /// The mock report chart
        /// </summary>
        private Mock<INpsReportChart> _mockReportChart;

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
        /// Use TestInitialize to run code before running each test
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _mockNpsReportExporter = new Mock<INpsReportExporter>();
            _mockMailManager = new Mock<IMailManager>();
            _mockMailManager.SetupAllProperties();
            _mockAppUserRepository = new Mock<IAppUserRepository>();
            _mockEventProducer = new Mock<IEventProducer>();
            _mockNpsReportDataProvider = new Mock<INpsReportDataProvider>();
            _mockReportChart = new Mock<INpsReportChart>();
            _target = new NpsReportSender("LI", _mockEventProducer.Object, _mockMailManager.Object, _mockNpsReportExporter.Object, _mockAppUserRepository.Object, _mockNpsReportDataProvider.Object, _mockReportChart.Object)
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
        /// Scenario: Test method for verifying nullable. 
        /// Expectation: Result should not be null and response as expected.
        ///</summary>
        [TestMethod]
        public void SendNpsReportNullTest()
        {
            //Act
            _target.SendNpsReport(null);

            //Assert
            _mockEventProducer.Verify(x => x.Produce(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<BusinessLayer.Messaging.Models.Reports.ExportNpsReportEvent>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method of send the Nps report.
        /// Expectation: Result should not be null and should return data for export
        /// </summary>
        [TestMethod]
        public void SendNpsReportForNpsScoreTest()
        {
            //Arrange
            _mockEventProducer.Setup(x => x.Produce(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<BusinessLayer.Messaging.Models.Reports.ExportNpsReportEvent>())).Verifiable();

            //Act
            _target.SendNpsReport(NpsReportRequestForNpsScoreReport);

            //Assert
            _mockEventProducer.Verify(x => x.Produce(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<BusinessLayer.Messaging.Models.Reports.ExportNpsReportEvent>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method for verifying nullable. 
        /// Expectation: Result should not be null and response as expected.
        ///</summary>
        [TestMethod]
        public void SendNullRequestTest()
        {
            //Act
            _target.SendNpsScoreReport(null);

            //Assert
            _mockNpsReportExporter.Verify(x => x.GetNpsScoreDataToExport(It.IsAny<NpsReportRequest>()), Times.Never);
            _mockAppUserRepository.Verify(x => x.GetEmailByUserId(It.IsAny<int>()), Times.Never);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Never);
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Never);
        }

        /// <summary>
        /// Scenario: Test method for sending Nps data
        /// Expectation: Result should not be null and should return data for send
        /// </summary>
        [TestMethod]
        public void SendNpsDataTest()
        {
            //Arrange
            _mockNpsReportExporter.Setup(x => x.GetNpsScoreDataToExport(It.IsAny<NpsReportRequest>())).Returns(TestData.GetBytes).Verifiable();
            _mockAppUserRepository.Setup(x => x.GetEmailByUserId(It.IsAny<int>())).Returns("admin@li.comx").Verifiable();

            //Act
            _target.SendNpsScoreReport(NpsReportRequestForNpsScoreReport);

            //Assert
            _mockNpsReportExporter.Verify(x => x.GetNpsScoreDataToExport(It.IsAny<NpsReportRequest>()), Times.Once);
            _mockAppUserRepository.Verify(x => x.GetEmailByUserId(It.IsAny<int>()), Times.Once);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Exactly(1));
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method for sending Nps data without pass company Id
        /// Expectation: Result should not be null and should return data for send
        /// </summary>
        [TestMethod]
        public void SendNpsDataWithoutCompanyTest()
        {
            //Arrange
            var request = NpsReportRequestForNpsScoreReport;
            request.CompanyIds.Clear();
            _mockNpsReportExporter.Setup(x => x.GetNpsScoreDataToExport(It.IsAny<NpsReportRequest>())).Returns(TestData.GetBytes).Verifiable();
            _mockAppUserRepository.Setup(x => x.GetEmailByUserId(It.IsAny<int>())).Returns("admin@li.comx").Verifiable();

            //Act
            _target.SendNpsScoreReport(request);

            //Assert
            _mockNpsReportExporter.Verify(x => x.GetNpsScoreDataToExport(It.IsAny<NpsReportRequest>()), Times.Once);
            _mockAppUserRepository.Verify(x => x.GetEmailByUserId(It.IsAny<int>()), Times.Once);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Exactly(1));
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method for sending Nps data with customer segment
        /// Expectation: Result should not be null
        /// </summary>
        [TestMethod]
        public void SendNpsDataWithCustomerSegmentTest()
        {
            //Arrange
            var request = NpsReportRequestForNpsScoreReport;
            request.CompanyIds.Clear();
            request.CustomerSegmentIds.AddRange(new List<long> { 1, 2, 3 });
            _mockNpsReportExporter.Setup(x => x.GetNpsScoreDataToExport(It.IsAny<NpsReportRequest>())).Returns(TestData.GetBytes).Verifiable();
            _mockAppUserRepository.Setup(x => x.GetEmailByUserId(It.IsAny<int>())).Returns("admin@li.comx").Verifiable();

            //Act
            _target.SendNpsScoreReport(request);

            //Assert
            _mockNpsReportExporter.Verify(x => x.GetNpsScoreDataToExport(It.IsAny<NpsReportRequest>()), Times.Once);
            _mockAppUserRepository.Verify(x => x.GetEmailByUserId(It.IsAny<int>()), Times.Once);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Exactly(1));
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method for sending Nps data with  customer segment unit.
        /// Expectation: Result should not be null
        /// </summary>
        [TestMethod]
        public void SendNpsDataWithCustomerSegmentUnitTest()
        {
            //Arrange
            var request = NpsReportRequestForNpsScoreReport;
            request.CompanyIds.Clear();
            request.CustomerSegmentIds.Clear();
            request.CustomerSegmentUnitIds.AddRange(new List<long> { 1, 2, 3 });
            _mockNpsReportExporter.Setup(x => x.GetNpsScoreDataToExport(It.IsAny<NpsReportRequest>())).Returns(TestData.GetBytes).Verifiable();
            _mockAppUserRepository.Setup(x => x.GetEmailByUserId(It.IsAny<int>())).Returns("admin@li.comx").Verifiable();

            //Act
            _target.SendNpsScoreReport(request);

            //Assert
            _mockNpsReportExporter.Verify(x => x.GetNpsScoreDataToExport(It.IsAny<NpsReportRequest>()), Times.Once);
            _mockAppUserRepository.Verify(x => x.GetEmailByUserId(It.IsAny<int>()), Times.Once);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Exactly(1));
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method for SendNpsMonthlyDataReport null request. 
        /// Expectation: Result should not be null and response as expected.
        ///</summary>
        [TestMethod]
        public void SendNpsMonthlyDataReportNullRequestTest()
        {
            //Act
            _target.SendNpsMonthlyDataReport(null);

            //Assert
            _mockNpsReportDataProvider.Verify(x => x.GetNpsMonthlyReportData(It.IsAny<NpsReportRequest>()), Times.Never);
            _mockNpsReportExporter.Verify(x => x.GetNpsMonthlyDataToExport(It.IsAny<List<NpsMonthlyReportData>>()), Times.Never);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Never);
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Never);
        }

        /// <summary>
        /// Scenario: Test method for SendNpsMonthlyDataReport null request. 
        /// Expectation: Result should not be null and response as expected.
        ///</summary>
        [TestMethod]
        public void SendNpsMonthlyDataReportTest()
        {
            //Arrange
            var request = NpsReportRequestForNpsMonthlyDataReport;
            _mockNpsReportDataProvider.Setup(x => x.GetNpsMonthlyReportData(It.IsAny<NpsReportRequest>())).Returns(GetNpsMonthlyReportDataResponse);
            _mockNpsReportExporter.Setup(x => x.GetNpsMonthlyDataToExport(It.IsAny<List<NpsMonthlyReportData>>())).Returns(TestData.GetBytes);

            //Act
            _target.SendNpsMonthlyDataReport(request);

            //Assert
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Exactly(1));
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method of send the Nps report.
        /// Expectation: Result should not be null and should return data for export
        /// </summary>
        [TestMethod]
        public void SendNpsReportForNpsMonthlyDataTest()
        {
            //Arrange
            _mockEventProducer.Setup(x => x.Produce(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<BusinessLayer.Messaging.Models.Reports.ExportNpsReportEvent>())).Verifiable();

            //Act
            _target.SendNpsReport(NpsReportRequestForNpsMonthlyDataReport);

            //Assert
            _mockEventProducer.Verify(x => x.Produce(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<BusinessLayer.Messaging.Models.Reports.ExportNpsReportEvent>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method for SendNpsDriverReport null request. 
        /// Expectation: Result should not be null and response as expected.
        ///</summary>
        [TestMethod]
        public void SendNpsDriverReportNullRequestTest()
        {
            //Act
            _target.SendNpsDriversReport(null);

            //Assert
            _mockReportChart.Verify(x => x.GetNpsDriversChart(It.IsAny<NpsReportRequest>()), Times.Never);
            _mockNpsReportExporter.Verify(x => x.GetNpsDriversData(It.IsAny<NpsDriverExportReportResponse>()), Times.Never);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Never);
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Never);
        }

        /// <summary>
        /// Scenario: Test method for SendNpsDriverDataReport when no company found. 
        /// Expectation: Result should not be null and response as expected.
        ///</summary>
        [TestMethod]
        public void SendNpsDriverDataReportNoCompanyFoundTest()
        {

            //Arrange            
            var npsReportChartData = new NpsReportChartData
            {
                DriverCode = "OVERALL_EXPERIENCE",
                Count = 10
            };
            var npsReportResponse = new NpsReportResponse();
            npsReportResponse.NpsDrivers.Add(npsReportChartData);
            var request = NpsReportRequestForNpsDriverDataReport;
            _mockReportChart.Setup(x => x.SetCompanyIdsAndReportPeriod(It.IsAny<NpsReportRequest>())).Returns(false);

            //Act
            _target.SendNpsDriversReport(request);

            //Assert
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Never);
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Never);
        }

        /// <summary>
        /// Scenario: Test method for SendNpsDriverDataReport. 
        /// Expectation: Result should not be null and response as expected.
        ///</summary>
        [TestMethod]
        public void SendNpsDriverDataReportTest()
        {

            //Arrange
            var request = NpsReportRequestForNpsDriverDataReport;
            _mockReportChart.Setup(x => x.SetCompanyIdsAndReportPeriod(It.IsAny<NpsReportRequest>())).Returns(true);
            _mockReportChart.Setup(x => x.GetNpsDriversExport(It.IsAny<NpsReportRequest>())).Returns(GetNpsDriverReportResponse());
            _mockNpsReportExporter.Setup(x => x.GetNpsDriversData(It.IsAny<NpsDriverExportReportResponse>())).Returns(TestData.GetBytes);

            //Act
            _target.SendNpsDriversReport(request);

            //Assert
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Exactly(1));
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method of send the Nps driver report.
        /// Expectation: Result should not be null and should return data for export
        /// </summary>
        [TestMethod]
        public void SendNpsReportForNpsDriverTest()
        {
            //Arrange
            _mockEventProducer.Setup(x => x.Produce(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<BusinessLayer.Messaging.Models.Reports.ExportNpsReportEvent>())).Verifiable();

            //Act
            _target.SendNpsReport(NpsReportRequestForNpsDriverDataReport);

            //Assert
            _mockEventProducer.Verify(x => x.Produce(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<BusinessLayer.Messaging.Models.Reports.ExportNpsReportEvent>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method of send the Nps responses report.
        /// Expectation: Result should not be null and should return data for export
        /// </summary>
        [TestMethod]
        public void SendNpsReportForNpsResponsesTest()
        {
            //Arrange
            _mockEventProducer.Setup(x => x.Produce(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<BusinessLayer.Messaging.Models.Reports.ExportNpsReportEvent>())).Verifiable();

            //Act
            _target.SendNpsReport(NpsReportRequestForNpsResponsesReport);

            //Assert
            _mockEventProducer.Verify(x => x.Produce(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<BusinessLayer.Messaging.Models.Reports.ExportNpsReportEvent>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method for sending Nps responses
        /// Expectation: Result should not be null and should return data for send
        /// </summary>
        [TestMethod]
        public void SendNpsResponsesTest()
        {
            //Arrange
            _mockNpsReportDataProvider.Setup(x => x.GetNpsResponsesReportData(It.IsAny<NpsReportRequest>())).Returns(GetNpsResponsesReportResponse());
            _mockNpsReportExporter.Setup(x => x.GetNpsResponsesDataToExport(It.IsAny<NpsReportResponse>())).Returns(TestData.GetBytes);
            _mockAppUserRepository.Setup(x => x.GetEmailByUserId(It.IsAny<int>())).Returns("admin@li.comx").Verifiable();

            //Act
            _target.SendNpsResponsesReport(NpsReportRequestForNpsResponsesReport);

            //Assert
            _mockNpsReportDataProvider.Verify(x => x.GetNpsResponsesReportData(It.IsAny<NpsReportRequest>()), Times.Once);
            _mockNpsReportExporter.Verify(x => x.GetNpsResponsesDataToExport(It.IsAny<NpsReportResponse>()), Times.Once);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Exactly(1));
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method for sending Nps responses with customer segment
        /// Expectation: Result should not be null
        /// </summary>
        [TestMethod]
        public void SendNpsResponsesWithCustomerSegmentTest()
        {
            //Arrange
            var request = NpsReportRequestForNpsResponsesReport;
            request.CompanyIds.Clear();
            request.CustomerSegmentIds.AddRange(new List<long> { 1, 2, 3 });
            _mockNpsReportDataProvider.Setup(x => x.GetNpsResponsesReportData(It.IsAny<NpsReportRequest>())).Returns(GetNpsResponsesReportResponse());
            _mockNpsReportExporter.Setup(x => x.GetNpsScoreDataToExport(It.IsAny<NpsReportRequest>())).Returns(TestData.GetBytes).Verifiable();
            _mockAppUserRepository.Setup(x => x.GetEmailByUserId(It.IsAny<int>())).Returns("admin@li.comx").Verifiable();

            //Act
            _target.SendNpsScoreReport(request);

            //Assert
            _mockNpsReportExporter.Verify(x => x.GetNpsScoreDataToExport(It.IsAny<NpsReportRequest>()), Times.Once);
            _mockAppUserRepository.Verify(x => x.GetEmailByUserId(It.IsAny<int>()), Times.Once);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Exactly(1));
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method for sending Nps responses with customer segment unit.
        /// Expectation: Result should not be null
        /// </summary>
        [TestMethod]
        public void SendNpsResponsesWithCustomerSegmentUnitTest()
        {
            //Arrange
            var request = NpsReportRequestForNpsResponsesReport;
            request.CompanyIds.Clear();
            request.CustomerSegmentIds.Clear();
            request.CustomerSegmentUnitIds.AddRange(new List<long> { 1, 2, 3 });
            _mockNpsReportExporter.Setup(x => x.GetNpsScoreDataToExport(It.IsAny<NpsReportRequest>())).Returns(TestData.GetBytes).Verifiable();
            _mockAppUserRepository.Setup(x => x.GetEmailByUserId(It.IsAny<int>())).Returns("admin@li.comx").Verifiable();

            //Act
            _target.SendNpsScoreReport(request);

            //Assert
            _mockNpsReportExporter.Verify(x => x.GetNpsScoreDataToExport(It.IsAny<NpsReportRequest>()), Times.Once);
            _mockAppUserRepository.Verify(x => x.GetEmailByUserId(It.IsAny<int>()), Times.Once);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Exactly(1));
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method with null request.
        /// Expectation: Result should not be null and response as expected.
        ///</summary>
        [TestMethod]
        public void SendNpsResponsesReportNullRequestTest()
        {
            //Act
            _target.SendNpsResponsesReport(null);

            //Assert
            _mockNpsReportDataProvider.Verify(x => x.GetNpsResponsesReportData(It.IsAny<NpsReportRequest>()), Times.Never);
            _mockNpsReportExporter.Verify(x => x.GetNpsResponsesDataToExport(It.IsAny<NpsReportResponse>()), Times.Never);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Never);
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Never);
        }

        /// <summary>
        /// Scenario: Test method for verifying null able. 
        /// Expectation: Result should not be null and response as expected.
        ///</summary>
        [TestMethod]
        public void SendNpsUsageTypeReportNullTest()
        {
            //Act
            _target.SendNpsUsageTypeReport(null);

            //Assert
            _mockEventProducer.Verify(x => x.Produce(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<BusinessLayer.Messaging.Models.Reports.ExportNpsReportEvent>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test method for verifying null able. 
        /// Expectation: Result should not be null and response as expected.
        ///</summary>
        [TestMethod]
        public void SendNullRequestForUsageTypeTest()
        {
            //Act
            _target.SendNpsUsageTypeReport(null);

            //Assert
            _mockNpsReportExporter.Verify(x => x.GetNpsUsageTypeData(It.IsAny<NpsReportRequest>()), Times.Never);
            _mockAppUserRepository.Verify(x => x.GetEmailByUserId(It.IsAny<int>()), Times.Never);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Never);
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Never);
        }

        /// <summary>
        /// Scenario: Test method for sending Nps usage type data
        /// Expectation: Result should not be null and should return data for send
        /// </summary>
        [TestMethod]
        public void SendNpsUsageTypeDataTest()
        {
            //Arrange
            _mockNpsReportExporter.Setup(x => x.GetNpsUsageTypeData(It.IsAny<NpsReportRequest>())).Returns(TestData.GetBytes).Verifiable();
            _mockAppUserRepository.Setup(x => x.GetEmailByUserId(It.IsAny<int>())).Returns("admin@li.comx").Verifiable();

            //Act
            _target.SendNpsUsageTypeReport(NpsReportRequestForNpsUsageTypeReport);

            //Assert
            _mockNpsReportExporter.Verify(x => x.GetNpsUsageTypeData(It.IsAny<NpsReportRequest>()), Times.Once);
            _mockAppUserRepository.Verify(x => x.GetEmailByUserId(It.IsAny<int>()), Times.Once);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Exactly(1));
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method for sending Nps usage type data without company Id
        /// Expectation: Result should not be null and should return data for send
        /// </summary>
        [TestMethod]
        public void SendNpsUsageTypeDataWithoutCompanyTest()
        {
            //Arrange
            var request = NpsReportRequestForNpsUsageTypeReport;
            request.CompanyIds.Clear();
            _mockNpsReportExporter.Setup(x => x.GetNpsUsageTypeData(It.IsAny<NpsReportRequest>())).Returns(TestData.GetBytes).Verifiable();
            _mockAppUserRepository.Setup(x => x.GetEmailByUserId(It.IsAny<int>())).Returns("admin@li.comx").Verifiable();

            //Act
            _target.SendNpsUsageTypeReport(request);

            //Assert
            _mockNpsReportExporter.Verify(x => x.GetNpsUsageTypeData(It.IsAny<NpsReportRequest>()), Times.Once);
            _mockAppUserRepository.Verify(x => x.GetEmailByUserId(It.IsAny<int>()), Times.Once);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Exactly(1));
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method for sending Nps usage type data with customer segment
        /// Expectation: Result should not be null
        /// </summary>
        [TestMethod]
        public void SendNpsUsageTypeDataWithCustomerSegmentTest()
        {
            //Arrange
            var request = NpsReportRequestForNpsUsageTypeReport;
            request.CompanyIds.Clear();
            request.CustomerSegmentIds.AddRange(new List<long> { 1, 2, 3 });
            _mockNpsReportExporter.Setup(x => x.GetNpsUsageTypeData(It.IsAny<NpsReportRequest>())).Returns(TestData.GetBytes).Verifiable();
            _mockAppUserRepository.Setup(x => x.GetEmailByUserId(It.IsAny<int>())).Returns("admin@li.comx").Verifiable();

            //Act
            _target.SendNpsUsageTypeReport(request);

            //Assert
            _mockNpsReportExporter.Verify(x => x.GetNpsUsageTypeData(It.IsAny<NpsReportRequest>()), Times.Once);
            _mockAppUserRepository.Verify(x => x.GetEmailByUserId(It.IsAny<int>()), Times.Once);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Exactly(1));
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method for sending Nps usage type data with customer segment unit.
        /// Expectation: Result should not be null
        /// </summary>
        [TestMethod]
        public void SendNpsUsageTypeDataWithCustomerSegmentUnitTest()
        {
            //Arrange
            var request = NpsReportRequestForNpsUsageTypeReport;
            request.CompanyIds.Clear();
            request.CustomerSegmentIds.Clear();
            request.CustomerSegmentUnitIds.AddRange(new List<long> { 1, 2, 3 });
            _mockNpsReportExporter.Setup(x => x.GetNpsUsageTypeData(It.IsAny<NpsReportRequest>())).Returns(TestData.GetBytes).Verifiable();
            _mockAppUserRepository.Setup(x => x.GetEmailByUserId(It.IsAny<int>())).Returns("admin@li.comx").Verifiable();

            //Act
            _target.SendNpsUsageTypeReport(request);

            //Assert
            _mockNpsReportExporter.Verify(x => x.GetNpsUsageTypeData(It.IsAny<NpsReportRequest>()), Times.Once);
            _mockAppUserRepository.Verify(x => x.GetEmailByUserId(It.IsAny<int>()), Times.Once);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Exactly(1));
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method to send the scheduled nps score report.
        /// Expectation: Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void SendScheduledNpsScoreReportTest()
        {
            //Arrange
            _mockNpsReportExporter.Setup(x => x.GetNpsScoreDataToExport(It.IsAny<NpsReportRequest>())).Returns(TestData.GetBytes).Verifiable();

            //Act
            _target.SendNpsScoreReport(NpsScoreScheduledReportRequest);

            //Assert
            Assert.IsNotNull(_mockMailManager.Object);
            Assert.AreEqual(Core.Common.Constants.Template.NewReportExportEmail, _mockMailManager.Object.TemplateKey);
            _mockAppUserRepository.Verify(x => x.GetEmailByUserId(It.IsAny<int>()), Times.Never);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Exactly(2));
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Exactly(2));
        }

        /// <summary>
        /// Scenario: Test method for sending Nps usage type data when no data found.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void SendNpsUsageTypeDataTestWhenNoDataFound()
        {
            //Arrange
            _mockNpsReportExporter.Setup(x => x.GetNpsUsageTypeData(It.IsAny<NpsReportRequest>())).Returns((byte[])null).Verifiable();
            _mockAppUserRepository.Setup(x => x.GetEmailByUserId(It.IsAny<int>())).Returns("admin@li.comx").Verifiable();

            //Act
            _target.SendNpsUsageTypeReport(NpsReportRequestForNpsUsageTypeReport);

            //Assert
            _mockNpsReportExporter.Verify(x => x.GetNpsUsageTypeData(It.IsAny<NpsReportRequest>()), Times.Once);
            _mockAppUserRepository.Verify(x => x.GetEmailByUserId(It.IsAny<int>()), Times.Once);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Exactly(1));
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method for sending Nps score when no data found.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void SendNpsScoreDataTestWhenNoDataFound()
        {
            //Arrange
            _mockNpsReportExporter.Setup(x => x.GetNpsScoreDataToExport(It.IsAny<NpsReportRequest>())).Returns((byte[])null).Verifiable();
            _mockAppUserRepository.Setup(x => x.GetEmailByUserId(It.IsAny<int>())).Returns("admin@li.comx").Verifiable();

            //Act
            _target.SendNpsScoreReport(NpsReportRequestForNpsUsageTypeReport);

            //Assert
            _mockNpsReportExporter.Verify(x => x.GetNpsScoreDataToExport(It.IsAny<NpsReportRequest>()), Times.Once);
            _mockAppUserRepository.Verify(x => x.GetEmailByUserId(It.IsAny<int>()), Times.Once);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Exactly(1));
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Once);
        }

        /// <summary>
        /// Sends the NPS responses report test when no data found.
        /// </summary>
        [TestMethod]
        public void SendNpsResponsesReportTestWhenNoDataFound()
        {
            //Arrange
            _mockNpsReportDataProvider.Setup(x => x.GetNpsResponsesReportData(It.IsAny<NpsReportRequest>()));
            _mockAppUserRepository.Setup(x => x.GetEmailByUserId(It.IsAny<int>())).Returns("admin@li.comx").Verifiable();

            //Act
            _target.SendNpsResponsesReport(NpsReportRequestForNpsResponsesReport);

            //Assert
            _mockNpsReportDataProvider.Verify(x => x.GetNpsResponsesReportData(It.IsAny<NpsReportRequest>()), Times.Once);
            _mockNpsReportExporter.Verify(x => x.GetNpsResponsesDataToExport(It.IsAny<NpsReportResponse>()), Times.Never);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Exactly(1));
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method to send nps monthly report when no data found.
        /// Expectation: Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void SendNpsMonthlyDataReportWhenNoDataFoundTest()
        {
            //Arrange
            _mockAppUserRepository.Setup(x => x.GetEmailByUserId(It.IsAny<int>())).Returns("admin@li.comx").Verifiable();
            _mockNpsReportDataProvider.Setup(x => x.GetNpsMonthlyReportData(It.IsAny<NpsReportRequest>())).Returns((ICollection<NpsMonthlyReportData>)null).Verifiable();

            //Act
            _target.SendNpsMonthlyDataReport(NpsReportRequestForNpsMontlyDataReport);

            //Assert
            _mockNpsReportExporter.Verify(x => x.GetNpsMonthlyDataToExport(It.IsAny<ICollection<NpsMonthlyReportData>>()), Times.Never);
            _mockAppUserRepository.Verify(x => x.GetEmailByUserId(It.IsAny<int>()), Times.Once);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Exactly(1));
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Once);
        }

        #endregion

        #region TestData

        /// <summary>
        /// Gets the get Nps report request.
        /// </summary>
        /// <value>
        /// The get Nps report request.
        /// </value>
        public static NpsReportRequest NpsReportRequestForNpsScoreReport
        {
            get
            {
                const string startDate = "01-01-2023";
                const string endDate = "02-13-2023";
                var request = new NpsReportRequest
                {
                    StartDate = Convert.ToDateTime(startDate, CultureInfo.InvariantCulture).Date,
                    EndDate = Convert.ToDateTime(endDate, CultureInfo.InvariantCulture).Date,
                    ReportPeriod = ReportPeriod.Week,
                    ReportOption = SearchReportGroup.CurrentPeriod,
                };
                request.CompanyIds.AddRange(new List<int> { 1, 2, 3 });
                return request;
            }
        }

        /// <summary>
        /// Gets the NPS report request for NPS monthly data report.
        /// </summary>
        /// <value>
        /// The NPS report request for NPS monthly data report.
        /// </value>
        private static NpsReportRequest NpsReportRequestForNpsMonthlyDataReport
        {
            get
            {
                var request = new NpsReportRequest
                {
                    ReportYear = 2023,
                    ReportName = NpsReportType.NpsMonthlyData
                };
                request.CompanyIds.AddRange(new List<int> { 1, 2, 3 });
                return request;
            }
        }

        /// <summary>
        /// Gets the get NPS monthly report data response.
        /// </summary>
        /// <value>
        /// The get NPS monthly report data response.
        /// </value>
        private static ICollection<NpsMonthlyReportData> GetNpsMonthlyReportDataResponse => new List<NpsMonthlyReportData>
        {
            new NpsMonthlyReportData
            {
                Month = "January",
                Score = "10",
                Impressions = "5",
                Responses= "2",
                Promoters= "1",
                Passives= "0",
                Detractors= "1",
                FirstUsers= "4",
                IntermediateUsers= "1",
                MatureUsers= "10"
            }
        };

        /// <summary>
        /// Gets the NPS report request for NPS driver data report.
        /// </summary>
        /// <value>
        /// The NPS report request for NPS driver data report.
        /// </value>
        private static NpsReportRequest NpsReportRequestForNpsDriverDataReport
        {
            get
            {
                var request = new NpsReportRequest
                {
                    UserType = NpsUserType.Detractor,
                    UsageType = NpsUsageType.Mature,
                    ReportName = NpsReportType.NpsDrivers
                };
                request.CompanyIds.AddRange(new List<int> { 1, 2, 3 });
                return request;
            }
        }

        /// <summary>
        /// Gets the NPS report request for NPS responses report.
        /// </summary>
        /// <value>
        /// The NPS report request for NPS responses report.
        /// </value>
        private static NpsReportRequest NpsReportRequestForNpsResponsesReport
        {
            get
            {
                const string startDate = "01-01-2023";
                const string endDate = "03-03-2023";
                var request = new NpsReportRequest
                {
                    StartDate = Convert.ToDateTime(startDate, CultureInfo.InvariantCulture).Date,
                    EndDate = Convert.ToDateTime(endDate, CultureInfo.InvariantCulture).Date,
                    UserType = NpsUserType.Detractor,
                    UsageType = NpsUsageType.Mature,
                    ReportName = NpsReportType.NpsResponses,
                    StartOffset = 1,
                    PageSize = 20
                };
                request.CompanyIds.AddRange(new List<int> { 1, 2, 3 });
                return request;
            }
        }

        /// <summary>
        /// Gets the get NPS responses report response.
        /// </summary>
        /// <value>
        /// The get NPS responses report response.
        /// </value>
        private static NpsReportResponse GetNpsResponsesReportResponse()
        {
            var npsReportResponse = new NpsReportResponse();
            npsReportResponse.NpsResponseDetails.AddRange(NpsResponseDetails);
            return npsReportResponse;
        }

        /// <summary>
        /// Gets the NPS response details.
        /// </summary>
        /// <value>
        /// The NPS response details.
        /// </value>
        private static ICollection<NpsResponsesReportData> NpsResponseDetails => new List<NpsResponsesReportData>
        {
            new NpsResponsesReportData
            {
                Id = 1,
                CampaignDate = "2023-01-15 15:58:00.930",
                UserName = "Test User",
                CompanyName = "Test company",
                UserId = 1,
                Score = 10,
                UsageType = NpsUsageType.First,
                Comment  = "Test Nps",
                Contact  = "Yes"
            },
            new NpsResponsesReportData
            {
                Id = 2,
                CampaignDate = "2023-02-25 12:50:00.130",
                CompanyName = "Test company",
                UserName = "test User",
                UserId= 2,
                Score = 8,
                UsageType = NpsUsageType.Intermediate,
                Comment  = "Test Nps",
                Contact  = "Yes"
            },
            new NpsResponsesReportData
            {
                Id = 2,
                CampaignDate = "2023-03-01 13:46:00.310",
                CompanyName = "Test company",
                UserName = "test User",
                UserId= 3,
                Score = 8,
                UsageType = NpsUsageType.Mature,
                Comment  = "Test Nps",
                Contact  = "Yes"
            }
        };

        /// <summary>
        /// Gets the NPS report request for NPS usage type report.
        /// </summary>
        /// <value>
        /// The NPS report request for NPS usage type report.
        /// </value>
        public static NpsReportRequest NpsReportRequestForNpsUsageTypeReport
        {
            get
            {
                const string startDate = "01-01-2023";
                const string endDate = "02-13-2023";
                var request = new NpsReportRequest
                {
                    StartDate = Convert.ToDateTime(startDate, CultureInfo.InvariantCulture).Date,
                    EndDate = Convert.ToDateTime(endDate, CultureInfo.InvariantCulture).Date,
                    ReportPeriod = ReportPeriod.Week,
                    ReportOption = SearchReportGroup.CurrentPeriod,
                    UsageType = NpsUsageType.Mature,
                    ReportName = NpsReportType.NpsUsageType
                };
                request.CompanyIds.AddRange(new List<int> { 1, 2, 3 });
                return request;
            }
        }

        /// <summary>
        /// Gets the NPS driver export data.
        /// </summary>
        /// <value>
        /// The NPS driver export data.
        /// </value>
        public static ICollection<NpsDriverExportData> NpsDriverExportData => new List<NpsDriverExportData>
        {
            new NpsDriverExportData { DriverCode ="OVERALL_EXPERIENCE", FirstPromoterCount = 2 },
            new NpsDriverExportData { DriverCode ="ACTIVATION_OTHERS", FirstPassiveCount = 1 },
            new NpsDriverExportData { DriverCode ="PRODUCT_EXPERIENCE_ALERT_USAGE", FirstDetractorsCount = 3 },
            new NpsDriverExportData { DriverCode ="PRODUCT", IntermediatePassiveCount = 1 },
            new NpsDriverExportData { DriverCode ="OVERALL_EXPERIENCE", IntermediateDetractorsCount = 2 },
            new NpsDriverExportData { DriverCode ="ACTIVATION_OTHERS", IntermediatePromoterCount = 1 },
            new NpsDriverExportData { DriverCode ="PRODUCT_EXPERIENCE_ALERT_USAGE", MatureDetractorsCount = 3 },
            new NpsDriverExportData { DriverCode ="PRODUCT_EXPERIENCE_ALERT_USAGE", MaturePassiveCount = 3 },
            new NpsDriverExportData { DriverCode ="PRODUCT", MaturePromoterCount = 1 }
        };

        /// <summary>
        /// Gets the NPS driver report response.
        /// </summary>
        /// <returns>
        /// Returns NPS driver export report response
        /// </returns>
        private static NpsDriverExportReportResponse GetNpsDriverReportResponse()
        {
            var npsReportResponse = new NpsDriverExportReportResponse();
            npsReportResponse.NpsDriverExportData.AddRange(NpsDriverExportData);
            return npsReportResponse;
        }

        /// <summary>
        /// Gets the NPS score scheduled report request.
        /// </summary>
        /// <value>
        /// The NPS score scheduled report request.
        /// </value>
        public static NpsReportRequest NpsScoreScheduledReportRequest
        {
            get
            {
                const string startDate = "01-01-2023";
                const string endDate = "02-13-2023";
                var request = new NpsReportRequest
                {
                    StartDate = Convert.ToDateTime(startDate, CultureInfo.InvariantCulture).Date,
                    EndDate = Convert.ToDateTime(endDate, CultureInfo.InvariantCulture).Date,
                    ReportPeriod = ReportPeriod.Week,
                    ReportOption = SearchReportGroup.CurrentPeriod,
                    IsScheduledReportRequest = true,
                    ScheduleType = ReportScheduleType.Monthly
                };
                request.Email.AddRange(new List<string> { "admin@li.comx", "user@li.comx" });
                request.CompanyIds.AddRange(new List<int> { 1, 2, 3 });
                return request;
            }
        }

        /// <summary>
        /// Gets the get Nps report request.
        /// </summary>
        /// <value>
        /// The get Nps report request.
        /// </value>
        public static NpsReportRequest NpsReportRequestForNpsMontlyDataReport
        {
            get
            {
                const string startDate = "01-01-2023";
                const string endDate = "02-13-2023";
                var request = new NpsReportRequest
                {
                    StartDate = Convert.ToDateTime(startDate, CultureInfo.InvariantCulture).Date,
                    EndDate = Convert.ToDateTime(endDate, CultureInfo.InvariantCulture).Date,
                    ReportPeriod = ReportPeriod.Week,
                    ReportOption = SearchReportGroup.CurrentPeriod,
                };
                request.CompanyIds.AddRange(new List<int> { 1, 2, 3 });
                return request;
            }
        }

        #endregion
    }
}