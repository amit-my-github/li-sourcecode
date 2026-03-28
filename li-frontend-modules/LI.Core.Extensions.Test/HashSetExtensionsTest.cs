using LI.Core.Extensions.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;

namespace LI.Core.Extensions.Test
{
    /// <summary>
    /// Hash set extensions test class
    /// </summary>
    [TestClass]
    public class HashSetExtensionsTest : TestBase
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
        /// Use TestInitialize to run code before running each test
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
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
        /// Scenario: Check hashset has items
        /// Expectation: Result should be true
        ///</summary>
        [TestMethod]
        public void HasItemTest()
        {
            //Arrange 
            var items = new HashSet<string>{ "This", "is", "the", "test" };

            //Act
            var actual = items.HasItem();

            //Assert
            Assert.AreEqual(true, actual);
        }

        /// <summary>
        /// Scenario: Check hashset has for null 
        /// Expectation: Result should be false
        ///</summary>
        [TestMethod]
        public void HasItemNullTest()
        {
            //Arrange 
            HashSet<string> items = null;

            //Act
            // ReSharper disable ExpressionIsAlwaysNull
            var actual = items.HasItem();
            // ReSharper restore ExpressionIsAlwaysNull

            //Assert
            Assert.AreEqual(false, actual);
        }

        /// <summary>
        /// Scenario: Check hashset has for zero elements
        /// Expectation: Result should be false
        ///</summary>
        [TestMethod]
        public void HasItemZeroElementsTest()
        {
            //Arrange 
            var items = new HashSet<string>();

            //Act
            var actual = items.HasItem();

            //Assert
            Assert.AreEqual(false, actual);
        }

        #endregion
    }
}
