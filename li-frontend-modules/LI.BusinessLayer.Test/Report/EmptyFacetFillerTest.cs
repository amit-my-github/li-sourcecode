using LI.BusinessLayer.Report;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Solr.Field;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Linq;

namespace LI.BusinessLayer.Test.Report
{
    /// <summary>
    /// Empty facet filter test class
    /// </summary>
    [TestClass]
    public class EmptyFacetFillerTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IEmptyFacetFiller _target;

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
            _target = new EmptyFacetFiller("LI")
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
        /// Scenario: Test for fill empty sub facets for start quarter 
        /// Expectation: Result should not be null and should return facets
        /// </summary>
        [TestMethod]
        public void EmptyFacetSubFacetsForStartQuarterTest()
        {
            //Arrange
            const int expectedFacetCount = 1;
            var request = FillEmptyFacetRequestForStartPeriod;
            request.ChildType = AppUsageIndex.Quarter;

            //Act
            var actual = _target.FillEmptySubFacets(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedFacetCount, actual.Count, "Facet counts are not equal");
        }

        /// <summary>
        /// Scenario: Test for fill empty sub facets for end quarter 
        /// Expectation: Result should not be null and should return facets
        /// </summary>
        [TestMethod]
        public void EmptyFacetSubFacetsForEndQuarterTest()
        {
            //Arrange
            const int expectedFacetCount = 2;
            var request = FillEmptyFacetRequestForEndPeriod;
            request.ChildType = AppUsageIndex.Quarter;

            //Act
            var actual = _target.FillEmptySubFacets(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedFacetCount, actual.Count, "Facet counts are not equal");
        }

        /// <summary>
        /// Scenario: Test for fill empty sub facets for whole quarter 
        /// Expectation: Result should not be null and should return facets
        /// </summary>
        [TestMethod]
        public void EmptyFacetSubFacetsForWholeQuarterTest()
        {
            //Arrange
            const int expectedFacetCount = 4;
            var request = FillEmptyFacetRequest;
            request.ChildType = AppUsageIndex.Quarter;

            //Act
            var actual = _target.FillEmptySubFacets(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedFacetCount, actual.Count, "Facet counts are not equal");
        }

        /// <summary>
        /// Scenario: Test for fill empty sub facets for start month 
        /// Expectation: Result should not be null and should return facets
        /// </summary>
        [TestMethod]
        public void EmptyFacetSubFacetsForStartMonthTest()
        {
            //Arrange
            const int expectedFacetCount = 3;
            var request = FillEmptyFacetRequestForStartPeriod;
            request.ChildType = AppUsageIndex.Month;

            //Act
            var actual = _target.FillEmptySubFacets(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedFacetCount, actual.Count, "Facet counts are not equal");
        }

        /// <summary>
        /// Scenario: Test for fill empty sub facets for end month 
        /// Expectation: Result should not be null and should return facets
        /// </summary>
        [TestMethod]
        public void EmptyFacetSubFacetsForEndMonthTest()
        {
            //Arrange
            const int expectedFacetCount = 5;
            var request = FillEmptyFacetRequestForEndPeriod;
            request.ChildType = AppUsageIndex.Month;

            //Act
            var actual = _target.FillEmptySubFacets(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedFacetCount, actual.Count, "Facet counts are not equal");
        }

        /// <summary>
        /// Scenario: Test for fill empty sub facets for whole month 
        /// Expectation: Result should not be null and should return facets
        /// </summary>
        [TestMethod]
        public void EmptyFacetSubFacetsForWholeMonthTest()
        {
            //Arrange
            const int expectedFacetCount = 12;
            var request = FillEmptyFacetRequest;
            request.ChildType = AppUsageIndex.Month;

            //Act
            var actual = _target.FillEmptySubFacets(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedFacetCount, actual.Count, "Facet counts are not equal");
        }

        /// <summary>
        /// Scenario: Test for fill empty sub facets for start week 
        /// Expectation: Result should not be null and should return facets
        /// </summary>
        [TestMethod]
        public void EmptyFacetSubFacetsForStartWeekTest()
        {
            //Arrange
            const int expectedFacetCount = 53;
            var request = FillEmptyFacetRequestForStartPeriod;
            request.ChildType = AppUsageIndex.Week;

            //Act
            var actual = _target.FillEmptySubFacets(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedFacetCount, actual.Count, "Facet counts are not equal");
        }

        /// <summary>
        /// Scenario: Test for fill empty sub facets for end week 
        /// Expectation: Result should not be null and should return facets
        /// </summary>
        [TestMethod]
        public void EmptyFacetSubFacetsForEndWeekTest()
        {
            //Arrange
            const int expectedFacetCount = 3;
            var request = FillEmptyFacetRequestForEndPeriod;
            request.ChildType = AppUsageIndex.Week;

            //Act
            var actual = _target.FillEmptySubFacets(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedFacetCount, actual.Count, "Facet counts are not equal");
        }

        /// <summary>
        /// Scenario: Test for fill empty sub facets for whole week 
        /// Expectation: Result should not be null and should return facets
        /// </summary>
        [TestMethod]
        public void EmptyFacetSubFacetsForWholeWeekTest()
        {
            //Arrange
            const int expectedFacetCount = 53;
            var request = FillEmptyFacetRequest;
            request.ChildType = AppUsageIndex.Week;

            //Act
            var actual = _target.FillEmptySubFacets(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedFacetCount, actual.Count, "Facet counts are not equal");
        }

        /// <summary>
        /// Scenario: Test method "RefillFacets" to help generate weekly report for chart 
        /// Expectation: Result should not be null and should return data
        /// </summary>
        [TestMethod]
        public void RefillFacetsWeeklyTest()
        {
            //Arrange
            var facets = ReportTestData.WeekResult.JsonFacet.Facets;
            var key = facets.Keys.ElementAt(0);
            var startDate = new DateTime(2015, 02, 02);
            var endDate = new DateTime(2016, 02, 02);
            var periodData = GetPeriodData(startDate, endDate);

            //Act
            var actual = _target.RefillFacets(periodData[ReportUtility.StartYear], periodData[ReportUtility.EndYear], key, facets, periodData, new Dictionary<string, int>(), AppUsageIndex.Week);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(2, actual.Count);
            Assert.AreEqual("2015", actual.ElementAt(0).Value);
        }

        /// <summary>
        /// Scenario: Test method "RefillFacets" to help generate monthly report for chart 
        /// Expectation: Result should not be null and should return data
        /// </summary>
        [TestMethod]
        public void RefillFacetsMonthlyTest()
        {
            //Arrange
            var facets = ReportTestData.RefillFacetsMonthlyResult.JsonFacet.Facets;
            var key = facets.Keys.ElementAt(0);
            var startDate = new DateTime(2015, 02, 02);
            var endDate = new DateTime(2016, 02, 02);
            var periodData = GetPeriodData(startDate, endDate);

            //Act
            var actual = _target.RefillFacets(periodData[ReportUtility.StartYear], periodData[ReportUtility.EndYear], key, facets, periodData, new Dictionary<string, int>(), AppUsageIndex.Month);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(2, actual.Count);
            Assert.AreEqual("2015", actual.ElementAt(0).Value);
        }

        /// <summary>
        /// Scenario: Test method "RefillFacets" to help generate quarter report for chart 
        /// Expectation: Result should not be null and should return data
        /// </summary>
        [TestMethod]
        public void RefillFacetsQuarterTest()
        {
            //Arrange
            var facets = ReportTestData.RefillFacetsQuarterResult.JsonFacet.Facets;
            var key = facets.Keys.ElementAt(0);
            var startDate = new DateTime(2015, 02, 02);
            var endDate = new DateTime(2016, 02, 02);
            var periodData = GetPeriodData(startDate, endDate);

            //Act
            var actual = _target.RefillFacets(periodData[ReportUtility.StartYear], periodData[ReportUtility.EndYear], key, facets, periodData, new Dictionary<string, int>(), AppUsageIndex.Quarter);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(2, actual.Count);
            Assert.AreEqual("2015", actual.ElementAt(0).Value);
        }

        /// <summary>
        /// Scenario: Test method "RefillFacets" to help generate yearly report for chart 
        /// Expectation: Result should not be null and should return data
        /// </summary>
        [TestMethod]
        public void RefillFacetsYearlyTest()
        {
            //Arrange
            var facets = ReportTestData.YearlyResult.JsonFacet.Facets;
            var key = facets.Keys.ElementAt(0);
            var startDate = new DateTime(2015, 02, 02);
            var endDate = new DateTime(2016, 02, 02);
            var periodData = GetPeriodData(startDate, endDate);

            //Act
            var actual = _target.RefillFacets(periodData[ReportUtility.StartYear], periodData[ReportUtility.EndYear], key, facets, periodData, new Dictionary<string, int>(), ReportPeriod.Year);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(2, actual.Count);
            Assert.AreEqual("2015", actual.ElementAt(0).Value);
        }

        /// <summary>
        /// Scenario: Test method "RefillFacets" to help weekly the fill empty periods for sub face report for chart 
        /// Expectation: Result should not be null and should return data
        /// </summary>
        [TestMethod]
        public void WeeklyFillEmptyPeriodsForSubFaceTest()
        {
            //Arrange
            var facets = ReportTestData.WeeklyResult.JsonFacet.Facets;
            var key = facets.Keys.ElementAt(0);
            var startDate = new DateTime(2015, 02, 02);
            var endDate = new DateTime(2016, 02, 02);
            var periodData = GetPeriodData(startDate, endDate);

            //Act
            var actual = _target.RefillFacets(periodData[ReportUtility.StartYear], periodData[ReportUtility.EndYear], key, facets, periodData, new Dictionary<string, int>(), AppUsageIndex.Week);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(2, actual.Count);
            Assert.AreEqual("2015", actual.ElementAt(0).Value);
        }

        /// <summary>
        /// Scenario: Test method "RefillFacets" to help monthly the fill empty periods for sub face report for chart
        /// Expectation: Result should not be null and should return data
        /// </summary>
        [TestMethod]
        public void MonthlyFillEmptyPeriodsForSubFaceTest()
        {
            //Arrange
            var facets = ReportTestData.MonthResult.JsonFacet.Facets;
            var key = facets.Keys.ElementAt(0);
            var startDate = new DateTime(2015, 02, 02);
            var endDate = new DateTime(2016, 02, 02); 
            var periodData = GetPeriodData(startDate, endDate);

            //Act
            var actual = _target.RefillFacets(periodData[ReportUtility.StartYear], periodData[ReportUtility.EndYear], key, facets, periodData, new Dictionary<string, int>(), AppUsageIndex.Month);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(2, actual.Count);
            Assert.AreEqual("2015", actual.ElementAt(0).Value);
        }

        /// <summary>
        /// Scenario: Test method "RefillFacets" to help quarterly the fill empty periods for sub face report for chart
        /// Expectation: Result should not be null and should return data
        /// </summary>
        [TestMethod]
        public void QuarterlyFillEmptyPeriodsForSubFaceTest()
        {
            //Arrange
            var facets = ReportTestData.QuarterResult.JsonFacet.Facets;
            var key = facets.Keys.ElementAt(0);
            var startDate = new DateTime(2015, 02, 02);
            var endDate = new DateTime(2016, 02, 02);
            var periodData = GetPeriodData(startDate, endDate);

            //Act
            var actual = _target.RefillFacets(periodData[ReportUtility.StartYear], periodData[ReportUtility.EndYear], key, facets, periodData, new Dictionary<string, int>(), AppUsageIndex.Quarter);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(2, actual.Count);
            Assert.AreEqual("2015", actual.ElementAt(0).Value);
        }

        #endregion

        #region TestData

        /// <summary>
        /// Gets the fill empty facet request for start period.
        /// </summary>
        /// <value>
        /// The fill empty facet request for start period.
        /// </value>
        public static FillEmptyFacetRequest FillEmptyFacetRequestForStartPeriod
        {
            get
            {
                return new FillEmptyFacetRequest
                {
                    ChildType = AppUsageIndex.Quarter,
                    ParentValue = 2014,
                    PeriodData = PeriodData
                };
            }
        }

        /// <summary>
        /// Gets the fill empty facet request for end period.
        /// </summary>
        /// <value>
        /// The fill empty facet request for end period.
        /// </value>
        public static FillEmptyFacetRequest FillEmptyFacetRequestForEndPeriod
        {
            get
            {
                return new FillEmptyFacetRequest
                {
                    ChildType = AppUsageIndex.Quarter,
                    ParentValue = 2016,
                    PeriodData = PeriodData
                };
            }
        }

        /// <summary>
        /// Gets the fill empty facet request.
        /// </summary>
        /// <value>
        /// The fill empty facet request.
        /// </value>
        public static FillEmptyFacetRequest FillEmptyFacetRequest
        {
            get
            {
                return new FillEmptyFacetRequest
                {
                    ChildType = AppUsageIndex.Quarter,
                    ParentValue = 2015,
                    PeriodData = PeriodData
                };
            }
        }

        /// <summary>
        /// Gets the period data.
        /// </summary>
        /// <value>
        /// The period data.
        /// </value>
        public static Dictionary<string, int> PeriodData
        {
            get
            {
                return new Dictionary<string, int>
                {
                    {ReportUtility.StartYear,2014},
                    {ReportUtility.EndYear,2016},
                    {ReportUtility.StartQuarter,4},
                    {ReportUtility.EndQuarter,2},
                    {ReportUtility.StartMonth,10},
                    {ReportUtility.EndMonth,5},
                    {ReportUtility.StartWeek,1},
                    {ReportUtility.EndWeek,3}
                };
            }
        }

        /// <summary>
        /// Gets the period data.
        /// </summary>
        /// <param name="startDate">The start date.</param>
        /// <param name="endDate">The end date.</param>
        /// <returns>
        /// Returns Dictionary
        /// </returns>
        private static Dictionary<string, int> GetPeriodData(DateTime startDate, DateTime endDate)
        {
            var startPeriod = startDate.Date;
            var endPeriod = endDate.Date;
            return new Dictionary<string, int>
            {
                {ReportUtility.StartYear, startPeriod.Year},
                {ReportUtility.EndYear, endPeriod.Year},
                {ReportUtility.StartQuarter, Core.Globalization.Calendar.GetQuarter(startPeriod.Month)},
                {ReportUtility.EndQuarter, Core.Globalization.Calendar.GetQuarter(endPeriod.Month)},
                {ReportUtility.StartMonth, startPeriod.Month},
                {ReportUtility.EndMonth, endPeriod.Month},
                {ReportUtility.StartWeek, Core.Globalization.Calendar.GetWeek(startPeriod, DayOfWeek.Monday)},
                {ReportUtility.EndWeek, Core.Globalization.Calendar.GetWeek(endPeriod, DayOfWeek.Monday)}
            };
        }
   
        #endregion
    }
}