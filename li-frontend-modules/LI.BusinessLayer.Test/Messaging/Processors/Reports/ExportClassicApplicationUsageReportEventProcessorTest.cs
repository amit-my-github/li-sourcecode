using LI.BusinessLayer.Messaging.Models.Reports;
using LI.BusinessLayer.Messaging.Processors.Reports;
using LI.BusinessLayer.Report.ApplicationUsage;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Model.BusinessModel.Reports;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Globalization;

namespace LI.BusinessLayer.Test.Messaging.Processors.Reports
{
    /// <summary>
    /// Export classic application usage report event processor test class.
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class ExportClassicApplicationUsageReportEventProcessorTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private ExportClassicApplicationUsageReportEventProcessor _target;

        /// <summary>
        /// The mock application usage report export
        /// </summary>
        private Mock<IApplicationUsageReportExport> _mockApplicationUsageReportExport;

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
            _mockApplicationUsageReportExport = new Mock<IApplicationUsageReportExport>();
            _target = new ExportClassicApplicationUsageReportEventProcessor("LI", _mockApplicationUsageReportExport.Object)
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
            _mockApplicationUsageReportExport.Verify(x => x.Send(It.IsAny<ApplicationUsageReportRequest>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test method for process to send application usage report.
        /// Expectation: Result should be match with expected result. 
        /// </summary>
        [TestMethod]
        public void ProcessToSendApplicationUsageReportTest()
        {
            //Arrange
            _mockApplicationUsageReportExport.Setup(x => x.Send(It.IsAny<ApplicationUsageReportRequest>())).Verifiable();

            //Act
            _target.Process(EventClassicApplicationUsageReportRequest);

            //Assert
            _mockApplicationUsageReportExport.Verify(x => x.Send(It.IsAny<ApplicationUsageReportRequest>()), Times.Once);
        }

        #endregion

        #region TestData

        /// <summary>
        /// Gets the event classic application usage report request.
        /// </summary>
        /// <value>
        /// The event classic application usage report request.
        /// </value>
        private static ExportClassicApplicationUsageReportEvent EventClassicApplicationUsageReportRequest
        {
            get
            {
                const string startDate = "06-02-2021";
                const string endDate = "06-02-2022";
                var exportApplicationUsageReportEvent = new ExportClassicApplicationUsageReportEvent
                {
                    ApplicationId = 1,
                    DepartmentName = "IT",
                    FunctionName = "IT",
                    StartDate = Convert.ToDateTime(startDate, CultureInfo.InvariantCulture).Date,
                    EndDate = Convert.ToDateTime(endDate, CultureInfo.InvariantCulture).Date,
                    ReportPeriod = LI.Core.Solr.Field.AppUsageIndex.Year,
                    SubSiteId = null
                };
                exportApplicationUsageReportEvent.CompanyIds.Add(-5034);
                exportApplicationUsageReportEvent.SearchTypeIds.AddRange(new List<string> { "31", "32", "34" });
                return exportApplicationUsageReportEvent;
            }
        }

        #endregion
    }
}
