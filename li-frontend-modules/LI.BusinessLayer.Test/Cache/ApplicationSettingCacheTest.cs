using LI.BusinessLayer.Cache;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Caching.CustomCache;
using LI.Core.Common.Constants;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Settings;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;

namespace LI.BusinessLayer.Test.Cache
{
    /// <summary>
    /// Application setting cache test class
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class ApplicationSettingCacheTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IApplicationSettingCache _target;

        /// <summary>
        /// The mock custom cache client
        /// </summary>
        private Mock<ICustomCacheClient> _mockCustomCacheClient;

        /// <summary>
        /// The mock application settings repository
        /// </summary>
        private Mock<IApplicationSettingsRepository> _mockApplicationSettingsRepository;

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
            _mockApplicationSettingsRepository = new Mock<IApplicationSettingsRepository>();
            _target = new ApplicationSettingCache(SubSiteCode.DefaultSubSiteCode, _mockCustomCacheClient.Object, _mockApplicationSettingsRepository.Object)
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
        /// Scenario: Test "GetApplicationSetting" method
        /// Expectation: Result should be same as expected result. 
        ///</summary>
        [TestMethod]
        public void GetApplicationSettingTest()
        {
            //Arrange
            const string key = "key1";
            _mockCustomCacheClient.Setup(x => x.GetItem<ICollection<ApplicationSettingDTO>>(It.IsAny<string>())).Returns((ICollection<ApplicationSettingDTO>)null);
            _mockApplicationSettingsRepository.Setup(x => x.GetApplicationSettings()).Returns(new List<ApplicationSettingDTO>
            {
                new ApplicationSettingDTO
                {
                    ID = 1,
                    Keyword = "key1",
                    Value = "value1"
                }
            });
            const string expected = "value1";

            //Act
            var actual = _target.GetApplicationSetting(key);

            //Assert
            Assert.AreEqual(expected, actual);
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