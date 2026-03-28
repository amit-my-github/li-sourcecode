using LI.BusinessLayer.Cache;
using LI.BusinessLayer.Content;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;

namespace LI.BusinessLayer.Test.Content
{
    /// <summary>
    /// Site Statistics Test class.
    /// </summary>
    [TestClass]
    public class SiteStatisticsTests : TestBase
    {
        #region Member variables

        /// <summary>
        /// The mock site statistics cache
        /// </summary>
        private Mock<ISiteStatisticsCache> _mockSiteStatisticsCache;

        /// <summary>
        /// The target
        /// </summary>
        private ISiteStatistics _target;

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
        /// Use TestInitialize to run code before running each test
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _mockSiteStatisticsCache = new Mock<ISiteStatisticsCache>();
            _target = new SiteStatistics(SubSiteCode.LegalIntelligence, _mockSiteStatisticsCache.Object)
            {
                UiCultureCode = CultureCode.DutchNetherlands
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
        /// Scenario: Test GetSiteStatByName with empty parameter value.
        /// Expectation: Returns empty as value.
        /// </summary>
        [TestMethod]
        public void GetSiteStatByNameEmptyNameTest()
        {
            //Arrange
            var name = string.Empty;

            //Act
            var actual = _target.GetSiteStatByName(name);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(string.Empty, actual);
        }

        /// <summary>
        /// Scenario: Test GetSiteStatByName with null parameter value.
        /// Expectation: Returns empty as value.
        /// </summary>
        [TestMethod]
        public void GetSiteStatByNameNullNameTest()
        {
            //Act
            var actual = _target.GetSiteStatByName(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(string.Empty, actual);
        }

        /// <summary>
        /// Scenario: Test GetSiteStatByName with name parameter.
        /// Expectation: Returns the name site statistics.
        /// </summary>
        [TestMethod]
        public void GetSiteStatByNameTest()
        {
            //Arrange
            var name = "SiteStatistics";
            _mockSiteStatisticsCache.Setup(x => x.GetSiteStatisticsByName(It.IsAny<string>())).Returns(name);

            //Act
            var actual = _target.GetSiteStatByName(name);

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(name, actual);
        }

        #endregion
    }
}