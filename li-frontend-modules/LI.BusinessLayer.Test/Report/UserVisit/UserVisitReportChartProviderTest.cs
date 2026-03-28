using LI.BusinessLayer.Company;
using LI.BusinessLayer.Report.UserVisit;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.Report;
using LI.Core.Extensions;
using LI.Model.BusinessModel.Company;
using LI.Model.BusinessModel.Reports;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Globalization;

namespace LI.BusinessLayer.Test.Report.UserVisit
{
    /// <summary>
    /// User visit report chart provider test.
    /// </summary>
    [TestClass]
    public class UserVisitReportChartProviderTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target.
        /// </summary>
        private UserVisitReportChartProvider _target;

        /// <summary>
        /// The export
        /// </summary>
        private Mock<IChart> _mockChart;

        /// <summary>
        /// The search type repository.
        /// </summary>
        private Mock<IDrilldown> _mockDrilldown;

        /// <summary>
        /// The company list provider.
        /// </summary>
        private Mock<ICompanyListProvider> _mockCompanyListProvider;

        #endregion

        #region Additional test attributes

        /// <summary>
        /// Use TestInitialize to run code before running each test
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _mockChart = new Mock<IChart>();
            _mockDrilldown = new Mock<IDrilldown>();
            _mockCompanyListProvider = new Mock<ICompanyListProvider>();
            _target = new UserVisitReportChartProvider("LI", _mockChart.Object, _mockDrilldown.Object, _mockCompanyListProvider.Object)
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
        /// Scenario: Test method for getting chart data
        /// Expectation: Result should not be null
        /// </summary>
        [TestMethod]
        public void GetChartTest()
        {
            //Arrange
            _mockCompanyListProvider.Setup(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<bool>())).Returns(CompanyData);
            _mockChart.Setup(x => x.GetChartData(It.IsAny<UserVisitReportRequest>())).Returns(VisitUsageReportData);

            //Act
            var actual = _target.GetChart(UserVisitReportRequestWeeklyDemo);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test method for getting chart data where request is null
        /// Expectation: Result should be null
        /// </summary>
        [TestMethod]
        public void GetChartNullTest()
        {
            //Act
            var actual = _target.GetChart(null);

            //Assert
            Assert.AreEqual(null, actual);
        }

        /// <summary>
        /// Scenario: Test method for getting chart weekly data
        /// Expectation: Result should not be null
        /// </summary>
        [TestMethod]
        public void GetChartWeeklyPeriodTest()
        {
            //Arrange
            _mockCompanyListProvider.Setup(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<bool>())).Returns(CompanyData);
            _mockChart.Setup(x => x.GetChartData(It.IsAny<UserVisitReportRequest>())).Returns(VisitUsageReportData);

            //Act
            var actual = _target.GetChart(UserVisitReportWeeklyTypeData);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test method for getting chart quarterly data
        /// Expectation: Result should not be null
        /// </summary>
        [TestMethod]
        public void GetChartQuarterlyPeriodTest()
        {
            //Arrange
            _mockCompanyListProvider.Setup(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<bool>())).Returns(CompanyData);
            _mockChart.Setup(x => x.GetChartData(It.IsAny<UserVisitReportRequest>())).Returns(VisitUsageReportData);

            //Act
            var actual = _target.GetChart(UserVisitReportQuarterlyTypeData);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test method for getting chart monthly data
        /// Expectation: Result should not be null
        /// </summary>
        [TestMethod]
        public void GetChartMonthlyPeriodTest()
        {
            //Arrange
            _mockCompanyListProvider.Setup(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<bool>())).Returns(CompanyData);
            _mockChart.Setup(x => x.GetChartData(It.IsAny<UserVisitReportRequest>())).Returns(VisitUsageReportData);

            //Act
            var actual = _target.GetChart(UserVisitReportMonthlyTypeData);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test method for getting chart yearly data
        /// Expectation: Result should not be null
        /// </summary>
        [TestMethod]
        public void GetChartYearlyPeriodTest()
        {
            //Arrange
            _mockCompanyListProvider.Setup(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<bool>())).Returns(CompanyData);
            _mockChart.Setup(x => x.GetChartData(It.IsAny<UserVisitReportRequest>())).Returns(VisitUsageReportData);

            //Act
            var actual = _target.GetChart(UserVisitReportYearlyTypeData);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test method for getting drill down where request is null.
        /// Expectation: Result should be null
        /// </summary>
        [TestMethod]
        public void GetDrilldownNullTest()
        {
            //Act
            var actual = _target.GetDrilldown(null);

            //Assert
            Assert.AreEqual(null, actual);
        }

        /// <summary>
        /// Scenario: Test method for getting drill down weekly data
        /// Expectation: Result should not be null
        /// </summary>
        [TestMethod]
        public void GetDrilldownWeeklyTest()
        {
            //Arrange
            _mockCompanyListProvider.Setup(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<bool>())).Returns(CompanyData);
            _mockDrilldown.Setup(x => x.GetDrilldownData(It.IsAny<UserVisitReportRequest>())).Returns(VisitUsageReportData);

            //Act
            var actual = _target.GetDrilldown(UserVisitReportRequestWeeklyDemo);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test method for getting drill down quarterly data
        /// Expectation: Result should not be null and should return data for export
        /// </summary>
        [TestMethod]
        public void GetDrilldownQuarterlyTest()
        {
            //Arrange
            _mockCompanyListProvider.Setup(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<bool>())).Returns(CompanyData);
            _mockDrilldown.Setup(x => x.GetDrilldownData(It.IsAny<UserVisitReportRequest>())).Returns(VisitUsageReportData);

            //Act
            var actual = _target.GetDrilldown(UserVisitReportRequestQuarterlyDemo);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test method for getting drill down monthly first Quarter data
        /// Expectation: Result should not be null
        /// </summary>
        [TestMethod]
        public void GetDrilldownMonthlyFirstQuarterTest()
        {
            //Arrange
            _mockCompanyListProvider.Setup(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<bool>())).Returns(CompanyData);
            _mockDrilldown.Setup(x => x.GetDrilldownData(It.IsAny<UserVisitReportRequest>())).Returns(VisitUsageReportData);

            //Act
            var actual = _target.GetDrilldown(UserVisitReportRequestMonthlyFirstQuarterDemo);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test method for getting drill down monthly second Quarter data
        /// Expectation: Result should not be null
        /// </summary>
        [TestMethod]
        public void GetDrilldownMonthlySecondQuarterTest()
        {
            //Arrange
            _mockCompanyListProvider.Setup(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<bool>())).Returns(CompanyData);
            _mockDrilldown.Setup(x => x.GetDrilldownData(It.IsAny<UserVisitReportRequest>())).Returns(VisitUsageReportData);

            //Act
            var actual = _target.GetDrilldown(UserVisitReportRequestMonthlySecondQuarterDemo);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test method for getting drill down monthly third Quarter data
        /// Expectation: Result should not be null
        /// </summary>
        [TestMethod]
        public void GetDrilldownMonthlyThirdQuarterTest()
        {
            //Arrange
            _mockCompanyListProvider.Setup(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<bool>())).Returns(CompanyData);
            _mockDrilldown.Setup(x => x.GetDrilldownData(It.IsAny<UserVisitReportRequest>())).Returns(VisitUsageReportData);

            //Act
            var actual = _target.GetDrilldown(UserVisitReportRequestMonthlyThirdQuarterDemo);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test method for getting drill down monthly fourth Quarter data
        /// Expectation: Result should not be null
        /// </summary>
        [TestMethod]
        public void GetDrilldownMonthlyFourthQuarterTest()
        {
            //Arrange
            _mockCompanyListProvider.Setup(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<bool>())).Returns(CompanyData);
            _mockDrilldown.Setup(x => x.GetDrilldownData(It.IsAny<UserVisitReportRequest>())).Returns(VisitUsageReportData);

            //Act
            var actual = _target.GetDrilldown(UserVisitReportRequestMonthlyFourthQuarterDemo);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test method for getting drill down monthly data
        /// Expectation: Result should not be null
        /// </summary>
        [TestMethod]
        public void GetDrilldownMonthlyTest()
        {
            //Arrange
            _mockCompanyListProvider.Setup(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<bool>())).Returns(CompanyData);
            _mockDrilldown.Setup(x => x.GetDrilldownData(It.IsAny<UserVisitReportRequest>())).Returns(VisitUsageReportData);

            //Act
            var actual = _target.GetDrilldown(UserVisitReportRequestMonthlySecondQuarterDemo);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test method for getting drill down yearly data
        /// Expectation: Result should not be null
        /// </summary>
        [TestMethod]
        public void GetDrilldownYearlyTest()
        {
            //Arrange
            _mockCompanyListProvider.Setup(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<bool>())).Returns(CompanyData);
            _mockDrilldown.Setup(x => x.GetDrilldownData(It.IsAny<UserVisitReportRequest>())).Returns(VisitUsageReportData);

            //Act
            var actual = _target.GetDrilldown(UserVisitReportRequestYearlyDemo);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test method for getting chart null company data
        /// Expectation: Result should not be null 
        /// </summary>
        [TestMethod]
        public void GetChartNullCompanyTest()
        {
            //Arrange
            _mockCompanyListProvider.Setup(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<bool>())).Returns(CompanyData);
            _mockChart.Setup(x => x.GetChartData(It.IsAny<UserVisitReportRequest>())).Returns(VisitUsageReportData);

            //Act
            var actual = _target.GetChart(UserVisitReportRequestWithoutCompany);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test method for getting drill down null company data
        /// Expectation: Result should not be null
        /// </summary>
        [TestMethod]
        public void GetDrilldownNullCompanyTest()
        {
            //Arrange
            _mockCompanyListProvider.Setup(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<bool>())).Returns(CompanyData);
            _mockDrilldown.Setup(x => x.GetDrilldownData(It.IsAny<UserVisitReportRequest>())).Returns(VisitUsageReportData);

            //Act
            var actual = _target.GetDrilldown(UserVisitReportRequestWithoutCompany);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test method for getting the user visit chart data where request is null
        /// Expectation: Result should be null
        /// </summary>
        [TestMethod]
        public void GetUserVisitChartNullTest()
        {
            //Act
            var actual = _target.GetUserVisitChart(null);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test method for getting the user visit chart monthly data
        /// Expectation: Result should not be null
        /// </summary>
        [TestMethod]
        public void GetUserVisitChartMonthlyPeriodTest()
        {
            //Arrange
            _mockCompanyListProvider.Setup(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<bool>())).Returns(CompanyData);
            _mockChart.Setup(x => x.GetUserVisitChart(It.IsAny<Model.BusinessModel.Reports.GeneralReport.UserVisitReportRequest>())).Returns(VisitUsageReportDataForUserVisitChart);

            //Act
            var actual = _target.GetUserVisitChart(UserVisitReportMonthlyTypeRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(13, actual.UniqueUserData.Count);
            Assert.AreEqual(13, actual.PreviousYearChartData.Count);
        }

        /// <summary>
        /// Scenario: Test method for getting the user visit chart null company data
        /// Expectation: Result should not be null 
        /// </summary>
        [TestMethod]
        public void GetUserVisitChartNullCompanyTest()
        {
            //Arrange
            _mockCompanyListProvider.Setup(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<bool>())).Returns(CompanyData);
            _mockChart.Setup(x => x.GetUserVisitChart(It.IsAny<Model.BusinessModel.Reports.GeneralReport.UserVisitReportRequest>())).Returns(VisitUsageReportDataForUserVisitChart);

            //Act
            var actual = _target.GetUserVisitChart(UserVisitReportMonthlyTypeRequestWithoutCompany);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(13, actual.UniqueUserData.Count);
            Assert.AreEqual(13, actual.PreviousYearChartData.Count);
        }

        /// <summary>
        /// Scenario: Test method for getting the user visit chart with account data
        /// Expectation: Result should not be null 
        /// </summary>
        [TestMethod]
        public void GetUserVisitChartWithAccountTest()
        {
            //Arrange
            _mockCompanyListProvider.Setup(x => x.GetCompanyIdsByAccountManagers(It.IsAny<ICollection<string>>())).Returns(new List<int> { 1, 2, 3 });
            _mockChart.Setup(x => x.GetUserVisitChart(It.IsAny<Model.BusinessModel.Reports.GeneralReport.UserVisitReportRequest>())).Returns(VisitUsageReportDataForUserVisitChart);

            //Act
            var actual = _target.GetUserVisitChart(UserVisitReportMonthlyTypeRequestWithAccount);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(13, actual.UniqueUserData.Count);
            Assert.AreEqual(13, actual.PreviousYearChartData.Count);
        }

        #endregion

        #region TestData

        /// <summary>
        /// Gets the company data.
        /// </summary>
        /// <value>
        /// The company data.
        /// </value>
        private static List<CompanyData> CompanyData
        {
            get
            {
                return new List<CompanyData>
                    {
                        new CompanyData{CompanyId = 1,CompanyName = "Test1"},
                        new CompanyData{CompanyId = 2,CompanyName = "Test2"},
                        new CompanyData{CompanyId = 3,CompanyName = "Test3"}
                    };
            }
        }

        /// <summary>
        /// Gets the user visit report request quarterly demo.
        /// </summary>
        /// <value>
        /// The user visit report request quarterly demo.
        /// </value>
        private static UserVisitReportRequest UserVisitReportRequestQuarterlyDemo
        {
            get
            {
                const string startDate = "10-09-2015";
                const string endDate = "10-12-2015";
                return new UserVisitReportRequest
                {
                    ApplicationId = 1,
                    CompanyIds = new List<int> { 1, 2, 3 },
                    DepartmentName = "IT",
                    FunctionName = "IT",
                    StartDate = Convert.ToDateTime(startDate, CultureInfo.InvariantCulture).Date,
                    EndDate = Convert.ToDateTime(endDate, CultureInfo.InvariantCulture).Date,
                    ReportPeriod = Core.Solr.Field.AppUsageIndex.Quarter,
                    FilterQueryData = FirstFilterQueryData,
                    Sites = new List<int> { 1, 2, 3 },
                    SearchTypeIds = new List<string> { "31", "32", "34" }
                };
            }
        }

        /// <summary>
        /// Gets the user visit report request monthly first quarter demo.
        /// </summary>
        /// <value>
        /// The user visit report request monthly first quarter demo.
        /// </value>
        private static UserVisitReportRequest UserVisitReportRequestMonthlyFirstQuarterDemo
        {
            get
            {
                const string startDate = "02-02-2014";
                const string endDate = "08-08-2016";
                return new UserVisitReportRequest
                {
                    ApplicationId = 1,
                    CompanyIds = new List<int> { 1, 2, 3 },
                    DepartmentName = "IT",
                    FunctionName = "IT",
                    StartDate = Convert.ToDateTime(startDate, CultureInfo.InvariantCulture).Date,
                    EndDate = Convert.ToDateTime(endDate, CultureInfo.InvariantCulture).Date,
                    ReportPeriod = Core.Solr.Field.AppUsageIndex.Month,
                    FilterQueryData = FirstFilterQueryData,
                    Sites = new List<int> { 1, 2, 3 },
                    SearchTypeIds = new List<string> { "31", "32", "34" }
                };
            }
        }

        /// <summary>
        /// Gets the user visit report request monthly second quarter demo.
        /// </summary>
        /// <value>
        /// The user visit report request monthly second quarter demo.
        /// </value>
        private static UserVisitReportRequest UserVisitReportRequestMonthlySecondQuarterDemo
        {
            get
            {
                const string startDate = "10-03-2014";
                const string endDate = "10-09-2015";
                return new UserVisitReportRequest
                {
                    ApplicationId = 1,
                    CompanyIds = new List<int> { 1, 2, 3 },
                    DepartmentName = "IT",
                    FunctionName = "IT",
                    StartDate = Convert.ToDateTime(startDate, CultureInfo.InvariantCulture).Date,
                    EndDate = Convert.ToDateTime(endDate, CultureInfo.InvariantCulture).Date,
                    ReportPeriod = Core.Solr.Field.AppUsageIndex.Month,
                    FilterQueryData = SecondFilterQueryData,
                    Sites = new List<int> { 1, 2, 3 },
                    SearchTypeIds = new List<string> { "31", "32", "34" }
                };
            }
        }

        /// <summary>
        /// Gets the user visit report request monthly third quarter demo.
        /// </summary>
        /// <value>
        /// The user visit report request monthly third quarter demo.
        /// </value>
        private static UserVisitReportRequest UserVisitReportRequestMonthlyThirdQuarterDemo
        {
            get
            {
                const string startDate = "10-02-2015";
                const string endDate = "10-02-2016";
                return new UserVisitReportRequest
                {
                    ApplicationId = 1,
                    CompanyIds = new List<int> { 1, 2, 3 },
                    DepartmentName = "IT",
                    FunctionName = "IT",
                    StartDate = Convert.ToDateTime(startDate, CultureInfo.InvariantCulture).Date,
                    EndDate = Convert.ToDateTime(endDate, CultureInfo.InvariantCulture).Date,
                    ReportPeriod = Core.Solr.Field.AppUsageIndex.Month,
                    FilterQueryData = ThirdFilterQueryData,
                    Sites = new List<int> { 1, 2, 3 },
                    SearchTypeIds = new List<string> { "31", "32", "34" }
                };
            }
        }

        /// <summary>
        /// Gets the user visit report request monthly fourth quarter demo.
        /// </summary>
        /// <value>
        /// The user visit report request monthly fourth quarter demo.
        /// </value>
        private static UserVisitReportRequest UserVisitReportRequestMonthlyFourthQuarterDemo
        {
            get
            {
                const string startDate = "10-02-2015";
                const string endDate = "10-02-2016";
                return new UserVisitReportRequest
                {
                    ApplicationId = 1,
                    CompanyIds = new List<int> { 1, 2, 3 },
                    DepartmentName = "IT",
                    FunctionName = "IT",
                    StartDate = Convert.ToDateTime(startDate, CultureInfo.InvariantCulture).Date,
                    EndDate = Convert.ToDateTime(endDate, CultureInfo.InvariantCulture).Date,
                    ReportPeriod = Core.Solr.Field.AppUsageIndex.Month,
                    FilterQueryData = ForthFilterQueryData,
                    Sites = new List<int> { 1, 2, 3 },
                    SearchTypeIds = new List<string> { "31", "32", "34" }
                };
            }
        }

        /// <summary>
        /// Gets the user visit report request weekly demo.
        /// </summary>
        /// <value>
        /// The user visit report request weekly demo.
        /// </value>
        private static UserVisitReportRequest UserVisitReportRequestWeeklyDemo
        {
            get
            {
                const string startDate = "02-01-2014";
                const string endDate = "02-10-2016";
                return new UserVisitReportRequest
                {
                    ApplicationId = 1,
                    CompanyIds = new List<int> { 1, 2, 3 },
                    DepartmentName = "IT",
                    FunctionName = "IT",
                    StartDate = Convert.ToDateTime(startDate, CultureInfo.InvariantCulture).Date,
                    EndDate = Convert.ToDateTime(endDate, CultureInfo.InvariantCulture).Date,
                    ReportPeriod = Core.Solr.Field.AppUsageIndex.Week,
                    FilterQueryData = FirstFilterQueryData,
                    Sites = new List<int> { 1, 2, 3 },
                    SearchTypeIds = new List<string> { "31", "32", "34" },
                };
            }
        }

        /// <summary>
        /// Gets the user visit report request yearly demo.
        /// </summary>
        /// <value>
        /// The user visit report request yearly demo.
        /// </value>
        private static UserVisitReportRequest UserVisitReportRequestYearlyDemo
        {
            get
            {
                const string startDate = "10-02-2015";
                const string endDate = "10-02-2016";
                return new UserVisitReportRequest
                {
                    ApplicationId = 1,
                    CompanyIds = new List<int> { 1, 2, 3 },
                    DepartmentName = "IT",
                    FunctionName = "IT",
                    StartDate = Convert.ToDateTime(startDate, CultureInfo.InvariantCulture).Date,
                    EndDate = Convert.ToDateTime(endDate, CultureInfo.InvariantCulture).Date,
                    ReportPeriod = Core.Solr.Field.AppUsageIndex.Year,
                    FilterQueryData = FirstFilterQueryData,
                    Sites = new List<int> { 1, 2, 3 },
                    SearchTypeIds = new List<string> { "31", "32", "34" }
                };
            }
        }

        /// <summary>
        /// Gets the visit usage report data.
        /// </summary>
        /// <value>
        /// The visit usage report data.
        /// </value>
        private static VisitUsageReportData VisitUsageReportData
        {
            get
            {
                var applicationUsageReportData = new VisitUsageReportData
                {
                    TotalSearchType = "Year"
                };
                applicationUsageReportData.ChartData.AddRange(ChartData);
                applicationUsageReportData.UniqueUserData.AddRange(ChartData);
                applicationUsageReportData.Years.AddRange(Years);
                return applicationUsageReportData;
            }
        }

        /// <summary>
        /// Gets the user visit report yearly type data.
        /// </summary>
        /// <value>
        /// The user visit report yearly type data.
        /// </value>
        private static UserVisitReportRequest UserVisitReportYearlyTypeData
        {
            get
            {
                const string startDate = "02-01-2014";
                const string endDate = "02-01-2015";
                return new UserVisitReportRequest
                {
                    ApplicationId = 1,
                    CompanyIds = new List<int> { 1, 2, 3 },
                    DepartmentName = "IT",
                    FunctionName = "IT",
                    StartDate = Convert.ToDateTime(startDate, CultureInfo.InvariantCulture).Date,
                    EndDate = Convert.ToDateTime(endDate, CultureInfo.InvariantCulture).Date,
                    ReportPeriod = ReportPeriod.Year,
                    FilterQueryData = FirstFilterQueryData,
                    Sites = new List<int> { 1, 2, 3 },
                    SearchTypeIds = new List<string> { "31", "32", "34" }
                };
            }
        }

        /// <summary>
        /// Gets the user visit report monthly type data.
        /// </summary>
        /// <value>
        /// The user visit report monthly type data.
        /// </value>
        private static UserVisitReportRequest UserVisitReportMonthlyTypeData
        {
            get
            {
                const string startDate = "02-01-2014";
                const string endDate = "02-01-2015";
                return new UserVisitReportRequest
                {
                    ApplicationId = 1,
                    CompanyIds = new List<int> { 1, 2, 3 },
                    DepartmentName = "IT",
                    FunctionName = "IT",
                    StartDate = Convert.ToDateTime(startDate, CultureInfo.InvariantCulture).Date,
                    EndDate = Convert.ToDateTime(endDate, CultureInfo.InvariantCulture).Date,
                    ReportPeriod = ReportPeriod.Month,
                    FilterQueryData = FirstFilterQueryData,
                    Sites = new List<int> { 1, 2, 3 },
                    SearchTypeIds = new List<string> { "31", "32", "34" }
                };
            }
        }

        /// <summary>
        /// Gets the user visit report weekly type data.
        /// </summary>
        /// <value>
        /// The user visit report weekly type data.
        /// </value>
        private static UserVisitReportRequest UserVisitReportWeeklyTypeData
        {
            get
            {
                const string startDate = "02-01-2014";
                const string endDate = "02-01-2015";
                return new UserVisitReportRequest
                {
                    ApplicationId = 1,
                    CompanyIds = new List<int> { 1, 2, 3 },
                    DepartmentName = "IT",
                    FunctionName = "IT",
                    StartDate = Convert.ToDateTime(startDate, CultureInfo.InvariantCulture).Date,
                    EndDate = Convert.ToDateTime(endDate, CultureInfo.InvariantCulture).Date,
                    ReportPeriod = ReportPeriod.Week,
                    FilterQueryData = FirstFilterQueryData,
                    Sites = new List<int> { 1, 2, 3 },
                    SearchTypeIds = new List<string> { "31", "32", "34" }
                };
            }
        }

        /// <summary>
        /// Gets the user visit report quarterly type data.
        /// </summary>
        /// <value>
        /// The user visit report quarterly type data.
        /// </value>
        private static UserVisitReportRequest UserVisitReportQuarterlyTypeData
        {
            get
            {
                const string startDate = "02-01-2014";
                const string endDate = "02-01-2015";
                return new UserVisitReportRequest
                {
                    ApplicationId = 1,
                    CompanyIds = new List<int> { 1, 2, 3 },
                    DepartmentName = "IT",
                    FunctionName = "IT",
                    StartDate = Convert.ToDateTime(startDate, CultureInfo.InvariantCulture).Date,
                    EndDate = Convert.ToDateTime(endDate, CultureInfo.InvariantCulture).Date,
                    ReportPeriod = ReportPeriod.Quarter,
                    FilterQueryData = FirstFilterQueryData,
                    Sites = new List<int> { 1, 2, 3 },
                    SearchTypeIds = new List<string> { "31", "32", "34" }
                };
            }
        }

        /// <summary>
        /// Gets the chart data.
        /// </summary>
        /// <value>
        /// The chart data.
        /// </value>
        private static List<ChartData> ChartData
        {
            get
            {
                return new List<ChartData>
                    {
                        new ChartData {Name = "2015-5", Count = 10, Drilldown = true, Level = 1},
                        new ChartData {Name = "2015-6", Count = 10, Drilldown = true, Level = 2},
                        new ChartData {Name = "2016-7", Count = 10, Drilldown = true, Level = 3},
                        new ChartData {Name = "2016-8", Count = 10, Drilldown = true, Level = 4}
                    };
            }
        }

        /// <summary>
        /// Gets the years.
        /// </summary>
        /// <value>
        /// The years.
        /// </value>
        private static List<string> Years
        {
            get
            {
                return new List<string>
                    {
                        "2015","2016"

                    };
            }
        }

        /// <summary>
        /// Gets the years.
        /// </summary>
        /// <value>
        /// The years.
        /// </value>
        private static List<string> FirstFilterQueryData
        {
            get
            {
                return new List<string>
                    {
                        "2015","01"

                    };
            }
        }

        /// <summary>
        /// Gets the years.
        /// </summary>
        /// <value>
        /// The years.
        /// </value>
        private static List<string> SecondFilterQueryData
        {
            get
            {
                return new List<string>
                    {
                        "2015","02"

                    };
            }
        }

        /// <summary>
        /// Gets the years.
        /// </summary>
        /// <value>
        /// The years.
        /// </value>
        private static List<string> ThirdFilterQueryData
        {
            get
            {
                return new List<string>
                    {
                        "2015","03"

                    };
            }
        }

        /// <summary>
        /// Gets the years.
        /// </summary>
        /// <value>
        /// The years.
        /// </value>
        private static List<string> ForthFilterQueryData
        {
            get
            {
                return new List<string>
                    {
                        "2015","04"

                    };
            }
        }

        /// <summary>
        /// Gets the user visit report request.
        /// </summary>
        /// <value>
        /// The user visit report request.
        /// </value>
        private static UserVisitReportRequest UserVisitReportRequestWithoutCompany
        {
            get
            {
                const string startDate = "10-02-2015";
                const string endDate = "10-02-2016";
                return new UserVisitReportRequest
                {
                    ApplicationId = 1,
                    CompanyIds = null,
                    DepartmentName = "IT",
                    FunctionName = "IT",
                    StartDate = Convert.ToDateTime(startDate, CultureInfo.InvariantCulture).Date,
                    EndDate = Convert.ToDateTime(endDate, CultureInfo.InvariantCulture).Date,
                    FilterQueryData = FirstFilterQueryData,
                    ReportPeriod = Core.Solr.Field.AppUsageIndex.Year,
                    Sites = new List<int> { 1, 2, 3 },
                    SearchTypeIds = new List<string> { "31", "32", "34" }
                };
            }
        }

        /// <summary>
        /// Gets the visit usage report data for user visit chart.
        /// </summary>
        /// <value>
        /// The visit usage report data for user visit chart.
        /// </value>
        private static VisitUsageReportData VisitUsageReportDataForUserVisitChart
        {
            get
            {
                var visitUsageReportData = new VisitUsageReportData();
                visitUsageReportData.UniqueUserData.AddRange(ChartDataForUserVisit);
                visitUsageReportData.PreviousYearChartData.AddRange(PreviousYearChartDataForUserVisit);
                visitUsageReportData.Years.AddRange(YearsForUserVisit);
                return visitUsageReportData;
            }
        }

        /// <summary>
        /// Gets the chart data for user visit.
        /// </summary>
        /// <value>
        /// The chart data for user visit.
        /// </value>
        public static ICollection<ChartData> ChartDataForUserVisit => new List<ChartData>
        {
            new ChartData {Name = "2020-06", Count = 10, Drilldown = false},
            new ChartData {Name = "2020-07", Count = 10, Drilldown = false},
            new ChartData {Name = "2020-08", Count = 10, Drilldown = false},
            new ChartData {Name = "2020-09", Count = 10, Drilldown = false},
            new ChartData {Name = "2020-10", Count = 10, Drilldown = false},
            new ChartData {Name = "2020-11", Count = 10, Drilldown = false},
            new ChartData {Name = "2020-12", Count = 10, Drilldown = false},
            new ChartData {Name = "2021-01", Count = 10, Drilldown = false},
            new ChartData {Name = "2021-02", Count = 10, Drilldown = false},
            new ChartData {Name = "2021-03", Count = 10, Drilldown = false},
            new ChartData {Name = "2021-04", Count = 10, Drilldown = false},
            new ChartData {Name = "2021-05", Count = 10, Drilldown = false},
            new ChartData {Name = "2021-06", Count = 10, Drilldown = false}
        };

        /// <summary>
        /// Gets the previous year chart data for user visit.
        /// </summary>
        /// <value>
        /// The previous year chart data for user visit.
        /// </value>
        public static ICollection<ChartData> PreviousYearChartDataForUserVisit => new List<ChartData>
        {
            new ChartData {Name = "2019-06", Count = 10, Drilldown = false},
            new ChartData {Name = "2019-07", Count = 10, Drilldown = false},
            new ChartData {Name = "2019-08", Count = 10, Drilldown = false},
            new ChartData {Name = "2019-09", Count = 10, Drilldown = false},
            new ChartData {Name = "2019-10", Count = 10, Drilldown = false},
            new ChartData {Name = "2019-11", Count = 10, Drilldown = false},
            new ChartData {Name = "2019-12", Count = 10, Drilldown = false},
            new ChartData {Name = "2020-01", Count = 10, Drilldown = false},
            new ChartData {Name = "2020-02", Count = 10, Drilldown = false},
            new ChartData {Name = "2020-03", Count = 10, Drilldown = false},
            new ChartData {Name = "2020-04", Count = 10, Drilldown = false},
            new ChartData {Name = "2020-05", Count = 10, Drilldown = false},
            new ChartData {Name = "2020-06", Count = 10, Drilldown = false}
        };

        /// <summary>
        /// Gets the years for user visit.
        /// </summary>
        /// <value>
        /// The years for user visit.
        /// </value>
        private static ICollection<string> YearsForUserVisit => new List<string> { "2020-06", "2020-07", "2020-08", "2020-09", "2020-10", "2020-11", "2020-12", "2021-01","2021-02", "2021-03", "2021-04", "2021-05", "2021-06" };

        /// <summary>
        /// Gets the user visit report monthly type request without company.
        /// </summary>
        /// <value>
        /// The user visit report monthly type request without company.
        /// </value>
        private static Model.BusinessModel.Reports.GeneralReport.UserVisitReportRequest UserVisitReportMonthlyTypeRequestWithoutCompany => new Model.BusinessModel.Reports.GeneralReport.UserVisitReportRequest
        {
            StartDate = new DateTime(2020, 06, 18),
            EndDate = new DateTime(2021, 06, 19),
            ReportPeriod = ReportPeriod.Month,
            ReportOption = SearchReportGroup.PreviousYear
        };

        /// <summary>
        /// Gets the user visit report monthly type request.
        /// </summary>
        /// <value>
        /// The user visit report monthly type request.
        /// </value>
        private static Model.BusinessModel.Reports.GeneralReport.UserVisitReportRequest UserVisitReportMonthlyTypeRequest
        {
            get
            {
                var request = new Model.BusinessModel.Reports.GeneralReport.UserVisitReportRequest
                {
                    StartDate = new DateTime(2020, 06, 18),
                    EndDate = new DateTime(2021, 06, 19),
                    ReportPeriod = ReportPeriod.Month,
                    ReportOption = SearchReportGroup.PreviousYear
                };
                request.CompanyIds.AddRange(new List<int> { 1, 2, 3 });
                return request;
            }
        }

        /// <summary>
        /// Gets the user visit report monthly type request with account.
        /// </summary>
        /// <value>
        /// The user visit report monthly type request with account.
        /// </value>
        private static Model.BusinessModel.Reports.GeneralReport.UserVisitReportRequest UserVisitReportMonthlyTypeRequestWithAccount
        {
            get
            {
                var request = new Model.BusinessModel.Reports.GeneralReport.UserVisitReportRequest
                {
                    StartDate = new DateTime(2020, 06, 18),
                    EndDate = new DateTime(2021, 06, 19),
                    ReportPeriod = ReportPeriod.Month,
                    ReportOption = SearchReportGroup.PreviousYear
                };
                request.AccountManagers.AddRange(new List<string> { "Mr.smit" });
                return request;
            }
        }

        #endregion
    }
}
