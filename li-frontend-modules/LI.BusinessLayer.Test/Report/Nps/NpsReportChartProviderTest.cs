using LI.BusinessLayer.Report.Nps;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.FeedbackCampaign;
using LI.Core.Common.Constants.Report;
using LI.Core.Extensions;
using LI.Model.BusinessModel.Reports.Nps;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Globalization;

namespace LI.BusinessLayer.Test.Report.Nps
{
  /// <summary>
  /// NPS report chart provider test class
  /// </summary>
  [TestClass]
    public class NpsReportChartProviderTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target.
        /// </summary>
        private NpsReportChartProvider _target;

        /// <summary>
        /// The mock NPS report chart
        /// </summary>
        private Mock<INpsReportChart> _mockNpsReportChart;

        #endregion

        #region Additional test attributes

        /// <summary>
        /// Use TestInitialize to run code before running each test
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _mockNpsReportChart = new Mock<INpsReportChart>();
            _target = new NpsReportChartProvider("LI", _mockNpsReportChart.Object)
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
        /// Scenario: Test method for getting chart data
        /// Expectation: Result should not be null
        /// </summary>
        [TestMethod]
        public void GetNpsScoreChartDataTest()
        {
            //Arrange
            _mockNpsReportChart.Setup(x => x.SetCompanyIdsAndReportPeriod(It.IsAny<NpsReportRequest>())).Returns(true);
            _mockNpsReportChart.Setup(x => x.GetNpsScoreChartData(It.IsAny<NpsReportRequest>())).Returns(GetNpsReportResponse());

            //Act
            var actual = _target.GetNpsScoreChartData(NpsReportRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.NpsScore.HasItem());
            Assert.AreEqual(4, actual.NpsScore.Count);
            Assert.IsTrue(actual.Years.HasItem());
            Assert.AreEqual(4, actual.Years.Count);
            Assert.IsFalse(actual.PreviousYearNpsScore.HasItem());
            _mockNpsReportChart.Verify(x => x.GetNpsScoreChartData(It.IsAny<NpsReportRequest>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method for getting chart data where request is null
        /// Expectation: Result should not be null and response as expected.
        /// </summary>
        [TestMethod]
        public void GetNpsScoreChartDataNullTest()
        {
            //Act
            var actual = _target.GetNpsScoreChartData(null);

            //Assert
            Assert.IsNull(actual);
            _mockNpsReportChart.Verify(x => x.GetNpsScoreChartData(It.IsAny<NpsReportRequest>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test method for getting chart Quarterly data
        /// Expectation: Result should not be null
        /// </summary>
        [TestMethod]
        public void GetNpsScoreChartDataQuarterlyPeriodTest()
        {
            //Arrange
            var request = NpsReportRequest;
            request.ReportPeriod = ReportPeriod.Quarter;
            _mockNpsReportChart.Setup(x => x.SetCompanyIdsAndReportPeriod(It.IsAny<NpsReportRequest>())).Returns(true);
            _mockNpsReportChart.Setup(x => x.GetNpsScoreChartData(It.IsAny<NpsReportRequest>())).Returns(GetNpsReportResponse());

            //Act
            var actual = _target.GetNpsScoreChartData(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.NpsScore.HasItem());
            Assert.AreEqual(4, actual.NpsScore.Count);
            Assert.IsTrue(actual.Years.HasItem());
            Assert.AreEqual(4, actual.Years.Count);
            Assert.IsFalse(actual.PreviousYearNpsScore.HasItem());
            _mockNpsReportChart.Verify(x => x.GetNpsScoreChartData(It.IsAny<NpsReportRequest>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method for getting chart monthly data
        /// Expectation: Result should not be null
        /// </summary>
        [TestMethod]
        public void GetNpsScoreChartDataMonthlyPeriodTest()
        {
            //Arrange
            var request = NpsReportRequest;
            request.ReportPeriod = ReportPeriod.Month;
            _mockNpsReportChart.Setup(x => x.SetCompanyIdsAndReportPeriod(It.IsAny<NpsReportRequest>())).Returns(true);
            _mockNpsReportChart.Setup(x => x.GetNpsScoreChartData(It.IsAny<NpsReportRequest>())).Returns(GetNpsReportResponse());

            //Act
            var actual = _target.GetNpsScoreChartData(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.NpsScore.HasItem());
            Assert.AreEqual(4, actual.NpsScore.Count);
            Assert.IsTrue(actual.Years.HasItem());
            Assert.AreEqual(4, actual.Years.Count);
            Assert.IsFalse(actual.PreviousYearNpsScore.HasItem());
            _mockNpsReportChart.Verify(x => x.GetNpsScoreChartData(It.IsAny<NpsReportRequest>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method for getting chart yearly data
        /// Expectation: Result should not be null
        /// </summary>
        [TestMethod]
        public void GetNpsScoreChartDataYearlyPeriodTest()
        {
            //Arrange
            var request = NpsReportRequest;
            request.ReportPeriod = ReportPeriod.Year;
            _mockNpsReportChart.Setup(x => x.SetCompanyIdsAndReportPeriod(It.IsAny<NpsReportRequest>())).Returns(true);
            _mockNpsReportChart.Setup(x => x.GetNpsScoreChartData(It.IsAny<NpsReportRequest>())).Returns(GetNpsReportResponse());

            //Act
            var actual = _target.GetNpsScoreChartData(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.NpsScore.HasItem());
            Assert.AreEqual(4, actual.NpsScore.Count);
            Assert.IsTrue(actual.Years.HasItem());
            Assert.AreEqual(4, actual.Years.Count);
            Assert.IsFalse(actual.PreviousYearNpsScore.HasItem());
            _mockNpsReportChart.Verify(x => x.GetNpsScoreChartData(It.IsAny<NpsReportRequest>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method for getting chart null company data
        /// Expectation: Result should not be null 
        /// </summary>
        [TestMethod]
        public void GetNpsScoreChartDataNullCompanyTest()
        {
            //Arrange
            var request = NpsReportRequest;
            request.CompanyIds.Clear();
            _mockNpsReportChart.Setup(x => x.SetCompanyIdsAndReportPeriod(It.IsAny<NpsReportRequest>())).Returns(true);
            _mockNpsReportChart.Setup(x => x.GetNpsScoreChartData(It.IsAny<NpsReportRequest>())).Returns(GetNpsReportResponse());

            //Act
            var actual = _target.GetNpsScoreChartData(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.NpsScore.HasItem());
            Assert.AreEqual(4, actual.NpsScore.Count);
            Assert.IsTrue(actual.Years.HasItem());
            Assert.AreEqual(4, actual.Years.Count);
            Assert.IsFalse(actual.PreviousYearNpsScore.HasItem());
            _mockNpsReportChart.Verify(x => x.GetNpsScoreChartData(It.IsAny<NpsReportRequest>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method for getting chart data with customer segment.
        /// Expectation: Result should not be null
        /// </summary>
        [TestMethod]
        public void GetNpsScoreChartDataWithCustomerSegmentTest()
        {
            //Arrange
            var request = NpsReportRequest;
            request.CompanyIds.AddRange(new List<int> { 1, 2, 3 });
            request.CustomerSegmentIds.AddRange(new List<long> { 1, 2, 3 });
            request.CustomerSegmentUnitIds.Clear();
            _mockNpsReportChart.Setup(x => x.SetCompanyIdsAndReportPeriod(It.IsAny<NpsReportRequest>())).Returns(true);
            _mockNpsReportChart.Setup(x => x.GetNpsScoreChartData(It.IsAny<NpsReportRequest>())).Returns(GetNpsReportResponse());

            //Act
            var actual = _target.GetNpsScoreChartData(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.NpsScore.HasItem());
            Assert.AreEqual(4, actual.NpsScore.Count);
            Assert.IsTrue(actual.Years.HasItem());
            Assert.AreEqual(4, actual.Years.Count);
            Assert.IsFalse(actual.PreviousYearNpsScore.HasItem());
            _mockNpsReportChart.Verify(x => x.GetNpsScoreChartData(It.IsAny<NpsReportRequest>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method for getting chart data with customer segment unit.
        /// Expectation: Result should not be null
        /// </summary>
        [TestMethod]
        public void GetNpsScoreChartDataWithCustomerSegmentUnitTest()
        {
            //Arrange
            var request = NpsReportRequest;
            request.CompanyIds.AddRange(new List<int> { 1, 2, 3 });
            request.CustomerSegmentIds.Clear();
            request.CustomerSegmentUnitIds.AddRange(new List<long> { 1, 2, 3 });
            _mockNpsReportChart.Setup(x => x.SetCompanyIdsAndReportPeriod(It.IsAny<NpsReportRequest>())).Returns(true);
            _mockNpsReportChart.Setup(x => x.GetNpsScoreChartData(It.IsAny<NpsReportRequest>())).Returns(GetNpsReportResponse());

            //Act
            var actual = _target.GetNpsScoreChartData(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.NpsScore.HasItem());
            Assert.AreEqual(4, actual.NpsScore.Count);
            Assert.IsTrue(actual.Years.HasItem());
            Assert.AreEqual(4, actual.Years.Count);
            Assert.IsFalse(actual.PreviousYearNpsScore.HasItem());
            _mockNpsReportChart.Verify(x => x.GetNpsScoreChartData(It.IsAny<NpsReportRequest>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method for getting chart data with customer segment when no company found.
        /// Expectation: Result should not be null
        /// </summary>
        [TestMethod]
        public void GetNpsScoreChartDataWithCustomerSegmentNoCompanyFoundTest()
        {
            //Arrange
            var request = NpsReportRequest;
            request.CompanyIds.Clear();
            request.CustomerSegmentIds.AddRange(new List<long> { 1, 2, 3 });
            request.CustomerSegmentUnitIds.Clear();
            _mockNpsReportChart.Setup(x => x.SetCompanyIdsAndReportPeriod(It.IsAny<NpsReportRequest>())).Returns(false);

            //Act
            var actual = _target.GetNpsScoreChartData(request);

            //Assert
            Assert.IsNull(actual);
            _mockNpsReportChart.Verify(x => x.GetNpsScoreChartData(It.IsAny<NpsReportRequest>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test method for getting previous year chart data
        /// Expectation: Result should not be null
        /// </summary>
        [TestMethod]
        public void GetPreviousYearChartDataTest()
        {
            //Arrange
            var request = NpsReportRequest;
            request.ReportOption = SearchReportGroup.PreviousYear;
            _mockNpsReportChart.Setup(x => x.SetCompanyIdsAndReportPeriod(It.IsAny<NpsReportRequest>())).Returns(true);
            _mockNpsReportChart.Setup(x => x.GetNpsScoreChartData(It.IsAny<NpsReportRequest>())).Returns(NpsReportResponsePreviousYearChartData);

            //Act
            var actual = _target.GetNpsScoreChartData(NpsReportRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.NpsScore.HasItem());
            Assert.AreEqual(4, actual.NpsScore.Count);
            Assert.IsTrue(actual.Years.HasItem());
            Assert.AreEqual(4, actual.Years.Count);
            Assert.IsTrue(actual.PreviousYearNpsScore.HasItem());
            Assert.AreEqual(4, actual.PreviousYearNpsScore.Count);
            _mockNpsReportChart.Verify(x => x.GetNpsScoreChartData(It.IsAny<NpsReportRequest>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method for getting driver chart data
        /// Expectation: Result should not be null
        /// </summary>
        [TestMethod]
        public void GetNpsDriverChartDataTest()
        {
            //Arrange
            _mockNpsReportChart.Setup(x => x.SetCompanyIdsAndReportPeriod(It.IsAny<NpsReportRequest>())).Returns(true);
            _mockNpsReportChart.Setup(x => x.GetNpsDriversChart(It.IsAny<NpsReportRequest>())).Returns(GetNpsReportResponse()).Verifiable();

            //Act
            var actual = _target.GetNpsDriversChart(NpsReportRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.NpsDrivers.HasItem());
            Assert.AreEqual(4, actual.NpsDrivers.Count);
            _mockNpsReportChart.Verify(x => x.GetNpsDriversChart(It.IsAny<NpsReportRequest>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method for getting driver chart data where request is null
        /// Expectation: Result should not be null and response as expected.
        /// </summary>
        [TestMethod]
        public void GetNpsDriverChartDataNullTest()
        {
            //Act
            var actual = _target.GetNpsDriversChart(null);

            //Assert
            Assert.IsNull(actual);
            _mockNpsReportChart.Verify(x => x.GetNpsDriversChart (It.IsAny<NpsReportRequest>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test method for getting driver chart null company data
        /// Expectation: Result should not be null 
        /// </summary>
        [TestMethod]
        public void GetNpsDriverChartDataNullCompanyTest()
        {
            //Arrange
            var request = NpsReportRequest;
            request.CompanyIds.Clear();
            _mockNpsReportChart.Setup(x => x.SetCompanyIdsAndReportPeriod(It.IsAny<NpsReportRequest>())).Returns(true);
            _mockNpsReportChart.Setup(x => x.GetNpsDriversChart(It.IsAny<NpsReportRequest>())).Returns(GetNpsReportResponse());

            //Act
            var actual = _target.GetNpsDriversChart(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.NpsDrivers.HasItem());
            Assert.AreEqual(4, actual.NpsDrivers.Count);
            _mockNpsReportChart.Verify(x => x.GetNpsDriversChart(It.IsAny<NpsReportRequest>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method for getting driver chart data with customer segment.
        /// Expectation: Result should not be null
        /// </summary>
        [TestMethod]
        public void GetNpsDriverChartDataWithCustomerSegmentTest()
        {
            //Arrange
            var request = NpsReportRequest;
            request.CompanyIds.AddRange(new List<int> { 1, 2, 3 });
            request.CustomerSegmentIds.AddRange(new List<long> { 1, 2, 3 });
            request.CustomerSegmentUnitIds.Clear();
            _mockNpsReportChart.Setup(x => x.SetCompanyIdsAndReportPeriod(It.IsAny<NpsReportRequest>())).Returns(true);
            _mockNpsReportChart.Setup(x => x.GetNpsDriversChart(It.IsAny<NpsReportRequest>())).Returns(GetNpsReportResponse());

            //Act
            var actual = _target.GetNpsDriversChart(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.NpsDrivers.HasItem());
            Assert.AreEqual(4, actual.NpsDrivers.Count);
            _mockNpsReportChart.Verify(x => x.GetNpsDriversChart(It.IsAny<NpsReportRequest>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method for getting driver chart data with customer segment unit.
        /// Expectation: Result should not be null
        /// </summary>
        [TestMethod]
        public void GetNpsDriverChartDataWithCustomerSegmentUnitTest()
        {
            //Arrange
            var request = NpsReportRequest;
            request.CompanyIds.AddRange(new List<int> { 1, 2, 3 });
            request.CustomerSegmentIds.Clear();
            request.CustomerSegmentUnitIds.AddRange(new List<long> { 1, 2, 3 });
            _mockNpsReportChart.Setup(x => x.SetCompanyIdsAndReportPeriod(It.IsAny<NpsReportRequest>())).Returns(true);
            _mockNpsReportChart.Setup(x => x.GetNpsDriversChart(It.IsAny<NpsReportRequest>())).Returns(GetNpsReportResponse());

            //Act
            var actual = _target.GetNpsDriversChart(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.NpsDrivers.HasItem());
            Assert.AreEqual(4, actual.NpsDrivers.Count);
            _mockNpsReportChart.Verify(x => x.GetNpsDriversChart(It.IsAny<NpsReportRequest>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method for getting driver chart data with customer segment when no company found.
        /// Expectation: Result should be null
        /// </summary>
        [TestMethod]
        public void GetNpsDriverChartDataWithCustomerSegmentNoCompanyFoundTest()
        {
            //Arrange
            var request = NpsReportRequest;
            request.CompanyIds.Clear();
            request.CustomerSegmentIds.AddRange(new List<long> { 1, 2, 3 });
            request.CustomerSegmentUnitIds.Clear();
            _mockNpsReportChart.Setup(x => x.SetCompanyIdsAndReportPeriod(It.IsAny<NpsReportRequest>())).Returns(false);

            //Act
            var actual = _target.GetNpsDriversChart(request);

            //Assert
            Assert.IsNull(actual);
            _mockNpsReportChart.Verify(x => x.GetNpsDriversChart(It.IsAny<NpsReportRequest>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test method for getting nps usage chart data
        /// Expectation: Result should not be null
        /// </summary>
        [TestMethod]
        public void GetNpsUsageTypeChartDataTest()
        {
            //Arrange
            _mockNpsReportChart.Setup(x => x.SetCompanyIdsAndReportPeriod(It.IsAny<NpsReportRequest>())).Returns(true);
            _mockNpsReportChart.Setup(x => x.GetNpsUsageTypeChart(It.IsAny<NpsReportRequest>())).Returns(GetNpsUsageTypeReportResponse());

            //Act
            var actual = _target.GetNpsUsageTypeChart(NpsReportRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.NpsUsageType.HasItem());
            Assert.AreEqual(3, actual.NpsUsageType.Count);
            Assert.IsTrue(actual.Years.HasItem());
            Assert.AreEqual(4, actual.Years.Count);
            Assert.IsFalse(actual.PreviousYearNpsUsageType.HasItem());
            _mockNpsReportChart.Verify(x => x.GetNpsUsageTypeChart(It.IsAny<NpsReportRequest>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method for getting nps usage chart data where request is null
        /// Expectation: Result should not be null and response as expected.
        /// </summary>
        [TestMethod]
        public void GetNpsUsageTypeChartDataNullTest()
        {
            //Act
            var actual = _target.GetNpsUsageTypeChart(null);

            //Assert
            Assert.IsNull(actual);
            _mockNpsReportChart.Verify(x => x.GetNpsUsageTypeChart(It.IsAny<NpsReportRequest>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test method for getting nps usage type chart Quarterly data
        /// Expectation: Result should not be null
        /// </summary>
        [TestMethod]
        public void GetNpsUsageTypeChartDataQuarterlyPeriodTest()
        {
            //Arrange
            var request = NpsReportRequest;
            request.ReportPeriod = ReportPeriod.Quarter;
            _mockNpsReportChart.Setup(x => x.SetCompanyIdsAndReportPeriod(It.IsAny<NpsReportRequest>())).Returns(true);
            _mockNpsReportChart.Setup(x => x.GetNpsUsageTypeChart(It.IsAny<NpsReportRequest>())).Returns(GetNpsUsageTypeReportResponse());

            //Act
            var actual = _target.GetNpsUsageTypeChart(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.NpsUsageType.HasItem());
            Assert.AreEqual(3, actual.NpsUsageType.Count);
            Assert.IsTrue(actual.Years.HasItem());
            Assert.AreEqual(4, actual.Years.Count);
            Assert.IsFalse(actual.PreviousYearNpsUsageType.HasItem());
            _mockNpsReportChart.Verify(x => x.GetNpsUsageTypeChart(It.IsAny<NpsReportRequest>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method for getting usage type chart monthly data
        /// Expectation: Result should not be null
        /// </summary>
        [TestMethod]
        public void GetNpsUsageTypeChartDataMonthlyPeriodTest()
        {
            //Arrange
            var request = NpsReportRequest;
            request.ReportPeriod = ReportPeriod.Month;
            _mockNpsReportChart.Setup(x => x.SetCompanyIdsAndReportPeriod(It.IsAny<NpsReportRequest>())).Returns(true);
            _mockNpsReportChart.Setup(x => x.GetNpsUsageTypeChart(It.IsAny<NpsReportRequest>())).Returns(GetNpsUsageTypeReportResponse());

            //Act
            var actual = _target.GetNpsUsageTypeChart(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.NpsUsageType.HasItem());
            Assert.AreEqual(3, actual.NpsUsageType.Count);
            Assert.IsTrue(actual.Years.HasItem());
            Assert.AreEqual(4, actual.Years.Count);
            Assert.IsFalse(actual.PreviousYearNpsUsageType.HasItem());
            _mockNpsReportChart.Verify(x => x.GetNpsUsageTypeChart(It.IsAny<NpsReportRequest>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method for getting nps usage type chart yearly data
        /// Expectation: Result should not be null
        /// </summary>
        [TestMethod]
        public void GetNpsUsageTypeChartDataYearlyPeriodTest()
        {
            //Arrange
            var request = NpsReportRequest;
            request.ReportPeriod = ReportPeriod.Year;
            _mockNpsReportChart.Setup(x => x.SetCompanyIdsAndReportPeriod(It.IsAny<NpsReportRequest>())).Returns(true);
            _mockNpsReportChart.Setup(x => x.GetNpsUsageTypeChart(It.IsAny<NpsReportRequest>())).Returns(GetNpsUsageTypeReportResponse());

            //Act
            var actual = _target.GetNpsUsageTypeChart(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.NpsUsageType.HasItem());
            Assert.AreEqual(3, actual.NpsUsageType.Count);
            Assert.IsTrue(actual.Years.HasItem());
            Assert.AreEqual(4, actual.Years.Count);
            Assert.IsFalse(actual.PreviousYearNpsUsageType.HasItem());
            _mockNpsReportChart.Verify(x => x.GetNpsUsageTypeChart(It.IsAny<NpsReportRequest>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method for getting nps usage type chart null company data
        /// Expectation: Result should not be null 
        /// </summary>
        [TestMethod]
        public void GetNpsUsageTypeChartDataNullCompanyTest()
        {
            //Arrange
            var request = NpsReportRequest;
            request.CompanyIds.Clear();
            _mockNpsReportChart.Setup(x => x.SetCompanyIdsAndReportPeriod(It.IsAny<NpsReportRequest>())).Returns(true);
            _mockNpsReportChart.Setup(x => x.GetNpsUsageTypeChart(It.IsAny<NpsReportRequest>())).Returns(GetNpsUsageTypeReportResponse());

            //Act
            var actual = _target.GetNpsUsageTypeChart(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.NpsUsageType.HasItem());
            Assert.AreEqual(3, actual.NpsUsageType.Count);
            Assert.IsTrue(actual.Years.HasItem());
            Assert.AreEqual(4, actual.Years.Count);
            Assert.IsFalse(actual.PreviousYearNpsUsageType.HasItem());
            _mockNpsReportChart.Verify(x => x.GetNpsUsageTypeChart(It.IsAny<NpsReportRequest>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method for getting usage type chart data with customer segment.
        /// Expectation: Result should not be null
        /// </summary>
        [TestMethod]
        public void GetNpsUsageTypeChartDataWithCustomerSegmentTest()
        {
            //Arrange
            var request = NpsReportRequest;
            request.CompanyIds.AddRange(new List<int> { 1, 2, 3 });
            request.CustomerSegmentIds.AddRange(new List<long> { 1, 2, 3 });
            request.CustomerSegmentUnitIds.Clear();
            _mockNpsReportChart.Setup(x => x.SetCompanyIdsAndReportPeriod(It.IsAny<NpsReportRequest>())).Returns(true);
            _mockNpsReportChart.Setup(x => x.GetNpsUsageTypeChart(It.IsAny<NpsReportRequest>())).Returns(GetNpsUsageTypeReportResponse());

            //Act
            var actual = _target.GetNpsUsageTypeChart(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.NpsUsageType.HasItem());
            Assert.AreEqual(3, actual.NpsUsageType.Count);
            Assert.IsTrue(actual.Years.HasItem());
            Assert.AreEqual(4, actual.Years.Count);
            Assert.IsFalse(actual.PreviousYearNpsUsageType.HasItem());
            _mockNpsReportChart.Verify(x => x.GetNpsUsageTypeChart(It.IsAny<NpsReportRequest>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method for getting usage type chart data with customer segment unit.
        /// Expectation: Result should not be null
        /// </summary>
        [TestMethod]
        public void GetNpsUsageTypeChartDataWithCustomerSegmentUnitTest()
        {
            //Arrange
            var request = NpsReportRequest;
            request.CompanyIds.AddRange(new List<int> { 1, 2, 3 });
            request.CustomerSegmentIds.Clear();
            request.CustomerSegmentUnitIds.AddRange(new List<long> { 1, 2, 3 });
            _mockNpsReportChart.Setup(x => x.SetCompanyIdsAndReportPeriod(It.IsAny<NpsReportRequest>())).Returns(true);
            _mockNpsReportChart.Setup(x => x.GetNpsUsageTypeChart(It.IsAny<NpsReportRequest>())).Returns(GetNpsUsageTypeReportResponse());

            //Act
            var actual = _target.GetNpsUsageTypeChart(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.NpsUsageType.HasItem());
            Assert.AreEqual(3, actual.NpsUsageType.Count);
            Assert.IsTrue(actual.Years.HasItem());
            Assert.AreEqual(4, actual.Years.Count);
            Assert.IsFalse(actual.PreviousYearNpsUsageType.HasItem());
            _mockNpsReportChart.Verify(x => x.GetNpsUsageTypeChart(It.IsAny<NpsReportRequest>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method for getting nps usage type chart data with customer segment when no company found.
        /// Expectation: Result should not be null
        /// </summary>
        [TestMethod]
        public void GetNpsUsageTypeChartDataWithCustomerSegmentNoCompanyFoundTest()
        {
            //Arrange
            var request = NpsReportRequest;
            request.CompanyIds.Clear();
            request.CustomerSegmentIds.AddRange(new List<long> { 1, 2, 3 });
            request.CustomerSegmentUnitIds.Clear();
            _mockNpsReportChart.Setup(x => x.SetCompanyIdsAndReportPeriod(It.IsAny<NpsReportRequest>())).Returns(false);

            //Act
            var actual = _target.GetNpsUsageTypeChart(request);

            //Assert
            Assert.IsNull(actual);
            _mockNpsReportChart.Verify(x => x.GetNpsUsageTypeChart(It.IsAny<NpsReportRequest>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test method for getting previous year chart data
        /// Expectation: Result should not be null
        /// </summary>
        [TestMethod]
        public void GetPreviousYearChartDataForNpsUsageTypeTest()
        {
            //Arrange
            var request = NpsReportRequest;
            request.ReportOption = SearchReportGroup.PreviousYear;
            _mockNpsReportChart.Setup(x => x.SetCompanyIdsAndReportPeriod(It.IsAny<NpsReportRequest>())).Returns(true);
            _mockNpsReportChart.Setup(x => x.GetNpsUsageTypeChart(It.IsAny<NpsReportRequest>())).Returns(GetNpsUsageTypeReportPreviousYearResponse());

            //Act
            var actual = _target.GetNpsUsageTypeChart(NpsReportRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.NpsUsageType.HasItem());
            Assert.AreEqual(3, actual.NpsUsageType.Count);
            Assert.IsTrue(actual.Years.HasItem());
            Assert.AreEqual(4, actual.Years.Count);
            Assert.IsTrue(actual.PreviousYearNpsUsageType.HasItem());
            Assert.AreEqual(3, actual.PreviousYearNpsUsageType.Count);
            _mockNpsReportChart.Verify(x => x.GetNpsUsageTypeChart(It.IsAny<NpsReportRequest>()), Times.Once);
        }

        #endregion

        #region TestData

        /// <summary>
        /// Gets the Nps report response.
        /// </summary>
        /// <returns>
        /// The Nps report response.
        /// </returns>
        private static NpsReportResponse GetNpsReportResponse()
        {
            var npsReportResponse = new NpsReportResponse();
            npsReportResponse.NpsScore.AddRange(NpsScore);
            npsReportResponse.Years.AddRange(Years);
            npsReportResponse.NpsDrivers.AddRange(NpsDrivers);
            return npsReportResponse;
        }

        /// <summary>
        /// Gets the Nps report response previous year chart data.
        /// </summary>
        /// <value>
        /// The Nps report response previous year chart data.
        /// </value>
        private static NpsReportResponse NpsReportResponsePreviousYearChartData
        {
            get
            {
                var npsReportResponse = new NpsReportResponse();
                npsReportResponse.NpsScore.AddRange(NpsScore);
                npsReportResponse.PreviousYearNpsScore.AddRange(PreviousYearNpsScore);
                npsReportResponse.Years.AddRange(Years);
                return npsReportResponse;
            }
        }

        /// <summary>
        /// Gets the chart data.
        /// </summary>
        /// <value>
        /// The chart data.
        /// </value>
        public static ICollection<NpsReportChartData> NpsScore => new List<NpsReportChartData>
        {
            new NpsReportChartData { Year ="2023-3", Score = 3 },
            new NpsReportChartData { Year ="2023-2", Score = 5 },
            new NpsReportChartData { Year ="2023-4", Score = 8 },
            new NpsReportChartData { Year ="2023-5", Score = 15 }
        };

        /// <summary>
        /// Gets the previous year chart data.
        /// </summary>
        /// <value>
        /// The previous year chart data.
        /// </value>
        public static ICollection<NpsReportChartData> PreviousYearNpsScore => new List<NpsReportChartData>
        {
            new NpsReportChartData { Year ="2022-4", Score = 1 },
            new NpsReportChartData { Year ="2022-2", Score = 0 },
            new NpsReportChartData { Year ="2022-3", Score = 3 },
            new NpsReportChartData { Year ="2022-5", Score = 1 }
        };

        /// <summary>
        /// Gets the years.
        /// </summary>
        /// <value>
        /// The years.
        /// </value>
        private static ICollection<string> Years => new List<string> { "2023-02", "2023-03", "2023-04", "2023-05" };

        /// <summary>
        /// Gets the get Nps report request.
        /// </summary>
        /// <value>
        /// The get Nps report request.
        /// </value>
        public static NpsReportRequest NpsReportRequest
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
        /// Gets the NPS drivers.
        /// </summary>
        /// <value>
        /// The NPS drivers.
        /// </value>
        public static ICollection<NpsReportChartData> NpsDrivers => new List<NpsReportChartData>
        {
            new NpsReportChartData { DriverCode ="OVERALL_EXPERIENCE", Count = 2 },
            new NpsReportChartData { DriverCode ="ACTIVATION_OTHERS", Count = 1 },
            new NpsReportChartData { DriverCode ="PRODUCT_EXPERIENCE_ALERT_USAGE", Count = 3 },
            new NpsReportChartData { DriverCode ="PRODUCT", Count = 1 }
        };

        /// <summary>
        /// Gets the type of the NPS usage.
        /// </summary>
        /// <value>
        /// The type of the NPS usage.
        /// </value>
        public static ICollection<NpsReportChartData> NpsUsageTypes => new List<NpsReportChartData>
        {
            new NpsReportChartData { Year ="2023-3", UsageType = NpsUsageType.First, Count=11 },
            new NpsReportChartData { Year ="2023-2", UsageType = NpsUsageType.Intermediate, Count=2 },
            new NpsReportChartData { Year ="2023-4", UsageType = NpsUsageType.Mature, Count=5 },
        };

        /// <summary>
        /// Gets the previous year NPS usage types.
        /// </summary>
        /// <value>
        /// The previous year NPS usage types.
        /// </value>
        public static ICollection<NpsReportChartData> PreviousYearNpsUsageTypes => new List<NpsReportChartData>
        {
            new NpsReportChartData { Year ="2022-3", UsageType = NpsUsageType.First, Count=7 },
            new NpsReportChartData { Year ="2022-2", UsageType = NpsUsageType.Intermediate, Count=0 },
            new NpsReportChartData { Year ="2022-4", UsageType = NpsUsageType.Mature, Count=2 },
        };

        /// <summary>
        /// Gets the NPS usage type report response.
        /// </summary>
        /// <returns>
        /// Returns NPS usage type report response
        /// </returns>
        private static NpsUsageTypeReportResponse GetNpsUsageTypeReportResponse()
        {
            var npsUsageTypeReportResponse = new NpsUsageTypeReportResponse();
            npsUsageTypeReportResponse.NpsUsageType.AddRange(NpsUsageTypes);
            npsUsageTypeReportResponse.Years.AddRange(Years);
            return npsUsageTypeReportResponse;
        }

        /// <summary>
        /// Gets the NPS usage type report previous year response.
        /// </summary>
        /// <returns>
        /// Returns NPS usage type report response
        /// </returns>
        private static NpsUsageTypeReportResponse GetNpsUsageTypeReportPreviousYearResponse()
        {
            var npsUsageTypeReportResponse = new NpsUsageTypeReportResponse();
            npsUsageTypeReportResponse.NpsUsageType.AddRange(NpsUsageTypes);
            npsUsageTypeReportResponse.Years.AddRange(Years);
            npsUsageTypeReportResponse.PreviousYearNpsUsageType.AddRange(PreviousYearNpsUsageTypes);
            return npsUsageTypeReportResponse;
        }

        #endregion
    }
}
