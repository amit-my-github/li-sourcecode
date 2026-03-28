using LI.BusinessLayer.Document;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;

namespace LI.BusinessLayer.Test.Document
{
    /// <summary>
    /// Fallback cache test class
    /// </summary>
    [TestClass]
    public class FallbackCacheTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IFallbackCache _target;

        #endregion

        #region Properties

        /// <summary>
        ///Gets or sets the test context which provides
        ///information about and functionality for the current test run.
        ///</summary>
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
            _target = new FallbackCache(MockCustomCacheClient.Object)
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
        /// Scenario: Test method for "GetData".
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void GetDataTest()
        {
            //Arrange
            MockCustomCacheClient.Setup(x => x.GetItem<ICollection<FallbackCacheItem>>(CustomCacheKeys.FallbackCache)).Returns(new List<FallbackCacheItem> {new FallbackCacheItem {Publisher = "Kluwer", Source = "NJ"}});
            
            //Act
            var actual = _target.GetData();

            //Assert
            Assert.AreEqual(1, actual.Count);
        }

        /// <summary>
        /// Scenario: Test method for "Expire".
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void ExpireTest()
        {
            //Arrange
            MockCustomCacheClient.Setup(x => x.SetExpired(CustomCacheKeys.FallbackCache)).Verifiable();
            
            //Act
            _target.Expire();

            //Assert
            MockCustomCacheClient.Verify();
        }

        /// <summary>
        /// Scenario: Test method for "PutData".
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void PutDataTest()
        {
            //Arrange
            var data = new List<FallbackCacheItem> {new FallbackCacheItem {Publisher = "Kluwer", Source = "NJ"}};
            MockCustomCacheClient.Setup(x => x.Put(CustomCacheKeys.FallbackCache, It.IsAny<ICollection<FallbackCacheItem>>(), It.IsAny<DateTime>())).Returns(true).Verifiable();
            
            //Act
            _target.PutData(data);

            //Assert
            MockCustomCacheClient.Verify();
        }

        #endregion
    }
}
