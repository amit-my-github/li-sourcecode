using LI.Core.Common.Constants;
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
using System.Web.Mvc;

namespace LI.Web.Test.Controllers.User
{

    /// <summary>
    /// User information controller test class
    /// </summary>
    [TestClass]
    public class UserInformationControllerTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target controller
        /// </summary>
        private UserInformationController _target;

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
            _target = new UserInformationController
            {
                WebContentService = MockWebContentServiceProxy,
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
        /// Scenario: Test Index action to create a new user account 
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void IndexWithTrueQueryStringCreateAndShouldUseAlternativeUserIdTest()
        {
            // Arrange
            MockWebContentServiceProxy.Expect(x => x.GetWebContentByKey(null)).Return(TestData.UniversityDetailContents).IgnoreArguments();

            // Act
            var actual = _target.Index("1", "True", "1") as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as UserInformationViewModel;
            Assert.IsNotNull(viewModel, "Model should not be null");
            Assert.AreEqual("welkom bij Legal Intelligence.", actual.ViewData[GeneralViewDataKeyName.WelcomeTextUserInformation], "Invalid WelcomeText");
            Assert.AreEqual(true, viewModel.IsCreateMode, "Invalid IsCreateMode");
            Assert.AreEqual(true, viewModel.UseAlternativeUserId, "Invalid UseAlternativeUserId");
            Assert.AreEqual(TestData.UniversityDetailContents, actual.ViewData[GeneralViewDataKeyName.UserInformationContent], "Invalid content");
        }

        /// <summary>
        /// Scenario: Test Index action for incorrect from url and without logged in user
        /// Expectation: Result should be null.
        /// </summary>
        [TestMethod]
        public void IndexWithFalseQueryStringAndWithoutSessionUserIdCreateTest()
        {
            // Arrange
            SessionManager.UserId = null;
            MockWebContentServiceProxy.Expect(x => x.GetWebContentByKey(null)).Return(TestData.UniversityDetailContents).IgnoreArguments();

            // Act
            var actual = _target.Index("0", "True", "1") as ViewResult;

            //Assert
            Assert.IsNull(actual, "Result should be null");
        }

        /// <summary>
        /// Scenario: Test Index action With null email and full name
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void IndexWithTempDataEmailAndFullNameTest()
        {
            // Arrange
            MockWebContentServiceProxy.Expect(x => x.GetWebContentByKey(null)).Return(TestData.UniversityDetailContents).IgnoreArguments();
            _target.TempData[GeneralTempDataKeyName.SamlEmail] = TestUserData.Email;
            _target.TempData[GeneralTempDataKeyName.SamlFullName] = TestUserData.FullName;

            // Act
            var actual = _target.Index("1", "True", "1") as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as UserInformationViewModel;
            Assert.IsNotNull(viewModel, "Model should not be null");
            Assert.AreEqual(TestUserData.Email, viewModel.Email, "Invalid email");
            Assert.AreEqual(TestUserData.FullName, viewModel.FullName, "Invalid FullName");
        }

        /// <summary>
        /// Scenario: Test Save action for invalid model 
        /// Expectation: ModelState should be false 
        /// </summary>
        [TestMethod]
        public void SaveInvalidModelTest()
        {
            // Arrange
            MockWebContentServiceProxy.Expect(x => x.GetWebContentByKey(null)).Return(TestData.UniversityDetailContents).IgnoreArguments();
            ValidateModel(_target, TestData.RegistrationInvalidData);

            // Act
            var actual = _target.Save(TestData.UserInformationInvalidData) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsFalse(actual.ViewData.ModelState.IsValid, "Invalid ModelState");
            Assert.IsTrue(actual.ViewData.ModelState.Keys.Count == 2, "Invalid ModelState keys count");
        }

        /// <summary>
        /// Scenario: Test Save action for create mode
        /// Expectation: UserProfile should not be null
        /// </summary>
        [TestMethod]
        public void SaveWithTrueCreateModeTest()
        {
            // Arrange
            MockWebContentServiceProxy.Expect(x => x.GetWebContentByKey(null)).Return(TestData.UniversityDetailContents).IgnoreArguments();
            MockUserSettingServiceProxy.Expect(x => x.UpdateUserInformation(null)).Return(ResponseStatus.Success).IgnoreArguments();
            _target.TempData[GeneralTempDataKeyName.SamlEmail] = TestUserData.Email;
            _target.TempData[GeneralTempDataKeyName.SamlFullName] = TestUserData.FullName;
            _target.TempData[GeneralTempDataKeyName.UserInformationFromQueryString] = GeneralQueryStringKey.UniversityDetailCreate + "=1&" + GeneralQueryStringKey.HomeDone + "=1&" + GeneralQueryStringKey.UniversityDetailShouldUseAlternativeUserId + "=1";
            SessionManager.UserId = TestUserData.UserId;

            // Act
            _target.Save(TestData.GetUserInformationDataWithCondition(true));

            //Assert
            Assert.AreEqual("1", _target.TempData[GeneralTempDataKeyName.TermsAccepted], "Invalid Terms Accepted");
            Assert.IsNotNull(_target.TempData[GeneralTempDataKeyName.UserProfile], "Invalid User profile");
        }

        /// <summary>
        /// Scenario: Test Save action for false create mode
        /// Expectation: UserProfile should be null
        /// </summary>
        [TestMethod]
        public void SaveWithFalseCreateModeTest()
        {
            // Arrange
            MockWebContentServiceProxy.Expect(x => x.GetWebContentByKey(null)).Return(TestData.UniversityDetailContents).IgnoreArguments();
            MockUserSettingServiceProxy.Expect(x => x.UpdateUserInformation(null)).Return(ResponseStatus.EmailAlreadyExist).IgnoreArguments();
            _target.TempData[GeneralTempDataKeyName.SamlEmail] = TestUserData.Email;
            _target.TempData[GeneralTempDataKeyName.SamlFullName] = TestUserData.FullName;
            _target.TempData[GeneralTempDataKeyName.UserInformationFromQueryString] = GeneralQueryStringKey.UniversityDetailCreate + "=1&" + GeneralQueryStringKey.HomeDone + "=1&" + GeneralQueryStringKey.UniversityDetailShouldUseAlternativeUserId + "=1";
            SessionManager.UserId = TestUserData.UserId;

            // Act
            _target.Save(TestData.GetUserInformationDataWithCondition(false));

            //Assert
            Assert.AreEqual("1", _target.TempData[GeneralTempDataKeyName.TermsAccepted], "Invalid Terms Accepted");
            Assert.IsNull(_target.TempData[GeneralTempDataKeyName.UserProfile], "Invalid User profile");
        }

        /// <summary>
        /// Scenario: Test Save action for already exist email
        /// Expectation: Method should return message for already exist email
        /// </summary>
        [TestMethod]
        public void SaveForResponseEmailAlreadyExistTest()
        {
            // Arrange
            MockWebContentServiceProxy.Expect(x => x.GetWebContentByKey(null)).Return(TestData.UniversityDetailContents).IgnoreArguments();
            MockUserSettingServiceProxy.Expect(x => x.UpdateUserInformation(null)).Return(ResponseStatus.EmailAlreadyExist).IgnoreArguments();
            _target.TempData[GeneralTempDataKeyName.SamlEmail] = TestUserData.Email;
            _target.TempData[GeneralTempDataKeyName.SamlFullName] = TestUserData.FullName;
            _target.TempData[GeneralTempDataKeyName.UserInformationFromQueryString] = GeneralQueryStringKey.UniversityDetailCreate + "=1&" + GeneralQueryStringKey.HomeDone + "=1&" + GeneralQueryStringKey.UniversityDetailShouldUseAlternativeUserId + "=1";
            SessionManager.UserId = TestUserData.UserId;

            // Act
            var actual = _target.Save(TestData.GetUserInformationDataWithCondition(true)) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as UserInformationViewModel;
            Assert.IsNotNull(viewModel, "Model should not be null");
            Assert.AreEqual(TextResources.EmailAlreadyExistMain, viewModel.PublicActionMessage.MessageMain, "Invalid Main Message");
            Assert.AreEqual(TextResources.EmailAlreadyExistSub, viewModel.PublicActionMessage.MessageSub, "Invalid sub Message");
            Assert.AreEqual(MessageType.Error, viewModel.PublicActionMessage.MessageType, "Invalid Message Type");
        }

        #endregion

    }
}
