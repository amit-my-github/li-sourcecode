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
    /// Export source access rights change report event processor test class
    /// </summary>
    [TestClass]
    public class ExportSourceAccessRightsChangeReportEventProcessorTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private ExportSourceAccessRightsChangeReportEventProcessor _target;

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
            _target = new ExportSourceAccessRightsChangeReportEventProcessor("LI", _mockProductOverviewReportSender.Object)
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
            _mockProductOverviewReportSender.Verify(x => x.SendSourceAccessRightChangeReport(It.IsAny<SourceAccessRightsChangeReportRequest>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test method for process to send source access rights change report.
        /// Expectation: Result should be match with expected result. 
        /// </summary>
        [TestMethod]
        public void ProcessToSendSourceAccessRightChangeReportTest()
        {
            //Arrange
            _mockProductOverviewReportSender.Setup(x => x.SendSourceAccessRightChangeReport(It.IsAny<SourceAccessRightsChangeReportRequest>())).Verifiable();

            //Act
            _target.Process(SourceAccessRightsChangeReportRequest);

            //Assert
            _mockProductOverviewReportSender.Verify(x => x.SendSourceAccessRightChangeReport(It.IsAny<SourceAccessRightsChangeReportRequest>()), Times.Once);
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the source access rights change report request.
        /// </summary>
        /// <value>
        /// The source access rights change report request.
        /// </value>
        private static ExportSourceAccessRightsChangeReportEvent SourceAccessRightsChangeReportRequest =>
            new ExportSourceAccessRightsChangeReportEvent
            {
                CompanyId = 1,
                ExportedBy = 12,
                RunId = 123
            };

        #endregion
    }
}
