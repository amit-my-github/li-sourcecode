using LI.Core.Common.Constants;
using LI.Core.Common.Constants.Report;
using LI.Core.Extensions;
using LI.Model.BusinessModel.Company;
using LI.Model.BusinessModel.Reports;
using LI.Model.BusinessModel.Reports.CatalogUsage;
using LI.Model.BusinessModel.SubSite;
using LI.Web.Areas.Administrator.Controllers.Reports;
using LI.Web.Areas.Administrator.ViewModel.Reports;
using LI.Web.Core.General;
using LI.Web.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Rhino.Mocks;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Web.Mvc;
using Application = LI.Model.BusinessModel.Reports.Application;
using CatalogUsageReportRequest = LI.Web.Areas.Administrator.Models.Report.CatalogUsageReportRequest;
using CatalogUsageReportResponse = LI.Web.Areas.Administrator.Models.Report.CatalogUsageReportResponse;

namespace LI.Web.Test.Areas.Administrator.Controllers.Reports
{
    /// <summary>
    /// Catalog usage report controller test class
    /// </summary>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1001:TypesThatOwnDisposableFieldsShouldBeDisposable")]
    [TestClass]
    public class CatalogUsageReportControllerTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private CatalogUsageReportController _target;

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
            _target = new CatalogUsageReportController()
            {

                CatalogUsageReportServiceProxy = MockCatalogUsageReportServiceProxy,
                DefaultCriteriaProviderService = MockDefaultCriteriaProviderServiceProxy,
                PublisherAndPublicationListProviderServiceProxy = MockPublisherAndPublicationListProviderServiceProxy,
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
        /// Scenario: Index action when default filters data doesn't exists.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void IndexWithoutFilterDataTest()
        {
            //Arrange
            MockDefaultCriteriaProviderServiceProxy.Expect(x => x.GetCatalogUsageReportGeneralFilters()).Return(null);

            //Act
            var actual = _target.Index() as ViewResult;

            //Assert
            Assert.IsNotNull(actual);
            var actualViewModel = actual.Model as CatalogUsageReportViewModel;
            Assert.IsNotNull(actualViewModel);
            Assert.IsFalse(actualViewModel.Applications.HasItem());
            Assert.IsFalse(actualViewModel.SubSites.HasItem());
            Assert.IsFalse(actualViewModel.Companies.HasItem());
            Assert.IsFalse(actualViewModel.CustomerSegments.HasItem());
            Assert.IsFalse(actualViewModel.CustomerSegmentUnits.HasItem());
            Assert.IsFalse(actualViewModel.Publishers.HasItem());
            Assert.IsFalse(actualViewModel.CatalogTransactionTypes.HasItem());
            Assert.AreEqual(new DateTime(DateTime.Now.Year, 1, 1).ToString(DateFormat.InputDateFormat, CultureInfo.InvariantCulture), actualViewModel.StartDate);
            Assert.AreEqual(DateTime.Now.ToString(DateFormat.InputDateFormat, CultureInfo.InvariantCulture), actualViewModel.EndDate);
        }

        /// <summary>
        /// Scenario: Index action has default filter data.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void IndexPageWithDefaultFilterDataTest()
        {
            //Arrange
            MockDefaultCriteriaProviderServiceProxy.Expect(x => x.GetCatalogUsageReportGeneralFilters()).Return(GetCatalogUsageReportData());

            //Act
            var actual = _target.Index() as ViewResult;

            //Assert
            Assert.IsNotNull(actual);
            var actualViewModel = actual.Model as CatalogUsageReportViewModel;
            Assert.IsNotNull(actualViewModel);
            Assert.IsTrue(actualViewModel.Applications.HasItem());
            Assert.IsTrue(actualViewModel.SubSites.HasItem());
            Assert.IsTrue(actualViewModel.Companies.HasItem());
            Assert.IsTrue(actualViewModel.Publishers.HasItem());
            Assert.IsTrue(actualViewModel.ReportPeriods.HasItem());
            Assert.IsTrue(actualViewModel.CatalogTransactionTypes.HasItem());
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
        /// Scenario: Test GetReportData action method to get data with null request.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void GetReportDataWithNullRequestTest()
        {
            //Act
            var actual = _target.GetReportData(null);

            //Assert
            AssertResponse(actual, "No record found. Please select other combination to see the report");
        }

        /// <summary>
        /// Scenario: Test GetReportData action method to get data with invalid start date in request.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void GetReportDataWithInvalidStartDateTest()
        {
            //Arrange
            var request = GetCatalogUsageReportRequest();
            request.StartDate = DateTime.MinValue;

            //Act
            var actual = _target.GetReportData(request);

            //Assert
            AssertResponse(actual, "Start date or end date can not be an empty field.");
        }

        /// <summary>
        /// Scenario: Test GetReportData action method to get data with future date.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void GetReportDataWithFutureDateTest()
        {
            //Arrange
            var request = GetCatalogUsageReportRequest();
            request.EndDate = DateTime.Today.AddDays(1);

            //Act
            var actual = _target.GetReportData(request);

            //Assert
            AssertResponse(actual, "Date must be less than current date");
        }

        /// <summary>
        /// Scenario: Test GetReportData action method to get data with start date earlier than end date.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void GetReportDataWithStartDateEarlierThanEndDateTest()
        {
            //Arrange
            var request = GetCatalogUsageReportRequest();
            request.EndDate = request.EndDate.AddMonths(-2);
            request.StartDate = request.EndDate.AddDays(1);

            //Act
            var actual = _target.GetReportData(request);

            //Assert
            AssertResponse(actual, "Start date must be equal to or earlier than the end date.");
        }

        /// <summary>
        /// Scenario: Test GetReportData action method to get data when date range exceeded the max limit.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void GetReportDataWhenDateRangeExceededMaxLimitTest()
        {
            //Arrange
            var request = GetCatalogUsageReportRequest();
            request.StartDate = request.StartDate.AddDays(-1);

            //Act
            var actual = _target.GetReportData(request);

            //Assert
            AssertResponse(actual, "The date range difference should not be more than 1 year.");
        }

        /// <summary>
        /// Scenario: Test GetReportData action method to get data when invalid report type is assigned.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void GetReportDataWithInvalidReportTypeTest()
        {
            //Arrange
            var request = GetCatalogUsageReportRequest();
            request.ReportType = "Some Random or Null text";

            //Act
            var actual = _target.GetReportData(request);

            //Assert
            AssertResponse(actual, "Invalid data or operation. Please retry.");
        }

        /// <summary>
        /// Scenario: Test GetReportData action method to get Catalog Document usage report data.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void GetCatalogDocumentUsageReportDataTest()
        {
            //Arrange
            var request = GetCatalogUsageReportRequest();
            request.ReportType = CatalogUsageReportType.DocumentUsageReport;
            request.StartDate = new DateTime(2019, 09, 01);
            request.EndDate = new DateTime(2020, 08, 31);
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
            MockCatalogUsageReportServiceProxy.Expect(x => x.GetChart(null)).IgnoreArguments().Return(GetReportDataResponse());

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
            var actualReportData = response.Data as CatalogUsageReportResponse;
            Assert.IsNotNull(actualReportData);
            Assert.IsTrue(actualReportData.Charts.HasItem());
            Assert.IsTrue(!actualReportData.PreviousYearChartData.HasItem());
            Assert.IsTrue(actualReportData.Years.HasItem());
        }

        /// <summary>
        /// Scenario: Test GetReportData action method to get Catalog Check-in Check-out report data.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "CheckOut")]
        [TestMethod]
        public void GetCatalogCheckInCheckOutReportDataTest()
        {
            //Arrange
            var request = GetCatalogUsageReportRequest();
            request.ReportType = CatalogUsageReportType.CheckInCheckOutReport;
            request.CatalogTransactionType = string.Empty;
            request.StartDate = new DateTime(2019, 09, 01);
            request.EndDate = new DateTime(2020, 08, 31);
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
            MockCatalogUsageReportServiceProxy.Expect(x => x.GetChart(null)).IgnoreArguments().Return(GetReportDataResponse());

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
            var actualReportData = response.Data as CatalogUsageReportResponse;
            Assert.IsNotNull(actualReportData);
            Assert.IsTrue(actualReportData.Charts.HasItem());
            Assert.IsTrue(!actualReportData.PreviousYearChartData.HasItem());
            Assert.IsTrue(actualReportData.Years.HasItem());
        }

        /// <summary>
        /// Scenario: Test SendCatalogUsageReportData action method with null request.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void SendCatalogUsageReportDataNullTest()
        {
            //Act
            var actual = _target.SendCatalogUsageReportData(null);

            //Assert
            ValidateResponse(actual, "No record found. Please select other combination to see the report");
        }

        /// <summary>
        /// Scenario: Test SendCatalogUsageReportData action method with invalid start date.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void SendCatalogUsageReportDataWithInvalidStartDateTest()
        {
            //Arrange
            var request = GetCatalogUsageReportRequest();
            request.StartDate = DateTime.MinValue;

            //Act
            var actual = _target.SendCatalogUsageReportData(request);

            //Assert
            ValidateResponse(actual, "Date is not in proper format. Please enter date in proper format");
        }

        /// <summary>
        /// Scenario: Test SendCatalogUsageReportData action method with future end date.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void SendCatalogUsageReportDataWithFutureEndDateTest()
        {
            //Arrange
            var request = GetCatalogUsageReportRequest();
            request.EndDate = DateTime.Today.AddDays(1);

            //Act
            var actual = _target.SendCatalogUsageReportData(request);

            //Assert
            ValidateResponse(actual, "Date must be less than current date");
        }

        /// <summary>
        /// Scenario: Test SendCatalogUsageReportData action method with start date earlier than end date.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void SendCatalogUsageReportDataWithStartDateEarlierThanEndDateTest()
        {
            //Arrange
            var request = GetCatalogUsageReportRequest();
            request.EndDate = request.EndDate.AddMonths(-2);
            request.StartDate = request.EndDate.AddDays(1);

            //Act
            var actual = _target.SendCatalogUsageReportData(request);

            //Assert
            ValidateResponse(actual, "Start date must be equal to or earlier than the end date.");
        }

        /// <summary>
        /// Scenario: Test SendCatalogUsageReportData action method.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void SendCatalogUsageReportDataTest()
        {
            //Arrange
            var request = GetCatalogUsageReportRequest();
            MockCatalogUsageReportServiceProxy.Expect(x => x.SendCatalogUsageReportData(null)).IgnoreArguments();

            //Act
            var actual = _target.SendCatalogUsageReportData(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            var response = actual.Data as JsonResponse;
            Assert.IsNotNull(response);
            Assert.IsTrue(response.Success);
        }

        /// <summary>
        /// Scenario: Test SendCatalogUsageReportData action method when date range exceed max limit.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void SendCatalogUsageReportDataWhenDateRangeExceedMaxLimitTest()
        {
            //Arrange
            var request = GetCatalogUsageReportRequest();
            request.StartDate = request.StartDate.AddDays(-1);

            //Act
            var actual = _target.SendCatalogUsageReportData(request);

            //Assert
            ValidateResponse(actual, "The date range difference should not be more than 1 year.");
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

        #endregion

        #region Test Data

        /// <summary>
        /// Validates the validation response.
        /// </summary>
        /// <param name="actual">The actual.</param>
        /// <param name="expectedMessage">The expected message.</param>
        private static void AssertResponse(JsonResult actual, string expectedMessage)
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
        /// Gets the catalog usage report data.
        /// </summary>
        /// <returns>
        /// Returns Catalog usage report data
        /// </returns>
        private static CatalogUsageReportData GetCatalogUsageReportData()
        {
            var catalogUsageReportData = new CatalogUsageReportData();
            catalogUsageReportData.Applications.AddRange(Applications);
            catalogUsageReportData.SubSiteInformation.AddRange(SubSiteInformation);
            catalogUsageReportData.Companies.AddRange(Companies);
            catalogUsageReportData.CustomerSegmentItems.AddRange(CustomerSegments);
            catalogUsageReportData.CustomerSegmentUnitItems.AddRange(CustomerSegmentUnits);
            catalogUsageReportData.Publishers.AddRange(Publishers);
            return catalogUsageReportData;
        }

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
        /// Gets the companies.
        /// </summary>
        /// <value>
        /// The companies.
        /// </value>
        private static ICollection<CompanyData> Companies => new List<CompanyData>
        {
            new CompanyData{CompanyId = 1, CompanyName = "Legal Intelligence", CompanyType = CompanyType.Regular},
            new CompanyData{CompanyId = 2, CompanyName = "MS Intelligence", CompanyType = CompanyType.Regular},
            new CompanyData{CompanyId = 3, CompanyName = "Internal Company", CompanyType = CompanyType.Pilot}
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
        /// Gets the publishers.
        /// </summary>
        /// <value>
        /// The publishers.
        /// </value>
        private static ICollection<string> Publishers => new List<string> { "Wolters Kluwer", "Kluwer", "BJU", "NJU", "NL-GOV", "Rechpark" };


        /// <summary>
        /// Gets the catalog usage report request.
        /// </summary>
        /// <returns>
        /// Returns Catalog usage report request
        /// </returns>
        private static CatalogUsageReportRequest GetCatalogUsageReportRequest()
        {
            var request = new CatalogUsageReportRequest
            {
                SubSiteId = 1,
                ApplicationId = 1,
                ReportPeriod = ReportPeriod.Quarter,
                ReportOption = SearchReportGroup.CurrentPeriod,
                StartDate = DateTime.Now.AddYears(-1).Date,
                EndDate = DateTime.Now.Date,
                ReportType = CatalogUsageReportType.DocumentUsageReport
            };
            request.CompanyIds.AddRange(new List<int> { 1, 2 });
            request.Publishers.AddRange(new List<string> { Publishers.First(), Publishers.Last() });
            return request;
        }

        /// <summary>
        /// Gets the report data response.
        /// </summary>
        /// <returns>
        /// Returns Catalog usage report response
        /// </returns>
        private static LI.Model.BusinessModel.Reports.CatalogUsage.CatalogUsageReportResponse GetReportDataResponse()
        {
            var response = new LI.Model.BusinessModel.Reports.CatalogUsage.CatalogUsageReportResponse();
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

        #endregion
    }
}
