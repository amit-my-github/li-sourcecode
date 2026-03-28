using LI.Core.Common.Constants;
using LI.Core.Common.Constants.AcademicBookshop;
using LI.Core.Common.Constants.Report;
using LI.Core.Extensions;
using LI.Core.Security;
using LI.Model.BusinessModel.Company;
using LI.Model.BusinessModel.Reports.AcademicBookshop;
using LI.Web.Areas.Administrator.Controllers.Reports;
using LI.Web.Areas.Administrator.Models.Report;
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
using System.Web.Mvc;
using BookshopReportDataRequest = LI.Web.Areas.Administrator.Models.Report.BookshopReportDataRequest;
using BookshopReportResponse = LI.Web.Areas.Administrator.Models.Report.BookshopReportResponse;
using BookshopTeacherQuestionnaireReportRequest = LI.Web.Areas.Administrator.Models.Report.BookshopTeacherQuestionnaireReportRequest;
using BookshopTransactionReportRequest = LI.Web.Areas.Administrator.Models.Report.BookshopTransactionReportRequest;

namespace LI.Web.Test.Areas.Administrator.Controllers.Reports
{

    /// <summary>
    /// Bookshop report controller test class.
    /// </summary>
    /// <seealso cref="TestBase" />
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1001:TypesThatOwnDisposableFieldsShouldBeDisposable")]
    [TestClass]
    public class BookshopReportControllerTest : TestBase
    {

        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private BookshopReportController _target;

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
            _target = new BookshopReportController
            {
                DefaultCriteriaProviderService = MockDefaultCriteriaProviderServiceProxy,
                BookshopReportServiceProxy = MockBookshopReportServiceProxy,
                PublisherAndPublicationListProviderServiceProxy = MockPublisherAndPublicationListProviderServiceProxy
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
        /// Scenario: Test Index action
        /// Expectation: Result should not be null
        /// </summary>
        [TestMethod]
        public void IndexTest()
        {
            //Arrange
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
            MockDefaultCriteriaProviderServiceProxy.Expect(x => x.GetBookshopReportGeneralFilters()).Return(GetBookshopReportData());

            //Act
            var actual = _target.Index() as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var response = actual.Model as BookshopReportViewModel;
            Assert.IsNotNull(response);
        }

        /// <summary>
        /// Scenario: Test GetBookshopTransactionReportData action method to get data with null request.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void GetBookshopTransactionReportDataWithNullRequestTest()
        {
            //Act
            var actual = _target.GetBookshopTransactionReportData(null);

            //Assert
            ValidateResponse(actual, "No record found. Please select other combination to see the report");
        }

        /// <summary>
        /// Scenario: Test GetBookshopTransactionReportData action method to get data with invalid start date in request.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void GetBookshopTransactionReportDataWithInvalidStartDateTest()
        {
            //Arrange
            var request = BookshopReportRequest;
            request.StartDate = DateTime.MinValue;

            //Act
            var actual = _target.GetBookshopTransactionReportData(request);

            //Assert
            ValidateResponse(actual, "Start date or end date can not be an empty field.");
        }

        /// <summary>
        /// Scenario: Test GetBookshopTransactionReportData action method to get data for bookshop transaction report.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void GetBookshopTransactionReportDataTest()
        {
            //Arrange
            MockBookshopReportServiceProxy.Expect(x => x.GetReportData(null)).IgnoreArguments().Return(BookshopReportData);

            //Act
            var actual = _target.GetBookshopTransactionReportData(BookshopReportRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            var response = actual.Data as JsonResponse;
            Assert.IsNotNull(response);
            Assert.IsTrue(response.Success);
            Assert.IsNotNull(response.Data);
            var actualReportData = response.Data as Web.Areas.Administrator.ViewModel.Reports.BookshopTransactionReportResponse;
            Assert.IsNotNull(actualReportData);
            Assert.AreEqual(1, actualReportData.TotalRows);
            Assert.AreEqual(1, actualReportData.BookshopTransactionDetails.Count);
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
            ValidateResponse(actual, "No record found. Please select other combination to see the report");
        }

        /// <summary>
        /// Scenario: Test GetShopPurchasesReportData action method to get data with invalid start date in request.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void GetShopPurchasesReportDataWithInvalidStartDateTest()
        {
            //Arrange
            var request = GetBookshopReportRequest();
            request.StartDate = DateTime.MinValue;

            //Act
            var actual = _target.GetShopPurchasesReportData(request);

            //Assert
            ValidateResponse(actual, "Start date or end date can not be an empty field.");
        }

        /// <summary>
        /// Scenario: Test GetShopPurchasesReportData action method to get data with future date.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void GetShopPurchasesReportDataWithFutureDateTest()
        {
            //Arrange
            var request = GetBookshopReportRequest();
            request.EndDate = DateTime.Today.AddDays(1);

            //Act
            var actual = _target.GetShopPurchasesReportData(request);

            //Assert
            ValidateResponse(actual, "Date must be less than current date");
        }

        /// <summary>
        /// Scenario: Test GetShopPurchasesReportData action method to get data with start date earlier than end date.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void GetShopPurchasesReportDataWithStartDateEarlierThanEndDateTest()
        {
            //Arrange
            var request = GetBookshopReportRequest();
            request.EndDate = request.EndDate.AddMonths(-2);
            request.StartDate = request.EndDate.AddDays(1);

            //Act
            var actual = _target.GetShopPurchasesReportData(request);

            //Assert
            ValidateResponse(actual, "Start date must be equal to or earlier than the end date.");
        }

        /// <summary>
        /// Scenario: Test GetShopPurchasesReportData action method to get data when date range exceeded the max limit.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void GetShopPurchasesReportDataWhenDateRangeExceededMaxLimitTest()
        {
            //Arrange
            var request = GetBookshopReportRequest();
            request.StartDate = request.StartDate.AddDays(-1);

            //Act
            var actual = _target.GetShopPurchasesReportData(request);

            //Assert
            ValidateResponse(actual, "The date range difference should not be more than 1 year.");
        }

        /// <summary>
        /// Scenario: Test GetShopPurchasesReportData action method to get data.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void GetShopPurchasesReportDataTest()
        {
            //Arrange
            var request = GetBookshopReportRequest();
            request.StartDate = new DateTime(2019, 09, 01, 0, 0, 0, DateTimeKind.Unspecified);
            request.EndDate = new DateTime(2020, 08, 31, 0, 0, 0, DateTimeKind.Unspecified);
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
            MockBookshopReportServiceProxy.Expect(x => x.GetShopPurchasesChart(null)).IgnoreArguments().Return(GetReportDataResponse());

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
            var actualReportData = response.Data as BookshopReportResponse;
            Assert.IsNotNull(actualReportData);
            Assert.IsTrue(actualReportData.Charts.HasItem());
            Assert.IsTrue(!actualReportData.PreviousYearChartData.HasItem());
            Assert.IsTrue(actualReportData.Years.HasItem());
        }

        /// <summary>
        /// Scenario: Test GetShopEarningReportData action method to get data with null request.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void GetShopEarningReportDataWithNullRequestTest()
        {
            //Act
            var actual = _target.GetShopEarningReportData(null);

            //Assert
            ValidateResponse(actual, "No record found. Please select other combination to see the report");
        }

        /// <summary>
        /// Scenario: Test GetShopEarningReportData action method to get data with invalid start date in request.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void GetShopEarningReportDataWithInvalidStartDateTest()
        {
            //Arrange
            var request = GetBookshopReportRequest();
            request.StartDate = DateTime.MinValue;

            //Act
            var actual = _target.GetShopEarningReportData(request);

            //Assert
            ValidateResponse(actual, "Start date or end date can not be an empty field.");
        }

        /// <summary>
        /// Scenario: Test GetShopEarningReportData action method to get data with future date.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void GetShopEarningReportDataWithFutureDateTest()
        {
            //Arrange
            var request = GetBookshopReportRequest();
            request.EndDate = DateTime.Today.AddDays(1);

            //Act
            var actual = _target.GetShopEarningReportData(request);

            //Assert
            ValidateResponse(actual, "Date must be less than current date");
        }

        /// <summary>
        /// Scenario: Test GetShopEarningReportData action method to get data with start date earlier than end date.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void GetShopEarningReportDataWithStartDateEarlierThanEndDateTest()
        {
            //Arrange
            var request = GetBookshopReportRequest();
            request.EndDate = request.EndDate.AddMonths(-2);
            request.StartDate = request.EndDate.AddDays(1);

            //Act
            var actual = _target.GetShopEarningReportData(request);

            //Assert
            ValidateResponse(actual, "Start date must be equal to or earlier than the end date.");
        }

        /// <summary>
        /// Scenario: Test GetShopEarningReportData action method to get data when date range exceeded the max limit.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void GetShopEarningReportDataWhenDateRangeExceededMaxLimitTest()
        {
            //Arrange
            var request = GetBookshopReportRequest();
            request.StartDate = request.StartDate.AddDays(-1);

            //Act
            var actual = _target.GetShopEarningReportData(request);

            //Assert
            ValidateResponse(actual, "The date range difference should not be more than 1 year.");
        }

        /// <summary>
        /// Scenario: Test GetShopEarningReportData action method to get data.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void GetShopEarningReportDataTest()
        {
            //Arrange
            var request = GetBookshopReportRequest();
            request.StartDate = new DateTime(2019, 09, 01, 0, 0, 0, DateTimeKind.Unspecified);
            request.EndDate = new DateTime(2020, 08, 31, 0, 0, 0, DateTimeKind.Unspecified);
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
            MockBookshopReportServiceProxy.Expect(x => x.GetShopEarningChart(null)).IgnoreArguments().Return(GetReportDataResponse());

            //Act
            var actual = _target.GetShopEarningReportData(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            var response = actual.Data as JsonResponse;
            Assert.IsNotNull(response);
            Assert.IsTrue(response.Success);
            Assert.IsNotNull(response.Data);
            Assert.IsTrue(string.IsNullOrWhiteSpace(response.Message));
            var actualReportData = response.Data as BookshopReportResponse;
            Assert.IsNotNull(actualReportData);
            Assert.IsTrue(actualReportData.Charts.HasItem());
            Assert.IsTrue(!actualReportData.PreviousYearChartData.HasItem());
            Assert.IsTrue(actualReportData.Years.HasItem());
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
            ValidateResponse(actual, "No record found. Please select other combination to see the report");
        }

        /// <summary>
        /// Scenario: Test SendReportData action method to get data with invalid start date in request.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void SendReportDataWithInvalidStartDateTest()
        {
            //Arrange
            var request = BookshopReportRequest;
            request.StartDate = DateTime.MinValue;

            //Act
            var actual = _target.SendReportData(request);

            //Assert
            ValidateResponse(actual, "Start date or end date can not be an empty field.");
        }

        /// <summary>
        /// Scenario: Test SendReportData action method to get data with future date.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void SendReportDataWithFutureDateTest()
        {
            //Arrange
            var request = BookshopReportRequest;
            request.EndDate = DateTime.Today.AddDays(1);

            //Act
            var actual = _target.SendReportData(request);

            //Assert
            ValidateResponse(actual, "Date must be less than current date");
        }

        /// <summary>
        /// Scenario: Test SendReportData action method to get data with start date earlier than end date.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void SendReportDataWithStartDateEarlierThanEndDateTest()
        {
            //Arrange
            var request = BookshopReportRequest;
            request.EndDate = request.EndDate.AddMonths(-2);
            request.StartDate = request.EndDate.AddDays(1);

            //Act
            var actual = _target.SendReportData(request);

            //Assert
            ValidateResponse(actual, "Start date must be equal to or earlier than the end date.");
        }

        /// <summary>
        /// Scenario: Test SendReportData action method to get data when date range exceeded the max limit.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void SendReportDataWhenDateRangeExceededMaxLimitTest()
        {
            //Arrange
            var request = BookshopReportRequest;
            request.StartDate = request.StartDate.AddDays(-1);

            //Act
            var actual = _target.SendReportData(request);

            //Assert
            ValidateResponse(actual, "The date range difference should not be more than 1 year.");
        }

        /// <summary>
        /// Scenario: Test GetBookshopTransactionReportData action method to get data for bookshop transaction report.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void SendReportDataTest()
        {
            //Arrange
            MockBookshopReportServiceProxy.Expect(x => x.SendChartData(null)).IgnoreArguments();

            //Act
            var actual = _target.SendReportData(BookshopReportRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            var response = actual.Data as JsonResponse;
            Assert.IsNotNull(response);
            Assert.IsTrue(response.Success);
        }

        /// <summary>
        /// Scenario: Test SendBookshopReportData action method to get data with null request.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void SendBookshopReportDataWithNullRequestTest()
        {
            //Act
            var actual = _target.SendBookshopReportData(null, DataValidator.GetHash(BookshopReportType.ShopPurchase));

            //Assert
            ValidateResponse(actual, "No record found. Please select other combination to see the report");
        }

        /// <summary>
        /// Scenario: Test SendBookshopReportData action method to get data with invalid start date in request.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void SendBookshopReportDataWithInvalidStartDateTest()
        {
            //Arrange
            var request = GetBookshopReportRequest();
            request.StartDate = DateTime.MinValue;

            //Act
            var actual = _target.SendBookshopReportData(request, DataValidator.GetHash(BookshopReportType.ShopPurchase));

            //Assert
            ValidateResponse(actual, "Start date or end date can not be an empty field.");
        }

        /// <summary>
        /// Scenario: Test SendBookshopReportData action method to get data with future date.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void SendBookshopReportDataWithFutureDateTest()
        {
            //Arrange
            var request = GetBookshopReportRequest();
            request.EndDate = DateTime.Today.AddDays(1);

            //Act
            var actual = _target.SendBookshopReportData(request, DataValidator.GetHash(BookshopReportType.ShopPurchase));

            //Assert
            ValidateResponse(actual, "Date must be less than current date");
        }

        /// <summary>
        /// Scenario: Test SendBookshopReportData action method to get data with start date earlier than end date.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void SendBookshopReportDataWithStartDateEarlierThanEndDateTest()
        {
            //Arrange
            var request = GetBookshopReportRequest();
            request.EndDate = request.EndDate.AddMonths(-2);
            request.StartDate = request.EndDate.AddDays(1);

            //Act
            var actual = _target.SendBookshopReportData(request, DataValidator.GetHash(BookshopReportType.ShopPurchase));

            //Assert
            ValidateResponse(actual, "Start date must be equal to or earlier than the end date.");
        }

        /// <summary>
        /// Scenario: Test SendBookshopReportData action method to get data when date range exceeded the max limit.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void SendBookshopReportDataWhenDateRangeExceededMaxLimitTest()
        {
            //Arrange
            var request = GetBookshopReportRequest();
            request.StartDate = request.StartDate.AddDays(-1);

            //Act
            var actual = _target.SendBookshopReportData(request, DataValidator.GetHash(BookshopReportType.ShopPurchase));

            //Assert
            ValidateResponse(actual, "The date range difference should not be more than 1 year.");
        }

        /// <summary>
        /// Scenario: Test SendBookshopReportData action method to send data for bookshop purchase report.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void SendBookshopReportData()
        {
            //Arrange
            var request = GetBookshopReportRequest();
            MockBookshopReportServiceProxy.Expect(x => x.SendBookshopReportData(null)).IgnoreArguments();

            //Act
            var actual = _target.SendBookshopReportData(request, DataValidator.GetHash(BookshopReportType.ShopPurchase));

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            var response = actual.Data as JsonResponse;
            Assert.IsNotNull(response);
            Assert.IsTrue(response.Success);
        }

        /// <summary>
        /// Scenario: Test method to save bookshop report export schedule with invalid report code.
        /// Expectation: Result should not be null and response as expected.
        /// </summary>
        [TestMethod]
        public void SendBookshopReportDataInvalidReportCodeTest()
        {
            // Act
            var request = GetBookshopReportRequest();
            request.ReportType = BookshopReportType.ShopTransaction;
            var actual = _target.SendBookshopReportData(request, DataValidator.GetHash(BookshopReportType.ShopPurchase));

            // Assert
            Assert.IsNotNull(actual);
            ValidateResponse(actual, TextResources.InvalidRequestMessage);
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
        /// Validates the validation response.
        /// </summary>
        /// <param name="actual">The actual.</param>
        /// <param name="expectedMessage">The expected message.</param>
        private static void ValidateResponse(JsonResult actual, string expectedMessage)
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
        /// Scenario: Test GetPublications action method to get publication without any publication title.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void GetPublicationsWhenPublicationTitleNullTest()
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
            var publicationTitles = actual.Data as IEnumerable<AutoCompleteSuggestion>;
            Assert.IsNull(publicationTitles);
        }

        /// <summary>
        /// Scenario: Test GetTeacherQuestionnaireReportData action method to get data with null request.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void GetTeacherQuestionnaireReportDataWithNullRequestTest()
        {
            //Act
            var actual = _target.GetTeacherQuestionnaireReportData(null);

            //Assert
            ValidateResponse(actual, "No record found. Please select other combination to see the report");
        }

        /// <summary>
        /// Scenario: Test GetTeacherQuestionnaireReportData action method to get data with invalid start date in request.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void GetTeacherQuestionnaireReportDataWithInvalidStartDateTest()
        {
            //Arrange
            var request = BookshopTeacherQuestionnaireReportRequest;
            request.StartDate = DateTime.MinValue;

            //Act
            var actual = _target.GetTeacherQuestionnaireReportData(request);

            //Assert
            ValidateResponse(actual, "Start date or end date can not be an empty field.");
        }

        /// <summary>
        /// Scenario: Test GetTeacherQuestionnaireReportData action method to get data for bookshop teacher questionnaire report.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void GetTeacherQuestionnaireReportDataTest()
        {
            //Arrange
            MockBookshopReportServiceProxy.Expect(x => x.GetTeacherQuestionnaireReportData(null)).IgnoreArguments().Return(BookshopQuestionnaireReportData);

            //Act
            var actual = _target.GetTeacherQuestionnaireReportData(BookshopTeacherQuestionnaireReportRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            var response = actual.Data as JsonResponse;
            Assert.IsNotNull(response);
            Assert.IsTrue(response.Success);
            Assert.IsNotNull(response.Data);
            var actualReportData = response.Data as BookshopQuestionnaireReportData;
            Assert.IsNotNull(actualReportData);
            Assert.AreEqual(1, actualReportData.TotalRows);
            Assert.AreEqual(1, actualReportData.BookshopTeacherQuestionnaireDetails.Count);
        }

        /// <summary>
        /// Scenario: Test SendTeacherQuestionnaireReportData action method to get data with null request.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void SendTeacherQuestionnaireReportDataWithNullRequestTest()
        {
            //Act
            var actual = _target.SendTeacherQuestionnaireReportData(null);

            //Assert
            ValidateResponse(actual, "No record found. Please select other combination to see the report");
        }

        /// <summary>
        /// Scenario: Test SendTeacherQuestionnaireReportData action method to get data with invalid start date in request.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void SendTeacherQuestionnaireReportDataWithInvalidStartDateTest()
        {
            //Arrange
            var request = BookshopTeacherQuestionnaireReportRequest;
            request.StartDate = DateTime.MinValue;

            //Act
            var actual = _target.SendTeacherQuestionnaireReportData(request);

            //Assert
            ValidateResponse(actual, "Start date or end date can not be an empty field.");
        }

        /// <summary>
        /// Scenario: Test GetBookshopTransactionReportData action method to get data for bookshop teacher questionnaire report.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void SendTeacherQuestionnaireReportDataTest()
        {
            //Arrange
            MockBookshopReportServiceProxy.Expect(x => x.SendTeacherQuestionnaireReportData(null)).IgnoreArguments();

            //Act
            var actual = _target.SendTeacherQuestionnaireReportData(BookshopTeacherQuestionnaireReportRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            var response = actual.Data as JsonResponse;
            Assert.IsNotNull(response);
            Assert.IsTrue(response.Success);
        }

        /// <summary>
        /// Saves the transaction report export schedule null test.
        /// </summary>
        [TestMethod]
        public void SaveTransactionReportExportScheduleNullTest()
        {
            // Act
            var actual = _target.SaveTransactionReportExportSchedule(null, DataValidator.GetHash(BookshopReportType.ShopTransaction)) as JsonResult;

            // Assert
            Assert.IsNotNull(actual);
            var response = actual.Data as JsonResponse;
            Assert.IsNull(response.Data);
        }

        /// <summary>
        /// Saves the transaction report export schedule invalid report code test.
        /// </summary>
        [TestMethod]
        public void SaveTransactionReportExportScheduleInvalidReportCodeTest()
        {
            // Act
            var actual = _target.SaveTransactionReportExportSchedule(ReportExportScheduleDetailsWithInvalidReportCode, DataValidator.GetHash(BookshopReportType.ShopTransaction)) as JsonResult;

            // Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(TextResources.InvalidRequestMessage, actual.GetObject<string>("response"));
        }

        /// <summary>
        /// Scenario: Test method to save export report schedule.
        /// Expectation: Result should not be null and response as expected.
        /// </summary>
        [TestMethod]
        public void SaveTransactionReportExportScheduleWithInvalidEmailTest()
        {
            // Act
            var actual = _target.SaveTransactionReportExportSchedule(ReportExportScheduleDetailsWithInvalidEmail, DataValidator.GetHash(BookshopReportType.ShopTransaction)) as JsonResult;

            // Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(TextResources.SearchResultsEmailSearchResultsEmailIsValidation, actual.GetObject<string>("response"));
        }

        /// <summary>
        /// Scenario: Test method to save shop transaction report export schedule.
        /// Expectation: Result should not be null and response as expected.
        /// </summary>
        [TestMethod]
        public void SaveTransactionReportExportScheduleTest()
        {
            //Arrange
            SessionManager.UserRoles = new List<string>(new[] { UserRole.CompanyAdministrator });
            long scheduleId = 1;
            MockBookshopReportServiceProxy.Expect(x => x.SaveTransactionReportExportSchedule(null)).IgnoreArguments().Return(1);

            // Act
            var actual = _target.SaveTransactionReportExportSchedule(ReportExportScheduleDetails, DataValidator.GetHash(BookshopReportType.ShopTransaction)) as JsonResult;

            // Assert
            Assert.IsNotNull(actual);
            var response = actual.Data as JsonResponse;
            Assert.AreEqual(scheduleId, response.Data);
        }

        /// <summary>
        /// Scenario: Test method to get shop transaction report export schedule.
        /// Expectation: Result should not be null and response as expected.
        /// </summary>
        [TestMethod]
        public void GetShopTransactionReportExportSchedulesTest()
        {
            //Arrange
            SessionManager.UserRoles = new List<string>(new[] { UserRole.CompanyAdministrator });
            MockBookshopReportServiceProxy.Expect(x => x.GetShopTransactionReportExportSchedules(1, null, UserRole.LegalIntelligenceAdministrator)).IgnoreArguments().Return(GetShopTransactionReportExportSchedulesData);

            //Act
            var actual = _target.GetShopTransactionReportExportSchedules(BookshopReportType.ShopTransaction, DataValidator.GetHash(BookshopReportType.ShopTransaction));

            //Assert
            Assert.IsNotNull(actual);
            var response = actual.Data as JsonResponse;
            Assert.IsNotNull(response);
            var data = response.Data as ICollection<LI.Model.BusinessModel.Reports.ReportExportScheduleData<LI.Model.BusinessModel.Reports.AcademicBookshop.BookshopTransactionReportResponse>>;
            Assert.AreEqual("Schedule-1", data.ElementAt(0).Name);
        }

        /// <summary>
        /// Scenario: Test method to get shop transaction report export schedule data.
        /// Expectation: Result should not be null and response as expected.
        /// </summary>
        [TestMethod]
        public void GetShopTransactionReportExportSchedulesNullTest()
        {
            //Act
            var actual = _target.GetShopTransactionReportExportSchedules(null, DataValidator.GetHash(BookshopReportType.ShopTransaction));

            //Assert
            Assert.IsNotNull(actual);
            var response = actual.Data as JsonResponse;
            Assert.IsNull(response.Data);
        }

        /// <summary>
        /// Scenario: Test method to get shop transaction report export schedule data with invalid report code.
        /// Expectation: Result should not be null and response as expected.
        /// </summary>
        [TestMethod]
        public void GetShopTransactionReportExportSchedulesInvalidReportCodeTest()
        {
            //Act
            var actual = _target.GetShopTransactionReportExportSchedules(BookshopReportType.ShopPurchase, DataValidator.GetHash(BookshopReportType.ShopTransaction));

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(TextResources.InvalidRequestMessage, actual.GetObject<string>("response"));
        }

        /// <summary>
        /// Scenario: Test method to get export schedule data.
        /// Expectation: Result should not be null and response as expected.
        /// </summary>
        [TestMethod]
        public void GetExportSchedulesTest()
        {
            //Arrange
            SessionManager.UserRoles = new List<string>(new[] { UserRole.CompanyAdministrator });
            MockBookshopReportServiceProxy.Expect(x => x.GetExportSchedules(1, null, UserRole.LegalIntelligenceAdministrator)).IgnoreArguments().Return(GetReportExportSchedulesData);

            //Act
            var actual = _target.GetExportSchedules(BookshopReportType.ShopPurchase, DataValidator.GetHash(BookshopReportType.ShopPurchase));

            //Assert
            Assert.IsNotNull(actual);
            var response = actual.Data as JsonResponse;
            Assert.IsNotNull(response);
            var data = response.Data as ICollection<LI.Model.BusinessModel.Reports.ReportExportScheduleData<BookshopReportScheduleResponse>>;
            Assert.AreEqual("Schedule-1", data.ElementAt(0).Name);
        }

        /// <summary>
        /// Scenario: Test method to get export schedule data.
        /// Expectation: Result should not be null and response as expected.
        /// </summary>
        [TestMethod]
        public void GetExportSchedulesNullTest()
        {
            //Arrange
            SessionManager.UserRoles = new List<string>(new[] { UserRole.CompanyAdministrator });

            //Act
            var actual = _target.GetExportSchedules(null, DataValidator.GetHash(BookshopReportType.ShopPurchase));

            //Assert
            Assert.IsNotNull(actual);
            var response = actual.Data as JsonResponse;
            Assert.IsNull(response.Data);
        }

        /// <summary>
        /// Scenario: Test method to get export schedule data with invalid report code.
        /// Expectation: Result should not be null and response as expected.
        /// </summary>
        [TestMethod]
        public void GetExportSchedulesInvalidReportCodeTest()
        {
            //Arrange
            SessionManager.UserRoles = new List<string>(new[] { UserRole.CompanyAdministrator });

            //Act
            var actual = _target.GetExportSchedules(BookshopReportType.ShopTransaction, DataValidator.GetHash(BookshopReportType.ShopPurchase));

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(TextResources.InvalidRequestMessage, actual.GetObject<string>("response"));
        }

        /// <summary>
        /// Scenario: Test method to save bookshop report export schedule.
        /// Expectation: Result should not be null and response as expected.
        /// </summary>
        [TestMethod]
        public void SaveBookshopReportExportScheduleNullTest()
        {
            //Arrange
            SessionManager.UserRoles = new List<string>(new[] { UserRole.CompanyAdministrator });

            // Act
            var actual = _target.SaveReportExportSchedule(null, DataValidator.GetHash(BookshopReportType.ShopPurchase)) as JsonResult;

            // Assert
            Assert.IsNotNull(actual);
            var response = actual.Data as JsonResponse;
            Assert.IsNull(response.Data);
        }

        /// <summary>
        /// Scenario: Test method to save bookshop report export schedule with invalid report code.
        /// Expectation: Result should not be null and response as expected.
        /// </summary>
        [TestMethod]
        public void SaveBookshopReportExportScheduleInvalidReportCodeTest()
        {
            // Act
            var actual = _target.SaveReportExportSchedule(BookshopReportExportScheduleDetailsWithInvalidReportCode, DataValidator.GetHash(BookshopReportType.ShopPurchase)) as JsonResult;

            // Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(TextResources.InvalidRequestMessage, actual.GetObject<string>("response"));
        }

        /// <summary>
        /// Scenario: Test method to save bookshop report export schedule.
        /// Expectation: Result should not be null and response as expected.
        /// </summary>
        [TestMethod]
        public void SaveBookshopReportExportScheduleWithInvalidEmailTest()
        {
            //Arrange
            SessionManager.UserRoles = new List<string>(new[] { UserRole.CompanyAdministrator });
            // Act
            var actual = _target.SaveReportExportSchedule(BookshopReportExportScheduleDetailsWithInvalidEmail, DataValidator.GetHash(BookshopReportType.ShopPurchase)) as JsonResult;

            // Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(TextResources.SearchResultsEmailSearchResultsEmailIsValidation, actual.GetObject<string>("response"));
        }

        /// <summary>
        /// Scenario: Test method to save bookshop report export schedule.
        /// Expectation: Result should not be null and response as expected.
        /// </summary>
        [TestMethod]
        public void SaveBookshopReportExportScheduleTest()
        {
            //Arrange
            SessionManager.UserRoles = new List<string>(new[] { UserRole.CompanyAdministrator });
            long scheduleId = 1;

            MockBookshopReportServiceProxy.Expect(x => x.SaveExportSchedule(null)).IgnoreArguments().Return(1);

            // Act
            var actual = _target.SaveReportExportSchedule(BookshopReportExportScheduleDetails, DataValidator.GetHash(BookshopReportType.ShopPurchase)) as JsonResult;

            // Assert
            Assert.IsNotNull(actual);
            var response = actual.Data as JsonResponse;
            Assert.AreEqual(scheduleId, response.Data);
        }

        /// <summary>
        /// Scenario: Test method to save bookshop  teacher questionnaire report export schedule.
        /// Expectation: Result should not be null and response as expected.
        /// </summary>
        [TestMethod]
        public void SaveBookTeacherQuestionnaireReportExportScheduleTest()
        {
            //Arrange
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
            long scheduleId = 1;
            MockBookshopReportServiceProxy.Expect(x => x.SaveBookTeacherQuestionnaireReportExportSchedule(null)).IgnoreArguments().Return(1);

            // Act
            var actual = _target.SaveBookTeacherQuestionnaireReportExportSchedule(BookshopTeacherQuestionnaireReportExportScheduleDetails, DataValidator.GetHash(BookshopReportType.TeacherQuestionnaire)) as JsonResult;

            // Assert
            Assert.IsNotNull(actual);
            var response = actual.Data as JsonResponse;
            Assert.AreEqual(scheduleId, response.Data);
        }


        /// <summary>
        /// Scenario: Test method to save bookshop  teacher questionnaire report export schedule.
        /// Expectation: Result should not be null and response as expected.
        /// </summary>
        [TestMethod]
        public void SaveBookshopTeacherQuestionnaireReportExportScheduleWithInvalidEmailTest()
        {
            // Act
            var actual = _target.SaveBookTeacherQuestionnaireReportExportSchedule(BookshopTeacherQuestionnaireReportExportScheduleDetailsWithInvalidEmail, DataValidator.GetHash(BookshopReportType.TeacherQuestionnaire)) as JsonResult;

            // Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(TextResources.SearchResultsEmailSearchResultsEmailIsValidation, actual.GetObject<string>("response"));
        }

        /// <summary>
        /// Scenario: Test method to save bookshop  teacher questionnaire report export schedule with invalid report code.
        /// Expectation: Result should not be null and response as expected.
        /// </summary>
        [TestMethod]
        public void SaveBookshopTeacherQuestionnaireReportExportScheduleInvalidReportCodeTest()
        {
            // Act
            var actual = _target.SaveBookTeacherQuestionnaireReportExportSchedule(BookshopReportTeacherQuestionnaireExportScheduleDetailsWithInvalidReportCode, DataValidator.GetHash(BookshopReportType.TeacherQuestionnaire)) as JsonResult;

            // Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(TextResources.InvalidRequestMessage, actual.GetObject<string>("response"));
        }

        /// <summary>
        /// Scenario: Test method to save bookshop teacher questionnaire report export schedule.
        /// Expectation: Result should not be null and response as expected.
        /// </summary>
        [TestMethod]
        public void SaveBookshopTeacherQuestionnaireReportExportScheduleNullTest()
        {
            // Act
            var actual = _target.SaveBookTeacherQuestionnaireReportExportSchedule(null, DataValidator.GetHash(BookshopReportType.TeacherQuestionnaire)) as JsonResult;

            // Assert
            Assert.IsNotNull(actual);
            var response = actual.Data as JsonResponse;
            Assert.IsNull(response.Data);
        }

        /// <summary>
        /// Scenario: Test method to get export  teacher questionnaire schedule data with invalid report code.
        /// Expectation: Result should not be null and response as expected.
        /// </summary>
        [TestMethod]
        public void GetExportTeacherQuestionnaireSchedulesInvalidReportCodeTest()
        {
            //Act
            var actual = _target.GetTeacherQuestionnaireReportExportSchedules(BookshopReportType.ShopPurchase, DataValidator.GetHash(BookshopReportType.TeacherQuestionnaire));

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(TextResources.InvalidRequestMessage, actual.GetObject<string>("response"));
        }

        /// <summary>
        /// Scenario: Test method to get export  teacher questionnaire schedule data.
        /// Expectation: Result should not be null and response as expected.
        /// </summary>
        [TestMethod]
        public void GetExportTeacherQuestionnaireSchedulesNullTest()
        {
            //Act
            var actual = _target.GetTeacherQuestionnaireReportExportSchedules(null, DataValidator.GetHash(BookshopReportType.TeacherQuestionnaire));

            //Assert
            Assert.IsNotNull(actual);
            var response = actual.Data as JsonResponse;
            Assert.IsNull(response.Data);
        }

        /// <summary>
        /// Scenario: Test method to get export  teacher questionnaire schedule data.
        /// Expectation: Result should not be null and response as expected.
        /// </summary>
        [TestMethod]
        public void GetExportTeacherQuestionnaireSchedulesTest()
        {
            //Arrange
            SessionManager.UserRoles = new List<string>(new[] { UserRole.CompanyAdministrator });
            MockBookshopReportServiceProxy.Expect(x => x.GetTeacherQuestionnaireReportExportSchedules(1, null, UserRole.LegalIntelligenceAdministrator)).IgnoreArguments().Return(GetReportTeacherQuestionnaireExportSchedulesData);

            //Act
            var actual = _target.GetTeacherQuestionnaireReportExportSchedules(BookshopReportType.TeacherQuestionnaire, DataValidator.GetHash(BookshopReportType.TeacherQuestionnaire));

            //Assert
            Assert.IsNotNull(actual);
            var response = actual.Data as JsonResponse;
            Assert.IsNotNull(response);
            var data = response.Data as ICollection<LI.Model.BusinessModel.Reports.ReportExportScheduleData<BookshopTeacherQuestionnaireReportResponse>>;
            Assert.AreEqual("Schedule-1", data.ElementAt(0).Name);
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the bookshop report request.
        /// </summary>
        /// <value>
        /// The bookshop report request.
        /// </value>
        private static BookshopTransactionReportRequest BookshopReportRequest
        {
            get
            {
                return new BookshopTransactionReportRequest
                {
                    PageSize = 20,
                    StartOffset = 0,
                    StartDate = new DateTime(2021, 05, 12, 0, 0, 0, DateTimeKind.Unspecified),
                    EndDate = new DateTime(2022, 05, 12, 0, 0, 0, DateTimeKind.Unspecified)
                };
            }
        }

        /// <summary>
        /// Gets the bookshop report data.
        /// </summary>
        /// <value>
        /// The bookshop report data.
        /// </value>
        private static BookshopReportData BookshopReportData
        {
            get
            {
                var bookshopReportData = new BookshopReportData
                {
                    TotalRows = 1
                };
                var shopTransactionDetails = new LI.Model.BusinessModel.Reports.AcademicBookshop.BookshopTransactionDetails
                {
                    CompanyName = "p company",
                    UserId = 1153,
                    CustomerOrderReference = "NL00020551",
                    EmailAddress = "pd@pcompany.comx",
                    FullName = "Pankti dave",
                    FormattedOrderDate = "04/05/2022",
                    OrderStatus = BookshopOrderStatus.Pending,
                    OrderTotal = "322.26m",
                    Isbn = "NPTCABSRT-OU",
                    BookTitle = "Tekst & Commentaar Aanbestedingsrecht",
                    BookPrice = "38.26m",
                    Publisher = "Wolters Kluwer"
                };
                bookshopReportData.BookshopTransactionDetails.Add(shopTransactionDetails);
                return bookshopReportData;
            }
        }

        /// <summary>
        /// Gets the shop purchases report request.
        /// </summary>
        /// <returns>The bookshop report request</returns>
        private static BookshopReportDataRequest GetBookshopReportRequest()
        {
            var request = new BookshopReportDataRequest
            {
                ReportPeriod = ReportPeriod.Week,
                ReportOption = SearchReportGroup.CurrentPeriod,
                StartDate = DateTime.Now.AddDays(-365).Date,
                EndDate = DateTime.Now.Date,
                ReportType = BookshopReportType.ShopPurchase
            };
            request.CompanyIds.AddRange(new List<int> { 1, 2 });
            request.Publishers.AddRange(new List<string> { Publishers.First(), Publishers.Last() });
            return request;
        }

        /// <summary>
        /// Gets the publishers.
        /// </summary>
        /// <value>
        /// The publishers.
        /// </value>
        private static ICollection<string> Publishers => new List<string> { "Kluwer", "Diversion", "BJU", "CROW", "Bibis" };

        /// <summary>
        /// Gets the report data response.
        /// </summary>
        /// <returns>
        /// Return the report data response.
        /// </returns>
        private static LI.Model.BusinessModel.Reports.AcademicBookshop.BookshopReportResponse GetReportDataResponse()
        {
            var response = new LI.Model.BusinessModel.Reports.AcademicBookshop.BookshopReportResponse();
            response.Charts.AddRange(new List<BookshopChartData> {
                new BookshopChartData{Name = "2019-03", Count = 4824},
                new BookshopChartData{Name = "2019-04", Count = 512},
                new BookshopChartData{Name = "2020-01", Count = 24},
                new BookshopChartData{Name = "2020-02", Count = 214},
                new BookshopChartData{Name = "2020-03", Count = 524},
            });
            response.Years.AddRange(new List<string> { "2019-03", "2019-04", "2020-01", "2020-02", "2020-03" });
            return response;
        }

        /// <summary>
        /// Gets the bookshop report data.
        /// </summary>
        /// <returns>
        /// Returns bookshop report data
        /// </returns>
        private static BookshopReportData GetBookshopReportData()
        {
            var bookshopReportData = new BookshopReportData();
            bookshopReportData.Publishers.AddRange(Publishers);
            bookshopReportData.Companies.AddRange(Companies);
            return bookshopReportData;
        }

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
        /// Gets the bookshop teacher questionnaire report request.
        /// </summary>
        /// <value>
        /// The bookshop teacher questionnaire report request.
        /// </value>
        private static BookshopTeacherQuestionnaireReportRequest BookshopTeacherQuestionnaireReportRequest
        {
            get
            {
                return new BookshopTeacherQuestionnaireReportRequest
                {
                    PageSize = 20,
                    StartOffset = 0,
                    StartDate = new DateTime(2021, 05, 12, 0, 0, 0, DateTimeKind.Unspecified),
                    EndDate = new DateTime(2022, 05, 12, 0, 0, 0, DateTimeKind.Unspecified)
                };
            }
        }

        /// <summary>
        /// Gets the bookshop questionnaire report data.
        /// </summary>
        /// <value>
        /// The bookshop questionnaire report data.
        /// </value>
        private static BookshopQuestionnaireReportData BookshopQuestionnaireReportData
        {
            get
            {
                var bookshopQuestionnaireReportData = new BookshopQuestionnaireReportData
                {
                    TotalRows = 1
                };
                var bookshopTeacherQuestionnaireDetails = new BookshopTeacherQuestionnaireDetails
                {
                    UserId = 1153,
                    FullName = "test user",
                    EmailAddress = "user1@company.comx",
                    CompanyName = "test company",
                    Question = "test question",
                    Answer = "test answer",
                    ProductId = "9789013146097",
                    ProductName = "Tekst & Commentaar Aanbestedingsrecht",
                    Publisher = "Wolters Kluwer",
                    DateAdded = DateTime.Now.ToString(CultureInfo.InvariantCulture)
                };
                bookshopQuestionnaireReportData.BookshopTeacherQuestionnaireDetails.Add(bookshopTeacherQuestionnaireDetails);
                return bookshopQuestionnaireReportData;
            }
        }

        /// <summary>
        /// Gets the report export schedule details with invalid report code.
        /// </summary>
        /// <value>
        /// The report export schedule details with invalid report code.
        /// </value>
        private static ReportExportScheduleData<BookshopTransactionReportRequest> ReportExportScheduleDetailsWithInvalidReportCode
        {
            get
            {
                var bookshopTransactionReportRequest = new BookshopTransactionReportRequest
                {
                    BookTitle = "Title"
                };
                var reportExportScheduleDetails = new ReportExportScheduleData<BookshopTransactionReportRequest>
                {
                    Email = "TestUser@gmail.comx;Test@gmail.com",
                    Name = "Schedule-1",
                    ReportCode = BookshopReportType.ShopPurchase,
                    ScheduleType = "W",
                    ReportExportScheduleFiltersData = bookshopTransactionReportRequest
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
        private static ReportExportScheduleData<BookshopTransactionReportRequest> ReportExportScheduleDetailsWithInvalidEmail
        {
            get
            {
                var bookshopTransactionReportRequest = new BookshopTransactionReportRequest
                {
                    BookTitle = "Title"
                };
                var reportExportScheduleDetails = new ReportExportScheduleData<BookshopTransactionReportRequest>
                {
                    Email = "TestUser@gmail.comx;Test @gmail.com",
                    Name = "Schedule-1",
                    ReportCode = BookshopReportType.ShopTransaction,
                    ScheduleType = "W",
                    ReportExportScheduleFiltersData = bookshopTransactionReportRequest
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
        private static ReportExportScheduleData<BookshopTransactionReportRequest> ReportExportScheduleDetails
        {
            get
            {
                var bookshopTransactionReportRequest = new BookshopTransactionReportRequest
                {
                    BookTitle = "Title"
                };
                var reportExportScheduleDetails = new ReportExportScheduleData<BookshopTransactionReportRequest>
                {
                    Email = "TestUser@gmail.comx;Test@gmail.com",
                    Name = "Schedule-1",
                    ReportCode = BookshopReportType.ShopTransaction,
                    ScheduleType = "W",
                    ReportExportScheduleFiltersData = bookshopTransactionReportRequest
                };
                return reportExportScheduleDetails;
            }
        }

        /// <summary>
        /// Gets the get shop transaction report export schedules data.
        /// </summary>
        /// <value>
        /// The get shop transaction report export schedules data.
        /// </value>
        private static ICollection<LI.Model.BusinessModel.Reports.ReportExportScheduleData<LI.Model.BusinessModel.Reports.AcademicBookshop.BookshopTransactionReportResponse>> GetShopTransactionReportExportSchedulesData
        {
            get
            {
                var reportExportScheduleData = new List<LI.Model.BusinessModel.Reports.ReportExportScheduleData<LI.Model.BusinessModel.Reports.AcademicBookshop.BookshopTransactionReportResponse>>();
                var bookshopTransactionReportRequest = new LI.Model.BusinessModel.Reports.AcademicBookshop.BookshopTransactionReportResponse
                {
                    BookTitle = "Title"
                };
                var reportExportScheduleDetails = new LI.Model.BusinessModel.Reports.ReportExportScheduleData<LI.Model.BusinessModel.Reports.AcademicBookshop.BookshopTransactionReportResponse>
                {
                    Email = "TestUser@gmail.comx;Test@gmail.com",
                    Name = "Schedule-1",
                    ReportCode = BookshopReportType.ShopTransaction,
                    ScheduleType = "W",
                    ReportExportScheduleFiltersData = bookshopTransactionReportRequest
                };
                reportExportScheduleData.Add(reportExportScheduleDetails);
                return reportExportScheduleData;
            }
        }

        /// <summary>
        /// Gets the get report export schedules data.
        /// </summary>
        /// <value>
        /// The get report export schedules data.
        /// </value>
        private static ICollection<LI.Model.BusinessModel.Reports.ReportExportScheduleData<BookshopReportScheduleResponse>> GetReportExportSchedulesData
        {
            get
            {
                var reportExportScheduleData = new List<LI.Model.BusinessModel.Reports.ReportExportScheduleData<BookshopReportScheduleResponse>>();
                var bookshopReportScheduleResponse = new BookshopReportScheduleResponse
                {
                    ReportPeriod = ReportPeriod.Week,
                    ReportOption = SearchReportGroup.CurrentPeriod
                };
                var reportExportScheduleDetails = new LI.Model.BusinessModel.Reports.ReportExportScheduleData<BookshopReportScheduleResponse>
                {
                    Email = "TestUser@gmail.comx;Test@gmail.com",
                    Name = "Schedule-1",
                    ReportCode = BookshopReportType.ShopPurchase,
                    ScheduleType = "W",
                    ReportExportScheduleFiltersData = bookshopReportScheduleResponse
                };
                reportExportScheduleData.Add(reportExportScheduleDetails);
                return reportExportScheduleData;
            }
        }

        /// <summary>
        /// Gets the bookshop report export schedule details with invalid report code.
        /// </summary>
        /// <value>
        /// The bookshop report export schedule details with invalid report code.
        /// </value>
        private static ReportExportScheduleData<BookshopReportDataRequest> BookshopReportExportScheduleDetailsWithInvalidReportCode
        {
            get
            {
                var bookshopReportDataRequest = new BookshopReportDataRequest
                {
                    ReportType = BookshopReportType.ShopPurchase,
                    ReportOption = SearchReportGroup.CurrentPeriod,
                    ReportPeriod = ReportPeriod.Week
                };
                var reportExportScheduleDetails = new ReportExportScheduleData<BookshopReportDataRequest>
                {
                    Email = "TestUser@gmail.comx;Test@gmail.com",
                    Name = "Schedule-1",
                    ReportCode = BookshopReportType.ShopTransaction,
                    ScheduleType = "W",
                    ReportExportScheduleFiltersData = bookshopReportDataRequest
                };
                return reportExportScheduleDetails;
            }
        }

        /// <summary>
        /// Gets the bookshop report export schedule details with invalid email.
        /// </summary>
        /// <value>
        /// The bookshop report export schedule details with invalid email.
        /// </value>
        private static ReportExportScheduleData<BookshopReportDataRequest> BookshopReportExportScheduleDetailsWithInvalidEmail
        {
            get
            {
                var bookshopReportDataRequest = new BookshopReportDataRequest
                {
                    ReportType = BookshopReportType.ShopPurchase,
                    ReportOption = SearchReportGroup.CurrentPeriod,
                    ReportPeriod = ReportPeriod.Week
                };
                var reportExportScheduleDetails = new ReportExportScheduleData<BookshopReportDataRequest>
                {
                    Email = "TestUser@gmail.comx;Test @gmail.com",
                    Name = "Schedule-1",
                    ReportCode = BookshopReportType.ShopPurchase,
                    ScheduleType = "W",
                    ReportExportScheduleFiltersData = bookshopReportDataRequest
                };
                return reportExportScheduleDetails;
            }
        }

        /// <summary>
        /// Gets the bookshop report export schedule details.
        /// </summary>
        /// <value>
        /// The bookshop report export schedule details.
        /// </value>
        private static ReportExportScheduleData<BookshopReportDataRequest> BookshopReportExportScheduleDetails
        {
            get
            {
                var bookshopReportDataRequest = new BookshopReportDataRequest
                {
                    ReportType = BookshopReportType.ShopPurchase,
                    ReportOption = SearchReportGroup.CurrentPeriod,
                    ReportPeriod = ReportPeriod.Week
                };
                var reportExportScheduleDetails = new ReportExportScheduleData<BookshopReportDataRequest>
                {
                    Email = "TestUser@gmail.comx;Test@gmail.com",
                    Name = "Schedule-1",
                    ReportCode = BookshopReportType.ShopPurchase,
                    ScheduleType = "W",
                    ReportExportScheduleFiltersData = bookshopReportDataRequest
                };
                return reportExportScheduleDetails;
            }
        }

        /// <summary>
        /// Gets the get report teacher questionnaire export schedules data.
        /// </summary>
        /// <value>
        /// The get report teacher questionnaire export schedules data.
        /// </value>
        private static ICollection<LI.Model.BusinessModel.Reports.ReportExportScheduleData<BookshopTeacherQuestionnaireReportResponse>> GetReportTeacherQuestionnaireExportSchedulesData
        {
            get
            {
                var reportExportScheduleData = new List<LI.Model.BusinessModel.Reports.ReportExportScheduleData<BookshopTeacherQuestionnaireReportResponse>>();
                var reportExportScheduleDetails = new LI.Model.BusinessModel.Reports.ReportExportScheduleData<BookshopTeacherQuestionnaireReportResponse>
                {
                    Email = "TestUser@gmail.comx;Test@gmail.com",
                    Name = "Schedule-1",
                    ReportCode = BookshopReportType.TeacherQuestionnaire,
                    ScheduleType = "W"
                };
                reportExportScheduleData.Add(reportExportScheduleDetails);
                return reportExportScheduleData;
            }
        }

        /// <summary>
        /// Gets the bookshop teacher questionnaire report export schedule details with invalid email.
        /// </summary>
        /// <value>
        /// The bookshop teacher questionnaire report export schedule details with invalid email.
        /// </value>
        private static ReportExportScheduleData<BookshopTeacherQuestionnaireReportRequest> BookshopTeacherQuestionnaireReportExportScheduleDetailsWithInvalidEmail
        {
            get
            {
                var reportExportScheduleDetails = new ReportExportScheduleData<BookshopTeacherQuestionnaireReportRequest>
                {
                    Email = "TestUser@gmail.comx;Test @gmail.com",
                    Name = "Schedule-1",
                    ReportCode = BookshopReportType.TeacherQuestionnaire,
                    ScheduleType = "W"
                };
                return reportExportScheduleDetails;
            }
        }

        /// <summary>
        /// Gets the bookshop teacher questionnaire report export schedule details.
        /// </summary>
        /// <value>
        /// The bookshop teacher questionnaire report export schedule details.
        /// </value>
        private static ReportExportScheduleData<BookshopTeacherQuestionnaireReportRequest> BookshopTeacherQuestionnaireReportExportScheduleDetails
        {
            get
            {
                var reportExportScheduleDetails = new ReportExportScheduleData<BookshopTeacherQuestionnaireReportRequest>
                {
                    Email = "TestUser@gmail.comx;Test@gmail.com",
                    Name = "Schedule-1",
                    ReportCode = BookshopReportType.TeacherQuestionnaire,
                    ScheduleType = "W",
                    ReportExportScheduleFiltersData = BookshopTeacherQuestionnaireReportRequest
                };
                return reportExportScheduleDetails;
            }
        }

        /// <summary>
        /// Gets the bookshop report teacher questionnaire export schedule details with invalid report code.
        /// </summary>
        /// <value>
        /// The bookshop report teacher questionnaire export schedule details with invalid report code.
        /// </value>
        private static ReportExportScheduleData<BookshopTeacherQuestionnaireReportRequest> BookshopReportTeacherQuestionnaireExportScheduleDetailsWithInvalidReportCode
        {
            get
            {
                var reportExportScheduleDetails = new ReportExportScheduleData<BookshopTeacherQuestionnaireReportRequest>
                {
                    Email = "TestUser@gmail.comx;Test@gmail.com",
                    Name = "Schedule-1",
                    ReportCode = BookshopReportType.ShopPurchase,
                    ScheduleType = "W",
                };
                return reportExportScheduleDetails;
            }
        }

        #endregion

    }
}
