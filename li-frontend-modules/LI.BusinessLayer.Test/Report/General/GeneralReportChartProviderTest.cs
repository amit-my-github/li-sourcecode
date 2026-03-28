using LI.BusinessLayer.Company;
using LI.BusinessLayer.Report.General;
using LI.BusinessLayer.Report.Nps;
using LI.BusinessLayer.Report.UserVisit;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.Report;
using LI.Core.Extensions;
using LI.Model.BusinessModel.Nps;
using LI.Model.BusinessModel.Reports;
using LI.Model.BusinessModel.Reports.GeneralReport;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;

namespace LI.BusinessLayer.Test.Report.General
{
    /// <summary>
    /// General report chart provider test class.
    /// </summary>
    [TestClass]
    public class GeneralReportChartProviderTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target.
        /// </summary>
        private GeneralReportChartProvider _target;

        /// <summary>
        /// The export
        /// </summary>
        private Mock<IChartDataProvider> _mockChartDataProvider;

        /// <summary>
        /// The company list provider.
        /// </summary>
        private Mock<ICompanyListProvider> _mockCompanyListProvider;

        /// <summary>
        /// The mock NPS dashboard provider
        /// </summary>
        private Mock<INpsDashboardProvider> _mockNpsDashboardProvider;

        /// <summary>
        /// The mock user visit report chart provider
        /// </summary>
        private Mock<IUserVisitReportChartProvider> _mockUserVisitReportChartProvider;

        #endregion

        #region Additional test attributes

        /// <summary>
        /// Use TestInitialize to run code before running each test
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _mockChartDataProvider = new Mock<IChartDataProvider>();
            _mockCompanyListProvider = new Mock<ICompanyListProvider>();
            _mockNpsDashboardProvider = new Mock<INpsDashboardProvider>();
            _mockUserVisitReportChartProvider = new Mock<IUserVisitReportChartProvider>();
            _target = new GeneralReportChartProvider("LI", _mockChartDataProvider.Object, _mockCompanyListProvider.Object, _mockNpsDashboardProvider.Object, _mockUserVisitReportChartProvider.Object)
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
            _mockChartDataProvider.Setup(x => x.GetChartData(It.IsAny<GeneralReportRequest>())).Returns(ReportTestData.GetReportDataResponse());

            //Act
            var actual = _target.GetChartData(ReportTestData.GeneralReportRequest);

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
            var actual = _target.GetChartData(null);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test method for getting chart weekly data
        /// Expectation: Result should not be null
        /// </summary>
        [TestMethod]
        public void GetChartWeeklyPeriodTest()
        {
            //Arrange
            _mockChartDataProvider.Setup(x => x.GetChartData(It.IsAny<GeneralReportRequest>())).Returns(GeneralReportData);

            //Act
            var actual = _target.GetChartData(GeneralReportWeeklyTypeData);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test method for getting chart Quarterly data
        /// Expectation: Result should not be null
        /// </summary>
        [TestMethod]
        public void GetChartQuarterlyPeriodTest()
        {
            //Arrange
            _mockChartDataProvider.Setup(x => x.GetChartData(It.IsAny<GeneralReportRequest>())).Returns(GeneralReportData);

            //Act
            var actual = _target.GetChartData(GeneralReportQuarterlyTypeData);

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
            _mockChartDataProvider.Setup(x => x.GetChartData(It.IsAny<GeneralReportRequest>())).Returns(GeneralReportData);

            //Act
            var actual = _target.GetChartData(GeneralReportMonthlyTypeData);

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
            _mockChartDataProvider.Setup(x => x.GetChartData(It.IsAny<GeneralReportRequest>())).Returns(GeneralReportData);

            //Act
            var actual = _target.GetChartData(GeneralReportYearlyTypeData);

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
            _mockChartDataProvider.Setup(x => x.GetChartData(It.IsAny<GeneralReportRequest>())).Returns(GeneralReportData);

            //Act
            var actual = _target.GetChartData(GeneralReportRequestWithoutCompany);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test method for getting general information with null request
        /// Expectation: Result should be null.
        /// </summary>
        [TestMethod]
        public void GetCompanyDetailsForGeneralReportNullTest()
        {
            //Act
            var actual = _target.GetCompanyDetailsForGeneralReport(null);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test method for getting general information when no company data found
        /// Expectation: Result should be null.
        /// </summary>
        [TestMethod]
        public void GetCompanyDetailsForGeneralReportWithNoCompanyDataTest()
        {
            //Arrange
            _mockCompanyListProvider.Setup(x => x.GetCompanyDataForGeneralReport(It.IsAny<GeneralReportRequest>(), It.IsAny<int>(), It.IsAny<int>())).Returns(new DataSet { Locale = CultureInfo.InvariantCulture });

            //Act
            var actual = _target.GetCompanyDetailsForGeneralReport(GeneralInfoReportRequest);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test method for getting general information
        /// Expectation: Result should be null.
        /// </summary>
        [TestMethod]
        public void GetCompanyDetailsForGeneralReportTest()
        {
            //Arrange
            const string contactPersonInformation = "Name: test; TelephoneNumber: 1234; Email: test@li.comx";
            _mockCompanyListProvider.Setup(x => x.GetCompanyDataForGeneralReport(It.IsAny<GeneralReportRequest>(), It.IsAny<int>(), It.IsAny<int>())).Returns(CompanyDetailsForGeneralReport);

            //Act
            var actual = _target.GetCompanyDetailsForGeneralReport(GeneralInfoReportRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Companies);
            Assert.AreEqual(1, actual.TotalRows);
            Assert.AreEqual(1, actual.Companies.Count);
            var companies = actual.Companies.ToList();
            Assert.AreEqual("p company", companies[0].CompanyName);
            Assert.AreEqual("REGULAR", companies[0].CompanyType);
            Assert.AreEqual(string.Empty, companies[0].PilotType);
            Assert.AreEqual(100, companies[0].MaximumUser);
            Assert.AreEqual("12345", companies[0].SapId);
            Assert.AreEqual(12, companies[0].TotalUsers);
            Assert.AreEqual(null, companies[0].SessionRequestVariable);
            Assert.AreEqual("Other", companies[0].Segment);
            Assert.AreEqual("Academic", companies[0].Subsegment);
            Assert.AreEqual("abc", companies[0].AccountManager);
            Assert.AreEqual(contactPersonInformation, companies[0].ContactPersonInformation);
            Assert.IsTrue(companies[0].IsSsoEnabled);
            Assert.IsTrue(companies[0].IsAllowAllUsersAccessToLibraryShop);
        }

        /// <summary>
        /// Scenario: Test method for getting the unique user visits chart data
        /// Expectation: Result should be null.
        /// </summary>
        [TestMethod]
        public void GetUniqueUserVisitsChartDataWithNullRequestTest()
        {
            //Act
            var actual = _target.GetUniqueUserVisitsChartData(null);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test method for getting the unique user visits chart monthly data
        /// Expectation: Result should not be null
        /// </summary>
        [TestMethod]
        public void GetUniqueUserVisitsChartDataMonthlyPeriodTest()
        {
            //Arrange
            _mockUserVisitReportChartProvider.Setup(x => x.GetUserVisitChart(It.IsAny<Model.BusinessModel.Reports.GeneralReport.UserVisitReportRequest>())).Returns(VisitUsageReportData);

            //Act
            var actual = _target.GetUniqueUserVisitsChartData(GeneralReportMonthlyTypeDataForUserVisit);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test method for getting the net promoter score chart data where request is null
        /// Expectation: Result should be null
        /// </summary>
        [TestMethod]
        public void GetNetPromoterScoreChartDataNullTest()
        {
            //Act
            var actual = _target.GetNetPromoterScoreChartData(null);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test GetNetPromoterScoreChartData action method to get the net promoter score chart data.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void GetNetPromoterScoreChartDataTest()
        {
            //Arrange
            var request = NetPromoterScoreReportRequest;
            _mockNpsDashboardProvider.Setup(x => x.GetNetPromoterScoreChartData(It.IsAny<NpsDashboardRequest>())).Returns(NetPromoterScoreChartsResponse);

            //Act
            var actual = _target.GetNetPromoterScoreChartData(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.Scores.HasItem());
            Assert.IsTrue(actual.Years.HasItem());
            Assert.AreEqual(NetPromoterScoreChartsResponse.Scores.ElementAt(0), actual.Scores.ElementAt(0));
            Assert.IsFalse(actual.PreviousYearScores.HasItem());
            Assert.IsFalse(actual.Charts.HasItem());
            Assert.IsFalse(actual.PreviousYearChartData.HasItem());
            Assert.IsFalse(actual.UniqueUsers.HasItem());
        }

        /// <summary>
        /// Scenario: Test GetNetPromoterScoreChartData action method to get the net promoter score chart data with selected company tags.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void GetNetPromoterScoreChartDataWithCompanyTest()
        {
            //Arrange
            var request = NetPromoterScoreReportRequest;
            request.CompanyIds.AddRange(new List<int> { 1, 2, 3 });
            _mockCompanyListProvider.Setup(x => x.GetCompanyIdsForGeneralReport(It.IsAny<GeneralReportRequest>())).Returns(CompanyDetailsForNetPromoterScoreChart);
            _mockNpsDashboardProvider.Setup(x => x.GetNetPromoterScoreChartData(It.IsAny<NpsDashboardRequest>())).Returns(NetPromoterScoreChartsResponse);

            //Act
            var actual = _target.GetNetPromoterScoreChartData(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.Scores.HasItem());
            Assert.AreEqual(NetPromoterScoreChartsResponse.Scores.ElementAt(0), actual.Scores.ElementAt(0));
            Assert.IsFalse(actual.PreviousYearScores.HasItem());
            Assert.IsFalse(actual.Charts.HasItem());
            Assert.IsFalse(actual.PreviousYearChartData.HasItem());
            Assert.IsFalse(actual.UniqueUsers.HasItem());
            Assert.IsTrue(actual.Years.HasItem());
        }

        /// <summary>
        /// Scenario: Test GetNetPromoterScoreChartData action method to get the net promoter score chart data with customer segments.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void GetNetPromoterScoreChartDataWithCustomerSegmentTest()
        {
            //Arrange
            var request = NetPromoterScoreReportRequest;
            request.CustomerSegmentIds.AddRange(new List<long> { 4, 5 });
            _mockCompanyListProvider.Setup(x => x.GetCompanyIdsForGeneralReport(It.IsAny<GeneralReportRequest>())).Returns(CompanyDetailsForNetPromoterScoreChart);
            _mockNpsDashboardProvider.Setup(x => x.GetNetPromoterScoreChartData(It.IsAny<NpsDashboardRequest>())).Returns(NetPromoterScoreChartsResponse);

            //Act
            var actual = _target.GetNetPromoterScoreChartData(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.Scores.HasItem());
            Assert.AreEqual(NetPromoterScoreChartsResponse.Scores.ElementAt(0), actual.Scores.ElementAt(0));
            Assert.IsFalse(actual.PreviousYearScores.HasItem());
            Assert.IsFalse(actual.Charts.HasItem());
            Assert.IsFalse(actual.PreviousYearChartData.HasItem());
            Assert.IsFalse(actual.UniqueUsers.HasItem());
            Assert.IsTrue(actual.Years.HasItem());
        }

        /// <summary>
        /// Scenario: Test GetNetPromoterScoreChartData action method to get the net promoter score chart data with customer segments unit.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void GetNetPromoterScoreChartDataWithCustomerSegmentUnitTest()
        {
            //Arrange
            var request = NetPromoterScoreReportRequest;
            request.CustomerSegmentUnitIds.AddRange(new List<long> { 4, 5 });
            _mockCompanyListProvider.Setup(x => x.GetCompanyIdsForGeneralReport(It.IsAny<GeneralReportRequest>())).Returns(CompanyDetailsForNetPromoterScoreChart);
            _mockNpsDashboardProvider.Setup(x => x.GetNetPromoterScoreChartData(It.IsAny<NpsDashboardRequest>())).Returns(NetPromoterScoreChartsResponse);

            //Act
            var actual = _target.GetNetPromoterScoreChartData(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.Scores.HasItem());
            Assert.AreEqual(NetPromoterScoreChartsResponse.Scores.ElementAt(0), actual.Scores.ElementAt(0));
            Assert.IsFalse(actual.PreviousYearScores.HasItem());
            Assert.IsFalse(actual.Charts.HasItem());
            Assert.IsFalse(actual.PreviousYearChartData.HasItem());
            Assert.IsFalse(actual.UniqueUsers.HasItem());
            Assert.IsTrue(actual.Years.HasItem());
        }

        /// <summary>
        /// Scenario: Test GetNetPromoterScoreChartData action method to get the net promoter score chart data with account managers.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void GetNetPromoterScoreChartDataWithAccountManagersTest()
        {
            //Arrange
            var request = NetPromoterScoreReportRequest;
            request.AccountManagers.AddRange(new List<string> { "Mr. smit" });
            _mockCompanyListProvider.Setup(x => x.GetCompanyIdsForGeneralReport(It.IsAny<GeneralReportRequest>())).Returns(CompanyDetailsForNetPromoterScoreChart);
            _mockNpsDashboardProvider.Setup(x => x.GetNetPromoterScoreChartData(It.IsAny<NpsDashboardRequest>())).Returns(NetPromoterScoreChartsResponse);

            //Act
            var actual = _target.GetNetPromoterScoreChartData(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.Scores.HasItem());
            Assert.AreEqual(NetPromoterScoreChartsResponse.Scores.ElementAt(0), actual.Scores.ElementAt(0));
            Assert.IsFalse(actual.PreviousYearScores.HasItem());
            Assert.IsFalse(actual.Charts.HasItem());
            Assert.IsFalse(actual.PreviousYearChartData.HasItem());
            Assert.IsFalse(actual.UniqueUsers.HasItem());
            Assert.IsTrue(actual.Years.HasItem());
        }

        /// <summary>
        /// Scenario: Test GetNetPromoterScoreChartData action method to get the net promoter score chart data with previous year.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void GetNetPromoterScoreChartDataWithPreviousYearTest()
        {
            //Arrange
            var request = NetPromoterScoreReportRequest;
            request.ReportOption = SearchReportGroup.PreviousYear;
            _mockCompanyListProvider.Setup(x => x.GetCompanyIdsForGeneralReport(It.IsAny<GeneralReportRequest>())).Returns(CompanyDetailsForNetPromoterScoreChart);
            _mockNpsDashboardProvider.SetupSequence(x => x.GetNetPromoterScoreChartData(It.IsAny<NpsDashboardRequest>())).Returns(NetPromoterScoreChartsResponse).Returns(NetPromoterScoreChartsResponse);

            //Act
            var actual = _target.GetNetPromoterScoreChartData(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.Scores.HasItem());
            Assert.IsTrue(actual.PreviousYearScores.HasItem());
            Assert.AreEqual(NetPromoterScoreChartsResponse.Scores.ElementAt(0), actual.Scores.ElementAt(0));
            Assert.AreEqual(NetPromoterScoreChartsResponse.Scores.ElementAt(0), actual.PreviousYearScores.ElementAt(0));
            Assert.IsFalse(actual.Charts.HasItem());
            Assert.IsFalse(actual.PreviousYearChartData.HasItem());
            Assert.IsFalse(actual.UniqueUsers.HasItem());
            Assert.IsTrue(actual.Years.HasItem());
        }

        #endregion

        #region TestData

        /// <summary>
        /// Gets the general report data.
        /// </summary>
        /// <value>
        /// The general report data.
        /// </value>
        public static GeneralReportData GeneralReportData
        {
            get
            {
                var generalReportData = new GeneralReportData();
                generalReportData.Charts.AddRange(ChartData);
                generalReportData.UniqueUsers.AddRange(ChartData);
                generalReportData.Years.AddRange(Years);
                return generalReportData;
            }
        }

        /// <summary>
        /// Gets the general report yearly type data.
        /// </summary>
        /// <value>
        /// The general report yearly type data.
        /// </value>
        public static GeneralReportRequest GeneralReportYearlyTypeData
        {
            get
            {
                const string startDate = "02-01-2014";
                const string endDate = "02-01-2015";
                var generalReportRequest = new GeneralReportRequest
                {
                    ApplicationId = 1,
                    StartDate = Convert.ToDateTime(startDate, CultureInfo.InvariantCulture).Date,
                    EndDate = Convert.ToDateTime(endDate, CultureInfo.InvariantCulture).Date,
                    ReportPeriod = ReportPeriod.Year,
                    SubSiteId = null,
                    EventId = { 191 }
                };
                generalReportRequest.CompanyIds.AddRange(new List<int> { 1, 2, 3 });
                return generalReportRequest;
            }
        }

        /// <summary>
        /// Gets the general report monthly type data.
        /// </summary>
        /// <value>
        /// The general report monthly type data.
        /// </value>
        public static GeneralReportRequest GeneralReportMonthlyTypeData
        {
            get
            {
                const string startDate = "02-01-2014";
                const string endDate = "02-01-2015";
                var generalReportRequest = new GeneralReportRequest
                {
                    ApplicationId = 1,
                    StartDate = Convert.ToDateTime(startDate, CultureInfo.InvariantCulture).Date,
                    EndDate = Convert.ToDateTime(endDate, CultureInfo.InvariantCulture).Date,
                    ReportPeriod = ReportPeriod.Month,
                    SubSiteId = null,
                    EventId = { 191 }
                };
                generalReportRequest.CompanyIds.AddRange(new List<int> { 1, 2, 3 });
                return generalReportRequest;
            }
        }

        /// <summary>
        /// Gets the general report weekly type data.
        /// </summary>
        /// <value>
        /// The general report weekly type data.
        /// </value>
        public static GeneralReportRequest GeneralReportWeeklyTypeData
        {
            get
            {
                const string startDate = "02-01-2014";
                const string endDate = "02-01-2015";
                var generalReportRequest = new GeneralReportRequest
                {
                    ApplicationId = 1,
                    StartDate = Convert.ToDateTime(startDate, CultureInfo.InvariantCulture).Date,
                    EndDate = Convert.ToDateTime(endDate, CultureInfo.InvariantCulture).Date,
                    ReportPeriod = ReportPeriod.Week,
                    SubSiteId = null,
                    EventId = { 191 }
                };
                generalReportRequest.CompanyIds.AddRange(new List<int> { 1, 2, 3 });
                return generalReportRequest;
            }
        }

        /// <summary>
        /// Gets the general report quarterly type data.
        /// </summary>
        /// <value>
        /// The general report quarterly type data.
        /// </value>
        public static GeneralReportRequest GeneralReportQuarterlyTypeData
        {
            get
            {
                const string startDate = "02-01-2014";
                const string endDate = "02-01-2015";
                var generalReportRequest = new GeneralReportRequest
                {
                    ApplicationId = 1,
                    StartDate = Convert.ToDateTime(startDate, CultureInfo.InvariantCulture).Date,
                    EndDate = Convert.ToDateTime(endDate, CultureInfo.InvariantCulture).Date,
                    ReportPeriod = ReportPeriod.Quarter,
                    SubSiteId = null,
                    EventId = { 1 }
                };
                generalReportRequest.CompanyIds.AddRange(new List<int> { 1, 2, 3 });
                return generalReportRequest;
            }
        }

        /// <summary>
        /// Gets the chart data.
        /// </summary>
        /// <value>
        /// The chart data.
        /// </value>
        public static ICollection<ChartData> ChartData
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
        public static ICollection<string> Years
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
        /// Gets the general report request without company.
        /// </summary>
        /// <value>
        /// The general report request without company.
        /// </value>
        public static GeneralReportRequest GeneralReportRequestWithoutCompany
        {
            get
            {
                const string startDate = "10-02-2015";
                const string endDate = "10-02-2016";
                return new GeneralReportRequest
                {
                    ApplicationId = 1,
                    StartDate = Convert.ToDateTime(startDate, CultureInfo.InvariantCulture).Date,
                    EndDate = Convert.ToDateTime(endDate, CultureInfo.InvariantCulture).Date,
                    ReportPeriod = Core.Solr.Field.AppUsageIndex.Year,
                    SubSiteId = null,
                    EventId = { 1 }
                };
            }
        }

        /// <summary>
        /// Gets the company data for general information report.
        /// </summary>
        /// <value>
        /// The company data for general information report.
        /// </value>
        private static DataSet CompanyDetailsForGeneralReport
        {
            get
            {
                var companyData = new DataSet { Locale = CultureInfo.InvariantCulture };
                var dataTable = new DataTable { Locale = CultureInfo.InvariantCulture };
                var dataTable1 = new DataTable { Locale = CultureInfo.InvariantCulture };
                dataTable.Columns.Add("Name", typeof(string));
                dataTable.Columns.Add("CompanyType", typeof(string));
                dataTable.Columns.Add("PilotType", typeof(string));
                dataTable.Columns.Add("Contract_Start", typeof(DateTime));
                dataTable.Columns.Add("Contract_End", typeof(DateTime));
                dataTable.Columns.Add("MaxUsers", typeof(int));
                dataTable.Columns.Add("SAPId", typeof(string));
                dataTable.Columns.Add("ActiveUsers", typeof(int));
                dataTable.Columns.Add("CT", typeof(string));
                dataTable.Columns.Add("CustomerSegment", typeof(string));
                dataTable.Columns.Add("CustomerSubSegment", typeof(string));
                dataTable.Columns.Add("AccountManager", typeof(string));
                dataTable.Columns.Add("ContactPersonName", typeof(string));
                dataTable.Columns.Add("ContactPersonPhoneNo", typeof(string));
                dataTable.Columns.Add("ContactPersonEmail", typeof(string));
                dataTable.Columns.Add("SubscriptionType", typeof(string));
                dataTable.Columns.Add("SSOStatus", typeof(bool));
                dataTable.Columns.Add("AllowAllUsersAccessToLibraryShop", typeof(bool));
                dataTable1.Columns.Add("TotalRows", typeof(int));
                var dataRow = dataTable.NewRow();
                var dataRow1 = dataTable1.NewRow();
                dataRow["Name"] = "p company";
                dataRow["CompanyType"] = "REGULAR";
                dataRow["PilotType"] = "";
                dataRow["Contract_Start"] = DateTime.Now;
                dataRow["Contract_End"] = DateTime.Now;
                dataRow["MaxUsers"] = 100;
                dataRow["SAPId"] = "12345";
                dataRow["ActiveUsers"] = 12;
                dataRow["CustomerSegment"] = "Other";
                dataRow["CustomerSubSegment"] = "Academic";
                dataRow["AccountManager"] = "abc";
                dataRow["ContactPersonName"] = "test";
                dataRow["ContactPersonPhoneNo"] = "1234";
                dataRow["ContactPersonEmail"] = "test@li.comx";
                dataRow["SubscriptionType"] = SubscriptionTypeCode.Sso;
                dataRow["SSOStatus"] = true;
                dataRow["AllowAllUsersAccessToLibraryShop"] = true;
                dataRow1["TotalRows"] = 1;
                dataTable.Rows.Add(dataRow);
                dataTable1.Rows.Add(dataRow1);
                companyData.Tables.Add(dataTable);
                companyData.Tables.Add(dataTable1);
                return companyData;
            }
        }

        /// <summary>
        /// Gets the general report request.
        /// </summary>
        /// <value>
        /// The general report request.
        /// </value>
        private static GeneralReportRequest GeneralInfoReportRequest
        {
            get
            {
                var generalReportRequest = new GeneralReportRequest();
                generalReportRequest.CompanyIds.AddRange(new List<int> { 1, 2, 3 });
                return generalReportRequest;
            }
        }

        /// <summary>
        /// Gets the previous year chart data.
        /// </summary>
        /// <value>
        /// The previous year chart data.
        /// </value>
        public static ICollection<ChartData> PreviousYearChartData
        {
            get
            {
                return new List<ChartData>
                    {
                        new ChartData {Name = "2014-5", Count = 10, Drilldown = true, Level = 1},
                        new ChartData {Name = "2014-6", Count = 10, Drilldown = true, Level = 2},
                        new ChartData {Name = "2015-7", Count = 10, Drilldown = true, Level = 3},
                        new ChartData {Name = "2015-8", Count = 10, Drilldown = true, Level = 4}
                    };
            }
        }

        /// <summary>
        /// Gets the visit usage report data.
        /// </summary>
        /// <value>
        /// The visit usage report data.
        /// </value>
        public static VisitUsageReportData VisitUsageReportData
        {
            get
            {
                var visitUsageReportData = new VisitUsageReportData();
                visitUsageReportData.ChartData.AddRange(ChartData);
                visitUsageReportData.PreviousYearChartData.AddRange(PreviousYearChartData);
                visitUsageReportData.UniqueUserData.AddRange(ChartData);
                visitUsageReportData.Years.AddRange(Years);
                return visitUsageReportData;
            }
        }

        /// <summary>
        /// Gets the general report monthly type data for user visit.
        /// </summary>
        /// <value>
        /// The general report monthly type data for user visit.
        /// </value>
        public static GeneralReportRequest GeneralReportMonthlyTypeDataForUserVisit
        {
            get
            {
                const string startDate = "02-01-2020";
                const string endDate = "02-01-2021";
                var generalReportRequest = new GeneralReportRequest
                {
                    StartDate = Convert.ToDateTime(startDate, CultureInfo.InvariantCulture).Date,
                    EndDate = Convert.ToDateTime(endDate, CultureInfo.InvariantCulture).Date,
                    ReportPeriod = ReportPeriod.Month,
                };
                generalReportRequest.CompanyIds.AddRange(new List<int> { 1, 2, 3 });
                return generalReportRequest;
            }
        }

        private static DataSet CompanyDetailsForNetPromoterScoreChart
        {
            get
            {
                var companyData = new DataSet { Locale = CultureInfo.InvariantCulture };
                var dataTable = new DataTable { Locale = CultureInfo.InvariantCulture };
                dataTable.Columns.Add("CompID", typeof(int));
                var dataRow = dataTable.NewRow();
                dataRow["CompID"] = "1";
                dataRow = dataTable.NewRow();
                dataRow["CompID"] = "2";
                dataRow = dataTable.NewRow();
                dataRow["CompID"] = "3";
                dataTable.Rows.Add(dataRow);
                companyData.Tables.Add(dataTable);
                return companyData;
            }
        }

        /// <summary>
        /// Gets the net promoter score report request.
        /// </summary>
        /// <value>
        /// The net promoter score report request.
        /// </value>
        private static GeneralReportRequest NetPromoterScoreReportRequest => new GeneralReportRequest
        {

            StartDate = new DateTime(2020, 07, 18, 10, 39, 14),
            EndDate = new DateTime(2021, 07, 19, 10, 39, 14),
            ReportOption = SearchReportGroup.CurrentPeriod,
            ReportPeriod = ReportPeriod.Month
        };

        /// <summary>
        /// Gets the net promoter score charts response.
        /// </summary>
        /// <value>
        /// The net promoter score charts response.
        /// </value>
        private static NetPromoterScoreChartResponse NetPromoterScoreChartsResponse => new NetPromoterScoreChartResponse
        {
            Scores = { 21, 35, 15, 0, 0, 0, 0, 0, 6, 8, 56, 14, 10 },
            Years = { "2020-07,2020-08,2020-09,2020-10,2020-11,2020-12,2020-01,2020-02,2020-03,2020-04,2020-05,2021-06,2021-07" }
        };

        #endregion
    }
}
