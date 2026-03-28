using LI.BusinessLayer.Messaging.Models.Reports;
using LI.BusinessLayer.Messaging.Processors.Reports;
using LI.BusinessLayer.Report.Users;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;

namespace LI.BusinessLayer.Test.Messaging.Processors.Reports
{
    /// <summary>
    /// Export user activity metrics report event processor test class
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class ExportUserActivityMetricsReportEventProcessorTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private ExportUserActivityMetricsReportEventProcessor _target;

        /// <summary>
        /// The mock users report sender
        /// </summary>
        private Mock<IUsersReportSender> _mockUsersReportSender;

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
            _mockUsersReportSender = new Mock<IUsersReportSender>();
            _target = new ExportUserActivityMetricsReportEventProcessor(SubSiteCode.LegalIntelligence, _mockUsersReportSender.Object)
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
        /// Scenario: Test method for process when event data is null.
        /// Expectation: Result should be same as expected.
        ///</summary>
        [TestMethod]
        public void ProcessNullTest()
        {
            //Act
            _target.Process(null);

            //Assert
            _mockUsersReportSender.Verify(x => x.SendUserActivityMetricsReport(It.IsAny<int>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test method for process to send user activity metrics report.
        /// Expectation: Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void ProcessTest()
        {
            //Arrange
            var exportUserActivityMetricsReportEvent = new ExportUserActivityMetricsReportEvent { ReportRequestedBy = 1 };
            _mockUsersReportSender.Setup(x => x.SendUserActivityMetricsReport(It.IsAny<int>())).Verifiable();

            //Act
            _target.Process(exportUserActivityMetricsReportEvent);

            //Assert
            _mockUsersReportSender.Verify(x => x.SendUserActivityMetricsReport(It.IsAny<int>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method for processing a scheduled user activity metrics report request.
        /// Expectation: SendUserActivityMetricsScheduledReportRequest should be called once.
        /// </summary>
        [TestMethod]
        public void ProcessForScheduledReportRequestTest()
        {
            // Arrange
            var exportUserActivityMetricsReportEvent = new ExportUserActivityMetricsReportEvent
            {
                ReportRequestedBy = 1,
                IsScheduledReportRequest = true,
            };
            _mockUsersReportSender.Setup(x => x.SendUserActivityMetricsScheduledReportRequest(It.IsAny<Model.BusinessModel.Reports.Users.UserActivityReportRequest>()))
                .Verifiable();

            // Act
            _target.Process(exportUserActivityMetricsReportEvent);

            // Assert
            _mockUsersReportSender.Verify(x => x.SendUserActivityMetricsScheduledReportRequest(It.IsAny<Model.BusinessModel.Reports.Users.UserActivityReportRequest>()), Times.Once);
        }

        #endregion
    }
}
