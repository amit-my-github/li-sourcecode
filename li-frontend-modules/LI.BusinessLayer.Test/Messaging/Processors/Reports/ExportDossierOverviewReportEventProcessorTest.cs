using LI.BusinessLayer.Messaging.Models.Reports;
using LI.BusinessLayer.Messaging.Processors.Reports;
using LI.BusinessLayer.Report.Dossier;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Model.BusinessModel.Reports.Dossier;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;

namespace LI.BusinessLayer.Test.Messaging.Processors.Reports
{
    /// <summary>
    /// Export dossier overview report event processor test class
    /// </summary>
    [TestClass]
    public class ExportDossierOverviewReportEventProcessorTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private ExportDossierOverviewReportEventProcessor _target;

        /// <summary>
        /// The mock dossier report sender
        /// </summary>
        private Mock<IDossierReportSender> _mockDossierReportSender;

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
            _mockDossierReportSender = new Mock<IDossierReportSender>();
            _target = new ExportDossierOverviewReportEventProcessor("LI", _mockDossierReportSender.Object)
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
            _mockDossierReportSender.Verify(x => x.SendDossierOverviewReport(It.IsAny<ReportRequest>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test method for process to send dossier overview report.
        /// Expectation: Result should be match with expected result. 
        /// </summary>
        [TestMethod]
        public void ProcessToSendDossierOverviewReportTest()
        {
            //Arrange
            _mockDossierReportSender.Setup(x => x.SendDossierOverviewReport(It.IsAny<ReportRequest>())).Verifiable();

            //Act
            _target.Process(ExportDossierOverviewReportEvent);

            //Assert
            _mockDossierReportSender.Verify(x => x.SendDossierOverviewReport(It.IsAny<ReportRequest>()), Times.Once);
        }

        #endregion

        #region TestData

        /// <summary>
        /// Gets the export dossier overview report event.
        /// </summary>
        /// <value>
        /// The export dossier overview report event.
        /// </value>
        private static ExportDossierOverviewReportEvent ExportDossierOverviewReportEvent
        {
            get
            {
                var exportDossierOverviewReportEvent = new ExportDossierOverviewReportEvent
                {
                    CompanyId = 1,
                    Department = "IT",
                    StartOffset = 0,
                    ExportedBy = 1
                };
                return exportDossierOverviewReportEvent;
            }
        }

        #endregion
    }
}
