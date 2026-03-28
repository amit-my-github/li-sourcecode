using LI.Web.Controllers.Common;
using LI.Web.Core.General.WebConstants;
using LI.Web.Core.Resources;
using LI.Web.Test.TestConfiguration;
using LI.Web.ViewModel;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Web.Mvc;

namespace LI.Web.Test.Controllers.Common
{
    /// <summary>
    /// Test class for App error controller
    /// </summary>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1001:TypesThatOwnDisposableFieldsShouldBeDisposable")]
    [TestClass]
    public class AppErrorControllerTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target controller
        /// </summary>
        private AppErrorController _target;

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
            _target = new AppErrorController();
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
        /// Scenario: Test Index action for Invalid QueryString 
        /// Expectation: Method should return message for Invalid QueryString
        /// </summary>
        [TestMethod]
        public void IndexTest()
        {
            //Arrange
            const string errorId = "8816c372-9c16-4b95-8f48-8e252b5442c4";

            // Act 
            var actual = _target.Index(GeneralQueryStringValue.InvalidQueryString, string.Empty, errorId) as ViewResult;

            // Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as AppErrorViewModel;
            Assert.IsNotNull(viewModel);
            Assert.AreEqual(TextResources.InvalidQueryStringMain, viewModel.MessageMain, "Invalid view data");
            Assert.AreEqual(TextResources.InvalidQueryStringSub, viewModel.MessageSub, "Invalid view data");
            Assert.AreEqual(errorId, viewModel.ErrorId);
        }

        /// <summary>
        /// Scenario: Test Index action for null QueryString 
        /// Expectation: Method should return message for null QueryString
        /// </summary>
        [TestMethod]
        public void IndexWithNoQueryStringTest()
        {
            //Arrange
            const string errorId = "8816c372-9c16-4b95-8f48-8e252b5442d4";

            // Act 
            var actual = _target.Index(string.Empty, string.Empty, errorId) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as AppErrorViewModel;
            Assert.IsNotNull(viewModel);
            Assert.AreEqual(TextResources.ErrorPageTitle, viewModel.MessageMain, "Invalid view data");
            Assert.AreEqual(true, viewModel.ShowHomepageLink, "Invalid view data");

        }

        /// <summary>
        /// Scenario: Test Index action for sso mandatory field missing
        /// Expectation: Method should return message for sso mandatory field missing 
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Sso")]
        [TestMethod]
        public void IndexSsoMandatoryFieldMissingTest()
        {
            //Arrange
            const string errorId = "5616c372-9c16-4b95-8f48-8e252b5442d4";

            // Act 
            var actual = _target.Index(GeneralQueryStringValue.HomeSsoMandatoryFieldMissing, string.Empty, errorId) as ViewResult;

            // Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as AppErrorViewModel;
            Assert.IsNotNull(viewModel);
            Assert.AreEqual(TextResources.HomeSsoMandatoryFieldsMissingMain, viewModel.MessageMain, "Invalid view data");
            Assert.AreEqual(TextResources.HomeSsoMandatoryFieldsMissingSub, viewModel.MessageSub, "Invalid view data");
        }

        /// <summary>
        /// Scenario: Test Index action for sso invalid company code
        /// Expectation: Method should return message for sso invalid company code
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Sso")]
        [TestMethod]
        public void IndexSsoInvalidCompanyCodeTest()
        {
            //Arrange
            const string errorId = "5687d372-9c16-4b95-8f48-8e252b5442d4";

            // Act 
            var actual = _target.Index(GeneralQueryStringValue.HomeSsoInvalidCompanyCode, string.Empty, errorId) as ViewResult;

            // Assert
            Assert.IsNotNull(actual, "Result should not be null");

            var viewModel = actual.Model as AppErrorViewModel;
            Assert.IsNotNull(viewModel);
            Assert.AreEqual(TextResources.HomeSsoInvalidCompanyCodeMain, viewModel.MessageMain, "Invalid view data");
            Assert.AreEqual(TextResources.HomeSsoInvalidCompanyCodeSub, viewModel.MessageSub, "Invalid view data");
        }

        /// <summary>
        /// Scenario: Test Index action for sso logon error
        /// Expectation: Method should return message for sso logon error 
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Sso")]
        [TestMethod]
        public void IndexSsoLogOnErrorTest()
        {
            //Arrange
            const string errorId = "5687d372-9c16-4b95-8f48-8e252b5662d4";

            // Act 
            var actual = _target.Index(GeneralQueryStringValue.HomeSsoLogOnError, string.Empty, errorId) as ViewResult;

            // Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as AppErrorViewModel;
            Assert.IsNotNull(viewModel);
            Assert.AreEqual(TextResources.HomeSsoLogOnErrorMain, viewModel.MessageMain, "Invalid view data");
            Assert.AreEqual(TextResources.HomeSsoLogOnErrorMain, viewModel.MessageSub, "Invalid view data");
        }

        /// <summary>
        /// Scenario: Test Index action for saml publisher access denied sso error 
        /// Expectation: Method should return message for saml publisher access denied sso error
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Sso"), TestMethod]
        public void IndexSsoAccessDeniedErrorTest()
        {
            //Arrange
            const string errorId = "5687d372-9c16-4b95-8f48-7e252b5662d4";

            // Act 
            var actual = _target.Index(GeneralQueryStringValue.HomeSsoLogOnError, GeneralQueryStringValue.HomeSsoAccessDeniedError, errorId) as ViewResult;

            // Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as AppErrorViewModel;
            Assert.IsNotNull(viewModel);
            Assert.AreEqual(TextResources.AccessDenied, viewModel.MessageMain, "Invalid view data");
            Assert.AreEqual(TextResources.AccessDenied, viewModel.MessageSub, "Invalid view data");
        }

        /// <summary>
        /// Scenario: Test Index action for saml publisher invalid employee sso error 
        /// Expectation: Method should return message for saml publisher invalid employee sso error
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Sso"), TestMethod]
        public void IndexSsoAccessInvalidEmployeeErrorTest()
        {
            //Arrange
            const string errorId = "5687d372-9c16-4b95-8f48-7e252b6992d4";

            // Act 
            var actual = _target.Index(GeneralQueryStringValue.HomeSsoLogOnError, GeneralQueryStringValue.HomeSsoInvalidEmployeeError, errorId) as ViewResult;

            // Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as AppErrorViewModel;
            Assert.IsNotNull(viewModel);
            Assert.AreEqual(TextResources.HomeSsoInvalidEmployeeErrorMain, viewModel.MessageMain, "Invalid view data");
            Assert.AreEqual(TextResources.HomeSsoInvalidEmployeeErrorSub, viewModel.MessageSub, "Invalid view data");
        }

        /// <summary>
        /// Scenario: Test Index action for sso unknown company
        /// Expectation: Method should return message for sso unknown company 
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Sso"), TestMethod]
        public void IndexSsoUnknownCompanyTest()
        {
            //Arrange
            const string errorId = "5687d372-9c16-4b95-8f48-7e992b6992d4";

            // Act 
            var actual = _target.Index(GeneralQueryStringValue.SsoUnknownCompany, string.Empty, errorId) as ViewResult;

            // Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as AppErrorViewModel;
            Assert.IsNotNull(viewModel);
            Assert.AreEqual(TextResources.HomeSsoUnknownCompanyMain, viewModel.MessageMain, "Invalid view data");
            Assert.AreEqual(TextResources.HomeSsoUnknownCompanySub, viewModel.MessageSub, "Invalid view data");
        }

        /// <summary>
        /// Scenario: Test Index action for saml publisher sso error 
        /// Expectation: Method should return message for saml publisher sso error
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Sso"), TestMethod]
        public void IndexSamlPublisherSsoErrorTest()
        {
            //Arrange
            const string errorId = "5687d372-9c16-4b95-8f48-7e992o9992d4";

            // Act 
            var actual = _target.Index(GeneralQueryStringValue.SamlPublisherSsoError, string.Empty, errorId) as ViewResult;

            // Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as AppErrorViewModel;
            Assert.IsNotNull(viewModel);
            Assert.AreEqual(TextResources.SamlPublisherSsoPublisherSamlSsoErrorMain, viewModel.MessageMain, "Invalid view data");
            Assert.AreEqual(TextResources.SamlPublisherSsoPublisherSamlSsoErrorSub, viewModel.MessageSub, "Invalid view data");
        }
        
        /// <summary>
        /// Scenario: Test Index action for invalid permalink url 
        /// Expectation: Method should return message for invalid permalink url 
        /// </summary>
        [TestMethod]
        public void IndexInvalidPermalinkUrlTest()
        {
            //Arrange
            const string errorId = "5687d372-9c16-9p95-8f48-7e992o5682d4";

            // Act 
            var actual = _target.Index(GeneralQueryStringValue.InvalidPermalinkUrl, string.Empty, errorId) as ViewResult;

            // Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as AppErrorViewModel;
            Assert.IsNotNull(viewModel);
            Assert.AreEqual(TextResources.PermalinkInvalidUrlErrorMain, viewModel.MessageMain, "Invalid view data");
            Assert.AreEqual(TextResources.PermalinkInvalidUrlErrorSub, viewModel.MessageSub, "Invalid view data");
        }

        /// <summary>
        /// Scenario: Test Index action for not found or noAccess
        /// Expectation: Method should return message for not found or noAccess
        /// </summary>
        [TestMethod]
        public void IndexNotFoundOrNoAccessTest()
        {
            //Arrange
            const string errorId = "5665l372-9c16-9p95-8f48-7e992o5682d4";

            // Act 
            var actual = _target.Index(GeneralQueryStringValue.NotFoundOrNoAccess, string.Empty, errorId) as ViewResult;

            // Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as AppErrorViewModel;
            Assert.IsNotNull(viewModel);
            Assert.AreEqual(TextResources.DocumentNotFoundOrNoAccessErrorMain, viewModel.MessageMain, "Invalid view data");
            Assert.AreEqual(TextResources.DocumentNotFoundOrNoAccessErrorSub, viewModel.MessageSub, "Invalid view data");
        }

        /// <summary>
        /// Scenario: Test Index action for replay alert data unavailable
        /// Expectation: Method should return message for replay alert data unavailable
        /// </summary>
        [TestMethod]
        public void IndexReplayAlertDataUnavailableTest()
        {
            //Arrange
            const string errorId = "5665l372-9c16-9p95-8f48-7e992o5665d4";

            // Act 
            var actual = _target.Index(GeneralQueryStringValue.ReplayAlertDataUnavailable, string.Empty, errorId) as ViewResult;

            // Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as AppErrorViewModel;
            Assert.IsNotNull(viewModel);
            Assert.AreEqual(TextResources.ReplayAlertsDataUnavailableMain, viewModel.MessageMain, "Invalid view data");
            Assert.AreEqual(TextResources.ReplayAlertsDataUnavailableSub, viewModel.MessageSub, "Invalid view data");
        }

        /// <summary>
        /// Scenario: Test Index action for replay alert denied
        /// Expectation: Method should return message for replay alert denied
        /// </summary>
        [TestMethod]
        public void IndexReplayAlertDeniedTest()
        {
            //Arrange
            const string errorId = "5665l372-7p36-9p95-8f48-7e992o5665d4";

            // Act 
            var actual = _target.Index(GeneralQueryStringValue.ReplayAlertDenied, string.Empty, errorId) as ViewResult;

            // Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as AppErrorViewModel;
            Assert.IsNotNull(viewModel);
            Assert.AreEqual(TextResources.ReplayAlertsNoAccessMain, viewModel.MessageMain, "Invalid view data");
            Assert.AreEqual(TextResources.ReplayAlertsNoAccessSub, viewModel.MessageSub, "Invalid view data");
        }
        
        /// <summary>
        /// Scenario: Test Index action for no access
        /// Expectation: Method should return message for no access
        /// </summary>
        [TestMethod]
        public void IndexNoAccessTest()
        {
            //Arrange
            const string errorId = "9685l372-7p36-9p95-8f48-7e992j3265d4";

            // Act 
            var actual = _target.Index(GeneralQueryStringValue.NoAccess, string.Empty, errorId) as ViewResult;

            // Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as AppErrorViewModel;
            Assert.IsNotNull(viewModel);
            Assert.AreEqual(TextResources.NoAccess, viewModel.MessageMain, "Invalid view data");
            Assert.AreEqual(TextResources.NoAccessErrorSub, viewModel.MessageSub, "Invalid view data");
        }

        /// <summary>
        /// Scenario: Test Index action when order confirmation request is not valid
        /// Expectation: Method should return message for no access
        /// </summary>
        [TestMethod]
        public void IndexWhenOrderConfirmationInvalidRequestTest()
        {
            // Act 
            var actual = _target.Index(ErrorCode.OrderConfirmationInvalidRequest, string.Empty, string.Empty) as ViewResult;

            // Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as AppErrorViewModel;
            Assert.IsNotNull(viewModel);
            Assert.AreEqual(TextResources.InvalidOrderConfirmationRequestMainMessage, viewModel.MessageMain);
            Assert.AreEqual(TextResources.InvalidOrderConfirmationRequestDetailMessage, viewModel.MessageSub);
        }

        /// <summary>
        /// Scenario: Test Index action when order confirmation request altered before requesting.
        /// Expectation: Method should return message for no access
        /// </summary>
        [TestMethod]
        public void IndexWhenOrderConfirmationRequestedDataHasBeenAlteredTest()
        {
            // Act 
            var actual = _target.Index(ErrorCode.OrderConfirmationRequestedDataHasBeenAltered , string.Empty, string.Empty) as ViewResult;

            // Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as AppErrorViewModel;
            Assert.IsNotNull(viewModel);
            Assert.AreEqual(TextResources.UnauthenticOrderConfirmationRequestMainMessage, viewModel.MessageMain);
            Assert.AreEqual(TextResources.UnauthenticOrderConfirmationRequestDetailMessage, viewModel.MessageSub);
        }

        /// <summary>
        /// Scenario: Test Index action when alumni user try to create an account.
        /// Expectation: Method should return message for no auto account creation.
        /// </summary>
        [TestMethod]
        public void IndexWithSsoAutoCreateNotAllowedToAlumniCompanyUserTest()
        {
            // Act 
            var actual = _target.Index(ErrorCode.SsoAutoCreateNotAllowedToAlumniCompanyUser, string.Empty, string.Empty) as ViewResult;

            // Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as AppErrorViewModel;
            Assert.IsNotNull(viewModel);
            Assert.AreEqual(TextResources.SsoAutoCreateNotAllowedToAlumniCompanyUserMainMessage, viewModel.MessageMain);
            Assert.AreEqual(TextResources.SsoAutoCreateNotAllowedToAlumniCompanyUserDetailMessage, viewModel.MessageSub);
        }

        /// <summary>
        /// Scenario: Test Index action for Sso Email Domain Invalid Scenario.
        /// Expectation: Method should return message for Sso Email Domain Invalid. 
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Sso")]
        [TestMethod]
        public void IndexSsoEmailDomainInvalidTest()
        {
            //Arrange
            const string errorId = "5616c372-9c16-4b95-8f48-8e252b5442d4";

            // Act 
            var actual = _target.Index(GeneralQueryStringValue.SsoEmailDomainInvalid, string.Empty, errorId) as ViewResult;

            // Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as AppErrorViewModel;
            Assert.IsNotNull(viewModel);
            Assert.AreEqual(TextResources.SsoEmailDomainInvalidErrorMain, viewModel.MessageMain, "Invalid view data");
            Assert.AreEqual(TextResources.SsoEmailDomainInvalidErrorSub, viewModel.MessageSub, "Invalid view data");
        }

        /// <summary>
        /// Scenario: This test method is validating "AutoLoginInvalidToken" error code.
        /// Expectation: Method should return message for Auto Login Invalid Token.   
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Sso")]
        [TestMethod]
        public void IndexAutoLogOnInvalidTokenTest()
        {
            //Arrange
            const string errorId = "5616c372-9c16-4b95-8f48-8e252b5442d4";

            // Act 
            var actual = _target.Index(ErrorCode.AutoLoginInvalidToken, string.Empty, errorId) as ViewResult;

            // Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as AppErrorViewModel;
            Assert.IsNotNull(viewModel);
            Assert.AreEqual(TextResources.AutoLoginInvalidTokenMainMessage, viewModel.MessageMain, "Invalid view data");
            Assert.AreEqual(TextResources.AutoLoginInvalidTokenDetailMessage, viewModel.MessageSub, "Invalid view data");
        }

        /// <summary>
        /// Scenario: This test method is validating "AutoLoginTokenExpired" error code.
        /// Expectation: Method should return message for auto login token expired.   
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Sso")]
        [TestMethod]
        public void IndexAutoLogOnTokenExpiredTest()
        {
            //Arrange
            const string errorId = "5616c372-9c16-4b95-8f48-8e252b5442d4";

            // Act 
            var actual = _target.Index(ErrorCode.AutoLoginTokenExpired, string.Empty, errorId) as ViewResult;

            // Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as AppErrorViewModel;
            Assert.IsNotNull(viewModel);
            Assert.AreEqual(TextResources.AutoLoginTokenExpiredMainMessage, viewModel.MessageMain, "Invalid view data");
            Assert.AreEqual(TextResources.AutoLoginTokenExpiredDetailMessage, viewModel.MessageSub, "Invalid view data");
        }


        /// <summary>
        /// Scenario: This test method is validating "AutoLoginInvalidTargetUrl" error code.
        /// Expectation: Method should return message for Auto Login Invalid Target Url.   
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Sso")]
        [TestMethod]
        public void IndexAutoLogOnInvalidTargetUrlTest()
        {
            //Arrange
            const string errorId = "5616c372-9c16-4b95-8f48-8e252b5442d4";

            // Act 
            var actual = _target.Index(ErrorCode.AutoLoginInvalidTargetUrl, string.Empty, errorId) as ViewResult;

            // Assert //ErrorCode.AutoLoginInvalidTargetUrl
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as AppErrorViewModel;
            Assert.IsNotNull(viewModel);
            Assert.AreEqual(TextResources.AutoLoginInvalidTargetUrlMainMessage, viewModel.MessageMain, "Invalid view data");
            Assert.AreEqual(TextResources.AutoLoginInvalidTargetUrlDetailMessage, viewModel.MessageSub, "Invalid view data");
        }


        /// <summary>
        /// Scenario: This test method is validating "UnauthorizedAttemptOfAutoLoginRequest" error code.
        /// Expectation: Method should return message for Unauthorized Attempt Of AutoLogin.   
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Sso")]
        [TestMethod]
        public void IndexUnauthorizedAttemptOfAutoLogOnRequestTest()
        {
            //Arrange
            const string errorId = "5616c372-9c16-4b95-8f48-8e252b5442d4";

            // Act 
            var actual = _target.Index(ErrorCode.UnauthorizedAttemptOfAutoLoginRequest, string.Empty, errorId) as ViewResult;

            // Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as AppErrorViewModel;
            Assert.IsNotNull(viewModel);
            Assert.AreEqual(TextResources.UnauthorizedAutoLoginMainMessage, viewModel.MessageMain, "Invalid view data");
            Assert.AreEqual(TextResources.UnauthorizedAutoLoginDetailMessage, viewModel.MessageSub, "Invalid view data");
        }



        #endregion
    }
}
