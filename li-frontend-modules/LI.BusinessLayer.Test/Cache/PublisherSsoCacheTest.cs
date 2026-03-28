using LI.BusinessLayer.Cache;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Caching.DistributedCache;
using LI.Core.Common.Constants;
using LI.Data.Entity;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Publisher;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;

namespace LI.BusinessLayer.Test.Cache
{
    /// <summary>
    /// Publisher sso cache test class
    /// </summary>
    [TestClass]
    public class PublisherSsoCacheTest : TestBase
    {
        #region Properties

        /// <summary>
        /// The _target
        /// </summary>

        private PublisherSsoCache _target;

        /// <summary>
        /// Gets or sets the test context.
        /// </summary>
        /// <value>
        /// The test context.
        /// </value>
        [CLSCompliant(false)]
        public TestContext TestContext { get; set; }

        /// <summary>
        /// The mock sso detail repository
        /// </summary>
        private Mock<ISsoDetailRepository> _mockSsoDetailRepository;

        /// <summary>
        /// The mock distributed cache client
        /// </summary>
        private Mock<IDistributedCacheClient> _mockDistributedCacheClient;

        #endregion

        #region Additional test attributes

        /// <summary>
        /// Use TestInitialize to run code before running each test
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _mockDistributedCacheClient = new Mock<IDistributedCacheClient>();
            _mockSsoDetailRepository = new Mock<ISsoDetailRepository>();
            _target = new PublisherSsoCache(SubSiteCode.LegalIntelligence, _mockDistributedCacheClient.Object, _mockSsoDetailRepository.Object)
            {
                UiCultureCode = CultureCode.DutchNetherlands
            };
        }

        /// <summary>
        /// 
        /// 
        /// Use TestCleanup to run code after running each test
        /// </summary>
        [TestCleanup]
        public void MyTestCleanup()
        {
            _target = null;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Scenario: Test method for "Expire".
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void ExpireTest()
        {
            //Arrange
            _mockDistributedCacheClient.Setup(x => x.Remove(DistributedCacheKeys.PublisherSsoCache)).Verifiable();

            //Act
            _target.Expire();

            //Assert
            _mockDistributedCacheClient.Verify();
        }

        /// <summary>
        /// Scenario: Test method for get publisher sso information from cache
        /// Expectation: Result should return the publisher sso detail from cache. 
        ///</summary>
        [TestMethod]
        public void GetPublisherSsoInformationWithCacheTest()
        {
            //Arrange
            _mockDistributedCacheClient.Setup(x => x.GetItem<ICollection<SsoDetailDTO>>(It.IsAny<string>())).Returns(SsoSoapData).Verifiable();

            //Act
            var actual = _target.GetPublisherSsoInformationCache();

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual);
            Assert.AreEqual(PublisherSsoRequestProtocol.Soap, actual.ElementAt(0).Protocol);
            Assert.AreEqual(true, actual.ElementAt(0).Enabled);
            Assert.AreEqual("username,password,applicationName", actual.ElementAt(0).SOAPFunctionParams);
            Assert.AreEqual("LoginUser2", actual.ElementAt(0).SOAPFunctionName);
            _mockDistributedCacheClient.Verify();
        }

        /// <summary>
        /// Scenario: Test method for get publisher sso information from database while first time access
        /// Expectation: Result should return the publisher sso detail from database. 
        ///</summary>
        [TestMethod]
        public void GetPublisherSsoInformationWithTest()
        {
            //Arrange
            _mockSsoDetailRepository.Setup(x => x.GetPublisherSsoInformation()).Returns(SsoSoapData);

            //Act
            var actual = _target.GetPublisherSsoInformationCache();

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(PublisherSsoRequestProtocol.Soap, actual.ElementAt(0).Protocol);
            Assert.AreEqual(true, actual.ElementAt(0).Enabled);
            Assert.AreEqual("username,password,applicationName", actual.ElementAt(0).SOAPFunctionParams);
            Assert.AreEqual("LoginUser2", actual.ElementAt(0).SOAPFunctionName);
        }

        #endregion

        #region TestData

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
                SOAPFunctionParams = "username,password,applicationName",
                SOAPProxyClassFilePath = @"D:\Projects\LI\SourceCode\li-frontend-modules\PublisherSSOProxyClasses\RBI.txt",
                SOAPProxyClassType = "Authentication",
                SOAPFunctionValue = "{1},kZgT3LW9+VA4bLs,www.legalintelligence.com",
                PublisherSSOURLPrefixes = new List<PublisherSSOURLPrefix> { new PublisherSSOURLPrefix {DocURLPrefix  = "http://www.nipr-online.eu"}},
                DocumentUrlPrefix = "http://www.nipr-online.eu"
            }
        };

        #endregion
    }
}