using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Model.BusinessModel.Logging;
using LI.Model.BusinessModel.User;
using LI.ServiceProxy.Logging;
using LI.ServiceProxy.User;
using LI.WebApi.Core.Constants;
using LI.WebApi.Core.Providers;
using LI.WebApi.Core.Security;
using LI.WebApi.Test.TestConfiguration;
using Microsoft.Owin;
using Microsoft.Owin.Security.OAuth;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace LI.WebApi.Test.Core.Providers
{
    /// <summary>
    /// Client credentials authorization server provider test class
    /// </summary>
    [TestClass]
    public class ClientCredentialsAuthorizationServerProviderTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private ClientCredentialsAuthorizationServerProvider _target;

        /// <summary>
        /// The mock authentication service proxy
        /// </summary>
        private Mock<IAuthenticationServiceProxy> _mockAuthenticationServiceProxy;

        /// <summary>
        /// The mock logging service proxy
        /// </summary>
        private Mock<ILoggingServiceProxy> _mockLoggingServiceProxy;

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
            _mockLoggingServiceProxy = new Mock<ILoggingServiceProxy>();
            _target = new ClientCredentialsAuthorizationServerProvider
                {
                    ClientAuthenticationService = new ClientAuthentication
                        {
                            AuthenticationService = _mockAuthenticationServiceProxy.Object,
                            LoggingService = _mockLoggingServiceProxy.Object
                        }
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
        /// Scenario: Test "ValidateClientAuthentication" method with valid client
        /// Expectation: Result should be match with expected result.
        /// </summary>
        [TestMethod]
        public void ValidateClientAuthenticationTest()
        {
            //Arrange
            IOwinContext owinContext = new OwinContext();
            var formData = new Dictionary<string,string[]> {{"grant_type", new[] {"client_credentials"}}, {"client_id", new[] {"test@li.com"}}, {"client_secret", new[] {"C6402106-F190-42E4-B276-6F646C51E79B"}}};
            var context = new OAuthValidateClientAuthenticationContext(owinContext, new OAuthAuthorizationServerOptions(), new FormCollection(formData));
            context.Request.Headers.Add(Headers.SubSiteCode, new[] { SubSiteCode.LegalIntelligence });
            _mockAuthenticationServiceProxy.Setup(x => x.IsValidApiUser(It.IsAny<ApiUserAuthenticationRequest>())).Returns(true);

            //Act
            var actual = _target.ValidateClientAuthentication(context);

            //Assert
            Assert.AreEqual(TaskStatus.RanToCompletion, actual.Status);
            Assert.AreEqual(true, context.IsValidated);
        }

        /// <summary>
        /// Scenario: Test "ValidateClientAuthentication" method with invalid client
        /// Expectation: Result should be match with expected result.
        /// </summary>
        [TestMethod]
        public void ValidateClientAuthenticationWithInvalidClientTest()
        {
            //Arrange
            IOwinContext owinContext = new OwinContext();
            var formData = new Dictionary<string, string[]> { { "grant_type", new[] { "client_credentials" } }, { "client_id", new[] { "test@li.com" } } };
            var context = new OAuthValidateClientAuthenticationContext(owinContext, new OAuthAuthorizationServerOptions(), new FormCollection(formData));
            context.Request.Headers.Add(Headers.SubSiteCode, new[] { SubSiteCode.LegalIntelligence });
            _mockLoggingServiceProxy.Setup(x => x.LogSecurityEvent(It.IsAny<SecurityLogRequest>())).Verifiable();

            //Act
            var actual = _target.ValidateClientAuthentication(context);

            //Assert
            Assert.AreEqual(TaskStatus.RanToCompletion, actual.Status);
            Assert.AreEqual(false, context.IsValidated);
            _mockLoggingServiceProxy.Verify(x => x.LogSecurityEvent(It.IsAny<SecurityLogRequest>()), Times.AtLeastOnce);
        }

        /// <summary>
        /// Scenario: Test "GrantClientCredentials" method with valid client
        /// Expectation: Result should be match with expected result.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void GrantClientCredentialsTest()
        {
            //Arrange
            IOwinContext owinContext = new OwinContext();
            const string clientId = "test@li.com";
            var options = new OAuthAuthorizationServerOptions { AuthenticationType = "Bearer" };
            var context = new OAuthGrantClientCredentialsContext(owinContext, options, clientId, new List<string>());
            context.Request.Headers.Add(Headers.SubSiteCode, new[] { SubSiteCode.LegalIntelligence });
            var apiUser = new ApiUser {EmailAddress = clientId, UserId = 11109};
            apiUser.AccessibleSubSites.AddRange(new List<string> { SubSiteCode.LegalIntelligence });
            _mockAuthenticationServiceProxy.Setup(x => x.GetApiUserDetail(clientId)).Returns(apiUser);
            _mockLoggingServiceProxy.Setup(x => x.LogSecurityEvent(It.IsAny<SecurityLogRequest>())).Verifiable();

            //Act
            var actual = _target.GrantClientCredentials(context);

            //Assert
            Assert.AreEqual(TaskStatus.RanToCompletion, actual.Status);
            Assert.AreEqual(true, context.IsValidated);
            Assert.AreEqual(false, context.HasError);
            Assert.IsNotNull(context.Ticket.Identity);
            Assert.IsNotNull(context.Ticket.Identity.FindFirst(x => x.Type == IdentityKeys.ClientId));
            Assert.IsNotNull(context.Ticket.Identity.FindFirst(x => x.Type == IdentityKeys.UserId));
            Assert.IsNotNull(context.Ticket.Identity.FindFirst(x => x.Type == IdentityKeys.Roles));
            _mockLoggingServiceProxy.Verify(x => x.LogSecurityEvent(It.IsAny<SecurityLogRequest>()), Times.AtLeastOnce);
        }

        /// <summary>
        /// Scenario: Test "GrantClientCredentials" method with null clientId
        /// Expectation: Result should be match with expected result.
        /// </summary>
        [TestMethod]
        public void GrantClientCredentialsWithNullClientIdTest()
        {
            //Arrange
            IOwinContext owinContext = new OwinContext();
            const string clientId = null;
            var options = new OAuthAuthorizationServerOptions { AuthenticationType = "Bearer" };
            var context = new OAuthGrantClientCredentialsContext(owinContext, options, clientId, new List<string>());
            context.Request.Headers.Add(Headers.SubSiteCode, new[] { SubSiteCode.LegalIntelligence });
            _mockLoggingServiceProxy.Setup(x => x.LogSecurityEvent(It.IsAny<SecurityLogRequest>())).Verifiable();
            
            //Act
            var actual = _target.GrantClientCredentials(context);

            //Assert
            Assert.AreEqual(TaskStatus.RanToCompletion, actual.Status);
            Assert.AreEqual(false, context.IsValidated);
            Assert.AreEqual(true, context.HasError);
            Assert.AreEqual(ErrorCodes.InvalidGrant, context.Error);
            _mockLoggingServiceProxy.Verify(x => x.LogSecurityEvent(It.IsAny<SecurityLogRequest>()), Times.AtLeastOnce);
        }

        /// <summary>
        /// Scenario: Test "GrantClientCredentials" method with invalid client
        /// Expectation: Result should be match with expected result.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void GrantClientCredentialsWithInvalidClientTest()
        {
            //Arrange
            IOwinContext owinContext = new OwinContext();
            const string clientId = "test@li.com";
            var options = new OAuthAuthorizationServerOptions { AuthenticationType = "Bearer" };
            var context = new OAuthGrantClientCredentialsContext(owinContext, options, clientId, new List<string>());
            context.Request.Headers.Add(Headers.SubSiteCode, new[] { SubSiteCode.LegalIntelligence });
            _mockAuthenticationServiceProxy.Setup(x => x.GetApiUserDetail(clientId)).Returns<ApiUser>(null);
            _mockLoggingServiceProxy.Setup(x => x.LogSecurityEvent(It.IsAny<SecurityLogRequest>())).Verifiable();

            //Act
            var actual = _target.GrantClientCredentials(context);

            //Assert
            Assert.AreEqual(TaskStatus.RanToCompletion, actual.Status);
            Assert.AreEqual(false, context.IsValidated);
            Assert.AreEqual(true, context.HasError);
            Assert.AreEqual(ErrorCodes.InvalidGrant, context.Error);
            _mockLoggingServiceProxy.Verify(x => x.LogSecurityEvent(It.IsAny<SecurityLogRequest>()), Times.AtLeastOnce);
        }

        /// <summary>
        /// Scenario: Test "GrantClientCredentials" method with invalid role
        /// Expectation: Result should be match with expected result.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void GrantClientCredentialsWithoutRoleTest()
        {
            //Arrange
            IOwinContext owinContext = new OwinContext();
            const string clientId = "test@li.com";
            var options = new OAuthAuthorizationServerOptions { AuthenticationType = "Bearer" };
            var context = new OAuthGrantClientCredentialsContext(owinContext, options, clientId, new List<string>());
            context.Request.Headers.Add(Headers.SubSiteCode, new[] { SubSiteCode.LegalIntelligence });
            _mockAuthenticationServiceProxy.Setup(x => x.GetApiUserDetail(clientId)).Returns(new ApiUser { EmailAddress = clientId, UserId = 11109 });
            _mockLoggingServiceProxy.Setup(x => x.LogSecurityEvent(It.IsAny<SecurityLogRequest>())).Verifiable();

            //Act
            var actual = _target.GrantClientCredentials(context);

            //Assert
            Assert.AreEqual(TaskStatus.RanToCompletion, actual.Status);
            Assert.AreEqual(false, context.IsValidated);
            Assert.AreEqual(true, context.HasError);
            Assert.AreEqual(ErrorCodes.InvalidRole, context.Error);
            _mockLoggingServiceProxy.Verify(x => x.LogSecurityEvent(It.IsAny<SecurityLogRequest>()), Times.AtLeastOnce);
        }

        #endregion
    }
}
