using LI.BusinessLayer.Messaging.Core;
using LI.BusinessLayer.Messaging.EventHandlers;
using LI.BusinessLayer.Messaging.Models;
using LI.BusinessLayer.Messaging.Models.Reports;
using LI.BusinessLayer.Report;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.Report;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Report;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;

namespace LI.BusinessLayer.Test.Report
{
    /// <summary>
    /// Scheduled report sender test class
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class ScheduledReportSenderTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private ScheduledReportSender _target;

        /// <summary>
        /// The mock export report event handler
        /// </summary>
        private Mock<IEventHandler> _mockExportReportEventHandler;

        /// <summary>
        /// The mock scheduled report repository
        /// </summary>
        private Mock<IScheduledReportRepository> _mockScheduledReportRepository;

        #endregion

        #region Additional test attributes

        /// <summary>
        /// Use TestInitialize to run code before running each test
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            _mockExportReportEventHandler = new Mock<IEventHandler>();
            _mockScheduledReportRepository = new Mock<IScheduledReportRepository>();
            _target = new ScheduledReportSender("LI", _mockExportReportEventHandler.Object, _mockScheduledReportRepository.Object)
            {
                UiCultureCode = CultureCode.DutchNetherlands
            };
            InitializeTest();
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
        /// Scenario: Test method to send scheduled reports with schedule type monthly.
        /// Expectation: Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void SendScheduledReportsWithScheduleTypeMonthlyTest()
        {
            //Arrange
            _mockScheduledReportRepository.Setup(x => x.GetReportExportSchedules(It.IsAny<string>(), It.IsAny<DateTime>(), It.IsAny<bool>())).Returns(ReportExportMonthlySchedules);
            _mockExportReportEventHandler.Setup(x => x.Handle(It.IsAny<ExportReportRequest>())).Verifiable();
            _mockScheduledReportRepository.Setup(x => x.UpdateLastExecutedOn(It.IsAny<long>(), It.IsAny<DateTime>())).Verifiable();

            //Act
            var actual = _target.SendScheduledReports(ReportScheduleType.Monthly, null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual);
            _mockScheduledReportRepository.Verify(x => x.GetReportExportSchedules(It.IsAny<string>(), It.IsAny<DateTime>(), It.IsAny<bool>()), Times.Once);
            _mockExportReportEventHandler.Verify(x => x.Handle(It.IsAny<ExportReportRequest>()), Times.Once);
            _mockScheduledReportRepository.Verify(x => x.UpdateLastExecutedOn(It.IsAny<long>(), It.IsAny<DateTime>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method to send scheduled reports with schedule type weekly.
        /// Expectation: Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void SendScheduledReportsWithScheduleTypeWeeklyTest()
        {
            //Arrange
            _mockScheduledReportRepository.Setup(x => x.GetReportExportSchedules(It.IsAny<string>(), It.IsAny<DateTime>(), It.IsAny<bool>())).Returns(ReportExportWeeklySchedules);
            _mockExportReportEventHandler.Setup(x => x.Handle(It.IsAny<ExportReportRequest>())).Verifiable();
            _mockScheduledReportRepository.Setup(x => x.UpdateLastExecutedOn(It.IsAny<long>(), It.IsAny<DateTime>())).Verifiable();

            //Act
            var actual = _target.SendScheduledReports(ReportScheduleType.Weekly, "23-05-2023");

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual);
            _mockScheduledReportRepository.Verify(x => x.GetReportExportSchedules(It.IsAny<string>(), It.IsAny<DateTime>(), It.IsAny<bool>()), Times.Once);
            _mockExportReportEventHandler.Verify(x => x.Handle(It.IsAny<ExportReportRequest>()), Times.Exactly(2));
            _mockScheduledReportRepository.Verify(x => x.UpdateLastExecutedOn(It.IsAny<long>(), It.IsAny<DateTime>()), Times.Exactly(2));
        }

        /// <summary>
        /// Scenario: Test method to send scheduled reports when no schedule found.
        /// Expectation: Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void SendScheduledReportsWhenNoScheduleFoundTest()
        {
            //Arrange
            _mockScheduledReportRepository.Setup(x => x.GetReportExportSchedules(It.IsAny<string>(), It.IsAny<DateTime>(), It.IsAny<bool>())).Returns(new List<ReportExportScheduleDto>());

            //Act
            var actual = _target.SendScheduledReports(ReportScheduleType.Monthly, null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual);
            _mockScheduledReportRepository.Verify(x => x.GetReportExportSchedules(It.IsAny<string>(), It.IsAny<DateTime>(), It.IsAny<bool>()), Times.Once);
            _mockExportReportEventHandler.Verify(x => x.Handle(It.IsAny<ExportReportRequest>()), Times.Never);
            _mockScheduledReportRepository.Verify(x => x.UpdateLastExecutedOn(It.IsAny<long>(), It.IsAny<DateTime>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test method to send scheduled reports when exception is thrown.
        /// Expectation: Result should be same as expected.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2201:DoNotRaiseReservedExceptionTypes")]
        [TestMethod]
        public void SendScheduledReportsWhenExceptionThrownTest()
        {
            //Arrange
            _mockScheduledReportRepository.Setup(x => x.GetReportExportSchedules(It.IsAny<string>(), It.IsAny<DateTime>(), It.IsAny<bool>())).Returns(ReportExportMonthlySchedules);
            _mockExportReportEventHandler.Setup(x => x.Handle(It.IsAny<ExportReportRequest>())).Throws(new Exception());

            //Act
            var actual = _target.SendScheduledReports(ReportScheduleType.Monthly, null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Failure, actual);
            _mockScheduledReportRepository.Verify(x => x.GetReportExportSchedules(It.IsAny<string>(), It.IsAny<DateTime>(), It.IsAny<bool>()), Times.Once);
            _mockExportReportEventHandler.Verify(x => x.Handle(It.IsAny<ExportReportRequest>()), Times.Once);
            _mockScheduledReportRepository.Verify(x => x.UpdateLastExecutedOn(It.IsAny<long>(), It.IsAny<DateTime>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test method to send scheduled reports with invalid trigger date.
        /// Expectation: Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void SendScheduledReportsWithInvalidTriggerDateTest()
        {
            //Act
            var actual = _target.SendScheduledReports(ReportScheduleType.Weekly, "23-5-2023");

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.InvalidDate, actual);
            _mockScheduledReportRepository.Verify(x => x.GetReportExportSchedules(It.IsAny<string>(), It.IsAny<DateTime>(), It.IsAny<bool>()), Times.Never);
            _mockExportReportEventHandler.Verify(x => x.Handle(It.IsAny<ExportReportRequest>()), Times.Never);
            _mockScheduledReportRepository.Verify(x => x.UpdateLastExecutedOn(It.IsAny<long>(), It.IsAny<DateTime>()), Times.Never);
        }

        #endregion

        #region TestData

        /// <summary>
        /// Gets the report export monthly schedules.
        /// </summary>
        /// <value>
        /// The report export monthly schedules.
        /// </value>
        private static ICollection<ReportExportScheduleDto> ReportExportMonthlySchedules => new List<ReportExportScheduleDto>
        {
            new ReportExportScheduleDto 
            {
                Id = 1,
                UserId = 1,
                ReportCode = ExportReportName.SearchReport,
                Email = "user1@test.comx;user2@test.comx",
                Criteria = GetTotalSearchesReportCriteria(),
                ScheduleType = ReportScheduleType.Monthly,
                LastExecutedOn = null,
                Name = "search-report-monthly-schedule"
            },
        };

        /// <summary>
        /// Gets the report export weekly schedules.
        /// </summary>
        /// <value>
        /// The report export weekly schedules.
        /// </value>
        private static ICollection<ReportExportScheduleDto> ReportExportWeeklySchedules => new List<ReportExportScheduleDto>
        {
            new ReportExportScheduleDto
            {
                Id = 1,
                UserId = 1,
                ReportCode = ExportReportName.SearchReport,
                Email = "user1@test.comx;user2@test.comx",
                Criteria = GetTotalSearchesReportCriteria(),
                ScheduleType = ReportScheduleType.Weekly,
                LastExecutedOn = null,
                Name = "search-report-weekly-schedule1"
            },
            new ReportExportScheduleDto
            {
                Id = 2,
                UserId = 2,
                ReportCode = ExportReportName.SearchReport,
                Email = "user1@test.comx;user2@test.comx",
                Criteria = GetTotalSearchesReportCriteriaForPreviousPeriod(),
                ScheduleType = ReportScheduleType.Weekly,
                LastExecutedOn = null,
                Name = "search-report-weekly-schedule2"
            }
        };

        /// <summary>
        /// Gets the total searches report criteria.
        /// </summary>
        /// <returns>
        /// Returns total searches report criteria
        /// </returns>
        private static string GetTotalSearchesReportCriteria()
        {
            var data = new ExportSearchReportEvent
            {
                ReportType = SearchReportType.TotalSearches,
                ApplicationId = 0,
                SubSiteId = 1,
                DisplayLimit = 50,
                ReportPeriod = ReportPeriod.Week,
                ReportOption = SearchReportGroup.CurrentPeriod,
                IsApplySearchPerformance = true,
                IsApplyUniqueUser = false,
                UserId = 1
            };
            data.CompanyIds.Add(2);
            var message = new Message<ExportSearchReportEvent>
            {
                Id = Guid.NewGuid().ToString(),
                SubSiteCode = SubSiteCode.LegalIntelligence,
                UiCultureCode = CultureCode.DutchNetherlands,
                Data = data,
                Name = ExportReportName.SearchReport
            };
            return JsonConvert.SerializeObject(message);
        }

        /// <summary>
        /// Gets the total searches report criteria for previous period.
        /// </summary>
        /// <returns>
        /// Returns total searches report criteria for previous period
        /// </returns>
        private static string GetTotalSearchesReportCriteriaForPreviousPeriod()
        {
            var data = new ExportSearchReportEvent
            {
                ReportType = SearchReportType.TotalSearches,
                ApplicationId = 0,
                SubSiteId = 1,
                DisplayLimit = 50,
                ReportPeriod = ReportPeriod.Week,
                ReportOption = SearchReportGroup.PreviousYear,
                IsApplySearchPerformance = true,
                IsApplyUniqueUser = false,
                UserId = 1
            };
            data.CompanyIds.Add(2);
            var message = new Message<ExportSearchReportEvent>
            {
                Id = Guid.NewGuid().ToString(),
                SubSiteCode = SubSiteCode.LegalIntelligence,
                UiCultureCode = CultureCode.DutchNetherlands,
                Data = data,
                Name = ExportReportName.SearchReport
            };
            return JsonConvert.SerializeObject(message);
        }

        #endregion
    }
}
