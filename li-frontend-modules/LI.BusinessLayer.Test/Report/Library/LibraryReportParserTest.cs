using LI.BusinessLayer.Report;
using LI.BusinessLayer.Report.Library;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.Report;
using LI.Core.Extensions;
using LI.SolrClient.Results;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;

namespace LI.BusinessLayer.Test.Report.Library
{
    /// <summary>
    /// Library result parser test class
    /// </summary>
    [TestClass]
    public class LibraryReportParserTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private ILibraryReportParser _target;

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
            _target = new LibraryReportParser("LI", _mockEmptyFacetFiller.Object)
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
        /// Scenario: Test method of parsing the data for chart when result null 
        /// Expectation: Result should be null.
        /// </summary>
        [TestMethod]
        public void ParseLibraryReportNullTestTest()
        {
            //Arrange
            _mockEmptyFacetFiller.Setup(x => x.FillEmptySubFacets(It.IsAny<FillEmptyFacetRequest>())).Returns(ReportTestData.EmptyFacets);

            //Act
            var actual = _target.Parse(null, ReportTestData.LibraryReportDataRequest);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test method with null request.
        /// Expectation: Result should be null.
        /// </summary>
        [TestMethod]
        public void ParseLibraryReportForNullRequestTest()
        {
            //Act
            var actual = _target.Parse(ReportTestData.Result, null);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test method of parsing library weekly the data for current period chart. 
        /// Expectation: Result should match with expectations.
        /// </summary>
        [TestMethod]
        public void ParseLibraryReportWeeklyTest()
        {
            //Arrange
            var request = ReportTestData.LibraryReportDetailRequest;
            request.ReportPeriod = ReportPeriod.Week;
            request.ReportOption = SearchReportGroup.CurrentPeriod;
            _mockEmptyFacetFiller.Setup(x => x.FillEmptySubFacets(It.IsAny<FillEmptyFacetRequest>())).Returns(ReportTestData.EmptyFacets);
            _mockEmptyFacetFiller.Setup(x => x.RefillFacets(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<Dictionary<string, JsonFacet>>(), It.IsAny<Dictionary<string, int>>(), It.IsAny<Dictionary<string, int>>(), It.IsAny<string>())).Returns(ReportTestData.RefillFacets);

            //Act
            var actual = _target.Parse(ReportTestData.LibraryReportWeekResult, request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.Charts.HasItem());
            Assert.AreEqual(13,actual.Charts.Count);
            Assert.IsFalse(actual.PreviousYearChartData.HasItem());
        }

        /// <summary>
        /// Scenario: Test method of parsing library weekly the data for previous year chart. 
        /// Expectation: Result should match with expectations.
        /// </summary>
        [TestMethod]
        public void ParseLibraryReportWeeklyWithPreviousYearTest()
        {
            //Arrange
            var request = ReportTestData.LibraryReportDetailRequest;
            request.ReportPeriod = ReportPeriod.Week;
            request.ReportOption = SearchReportGroup.PreviousYear;
            _mockEmptyFacetFiller.Setup(x => x.FillEmptySubFacets(It.IsAny<FillEmptyFacetRequest>())).Returns(ReportTestData.EmptyFacets);
            _mockEmptyFacetFiller.Setup(x => x.RefillFacets(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<Dictionary<string, JsonFacet>>(), It.IsAny<Dictionary<string, int>>(), It.IsAny<Dictionary<string, int>>(), It.IsAny<string>())).Returns(ReportTestData.RefillFacets);

            //Act
            var actual = _target.Parse(ReportTestData.LibraryReportWeeklyWithPreviousResult, request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.Charts.HasItem());
            Assert.AreEqual(13, actual.Charts.Count);
            Assert.IsTrue(actual.PreviousYearChartData.HasItem());
            Assert.AreEqual(13, actual.PreviousYearChartData.Count);
        }

        /// <summary>
        /// Scenario: Test method of parsing library monthly the data for current period chart. 
        /// Expectation: Result should match with expectations.
        /// </summary>
        [TestMethod]
        public void ParseLibraryReportMonthlyTest()
        {
            //Arrange
            var request = ReportTestData.LibraryReportDetailRequest;
            request.ReportPeriod = ReportPeriod.Month;
            request.ReportOption = SearchReportGroup.CurrentPeriod;
            _mockEmptyFacetFiller.Setup(x => x.FillEmptySubFacets(It.IsAny<FillEmptyFacetRequest>())).Returns(ReportTestData.EmptyFacets);
            _mockEmptyFacetFiller.Setup(x => x.RefillFacets(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<Dictionary<string, JsonFacet>>(), It.IsAny<Dictionary<string, int>>(), It.IsAny<Dictionary<string, int>>(), It.IsAny<string>())).Returns(ReportTestData.RefillFacets);

            //Act
            var actual = _target.Parse(ReportTestData.LibraryReportMonthlyResult, request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.Charts.HasItem());
            Assert.IsFalse(actual.PreviousYearChartData.HasItem());
        }

        /// <summary>
        /// Scenario: Test method of parsing library monthly the data for previous year chart. 
        /// Expectation: Result should match with expectations.
        /// </summary>
        [TestMethod]
        public void ParseLibraryReportMonthlyWithPreviousYearTest()
        {
            //Arrange
            var request = ReportTestData.LibraryReportDetailRequest;
            request.ReportPeriod = ReportPeriod.Month;
            request.ReportOption = SearchReportGroup.PreviousYear;
            _mockEmptyFacetFiller.Setup(x => x.FillEmptySubFacets(It.IsAny<FillEmptyFacetRequest>())).Returns(ReportTestData.EmptyFacets);
            _mockEmptyFacetFiller.Setup(x => x.RefillFacets(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<Dictionary<string, JsonFacet>>(), It.IsAny<Dictionary<string, int>>(), It.IsAny<Dictionary<string, int>>(), It.IsAny<string>())).Returns(ReportTestData.RefillFacets);

            //Act
            var actual = _target.Parse(ReportTestData.LibraryReportMonthlyWithPreviousResult, request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.Charts.HasItem());
            Assert.IsTrue(actual.PreviousYearChartData.HasItem());
        }

        /// <summary>
        /// Scenario: Test method of parsing library quarterly the data for current period chart. 
        /// Expectation: Result should match with expectations.
        /// </summary>
        [TestMethod]
        public void ParseLibraryReportQuarterlyWithCurrentPeriodOptionTest()
        {
            //Arrange
            var request = ReportTestData.LibraryReportDetailRequest;
            request.ReportPeriod = ReportPeriod.Quarter;
            request.ReportOption = SearchReportGroup.CurrentPeriod;
            _mockEmptyFacetFiller.Setup(x => x.FillEmptySubFacets(It.IsAny<FillEmptyFacetRequest>())).Returns(ReportTestData.EmptyFacets);
            _mockEmptyFacetFiller.Setup(x => x.RefillFacets(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<Dictionary<string, JsonFacet>>(), It.IsAny<Dictionary<string, int>>(), It.IsAny<Dictionary<string, int>>(), It.IsAny<string>())).Returns(ReportTestData.RefillFacets);

            //Act
            var actual = _target.Parse(ReportTestData.LibraryReportQuarterResult, request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.Charts.HasItem());
            Assert.IsFalse(actual.PreviousYearChartData.HasItem());
        }

        /// <summary>
        /// Scenario: Test method of parsing library quarterly the data for previous year chart. 
        /// Expectation: Result should match with expectations.
        /// </summary>
        [TestMethod]
        public void ParseLibraryReportQuarterlyWithPreviousYearOptionTest()
        {
            //Arrange
            var request = ReportTestData.LibraryReportDetailRequest;
            request.ReportPeriod = ReportPeriod.Quarter;
            request.ReportOption = SearchReportGroup.PreviousYear;
            _mockEmptyFacetFiller.Setup(x => x.FillEmptySubFacets(It.IsAny<FillEmptyFacetRequest>())).Returns(ReportTestData.EmptyFacets);
            _mockEmptyFacetFiller.Setup(x => x.RefillFacets(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<Dictionary<string, JsonFacet>>(), It.IsAny<Dictionary<string, int>>(), It.IsAny<Dictionary<string, int>>(), It.IsAny<string>())).Returns(ReportTestData.RefillFacets);

            //Act
            var actual = _target.Parse(ReportTestData.LibraryReportQuarterWithPreviousResult, request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.Charts.HasItem());
            Assert.IsTrue(actual.PreviousYearChartData.HasItem());
        }

        /// <summary>
        /// Scenario: Test method of parsing library yearly the data for current period chart. 
        /// Expectation: Result should match with expectations.
        /// </summary>
        [TestMethod]
        public void ParseLibraryReportYearlyWithCurrentPeriodOptionTest()
        {
            //Arrange
            var request = ReportTestData.LibraryReportDetailRequest;
            request.ReportPeriod = ReportPeriod.Year;
            request.ReportOption = SearchReportGroup.CurrentPeriod;
            _mockEmptyFacetFiller.Setup(x => x.FillEmptySubFacets(It.IsAny<FillEmptyFacetRequest>())).Returns(ReportTestData.EmptyFacets);
            _mockEmptyFacetFiller.Setup(x => x.RefillFacets(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<Dictionary<string, JsonFacet>>(), It.IsAny<Dictionary<string, int>>(), It.IsAny<Dictionary<string, int>>(), It.IsAny<string>())).Returns(ReportTestData.RefillFacets);

            //Act
            var actual = _target.Parse(ReportTestData.LibraryReportYearResult, request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.Charts.HasItem());
            Assert.IsFalse(actual.PreviousYearChartData.HasItem());
        }

        /// <summary>
        /// Scenario: Test method of parsing library yearly the data for previous year chart. 
        /// Expectation: Result should match with expectations.
        /// </summary>
        [TestMethod]
        public void ParseLibraryReportYearlyWithPreviousYearOptionTest()
        {
            //Arrange
            var request = ReportTestData.LibraryReportDetailRequest;
            request.ReportPeriod = ReportPeriod.Year;
            request.ReportOption = SearchReportGroup.PreviousYear;
            _mockEmptyFacetFiller.Setup(x => x.FillEmptySubFacets(It.IsAny<FillEmptyFacetRequest>())).Returns(ReportTestData.EmptyFacets);
            _mockEmptyFacetFiller.Setup(x => x.RefillFacets(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<Dictionary<string, JsonFacet>>(), It.IsAny<Dictionary<string, int>>(), It.IsAny<Dictionary<string, int>>(), It.IsAny<string>())).Returns(ReportTestData.RefillFacets);

            //Act
            var actual = _target.Parse(ReportTestData.LibraryReportYearWithPreviousResult, request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.Charts.HasItem());
            Assert.IsTrue(actual.PreviousYearChartData.HasItem());
        }

        /// <summary>
        /// Scenario: Test method of parses the library report quarterly the data without subfacet for chart 
        /// Expectation: Result should not be null and should return data for chart
        /// </summary>
        [TestMethod]
        public void ParseLibraryReportQuarterlyWithoutSubFacetTest()
        {
            //Arrange
            var request = ReportTestData.LibraryReportDetailRequest;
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
