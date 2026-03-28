using LI.BusinessLayer.Messaging.Models.Reports;
using LI.BusinessLayer.Messaging.Processors.Reports;
using LI.BusinessLayer.Report.AcademicBookshop;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.Report;
using LI.Model.BusinessModel.Reports.AcademicBookshop;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;

namespace LI.BusinessLayer.Test.Messaging.Processors.Reports
{
    /// <summary>
    /// Export bookshop report event processor test class.
    /// </summary>
    [TestClass]
    public class ExportBookshopReportEventProcessorTest : TestBase
    {

        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private ExportBookshopReportEventProcessor _target;

        /// <summary>
        /// The mock bookshop report sender
        /// </summary>
        private Mock<IBookshopReportSender> _mockBookshopReportSender;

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
            _mockBookshopReportSender = new Mock<IBookshopReportSender>();
            _target = new ExportBookshopReportEventProcessor("LI", _mockBookshopReportSender.Object)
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
            _mockBookshopReportSender.Setup(x => x.SendShopPurchaseReport(It.IsAny<BookshopReportDataRequest>())).Verifiable();

            //Act
            _target.Process(null);

            //Assert
            _mockBookshopReportSender.Verify(x => x.SendShopPurchaseReport(It.IsAny<BookshopReportDataRequest>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test method for process to send shop purchase report.
        /// Expectation: Result should be match with expected result. 
        /// </summary>
        [TestMethod]
        public void ProcessToSendBookshopPurchaseReportTest()
        {
            //Arrange
            _mockBookshopReportSender.Setup(x => x.SendShopPurchaseReport(It.IsAny<BookshopReportDataRequest>())).Verifiable();

            //Act
            _target.Process(ExportBookshopPurchaseReportEvent);

            //Assert
            _mockBookshopReportSender.Verify(x => x.SendShopPurchaseReport(It.IsAny<BookshopReportDataRequest>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method for process to send shop earning report.
        /// Expectation: Result should be match with expected result. 
        /// </summary>
        [TestMethod]
        public void ProcessToSendBookshopEarningReportTest()
        {
            //Arrange
            _mockBookshopReportSender.Setup(x => x.SendShopEarningReport(It.IsAny<BookshopReportDataRequest>())).Verifiable();

            //Act
            _target.Process(ExportBookshopEarningReportEvent);

            //Assert
            _mockBookshopReportSender.Verify(x => x.SendShopEarningReport(It.IsAny<BookshopReportDataRequest>()), Times.Once);
        }

        #endregion

        #region TestData

        /// <summary>
        /// Gets the export bookshop purchase report event.
        /// </summary>
        /// <value>
        /// The export bookshop purchase report event.
        /// </value>
        private static ExportBookshopReportEvent ExportBookshopPurchaseReportEvent =>
            new ExportBookshopReportEvent
            {
                ExportedBy = 115,
                StartDate = new DateTime(2021, 05, 12, 0, 0, 0, DateTimeKind.Unspecified),
                EndDate = new DateTime(2022, 05, 12, 0, 0, 0, DateTimeKind.Unspecified),
                ReportPeriod = ReportPeriod.Week,
                ReportOption = SearchReportGroup.CurrentPeriod,
                ReportType = BookshopReportType.ShopPurchase
            };

        /// <summary>
        /// Gets the export bookshop earning report event.
        /// </summary>
        /// <value>
        /// The export bookshop earning report event.
        /// </value>
        private static ExportBookshopReportEvent ExportBookshopEarningReportEvent =>
           new ExportBookshopReportEvent
           {
               ExportedBy = 115,
               StartDate = new DateTime(2021, 05, 12, 0, 0, 0, DateTimeKind.Unspecified),
               EndDate = new DateTime(2022, 05, 12, 0, 0, 0, DateTimeKind.Unspecified),
               ReportPeriod = ReportPeriod.Week,
               ReportOption = SearchReportGroup.CurrentPeriod,
               ReportType = BookshopReportType.ShopEarning
           };

        #endregion

    }
}
