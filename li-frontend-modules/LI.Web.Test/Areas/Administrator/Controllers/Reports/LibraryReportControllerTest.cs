using LI.Core.Common.Constants;
using LI.Core.Common.Constants.Report;
using LI.Core.Extensions;
using LI.Model.BusinessModel.Company;
using LI.Model.BusinessModel.Reports;
using LI.Model.BusinessModel.SubSite;
using LI.Web.Areas.Administrator.Controllers.Reports;
using LI.Web.Areas.Administrator.ViewModel.Reports;
using LI.Web.Core.General;
using LI.Web.Core.Resources;
using LI.Web.Infrastructure.Extensions;
using LI.Web.Model;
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
using LibraryBookSalesStatisticsData = LI.Web.Areas.Administrator.Models.Report.LibraryBookSalesStatisticsData;
using LibraryBookSalesStatisticsReportRequest = LI.Web.Areas.Administrator.Models.Report.LibraryBookSalesStatisticsReportRequest;
using LibraryReportData = LI.Model.BusinessModel.Reports.Library.LibraryReportData;
using LibraryReportRequest = LI.Web.Areas.Administrator.Models.Report.LibraryReportRequest;
using LibraryReportResponse = LI.Web.Areas.Administrator.Models.Report.LibraryReportResponse;
using LibraryShopPurchaseReportRequest = LI.Web.Areas.Administrator.Models.Report.LibraryShopPurchaseReportRequest;

namespace LI.Web.Test.Areas.Administrator.Controllers.Reports
{
    /// <summary>
    /// Library report controller test class
    /// </summary>
    /// <seealso cref="TestBase" />
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1001:TypesThatOwnDisposableFieldsShouldBeDisposable")]
    [TestClass]
    public class LibraryReportControllerTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private LibraryReportController _target;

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
            _target = new LibraryReportController
            {
                DefaultCriteriaProviderService = MockDefaultCriteriaProviderServiceProxy,
                PublisherAndPublicationListProviderServiceProxy = MockPublisherAndPublicationListProviderServiceProxy,
                LibraryReportServiceProxy = MockLibraryReportServiceProxy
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
        /// Scenario: Test Index action when default filters data not exist.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void IndexWithoutFilterDataTest()
        {
            //Arrange
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
            MockDefaultCriteriaProviderServiceProxy.Expect(x => x.GetLibraryReportGeneralFilters()).Return(null);

            //Act
            var actual = _target.Index() as ViewResult;

            //Assert
            Assert.IsNotNull(actual);
            var actualViewModel = actual.Model as LibraryReportViewModel;
            Assert.IsNotNull(actualViewModel);
            Assert.IsFalse(actualViewModel.OrderTypes.HasItem());
            Assert.IsFalse(actualViewModel.Applications.HasItem());
            Assert.IsFalse(actualViewModel.SubSites.HasItem());
            Assert.IsFalse(actualViewModel.Companies.HasItem());
            Assert.IsFalse(actualViewModel.Publishers.HasItem());
            Assert.IsFalse(actualViewModel.CustomerSegments.HasItem());
            Assert.AreEqual(new DateTime(DateTime.Now.Year, 1, 1).ToString(DateFormat.InputDateFormat, CultureInfo.InvariantCulture), actualViewModel.StartDate);
            Assert.AreEqual(DateTime.Now.ToString(DateFormat.InputDateFormat, CultureInfo.InvariantCulture), actualViewModel.EndDate);
        }

        /// <summary>
        /// Scenario: Test Index action for non li admmin unauthorized.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void IndexNonLIAdminReportTest()
        {
            //Arrange
            SessionManager.UserRoles = new List<string>(new[] { UserRole.CompanyAdministrator });
            var context = MockRepository.GenerateStub<HttpContextBase>();
            var mockRequest = MockRepository.GenerateStub<HttpRequestBase>();
            mockRequest.Stub(x => x.Url).Return(new Uri("https://localhost/liweb/reports/liadminreport/library"));
            context.Stub(x => x.Request).Return(mockRequest);
            _target.ControllerContext = new ControllerContext(context, new RouteData(), _target);

            //Act
            var actual = _target.Index() as RedirectResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Url);
            Assert.IsTrue(actual.Url.Contains("~/usermenu/logoff/?logoff=F"));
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
            MockDefaultCriteriaProviderServiceProxy.Expect(x => x.GetLibraryReportGeneralFilters()).Return(GetLibraryReportData());

            //Act
            var actual = _target.Index() as ViewResult;

            //Assert
            Assert.IsNotNull(actual);
            var actualViewModel = actual.Model as LibraryReportViewModel;
            Assert.IsNotNull(actualViewModel);
            Assert.IsTrue(actualViewModel.OrderTypes.HasItem());
            Assert.IsTrue(actualViewModel.Applications.HasItem());
            Assert.IsTrue(actualViewModel.SubSites.HasItem());
            Assert.IsTrue(actualViewModel.Companies.HasItem());
            Assert.IsTrue(actualViewModel.Publishers.HasItem());
            Assert.IsTrue(actualViewModel.CustomerSegments.HasItem());
            Assert.IsTrue(actualViewModel.ReportPeriods.HasItem());
            Assert.AreEqual(4, actualViewModel.ReportPeriods.Count);
            Assert.AreEqual(new DateTime(DateTime.Now.Year, 1, 1).ToString(DateFormat.InputDateFormat, CultureInfo.InvariantCulture), actualViewModel.StartDate);
            Assert.AreEqual(DateTime.Now.ToString(DateFormat.InputDateFormat, CultureInfo.InvariantCulture), actualViewModel.EndDate);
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
        /// Scenario: Test GetPublishers action method to get publishers without any company id(s).
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void GetPublishersWithoutCompanyIdTest()
        {
            //Arrange
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
            MockPublisherAndPublicationListProviderServiceProxy.Expect(x => x.GetPublishersOfCompanies(new List<int>())).Return(null);

            //Act
            var actual = _target.GetPublishers(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            Assert.IsFalse(Convert.ToBoolean(actual.Data, CultureInfo.InvariantCulture));
        }

        /// <summary>
        /// Scenario: Test GetPublications action method to get publication without any publisher.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void GetPublicationsTestWithoutPublisherTest()
        {
            //Act
            var actual = _target.GetPublications(null, null);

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
            var actual = _target.GetPublications(companyIds, publishers);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            var publicationTitles = actual.Data as IEnumerable<AutoCompleteSuggestion>;
            Assert.IsNotNull(publicationTitles);
            Assert.AreEqual(5, publicationTitles.Count());
        }

        /// <summary>
        /// Scenario: Test GetPublications action method to get publication null response.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void GetPublicationsWithNullResponseTest()
        {
            //Arrange
            var publishers = new List<string> { "Kluwer", "Diversion" };
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
            MockPublisherAndPublicationListProviderServiceProxy.Expect(x => x.GetPublicationTitlesOfPublishers(null)).IgnoreArguments().Return(null);

            //Act
            var actual = _target.GetPublications(null, publishers);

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
        public void GetPublicationsForSalesReportTest()
        {
            //Arrange
            var companyIds = new List<int> { 1, 2 };
            var publishers = new List<string> { "Kluwer", "Wolter Kluwer" };
            SessionManager.UserRoles = new List<string>(new[] { UserRole.SalesAdministrator });
            MockPublisherAndPublicationListProviderServiceProxy.Expect(x => x.GetPublicationTitlesOfPublishers(null)).IgnoreArguments().Return(Publications);

            //Act
            var actual = _target.GetPublications(companyIds, publishers);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            var publicationTitles = actual.Data as IEnumerable<AutoCompleteSuggestion>;
            Assert.IsNotNull(publicationTitles);
            Assert.AreEqual(5, publicationTitles.Count());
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
        /// Scenario: Test GetReportData action method to get data with null request.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void GetReportDataWithNullRequestTest()
        {
            //Act
            var actual = _target.GetReportData(null);

            //Assert
            AssertValidationResponse(actual, "No record found. Please select other combination to see the report");
        }

        /// <summary>
        /// Scenario: Test GetReportData action method to get data with invalid start date in request.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void GetReportDataWithInvalidStartDateTest()
        {
            //Arrange
            var request = GetLibraryReportRequest();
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
            var request = GetLibraryReportRequest();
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
            var request = GetLibraryReportRequest();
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
            var request = GetLibraryReportRequest();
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
            var request = GetLibraryReportRequest();
            request.StartDate = new DateTime(2019, 09, 01);
            request.EndDate = new DateTime(2020, 08, 31);
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
            MockLibraryReportServiceProxy.Expect(x => x.GetChart(null)).IgnoreArguments().Return(GetReportDataResponse());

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
            var actualReportData = response.Data as LibraryReportResponse;
            Assert.IsNotNull(actualReportData);
            Assert.IsTrue(actualReportData.Charts.HasItem());
            Assert.IsTrue(!actualReportData.PreviousYearChartData.HasItem());
            Assert.IsTrue(actualReportData.Years.HasItem());
        }

        /// <summary>
        /// Scenario: Test GetShopPurchasesReportData action method to get data with null request.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void GetShopPurchasesReportDataWithNullRequestTest()
        {
            //Act
            var actual = _target.GetShopPurchasesReportData(null);

            //Assert
            AssertValidationResponse(actual, "No record found. Please select other combination to see the report");
        }

        /// <summary>
        /// Scenario: Test GetShopPurchasesReportData action method to get data with invalid start date in request.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void GetShopPurchasesReportDataWithInvalidStartDateTest()
        {
            //Arrange
            var request = GetShopPurchasesReportRequest();
            request.StartDate = DateTime.MinValue;

            //Act
            var actual = _target.GetShopPurchasesReportData(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(false, actual.GetObject<bool>("Success"));
            Assert.IsTrue(actual.GetObject<string>("Message").IndexOf(TextResources.IncorrectDateErrorMessage, StringComparison.Ordinal) > -1);
        }

        /// <summary>
        /// Scenario: Test GetShopPurchasesReportData action method to get data with future date.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void GetShopPurchasesReportDataWithFutureDateTest()
        {
            //Arrange
            var request = GetShopPurchasesReportRequest();
            request.EndDate = DateTime.Today.AddDays(1);

            //Act
            var actual = _target.GetShopPurchasesReportData(request);

            //Assert
            AssertValidationResponse(actual, "Date must be less than current date");
        }

        /// <summary>
        /// Scenario: Test GetShopPurchasesReportData action method to get data with start date earlier than end date.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void GetShopPurchasesReportDataWithStartDateEarlierThanEndDateTest()
        {
            //Arrange
            var request = GetShopPurchasesReportRequest();
            request.EndDate = request.EndDate.AddMonths(-2);
            request.StartDate = request.EndDate.AddDays(1);

            //Act
            var actual = _target.GetShopPurchasesReportData(request);

            //Assert
            AssertValidationResponse(actual, "Start date must be equal to or earlier than the end date.");
        }

        /// <summary>
        /// Scenario: Test GetShopPurchasesReportData action method to get data when date range exceeded the max limit.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void GetShopPurchasesReportDataWhenDateRangeExceededMaxLimitTest()
        {
            //Arrange
            var request = GetShopPurchasesReportRequest();
            request.StartDate = request.StartDate.AddDays(-1);

            //Act
            var actual = _target.GetShopPurchasesReportData(request);

            //Assert
            AssertValidationResponse(actual, "The date range difference should not be more than 1 year.");
        }

        /// <summary>
        /// Scenario: Test GetShopPurchasesReportData action method to get data.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void GetShopPurchasesReportDataTest()
        {
            //Arrange
            var request = GetShopPurchasesReportRequest();
            request.StartDate = new DateTime(2019, 09, 01);
            request.EndDate = new DateTime(2020, 08, 31);
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
            MockLibraryReportServiceProxy.Expect(x => x.GetShopPurchasesChart(null)).IgnoreArguments().Return(GetReportDataResponse());

            //Act
            var actual = _target.GetShopPurchasesReportData(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            var response = actual.Data as JsonResponse;
            Assert.IsNotNull(response);
            Assert.IsTrue(response.Success);
            Assert.IsNotNull(response.Data);
            Assert.IsTrue(string.IsNullOrWhiteSpace(response.Message));
            var actualReportData = response.Data as LibraryReportResponse;
            Assert.IsNotNull(actualReportData);
            Assert.IsTrue(actualReportData.Charts.HasItem());
            Assert.IsTrue(!actualReportData.PreviousYearChartData.HasItem());
            Assert.IsTrue(actualReportData.Years.HasItem());
        }

        /// <summary>
        /// Scenario: Test GetLibraryBookSalesStatistics action method to get data with null request.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void GetLibraryBookSalesStatisticsWithNullRequestTest()
        {
            //Act
            var actual = _target.GetLibraryBookSalesStatistics(null);

            //Assert
            AssertValidationResponse(actual, "No record found. Please select other combination to see the report");
        }

        /// <summary>
        /// Scenario: Test GetLibraryBookSalesStatistics action method to get data with invalid start date in request.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void GetLibraryBookSalesStatisticsWithInvalidStartDateTest()
        {
            //Arrange
            var request = LibraryBookSalesStatisticsRequest();
            request.StartDate = DateTime.MinValue;

            //Act
            var actual = _target.GetLibraryBookSalesStatistics(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(false, actual.GetObject<bool>("Success"));
            Assert.IsTrue(actual.GetObject<string>("Message").IndexOf(TextResources.IncorrectDateErrorMessage, StringComparison.Ordinal) > -1);
        }

        /// <summary>
        /// Scenario: Test GetLibraryBookSalesStatistics action method to get data with future date.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void GetLibraryBookSalesStatisticsWithFutureDateTest()
        {
            //Arrange
            var request = LibraryBookSalesStatisticsRequest();
            request.EndDate = DateTime.Today.AddDays(1);

            //Act
            var actual = _target.GetLibraryBookSalesStatistics(request);

            //Assert
            AssertValidationResponse(actual, "Date must be less than current date");
        }

        /// <summary>
        /// Scenario: Test GetLibraryBookSalesStatistics action method to get data when start date grater than end date.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void GetLibraryBookSalesStatisticsWhenStartDateGraterThanEndDateTest()
        {
            //Arrange
            var request = LibraryBookSalesStatisticsRequest();
            request.EndDate = request.EndDate.AddMonths(-2);
            request.StartDate = request.EndDate.AddDays(1);

            //Act
            var actual = _target.GetLibraryBookSalesStatistics(request);

            //Assert
            AssertValidationResponse(actual, "Start date must be equal to or earlier than the end date.");
        }

        /// <summary>
        /// Scenario: Test GetLibraryBookSalesStatistics action method to get data when date range exceeded the max limit.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void GetLibraryBookSalesStatisticsWhenDateRangeExceededMaxLimitTest()
        {
            //Arrange
            var request = LibraryBookSalesStatisticsRequest();
            request.StartDate = request.StartDate.AddDays(-1);

            //Act
            var actual = _target.GetLibraryBookSalesStatistics(request);

            //Assert
            AssertValidationResponse(actual, "The date range difference should not be more than 1 year.");
        }

        /// <summary>
        /// Scenario: Test GetLibraryBookSalesStatistics action method to get data.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void GetLibraryBookSalesStatisticsTest()
        {
            //Arrange
            var request = LibraryBookSalesStatisticsRequest();
            request.StartDate = DateTime.Now.AddDays(-365).Date;
            request.EndDate = DateTime.Now.Date;
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
            MockLibraryReportServiceProxy.Expect(x => x.GetLibraryBookSalesStatistics(null)).IgnoreArguments().Return(LibraryBookSalesStatisticsReportData());

            //Act
            var actual = _target.GetLibraryBookSalesStatistics(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            var response = actual.Data as JsonResponse;
            Assert.IsNotNull(response);
            Assert.IsTrue(response.Success);
            Assert.IsNotNull(response.Data);
            Assert.IsTrue(string.IsNullOrWhiteSpace(response.Message));
            var actualReportData = response.Data as LibraryBookSalesStatisticsData;
            Assert.IsNotNull(actualReportData);
            Assert.AreEqual(2, actualReportData.TotalRecords);
            Assert.AreEqual("Test company - 1", actualReportData.LibraryBookSalesStatistics.ElementAt(0).CompanyName);
            Assert.AreEqual(20, actualReportData.LibraryBookSalesStatistics.ElementAt(0).TotalBooksPurchasedFromShop);
            Assert.AreEqual(1, actualReportData.LibraryBookSalesStatistics.ElementAt(0).TotalLibraryConverterBooks);
            Assert.AreEqual(5, actualReportData.LibraryBookSalesStatistics.ElementAt(0).TotalAllInBooks);
            Assert.AreEqual(0, actualReportData.LibraryBookSalesStatistics.ElementAt(0).TotalCollectionAccessBooks);
            Assert.AreEqual(0, actualReportData.LibraryBookSalesStatistics.ElementAt(0).TotalAnnualPackageBooks);
        }

        /// <summary>
        /// Scenario: Test GetLibraryBookSalesStatistics action method to get data.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void GetLibraryBookSalesStatisticsWhenNullResponseTest()
        {
            //Arrange
            var request = LibraryBookSalesStatisticsRequest();
            request.StartDate = DateTime.Now.AddDays(-365).Date;
            request.EndDate = DateTime.Now.Date;
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
            MockLibraryReportServiceProxy.Expect(x => x.GetLibraryBookSalesStatistics(null)).IgnoreArguments().Return(null);

            //Act
            var actual = _target.GetLibraryBookSalesStatistics(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            var response = actual.Data as JsonResponse;
            Assert.IsNotNull(response);
            Assert.IsFalse(response.Success);
            Assert.IsNull(response.Data);
            Assert.IsTrue(string.IsNullOrWhiteSpace(response.Message));
        }

        /// <summary>
        /// Scenario: Test SendLibraryBookSalesStatistics action method to send data with null request.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void SendLibraryBookSalesStatisticsWithNullRequestTest()
        {
            //Act
            var actual = _target.SendLibraryBookSalesStatistics(null);

            //Assert
            AssertValidationResponse(actual, "No record found. Please select other combination to see the report");
        }

        /// <summary>
        /// Scenario: Test SendLibraryBookSalesStatistics action method to send data with invalid start date in request.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void SendLibraryBookSalesStatisticsWithInvalidStartDateTest()
        {
            //Arrange
            var request = LibraryBookSalesStatisticsRequest();
            request.StartDate = DateTime.MinValue;

            //Act
            var actual = _target.SendLibraryBookSalesStatistics(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(false, actual.GetObject<bool>("Success"));
            Assert.IsTrue(actual.GetObject<string>("Message").IndexOf(TextResources.IncorrectDateErrorMessage, StringComparison.Ordinal) > -1);
        }

        /// <summary>
        /// Scenario: Test SendLibraryBookSalesStatistics action method to send data with future date.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void SendLibraryBookSalesStatisticsWithFutureDateTest()
        {
            //Arrange
            var request = LibraryBookSalesStatisticsRequest();
            request.EndDate = DateTime.Today.AddDays(1);

            //Act
            var actual = _target.SendLibraryBookSalesStatistics(request);

            //Assert
            AssertValidationResponse(actual, "Date must be less than current date");
        }

        /// <summary>
        /// Scenario: Test SendLibraryBookSalesStatistics action method to send data when start date grater than end date.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void SendLibraryBookSalesStatisticsWhenStartDateGraterThanEndDateTest()
        {
            //Arrange
            var request = LibraryBookSalesStatisticsRequest();
            request.EndDate = request.EndDate.AddMonths(-2);
            request.StartDate = request.EndDate.AddDays(1);

            //Act
            var actual = _target.SendLibraryBookSalesStatistics(request);

            //Assert
            AssertValidationResponse(actual, "Start date must be equal to or earlier than the end date.");
        }

        /// <summary>
        /// Scenario: Test SendLibraryBookSalesStatistics action method to send data when date range exceeded the max limit.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void SendLibraryBookSalesStatisticsWhenDateRangeExceededMaxLimitTest()
        {
            //Arrange
            var request = LibraryBookSalesStatisticsRequest();
            request.StartDate = request.StartDate.AddDays(-1);

            //Act
            var actual = _target.SendLibraryBookSalesStatistics(request);

            //Assert
            AssertValidationResponse(actual, "The date range difference should not be more than 1 year.");
        }

        /// <summary>
        /// Scenario: Test SendLibraryBookSalesStatistics action method to get data.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void SendLibraryBookSalesStatisticsTest()
        {
            //Arrange
            var request = LibraryBookSalesStatisticsRequest();
            request.StartDate = DateTime.Now.AddDays(-365).Date;
            request.EndDate = DateTime.Now.Date;
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
            MockLibraryReportServiceProxy.Expect(x => x.SendReportData(null)).IgnoreArguments();

            //Act
            var actual = _target.SendLibraryBookSalesStatistics(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            var response = actual.Data as JsonResponse;
            Assert.IsNotNull(response);
            Assert.IsTrue(response.Success);
            Assert.IsTrue(string.IsNullOrWhiteSpace(response.Message));
        }

		/// <summary>
		/// Scenario: Test LibraryReportExport action method to export report with null request.
		/// Expectation: Result should match with expectation.
		/// </summary>
		[TestMethod]
		public void SendLibraryBookTotalUsageReportExportWithNullRequestTest()
		{
			//Act
			var actual = _target.LibraryReportExport(null);

			//Assert
			Assert.IsNotNull(actual);
			Assert.AreEqual(false, actual.GetObject<bool>("Success"));
			Assert.IsTrue(actual.GetObject<string>("Message").IndexOf(TextResources.AdminReportNotFoundMessage, StringComparison.Ordinal) > -1);
		}

		/// <summary>
		/// Scenario: Test LibraryReportExport action method to export report with invalid start date in request.
		/// Expectation: Result should match with expectation.
		/// </summary>
		[TestMethod]
		public void SendLibraryBookTotalUsageReportExportWithInvalidStartDateTest()
		{
			//Arrange
			var request = LibraryReportRequestForTotalUsage();
			request.StartDate = DateTime.MinValue;

			//Act
			var actual = _target.LibraryReportExport(request);

			//Assert
			Assert.IsNotNull(actual);
			Assert.AreEqual(false, actual.GetObject<bool>("Success"));
			Assert.IsTrue(actual.GetObject<string>("Message").IndexOf(TextResources.IncorrectDateErrorMessage, StringComparison.Ordinal) > -1);
		}

		/// <summary>
		/// Scenario: Test LibraryReportExport action method to export report with future date.
		/// Expectation: Result should match with expectation.
		/// </summary>
		[TestMethod]
		public void SendLibraryBookTotalUsageReportExportWithFutureDateTest()
		{
			//Arrange
			var request = LibraryReportRequestForTotalUsage();
			request.EndDate = DateTime.Today.AddDays(1);

			//Act
			var actual = _target.LibraryReportExport(request);

			//Assert
			AssertValidationResponse(actual, "Date must be less than current date");
		}

		/// <summary>
		/// Scenario: Test LibraryReportExport action method to export report with start date earlier than end date.
		/// Expectation: Result should match with expectation.
		/// </summary>
		[TestMethod]
		public void SendLibraryBookTotalUsageReportExportWithStartDateEarlierThanEndDateTest()
		{
			//Arrange
			var request = LibraryReportRequestForTotalUsage();

			request.EndDate = request.EndDate.AddMonths(-2);
			request.StartDate = request.EndDate.AddDays(1);

			//Act
            var actual = _target.LibraryReportExport(request);

			//Assert
			AssertValidationResponse(actual, "Start date must be equal to or earlier than the end date.");
		}

		/// <summary>
		/// Scenario: Test LibraryReportExport action method to export report when date range exceeded the max limit.
		/// Expectation: Result should match with expectation.
		/// </summary>
		[TestMethod]
		public void SendLibraryBookTotalUsageReportExportWhenDateRangeExceededMaxLimitTest()
		{
			//Arrange
			var request = LibraryReportRequestForTotalUsage();
			request.StartDate = request.StartDate.AddDays(-1);

			//Act
			var actual = _target.LibraryReportExport(request);

			//Assert
			AssertValidationResponse(actual, "The date range difference should not be more than 1 year.");
		}

        /// <summary>
        /// Scenario: Test LibraryReportExport action method to export report.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void SendLibraryBookTotalUsageReportExportTest()
        {
            //Arrange
            var request = LibraryReportRequestForTotalUsage();
            request.StartDate = DateTime.Now.AddDays(-365).Date;
            request.EndDate = DateTime.Now.Date;
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
            MockLibraryReportServiceProxy.Expect(x => x.SendReportData(null)).IgnoreArguments();

            //Act
            var actual = _target.LibraryReportExport(request);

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
		/// Scenario: Test SendShopPurchases action method with null request.
		/// Expectation: Result should match with expectation.
		/// </summary>
		[TestMethod]
        public void SendShopPurchasesWithNullRequestTest()
        {
            //Act
            var actual = _target.SendShopPurchases(null);

            //Assert
            AssertValidationResponse(actual, "No record found. Please select other combination to see the report");
        }

        /// <summary>
        /// Scenario: Test SendShopPurchases action method with invalid start date in request.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void SendShopPurchasesWithInvalidStartDateTest()
        {
            //Arrange
            var request = LibraryShopPurchasesRequest();
            request.StartDate = DateTime.MinValue;

            //Act
            var actual = _target.SendShopPurchases(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(false, actual.GetObject<bool>("Success"));
            Assert.IsTrue(actual.GetObject<string>("Message").IndexOf(TextResources.IncorrectDateErrorMessage, StringComparison.Ordinal) > -1);
        }

        /// <summary>
        /// Scenario: Test SendShopPurchases action method to send data with future date.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void SendShopPurchasesWithFutureDateTest()
        {
            //Arrange
            var request = LibraryShopPurchasesRequest();
            request.EndDate = DateTime.Today.AddDays(1);

            //Act
            var actual = _target.SendShopPurchases(request);

            //Assert
            AssertValidationResponse(actual, "Date must be less than current date");
        }

        /// <summary>
        /// Scenario: Test SendShopPurchases action method to send data when start date grater than end date.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void SendShopPurchasesWhenStartDateGraterThanEndDateTest()
        {
            //Arrange
            var request = LibraryShopPurchasesRequest();
			request.EndDate = request.EndDate.AddMonths(-2);
            request.StartDate = request.EndDate.AddDays(1);

            //Act
            var actual = _target.SendShopPurchases(request);

            //Assert
            AssertValidationResponse(actual, "Start date must be equal to or earlier than the end date.");
        }

        /// <summary>
        /// Scenario: Test SendShopPurchases action method to send data when date range exceeded the max limit.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void SendShopPurchasesWhenDateRangeExceededMaxLimitTest()
        {
            //Arrange
            var request = LibraryShopPurchasesRequest();
            request.StartDate = request.StartDate.AddDays(-1);

            //Act
            var actual = _target.SendShopPurchases(request);

            //Assert
            AssertValidationResponse(actual, "The date range difference should not be more than 1 year.");
        }

        /// <summary>
        /// Scenario: Test SendShopPurchases action method to send shop purchases.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void SendSendShopPurchasesTest()
        {
            //Arrange
            var request = LibraryShopPurchasesRequest();
            request.StartDate = DateTime.Now.AddDays(-365).Date;
            request.EndDate = DateTime.Now.Date;
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
            MockLibraryReportServiceProxy.Expect(x => x.SendShopPurchases(null)).IgnoreArguments();

            //Act
            var actual = _target.SendShopPurchases(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            var response = actual.Data as JsonResponse;
            Assert.IsNotNull(response);
            Assert.IsTrue(response.Success);
            Assert.IsTrue(string.IsNullOrWhiteSpace(response.Message));
        }

        /// <summary>
        /// Scenario: Test GetPublications action method to get publication when no data found.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void GetPublicationsWhenNoDataFoundTest()
        {
            //Arrange
            var companyIds = new List<int> { 1, 2 };
            var publishers = new List<string> { "Kluwer", "Diversion" };
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
            MockPublisherAndPublicationListProviderServiceProxy.Expect(x => x.GetPublicationTitlesOfPublishers(null)).IgnoreArguments().Return(null);

            //Act
            var actual = _target.GetPublications(companyIds, publishers);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            Assert.IsFalse(Convert.ToBoolean(actual.Data, CultureInfo.InvariantCulture));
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
        /// Gets the library report request.
        /// </summary>
        /// <returns></returns>
        private static LibraryReportRequest GetLibraryReportRequest()
        {
            var request = new LibraryReportRequest
            {
                SubSiteId = 0,
                ApplicationId = 0,
                ReportPeriod = ReportPeriod.Quarter,
                ReportOption = SearchReportGroup.CurrentPeriod,
                StartDate = DateTime.Now.AddDays(-365).Date,
                EndDate = DateTime.Now.Date
            };
            request.CompanyIds.AddRange(new List<int> { 1, 2 });
            request.Publishers.AddRange(new List<string> { Publishers.First(), Publishers.Last() });
            request.PublicationTitles.AddRange(new List<string> { Publications.First().Key, Publications.Last().Key });
            return request;
        }

        /// <summary>
        /// Gets the report data response.
        /// </summary>
        /// <returns>
        /// Return the report data response.
        /// </returns>
        private static LI.Model.BusinessModel.Reports.LibraryReportData GetReportDataResponse()
        {
            var response = new LI.Model.BusinessModel.Reports.LibraryReportData();
            response.Charts.AddRange(new List<ChartData> {
                    new ChartData{Name = "2019-03", Count = 4824},
                    new ChartData{Name = "2019-04", Count = 512},
                    new ChartData{Name = "2020-01", Count = 24},
                    new ChartData{Name = "2020-02", Count = 214},
                    new ChartData{Name = "2020-03", Count = 524},
                });
            response.Years.AddRange(new List<string> { "2019-03", "2019-04", "2020-01", "2020-02", "2020-03" });
            return response;
        }

        /// <summary>
        /// Gets the library report data.
        /// </summary>
        /// <returns></returns>
        private static LibraryReportData GetLibraryReportData()
        {
            var libraryReportData = new LibraryReportData();
            libraryReportData.Applications.AddRange(Applications);
            libraryReportData.SubSiteInformation.AddRange(SubSiteInformation);
            libraryReportData.Publishers.AddRange(Publishers);
            libraryReportData.CustomerSegmentItems.AddRange(CustomerSegments);
            libraryReportData.Companies.AddRange(Companies);
            libraryReportData.CustomerSegmentUnitItems.AddRange(CustomerSegmentUnits);
            return libraryReportData;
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
        /// Gets the order types.
        /// </summary>
        /// <value>
        /// The order types.
        /// </value>
        private static ICollection<string> OrderTypes => new List<string> { "SHOPPING_PAGE", "DIGIBIEB_ACCESS_RIGHT_PAGE_ANNUAL_PACKAGE", "DIGIBIEB_ACCESS_RIGHT_PAGE", "DIGIBIEB_OVERVIEW_PAGE", "SHOPPING_PAGE_CREDIT", "DIGIBIEB_ACCESS_RIGHT_PAGE_All_IN" };

        /// <summary>
        /// Gets the shop purchases report request.
        /// </summary>
        /// <returns>The library report request</returns>
        private static LibraryReportRequest GetShopPurchasesReportRequest()
        {
            var request = new LibraryReportRequest
            {
                ReportPeriod = ReportPeriod.Quarter,
                ReportOption = SearchReportGroup.CurrentPeriod,
                StartDate = DateTime.Now.AddDays(-365).Date,
                EndDate = DateTime.Now.Date
            };
            request.CompanyIds.AddRange(new List<int> { 1, 2 });
            request.Publishers.AddRange(new List<string> { Publishers.First(), Publishers.Last() });
            request.PublicationTitles.AddRange(new List<string> { Publications.First().Key, Publications.Last().Key });
            request.OrderTypes.AddRange(new List<string> { OrderTypes.First(), OrderTypes.Last() });
            return request;
        }

        /// <summary>
        /// Library book sales statistics request.
        /// </summary>
        /// <returns>
        /// Returns Library book sales statistics report request
        /// </returns>
        private static LibraryBookSalesStatisticsReportRequest LibraryBookSalesStatisticsRequest()
        {
            var request = new LibraryBookSalesStatisticsReportRequest
            {
                StartDate = DateTime.Now.AddDays(-365).Date,
                EndDate = DateTime.Now.Date
            };
            request.CompanyIds.AddRange(new List<int> { 1, 2 });
            request.Publishers.AddRange(new List<string> { Publishers.First(), Publishers.Last() });
            request.PublicationTitles.AddRange(new List<string> { Publications.First().Key, Publications.Last().Key });
            return request;
        }

        /// <summary>
        /// Library book sales statistics report data.
        /// </summary>
        /// <returns>
        /// Returns Library book sales statistics report data
        /// </returns>
        private static LI.Model.BusinessModel.Reports.Library.LibraryBookSalesStatisticsData LibraryBookSalesStatisticsReportData()
        {
            var response = new LI.Model.BusinessModel.Reports.Library.LibraryBookSalesStatisticsData { TotalRecords = 2 };
            response.LibraryBookSalesStatistics.AddRange(new List<LI.Model.BusinessModel.Reports.Library.LibraryBookSalesStatistics> {
                    new LI.Model.BusinessModel.Reports.Library.LibraryBookSalesStatistics{ CompanyName = "Test company - 1", TotalLibraryConverterBooks = 1, TotalBooksPurchasedFromShop = 20, TotalAnnualPackageBooks = 0, TotalAllInBooks = 5, TotalCollectionAccessBooks = 0 },
                    new LI.Model.BusinessModel.Reports.Library.LibraryBookSalesStatistics{ CompanyName = "Test company - 2", TotalLibraryConverterBooks = 5, TotalBooksPurchasedFromShop = 10, TotalAnnualPackageBooks = 10, TotalAllInBooks = 15, TotalCollectionAccessBooks = 2 }
            });
            return response;
        }

        /// <summary>
        /// Libraries the report request for total usage.
        /// </summary>
        /// <returns>
        /// Returns Library report request
        /// </returns>
        private static LibraryReportRequest LibraryReportRequestForTotalUsage()
        {
            var request = new LibraryReportRequest
            {
                StartDate = DateTime.Now.AddDays(-365).Date,
                EndDate = DateTime.Now.Date,
                ApplicationId = 1,
                ReportPeriod = ReportPeriod.Week,
                SubSiteId = 1,
                ReportOption = SearchReportGroup.CurrentPeriod
            };
            request.CompanyIds.AddRange(new List<int> { 1, 2, 3 });
            request.Publishers.Add("Wolters Kluwer");
            request.PublicationTitles.Add("25 jaar Awb In eenheid en verscheidenheid - druk: 1 - 2019");
			return request;
		}

        /// <summary>
        /// Gets the library shop purchases request.
        /// </summary>
        /// <returns>
        /// Returns Library report request
        /// </returns>
        private static LibraryShopPurchaseReportRequest LibraryShopPurchasesRequest()
        {
            var request = new LibraryShopPurchaseReportRequest
			{
                StartDate = DateTime.Now.AddDays(-365).Date,
                EndDate = DateTime.Now.Date,
                ReportOption = SearchReportGroup.CurrentPeriod
            };
            request.CompanyIds.AddRange(new List<int> { 1, 2 });
            request.Publishers.AddRange(new List<string> { Publishers.First(), Publishers.Last() });
            request.PublicationTitles.AddRange(new List<string> { Publications.First().Key, Publications.Last().Key });
            return request;
        }

        #endregion
    }
}
