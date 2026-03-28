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
using LI.Web.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Rhino.Mocks;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using CustomerSegment = LI.Model.BusinessModel.Reports.CustomerSegment;
using UsersReportRequest = LI.Web.Areas.Administrator.Models.Report.UsersReportRequest;
using UserActivityReportRequest = LI.Web.Areas.Administrator.Models.Report.UserActivityReportRequest;

namespace LI.Web.Test.Areas.Administrator.Controllers.Reports
{
    /// <summary>
    /// Users report controller test class
    /// </summary>
    [TestClass]
    public class UsersReportControllerTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private UsersReportController _target;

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
            _target = new UsersReportController
            {
                DefaultCriteriaProviderServiceProxy = MockDefaultCriteriaProviderServiceProxy,
                UsersReportServiceProxy = MockUsersReportServiceProxy,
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
            MockDefaultCriteriaProviderServiceProxy.Expect(x => x.GetUsersReportGeneralFilters()).Return(null);

            //Act
            var actual = _target.Index() as ViewResult;

            //Assert
            Assert.IsNotNull(actual);
            var actualViewModel = actual.Model as UsersReportViewModel;
            Assert.IsNotNull(actualViewModel);
            Assert.IsFalse(actualViewModel.SubSites.HasItem());
            Assert.IsFalse(actualViewModel.Companies.HasItem());
            Assert.IsFalse(actualViewModel.CustomerSegments.HasItem());
            Assert.IsFalse(actualViewModel.CustomerSegmentUnits.HasItem());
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
            MockDefaultCriteriaProviderServiceProxy.Expect(x => x.GetUsersReportGeneralFilters()).Return(GetUsersReportData());

            //Act
            var actual = _target.Index() as ViewResult;

            //Assert
            Assert.IsNotNull(actual);
            var actualViewModel = actual.Model as UsersReportViewModel;
            Assert.IsNotNull(actualViewModel);
            Assert.IsTrue(actualViewModel.SubSites.HasItem());
            Assert.IsTrue(actualViewModel.Companies.HasItem());
            Assert.IsTrue(actualViewModel.CustomerSegments.HasItem());
            Assert.IsTrue(actualViewModel.ReportPeriods.HasItem());
            Assert.IsTrue(actualViewModel.CustomerSegmentUnits.HasItem());
            Assert.AreEqual(4, actualViewModel.ReportPeriods.Count);
            Assert.AreEqual(new DateTime(DateTime.Now.Year, 1, 1, 0, 0, 0, DateTimeKind.Unspecified).ToString(DateFormat.InputDateFormat, CultureInfo.InvariantCulture), actualViewModel.StartDate);
            Assert.AreEqual(DateTime.Now.ToString(DateFormat.InputDateFormat, CultureInfo.InvariantCulture), actualViewModel.EndDate);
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
            var request = GetUsersReportRequest();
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
            var request = GetUsersReportRequest();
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
            var request = GetUsersReportRequest();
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
            var request = GetUsersReportRequest();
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
            var request = GetUsersReportRequest();
            request.StartDate = new DateTime(2019, 09, 01, 00, 00, 00, DateTimeKind.Unspecified);
            request.EndDate = new DateTime(2020, 08, 31, 00, 00, 00, DateTimeKind.Unspecified);
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
            MockUsersReportServiceProxy.Expect(x => x.GetChartData(null)).IgnoreArguments().Return(GetReportDataResponse());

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
            var actualReportData = response.Data as Web.Areas.Administrator.Models.Report.UsersReportResponse;
            Assert.IsNotNull(actualReportData);
            Assert.IsTrue(actualReportData.ChartData.HasItem());
            Assert.IsFalse(actualReportData.PreviousYearChartData.HasItem());
            Assert.IsTrue(actualReportData.SubSites.HasItem());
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
            var request = GetUsersReportRequest();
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
            var request = GetUsersReportRequest();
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
            var request = GetUsersReportRequest();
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
            var request = GetUsersReportRequest();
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
            var request = GetUsersReportRequest();
            request.StartDate = new DateTime(2019, 09, 01, 00, 00, 00, DateTimeKind.Unspecified);
            request.EndDate = new DateTime(2020, 08, 31, 00, 00, 00, DateTimeKind.Unspecified);
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
            MockUsersReportServiceProxy.Expect(x => x.SendChartData(null)).IgnoreArguments();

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
            var request = GetUsersReportRequest();
            request.StartDate = new DateTime(2019, 09, 01, 00, 00, 00, DateTimeKind.Unspecified);
            request.EndDate = new DateTime(2020, 08, 31, 00, 00, 00, DateTimeKind.Unspecified);
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
            MockUsersReportServiceProxy.Expect(x => x.SendChartData(null)).IgnoreArguments().Throw(new HttpException("org.apache.solr.common.SolrException")).IgnoreArguments();
            MockLoggingManager.Expect(x => x.LogErrorMessage(string.Empty, MockHttpContextBase)).IgnoreArguments();

            // Act
            var actual = _target.SendReportData(request);

            //Assert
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
        /// Scenario: Test SendUserActivityMetrics action method to send user activity metrics.
        /// Expectation: Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void SendUserActivityMetricsTest()
        {
            //Arrange
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
            MockUsersReportServiceProxy.Expect(x => x.SendUserActivityMetrics(1)).IgnoreArguments();

            //Act
            var actual = _target.SendUserActivityMetrics();

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            Assert.IsTrue((bool)actual.Data);
        }

        /// <summary>
        /// Scenario: Test method to save user activity metrics export schedule.
        /// Expectation: Result should not be null and response as expected.
        /// </summary>
        [TestMethod]
        public void SaveUserActivityMetricsExportScheduleTest()
        {
            // Arrange
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
            long scheduleId = 1;
            MockUsersReportServiceProxy.Expect(x => x.SaveUserActivityMetricsExportSchedule(null)).IgnoreArguments().Return(1);

            // Act
            var actual = _target.SaveUserActivityMetricsExportSchedule(UserActivityMetricsExportScheduleDetails, DataValidator.GetHash(UsersReportType.UserActivityMetrics)) as JsonResult;

            // Assert
            Assert.IsNotNull(actual);
            var response = actual.Data as JsonResponse;
            Assert.AreEqual(scheduleId, response.Data);
        }

        /// <summary>
        /// Scenario: Test method to save user activity metrics export schedule with invalid email.
        /// Expectation: Result should not be null and response as expected.
        /// </summary>
        [TestMethod]
        public void SaveUserActivityMetricsExportScheduleWithInvalidEmailTest()
        {
            // Act
            var actual = _target.SaveUserActivityMetricsExportSchedule(UserActivityMetricsExportScheduleDetailsWithInvalidEmail, DataValidator.GetHash(UsersReportType.UserActivityMetrics)) as JsonResult;

            // Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(TextResources.SearchResultsEmailSearchResultsEmailIsValidation, actual.GetObject<string>("response"));
        }

        /// <summary>
        /// Scenario: Test method to save user activity metrics export schedule with invalid report code.
        /// Expectation: Result should not be null and response as expected.
        /// </summary>
        [TestMethod]
        public void SaveUserActivityMetricsExportScheduleInvalidReportCodeTest()
        {
            // Act
            var actual = _target.SaveUserActivityMetricsExportSchedule(UserActivityMetricsExportScheduleDetailsWithInvalidReportCode, DataValidator.GetHash(UsersReportType.UserActivityMetrics)) as JsonResult;

            // Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(TextResources.InvalidRequestMessage, actual.GetObject<string>("response"));
        }

        /// <summary>
        /// Scenario: Test method to get user activity metrics export schedule with invalid report code.
        /// Expectation: Result should not be null and response as expected.
        /// </summary>
        [TestMethod]
        public void GetUserActivityMetricsExportSchedulesInvalidReportCodeTest()
        {
            // Act
            var actual = _target.GetUserActivityMetricsExportSchedule(ReportType.ProductOverview, DataValidator.GetHash(UsersReportType.UserActivityMetrics));

            // Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(TextResources.InvalidRequestMessage, actual.GetObject<string>("response"));
        }

        /// <summary>
        /// Scenario: Test method to get user activity metrics export schedule with null report code.
        /// Expectation: Result should not be null and response data should be null.
        /// </summary>
        [TestMethod]
        public void GetUserActivityMetricsExportSchedulesNullTest()
        {
            // Act
            var actual = _target.GetUserActivityMetricsExportSchedule(null, DataValidator.GetHash(UsersReportType.UserActivityMetrics));

            // Assert
            Assert.IsNotNull(actual);
            var response = actual.Data as JsonResponse;
            Assert.IsNull(response.Data);
        }

        /// <summary>
        /// Scenario: Test method to get user activity metrics export schedule.
        /// Expectation: Result should not be null and response as expected.
        /// </summary>
        [TestMethod]
        public void GetUserActivityMetricsExportSchedulesTest()
        {
            //Arrange
            SessionManager.UserRoles = new List<string>(new[] { UserRole.CompanyAdministrator });
            MockUsersReportServiceProxy.Expect(x => x.GetUserActivityMetricsExportSchedule(1, null, UserRole.LegalIntelligenceAdministrator)).IgnoreArguments().Return(GetReportUsersReportRequestExportSchedulesData);

            //Act
            var actual = _target.GetUserActivityMetricsExportSchedule(UsersReportType.UserActivityMetrics, DataValidator.GetHash(UsersReportType.UserActivityMetrics));

            //Assert
            Assert.IsNotNull(actual);
            var response = actual.Data as JsonResponse;
            Assert.IsNotNull(response);
            var data = response.Data as ICollection<ReportExportScheduleData<LI.Model.BusinessModel.Reports.Users.UserActivityReportRequest>>;
            Assert.AreEqual("Schedule-1", data.ElementAt(0).Name);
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
        /// Gets the users report request.
        /// </summary>
        /// <returns>
        /// Returns users report request
        /// </returns>
        private static UsersReportRequest GetUsersReportRequest()
        {
            var request = new UsersReportRequest
            {
                SubSiteId = 0,
                ReportPeriod = ReportPeriod.Quarter,
                ReportOption = SearchReportGroup.CurrentPeriod,
                StartDate = DateTime.Now.AddDays(-365).Date,
                EndDate = DateTime.Now.Date
            };
            request.CompanyIds.AddRange(new List<int> { 1, 2 });
            return request;
        }

        /// <summary>
        /// Gets the report data response.
        /// </summary>
        /// <returns>
        /// Returns users report data
        /// </returns>
        private static LI.Model.BusinessModel.Reports.Users.UsersReportResponse GetReportDataResponse()
        {
            var response = new LI.Model.BusinessModel.Reports.Users.UsersReportResponse();
            response.ChartData.AddRange(new List<LI.Model.BusinessModel.Reports.Users.UsersReportChartData>
            {
                new LI.Model.BusinessModel.Reports.Users.UsersReportChartData { Name = SubSiteCode.LegalIntelligence, Year ="2021" , Period = "4",  Count = 10 },
                new LI.Model.BusinessModel.Reports.Users.UsersReportChartData { Name = SubSiteCode.PublicIntelligence, Year ="2021" , Period = "2",  Count = 0 },
                new LI.Model.BusinessModel.Reports.Users.UsersReportChartData { Name = SubSiteCode.TaxIntelligence, Year ="2021" , Period = "3",  Count = 3 },
                new LI.Model.BusinessModel.Reports.Users.UsersReportChartData { Name = SubSiteCode.LegalIntelligence, Year ="2021" , Period = "5",  Count = 0 }
            });
            response.Years.AddRange(new List<string> { "2019-03", "2019-04", "2020-01", "2020-02", "2020-03" });
            response.SubSites.AddRange(new List<string> { "LI", "PI", "TI" });
            return response;
        }

        /// <summary>
        /// Gets the users report data.
        /// </summary>
        /// <returns>
        /// Returns users report data
        /// </returns>
        private static LI.Model.BusinessModel.Reports.Users.UsersReportData GetUsersReportData()
        {
            var usersReportData = new LI.Model.BusinessModel.Reports.Users.UsersReportData();
            usersReportData.SubSiteInformation.AddRange(SubSiteInformation);
            usersReportData.CustomerSegmentItems.AddRange(CustomerSegments);
            usersReportData.Companies.AddRange(Companies);
            usersReportData.CustomerSegmentUnitItems.AddRange(CustomerSegmentUnits);
            return usersReportData;
        }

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
        /// Gets the user activity metrics export schedule details with invalid report code.
        /// </summary>
        /// <value>
        /// The user activity metrics export schedule details with invalid report code.
        /// </value>
        private static Web.Areas.Administrator.Models.Report.ReportExportScheduleData<UserActivityReportRequest> UserActivityMetricsExportScheduleDetailsWithInvalidReportCode
        {
            get
            {
                var usersReportRequest = new UserActivityReportRequest();
                var reportExportScheduleDetails = new Web.Areas.Administrator.Models.Report.ReportExportScheduleData<UserActivityReportRequest>
                {
                    Email = "TestUser@gmail.comx;Test@gmail.com",
                    Name = "Schedule-1",
                    ReportCode = ReportType.ProductOverview,
                    ScheduleType = "W",
                    ReportExportScheduleFiltersData = usersReportRequest
                };
                return reportExportScheduleDetails;
            }
        }

        /// <summary>
        /// Gets the user activity metrics export schedule details with invalid email.
        /// </summary>
        /// <value>
        /// The user activity metrics export schedule details with invalid email.
        /// </value>
        private static Web.Areas.Administrator.Models.Report.ReportExportScheduleData<UserActivityReportRequest> UserActivityMetricsExportScheduleDetailsWithInvalidEmail
        {
            get
            {
                var usersReportRequest = new UserActivityReportRequest();
                var reportExportScheduleDetails = new Web.Areas.Administrator.Models.Report.ReportExportScheduleData<UserActivityReportRequest>
                {
                    Email = "TestUser@gmail.comx;Test @gmail.com",
                    Name = "Schedule-1",
                    ReportCode = UsersReportType.UserActivityMetrics,
                    ScheduleType = "W",
                    ReportExportScheduleFiltersData = usersReportRequest
                };
                return reportExportScheduleDetails;
            }
        }

        /// <summary>
        /// Gets the user activity metrics export schedule details.
        /// </summary>
        /// <value>
        /// The user activity metrics export schedule details.
        /// </value>
        private static Web.Areas.Administrator.Models.Report.ReportExportScheduleData<UserActivityReportRequest> UserActivityMetricsExportScheduleDetails
        {
            get
            {
                var usersReportRequest = new UserActivityReportRequest();

                var reportExportScheduleDetails = new Web.Areas.Administrator.Models.Report.ReportExportScheduleData<UserActivityReportRequest>
                {
                    Email = "TestUser@gmail.comx;Test@gmail.com",
                    Name = "Schedule-1",
                    ReportCode = UsersReportType.UserActivityMetrics,
                    ScheduleType = "W",
                    ReportExportScheduleFiltersData = usersReportRequest
                };
                return reportExportScheduleDetails;
            }
        }

        /// <summary>
        /// Gets the get report users report request export schedules data.
        /// </summary>
        /// <value>
        /// The get report users report request export schedules data.
        /// </value>
        private static ICollection<ReportExportScheduleData<LI.Model.BusinessModel.Reports.Users.UserActivityReportRequest>> GetReportUsersReportRequestExportSchedulesData
        {
            get
            {
                var reportExportScheduleData = new List<ReportExportScheduleData<LI.Model.BusinessModel.Reports.Users.UserActivityReportRequest>>();
                var reportExportScheduleDetails = new ReportExportScheduleData<LI.Model.BusinessModel.Reports.Users.UserActivityReportRequest>
                {
                    Email = "TestUser@gmail.comx;Test@gmail.com",
                    Name = "Schedule-1",
                    ReportCode = UsersReportType.UserActivityMetrics,
                    ScheduleType = "W"
                };
                reportExportScheduleData.Add(reportExportScheduleDetails);
                return reportExportScheduleData;
            }
        }

        #endregion
    }
}
