using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Model.BusinessModel.User;
using LI.ServiceProxy.User;
using LI.WebApi.Core.Constants;
using LI.WebApi.Core.Security;
using LI.WebApi.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System.Collections.Generic;

namespace LI.WebApi.Test.Core.Security
{
    /// <summary>
    /// Client authentication test class
    /// </summary>
    [TestClass]
    public class ClientAuthenticationTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IClientAuthentication _target;

        /// <summary>
        /// The mock authentication service proxy
        /// </summary>
        private Mock<IAuthenticationServiceProxy> _mockAuthenticationServiceProxy;

        /// <summary>
        /// The mock user settings service proxy
        /// </summary>
        private Mock<IUserSettingServiceProxy> _mockUserSettingServiceProxy;

        #endregion

        #region Properties

        /// <summary>
        ///Gets or sets the test context which provides
        ///information about and functionality for the current test run.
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
            _mockAuthenticationServiceProxy = new Mock<IAuthenticationServiceProxy>();
            _mockUserSettingServiceProxy=new Mock<IUserSettingServiceProxy>();
            _target = new ClientAuthentication
            {
                AuthenticationService = _mockAuthenticationServiceProxy.Object,
                UserSettingServiceProxy = _mockUserSettingServiceProxy.Object
            };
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
        /// Scenario: Test "Authenticate" method with valid client
        /// Expectation: Result should be true.
        /// </summary>
        [TestMethod]
        public void AuthenticateTest()
        {
            //Arrange
            const string clientId = "test@li.com";
            const string clientSecret = "C6402106-F190-42E4-B276-6F646C51E79B";
            const string subSiteCode = SubSiteCode.LegalIntelligence;
            const string uiCultureCode = CultureCode.DutchNetherlands;
            const bool expected = true;
            _mockAuthenticationServiceProxy.Setup(x => x.IsValidApiUser(It.IsAny<ApiUserAuthenticationRequest>())).Returns(true);

            //Act
            var actual = _target.Authenticate(clientId, clientSecret, subSiteCode, uiCultureCode);

            //Assert
            Assert.AreEqual(expected, actual.Result);
        }

        /// <summary>
        /// Scenario: Test "Authenticate" method with with null clientId
        /// Expectation: Result should be false.
        /// </summary>
        [TestMethod]
        public void AuthenticateWithNullClientIdTest()
        {
            //Arrange
            const string clientId = null;
            const string clientSecret = "C6402106-F190-42E4-B276-6F646C51E79B";
            const string subSiteCode = SubSiteCode.LegalIntelligence;
            const string uiCultureCode = CultureCode.DutchNetherlands;
            const bool expected = false;
           
            //Act
            var actual = _target.Authenticate(clientId, clientSecret, subSiteCode, uiCultureCode);

            //Assert
            Assert.AreEqual(expected, actual.Result);
        }

        /// <summary>
        /// Scenario: Test "Authenticate" method with with null clientSecret
        /// Expectation: Result should be false.
        /// </summary>
        [TestMethod]
        public void AuthenticateWithNullClientSecretTest()
        {
            //Arrange
            const string clientId = "test@li.com";
            const string clientSecret = null;
            const string subSiteCode = SubSiteCode.LegalIntelligence;
            const string uiCultureCode = CultureCode.DutchNetherlands;
            const bool expected = false;
            
            //Act
            var actual = _target.Authenticate(clientId, clientSecret, subSiteCode, uiCultureCode);

            //Assert
            Assert.AreEqual(expected, actual.Result);
        }

        /// <summary>
        /// Scenario: Test "GetApiUserDetail" method with valid client
        /// Expectation: Result should be match with expected result.
        /// </summary>
        [TestMethod]
        public void GetApiUserDetailTest()
        {
            //Arrange
            const string clientId = "test@li.com";
            const string subSiteCode = SubSiteCode.LegalIntelligence;
            const string uiCultureCode = CultureCode.DutchNetherlands;
            var apiUser = new ApiUser {EmailAddress = clientId, UserId = 11109};
            apiUser.AccessibleSubSites.AddRange(new List<string> { SubSiteCode.LegalIntelligence });
            _mockAuthenticationServiceProxy.Setup(x => x.GetApiUserDetail(clientId)).Returns(apiUser);

            //Act
            var actual = _target.GetApiUserDetail(clientId, subSiteCode, uiCultureCode);

            //Assert
            Assert.IsNotNull(actual.Result);
            Assert.AreEqual(clientId, actual.Result.EmailAddress);
            Assert.AreEqual(11109, actual.Result.UserId);
        }

        /// <summary>
        /// Scenario: Test "ValidateUserEmailTest" method with valid email
        /// Expectation: Result should be true.
        /// </summary>
        [TestMethod]
        public void ValidateUserEmailTest()
        {
            //Arrange
            const string clientId = "test@li.com";
            const int userId = 10;
            _mockUserSettingServiceProxy.Setup(x => x.GetEmailByUserId(userId)).Returns(clientId);

            //Act
            var actual = _target.ValidateUserEmail(userId, clientId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(true, actual);
        }

        /// <summary>
        /// Scenario: Test "NotValidateUserEmailTest" method with check Invalid email
        /// Expectation: Result should be false.
        /// </summary>
        [TestMethod]
        public void NotValidateUserEmailTest()
        {
            //Arrange
            const string clientId = "test@li.com";
            const string email = "test1@li.com";
            const int userId = 10;
            _mockUserSettingServiceProxy.Setup(x => x.GetEmailByUserId(userId)).Returns(email);

            //Act
            var actual = _target.ValidateUserEmail(userId, clientId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(false, actual);
        }

        /// <summary>
        /// Scenario: Test "GetApiUserDetail" method with null clientId
        /// Expectation: Result should be match with expected result.
        /// </summary>
        [TestMethod]
        public void GetApiUserDetailWithNullClientIdTest()
        {
            //Arrange
            const string clientId = null;
            const string subSiteCode = SubSiteCode.LegalIntelligence;
            const string uiCultureCode = CultureCode.DutchNetherlands;

            //Act
            var actual = _target.GetApiUserDetail(clientId, subSiteCode, uiCultureCode);

            //Assert
            Assert.IsNull(actual.Result);
        }

        /// <summary>
        /// Scenario: Test "GetIdentity" method
        /// Expectation: Result should be match with expected result.
        /// </summary>
        [TestMethod]
        public void GetIdentityTest()
        {
            //Arrange
            var user = new ApiUser {EmailAddress = "test@li.com", UserId = 11109};
            user.AccessibleSubSites.AddRange(new List<string> { SubSiteCode.LegalIntelligence });
            const string authenticationType = "Bearer";

            //Act
            var actual = _target.GetIdentity(user, authenticationType);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.FindFirst(x => x.Type == IdentityKeys.ClientId));
            Assert.IsNotNull(actual.FindFirst(x => x.Type == IdentityKeys.UserId));
            Assert.IsNotNull(actual.FindFirst(x => x.Type == IdentityKeys.Roles));
            Assert.IsNotNull(actual.FindFirst(x => x.Type == IdentityKeys.AccessibleSubSites));
        }

        #endregion
    }
}
