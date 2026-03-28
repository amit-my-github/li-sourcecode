using LI.BusinessLayer.Messaging.Models.Reports;
using LI.BusinessLayer.Messaging.Processors.Reports;
using LI.BusinessLayer.Report.SourceUsage;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Model.BusinessModel.Reports.SourceUsage;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;

namespace LI.BusinessLayer.Test.Messaging.Processors.Reports
{
    /// <summary>
    /// Export source usage report event processor test class
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class ExportSourceUsageReportEventProcessorTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private ExportSourceUsageReportEventProcessor _target;

        /// <summary>
        /// The mock source usage report sender
        /// </summary>
        private Mock<ISourceUsageReportSender> _mockSourceUsageReportSender;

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
            _mockSourceUsageReportSender = new Mock<ISourceUsageReportSender>();
            _target = new ExportSourceUsageReportEventProcessor("LI", _mockSourceUsageReportSender.Object)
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
            _mockSourceUsageReportSender.Setup(x => x.Send(It.IsAny<SourceUsageReportRequest>())).Verifiable();

            //Act
            _target.Process(null);

            // Assert
            _mockSourceUsageReportSender.Verify(x => x.Send(It.IsAny<SourceUsageReportRequest>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test method for process to send source usage report.
        /// Expectation: Result should be match with expected result. 
        /// </summary>
        [TestMethod]
        public void ProcessToSendSourceUsageReportTest()
        {
            //Arrange
            _mockSourceUsageReportSender.Setup(x => x.Send(It.IsAny<SourceUsageReportRequest>())).Verifiable();

            //Act
            _target.Process(ExportSourceUsageReportRequest);

            //Assert
            _mockSourceUsageReportSender.Verify(x => x.Send(It.IsAny<SourceUsageReportRequest>()), Times.Once);
        }

        #endregion

        #region TestData

        /// <summary>
        /// Gets the export source usage report request.
        /// </summary>
        /// <value>
        /// The export source usage report request.
        /// </value>
        private static ExportSourceUsageReportEvent ExportSourceUsageReportRequest
        {
            get
            {
                var exportSourceUsageReportEvent = new ExportSourceUsageReportEvent
                {
                    ApplicationId = 1,
                    StartDate = new DateTime(2021, 6, 2, 15, 30, 3),
                    EndDate = new DateTime(2022, 6, 2, 15, 30, 3),
                    ReportPeriod = LI.Core.Solr.Field.AppUsageIndex.Year,
                    SubSiteId = null,
                    UserId = 111,
                    IsApplyUniqueUser = true
                };
                exportSourceUsageReportEvent.CompanyIds.Add(-5034);
                exportSourceUsageReportEvent.Publishers.Add("Kluwer");
                exportSourceUsageReportEvent.PublicationTitles.Add("European Banking Authority");
                return exportSourceUsageReportEvent;
            }
        }

        #endregion
    }
}
