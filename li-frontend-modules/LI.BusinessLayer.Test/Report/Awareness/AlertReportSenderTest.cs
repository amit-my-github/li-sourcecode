using LI.BusinessLayer.Awareness;
using LI.BusinessLayer.Mail;
using LI.BusinessLayer.Messaging.Producers;
using LI.BusinessLayer.Report.Awareness;
using LI.BusinessLayer.Test.Common;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Data.Repository.Company;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.Mail;
using LI.Model.BusinessModel.Reports.Alert;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;

namespace LI.BusinessLayer.Test.Report.Awareness
{
    /// <summary>
    /// Alert report sender test class
    /// </summary>
    [TestClass]
    public class AlertReportSenderTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IAlertReportSender _target;

        /// <summary>
        /// The mock event producer
        /// </summary>
        private Mock<IEventProducer> _mockEventProducer;

        /// <summary>
        /// The mock mail manager
        /// </summary>
        private Mock<IMailManager> _mockMailManager;

        /// <summary>
        /// The mock alert report provider
        /// </summary>
        private Mock<IAlertReportProvider> _mockAlertReportProvider;

        /// <summary>
        /// The mock company repository
        /// </summary>
        private Mock<ICompanyRepository> _mockCompanyRepository;

        /// <summary>
        /// The mock application user repository
        /// </summary>
        private Mock<IAppUserRepository> _mockAppUserRepository;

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
            _mockAlertReportProvider = new Mock<IAlertReportProvider>();
            _mockAppUserRepository = new Mock<IAppUserRepository>();
            _mockCompanyRepository = new Mock<ICompanyRepository>();
            _target = new AlertReportSender("LI", _mockEventProducer.Object, _mockMailManager.Object, _mockAlertReportProvider.Object, _mockCompanyRepository.Object, _mockAppUserRepository.Object)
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
        public void SendAlertReportNullTest()
        {
            //Act
            _target.SendAlertReport(null);

            //Assert
            _mockEventProducer.Verify(x => x.Produce(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<BusinessLayer.Messaging.Models.Reports.ExportAlertOverviewReportEvent>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method of send the alert report.
        /// Expectation: Result should not be null and should return data for export
        /// </summary>
        [TestMethod]
        public void SendAlertReportTest()
        {
            //Arrange
            _mockEventProducer.Setup(x => x.Produce(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<BusinessLayer.Messaging.Models.Reports.ExportAlertOverviewReportEvent>())).Verifiable();

            //Act
            _target.SendAlertReport(AlertReportRequest);

            //Assert
            _mockEventProducer.Verify(x => x.Produce(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<BusinessLayer.Messaging.Models.Reports.ExportAlertOverviewReportEvent>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method for SendAlertOverviewReport null request. 
        /// Expectation: Result should not be null and response as expected.
        ///</summary>
        [TestMethod]
        public void SendAlertOverviewReportNullRequestTest()
        {
            //Act
            _target.SendAlertOverviewReport(null);

            //Assert
            _mockAlertReportProvider.Verify(x => x.Export(It.IsAny<ReportRequest>()), Times.Never);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Never);
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Never);
        }

        /// <summary>
        /// Scenario: Test method for SendAlertOverviewReport null request. 
        /// Expectation: Result should not be null and response as expected.
        ///</summary>
        [TestMethod]
        public void SendAlertOverviewReportTest()
        {
            //Arrange
            _mockAlertReportProvider.Setup(x => x.Export(It.IsAny<ReportRequest>())).Returns(TestData.GetBytes);
            _mockCompanyRepository.Setup(x => x.GetCompanyNameById(It.IsAny<int>())).Returns("test company").Verifiable();
            _mockAppUserRepository.Setup(x => x.GetEmailByUserId(It.IsAny<int>())).Returns("admin@li.comx").Verifiable();

            //Act
            _target.SendAlertOverviewReport(AlertReportRequest);

            //Assert
            Assert.IsNotNull(_mockMailManager.Object);
            Assert.AreEqual(Core.Common.Constants.Template.NewReportExportEmail, _mockMailManager.Object.TemplateKey);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Exactly(1));
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method for SendAlertOverviewReport request when no data found. 
        /// Expectation: Result should not be null and response as expected.
        ///</summary>
        [TestMethod]
        public void SendAlertOverviewReportNoDataFoundTest()
        {
            //Arrange
            _mockCompanyRepository.Setup(x => x.GetCompanyNameById(It.IsAny<int>())).Returns("test company").Verifiable();
            _mockAppUserRepository.Setup(x => x.GetEmailByUserId(It.IsAny<int>())).Returns("admin@li.comx").Verifiable();

            //Act
            _target.SendAlertOverviewReport(AlertReportRequest);

            //Assert
            Assert.IsNotNull(_mockMailManager.Object);
            Assert.AreEqual(Core.Common.Constants.Template.ReportExportNoRecordsFoundEmail, _mockMailManager.Object.TemplateKey);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Exactly(1));
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Once);
        }

        #endregion

        #region TestData

        /// <summary>
        /// Gets the alert report request.
        /// </summary>
        /// <value>
        /// The alert report request.
        /// </value>
        public static ReportRequest AlertReportRequest
        {
            get
            {
                return new ReportRequest
                {
                    CompanyId = 1,
                    StartOffset = 0,
                    UserId = 1,
                    ExportedBy = 1
                };
            }
        }

        #endregion
    }
}
