using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Core.Security.Cryptography;
using LI.Web.Controllers.User;
using LI.Web.Core.General;
using LI.Web.Core.General.WebEnums;
using LI.Web.Core.Resources;
using LI.Web.Test.Common;
using LI.Web.Test.TestConfiguration;
using LI.Web.ViewModel;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Rhino.Mocks;
using System;
using System.Globalization;
using System.Web;
using System.Web.Mvc;

namespace LI.Web.Test.Controllers.User
{
    /// <summary>
    ///  Test Class for Confirm Registration controller 
    /// </summary>
    [TestClass]
    public class ConfirmRegistrationControllerTest : TestBase
    {
        #region Member variables

        /// <summary>
        ///  The target controller
        /// </summary>
        private ConfirmRegistrationController _target;

        /// <summary>
        /// The identifier
        /// </summary>
        private const string Id = "cv28vzAcXmO7bkp9FWsaEA%3d%3d";
        
        /// <summary>
        /// The token
        /// </summary>
        private const string Token = "d1b8c5ac-74ff-4b62-9f70-5ffb471863cf";
        
        /// <summary>
        /// The reactivation token
        /// </summary>
        private const string ReactivationToken = "o2jCnHqCaTTgIjWRUgx2nPdJCBFP2QDFxJa0zWOkndl9DqK%2f3dGKlBVFsHYRG8gS";
        
        /// <summary>
        /// The timestamp
        /// </summary>
        private const string Timestamp = "OpZd%2fjl2Qa%2baDbFy9tObHSjjDqwNon6VHkbF7M3HZqM%3d";
        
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
            _target = new ConfirmRegistrationController
            {
                UserManagementService = MockUserManagementServiceProxy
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
        /// Scenario: Test Index action for already login user. 
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void IndexWithSessionUserIdTest()
        {
            // Arrange
            MockUserManagementServiceProxy.Expect(x => x.ConfirmRegistration(null)).Return(ResponseStatus.Confirm).IgnoreArguments();
            SessionManager.UserId = TestUserData.UserId;
            
            // Act
            var actual = _target.Index(HttpUtility.UrlDecode(Id), Token, string.Empty, string.Empty) as ViewResult;

            // Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as RegistrationViewModel;
            Assert.IsNotNull(viewModel, "Model should not be null");
            Assert.IsNotNull(viewModel.PublicActionMessage, "PublicActionMessage Model should not be null");
            Assert.AreEqual(TextResources.ConfirmRegistrationConfirmMain, viewModel.PublicActionMessage.MessageMain, "Invalid Main Message");
            Assert.AreEqual(TextResources.ConfirmRegistrationConfirmSub, viewModel.PublicActionMessage.MessageSub, "Invalid sub Message");
            Assert.AreEqual(MessageType.Success, viewModel.PublicActionMessage.MessageType, "Invalid Message Type");
        }

        /// <summary>
        /// Scenario: Test Index action for unsuccessful attempt. 
        /// Expectation:Method should return message for unsuccessful attempt
        /// </summary>
        [TestMethod]
        public void IndexForUnsuccessfulCaseTest()
        {
            // Arrange
            MockUserManagementServiceProxy.Expect(x => x.ConfirmRegistration(null)).Return(ResponseStatus.Failure).IgnoreArguments();
            
            // Act
            var actual = _target.Index(HttpUtility.UrlDecode(Id), Token, string.Empty, string.Empty) as ViewResult;

            // Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as RegistrationViewModel;
            Assert.IsNotNull(viewModel, "Model should not be null");
            Assert.IsNotNull(viewModel.PublicActionMessage, "PublicActionMessage Model should not be null");
            Assert.AreEqual(TextResources.ConfirmRegistrationUnsuccessfulMain, viewModel.PublicActionMessage.MessageMain, "Invalid Main Message");
            Assert.AreEqual(TextResources.ConfirmRegistrationUnsuccessfulSub, viewModel.PublicActionMessage.MessageSub, "Invalid sub Message");
            Assert.AreEqual(MessageType.Error, viewModel.PublicActionMessage.MessageType, "Invalid Message Type");
        }

        /// <summary>
        /// Scenario: Test Index action for already registered user 
        /// Expectation: Method should return message for already registered action
        /// </summary>
        [TestMethod]
        public void IndexForAlreadyRegisteredCaseTest()
        {
            // Arrange
            MockUserManagementServiceProxy.Expect(x => x.ConfirmRegistration(null)).Return(ResponseStatus.AlreadyRegistered).IgnoreArguments();
            
            // Act
            var actual = _target.Index(HttpUtility.UrlDecode(Id), Token, string.Empty, string.Empty) as ViewResult;

            // Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as RegistrationViewModel;
            Assert.IsNotNull(viewModel, "Model should not be null");
            Assert.IsNotNull(viewModel.PublicActionMessage, "PublicActionMessage Model should not be null");
            Assert.AreEqual(TextResources.ConfirmRegistrationUserAlreadyRegisteredMain, viewModel.PublicActionMessage.MessageMain, "Invalid Main Message");
            Assert.AreEqual(TextResources.ConfirmRegistrationUserAlreadyRegisteredSub, viewModel.PublicActionMessage.MessageSub, "Invalid sub Message");
            Assert.AreEqual(MessageType.Error, viewModel.PublicActionMessage.MessageType, "Invalid Message Type");
        }

        /// <summary>
        /// Scenario: Test Index action for user not found 
        /// Expectation: Method should return message for user not found 
        /// </summary>
        [TestMethod]
        public void IndexForUserNotFoundCaseTest()
        {
            // Arrange
            MockUserManagementServiceProxy.Expect(x => x.ConfirmRegistration(null)).Return(ResponseStatus.UserNotFound).IgnoreArguments();
            
            // Act
            var actual = _target.Index(HttpUtility.UrlDecode(Id), Token, string.Empty, string.Empty) as ViewResult;

            // Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as RegistrationViewModel;
            Assert.IsNotNull(viewModel, "Model should not be null");
            Assert.IsNotNull(viewModel.PublicActionMessage, "PublicActionMessage Model should not be null");
            Assert.AreEqual(TextResources.UserNotFoundMain, viewModel.PublicActionMessage.MessageMain, "Invalid Main Message");
            Assert.AreEqual(TextResources.UserNotFoundSub, viewModel.PublicActionMessage.MessageSub, "Invalid sub Message");
            Assert.AreEqual(MessageType.Error, viewModel.PublicActionMessage.MessageType, "Invalid Message Type");
        }

        /// <summary>
        /// Scenario: Test Index action for already activated user
        /// Expectation: Method should return message for already activated user
        /// </summary>
        [TestMethod]
        public void IndexForAlreadyActivatedCaseTest()
        {
            // Arrange
            MockUserManagementServiceProxy.Expect(x => x.ConfirmRegistration(null)).Return(ResponseStatus.AlreadyActivated).IgnoreArguments();

            // Act
            var actual = _target.Index(HttpUtility.UrlDecode(Id), Token, string.Empty, string.Empty) as ViewResult;

            // Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as RegistrationViewModel;
            Assert.IsNotNull(viewModel, "Model should not be null");
            Assert.IsNotNull(viewModel.PublicActionMessage, "PublicActionMessage Model should not be null");
            Assert.AreEqual(TextResources.ConfirmRegistrationUserAlreadyActivatedMain, viewModel.PublicActionMessage.MessageMain, "Invalid Main Message");
            Assert.AreEqual(TextResources.ConfirmRegistrationUserAlreadyActivatedSub, viewModel.PublicActionMessage.MessageSub, "Invalid sub Message");
            Assert.AreEqual(MessageType.Error, viewModel.PublicActionMessage.MessageType, "Invalid Message Type");
        }

        /// <summary>
        /// Scenario: Test Index action for reactivate
        /// Expectation: Method should return message for reactivation confirmation
        /// </summary>
        [TestMethod]
        public void IndexForReactivateCaseTest()
        {
            //Arrange
            var timestampActive = CryptoServiceProvider.EncryptAES(DateTime.Now.AddDays(20).ToString(CultureInfo.InvariantCulture)).ToUrlEncode();
            MockUserManagementServiceProxy.Expect(x => x.ConfirmRegistration(null)).Return(ResponseStatus.Reactivate).IgnoreArguments();
           
            // Act
            var actual = _target.Index(HttpUtility.UrlDecode(Id),ReactivationToken, timestampActive, "reactivate") as ViewResult;

            // Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as RegistrationViewModel;
            Assert.IsNotNull(viewModel, "Model should not be null");
            Assert.IsNotNull(viewModel.PublicActionMessage, "PublicActionMessage Model should not be null");
            Assert.AreEqual(TextResources.ConfirmRegistrationUserReactivatedMain, viewModel.PublicActionMessage.MessageMain, "Invalid Main Message");
            Assert.AreEqual(TextResources.ConfirmRegistrationUserReactivatedSub, viewModel.PublicActionMessage.MessageSub, "Invalid sub Message");
            Assert.AreEqual(MessageType.Success, viewModel.PublicActionMessage.MessageType, "Invalid Message Type");
        }

        /// <summary>
        /// Scenario: Test Index action for reactivate case and with expired timestamp
        /// Expectation: Method should return error message for query string expired
        /// </summary>
        [TestMethod]
        public void IndexForReactivateCaseWithExpiredTimestampTest()
        {
            // Arrange
            MockUserManagementServiceProxy.Expect(x => x.ConfirmRegistration(null)).Return(ResponseStatus.Reactivate).IgnoreArguments();

            // Act
            var actual = _target.Index(HttpUtility.UrlDecode(Id), ReactivationToken, Timestamp, "reactivate") as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as RegistrationViewModel;
            Assert.IsNotNull(viewModel, "Model should not be null");
            Assert.IsNotNull(viewModel.PublicActionMessage, "PublicActionMessage Model should not be null");
            Assert.AreEqual(TextResources.QueryStringExpiredMain, viewModel.PublicActionMessage.MessageMain, "Invalid Main Message");
            Assert.AreEqual(TextResources.QueryStringExpiredSub, viewModel.PublicActionMessage.MessageSub, "Invalid sub Message");
            Assert.AreEqual(MessageType.Error, viewModel.PublicActionMessage.MessageType, "Invalid Message Type");
        }

        #endregion
    }
}
