using LI.Core.Common.Constants;
using LI.Core.Globalization;
using LI.Core.Security.Cryptography;
using LI.Model.BusinessModel.Logging;
using LI.Model.BusinessModel.User;
using LI.Web.Controllers.PublicPage;
using LI.Web.Core.General;
using LI.Web.Core.General.WebConstants;
using LI.Web.Core.Security;
using LI.Web.Model;
using LI.Web.Test.Common;
using LI.Web.Test.TestConfiguration;
using LI.Web.ViewModel;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Newtonsoft.Json;
using Rhino.Mocks;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;

namespace LI.Web.Test.Controllers.PublicPage
{
    /// <summary>
    ///This is a test class for HomeControllerTest and is intended
    ///to contain all HomeControllerTest Unit Tests
    ///</summary>
    [TestClass]
    public class HomeControllerTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The _target
        /// </summary>
        private HomeController _target;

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

            _target = new HomeController
            {
                AuthenticationService = MockAuthenticationServiceProxy,
                UserSettingService = MockUserSettingServiceProxy,
                UserManagementService = MockUserManagementServiceProxy,
                LogManager = MockLoggingManager
            };
            CommonFunction.UserSettingService = MockUserSettingServiceProxy;
            CommonFunction.AuthenticationService = MockAuthenticationServiceProxy;
            CommonFunction.UserManagementService = MockUserManagementServiceProxy;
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

        #region Test methods

        /// <summary>
        /// Index the sso log off session timeout test.
        /// S = When user log off due to session timeout
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Sso"), TestMethod]
        public void IndexIsSsoSessionTimeoutTest()
        {
            //Arrange
            MockAuthenticationServiceProxy.Expect(x => x.SsoAuthenticationByEmailAddress(string.Empty)).Return(TestData.SsoAuthenticationResult).IgnoreArguments();
            CookieManager.AddSso("1");
            CookieManager.AddVisitor(TestUserData.UserId.ToString(CultureInfo.InvariantCulture) + "#" + TestUserData.Email);
            _target.TempData[GeneralTempDataKeyName.IsAppRedirect] = true;

            //Act
            var actual = _target.Index(TestData.HomepageRequestData("S", string.Empty, null, null, null, null)) as ViewResult;

            //Assert
            Assert.IsNull(actual, "View result is not null");
        }

        /// <summary>
        /// Index forces the sso log off login in another pc.
        /// F = When user force log off due login in another PC
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "Pc"), TestMethod]
        public void IndexLogOnInAnotherPcTest()
        {
            //Arrange
            SessionManager.IsSsoLogOn = true;
            SessionManager.UserId = TestUserData.UserId;
            CookieManager.AddSso("1");

            //Act
            //H = When user click Home link in log off mode  
            var actual = _target.Index(TestData.HomepageRequestData("Y", string.Empty, string.Empty, "ignoreAutoSso", "ssoTest", null)) as ViewResult;

            //Assert 
            Assert.IsNotNull(actual, "View result not null");
        }

        /// <summary>
        /// Index forces the sso log off login in another pc with not done.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "Pc"), TestMethod]
        public void IndexLogOnInAnotherPcWithNotDoneTest()
        {
            //Arrange
            SessionManager.UserId = TestUserData.UserId;
            CookieManager.AddSso("1");

            //Act
            var actual = _target.Index(TestData.HomepageRequestData("Y", "1", "1", "ignoreAutoSso", "ssoTest", null)) as ViewResult;

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Indexes the single sign on authorization by email test.
        /// </summary>
        [TestMethod]
        public void IndexSingleSignInAuthorizationByEmailTest()
        {
            //Arrange
            MockAuthenticationServiceProxy.Expect(x => x.SsoAuthenticationByEmailAddress(TestUserData.Email)).Return(TestData.SsoAuthenticationResult).IgnoreArguments();
            CookieManager.AddVisitor("x1fGGm3YXPA=");
            CookieManager.AddSso("1");

            //Act
            var actual = _target.Index(TestData.HomepageRequestData("S", string.Empty, null, null, null, null)) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "View result is null");
        }

        /// <summary>
        /// Indexes the single sign on authorization by email not same subscription type test.
        /// </summary>
        [TestMethod]
        public void IndexSingleSignInAuthorizationByEmailNotSameSubscriptionTypeTest()
        {
            //Arrange
            MockAuthenticationServiceProxy.Expect(x => x.SsoAuthenticationByEmailAddress(TestUserData.Email)).Return(TestData.SsoAuthenticationResultNotSameSubscriptionType).IgnoreArguments();
            CookieManager.AddVisitor("x1fGGm3YXPA=");
            CookieManager.AddSso("1");

            //Act
            var actual = _target.Index(TestData.HomepageRequestData("S", string.Empty, null, null, null, null)) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "View result is null");
            var homeViewModel = actual.Model as HomeViewModel;
            Assert.IsNotNull(homeViewModel);
        }

        /// <summary>
        /// Indexes the single sign on authorization by email not return URL test.
        /// </summary>
        [TestMethod]
        public void IndexSingleSignInAuthorizationByEmailNotReturnUrlTest()
        {
            //Arrange
            MockAuthenticationServiceProxy.Expect(x => x.SsoAuthenticationByEmailAddress(TestUserData.Email)).Return(null).IgnoreArguments();
            CookieManager.AddVisitor("x1fGGm3YXPA=");
            CookieManager.AddSso("1");

            //Act
            var actual = _target.Index(TestData.HomepageRequestData("S", string.Empty, null, null, null, null)) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "View result is null");
            var homeViewModel = actual.Model as HomeViewModel;
            Assert.IsNotNull(homeViewModel);
        }

        /// <summary>
        /// Indexes the single sign on authorization by email with false is sso status live test.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Sso"), TestMethod]
        public void IndexSingleSignInAuthorizationByEmailWithFalseIsSsoStatusLiveTest()
        {
            //Arrange
            MockAuthenticationServiceProxy.Expect(x => x.SsoAuthenticationByEmailAddress(TestUserData.Email)).Return(TestData.SsoAuthenticationResultWithFalseIsSsoStatusLive).IgnoreArguments();
            CookieManager.AddVisitor("x1fGGm3YXPA=");
            CookieManager.AddSso("1");

            //Act
            var actual = _target.Index(TestData.HomepageRequestData("S", string.Empty, null, null, null, null)) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "View result is not null");
        }

        /// <summary>
        /// Indexes the with post unblocked data.
        /// With Startup Page With Index
        /// </summary>
        [TestMethod]
        public void IndexWithPostUnblockedDataWithIndex()
        {
            //Arrange
            var homeViewModel = new HomeViewModel { LogOn = new LogOnViewModel { UserName = TestUserData.Email, Password = "welcome" } };
            MockAuthenticationServiceProxy.Expect(x => x.Authenticate(AuthenticationRequestData)).Return(TestData.UserAuthenticationUnblockedResponse).IgnoreArguments();
            MockUserSettingServiceProxy.Expect(x => x.GetUserSessionDetail(new UserSessionDetailRequest())).Return(TestData.UserSessionDetailData).IgnoreArguments();
            SessionManager.UserEmailAddress = TestUserData.Email;

            //Act
            var actual = _target.Index(homeViewModel) as ViewResult;

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Indexes the type of the with post sso email subscription same.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Sso"), TestMethod]
        public void IndexWithPostSsoEmailSubscriptionSameType()
        {
            //Arrange
            var homeViewModel = new HomeViewModel { LogOn = new LogOnViewModel { UserName = TestUserData.Email, Password = "welcome" } };
            MockAuthenticationServiceProxy.Expect(x => x.Authenticate(AuthenticationRequestData)).Return(TestData.UserAuthenticationSsoEmailSameSubscriptionType).IgnoreArguments();
            MockUserSettingServiceProxy.Expect(x => x.GetUserSessionDetail(new UserSessionDetailRequest())).Return(TestData.UserSessionDetailData).IgnoreArguments();
            SessionManager.UserEmailAddress = TestUserData.Email;

            //Act
            var actual = _target.Index(homeViewModel) as ViewResult;

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Indexes the with user authentication process with response status not unblocked.
        /// </summary>
        [TestMethod]
        public void IndexWithUserAuthenticationProcessWithResponseStatusNotUnblocked()
        {
            //Arrange
            var homeViewModel = new HomeViewModel { LogOn = new LogOnViewModel { UserName = TestUserData.Email, Password = "welcome" } };
            MockAuthenticationServiceProxy.Expect(x => x.Authenticate(AuthenticationRequestData)).Return(TestData.UserAuthenticationProcessWithResponseStatusNotUnblocked).IgnoreArguments();
            MockUserSettingServiceProxy.Expect(x => x.GetUserSessionDetail(new UserSessionDetailRequest())).Return(TestData.UserSessionDetailData).IgnoreArguments();
            SessionManager.UserEmailAddress = TestUserData.Email;

            //Act
            var actual = _target.Index(homeViewModel) as ViewResult;

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Indexes the with post with nothas only access for admin.
        /// </summary>
        [TestMethod]
        public void IndexWithPostWithNoHasOnlyAccessForAdminTest()
        {
            //Arrange
            var homeViewModel = new HomeViewModel { LogOn = new LogOnViewModel { UserName = TestUserData.Email, Password = "welcome" } };
            MockAuthenticationServiceProxy.Expect(x => x.Authenticate(AuthenticationRequestData)).Return(TestData.UserOnlyAccessForAdmin).IgnoreArguments();
            MockUserSettingServiceProxy.Expect(x => x.GetUserSessionDetail(new UserSessionDetailRequest())).Return(TestData.UserSessionDetailData).IgnoreArguments();
            SessionManager.UserEmailAddress = TestUserData.Email;

            //Act
            var actual = _target.Index(homeViewModel) as ViewResult;

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Indexes the with post unblocked data.
        /// With not Startup Page
        /// </summary>
        [TestMethod]
        public void IndexWithPostUnblockedDataNotStartupPageTest()
        {
            //Arrange
            var homeViewModel = new HomeViewModel
            {
                LogOn = new LogOnViewModel { UserName = TestUserData.Email, Password = "welcome" },
            };
            MockAuthenticationServiceProxy.Expect(x => x.Authenticate(AuthenticationRequestData)).Return(TestData.UserAuthenticationUnblockedResponse).IgnoreArguments();
            MockUserSettingServiceProxy.Expect(x => x.GetUserSessionDetail(new UserSessionDetailRequest())).Return(TestData.UserSessionDetailDataWithNotStatUpPage).IgnoreArguments();
            SessionManager.UserEmailAddress = TestUserData.Email;

            //Act
            var actual = _target.Index(homeViewModel) as ViewResult;

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Indexes the with post valid data.
        /// </summary>
        [TestMethod]
        public void IndexWithPostValidDataTest()
        {
            //Arrange
            var homeViewModel = new HomeViewModel
            {
                LogOn = new LogOnViewModel { UserName = TestUserData.Email, Password = "welcome" },
            };
            var expectedConfirmationUrl = string.Concat(WebsiteUrlManager.WebsiteBaseAddress, "ConfirmRegistration");
            var actualConfirmationUrl = string.Empty;
            MockAuthenticationServiceProxy.Expect(x => x.Authenticate(AuthenticationRequestData)).IgnoreArguments().Callback(new Func<AuthenticationRequest, bool>(authenticationRequest =>
            {
                actualConfirmationUrl = authenticationRequest.SelfServiceLink;
                return true;
            })).Return(TestData.UserAuthenticationValidResponse);
            MockUserSettingServiceProxy.Expect(x => x.GetUserSessionDetail(new UserSessionDetailRequest())).Return(TestData.UserSessionDetailData).IgnoreArguments();
            SessionFixationValidator.SetToken(MockHttpContextBase);

            //Act
            var actual = _target.Index(homeViewModel) as ViewResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedConfirmationUrl, actualConfirmationUrl);
        }

        /// <summary>
        /// Indexes the with post with is site selection test.
        /// </summary>
        [TestMethod]
        public void IndexWithPostWithIsSiteSelectionTest()
        {
            //Arrange
            var homeViewModel = new HomeViewModel
            {
                LogOn = new LogOnViewModel { UserName = TestUserData.Email, Password = "welcome" },
            };
            MockAuthenticationServiceProxy.Expect(x => x.Authenticate(AuthenticationRequestData)).Return(TestData.UserAuthenticationValidResponseWithIsSiteSelection).IgnoreArguments();
            MockUserSettingServiceProxy.Expect(x => x.GetUserSessionDetail(new UserSessionDetailRequest())).Return(TestData.UserSessionDetailData).IgnoreArguments();
            SessionFixationValidator.SetToken(MockHttpContextBase);

            //Act
            var actual = _target.Index(homeViewModel) as ViewResult;

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Indexes the with post valid data with first time log on.
        /// </summary>
        [TestMethod]
        public void IndexWithPostValidUnblockedWithFirstTimeLogOnTest()
        {
            //Arrange
            var homeViewModel = new HomeViewModel
            {
                LogOn = new LogOnViewModel { UserName = TestUserData.Email, Password = "welcome" },
            };
            MockAuthenticationServiceProxy.Expect(x => x.Authenticate(AuthenticationRequestData)).Return(TestData.UserAuthenticationValidResponseIsFirstTimeLogOn).IgnoreArguments();
            MockUserSettingServiceProxy.Expect(x => x.GetUserSessionDetail(new UserSessionDetailRequest())).Return(TestData.UserSessionDetailData).IgnoreArguments();

            //Act
            var actual = _target.Index(homeViewModel) as ViewResult;

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Indexes the with post is not valid.
        /// Status : INVALIDUSERNAMEPASSWORD
        /// </summary>
        [TestMethod]
        public void IndexWithPostIsNotValidTest()
        {
            //Arrange
            var homeViewModel = new HomeViewModel
            {
                LogOn = new LogOnViewModel { UserName = TestUserData.Email, Password = "welcome" },
            };
            MockAuthenticationServiceProxy.Expect(x => x.Authenticate(AuthenticationRequestData)).Return(TestData.UserResponseIsNotValidUserName).IgnoreArguments();
            MockUserSettingServiceProxy.Expect(x => x.GetUserSessionDetail(new UserSessionDetailRequest())).Return(TestData.UserSessionDetailData).IgnoreArguments();
            SessionFixationValidator.SetToken(MockHttpContextBase);

            //Act
            var actual = _target.Index(homeViewModel) as ViewResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(_target.ModelState.ContainsKey("ResponseStatusError"));
            Assert.AreEqual("Unknown user or invalid password, check your data and try again", _target.ModelState["ResponseStatusError"].Errors.FirstOrDefault()?.ErrorMessage);
        }

        /// <summary>
        /// Indexes the with post null response test.
        /// </summary>
        [TestMethod]
        public void IndexWithPostNullResponseTest()
        {
            //Arrange
            var homeViewModel = new HomeViewModel
            {
                LogOn = new LogOnViewModel { UserName = TestUserData.Email, Password = "welcome" },
            };
            MockAuthenticationServiceProxy.Expect(x => x.Authenticate(AuthenticationRequestData)).Return(null).IgnoreArguments();
            MockUserSettingServiceProxy.Expect(x => x.GetUserSessionDetail(new UserSessionDetailRequest())).Return(TestData.UserSessionDetailData).IgnoreArguments();
            SessionFixationValidator.SetToken(MockHttpContextBase);

            //Act
            var actual = _target.Index(homeViewModel) as ViewResult;

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Indexes the with post is valid front end access denied.
        /// </summary>
        [TestMethod]
        public void IndexWithPostIsValidFrontEndAccessDeniedTest()
        {
            //Arrange
            var homeViewModel = new HomeViewModel
            {
                LogOn = new LogOnViewModel { UserName = TestUserData.Email, Password = "welcome" },
            };
            MockAuthenticationServiceProxy.Expect(x => x.Authenticate(AuthenticationRequestData)).Return(TestData.UserResponseFrontEndAccessDenied).IgnoreArguments();
            MockUserSettingServiceProxy.Expect(x => x.GetUserSessionDetail(new UserSessionDetailRequest())).Return(TestData.UserSessionDetailData).IgnoreArguments();
            SessionFixationValidator.SetToken(MockHttpContextBase);

            //Act
            var actual = _target.Index(homeViewModel) as ViewResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(_target.ModelState.ContainsKey("HomeFrontEndAccessDenied"), "Key Value is null");
            Assert.IsNotNull(_target.ModelState.ContainsKey("LogOn.Password"), "Key Value is null");
        }

        /// <summary>
        /// Indexes the with post is not valid reactivation mail sent.
        /// </summary>
        [TestMethod]
        public void IndexWithPostIsNotValidReactivationMailSentTest()
        {
            //Arrange
            var homeViewModel = new HomeViewModel
            {
                LogOn = new LogOnViewModel { UserName = TestUserData.Email, Password = "welcome" },
            };
            MockAuthenticationServiceProxy.Expect(x => x.Authenticate(AuthenticationRequestData)).Return(TestData.UserAuthenticationNotValidResponseReactivationMailSent).IgnoreArguments();
            MockUserSettingServiceProxy.Expect(x => x.GetUserSessionDetail(new UserSessionDetailRequest())).Return(TestData.UserSessionDetailData).IgnoreArguments();
            SessionFixationValidator.SetToken(MockHttpContextBase);

            //Act
            var actual = _target.Index(homeViewModel) as ViewResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(_target.ModelState.ContainsKey("HomeReactivationMailSent"), "Key Value is null");
            Assert.IsNotNull(_target.ModelState.ContainsKey("LogOn.Password"), "Key Value is null");
        }

        /// <summary>
        /// Indexes the with post is not valid log on before contract.
        /// </summary>
        [TestMethod]
        public void IndexWithPostIsNotValidLogOnBeforeContractTest()
        {
            //Arrange
            var homeViewModel = new HomeViewModel
            {
                LogOn = new LogOnViewModel { UserName = TestUserData.Email, Password = "welcome" },
            };
            MockAuthenticationServiceProxy.Expect(x => x.Authenticate(AuthenticationRequestData)).Return(TestData.UserAuthenticationLogOnBeforeContract).IgnoreArguments();
            MockUserSettingServiceProxy.Expect(x => x.GetUserSessionDetail(new UserSessionDetailRequest())).Return(TestData.UserSessionDetailData).IgnoreArguments();
            SessionFixationValidator.SetToken(MockHttpContextBase);

            //Act
            var actual = _target.Index(homeViewModel) as ViewResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(_target.ModelState.ContainsKey("HomeLogOnBeforeContract"), "Key Value is null");
            Assert.IsNotNull(_target.ModelState.ContainsKey("LogOn.Password"), "Key Value is null");
        }

        /// <summary>
        /// Indexes the with post is not valid log on after contract.
        /// </summary>
        [TestMethod]
        public void IndexWithPostIsNotValidLogOnAfterContractTest()
        {
            //Arrange
            var homeViewModel = new HomeViewModel
            {
                LogOn = new LogOnViewModel { UserName = TestUserData.Email, Password = "welcome" },
            };
            MockAuthenticationServiceProxy.Expect(x => x.Authenticate(AuthenticationRequestData)).Return(TestData.UserAuthenticationLogOnAfterContract).IgnoreArguments();
            MockUserSettingServiceProxy.Expect(x => x.GetUserSessionDetail(new UserSessionDetailRequest())).Return(TestData.UserSessionDetailData).IgnoreArguments();
            SessionFixationValidator.SetToken(MockHttpContextBase);

            //Act
            var actual = _target.Index(homeViewModel) as ViewResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(_target.ModelState.ContainsKey("HomeLogOnAfterContract"), "Key Value is null");
            Assert.IsNotNull(_target.ModelState.ContainsKey("LogOn.Password"), "Key Value is null");
        }

        /// <summary>
        /// Indexes the with post is not valid log on before emp contract.
        /// </summary>
        [TestMethod]
        public void IndexWithPostIsNotValidLogOnBeforeEmployeeContractTest()
        {
            //Arrange
            var homeViewModel = new HomeViewModel
            {
                LogOn = new LogOnViewModel { UserName = TestUserData.Email, Password = "welcome" },
            };
            MockAuthenticationServiceProxy.Expect(x => x.Authenticate(AuthenticationRequestData)).Return(TestData.UserAuthenticationLogOnBeforeEmployeeContract).IgnoreArguments();
            MockUserSettingServiceProxy.Expect(x => x.GetUserSessionDetail(new UserSessionDetailRequest())).Return(TestData.UserSessionDetailData).IgnoreArguments();
            SessionFixationValidator.SetToken(MockHttpContextBase);

            //Act
            var actual = _target.Index(homeViewModel) as ViewResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(_target.ModelState.ContainsKey("HomeLogOnBeforeEmployeeContract"), "Key Value is null");
            Assert.IsNotNull(_target.ModelState.ContainsKey("LogOn.Password"), "Key Value is null");
        }

        /// <summary>
        /// Indexes the with post is not valid log on after emp contract.
        /// </summary>
        [TestMethod]
        public void IndexWithPostIsNotValidLogOnAfterEmployeeContractTest()
        {
            //Arrange
            var homeViewModel = new HomeViewModel
            {
                LogOn = new LogOnViewModel { UserName = TestUserData.Email, Password = "welcome" },
            };
            MockAuthenticationServiceProxy.Expect(x => x.Authenticate(AuthenticationRequestData)).Return(TestData.UserAuthenticationLogOAfterEmployeeContract).IgnoreArguments();
            MockUserSettingServiceProxy.Expect(x => x.GetUserSessionDetail(new UserSessionDetailRequest())).Return(TestData.UserSessionDetailData).IgnoreArguments();
            SessionFixationValidator.SetToken(MockHttpContextBase);

            //Act
            var actual = _target.Index(homeViewModel) as ViewResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(_target.ModelState.ContainsKey("HomeLogOnAfterEmployeeContract"), "Key Value is null");
            Assert.IsNotNull(_target.ModelState.ContainsKey("LogOn.Password"), "Key Value is null");
        }

        /// <summary>
        /// Indexes the with post is not valid new password send.
        /// </summary>
        [TestMethod]
        public void IndexWithPostIsNotValidNewPasswordSendTest()
        {
            //Arrange
            var homeViewModel = new HomeViewModel
            {
                LogOn = new LogOnViewModel { UserName = TestUserData.Email, Password = "welcome" },
            };
            MockAuthenticationServiceProxy.Expect(x => x.Authenticate(AuthenticationRequestData)).Return(TestData.UserAuthenticationNotValidResponseNewPasswordSend).IgnoreArguments();
            MockUserSettingServiceProxy.Expect(x => x.GetUserSessionDetail(new UserSessionDetailRequest())).Return(TestData.UserSessionDetailData).IgnoreArguments();
            SessionFixationValidator.SetToken(MockHttpContextBase);

            //Act
            var actual = _target.Index(homeViewModel) as ViewResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(_target.ModelState.ContainsKey("HomeNewPasswordSent"), "Key Value is null");
        }

        /// <summary>
        /// Indexes the with post is not valid account block.
        /// </summary>
        [TestMethod]
        public void IndexWithPostIsNotValidAccountBlockTest()
        {
            //Arrange
            var homeViewModel = new HomeViewModel
            {
                LogOn = new LogOnViewModel { UserName = TestUserData.Email, Password = "welcome" },
            };
            MockAuthenticationServiceProxy.Expect(x => x.Authenticate(AuthenticationRequestData)).Return(TestData.UserAuthenticationNewAccountBlock).IgnoreArguments();
            MockUserSettingServiceProxy.Expect(x => x.GetUserSessionDetail(new UserSessionDetailRequest())).Return(TestData.UserSessionDetailData).IgnoreArguments();
            SessionFixationValidator.SetToken(MockHttpContextBase);

            //Act
            var actual = _target.Index(homeViewModel) as ViewResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(_target.ModelState.ContainsKey("HomeAccountBlocked"), "Key Value is null");
        }

        /// <summary>
        /// Indexes the with post is not valid account user not confirm.
        /// </summary>
        [TestMethod]
        public void IndexWithPostIsNotValidAccountUserNotConfirmTest()
        {
            //Arrange
            var homeViewModel = new HomeViewModel
            {
                LogOn = new LogOnViewModel { UserName = TestUserData.Email, Password = "welcome" },
            };
            MockAuthenticationServiceProxy.Expect(x => x.Authenticate(AuthenticationRequestData)).Return(TestData.UserAuthenticationUserNotConform).IgnoreArguments();
            MockUserSettingServiceProxy.Expect(x => x.GetUserSessionDetail(new UserSessionDetailRequest())).Return(TestData.UserSessionDetailData).IgnoreArguments();
            SessionFixationValidator.SetToken(MockHttpContextBase);

            //Act
            var actual = _target.Index(homeViewModel) as ViewResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(_target.ModelState.ContainsKey("HomeUserNotConfirmed"), "Key Value is null");
        }

        /// <summary>
        /// Indexes the with post is not valid account user sso account block.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Sso"), TestMethod]
        public void IndexWithPostIsNotValidAccountUserSsoAccountBlock()
        {
            //Arrange
            var homeViewModel = new HomeViewModel
            {
                LogOn = new LogOnViewModel { UserName = TestUserData.Email, Password = "welcome" },
            };
            MockAuthenticationServiceProxy.Expect(x => x.Authenticate(AuthenticationRequestData)).Return(TestData.UserAuthenticationUserSsoAccountBlock).IgnoreArguments();
            MockUserSettingServiceProxy.Expect(x => x.GetUserSessionDetail(new UserSessionDetailRequest())).Return(TestData.UserSessionDetailData).IgnoreArguments();
            SessionFixationValidator.SetToken(MockHttpContextBase);

            //Act
            var actual = _target.Index(homeViewModel) as ViewResult;

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Indexes the with post is not valid account user sso email in valid test.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "InValid"), System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Sso"), TestMethod]
        public void IndexWithPostIsNotValidAccountUserSsoEmailInValidTest()
        {
            //Arrange
            var homeViewModel = new HomeViewModel
            {
                LogOn = new LogOnViewModel { UserName = TestUserData.Email, Password = "welcome" },
            };
            MockAuthenticationServiceProxy.Expect(x => x.Authenticate(AuthenticationRequestData)).Return(TestData.UserAuthenticationUserSsoInValidEmail).IgnoreArguments();
            MockUserSettingServiceProxy.Expect(x => x.GetUserSessionDetail(new UserSessionDetailRequest())).Return(TestData.UserSessionDetailData).IgnoreArguments();
            SessionFixationValidator.SetToken(MockHttpContextBase);

            //Act
            var actual = _target.Index(homeViewModel) as ViewResult;

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Indexes the with post is not valid account user sso automatic account create not allow.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Sso"), TestMethod]
        public void IndexWithPostIsNotValidAccountUserSsoAutoAccountCreateNotAllowToUser()
        {
            //Arrange
            var homeViewModel = new HomeViewModel
            {
                LogOn = new LogOnViewModel { UserName = TestUserData.Email, Password = "welcome" },
            };
            MockAuthenticationServiceProxy.Expect(x => x.Authenticate(AuthenticationRequestData)).Return(TestData.UserAuthenticationUserSsoAutoAccountCreateNotAllow).IgnoreArguments();
            MockUserSettingServiceProxy.Expect(x => x.GetUserSessionDetail(new UserSessionDetailRequest())).Return(TestData.UserSessionDetailData).IgnoreArguments();
            SessionFixationValidator.SetToken(MockHttpContextBase);

            //Act
            var actual = _target.Index(homeViewModel) as ViewResult;

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Indexes the with post is not valid s account user sso maximum user test.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Sso"), TestMethod]
        public void IndexWithPostIsNotValidSAccountUserSsoMaxUserTest()
        {
            //Arrange
            var homeViewModel = new HomeViewModel
            {
                LogOn = new LogOnViewModel { UserName = TestUserData.Email, Password = "welcome" },
            };
            MockAuthenticationServiceProxy.Expect(x => x.Authenticate(AuthenticationRequestData)).Return(TestData.UserAuthenticationUserSsoMaxUserData).IgnoreArguments();
            MockUserSettingServiceProxy.Expect(x => x.GetUserSessionDetail(new UserSessionDetailRequest())).Return(TestData.UserSessionDetailData).IgnoreArguments();
            SessionFixationValidator.SetToken(MockHttpContextBase);

            //Act
            var actual = _target.Index(homeViewModel) as ViewResult;

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Indexes the with post is not valid account automatic creation not allow.
        /// </summary>
        [TestMethod]
        public void IndexWithPostIsNotValidAccountAutoCreationNotAllow()
        {
            //Arrange
            var homeViewModel = new HomeViewModel
            {
                LogOn = new LogOnViewModel { UserName = TestUserData.Email, Password = "welcome" },
            };
            MockAuthenticationServiceProxy.Expect(x => x.Authenticate(AuthenticationRequestData)).Return(TestData.UserAuthenticationUserSsoAutoCreationAccountNotAllow).IgnoreArguments();
            MockUserSettingServiceProxy.Expect(x => x.GetUserSessionDetail(new UserSessionDetailRequest())).Return(TestData.UserSessionDetailData).IgnoreArguments();
            SessionFixationValidator.SetToken(MockHttpContextBase);

            //Act
            var actual = _target.Index(homeViewModel) as ViewResult;

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Indexes the with post is not valid sso user contract date fail.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Sso"), TestMethod]
        public void IndexWithPostIsNotValidSsoUserContractDateFail()
        {
            //Arrange
            var homeViewModel = new HomeViewModel
            {
                LogOn = new LogOnViewModel { UserName = TestUserData.Email, Password = "welcome" },
            };
            MockAuthenticationServiceProxy.Expect(x => x.Authenticate(AuthenticationRequestData)).Return(TestData.UserAuthenticationUserSsoContractDateFail).IgnoreArguments();
            MockUserSettingServiceProxy.Expect(x => x.GetUserSessionDetail(new UserSessionDetailRequest())).Return(TestData.UserSessionDetailData).IgnoreArguments();
            SessionFixationValidator.SetToken(MockHttpContextBase);

            //Act
            var actual = _target.Index(homeViewModel) as ViewResult;

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Indexes the with post is not valid sso user already exit.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Sso"), TestMethod]
        public void IndexWithPostIsNotValidSsoUserAlreadyExit()
        {
            //Arrange
            var homeViewModel = new HomeViewModel
            {
                LogOn = new LogOnViewModel { UserName = TestUserData.Email, Password = "welcome" },
            };
            MockAuthenticationServiceProxy.Expect(x => x.Authenticate(AuthenticationRequestData)).Return(TestData.UserAuthenticationUserSsoUserExit).IgnoreArguments();
            MockUserSettingServiceProxy.Expect(x => x.GetUserSessionDetail(new UserSessionDetailRequest())).Return(TestData.UserSessionDetailData).IgnoreArguments();
            SessionFixationValidator.SetToken(MockHttpContextBase);

            //Act
            var actual = _target.Index(homeViewModel) as ViewResult;

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Indexes the with post is not any response status.
        /// </summary>
        [TestMethod]
        public void IndexWithPostIsNotAnyResponseStatus()
        {
            //Arrange
            var homeViewModel = new HomeViewModel
            {
                LogOn = new LogOnViewModel { UserName = TestUserData.Email, Password = "welcome" },
            };
            MockAuthenticationServiceProxy.Expect(x => x.Authenticate(AuthenticationRequestData)).Return(TestData.UserAuthenticationUserNoAnyResponse).IgnoreArguments();
            MockUserSettingServiceProxy.Expect(x => x.GetUserSessionDetail(new UserSessionDetailRequest())).Return(TestData.UserSessionDetailData).IgnoreArguments();
            SessionFixationValidator.SetToken(MockHttpContextBase);

            //Act
            var actual = _target.Index(homeViewModel) as ViewResult;

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Index forces the sso log off cookies data not found.
        /// </summary>
        [TestMethod]
        public void IndexCookiesDataNotFoundTest()
        {
            //Arrange
            MockAuthenticationServiceProxy.Expect(x => x.AuthenticateAutoLogOn(TestData.AutoLogOnAuthenticationRequest)).Return(TestData.SsoAuthenticationResponseStatusRedirect).IgnoreArguments();
            MockAuthenticationServiceProxy.Expect(x => x.ProcessAutoLogOn(TestData.AutoLogOnRequestData)).Return(TestData.UserAuthenticationValidResponse).IgnoreArguments();
            MockUserSettingServiceProxy.Expect(x => x.GetUserSessionDetail(new UserSessionDetailRequest())).Return(TestData.UserSessionDetailData).IgnoreArguments();
            CookieManager.AddUserLogOff("Y", DateTime.Now.AddDays(1));

            //Act
            var actual = _target.Index(TestData.HomepageRequestData("S", string.Empty, null, null, null, null)) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "View result is null");
        }

        /// <summary>
        /// Indexes the process log off with ignore sso with true test.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Sso"), TestMethod]
        public void IndexProcessLogOffWithIgnoreSsoWithTrueTest()
        {
            //Arrange
            MockAuthenticationServiceProxy.Expect(x => x.AuthenticateAutoLogOn(TestData.AutoLogOnAuthenticationRequest)).Return(TestData.SsoAuthenticationResponseStatusRedirect).IgnoreArguments();
            MockAuthenticationServiceProxy.Expect(x => x.ProcessAutoLogOn(TestData.AutoLogOnRequestData)).Return(TestData.UserAuthenticationValidResponse).IgnoreArguments();
            MockUserSettingServiceProxy.Expect(x => x.GetUserSessionDetail(new UserSessionDetailRequest())).Return(TestData.UserSessionDetailData).IgnoreArguments();
            CookieManager.AddUserLogOff("Y", DateTime.Now.AddDays(1));

            //Act
            var actual = _target.Index(TestData.HomepageRequestData("S", string.Empty, string.Empty, "1", "1", null)) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "View result is null");
        }

        /// <summary>
        /// Indexes the automatic log on process with is sso true and temporary data not null test.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Sso"), TestMethod]
        public void IndexAutoLogOnProcessWithIsSsoTrueAndTempDataNotNullTest()
        {
            //Arrange
            MockAuthenticationServiceProxy.Expect(x => x.AuthenticateAutoLogOn(TestData.AutoLogOnAuthenticationRequest)).Return(TestData.SsoAuthenticationResponseStatusRedirect).IgnoreArguments();
            MockAuthenticationServiceProxy.Expect(x => x.ProcessAutoLogOn(TestData.AutoLogOnRequestData)).Return(TestData.UserAuthenticationValidResponse).IgnoreArguments();
            MockUserSettingServiceProxy.Expect(x => x.GetUserSessionDetail(new UserSessionDetailRequest())).Return(TestData.UserSessionDetailData).IgnoreArguments();
            var tempDataValue = new Tuple<string, string, int?>("UserProfile1", "UserProfile2", 10);
            _target.TempData.Add(GeneralTempDataKeyName.UserProfile, tempDataValue);
            CookieManager.AddUserLogOff("Y", DateTime.Now.AddDays(1));

            //Act
            var actual = _target.Index(TestData.HomepageRequestData("S", string.Empty, "1", "1", "1", null)) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "View result is null");
            Assert.IsNotNull(actual.TempData[GeneralTempDataKeyName.UserProfile], "UserProfile is null");
        }

        /// <summary>
        /// Indexes the automatic log on process with is sso route data value but responce is null.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Sso"), TestMethod]
        public void IndexAutoLogOnProcessWithIsSsoRouteDataValueButResponseIsNull()
        {
            //Arrange
            MockAuthenticationServiceProxy.Expect(x => x.AuthenticateAutoLogOn(TestData.AutoLogOnAuthenticationRequest)).Return(TestData.SsoAuthenticationResponseStatusRedirect).IgnoreArguments();
            MockAuthenticationServiceProxy.Expect(x => x.SsoAuthentication(TestData.SsoAuthenticationRequest)).Return(TestData.SsoAuthenticationResponseIsValidTrue).IgnoreArguments();
            MockUserSettingServiceProxy.Expect(x => x.GetUserSessionDetail(new UserSessionDetailRequest())).Return(TestData.UserSessionDetailData).IgnoreArguments();
            MockLoggingManager.Expect(x => x.LogErrorMessage(string.Empty, MockHttpContextBase)).IgnoreArguments();
            _target.RouteData.Values["site"] = "PI";
            var tempDataValue = new Tuple<string, string, int?>("UserProfile1", "UserProfile2", 10);
            _target.TempData.Add(GeneralTempDataKeyName.UserProfile, tempDataValue);
            CookieManager.AddUserLogOff("Y", DateTime.Now.AddDays(1));

            //Act
            var actual = _target.Index(TestData.HomepageRequestData("S", string.Empty, "1", "1", "1", null));

            //Assert
            Assert.IsNotNull(actual, "View result is null");
        }

        /// <summary>
        /// Indexes the automatic log on process withs is not valid.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Withs"), TestMethod]
        public void IndexAutoLogOnProcessWithsIsNotValid()
        {
            //Arrange
            MockAuthenticationServiceProxy.Expect(x => x.AuthenticateAutoLogOn(TestData.AutoLogOnAuthenticationRequest)).Return(TestData.SsoAuthenticationResponseStatusRedirect).IgnoreArguments();
            MockAuthenticationServiceProxy.Expect(x => x.SsoAuthentication(TestData.SsoAuthenticationRequest)).Return(TestData.SsoAuthenticationResponseIsValidTrue).IgnoreArguments();
            MockAuthenticationServiceProxy.Expect(x => x.ProcessAutoLogOn(TestData.AutoLogOnRequestData)).Return(TestData.UserAuthenticationAutoLogOnProcessNotValid).IgnoreArguments();
            MockUserSettingServiceProxy.Expect(x => x.GetUserSessionDetail(new UserSessionDetailRequest())).Return(TestData.UserSessionDetailData).IgnoreArguments();
            MockLoggingManager.Expect(x => x.LogErrorMessage(string.Empty, MockHttpContextBase)).IgnoreArguments();
            _target.RouteData.Values["site"] = "PI";
            var tempDataValue = new Tuple<string, string, int?>("UserProfile1", "UserProfile2", 10);
            _target.TempData.Add(GeneralTempDataKeyName.UserProfile, tempDataValue);
            CookieManager.AddUserLogOff("Y", DateTime.Now.AddDays(1));

            //Act
            var actual = _target.Index(TestData.HomepageRequestData("S", string.Empty, "1", "1", "1", null));

            //Assert
            Assert.IsNotNull(actual, "View result is null");
        }

        /// <summary>
        /// Indexes the start sso request home log off f test.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Sso"), TestMethod]
        public void IndexStartSsoRequestHomeLogOffFTest()
        {
            //Arrange
            MockAuthenticationServiceProxy.Expect(x => x.AuthenticateAutoLogOn(TestData.AutoLogOnAuthenticationRequest)).Return(TestData.SsoAuthenticationResponseStatusRedirect).IgnoreArguments();
            MockAuthenticationServiceProxy.Expect(x => x.SsoAuthentication(TestData.SsoAuthenticationRequest)).Return(TestData.SsoAuthenticationResponseIsValidTrue).IgnoreArguments();
            MockAuthenticationServiceProxy.Expect(x => x.SsoAuthenticationByIpAddresses(new List<string>())).Return(TestData.SsoAuthenticationResult).IgnoreArguments();
            MockAuthenticationServiceProxy.Expect(x => x.ProcessAutoLogOn(TestData.AutoLogOnRequestData)).Return(TestData.UserAuthenticationAutoLogOnProcessNotValid).IgnoreArguments();
            MockUserSettingServiceProxy.Expect(x => x.GetUserSessionDetail(new UserSessionDetailRequest())).Return(TestData.UserSessionDetailData).IgnoreArguments();
            _target.RouteData.Values["site"] = "PI";
            var tempDataValue = new Tuple<string, string, int?>("UserProfile1", "UserProfile2", 10);
            _target.TempData.Add(GeneralTempDataKeyName.UserProfile, tempDataValue);
            CookieManager.AddUserLogOff("Y", DateTime.Now.AddDays(1));

            //Act
            var actual = _target.Index(TestData.HomepageRequestData("S", string.Empty, string.Empty, string.Empty, string.Empty, null)) as ViewResult;

            //Assert
            Assert.IsNull(actual, "View result is null");
        }

        /// <summary>
        /// Indexes the automatic log on process with is sso route data value with site selection.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Sso"), TestMethod]
        public void IndexAutoLogOnProcessWithIsSsoRouteDataValueWithSiteSelection()
        {
            //Arrange
            MockAuthenticationServiceProxy.Expect(x => x.AuthenticateAutoLogOn(TestData.AutoLogOnAuthenticationRequest)).Return(TestData.SsoAuthenticationResponseStatusRedirect).IgnoreArguments();
            MockAuthenticationServiceProxy.Expect(x => x.SsoAuthentication(TestData.SsoAuthenticationRequest)).Return(TestData.SsoAuthenticationResponseIsValidTrue).IgnoreArguments();
            MockAuthenticationServiceProxy.Expect(x => x.ProcessAutoLogOn(TestData.AutoLogOnRequestData)).Return(TestData.UserAuthenticationValidResponse).IgnoreArguments();
            MockUserSettingServiceProxy.Expect(x => x.GetUserSessionDetail(new UserSessionDetailRequest())).Return(TestData.UserSessionDetailData).IgnoreArguments();
            MockLoggingManager.Expect(x => x.LogErrorMessage(string.Empty, MockHttpContextBase)).IgnoreArguments();
            _target.RouteData.Values["site"] = "PI";
            var tempDataValue = new Tuple<string, string, int?>("UserProfile1", "UserProfile2", 10);
            _target.TempData.Add(GeneralTempDataKeyName.UserProfile, tempDataValue);
            CookieManager.AddUserLogOff("Y", DateTime.Now.AddDays(1));

            //Act
            var actual = _target.Index(TestData.HomepageRequestData("S", string.Empty, "1", "1", "1", null));

            //Assert
            Assert.IsNotNull(actual, "View result is null");

        }

        /// <summary>
        /// Indexes the automatic log on process with is sso route data value responce not valid responce.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Sso"), TestMethod]
        public void IndexAutoLogOnProcessWithIsSsoRouteDataValueResponseNotValidResponse()
        {
            //Arrange
            MockAuthenticationServiceProxy.Expect(x => x.AuthenticateAutoLogOn(TestData.AutoLogOnAuthenticationRequest)).Return(TestData.SsoAuthenticationResponseStatusRedirect).IgnoreArguments();
            MockAuthenticationServiceProxy.Expect(x => x.SsoAuthentication(TestData.SsoAuthenticationRequest)).Return(TestData.SsoAuthenticationResponseIsNotValidMandatoryFieldMissing).IgnoreArguments();
            MockAuthenticationServiceProxy.Expect(x => x.ProcessAutoLogOn(TestData.AutoLogOnRequestData)).Return(TestData.UserAuthenticationIsNotValid).IgnoreArguments();
            MockUserSettingServiceProxy.Expect(x => x.GetUserSessionDetail(new UserSessionDetailRequest())).Return(TestData.UserSessionDetailData).IgnoreArguments();
            _target.RouteData.Values["site"] = "PI";
            var tempDataValue = new Tuple<string, string, int?>("UserProfile1", "UserProfile2", 10);
            _target.TempData.Add(GeneralTempDataKeyName.UserProfile, tempDataValue);
            CookieManager.AddUserLogOff("Y", DateTime.Now.AddDays(1));

            //Act
            var actual = _target.Index(TestData.HomepageRequestData("S", string.Empty, "1", "1", "1", null)) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "View result is null");
            Assert.IsNotNull(actual.TempData[GeneralTempDataKeyName.UserProfile], "UserProfile Value is null");
            Assert.IsNotNull(_target.ModelState.Keys, "Model state is null");
        }

        /// <summary>
        /// Indexes the automatic log on process is sso with route data value with redirect status.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Sso"), TestMethod]
        public void IndexAutoLogOnProcessIsSsoWithRouteDataValueWithRedirectStatus()
        {
            //Arrange
            MockAuthenticationServiceProxy.Expect(x => x.AuthenticateAutoLogOn(TestData.AutoLogOnAuthenticationRequest)).Return(TestData.SsoAuthenticationResponseStatusRedirect).IgnoreArguments();
            MockAuthenticationServiceProxy.Expect(x => x.SsoAuthentication(TestData.SsoAuthenticationRequest)).Return(TestData.SsoAuthenticationResponseStatusRedirect).IgnoreArguments();
            MockAuthenticationServiceProxy.Expect(x => x.ProcessAutoLogOn(TestData.AutoLogOnRequestData)).Return(TestData.UserAuthenticationValidResponse).IgnoreArguments();
            MockUserSettingServiceProxy.Expect(x => x.GetUserSessionDetail(new UserSessionDetailRequest())).Return(TestData.UserSessionDetailData).IgnoreArguments();
            _target.RouteData.Values["site"] = "PI";
            var tempDataValue = new Tuple<string, string, int?>("UserProfile1", "UserProfile2", 10);
            _target.TempData.Add(GeneralTempDataKeyName.UserProfile, tempDataValue);
            CookieManager.AddUserLogOff("Y", DateTime.Now.AddDays(1));

            //Act
            var actual = _target.Index(TestData.HomepageRequestData("S", string.Empty, "1", "1", "1", null)) as ViewResult;

            //Assert
            Assert.IsNull(actual, "View result is null");
        }

        /// <summary>
        /// Indexes the automatic log on process with is sso with null respnce status.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Sso"), TestMethod]
        public void IndexAutoLogOnProcessWithIsSsoWithNullResponseStatus()
        {
            //Arrange
            MockAuthenticationServiceProxy.Expect(x => x.AuthenticateAutoLogOn(TestData.AutoLogOnAuthenticationRequest)).Return(TestData.SsoAuthenticationResponseStatusRedirect).IgnoreArguments();
            MockAuthenticationServiceProxy.Expect(x => x.ProcessAutoLogOn(TestData.AutoLogOnRequestData)).Return(TestData.UserAuthenticationValidResponse).IgnoreArguments();
            MockUserSettingServiceProxy.Expect(x => x.GetUserSessionDetail(new UserSessionDetailRequest())).Return(TestData.UserSessionDetailData).IgnoreArguments();
            _target.RouteData.Values["site"] = "PI";
            var tempDataValue = new Tuple<string, string, int?>("UserProfile1", "UserProfile2", 10);
            _target.TempData.Add(GeneralTempDataKeyName.UserProfile, tempDataValue);
            CookieManager.AddUserLogOff("Y", DateTime.Now.AddDays(1));

            //Act
            var actual = _target.Index(TestData.HomepageRequestData("S", string.Empty, "1", "1", "1", null)) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "View result is null");
        }

        /// <summary>
        /// Indexes the automatic log on process is sso with not valid responce unknow company.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Unknow"), System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Sso"), TestMethod]
        public void IndexAutoLogOnProcessIsSsoWithNotValidResponseUnknowCompany()
        {
            //Arrange
            MockAuthenticationServiceProxy.Expect(x => x.AuthenticateAutoLogOn(TestData.AutoLogOnAuthenticationRequest)).Return(TestData.SsoAuthenticationResponseStatusRedirect).IgnoreArguments();
            MockAuthenticationServiceProxy.Expect(x => x.SsoAuthentication(TestData.SsoAuthenticationRequest)).Return(TestData.SsoAuthenticationResponseIsNotValidUnknownCompany).IgnoreArguments();
            MockAuthenticationServiceProxy.Expect(x => x.ProcessAutoLogOn(TestData.AutoLogOnRequestData)).Return(TestData.UserAuthenticationValidResponse).IgnoreArguments();
            MockUserSettingServiceProxy.Expect(x => x.GetUserSessionDetail(new UserSessionDetailRequest())).Return(TestData.UserSessionDetailData).IgnoreArguments();
            MockLoggingManager.Expect(x => x.LogErrorMessage(string.Empty, MockHttpContextBase)).IgnoreArguments();
            _target.RouteData.Values["site"] = "PI";
            var tempDataValue = new Tuple<string, string, int?>("UserProfile1", "UserProfile2", 10);
            _target.TempData.Add(GeneralTempDataKeyName.UserProfile, tempDataValue);
            CookieManager.AddUserLogOff("Y", DateTime.Now.AddDays(1));

            //Act
            var actual = _target.Index(TestData.HomepageRequestData("S", string.Empty, "1", "1", "1", null)) as ViewResult;

            //Assert
            Assert.IsNull(actual, "View result is null");
        }

        /// <summary>
        /// Indexes the automatic log on process is sso with not valid responce mandatory field missing test.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Sso"), TestMethod]
        public void IndexAutoLogOnProcessIsSsoWithNotValidResponseMandatoryFieldMissingTest()
        {
            //Arrange
            MockAuthenticationServiceProxy.Expect(x => x.AuthenticateAutoLogOn(TestData.AutoLogOnAuthenticationRequest)).Return(TestData.SsoAuthenticationResponseStatusRedirect).IgnoreArguments();
            MockAuthenticationServiceProxy.Expect(x => x.SsoAuthentication(TestData.SsoAuthenticationRequest)).Return(TestData.SsoAuthenticationResponseIsNotValidMandatoryFieldMissing).IgnoreArguments();
            MockAuthenticationServiceProxy.Expect(x => x.ProcessAutoLogOn(TestData.AutoLogOnRequestData)).Return(TestData.UserAuthenticationValidResponse).IgnoreArguments();
            MockUserSettingServiceProxy.Expect(x => x.GetUserSessionDetail(new UserSessionDetailRequest())).Return(TestData.UserSessionDetailData).IgnoreArguments();
            _target.RouteData.Values["site"] = "PI";
            var tempDataValue = new Tuple<string, string, int?>("UserProfile1", "UserProfile2", 10);
            _target.TempData.Add(GeneralTempDataKeyName.UserProfile, tempDataValue);
            CookieManager.AddUserLogOff("Y", DateTime.Now.AddDays(1));

            //Act
            var actual = _target.Index(TestData.HomepageRequestData("S", string.Empty, "1", "1", "1", null)) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "View result is null");
        }

        /// <summary>
        /// Indexes the process log off with ignore sso with false test.
        /// </summary>
        [TestMethod]
        public void IndexProcessLogOffWithIgnoreSsoWithFalseTest()
        {
            //Arrange
            MockAuthenticationServiceProxy.Expect(x => x.AuthenticateAutoLogOn(TestData.AutoLogOnAuthenticationRequest)).Return(TestData.SsoAuthenticationResponseStatusRedirect).IgnoreArguments();
            MockAuthenticationServiceProxy.Expect(x => x.SsoAuthenticationByIpAddresses(new List<string>())).Return(TestData.SsoAuthenticationResult).IgnoreArguments();
            MockAuthenticationServiceProxy.Expect(x => x.SsoAuthenticationByEmailAddress(string.Empty)).Return(TestData.SsoAuthenticationResult).IgnoreArguments();
            MockAuthenticationServiceProxy.Expect(x => x.ProcessAutoLogOn(TestData.AutoLogOnRequestData)).Return(TestData.UserAuthenticationValidResponse).IgnoreArguments();
            MockUserSettingServiceProxy.Expect(x => x.GetUserSessionDetail(new UserSessionDetailRequest())).Return(TestData.UserSessionDetailData).IgnoreArguments();
            CookieManager.AddUserLogOff("Y", DateTime.Now.AddDays(1));

            //Act
            var actual = _target.Index(TestData.HomepageRequestData("S", string.Empty, string.Empty, "0", "1", null)) as ViewResult;

            //Assert
            Assert.IsNull(actual, "View result is null");
        }

        /// <summary>
        /// Indexforces the sso log off cookies data is true is exit from process.
        /// </summary>
        [TestMethod]
        public void IndexCookiesDataIsTrueIsExitFromProcessTest()
        {
            //Arrange
            MockAuthenticationServiceProxy.Expect(x => x.AuthenticateAutoLogOn(TestData.AutoLogOnAuthenticationRequest)).Return(TestData.SsoAuthenticationResponse).IgnoreArguments();
            MockAuthenticationServiceProxy.Expect(x => x.ProcessAutoLogOn(TestData.AutoLogOnRequestData)).Return(TestData.UserResponseIsNotValidUserName).IgnoreArguments();
            MockUserSettingServiceProxy.Expect(x => x.GetUserSessionDetail(new UserSessionDetailRequest())).Return(TestData.UserSessionDetailData).IgnoreArguments();
            CookieManager.AddSso("1");
            CookieManager.AddVisitor(TestUserData.UserId.ToString(CultureInfo.InvariantCulture) + "#" + TestUserData.Email);
            CookieManager.AddEmailAddress(TestUserData.Email);

            //Act
            var actual = _target.Index(TestData.HomepageRequestData("Y", string.Empty, null, null, null, null)) as ViewResult;

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Indexforces the sso log off cookies data is false.
        /// </summary>
        [TestMethod]
        public void IndexCookiesDataFoundTest()
        {
            //Arrange
            MockAuthenticationServiceProxy.Expect(x => x.AuthenticateAutoLogOn(TestData.AutoLogOnAuthenticationRequest)).Return(TestData.SsoAuthenticationResponseWithNoUniversityCompanyUser).IgnoreArguments();
            ArrangeIndexCookiesData();
            AppUsageLogRequest actualApplicationLogRequest = null;
            CommonFunction.LoggingService = MockLoggingServiceProxy;
            MockLoggingServiceProxy.Expect(x => x.LogAppUsageEvent(null)).Callback(new Func<AppUsageLogRequest, bool>(logRequest =>
            {
                actualApplicationLogRequest = logRequest;
                return true;
            }));

            //Act
            var actual = _target.Index(TestData.HomepageRequestData(string.Empty, string.Empty, null, null, null, null)) as ViewResult;

            //Assert
            Assert.IsNull(actual);
            Assert.IsNotNull(actualApplicationLogRequest);
            Assert.AreEqual(EventType.UserVisits, actualApplicationLogRequest.EventId);
            Assert.AreEqual(SessionManager.CustomerSegment, actualApplicationLogRequest.CustomerSegment);
            Assert.AreEqual(SessionManager.CustomerSegmentUnit, actualApplicationLogRequest.CustomerSegmentUnit);
        }

        /// <summary>
        /// Indexes the cookies data with null automatic log on authentication response test.
        /// </summary>
        [TestMethod]
        public void IndexCookiesDataWithNullAutoLogOnAuthenticationResponseTest()
        {
            //Arrange
            MockAuthenticationServiceProxy.Expect(x => x.AuthenticateAutoLogOn(TestData.AutoLogOnAuthenticationRequest)).Return(null).IgnoreArguments();
            ArrangeIndexCookiesData();

            //Act
            var actual = _target.Index(TestData.HomepageRequestData(string.Empty, string.Empty, null, null, null, null)) as ViewResult;

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Indexes the cookies data with automatic log on authentication response with is university company test.
        /// </summary>
        [TestMethod]
        public void IndexCookiesDataWithAutoLogOnAuthenticationResponseWithIsUniversityCompanyTest()
        {
            //Arrange
            MockAuthenticationServiceProxy.Expect(x => x.AuthenticateAutoLogOn(TestData.AutoLogOnAuthenticationRequest)).Return(TestData.SsoAuthenticationResponse).IgnoreArguments();
            ArrangeIndexCookiesData();
            AppUsageLogRequest actualApplicationLogRequest = null;
            CommonFunction.LoggingService = MockLoggingServiceProxy;
            MockLoggingServiceProxy.Expect(x => x.LogAppUsageEvent(null)).Callback(new Func<AppUsageLogRequest, bool>(logRequest =>
            {
                actualApplicationLogRequest = logRequest;
                return true;
            }));

            //Act
            var actual = _target.Index(TestData.HomepageRequestData(string.Empty, string.Empty, null, null, null, null)) as ViewResult;

            //Assert
            Assert.IsNull(actual);
            Assert.IsNotNull(actualApplicationLogRequest);
            Assert.AreEqual(EventType.UserVisits, actualApplicationLogRequest.EventId);
            Assert.AreEqual(SessionManager.CustomerSegment, actualApplicationLogRequest.CustomerSegment);
            Assert.AreEqual(SessionManager.CustomerSegmentUnit, actualApplicationLogRequest.CustomerSegmentUnit);
        }

        /// <summary>
        /// Indexes the cookies data with automatic log on authentication response with is redirect test.
        /// </summary>
        [TestMethod]
        public void IndexCookiesDataWithAutoLogOnAuthenticationResponseWithIsRedirectTest()
        {
            //Arrange
            MockAuthenticationServiceProxy.Expect(x => x.AuthenticateAutoLogOn(TestData.AutoLogOnAuthenticationRequest)).Return(TestData.SsoAuthenticationResponseWithRedirectStatus).IgnoreArguments();
            ArrangeIndexCookiesData();
            CommonFunction.LoggingService = MockLoggingServiceProxy;

            //Act
            var actual = _target.Index(TestData.HomepageRequestData(string.Empty, string.Empty, null, null, null, null)) as ViewResult;

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: This method is verifying identity discovery (ping-federate provider) through email.
        /// Expectation: Expected result should be redirect to ping federate server end point.
        /// </summary>
        [TestMethod]
        public void SsoAuthenticationBaseOnEmailTest()
        {
            //Arrange
            var homeRequest = new HomepageRequest
            {
                ReturnUrl = "https://localhost/documents/1755659",
                SsoEmail = "test@xyz.com"
            };
            var context = MockRepository.GenerateStub<HttpContextBase>();
            var mockRequest = MockRepository.GenerateStub<HttpRequestBase>();
            var serverVariables = new NameValueCollection { { "REMOTE_ADDR", "192.168.10.000" } };
            mockRequest.Stub(r => r.ServerVariables).Return(serverVariables);
            mockRequest.Stub(x => x.Url).Return(new Uri("https://localhost/LIWeb/?ssoemail=user1@csc.comx&returnurl=https://localhost/LIWeb/documents/2290441", UriKind.Absolute));
            context.Stub(x => x.Request).Return(mockRequest);
            SessionFixationValidator.SetToken(MockHttpContextBase);
            _target.ControllerContext = new ControllerContext(context, new RouteData(), _target);
            var ssoAuthenticationResponse = new SsoAuthenticationResult
            {
                CompanyId = 1,
                IsSsoStatusLive = true,
                IsStartSso = true,
                SubscriptionType = SubscriptionTypeCode.Sso,
                PartnerIdPid = "nintec-pf"
            };
            MockAuthenticationServiceProxy.Expect(x => x.SsoAuthenticationByEmailAddress(string.Empty)).Return(ssoAuthenticationResponse).IgnoreArguments();

            //Act
            var actual = _target.Index(homeRequest) as RedirectResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(false, actual.Permanent);
            Assert.IsNotNull(actual.Url);
        }

        /// <summary>
        /// Scenario: This method is verifying identity discovery (ping-federate provider) through sso code.
        /// Expectation: Expected result should be redirect to ping federate server end point.
        /// </summary>
        [TestMethod]
        public void SsoAuthenticationBaseOnSsoCodeTest()
        {
            //Arrange
            var homeRequest = new HomepageRequest
            {
                ReturnUrl = "https://localhost/documents/1755659",
                SsoCode = "test"
            };
            var context = MockRepository.GenerateStub<HttpContextBase>();
            var mockRequest = MockRepository.GenerateStub<HttpRequestBase>();
            var serverVariables = new NameValueCollection { { "REMOTE_ADDR", "192.168.10.000" } };
            mockRequest.Stub(r => r.ServerVariables).Return(serverVariables);
            mockRequest.Stub(x => x.Url).Return(new Uri("https://localhost/LIWeb/?sso=test&returnurl=https://localhost/LIWeb/documents/2290441", UriKind.Absolute));
            context.Stub(x => x.Request).Return(mockRequest);
            SessionFixationValidator.SetToken(MockHttpContextBase);
            _target.ControllerContext = new ControllerContext(context, new RouteData(), _target);
            var ssoAuthenticationResponse = new SsoAuthenticationResult
            {
                CompanyId = 1,
                IsSsoStatusLive = true,
                IsStartSso = true,
                SubscriptionType = SubscriptionTypeCode.Sso,
                PartnerIdPid = "nintec-pf"
            };
            MockAuthenticationServiceProxy.Expect(x => x.SsoAuthenticationByUrlCode(string.Empty)).Return(ssoAuthenticationResponse).IgnoreArguments();

            //Act
            var actual = _target.Index(homeRequest) as RedirectResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(false, actual.Permanent);
            Assert.IsNotNull(actual.Url);
        }

        /// <summary>
        /// Scenario: This will call index action of controller and return view with home viewmodel.
        /// Expectation: Result should not be null. Model should not null.
        /// </summary>
        [TestMethod]
        public void IndexWithRememberMyEmailTest()
        {
            //Arrange
            var autoLogOnKey = Guid.NewGuid().ToString();
            var homeViewModel = new HomeViewModel
            {
                LogOn = new LogOnViewModel { UserName = TestUserData.Email, Password = "welcome", RememberMyEmail = true, RememberMe = true }
            };

            MockAuthenticationServiceProxy.Expect(x => x.Authenticate(AuthenticationRequestData)).Return(TestData.UserAuthenticationValidResponse).IgnoreArguments();
            MockUserSettingServiceProxy.Expect(x => x.GetUserSessionDetail(new UserSessionDetailRequest())).Return(TestData.UserSessionDetailData).IgnoreArguments();
            MockUserManagementServiceProxy.Expect(x => x.GetUserAutoLogOnKeyById(TestUserData.UserId)).Return(autoLogOnKey).IgnoreArguments();
            CookieManager.AddLIRememberMe(TestUserData.UserId, TestUserData.Email, autoLogOnKey);
            SessionFixationValidator.SetToken(MockHttpContextBase);

            //Act
            var actual = _target.Index(homeViewModel) as ViewResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(true, !string.IsNullOrWhiteSpace(CookieManager.LIRememberMe));
            Assert.AreEqual(true, !string.IsNullOrWhiteSpace(CookieManager.EmailAddress));
        }

        /// <summary>
        /// Scenario: Invoke public login to post data. This will call index action of controller and return view with home viewmodel.
        /// Expectation: Result should not be null. Model should not null and contain username.
        /// </summary>
        [TestMethod]
        public void IndexPostPublicLogOnWithRememberEmailTest()
        {
            //Arrange
            MockAuthenticationServiceProxy.Expect(x => x.Authenticate(AuthenticationRequestData)).Return(TestData.UserAuthenticationValidResponse).IgnoreArguments();
            MockUserSettingServiceProxy.Expect(x => x.GetUserSessionDetail(new UserSessionDetailRequest())).Return(TestData.UserSessionDetailData).IgnoreArguments();
            var homeViewModel = new HomeViewModel
            {
                LogOn = new LogOnViewModel { UserName = TestUserData.Email, Password = "welcome", RememberMyEmail = true, RememberMe = true }
            };
            SessionFixationValidator.SetToken(MockHttpContextBase);

            //Act
            var actual = _target.Index(homeViewModel) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "View result is not null");
            var homeModel = actual.Model as HomeViewModel;
            Assert.IsNotNull(homeModel);
            Assert.AreEqual("testuser@legalintelligence.com", homeModel.LogOn.UserName);
            Assert.AreEqual(true, homeModel.LogOn.RememberMyEmail);
        }

        /// <summary>
        /// Indexforces the sso log off cookies data is not valid username.
        /// </summary>
        [TestMethod]
        public void IndexCookiesDataIsNotValidUserNameTest()
        {
            //Arrange
            MockAuthenticationServiceProxy.Expect(x => x.AuthenticateAutoLogOn(TestData.AutoLogOnAuthenticationRequest)).Return(TestData.SsoAuthenticationResponse).IgnoreArguments();
            MockAuthenticationServiceProxy.Expect(x => x.ProcessAutoLogOn(TestData.AutoLogOnRequestData)).Return(TestData.UserResponseIsNotValidUserName).IgnoreArguments();
            MockUserSettingServiceProxy.Expect(x => x.GetUserSessionDetail(new UserSessionDetailRequest())).Return(TestData.UserSessionDetailData).IgnoreArguments();

            //Act
            var actual = _target.Index(TestData.HomepageRequestData("S", string.Empty, null, null, null, null)) as ViewResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(_target.ModelState.ContainsKey("HomeInvalidUserNamePassword"), "Key Value is null");
        }

        /// <summary>
        /// Indexforces the sso log off cookies data is not valid front end access denied.
        /// </summary>
        /// After uncomment test method  
        [TestMethod]
        public void IndexCookiesDataIsNotValidFrontEndAccessDeniedTest()
        {
            //Arrange
            MockAuthenticationServiceProxy.Expect(x => x.AuthenticateAutoLogOn(TestData.AutoLogOnAuthenticationRequest)).Return(TestData.SsoAuthenticationResponse).IgnoreArguments();
            MockAuthenticationServiceProxy.Expect(x => x.ProcessAutoLogOn(TestData.AutoLogOnRequestData)).Return(TestData.UserResponseFrontEndAccessDenied).IgnoreArguments();
            MockUserSettingServiceProxy.Expect(x => x.GetUserSessionDetail(new UserSessionDetailRequest())).Return(TestData.UserSessionDetailData).IgnoreArguments();

            //Act
            var actual = _target.Index(TestData.HomepageRequestData("S", string.Empty, null, null, null, null)) as ViewResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(_target.ModelState.ContainsKey("HomeFrontEndAccessDenied"), "Key Value is null");
        }

        /// <summary>
        /// Indexforces the sso log off cookies data is not valid account blocked.
        /// </summary>
        [TestMethod]
        public void IndexCookiesDataIsNotValidAccountBlockedTest()
        {
            //Arrange
            MockAuthenticationServiceProxy.Expect(x => x.AuthenticateAutoLogOn(TestData.AutoLogOnAuthenticationRequest)).Return(TestData.SsoAuthenticationResponse).IgnoreArguments();
            MockAuthenticationServiceProxy.Expect(x => x.ProcessAutoLogOn(TestData.AutoLogOnRequestData)).Return(TestData.UserAuthenticationNewAccountBlock).IgnoreArguments();
            MockUserSettingServiceProxy.Expect(x => x.GetUserSessionDetail(new UserSessionDetailRequest())).Return(TestData.UserSessionDetailData).IgnoreArguments();

            //Act
            var actual = _target.Index(TestData.HomepageRequestData("S", string.Empty, null, null, null, null)) as ViewResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(_target.ModelState.ContainsKey("HomeAccountBlocked"), "Key Value is null");
        }

        /// <summary>
        /// Indexforces the sso log off cookies data is not valid account blocked.
        /// </summary>
        [TestMethod]
        public void IndexCookiesDataIsNotValidUserNotConfirmTest()
        {
            //Arrange
            MockAuthenticationServiceProxy.Expect(x => x.AuthenticateAutoLogOn(TestData.AutoLogOnAuthenticationRequest)).Return(TestData.SsoAuthenticationResponse).IgnoreArguments();
            MockAuthenticationServiceProxy.Expect(x => x.ProcessAutoLogOn(TestData.AutoLogOnRequestData)).Return(TestData.UserAuthenticationUserNotConform).IgnoreArguments();
            MockUserSettingServiceProxy.Expect(x => x.GetUserSessionDetail(new UserSessionDetailRequest())).Return(TestData.UserSessionDetailData).IgnoreArguments();

            //Act
            var actual = _target.Index(TestData.HomepageRequestData("S", string.Empty, null, null, null, null)) as ViewResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(_target.ModelState.ContainsKey("HomeUserNotConfirmed"), "Key Value is null");
        }

        /// <summary>
        /// Indexforces the sso log off cookies data is not valid login before contract.
        /// </summary>
        [TestMethod]
        public void IndexCookiesDataIsNotValidLogOnBeforeContractTest()
        {
            //Arrange
            MockAuthenticationServiceProxy.Expect(x => x.AuthenticateAutoLogOn(TestData.AutoLogOnAuthenticationRequest)).Return(TestData.SsoAuthenticationResponse).IgnoreArguments();
            MockAuthenticationServiceProxy.Expect(x => x.ProcessAutoLogOn(TestData.AutoLogOnRequestData)).Return(TestData.UserAuthenticationLogOnBeforeContract).IgnoreArguments();
            MockUserSettingServiceProxy.Expect(x => x.GetUserSessionDetail(new UserSessionDetailRequest())).Return(TestData.UserSessionDetailData).IgnoreArguments();

            //Act
            var actual = _target.Index(TestData.HomepageRequestData("S", string.Empty, null, null, null, null)) as ViewResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(_target.ModelState.ContainsKey("HomeLogOnBeforeContract"), "Key Value is null");
        }

        /// <summary>
        /// Indexforces the sso log off cookies data is not valid login after contract.
        /// </summary>
        [TestMethod]
        public void IndexCookiesDataIsNotValidLogOnAfterContractTest()
        {
            //Arrange
            MockAuthenticationServiceProxy.Expect(x => x.AuthenticateAutoLogOn(TestData.AutoLogOnAuthenticationRequest)).Return(TestData.SsoAuthenticationResponse).IgnoreArguments();
            MockAuthenticationServiceProxy.Expect(x => x.ProcessAutoLogOn(TestData.AutoLogOnRequestData)).Return(TestData.UserAuthenticationLogOnAfterContract).IgnoreArguments();
            MockUserSettingServiceProxy.Expect(x => x.GetUserSessionDetail(new UserSessionDetailRequest())).Return(TestData.UserSessionDetailData).IgnoreArguments();

            //Act
            var actual = _target.Index(TestData.HomepageRequestData("S", string.Empty, null, null, null, null)) as ViewResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(_target.ModelState.ContainsKey("HomeLogOnAfterContract"), "Key Value is null");
        }

        /// <summary>
        /// Indexforces the sso log off cookies data is not valid login before emp contract.
        /// </summary>
        [TestMethod]
        public void IndexCookiesDataIsNotValidLogOnBeforeEmployeeContractTest()
        {
            //Arrange
            MockAuthenticationServiceProxy.Expect(x => x.AuthenticateAutoLogOn(TestData.AutoLogOnAuthenticationRequest)).Return(TestData.SsoAuthenticationResponse).IgnoreArguments();
            MockAuthenticationServiceProxy.Expect(x => x.ProcessAutoLogOn(TestData.AutoLogOnRequestData)).Return(TestData.UserAuthenticationLogOnBeforeEmployeeContract).IgnoreArguments();
            MockUserSettingServiceProxy.Expect(x => x.GetUserSessionDetail(new UserSessionDetailRequest())).Return(TestData.UserSessionDetailData).IgnoreArguments();

            //Act
            var actual = _target.Index(TestData.HomepageRequestData("S", string.Empty, null, null, null, null)) as ViewResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(_target.ModelState.ContainsKey("HomeLogOnBeforeEmployeeContract"), "Key Value is null");
        }

        /// <summary>
        /// Indexforces the sso log off cookies data is not valid login after emp contract.
        /// </summary>
        [TestMethod]
        public void IndexCookiesDataIsNotValidLogOnAfterEmployeeContractTest()
        {
            //Arrange
            MockAuthenticationServiceProxy.Expect(x => x.AuthenticateAutoLogOn(TestData.AutoLogOnAuthenticationRequest)).Return(TestData.SsoAuthenticationResponse).IgnoreArguments();
            MockAuthenticationServiceProxy.Expect(x => x.ProcessAutoLogOn(TestData.AutoLogOnRequestData)).Return(TestData.UserAuthenticationLogOAfterEmployeeContract).IgnoreArguments();
            MockUserSettingServiceProxy.Expect(x => x.GetUserSessionDetail(new UserSessionDetailRequest())).Return(TestData.UserSessionDetailData).IgnoreArguments();

            //Act
            var actual = _target.Index(TestData.HomepageRequestData("S", string.Empty, null, null, null, null)) as ViewResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(_target.ModelState.ContainsKey("HomeLogOnAfterEmployeeContract"), "Key Value is null");
        }

        /// <summary>
        /// Loads the site selection dialog open test.
        /// </summary>
        [TestMethod]
        public void LoadSiteSelectionDialogOpenTest()
        {
            //Arrange
            MockUserSettingServiceProxy.Expect(x => x.GetUserSessionDetail(new UserSessionDetailRequest())).Return(TestData.UserSessionDetailData).IgnoreArguments();
            MockUserSettingServiceProxy.Expect(x => x.GetAccessibleSubSites(0)).Return(TestData.SubSiteInformationListTestData).IgnoreArguments();

            //Act
            var actual = _target.LoadSiteSelectionDialog(CryptoServiceProvider.EncryptAES(JsonConvert.SerializeObject(TestData.SiteSelection))) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Partial view result is null");
        }

        /// <summary>
        /// Sites the selection dialog.
        /// </summary>
        [TestMethod]
        public void PostSiteSelectionDialogTest()
        {
            //Arrange
            MockUserSettingServiceProxy.Expect(x => x.GetUserSessionDetail(new UserSessionDetailRequest())).Return(TestData.UserSessionDetailData).IgnoreArguments();
            MockUserSettingServiceProxy.Expect(x => x.GetAccessibleSubSites(0)).Return(TestData.SubSiteInformationListTestData).IgnoreArguments();
            AppUsageLogRequest actualApplicationLogRequest = null;
            CommonFunction.LoggingService = MockLoggingServiceProxy;
            MockLoggingServiceProxy.Expect(x => x.LogAppUsageEvent(null)).Callback(new Func<AppUsageLogRequest, bool>(logRequest =>
            {
                actualApplicationLogRequest = logRequest;
                return true;
            }));

            //Act
            var actual = _target.SiteSelection(TestData.SiteSelectionViewModelLiSiteCode) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Partial view result is null");
            Assert.IsNotNull(actual.Data, "Data is null");
            Assert.IsNotNull(actualApplicationLogRequest);
            Assert.AreEqual(EventType.UserVisits, actualApplicationLogRequest.EventId);
            Assert.AreEqual(SessionManager.CustomerSegment, actualApplicationLogRequest.CustomerSegment);
            Assert.AreEqual(SessionManager.CustomerSegmentUnit, actualApplicationLogRequest.CustomerSegmentUnit);
        }

        /// <summary>
        /// Posts the site selection dialog with sso and university and u status test.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Sso"), TestMethod]
        public void PostSiteSelectionDialogWithSsoAndUniversityAndUStatusTest()
        {
            //Arrange
            MockUserSettingServiceProxy.Expect(x => x.GetUserSessionDetail(new UserSessionDetailRequest())).Return(TestData.UserSessionDetailData).IgnoreArguments();
            MockUserSettingServiceProxy.Expect(x => x.GetAccessibleSubSites(0)).Return(TestData.SubSiteInformationListTestData).IgnoreArguments();
            AppUsageLogRequest actualApplicationLogRequest = null;
            CommonFunction.LoggingService = MockLoggingServiceProxy;
            MockLoggingServiceProxy.Expect(x => x.LogAppUsageEvent(null)).Callback(new Func<AppUsageLogRequest, bool>(logRequest =>
            {
                actualApplicationLogRequest = logRequest;
                return true;
            }));

            //Act
            var actual = _target.SiteSelection(TestData.ViewModelWithIsSsoLogOnAndIsUniversityAndUserStatusUAndLiSiteCode) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Partial view result is null");
            Assert.IsNotNull(actual.Data, "Data is null");
            Assert.IsNotNull(actualApplicationLogRequest);
            Assert.AreEqual(EventType.UserVisits, actualApplicationLogRequest.EventId);
            Assert.AreEqual(SessionManager.CustomerSegment, actualApplicationLogRequest.CustomerSegment);
            Assert.AreEqual(SessionManager.CustomerSegmentUnit, actualApplicationLogRequest.CustomerSegmentUnit);
        }

        /// <summary>
        /// Posts the site selection dialog with sso and university and u status no query sting test.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Sso"), TestMethod]
        public void PostSiteSelectionDialogWithSsoAndUniversityAndUStatusNoQueryStingTest()
        {
            //Arrange
            MockUserSettingServiceProxy.Expect(x => x.GetAccessibleSubSites(0)).Return(TestData.SubSiteInformationListTestData).IgnoreArguments();
            MockUserSettingServiceProxy.Expect(x => x.GetUserSessionDetail(new UserSessionDetailRequest())).Return(TestData.UserSessionDetailData).IgnoreArguments();
            AppUsageLogRequest actualApplicationLogRequest = null;
            CommonFunction.LoggingService = MockLoggingServiceProxy;
            MockLoggingServiceProxy.Expect(x => x.LogAppUsageEvent(null)).Callback(new Func<AppUsageLogRequest, bool>(logRequest =>
            {
                actualApplicationLogRequest = logRequest;
                return true;
            }));

            //Act
            var actual = _target.SiteSelection(TestData.ViewModelWithIsSsoLogOnAndIsUniversityAndUserStatusUAndLiSiteCode) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Partial view result is null");
            Assert.IsNotNull(actual.Data, "Data is null");
            Assert.IsNotNull(actualApplicationLogRequest);
            Assert.AreEqual(EventType.UserVisits, actualApplicationLogRequest.EventId);
            Assert.AreEqual(SessionManager.CustomerSegment, actualApplicationLogRequest.CustomerSegment);
            Assert.AreEqual(SessionManager.CustomerSegmentUnit, actualApplicationLogRequest.CustomerSegmentUnit);
        }

        /// <summary>
        /// Posts the state of the site selection dialog with error in model.
        /// </summary>
        [TestMethod]
        public void PostSiteSelectionDialogWithErrorInModelState()
        {
            //Arrange
            MockUserSettingServiceProxy.Expect(x => x.GetUserSessionDetail(new UserSessionDetailRequest())).Return(TestData.UserSessionDetailData).IgnoreArguments();
            _target.ModelState.Add("testError", new ModelState());
            _target.ModelState.AddModelError("testError", string.Empty);

            //Act
            var actual = _target.SiteSelection(TestData.ViewModelWithErrorState) as JsonResult;

            //Assert
            Assert.IsNull(actual, "View result not null");
        }

        /// <summary>
        /// Posts the site selection university user not start page preference test.
        /// </summary>
        [TestMethod]
        public void PostSiteSelectionUniversityUserNotStartPagePreferenceTest()
        {
            //Arrange
            MockUserSettingServiceProxy.Expect(x => x.GetAccessibleSubSites(0)).Return(TestData.SubSiteInformationListTestData).IgnoreArguments();
            MockUserSettingServiceProxy.Expect(x => x.GetUserSessionDetail(new UserSessionDetailRequest())).Return(TestData.UserSessionDetailWithUniversityNotStarPagePreference).IgnoreArguments();
            AppUsageLogRequest actualApplicationLogRequest = null;
            CommonFunction.LoggingService = MockLoggingServiceProxy;
            MockLoggingServiceProxy.Expect(x => x.LogAppUsageEvent(null)).Callback(new Func<AppUsageLogRequest, bool>(logRequest =>
            {
                actualApplicationLogRequest = logRequest;
                return true;
            }));

            //Act
            var actual = _target.SiteSelection(TestData.SiteSelectionViewModelWithVUserStatus) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Partial view result is null");
            Assert.IsNotNull(actual.Data, "Data is null");
            Assert.IsNotNull(actualApplicationLogRequest);
            Assert.AreEqual(EventType.UserVisits, actualApplicationLogRequest.EventId);
            Assert.AreEqual(SessionManager.CustomerSegment, actualApplicationLogRequest.CustomerSegment);
            Assert.AreEqual(SessionManager.CustomerSegmentUnit, actualApplicationLogRequest.CustomerSegmentUnit);
        }

        /// <summary>
        /// Scenario: site selection with invalid site code.
        /// Expectation: Result should not be null and the page will be redirect as per accessible initial subsite code.
        /// </summary>
        [TestMethod]
        public void PostSiteSelectionWithInvalidSubSiteTest()
        {
            //Arrange
            TestData.SiteSelectionViewModelLiSiteCode.SelectedSubSite = "PI";
            MockUserSettingServiceProxy.Expect(x => x.GetUserSessionDetail(new UserSessionDetailRequest())).Return(TestData.UserSessionDetailData).IgnoreArguments();
            MockUserSettingServiceProxy.Expect(x => x.GetAccessibleSubSites(0)).Return(TestData.SubSiteInformationListTestData).IgnoreArguments();
            AppUsageLogRequest actualApplicationLogRequest = null;
            CommonFunction.LoggingService = MockLoggingServiceProxy;
            MockLoggingServiceProxy.Expect(x => x.LogAppUsageEvent(null)).Callback(new Func<AppUsageLogRequest, bool>(logRequest =>
            {
                actualApplicationLogRequest = logRequest;
                return true;
            }));

            //Act
            var actual = _target.SiteSelection(TestData.SiteSelectionViewModelLiSiteCode) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Partial view result is null");
            Assert.IsNotNull(actual.Data, "Data is null");
            Assert.IsNotNull(actualApplicationLogRequest);
            Assert.AreEqual(EventType.UserVisits, actualApplicationLogRequest.EventId);
            Assert.AreEqual(SessionManager.CustomerSegment, actualApplicationLogRequest.CustomerSegment);
            Assert.AreEqual(SessionManager.CustomerSegmentUnit, actualApplicationLogRequest.CustomerSegmentUnit);
        }

        /// <summary>
        /// Scenario: Invoke public login to post data. This will call index action of controller and return view with homeviewmodel.
        /// Expectation: Result should not be null. Model should not null and contain username.
        /// </summary>
        [TestMethod]
        public void IndexPostPublicLogOnWithValidData()
        {
            //Arrange
            MockAuthenticationServiceProxy.Expect(x => x.Authenticate(AuthenticationRequestData)).Return(TestData.UserAuthenticationValidResponse).IgnoreArguments();
            MockUserSettingServiceProxy.Expect(x => x.GetUserSessionDetail(new UserSessionDetailRequest())).Return(TestData.UserSessionDetailData).IgnoreArguments();
            SessionFixationValidator.SetToken(MockHttpContextBase);

            //Act
            var actual = _target.Index(TestData.HomeViewModelForPublicLogOn) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "View result is not null");
        }

        /// <summary>
        /// Scenario: Invoke public login to post data with invalid data. This will call index action of controller and return view with validation error.
        /// Expectation: Result should not be null. Modelstate error should not be null.
        /// </summary>
        [TestMethod]
        public void IndexPostPublicLogOnWithInvalidData()
        {
            //Arrange
            SessionFixationValidator.SetToken(MockHttpContextBase);

            //Act
            var actual = _target.Index(TestData.HomeViewModelForPublicLogOnInvalidData) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "View result is not null");
            Assert.IsNotNull(_target.ModelState.ContainsKey("UserNameRequired"), "Modelstate error is null for public login");
        }

        /// <summary>
        /// Scenario: When user logged out because of session time out and request the login but system send S as log off status.
        /// Expectation: Result should not be null and li remember me cookie will help user to login.
        /// </summary>
        [TestMethod]
        public void IndexWithLIRememberMeTest()
        {
            //Arrange
            const int userId = 1;
            const string email = "liadmin@li.comx";
            var homepageRequestData = TestData.HomepageRequestData("S", string.Empty, null, null, null, null);
            var autoLogOnKey = Guid.NewGuid().ToString();
            MockUserManagementServiceProxy.Expect(x => x.GetUserAutoLogOnKeyById(1)).Return(autoLogOnKey).IgnoreArguments();
            CookieManager.AddLIRememberMe(userId, email, autoLogOnKey);
            MockUserManagementServiceProxy.Expect(x => x.IsValidUser(1, email)).Return(true).IgnoreArguments();
            MockUserManagementServiceProxy.Expect(x => x.IsValidAutoLogOnKey(1, autoLogOnKey)).Return(true).IgnoreArguments();
            MockAuthenticationServiceProxy.Expect(x => x.AuthenticateAutoLogOn(TestData.AutoLogOnAuthenticationRequest)).Return(TestData.SsoAuthenticationResponseForRememberMe).IgnoreArguments();
            MockAuthenticationServiceProxy.Expect(x => x.ProcessAutoLogOn(null)).Return(TestData.UserAuthenticationValidResponseForRememberMe).IgnoreArguments();
            AppUsageLogRequest actualApplicationLogRequest = null;
            CommonFunction.LoggingService = MockLoggingServiceProxy;
            MockLoggingServiceProxy.Expect(x => x.LogAppUsageEvent(null)).Callback(new Func<AppUsageLogRequest, bool>(logRequest =>
            {
                actualApplicationLogRequest = logRequest;
                return true;
            }));

            //Act
            var actual = _target.Index(homepageRequestData) as RedirectResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(false, actual.Permanent);
            Assert.AreEqual("/personalhome", actual.Url);
            Assert.AreEqual(false, string.IsNullOrWhiteSpace(CookieManager.LIRememberMe));
            Assert.AreEqual(false, string.IsNullOrWhiteSpace(CookieManager.LogOn));
            Assert.AreEqual(false, string.IsNullOrWhiteSpace(CookieManager.Visitor));
            Assert.IsNotNull(actualApplicationLogRequest);
            Assert.AreEqual(EventType.UserVisits, actualApplicationLogRequest.EventId);
            Assert.AreEqual(SessionManager.CustomerSegment, actualApplicationLogRequest.CustomerSegment);
            Assert.AreEqual(SessionManager.CustomerSegmentUnit, actualApplicationLogRequest.CustomerSegmentUnit);
        }

        /// <summary>
        /// Scenario: When user logged out because of user status is not valid.
        /// Expectation: Result should not be null and redirect to public login view.
        /// </summary>
        [TestMethod]
        public void IndexCookiesDataIsNotValidLogOnWhenUserStatusInvalidTest()
        {
            //Arrange
            MockUserManagementServiceProxy.Expect(x => x.GetUserIdByEmail(string.Empty)).Return(TestUserData.UserId);
            MockUserManagementServiceProxy.Expect(x => x.IsValidUser(TestUserData.UserId, TestUserData.Email)).Return(false);
            MockAuthenticationServiceProxy.Expect(x => x.SsoAuthenticationByEmailAddress(TestUserData.Email)).Return(new SsoAuthenticationResult { IsSsoStatusLive = false, IsStartSso = false });
            CookieManager.AddVisitor(TestUserData.UserId.ToString(CultureInfo.InvariantCulture) + "#" + TestUserData.Email);
            CookieManager.AddSso("1");
            CookieManager.AddUserLogOff("N", DateTime.Now.AddDays(1));
            CookieManager.AddLogOn(DateTime.Now);
            CookieManager.AddAltUserId("121212121");

            //Act
            var actual = _target.Index(TestData.HomepageRequestData(string.Empty, string.Empty, null, null, null, null)) as ViewResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.ViewBag.IsLogonPage);
            Assert.IsTrue(string.IsNullOrWhiteSpace(CookieManager.LIRememberMe));
            Assert.IsFalse(string.IsNullOrWhiteSpace(CookieManager.LogOn));
            Assert.IsFalse(string.IsNullOrWhiteSpace(CookieManager.Visitor));
        }

        /// <summary>
        /// Scenario: SetCultureCode method sets culture code selected by user.
        /// Expectation: Culture code should set in cookies.
        /// </summary>
        [TestMethod]
        public void SetCultureCodeTest()
        {
            //Arrange
            const string cultureCode = CultureCode.EnglishUnitedStates;
            CultureHelper.IsValidCultureCode(cultureCode);

            //Act
            _target.SetCultureCode(cultureCode);

            //Assert
            Assert.IsFalse(string.IsNullOrWhiteSpace(CookieManager.CultureCode));
        }

        /// <summary>
        /// Test index method when app server is not reachable and invoke home page of application
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "WebException")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "SocketException")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "HttpRequestException")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "AggregateException")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2201:DoNotRaiseReservedExceptionTypes")]
        [TestMethod]
        public void IndexTest()
        {
            //Arrange
            var loggingManager = MockRepository.GenerateStub<ILoggingManager>();
            _target.LogManager = loggingManager;
            MockAuthenticationServiceProxy.Expect(x => x.SsoAuthenticationByIpAddresses(new List<string>())).Throw(new Exception("System.AggregateException: One or more errors occurred. ---> System.Net.Http.HttpRequestException: An error occurred while sending the request. ---> System.Net.WebException: Unable to connect to the remote server ---> System.Net.Sockets.SocketException: No connection could be made because the target machine actively refused it 127.0.0.1:9995")).IgnoreArguments();

            //Act
            var actual = _target.Index(TestData.HomepageRequestData(null, null, null, null, null, null)) as ViewResult;

            //Assert
            Assert.IsNotNull(actual);
            loggingManager.AssertWasCalled(x => x.LogException(Arg<Exception>.Is.Anything, Arg<HttpContextBase>.Is.Anything));
            _target.LogManager = MockLoggingManager;
        }

        /// <summary>
        /// Scenario: This test method is verifying the multi-session invalid token test.
        /// Expectation: Expected result should be redirected to login page.
        /// </summary>
        [TestMethod]
        public void IndexMultipleLogOnSessionsInvalidTest()
        {
            //Arrange
            const int userId = 1;
            const string email = "liadmin@li.comx";
            var homepageRequestData = TestData.HomepageRequestData(null, null, null, null, null, null);
            var autoLogOnKey = Guid.NewGuid().ToString();
            MockUserManagementServiceProxy.Expect(x => x.GetUserAutoLogOnKeyById(1)).Return(autoLogOnKey).IgnoreArguments();
            CookieManager.AddLIRememberMe(userId, email, autoLogOnKey);
            CookieManager.AddMultipleSessionsToken("534f46fdfedf7c69b7e3c269f4e");
            MockUserManagementServiceProxy.Expect(x => x.IsValidUser(1, email)).Return(true).IgnoreArguments();
            MockUserManagementServiceProxy.Expect(x => x.IsValidAutoLogOnKey(1, autoLogOnKey)).Return(true).IgnoreArguments();
            MockAuthenticationServiceProxy.Expect(x => x.AuthenticateAutoLogOn(TestData.AutoLogOnAuthenticationRequest)).Return(TestData.SsoAuthenticationResponseForRememberMe).IgnoreArguments();
            MockAuthenticationServiceProxy.Expect(x => x.ProcessAutoLogOn(null)).Return(TestData.UserAuthenticationMultipleLogOnSessionsEnableResponse).IgnoreArguments();
            AppUsageLogRequest actualApplicationLogRequest = null;
            CommonFunction.LoggingService = MockLoggingServiceProxy;
            MockLoggingServiceProxy.Expect(x => x.LogAppUsageEvent(null)).Callback(new Func<AppUsageLogRequest, bool>(logRequest =>
            {
                actualApplicationLogRequest = logRequest;
                return true;
            }));

            //Act
            var actual = _target.Index(homepageRequestData) as ViewResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.ViewBag.IsLogonPage);
            Assert.IsFalse(string.IsNullOrWhiteSpace(CookieManager.LIRememberMe));
        }

        /// <summary>
        /// Scenarios: When some user try to use invalid token to log-on
        /// Expectation : Result should match with expectation and redirect user to login page.
        /// </summary>
        [TestMethod]
        public void IndexWithPostWhenAttemptToLogOnWithBadTokenTest()
        {
            //Arrange
            var homeViewModel = new HomeViewModel
            {
                LogOn = new LogOnViewModel { UserName = TestUserData.Email, Password = "welcome" },
            };
            SessionFixationValidator.SetToken(MockHttpContextBase);
            CookieManager.AddSessionFixationToken("d3aeb244-a36d-4812-a8ec-1b136fc5257b");

            //Act
            var actual = _target.Index(homeViewModel) as RedirectResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("~/", actual.Url);
        }

        /// <summary>
        /// Scenarios: This test method is verifying alumni user try to create another account using sso
        /// Expectation : Result should match with expectation and redirect user to error page.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Sso"), TestMethod]
        public void IndexSsoAutoCreateNotAllowedToAlumniCompanyUserTest()
        {
            //Arrange
            MockAuthenticationServiceProxy.Expect(x => x.AuthenticateAutoLogOn(TestData.AutoLogOnAuthenticationRequest)).Return(TestData.SsoAuthenticationResponseStatusRedirect).IgnoreArguments();
            MockAuthenticationServiceProxy.Expect(x => x.SsoAuthentication(TestData.SsoAuthenticationRequest)).Return(TestData.PreventAutoAccountCreation).IgnoreArguments();
            MockAuthenticationServiceProxy.Expect(x => x.ProcessAutoLogOn(TestData.AutoLogOnRequestData)).Return(TestData.UserAuthenticationValidResponse).IgnoreArguments();
            MockUserSettingServiceProxy.Expect(x => x.GetUserSessionDetail(new UserSessionDetailRequest())).Return(TestData.UserSessionDetailData).IgnoreArguments();
            _target.RouteData.Values["site"] = "PI";
            var tempDataValue = new Tuple<string, string, int?>("UserProfile1", "UserProfile2", 10);
            _target.TempData.Add(GeneralTempDataKeyName.UserProfile, tempDataValue);
            CookieManager.AddUserLogOff("Y", DateTime.Now.AddDays(1));

            //Act
            var actual = _target.Index(TestData.HomepageRequestData(null, null, "1", null, null, null)) as RedirectResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("~/AppError?type=SsoAutoCreateNotAllowedToAlumniCompanyUser", actual.Url);
        }

        /// <summary>
        /// Indexes the process log off with log off false test.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "Logoff")]
        [TestMethod]
        public void IndexProcessLogOffWithLogoffFalseTest()
        {
            //Arrange
            MockAuthenticationServiceProxy.Expect(x => x.AuthenticateAutoLogOn(TestData.AutoLogOnAuthenticationRequest)).Return(TestData.SsoAuthenticationResponseStatusRedirect).IgnoreArguments();
            MockAuthenticationServiceProxy.Expect(x => x.ProcessAutoLogOn(TestData.AutoLogOnRequestData)).Return(TestData.UserAuthenticationValidResponse).IgnoreArguments();
            MockUserSettingServiceProxy.Expect(x => x.GetUserSessionDetail(new UserSessionDetailRequest())).Return(TestData.UserSessionDetailData).IgnoreArguments();
            CookieManager.AddUserLogOff("Y", DateTime.Now.AddDays(1));

            //Act
            var actual = _target.Index(TestData.HomepageRequestData("Y", string.Empty, string.Empty, "1", "1", null)) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "View result is null");
        }

        /// <summary>
        /// Indexes the is sso session timeout false test.
        /// </summary>
        [TestMethod]
        public void IndexIsSsoSessionTimeoutFalseTest()
        {
            //Arrange
            MockAuthenticationServiceProxy.Expect(x => x.SsoAuthenticationByEmailAddress(string.Empty)).Return(TestData.SsoAuthenticationResult).IgnoreArguments();
            CookieManager.AddVisitor(TestUserData.UserId.ToString(CultureInfo.InvariantCulture) + "#" + TestUserData.Email);
            _target.TempData[GeneralTempDataKeyName.IsAppRedirect] = true;

            //Act
            var actual = _target.Index(TestData.HomepageRequestData(null, string.Empty, null, null, null, null)) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "View result is not null");
        }

        /// <summary>
        /// Indexes the with post is not valid sso user new account failure.
        /// </summary>
        [TestMethod]
        public void IndexWithPostIsNotValidSsoUserNewAccountFailure()
        {
            //Arrange
            var homeViewModel = new HomeViewModel
            {
                LogOn = new LogOnViewModel { UserName = TestUserData.Email, Password = "welcome" },
            };
            MockAuthenticationServiceProxy.Expect(x => x.Authenticate(AuthenticationRequestData)).Return(TestData.UserAuthenticationUserSsoNewAccountFailure).IgnoreArguments();
            MockUserSettingServiceProxy.Expect(x => x.GetUserSessionDetail(new UserSessionDetailRequest())).Return(TestData.UserSessionDetailData).IgnoreArguments();
            SessionFixationValidator.SetToken(MockHttpContextBase);

            //Act
            var actual = _target.Index(homeViewModel) as ViewResult;

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Indexes the with post is not valid sso user account deactivated.
        /// </summary>
        [TestMethod]
        public void IndexWithPostIsNotValidSsoUserAccountDeactivated()
        {
            //Arrange
            var homeViewModel = new HomeViewModel
            {
                LogOn = new LogOnViewModel { UserName = TestUserData.Email, Password = "welcome" },
            };
            MockAuthenticationServiceProxy.Expect(x => x.Authenticate(AuthenticationRequestData)).Return(TestData.UserAuthenticationUserSsoAccountDeactivated).IgnoreArguments();
            MockUserSettingServiceProxy.Expect(x => x.GetUserSessionDetail(new UserSessionDetailRequest())).Return(TestData.UserSessionDetailData).IgnoreArguments();
            SessionFixationValidator.SetToken(MockHttpContextBase);

            //Act
            var actual = _target.Index(homeViewModel) as ViewResult;

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Indexes the with post is not valid sso account validation required.
        /// </summary>
        [TestMethod]
        public void IndexWithPostIsNotValidSsoAccountValidationRequired()
        {
            //Arrange
            var homeViewModel = new HomeViewModel
            {
                LogOn = new LogOnViewModel { UserName = TestUserData.Email, Password = "welcome" },
            };
            MockAuthenticationServiceProxy.Expect(x => x.Authenticate(AuthenticationRequestData)).Return(TestData.UserAuthenticationUserSsoAccountValidationRequired).IgnoreArguments();
            MockUserSettingServiceProxy.Expect(x => x.GetUserSessionDetail(new UserSessionDetailRequest())).Return(TestData.UserSessionDetailData).IgnoreArguments();
            SessionFixationValidator.SetToken(MockHttpContextBase);

            //Act
            var actual = _target.Index(homeViewModel) as ViewResult;

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Posts the site selection dialog with sso and restrict multiple log on sessions test.
        /// </summary>
        [TestMethod]
        public void PostSiteSelectionDialogWithUserSessionDetailTest()
        {
            //Arrange
            MockUserSettingServiceProxy.Expect(x => x.GetUserSessionDetail(new UserSessionDetailRequest())).Return(TestData.UserSessionDetailDataWithRestrictMultipleLogOnSessions).IgnoreArguments();
            MockUserSettingServiceProxy.Expect(x => x.GetAccessibleSubSites(0)).Return(TestData.SubSiteInformationListTestData).IgnoreArguments();
            AppUsageLogRequest actualApplicationLogRequest = null;
            CommonFunction.LoggingService = MockLoggingServiceProxy;
            MockLoggingServiceProxy.Expect(x => x.LogAppUsageEvent(null)).Callback(new Func<AppUsageLogRequest, bool>(logRequest =>
            {
                actualApplicationLogRequest = logRequest;
                return true;
            }));

            //Act
            var actual = _target.SiteSelection(TestData.SiteSelectionViewModelLiSiteCode) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Partial view result is null");
            Assert.IsNotNull(actual.Data, "Data is null");
            Assert.IsNotNull(actualApplicationLogRequest);
            Assert.AreEqual(EventType.UserVisits, actualApplicationLogRequest.EventId);
            Assert.AreEqual(SessionManager.CustomerSegment, actualApplicationLogRequest.CustomerSegment);
            Assert.AreEqual(SessionManager.CustomerSegmentUnit, actualApplicationLogRequest.CustomerSegmentUnit);
        }

        /// <summary>
        /// Sso the login test.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1726:UsePreferredTerms", MessageId = "Login")]
        [TestMethod]
        public void SsoLoginTest()
        {
            //Arrange
            var code = "Sso";

            // Act
            var actual = _target.SsoLogin(code) as HttpStatusCodeResult;

            //Assert
            Assert.IsNull(actual, "Result should be null");
        }

        /// <summary>
        /// Loads the browser compatibility warning dialog test.
        /// </summary>
        [TestMethod]
        public void LoadBrowserCompatibilityWarningDialogTest()
        {
            //Act
            var actual = _target.LoadBrowserCompatibilityWarningDialog() as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsNotNull(actual.ViewBag.BrowserCompatibilityWarning, "ViewBag.BrowserCompatibilityWarningshould not be null");
        }

        /// <summary>
        /// Sends the account validation mail test.
        /// </summary>
        [TestMethod]
        public void SendAccountValidationMailTest()
        {
            //Arrange
            var accountValidationRequest = new AccountValidationMailRequest
            {
                Email = "fXCnmoJsMxJ+s+7WUIMQX8vO01Z9EAZ+JKwedn8TP+c=",
                EmailTemplateData = new LI.Model.BusinessModel.General.EmailTemplate { GlobalPlaceholders = TestData.EmailTemplate.GlobalPlaceholders }
            };
            MockUserSettingServiceProxy.Expect(x => x.SendAccountValidationMail(accountValidationRequest)).Return(ResponseStatus.Success).IgnoreArguments();

            //Act
            var actual = _target.SendAccountValidationMail(accountValidationRequest.Email) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
        }

        /// <summary>
        /// Sends the account validation invalid test.
        /// </summary>
        [TestMethod]
        public void SendAccountValidationInvalidTest()
        {
            //Arrange
            var accountValidationRequest = new AccountValidationMailRequest
            {
                Email = "fXCnmoJsMxJ+s+7WUIMQX8vO01Z9EAZ+JKwedn8TP+c=",
                EmailTemplateData = new LI.Model.BusinessModel.General.EmailTemplate { GlobalPlaceholders = TestData.EmailTemplate.GlobalPlaceholders }
            };
            MockUserSettingServiceProxy.Expect(x => x.SendAccountValidationMail(accountValidationRequest)).Return(ResponseStatus.Invalid).IgnoreArguments();

            //Act
            var actual = _target.SendAccountValidationMail(accountValidationRequest.Email) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
        }

        #endregion

        #region Test data

        /// <summary>
        /// Arranges the index cookies data.
        /// </summary>
        private void ArrangeIndexCookiesData()
        {
            MockAuthenticationServiceProxy.Expect(x => x.ProcessAutoLogOn(TestData.AutoLogOnRequestData)).Return(TestData.UserResponseWithValidUserName).IgnoreArguments();
            MockUserManagementServiceProxy.Expect(x => x.GetUserIdByEmail(string.Empty)).Return(TestUserData.UserId).IgnoreArguments();
            MockUserManagementServiceProxy.Expect(x => x.IsValidUser(TestUserData.UserId, TestUserData.Email)).Return(true);
            MockUserSettingServiceProxy.Expect(x => x.GetUserSessionDetail(new UserSessionDetailRequest())).Return(TestData.UserSessionDetailData).IgnoreArguments();
            CookieManager.AddVisitor(TestUserData.UserId.ToString(CultureInfo.InvariantCulture) + "#" + TestUserData.Email);
            CookieManager.AddSso("1");
            CookieManager.AddUserLogOff("N", DateTime.Now.AddDays(1));
            CookieManager.AddLogOn(DateTime.Now);
            CookieManager.AddAltUserId("121212121");
        }

        private static AuthenticationRequest AuthenticationRequestData
        {
            get
            {
                var userAuthenticationRequest = new AuthenticationRequest
                {
                    EmailAddress = TestUserData.Email,
                    Password = "welcome",
                    EmailTemplateData = TestData.EmailTemplate,
                    SelfServiceLink = "https://localhost/LIWeb/ConfirmRegistration",
                    UnblockUserLink = "https://localhost/LIWeb/UnblockAccount"
                };
                return userAuthenticationRequest;
            }
        }

        #endregion
    }
}