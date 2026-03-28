using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Model.BusinessModel.Company;
using LI.Model.BusinessModel.Nps;
using LI.Web.Areas.Administrator.Controllers.Reports;
using LI.Web.Areas.Administrator.ViewModel;
using LI.Web.Core.General;
using LI.Web.Core.Resources;
using LI.Web.Infrastructure.Extensions;
using LI.Web.Infrastructure.Results;
using LI.Web.Model;
using LI.Web.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Rhino.Mocks;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Web.Mvc;

namespace LI.Web.Test.Areas.Administrator.Controllers.Reports
{
    /// <summary>
    /// NPS dashboard controller test class
    /// </summary>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
    [TestClass]
    public class NpsDashboardControllerTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private NpsDashboardController _target;

        #endregion

        #region Properties

        /// <summary>
        ///Gets or sets the test context which provides information about and functionality for the current test run.
        ///</summary>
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
            _target = new NpsDashboardController
            {
                NpsDashboardService = MockNpsDashboardServiceProxy,
                CompanyManagementService = MockCompanyManagementServiceProxy
            };
            InitializeController(_target);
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
        /// Scenario: Test Index action for li admin.
        /// Expectation: Result and its viewmodel should not be null.
        /// </summary>
        [TestMethod]
        public void IndexLiAdminTest()
        {
            //Arrange
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
            MockCompanyManagementServiceProxy.Expect(x => x.GetCustomerSegments()).Return(GetCustomerSegments).IgnoreArguments();

            //Act
            var actual = _target.Index() as ViewResult;

            //Assert
            Assert.IsNotNull(actual);
            var model = actual.Model as NpsDashboardViewModel;
            Assert.IsNotNull(model);
            Assert.AreEqual(3, model.CustomerSegmentItems.Count);
            Assert.AreEqual(3, model.FeedbackPeriods.Count);
        }

        /// <summary>
        /// Scenario: Test Index action for company admin with allow nps dashboard.
        /// Expectation: Result and its viewmodel should not be null.
        /// </summary>
        [TestMethod]
        public void IndexCompanyAdminTest()
        {
            //Arrange
            SessionManager.UserRoles = new List<string>(new[] { UserRole.CompanyAdministrator });
            SessionManager.IsAllowNpsDashboardToCompanyAdmin = true;
            SessionManager.CompanyId = 2;
            MockCompanyManagementServiceProxy.Expect(x => x.GetCustomerSegments()).Return(GetCustomerSegments).IgnoreArguments();

            //Act
            var actual = _target.Index() as ViewResult;

            //Assert
            Assert.IsNotNull(actual);
            var model = actual.Model as NpsDashboardViewModel;
            Assert.IsNotNull(model);
            Assert.AreEqual(3, model.CustomerSegmentItems.Count);
            Assert.AreEqual(3, model.FeedbackPeriods.Count);
        }

        /// <summary>
        /// Scenario: Test auto complete company list for li admin.
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void AutoCompleteCompanyListLiAdminTest()
        {
            // Arrange
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
            var query = string.Empty;
            MockCompanyManagementServiceProxy.Expect(x => x.GetCompaniesForNpsDashboardByQuery(query)).Return(CompanyData).IgnoreArguments();

            //Act
            var actual = _target.AutoCompleteCompanyList(query) as JsonNetActionResult;

            //Assert
            Assert.IsNotNull(actual);
            var model = actual.Data as AutoCompleteResultsAdvance;
            Assert.IsNotNull(model);
            Assert.AreEqual(model.Suggestions[0].Data, CompanyData.ElementAt(0).CompanyId.ToString(CultureInfo.InvariantCulture));
        }

        /// <summary>
        /// Scenario: Test general list with not null for li admin.
        /// Expectation: Result should Get the general list with not null test.
        /// </summary>
        [TestMethod]
        public void GetGeneralListTest()
        {
            // Arrange
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
            var dashboard = new NpsDashboardRequest { CompanyId = 11, CustomerSegmentId = 13, StartDate = new DateTime(2019, 05, 01), EndDate = new DateTime(2019, 09, 01), ReportPeriod = "one", Limit = 5 };

            // Act
            var actual = _target.GetGeneralList(dashboard);

            // Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test general list with null test for li admin.
        /// Expectation: Result should Get the general list with null test.
        /// </summary>
        [TestMethod]
        public void GetGeneralListWithNullTest()
        {
            // Arrange
            MockNpsDashboardServiceProxy.Expect(x => x.GetGeneralStatistics(null)).Return(null).IgnoreArguments();

            // Act
            var actual = _target.GetGeneralList(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(false, actual.GetObject<bool>("success"));
        }

        /// <summary>
        /// Scenario: Test general list with allow NPS dashboard to company admin.
        /// Expectation: Result should Get the general list with not null test.
        /// </summary>
        [TestMethod]
        public void GetGeneralListWithCompanyAdminTest()
        {
            // Arrange
            var dashboard = new NpsDashboardRequest { CustomerSegmentId = 13, StartDate = new DateTime(2019, 05, 01), EndDate = new DateTime(2019, 09, 01), ReportPeriod = "one", Limit = 5, IsCompanyAdmin = true };
            SessionManager.UserRoles = new List<string>(new[] { UserRole.CompanyAdministrator });
            SessionManager.IsAllowNpsDashboardToCompanyAdmin = true;
            SessionManager.CompanyId = 11;
            MockNpsDashboardServiceProxy.Expect(x => x.GetGeneralStatistics(dashboard)).Return(GeneralStatisticsResponse).IgnoreArguments();

            // Act
            var actual = _target.GetGeneralList(dashboard);

            // Assert
            Assert.IsNotNull(actual);
            var model = actual.GetObject<GeneralStatisticsResponse>("response");
            Assert.IsNotNull(model);
            Assert.AreEqual(GeneralStatisticsResponse.FinalScore, model.FinalScore);
            Assert.AreEqual(GeneralStatisticsResponse.CompanyFinalResponses, model.CompanyFinalResponses);
            Assert.AreEqual(GeneralStatisticsResponse.CompanyFinalScore, model.CompanyFinalScore);
            Assert.AreEqual(GeneralStatisticsResponse.CurrentMonthScoreForCompanies, model.CurrentMonthScoreForCompanies);
            Assert.AreEqual(GeneralStatisticsResponse.CurrentYearScoreForCompanies, model.CurrentYearScoreForCompanies);
        }

        /// <summary>
        /// Scenario: Test user campaign with not null test for Li admin
        /// Expectation: Result should get the user campaign data 
        /// </summary>
        [TestMethod]
        public void GetUserCampaignsTest()
        {
            // Arrange
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
            var dashboard = new NpsDashboardRequest { CompanyId = 11, CustomerSegmentId = 13, StartDate = new DateTime(2019, 05, 01), EndDate = new DateTime(2019, 09, 01), ReportPeriod = "one", Limit = 5 };
            MockNpsDashboardServiceProxy.Expect(x => x.GetUserCampaigns(dashboard)).Return(UserCampaignListData).IgnoreArguments();

            // Act
            var actual = _target.GetUserCampaigns(dashboard);

            // Assert
            Assert.IsNotNull(actual);
            var model = actual.GetObject<UserCampaignResponse>("response");
            Assert.IsNotNull(model);
            Assert.AreEqual(UserCampaignListData.TotalRecords, model.TotalRecords);
        }

        /// <summary>
        /// Scenario: Test user campaign with null test for Li admin
        /// Expectation: Result should get the user campaign data with null test
        /// </summary>
        [TestMethod]
        public void GetUserCampaignsNullTest()
        {
            // Arrange
            MockNpsDashboardServiceProxy.Expect(x => x.GetUserCampaigns(null)).Return(null).IgnoreArguments();

            // Act
            var actual = _target.GetUserCampaigns(null);

            // Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(false, actual.GetObject<bool>("success"));
        }

        /// <summary>
        /// Scenario: Test user campaign with allow NPS dashboard to company admin.
        /// Expectation: Result should get the user campaign data 
        /// </summary>
        [TestMethod]
        public void GetUserCampaignsWithCompanyAdminTest()
        {
            // Arrange
            SessionManager.UserRoles = new List<string>(new[] { UserRole.CompanyAdministrator });
            SessionManager.IsAllowNpsDashboardToCompanyAdmin = true;
            SessionManager.CompanyId = 11;
            var dashboard = new NpsDashboardRequest { CustomerSegmentId = 13, StartDate = new DateTime(2019, 05, 01), EndDate = new DateTime(2019, 09, 01), ReportPeriod = "one", Limit = 5 };
            MockNpsDashboardServiceProxy.Expect(x => x.GetUserCampaigns(dashboard)).Return(UserCampaignListDataForCompanyAdmin).IgnoreArguments();

            // Act
            var actual = _target.GetUserCampaigns(dashboard);

            // Assert
            Assert.IsNotNull(actual);
            var model = actual.GetObject<UserCampaignResponse>("response");
            Assert.IsNotNull(model);
            Assert.AreEqual(UserCampaignListDataForCompanyAdmin.TotalRecords, model.TotalRecords);
        }

        /// <summary>
        /// Scenario: Test "GetNetPromoterScoreChartData" method for get net promoter score chart data for the month with allow NPS dashboard to company admin.
        /// Expectation: Result should not be null and response as expected.
        /// </summary>
        [TestMethod]
        public void GetNetPromoterScoreChartDataForMonthWithCompanyAdminTest()
        {
            // Arrange
            SessionManager.UserRoles = new List<string>(new[] { UserRole.CompanyAdministrator });
            SessionManager.IsAllowNpsDashboardToCompanyAdmin = true;
            SessionManager.CompanyId = 11;
            var request = new NpsDashboardRequest
            {
                ReportPeriod = ReportPeriod.Month,
                StartDate = new DateTime(2019, 10, 01, 00, 00, 00),
                EndDate = new DateTime(2019, 10, 31, 00, 00, 00)
            };
            MockNpsDashboardServiceProxy.Expect(x => x.GetNetPromoterScoreChartData(request)).Return(NetPromoterScoreChartResponseForMonth).IgnoreArguments();

            // Act
            var actual = _target.GetNetPromoterScoreChartData(request);

            // Assert
            Assert.IsNotNull(actual);
            var model = actual.GetObject<NetPromoterScoreChartResponse>("response");
            Assert.IsNotNull(model);
            Assert.AreEqual(NetPromoterScoreChartResponseForMonth.Detractors.ElementAt(0), model.Detractors.ElementAt(0));
            Assert.AreEqual(NetPromoterScoreChartResponseForMonth.Impressions.ElementAt(0), model.Impressions.ElementAt(0));
            Assert.AreEqual(NetPromoterScoreChartResponseForMonth.Passives.ElementAt(0), model.Passives.ElementAt(0));
            Assert.AreEqual(NetPromoterScoreChartResponseForMonth.Promoters.ElementAt(0), model.Promoters.ElementAt(0));
            Assert.AreEqual(NetPromoterScoreChartResponseForMonth.Responses.ElementAt(0), model.Responses.ElementAt(0));
            Assert.AreEqual(NetPromoterScoreChartResponseForMonth.Scores.ElementAt(0), model.Scores.ElementAt(0));
            Assert.AreEqual(NetPromoterScoreChartResponseForMonth.Years.ElementAt(0), model.Years.ElementAt(0));
            Assert.AreEqual(NetPromoterScoreChartResponseForMonth.TotalScore.ElementAt(0), model.TotalScore.ElementAt(0));
        }

        /// <summary>
        /// Scenario: Test "GetNetPromoterScoreChartData" method for get net promoter score chart data for the month.
        /// Expectation: Result should not be null and response as expected.
        /// </summary>
        [TestMethod]
        public void GetNetPromoterScoreChartDataForMonthTest()
        {
            // Arrange
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
            var request = new NpsDashboardRequest
            {
                ReportPeriod = ReportPeriod.Month,
                StartDate = new DateTime(2019, 10, 01, 00, 00, 00),
                EndDate = new DateTime(2019, 10, 31, 00, 00, 00)
            };
            MockNpsDashboardServiceProxy.Expect(x => x.GetNetPromoterScoreChartData(request)).Return(NetPromoterScoreChartResponseForMonth).IgnoreArguments();

            // Act
            var actual = _target.GetNetPromoterScoreChartData(request);

            // Assert
            Assert.IsNotNull(actual);
            var model = actual.GetObject<NetPromoterScoreChartResponse>("response");
            Assert.IsNotNull(model);
            Assert.AreEqual(NetPromoterScoreChartResponseForMonth.Detractors.ElementAt(0), model.Detractors.ElementAt(0));
            Assert.AreEqual(NetPromoterScoreChartResponseForMonth.Impressions.ElementAt(0), model.Impressions.ElementAt(0));
            Assert.AreEqual(NetPromoterScoreChartResponseForMonth.Passives.ElementAt(0), model.Passives.ElementAt(0));
            Assert.AreEqual(NetPromoterScoreChartResponseForMonth.Promoters.ElementAt(0), model.Promoters.ElementAt(0));
            Assert.AreEqual(NetPromoterScoreChartResponseForMonth.Responses.ElementAt(0), model.Responses.ElementAt(0));
            Assert.AreEqual(NetPromoterScoreChartResponseForMonth.Scores.ElementAt(0), model.Scores.ElementAt(0));
            Assert.AreEqual(NetPromoterScoreChartResponseForMonth.Years.ElementAt(0), model.Years.ElementAt(0));
            Assert.AreEqual(NetPromoterScoreChartResponseForMonth.TotalScore.ElementAt(0), model.TotalScore.ElementAt(0));
        }

        /// <summary>
        /// Scenario: Test net promoter score chart data with null test for Li admin.
        /// Expectation: Result should get the net promoter score chart data with null test.
        /// </summary>
        [TestMethod]
        public void GetNetPromoterScoreChartDataNullTest()
        {
            // Arrange
            MockNpsDashboardServiceProxy.Expect(x => x.GetNetPromoterScoreChartData(null)).Return(null).IgnoreArguments();

            // Act
            var actual = _target.GetNetPromoterScoreChartData(null);

            // Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(false, actual.GetObject<bool>("success"));
        }

        /// <summary>
        /// Scenario: Test "GetNetPromoterScoreChartData" method for get quarter wise the NPS data to represent chart.
        /// Expectation: Result should not be null and response as expected.
        /// </summary>
        [TestMethod]
        public void GetNetPromoterScoreChartDataForQuarterTest()
        {
            //Arrange
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
            var request = new NpsDashboardRequest
            {
                ReportPeriod = ReportPeriod.Quarter,
                StartDate = new DateTime(2019, 10, 01, 00, 00, 00),
                EndDate = new DateTime(2019, 10, 31, 00, 00, 00)
            };
            MockNpsDashboardServiceProxy.Expect(x => x.GetNetPromoterScoreChartData(request)).Return(NetPromoterScoreChartResponseForQuarter).IgnoreArguments();

            //Act
            var actual = _target.GetNetPromoterScoreChartData(request);

            //Assert
            Assert.IsNotNull(actual);
            var model = actual.GetObject<NetPromoterScoreChartResponse>("response");
            Assert.IsNotNull(model);
            Assert.AreEqual(NetPromoterScoreChartResponseForQuarter.Detractors.ElementAt(0), model.Detractors.ElementAt(0));
            Assert.AreEqual(NetPromoterScoreChartResponseForQuarter.Impressions.ElementAt(0), model.Impressions.ElementAt(0));
            Assert.AreEqual(NetPromoterScoreChartResponseForQuarter.Passives.ElementAt(0), model.Passives.ElementAt(0));
            Assert.AreEqual(NetPromoterScoreChartResponseForQuarter.Promoters.ElementAt(0), model.Promoters.ElementAt(0));
            Assert.AreEqual(NetPromoterScoreChartResponseForQuarter.Responses.ElementAt(0), model.Responses.ElementAt(0));
            Assert.AreEqual(NetPromoterScoreChartResponseForQuarter.Scores.ElementAt(0), model.Scores.ElementAt(0));
            Assert.AreEqual(NetPromoterScoreChartResponseForQuarter.TotalScore.ElementAt(0), model.TotalScore.ElementAt(0));
            Assert.AreEqual(NetPromoterScoreChartResponseForQuarter.Years.ElementAt(0), model.Years.ElementAt(0));
        }

        /// <summary>
        /// Scenario: Test "GetNetPromoterScoreChartData" method for get year wise the NPS data to represent chart.
        /// Expectation: Result should not be null and response as expected.
        /// </summary>
        [TestMethod]
        public void GetNetPromoterScoreChartDataForYearTest()
        {
            //Arrange
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
            var request = new NpsDashboardRequest
            {
                ReportPeriod = ReportPeriod.Year,
                StartDate = new DateTime(2019, 10, 01, 00, 00, 00),
                EndDate = new DateTime(2019, 10, 31, 00, 00, 00)
            };
            MockNpsDashboardServiceProxy.Expect(x => x.GetNetPromoterScoreChartData(request)).Return(NetPromoterScoreChartResponseForYear).IgnoreArguments();

            //Act
            var actual = _target.GetNetPromoterScoreChartData(request);

            //Assert
            Assert.IsNotNull(actual);
            var model = actual.GetObject<NetPromoterScoreChartResponse>("response");
            Assert.IsNotNull(model);
            Assert.AreEqual(NetPromoterScoreChartResponseForYear.Detractors.ElementAt(0), model.Detractors.ElementAt(0));
            Assert.AreEqual(NetPromoterScoreChartResponseForYear.Impressions.ElementAt(0), model.Impressions.ElementAt(0));
            Assert.AreEqual(NetPromoterScoreChartResponseForYear.Passives.ElementAt(0), model.Passives.ElementAt(0));
            Assert.AreEqual(NetPromoterScoreChartResponseForYear.Promoters.ElementAt(0), model.Promoters.ElementAt(0));
            Assert.AreEqual(NetPromoterScoreChartResponseForYear.Responses.ElementAt(0), model.Responses.ElementAt(0));
            Assert.AreEqual(NetPromoterScoreChartResponseForYear.Scores.ElementAt(0), model.Scores.ElementAt(0));
            Assert.AreEqual(NetPromoterScoreChartResponseForYear.TotalScore.ElementAt(0), model.TotalScore.ElementAt(0));
            Assert.AreEqual(NetPromoterScoreChartResponseForYear.Years.ElementAt(0), model.Years.ElementAt(0));
        }

        /// <summary>
        /// Scenario: Test "GetNetPromoterScoreChartData" method for get year wise with company tag the NPS data to represent chart.
        /// Expectation: Result should not be null and response as expected.
        /// </summary>
        [TestMethod]
        public void GetNetPromoterScoreChartDataWithCompanyTagTest()
        {
            //Arrange
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
            var request = new NpsDashboardRequest
            {
                CompanyId = 2,
                ReportPeriod = ReportPeriod.Year,
                StartDate = new DateTime(2019, 10, 01, 00, 00, 00),
                EndDate = new DateTime(2019, 10, 31, 00, 00, 00)
            };
            MockNpsDashboardServiceProxy.Expect(x => x.GetNetPromoterScoreChartData(request)).Return(NetPromoterScoreChartResponseForYearWithCompany).IgnoreArguments();

            //Act
            var actual = _target.GetNetPromoterScoreChartData(request);

            //Assert
            Assert.IsNotNull(actual);
            var model = actual.GetObject<NetPromoterScoreChartResponse>("response");
            Assert.IsNotNull(model);
            Assert.AreEqual(NetPromoterScoreChartResponseForYearWithCompany.Detractors.ElementAt(0), model.Detractors.ElementAt(0));
            Assert.AreEqual(NetPromoterScoreChartResponseForYearWithCompany.Impressions.ElementAt(0), model.Impressions.ElementAt(0));
            Assert.AreEqual(NetPromoterScoreChartResponseForYearWithCompany.Passives.ElementAt(0), model.Passives.ElementAt(0));
            Assert.AreEqual(NetPromoterScoreChartResponseForYearWithCompany.Promoters.ElementAt(0), model.Promoters.ElementAt(0));
            Assert.AreEqual(NetPromoterScoreChartResponseForYearWithCompany.Responses.ElementAt(0), model.Responses.ElementAt(0));
            Assert.AreEqual(NetPromoterScoreChartResponseForYearWithCompany.Scores.ElementAt(0), model.Scores.ElementAt(0));
            Assert.AreEqual(NetPromoterScoreChartResponseForYearWithCompany.Years.ElementAt(0), model.Years.ElementAt(0));
            Assert.AreEqual(NetPromoterScoreChartResponseForYearWithCompany.TotalScore.ElementAt(0), model.TotalScore.ElementAt(0));
        }

        /// <summary>
        /// Scenario: Test "GetCompanyNetPromoterScore" method for the company net promoter score details.
        /// Expectation: Result should not be null and response as expected.
        /// </summary>
        [TestMethod]
        public void GetCompanyNetPromoterScoreTest()
        {
            //Arrange
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
            var request = new NpsDashboardRequest
            {
                CompanyId = 2,
                StartDate = new DateTime(2019, 10, 08, 00, 00, 00),
                EndDate = new DateTime(2019, 11, 08, 00, 00, 00)
            };
            MockNpsDashboardServiceProxy.Expect(x => x.GetCompanyNetPromoterScore(request)).Return(CompanyNetPromoterScores).IgnoreArguments();

            //Act
            var actual = _target.GetCompanyNetPromoterScore(request);

            //Assert
            Assert.IsNotNull(actual);
            var model = actual.GetObject<ICollection<CompanyNetPromoterScoreData>>("response");
            Assert.IsNotNull(model);
            Assert.AreEqual(CompanyNetPromoterScores.ElementAt(0).CompanyName, model.ElementAt(0).CompanyName);
            Assert.AreEqual(CompanyNetPromoterScores.Count, model.Count);
            Assert.AreEqual(CompanyNetPromoterScores.ElementAt(0).Promoters, model.ElementAt(0).Promoters);
            Assert.AreEqual(CompanyNetPromoterScores.ElementAt(0).Passives, model.ElementAt(0).Passives);
            Assert.AreEqual(CompanyNetPromoterScores.ElementAt(0).Detractors, model.ElementAt(0).Detractors);
            Assert.AreEqual(CompanyNetPromoterScores.ElementAt(0).Impressions, model.ElementAt(0).Impressions);
            Assert.AreEqual(CompanyNetPromoterScores.ElementAt(0).Responses, model.ElementAt(0).Responses);
            Assert.AreEqual(CompanyNetPromoterScores.ElementAt(0).Score, model.ElementAt(0).Score);
            Assert.AreEqual(CompanyNetPromoterScores.ElementAt(0).ResponseRate, model.ElementAt(0).ResponseRate);
        }

        /// <summary>
        /// Scenario: Test "GetCompanyNetPromoterScore" method for the company net promoter score details with company admin and allow nps dashboard.
        /// Expectation: Result should not be null and response as expected.
        /// </summary>
        [TestMethod]
        public void GetCompanyNetPromoterScoreWithCompanyAdminTest()
        {
            //Arrange
            SessionManager.UserRoles = new List<string>(new[] { UserRole.CompanyAdministrator });
            SessionManager.IsAllowNpsDashboardToCompanyAdmin = true;
            SessionManager.CompanyId = 2;
            var request = new NpsDashboardRequest
            {
                StartDate = new DateTime(2019, 10, 08, 00, 00, 00),
                EndDate = new DateTime(2019, 11, 08, 00, 00, 00)
            };
            MockNpsDashboardServiceProxy.Expect(x => x.GetCompanyNetPromoterScore(request)).Return(CompanyNetPromoterScores).IgnoreArguments();

            //Act
            var actual = _target.GetCompanyNetPromoterScore(request);

            //Assert
            Assert.IsNotNull(actual);
            var model = actual.GetObject<ICollection<CompanyNetPromoterScoreData>>("response");
            Assert.IsNotNull(model);
            Assert.AreEqual(CompanyNetPromoterScores.ElementAt(0).CompanyName, model.ElementAt(0).CompanyName);
            Assert.AreEqual(CompanyNetPromoterScores.Count, model.Count);
            Assert.AreEqual(CompanyNetPromoterScores.ElementAt(0).Promoters, model.ElementAt(0).Promoters);
            Assert.AreEqual(CompanyNetPromoterScores.ElementAt(0).Passives, model.ElementAt(0).Passives);
            Assert.AreEqual(CompanyNetPromoterScores.ElementAt(0).Detractors, model.ElementAt(0).Detractors);
            Assert.AreEqual(CompanyNetPromoterScores.ElementAt(0).Impressions, model.ElementAt(0).Impressions);
            Assert.AreEqual(CompanyNetPromoterScores.ElementAt(0).Responses, model.ElementAt(0).Responses);
            Assert.AreEqual(CompanyNetPromoterScores.ElementAt(0).Score, model.ElementAt(0).Score);
            Assert.AreEqual(CompanyNetPromoterScores.ElementAt(0).ResponseRate, model.ElementAt(0).ResponseRate);
        }

        /// <summary>
        /// Scenario: Test the company net promoter score details with null.
        /// Expectation: Result should not be null and returns false.
        /// </summary>
        [TestMethod]
        public void GetCompanyNetPromoterScoreNullTest()
        {
            // Act
            var actual = _target.GetCompanyNetPromoterScore(null);

            // Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(false, actual.GetObject<bool>("success"));
        }

        /// <summary>
        /// Scenario: Test the company net promoter score without company identifier.
        /// Expectation: Result should not be null and returns false.
        /// </summary>
        [TestMethod]
        public void GetCompanyNetPromoterScoreWithoutCompanyIdTest()
        {
            //Arrange
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
            var request = new NpsDashboardRequest
            {
                StartDate = new DateTime(2019, 10, 08, 00, 00, 00),
                EndDate = new DateTime(2019, 11, 08, 00, 00, 00)
            };

            //Act
            var actual = _target.GetCompanyNetPromoterScore(request);

            // Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(false, actual.GetObject<bool>("success"));
        }

        /// <summary>
        /// Scenario: Test the company net promoter score where selected date is invalid 
        /// Expectation: Result should not be null and returns the error message.
        /// </summary>
        [TestMethod]
        public void GetCompanyNetPromoterScoreForSelectedInvalidDateTest()
        {
            // Arrange
            var request = new NpsDashboardRequest
            {
                StartDate = new DateTime(2022, 12, 08),
                EndDate = new DateTime(2035, 11, 08)
            };

            // Act
            var actual = _target.GetCompanyNetPromoterScore(request);

            // Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(false, actual.GetObject<bool>("success"));
            Assert.IsTrue(actual.GetObject<string>("errorMessage").IndexOf(TextResources.ReportDateNotValidMessage, StringComparison.Ordinal) > -1);
        }

        /// <summary>
        /// Scenario: Test get net promoter score chart data where selected date is invalid 
        /// Expectation: Result should not be null and returns the error message.
        /// </summary>
        [TestMethod]
        public void GetNetPromoterScoreChartDataForSelectedInvalidDateTest()
        {
            // Arrange
            var request = new NpsDashboardRequest
            {
                ReportPeriod = ReportPeriod.Month,
                StartDate = new DateTime(2022, 12, 08),
                EndDate = new DateTime(2035, 11, 08)
            };

            // Act
            var actual = _target.GetNetPromoterScoreChartData(request);

            // Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(false, actual.GetObject<bool>("success"));
            Assert.IsTrue(actual.GetObject<string>("errorMessage").IndexOf(TextResources.ReportDateNotValidMessage, StringComparison.Ordinal) > -1);
        }

        /// <summary>
        /// Scenario: Test general list where selected date is invalid 
        /// Expectation: Result should not be null and returns the error message.
        /// </summary>
        [TestMethod]
        public void GetGeneralListForSelectedInvalidDateTest()
        {
            // Arrange
            var request = new NpsDashboardRequest
            {
                CompanyId = 11,
                CustomerSegmentId = 13,
                StartDate = new DateTime(2022, 12, 08),
                EndDate = new DateTime(2035, 11, 08),
                ReportPeriod = "one",
                Limit = 5
            };

            // Act
            var actual = _target.GetGeneralList(request);

            // Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(false, actual.GetObject<bool>("success"));
            Assert.IsTrue(actual.GetObject<string>("errorMessage").IndexOf(TextResources.ReportDateNotValidMessage, StringComparison.Ordinal) > -1);
        }

        /// <summary>
        /// Scenario: Test user campaign where selected date is invalid 
        /// Expectation: Result should not be null and returns the error message.
        /// </summary>
        [TestMethod]
        public void GetUserCampaignsForSelectedInvalidDateTest()
        {
            // Arrange
            var request = new NpsDashboardRequest
            {
                CompanyId = 11,
                CustomerSegmentId = 13,
                StartDate = new DateTime(2022, 12, 08),
                EndDate = new DateTime(2035, 11, 08),
                ReportPeriod = "one",
                Limit = 5
            };

            // Act
            var actual = _target.GetUserCampaigns(request);

            // Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(false, actual.GetObject<bool>("success"));
            Assert.IsTrue(actual.GetObject<string>("errorMessage").IndexOf(TextResources.ReportDateNotValidMessage, StringComparison.Ordinal) > -1);
        }

        #endregion

        #region Test data

        /// <summary>
        /// Gets the get customer segments.
        /// </summary>
        /// <value>
        /// The get customer segments.
        /// </value>
        private static ICollection<CustomerSegment> GetCustomerSegments => new List<CustomerSegment>
        {
            new CustomerSegment
            {
                Id = 1,
                CustomerSegmentUnitName = "Tax",
                Name = "Tax Large"
            },
            new CustomerSegment
            {
                Id = 2,
                CustomerSegmentUnitName = "Tax",
                Name = "Tax Large"
            },
            new CustomerSegment
            {
                CustomerSegmentUnitName = "Others",
                Id = 10,
                Name = "Bookstore"
            }
        };

        /// <summary>
        /// Gets the company data.
        /// </summary>
        /// <value>
        /// The company data.
        /// </value>
        public static ICollection<CompanyData> CompanyData => new List<CompanyData>
        {
            new CompanyData { CompanyId = 1, CompanyName = "Comp Institute", CompanyType = CompanyType.Government },
            new CompanyData { CompanyId = 2, CompanyName = "Comp Company", CompanyType = CompanyType.Regular },
            new CompanyData { CompanyId = 3, CompanyName = "Comp Pilot", CompanyType = CompanyType.Pilot }
        };

        /// <summary>
        /// Gets the user campaign list data.
        /// </summary>
        /// <value>
        /// The user campaign list data.
        /// </value>
        private static UserCampaignResponse UserCampaignListData
        {
            get
            {
                var userCampaignData = new List<CampaignData>();
                var campaignData = new CampaignData { AddedDate = new DateTime(2016, 10, 15, 17, 10, 00), Comment = "Ideale zoekmachine voor alle juridische vragen.", CompanyName = null, AllowContactToUser = false, ContactInfo = null, Url = "https://www.legalintelligence.com/search?q=verhuiskosten%20letselschade&sort=RELEVANCE_DESC", Score = 7, UserName = null };
                userCampaignData.Add(campaignData);
                campaignData = new CampaignData { AddedDate = new DateTime(2016, 10, 15, 15, 10, 00), Comment = null, CompanyName = null, AllowContactToUser = false, ContactInfo = null, Url = "https://www.legalintelligence.com/search?q=voorvraag%20voorwaardelijk%20290&sort=RELEVANCE_DESC", Score = 10, UserName = null };
                userCampaignData.Add(campaignData);
                var userCampaignList = new UserCampaignResponse() { TotalRecords = 2 };
                userCampaignList.Campaigns.AddRange(userCampaignData);
                return userCampaignList;
            }
        }

        /// <summary>
        /// Gets the user campaign list data for company admin.
        /// </summary>
        /// <value>
        /// The user campaign list data for company admin.
        /// </value>
        private static UserCampaignResponse UserCampaignListDataForCompanyAdmin
        {
            get
            {
                var userCampaignList = new UserCampaignResponse() { TotalRecords = 2 };
                userCampaignList.Campaigns.AddRange(new List<CampaignData>
                {
                    new CampaignData {AddedDate = new DateTime(2016, 10, 15, 17, 10, 00), Comment = "Ideale zoekmachine voor alle juridische vragen.", Score = 7},
                    new CampaignData {AddedDate = new DateTime(2016, 10, 15, 15, 10, 00), Comment = null, Score = 10}
                });
                return userCampaignList;
            }
        }

        /// <summary>
        /// Gets the net promoter score chart response for month.
        /// </summary>
        /// <value>
        /// The net promoter score chart response for month.
        /// </value>
        private static NetPromoterScoreChartResponse NetPromoterScoreChartResponseForMonth => new NetPromoterScoreChartResponse
        {
            Detractors = { 11 },
            Impressions = { 725 },
            Passives = { 29 },
            Promoters = { 24 },
            Responses = { 64 },
            Scores = { 21 },
            TotalScore = { 64 },
            Years = { "2019-10" },
            ReportPeriodType = "ReportPeriod_Month"
        };

        /// <summary>
        /// Gets the net promoter score chart response for quarter.
        /// </summary>
        /// <value>
        /// The net promoter score chart response for quarter.
        /// </value>
        private static NetPromoterScoreChartResponse NetPromoterScoreChartResponseForQuarter => new NetPromoterScoreChartResponse
        {
            Detractors = { 11 },
            Impressions = { 766 },
            Passives = { 29 },
            Promoters = { 26 },
            Responses = { 66 },
            Scores = { 22 },
            TotalScore = { 66 },
            Years = { "2019-04" },
            ReportPeriodType = "ReportPeriod_Quarter"
        };

        /// <summary>
        /// Gets the net promoter score chart response for year.
        /// </summary>
        /// <value>
        /// The net promoter score chart response for year.
        /// </value>
        private static NetPromoterScoreChartResponse NetPromoterScoreChartResponseForYear => new NetPromoterScoreChartResponse
        {
            Detractors = { 29 },
            Impressions = { 3516 },
            Passives = { 123 },
            Promoters = { 126 },
            Responses = { 341 },
            Scores = { 35 },
            TotalScore = { 278 },
            Years = { "2019" },
            ReportPeriodType = "ReportPeriod_Year"
        };

        /// <summary>
        /// Gets the net promoter score chart response for year with company.
        /// </summary>
        /// <value>
        /// The net promoter score chart response for year with company.
        /// </value>
        private static NetPromoterScoreChartResponse NetPromoterScoreChartResponseForYearWithCompany => new NetPromoterScoreChartResponse
        {
            Detractors = { 3 },
            Impressions = { 117 },
            Passives = { 4 },
            Promoters = { 6 },
            Responses = { 13 },
            Scores = { 23 },
            TotalScore = { 13 },
            Years = { "2019" },
            ReportPeriodType = "ReportPeriod_Year"
        };

        /// <summary>
        /// Gets the company net promoter scores.
        /// </summary>
        /// <value>
        /// The company net promoter scores.
        /// </value>
        private static ICollection<CompanyNetPromoterScoreData> CompanyNetPromoterScores => new List<CompanyNetPromoterScoreData>
        {
            new CompanyNetPromoterScoreData { Impressions = 183, Responses = 10, Detractors = 4, Promoters = 5, Score = 5, Passives = 10, CompanyName = "Moon Company"}
        };

        /// <summary>
        /// Gets the general statistics response.
        /// </summary>
        /// <value>
        /// The general statistics response.
        /// </value>
        private static GeneralStatisticsResponse GeneralStatisticsResponse => new GeneralStatisticsResponse
        {
            CurrentMonthImpressions = 91,
            CurrentMonthResponses = 8,
            CurrentMonthScore = -13,
            CurrentYearImpressions = 3187,
            CurrentYearResponses = 308,
            CurrentYearScore = 35,
            FinalResponses = 10,
            FinalScore = 35,
            MonthResponses = 9,
            YearResponses = 10,
            CompanyFinalResponses = 10,
            CompanyFinalScore = 15,
            CurrentMonthScoreForCompanies = 13,
            CurrentYearScoreForCompanies = 35
        };

        #endregion
    }
}
