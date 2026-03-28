using LI.BusinessLayer.Messaging.Models.Reports;
using LI.BusinessLayer.Messaging.Processors.Reports;
using LI.BusinessLayer.Report.SourceUsage;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Model.BusinessModel.Reports;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Globalization;

namespace LI.BusinessLayer.Test.Messaging.Processors.Reports
{
    /// <summary>
    /// Export Source usage report event processor test class
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class ExportClassicSourceUsageReportEventProcessorTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private ExportClassicSourceUsageReportEventProcessor _target;

        /// <summary>
        /// The mock source usage report export
        /// </summary>
        private Mock<ISourceUsageReportExport> _mockSourceUsageReportExport;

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
            _mockSourceUsageReportExport = new Mock<ISourceUsageReportExport>();
            _target = new ExportClassicSourceUsageReportEventProcessor("LI", _mockSourceUsageReportExport.Object)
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
            _mockSourceUsageReportExport.Verify(x => x.Send(It.IsAny<SourceUsageReportRequest>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test method for process to send source usage report.
        /// Expectation: Result should be match with expected result. 
        /// </summary>
        [TestMethod]
        public void ProcessToSendSourceUsageReportTest()
        {
            //Arrange
            _mockSourceUsageReportExport.Setup(x => x.Send(It.IsAny<SourceUsageReportRequest>())).Verifiable();

            //Act
            _target.Process(ExportSourceUsageReportRequest);

            //Assert
            _mockSourceUsageReportExport.Verify(x => x.Send(It.IsAny<SourceUsageReportRequest>()), Times.Once);
        }

        #endregion

        #region TestData

        /// <summary>
        /// Gets the export classic source usage report request.
        /// </summary>
        /// <value>
        /// The export classic source usage report request.
        /// </value>
        private static ExportClassicSourceUsageReportEvent ExportSourceUsageReportRequest
        {
            get
            {
                const string startDate = "06-02-2021";
                const string endDate = "06-02-2022";
                var exportSourceUsageReportEvent = new ExportClassicSourceUsageReportEvent
                {
                    ApplicationId = 1,
                    DepartmentName = "IT",
                    FunctionName = "IT",
                    StartDate = Convert.ToDateTime(startDate, CultureInfo.InvariantCulture).Date,
                    EndDate = Convert.ToDateTime(endDate, CultureInfo.InvariantCulture).Date,
                    ReportPeriod = LI.Core.Solr.Field.AppUsageIndex.Year,
                    SubSiteId = null,
                    Publisher = "alle uitgevers",
                    PublicationTitle = "0",
                };
                exportSourceUsageReportEvent.CompanyIds.Add(-5034);
                return exportSourceUsageReportEvent;
            }
        }

        #endregion
    }
}
