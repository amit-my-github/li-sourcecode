using LI.Core.Common.Constants;
using LI.Model.BusinessModel.Logging;
using LI.Model.BusinessModel.User;
using LI.ServiceProxy.Logging;
using LI.ServiceProxy.User;
using LI.WebApi.Controllers.Version2.User;
using LI.WebApi.Core.Constants;
using LI.WebApi.Core.Controllers;
using LI.WebApi.Implementation.User;
using LI.WebApi.Test.TestConfiguration;
using LI.WebApi.Test.TestConfiguration.Controllers;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Globalization;

namespace LI.WebApi.Test.Implementation.User
{
    /// <summary>
    /// Automatic login token service test class
    /// </summary>
    /// <seealso cref="TestBase" />
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1726:UsePreferredTerms", MessageId = "Login")]
    [TestClass]
    public class AutoLoginTokenServiceTest : TestBase
    {

        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IAutoLoginTokenService _target;

        /// <summary>
        /// The mock automatic login token service proxy
        /// </summary>
        private Mock<IAutoLoginTokenServiceProxy> _mockAutoLoginTokenServiceProxy;

        /// <summary>
        /// The mock logging service proxy
        /// </summary>
        private Mock<ILoggingServiceProxy> _mockLoggingServiceProxy;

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
            _mockAutoLoginTokenServiceProxy = new Mock<IAutoLoginTokenServiceProxy>();
            _mockAutoLoginTokenServiceProxy.SetupAllProperties();

            _mockLoggingServiceProxy = new Mock<ILoggingServiceProxy>();
            _mockLoggingServiceProxy.SetupAllProperties();

            var controller = new UserV2Controller();
            var apiControllerMockup = new ApiControllerMockup<BaseApiController>(controller, "user", new Uri("https://localhost/LIWebApi/user"));
            apiControllerMockup.SetRequestHeader(Headers.SubSiteCode, SubSiteCode.LegalIntelligence);
            apiControllerMockup.Set();
            _target = new AutoLoginTokenService(_mockAutoLoginTokenServiceProxy.Object, _mockLoggingServiceProxy.Object) { Controller = controller };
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

        #region Methods

        /// <summary>
        /// Scenario: Test "IsAuthorized" method when company not allowed to use this feature.
        /// Expectation: Result should be match with expected result.
        /// </summary>
        [TestMethod]
        public void IsAuthorizedWithStatusTest()
        {
            //Arrange
            _mockAutoLoginTokenServiceProxy.Setup(x => x.IsAuthorized(It.IsAny<int>())).Returns(ResponseStatus.NotAllowedToLoginViaAutoLoginToken);

            //Act
            var actual = _target.IsAuthorized();

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(string.Equals(actual, ResponseStatus.NotAllowedToLoginViaAutoLoginToken, StringComparison.OrdinalIgnoreCase));
        }

        /// <summary>
        /// Scenario: Test "IsAuthorized" method
        /// Expectation: Result should be match with expected result.
        /// </summary>
        [TestMethod]
        public void IsAuthorizedTest()
        {
            //Arrange
            _mockAutoLoginTokenServiceProxy.Setup(x => x.IsAuthorized(It.IsAny<int>())).Returns(string.Empty);

            //Act
            var actual = _target.IsAuthorized();

            //Assert
            Assert.IsTrue(string.IsNullOrWhiteSpace(actual));
        }

        /// <summary>
        /// Scenario: Test "GenerateToken" method with invalid email address
        /// Expectation: Result should be match with expected result.
        /// </summary>
        [TestMethod]
        public void GenerateTokenWithInvalidEmailAddressTest()
        {
            //Act
            var actual = _target.GenerateToken(string.Empty);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(string.Equals(actual.Status, ResponseStatus.InvalidEmail, StringComparison.OrdinalIgnoreCase));
        }

        /// <summary>
        /// Scenario: Test "GenerateToken" method when company setup with not allowed to create new user account
        /// Expectation: Result should be match with expected result.
        /// </summary>
        [TestMethod]
        public void GenerateTokenWhenCompanyNotAllowedToCreateNewUserTest()
        {
            //Arrange
            _mockAutoLoginTokenServiceProxy.Setup(x => x.GenerateToken(It.IsAny<AutoLoginTokenRequest>())).Returns(new AutoLoginTokenResponse {Status = ResponseStatus.NotAllowedToCreateNewUserForAutoLogin});

            //Act
            var actual = _target.GenerateToken("manish.solanki@thegatewaycorp.comx");

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(string.Equals(actual.Status, ResponseStatus.NotAllowedToCreateNewUserForAutoLogin, StringComparison.OrdinalIgnoreCase));
            _mockLoggingServiceProxy.Verify(x => x.LogAppUsageEvent(It.IsAny<AppUsageLogRequest>()), Times.Never);
        }


        /// <summary>
        /// Scenario: Test "GenerateToken" method
        /// Expectation: Result should be match with expected result.
        /// </summary>
        [TestMethod]
        public void GenerateTokenTest()
        {
            //Arrange
            _mockAutoLoginTokenServiceProxy.Setup(x => x.GenerateToken(It.IsAny<AutoLoginTokenRequest>())).Returns(new AutoLoginTokenResponse {Status = ResponseStatus.Success, UserId = 114908});
            
            //Act
            var actual = _target.GenerateToken("manish.solanki@thegatewaycorp.comx");

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(!string.IsNullOrWhiteSpace(actual.Token));
            Assert.IsTrue(string.Equals(actual.Status, ResponseStatus.Success, StringComparison.OrdinalIgnoreCase));
            var actualExpiredOn = DateTime.ParseExact(actual.ExpiredOn, DateFormat.Utc, CultureInfo.InvariantCulture);
            Assert.IsNotNull(actualExpiredOn);
            Assert.AreNotEqual(DateTime.MinValue, actualExpiredOn);
            _mockLoggingServiceProxy.Verify(x => x.LogAppUsageEvent(It.IsAny<AppUsageLogRequest>()), Times.Once);
        }

        #endregion

    }
}
