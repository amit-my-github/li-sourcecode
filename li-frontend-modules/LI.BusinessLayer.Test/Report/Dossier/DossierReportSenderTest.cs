using LI.BusinessLayer.Dossier;
using LI.BusinessLayer.Mail;
using LI.BusinessLayer.Messaging.Producers;
using LI.BusinessLayer.Report.Dossier;
using LI.BusinessLayer.Test.Common;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Data.Repository.Company;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.Mail;
using LI.Model.BusinessModel.Reports.Dossier;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;

namespace LI.BusinessLayer.Test.Report.Dossier
{
    /// <summary>
    /// Dossier report sender test class
    /// </summary>
    [TestClass]
    public class DossierReportSenderTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IDossierReportSender _target;

        /// <summary>
        /// The mock event producer
        /// </summary>
        private Mock<IEventProducer> _mockEventProducer;

        /// <summary>
        /// The mock mail manager
        /// </summary>
        private Mock<IMailManager> _mockMailManager;

        /// <summary>
        /// The mock dossier report provider
        /// </summary>
        private Mock<IDossierReportProvider> _mockDossierReportProvider;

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
            _mockDossierReportProvider = new Mock<IDossierReportProvider>();
            _mockAppUserRepository = new Mock<IAppUserRepository>();
            _mockCompanyRepository = new Mock<ICompanyRepository>();
            _target = new DossierReportSender("LI", _mockEventProducer.Object, _mockMailManager.Object, _mockDossierReportProvider.Object, _mockCompanyRepository.Object, _mockAppUserRepository.Object)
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
        public void SendDossierReportNullTest()
        {
            //Act
            _target.SendDossierReport(null);

            //Assert
            _mockEventProducer.Verify(x => x.Produce(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<BusinessLayer.Messaging.Models.Reports.ExportDossierOverviewReportEvent>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method of send the dossier report.
        /// Expectation: Result should not be null and should return data for export
        /// </summary>
        [TestMethod]
        public void SendDossierReportTest()
        {
            //Arrange
            _mockEventProducer.Setup(x => x.Produce(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<BusinessLayer.Messaging.Models.Reports.ExportDossierOverviewReportEvent>())).Verifiable();

            //Act
            _target.SendDossierReport(DossierReportRequest);

            //Assert
            _mockEventProducer.Verify(x => x.Produce(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<BusinessLayer.Messaging.Models.Reports.ExportDossierOverviewReportEvent>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method for SendDossierOverviewReport null request. 
        /// Expectation: Result should not be null and response as expected.
        ///</summary>
        [TestMethod]
        public void SendDossierOverviewReportNullRequestTest()
        {
            //Act
            _target.SendDossierOverviewReport(null);

            //Assert
            _mockDossierReportProvider.Verify(x => x.Export(It.IsAny<ReportRequest>()), Times.Never);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Never);
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Never);
        }

        /// <summary>
        /// Scenario: Test method for SendDossierOverviewReport request. 
        /// Expectation: Result should not be null and response as expected.
        ///</summary>
        [TestMethod]
        public void SendDossierOverviewReportTest()
        {
            //Arrange
            _mockDossierReportProvider.Setup(x => x.Export(It.IsAny<ReportRequest>())).Returns(TestData.GetBytes);
            _mockCompanyRepository.Setup(x => x.GetCompanyNameById(It.IsAny<int>())).Returns("test company").Verifiable();
            _mockAppUserRepository.Setup(x => x.GetEmailByUserId(It.IsAny<int>())).Returns("admin@li.comx").Verifiable();

            //Act
            _target.SendDossierOverviewReport(DossierReportRequest);

            //Assert
            Assert.IsNotNull(_mockMailManager.Object);
            Assert.AreEqual(Core.Common.Constants.Template.NewReportExportEmail, _mockMailManager.Object.TemplateKey);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Exactly(1));
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method for SendDossierOverviewReport request when no data found. 
        /// Expectation: Result should not be null and response as expected.
        ///</summary>
        [TestMethod]
        public void SendDossierOverviewReportNoDataFoundTest()
        {
            //Arrange
            _mockCompanyRepository.Setup(x => x.GetCompanyNameById(It.IsAny<int>())).Returns("test company").Verifiable();
            _mockAppUserRepository.Setup(x => x.GetEmailByUserId(It.IsAny<int>())).Returns("admin@li.comx").Verifiable();

            //Act
            _target.SendDossierOverviewReport(DossierReportRequest);

            //Assert
            Assert.IsNotNull(_mockMailManager.Object);
            Assert.AreEqual(Core.Common.Constants.Template.ReportExportNoRecordsFoundEmail, _mockMailManager.Object.TemplateKey);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Exactly(1));
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Once);
        }

        #endregion

        #region TestData

        /// <summary>
        /// Gets the dossier report request.
        /// </summary>
        /// <value>
        /// The dossier report request.
        /// </value>
        public static ReportRequest DossierReportRequest
        {
            get
            {
                return new ReportRequest
                {
                    CompanyId = 1,
                    StartOffset = 0,
                    ExportedBy = 1
                };
            }
        }

        #endregion
    }
}
