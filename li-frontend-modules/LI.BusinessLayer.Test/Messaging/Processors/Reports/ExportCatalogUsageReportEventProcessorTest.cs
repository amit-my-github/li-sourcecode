using LI.BusinessLayer.Messaging.Models.Reports;
using LI.BusinessLayer.Messaging.Processors.Reports;
using LI.BusinessLayer.Report.CatalogUsage;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.Report;
using LI.Model.BusinessModel.Reports.CatalogUsage;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;

namespace LI.BusinessLayer.Test.Messaging.Processors.Reports
{
    /// <summary>
    /// Export catalog usage report event processor test class
    /// </summary>
    [TestClass]
    public class ExportCatalogUsageReportEventProcessorTest : TestBase
    {

        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private ExportCatalogUsageReportEventProcessor _target;

        /// <summary>
        /// The mock catalog usage report sender
        /// </summary>
        private Mock<ICatalogUsageReportSender> _mockCatalogUsageReportSender;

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
            _mockCatalogUsageReportSender = new Mock<ICatalogUsageReportSender>();
            _target = new ExportCatalogUsageReportEventProcessor("LI", _mockCatalogUsageReportSender.Object)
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
            //Arrange
            _mockCatalogUsageReportSender.Setup(x => x.SendCatalogUsageReport(It.IsAny<CatalogUsageReportRequest>())).Verifiable();

            //Act
            _target.Process(null);

            //Assert
            _mockCatalogUsageReportSender.Verify(x => x.SendCatalogUsageReport(It.IsAny<CatalogUsageReportRequest>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test method for process to send catalog usage report.
        /// Expectation: Result should be match with expected result. 
        /// </summary>
        [TestMethod]
        public void ProcessToSendCatalogUsageReportTest()
        {
            //Arrange
            _mockCatalogUsageReportSender.Setup(x => x.SendCatalogUsageReport(It.IsAny<CatalogUsageReportRequest>())).Verifiable();

            //Act
            _target.Process(ExportCatalogUsageReportEvent);

            //Assert
            _mockCatalogUsageReportSender.Verify(x => x.SendCatalogUsageReport(It.IsAny<CatalogUsageReportRequest>()), Times.Once);
        }

        #endregion

        #region TestData

        /// <summary>
        /// Gets the export catalog usage report event.
        /// </summary>
        /// <value>
        /// The export catalog usage report event.
        /// </value>
        private static ExportCatalogUsageReportEvent ExportCatalogUsageReportEvent =>
            new ExportCatalogUsageReportEvent
            {
                UserId = 115,
                StartDate = new DateTime(2021, 05, 12),
                EndDate = new DateTime(2022, 05, 12),
                ReportOption = SearchReportGroup.CurrentPeriod,
                ReportPeriod = ReportPeriod.Week,
                ReportType = CatalogUsageReportType.DocumentUsageReport
            };

        #endregion
    }
}
