using LI.BusinessLayer.Report.UserSatisfactionScore;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.Report;
using LI.Core.Extensions;
using LI.Model.BusinessModel.Reports;
using LI.Model.BusinessModel.Reports.UserSatisfactionScore;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;

namespace LI.BusinessLayer.Test.Report.UserSatisfactionScore
{
    /// <summary>
    /// Excel generator test class
    /// </summary>
    [TestClass]
    public class ExcelGeneratorTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IExcelGenerator _target;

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
            _target = new ExcelGenerator(SubSiteCode.LegalIntelligence)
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
        /// Scenario: Test "GetReportData" method.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void GetReportDataTest()
        {
            //Act
            var actual = _target.GetReportData(UserSatisfactionScoreReportRequest, UserSatisfactionScoreData());

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.Length > 0);
        }

        /// <summary>
        /// Scenario: Test "GetReportData" method with precious year data.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void GetReportPreviousYearDataTest()
        {
            //Act
            var actual = _target.GetReportData(UserSatisfactionScoreReportPreviousYearRequest, UserSatisfactionScorePreviousYearData());

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.Length > 0);
        }

        /// <summary>
        /// Scenario: Test "GetReportData" method compare with nps score.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void GetReportCompareWithNpsScoreDataTest()
        {
            //Act
            var actual = _target.GetReportData(UserSatisfactionScoreReportCompareWithNpsScoreRequest, UserSatisfactionScoreCompareWithNpsScoreData());

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.Length > 0);
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the user satisfaction score report request.
        /// </summary>
        /// <value>
        /// The user satisfaction score report request.
        /// </value>
        private static UserSatisfactionScoreReportRequest UserSatisfactionScoreReportRequest =>
            new UserSatisfactionScoreReportRequest
            {
                ReportOption = SearchReportGroup.CurrentPeriod,
                ReportPeriod = ReportPeriod.Week,
                StartDate = DateTime.Now.AddDays(-365).Date,
                EndDate = DateTime.Now.Date
            };

        /// <summary>
        /// Users the satisfaction score data.
        /// </summary>
        /// <returns>
        /// Returns User satisfaction score data
        /// </returns>
        private static UserSatisfactionScoreData UserSatisfactionScoreData()
        {
            var userSatisfactionScoreReportData = new UserSatisfactionScoreData();
            userSatisfactionScoreReportData.Charts.AddRange(ChartData);
            userSatisfactionScoreReportData.Years.AddRange(Year);
            return userSatisfactionScoreReportData;
        }

        /// <summary>
        /// Gets the user satisfaction score report previous year request.
        /// </summary>
        /// <value>
        /// The user satisfaction score report previous year request.
        /// </value>
        private static UserSatisfactionScoreReportRequest UserSatisfactionScoreReportPreviousYearRequest =>
            new UserSatisfactionScoreReportRequest
            {
                ReportOption = SearchReportGroup.PreviousYear,
                ReportPeriod = ReportPeriod.Quarter,
                StartDate = DateTime.Now.AddDays(-365).Date,
                EndDate = DateTime.Now.Date
            };

        /// <summary>
        /// Users the satisfaction score previous year data.
        /// </summary>
        /// <returns>
        /// Returns User satisfaction score data
        /// </returns>
        private static UserSatisfactionScoreData UserSatisfactionScorePreviousYearData()
        {
            var userSatisfactionScoreReportData = new UserSatisfactionScoreData();
            userSatisfactionScoreReportData.Charts.AddRange(ChartData);
            userSatisfactionScoreReportData.PreviousYearChartData.AddRange(PreviousYearChartData);
            userSatisfactionScoreReportData.Years.AddRange(Years);
            return userSatisfactionScoreReportData;
        }

        /// <summary>
        /// Gets the user satisfaction score report compare with NPS score request.
        /// </summary>
        /// <value>
        /// The user satisfaction score report compare with NPS score request.
        /// </value>
        private static UserSatisfactionScoreReportRequest UserSatisfactionScoreReportCompareWithNpsScoreRequest =>
            new UserSatisfactionScoreReportRequest
            {
                ReportOption = SearchReportGroup.NpsScore,
                ReportPeriod = ReportPeriod.Month,
                StartDate = DateTime.Now.AddDays(-365).Date,
                EndDate = DateTime.Now.Date
            };

        /// <summary>
        /// Users the satisfaction score compare with NPS score data.
        /// </summary>
        /// <returns>
        /// Returns User satisfaction score data
        /// </returns>
        private static UserSatisfactionScoreData UserSatisfactionScoreCompareWithNpsScoreData()
        {
            var userSatisfactionScoreReportData = new UserSatisfactionScoreData();
            userSatisfactionScoreReportData.Charts.AddRange(ChartData);
            userSatisfactionScoreReportData.NpsScoreData.AddRange(NpsScoreData);
            userSatisfactionScoreReportData.Years.AddRange(Years);
            return userSatisfactionScoreReportData;
        }

        /// <summary>
        /// Gets the chart data.
        /// </summary>
        /// <value>
        /// The chart data.
        /// </value>
        private static ICollection<ChartData> ChartData => new List<ChartData>
        {
            new ChartData{Name = "2023-01", Count = 12},
            new ChartData{Name = "2023-02", Count = 22},
            new ChartData{Name = "2023-03", Count = 32},
        };

        /// <summary>
        /// Gets the year.
        /// </summary>
        /// <value>
        /// The year.
        /// </value>
        private static ICollection<string> Year
        {
            get
            {
                return new List<string>
                {
                    "2023"
                };
            }
        }

        /// <summary>
        /// Gets the previous year chart data.
        /// </summary>
        /// <value>
        /// The previous year chart data.
        /// </value>
        private static ICollection<ChartData> PreviousYearChartData => new List<ChartData>
        {
            new ChartData{Name = "2022-01", Count = 15},
            new ChartData{Name = "2022-02", Count = 20},
            new ChartData{Name = "2022-03", Count = 40},
        };

        /// <summary>
        /// Gets the NPS score data.
        /// </summary>
        /// <value>
        /// The NPS score data.
        /// </value>
        private static ICollection<ChartData> NpsScoreData => new List<ChartData>
        {
            new ChartData{Name = "2023-01", Count = 100},
            new ChartData{Name = "2023-02", Count = 50},
            new ChartData{Name = "2023-03", Count = -100},
        };

        /// <summary>
        /// Gets the years.
        /// </summary>
        /// <value>
        /// The years.
        /// </value>
        private static ICollection<string> Years
        {
            get
            {
                return new List<string>
                {
                    "2023","2022"
                };
            }
        }

        #endregion
    }
}
