using LI.BusinessLayer.Report.Users;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.Report;
using LI.Core.Extensions;
using LI.Core.Solr.Field;
using LI.Model.BusinessModel.Reports.Users;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;

namespace LI.BusinessLayer.Test.Report.Users
{
    /// <summary>
    /// Users report exporter test class
    /// </summary>
    [TestClass]
    public class UsersReportExporterTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private UsersReportExporter _target;

        /// <summary>
        /// The mock users report chart
        /// </summary>
        private Mock<IUsersReportChart> _mockUsersReportChart;

        /// <summary>
        /// The mock users report excel generator
        /// </summary>
        private Mock<IUsersReportExcelGenerator> _mockUsersReportExcelGenerator;

        /// <summary>
        /// The mock user activity metrics provider
        /// </summary>
        private Mock<IUserActivityMetricsProvider> _mockUserActivityMetricsProvider;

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
            _mockUsersReportExcelGenerator = new Mock<IUsersReportExcelGenerator>();
            _mockUsersReportChart = new Mock<IUsersReportChart>();
            _mockUserActivityMetricsProvider = new Mock<IUserActivityMetricsProvider>();
            _target = new UsersReportExporter("LI", _mockUsersReportChart.Object, _mockUsersReportExcelGenerator.Object, _mockUserActivityMetricsProvider.Object)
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
        public void GetExportDataForNullRequestTest()
        {
            //Act
            var actual = _target.GetExportData(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Length);
        }

        /// <summary>
        /// Scenario: Test method for getting weekly export data
        /// Expectation: Result should not be null and should return data for export
        /// </summary>
        [TestMethod]
        public void GetWeeklyExportDataTest()
        {
            //Arrange
            _mockUsersReportChart.Setup(x => x.GetChartData(It.IsAny<UsersReportRequest>())).Returns(UsersReportResponse).Verifiable();
            _mockUsersReportExcelGenerator.Setup(x => x.Export(It.IsAny<UsersReportRequest>(), It.IsAny<UsersReportResponse>())).Returns(GetBytes).Verifiable();

            //Act
            var actual = _target.GetExportData(UsersReportRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(43, actual.Length);
            _mockUsersReportChart.Verify(x => x.GetChartData(It.IsAny<UsersReportRequest>()), Times.Once);
            _mockUsersReportExcelGenerator.Verify(x => x.Export(It.IsAny<UsersReportRequest>(), It.IsAny<UsersReportResponse>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method for getting monthly export data
        /// Expectation: Result should not be null and should return data for export
        /// </summary>
        [TestMethod]
        public void GetMonthlyExportDataTest()
        {
            //Arrange
            var request = UsersReportRequest;
            request.ReportPeriod = AppUsageIndex.Month;
            request.ReportOption = SearchReportGroup.CurrentPeriod;
            _mockUsersReportChart.Setup(x => x.GetChartData(It.IsAny<UsersReportRequest>())).Returns(UsersReportResponse).Verifiable();
            _mockUsersReportExcelGenerator.Setup(x => x.Export(It.IsAny<UsersReportRequest>(), It.IsAny<UsersReportResponse>())).Returns(GetBytes).Verifiable();

            //Act
            var actual = _target.GetExportData(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(43, actual.Length);
            _mockUsersReportChart.Verify(x => x.GetChartData(It.IsAny<UsersReportRequest>()), Times.Once);
            _mockUsersReportExcelGenerator.Verify(x => x.Export(It.IsAny<UsersReportRequest>(), It.IsAny<UsersReportResponse>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method for getting yearly export data
        /// Expectation: Result should not be null and should return data for export
        /// </summary>
        [TestMethod]
        public void GetYearlyExportDataTest()
        {
            //Arrange
            var request = UsersReportRequest;
            request.ReportPeriod = AppUsageIndex.Year;
            request.ReportOption = SearchReportGroup.CurrentPeriod;
            _mockUsersReportChart.Setup(x => x.GetChartData(It.IsAny<UsersReportRequest>())).Returns(UsersReportResponse).Verifiable();
            _mockUsersReportExcelGenerator.Setup(x => x.Export(It.IsAny<UsersReportRequest>(), It.IsAny<UsersReportResponse>())).Returns(GetBytes).Verifiable();

            //Act
            var actual = _target.GetExportData(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(43, actual.Length);
            _mockUsersReportChart.Verify(x => x.GetChartData(It.IsAny<UsersReportRequest>()), Times.Once);
            _mockUsersReportExcelGenerator.Verify(x => x.Export(It.IsAny<UsersReportRequest>(), It.IsAny<UsersReportResponse>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method for getting quarterly export data
        /// Expectation: Result should not be null and should return data for export
        /// </summary>
        [TestMethod]
        public void GetQuarterlyExportDataTest()
        {
            //Arrange
            var request = UsersReportRequest;
            request.ReportPeriod = AppUsageIndex.Quarter;
            request.ReportOption = SearchReportGroup.CurrentPeriod;
            _mockUsersReportChart.Setup(x => x.GetChartData(It.IsAny<UsersReportRequest>())).Returns(UsersReportResponse).Verifiable();
            _mockUsersReportExcelGenerator.Setup(x => x.Export(It.IsAny<UsersReportRequest>(), It.IsAny<UsersReportResponse>())).Returns(GetBytes).Verifiable();

            //Act
            var actual = _target.GetExportData(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(43, actual.Length);
            _mockUsersReportChart.Verify(x => x.GetChartData(It.IsAny<UsersReportRequest>()), Times.Once);
            _mockUsersReportExcelGenerator.Verify(x => x.Export(It.IsAny<UsersReportRequest>(), It.IsAny<UsersReportResponse>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method for getting export data with previous year data
        /// Expectation: Result should not be null and should return data for export
        /// </summary>
        [TestMethod]
        public void GetExportDataWithPreviousYearTest()
        {
            //Arrange
            var request = UsersReportRequest;
            request.ReportOption = SearchReportGroup.PreviousYear;
            request.SubSiteId = 1;
            _mockUsersReportChart.Setup(x => x.GetChartData(It.IsAny<UsersReportRequest>())).Returns(UsersReportResponsePreviousYearChartData).Verifiable();
            _mockUsersReportExcelGenerator.Setup(x => x.Export(It.IsAny<UsersReportRequest>(), It.IsAny<UsersReportResponse>())).Returns(GetBytes).Verifiable();

            //Act   
            var actual = _target.GetExportData(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(43, actual.Length);
            _mockUsersReportChart.Verify(x => x.GetChartData(It.IsAny<UsersReportRequest>()), Times.Once);
            _mockUsersReportExcelGenerator.Verify(x => x.Export(It.IsAny<UsersReportRequest>(), It.IsAny<UsersReportResponse>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method to get user activity metrics.
        /// Expectation: Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void GetUserActivityMetricsTest()
        {
            //Arrange
            _mockUserActivityMetricsProvider.Setup(x => x.GetUserActivityMetrics(false)).Returns(UserActivityMetricsSummary).Verifiable();
            _mockUserActivityMetricsProvider.Setup(x => x.GetUserActivityMetrics(true)).Returns(UserActivityMetricsDetails).Verifiable();
            _mockUsersReportExcelGenerator.Setup(x => x.ExportUserActivityMetrics(It.IsAny<DataSet>(), It.IsAny<DataSet>())).Returns(GetBytes).Verifiable();

            //Act
            var actual = _target.GetUserActivityMetrics();

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.Length > 0);
            _mockUserActivityMetricsProvider.Verify(x => x.GetUserActivityMetrics(It.IsAny<bool>()), Times.Exactly(2));
            _mockUsersReportExcelGenerator.Verify(x => x.ExportUserActivityMetrics(It.IsAny<DataSet>(), It.IsAny<DataSet>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method to get user activity metrics when no data found.
        /// Expectation: Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void GetUserActivityMetricsWhenNoDataFoundTest()
        {
            //Arrange
            _mockUserActivityMetricsProvider.Setup(x => x.GetUserActivityMetrics(false)).Returns((DataSet)null).Verifiable();
            _mockUserActivityMetricsProvider.Setup(x => x.GetUserActivityMetrics(true)).Returns((DataSet)null).Verifiable();

            //Act
            var actual = _target.GetUserActivityMetrics();

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Length);
            _mockUserActivityMetricsProvider.Verify(x => x.GetUserActivityMetrics(It.IsAny<bool>()), Times.Exactly(2));
            _mockUsersReportExcelGenerator.Verify(x => x.ExportUserActivityMetrics(It.IsAny<DataSet>(), It.IsAny<DataSet>()), Times.Never);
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
            new UsersReportChartData { Name = SubSiteCode.LegalIntelligence, Year ="2022" , Period = "3",  Count = 3 },
            new UsersReportChartData { Name = SubSiteCode.PublicIntelligence, Year ="2022" , Period = "3",  Count = 3 },
            new UsersReportChartData { Name = SubSiteCode.LegalIntelligence, Year ="2022" , Period = "2",  Count = 5 },
            new UsersReportChartData { Name = SubSiteCode.TaxIntelligence, Year ="2022" , Period = "4",  Count = 0 },
            new UsersReportChartData { Name = SubSiteCode.PublicIntelligence, Year ="2022" , Period = "5",  Count = 4 }
        };

        /// <summary>
        /// Gets the previous year chart data.
        /// </summary>
        /// <value>
        /// The previous year chart data.
        /// </value>
        public static ICollection<UsersReportChartData> PreviousYearChartData => new List<UsersReportChartData>
        {
            new UsersReportChartData { Name = SubSiteCode.LegalIntelligence, Year ="2021" , Period = "4",  Count = 10 },
            new UsersReportChartData { Name = SubSiteCode.LegalIntelligence, Year ="2021" , Period = "2",  Count = 0 },
            new UsersReportChartData { Name = SubSiteCode.LegalIntelligence, Year ="2021" , Period = "3",  Count = 3 },
            new UsersReportChartData { Name = SubSiteCode.LegalIntelligence, Year ="2021" , Period = "5",  Count = 0 }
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
        /// Gets the get bytes.
        /// </summary>
        /// <value>
        /// The get bytes.
        /// </value>
        private static byte[] GetBytes => Convert.FromBase64String("R0lGODlhAQABAIAAAAAAAAAAACH5BAAAAAAALAAAAAABAAEAAAICTAEAOw==");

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
