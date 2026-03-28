using LI.BusinessLayer.Messaging.Models.Reports;
using LI.BusinessLayer.Messaging.Processors.Reports;
using LI.BusinessLayer.Report.UserSatisfactionScore;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.Report;
using LI.Model.BusinessModel.Reports.UserSatisfactionScore;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;

namespace LI.BusinessLayer.Test.Messaging.Processors.Reports
{
    /// <summary>
    /// Export user satisfaction score report event processor test class
    /// </summary>
    [TestClass]
    public class ExportUserSatisfactionScoreReportEventProcessorTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private ExportUserSatisfactionScoreReportEventProcessor _target;

        /// <summary>
        /// The mock user satisfaction score report sender
        /// </summary>
        private Mock<IUserSatisfactionScoreReportSender> _mockUserSatisfactionScoreReportSender;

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
            _mockUserSatisfactionScoreReportSender = new Mock<IUserSatisfactionScoreReportSender>();
            _target = new ExportUserSatisfactionScoreReportEventProcessor("LI", _mockUserSatisfactionScoreReportSender.Object)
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
        public void ProcessNullTest()
        {
            //Act
            _target.Process(null);

            //Assert
            _mockUserSatisfactionScoreReportSender.Verify(x => x.Send(It.IsAny<UserSatisfactionScoreReportRequest>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test method for process to send user satisfaction score report.
        /// Expectation: Result should be match with expected result. 
        /// </summary>
        [TestMethod]
        public void ProcessTest()
        {
            //Arrange
            _mockUserSatisfactionScoreReportSender.Setup(x => x.Send(It.IsAny<UserSatisfactionScoreReportRequest>())).Verifiable();

            //Act
            _target.Process(ExportUserSatisfactionScoreReportEvent);

            //Assert
            _mockUserSatisfactionScoreReportSender.Verify(x => x.Send(It.IsAny<UserSatisfactionScoreReportRequest>()), Times.Once);
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the export user satisfaction score report event.
        /// </summary>
        /// <value>
        /// The export user satisfaction score report event.
        /// </value>
        private static ExportUserSatisfactionScoreReportEvent ExportUserSatisfactionScoreReportEvent =>
            new ExportUserSatisfactionScoreReportEvent
            {
                ReportOption = SearchReportGroup.CurrentPeriod,
                ReportPeriod = ReportPeriod.Week,
                StartDate = DateTime.Now.AddDays(-365).Date,
                EndDate = DateTime.Now.Date
            };

        #endregion
    }
}
