using LI.Core.Common.Constants;
using LI.Core.Common.Constants.Report;
using LI.Core.Extensions;
using LI.Model.BusinessModel.Company;
using LI.Model.BusinessModel.Reports;
using LI.Model.BusinessModel.Reports.UserSatisfactionScore;
using LI.Web.Areas.Administrator.Controllers.Reports;
using LI.Web.Areas.Administrator.Models.Report;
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
using System.Web.Mvc;

namespace LI.Web.Test.Areas.Administrator.Controllers.Reports
{
    /// <summary>
    /// User satisfaction score report controller test class
    /// </summary>
    [TestClass]
    public class UserSatisfactionScoreReportControllerTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private UserSatisfactionScoreReportController _target;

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
            _target = new UserSatisfactionScoreReportController
            {
                DefaultCriteriaProviderServiceProxy = MockDefaultCriteriaProviderServiceProxy,
                UserSatisfactionScoreReportServiceProxy = MockUserSatisfactionScoreReportServiceProxy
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
        public void IndexWithNoFilterDataTest()
        {
            //Arrange
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
            MockDefaultCriteriaProviderServiceProxy.Expect(x => x.GetUserSatisfactionScoreReportGeneralFilters()).Return(null);

            //Act
            var actual = _target.Index() as ViewResult;

            //Assert
            Assert.IsNotNull(actual);
            var actualData = actual.Model as UserSatisfactionScoreReportViewModel;
            Assert.IsNotNull(actualData);
            Assert.IsFalse(actualData.Companies.HasItem());
            Assert.IsFalse(actualData.CustomerSegments.HasItem());
            Assert.IsFalse(actualData.CustomerSegmentUnits.HasItem());
            Assert.AreEqual(new DateTime(DateTime.Now.Year, 1, 1).ToString(DateFormat.InputDateFormat, CultureInfo.InvariantCulture), actualData.StartDate);
            Assert.AreEqual(DateTime.Now.ToString(DateFormat.InputDateFormat, CultureInfo.InvariantCulture), actualData.EndDate);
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
            MockDefaultCriteriaProviderServiceProxy.Expect(x => x.GetUserSatisfactionScoreReportGeneralFilters()).Return(GetUserSatisfactionScoreData());

            //Act
            var actual = _target.Index() as ViewResult;

            //Assert
            Assert.IsNotNull(actual);
            var actualData = actual.Model as UserSatisfactionScoreReportViewModel;
            Assert.IsNotNull(actualData);
            Assert.IsTrue(actualData.Companies.HasItem());
            Assert.IsTrue(actualData.CustomerSegments.HasItem());
            Assert.IsTrue(actualData.ReportPeriods.HasItem());
            Assert.IsTrue(actualData.CustomerSegmentUnits.HasItem());
            Assert.AreEqual(new DateTime(DateTime.Now.Year, 1, 1).ToString(DateFormat.InputDateFormat, CultureInfo.InvariantCulture), actualData.StartDate);
            Assert.AreEqual(DateTime.Now.ToString(DateFormat.InputDateFormat, CultureInfo.InvariantCulture), actualData.EndDate);
        }

        /// <summary>
        /// Scenario: GetUserSatisfactionScoreReportData action method null test.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void GetUserSatisfactionScoreReportDataNullTest()
        {
            //Act
            var actual = _target.GetUserSatisfactionScoreReportData(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(false, actual.GetObject<bool>("Success"));
            Assert.IsTrue(actual.GetObject<string>("Message").IndexOf(TextResources.AdminReportNotFoundMessage, StringComparison.Ordinal) > -1);
        }

        /// <summary>
        /// Scenario: Test GetUserSatisfactionScoreReportData action method to get data with invalid start date in request.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void GetUserSatisfactionScoreReportDataWithInvalidStartDateTest()
        {
            //Arrange
            var request = UserSatisfactionScoreReportRequest();
            request.StartDate = DateTime.MinValue;

            //Act
            var actual = _target.GetUserSatisfactionScoreReportData(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(false, actual.GetObject<bool>("Success"));
            Assert.IsTrue(actual.GetObject<string>("Message").IndexOf(TextResources.IncorrectDateErrorMessage, StringComparison.Ordinal) > -1);
        }

        /// <summary>
        /// Scenario: Test GetUserSatisfactionScoreReportData action method to get data with future date.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void GetUserSatisfactionScoreReportDataWithFutureDateTest()
        {
            //Arrange
            var request = UserSatisfactionScoreReportRequest();
            request.EndDate = DateTime.Today.AddDays(1);

            //Act
            var actual = _target.GetUserSatisfactionScoreReportData(request);

            //Assert
            AssertValidationResponse(actual, "Date must be less than current date");
        }

        /// <summary>
        /// Scenario: Test GetUserSatisfactionScoreReportData action method to get data with start date earlier than end date.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void GetUserSatisfactionScoreReportDataWithStartDateEarlierThanEndDateTest()
        {
            //Arrange
            var request = UserSatisfactionScoreReportRequest();
            request.EndDate = request.EndDate.AddMonths(-2);
            request.StartDate = request.EndDate.AddDays(1);

            //Act
            var actual = _target.GetUserSatisfactionScoreReportData(request);

            //Assert
            AssertValidationResponse(actual, "Start date must be equal to or earlier than the end date.");
        }

        /// <summary>
        /// Scenario: Test GetUserSatisfactionScoreReportData action method to get data when date range exceeded the max limit.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void GetUserSatisfactionScoreReportDataWhenDateRangeExceededMaxLimitTest()
        {
            //Arrange
            var request = UserSatisfactionScoreReportRequest();
            request.StartDate = request.StartDate.AddDays(-1);

            //Act
            var actual = _target.GetUserSatisfactionScoreReportData(request);

            //Assert
            AssertValidationResponse(actual, "The date range difference should not be more than 1 year.");
        }

        /// <summary>
        /// Scenario: Test GetUserSatisfactionScoreReportData action method.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void GetUserSatisfactionScoreReportDataTest()
        {
            //Arrange
            var request = UserSatisfactionScoreReportRequest();
            request.StartDate = new DateTime(2019, 09, 01);
            request.EndDate = new DateTime(2020, 08, 31);
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
            MockUserSatisfactionScoreReportServiceProxy.Expect(x => x.GetChartData(null)).IgnoreArguments().Return(UserSatisfactionScoreReportResponse());

            //Act
            var actual = _target.GetUserSatisfactionScoreReportData(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            var response = actual.Data as JsonResponse;
            Assert.IsNotNull(response);
            Assert.IsTrue(response.Success);
            Assert.IsNotNull(response.Data);
            Assert.IsTrue(string.IsNullOrWhiteSpace(response.Message));
            var actualReportData = response.Data as UserSatisfactionScoreReportResponse;
            Assert.IsNotNull(actualReportData);
            Assert.IsTrue(actualReportData.Charts.HasItem());
            Assert.IsFalse(actualReportData.PreviousYearChartData.HasItem());
            Assert.IsTrue(actualReportData.Years.HasItem());
        }

        /// <summary>
        /// Scenario: UserSatisfactionScoreReportExport action method null test.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void UserSatisfactionScoreReportExportNullTest()
        {
            //Act
            var actual = _target.UserSatisfactionScoreReportExport(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(false, actual.GetObject<bool>("Success"));
            Assert.IsTrue(actual.GetObject<string>("Message").IndexOf(TextResources.AdminReportNotFoundMessage, StringComparison.Ordinal) > -1);
        }

        /// <summary>
        /// Scenario: Test UserSatisfactionScoreReportExport action method to get data with invalid start date in request.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void UserSatisfactionScoreReportExportWithInvalidStartDateTest()
        {
            //Arrange
            var request = UserSatisfactionScoreReportRequest();
            request.StartDate = DateTime.MinValue;

            //Act
            var actual = _target.UserSatisfactionScoreReportExport(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(false, actual.GetObject<bool>("Success"));
            Assert.IsTrue(actual.GetObject<string>("Message").IndexOf(TextResources.IncorrectDateErrorMessage, StringComparison.Ordinal) > -1);
        }

        /// <summary>
        /// Scenario: Test UserSatisfactionScoreReportExport action method to get data with future date.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void UserSatisfactionScoreReportExportWithFutureDateTest()
        {
            //Arrange
            var request = UserSatisfactionScoreReportRequest();
            request.EndDate = DateTime.Today.AddDays(1);

            //Act
            var actual = _target.UserSatisfactionScoreReportExport(request);

            //Assert
            AssertValidationResponse(actual, "Date must be less than current date");
        }

        /// <summary>
        /// Scenario: Test UserSatisfactionScoreReportExport action method to get data with start date earlier than end date.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void UserSatisfactionScoreReportExportWithStartDateEarlierThanEndDateTest()
        {
            //Arrange
            var request = UserSatisfactionScoreReportRequest();
            request.EndDate = request.EndDate.AddMonths(-2);
            request.StartDate = request.EndDate.AddDays(1);

            //Act
            var actual = _target.UserSatisfactionScoreReportExport(request);

            //Assert
            AssertValidationResponse(actual, "Start date must be equal to or earlier than the end date.");
        }

        /// <summary>
        /// Scenario: Test UserSatisfactionScoreReportExport action method to get data when date range exceeded the max limit.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void UserSatisfactionScoreReportExportWhenDateRangeExceededMaxLimitTest()
        {
            //Arrange
            var request = UserSatisfactionScoreReportRequest();
            request.StartDate = request.StartDate.AddDays(-1);

            //Act
            var actual = _target.UserSatisfactionScoreReportExport(request);

            //Assert
            AssertValidationResponse(actual, "The date range difference should not be more than 1 year.");
        }

        /// <summary>
        /// Scenario: Test UserSatisfactionScoreReportExport action method to send user satisfaction score data.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void UserSatisfactionScoreReportExportTest()
        {
            //Arrange
            SessionManager.UserId = 1;
            var request = UserSatisfactionScoreReportRequest();
            MockUserSatisfactionScoreReportServiceProxy.Expect(x => x.SendReportData(null)).IgnoreArguments();

            //Act
            var actual = _target.UserSatisfactionScoreReportExport(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            var response = actual.Data as JsonResponse;
            Assert.IsNotNull(response);
            Assert.IsTrue(response.Success);
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the user satisfaction score data.
        /// </summary>
        /// <returns>
        /// Returns User satisfaction score data
        /// </returns>
        private static UserSatisfactionScoreData GetUserSatisfactionScoreData()
        {
            var userSatisfactionScoreData = new UserSatisfactionScoreData();
            userSatisfactionScoreData.Companies.AddRange(Companies);
            userSatisfactionScoreData.CustomerSegmentItems.AddRange(CustomerSegments);
            userSatisfactionScoreData.CustomerSegmentUnitItems.AddRange(CustomerSegmentUnits);
            return userSatisfactionScoreData;
        }

        /// <summary>
        /// Gets the companies.
        /// </summary>
        /// <value>
        /// The companies.
        /// </value>
        private static ICollection<CompanyData> Companies => new List<CompanyData>
        {
            new CompanyData{ CompanyId = 1, CompanyName = "Legal Intelligence", CompanyType = CompanyType.Regular },
            new CompanyData{ CompanyId = 2, CompanyName = "MS Company", CompanyType = CompanyType.Regular },
            new CompanyData{ CompanyId = 3, CompanyName = "Internal Company", CompanyType = CompanyType.Pilot }
        };

        /// <summary>
        /// Gets the get customer segments.
        /// </summary>
        /// <value>
        /// The get customer segments.
        /// </value>
        private static ICollection<LI.Model.BusinessModel.Reports.CustomerSegment> CustomerSegments => new List<LI.Model.BusinessModel.Reports.CustomerSegment>
        {
            new LI.Model.BusinessModel.Reports.CustomerSegment
            {
                Id = 1,
                CustomerSegmentUnitName = "Tax",
                Name = "Tax Large"
            },
            new LI.Model.BusinessModel.Reports.CustomerSegment
            {
                Id = 2,
                CustomerSegmentUnitName = "Tax",
                Name = "Tax Large"
            },
            new LI.Model.BusinessModel.Reports.CustomerSegment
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
        /// Users the satisfaction score report request.
        /// </summary>
        /// <returns>
        /// Returns User satisfaction score report request
        /// </returns>
        private static Web.Areas.Administrator.Models.Report.UserSatisfactionScoreReportRequest UserSatisfactionScoreReportRequest()
        {
            var request = new Web.Areas.Administrator.Models.Report.UserSatisfactionScoreReportRequest
            {
                ReportPeriod = ReportPeriod.Quarter,
                ReportOption = SearchReportGroup.CurrentPeriod,
                StartDate = DateTime.Now.AddDays(-365).Date,
                EndDate = DateTime.Now.Date
            };
            request.CompanyIds.Add(1);
            return request;
        }

        /// <summary>
        /// Users the satisfaction score report response.
        /// </summary>
        /// <returns>
        /// Returns User satisfaction score data
        /// </returns>
        private static UserSatisfactionScoreData UserSatisfactionScoreReportResponse()
        {
            var response = new UserSatisfactionScoreData();
            response.Charts.AddRange(new List<LI.Model.BusinessModel.Reports.ChartData>
            {
                new LI.Model.BusinessModel.Reports.ChartData {Name = "2019-03", Count = 4824},
                new LI.Model.BusinessModel.Reports.ChartData {Name = "2019-04", Count = 512},
                new LI.Model.BusinessModel.Reports.ChartData {Name = "2020-01", Count = 24},
                new LI.Model.BusinessModel.Reports.ChartData {Name = "2020-02", Count = 214},
                new LI.Model.BusinessModel.Reports.ChartData {Name = "2020-03", Count = 524}
            });
            response.Years.AddRange(new List<string> { "2019-03", "2019-04", "2020-01", "2020-02", "2020-03" });
            return response;
        }

        #endregion
    }
}
