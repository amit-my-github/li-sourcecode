using LI.BusinessLayer.Messaging.Models.Reports;
using LI.BusinessLayer.Messaging.Processors.Reports;
using LI.BusinessLayer.Report.Awareness;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Model.BusinessModel.Reports.Alert;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;

namespace LI.BusinessLayer.Test.Messaging.Processors.Reports
{
    /// <summary>
    /// Export alert overview report event processor test class
    /// </summary>
    [TestClass]
    public class ExportAlertOverviewReportEventProcessorTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private ExportAlertOverviewReportEventProcessor _target;

        /// <summary>
        /// The mock alert report sender
        /// </summary>
        private Mock<IAlertReportSender> _mockAlertReportSender;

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
            _mockAlertReportSender = new Mock<IAlertReportSender>();
            _target = new ExportAlertOverviewReportEventProcessor("LI", _mockAlertReportSender.Object)
            {
                UiCultureCode = CultureCode.DutchNetherlands
            };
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
            _mockAlertReportSender.Verify(x => x.SendAlertOverviewReport(It.IsAny<ReportRequest>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test method for process to send alert overview report.
        /// Expectation: Result should be match with expected result. 
        /// </summary>
        [TestMethod]
        public void ProcessToSendAlertOverviewReportTest()
        {
            //Arrange
            _mockAlertReportSender.Setup(x => x.SendAlertOverviewReport(It.IsAny<ReportRequest>())).Verifiable();

            //Act
            _target.Process(ExportAlertOverviewReportEvent);

            //Assert
            _mockAlertReportSender.Verify(x => x.SendAlertOverviewReport(It.IsAny<ReportRequest>()), Times.Once);
        }

        #endregion

        #region TestData

        /// <summary>
        /// Gets the export alert overview report event.
        /// </summary>
        /// <value>
        /// The export alert overview report event.
        /// </value>
        private static ExportAlertOverviewReportEvent ExportAlertOverviewReportEvent
        {
            get
            {
                var exportAlertOverviewReportEvent = new ExportAlertOverviewReportEvent
                {
                    CompanyId = 1,
                    Department = "IT",
                    StartOffset = 0,
                    UserId = 111,
                    ExportedBy = 1
                };
                return exportAlertOverviewReportEvent;
            }
        }

        #endregion
    }
}
