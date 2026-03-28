using LI.BusinessLayer.Mail;
using LI.BusinessLayer.Messaging.Producers;
using LI.BusinessLayer.Report.Users;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.Report;
using LI.Core.Extensions;
using LI.Core.Solr.Field;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Company;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.Mail;
using LI.Model.BusinessModel.Reports.Users;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Globalization;

namespace LI.BusinessLayer.Test.Report.Users
{
    /// <summary>
    /// Users report sender test class
    /// </summary>
    [TestClass]
    public class UsersReportSenderTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private UsersReportSender _target;

        /// <summary>
        /// The mock users report exporter
        /// </summary>
        private Mock<IUsersReportExporter> _mockUsersReportExporter;

        /// <summary>
        /// The mock search type repository
        /// </summary>
        private Mock<ICompanyRepository> _mockCompanyRepository;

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
            _mockUsersReportExporter = new Mock<IUsersReportExporter>();
            _mockCompanyRepository = new Mock<ICompanyRepository>();
            _mockMailManager = new Mock<IMailManager>();
            _mockMailManager.SetupAllProperties();
            _mockAppUserRepository = new Mock<IAppUserRepository>();
            _mockEventProducer = new Mock<IEventProducer>();
            _target = new UsersReportSender("LI", _mockEventProducer.Object, _mockMailManager.Object, _mockUsersReportExporter.Object, _mockAppUserRepository.Object, _mockCompanyRepository.Object)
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
        public void SendUsersReportNullTest()
        {
            //Act
            _target.SendChartData(null);

            //Assert
            _mockEventProducer.Verify(x => x.Produce(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<BusinessLayer.Messaging.Models.Reports.ExportUsersReportEvent>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method of send the users report.
        /// Expectation: Result should not be null and should return data for export
        /// </summary>
        [TestMethod]
        public void SendUsersReportTest()
        {
            //Arrange
            _mockEventProducer.Setup(x => x.Produce(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<BusinessLayer.Messaging.Models.Reports.ExportUsersReportEvent>())).Verifiable();

            //Act
            _target.SendChartData(UsersReportRequest);

            //Assert
            _mockEventProducer.Verify(x => x.Produce(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<BusinessLayer.Messaging.Models.Reports.ExportUsersReportEvent>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method for verifying nullable. 
        /// Expectation: Result should not be null and response as expected.
        ///</summary>
        [TestMethod]
        public void SendNullRequestTest()
        {
            //Act
            _target.Send(null);

            //Assert
            _mockUsersReportExporter.Verify(x => x.GetExportData(It.IsAny<UsersReportRequest>()), Times.Never);
            _mockAppUserRepository.Verify(x => x.GetEmailByUserId(It.IsAny<int>()), Times.Never);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Never);
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Never);
        }

        /// <summary>
        /// Scenario: Test method for sending sub-sites unique users data
        /// Expectation: Result should not be null and should return data for send
        /// </summary>
        [TestMethod]
        public void SendSubSiteUniqueUsersDataTest()
        {
            //Arrange
            _mockUsersReportExporter.Setup(x => x.GetExportData(It.IsAny<UsersReportRequest>())).Returns(GetBytes).Verifiable();
            _mockAppUserRepository.Setup(x => x.GetEmailByUserId(It.IsAny<int>())).Returns("admin@li.comx").Verifiable();

            //Act
            _target.Send(UsersReportRequest);

            //Assert
            _mockUsersReportExporter.Verify(x => x.GetExportData(It.IsAny<UsersReportRequest>()), Times.Once);
            _mockAppUserRepository.Verify(x => x.GetEmailByUserId(It.IsAny<int>()), Times.Once);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Exactly(1));
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method for sending sub-sites unique users data without pass company Id
        /// Expectation: Result should not be null and should return data for send
        /// </summary>
        [TestMethod]
        public void SendSubSiteUniqueUsersDataWithoutCompanyTest()
        {
            //Arrange
            var request = UsersReportRequest;
            request.CompanyIds.Clear(); 
            _mockCompanyRepository.Setup(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<int>(), It.IsAny<bool>())).Returns(CompanyData).Verifiable();
            _mockUsersReportExporter.Setup(x => x.GetExportData(It.IsAny<UsersReportRequest>())).Returns(GetBytes).Verifiable();
            _mockAppUserRepository.Setup(x => x.GetEmailByUserId(It.IsAny<int>())).Returns("admin@li.comx").Verifiable();

            //Act
            _target.Send(request);

            //Assert
            _mockCompanyRepository.Verify(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<int>(), It.IsAny<bool>()), Times.Once);
            _mockUsersReportExporter.Verify(x => x.GetExportData(It.IsAny<UsersReportRequest>()), Times.Once);
            _mockAppUserRepository.Verify(x => x.GetEmailByUserId(It.IsAny<int>()), Times.Once);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Exactly(1));
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method to send user activity metrics. 
        /// Expectation: Result should be same as expected.
        ///</summary>
        [TestMethod]
        public void SendUserActivityMetricsTest()
        {
            //Act
            _target.SendUserActivityMetrics(1);

            //Assert
            _mockEventProducer.Verify(x => x.Produce(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<BusinessLayer.Messaging.Models.Reports.ExportUserActivityMetricsReportEvent>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method to send user activity metrics report.
        /// Expectation: Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void SendUserActivityMetricsReportTest()
        {
            //Arrange
            _mockUsersReportExporter.Setup(x => x.GetUserActivityMetrics()).Returns(GetBytes).Verifiable();
            _mockAppUserRepository.Setup(x => x.GetEmailByUserId(It.IsAny<int>())).Returns("admin@li.comx").Verifiable();

            //Act
            _target.SendUserActivityMetricsReport(1);

            //Assert
            Assert.IsNotNull(_mockMailManager.Object);
            Assert.AreEqual(Core.Common.Constants.Template.NewReportExportEmail, _mockMailManager.Object.TemplateKey);
            _mockUsersReportExporter.Verify(x => x.GetUserActivityMetrics(), Times.Once);
            _mockAppUserRepository.Verify(x => x.GetEmailByUserId(It.IsAny<int>()), Times.Once);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Once);
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method to send user activity metrics report when no data found.
        /// Expectation: Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void SendUserActivityMetricsReportWhenNoDataFoundTest()
        {
            //Arrange
            _mockUsersReportExporter.Setup(x => x.GetUserActivityMetrics()).Returns(new byte[0]).Verifiable();
            _mockAppUserRepository.Setup(x => x.GetEmailByUserId(It.IsAny<int>())).Returns("admin@li.comx").Verifiable();

            //Act
            _target.SendUserActivityMetricsReport(1);

            //Assert
            Assert.IsNotNull(_mockMailManager.Object);
            Assert.AreEqual(Core.Common.Constants.Template.ReportExportNoRecordsFoundEmail, _mockMailManager.Object.TemplateKey);
            _mockUsersReportExporter.Verify(x => x.GetUserActivityMetrics(), Times.Once);
            _mockAppUserRepository.Verify(x => x.GetEmailByUserId(It.IsAny<int>()), Times.Once);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Once);
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method to send user activity metrics scheduled report successfully.
        /// Expectation: The GetUserActivityMetrics method should be called once, and the email should be sent once with the expected parameters.
        /// </summary>
        [TestMethod]
        public void SendUserActivityMetricsScheduledReportRequestSuccessTest()
        {
            // Arrange
            var userActivityReportRequest = new UserActivityReportRequest
            {
                IsScheduledReportRequest = true,
                ScheduleName = "DailyReport",
                ScheduleType = "M"
            };
             
            _mockUsersReportExporter.Setup(x => x.GetUserActivityMetrics()).Returns(GetBytes).Verifiable();
            _mockAppUserRepository.Setup(x => x.GetEmailByUserId(It.IsAny<int>())).Returns("user@example.com").Verifiable();

            // Act
            _target.SendUserActivityMetricsScheduledReportRequest(userActivityReportRequest);

            // Assert
            _mockUsersReportExporter.Verify(x => x.GetUserActivityMetrics(), Times.Once);
            _mockAppUserRepository.Verify(x => x.GetEmailByUserId(It.IsAny<int>()), Times.Exactly(2)); // Called in both SendUserActivityMetricsScheduledReportRequest and SendScheduledReportRequest
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method to handle null request when sending user activity metrics scheduled report.
        /// Expectation: No methods should be called, and no emails should be sent.
        /// </summary>
        [TestMethod]
        public void SendUserActivityMetricsScheduledReportRequestNullRequestTest()
        {
            // Act
             _target.SendUserActivityMetricsScheduledReportRequest(null);

            //Assert
            _mockUsersReportExporter.Verify(x => x.GetExportData(It.IsAny<UsersReportRequest>()), Times.Never);
            _mockAppUserRepository.Verify(x => x.GetEmailByUserId(It.IsAny<int>()), Times.Never);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Never);
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Never);
        }

        #endregion

        #region TestData

        /// <summary>
        /// Gets the company data.
        /// </summary>
        /// <value>
        /// The company data.
        /// </value>
        private static List<CompanyDTO> CompanyData => new List<CompanyDTO>
        {
            new CompanyDTO { CompID = 1, Name = "Test1" },
            new CompanyDTO { CompID = 2, Name = "Test2" },
            new CompanyDTO { CompID = 3, Name = "Test3" }
        };

        /// <summary>
        /// Gets the get bytes.
        /// </summary>
        /// <value>
        /// The get bytes.
        /// </value>
        private static byte[] GetBytes => Convert.FromBase64String("R0lGODlhAQABAIAAAAAAAAAAACH5BAAAAAAALAAAAAABAAEAAAICTAEAOw==");

        /// <summary>
        /// Gets the get users report request.
        /// </summary>
        /// <value>
        /// The get users report request.
        /// </value>
        public static UsersReportRequest UsersReportRequest
        {
            get
            {
                const string startDate = "01-01-2022";
                const string endDate = "01-01-2023";
                var request = new UsersReportRequest
                {
                    StartDate = Convert.ToDateTime(startDate, CultureInfo.InvariantCulture).Date,
                    EndDate = Convert.ToDateTime(endDate, CultureInfo.InvariantCulture).Date,
                    ReportPeriod = AppUsageIndex.Week,
                    ReportOption = SearchReportGroup.CurrentPeriod,
                    SubSiteId = null,
                };
                request.CompanyIds.AddRange(new List<int> { 1, 2, 3 });
                return request;
            }
        }

        #endregion
    }
}
