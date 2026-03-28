using LI.Web.Controllers.User;
using LI.Web.Core.General;
using LI.Web.Core.General.WebConstants;
using LI.Web.Test.Common;
using LI.Web.Test.TestConfiguration;
using LI.Web.ViewModel;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Web.Mvc;
using Rhino.Mocks;

namespace LI.Web.Test.Controllers.User
{
    /// <summary>
    /// Test Class for Change Password Controller 
    /// </summary>
    [TestClass]
    public class ChangePasswordControllerTest : TestBase
    {
        #region Member variables

        /// <summary>
        ///  The target controller
        /// </summary>
        private ChangePasswordController _target;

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
            _target = new ChangePasswordController
                {
                    UserSettingService = MockUserSettingServiceProxy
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
        /// Scenario: Test Index action for normal user
        /// Expectation: View model should not be null
        /// </summary>
        [TestMethod]
        public void IndexWithNotPilotUserTest()
        {
            // Arrange
            MockUserSettingServiceProxy.Expect(x => x.GetUserTermsAndConditionsStatus(0)).Return(TestData.ChangePasswordResponseWithTermsNotAccepted).IgnoreArguments();

            // Act
            var actual = _target.Index(CommonConstants.ConstantsNo) as ViewResult;

            // Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as ChangePasswordViewModel;
            Assert.IsNotNull(viewModel, "View model should not be null");
            Assert.AreEqual(false,viewModel.IsTermConditionCheckBoxVisible);
            Assert.AreEqual(false,viewModel.IsTermAndConditionAccepted);
        }

        /// <summary>
        /// Scenario: Test Index action for user which does not have access for this page
        /// Expectation: View model should be null
        /// </summary>
        [TestMethod]
        public void IndexWithNoAccessStatusTest()
        {
            // Arrange
            MockUserSettingServiceProxy.Expect(x => x.GetUserTermsAndConditionsStatus(0)).Return(TestData.ChangePasswordResponseWithNoAccessStatus).IgnoreArguments();

            // Act
            var actual = _target.Index(CommonConstants.ConstantsNo) as HttpStatusCodeResult;

            //Assert
            Assert.IsNull(actual, "Result should be null");
        }

        /// <summary>
        /// Scenario: Test Index action for pilot user
        /// Expectation: View model should not be null
        /// </summary>
        [TestMethod]
        public void IndexWithPilotUserTest()
        {
            // Arrange
            MockUserSettingServiceProxy.Expect(x => x.GetUserTermsAndConditionsStatus(0)).Return(TestData.ChangePasswordResponse).IgnoreArguments();

            // Act
            var actual = _target.Index(CommonConstants.ConstantsYes) as ViewResult;

            // Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as ChangePasswordViewModel;
            Assert.IsNotNull(viewModel);
            Assert.AreEqual(true,actual.ViewBag.isPilotUser);
        }

        /// <summary>
        /// Scenario: Test Index post action for invalid data to fail validation
        /// Expectation: ModelState should be false 
        /// </summary>
        [TestMethod]
        public void IndexPostMethodWithValidationTest()
        {
            // Arrange
            SessionManager.UserEmailAddress = TestUserData.Email;

            //Act
            var actual = _target.Index(TestData.ChangePasswordViewInvalidPostData, CommonConstants.ConstantsYes) as ViewResult;

            // Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as ChangePasswordViewModel;
            Assert.IsNotNull(viewModel, "View model should not be null");
            Assert.IsFalse(actual.ViewData.ModelState.IsValid, "ModelState is not valid");
            Assert.IsNotNull(_target.ModelState.ContainsKey("PasswordLikeEmailMain"), "Key Value should not be null");
            Assert.IsNotNull(_target.ModelState.ContainsKey("ChangePasswordLogOnConditionsNotAccepted"), "Key Value should not be null");

        }

        /// <summary>
        /// Scenario: Test Index post action for valid data to reset password successfully 
        /// Expectation: Result should be null 
        /// </summary>
        [TestMethod]
        public void IndexPostMethodWithValidDataTest()
        {
            // Arrange
            SessionManager.CompanyId = TestUserData.CompanyId;
            SessionManager.UserEmailAddress = TestUserData.Email;
            MockUserSettingServiceProxy.Expect(x => x.ResetPassword(null)).Return(true).IgnoreArguments();

            // Act
            var actual = _target.Index(TestData.ChangePasswordViewModelWithValidPostData, CommonConstants.ConstantsYes) as ViewResult;

            // Assert
            Assert.IsNull(actual, "Result should be null");
        }


        /// <summary>
        /// Scenario: Test Index post action for invalid data to fail validation
        /// Expectation: ModelState should be false 
        /// </summary>
        [TestMethod]
        public void IndexPostDataWithModelNotValidTest()
        {
            //Arrange
            ValidateModel(_target, TestData.ChangePasswordViewModelInvalid);

            // Act
            var actual = _target.Index(TestData.ChangePasswordViewModelInvalid, CommonConstants.ConstantsYes) as ViewResult;

            // Assert
            Assert.IsNotNull(actual);
            Assert.IsFalse(actual.ViewData.ModelState.IsValid);
            Assert.IsTrue(actual.ViewData.ModelState.Keys.Count == 2);
        }

        /// <summary>
        /// Scenario: Test Index post action for user which does not unblocked status
        /// Expectation: View model should be null
        /// </summary>
        [TestMethod]
        public void IndexPostDataWithoutUnblockedStatusTest()
        {
            //Arrange
            SessionManager.CompanyId = TestUserData.CompanyId;
            SessionManager.UserEmailAddress = TestUserData.Email;
            MockUserSettingServiceProxy.Expect(x => x.ResetPassword(null)).Return(false).IgnoreArguments();

            // Act
            var actual = _target.Index(TestData.ChangePasswordViewModelWithValidPostData, CommonConstants.ConstantsYes) as ViewResult;

            // Assert
            Assert.IsNull(actual, "Result should be null");
        }

        /// <summary>
        /// Scenario: Test Index post action for valid data to reset new password successfully 
        /// Expectation: Result should be null 
        /// </summary>
        [TestMethod]
        public void IndexPostMethodWithNewPasswordTest()
        {
            // Arrange
            SessionManager.CompanyId = TestUserData.CompanyId;
            SessionManager.UserEmailAddress = TestUserData.Email;
            MockUserSettingServiceProxy.Expect(x => x.ResetPassword(null)).Return(true).IgnoreArguments();
            ValidateModel(_target, ChangePasswordViewModelWithNewPassword);

            // Act
            var actual = _target.Index(ChangePasswordViewModelWithNewPassword, CommonConstants.ConstantsYes) as ViewResult;

            // Assert
            Assert.IsNull(actual);
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the change password view model with new password.
        /// </summary>
        /// <value>
        /// The change password view model with new password.
        /// </value>
        public static ChangePasswordViewModel ChangePasswordViewModelWithNewPassword => new ChangePasswordViewModel
        {
            NewPassword = "Welcome1",
            ConfirmPassword = "Welcome1",
            IsTermConditionCheckBoxVisible = false,
            IsTermAndConditionAccepted = false
        };

        #endregion
    }
}
