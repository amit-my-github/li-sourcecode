using LI.Core.Extensions.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;

namespace LI.Core.Extensions.Test
{
    /// <summary>
    /// Dictionary extensions test class
    /// </summary>
    [TestClass]
    public class DictionaryExtensionsTest : TestBase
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
        /// Scenario: Test ContainsKeyWithoutCase method with null
        /// Expectation: Result should be false
        ///</summary>
        [TestMethod]
        public void ContainsKeyWithoutCaseWithNullTest()
        {
            //Arrange
            var value = GetNullDictionary();
            const string key = "grape";
            const bool expected = false;

            //Act
            var actual = value.ContainsKeyWithoutCase(key);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test ContainsKeyWithoutCase method
        /// Expectation: Result should be true
        ///</summary>
        [TestMethod]
        public void ContainsKeyWithoutCaseTest()
        {
            //Arrange
            var value = GetDictionary();
            const string key = "grape";
            const bool expected = true;

            //Act
            var actual = value.ContainsKeyWithoutCase(key);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test ContainsKeyWithoutCase method when key not exist
        /// Expectation: Result should be false
        ///</summary>
        [TestMethod]
        public void ContainsKeyWithoutCaseKeyNotExistTest()
        {
            //Arrange
            var value = GetDictionary();
            const string key = "banana";
            const bool expected = false;

            //Act
            var actual = value.ContainsKeyWithoutCase(key);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test HasItem method
        /// Expectation: Result should be true
        ///</summary>
        [TestMethod]
        public void HasItemTest()
        {
            //Arrange
            var value = GetDictionary();
            const bool expected = true;

            //Act
            var actual = value.HasItem();

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test HasItem method with null
        /// Expectation: Result should be false
        ///</summary>
        [TestMethod]
        public void HasItemWithNullTest()
        {
            //Arrange
            var value = GetNullDictionary();
            const bool expected = false;

            //Act
            var actual = value.HasItem();

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test AddRange method
        /// Expectation: count should be 7
        ///</summary>
        [TestMethod]
        public void AddRangeTest()
        {
            //Arrange
            var value = GetDictionary();
            const int expected = 7;
            var data = new Dictionary<string, int> { { "Apple1", 1 }, { "Grape1", 1 } };

            //Act
            value.AddRange(data);

            //Assert
            Assert.AreEqual(expected, value.Count);
        }

        /// <summary>
        /// Scenario: Test AddRange method
        /// Expectation: count should be 5
        ///</summary>
        [TestMethod]
        public void AddRangeWithNullTest()
        {
            //Arrange
            var value = GetDictionary();
            const int expected = 5;

            //Act
            value.AddRange(null);

            //Assert
            Assert.AreEqual(expected, value.Count);
        }

        /// <summary>
        /// Scenario: Test AddRange method
        /// Expectation: count should be 5
        ///</summary>
        [TestMethod]
        public void AddRangeWithNullValueTest()
        {
            //Arrange
            var value = GetNullDictionary();

            //Act
            value.AddRange(null);

            //Assert
            Assert.AreEqual(null, value);
        }

        #endregion

        #region TestData

        /// <summary>
        /// Gets the dictionary.
        /// </summary>
        /// <returns>
        /// Returns dictionary with data
        /// </returns>
        private static Dictionary<string, int> GetDictionary()
        {
            var data = new Dictionary<string, int> { { "Apple", 1 }, { "Grape", 1 }, { "MuskMelon", 2 }, { "WaterMelon", 3 }, { "Mango", 4 } };
            return data;
        }

        /// <summary>
        /// Gets the null dictionary.
        /// </summary>
        /// <returns>
        /// Returns null
        /// </returns>
        private static Dictionary<string, int> GetNullDictionary()
        {
            return null;
        }

        #endregion
    }
}
