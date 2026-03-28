using LI.BusinessLayer.Messaging.Models.Reports;
using LI.BusinessLayer.Messaging.Processors.Reports;
using LI.BusinessLayer.Report.Library;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.Report;
using LI.Model.BusinessModel.Reports.Library;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;

namespace LI.BusinessLayer.Test.Messaging.Processors.Reports
{
    /// <summary>
    /// Export library shop purchase report event processor test class
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class ExportLibraryShopPurchaseReportEventProcessorTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private ExportLibraryShopPurchaseReportEventProcessor _target;

        /// <summary>
        /// The mock library report sender
        /// </summary>
        private Mock<ILibraryReportSender> _mockLibraryReportSender;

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
            _mockLibraryReportSender = new Mock<ILibraryReportSender>();
            _target = new ExportLibraryShopPurchaseReportEventProcessor("LI", _mockLibraryReportSender.Object)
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
        /// Scenario: Test method for process when event data is null.
        /// Expectation: Result should be same as expected. 
        ///</summary>
        [TestMethod]
        public void ProcessNullTest()
        {
            //Act
            _target.Process(null);

            //Assert
            _mockLibraryReportSender.Verify(x => x.SendShopPurchaseReport(It.IsAny<LibraryShopPurchaseReportRequest>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test method for process to send shop purchase report.
        /// Expectation: Result should match with expected result. 
        /// </summary>
        [TestMethod]
        public void ProcessToSendShopPurchaseReportTest()
        {
            //Arrange
            _mockLibraryReportSender.Setup(x => x.SendShopPurchaseReport(It.IsAny<LibraryShopPurchaseReportRequest>())).Verifiable();

            //Act
            _target.Process(ExportLibraryShopPurchaseReportRequest);

            //Assert
            _mockLibraryReportSender.Verify(x => x.SendShopPurchaseReport(It.IsAny<LibraryShopPurchaseReportRequest>()), Times.Once);
        }

        #endregion

        #region TestData

        /// <summary>
        /// Gets the export library shop purchase report request.
        /// </summary>
        /// <value>
        /// The export library shop purchase report request.
        /// </value>
        private static ExportLibraryShopPurchaseReportEvent ExportLibraryShopPurchaseReportRequest
        {
            get
            {
                var exportLibraryShopPurchaseReportEvent = new ExportLibraryShopPurchaseReportEvent
                {
                    StartDate = DateTime.Now.AddDays(-365).Date,
                    EndDate = DateTime.Now.Date,
                    ReportOption = SearchReportGroup.CurrentPeriod
                };
                exportLibraryShopPurchaseReportEvent.CompanyIds.Add(1);
                exportLibraryShopPurchaseReportEvent.Publishers.Add("Wolters Kluwer");
                exportLibraryShopPurchaseReportEvent.PublicationTitles.Add("25 jaar Awb In eenheid en verscheidenheid - druk: 1 - 2019");
                return exportLibraryShopPurchaseReportEvent;
            }
        }

        #endregion
    }
}
