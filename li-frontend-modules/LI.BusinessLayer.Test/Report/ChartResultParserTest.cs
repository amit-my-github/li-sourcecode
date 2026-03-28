using LI.BusinessLayer.Report;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.Report;
using LI.Core.Extensions;
using LI.SolrClient.Results;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;

namespace LI.BusinessLayer.Test.Report
{
    /// <summary>
    /// Chart result parser test class
    /// </summary>
    [TestClass]
    public class ChartResultParserTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IChartResultParser _target;

        /// <summary>
        /// The mock empty facet filler
        /// </summary>
        private Mock<IEmptyFacetFiller> _mockEmptyFacetFiller;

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
            _mockEmptyFacetFiller = new Mock<IEmptyFacetFiller>();
            _target = new ChartResultParser("LI", _mockEmptyFacetFiller.Object)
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

        #region Method

        /// <summary>
        /// Scenario: Test method of parsing the data for chart 
        /// Expectation: Result should not be null and should return data for chart
        /// </summary>
        [TestMethod]
        public void ParseTest()
        {
            //Arrange
            _mockEmptyFacetFiller.Setup(x => x.FillEmptySubFacets(It.IsAny<FillEmptyFacetRequest>())).Returns(ReportTestData.EmptyFacets);
            _mockEmptyFacetFiller.Setup(x => x.RefillFacets(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<Dictionary<string, JsonFacet>>(), It.IsAny<Dictionary<string, int>>(), It.IsAny<Dictionary<string, int>>(), It.IsAny<string>())).Returns(ReportTestData.RefillFacets);

            //Act
            var actual = _target.Parse(ReportTestData.YearlyResult, ReportTestData.ReportRequest);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test method of parsing weekly the data for chart 
        /// Expectation: Result should not be null and should return data for chart
        /// </summary>
        [TestMethod]
        public void ParseWeeklyTest()
        {
            //Arrange
            _mockEmptyFacetFiller.Setup(x => x.FillEmptySubFacets(It.IsAny<FillEmptyFacetRequest>())).Returns(ReportTestData.EmptyFacets);
            _mockEmptyFacetFiller.Setup(x => x.RefillFacets(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<Dictionary<string, JsonFacet>>(), It.IsAny<Dictionary<string, int>>(), It.IsAny<Dictionary<string, int>>(), It.IsAny<string>())).Returns(ReportTestData.RefillFacets);

            //Act
            var actual = _target.Parse(ReportTestData.WeekResult, ReportTestData.ReportRequestWeekly);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test method of parsing weekly the data without subfacet for chart 
        /// Expectation: Result should not be null and should return data for chart
        /// </summary>
        [TestMethod]
        public void ParseWeeklyWithoutSubFacetTest()
        {
            //Arrange
            _mockEmptyFacetFiller.Setup(x => x.FillEmptySubFacets(It.IsAny<FillEmptyFacetRequest>())).Returns(ReportTestData.EmptyFacets);

            //Act
            var actual = _target.Parse(ReportTestData.FacetResultWithoutSubFacet, ReportTestData.ReportRequestQuarterly);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test method of parsing data where bucket is null for chart 
        /// Expectation: Result should not be null and should return data for chart
        /// </summary>
        [TestMethod]
        public void ParseNullBucketDataTest()
        {
            //Arrange
            _mockEmptyFacetFiller.Setup(x => x.FillEmptySubFacets(It.IsAny<FillEmptyFacetRequest>())).Returns(ReportTestData.EmptyFacets);
            _mockEmptyFacetFiller.Setup(x => x.RefillFacets(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<Dictionary<string, JsonFacet>>(), It.IsAny<Dictionary<string, int>>(), It.IsAny<Dictionary<string, int>>(), It.IsAny<string>())).Returns(ReportTestData.RefillFacets);

            //Act
            var actual = _target.Parse(ReportTestData.FacetWithoutBucketResult, ReportTestData.ReportRequestWeekly);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test method of parsing monthly start year the data for chart 
        /// Expectation: Result should not be null and should return data for chart
        /// </summary>
        [TestMethod]
        public void ParseMonthlyStartYearTest()
        {
            //Arrange
            _mockEmptyFacetFiller.Setup(x => x.FillEmptySubFacets(It.IsAny<FillEmptyFacetRequest>())).Returns(ReportTestData.EmptyFacets);
            _mockEmptyFacetFiller.Setup(x => x.RefillFacets(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<Dictionary<string, JsonFacet>>(), It.IsAny<Dictionary<string, int>>(), It.IsAny<Dictionary<string, int>>(), It.IsAny<string>())).Returns(ReportTestData.RefillFacets);

            //Act
            var actual = _target.Parse(ReportTestData.MonthResult, ReportTestData.ReportRequestMonthly);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test method of parsing monthly end year the data for chart 
        /// Expectation: Result should not be null and should return data for chart
        /// </summary>
        [TestMethod]
        public void ParseMonthlyEndYearTest()
        {
            //Arrange
            _mockEmptyFacetFiller.Setup(x => x.FillEmptySubFacets(It.IsAny<FillEmptyFacetRequest>())).Returns(ReportTestData.EmptyFacets);
            _mockEmptyFacetFiller.Setup(x => x.RefillFacets(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<Dictionary<string, JsonFacet>>(), It.IsAny<Dictionary<string, int>>(), It.IsAny<Dictionary<string, int>>(), It.IsAny<string>())).Returns(ReportTestData.RefillFacets);

            //Act
            var actual = _target.Parse(ReportTestData.MonthResult, ReportTestData.ReportRequestMonthly);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test method of parsing quarter the data for chart 
        /// Expectation: Result should not be null and should return data for chart
        /// </summary>
        [TestMethod]
        public void ParseQuarterTest()
        {
            //Arrange
            _mockEmptyFacetFiller.Setup(x => x.FillEmptySubFacets(It.IsAny<FillEmptyFacetRequest>())).Returns(ReportTestData.EmptyFacets);
            _mockEmptyFacetFiller.Setup(x => x.RefillFacets(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<Dictionary<string, JsonFacet>>(), It.IsAny<Dictionary<string, int>>(), It.IsAny<Dictionary<string, int>>(), It.IsAny<string>())).Returns(ReportTestData.RefillFacets);

            //Act
            var actual = _target.Parse(ReportTestData.QuarterlyResult, ReportTestData.ReportRequestQuarterly);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test method of parsing the data for chart when result null
        /// Expectation: Result should be null 
        /// </summary>
        [TestMethod]
        public void ParseNullTest()
        {
            //Arrange
            _mockEmptyFacetFiller.Setup(x => x.FillEmptySubFacets(It.IsAny<FillEmptyFacetRequest>())).Returns(ReportTestData.EmptyFacets);

            //Act
            var actual = _target.Parse(null, ReportTestData.ReportRequest);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test method with null request.
        /// Expectation: Result should be null.
        /// </summary>
        [TestMethod]
        public void ParseForNullRequestTest()
        {
            //Act
            var actual = _target.Parse(ReportTestData.QuarterlyResult, null);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test method of parsing drill down the data for chart 
        /// Expectation: Result should not be null and should return data for chart
        /// </summary>
        [TestMethod]
        public void ParseDrilldownTest()
        {
            //Act
            var actual = _target.ParseDrilldown(ReportTestData.QuarterResult, "Quarter");

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test method of parsing drill down the data for chart 
        /// Expectation: Result should be null
        /// </summary>
        [TestMethod]
        public void ParseDrilldownNullTest()
        {
            //Act
            var actual = _target.ParseDrilldown(null, "Quarter");

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test method of parsing source usage the data for chart 
        /// Expectation: Result should not be null and should return data for chart
        /// </summary>
        [TestMethod]
        public void ParseSourceUsageTest()
        {
            //Arrange
            _mockEmptyFacetFiller.Setup(x => x.FillEmptySubFacets(It.IsAny<FillEmptyFacetRequest>())).Returns(ReportTestData.EmptyFacets);
            _mockEmptyFacetFiller.Setup(x => x.RefillFacets(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<Dictionary<string, JsonFacet>>(), It.IsAny<Dictionary<string, int>>(), It.IsAny<Dictionary<string, int>>(), It.IsAny<string>())).Returns(ReportTestData.RefillFacets);

            //Act
            var actual = _target.ParseSourceUsage(ReportTestData.Result, ReportTestData.ReportRequest, false);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test method of parsing the data for chart when result null
        /// Expectation: Result should be null 
        /// </summary>
        [TestMethod]
        public void ParseSourceNullTest()
        {
            //Arrange
            _mockEmptyFacetFiller.Setup(x => x.FillEmptySubFacets(It.IsAny<FillEmptyFacetRequest>())).Returns(ReportTestData.EmptyFacets);

            //Act
            var actual = _target.ParseSourceUsage(null, ReportTestData.ReportRequest, false);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test method with null request.
        /// Expectation: Result should be null.
        /// </summary>
        [TestMethod]
        public void ParseSourceUsageForNullRequestTest()
        {
            //Act
            var actual = _target.ParseSourceUsage(ReportTestData.Result, null, false);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test method of parsing drill down of source usage the data for chart 
        /// Expectation: Result should not be null and should return data for chart
        /// </summary>
        [TestMethod]
        public void ParseSourceUsageDrilldownTest()
        {
            //Act
            var actual = _target.ParseSourceUsageDrilldown(ReportTestData.QuarterResult, "Quarter", false);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test method of parsing drill down of source usage the data for chart 
        /// Expectation: Result should not be null and should return data for chart
        /// </summary>
        [TestMethod]
        public void ParseSourceUsageDrilldownTest1()
        {
            //Act
            var actual = _target.ParseSourceUsageDrilldown(ReportTestData.QuarterResult, "Quarter", true);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(3, actual.Charts.Count);
            Assert.AreEqual(0, actual.PreviousYearChartData.Count);
            Assert.AreEqual(3, actual.UniqueUsers.Count);
            Assert.AreEqual(3, actual.Years.Count);
            Assert.AreEqual("QUARTER", actual.TotalSearchType);
            Assert.AreEqual(2, actual.Charts.ElementAt(0).Count);
            Assert.AreEqual(false, actual.Charts.ElementAt(0).Drilldown);
            Assert.AreEqual(3, actual.Charts.ElementAt(0).Level);
            Assert.AreEqual("2015-0", actual.Charts.ElementAt(0).Name);
            Assert.AreEqual(false, actual.UniqueUsers.ElementAt(0).Drilldown);
            Assert.AreEqual(3, actual.UniqueUsers.ElementAt(0).Level);
            Assert.AreEqual("2015-0", actual.UniqueUsers.ElementAt(0).Name);
            Assert.AreEqual("2015-0", actual.Years.ElementAt(0));
        }

        /// <summary>
        /// Scenario: Test method of parsing source usage weekly the data for chart 
        /// Expectation: Result should not be null and should return data for chart
        /// </summary>
        [TestMethod]
        public void ParseSourceUsageWeeklyTest()
        {
            //Arrange
            _mockEmptyFacetFiller.Setup(x => x.FillEmptySubFacets(It.IsAny<FillEmptyFacetRequest>())).Returns(ReportTestData.EmptyFacets);
            _mockEmptyFacetFiller.Setup(x => x.RefillFacets(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<Dictionary<string, JsonFacet>>(), It.IsAny<Dictionary<string, int>>(), It.IsAny<Dictionary<string, int>>(), It.IsAny<string>())).Returns(ReportTestData.RefillFacets);

            //Act
            var actual = _target.ParseSourceUsage(ReportTestData.WeeklyResult, ReportTestData.ReportRequestWeekly, false);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test method of parsing source usage monthly the data for chart 
        /// Expectation: Result should not be null and should return data for chart
        /// </summary>
        [TestMethod]
        public void ParseSourceUsageMonthlyTest()
        {
            //Arrange
            _mockEmptyFacetFiller.Setup(x => x.FillEmptySubFacets(It.IsAny<FillEmptyFacetRequest>())).Returns(ReportTestData.EmptyFacets);

            //Act
            var actual = _target.ParseSourceUsage(ReportTestData.MonthlyResult, ReportTestData.ReportRequestMonthly, false);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test method of parsing drill down of source usage the data for chart 
        /// Expectation: Result should be null
        /// </summary>
        [TestMethod]
        public void ParseSourceUsageDrilldownNullTest()
        {
            //Act
            var actual = _target.ParseSourceUsageDrilldown(null, "Quarter", false);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test method of parsing the data for chart 
        /// Expectation: Result should not be null and should return data for chart
        /// </summary>
        [TestMethod]
        public void ParseUserVisitTest()
        {
            //Arrange
            _mockEmptyFacetFiller.Setup(x => x.FillEmptySubFacets(It.IsAny<FillEmptyFacetRequest>())).Returns(ReportTestData.EmptyFacets);
            _mockEmptyFacetFiller.Setup(x => x.RefillFacets(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<Dictionary<string, JsonFacet>>(), It.IsAny<Dictionary<string, int>>(), It.IsAny<Dictionary<string, int>>(), It.IsAny<string>())).Returns(ReportTestData.RefillFacets);

            //Act
            var actual = _target.ParseUserVisit(ReportTestData.YearlyResult, ReportTestData.ReportRequest);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test method of parsing weekly the data for chart 
        /// Expectation: Result should not be null and should return data for chart
        /// </summary>
        [TestMethod]
        public void ParseWeeklyUserVisitTest()
        {
            //Arrange
            _mockEmptyFacetFiller.Setup(x => x.FillEmptySubFacets(It.IsAny<FillEmptyFacetRequest>())).Returns(ReportTestData.EmptyFacets);
            _mockEmptyFacetFiller.Setup(x => x.RefillFacets(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<Dictionary<string, JsonFacet>>(), It.IsAny<Dictionary<string, int>>(), It.IsAny<Dictionary<string, int>>(), It.IsAny<string>())).Returns(ReportTestData.RefillFacets);

            //Act
            var actual = _target.ParseUserVisit(ReportTestData.WeekResult, ReportTestData.ReportRequestWeekly);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test method of parsing weekly the data without subfacet for chart 
        /// Expectation: Result should not be null and should return data for chart
        /// </summary>
        [TestMethod]
        public void ParseWeeklyWithoutSubFacetUserVisitTest()
        {
            //Arrange
            _mockEmptyFacetFiller.Setup(x => x.FillEmptySubFacets(It.IsAny<FillEmptyFacetRequest>())).Returns(ReportTestData.EmptyFacets);

            //Act
            var actual = _target.ParseUserVisit(ReportTestData.FacetResultWithoutSubFacet, ReportTestData.ReportRequestQuarterly);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test method of parsing data where bucket is null for chart 
        /// Expectation: Result should not be null and should return data for chart
        /// </summary>
        [TestMethod]
        public void ParseNullBucketDataUserVisitTest()
        {
            //Arrange
            _mockEmptyFacetFiller.Setup(x => x.FillEmptySubFacets(It.IsAny<FillEmptyFacetRequest>())).Returns(ReportTestData.EmptyFacets);
            _mockEmptyFacetFiller.Setup(x => x.RefillFacets(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<Dictionary<string, JsonFacet>>(), It.IsAny<Dictionary<string, int>>(), It.IsAny<Dictionary<string, int>>(), It.IsAny<string>())).Returns(ReportTestData.RefillFacets);

            //Act
            var actual = _target.ParseUserVisit(ReportTestData.FacetWithoutBucketResult, ReportTestData.ReportRequestWeekly);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test method of parsing monthly start year the data for chart 
        /// Expectation: Result should not be null and should return data for chart
        /// </summary>
        [TestMethod]
        public void ParseMonthlyStartYearUserVisitTest()
        {
            //Arrange
            _mockEmptyFacetFiller.Setup(x => x.FillEmptySubFacets(It.IsAny<FillEmptyFacetRequest>())).Returns(ReportTestData.EmptyFacets);
            _mockEmptyFacetFiller.Setup(x => x.RefillFacets(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<Dictionary<string, JsonFacet>>(), It.IsAny<Dictionary<string, int>>(), It.IsAny<Dictionary<string, int>>(), It.IsAny<string>())).Returns(ReportTestData.RefillFacets);

            //Act
            var actual = _target.ParseUserVisit(ReportTestData.MonthResult, ReportTestData.ReportRequestMonthly);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test method of parsing monthly end year the data for chart 
        /// Expectation: Result should not be null and should return data for chart
        /// </summary>
        [TestMethod]
        public void ParseMonthlyEndYearUserVisitTest()
        {
            //Arrange
            _mockEmptyFacetFiller.Setup(x => x.FillEmptySubFacets(It.IsAny<FillEmptyFacetRequest>())).Returns(ReportTestData.EmptyFacets);
            _mockEmptyFacetFiller.Setup(x => x.RefillFacets(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<Dictionary<string, JsonFacet>>(), It.IsAny<Dictionary<string, int>>(), It.IsAny<Dictionary<string, int>>(), It.IsAny<string>())).Returns(ReportTestData.RefillFacets);

            //Act
            var actual = _target.ParseUserVisit(ReportTestData.MonthResult, ReportTestData.ReportRequestMonthly);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test method of parsing quarter the data for chart 
        /// Expectation: Result should not be null and should return data for chart
        /// </summary>
        [TestMethod]
        public void ParseQuarterUserVisitTest()
        {
            //Arrange
            _mockEmptyFacetFiller.Setup(x => x.FillEmptySubFacets(It.IsAny<FillEmptyFacetRequest>())).Returns(ReportTestData.EmptyFacets);
            _mockEmptyFacetFiller.Setup(x => x.RefillFacets(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<Dictionary<string, JsonFacet>>(), It.IsAny<Dictionary<string, int>>(), It.IsAny<Dictionary<string, int>>(), It.IsAny<string>())).Returns(ReportTestData.RefillFacets);

            //Act
            var actual = _target.ParseUserVisit(ReportTestData.QuarterlyResult, ReportTestData.ReportRequestQuarterly);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test method of parsing the data for chart when result null
        /// Expectation: Result should be null 
        /// </summary>
        [TestMethod]
        public void ParseNullUserVisitTest()
        {
            //Arrange
            _mockEmptyFacetFiller.Setup(x => x.FillEmptySubFacets(It.IsAny<FillEmptyFacetRequest>())).Returns(ReportTestData.EmptyFacets);

            //Act
            var actual = _target.ParseUserVisit(null, ReportTestData.ReportRequest);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test method with null request.
        /// Expectation: Result should be null.
        /// </summary>
        [TestMethod]
        public void ParseForNullRequestUserVisitTest()
        {
            //Act
            var actual = _target.ParseUserVisit(ReportTestData.QuarterlyResult, ReportTestData.VisitUsageReportNullRequest);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test method of parsing drill down the data for chart 
        /// Expectation: Result should not be null and should return data for chart
        /// </summary>
        [TestMethod]
        public void ParseUserVisitDrilldownTest()
        {
            //Act
            var actual = _target.ParseUserVisitDrilldown(ReportTestData.QuarterResult, "Quarter");

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test method of parsing drill down the data for chart 
        /// Expectation: Result should be null
        /// </summary>
        [TestMethod]
        public void ParseUserVisitDrilldownNullTest()
        {
            //Act
            var actual = _target.ParseUserVisitDrilldown(null, "Quarter");

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test method of parsing the data for chart when result null 
        /// Expectation: Result should be null.
        /// </summary>
        [TestMethod]
        public void ParseSourceUsageReportNullTestTest()
        {
            //Arrange
            _mockEmptyFacetFiller.Setup(x => x.FillEmptySubFacets(It.IsAny<FillEmptyFacetRequest>())).Returns(ReportTestData.EmptyFacets);

            //Act
            var actual = _target.ParseSourceUsage(null, ReportTestData.SourceUsageReportDataRequest);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test method with null request.
        /// Expectation: Result should be null.
        /// </summary>
        [TestMethod]
        public void ParseSourceUsageReportForNullRequestTest()
        {
            //Act
            var actual = _target.ParseSourceUsage(ReportTestData.Result, null);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test method of parsing source usage weekly the data for current period chart. 
        /// Expectation: Result should match with expectations.
        /// </summary>
        [TestMethod]
        public void ParseSourceUsageReportWeeklyTest()
        {
            //Arrange
            var request = ReportTestData.SourceUsageReportDetailRequest;
            request.ReportPeriod = ReportPeriod.Week;
            request.ReportOption = SearchReportGroup.CurrentPeriod;
            _mockEmptyFacetFiller.Setup(x => x.FillEmptySubFacets(It.IsAny<FillEmptyFacetRequest>())).Returns(ReportTestData.EmptyFacets);
            _mockEmptyFacetFiller.Setup(x => x.RefillFacets(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<Dictionary<string, JsonFacet>>(), It.IsAny<Dictionary<string, int>>(), It.IsAny<Dictionary<string, int>>(), It.IsAny<string>())).Returns(ReportTestData.RefillFacets);

            //Act
            var actual = _target.ParseSourceUsage(ReportTestData.WeeklyResult, request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ReportPeriod.Week, actual.TotalSearchType);
            Assert.IsTrue(actual.Charts.HasItem());
            Assert.IsFalse(actual.UniqueUsers.HasItem());
            Assert.IsFalse(actual.PreviousYearChartData.HasItem());
        }

        /// <summary>
        /// Scenario: Test method of parsing source usage weekly the data for unique users count chart. 
        /// Expectation: Result should match with expectations.
        /// </summary>
        [TestMethod]
        public void ParseSourceUsageReportWeeklyWithUniqueUsersTest()
        {
            //Arrange
            var request = ReportTestData.SourceUsageReportDataRequest;
            request.ReportPeriod = ReportPeriod.Week;
            request.ReportOption = SearchReportGroup.UniqueUsers;
            _mockEmptyFacetFiller.Setup(x => x.FillEmptySubFacets(It.IsAny<FillEmptyFacetRequest>())).Returns(ReportTestData.EmptyFacets);
            _mockEmptyFacetFiller.Setup(x => x.RefillFacets(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<Dictionary<string, JsonFacet>>(), It.IsAny<Dictionary<string, int>>(), It.IsAny<Dictionary<string, int>>(), It.IsAny<string>())).Returns(ReportTestData.RefillFacets);

            //Act
            var actual = _target.ParseSourceUsage(ReportTestData.WeeklyResult, request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ReportPeriod.Week, actual.TotalSearchType);
            Assert.IsTrue(actual.Charts.HasItem());
            Assert.IsTrue(actual.UniqueUsers.HasItem());
            Assert.IsFalse(actual.PreviousYearChartData.HasItem());
        }

        /// <summary>
        /// Scenario: Test method of parsing source usage weekly the data for previous year chart. 
        /// Expectation: Result should match with expectations.
        /// </summary>
        [TestMethod]
        public void ParseSourceUsageReportWeeklyWithPreviousYearTest()
        {
            //Arrange
            var request = ReportTestData.SourceUsageReportDetailRequest;
            request.ReportPeriod = ReportPeriod.Week;
            request.ReportOption = SearchReportGroup.PreviousYear;
            _mockEmptyFacetFiller.Setup(x => x.FillEmptySubFacets(It.IsAny<FillEmptyFacetRequest>())).Returns(ReportTestData.EmptyFacets);
            _mockEmptyFacetFiller.Setup(x => x.RefillFacets(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<Dictionary<string, JsonFacet>>(), It.IsAny<Dictionary<string, int>>(), It.IsAny<Dictionary<string, int>>(), It.IsAny<string>())).Returns(ReportTestData.RefillFacets);

            //Act
            var actual = _target.ParseSourceUsage(ReportTestData.WeeklyResult, request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ReportPeriod.Week, actual.TotalSearchType);
            Assert.IsTrue(actual.Charts.HasItem());
            Assert.IsFalse(actual.UniqueUsers.HasItem());
            Assert.IsTrue(actual.PreviousYearChartData.HasItem());
        }

        /// <summary>
        /// Scenario: Test method of parsing source usage monthly the data for current period chart. 
        /// Expectation: Result should match with expectations.
        /// </summary>
        [TestMethod]
        public void ParseSourceUsageReportMonthlyTest()
        {
            //Arrange
            var request = ReportTestData.SourceUsageReportDetailRequest;
            request.ReportPeriod = ReportPeriod.Month;
            request.ReportOption = SearchReportGroup.CurrentPeriod;
            _mockEmptyFacetFiller.Setup(x => x.FillEmptySubFacets(It.IsAny<FillEmptyFacetRequest>())).Returns(ReportTestData.EmptyFacets);
            _mockEmptyFacetFiller.Setup(x => x.RefillFacets(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<Dictionary<string, JsonFacet>>(), It.IsAny<Dictionary<string, int>>(), It.IsAny<Dictionary<string, int>>(), It.IsAny<string>())).Returns(ReportTestData.RefillFacets);

            //Act
            var actual = _target.ParseSourceUsage(ReportTestData.MonthResult, request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ReportPeriod.Month, actual.TotalSearchType);
            Assert.IsTrue(actual.Charts.HasItem());
            Assert.IsFalse(actual.UniqueUsers.HasItem());
            Assert.IsFalse(actual.PreviousYearChartData.HasItem());
        }

        /// <summary>
        /// Scenario: Test method of parsing source usage monthly the data for unique users count chart. 
        /// Expectation: Result should match with expectations.
        /// </summary>
        [TestMethod]
        public void ParseSourceUsageReportMonthlyWithUniqueUsersTest()
        {
            //Arrange
            var request = ReportTestData.SourceUsageReportDataRequest;
            request.ReportPeriod = ReportPeriod.Month;
            _mockEmptyFacetFiller.Setup(x => x.FillEmptySubFacets(It.IsAny<FillEmptyFacetRequest>())).Returns(ReportTestData.EmptyFacets);
            _mockEmptyFacetFiller.Setup(x => x.RefillFacets(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<Dictionary<string, JsonFacet>>(), It.IsAny<Dictionary<string, int>>(), It.IsAny<Dictionary<string, int>>(), It.IsAny<string>())).Returns(ReportTestData.RefillFacets);

            //Act
            var actual = _target.ParseSourceUsage(ReportTestData.MonthResult, request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ReportPeriod.Month, actual.TotalSearchType);
            Assert.IsTrue(actual.Charts.HasItem());
            Assert.IsTrue(actual.UniqueUsers.HasItem());
            Assert.IsFalse(actual.PreviousYearChartData.HasItem());
        }

        /// <summary>
        /// Scenario: Test method of parsing source usage monthly the data for previous year chart. 
        /// Expectation: Result should match with expectations.
        /// </summary>
        [TestMethod]
        public void ParseSourceUsageReportMonthlyWithPreviousYearTest()
        {
            //Arrange
            var request = ReportTestData.SourceUsageReportDetailRequest;
            request.ReportPeriod = ReportPeriod.Month;
            request.ReportOption = SearchReportGroup.PreviousYear;
            _mockEmptyFacetFiller.Setup(x => x.FillEmptySubFacets(It.IsAny<FillEmptyFacetRequest>())).Returns(ReportTestData.EmptyFacets);
            _mockEmptyFacetFiller.Setup(x => x.RefillFacets(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<Dictionary<string, JsonFacet>>(), It.IsAny<Dictionary<string, int>>(), It.IsAny<Dictionary<string, int>>(), It.IsAny<string>())).Returns(ReportTestData.RefillFacets);

            //Act
            var actual = _target.ParseSourceUsage(ReportTestData.MonthResult, request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ReportPeriod.Month, actual.TotalSearchType);
            Assert.IsTrue(actual.Charts.HasItem());
            Assert.IsFalse(actual.UniqueUsers.HasItem());
            Assert.IsTrue(actual.PreviousYearChartData.HasItem());
        }

        /// <summary>
        /// Scenario: Test method of parsing source usage quarterly the data for current period chart. 
        /// Expectation: Result should match with expectations.
        /// </summary>
        [TestMethod]
        public void ParseSourceUsageReportQuarterlyWithCurrentPeriodOptionTest()
        {
            //Arrange
            var request = ReportTestData.SourceUsageReportDetailRequest;
            request.ReportPeriod = ReportPeriod.Quarter;
            request.ReportOption = SearchReportGroup.CurrentPeriod;
            _mockEmptyFacetFiller.Setup(x => x.FillEmptySubFacets(It.IsAny<FillEmptyFacetRequest>())).Returns(ReportTestData.EmptyFacets);
            _mockEmptyFacetFiller.Setup(x => x.RefillFacets(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<Dictionary<string, JsonFacet>>(), It.IsAny<Dictionary<string, int>>(), It.IsAny<Dictionary<string, int>>(), It.IsAny<string>())).Returns(ReportTestData.RefillFacets);

            //Act
            var actual = _target.ParseSourceUsage(ReportTestData.QuarterResult, request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ReportPeriod.Quarter, actual.TotalSearchType);
            Assert.IsTrue(actual.Charts.HasItem());
            Assert.IsFalse(actual.UniqueUsers.HasItem());
            Assert.IsFalse(actual.PreviousYearChartData.HasItem());
        }

        /// <summary>
        /// Scenario: Test method of parsing source usage quarterly the data for unique users count chart. 
        /// Expectation: Result should match with expectations.
        /// </summary>
        [TestMethod]
        public void ParseSourceUsageReportQuarterlyWithUniqueUsersOptionTest()
        {
            //Arrange
            var request = ReportTestData.SourceUsageReportDataRequest;
            request.ReportPeriod = ReportPeriod.Quarter;
            request.ReportOption = SearchReportGroup.UniqueUsers;
            _mockEmptyFacetFiller.Setup(x => x.FillEmptySubFacets(It.IsAny<FillEmptyFacetRequest>())).Returns(ReportTestData.EmptyFacets);
            _mockEmptyFacetFiller.Setup(x => x.RefillFacets(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<Dictionary<string, JsonFacet>>(), It.IsAny<Dictionary<string, int>>(), It.IsAny<Dictionary<string, int>>(), It.IsAny<string>())).Returns(ReportTestData.RefillFacets);

            //Act
            var actual = _target.ParseSourceUsage(ReportTestData.QuarterResult, request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ReportPeriod.Quarter, actual.TotalSearchType);
            Assert.IsTrue(actual.Charts.HasItem());
            Assert.IsTrue(actual.UniqueUsers.HasItem());
            Assert.IsFalse(actual.PreviousYearChartData.HasItem());
        }

        /// <summary>
        /// Scenario: Test method of parsing source usage quarterly the data for previous year chart. 
        /// Expectation: Result should match with expectations.
        /// </summary>
        [TestMethod]
        public void ParseSourceUsageReportQuarterlyWithPreviousYearOptionTest()
        {
            //Arrange
            var request = ReportTestData.SourceUsageReportDetailRequest;
            request.ReportPeriod = ReportPeriod.Quarter;
            request.ReportOption = SearchReportGroup.PreviousYear;
            _mockEmptyFacetFiller.Setup(x => x.FillEmptySubFacets(It.IsAny<FillEmptyFacetRequest>())).Returns(ReportTestData.EmptyFacets);
            _mockEmptyFacetFiller.Setup(x => x.RefillFacets(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<Dictionary<string, JsonFacet>>(), It.IsAny<Dictionary<string, int>>(), It.IsAny<Dictionary<string, int>>(), It.IsAny<string>())).Returns(ReportTestData.RefillFacets);

            //Act
            var actual = _target.ParseSourceUsage(ReportTestData.QuarterResult, request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ReportPeriod.Quarter, actual.TotalSearchType);
            Assert.IsTrue(actual.Charts.HasItem());
            Assert.IsFalse(actual.UniqueUsers.HasItem());
            Assert.IsTrue(actual.PreviousYearChartData.HasItem());
        }

        /// <summary>
        /// Scenario: Test "ParseSegmentReport" method of parsing the segment report the data
        /// Expectation: Result should not be null and should return data for chart.
        /// </summary>
        [TestMethod]
        public void ParseSegmentReportTest()
        {
            //Act
            var actual = _target.ParseSegmentReport(ReportTestData.SegmentFacetResult);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test "ParseSegmentReport" method of parsing the segment report the data for chart when result null
        /// Expectation: Result should not be null and should return empty data for chart.
        /// </summary>
        [TestMethod]
        public void ParseSegmentReportNullTest()
        {
            //Act
            var actual = _target.ParseSegmentReport(null);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test "ParseSegmentReport" method of parsing the segment report the data where bucket is null for chart 
        /// Expectation: Result should not be null and should return data for chart.
        /// </summary>
        [TestMethod]
        public void ParseSegmentReportNullBucketDataTest()
        {
            //Act
            var actual = _target.ParseSegmentReport(ReportTestData.SegmentFacetWithoutBucketResult);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test "ParseSegmentReport" method with null request.
        /// Expectation: Result should not be null and should return empty data for chart
        /// </summary>
        [TestMethod]
        public void ParseSegmentReportForNullRequestTest()
        {
            //Act
            var actual = _target.ParseSegmentReport(null);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test "ParseSegmentReport" method of parsing the segment report the data with search query
        /// Expectation: Result should not be null and should return data for chart.
        /// </summary>
        [TestMethod]
        public void ParseSegmentReportWithSearchQueryReportTest()
        {
            //Act
            var actual = _target.ParseSegmentReport(ReportTestData.SearchPerSegmentFacetResultWithSearchQuery);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test method of parsing the data for chart when result null 
        /// Expectation: Result should be null.
        /// </summary>
        [TestMethod]
        public void ParseUserVisitReportNullTestTest()
        {
            //Arrange
            _mockEmptyFacetFiller.Setup(x => x.FillEmptySubFacets(It.IsAny<FillEmptyFacetRequest>())).Returns(ReportTestData.EmptyFacets);

            //Act
            var actual = _target.ParseUserVisit(null, ReportTestData.UserVisitReportMonthlyTypeRequest);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test method with null request.
        /// Expectation: Result should be null.
        /// </summary>
        [TestMethod]
        public void ParseUserVisitReportForNullRequestTest()
        {
            //Act
            var actual = _target.ParseUserVisit(ReportTestData.Result, (Model.BusinessModel.Reports.GeneralReport.UserVisitReportRequest)null);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test method of parsing the user visit monthly the data for previous year chart. 
        /// Expectation: Result should match with expectations.
        /// </summary>
        [TestMethod]
        public void ParseUserVisitReportMonthlyWithPreviousYearTest()
        {
            //Arrange
            var request = ReportTestData.UserVisitReportMonthlyTypeRequest;
            request.ReportPeriod = ReportPeriod.Month;
            request.ReportOption = SearchReportGroup.PreviousYear;
            _mockEmptyFacetFiller.Setup(x => x.FillEmptySubFacets(It.IsAny<FillEmptyFacetRequest>())).Returns(ReportTestData.EmptyFacets);
            _mockEmptyFacetFiller.Setup(x => x.RefillFacets(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<Dictionary<string, JsonFacet>>(), It.IsAny<Dictionary<string, int>>(), It.IsAny<Dictionary<string, int>>(), It.IsAny<string>())).Returns(ReportTestData.RefillFacets);

            //Act
            var actual = _target.ParseUserVisit(ReportTestData.MonthResult, request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.UniqueUserData.HasItem());
            Assert.IsTrue(actual.PreviousYearChartData.HasItem());
        }

        #endregion
    }
}