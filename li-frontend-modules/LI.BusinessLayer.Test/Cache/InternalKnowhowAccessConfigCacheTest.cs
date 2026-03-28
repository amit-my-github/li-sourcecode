using LI.BusinessLayer.AccessCode.Data;
using LI.BusinessLayer.Cache;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Caching.DistributedCache;
using LI.Core.Common.Constants;
using LI.Data.Repository.Company;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;

namespace LI.BusinessLayer.Test.Cache
{
    /// <summary>
    /// Internal knowhow access configuration cache test class
    /// </summary>
    [TestClass]
    public class InternalKnowhowAccessConfigCacheTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IInternalKnowhowAccessConfigCache _target;

        /// <summary>
        /// The mock distributed cache client
        /// </summary>
        private Mock<IDistributedCacheClient> _mockDistributedCacheClient;

        /// <summary>
        /// The mock company repository
        /// </summary>
        private Mock<ICompanyRepository> _mockCompanyRepository;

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
            _mockDistributedCacheClient = new Mock<IDistributedCacheClient>();
            _mockCompanyRepository = new Mock<ICompanyRepository>();
            _target = new InternalKnowhowAccessConfigCache(SubSiteCode.LegalIntelligence, _mockDistributedCacheClient.Object, _mockCompanyRepository.Object)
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
        /// Scenario: Test "GetCache" method
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void GetCacheTest()
        {
            //Arrange
            const int companyId = 2;
            _mockDistributedCacheClient.Setup(x => x.GetItem<InternalKnowhowAccessCache>(It.IsAny<string>())).Returns(new InternalKnowhowAccessCache { CompanyId = 2 });

            //Act
            var actual = _target.GetCache(companyId);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test "PutCache" method
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void PutCacheTest()
        {
            //Arrange
            const int companyId = 2;
            var internalKnowhowAccessData = new InternalKnowhowAccessCache{CompanyId = 2};
            InternalKnowhowAccessCache expected = null;
            _mockDistributedCacheClient.Setup(x => x.Store(It.IsAny<string>(), It.IsAny<InternalKnowhowAccessCache>(), It.IsAny<DateTime>())).Callback((string key, InternalKnowhowAccessCache value, DateTime expiryAt) => { expected = value; });

            //Act
            _target.PutCache(internalKnowhowAccessData, companyId);

            //Assert
            Assert.IsNotNull(expected);
        }

        /// <summary>
        /// Scenario: Test "ExpireAllCache" method
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void ExpireAllCacheTest()
        {
            //Arrange
            var removedKeys = new List<string>();
            _mockDistributedCacheClient.Setup(x => x.Remove(It.IsAny<string>())).Callback((string key) => removedKeys.Add(key));
            _mockCompanyRepository.Setup(x => x.GetEnhancedInternalKnowhowAccessEnabledCompanyIds()).Returns(new List<int> {2, 3, 4});

            //Act
            _target.ExpireAllCache();

            //Assert
            Assert.AreEqual(3, removedKeys.Count);
        }

        /// <summary>
        /// Scenario: Test "ExpireAllCache" method when no company
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void ExpireAllCacheWhenNoCompanyTest()
        {
            //Arrange
            var removedKeys = new List<string>();
            _mockDistributedCacheClient.Setup(x => x.Remove(It.IsAny<string>())).Callback((string key) => removedKeys.Add(key));
            _mockCompanyRepository.Setup(x => x.GetEnhancedInternalKnowhowAccessEnabledCompanyIds()).Returns<List<string>>(null);

            //Act
            _target.ExpireAllCache();

            //Assert
            Assert.AreEqual(0, removedKeys.Count);
        }

        /// <summary>
        /// Scenario: Test "ExpireCache" method
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void ExpireCacheTest()
        {
            //Arrange
            const int companyId = 2;
            var removedKeys = new List<string>();
            _mockDistributedCacheClient.Setup(x => x.Remove(It.IsAny<string>())).Callback((string key) => removedKeys.Add(key));

            //Act
            _target.ExpireCache(companyId);

            //Assert
            Assert.AreEqual(1, removedKeys.Count);
        }

        #endregion
    }
}
