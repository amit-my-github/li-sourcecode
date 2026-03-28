using LI.BusinessLayer.Report.Users;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.Report;
using LI.Core.Extensions;
using LI.Core.Solr.Field;
using LI.Model.BusinessModel.Reports.Users;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;

namespace LI.BusinessLayer.Test.Report.Users
{
    /// <summary>
    /// Users report excel generator test class
    /// </summary>
    [TestClass]
    public class UsersReportExcelGeneratorTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private UsersReportExcelGenerator _target;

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
            _target = new UsersReportExcelGenerator("LI")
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
        /// Scenario: Test method with null request.
        /// Expectation: Result should be return empty.
        /// </summary>
        [TestMethod]
        public void ExportForNullRequestTest()
        {
            //Act
            var actual = _target.Export(null, UsersReportResponse);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Length);
        }

        /// <summary>
        /// Scenario: Test method for getting weekly export data
        /// Expectation: Result should not be null and should return data for export
        /// </summary>
        [TestMethod]
        public void GetWeeklyExportTest()
        {
            //Act
            var actual = _target.Export(UsersReportRequest, UsersReportResponse);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.Length > 0);
        }

        /// <summary>
        /// Scenario: Test method for getting monthly export data
        /// Expectation: Result should not be null and should return data for export
        /// </summary>
        [TestMethod]
        public void GetMonthlyExportTest()
        {
            //Arrange
            var request = UsersReportRequest;
            request.ReportPeriod = AppUsageIndex.Month;
            request.ReportOption = SearchReportGroup.CurrentPeriod;

            //Act
            var actual = _target.Export(request, UsersReportResponse);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.Length > 0);
        }

        /// <summary>
        /// Scenario: Test method for getting yearly export data
        /// Expectation: Result should not be null and should return data for export
        /// </summary>
        [TestMethod]
        public void GetYearlyExportTest()
        {
            //Arrange
            var request = UsersReportRequest;
            request.ReportPeriod = AppUsageIndex.Year;
            request.ReportOption = SearchReportGroup.CurrentPeriod;

            //Act
            var actual = _target.Export(request, UsersReportResponse);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.Length > 0);
        }

        /// <summary>
        /// Scenario: Test method for getting quarterly export data
        /// Expectation: Result should not be null and should return data for export
        /// </summary>
        [TestMethod]
        public void GetQuarterlyExportTest()
        {
            //Arrange
            var request = UsersReportRequest;
            request.ReportPeriod = AppUsageIndex.Quarter;
            request.ReportOption = SearchReportGroup.CurrentPeriod;

            //Act
            var actual = _target.Export(request, UsersReportResponse);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(3934, actual.Length);
        }

        /// <summary>
        /// Scenario: Test method for export with previous year data
        /// Expectation: Result should not be null and should return data for export
        /// </summary>
        [TestMethod]
        public void ExportWithPreviousYearTest()
        {
            //Arrange
            var request = UsersReportRequest;
            request.ReportOption = SearchReportGroup.PreviousYear;

            //Act   
            var actual = _target.Export(request, UsersReportResponsePreviousYearChartData);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.Length > 0);
        }

        /// <summary>
        /// Scenario: Test method to get user activity metrics.
        /// Expectation: Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void ExportUserActivityMetricsTest()
        {
            //Act
            var actual = _target.ExportUserActivityMetrics(UserActivityMetricsSummary(), UserActivityMetricsDetails());

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.Length > 0);
        }

        /// <summary>
        /// Scenario: Test method to get user activity metrics when no data found.
        /// Expectation: Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void ExportUserActivityMetricsWhenNoDataFoundTest()
        {
            //Act
            var actual = _target.ExportUserActivityMetrics(null, null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Length);
        }

        #endregion

        #region TestData     

        /// <summary>
        /// Gets the users report response.
        /// </summary>
        /// <value>
        /// The users report response.
        /// </value>
        private static UsersReportResponse UsersReportResponse
        {
            get
            {
                var usersReportResponse = new UsersReportResponse();
                usersReportResponse.ChartData.AddRange(ChartData);
                usersReportResponse.Years.AddRange(Years);
                usersReportResponse.SubSites.AddRange(SubSites);
                return usersReportResponse;
            }
        }

        /// <summary>
        /// Gets the users report response previous year chart data.
        /// </summary>
        /// <value>
        /// The users report response previous year chart data.
        /// </value>
        private static UsersReportResponse UsersReportResponsePreviousYearChartData
        {
            get
            {
                var usersReportResponse = new UsersReportResponse();
                usersReportResponse.ChartData.AddRange(ChartData);
                usersReportResponse.PreviousYearChartData.AddRange(PreviousYearChartData);
                usersReportResponse.Years.AddRange(Years);
                usersReportResponse.SubSites.AddRange(new List<string> { "LI" });
                return usersReportResponse;
            }
        }

        /// <summary>
        /// Gets the chart data.
        /// </summary>
        /// <value>
        /// The chart data.
        /// </value>
        public static ICollection<UsersReportChartData> ChartData => new List<UsersReportChartData>
        {
            new UsersReportChartData { Name = SubSiteCode.LegalIntelligence, Year ="2022", Period = "3", SubSiteUsers = new Dictionary<string, int> { { SubSiteCode.LegalIntelligence, 3 }, { SubSiteCode.TaxIntelligence, 1 } } },
            new UsersReportChartData { Name = SubSiteCode.LegalIntelligence, Year ="2022", Period = "2", SubSiteUsers = new Dictionary<string, int> { { SubSiteCode.LegalIntelligence, 5 } } },
            new UsersReportChartData { Name = SubSiteCode.TaxIntelligence, Year ="2022", Period = "4", SubSiteUsers = new Dictionary<string, int> { { SubSiteCode.TaxIntelligence, 0 } } },
            new UsersReportChartData { Name = SubSiteCode.PublicIntelligence, Year ="2022", Period = "5", SubSiteUsers = new Dictionary<string, int> { { SubSiteCode.LegalIntelligence, 0 }, { SubSiteCode.PublicIntelligence, 4 }, { SubSiteCode.TaxIntelligence, 0 } } }
        };

        /// <summary>
        /// Gets the previous year chart data.
        /// </summary>
        /// <value>
        /// The previous year chart data.
        /// </value>
        public static ICollection<UsersReportChartData> PreviousYearChartData => new List<UsersReportChartData>
        {
            new UsersReportChartData { Year ="2021" , Period = "4", SubSiteUsers = new Dictionary<string, int> { { SubSiteCode.LegalIntelligence, 10 }, { SubSiteCode.PublicIntelligence, 1 } } },
            new UsersReportChartData { Year ="2021" , Period = "2", SubSiteUsers = new Dictionary<string, int> { { SubSiteCode.LegalIntelligence, 0 } } },
            new UsersReportChartData { Year ="2021" , Period = "3", SubSiteUsers = new Dictionary<string, int> { { SubSiteCode.LegalIntelligence, 3 }, { SubSiteCode.TaxIntelligence, 1 } } },
            new UsersReportChartData { Year ="2021" , Period = "5", SubSiteUsers = new Dictionary<string, int> { { SubSiteCode.LegalIntelligence, 0 }, { SubSiteCode.PublicIntelligence, 1 }, { SubSiteCode.TaxIntelligence, 1 } } }
        };

        /// <summary>
        /// Gets the years.
        /// </summary>
        /// <value>
        /// The years.
        /// </value>
        private static ICollection<string> Years => new List<string> { "2022-02", "2022-03", "2022-04", "2022-05" };

        /// <summary>
        /// Gets the sub sites.
        /// </summary>
        /// <value>
        /// The sub sites.
        /// </value>
        private static ICollection<string> SubSites => new List<string> { "LI", "PI", "TI" };

        /// <summary>
        /// Gets the get users report request.
        /// </summary>
        /// <value>
        /// The get users report request.
        /// </value>
        public static UsersReportRequest UsersReportRequest
        {
            get
            {
                const string startDate = "01-01-2022";
                const string endDate = "01-01-2023";
                var request = new UsersReportRequest
                {
                    StartDate = Convert.ToDateTime(startDate, CultureInfo.InvariantCulture).Date,
                    EndDate = Convert.ToDateTime(endDate, CultureInfo.InvariantCulture).Date,
                    ReportPeriod = AppUsageIndex.Week,
                    ReportOption = SearchReportGroup.CurrentPeriod,
                    SubSiteId = null,
                };
                request.CompanyIds.AddRange(new List<int> { 1, 2, 3 });
                return request;
            }
        }

        /// <summary>
        /// User activity metrics summary.
        /// </summary>
        /// <returns>
        /// Returns user activity metrics summary
        /// </returns>
        private static DataSet UserActivityMetricsSummary()
        {
            var userActivityMetricsSummary = new DataSet { Locale = CultureInfo.InvariantCulture };
            var dataTable = new DataTable { Locale = CultureInfo.InvariantCulture };
            dataTable.Columns.Add("TotalUsers", typeof(int));
            dataTable.Columns.Add("Nonusers", typeof(int));
            dataTable.Columns.Add("NonusersBetweenSixToTwelveMonths", typeof(int));
            dataTable.Columns.Add("NonusersBetweenThreeToSixMonths", typeof(int));
            dataTable.Columns.Add("NonusersMoreThanTwelveMonths", typeof(int));
            dataTable.Columns.Add("FirstThreeMonthsUsage", typeof(int));
            dataTable.Columns.Add("NonusersPercentage", typeof(double));
            dataTable.Columns.Add("NonusersBetweenSixToTwelveMonthsPercentage", typeof(double));
            dataTable.Columns.Add("NonusersBetweenThreeToSixMonthsPercentage", typeof(double));
            dataTable.Columns.Add("NonusersMoreThanTwelveMonthsPercentage", typeof(double));
            dataTable.Columns.Add("FirstThreeMonthsUsagePercentage", typeof(double));

            var dataRow = dataTable.NewRow();
            dataRow["TotalUsers"] = 100;
            dataRow["Nonusers"] = 2;
            dataRow["NonusersBetweenSixToTwelveMonths"] = 5;
            dataRow["NonusersBetweenThreeToSixMonths"] = 10;
            dataRow["NonusersMoreThanTwelveMonths"] = 2;
            dataRow["FirstThreeMonthsUsage"] = 90;
            dataRow["NonusersPercentage"] = 2;
            dataRow["NonusersBetweenSixToTwelveMonthsPercentage"] = 5;
            dataRow["NonusersBetweenThreeToSixMonthsPercentage"] = 10;
            dataRow["NonusersMoreThanTwelveMonthsPercentage"] = 2;
            dataRow["FirstThreeMonthsUsagePercentage"] = 90;
            dataTable.Rows.Add(dataRow);

            userActivityMetricsSummary.Tables.Add(dataTable);
            return userActivityMetricsSummary;
        }

        /// <summary>
        /// User activity metrics details.
        /// </summary>
        /// <returns>
        /// Returns user activity metrics details
        /// </returns>
        private static DataSet UserActivityMetricsDetails()
        {
            var userActivityMetricsDetails = new DataSet { Locale = CultureInfo.InvariantCulture };
            var dataTable = new DataTable { Locale = CultureInfo.InvariantCulture };
            dataTable.Columns.Add("CompanyName", typeof(string));
            dataTable.Columns.Add("TotalUsers", typeof(int));
            dataTable.Columns.Add("Nonusers", typeof(int));
            dataTable.Columns.Add("NonusersBetweenSixToTwelveMonths", typeof(int));
            dataTable.Columns.Add("NonusersBetweenThreeToSixMonths", typeof(int));
            dataTable.Columns.Add("NonusersMoreThanTwelveMonths", typeof(int));
            dataTable.Columns.Add("FirstThreeMonthsUsage", typeof(int));
            dataTable.Columns.Add("NonusersPercentage", typeof(double));
            dataTable.Columns.Add("NonusersBetweenSixToTwelveMonthsPercentage", typeof(double));
            dataTable.Columns.Add("NonusersBetweenThreeToSixMonthsPercentage", typeof(double));
            dataTable.Columns.Add("NonusersMoreThanTwelveMonthsPercentage", typeof(double));
            dataTable.Columns.Add("FirstThreeMonthsUsagePercentage", typeof(double));

            var dataRow = dataTable.NewRow();
            dataRow["CompanyName"] = "Company A";
            dataRow["TotalUsers"] = 50;
            dataRow["Nonusers"] = 2;
            dataRow["NonusersBetweenSixToTwelveMonths"] = 10;
            dataRow["NonusersBetweenThreeToSixMonths"] = 7;
            dataRow["NonusersMoreThanTwelveMonths"] = 0;
            dataRow["FirstThreeMonthsUsage"] = 40;
            dataRow["NonusersPercentage"] = 4;
            dataRow["NonusersBetweenSixToTwelveMonthsPercentage"] = 20;
            dataRow["NonusersBetweenThreeToSixMonthsPercentage"] = 14;
            dataRow["NonusersMoreThanTwelveMonthsPercentage"] = 0;
            dataRow["FirstThreeMonthsUsagePercentage"] = 80;
            dataTable.Rows.Add(dataRow);

            dataRow = dataTable.NewRow();
            dataRow["CompanyName"] = "Company B";
            dataRow["TotalUsers"] = 40;
            dataRow["Nonusers"] = 3;
            dataRow["NonusersBetweenSixToTwelveMonths"] = 2;
            dataRow["NonusersBetweenThreeToSixMonths"] = 5;
            dataRow["NonusersMoreThanTwelveMonths"] = 5;
            dataRow["FirstThreeMonthsUsage"] = 38;
            dataRow["NonusersPercentage"] = 8;
            dataRow["NonusersBetweenSixToTwelveMonthsPercentage"] = 5;
            dataRow["NonusersBetweenThreeToSixMonthsPercentage"] = 12;
            dataRow["NonusersMoreThanTwelveMonthsPercentage"] = 12;
            dataRow["FirstThreeMonthsUsagePercentage"] = 95;
            dataTable.Rows.Add(dataRow);

            dataRow = dataTable.NewRow();
            dataRow["CompanyName"] = "Company C";
            dataRow["TotalUsers"] = 10;
            dataRow["Nonusers"] = 0;
            dataRow["NonusersBetweenSixToTwelveMonths"] = 5;
            dataRow["NonusersBetweenThreeToSixMonths"] = 2;
            dataRow["NonusersMoreThanTwelveMonths"] = 0;
            dataRow["FirstThreeMonthsUsage"] = 9;
            dataRow["NonusersPercentage"] = 0;
            dataRow["NonusersBetweenSixToTwelveMonthsPercentage"] = 50;
            dataRow["NonusersBetweenThreeToSixMonthsPercentage"] = 20;
            dataRow["NonusersMoreThanTwelveMonthsPercentage"] = 0;
            dataRow["FirstThreeMonthsUsagePercentage"] = 90;
            dataTable.Rows.Add(dataRow);

            userActivityMetricsDetails.Tables.Add(dataTable);
            return userActivityMetricsDetails;
        }

        #endregion
    }
}
