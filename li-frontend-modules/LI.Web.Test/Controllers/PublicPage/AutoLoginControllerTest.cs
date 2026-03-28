using LI.Core.Common.Constants;
using LI.Core.Document;
using LI.Model.BusinessModel.Logging;
using LI.Web.Controllers.PublicPage;
using LI.Web.Core.General;
using LI.Web.Model;
using LI.Web.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Rhino.Mocks;
using System;
using System.Web.Mvc;

namespace LI.Web.Test.Controllers.PublicPage
{
    /// <summary>
    /// Automatic login controller test class
    /// </summary>
    /// <seealso cref="TestBase" />
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1726:UsePreferredTerms", MessageId = "Login")]
    [TestClass]
    public class AutoLoginControllerTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private AutoLoginController _target;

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
            _target = new AutoLoginController
            {
                LogManager =  MockLoggingManager,
                LoggingService = MockLoggingServiceProxy,
                AutoLoginTokenServiceProxy = MockAutoLoginTokenServiceProxy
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
        /// Scenario: Test Index action when request is null. 
        /// Expectation: Result should match with expectation.
        ///</summary>
        [TestMethod]
        public void IndexWithNullRequestTest()
        {
            //Act
            var actual = _target.Index(null);

            //Assert
            Assert.IsNotNull(actual);
            var actualRedirectResult = actual as RedirectResult;
            Assert.IsNotNull(actualRedirectResult);
            Assert.AreEqual("/AppError?type=AutoLoginInvalidRequest", actualRedirectResult.Url);
        }

        /// <summary>
        /// Scenario: Test Index action when request contains null token. 
        /// Expectation: Result should match with expectation.
        ///</summary>
        [TestMethod]
        public void IndexWithNullTokenTest()
        {
            //Act
            var actual = _target.Index(new AutoLoginRequest {TargetUrl = "https://localhost/liweb/userprofile", Token = null});

            //Assert
            Assert.IsNotNull(actual);
            var actualRedirectResult = actual as RedirectResult;
            Assert.IsNotNull(actualRedirectResult);
            Assert.AreEqual("/AppError?type=AutoLoginInvalidRequest", actualRedirectResult.Url);
        }

        /// <summary>
        /// Scenario: Test Index action when request contains null target url. 
        /// Expectation: Result should match with expectation.
        ///</summary>
        [TestMethod]
        public void IndexWithNullTargetUrlTest()
        {
            //Act
            var actual = _target.Index(new AutoLoginRequest { TargetUrl = null, Token = "d7z4wCjdi7PDH2JPtwcbksEGypTKJEPAvnYmWi8TpeHo8LWbuStSvPgNVE1V0rFhuvJ4U12y%2b2k9hszgzYzEPXvQMlnzzdzEDXvojzgpJEg%3d" });

            //Assert
            Assert.IsNotNull(actual);
            var actualRedirectResult = actual as RedirectResult;
            Assert.IsNotNull(actualRedirectResult);
            Assert.AreEqual("/AppError?type=AutoLoginInvalidRequest", actualRedirectResult.Url);
        }

        /// <summary>
        /// Scenario: Test Index action when request contains unknown target url. 
        /// Expectation: Result should match with expectation.
        ///</summary>
        [TestMethod]
        public void IndexWithUnknownTargetUrlTest()
        {
            //Arrange
            SecurityLogRequest actualSecurityLog = null;
            MockLoggingServiceProxy.Expect(x => x.LogSecurityEvent(null)).IgnoreArguments().Callback(new Func<SecurityLogRequest, bool>(logRequest =>
            {
                actualSecurityLog = logRequest;
                return true;
            })).Repeat.Once();

            //Act
            var actual = _target.Index(new AutoLoginRequest { TargetUrl = "https://www.w3schools.com/", Token = "d7z4wCjdi7PDH2JPtwcbksEGypTKJEPAvnYmWi8TpeHo8LWbuStSvPgNVE1V0rFhuvJ4U12y%2b2k9hszgzYzEPXvQMlnzzdzEDXvojzgpJEg%3d" });

            //Assert
            Assert.IsNotNull(actual);
            var actualRedirectResult = actual as RedirectResult;
            Assert.IsNotNull(actualRedirectResult);
            Assert.AreEqual("/AppError?type=AutoLoginInvalidTargetUrl", actualRedirectResult.Url);
            Assert.IsNotNull(actualSecurityLog);
            Assert.AreEqual(EventType.UnknownWebsiteAccessViaToken, actualSecurityLog.EventId);
            MockLoggingServiceProxy.VerifyAllExpectations();
        }

        /// <summary>
        /// Scenario: Test Index action when request contains invalid token. 
        /// Expectation: Result should match with expectation.
        ///</summary>
        [TestMethod]
        public void IndexWithInvalidTokenTest()
        {
            //Arrange
            SecurityLogRequest actualSecurityLog = null;
            MockLoggingServiceProxy.Expect(x => x.LogSecurityEvent(null)).IgnoreArguments().Callback(new Func<SecurityLogRequest, bool>(logRequest =>
            {
                actualSecurityLog = logRequest;
                return true;
            })).Repeat.Once();

            //Act
            var actual = _target.Index(new AutoLoginRequest { TargetUrl = "https://localhost/liweb/userprofile", Token = "d7z4wCjdi7PDHJPtwcbksEGypTKJEPAvnYmWi8TpeHo8LWbuStSvPgNVE1V0rFhuvJ4U12y%2b2k9hszgzYzEPXvQMlnzzdzEDXvojzgpJEg%3d" });

            //Assert
            Assert.IsNotNull(actual);
            var actualRedirectResult = actual as RedirectResult;
            Assert.IsNotNull(actualRedirectResult);
            Assert.AreEqual("/AppError?type=AutoLoginInvalidToken", actualRedirectResult.Url);
            Assert.IsNotNull(actualSecurityLog);
            Assert.AreEqual(EventType.InvalidAutoLoginToken, actualSecurityLog.EventId);
        }

        /// <summary>
        /// Scenario: Test Index action when user already logged in to application. 
        /// Expectation: Result should match with expectation.
        ///</summary>
        [TestMethod]
        public void IndexWhenUserAlreadyLoggedInTest()
        {
            //Arrange
            SessionManager.UserId = 114907;
            SessionManager.SessionFixationToken = "FC85D7EEC78C463F6DCFCB6BDC7AC7729E5ACF66";
            CookieManager.AddSessionFixationToken("FC85D7EEC78C463F6DCFCB6BDC7AC7729E5ACF66");

            //Act
            var actual = _target.Index(new AutoLoginRequest { TargetUrl = "https://localhost/liweb/userprofile", Token = "d7z4wCjdi7PDH2JPtwcbksEGypTKJEPAvnYmWi8TpeHo8LWbuStSvPgNVE1V0rFhuvJ4U12y%2b2k9hszgzYzEPXvQMlnzzdzEDXvojzgpJEg%3d" });

            //Assert
            Assert.IsNotNull(actual);
            var actualRedirectResult = actual as RedirectResult;
            Assert.IsNotNull(actualRedirectResult);
            Assert.AreEqual("https://localhost/liweb/userprofile", actualRedirectResult.Url);
            ResetUserSession();
        }

        /// <summary>
        /// Scenario: Test Index action when company restricted to auto login via token. 
        /// Expectation: Result should match with expectation.
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1726:UsePreferredTerms", MessageId = "Login")]
        [TestMethod]
        public void IndexWhenCompanyRestrictedAutoLoginViaTokenTest()
        {
            //Arrange
            SecurityLogRequest actualSecurityLog = null;
            const int autoLoginTimeoutToAccessApplication = 360;
            var request = new AutoLoginRequest { TargetUrl = "https://localhost/liweb/userprofile", Token = AutoLogOnTokenGenerator.GetToken(new AutoLogOnToken { UserId = 114907, ExpiredOn = DateTime.Now.AddMinutes(autoLoginTimeoutToAccessApplication) }) };
            MockAutoLoginTokenServiceProxy.Expect(x => x.VerifyAndUpdateFirstLogOn(114907)).Return(new AutoLogOnResponse { Status = ResponseStatus.NotFound });
            MockLoggingServiceProxy.Expect(x => x.LogSecurityEvent(null)).IgnoreArguments().Callback(new Func<SecurityLogRequest, bool>(logRequest =>
            {
                actualSecurityLog = logRequest;
                return true;
            })).Repeat.Once();

            //Act
            var actual = _target.Index(request);

            //Assert
            Assert.IsNotNull(actual);
            var actualRedirectResult = actual as RedirectResult;
            Assert.IsNotNull(actualRedirectResult);
            Assert.AreEqual("/AppError?type=UnauthorizedAttemptOfAutoLoginRequest", actualRedirectResult.Url);
            Assert.IsNotNull(actualSecurityLog);
            Assert.AreEqual(EventType.UnauthorizedAttemptOfAutoLogin, actualSecurityLog.EventId);
        }

        /// <summary>
        /// Scenario: Test Index action when user token expired. 
        /// Expectation: Result should match with expectation.
        ///</summary>
        [TestMethod]
        public void IndexWhenTokenExpiredTest()
        {
            //Arrange
            SecurityLogRequest actualSecurityLog = null;
            const int autoLoginTimeoutToAccessApplication = -15;
            var request = new AutoLoginRequest { TargetUrl = "https://localhost/liweb/userprofile", Token = AutoLogOnTokenGenerator.GetToken(new AutoLogOnToken { UserId = 114907, ExpiredOn = DateTime.Now.AddMinutes(autoLoginTimeoutToAccessApplication) }) };
            MockLoggingServiceProxy.Expect(x => x.LogSecurityEvent(null)).IgnoreArguments().Callback(new Func<SecurityLogRequest, bool>(logRequest =>
            {
                actualSecurityLog = logRequest;
                return true;
            })).Repeat.Once();

            //Act
            var actual = _target.Index(request);

            //Assert
            Assert.IsNotNull(actual);
            var actualRedirectResult = actual as RedirectResult;
            Assert.IsNotNull(actualRedirectResult);
            Assert.AreEqual("/AppError?type=AutoLoginTokenExpired", actualRedirectResult.Url);
            Assert.IsNotNull(actualSecurityLog);
            Assert.AreEqual(EventType.InvalidAutoLoginToken, actualSecurityLog.EventId);
        }

        /// <summary>
        /// Scenario: Test Index action when user not logged in to application. 
        /// Expectation: Result should match with expectation.
        ///</summary>
        [TestMethod]
        public void IndexWhenUserNotLoggedInTest()
        {
            //Arrange
            SecurityLogRequest actualSecurityLog = null;
            const int autoLoginTimeoutToAccessApplication = 360;
            var request = new AutoLoginRequest{ TargetUrl = "https://localhost/liweb/userprofile", Token = AutoLogOnTokenGenerator.GetToken(new AutoLogOnToken { UserId = 114907, ExpiredOn = DateTime.Now.AddMinutes(autoLoginTimeoutToAccessApplication) }) };
            MockAutoLoginTokenServiceProxy.Expect(x => x.VerifyAndUpdateFirstLogOn(114907)).Return(new AutoLogOnResponse {EmailAddress = "admin@ms.comx", Status = ResponseStatus.Success});
            MockLoggingServiceProxy.Expect(x => x.LogSecurityEvent(null)).IgnoreArguments().Callback(new Func<SecurityLogRequest, bool>(logRequest =>
            {
                actualSecurityLog = logRequest;
                return true;
            })).Repeat.Once();

            //Act
            var actual = _target.Index(request);

            //Assert
            Assert.IsNotNull(actual);
            var actualRedirectResult = actual as RedirectResult;
            Assert.IsNotNull(actualRedirectResult);
            Assert.AreEqual("/?returnurl=https%3a%2f%2flocalhost%2fliweb%2fuserprofile", actualRedirectResult.Url);
            Assert.IsNotNull(actualSecurityLog);
            Assert.AreEqual(EventType.SuccessfullyAutoLoginViaToken, actualSecurityLog.EventId);
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Resets the user session.
        /// </summary>
        private static void ResetUserSession()
        {
            SessionManager.UserId = null;
            SessionManager.SessionFixationToken = string.Empty;
            CookieManager.AddSessionFixationToken(string.Empty);
        }

        #endregion

    }
}
