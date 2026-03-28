using LI.BusinessLayer.Report.Users;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.Report;
using LI.Core.Extensions;
using LI.Core.Solr.Field;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Company;
using LI.Model.BusinessModel.Reports.Users;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Globalization;

namespace LI.BusinessLayer.Test.Report.Users
{
    /// <summary>
    /// Users report chart provider test class
    /// </summary>
    [TestClass]
    public class UsersReportChartProviderTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target.
        /// </summary>
        private UsersReportChartProvider _target;

        /// <summary>
        /// The mock users report chart
        /// </summary>
        private Mock<IUsersReportChart> _mockUsersReportChart;

        /// <summary>
        /// The company repository
        /// </summary>
        private Mock<ICompanyRepository> _mockCompanyRepository;

        #endregion

        #region Additional test attributes

        /// <summary>
        /// Use TestInitialize to run code before running each test
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _mockUsersReportChart = new Mock<IUsersReportChart>();
            _mockCompanyRepository = new Mock<ICompanyRepository>();
            _target = new UsersReportChartProvider("LI", _mockUsersReportChart.Object, _mockCompanyRepository.Object)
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
            _mockUsersReportChart.Setup(x => x.GetChartData(It.IsAny<UsersReportRequest>())).Returns(UsersReportResponse).Verifiable();

            //Act
            var actual = _target.GetChart(UsersReportRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.ChartData.HasItem());
            Assert.AreEqual(4, actual.ChartData.Count);
            Assert.IsTrue(actual.SubSites.HasItem());
            Assert.AreEqual(3, actual.SubSites.Count);
            Assert.IsTrue(actual.Years.HasItem());
            Assert.AreEqual(4, actual.Years.Count);
            Assert.IsFalse(actual.PreviousYearChartData.HasItem());
            _mockCompanyRepository.Verify(x => x.GetCompaniesByName(string.Empty, 0, false), Times.Never);
            _mockUsersReportChart.Verify(x => x.GetChartData(It.IsAny<UsersReportRequest>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method for getting chart data where request is null
        /// Expectation: Result should not be null and response as expected.
        /// </summary>
        [TestMethod]
        public void GetChartNullTest()
        {
            //Act
            var actual = _target.GetChart(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsFalse(actual.ChartData.HasItem());
            Assert.IsFalse(actual.SubSites.HasItem());
            Assert.IsFalse(actual.Years.HasItem());
            _mockCompanyRepository.Verify(x => x.GetCompaniesByName(string.Empty, 0, false), Times.Never);
        }

        /// <summary>
        /// Scenario: Test method for getting chart weekly data
        /// Expectation: Result should not be null
        /// </summary>
        [TestMethod]
        public void GetChartWeeklyPeriodTest()
        {
            //Arrange
            _mockUsersReportChart.Setup(x => x.GetChartData(It.IsAny<UsersReportRequest>())).Returns(UsersReportResponse);

            //Act
            var actual = _target.GetChart(UsersReportRequestWeekly);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.ChartData.HasItem());
            Assert.AreEqual(4, actual.ChartData.Count);
            Assert.IsTrue(actual.SubSites.HasItem());
            Assert.AreEqual(3, actual.SubSites.Count);
            Assert.IsTrue(actual.Years.HasItem());
            Assert.AreEqual(4, actual.Years.Count);
            Assert.IsFalse(actual.PreviousYearChartData.HasItem());
            _mockCompanyRepository.Verify(x => x.GetCompaniesByName(string.Empty, 0, false), Times.Never);
            _mockUsersReportChart.Verify(x => x.GetChartData(It.IsAny<UsersReportRequest>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method for getting chart Quarterly data
        /// Expectation: Result should not be null
        /// </summary>
        [TestMethod]
        public void GetChartQuarterlyPeriodTest()
        {
            //Arrange
            _mockUsersReportChart.Setup(x => x.GetChartData(It.IsAny<UsersReportRequest>())).Returns(UsersReportResponse);

            //Act
            var actual = _target.GetChart(UsersReportRequestQuarterly);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.ChartData.HasItem());
            Assert.AreEqual(4, actual.ChartData.Count);
            Assert.IsTrue(actual.SubSites.HasItem());
            Assert.AreEqual(3, actual.SubSites.Count);
            Assert.IsTrue(actual.Years.HasItem());
            Assert.AreEqual(4, actual.Years.Count);
            Assert.IsFalse(actual.PreviousYearChartData.HasItem());
            _mockCompanyRepository.Verify(x => x.GetCompaniesByName(string.Empty, 0, false), Times.Never);
            _mockUsersReportChart.Verify(x => x.GetChartData(It.IsAny<UsersReportRequest>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method for getting chart monthly data
        /// Expectation: Result should not be null
        /// </summary>
        [TestMethod]
        public void GetChartMonthlyPeriodTest()
        {
            //Arrange
            _mockUsersReportChart.Setup(x => x.GetChartData(It.IsAny<UsersReportRequest>())).Returns(UsersReportResponse);

            //Act
            var actual = _target.GetChart(UsersReportRequestMonthly);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.ChartData.HasItem());
            Assert.AreEqual(4, actual.ChartData.Count);
            Assert.IsTrue(actual.SubSites.HasItem());
            Assert.AreEqual(3, actual.SubSites.Count);
            Assert.IsTrue(actual.Years.HasItem());
            Assert.AreEqual(4, actual.Years.Count);
            Assert.IsFalse(actual.PreviousYearChartData.HasItem());
            _mockCompanyRepository.Verify(x => x.GetCompaniesByName(string.Empty, 0, false), Times.Never);
            _mockUsersReportChart.Verify(x => x.GetChartData(It.IsAny<UsersReportRequest>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method for getting chart yearly data
        /// Expectation: Result should not be null
        /// </summary>
        [TestMethod]
        public void GetChartYearlyPeriodTest()
        {
            //Arrange
            _mockUsersReportChart.Setup(x => x.GetChartData(It.IsAny<UsersReportRequest>())).Returns(UsersReportResponse);

            //Act
            var actual = _target.GetChart(UsersReportRequestYearly);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.ChartData.HasItem());
            Assert.AreEqual(4, actual.ChartData.Count);
            Assert.IsTrue(actual.SubSites.HasItem());
            Assert.AreEqual(3, actual.SubSites.Count);
            Assert.IsTrue(actual.Years.HasItem());
            Assert.AreEqual(4, actual.Years.Count);
            Assert.IsFalse(actual.PreviousYearChartData.HasItem());
            _mockCompanyRepository.Verify(x => x.GetCompaniesByName(string.Empty, 0, false), Times.Never);
            _mockUsersReportChart.Verify(x => x.GetChartData(It.IsAny<UsersReportRequest>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method for getting chart null company data
        /// Expectation: Result should not be null 
        /// </summary>
        [TestMethod]
        public void GetChartNullCompanyTest()
        {
            //Arrange
            _mockCompanyRepository.Setup(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<int>(), It.IsAny<bool>())).Returns(CompanyData).Verifiable();
            _mockUsersReportChart.Setup(x => x.GetChartData(It.IsAny<UsersReportRequest>())).Returns(UsersReportResponse);

            //Act
            var actual = _target.GetChart(UsersReportRequestWithoutCompany);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.ChartData.HasItem());
            Assert.AreEqual(4, actual.ChartData.Count);
            Assert.IsTrue(actual.SubSites.HasItem());
            Assert.AreEqual(3, actual.SubSites.Count);
            Assert.IsTrue(actual.Years.HasItem());
            Assert.AreEqual(4, actual.Years.Count);
            Assert.IsFalse(actual.PreviousYearChartData.HasItem());
            _mockCompanyRepository.Verify(x => x.GetCompaniesByName(string.Empty, 0, false), Times.Once);
            _mockUsersReportChart.Verify(x => x.GetChartData(It.IsAny<UsersReportRequest>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method for getting previous year chart data
        /// Expectation: Result should not be null
        /// </summary>
        [TestMethod]
        public void GetPreviousYearChartDataTest()
        {
            //Arrange
            var request = UsersReportRequest;
            request.ReportOption = SearchReportGroup.PreviousYear;
            request.SubSiteId = 1;
            _mockUsersReportChart.Setup(x => x.GetChartData(It.IsAny<UsersReportRequest>())).Returns(UsersReportResponsePreviousYearChartData).Verifiable();

            //Act
            var actual = _target.GetChart(UsersReportRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.ChartData.HasItem());
            Assert.AreEqual(4, actual.ChartData.Count);
            Assert.IsTrue(actual.SubSites.HasItem());
            Assert.AreEqual(1, actual.SubSites.Count);
            Assert.IsTrue(actual.Years.HasItem());
            Assert.AreEqual(4, actual.Years.Count);
            Assert.IsTrue(actual.PreviousYearChartData.HasItem());
            Assert.AreEqual(4, actual.PreviousYearChartData.Count);
            _mockCompanyRepository.Verify(x => x.GetCompaniesByName(string.Empty, 0, false), Times.Never);
            _mockUsersReportChart.Verify(x => x.GetChartData(It.IsAny<UsersReportRequest>()), Times.Once);
        }

        #endregion

        #region TestData

        /// <summary>
        /// Gets the company data.
        /// </summary>
        /// <value>
        /// The company data.
        /// </value>
        private static List<CompanyDTO> CompanyData => new List<CompanyDTO>
        {
            new CompanyDTO { CompID = 1, Name = "Test1" },
            new CompanyDTO { CompID = 2, Name = "Test2" },
            new CompanyDTO { CompID = 3, Name = "Test3" }
        };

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
        /// Gets the users report request yearly.
        /// </summary>
        /// <value>
        /// The users report request yearly.
        /// </value>
        public static UsersReportRequest UsersReportRequestYearly
        {
            get
            {
                const string startDate = "01-01-2022";
                const string endDate = "01-01-2023";
                var request = new UsersReportRequest
                {
                    StartDate = Convert.ToDateTime(startDate, CultureInfo.InvariantCulture).Date,
                    EndDate = Convert.ToDateTime(endDate, CultureInfo.InvariantCulture).Date,
                    ReportPeriod = AppUsageIndex.Year,
                    ReportOption = SearchReportGroup.CurrentPeriod,
                    SubSiteId = null
                };
                request.CompanyIds.AddRange(new List<int> { 1, 2, 3 });
                return request;
            }
        }

        /// <summary>
        /// Gets the users report request monthly.
        /// </summary>
        /// <value>
        /// The users report request monthly.
        /// </value>
        public static UsersReportRequest UsersReportRequestMonthly
        {
            get
            {
                const string startDate = "01-01-2022";
                const string endDate = "01-01-2023";
                var request = new UsersReportRequest
                {
                    StartDate = Convert.ToDateTime(startDate, CultureInfo.InvariantCulture).Date,
                    EndDate = Convert.ToDateTime(endDate, CultureInfo.InvariantCulture).Date,
                    ReportPeriod = AppUsageIndex.Month,
                    ReportOption = SearchReportGroup.CurrentPeriod,
                    SubSiteId = null
                };
                request.CompanyIds.AddRange(new List<int> { 1, 2, 3 });
                return request;
            }
        }

        /// <summary>
        /// Gets the users report request weekly.
        /// </summary>
        /// <value>
        /// The users report request weekly.
        /// </value>
        public static UsersReportRequest UsersReportRequestWeekly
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
                    SubSiteId = null
                };
                request.CompanyIds.AddRange(new List<int> { 1, 2, 3 });
                return request;
            }
        }

        /// <summary>
        /// Gets the users report request quarterly.
        /// </summary>
        /// <value>
        /// The users report request quarterly.
        /// </value>
        public static UsersReportRequest UsersReportRequestQuarterly
        {
            get
            {
                const string startDate = "01-01-2022";
                const string endDate = "01-01-2023";
                var request = new UsersReportRequest
                {
                    StartDate = Convert.ToDateTime(startDate, CultureInfo.InvariantCulture).Date,
                    EndDate = Convert.ToDateTime(endDate, CultureInfo.InvariantCulture).Date,
                    ReportPeriod = AppUsageIndex.Quarter,
                    ReportOption = SearchReportGroup.CurrentPeriod,
                    SubSiteId = null
                }; request.CompanyIds.AddRange(new List<int> { 1, 2, 3 });
                return request;
            }
        }

        /// <summary>
        /// Gets the users report request without company.
        /// </summary>
        /// <value>
        /// The users report request demo without company.
        /// </value>
        public static UsersReportRequest UsersReportRequestWithoutCompany
        {
            get
            {
                const string startDate = "01-01-2022";
                const string endDate = "01-01-2023";
                return new UsersReportRequest
                {
                    StartDate = Convert.ToDateTime(startDate, CultureInfo.InvariantCulture).Date,
                    EndDate = Convert.ToDateTime(endDate, CultureInfo.InvariantCulture).Date,
                    ReportPeriod = AppUsageIndex.Year,
                    ReportOption = SearchReportGroup.CurrentPeriod,
                    SubSiteId = null
                };
            }
        }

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
                usersReportResponse.SubSites.AddRange(new List<string> { "LI"});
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

        #endregion
    }
}
