using LI.BusinessLayer.Report;
using LI.BusinessLayer.Report.CatalogUsage;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.Report;
using LI.Core.Extensions;
using LI.SolrClient.Results;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;

namespace LI.BusinessLayer.Test.Report.CatalogUsage
{
    /// <summary>
    /// Catalog usage report parser test class
    /// </summary>
    [TestClass]
    public class CatalogUsageReportParserTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private ICatalogUsageReportParser _target;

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
            _target = new CatalogUsageReportParser("LI", _mockEmptyFacetFiller.Object)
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
        /// Scenario: Test method of parsing the data for chart when result empty 
        /// Expectation: Result should be empty.
        /// </summary>
        [TestMethod]
        public void ParseCatalogUsageReportEmptyTestTest()
        {
            //Arrange
            _mockEmptyFacetFiller.Setup(x => x.FillEmptySubFacets(It.IsAny<FillEmptyFacetRequest>())).Returns(ReportTestData.EmptyFacets);

            //Act
            var actual = _target.Parse(null, ReportTestData.CatalogUsageReportDataRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Charts.Count);
        }

        /// <summary>
        /// Scenario: Test method with empty request.
        /// Expectation: Result should be empty.
        /// </summary>
        [TestMethod]
        public void ParseCatalogUsageReportForEmptyRequestTest()
        {
            //Act
            var actual = _target.Parse(ReportTestData.Result, null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Charts.Count);
        }

        /// <summary>
        /// Scenario: Test method of parsing weekly catalog data for current period chart. 
        /// Expectation: Result should match with expectations.
        /// </summary>
        [TestMethod]
        public void ParseCatalogUsageReportWeeklyTest()
        {
            //Arrange
            var request = ReportTestData.CatalogUsageReportDetailRequest;
            request.ReportPeriod = ReportPeriod.Week;
            request.ReportOption = SearchReportGroup.CurrentPeriod;
            _mockEmptyFacetFiller.Setup(x => x.FillEmptySubFacets(It.IsAny<FillEmptyFacetRequest>())).Returns(ReportTestData.EmptyFacets);
            _mockEmptyFacetFiller.Setup(x => x.RefillFacets(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<Dictionary<string, JsonFacet>>(), It.IsAny<Dictionary<string, int>>(), It.IsAny<Dictionary<string, int>>(), It.IsAny<string>())).Returns(ReportTestData.RefillFacets);

            //Act
            var actual = _target.Parse(ReportTestData.CatalogUsageReportWeekResult, request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.Charts.HasItem());
            Assert.AreEqual(13, actual.Charts.Count);
            Assert.IsFalse(actual.PreviousYearChartData.HasItem());
        }

        /// <summary>
        /// Scenario: Test method of parsing weekly catalog data for previous year chart. 
        /// Expectation: Result should match with expectations.
        /// </summary>
        [TestMethod]
        public void ParseCatalogUsageReportWeeklyWithPreviousYearTest()
        {
            //Arrange
            var request = ReportTestData.CatalogUsageReportDataRequest;
            request.ReportPeriod = ReportPeriod.Week;
            request.ReportOption = SearchReportGroup.PreviousYear;
            _mockEmptyFacetFiller.Setup(x => x.FillEmptySubFacets(It.IsAny<FillEmptyFacetRequest>())).Returns(ReportTestData.EmptyFacets);
            _mockEmptyFacetFiller.Setup(x => x.RefillFacets(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<Dictionary<string, JsonFacet>>(), It.IsAny<Dictionary<string, int>>(), It.IsAny<Dictionary<string, int>>(), It.IsAny<string>())).Returns(ReportTestData.RefillFacets);

            //Act
            var actual = _target.Parse(ReportTestData.CatalogUsageReportWeeklyWithPreviousResult, request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.Charts.HasItem());
            Assert.AreEqual(13, actual.Charts.Count);
            Assert.IsTrue(actual.PreviousYearChartData.HasItem());
            Assert.AreEqual(13, actual.PreviousYearChartData.Count);
        }

        /// <summary>
        /// Scenario: Test method of parsing monthly catalog data for current period chart. 
        /// Expectation: Result should match with expectations.
        /// </summary>
        [TestMethod]
        public void ParseCatalogUsageReportMonthlyTest()
        {
            //Arrange
            var request = ReportTestData.CatalogUsageReportDetailRequest;
            request.ReportPeriod = ReportPeriod.Month;
            request.ReportOption = SearchReportGroup.CurrentPeriod;
            _mockEmptyFacetFiller.Setup(x => x.FillEmptySubFacets(It.IsAny<FillEmptyFacetRequest>())).Returns(ReportTestData.EmptyFacets);
            _mockEmptyFacetFiller.Setup(x => x.RefillFacets(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<Dictionary<string, JsonFacet>>(), It.IsAny<Dictionary<string, int>>(), It.IsAny<Dictionary<string, int>>(), It.IsAny<string>())).Returns(ReportTestData.RefillFacets);

            //Act
            var actual = _target.Parse(ReportTestData.CatalogUsageReportMonthlyResult, request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.Charts.HasItem());
            Assert.IsFalse(actual.PreviousYearChartData.HasItem());
        }

        /// <summary>
        /// Scenario: Test method of parsing monthly catalog data for previous year chart. 
        /// Expectation: Result should match with expectations.
        /// </summary>
        [TestMethod]
        public void ParseCatalogUsageReportMonthlyWithPreviousYearTest()
        {
            //Arrange
            var request = ReportTestData.CatalogUsageReportDetailRequest;
            request.ReportPeriod = ReportPeriod.Month;
            request.ReportOption = SearchReportGroup.PreviousYear;
            _mockEmptyFacetFiller.Setup(x => x.FillEmptySubFacets(It.IsAny<FillEmptyFacetRequest>())).Returns(ReportTestData.EmptyFacets);
            _mockEmptyFacetFiller.Setup(x => x.RefillFacets(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<Dictionary<string, JsonFacet>>(), It.IsAny<Dictionary<string, int>>(), It.IsAny<Dictionary<string, int>>(), It.IsAny<string>())).Returns(ReportTestData.RefillFacets);

            //Act
            var actual = _target.Parse(ReportTestData.CatalogUsageReportMonthlyWithPreviousResult, request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.Charts.HasItem());
            Assert.IsTrue(actual.PreviousYearChartData.HasItem());
        }

        /// <summary>
        /// Scenario: Test method of parsing the quarterly catalog data for current period chart. 
        /// Expectation: Result should match with expectations.
        /// </summary>
        [TestMethod]
        public void ParseCatalogUsageQuarterlyWithCurrentPeriodOptionTest()
        {
            //Arrange
            var request = ReportTestData.CatalogUsageReportDetailRequest;
            request.ReportPeriod = ReportPeriod.Quarter;
            request.ReportOption = SearchReportGroup.CurrentPeriod;
            _mockEmptyFacetFiller.Setup(x => x.FillEmptySubFacets(It.IsAny<FillEmptyFacetRequest>())).Returns(ReportTestData.EmptyFacets);
            _mockEmptyFacetFiller.Setup(x => x.RefillFacets(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<Dictionary<string, JsonFacet>>(), It.IsAny<Dictionary<string, int>>(), It.IsAny<Dictionary<string, int>>(), It.IsAny<string>())).Returns(ReportTestData.RefillFacets);

            //Act
            var actual = _target.Parse(ReportTestData.CatalogUsageReportQuarterResult, request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.Charts.HasItem());
            Assert.IsFalse(actual.PreviousYearChartData.HasItem());
        }

        /// <summary>
        /// Scenario: Test method of parsing the quarterly catalog data for previous year chart. 
        /// Expectation: Result should match with expectations.
        /// </summary>
        [TestMethod]
        public void ParseCatalogUsageReportQuarterlyWithPreviousYearOptionTest()
        {
            //Arrange
            var request = ReportTestData.CatalogUsageReportDetailRequest;
            request.ReportPeriod = ReportPeriod.Quarter;
            request.ReportOption = SearchReportGroup.PreviousYear;
            _mockEmptyFacetFiller.Setup(x => x.FillEmptySubFacets(It.IsAny<FillEmptyFacetRequest>())).Returns(ReportTestData.EmptyFacets);
            _mockEmptyFacetFiller.Setup(x => x.RefillFacets(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<Dictionary<string, JsonFacet>>(), It.IsAny<Dictionary<string, int>>(), It.IsAny<Dictionary<string, int>>(), It.IsAny<string>())).Returns(ReportTestData.RefillFacets);

            //Act
            var actual = _target.Parse(ReportTestData.CatalogUsageReportQuarterWithPreviousResult, request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.Charts.HasItem());
            Assert.IsTrue(actual.PreviousYearChartData.HasItem());
        }

        /// <summary>
        /// Scenario: Test method of parsing the yearly catalog data for current period chart. 
        /// Expectation: Result should match with expectations.
        /// </summary>
        [TestMethod]
        public void ParseCatalogUsageReportYearlyWithCurrentPeriodOptionTest()
        {
            //Arrange
            var request = ReportTestData.CatalogUsageReportDetailRequest;
            request.ReportPeriod = ReportPeriod.Year;
            request.ReportOption = SearchReportGroup.CurrentPeriod;
            _mockEmptyFacetFiller.Setup(x => x.FillEmptySubFacets(It.IsAny<FillEmptyFacetRequest>())).Returns(ReportTestData.EmptyFacets);
            _mockEmptyFacetFiller.Setup(x => x.RefillFacets(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<Dictionary<string, JsonFacet>>(), It.IsAny<Dictionary<string, int>>(), It.IsAny<Dictionary<string, int>>(), It.IsAny<string>())).Returns(ReportTestData.RefillFacets);

            //Act
            var actual = _target.Parse(ReportTestData.CatalogUsageReportYearResult, request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.Charts.HasItem());
            Assert.IsFalse(actual.PreviousYearChartData.HasItem());
        }

        /// <summary>
        /// Scenario: Test method of parsing the yearly catalog data for previous year chart. 
        /// Expectation: Result should match with expectations.
        /// </summary>
        [TestMethod]
        public void ParseCatalogUsageReportYearlyWithPreviousYearOptionTest()
        {
            //Arrange
            var request = ReportTestData.CatalogUsageReportDetailRequest;
            request.ReportPeriod = ReportPeriod.Year;
            request.ReportOption = SearchReportGroup.PreviousYear;
            _mockEmptyFacetFiller.Setup(x => x.FillEmptySubFacets(It.IsAny<FillEmptyFacetRequest>())).Returns(ReportTestData.EmptyFacets);
            _mockEmptyFacetFiller.Setup(x => x.RefillFacets(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<Dictionary<string, JsonFacet>>(), It.IsAny<Dictionary<string, int>>(), It.IsAny<Dictionary<string, int>>(), It.IsAny<string>())).Returns(ReportTestData.RefillFacets);

            //Act
            var actual = _target.Parse(ReportTestData.CatalogUsageReportYearWithPreviousResult, request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.Charts.HasItem());
            Assert.IsTrue(actual.PreviousYearChartData.HasItem());
        }

        /// <summary>
        /// Scenario: Test method of parses the catalog report quarterly the data without subfacet for chart 
        /// Expectation: Result should not be null and should return data for chart
        /// </summary>
        [TestMethod]
        public void ParseCatalogReportQuarterlyWithoutSubFacetTest()
        {
            //Arrange
            var request = ReportTestData.CatalogUsageReportDetailRequest;
            request.ReportPeriod = ReportPeriod.Quarter;
            _mockEmptyFacetFiller.Setup(x => x.FillEmptySubFacets(It.IsAny<FillEmptyFacetRequest>())).Returns(ReportTestData.EmptyFacets);
            _mockEmptyFacetFiller.Setup(x => x.RefillFacets(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<Dictionary<string, JsonFacet>>(), It.IsAny<Dictionary<string, int>>(), It.IsAny<Dictionary<string, int>>(), It.IsAny<string>())).Returns(ReportTestData.RefillFacets);

            //Act
            var actual = _target.Parse(ReportTestData.FacetResultWithoutSubFacet, request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsFalse(actual.Charts.HasItem());
            Assert.IsFalse(actual.PreviousYearChartData.HasItem());
        }

        #endregion
    }
}