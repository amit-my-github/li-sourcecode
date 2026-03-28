using LI.BusinessLayer.Messaging.Models.Reports;
using LI.BusinessLayer.Messaging.Processors.Reports;
using LI.BusinessLayer.Report.Library;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.Report;
using LI.Core.Extensions;
using LI.Model.BusinessModel.Reports.Library;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Globalization;

namespace LI.BusinessLayer.Test.Messaging.Processors.Reports
{
    /// <summary>
    /// Export library book report event processor test class
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class ExportLibraryBookTotalUsageReportEventProcessorTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private ExportLibraryBookTotalUsageReportEventProcessor _target;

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
            _target = new ExportLibraryBookTotalUsageReportEventProcessor("LI", _mockLibraryReportSender.Object)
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
        /// Scenario: Test method for process to send total usage of library books report.
        /// Expectation: Result should be match with expected result. 
        /// </summary>
        [TestMethod]
        public void ProcessToSendTotalUsageOfLibraryBooksReportTest()
        {
            //Arrange
            _mockLibraryReportSender.Setup(x => x.SendTotalUsageOfLibraryBooksReport(It.IsAny<LibraryReportRequest>())).Verifiable();

            //Act
            _target.Process(LibraryBookTotalUsageReportRequest);

            //Assert
            _mockLibraryReportSender.Verify(x => x.SendTotalUsageOfLibraryBooksReport(It.IsAny<LibraryReportRequest>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method for verifying total usage of library books report null able. 
        /// Expectation: Result should not be null and response as expected.
        ///</summary>
        [TestMethod]
        public void ProcessToSendTotalUsageOfLibraryBooksReportNullTest()
        {
            //Act
            _target.Process(null);

            //Assert
            _mockLibraryReportSender.Verify(x => x.SendTotalUsageOfLibraryBooksReport(It.IsAny<LibraryReportRequest>()), Times.Never);
        }

        #endregion

        #region TestData

        /// <summary>
        /// Gets the library book total usage report request.
        /// </summary>
        /// <value>
        /// The library book total usage report request.
        /// </value>
        private static ExportLibraryBookTotalUsageReportEvent LibraryBookTotalUsageReportRequest
        {
            get
            {
                const string startDate = "01-01-2023";
                const string endDate = "03-13-2023";
                var request = new ExportLibraryBookTotalUsageReportEvent
                {
                    StartDate = Convert.ToDateTime(startDate, CultureInfo.InvariantCulture).Date,
                    EndDate = Convert.ToDateTime(endDate, CultureInfo.InvariantCulture).Date,
                    ApplicationId = 1,
                    ReportPeriod = ReportPeriod.Week,
                    SubSiteId = 1,
                    ReportOption = SearchReportGroup.CurrentPeriod
                };
                request.CompanyIds.AddRange(new List<int> { 1, 2, 3 });
                request.Publishers.Add("Wolters Kluwer");
                request.PublicationTitles.Add("25 jaar Awb In eenheid en verscheidenheid - druk: 1 - 2019");
                return request;
            }
        }

        #endregion
    }
}
