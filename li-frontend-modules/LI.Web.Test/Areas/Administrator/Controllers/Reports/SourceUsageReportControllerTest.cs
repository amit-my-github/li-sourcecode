using LI.Core.Common.Constants;
using LI.Core.Common.Constants.Report;
using LI.Core.Extensions;
using LI.Core.Security;
using LI.Model.BusinessModel.Company;
using LI.Model.BusinessModel.Reports;
using LI.Model.BusinessModel.SubSite;
using LI.Web.Areas.Administrator.Controllers.Reports;
using LI.Web.Areas.Administrator.ViewModel.Reports;
using LI.Web.Core.General;
using LI.Web.Core.Resources;
using LI.Web.Infrastructure.Extensions;
using LI.Web.Model;
using LI.Web.Test.Common;
using LI.Web.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Rhino.Mocks;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;
using Application = LI.Model.BusinessModel.Reports.Application;
using CustomerSegment = LI.Model.BusinessModel.Reports.CustomerSegment;
using SourceUsageReportData = LI.Model.BusinessModel.Reports.SourceUsage.SourceUsageReportData;
using SourceUsageReportRequest = LI.Web.Areas.Administrator.Models.Report.SourceUsageReportRequest;
using SourceUsageReportResponse = LI.Web.Areas.Administrator.Models.Report.SourceUsageReportResponse;

namespace LI.Web.Test.Areas.Administrator.Controllers.Reports
{
    /// <summary>
    /// Source usage report controller test class
    /// </summary>
    [TestClass]
    public class SourceUsageReportControllerTest : TestBase
    {

        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private SourceUsageReportController _target;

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
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _target = new SourceUsageReportController
            {
                DefaultCriteriaProviderService = MockDefaultCriteriaProviderServiceProxy,
                PublisherAndPublicationListProviderServiceProxy = MockPublisherAndPublicationListProviderServiceProxy,
                SourceUsageReportServiceProxy = MockSourceUsageReportServiceProxy,
                LogManager = MockLoggingManager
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

        #region Test Methods

        /// <summary>
        /// Scenario: Test Index action when default filters data not exist.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void IndexWithoutFilterDataTest()
        {
            //Arrange
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
            MockDefaultCriteriaProviderServiceProxy.Expect(x => x.GetSourceUsageReportGeneralFilters(null, false)).Return(null);

            //Act
            var actual = _target.Index(false) as ViewResult;

            //Assert
            Assert.IsNotNull(actual);
            var actualViewModel = actual.Model as SourceUsageReportViewModel;
            Assert.IsNotNull(actualViewModel);
            Assert.IsFalse(actualViewModel.Applications.HasItem());
            Assert.IsFalse(actualViewModel.SubSites.HasItem());
            Assert.IsFalse(actualViewModel.Companies.HasItem());
            Assert.IsFalse(actualViewModel.Publishers.HasItem());
            Assert.IsFalse(actualViewModel.CustomerSegments.HasItem());
            Assert.AreEqual(new DateTime(DateTime.Now.Year, 1, 1, 0, 0, 0, DateTimeKind.Unspecified).ToString(DateFormat.InputDateFormat, CultureInfo.InvariantCulture), actualViewModel.StartDate);
            Assert.AreEqual(DateTime.Now.ToString(DateFormat.InputDateFormat, CultureInfo.InvariantCulture), actualViewModel.EndDate);
        }

        /// <summary>
        /// Scenario: Test Index action.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void IndexTest()
        {
            //Arrange
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
            MockDefaultCriteriaProviderServiceProxy.Expect(x => x.GetSourceUsageReportGeneralFilters(null, false)).Return(GetSourceUsageReportData());

            //Act
            var actual = _target.Index(false) as ViewResult;

            //Assert
            Assert.IsNotNull(actual);
            var actualViewModel = actual.Model as SourceUsageReportViewModel;
            Assert.IsNotNull(actualViewModel);
            Assert.IsTrue(actualViewModel.Applications.HasItem());
            Assert.IsTrue(actualViewModel.SubSites.HasItem());
            Assert.IsTrue(actualViewModel.Companies.HasItem());
            Assert.IsTrue(actualViewModel.Publishers.HasItem());
            Assert.IsTrue(actualViewModel.CustomerSegments.HasItem());
            Assert.IsTrue(actualViewModel.ReportPeriods.HasItem());
            Assert.AreEqual(4, actualViewModel.ReportPeriods.Count);
            Assert.AreEqual(new DateTime(DateTime.Now.Year, 1, 1, 0, 0, 0, DateTimeKind.Unspecified).ToString(DateFormat.InputDateFormat, CultureInfo.InvariantCulture), actualViewModel.StartDate);
            Assert.AreEqual(DateTime.Now.ToString(DateFormat.InputDateFormat, CultureInfo.InvariantCulture), actualViewModel.EndDate);
        }

        /// <summary>
        /// Scenario: Test Index action.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void IndexSalesReportTest()
        {
            //Arrange
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
            var context = MockRepository.GenerateStub<HttpContextBase>();
            var mockRequest = MockRepository.GenerateStub<HttpRequestBase>();
            mockRequest.Stub(x => x.Url).Return(new Uri("https://localhost/liweb/reports/salesreport/sourceusage"));
            context.Stub(x => x.Request).Return(mockRequest);
            _target.ControllerContext = new ControllerContext(context, new RouteData(), _target);

            //Act
            var actual = _target.Index(false) as RedirectResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Url);
            Assert.IsTrue(actual.Url.Contains("~/usermenu/logoff/?logoff=F"));
        }

        /// <summary>
        /// Scenario: Test GetPublishers action method to get publishers when user clear the selection which was setup at initial.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void GetPublishersTest()
        {
            //Arrange
            var companies = new List<int> { 1, 2 };
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
            MockPublisherAndPublicationListProviderServiceProxy.Expect(x => x.GetPublishersOfCompanies(companies)).Return(Publishers);

            //Act
            var actual = _target.GetPublishers(companies);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            var publishers = actual.Data as List<string>;
            Assert.IsTrue(publishers.HasItem());
        }

        /// <summary>
        /// Scenario: Test GetPublications action method to get publication without any publisher.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void GetPublicationsTestWithoutPublisherTest()
        {

            //Act
            var actual = _target.GetPublications(null, null, false);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            Assert.IsFalse(Convert.ToBoolean(actual.Data, CultureInfo.InvariantCulture));
        }

        /// <summary>
        /// Scenario: Test GetPublications action method to get publication.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void GetPublicationsTest()
        {
            //Arrange
            var companyIds = new List<int> { 1, 2 };
            var publishers = new List<string> { "Kluwer", "Diversion" };
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
            MockPublisherAndPublicationListProviderServiceProxy.Expect(x => x.GetPublicationTitlesOfPublishers(null)).IgnoreArguments().Return(Publications);

            //Act
            var actual = _target.GetPublications(companyIds, publishers, false);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            var publicationTitles = actual.Data as IEnumerable<AutoCompleteSuggestion>;
            Assert.IsNotNull(publicationTitles);
            Assert.AreEqual(5, publicationTitles.Count());
        }

        /// <summary>
        /// Scenario: Test GetPublications action method to get publication.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void GetPublicationsForSalesReportTest()
        {
            //Arrange
            var companyIds = new List<int> { 1, 2 };
            var publishers = new List<string> { "Kluwer", "Wolter Kluwer" };
            SessionManager.UserRoles = new List<string>(new[] { UserRole.SalesAdministrator });
            MockPublisherAndPublicationListProviderServiceProxy.Expect(x => x.GetPublicationTitlesOfPublishers(null)).IgnoreArguments().Return(Publications);

            //Act
            var actual = _target.GetPublications(companyIds, publishers, true);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            var publicationTitles = actual.Data as IEnumerable<AutoCompleteSuggestion>;
            Assert.IsNotNull(publicationTitles);
            Assert.AreEqual(5, publicationTitles.Count());
        }

        /// <summary>
        /// Scenario: Test GetReportData action method to get data with null request.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void GetReportDataWithNullRequestTest()
        {
            //Act
            var actual = _target.GetReportData(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(false, actual.GetObject<bool>("Success"));
            Assert.IsTrue(actual.GetObject<string>("Message").IndexOf(TextResources.AdminReportNotFoundMessage, StringComparison.Ordinal) > -1);
        }

        /// <summary>
        /// Scenario: Test GetReportData action method to get data with invalid start date in request.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void GetReportDataWithInvalidStartDateTest()
        {
            //Arrange
            var request = SourceUsageReportRequest();
            request.StartDate = DateTime.MinValue;

            //Act
            var actual = _target.GetReportData(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(false, actual.GetObject<bool>("Success"));
            Assert.IsTrue(actual.GetObject<string>("Message").IndexOf(TextResources.IncorrectDateErrorMessage, StringComparison.Ordinal) > -1);
        }

        /// <summary>
        /// Scenario: Test GetReportData action method to get data with future date.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void GetReportDataWithFutureDateTest()
        {
            //Arrange
            var request = SourceUsageReportRequest();
            request.EndDate = DateTime.Today.AddDays(1);

            //Act
            var actual = _target.GetReportData(request);

            //Assert
            AssertValidationResponse(actual, "Date must be less than current date");
        }

        /// <summary>
        /// Scenario: Test GetReportData action method to get data with start date earlier than end date.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void GetReportDataWithStartDateEarlierThanEndDateTest()
        {
            //Arrange
            var request = SourceUsageReportRequest();
            request.EndDate = request.EndDate.AddMonths(-2);
            request.StartDate = request.EndDate.AddDays(1);

            //Act
            var actual = _target.GetReportData(request);

            //Assert
            AssertValidationResponse(actual, "Start date must be equal to or earlier than the end date.");
        }

        /// <summary>
        /// Scenario: Test GetReportData action method to get data when date range exceeded the max limit.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void GetReportDataWhenDateRangeExceededMaxLimitTest()
        {
            //Arrange
            var request = SourceUsageReportRequest();
            request.StartDate = request.StartDate.AddDays(-1);

            //Act
            var actual = _target.GetReportData(request);

            //Assert
            AssertValidationResponse(actual, "The date range difference should not be more than 1 year.");
        }

        /// <summary>
        /// Scenario: Test GetReportData action method to get data.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void GetReportDataTest()
        {
            //Arrange
            var request = SourceUsageReportRequest();
            request.StartDate = new DateTime(2019, 09, 01, 0, 0, 0, DateTimeKind.Unspecified);
            request.EndDate = new DateTime(2020, 08, 31, 0, 0, 0, DateTimeKind.Unspecified);
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
            MockSourceUsageReportServiceProxy.Expect(x => x.GetChartData(null)).IgnoreArguments().Return(GetReportDataResponse());

            //Act
            var actual = _target.GetReportData(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            var response = actual.Data as JsonResponse;
            Assert.IsNotNull(response);
            Assert.IsTrue(response.Success);
            Assert.IsNotNull(response.Data);
            Assert.IsTrue(string.IsNullOrWhiteSpace(response.Message));
            var actualReportData = response.Data as SourceUsageReportResponse;
            Assert.IsNotNull(actualReportData);
            Assert.IsTrue(actualReportData.Charts.HasItem());
            Assert.IsTrue(!actualReportData.PreviousYearChartData.HasItem());
            Assert.IsTrue(!actualReportData.UniqueUsers.HasItem());
            Assert.IsTrue(actualReportData.Years.HasItem());
            Assert.AreEqual(ReportPeriod.Quarter, actualReportData.TotalSearchType);
        }

        /// <summary>
        /// Scenario: Test GetReportData action method to get data.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void GetReportDataForSalesReportTest()
        {
            //Arrange
            var request = SourceUsageReportRequestForSalesReport();
            request.StartDate = new DateTime(2019, 09, 01, 0, 0, 0, DateTimeKind.Unspecified);
            request.EndDate = new DateTime(2020, 08, 31, 0, 0, 0, DateTimeKind.Unspecified);
            SessionManager.UserRoles = new List<string>(new[] { UserRole.SalesAdministrator });
            MockSourceUsageReportServiceProxy.Expect(x => x.GetChartData(null)).IgnoreArguments().Return(GetReportDataResponse());

            //Act
            var actual = _target.GetReportData(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            var response = actual.Data as JsonResponse;
            Assert.IsNotNull(response);
            Assert.IsTrue(response.Success);
            Assert.IsNotNull(response.Data);
            Assert.IsTrue(string.IsNullOrWhiteSpace(response.Message));
            var actualReportData = response.Data as SourceUsageReportResponse;
            Assert.IsNotNull(actualReportData);
            Assert.IsTrue(actualReportData.Charts.HasItem());
            Assert.IsTrue(!actualReportData.PreviousYearChartData.HasItem());
            Assert.IsTrue(!actualReportData.UniqueUsers.HasItem());
            Assert.IsTrue(actualReportData.Years.HasItem());
            Assert.AreEqual(ReportPeriod.Quarter, actualReportData.TotalSearchType);
        }

        /// <summary>
        /// Scenario: Test GetReportData action method to get data.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void GetReportDataForSalesReportWithWrongValueTest()
        {
            //Arrange
            var request = SourceUsageReportRequestForSalesReportWithWrongValue();
            request.StartDate = new DateTime(2019, 09, 01, 0, 0, 0, DateTimeKind.Unspecified);
            request.EndDate = new DateTime(2020, 08, 31, 0, 0, 0, DateTimeKind.Unspecified);
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
            MockSourceUsageReportServiceProxy.Expect(x => x.GetChartData(null)).IgnoreArguments().Return(GetReportDataResponse());

            //Act
            var actual = _target.GetReportData(request);

            //Assert
            Assert.IsNotNull(actual);
            var jsonToken = actual.Parse();
            Assert.AreEqual(TextResources.InvalidRequestMessage, jsonToken.GetObject<string>("response"));
        }

        /// <summary>
        /// Scenario: Test GetTotalUsagesPerSegmentReport action method to get data with null request.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void GetTotalUsagesPerSegmentReportWithNullRequestTest()
        {
            //Act
            var actual = _target.GetTotalUsagesPerSegmentReport(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(false, actual.GetObject<bool>("Success"));
            Assert.IsTrue(actual.GetObject<string>("Message").IndexOf(TextResources.AdminReportNotFoundMessage, StringComparison.Ordinal) > -1);
        }

        /// <summary>
        /// Scenario: Test GetTotalUsagesPerSegmentReport action method to get data with invalid start date in request.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void GetTotalUsagesPerSegmentReportWithInvalidStartDateTest()
        {
            //Arrange
            var request = GetSourceUsageReportRequestForTotalUsagesPerSegmentReport();
            request.StartDate = DateTime.MinValue;

            //Act
            var actual = _target.GetTotalUsagesPerSegmentReport(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(false, actual.GetObject<bool>("Success"));
            Assert.IsTrue(actual.GetObject<string>("Message").IndexOf(TextResources.IncorrectDateErrorMessage, StringComparison.Ordinal) > -1);
        }

        /// <summary>
        /// Scenario: Test GetTotalUsagesPerSegmentReport action method to get data with future date.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void GetTotalUsagesPerSegmentReportWithFutureDateTest()
        {
            //Arrange
            var request = GetSourceUsageReportRequestForTotalUsagesPerSegmentReport();
            request.EndDate = DateTime.Today.AddDays(1);

            //Act
            var actual = _target.GetTotalUsagesPerSegmentReport(request);

            //Assert
            AssertValidationResponse(actual, "Date must be less than current date");
        }

        /// <summary>
        /// Scenario: Test GetTotalUsagesPerSegmentReport action method to get data with start date earlier than end date.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void GetTotalUsagesPerSegmentReportWithStartDateEarlierThanEndDateTest()
        {
            //Arrange
            var request = GetSourceUsageReportRequestForTotalUsagesPerSegmentReport();
            request.EndDate = request.EndDate.AddMonths(-2);
            request.StartDate = request.EndDate.AddDays(1);

            //Act
            var actual = _target.GetTotalUsagesPerSegmentReport(request);

            //Assert
            AssertValidationResponse(actual, "Start date must be equal to or earlier than the end date.");
        }

        /// <summary>
        /// Scenario: Test GetTotalUsagesPerSegmentReport action method to get data when date range exceeded the max limit.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void GetTotalUsagesPerSegmentReportWhenDateRangeExceededMaxLimitTest()
        {
            //Arrange
            var request = GetSourceUsageReportRequestForTotalUsagesPerSegmentReport();
            request.StartDate = request.StartDate.AddDays(-1);

            //Act
            var actual = _target.GetTotalUsagesPerSegmentReport(request);

            //Assert
            AssertValidationResponse(actual, "The date range difference should not be more than 1 year.");
        }

        /// <summary>
        /// Scenario: Test GetTotalUsagesPerSegmentReport action method to get data.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void GetTotalUsagesPerSegmentReportTest()
        {
            //Arrange
            var request = GetSourceUsageReportRequestForTotalUsagesPerSegmentReport();
            request.StartDate = new DateTime(2019, 09, 01, 0, 0, 0, DateTimeKind.Unspecified);
            request.EndDate = new DateTime(2020, 08, 31, 0, 0, 0, DateTimeKind.Unspecified);
            SessionManager.UserRoles = new List<string>(new[] { UserRole.SalesAdministrator });
            MockSourceUsageReportServiceProxy.Expect(x => x.GetTotalUsagesPerSegmentReport(null)).IgnoreArguments().Return(SourceUsagesPerSegmentData);

            //Act
            var actual = _target.GetTotalUsagesPerSegmentReport(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            var response = actual.Data as JsonResponse;
            Assert.IsNotNull(response);
            Assert.IsTrue(response.Success);
            Assert.IsNotNull(response.Data);
            Assert.IsTrue(string.IsNullOrWhiteSpace(response.Message));
            var actualReportData = response.Data as ICollection<SegmentChartData>;
            Assert.IsNotNull(actualReportData);
            Assert.IsTrue(actualReportData.HasItem());
        }

        /// <summary>
        /// Scenario: Test GetTotalUsagesPerSegmentReport action method to get data for other publisher.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void GetTotalUsagesPerSegmentReportForOtherPublisherTest()
        {
            //Arrange
            var request = GetSourceUsageReportRequestForTotalUsagesPerSegmentReport();
            request.StartDate = new DateTime(2019, 09, 01, 0, 0, 0, DateTimeKind.Unspecified);
            request.EndDate = new DateTime(2020, 08, 31, 0, 0, 0, DateTimeKind.Unspecified);
            request.Publisher = "Other Publisher";
            SessionManager.UserRoles = new List<string>(new[] { UserRole.SalesAdministrator });
            MockPublisherAndPublicationListProviderServiceProxy.Expect(x => x.GetPublishersOfCompanies(null)).IgnoreArguments().Return(Publishers);
            MockSourceUsageReportServiceProxy.Expect(x => x.GetTotalUsagesPerSegmentReport(null)).IgnoreArguments().Return(SourceUsagesPerSegmentData);

            //Act
            var actual = _target.GetTotalUsagesPerSegmentReport(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            var response = actual.Data as JsonResponse;
            Assert.IsNotNull(response);
            Assert.IsTrue(response.Success);
            Assert.IsNotNull(response.Data);
            Assert.IsTrue(string.IsNullOrWhiteSpace(response.Message));
            var actualReportData = response.Data as ICollection<SegmentChartData>;
            Assert.IsNotNull(actualReportData);
            Assert.IsTrue(actualReportData.HasItem());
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
            MockDefaultCriteriaProviderServiceProxy.Expect(x => x.GetSourceUsageReportGeneralFilters(null, true)).Return(GetSourceUsageReportData());
            MockDefaultCriteriaProviderServiceProxy.Expect(x => x.GetAccountManagers()).Return(AccountManagers);

            //Act
            var actual = _target.Index(true) as ViewResult;

            //Assert
            Assert.IsNotNull(actual);
            var actualViewModel = actual.Model as SourceUsageReportViewModel;
            Assert.IsNotNull(actualViewModel);
            Assert.IsTrue(actualViewModel.Applications.HasItem());
            Assert.IsTrue(actualViewModel.SubSites.HasItem());
            Assert.IsTrue(actualViewModel.Companies.HasItem());
            Assert.IsTrue(actualViewModel.Publishers.HasItem());
            Assert.IsTrue(actualViewModel.CustomerSegments.HasItem());
            Assert.IsTrue(actualViewModel.AccountManagers.HasItem());
            Assert.AreEqual(AccountManagers.ElementAt(0), actualViewModel.AccountManagers.ElementAt(0).Value);
            Assert.AreEqual(new DateTime(DateTime.Now.Year, 1, 1, 0, 0, 0, DateTimeKind.Unspecified).ToString(DateFormat.InputDateFormat, CultureInfo.InvariantCulture), actualViewModel.StartDate);
            Assert.AreEqual(DateTime.Now.ToString(DateFormat.InputDateFormat, CultureInfo.InvariantCulture), actualViewModel.EndDate);
        }

        /// <summary>
        /// Scenario: Test Index action for company Admin.
        /// Expectation: Result and its viewmodel should not be null.
        /// </summary>
        [TestMethod]
        public void IndexForCompanyAdminTest()
        {
            //Arrange
            SessionManager.UserRoles = new List<string>(new[] { UserRole.CompanyAdministrator });
            SessionManager.CompanyId = TestUserData.CompanyId;
            SessionManager.CompanyName = TestUserData.CompanyName;
            MockDefaultCriteriaProviderServiceProxy.Expect(x => x.GetSourceUsageReportGeneralFilters(TestUserData.CompanyId, false)).Return(GetSourceUsageReportDataForCompanyAdmin());

            //Act
            var actual = _target.Index(false) as ViewResult;

            //Assert
            Assert.IsNotNull(actual);
            var actualViewModel = actual.Model as SourceUsageReportViewModel;
            Assert.IsNotNull(actualViewModel);
            Assert.AreEqual(TestUserData.CompanyId, actualViewModel.CompanyId);
            Assert.AreEqual(TestUserData.CompanyName, actualViewModel.CompanyName);
            Assert.IsTrue(actualViewModel.Applications.HasItem());
            Assert.IsTrue(actualViewModel.SubSites.HasItem());
            Assert.IsTrue(actualViewModel.Publishers.HasItem());
            Assert.IsFalse(actualViewModel.Companies.HasItem());
            Assert.IsFalse(actualViewModel.CustomerSegments.HasItem());
            Assert.IsFalse(actualViewModel.AccountManagers.HasItem());
            Assert.AreEqual(new DateTime(DateTime.Now.Year, 1, 1, 0, 0, 0, DateTimeKind.Unspecified).ToString(DateFormat.InputDateFormat, CultureInfo.InvariantCulture), actualViewModel.StartDate);
            Assert.AreEqual(DateTime.Now.ToString(DateFormat.InputDateFormat, CultureInfo.InvariantCulture), actualViewModel.EndDate);
        }

        /// <summary>
        /// Scenario: Test Index action for li admmin unauthorized.
        /// Expectation: User should get forcefully logged out.
        /// </summary>
        [TestMethod]
        public void IndexForLIAdminUnauthorizedTest()
        {
            //Arrange
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
            SessionManager.CompanyId = TestUserData.CompanyId;
            SessionManager.CompanyName = TestUserData.CompanyName;
            var context = MockRepository.GenerateStub<HttpContextBase>();
            var mockRequest = MockRepository.GenerateStub<HttpRequestBase>();
            mockRequest.Stub(x => x.Url).Return(new Uri("https://localhost/liweb/reports/adminreport/sourceusage"));
            context.Stub(x => x.Request).Return(mockRequest);
            _target.ControllerContext = new ControllerContext(context, new RouteData(), _target);

            //Act
            var actual = _target.Index(false) as RedirectResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Url);
            Assert.IsTrue(actual.Url.Contains("~/usermenu/logoff/?logoff=F"));
        }

        /// <summary>
        /// Scenario: Test Index action for Sale admin unauthorized.
        /// Expectation: User should get forcefully logged out.
        /// </summary>
        [TestMethod]
        public void IndexForSaleAdminUnauthorizedTest()
        {
            //Arrange
            SessionManager.UserRoles = new List<string>(new[] { UserRole.SalesAdministrator });
            SessionManager.CompanyId = TestUserData.CompanyId;
            SessionManager.CompanyName = TestUserData.CompanyName;
            var context = MockRepository.GenerateStub<HttpContextBase>();
            var mockRequest = MockRepository.GenerateStub<HttpRequestBase>();
            mockRequest.Stub(x => x.Url).Return(new Uri("https://localhost/liweb/reports/adminreport/sourceusage"));
            context.Stub(x => x.Request).Return(mockRequest);
            _target.ControllerContext = new ControllerContext(context, new RouteData(), _target);

            //Act
            var actual = _target.Index(false) as RedirectResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Url);
            Assert.IsTrue(actual.Url.Contains("~/usermenu/logoff/?logoff=F"));
        }

        /// <summary>
        /// Scenario: Test GetReportData action method to get company admin report data.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void GetCompanyAdminReportDataTest()
        {
            //Arrange
            var request = SourceUsageReportRequestForCompanyAdmin();
            request.StartDate = new DateTime(2019, 09, 01, 0, 0, 0, DateTimeKind.Unspecified);
            request.EndDate = new DateTime(2020, 08, 31, 0, 0, 0, DateTimeKind.Unspecified);
            SessionManager.UserRoles = new List<string>(new[] { UserRole.CompanyAdministrator });
            SessionManager.CompanyId = TestUserData.CompanyId;
            MockSourceUsageReportServiceProxy.Expect(x => x.GetChartData(null)).IgnoreArguments().Return(GetReportDataResponse());

            //Act
            var actual = _target.GetReportData(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            var response = actual.Data as JsonResponse;
            Assert.IsNotNull(response);
            Assert.IsTrue(response.Success);
            Assert.IsNotNull(response.Data);
            Assert.IsTrue(string.IsNullOrWhiteSpace(response.Message));
            var actualReportData = response.Data as SourceUsageReportResponse;
            Assert.IsNotNull(actualReportData);
            Assert.IsTrue(actualReportData.Charts.HasItem());
            Assert.IsTrue(!actualReportData.PreviousYearChartData.HasItem());
            Assert.IsTrue(!actualReportData.UniqueUsers.HasItem());
            Assert.IsTrue(actualReportData.Years.HasItem());
            Assert.AreEqual(ReportPeriod.Quarter, actualReportData.TotalSearchType);
        }

        /// <summary>
        /// Scenario: Test "GetPublishers" Index action for non li admmin unauthorized.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void GetPublishersNonLIAdminUnauthorizedTest()
        {
            //Arrange
            var companies = new List<int> { 1, 2 };
            SessionManager.UserRoles = new List<string>(new[] { UserRole.SalesAdministrator });

            //Act
            var actual = _target.GetPublishers(companies);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            Assert.IsFalse(Convert.ToBoolean(actual.Data, CultureInfo.InvariantCulture));
        }

        /// <summary>
        /// Scenario: Test GetPublications action method to get publication for company admin.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void GetPublicationsForCompanyAdminReportTest()
        {
            //Arrange
            SessionManager.UserRoles = new List<string>(new[] { UserRole.CompanyAdministrator });
            SessionManager.CompanyId = TestUserData.CompanyId;
            var companyIds = new List<int> { 2 };
            var publishers = new List<string> { "Kluwer", "Diversion" };
            SessionManager.UserRoles = new List<string>(new[] { UserRole.CompanyAdministrator });
            MockPublisherAndPublicationListProviderServiceProxy.Expect(x => x.GetPublicationTitlesOfPublishers(null)).IgnoreArguments().Return(Publications);

            //Act
            var actual = _target.GetPublications(companyIds, publishers, false);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            var publicationTitles = actual.Data as IEnumerable<AutoCompleteSuggestion>;
            Assert.IsNotNull(publicationTitles);
            Assert.AreEqual(5, publicationTitles.Count());
        }

        /// <summary>
        /// Scenario: Test GetReportData action method to get data with email domain.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void GetReportDataWithEmailDomainsTest()
        {
            //Arrange
            var request = SourceUsageReportForEmailDomainsRequest();
            request.StartDate = new DateTime(2019, 09, 01, 0, 0, 0, DateTimeKind.Unspecified);
            request.EndDate = new DateTime(2020, 08, 31, 0, 0, 0, DateTimeKind.Unspecified);
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
            MockSourceUsageReportServiceProxy.Expect(x => x.GetChartData(null)).IgnoreArguments().Return(GetReportDataResponse());

            //Act
            var actual = _target.GetReportData(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            var response = actual.Data as JsonResponse;
            Assert.IsNotNull(response);
            Assert.IsTrue(response.Success);
            Assert.IsNotNull(response.Data);
            Assert.IsTrue(string.IsNullOrWhiteSpace(response.Message));
            var actualReportData = response.Data as SourceUsageReportResponse;
            Assert.IsNotNull(actualReportData);
            Assert.IsTrue(actualReportData.Charts.HasItem());
            Assert.IsTrue(!actualReportData.PreviousYearChartData.HasItem());
            Assert.IsTrue(!actualReportData.UniqueUsers.HasItem());
            Assert.IsTrue(actualReportData.Years.HasItem());
            Assert.AreEqual(ReportPeriod.Quarter, actualReportData.TotalSearchType);
        }

        /// <summary>
        /// Scenario: Test SendReportData action method to get data with null request.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void SendReportDataWithNullRequestTest()
        {
            //Act
            var actual = _target.SendReportData(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(false, actual.GetObject<bool>("Success"));
            Assert.IsTrue(actual.GetObject<string>("Message").IndexOf(TextResources.AdminReportNotFoundMessage, StringComparison.Ordinal) > -1);
        }

        /// <summary>
        /// Scenario: Test SendReportData action method to get data with invalid start date in request.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void SendReportDataWithInvalidStartDateTest()
        {
            //Arrange
            var request = SourceUsageReportRequest();
            request.StartDate = DateTime.MinValue;

            //Act
            var actual = _target.SendReportData(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(false, actual.GetObject<bool>("Success"));
            Assert.IsTrue(actual.GetObject<string>("Message").IndexOf(TextResources.IncorrectDateErrorMessage, StringComparison.Ordinal) > -1);
        }

        /// <summary>
        /// Scenario: Test SendReportData action method to get data with future date.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void SendReportDataWithFutureDateTest()
        {
            //Arrange
            var request = SourceUsageReportRequest();
            request.EndDate = DateTime.Today.AddDays(1);

            //Act
            var actual = _target.SendReportData(request);

            //Assert
            AssertValidationResponse(actual, "Date must be less than current date");
        }

        /// <summary>
        /// Scenario: Test SendReportData action method to get data with start date earlier than end date.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void SendReportDataWithStartDateEarlierThanEndDateTest()
        {
            //Arrange
            var request = SourceUsageReportRequest();
            request.EndDate = request.EndDate.AddMonths(-2);
            request.StartDate = request.EndDate.AddDays(1);

            //Act
            var actual = _target.SendReportData(request);

            //Assert
            AssertValidationResponse(actual, "Start date must be equal to or earlier than the end date.");
        }

        /// <summary>
        /// Scenario: Test SendReportData action method to get data when date range exceeded the max limit.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void SendReportDataWhenDateRangeExceededMaxLimitTest()
        {
            //Arrange
            var request = SourceUsageReportRequest();
            request.StartDate = request.StartDate.AddDays(-1);

            //Act
            var actual = _target.SendReportData(request);

            //Assert
            AssertValidationResponse(actual, "The date range difference should not be more than 1 year.");
        }

        /// <summary>
        /// Scenario: Test SendReportData action method to get data.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void SendReportDataTest()
        {
            //Arrange
            var request = SourceUsageReportRequest();
            request.StartDate = new DateTime(2019, 09, 01, 0, 0, 0, DateTimeKind.Unspecified);
            request.EndDate = new DateTime(2020, 08, 31, 0, 0, 0, DateTimeKind.Unspecified);
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
            MockSourceUsageReportServiceProxy.Expect(x => x.SendChartData(null)).IgnoreArguments();

            //Act
            var actual = _target.SendReportData(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            var response = actual.Data as JsonResponse;
            Assert.IsNotNull(response);
            Assert.IsTrue(response.Success);
            Assert.IsNull(response.Data);
            Assert.IsTrue(string.IsNullOrWhiteSpace(response.Message));
        }

        /// <summary>
        /// Scenario: Test SendReportData action method to get data.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void SendReportDataForSalesReportTest()
        {
            //Arrange
            var request = SourceUsageReportRequestForSalesReport();
            request.StartDate = new DateTime(2019, 09, 01, 0, 0, 0, DateTimeKind.Unspecified);
            request.EndDate = new DateTime(2020, 08, 31, 0, 0, 0, DateTimeKind.Unspecified);
            SessionManager.UserRoles = new List<string>(new[] { UserRole.SalesAdministrator });
            MockSourceUsageReportServiceProxy.Expect(x => x.SendChartData(null)).IgnoreArguments();

            //Act
            var actual = _target.SendReportData(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            var response = actual.Data as JsonResponse;
            Assert.IsNotNull(response);
            Assert.IsTrue(response.Success);
            Assert.IsNull(response.Data);
            Assert.IsTrue(string.IsNullOrWhiteSpace(response.Message));
        }

        /// <summary>
        /// Scenario: Test SendReportData action method to get company admin report data.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void SendReportDataWithCompanyAdminReportDataTest()
        {
            //Arrange
            var request = SourceUsageReportRequestForCompanyAdmin();
            request.StartDate = new DateTime(2019, 09, 01, 0, 0, 0, DateTimeKind.Unspecified);
            request.EndDate = new DateTime(2020, 08, 31, 0, 0, 0, DateTimeKind.Unspecified);
            SessionManager.UserRoles = new List<string>(new[] { UserRole.CompanyAdministrator });
            SessionManager.CompanyId = TestUserData.CompanyId;
            MockSourceUsageReportServiceProxy.Expect(x => x.SendChartData(null)).IgnoreArguments();

            //Act
            var actual = _target.SendReportData(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            var response = actual.Data as JsonResponse;
            Assert.IsNotNull(response);
            Assert.IsTrue(response.Success);
            Assert.IsNull(response.Data);
            Assert.IsTrue(string.IsNullOrWhiteSpace(response.Message));
        }

        /// <summary>
        /// Scenario: Test SendReportData action method to get data with email domain.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void SendReportDataWithEmailDomainsTest()
        {
            //Arrange
            var request = SourceUsageReportForEmailDomainsRequest();
            request.StartDate = new DateTime(2019, 09, 01, 0, 0, 0, DateTimeKind.Unspecified);
            request.EndDate = new DateTime(2020, 08, 31, 0, 0, 0, DateTimeKind.Unspecified);
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
            MockSourceUsageReportServiceProxy.Expect(x => x.SendChartData(null)).IgnoreArguments();

            //Act
            var actual = _target.SendReportData(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            var response = actual.Data as JsonResponse;
            Assert.IsNotNull(response);
            Assert.IsTrue(response.Success);
            Assert.IsNull(response.Data);
            Assert.IsTrue(string.IsNullOrWhiteSpace(response.Message));
        }

        /// <summary>
        /// Scenario: Test SendReportData method when solr exception
        /// Expectation: Result should not be null and returns the error message.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "SolrException")]
        [TestMethod]
        public void SendReportDataWhenSolrExceptionTest()
        {
            //Arrange
            var request = SourceUsageReportRequest();
            request.StartDate = new DateTime(2019, 09, 01, 0, 0, 0, DateTimeKind.Unspecified);
            request.EndDate = new DateTime(2020, 08, 31, 0, 0, 0, DateTimeKind.Unspecified);
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
            MockSourceUsageReportServiceProxy.Expect(x => x.SendChartData(null)).IgnoreArguments().Throw(new HttpException("org.apache.solr.common.SolrException")).IgnoreArguments();
            MockLoggingManager.Expect(x => x.LogErrorMessage(string.Empty, MockHttpContextBase)).IgnoreArguments();

            // Act
            var actual = _target.SendReportData(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            var response = actual.Data as JsonResponse;
            Assert.IsNotNull(response);
            Assert.IsFalse(response.Success);
            Assert.IsNull(response.Data);
            Assert.IsTrue(!string.IsNullOrWhiteSpace(response.Message));
            Assert.IsTrue(response.Message.IndexOf(TextResources.ClientSideApplicationErrorMessage, StringComparison.Ordinal) > -1);
        }

        /// <summary>
        /// Scenario: Test SendSourceUsageReport method with the source types test
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void SendSourceUsageReportWithSourceTypesTest()
        {
            //Arrange
            SessionManager.UserRoles = new List<string>(new[] { UserRole.CompanyAdministrator });
            SessionManager.IsPublisherLogOn = true;
            SessionManager.CompanyId = 1;
            SessionManager.UserId = 114754;
            MockSourceUsageReportServiceProxy.Expect(x => x.SendSourceUsageReport(null)).IgnoreArguments();

            //Act
            var actual = _target.SendReportData(SourceUsageReportRequestForSourceTypes());

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            var response = actual.Data as JsonResponse;
            Assert.IsNotNull(response);
            Assert.IsTrue(response.Success);
            Assert.IsNull(response.Data);
            Assert.IsTrue(string.IsNullOrWhiteSpace(response.Message));
        }

        /// <summary>
        /// Scenario: Test SendSourceUsageReport method with the email domains test
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void SendSourceUsageReportWithEmailDomainTest()
        {
            //Arrange
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
            SessionManager.IsPublisherLogOn = true;
            SessionManager.CompanyId = 1;
            SessionManager.UserId = 114754;
            MockSourceUsageReportServiceProxy.Expect(x => x.SendSourceUsageReport(null)).IgnoreArguments();

            //Act
            var actual = _target.SendReportData(SourceUsageReportRequestWithEmailDomains());

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            var response = actual.Data as JsonResponse;
            Assert.IsNotNull(response);
            Assert.IsTrue(response.Success);
            Assert.IsNull(response.Data);
            Assert.IsTrue(string.IsNullOrWhiteSpace(response.Message));
        }

        /// <summary>
        /// Scenario: Test method to send report data.
        /// Expectation: Result should not be null and response as expected.
        /// </summary>
        [TestMethod]
        public void SendReportDataTamperedRequestTest()
        {
            //Arrange
            MockSearchReportServiceProxy.Expect(x => x.GetExportSchedules(1, null, UserRole.LegalIntelligenceAdministrator)).IgnoreArguments();

            //Act
            var actual = _target.SendReportData(SourceUsageReportTamperedRequest());

            //Assert
            Assert.IsNotNull(actual);
            var jsonToken = actual.Parse();
            Assert.AreEqual(TextResources.InvalidRequestMessage, jsonToken.GetObject<string>("Message"));
        }

        /// <summary>
        /// Scenario: Test method to save export report schedule.
        /// Expectation: Result should not be null and response as expected.
        /// </summary>
        [TestMethod]
        public void SaveReportExportScheduleTest()
        {
            // Arrange
            var hash = DataValidator.GetHash(SourceUsageReportType.TotalUsage);
            SessionManager.UserId = TestUserData.UserId;
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
            MockSourceUsageReportServiceProxy.Expect(x => x.SaveExportSchedule(null)).IgnoreArguments().Return(1);

            // Act
            var actual = _target.SaveReportExportSchedule(ReportExportScheduleDetails, hash) as JsonResult;

            // Assert
            Assert.IsNotNull(actual);
            var response = actual.Data as JsonResponse;
            Assert.IsNotNull(response.Data);
        }

        /// <summary>
        /// Scenario: Test method to save export report schedule.
        /// Expectation: Result should be null and response as expected.
        /// </summary>
        [TestMethod]
        public void SaveReportExportScheduleNullTest()
        {
            // Act
            var hash = DataValidator.GetHash(SourceUsageReportType.TotalUsage);
            var actual = _target.SaveReportExportSchedule(null, hash) as JsonResult;

            // Assert
            Assert.IsNotNull(actual);
            var response = actual.Data as JsonResponse;
            Assert.IsNull(response.Data);
        }

        /// <summary>
        /// Scenario: Test method to save export report schedule with invalid email.
        /// Expectation: Result should not be null and response as expected.
        /// </summary>
        [TestMethod]
        public void SaveReportExportScheduleWithInvalidEmailTest()
        {
            // Act
            var hash = DataValidator.GetHash(SourceUsageReportType.TotalUsage);
            var actual = _target.SaveReportExportSchedule(ReportExportScheduleDetailsWithInvalidEmail, hash) as JsonResult;

            // Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(TextResources.SearchResultsEmailSearchResultsEmailIsValidation, actual.GetObject<string>("response"));
        }

        /// <summary>
        /// Scenario: Test method to save export report schedule.
        /// Expectation: Result should not be null and response as expected.
        /// </summary>
        [TestMethod]
        public void SaveReportExportScheduleWithLIAdminTest()
        {
            // Arrange
            var hash = DataValidator.GetHash(SourceUsageReportType.TotalUsage);
            ReportExportScheduleData<LI.Model.BusinessModel.Reports.SourceUsage.SourceUsageReportRequest> scheduleRequest = null;
            SessionManager.UserId = TestUserData.UserId;
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
            MockSourceUsageReportServiceProxy.Expect(x => x.SaveExportSchedule(null)).IgnoreArguments().Callback((ReportExportScheduleData<LI.Model.BusinessModel.Reports.SourceUsage.SourceUsageReportRequest> request) =>
            {
                scheduleRequest = request;
                return true;
            }).Return(1);

            // Act
            var actual = _target.SaveReportExportSchedule(ReportExportScheduleDetailsForAdminRole, hash) as JsonResult;

            // Assert
            Assert.IsNotNull(actual);
            var response = actual.Data as JsonResponse;
            Assert.IsNotNull(response.Data);
            Assert.AreEqual(1, scheduleRequest.ReportExportScheduleFiltersData.EmailDomains.Count);
        }

        /// <summary>
        /// Scenario: Test method to save export report schedule.
        /// Expectation: Result should not be null and response as expected.
        /// </summary>
        [TestMethod]
        public void SaveReportExportScheduleWithCompanyAdminTest()
        {
            // Arrange
            var hash = DataValidator.GetHash(SourceUsageReportType.TotalUsage);
            ReportExportScheduleData<LI.Model.BusinessModel.Reports.SourceUsage.SourceUsageReportRequest> scheduleRequest = null;
            SessionManager.CompanyId = 1;
            SessionManager.UserId = TestUserData.UserId;
            SessionManager.UserRoles = new List<string>(new[] { UserRole.CompanyAdministrator });
            MockSourceUsageReportServiceProxy.Expect(x => x.SaveExportSchedule(null)).IgnoreArguments().Callback((ReportExportScheduleData<LI.Model.BusinessModel.Reports.SourceUsage.SourceUsageReportRequest> request) =>
            {
                scheduleRequest = request;
                return true;
            }).Return(1);

            // Act
            var actual = _target.SaveReportExportSchedule(ReportExportScheduleDetailsForAdminRole, hash) as JsonResult;

            // Assert
            Assert.IsNotNull(actual);
            var response = actual.Data as JsonResponse;
            Assert.IsNotNull(response.Data);
            Assert.AreEqual(0, scheduleRequest.ReportExportScheduleFiltersData.EmailDomains.Count);
            Assert.AreEqual(1, scheduleRequest.ReportExportScheduleFiltersData.CompanyIds.Count);
            Assert.AreEqual(1, scheduleRequest.ReportExportScheduleFiltersData.CompanyIds.ElementAt(0));
        }

        /// <summary>
        /// Scenario: Test method to save export report schedule.
        /// Expectation: Result should not be null and response as expected.
        /// </summary>
        [TestMethod]
        public void SaveReportExportScheduleWithSalesAdminTest()
        {
            // Arrange
            var hash = DataValidator.GetHash(SourceUsageReportType.TotalUsage);
            ReportExportScheduleData<LI.Model.BusinessModel.Reports.SourceUsage.SourceUsageReportRequest> scheduleRequest = null;
            SessionManager.CompanyId = 1;
            SessionManager.UserId = TestUserData.UserId;
            SessionManager.UserRoles = new List<string>(new[] { UserRole.SalesAdministrator });
            MockSourceUsageReportServiceProxy.Expect(x => x.SaveExportSchedule(null)).IgnoreArguments().Callback((ReportExportScheduleData<LI.Model.BusinessModel.Reports.SourceUsage.SourceUsageReportRequest> request) =>
            {
                scheduleRequest = request;
                return true;
            }).Return(1);

            // Act
            var actual = _target.SaveReportExportSchedule(ReportExportScheduleDetailsForSalesAdminRole, hash) as JsonResult;

            // Assert
            Assert.IsNotNull(actual);
            var response = actual.Data as JsonResponse;
            Assert.IsNotNull(response.Data);
            Assert.AreEqual(0, scheduleRequest.ReportExportScheduleFiltersData.EmailDomains.Count);
            Assert.AreEqual(3, scheduleRequest.ReportExportScheduleFiltersData.CompanyIds.Count);
            Assert.AreEqual(2, scheduleRequest.ReportExportScheduleFiltersData.Publishers.Count);
        }

        /// <summary>
        /// Scenario: Test method to save export report schedule.
        /// Expectation: Result should not be null and response as expected.
        /// </summary>
        [TestMethod]
        public void SaveReportExportScheduleWithInvalidReportCodeTest()
        {
            // Act
            var hash = DataValidator.GetHash(SourceUsageReportType.TotalUsage);
            var actual = _target.SaveReportExportSchedule(ReportExportScheduleDetailsForInvalidReportCode, hash) as JsonResult;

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
            // Act
            var hash = DataValidator.GetHash(SourceUsageReportType.TotalUsage);
            var actual = _target.SaveReportExportSchedule(ReportExportScheduleDetailsForTamperedRequest, hash) as JsonResult;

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
            var hash = DataValidator.GetHash(SourceUsageReportType.TotalUsage);
            SessionManager.UserId = 1;
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
            MockSourceUsageReportServiceProxy.Expect(x => x.GetExportSchedules(1, null, UserRole.LegalIntelligenceAdministrator)).IgnoreArguments().Return(ReportExportScheduleData);

            //Act
            var actual = _target.GetExportSchedules(SourceUsageReportType.TotalUsage, hash, false, DataValidator.GetHash(false.ToString()));

            //Assert
            Assert.IsNotNull(actual);
            var data = actual.Data as JsonResponse;
            Assert.IsNotNull(data.Data);
            var response = data.Data as ICollection<ReportExportScheduleData<LI.Model.BusinessModel.Reports.SourceUsage.SourceUsageReportResponse>>;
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
            var hash = DataValidator.GetHash(SourceUsageReportType.TotalUsage);
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
            MockSourceUsageReportServiceProxy.Expect(x => x.GetExportSchedules(1, null, UserRole.LegalIntelligenceAdministrator)).IgnoreArguments();

            //Act
            var actual = _target.GetExportSchedules(SourceUsageReportType.TotalUsage, hash, false, DataValidator.GetHash(false.ToString()));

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
        public void GetExportSchedulesInvalidReportCodeTest()
        {
            //Arrange
            var hash = DataValidator.GetHash(SourceUsageReportType.TotalUsage);
            MockSourceUsageReportServiceProxy.Expect(x => x.GetExportSchedules(1, null, UserRole.LegalIntelligenceAdministrator)).IgnoreArguments();

            //Act
            var actual = _target.GetExportSchedules(SourceUsageReportType.SourceUsageUniqueUsers, hash, false, DataValidator.GetHash(false.ToString()));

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

        #region Test Data

        /// <summary>
        /// Validates the validation response.
        /// </summary>
        /// <param name="actual">The actual.</param>
        /// <param name="expectedMessage">The expected message.</param>
        private static void AssertValidationResponse(JsonResult actual, string expectedMessage)
        {
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            var response = actual.Data as JsonResponse;
            Assert.IsNotNull(response);
            Assert.IsFalse(response.Success);
            Assert.IsNull(response.Data);
            Assert.IsTrue(!string.IsNullOrWhiteSpace(response.Message));
            Assert.AreEqual(expectedMessage, response.Message);
        }

        /// <summary>
        /// Gets the source usage report request for sales report.
        /// </summary>
        /// <returns></returns>
        private static SourceUsageReportRequest SourceUsageReportRequestForSalesReport()
        {
            var request = new SourceUsageReportRequest
            {
                SubSiteId = 0,
                ApplicationId = 0,
                ReportPeriod = ReportPeriod.Quarter,
                ReportOption = SearchReportGroup.CurrentPeriod,
                StartDate = DateTime.Now.AddDays(-365).Date,
                EndDate = DateTime.Now.Date,
                IsFromSalesReportPage = true,
                SalesReportPageHashCode = DataValidator.GetHash("True")
            };
            request.CompanyIds.AddRange(new List<int> { 1, 2 });
            request.PublicationTitles.AddRange(new List<string> { Publications.First().Key, Publications.Last().Key });
            return request;
        }

        /// <summary>
        /// Sources the usage report request for sales report with wrong value.
        /// </summary>
        /// <returns>
        /// Returns Source usage report request
        /// </returns>
        private static SourceUsageReportRequest SourceUsageReportRequestForSalesReportWithWrongValue()
        {
            var request = new SourceUsageReportRequest
            {
                SubSiteId = 0,
                ApplicationId = 0,
                ReportPeriod = ReportPeriod.Quarter,
                ReportOption = SearchReportGroup.CurrentPeriod,
                StartDate = DateTime.Now.AddDays(-365).Date,
                EndDate = DateTime.Now.Date,
                IsFromSalesReportPage = true,
                SalesReportPageHashCode = DataValidator.GetHash("False")
            };
            request.CompanyIds.AddRange(new List<int> { 1, 2 });
            request.PublicationTitles.AddRange(new List<string> { Publications.First().Key, Publications.Last().Key });
            return request;
        }

        /// <summary>
        /// Gets the report data response.
        /// </summary>
        /// <returns>
        /// Returns Source usage report data
        /// </returns>
        private static LI.Model.BusinessModel.Reports.SourceUsageReportData GetReportDataResponse()
        {
            var response = new LI.Model.BusinessModel.Reports.SourceUsageReportData
            {
                Charts = new List<ChartData>
                {
                    new ChartData{Name = "2019-03", Count = 4824},
                    new ChartData{Name = "2019-04", Count = 512},
                    new ChartData{Name = "2020-01", Count = 24},
                    new ChartData{Name = "2020-02", Count = 214},
                    new ChartData{Name = "2020-03", Count = 524},
                },
                Years = new List<string> { "2019-03", "2019-04", "2020-01", "2020-02", "2020-03" },
                TotalSearchType = ReportPeriod.Quarter
            };
            return response;
        }

        /// <summary>
        /// Gets the source usage report data.
        /// </summary>
        /// <returns>
        /// Returns Source usage report data
        /// </returns>
        private static SourceUsageReportData GetSourceUsageReportData()
        {
            var sourceUsageReportData = new SourceUsageReportData();
            sourceUsageReportData.Applications.AddRange(Applications);
            sourceUsageReportData.SubSiteInformation.AddRange(SubSiteInformation);
            sourceUsageReportData.Publishers.AddRange(Publishers);
            sourceUsageReportData.CustomerSegmentItems.AddRange(CustomerSegments);
            sourceUsageReportData.Companies.AddRange(Companies);
            sourceUsageReportData.CustomerSegmentUnitItems.AddRange(CustomerSegmentUnits);
            sourceUsageReportData.SourceTypes.AddRange(SourceTypes);
            return sourceUsageReportData;
        }

        /// <summary>
        /// Gets the applications.
        /// </summary>
        /// <value>
        /// The applications.
        /// </value>
        private static ICollection<Application> Applications => new List<Application>
        {
            new Application {Id = 0, ApplicationName = "All applications"},
            new Application {Id = 1, ApplicationName = "Web"},
            new Application {Id = 2, ApplicationName = "API"}
        };

        /// <summary>
        /// Gets the sub site information.
        /// </summary>
        /// <value>
        /// The sub site information.
        /// </value>
        private static ICollection<SubSiteInformation> SubSiteInformation => new List<SubSiteInformation>
        {
            new SubSiteInformation {Id = 1, Name = "All Web-sites"},
            new SubSiteInformation {Id = 1, Name = "Legal Intelligence"},
            new SubSiteInformation {Id = 2, Name = "Public Intelligence"},
            new SubSiteInformation {Id = 3, Name = "Tax Intelligence"}
        };

        /// <summary>
        /// Gets the publishers.
        /// </summary>
        /// <value>
        /// The publishers.
        /// </value>
        private static ICollection<string> Publishers => new List<string> { "Kluwer", "Diversion", "BJU", "CROW", "Bibis" };

        /// <summary>
        /// Gets the companies.
        /// </summary>
        /// <value>
        /// The companies.
        /// </value>
        private static ICollection<CompanyData> Companies => new List<CompanyData>
        {
            new CompanyData{CompanyId = 1, CompanyName = "Legal Intelligence", CompanyType = CompanyType.Regular},
            new CompanyData{CompanyId = 2, CompanyName = "MS Company", CompanyType = CompanyType.Regular},
            new CompanyData{CompanyId = 3, CompanyName = "Internal Company", CompanyType = CompanyType.Pilot}
        };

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
        /// Gets the publications.
        /// </summary>
        /// <value>
        /// The publications.
        /// </value>
        private static IDictionary<string, string> Publications => new Dictionary<string, string>
        {
            {"DJ", "Data Juridica"},
            {"EBA", "European Banking Authority"},
            {"BR", "Bouwrecht"},
            {"JONDR", "Journaal Ondernemingsrecht"},
            {"NJB", "Nederlands Juristenblad"}
        };

        /// <summary>
        /// Gets the customer segment units.
        /// </summary>
        /// <value>
        /// The customer segment units.
        /// </value>
        public static ICollection<CustomerSegmentUnit> CustomerSegmentUnits => new List<CustomerSegmentUnit>
        {
            new CustomerSegmentUnit {  Id = 1,  Name = "Legal" },
            new CustomerSegmentUnit {  Id = 1,  Name = "Tax" },
            new CustomerSegmentUnit {  Id = 1,  Name = "Public" },
            new CustomerSegmentUnit {  Id = 1,  Name = "Other" }
        };

        /// <summary>
        /// Gets the source usage report request for total usages per segment report.
        /// </summary>
        /// <returns> 
        /// The source usage report request for total usages per segment report
        /// </returns>
        private static SourceUsageReportRequest GetSourceUsageReportRequestForTotalUsagesPerSegmentReport()
        {
            var request = new SourceUsageReportRequest
            {
                SubSiteId = 0,
                ApplicationId = 0,
                StartDate = DateTime.Now.AddDays(-365).Date,
                EndDate = DateTime.Now.Date,
                IsFromSalesReportPage = true,
                Publisher = "Wolters Kluwer"
            };
            request.CompanyIds.AddRange(new List<int> { 1, 2 });
            return request;
        }

        /// <summary>
        /// Gets the source usages per segment data.
        /// </summary>
        /// <value>
        /// The source usages per segment data.
        /// </value>
        private static ICollection<SegmentChartData> SourceUsagesPerSegmentData => new List<SegmentChartData>
        {
            new SegmentChartData {Count = 0, Key = "0.0", Name = "CustomerSegmentUnit", ParentKey = ""},
            new SegmentChartData {Count = 6, Key = "leg", Name = "Legal", ParentKey = "0.0"},
            new SegmentChartData {Count = 6, Key = "reprorights", Name = "Reprorights", ParentKey = "leg"}
        };

        /// <summary>
        /// Gets the account managers.
        /// </summary>
        /// <value>
        /// The account managers.
        /// </value>
        private static ICollection<string> AccountManagers => new List<string> { "Mr. john Manager", "Mr. smit" };

        /// <summary>
        /// Gets the source usage report data for company admin.
        /// </summary>
        /// <returns>.
        /// The source usage report data for company admin.
        /// </returns>
        private static SourceUsageReportData GetSourceUsageReportDataForCompanyAdmin()
        {
            var sourceUsageReportData = new SourceUsageReportData();
            sourceUsageReportData.Applications.AddRange(Applications);
            sourceUsageReportData.SubSiteInformation.AddRange(SubSiteInformation);
            sourceUsageReportData.Publishers.AddRange(Publishers);
            sourceUsageReportData.SourceTypes.AddRange(SourceTypes);
            return sourceUsageReportData;
        }

        /// <summary>
        /// Gets the source usage report request for company admin.
        /// </summary>
        /// <returns>
        /// The source usage report request for company admin.
        /// </returns>
        private static SourceUsageReportRequest SourceUsageReportRequestForCompanyAdmin()
        {
            var request = new SourceUsageReportRequest
            {
                SubSiteId = 0,
                ApplicationId = 0,
                ReportPeriod = ReportPeriod.Quarter,
                ReportOption = SearchReportGroup.CurrentPeriod,
                StartDate = DateTime.Now.AddDays(-365).Date,
                EndDate = DateTime.Now.Date,
                IsFromSalesReportPage = false,
                SalesReportPageHashCode = DataValidator.GetHash("False")
            };
            request.Publishers.AddRange(new List<string> { Publishers.First(), Publishers.Last() });
            request.PublicationTitles.AddRange(new List<string> { Publications.First().Key, Publications.Last().Key });
            return request;
        }

        /// <summary>
        /// Gets the source usage report for email domains request.
        /// </summary>
        /// <returns>
        /// The source usage report for email domains request.
        /// </returns>
        private static SourceUsageReportRequest SourceUsageReportForEmailDomainsRequest()
        {
            var request = new SourceUsageReportRequest
            {
                SubSiteId = 0,
                ApplicationId = 0,
                ReportPeriod = ReportPeriod.Quarter,
                ReportOption = SearchReportGroup.CurrentPeriod,
                StartDate = DateTime.Now.AddDays(-365).Date,
                EndDate = DateTime.Now.Date,
                IsFromSalesReportPage = true,
                SalesReportPageHashCode = DataValidator.GetHash("True")
            };
            request.EmailDomains.AddRange(new List<string> { "@li.com", "@a.c", "@gmailx.com", "gmailx.com" });
            request.Publishers.AddRange(new List<string> { Publishers.First(), Publishers.Last() });
            request.PublicationTitles.AddRange(new List<string> { Publications.First().Key, Publications.Last().Key });
            return request;
        }

        /// <summary>
        /// Sends the source usage report request.
        /// </summary>
        /// <returns>
        /// Returns Source usage report request
        /// </returns>
        private static SourceUsageReportRequest SourceUsageReportRequest()
        {
            var request = new SourceUsageReportRequest
            {
                SubSiteId = 0,
                ApplicationId = 0,
                ReportPeriod = ReportPeriod.Quarter,
                ReportOption = SearchReportGroup.CurrentPeriod,
                StartDate = DateTime.Now.AddDays(-365).Date,
                EndDate = DateTime.Now.Date,
                IsFromSalesReportPage= false,
                SalesReportPageHashCode = DataValidator.GetHash("False")
            };
            request.CompanyIds.AddRange(new List<int> { 1, 2 });
            request.Publishers.AddRange(new List<string> { Publishers.First(), Publishers.Last() });
            request.PublicationTitles.AddRange(new List<string> { Publications.First().Key, Publications.Last().Key });
            return request;
        }

        /// <summary>
        /// Sets the source usage report request for source types.
        /// </summary>
        /// <value>
        /// The source usage report request for source types.
        /// </value>
        private static SourceUsageReportRequest SourceUsageReportRequestForSourceTypes()
        {
            var request = new SourceUsageReportRequest
            {
                SubSiteId = 0,
                ApplicationId = 0,
                ReportPeriod = ReportPeriod.Quarter,
                ReportOption = SearchReportGroup.CurrentPeriod,
                StartDate = DateTime.Now.AddDays(-365).Date,
                EndDate = DateTime.Now.Date,
                IsFromSalesReportPage = false,
                SalesReportPageHashCode = DataValidator.GetHash("False")
            };
            request.CompanyIds.AddRange(new List<int> { 1, 2 });
            request.SourceTypes.AddRange(new List<string> { "GOVMNT", "JOURNAL", "INTERNAL", "NEWSLETTER", "COMMENT", "BOOK", "TOOL", "DIGIBIEB", "MODEL", "BLOG", "OTHER", "WEBSITE" });
            return request;
        }

        /// <summary>
        /// Sources the usage report request with email domains.
        /// </summary>
        /// <returns>
        /// Returns Source usage report request
        /// </returns>
        private static SourceUsageReportRequest SourceUsageReportRequestWithEmailDomains()
        {
            var request = new SourceUsageReportRequest
            {
                SubSiteId = 0,
                ApplicationId = 0,
                ReportPeriod = ReportPeriod.Quarter,
                ReportOption = SearchReportGroup.CurrentPeriod,
                StartDate = DateTime.Now.AddDays(-365).Date,
                EndDate = DateTime.Now.Date,
                IsFromSalesReportPage = false,
                SalesReportPageHashCode = DataValidator.GetHash("False")
            };
            request.CompanyIds.AddRange(new List<int> { 1, 2 });
            request.EmailDomains.AddRange(new List<string> { "@User.comx" });
            return request;
        }

        /// <summary>
        /// Gets the source types.
        /// </summary>
        /// <value>
        /// The source types.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.Model.BusinessModel.Reports.SourceTypeData.set_Text(System.String)")]
        private static ICollection<SourceTypeData> SourceTypes => new List<SourceTypeData> {
            new SourceTypeData { Text = "GOVMNT", Type = SourceType.Government },
            new SourceTypeData { Text = "JOURNAL", Type = SourceType.Journal },
            new SourceTypeData { Text = "INTERNAL", Type = SourceType.Internal },
            new SourceTypeData { Text = "NEWSLETTER", Type = SourceType.Newsletter },
            new SourceTypeData { Text = "COMMENT", Type = SourceType.Comment },
            new SourceTypeData { Text = "BOOK", Type = SourceType.Book },
            new SourceTypeData { Text = "TOOL", Type = SourceType.Tool },
            new SourceTypeData { Text = "DIGIBIEB", Type = SourceType.Digibieb },
            new SourceTypeData { Text = "MODEL", Type = SourceType.Model },
            new SourceTypeData { Text = "BLOG", Type = SourceType.Blog },
            new SourceTypeData { Text = "OTHER", Type = SourceType.Other },
            new SourceTypeData { Text = "WEBSITE", Type = SourceType.Website }
        };

        /// <summary>
        /// Gets the report export schedule details.
        /// </summary>
        /// <value>
        /// The report export schedule details.
        /// </value>
        private static Web.Areas.Administrator.Models.Report.ReportExportScheduleData<SourceUsageReportRequest> ReportExportScheduleDetails
        {
            get
            {
                var sourceUsageReportRequest = new SourceUsageReportRequest
                {
                    SubSiteId = 1,
                    ReportPeriod = ReportPeriod.Week,
                    ReportOption = SearchReportGroup.CurrentPeriod,
                    ApplicationId = 1,
                    SalesReportPageHashCode = DataValidator.GetHash("True"),
                    IsFromSalesReportPage = true
                };
                sourceUsageReportRequest.CompanyIds.AddRange(new List<int> { 1, 2, 3 });
                var reportExportScheduleDetails = new Web.Areas.Administrator.Models.Report.ReportExportScheduleData<SourceUsageReportRequest>
                {
                    Email = "TestUser@gmail.comx",
                    Name = "Schedule-1",
                    ReportCode = SourceUsageReportType.TotalUsage,
                    ScheduleType = "W",
                    ReportExportScheduleFiltersData = sourceUsageReportRequest
                };
                return reportExportScheduleDetails;
            }
        }

        /// <summary>
        /// Gets the report export schedule data.
        /// </summary>
        /// <value>
        /// The report export schedule data.
        /// </value>
        private static ICollection<ReportExportScheduleData<LI.Model.BusinessModel.Reports.SourceUsage.SourceUsageReportResponse>> ReportExportScheduleData
        {
            get
            {
                var sourceUsageReportRequest = new LI.Model.BusinessModel.Reports.SourceUsage.SourceUsageReportResponse
                {
                    ReportPeriod = ReportPeriod.Week,
                    ReportOption = SearchReportGroup.CurrentPeriod
                };
                return new List<ReportExportScheduleData<LI.Model.BusinessModel.Reports.SourceUsage.SourceUsageReportResponse>>
                {
                    new ReportExportScheduleData<LI.Model.BusinessModel.Reports.SourceUsage.SourceUsageReportResponse>
                    {
                        Email = "TestUser@gmail.comx",
                        Name = "Schedule-1",
                        ReportCode = SourceUsageReportType.TotalUsage,
                        ScheduleType = "W",
                        ReportExportScheduleFiltersData = sourceUsageReportRequest
                    }
                };
            }
        }

        /// <summary>
        /// Gets the report export schedule details with invalid email.
        /// </summary>
        /// <value>
        /// The report export schedule details with invalid email.
        /// </value>
        private static Web.Areas.Administrator.Models.Report.ReportExportScheduleData<SourceUsageReportRequest> ReportExportScheduleDetailsWithInvalidEmail
        {
            get
            {
                var sourceUsageReportRequest = new SourceUsageReportRequest
                {
                    SubSiteId = 1,
                    ReportPeriod = ReportPeriod.Week,
                    ReportOption = SearchReportGroup.CurrentPeriod,
                    ApplicationId = 1,
                    SalesReportPageHashCode = DataValidator.GetHash("False"),
                    IsFromSalesReportPage = false
                };
                sourceUsageReportRequest.CompanyIds.AddRange(new List<int> { 1, 2, 3 });
                var reportExportScheduleDetails = new Web.Areas.Administrator.Models.Report.ReportExportScheduleData<SourceUsageReportRequest>
                {
                    Email = "TestUser@gmail.comx;Test @gmail.com",
                    Name = "Schedule-1",
                    ReportCode = SourceUsageReportType.TotalUsage,
                    ScheduleType = "W",
                    ReportExportScheduleFiltersData = sourceUsageReportRequest
                };
                return reportExportScheduleDetails;
            }
        }

        /// <summary>
        /// Gets the report export schedule details for admin role.
        /// </summary>
        /// <value>
        /// The report export schedule details for admin role.
        /// </value>
        private static Web.Areas.Administrator.Models.Report.ReportExportScheduleData<SourceUsageReportRequest> ReportExportScheduleDetailsForAdminRole
        {
            get
            {
                var sourceUsageReportRequest = new SourceUsageReportRequest
                {
                    SubSiteId = 1,
                    ReportPeriod = ReportPeriod.Week,
                    ReportOption = SearchReportGroup.CurrentPeriod,
                    ApplicationId = 1,
                    SalesReportPageHashCode = DataValidator.GetHash("False"),
                    IsFromSalesReportPage = false
                };
                sourceUsageReportRequest.CompanyIds.AddRange(new List<int> { 1, 2, 3 });
                sourceUsageReportRequest.EmailDomains.Add("@User.comx");
                var reportExportScheduleDetails = new Web.Areas.Administrator.Models.Report.ReportExportScheduleData<SourceUsageReportRequest>
                {
                    Email = "TestUser@gmail.comx;Test@gmail.com",
                    Name = "Schedule-1",
                    ReportCode = SourceUsageReportType.TotalUsage,
                    ScheduleType = "W",
                    ReportExportScheduleFiltersData = sourceUsageReportRequest
                };
                return reportExportScheduleDetails;
            }
        }

        /// <summary>
        /// Gets the report export schedule details for sales admin role.
        /// </summary>
        /// <value>
        /// The report export schedule details for sales admin role.
        /// </value>
        private static Web.Areas.Administrator.Models.Report.ReportExportScheduleData<SourceUsageReportRequest> ReportExportScheduleDetailsForSalesAdminRole
        {
            get
            {
                var sourceUsageReportRequest = new SourceUsageReportRequest
                {
                    SubSiteId = 1,
                    ReportPeriod = ReportPeriod.Week,
                    ReportOption = SearchReportGroup.CurrentPeriod,
                    ApplicationId = 1,
                    IsFromSalesReportPage = true,
                    SalesReportPageHashCode = DataValidator.GetHash("True")
                };
                sourceUsageReportRequest.CompanyIds.AddRange(new List<int> { 1, 2, 3 });
                sourceUsageReportRequest.Publishers.AddRange(new List<string> { "Kluwer", "SDU", "BJU" });
                sourceUsageReportRequest.EmailDomains.Add("@User.comx");
                var reportExportScheduleDetails = new Web.Areas.Administrator.Models.Report.ReportExportScheduleData<SourceUsageReportRequest>
                {
                    Email = "TestUser@gmail.comx;Test@gmail.com",
                    Name = "Schedule-1",
                    ReportCode = SourceUsageReportType.TotalUsage,
                    ScheduleType = "W",
                    ReportExportScheduleFiltersData = sourceUsageReportRequest
                };
                return reportExportScheduleDetails;
            }
        }

        /// <summary>
        /// Gets the report export schedule details for invalid report code.
        /// </summary>
        /// <value>
        /// The report export schedule details for invalid report code.
        /// </value>
        private static Web.Areas.Administrator.Models.Report.ReportExportScheduleData<SourceUsageReportRequest> ReportExportScheduleDetailsForInvalidReportCode
        {
            get
            {
                var sourceUsageReportRequest = new SourceUsageReportRequest
                {
                    SubSiteId = 1,
                    ReportPeriod = ReportPeriod.Week,
                    ReportOption = SearchReportGroup.CurrentPeriod,
                    ApplicationId = 1,
                    IsFromSalesReportPage = true
                };
                sourceUsageReportRequest.CompanyIds.AddRange(new List<int> { 1, 2, 3 });
                var reportExportScheduleDetails = new Web.Areas.Administrator.Models.Report.ReportExportScheduleData<SourceUsageReportRequest>
                {
                    Email = "TestUser@gmail.comx;Test@gmail.com",
                    Name = "Schedule-1",
                    ReportCode = SourceUsageReportType.SourceUsageUniqueUsers,
                    ScheduleType = "W",
                    ReportExportScheduleFiltersData = sourceUsageReportRequest
                };
                return reportExportScheduleDetails;
            }
        }

        /// <summary>
        /// Gets the report export schedule details for tampered request.
        /// </summary>
        /// <value>
        /// The report export schedule details for tampered request.
        /// </value>
        private static Web.Areas.Administrator.Models.Report.ReportExportScheduleData<SourceUsageReportRequest> ReportExportScheduleDetailsForTamperedRequest
        {
            get
            {
                var sourceUsageReportRequest = new SourceUsageReportRequest
                {
                    SubSiteId = 1,
                    ReportPeriod = ReportPeriod.Week,
                    ReportOption = SearchReportGroup.CurrentPeriod,
                    ApplicationId = 1,
                    IsFromSalesReportPage = false,
                    SalesReportPageHashCode = DataValidator.GetHash("False")
                };
                sourceUsageReportRequest.CompanyIds.AddRange(new List<int> { 1, 2, 3 });
                var reportExportScheduleDetails = new Web.Areas.Administrator.Models.Report.ReportExportScheduleData<SourceUsageReportRequest>
                {
                    Email = "TestUser@gmail.comx;Test@gmail.com",
                    Name = "Schedule-1",
                    ReportCode = SourceUsageReportType.SourceUsageUniqueUsers,
                    ScheduleType = "W",
                    ReportExportScheduleFiltersData = sourceUsageReportRequest
                };
                return reportExportScheduleDetails;
            }
        }

        /// <summary>
        /// Sources the usage report tampered request.
        /// </summary>
        /// <returns>
        /// Returns Source usage report request
        /// </returns>
        private static SourceUsageReportRequest SourceUsageReportTamperedRequest()
        {
            var request = new SourceUsageReportRequest
            {
                SubSiteId = 0,
                ApplicationId = 0,
                ReportPeriod = ReportPeriod.Quarter,
                ReportOption = SearchReportGroup.CurrentPeriod,
                StartDate = DateTime.Now.AddDays(-365).Date,
                EndDate = DateTime.Now.Date,
                SalesReportPageHashCode = DataValidator.GetHash("False"),
                IsFromSalesReportPage = true
            };
            request.CompanyIds.AddRange(new List<int> { 1, 2 });
            request.SourceTypes.AddRange(new List<string> { "GOVMNT", "JOURNAL", "INTERNAL", "NEWSLETTER", "COMMENT", "BOOK", "TOOL", "DIGIBIEB", "MODEL", "BLOG", "OTHER", "WEBSITE" });
            return request;
        }

        #endregion
    }
}
