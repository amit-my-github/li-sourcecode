using LI.Core.Common.Constants;
using LI.Core.Security.Cryptography;
using LI.Web.Controllers.User;
using LI.Web.Core.General.WebEnums;
using LI.Web.Core.Resources;
using LI.Web.Test.Common;
using LI.Web.Test.TestConfiguration;
using LI.Web.ViewModel;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Rhino.Mocks;
using System;
using System.Collections.Specialized;
using System.Globalization;
using System.Web;
using System.Web.Mvc;

namespace LI.Web.Test.Controllers.User
{
    /// <summary>
    /// Test class for Generate password controller
    /// </summary>
    [TestClass]
    public class GeneratePasswordControllerTest : TestBase
    {
        #region Member variables

        /// <summary>
        ///  The target controller
        /// </summary>
        private GeneratePasswordController _target;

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
            _target = new GeneratePasswordController
            {
                WebContentService = MockWebContentServiceProxy,
                UserSettingService = MockUserSettingServiceProxy,
                LogManager = MockLoggingManager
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
        /// Expectation: Method should return model
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "testuser")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "legalintelligence")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.Core.Security.Cryptography.CryptoServiceProvider.EncryptAES(System.String)")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.Core.Security.Cryptography.CryptoServiceProvider.GetSHA512Hash(System.String)")]
        [TestMethod]
        public void IndexTest()
        {
            //Arrange
            MockUserSettingServiceProxy.Expect(x => x.Verify(1, null)).Return(true).IgnoreArguments();
            MockWebContentServiceProxy.Expect(x => x.GetWebContentByKey(null)).Return(TestData.GeneratePasswordContents).IgnoreArguments();
            MockUserSettingServiceProxy.Expect(x => x.GetEmailByUserId(1)).Return(TestUserData.Email).IgnoreArguments();
            const string uniqueId = "a5c97e5c-39f2-48f7-b96a-f4ddb9d655cd";

            //Act
            var actual = _target.Index(CryptoServiceProvider.GetSHA512Hash(TestUserData.Email), CryptoServiceProvider.EncryptAES(TestUserData.UserId.ToString(CultureInfo.InvariantCulture)), CryptoServiceProvider.EncryptAES(uniqueId)) as ViewResult;

            //Assert
            Assert.IsNotNull(actual);
            var viewModel = actual.Model as GeneratePasswordViewModel;
            Assert.IsNotNull(viewModel);
            Assert.IsNull(viewModel.PublicActionMessage);
            Assert.IsTrue(viewModel.IsViewGeneratePasswordButton);
            Assert.AreEqual("t*******@legalintelligence.com", viewModel.Email);
        }

        /// <summary>
        /// Scenario: Test Index action for link expired when EncryptEmail is null
        /// Expectation: Method should return message for link expired
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.Core.Security.Cryptography.CryptoServiceProvider.EncryptAES(System.String)")]
        [TestMethod]
        public void IndexForLinkExpiredWhenEncryptEmailNullTest()
        {
            //Arrange
            MockWebContentServiceProxy.Expect(x => x.GetWebContentByKey(null)).Return(TestData.GeneratePasswordContents).IgnoreArguments();
            var messageMain = TextResources.InvalidQueryStringMain;
            var messageSub = TextResources.InvalidQueryStringMain;
            const MessageType messageType = MessageType.Error;
            const string uniqueId = "a5c97e5c-39f2-48f7-b96a-f4ddb9d655cd";

            //Act
            var actual = _target.Index(null, CryptoServiceProvider.EncryptAES(TestUserData.UserId.ToString(CultureInfo.InvariantCulture)), CryptoServiceProvider.EncryptAES(uniqueId)) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as GeneratePasswordViewModel;
            Assert.IsNotNull(viewModel, "Model should not be null");
            Assert.IsNotNull(viewModel.PublicActionMessage, "PublicActionMessage Model should not be null");
            Assert.AreEqual(messageMain, viewModel.PublicActionMessage.MessageMain, "Invalid Main Message");
            Assert.AreEqual(messageSub, viewModel.PublicActionMessage.MessageSub, "Invalid sub Message");
            Assert.AreEqual(messageType, viewModel.PublicActionMessage.MessageType, "Invalid Message Type");
        }

        /// <summary>
        /// Scenario: Test Index action for incorrect user id token
        /// Expectation: Method manages exception if user id is invalid
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "testuser")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "legalintelligence")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.Core.Security.Cryptography.CryptoServiceProvider.EncryptAES(System.String)")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.Core.Security.Cryptography.CryptoServiceProvider.GetSHA512Hash(System.String)")]
        [TestMethod]
        public void IndexErrorUserIdTest()
        {
            // Arrange
            MockWebContentServiceProxy.Expect(x => x.GetWebContentByKey(null)).Return(TestData.GeneratePasswordContents).IgnoreArguments();
            const string uniqueId = "a5c97e5c-39f2-48f7-b96a-f4ddb9d655cd";

            //Act
            var actual = _target.Index(CryptoServiceProvider.GetSHA512Hash(TestUserData.Email), "Dummy", CryptoServiceProvider.EncryptAES(uniqueId)) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as GeneratePasswordViewModel;
            Assert.IsNotNull(viewModel, "Model should not be null");
            Assert.IsTrue(viewModel.PublicActionMessage.MessageMain.IndexOf("Technical error reported", StringComparison.Ordinal) > -1);
            Assert.IsTrue(viewModel.PublicActionMessage.MessageSub.IndexOf("There might be some problem with the email client", StringComparison.Ordinal) > -1);
        }

        /// <summary>
        /// Scenario: Test Index action for incorrect unique id 
        /// Expectation: Method manages exception if unique is invalid
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "testuser")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "legalintelligence")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.Core.Security.Cryptography.CryptoServiceProvider.GetSHA512Hash(System.String)")]
        [TestMethod]
        public void IndexErrorUniqueIdTest()
        {
            // Arrange
            MockWebContentServiceProxy.Expect(x => x.GetWebContentByKey(null)).Return(TestData.GeneratePasswordContents).IgnoreArguments();

            //Act
            var actual = _target.Index(CryptoServiceProvider.GetSHA512Hash(TestUserData.Email), CryptoServiceProvider.EncryptAES(TestUserData.UserId.ToString(CultureInfo.InvariantCulture)), "a5c97e5c-39f2-test-b96a-f4ddb9d655cd") as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as GeneratePasswordViewModel;
            Assert.IsNotNull(viewModel, "Model should not be null");
            Assert.IsTrue(viewModel.PublicActionMessage.MessageMain.IndexOf("Technical error reported", StringComparison.Ordinal) > -1);
            Assert.IsTrue(viewModel.PublicActionMessage.MessageSub.IndexOf("There might be some problem with the email client", StringComparison.Ordinal) > -1);
        }

        /// <summary>
        /// Scenario: Test Index action for link expired
        /// Expectation: Method should return message for link expired
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.Core.Security.Cryptography.CryptoServiceProvider.EncryptAES(System.String)")]
        [TestMethod]
        public void IndexForLinkExpiredTest()
        {
            //Arrange
            MockUserSettingServiceProxy.Expect(x => x.Verify(1, null)).Return(false).IgnoreArguments();
            MockUserSettingServiceProxy.Expect(x => x.GetEmailByUserId(1)).Return(TestUserData.Email).IgnoreArguments();
            const string uniqueId = "a5c97e5c-39f2-48f7-b96a-f4ddb9d655cd";

            IndexCommonTest(CryptoServiceProvider.EncryptAES(uniqueId), TextResources.GeneratePasswordLinkExpiredMain, TextResources.GeneratePasswordLinkExpiredSub, MessageType.Error);
        }

        /// <summary>
        /// Scenario: Test Index action for uniqueId null
        /// Expectation: Method should return message for link expired
        /// </summary>
        [TestMethod]
        public void IndexForUniqueIdNullTest()
        {
            IndexCommonTest(null, TextResources.GeneratePasswordLinkExpiredMain, TextResources.GeneratePasswordLinkExpiredSub, MessageType.Error);
        }

        /// <summary>
        /// Scenario: Test Index action for invalid email
        /// Expectation: Method should return message for invalid email
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.Core.Security.Cryptography.CryptoServiceProvider.EncryptAES(System.String)")]
        [TestMethod]
        public void IndexWithInvalidEmailTest()
        {
            //Arrange
            MockUserSettingServiceProxy.Expect(x => x.GeneratePassword(null)).Return(ResponseStatus.InvalidEmail).IgnoreArguments();
            MockUserSettingServiceProxy.Expect(x => x.Verify(1, null)).Return(true).IgnoreArguments();
            var mockControllerContext = MockRepository.GenerateStub<ControllerContext>();
            var generatePasswordTestData = new Model.GeneratePasswordRequest
            {
                EncryptedEmailAddress = "",
                Token = CryptoServiceProvider.EncryptAES(TestUserData.UserId.ToString(CultureInfo.InvariantCulture)),
                UniqueId = CryptoServiceProvider.EncryptAES("a5c97e5c-39f2-48f7-b96a-f4ddb9d655cd")
            };
            var mockRequest = MockRepository.GenerateStub<HttpRequestBase>();
            var serverVariables = new NameValueCollection { { "REMOTE_ADDR", "10.0.2.33" } };
            mockRequest.Stub(r => r.ServerVariables).Return(serverVariables);
            var mockHttpContext = MockRepository.GenerateStub<HttpContextBase>();
            mockHttpContext.Stub(c => c.Request).Return(mockRequest);
            mockControllerContext.HttpContext = mockHttpContext;
            _target.ControllerContext = mockControllerContext;

            IndexPostCommonTest(TextResources.InvalidQueryStringMain, TextResources.InvalidQueryStringMain, MessageType.Error, generatePasswordTestData);
        }

        /// <summary>
        /// Scenario: Test Index action for successful attempt. 
        /// Expectation: Method should return message for successful attempt
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "testuser")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "legalintelligence")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.Core.Security.Cryptography.CryptoServiceProvider.EncryptAES(System.String)")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.Core.Security.Cryptography.CryptoServiceProvider.GetSHA512Hash(System.String)")]
        [TestMethod]
        public void IndexWithSuccessTest()
        {
            //Arrange
            MockUserSettingServiceProxy.Expect(x => x.GeneratePassword(null)).Return(ResponseStatus.Success).IgnoreArguments();
            MockUserSettingServiceProxy.Expect(x => x.Verify(1, null)).Return(true).IgnoreArguments();
            var mockControllerContext = MockRepository.GenerateStub<ControllerContext>();
            var generatePasswordTestData = new Model.GeneratePasswordRequest
            {
                EncryptedEmailAddress = CryptoServiceProvider.GetSHA512Hash(TestUserData.Email),
                Token = CryptoServiceProvider.EncryptAES(TestUserData.UserId.ToString(CultureInfo.InvariantCulture)),
                UniqueId = CryptoServiceProvider.EncryptAES("a5c97e5c-39f2-48f7-b96a-f4ddb9d655cd")
            };
            var mockRequest = MockRepository.GenerateStub<HttpRequestBase>();
            var serverVariables = new NameValueCollection { { "REMOTE_ADDR", "10.0.2.33" } };
            mockRequest.Stub(r => r.ServerVariables).Return(serverVariables);
            var mockHttpContext = MockRepository.GenerateStub<HttpContextBase>();
            mockHttpContext.Stub(c => c.Request).Return(mockRequest);
            mockControllerContext.HttpContext = mockHttpContext;
            _target.ControllerContext = mockControllerContext;

            IndexPostCommonTest(TextResources.GeneratePasswordSuccessfulSubmissionMain, TextResources.GeneratePasswordSuccessfulSubmissionSub, MessageType.Success, generatePasswordTestData);
        }

        /// <summary>
        /// Scenario: Test Index action for unknown user
        /// Expectation: Method should return message for unknown user
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "testuser")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "legalintelligence")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.Core.Security.Cryptography.CryptoServiceProvider.EncryptAES(System.String)")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.Core.Security.Cryptography.CryptoServiceProvider.GetSHA512Hash(System.String)")]
        [TestMethod]
        public void IndexWithUserNotFoundTest()
        {
            //Arrange
            MockUserSettingServiceProxy.Expect(x => x.GeneratePassword(null)).Return(ResponseStatus.UserNotFound).IgnoreArguments();
            MockUserSettingServiceProxy.Expect(x => x.Verify(1, null)).Return(true).IgnoreArguments();
            var mockControllerContext = MockRepository.GenerateStub<ControllerContext>();
            var generatePasswordTestData = new Model.GeneratePasswordRequest
            {
                EncryptedEmailAddress = CryptoServiceProvider.GetSHA512Hash(TestUserData.Email),
                Token = CryptoServiceProvider.EncryptAES("2"),
                UniqueId = CryptoServiceProvider.EncryptAES("a5c97e5c-39f2-48f7-b96a-f4ddb9d655cd")
            };
            var mockRequest = MockRepository.GenerateStub<HttpRequestBase>();
            var serverVariables = new NameValueCollection { { "REMOTE_ADDR", "10.0.2.33" } };
            mockRequest.Stub(r => r.ServerVariables).Return(serverVariables);
            var mockHttpContext = MockRepository.GenerateStub<HttpContextBase>();
            mockHttpContext.Stub(c => c.Request).Return(mockRequest);
            mockControllerContext.HttpContext = mockHttpContext;
            _target.ControllerContext = mockControllerContext;

            IndexPostCommonTest(TextResources.UserNotFoundMain, TextResources.UserNotFoundSub, MessageType.Error, generatePasswordTestData);
        }

        /// <summary>
        /// Scenario: Test Index action for send invalid email.
        /// Expectation: Method should return message for invalid email
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "testuser")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "legalintelligence")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.Core.Security.Cryptography.CryptoServiceProvider.EncryptAES(System.String)")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.Core.Security.Cryptography.CryptoServiceProvider.GetSHA512Hash(System.String)")]
        [TestMethod]
        public void IndexWithSendInvalidEmailTest()
        {
            //Arrange
            MockUserSettingServiceProxy.Expect(x => x.GeneratePassword(null)).Return(ResponseStatus.Invalid).IgnoreArguments();
            MockUserSettingServiceProxy.Expect(x => x.Verify(1, null)).Return(true).IgnoreArguments();
            var mockControllerContext = MockRepository.GenerateStub<ControllerContext>();
            var generatePasswordTestData = new Model.GeneratePasswordRequest
            {
                EncryptedEmailAddress = CryptoServiceProvider.GetSHA512Hash(TestUserData.Email),
                Token = CryptoServiceProvider.EncryptAES(TestUserData.UserId.ToString(CultureInfo.InvariantCulture)),
                UniqueId = CryptoServiceProvider.EncryptAES("a5c97e5c-39f2-48f7-b96a-f4ddb9d655cd")
            };
            var mockRequest = MockRepository.GenerateStub<HttpRequestBase>();
            var serverVariables = new NameValueCollection { { "REMOTE_ADDR", "10.0.2.33" } };
            mockRequest.Stub(r => r.ServerVariables).Return(serverVariables);
            var mockHttpContext = MockRepository.GenerateStub<HttpContextBase>();
            mockHttpContext.Stub(c => c.Request).Return(mockRequest);
            mockControllerContext.HttpContext = mockHttpContext;
            _target.ControllerContext = mockControllerContext;

            IndexPostCommonTest(TextResources.InvalidQueryStringMain, TextResources.InvalidQueryStringMain, MessageType.Error, generatePasswordTestData);
        }

        /// <summary>
        /// Scenario: Test Index action for unique identifier null test.
        /// Expectation: Method should return message for invalid email
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "testuser")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "legalintelligence")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.Core.Security.Cryptography.CryptoServiceProvider.GetSHA512Hash(System.String)")]
        [TestMethod]
        public void IndexWithUniqueIdNullTest()
        {
            //Arrange
            MockUserSettingServiceProxy.Expect(x => x.GeneratePassword(null)).Return(ResponseStatus.Invalid).IgnoreArguments();
            MockUserSettingServiceProxy.Expect(x => x.Verify(1, null)).Return(true).IgnoreArguments();
            var mockControllerContext = MockRepository.GenerateStub<ControllerContext>();
            var generatePasswordTestData = new Model.GeneratePasswordRequest
            {
                EncryptedEmailAddress = CryptoServiceProvider.GetSHA512Hash(TestUserData.Email),
                Token = CryptoServiceProvider.EncryptAES(TestUserData.UserId.ToString(CultureInfo.InvariantCulture)),
                UniqueId = null
            };
            var mockRequest = MockRepository.GenerateStub<HttpRequestBase>();
            var serverVariables = new NameValueCollection { { "REMOTE_ADDR", "10.0.2.33" } };
            mockRequest.Stub(r => r.ServerVariables).Return(serverVariables);
            var mockHttpContext = MockRepository.GenerateStub<HttpContextBase>();
            mockHttpContext.Stub(c => c.Request).Return(mockRequest);
            mockControllerContext.HttpContext = mockHttpContext;
            _target.ControllerContext = mockControllerContext;

            IndexPostCommonTest(TextResources.GeneratePasswordLinkExpiredMain, TextResources.GeneratePasswordLinkExpiredSub, MessageType.Error, generatePasswordTestData);
        }

        /// <summary>
        /// Scenario: Test Index action for encrypt email null test.
        /// Expectation: Method should return message for invalid email
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.Core.Security.Cryptography.CryptoServiceProvider.EncryptAES(System.String)")]
        [TestMethod]
        public void IndexWithEncryptEmailNullTest()
        {
            //Arrange
            MockUserSettingServiceProxy.Expect(x => x.GeneratePassword(null)).Return(ResponseStatus.Invalid).IgnoreArguments();
            MockUserSettingServiceProxy.Expect(x => x.Verify(1, null)).Return(true).IgnoreArguments();
            var mockControllerContext = MockRepository.GenerateStub<ControllerContext>();
            var generatePasswordTestData = new Model.GeneratePasswordRequest
            {
                EncryptedEmailAddress = null,
                Token = CryptoServiceProvider.EncryptAES(TestUserData.UserId.ToString(CultureInfo.InvariantCulture)),
                UniqueId = CryptoServiceProvider.EncryptAES("a5c97e5c-39f2-48f7-b96a-f4ddb9d655cd")
            };
            var mockRequest = MockRepository.GenerateStub<HttpRequestBase>();
            var serverVariables = new NameValueCollection { { "REMOTE_ADDR", "10.0.2.33" } };
            mockRequest.Stub(r => r.ServerVariables).Return(serverVariables);
            var mockHttpContext = MockRepository.GenerateStub<HttpContextBase>();
            mockHttpContext.Stub(c => c.Request).Return(mockRequest);
            mockControllerContext.HttpContext = mockHttpContext;
            _target.ControllerContext = mockControllerContext;

            IndexPostCommonTest(TextResources.InvalidQueryStringMain, TextResources.InvalidQueryStringMain, MessageType.Error, generatePasswordTestData);
        }

        /// <summary>
        /// Scenario: Test Index action for invalid userid.
        /// Expectation: Method should return message for invalid email
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "testuser")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "legalintelligence")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.Core.Security.Cryptography.CryptoServiceProvider.EncryptAES(System.String)")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.Core.Security.Cryptography.CryptoServiceProvider.GetSHA512Hash(System.String)")]
        [TestMethod]
        public void IndexWithInvalidUserIdTest()
        {
            //Arrange
            MockUserSettingServiceProxy.Expect(x => x.GeneratePassword(null)).Return(ResponseStatus.Invalid).IgnoreArguments();
            MockUserSettingServiceProxy.Expect(x => x.Verify(1, null)).Return(true).IgnoreArguments();
            var mockControllerContext = MockRepository.GenerateStub<ControllerContext>();
            var generatePasswordTestData = new Model.GeneratePasswordRequest
            {
                EncryptedEmailAddress = CryptoServiceProvider.GetSHA512Hash(TestUserData.Email),
                Token = CryptoServiceProvider.EncryptAES("2"),
                UniqueId = CryptoServiceProvider.EncryptAES("a5c97e5c-39f2-48f7-b96a-f4ddb9d655cd")
            };
            var mockRequest = MockRepository.GenerateStub<HttpRequestBase>();
            var serverVariables = new NameValueCollection { { "REMOTE_ADDR", "10.0.2.33" } };
            mockRequest.Stub(r => r.ServerVariables).Return(serverVariables);
            var mockHttpContext = MockRepository.GenerateStub<HttpContextBase>();
            mockHttpContext.Stub(c => c.Request).Return(mockRequest);
            mockControllerContext.HttpContext = mockHttpContext;
            _target.ControllerContext = mockControllerContext;

            IndexPostCommonTest(TextResources.InvalidQueryStringMain, TextResources.InvalidQueryStringMain, MessageType.Error, generatePasswordTestData);
        }

        #endregion

        #region Action

        /// <summary>
        /// Indexes the common test.
        /// </summary>
        /// <param name="text">The text.</param>
        /// <param name="messageMain">The message main.</param>
        /// <param name="messageSub">The message sub.</param>
        /// <param name="messageType">Type of the message.</param>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "testuser")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "legalintelligence")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.Core.Security.Cryptography.CryptoServiceProvider.GetSHA512Hash(System.String)")]
        private void IndexCommonTest(string text, string messageMain, string messageSub, MessageType messageType)
        {
            //Arrange
            MockWebContentServiceProxy.Expect(x => x.GetWebContentByKey(null)).Return(TestData.GeneratePasswordContents).IgnoreArguments();

            //Act
            var actual = _target.Index(CryptoServiceProvider.GetSHA512Hash(TestUserData.Email), CryptoServiceProvider.EncryptAES(TestUserData.UserId.ToString(CultureInfo.InvariantCulture)), text) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as GeneratePasswordViewModel;
            Assert.IsNotNull(viewModel, "Model should not be null");
            Assert.IsNotNull(viewModel.PublicActionMessage, "PublicActionMessage Model should not be null");
            Assert.AreEqual(messageMain, viewModel.PublicActionMessage.MessageMain, "Invalid Main Message");
            Assert.AreEqual(messageSub, viewModel.PublicActionMessage.MessageSub, "Invalid sub Message");
            Assert.AreEqual(messageType, viewModel.PublicActionMessage.MessageType, "Invalid Message Type");
        }


        /// <summary>
        /// Indexes the post common test.
        /// </summary>
        /// <param name="messageMain">The message main.</param>
        /// <param name="messageSub">The message sub.</param>
        /// <param name="messageType">Type of the message.</param>
        /// <param name="generatePasswordTestData">The generate password test data.</param>
        private void IndexPostCommonTest(string messageMain, string messageSub, MessageType messageType, Model.GeneratePasswordRequest generatePasswordTestData)
        {
            //Arrange
            MockWebContentServiceProxy.Expect(x => x.GetWebContentByKey(null)).Return(TestData.GeneratePasswordContents).IgnoreArguments();

            //Act
            var actual = _target.Index(generatePasswordTestData) as ViewResult;

            //Assert
            Assert.IsNotNull(actual);
            var viewModel = actual.Model as GeneratePasswordViewModel;
            Assert.IsNotNull(viewModel);
            Assert.IsNotNull(viewModel.PublicActionMessage);
            Assert.AreEqual(messageMain, viewModel.PublicActionMessage.MessageMain);
            Assert.AreEqual(messageSub, viewModel.PublicActionMessage.MessageSub);
            Assert.AreEqual(messageType, viewModel.PublicActionMessage.MessageType);
        }

        #endregion
    }
}
