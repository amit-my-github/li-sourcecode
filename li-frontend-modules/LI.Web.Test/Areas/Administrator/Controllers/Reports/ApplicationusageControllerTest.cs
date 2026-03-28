using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Model.BusinessModel.Company;
using LI.Model.BusinessModel.Reports;
using LI.Model.BusinessModel.SubSite;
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
using System.Web;
using System.Web.Mvc;

namespace LI.Web.Test.Areas.Administrator.Controllers.Reports
{
    /// <summary>
    /// Application usage controller test class.
    /// </summary>
    [TestClass]
    public class ApplicationUsageControllerTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target controller
        /// </summary>
        private ApplicationUsageController _target;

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
            _target = new ApplicationUsageController
            {
                DefaultCriteriaProviderServiceProxy = MockDefaultCriteriaProviderServiceProxy,
                ApplicationUsageReportServiceProxy = MockApplicationUsageReportServiceProxy,
                DepartmentAndFunctionListProviderServiceProxy = MockDepartmentAndFunctionProviderServiceProxy,
                CompanyManagementServiceProxy = MockCompanyManagementServiceProxy,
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

        #region Methods

        /// <summary>
        /// Scenario: Test Index action for li Admin.
        /// Expectation: Result and its viewmodel should not be null.
        /// </summary>
        [TestMethod]
        public void IndexForliAdminTest()
        {
            //Arrange
            var applications = ApplicationUsageReportDataForCompanyAdmin.Applications as List<LI.Model.BusinessModel.Reports.Application>;
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
            SessionManager.CompanyId = 2;
            MockDefaultCriteriaProviderServiceProxy.Expect(x => x.GetApplicationReportData(null)).Return(ApplicationUsageReportData);

            //Act
            var actual = _target.Index() as ViewResult;

            //Assert
            Assert.IsNotNull(actual);
            var model = actual.Model as ApplicationUsageReportViewModel;
            Assert.IsNotNull(model);
            if (applications != null)
            {
                Assert.AreEqual((object)applications[0].ApplicationName, model.Applications.ElementAt(0).ApplicationName);
            }
            Assert.AreEqual(ApplicationUsageReportData.SubSiteInformation.ElementAt(0).Name, model.SubSites.ElementAt(1).Name);
        }

        /// <summary>
        /// Scenario: Test Index action for company Admin.
        /// Expectation: Result and its viewmodel should not be null.
        /// </summary>
        [TestMethod]
        public void IndexForCompanyAdminTest()
        {
            //Arrange
            var applications = ApplicationUsageReportDataForCompanyAdmin.Applications as List<LI.Model.BusinessModel.Reports.Application>;
            SessionManager.UserRoles = new List<string>(new[] { UserRole.CompanyAdministrator });
            SessionManager.CompanyId = 2;
            MockDefaultCriteriaProviderServiceProxy.Expect(x => x.GetApplicationReportData(2)).Return(ApplicationUsageReportDataForCompanyAdmin);

            //Act
            var actual = _target.Index() as ViewResult;

            //Assert
            Assert.IsNotNull(actual);
            var model = actual.Model as ApplicationUsageReportViewModel;
            Assert.IsNotNull(model);
            if (applications != null)
            {
                Assert.AreEqual((object)applications[0].ApplicationName, model.Applications.ElementAt(0).ApplicationName);
            }
            Assert.AreEqual(ApplicationUsageReportDataForCompanyAdmin.SubSiteInformation.ElementAt(0).Name, model.SubSites.ElementAt(1).Name);
        }

        /// <summary>
        /// Scenario: Test auto complete company list.
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void AutoCompleteCompanyListLiAdminTest()
        {
            // Arrange
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
            var query = string.Empty;
            MockCompanyManagementServiceProxy.Expect(x => x.GetCompaniesByName(string.Empty, false, SessionManager.CompanyId ?? 0, true)).Return(CompanyData).IgnoreArguments();

            //Act
            var actual = _target.AutoCompleteCompanyList(query) as JsonNetActionResult;

            //Assert
            Assert.IsNotNull(actual);
            var model = actual.Data as AutoCompleteResultsAdvance;
            Assert.IsNotNull(model);
            Assert.AreEqual(model.Suggestions[0].Data, CompanyData[0].CompanyId.ToString(CultureInfo.InvariantCulture));
        }

        /// <summary>
        /// Scenario: Test Getdepartment data action 
        /// Expectation: Department data should not be null.
        /// </summary>
        [TestMethod]
        public void GetDepartmentLiAdminTest()
        {
            // Arrange
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
            MockDepartmentAndFunctionProviderServiceProxy.Expect(x => x.GetDepartmentData(DepartmentRequest)).Return(DepartmentList).IgnoreArguments();

            // Act
            var actual = _target.GetDepartment(DepartmentRequest) as JsonResult;

            // Assert
            CheckResponse(actual);
        }

        /// <summary>
        /// Scenario: Test Getdepartment data action 
        /// Expectation: Department data should not be null.
        /// </summary>
        [TestMethod]
        public void GetDepartmentCompanyAdminTest()
        {
            // Arrange
            SessionManager.UserRoles = new List<string>(new[] { UserRole.CompanyAdministrator });
            MockDepartmentAndFunctionProviderServiceProxy.Expect(x => x.GetDepartmentData(DepartmentRequest)).Return(DepartmentList).IgnoreArguments();

            // Act
            var actual = _target.GetDepartment(DepartmentRequest) as JsonResult;

            // Assert
            CheckResponse(actual);
        }

        /// <summary>
        /// Scenario: Test Getdepartment data action with null response.
        /// Expectation: Department data should not be null.
        /// </summary>
        [TestMethod]
        public void GetDepartmentWithNullResponseTest()
        {
            // Arrange
            SessionManager.UserRoles = new List<string>(new[] { UserRole.CompanyAdministrator });
            MockDepartmentAndFunctionProviderServiceProxy.Expect(x => x.GetDepartmentData(DepartmentRequestForNoRecord)).Return(DepartmentandFunctionDataWithoutData).IgnoreArguments();

            // Act
            var actual = _target.GetDepartment(DepartmentRequestForNoRecord) as JsonResult;

            // Assert
            CheckResponse(actual);
        }

        /// <summary>
        /// Scenario: Test Get function data action 
        /// Expectation: Function data should not be null.
        /// </summary>
        [TestMethod]
        public void GetFunctionLiAdminTest()
        {
            // Arrange
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
            MockDepartmentAndFunctionProviderServiceProxy.Expect(x => x.GetFunctionData(FunctionRequest)).Return(FunctionList).IgnoreArguments();

            // Act
            var actual = _target.GetFunction(2, "1") as JsonResult;

            // Assert
            CheckResponse(actual);
        }

        /// <summary>
        /// Scenario: Test Get function data action 
        /// Expectation: Function data should not be null.
        /// </summary>
        [TestMethod]
        public void GetFunctionCompanyAdminTest()
        {
            // Arrange
            SessionManager.UserRoles = new List<string>(new[] { UserRole.CompanyAdministrator });
            MockDepartmentAndFunctionProviderServiceProxy.Expect(x => x.GetFunctionData(FunctionRequest)).Return(FunctionList).IgnoreArguments();

            // Act
            var actual = _target.GetFunction(2, "1") as JsonResult;

            // Assert
            CheckResponse(actual);
        }

        /// <summary>
        /// Scenario: Test Get function data action with null response.
        /// Expectation: Function data should not be null.
        /// </summary>
        [TestMethod]
        public void GetFunctionWithNullResponseTest()
        {
            // Arrange
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
            MockDepartmentAndFunctionProviderServiceProxy.Expect(x => x.GetFunctionData(FunctionRequest)).Return(DepartmentandFunctionDataWithoutData).IgnoreArguments();

            // Act
            var actual = _target.GetFunction(2, "1") as JsonResult;

            // Assert
            CheckResponse(actual);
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
            MockApplicationUsageReportServiceProxy.Expect(x => x.GetChart(ApplicationUsageMonthReport)).Return(ApplicationUsageReportData).IgnoreArguments();

            // Act
            var actual = _target.GetReportData(ApplicationUsageMonthReport) as JsonResult;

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
            MockApplicationUsageReportServiceProxy.Expect(x => x.GetChart(ApplicationUsageQuarterReport)).Return(ApplicationUsageReportData).IgnoreArguments();

            // Act
            var actual = _target.GetReportData(ApplicationUsageQuarterReport) as JsonResult;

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
            MockApplicationUsageReportServiceProxy.Expect(x => x.GetChart(ApplicationUsageWeekReport)).Return(ApplicationUsageReportData).IgnoreArguments();

            // Act
            var actual = _target.GetReportData(ApplicationUsageWeekReport) as JsonResult;

            // Assert
            CheckResponse(actual);
        }

        /// <summary>
        /// Scenario: Test Get chart yearly data action 
        /// Expectation: Chart data should not be null.
        /// </summary>
        [TestMethod]
        public void GetChartYearReportTest()
        {
            // Arrange
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
            MockApplicationUsageReportServiceProxy.Expect(x => x.GetChart(ApplicationUsageYearReport)).Return(ApplicationUsageReportData).IgnoreArguments();

            // Act
            var actual = _target.GetReportData(ApplicationUsageYearReport) as JsonResult;

            // Assert
            CheckResponse(actual);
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
            MockApplicationUsageReportServiceProxy.Expect(x => x.GetChart(ApplicationUsageMonthReport)).Return(ApplicationUsageReportData).IgnoreArguments();

            // Act
            var actual = _target.GetReportData(ApplicationUsageMonthReportWithInvalidDate) as JsonResult;

            // Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(false, actual.GetObject<bool>("success"));
            Assert.IsTrue(actual.GetObject<string>("errorMessage").IndexOf(TextResources.ReportDateNotValidMessage, StringComparison.Ordinal) > -1);
        }

        /// <summary>
        /// Scenario: Test Get drill down data action 
        /// Expectation: Drill down data should not be null.
        /// </summary>
        [TestMethod]
        public void GetDrilldownTest()
        {
            // Arrange
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
            MockApplicationUsageReportServiceProxy.Expect(x => x.GetDrilldown(ApplicationUsageYearReport)).Return(ApplicationUsageReportData).IgnoreArguments();

            // Act
            var actual = _target.GetDrilldownReportData(ApplicationUsageYearReport) as JsonResult;

            // Assert
            CheckResponse(actual);
        }

        /// <summary>
        /// Scenario: Test SendApplicationUsageReport method for li admin.
        /// Expectation: Result should return excel file.
        /// </summary>
        [TestMethod]
        public void SendApplicationUsageReportLiAdminTest()
        {
            //Arrange
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
            SessionManager.CompanyId = 1;
            MockApplicationUsageReportServiceProxy.Expect(x => x.SendApplicationUsageReport(ApplicationUsageYearReport)).IgnoreArguments();

            //Act
            var actual = _target.SendApplicationUsageReport(ApplicationUsageReportViewModel);

            //Assert
            CheckResponse(actual);
        }

        /// <summary>
        /// Scenario: Test SendApplicationUsageReport method for company admin.
        /// Expectation: Result should return excel file.
        /// </summary>
        [TestMethod]
        public void SendApplicationUsageReportCompanyAdminTest()
        {
            //Arrange
            SessionManager.UserRoles = new List<string>(new[] { UserRole.CompanyAdministrator });
            SessionManager.CompanyId = 1;
            MockApplicationUsageReportServiceProxy.Expect(x => x.SendApplicationUsageReport(ApplicationUsageYearReport)).IgnoreArguments();

            //Act
            var actual = _target.SendApplicationUsageReport(ApplicationUsageReportViewModel);

            //Assert
            CheckResponse(actual);
        }

        /// <summary>
        /// Scenario: Test SendApplicationUsageReport method without company identifier.
        /// Expectation: Result should return excel file.
        /// </summary>
        [TestMethod]
        public void SendApplicationUsageReportNullCompanyIdTest()
        {
            //Arrange
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
            SessionManager.CompanyId = 1;
            MockApplicationUsageReportServiceProxy.Expect(x => x.SendApplicationUsageReport(ApplicationUsageYearReport)).IgnoreArguments();

            //Act
            var actual = _target.SendApplicationUsageReport(ApplicationUsageReportNullCompanyIdViewModel);

            //Assert
            CheckResponse(actual);
        }

        /// <summary>
        /// Scenario: Test SendApplicationUsageReport method for selected invalid date.
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void SendApplicationUsageReportReportForSelectedInvalidDateTest()
        {
            //Arrange
            SessionManager.UserRoles = new List<string>(new[] { UserRole.CompanyAdministrator });
            SessionManager.CompanyId = 1;
            MockApplicationUsageReportServiceProxy.Expect(x => x.SendApplicationUsageReport(ApplicationUsageYearReport)).IgnoreArguments();

            //Act
            var actual = _target.SendApplicationUsageReport(ApplicationUsageReportViewModelForInvalidDate);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(false, actual.GetObject<bool>("success"));
            Assert.IsTrue(actual.GetObject<string>("errorMessage").IndexOf(TextResources.ReportDateNotValidMessage, StringComparison.Ordinal) > -1);
        }

        /// <summary>
        /// Scenario: Test SendApplicationUsageReport method when solr exception
        /// Expectation: Result should not be null and returns the error message.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "SolrException")]
        [TestMethod]
        public void SendApplicationUsageReportWhenSolrExceptionTest()
        {
            //Arrange
            SessionManager.UserRoles = new List<string>(new[] { UserRole.CompanyAdministrator });
            SessionManager.CompanyId = 2;
            SessionManager.IsPublisherLogOn = true;
            MockApplicationUsageReportServiceProxy.Expect(x => x.SendApplicationUsageReport(null)).IgnoreArguments().Throw(new HttpException("org.apache.solr.common.SolrException")).IgnoreArguments();
            MockLoggingManager.Expect(x => x.LogErrorMessage(string.Empty, MockHttpContextBase)).IgnoreArguments();

            // Act
            var actual = _target.SendApplicationUsageReport(ApplicationUsageReportViewModel);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(false, actual.GetObject<bool>("success"));
            Assert.IsTrue(actual.GetObject<string>("errorMessage").IndexOf(TextResources.ClientSideApplicationErrorMessage, StringComparison.Ordinal) > -1);
        }

        /// <summary>
        /// Scenario: Test method for verifying nullable. 
        /// Expectation: Result should not be null and response as expected.
        /// </summary>
        [TestMethod]
        public void SendSourceUsageReportNullTest()
        {
            // Act
            var actual = _target.SendApplicationUsageReport(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            Assert.AreEqual(false, actual.GetObject<bool>("success"));
        }

        /// <summary>
        /// Scenario: Test SendApplicationUsageReport method where selected date is invalid 
        /// Expectation: Chart data should not be null.
        /// </summary>
        [TestMethod]
        public void SendApplicationUsageReportForSelectedInvalidDateTest()
        {
            // Arrange
            SessionManager.UserRoles = new List<string>(new[] { UserRole.CompanyAdministrator });
            MockApplicationUsageReportServiceProxy.Expect(x => x.SendApplicationUsageReport(ApplicationUsageYearReport)).IgnoreArguments();

            // Act
            var actual = _target.SendApplicationUsageReport(ApplicationUsageReportViewModelForInvalidDate);

            // Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(false, actual.GetObject<bool>("success"));
            Assert.IsTrue(actual.GetObject<string>("errorMessage").IndexOf(TextResources.ReportDateNotValidMessage, StringComparison.Ordinal) > -1);
        }

        #endregion

        #region TestData

        /// <summary>
        /// Gets the application usage week report.
        /// </summary>
        /// <value>
        /// The application usage week report.
        /// </value>
        public static ApplicationUsageReportRequest ApplicationUsageWeekReport
        {

            get
            {
                const string startDate = "02-01-2014";
                const string endDate = "02-01-2014";
                return new ApplicationUsageReportRequest
                {
                    ApplicationId = 1,
                    CompanyIds = new List<int> { 1, 2, 3 },
                    DepartmentName = "IT",
                    FunctionName = "IT",
                    StartDate = Convert.ToDateTime(startDate, CultureInfo.InvariantCulture).Date,
                    EndDate = Convert.ToDateTime(endDate, CultureInfo.InvariantCulture).Date,
                    ReportPeriod = ReportPeriod.Week,
                    FilterQueryData = FirstFilterQueryData,
                    SubSiteId = null,
                    SearchTypeIds = new List<string> { "31", "32", "34" }
                };
            }
        }

        /// <summary>
        /// Gets the company data.
        /// </summary>
        /// <value>
        /// The company data.
        /// </value>
        public static List<CompanyData> CompanyData
        {
            get
            {
                return new List<CompanyData>
                    {
                        new CompanyData{CompanyId = 1,CompanyName = "comp1",CompanyType = "GOVERNMENT"}
                    };
            }
        }

        /// <summary>
        /// Gets the application usage quarter report.
        /// </summary>
        /// <value>
        /// The application usage quarter report.
        /// </value>
        public static ApplicationUsageReportRequest ApplicationUsageQuarterReport
        {
            get
            {
                const string startDate = "02-01-2014";
                const string endDate = "02-01-2014";
                return new ApplicationUsageReportRequest
                {
                    ApplicationId = 1,
                    CompanyIds = null,
                    DepartmentName = "IT",
                    FunctionName = "IT",
                    StartDate = Convert.ToDateTime(startDate, CultureInfo.InvariantCulture).Date,
                    EndDate = Convert.ToDateTime(endDate, CultureInfo.InvariantCulture).Date,
                    ReportPeriod = ReportPeriod.Quarter,
                    FilterQueryData = FirstFilterQueryData,
                    SubSiteId = null,
                    SearchTypeIds = new List<string> { "31", "32", "34" }
                };
            }
        }

        /// <summary>
        /// Gets the application usage month report.
        /// </summary>
        /// <value>
        /// The application usage month report.
        /// </value>
        public static ApplicationUsageReportRequest ApplicationUsageMonthReport
        {
            get
            {
                const string startDate = "02-01-2014";
                const string endDate = "02-01-2014";
                return new ApplicationUsageReportRequest
                {
                    ApplicationId = 1,
                    CompanyIds = null,
                    DepartmentName = "IT",
                    FunctionName = "IT",
                    StartDate = Convert.ToDateTime(startDate, CultureInfo.InvariantCulture).Date,
                    EndDate = Convert.ToDateTime(endDate, CultureInfo.InvariantCulture).Date,
                    ReportPeriod = ReportPeriod.Month,
                    FilterQueryData = FirstFilterQueryData,
                    SubSiteId = null,
                    SearchTypeIds = new List<string> { "31", "32", "34" }
                };
            }
        }

        /// <summary>
        /// Gets the application usage month report with invalid date.
        /// </summary>
        /// <value>
        /// The application usage month report with invalid date.
        /// </value>
        public static ApplicationUsageReportRequest ApplicationUsageMonthReportWithInvalidDate
        {
            get
            {
                return new ApplicationUsageReportRequest
                {
                    ApplicationId = 1,
                    CompanyIds = null,
                    DepartmentName = "IT",
                    FunctionName = "IT",
                    StartDate = DateTime.Now.Date,
                    EndDate = DateTime.Now.AddYears(12),
                    ReportPeriod = ReportPeriod.Month,
                    FilterQueryData = FirstFilterQueryData,
                    SubSiteId = null,
                    SearchTypeIds = new List<string> { "31", "32", "34" }
                };
            }
        }

        /// <summary>
        /// Gets the application usage month report.
        /// </summary>
        /// <value>
        /// The application usage month report.
        /// </value>
        public static ApplicationUsageReportRequest ApplicationUsageYearReport
        {
            get
            {
                const string startDate = "02-01-2014";
                const string endDate = "02-01-2014";
                return new ApplicationUsageReportRequest
                {
                    ApplicationId = 1,
                    CompanyIds = null,
                    DepartmentName = "IT",
                    FunctionName = "IT",
                    StartDate = Convert.ToDateTime(startDate, CultureInfo.InvariantCulture).Date,
                    EndDate = Convert.ToDateTime(endDate, CultureInfo.InvariantCulture).Date,
                    ReportPeriod = ReportPeriod.Year,
                    FilterQueryData = FirstFilterQueryData,
                    SubSiteId = null,
                    SearchTypeIds = new List<string> { "31", "32", "34" }
                };
            }
        }

        /// <summary>
        /// Gets the years.
        /// </summary>
        /// <value>
        /// The years.
        /// </value>
        public static List<string> FirstFilterQueryData
        {
            get
            {
                return new List<string>
                    {
                        "2015","01"

                    };
            }
        }

        /// <summary>
        /// Gets the application usage report data.
        /// </summary>
        /// <value>
        /// The application usage report data.
        /// </value>
        private static ApplicationUsageReportData ApplicationUsageReportData
        {
            get
            {
                var applicationUsageReportData = new ApplicationUsageReportData();
                applicationUsageReportData.Applications.AddRange(ApplicationData);
                applicationUsageReportData.SubSiteInformation.AddRange(SubSiteInformations);
                applicationUsageReportData.ChartData.AddRange(ChartData);
                return applicationUsageReportData;
            }
        }

        /// <summary>
        /// Gets the application usage report data for company admin.
        /// </summary>
        /// <value>
        /// The application usage report data for company admin.
        /// </value>
        private static ApplicationUsageReportData ApplicationUsageReportDataForCompanyAdmin
        {
            get
            {
                var applicationUsageReportData = new ApplicationUsageReportData();
                applicationUsageReportData.Applications.AddRange(ApplicationData);
                applicationUsageReportData.SubSiteInformation.AddRange(SubSiteInformationsForCompanyAdmin);
                applicationUsageReportData.ChartData.AddRange(ChartData);
                return applicationUsageReportData;
            }
        }

        /// <summary>
        /// Gets the departmentand function data without data.
        /// </summary>
        /// <value>
        /// The departmentand function data without data.
        /// </value>
        private static List<string> DepartmentandFunctionDataWithoutData
        {
            get { return null; }
        }

        /// <summary>
        /// Gets the application usage report view model.
        /// </summary>
        /// <value>
        /// The application usage report view model.
        /// </value>
        private static ApplicationUsageReportViewModel ApplicationUsageReportViewModel
        {
            get
            {
                return new ApplicationUsageReportViewModel
                {
                    CompanyId = 1,
                    Department = "All",
                    Function = "AllF",
                    StartDate = "02-02-2015",
                    EndDate = "02-02-2016",
                    ApplicationId = 0,
                    SubSiteId = null,
                    SearchTypeId = "31,32,34",
                };
            }
        }

        /// <summary>
        /// Gets the application usage report view model for invalid date.
        /// </summary>
        /// <value>
        /// The application usage report view model for invalid date.
        /// </value>
        private static ApplicationUsageReportViewModel ApplicationUsageReportViewModelForInvalidDate => new ApplicationUsageReportViewModel
        {
            CompanyId = 1,
            Department = "All",
            Function = "AllF",
            StartDate = DateTime.Now.ToString(DateFormat.InputDateFormat, CultureInfo.InvariantCulture),
            EndDate = DateTime.Now.Date.AddYears(2).ToString(DateFormat.InputDateFormat, CultureInfo.InvariantCulture),
            ApplicationId = 0,
            SubSiteId = null,
            SearchTypeId = "31,32,34",
        };

        /// <summary>
        /// Gets the application usage report null company identifier view model.
        /// </summary>
        /// <value>
        /// The application usage report null company identifier view model.
        /// </value>
        private static ApplicationUsageReportViewModel ApplicationUsageReportNullCompanyIdViewModel => new ApplicationUsageReportViewModel
        {
            CompanyId = 0,
            Department = "All",
            Function = "AllF",
            StartDate = "02-02-2015",
            EndDate = "02-02-2016",
            ApplicationId = 0,
            SubSiteId = 0,
            SubSiteIds = "1,2,3",
            SearchType = SearchType
        };

        /// <summary>
        /// Gets the type of the search.
        /// </summary>
        /// <value>
        /// The type of the search.
        /// </value>
        private static Dictionary<string, string> SearchType => new Dictionary<string, string>
        {
            {ReportSearchType.TextSearchType, "Zoekopdrachten"},
            {ReportSearchType.CrossReferenceType, "Verwijzingen"}
        };

        /// <summary>
        /// Gets the chart data.
        /// </summary>
        /// <value>
        /// The chart data.
        /// </value>
        public static List<ChartData> ChartData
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
        /// Gets the application data.
        /// </summary>
        /// <value>
        /// The application data.
        /// </value>
        private static List<LI.Model.BusinessModel.Reports.Application> ApplicationData
        {
            get
            {
                return new List<LI.Model.BusinessModel.Reports.Application>
                {
                   new LI.Model.BusinessModel.Reports.Application{Id = 1,ApplicationName = "Ipad"},
                   new LI.Model.BusinessModel.Reports.Application{Id = 2,ApplicationName = "Web"},
                   new LI.Model.BusinessModel.Reports.Application{Id = 3,ApplicationName = "All applications"}
                };
            }
        }

        /// <summary>
        /// Gets the sub site informations.
        /// </summary>
        /// <value>
        /// The sub site informations.
        /// </value>
        private static List<SubSiteInformation> SubSiteInformations
        {
            get
            {
                return new List<SubSiteInformation>
                {
                   new SubSiteInformation{Id = 1,Name = "site1"},
                   new SubSiteInformation{Id = 2,Name = "site2"},
                   new SubSiteInformation{Id = 3,Name = "site3"}
                   };
            }
        }

        /// <summary>
        /// Gets the sub site informations for company admin.
        /// </summary>
        /// <value>
        /// The sub site informations for company admin.
        /// </value>
        private static List<SubSiteInformation> SubSiteInformationsForCompanyAdmin
        {
            get
            {
                return new List<SubSiteInformation>
                {
                   new SubSiteInformation{Id = 1,Name = "site1"},
                   new SubSiteInformation{Id = 2,Name = "site2"}
                   };
            }
        }

        /// <summary>
        /// Gets the department list.
        /// </summary>
        /// <value>
        /// The department list.
        /// </value>
        private static List<string> DepartmentList
        {
            get
            {
                return new List<string>
                {
                    "dep1","dep2"

                };
            }
        }

        /// <summary>
        /// Gets the function list.
        /// </summary>
        /// <value>
        /// The function list.
        /// </value>
        private static List<string> FunctionList
        {
            get
            {
                return new List<string>
                {
                    "fun1","fun2"
                };
            }
        }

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
        /// Gets the department request.
        /// </summary>
        /// <value>
        /// The department request.
        /// </value>
        private static DepartmentRequest DepartmentRequest
        {
            get
            {
                return new DepartmentRequest
                {
                    StartDate = new DateTime(2015, 02, 10),
                    EndDate = new DateTime(2016, 02, 10),
                    CompanyId = 2
                };
            }
        }

        /// <summary>
        /// Gets the department request for no record.
        /// </summary>
        /// <value>
        /// The department request for no record.
        /// </value>
        private static DepartmentRequest DepartmentRequestForNoRecord
        {
            get
            {
                return new DepartmentRequest
                {
                    StartDate = new DateTime(2017, 02, 10),
                    EndDate = new DateTime(2015, 02, 10),
                    CompanyId = 1
                };
            }
        }

        /// <summary>
        /// Gets the function request.
        /// </summary>
        /// <value>
        /// The function request.
        /// </value>
        private static FunctionRequest FunctionRequest => new FunctionRequest { CompanyId = 2, Department = "1" };

        #endregion
    }
}
