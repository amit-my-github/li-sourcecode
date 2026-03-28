using LI.Core.Common.Constants;
using LI.Web.Controllers.User;
using LI.Web.Core.General;
using LI.Web.Infrastructure.Extensions;
using LI.Web.Test.Common;
using LI.Web.Test.TestConfiguration;
using LI.Web.ViewModel;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Rhino.Mocks;
using System.Collections.Generic;
using System.Globalization;
using System.Web.Mvc;

namespace LI.Web.Test.Controllers.User
{
    /// <summary>
    /// User menu controller test class
    /// </summary>
    [TestClass]
    public class UserMenuControllerTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private UserMenuController _target;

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
            _target = new UserMenuController
            {
                UserSettingService = MockUserSettingServiceProxy,
                AuthenticationService = MockAuthenticationServiceProxy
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

        #region Method

        /// <summary>
        /// Indexes the test.
        /// </summary>
        [TestMethod]
        public void IndexTest()
        {
            // Arrange
            MockUserSettingServiceProxy.Expect(x => x.GetAccessibleSubSites(0)).Return(TestData.SubSiteInformationListTestData).IgnoreArguments();
            SessionManager.CompanyId = 1;
            SessionManager.UserId = 12610;
            SessionManager.IsSsoLogOn = true;
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });

            // Act
            var actual = _target.Index() as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "View result is null");
            var viewModel = actual.Model as UserMenuViewModel;
            Assert.IsNotNull(viewModel, "view model is null");
            Assert.IsNotNull(viewModel.SubSiteInformationList, "Sub Site Information List is null");
            Assert.AreEqual(1, viewModel.SubSiteInformationList.Count, "List does not set properly");
        }

        /// <summary>
        /// Scenario: Test Index method with ROLE_COMPANY_LIBRARY_CATALOG Role. 
        /// Expectation: ShowAdministratorLink should be true.
        /// </summary>
        [TestMethod]
        public void IndexWithLibraryCatalogAdministratorRoleTest()
        {
            // Arrange
            MockUserSettingServiceProxy.Expect(x => x.GetAccessibleSubSites(0)).Return(TestData.SubSiteInformationListTestData).IgnoreArguments();
            SessionManager.UserId = 12610;
            SessionManager.CompanyId = 1;
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LibraryCatalogAdministrator });
            SessionManager.IsAllowAccessToLibraryCatalog = true;

            // Act
            var actual = _target.Index() as ViewResult;

            //Assert

            Assert.IsNotNull(actual, "View result is null");
            var viewModel = actual.Model as UserMenuViewModel;
            Assert.IsNotNull(viewModel, "view model is null");
            Assert.AreEqual(true, viewModel.ShowAdministratorLink);
        }

        /// <summary>
        /// Scenario: Test Index method with ROLE_COMPANY_ADMIN Role. 
        /// Expectation: ShowAdministratorLink should be true.
        /// </summary>
        [TestMethod]
        public void IndexWithCompanyAdministratorRoleTest()
        {
            // Arrange
            MockUserSettingServiceProxy.Expect(x => x.GetAccessibleSubSites(0)).Return(TestData.SubSiteInformationListTestData).IgnoreArguments();
            SessionManager.UserId = 12610;
            SessionManager.CompanyId = 1;
            SessionManager.UserRoles = new List<string>(new[] { UserRole.CompanyAdministrator });

            // Act
            var actual = _target.Index() as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "View result is null");
            var viewModel = actual.Model as UserMenuViewModel;
            Assert.IsNotNull(viewModel, "view model is null");
            Assert.AreEqual(true, viewModel.ShowAdministratorLink);
        }

        /// <summary>
        /// Scenario: Test Index method with ROLE_COMPANY_CONTENT Role. 
        /// Expectation: ShowAdministratorLink should be true.
        /// </summary>
        [TestMethod]
        public void IndexWithInternalContentAdministratorRoleTest()
        {
            // Arrange
            MockUserSettingServiceProxy.Expect(x => x.GetAccessibleSubSites(0)).Return(TestData.SubSiteInformationListTestData).IgnoreArguments();
            SessionManager.UserId = 12610;
            SessionManager.CompanyId = 1;
            SessionManager.UserRoles = new List<string>(new[] { UserRole.InternalContentAdministrator });

            // Act
            var actual = _target.Index() as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "View result is null");
            var viewModel = actual.Model as UserMenuViewModel;
            Assert.IsNotNull(viewModel, "view model is null");
            Assert.AreEqual(true, viewModel.ShowAdministratorLink);
        }

        /// <summary>
        /// Scenario: Test Index method with ROLE_PUBLISHER_SHOP_USER Role. 
        /// Expectation: ShowAdministratorLink should be true.
        /// </summary>
        [TestMethod]
        public void IndexWithPublisherShopAdministratorRoleTest()
        {
            // Arrange
            MockUserSettingServiceProxy.Expect(x => x.GetAccessibleSubSites(0)).Return(TestData.SubSiteInformationListTestData).IgnoreArguments();
            SessionManager.UserId = 12610;
            SessionManager.CompanyId = 1;
            SessionManager.IsPublisherLogOn = true;
            SessionManager.UserRoles = new List<string>(new[] { UserRole.PublisherShopAdministrator });

            // Act
            var actual = _target.Index() as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "View result is null");
            var viewModel = actual.Model as UserMenuViewModel;
            Assert.IsNotNull(viewModel, "view model is null");
            Assert.AreEqual(true, viewModel.ShowAdministratorLink);
        }

        /// <summary>
        /// Scenario: Test Index method with ROLE_ACADEMIC_EBOOKSHOP_ADMIN Role. 
        /// Expectation: ShowAdministratorLink should be true.
        /// </summary>
        [TestMethod]
        public void IndexWithAcademicEBookshopAdministratorRoleTest()
        {
            // Arrange
            MockUserSettingServiceProxy.Expect(x => x.GetAccessibleSubSites(0)).Return(TestData.SubSiteInformationListTestData).IgnoreArguments();
            SessionManager.UserId = 12610;
            SessionManager.CompanyId = 1;
            SessionManager.UserRoles = new List<string>(new[] { UserRole.AcademicEBookshopAdministrator });

            // Act
            var actual = _target.Index() as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "View result is null");
            var viewModel = actual.Model as UserMenuViewModel;
            Assert.IsNotNull(viewModel, "view model is null");
            Assert.AreEqual(true, viewModel.ShowAdministratorLink);
        }

        /// <summary>
        /// Scenario: Logs the off session timeout with redirect URL test.
        /// Expectation: Result should not be null
        /// </summary>
        [TestMethod]
        public void LogOffSessionTimeoutWithRedirectUrlTest()
        {
            //Arrange
            CommonFunction.AuthenticationService = MockAuthenticationServiceProxy;
            MockAuthenticationServiceProxy.Expect(x => x.ForceLogOff(0)).IgnoreArguments();
            SessionManager.UserId = 13759;

            //Arrange
            var actual = _target.LogOff(LogOffType.SessionTimeout, "~/dossiers");

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Logs the off session timeout with null.
        /// Expectation: Result should not be null and return http result of not found
        /// </summary>
        [TestMethod]
        public void LogOffWithNullTest()
        {
            //Arrange
            var actual = _target.LogOff(string.Empty, string.Empty);
            var httpResult = actual as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(httpResult);
            Assert.AreEqual(404, httpResult.StatusCode, "http result are not same");
        }

        /// <summary>
        /// Scenario: Logs the off by clicking log off button.
        /// Expectation: Result should not be null
        /// </summary>
        [TestMethod]
        public void LogOffLogOffActionTest()
        {
            //Arrange
            CommonFunction.AuthenticationService = MockAuthenticationServiceProxy;
            MockAuthenticationServiceProxy.Expect(x => x.ForceLogOff(0)).IgnoreArguments();
            MockAuthenticationServiceProxy.Expect(x => x.ProcessLogOffStuff(null)).Return(TestData.LogOffResponse).IgnoreArguments();
            CookieManager.AddVisitor(TestUserData.UserId.ToString(CultureInfo.InvariantCulture) + "#" + TestUserData.Email);

            //Arrange
            var actual = _target.LogOff(LogOffType.LogOffAction, string.Empty);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Click home button in log off mode.
        /// Expectation: Result should not be null
        /// </summary>
        [TestMethod]
        public void LogOffHomeInLogOffModeTest()
        {
            //Arrange
            CommonFunction.AuthenticationService = MockAuthenticationServiceProxy;
            MockAuthenticationServiceProxy.Expect(x => x.ForceLogOff(0)).IgnoreArguments().Repeat.Never();
            MockAuthenticationServiceProxy.Expect(x => x.ProcessLogOffStuff(null)).Return(TestData.LogOffResponse).IgnoreArguments().Repeat.Never();
            CookieManager.AddVisitor(TestUserData.UserId.ToString(CultureInfo.InvariantCulture) + "#" + TestUserData.Email);

            //Arrange
            var actual = _target.LogOff(LogOffType.HomeInLogOffMode, string.Empty);

            //Assert
            Assert.IsNotNull(actual);
            MockAuthenticationServiceProxy.VerifyAllExpectations();
        }

        /// <summary>
        /// Scenario: Logs the off forcefully test.
        /// Expectation: Result should not be null
        /// </summary>
        [TestMethod]
        public void LogOffForceLogOffTest()
        {
            //Arrange
            CommonFunction.AuthenticationService = MockAuthenticationServiceProxy;
            MockAuthenticationServiceProxy.Expect(x => x.ForceLogOff(0)).IgnoreArguments().Repeat.Never();
            MockAuthenticationServiceProxy.Expect(x => x.ProcessLogOffStuff(null)).Return(TestData.LogOffResponse).IgnoreArguments();
            CookieManager.AddVisitor(TestUserData.UserId.ToString(CultureInfo.InvariantCulture) + "#" + TestUserData.Email);

            //Arrange
            var actual = _target.LogOff(LogOffType.ForceLogOff, string.Empty);

            //Assert
            Assert.IsNotNull(actual);
            MockAuthenticationServiceProxy.VerifyAllExpectations();
        }

        /// <summary>
        /// Scenario: Logs the off in sso test.
        /// Expectation: Result should not be null
        /// </summary>
        [TestMethod]
        public void LogOffInSsoTest()
        {
            //Arrange
            CommonFunction.AuthenticationService = MockAuthenticationServiceProxy;
            MockAuthenticationServiceProxy.Expect(x => x.ForceLogOff(0)).IgnoreArguments();
            MockAuthenticationServiceProxy.Expect(x => x.ProcessLogOffStuff(null)).Return(TestData.LogOffResponse).IgnoreArguments();
            CookieManager.AddVisitor(TestUserData.UserId.ToString(CultureInfo.InvariantCulture) + "#" + TestUserData.Email);
            SessionManager.IsSsoLogOn = true;
            SessionManager.UserId = TestUserData.UserId;

            //Arrange
            var actual = _target.LogOff(LogOffType.LogOffAction, string.Empty);

            //Assert
            Assert.IsNotNull(actual);
            MockAuthenticationServiceProxy.VerifyAllExpectations();
        }

        /// <summary>
        /// Updates the site selection test.
        /// </summary>
        [TestMethod]
        public void UpdateSiteSelectionTest()
        {
            //Arrange
            MockUserSettingServiceProxy.Expect(x => x.GetAccessibleSubSites(0)).Return(TestData.SubSiteInformationListTestData).IgnoreArguments();
            CommonFunction.UserSettingService = MockUserSettingServiceProxy;
            const string currentRequestUrl = "https://localhost/LIWeb/FrontEnd/basicsearch";
            MockUserSettingServiceProxy.Expect(x => x.GetUserSessionDetailAfterSiteSelection(0, 0)).Return(TestData.UserSessionDetailAfterSiteSelectionData()).IgnoreArguments();

            SessionManager.IsSsoLogOn = true;
            SessionManager.UserId = 13759;

            //Act
            var actual = _target.UpdateSiteSelection("LI", currentRequestUrl) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Json result is  null");
        }

        /// <summary>
        /// Updates the site selection with awareness list test.
        /// </summary>
        [TestMethod]
        public void UpdateSiteSelectionWithAlertListTest()
        {
            MockUserSettingServiceProxy.Expect(x => x.GetAccessibleSubSites(0)).Return(TestData.SubSiteInformationListTestData).IgnoreArguments();
            CommonFunction.UserSettingService = MockUserSettingServiceProxy;
            const string currentRequestUrl = "https://localhost/LIWeb/FrontEnd/Awareness?subscribedalertID=1";
            const string expectedUrl = "https://localhost/LIWeb/FrontEnd/Awareness";
            MockUserSettingServiceProxy.Expect(x => x.GetUserSessionDetailAfterSiteSelection(0, 0)).Return(TestData.UserSessionDetailAfterSiteSelectionData()).IgnoreArguments();

            SessionManager.IsSsoLogOn = true;
            SessionManager.UserId = 13759;

            //Arrange
            var actual = _target.UpdateSiteSelection("LI", currentRequestUrl) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Json result is  null");
            Assert.IsNotNull(actual.Data, "Result data should not be null");
            Assert.AreEqual(true, actual.GetObject<bool>("success"));
            Assert.AreEqual(expectedUrl, actual.GetObject<string>("response"));
        }

        /// <summary>
        /// Scenario: Test update site selection with invalid subsite.
        /// Expectation: Result should not null
        /// </summary>
        [TestMethod]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Critical Code Smell", "S2701:Literal boolean values should not be used in assertions", Justification = "<Pending>")]
        public void UpdateSiteSelectionWithInvalidSubSiteTest()
        {
            //Arrange
            MockUserSettingServiceProxy.Expect(x => x.GetAccessibleSubSites(0)).Return(TestData.SubSiteInformationListTestData).IgnoreArguments();
            CommonFunction.UserSettingService = MockUserSettingServiceProxy;
            const string currentRequestUrl = "https://localhost/LIWeb/PersonalHome";
            SessionManager.UserId = 13759;

            //Act
            var actual = _target.UpdateSiteSelection("PI", currentRequestUrl) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Json result is null");
            Assert.IsNotNull(actual.Data, "Result data should not be null");
            Assert.AreEqual(true, actual.GetObject<bool>("success"));
            Assert.AreEqual(currentRequestUrl, actual.GetObject<string>("response"));
            Assert.AreEqual("LI", SessionManager.CurrentSubSite);
        }

        /// <summary>
        /// Scenario: Test update site selection with in valid subsite code.
        /// Expectation: Result should not null
        /// </summary>
        [TestMethod]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Critical Code Smell", "S2701:Literal boolean values should not be used in assertions", Justification = "<Pending>")]
        public void UpdateSiteSelectionWithValidSubSiteTest()
        {
            //Arrange
            MockUserSettingServiceProxy.Expect(x => x.GetAccessibleSubSites(0)).Return(TestData.SubSiteInformationListTestData).IgnoreArguments();
            CommonFunction.UserSettingService = MockUserSettingServiceProxy;
            const string currentRequestUrl = "https://localhost/LIWeb/PersonalHome";
            MockUserSettingServiceProxy.Expect(x => x.GetUserSessionDetailAfterSiteSelection(0, 0)).Return(TestData.UserSessionDetailAfterSiteSelectionData()).IgnoreArguments();
            SessionManager.UserId = 13759;

            //Act
            var actual = _target.UpdateSiteSelection("TI", currentRequestUrl) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Json result is null");
            Assert.IsNotNull(actual.Data, "Result data should not be null");
            Assert.AreEqual(true, actual.GetObject<bool>("success"));
            Assert.AreEqual(currentRequestUrl, actual.GetObject<string>("response"));
            Assert.AreEqual("TI", SessionManager.CurrentSubSite);
        }

        /// <summary>
        /// Scenario: Test index method for digibieb shop administrator.
        /// Expectation: Administrator link should not become visible.
        /// </summary>
        [TestMethod]
        public void IndexWithDigibiebShopAdministratorTest()
        {
            // Arrange
            MockUserSettingServiceProxy.Expect(x => x.GetAccessibleSubSites(0)).Return(TestData.SubSiteInformationListTestData).IgnoreArguments();
            SessionManager.UserId = 12610;
            SessionManager.CompanyId = 1;
            SessionManager.IsSsoLogOn = true;
            SessionManager.UserRoles = new List<string>(new[] { UserRole.DigibiebShopAdministrator });
            SessionManager.IsAllowInternalContent = true;

            // Act
            var actual = _target.Index() as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "View result is null");
            var viewModel = actual.Model as UserMenuViewModel;
            Assert.IsNotNull(viewModel, "view model is null");
            Assert.AreEqual(false, viewModel.ShowAdministratorLink);
        }

        /// <summary>
        ///  Scenario: Test index method for digibieb shop administrator and company admin.
        ///  Expectation: ShowAdministratorLink should be true.
        /// </summary>
        [TestMethod]
        public void IndexWithDigibiebShopAdministratorAndCompanyAdminTest()
        {
            // Arrange
            MockUserSettingServiceProxy.Expect(x => x.GetAccessibleSubSites(0)).Return(TestData.SubSiteInformationListTestData).IgnoreArguments();
            SessionManager.UserId = 12610;
            SessionManager.CompanyId = 1;
            SessionManager.IsSsoLogOn = true;
            SessionManager.UserRoles = new List<string>(new[] { UserRole.DigibiebShopAdministrator, UserRole.CompanyAdministrator });
            SessionManager.IsAllowInternalContent = true;

            // Act
            var actual = _target.Index() as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "View result is null");
            var viewModel = actual.Model as UserMenuViewModel;
            Assert.IsNotNull(viewModel, "view model is null");
            Assert.AreEqual(true, viewModel.ShowAdministratorLink);
        }

        /// <summary>
        /// Scenario: When user log out using the logout button (passes logoff action = "Y").
        /// Expectation: Result should not be null and LI remember me cookie will destroy.
        /// </summary>
        [TestMethod]
        public void LogOffLIRememberMeCookieDestroyTest()
        {
            //Arrange
            CommonFunction.AuthenticationService = MockAuthenticationServiceProxy;
            MockAuthenticationServiceProxy.Expect(x => x.ForceLogOff(0)).IgnoreArguments();
            MockAuthenticationServiceProxy.Expect(x => x.ProcessLogOffStuff(null)).Return(TestData.LogOffResponse).IgnoreArguments();
            CookieManager.AddVisitor(TestUserData.UserId.ToString(CultureInfo.InvariantCulture) + "#" + TestUserData.Email);
            CookieManager.AddLIRememberMe(114754, "liadmin@.li.comx", string.Empty);
            SessionManager.UserId = 114754;

            //Act
            var actual = _target.LogOff(LogOffType.LogOffAction, string.Empty);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(true, string.IsNullOrWhiteSpace(CookieManager.LIRememberMe));
        }

        /// <summary>
        /// Scenario: Test Index method with ROLE_CATALOG_PUBLIC_PAGE_ADMIN Role. 
        /// Expectation: ShowPublicLibraryCatalogLink should be true.
        /// </summary>
        [TestMethod]
        public void IndexWithPublicLibraryCatalogAdministratorRoleTest()
        {
            // Arrange
            MockUserSettingServiceProxy.Expect(x => x.GetAccessibleSubSites(0)).Return(TestData.SubSiteInformationListTestData).IgnoreArguments();
            SessionManager.UserId = 12610;
            SessionManager.CompanyId = 1;
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LibraryCatalogPublicPageAdministrator });
            SessionManager.IsAllowAccessToLibraryCatalog = true;

            // Act
            var actual = _target.Index() as ViewResult;
            Assert.IsNotNull(actual, "View result is null");
            var viewModel = actual.Model as UserMenuViewModel;

            //Assert
            Assert.IsNotNull(viewModel, "view model is null");
            Assert.AreEqual(true, viewModel.ShowPublicLibraryCatalogHomeLink);
        }

        /// <summary>
        /// Scenario: Test Index method with ROLE_SALES_USER Role. 
        /// Expectation: ShowAdministratorLink should be true.
        /// </summary>
        [TestMethod]
        public void IndexWithSalesAdministratorRoleTest()
        {
            // Arrange
            MockUserSettingServiceProxy.Expect(x => x.GetAccessibleSubSites(0)).Return(TestData.SubSiteInformationListTestData).IgnoreArguments();
            SessionManager.UserId = 12610;
            SessionManager.CompanyId = 1;
            SessionManager.UserRoles = new List<string>(new[] { UserRole.SalesAdministrator });
            SessionManager.IsAllowAccessToLibraryCatalog = true;

            // Act
            var actual = _target.Index() as ViewResult;
            Assert.IsNotNull(actual);
            var viewModel = actual.Model as UserMenuViewModel;

            //Assert
            Assert.IsNotNull(viewModel);
            Assert.AreEqual(true, viewModel.ShowAdministratorLink);
        }

        /// <summary>
        /// Scenario: Test Index method with sso administrator role.
        /// Expectation: ShowAdministratorLink should be true.
        /// </summary>
        [TestMethod]
        public void IndexWithSsoAdministratorRoleTest()
        {
            // Arrange
            MockUserSettingServiceProxy.Expect(x => x.GetAccessibleSubSites(0)).Return(TestData.SubSiteInformationListTestData).IgnoreArguments();
            SessionManager.UserId = 12610;
            SessionManager.CompanyId = 1;
            SessionManager.UserRoles = new List<string>(new[] { UserRole.SsoAdministrator });

            // Act
            var actual = _target.Index() as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "View result is null");
            var viewModel = actual.Model as UserMenuViewModel;
            Assert.IsNotNull(viewModel, "view model is null");
            Assert.AreEqual(true, viewModel.ShowAdministratorLink);
        }

        #endregion

    }
}