using LI.BusinessLayer.AccessCode.Data;
using LI.BusinessLayer.Cache;
using LI.BusinessLayer.Source;
using LI.BusinessLayer.SubSite;
using LI.BusinessLayer.Test.AccessCode;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Caching.CustomCache;
using LI.Core.Caching.DistributedCache;
using LI.Core.Common.Constants;
using LI.Data.Repository.AccessCode;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Data;
using SubSiteInformation = LI.Model.BusinessModel.SubSite.SubSiteInformation;

namespace LI.BusinessLayer.Test.Cache
{
    /// <summary>
    /// Access code cache test class
    /// </summary>
    [TestClass]
    public class AccessCodeCacheTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IAccessCodeCache _target;

        /// <summary>
        /// The mock distributed cache client
        /// </summary>
        private Mock<IDistributedCacheClient> _mockDistributedCacheClient;

        /// <summary>
        /// The mock access code repository
        /// </summary>
        private Mock<IAccessCodeRepository> _mockAccessCodeRepository;

        /// <summary>
        /// The mock custom cache client
        /// </summary>
        private Mock<ICustomCacheClient> _mockCustomCacheClient;

        /// <summary>
        /// The mock sub site information
        /// </summary>
        private Mock<ISubSiteInformation> _mockSubSiteInformation;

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
            _mockAccessCodeRepository = new Mock<IAccessCodeRepository>();
            _mockCustomCacheClient = new Mock<ICustomCacheClient>();
            _mockSubSiteInformation = new Mock<ISubSiteInformation>();
            _target = new AccessCodeCache(SubSiteCode.LegalIntelligence, _mockDistributedCacheClient.Object, _mockCustomCacheClient.Object, _mockAccessCodeRepository.Object, _mockSubSiteInformation.Object)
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
        /// Scenario: Test "GetCompanyAccessCode" method
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void GetCompanyAccessCodeTest()
        {
            //Arrange
            const int companyId = 2;
            const string subSiteCode = SubSiteCode.LegalIntelligence;
            var pt = new PrivateType(typeof(AccessCodeCache));
            pt.SetStaticFieldOrProperty("_globalTimestampLastCheckOn", null);
            pt.SetStaticFieldOrProperty("_globalTimestamp", null);
            _mockDistributedCacheClient.Setup(x => x.GetItem<AccessCache>(It.IsAny<string>())).Returns(new AccessCache { Timestamp = new DateTime(2016, 01, 02, 13, 40, 30), AccessCodes = new List<string> { "KLU_ESV_NW" } });
            _mockDistributedCacheClient.Setup(x => x.GetItem<DateTime?>(It.IsAny<string>())).Returns<DateTime?>(null);

            //Act
            var actual = _target.GetCompanyAccessCode(companyId, subSiteCode);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.AccessCodes.Count);
        }

        /// <summary>
        /// Scenario: Test "GetUserAccessCode" method
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void GetUserAccessCodeTest()
        {
            //Arrange
            const int userId = 11109;
            const string subSiteCode = SubSiteCode.LegalIntelligence;
            var pt = new PrivateType(typeof(AccessCodeCache));
            pt.SetStaticFieldOrProperty("_globalTimestampLastCheckOn", DateTime.Now.AddMinutes(-5));
            pt.SetStaticFieldOrProperty("_globalTimestamp", new DateTime(2016, 01, 02, 14, 40, 30));
            _mockDistributedCacheClient.Setup(x => x.GetItem<AccessCache>(It.IsAny<string>())).Returns(new AccessCache { Timestamp = new DateTime(2016, 01, 02, 13, 40, 30), AccessCodes = new List<string> { "KLU_ESV_NW" } });
            _mockDistributedCacheClient.Setup(x => x.GetItem<DateTime?>(It.IsAny<string>())).Returns<DateTime?>(null);

            //Act
            var actual = _target.GetUserAccessCode(userId, subSiteCode);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test "GetUserDeviation" method
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void GetUserDeviationTest()
        {
            //Arrange
            const int userId = 11109;
            var pt = new PrivateType(typeof(AccessCodeCache));
            pt.SetStaticFieldOrProperty("_globalTimestampLastCheckOn", DateTime.Now.AddMinutes(-5));
            pt.SetStaticFieldOrProperty("_globalTimestamp", new DateTime(2016, 01, 02, 14, 40, 30));
            _mockDistributedCacheClient.Setup(x => x.GetItem<DeviationCache>(It.IsAny<string>())).Returns(new DeviationCache {Timestamp = new DateTime(2016, 01, 02, 13, 40, 30), HasDeviation = true});
            _mockDistributedCacheClient.Setup(x => x.GetItem<DateTime?>(It.IsAny<string>())).Returns<DateTime?>(null);

            //Act
            var actual = _target.GetUserDeviation(userId);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test "SetCompanyAccessCodeCache" method
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void SetCompanyAccessCodeCacheTest()
        {
            //Arrange
            const int companyId = 2;
            const string subSiteCode = SubSiteCode.LegalIntelligence;
            AccessCache expected = null;
            _mockDistributedCacheClient.Setup(x => x.Store(It.IsAny<string>(), It.IsAny<AccessCache>(), It.IsAny<DateTime>())).Callback((string key, AccessCache value, DateTime expiryAt) => { expected = value; });

            //Act
            _target.SetCompanyAccessCodeCache(companyId, subSiteCode, new AccessCache { Timestamp = new DateTime(2016, 01, 02, 13, 40, 30) });

            //Assert
            Assert.IsNotNull(expected);
        }

        /// <summary>
        /// Scenario: Test "SetUserAccessCodeCache" method
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void SetUserAccessCodeCacheTest()
        {
            //Arrange
            const int userId = 11109;
            const string subSiteCode = SubSiteCode.LegalIntelligence;
            AccessCache expected = null;
            _mockDistributedCacheClient.Setup(x => x.Store(It.IsAny<string>(), It.IsAny<AccessCache>(), It.IsAny<DateTime>())).Callback((string key, AccessCache value, DateTime expiryAt) => { expected = value; });

            //Act
            _target.SetUserAccessCodeCache(userId, subSiteCode, new AccessCache { Timestamp = new DateTime(2016, 01, 02, 13, 40, 30) });

            //Assert
            Assert.IsNotNull(expected);
        }

        /// <summary>
        /// Scenario: Test "SetUserDeviationCache" method
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void SetUserDeviationCacheTest()
        {
            //Arrange
            const int userId = 11109;
            DeviationCache expected = null;
            _mockDistributedCacheClient.Setup(x => x.Store(It.IsAny<string>(), It.IsAny<DeviationCache>(), It.IsAny<DateTime>())).Callback((string key, DeviationCache value, DateTime expiryAt) => { expected = value; });

            //Act
            _target.SetUserDeviationCache(userId, new DeviationCache { Timestamp = new DateTime(2016, 01, 02, 13, 40, 30) });

            //Assert
            Assert.IsNotNull(expected);
        }

        /// <summary>
        /// Scenario: Test "GetCompanyFreeAccessCodeCache" method
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void GetCompanyFreeAccessCodeCacheTest()
        {
            //Arrange
            const int companyId = 2;
            var pt = new PrivateType(typeof(AccessCodeCache));
            pt.SetStaticFieldOrProperty("_freeAccessCodeGlobalTimestampLastCheckOn", null);
            pt.SetStaticFieldOrProperty("_freeAccessCodeGlobalTimestamp", null);
            _mockDistributedCacheClient.Setup(x => x.GetItem<FreeAccessCodeCache>(It.IsAny<string>())).Returns(new FreeAccessCodeCache { Timestamp = new DateTime(2016, 01, 02, 13, 40, 30), AccessCodes = new List<FreeAccessCodeCacheItem> { new FreeAccessCodeCacheItem { AccessCode = "_FREE_", SubSiteCode = "LI" } } });
            _mockDistributedCacheClient.Setup(x => x.GetItem<DateTime?>(It.IsAny<string>())).Returns<DateTime?>(null);

            //Act
            var actual = _target.GetCompanyFreeAccessCodeCache(companyId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.AccessCodes.Count);
        }

        /// <summary>
        /// Scenario: Test "SetCompanyFreeAccessCodeCache" method
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void SetCompanyFreeAccessCodeCacheTest()
        {
            //Arrange
            const int companyId = 2;
            FreeAccessCodeCache expected = null;
            _mockDistributedCacheClient.Setup(x => x.Store(It.IsAny<string>(), It.IsAny<FreeAccessCodeCache>(), It.IsAny<DateTime>())).Callback((string key, FreeAccessCodeCache value, DateTime expiryAt) => { expected = value; });

            //Act
            _target.SetCompanyFreeAccessCodeCache(companyId, new FreeAccessCodeCache { Timestamp = new DateTime(2016, 01, 02, 13, 40, 30) });

            //Assert
            Assert.IsNotNull(expected);
        }

        /// <summary>
        /// Scenario: Test "GetAccessCodePublicSourceMappingCache" method
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void GetAccessCodePublicSourceMappingCacheTest()
        {
            //Arrange
            const int companyId = 2;
            const string subSiteCode = SubSiteCode.LegalIntelligence;
            var pt = new PrivateType(typeof(AccessCodeCache));
            pt.SetStaticFieldOrProperty("_accessCodePublicSourceMappingGlobalTimestampLastCheckOn", null);
            pt.SetStaticFieldOrProperty("_accessCodePublicSourceMappingGlobalTimestamp", null);
            _mockDistributedCacheClient.Setup(x => x.GetItem<AccessCodePublicSourceMappingCache>(It.IsAny<string>())).Returns(new AccessCodePublicSourceMappingCache { Timestamp = new DateTime(2016, 01, 02, 13, 40, 30), Mapping = AccessCodeFilterGeneratorTest.GetMapping() });
            _mockDistributedCacheClient.Setup(x => x.GetItem<DateTime?>(It.IsAny<string>())).Returns<DateTime?>(null);

            //Act
            var actual = _target.GetAccessCodePublicSourceMappingCache(companyId, subSiteCode);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(3, actual.Mapping.Count);
        }

        /// <summary>
        /// Scenario: Test "SetAccessCodePublicSourceMappingCache" method
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void SetAccessCodePublicSourceMappingCacheTest()
        {
            //Arrange
            const int companyId = 2;
            const string subSiteCode = SubSiteCode.LegalIntelligence;
            AccessCodePublicSourceMappingCache expected = null;
            _mockDistributedCacheClient.Setup(x => x.Store(It.IsAny<string>(), It.IsAny<AccessCodePublicSourceMappingCache>(), It.IsAny<DateTime>())).Callback((string key, AccessCodePublicSourceMappingCache value, DateTime expiryAt) => { expected = value; });

            //Act
            _target.SetAccessCodePublicSourceMappingCache(companyId, subSiteCode, new AccessCodePublicSourceMappingCache { Timestamp = new DateTime(2016, 01, 02, 13, 40, 30) });

            //Assert
            Assert.IsNotNull(expected);
        }

        /// <summary>
        /// Scenario: Test "GetCompanyAccessCodeSolrFilter" method
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void GetCompanyAccessCodeSolrFilterTest()
        {
            //Arrange
            const int companyId = 2;
            const string subSiteCode = SubSiteCode.LegalIntelligence;
            var pt = new PrivateType(typeof(AccessCodeCache));
            pt.SetStaticFieldOrProperty("_accessCodeSolrFilterGlobalTimestampLastCheckOn", null);
            pt.SetStaticFieldOrProperty("_accessCodeSolrFilterGlobalTimestamp", null);
            _mockDistributedCacheClient.Setup(x => x.GetItem<AccessCodeSolrFilterCache>(It.IsAny<string>())).Returns(new AccessCodeSolrFilterCache { Timestamp = new DateTime(2016, 01, 02, 13, 40, 30), Filter = "AccessCode:(\"Internal_2_NW\")" });
            _mockDistributedCacheClient.Setup(x => x.GetItem<DateTime?>(It.IsAny<string>())).Returns<DateTime?>(null);

            //Act
            var actual = _target.GetCompanyAccessCodeSolrFilter(companyId, subSiteCode);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("AccessCode:(\"Internal_2_NW\")", actual.Filter);
        }

        /// <summary>
        /// Scenario: Test "GetUserAccessCodeSolrFilter" method
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void GetUserAccessCodeSolrFilterTest()
        {
            //Arrange
            const int userId = 11109;
            const string subSiteCode = SubSiteCode.LegalIntelligence;
            var pt = new PrivateType(typeof(AccessCodeCache));
            pt.SetStaticFieldOrProperty("_accessCodeSolrFilterGlobalTimestampLastCheckOn", DateTime.Now.AddMinutes(-5));
            pt.SetStaticFieldOrProperty("_accessCodeSolrFilterGlobalTimestamp", new DateTime(2016, 01, 02, 14, 40, 30));
            _mockDistributedCacheClient.Setup(x => x.GetItem<AccessCodeSolrFilterCache>(It.IsAny<string>())).Returns(new AccessCodeSolrFilterCache { Timestamp = new DateTime(2016, 01, 02, 13, 40, 30), Filter = "AccessCode:(\"Internal_2_NW\")" });
            _mockDistributedCacheClient.Setup(x => x.GetItem<DateTime?>(It.IsAny<string>())).Returns<DateTime?>(null);

            //Act
            var actual = _target.GetUserAccessCodeSolrFilter(userId, subSiteCode);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test "SetCompanyAccessCodeSolrFilterCache" method
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void SetCompanyAccessCodeSolrFilterCacheTest()
        {
            //Arrange
            const int companyId = 2;
            const string subSiteCode = SubSiteCode.LegalIntelligence;
            AccessCodeSolrFilterCache expected = null;
            _mockDistributedCacheClient.Setup(x => x.Store(It.IsAny<string>(), It.IsAny<AccessCodeSolrFilterCache>(), It.IsAny<DateTime>())).Callback((string key, AccessCodeSolrFilterCache value, DateTime expiryAt) => { expected = value; });

            //Act
            _target.SetCompanyAccessCodeSolrFilterCache(companyId, subSiteCode, new AccessCodeSolrFilterCache { Timestamp = new DateTime(2016, 01, 02, 13, 40, 30) });

            //Assert
            Assert.IsNotNull(expected);
        }

        /// <summary>
        /// Scenario: Test "SetUserAccessCodeSolrFilterCache" method
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void SetUserAccessCodeSolrFilterCacheTest()
        {
            //Arrange
            const int userId = 11109;
            const string subSiteCode = SubSiteCode.LegalIntelligence;
            AccessCodeSolrFilterCache expected = null;
            _mockDistributedCacheClient.Setup(x => x.Store(It.IsAny<string>(), It.IsAny<AccessCodeSolrFilterCache>(), It.IsAny<DateTime>())).Callback((string key, AccessCodeSolrFilterCache value, DateTime expiryAt) => { expected = value; });

            //Act
            _target.SetUserAccessCodeSolrFilterCache(userId, subSiteCode, new AccessCodeSolrFilterCache { Timestamp = new DateTime(2016, 01, 02, 13, 40, 30) });

            //Assert
            Assert.IsNotNull(expected);
        }

        /// <summary>
        /// Scenario: Test "GetAllAccessCode" method
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void GetAllAccessCodeTest()
        {
            //Arrange
            _mockCustomCacheClient.Setup(x => x.GetItem<DataSet>(It.IsAny<string>())).Returns<DataSet>(null);
            _mockAccessCodeRepository.Setup(x => x.GetAllAccessCode()).Returns(AccessCodeOptimizerTest.GetAllAccessCodes());
            _mockCustomCacheClient.Setup(x => x.Put(It.IsAny<string>(), It.IsAny<DataSet>()));
            
            //Act
            var actual = _target.GetAllAccessCode();

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test "GetCompanyExcludedAccessCodeCache" method
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void GetCompanyExcludedAccessCodeCacheTest()
        {
            //Arrange
            const int companyId = 2;
            const string subSiteCode = SubSiteCode.LegalIntelligence;
            var pt = new PrivateType(typeof(AccessCodeCache));
            pt.SetStaticFieldOrProperty("_excludedAccessCodeGlobalTimestampLastCheckOn", null);
            pt.SetStaticFieldOrProperty("_excludedAccessCodeGlobalTimestamp", null);
            _mockDistributedCacheClient.Setup(x => x.GetItem<ExcludedAccessCodeCache>(It.IsAny<string>())).Returns(new ExcludedAccessCodeCache { Timestamp = new DateTime(2016, 01, 02, 13, 40, 30), AccessCodes = new List<string> { "ABC_XYZ" } });
            _mockDistributedCacheClient.Setup(x => x.GetItem<DateTime?>(It.IsAny<string>())).Returns<DateTime?>(null);

            //Act
            var actual = _target.GetCompanyExcludedAccessCodeCache(companyId, subSiteCode);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.AccessCodes.Count);
        }

        /// <summary>
        /// Scenario: Test "SetCompanyExcludedAccessCodeCache" method
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void SetCompanyExcludedAccessCodeCacheTest()
        {
            //Arrange
            const int companyId = 2;
            const string subSiteCode = SubSiteCode.LegalIntelligence;
            ExcludedAccessCodeCache expected = null;
            _mockDistributedCacheClient.Setup(x => x.Store(It.IsAny<string>(), It.IsAny<ExcludedAccessCodeCache>(), It.IsAny<DateTime>())).Callback((string key, ExcludedAccessCodeCache value, DateTime expiryAt) => { expected = value; });

            //Act
            _target.SetCompanyExcludedAccessCodeCache(companyId, subSiteCode, new ExcludedAccessCodeCache { Timestamp = new DateTime(2016, 01, 02, 13, 40, 30) });

            //Assert
            Assert.IsNotNull(expected);
        }

        /// <summary>
        /// Scenario: Test "GetExcludedSourcesSolrFilter" method
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void GetExcludedSourcesSolrFilterTest()
        {
            //Arrange
            _mockDistributedCacheClient.Setup(x => x.GetItem<ExcludedSourcesSolrFilterCache>(It.IsAny<string>())).Returns(new ExcludedSourcesSolrFilterCache { Timestamp = new DateTime(2016, 01, 02, 13, 40, 30), Filter = "NOT Source:(\"1422\")" });
            _mockDistributedCacheClient.Setup(x => x.GetItem<DateTime?>(It.IsAny<string>())).Returns<DateTime?>(null);

            //Act
            var actual = _target.GetExcludedSourcesSolrFilter();

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test "SetExcludedSourcesSolrFilter" method
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void SetExcludedSourcesSolrFilterTest()
        {
            //Arrange
            ExcludedSourcesSolrFilterCache expected = null;
            _mockDistributedCacheClient.Setup(x => x.Store(It.IsAny<string>(), It.IsAny<ExcludedSourcesSolrFilterCache>(), It.IsAny<DateTime>())).Callback((string key, ExcludedSourcesSolrFilterCache value, DateTime expiryAt) => { expected = value; });

            //Act
            _target.SetExcludedSourcesSolrFilter(new ExcludedSourcesSolrFilterCache { Timestamp = new DateTime(2016, 01, 02, 13, 40, 30) });

            //Assert
            Assert.IsNotNull(expected);
        }

        /// <summary>
        /// Scenario: Test "ExpireCompanyAccessCodeCache" method
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void ExpireCompanyAccessCodeCacheTest()
        {
            //Arrange
            const int companyId = 2;
            var removedKeys = new List<string>();
            _mockDistributedCacheClient.Setup(x => x.Remove(It.IsAny<string>())).Callback((string key) => removedKeys.Add(key));
            _mockSubSiteInformation.Setup(x => x.GetAllSubSites()).Returns(new List<SubSiteInformation> { new SubSiteInformation { Code = "LI" }, new SubSiteInformation { Code = "TI" }, new SubSiteInformation { Code = "PI" } });

            //Act
            _target.ExpireCompanyAccessCodeCache(companyId);

            //Assert
            Assert.AreEqual(4, removedKeys.Count);
        }

        /// <summary>
        /// Scenario: Test "ExpireUserAccessCodeCache" method
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void ExpireUserAccessCodeCacheTest()
        {
            //Arrange
            const int userId = 11109;
            var removedKeys = new List<string>();
            _mockDistributedCacheClient.Setup(x => x.Remove(It.IsAny<string>())).Callback((string key) => removedKeys.Add(key));
            _mockSubSiteInformation.Setup(x => x.GetAllSubSites()).Returns(new List<SubSiteInformation> { new SubSiteInformation { Code = "LI" }, new SubSiteInformation { Code = "TI" }, new SubSiteInformation { Code = "PI" } });

            //Act
            _target.ExpireUserAccessCodeCache(userId);

            //Assert
            Assert.AreEqual(4, removedKeys.Count);
        }

        /// <summary>
        /// Scenario: Test "ExpireUserDeviationCache" method
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void ExpireUserDeviationCacheTest()
        {
            //Arrange
            const int userId = 11109;
            var removedKeys = new List<string>();
            _mockDistributedCacheClient.Setup(x => x.Remove(It.IsAny<string>())).Callback((string key) => removedKeys.Add(key));
            
            //Act
            _target.ExpireUserDeviationCache(userId);

            //Assert
            Assert.AreEqual(1, removedKeys.Count);
        }

        /// <summary>
        /// Scenario: Test "ExpireAllAccessCodeCaches" method
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void ExpireAllAccessCodeCachesTest()
        {
            //Arrange
            DateTime? time = null;
            _mockDistributedCacheClient.Setup(x => x.Store(It.IsAny<string>(), It.IsAny<DateTime?>())).Callback((string key, DateTime? value) => { time = value; });

            //Act
            _target.ExpireAllAccessCodeCaches();

            //Assert
            Assert.IsNotNull(time);
        }

        /// <summary>
        /// Scenario: Test "ExpireCompanyFreeAccessCodeCache" method
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void ExpireCompanyFreeAccessCodeCacheTest()
        {
            //Arrange
            const int companyId = 2;
            var removedKeys = new List<string>();
            _mockDistributedCacheClient.Setup(x => x.Remove(It.IsAny<string>())).Callback((string key) => removedKeys.Add(key));

            //Act
            _target.ExpireCompanyFreeAccessCodeCache(companyId);

            //Assert
            Assert.AreEqual(1, removedKeys.Count);
        }

        /// <summary>
        /// Scenario: Test "ExpireAllFreeAccessCodeCaches" method
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void ExpireAllFreeAccessCodeCachesTest()
        {
            //Arrange
            DateTime? time = null;
            _mockDistributedCacheClient.Setup(x => x.Store(It.IsAny<string>(), It.IsAny<DateTime?>())).Callback((string key, DateTime? value) => { time = value; });

            //Act
            _target.ExpireAllFreeAccessCodeCaches();

            //Assert
            Assert.IsNotNull(time);
        }

        /// <summary>
        /// Scenario: Test "ExpireAccessCodePublicSourceMappingCache" method
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void ExpireAccessCodePublicSourceMappingCacheTest()
        {
            //Arrange
            const int companyId = 2;
            var removedKeys = new List<string>();
            _mockDistributedCacheClient.Setup(x => x.Remove(It.IsAny<string>())).Callback((string key) => removedKeys.Add(key));
            _mockSubSiteInformation.Setup(x => x.GetAllSubSites()).Returns(new List<SubSiteInformation> { new SubSiteInformation { Code = "LI" }, new SubSiteInformation { Code = "TI" }, new SubSiteInformation { Code = "PI" } });

            //Act
            _target.ExpireAccessCodePublicSourceMappingCache(companyId);

            //Assert
            Assert.AreEqual(4, removedKeys.Count);
        }

        /// <summary>
        /// Scenario: Test "ExpireAllAccessCodePublicSourceMappingCaches" method
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void ExpireAllAccessCodePublicSourceMappingCachesTest()
        {
            //Arrange
            DateTime? time = null;
            _mockDistributedCacheClient.Setup(x => x.Store(It.IsAny<string>(), It.IsAny<DateTime?>())).Callback((string key, DateTime? value) => { time = value; });

            //Act
            _target.ExpireAllAccessCodePublicSourceMappingCaches();

            //Assert
            Assert.IsNotNull(time);
        }

        /// <summary>
        /// Scenario: Test "ExpireCompanyAccessCodeSolrFilterCache" method
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void ExpireCompanyAccessCodeSolrFilterCacheTest()
        {
            //Arrange
            const int companyId = 2;
            var removedKeys = new List<string>();
            _mockDistributedCacheClient.Setup(x => x.Remove(It.IsAny<string>())).Callback((string key) => removedKeys.Add(key));
            _mockSubSiteInformation.Setup(x => x.GetAllSubSites()).Returns(new List<SubSiteInformation> { new SubSiteInformation { Code = "LI" }, new SubSiteInformation { Code = "TI" }, new SubSiteInformation { Code = "PI" } });

            //Act
            _target.ExpireCompanyAccessCodeSolrFilterCache(companyId);

            //Assert
            Assert.AreEqual(4, removedKeys.Count);
        }

        /// <summary>
        /// Scenario: Test "ExpireUserAccessCodeSolrFilterCache" method
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void ExpireUserAccessCodeSolrFilterCacheTest()
        {
            //Arrange
            const int userId = 11109;
            var removedKeys = new List<string>();
            _mockDistributedCacheClient.Setup(x => x.Remove(It.IsAny<string>())).Callback((string key) => removedKeys.Add(key));
            _mockSubSiteInformation.Setup(x => x.GetAllSubSites()).Returns(new List<SubSiteInformation> { new SubSiteInformation { Code = "LI" }, new SubSiteInformation { Code = "TI" }, new SubSiteInformation { Code = "PI" } });

            //Act
            _target.ExpireUserAccessCodeSolrFilterCache(userId);

            //Assert
            Assert.AreEqual(4, removedKeys.Count);
        }

        /// <summary>
        /// Scenario: Test "ExpireAllAccessCodeSolrFilterCaches" method
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void ExpireAllAccessCodeSolrFilterCachesTest()
        {
            //Arrange
            DateTime? time = null;
            _mockDistributedCacheClient.Setup(x => x.Store(It.IsAny<string>(), It.IsAny<DateTime?>())).Callback((string key, DateTime? value) => { time = value; });

            //Act
            _target.ExpireAllAccessCodeSolrFilterCaches();

            //Assert
            Assert.IsNotNull(time);
        }

        /// <summary>
        /// Scenario: Test "ExpireAllAccessCodeCache" method
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void ExpireAllAccessCodeCacheTest()
        {
            //Arrange
            var removedKeys = new List<string>();
            _mockCustomCacheClient.Setup(x => x.SetExpired(It.IsAny<string>())).Callback((string key) => removedKeys.Add(key));
            
            //Act
            _target.ExpireAllAccessCodeCache();

            //Assert
            Assert.AreEqual(1, removedKeys.Count);
        }

        /// <summary>
        /// Scenario: Test "ExpireCompanyExcludedAccessCodeCache" method
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void ExpireCompanyExcludedAccessCodeCacheTest()
        {
            //Arrange
            const int companyId = 2;
            var removedKeys = new List<string>();
            _mockDistributedCacheClient.Setup(x => x.Remove(It.IsAny<string>())).Callback((string key) => removedKeys.Add(key));
            _mockSubSiteInformation.Setup(x => x.GetAllSubSites()).Returns(new List<SubSiteInformation> { new SubSiteInformation { Code = "LI" }, new SubSiteInformation { Code = "TI" }, new SubSiteInformation { Code = "PI" } });

            //Act
            _target.ExpireCompanyExcludedAccessCodeCache(companyId);

            //Assert
            Assert.AreEqual(4, removedKeys.Count);
        }

        /// <summary>
        /// Scenario: Test "ExpireAllExcludedAccessCodeCaches" method
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void ExpireAllExcludedAccessCodeCachesTest()
        {
            //Arrange
            DateTime? time = null;
            _mockDistributedCacheClient.Setup(x => x.Store(It.IsAny<string>(), It.IsAny<DateTime?>())).Callback((string key, DateTime? value) => { time = value; });

            //Act
            _target.ExpireAllExcludedAccessCodeCaches();

            //Assert
            Assert.IsNotNull(time);
        }

        /// <summary>
        /// Scenario: Test "ExpireAllCaches" method
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void ExpireAllCachesTest()
        {
            //Arrange
            var expiryTimes = new List<DateTime?>();
            var removedKeys = new List<string>();
            _mockDistributedCacheClient.Setup(x => x.Store(It.IsAny<string>(), It.IsAny<DateTime?>())).Callback((string key, DateTime? value) => expiryTimes.Add(value));
            _mockCustomCacheClient.Setup(x => x.SetExpired(It.IsAny<string>())).Callback((string key) => removedKeys.Add(key));
            
            //Act
            _target.ExpireAllCaches();

            //Assert
            Assert.AreEqual(1, removedKeys.Count);
            Assert.AreEqual(5, expiryTimes.Count);
        }

        /// <summary>
        /// Scenario: Test "ExpireExcludedSourcesSolrFilterCache" method
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void ExpireExcludedSourcesSolrFilterCacheTest()
        {
            //Arrange
            var removedKeys = new List<string>();
            _mockDistributedCacheClient.Setup(x => x.Remove(It.IsAny<string>())).Callback((string key) => removedKeys.Add(key));

            //Act
            _target.ExpireExcludedSourcesSolrFilterCache();

            //Assert
            Assert.AreEqual(1, removedKeys.Count);
        }

        /// <summary>
        /// Scenario: Test "GetCompanyExcludedPublicSourceCache" method
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void GetCompanyExcludedPublicSourceCacheTest()
        {
            //Arrange
            const int companyId = 2;
            var pt = new PrivateType(typeof(AccessCodeCache));
            pt.SetStaticFieldOrProperty("_excludedPublicSourceGlobalTimestampLastCheckOn", null);
            pt.SetStaticFieldOrProperty("_excludedPublicSourceGlobalTimestamp", null);
            _mockDistributedCacheClient.Setup(x => x.GetItem<ExcludedPublicSourceCache>(It.IsAny<string>())).Returns(new ExcludedPublicSourceCache { Timestamp = new DateTime(2016, 01, 02, 13, 40, 30), ExcludedPublicSources = { "ABC_XYZ" } });
            _mockDistributedCacheClient.Setup(x => x.GetItem<DateTime?>(It.IsAny<string>())).Returns<DateTime?>(null);

            //Act
            var actual = _target.GetCompanyExcludedPublicSourceCache(companyId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.ExcludedPublicSources.Count);
        }

        /// <summary>
        /// Scenario: Test "SetCompanyExcludedPublicSourceCache" method
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void SetCompanyExcludedPublicSourceCacheTest()
        {
            //Arrange
            const int companyId = 2;
            var excludedPublicSourceCache = new ExcludedPublicSourceCache {ExcludedPublicSources = {"ABC_XYZ"}, Timestamp = new DateTime(2016, 01, 02, 13, 40, 30)};
            ExcludedPublicSourceCache expected = null;
            _mockDistributedCacheClient.Setup(x => x.Store(It.IsAny<string>(), It.IsAny<ExcludedPublicSourceCache>(), It.IsAny<DateTime>())).Callback((string key, ExcludedPublicSourceCache value, DateTime expiryAt) => { expected = value; });

            //Act
            _target.SetCompanyExcludedPublicSourceCache(companyId, excludedPublicSourceCache);

            //Assert
            Assert.IsNotNull(expected);
            Assert.AreEqual(1, expected.ExcludedPublicSources.Count);
        }

        /// <summary>
        /// Scenario: Test "ExpireAllExcludedPublicSourceCaches" method
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void ExpireAllExcludedPublicSourceCachesTest()
        {
            //Arrange
            DateTime? time = null;
            _mockDistributedCacheClient.Setup(x => x.Store(It.IsAny<string>(), It.IsAny<DateTime?>())).Callback((string key, DateTime? value) => { time = value; });

            //Act
            _target.ExpireAllExcludedPublicSourceCaches();

            //Assert
            Assert.IsNotNull(time);
        }

        /// <summary>
        /// Scenario: Test "ExpireCompanyExcludedPublicSourceCache" method
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void ExpireCompanyExcludedPublicSourceCacheTest()
        {
            //Arrange
            const int companyId = 2;
            var removedKeys = new List<string>();
            _mockDistributedCacheClient.Setup(x => x.Remove(It.IsAny<string>())).Callback((string key) => removedKeys.Add(key));

            //Act
            _target.ExpireCompanyExcludedPublicSourceCache(companyId);

            //Assert
            Assert.AreEqual(1, removedKeys.Count);
        }

        #endregion
    }
}
