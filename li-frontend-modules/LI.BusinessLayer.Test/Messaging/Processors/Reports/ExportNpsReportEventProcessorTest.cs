using LI.BusinessLayer.Messaging.Models.Reports;
using LI.BusinessLayer.Messaging.Processors.Reports;
using LI.BusinessLayer.Report.Nps;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.FeedbackCampaign;
using LI.Core.Common.Constants.Report;
using LI.Model.BusinessModel.Reports.Nps;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Globalization;

namespace LI.BusinessLayer.Test.Messaging.Processors.Reports
{
    /// <summary>
    /// Export NPS report event processor test class
    /// </summary>
    [TestClass]
    public class ExportNpsReportEventProcessorTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private ExportNpsReportEventProcessor _target;

        /// <summary>
        /// The mock NPS report sender
        /// </summary>
        private Mock<INpsReportSender> _mockNpsReportSender;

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
            _mockNpsReportSender = new Mock<INpsReportSender>();
            _target = new ExportNpsReportEventProcessor("LI", _mockNpsReportSender.Object)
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
            _mockNpsReportSender.Verify(x => x.SendNpsScoreReport(It.IsAny<NpsReportRequest>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test method for process to send NPS score report.
        /// Expectation: Result should be match with expected result. 
        /// </summary>
        [TestMethod]
        public void ProcessToSendNpsScoreReportTest()
        {
            //Arrange
            _mockNpsReportSender.Setup(x => x.SendNpsScoreReport(It.IsAny<NpsReportRequest>())).Verifiable();

            //Act
            _target.Process(ExportNpsReportRequestForNpsScore);

            //Assert
            _mockNpsReportSender.Verify(x => x.SendNpsScoreReport(It.IsAny<NpsReportRequest>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method for process to send NPS monthly data report.
        /// Expectation: Result should be match with expected result. 
        /// </summary>
        [TestMethod]
        public void ProcessToSendNpsMonthlyDataReportTest()
        {
            //Arrange
            _mockNpsReportSender.Setup(x => x.SendNpsMonthlyDataReport(It.IsAny<NpsReportRequest>())).Verifiable();

            //Act
            _target.Process(ExportNpsReportRequestForNpsMonthlyData);

            //Assert
            _mockNpsReportSender.Verify(x => x.SendNpsMonthlyDataReport(It.IsAny<NpsReportRequest>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method for process to send NPS driver data report.
        /// Expectation: Result should be match with expected result. 
        /// </summary>
        [TestMethod]
        public void ProcessToSendNpsDriverDataReportTest()
        {
            //Arrange
            _mockNpsReportSender.Setup(x => x.SendNpsDriversReport(It.IsAny<NpsReportRequest>())).Verifiable();

            //Act
            _target.Process(ExportNpsReportRequestForNpsDrivers);

            //Assert
            _mockNpsReportSender.Verify(x => x.SendNpsDriversReport(It.IsAny<NpsReportRequest>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method for verifying nps driver null able. 
        /// Expectation: Result should not be null and response as expected.
        ///</summary>
        [TestMethod]
        public void ProcessToSendNpsDriverNullTest()
        {
            //Act
            _target.Process(null);

            //Assert
            _mockNpsReportSender.Verify(x => x.SendNpsDriversReport(It.IsAny<NpsReportRequest>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test method for process to send NPS usage type report.
        /// Expectation: Result should be match with expected result. 
        /// </summary>
        [TestMethod]
        public void ProcessToSendNpsUsageTypeReportTest()
        {
            //Arrange
            _mockNpsReportSender.Setup(x => x.SendNpsUsageTypeReport(It.IsAny<NpsReportRequest>())).Verifiable();

            //Act
            _target.Process(ExportNpsReportRequestForNpsUsageType);

            //Assert
            _mockNpsReportSender.Verify(x => x.SendNpsUsageTypeReport(It.IsAny<NpsReportRequest>()), Times.Once);
		}
			
        /// <summary>
        /// Scenario: Test method for process to send NPS responses data report.
        /// Expectation: Result should be match with expected result. 
        /// </summary>
        [TestMethod]
        public void ProcessToSendNpsResponsesDataReportTest()
        {
            //Arrange
            _mockNpsReportSender.Setup(x => x.SendNpsResponsesReport(It.IsAny<NpsReportRequest>())).Verifiable();

            //Act
            _target.Process(ExportNpsReportRequestForNpsResponses);

            //Assert
            _mockNpsReportSender.Verify(x => x.SendNpsResponsesReport(It.IsAny<NpsReportRequest>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method for verifying nps responses null able. 
        /// Expectation: Result should not be null and response as expected.
        ///</summary>
        [TestMethod]
        public void ProcessToSendNpsResponsesNullTest()
        {
            //Act
            _target.Process(null);

            //Assert
            _mockNpsReportSender.Verify(x => x.SendNpsResponsesReport(It.IsAny<NpsReportRequest>()), Times.Never);
        }

        #endregion

        #region TestData

        /// <summary>
        /// Gets the export NPS report request.
        /// </summary>
        /// <value>
        /// The export NPS report request.
        /// </value>
        private static ExportNpsReportEvent ExportNpsReportRequestForNpsScore
        {
            get
            {
                var exportNpsReportEvent = new ExportNpsReportEvent
                {
                    StartDate = new DateTime(2021, 6, 2, 15, 30, 3),
                    EndDate = new DateTime(2022, 6, 2, 15, 30, 3),
                    ReportPeriod = LI.Core.Solr.Field.AppUsageIndex.Year,
                    UserId = 111,
                    ReportName = NpsReportType.NpsScore
                };
                exportNpsReportEvent.CompanyIds.Add(1);
                return exportNpsReportEvent;
            }
        }

        private static ExportNpsReportEvent ExportNpsReportRequestForNpsMonthlyData
        {
            get
            {
                var exportNpsReportEvent = new ExportNpsReportEvent
                {
                    UserId = 111,
                    ReportYear = 2023,
                    ReportName = NpsReportType.NpsMonthlyData
                };
                exportNpsReportEvent.CompanyIds.Add(1);
                return exportNpsReportEvent;
            }
        }

        /// <summary>
        /// Gets the export NPS report request for NPS drivers.
        /// </summary>
        /// <value>
        /// The export NPS report request for NPS drivers.
        /// </value>
        private static ExportNpsReportEvent ExportNpsReportRequestForNpsDrivers
        {
            get
            {
                var exportNpsReportEvent = new ExportNpsReportEvent
                {
                    StartDate = new DateTime(2021, 6, 2, 15, 30, 3),
                    EndDate = new DateTime(2022, 6, 2, 15, 30, 3),
                    UserId = 111,
                    ReportName = NpsReportType.NpsDrivers,
                    UserType = NpsUserType.Promoter,
                    UsageType = NpsUsageType.Mature
                };
                exportNpsReportEvent.CompanyIds.Add(1);
                return exportNpsReportEvent;
            }
        }

        /// <summary>
        /// Gets the type of the export NPS report request for NPS usage.
        /// </summary>
        /// <value>
        /// The type of the export NPS report request for NPS usage.
        /// </value>
        private static ExportNpsReportEvent ExportNpsReportRequestForNpsUsageType
        {
            get
            {
                var exportNpsReportEvent = new ExportNpsReportEvent
                {
                    UserId = 111,
                    ReportYear = 2023,
                    ReportName = NpsReportType.NpsUsageType
                };
                exportNpsReportEvent.CompanyIds.Add(1);
                return exportNpsReportEvent;
            }
        }

        /// <summary>
        /// Gets the export NPS report request for NPS responses.
        /// </summary>
        /// <value>
        /// The export NPS report request for NPS responses.
        /// </value>
        private static ExportNpsReportEvent ExportNpsReportRequestForNpsResponses
        {
            get
            {
                const string startDate = "01-01-2023";
                const string endDate = "03-03-2023";
                var request = new ExportNpsReportEvent
                {
                    StartDate = Convert.ToDateTime(startDate, CultureInfo.InvariantCulture).Date,
                    EndDate = Convert.ToDateTime(endDate, CultureInfo.InvariantCulture).Date,
                    UserType = NpsUserType.Detractor,
                    UsageType = NpsUsageType.Mature,
                    ReportName = NpsReportType.NpsResponses,
                    StartOffset = 1,
                    PageSize = 20
                };
                request.CompanyIds.Add(1);
                return request;
            }
        }

        #endregion
    }
}
