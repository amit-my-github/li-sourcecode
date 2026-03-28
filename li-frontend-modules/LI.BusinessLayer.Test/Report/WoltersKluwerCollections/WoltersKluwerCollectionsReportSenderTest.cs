using LI.BusinessLayer.Mail;
using LI.BusinessLayer.Messaging.Producers;
using LI.BusinessLayer.Report.WoltersKluwerCollections;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.Report;
using LI.Core.Extensions;
using LI.Data.Repository.Company;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.Mail;
using LI.Model.BusinessModel.Reports.WoltersKluwerCollections;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;

namespace LI.BusinessLayer.Test.Report.WoltersKluwerCollections
{
    /// <summary>
    /// Wolters kluwer collections report sender test class
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class WoltersKluwerCollectionsReportSenderTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target.
        /// </summary>
        private WoltersKluwerCollectionsReportSender _target;

        /// <summary>
        /// The mock event producer
        /// </summary>
        private Mock<IEventProducer> _mockEventProducer;

        /// <summary>
        /// The mock product overview report excel generator
        /// </summary>
        private Mock<IWoltersKluwerCollectionsReportExcelGenerator> _mockWoltersKluwerCollectionsReportExcelGenerator;

        /// <summary>
        /// The mock mail manager
        /// </summary>
        private Mock<IMailManager> _mockMailManager;

        /// <summary>
        /// The mock application user repository
        /// </summary>
        private Mock<IAppUserRepository> _mockAppUserRepository;

        /// <summary>
        /// The mock wolters kluwer collections data provider
        /// </summary>
        private Mock<IWoltersKluwerCollectionsDataProvider> _mockWoltersKluwerCollectionsDataProvider;

        /// <summary>
        /// The mock company repository
        /// </summary>
        private Mock<ICompanyRepository> _mockCompanyRepository;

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
            _mockWoltersKluwerCollectionsReportExcelGenerator = new Mock<IWoltersKluwerCollectionsReportExcelGenerator>();
            _mockMailManager = new Mock<IMailManager>();
            _mockMailManager.SetupAllProperties();
            _mockAppUserRepository = new Mock<IAppUserRepository>();
            _mockWoltersKluwerCollectionsDataProvider = new Mock<IWoltersKluwerCollectionsDataProvider>();
            _mockCompanyRepository = new Mock<ICompanyRepository>();
            _target = new WoltersKluwerCollectionsReportSender("LI",
                _mockEventProducer.Object, _mockMailManager.Object, _mockAppUserRepository.Object, _mockWoltersKluwerCollectionsDataProvider.Object, _mockWoltersKluwerCollectionsReportExcelGenerator.Object, _mockCompanyRepository.Object)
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
        /// Scenario: Test method of send the wolters kluwer collections report.
        /// Expectation: Result should not be null and should return data for export
        /// </summary>
        [TestMethod]
        public void ExportWoltersKluwerCollectionsReportTest()
        {
            //Arrange
            _mockEventProducer.Setup(x => x.Produce(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<BusinessLayer.Messaging.Models.Reports.ExportWoltersKluwerCollectionsReportEvent>())).Verifiable();

            //Act
            _target.Export(WoltersKluwerCollectionsReportRequest);

            //Assert
            _mockEventProducer.Verify(x => x.Produce(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<BusinessLayer.Messaging.Models.Reports.ExportWoltersKluwerCollectionsReportEvent>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method for verifying nullable. 
        /// Expectation: Result should not be null and response as expected.
        ///</summary>
        [TestMethod]
        public void SendNullRequestTest()
        {
            //Arrange
            _mockWoltersKluwerCollectionsDataProvider.Setup(x => x.GetWoltersKluwerCollectionsDetails(It.IsAny<WoltersKluwerCollectionsReportRequest>())).Verifiable();
            _mockMailManager.Setup(x => x.SendMail(It.IsAny<MailData>())).Verifiable();

            //Act
            _target.Send(null);

            //Assert
            _mockWoltersKluwerCollectionsDataProvider.Verify(x => x.GetWoltersKluwerCollectionsDetails(It.IsAny<WoltersKluwerCollectionsReportRequest>()), Times.Never);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test method for wolters kluwer collections report data
        /// Expectation: Result should not be null and should return data for send
        /// </summary>
        [TestMethod]
        public void SendWoltersKluwerCollectionsReportDataTest()
        {
            //Arrange
            _mockWoltersKluwerCollectionsDataProvider.Setup(x => x.GetWoltersKluwerCollectionsDetails(It.IsAny<WoltersKluwerCollectionsReportRequest>())).Returns(WoltersKluwerCollectionsReportResponse).Verifiable();
            _mockWoltersKluwerCollectionsReportExcelGenerator.Setup(x => x.Generate(It.IsAny<WoltersKluwerCollectionsReportResponse>())).Returns(GetBytes);
            _mockAppUserRepository.Setup(x => x.GetEmailByUserId(It.IsAny<int>())).Returns("admin@li.comx").Verifiable();
            _mockCompanyRepository.Setup(x => x.GetCompanyNameById(It.IsAny<int>())).Returns("K company").Verifiable();

            //Act
            _target.Send(WoltersKluwerCollectionsReportRequest);

            //Assert
            Assert.IsNotNull(_mockMailManager.Object);
            Assert.AreEqual(Core.Common.Constants.Template.NewReportExportEmail, _mockMailManager.Object.TemplateKey);
            _mockCompanyRepository.Verify(x => x.GetCompanyNameById(It.IsAny<int>()), Times.Once);
            _mockAppUserRepository.Verify(x => x.GetEmailByUserId(It.IsAny<int>()), Times.Once);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Exactly(1));
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method for wolters kluwer collections report data for company admin
        /// Expectation: Result should not be null and should return data for send
        /// </summary>
        [TestMethod]
        public void SendWoltersKluwerCollectionsReportDataForCompanyAdminTest()
        {
            //Arrange
            _mockWoltersKluwerCollectionsDataProvider.Setup(x => x.GetWoltersKluwerCollectionsDetails(It.IsAny<WoltersKluwerCollectionsReportRequest>())).Returns(WoltersKluwerCollectionsReportResponse).Verifiable();
            _mockWoltersKluwerCollectionsReportExcelGenerator.Setup(x => x.Generate(It.IsAny<WoltersKluwerCollectionsReportResponse>())).Returns(GetBytes);
            _mockAppUserRepository.Setup(x => x.GetEmailByUserId(It.IsAny<int>())).Returns("admin@li.comx").Verifiable();

            //Act
            _target.Send(WoltersKluwerCollectionsReportRequestForCompanyAdmin);

            //Assert
            Assert.IsNotNull(_mockMailManager.Object);
            Assert.AreEqual(Core.Common.Constants.Template.NewReportExportEmail, _mockMailManager.Object.TemplateKey);
            _mockAppUserRepository.Verify(x => x.GetEmailByUserId(It.IsAny<int>()), Times.Once);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Exactly(1));
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method for wolters kluwer collections report data
        /// Expectation: Result should not be null and should return data for send
        /// </summary>
        [TestMethod]
        public void SendScheduledWoltersKluwerCollectionsReportTest()
        {
            //Arrange
            var request = new WoltersKluwerCollectionsReportRequest
            {
                ExportedBy = 115,
                CompanyId = 1,
                PageNumber = 1,
                SourceType = SourceType.Book,
                PublicationTitleId = 23,
                LawArea = "Algemeen",
                IsScheduledReportRequest = true
            };
            request.Email.AddRange(new List<string> { "user1@test.comx", "user2@test.comx" });
            _mockWoltersKluwerCollectionsDataProvider.Setup(x => x.GetWoltersKluwerCollectionsDetails(It.IsAny<WoltersKluwerCollectionsReportRequest>())).Returns(WoltersKluwerCollectionsReportResponse).Verifiable();
            _mockWoltersKluwerCollectionsReportExcelGenerator.Setup(x => x.Generate(It.IsAny<WoltersKluwerCollectionsReportResponse>())).Returns(GetBytes);
            _mockAppUserRepository.Setup(x => x.GetEmailByUserId(It.IsAny<int>())).Returns("admin@li.comx").Verifiable();
            _mockCompanyRepository.Setup(x => x.GetCompanyNameById(It.IsAny<int>())).Returns("K company").Verifiable();

            //Act
            _target.Send(request);

            //Assert
            Assert.IsNotNull(_mockMailManager.Object);
            Assert.AreEqual(Core.Common.Constants.Template.NewReportExportEmail, _mockMailManager.Object.TemplateKey);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Exactly(2));
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Exactly(2));
            _mockAppUserRepository.Verify(x => x.GetEmailByUserId(It.IsAny<int>()), Times.Never);
            _mockCompanyRepository.Verify(x => x.GetCompanyNameById(It.IsAny<int>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method for wolters kluwer collections report when no data found
        /// Expectation: Result should not be null and should send mail for no data found
        /// </summary>
        [TestMethod]
        public void SendWoltersKluwerCollectionsReportNoDataFoundTest()
        {
            //Arrange
            _mockCompanyRepository.Setup(x => x.GetCompanyNameById(It.IsAny<int>())).Returns("K company").Verifiable();
            _mockAppUserRepository.Setup(x => x.GetEmailByUserId(It.IsAny<int>())).Returns("admin@li.comx").Verifiable();

            //Act
            _target.Send(WoltersKluwerCollectionsReportRequest);

            //Assert
            Assert.IsNotNull(_mockMailManager.Object);
            Assert.AreEqual(Core.Common.Constants.Template.ReportExportNoRecordsFoundEmail, _mockMailManager.Object.TemplateKey);
            _mockCompanyRepository.Verify(x => x.GetCompanyNameById(It.IsAny<int>()), Times.Once);
            _mockAppUserRepository.Verify(x => x.GetEmailByUserId(It.IsAny<int>()), Times.Once);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Exactly(1));
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method for wolters kluwer collections report when no data found.
        /// Expectation: Result should not be null and should send mail
        /// </summary>
        [TestMethod]
        public void SendScheduledWoltersKluwerCollectionsReportWhenNoDataFoundTest()
        {
            //Arrange
            var request = new WoltersKluwerCollectionsReportRequest
            {
                ExportedBy = 115,
                CompanyId = 1,
                PageNumber = 1,
                SourceType = SourceType.Book,
                PublicationTitleId = 23,
                LawArea = "Algemeen",
                IsScheduledReportRequest = true,
                ScheduleType = ReportScheduleType.Monthly
            };
            request.Email.AddRange(new List<string> { "user1@test.comx", "user2@test.comx" });
            _mockCompanyRepository.Setup(x => x.GetCompanyNameById(It.IsAny<int>())).Returns("K company").Verifiable();

            //Act
            _target.Send(request);

            //Assert
            Assert.IsNotNull(_mockMailManager.Object);
            Assert.AreEqual(Core.Common.Constants.Template.ReportExportNoRecordsFoundEmail, _mockMailManager.Object.TemplateKey);
            _mockCompanyRepository.Verify(x => x.GetCompanyNameById(It.IsAny<int>()), Times.Once);
            _mockAppUserRepository.Verify(x => x.GetEmailByUserId(It.IsAny<int>()), Times.Never);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Exactly(2));
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Exactly(2));
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the wolters kluwer collections report request.
        /// </summary>
        /// <value>
        /// The wolters kluwer collections report request.
        /// </value>
        private static WoltersKluwerCollectionsReportRequest WoltersKluwerCollectionsReportRequest =>
            new WoltersKluwerCollectionsReportRequest
            {
                ExportedBy = 115,
                CompanyId = 1,
                PageNumber = 5
            };

        /// <summary>
        /// Gets the get bytes.
        /// </summary>
        /// <value>
        /// The get bytes.
        /// </value>
        private static byte[] GetBytes => Convert.FromBase64String("R0lGODlhAQABAIAAAAAAAAAAACH5BAAAAAAALAAAAAABAAEAAAICTAEAOw==");

        /// <summary>
        /// Gets the wolters kluwer collections report response.
        /// </summary>
        /// <value>
        /// The wolters kluwer collections report response.
        /// </value>
        private static WoltersKluwerCollectionsReportResponse WoltersKluwerCollectionsReportResponse
        {
            get
            {
                var woltersKluwerCollectionsReportData = new WoltersKluwerCollectionsReportData
                {
                    SourceType = SourceType.Blog,
                    LawArea = "Staats- en Bestuursrecht",
                    Publication = "NJ"
                };
                var woltersKluwerCollectionsReportResponse = new WoltersKluwerCollectionsReportResponse
                {
                    TotalRows = 1
                };
                woltersKluwerCollectionsReportResponse.WoltersKluwerCollectionsReportData.Add(woltersKluwerCollectionsReportData);
                return woltersKluwerCollectionsReportResponse;
            }
        }

        /// <summary>
        /// Gets the wolters kluwer collections report request for company admin.
        /// </summary>
        /// <value>
        /// The wolters kluwer collections report request for company admin.
        /// </value>
        private static WoltersKluwerCollectionsReportRequest WoltersKluwerCollectionsReportRequestForCompanyAdmin =>
            new WoltersKluwerCollectionsReportRequest
            {
                ExportedBy = 115,
                CompanyId = 1,
                PageNumber = 5,
                IsCompanyAdministrator = true
            };

        #endregion
    }
}
