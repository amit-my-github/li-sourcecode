using LI.Core.Common.Constants;
using LI.Core.Common.Constants.Report;
using LI.Core.Extensions;
using LI.Model.BusinessModel.Company;
using LI.Model.BusinessModel.Reports;
using LI.Model.BusinessModel.Reports.GeneralReport;
using LI.Model.BusinessModel.SubSite;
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
using GeneralReportRequest = LI.Web.Areas.Administrator.Models.Report.GeneralReportRequest;

namespace LI.Web.Test.Areas.Administrator.Controllers.Reports
{
    /// <summary>
    /// General report controller test class
    /// </summary>
    [TestClass]
    public class GeneralReportControllerTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private GeneralReportController _target;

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
            _target = new GeneralReportController
            {
                DefaultCriteriaProviderService = MockDefaultCriteriaProviderServiceProxy,
                GeneralReportServiceProxy = MockGeneralReportServiceProxy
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
            MockDefaultCriteriaProviderServiceProxy.Expect(x => x.GetGeneralReportFilters()).Return(null);

            //Act
            var actual = _target.Index(false) as ViewResult;

            //Assert
            Assert.IsNotNull(actual);
            var actualViewModel = actual.Model as GeneralReportViewModel;
            Assert.IsNotNull(actualViewModel);
            Assert.IsFalse(actualViewModel.Applications.HasItem());
            Assert.IsFalse(actualViewModel.SubSites.HasItem());
            Assert.IsFalse(actualViewModel.Companies.HasItem());
            Assert.IsFalse(actualViewModel.CustomerSegments.HasItem());
            Assert.AreEqual(new DateTime(DateTime.Now.Year, 1, 1).ToString(DateFormat.InputDateFormat, CultureInfo.InvariantCulture), actualViewModel.StartDate);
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
            MockDefaultCriteriaProviderServiceProxy.Expect(x => x.GetGeneralReportFilters()).Return(GetGeneralReportData());

            //Act
            var actual = _target.Index(false) as ViewResult;

            //Assert
            Assert.IsNotNull(actual);
            var actualViewModel = actual.Model as GeneralReportViewModel;
            Assert.IsNotNull(actualViewModel);
            Assert.IsTrue(actualViewModel.Applications.HasItem());
            Assert.IsTrue(actualViewModel.SubSites.HasItem());
            Assert.IsTrue(actualViewModel.Companies.HasItem());
            Assert.IsTrue(actualViewModel.CustomerSegments.HasItem());
            Assert.AreEqual(new DateTime(DateTime.Now.Year, 1, 1).ToString(DateFormat.InputDateFormat, CultureInfo.InvariantCulture), actualViewModel.StartDate);
            Assert.AreEqual(DateTime.Now.ToString(DateFormat.InputDateFormat, CultureInfo.InvariantCulture), actualViewModel.EndDate);
        }

        /// <summary>
        /// Scenario: Test Index action forsales report.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void IndexForSalesReportTest()
        {
            //Arrange
            SessionManager.UserRoles = new List<string>(new[] { UserRole.SalesAdministrator });
            MockDefaultCriteriaProviderServiceProxy.Expect(x => x.GetGeneralReportFilters()).Return(GetGeneralReportData());

            //Act
            var actual = _target.Index(true) as ViewResult;

            //Assert
            Assert.IsNotNull(actual);
            var actualViewModel = actual.Model as GeneralReportViewModel;
            Assert.IsNotNull(actualViewModel);
            Assert.IsTrue(actualViewModel.Applications.HasItem());
            Assert.IsTrue(actualViewModel.SubSites.HasItem());
            Assert.IsTrue(actualViewModel.Companies.HasItem());
            Assert.IsTrue(actualViewModel.CustomerSegments.HasItem());
            Assert.AreEqual(new DateTime(DateTime.Now.Year, 1, 1).ToString(DateFormat.InputDateFormat, CultureInfo.InvariantCulture), actualViewModel.StartDate);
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
            var request = GetGeneralReportRequest();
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
            var request = GetGeneralReportRequest();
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
            var request = GetGeneralReportRequest();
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
            var request = GetGeneralReportRequest();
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
            var request = GetGeneralReportRequest();
            request.StartDate = new DateTime(2019, 09, 01);
            request.EndDate = new DateTime(2020, 08, 31);
            MockGeneralReportServiceProxy.Expect(x => x.GetChartData(null)).IgnoreArguments().Return(GetReportDataResponse());
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator, UserRole.SalesAdministrator });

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
            var actualReportData = response.Data as GeneralReportResponse;
            Assert.IsNotNull(actualReportData);
            Assert.IsTrue(actualReportData.Charts.HasItem());
            Assert.IsTrue(!actualReportData.PreviousYearChartData.HasItem());
            Assert.IsTrue(!actualReportData.UniqueUsers.HasItem());
            Assert.IsTrue(actualReportData.Years.HasItem());
        }

        /// <summary>
        /// Scenario: Test GetGeneralInfoReportData action method to get data for general report.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void GetGeneralInfoReportDataTest()
        {
            //Arrange
            var request = GetGeneralInfoReportRequest();
            MockGeneralReportServiceProxy.Expect(x => x.GetCompanyDetailsForGeneralReport(null)).IgnoreArguments().Return(GeneralInfoReportResponse());

            //Act
            var actual = _target.GetGeneralInfoReportData(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            var response = actual.Data as JsonResponse;
            Assert.IsNotNull(response);
            Assert.IsTrue(response.Success);
            Assert.IsNotNull(response.Data);
            var actualReportData = response.Data as GeneralReportData;
            Assert.IsNotNull(actualReportData);
            Assert.IsNotNull(actualReportData.Companies);
        }

        /// <summary>
        /// Scenario: Test GetGeneralInfoReportData action method to get data for general report for university type company.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void GetGeneralInfoReportDataForUniversityCompanyTypeTest()
        {
            //Arrange
            var request = GetGeneralInfoReportRequest();
            MockGeneralReportServiceProxy.Expect(x => x.GetCompanyDetailsForGeneralReport(null)).IgnoreArguments().Return(GeneralInfoReportForUniversityResponse());

            //Act
            var actual = _target.GetGeneralInfoReportData(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            var response = actual.Data as JsonResponse;
            Assert.IsNotNull(response);
            Assert.IsTrue(response.Success);
            Assert.IsNotNull(response.Data);
            var actualReportData = response.Data as GeneralReportData;
            Assert.IsNotNull(actualReportData);
            Assert.IsNotNull(actualReportData.Companies);
        }

        /// <summary>
        /// Scenario: Test GetGeneralInfoReportData action method to get data for general report for university type company.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void GetGeneralInfoReportDataForGovernmentCompanyTypeTest()
        {
            //Arrange
            var request = GetGeneralInfoReportRequest();
            MockGeneralReportServiceProxy.Expect(x => x.GetCompanyDetailsForGeneralReport(null)).IgnoreArguments().Return(GeneralInfoReportForGovernmentResponse());

            //Act
            var actual = _target.GetGeneralInfoReportData(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            var response = actual.Data as JsonResponse;
            Assert.IsNotNull(response);
            Assert.IsTrue(response.Success);
            Assert.IsNotNull(response.Data);
            var actualReportData = response.Data as GeneralReportData;
            Assert.IsNotNull(actualReportData);
            Assert.IsNotNull(actualReportData.Companies);
        }

        /// <summary>
        /// Scenario: Test GetNetPromoterScoreChartData action method to get data with null request.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void GetNetPromoterScoreChartDataWithNullRequestTest()
        {
            //Act
            var actual = _target.GetNetPromoterScoreChartData(null);

            //Assert
            AssertValidationResponse(actual, "No record found. Please select other combination to see the report");
        }

        /// <summary>
        /// Scenario: Test "GetNetPromoterScoreChartData" Index action for non sales admmin unauthorized.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void GetNetPromoterScoreChartDataNonSalesAdminUnauthorizedTest()
        {
            //Arrange
            var request = NetPromoterScoreReportRequest;
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });

            //Act
            var actual = _target.GetNetPromoterScoreChartData(request);

            //Assert
            AssertValidationResponse(actual, "No record found. Please select other combination to see the report");
        }

        /// <summary>
        /// Scenario: Test GetNetPromoterScoreChartData action method to get the net promoter score chart data.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void GetNetPromoterScoreChartDataTest()
        {
            //Arrange
            SessionManager.UserRoles = new List<string>(new[] { UserRole.SalesAdministrator });
            var request = NetPromoterScoreReportRequest;
            MockGeneralReportServiceProxy.Expect(x => x.GetNetPromoterScoreChartData(null)).IgnoreArguments().Return(GetNetPromoterScoreChartReportResponse);

            //Act
            var actual = _target.GetNetPromoterScoreChartData(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            var response = actual.Data as JsonResponse;
            Assert.IsNotNull(response);
            Assert.IsTrue(response.Success);
            Assert.IsNotNull(response.Data);
            var actualReportData = response.Data as GeneralReportResponse;
            Assert.IsNotNull(actualReportData);
            Assert.IsTrue(actualReportData.Scores.HasItem());
            Assert.IsFalse(actualReportData.PreviousYearScores.HasItem());
            Assert.IsFalse(actualReportData.Charts.HasItem());
            Assert.IsFalse(actualReportData.PreviousYearChartData.HasItem());
            Assert.IsFalse(actualReportData.UniqueUsers.HasItem());
            Assert.IsFalse(actualReportData.Years.HasItem());
        }

        /// <summary>
        /// Scenario: Test GetUniqueUserVisitsChartData action method to get data with null request.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void GetUniqueUserVisitsChartDataWithNullRequestTest()
        {
            //Act
            var actual = _target.GetUniqueUserVisitsChartData(null);

            //Assert
            AssertValidationResponse(actual, "No record found. Please select other combination to see the report");
        }

        /// <summary>
        /// Scenario: Test "GetUniqueUserVisitsChartData" Index action for non sales admmin unauthorized.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void GetUniqueUserVisitsChartDataNonSalesAdminUnauthorizedTest()
        {
            //Arrange
            var request = NetPromoterScoreReportRequest;
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });

            //Act
            var actual = _target.GetUniqueUserVisitsChartData(request);

            //Assert
            AssertValidationResponse(actual, "No record found. Please select other combination to see the report");
        }

        /// <summary>
        /// Scenario: Test GetUniqueUserVisitsChartData action method to get the unique user visits chart data.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void GetUniqueUserVisitsChartDataTest()
        {
            //Arrange
            SessionManager.UserRoles = new List<string>(new[] { UserRole.SalesAdministrator });
            var request = NetPromoterScoreReportRequest;
            MockGeneralReportServiceProxy.Expect(x => x.GetUniqueUserVisitsChartData(null)).IgnoreArguments().Return(GetReportDataResponseForUniqueUserVisits());

            //Act
            var actual = _target.GetUniqueUserVisitsChartData(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            var response = actual.Data as JsonResponse;
            Assert.IsNotNull(response);
            Assert.IsTrue(response.Success);
            Assert.IsNotNull(response.Data);
            var actualReportData = response.Data as GeneralReportResponse;
            Assert.IsNotNull(actualReportData);
            Assert.IsTrue(actualReportData.Charts.HasItem());
            Assert.IsTrue(!actualReportData.PreviousYearChartData.HasItem());
            Assert.IsTrue(!actualReportData.UniqueUsers.HasItem());
            Assert.IsTrue(actualReportData.Years.HasItem());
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
        /// Gets the general report request.
        /// </summary>
        /// <returns>
        /// Returns general report request
        /// </returns>
        private static GeneralReportRequest GetGeneralReportRequest()
        {
            var request = new GeneralReportRequest
            {
                SubSiteId = 0,
                ApplicationId = 0,
                ReportPeriod = ReportPeriod.Quarter,
                ReportOption = SearchReportGroup.CurrentPeriod,
                StartDate = DateTime.Now.AddDays(-365).Date,
                EndDate = DateTime.Now.Date,
                EventId = { 1 }
            };
            request.CompanyIds.AddRange(new List<int> { 1, 2 });
            return request;
        }

        /// <summary>
        /// Gets the report data response.
        /// </summary>
        /// <returns>
        /// Returns general report data
        /// </returns>
        private static GeneralReportData GetReportDataResponse()
        {
            var response = new GeneralReportData();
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

        /// <summary>
        /// Gets the general report data.
        /// </summary>
        /// <returns>
        /// Returns general report data
        /// </returns>
        private static GeneralReportData GetGeneralReportData()
        {
            var generalReportData = new GeneralReportData();
            generalReportData.Applications.AddRange(Applications);
            generalReportData.SubSiteInformation.AddRange(SubSiteInformation);
            generalReportData.CustomerSegmentItems.AddRange(CustomerSegments);
            generalReportData.Companies.AddRange(Companies);
            generalReportData.CustomerSegmentUnitItems.AddRange(CustomerSegmentUnits);
            return generalReportData;
        }

        /// <summary>
        /// Gets the applications.
        /// </summary>
        /// <value>
        /// The applications.
        /// </value>
        private static ICollection<LI.Model.BusinessModel.Reports.Application> Applications => new List<LI.Model.BusinessModel.Reports.Application>
        {
            new LI.Model.BusinessModel.Reports.Application {Id = 0, ApplicationName = "All applications"},
            new LI.Model.BusinessModel.Reports.Application {Id = 1, ApplicationName = "Web"},
            new LI.Model.BusinessModel.Reports.Application {Id = 2, ApplicationName = "API"}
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
            new CompanyData{CompanyId = 2, CompanyName = "MS Company", CompanyType = CompanyType.Regular},
            new CompanyData{CompanyId = 3, CompanyName = "Internal Company", CompanyType = CompanyType.Pilot}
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
        /// Gets the get general information report request.
        /// </summary>
        /// <returns></returns>
        private static GeneralReportRequest GetGeneralInfoReportRequest()
        {
            var request = new GeneralReportRequest();
            request.CompanyIds.AddRange(new List<int> { 1, 2 });
            return request;
        }

        /// <summary>
        /// Generals the information report response.
        /// </summary>
        /// <returns></returns>
        private static GeneralReportData GeneralInfoReportResponse()
        {
            var companyDetails = new List<CompanyData>();
            var generalReportData = new GeneralReportData();
            var companyDetail = new CompanyData()
            {
                CompanyName = "P company",
                CompanyType = "REGULAR",
                PilotType = null,
                ContractStartDate = DateTime.Now,
                ContractEndDate = DateTime.Now,
                MaximumUser = 100,
                SapId = "12345",
                TotalUsers = 12,
                SessionRequestVariable = null
            };
            companyDetails.Add(companyDetail);
            generalReportData.Companies.AddRange(companyDetails);
            return generalReportData;
        }

        /// <summary>
        /// Generals the information report for university response.
        /// </summary>
        /// <returns>
        /// Returns General report data
        /// </returns>
        private static GeneralReportData GeneralInfoReportForUniversityResponse()
        {
            var companyDetails = new List<CompanyData>();
            var generalReportData = new GeneralReportData();
            var companyDetail = new CompanyData()
            {
                CompanyName = "P company",
                CompanyType = "UNIVERSITY",
                PilotType = "INTERNAL",
                ContractStartDate = DateTime.Now,
                ContractEndDate = DateTime.Now,
                MaximumUser = 100,
                SapId = "12345",
                TotalUsers = 12,
                SessionRequestVariable = null
            };
            companyDetails.Add(companyDetail);
            generalReportData.Companies.AddRange(companyDetails);
            return generalReportData;
        }

        /// <summary>
        /// Generals the information report for university response.
        /// </summary>
        /// <returns>
        /// Returns General report data
        /// </returns>
        private static GeneralReportData GeneralInfoReportForGovernmentResponse()
        {
            var companyDetails = new List<CompanyData>();
            var generalReportData = new GeneralReportData();
            var companyDetail = new CompanyData()
            {
                CompanyName = "P company",
                CompanyType = "GOVERNMENT",
                PilotType = "CUSTOMER",
                ContractStartDate = DateTime.Now,
                ContractEndDate = DateTime.Now,
                MaximumUser = 100,
                SapId = "12345",
                TotalUsers = 12,
                SessionRequestVariable = null
            };
            companyDetails.Add(companyDetail);
            generalReportData.Companies.AddRange(companyDetails);
            return generalReportData;
        }

        /// <summary>
        /// Gets the net promoter score report request.
        /// </summary>
        /// <value>
        /// The net promoter score report request.
        /// </value>
        private static GeneralReportRequest NetPromoterScoreReportRequest => new GeneralReportRequest
        {
            ReportOption = SearchReportGroup.CurrentPeriod
        };

        /// <summary>
        /// Gets the get net promoter score chart report response.
        /// </summary>
        /// <value>
        /// The get net promoter score chart report response.
        /// </value>
        private static GeneralReportData GetNetPromoterScoreChartReportResponse => new GeneralReportData
        {
            Scores = { 21, 35, 15, 0, 0, 0, 0, 0, 6, 8, 56, 14, 10 }
        };

        /// <summary>
        /// Gets the report data response for unique user visits.
        /// </summary>
        /// <returns>
        /// Returns unique user visits report data
        /// </returns>
        private static GeneralReportData GetReportDataResponseForUniqueUserVisits()
        {
            var response = new GeneralReportData();
            response.Charts.AddRange(new List<LI.Model.BusinessModel.Reports.ChartData>
            {
                new LI.Model.BusinessModel.Reports.ChartData {Name = "2020-07", Count = 4824},
                new LI.Model.BusinessModel.Reports.ChartData {Name = "2020-08", Count = 512},
                new LI.Model.BusinessModel.Reports.ChartData {Name = "2020-09", Count = 24},
                new LI.Model.BusinessModel.Reports.ChartData {Name = "2020-10", Count = 214},
                new LI.Model.BusinessModel.Reports.ChartData {Name = "2020-11", Count = 654},
                new LI.Model.BusinessModel.Reports.ChartData {Name = "2020-12", Count = 1},
                new LI.Model.BusinessModel.Reports.ChartData {Name = "2021-01", Count = 321},
                new LI.Model.BusinessModel.Reports.ChartData {Name = "2021-02", Count = 54},
                new LI.Model.BusinessModel.Reports.ChartData {Name = "2021-03", Count = 64},
                new LI.Model.BusinessModel.Reports.ChartData {Name = "2021-04", Count = 45},
                new LI.Model.BusinessModel.Reports.ChartData {Name = "2021-05", Count = 87},
                new LI.Model.BusinessModel.Reports.ChartData {Name = "2021-06", Count = 87},
                new LI.Model.BusinessModel.Reports.ChartData {Name = "2021-07", Count = 465}
            });
            response.Years.AddRange(new List<string> { "2020-07,2020-08,2020-09,2020-10,2020-11,2020-12,2020-01,2020-02,2020-03,2020-04,2020-05,2021-06,2021-07" });
            return response;
        }

        #endregion

    }
}
