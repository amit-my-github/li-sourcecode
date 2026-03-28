using LI.BusinessLayer.Company;
using LI.BusinessLayer.Report.Nps;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.FeedbackCampaign;
using LI.Core.Common.Constants.Report;
using LI.Core.Extensions;
using LI.Data.Repository.Nps;
using LI.Model.BusinessModel.Reports.Nps;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;

namespace LI.BusinessLayer.Test.Report.Nps
{
    /// <summary>
    /// NPS report chart test class
    /// </summary>
    [TestClass]
    public class NpsReportChartTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private NpsReportChart _target;

        /// <summary>
        /// The NPS feedback campaign statistic repository
        /// </summary>
        private Mock<INpsFeedbackCampaignStatisticRepository> _mockNpsFeedbackCampaignStatisticRepository;

        /// <summary>
        /// The mock company repository
        /// </summary>
        private Mock<ICompanyListProvider> _mockCompanyListProvider;

        /// <summary>
        /// The mock NPS feedback campaign drivers repository
        /// </summary>
        private Mock<INpsFeedbackCampaignDriversRepository> _mockNpsFeedbackCampaignDriversRepository;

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
            _mockNpsFeedbackCampaignStatisticRepository = new Mock<INpsFeedbackCampaignStatisticRepository>();
            _mockCompanyListProvider = new Mock<ICompanyListProvider>();
            _mockNpsFeedbackCampaignDriversRepository = new Mock<INpsFeedbackCampaignDriversRepository>();
            _target = new NpsReportChart("LI", _mockNpsFeedbackCampaignStatisticRepository.Object, _mockCompanyListProvider.Object, _mockNpsFeedbackCampaignDriversRepository.Object)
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
        /// Scenario: Test method with null request.
        /// Expectation: Result should be null.
        /// </summary>
        [TestMethod]
        public void GetNpsScoreChartDataForNullRequestTest()
        {
            //Act
            var actual = _target.GetNpsScoreChartData(null);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test method for getting chart data with no nps score.
        /// Expectation: Result should not be null and response as expected.
        /// </summary>
        [TestMethod]
        public void GetNpsScoreChartDataWithNoScoreTest()
        {
            //Arrange
            _mockNpsFeedbackCampaignStatisticRepository.Setup(x => x.GetNpsScoreChartData(It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<ICollection<int>>(), It.IsAny<string>(), It.IsAny<string>())).Returns(EmptyData);

            //Act
            var actual = _target.GetNpsScoreChartData(NpsReportRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(8, actual.NpsScore.Count);
            Assert.AreEqual(0, actual.PreviousYearNpsScore.Count);
            Assert.AreEqual(8, actual.Years.Count);
        }

        /// <summary>
        /// Scenario: Test method for getting weekly chart data
        /// Expectation: Result should not be null and should return data for chart
        /// </summary>
        [TestMethod]
        public void GetWeeklyNpsScoreTest()
        {
            //Arrange
            _mockNpsFeedbackCampaignStatisticRepository.Setup(x => x.GetNpsScoreChartData(It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<ICollection<int>>(), It.IsAny<string>(), It.IsAny<string>())).Returns(GetNpsScoreChartData);

            //Act
            var actual = _target.GetNpsScoreChartData(NpsReportRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.Years.HasItem());
            Assert.IsTrue(actual.NpsScore.HasItem());
            Assert.IsFalse(actual.PreviousYearNpsScore.HasItem());
            Assert.AreEqual(8, actual.Years.Count);
            Assert.AreEqual(8, actual.NpsScore.Count);
            Assert.AreEqual("2023-1", actual.NpsScore.ElementAt(0).Year);
            Assert.AreEqual(7, actual.NpsScore.ElementAt(0).Score);
            MockApplicationConfigurationManager.Verify();
        }

        /// <summary>
        /// Scenario: Test method for getting monthly chart data
        /// Expectation: Result should not be null and should return data for chart
        /// </summary>
        [TestMethod]
        public void GetMonthlyNpsScoreTest()
        {
            //Arrange
            var request = NpsReportRequest;
            request.ReportPeriod = ReportPeriod.Month;
            request.ReportOption = SearchReportGroup.CurrentPeriod;
            _mockNpsFeedbackCampaignStatisticRepository.Setup(x => x.GetNpsScoreChartData(It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<ICollection<int>>(), It.IsAny<string>(), It.IsAny<string>())).Returns(GetNpsScoreChartData);

            //Act
            var actual = _target.GetNpsScoreChartData(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.Years.HasItem());
            Assert.IsTrue(actual.NpsScore.HasItem());
            Assert.IsFalse(actual.PreviousYearNpsScore.HasItem());
            Assert.AreEqual(2, actual.Years.Count);
            Assert.AreEqual(2, actual.NpsScore.Count);
            Assert.AreEqual("2023-1", actual.NpsScore.ElementAt(0).Year);
            Assert.AreEqual(7, actual.NpsScore.ElementAt(0).Score);
            MockApplicationConfigurationManager.Verify();
        }

        /// <summary>
        /// Scenario: Test method for getting yearly chart data
        /// Expectation: Result should not be null and should return data for chart
        /// </summary>
        [TestMethod]
        public void GetYearlyNpsScoreTest()
        {
            //Arrange
            var request = NpsReportRequest;
            request.ReportPeriod = ReportPeriod.Year;
            request.ReportOption = SearchReportGroup.CurrentPeriod;
            _mockNpsFeedbackCampaignStatisticRepository.Setup(x => x.GetNpsScoreChartData(It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<ICollection<int>>(), It.IsAny<string>(), It.IsAny<string>())).Returns(GetNpsScoreChartData);

            //Act
            var actual = _target.GetNpsScoreChartData(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.Years.HasItem());
            Assert.IsTrue(actual.NpsScore.HasItem());
            Assert.IsFalse(actual.PreviousYearNpsScore.HasItem());
            Assert.AreEqual(1, actual.Years.Count);
            Assert.AreEqual(1, actual.NpsScore.Count);
            Assert.AreEqual("2023", actual.NpsScore.ElementAt(0).Year);
            Assert.AreEqual(0, actual.NpsScore.ElementAt(0).Score);
            MockApplicationConfigurationManager.Verify();
        }

        /// <summary>
        /// Scenario: Test method for getting quarterly chart data
        /// Expectation: Result should not be null and should return data for chart
        /// </summary>
        [TestMethod]
        public void GetQuarterlyNpsScoreTest()
        {
            //Arrange
            var request = NpsReportRequest;
            request.ReportPeriod = ReportPeriod.Quarter;
            request.ReportOption = SearchReportGroup.CurrentPeriod;
            _mockNpsFeedbackCampaignStatisticRepository.Setup(x => x.GetNpsScoreChartData(It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<ICollection<int>>(), It.IsAny<string>(), It.IsAny<string>())).Returns(GetNpsScoreChartData);

            //Act
            var actual = _target.GetNpsScoreChartData(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.Years.HasItem());
            Assert.IsTrue(actual.NpsScore.HasItem());
            Assert.IsFalse(actual.PreviousYearNpsScore.HasItem());
            Assert.AreEqual(1, actual.Years.Count);
            Assert.AreEqual(1, actual.NpsScore.Count);
            Assert.AreEqual("2023-1", actual.NpsScore.ElementAt(0).Year);
            Assert.AreEqual(7, actual.NpsScore.ElementAt(0).Score);
            MockApplicationConfigurationManager.Verify();
        }

        /// <summary>
        /// Scenario: Test method for getting chart data with previous year data
        /// Expectation: Result should not be null and should return data for chart
        /// </summary>
        [TestMethod]
        public void GetNpsScoreChartDataWithPreviousYearTest()
        {
            //Arrange
            var request = NpsReportRequest;
            request.ReportOption = SearchReportGroup.PreviousYear;
            _mockNpsFeedbackCampaignStatisticRepository.SetupSequence(x => x.GetNpsScoreChartData(It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<ICollection<int>>(), It.IsAny<string>(), It.IsAny<string>())).Returns(GetNpsScoreChartData).Returns(GetPreviousYearNpsScoreChartData);

            //Act
            var actual = _target.GetNpsScoreChartData(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.Years.HasItem());
            Assert.IsTrue(actual.NpsScore.HasItem());
            Assert.IsTrue(actual.PreviousYearNpsScore.HasItem());
            Assert.AreEqual(8, actual.Years.Count);
            Assert.AreEqual(8, actual.NpsScore.Count);
            Assert.AreEqual("2023-1", actual.NpsScore.ElementAt(0).Year);
            Assert.AreEqual(7, actual.NpsScore.ElementAt(0).Score);
            Assert.AreEqual(7, actual.PreviousYearNpsScore.Count);
            Assert.AreEqual("2022-1", actual.PreviousYearNpsScore.ElementAt(0).Year);
            Assert.AreEqual(7, actual.PreviousYearNpsScore.ElementAt(0).Score);
            MockApplicationConfigurationManager.Verify();
        }

        /// <summary>
        /// Scenario: Test method for getting the NPS score chart data with no score for previous year test.
        /// Expectation: Result should not be null and response as expected.
        /// </summary>
        [TestMethod]
        public void GetNpsScoreChartDataWithNoScoreForPreviousYearTest()
        {
            //Arrange
            var request = NpsReportRequest;
            request.ReportOption = SearchReportGroup.PreviousYear;
            _mockNpsFeedbackCampaignStatisticRepository.SetupSequence(x => x.GetNpsScoreChartData(It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<ICollection<int>>(), It.IsAny<string>(), It.IsAny<string>())).Returns(GetNpsScoreChartData).Returns(EmptyData);

            //Act
            var actual = _target.GetNpsScoreChartData(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.Years.HasItem());
            Assert.IsTrue(actual.NpsScore.HasItem());
            Assert.IsTrue(actual.PreviousYearNpsScore.HasItem());
            Assert.AreEqual(8, actual.Years.Count);
            Assert.AreEqual(8, actual.NpsScore.Count);
            Assert.AreEqual("2023-1", actual.NpsScore.ElementAt(0).Year);
            Assert.AreEqual(7, actual.NpsScore.ElementAt(0).Score);
            Assert.AreEqual(7, actual.PreviousYearNpsScore.Count);
            Assert.AreEqual("2022-1", actual.PreviousYearNpsScore.ElementAt(0).Year);
            Assert.AreEqual(0, actual.PreviousYearNpsScore.ElementAt(0).Score);
            MockApplicationConfigurationManager.Verify();
        }

        /// <summary>
        /// Scenario: Test method for getting the NPS driver chart data.
        /// Expectation: Result should not be null and response as expected.
        /// </summary>
        [TestMethod]
        public void GetNpsDriverTest()
        {
            //Arrange
            _mockNpsFeedbackCampaignDriversRepository.Setup(x => x.GetNpsDriversChart(It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<ICollection<int>>(), It.IsAny<string>(), It.IsAny<string>())).Returns(GetNpsDriverChartData);

            //Act
            var actual = _target.GetNpsDriversChart(NpsReportRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.NpsDrivers.HasItem());
            Assert.IsTrue(actual.NpsDrivers.Any(x => x.Count > 0));
            MockApplicationConfigurationManager.Verify();
        }

        /// <summary>
        /// Scenario: Test method with null request.
        /// Expectation: Result should not be null and response as expected.
        /// </summary>
        [TestMethod]
        public void GetNpsDriverChartDataForNullRequestTest()
        {
            //Act
            var actual = _target.GetNpsDriversChart(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.NpsDrivers.Count);
        }

        /// <summary>
        /// Scenario: Test method for getting the NPS driver chart data for the first usage type.
        /// Expectation: Result should not be null and response as expected.
        /// </summary>
        [TestMethod]
        public void GetNpsDriverForUsageTypeFirstTest()
        {
            //Arrange
            var request = NpsReportRequest;
            request.UsageType = NpsUsageType.First;
            _mockNpsFeedbackCampaignDriversRepository.Setup(x => x.GetNpsDriversChart(It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<ICollection<int>>(), It.IsAny<string>(), It.IsAny<string>())).Returns(GetNpsDriverChartData);

            //Act
            var actual = _target.GetNpsDriversChart(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.NpsDrivers.HasItem());
            MockApplicationConfigurationManager.Verify();
        }

        /// <summary>
        /// Scenario: Test method for getting the NPS driver chart data for the promoter user type.
        /// Expectation: Result should not be null and response as expected.
        /// </summary>
        [TestMethod]
        public void GetNpsDriverForUserTypePromoterTest()
        {
            //Arrange
            var request = NpsReportRequest;
            request.UserType = NpsUserType.Promoter;
            _mockNpsFeedbackCampaignDriversRepository.Setup(x => x.GetNpsDriversChart(It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<ICollection<int>>(), It.IsAny<string>(), It.IsAny<string>())).Returns(GetNpsDriverChartData);

            //Act
            var actual = _target.GetNpsDriversChart(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.NpsDrivers.HasItem());
            MockApplicationConfigurationManager.Verify();
        }

        /// <summary>
        /// Scenario: Test method for setting the company ids and report period with customer segment is selected.
        /// Expectation: Result should not be null
        /// </summary>
        [TestMethod]
        public void SetCompanyIdsAndReportPeriodWithCustomerSegmentTest()
        {
            //Arrange
            var request = NpsReportRequest;
            request.CompanyIds.Clear();
            request.CustomerSegmentIds.AddRange(new List<long> { 1, 2, 3 });
            _mockCompanyListProvider.Setup(x => x.GetCompanyIdsByCustomerSegmentIds(It.IsAny<ICollection<long>>())).Returns(new List<int> { 31, 22, 37 });

            //Act
            var actual = _target.SetCompanyIdsAndReportPeriod(request);

            //Assert
            Assert.IsTrue(actual);
            Assert.IsTrue(request.CompanyIds.HasItem());
            Assert.AreEqual(3, request.CompanyIds.Count);
            _mockCompanyListProvider.Verify(x => x.GetCompanyIdsByCustomerSegmentIds(It.IsAny<ICollection<long>>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method for setting the company ids and report period with customer segment unit is selected.
        /// Expectation: Result should not be null
        /// </summary>
        [TestMethod]
        public void SetCompanyIdsAndReportPeriodWithCustomerSegmentUnitTest()
        {
            //Arrange
            var request = NpsReportRequest;
            request.CompanyIds.Clear();
            request.CustomerSegmentUnitIds.AddRange(new List<long> { 1, 2, 3 });
            _mockCompanyListProvider.Setup(x => x.GetCompanyIdsByCustomerSegmentUnitIds(It.IsAny<ICollection<long>>())).Returns(new List<int> { 31, 22, 37 });

            //Act
            var actual = _target.SetCompanyIdsAndReportPeriod(request);

            //Assert
            Assert.IsTrue(actual);
            Assert.IsTrue(request.CompanyIds.HasItem());
            Assert.AreEqual(3, request.CompanyIds.Count);
            _mockCompanyListProvider.Verify(x => x.GetCompanyIdsByCustomerSegmentUnitIds(It.IsAny<ICollection<long>>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method for setting the company ids and report period when nothing is selected.
        /// Expectation: Result should not be null
        /// </summary>
        [TestMethod]
        public void SetCompanyIdsAndReportPeriodWithNoCompanyTest()
        {
            //Arrange
            var request = NpsReportRequest;
            request.CompanyIds.Clear();
            request.ReportPeriod = "weekly";

            //Act
            var actual = _target.SetCompanyIdsAndReportPeriod(request);

            //Assert
            Assert.IsTrue(actual);
            Assert.IsFalse(request.CompanyIds.HasItem());
            _mockCompanyListProvider.Verify(x => x.GetCompanyIdsByCustomerSegmentIds(It.IsAny<ICollection<long>>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test method for setting the company ids and report period when company is selected.
        /// Expectation: Result should not be null
        /// </summary>
        [TestMethod]
        public void SetCompanyIdsAndReportPeriodWithCompanyTest()
        {
            //Arrange
            var request = NpsReportRequest;

            //Act
            var actual = _target.SetCompanyIdsAndReportPeriod(request);

            //Assert
            Assert.IsTrue(actual);
            Assert.IsTrue(request.CompanyIds.HasItem());
            Assert.AreEqual(3, request.CompanyIds.Count);
            _mockCompanyListProvider.Verify(x => x.GetCompanyIdsByCustomerSegmentIds(It.IsAny<ICollection<long>>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test method for setting the company ids and report period with null request.
        /// Expectation: Result should not be null
        /// </summary>
        [TestMethod]
        public void SetCompanyIdsAndReportPeriodNullRequestTest()
        {
            //Act
            var actual = _target.SetCompanyIdsAndReportPeriod(null);

            //Assert
            Assert.IsFalse(actual);
            _mockCompanyListProvider.Verify(x => x.GetCompanyIdsByCustomerSegmentIds(It.IsAny<ICollection<long>>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test method with null request.
        /// Expectation: Result should be null.
        /// </summary>
        [TestMethod]
        public void GetNpsUsageTypeChartDataForNullRequestTest()
        {
            //Act
            var actual = _target.GetNpsUsageTypeChart(null);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test method for getting usage type chart data with no nps count.
        /// Expectation: Result should not be null and response as expected.
        /// </summary>
        [TestMethod]
        public void GetNpsUsageTypeChartDataWithNoCountTest()
        {
            //Arrange
            _mockNpsFeedbackCampaignStatisticRepository.Setup(x => x.GetNpsUsageTypeChart(It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<ICollection<int>>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>())).Returns(EmptyDataForUsageType);

            //Act
            var actual = _target.GetNpsUsageTypeChart(NpsReportRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(8, actual.NpsUsageType.Count);
            Assert.AreEqual(0, actual.PreviousYearNpsUsageType.Count);
            Assert.AreEqual(8, actual.Years.Count);
        }

        /// <summary>
        /// Scenario: Test method for getting weekly nps usage type chart data
        /// Expectation: Result should not be null and should return data for chart
        /// </summary>
        [TestMethod]
        public void GetWeeklyNpsUsageTypeChartTest()
        {
            //Arrange
            _mockNpsFeedbackCampaignStatisticRepository.Setup(x => x.GetNpsUsageTypeChart(It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<ICollection<int>>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>())).Returns(GetNpsUsageTypeChartData);

            //Act
            var actual = _target.GetNpsUsageTypeChart(NpsReportRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.Years.HasItem());
            Assert.IsTrue(actual.NpsUsageType.HasItem());
            Assert.IsFalse(actual.PreviousYearNpsUsageType.HasItem());
            Assert.AreEqual(8, actual.Years.Count);
            Assert.AreEqual(8, actual.NpsUsageType.Count);
            Assert.AreEqual("2023-1", actual.NpsUsageType.ElementAt(0).Year);
            Assert.AreEqual(NpsUsageType.First, actual.NpsUsageType.ElementAt(0).UsageType);
            MockApplicationConfigurationManager.Verify();
        }

        /// <summary>
        /// Scenario: Test method for getting monthly nps usage chart data
        /// Expectation: Result should not be null and should return data for chart
        /// </summary>
        [TestMethod]
        public void GetMonthlyNpsUsageTypeTest()
        {
            //Arrange
            var request = NpsReportRequest;
            request.ReportPeriod = ReportPeriod.Month;
            request.ReportOption = SearchReportGroup.CurrentPeriod;
            request.UsageType = NpsUsageType.First;
            _mockNpsFeedbackCampaignStatisticRepository.Setup(x => x.GetNpsUsageTypeChart(It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<ICollection<int>>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>())).Returns(GetNpsUsageTypeChartData);

            //Act
            var actual = _target.GetNpsUsageTypeChart(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.Years.HasItem());
            Assert.IsTrue(actual.NpsUsageType.HasItem());
            Assert.IsFalse(actual.PreviousYearNpsUsageType.HasItem());
            Assert.AreEqual(2, actual.Years.Count);
            Assert.AreEqual(2, actual.NpsUsageType.Count);
            Assert.AreEqual("2023-1", actual.NpsUsageType.ElementAt(0).Year);
            Assert.AreEqual(NpsUsageType.First, actual.NpsUsageType.ElementAt(0).UsageType);
            MockApplicationConfigurationManager.Verify();
        }

        /// <summary>
        /// Scenario: Test method for getting yearly nps usage type chart data
        /// Expectation: Result should not be null and should return data for chart
        /// </summary>
        [TestMethod]
        public void GetYearlyNpsUsageTypeTest()
        {
            //Arrange
            var request = NpsReportRequest;
            request.ReportPeriod = ReportPeriod.Year;
            request.ReportOption = SearchReportGroup.CurrentPeriod;
            request.UsageType = NpsUsageType.Intermediate;
            _mockNpsFeedbackCampaignStatisticRepository.Setup(x => x.GetNpsUsageTypeChart(It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<ICollection<int>>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>())).Returns(GetNpsUsageTypeChartData);

            //Act
            var actual = _target.GetNpsUsageTypeChart(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.Years.HasItem());
            Assert.IsTrue(actual.NpsUsageType.HasItem());
            Assert.IsFalse(actual.PreviousYearNpsUsageType.HasItem());
            Assert.AreEqual(1, actual.Years.Count);
            Assert.AreEqual(1, actual.NpsUsageType.Count);
            Assert.AreEqual("2023", actual.NpsUsageType.ElementAt(0).Year);
            Assert.AreEqual(0, actual.NpsUsageType.ElementAt(0).Score);
            MockApplicationConfigurationManager.Verify();
        }

        /// <summary>
        /// Scenario: Test method for getting quarterly nps usage type chart data
        /// Expectation: Result should not be null and should return data for chart
        /// </summary>
        [TestMethod]
        public void GetQuarterlyNpsUsageTypeTest()
        {
            //Arrange
            var request = NpsReportRequest;
            request.ReportPeriod = ReportPeriod.Quarter;
            request.ReportOption = SearchReportGroup.CurrentPeriod;
            request.UsageType = NpsUsageType.All;
            _mockNpsFeedbackCampaignStatisticRepository.Setup(x => x.GetNpsUsageTypeChart(It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<ICollection<int>>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>())).Returns(GetNpsUsageTypeChartData);

            //Act
            var actual = _target.GetNpsUsageTypeChart(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.Years.HasItem());
            Assert.IsTrue(actual.NpsUsageType.HasItem());
            Assert.IsFalse(actual.PreviousYearNpsUsageType.HasItem());
            Assert.AreEqual(1, actual.Years.Count);
            Assert.AreEqual(1, actual.NpsUsageType.Count);
            Assert.AreEqual("2023-1", actual.NpsUsageType.ElementAt(0).Year);
            Assert.AreEqual(NpsUsageType.First, actual.NpsUsageType.ElementAt(0).UsageType);
            MockApplicationConfigurationManager.Verify();
        }

        /// <summary>
        /// Scenario: Test method for getting nps usage type chart data with previous year data
        /// Expectation: Result should not be null and should return data for chart
        /// </summary>
        [TestMethod]
        public void GetNpsUsageTypeChartDataWithPreviousYearTest()
        {
            //Arrange
            var request = NpsReportRequest;
            request.ReportOption = SearchReportGroup.PreviousYear;
            _mockNpsFeedbackCampaignStatisticRepository.SetupSequence(x => x.GetNpsUsageTypeChart(It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<ICollection<int>>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>())).Returns(GetNpsUsageTypeChartData).Returns(GetPreviousYearNpsUsageTypeChartData);

            //Act
            var actual = _target.GetNpsUsageTypeChart(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.Years.HasItem());
            Assert.IsTrue(actual.NpsUsageType.HasItem());
            Assert.IsTrue(actual.PreviousYearNpsUsageType.HasItem());
            Assert.AreEqual(8, actual.Years.Count);
            Assert.AreEqual(8, actual.NpsUsageType.Count);
            Assert.AreEqual("2023-1", actual.NpsUsageType.ElementAt(0).Year);
            Assert.AreEqual(NpsUsageType.First, actual.NpsUsageType.ElementAt(0).UsageType);
            Assert.AreEqual(7, actual.PreviousYearNpsUsageType.Count);
            Assert.AreEqual("2022-1", actual.PreviousYearNpsUsageType.ElementAt(0).Year);
            Assert.AreEqual(NpsUsageType.First, actual.PreviousYearNpsUsageType.ElementAt(0).UsageType);
            MockApplicationConfigurationManager.Verify();
        }

        /// <summary>
        /// Scenario: Test method for getting the NPS usage type chart data with no usage type for previous year test.
        /// Expectation: Result should not be null and response as expected.
        /// </summary>
        [TestMethod]
        public void GetNpsUsageTypeChartDataWithNoUsageTypeForPreviousYearTest()
        {
            //Arrange
            var request = NpsReportRequest;
            request.ReportOption = SearchReportGroup.PreviousYear;
            _mockNpsFeedbackCampaignStatisticRepository.SetupSequence(x => x.GetNpsUsageTypeChart(It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<ICollection<int>>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>())).Returns(GetNpsUsageTypeChartData).Returns(EmptyDataForUsageType);

            //Act
            var actual = _target.GetNpsUsageTypeChart(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.Years.HasItem());
            Assert.IsTrue(actual.NpsUsageType.HasItem());
            Assert.IsTrue(actual.PreviousYearNpsUsageType.HasItem());
            Assert.AreEqual(8, actual.Years.Count);
            Assert.AreEqual(8, actual.NpsUsageType.Count);
            Assert.AreEqual("2023-1", actual.NpsUsageType.ElementAt(0).Year);
            Assert.AreEqual(NpsUsageType.First, actual.NpsUsageType.ElementAt(0).UsageType);
            Assert.AreEqual(7, actual.PreviousYearNpsUsageType.Count);
            Assert.AreEqual("2022-1", actual.PreviousYearNpsUsageType.ElementAt(0).Year);
            Assert.AreEqual(null, actual.PreviousYearNpsUsageType.ElementAt(0).UsageType);
            MockApplicationConfigurationManager.Verify();
        }

        /// <summary>
        /// Scenario: Test method for getting the NPS driver export data.
        /// Expectation: Result should not be null and response as expected.
        /// </summary>
        [TestMethod]
        public void GetNpsDriverExportTest()
        {
            //Arrange
            _mockNpsFeedbackCampaignDriversRepository.Setup(x => x.GetNpsDriversExport(It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<ICollection<int>>())).Returns(GetNpsDriverExportChartData);

            //Act
            var actual = _target.GetNpsDriversExport(NpsReportRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.NpsDriverExportData.HasItem());
            Assert.AreEqual(8, actual.NpsDriverExportData.Count);
            MockApplicationConfigurationManager.Verify();
        }

        /// <summary>
        /// Scenario: Test method with null request.
        /// Expectation: Result should not be null and response as expected.
        /// </summary>
        [TestMethod]
        public void GetNpsDriverExportDataForNullRequestTest()
        {
            //Act
            var actual = _target.GetNpsDriversExport(null);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test method for getting chart data with no nps data.
        /// Expectation: Result should not be null and response as expected.
        /// </summary>
        [TestMethod]
        public void GetNpsDriverExportDataWithNoDataTest()
        {
            //Arrange
            _mockNpsFeedbackCampaignDriversRepository.Setup(x => x.GetNpsDriversExport(It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<ICollection<int>>())).Returns(EmptyDataForDriverExport);

            //Act
            var actual = _target.GetNpsDriversExport(NpsReportRequest);

            //Assert
            Assert.IsNull(actual);
        }

        #endregion

        #region TestData   

        /// <summary>
        /// Gets the get Nps report request.
        /// </summary>
        /// <value>
        /// The get Nps report request.
        /// </value>
        private static NpsReportRequest NpsReportRequest
        {
            get
            {
                const string startDate = "01-01-2023";
                const string endDate = "02-13-2023";
                var request = new NpsReportRequest
                {
                    StartDate = Convert.ToDateTime(startDate, CultureInfo.InvariantCulture).Date,
                    EndDate = Convert.ToDateTime(endDate, CultureInfo.InvariantCulture).Date,
                    ReportPeriod = ReportPeriod.Week,
                    ReportOption = SearchReportGroup.CurrentPeriod,
                    UserType = NpsUserType.Detractor,
                    UsageType = NpsUsageType.Mature
                };
                request.CompanyIds.AddRange(new List<int> { 1, 2, 3 });
                return request;
            }
        }

        /// <summary>
        /// Gets the get NPS score chart data.
        /// </summary>
        /// <value>
        /// The get NPS score chart data.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        private static DataSet GetNpsScoreChartData
        {
            get
            {
                var npsScoreChartData = new DataSet { Locale = CultureInfo.InvariantCulture };
                var dataTable = new DataTable("Table1") { Locale = CultureInfo.InvariantCulture };
                dataTable.Clear();
                dataTable.Columns.Add("ReportPeriod", typeof(string));
                dataTable.Columns.Add("Promoters", typeof(int));
                dataTable.Columns.Add("Detractors", typeof(int));
                dataTable.Columns.Add("Passives", typeof(int));
                dataTable.Columns.Add("Impressions", typeof(int));
                dataTable.Columns.Add("Responses", typeof(int));
                var dataRow = dataTable.NewRow();
                dataRow["ReportPeriod"] = "2023-1";
                dataRow["Promoters"] = 8;
                dataRow["Detractors"] = 6;
                dataRow["Passives"] = 15;
                dataRow["Impressions"] = 294;
                dataRow["Responses"] = 29;
                dataTable.Rows.Add(dataRow);
                var dataRow1 = dataTable.NewRow();
                dataRow1["ReportPeriod"] = "2023-2";
                dataRow1["Promoters"] = 8;
                dataRow1["Detractors"] = 6;
                dataRow1["Passives"] = 15;
                dataRow1["Impressions"] = 294;
                dataRow1["Responses"] = 29;
                dataTable.Rows.Add(dataRow1);
                var dataRow2 = dataTable.NewRow();
                dataRow2["ReportPeriod"] = "2023-3";
                dataRow2["Promoters"] = 8;
                dataRow2["Detractors"] = 6;
                dataRow2["Passives"] = 15;
                dataRow2["Impressions"] = 294;
                dataRow2["Responses"] = 29;
                dataTable.Rows.Add(dataRow2);
                var dataRow3 = dataTable.NewRow();
                dataRow3["ReportPeriod"] = "2023-4";
                dataRow3["Promoters"] = 56;
                dataRow3["Detractors"] = 11;
                dataRow3["Passives"] = 73;
                dataRow3["Impressions"] = 1655;
                dataRow3["Responses"] = 140;
                dataTable.Rows.Add(dataRow3);
                var dataRow4 = dataTable.NewRow();
                dataRow4["ReportPeriod"] = "2023-5";
                dataRow4["Promoters"] = 3;
                dataRow4["Detractors"] = 0;
                dataRow4["Passives"] = 8;
                dataRow4["Impressions"] = 150;
                dataRow4["Responses"] = 11;
                dataTable.Rows.Add(dataRow4);
                var dataRow5 = dataTable.NewRow();
                dataRow5["ReportPeriod"] = "2023-6";
                dataRow5["Promoters"] = 2;
                dataRow5["Detractors"] = 0;
                dataRow5["Passives"] = 8;
                dataRow5["Impressions"] = 125;
                dataRow5["Responses"] = 10;
                dataTable.Rows.Add(dataRow5);
                var dataRow6 = dataTable.NewRow();
                dataRow6["ReportPeriod"] = "2023-7";
                dataRow6["Promoters"] = 11;
                dataRow6["Detractors"] = 3;
                dataRow6["Passives"] = 17;
                dataRow6["Impressions"] = 320;
                dataRow6["Responses"] = 31;
                dataTable.Rows.Add(dataRow6);
                npsScoreChartData.Tables.Add(dataTable);
                return npsScoreChartData;
            }
        }

        /// <summary>
        /// Gets the get previous year NPS score chart data.
        /// </summary>
        /// <value>
        /// The get previous year NPS score chart data.
        /// </value>
        private static DataSet GetPreviousYearNpsScoreChartData
        {
            get
            {
                var npsScoreChartData = new DataSet { Locale = CultureInfo.InvariantCulture };
                var dataTable = new DataTable("Table1") { Locale = CultureInfo.InvariantCulture };
                dataTable.Clear();
                dataTable.Columns.Add("ReportPeriod", typeof(string));
                dataTable.Columns.Add("Promoters", typeof(int));
                dataTable.Columns.Add("Detractors", typeof(int));
                dataTable.Columns.Add("Passives", typeof(int));
                dataTable.Columns.Add("Impressions", typeof(int));
                dataTable.Columns.Add("Responses", typeof(int));
                var dataRow = dataTable.NewRow();
                dataRow["ReportPeriod"] = "2022-1";
                dataRow["Promoters"] = 8;
                dataRow["Detractors"] = 6;
                dataRow["Passives"] = 15;
                dataRow["Impressions"] = 294;
                dataRow["Responses"] = 29;
                dataTable.Rows.Add(dataRow);
                var dataRow1 = dataTable.NewRow();
                dataRow1["ReportPeriod"] = "2022-2";
                dataRow1["Promoters"] = 8;
                dataRow1["Detractors"] = 6;
                dataRow1["Passives"] = 15;
                dataRow1["Impressions"] = 294;
                dataRow1["Responses"] = 29;
                dataTable.Rows.Add(dataRow1);
                var dataRow2 = dataTable.NewRow();
                dataRow2["ReportPeriod"] = "2022-3";
                dataRow2["Promoters"] = 8;
                dataRow2["Detractors"] = 6;
                dataRow2["Passives"] = 15;
                dataRow2["Impressions"] = 294;
                dataRow2["Responses"] = 29;
                dataTable.Rows.Add(dataRow2);
                var dataRow3 = dataTable.NewRow();
                dataRow3["ReportPeriod"] = "2022-4";
                dataRow3["Promoters"] = 56;
                dataRow3["Detractors"] = 11;
                dataRow3["Passives"] = 73;
                dataRow3["Impressions"] = 1655;
                dataRow3["Responses"] = 140;
                dataTable.Rows.Add(dataRow3);
                var dataRow4 = dataTable.NewRow();
                dataRow4["ReportPeriod"] = "2022-5";
                dataRow4["Promoters"] = 3;
                dataRow4["Detractors"] = 0;
                dataRow4["Passives"] = 8;
                dataRow4["Impressions"] = 150;
                dataRow4["Responses"] = 11;
                dataTable.Rows.Add(dataRow4);
                var dataRow5 = dataTable.NewRow();
                dataRow5["ReportPeriod"] = "2022-6";
                dataRow5["Promoters"] = 2;
                dataRow5["Detractors"] = 0;
                dataRow5["Passives"] = 8;
                dataRow5["Impressions"] = 125;
                dataRow5["Responses"] = 10;
                dataTable.Rows.Add(dataRow5);
                npsScoreChartData.Tables.Add(dataTable);
                return npsScoreChartData;
            }
        }

        /// <summary>
        /// Gets the empty data.
        /// </summary>
        /// <value>
        /// The empty data.
        /// </value>
        private static DataSet EmptyData
        {
            get
            {
                var npsScoreChartData = new DataSet { Locale = CultureInfo.InvariantCulture };
                var dataTable = new DataTable("Table1") { Locale = CultureInfo.InvariantCulture };
                dataTable.Clear();
                dataTable.Columns.Add("ReportPeriod", typeof(string));
                dataTable.Columns.Add("Promoters", typeof(int));
                dataTable.Columns.Add("Detractors", typeof(int));
                dataTable.Columns.Add("Passives", typeof(int));
                dataTable.Columns.Add("Impressions", typeof(int));
                dataTable.Columns.Add("Responses", typeof(int));
                npsScoreChartData.Tables.Add(dataTable);
                return npsScoreChartData;
            }
        }

        /// <summary>
        /// Gets the get NPS driver chart data.
        /// </summary>
        /// <value>
        /// The get NPS driver chart data.
        /// </value>
        private static DataSet GetNpsDriverChartData
        {
            get
            {
                var npsDriverChartData = new DataSet { Locale = CultureInfo.InvariantCulture };
                var dataTable = new DataTable("Table1") { Locale = CultureInfo.InvariantCulture };
                dataTable.Clear();
                dataTable.Columns.Add("TotalCount", typeof(int));
                dataTable.Columns.Add("DriverCode", typeof(string));

                var dataRow = dataTable.NewRow();
                dataRow["TotalCount"] = 2;
                dataRow["DriverCode"] = "OVERALL_EXPERIENCE";
                dataTable.Rows.Add(dataRow);
                var dataRow1 = dataTable.NewRow();
                dataRow1["TotalCount"] = 2;
                dataRow1["DriverCode"] = "ACTIVATION_OTHERS";
                dataTable.Rows.Add(dataRow1);
                var dataRow2 = dataTable.NewRow();
                dataRow2["TotalCount"] = 3;
                dataRow2["DriverCode"] = "PROMOTER_PRODUCT_SOURCES";
                dataTable.Rows.Add(dataRow2);
                var dataRow3 = dataTable.NewRow();
                dataRow3["TotalCount"] = 5;
                dataRow3["DriverCode"] = "HELP_ONLINE";
                dataTable.Rows.Add(dataRow3);
                var dataRow4 = dataTable.NewRow();
                dataRow4["TotalCount"] = 1;
                dataRow4["DriverCode"] = "PROMOTER_CONTENT_RELIABILITY";
                dataTable.Rows.Add(dataRow4);
                var dataRow5 = dataTable.NewRow();
                dataRow5["TotalCount"] = 2;
                dataRow5["DriverCode"] = "PROMOTER_SUPPORT_ACCESSIBLE";
                dataTable.Rows.Add(dataRow5);
                var dataRow6 = dataTable.NewRow();
                dataRow6["TotalCount"] = 3;
                dataRow6["DriverCode"] = "DETRACTOR_OVERALL_EXPERIENCE_USAGE";
                dataTable.Rows.Add(dataRow6);
                var dataRow7 = dataTable.NewRow();
                dataRow7["TotalCount"] = 5;
                dataRow7["DriverCode"] = "PRODUCT_EXPERIENCE_CONFIGURATION";
                dataTable.Rows.Add(dataRow7);
                npsDriverChartData.Tables.Add(dataTable);
                return npsDriverChartData;
            }
        }

        /// <summary>
        /// Gets the get NPS usage type chart data.
        /// </summary>
        /// <value>
        /// The get NPS usage type chart data.
        /// </value>
        private static DataSet GetNpsUsageTypeChartData
        {
            get
            {
                var npsUsageTypeChartData = new DataSet { Locale = CultureInfo.InvariantCulture };
                var dataTable = new DataTable("Table1") { Locale = CultureInfo.InvariantCulture };
                dataTable.Clear();
                dataTable.Columns.Add("ReportPeriod", typeof(string));
                dataTable.Columns.Add("UsageType", typeof(string));
                dataTable.Columns.Add("TotalCount", typeof(int));
                var dataRow = dataTable.NewRow();
                dataRow["ReportPeriod"] = "2023-1";
                dataRow["UsageType"] = NpsUsageType.First;
                dataRow["TotalCount"] = 6;
                dataTable.Rows.Add(dataRow);
                var dataRow1 = dataTable.NewRow();
                dataRow1["ReportPeriod"] = "2023-2";
                dataRow1["UsageType"] = NpsUsageType.Mature;
                dataRow1["TotalCount"] = 8;
                dataTable.Rows.Add(dataRow1);
                var dataRow2 = dataTable.NewRow();
                dataRow2["ReportPeriod"] = "2023-3";
                dataRow2["UsageType"] = NpsUsageType.Intermediate;
                dataRow2["TotalCount"] = 4;
                dataTable.Rows.Add(dataRow2);
                var dataRow3 = dataTable.NewRow();
                dataRow3["ReportPeriod"] = "2023-4";
                dataRow3["UsageType"] = NpsUsageType.First;
                dataRow3["TotalCount"] = 6;
                dataTable.Rows.Add(dataRow3);
                var dataRow4 = dataTable.NewRow();
                dataRow4["ReportPeriod"] = "2023-5";
                dataRow4["UsageType"] = NpsUsageType.Intermediate;
                dataRow4["TotalCount"] = 5;
                dataTable.Rows.Add(dataRow4);
                npsUsageTypeChartData.Tables.Add(dataTable);
                return npsUsageTypeChartData;
            }
        }

        private static DataSet GetPreviousYearNpsUsageTypeChartData
        {
            get
            {
                var npsUsageTypeChartData = new DataSet { Locale = CultureInfo.InvariantCulture };
                var dataTable = new DataTable("Table1") { Locale = CultureInfo.InvariantCulture };
                dataTable.Clear();
                dataTable.Columns.Add("ReportPeriod", typeof(string));
                dataTable.Columns.Add("UsageType", typeof(string));
                dataTable.Columns.Add("TotalCount", typeof(int));
                var dataRow = dataTable.NewRow();
                dataRow["ReportPeriod"] = "2022-1";
                dataRow["UsageType"] = NpsUsageType.First;
                dataRow["TotalCount"] = 3;
                dataTable.Rows.Add(dataRow);
                var dataRow1 = dataTable.NewRow();
                dataRow1["ReportPeriod"] = "2022-2";
                dataRow1["UsageType"] = NpsUsageType.Mature;
                dataRow1["TotalCount"] = 7;
                dataTable.Rows.Add(dataRow1);
                var dataRow2 = dataTable.NewRow();
                dataRow2["ReportPeriod"] = "2022-3";
                dataRow2["UsageType"] = NpsUsageType.Intermediate;
                dataRow2["TotalCount"] = 1;
                dataTable.Rows.Add(dataRow2);
                var dataRow3 = dataTable.NewRow();
                dataRow3["ReportPeriod"] = "2022-4";
                dataRow3["UsageType"] = NpsUsageType.First;
                dataRow3["TotalCount"] = 6;
                dataTable.Rows.Add(dataRow3);
                var dataRow4 = dataTable.NewRow();
                dataRow4["ReportPeriod"] = "2022-5";
                dataRow4["UsageType"] = NpsUsageType.Intermediate;
                dataRow4["TotalCount"] = 5;
                dataTable.Rows.Add(dataRow4);
                npsUsageTypeChartData.Tables.Add(dataTable);
                return npsUsageTypeChartData;
            }
        }

        /// <summary>
        /// Gets the empty type of the data for usage type report.
        /// </summary>
        /// <value>
        /// The empty type of the data for usage type report.
        /// </value>
        private static DataSet EmptyDataForUsageType
        {
            get
            {
                var npsUsageTypeChartData = new DataSet { Locale = CultureInfo.InvariantCulture };
                var dataTable = new DataTable("Table1") { Locale = CultureInfo.InvariantCulture };
                dataTable.Clear();
                dataTable.Columns.Add("ReportPeriod", typeof(string));
                dataTable.Columns.Add("UsageType", typeof(string));
                dataTable.Columns.Add("TotalCount", typeof(int));
                npsUsageTypeChartData.Tables.Add(dataTable);
                return npsUsageTypeChartData;
            }
        }

        /// <summary>
        /// Gets the get NPS driver export chart data.
        /// </summary>
        /// <value>
        /// The get NPS driver export chart data.
        /// </value>
        private static DataSet GetNpsDriverExportChartData
        {
            get
            {
                var npsDriverChartData = new DataSet { Locale = CultureInfo.InvariantCulture };
                var dataTable = new DataTable("Table1") { Locale = CultureInfo.InvariantCulture };
                dataTable.Clear();
                dataTable.Columns.Add("DriverCode", typeof(string));
                dataTable.Columns.Add("FirstPromoterCount", typeof(int));
                dataTable.Columns.Add("FirstPassiveCount", typeof(int));
                dataTable.Columns.Add("FirstDetractorsCount", typeof(int));
                dataTable.Columns.Add("IntermediatePromoterCount", typeof(int));
                dataTable.Columns.Add("IntermediatePassiveCount", typeof(int));
                dataTable.Columns.Add("IntermediateDetractorsCount", typeof(int));
                dataTable.Columns.Add("MaturePromoterCount", typeof(int));
                dataTable.Columns.Add("MaturePassiveCount", typeof(int));
                dataTable.Columns.Add("MatureDetractorsCount", typeof(int));
                var dataRow = dataTable.NewRow();
                dataRow["DriverCode"] = "OVERALL_EXPERIENCE";
                dataRow["FirstPromoterCount"] = 2;
                dataRow["FirstPassiveCount"] = 8;
                dataRow["FirstDetractorsCount"] = 7;
                dataRow["IntermediatePromoterCount"] = 2;
                dataRow["IntermediatePassiveCount"] = 6;
                dataRow["IntermediateDetractorsCount"] = 12;
                dataRow["MaturePromoterCount"] = 20;
                dataRow["MaturePassiveCount"] = 6;
                dataRow["MatureDetractorsCount"] = 9;
                dataTable.Rows.Add(dataRow);
                var dataRow1 = dataTable.NewRow();
                dataRow1["DriverCode"] = "ACTIVATION_OTHERS";
                dataRow1["FirstPromoterCount"] = 12;
                dataRow1["FirstPassiveCount"] = 2;
                dataRow1["FirstDetractorsCount"] = 3;
                dataRow1["IntermediatePromoterCount"] = 4;
                dataRow1["IntermediatePassiveCount"] = 6;
                dataRow1["IntermediateDetractorsCount"] = 9;
                dataRow1["MaturePromoterCount"] = 3;
                dataRow1["MaturePassiveCount"] = 7;
                dataRow1["MatureDetractorsCount"] = 2;
                dataTable.Rows.Add(dataRow1);
                var dataRow2 = dataTable.NewRow();
                dataRow2["DriverCode"] = "PROMOTER_PRODUCT_SOURCES";
                dataRow2["FirstPromoterCount"] = 3;
                dataRow2["FirstPassiveCount"] = 13;
                dataRow2["FirstDetractorsCount"] = 9;
                dataRow2["IntermediatePromoterCount"] = 6;
                dataRow2["IntermediatePassiveCount"] = 7;
                dataRow2["IntermediateDetractorsCount"] = 3;
                dataRow2["MaturePromoterCount"] = 6;
                dataRow2["MaturePassiveCount"] = 3;
                dataRow2["MatureDetractorsCount"] = 1;
                dataTable.Rows.Add(dataRow2);
                var dataRow3 = dataTable.NewRow();
                dataRow3["DriverCode"] = "HELP_ONLINE";
                dataRow3["FirstPromoterCount"] = 5;
                dataRow3["FirstPassiveCount"] = 3;
                dataRow3["FirstDetractorsCount"] = 8;
                dataRow3["IntermediatePromoterCount"] = 5;
                dataRow3["IntermediatePassiveCount"] = 1;
                dataRow3["IntermediateDetractorsCount"] = 2;
                dataRow3["MaturePromoterCount"] = 5;
                dataRow3["MaturePassiveCount"] = 3;
                dataRow3["MatureDetractorsCount"] = 5;
                dataTable.Rows.Add(dataRow3);
                var dataRow4 = dataTable.NewRow();
                dataRow4["DriverCode"] = "PROMOTER_CONTENT_RELIABILITY";
                dataRow4["FirstPromoterCount"] = 9;
                dataRow4["FirstPassiveCount"] = 7;
                dataRow4["FirstDetractorsCount"] = 6;
                dataRow4["IntermediatePromoterCount"] = 7;
                dataRow4["IntermediatePassiveCount"] = 1;
                dataRow4["IntermediateDetractorsCount"] = 11;
                dataRow4["MaturePromoterCount"] = 1;
                dataRow4["MaturePassiveCount"] = 10;
                dataRow4["MatureDetractorsCount"] = 1;
                dataTable.Rows.Add(dataRow4);
                var dataRow5 = dataTable.NewRow();
                dataRow5["DriverCode"] = "PROMOTER_SUPPORT_ACCESSIBLE";
                dataRow5["FirstPromoterCount"] = 2;
                dataRow5["FirstPassiveCount"] = 20;
                dataRow5["FirstDetractorsCount"] = 12;
                dataRow5["IntermediatePromoterCount"] = 2;
                dataRow5["IntermediatePassiveCount"] = 12;
                dataRow5["IntermediateDetractorsCount"] = 2;
                dataRow5["MaturePromoterCount"] = 9;
                dataRow5["MaturePassiveCount"] = 1;
                dataRow5["MatureDetractorsCount"] = 2;
                dataTable.Rows.Add(dataRow5);
                var dataRow6 = dataTable.NewRow();
                dataRow6["DriverCode"] = "DETRACTOR_OVERALL_EXPERIENCE_USAGE";
                dataRow6["FirstPromoterCount"] = 1;
                dataRow6["FirstPassiveCount"] = 2;
                dataRow6["FirstDetractorsCount"] = 6;
                dataRow6["IntermediatePromoterCount"] = 3;
                dataRow6["IntermediatePassiveCount"] = 3;
                dataRow6["IntermediateDetractorsCount"] = 3;
                dataRow6["MaturePromoterCount"] = 3;
                dataRow6["MaturePassiveCount"] = 1;
                dataRow6["MatureDetractorsCount"] = 3;
                dataTable.Rows.Add(dataRow6);
                var dataRow7 = dataTable.NewRow();
                dataRow7["DriverCode"] = "PRODUCT_EXPERIENCE_CONFIGURATION";
                dataRow7["FirstPromoterCount"] = 5;
                dataRow7["FirstPassiveCount"] = 2;
                dataRow7["FirstDetractorsCount"] = 3;
                dataRow7["IntermediatePromoterCount"] = 5;
                dataRow7["IntermediatePassiveCount"] = 7;
                dataRow7["IntermediateDetractorsCount"] = 5;
                dataRow7["MaturePromoterCount"] = 5;
                dataRow7["MaturePassiveCount"] = 3;
                dataRow7["MatureDetractorsCount"] = 5;
                dataTable.Rows.Add(dataRow7);
                npsDriverChartData.Tables.Add(dataTable);
                return npsDriverChartData;
            }
        }

        /// <summary>
        /// Gets the empty data for driver export.
        /// </summary>
        /// <value>
        /// The empty data for driver export.
        /// </value>
        private static DataSet EmptyDataForDriverExport
        {
            get
            {
                var npsUsageTypeChartData = new DataSet { Locale = CultureInfo.InvariantCulture };
                var dataTable = new DataTable("Table1") { Locale = CultureInfo.InvariantCulture };
                dataTable.Clear();
                dataTable.Columns.Add("DriverCode", typeof(string));
                dataTable.Columns.Add("FirstPromoterCount", typeof(int));
                dataTable.Columns.Add("FirstPassiveCount", typeof(int));
                dataTable.Columns.Add("FirstDetractorsCount", typeof(int));
                dataTable.Columns.Add("IntermediatePromoterCount", typeof(int));
                dataTable.Columns.Add("IntermediatePassiveCount", typeof(int));
                dataTable.Columns.Add("IntermediateDetractorsCount", typeof(int));
                dataTable.Columns.Add("MaturePromoterCount", typeof(int));
                dataTable.Columns.Add("MaturePassiveCount", typeof(int));
                dataTable.Columns.Add("MatureDetractorsCount", typeof(int));
                npsUsageTypeChartData.Tables.Add(dataTable);
                return npsUsageTypeChartData;
            }
        }

        #endregion
    }
}