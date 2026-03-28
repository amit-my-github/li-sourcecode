using LI.Core.Common.Constants;
using LI.Model.BusinessModel.Company;
using LI.Model.BusinessModel.Dossier;
using LI.Model.BusinessModel.Reports.Dossier;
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
using System.Web.Mvc;

namespace LI.Web.Test.Areas.Administrator.Controllers.Reports
{
    /// <summary>
    /// Dossier overview report controller test class
    /// </summary>
    [TestClass]
    public class DossierOverviewReportControllerTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target controller
        /// </summary>
        private DossierOverviewReportController _target;

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the test context which provides information about and functionality for the current test run.
        /// </summary>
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
            _target = new DossierOverviewReportController
            {
                DossierOverviewReportService = MockDossierOverviewReportProxy,
                UserManagementService = MockUserManagementServiceProxy,
                CompanyManagementService = MockCompanyManagementServiceProxy,
                DossierManagementService = MockDossierManagementServiceProxy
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
        /// Scenario: Test Index action for LI admin.
        /// Expectation: Result and its viewmodel should not be null.
        /// </summary>
        [TestMethod]
        public void IndexForLegalIntelligenceAdminTest()
        {
            //Arrange
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
            SessionManager.CompanyId = 1;
            MockCompanyManagementServiceProxy.Expect(x => x.GetCompanies()).Return(CompanyDataList).IgnoreArguments();

            //Act
            var actual = _target.Index() as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var model = actual.Model as DossierOverviewReportViewModel;
            Assert.IsNotNull(model, "Model should not be null");
            Assert.IsNotNull(model.CompaniesData, "Company list should not be null");
            Assert.AreEqual(CompanyDataList.ElementAt(0).CompanyId, model.CompaniesData.ElementAt(0).CompanyId);
            Assert.AreEqual(CompanyDataList.ElementAt(0).CompanyName, model.CompaniesData.ElementAt(0).CompanyName);
            Assert.AreEqual(CompanyDataList.ElementAt(1).CompanyId, model.CompaniesData.ElementAt(1).CompanyId);
            Assert.AreEqual(CompanyDataList.ElementAt(1).CompanyName, model.CompaniesData.ElementAt(1).CompanyName);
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
            MockCompanyManagementServiceProxy.Expect(x => x.GetCompanyNameById(CompanyDataList.ElementAt(0).CompanyId)).Return(CompanyDataList.ElementAt(0).CompanyName).IgnoreArguments();

            //Act
            var actual = _target.Index() as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var model = actual.Model as DossierOverviewReportViewModel;
            Assert.IsNotNull(model, "Model should not be null");
            Assert.IsNotNull(model.CompaniesData, "Company list should not be null");
            Assert.AreEqual(CompanyDataList.ElementAt(0).CompanyId, model.CompaniesData.ElementAt(0).CompanyId);
            Assert.AreEqual(CompanyDataList.ElementAt(0).CompanyName, model.CompaniesData.ElementAt(0).CompanyName);
            Assert.IsNotNull(model.SortOptions, "Sort options should not be null");
        }

        /// <summary>
        /// Scenario: Test GetDepartmentsByCompanyId action.
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void GetDepartmentsByCompanyIdTest()
        {
            //Arrange
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
            MockUserManagementServiceProxy.Expect(x => x.GetDepartmentsByCompanyId(CompanyDataList.ElementAt(0).CompanyId)).Return(DepartmentList).IgnoreArguments();

            //Act
            var actual = _target.GetDepartmentsByCompanyId(CompanyDataList.ElementAt(0).CompanyId);

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var model = actual.Data as List<string>;
            Assert.IsNotNull(model, "Model should not be null");
            Assert.AreEqual("Alle afdelingen", model[0]);
            Assert.AreEqual(DepartmentList[0], model[1]);
            Assert.AreEqual(DepartmentList[1], model[2]);
        }

        /// <summary>
        /// Scenario: Test GetDossiers action.
        /// Expectation: Result should not be null and should return response model.
        /// </summary>
        [TestMethod]
        public void GetDossiersTest()
        {
            //Arrange
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
            SessionManager.CompanyId = 1;
            MockDossierOverviewReportProxy.Expect(x => x.GetDossiers(ReportRequest)).Return(ReportResponse).IgnoreArguments();

            //Act
            var actual = _target.GetDossiers(DossierOverviewReportRequestViewModel);

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var model = actual.Data as ReportResponse;
            Assert.IsNotNull(model, "Model should not be null");
            Assert.IsNotNull(model.Dossiers, "Dossiers should not be null");
            Assert.AreEqual(ReportResponse.Dossiers[0].Id, model.Dossiers[0].Id);
            Assert.AreEqual(true, model.ShowDossierId);
            Assert.AreEqual(ReportResponse.TotalResult, model.TotalResult);
            Assert.AreEqual(ReportResponse.Dossiers[0].Name, model.Dossiers[0].Name);
            Assert.AreEqual(ReportResponse.Dossiers[0].Owner, model.Dossiers[0].Owner);
            Assert.AreEqual(ReportResponse.Dossiers[0].SharingType, model.Dossiers[0].SharingType);
            Assert.AreEqual(ReportResponse.Dossiers[0].TotalDocuments, model.Dossiers[0].TotalDocuments);
            Assert.AreEqual(ReportResponse.Dossiers[0].SharedUserCount, model.Dossiers[0].SharedUserCount);
            Assert.AreEqual(ReportResponse.Dossiers[1].Name, model.Dossiers[1].Name);
            Assert.AreEqual(ReportResponse.Dossiers[1].Owner, model.Dossiers[1].Owner);
            Assert.AreEqual(ReportResponse.Dossiers[1].SharingType, model.Dossiers[1].SharingType);
            Assert.AreEqual(ReportResponse.Dossiers[1].TotalDocuments, model.Dossiers[1].TotalDocuments);
            Assert.AreEqual(ReportResponse.Dossiers[1].SharedUserCount, model.Dossiers[1].SharedUserCount);
        }

        /// <summary>
        /// Scenario: Test GetDossiers action with all departments selected.
        /// Expectation: Result should not be null and should return response model.
        /// </summary>
        [TestMethod]
        public void GetDossiersWithAllDepartmentsTest()
        {
            //Arrange
            var request = DossierOverviewReportRequestViewModel;
            request.Department = TextResources.DossierOverviewReportAllDepartments;
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
            SessionManager.CompanyId = 1;
            MockDossierOverviewReportProxy.Expect(x => x.GetDossiers(ReportRequest)).Return(ReportResponse).IgnoreArguments();

            //Act
            var actual = _target.GetDossiers(request);

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var model = actual.Data as ReportResponse;
            Assert.IsNotNull(model, "Model should not be null");
            Assert.IsNotNull(model.Dossiers, "Dossiers should not be null");
            Assert.AreEqual(ReportResponse.Dossiers[0].Id, model.Dossiers[0].Id);
            Assert.AreEqual(true, model.ShowDossierId);
            Assert.AreEqual(ReportResponse.TotalResult, model.TotalResult);
            Assert.AreEqual(ReportResponse.Dossiers[0].Name, model.Dossiers[0].Name);
            Assert.AreEqual(ReportResponse.Dossiers[0].Owner, model.Dossiers[0].Owner);
            Assert.AreEqual(ReportResponse.Dossiers[0].SharingType, model.Dossiers[0].SharingType);
            Assert.AreEqual(ReportResponse.Dossiers[0].TotalDocuments, model.Dossiers[0].TotalDocuments);
            Assert.AreEqual(ReportResponse.Dossiers[0].SharedUserCount, model.Dossiers[0].SharedUserCount);
            Assert.AreEqual(ReportResponse.Dossiers[1].Name, model.Dossiers[1].Name);
            Assert.AreEqual(ReportResponse.Dossiers[1].Owner, model.Dossiers[1].Owner);
            Assert.AreEqual(ReportResponse.Dossiers[1].SharingType, model.Dossiers[1].SharingType);
            Assert.AreEqual(ReportResponse.Dossiers[1].TotalDocuments, model.Dossiers[1].TotalDocuments);
            Assert.AreEqual(ReportResponse.Dossiers[1].SharedUserCount, model.Dossiers[1].SharedUserCount);
        }

        /// <summary>
        /// Scenario: Test GetDossiers action with invalid model state.
        /// Expectation: Result should not be null and should return response model.
        /// </summary>
        [TestMethod]
        public void GetDossiersWithInvalidModelStateTest()
        {
            //Arrange
            _target.ModelState.AddModelError("SearchText", @"Invalid text");

            //Act
            var actual = _target.GetDossiers(DossierOverviewReportRequestViewModel);

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var model = actual.Data as ReportResponse;
            Assert.IsNotNull(model, "Model should not be null");
            Assert.AreEqual(TextResources.InvalidData, model.ErrorMessage);
        }

        /// <summary>
        /// Scenario: Test LoadChangeDossierOwner action
        /// Expectation: Result should not be null
        /// </summary>
        [TestMethod]
        public void LoadChangeDossierOwnerTest()
        {
            //Arrange
            SessionManager.UserId = TestUserData.UserId;
            var response = TestData.DossierOwnerResponseData;
            const int dossierId = 5;
            MockDossierManagementServiceProxy.Expect(x => x.GetDossierOwnerInformation(null)).Return(response).IgnoreArguments();

            // Act
            var actual = _target.LoadChangeDossierOwner(dossierId) as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as ChangeDossierOwnerViewModel;
            Assert.IsNotNull(viewModel, "view Model should not be null");
            Assert.IsNotNull(viewModel.DossierOwnerResponses, "DossierOwnerResponses should not be null");
            Assert.AreEqual(response.Count, viewModel.DossierOwnerResponses.Count, "Invalid Count");
        }

        /// <summary>
        /// Scenario: Test method for LoadChangeDossierOwner with invalid dossier id.
        /// Expectation: Test method should return ChangeDossierOwnerViewModel with zero dossier owner.
        /// </summary>
        [TestMethod]
        public void LoadNullSelectedAlertIdsWithBadRequestStatusTest()
        {
            // Arrange
            SessionManager.UserId = TestUserData.UserId;
            const int dossierId = 0;

            //Act
            var actual = _target.LoadChangeDossierOwner(dossierId) as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual);
            var viewModel = actual.Model as ChangeDossierOwnerViewModel;
            Assert.IsNotNull(viewModel);
            Assert.AreEqual(0, viewModel.DossierOwnerResponses.Count);
        }

        /// <summary>
        /// Scenario: Test the method save change dossier owner.
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void SaveChangeDossierOwnerTest()
        {
            //Arrange
            SessionManager.UserId = 25;
            SessionManager.UserRoles = new List<string>(new[] { UserRole.CompanyAdministrator });
            var requestData = new ChangeDossierOwnerRequest { UserId = 25, CompanyId = 2 };
            var response = new ChangeDossierOwnerResponse { SharedCount = 5, UserFullName = "test", DossierId = 1145 };
            MockDossierManagementServiceProxy.Expect(x => x.ChangeDossierOwnerByAdmin(requestData)).Return(response).IgnoreArguments();

            //Act
            var actual = _target.SaveChangeDossierOwner(DossierOwners);

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var model = actual.Data as ChangeDossierOwnerResponse;
            Assert.IsNotNull(model);
            Assert.AreEqual("test", model.UserFullName);
            Assert.AreEqual(1145, model.DossierId);
            Assert.AreEqual(5, model.SharedCount);
        }

        /// <summary>
        /// Scenario: Test the method save change dossier owner for unauthorized user.
        /// Expectation: Result should be null.
        /// </summary>
        [TestMethod]
        public void SaveChangeDossierOwnerForUnauthorizedUserTest()
        {
            //Act
            var actual = _target.SaveChangeDossierOwner(DossierOwners);

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var model = actual.Data as ChangeDossierOwnerResponse;
            Assert.IsNull(model);
        }

        /// <summary>
        /// Scenario: Test DossierOverviewReportExport action method to export report with null request.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void DossierOverviewReportExportWithNullRequestTest()
        {
            //Act
            var actual = _target.DossierOverviewReportExport(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(false, actual.GetObject<bool>("Success"));
            Assert.IsTrue(actual.GetObject<string>("Message").IndexOf(TextResources.AdminReportNotFoundMessage, StringComparison.Ordinal) > -1);
        }

        /// <summary>
        /// Scenario: Test DossierOverviewReportExport action method to export report.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void DossierOverviewReportExportTest()
        {
            //Arrange
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
            SessionManager.CompanyId = 1;
            SessionManager.UserId = 1;
            MockDossierOverviewReportProxy.Expect(x => x.DossierOverviewReportExport(null)).IgnoreArguments();

            //Act
            var actual = _target.DossierOverviewReportExport(DossierOverviewReportRequestViewModel);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            var response = actual.Data as JsonResponse;
            Assert.IsNotNull(response);
            Assert.IsTrue(response.Success);
            Assert.IsNull(response.Data);
            Assert.IsTrue(string.IsNullOrWhiteSpace(response.Message));
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the dossier owners.
        /// </summary>
        /// <value>
        /// The dossier owners.
        /// </value>
        private static ICollection<DossierOwner> DossierOwners
        {
            get
            {
                var companyDataList = new List<DossierOwner>();
                var dossierOwner = new DossierOwner { DossierId = 1125, MappedAlertIds = new List<int> { 2, 5 }, NewOwnerId = 56456 };
                companyDataList.Add(dossierOwner);
                dossierOwner = new DossierOwner { DossierId = 1123, MappedAlertIds = new List<int> { 21, 51 }, NewOwnerId = 564561 };
                companyDataList.Add(dossierOwner);
                return companyDataList;
            }
        }

        /// <summary>
        /// Gets the company data list.
        /// </summary>
        /// <value>
        /// The company data list.
        /// </value>
        private static ICollection<CompanyData> CompanyDataList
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
        /// Gets the department list.
        /// </summary>
        /// <value>
        /// The department list.
        /// </value>
        private static List<string> DepartmentList
        {
            get { return new List<string>(new[] { "Department 1", "Department 2" }); }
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
                    Department = "Department 1",
                    CompanyId = 1,
                    SearchText = null,
                    StartOffset = 0,
                    Sort = DossierReportSortOptions.Name,
                    ShowDossierId = true
                };
            }
        }

        /// <summary>
        /// Gets the report request.
        /// </summary>
        /// <value>
        /// The report request.
        /// </value>
        private static DossierOverviewReportRequestViewModel DossierOverviewReportRequestViewModel
        {
            get
            {
                return new DossierOverviewReportRequestViewModel
                {
                    Department = "Department 1",
                    CompanyId = 1,
                    SearchText = null,
                    StartOffset = 0,
                    Sort = DossierReportSortOptions.Name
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
                    Dossiers = DossierReportList,
                    TotalResult = DossierReportList.Count
                };
            }
        }

        /// <summary>
        /// Gets the dossier report list.
        /// </summary>
        /// <value>
        /// The dossier report list.
        /// </value>
        private static List<DossierReport> DossierReportList
        {
            get
            {
                var dossierReportList = new List<DossierReport>();
                var dossierReport = new DossierReport { Id = 10, Name = "test dossier 1", Owner = "test owner 1", TotalDocuments = 5, SharedUserCount = 3, LastChangedDate = DateTime.Now.AddDays(-5), SharingType = SharingTypes.Private.ToString(CultureInfo.InvariantCulture) };
                dossierReportList.Add(dossierReport);
                dossierReport = new DossierReport { Name = "test dossier 2", Owner = "test owner 2", TotalDocuments = 3, SharedUserCount = 0, LastChangedDate = DateTime.Now.AddDays(-2), SharingType = SharingTypes.Private.ToString(CultureInfo.InvariantCulture) };
                dossierReportList.Add(dossierReport);
                return dossierReportList;
            }
        }

        #endregion
    }
}
