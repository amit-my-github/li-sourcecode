using LI.BusinessLayer.Report;
using LI.BusinessLayer.Report.Search;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.SolrClient.Results;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;

namespace LI.BusinessLayer.Test.Report.Search
{
    /// <summary>
    /// Result parser test class
    /// </summary>
    [TestClass]
    public class ResultParserTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IResultParser _target;

        /// <summary>
        /// The mock fill empty facet
        /// </summary>
        private Mock<IEmptyFacetFiller> _mockFillEmptyFacet;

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
            _mockFillEmptyFacet = new Mock<IEmptyFacetFiller>();
            _target = new ResultParser("LI", _mockFillEmptyFacet.Object)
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
        /// Scenario: Test method of parses the search report weekly the data for chart 
        /// Expectation: Result should not be null and should return data for chart
        /// </summary>
        [TestMethod]
        public void ParseSearchReportWeeklyTest()
        {
            //Arrange
            _mockFillEmptyFacet.Setup(x => x.FillEmptySubFacets(It.IsAny<FillEmptyFacetRequest>())).Returns(ReportTestData.EmptyFacets);
            _mockFillEmptyFacet.Setup(x => x.RefillFacets(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<Dictionary<string, JsonFacet>>(), It.IsAny<Dictionary<string, int>>(), It.IsAny<Dictionary<string, int>>(), It.IsAny<string>())).Returns(ReportTestData.RefillFacets);

            //Act
            var actual = _target.ParseSearchReport(ReportTestData.WeekResult, ReportTestData.SearchReportRequestWeekly);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test method of parses the search report quarterly the data without subfacet for chart 
        /// Expectation: Result should not be null and should return data for chart
        /// </summary>
        [TestMethod]
        public void ParseSearchReportQuarterlyWithoutSubFacetTest()
        {
            //Arrange
            _mockFillEmptyFacet.Setup(x => x.FillEmptySubFacets(It.IsAny<FillEmptyFacetRequest>())).Returns(ReportTestData.EmptyFacets);

            //Act
            var actual = _target.ParseSearchReport(ReportTestData.FacetResultWithoutSubFacet, ReportTestData.SearchReportRequestQuarterly);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test method of parses the search report data where bucket is null for chart 
        /// Expectation: Result should not be null and should return data for chart
        /// </summary>
        [TestMethod]
        public void ParseSearchReportNullBucketDataTest()
        {
            //Arrange
            _mockFillEmptyFacet.Setup(x => x.FillEmptySubFacets(It.IsAny<FillEmptyFacetRequest>())).Returns(ReportTestData.EmptyFacets);

            //Act
            var actual = _target.ParseSearchReport(ReportTestData.FacetWithoutBucketResult, ReportTestData.SearchReportRequestWeekly);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test method of parses the search report monthly start year the data for chart 
        /// Expectation: Result should not be null and should return data for chart
        /// </summary>
        [TestMethod]
        public void ParseSearchReportMonthlyStartYearTest()
        {
            //Arrange
            _mockFillEmptyFacet.Setup(x => x.FillEmptySubFacets(It.IsAny<FillEmptyFacetRequest>())).Returns(ReportTestData.EmptyFacets);
            _mockFillEmptyFacet.Setup(x => x.RefillFacets(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<Dictionary<string, JsonFacet>>(), It.IsAny<Dictionary<string, int>>(), It.IsAny<Dictionary<string, int>>(), It.IsAny<string>())).Returns(ReportTestData.RefillFacets);

            //Act
            var actual = _target.ParseSearchReport(ReportTestData.MonthResult, ReportTestData.SearchReportRequestMonthly);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test method of parses the search report monthly end year the data for chart 
        /// Expectation: Result should not be null and should return data for chart
        /// </summary>
        [TestMethod]
        public void ParseSearchReportMonthlyEndYearTest()
        {
            //Arrange
            _mockFillEmptyFacet.Setup(x => x.FillEmptySubFacets(It.IsAny<FillEmptyFacetRequest>())).Returns(ReportTestData.EmptyFacets);
            _mockFillEmptyFacet.Setup(x => x.RefillFacets(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<Dictionary<string, JsonFacet>>(), It.IsAny<Dictionary<string, int>>(), It.IsAny<Dictionary<string, int>>(), It.IsAny<string>())).Returns(ReportTestData.RefillFacets);

            //Act
            var actual = _target.ParseSearchReport(ReportTestData.MonthResult, ReportTestData.SearchReportRequestMonthly);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test method of parses the search report quarter the data for chart 
        /// Expectation: Result should not be null and should return data for chart
        /// </summary>
        [TestMethod]
        public void ParseSearchReportQuarterTest()
        {
            //Arrange
            _mockFillEmptyFacet.Setup(x => x.FillEmptySubFacets(It.IsAny<FillEmptyFacetRequest>())).Returns(ReportTestData.EmptyFacets);
            _mockFillEmptyFacet.Setup(x => x.RefillFacets(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<Dictionary<string, JsonFacet>>(), It.IsAny<Dictionary<string, int>>(), It.IsAny<Dictionary<string, int>>(), It.IsAny<string>())).Returns(ReportTestData.RefillFacets);

            //Act
            var actual = _target.ParseSearchReport(ReportTestData.QuarterlyResult, ReportTestData.SearchReportRequestQuarterly);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test method of parses the search report the data for chart when result null
        /// Expectation: Result should not be null and should return empty data for chart
        /// </summary>
        [TestMethod]
        public void ParseSearchReportNullTest()
        {
            //Arrange
            _mockFillEmptyFacet.Setup(x => x.FillEmptySubFacets(It.IsAny<FillEmptyFacetRequest>())).Returns(ReportTestData.EmptyFacets);

            //Act
            var actual = _target.ParseSearchReport(null, ReportTestData.SearchReportRequestWeekly);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test method with null request.
        /// Expectation: Result should not be null and should return empty data for chart
        /// </summary>
        [TestMethod]
        public void ParseSearchReportForNullRequestTest()
        {
            //Act
            var actual = _target.ParseSearchReport(ReportTestData.QuarterlyResult, null);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test method of parses the search report monthly the data for chart 
        /// Expectation: Result should not be null and should return data for chart
        /// </summary>
        [TestMethod]
        public void ParseSearchReportMonthlyTest()
        {
            //Arrange
            _mockFillEmptyFacet.Setup(x => x.FillEmptySubFacets(It.IsAny<FillEmptyFacetRequest>())).Returns(ReportTestData.EmptyFacets);
            _mockFillEmptyFacet.Setup(x => x.RefillFacets(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<Dictionary<string, JsonFacet>>(), It.IsAny<Dictionary<string, int>>(), It.IsAny<Dictionary<string, int>>(), It.IsAny<string>())).Returns(ReportTestData.RefillFacets);

            //Act
            var actual = _target.ParseSearchReport(ReportTestData.MonthResult, ReportTestData.SearchReportRequestMonthly);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test method of parses the search report quarterly the data for chart 
        /// Expectation: Result should not be null and should return data for chart
        /// </summary>
        [TestMethod]
        public void ParseSearchReportQuarterlyTest()
        {
            //Arrange
            _mockFillEmptyFacet.Setup(x => x.FillEmptySubFacets(It.IsAny<FillEmptyFacetRequest>())).Returns(ReportTestData.EmptyFacets);
            _mockFillEmptyFacet.Setup(x => x.RefillFacets(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<Dictionary<string, JsonFacet>>(), It.IsAny<Dictionary<string, int>>(), It.IsAny<Dictionary<string, int>>(), It.IsAny<string>())).Returns(ReportTestData.RefillFacets);

            //Act
            var actual = _target.ParseSearchReport(ReportTestData.QuarterResult, ReportTestData.SearchReportRequestQuarterly);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test method of parses the search report Weekly with previous year the data for chart 
        /// Expectation: Result should not be null and should return data for chart
        /// </summary>
        [TestMethod]
        public void ParseSearchReportWeeklyWithPreviousYearTest()
        {
            //Arrange
            _mockFillEmptyFacet.Setup(x => x.FillEmptySubFacets(It.IsAny<FillEmptyFacetRequest>())).Returns(ReportTestData.EmptyFacets);
            _mockFillEmptyFacet.Setup(x => x.RefillFacets(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<Dictionary<string, JsonFacet>>(), It.IsAny<Dictionary<string, int>>(), It.IsAny<Dictionary<string, int>>(), It.IsAny<string>())).Returns(ReportTestData.RefillFacets);

            //Act
            var actual = _target.ParseSearchReport(ReportTestData.WeeklyWithPreviousResult, ReportTestData.SearchReportRequestMonthlyWithPreviousYear);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test "ParseFrequentSearchReport" method of parsing the frequent search report the data
        /// Expectation: Result should not be null and should return data for table.
        /// </summary>
        [TestMethod]
        public void ParseFrequentSearchReportTest()
        {
            //Act
            var actual = _target.ParseFrequentSearchReport(ReportTestData.FrequentSearchResult);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test "ParseFrequentSearchReport" method of parsing the frequent search report the data for table when result null
        /// Expectation: Result should not be null and should return empty data for table.
        /// </summary>
        [TestMethod]
        public void ParseFrequentSearchReportNullTest()
        {
            //Act
            var actual = _target.ParseFrequentSearchReport(ReportTestData.FrequentSearchResult);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test "ParseFrequentSearchReport" method of parsing the frequent search report the data where bucket is null for table 
        /// Expectation: Result should not be null and should return data for table.
        /// </summary>
        [TestMethod]
        public void ParseFrequentSearchReportNullBucketDataTest()
        {
            //Act
            var actual = _target.ParseFrequentSearchReport(ReportTestData.FrequentSearchFacetWithoutBucketResult);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test "ParseFrequentSearchReport" method with null request.
        /// Expectation: Result should not be null and should return empty data for chart
        /// </summary>
        [TestMethod]
        public void ParseFrequentSearchReportForNullRequestTest()
        {
            //Act
            var actual = _target.ParseFrequentSearchReport(null);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test "ParseFrequentSearchReport" method of parsing the frequent search report the data with search query
        /// Expectation: Result should not be null and should return data for table.
        /// </summary>
        [TestMethod]
        public void ParseFrequentSearchWithSearchQueryReportTest()
        {
            //Act
            var actual = _target.ParseFrequentSearchReport(ReportTestData.FrequentSearchResultWithSearchQuery);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test method of parses the search performance report weekly the data for chart 
        /// Expectation: Result should not be null and should return data for chart
        /// </summary>
        [TestMethod]
        public void ParseSearchPerformanceReportWeeklyTest()
        {
            //Arrange
            _mockFillEmptyFacet.Setup(x => x.FillEmptySubFacets(It.IsAny<FillEmptyFacetRequest>())).Returns(ReportTestData.EmptyFacets);
            _mockFillEmptyFacet.Setup(x => x.RefillFacets(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<Dictionary<string, JsonFacet>>(), It.IsAny<Dictionary<string, int>>(), It.IsAny<Dictionary<string, int>>(), It.IsAny<string>())).Returns(ReportTestData.RefillFacets);

            //Act
            var actual = _target.ParseSearchPerformanceReport(ReportTestData.WeeklyResult, ReportTestData.SearchReportRequestWeekly);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.ChartData);
            Assert.IsNotNull(actual.Years);
            Assert.IsTrue(actual.ChartData.Count > 0);
            Assert.IsTrue(actual.Years.Count > 0);
            Assert.AreEqual(13, actual.ChartData.Count);
            Assert.AreEqual(13, actual.Years.Count);
        }

        /// <summary>
        /// Scenario: Test method of parses the search performance report quarterly the data without subfacet for chart 
        /// Expectation: Result should not be null and should return data for chart
        /// </summary>
        [TestMethod]
        public void ParseSearchPerformanceReportQuarterlyWithoutSubFacetTest()
        {
            //Arrange
            _mockFillEmptyFacet.Setup(x => x.FillEmptySubFacets(It.IsAny<FillEmptyFacetRequest>())).Returns(ReportTestData.EmptyFacets);

            //Act
            var actual = _target.ParseSearchPerformanceReport(ReportTestData.FacetResultWithoutSubFacet, ReportTestData.SearchReportRequestQuarterly);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.ChartData);
            Assert.IsNotNull(actual.Years);
            Assert.AreEqual(0, actual.ChartData.Count);
            Assert.AreEqual(0, actual.Years.Count);
        }

        /// <summary>
        /// Scenario: Test method of parses the search performance report data where bucket is null for chart 
        /// Expectation: Result should not be null and should return data for chart
        /// </summary>
        [TestMethod]
        public void ParseSearchPerformanceReportNullBucketDataTest()
        {
            //Arrange
            _mockFillEmptyFacet.Setup(x => x.FillEmptySubFacets(It.IsAny<FillEmptyFacetRequest>())).Returns(ReportTestData.EmptyFacets);

            //Act
            var actual = _target.ParseSearchPerformanceReport(ReportTestData.FacetWithoutBucketResult, ReportTestData.SearchReportRequestWeekly);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.ChartData);
            Assert.IsNotNull(actual.Years);
            Assert.AreEqual(0, actual.ChartData.Count);
            Assert.AreEqual(0, actual.Years.Count);
        }

        /// <summary>
        /// Scenario: Test method of parses the search performance report monthly start year the data for chart 
        /// Expectation: Result should not be null and should return data for chart
        /// </summary>
        [TestMethod]
        public void ParseSearchPerformanceReportMonthlyStartYearTest()
        {
            //Arrange
            _mockFillEmptyFacet.Setup(x => x.FillEmptySubFacets(It.IsAny<FillEmptyFacetRequest>())).Returns(ReportTestData.EmptyFacets);
            _mockFillEmptyFacet.Setup(x => x.RefillFacets(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<Dictionary<string, JsonFacet>>(), It.IsAny<Dictionary<string, int>>(), It.IsAny<Dictionary<string, int>>(), It.IsAny<string>())).Returns(ReportTestData.RefillFacets);

            //Act
            var actual = _target.ParseSearchPerformanceReport(ReportTestData.MonthResult, ReportTestData.SearchReportRequestMonthly);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.ChartData);
            Assert.IsNotNull(actual.Years);
            Assert.IsTrue(actual.ChartData.Count > 0);
            Assert.IsTrue(actual.Years.Count > 0);
            Assert.AreEqual(13, actual.ChartData.Count);
            Assert.AreEqual(13, actual.Years.Count);
        }

        /// <summary>
        /// Scenario: Test method of parses the search performance report monthly end year the data for chart 
        /// Expectation: Result should not be null and should return data for chart
        /// </summary>
        [TestMethod]
        public void ParseSearchPerformanceReportMonthlyEndYearTest()
        {
            //Arrange
            _mockFillEmptyFacet.Setup(x => x.FillEmptySubFacets(It.IsAny<FillEmptyFacetRequest>())).Returns(ReportTestData.EmptyFacets);
            _mockFillEmptyFacet.Setup(x => x.RefillFacets(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<Dictionary<string, JsonFacet>>(), It.IsAny<Dictionary<string, int>>(), It.IsAny<Dictionary<string, int>>(), It.IsAny<string>())).Returns(ReportTestData.RefillFacets);

            //Act
            var actual = _target.ParseSearchPerformanceReport(ReportTestData.MonthResult, ReportTestData.SearchReportRequestMonthly);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.ChartData);
            Assert.IsNotNull(actual.Years);
            Assert.IsTrue(actual.ChartData.Count > 0);
            Assert.IsTrue(actual.Years.Count > 0);
            Assert.AreEqual(13, actual.ChartData.Count);
            Assert.AreEqual(13, actual.Years.Count);
        }

        /// <summary>
        /// Scenario: Test method of parses the search performance report quarter the data for chart 
        /// Expectation: Result should not be null and should return data for chart
        /// </summary>
        [TestMethod]
        public void ParseSearchPerformanceReportQuarterTest()
        {
            //Arrange
            _mockFillEmptyFacet.Setup(x => x.FillEmptySubFacets(It.IsAny<FillEmptyFacetRequest>())).Returns(ReportTestData.EmptyFacets);
            _mockFillEmptyFacet.Setup(x => x.RefillFacets(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<Dictionary<string, JsonFacet>>(), It.IsAny<Dictionary<string, int>>(), It.IsAny<Dictionary<string, int>>(), It.IsAny<string>())).Returns(ReportTestData.RefillFacets);

            //Act
            var actual = _target.ParseSearchPerformanceReport(ReportTestData.QuarterlyResult, ReportTestData.SearchReportRequestQuarterly);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.ChartData);
            Assert.IsNotNull(actual.Years);
            Assert.IsTrue(actual.ChartData.Count > 0);
            Assert.IsTrue(actual.Years.Count > 0);
            Assert.AreEqual(13, actual.ChartData.Count);
            Assert.AreEqual(13, actual.Years.Count);
        }

        /// <summary>
        /// Scenario: Test method of parses the search performance report the data for chart when result null
        /// Expectation: Result should not be null and should return empty data for chart
        /// </summary>
        [TestMethod]
        public void ParseSearchPerformanceReportNullTest()
        {
            //Arrange
            _mockFillEmptyFacet.Setup(x => x.FillEmptySubFacets(It.IsAny<FillEmptyFacetRequest>())).Returns(ReportTestData.EmptyFacets);

            //Act
            var actual = _target.ParseSearchPerformanceReport(null, ReportTestData.SearchReportRequestWeekly);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.ChartData);
            Assert.IsNotNull(actual.Years);
            Assert.AreEqual(0, actual.ChartData.Count);
            Assert.AreEqual(0, actual.Years.Count);
        }

        /// <summary>
        /// Scenario: Test method with null request.
        /// Expectation: Result should not be null and should return empty data for chart
        /// </summary>
        [TestMethod]
        public void ParseSearchPerformanceReportForNullRequestTest()
        {
            //Act
            var actual = _target.ParseSearchPerformanceReport(ReportTestData.QuarterlyResult, null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.ChartData);
            Assert.IsNotNull(actual.Years);
            Assert.AreEqual(0, actual.ChartData.Count);
            Assert.AreEqual(0, actual.Years.Count);

        }

        /// <summary>
        /// Scenario: Test method of parses the search performance report monthly the data for chart 
        /// Expectation: Result should not be null and should return data for chart
        /// </summary>
        [TestMethod]
        public void ParseSearchPerformanceReportMonthlyTest()
        {
            //Arrange
            _mockFillEmptyFacet.Setup(x => x.FillEmptySubFacets(It.IsAny<FillEmptyFacetRequest>())).Returns(ReportTestData.EmptyFacets);
            _mockFillEmptyFacet.Setup(x => x.RefillFacets(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<Dictionary<string, JsonFacet>>(), It.IsAny<Dictionary<string, int>>(), It.IsAny<Dictionary<string, int>>(), It.IsAny<string>())).Returns(ReportTestData.RefillFacets);

            //Act
            var actual = _target.ParseSearchPerformanceReport(ReportTestData.MonthResult, ReportTestData.SearchReportRequestMonthly);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.ChartData);
            Assert.IsNotNull(actual.Years);
        }

        /// <summary>
        /// Scenario: Test method of parses the search performance report quarterly the data for chart 
        /// Expectation: Result should not be null and should return data for chart
        /// </summary>
        [TestMethod]
        public void ParseSearchPerformanceReportQuarterlyTest()
        {
            //Arrange
            _mockFillEmptyFacet.Setup(x => x.FillEmptySubFacets(It.IsAny<FillEmptyFacetRequest>())).Returns(ReportTestData.EmptyFacets);
            _mockFillEmptyFacet.Setup(x => x.RefillFacets(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<Dictionary<string, JsonFacet>>(), It.IsAny<Dictionary<string, int>>(), It.IsAny<Dictionary<string, int>>(), It.IsAny<string>())).Returns(ReportTestData.RefillFacets);

            //Act
            var actual = _target.ParseSearchPerformanceReport(ReportTestData.QuarterResult, ReportTestData.SearchReportRequestQuarterly);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.ChartData);
            Assert.IsNotNull(actual.Years);
        }

        /// <summary>
        /// Scenario: Test method of parses the search performance report Weekly with previous year the data for chart 
        /// Expectation: Result should not be null and should return data for chart
        /// </summary>
        [TestMethod]
        public void ParseSearchPerformanceReportWeeklyWithPreviousYearTest()
        {
            //Arrange
            _mockFillEmptyFacet.Setup(x => x.FillEmptySubFacets(It.IsAny<FillEmptyFacetRequest>())).Returns(ReportTestData.EmptyFacets);
            _mockFillEmptyFacet.Setup(x => x.RefillFacets(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<Dictionary<string, JsonFacet>>(), It.IsAny<Dictionary<string, int>>(), It.IsAny<Dictionary<string, int>>(), It.IsAny<string>())).Returns(ReportTestData.RefillFacets);

            //Act
            var actual = _target.ParseSearchPerformanceReport(ReportTestData.WeeklyWithPreviousResult, ReportTestData.SearchReportRequestMonthlyWithPreviousYear);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.ChartData);
            Assert.IsNotNull(actual.Years);
        }

        /// <summary>
        /// Scenario: Test method of parses the search performance report yearly end year the data for chart 
        /// Expectation: Result should not be null and should return data for chart
        /// </summary>
        [TestMethod]
        public void ParseSearchPerformanceReportYearlyEndYearTest()
        {
            //Arrange
            _mockFillEmptyFacet.Setup(x => x.FillEmptySubFacets(It.IsAny<FillEmptyFacetRequest>())).Returns(ReportTestData.EmptyFacets);
            _mockFillEmptyFacet.Setup(x => x.RefillFacets(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<Dictionary<string, JsonFacet>>(), It.IsAny<Dictionary<string, int>>(), It.IsAny<Dictionary<string, int>>(), It.IsAny<string>())).Returns(ReportTestData.RefillSearchPerformanceReportYearlyYearlyFacets);

            //Act
            var actual = _target.ParseSearchPerformanceReport(ReportTestData.GetSearchPerformanceReportYearlyResult, ReportTestData.SearchPerformanceYearlyReportRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.ChartData);
            Assert.IsNotNull(actual.Years);
            Assert.IsTrue(actual.ChartData.Count > 0);
            Assert.IsTrue(actual.Years.Count > 0);
            Assert.AreEqual(1, actual.ChartData.Count);
            Assert.AreEqual(1, actual.Years.Count);
        }

        #endregion
    }
}
