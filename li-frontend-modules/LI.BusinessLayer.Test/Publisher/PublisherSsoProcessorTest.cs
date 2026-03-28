using LI.BusinessLayer.Cache;
using LI.BusinessLayer.Publisher;
using LI.BusinessLayer.Settings;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Data.Entity;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Company;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Net;

namespace LI.BusinessLayer.Test.Publisher
{
    /// <summary>
    /// Publisher sso processor test class
    /// </summary>
    [TestClass]
    public class PublisherSsoProcessorTest : TestBase
    {

        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IPublisherSsoProcessor _target;

        /// <summary>
        /// The mock publisher sso cache
        /// </summary>
        private Mock<IPublisherSsoCache> _mockPublisherSsoCache;

        /// <summary>
        /// The mock company sso repository
        /// </summary>
        private Mock<ICompanySsoRepository> _mockCompanySsoRepository;

        /// <summary>
        /// The mock publisher sso token generator
        /// </summary>
        private Mock<IPublisherSsoTokenGenerator> _mockPublisherSsoTokenGenerator;

        /// <summary>
        /// The mock feature access provider
        /// </summary>
        private Mock<IFeatureAccessProvider> _mockFeatureAccessProvider;

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the test context which provides information about and functionality for the current test run.
        /// </summary>
        /// <value>
        /// The test context.
        /// </value>
        [CLSCompliant(false)]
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
            _mockPublisherSsoTokenGenerator = new Mock<IPublisherSsoTokenGenerator>();
            _mockCompanySsoRepository = new Mock<ICompanySsoRepository>();
            _mockCompanySsoRepository.SetupAllProperties();
            _mockPublisherSsoCache = new Mock<IPublisherSsoCache>();
            _mockPublisherSsoCache.SetupAllProperties();
            _mockFeatureAccessProvider = new Mock<IFeatureAccessProvider>();
            _target = new PublisherSsoProcessor(SubSiteCode.LegalIntelligence, _mockPublisherSsoCache.Object, _mockCompanySsoRepository.Object, _mockPublisherSsoTokenGenerator.Object, _mockFeatureAccessProvider.Object)
            {
                UiCultureCode = CultureCode.DutchNetherlands
            };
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
        /// Scenario: Test the apply sso for soap protocol
        /// Expectation: Return the document url, protocol name and is sso recognized or not.
        /// </summary>
        [TestMethod]
        public void ApplySoapProtocolTest()
        {
            //Arrange
            const string token = "781bb370-74fd-4021-9011-6182de7205ab";
            const string expectedUrl = "http://www.nipr-online.eu?token=781bb370-74fd-4021-9011-6182de7205ab";
            var companySsoDetail = new CompanySSO { SessionRequestVariable = "li.9952216155@reedbusiness.nl", SSOID = 1, CompanyID = 2 };
            _mockCompanySsoRepository.Setup(x => x.GetSsoDetails(It.IsAny<int>(), It.IsAny<long>())).Returns(companySsoDetail);
            _mockPublisherSsoCache.Setup(x => x.GetPublisherSsoInformationCache()).Returns(SsoSoapData);
            _mockCompanySsoRepository.Setup(x => x.GetSsoDetails(It.IsAny<int>(), It.IsAny<long>())).Returns(companySsoDetail);
            _mockPublisherSsoTokenGenerator.Setup(x => x.GenerateSoapToken(It.IsAny<SoapRequest>())).Returns(token);

            //Act
            var actual = _target.ApplySso(PublisherSoapSsoProcessRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedUrl, actual.DocumentUrl);
            Assert.IsTrue(actual.IsSsoORecognized);
            Assert.AreEqual(PublisherSsoRequestProtocol.Soap, actual.SsoProtocol);
        }

        /// <summary>
        /// Scenario: Test the apply sso for soap protocol for Invalid Url
        /// Expectation: Return the document url null and IsSsoORecognized false.
        /// </summary>
        [TestMethod]
        public void ApplySoapProtocolInvalidUrlTest()
        {
            //Arrange
            var companySsoDetail = new CompanySSO { SessionRequestVariable = "li.9952216155@reedbusiness.nl", SSOID = 1, CompanyID = 2 };
            _mockPublisherSsoCache.Setup(x => x.GetPublisherSsoInformationCache()).Returns(SsoSoapData);
            _mockCompanySsoRepository.Setup(x => x.GetSsoDetails(It.IsAny<int>(), It.IsAny<long>())).Returns(companySsoDetail);

            //Act
            var actual = _target.ApplySso(PublisherSoapSsoProcessWrongUrlRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNull(actual.DocumentUrl);
            Assert.AreEqual(false, actual.IsSsoORecognized);
        }

        /// <summary>
        /// Scenario: Test the apply sso for soap protocol with query string
        /// Expectation: Return the document url, protocol name and is sso recognized or not.
        /// </summary>
        [TestMethod]
        public void ApplySoapProtocolWithQueryStringTest()
        {
            //Arrange
            const string token = "781bb370-74fd-4021-9011-6182de7205ab";
            const string expectedUrl = "http://www.nipr-online.eu?l1=256&token=781bb370-74fd-4021-9011-6182de7205ab&extra1#bookmark";
            var companySsoDetail = new CompanySSO { SessionRequestVariable = "li.9952216155@reedbusiness.nl", SSOID = 1, CompanyID = 2 };
            _mockPublisherSsoCache.Setup(x => x.GetPublisherSsoInformationCache()).Returns(SsoSoapDataWithQuery);
            _mockCompanySsoRepository.Setup(x => x.GetSsoDetails(It.IsAny<int>(), It.IsAny<long>())).Returns(companySsoDetail);
            _mockPublisherSsoTokenGenerator.Setup(x => x.GenerateSoapToken(It.IsAny<SoapRequest>())).Returns(token);

            //Act
            var actual = _target.ApplySso(PublisherSoapSsoProcessQueryRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedUrl, actual.DocumentUrl);
            Assert.IsTrue(actual.IsSsoORecognized);
            Assert.AreEqual(PublisherSsoRequestProtocol.Soap, actual.SsoProtocol);
        }

        /// <summary>
        /// Scenario: Test the apply sso for soap protocol from cache
        /// Expectation: Return the document url, protocol name and is sso recognized or not.
        /// </summary>
        [TestMethod]
        public void ApplySoapProtocolCacheTest()
        {
            //Arrange
            const string expectedUrl = "http://www.nipr-online.eu?token=781bb370-74fd-4021-9011-6182de7205ab";
            const string token = "781bb370-74fd-4021-9011-6182de7205ab";
            var companySsoDetail = new CompanySSO { SessionRequestVariable = "li.9952216155@reedbusiness.nl", SSOID = 1, CompanyID = 2 };
            _mockPublisherSsoTokenGenerator.Setup(x => x.GenerateSoapToken(It.IsAny<SoapRequest>())).Returns(token);
            _mockPublisherSsoCache.Setup(x => x.GetPublisherSsoInformationCache()).Returns(SsoSoapData);
            _mockCompanySsoRepository.Setup(x => x.GetSsoDetails(It.IsAny<int>(), It.IsAny<long>())).Returns(companySsoDetail);

            //Act
            _target.ApplySso(PublisherSoapSsoProcessRequest);
            var actual = _target.ApplySso(PublisherSoapSsoProcessRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedUrl, actual.DocumentUrl);
            Assert.IsTrue(actual.IsSsoORecognized);
            Assert.AreEqual(PublisherSsoRequestProtocol.Soap, actual.SsoProtocol);
        }

        /// <summary>
        /// Scenario: Test the apply sso for soap protocol without request url.
        /// Expectation: Return the document url, protocol name and is sso recognized or not.
        /// </summary>
        [TestMethod]
        public void ApplySoapProtocolWithoutRequestUrlTest()
        {
            //Arrange
            const string expectedUrl = "http://www.nipr-online.eu?token=781bb370-74fd-4021-9011-6182de7205ab";
            const string token = "781bb370-74fd-4021-9011-6182de7205ab";
            var companySsoDetail = new CompanySSO { SessionRequestVariable = "li.9952216155@reedbusiness.nl", SSOID = 1, CompanyID = 2 };
            _mockPublisherSsoTokenGenerator.Setup(x => x.GenerateSoapToken(It.IsAny<SoapRequest>())).Returns(token);
            _mockPublisherSsoCache.Setup(x => x.GetPublisherSsoInformationCache()).Returns(SsoSoapData);
            _mockCompanySsoRepository.Setup(x => x.GetSsoDetails(It.IsAny<int>(), It.IsAny<long>())).Returns(companySsoDetail);

            //Act
            var actual = _target.ApplySso(PublisherSoapSsoProcessWithoutUrlRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedUrl, actual.DocumentUrl);
            Assert.IsTrue(actual.IsSsoORecognized);
            Assert.AreEqual(PublisherSsoRequestProtocol.Soap, actual.SsoProtocol);
        }

        /// <summary>
        /// Scenario: Test the apply sso for get protocol
        /// Expectation: Return the document url, protocol name and is sso recognized or not.
        /// </summary>
        [TestMethod]
        public void ApplyGetProtocolTest()
        {
            //Arrange
            const string token = "781bb370-74fd-4021-9011-6182de7205ab";
            const string expectedUrl = "http://www.berghauserpont.nl?lisi=781bb370-74fd-4021-9011-6182de7205ab";
            var companySsoDetail = new CompanySSO { SessionRequestVariable = "yu", SSOID = 2, CompanyID = 2 };
            _mockPublisherSsoTokenGenerator.Setup(x => x.GenerateHttpToken(It.IsAny<HttpTokenRequest>())).Returns(token);
            _mockPublisherSsoCache.Setup(x => x.GetPublisherSsoInformationCache()).Returns(SsoGetData);
            _mockCompanySsoRepository.Setup(x => x.GetSsoDetails(It.IsAny<int>(), It.IsAny<long>())).Returns(companySsoDetail);

            //Act
            var actual = _target.ApplySso(PublisherGetSsoProcessRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedUrl, actual.DocumentUrl);
            Assert.IsTrue(actual.IsSsoORecognized);
            Assert.AreEqual(PublisherSsoRequestProtocol.HttpGet, actual.SsoProtocol);
        }

        /// <summary>
        /// Scenario: Test the apply sso for post protocol
        /// Expectation: Return the document url, protocol name and is sso recognized or not.
        /// </summary>
        [TestMethod]
        public void ApplyPostProtocolTest()
        {
            //Arrange
            const string token = "781bb370-74fd-4021-9011-6182de7205ab";
            const string expectedUrl = "http://www.berghauserpont.nl?li=1&lisi=781bb370-74fd-4021-9011-6182de7205ab&token=1#bookmark1";
            var companySsoDetail = new CompanySSO { SessionRequestVariable = "yu", SSOID = 21, CompanyID = 2 };
            _mockPublisherSsoTokenGenerator.Setup(x => x.GenerateHttpToken(It.IsAny<HttpTokenRequest>())).Returns(token);
            _mockPublisherSsoCache.Setup(x => x.GetPublisherSsoInformationCache()).Returns(SsoPostData);
            _mockCompanySsoRepository.Setup(x => x.GetSsoDetails(It.IsAny<int>(), It.IsAny<long>())).Returns(companySsoDetail);

            //Act
            var actual = _target.ApplySso(PublisherPostSsoProcessRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedUrl, actual.DocumentUrl);
            Assert.IsTrue(actual.IsSsoORecognized);
            Assert.AreEqual(PublisherSsoRequestProtocol.HttpPost, actual.SsoProtocol);
        }

        /// <summary>
        /// Scenario: Test the apply http sso for exception
        /// Expectation: throw the exception
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(WebException))]
        public void ApplyPostProtocolExceptionTest()
        {
            //Arrange
            var companySsoDetail = new CompanySSO { SessionRequestVariable = "yu", SSOID = 21, CompanyID = 2 };
            _mockPublisherSsoTokenGenerator.Setup(x => x.GenerateHttpToken(It.IsAny<HttpTokenRequest>())).Throws(new WebException());
            _mockPublisherSsoCache.Setup(x => x.GetPublisherSsoInformationCache()).Returns(SsoPostData);
            _mockCompanySsoRepository.Setup(x => x.GetSsoDetails(It.IsAny<int>(), It.IsAny<long>())).Returns(companySsoDetail);

            //Act
            _target.ApplySso(PublisherPostSsoProcessRequest);
        }

        /// <summary>
        /// Scenario: Test the apply sso for post protocol with wrong token
        /// Expectation: Return the document url, protocol name and is sso recognized or not.
        /// </summary>
        [TestMethod]
        public void ApplyPostProtocolWithWrongTokenTest()
        {
            //Arrange
            const string token = "0";
            const string expectedUrl = null;
            var companySsoDetail = new CompanySSO { SessionRequestVariable = "yu", SSOID = 21, CompanyID = 2 };
            _mockPublisherSsoTokenGenerator.Setup(x => x.GenerateHttpToken(It.IsAny<HttpTokenRequest>())).Returns(token);
            _mockPublisherSsoCache.Setup(x => x.GetPublisherSsoInformationCache()).Returns(SsoPostData);
            _mockCompanySsoRepository.Setup(x => x.GetSsoDetails(It.IsAny<int>(), It.IsAny<long>())).Returns(companySsoDetail);

            //Act
            var actual = _target.ApplySso(PublisherPostSsoProcessRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedUrl, actual.DocumentUrl);
            Assert.AreEqual(false, actual.IsSsoORecognized);
            Assert.AreEqual(PublisherSsoRequestProtocol.HttpPost, actual.SsoProtocol);
        }

        /// <summary>
        /// Scenario: Test the apply sso for OAuthPasswordGrantSdu protocol
        /// Expectation: Return the document url, protocol name and is sso recognized or not.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Sdu")]
        [TestMethod]
        public void ApplyOAuthPasswordGrantSduProtocolTest()
        {
            //Arrange
            var expectedUrl = "&http://deeplink1.rechtspraak.nl?test=1";
            const string token = "781bb370-74fd-4021-9011-6182de7205ab";
            var companySsoDetail = new CompanySSO { SessionRequestVariable = "dummy3", SSOID = 3, CompanyID = 2 };
            _mockPublisherSsoTokenGenerator.Setup(x => x.GenerateOAuthToken(It.IsAny<OAuthTokenRequest>())).Returns(token);
            _mockPublisherSsoCache.Setup(x => x.GetPublisherSsoInformationCache()).Returns(SsoOAuthPasswordGrantSduData);
            _mockCompanySsoRepository.Setup(x => x.GetSsoDetails(It.IsAny<int>(), It.IsAny<long>())).Returns(companySsoDetail);

            //Act
            var actual = _target.ApplySso(PublisherOAuthPasswordGrantSduSsoProcessRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedUrl, actual.DocumentUrl);
            Assert.IsTrue(actual.IsSsoORecognized);
            Assert.AreEqual(PublisherSsoRequestProtocol.OAuthPasswordGrantSdu, actual.SsoProtocol);
        }

        /// <summary>
        /// Scenario: Test the apply sso for OAuthPasswordGrantSdu protocol with null token
        /// Expectation: Return the document url null, protocol name and is sso recognized false.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Sdu")]
        [TestMethod]
        public void ApplyOAuthPasswordGrantSduProtocolWithNullTokenTest()
        {
            //Arrange            
            var companySsoDetail = new CompanySSO { SessionRequestVariable = "dummy3", SSOID = 3, CompanyID = 2 };
            _mockPublisherSsoTokenGenerator.Setup(x => x.GenerateOAuthToken(It.IsAny<OAuthTokenRequest>())).Returns((string)null);
            _mockPublisherSsoCache.Setup(x => x.GetPublisherSsoInformationCache()).Returns(SsoOAuthPasswordGrantSduData);
            _mockCompanySsoRepository.Setup(x => x.GetSsoDetails(It.IsAny<int>(), It.IsAny<long>())).Returns(companySsoDetail);

            //Act
            var actual = _target.ApplySso(PublisherOAuthPasswordGrantSduSsoProcessRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNull(actual.DocumentUrl);
            Assert.IsFalse(actual.IsSsoORecognized);
            Assert.AreEqual(PublisherSsoRequestProtocol.OAuthPasswordGrantSdu, actual.SsoProtocol);
        }

        /// <summary>
        /// Scenario: Test the apply sso for OAuthPasswordGrantSdu protocol while error
        /// Expectation: Return the document url, protocol name and is sso recognized or not.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Sdu")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2201:DoNotRaiseReservedExceptionTypes")]
        [TestMethod]
        public void ApplyOAuthPasswordGrantSduProtocolErrorTest()
        {
            //Arrange
            var companySsoDetail = new CompanySSO { SessionRequestVariable = @"dummy3,dummy2\test", SSOID = 31, CompanyID = 2 };
            _mockPublisherSsoTokenGenerator.Setup(x => x.GenerateOAuthToken(It.IsAny<OAuthTokenRequest>())).Throws(new Exception());
            _mockPublisherSsoCache.Setup(x => x.GetPublisherSsoInformationCache()).Returns(SsoOAuthPasswordGrantSduErrorData);
            _mockCompanySsoRepository.Setup(x => x.GetSsoDetails(It.IsAny<int>(), It.IsAny<int>())).Returns(companySsoDetail);

            //Act
            var actual = _target.ApplySso(PublisherOAuthPasswordGrantSduSsoProcessRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNull(actual.DocumentUrl);
            Assert.AreEqual(false, actual.IsSsoORecognized);
        }

        /// <summary>
        /// Scenario: Test the apply sso for OAuthPasswordGrantSdu protocol with session request
        /// Expectation: Return the document url, protocol name and is sso recognized false.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Sdu")]
        [TestMethod]
        public void ApplyOAuthPasswordGrantSduProtocolWithSessionRequestVariableTest()
        {
            //Arrange
            var companySsoDetail = new CompanySSO { SessionRequestVariable = @"dummy3,dummy2\test", SSOID = 31, CompanyID = 2 };
            _mockPublisherSsoCache.Setup(x => x.GetPublisherSsoInformationCache()).Returns(SsoOAuthPasswordGrantSduRequestData);
            _mockCompanySsoRepository.Setup(x => x.GetSsoDetails(It.IsAny<int>(), It.IsAny<long>())).Returns(companySsoDetail);

            //Act
            var actual = _target.ApplySso(PublisherOAuthPasswordGrantSduSsoProcessRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNull(actual.DocumentUrl);
            Assert.AreEqual(false, actual.IsSsoORecognized);
            Assert.AreEqual(PublisherSsoRequestProtocol.OAuthPasswordGrantSdu, actual.SsoProtocol);
        }

        /// <summary>
        /// Scenario: Test the apply sso for OAuthPasswordGrantSdu protocol while exception
        /// Expectation: Return the throw exception.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Sdu")]
        [TestMethod]
        [ExpectedException(typeof(WebException))]
        public void ApplyOAuthPasswordGrantSduProtocolExceptionTest()
        {
            //Arrange
            var companySsoDetail = new CompanySSO { SessionRequestVariable = @"dummy3,dummy2\test", SSOID = 31, CompanyID = 2 };
            _mockPublisherSsoCache.Setup(x => x.GetPublisherSsoInformationCache()).Returns(SsoOAuthPasswordGrantSduRequestData);
            _mockCompanySsoRepository.Setup(x => x.GetSsoDetails(It.IsAny<int>(), It.IsAny<long>())).Returns(companySsoDetail);
            _mockPublisherSsoTokenGenerator.Setup(x => x.GenerateOAuthToken(It.IsAny<OAuthTokenRequest>())).Throws(new WebException());

            //Act
            _target.ApplySso(PublisherOAuthPasswordGrantSduSsoProcessRequest);
        }

        /// <summary>
        /// Scenario: Test the apply sso for OAuthClientCredential protocol
        /// Expectation: Return the document url, protocol name and is sso recognized or not.
        /// </summary>
        [TestMethod]
        public void ApplyOAuthClientCredentialProtocolTest()
        {
            //Arrange
            const string token = "781bb370-74fd-4021-9011-6182de7205ab";
            var companySsoDetail = new CompanySSO { SessionRequestVariable = "dummy7", SSOID = 7, CompanyID = 2 };
            _mockPublisherSsoTokenGenerator.Setup(x => x.GenerateOAuthToken(It.IsAny<OAuthTokenRequest>())).Returns(token);
            _mockPublisherSsoCache.Setup(x => x.GetPublisherSsoInformationCache()).Returns(SsoOAuthClientCredentialData);
            _mockCompanySsoRepository.Setup(x => x.GetSsoDetails(It.IsAny<int>(), It.IsAny<long>())).Returns(companySsoDetail);

            //Act
            var actual = _target.ApplySso(PublisherOAuthClientCredentialSsoProcessRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.DocumentUrl);
            Assert.IsTrue(actual.IsSsoORecognized);
            Assert.AreEqual(PublisherSsoRequestProtocol.OAuthClientCredential, actual.SsoProtocol);
        }

        /// <summary>
        /// Scenario: Test the apply sso for OAuthClientCredential protocol not recognized
        /// Expectation: Return the  sso recognized false
        /// </summary>
        [TestMethod]
        public void ApplyOAuthClientCredentialWithIsNotSsoORecognizedProtocolTest()
        {
            //Arrange
            var companySsoDetail = new CompanySSO { SessionRequestVariable = "dummy7", SSOID = 7, CompanyID = 2 };
            _mockPublisherSsoCache.Setup(x => x.GetPublisherSsoInformationCache()).Returns(SsoOAuthClientCredentialData);
            _mockCompanySsoRepository.Setup(x => x.GetSsoDetails(It.IsAny<int>(), It.IsAny<long>())).Returns(companySsoDetail);

            //Act
            var actual = _target.ApplySso(PublisherOAuthClientCredentialSsoProcessRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNull(actual.DocumentUrl);
            Assert.AreEqual(false, actual.IsSsoORecognized);
            Assert.AreEqual(PublisherSsoRequestProtocol.OAuthClientCredential, actual.SsoProtocol);
        }

        /// <summary>
        /// Scenario: Test the apply sso for OAuthClientCredential protocol exception test
        /// Expectation: Return the document url is null, protocol name and is sso recognized false.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2201:DoNotRaiseReservedExceptionTypes")]
        [TestMethod]
        [ExpectedException(typeof(Exception))]
        public void ApplyOAuthClientCredentialProtocolExceptionTest()
        {
            //Arrange
            var companySsoDetail = new CompanySSO { SessionRequestVariable = "dummy7", SSOID = 7, CompanyID = 2 };
            _mockPublisherSsoCache.Setup(x => x.GetPublisherSsoInformationCache()).Returns(SsoOAuthClientCredentialData);
            _mockCompanySsoRepository.Setup(x => x.GetSsoDetails(It.IsAny<int>(), It.IsAny<long>())).Returns(companySsoDetail);
            _mockPublisherSsoTokenGenerator.Setup(x => x.GenerateOAuthToken(It.IsAny<OAuthTokenRequest>())).Throws(new Exception());

            //Act
            _target.ApplySso(PublisherOAuthClientCredentialSsoProcessRequest);
        }

        /// <summary>
        /// Scenario: Test the apply sso for OAuthClientCredential protocol with extra parameters
        /// Expectation: Return the document url, protocol name and is sso recognized or not.
        /// </summary>
        [TestMethod]
        public void ApplyOAuthClientCredentialProtocolWithExtraParametersTest()
        {
            //Arrange
            const string expectedUrl = "https://ontwikkel.omgevingsweb.nl?li_token=781bb370-74fd-4021-9011-6182de7205ab&token=1";
            var companySsoDetail = new CompanySSO { SessionRequestVariable = "dummy7", SSOID = 7, CompanyID = 2 };
            _mockPublisherSsoCache.Setup(x => x.GetPublisherSsoInformationCache()).Returns(SsoOAuthClientCredentialWithExtraParametersData);
            _mockCompanySsoRepository.Setup(x => x.GetSsoDetails(It.IsAny<int>(), It.IsAny<long>())).Returns(companySsoDetail);
            const string token = "781bb370-74fd-4021-9011-6182de7205ab";
            _mockPublisherSsoTokenGenerator.Setup(x => x.GenerateOAuthToken(It.IsAny<OAuthTokenRequest>())).Returns(token);
            //Act
            var actual = _target.ApplySso(PublisherOAuthClientCredentialSsoProcessRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedUrl, actual.DocumentUrl);
            Assert.IsTrue(actual.IsSsoORecognized);
            Assert.AreEqual(PublisherSsoRequestProtocol.OAuthClientCredential, actual.SsoProtocol);
        }

        /// <summary>
        /// Scenario: Test the apply sso for OAuthClientCredential protocol with Null data test
        /// Expectation: Return the document url, protocol name and is sso recognized or not.
        /// </summary>
        [TestMethod]
        public void ApplyOAuthClientCredentialProtocolWithNullDataTest()
        {
            //Arrange
            const string expectedUrl = "https://ontwikkel.omgevingsweb.nl?li_token=781bb370-74fd-4021-9011-6182de7205ab&token=1";
            var companySsoDetail = new CompanySSO { SessionRequestVariable = "dummy7", SSOID = 7, CompanyID = 2 };
            _mockPublisherSsoCache.Setup(x => x.GetPublisherSsoInformationCache()).Returns(SsoOAuthClientCredentialNullData);
            _mockCompanySsoRepository.Setup(x => x.GetSsoDetails(It.IsAny<int>(), It.IsAny<long>())).Returns(companySsoDetail);
            const string token = "781bb370-74fd-4021-9011-6182de7205ab";
            _mockPublisherSsoTokenGenerator.Setup(x => x.GenerateOAuthToken(It.IsAny<OAuthTokenRequest>())).Returns(token);
            //Act
            var actual = _target.ApplySso(PublisherOAuthClientCredentialSsoProcessRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedUrl, actual.DocumentUrl);
            Assert.IsTrue(actual.IsSsoORecognized);
            Assert.AreEqual(PublisherSsoRequestProtocol.OAuthClientCredential, actual.SsoProtocol);
        }

        /// <summary>
        /// Scenario: Test the apply sso for jwt bju protocol
        /// Expectation: Return the document url, protocol name and is sso recognized or not.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Bju")]
        [TestMethod]
        public void ApplySsoJwtBjuProtocolTest()
        {
            //Arrange
            const string expectedUrl = "https://boeken.rechtsgebieden.boomportaal.nl/publicaties/?jwt=78s1bb370-74fd-4021-9011-6182de7205ab&testUrl";
            const string token = "78s1bb370-74fd-4021-9011-6182de7205ab";
            var companySsoDetail = new CompanySSO { SessionRequestVariable = "dummy4", SSOID = 4, CompanyID = 2 };
            _mockPublisherSsoCache.Setup(x => x.GetPublisherSsoInformationCache()).Returns(SsoJwtBjuData);
            _mockCompanySsoRepository.Setup(x => x.GetSsoDetails(It.IsAny<int>(), It.IsAny<long>())).Returns(companySsoDetail);
            _mockPublisherSsoTokenGenerator.Setup(x => x.GenerateJwtBjuToken(It.IsAny<JwtRequest>())).Returns(token);

            //Act
            var actual = _target.ApplySso(PublisherJwtBjuSsoProcessRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedUrl, actual.DocumentUrl);
            Assert.IsTrue(actual.IsSsoORecognized);
            Assert.AreEqual(PublisherSsoRequestProtocol.JwtBju, actual.SsoProtocol);
        }

        /// <summary>
        /// Scenario: Test the apply sso for saml protocol
        /// Expectation: Return the document url, protocol name and is sso recognized or not.
        /// </summary>
        [TestMethod]
        public void ApplySsoSamlProtocolTest()
        {
            //Arrange
            const string expectedUrl = "https://navigatorq.nl?idp=LegalIntelligence";
            var companySsoDetail = new CompanySSO { SessionRequestVariable = "dummy5", SSOID = 5, CompanyID = 2 };
            _mockPublisherSsoCache.Setup(x => x.GetPublisherSsoInformationCache()).Returns(SsoSamlData);
            _mockCompanySsoRepository.Setup(x => x.GetSsoDetails(It.IsAny<int>(), It.IsAny<long>())).Returns(companySsoDetail);

            //Act
            var actual = _target.ApplySso(PublisherSamlSsoProcessRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedUrl, actual.DocumentUrl);
            Assert.IsTrue(actual.IsSsoORecognized);
            Assert.AreEqual(PublisherSsoRequestProtocol.Saml, actual.SsoProtocol);
        }

        /// <summary>
        /// Scenario: Test the apply sso for saml protocol when new navigator feature is on.
        /// Expectation: Return the document url, protocol name and is sso recognized or not.
        /// </summary>
        [TestMethod]
        public void ApplySsoSamlProtocolWhenNewNavigatorFeatureIsOnTest()
        {
            //Arrange
            var request = PublisherSamlSsoProcessRequest;
            request.DocumentUrl = "https://www.navigator.nl";
            const string expectedUrl = "https://beta.navigator.nl?idp=LegalIntelligence";
            var companySsoDetail = new CompanySSO { SessionRequestVariable = "dummy5", SSOID = 5, CompanyID = 2 };
            _mockPublisherSsoCache.Setup(x => x.GetPublisherSsoInformationCache()).Returns(SsoSamlDataForNavigator);
            _mockCompanySsoRepository.Setup(x => x.GetSsoDetails(It.IsAny<int>(), It.IsAny<long>())).Returns(companySsoDetail);
            _mockFeatureAccessProvider.Setup(x => x.IsEnable(It.IsAny<int>(), FeatureCode.NewNavigator)).Returns(true);

            //Act
            var actual = _target.ApplySso(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedUrl, actual.DocumentUrl);
            Assert.IsTrue(actual.IsSsoORecognized);
            Assert.AreEqual(PublisherSsoRequestProtocol.Saml, actual.SsoProtocol);
        }

        /// <summary>
        /// Scenario: Test the apply sso for saml protocol when new navigator feature is on and document open via special feature.
        /// Expectation: Return the document url, protocol name and is sso recognized or not.
        /// </summary>
        [TestMethod]
        public void ApplySsoSamlProtocolWhenDocumentOpenUsingSpecialFeatureTest()
        {
            //Arrange
            var request = PublisherSamlSsoProcessRequest;
            request.DocumentUrl = "https://navigator.nl/bwb/BWBR0023746?artikel=3:3";
            const string expectedUrl = "https://beta.navigator.nl/bwb/BWBR0023746?artikel=3:3&idp=LegalIntelligence";
            var companySsoDetail = new CompanySSO { SessionRequestVariable = "dummy5", SSOID = 5, CompanyID = 2 };
            var publisherSsoInformation = SsoSamlDataForNavigator;
            publisherSsoInformation[0].DocumentUrlPrefix = "https://navigator.nl";
            _mockPublisherSsoCache.Setup(x => x.GetPublisherSsoInformationCache()).Returns(publisherSsoInformation);
            _mockCompanySsoRepository.Setup(x => x.GetSsoDetails(It.IsAny<int>(), It.IsAny<long>())).Returns(companySsoDetail);
            _mockFeatureAccessProvider.Setup(x => x.IsEnable(It.IsAny<int>(), FeatureCode.NewNavigator)).Returns(true);

            //Act
            var actual = _target.ApplySso(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedUrl, actual.DocumentUrl);
            Assert.IsTrue(actual.IsSsoORecognized);
            Assert.AreEqual(PublisherSsoRequestProtocol.Saml, actual.SsoProtocol);
        }

        /// <summary>
        /// Scenario: Test the apply sso for saml protocol when new navigator feature is on and document open from result page.
        /// Expectation: Return the document url, protocol name and is sso recognized or not.
        /// </summary>
        [TestMethod]
        public void ApplySsoSamlProtocolWhenDocumentOpenFromResultPageTest()
        {
            //Arrange
            var request = PublisherSamlSsoProcessRequest;
            request.DocumentUrl = "https://www.navigator.nl/#/document/id6562c58dd8464175b25669e6e4b6e8b5";
            const string expectedUrl = "https://beta.navigator.nl/document/id6562c58dd8464175b25669e6e4b6e8b5?idp=LegalIntelligence";
            var companySsoDetail = new CompanySSO { SessionRequestVariable = "dummy5", SSOID = 5, CompanyID = 2 };
            var publisherSsoInformation = SsoSamlDataForNavigator;
            publisherSsoInformation[0].DocumentUrlPrefix = "https://www.navigator.nl";
            _mockPublisherSsoCache.Setup(x => x.GetPublisherSsoInformationCache()).Returns(publisherSsoInformation);
            _mockCompanySsoRepository.Setup(x => x.GetSsoDetails(It.IsAny<int>(), It.IsAny<long>())).Returns(companySsoDetail);
            _mockFeatureAccessProvider.Setup(x => x.IsEnable(It.IsAny<int>(), FeatureCode.NewNavigator)).Returns(true);

            //Act
            var actual = _target.ApplySso(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedUrl, actual.DocumentUrl);
            Assert.IsTrue(actual.IsSsoORecognized);
            Assert.AreEqual(PublisherSsoRequestProtocol.Saml, actual.SsoProtocol);
        }

        /// <summary>
        /// Scenario: Test the apply sso for saml protocol when new navigator feature is off.
        /// Expectation: Return the document url, protocol name and is sso recognized or not.
        /// </summary>
        [TestMethod]
        public void ApplySsoSamlProtocolWhenNewNavigatorFeatureIsOffTest()
        {
            //Arrange
            var request = PublisherSamlSsoProcessRequest;
            request.DocumentUrl = "https://www.navigator.nl";
            const string expectedUrl = "https://www.navigator.nl?idp=LegalIntelligence";
            var companySsoDetail = new CompanySSO { SessionRequestVariable = "dummy5", SSOID = 5, CompanyID = 2 };
            _mockPublisherSsoCache.Setup(x => x.GetPublisherSsoInformationCache()).Returns(SsoSamlDataForNavigator);
            _mockCompanySsoRepository.Setup(x => x.GetSsoDetails(It.IsAny<int>(), It.IsAny<long>())).Returns(companySsoDetail);
            _mockFeatureAccessProvider.Setup(x => x.IsEnable(It.IsAny<int>(), FeatureCode.NewNavigator)).Returns(false);

            //Act
            var actual = _target.ApplySso(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedUrl, actual.DocumentUrl);
            Assert.IsTrue(actual.IsSsoORecognized);
            Assert.AreEqual(PublisherSsoRequestProtocol.Saml, actual.SsoProtocol);
        }

        /// <summary>
        /// Scenario: Test the apply sso for saml protocol when new inview feature is on.
        /// Expectation: Return the document url, protocol name and is sso recognized or not.
        /// </summary>
        [TestMethod]
        public void ApplySsoSamlProtocolWhenNewInViewFeatureIsOnTest()
        {
            //Arrange
            var request = PublisherSamlSsoProcessRequest;
            request.DocumentUrl = "https://www.navigator.nl";
            const string expectedUrl = "https://beta.inview.nl?idp=LegalIntelligence";
            var companySsoDetail = new CompanySSO { SessionRequestVariable = "dummy5", SSOID = 5, CompanyID = 2 };
            _mockPublisherSsoCache.Setup(x => x.GetPublisherSsoInformationCache()).Returns(SsoSamlDataForNavigator);
            _mockCompanySsoRepository.Setup(x => x.GetSsoDetails(It.IsAny<int>(), It.IsAny<long>())).Returns(companySsoDetail);
            _mockFeatureAccessProvider.Setup(x => x.IsEnable(It.IsAny<int>(), FeatureCode.NewInView)).Returns(true);

            //Act
            var actual = _target.ApplySso(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedUrl, actual.DocumentUrl);
            Assert.IsTrue(actual.IsSsoORecognized);
            Assert.AreEqual(PublisherSsoRequestProtocol.Saml, actual.SsoProtocol);
        }

        /// <summary>
        /// Scenario: Test the apply sso for saml protocol when new inview feature is on and document open via special feature.
        /// Expectation: Return the document url, protocol name and is sso recognized or not.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "WithIn")]
        [TestMethod]
        public void ApplySsoSamlProtocolWhenDocumentOpenFromSpecialFeatureWithInViewTest()
        {
            //Arrange
            var request = PublisherSamlSsoProcessRequest;
            request.DocumentUrl = "https://navigator.nl/bwb/BWBR0023746?artikel=3:3";
            const string expectedUrl = "https://beta.inview.nl/bwb/BWBR0023746?artikel=3:3&idp=LegalIntelligence";
            var companySsoDetail = new CompanySSO { SessionRequestVariable = "dummy5", SSOID = 5, CompanyID = 2 };
            var publisherSsoInformation = SsoSamlDataForNavigator;
            publisherSsoInformation[0].DocumentUrlPrefix = "https://navigator.nl";
            _mockPublisherSsoCache.Setup(x => x.GetPublisherSsoInformationCache()).Returns(publisherSsoInformation);
            _mockCompanySsoRepository.Setup(x => x.GetSsoDetails(It.IsAny<int>(), It.IsAny<long>())).Returns(companySsoDetail);
            _mockFeatureAccessProvider.Setup(x => x.IsEnable(It.IsAny<int>(), FeatureCode.NewInView)).Returns(true);

            //Act
            var actual = _target.ApplySso(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedUrl, actual.DocumentUrl);
            Assert.IsTrue(actual.IsSsoORecognized);
            Assert.AreEqual(PublisherSsoRequestProtocol.Saml, actual.SsoProtocol);
        }

        /// <summary>
        /// Scenario: Test the apply sso for saml protocol when new inview feature is on and document open from result page.
        /// Expectation: Return the document url, protocol name and is sso recognized or not.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "WithIn")]
        [TestMethod]
        public void ApplySsoSamlProtocolWhenDocumentOpenFromResultPageWithInViewFeatureTest()
        {
            //Arrange
            var request = PublisherSamlSsoProcessRequest;
            request.DocumentUrl = "https://www.navigator.nl/#/document/id6562c58dd8464175b25669e6e4b6e8b5";
            const string expectedUrl = "https://beta.inview.nl/document/id6562c58dd8464175b25669e6e4b6e8b5?idp=LegalIntelligence";
            var companySsoDetail = new CompanySSO { SessionRequestVariable = "dummy5", SSOID = 5, CompanyID = 2 };
            var publisherSsoInformation = SsoSamlDataForNavigator;
            publisherSsoInformation[0].DocumentUrlPrefix = "https://www.navigator.nl";
            _mockPublisherSsoCache.Setup(x => x.GetPublisherSsoInformationCache()).Returns(publisherSsoInformation);
            _mockCompanySsoRepository.Setup(x => x.GetSsoDetails(It.IsAny<int>(), It.IsAny<long>())).Returns(companySsoDetail);
            _mockFeatureAccessProvider.Setup(x => x.IsEnable(It.IsAny<int>(), FeatureCode.NewInView)).Returns(true);

            //Act
            var actual = _target.ApplySso(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedUrl, actual.DocumentUrl);
            Assert.IsTrue(actual.IsSsoORecognized);
            Assert.AreEqual(PublisherSsoRequestProtocol.Saml, actual.SsoProtocol);
        }

        /// <summary>
        /// Scenario: Test the apply sso for saml protocol when new inview feature is off.
        /// Expectation: Return the document url, protocol name and is sso recognized or not.
        /// </summary>
        [TestMethod]
        public void ApplySsoSamlProtocolWhenNewInViewFeatureIsOffTest()
        {
            //Arrange
            var request = PublisherSamlSsoProcessRequest;
            request.DocumentUrl = "https://www.navigator.nl";
            const string expectedUrl = "https://www.navigator.nl?idp=LegalIntelligence";
            var companySsoDetail = new CompanySSO { SessionRequestVariable = "dummy5", SSOID = 5, CompanyID = 2 };
            _mockPublisherSsoCache.Setup(x => x.GetPublisherSsoInformationCache()).Returns(SsoSamlDataForNavigator);
            _mockCompanySsoRepository.Setup(x => x.GetSsoDetails(It.IsAny<int>(), It.IsAny<long>())).Returns(companySsoDetail);
            _mockFeatureAccessProvider.Setup(x => x.IsEnable(It.IsAny<int>(), FeatureCode.NewInView)).Returns(false);

            //Act
            var actual = _target.ApplySso(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedUrl, actual.DocumentUrl);
            Assert.IsTrue(actual.IsSsoORecognized);
            Assert.AreEqual(PublisherSsoRequestProtocol.Saml, actual.SsoProtocol);
        }

        /// <summary>
        /// Scenario: Test the apply sso for saml protocol when new inview and new navigator feature on.
        /// Expectation: Return the document url, protocol name and is sso recognized or not.
        /// </summary>
        [TestMethod]
        public void ApplySsoSamlProtocolWhenNewInViewAndNavigatorFeatureOnTest()
        {
            //Arrange
            var request = PublisherSamlSsoProcessRequest;
            request.DocumentUrl = "https://www.navigator.nl";
            const string expectedUrl = "https://beta.inview.nl?idp=LegalIntelligence";
            var companySsoDetail = new CompanySSO { SessionRequestVariable = "dummy5", SSOID = 5, CompanyID = 2 };
            _mockPublisherSsoCache.Setup(x => x.GetPublisherSsoInformationCache()).Returns(SsoSamlDataForNavigator);
            _mockCompanySsoRepository.Setup(x => x.GetSsoDetails(It.IsAny<int>(), It.IsAny<long>())).Returns(companySsoDetail);
            _mockFeatureAccessProvider.Setup(x => x.IsEnable(It.IsAny<int>(), FeatureCode.NewNavigator)).Returns(true);
            _mockFeatureAccessProvider.Setup(x => x.IsEnable(It.IsAny<int>(), FeatureCode.NewInView)).Returns(true);

            //Act
            var actual = _target.ApplySso(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedUrl, actual.DocumentUrl);
            Assert.IsTrue(actual.IsSsoORecognized);
            Assert.AreEqual(PublisherSsoRequestProtocol.Saml, actual.SsoProtocol);
        }

        /// <summary>
        /// Scenario: Test the apply sso for saml protocol with query string
        /// Expectation: Return the document url, protocol name and is sso recognized or not.
        /// </summary>
        [TestMethod]
        public void ApplySsoSamlProtocolWithQueryStringTest()
        {
            //Arrange
            const string token = "781bb370-74fd-4021-9011-6182de7205ab";
            const string expectedUrl = "https://navigatorq.nl?li=tst&idp=LegalIntelligence";
            var companySsoDetail = new CompanySSO { SessionRequestVariable = "dummy5", SSOID = 5, CompanyID = 2 };
            _mockPublisherSsoCache.Setup(x => x.GetPublisherSsoInformationCache()).Returns(SsoSamlQueryString);
            _mockCompanySsoRepository.Setup(x => x.GetSsoDetails(It.IsAny<int>(), It.IsAny<long>())).Returns(companySsoDetail);
            _mockPublisherSsoTokenGenerator.Setup(x => x.GenerateJwtBjuToken(It.IsAny<JwtRequest>())).Returns(token);

            //Act
            var actual = _target.ApplySso(PublisherSamlSsoProcessWithQueryStringRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedUrl, actual.DocumentUrl);
            Assert.IsTrue(actual.IsSsoORecognized);
            Assert.AreEqual(PublisherSsoRequestProtocol.Saml, actual.SsoProtocol);
        }

        /// <summary>
        /// Scenario: Test the apply sso for Aes256 protocol
        /// Expectation: Return the document url, protocol name and is sso recognized or not.
        /// </summary>
        [TestMethod]
        public void ApplySsoAes256ProtocolTest()
        {
            //Arrange
            const string token = "781bb370-74fd-4021-9011-6182de7205ab";
            const string expectedUrl = "https://www.bmmbulletin.nl?auth=781bb370-74fd-4021-9011-6182de7205ab";
            var companySsoDetail = new CompanySSO { SessionRequestVariable = "dummy6", SSOID = 6, CompanyID = 2 };
            _mockPublisherSsoCache.Setup(x => x.GetPublisherSsoInformationCache()).Returns(SsoAes256CbcData);
            _mockCompanySsoRepository.Setup(x => x.GetSsoDetails(It.IsAny<int>(), It.IsAny<long>())).Returns(companySsoDetail);
            _mockPublisherSsoTokenGenerator.Setup(x => x.GenerateAesToken(It.IsAny<AesRequest>())).Returns(token);

            //Act
            var actual = _target.ApplySso(PublisherAes256CbcSsoProcessRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedUrl, actual.DocumentUrl);
            Assert.IsTrue(actual.IsSsoORecognized);
            Assert.AreEqual(PublisherSsoRequestProtocol.Aes, actual.SsoProtocol);
        }

        /// <summary>
        /// Scenario: Test the apply sso for Aes256 protocol with query string parameters
        /// Expectation: Return the document url, protocol name and is sso recognized or not.
        /// </summary>
        [TestMethod]
        public void ApplySsoAes256ProtocolWithQueryStringTest()
        {
            //Arrange
            const string token = "781bb370-74fd-4021-9011-6182de7205ab1";
            var companySsoDetail = new CompanySSO { SessionRequestVariable = "dummy6", SSOID = 6, CompanyID = 2 };
            const string expectedUrl = "https://www.bmmbulletin.nl?li=jsw&auth=781bb370-74fd-4021-9011-6182de7205ab1";
            _mockPublisherSsoCache.Setup(x => x.GetPublisherSsoInformationCache()).Returns(SsoAes256CbcQueryStringSsoDetailData);
            _mockCompanySsoRepository.Setup(x => x.GetSsoDetails(It.IsAny<int>(), It.IsAny<long>())).Returns(companySsoDetail);
            _mockPublisherSsoTokenGenerator.Setup(x => x.GenerateAesToken(It.IsAny<AesRequest>())).Returns(token);

            //Act
            var actual = _target.ApplySso(PublisherAes256CbWithQueryStringRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedUrl, actual.DocumentUrl);
            Assert.IsTrue(actual.IsSsoORecognized);
            Assert.AreEqual(PublisherSsoRequestProtocol.Aes, actual.SsoProtocol);
        }

        /// <summary>
        /// Scenario: Test the apply sso for OAuthPasswordGrantBju protocol
        /// Expectation: Return the document url, protocol name and is sso recognized or not.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Bju")]
        [TestMethod]
        public void ApplyOAuthPasswordGrantBjuProtocolTest()
        {
            //Arrange
            var expectedUrl = "https://beta.boomportaal.nl/book/9789462361041?access_token=781bb370-74fd-4021-9011-6182de7205ab";
            const string token = "781bb370-74fd-4021-9011-6182de7205ab";
            var companySsoDetail = new CompanySSO { SessionRequestVariable = "test@legalintelligence.com,1234567", SSOID = 3, CompanyID = 2 };
            _mockPublisherSsoTokenGenerator.Setup(x => x.GenerateOAuthToken(It.IsAny<OAuthTokenRequest>())).Returns(token);
            _mockPublisherSsoCache.Setup(x => x.GetPublisherSsoInformationCache()).Returns(SsoOAuthPasswordGrantBjuData);
            _mockCompanySsoRepository.Setup(x => x.GetSsoDetails(It.IsAny<int>(), It.IsAny<long>())).Returns(companySsoDetail);

            //Act
            var actual = _target.ApplySso(PublisherOAuthPasswordGrantBjuSsoProcessRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedUrl, actual.DocumentUrl);
            Assert.IsTrue(actual.IsSsoORecognized);
            Assert.AreEqual(PublisherSsoRequestProtocol.OAuthPasswordGrantBju, actual.SsoProtocol);
        }

        #endregion

        #region TestData

        /// <summary>
        /// Gets the publisher SOAP sso process request.
        /// </summary>
        /// <value>
        /// The publisher SOAP sso process request.
        /// </value>
        private static PublisherSsoProcessRequest PublisherSoapSsoProcessRequest => new PublisherSsoProcessRequest
        {
            CompanyId = 2,
            IpAddress = "10.0.0.121",
            DocumentUrl = "http://www.nipr-online.eu",
            Isbn = "2655656656"
        };

        /// <summary>
        /// Gets the publisher SOAP sso process wrong URL request.
        /// </summary>
        /// <value>
        /// The publisher SOAP sso process wrong URL request.
        /// </value>
        private static PublisherSsoProcessRequest PublisherSoapSsoProcessWrongUrlRequest => new PublisherSsoProcessRequest
        {
            CompanyId = 2,
            IpAddress = "10.0.0.121",
            DocumentUrl = "232",
            Isbn = "2655656656"
        };

        /// <summary>
        /// Gets the publisher SOAP sso process query request.
        /// </summary>
        /// <value>
        /// The publisher SOAP sso process query request.
        /// </value>
        private static PublisherSsoProcessRequest PublisherSoapSsoProcessQueryRequest => new PublisherSsoProcessRequest
        {
            CompanyId = 2,
            IpAddress = "10.0.0.121",
            DocumentUrl = "http://www.nipr-online.eu?l1=256#bookmark",
            Isbn = "2655656656"
        };

        /// <summary>
        /// Gets the publisher SOAP sso process without URL request.
        /// </summary>
        /// <value>
        /// The publisher SOAP sso process without URL request.
        /// </value>
        private static PublisherSsoProcessRequest PublisherSoapSsoProcessWithoutUrlRequest => new PublisherSsoProcessRequest
        {
            CompanyId = 2,
            IpAddress = "10.0.0.121",
            Isbn = "2655656656",
            DocumentUrl = "http://www.nipr-online.eu"
        };

        /// <summary>
        /// Gets the publisher get sso process request.
        /// </summary>
        /// <value>
        /// The publisher get sso process request.
        /// </value>
        private static PublisherSsoProcessRequest PublisherGetSsoProcessRequest => new PublisherSsoProcessRequest
        {
            CompanyId = 2,
            IpAddress = "10.0.0.121",
            DocumentUrl = "http://www.berghauserpont.nl",
            Isbn = "2655656656"
        };

        /// <summary>
        /// Gets the publisher post sso process request.
        /// </summary>
        /// <value>
        /// The publisher post sso process request.
        /// </value>
        private static PublisherSsoProcessRequest PublisherPostSsoProcessRequest => new PublisherSsoProcessRequest
        {
            CompanyId = 2,
            IpAddress = "10.0.0.121",
            DocumentUrl = "http://www.berghauserpont.nl?li=1#bookmark1",
            Isbn = "2655656656"
        };

        /// <summary>
        /// Gets the publisher JWT bju sso process request.
        /// </summary>
        /// <value>
        /// The publisher JWT bju sso process request.
        /// </value>
        private static PublisherSsoProcessRequest PublisherJwtBjuSsoProcessRequest => new PublisherSsoProcessRequest
        {
            CompanyId = 2,
            IpAddress = "10.0.0.121",
            DocumentUrl = "https://boeken.rechtsgebieden.boomportaal.nl/publicaties/",
            Isbn = "2655656656"
        };

        /// <summary>
        /// Gets the publisher saml sso process request.
        /// </summary>
        /// <value>
        /// The publisher saml sso process request.
        /// </value>
        private static PublisherSsoProcessRequest PublisherSamlSsoProcessRequest => new PublisherSsoProcessRequest
        {
            CompanyId = 2,
            IpAddress = "10.0.0.121",
            DocumentUrl = "https://navigatorq.nl",
            Isbn = "2655656656"
        };

        /// <summary>
        /// Gets the publisher saml sso process with query string request.
        /// </summary>
        /// <value>
        /// The publisher saml sso process with query string request.
        /// </value>
        private static PublisherSsoProcessRequest PublisherSamlSsoProcessWithQueryStringRequest => new PublisherSsoProcessRequest
        {
            CompanyId = 2,
            IpAddress = "10.0.0.121",
            DocumentUrl = "https://navigatorq.nl?li=tst",
            Isbn = "2655656656"
        };

        /// <summary>
        /// Gets the publisher aes256 CBC sso process request.
        /// </summary>
        /// <value>
        /// The publisher aes256 CBC sso process request.
        /// </value>
        private static PublisherSsoProcessRequest PublisherAes256CbcSsoProcessRequest => new PublisherSsoProcessRequest
        {
            CompanyId = 2,
            IpAddress = "10.0.0.121",
            DocumentUrl = "https://www.bmmbulletin.nl",
            Isbn = "2655656656"
        };

        /// <summary>
        /// Gets the publisher aes256 cb with query string request.
        /// </summary>
        /// <value>
        /// The publisher aes256 cb with query string request.
        /// </value>
        private static PublisherSsoProcessRequest PublisherAes256CbWithQueryStringRequest => new PublisherSsoProcessRequest
        {
            CompanyId = 2,
            IpAddress = "10.0.0.121",
            DocumentUrl = "https://www.bmmbulletin.nl?li=jsw",
            Isbn = "2655656656"
        };

        /// <summary>
        /// Gets the publisher o authentication password grant for sdu sso process request.
        /// </summary>
        /// <value>
        /// The publisher o authentication password grant for sdu sso process request.
        /// </value>
        private static PublisherSsoProcessRequest PublisherOAuthPasswordGrantSduSsoProcessRequest => new PublisherSsoProcessRequest
        {
            CompanyId = 2,
            IpAddress = "10.0.0.121",
            DocumentUrl = "http://deeplink1.rechtspraak.nl",
            Isbn = "2655656656"
        };

        /// <summary>
        /// Gets the publisher o authentication client credential sso process request.
        /// </summary>
        /// <value>
        /// The publisher o authentication client credential sso process request.
        /// </value>
        private static PublisherSsoProcessRequest PublisherOAuthClientCredentialSsoProcessRequest => new PublisherSsoProcessRequest
        {
            CompanyId = 2,
            IpAddress = "10.0.0.121",
            DocumentUrl = "https://ontwikkel.omgevingsweb.nl",
            Isbn = "2655656656"
        };

        /// <summary>
        /// Gets the sso SOAP data.
        /// </summary>
        /// <value>
        /// The sso SOAP data.
        /// </value>
        private static List<SsoDetailDTO> SsoSoapData => new List<SsoDetailDTO>
        {
            new SsoDetailDTO
            {
                ID = 1,
                Name = "Reed business (Fiscaal Totaal)",
                SessionRequestURL = "https://net.reedxs.reedbusiness.net/authentication.asmx",
                Enabled= true,
                Protocol = PublisherSsoRequestProtocol.Soap,
                SessionRequestSessionID = "token",
                SOAPFunctionName = "LoginUser2",
                SOAPFunctionParams = "username,password,applicationname",
                SOAPProxyClassFilePath = @"D:\Projects\LI\SourceCode\li-frontend-modules\PublisherSSOProxyClasses\RBI.txt",
                SOAPProxyClassType = "Authentication",
                SOAPFunctionValue = "{1},kZgT3LW9+VA4bLs,www.legalintelligence.com",
                PublisherSSOURLPrefixes = new List<PublisherSSOURLPrefix> { new PublisherSSOURLPrefix {DocURLPrefix  = "http://www.nipr-online.eu"}},
                DocumentUrlPrefix = "http://www.nipr-online.eu"
            }
        };

        /// <summary>
        /// Gets the sso SOAP data with query.
        /// </summary>
        /// <value>
        /// The sso SOAP data with query.
        /// </value>
        private static List<SsoDetailDTO> SsoSoapDataWithQuery => new List<SsoDetailDTO>
        {
            new SsoDetailDTO
            {
                ID = 1,
                Name = "Reed business (Fiscaal Totaal)",
                SessionRequestURL = "https://net.reedxs.reedbusiness.net/authentication.asmx",
                Enabled= true,
                Protocol = PublisherSsoRequestProtocol.Soap,
                SessionRequestSessionID = "token",
                SOAPFunctionName = "LoginUser2",
                SOAPFunctionParams = "username,password,applicationname",
                SOAPProxyClassFilePath = @"D:\Projects\LI\SourceCode\li-frontend-modules\PublisherSSOProxyClasses\RBI.txt",
                SOAPProxyClassType = "Authentication",
                SOAPFunctionValue = "{1},kZgT3LW9+VA4bLs,www.legalintelligence.com",
                PublisherSSOURLPrefixes = new List<PublisherSSOURLPrefix> { new PublisherSSOURLPrefix {DocURLPrefix  = "http://www.nipr-online.eu"}},
                DocumentUrlPrefix = "http://www.nipr-online.eu?l1=256#bookmark",
                ExtraUrlParameters = "extra1"
            }
        };

        /// <summary>
        /// Gets the sso get data.
        /// </summary>
        /// <value>
        /// The sso get data.
        /// </value>
        private static List<SsoDetailDTO> SsoGetData => new List<SsoDetailDTO>
        {
            new SsoDetailDTO
            {
                ID = 2,
                Name = "Berghauser Pont",
                SessionRequestURL = "http://www.berghauserpont.nl/__sso/start.php?id={1}",
                Enabled= true,
                Protocol = PublisherSsoRequestProtocol.HttpGet,
                SessionRequestSessionID = "lisi",
                DocumentUrlPrefix = "http://www.berghauserpont.nl"
            }
        };

        /// <summary>
        /// Gets the sso get data.
        /// </summary>
        /// <value>
        /// The sso get data.
        /// </value>
        private static List<SsoDetailDTO> SsoPostData => new List<SsoDetailDTO>
        {
            new SsoDetailDTO
            {
                ID = 21,
                Name = "Berghauser Pont",
                SessionRequestURL = "http://www.berghauserpont.nl/__sso/start.php?id={1}",
                Enabled= true,
                Protocol = PublisherSsoRequestProtocol.HttpPost,
                SessionRequestSessionID = "lisi",
                DocumentUrlPrefix = "http://www.berghauserpont.nl?li=1#bookmark1",
                ExtraUrlParameters = "token=1"
            }
        };

        /// <summary>
        /// Gets the sso authentication password grant for sdu data.
        /// </summary>
        /// <value>
        /// The sso authentication password grant for sdu data.
        /// </value>
        private static List<SsoDetailDTO> SsoOAuthPasswordGrantSduData => new List<SsoDetailDTO>
        {
            new SsoDetailDTO
            {
                ID = 3,
                Name = "SDU OAuth password grant",
                SessionRequestURL = "https://sdu-cic.demo.clearstone.nl/identity/connect/token",
                Enabled= true,
                Protocol = PublisherSsoRequestProtocol.OAuthPasswordGrantSdu,
                ExtraUrlParameters = "http://deeplink1.rechtspraak.nl?test=1",
                OAuthUserName = "sdu-cic-trust",
                OAuthPassword = "Q6t$epruRa81",
                DocumentUrlPrefix = "http://deeplink1.rechtspraak.nl"
            }
        };

        /// <summary>
        /// Gets the sso o authentication password grant for sdu error data.
        /// </summary>
        /// <value>
        /// The sso o authentication password grant for sdu error data.
        /// </value>
        private static List<SsoDetailDTO> SsoOAuthPasswordGrantSduErrorData => new List<SsoDetailDTO>
        {
            new SsoDetailDTO
            {
                ID = 31,
                Name = "SDU OAuth password grant",
                SessionRequestURL = "https://sdu-cic.demo.clearstone.nl/identity/connect/token",
                Enabled= true,
                Protocol = PublisherSsoRequestProtocol.OAuthPasswordGrantSdu,
                ExtraUrlParameters = "test=1",
                OAuthUserName = "sdu-cic-trust",
                OAuthPassword = "Q6t$epruRa81",
                DocumentUrlPrefix = "http://deeplink1.rechtspraak.nl"
            }
        };

        /// <summary>
        /// Gets the sso o authentication password grant for sdu request data.
        /// </summary>
        /// <value>
        /// The sso o authentication password grant for sdu request data.
        /// </value>
        private static List<SsoDetailDTO> SsoOAuthPasswordGrantSduRequestData => new List<SsoDetailDTO>
        {
            new SsoDetailDTO
            {
                ID = 31,
                Name = "SDU OAuth password grant",
                SessionRequestURL = "https://sdu-cic.demo.clearstone.nl/identity/connect/token",
                Enabled= true,
                Protocol = PublisherSsoRequestProtocol.OAuthPasswordGrantSdu,
                ExtraUrlParameters = "http://deeplink1.rechtspraak.nl?test=1",
                OAuthUserName = "sdu-cic-trust",
                OAuthPassword = "Q6t$epruRa8",
                DocumentUrlPrefix = "http://deeplink1.rechtspraak.nl"
            }
        };

        /// <summary>
        /// Gets the sso JWT bju data.
        /// </summary>
        /// <value>
        /// The sso JWT bju data.
        /// </value>
        private static List<SsoDetailDTO> SsoJwtBjuData => new List<SsoDetailDTO>
        {
            new SsoDetailDTO
            {
                ID = 4,
                Name = "BJU SSO",
                Enabled= true,
                Protocol = PublisherSsoRequestProtocol.JwtBju,
                SessionRequestSessionID = "jwt",
                JWTIssuer = "LegalIntelligence",
                JWTSecret = "ZGpIwRnSQmiYXKBzgBg18rLUWB8waqg1eHbfUGhKJ1F2PgJE7EZi8TESUpVEVps",
                DocumentUrlPrefix = "https://boeken.rechtsgebieden.boomportaal.nl/publicaties/",
                ExtraUrlParameters = "li=jwt",
                URLParameters = "testUrl"
            }
        };

        /// <summary>
        /// Gets the sso saml data.
        /// </summary>
        /// <value>
        /// The sso saml data.
        /// </value>
        private static List<SsoDetailDTO> SsoSamlData => new List<SsoDetailDTO>
        {
            new SsoDetailDTO
            {
                ID = 5,
                Name = "Kluwer Navigator",
                Enabled= true,
                Protocol = PublisherSsoRequestProtocol.Saml,
                URLParameters = "idp=LegalIntelligence",
                AgentConfigFilePath = @"D:\Projects\LI\SourceCode\li-frontend-modules\LI.Web\agent-config_IdP.txt",
                DocumentUrlPrefix="https://navigatorq.nl"
            }
        };


        /// <summary>
        /// Gets the sso saml data for navigator.
        /// </summary>
        /// <value>
        /// The sso saml data for navigator.
        /// </value>
        private static List<SsoDetailDTO> SsoSamlDataForNavigator => new List<SsoDetailDTO>
        {
            new SsoDetailDTO
            {
                ID = 5,
                Name = "Kluwer Navigator",
                Enabled= true,
                Protocol = PublisherSsoRequestProtocol.Saml,
                URLParameters = "idp=LegalIntelligence",
                AgentConfigFilePath = @"D:\Projects\LI\SourceCode\li-frontend-modules\LI.Web\agent-config_IdP.txt",
                DocumentUrlPrefix="https://www.navigator.nl"
            }
        };

        /// <summary>
        /// Gets the sso saml query string.
        /// </summary>
        /// <value>
        /// The sso saml query string.
        /// </value>
        private static List<SsoDetailDTO> SsoSamlQueryString => new List<SsoDetailDTO>
        {
            new SsoDetailDTO
            {
                ID = 5,
                Name = "Kluwer Navigator",
                Enabled= true,
                Protocol = PublisherSsoRequestProtocol.Saml,
                URLParameters = "idp=LegalIntelligence",
                AgentConfigFilePath = @"D:\Projects\LI\SourceCode\li-frontend-modules\LI.Web\agent-config_IdP.txt",
                DocumentUrlPrefix="https://navigatorq.nl?li=tst"
            }
        };

        /// <summary>
        /// Gets the sso aes256 CBC data.
        /// </summary>
        /// <value>
        /// The sso aes256 CBC data.
        /// </value>
        private static List<SsoDetailDTO> SsoAes256CbcData => new List<SsoDetailDTO>
        {
            new SsoDetailDTO
            {
                ID = 6,
                Name = "M.A.D.Lex",
                Enabled= true,
                Protocol = PublisherSsoRequestProtocol.Aes,
               SessionRequestSessionID = "auth",
               JWTIssuer = "https://www.legalintelligence.com/",
               JWTSecret = "H+tfKIdk/uQeav08XlvkWrU1EsziiyOYbnc80BM3itWRO5//bAZ5zopg72ZUVmKIooQrNEUfwyuGUrtBDNdRqw==",
               DocumentUrlPrefix = "https://www.bmmbulletin.nl"

            }
        };

        /// <summary>
        /// Gets the sso aes256 CBC query string sso detail data.
        /// </summary>
        /// <value>
        /// The sso aes256 CBC query string sso detail data.
        /// </value>
        private static List<SsoDetailDTO> SsoAes256CbcQueryStringSsoDetailData => new List<SsoDetailDTO>
        {
            new SsoDetailDTO
            {
                ID = 6,
                Name = "M.A.D.Lex",
                Enabled= true,
                Protocol = PublisherSsoRequestProtocol.Aes,
                SessionRequestSessionID = "auth",
                JWTIssuer = "https://www.legalintelligence.com/",
                JWTSecret = "H+tfKIdk/uQeav08XlvkWrU1EsziiyOYbnc80BM3itWRO5//bAZ5zopg72ZUVmKIooQrNEUfwyuGUrtBDNdRqw==",
                DocumentUrlPrefix = "https://www.bmmbulletin.nl?li=jsw"

            }
        };

        /// <summary>
        /// Gets the sso authentication client credential data.
        /// </summary>
        /// <value>
        /// The sso authentication client credential data.
        /// </value>
        private static List<SsoDetailDTO> SsoOAuthClientCredentialData => new List<SsoDetailDTO>
        {
            new SsoDetailDTO
            {
                ID = 7,
                Name = "SDU OAuth password grant",
                SessionRequestURL = "https://ontwikkel.omgevingsweb.nl/oauth/token/",
                Enabled= true,
                Protocol = PublisherSsoRequestProtocol.OAuthClientCredential,
                SessionRequestSessionID = "li_token",
                OAuthUserName = "2i4fU3LoNuOiJ21DVIpx1U0riBvMDnRhlwdme8bK1",
                OAuthPassword = "gWNML40Kz5iRiAue612LL5DLiZXoahSdLOuI0N9ew",
                DocumentUrlPrefix = "https://ontwikkel.omgevingsweb.nl"
            }
        };

        /// <summary>
        /// Gets the sso o authentication client credential extra parameters data.
        /// </summary>
        /// <value>
        /// The sso o authentication client credential extra parameters data.
        /// </value>
        private static List<SsoDetailDTO> SsoOAuthClientCredentialWithExtraParametersData => new List<SsoDetailDTO>
        {
            new SsoDetailDTO
            {
                ID = 7,
                Name = "SDU OAuth password grant",
                SessionRequestURL = "https://ontwikkel.omgevingsweb.nl/oauth/token/",
                Enabled= true,
                Protocol = PublisherSsoRequestProtocol.OAuthClientCredential,
                SessionRequestSessionID = "li_token",
                OAuthUserName = "2i4fU3LoNuOiJ21DVIpx1U0riBvMDnRhlwdme8bK1",
                OAuthPassword = "gWNML40Kz5iRiAue612LL5DLiZXoahSdLOuI0N9ew",
                DocumentUrlPrefix = "https://ontwikkel.omgevingsweb.nl",
                ExtraUrlParameters = "token=1"
            }
        };

        /// <summary>
        /// Gets the sso o authentication client credential null data.
        /// </summary>
        /// <value>
        /// The sso o authentication client credential null data.
        /// </value>
        private static List<SsoDetailDTO> SsoOAuthClientCredentialNullData => new List<SsoDetailDTO>
        {
            new SsoDetailDTO
            {
                ID = 7,
                Name = "SDU OAuth password grant",
                SessionRequestURL = "https://ontwikkel.omgevingsweb.nl/oauth/token/",
                Enabled= true,
                Protocol = PublisherSsoRequestProtocol.OAuthClientCredential,
                SessionRequestSessionID = "li_token",
                DocumentUrlPrefix = "https://ontwikkel.omgevingsweb.nl",
                ExtraUrlParameters = "token=1"
            }
        };

        /// <summary>
        /// Gets the sso o authentication password grant bju data.
        /// </summary>
        /// <value>
        /// The sso o authentication password grant bju data.
        /// </value>
        private static List<SsoDetailDTO> SsoOAuthPasswordGrantBjuData => new List<SsoDetailDTO>
        {
            new SsoDetailDTO
            {
                ID = 4,
                Name = "BJU OAuth password grant",
                SessionRequestURL = "https://acc-account.boom.nl/auth/realms/boom/protocol/openid-connect/token",
                Enabled= true,
                Protocol = PublisherSsoRequestProtocol.OAuthPasswordGrantBju,
                OAuthUserName = "legal-intelligence",
                OAuthPassword = "fb0f982d-37b6-4980-9671-baf7aff42961",
                SessionRequestSessionID="access_token",
                DocumentUrlPrefix = "https://beta.boomportaal.nl/book/9789462361041",

            }
        };

        /// <summary>
        /// Gets the publisher o authentication password grant bju sso process request.
        /// </summary>
        /// <value>
        /// The publisher o authentication password grant bju sso process request.
        /// </value>
        private static PublisherSsoProcessRequest PublisherOAuthPasswordGrantBjuSsoProcessRequest => new PublisherSsoProcessRequest
        {
            CompanyId = 2,
            IpAddress = "10.0.0.121",
            DocumentUrl = "https://beta.boomportaal.nl/book/9789462361041",
            Isbn = "2655656656"
        };

        #endregion

    }
}