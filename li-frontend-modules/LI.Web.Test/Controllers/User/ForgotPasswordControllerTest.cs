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
    /// Test class for Forgot password controller 
    /// </summary>
    [TestClass]
    public class ForgotPasswordControllerTest : TestBase
    {
        #region Member variables

        /// <summary>
        ///  The target controller
        /// </summary>
        private ForgotPasswordController _target;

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
            _target = new ForgotPasswordController
            {
                UserSettingService = MockUserSettingServiceProxy,
                WebContentService = MockWebContentServiceProxy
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
        /// Scenario: Test Index action. 
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void IndexTest()
        {
            //Arrange
            MockWebContentServiceProxy.Expect(x => x.GetWebContentByKey(null)).Return(TestData.ForgotPasswordContentMessage).IgnoreArguments();

            // Act
            var actual = _target.Index() as ViewResult;

            // Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as ForgotPasswordViewModel;
            Assert.IsNotNull(viewModel, "View Model should not be null");
            Assert.AreEqual(TestData.ForgotPasswordContentMessage, actual.ViewData[GeneralViewDataKeyName.ForgotPasswordContentMessageKey], "Invalid forgot password content");
        }

        /// <summary>
        /// Scenario: Test Index post action. 
        /// Expectation: Result should not be null and method should return message for successful Submission  
        /// </summary>
        [TestMethod]
        public void IndexPostMethodTest()
        {
            //Arrange
            var expectedForgotPasswordUrl = string.Concat(WebsiteUrlManager.WebsiteBaseAddress, "GeneratePassword");
            var actualForgotPasswordUrl = string.Empty;
            MockUserSettingServiceProxy.Expect(x => x.GetPassword(null)).IgnoreArguments().Callback(new Func<ForgotPasswordRequest, bool>(forgotPasswordRequest =>
            {
                actualForgotPasswordUrl = forgotPasswordRequest.BaseUrl;
                return true;
            })).Return(TestData.ForgotPasswordResponseValid);
            MockWebContentServiceProxy.Expect(x => x.GetWebContentByKey(null)).Return(TestData.ForgotPasswordContentMessage).IgnoreArguments();

            // Act 
            var actual = _target.Index(TestData.ForgotPasswordViewModelTestData) as ViewResult;

            // Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as ForgotPasswordViewModel;
            Assert.IsNotNull(viewModel, "View Model should not be null");
            Assert.AreEqual(TextResources.ForgotPasswordSuccessfulSubmissionMain, viewModel.PublicActionMessage.MessageMain, "Invalid Main Message");
            Assert.AreEqual(TextResources.ForgotPasswordSuccessfulSubmissionSub, viewModel.PublicActionMessage.MessageSub, "Invalid sub Message");
            Assert.AreEqual(expectedForgotPasswordUrl, actualForgotPasswordUrl);
        }

        /// <summary>
        /// Scenario: Test Index post action. 
        /// Expectation: Result should not be null and method should return message for deactivated account Submission  
        /// </summary>
        [TestMethod]
        public void IndexPostMethodDeactivateAccountTest()
        {
            //Arrange
            MockUserSettingServiceProxy.Expect(x => x.GetPassword(null)).IgnoreArguments().Return(TestData.ForgotPasswordResponseDeactivated);
            MockWebContentServiceProxy.Expect(x => x.GetWebContentByKey(null)).Return(TestData.ForgotPasswordContentMessage).IgnoreArguments();

            // Act 
            var actual = _target.Index(TestData.ForgotPasswordViewModelTestData) as ViewResult;

            // Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as ForgotPasswordViewModel;
            Assert.IsNotNull(viewModel, "View Model should not be null");
            Assert.AreEqual(TextResources.ForgotPasswordDeactivateAccountMain, viewModel.PublicActionMessage.MessageMain);
            Assert.AreEqual(TextResources.ForgotPasswordDeactivateAccountSub, viewModel.PublicActionMessage.MessageSub);
        }

        /// <summary>
        /// Scenario: Test Index post action for invalid data
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void IndexPostMethodWithInvalidDataTest()
        {
            //Arrange
            MockWebContentServiceProxy.Expect(x => x.GetWebContentByKey(null)).Return(TestData.ForgotPasswordContentMessage).IgnoreArguments();
            ValidateModel(_target, TestData.ForgotPasswordViewModelWithInvalidTestData);

            // Act 
            var actual = _target.Index(TestData.ForgotPasswordViewModelWithInvalidTestData) as ViewResult;

            // Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsFalse(actual.ViewData.ModelState.IsValid, "Invalid ModelState");
            Assert.IsTrue(actual.ViewData.ModelState.Keys.Count == 1, "Invalid ModelState keys count");
            var viewModel = actual.Model as ForgotPasswordViewModel;
            Assert.IsNotNull(viewModel, "View Model should not be null");
            Assert.AreEqual("", viewModel.Email, "Invalid Email Id");
            Assert.AreEqual(TestData.ForgotPasswordContentMessage, actual.ViewData[GeneralViewDataKeyName.ForgotPasswordContentMessageKey], "Invalid forgot password content");
        }

        /// <summary>
        /// Scenario: Test Index action for sso user. 
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void IndexForSsoUserTest()
        {
            //Arrange
            SessionManager.IsSsoLogOn = true;
            SessionManager.UserEmailAddress = TestUserData.Email;

            // Act
            var actual = _target.Index() as PartialViewResult;

            // Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as ForgotPasswordViewModel;
            Assert.IsNotNull(viewModel, "View Model should not be null");
            Assert.AreEqual(TestUserData.Email, viewModel.Email, "Invalid Email Id");
            Assert.AreEqual(MessageType.Warning, viewModel.FrontEndActionMessageViewModel.MessageType, "MessageType is not warning");
        }

        /// <summary>
        /// Scenario: Test Index post action for sso user. 
        /// Expectation: Result should not be null and method should return message for email sent.
        /// </summary>
        [TestMethod]
        public void IndexPostForSsoUserTest()
        {
            //Arrange
            SessionManager.IsSsoLogOn = true;
            MockUserSettingServiceProxy.Expect(x => x.GetPassword(null)).IgnoreArguments().Return(TestData.ForgotPasswordResponseValid);

            // Act 
            var actual = _target.Index(TestData.ForgotPasswordViewModelSsoTestData) as PartialViewResult;

            // Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as ForgotPasswordViewModel;
            Assert.IsNotNull(viewModel, "View Model should not be null");
            Assert.IsNull(viewModel.Captcha, "Captcha should be null");
            Assert.AreEqual(TestUserData.Email, viewModel.Email, "Invalid Email Id");
            Assert.AreEqual(MessageType.Success, viewModel.FrontEndActionMessageViewModel.MessageType, "Message is not success");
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
            MockUserSettingServiceProxy.Expect(x => x.GetPassword(null)).IgnoreArguments().Return(TestData.ForgotPasswordResponseValid);
            _target.TempData[GeneralTempDataKeyName.ForgotPasswordCaptchaCode] = "AB6FGG";

            // Act
            var actual = _target.Index(TestData.ForgotPasswordViewModelTestData) as ViewResult;

            // Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as ForgotPasswordViewModel;
            Assert.IsNotNull(viewModel, "Model should not be null");
            Assert.IsTrue(actual.ViewData.ModelState.ContainsKey(ModelStateErrorKey.InvalidCaptcha), "Captcha code should be invalid");
        }

        /// <summary>
        /// Scenario: Test Index post action for insensitive captcha test.
        /// Expectation: Method should return message for invalid captcha test.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Captcha")]
        [TestMethod]
        public void IndexPostForCaseInsensitiveCaptchaTest()
        {
            // Arrange
            MockUserSettingServiceProxy.Expect(x => x.GetPassword(null)).IgnoreArguments().Return(TestData.ForgotPasswordResponseValid);
            _target.TempData[GeneralTempDataKeyName.ForgotPasswordCaptchaCode] = "YH7UJ";
            var forgotPasswordViewModel = TestData.ForgotPasswordViewModelTestData;
            forgotPasswordViewModel.Captcha.CaptchaCode = "yh7ju";

            // Act
            var actual = _target.Index(forgotPasswordViewModel) as ViewResult;

            // Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as ForgotPasswordViewModel;
            Assert.IsNotNull(viewModel, "Model should not be null");
            Assert.IsTrue(actual.ViewData.ModelState.ContainsKey(ModelStateErrorKey.InvalidCaptcha), "Captcha code should be invalid");
        }

        /// <summary>
        /// Scenario: Test Index post action for invalid data for sso user.
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void IndexPostForSsoUserWithInvalidDataTest()
        {
            //Arrange
            SessionManager.IsSsoLogOn = true;
            ValidateModel(_target, TestData.ForgotPasswordViewModelWithInvalidTestData);

            // Act 
            var actual = _target.Index(TestData.ForgotPasswordViewModelWithInvalidTestData) as PartialViewResult;

            // Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsFalse(actual.ViewData.ModelState.IsValid, "Invalid ModelState");
            Assert.IsTrue(actual.ViewData.ModelState.Keys.Count == 1, "Invalid ModelState keys count");
            var viewModel = actual.Model as ForgotPasswordViewModel;
            Assert.IsNotNull(viewModel, "View Model should not be null");
            Assert.AreEqual(string.Empty, viewModel.Email, "Invalid Email Id");
        }

        #endregion

    }
}
