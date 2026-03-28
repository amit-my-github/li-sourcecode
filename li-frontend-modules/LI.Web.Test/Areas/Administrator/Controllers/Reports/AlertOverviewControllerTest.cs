using LI.Core.Common.Constants;
using LI.Model.BusinessModel.Awareness;
using LI.Model.BusinessModel.Company;
using LI.Model.BusinessModel.Reports.Alert;
using LI.Model.BusinessModel.User;
using LI.Web.Areas.Administrator.Controllers.Reports;
using LI.Web.Areas.Administrator.ViewModel;
using LI.Web.Core.General;
using LI.Web.Core.Resources;
using LI.Web.Infrastructure.Extensions;
using LI.Web.Test.Common;
using LI.Web.Test.TestConfiguration;
using LI.Web.ViewModel;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Rhino.Mocks;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Web.Mvc;

namespace LI.Web.Test.Areas.Administrator.Controllers.Reports
{
    /// <summary>
    /// Alert overview controller test class
    /// </summary>
    [TestClass]
    public class AlertOverviewControllerTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target controller
        /// </summary>
        private AlertOverviewController _target;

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
            _target = new AlertOverviewController
            {
                AlertOverviewReportService = MockAlertOverviewReportServiceProxy,
                UserManagementService = MockUserManagementServiceProxy,
                CompanyManagementService = MockCompanyManagementServiceProxy,
                AlertService = MockAlertServiceProxy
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
        /// Scenario: Test Index action for Li Admin.
        /// Expectation: Result and its viewmodel should not be null.
        /// </summary>
        [TestMethod]
        public void IndexForLegalIntelligenceAdminTest()
        {
            //Arrange
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
            SessionManager.CompanyId = 1;
            MockCompanyManagementServiceProxy.Expect(x => x.GetCompanies()).Return(CompanyDataList);

            //Act
            var actual = _target.Index(0) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var model = actual.Model as AlertOverviewReportViewModel;
            Assert.IsNotNull(model, "Result should not be null");
            Assert.IsNotNull(model.CompaniesData, "Company list should not be null");
            Assert.AreEqual(CompanyDataList[0].CompanyId, model.CompaniesData.ElementAt(0).CompanyId);
            Assert.AreEqual(CompanyDataList[0].CompanyName, model.CompaniesData.ElementAt(0).CompanyName);
            Assert.AreEqual(CompanyDataList[1].CompanyId, model.CompaniesData.ElementAt(1).CompanyId);
            Assert.AreEqual(CompanyDataList[1].CompanyName, model.CompaniesData.ElementAt(1).CompanyName);
            Assert.IsNotNull(model.SortOptions, "Sort options should not be null");
        }

        /// <summary>
        /// Scenario: Test Index action for Company Admin.
        /// Expectation: Result and its viewmodel should not be null.
        /// </summary>
        [TestMethod]
        public void IndexForCompanyAdminTest()
        {
            //Arrange
            SessionManager.UserRoles = new List<string>(new[] { UserRole.CompanyAdministrator });
            SessionManager.CompanyId = 1;
            var companyId = CompanyDataList[0].CompanyId;
            MockCompanyManagementServiceProxy.Expect(x => x.GetCompanyNameById(companyId)).Return(CompanyName);

            //Act
            var actual = _target.Index(0) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var model = actual.Model as AlertOverviewReportViewModel;
            Assert.IsNotNull(model, "Result should not be null");
            Assert.IsNotNull(model.CompaniesData, "Company list should not be null");
            Assert.AreEqual(CompanyDataList[0].CompanyId, model.CompaniesData.ElementAt(0).CompanyId);
            Assert.AreEqual(CompanyDataList[0].CompanyName, model.CompaniesData.ElementAt(0).CompanyName);
            Assert.IsNotNull(model.SortOptions, "Sort options should not be null");
        }

        /// <summary>
        /// Scenario: Test Index action for Li Admin.
        /// Expectation: Result and its viewmodel should not be null.
        /// </summary>
        [TestMethod]
        public void IndexTest()
        {
            //Arrange
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
            SessionManager.CompanyId = 1;
            const int userId = 1;
            MockCompanyManagementServiceProxy.Expect(x => x.GetCompanies()).Return(CompanyDataList);
            MockUserManagementServiceProxy.Expect(x => x.UserDetails(userId)).Return(UserDetail);

            //Act
            var actual = _target.Index(1) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var model = actual.Model as AlertOverviewReportViewModel;
            Assert.IsNotNull(model, "Result should not be null");
            Assert.IsNotNull(model.CompaniesData, "Company list should not be null");
            Assert.AreEqual(CompanyDataList[0].CompanyId, model.CompaniesData.ElementAt(0).CompanyId);
            Assert.AreEqual(CompanyDataList[0].CompanyName, model.CompaniesData.ElementAt(0).CompanyName);
            Assert.AreEqual(CompanyDataList[1].CompanyId, model.CompaniesData.ElementAt(1).CompanyId);
            Assert.AreEqual(CompanyDataList[1].CompanyName, model.CompaniesData.ElementAt(1).CompanyName);
            Assert.IsNotNull(model.SortOptions, "Sort options should not be null");
            Assert.AreEqual(UserDetail.CompanyId, model.CompanyId);
            Assert.AreEqual(UserDetail.UserId, model.UserId);
            Assert.AreEqual(AlertReportSearchByOptions.UserName, model.SearchBy);
            Assert.AreEqual(UserDetail.FullName, model.SearchText);
        }

        /// <summary>
        /// Scenario: Test GetDepartmentsByCompanyId method.
        /// Expectation: Result and its model should not be null.
        /// </summary>
        [TestMethod]
        public void GetDepartmentsByCompanyIdTest()
        {
            //Arrange
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
            const int companyId = 1;
            MockUserManagementServiceProxy.Expect(x => x.GetDepartmentsByCompanyId(companyId)).Return(Departments);

            //Act
            var actual = _target.GetDepartmentsByCompanyId(companyId);

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var departments = actual.Data as List<string>;
            Assert.IsNotNull(departments, "Departments should not be null");
        }

        /// <summary>
        /// Scenario: Test GetAlerts action.
        /// Expectation: Result should not be null and should return response model.
        /// </summary>
        [TestMethod]
        public void GetAlertsTest()
        {
            //Arrange
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
            SessionManager.CompanyId = 1;
            MockAlertOverviewReportServiceProxy.Expect(x => x.GetAlerts(ReportRequest)).Return(ReportResponse).IgnoreArguments();

            //Act
            var actual = _target.GetAlerts(AlertOverviewReportRequestViewModel);

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var model = actual.Data as ReportResponse;
            Assert.IsNotNull(model, "Model should not be null");
            Assert.AreEqual(ReportResponse.TotalResult, model.TotalResult);
            Assert.AreEqual(ReportResponse.Alerts[0].Id, model.Alerts[0].Id);
            Assert.AreEqual(ReportResponse.Alerts[0].Name, model.Alerts[0].Name);
            Assert.AreEqual(ReportResponse.Alerts[0].FullName, model.Alerts[0].FullName);
            Assert.AreEqual(ReportResponse.Alerts[0].SharingType, model.Alerts[0].SharingType);
            Assert.AreEqual(ReportResponse.Alerts[0].Status, model.Alerts[0].Status);
        }

        /// <summary>
        /// Scenario: Test GetAlerts action with all departments selected.
        /// Expectation: Result should not be null and should return response model.
        /// </summary>
        [TestMethod]
        public void GetAlertsWithAllDepartmentsTest()
        {
            //Arrange
            var request = AlertOverviewReportRequestViewModel;
            request.Department = TextResources.DossierOverviewReportAllDepartments;
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
            SessionManager.CompanyId = 1;
            MockAlertOverviewReportServiceProxy.Expect(x => x.GetAlerts(ReportRequest)).Return(ReportResponse).IgnoreArguments();

            //Act
            var actual = _target.GetAlerts(request);

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var model = actual.Data as ReportResponse;
            Assert.IsNotNull(model, "Model should not be null");
            Assert.AreEqual(ReportResponse.TotalResult, model.TotalResult);
            Assert.AreEqual(ReportResponse.Alerts[0].Id, model.Alerts[0].Id);
            Assert.AreEqual(ReportResponse.Alerts[0].Name, model.Alerts[0].Name);
            Assert.AreEqual(ReportResponse.Alerts[0].FullName, model.Alerts[0].FullName);
            Assert.AreEqual(ReportResponse.Alerts[0].SharingType, model.Alerts[0].SharingType);
            Assert.AreEqual(ReportResponse.Alerts[0].Status, model.Alerts[0].Status);
        }

        /// <summary>
        /// Scenario: Test GetAlerts action with invalid model state.
        /// Expectation: Result should not be null and should return response model.
        /// </summary>
        [TestMethod]
        public void GetAlertsWithInvalidModelStateTest()
        {
            //Arrange
            _target.ModelState.AddModelError("alertOverviewReportRequestViewModel.CompanyId", @"company id can not be null");

            //Act
            var actual = _target.GetAlerts(AlertOverviewReportRequestViewModel);

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var model = actual.Data as ReportResponse;
            Assert.IsNotNull(model, "Model should not be null");
            Assert.AreEqual(TextResources.InvalidData, model.ErrorMessage);
        }

        /// <summary>
        /// Scenario: Test Export method
        /// Expectation: Result should return excel file
        /// </summary>
        [TestMethod]
        public void ExportTest()
        {
            //Arrange
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
            SessionManager.CompanyId = 1;
            var bytes = new byte[] { 1, 2, 3 };
            MockAlertOverviewReportServiceProxy.Expect(x => x.Export(ReportRequest)).Return(bytes).IgnoreArguments();

            //Act
            var actual = _target.Export(AlertOverviewReportViewModel) as FileContentResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(Infrastructure.Results.ContentResult.GetContentType("EXCEL2007"), actual.ContentType);
            Assert.AreEqual(bytes, actual.FileContents);
        }

        /// <summary>
        /// Scenario: Test Export method when search with user name.
        /// Expectation: Result should return excel file.
        /// </summary>
        [TestMethod]
        public void ExportTestWithUserName()
        {
            //Arrange
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
            SessionManager.CompanyId = 1;
            var bytes = new byte[] { 1, 2, 3 };
            MockAlertOverviewReportServiceProxy.Expect(x => x.Export(ReportRequestUserName)).Return(bytes).IgnoreArguments();

            //Act
            var actual = _target.Export(AlertOverviewReportViewModel) as FileContentResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(Infrastructure.Results.ContentResult.GetContentType("EXCEL2007"), actual.ContentType);
            Assert.AreEqual(bytes, actual.FileContents);
        }

        /// <summary>
        /// Scenario: Test GetAlertPreview bad request method
        /// Expectation: Result should return failure as http status code
        /// </summary>
        [TestMethod]
        public void GetAlertPreviewBadRequestTest()
        {
            //Arrange
            const int selectedAlertId = 101;
            const int userId = 1;
            MockAlertServiceProxy.Expect(x => x.GetAlertPreview(AlertPreviewRequest)).Return(AlertPreviewResponseBadRequest).IgnoreArguments();

            //Act
            var actual = _target.GetAlertPreview(selectedAlertId, userId) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode);
            Assert.AreEqual(TextResources.InvalidData, actual.StatusDescription);
        }

        /// <summary>
        /// Scenario: Test GetAlertPreview method with no frequency and no search type
        /// Expectation: Result should return partial view along with AlertReportPreviewViewModel
        /// </summary>
        [TestMethod]
        public void GetAlertPreviewResponseWithNoFrequencyAndNoSearchTypeTest()
        {
            //Arrange
            const int selectedAlertId = 101;
            const int userId = 1;
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
            MockAlertServiceProxy.Expect(x => x.GetAlertPreview(AlertPreviewRequest)).Return(AlertPreviewResponseWithNoFrequencyAndNoSearchType).IgnoreArguments();

            //Act
            var actual = _target.GetAlertPreview(selectedAlertId, userId) as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var model = actual.Model as AlertReportPreviewViewModel;
            Assert.IsNotNull(model, "Model should not be null");
        }

        /// <summary>
        /// Scenario: Test GetAlertPreview method with daily as frequency and comprehensive as search type
        /// Expectation: Result should return partial view along with AlertReportPreviewViewModel
        /// </summary>
        [TestMethod]
        public void GetAlertPreviewResponseWithDailyFrequencyAndComprehensiveSearchTypeTest()
        {
            //Arrange
            const int selectedAlertId = 101;
            const int userId = 1;
            SessionManager.UserRoles = new List<string>(new[] { UserRole.CompanyAdministrator });
            MockAlertServiceProxy.Expect(x => x.GetAlertPreview(AlertPreviewRequest)).Return(AlertPreviewResponseWithDailyFrequencyAndComprehensiveSearchType).IgnoreArguments();

            //Act
            var actual = _target.GetAlertPreview(selectedAlertId, userId) as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var model = actual.Model as AlertReportPreviewViewModel;
            Assert.IsNotNull(model, "Model should not be null");
        }

        /// <summary>
        /// Scenario: Test GetAlertPreview method with weekly as frequency and current content as search type
        /// Expectation: Result should return partial view along with AlertReportPreviewViewModel
        /// </summary>
        [TestMethod]
        public void GetAlertPreviewResponseWithWeeklyFrequencyAndCurrentContentSearchTypeTest()
        {
            //Arrange
            const int selectedAlertId = 101;
            const int userId = 1;
            SessionManager.UserRoles = new List<string>(new[] { UserRole.CompanyAdministrator });
            MockAlertServiceProxy.Expect(x => x.GetAlertPreview(AlertPreviewRequest)).Return(AlertPreviewResponseWithWeeklyFrequencyAndCurrentContentSearchType).IgnoreArguments();

            //Act
            var actual = _target.GetAlertPreview(selectedAlertId, userId) as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var model = actual.Model as AlertReportPreviewViewModel;
            Assert.IsNotNull(model, "Model should not be null");
            Assert.AreEqual(0, model.Id);
        }

        /// <summary>
        /// Scenario: Test GetAlertPreview method with send alert email and shared users,departments
        /// Expectation: Result should return partial view along with AlertReportPreviewViewModel
        /// </summary>
        [TestMethod]
        public void GetAlertPreviewResponseWithSendAlertEmailAndSharedUsersAndSharedDepartmentsTest()
        {
            //Arrange
            const int selectedAlertId = 101;
            const int userId = 1;
            SessionManager.UserId = 1;
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
            MockAlertServiceProxy.Expect(x => x.GetAlertPreview(AlertPreviewRequest)).Return(AlertPreviewResponseWithSendAlertEmailAndSharedUsersAndSharedDepartments).IgnoreArguments();

            //Act
            var actual = _target.GetAlertPreview(selectedAlertId, userId) as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var model = actual.Model as AlertReportPreviewViewModel;
            Assert.IsNotNull(model, "Model should not be null");
            Assert.AreEqual(selectedAlertId, model.Id);
        }

        /// <summary>
        /// Scenario: Test GetAlertPreview method with not shared alerts
        /// Expectation: Result should return partial view along with AlertReportPreviewViewModel
        /// </summary>
        [TestMethod]
        public void GetAlertPreviewResponseWithNotSharedAlertsTest()
        {
            //Arrange
            const int selectedAlertId = 101;
            const int userId = 1;
            SessionManager.UserId = 1;
            SessionManager.UserRoles = new List<string>(new[] { UserRole.CompanyAdministrator });
            MockAlertServiceProxy.Expect(x => x.GetAlertPreview(AlertPreviewRequest)).Return(AlertPreviewResponseWithNotSharedAlerts).IgnoreArguments();

            //Act
            var actual = _target.GetAlertPreview(selectedAlertId, userId) as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var model = actual.Model as AlertReportPreviewViewModel;
            Assert.IsNotNull(model, "Model should not be null");
            Assert.AreEqual(0, model.Id);
        }

        /// <summary>
        /// Scenario: Test GetAlertPreview method with search type as basic
        /// Expectation: Result should return partial view along with AlertReportPreviewViewModel
        /// </summary>
        [TestMethod]
        public void GetAlertPreviewResponseWithBasicSearchTypeTest()
        {
            //Arrange
            const int selectedAlertId = 101;
            const int userId = 1;
            SessionManager.UserId = 1;
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
            var response = AlertPreviewResponseWithBasicSearchType;
            response.AdvanceFilters.Add("advance filter");
            MockAlertServiceProxy.Expect(x => x.GetAlertPreview(AlertPreviewRequest)).Return(response).IgnoreArguments();

            //Act
            var actual = _target.GetAlertPreview(selectedAlertId, userId) as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var model = actual.Model as AlertReportPreviewViewModel;
            Assert.IsNotNull(model, "Model should not be null");
            Assert.AreEqual(selectedAlertId, model.Id);
        }

        /// <summary>
        /// Scenario: Test GetAlertPreview method with intraday as frequency and dossier as search type
        /// Expectation: Result should return partial view along with AlertReportPreviewViewModel
        /// </summary>
        [TestMethod]
        public void GetAlertPreviewResponseWithIntradayFrequencyAndDossierSearchTypeTest()
        {
            //Arrange
            const int selectedAlertId = 101;
            const int userId = 1;
            SessionManager.UserId = 1;
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
            MockAlertServiceProxy.Expect(x => x.GetAlertPreview(AlertPreviewRequest)).Return(AlertPreviewResponseWithIntradayFrequencyAndDossierSearchType).IgnoreArguments();

            //Act
            var actual = _target.GetAlertPreview(selectedAlertId, userId) as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var model = actual.Model as AlertReportPreviewViewModel;
            Assert.IsNotNull(model, "Model should not be null");
            Assert.AreEqual(selectedAlertId, model.Id);
        }

        /// <summary>
        /// Scenario: Test GetAlertPreview method with search type as parliament history
        /// Expectation: Result should return partial view along with AlertReportPreviewViewModel
        /// </summary>
        [TestMethod]
        public void GetAlertPreviewResponseWithParliamentHistorySearchTypeTest()
        {
            //Arrange
            const int selectedAlertId = 101;
            const int userId = 1;
            SessionManager.UserId = 1;
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
            MockAlertServiceProxy.Expect(x => x.GetAlertPreview(AlertPreviewRequest)).Return(AlertPreviewResponseWithParliamentHistorySearchType).IgnoreArguments();

            //Act
            var actual = _target.GetAlertPreview(selectedAlertId, userId) as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var model = actual.Model as AlertReportPreviewViewModel;
            Assert.IsNotNull(model, "Model should not be null");
            Assert.AreEqual(selectedAlertId, model.Id);
        }

        /// <summary>
        /// Scenario: Test GetAlertPreview method with search type as document browser with source.
        /// Expectation: Result should return partial view along with AlertReportPreviewViewModel
        /// </summary>
        [TestMethod]
        public void GetAlertPreviewResponseWithDocumentBrowserWithSourceSearchTypeTest()
        {
            //Arrange
            const int selectedAlertId = 101;
            const int userId = 1;
            SessionManager.UserId = 1;
            SessionManager.UserRoles = new List<string>(new[] { UserRole.CompanyAdministrator });
            MockAlertServiceProxy.Expect(x => x.GetAlertPreview(AlertPreviewRequest)).Return(AlertPreviewResponseWithDocumentBrowserWithSourceSearchType).IgnoreArguments();

            //Act
            var actual = _target.GetAlertPreview(selectedAlertId, userId) as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var model = actual.Model as AlertReportPreviewViewModel;
            Assert.IsNotNull(model, "Model should not be null");
            Assert.AreEqual(0, model.Id);
        }

        /// <summary>
        /// Scenario: Test GetAlertPreview method with source and catalog as search type
        /// Expectation: Result should return partial view along with AlertReportPreviewViewModel
        /// </summary>
        [TestMethod]
        public void GetAlertPreviewResponseWithSourceAndCatalogSearchTypeTest()
        {
            //Arrange
            const int selectedAlertId = 101;
            const int userId = 1;
            const string expectedSearchType = "SearchType_SourceAndCatalog";
            SessionManager.UserRoles = new List<string>(new[] { UserRole.CompanyAdministrator });
            MockAlertServiceProxy.Expect(x => x.GetAlertPreview(AlertPreviewRequest)).Return(AlertPreviewResponseWithSourceAndCatalogSearchType).IgnoreArguments();

            //Act
            var actual = _target.GetAlertPreview(selectedAlertId, userId) as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var model = actual.Model as AlertReportPreviewViewModel;
            Assert.IsNotNull(model, "Model should not be null");
            Assert.AreEqual(expectedSearchType, model.SearchType);
            Assert.AreEqual("Source and catalog alert", model.AlertName);
        }

        /// <summary>
        /// Scenario: Test GetAlertPreview method with library as search type
        /// Expectation: Result should return partial view along with AlertReportPreviewViewModel
        /// </summary>
        [TestMethod]
        public void GetAlertPreviewResponseWithLibrarySearchTypeTest()
        {
            //Arrange
            const int selectedAlertId = 101;
            const int userId = 1;
            const string expectedSearchType = "SearchType_Library";
            SessionManager.UserRoles = new List<string>(new[] { UserRole.CompanyAdministrator });
            MockAlertServiceProxy.Expect(x => x.GetAlertPreview(AlertPreviewRequest)).Return(AlertPreviewResponseWithLibrarySearchType).IgnoreArguments();

            //Act
            var actual = _target.GetAlertPreview(selectedAlertId, userId) as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var model = actual.Model as AlertReportPreviewViewModel;
            Assert.IsNotNull(model, "Model should not be null");
            Assert.AreEqual(expectedSearchType, model.SearchType);
            Assert.AreEqual("Library alert", model.AlertName);
        }

        /// <summary>
        /// Scenario: Test method for LoadChangeAlertOwner with list of alert id test.
        /// Expectation: Test method should return ChangeAlertOwnerViewModel with alert owner list.
        /// </summary>
        [TestMethod]
        public void LoadChangeAlertOwnerTest()
        {
            // Arrange
            MockAlertServiceProxy.Expect(x => x.GetAlertOwnerInformation(null)).Return(TestData.AlertOwnerListResponse).IgnoreArguments();
            SessionManager.UserId = TestUserData.UserId;

            //Act
            var actual = _target.LoadChangeAlertOwner(TestData.AlertIdListForLoadChangeAlertOwner) as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as ChangeAlertOwnerViewModel;
            Assert.IsNotNull(viewModel, "View model should not be null");
            Assert.AreEqual(TestData.ChangeAlertOwnerViewModel.AlertOwnerResponses.Count, viewModel.AlertOwnerResponses.Count);
        }

        /// <summary>
        /// Scenario: User pass invalid alert id which he does not have access. 
        /// Expectation: Test method should return bad request status code.
        /// </summary>
        [TestMethod]
        public void LoadChangeAlertOwnerWithBadRequestStatusTest()
        {
            // Arrange
            MockAlertServiceProxy.Expect(x => x.GetAlertOwnerInformation(null)).Return(TestData.AlertOwnerListResponseWithNoAccessStatus).IgnoreArguments();
            SessionManager.UserId = TestUserData.UserId;

            //Act
            var actual = _target.LoadChangeAlertOwner(TestData.NotAccessAlertIdList) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode);
        }

        /// <summary>
        /// Scenario: Test method for LoadChangeAlertOwner with pass null alert id.
        /// Expectation: Test method should return ChangeAlertOwnerViewModel with zero alert owner.
        /// </summary>
        [TestMethod]
        public void LoadNullSelectedAlertIdsWithBadRequestStatusTest()
        {
            // Arrange
            SessionManager.UserId = TestUserData.UserId;

            //Act
            var actual = _target.LoadChangeAlertOwner(null) as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual);
            var viewModel = actual.Model as ChangeAlertOwnerViewModel;
            Assert.IsNotNull(viewModel);
            Assert.AreEqual(0, viewModel.AlertOwnerResponses.Count);
        }

        /// <summary>
        /// Scenario: Test method for SaveChangeAlertOwner action with list of alert owner.
        /// Expectation: Test method should return only success as true.
        /// </summary>
        [TestMethod]
        public void SaveChangeAlertOwnerTest()
        {
            //Arrange
            MockAlertServiceProxy.Expect(x => x.ChangeAlertOwner(null)).Return(new ChangeAlertOwnerResponse { Status = ResponseStatus.Success }).IgnoreArguments();
            SessionManager.UserId = TestUserData.UserId;

            //Act
            var actual = _target.SaveChangeAlertOwner(TestData.AlertOwnerList) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
        }

        /// <summary>
        /// Scenario: Test method for SaveChangeAlertOwner action with failure as response status.
        /// Expectation: Test method should return bad request status code.
        /// </summary>
        [TestMethod]
        public void SaveChangeAlertOwnerWithInvalidDataTest()
        {
            //Arrange
            MockAlertServiceProxy.Expect(x => x.ChangeAlertOwner(null)).Return(new ChangeAlertOwnerResponse { Status = ResponseStatus.Failure }).IgnoreArguments();
            SessionManager.UserId = TestUserData.UserId;

            //Act
            var actual = _target.SaveChangeAlertOwner(TestData.AlertOwnerList) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode);
        }

        /// <summary>
        /// Scenario: Test method for SaveChangeAlertOwner action with null session user id.
        /// Expectation: Test method should return success as false and response message as Please select owner for at least one alert.
        /// </summary>
        [TestMethod]
        public void SaveChangeAlertOwnerWithNullDataTest()
        {
            //Arrange
            MockAlertServiceProxy.Expect(x => x.ChangeAlertOwner(null)).Return(new ChangeAlertOwnerResponse { Status = ResponseStatus.Failure }).IgnoreArguments();

            //Act
            var actual = _target.SaveChangeAlertOwner(TestData.AlertOwnerList) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsFalse(actual.GetObject<bool>("success"));
            Assert.AreEqual(actual.GetObject<string>("response"), TextResources.ChangeOwnerSelectOwnerForAtleastOneAlert);
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the name of the company.
        /// </summary>
        /// <value>
        /// The name of the company.
        /// </value>
        private static string CompanyName
        {
            get { return "test company"; }
        }

        /// <summary>
        /// Gets the company data list.
        /// </summary>
        /// <value>
        /// The company data list.
        /// </value>
        private static List<CompanyData> CompanyDataList
        {
            get
            {
                var companyDataList = new List<CompanyData>();
                var companyData = new CompanyData { CompanyId = 1, CompanyName = "test company" };
                companyDataList.Add(companyData);
                companyData = new CompanyData { CompanyId = 2, CompanyName = "test company 2" };
                companyDataList.Add(companyData);
                return companyDataList;
            }
        }

        /// <summary>
        /// Gets the departments.
        /// </summary>
        /// <value>
        /// The departments.
        /// </value>
        private static List<string> Departments
        {
            get { return new List<string>(new[] { "test department", "test department 2" }); }
        }

        /// <summary>
        /// Gets the report request.
        /// </summary>
        /// <value>
        /// The report request.
        /// </value>
        private static ReportRequest ReportRequest
        {
            get
            {
                return new ReportRequest
                {
                    Department = "test department",
                    CompanyId = 1,
                    StartOffset = 0,
                    Sort = AlertReportSortOptions.Name,
                    SearchBy = AlertReportSearchByOptions.AlertName,
                    SearchText = "Test"
                };
            }
        }

        /// <summary>
        /// Gets the alert overview report request view model.
        /// </summary>
        /// <value>
        /// The alert overview report request view model.
        /// </value>
        private static AlertOverviewReportRequestViewModel AlertOverviewReportRequestViewModel
        {
            get
            {
                return new AlertOverviewReportRequestViewModel
                {
                    Department = "test department",
                    CompanyId = 1,
                    StartOffset = 0,
                    Sort = AlertReportSortOptions.Name,
                    SearchBy = AlertReportSearchByOptions.AlertName,
                    SearchText = "Test"
                };
            }
        }

        /// <summary>
        /// Gets the name of the report request user.
        /// </summary>
        /// <value>
        /// The name of the report request user.
        /// </value>
        private static ReportRequest ReportRequestUserName
        {
            get
            {
                return new ReportRequest
                {
                    Department = "test department",
                    CompanyId = 1,
                    StartOffset = 0,
                    Sort = AlertReportSortOptions.Name,
                    SearchBy = AlertReportSearchByOptions.OwnerName,
                    SearchText = "test"
                };
            }
        }

        /// <summary>
        /// Gets the report response.
        /// </summary>
        /// <value>
        /// The report response.
        /// </value>
        private static ReportResponse ReportResponse
        {
            get
            {
                return new ReportResponse
                {
                    Alerts = AlertReportList,
                    TotalResult = AlertReportList.Count
                };
            }
        }

        /// <summary>
        /// Gets the alert report list.
        /// </summary>
        /// <value>
        /// The alert report list.
        /// </value>
        private static List<AlertReport> AlertReportList
        {
            get
            {
                var alertReportList = new List<AlertReport>();
                var alertReport = new AlertReport { Id = 101, Name = "test alert", FullName = "test owner", SharingType = SharingTypes.Private.ToString(CultureInfo.InvariantCulture), Status = "Geen e-mails" };
                alertReportList.Add(alertReport);
                alertReport = new AlertReport { Id = 102, Name = "test alert 2", FullName = "test owner 2", SharingType = SharingTypes.Group.ToString(CultureInfo.InvariantCulture), Status = string.Empty };
                alertReportList.Add(alertReport);
                return alertReportList;
            }
        }

        /// <summary>
        /// Gets the alert overview report view model.
        /// </summary>
        /// <value>
        /// The alert overview report view model.
        /// </value>
        private static AlertOverviewReportViewModel AlertOverviewReportViewModel
        {
            get { return new AlertOverviewReportViewModel { CompanyId = 1, Department = string.Empty, Sort = AlertReportSortOptions.Name }; }
        }

        /// <summary>
        /// Gets the alert preview request.
        /// </summary>
        /// <value>
        /// The alert preview request.
        /// </value>
        private static AlertPreviewRequest AlertPreviewRequest
        {
            get { return new AlertPreviewRequest { AlertId = 101, CompanyId = 1, UserId = 102, IsReportPreview = true }; }
        }

        /// <summary>
        /// Gets the alert preview response.
        /// </summary>
        /// <value>
        /// The alert preview response.
        /// </value>
        private static AlertPreviewResponse AlertPreviewResponseBadRequest
        {
            get
            {
                return new AlertPreviewResponse
                {
                    Status = ResponseStatus.Invalid
                };
            }
        }

        /// <summary>
        /// Gets the type of the alert preview response with no frequency and no search.
        /// </summary>
        /// <value>
        /// The type of the alert preview response with no frequency and no search.
        /// </value>
        private static AlertPreviewResponse AlertPreviewResponseWithNoFrequencyAndNoSearchType
        {
            get
            {
                return new AlertPreviewResponse
                {
                    Status = ResponseStatus.Success,
                    DateCreated = DateTime.Now.AddDays(-100),
                    SharingTypeId = SharingTypes.Private.ToString(CultureInfo.InvariantCulture)
                };
            }
        }

        /// <summary>
        /// Gets the alert preview response with daily frequency and comprehensive search.
        /// </summary>
        /// <value>
        /// The alert preview response with daily frequency and comprehensive search.
        /// </value>
        private static AlertPreviewResponse AlertPreviewResponseWithDailyFrequencyAndComprehensiveSearchType
        {
            get
            {
                return new AlertPreviewResponse
                {
                    Status = ResponseStatus.Success,
                    Frequency = AlertFrequency.Daily,
                    SearchType = SearchType.Comprehensive,
                    DateCreated = DateTime.Now.AddDays(-100),
                    SharingTypeId = SharingTypes.Private.ToString(CultureInfo.InvariantCulture),
                    TomeSharedAsDepartment = "W"
                };
            }
        }

        /// <summary>
        /// Gets the alert preview response with weekly frequency and current content search.
        /// </summary>
        /// <value>
        /// The alert preview response with weekly frequency and current content search.
        /// </value>
        private static AlertPreviewResponse AlertPreviewResponseWithWeeklyFrequencyAndCurrentContentSearchType
        {
            get
            {
                return new AlertPreviewResponse
                {
                    Status = ResponseStatus.Success,
                    Frequency = AlertFrequency.Weekly,
                    SearchType = SearchType.CurrentContent,
                    DateCreated = DateTime.Now.AddDays(-100),
                    SharingTypeId = SharingTypes.Private.ToString(CultureInfo.InvariantCulture),
                    CompanyAccessRights = "L"
                };
            }
        }

        /// <summary>
        /// Gets the alert preview response with send alert email.
        /// </summary>
        /// <value>
        /// The alert preview response with send alert email.
        /// </value>
        private static AlertPreviewResponse AlertPreviewResponseWithSendAlertEmailAndSharedUsersAndSharedDepartments
        {
            get
            {
                return new AlertPreviewResponse
                {
                    Status = ResponseStatus.Success,
                    DateCreated = DateTime.Now.AddDays(-100),
                    SharingTypeId = SharingTypes.Private.ToString(CultureInfo.InvariantCulture),
                    TotalUserShared = 5,
                    TotalDepartmentShared = 2,
                    IsSendAlertEmail = true,
                    ShowSeparateCcMessage = true
                };
            }
        }

        /// <summary>
        /// Gets the alert preview response with not shared alerts.
        /// </summary>
        /// <value>
        /// The alert preview response with not shared alerts.
        /// </value>
        private static AlertPreviewResponse AlertPreviewResponseWithNotSharedAlerts
        {
            get
            {
                return new AlertPreviewResponse
                {
                    Status = ResponseStatus.Success,
                    DateCreated = DateTime.Now.AddDays(-100),
                    SharingTypeId = SharingTypes.Private.ToString(CultureInfo.InvariantCulture),
                    TotalUserShared = 0,
                    TotalDepartmentShared = 0
                };
            }
        }

        /// <summary>
        /// Gets the type of the alert preview response with basic search.
        /// </summary>
        /// <value>
        /// The type of the alert preview response with basic search.
        /// </value>
        private static AlertPreviewResponse AlertPreviewResponseWithBasicSearchType
        {
            get
            {
                return new AlertPreviewResponse
                {
                    Status = ResponseStatus.Success,
                    SearchType = SearchType.Basic,
                    DateCreated = DateTime.Now.AddDays(-100),
                    SharingTypeId = SharingTypes.Private.ToString(CultureInfo.InvariantCulture),
                    IsSendAlertEmail = true
                };
            }
        }

        /// <summary>
        /// Gets the type of the alert preview response with intraday frequency and dossier search.
        /// </summary>
        /// <value>
        /// The type of the alert preview response with intraday frequency and dossier search.
        /// </value>
        private static AlertPreviewResponse AlertPreviewResponseWithIntradayFrequencyAndDossierSearchType
        {
            get
            {
                return new AlertPreviewResponse
                {
                    Status = ResponseStatus.Success,
                    SearchType = SearchType.Dossier,
                    DateCreated = DateTime.Now.AddDays(-100),
                    SharingTypeId = SharingTypes.Private.ToString(CultureInfo.InvariantCulture),
                    Frequency = AlertFrequency.Intraday
                };
            }
        }

        /// <summary>
        /// Gets the type of the alert preview response with parliament history search.
        /// </summary>
        /// <value>
        /// The type of the alert preview response with parliament history search.
        /// </value>
        private static AlertPreviewResponse AlertPreviewResponseWithParliamentHistorySearchType
        {
            get
            {
                return new AlertPreviewResponse
                {
                    Status = ResponseStatus.Success,
                    SearchType = SearchType.ParliamentHistory,
                    DateCreated = DateTime.Now.AddDays(-100),
                    SharingTypeId = SharingTypes.Private.ToString(CultureInfo.InvariantCulture),
                };
            }
        }

        /// <summary>
        /// Gets the type of the alert preview response with document browser with source search.
        /// </summary>
        /// <value>
        /// The type of the alert preview response with document browser with source search.
        /// </value>
        private static AlertPreviewResponse AlertPreviewResponseWithDocumentBrowserWithSourceSearchType
        {
            get
            {
                return new AlertPreviewResponse
                {
                    Status = ResponseStatus.Success,
                    SearchType = SearchType.DocumentBrowserWithBron,
                    DateCreated = DateTime.Now.AddDays(-100),
                    SharingTypeId = SharingTypes.Private.ToString(CultureInfo.InvariantCulture),
                };
            }
        }

        /// <summary>
        /// Gets the alert preview response with source and catalog search type.
        /// </summary>
        /// <value>
        /// The alert preview response with daily frequency and source and catalog.
        /// </value>
        private static AlertPreviewResponse AlertPreviewResponseWithSourceAndCatalogSearchType
        {
            get
            {
                return new AlertPreviewResponse
                {
                    Status = ResponseStatus.Success,
                    Frequency = AlertFrequency.Daily,
                    SearchType = SearchType.SourceAndCatalog,
                    DateCreated = DateTime.Now.AddDays(-100),
                    SharingTypeId = SharingTypes.Private.ToString(CultureInfo.InvariantCulture),
                    TomeSharedAsDepartment = "W",
                    AlertName = "Source and catalog alert"
                };
            }
        }

        /// <summary>
        /// Gets the alert preview response with library search type.
        /// </summary>
        /// <value>
        /// The alert preview response with library search type.
        /// </value>
        private static AlertPreviewResponse AlertPreviewResponseWithLibrarySearchType
        {
            get
            {
                return new AlertPreviewResponse
                {
                    Status = ResponseStatus.Success,
                    Frequency = AlertFrequency.Daily,
                    SearchType = SearchType.Library,
                    DateCreated = DateTime.Now.AddDays(-100),
                    SharingTypeId = SharingTypes.Private.ToString(CultureInfo.InvariantCulture),
                    TomeSharedAsDepartment = "W",
                    AlertName = "Library alert"
                };
            }
        }

        /// <summary>
        /// Gets the user detail.
        /// </summary>
        /// <value>
        /// The user detail.
        /// </value>
        private static UserDetails UserDetail
        {
            get
            {
                return new UserDetails
                {
                    CompanyId = 1,
                    UserId = 1,
                    FullName = "Test"
                };
            }
        }

        #endregion
    }
}