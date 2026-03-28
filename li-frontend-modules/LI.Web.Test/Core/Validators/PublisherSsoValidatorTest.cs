using LI.Core.Common.Constants;
using LI.Model.BusinessModel.Publisher;
using LI.ServiceProxy.Company;
using LI.Web.Areas.Administrator.ViewModel;
using LI.Web.Core.General.WebEnums;
using LI.Web.Core.Resources;
using LI.Web.Core.Validators;
using LI.Web.Test.TestConfiguration;
using LI.Web.ViewModel;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Rhino.Mocks;
using System.Collections.Generic;

namespace LI.Web.Test.Core.Validators
{
    /// <summary>
    /// Publisher sso validations test class
    /// </summary>
    [TestClass]
    public class PublisherSsoValidatorTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private PublisherSsoValidator _target;

        /// <summary>
        /// The mock publisher sso validator
        /// </summary>
        private ISsoSamlManagementServiceProxy _mockSsoSamlManagementServiceProxy;

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the test context which provides information about and functionality for the current test run.
        /// </summary>
        /// <value>
        /// The test context.
        /// </value>
        public TestContext TestContext { get; set; }

        #endregion

        #region Additional test attributes

        /// <summary>
        /// the test initialize.
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _mockSsoSamlManagementServiceProxy = MockSsoSamlManagementServiceProxy;
            _target = new PublisherSsoValidator { SamlManagementServiceProxy = MockSsoSamlManagementServiceProxy };
            InitializeController(_target);
        }

        /// <summary>
        /// the test cleanup.
        /// </summary>
        [TestCleanup]
        public void MyTestCleanup()
        {
            CleanupTest();
        }

        #endregion

        #region Methods

        /// <summary>
        /// Scenario: check the entered data are valid for httpget and httppost protocol.
        /// Expectation: returns true if the data are valid for httpget and httppost protocol.
        ///</summary>
        [TestMethod]
        public void IsValidPublisherSsoForHttpGetTest()
        {
            //Arrange
            var savePublisherSsoViewModel = new SavePublisherSsoViewModel
            {
                Id = 1,
                Name = "Kluwer GA new",
                Enabled = true,
                Protocol = PublisherSsoRequestProtocol.HttpGet,
                AgentConfigFilePath = "LI_Web\agent-config_IdP.txt",
                UrlPrefixes = PublisherSsoUrlPrefix,
                UrlParameters = "idp=SP-LI",
                FrontEndActionMessageViewModel = new FrontEndActionMessageViewModel
                {
                    MessageType = MessageType.Error,
                    Message = TextResources.AdminPublisherSsoDetailErrorMessage,
                },
                SessionRequestUrl = "http://www.berghauserpont.nl/__sso/start.php?id={1}",
                SessionRequestId = "PHPSESSID",
            };

            //Act
            var actual = _target.IsValid(savePublisherSsoViewModel);

            //Assert
            Assert.IsTrue(actual);
        }

        /// <summary>
        /// Scenario: check the entered data are valid for soap protocol.
        /// Expectation: returns true if the data are valid for soap protocol.
        ///</summary>
        [TestMethod]
        public void IsValidPublisherSsoForSoapTest()
        {
            //Arrange
            var savePublisherSsoViewModelForSoap = new SavePublisherSsoViewModel
            {
                Id = 1,
                Name = "Kluwer GA new",
                Enabled = true,
                Protocol = PublisherSsoRequestProtocol.Soap,
                UseMtom = true,
                ExtraUrlParameter = "ex",
                SessionRequestUrl = "http://www.berghauserpont.nl/__sso/start.php?id={1}",
                SessionRequestId = "PHPSESSID",
                AgentConfigFilePath = "LI_Web\agent-config_IdP.txt",
                UrlPrefixes = PublisherSsoUrlPrefix,
                SoapFunctionName = "LoginUser2",
                SoapFunctionParameters = "username,password,applicationname",
                SoapFunctionValue = "418003,,{1},",
                SoapProxyClassFilePath = "NavigatorProWSIService.txt",
                SoapProxyClassType = "NavigatorProWSIService",
                UrlParameters = "idp=SP-LI",
                FrontEndActionMessageViewModel = new FrontEndActionMessageViewModel
                {
                    MessageType = MessageType.Error,
                    Message = TextResources.AdminPublisherSsoDetailErrorMessage,
                },
            };

            //Act
            var actual = _target.IsValid(savePublisherSsoViewModelForSoap);

            //Assert
            Assert.IsTrue(actual);
        }

        /// <summary>
        /// Scenario: check the entered data are valid for saml protocol.
        /// Expectation: returns true if the data are valid for saml protocol.
        ///</summary>
        [TestMethod]
        public void IsValidPublisherSsoForSamlTest()
        {
            //Arrange
            var savePublisherSsoViewModelForSaml = new SavePublisherSsoViewModel
                {
                    Id = 1,
                    Name = "Kluwer GA new",
                    Enabled = true,
                    Protocol = PublisherSsoRequestProtocol.Saml,
                    ExtraUrlParameter = "ex",
                    SsoSamlDetail = new List<SsoSamlData>
                    {
                        new SsoSamlData{ Id = 1,ParameterName = "username",ParameterValue = "{LI User}",},
                        new SsoSamlData{ Id = 2,ParameterName = "domain",ParameterValue = "{LegalIntelligence}",},
                    },
                    AgentConfigFilePath = "LI_Web\agent-config_IdP.txt",
                    UrlPrefixes = PublisherSsoUrlPrefix,
                    UrlParameters = "idp=SP-LI",
                    FrontEndActionMessageViewModel = new FrontEndActionMessageViewModel
                        {
                            MessageType = MessageType.Error,
                            Message = TextResources.AdminPublisherSsoDetailErrorMessage,
                        },
                };

            //Act
            var actual = _target.IsValid(savePublisherSsoViewModelForSaml);

            //Assert
            Assert.IsTrue(actual);
        }

        /// <summary>
        /// Scenario: check the entered data are valid for saml protocol.
        /// Expectation: returns true if the data are valid for saml protocol.
        ///</summary>
        [TestMethod]
        public void ValidateSamlValueForPublisherSsoWithValidValueTest()
        {
            //Act
            var actual = _target.IsValidSamlParameterValue("{Name}");

            //Assert
            Assert.IsTrue(actual);
        }

        /// <summary>
        /// Scenario: check the entered data are valid for saml value or not.
        /// Expectation: returns false if the data are invalid valid for saml value.
        ///</summary>
        [TestMethod]
        public void ValidateSamlValueForPublisherSsoWithInvalidValidValueTest()
        {
            //Act
            var actual = _target.IsValidSamlParameterValue("{Name");

            //Assert
            Assert.AreEqual(false, actual);
        }

        /// <summary>
        /// Scenario: check the entered data are valid for saml protocol.
        /// Expectation: returns true if the data are valid for saml protocol.
        ///</summary>
        [TestMethod]
        public void ValidateSamlValueForPublisherSsoTest()
        {
            //Arrange
            _mockSsoSamlManagementServiceProxy.Expect(x => x.ValidateSamlValue("Company", "Name")).Return(true).IgnoreArguments();

            //Act
            var actual = _target.IsValidSamlParameterValue("{$dbfield.Company.Name}");

            //Assert
            Assert.IsTrue(actual);
        }

        /// <summary>
        /// Scenario: check the entered data are valid for saml parameter value when enterd with user email domain format.
        /// Expectation: returns true if the data are valid for saml parameter.
        ///</summary>
        [TestMethod]
        public void ValidateSamlValueWithSamlDataUserEmailDomainTest()
        {
            //Act
            var actual = _target.IsValidSamlParameterValue("{$user.mailDomain}");

            //Assert
            Assert.IsTrue(actual);
        }

        /// <summary>
        /// Scenario: check the entered data are valid for saml parameter value when enterd with saml data company ssoid format.
        /// Expectation: returns true if the data are valid for saml parameter.
        ///</summary>
        [TestMethod]
        public void ValidateSamlValueWithSamlDataCompanySsoIdTest()
        {
            //Act
            var actual = _target.IsValidSamlParameterValue("{$companySSOID}");

            //Assert
            Assert.IsTrue(actual);
        }

        /// <summary>
        /// Scenario: check the entered data are valid for saml parameter value when enterd with saml data user guid format.
        /// Expectation: returns true if the data are valid for saml parameter.
        ///</summary>
        [TestMethod]
        public void ValidateSamlValueWithSamlDataUserGuidTest()
        {
            //Act
            var actual = _target.IsValidSamlParameterValue("{$user.guid}");

            //Assert
            Assert.IsTrue(actual);
        }

        /// <summary>
        /// Scenario: check the entered data are valid for OAuthPasswordGrantSdu method.
        /// Expectation: returns true if the data are valid for OAuthPasswordGrantSdu method.
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Sdu")]
        [TestMethod]
        public void IsValidPublisherSsoForOAuthPasswordGrantSduTest()
        {
            //Arrange
            var savePublisherSsoViewModel = new SavePublisherSsoViewModel
            {
                Id = 1,
                Name = "SDU OAuth password grant",
                Enabled = true,
                Protocol = PublisherSsoRequestProtocol.OAuthPasswordGrantSdu,
                UrlPrefixes = PublisherSsoUrlPrefix,
                SessionRequestUrl = "https://sdu-cic.demo.clearstone.nl/identity/connect/token",
                OAuthScope = "new",
                OAuthUserName = "test",
                OAuthPassword = "welcome"
            };

            //Act
            var actual = _target.IsValid(savePublisherSsoViewModel);

            //Assert
            Assert.IsTrue(actual);
        }

        /// <summary>
        /// Scenario: check the entered data are valid for OAuthClientCredential method.
        /// Expectation: returns true if the data are valid for OAuthClientCredential method.
        ///</summary>
        [TestMethod]
        public void IsValidPublisherSsoForOAuthClientCredentialTest()
        {
            //Arrange
            var savePublisherSsoViewModel = new SavePublisherSsoViewModel
            {
                Id = 1,
                Name = "OAuthClientCredential",
                Enabled = true,
                Protocol = PublisherSsoRequestProtocol.OAuthClientCredential,
                UrlPrefixes = PublisherSsoUrlPrefix,
                SessionRequestUrl = "https://ontwikkel.omgevingsweb.nl/oauth/token/",
                SessionRequestId = "li_token",
                OAuthUserName = "2i4fU3LoNuOiJ21DVIpx1U0riBvMDnRhlwdmr8bK",
                OAuthPassword = "gWNML40Kz5iRiAue612LL5DLiZXoahSdLOuIyN9e"
            };

            //Act
            var actual = _target.IsValid(savePublisherSsoViewModel);

            //Assert
            Assert.IsTrue(actual);
        }

        /// <summary>
        /// Scenario: check the entered data are valid for OAuthPasswordGrantBju method.
        /// Expectation: returns true if the data are valid for OAuthPasswordGrantBju method.
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Bju")]
        [TestMethod]
        public void IsValidPublisherSsoForOAuthPasswordGrantBjuTest()
        {
            //Arrange
            var savePublisherSsoViewModel = new SavePublisherSsoViewModel
            {
                Id = 1,
                Name = "BJU OAuth password grant",
                Enabled = true,
                Protocol = PublisherSsoRequestProtocol.OAuthPasswordGrantBju,
                UrlPrefixes = PublisherSsoUrlPrefix,
                SessionRequestUrl = "https://acc-account.boom.nl/auth/realms/boom/protocol/openid-connect/token",
                OAuthScope = "new",
                OAuthUserName = "test",
                OAuthPassword = "welcome"
            };

            //Act
            var actual = _target.IsValid(savePublisherSsoViewModel);

            //Assert
            Assert.IsTrue(actual);
        }

        #endregion

        #region Test data

        /// <summary>
        /// Gets the publisher sso url prefix.
        /// </summary>
        /// <value>
        /// The publisher sso url prefix.
        /// </value>
        private static List<PublisherSsoUrlPrefix> PublisherSsoUrlPrefix
        {
            get
            {
                var urlPrefixes = new List<PublisherSsoUrlPrefix>
                {
                    new PublisherSsoUrlPrefix{ Id = 1,UrlPrefix = "aa"},
                    new PublisherSsoUrlPrefix{ Id = 2,UrlPrefix = "bb"},
                };
                return urlPrefixes;
            }
        }

        #endregion
    }
}

