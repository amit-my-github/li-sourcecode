using LI.BusinessLayer.Messaging.Models.Reports;
using LI.BusinessLayer.Messaging.Processors.Reports;
using LI.BusinessLayer.Report.ProductOverview;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Model.BusinessModel.Reports.ProductOverview;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;

namespace LI.BusinessLayer.Test.Messaging.Processors.Reports
{
    /// <summary>
    /// Export product overview report event processor test class.
    /// </summary>
    [TestClass]
    public class ExportProductOverviewReportEventProcessorTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private ExportProductOverviewReportEventProcessor _target;

        /// <summary>
        /// The mock product overview report sender
        /// </summary>
        private Mock<IProductOverviewReportSender> _mockProductOverviewReportSender;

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
            _mockProductOverviewReportSender = new Mock<IProductOverviewReportSender>();
            _target = new ExportProductOverviewReportEventProcessor("LI", _mockProductOverviewReportSender.Object)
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
            _mockProductOverviewReportSender.Verify(x => x.Send(It.IsAny<ProductOverviewReportRequest>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test method for process to send product overview report.
        /// Expectation: Result should be match with expected result. 
        /// </summary>
        [TestMethod]
        public void ProcessToSendProductOverviewReportTest()
        {
            //Arrange
            _mockProductOverviewReportSender.Setup(x => x.Send(It.IsAny<ProductOverviewReportRequest>())).Verifiable();

            //Act
            _target.Process(ExportProductOverviewReportEvent);

            //Assert
            _mockProductOverviewReportSender.Verify(x => x.Send(It.IsAny<ProductOverviewReportRequest>()), Times.Once);
        }

        #endregion

        #region TestData

        /// <summary>
        /// Gets the export product overview report event.
        /// </summary>
        /// <value>
        /// The export product overview report event.
        /// </value>
        private static ExportProductOverviewReportEvent ExportProductOverviewReportEvent =>
            new ExportProductOverviewReportEvent
            {
                ExportedBy = 115,
                AccessType = ProductAccessType.Free,
                PageSize = 50,
                SubSiteId = 1,
                CompanyId = 1
            };

        #endregion

    }
}
