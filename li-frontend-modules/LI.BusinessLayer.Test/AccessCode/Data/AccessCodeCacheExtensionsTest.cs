using LI.BusinessLayer.AccessCode.Data;
using LI.BusinessLayer.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;

namespace LI.BusinessLayer.Test.AccessCode.Data
{
    /// <summary>
    /// Access code cache extensions test class
    /// </summary>
    [TestClass]
    public class AccessCodeCacheExtensionsTest : TestBase
    {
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
        /// Scenario: Test "All" method with null
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void AllWithNullValueTest()
        {
            //Arrange
            var value = GetNull();

            //Act
            var actual = value.All();

            //Assert
            Assert.AreEqual(0, actual.Count);
        }

        /// <summary>
        /// Scenario: Test "All" method when no access code
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void AllWithNoAccessCodeTest()
        {
            //Arrange
            var value = new AccessCache();

            //Act
            var actual = value.All();

            //Assert
            Assert.AreEqual(0, actual.Count);
        }

        /// <summary>
        /// Scenario: Test "All" method when InternalKnowhowAccessCodes is null
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void AllWhenInternalKnowhowAccessCodesIsNullTest()
        {
            //Arrange
            var value = new AccessCache
                {
                    AccessCodes = new List<string> { "KLU_NJ_NW" }
                };

            //Act
            var actual = value.All();

            //Assert
            Assert.AreEqual(1, actual.Count);
        }

        /// <summary>
        /// Scenario: Test "All" method
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void AllTest()
        {
            //Arrange
            var value = new AccessCache
            {
                AccessCodes = new List<string> { "KLU_NJ_NW" },
                InternalKnowhowAccessCodes = new List<string> { "Internal_1" },
                UserLevelAccessCodes = new List<string> { "KLU_NJ_NW", "KLU_NJF_NW" }
            };

            //Act
            var actual = value.All();

            //Assert
            Assert.AreEqual(3, actual.Count);
        }

        /// <summary>
        /// Gets the null access cache.
        /// </summary>
        /// <returns>
        /// Returns null access cache
        /// </returns>
        private static AccessCache GetNull()
        {
            return null;
        }

        #endregion
    }
}
