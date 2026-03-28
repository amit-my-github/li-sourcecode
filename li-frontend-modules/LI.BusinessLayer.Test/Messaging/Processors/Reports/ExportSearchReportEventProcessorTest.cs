using LI.BusinessLayer.Messaging.Models.Reports;
using LI.BusinessLayer.Messaging.Processors.Reports;
using LI.BusinessLayer.Report.Search;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.Report;
using LI.Core.Extensions;
using LI.Core.Solr.Field;
using LI.Model.BusinessModel.Reports.Search;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;

namespace LI.BusinessLayer.Test.Messaging.Processors.Reports
{
    /// <summary>
    /// Export search report event processor test class
    /// </summary>
    [TestClass]
    public class ExportSearchReportEventProcessorTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private ExportSearchReportEventProcessor _target;

        /// <summary>
        /// The mock search report export
        /// </summary>
        private Mock<ISearchReportSender> _mockSearchReportSender;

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
            _mockSearchReportSender = new Mock<ISearchReportSender>();
            _target = new ExportSearchReportEventProcessor("LI", _mockSearchReportSender.Object)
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
            _mockSearchReportSender.Verify(x => x.SendTotalSearchReport(It.IsAny<SearchReportRequest>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test method for process to send the total search report.
        /// Expectation: Result should be match with expected result. 
        /// </summary>
        [TestMethod]
        public void ProcessToSendTotalSearchReportTest()
        {
            //Arrange
            _mockSearchReportSender.Setup(x => x.SendTotalSearchReport(It.IsAny<SearchReportRequest>())).Verifiable();

            //Act
            _target.Process(EventSearchReportRequest);

            //Assert
            _mockSearchReportSender.Verify(x => x.SendTotalSearchReport(It.IsAny<SearchReportRequest>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method for process to send frequent search report.
        /// Expectation: Result should be match with expected result. 
        /// </summary>
        [TestMethod]
        public void ProcessToSendFrequentSearchesReportTest()
        {
            //Arrange
            _mockSearchReportSender.Setup(x => x.SendFrequentSearchesReport(It.IsAny<SearchReportRequest>())).Verifiable();

            //Act
            _target.Process(EventSearchReportRequestForFrequentSearch);

            //Assert
            _mockSearchReportSender.Verify(x => x.SendFrequentSearchesReport(It.IsAny<SearchReportRequest>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method for process to sends the total searches per segment report.
        /// Expectation: Result should be match with expected result. 
        /// </summary>
        [TestMethod]
        public void ProcessToSendTotalSearchesPerSegmentReportTest()
        {
            //Arrange
            _mockSearchReportSender.Setup(x => x.SendTotalSearchesPerSegmentReport(It.IsAny<SearchReportRequest>())).Verifiable();

            //Act
            _target.Process(EventSearchesPerSegmentReportRequest);

            //Assert
            _mockSearchReportSender.Verify(x => x.SendTotalSearchesPerSegmentReport(It.IsAny<SearchReportRequest>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method to process for send the search performance report.
        /// Expectation: Result should be match with expected result. 
        /// </summary>
        [TestMethod]
        public void ProcessToSendSearchPerformanceReportTest()
        {
            //Arrange
            _mockSearchReportSender.Setup(x => x.SendSearchPerformanceReport(It.IsAny<SearchReportRequest>())).Verifiable();

            //Act
            _target.Process(EventSearchReportRequestForSearchPerformance);

            //Assert
            _mockSearchReportSender.Verify(x => x.SendSearchPerformanceReport(It.IsAny<SearchReportRequest>()), Times.Once);
        }

        #endregion

        #region TestData

        /// <summary>
        /// Sets the event search report request.
        /// </summary>
        /// <value>
        /// The event search report request.
        /// </value>
        private static ExportSearchReportEvent EventSearchReportRequest
        {
            get
            {
                var exportSearchReportEvent = new ExportSearchReportEvent
                {
                    StartDate = new DateTime(2021, 02, 23),
                    EndDate = new DateTime(2022, 01, 24),
                    ReportPeriod = AppUsageIndex.Week,
                    ReportOption = SearchReportGroup.CurrentPeriod,
                    ReportType = SearchReportType.TotalSearches
                };
                exportSearchReportEvent.CompanyIds.AddRange(new List<int> { 1, 2, 3 });
                return exportSearchReportEvent;
            }
        }

        /// <summary>
        /// Sets the event search report request for frequent search.
        /// </summary>
        /// <value>
        /// The event search report request for frequent search.
        /// </value>
        private static ExportSearchReportEvent EventSearchReportRequestForFrequentSearch
        {
            get
            {
                var exportSearchReportEvent = new ExportSearchReportEvent
                {
                    StartDate = new DateTime(2019, 03, 23),
                    EndDate = new DateTime(2020, 04, 24),
                    DisplayLimit = 20,
                    ReportType = SearchReportType.FrequentSearches
                };
                exportSearchReportEvent.CompanyIds.AddRange(new List<int> { 1, 2, 3 });
                return exportSearchReportEvent;
            }
        }

        /// <summary>
        /// Sets the event search report request for search performance.
        /// </summary>
        /// <value>
        /// The event search report request for search performance.
        /// </value>
        private static ExportSearchReportEvent EventSearchReportRequestForSearchPerformance
        {
            get
            {
                var exportSearchReportEvent = new ExportSearchReportEvent
                {
                    ApplicationId = 1,
                    StartDate = new DateTime(2021, 10, 29),
                    EndDate = new DateTime(2021, 11, 29),
                    ReportPeriod = ReportPeriod.Quarter,
                    ReportOption = SearchReportGroup.CurrentPeriod,
                    IsApplySearchPerformance = true,
                    ReportType = SearchReportType.SearchPerformance
                };
                return exportSearchReportEvent;
            }
        }

        /// <summary>
        /// Gets the event searches per segment report request.
        /// </summary>
        /// <value>
        /// The event searches per segment report request.
        /// </value>
        public static ExportSearchReportEvent EventSearchesPerSegmentReportRequest => new ExportSearchReportEvent
        {
            StartDate = new DateTime(2020, 03, 23),
            EndDate = new DateTime(2020, 04, 24),
            ReportType = SearchReportType.TotalSearchesPerSegment
        };

        #endregion
    }
}
