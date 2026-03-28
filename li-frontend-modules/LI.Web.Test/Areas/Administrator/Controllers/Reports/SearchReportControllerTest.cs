using LI.Core.Common.Constants;
using LI.Core.Common.Constants.Report;
using LI.Core.Extensions;
using LI.Core.Security;
using LI.Model.BusinessModel.Reports;
using LI.Model.BusinessModel.Reports.Search;
using LI.Model.BusinessModel.SubSite;
using LI.Web.Areas.Administrator.Controllers.Reports;
using LI.Web.Areas.Administrator.ViewModel.Reports;
using LI.Web.Core.General;
using LI.Web.Core.Resources;
using LI.Web.Infrastructure.Extensions;
using LI.Web.Test.Common;
using LI.Web.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Rhino.Mocks;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;
using SearchReportRequest = LI.Web.Areas.Administrator.Models.Report.SearchReportRequest;

namespace LI.Web.Test.Areas.Administrator.Controllers.Reports
{
    /// <summary>
    /// Search report controller test class
    /// </summary>
    [TestClass]
    public class SearchReportControllerTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private SearchReportController _target;

        #endregion

        #region Properties

        /// <summary>
        ///Gets or sets the test context which provides
        ///information about and functionality for the current test run.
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
            _target = new SearchReportController
            {
                DefaultCriteriaProviderService = MockDefaultCriteriaProviderServiceProxy,
                SearchReportService = MockSearchReportServiceProxy,
                LogManager = MockLoggingManager
            };
            CommonFunction.CompanyManagementService = MockCompanyManagementServiceProxy;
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

        #region Test Methods

        /// <summary>
        /// Scenario: Test Index action for li Admin.
        /// Expectation: Result and its viewmodel should not be null.
        /// </summary>
        [TestMethod]
        public void IndexForLIAdminTest()
        {
            //Arrange
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
            SessionManager.CompanyId = 2;
            MockDefaultCriteriaProviderServiceProxy.Expect(x => x.GetSearchReportGeneralFilters(null)).Return(SearchReportData).IgnoreArguments();

            //Act
            var actual = _target.Index(false) as ViewResult;

            //Assert
            Assert.IsNotNull(actual);
            var model = actual.Model as SearchReportViewModel;
            Assert.IsNotNull(model);
            if (SearchReportData.Applications is List<LI.Model.BusinessModel.Reports.Application> applications)
            {
                Assert.AreEqual((object)applications[0].ApplicationName, model.Applications.ElementAt(0).ApplicationName);
            }
            Assert.AreEqual(SearchReportData.SubSiteInformation.ElementAt(0).Name, model.SubSites.ElementAt(1).Name);
        }

        /// <summary>
        /// Scenario: Test Index action for sales users.
        /// Expectation: User should get forcefully logged out.
        /// </summary>
        [TestMethod]
        public void IndexForSalesUserUnauthorizedTest()
        {
            //Arrange
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
            var context = MockRepository.GenerateStub<HttpContextBase>();
            var mockRequest = MockRepository.GenerateStub<HttpRequestBase>();
            mockRequest.Stub(x => x.Url).Return(new Uri("https://localhost/liweb/reports/salesreport/sourceusage"));
            context.Stub(x => x.Request).Return(mockRequest);
            _target.ControllerContext = new ControllerContext(context, new RouteData(), _target);
            SessionManager.CompanyId = 2;
            MockDefaultCriteriaProviderServiceProxy.Expect(x => x.GetSearchReportGeneralFilters(null)).Return(SearchReportData).IgnoreArguments();

            //Act
            var actual = _target.Index(false) as RedirectResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Url);
            Assert.IsTrue(actual.Url.Contains("~/usermenu/logoff/?logoff=F"));
        }

        /// <summary>
        /// Scenario: Test Index action for li admin.
        /// Expectation: User should get forcefully logged out.
        /// </summary>
        [TestMethod]
        public void IndexLIAdminUnauthorizedTest()
        {
            //Arrange
            SessionManager.UserRoles = new List<string>(new[] { UserRole.SalesAdministrator });
            var context = MockRepository.GenerateStub<HttpContextBase>();
            var mockRequest = MockRepository.GenerateStub<HttpRequestBase>();
            mockRequest.Stub(x => x.Url).Return(new Uri("https://localhost/liweb/reports/liadminreport/sourceusage"));
            context.Stub(x => x.Request).Return(mockRequest);
            _target.ControllerContext = new ControllerContext(context, new RouteData(), _target);
            SessionManager.CompanyId = 2;
            MockDefaultCriteriaProviderServiceProxy.Expect(x => x.GetSearchReportGeneralFilters(null)).Return(SearchReportData).IgnoreArguments();

            //Act
            var actual = _target.Index(false) as RedirectResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Url);
            Assert.IsTrue(actual.Url.Contains("~/usermenu/logoff/?logoff=F"));
        }

        /// <summary>
        /// Scenario: Test Get chart monthly data action 
        /// Expectation: Chart data should not be null.
        /// </summary>
        [TestMethod]
        public void GetChartMonthReportTest()
        {
            // Arrange
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
            MockSearchReportServiceProxy.Expect(x => x.GetTotalSearchesReport(null)).IgnoreArguments().Return(SearchReportData).IgnoreArguments();

            // Act
            var actual = _target.GetTotalSearchesReport(SearchMonthReportRequest, false) as JsonResult;

            // Assert
            CheckResponse(actual);
        }

        /// <summary>
        /// Scenario: Test Get chart quaterly data action 
        /// Expectation: Chart data should not be null.
        /// </summary>
        [TestMethod]
        public void GetChartQuarterReportTest()
        {
            // Arrange
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
            MockSearchReportServiceProxy.Expect(x => x.GetTotalSearchesReport(null)).IgnoreArguments().Return(SearchReportData).IgnoreArguments();

            // Act
            var actual = _target.GetTotalSearchesReport(SearchQuarterReportRequest, true) as JsonResult;

            // Assert
            CheckResponse(actual);
        }

        /// <summary>
        /// Scenario: Test Get chart weekly data action 
        /// Expectation: Chart data should not be null.
        /// </summary>
        [TestMethod]
        public void GetChartWeekReportTest()
        {
            // Arrange
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
            MockSearchReportServiceProxy.Expect(x => x.GetTotalSearchesReport(null)).IgnoreArguments().Return(SearchReportData).IgnoreArguments();

            // Act
            var actual = _target.GetTotalSearchesReport(SearchWeekReportRequest, false) as JsonResult;

            // Assert
            CheckResponse(actual);
        }

        /// <summary>
        /// Scenario: Test Get chart weekly data action 
        /// Expectation: Chart data should not be null.
        /// </summary>
        [TestMethod]
        public void GetChartWeekReportFromSalesReportTest()
        {
            // Arrange
            SessionManager.UserRoles = new List<string>(new[] { UserRole.SalesAdministrator });
            MockSearchReportServiceProxy.Expect(x => x.GetTotalSearchesReport(null)).IgnoreArguments().Return(SearchReportData).IgnoreArguments();

            // Act
            var actual = _target.GetTotalSearchesReport(SearchWeekReportRequestForSalesReport, true) as JsonResult;

            // Assert
            CheckResponse(actual);
        }

        /// <summary>
        /// Scenario: Test get total searches report method when solr exception
        /// Expectation: Result should not be null and returns the error message.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "SolrException")]
        [TestMethod]
        public void GetTotalSearchesReportWhenSolrExceptionTest()
        {
            //Arrange
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
            MockSearchReportServiceProxy.Expect(x => x.GetTotalSearchesReport(null)).IgnoreArguments().Throw(new HttpException("org.apache.solr.common.SolrException")).IgnoreArguments();
            MockLoggingManager.Expect(x => x.LogErrorMessage(string.Empty, MockHttpContextBase)).IgnoreArguments();

            // Act
            var actual = _target.GetTotalSearchesReport(SearchWeekReportRequest, false) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(false, actual.GetObject<bool>("success"));
            Assert.IsTrue(actual.GetObject<string>("errorMessage").IndexOf(TextResources.SolrSearchSyntaxErrorMessage, StringComparison.Ordinal) > -1);
        }

        /// <summary>
        /// Scenario: Test Get chart data action where selected date is invalid 
        /// Expectation: Chart data should not be null.
        /// </summary>
        [TestMethod]
        public void GetChartReportForSelectedInvalidDateTest()
        {
            // Arrange
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
            MockSearchReportServiceProxy.Expect(x => x.GetTotalSearchesReport(null)).IgnoreArguments().Return(SearchReportData).IgnoreArguments();

            // Act
            var actual = _target.GetTotalSearchesReport(SearchReportRequestWithInvalidDate, false) as JsonResult;

            // Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(false, actual.GetObject<bool>("success"));
            Assert.IsTrue(actual.GetObject<string>("errorMessage").IndexOf(TextResources.ReportDateNotValidMessage, StringComparison.Ordinal) > -1);
        }

        /// <summary>
        /// Scenario: Test method for verifying nullable. 
        /// Expectation: Result should not be null and response as expected.
        /// </summary>
        [TestMethod]
        public void GetTotalSearchesReportNullTest()
        {
            // Act
            var actual = _target.GetTotalSearchesReport(null, false) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            Assert.AreEqual(false, actual.GetObject<bool>("success"));
        }

        /// <summary>
        /// Scenario: Test Get chart weekly data action 
        /// Expectation: Chart data should not be null.
        /// </summary>
        [TestMethod]
        public void GetChartWeekReportFromCompanyReportTest()
        {
            // Arrange
            SessionManager.UserRoles = new List<string>(new[] { UserRole.CompanyAdministrator });
            MockSearchReportServiceProxy.Expect(x => x.GetTotalSearchesReport(null)).IgnoreArguments().Return(SearchReportData).IgnoreArguments();

            // Act
            var actual = _target.GetTotalSearchesReport(SearchWeekReportRequest, false) as JsonResult;

            // Assert
            CheckResponse(actual);
        }

        /// <summary>
        /// Scenario: Test method to get total searches report.
        /// Expectation: Result should not be null and response as expected.
        /// </summary>
        [TestMethod]
        public void GetTotalSearchesReportTamperedRequestTest()
        {
            //Arrange
            MockSearchReportServiceProxy.Expect(x => x.GetExportSchedules(1, null, UserRole.LegalIntelligenceAdministrator)).IgnoreArguments();

            //Act
            var actual = _target.GetTotalSearchesReport(SearchReportExportTamperedRequest, false);

            //Assert
            Assert.IsNotNull(actual);
            var response = actual as JsonResult;
            var jsonToken = response.Parse();
            Assert.AreEqual(TextResources.InvalidRequestMessage, jsonToken.GetObject<string>("errorMessage"));
        }

        /// <summary>
        /// Scenario: Test method for get the frequent searches report with max day for report export.
        /// Expectation: Result should not be null and response as expected.
        /// </summary>
        [TestMethod]
        public void GetFrequentSearchesReportWithMaxDaysForReportExportTest()
        {
            // Arrange
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
            MockSearchReportServiceProxy.Expect(x => x.GetFrequentSearchesReport(null)).IgnoreArguments().Return(FrequentSearchReportData).IgnoreArguments();

            // Act
            var actual = _target.GetFrequentSearchesReport(FrequentSearchReportRequestForMaxDaysForReportExport) as JsonResult;

            // Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(false, actual.GetObject<bool>("success"));
            Assert.IsTrue(actual.GetObject<string>("errorMessage").IndexOf(TextResources.SearchReportMaximumDateMessage, StringComparison.Ordinal) > -1);
        }

        /// <summary>
        /// Scenario: Test method for get the frequent searches report.
        /// Expectation: Result should not be null and response as expected.
        /// </summary>
        [TestMethod]
        public void GetFrequentSearchesReportTest()
        {
            // Arrange
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
            MockSearchReportServiceProxy.Expect(x => x.GetFrequentSearchesReport(null)).IgnoreArguments().Return(FrequentSearchReportData).IgnoreArguments();

            // Act
            var actual = _target.GetFrequentSearchesReport(FrequentSearchReportRequest) as JsonResult;

            // Assert
            CheckResponse(actual);
        }

        /// <summary>
        /// Scenario: Test method for get the frequent searches report with customer segment.
        /// Expectation: Result should not be null and response as expected.
        /// </summary>
        [TestMethod]
        public void GetFrequentSearchesReportWithCustomerSegmentTest()
        {
            // Arrange
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
            MockSearchReportServiceProxy.Expect(x => x.GetFrequentSearchesReport(null)).IgnoreArguments().Return(FrequentSearchReportDataForCompany).IgnoreArguments();

            // Act
            var actual = _target.GetFrequentSearchesReport(SearchReportRequestWithCustomerSegment) as JsonResult;

            // Assert
            CheckResponse(actual);
        }

        /// <summary>
        /// Scenario: Test get frequent searches report method when solr exception
        /// Expectation: Result should not be null and returns the error message.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "SolrException")]
        [TestMethod]
        public void GetFrequentSearchesReportWhenSolrExceptionTest()
        {
            //Arrange
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
            MockSearchReportServiceProxy.Expect(x => x.GetFrequentSearchesReport(null)).IgnoreArguments().Throw(new HttpException("org.apache.solr.common.SolrException")).IgnoreArguments();
            MockLoggingManager.Expect(x => x.LogErrorMessage(string.Empty, MockHttpContextBase)).IgnoreArguments();

            // Act
            var actual = _target.GetFrequentSearchesReport(SearchQuarterReportRequest) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(false, actual.GetObject<bool>("success"));
            Assert.IsTrue(actual.GetObject<string>("errorMessage").IndexOf(TextResources.SolrSearchSyntaxErrorMessage, StringComparison.Ordinal) > -1);
        }

        /// <summary>
        /// Scenario: Test method for get the frequent searches report with company.
        /// Expectation: Result should not be null and response as expected.
        /// </summary>
        [TestMethod]
        public void GetFrequentSearchesReportWithCompanyIdTest()
        {
            // Arrange
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
            MockSearchReportServiceProxy.Expect(x => x.GetFrequentSearchesReport(null)).IgnoreArguments().Return(FrequentSearchReportDataForCompany).IgnoreArguments();

            // Act
            var actual = _target.GetFrequentSearchesReport(SearchWeekReportRequest) as JsonResult;

            // Assert
            CheckResponse(actual);
        }

        /// <summary>
        /// Scenario: Test get the frequent searches report action where selected date is invalid 
        /// Expectation: Result should not be null and response as expected.
        /// </summary>
        [TestMethod]
        public void GetFrequentSearchesReportForSelectedInvalidDateTest()
        {
            // Arrange
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
            MockSearchReportServiceProxy.Expect(x => x.GetFrequentSearchesReport(null)).IgnoreArguments().Return(FrequentSearchReportData).IgnoreArguments();

            // Act
            var actual = _target.GetFrequentSearchesReport(FrequentSearchReportRequestWithInvalidDate) as JsonResult;

            // Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(false, actual.GetObject<bool>("success"));
            Assert.IsTrue(actual.GetObject<string>("errorMessage").IndexOf(TextResources.ReportDateNotValidMessage, StringComparison.Ordinal) > -1);
        }

        /// <summary>
        /// Scenario: Test method for verifying nullable. 
        /// Expectation: Result should not be null and response as expected.
        /// </summary>
        [TestMethod]
        public void GetFrequentSearchesReportNullTest()
        {
            // Act
            var actual = _target.GetFrequentSearchesReport(null) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            Assert.AreEqual(false, actual.GetObject<bool>("success"));
        }

        /// <summary>
        /// Scenario: Test method for get the frequent searches report with search query.
        /// Expectation: Result should not be null and response as expected.
        /// </summary>
        [TestMethod]
        public void GetFrequentSearchesReportWithSearchQueryTest()
        {
            // Arrange
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
            MockSearchReportServiceProxy.Expect(x => x.GetFrequentSearchesReport(null)).IgnoreArguments().Return(FrequentSearchReportDataWithSearchQuery).IgnoreArguments();

            // Act
            var actual = _target.GetFrequentSearchesReport(GetFrequentSearchReportRequestWithSearchQuery) as JsonResult;

            // Assert
            CheckResponse(actual);
        }

        /// <summary>
        /// Scenario: Test method for get the frequent searches report with customer segment unit.
        /// Expectation: Result should not be null and response as expected.
        /// </summary>
        [TestMethod]
        public void GetFrequentSearchesReportWithCustomerSegmentUnitTest()
        {
            // Arrange
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
            MockSearchReportServiceProxy.Expect(x => x.GetFrequentSearchesReport(null)).IgnoreArguments().Return(FrequentSearchReportDataForCompany).IgnoreArguments();

            // Act
            var actual = _target.GetFrequentSearchesReport(SearchQuarterReportRequest) as JsonResult;

            // Assert
            CheckResponse(actual);
        }

        /// <summary>
        /// Scenario: Test method for get total searches per segment report.
        /// Expectation: Result should not be null and response as expected.
        /// </summary>
        [TestMethod]
        public void GetTotalSearchesPerSegmentReportTest()
        {
            // Arrange
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
            MockSearchReportServiceProxy.Expect(x => x.GetTotalSearchesPerSegmentReport(null)).IgnoreArguments().Return(SearchesPerSegmentData).IgnoreArguments();

            // Act
            var actual = _target.GetTotalSearchesPerSegmentReport(SearchesPerSegmentReportRequest) as JsonResult;

            // Assert
            CheckResponse(actual);
        }

        /// <summary>
        /// Scenario: Test method for get total searches per segment report where selected date is invalid.
        /// Expectation: Result should not be null and response as expected.
        /// </summary>
        [TestMethod]
        public void GetTotalSearchesPerSegmentReportForSelectedInvalidDateTest()
        {
            // Arrange
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
            MockSearchReportServiceProxy.Expect(x => x.GetTotalSearchesPerSegmentReport(null)).IgnoreArguments().Return(SearchesPerSegmentData).IgnoreArguments();

            // Act
            var actual = _target.GetTotalSearchesPerSegmentReport(SearchesPerSegmentReportRequestWithInvalidDate) as JsonResult;

            // Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(false, actual.GetObject<bool>("success"));
            Assert.IsTrue(actual.GetObject<string>("errorMessage").IndexOf(TextResources.ReportDateNotValidMessage, StringComparison.Ordinal) > -1);
        }

        /// <summary>
        /// Scenario: Test method for verifying nullable. 
        /// Expectation: Result should not be null and response as expected.
        /// </summary>
        [TestMethod]
        public void GetTotalSearchesPerSegmentReportNullTest()
        {
            // Act
            var actual = _target.GetTotalSearchesPerSegmentReport(null) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            Assert.AreEqual(false, actual.GetObject<bool>("success"));
        }

        /// <summary>
        /// Scenario: Test get total searches per segment report method when solr exception
        /// Expectation: Result should not be null and returns the error message.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "SolrException")]
        [TestMethod]
        public void GetTotalSearchesPerSegmentReportWhenSolrExceptionTest()
        {
            //Arrange
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
            MockSearchReportServiceProxy.Expect(x => x.GetTotalSearchesPerSegmentReport(null)).IgnoreArguments().Throw(new HttpException("org.apache.solr.common.SolrException")).IgnoreArguments();
            MockLoggingManager.Expect(x => x.LogErrorMessage(string.Empty, MockHttpContextBase)).IgnoreArguments();

            // Act
            var actual = _target.GetTotalSearchesPerSegmentReport(SearchesPerSegmentReportRequest) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(false, actual.GetObject<bool>("success"));
            Assert.IsTrue(actual.GetObject<string>("errorMessage").IndexOf(TextResources.SolrSearchSyntaxErrorMessage, StringComparison.Ordinal) > -1);
        }

        /// <summary>
        /// Scenario: Test Index action for sales report.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void IndexForSalesReportTest()
        {
            //Arrange
            SessionManager.UserRoles = new List<string>(new[] { UserRole.SalesAdministrator });
            SessionManager.CompanyId = 2;
            MockDefaultCriteriaProviderServiceProxy.Expect(x => x.GetSearchReportGeneralFilters(null)).Return(SearchReportData).IgnoreArguments();
            MockDefaultCriteriaProviderServiceProxy.Expect(x => x.GetAccountManagers()).Return(AccountManagers);

            //Act
            var actual = _target.Index(true) as ViewResult;

            //Assert
            Assert.IsNotNull(actual);
            var actualViewModel = actual.Model as SearchReportViewModel;
            Assert.IsNotNull(actualViewModel);
            Assert.IsTrue(actualViewModel.AccountManagers.HasItem());
            Assert.AreEqual(AccountManagers.ElementAt(0), actualViewModel.AccountManagers.ElementAt(0).Value);
        }

        /// <summary>
        /// Scenario: Test method for get the total searches report with email domains.
        /// Expectation: Result should not be null and response as expected.
        /// </summary>
        [TestMethod]
        public void GetTotalSearchesReportWithEmailDomainsTest()
        {
            // Arrange
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
            MockSearchReportServiceProxy.Expect(x => x.GetTotalSearchesReport(null)).IgnoreArguments().Return(SearchReportData).IgnoreArguments();

            // Act
            var actual = _target.GetTotalSearchesReport(GetSearchReportRequestForEmailDomains, false) as JsonResult;

            // Assert
            CheckResponse(actual);
        }

        /// <summary>
        /// Scenario: Test method for get total searches per segment report with email domain.
        /// Expectation: Result should not be null and response as expected.
        /// </summary>
        [TestMethod]
        public void GetTotalSearchesPerSegmentReportWithEmailDomainsTest()
        {
            // Arrange
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
            MockSearchReportServiceProxy.Expect(x => x.GetTotalSearchesPerSegmentReport(null)).IgnoreArguments().Return(SearchesPerSegmentData).IgnoreArguments();

            // Act
            var actual = _target.GetTotalSearchesPerSegmentReport(GetSearchReportRequestForEmailDomains) as JsonResult;

            // Assert
            CheckResponse(actual);
        }

        /// <summary>
        /// Scenario: Test method for get the frequent searches report with email domain.
        /// Expectation: Result should not be null and response as expected.
        /// </summary>
        [TestMethod]
        public void GetFrequentSearchesReportWithEmailDomainsTest()
        {
            // Arrange
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
            MockSearchReportServiceProxy.Expect(x => x.GetFrequentSearchesReport(null)).IgnoreArguments().Return(FrequentSearchReportData).IgnoreArguments();

            // Act
            var actual = _target.GetFrequentSearchesReport(GetSearchReportRequestForEmailDomains) as JsonResult;

            // Assert
            CheckResponse(actual);
        }

        /// <summary>
        /// Scenario: Test "GetSearchPerformanceReport" To Gets the search performance monthly data action.
        /// Expectation: Result should not be null and response as expected.
        /// </summary>
        [TestMethod]
        public void GetSearchPerformanceMonthReportTest()
        {
            // Arrange
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
            MockSearchReportServiceProxy.Expect(x => x.GetSearchPerformanceReport(null)).IgnoreArguments().Return(SearchReportData);

            // Act
            var actual = _target.GetSearchPerformanceReport(SearchMonthReportRequest) as JsonResult;

            // Assert
            CheckResponse(actual);
        }

        /// <summary>
        /// Scenario: Test "GetSearchPerformanceReport" To Gets the search performance quaterly data action.
        /// Expectation: Result should not be null and response as expected.
        /// </summary>
        [TestMethod]
        public void GetSearchPerformanceQuarterReportTest()
        {
            // Arrange
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
            MockSearchReportServiceProxy.Expect(x => x.GetSearchPerformanceReport(null)).IgnoreArguments().Return(SearchReportData);

            // Act
            var actual = _target.GetSearchPerformanceReport(SearchQuarterReportRequest) as JsonResult;

            // Assert
            CheckResponse(actual);
        }

        /// <summary>
        /// Scenario: Test "GetSearchPerformanceReport" To Gets the search performance weekly data action.
        /// Expectation: Result should not be null and response as expected.
        /// </summary>
        [TestMethod]
        public void GetSearchPerformanceWeekReportTest()
        {
            // Arrange
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
            MockSearchReportServiceProxy.Expect(x => x.GetSearchPerformanceReport(null)).IgnoreArguments().Return(SearchReportData);

            // Act
            var actual = _target.GetSearchPerformanceReport(SearchWeekReportRequest) as JsonResult;

            // Assert
            CheckResponse(actual);
        }

        /// <summary>
        /// Scenario: Test get the search performance report method when solr exception
        /// Expectation: Result should not be null and returns the error message.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "SolrException")]
        [TestMethod]
        public void GetSearchPerformanceReportWhenSolrExceptionTest()
        {
            //Arrange
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
            MockSearchReportServiceProxy.Expect(x => x.GetSearchPerformanceReport(null)).IgnoreArguments().Throw(new HttpException("org.apache.solr.common.SolrException"));
            MockLoggingManager.Expect(x => x.LogErrorMessage(string.Empty, MockHttpContextBase)).IgnoreArguments();

            // Act
            var actual = _target.GetSearchPerformanceReport(SearchWeekReportRequest) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(false, actual.GetObject<bool>("success"));
            Assert.IsTrue(actual.GetObject<string>("errorMessage").IndexOf(TextResources.SolrSearchSyntaxErrorMessage, StringComparison.Ordinal) > -1);
        }

        /// <summary>
        /// Scenario: Test get the search performance data action where selected date is invalid 
        /// Expectation: Chart data should not be null.
        /// </summary>
        [TestMethod]
        public void GetSearchPerformanceReportForSelectedInvalidDateTest()
        {
            // Arrange
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
            MockSearchReportServiceProxy.Expect(x => x.GetSearchPerformanceReport(null)).IgnoreArguments().Return(SearchReportData);

            // Act
            var actual = _target.GetSearchPerformanceReport(SearchReportRequestWithInvalidDate) as JsonResult;

            // Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(false, actual.GetObject<bool>("success"));
            Assert.IsTrue(actual.GetObject<string>("errorMessage").IndexOf(TextResources.ReportDateNotValidMessage, StringComparison.Ordinal) > -1);
        }

        /// <summary>
        /// Scenario: Test method for verifying nullable. 
        /// Expectation: Result should not be null and response as expected.
        /// </summary>
        [TestMethod]
        public void GetSearchPerformanceReportNullTest()
        {
            // Act
            var actual = _target.GetSearchPerformanceReport(null) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            Assert.AreEqual(false, actual.GetObject<bool>("success"));
        }

        /// <summary>
        /// Scenario: Test the export report weekly data action 
        /// Expectation: Chart data should not be null.
        /// </summary>
        [TestMethod]
        public void SearchReportExportTest()
        {
            // Arrange
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
            SessionManager.UserId = TestUserData.UserId;
            MockSearchReportServiceProxy.Expect(x => x.SendSearchReport(null)).IgnoreArguments();

            // Act
            var actual = _target.SearchReportExport(SearchWeekReportRequest, SearchReportType.TotalSearches, false) as JsonResult;

            // Assert
            CheckResponse(actual);
        }

        /// <summary>
        /// Scenario: Test the export report weekly data action from sales report 
        /// Expectation: Chart data should not be null.
        /// </summary>
        [TestMethod]
        public void ExportSearchWeeklyReportFromSalesReportTest()
        {
            // Arrange
            SessionManager.UserRoles = new List<string>(new[] { UserRole.SalesAdministrator });
            SessionManager.UserId = TestUserData.UserId;
            MockSearchReportServiceProxy.Expect(x => x.SendSearchReport(null)).IgnoreArguments();

            // Act
            var actual = _target.SearchReportExport(SearchWeekReportRequestForSalesReport, SearchReportType.TotalSearches, true) as JsonResult;

            // Assert
            CheckResponse(actual);
        }

        /// <summary>
        /// Scenario: Test searches report export method when solr exception
        /// Expectation: Result should not be null and returns the error message.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "SolrException")]
        [TestMethod]
        public void SearchReportExportWhenSolrExceptionTest()
        {
            //Arrange
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
            SessionManager.UserId = TestUserData.UserId;
            MockSearchReportServiceProxy.Expect(x => x.SendSearchReport(null)).IgnoreArguments().Throw(new HttpException("org.apache.solr.common.SolrException")).IgnoreArguments();
            MockLoggingManager.Expect(x => x.LogErrorMessage(string.Empty, MockHttpContextBase)).IgnoreArguments();

            // Act
            var actual = _target.SearchReportExport(SearchWeekReportRequest, SearchReportType.TotalSearches, false) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(false, actual.GetObject<bool>("success"));
            Assert.IsTrue(actual.GetObject<string>("errorMessage").IndexOf(TextResources.SolrSearchSyntaxErrorMessage, StringComparison.Ordinal) > -1);
        }

        /// <summary>
        /// Scenario: Test searches report export action where selected date is invalid 
        /// Expectation: Chart data should not be null.
        /// </summary>
        [TestMethod]
        public void SearchReportExportForSelectedInvalidDateTest()
        {
            // Arrange
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
            SessionManager.UserId = TestUserData.UserId;
            MockSearchReportServiceProxy.Expect(x => x.SendSearchReport(null)).IgnoreArguments();

            // Act
            var actual = _target.SearchReportExport(SearchReportRequestWithInvalidDate, SearchReportType.TotalSearches, false) as JsonResult;

            // Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(false, actual.GetObject<bool>("success"));
            Assert.IsTrue(actual.GetObject<string>("errorMessage").IndexOf(TextResources.ReportDateNotValidMessage, StringComparison.Ordinal) > -1);
        }

        /// <summary>
        /// Scenario: Test method for verifying nullable. 
        /// Expectation: Result should not be null and response as expected.
        /// </summary>
        [TestMethod]
        public void SearchReportExportNullTest()
        {
            // Act
            var actual = _target.SearchReportExport(null, SearchReportType.TotalSearches, false) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            Assert.AreEqual(false, actual.GetObject<bool>("success"));
        }

        /// <summary>
        /// Scenario: Test export weekly data action 
        /// Expectation: Chart data should not be null.
        /// </summary>
        [TestMethod]
        public void ExportWeekReportFromCompanyReportTest()
        {
            // Arrange
            SessionManager.UserRoles = new List<string>(new[] { UserRole.CompanyAdministrator });
            SessionManager.UserId = TestUserData.UserId;
            MockSearchReportServiceProxy.Expect(x => x.SendSearchReport(null)).IgnoreArguments();

            // Act
            var actual = _target.SearchReportExport(SearchWeekReportRequest, SearchReportType.TotalSearches, false) as JsonResult;

            // Assert
            CheckResponse(actual);
        }

        /// <summary>
        /// Scenario: Test method for searches report export with email domains.
        /// Expectation: Result should not be null and response as expected.
        /// </summary>
        [TestMethod]
        public void SearchReportExportWithEmailDomainsTest()
        {
            // Arrange
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
            SessionManager.UserId = TestUserData.UserId;
            MockSearchReportServiceProxy.Expect(x => x.SendSearchReport(null)).IgnoreArguments();

            // Act
            var actual = _target.SearchReportExport(GetSearchReportRequestForEmailDomains, SearchReportType.TotalSearches, false) as JsonResult;

            // Assert
            CheckResponse(actual);
        }

        /// <summary>
        /// Scenario: Test method for searches report export for the frequent searches.
        /// Expectation: Result should not be null and response as expected.
        /// </summary>
        [TestMethod]
        public void SearchReportExportForFrequentSearchesReportTest()
        {
            // Arrange
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
            SessionManager.UserId = TestUserData.UserId;
            MockSearchReportServiceProxy.Expect(x => x.SendSearchReport(null)).IgnoreArguments();

            // Act
            var actual = _target.SearchReportExport(SearchQuarterReportRequest, SearchReportType.FrequentSearches, true) as JsonResult;

            // Assert
            CheckResponse(actual);
        }

        /// <summary>
        /// Scenario: Test method for searches report export for the search performance.
        /// Expectation: Result should not be null and response as expected.
        /// </summary>
        [TestMethod]
        public void SearchReportExportForSearchPerformanceReportTest()
        {
            // Arrange
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
            SessionManager.UserId = TestUserData.UserId;
            MockSearchReportServiceProxy.Expect(x => x.SendSearchReport(null)).IgnoreArguments();

            // Act
            var actual = _target.SearchReportExport(SearchQuarterReportRequest, SearchReportType.SearchPerformance, true) as JsonResult;

            // Assert
            CheckResponse(actual);
        }

        /// <summary>
        /// Scenario: Test method for searches report export for the total searches per segment.
        /// Expectation: Result should not be null and response as expected.
        /// </summary>
        [TestMethod]
        public void SearchReportExportForTotalSearchesPerSegmentReportTest()
        {
            // Arrange
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
            SessionManager.UserId = TestUserData.UserId;
            MockSearchReportServiceProxy.Expect(x => x.SendSearchReport(null)).IgnoreArguments();

            // Act
            var actual = _target.SearchReportExport(SearchesPerSegmentReportRequest, SearchReportType.TotalSearchesPerSegment, false) as JsonResult;

            // Assert
            CheckResponse(actual);
        }

        /// <summary>
        /// Scenario: Test method to search report export.
        /// Expectation: Result should not be null and response as expected.
        /// </summary>
        [TestMethod]
        public void SearchReportExportTamperedRequestTest()
        {
            //Arrange
            MockSearchReportServiceProxy.Expect(x => x.GetExportSchedules(1, null, UserRole.LegalIntelligenceAdministrator)).IgnoreArguments();

            //Act
            var actual = _target.SearchReportExport(SearchReportExportTamperedRequest, SearchReportType.TotalSearches, false);

            //Assert
            Assert.IsNotNull(actual);
            var response = actual as JsonResult;
            var jsonToken = response.Parse();
            Assert.AreEqual(TextResources.InvalidRequestMessage, jsonToken.GetObject<string>("errorMessage"));
        }

        /// <summary>
        /// Scenario: Test method to save export report schedule.
        /// Expectation: Result should not be null and response as expected.
        /// </summary>
        [TestMethod]
        public void SaveReportExportScheduleTest()
        {
            // Arrange
            var hash = DataValidator.GetHash(SearchReportType.TotalSearches);
            SessionManager.UserId = TestUserData.UserId;
            ReportExportScheduleData<LI.Model.BusinessModel.Reports.Search.SearchReportRequest> scheduleRequest = null;
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
            MockSearchReportServiceProxy.Expect(x => x.SaveExportSchedule(null)).IgnoreArguments().Callback((ReportExportScheduleData<LI.Model.BusinessModel.Reports.Search.SearchReportRequest> request) =>
            {
                scheduleRequest = request;
                return true;
            }).Return(1);

            // Act
            var actual = _target.SaveReportExportSchedule(ReportExportScheduleDetails, false, hash) as JsonResult;

            // Assert
            Assert.IsNotNull(actual);
            var response = actual.Data as JsonResponse;
            Assert.IsNotNull(response.Data);
            Assert.AreEqual(3, scheduleRequest.ReportExportScheduleFiltersData.CompanyIds.Count);
            Assert.AreEqual(0, scheduleRequest.ReportExportScheduleFiltersData.AccountManagers.Count);
        }

        /// <summary>
        /// Scenario: Test method to save export report schedule.
        /// Expectation: Result should not be null and response as expected.
        /// </summary>
        [TestMethod]
        public void SaveReportExportScheduleForCompanyAdminTest()
        {
            // Arrange
            var hash = DataValidator.GetHash(SearchReportType.TotalSearches);
            SessionManager.UserId = TestUserData.UserId;
            SessionManager.CompanyId = 81;
            SessionManager.UserRoles = new List<string>(new[] { UserRole.CompanyAdministrator });
            ReportExportScheduleData<LI.Model.BusinessModel.Reports.Search.SearchReportRequest> scheduleRequest = null;
            MockSearchReportServiceProxy.Expect(x => x.SaveExportSchedule(null)).IgnoreArguments().Callback((ReportExportScheduleData<LI.Model.BusinessModel.Reports.Search.SearchReportRequest> request) =>
            {
                scheduleRequest = request;
                return true;
            }).Return(1);

            // Act
            var actual = _target.SaveReportExportSchedule(ReportExportScheduleDetails, false, hash) as JsonResult;

            // Assert
            Assert.IsNotNull(actual);
            var response = actual.Data as JsonResponse;
            Assert.IsNotNull(response.Data);
            Assert.AreEqual(1, scheduleRequest.ReportExportScheduleFiltersData.CompanyIds.Count);
            Assert.AreEqual(0, scheduleRequest.ReportExportScheduleFiltersData.AccountManagers.Count);
        }

        /// <summary>
        /// Scenario: Test method to save export report schedule.
        /// Expectation: Result should not be null and response as expected.
        /// </summary>
        [TestMethod]
        public void SaveReportExportScheduleForSalesAdminTest()
        {
            // Arrange
            var hash = DataValidator.GetHash(SearchReportType.TotalSearches);
            SessionManager.UserId = TestUserData.UserId;
            SessionManager.UserRoles = new List<string>(new[] { UserRole.SalesAdministrator });
            ReportExportScheduleData<LI.Model.BusinessModel.Reports.Search.SearchReportRequest> scheduleRequest = null;
            MockSearchReportServiceProxy.Expect(x => x.SaveExportSchedule(null)).IgnoreArguments().Callback((ReportExportScheduleData<LI.Model.BusinessModel.Reports.Search.SearchReportRequest> request) =>
            {
                scheduleRequest = request;
                return true;
            }).Return(1);

            // Act
            var actual = _target.SaveReportExportSchedule(ReportExportScheduleDetailsForSalesAdmin, true, hash) as JsonResult;

            // Assert
            Assert.IsNotNull(actual);
            var response = actual.Data as JsonResponse;
            Assert.IsNotNull(response.Data);
            Assert.AreEqual(3, scheduleRequest.ReportExportScheduleFiltersData.CompanyIds.Count);
            Assert.AreEqual(2, scheduleRequest.ReportExportScheduleFiltersData.AccountManagers.Count);
            Assert.IsNull(scheduleRequest.ReportExportScheduleFiltersData.SearchQuery);
        }

        /// <summary>
        /// Scenario: Test method to save export report schedule.
        /// Expectation: Result should not be null and response as expected.
        /// </summary>
        [TestMethod]
        public void SaveReportExportScheduleWithInvalidEmailTest()
        {
            //Arrange
            var hash = DataValidator.GetHash(SearchReportType.TotalSearches);

            // Act
            var actual = _target.SaveReportExportSchedule(ReportExportScheduleDetailsWithInvalidEmail, false, hash) as JsonResult;

            // Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(TextResources.SearchResultsEmailSearchResultsEmailIsValidation, actual.GetObject<string>("response"));
        }

        /// <summary>
        /// Scenario: Test method to save export report schedule.
        /// Expectation: Result should be null and response as expected.
        /// </summary>
        [TestMethod]
        public void SaveReportExportScheduleNullTest()
        {
            //Arrange
            var hash = DataValidator.GetHash(SearchReportType.TotalSearches);

            // Act
            var actual = _target.SaveReportExportSchedule(null, false, hash) as JsonResult;

            // Assert
            Assert.IsNotNull(actual);
            var response = actual.Data as JsonResponse;
            Assert.IsNull(response.Data);
        }

        /// <summary>
        /// Scenario: Test method to save export report schedule.
        /// Expectation: Result should not be null and response as expected.
        /// </summary>
        [TestMethod]
        public void SaveReportExportScheduleWithInvalidReportCodeTest()
        {
            //Arrange
            var hash = DataValidator.GetHash(SearchReportType.TotalSearches);

            // Act
            var actual = _target.SaveReportExportSchedule(ReportExportScheduleDetailsWithInvalidReportCode, false, hash) as JsonResult;

            // Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(TextResources.InvalidRequestMessage, actual.GetObject<string>("response"));
        }

        /// <summary>
        /// Scenario: Test method to save export report schedule.
        /// Expectation: Result should not be null and response as expected.
        /// </summary>
        [TestMethod]
        public void SaveReportExportScheduleWithTamperedRequestTest()
        {
            //Arrange
            var hash = DataValidator.GetHash(SearchReportType.TotalSearches);

            // Act
            var actual = _target.SaveReportExportSchedule(ReportExportScheduleDetailsWithTamperedRequest, false, hash) as JsonResult;

            // Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(TextResources.InvalidRequestMessage, actual.GetObject<string>("response"));
        }

        /// <summary>
        /// Scenario: Test method to get export schedule details.
        /// Expectation: Result should not be null and response as expected.
        /// </summary>
        [TestMethod]
        public void GetExportSchedulesTest()
        {
            //Arrange
            var hash = DataValidator.GetHash(SearchReportType.TotalSearches);
            SessionManager.UserId = 1;
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
            MockSearchReportServiceProxy.Expect(x => x.GetExportSchedules(1, null, UserRole.LegalIntelligenceAdministrator)).IgnoreArguments().Return(ReportExportScheduleData);

            //Act
            var actual = _target.GetExportSchedules(SearchReportType.TotalSearches, hash, false, DataValidator.GetHash(false.ToString()));

            //Assert
            Assert.IsNotNull(actual);
            var data = actual.Data as JsonResponse;
            Assert.IsNotNull(data.Data);
            var response = data.Data as ICollection<ReportExportScheduleData<SearchReportResponse>>;
            Assert.IsNotNull(response);
            Assert.AreEqual("Schedule-1", response.ElementAt(0).Name);
        }

        /// <summary>
        /// Scenario: Test method to get export schedule details.
        /// Expectation: Result should not be null and response as expected.
        /// </summary>
        [TestMethod]
        public void GetExportSchedulesNullDataTest()
        {
            //Arrange
            var hash = DataValidator.GetHash(SearchReportType.TotalSearches);
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
            MockSearchReportServiceProxy.Expect(x => x.GetExportSchedules(1, null, UserRole.LegalIntelligenceAdministrator)).IgnoreArguments();

            //Act
            var actual = _target.GetExportSchedules(SearchReportType.TotalSearches, hash, false, DataValidator.GetHash(false.ToString()));

            //Assert
            Assert.IsNotNull(actual);
            var data = actual.Data as JsonResponse;
            Assert.IsNull(data.Data);
        }

        /// <summary>
        /// Scenario: Test method to get export schedule details.
        /// Expectation: Result should not be null and response as expected.
        /// </summary>
        [TestMethod]
        public void GetExportSchedulesTamperedRequestTest()
        {
            //Arrange
            var hash = DataValidator.GetHash(SearchReportType.TotalSearches);
            MockSearchReportServiceProxy.Expect(x => x.GetExportSchedules(1, null, UserRole.LegalIntelligenceAdministrator)).IgnoreArguments();

            //Act
            var actual = _target.GetExportSchedules(SearchReportType.UniqueUsers, hash, false, DataValidator.GetHash(false.ToString()));

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(TextResources.InvalidRequestMessage, actual.GetObject<string>("response"));
        }

        /// <summary>
        /// Scenario: Test method to get export schedules details with null request.
        /// Expectation: Result should be null and response as expected.
        /// </summary>
        [TestMethod]
        public void GetExportSchedulesNullTest()
        {
            //Act
            var actual = _target.GetExportSchedules(null, null, false, DataValidator.GetHash(false.ToString()));

            //Assert
            Assert.IsNotNull(actual);
        }

        #endregion

        #region TestData

        /// <summary>
        /// Gets the get customer segments.
        /// </summary>
        /// <value>
        /// The get customer segments.
        /// </value>
        private static ICollection<CustomerSegment> CustomerSegments => new List<CustomerSegment>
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
        /// Gets the search report data.
        /// </summary>
        /// <value>
        /// The search report data.
        /// </value>
        private static SearchReportData SearchReportData
        {
            get
            {
                var searchReportData = new SearchReportData();
                searchReportData.Applications.AddRange(ApplicationData);
                searchReportData.SubSiteInformation.AddRange(SubSiteInformation);
                searchReportData.ChartData.AddRange(ChartData);
                searchReportData.CustomerSegmentItems.AddRange(CustomerSegments);
                searchReportData.CustomerSegmentUnitItems.AddRange(CustomerSegmentUnits);
                return searchReportData;
            }
        }

        /// <summary>
        /// Gets the chart data.
        /// </summary>
        /// <value>
        /// The chart data.
        /// </value>
        private static ICollection<ChartData> ChartData => new List<ChartData> { new ChartData { Name = "2015-5", Count = 10 }, new ChartData { Name = "2015-6", Count = 10 }, new ChartData { Name = "2016-7", Count = 10 }, new ChartData { Name = "2016-8", Count = 10 } };

        /// <summary>
        /// Gets the application data.
        /// </summary>
        /// <value>
        /// The application data.
        /// </value>
        private static ICollection<LI.Model.BusinessModel.Reports.Application> ApplicationData => new List<LI.Model.BusinessModel.Reports.Application>
        {
            new LI.Model.BusinessModel.Reports.Application {Id = 1, ApplicationName = "Ipad"},
            new LI.Model.BusinessModel.Reports.Application {Id = 2, ApplicationName = "Web"},
            new LI.Model.BusinessModel.Reports.Application {Id = 3, ApplicationName = "All applications"}
        };

        /// <summary>
        /// Gets the sub site information.
        /// </summary>
        /// <value>
        /// The sub site information.
        /// </value>
        private static ICollection<SubSiteInformation> SubSiteInformation => new List<SubSiteInformation>
        {
            new SubSiteInformation {Id = 1, Name = "site1"},
            new SubSiteInformation {Id = 2, Name = "site2"},
            new SubSiteInformation {Id = 3, Name = "site3"}
        };

        /// <summary>
        /// Checks the get function list response.
        /// </summary>
        /// <param name="actual">The actual.</param>
        private static void CheckResponse(JsonResult actual)
        {
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            var jsonToken = actual.Parse();
            Assert.AreEqual(true, jsonToken.GetObject<bool>("success"));
        }

        /// <summary>
        /// Gets the search month report request.
        /// </summary>
        /// <value>
        /// The search month report request.
        /// </value>
        private static SearchReportRequest SearchMonthReportRequest => new SearchReportRequest
        {
            ApplicationId = 1,
            StartDate = new DateTime(2020, 03, 23, 0, 0, 0, DateTimeKind.Unspecified),
            EndDate = new DateTime(2020, 04, 24, 0, 0, 0, DateTimeKind.Unspecified),
            ReportPeriod = ReportPeriod.Month,
            SalesReportPageHashCode = DataValidator.GetHash("False")
        };

        /// <summary>
        /// Gets the search quarter report request.
        /// </summary>
        /// <value>
        /// The search quarter report request.
        /// </value>
        private static SearchReportRequest SearchQuarterReportRequest => new SearchReportRequest
        {
            ApplicationId = 1,
            StartDate = new DateTime(2020, 03, 23, 0, 0, 0, DateTimeKind.Unspecified),
            EndDate = new DateTime(2020, 04, 24, 0, 0, 0, DateTimeKind.Unspecified),
            ReportPeriod = ReportPeriod.Quarter,
            SalesReportPageHashCode = DataValidator.GetHash("True")
        };

        /// <summary>
        /// Gets the search week report request.
        /// </summary>
        /// <value>
        /// The search week report request.
        /// </value>
        private static SearchReportRequest SearchWeekReportRequest => new SearchReportRequest
        {
            ApplicationId = 1,
            StartDate = new DateTime(2020, 03, 23, 0, 0, 0, DateTimeKind.Unspecified),
            EndDate = new DateTime(2020, 04, 24, 0, 0, 0, DateTimeKind.Unspecified),
            ReportPeriod = ReportPeriod.Week,
            SalesReportPageHashCode = DataValidator.GetHash("False")
        };

        /// <summary>
        /// Gets the search week report request.
        /// </summary>
        /// <value>
        /// The search week report request.
        /// </value>
        private static SearchReportRequest SearchWeekReportRequestForSalesReport => new SearchReportRequest
        {
            ApplicationId = 1,
            StartDate = new DateTime(2020, 03, 23, 0, 0, 0, DateTimeKind.Unspecified),
            EndDate = new DateTime(2020, 04, 24, 0, 0, 0, DateTimeKind.Unspecified),
            ReportPeriod = ReportPeriod.Week,
            SearchQuery = "SearchText_Search:*corona*",
            SalesReportPageHashCode = DataValidator.GetHash("True")
        };

        /// <summary>
        /// Gets the search report request with invalid date.
        /// </summary>
        /// <value>
        /// The search report request with invalid date.
        /// </value>
        private static SearchReportRequest SearchReportRequestWithInvalidDate => new SearchReportRequest
        {
            ApplicationId = 1,
            StartDate = DateTime.Now.Date,
            EndDate = DateTime.Now.AddYears(12),
            ReportPeriod = ReportPeriod.Month,
            SubSiteId = null,
            SalesReportPageHashCode = DataValidator.GetHash("False")
        };

        /// <summary>
        /// Gets the frequent search report request with invalid date.
        /// </summary>
        /// <value>
        /// The frequent search report request with invalid date.
        /// </value>
        private static SearchReportRequest FrequentSearchReportRequestWithInvalidDate => new SearchReportRequest
        {
            StartDate = DateTime.Now.Date,
            EndDate = DateTime.Now.AddYears(12),
            DisplayLimit = 20,
            SubSiteId = null
        };

        /// <summary>
        /// Gets the frequent search report data for company.
        /// </summary>
        /// <value>
        /// The frequent search report data for company.
        /// </value>
        private static SearchReportData FrequentSearchReportDataForCompany
        {
            get
            {
                var searchReportData = new SearchReportData();
                searchReportData.ChartData.AddRange(FrequentSearchChartDataForCompany);
                return searchReportData;
            }
        }

        /// <summary>
        /// Gets the frequent search chart data for company.
        /// </summary>
        /// <value>
        /// The frequent search chart data for company.
        /// </value>
        private static List<ChartData> FrequentSearchChartDataForCompany => new List<ChartData>
        {
            new ChartData { Name = " artikel", Count= 1 },
            new ChartData { Name= " boek 1", Count= 1 },
            new ChartData { Name= " bw 6=162", Count= 1 },
            new ChartData { Name= " lokale bekendmakingen - oldebroek - 11-7-2019", Count= 1 },
            new ChartData { Name= " sf alert 14 oct", Count= 1 },
            new ChartData { Name= " software rechten", Count= 2 },
            new ChartData { Name= " test entry for", Count= 1 },
            new ChartData { Name= "\"recht auto\"", Count= 1 },
            new ChartData { Name= "\"recht\"rech\"", Count= 1 },
            new ChartData { Name= "\"recht\"rech\" gdgd", Count= 1 },
            new ChartData { Name= "\"recht\"rech\"gdgd", Count= 1 },
            new ChartData { Name = "<script>alert(1);</script>", Count= 1 },
            new ChartData { Name= "'", Count= 1 },
            new ChartData { Name= "*", Count= 2718 },
            new ChartData { Name= "*=*", Count= 7 },
            new ChartData { Name= "*sasafsaf", Count= 2 },
            new ChartData { Name= "+", Count= 1 },
            new ChartData { Name= "+(aa*)", Count= 8 },
            new ChartData { Name= "+(recht) -(auto)", Count= 1 },
            new ChartData { Name= "+(recht) -(van)", Count= 5 }
        };

        /// <summary>
        /// Gets the frequent search report request.
        /// </summary>
        /// <value>
        /// The frequent search report request.
        /// </value>
        private static SearchReportRequest FrequentSearchReportRequest => new SearchReportRequest
        {
            StartDate = new DateTime(2019, 03, 23, 0, 0, 0, DateTimeKind.Unspecified),
            EndDate = new DateTime(2020, 03, 20, 0, 0, 0, DateTimeKind.Unspecified),
            SearchQuery = "SearchText_Search:*aw*",
            DisplayLimit = 20
        };

        /// <summary>
        /// Gets the frequent search report request for maximum days for report export.
        /// </summary>
        /// <value>
        /// The frequent search report request for maximum days for report export.
        /// </value>
        private static SearchReportRequest FrequentSearchReportRequestForMaxDaysForReportExport => new SearchReportRequest
        {
            StartDate = new DateTime(2019, 03, 23, 0, 0, 0, DateTimeKind.Unspecified),
            EndDate = new DateTime(2020, 04, 24, 0, 0, 0, DateTimeKind.Unspecified),
            SearchQuery = "SearchText_Search:*aw*",
            DisplayLimit = 20
        };

        /// <summary>
        /// Gets the frequent search report data.
        /// </summary>
        /// <value>
        /// The frequent search report data.
        /// </value>
        private static SearchReportData FrequentSearchReportData
        {
            get
            {
                var searchReportData = new SearchReportData();
                searchReportData.SearchData.AddRange(FrequentSearchChartData);
                return searchReportData;
            }
        }

        /// <summary>
        /// Gets the frequent search chart data.
        /// </summary>
        /// <value>
        /// The frequent search chart data.
        /// </value>
        private static List<SearchData> FrequentSearchChartData => new List<SearchData>
        {
            new SearchData { SearchText = "aaaw", Count= 1 },
            new SearchData { SearchText = "administratieve rechten awb", Count= 1 },
            new SearchData { SearchText = "aw", Count= 62 },
            new SearchData { SearchText = "aw art. 2", Count= 1 },
            new SearchData { SearchText = "aw dn", Count= 1 },
            new SearchData { SearchText = "aw dn activiteitenbesluit", Count= 1 },
            new SearchData { SearchText = "aw recht", Count= 1 },
            new SearchData { SearchText = "awbz", Count= 1 },
            new SearchData { SearchText = "begrip dwangbevel awb", Count= 1 },
            new SearchData { SearchText = "health law - pressure= 1 ", Count= 1 },
            new SearchData { SearchText = "health law - pressure= 1 - 2017- [9789012400237]", Count= 2 },
            new SearchData { SearchText = "law", Count= 19 },
            new SearchData { SearchText = "llt nt vrijwillige premiebetaling aow/aww", Count= 1 },
            new SearchData { SearchText = "navigator law", Count= 2 },
            new SearchData { SearchText = "pg aw", Count= 3 }
        };

        /// <summary>
        /// Gets the frequent search report request with search query.
        /// </summary>
        /// <returns>
        /// The frequent search report request with search query.
        /// </returns>
        private static SearchReportRequest GetFrequentSearchReportRequestWithSearchQuery
        {
            get
            {
                var searchReportRequest = new SearchReportRequest
                {
                    StartDate = new DateTime(2019, 04, 25, 0, 0, 0, DateTimeKind.Unspecified),
                    EndDate = new DateTime(2020, 04, 24, 0, 0, 0, DateTimeKind.Unspecified),
                    DisplayLimit = 20,
                    SearchQuery = "SearchText_Search:*onrecht*"
                };
                searchReportRequest.CompanyIds.AddRange(new List<int> { 1, 2, 3 });
                return searchReportRequest;
            }
        }

        /// <summary>
        /// Gets the frequent search report data with search query.
        /// </summary>
        /// <value>
        /// The frequent search report data with search query.
        /// </value>
        private static SearchReportData FrequentSearchReportDataWithSearchQuery
        {
            get
            {
                var searchReportData = new SearchReportData();
                searchReportData.SearchData.AddRange(FrequentSearchChartDataWithSearchQuery);
                return searchReportData;
            }
        }

        /// <summary>
        /// Gets the frequent search chart data with search query.
        /// </summary>
        /// <value>
        /// The frequent search chart data with search query.
        /// </value>
        private static List<SearchData> FrequentSearchChartDataWithSearchQuery => new List<SearchData>
        {
            new SearchData { SearchText = "Onrechtmatige daad", Count = 25 },
            new SearchData { SearchText = "onrechtmatige daad", Count = 9 },
            new SearchData { SearchText = "Actie uit onrechtmatige daad", Count = 3 },
            new SearchData { SearchText = "onrechtm", Count = 3 },
            new SearchData { SearchText = "Onrechtmatige daad - druk= 8 - 2019", Count = 2 },
            new SearchData { SearchText = "Onrechtmatige daad van gemeente-arrest", Count = 1 },
            new SearchData { SearchText = "Wet conflictenrecht onrechtmatige daad", Count = 1 },
            new SearchData { SearchText = "onrechtmatigheid", Count = 1 }
        };

        /// <summary>
        /// Gets the searches per segment report request with invalid date.
        /// </summary>
        /// <value>
        /// The searches per segment report request with invalid date.
        /// </value>
        private static SearchReportRequest SearchesPerSegmentReportRequestWithInvalidDate => new SearchReportRequest
        {
            ApplicationId = 1,
            StartDate = DateTime.Now.Date,
            EndDate = DateTime.Now.AddYears(12)
        };

        /// <summary>
        /// Gets the searches per segment report request.
        /// </summary>
        /// <value>
        /// The searches per segment report request.
        /// </value>
        private static SearchReportRequest SearchesPerSegmentReportRequest => new SearchReportRequest
        {
            ApplicationId = 1,
            StartDate = new DateTime(2020, 03, 23, 0, 0, 0, DateTimeKind.Unspecified),
            EndDate = new DateTime(2020, 04, 24, 0, 0, 0, DateTimeKind.Unspecified),
            SalesReportPageHashCode = DataValidator.GetHash("False")
        };

        /// <summary>
        /// Gets the searches per segment data.
        /// </summary>
        /// <value>
        /// The searches per segment data.
        /// </value>
        private static ICollection<SegmentChartData> SearchesPerSegmentData => new List<SegmentChartData>
        {
            new SegmentChartData {Count = 0, Key = "0.0", Name = "CustomerSegmentUnit", ParentKey = ""},
            new SegmentChartData {Count = 6, Key = "leg", Name = "Legal", ParentKey = "0.0"},
            new SegmentChartData {Count = 6, Key = "reprorights", Name = "Reprorights", ParentKey = "leg"}
        };

        /// <summary>
        /// Gets the customer segment units.
        /// </summary>
        /// <value>
        /// The customer segment units.
        /// </value>
        private static ICollection<CustomerSegmentUnit> CustomerSegmentUnits => new List<CustomerSegmentUnit>
        {
            new CustomerSegmentUnit {  Id = 1,  Name = "Legal" },
            new CustomerSegmentUnit {  Id = 1,  Name = "Tax" },
            new CustomerSegmentUnit {  Id = 1,  Name = "Public" },
            new CustomerSegmentUnit {  Id = 1,  Name = "Other" }
        };

        /// <summary>
        /// Gets the account managers.
        /// </summary>
        /// <value>
        /// The account managers.
        /// </value>
        private static ICollection<string> AccountManagers => new List<string> { "Mr. john Manager", "Mr. smit" };

        /// <summary>
        /// Gets the search report request for email domains.
        /// </summary>
        /// <returns></returns>
        private static SearchReportRequest GetSearchReportRequestForEmailDomains
        {
            get
            {
                var searchReportRequest = new SearchReportRequest
                {
                    StartDate = new DateTime(2019, 04, 02, 0, 0, 0, DateTimeKind.Unspecified),
                    EndDate = new DateTime(2020, 03, 23, 0, 0, 0, DateTimeKind.Unspecified),
                    DisplayLimit = 20,
                    SalesReportPageHashCode = DataValidator.GetHash("False")
                };
                searchReportRequest.EmailDomains.AddRange(new List<string> { "@li.com", "@a.c", "@gmailx.com", "gmailx.com" });
                return searchReportRequest;
            }
        }

        /// <summary>
        /// Gets the report export schedule details.
        /// </summary>
        /// <value>
        /// The report export schedule details.
        /// </value>
        private static Web.Areas.Administrator.Models.Report.ReportExportScheduleData<SearchReportRequest> ReportExportScheduleDetails
        {
            get
            {
                var searchReportRequest = new SearchReportRequest
                {
                    SearchQuery = "SearchText_Search:\"pandemie nederland\"",
                    SubSiteId = 1,
                    ReportPeriod = ReportPeriod.Week,
                    ReportOption = SearchReportGroup.CurrentPeriod,
                    ApplicationId = 1,
                    ReportType = SearchReportType.TotalSearches,
                    SalesReportPageHashCode = DataValidator.GetHash("False")
                };
                searchReportRequest.CompanyIds.AddRange(new List<int> { 1, 2, 3 });
                var reportExportScheduleDetails = new Web.Areas.Administrator.Models.Report.ReportExportScheduleData<SearchReportRequest>
                {
                    Email = "TestUser@gmail.comx",
                    Name = "Schedule-1",
                    ReportCode = SearchReportType.TotalSearches,
                    ScheduleType = "W",
                    ReportExportScheduleFiltersData = searchReportRequest
                };
                return reportExportScheduleDetails;
            }
        }

        /// <summary>
        /// Gets the report export schedule details.
        /// </summary>
        /// <value>
        /// The report export schedule details.
        /// </value>
        private static Web.Areas.Administrator.Models.Report.ReportExportScheduleData<SearchReportRequest> ReportExportScheduleDetailsForSalesAdmin
        {
            get
            {
                var searchReportRequest = new SearchReportRequest
                {
                    SearchQuery = "SearchText_Search:\"pandemie nederland\"",
                    SubSiteId = 1,
                    ReportPeriod = ReportPeriod.Week,
                    ReportOption = SearchReportGroup.CurrentPeriod,
                    ApplicationId = 1,
                    ReportType = SearchReportType.TotalSearches,
                    SalesReportPageHashCode = DataValidator.GetHash("True")
                };
                searchReportRequest.AccountManagers.AddRange(AccountManagers);
                searchReportRequest.CompanyIds.AddRange(new List<int> { 1, 2, 3 });
                var reportExportScheduleDetails = new Web.Areas.Administrator.Models.Report.ReportExportScheduleData<SearchReportRequest>
                {
                    Email = "TestUser@gmail.comx",
                    Name = "Schedule-1",
                    ReportCode = SearchReportType.TotalSearches,
                    ScheduleType = "W",
                    ReportExportScheduleFiltersData = searchReportRequest
                };
                return reportExportScheduleDetails;
            }
        }

        /// <summary>
        /// Gets the report export schedule details with invalid email.
        /// </summary>
        /// <value>
        /// The report export schedule details with invalid email.
        /// </value>
        private static Web.Areas.Administrator.Models.Report.ReportExportScheduleData<SearchReportRequest> ReportExportScheduleDetailsWithInvalidEmail
        {
            get
            {
                var searchReportRequest = new SearchReportRequest
                {
                    SearchQuery = "SearchText_Search:\"pandemie nederland\"",
                    SubSiteId = 1,
                    ReportPeriod = ReportPeriod.Week,
                    ReportOption = SearchReportGroup.CurrentPeriod,
                    ApplicationId = 1,
                    ReportType = SearchReportType.TotalSearches,
                    SalesReportPageHashCode = DataValidator.GetHash("False")
                };
                searchReportRequest.CompanyIds.AddRange(new List<int> { 1, 2, 3 });
                var reportExportScheduleDetails = new Web.Areas.Administrator.Models.Report.ReportExportScheduleData<SearchReportRequest>
                {
                    Email = "TestUser@gmail.comx;Test @gmail.com",
                    Name = "Schedule-1",
                    ReportCode = SearchReportType.TotalSearches,
                    ScheduleType = "W",
                    ReportExportScheduleFiltersData = searchReportRequest
                };
                return reportExportScheduleDetails;
            }
        }

        /// <summary>
        /// Gets the search report request with customer segment.
        /// </summary>
        /// <value>
        /// The search report request with customer segment.
        /// </value>
        private static SearchReportRequest SearchReportRequestWithCustomerSegment
        {
            get
            {
                var searchReportRequest = new SearchReportRequest
                {
                    StartDate = new DateTime(2019, 04, 25, 0, 0, 0, DateTimeKind.Unspecified),
                    EndDate = new DateTime(2020, 04, 24, 0, 0, 0, DateTimeKind.Unspecified),
                    DisplayLimit = 20,
                    SearchQuery = "SearchText_Search:*onrecht*"
                };
                searchReportRequest.CompanyIds.AddRange(new List<int> { 1, 2, 3 });
                searchReportRequest.CustomerSegmentNames.AddRange(new List<string> { "Legal" });
                return searchReportRequest;
            }
        }

        /// <summary>
        /// Gets the report export schedule data.
        /// </summary>
        /// <value>
        /// The report export schedule data.
        /// </value>
        private static ICollection<ReportExportScheduleData<SearchReportResponse>> ReportExportScheduleData
        {
            get
            {
                var searchReportRequest = new SearchReportResponse
                {
                    SearchQuery = "SearchText_Search:\"pandemie nederland\"",
                    ReportPeriod = ReportPeriod.Week,
                    ReportOption = SearchReportGroup.CurrentPeriod
                };
                var reportExportScheduleData = new List<ReportExportScheduleData<SearchReportResponse>>();
                var data = new ReportExportScheduleData<SearchReportResponse>
                {
                    Email = "TestUser@gmail.comx",
                    Name = "Schedule-1",
                    ReportCode = "search-report",
                    ScheduleType = "W",
                    ReportExportScheduleFiltersData = searchReportRequest
                };
                reportExportScheduleData.Add(data);
                return reportExportScheduleData;
            }
        }

        /// <summary>
        /// Gets the report export schedule details with invalid report code.
        /// </summary>
        /// <value>
        /// The report export schedule details with invalid report code.
        /// </value>
        private static Web.Areas.Administrator.Models.Report.ReportExportScheduleData<SearchReportRequest> ReportExportScheduleDetailsWithInvalidReportCode
        {
            get
            {
                var searchReportRequest = new SearchReportRequest
                {
                    SearchQuery = "SearchText_Search:\"pandemie nederland\"",
                    SubSiteId = 1,
                    ReportPeriod = ReportPeriod.Week,
                    ReportOption = SearchReportGroup.CurrentPeriod,
                    ApplicationId = 1
                };
                searchReportRequest.CompanyIds.AddRange(new List<int> { 1, 2, 3 });
                var reportExportScheduleDetails = new Web.Areas.Administrator.Models.Report.ReportExportScheduleData<SearchReportRequest>
                {
                    Email = "TestUser@gmail.comx;Test @gmail.com",
                    Name = "Schedule-1",
                    ReportCode = SearchReportType.UniqueUsers,
                    ScheduleType = "W",
                    ReportExportScheduleFiltersData = searchReportRequest
                };
                return reportExportScheduleDetails;
            }
        }

        /// <summary>
        /// Gets the report export schedule details with tampered request.
        /// </summary>
        /// <value>
        /// The report export schedule details with tampered request.
        /// </value>
        private static Web.Areas.Administrator.Models.Report.ReportExportScheduleData<SearchReportRequest> ReportExportScheduleDetailsWithTamperedRequest
        {
            get
            {
                var searchReportRequest = new SearchReportRequest
                {
                    SearchQuery = "SearchText_Search:\"pandemie nederland\"",
                    SubSiteId = 1,
                    ReportPeriod = ReportPeriod.Week,
                    ReportOption = SearchReportGroup.CurrentPeriod,
                    ApplicationId = 1,
                    SalesReportPageHashCode = DataValidator.GetHash("True")
                };
                searchReportRequest.CompanyIds.AddRange(new List<int> { 1, 2, 3 });
                var reportExportScheduleDetails = new Web.Areas.Administrator.Models.Report.ReportExportScheduleData<SearchReportRequest>
                {
                    Email = "TestUser@gmail.comx;Test @gmail.com",
                    Name = "Schedule-1",
                    ReportCode = SearchReportType.UniqueUsers,
                    ScheduleType = "W",
                    ReportExportScheduleFiltersData = searchReportRequest
                };
                return reportExportScheduleDetails;
            }
        }

        /// <summary>
        /// Gets the search report export tampered request.
        /// </summary>
        /// <value>
        /// The search report export tampered request.
        /// </value>
        private static SearchReportRequest SearchReportExportTamperedRequest => new SearchReportRequest
        {
            ApplicationId = 1,
            StartDate = new DateTime(2020, 03, 23, 0, 0, 0, DateTimeKind.Unspecified),
            EndDate = new DateTime(2020, 04, 24, 0, 0, 0, DateTimeKind.Unspecified),
            SalesReportPageHashCode = DataValidator.GetHash("True")
        };

        #endregion
    }
}
