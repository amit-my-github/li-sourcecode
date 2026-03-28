using LI.BusinessLayer.Mail;
using LI.BusinessLayer.Messaging.Producers;
using LI.BusinessLayer.Report.ProductOverview;
using LI.BusinessLayer.Source;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.Report;
using LI.Core.Extensions;
using LI.Data.Repository.Company;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.Mail;
using LI.Model.BusinessModel.Reports.ProductOverview;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;

namespace LI.BusinessLayer.Test.Report.ProductOverview
{
    /// <summary>
    /// Product overview report sender test class.
    /// </summary>
    [TestClass]
    public class ProductOverviewReportSenderTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target.
        /// </summary>
        private ProductOverviewReportSender _target;

        /// <summary>
        /// The mock event producer
        /// </summary>
        private Mock<IEventProducer> _mockEventProducer;

        /// <summary>
        /// The mock product overview report excel generator
        /// </summary>
        private Mock<IProductOverviewReportExcelGenerator> _mockProductOverviewReportExcelGenerator;

        /// <summary>
        /// The mock mail manager
        /// </summary>
        private Mock<IMailManager> _mockMailManager;

        /// <summary>
        /// The mock application user repository
        /// </summary>
        private Mock<IAppUserRepository> _mockAppUserRepository;

        /// <summary>
        /// The mock product overview data provider
        /// </summary>
        private Mock<IProductOverviewDataProvider> _mockProductOverviewDataProvider;

        /// <summary>
        /// The mock company repository
        /// </summary>
        private Mock<ICompanyRepository> _mockCompanyRepository;

        /// <summary>
        /// The mock source access right change report provider
        /// </summary>
        private Mock<ISourceAccessRightChangeReportProvider> _mockSourceAccessRightChangeReportProvider;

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
            _mockProductOverviewReportExcelGenerator = new Mock<IProductOverviewReportExcelGenerator>();
            _mockMailManager = new Mock<IMailManager>();
            _mockMailManager.SetupAllProperties();
            _mockAppUserRepository = new Mock<IAppUserRepository>();
            _mockProductOverviewDataProvider = new Mock<IProductOverviewDataProvider>();
            _mockCompanyRepository = new Mock<ICompanyRepository>();
            _mockSourceAccessRightChangeReportProvider = new Mock<ISourceAccessRightChangeReportProvider>();
            _target = new ProductOverviewReportSender("LI",
                _mockEventProducer.Object, _mockMailManager.Object, _mockAppUserRepository.Object, _mockProductOverviewDataProvider.Object, _mockProductOverviewReportExcelGenerator.Object, _mockCompanyRepository.Object, _mockSourceAccessRightChangeReportProvider.Object)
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
        /// Scenario: Test method of send the product overview report.
        /// Expectation: Result should not be null and should return data for export
        /// </summary>
        [TestMethod]
        public void ExportProductOverviewReportTest()
        {
            //Arrange
            _mockEventProducer.Setup(x => x.Produce(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<BusinessLayer.Messaging.Models.Reports.ExportProductOverviewReportEvent>())).Verifiable();

            //Act
            _target.Export(ProductOverviewReportRequest);

            //Assert
            _mockEventProducer.Verify(x => x.Produce(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<BusinessLayer.Messaging.Models.Reports.ExportProductOverviewReportEvent>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method for verifying nullable. 
        /// Expectation: Result should not be null and response as expected.
        ///</summary>
        [TestMethod]
        public void SendNullRequestTest()
        {
            //Arrange
            _mockProductOverviewDataProvider.Setup(x => x.GetProductOverviewDetails(It.IsAny<ProductOverviewReportRequest>())).Verifiable();
            _mockMailManager.Setup(x => x.SendMail(It.IsAny<MailData>())).Verifiable();

            //Act
            _target.Send(null);

            //Assert
            _mockProductOverviewDataProvider.Verify(x => x.GetProductOverviewDetails(It.IsAny<ProductOverviewReportRequest>()), Times.Never);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test method for product overview report data
        /// Expectation: Result should not be null and should return data for send
        /// </summary>
        [TestMethod]
        public void SendProductOverviewReportDataTest()
        {
            //Arrange
            _mockProductOverviewDataProvider.Setup(x => x.GetProductOverviewDetails(It.IsAny<ProductOverviewReportRequest>())).Returns(ProductOverviewReportData).Verifiable();
            _mockProductOverviewReportExcelGenerator.Setup(x => x.Generate(It.IsAny<ProductOverviewReportResponse>())).Returns(GetBytes);
            _mockAppUserRepository.Setup(x => x.GetEmailByUserId(It.IsAny<int>())).Returns("admin@li.comx").Verifiable();
            _mockCompanyRepository.Setup(x => x.GetCompanyNameById(It.IsAny<int>())).Returns("Test Company").Verifiable();

            //Act
            _target.Send(ProductOverviewReportRequest);

            //Assert
            Assert.IsNotNull(_mockMailManager.Object);
            Assert.AreEqual(Core.Common.Constants.Template.NewReportExportEmail, _mockMailManager.Object.TemplateKey);
            _mockAppUserRepository.Verify(x => x.GetEmailByUserId(It.IsAny<int>()), Times.Once);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Exactly(1));
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Once);
            _mockCompanyRepository.Verify(x => x.GetCompanyNameById(It.IsAny<int>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method for product overview report when no data found
        /// Expectation: Result should not be null and should send mail for no data found
        /// </summary>
        [TestMethod]
        public void SendProductOverviewReportNoDataFoundTest()
        {
            //Arrange
            _mockCompanyRepository.Setup(x => x.GetCompanyNameById(It.IsAny<int>())).Returns("Test Company").Verifiable();
            _mockAppUserRepository.Setup(x => x.GetEmailByUserId(It.IsAny<int>())).Returns("admin@li.comx").Verifiable();

            //Act
            _target.Send(ProductOverviewReportRequest);

            //Assert
            Assert.IsNotNull(_mockMailManager.Object);
            Assert.AreEqual(Core.Common.Constants.Template.ReportExportNoRecordsFoundEmail, _mockMailManager.Object.TemplateKey);
            _mockCompanyRepository.Verify(x => x.GetCompanyNameById(It.IsAny<int>()), Times.Once);
            _mockAppUserRepository.Verify(x => x.GetEmailByUserId(It.IsAny<int>()), Times.Once);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Exactly(1));
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method of send the source access rights change report.
        /// Expectation: Result should not be null and should return data for export
        /// </summary>
        [TestMethod]
        public void ExportSourceAccessRightChangeReportTest()
        {
            //Arrange
            _mockEventProducer.Setup(x => x.Produce(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<BusinessLayer.Messaging.Models.Reports.ExportSourceAccessRightsChangeReportEvent>())).Verifiable();

            //Act
            _target.ExportSourceAccessRightChangeReport(SourceAccessRightsChangeReportRequest);

            //Assert
            _mockEventProducer.Verify(x => x.Produce(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<BusinessLayer.Messaging.Models.Reports.ExportSourceAccessRightsChangeReportEvent>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method of send the source access rights change report.
        /// Expectation: Result should be same as expected
        /// </summary>
        [TestMethod]
        public void SendSourceAccessRightChangeReportNullTest()
        {
            //Arrange
            _mockSourceAccessRightChangeReportProvider.Setup(x => x.GetSourceAccessRightsChangeReportExportData(It.IsAny<long>(), It.IsAny<int>())).Verifiable();
            _mockMailManager.Setup(x => x.SendMail(It.IsAny<MailData>())).Verifiable();

            //Act
            _target.SendSourceAccessRightChangeReport(null);

            //Assert
            _mockSourceAccessRightChangeReportProvider.Verify(x => x.GetSourceAccessRightsChangeReportExportData(It.IsAny<long>(), It.IsAny<int>()), Times.Never);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test method of send the source access rights change report.
        /// Expectation: Result should be same as expected
        /// </summary>
        [TestMethod]
        public void SendSourceAccessRightChangeReportTest()
        {
            //Arrange
            _mockSourceAccessRightChangeReportProvider.Setup(x => x.GetSourceAccessRightsChangeReportExportData(It.IsAny<long>(), It.IsAny<int>())).Returns(GetBytes).Verifiable();
            _mockMailManager.Setup(x => x.SendMail(It.IsAny<MailData>())).Verifiable();

            //Act
            _target.SendSourceAccessRightChangeReport(SourceAccessRightsChangeReportRequest);

            //Assert
            Assert.IsNotNull(_mockMailManager.Object);
            Assert.AreEqual(Core.Common.Constants.Template.NewReportExportEmail, _mockMailManager.Object.TemplateKey);
            _mockSourceAccessRightChangeReportProvider.Verify(x => x.GetSourceAccessRightsChangeReportExportData(It.IsAny<long>(), It.IsAny<int>()), Times.Once);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method to send the scheduled product overview report.
        /// Expectation: Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void SendScheduledProductOverviewReportTest()
        {
            //Arrange
            _mockProductOverviewDataProvider.Setup(x => x.GetProductOverviewDetails(It.IsAny<ProductOverviewReportRequest>())).Returns(ProductOverviewReportData).Verifiable();
            _mockProductOverviewReportExcelGenerator.Setup(x => x.Generate(It.IsAny<ProductOverviewReportResponse>())).Returns(GetBytes);
            _mockAppUserRepository.Setup(x => x.GetEmailByUserId(It.IsAny<int>())).Returns("admin@li.comx").Verifiable();
            _mockCompanyRepository.Setup(x => x.GetCompanyNameById(It.IsAny<int>())).Returns("Test Company");

            //Act
            _target.Send(GetScheduledProductOverviewReportRequest);

            //Assert
            Assert.IsNotNull(_mockMailManager.Object);
            Assert.AreEqual(Core.Common.Constants.Template.NewReportExportEmail, _mockMailManager.Object.TemplateKey);
            _mockAppUserRepository.Verify(x => x.GetEmailByUserId(It.IsAny<int>()), Times.Never);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Exactly(2));
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Exactly(2));
        }

        /// <summary>
        /// Sends the source access right change report no data found test.
        /// </summary>
        [TestMethod]
        public void SendSourceAccessRightChangeReportNoDataFoundTest()
        {
            //Arrange
            _mockCompanyRepository.Setup(x => x.GetCompanyNameById(It.IsAny<int>())).Returns("Test Company").Verifiable();
            _mockAppUserRepository.Setup(x => x.GetEmailByUserId(It.IsAny<int>())).Returns("admin@li.comx").Verifiable();

            //Act
            _target.SendSourceAccessRightChangeReport(SourceAccessRightsChangeReportRequest);

            //Assert
            Assert.IsNotNull(_mockMailManager.Object);
            Assert.AreEqual(Core.Common.Constants.Template.ReportExportNoRecordsFoundEmail, _mockMailManager.Object.TemplateKey);
            _mockAppUserRepository.Verify(x => x.GetEmailByUserId(It.IsAny<int>()), Times.Once);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Exactly(1));
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Once);
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the product overview report request.
        /// </summary>
        /// <value>
        /// The product overview report request.
        /// </value>
        private static ProductOverviewReportRequest ProductOverviewReportRequest =>
            new ProductOverviewReportRequest
            {
                ExportedBy = 115,
                CompanyId = 1,
                PageSize = 50,
                StartOffset = 0
            };

        /// <summary>
        /// Gets the get bytes.
        /// </summary>
        /// <value>
        /// The get bytes.
        /// </value>
        private static byte[] GetBytes => Convert.FromBase64String("R0lGODlhAQABAIAAAAAAAAAAACH5BAAAAAAALAAAAAABAAEAAAICTAEAOw==");

        /// <summary>
        /// Gets the product overview report data.
        /// </summary>
        /// <value>
        /// The product overview report data.
        /// </value>
        private static ProductOverviewReportResponse ProductOverviewReportData
        {
            get
            {
                var productOverviewReportResponse = new ProductOverviewReportData
                {
                    AccessType = ProductAccessType.Free,
                    SourceType = SourceType.Blog,
                    LawArea = "Staats- en Bestuursrecht",
                    PublicationName = "Beleid en Maatschappij",
                    PublisherName = "BJu",
                    SecondaryTitle = "16-11-2020 - Boeken - BJu - 9789462908529",
                    Id = "101",
                    SourceId = 1,
                    Isbn = "9789462908529",
                    Authors = "Thomas, R.L., Warendorf, H.C.S.",
                    PublicationDate = "11/16/2020 12:00:00 AM",
                    Summary = "Is het huidige Nederlandse juridische instrumentarium afdoende om de ambitieuze klimaatdoelstellingen voor 2030 te verwezenlijken? Of bestaat er behoefte aan een andere interpretatie en toepassing van bestaande instrumenten, aan de doorontwikkeling van het bestaande recht of aan geheel nieuwe juridische instrumenten?Deze bundel bestaat uit vier delen.",
                    IssueYear = "2020"
                };
                var productOverviewReportData = new ProductOverviewReportResponse
                {
                    TotalRows = 1
                };
                productOverviewReportData.ProductOverviewReportData.Add(productOverviewReportResponse);
                return productOverviewReportData;
            }
        }

        /// <summary>
        /// Gets the source access rights change report request.
        /// </summary>
        /// <value>
        /// The source access rights change report request.
        /// </value>
        private static SourceAccessRightsChangeReportRequest SourceAccessRightsChangeReportRequest => new SourceAccessRightsChangeReportRequest
        {
            CompanyId = 1,
            ExportedBy = 112,
            RunId = 123
        };

        /// <summary>
        /// Gets the get scheduled source usage report request.
        /// </summary>
        /// <value>
        /// The get scheduled source usage report request.
        /// </value>
        private static ProductOverviewReportRequest GetScheduledProductOverviewReportRequest
        {
            get
            {
                var productOverviewReportRequest = new ProductOverviewReportRequest
                {
                    CompanyId = 1,
                    PageSize = 50,
                    StartOffset = 0,
                    IsScheduledReportRequest = true,
                    ScheduleType = ReportScheduleType.Monthly,
                    AccessType = ProductAccessType.Free,
                    SourceType = SourceType.Blog,
                    LawArea = "Staats- en Bestuursrecht"
                };
                productOverviewReportRequest.Email.AddRange(new List<string> { "user1@test.comx", "user2@test.comx" });
                return productOverviewReportRequest;
            }
        }

        #endregion
    }
}
