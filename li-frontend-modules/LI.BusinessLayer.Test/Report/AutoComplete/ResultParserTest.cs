using LI.BusinessLayer.Report;
using LI.BusinessLayer.Report.AutoComplete;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Linq;

namespace LI.BusinessLayer.Test.Report.AutoComplete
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
        private Mock<IEmptyFacetFiller> _mocEmptyFacetFiller;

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
            _mocEmptyFacetFiller = new Mock<IEmptyFacetFiller>();
            _target = new ResultParser("LI", _mocEmptyFacetFiller.Object)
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
        /// Scenario: Test method of parsing the total clicks report weekly the data for chart 
        /// Expectation: Result should not be null and should return data for chart
        /// </summary>
        [TestMethod]
        public void ParseTotalClicksReportWeeklyTest()
        {
            //Arrange
            _mocEmptyFacetFiller.Setup(x => x.FillEmptySubFacets(It.IsAny<FillEmptyFacetRequest>())).Returns(ReportTestData.EmptyFacets);

            //Act
            var actual = _target.ParseTotalClicksReport(ReportTestData.AutoCompleteWeekResult, ReportTestData.AutoCompleteReportRequestWeekly);

            //Assert
            Assert.IsNotNull(actual);
        }


        /// <summary>
        /// Scenario: Test method of parsing the total clicks report data where bucket is null for chart 
        /// Expectation: Result should not be null and should return data for chart
        /// </summary>
        [TestMethod]
        public void ParseTotalClicksReportNullBucketDataTest()
        {
            //Arrange
            _mocEmptyFacetFiller.Setup(x => x.FillEmptySubFacets(It.IsAny<FillEmptyFacetRequest>())).Returns(ReportTestData.EmptyFacets);

            //Act
            var actual = _target.ParseTotalClicksReport(ReportTestData.FacetWithoutBucketResult, ReportTestData.AutoCompleteReportRequestWeekly);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test method of parsing the total clicks report monthly start year the data for chart 
        /// Expectation: Result should not be null and should return data for chart
        /// </summary>
        [TestMethod]
        public void ParseTotalClicksReportMonthlyStartYearTest()
        {
            //Arrange
            _mocEmptyFacetFiller.Setup(x => x.FillEmptySubFacets(It.IsAny<FillEmptyFacetRequest>())).Returns(ReportTestData.EmptyFacets);

            //Act
            var actual = _target.ParseTotalClicksReport(ReportTestData.AutoCompleteMonthResult, ReportTestData.AutoCompleteReportRequestMonthly);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test method of parsing the total clicks report monthly end year the data for chart 
        /// Expectation: Result should not be null and should return data for chart
        /// </summary>
        [TestMethod]
        public void ParseTotalClicksReportMonthlyEndYearTest()
        {
            //Arrange
            _mocEmptyFacetFiller.Setup(x => x.FillEmptySubFacets(It.IsAny<FillEmptyFacetRequest>())).Returns(ReportTestData.EmptyFacets);

            //Act
            var actual = _target.ParseTotalClicksReport(ReportTestData.MonthResultEndYear, ReportTestData.AutoCompleteReportRequestMonthly);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test method of parsing the total clicks report the data for chart when result null
        /// Expectation: Result should not be null and should return empty data for chart
        /// </summary>
        [TestMethod]
        public void ParseTotalClicksReportNullTest()
        {
            //Arrange
            _mocEmptyFacetFiller.Setup(x => x.FillEmptySubFacets(It.IsAny<FillEmptyFacetRequest>())).Returns(ReportTestData.EmptyFacets);

            //Act
            var actual = _target.ParseTotalClicksReport(null, ReportTestData.AutoCompleteReportRequestWeekly);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test method with null request.
        /// Expectation: Result should not be null and should return empty data for chart
        /// </summary>
        [TestMethod]
        public void ParseTotalClicksReportForNullRequestTest()
        {
            //Act
            var actual = _target.ParseTotalClicksReport(ReportTestData.AutoCompleteWeekResult, null);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test method of parsing the total clicks report monthly the data for chart 
        /// Expectation: Result should not be null and should return data for chart
        /// </summary>
        [TestMethod]
        public void ParseTotalClicksReportMonthlyTest()
        {
            //Arrange
            _mocEmptyFacetFiller.Setup(x => x.FillEmptySubFacets(It.IsAny<FillEmptyFacetRequest>())).Returns(ReportTestData.EmptyFacets);

            //Act
            var actual = _target.ParseTotalClicksReport(ReportTestData.AutoCompleteMonthResult, ReportTestData.AutoCompleteReportRequestMonthly);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test method of parsing the total clicks report Weekly with previous year the data for chart 
        /// Expectation: Result should not be null and should return data for chart
        /// </summary>
        [TestMethod]
        public void ParseTotalClicksReportWeeklyWithPreviousYearTest()
        {
            //Arrange
            _mocEmptyFacetFiller.Setup(x => x.FillEmptySubFacets(It.IsAny<FillEmptyFacetRequest>())).Returns(ReportTestData.EmptyFacets);

            //Act
            var actual = _target.ParseTotalClicksReport(ReportTestData.AutoCompleteWeeklyWithPreviousResult, ReportTestData.AutoCompleteReportRequestWeeklyWithPreviousYear);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test method of parsing the total clicks report monthly the data without sub facet for chart 
        /// Expectation: Result should not be null and should return data for chart
        /// </summary>
        [TestMethod]
        public void ParseTotalClicksReportMonthlyWithoutSubFacetTest()
        {
            //Arrange
            _mocEmptyFacetFiller.Setup(x => x.FillEmptySubFacets(It.IsAny<FillEmptyFacetRequest>())).Returns(ReportTestData.EmptyFacets);

            //Act
            var actual = _target.ParseTotalClicksReport(ReportTestData.FacetResultMonthlyWithoutSubFacet, ReportTestData.AutoCompleteReportRequestMonthly);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test method of parsing the position clicked histogram report weekly the data for chart 
        /// Expectation: Result should not be null and should return data for chart
        /// </summary>
        [TestMethod]
        public void ParsePositionClickedHistogramReportWeeklyTest()
        {
            //Arrange
            _mocEmptyFacetFiller.Setup(x => x.FillEmptySubFacets(It.IsAny<FillEmptyFacetRequest>())).Returns(ReportTestData.EmptyFacets);

            //Act
            var actual = _target.ParsePositionClickedHistogramReport(ReportTestData.ParsePositionClickedHistogramWeekResult, ReportTestData.AutoCompleteReportRequestWeekly);

            //Assert
            Assert.IsNotNull(actual);
        }


        /// <summary>
        /// Scenario: Test method of parsing the position clicked histogram report data where bucket is null for chart 
        /// Expectation: Result should not be null and should return data for chart
        /// </summary>
        [TestMethod]
        public void ParsePositionClickedHistogramReportNullBucketDataTest()
        {
            //Arrange
            _mocEmptyFacetFiller.Setup(x => x.FillEmptySubFacets(It.IsAny<FillEmptyFacetRequest>())).Returns(ReportTestData.EmptyFacets);

            //Act
            var actual = _target.ParsePositionClickedHistogramReport(ReportTestData.FacetWithoutBucketResult, ReportTestData.AutoCompleteReportRequestWeekly);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test method of parsing the position clicked histogram report monthly start year the data for chart 
        /// Expectation: Result should not be null and should return data for chart
        /// </summary>
        [TestMethod]
        public void ParsePositionClickedHistogramReportMonthlyStartYearTest()
        {
            //Arrange
            _mocEmptyFacetFiller.Setup(x => x.FillEmptySubFacets(It.IsAny<FillEmptyFacetRequest>())).Returns(ReportTestData.EmptyFacets);

            //Act
            var actual = _target.ParsePositionClickedHistogramReport(ReportTestData.ParsePositionClickedHistogramMonthResult, ReportTestData.AutoCompleteReportRequestMonthly);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test method of parsing the position clicked histogram report monthly end year the data for chart 
        /// Expectation: Result should not be null and should return data for chart
        /// </summary>
        [TestMethod]
        public void ParsePositionClickedHistogramReportMonthlyEndYearTest()
        {
            //Arrange
            _mocEmptyFacetFiller.Setup(x => x.FillEmptySubFacets(It.IsAny<FillEmptyFacetRequest>())).Returns(ReportTestData.EmptyFacets);

            //Act
            var actual = _target.ParsePositionClickedHistogramReport(ReportTestData.ParsePositionClickedHistogramMonthResult, ReportTestData.AutoCompleteReportRequestMonthly);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test method of parsing the position clicked histogram report the data for chart when result null
        /// Expectation: Result should not be null and should return empty data for chart
        /// </summary>
        [TestMethod]
        public void ParsePositionClickedHistogramReportNullTest()
        {
            //Arrange
            _mocEmptyFacetFiller.Setup(x => x.FillEmptySubFacets(It.IsAny<FillEmptyFacetRequest>())).Returns(ReportTestData.EmptyFacets);

            //Act
            var actual = _target.ParsePositionClickedHistogramReport(null, ReportTestData.AutoCompleteReportRequestWeekly);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test method with null request.
        /// Expectation: Result should not be null and should return empty data for chart
        /// </summary>
        [TestMethod]
        public void ParsePositionClickedHistogramReportForNullRequestTest()
        {
            //Act
            var actual = _target.ParsePositionClickedHistogramReport(ReportTestData.ParsePositionClickedHistogramWeekResult, null);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test method of parsing the position clicked histogram report monthly the data for chart 
        /// Expectation: Result should not be null and should return data for chart
        /// </summary>
        [TestMethod]
        public void ParsePositionClickedHistogramReportMonthlyTest()
        {
            //Arrange
            _mocEmptyFacetFiller.Setup(x => x.FillEmptySubFacets(It.IsAny<FillEmptyFacetRequest>())).Returns(ReportTestData.EmptyFacets);

            //Act
            var actual = _target.ParsePositionClickedHistogramReport(ReportTestData.ParsePositionClickedHistogramMonthResult, ReportTestData.AutoCompleteReportRequestMonthly);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test method of parsing the position clicked histogram report Weekly with previous year the data for chart 
        /// Expectation: Result should not be null and should return data for chart
        /// </summary>
        [TestMethod]
        public void ParsePositionClickedHistogramReportWeeklyWithPreviousYearTest()
        {
            //Arrange
            _mocEmptyFacetFiller.Setup(x => x.FillEmptySubFacets(It.IsAny<FillEmptyFacetRequest>())).Returns(ReportTestData.EmptyFacets);

            //Act
            var actual = _target.ParsePositionClickedHistogramReport(ReportTestData.PositionClickedHistogramWeeklyWithPreviousResult, ReportTestData.AutoCompleteReportRequestWeeklyWithPreviousYear);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test method of parsing the position clicked histogram report monthly the data without sub facet for chart 
        /// Expectation: Result should not be null and should return data for chart
        /// </summary>
        [TestMethod]
        public void ParsePositionClickedHistogramReportMonthlyWithoutSubFacetTest()
        {
            //Arrange
            _mocEmptyFacetFiller.Setup(x => x.FillEmptySubFacets(It.IsAny<FillEmptyFacetRequest>())).Returns(ReportTestData.EmptyFacets);

            //Act
            var actual = _target.ParsePositionClickedHistogramReport(ReportTestData.FacetResultMonthlyWithoutSubFacet, ReportTestData.AutoCompleteReportRequestMonthly);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test method of parsing the unique users report weekly the data for chart 
        /// Expectation: Result should not be null and should return data for chart
        /// </summary>
        [TestMethod]
        public void ParseUniqueUsersReportWeeklyTest()
        {
            //Arrange
            _mocEmptyFacetFiller.Setup(x => x.FillEmptySubFacets(It.IsAny<FillEmptyFacetRequest>())).Returns(ReportTestData.EmptyFacets);

            //Act
            var actual = _target.ParseUniqueUsersReport(ReportTestData.AutoCompleteUniqueUsersWeekResult, ReportTestData.AutoCompleteReportRequestWeekly);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test method of parsing the unique users report data where bucket is null for chart 
        /// Expectation: Result should not be null and should return data for chart
        /// </summary>
        [TestMethod]
        public void ParseUniqueUsersReportNullBucketDataTest()
        {
            //Arrange
            _mocEmptyFacetFiller.Setup(x => x.FillEmptySubFacets(It.IsAny<FillEmptyFacetRequest>())).Returns(ReportTestData.EmptyFacets);

            //Act
            var actual = _target.ParseUniqueUsersReport(ReportTestData.FacetWithoutBucketResult, ReportTestData.AutoCompleteReportRequestWeekly);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.ChartData.Count);
            Assert.AreEqual(0, actual.Years.Count);
        }

        /// <summary>
        /// Scenario: Test method of parsing the unique users report monthly start year the data for chart 
        /// Expectation: Result should not be null and should return data for chart
        /// </summary>
        [TestMethod]
        public void ParseUniqueUsersReportMonthlyStartYearTest()
        {
            //Arrange
            _mocEmptyFacetFiller.Setup(x => x.FillEmptySubFacets(It.IsAny<FillEmptyFacetRequest>())).Returns(ReportTestData.EmptyFacets);

            //Act
            var actual = _target.ParseUniqueUsersReport(ReportTestData.UniqueUsersMonthResult, ReportTestData.AutoCompleteReportRequestMonthly);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(14, actual.ChartData.Count);
            Assert.AreEqual(11, actual.Years.Count);
        }

        /// <summary>
        /// Scenario: Test method of parsing the unique users report monthly end year the data for chart 
        /// Expectation: Result should not be null and should return data for chart
        /// </summary>
        [TestMethod]
        public void ParseUniqueUsersReportMonthlyEndYearTest()
        {
            //Arrange
            _mocEmptyFacetFiller.Setup(x => x.FillEmptySubFacets(It.IsAny<FillEmptyFacetRequest>())).Returns(ReportTestData.EmptyFacets);

            //Act
            var actual = _target.ParseUniqueUsersReport(ReportTestData.UniqueUsersMonthResultEndYear, ReportTestData.AutoCompleteReportRequestMonthly);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(13, actual.ChartData.Count);
            Assert.AreEqual(13, actual.Years.Count);
        }

        /// <summary>
        /// Scenario: Test method of parsing the unique users report the data for chart when result null
        /// Expectation: Result should not be null and should return empty data for chart
        /// </summary>
        [TestMethod]
        public void ParseUniqueUsersReportNullTest()
        {
            //Arrange
            _mocEmptyFacetFiller.Setup(x => x.FillEmptySubFacets(It.IsAny<FillEmptyFacetRequest>())).Returns(ReportTestData.EmptyFacets);

            //Act
            var actual = _target.ParseUniqueUsersReport(null, ReportTestData.AutoCompleteReportRequestWeekly);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.ChartData.Count);
            Assert.AreEqual(0, actual.Years.Count);
        }

        /// <summary>
        /// Scenario: Test method with null request.
        /// Expectation: Result should not be null and should return empty data for chart
        /// </summary>
        [TestMethod]
        public void ParseUniqueUsersReportForNullRequestTest()
        {
            //Act
            var actual = _target.ParseUniqueUsersReport(ReportTestData.AutoCompleteUniqueUsersWeekResult, null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.ChartData.Count);
            Assert.AreEqual(0, actual.Years.Count);
        }

        /// <summary>
        /// Scenario: Test method of parsing the unique users report monthly the data for chart 
        /// Expectation: Result should not be null and should return data for chart
        /// </summary>
        [TestMethod]
        public void ParseUniqueUsersReportMonthlyTest()
        {
            //Arrange
            _mocEmptyFacetFiller.Setup(x => x.FillEmptySubFacets(It.IsAny<FillEmptyFacetRequest>())).Returns(ReportTestData.EmptyFacets);

            //Act
            var actual = _target.ParseUniqueUsersReport(ReportTestData.UniqueUsersMonthResult, ReportTestData.AutoCompleteReportRequestMonthly);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(14, actual.ChartData.Count);
            Assert.AreEqual(11, actual.Years.Count);
        }

        /// <summary>
        /// Scenario: Test method of parsing the unique users report Weekly with previous year the data for chart 
        /// Expectation: Result should not be null and should return data for chart
        /// </summary>
        [TestMethod]
        public void ParseUniqueUsersReportWeeklyWithPreviousYearTest()
        {
            //Arrange
            _mocEmptyFacetFiller.Setup(x => x.FillEmptySubFacets(It.IsAny<FillEmptyFacetRequest>())).Returns(ReportTestData.EmptyFacets);

            //Act
            var actual = _target.ParseUniqueUsersReport(ReportTestData.UniqueUsersWithPreviousWeekResult, ReportTestData.AutoCompleteReportRequestWeeklyWithPreviousYear);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(56, actual.ChartData.Count);
            Assert.AreEqual(28, actual.PreviousYearChartData.Count);
            Assert.AreEqual(54, actual.Years.Count);
        }

        /// <summary>
        /// Scenario: Test method of parsing the unique users report monthly the data without sub facet for chart 
        /// Expectation: Result should not be null and should return data for chart
        /// </summary>
        [TestMethod]
        public void ParseUniqueUsersReportMonthlyWithoutSubFacetTest()
        {
            //Arrange
            _mocEmptyFacetFiller.Setup(x => x.FillEmptySubFacets(It.IsAny<FillEmptyFacetRequest>())).Returns(ReportTestData.EmptyFacets);

            //Act
            var actual = _target.ParseUniqueUsersReport(ReportTestData.FacetResultMonthlyWithoutSubFacet, ReportTestData.AutoCompleteReportRequestMonthly);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(13, actual.ChartData.Count);
            Assert.AreEqual(13, actual.Years.Count);
        }

        /// <summary>
        /// Scenario: Test method of parsing the total keystrokes saved report weekly the data for chart 
        /// Expectation: Result should not be null and should return data for chart
        /// </summary>
        [TestMethod]
        public void ParseTotalKeystrokesSavedReportWeeklyTest()
        {
            //Arrange
            _mocEmptyFacetFiller.Setup(x => x.FillEmptySubFacets(It.IsAny<FillEmptyFacetRequest>())).Returns(ReportTestData.EmptyFacets);

            //Act
            var actual = _target.ParseTotalKeystrokesSavedResult(ReportTestData.ParseTotalKeystrokesSavedWeekResult, ReportTestData.AutoCompleteReportRequestWeekly);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(28, actual.ChartData.Count);
        }

        /// <summary>
        /// Scenario: Test method of parsing the total keystrokes saved report data where bucket is null for chart 
        /// Expectation: Result should not be null and should return data for chart
        /// </summary>
        [TestMethod]
        public void ParseTotalKeystrokesSavedReportNullBucketDataTest()
        {
            //Arrange
            _mocEmptyFacetFiller.Setup(x => x.FillEmptySubFacets(It.IsAny<FillEmptyFacetRequest>())).Returns(ReportTestData.EmptyFacets);

            //Act
            var actual = _target.ParseTotalKeystrokesSavedResult(ReportTestData.FacetWithoutBucketResult, ReportTestData.AutoCompleteReportRequestWeekly);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.ChartData.Count);
        }

        /// <summary>
        /// Scenario: Test method of parsing the total keystrokes saved report monthly start year the data for chart 
        /// Expectation: Result should not be null and should return data for chart
        /// </summary>
        [TestMethod]
        public void ParseTotalKeystrokesSavedReportMonthlyStartYearTest()
        {
            //Arrange
            _mocEmptyFacetFiller.Setup(x => x.FillEmptySubFacets(It.IsAny<FillEmptyFacetRequest>())).Returns(ReportTestData.EmptyFacets);

            //Act
            var actual = _target.ParseTotalKeystrokesSavedResult(ReportTestData.ParseTotalKeystrokesSavedMonthResult, ReportTestData.AutoCompleteReportRequestMonthly);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(11, actual.ChartData.Count);
        }

        /// <summary>
        /// Scenario: Test method of parsing the total keystrokes saved report monthly end year the data for chart 
        /// Expectation: Result should not be null and should return data for chart
        /// </summary>
        [TestMethod]
        public void ParseTotalKeystrokesSavedReportMonthlyEndYearTest()
        {
            //Arrange
            _mocEmptyFacetFiller.Setup(x => x.FillEmptySubFacets(It.IsAny<FillEmptyFacetRequest>())).Returns(ReportTestData.EmptyFacets);

            //Act
            var actual = _target.ParseTotalKeystrokesSavedResult(ReportTestData.ParseTotalKeystrokesSavedMonthResult, ReportTestData.AutoCompleteReportRequestMonthly);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(11, actual.ChartData.Count);
        }

        /// <summary>
        /// Scenario: Test method of parsing the total keystrokes saved report the data for chart when result null
        /// Expectation: Result should be null
        /// </summary>
        [TestMethod]
        public void ParseTotalKeystrokesSavedReportEmptyTest()
        {
            //Arrange
            _mocEmptyFacetFiller.Setup(x => x.FillEmptySubFacets(It.IsAny<FillEmptyFacetRequest>())).Returns(ReportTestData.EmptyFacets);

            //Act
            var actual = _target.ParseTotalKeystrokesSavedResult(null, ReportTestData.AutoCompleteReportRequestWeekly);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.ChartData.Count);
        }

        /// <summary>
        /// Scenario: Test method with null request.
        /// Expectation: Result should be null
        /// </summary>
        [TestMethod]
        public void ParseTotalKeystrokesSavedReportForEmptyRequestTest()
        {
            //Act
            var actual = _target.ParseTotalKeystrokesSavedResult(ReportTestData.ParseTotalKeystrokesSavedWeekResult, null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.ChartData.Count);
        }

        /// <summary>
        /// Scenario: Test method of parsing the total keystrokes saved report monthly the data for chart 
        /// Expectation: Result should not be null and should return data for chart
        /// </summary>
        [TestMethod]
        public void ParseTotalKeystrokesSavedReportMonthlyTest()
        {
            //Arrange
            _mocEmptyFacetFiller.Setup(x => x.FillEmptySubFacets(It.IsAny<FillEmptyFacetRequest>())).Returns(ReportTestData.EmptyFacets);

            //Act
            var actual = _target.ParseTotalKeystrokesSavedResult(ReportTestData.ParseTotalKeystrokesSavedMonthResult, ReportTestData.AutoCompleteReportRequestMonthly);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(11, actual.ChartData.Count);
        }

        /// <summary>
        /// Scenario: Test method of parsing the total keystrokes saved report Weekly with previous year the data for chart 
        /// Expectation: Result should not be null and should return data for chart
        /// </summary>
        [TestMethod]
        public void ParseTotalKeystrokesSavedReportWeeklyWithPreviousYearTest()
        {
            //Arrange
            _mocEmptyFacetFiller.Setup(x => x.FillEmptySubFacets(It.IsAny<FillEmptyFacetRequest>())).Returns(ReportTestData.EmptyFacets);

            //Act
            var actual = _target.ParseTotalKeystrokesSavedResult(ReportTestData.TotalKeystrokesSavedWeeklyWithPreviousResult, ReportTestData.AutoCompleteReportRequestWeeklyWithPreviousYear);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(54, actual.ChartData.Count);
        }

        /// <summary>
        /// Scenario: Test method of parsing the total keystrokes saved report monthly the data without sub facet for chart 
        /// Expectation: Result should not be null and should return data for chart
        /// </summary>
        [TestMethod]
        public void ParseTotalKeystrokesSavedReportMonthlyWithoutSubFacetTest()
        {
            //Arrange
            _mocEmptyFacetFiller.Setup(x => x.FillEmptySubFacets(It.IsAny<FillEmptyFacetRequest>())).Returns(ReportTestData.EmptyFacets);

            //Act
            var actual = _target.ParseTotalKeystrokesSavedResult(ReportTestData.FacetResultMonthlyWithoutSubFacet, ReportTestData.AutoCompleteReportRequestMonthly);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(13, actual.ChartData.Count);
        }

        /// <summary>
        /// Scenario: Test method of parsing the total keystrokes saved report yearly with previous year the data for chart 
        /// Expectation: Result should not be null and should return data for chart
        /// </summary>
        [TestMethod]
        public void ParseTotalKeystrokesSavedReportYearlyWithPreviousYearTest()
        {
            //Arrange
            _mocEmptyFacetFiller.Setup(x => x.FillEmptySubFacets(It.IsAny<FillEmptyFacetRequest>())).Returns(ReportTestData.EmptyFacets);

            //Act
            var actual = _target.ParseTotalKeystrokesSavedResult(ReportTestData.TotalKeystrokesSavedYearlyWithPreviousResult, ReportTestData.AutoCompleteReportRequestYearlyWithPreviousYear);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(2, actual.ChartData.Count);
            Assert.AreEqual("2020", actual.ChartData.ElementAt(0).Name);
            Assert.AreEqual(1986, actual.ChartData.ElementAt(0).TotalKeystrokesSavedCount);
            Assert.AreEqual("2021", actual.ChartData.ElementAt(1).Name);
            Assert.AreEqual(986, actual.ChartData.ElementAt(1).TotalKeystrokesSavedCount);
            Assert.AreEqual(2, actual.Years.Count);
            Assert.AreEqual(2, actual.PreviousYearChartData.Count);
            Assert.AreEqual("2019", actual.PreviousYearChartData.ElementAt(0).Name);
            Assert.AreEqual(0, actual.PreviousYearChartData.ElementAt(0).TotalKeystrokesSavedCount);
            Assert.AreEqual("2020", actual.PreviousYearChartData.ElementAt(1).Name);
            Assert.AreEqual(1986, actual.PreviousYearChartData.ElementAt(1).TotalKeystrokesSavedCount);
        }

        /// <summary>
        /// Scenario: Test method of parsing the unique users report yearly with previous year the data for chart 
        /// Expectation: Result should not be null and should return data for chart
        /// </summary>
        [TestMethod]
        public void ParseUniqueUsersReportYearlyWithPreviousYearTest()
        {
            //Arrange
            _mocEmptyFacetFiller.Setup(x => x.FillEmptySubFacets(It.IsAny<FillEmptyFacetRequest>())).Returns(ReportTestData.EmptyFacets);

            //Act
            var actual = _target.ParseUniqueUsersReport(ReportTestData.UniqueUsersWithPreviousYearResult, ReportTestData.AutoCompleteReportRequestYearlyWithPreviousYear);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(4, actual.ChartData.Count);
            Assert.AreEqual("Wet", actual.ChartData.ElementAt(0).Name);
            Assert.AreEqual(1, actual.ChartData.ElementAt(0).TotalCount);
            Assert.AreEqual("2020", actual.ChartData.ElementAt(0).Period);
            Assert.AreEqual("Thesaurus", actual.ChartData.ElementAt(1).Name);
            Assert.AreEqual(1, actual.ChartData.ElementAt(1).TotalCount);
            Assert.AreEqual("2021", actual.ChartData.ElementAt(1).Period);
            Assert.AreEqual(2, actual.Years.Count);
            Assert.AreEqual(2, actual.PreviousYearChartData.Count);
            Assert.AreEqual("Wet", actual.PreviousYearChartData.ElementAt(1).Name);
            Assert.AreEqual("2020", actual.PreviousYearChartData.ElementAt(1).Period);
            Assert.AreEqual(1, actual.PreviousYearChartData.ElementAt(1).TotalCount);
        }

        /// <summary>
        /// Scenario: Test method of parsing the total clicks report yearly with previous year the data for chart 
        /// Expectation: Result should not be null and should return data for chart
        /// </summary>
        [TestMethod]
        public void ParseTotalClicksReportYearlyWithPreviousYearTest()
        {
            //Arrange
            _mocEmptyFacetFiller.Setup(x => x.FillEmptySubFacets(It.IsAny<FillEmptyFacetRequest>())).Returns(ReportTestData.EmptyFacets);

            //Act
            var actual = _target.ParseTotalClicksReport(ReportTestData.AutoCompleteYearlyWithPreviousResult, ReportTestData.AutoCompleteReportRequestYearlyWithPreviousYear);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(2, actual.ChartData.Count);
            Assert.AreEqual("Wet", actual.ChartData.ElementAt(0).Name);
            Assert.AreEqual(3, actual.ChartData.ElementAt(0).TotalCount);
            Assert.AreEqual("2020", actual.ChartData.ElementAt(0).Period);
            Assert.AreEqual(2, actual.Years.Count);
            Assert.AreEqual(1, actual.PreviousYearChartData.Count);
            Assert.AreEqual("Wet", actual.PreviousYearChartData.ElementAt(0).Name);
            Assert.AreEqual("2020", actual.PreviousYearChartData.ElementAt(0).Period);
            Assert.AreEqual(3, actual.PreviousYearChartData.ElementAt(0).TotalCount);
        }

        /// <summary>
        /// Scenario: Test method of parsing the total clicks report yearly the data without sub facet for chart 
        /// Expectation: Result should not be null and should return data for chart
        /// </summary>
        [TestMethod]
        public void ParseTotalClicksReportYearlyWithoutSubFacetTest()
        {
            //Arrange
            _mocEmptyFacetFiller.Setup(x => x.FillEmptySubFacets(It.IsAny<FillEmptyFacetRequest>())).Returns(ReportTestData.EmptyFacets);

            //Act
            var actual = _target.ParseTotalClicksReport(ReportTestData.FacetResultYearlyWithoutSubFacet, ReportTestData.AutoCompleteYearlyReportRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(2, actual.ChartData.Count);
            Assert.AreEqual(2, actual.Years.Count);
            Assert.AreEqual("Wet", actual.ChartData.ElementAt(0).Name);
            Assert.AreEqual(3, actual.ChartData.ElementAt(0).TotalCount);
            Assert.AreEqual("2020", actual.ChartData.ElementAt(0).Period);
            Assert.AreEqual("Wet", actual.ChartData.ElementAt(1).Name);
            Assert.AreEqual("2021", actual.ChartData.ElementAt(1).Period);
            Assert.AreEqual(15, actual.ChartData.ElementAt(1).TotalCount);
        }

        /// <summary>
        /// Scenario: Test method of parsing the unique users report yearly the data without sub facet for chart 
        /// Expectation: Result should not be null and should return data for chart
        /// </summary>
        [TestMethod]
        public void ParseUniqueUsersReportYearlyWithoutSubFacetTest()
        {
            //Arrange
            _mocEmptyFacetFiller.Setup(x => x.FillEmptySubFacets(It.IsAny<FillEmptyFacetRequest>())).Returns(ReportTestData.EmptyFacets);

            //Act
            var actual = _target.ParseUniqueUsersReport(ReportTestData.ParseUniqueUsersYearlyWithoutSubFacet, ReportTestData.AutoCompleteReportRequestYearlyWithPreviousYear);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(2, actual.ChartData.Count);
            Assert.AreEqual(2, actual.ChartData.ElementAt(0).TotalCount);
            Assert.AreEqual("2020", actual.ChartData.ElementAt(0).Period);
            Assert.AreEqual(0, actual.ChartData.ElementAt(1).TotalCount);
            Assert.AreEqual("2021", actual.ChartData.ElementAt(1).Period);
            Assert.AreEqual(2, actual.Years.Count);
        }

        /// <summary>
        /// Scenario: Test method of parsing the position clicked histogram report Yearly with previous year the data for chart 
        /// Expectation: Result should not be null and should return data for chart
        /// </summary>
        [TestMethod]
        public void ParsePositionClickedHistogramReportYearlyWithPreviousYearTest()
        {
            //Arrange
            _mocEmptyFacetFiller.Setup(x => x.FillEmptySubFacets(It.IsAny<FillEmptyFacetRequest>())).Returns(ReportTestData.EmptyFacets);

            //Act
            var actual = _target.ParsePositionClickedHistogramReport(ReportTestData.PositionClickedHistogramYearlyWithPreviousResult, ReportTestData.AutoCompleteReportRequestYearlyWithPreviousYear);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(2, actual.ChartData.Count);
            Assert.AreEqual("1", actual.ChartData.ElementAt(0).Name);
            Assert.AreEqual(3, actual.ChartData.ElementAt(0).TotalCount);
            Assert.AreEqual("2020", actual.ChartData.ElementAt(0).Period);
            Assert.AreEqual("1", actual.ChartData.ElementAt(1).Name);
            Assert.AreEqual(10, actual.ChartData.ElementAt(1).TotalCount);
            Assert.AreEqual("2021", actual.ChartData.ElementAt(1).Period);
            Assert.AreEqual(2, actual.Years.Count);
            Assert.AreEqual(1, actual.PreviousYearChartData.Count);
            Assert.AreEqual("1", actual.PreviousYearChartData.ElementAt(0).Name);
            Assert.AreEqual("2020", actual.PreviousYearChartData.ElementAt(0).Period);
            Assert.AreEqual(3, actual.PreviousYearChartData.ElementAt(0).TotalCount);
        }

        /// <summary>
        /// Scenario: Test method of parsing the unique users report monthly without sub facet the data for chart 
        /// Expectation: Result should not be null and should return data for chart
        /// </summary>
        [TestMethod]
        public void ParseUniqueUsersReportMonthlyDataWithoutSubFacetTest()
        {
            //Arrange
            _mocEmptyFacetFiller.Setup(x => x.FillEmptySubFacets(It.IsAny<FillEmptyFacetRequest>())).Returns(ReportTestData.EmptyFacets);

            //Act
            var actual = _target.ParseUniqueUsersReport(ReportTestData.UniqueUsersMonthlyWithoutSubFacetResult, ReportTestData.AutoCompleteReportRequestMonthly);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(14, actual.ChartData.Count);
            Assert.AreEqual(11, actual.Years.Count);
        }

        #endregion
    }
}
