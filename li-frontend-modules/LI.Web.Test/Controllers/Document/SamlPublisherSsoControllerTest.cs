using LI.Web.Controllers.Document;
using LI.Web.Core.General;
using LI.Web.Test.Common;
using LI.Web.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Rhino.Mocks;
using System;
using System.Globalization;
using System.Web.Mvc;

namespace LI.Web.Test.Controllers.Document
{
    /// <summary>
    /// Test Class for SAML publisher SSO controller 
    /// </summary>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "SSO"), System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "SAML")]
    // ReSharper disable InconsistentNaming
    [TestClass]
    public class SamlPublisherSsoControllerTest : TestBase
    // ReSharper restore InconsistentNaming
    {
        #region Member variables

        /// <summary>
        /// The target controller
        /// </summary>
        private SamlPublisherSsoController _target;

        /// <summary>
        /// The resume
        /// </summary>
        private const string Resume = "https://192.168.0.242:9031/idp/resumeSAML20/idp/SSO.ping";

        /// <summary>
        /// The sso identifier
        /// </summary>
        private const string SsoId = "125";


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
            _target = new SamlPublisherSsoController
                {
                    AuthenticationService = MockAuthenticationServiceProxy,
                    LogManager = MockLoggingManager
                };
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

        #region Method

        /// <summary>
        /// Scenario: Test Index action for already logged in user
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void IndexWithUserInSessionTest()
        {
            // Arrange
            MockAuthenticationServiceProxy.Expect(x => x.AuthenticatePublisherSso(null)).Return(TestData.AuthenticatePublisherSsoResponse).IgnoreArguments();
            SessionManager.UserId = TestUserData.UserId;
            SessionManager.UserEmailAddress = TestUserData.Email;

            //Act
            var actual = _target.Index(SsoId, Resume) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
        }

        /// <summary>
        /// Scenario: Test Index action for website user
        /// Expectation: Result should not be null.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Ipad"), TestMethod]
        public void IndexWithWebsiteUserTest()
        {
            // Arrange
            MockAuthenticationServiceProxy.Expect(x => x.AuthenticatePublisherSso(null)).Return(TestData.AuthenticatePublisherSsoResponse).IgnoreArguments();
            MockUserManagementServiceProxy.Expect(x => x.GetUserIdByEmail(null)).Return(TestUserData.UserId).IgnoreArguments();
            MockUserManagementServiceProxy.Expect(x => x.IsValidUser(TestUserData.UserId, TestUserData.Email)).Return(true);
            SessionManager.UserEmailAddress = TestUserData.Email;
            CookieManager.AddUserLogOff("N", DateTime.Now.AddDays(1));
            CookieManager.AddLogOn(DateTime.Now);
            CookieManager.AddVisitor(TestUserData.UserId.ToString(CultureInfo.InvariantCulture) + "#" + TestUserData.Email);

            //Act
            var actual = _target.Index(SsoId, Resume) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
        }

        /// <summary>
        /// Scenario: Test Index action for user cookie check 
        /// Expectation: Result should be null.
        /// </summary>
        [TestMethod]
        public void IndexWithCheckCookiesTest()
        {
            //Arrange
            MockAuthenticationServiceProxy.Expect(x => x.AuthenticatePublisherSso(null)).Return(TestData.AuthenticatePublisherSsoResponse).IgnoreArguments();
            SessionManager.UserEmailAddress = TestUserData.Email;

            //Act
            var actual = _target.Index(SsoId, Resume) as ViewResult;

            //Assert
            Assert.IsNull(actual, "Result should be null");
        }

        /// <summary>
        /// Scenario: Test Index action for null response
        /// Expectation: Result should be null.
        /// </summary>
        [TestMethod]
        public void IndexResponseNullTest()
        {
            //Arrange
            MockAuthenticationServiceProxy.Expect(x => x.AuthenticatePublisherSso(null)).Return(null).IgnoreArguments();
            MockLoggingManager.Expect(x => x.LogErrorMessage(string.Empty, MockHttpContextBase)).IgnoreArguments();
            SessionManager.UserId = TestUserData.UserId;
            SessionManager.UserEmailAddress = TestUserData.Email;

            //Act
            var actual = _target.Index(SsoId, Resume) as RedirectToRouteResult;

            //Assert
            Assert.IsNotNull(actual, "Result should be null");
            Assert.IsTrue(actual.RouteValues.ContainsValue("AppError"));
        }

        /// <summary>
        /// Scenario: Test Index action for sso user not found
        /// Expectation: Result should be null.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Sso"), TestMethod]
        public void IndexWithSsoIdNotFoundTest()
        {
            //Arrange
            MockAuthenticationServiceProxy.Expect(x => x.AuthenticatePublisherSso(TestData.AuthenticatePublisherSsoRequest)).Return(null).IgnoreArguments();
            SessionManager.UserId = TestUserData.UserId;
            SessionManager.UserEmailAddress = TestUserData.Email;

            //Act
            var actual = _target.Index("0", Resume) as RedirectToRouteResult;

            //Assert
            Assert.IsNotNull(actual, "Result should be null");
            Assert.IsTrue(actual.RouteValues.ContainsValue("AppError"));
        }

        /// <summary>
        /// Scenario: Test Index action for null resume
        /// Expectation: Result should be null.
        /// </summary>
        [TestMethod]
        public void IndexWithResumeWithNullTest()
        {
            //Arrange
            MockAuthenticationServiceProxy.Expect(x => x.AuthenticatePublisherSso(null)).Return(TestData.AuthenticatePublisherSsoResponse).IgnoreArguments();
            SessionManager.UserId = TestUserData.UserId;
            SessionManager.UserEmailAddress = TestUserData.Email;

            //Act
            var actual = _target.Index(SsoId, string.Empty) as RedirectToRouteResult;

            //Assert
            Assert.IsNotNull(actual, "Result should be null");
            Assert.IsTrue(actual.RouteValues.ContainsValue("AppError"));
        }

        /// <summary>
        /// Scenario: Test Index action for unknown user id
        /// Expectation: Result should be null.
        /// </summary>
        [TestMethod]
        public void IndexWithUserIdNotFoundTest()
        {
            //Arrange
            MockAuthenticationServiceProxy.Expect(x => x.AuthenticatePublisherSso(TestData.AuthenticatePublisherSsoRequest)).Return(null).IgnoreArguments();
            SessionManager.UserEmailAddress = TestUserData.Email;

            //Act
            var actual = _target.Index(SsoId, Resume) as RedirectToRouteResult;

            //Assert
            Assert.IsNotNull(actual, "Result should be null");
            Assert.IsTrue(actual.RouteValues.ContainsValue("Home"));
        }

        /// <summary>
        /// Scenario: Test Index action with out http in resume 
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void IndexWithResumeWithoutHttpTest()
        {
            //Arrange
            MockAuthenticationServiceProxy.Expect(x => x.AuthenticatePublisherSso(null)).Return(TestData.AuthenticatePublisherSsoResponse).IgnoreArguments();
            SessionManager.UserId = TestUserData.UserId;
            SessionManager.UserEmailAddress = TestUserData.Email;
            const string resume = "/idp/resumeSAML20/idp/SSO.ping";

            //Act
            var actual = _target.Index(SsoId, resume) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
        }

        #endregion
    }
}

