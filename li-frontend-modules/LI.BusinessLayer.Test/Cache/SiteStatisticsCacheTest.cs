using LI.BusinessLayer.Cache;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Caching.CustomCache;
using LI.Core.Common.Constants;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Content;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;

namespace LI.BusinessLayer.Test.Cache
{
    /// <summary>
    /// Site statistics cache test class
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class SiteStatisticsCacheTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private ISiteStatisticsCache _target;

        /// <summary>
        /// The mock custom cache client
        /// </summary>
        private Mock<ICustomCacheClient> _mockCustomCacheClient;

        /// <summary>
        /// The mock site statistics repository
        /// </summary>
        private Mock<ISiteStatisticsRepository> _mockSiteStatisticsRepository;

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
            _mockSiteStatisticsRepository = new Mock<ISiteStatisticsRepository>();
            _target = new SiteStatisticsCache(SubSiteCode.DefaultSubSiteCode, _mockCustomCacheClient.Object, _mockSiteStatisticsRepository.Object)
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
        /// Scenario: Test "GetSiteStatisticsByName" method
        /// Expectation: Result should be same as expected result. 
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.Data.Entity.SiteStatistic.set_Text(System.String)")]
        [TestMethod]
        public void GetSiteStatisticsByNameTest()
        {
            //Arrange
            const string name = "name1";
            _mockCustomCacheClient.Setup(x => x.GetItem<ICollection<SiteStatisticDTO>>(It.IsAny<string>())).Returns((ICollection<SiteStatisticDTO>)null);
            _mockSiteStatisticsRepository.Setup(x => x.GetSiteStatistics()).Returns(new List<SiteStatisticDTO>
            {
                new SiteStatisticDTO
                {
                    ID = 1,
                    Name = "name1",
                    Text = "value1"
                }
            });
            const string expected = "value1";

            //Act
            var actual = _target.GetSiteStatisticsByName(name);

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