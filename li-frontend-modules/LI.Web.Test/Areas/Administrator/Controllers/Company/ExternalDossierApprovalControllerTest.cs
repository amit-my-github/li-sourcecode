using LI.Core.Common.Constants;
using LI.Model.BusinessModel.Company;
using LI.Model.BusinessModel.Reports.Dossier;
using LI.Web.Areas.Administrator.Controllers.Company;
using LI.Web.Areas.Administrator.ViewModel;
using LI.Web.Core.General;
using LI.Web.Infrastructure.Extensions;
using LI.Web.Test.Common;
using LI.Web.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Rhino.Mocks;
using System.Collections.Generic;
using System.Net;
using System.Web.Mvc;

namespace LI.Web.Test.Areas.Administrator.Controllers.Company
{
    /// <summary>
    /// Test class for external dossier approval controller 
    /// </summary>
    [TestClass]
    public class ExternalDossierApprovalControllerTest : TestBase
    {

        #region Member variables

        /// <summary>
        /// The target controller
        /// </summary>
        private ExternalDossierApprovalController _target;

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
            _target = new ExternalDossierApprovalController
            {
                ExternalDossierEmailDomainWhitelistManagementServiceProxy = MockExternalDossierEmailDomainWhitelistManagementServiceProxy,
                ExternalDossierOverviewService = MockExternalDossierOverviewProxy,
                CompanyManagementService =  MockCompanyManagementServiceProxy,
                UserManagementService =MockUserManagementServiceProxy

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
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void IndexTest()
        {
            //Arrange
            SessionManager.UserRoles = new List<string>(new[] { UserRole.CompanyAdministrator });
            SessionManager.CompanyId = 1;
            MockCompanyManagementServiceProxy.Expect(x => x.GetCompanyNameById(CompanyData.CompanyId)).Return(CompanyData.CompanyName).IgnoreArguments();
            
            //Act
            var actual = _target.Index(SessionManager.CompanyId) as ViewResult;
           
            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var model = actual.Model as ExternalDossierApprovalViewModel;
            Assert.IsNotNull(model, "Model should not be null");
            Assert.AreEqual(CompanyData.CompanyName, model.ExternalDossierViewModel.CompanyName);
        }

        /// <summary>
        /// Scenario: Test get external dossier. 
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void GetExternalDossierTest()
        {
            // Arrange
            SessionManager.CompanyId = TestUserData.CompanyId;
            var response = ExternalDossierEmailDomainWhitelists;
            MockExternalDossierEmailDomainWhitelistManagementServiceProxy.Expect(x => x.GetExternalDossierEmailDomainWhitelist(1)).Return(response).IgnoreArguments();

            // Act
            var actual = _target.GetExternalDossierEmailDomainWhitelist() as JsonResult;

            // Assert
            CheckGetExternalDossierEmailDomainList(actual, response);
        }


        /// <summary>
        /// Scenario: Test save external dossier. 
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void SaveTest()
        {
            //Arrange
            SessionManager.CompanyId = TestUserData.CompanyId;
            SessionManager.UserId = TestUserData.UserId;
            const string response = ResponseStatus.Success;
            MockExternalDossierEmailDomainWhitelistManagementServiceProxy.Expect(x => x.Save(ExternalDossierEmailDomainWhitelists)).Return(response).IgnoreArguments();

            //Act
            var actual = _target.Save(ExternalDossierApprovalViewModels) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            Assert.AreEqual(true, actual.GetObject<bool>("success"));
        }

        /// <summary>
        /// Scenario: Test save external dossier. 
        /// Expectation: Result should not be not found.
        /// </summary>
        [TestMethod]
        public void SaveNotFoundTest()
        {
            //Arrange
            SessionManager.CompanyId = TestUserData.CompanyId;
            SessionManager.UserId = TestUserData.UserId;
            const string response = ResponseStatus.NotFound;
            MockExternalDossierEmailDomainWhitelistManagementServiceProxy.Expect(x => x.Save(ExternalDossierEmailDomainWhitelists)).Return(response).IgnoreArguments();

            //Act
            var actual = _target.Save(ExternalDossierApprovalViewModels) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            Assert.AreEqual(true, actual.GetObject<bool>("success"));
        }

        /// <summary>
        /// Scenario: Test save external dossier. 
        /// Expectation: Result should not be null and model invalid.
        /// </summary>
        [TestMethod]
        public void SaveModelValidTest()
        {
            //Arrange
            _target.ModelState.AddModelError("emaildomain", @"email domain is required");
            SessionManager.CompanyId = TestUserData.CompanyId;
            SessionManager.UserId = TestUserData.UserId;
            const string response = ResponseStatus.NotFound;
            MockExternalDossierEmailDomainWhitelistManagementServiceProxy.Expect(x => x.Save(ExternalDossierEmailDomainWhitelists)).Return(response).IgnoreArguments();

            //Act
            var actual = _target.Save(ExternalDossierApprovalViewModels) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            Assert.AreEqual(false, actual.GetObject<bool>("success"));
        }

        /// <summary>
        /// Scenario: Test delete external dossier. 
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void DeleteTest()
        {
            //Arrange
            SessionManager.CompanyId = TestUserData.CompanyId;
            SessionManager.UserId = TestUserData.UserId;
            const string response = ResponseStatus.Success;
            MockExternalDossierEmailDomainWhitelistManagementServiceProxy.Expect(x => x.Delete(ExternalDossierEmailDomainWhitelists[0])).Return(response).IgnoreArguments();

            //Act
            var actual = _target.Delete(1) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            Assert.AreEqual(true, actual.GetObject<bool>("success"));
        }

        /// <summary>
        /// Scenario: Test delete external dossier. 
        /// Expectation: Result should not be null and not found.
        /// </summary>
        [TestMethod]
        public void DeleteNotFoundTest()
        {
            //Arrange
            SessionManager.CompanyId = TestUserData.CompanyId;
            SessionManager.UserId = TestUserData.UserId;
            const string response = ResponseStatus.NotFound;
            MockExternalDossierEmailDomainWhitelistManagementServiceProxy.Expect(x => x.Delete(ExternalDossierEmailDomainWhitelists[0])).Return(response).IgnoreArguments();

            //Act
            var actual = _target.Delete(1) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            Assert.AreEqual(true, actual.GetObject<bool>("success"));
        }

        /// <summary>
        /// Scenario: Test delete external dossier. 
        /// Expectation: Result should not be null and bad request.
        /// </summary>
        [TestMethod]
        public void DeleteBadRequestTest()
        {
            //Arrange
            SessionManager.CompanyId = TestUserData.CompanyId;
            SessionManager.UserId = TestUserData.UserId;
            const string response = null;
            MockExternalDossierEmailDomainWhitelistManagementServiceProxy.Expect(x => x.Delete(null)).Return(response).IgnoreArguments();

            //Act
            var actual = _target.Delete(1) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode, "Invalid response status code");
        }

        /// <summary>
        /// Scenario: Test delete external dossier. 
        /// Expectation: Result should not be null and bad request.
        /// </summary>
        [TestMethod]
        public void GetExternalDossiersReportTest()
        {
            //Arrange
            SessionManager.UserRoles = new List<string>(new[] { UserRole.CompanyAdministrator });
            SessionManager.CompanyId = 1;
            var externalDossierReportRequestViewModel = new ExternalDossierReportRequestViewModel();
            MockExternalDossierOverviewProxy.Expect(x => x.GetExternalDossiers(ReportRequest)).Return(ReportResponse).IgnoreArguments();


            //Act
            var actual = _target.GetExternalDossiers(null, externalDossierReportRequestViewModel);

            CheckGetExternalDossierReport(actual, ReportResponse);
        }

        /// <summary>
        /// Scenario: Test Export method.
        /// Expectation: Result should return excel file.
        /// </summary>
        [TestMethod]
        public void ExportTest()
        {
            //Arrange
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
            SessionManager.CompanyId = 1;
            var bytes = new byte[] { 1, 2, 3 };
            MockExternalDossierOverviewProxy.Expect(x => x.Export(ReportRequest)).Return(bytes).IgnoreArguments();

            //Act
            var actual = _target.Export(null, ExternalDossierOverviewReportViewModel) as FileContentResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(Infrastructure.Results.ContentResult.GetContentType("EXCEL2007"), actual.ContentType);
            Assert.AreEqual(bytes, actual.FileContents);
        }

        /// <summary>
        /// Scenario: Test Export method.
        /// Expectation: Result should return excel file.
        /// </summary>
        [TestMethod]
        public void UpdateApprovalStatusTest()
        {
            //Arrange
            SessionManager.UserRoles = new List<string>(new[] { UserRole.CompanyAdministrator });
            SessionManager.CompanyId = 1;
            SessionManager.UserId = 10;

            var externalDossierReportRequestViewModel = new ExternalDossierReportRequestViewModel();
            MockExternalDossierOverviewProxy.Expect(x => x.UpdateApprovalStatus(ReportRequest)).Return(ResponseStatus.Success).IgnoreArguments();


            //Act
            var actual = _target.UpdateApprovalStatus(null, externalDossierReportRequestViewModel) as JsonResult;

            var jsonToken = actual.Parse();
            Assert.AreEqual(true, jsonToken.GetObject<bool>("success"));
        }

        /// <summary>
        /// Checks the get external dossier email domain list.
        /// </summary>
        /// <param name="actual">The actual.</param>
        /// <param name="response">The response.</param>
        private static void CheckGetExternalDossierEmailDomainList(JsonResult actual, List<ExternalDossierEmailDomainWhitelist> response)
        {
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsNotNull(actual.Data, "Result data should not be null");
            var jsonToken = actual.Parse();
            var externalDossierEmailDomain = jsonToken.GetObject<List<ExternalDossierEmailDomainWhitelist>>("response");
            Assert.AreEqual(true, jsonToken.GetObject<bool>("success"));
            Assert.AreEqual(response.Count, externalDossierEmailDomain.Count);
        }

        /// <summary>
        /// Checks the get external dossier report.
        /// </summary>
        /// <param name="actual">The actual.</param>
        /// <param name="response">The response.</param>
        private static void CheckGetExternalDossierReport(JsonResult actual, ExternalDossierReportResponse response)
        {
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsNotNull(actual.Data, "Result data should not be null");
            var jsonToken = actual.Parse();
            var externalDossierReportDomain = jsonToken.GetObject<List<ExternalDossierReport>>("Dossiers");
            Assert.AreEqual(response.Dossiers.Count, externalDossierReportDomain.Count);
        }
        
        #endregion

        #region Test Data

        /// <summary>
        /// Gets the external dossier email domain whitelists.
        /// </summary>
        /// <value>
        /// The external dossier email domain whitelists.
        /// </value>
        private static List<ExternalDossierEmailDomainWhitelist> ExternalDossierEmailDomainWhitelists
        {
            get
            {
                var items = new List<ExternalDossierEmailDomainWhitelist>();
                var item = new ExternalDossierEmailDomainWhitelist { Id = 1, CompanyId = 1, CreatedBy = 32, EmailDomain = "abc.com" };
                items.Add(item);
                item = new ExternalDossierEmailDomainWhitelist { Id = 1, CompanyId = 1, CreatedBy = 32, EmailDomain = "abc1.com" };
                items.Add(item);
                item = new ExternalDossierEmailDomainWhitelist { Id = 1, CompanyId = 1, CreatedBy = 32, EmailDomain = "abc2.com" };
                items.Add(item);
                item = new ExternalDossierEmailDomainWhitelist { Id = 1, CompanyId = 1, CreatedBy = 32, EmailDomain = "abc3.com" };
                items.Add(item);
                return items;
            }
        }

        /// <summary>
        /// Gets the external dossier email domain whitelists.
        /// </summary>
        /// <value>
        /// The external dossier email domain whitelists.
        /// </value>
        private static List<ExternalDossierApprovalViewModel> ExternalDossierApprovalViewModels
        {
            get
            {
                var items = new List<ExternalDossierApprovalViewModel>();
                var item = new ExternalDossierApprovalViewModel { Id = 1, EmailDomain = "abc.com" };
                items.Add(item);
                item = new ExternalDossierApprovalViewModel { Id = 1, EmailDomain = "abc1.com" };
                items.Add(item);
                item = new ExternalDossierApprovalViewModel { Id = 1, EmailDomain = "abc2.com" };
                items.Add(item);
                item = new ExternalDossierApprovalViewModel { Id = 1, EmailDomain = "abc3.com" };
                items.Add(item);
                return items;
            }
        }

        /// <summary>
        /// Gets the company data list.
        /// </summary>
        /// <value>
        /// The company data list.
        /// </value>
        private static CompanyData CompanyData
        {
            get
            {
                return new CompanyData { CompanyId = 1, CompanyName = "test company" };
            }
        }

        /// <summary>
        /// Gets the report request.
        /// </summary>
        /// <value>
        /// The report request.
        /// </value>
        private static ExternalDossierReportRequest ReportRequest
        {
            get
            {
                return new ExternalDossierReportRequest
                {

                    CompanyId = 1,
                    StartOffset = 0,
                    IsCompanyAdmin = true,
                    Sort = ExternalDossierReportSortOptions.Name
                };
            }
        }

        private static ExternalDossierOverviewReportViewModel ExternalDossierOverviewReportViewModel
        {
            get { return new ExternalDossierOverviewReportViewModel {CompanyName = "test company", Sort = ExternalDossierReportSortOptions.Name }; }
        }

        /// <summary>
        /// Gets the report response.
        /// </summary>
        /// <value>
        /// The report response.
        /// </value>
        private static ExternalDossierReportResponse ReportResponse
        {
            get
            {
                return new ExternalDossierReportResponse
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
        private static List<ExternalDossierReport> DossierReportList
        {
            get
            {
                var dossierReportList = new List<ExternalDossierReport>();
                {
                    var externalReport = new ExternalDossierReport { Id = 101, CompanyName = "Terranova", Owner = "Test owner", DossierName = "External-Company-Sharing-Dossier-2", ApprovalStatus = "ACCEPTED", SharedUserEmail = "contentadmin@li.comx" };
                    dossierReportList.Add(externalReport);
                    externalReport = new ExternalDossierReport { Id = 102, CompanyName = "Gladiators", Owner = "Test owner", DossierName = "Plug-Pending-Note-In-LastPage-Withoutheader", ApprovalStatus = "ACCEPTED", SharedUserEmail = "contentadmin@li.comx" };
                    dossierReportList.Add(externalReport);
                }
                return dossierReportList;
            }
        }

        #endregion
    }
}
