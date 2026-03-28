using LI.Core.Common.Constants;
using LI.Web.Controllers.User;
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
    /// Test class for Email Verified controller 
    /// </summary>
    [TestClass]
    public class EmailVerifiedControllerTest : TestBase
    {
        #region Member variables

        /// <summary>
        ///  The target controller
        /// </summary>
        private EmailVerifiedController _target;

        /// <summary>
        /// The valid query string
        /// </summary>
        private const string ValidQueryString = "3QXC7id02AKJifcohqHSOQ==";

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
            _target = new EmailVerifiedController
            {
                WebContentService = MockWebContentServiceProxy,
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
        /// Scenario: Test Index action for valid query string token
        /// Expectation: Method should return message for verified email 
        /// </summary>
        [TestMethod]
        public void IndexWithValidQueryStringTokenTest()
        {
            // Arrange
            MockWebContentServiceProxy.Expect(x => x.GetWebContentByKeys(null)).Return(TestData.EmailVerifiedContents).IgnoreArguments();
            MockUserManagementServiceProxy.Expect(x => x.VerifyEmailAddress(0, "abc@user.com")).Return(TestData.GetEmailVerificationResponseData(false)).IgnoreArguments();

            // Act
            var actual = _target.Index(ValidQueryString, "NLaly7EA8GIqzgZrXwXVAoY/zkNTDYDRXrjoRdis3GCk9kvRDDvWyN0si+1fGFcr") as ViewResult;

            // Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as EmailVerifiedViewModel;
            Assert.IsNotNull(viewModel, "view Model should not be null");
            Assert.AreEqual(TestData.EmailVerifiedContents[ContentKey.EmailVerifiedContent], viewModel.Content, "Invalid Email Verified Content");
        }

        /// <summary>
        /// Scenario: Test Index action for already verified email 
        /// Expectation: Method should return message for already verified email 
        /// </summary>
        [TestMethod]
        public void IndexWithTrueUserStatusTest()
        {
            // Arrange
            MockWebContentServiceProxy.Expect(x => x.GetWebContentByKeys(null)).Return(TestData.EmailVerifiedContents).IgnoreArguments();
            MockUserManagementServiceProxy.Expect(x => x.VerifyEmailAddress(0,"abc@user.com")).Return(TestData.GetEmailVerificationResponseData(true)).IgnoreArguments();

            // Act
            var actual = _target.Index(ValidQueryString, "NLaly7EA8GIqzgZrXwXVAoY/zkNTDYDRXrjoRdis3GCk9kvRDDvWyN0si+1fGFcr") as ViewResult;
            
            // Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as EmailVerifiedViewModel;
            Assert.IsNotNull(viewModel, "Model should not be null");
            Assert.IsNotNull(viewModel.PublicActionMessage, "PublicActionMessage Model should not be null");
            Assert.AreEqual(TextResources.EmailVerifiedEmailAlreadyVerifiedMain, viewModel.PublicActionMessage.MessageMain, "Invalid Main Message");
            Assert.AreEqual(TextResources.EmailVerifiedEmailAlreadyVerifiedSub, viewModel.PublicActionMessage.MessageSub, "Invalid sub Message");
            Assert.AreEqual(MessageType.Error, viewModel.PublicActionMessage.MessageType, "Invalid Message Type");
        }

        /// <summary>
        /// Scenario: Test Index action for null response
        /// Expectation: Method should return message for user not found
        /// </summary>
        [TestMethod]
        public void IndexWithNullResponseTest()
        {
            // Arrange
            MockWebContentServiceProxy.Expect(x => x.GetWebContentByKeys(null)).Return(TestData.EmailVerifiedContents).IgnoreArguments();
            MockUserManagementServiceProxy.Expect(x => x.VerifyEmailAddress(0, "abc@user.com")).Return(null).IgnoreArguments();

            // Act
            // Act
            var actual = _target.Index(ValidQueryString, "NLaly7EA8GIqzgZrXwXVAoY/zkNTDYDRXrjoRdis3GCk9kvRDDvWyN0si+1fGFcr") as ViewResult;

            // Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as EmailVerifiedViewModel;
            Assert.IsNotNull(viewModel, "Model should not be null");
            Assert.IsNotNull(viewModel.PublicActionMessage, "PublicActionMessage Model should not be null");
            Assert.AreEqual(TextResources.UserNotFoundMain, viewModel.PublicActionMessage.MessageMain, "Invalid Main Message");
            Assert.AreEqual(TextResources.UserNotFoundSub, viewModel.PublicActionMessage.MessageSub, "Invalid sub Message");
            Assert.AreEqual(MessageType.Error, viewModel.PublicActionMessage.MessageType, "Invalid Message Type");
            
        }

        #endregion

    }
}
