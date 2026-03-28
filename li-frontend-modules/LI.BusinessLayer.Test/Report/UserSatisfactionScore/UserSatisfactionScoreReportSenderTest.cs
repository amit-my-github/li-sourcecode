using LI.BusinessLayer.Mail;
using LI.BusinessLayer.Messaging.Producers;
using LI.BusinessLayer.Report.UserSatisfactionScore;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.Report;
using LI.Core.Extensions;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.Mail;
using LI.Model.BusinessModel.Reports;
using LI.Model.BusinessModel.Reports.UserSatisfactionScore;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;

namespace LI.BusinessLayer.Test.Report.UserSatisfactionScore
{
    /// <summary>
    /// User satisfaction score report sender test class
    /// </summary>
    [TestClass]
    public class UserSatisfactionScoreReportSenderTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IUserSatisfactionScoreReportSender _target;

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
        /// The mock user satisfaction score report data provider
        /// </summary>
        private Mock<IUserSatisfactionScoreReportDataProvider> _mockUserSatisfactionScoreReportDataProvider;

        /// <summary>
        /// The mock excel generator
        /// </summary>
        private Mock<IExcelGenerator> _mockExcelGenerator;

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
            _mockAppUserRepository = new Mock<IAppUserRepository>();
            _mockEventProducer = new Mock<IEventProducer>();
            _mockExcelGenerator = new Mock<IExcelGenerator>();
            _mockMailManager = new Mock<IMailManager>();
            _mockUserSatisfactionScoreReportDataProvider = new Mock<IUserSatisfactionScoreReportDataProvider>();
            _target = new UserSatisfactionScoreReportSender(SubSiteCode.LegalIntelligence, _mockEventProducer.Object, _mockMailManager.Object, _mockAppUserRepository.Object, _mockUserSatisfactionScoreReportDataProvider.Object, _mockExcelGenerator.Object)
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
        /// Scenario: Test "ExportUserSatisfactionScoreReport" method.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void ExportUserSatisfactionScoreReportTest()
        {
            //Arrange
            _mockEventProducer.Setup(x => x.Produce(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<BusinessLayer.Messaging.Models.Reports.ExportUserSatisfactionScoreReportEvent>())).Verifiable();

            //Act
            _target.ExportUserSatisfactionScoreReport(UserSatisfactionScoreReportRequest);

            //Assert
            _mockEventProducer.Verify(x => x.Produce(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<BusinessLayer.Messaging.Models.Reports.ExportUserSatisfactionScoreReportEvent>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test "Send" method with null request.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void SendReportNullTest()
        {
            //Arrange
            _mockUserSatisfactionScoreReportDataProvider.Setup(x => x.GetChartData(It.IsAny<UserSatisfactionScoreReportRequest>())).Verifiable();
            _mockExcelGenerator.Setup(x => x.GetReportData(It.IsAny<UserSatisfactionScoreReportRequest>(), It.IsAny<UserSatisfactionScoreData>())).Verifiable();
            _mockMailManager.Setup(x => x.SendMail(It.IsAny<MailData>())).Verifiable();

            //Act
            _target.Send(null);

            //Assert
            _mockUserSatisfactionScoreReportDataProvider.Verify(x => x.GetChartData(It.IsAny<UserSatisfactionScoreReportRequest>()), Times.Never);
            _mockExcelGenerator.Verify(x => x.GetReportData(It.IsAny<UserSatisfactionScoreReportRequest>(), It.IsAny<UserSatisfactionScoreData>()), Times.Never);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test "Send" method.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void SendReportTest()
        {
            //Arrange
            _mockUserSatisfactionScoreReportDataProvider.Setup(x => x.GetChartData(It.IsAny<UserSatisfactionScoreReportRequest>())).Returns(UserSatisfactionScoreData).Verifiable();
            _mockExcelGenerator.Setup(x => x.GetReportData(It.IsAny<UserSatisfactionScoreReportRequest>(), It.IsAny<UserSatisfactionScoreData>())).Returns(GetBytes).Verifiable();
            _mockMailManager.Setup(x => x.SendMail(It.IsAny<MailData>())).Verifiable();

            //Act
            _target.Send(UserSatisfactionScoreReportRequest);

            //Assert
            _mockUserSatisfactionScoreReportDataProvider.Verify(x => x.GetChartData(It.IsAny<UserSatisfactionScoreReportRequest>()), Times.Once);
            _mockExcelGenerator.Verify(x => x.GetReportData(It.IsAny<UserSatisfactionScoreReportRequest>(), It.IsAny<UserSatisfactionScoreData>()), Times.Once);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Once);
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the user satisfaction score report request.
        /// </summary>
        /// <value>
        /// The user satisfaction score report request.
        /// </value>
        private static UserSatisfactionScoreReportRequest UserSatisfactionScoreReportRequest =>
            new UserSatisfactionScoreReportRequest
            {
                ReportOption = SearchReportGroup.CurrentPeriod,
                ReportPeriod = ReportPeriod.Week,
                StartDate = DateTime.Now.AddDays(-365).Date,
                EndDate = DateTime.Now.Date
            };

        /// <summary>
        /// Users the satisfaction score data.
        /// </summary>
        /// <returns>
        /// Returns User satisfaction score data
        /// </returns>
        private static UserSatisfactionScoreData UserSatisfactionScoreData()
        {
            var userSatisfactionScoreReportData = new UserSatisfactionScoreData();
            userSatisfactionScoreReportData.Charts.AddRange(ChartData);
            userSatisfactionScoreReportData.Years.AddRange(Year);
            return userSatisfactionScoreReportData;
        }

        /// <summary>
        /// Gets the chart data.
        /// </summary>
        /// <value>
        /// The chart data.
        /// </value>
        private static ICollection<ChartData> ChartData => new List<ChartData>
        {
            new ChartData{Name = "2023-01", Count = 12},
            new ChartData{Name = "2023-02", Count = 22},
            new ChartData{Name = "2023-03", Count = 32},
        };

        /// <summary>
        /// Gets the years.
        /// </summary>
        /// <value>
        /// The years.
        /// </value>
        private static ICollection<string> Year
        {
            get
            {
                return new List<string>
                {
                    "2023"
                };
            }
        }

        /// <summary>
        /// Gets the get bytes.
        /// </summary>
        /// <value>
        /// The get bytes.
        /// </value>
        private static byte[] GetBytes => Convert.FromBase64String("R0lGODlhAQABAIAAAAAAAAAAACH5BAAAAAAALAAAAAABAAEAAAICTAEAOw==");

        #endregion
    }
}
