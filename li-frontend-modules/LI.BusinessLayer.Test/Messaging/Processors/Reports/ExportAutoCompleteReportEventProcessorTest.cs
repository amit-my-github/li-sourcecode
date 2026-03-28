using LI.BusinessLayer.Messaging.Models.Reports;
using LI.BusinessLayer.Messaging.Processors.Reports;
using LI.BusinessLayer.Report.AutoComplete;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.Report;
using LI.Model.BusinessModel.Reports.AutoComplete;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;

namespace LI.BusinessLayer.Test.Messaging.Processors.Reports
{
    /// <summary>
    /// Export automatic complete report event processor test class
    /// </summary>
    [TestClass]
    public class ExportAutoCompleteReportEventProcessorTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private ExportAutoCompleteReportEventProcessor _target;

        /// <summary>
        /// The mock automatic complete report sender
        /// </summary>
        private Mock<IAutoCompleteReportSender> _mockAutoCompleteReportSender;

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
            _mockAutoCompleteReportSender = new Mock<IAutoCompleteReportSender>();
            _target = new ExportAutoCompleteReportEventProcessor("LI", _mockAutoCompleteReportSender.Object)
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
            _mockAutoCompleteReportSender.Verify(x => x.SendTotalClicksReport(It.IsAny<AutoCompleteReportRequest>()), Times.Never);
            _mockAutoCompleteReportSender.Verify(x => x.SendPositionClickedHistogramReport(It.IsAny<AutoCompleteReportRequest>()), Times.Never);
            _mockAutoCompleteReportSender.Verify(x => x.SendUniqueUsersReport(It.IsAny<AutoCompleteReportRequest>()), Times.Never);
            _mockAutoCompleteReportSender.Verify(x => x.SendTotalKeystrokesSavedReport(It.IsAny<AutoCompleteReportRequest>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test method for process to send auto complete total clicks report.
        /// Expectation: Result should be match with expected result. 
        /// </summary>
        [TestMethod]
        public void ProcessToSendTotalClicksReportTest()
        {
            //Arrange
            var request = ExportAutoCompleteReportEvent;
            request.ReportName = AutoCompleteReportType.TotalClicks;
            _mockAutoCompleteReportSender.Setup(x => x.SendTotalClicksReport(It.IsAny<AutoCompleteReportRequest>())).Verifiable();

            //Act
            _target.Process(request);

            //Assert
            _mockAutoCompleteReportSender.Verify(x => x.SendTotalClicksReport(It.IsAny<AutoCompleteReportRequest>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method for process to send auto complete position clicked histogram report.
        /// Expectation: Result should be match with expected result. 
        /// </summary>
        [TestMethod]
        public void ProcessToSendPositionClickedHistogramReportTest()
        {
            //Arrange
            var request = ExportAutoCompleteReportEvent;
            request.ReportName = AutoCompleteReportType.PositionClickedHistogram;
            _mockAutoCompleteReportSender.Setup(x => x.SendPositionClickedHistogramReport(It.IsAny<AutoCompleteReportRequest>())).Verifiable();

            //Act
            _target.Process(request);

            //Assert
            _mockAutoCompleteReportSender.Verify(x => x.SendPositionClickedHistogramReport(It.IsAny<AutoCompleteReportRequest>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method for process to send auto complete unique users report.
        /// Expectation: Result should be match with expected result. 
        /// </summary>
        [TestMethod]
        public void ProcessToSendUniqueUsersReportTest()
        {
            //Arrange
            var request = ExportAutoCompleteReportEvent;
            request.ReportName = AutoCompleteReportType.UniqueUsers;
            _mockAutoCompleteReportSender.Setup(x => x.SendUniqueUsersReport(It.IsAny<AutoCompleteReportRequest>())).Verifiable();

            //Act
            _target.Process(request);

            //Assert
            _mockAutoCompleteReportSender.Verify(x => x.SendUniqueUsersReport(It.IsAny<AutoCompleteReportRequest>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method for process to send auto complete total keystrokes saved report.
        /// Expectation: Result should be match with expected result. 
        /// </summary>
        [TestMethod]
        public void ProcessToSendTotalKeystrokesSavedReportTest()
        {
            //Arrange
            var request = ExportAutoCompleteReportEvent;
            request.ReportName = AutoCompleteReportType.TotalKeystrokesSaved;
            _mockAutoCompleteReportSender.Setup(x => x.SendTotalKeystrokesSavedReport(It.IsAny<AutoCompleteReportRequest>())).Verifiable();

            //Act
            _target.Process(request);

            //Assert
            _mockAutoCompleteReportSender.Verify(x => x.SendTotalKeystrokesSavedReport(It.IsAny<AutoCompleteReportRequest>()), Times.Once);
        }

        #endregion

        #region TestData

        /// <summary>
        /// Gets the export automatic complete report event.
        /// </summary>
        /// <value>
        /// The export automatic complete report event.
        /// </value>
        private static ExportAutoCompleteReportEvent ExportAutoCompleteReportEvent
        {
            get
            {
                var exportAutoCompleteReportEvent = new ExportAutoCompleteReportEvent
                {
                    StartDate = new DateTime(2021, 6, 2, 15, 30, 3),
                    EndDate = new DateTime(2022, 6, 2, 15, 30, 3),
                    ReportPeriod = LI.Core.Solr.Field.AppUsageIndex.Year,
                    UserId = 111
                };
                exportAutoCompleteReportEvent.CompanyIds.Add(1);
                return exportAutoCompleteReportEvent;
            }
        }

        #endregion
    }
}
