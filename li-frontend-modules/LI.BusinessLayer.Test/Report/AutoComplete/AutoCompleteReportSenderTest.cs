using LI.BusinessLayer.Mail;
using LI.BusinessLayer.Messaging.Models.Reports;
using LI.BusinessLayer.Messaging.Producers;
using LI.BusinessLayer.Report.AutoComplete;
using LI.BusinessLayer.Test.Common;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.Report;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.Mail;
using LI.Model.BusinessModel.Reports.AutoComplete;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;

namespace LI.BusinessLayer.Test.Report.AutoComplete
{
    /// <summary>
    /// Automatic complete report sender test class
    /// </summary>
    [TestClass]
    public class AutoCompleteReportSenderTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IAutoCompleteReportSender _target;

        /// <summary>
        /// The mock application user repository
        /// </summary>
        private Mock<IAppUserRepository> _mockAppUserRepository;

        /// <summary>
        /// The mock event producer
        /// </summary>
        private Mock<IEventProducer> _mockEventProducer;

        /// <summary>
        /// The mock mail manager
        /// </summary>
        private Mock<IMailManager> _mockMailManager;

        /// <summary>
        /// The mock automatic complete report exporter
        /// </summary>
        private Mock<IAutoCompleteReportExporter> _mockAutoCompleteReportExporter;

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
            _mockEventProducer = new Mock<IEventProducer>();
            _mockMailManager = new Mock<IMailManager>();
            _mockMailManager.SetupAllProperties();
            _mockAppUserRepository = new Mock<IAppUserRepository>();
            _mockAutoCompleteReportExporter = new Mock<IAutoCompleteReportExporter>();
            _target = new AutoCompleteReportSender("LI", _mockEventProducer.Object, _mockMailManager.Object, _mockAppUserRepository.Object, _mockAutoCompleteReportExporter.Object)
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
        public void SendAutoCompleteReportNullTest()
        {
            //Act
            _target.SendAutoCompleteReport(null);

            //Assert
            _mockEventProducer.Verify(x => x.Produce(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<ExportAutoCompleteReportEvent>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method of send the auto complete report for total clicks. 
        /// Expectation: Result should not be null and should return data for export
        /// </summary>
        [TestMethod]
        public void SendAutoCompleteReportForTotalClicksTest()
        {
            //Arrange
            var request = AutoCompleteReportRequest;
            request.ReportName = AutoCompleteReportType.TotalClicks;
            _mockEventProducer.Setup(x => x.Produce(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<ExportAutoCompleteReportEvent>())).Verifiable();

            //Act
            _target.SendAutoCompleteReport(request);

            //Assert
            _mockEventProducer.Verify(x => x.Produce(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<ExportAutoCompleteReportEvent>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method of send the auto complete report for position clicked histogram. 
        /// Expectation: Result should not be null and should return data for export
        /// </summary>
        [TestMethod]
        public void SendAutoCompleteReportForPositionClickedHistogramTest()
        {
            //Arrange
            var request = AutoCompleteReportRequest;
            request.ReportName = AutoCompleteReportType.PositionClickedHistogram;
            _mockEventProducer.Setup(x => x.Produce(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<ExportAutoCompleteReportEvent>())).Verifiable();

            //Act
            _target.SendAutoCompleteReport(request);

            //Assert
            _mockEventProducer.Verify(x => x.Produce(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<ExportAutoCompleteReportEvent>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method of send the auto complete report for unique users. 
        /// Expectation: Result should not be null and should return data for export
        /// </summary>
        [TestMethod]
        public void SendAutoCompleteReportForUniqueUsersTest()
        {
            //Arrange
            var request = AutoCompleteReportRequest;
            request.ReportName = AutoCompleteReportType.UniqueUsers;
            _mockEventProducer.Setup(x => x.Produce(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<ExportAutoCompleteReportEvent>())).Verifiable();

            //Act
            _target.SendAutoCompleteReport(request);

            //Assert
            _mockEventProducer.Verify(x => x.Produce(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<ExportAutoCompleteReportEvent>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method of send the auto complete report for total keystrokes saved. 
        /// Expectation: Result should not be null and should return data for export
        /// </summary>
        [TestMethod]
        public void SendAutoCompleteReportForTotalKeystrokesSavedTest()
        {
            //Arrange
            var request = AutoCompleteReportRequest;
            request.ReportName = AutoCompleteReportType.TotalKeystrokesSaved;
            _mockEventProducer.Setup(x => x.Produce(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<ExportAutoCompleteReportEvent>())).Verifiable();

            //Act
            _target.SendAutoCompleteReport(request);

            //Assert
            _mockEventProducer.Verify(x => x.Produce(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<ExportAutoCompleteReportEvent>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method for SendTotalClicksReport null request. 
        /// Expectation: Result should not be null and response as expected.
        ///</summary>
        [TestMethod]
        public void SendTotalClicksReportNullRequestTest()
        {
            //Act
            _target.SendTotalClicksReport(null);

            //Assert
            _mockAutoCompleteReportExporter.Verify(x => x.TotalClicksExport(It.IsAny<AutoCompleteReportRequest>()), Times.Never);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Never);
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Never);
        }

        /// <summary>
        /// Scenario: Test method for SendTotalClicksReport. 
        /// Expectation: Result should not be null and response as expected.
        ///</summary>
        [TestMethod]
        public void SendTotalClicksReportTest()
        {
            //Arrange
            var request = AutoCompleteReportRequest;
            request.ReportName = AutoCompleteReportType.TotalClicks;
            _mockAutoCompleteReportExporter.Setup(x => x.TotalClicksExport(It.IsAny<AutoCompleteReportRequest>())).Returns(TestData.GetBytes);
            _mockAppUserRepository.Setup(x => x.GetEmailByUserId(It.IsAny<int>())).Returns("admin@li.comx").Verifiable();

            //Act
            _target.SendTotalClicksReport(request);

            //Assert
            Assert.IsNotNull(_mockMailManager.Object);
            Assert.AreEqual(Core.Common.Constants.Template.NewReportExportEmail, _mockMailManager.Object.TemplateKey);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Exactly(1));
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method for SendTotalClicksReport request when no data found. 
        /// Expectation: Result should not be null and response as expected.
        ///</summary>
        [TestMethod]
        public void SendTotalClicksReportNoDataFoundTest()
        {
            //Arrange
            var request = AutoCompleteReportRequest;
            request.ReportName = AutoCompleteReportType.TotalClicks;
            _mockAppUserRepository.Setup(x => x.GetEmailByUserId(It.IsAny<int>())).Returns("admin@li.comx").Verifiable();

            //Act
            _target.SendTotalClicksReport(request);

            //Assert
            Assert.IsNotNull(_mockMailManager.Object);
            Assert.AreEqual(Core.Common.Constants.Template.ReportExportNoRecordsFoundEmail, _mockMailManager.Object.TemplateKey);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Exactly(1));
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method for SendPositionClickedHistogramReport null request. 
        /// Expectation: Result should not be null and response as expected.
        ///</summary>
        [TestMethod]
        public void SendPositionClickedHistogramReportNullRequestTest()
        {
            //Act
            _target.SendPositionClickedHistogramReport(null);

            //Assert
            _mockAutoCompleteReportExporter.Verify(x => x.PositionClickedHistogramExport(It.IsAny<AutoCompleteReportRequest>()), Times.Never);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Never);
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Never);
        }

        /// <summary>
        /// Scenario: Test method for SendPositionClickedHistogramReport. 
        /// Expectation: Result should not be null and response as expected.
        ///</summary>
        [TestMethod]
        public void SendPositionClickedHistogramReportTest()
        {
            //Arrange
            var request = AutoCompleteReportRequest;
            request.ReportName = AutoCompleteReportType.PositionClickedHistogram;
            _mockAutoCompleteReportExporter.Setup(x => x.PositionClickedHistogramExport(It.IsAny<AutoCompleteReportRequest>())).Returns(TestData.GetBytes);

            //Act
            _target.SendPositionClickedHistogramReport(request);

            //Assert
            Assert.IsNotNull(_mockMailManager.Object);
            Assert.AreEqual(Core.Common.Constants.Template.NewReportExportEmail, _mockMailManager.Object.TemplateKey);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Exactly(1));
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method for SendPositionClickedHistogramReport request when no data found. 
        /// Expectation: Result should not be null and response as expected.
        ///</summary>
        [TestMethod]
        public void SendPositionClickedHistogramReportNoDataFoundTest()
        {
            //Arrange
            var request = AutoCompleteReportRequest;
            request.ReportName = AutoCompleteReportType.PositionClickedHistogram;
            _mockAppUserRepository.Setup(x => x.GetEmailByUserId(It.IsAny<int>())).Returns("admin@li.comx").Verifiable();

            //Act
            _target.SendPositionClickedHistogramReport(request);

            //Assert
            Assert.IsNotNull(_mockMailManager.Object);
            Assert.AreEqual(Core.Common.Constants.Template.ReportExportNoRecordsFoundEmail, _mockMailManager.Object.TemplateKey);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Exactly(1));
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method for SendUniqueUsersReport null request. 
        /// Expectation: Result should not be null and response as expected.
        ///</summary>
        [TestMethod]
        public void SendUniqueUsersReportNullRequestTest()
        {
            //Act
            _target.SendUniqueUsersReport(null);

            //Assert
            _mockAutoCompleteReportExporter.Verify(x => x.ExportUniqueUsers(It.IsAny<AutoCompleteReportRequest>()), Times.Never);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Never);
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Never);
        }

        /// <summary>
        /// Scenario: Test method for SendUniqueUsersReport. 
        /// Expectation: Result should not be null and response as expected.
        ///</summary>
        [TestMethod]
        public void SendUniqueUsersReportTest()
        {
            //Arrange
            var request = AutoCompleteReportRequest;
            request.ReportName = AutoCompleteReportType.UniqueUsers;
            _mockAutoCompleteReportExporter.Setup(x => x.ExportUniqueUsers(It.IsAny<AutoCompleteReportRequest>())).Returns(TestData.GetBytes);

            //Act
            _target.SendUniqueUsersReport(request);

            //Assert
            Assert.IsNotNull(_mockMailManager.Object);
            Assert.AreEqual(Core.Common.Constants.Template.NewReportExportEmail, _mockMailManager.Object.TemplateKey);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Exactly(1));
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method for SendUniqueUsersReport request when no data found.
        /// Expectation: Result should not be null and response as expected.
        ///</summary>
        [TestMethod]
        public void SendUniqueUsersReportNoDataFoundTest()
        {
            //Arrange
            var request = AutoCompleteReportRequest;
            request.ReportName = AutoCompleteReportType.UniqueUsers;
            _mockAppUserRepository.Setup(x => x.GetEmailByUserId(It.IsAny<int>())).Returns("admin@li.comx").Verifiable();

            //Act
            _target.SendUniqueUsersReport(request);

            //Assert
            Assert.IsNotNull(_mockMailManager.Object);
            Assert.AreEqual(Core.Common.Constants.Template.ReportExportNoRecordsFoundEmail, _mockMailManager.Object.TemplateKey);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Exactly(1));
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method for SendTotalKeystrokesSavedReport null request. 
        /// Expectation: Result should not be null and response as expected.
        ///</summary>
        [TestMethod]
        public void SendTotalKeystrokesSavedReportNullRequestTest()
        {
            //Act
            _target.SendTotalKeystrokesSavedReport(null);

            //Assert
            _mockAutoCompleteReportExporter.Verify(x => x.ExportTotalKeystrokesSaved(It.IsAny<AutoCompleteReportRequest>()), Times.Never);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Never);
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Never);
        }

        /// <summary>
        /// Scenario: Test method for SendTotalKeystrokesSavedReport. 
        /// Expectation: Result should not be null and response as expected.
        ///</summary>
        [TestMethod]
        public void SendTotalKeystrokesSavedReportTest()
        {
            //Arrange
            var request = AutoCompleteReportRequest;
            request.ReportName = AutoCompleteReportType.TotalKeystrokesSaved;
            _mockAutoCompleteReportExporter.Setup(x => x.ExportTotalKeystrokesSaved(It.IsAny<AutoCompleteReportRequest>())).Returns(TestData.GetBytes);

            //Act
            _target.SendTotalKeystrokesSavedReport(request);

            //Assert
            Assert.IsNotNull(_mockMailManager.Object);
            Assert.AreEqual(Core.Common.Constants.Template.NewReportExportEmail, _mockMailManager.Object.TemplateKey);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Exactly(1));
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method for SendTotalKeystrokesSavedReport request when no data found.
        /// Expectation: Result should not be null and response as expected.
        ///</summary>
        [TestMethod]
        public void SendTotalKeystrokesSavedReportNoDataFoundTest()
        {
            //Arrange
            var request = AutoCompleteReportRequest;
            request.ReportName = AutoCompleteReportType.TotalKeystrokesSaved;
            _mockAppUserRepository.Setup(x => x.GetEmailByUserId(It.IsAny<int>())).Returns("admin@li.comx").Verifiable();

            //Act
            _target.SendTotalKeystrokesSavedReport(request);

            //Assert
            Assert.IsNotNull(_mockMailManager.Object);
            Assert.AreEqual(Core.Common.Constants.Template.ReportExportNoRecordsFoundEmail, _mockMailManager.Object.TemplateKey);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Exactly(1));
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Once);
        }

        #endregion

        #region TestData

        /// <summary>
        /// Gets the automatic complete report request.
        /// </summary>
        /// <value>
        /// The automatic complete report request.
        /// </value>
        private static AutoCompleteReportRequest AutoCompleteReportRequest
        {
            get
            {
                var autoCompleteReportRequest = new AutoCompleteReportRequest
                {
                    StartDate = new DateTime(2021, 6, 2, 15, 30, 3, DateTimeKind.Unspecified),
                    EndDate = new DateTime(2022, 6, 2, 15, 30, 3, DateTimeKind.Unspecified),
                    ReportPeriod = Core.Solr.Field.AppUsageIndex.Year,
                    UserId = 111
                };
                autoCompleteReportRequest.CompanyIds.Add(1);
                return autoCompleteReportRequest;
            }
        }

        #endregion
    }
}
