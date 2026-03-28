using LI.BusinessLayer.Report.Users;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Data.Repository.User;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Data;
using System.Globalization;

namespace LI.BusinessLayer.Test.Report.Users
{
    /// <summary>
    /// User activity metrics provider test class
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class UserActivityMetricsProviderTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private UserActivityMetricsProvider _target;

        /// <summary>
        /// The mock application user repository
        /// </summary>
        private Mock<IAppUserRepository> _mockAppUserRepository;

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
            _mockAppUserRepository = new Mock<IAppUserRepository>();
            _target = new UserActivityMetricsProvider(SubSiteCode.LegalIntelligence, _mockAppUserRepository.Object)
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
        /// Scenario: Test method to get user activity metrics summary.
        /// Expectation: Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void GetUserActivityMetricsSummaryTest()
        {
            //Arrange 
            _mockAppUserRepository.Setup(x => x.GetUserActivityMetrics(It.IsAny<bool>())).Returns(UserActivityMetricsSummary);

            //Act
            var actual = _target.GetUserActivityMetrics(false);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.Tables[0].Rows.Count);
            Assert.AreEqual(100, actual.Tables[0].Rows[0].Field<int>("TotalUsers"));
            Assert.AreEqual(2, actual.Tables[0].Rows[0].Field<int>("Nonusers"));
            Assert.AreEqual(5, actual.Tables[0].Rows[0].Field<int>("NonusersBetweenSixToTwelveMonths"));
            Assert.AreEqual(10, actual.Tables[0].Rows[0].Field<int>("NonusersBetweenThreeToSixMonths"));
            Assert.AreEqual(2, actual.Tables[0].Rows[0].Field<int>("NonusersMoreThanTwelveMonths"));
            Assert.AreEqual(90, actual.Tables[0].Rows[0].Field<int>("FirstThreeMonthsUsage"));
            Assert.AreEqual(2, actual.Tables[0].Rows[0].Field<double>("NonusersPercentage"));
            Assert.AreEqual(5, actual.Tables[0].Rows[0].Field<double>("NonusersBetweenSixToTwelveMonthsPercentage"));
            Assert.AreEqual(10, actual.Tables[0].Rows[0].Field<double>("NonusersBetweenThreeToSixMonthsPercentage"));
            Assert.AreEqual(2, actual.Tables[0].Rows[0].Field<double>("NonusersMoreThanTwelveMonthsPercentage"));
            Assert.AreEqual(90, actual.Tables[0].Rows[0].Field<double>("FirstThreeMonthsUsagePercentage"));
        }

        /// <summary>
        /// Scenario: Test method to get user activity metrics detail.
        /// Expectation: Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void GetUserActivityMetricsDetailTest()
        {
            //Arrange 
            _mockAppUserRepository.Setup(x => x.GetUserActivityMetrics(It.IsAny<bool>())).Returns(UserActivityMetricsDetails);

            //Act
            var actual = _target.GetUserActivityMetrics(true);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(3, actual.Tables[0].Rows.Count);
            Assert.AreEqual("Company A", actual.Tables[0].Rows[0].Field<string>("CompanyName"));
            Assert.AreEqual(50, actual.Tables[0].Rows[0].Field<int>("TotalUsers"));
            Assert.AreEqual(2, actual.Tables[0].Rows[0].Field<int>("Nonusers"));
            Assert.AreEqual(10, actual.Tables[0].Rows[0].Field<int>("NonusersBetweenSixToTwelveMonths"));
            Assert.AreEqual(7, actual.Tables[0].Rows[0].Field<int>("NonusersBetweenThreeToSixMonths"));
            Assert.AreEqual(0, actual.Tables[0].Rows[0].Field<int>("NonusersMoreThanTwelveMonths"));
            Assert.AreEqual(40, actual.Tables[0].Rows[0].Field<int>("FirstThreeMonthsUsage"));
            Assert.AreEqual(4, actual.Tables[0].Rows[0].Field<double>("NonusersPercentage"));
            Assert.AreEqual(20, actual.Tables[0].Rows[0].Field<double>("NonusersBetweenSixToTwelveMonthsPercentage"));
            Assert.AreEqual(14, actual.Tables[0].Rows[0].Field<double>("NonusersBetweenThreeToSixMonthsPercentage"));
            Assert.AreEqual(0, actual.Tables[0].Rows[0].Field<double>("NonusersMoreThanTwelveMonthsPercentage"));
            Assert.AreEqual(80, actual.Tables[0].Rows[0].Field<double>("FirstThreeMonthsUsagePercentage"));
            Assert.AreEqual("Company B", actual.Tables[0].Rows[1].Field<string>("CompanyName"));
            Assert.AreEqual(40, actual.Tables[0].Rows[1].Field<int>("TotalUsers"));
            Assert.AreEqual(3, actual.Tables[0].Rows[1].Field<int>("Nonusers"));
            Assert.AreEqual(2, actual.Tables[0].Rows[1].Field<int>("NonusersBetweenSixToTwelveMonths"));
            Assert.AreEqual(5, actual.Tables[0].Rows[1].Field<int>("NonusersBetweenThreeToSixMonths"));
            Assert.AreEqual(5, actual.Tables[0].Rows[1].Field<int>("NonusersMoreThanTwelveMonths"));
            Assert.AreEqual(38, actual.Tables[0].Rows[1].Field<int>("FirstThreeMonthsUsage"));
            Assert.AreEqual(8, actual.Tables[0].Rows[1].Field<double>("NonusersPercentage"));
            Assert.AreEqual(5, actual.Tables[0].Rows[1].Field<double>("NonusersBetweenSixToTwelveMonthsPercentage"));
            Assert.AreEqual(12, actual.Tables[0].Rows[1].Field<double>("NonusersBetweenThreeToSixMonthsPercentage"));
            Assert.AreEqual(12, actual.Tables[0].Rows[1].Field<double>("NonusersMoreThanTwelveMonthsPercentage"));
            Assert.AreEqual(95, actual.Tables[0].Rows[1].Field<double>("FirstThreeMonthsUsagePercentage"));
            Assert.AreEqual("Company C", actual.Tables[0].Rows[2].Field<string>("CompanyName"));
            Assert.AreEqual(10, actual.Tables[0].Rows[2].Field<int>("TotalUsers"));
            Assert.AreEqual(0, actual.Tables[0].Rows[2].Field<int>("Nonusers"));
            Assert.AreEqual(5, actual.Tables[0].Rows[2].Field<int>("NonusersBetweenSixToTwelveMonths"));
            Assert.AreEqual(2, actual.Tables[0].Rows[2].Field<int>("NonusersBetweenThreeToSixMonths"));
            Assert.AreEqual(0, actual.Tables[0].Rows[2].Field<int>("NonusersMoreThanTwelveMonths"));
            Assert.AreEqual(9, actual.Tables[0].Rows[2].Field<int>("FirstThreeMonthsUsage"));
            Assert.AreEqual(0, actual.Tables[0].Rows[2].Field<double>("NonusersPercentage"));
            Assert.AreEqual(50, actual.Tables[0].Rows[2].Field<double>("NonusersBetweenSixToTwelveMonthsPercentage"));
            Assert.AreEqual(20, actual.Tables[0].Rows[2].Field<double>("NonusersBetweenThreeToSixMonthsPercentage"));
            Assert.AreEqual(0, actual.Tables[0].Rows[2].Field<double>("NonusersMoreThanTwelveMonthsPercentage"));
            Assert.AreEqual(90, actual.Tables[0].Rows[2].Field<double>("FirstThreeMonthsUsagePercentage"));
        }

        /// <summary>
        /// Scenario: Test method to get user activity metrics when no data found.
        /// Expectation: Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void GetUserActivityMetricsWhenNoDataFoundTest()
        {
            //Arrange 
            _mockAppUserRepository.Setup(x => x.GetUserActivityMetrics(It.IsAny<bool>())).Returns((DataSet)null);

            //Act
            var actual = _target.GetUserActivityMetrics(false);

            //Assert
            Assert.IsNull(actual);
        }

        #endregion

        #region TestData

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

            var dataRow = dataTable.NewRow();
            dataRow["TotalUsers"] = 100;
            dataRow["Nonusers"] = 2;
            dataRow["NonusersBetweenSixToTwelveMonths"] = 5;
            dataRow["NonusersBetweenThreeToSixMonths"] = 10;
            dataRow["NonusersMoreThanTwelveMonths"] = 2;
            dataRow["FirstThreeMonthsUsage"] = 90;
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

            var dataRow = dataTable.NewRow();
            dataRow["CompanyName"] = "Company A";
            dataRow["TotalUsers"] = 50;
            dataRow["Nonusers"] = 2;
            dataRow["NonusersBetweenSixToTwelveMonths"] = 10;
            dataRow["NonusersBetweenThreeToSixMonths"] = 7;
            dataRow["NonusersMoreThanTwelveMonths"] = 0;
            dataRow["FirstThreeMonthsUsage"] = 40;
            dataTable.Rows.Add(dataRow);

            dataRow = dataTable.NewRow();
            dataRow["CompanyName"] = "Company B";
            dataRow["TotalUsers"] = 40;
            dataRow["Nonusers"] = 3;
            dataRow["NonusersBetweenSixToTwelveMonths"] = 2;
            dataRow["NonusersBetweenThreeToSixMonths"] = 5;
            dataRow["NonusersMoreThanTwelveMonths"] = 5;
            dataRow["FirstThreeMonthsUsage"] = 38;
            dataTable.Rows.Add(dataRow);

            dataRow = dataTable.NewRow();
            dataRow["CompanyName"] = "Company C";
            dataRow["TotalUsers"] = 10;
            dataRow["Nonusers"] = 0;
            dataRow["NonusersBetweenSixToTwelveMonths"] = 5;
            dataRow["NonusersBetweenThreeToSixMonths"] = 2;
            dataRow["NonusersMoreThanTwelveMonths"] = 0;
            dataRow["FirstThreeMonthsUsage"] = 9;
            dataTable.Rows.Add(dataRow);

            userActivityMetricsDetails.Tables.Add(dataTable);
            return userActivityMetricsDetails;
        }

        #endregion
    }
}
