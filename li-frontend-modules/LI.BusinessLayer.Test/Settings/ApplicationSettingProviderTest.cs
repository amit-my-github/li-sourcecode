using LI.BusinessLayer.Cache;
using LI.BusinessLayer.Settings;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;

namespace LI.BusinessLayer.Test.Settings
{
    /// <summary>
    /// Application setting provider test class
    /// </summary>
    [TestClass]
    public class ApplicationSettingProviderTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IApplicationSettingProvider _target;

        /// <summary>
        /// The mock application setting cache
        /// </summary>
        private Mock<IApplicationSettingCache> _mockApplicationSettingCache;

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the test context which provides information about and functionality for the current test run.
        /// </summary>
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
            _mockApplicationSettingCache = new Mock<IApplicationSettingCache>();
            _target = new ApplicationSettingProvider("LI", _mockApplicationSettingCache.Object)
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
        /// Scenario: Get Application Setting value by passing key name
        /// Expectation: Returns application setting value after passing the key
        /// </summary>
        [TestMethod]
        public void GetApplicationSettingTest()
        {
            //Arrange 
            const string key = "UnknownSourcePublisherNameForReport";
            const string value = "Diversen";
            _mockApplicationSettingCache.Setup(x => x.GetApplicationSetting(It.IsAny<string>())).Returns(value);
            const string expectedResult = value;

            //Act
            var actual = _target.GetApplicationSetting(key);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedResult, actual);
        }

        #endregion
    }
}
