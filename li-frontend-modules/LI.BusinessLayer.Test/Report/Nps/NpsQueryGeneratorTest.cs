using LI.BusinessLayer.Report.Nps;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Model.BusinessModel.Content;
using LI.Model.BusinessModel.Nps;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Linq;

namespace LI.BusinessLayer.Test.Report.Nps
{
    /// <summary>
    /// NPS query generator test class
    /// </summary>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
    [TestClass]
    public class NpsQueryGeneratorTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private INpsQueryGenerator _target;

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the content of the text.
        /// </summary>
        /// <value>
        /// The content of the text.
        /// </value>
        public TextContent TextContent { get; set; }

        #endregion

        #region Additional test attributes

        /// <summary>
        /// Use TestInitialize to run code before running each test
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _target = new NpsQueryGenerator(SubSiteCode.DefaultSubSiteCode) { UiCultureCode = CultureCode.DutchNetherlands };
        }

        /// <summary>
        ///  Use TestCleanup to run code after running each test
        /// </summary>
        [TestCleanup]
        public void MyTestCleanup()
        {
            CleanupTest();
        }

        #endregion

        #region Methods

        /// <summary>
        /// Scenario: Test "GenerateReportPeriod" method for generate the net promoter score chart data by month sql query with week report period.
        /// Expectation: Result should not be null and response with empty dictionary.
        /// </summary>
        [TestMethod]
        public void NetPromoterScoreChartDataBySqlQueryWeekReportPeriodTest()
        {
            //Arrange
            var startDate = new DateTime(2019, 10, 01, 00, 00, 00);
            var endDate = new DateTime(2019, 10, 18, 00, 00, 00);
            var reportPeriod = ReportPeriod.Week;

            //Act
            var actual = _target.GenerateReportPeriod(startDate, endDate, reportPeriod);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Count);
        }

        /// <summary>
        /// Scenario: Test "GenerateReportPeriod" method for get month wish the NPS chart from the database.
        /// Expectation: Result should not be null and response as expected.
        /// </summary>
        [TestMethod]
        public void GenerateNetPromoterScoreChartDataBySqlQueryMonthTest()
        {
            //Arrange
            const string expectedMonth = "2019-10";
            var startDate = new DateTime(2019, 10, 01, 00, 00, 00);
            var endDate = new DateTime(2019, 10, 18, 00, 00, 00);
            var reportPeriod = ReportPeriod.Month;

            //Act
            var actual = _target.GenerateReportPeriod(startDate, endDate, reportPeriod);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.Count > 0);
            Assert.AreEqual(1, actual.Count);
            Assert.AreEqual(expectedMonth, actual.ElementAt(0).DisplayReportPeriod);
            Assert.AreEqual(startDate, actual.ElementAt(0).StartDate);
            Assert.AreEqual(endDate, actual.ElementAt(0).EndDate);
        }

        /// <summary>
        /// Scenario: Test "GenerateReportPeriod" method for get months wish the NPS chart from the database.
        /// Expectation: Result should not be null and response as expected.
        /// </summary>
        [TestMethod]
        public void GenerateNetPromoterScoreChartDataBySqlQueryMonthsTest()
        {
            //Arrange
            var startDate = new DateTime(2019, 09, 01, 00, 00, 00);
            var endDate = new DateTime(2019, 12, 18, 00, 00, 00);
            var reportPeriod = ReportPeriod.Month;

            //Act
            var actual = _target.GenerateReportPeriod(startDate, endDate, reportPeriod);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.Count > 0);
            Assert.AreEqual(GenerateNetPromoterScoreChartsDataByQueryMonths.Count, actual.Count);
            Assert.AreEqual(GenerateNetPromoterScoreChartsDataByQueryMonths.ElementAt(0).DisplayReportPeriod, actual.ElementAt(0).DisplayReportPeriod);
            Assert.AreEqual(GenerateNetPromoterScoreChartsDataByQueryMonths.ElementAt(0).StartDate, actual.ElementAt(0).StartDate);
            Assert.AreEqual(GenerateNetPromoterScoreChartsDataByQueryMonths.ElementAt(0).EndDate, actual.ElementAt(0).EndDate);
            Assert.AreEqual(GenerateNetPromoterScoreChartsDataByQueryMonths.ElementAt(1).DisplayReportPeriod, actual.ElementAt(1).DisplayReportPeriod);
            Assert.AreEqual(GenerateNetPromoterScoreChartsDataByQueryMonths.ElementAt(1).EndDate, actual.ElementAt(1).EndDate);
            Assert.AreEqual(GenerateNetPromoterScoreChartsDataByQueryMonths.ElementAt(1).StartDate, actual.ElementAt(1).StartDate);
            Assert.AreEqual(GenerateNetPromoterScoreChartsDataByQueryMonths.ElementAt(2).DisplayReportPeriod, actual.ElementAt(2).DisplayReportPeriod);
            Assert.AreEqual(GenerateNetPromoterScoreChartsDataByQueryMonths.ElementAt(2).EndDate, actual.ElementAt(2).EndDate);
            Assert.AreEqual(GenerateNetPromoterScoreChartsDataByQueryMonths.ElementAt(2).StartDate, actual.ElementAt(2).StartDate);
            Assert.AreEqual(GenerateNetPromoterScoreChartsDataByQueryMonths.ElementAt(3).DisplayReportPeriod, actual.ElementAt(3).DisplayReportPeriod);
            Assert.AreEqual(GenerateNetPromoterScoreChartsDataByQueryMonths.ElementAt(3).EndDate, actual.ElementAt(3).EndDate);
            Assert.AreEqual(GenerateNetPromoterScoreChartsDataByQueryMonths.ElementAt(3).StartDate, actual.ElementAt(3).StartDate);
        }

        /// <summary>
        /// Scenario: Test "GenerateReportPeriod" method for get two different month wish the NPS chart from the database.
        /// Expectation: Result should not be null and response as expected.
        /// </summary>
        [TestMethod]
        public void GenerateNetPromoterScoreChartDataBySqlQueryTwoDifferentMonthsTest()
        {
            //Arrange
            var startDate = new DateTime(2018, 12, 01, 00, 00, 00);
            var endDate = new DateTime(2019, 01, 18, 00, 00, 00);
            var reportPeriod = ReportPeriod.Month;

            //Act
            var actual = _target.GenerateReportPeriod(startDate, endDate, reportPeriod);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.Count > 0);
            Assert.AreEqual(2, actual.Count);
            Assert.AreEqual(GenerateNetPromoterScoreChartsDataByQueryMonthsOfTwoYear.ElementAt(0).DisplayReportPeriod, actual.ElementAt(0).DisplayReportPeriod);
            Assert.AreEqual(GenerateNetPromoterScoreChartsDataByQueryMonthsOfTwoYear.ElementAt(0).StartDate, actual.ElementAt(0).StartDate);
            Assert.AreEqual(GenerateNetPromoterScoreChartsDataByQueryMonthsOfTwoYear.ElementAt(0).EndDate, actual.ElementAt(0).EndDate);
            Assert.AreEqual(GenerateNetPromoterScoreChartsDataByQueryMonthsOfTwoYear.ElementAt(1).DisplayReportPeriod, actual.ElementAt(1).DisplayReportPeriod);
            Assert.AreEqual(GenerateNetPromoterScoreChartsDataByQueryMonthsOfTwoYear.ElementAt(1).StartDate, actual.ElementAt(1).StartDate);
            Assert.AreEqual(GenerateNetPromoterScoreChartsDataByQueryMonthsOfTwoYear.ElementAt(1).EndDate, actual.ElementAt(1).EndDate);
        }

        /// <summary>
        /// Scenario: Test "GenerateReportPeriod" method for get quarter wish the NPS chart from the database.
        /// Expectation: Result should not be null and response as expected.
        /// </summary>
        [TestMethod]
        public void GenerateNetPromoterScoreChartDataByQuarterSqlQueryTest()
        {
            //Arrange
            const string expectedQuarter = "2019-04";
            var startDate = new DateTime(2019, 10, 01, 00, 00, 00);
            var endDate = new DateTime(2019, 10, 18, 00, 00, 00);
            var reportPeriod = ReportPeriod.Quarter;

            //Act
            var actual = _target.GenerateReportPeriod(startDate, endDate, reportPeriod);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.Count > 0);
            Assert.AreEqual(1, actual.Count);
            Assert.AreEqual(expectedQuarter, actual.ElementAt(0).DisplayReportPeriod);
            Assert.AreEqual(startDate, actual.ElementAt(0).StartDate);
            Assert.AreEqual(endDate, actual.ElementAt(0).EndDate);
        }

        /// <summary>
        /// Scenario: Test "GenerateReportPeriod" method for get two different year's quarter wish the NPS chart from database.
        /// Expectation: Result should not be null and response as expected.
        /// </summary>
        [TestMethod]
        public void GenerateNetPromoterScoreChartDataByQuarterSqlQueryOfTwoYearTest()
        {
            //Arrange
            var startDate = new DateTime(2018, 12, 01, 00, 00, 00);
            var endDate = new DateTime(2019, 01, 18, 00, 00, 00);
            var reportPeriod = ReportPeriod.Quarter;

            //Act
            var actual = _target.GenerateReportPeriod(startDate, endDate, reportPeriod);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.Count > 0);
            Assert.AreEqual(2, actual.Count);
            Assert.AreEqual(GenerateNetPromoterScoreChartsDataByQuarterQueryOfOfTwoYear.ElementAt(0).DisplayReportPeriod, actual.ElementAt(0).DisplayReportPeriod);
            Assert.AreEqual(GenerateNetPromoterScoreChartsDataByQuarterQueryOfOfTwoYear.ElementAt(0).StartDate, actual.ElementAt(0).StartDate);
            Assert.AreEqual(GenerateNetPromoterScoreChartsDataByQuarterQueryOfOfTwoYear.ElementAt(0).EndDate, actual.ElementAt(0).EndDate);
            Assert.AreEqual(GenerateNetPromoterScoreChartsDataByQuarterQueryOfOfTwoYear.ElementAt(1).DisplayReportPeriod, actual.ElementAt(1).DisplayReportPeriod);
            Assert.AreEqual(GenerateNetPromoterScoreChartsDataByQuarterQueryOfOfTwoYear.ElementAt(1).StartDate, actual.ElementAt(1).StartDate);
            Assert.AreEqual(GenerateNetPromoterScoreChartsDataByQuarterQueryOfOfTwoYear.ElementAt(1).EndDate, actual.ElementAt(1).EndDate);
        }

        /// <summary>
        /// Scenario: Test "GenerateReportPeriod" method for get whole current year's quarter wish the NPS chart from database.
        /// Expectation: Result should not be null and response as expected.
        /// </summary>
        [TestMethod]
        public void GenerateNetPromoterScoreChartDataByQuarterSqlQueryOfCurrentYearTest()
        {
            //Arrange
            var startDate = new DateTime(2019, 01, 01, 00, 00, 00);
            var endDate = new DateTime(2019, 10, 18, 00, 00, 00);
            var reportPeriod = ReportPeriod.Quarter;

            //Act
            var actual = _target.GenerateReportPeriod(startDate, endDate, reportPeriod);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.Count > 0);
            Assert.AreEqual(4, actual.Count);
            Assert.AreEqual(GenerateNetPromoterScoreChartsDataByQuarterQueryOfCurrentYear.ElementAt(0).DisplayReportPeriod, actual.ElementAt(0).DisplayReportPeriod);
            Assert.AreEqual(GenerateNetPromoterScoreChartsDataByQuarterQueryOfCurrentYear.ElementAt(0).StartDate, actual.ElementAt(0).StartDate);
            Assert.AreEqual(GenerateNetPromoterScoreChartsDataByQuarterQueryOfCurrentYear.ElementAt(0).EndDate, actual.ElementAt(0).EndDate);
            Assert.AreEqual(GenerateNetPromoterScoreChartsDataByQuarterQueryOfCurrentYear.ElementAt(1).DisplayReportPeriod, actual.ElementAt(1).DisplayReportPeriod);
            Assert.AreEqual(GenerateNetPromoterScoreChartsDataByQuarterQueryOfCurrentYear.ElementAt(1).StartDate, actual.ElementAt(1).StartDate);
            Assert.AreEqual(GenerateNetPromoterScoreChartsDataByQuarterQueryOfCurrentYear.ElementAt(1).EndDate, actual.ElementAt(1).EndDate);
            Assert.AreEqual(GenerateNetPromoterScoreChartsDataByQuarterQueryOfCurrentYear.ElementAt(2).DisplayReportPeriod, actual.ElementAt(2).DisplayReportPeriod);
            Assert.AreEqual(GenerateNetPromoterScoreChartsDataByQuarterQueryOfCurrentYear.ElementAt(2).StartDate, actual.ElementAt(2).StartDate);
            Assert.AreEqual(GenerateNetPromoterScoreChartsDataByQuarterQueryOfCurrentYear.ElementAt(2).EndDate, actual.ElementAt(2).EndDate);
            Assert.AreEqual(GenerateNetPromoterScoreChartsDataByQuarterQueryOfCurrentYear.ElementAt(3).DisplayReportPeriod, actual.ElementAt(3).DisplayReportPeriod);
            Assert.AreEqual(GenerateNetPromoterScoreChartsDataByQuarterQueryOfCurrentYear.ElementAt(3).StartDate, actual.ElementAt(3).StartDate);
            Assert.AreEqual(GenerateNetPromoterScoreChartsDataByQuarterQueryOfCurrentYear.ElementAt(3).EndDate, actual.ElementAt(3).EndDate);
        }

        /// <summary>
        /// Scenario: Test "GenerateReportPeriod" method for get year wish the NPS chart from the database.
        /// Expectation: Result should not be null and response as expected.
        /// </summary>
        [TestMethod]
        public void GenerateNetPromoterScoreChartDataByYearSqlQueryTest()
        {
            //Arrange
            const string expectedYear = "2019";
            var startDate = new DateTime(2019, 01, 01, 00, 00, 00);
            var endDate = new DateTime(2019, 10, 18, 00, 00, 00);
            var reportPeriod = ReportPeriod.Year;

            //Act
            var actual = _target.GenerateReportPeriod(startDate, endDate, reportPeriod);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.Count > 0);
            Assert.AreEqual(1, actual.Count);
            Assert.AreEqual(expectedYear, actual.ElementAt(0).DisplayReportPeriod);
            Assert.AreEqual(startDate, actual.ElementAt(0).StartDate);
            Assert.AreEqual(endDate, actual.ElementAt(0).EndDate);
        }

        /// <summary>
        /// Scenario: Test "GenerateReportPeriod" method for get years wish the NPS chart from the database.
        /// Expectation: Result should not be null and response as expected.
        /// </summary>
        [TestMethod]
        public void GenerateNetPromoterScoreChartDataByYearsSqlQueryTest()
        {
            //Arrange
            var startDate = new DateTime(2018, 10, 01, 00, 00, 00);
            var endDate = new DateTime(2019, 10, 18, 00, 00, 00);
            var reportPeriod = ReportPeriod.Year;

            //Act
            var actual = _target.GenerateReportPeriod(startDate, endDate, reportPeriod);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.Count > 0);
            Assert.AreEqual(2, actual.Count);
            Assert.AreEqual(NetPromoterScoreChartsDataYears.ElementAt(0).DisplayReportPeriod, actual.ElementAt(0).DisplayReportPeriod);
            Assert.AreEqual(NetPromoterScoreChartsDataYears.ElementAt(0).StartDate, actual.ElementAt(0).StartDate);
            Assert.AreEqual(NetPromoterScoreChartsDataYears.ElementAt(0).EndDate, actual.ElementAt(0).EndDate);
            Assert.AreEqual(NetPromoterScoreChartsDataYears.ElementAt(1).DisplayReportPeriod, actual.ElementAt(1).DisplayReportPeriod);
            Assert.AreEqual(NetPromoterScoreChartsDataYears.ElementAt(1).StartDate, actual.ElementAt(1).StartDate);
            Assert.AreEqual(NetPromoterScoreChartsDataYears.ElementAt(1).EndDate, actual.ElementAt(1).EndDate);
        }

        /// <summary>
        /// Scenario: Test "GenerateReportPeriod" method for get year wish the NPS chart of the company from the database.
        /// Expectation: Result should not be null and response as expected.
        /// </summary>
        [TestMethod]
        public void GenerateNetPromoterScoreChartDataByYearSqlQueryForCompanyTest()
        {
            //Arrange
            const string expectedYear = "2019";
            var startDate = new DateTime(2019, 10, 01, 00, 00, 00);
            var endDate = new DateTime(2019, 10, 18, 00, 00, 00);
            var reportPeriod = ReportPeriod.Year;

            //Act
            var actual = _target.GenerateReportPeriod(startDate, endDate, reportPeriod);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.Count > 0);
            Assert.AreEqual(1, actual.Count);
            Assert.AreEqual(expectedYear, actual.ElementAt(0).DisplayReportPeriod);
            Assert.AreEqual(startDate, actual.ElementAt(0).StartDate);
            Assert.AreEqual(endDate, actual.ElementAt(0).EndDate);
        }       

        #endregion

        #region Testdata

        /// <summary>
        /// Gets the generate net promoter score charts data by query months.
        /// </summary>
        /// <value>
        /// The generate net promoter score charts data by query months.
        /// </value>
        private static ICollection<DatePeriod> GenerateNetPromoterScoreChartsDataByQueryMonths => new List<DatePeriod>
        {
            new DatePeriod { StartDate = new DateTime(2019, 9, 01, 00, 00, 00), EndDate = new DateTime(2019, 09, 30, 00, 00, 00) , DisplayReportPeriod = "2019-09"},
            new DatePeriod { StartDate = new DateTime(2019, 10, 01, 00, 00, 00), EndDate = new DateTime(2019, 10, 31, 00, 00, 00), DisplayReportPeriod = "2019-10"},
            new DatePeriod { StartDate = new DateTime(2019, 11, 01, 00, 00, 00), EndDate = new DateTime(2019, 11, 30, 00, 00, 00), DisplayReportPeriod = "2019-11"},
            new DatePeriod { StartDate = new DateTime(2019, 12, 01, 00, 00, 00), EndDate = new DateTime(2019, 12, 18, 00, 00, 00), DisplayReportPeriod = "2019-12"}
        };

        /// <summary>
        /// Gets the generate net promoter score charts data by quarter query of of two year.
        /// </summary>
        /// <value>
        /// The generate net promoter score charts data by quarter query of of two year.
        /// </value>
        private static ICollection<DatePeriod> GenerateNetPromoterScoreChartsDataByQuarterQueryOfOfTwoYear => new List<DatePeriod>
        {
             new DatePeriod { StartDate = new DateTime(2018, 12, 01, 00, 00, 00), EndDate = new DateTime(2018, 12, 31, 00, 00, 00), DisplayReportPeriod = "2018-04"},
             new DatePeriod { StartDate = new DateTime(2019, 01, 01, 00, 00, 00), EndDate = new DateTime(2019, 01, 18, 00, 00, 00), DisplayReportPeriod = "2019-01"}
        };

        /// <summary>
        /// Gets the generate net promoter score charts data by quarter query of current year.
        /// </summary>
        /// <value>
        /// The generate net promoter score charts data by quarter query of current year.
        /// </value>
        private static ICollection<DatePeriod> GenerateNetPromoterScoreChartsDataByQuarterQueryOfCurrentYear => new List<DatePeriod>
        {
            new DatePeriod { StartDate = new DateTime(2019, 01, 01, 00, 00, 00), EndDate = new DateTime(2019, 03, 31, 00, 00, 00), DisplayReportPeriod = "2019-01"},
            new DatePeriod { StartDate = new DateTime(2019, 04, 01, 00, 00, 00), EndDate = new DateTime(2019, 06, 30, 00, 00, 00), DisplayReportPeriod = "2019-02"},
            new DatePeriod { StartDate = new DateTime(2019, 07, 01, 00, 00, 00), EndDate = new DateTime(2019, 09, 30, 00, 00, 00), DisplayReportPeriod = "2019-03"},
            new DatePeriod { StartDate = new DateTime(2019, 10, 01, 00, 00, 00), EndDate = new DateTime(2019, 10, 18, 00, 00, 00), DisplayReportPeriod = "2019-04"}
        };

        /// <summary>
        /// Gets the net promoter score charts data years.
        /// </summary>
        /// <value>
        /// The net promoter score charts data years.
        /// </value>
        private static ICollection<DatePeriod> NetPromoterScoreChartsDataYears => new List<DatePeriod>
        {
            new DatePeriod { StartDate = new DateTime(2018, 10, 01, 00, 00, 00), EndDate = new DateTime(2018, 12, 31, 00, 00, 00), DisplayReportPeriod = "2018"},
            new DatePeriod { StartDate = new DateTime(2019, 01, 01, 00, 00, 00), EndDate = new DateTime(2019, 10, 18, 00, 00, 00), DisplayReportPeriod = "2019"}
        };

        /// <summary>
        /// Gets the generate net promoter score charts data by query months of two year.
        /// </summary>
        /// <value>
        /// The generate net promoter score charts data by query months of two year.
        /// </value>
        private static ICollection<DatePeriod> GenerateNetPromoterScoreChartsDataByQueryMonthsOfTwoYear => new List<DatePeriod>
        {
            new DatePeriod { StartDate = new DateTime(2018, 12, 01, 00, 00, 00), EndDate = new DateTime(2018, 12, 31, 00, 00, 00), DisplayReportPeriod = "2018-12"},
            new DatePeriod { StartDate = new DateTime(2019, 01, 01, 00, 00, 00), EndDate = new DateTime(2019, 01, 18, 00, 00, 00), DisplayReportPeriod = "2019-01"}
        };

        #endregion
    }
}