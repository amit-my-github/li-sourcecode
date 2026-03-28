using LI.Core.Common.Constants;
using LI.Core.Security.Cryptography;
using LI.Model.BusinessModel.Logging;
using LI.Web.Controllers.User;
using LI.Web.Core.General.WebConstants;
using LI.Web.Core.General.WebEnums;
using LI.Web.Model;
using LI.Web.Test.TestConfiguration;
using LI.Web.ViewModel.User;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Rhino.Mocks;
using System;
using System.Globalization;
using System.Web.Mvc;

namespace LI.Web.Test.Controllers.User
{
    /// <summary>
    /// Account validation controller tests class
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class AccountValidationControllerTests : TestBase
    {
        #region Member variables

        /// <summary>
        ///  The target controller
        /// </summary>
        private AccountValidationController _target;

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
            _target = new AccountValidationController
            {
                UserSettingService = MockUserSettingServiceProxy,
                LoggingService = MockLoggingServiceProxy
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
        /// Scenario: Test Index action with null
        /// Expectation: Result should be redirect result
        /// </summary>
        [TestMethod]
        public void IndexWithNullTest()
        {
            // Act
            var actual = _target.Index(null) as RedirectResult;

            // Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(true, actual.Url.Contains(GeneralQueryStringValue.InvalidQueryString));
        }

        /// <summary>
        /// Scenario: Test Index action
        /// Expectation: Result should be success message
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.Core.Security.Cryptography.CryptoServiceProvider.EncryptAES(System.String)")]
        [TestMethod]
        public void IndexTest()
        {
            //Arrange
            var request = new AccountValidationRequest
            {
                UserId = CryptoServiceProvider.EncryptAES("111"),
                Timestamp = CryptoServiceProvider.EncryptAES(DateTime.UtcNow.AddHours(-2).ToString(CultureInfo.InvariantCulture))
            };
            MockUserSettingServiceProxy.Expect(x => x.SetAsValidUser(0)).Return(ResponseStatus.Success).IgnoreArguments();

            // Act
            var actual = _target.Index(request) as ViewResult;

            // Assert
            Assert.IsNotNull(actual);
            var viewModel = actual.Model as AccountValidationViewModel;
            Assert.IsNotNull(viewModel);
            Assert.AreEqual(MessageType.Success, viewModel.PublicActionMessage.MessageType);
        }

        /// <summary>
        /// Scenario: Test Index action when validation fail
        /// Expectation: Result should be Error message
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.Core.Security.Cryptography.CryptoServiceProvider.EncryptAES(System.String)")]
        [TestMethod]
        public void IndexWhenValidationFailTest()
        {
            //Arrange
            var request = new AccountValidationRequest
            {
                UserId = CryptoServiceProvider.EncryptAES("111"),
                Timestamp = CryptoServiceProvider.EncryptAES(DateTime.UtcNow.AddHours(-2).ToString(CultureInfo.InvariantCulture))
            };
            MockUserSettingServiceProxy.Expect(x => x.SetAsValidUser(0)).Return(ResponseStatus.UserNotFound).IgnoreArguments();

            // Act
            var actual = _target.Index(request) as ViewResult;

            // Assert
            Assert.IsNotNull(actual);
            var viewModel = actual.Model as AccountValidationViewModel;
            Assert.IsNotNull(viewModel);
            Assert.AreEqual(MessageType.Error, viewModel.PublicActionMessage.MessageType);
        }

        /// <summary>
        /// Scenario: Test Index action with expired link
        /// Expectation: Result should be Error message
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.Core.Security.Cryptography.CryptoServiceProvider.EncryptAES(System.String)")]
        [TestMethod]
        public void IndexWithExpiredLinkTest()
        {
            //Arrange
            var request = new AccountValidationRequest
            {
                UserId = CryptoServiceProvider.EncryptAES("111"),
                Timestamp = CryptoServiceProvider.EncryptAES(DateTime.UtcNow.AddHours(-25).ToString(CultureInfo.InvariantCulture))
            };
            MockUserSettingServiceProxy.Expect(x => x.SetAsValidUser(0)).Return(ResponseStatus.UserNotFound).IgnoreArguments();
            MockLoggingServiceProxy.Expect(x => x.LogSecurityEvent(new SecurityLogRequest())).IgnoreArguments();

            // Act
            var actual = _target.Index(request) as ViewResult;

            // Assert
            Assert.IsNotNull(actual);
            var viewModel = actual.Model as AccountValidationViewModel;
            Assert.IsNotNull(viewModel);
            Assert.AreEqual(MessageType.Error, viewModel.PublicActionMessage.MessageType);
        }

        #endregion
    }
}