using LI.Core.Common.Constants;
using LI.Core.Common.Constants.Report;
using LI.Core.Extensions;
using LI.Model.BusinessModel.Company;
using LI.Model.BusinessModel.Reports;
using LI.Model.BusinessModel.SubSite;
using LI.Web.Areas.Administrator.Controllers.Reports;
using LI.Web.Areas.Administrator.ViewModel;
using LI.Web.Core.General;
using LI.Web.Core.General.WebEnums;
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
using System.Net;
using System.Web;
using System.Web.Mvc;

namespace LI.Web.Test.Areas.Administrator.Controllers.Reports
{
    /// <summary>
    /// Source usage controller test class.
    /// </summary>
    [TestClass]
    public class SourceUsageControllerTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target controller
        /// </summary>
        private SourceUsageController _target;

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
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _target = new SourceUsageController
            {
                DefaultCriteriaProviderServiceProxy = MockDefaultCriteriaProviderServiceProxy,
                SourceUsageReportServiceProxy = MockSourceUsageReportServiceProxy,
                DepartmentAndFunctionListProviderServiceProxy = MockDepartmentAndFunctionProviderServiceProxy,
                PublisherAndPublicationListProviderServiceProxy = MockPublisherAndPublicationListProviderServiceProxy,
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
        /// Scenario: Test Index action for legal intelligence Admin.
        /// Expectation: Result and its viewmodel should not be null.
        /// </summary>
        [TestMethod]
        public void IndexForLegalIntelligenceAdminTest()
        {
            //Arrange
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
            SessionManager.CompanyId = 2;
            SessionManager.UserId = 114754;
            MockDefaultCriteriaProviderServiceProxy.Expect(x => x.GetSourceUsageReportData(null)).Return(SourceUsageReportCriteria);

            //Act
            var actual = _target.Index(null) as ViewResult;

            //Assert
            Assert.IsNotNull(actual);
            var model = actual.Model as SourceUsageReportViewModel;
            Assert.IsNotNull(model);
            Assert.AreEqual(SourceUsageReportCriteria.Applications.ElementAt(0).ApplicationName, model.Applications.ElementAt(0).ApplicationName);
            Assert.AreEqual(SourceUsageReportCriteria.SubSites.ElementAt(0).Name, model.SubSites.ElementAt(1).Name);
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
            SessionManager.CompanyId = 2;
            MockDefaultCriteriaProviderServiceProxy.Expect(x => x.GetSourceUsageReportData(2)).Return(SourceUsageReportCriteriaForCompanyAdmin);

            //Act
            var actual = _target.Index(null) as ViewResult;

            //Assert
            Assert.IsNotNull(actual);
            var model = actual.Model as SourceUsageReportViewModel;
            Assert.IsNotNull(model);
            Assert.AreEqual(SourceUsageReportCriteriaForCompanyAdmin.Applications.ElementAt(0).ApplicationName, model.Applications.ElementAt(0).ApplicationName);
            Assert.AreEqual(SourceUsageReportCriteriaForCompanyAdmin.SubSites.ElementAt(0).Name, model.SubSites.ElementAt(1).Name);
        }

        /// <summary>
        /// Scenario: Test Index action for publisher Admin when super admin allowed to access source usage report.
        /// Expectation: Result and its viewmodel should not be null.
        /// </summary>
        [TestMethod]
        public void IndexForPublisherAdminWithAllowAccessOfSourceUsageReportTest()
        {
            //Arrange
            SessionManager.UserRoles = new List<string>(new[] { UserRole.CompanyAdministrator });
            SessionManager.CompanyId = 2;
            SessionManager.IsPublisherLogOn = true;
            SessionManager.AllowAccessOfSourceUsageReportToPublisherAdmin = true;
            MockDefaultCriteriaProviderServiceProxy.Expect(x => x.GetSourceUsageReportData(2)).Return(SourceUsageReportCriteriaForCompanyAdmin);

            //Act
            var actual = _target.Index(null) as ViewResult;

            //Assert
            Assert.IsNotNull(actual);
            var model = actual.Model as SourceUsageReportViewModel;
            Assert.IsNotNull(model);
            Assert.AreEqual(SourceUsageReportCriteriaForCompanyAdmin.Applications.ElementAt(0).ApplicationName, model.Applications.ElementAt(0).ApplicationName);
            Assert.AreEqual(SourceUsageReportCriteriaForCompanyAdmin.SubSites.ElementAt(0).Name, model.SubSites.ElementAt(1).Name);
        }

        /// <summary>
        /// Scenario: Test Index action for publisher Admin when super admin not allowed to access source usage report.
        /// Expectation: Result and its viewmodel should not be null.
        /// </summary>
        [TestMethod]
        public void IndexForPublisherAdminWithNotAllowAccessOfSourceUsageReportTest()
        {
            //Arrange
            SessionManager.UserRoles = new List<string>(new[] { UserRole.CompanyAdministrator });
            SessionManager.CompanyId = 2;
            SessionManager.IsPublisherLogOn = true;
            SessionManager.AllowAccessOfSourceUsageReportToPublisherAdmin = false;

            //Act
            var actual = _target.Index(null) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual((int)HttpStatusCode.Unauthorized, actual.StatusCode);
            MockDefaultCriteriaProviderServiceProxy.Expect(x => x.GetSourceUsageReportData(2)).Repeat.Never();
        }

        /// <summary>
        /// Scenario: Test Index when the liadmin export excel and sever take too long to generate the report then redirect to index.
        /// Expectation: Result should not be null and return View with message.
        /// </summary>
        [TestMethod]
        public void IndexForLegalIntelligenceAdminWithCalledFromExportTest()
        {
            //Arrange
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
            SessionManager.CompanyId = 2;
            SessionManager.UserId = 114754;
            MockDefaultCriteriaProviderServiceProxy.Expect(x => x.GetSourceUsageReportData(null)).Return(SourceUsageReportCriteria);

            //Act
            var actual = _target.Index("true") as ViewResult;

            //Assert
            Assert.IsNotNull(actual);
            var viewModel = actual.Model as SourceUsageReportViewModel;
            Assert.IsNotNull(viewModel);
            Assert.IsNotNull(viewModel.FrontEndActionMessageViewModel);
            Assert.AreEqual(MessageType.Error, viewModel.FrontEndActionMessageViewModel.MessageType);
            Assert.AreEqual(TextResources.AdminReportTimeoutMessage, viewModel.FrontEndActionMessageViewModel.Message);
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
            Assert.AreEqual(model.Suggestions[0].Data, CompanyData.ElementAt(0).CompanyId.ToString(CultureInfo.InvariantCulture));
        }

        /// <summary>
        /// Scenario: Test auto complete company list.
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void AutoCompleteCompanyListCompanyAdminTest()
        {
            // Arrange
            const int invalidStatusCode = 403;
            SessionManager.UserRoles = new List<string>(new[] { UserRole.CompanyAdministrator });
            var query = string.Empty;

            //Act
            var actual = _target.AutoCompleteCompanyList(query) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(invalidStatusCode, actual.StatusCode, "Invalid response status code");
        }

        /// <summary>
        /// Scenario: Test auto complete company list with publisher login.
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void AutoCompleteCompanyListCompanyAdminWithPublisherTest()
        {
            // Arrange
            SessionManager.UserRoles = new List<string>(new[] { UserRole.CompanyAdministrator });
            var query = string.Empty;
            SessionManager.IsPublisherLogOn = true;

            //Act
            var actual = _target.AutoCompleteCompanyList(query) as JsonNetActionResult;

            //Assert
            Assert.IsNotNull(actual);
            var model = actual.Data as AutoCompleteResultsAdvance;
            Assert.IsNotNull(model);
            Assert.AreEqual(0, model.Suggestions.Count);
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
        /// Scenario: When list of department to be shown but passes null as argument.
        /// Expectation: Return should not be null and return false as success
        /// </summary>
        [TestMethod]
        public void GetDepartmentFailedTest()
        {
            // Act
            var actual = _target.GetDepartment(null) as JsonResult;

            // Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            var jsonToken = actual.Parse();
            Assert.AreEqual(false, jsonToken.GetObject<bool>("success"));
        }

        /// <summary>
        /// Scenario: Test Getdepartment data action 
        /// Expectation: Department data should not be null.
        /// </summary>
        [TestMethod]
        public void GetDepartmentPublisherAdminTest()
        {
            // Arrange
            SessionManager.UserRoles = new List<string>(new[] { UserRole.CompanyAdministrator });
            SessionManager.IsPublisherLogOn = true;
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
        public void GetFunctionPublisherAdminTest()
        {
            // Arrange
            SessionManager.UserRoles = new List<string>(new[] { UserRole.CompanyAdministrator });
            SessionManager.IsPublisherLogOn = true;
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
        /// Scenario: Test get publisher data action 
        /// Expectation: get publisher data should not be null.
        /// </summary>
        [TestMethod]
        public void GetPublisherLiAdminTest()
        {
            // Arrange
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
            MockPublisherAndPublicationListProviderServiceProxy.Expect(x => x.GetPublishers(PublisherAndPublicationRequest)).Return(PublisherList).IgnoreArguments();

            // Act
            var actual = _target.AutoCompletePublishers("a", "2") as JsonNetActionResult;

            // Assert
            Assert.IsNotNull(actual);
            var model = actual.Data as AutoCompleteResultsAdvance;
            Assert.IsNotNull(model);
            Assert.AreEqual(model.Suggestions[1].Data, PublisherList[0].ToString(CultureInfo.InvariantCulture));
        }

        /// <summary>
        /// Scenario: Test get publisher data action 
        /// Expectation: get publisher data should not be null.
        /// </summary>
        [TestMethod]
        public void GetPublisherCompanyAdminTest()
        {
            // Arrange
            SessionManager.UserRoles = new List<string>(new[] { UserRole.CompanyAdministrator });
            MockPublisherAndPublicationListProviderServiceProxy.Expect(x => x.GetPublishers(PublisherAndPublicationRequest)).Return(PublisherList).IgnoreArguments();

            // Act
            var actual = _target.AutoCompletePublishers("a", "2") as JsonNetActionResult;

            // Assert
            Assert.IsNotNull(actual);
            var model = actual.Data as AutoCompleteResultsAdvance;
            Assert.IsNotNull(model);
            Assert.AreEqual(model.Suggestions[1].Data, PublisherList[0].ToString(CultureInfo.InvariantCulture));
        }

        /// <summary>
        /// Scenario: Test get is publisher data action 
        /// Expectation: get is publisher data should not be null.
        /// </summary>
        [TestMethod]
        public void GetIsPublisherCompanyAdminTest()
        {
            // Arrange
            SessionManager.UserRoles = new List<string>(new[] { UserRole.CompanyAdministrator });
            SessionManager.IsPublisherLogOn = true;
            MockPublisherAndPublicationListProviderServiceProxy.Expect(x => x.GetPublishers(PublisherAndPublicationRequest)).Return(PublisherList).IgnoreArguments();

            // Act
            var actual = _target.AutoCompletePublishers("", "2") as JsonNetActionResult;

            // Assert
            Assert.IsNotNull(actual);
            var model = actual.Data as AutoCompleteResultsAdvance;
            Assert.IsNotNull(model);
            Assert.AreEqual(0, model.Suggestions.Count);
        }

        /// <summary>
        /// Scenario: Test get publication title data action 
        /// Expectation: get publication title data should not be null.
        /// </summary>
        [TestMethod]
        public void GetPublicationTitleLiAdminTest()
        {
            // Arrange
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
            MockPublisherAndPublicationListProviderServiceProxy.Expect(x => x.GetPublicationTitles(PublisherAndPublicationRequest)).Return(PublicationList).IgnoreArguments();

            // Act
            var actual = _target.AutoCompletePublicationTitles("a", "2,3", "") as JsonNetActionResult;

            // Assert
            Assert.IsNotNull(actual);
            var model = actual.Data as AutoCompleteResultsAdvance;
            Assert.IsNotNull(model);
            Assert.IsNotNull(model.Suggestions);
            Assert.IsTrue(model.Suggestions.Count == 4);
            Assert.AreEqual(PublicationTitleFilter.All, model.Suggestions.ElementAt(0).Data);
            Assert.AreEqual(PublicationTitleFilter.Public, model.Suggestions.ElementAt(1).Data);
            Assert.AreEqual(PublicationList["fun1"], model.Suggestions.ElementAt(2).Data);
            Assert.AreEqual(PublicationList["fun2"], model.Suggestions.ElementAt(3).Data);
        }

        /// <summary>
        /// Scenario: Test get publication title data action 
        /// Expectation: get publication title data should not be null.
        /// </summary>
        [TestMethod]
        public void GetPublicationTitleCompanyAdminTest()
        {
            // Arrange
            SessionManager.UserRoles = new List<string>(new[] { UserRole.CompanyAdministrator });
            SessionManager.IsPublisherLogOn = true;
            MockPublisherAndPublicationListProviderServiceProxy.Expect(x => x.GetPublicationTitles(PublisherAndPublicationRequest)).Return(PublicationList).IgnoreArguments();

            // Act
            var actual = _target.AutoCompletePublicationTitles("a", "2", "") as JsonNetActionResult;

            // Assert
            Assert.IsNotNull(actual);
            var model = actual.Data as AutoCompleteResultsAdvance;
            Assert.IsNotNull(model);
            Assert.IsNotNull(model.Suggestions);
            Assert.IsTrue(model.Suggestions.Count == 4);
            Assert.AreEqual(PublicationTitleFilter.All, model.Suggestions.ElementAt(0).Data);
            Assert.AreEqual(PublicationTitleFilter.Public, model.Suggestions.ElementAt(1).Data);
            Assert.AreEqual(PublicationList["fun1"], model.Suggestions.ElementAt(2).Data);
            Assert.AreEqual(PublicationList["fun2"], model.Suggestions.ElementAt(3).Data);
        }

        /// <summary>
        /// Scenario: Test get publisher data action 
        /// Expectation: get publisher data should not be null.
        /// </summary>
        [TestMethod]
        public void GetPublicationTitleCompanyAdminWithoutPublisherTest()
        {
            // Arrange
            SessionManager.UserRoles = new List<string>(new[] { UserRole.CompanyAdministrator });
            MockPublisherAndPublicationListProviderServiceProxy.Expect(x => x.GetPublicationTitles(PublisherAndPublicationRequest)).Return(PublicationList).IgnoreArguments();

            // Act
            var actual = _target.AutoCompletePublicationTitles("a", "2", "") as JsonNetActionResult;

            // Assert
            Assert.IsNotNull(actual);
            var model = actual.Data as AutoCompleteResultsAdvance;
            Assert.IsNotNull(model);
            Assert.IsNotNull(model.Suggestions);
            Assert.IsTrue(model.Suggestions.Count == 4);
            Assert.AreEqual(PublicationTitleFilter.All, model.Suggestions.ElementAt(0).Data);
            Assert.AreEqual(PublicationTitleFilter.Public, model.Suggestions.ElementAt(1).Data);
            Assert.AreEqual(PublicationList["fun1"], model.Suggestions.ElementAt(2).Data);
            Assert.AreEqual(PublicationList["fun2"], model.Suggestions.ElementAt(3).Data);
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
            MockSourceUsageReportServiceProxy.Expect(x => x.GetChart(SourceUsageMonthReportRequest)).Return(SourceUsageReportData).IgnoreArguments();

            // Act
            var actual = _target.GetReportData(SourceUsageMonthReport) as JsonResult;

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
            SessionManager.UserRoles = new List<string>(new[] { UserRole.CompanyAdministrator });
            SessionManager.IsPublisherLogOn = true;
            MockSourceUsageReportServiceProxy.Expect(x => x.GetChart(SourceUsageQuarterReport)).Return(SourceUsageReportData).IgnoreArguments();

            // Act
            var actual = _target.GetReportData(SourceUsageQuarterReport) as JsonResult;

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
            SessionManager.UserRoles = new List<string>(new[] { UserRole.CompanyAdministrator });
            MockSourceUsageReportServiceProxy.Expect(x => x.GetChart(SourceUsageWeekReport)).Return(SourceUsageReportData).IgnoreArguments();

            // Act
            var actual = _target.GetReportData(SourceUsageWeekReport) as JsonResult;

            // Assert
            CheckResponse(actual);
        }

        /// <summary>
        /// Scenario: When user want to get the chart of weekly data but passes null as argument
        /// Expectation: Result should not be null and return false as success in json result
        /// </summary>
        [TestMethod]
        public void GetChartWeekReportFailedTest()
        {
            // Act
            var actual = _target.GetReportData(null) as JsonResult;

            // Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            var jsonToken = actual.Parse();
            Assert.AreEqual(false, jsonToken.GetObject<bool>("success"));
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
            MockSourceUsageReportServiceProxy.Expect(x => x.GetChart(SourceUsageYearReport)).Return(SourceUsageReportData).IgnoreArguments();

            // Act
            var actual = _target.GetReportData(SourceUsageYearReport) as JsonResult;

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
            MockSourceUsageReportServiceProxy.Expect(x => x.GetChart(SourceUsageYearReport)).Return(SourceUsageReportData).IgnoreArguments();

            // Act
            var actual = _target.GetReportData(SourceUsageYearReportForInvalidDate) as JsonResult;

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
            MockSourceUsageReportServiceProxy.Expect(x => x.GetDrilldown(SourceUsageYearReport)).Return(SourceUsageReportData).IgnoreArguments();

            // Act
            var actual = _target.GetDrilldownReportData(SourceUsageYearReport) as JsonResult;

            // Assert
            CheckResponse(actual);
        }

        /// <summary>
        /// Scenario: When user want to dril down through records but passes null as argument
        /// Expectation: Result should not be null and return passes false in json result
        /// </summary>
        [TestMethod]
        public void GetDrilldownFailedTest()
        {
            // Act
            var actual = _target.GetDrilldownReportData(null) as JsonResult;

            // Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            var jsonToken = actual.Parse();
            Assert.AreEqual(false, jsonToken.GetObject<bool>("success"));
        }

        /// <summary>
        /// Scenario: Test Get drill down data of company admin action 
        /// Expectation: Drill down data should not be null.
        /// </summary>
        [TestMethod]
        public void GetDrilldownCompanyAdminTest()
        {
            // Arrange
            SessionManager.UserRoles = new List<string>(new[] { UserRole.CompanyAdministrator });
            SessionManager.IsPublisherLogOn = true;
            MockSourceUsageReportServiceProxy.Expect(x => x.GetDrilldown(SourceUsageWeekReport)).Return(SourceUsageReportData).IgnoreArguments();

            // Act
            var actual = _target.GetDrilldownReportData(SourceUsageWeekReport) as JsonResult;

            // Assert
            CheckResponse(actual);
        }

        /// <summary>
        /// Scenario: Test Get drill down data of company admin null action 
        /// Expectation: Drill down data should not be null.
        /// </summary>
        [TestMethod]
        public void GetDrilldownCompanyAdminNullTest()
        {
            // Arrange
            SessionManager.UserRoles = new List<string>(new[] { UserRole.CompanyAdministrator });
            MockSourceUsageReportServiceProxy.Expect(x => x.GetDrilldown(SourceUsageYearReport)).Return(SourceUsageReportData).IgnoreArguments();

            // Act
            var actual = _target.GetDrilldownReportData(SourceUsageYearReport) as JsonResult;

            // Assert
            CheckResponse(actual);
        }

        /// <summary>
        /// Scenario: Test SendSourceUsageReport method for li admin.
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void SendSourceUsageReportLiAdminTest()
        {
            //Arrange
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
            SessionManager.CompanyId = 1;
            SessionManager.UserId = 114754;
            MockSourceUsageReportServiceProxy.Expect(x => x.SendSourceUsageReport(SourceUsageYearReport)).IgnoreArguments();

            //Act
            var actual = _target.SendSourceUsageReport(SourceUsageReportViewModel);

            //Assert
            CheckResponse(actual);
        }

        /// <summary>
        /// Scenario: Test SendSourceUsageReport method for company admin with publisher.
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void SendSourceUsageReportCompanyAdminWithPublisherTest()
        {
            //Arrange
            SessionManager.UserRoles = new List<string>(new[] { UserRole.CompanyAdministrator });
            SessionManager.IsPublisherLogOn = true;
            SessionManager.CompanyId = 1;
            SessionManager.UserId = 114754;
            MockSourceUsageReportServiceProxy.Expect(x => x.SendSourceUsageReport(SourceUsageYearReport)).IgnoreArguments();

            //Act
            var actual = _target.SendSourceUsageReport(SourceUsageReportViewModel);

            //Assert
            CheckResponse(actual);
        }

        /// <summary>
        /// Scenario: Test SendSourceUsageReport method for company admin.
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void SendSourceUsageReportCompanyAdminTest()
        {
            //Arrange
            SessionManager.UserRoles = new List<string>(new[] { UserRole.CompanyAdministrator });
            SessionManager.CompanyId = 1;
            SessionManager.UserId = 114754;
            MockSourceUsageReportServiceProxy.Expect(x => x.SendSourceUsageReport(SourceUsageYearReport)).IgnoreArguments();

            //Act
            var actual = _target.SendSourceUsageReport(SourceUsageReportViewModel);

            //Assert
            CheckResponse(actual);
        }

        /// <summary>
        /// Scenario: Test SendSourceUsageReport method without company identifier.
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void SendSourceUsageReportNullCompanyIdTest()
        {
            //Arrange
            SessionManager.UserRoles = new List<string>(new[] { UserRole.CompanyAdministrator });
            SessionManager.CompanyId = 1;
            SessionManager.UserId = 114754;
            SessionManager.IsPublisherLogOn = true;
            MockSourceUsageReportServiceProxy.Expect(x => x.SendSourceUsageReport(SourceUsageYearReport)).IgnoreArguments();

            //Act
            var actual = _target.SendSourceUsageReport(SourceUsageReportNullCompanyIdViewModel);

            //Assert
            CheckResponse(actual);
        }

        /// <summary>
        /// Scenario: Test SendSourceUsageReport method for selected invalid date test.
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void SendSourceUsageReportReportForSelectedInvalidDateTest()
        {
            //Arrange
            SessionManager.UserRoles = new List<string>(new[] { UserRole.CompanyAdministrator });
            SessionManager.CompanyId = 1;
            SessionManager.UserId = 114754;
            MockSourceUsageReportServiceProxy.Expect(x => x.SendSourceUsageReport(SourceUsageYearReport)).IgnoreArguments();

            //Act
            var actual = _target.SendSourceUsageReport(SourceUsageReportViewModelForInvalidDate);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(false, actual.GetObject<bool>("success"));
            Assert.IsTrue(actual.GetObject<string>("errorMessage").IndexOf(TextResources.ReportDateNotValidMessage, StringComparison.Ordinal) > -1);
        }

        /// <summary>
        /// Scenario: Test send source usage report method when solr exception
        /// Expectation: Result should not be null and returns the error message.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "SolrException")]
        [TestMethod]
        public void SendSourceUsageReportWhenSolrExceptionTest()
        {
            //Arrange
            SessionManager.UserRoles = new List<string>(new[] { UserRole.CompanyAdministrator });
            SessionManager.CompanyId = 2;
            SessionManager.IsPublisherLogOn = true;
            MockSourceUsageReportServiceProxy.Expect(x => x.SendSourceUsageReport(null)).IgnoreArguments().Throw(new HttpException("org.apache.solr.common.SolrException")).IgnoreArguments();
            MockLoggingManager.Expect(x => x.LogErrorMessage(string.Empty, MockHttpContextBase)).IgnoreArguments();

            // Act
            var actual = _target.SendSourceUsageReport(SourceUsageReportViewModel);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(false, actual.GetObject<bool>("success"));
            Assert.IsTrue(actual.GetObject<string>("errorMessage").IndexOf(TextResources.ClientSideApplicationErrorMessage, StringComparison.Ordinal) > -1);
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
            MockSourceUsageReportServiceProxy.Expect(x => x.SendSourceUsageReport(SourceUsageYearReport)).IgnoreArguments();

            //Act
            var actual = _target.SendSourceUsageReport(SourceUsageReportViewModelForSourceTypes);

            //Assert
            CheckResponse(actual);
        }

        /// <summary>
        /// Scenario: Test method for verifying nullable. 
        /// Expectation: Result should not be null and response as expected.
        /// </summary>
        [TestMethod]
        public void SendSourceUsageReportNullTest()
        {
            // Act
            var actual = _target.SendSourceUsageReport(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            Assert.AreEqual(false, actual.GetObject<bool>("success"));
        }

        /// <summary>
        /// Scenario: Test SendSourceUsageReport method where selected date is invalid 
        /// Expectation: Chart data should not be null.
        /// </summary>
        [TestMethod]
        public void SendSourceUsageReportForSelectedInvalidDateTest()
        {
            // Arrange
            SessionManager.UserRoles = new List<string>(new[] { UserRole.CompanyAdministrator });
            MockSourceUsageReportServiceProxy.Expect(x => x.SendSourceUsageReport(SourceUsageYearReport)).IgnoreArguments();

            // Act
            var actual = _target.SendSourceUsageReport(SourceUsageReportViewModelForInvalidDate);

            // Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(false, actual.GetObject<bool>("success"));
            Assert.IsTrue(actual.GetObject<string>("errorMessage").IndexOf(TextResources.ReportDateNotValidMessage, StringComparison.Ordinal) > -1);
        }

        #endregion

        #region TestData       

        /// <summary>
        /// Gets the source usage week report.
        /// </summary>
        /// <value>
        /// The source usage week report.
        /// </value>
        public static SourceUsageReportRequest SourceUsageWeekReport
        {

            get
            {
                const string startDate = "02-01-2014";
                const string endDate = "02-01-2014";
                return new SourceUsageReportRequest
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
                    ExportedBy = 114754
                };
            }
        }

        /// <summary>
        /// Gets the source usage month report.
        /// </summary>
        /// <value>
        /// The source usage month report.
        /// </value>
        public static SourceUsageReportRequest SourceUsageYearReport
        {
            get
            {
                const string startDate = "02-01-2014";
                const string endDate = "02-01-2014";
                return new SourceUsageReportRequest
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
                    ExportedBy = 114754
                };
            }
        }

        /// <summary>
        /// Gets the source usage year report for invalid date.
        /// </summary>
        /// <value>
        /// The source usage year report for invalid date.
        /// </value>
        public static SourceUsageReportRequest SourceUsageYearReportForInvalidDate
        {
            get
            {
                return new SourceUsageReportRequest
                {
                    ApplicationId = 1,
                    CompanyIds = null,
                    DepartmentName = "IT",
                    FunctionName = "IT",
                    StartDate = DateTime.Now.Date,
                    EndDate = DateTime.Now.AddYears(12),
                    ReportPeriod = ReportPeriod.Year,
                    FilterQueryData = FirstFilterQueryData,
                    SubSiteId = null,
                    ExportedBy = 114754
                };
            }
        }

        /// <summary>
        /// Gets the company data.
        /// </summary>
        /// <value>
        /// The company data.
        /// </value>
        public static ICollection<CompanyData> CompanyData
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
        /// Gets the source usage quarter report.
        /// </summary>
        /// <value>
        /// The source usage quarter report.
        /// </value>
        public static SourceUsageReportRequest SourceUsageQuarterReport
        {
            get
            {
                const string startDate = "02-01-2014";
                const string endDate = "02-01-2014";
                return new SourceUsageReportRequest
                {
                    ApplicationId = 1,
                    CompanyIds = null,
                    DepartmentName = "IT",
                    FunctionName = "IT",
                    StartDate = Convert.ToDateTime(startDate, CultureInfo.InvariantCulture).Date,
                    EndDate = Convert.ToDateTime(endDate, CultureInfo.InvariantCulture).Date,
                    ReportPeriod = ReportPeriod.Quarter,
                    FilterQueryData = FirstFilterQueryData,
                    SubSiteId = null
                };
            }
        }

        /// <summary>
        /// Gets the source usage month report.
        /// </summary>
        /// <value>
        /// The source usage month report.
        /// </value>
        public static SourceUsageReportRequest SourceUsageMonthReport
        {
            get
            {
                const string startDate = "02-01-2014";
                const string endDate = "02-01-2014";
                return new SourceUsageReportRequest
                {
                    ApplicationId = 1,
                    CompanyIds = null,
                    DepartmentName = "IT",
                    FunctionName = "IT",
                    StartDate = Convert.ToDateTime(startDate, CultureInfo.InvariantCulture).Date,
                    EndDate = Convert.ToDateTime(endDate, CultureInfo.InvariantCulture).Date,
                    ReportPeriod = ReportPeriod.Month,
                    FilterQueryData = FirstFilterQueryData,
                    SubSiteId = null
                };
            }
        }

        /// <summary>
        /// Gets the source usage month report.
        /// </summary>
        /// <value>
        /// The source usage month report.
        /// </value>
        public static SourceUsageReportRequest SourceUsageMonthReportRequest
        {
            get
            {
                const string startDate = "02-01-2014";
                const string endDate = "02-01-2014";
                return new SourceUsageReportRequest
                {
                    ApplicationId = 1,
                    CompanyIds = null,
                    DepartmentName = "IT",
                    FunctionName = "IT",
                    StartDate = Convert.ToDateTime(startDate, CultureInfo.InvariantCulture).Date,
                    EndDate = Convert.ToDateTime(endDate, CultureInfo.InvariantCulture).Date,
                    ReportPeriod = ReportPeriod.Year,
                    FilterQueryData = FirstFilterQueryData,
                    SubSiteId = null
                };
            }
        }

        /// <summary>
        /// Gets the years.
        /// </summary>
        /// <value>
        /// The years.
        /// </value>
        public static ICollection<string> FirstFilterQueryData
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
        /// Gets the source usage report data.
        /// </summary>
        /// <value>
        /// The source usage report data.
        /// </value>
        private static SourceUsageReportData SourceUsageReportData
        {
            get
            {
                return new SourceUsageReportData
                {
                    Charts = ChartData
                };
            }
        }

        /// <summary>
        /// Gets the source usage report criteria.
        /// </summary>
        /// <value>
        /// The source usage report criteria.
        /// </value>
        private static SourceUsageReportCriteria SourceUsageReportCriteria
        {
            get
            {
                var sourceUsageReportCriteria = new SourceUsageReportCriteria();
                sourceUsageReportCriteria.Applications.AddRange(ApplicationData);
                sourceUsageReportCriteria.SubSites.AddRange(SubSiteInformations);
                sourceUsageReportCriteria.SourceTypes.AddRange(SourceTypes);
                return sourceUsageReportCriteria;
            }
        }

        /// <summary>
        /// Gets the source usage report criteria  data for company admin.
        /// </summary>
        /// <value>
        /// The source usage report criteria  data for company admin.
        /// </value>
        private static SourceUsageReportCriteria SourceUsageReportCriteriaForCompanyAdmin
        {
            get
            {
                var sourceUsageReportCriteria = new SourceUsageReportCriteria();
                sourceUsageReportCriteria.Applications.AddRange(ApplicationData);
                sourceUsageReportCriteria.SubSites.AddRange(SubSiteInformationsForCompanyAdmin);
                sourceUsageReportCriteria.SourceTypes.AddRange(SourceTypes);
                return sourceUsageReportCriteria;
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
        /// Gets the source usage report view model.
        /// </summary>
        /// <value>
        /// The source usage report view model.
        /// </value>
        private static SourceUsageReportViewModel SourceUsageReportViewModel => new SourceUsageReportViewModel
        {
            CompanyId = 1,
            Department = "All",
            Function = "AllF",
            StartDate = "02-02-2015",
            EndDate = "02-02-2016",
            ApplicationId = 0,
            SubSiteId = null
        };

        /// <summary>
        /// Gets the source usage report view model for invalid date.
        /// </summary>
        /// <value>
        /// The source usage report view model for invalid date.
        /// </value>
        private static SourceUsageReportViewModel SourceUsageReportViewModelForInvalidDate => new SourceUsageReportViewModel
        {
            CompanyId = 1,
            Department = "All",
            Function = "AllF",
            StartDate = DateTime.Now.ToString(DateFormat.InputDateFormat, CultureInfo.InvariantCulture),
            EndDate = DateTime.Now.Date.AddYears(2).ToString(DateFormat.InputDateFormat, CultureInfo.InvariantCulture),
            ApplicationId = 0,
            SubSiteId = null
        };

        /// <summary>
        /// Gets the SourceUsage report null company identifier view model.
        /// </summary>
        /// <value>
        /// The SourceUsage report null company identifier view model.
        /// </value>
        private static SourceUsageReportViewModel SourceUsageReportNullCompanyIdViewModel => new SourceUsageReportViewModel
        {
            CompanyId = 0,
            Department = "All",
            Function = "AllF",
            StartDate = "02-02-2015",
            EndDate = "02-02-2016",
            ApplicationId = 0,
            SubSiteId = 0
        };

        /// <summary>
        /// Gets the chart data.
        /// </summary>
        /// <value>
        /// The chart data.
        /// </value>
        public static ICollection<ChartData> ChartData => new List<ChartData>
        {
            new ChartData {Name = "2015-5", Count = 10, Drilldown = true, Level = 1},
            new ChartData {Name = "2015-6", Count = 10, Drilldown = true, Level = 2},
            new ChartData {Name = "2016-7", Count = 10, Drilldown = true, Level = 3},
            new ChartData {Name = "2016-8", Count = 10, Drilldown = true, Level = 4}
        };

        /// <summary>
        /// Gets the application data.
        /// </summary>
        /// <value>
        /// The application data.
        /// </value>
        private static List<LI.Model.BusinessModel.Reports.Application> ApplicationData => new List<LI.Model.BusinessModel.Reports.Application>
        {
            new LI.Model.BusinessModel.Reports.Application {Id = 1, ApplicationName = "Ipad"},
            new LI.Model.BusinessModel.Reports.Application {Id = 2, ApplicationName = "Web"},
            new LI.Model.BusinessModel.Reports.Application {Id = 3, ApplicationName = "All applications"}
        };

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
        /// Gets the publisher list.
        /// </summary>
        /// <value>
        /// The publisher list.
        /// </value>
        private static List<string> PublisherList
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
        /// Gets the publication list.
        /// </summary>
        /// <value>
        /// The publication list.
        /// </value>
        private static Dictionary<string, string> PublicationList
        {
            get
            {
                return new Dictionary<string, string>
                {
                    {"fun1","fun1"},
                    {"fun2","fun2"}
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
        /// Gets the publisher and publication request.
        /// </summary>
        /// <value>
        /// The publisher and publication request.
        /// </value>
        private static PublisherAndPublicationRequest PublisherAndPublicationRequest
        {
            get
            {
                return new PublisherAndPublicationRequest
                {
                    CompanyIds = new List<int> { 1 },
                    Publisher = "anwb",
                    PublicationTitle = "a"
                };
            }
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
        /// Gets the source usage report view model for source types.
        /// </summary>
        /// <value>
        /// The source usage report view model for source types.
        /// </value>
        private static SourceUsageReportViewModel SourceUsageReportViewModelForSourceTypes
        {
            get
            {
                var sourceUsageReportViewModel = new SourceUsageReportViewModel
                {
                    CompanyId = 1,
                    Department = "All",
                    Function = "AllF",
                    StartDate = "02-02-2015",
                    EndDate = "02-02-2016",
                    ApplicationId = 0,
                    SubSiteId = null
                };
                sourceUsageReportViewModel.SourceTypes.AddRange(new List<string> { "GOVMNT", "JOURNAL", "INTERNAL", "NEWSLETTER", "COMMENT", "BOOK", "TOOL", "DIGIBIEB", "MODEL", "BLOG", "OTHER", "WEBSITE" });
                return sourceUsageReportViewModel;
            }
        }

        #endregion
    }
}