using LI.BusinessLayer.Company;
using LI.BusinessLayer.Report.ApplicationUsage;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Model.BusinessModel.Company;
using LI.Model.BusinessModel.Reports;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Globalization;

namespace LI.BusinessLayer.Test.Report.ApplicationUsage
{
    /// <summary>
    /// Application usage report chart provider test.
    /// </summary>
    [TestClass]
    public class ApplicationUsageReportChartProviderTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target.
        /// </summary>
        private ApplicationUsageReportChartProvider _target;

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
            _target = new ApplicationUsageReportChartProvider("LI", _mockChart.Object, _mockDrilldown.Object, _mockCompanyListProvider.Object)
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
            _mockChart.Setup(x => x.GetChartData(It.IsAny<ApplicationUsageReportRequest>())).Returns(ApplicationUsageReportData);

            //Act
            var actual = _target.GetChart(ApplicationUsageReportRequestWeeklyDemo);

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
            _mockChart.Setup(x => x.GetChartData(It.IsAny<ApplicationUsageReportRequest>())).Returns(ApplicationUsageReportData);

            //Act
            var actual = _target.GetChart(ApplicationUsageReportWeeklyTypeData);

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
            _mockChart.Setup(x => x.GetChartData(It.IsAny<ApplicationUsageReportRequest>())).Returns(ApplicationUsageReportData);

            //Act
            var actual = _target.GetChart(ApplicationUsageReportQuarterlyTypeData);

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
            _mockChart.Setup(x => x.GetChartData(It.IsAny<ApplicationUsageReportRequest>())).Returns(ApplicationUsageReportData);

            //Act
            var actual = _target.GetChart(ApplicationUsageReportMonthlyTypeData);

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
            _mockChart.Setup(x => x.GetChartData(It.IsAny<ApplicationUsageReportRequest>())).Returns(ApplicationUsageReportData);

            //Act
            var actual = _target.GetChart(ApplicationUsageReportYearlyTypeData);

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
            _mockDrilldown.Setup(x => x.GetDrilldownData(It.IsAny<ApplicationUsageReportRequest>())).Returns(ApplicationUsageReportData);

            //Act
            var actual = _target.GetDrilldown(ApplicationUsageReportRequestWeeklyDemo);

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
            _mockDrilldown.Setup(x => x.GetDrilldownData(It.IsAny<ApplicationUsageReportRequest>())).Returns(ApplicationUsageReportData);

            //Act
            var actual = _target.GetDrilldown(ApplicationUsageReportRequestQuarterlyDemo);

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
            _mockDrilldown.Setup(x => x.GetDrilldownData(It.IsAny<ApplicationUsageReportRequest>())).Returns(ApplicationUsageReportData);

            //Act
            var actual = _target.GetDrilldown(ApplicationUsageReportRequestMonthlyFirstQuarterDemo);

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
            _mockDrilldown.Setup(x => x.GetDrilldownData(It.IsAny<ApplicationUsageReportRequest>())).Returns(ApplicationUsageReportData);

            //Act
            var actual = _target.GetDrilldown(ApplicationUsageReportRequestMonthlySecondQuarterDemo);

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
            _mockDrilldown.Setup(x => x.GetDrilldownData(It.IsAny<ApplicationUsageReportRequest>())).Returns(ApplicationUsageReportData);

            //Act
            var actual = _target.GetDrilldown(ApplicationUsageReportRequestMonthlyThirdQuarterDemo);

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
            _mockDrilldown.Setup(x => x.GetDrilldownData(It.IsAny<ApplicationUsageReportRequest>())).Returns(ApplicationUsageReportData);

            //Act
            var actual = _target.GetDrilldown(ApplicationUsageReportRequestMonthlyFourthQuarterDemo);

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
            _mockDrilldown.Setup(x => x.GetDrilldownData(It.IsAny<ApplicationUsageReportRequest>())).Returns(ApplicationUsageReportData);

            //Act
            var actual = _target.GetDrilldown(ApplicationUsageReportRequestMonthlySecondQuarterDemo);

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
            _mockDrilldown.Setup(x => x.GetDrilldownData(It.IsAny<ApplicationUsageReportRequest>())).Returns(ApplicationUsageReportData);

            //Act
            var actual = _target.GetDrilldown(ApplicationUsageReportRequestYearlyDemo);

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
            _mockChart.Setup(x => x.GetChartData(It.IsAny<ApplicationUsageReportRequest>())).Returns(ApplicationUsageReportData);

            //Act
            var actual = _target.GetChart(ApplicationUsageReportRequestWithoutCompany);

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
            _mockDrilldown.Setup(x => x.GetDrilldownData(It.IsAny<ApplicationUsageReportRequest>())).Returns(ApplicationUsageReportData);

            //Act
            var actual = _target.GetDrilldown(ApplicationUsageReportRequestWithoutCompany);

            //Assert
            Assert.IsNotNull(actual);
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
        /// Gets the get application usage report request.
        /// </summary>
        /// <value>
        /// The get application usage report request.
        /// </value>
        private static ApplicationUsageReportRequest ApplicationUsageReportRequestQuarterlyDemo
        {
            get
            {
                const string startDate = "10-09-2015";
                const string endDate = "10-12-2015";
                return new ApplicationUsageReportRequest
                {
                    ApplicationId = 1,
                    CompanyIds = new List<int> { 1, 2, 3 },
                    DepartmentName = "IT",
                    FunctionName = "IT",
                    StartDate = Convert.ToDateTime(startDate, CultureInfo.InvariantCulture).Date,
                    EndDate = Convert.ToDateTime(endDate, CultureInfo.InvariantCulture).Date,
                    ReportPeriod = Core.Solr.Field.AppUsageIndex.Quarter,
                    FilterQueryData = FirstFilterQueryData,
                    SubSiteId = null,
                    SearchTypeIds = new List<string> { "31", "32", "34" }
                };
            }
        }

        /// <summary>
        /// Gets the get application usage report request.
        /// </summary>
        /// <value>
        /// The get application usage report request.
        /// </value>
        private static ApplicationUsageReportRequest ApplicationUsageReportRequestMonthlyFirstQuarterDemo
        {
            get
            {
                const string startDate = "02-02-2014";
                const string endDate = "08-08-2016";
                return new ApplicationUsageReportRequest
                {
                    ApplicationId = 1,
                    CompanyIds = new List<int> { 1, 2, 3 },
                    DepartmentName = "IT",
                    FunctionName = "IT",
                    StartDate = Convert.ToDateTime(startDate, CultureInfo.InvariantCulture).Date,
                    EndDate = Convert.ToDateTime(endDate, CultureInfo.InvariantCulture).Date,
                    ReportPeriod = Core.Solr.Field.AppUsageIndex.Month,
                    FilterQueryData = FirstFilterQueryData,
                    SubSiteId = null,
                    SearchTypeIds = new List<string> { "31", "32", "34" }
                };
            }
        }

        /// <summary>
        /// Gets the application usage report request monthly second Quarter demo.
        /// </summary>
        /// <value>
        /// The application usage report request monthly second Quarter demo.
        /// </value>
        private static ApplicationUsageReportRequest ApplicationUsageReportRequestMonthlySecondQuarterDemo
        {
            get
            {
                const string startDate = "10-03-2014";
                const string endDate = "10-09-2015";
                return new ApplicationUsageReportRequest
                {
                    ApplicationId = 1,
                    CompanyIds = new List<int> { 1, 2, 3 },
                    DepartmentName = "IT",
                    FunctionName = "IT",
                    StartDate = Convert.ToDateTime(startDate, CultureInfo.InvariantCulture).Date,
                    EndDate = Convert.ToDateTime(endDate, CultureInfo.InvariantCulture).Date,
                    ReportPeriod = Core.Solr.Field.AppUsageIndex.Month,
                    FilterQueryData = SecondFilterQueryData,
                    SubSiteId = null,
                    SearchTypeIds = new List<string> { "31", "32", "34" }
                };
            }
        }

        /// <summary>
        /// Gets the application usage report request monthly third Quarter demo.
        /// </summary>
        /// <value>
        /// The application usage report request monthly third Quarter demo.
        /// </value>
        private static ApplicationUsageReportRequest ApplicationUsageReportRequestMonthlyThirdQuarterDemo
        {
            get
            {
                const string startDate = "10-02-2015";
                const string endDate = "10-02-2016";
                return new ApplicationUsageReportRequest
                {
                    ApplicationId = 1,
                    CompanyIds = new List<int> { 1, 2, 3 },
                    DepartmentName = "IT",
                    FunctionName = "IT",
                    StartDate = Convert.ToDateTime(startDate, CultureInfo.InvariantCulture).Date,
                    EndDate = Convert.ToDateTime(endDate, CultureInfo.InvariantCulture).Date,
                    ReportPeriod = Core.Solr.Field.AppUsageIndex.Month,
                    FilterQueryData = ThirdFilterQueryData,
                    SubSiteId = null,
                    SearchTypeIds = new List<string> { "31", "32", "34" }
                };
            }
        }

        /// <summary>
        /// Gets the application usage report request monthly fourth Quarter demo.
        /// </summary>
        /// <value>
        /// The application usage report request monthly fourth Quarter demo.
        /// </value>
        private static ApplicationUsageReportRequest ApplicationUsageReportRequestMonthlyFourthQuarterDemo
        {
            get
            {
                const string startDate = "10-02-2015";
                const string endDate = "10-02-2016";
                return new ApplicationUsageReportRequest
                {
                    ApplicationId = 1,
                    CompanyIds = new List<int> { 1, 2, 3 },
                    DepartmentName = "IT",
                    FunctionName = "IT",
                    StartDate = Convert.ToDateTime(startDate, CultureInfo.InvariantCulture).Date,
                    EndDate = Convert.ToDateTime(endDate, CultureInfo.InvariantCulture).Date,
                    ReportPeriod = Core.Solr.Field.AppUsageIndex.Month,
                    FilterQueryData = ForthFilterQueryData,
                    SubSiteId = null,
                    SearchTypeIds = new List<string> { "31", "32", "34" }
                };
            }
        }

        /// <summary>
        /// Gets the get application usage report request.
        /// </summary>
        /// <value>
        /// The get application usage report request.
        /// </value>
        private static ApplicationUsageReportRequest ApplicationUsageReportRequestWeeklyDemo
        {
            get
            {
                const string startDate = "02-01-2014";
                const string endDate = "02-10-2016";
                return new ApplicationUsageReportRequest
                {
                    ApplicationId = 1,
                    CompanyIds = new List<int> { 1, 2, 3 },
                    DepartmentName = "IT",
                    FunctionName = "IT",
                    StartDate = Convert.ToDateTime(startDate, CultureInfo.InvariantCulture).Date,
                    EndDate = Convert.ToDateTime(endDate, CultureInfo.InvariantCulture).Date,
                    ReportPeriod = Core.Solr.Field.AppUsageIndex.Week,
                    FilterQueryData = FirstFilterQueryData,
                    SubSiteId = null,
                    SearchTypeIds = new List<string> { "31", "32", "34" },
                    SearchTypeName = "ZOEKOPDRACHTEN"
                };
            }
        }

        /// <summary>
        /// Gets the get application usage report request.
        /// </summary>
        /// <value>
        /// The get application usage report request.
        /// </value>
        private static ApplicationUsageReportRequest ApplicationUsageReportRequestYearlyDemo
        {
            get
            {
                const string startDate = "10-02-2015";
                const string endDate = "10-02-2016";
                return new ApplicationUsageReportRequest
                {
                    ApplicationId = 1,
                    CompanyIds = new List<int> { 1, 2, 3 },
                    DepartmentName = "IT",
                    FunctionName = "IT",
                    StartDate = Convert.ToDateTime(startDate, CultureInfo.InvariantCulture).Date,
                    EndDate = Convert.ToDateTime(endDate, CultureInfo.InvariantCulture).Date,
                    ReportPeriod = Core.Solr.Field.AppUsageIndex.Year,
                    FilterQueryData = FirstFilterQueryData,
                    SubSiteId = null,
                    SearchTypeIds = new List<string> { "31", "32", "34" }
                };
            }
        }

        /// <summary>
        /// Gets the get application usage report request.
        /// </summary>
        /// <value>
        /// The get application usage report request.
        /// </value>
        private static ApplicationUsageReportData ApplicationUsageReportData
        {
            get
            {
                var applicationUsageReportData = new ApplicationUsageReportData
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
        /// Gets the get application usage report request.
        /// </summary>
        /// <value>
        /// The get application usage report request.
        /// </value>
        private static ApplicationUsageReportRequest ApplicationUsageReportYearlyTypeData
        {
            get
            {
                const string startDate = "02-01-2014";
                const string endDate = "02-01-2015";
                return new ApplicationUsageReportRequest
                {
                    ApplicationId = 1,
                    CompanyIds = new List<int> { 1, 2, 3 },
                    DepartmentName = "IT",
                    FunctionName = "IT",
                    StartDate = Convert.ToDateTime(startDate, CultureInfo.InvariantCulture).Date,
                    EndDate = Convert.ToDateTime(endDate, CultureInfo.InvariantCulture).Date,
                    ReportPeriod = ReportPeriod.Year,
                    FilterQueryData = FirstFilterQueryData,
                    SubSiteId = null,
                    SearchTypeIds = new List<string> { "31", "32", "34" }
                };
            }
        }

        /// <summary>
        /// Gets the get application usage report request.
        /// </summary>
        /// <value>
        /// The get application usage report request.
        /// </value>
        private static ApplicationUsageReportRequest ApplicationUsageReportMonthlyTypeData
        {
            get
            {
                const string startDate = "02-01-2014";
                const string endDate = "02-01-2015";
                return new ApplicationUsageReportRequest
                {
                    ApplicationId = 1,
                    CompanyIds = new List<int> { 1, 2, 3 },
                    DepartmentName = "IT",
                    FunctionName = "IT",
                    StartDate = Convert.ToDateTime(startDate, CultureInfo.InvariantCulture).Date,
                    EndDate = Convert.ToDateTime(endDate, CultureInfo.InvariantCulture).Date,
                    ReportPeriod = ReportPeriod.Month,
                    FilterQueryData = FirstFilterQueryData,
                    SubSiteId = null,
                    SearchTypeIds = new List<string> { "31", "32", "34" }
                };
            }
        }

        /// <summary>
        /// Gets the get application usage report request.
        /// </summary>
        /// <value>
        /// The get application usage report request.
        /// </value>
        private static ApplicationUsageReportRequest ApplicationUsageReportWeeklyTypeData
        {
            get
            {
                const string startDate = "02-01-2014";
                const string endDate = "02-01-2015";
                return new ApplicationUsageReportRequest
                {
                    ApplicationId = 1,
                    CompanyIds = new List<int> { 1, 2, 3 },
                    DepartmentName = "IT",
                    FunctionName = "IT",
                    StartDate = Convert.ToDateTime(startDate, CultureInfo.InvariantCulture).Date,
                    EndDate = Convert.ToDateTime(endDate, CultureInfo.InvariantCulture).Date,
                    ReportPeriod = ReportPeriod.Week,
                    FilterQueryData = FirstFilterQueryData,
                    SubSiteId = null,
                    SearchTypeIds = new List<string> { "31", "32", "34" }
                };
            }
        }

        /// <summary>
        /// Gets the get application usage report request.
        /// </summary>
        /// <value>
        /// The get application usage report request.
        /// </value>
        private static ApplicationUsageReportRequest ApplicationUsageReportQuarterlyTypeData
        {
            get
            {
                const string startDate = "02-01-2014";
                const string endDate = "02-01-2015";
                return new ApplicationUsageReportRequest
                {
                    ApplicationId = 1,
                    CompanyIds = new List<int> { 1, 2, 3 },
                    DepartmentName = "IT",
                    FunctionName = "IT",
                    StartDate = Convert.ToDateTime(startDate, CultureInfo.InvariantCulture).Date,
                    EndDate = Convert.ToDateTime(endDate, CultureInfo.InvariantCulture).Date,
                    ReportPeriod = ReportPeriod.Quarter,
                    FilterQueryData = FirstFilterQueryData,
                    SubSiteId = null,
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
        private static List<ChartData> ChartData => new List<ChartData>
        {
            new ChartData {Name = "2015-5", Count = 10, Drilldown = true, Level = 1},
            new ChartData {Name = "2015-6", Count = 10, Drilldown = true, Level = 2},
            new ChartData {Name = "2016-7", Count = 10, Drilldown = true, Level = 3},
            new ChartData {Name = "2016-8", Count = 10, Drilldown = true, Level = 4}
        };

        /// <summary>
        /// Gets the years.
        /// </summary>
        /// <value>
        /// The years.
        /// </value>
        private static List<string> Years => new List<string> { "2015","2016" };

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
        private static List<string> SecondFilterQueryData => new List<string> { "2015","02" };

        /// <summary>
        /// Gets the years.
        /// </summary>
        /// <value>
        /// The years.
        /// </value>
        private static List<string> ThirdFilterQueryData => new List<string> { "2015","03" };

        /// <summary>
        /// Gets the years.
        /// </summary>
        /// <value>
        /// The years.
        /// </value>
        private static List<string> ForthFilterQueryData => new List<string> { "2015","04" };

        /// <summary>
        /// Gets the application usage report request without company.
        /// </summary>
        /// <value>
        /// The application usage report request demo without company.
        /// </value>
        private static ApplicationUsageReportRequest ApplicationUsageReportRequestWithoutCompany
        {
            get
            {
                const string startDate = "10-02-2015";
                const string endDate = "10-02-2016";
                return new ApplicationUsageReportRequest
                {
                    ApplicationId = 1,
                    CompanyIds = null,
                    DepartmentName = "IT",
                    FunctionName = "IT",
                    StartDate = Convert.ToDateTime(startDate, CultureInfo.InvariantCulture).Date,
                    EndDate = Convert.ToDateTime(endDate, CultureInfo.InvariantCulture).Date,
                    FilterQueryData = FirstFilterQueryData,
                    ReportPeriod = Core.Solr.Field.AppUsageIndex.Year,
                    SubSiteId = null,
                    SearchTypeIds = new List<string> { "31", "32", "34" }
                };
            }
        }

        #endregion
    }
}
