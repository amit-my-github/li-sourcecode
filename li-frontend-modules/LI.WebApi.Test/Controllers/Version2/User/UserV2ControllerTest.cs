using LI.Core.Common.Constants;
using LI.WebApi.Controllers.Version2.User;
using LI.WebApi.Core.Constants;
using LI.WebApi.Core.Filters;
using LI.WebApi.Core.Security;
using LI.WebApi.Implementation.User;
using LI.WebApi.Models.Version2.User;
using LI.WebApi.Test.TestConfiguration;
using LI.WebApi.Test.TestConfiguration.Controllers;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Net;
using System.Net.Http;
using System.Web.Http.Results;

namespace LI.WebApi.Test.Controllers.Version2.User
{
    /// <summary>
    /// User v2 controller test class
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class UserV2ControllerTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private UserV2Controller _target;
        
        /// <summary>
        /// The mock automatic login token service
        /// </summary>
        private Mock<IAutoLoginTokenService> _mockAutoLoginTokenService;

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
            _mockAutoLoginTokenService = new Mock<IAutoLoginTokenService>();
            _target = new UserV2Controller
            {
                AutoLoginTokenService = _mockAutoLoginTokenService.Object
            };
            var apiControllerMockup = new ApiControllerMockup<UserV2Controller>(_target, "user", new Uri("https://localhost/LIWebApi/user/token/generate"));
            apiControllerMockup.SetRequestHeader(Headers.SubSiteCode, SubSiteCode.DefaultSubSiteCode);
            apiControllerMockup.Set();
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

        #region Test Methods

        /// <summary>
        /// Scenario: Test method when there is request made with empty email address.
        /// Expectation: Result should be match with expected result.
        /// </summary>
        [TestMethod]
        public void GenerateTokenRequestWithoutEmailAddressTest()
        {
            //Act
            var actual = _target.GetAutoLoginToken(string.Empty);

            //Assert
            Assert.IsNotNull(actual);
            var actualResponse = (actual as ResponseMessageResult)?.Response;
            Assert.IsNotNull(actualResponse);
            Assert.AreEqual(HttpStatusCode.BadRequest, actualResponse.StatusCode);
            var validationError = actualResponse.Content as ObjectContent<ValidationError>;
            Assert.IsNotNull(validationError);
            var validationMessages = validationError.Value as ValidationError;
            Assert.IsNotNull(validationMessages);
            Assert.AreEqual("Email address is either empty or not valid.", validationMessages.Message);
        }

        /// <summary>
        /// Scenario: Test method when there is request made with not authorization of auto login allowed for user.
        /// Expectation: Result should be match with expected result.
        /// </summary>
        [TestMethod]
        public void GenerateTokenRequestWithNotAuthorizedAccessTest()
        {
            //Arrange
            _mockAutoLoginTokenService.Setup(x => x.IsAuthorized()).Returns(ResponseStatus.NotAllowedToLoginViaAutoLoginToken);

            //Act
            var actual = _target.GetAutoLoginToken("manish.solanki@thegatewaycorp.comx");

            //Assert
            Assert.IsNotNull(actual);
            var actualResponse = (actual as ResponseMessageResult)?.Response;
            Assert.IsNotNull(actualResponse);
            Assert.AreEqual(HttpStatusCode.Unauthorized, actualResponse.StatusCode);
            var authorizationError = actualResponse.Content as ObjectContent<AuthorizationError>;
            Assert.IsNotNull(authorizationError);
            var authorizationMessage = authorizationError.Value as AuthorizationError;
            Assert.IsNotNull(authorizationMessage);
            Assert.AreEqual("NOT_ALLOWED_TO_LOGIN_VIA_AUTO_LOGIN_TOKEN", authorizationMessage.Message);
        }

        /// <summary>
        /// Scenario: Test method when there is request made with empty email address.
        /// Expectation: Result should be match with expected result.
        /// </summary>
        [TestMethod]
        public void GenerateTokenRequestTest()
        {
            //Arrange
            _mockAutoLoginTokenService.Setup(x => x.IsAuthorized()).Returns(string.Empty);
            _mockAutoLoginTokenService.Setup(x => x.GenerateToken("manish.solanki@thegatewaycorp.comx")).Returns(AutoLoginTokenResponse);

            //Act
            var actual = _target.GetAutoLoginToken("manish.solanki@thegatewaycorp.comx");

            //Assert
            Assert.IsNotNull(actual);
            var actualResponse = actual as OkNegotiatedContentResult<AutoLoginTokenResponse>;
            Assert.IsNotNull(actualResponse);
            var content = actualResponse.Content;
            Assert.IsNotNull(content);
            Assert.IsTrue(string.Equals(ResponseStatus.Success, content.Status, StringComparison.OrdinalIgnoreCase));
            Assert.AreEqual("M3fxyk%2Fohzd59LBTxOZOTQzG9enhLqWCp7zGHaxcW%2BJWakjOCBTLy7Hx%2BjLOf9VB6dqSewMBjJOkAQxlDYzDO42IPNWsPx2VoIw36c3EkG4%3D", content.Token);
            Assert.AreEqual("2020-12-29T11:20:34.256Z", content.ExpiredOn);
        }

        #endregion

        #region Test data

        /// <summary>
        /// Gets the automatic login token response.
        /// </summary>
        /// <value>
        /// The automatic login token response.
        /// </value>
        private static AutoLoginTokenResponse AutoLoginTokenResponse => new AutoLoginTokenResponse
        {
            Status = ResponseStatus.Success,
            Token = "M3fxyk%2Fohzd59LBTxOZOTQzG9enhLqWCp7zGHaxcW%2BJWakjOCBTLy7Hx%2BjLOf9VB6dqSewMBjJOkAQxlDYzDO42IPNWsPx2VoIw36c3EkG4%3D",
            ExpiredOn = "2020-12-29T11:20:34.256Z"
        };

        #endregion

    }
}
