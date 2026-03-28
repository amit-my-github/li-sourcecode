using LI.BusinessLayer.Report;
using LI.BusinessLayer.Report.General;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.SolrClient.Results;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;

namespace LI.BusinessLayer.Test.Report.General
{
    /// <summary>
    /// General report result parser test class.
    /// </summary>
    [TestClass]
    public class GeneralReportResultParserTest : TestBase
    {

        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IGeneralReportResultParser _target;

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
            _target = new GeneralReportResultParser("LI", _mockEmptyFacetFiller.Object)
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
        /// Scenario: Test method of parses the general report weekly the data for chart 
        /// Expectation: Result should not be null and should return data for chart
        /// </summary>
        [TestMethod]
        public void ParseGeneralReportWeeklyTest()
        {
            //Arrange
            _mockEmptyFacetFiller.Setup(x => x.FillEmptySubFacets(It.IsAny<FillEmptyFacetRequest>())).Returns(ReportTestData.EmptyFacets);
            _mockEmptyFacetFiller.Setup(x => x.RefillFacets(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<Dictionary<string, JsonFacet>>(), It.IsAny<Dictionary<string, int>>(), It.IsAny<Dictionary<string, int>>(), It.IsAny<string>())).Returns(ReportTestData.RefillFacets);

            //Act
            var actual = _target.ParseGeneralReport(ReportTestData.WeekResult, ReportTestData.GeneralsReportRequestWeekly);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test method of parses the general report quarterly the data without subfacet for chart 
        /// Expectation: Result should not be null and should return data for chart
        /// </summary>
        [TestMethod]
        public void ParseGeneralReportQuarterlyWithoutSubFacetTest()
        {
            //Arrange
            _mockEmptyFacetFiller.Setup(x => x.FillEmptySubFacets(It.IsAny<FillEmptyFacetRequest>())).Returns(ReportTestData.EmptyFacets);
            _mockEmptyFacetFiller.Setup(x => x.RefillFacets(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<Dictionary<string, JsonFacet>>(), It.IsAny<Dictionary<string, int>>(), It.IsAny<Dictionary<string, int>>(), It.IsAny<string>())).Returns(ReportTestData.RefillFacets);

            //Act
            var actual = _target.ParseGeneralReport(ReportTestData.FacetResultWithoutSubFacet, ReportTestData.GeneralReportRequestQuarterly);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test method of parses the general report monthly start year the data for chart 
        /// Expectation: Result should not be null and should return data for chart
        /// </summary>
        [TestMethod]
        public void ParseGeneralReportMonthlyStartYearTest()
        {
            //Arrange
            _mockEmptyFacetFiller.Setup(x => x.FillEmptySubFacets(It.IsAny<FillEmptyFacetRequest>())).Returns(ReportTestData.EmptyFacets);
            _mockEmptyFacetFiller.Setup(x => x.RefillFacets(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<Dictionary<string, JsonFacet>>(), It.IsAny<Dictionary<string, int>>(), It.IsAny<Dictionary<string, int>>(), It.IsAny<string>())).Returns(ReportTestData.RefillFacets);

            //Act
            var actual = _target.ParseGeneralReport(ReportTestData.MonthResult, ReportTestData.GeneralReportRequestMonthly);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test method of parses the general report monthly end year the data for chart 
        /// Expectation: Result should not be null and should return data for chart
        /// </summary>
        [TestMethod]
        public void ParseGeneralsReportMonthlyEndYearTest()
        {
            //Arrange
            _mockEmptyFacetFiller.Setup(x => x.FillEmptySubFacets(It.IsAny<FillEmptyFacetRequest>())).Returns(ReportTestData.EmptyFacets);
            _mockEmptyFacetFiller.Setup(x => x.RefillFacets(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<Dictionary<string, JsonFacet>>(), It.IsAny<Dictionary<string, int>>(), It.IsAny<Dictionary<string, int>>(), It.IsAny<string>())).Returns(ReportTestData.RefillFacets);

            //Act
            var actual = _target.ParseGeneralReport(ReportTestData.MonthResult, ReportTestData.GeneralReportRequestMonthly);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test method of parses the general report quarter the data for chart 
        /// Expectation: Result should not be null and should return data for chart
        /// </summary>
        [TestMethod]
        public void ParseGeneralReportQuarterTest()
        {
            //Arrange
            _mockEmptyFacetFiller.Setup(x => x.FillEmptySubFacets(It.IsAny<FillEmptyFacetRequest>())).Returns(ReportTestData.EmptyFacets);
            _mockEmptyFacetFiller.Setup(x => x.RefillFacets(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<Dictionary<string, JsonFacet>>(), It.IsAny<Dictionary<string, int>>(), It.IsAny<Dictionary<string, int>>(), It.IsAny<string>())).Returns(ReportTestData.RefillFacets);

            //Act
            var actual = _target.ParseGeneralReport(ReportTestData.QuarterlyResult, ReportTestData.GeneralReportRequestQuarterly);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test method of parses the general report the data for chart when result null
        /// Expectation: Result should not be null and should return empty data for chart
        /// </summary>
        [TestMethod]
        public void ParseGeneralReportNullTest()
        {
            //Arrange
            _mockEmptyFacetFiller.Setup(x => x.FillEmptySubFacets(It.IsAny<FillEmptyFacetRequest>())).Returns(ReportTestData.EmptyFacets);

            //Act
            var actual = _target.ParseGeneralReport(null, ReportTestData.GeneralReportRequestWeekly);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test method with null request.
        /// Expectation: Result should not be null and should return empty data for chart
        /// </summary>
        [TestMethod]
        public void ParseGeneralReportForNullRequestTest()
        {
            //Act
            var actual = _target.ParseGeneralReport(ReportTestData.QuarterlyResult, null);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test method of parses the general report monthly the data for chart 
        /// Expectation: Result should not be null and should return data for chart
        /// </summary>
        [TestMethod]
        public void ParseGeneralReportMonthlyTest()
        {
            //Arrange
            _mockEmptyFacetFiller.Setup(x => x.FillEmptySubFacets(It.IsAny<FillEmptyFacetRequest>())).Returns(ReportTestData.EmptyFacets);
            _mockEmptyFacetFiller.Setup(x => x.RefillFacets(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<Dictionary<string, JsonFacet>>(), It.IsAny<Dictionary<string, int>>(), It.IsAny<Dictionary<string, int>>(), It.IsAny<string>())).Returns(ReportTestData.RefillFacets);

            //Act
            var actual = _target.ParseGeneralReport(ReportTestData.MonthResult, ReportTestData.GeneralReportRequestMonthly);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test method of parses the general report quarterly the data for chart 
        /// Expectation: Result should not be null and should return data for chart
        /// </summary>
        [TestMethod]
        public void ParseGeneralReportQuarterlyTest()
        {
            //Arrange
            _mockEmptyFacetFiller.Setup(x => x.FillEmptySubFacets(It.IsAny<FillEmptyFacetRequest>())).Returns(ReportTestData.EmptyFacets);
            _mockEmptyFacetFiller.Setup(x => x.RefillFacets(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<Dictionary<string, JsonFacet>>(), It.IsAny<Dictionary<string, int>>(), It.IsAny<Dictionary<string, int>>(), It.IsAny<string>())).Returns(ReportTestData.RefillFacets);

            //Act
            var actual = _target.ParseGeneralReport(ReportTestData.QuarterResult, ReportTestData.GeneralReportRequestQuarterly);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test method of parses the general report Weekly with previous year the data for chart 
        /// Expectation: Result should not be null and should return data for chart
        /// </summary>
        [TestMethod]
        public void ParseGeneralReportWeeklyWithPreviousYearTest()
        {
            //Arrange
            _mockEmptyFacetFiller.Setup(x => x.FillEmptySubFacets(It.IsAny<FillEmptyFacetRequest>())).Returns(ReportTestData.EmptyFacets);
            _mockEmptyFacetFiller.Setup(x => x.RefillFacets(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<Dictionary<string, JsonFacet>>(), It.IsAny<Dictionary<string, int>>(), It.IsAny<Dictionary<string, int>>(), It.IsAny<string>())).Returns(ReportTestData.RefillFacets);

            //Act
            var actual = _target.ParseGeneralReport(ReportTestData.WeeklyWithPreviousResult, ReportTestData.GeneralReportRequestMonthlyWithPreviousYear);

            //Assert
            Assert.IsNotNull(actual);
        }

        #endregion

    }
}