using LI.BusinessLayer.Logging;
using LI.BusinessLayer.Report;
using LI.BusinessLayer.SubSite;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.Report;
using LI.Data.Entity;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Application;
using LI.Data.Repository.Company;
using LI.Data.Repository.Publisher;
using LI.Data.Repository.Report;
using LI.Model.BusinessModel.Logging;
using LI.Model.BusinessModel.Reports;
using LI.Model.BusinessModel.Reports.Nps;
using LI.Model.BusinessModel.Reports.Search;
using LI.Model.BusinessModel.Reports.Users;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;

namespace LI.BusinessLayer.Test.Report
{
    /// <summary>
    /// Report export schedule manager test class
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class ReportExportScheduleManagerTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IReportExportScheduleManager _target;

        /// <summary>
        /// The mock scheduled report repository
        /// </summary>
        private Mock<IScheduledReportRepository> _mockScheduledReportRepository;

        /// <summary>
        /// The mock application repository
        /// </summary>
        private Mock<IApplicationRepository> _mockApplicationRepository;

        /// <summary>
        /// The mock sub site information
        /// </summary>
        private Mock<ISubSiteInformation> _mockSubSiteInformation;

        /// <summary>
        /// The mock company repository
        /// </summary>
        private Mock<ICompanyRepository> _mockCompanyRepository;

        /// <summary>
        /// The mock logger
        /// </summary>
        private Mock<ILogger> _mockLogger;

        /// <summary>
        /// The mock customer segment repository
        /// </summary>
        private Mock<ICustomerSegmentRepository> _mockCustomerSegmentRepository;

        /// <summary>
        /// The mock customer segment unit repository
        /// </summary>
        private Mock<ICustomerSegmentUnitRepository> _mockCustomerSegmentUnitRepository;

        /// <summary>
        /// The mock report unit of work
        /// </summary>
        private Data.Repository.Report.IReportUnitOfWork _reportUnitOfWork;

        /// <summary>
        /// The mock publication titles repository
        /// </summary>
        private Mock<IPublicationTitlesRepository> _mockPublicationTitlesRepository;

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
            _mockApplicationRepository = new Mock<IApplicationRepository>();
            _mockCompanyRepository = new Mock<ICompanyRepository>();
            _mockSubSiteInformation = new Mock<ISubSiteInformation>();
            _mockScheduledReportRepository = new Mock<IScheduledReportRepository>();
            _mockLogger = new Mock<ILogger>();
            _mockCustomerSegmentRepository = new Mock<ICustomerSegmentRepository>();
            _mockCustomerSegmentUnitRepository = new Mock<ICustomerSegmentUnitRepository>();
            _mockPublicationTitlesRepository = new Mock<IPublicationTitlesRepository>();
            _reportUnitOfWork = new Data.Repository.Report.ReportUnitOfWork(_mockApplicationRepository.Object, null, null, _mockCustomerSegmentRepository.Object, _mockCompanyRepository.Object, _mockCustomerSegmentUnitRepository.Object, _mockPublicationTitlesRepository.Object, null);
            _target = new ReportExportScheduleManager("LI", _mockScheduledReportRepository.Object, _mockSubSiteInformation.Object, _reportUnitOfWork, _mockLogger.Object)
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
        /// Scenario: Test method to get all scheduled export report.
        /// Expectation: Result should not be null and should return data
        /// </summary>
        [TestMethod]
        public void GetReportExportSchedulesTest()
        {
            //Arrange
            _mockScheduledReportRepository.Setup(x => x.GetExportSchedules(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<string>())).Returns(ReportScheduleExportData());
            _mockApplicationRepository.Setup(x => x.GetApplicationTypeById(It.IsAny<int>())).Returns("WEB");
            _mockSubSiteInformation.Setup(x => x.GetSiteById(It.IsAny<int>())).Returns(new SiteInformationDTO { Name = "Legal Intelligence" });
            _mockCompanyRepository.Setup(x => x.GetCompaniesById(It.IsAny<ICollection<int>>())).Returns(new List<string> { "Test" });

            //Act
            var actual = _target.GetExportSchedules<SearchReportResponse>(1, SearchReportType.TotalSearches, UserRole.LegalIntelligenceAdministrator);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.Count);
            var response = actual.ElementAt(0);
            Assert.IsNotNull(response);
            Assert.AreEqual("Test", response.Name);
            Assert.AreEqual("Test@gmail.comx", response.Email);
        }

        /// <summary>
        /// Scenario: Test method to get all scheduled export report.
        /// Expectation: Result should not be null and should return data
        /// </summary>
        [TestMethod]
        public void GetReportExportSchedulesForMonthReportPeriodTest()
        {
            //Arrange
            _mockScheduledReportRepository.Setup(x => x.GetExportSchedules(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<string>())).Returns(ReportScheduleExportDataForMonthlyReportPeriod());
            _mockApplicationRepository.Setup(x => x.GetApplicationTypeById(It.IsAny<int>())).Returns("WEB");
            _mockSubSiteInformation.Setup(x => x.GetSiteById(It.IsAny<int>())).Returns(new SiteInformationDTO { Name = "Legal Intelligence" });
            _mockCompanyRepository.Setup(x => x.GetCompaniesById(It.IsAny<ICollection<int>>())).Returns(new List<string> { "Test" });

            //Act
            var actual = _target.GetExportSchedules<SearchReportRequest>(1, "TotalSearches", UserRole.LegalIntelligenceAdministrator);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.Count);
        }

        /// <summary>
        /// Scenario: Test method to get all scheduled export report.
        /// Expectation: Result should not be null and should return data
        /// </summary>
        [TestMethod]
        public void GetReportExportSchedulesForQuarterReportPeriodTest()
        {
            //Arrange
            _mockScheduledReportRepository.Setup(x => x.GetExportSchedules(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<string>())).Returns(ReportScheduleExportDataForQuarterReportPeriod());
            _mockApplicationRepository.Setup(x => x.GetApplicationTypeById(It.IsAny<int>())).Returns("WEB");
            _mockSubSiteInformation.Setup(x => x.GetSiteById(It.IsAny<int>())).Returns(new SiteInformationDTO { Name = "Legal Intelligence" });
            _mockCompanyRepository.Setup(x => x.GetCompaniesById(It.IsAny<ICollection<int>>())).Returns(new List<string> { "Test" });

            //Act
            var actual = _target.GetExportSchedules<SearchReportRequest>(1, "TotalSearches", UserRole.LegalIntelligenceAdministrator);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.Count);
        }

        /// <summary>
        /// Scenario: Test method to get all scheduled export report.
        /// Expectation: Result should not be null and should return data
        /// </summary>
        [TestMethod]
        public void GetReportExportSchedulesForYearReportPeriodTest()
        {
            //Arrange
            _mockScheduledReportRepository.Setup(x => x.GetExportSchedules(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<string>())).Returns(ReportScheduleExportDataForYearlyReportPeriod());
            _mockApplicationRepository.Setup(x => x.GetApplicationTypeById(It.IsAny<int>())).Returns("WEB");
            _mockSubSiteInformation.Setup(x => x.GetSiteById(It.IsAny<int>())).Returns(new SiteInformationDTO { Name = "Legal Intelligence" });
            _mockCompanyRepository.Setup(x => x.GetCompaniesById(It.IsAny<ICollection<int>>())).Returns(new List<string> { "Test" });

            //Act
            var actual = _target.GetExportSchedules<SearchReportRequest>(1, "TotalSearches", UserRole.LegalIntelligenceAdministrator);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.Count);
        }

        /// <summary>
        /// Scenario: Test method to get all scheduled export report returns null data.
        /// Expectation: Result should be null
        /// </summary>
        [TestMethod]
        public void GetReportExportSchedulesNullDataTest()
        {
            //Arrange
            _mockScheduledReportRepository.Setup(x => x.GetExportSchedules(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<string>())).Returns(new List<ReportExportScheduleDto>());
            _mockApplicationRepository.Setup(x => x.GetApplicationTypeById(It.IsAny<int>())).Verifiable();
            _mockSubSiteInformation.Setup(x => x.GetSiteById(It.IsAny<int>())).Verifiable();
            _mockCompanyRepository.Setup(x => x.GetCompaniesById(It.IsAny<ICollection<int>>())).Verifiable();

            //Act
            var actual = _target.GetExportSchedules<SearchReportResponse>(1, SearchReportType.TotalSearches, UserRole.LegalIntelligenceAdministrator);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Count);
            _mockApplicationRepository.Verify(x => x.GetApplicationTypeById(It.IsAny<int>()), Times.Never);
            _mockSubSiteInformation.Verify(x => x.GetSiteById(It.IsAny<int>()), Times.Never);
            _mockCompanyRepository.Verify(x => x.GetCompaniesById(It.IsAny<ICollection<int>>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test method to get all scheduled export report with 0 id.
        /// Expectation: Result should be null.
        /// </summary>
        [TestMethod]
        public void GetReportExportSchedulesNullIdTest()
        {
            //Arrange
            _mockScheduledReportRepository.Setup(x => x.GetExportSchedules(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<string>())).Verifiable();
            _mockApplicationRepository.Setup(x => x.GetApplicationTypeById(It.IsAny<int>())).Verifiable();
            _mockSubSiteInformation.Setup(x => x.GetSiteById(It.IsAny<int>())).Verifiable();
            _mockCompanyRepository.Setup(x => x.GetCompaniesById(It.IsAny<ICollection<int>>())).Verifiable();

            //Act
            var actual = _target.GetExportSchedules<SearchReportResponse>(0, null, UserRole.LegalIntelligenceAdministrator);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Count);
            _mockScheduledReportRepository.Verify(x => x.GetExportSchedules(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<string>()), Times.Never);
            _mockApplicationRepository.Verify(x => x.GetApplicationTypeById(It.IsAny<int>()), Times.Never);
            _mockSubSiteInformation.Verify(x => x.GetSiteById(It.IsAny<int>()), Times.Never);
            _mockCompanyRepository.Verify(x => x.GetCompaniesById(It.IsAny<ICollection<int>>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test method to get all scheduled export report.
        /// Expectation: Result should not be null and should return data
        /// </summary>
        [TestMethod]
        public void GetReportExportSchedulesForSourceUsageReportTest()
        {
            //Arrange
            _mockScheduledReportRepository.Setup(x => x.GetExportSchedules(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<string>())).Returns(ReportScheduleExportDataForSourceUsageReport());
            _mockApplicationRepository.Setup(x => x.GetApplicationTypeById(It.IsAny<int>())).Returns("WEB");
            _mockSubSiteInformation.Setup(x => x.GetSiteById(It.IsAny<int>())).Returns(new SiteInformationDTO { Name = "Legal Intelligence" });
            _mockCompanyRepository.Setup(x => x.GetCompaniesById(It.IsAny<ICollection<int>>())).Returns(new List<string> { "Test" });
            _mockCustomerSegmentRepository.Setup(x => x.GetCustomerSegmentNames(It.IsAny<ICollection<long>>())).Returns(new List<string> { "Legal" });
            _mockCustomerSegmentUnitRepository.Setup(x => x.GetCustomerSegmentUnitNames(It.IsAny<ICollection<long>>())).Returns(new List<string> { "Academic" });

            //Act
            var actual = _target.GetExportSchedules<Model.BusinessModel.Reports.SourceUsage.SourceUsageReportResponse>(1, SourceUsageReportType.TotalUsage, UserRole.LegalIntelligenceAdministrator);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.Count);
            var response = actual.ElementAt(0);
            Assert.IsNotNull(response);
            Assert.AreEqual("Test", response.Name);
            Assert.AreEqual("Test@gmail.comx", response.Email);
        }

        /// <summary>
        /// Scenario: Test method to get all scheduled export report returns null data.
        /// Expectation: Result should be null
        /// </summary>
        [TestMethod]
        public void GetReportExportSchedulesForSourceUsageReportNullDataTest()
        {
            //Arrange
            _mockScheduledReportRepository.Setup(x => x.GetExportSchedules(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<string>())).Returns(new List<ReportExportScheduleDto>());
            _mockApplicationRepository.Setup(x => x.GetApplicationTypeById(It.IsAny<int>())).Verifiable();
            _mockSubSiteInformation.Setup(x => x.GetSiteById(It.IsAny<int>())).Verifiable();
            _mockCompanyRepository.Setup(x => x.GetCompaniesById(It.IsAny<ICollection<int>>())).Verifiable();

            //Act
            var actual = _target.GetExportSchedules<Model.BusinessModel.Reports.SourceUsage.SourceUsageReportResponse>(1, SourceUsageReportType.TotalUsage, UserRole.LegalIntelligenceAdministrator);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Count);
            _mockApplicationRepository.Verify(x => x.GetApplicationTypeById(It.IsAny<int>()), Times.Never);
            _mockSubSiteInformation.Verify(x => x.GetSiteById(It.IsAny<int>()), Times.Never);
            _mockCompanyRepository.Verify(x => x.GetCompaniesById(It.IsAny<ICollection<int>>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test method to get scheduled report details by id.
        /// Expectation: Result should not be null
        /// </summary>
        [TestMethod]
        public void GetScheduleReportDetailsByIdTest()
        {
            //Arrange
            _mockScheduledReportRepository.Setup(x => x.GetReportScheduleDetailsById(It.IsAny<long>(), It.IsAny<int>())).Returns(ReportExportSchedule);

            //Act
            var actual = _target.GetReportScheduleDetailsById(1, 2);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.Id);
            Assert.AreEqual("Test", actual.Name);
        }

        /// <summary>
        /// Scenario: Test method to get scheduled report details with null id.
        /// Expectation: Result should be null
        /// </summary>
        [TestMethod]
        public void GetScheduleReportDetailsNullIdTest()
        {
            //Arrange
            _mockScheduledReportRepository.Setup(x => x.GetReportScheduleDetailsById(It.IsAny<long>(), It.IsAny<int>())).Verifiable();

            //Act
            var actual = _target.GetReportScheduleDetailsById(0, 1);

            //Assert
            Assert.IsNotNull(actual);
            _mockScheduledReportRepository.Verify(x => x.GetReportScheduleDetailsById(It.IsAny<long>(), It.IsAny<int>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test method to update scheduled report.
        /// Expectation: Should update data
        /// </summary>
        [TestMethod]
        public void UpdateReportExportScheduleTest()
        {
            //Arrange
            _mockLogger.Setup(x => x.LogApplicationUsage(It.IsAny<AppUsageLogRequest>())).Verifiable();
            _mockScheduledReportRepository.Setup(x => x.IsActiveSchedule(It.IsAny<long>(), It.IsAny<int>())).Returns(true).Verifiable();
            _mockScheduledReportRepository.Setup(x => x.UpdateReportExportSchedule(It.IsAny<ReportExportSchedule>())).Verifiable();

            //Act
            _target.UpdateReportExportSchedule(ReportExportScheduleDetails);

            //Assert
            _mockScheduledReportRepository.Verify(x => x.IsActiveSchedule(It.IsAny<long>(), It.IsAny<int>()), Times.Once);
            _mockScheduledReportRepository.Verify(x => x.UpdateReportExportSchedule(It.IsAny<ReportExportSchedule>()), Times.Once);
            _mockLogger.Verify(x => x.LogApplicationUsage(It.IsAny<AppUsageLogRequest>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method to update scheduled report.
        /// Expectation: Result should be same as expected
        /// </summary>
        [TestMethod]
        public void UpdateReportExportScheduleNullTest()
        {
            //Arrange
            _mockScheduledReportRepository.Setup(x => x.UpdateReportExportSchedule(It.IsAny<ReportExportSchedule>())).Verifiable();

            //Act
            _target.UpdateReportExportSchedule(null);

            //Assert
            _mockScheduledReportRepository.Verify(x => x.UpdateReportExportSchedule(It.IsAny<ReportExportSchedule>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test method to delete scheduled report.
        /// Expectation: Should delete data
        /// </summary>
        [TestMethod]
        public void DeleteReportExportScheduleTest()
        {
            //Arrange
            var request = new ReportExportScheduleDetails
            {
                Id = 1,
                UserId = 2
            };
            _mockScheduledReportRepository.Setup(x => x.DeleteReportExportSchedule(It.IsAny<long>(), It.IsAny<int>(), It.IsAny<string>())).Verifiable();

            //Act
            _target.DeleteReportExportSchedule(request);

            //Assert
            _mockScheduledReportRepository.Verify(x => x.DeleteReportExportSchedule(It.IsAny<long>(), It.IsAny<int>(), It.IsAny<string>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method to delete scheduled report.
        /// Expectation: Result should be same as expected
        /// </summary>
        [TestMethod]
        public void DeleteReportExportScheduleNullTest()
        {
            //Arrange
            var request = new ReportExportScheduleDetails
            {
                Id = 0,
                UserId = 2
            };
            _mockScheduledReportRepository.Setup(x => x.DeleteReportExportSchedule(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>())).Verifiable();

            //Act
            _target.DeleteReportExportSchedule(request);

            //Assert
            _mockScheduledReportRepository.Verify(x => x.DeleteReportExportSchedule(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test method to change status of scheduled report.
        /// Expectation: Result should be same as expected
        /// </summary>
        [TestMethod]
        public void ChangeStatusTest()
        {
            //Arrange
            _mockScheduledReportRepository.Setup(x => x.GetReportScheduleDetailsById(It.IsAny<long>(), It.IsAny<int>())).Returns(ReportExportSchedule);
            _mockLogger.Setup(x => x.LogApplicationUsage(It.IsAny<AppUsageLogRequest>())).Verifiable();
            _mockScheduledReportRepository.Setup(x => x.ChangeStatus(It.IsAny<long>(), It.IsAny<bool>(), It.IsAny<int>())).Verifiable();

            //Act
            _target.ChangeStatus(ReportExportScheduleDetails);

            //Assert
            _mockScheduledReportRepository.Verify(x => x.ChangeStatus(It.IsAny<long>(), It.IsAny<bool>(), It.IsAny<int>()), Times.Once);
            _mockLogger.Verify(x => x.LogApplicationUsage(It.IsAny<AppUsageLogRequest>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method to change status of scheduled report.
        /// Expectation: Result should be same as expected
        /// </summary>
        [TestMethod]
        public void ChangeStatusFalseTest()
        {
            //Arrange
            _mockScheduledReportRepository.Setup(x => x.GetReportScheduleDetailsById(It.IsAny<long>(), It.IsAny<int>())).Returns(ReportExportSchedule);
            _mockLogger.Setup(x => x.LogApplicationUsage(It.IsAny<AppUsageLogRequest>())).Verifiable();
            _mockScheduledReportRepository.Setup(x => x.ChangeStatus(It.IsAny<long>(), It.IsAny<bool>(), It.IsAny<int>())).Verifiable();

            //Act
            _target.ChangeStatus(ReportExportScheduleDetailsForFalseTest);

            //Assert
            _mockScheduledReportRepository.Verify(x => x.ChangeStatus(It.IsAny<long>(), It.IsAny<bool>(), It.IsAny<int>()), Times.Once);
            _mockLogger.Verify(x => x.LogApplicationUsage(It.IsAny<AppUsageLogRequest>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method to save scheduled report data. 
        /// Expectation: Result should not be null and response as expected.
        ///</summary>
        [TestMethod]
        public void SaveExportScheduleTest()
        {
            //Arrange
            _mockScheduledReportRepository.Setup(x => x.SaveExportSchedule(It.IsAny<ReportExportSchedule>())).Returns(1).Verifiable();

            //Act
            var actual = _target.SaveExportSchedule(ReportExportScheduleDetailsForSearchReport());

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual);
            _mockScheduledReportRepository.Verify(x => x.SaveExportSchedule(It.IsAny<ReportExportSchedule>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method to save scheduled report data. 
        /// Expectation: Result should be null and response as expected.
        ///</summary>
        [TestMethod]
        public void SaveExportScheduleNullTest()
        {
            //Arrange
            _mockScheduledReportRepository.Setup(x => x.SaveExportSchedule(It.IsAny<ReportExportSchedule>())).Verifiable();

            //Act
            var actual = _target.SaveExportSchedule<SearchReportRequest>(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual);
            _mockScheduledReportRepository.Verify(x => x.SaveExportSchedule(It.IsAny<ReportExportSchedule>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test method to save scheduled report data for source usage report. 
        /// Expectation: Result should not be null and response as expected.
        ///</summary>
        [TestMethod]
        public void SaveExportScheduleForSourceUsageReportTest()
        {
            //Arrange
            _mockScheduledReportRepository.Setup(x => x.SaveExportSchedule(It.IsAny<ReportExportSchedule>())).Returns(1).Verifiable();

            //Act
            var actual = _target.SaveExportSchedule(ReportExportScheduleDetailsForSourceUsageReport());

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual);
            _mockScheduledReportRepository.Verify(x => x.SaveExportSchedule(It.IsAny<ReportExportSchedule>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method to get report export schedule for source usage unique users report.
        /// Expectation: Result should not be null and should return data
        /// </summary>
        [TestMethod]
        public void GetReportExportSchedulesForSourceUsageUniqueUsersReportTest()
        {
            //Arrange
            _mockScheduledReportRepository.Setup(x => x.GetExportSchedules(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<string>())).Returns(ReportScheduleExportDataForSourceUsageUniqueUsersReport());
            _mockApplicationRepository.Setup(x => x.GetApplicationTypeById(It.IsAny<int>())).Returns("WEB");
            _mockSubSiteInformation.Setup(x => x.GetSiteById(It.IsAny<int>())).Returns(new SiteInformationDTO { Name = "Legal Intelligence" });
            _mockCompanyRepository.Setup(x => x.GetCompaniesById(It.IsAny<ICollection<int>>())).Returns(new List<string> { "Test" });
            _mockCustomerSegmentRepository.Setup(x => x.GetCustomerSegmentNames(It.IsAny<ICollection<long>>())).Returns(new List<string> { "Legal" });
            _mockCustomerSegmentUnitRepository.Setup(x => x.GetCustomerSegmentUnitNames(It.IsAny<ICollection<long>>())).Returns(new List<string> { "Academic" });

            //Act
            var actual = _target.GetExportSchedules<Model.BusinessModel.Reports.SourceUsage.SourceUsageReportResponse>(1, SourceUsageReportType.SourceUsageUniqueUsers, UserRole.LegalIntelligenceAdministrator);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.Count);
            var response = actual.ElementAt(0);
            Assert.IsNotNull(response);
            Assert.AreEqual("TestUU", response.Name);
            Assert.AreEqual("Test@gmail.comx", response.Email);
        }

        /// <summary>
        /// Scenario: Test method to save scheduled report data for source usage unique users report. 
        /// Expectation: Result should not be null and response as expected.
        ///</summary>
        [TestMethod]
        public void SaveExportScheduleForSourceUsageUniqueUsersReportTest()
        {
            //Arrange
            _mockScheduledReportRepository.Setup(x => x.SaveExportSchedule(It.IsAny<ReportExportSchedule>())).Returns(1).Verifiable();

            //Act
            var actual = _target.SaveExportSchedule(ReportExportScheduleDetailsForSourceUsageUniqueUsersReport());

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual);
            _mockScheduledReportRepository.Verify(x => x.SaveExportSchedule(It.IsAny<ReportExportSchedule>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method to get report export schedule for product overview report.
        /// Expectation: Result should not be null and should return data
        /// </summary>
        [TestMethod]
        public void GetReportExportSchedulesForProductOverviewReportTest()
        {
            //Arrange
            _mockScheduledReportRepository.Setup(x => x.GetExportSchedules(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<string>())).Returns(ReportScheduleExportDataForProductOverviewReport());
            _mockSubSiteInformation.Setup(x => x.GetSiteById(It.IsAny<int>())).Returns(new SiteInformationDTO { Name = "Legal Intelligence" });
            _mockCompanyRepository.Setup(x => x.GetCompanyNameById(It.IsAny<int>())).Returns("Test");

            //Act
            var actual = _target.GetExportSchedules<Model.BusinessModel.Reports.ProductOverview.ProductOverviewReportData>(1, ReportType.ProductOverview, UserRole.LegalIntelligenceAdministrator);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.Count);
            var response = actual.ElementAt(0);
            Assert.IsNotNull(response);
            Assert.AreEqual("TestUU", response.Name);
            Assert.AreEqual("Test@gmail.comx", response.Email);
        }

        /// <summary>
        /// Scenario: Test method to save scheduled report data for product overview report. 
        /// Expectation: Result should not be null and response as expected.
        ///</summary>
        [TestMethod]
        public void SaveExportScheduleForProductOverviewReportTest()
        {
            //Arrange
            _mockScheduledReportRepository.Setup(x => x.SaveExportSchedule(It.IsAny<ReportExportSchedule>())).Returns(1).Verifiable();

            //Act
            var actual = _target.SaveExportSchedule(ReportExportScheduleDetailsForProductOverviewReport());

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual);
            _mockScheduledReportRepository.Verify(x => x.SaveExportSchedule(It.IsAny<ReportExportSchedule>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method to get report export schedule for wolters kluwer collections report.
        /// Expectation: Result should not be null and should return data
        /// </summary>
        [TestMethod]
        public void GetReportExportSchedulesForWoltersKluwerCollectionsReportTest()
        {
            //Arrange
            _mockScheduledReportRepository.Setup(x => x.GetExportSchedules(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<string>())).Returns(ReportScheduleExportDataForWoltersKluwerCollectionsReport());
            _mockSubSiteInformation.Setup(x => x.GetSiteById(It.IsAny<int>())).Returns(new SiteInformationDTO { Name = "Legal Intelligence" });
            _mockPublicationTitlesRepository.Setup(x => x.GetPublicationName(It.IsAny<int>())).Returns("Collection");
            _mockCompanyRepository.Setup(x => x.GetCompanyNameById(It.IsAny<int>())).Returns("Test");

            //Act
            var actual = _target.GetExportSchedules<Model.BusinessModel.Reports.WoltersKluwerCollections.WoltersKluwerCollectionsReportData>(1, ReportType.WoltersKluwerCollections, UserRole.LegalIntelligenceAdministrator);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.Count);
            var response = actual.ElementAt(0);
            Assert.IsNotNull(response);
            Assert.AreEqual("TestUU", response.Name);
            Assert.AreEqual("Test@gmail.comx", response.Email);
        }

        /// <summary>
        /// Scenario: Test method to save scheduled report data for wolters kluwer collections report. 
        /// Expectation: Result should not be null and response as expected.
        ///</summary>
        [TestMethod]
        public void SaveExportScheduleForWoltersKluwerCollectionsReportTest()
        {
            //Arrange
            _mockScheduledReportRepository.Setup(x => x.SaveExportSchedule(It.IsAny<ReportExportSchedule>())).Returns(1).Verifiable();

            //Act
            var actual = _target.SaveExportSchedule(ReportExportScheduleDetailsForWoltersKluwerCollectionsReport());

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual);
            _mockScheduledReportRepository.Verify(x => x.SaveExportSchedule(It.IsAny<ReportExportSchedule>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method to get report export schedule for shop transaction report.
        /// Expectation: Result should not be null and should return data
        /// </summary>
        [TestMethod]
        public void GetReportExportSchedulesForShopTransactionReportTest()
        {
            //Arrange
            _mockScheduledReportRepository.Setup(x => x.GetExportSchedules(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<string>())).Returns(ReportScheduleExportDataForShopTransactionReport());

            //Act
            var actual = _target.GetExportSchedules<Model.BusinessModel.Reports.AcademicBookshop.BookshopTransactionReportResponse>(1, BookshopReportType.ShopTransaction, UserRole.LegalIntelligenceAdministrator);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.Count);
            var response = actual.ElementAt(0);
            Assert.IsNotNull(response);
            Assert.AreEqual("Test", response.Name);
            Assert.AreEqual("Test@gmail.comx", response.Email);
        }

        /// <summary>
        /// Scenario: Test method to save scheduled report data for shop transaction report. 
        /// Expectation: Result should not be null and response as expected.
        ///</summary>
        [TestMethod]
        public void SaveExportScheduleForShopTransactionReportTest()
        {
            //Arrange
            _mockScheduledReportRepository.Setup(x => x.SaveExportSchedule(It.IsAny<ReportExportSchedule>())).Returns(1).Verifiable();

            //Act
            var actual = _target.SaveExportSchedule(ReportExportScheduleDetailsForShopTransactionReport());

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual);
            _mockScheduledReportRepository.Verify(x => x.SaveExportSchedule(It.IsAny<ReportExportSchedule>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method to get report export schedule for shop purchase report.
        /// Expectation: Result should not be null and should return data
        /// </summary>
        [TestMethod]
        public void GetReportExportSchedulesForShopPurchaseReportTest()
        {
            //Arrange
            _mockScheduledReportRepository.Setup(x => x.GetExportSchedules(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<string>())).Returns(ReportScheduleExportDataForShopPurchaseReport());

            //Act
            var actual = _target.GetExportSchedules<Model.BusinessModel.Reports.AcademicBookshop.BookshopReportScheduleResponse>(1, BookshopReportType.ShopPurchase, UserRole.LegalIntelligenceAdministrator);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.Count);
            var response = actual.ElementAt(0);
            Assert.IsNotNull(response);
            Assert.AreEqual("Test", response.Name);
            Assert.AreEqual("Test@gmail.comx", response.Email);
        }

        /// <summary>
        /// Scenario: Test method to save scheduled report data for shop purchase report. 
        /// Expectation: Result should not be null and response as expected.
        ///</summary>
        [TestMethod]
        public void SaveExportScheduleForShopPurchaseReportTest()
        {
            //Arrange
            _mockScheduledReportRepository.Setup(x => x.SaveExportSchedule(It.IsAny<ReportExportSchedule>())).Returns(1).Verifiable();

            //Act
            var actual = _target.SaveExportSchedule(ReportExportScheduleDetailsForShopPurchaseReport());

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual);
            _mockScheduledReportRepository.Verify(x => x.SaveExportSchedule(It.IsAny<ReportExportSchedule>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method to get report export schedule for nps score report.
        /// Expectation: Result should not be null and should return data
        /// </summary>
        [TestMethod]
        public void GetReportExportSchedulesForNpsScoreReportTest()
        {
            //Arrange
            _mockScheduledReportRepository.Setup(x => x.GetExportSchedules(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<string>())).Returns(ReportScheduleExportDataForNpsScoreReport());

            //Act
            var actual = _target.GetExportSchedules<Model.BusinessModel.Reports.Nps.NpsReportScheduleResponse>(1, NpsReportType.NpsScore, UserRole.LegalIntelligenceAdministrator);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.Count);
            var response = actual.ElementAt(0);
            Assert.IsNotNull(response);
            Assert.AreEqual("Test", response.Name);
            Assert.AreEqual("Test@gmail.comx;user@gc.com", response.Email);
        }

        /// <summary>
        /// Scenario: Test method to save scheduled report data for nps score report. 
        /// Expectation: Result should not be null and response as expected.
        ///</summary>
        [TestMethod]
        public void SaveExportScheduleForNpsScoreReportTest()
        {
            //Arrange
            _mockScheduledReportRepository.Setup(x => x.SaveExportSchedule(It.IsAny<ReportExportSchedule>())).Returns(1).Verifiable();

            //Act
            var actual = _target.SaveExportSchedule(ReportExportScheduleDetailsForNpsScoreReport());

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual);
            _mockScheduledReportRepository.Verify(x => x.SaveExportSchedule(It.IsAny<ReportExportSchedule>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method to get scheduled report data for  teacher questionnaire report. 
        /// Expectation: Result should not be null and should return data
        /// </summary>
        [TestMethod]
        public void GetReportExportSchedulesForTeacherQuestionnaireReportTest()
        {
            //Arrange
            _mockScheduledReportRepository.Setup(x => x.GetExportSchedules(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<string>())).Returns(ReportScheduleExportDataForTeacherQuestionnaireReport());

            //Act
            var actual = _target.GetExportSchedules<Model.BusinessModel.Reports.AcademicBookshop.BookshopTeacherQuestionnaireReportResponse>(1, BookshopReportType.TeacherQuestionnaire, UserRole.LegalIntelligenceAdministrator);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.Count);
            var response = actual.ElementAt(0);
            Assert.IsNotNull(response);
            Assert.AreEqual("Test", response.Name);
            Assert.AreEqual("Test@gmail.comx", response.Email);
        }

        /// <summary>
        /// Scenario: Test method to save scheduled report data for  teacher questionnaire report. 
        /// Expectation: Result should not be null and response as expected.
        /// </summary>
        [TestMethod]
        public void SaveExportScheduleForShopTeacherQuestionnaireReportTest()
        {
            //Arrange
            _mockScheduledReportRepository.Setup(x => x.SaveExportSchedule(It.IsAny<ReportExportSchedule>())).Returns(1).Verifiable();

            //Act
            var actual = _target.SaveExportSchedule(ReportExportScheduleDetailsForTeacherQuestionnaireReport());

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual);
            _mockScheduledReportRepository.Verify(x => x.SaveExportSchedule(It.IsAny<ReportExportSchedule>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method to save scheduled report data for UserActivityMetrics report.
        /// Expectation: Result should not be null and response as expected.
        /// </summary>
        [TestMethod]
        public void SaveExportScheduleForUserActivityMetricsReportTest()
        {
            // Arrange
            _mockScheduledReportRepository
                .Setup(x => x.SaveExportSchedule(It.IsAny<ReportExportSchedule>()))
                .Returns(1)
                .Verifiable();

            // Act
            var actual = _target.SaveExportSchedule(ReportExportScheduleDetailsForUserActivityMetricsReport());

            // Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual);
            _mockScheduledReportRepository.Verify(x => x.SaveExportSchedule(It.IsAny<ReportExportSchedule>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method to get report export schedule for UserActivityMetrics report.
        /// Expectation: Result should not be null and should return data.
        /// </summary>
        [TestMethod]
        public void GetReportExportSchedulesForUserActivityMetricsReportTest()
        {
            // Arrange
            _mockScheduledReportRepository.Setup(x => x.GetExportSchedules(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<string>())).Returns(ReportScheduleExportDataForUserActivityMetricsReport());

            // Act
            var actual = _target.GetExportSchedules<UserActivityReportRequest>(
                1,
                UsersReportType.UserActivityMetrics,
                UserRole.LegalIntelligenceAdministrator
            );

            // Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.Count);
            var response = actual.ElementAt(0);
            Assert.IsNotNull(response);
            Assert.AreEqual("Test", response.Name);
            Assert.AreEqual("Test@gmail.comx;user@gc.com", response.Email);
        }

        /// <summary>
        /// Scenario: Test method to save scheduled report data for NpsMontlyData report.
        /// Expectation: Result should not be null and response as expected.
        /// </summary>
        [TestMethod]
        public void SaveExportScheduleForNpsMonthlyDataReportTest()
        {
            // Arrange
            _mockScheduledReportRepository.Setup(x => x.SaveExportSchedule(It.IsAny<ReportExportSchedule>())).Returns(1).Verifiable();

            // Act
            var actual = _target.SaveExportSchedule(ReportExportScheduleDetailsForNpsMonthlyDataReport());

            // Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual);
            _mockScheduledReportRepository.Verify(x => x.SaveExportSchedule(It.IsAny<ReportExportSchedule>()), Times.Once);
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Reports the schedule export data.
        /// </summary>
        /// <returns>
        /// Returns scheduled report data
        /// </returns>
        private static ICollection<ReportExportScheduleDto> ReportScheduleExportData()
        {
            var data = new List<ReportExportScheduleDto>();
            var reportExportSchedule = new ReportExportScheduleDto
            {
                Id = 1,
                Name = "Test",
                Email = "Test@gmail.comx",
                IsActive = true,
                DateAdded = DateTime.Now,
                LastExecutedOn = DateTime.Now,
                Criteria = "{\"Id\":\"8074de70-fac6-49cd-af0f-c5d8f475259b\",\"Name\":\"search-report\",\"SubSiteCode\":\"LI\",\"UiCultureCode\":\"en-US\",\"Data\":{\"ReportType\":null,\"CompanyIds\":[746],\"SubSiteId\":1,\"StartDate\":\"2023-01-01T00:00:00\",\"EndDate\":\"2023-05-29T00:00:00\",\"ApplicationId\":1,\"ReportPeriod\":\"WEEK\",\"SearchQuery\":null,\"CustomerSegmentNames\":[],\"CustomerSegmentUnitNames\":[],\"DisplayLimit\":20,\"ReportOption\":\"CURRENTPERIOD\",\"IsApplyUniqueUser\":false,\"AccountManagers\":[],\"EmailDomains\":[],\"IsApplySearchPerformance\":false,\"UserId\":0}}"
            };
            data.Add(reportExportSchedule);
            return data;
        }

        /// <summary>
        /// Reports the schedule export data.
        /// </summary>
        /// <returns>
        /// Returns scheduled report data
        /// </returns>
        private static ICollection<ReportExportScheduleDto> ReportScheduleExportDataForMonthlyReportPeriod()
        {
            var data = new List<ReportExportScheduleDto>();
            var reportExportSchedule = new ReportExportScheduleDto
            {
                Id = 1,
                Name = "Test",
                Email = "Test@gmail.comx",
                IsActive = true,
                DateAdded = DateTime.Now,
                LastExecutedOn = DateTime.Now,
                Criteria = "{\"Id\":\"8074de70-fac6-49cd-af0f-c5d8f475259b\",\"Name\":\"search-report\",\"SubSiteCode\":\"LI\",\"UiCultureCode\":\"en-US\",\"Data\":{\"ReportType\":null,\"CompanyIds\":[746],\"SubSiteId\":1,\"StartDate\":\"2023-01-01T00:00:00\",\"EndDate\":\"2023-05-29T00:00:00\",\"ApplicationId\":1,\"ReportPeriod\":\"MONTH\",\"SearchQuery\":null,\"CustomerSegmentNames\":[],\"CustomerSegmentUnitNames\":[],\"DisplayLimit\":20,\"ReportOption\":\"PREVIOUSYEAR\",\"IsApplyUniqueUser\":false,\"AccountManagers\":[],\"EmailDomains\":[],\"IsApplySearchPerformance\":false,\"UserId\":0}}"
            };
            data.Add(reportExportSchedule);
            return data;
        }

        /// <summary>
        /// Reports the schedule export data.
        /// </summary>
        /// <returns>
        /// Returns scheduled report data
        /// </returns>
        private static ICollection<ReportExportScheduleDto> ReportScheduleExportDataForQuarterReportPeriod()
        {
            var data = new List<ReportExportScheduleDto>();
            var reportExportSchedule = new ReportExportScheduleDto
            {
                Id = 1,
                Name = "Test",
                Email = "Test@gmail.comx",
                IsActive = true,
                DateAdded = DateTime.Now,
                LastExecutedOn = DateTime.Now,
                Criteria = "{\"Id\":\"8074de70-fac6-49cd-af0f-c5d8f475259b\",\"Name\":\"search-report\",\"SubSiteCode\":\"LI\",\"UiCultureCode\":\"en-US\",\"Data\":{\"ReportType\":null,\"CompanyIds\":[746],\"SubSiteId\":1,\"StartDate\":\"2023-01-01T00:00:00\",\"EndDate\":\"2023-05-29T00:00:00\",\"ApplicationId\":1,\"ReportPeriod\":\"QUARTER\",\"SearchQuery\":null,\"CustomerSegmentNames\":[],\"CustomerSegmentUnitNames\":[],\"DisplayLimit\":20,\"ReportOption\":\"CURRENTPERIOD\",\"IsApplyUniqueUser\":false,\"AccountManagers\":[],\"EmailDomains\":[],\"IsApplySearchPerformance\":false,\"UserId\":0}}"
            };
            data.Add(reportExportSchedule);
            return data;
        }

        /// <summary>
        /// Reports the schedule export data.
        /// </summary>
        /// <returns>
        /// Returns scheduled report data
        /// </returns>
        private static ICollection<ReportExportScheduleDto> ReportScheduleExportDataForYearlyReportPeriod()
        {
            var data = new List<ReportExportScheduleDto>();
            var reportExportSchedule = new ReportExportScheduleDto
            {
                Id = 1,
                Name = "Test",
                Email = "Test@gmail.comx",
                IsActive = true,
                DateAdded = DateTime.Now,
                LastExecutedOn = DateTime.Now,
                Criteria = "{\"Id\":\"8074de70-fac6-49cd-af0f-c5d8f475259b\",\"Name\":\"search-report\",\"SubSiteCode\":\"LI\",\"UiCultureCode\":\"en-US\",\"Data\":{\"ReportType\":null,\"CompanyIds\":[746],\"SubSiteId\":1,\"StartDate\":\"2023-01-01T00:00:00\",\"EndDate\":\"2023-05-29T00:00:00\",\"ApplicationId\":1,\"ReportPeriod\":\"YEAR\",\"SearchQuery\":null,\"CustomerSegmentNames\":[],\"CustomerSegmentUnitNames\":[],\"DisplayLimit\":20,\"ReportOption\":\"CURRENTPERIOD\",\"IsApplyUniqueUser\":false,\"AccountManagers\":[],\"EmailDomains\":[],\"IsApplySearchPerformance\":false,\"UserId\":0}}"
            };
            data.Add(reportExportSchedule);
            return data;
        }

        /// <summary>
        /// Gets the report export schedule.
        /// </summary>
        /// <value>
        /// The report export schedule.
        /// </value>
        private static ReportExportScheduleDto ReportExportSchedule =>
            new ReportExportScheduleDto
            {
                Id = 1,
                Name = "Test",
                Email = "Test@gmail.comx",
                IsActive = true,
                DateAdded = DateTime.Now,
                LastExecutedOn = DateTime.Now,
            };

        /// <summary>
        /// Gets the report export schedule details.
        /// </summary>
        /// <value>
        /// The report export schedule details.
        /// </value>
        private static ReportExportScheduleDetails ReportExportScheduleDetails =>
            new ReportExportScheduleDetails
            {
                Id = 1,
                Name = "Test",
                Email = "Test@gmail.comx",
                IsActive = true
            };

        /// <summary>
        /// Gets the report export schedule details.
        /// </summary>
        /// <value>
        /// The report export schedule details.
        /// </value>
        private static ReportExportScheduleDetails ReportExportScheduleDetailsForFalseTest =>
            new ReportExportScheduleDetails
            {
                Id = 1,
                Name = "Test",
                Email = "Test@gmail.comx",
                IsActive = false
            };

        /// <summary>
        /// Reports the export schedule details for search report.
        /// </summary>
        /// <returns>
        /// Returns Report export schedule details
        /// </returns>
        private static ReportExportScheduleData<SearchReportRequest> ReportExportScheduleDetailsForSearchReport()
        {
            var searchReportRequest = new SearchReportRequest
            {
                SearchQuery = "SearchText_Search:\"pandemie nederland\"",
                SubSiteId = 1,
                ReportPeriod = ReportPeriod.Week,
                ReportOption = SearchReportGroup.CurrentPeriod,
                ApplicationId = 1
            };
            var scheduleDetails = new ReportExportScheduleData<SearchReportRequest>
            {
                Id = 1,
                Name = "Test",
                Email = "Test@user.comx",
                ScheduleType = "W",
                UserId = 1,
                ReportCode = "TotalSearches",
                ReportExportScheduleFiltersData = searchReportRequest
            };
            return scheduleDetails;
        }

        /// <summary>
        /// Report schedule export data for source usage report.
        /// </summary>
        /// <returns>
        /// Returns schedule data
        /// </returns>
        private static ICollection<ReportExportScheduleDto> ReportScheduleExportDataForSourceUsageReport()
        {
            var data = new List<ReportExportScheduleDto>();
            var reportExportSchedule = new ReportExportScheduleDto
            {
                Id = 1,
                Name = "Test",
                Email = "Test@gmail.comx",
                IsActive = true,
                DateAdded = DateTime.Now,
                LastExecutedOn = DateTime.Now,
                Criteria = "{\"Id\":\"8074de70-fac6-49cd-af0f-c5d8f475259b\",\"Name\":\"source-usage-report\",\"SubSiteCode\":\"LI\",\"UiCultureCode\":\"en-US\",\"Data\":{\"ReportType\":null,\"CompanyIds\":[746],\"SubSiteId\":1,\"StartDate\":\"2023-01-01T00:00:00\",\"EndDate\":\"2023-05-29T00:00:00\",\"ApplicationId\":1,\"ReportPeriod\":\"WEEK\",\"CustomerSegmentNames\":[],\"CustomerSegmentUnitNames\":[],\"ReportOption\":\"CURRENTPERIOD\",\"IsApplyUniqueUser\":false,\"EmailDomains\":[],\"UserId\":0}}"
            };
            data.Add(reportExportSchedule);
            return data;
        }

        /// <summary>
        /// Reports the export schedule details for source usage report.
        /// </summary>
        /// <returns>
        /// Returns Report export schedule details
        /// </returns>
        private static ReportExportScheduleData<Model.BusinessModel.Reports.SourceUsage.SourceUsageReportRequest> ReportExportScheduleDetailsForSourceUsageReport()
        {
            var sourceUsageReportRequest = new Model.BusinessModel.Reports.SourceUsage.SourceUsageReportRequest
            {
                SubSiteId = 1,
                ReportPeriod = ReportPeriod.Week,
                ReportOption = SearchReportGroup.CurrentPeriod,
                ApplicationId = 1
            };
            var scheduleDetails = new ReportExportScheduleData<Model.BusinessModel.Reports.SourceUsage.SourceUsageReportRequest>
            {
                Id = 1,
                Name = "Test",
                Email = "Test@user.comx",
                ScheduleType = "W",
                UserId = 1,
                ReportCode = "TotalUsage",
                ReportExportScheduleFiltersData = sourceUsageReportRequest
            };
            return scheduleDetails;
        }

        /// <summary>
        /// Reports the schedule export data for source usage unique users report.
        /// </summary>
        /// <returns>
        /// Returns i collection
        /// </returns>
        private static ICollection<ReportExportScheduleDto> ReportScheduleExportDataForSourceUsageUniqueUsersReport()
        {
            var data = new List<ReportExportScheduleDto>();
            var reportExportSchedule = new ReportExportScheduleDto
            {
                Id = 1,
                Name = "TestUU",
                Email = "Test@gmail.comx",
                IsActive = true,
                DateAdded = DateTime.Now,
                LastExecutedOn = DateTime.Now,
                Criteria = "{\"Id\":\"8074de70-fac6-49cd-af0f-c5d8f475259b\",\"Name\":\"source-usage-report\",\"SubSiteCode\":\"LI\",\"UiCultureCode\":\"en-US\",\"Data\":{\"ReportType\":null,\"CompanyIds\":[746],\"SubSiteId\":1,\"StartDate\":\"2023-01-01T00:00:00\",\"EndDate\":\"2023-05-29T00:00:00\",\"ApplicationId\":1,\"ReportPeriod\":\"WEEK\",\"CustomerSegmentNames\":[],\"CustomerSegmentUnitNames\":[],\"ReportOption\":\"CURRENTPERIOD\",\"IsApplyUniqueUser\":true,\"EmailDomains\":[],\"UserId\":0}}"
            };
            data.Add(reportExportSchedule);
            return data;
        }

        /// <summary>
        /// Reports the export schedule details for source usage unique users report.
        /// </summary>
        /// <returns>
        /// Returns Report export schedule data
        /// </returns>
        private static ReportExportScheduleData<Model.BusinessModel.Reports.SourceUsage.SourceUsageReportRequest> ReportExportScheduleDetailsForSourceUsageUniqueUsersReport()
        {
            var sourceUsageReportRequest = new Model.BusinessModel.Reports.SourceUsage.SourceUsageReportRequest
            {
                SubSiteId = 1,
                ReportPeriod = ReportPeriod.Week,
                ReportOption = SearchReportGroup.CurrentPeriod,
                ApplicationId = 1,
                IsApplyUniqueUser = true,
            };
            var scheduleDetails = new ReportExportScheduleData<Model.BusinessModel.Reports.SourceUsage.SourceUsageReportRequest>
            {
                Id = 1,
                Name = "Test",
                Email = "Test@user.comx",
                ScheduleType = "W",
                UserId = 1,
                ReportCode = SourceUsageReportType.SourceUsageUniqueUsers,
                ReportExportScheduleFiltersData = sourceUsageReportRequest
            };
            return scheduleDetails;
        }

        /// <summary>
        /// Reports the schedule export data for product overview report.
        /// </summary>
        /// <returns>
        /// Returns collection of report data.
        /// </returns>
        private static ICollection<ReportExportScheduleDto> ReportScheduleExportDataForProductOverviewReport()
        {
            var data = new List<ReportExportScheduleDto>();
            var reportExportSchedule = new ReportExportScheduleDto
            {
                Id = 1,
                Name = "TestUU",
                Email = "Test@gmail.comx",
                IsActive = true,
                DateAdded = DateTime.Now,
                LastExecutedOn = DateTime.Now,
                Criteria = "{\"Id\":\"8074de70-fac6-49cd-af0f-c5d8f475259b\",\"Name\":\"product-overview-report\",\"SubSiteCode\":\"LI\",\"UiCultureCode\":\"en-US\",\"Data\":{\"ReportType\":null,\"CompanyId\":746,\"SubSiteId\":1,\"LawArea\":\"Algemeen\",\"SourceType\":\"BLOG\",\"AccessType\":\"FREE\",\"IsCompanyAdmin\":false}}"
            };
            data.Add(reportExportSchedule);
            return data;
        }

        /// <summary>
        /// Reports the export schedule details for product overview report.
        /// </summary>
        /// <returns>
        /// Returns Report export schedule data
        /// </returns>
        private static ReportExportScheduleData<Model.BusinessModel.Reports.ProductOverview.ProductOverviewReportRequest> ReportExportScheduleDetailsForProductOverviewReport()
        {
            var productOverviewReportRequest = new Model.BusinessModel.Reports.ProductOverview.ProductOverviewReportRequest
            {
                SubSiteId = 1,
                LawArea = "Algemeen",
                AccessType = ProductAccessType.Free,
                SourceType = SourceType.Blog,
                CompanyId = 746,
                IsCompanyAdmin = false
            };
            var scheduleDetails = new ReportExportScheduleData<Model.BusinessModel.Reports.ProductOverview.ProductOverviewReportRequest>
            {
                Id = 1,
                Name = "Test",
                Email = "Test@user.comx",
                ScheduleType = "W",
                UserId = 1,
                ReportCode = ReportType.ProductOverview,
                ReportExportScheduleFiltersData = productOverviewReportRequest
            };
            return scheduleDetails;
        }

        /// <summary>
        /// Reports the schedule export data for wolters kluwer collections report.
        /// </summary>
        /// <returns>
        /// Returns collection of report data.
        /// </returns>
        private static ICollection<ReportExportScheduleDto> ReportScheduleExportDataForWoltersKluwerCollectionsReport()
        {
            var data = new List<ReportExportScheduleDto>();
            var reportExportSchedule = new ReportExportScheduleDto
            {
                Id = 1,
                Name = "TestUU",
                Email = "Test@gmail.comx",
                IsActive = true,
                DateAdded = DateTime.Now,
                LastExecutedOn = DateTime.Now,
                Criteria = "{\"Id\":\"8074de70-fac6-49cd-af0f-c5d8f475259b\",\"Name\":\"wolters-kluwer-collections-report\",\"SubSiteCode\":\"LI\",\"UiCultureCode\":\"en-US\",\"Data\":{\"ReportType\":null,\"CompanyId\":746,\"SubSiteId\":1,\"LawArea\":\"Algemeen\",\"SourceType\":\"BLOG\",\"PublicationTitleId\":123,\"IsCompanyAdministrator\":false}}"
            };
            data.Add(reportExportSchedule);
            return data;
        }

        /// <summary>
        /// Reports the export schedule details for wolters kluwer collections report.
        /// </summary>
        /// <returns>
        /// Returns Report export schedule data
        /// </returns>
        private static ReportExportScheduleData<Model.BusinessModel.Reports.WoltersKluwerCollections.WoltersKluwerCollectionsReportRequest> ReportExportScheduleDetailsForWoltersKluwerCollectionsReport()
        {
            var woltersKluwerCollectionsReportRequest = new Model.BusinessModel.Reports.WoltersKluwerCollections.WoltersKluwerCollectionsReportRequest
            {
                SubSiteId = 1,
                LawArea = "Algemeen",
                PublicationTitleId = 1,
                SourceType = SourceType.Blog,
                CompanyId = 746,
                IsCompanyAdministrator = false
            };
            var scheduleDetails = new ReportExportScheduleData<Model.BusinessModel.Reports.WoltersKluwerCollections.WoltersKluwerCollectionsReportRequest>
            {
                Id = 1,
                Name = "Test",
                Email = "Test@user.comx",
                ScheduleType = "W",
                UserId = 1,
                ReportCode = ReportType.WoltersKluwerCollections,
                ReportExportScheduleFiltersData = woltersKluwerCollectionsReportRequest
            };
            return scheduleDetails;
        }

        /// <summary>
        /// Reports the schedule export data for shop transaction report.
        /// </summary>
        /// <returns>
        /// Returns schedule data
        /// </returns>
        private static ICollection<ReportExportScheduleDto> ReportScheduleExportDataForShopTransactionReport()
        {
            var data = new List<ReportExportScheduleDto>();
            var reportExportSchedule = new ReportExportScheduleDto
            {
                Id = 1,
                Name = "Test",
                Email = "Test@gmail.comx",
                IsActive = true,
                DateAdded = DateTime.Now,
                LastExecutedOn = DateTime.Now,
                Criteria = "{\"Id\":\"f92a7b42-9668-49e7-a481-3d2791ae841d\",\"Name\":\"bookshop-transaction-report\",\"SubSiteCode\":\"LI\",\"UiCultureCode\":\"en-US\",\"Data\":{\"ExportedBy\":0,\"UserId\":116493,\"BookTitle\":\"Niet-nakoming - druk: 2 - 2004\",\"Isbn\":\"9789069165349\",\"TransactionId\":\"LI00005101\",\"Statuses\":[\"SUCCESS_PAYMENT_CONFIRMATION_PENDING\",\"SUCCESS_PAYMENT_CONFIRMED\",\"PENDING\",\"CANCEL\",\"ACCESS_REVOKED\",\"FAIL\"],\"StartDate\":\"2023-01-01T00:00:00\",\"EndDate\":\"2023-08-10T00:00:00\",\"StartOffset\":1,\"PageSize\":50,\"IsScheduledReportRequest\":false,\"Email\":[],\"ScheduleType\":null,\"ScheduleName\":null}}"
            };
            data.Add(reportExportSchedule);
            return data;
        }

        /// <summary>
        /// Reports the schedule export data for shop purchase report.
        /// </summary>
        /// <returns>
        /// Returns schedule data
        /// </returns>
        private static ICollection<ReportExportScheduleDto> ReportScheduleExportDataForShopPurchaseReport()
        {
            var data = new List<ReportExportScheduleDto>();
            var reportExportSchedule = new ReportExportScheduleDto
            {
                Id = 1,
                Name = "Test",
                Email = "Test@gmail.comx",
                IsActive = true,
                DateAdded = DateTime.Now,
                LastExecutedOn = DateTime.Now,
                Criteria = "{\"Id\":\"4c5a7f2e-6084-456b-85d4-00bf697626c1\",\"Name\":\"academic-bookshop-report\",\"SubSiteCode\":\"LI\",\"UiCultureCode\":\"en-US\",\"Data\":{\"ExportedBy\":0,\"CompanyIds\":[746],\"StartDate\":\"2023-01-01T00:00:00\",\"EndDate\":\"2023-08-21T00:00:00\",\"ReportPeriod\":\"YEAR\",\"Publishers\":[],\"BookTitles\":[],\"ReportOption\":\"PREVIOUSYEAR\",\"ReportType\":\"ShopPurchase\",\"IsScheduledReportRequest\":false,\"Email\":[],\"ScheduleType\":null,\"ScheduleName\":null}}"
            };
            data.Add(reportExportSchedule);
            return data;
        }

        /// <summary>
        /// Reports the export schedule details for shop purchase report.
        /// </summary>
        /// <returns>
        /// Returns Report export schedule data
        /// </returns>
        private static ReportExportScheduleData<Model.BusinessModel.Reports.AcademicBookshop.BookshopReportDataRequest> ReportExportScheduleDetailsForShopPurchaseReport()
        {
            var bookshopReportDataRequest = new Model.BusinessModel.Reports.AcademicBookshop.BookshopReportDataRequest
            {
                ReportPeriod = ReportPeriod.Year,
                ReportOption = SearchReportGroup.PreviousYear,
                ReportType = BookshopReportType.ShopPurchase
            };
            var scheduleDetails = new ReportExportScheduleData<Model.BusinessModel.Reports.AcademicBookshop.BookshopReportDataRequest>
            {
                Id = 1,
                Name = "Test",
                Email = "Test@user.comx",
                ScheduleType = "W",
                UserId = 1,
                ReportCode = BookshopReportType.ShopPurchase,
                ReportExportScheduleFiltersData = bookshopReportDataRequest
            };
            return scheduleDetails;
        }

        /// <summary>
        /// Reports the export schedule details for shop transaction report.
        /// </summary>
        /// <returns>
        /// Returns Report export schedule data
        /// </returns>
        private static ReportExportScheduleData<Model.BusinessModel.Reports.AcademicBookshop.BookshopTransactionReportRequest> ReportExportScheduleDetailsForShopTransactionReport()
        {
            var bookshopTransactionReportRequest = new Model.BusinessModel.Reports.AcademicBookshop.BookshopTransactionReportRequest
            {
                BookTitle = "Test"
            };
            var scheduleDetails = new ReportExportScheduleData<Model.BusinessModel.Reports.AcademicBookshop.BookshopTransactionReportRequest>
            {
                Id = 1,
                Name = "Test",
                Email = "Test@user.comx",
                ScheduleType = "W",
                UserId = 1,
                ReportCode = BookshopReportType.ShopTransaction,
                ReportExportScheduleFiltersData = bookshopTransactionReportRequest
            };
            return scheduleDetails;
        }

        /// <summary>
        /// Reports the schedule export data for nps score report.
        /// </summary>
        /// <returns>
        /// Returns schedule data
        /// </returns>
        private static ICollection<ReportExportScheduleDto> ReportScheduleExportDataForNpsScoreReport()
        {
            var data = new List<ReportExportScheduleDto>();
            var reportExportSchedule = new ReportExportScheduleDto
            {
                Id = 1,
                Name = "Test",
                Email = "Test@gmail.comx;user@gc.com",
                IsActive = true,
                DateAdded = DateTime.Now,
                LastExecutedOn = DateTime.Now,
                Criteria = "{\"Id\":\"4c5a7f2e-6084-456b-85d4-00bf697626c1\",\"Name\":\"nps-report\",\"SubSiteCode\":\"LI\",\"UiCultureCode\":\"en-US\",\"Data\":{\"UserId\":115416,\"CompanyIds\":[746],\"CustomerSegmentIds\":[],\"CustomerSegmentUnitIds\":[],\"StartDate\":\"2023-01-01T00:00:00\",\"EndDate\":\"2023-08-21T00:00:00\",\"ReportPeriod\":\"MONTH\",\"ReportOption\":\"PREVIOUSYEAR\",\"ReportYear\":0,\"ReportName\":\"NpsScore\",\"UsageType\":null,\"UserType\":null,\"StartOffset\":0,\"PageSize\":50,\"IsScheduledReportRequest\":false,\"Email\":[],\"ScheduleType\":null,\"ScheduleName\":null}}"
            };
            data.Add(reportExportSchedule);
            return data;
        }

        /// <summary>
        /// Reports the export schedule details for nps score report.
        /// </summary>
        /// <returns>
        /// Returns Report export schedule data
        /// </returns>
        private static ReportExportScheduleData<Model.BusinessModel.Reports.Nps.NpsReportRequest> ReportExportScheduleDetailsForNpsScoreReport()
        {
            var npsReportRequest = new Model.BusinessModel.Reports.Nps.NpsReportRequest
            {
                ReportPeriod = ReportPeriod.Week,
                ReportOption = SearchReportGroup.CurrentPeriod,
                ScheduleType = ReportScheduleType.Monthly
            };
            var scheduleDetails = new ReportExportScheduleData<Model.BusinessModel.Reports.Nps.NpsReportRequest>
            {
                Id = 1,
                Name = "Test",
                Email = "Test@user.comx",
                ScheduleType = "M",
                UserId = 1,
                ReportCode = NpsReportType.NpsScore,
                ReportExportScheduleFiltersData = npsReportRequest
            };
            return scheduleDetails;
        }

        /// <summary>
        /// Reports the schedule export data for teacher questionnaire report.
        /// </summary>
        /// <returns>
        /// Returns i collection
        /// </returns>
        private static ICollection<ReportExportScheduleDto> ReportScheduleExportDataForTeacherQuestionnaireReport()
        {
            var data = new List<ReportExportScheduleDto>();
            var reportExportSchedule = new ReportExportScheduleDto
            {
                Id = 1,
                Name = "Test",
                Email = "Test@gmail.comx",
                IsActive = true,
                DateAdded = DateTime.Now,
                LastExecutedOn = DateTime.Now,
            };
            data.Add(reportExportSchedule);
            return data;
        }

        /// <summary>
        /// Reports the export schedule details for teacher questionnaire report.
        /// </summary>
        /// <returns>
        /// Returns Report export schedule data
        /// </returns>
        private static ReportExportScheduleData<Model.BusinessModel.Reports.AcademicBookshop.BookshopTeacherQuestionnaireReportRequest> ReportExportScheduleDetailsForTeacherQuestionnaireReport()
        {
            var scheduleDetails = new ReportExportScheduleData<Model.BusinessModel.Reports.AcademicBookshop.BookshopTeacherQuestionnaireReportRequest>
            {
                Id = 1,
                Name = "Test",
                Email = "Test@user.comx",
                ScheduleType = "W",
                UserId = 1,
                ReportCode = BookshopReportType.TeacherQuestionnaire
            };
            return scheduleDetails;
        }

        /// <summary>
        /// Reports the export schedule details for user activity metrics report.
        /// </summary>
        /// <returns>
        /// Returns Report export schedule data for User Activity Metrics report.
        /// </returns>
        private static ReportExportScheduleData<UsersReportRequest> ReportExportScheduleDetailsForUserActivityMetricsReport()
        {
            var scheduleDetails = new ReportExportScheduleData<UsersReportRequest>
            {
                Id = 1,
                Name = "Test",
                Email = "Test@user.com",
                ScheduleType = "M", // Modify this as needed
                UserId = 1,
                ReportCode = UsersReportType.UserActivityMetrics
            };
            return scheduleDetails;
        }

        /// <summary>
        /// Reports the schedule export data for user activity metrics report.
        /// </summary>
        /// <returns>
        /// Returns a collection of ReportExportScheduleDto containing schedule details for User Activity Metrics report.
        /// </returns>
        private static ICollection<ReportExportScheduleDto> ReportScheduleExportDataForUserActivityMetricsReport()
        {
            var data = new List<ReportExportScheduleDto>();
            var reportExportSchedule = new ReportExportScheduleDto
            {
                Id = 1,
                Name = "Test",
                Email = "Test@gmail.comx;user@gc.com",
                IsActive = true,
                DateAdded = DateTime.Now,
                LastExecutedOn = DateTime.Now,
                Criteria = "{\"Id\":\"4c5a7f2e-6084-456b-85d4-00bf697626c1\",\"Name\":\"user-report/user-activity-metrics-report\",\"SubSiteCode\":\"LI\",\"UiCultureCode\":\"en-US\",\"Data\":{\"UserId\":115416,\"CompanyIds\":[746],\"CustomerSegmentIds\":[],\"CustomerSegmentUnitIds\":[],\"StartDate\":\"2023-01-01T00:00:00\",\"EndDate\":\"2023-08-21T00:00:00\",\"ReportPeriod\":\"MONTH\",\"ReportOption\":\"PREVIOUSYEAR\",\"ReportYear\":0,\"ReportName\":\"UserActivityMetrics\",\"UsageType\":null,\"UserType\":null,\"StartOffset\":0,\"PageSize\":50,\"IsScheduledReportRequest\":false,\"Email\":[],\"ScheduleType\":null,\"ScheduleName\":null}}"
            };
            data.Add(reportExportSchedule);
            return data;
        }

        /// <summary>
        /// Reports the export schedule details for NpsMonthlyData report.
        /// </summary>
        /// <returns>
        /// Returns Report export schedule data for NpsMonthlyData report.
        /// </returns>
        private static ReportExportScheduleData<NpsReportRequest> ReportExportScheduleDetailsForNpsMonthlyDataReport()
        {
            var scheduleDetails = new ReportExportScheduleData<NpsReportRequest>
            {
                Id = 1,
                Name = "Test",
                Email = "Test@user.com",
                ScheduleType = "M",
                UserId = 1,
                ReportCode = NpsReportType.NpsMonthlyData 
            };
            return scheduleDetails;
        }

        #endregion
    }
}