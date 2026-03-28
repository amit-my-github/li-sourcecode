using LI.Core.Common.Constants;
using LI.Model.BusinessModel.User;
using LI.Web.Controllers.User;
using LI.Web.Core.General;
using LI.Web.Core.General.WebConstants;
using LI.Web.Core.General.WebEnums;
using LI.Web.Core.Resources;
using LI.Web.Test.Common;
using LI.Web.Test.TestConfiguration;
using LI.Web.ViewModel;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Rhino.Mocks;
using System;
using System.Web.Mvc;

namespace LI.Web.Test.Controllers.User
{
    /// <summary>
    /// Test class for Registration controller
    /// </summary>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1001:TypesThatOwnDisposableFieldsShouldBeDisposable")]
    [TestClass]
    public class RegistrationControllerTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target controller
        /// </summary>
        private RegistrationController _target;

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
            _target = new RegistrationController
            {
                WebContentService = MockWebContentServiceProxy,
                UserManagementService = MockUserManagementServiceProxy,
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
        /// Scenario: Test Index action
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void IndexTest()
        {
            // Arrange
            var response = TestData.GetRegistrationContent;
            MockWebContentServiceProxy.Expect(x => x.GetWebContentByKey(null)).Return(response).IgnoreArguments();
            MockAuthenticationServiceProxy.Expect(x => x.CheckSsoConfiguration(null)).Return(ResponseStatus.Failure).IgnoreArguments();

            // Act
            var actual = _target.Index(string.Empty, string.Empty) as ViewResult;

            // Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as RegistrationViewModel;
            Assert.IsNotNull(viewModel, "Model should not be null");
            Assert.AreEqual(response, actual.ViewData[GeneralViewDataKeyName.RegistrationContentMessageKey], "Invalid Registration Content");
            Assert.IsFalse(viewModel.IsRegistrationProcessed, "Invalid IsRegistrationProcessed");
        }

        /// <summary>
        /// Scenario: Test Index action with already logged in user
        /// Expectation: User should redirected to personal home page
        /// </summary>
        [TestMethod]
        public void IndexWithSessionUserIdTest()
        {
            // Arrange
            const string expectedUrl = "~/personalhome";
            var response = TestData.GetRegistrationContent;
            MockWebContentServiceProxy.Expect(x => x.GetWebContentByKey(null)).Return(response).IgnoreArguments();
            SessionManager.UserId = TestUserData.UserId;

            // Act
            var actual = _target.Index(string.Empty, string.Empty) as RedirectResult;

            // Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsNotNull(actual.Url, "Result should not be null");
            Assert.AreEqual(expectedUrl, actual.Url, "Redirect url not match");
        }

        /// <summary>
        /// Scenario: Test Index action for user whose company configured for ip sso
        /// Expectation: User should redirected to login page
        /// </summary>
        [TestMethod]
        public void IndexForSsoEnabledCompany()
        {
            // Arrange
            const string expectedUrl = "~/";
            var response = TestData.GetRegistrationContent;
            MockWebContentServiceProxy.Expect(x => x.GetWebContentByKey(null)).Return(response).IgnoreArguments();
            MockAuthenticationServiceProxy.Expect(x => x.CheckSsoConfiguration(null)).Return(ResponseStatus.Success).IgnoreArguments();

            // Act
            var actual = _target.Index(string.Empty, string.Empty) as RedirectResult;

            // Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsNotNull(actual.Url, "Result should not be null");
            Assert.AreEqual(expectedUrl, actual.Url, "Redirect url not match");
        }

        /// <summary>
        /// Scenario: Test Index action for user whose company configured for ip sso and with ssoTest mode
        /// Expectation: User should redirected to login page with ssoTest querystring
        /// </summary>
        [TestMethod]
        public void IndexForSsoEnabledCompanyWithSsoTestMode()
        {
            // Arrange
            const string ssoTest = "1";
            const string expectedUrl = "~/?" + GeneralQueryStringKey.HomeSsoTest + "=1";
            var response = TestData.GetRegistrationContent;
            MockWebContentServiceProxy.Expect(x => x.GetWebContentByKey(null)).Return(response).IgnoreArguments();
            MockAuthenticationServiceProxy.Expect(x => x.CheckSsoConfiguration(null)).Return(ResponseStatus.Success).IgnoreArguments();

            // Act
            var actual = _target.Index(string.Empty, ssoTest) as RedirectResult;

            // Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsNotNull(actual.Url, "Result should not be null");
            Assert.AreEqual(expectedUrl, actual.Url, "Redirect url not match");
        }

        /// <summary>
        /// Scenario: Test Index post action for already exist email 
        /// Expectation: Method should return message for already exist email 
        /// </summary>
        [TestMethod]
        public void IndexPostForEmailExistTest()
        {
            // Arrange
            var response = TestData.GetRegistrationContentKeys.ToString();
            MockWebContentServiceProxy.Expect(x => x.GetWebContentByKey(null)).Return(response).IgnoreArguments();
            MockUserManagementServiceProxy.Expect(x => x.RegisterUser(null)).Return(ResponseStatus.EmailAlreadyExist).IgnoreArguments();

            // Act
            var actual = _target.Index(TestData.GetRegistrationData(true)) as ViewResult;


            // Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as RegistrationViewModel;
            Assert.IsNotNull(viewModel, "Model should not be null");
            Assert.IsFalse(viewModel.IsRegistrationProcessed, "Invalid IsRegistrationProcessed");
            Assert.IsNotNull(viewModel.PublicActionMessage, "PublicActionMessage Model should not be null");
            Assert.AreEqual(TextResources.RegistrationDeniedMessage, viewModel.PublicActionMessage.MessageMain, "Invalid sub Message");
            Assert.AreEqual(string.Empty, viewModel.PublicActionMessage.MessageSub, "Invalid sub Message");
            Assert.AreEqual(MessageType.Error, viewModel.PublicActionMessage.MessageType, "Invalid Message Type");
        }

        /// <summary>
        /// Scenario: Test Index post action for successful attempt
        /// Expectation: Method should return message for success
        /// </summary>
        [TestMethod]
        public void IndexPostForSuccessTest()
        {
            // Arrange
            var expectedConfirmRegistrationUrl = string.Concat(WebsiteUrlManager.WebsiteBaseAddress, "ConfirmRegistration?{0}");
            var actualConfirmRegistrationUrl = string.Empty;
            var response = TestData.GetRegistrationContentKeys;
            MockWebContentServiceProxy.Expect(x => x.GetWebContentByKeys(null)).Return(response).IgnoreArguments();
            MockUserManagementServiceProxy.Expect(x => x.RegisterUser(null)).IgnoreArguments().Callback(new Func<RegistrationRequest, bool>(registrationRequest =>
            {
                actualConfirmRegistrationUrl = registrationRequest.Url;
                return true;
            })).Return(ResponseStatus.Success);

            // Act
            var actual = _target.Index(TestData.GetRegistrationData(true)) as ViewResult;

            // Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as RegistrationViewModel;
            Assert.IsNotNull(viewModel, "Model should not be null");
            Assert.IsTrue(viewModel.IsRegistrationProcessed, "IsRegistrationProcessed is not set properly");
            Assert.AreEqual(TextResources.RegistrationProcessed, viewModel.PublicActionMessage.MessageMain, "Invalid Main Message");
            Assert.AreEqual(string.Empty, viewModel.PublicActionMessage.MessageSub, "Invalid sub Message");
            Assert.AreEqual(expectedConfirmRegistrationUrl, actualConfirmRegistrationUrl);
            Assert.AreEqual(MessageType.Success, viewModel.PublicActionMessage.MessageType, "Invalid Message Type");
        }

        /// <summary>
        /// Scenario: Test Index post action for invalid 
        /// Expectation: Method should return message for invalid attempt
        /// </summary>
        [TestMethod]
        public void IndexPostForInvalidTest()
        {
            // Arrange
            MockWebContentServiceProxy.Expect(x => x.GetWebContentByKey(null)).Return(TestData.GetRegistrationData(true).ToString()).IgnoreArguments();
            MockUserManagementServiceProxy.Expect(x => x.RegisterUser(null)).Return(ResponseStatus.Invalid).IgnoreArguments();

            // Act
            var actual = _target.Index(TestData.GetRegistrationData(false)) as ViewResult;

            // Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as RegistrationViewModel;
            Assert.IsNotNull(viewModel, "Model should not be null");
            Assert.IsFalse(viewModel.IsRegistrationProcessed, "Invalid IsRegistrationProcessed");
            Assert.AreEqual(TextResources.RegistrationDeniedMessage, viewModel.PublicActionMessage.MessageMain, "Invalid Main Message");
            Assert.AreEqual(string.Empty, viewModel.PublicActionMessage.MessageSub, "Invalid sub Message");
            Assert.AreEqual(MessageType.Error, viewModel.PublicActionMessage.MessageType, "Invalid Message Type");
        }

        /// <summary>
        /// Scenario: Test Index post action for invalid contract date test. 
        /// Expectation: Method should return message for invalid contract date test.
        /// </summary>
        [TestMethod]
        public void IndexPostForInvalidContractDateTest()
        {
            // Arrange
            MockWebContentServiceProxy.Expect(x => x.GetWebContentByKey(null)).Return(TestData.GetRegistrationContentKeys.ToString()).IgnoreArguments();
            MockUserManagementServiceProxy.Expect(x => x.RegisterUser(null)).Return(ResponseStatus.InvalidContractDate).IgnoreArguments();

            // Act
            var actual = _target.Index(TestData.GetRegistrationData(false)) as ViewResult;

            // Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as RegistrationViewModel;
            Assert.IsNotNull(viewModel, "Model should not be null");
            Assert.IsFalse(viewModel.IsRegistrationProcessed, "Invalid IsRegistrationProcessed");
            Assert.AreEqual(TextResources.RegistrationDeniedMessage, viewModel.PublicActionMessage.MessageMain, "Invalid Main Message");
            Assert.AreEqual(string.Empty, viewModel.PublicActionMessage.MessageSub, "Invalid sub Message");
            Assert.AreEqual(MessageType.Error, viewModel.PublicActionMessage.MessageType, "Invalid Message Type");
        }

        /// <summary>
        /// Scenario: Test Index post action for invalid captcha test.
        /// Expectation: Method should return message for invalid captcha test.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Captcha")]
        [TestMethod]
        public void IndexPostForInvalidCaptchaTest()
        {
            // Arrange
            MockWebContentServiceProxy.Expect(x => x.GetWebContentByKey(null)).Return(TestData.GetRegistrationData(true).ToString()).IgnoreArguments();
            _target.TempData[GeneralTempDataKeyName.RegistrationCaptchaCode] = "AB6FGG";

            // Act
            var actual = _target.Index(TestData.GetRegistrationData(false)) as ViewResult;

            // Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as RegistrationViewModel;
            Assert.IsNotNull(viewModel, "Model should not be null");
            Assert.IsTrue(actual.ViewData.ModelState.ContainsKey(ModelStateErrorKey.InvalidCaptcha), "Captcha code should be invalid");
        }

        /// <summary>
        /// Scenario: Test Index post action for insensitive captcha test.
        /// Expectation: Method should return message for invalid captcha test.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Captcha")]
        [TestMethod]
        public void IndexPostForInsensitiveCaptchaTest()
        {
            // Arrange
            MockWebContentServiceProxy.Expect(x => x.GetWebContentByKey(null)).Return(TestData.GetRegistrationData(true).ToString()).IgnoreArguments();
            _target.TempData[GeneralTempDataKeyName.RegistrationCaptchaCode] = "yh7UJ";

            // Act
            var actual = _target.Index(TestData.GetRegistrationData(false)) as ViewResult;

            // Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as RegistrationViewModel;
            Assert.IsNotNull(viewModel, "Model should not be null");
            Assert.IsTrue(actual.ViewData.ModelState.ContainsKey(ModelStateErrorKey.InvalidCaptcha), "Captcha code should be invalid");
        }

        /// <summary>
        /// Scenario: Test Index post action for invalid model state.
        /// Expectation: ModelState should be false 
        /// </summary>
        [TestMethod]
        public void IndexPostMethodStateErrorTest()
        {
            // Arrange
            MockWebContentServiceProxy.Expect(x => x.GetWebContentByKey(null)).Return(TestData.GetRegistrationData(true).ToString()).IgnoreArguments();
            MockUserManagementServiceProxy.Expect(x => x.RegisterUser(null)).Return(ResponseStatus.EmailAlreadyExist).IgnoreArguments();
            ValidateModel(_target, TestData.RegistrationInvalidData);

            // Act
            var actual = _target.Index(TestData.GetRegistrationData(false)) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsFalse(actual.ViewData.ModelState.IsValid, "Invalid ModelState");
            Assert.IsTrue(actual.ViewData.ModelState.Keys.Count == 2, "Invalid ModelState");
        }

        /// <summary>
        /// Scenario: Test Index post action for sso company. 
        /// Expectation: Result should not be null and redirect to "~/".
        /// </summary>
        [TestMethod]
        public void IndexPostForSsoCompanyTest()
        {
            // Arrange
            MockWebContentServiceProxy.Expect(x => x.GetWebContentByKey(null)).Return(TestData.GetRegistrationContentKeys.ToString()).IgnoreArguments();
            MockUserManagementServiceProxy.Expect(x => x.RegisterUser(null)).Return(ResponseStatus.SsoCompany).IgnoreArguments();

            // Act
            var actual = _target.Index(TestData.GetRegistrationData(false)) as RedirectResult;

            // Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual("~/", actual.Url);
        }

        #endregion
    }
}
