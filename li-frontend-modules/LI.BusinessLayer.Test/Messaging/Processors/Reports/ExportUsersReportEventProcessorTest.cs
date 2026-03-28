using LI.BusinessLayer.Messaging.Models.Reports;
using LI.BusinessLayer.Messaging.Processors.Reports;
using LI.BusinessLayer.Report.Users;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Model.BusinessModel.Reports.Users;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;

namespace LI.BusinessLayer.Test.Messaging.Processors.Reports
{
    /// <summary>
    /// Export users report event processor test class
    /// </summary>
    [TestClass]
    public class ExportUsersReportEventProcessorTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private ExportUsersReportEventProcessor _target;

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
            _target = new ExportUsersReportEventProcessor("LI", _mockUsersReportSender.Object)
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
            _mockUsersReportSender.Verify(x => x.Send(It.IsAny<UsersReportRequest>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test method for process to send users report.
        /// Expectation: Result should be match with expected result. 
        /// </summary>
        [TestMethod]
        public void ProcessToSendUsersReportTest()
        {
            //Arrange
            _mockUsersReportSender.Setup(x => x.Send(It.IsAny<UsersReportRequest>())).Verifiable();

            //Act
            _target.Process(ExportUsersReportRequest);

            //Assert
            _mockUsersReportSender.Verify(x => x.Send(It.IsAny<UsersReportRequest>()), Times.Once);
        }

        #endregion

        #region TestData

        /// <summary>
        /// Gets the export users report request.
        /// </summary>
        /// <value>
        /// The export users report request.
        /// </value>
        private static ExportUsersReportEvent ExportUsersReportRequest
        {
            get
            {
                var exportUsersReportEvent = new ExportUsersReportEvent
                {
                    StartDate = new DateTime(2021, 6, 2, 15, 30, 3),
                    EndDate = new DateTime(2022, 6, 2, 15, 30, 3),
                    ReportPeriod = LI.Core.Solr.Field.AppUsageIndex.Year,
                    SubSiteId = null,
                    UserId = 111,
                };
                exportUsersReportEvent.CompanyIds.Add(1);
                return exportUsersReportEvent;
            }
        }

        #endregion
    }
}
