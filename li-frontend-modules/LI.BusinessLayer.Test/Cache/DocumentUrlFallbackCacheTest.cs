using LI.BusinessLayer.Cache;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Caching.CustomCache;
using LI.Core.Common.Constants;
using LI.Data.Repository.Document;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;

namespace LI.BusinessLayer.Test.Cache
{
    /// <summary>
    /// Document URL fallback cache test class
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class DocumentUrlFallbackCacheTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IDocumentUrlFallbackCache _target;

        /// <summary>
        /// The mock custom cache client
        /// </summary>
        private Mock<ICustomCacheClient> _mockCustomCacheClient;

        /// <summary>
        /// The mock document URL fallback repository
        /// </summary>
        private Mock<IDocumentUrlFallbackRepository> _mockDocumentUrlFallbackRepository;

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the test context.
        /// </summary>
        /// <value>
        /// The test context.
        /// </value>
        [CLSCompliant(false)]
        public TestContext TestContext { get; set; }

        #endregion

        #region Additional test attributes

        /// <summary>
        /// Initializes the test
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _mockCustomCacheClient = new Mock<ICustomCacheClient>();
            _mockDocumentUrlFallbackRepository = new Mock<IDocumentUrlFallbackRepository>();
            _target = new DocumentUrlFallbackCache(SubSiteCode.DefaultSubSiteCode, _mockCustomCacheClient.Object, _mockDocumentUrlFallbackRepository.Object)
            {
                UiCultureCode = CultureCode.DutchNetherlands
            };
        }

        /// <summary>
        /// Clean up the test
        /// </summary>
        [TestCleanup]
        public void MyTestCleanup()
        {
            CleanupTest();
        }

        #endregion

        #region Methods

        /// <summary>
        /// Scenario: Test "IsUrlPrefixExist" method to check url exist or not.
        /// Expectation: Url prefix should be exist. 
        ///</summary>
        [TestMethod]
        public void IsUrlPrefixExistTest()
        {
            //Arrange
            _mockCustomCacheClient.Setup(x => x.GetItem<ICollection<string>>(It.IsAny<string>())).Returns((ICollection<string>)null);
            _mockDocumentUrlFallbackRepository.Setup(x => x.GetDocumentUrlPrefixes()).Returns(new List<string>
            {
                "http://deeplink.rechtspraak.nl",
                "https://web.tst.legalintelligence.com"
            });

            //Act
            var actual = _target.IsUrlPrefixExist("https://web.tst.legalintelligence.com");

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(true, actual);
        }

        /// <summary>
        /// Scenario: Test "IsUrlPrefixExist" method to check url exist or not.
        /// Expectation: Url prefix should not be exist. 
        ///</summary>
        [TestMethod]
        public void IsUrlPrefixNotExistTest()
        {
            //Arrange
            _mockCustomCacheClient.Setup(x => x.GetItem<ICollection<string>>(It.IsAny<string>())).Returns((ICollection<string>)null);
            _mockDocumentUrlFallbackRepository.Setup(x => x.GetDocumentUrlPrefixes()).Returns(new List<string>
            {
                "http://deeplink.rechtspraak.nl",
                "https://web.tst.legalintelligence.com"
            });

            //Act
            var actual = _target.IsUrlPrefixExist("https://webtst.legalintelligence.com");

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(false, actual);
        }

        /// <summary>
        /// Scenario: Test "Expire" method
        /// Expectation: SetExpired method should be invoked. 
        ///</summary>
        [TestMethod]
        public void ExpireTest()
        {
            //Arrange
            _mockCustomCacheClient.Setup(x => x.SetExpired(It.IsAny<string>())).Verifiable();
            
            //Act
            _target.Expire();

            //Assert
            _mockCustomCacheClient.Verify();
        }

        #endregion
    }
}
