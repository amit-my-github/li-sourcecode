using LI.Core.Extensions.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;

namespace LI.Core.Extensions.Test
{
    /// <summary>
    /// Collection extensions test class
    /// </summary>
    [TestClass]
    public class CollectionExtensionsTest : TestBase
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
        /// Scenario: Test ToSeparateString method with null
        /// Expectation: Result should be empty string
        ///</summary>
        [TestMethod]
        public void ToSeparateStringWithNullListOfStringTest()
        {
            //Arrange
            var value = GetNullList<string>();
            const string separator = ",";
            var expected = string.Empty;

            //Act
            var actual = value.ToSeparateString(separator);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test ToSeparateString method with null
        /// Expectation: Result should be empty string
        ///</summary>
        [TestMethod]
        public void ToSeparateStringWithNullListOfIntegerTest()
        {
            //Arrange
            var value = GetNullList<int>();
            const string separator = ",";
            var expected = string.Empty;

            //Act
            var actual = value.ToSeparateString(separator);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test ToSeparateString method
        /// Expectation: Result should be separated string
        ///</summary>
        [TestMethod]
        public void ToSeparateStringTest()
        {
            //Arrange
            ICollection<string> value = new Collection<string> { null, "def", "ghi" };
            const string separater = "|";
            const string expected = "def|ghi";

            //Act
            var actual = value.ToSeparateString(separater);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test ToSeparateString method
        /// Expectation: Result should be separated string
        ///</summary>
        [TestMethod]
        public void ToSeparateStringWithListOfLongTest()
        {
            //Arrange
            ICollection<long> value = new Collection<long> { 1, 2 };
            const string separator = ",";
            const string expected = "1,2";

            //Act
            var actual = value.ToSeparateString(separator);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test HasItem method with null
        /// Expectation: Result should be false
        ///</summary>
        [TestMethod]
        public void HasItemNullTest()
        {
            //Arrange
            var value = GetNullList<string>();
            const bool expected = false;

            //Act
            var actual = value.HasItem();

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
            ICollection<string> value = new Collection<string> { "aA", "bB" };
            const bool expected = true;

            //Act
            var actual = value.HasItem();

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test AddRange method
        /// Expectation: Result should be 4
        ///</summary>
        [TestMethod]
        public void AddRangeTest()
        {
            //Arrange
            ICollection<string> value = new Collection<string> { "aA", "bB" };
            ICollection<string> fromValues = new Collection<string> { "aA", "bB" };
            
            //Act
            value.AddRange(fromValues);

            //Assert
            Assert.AreEqual(4, value.Count);
        }

        /// <summary>
        /// Scenario: Test AddRange method with null
        /// Expectation: Result should be 4
        ///</summary>
        [TestMethod]
        public void AddRangeNullTestTest()
        {
            //Arrange
            ICollection<string> value = new Collection<string> { "aA", "bB" };
            
            //Act
            value.AddRange(null);

            //Assert
            Assert.AreEqual(2, value.Count);
        }

        /// <summary>
        /// Scenario: Test AddRange method with null value
        /// Expectation: Result should be null
        ///</summary>
        [TestMethod]
        public void AddRangeNullValueTestTest()
        {
            //Arrange
            var value = GetNullCollection();

            //Act
            value.AddRange(null);

            //Assert
            Assert.AreEqual(null, value);
        }

        /// <summary>
        /// Scenario: Test ContainsWithoutCase method with null list
        /// Expectation: Result should be false
        ///</summary>
        [TestMethod]
        public void ContainsWithoutCaseNullListTest()
        {
            //Arrange
            var value = GetNullList<string>();
            var checkValue = string.Empty;
            const bool expected = false;

            //Act
            var actual = value.ContainsWithoutCase(checkValue);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test ContainsWithoutCase method
        /// Expectation: Result should be true
        ///</summary>
        [TestMethod]
        public void ContainsWithoutCaseTest()
        {
            //Arrange
            ICollection<string> value = new List<string> { "aA", "bB" };
            const string checkValue = "aa";
            const bool expected = true;

            //Act
            var actual = value.ContainsWithoutCase(checkValue);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test ContainsWithoutCase method when item not exist
        /// Expectation: Result should be false
        ///</summary>
        [TestMethod]
        public void ContainsWithoutCaseWhenItemNotExistTest()
        {
            //Arrange
            ICollection<string> value = new List<string> { "aA", "bB" };
            const string checkValue = "xa";
            const bool expected = false;

            //Act
            var actual = value.ContainsWithoutCase(checkValue);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test Insert method with null
        /// Expectation: Result should be null
        ///</summary>
        [TestMethod]
        public void InsertNullTestTest()
        {
            //Arrange
            ICollection<string> value = GetNullList<string>();

            //Act
            value.Insert(0, "c");

            //Assert
            Assert.IsNull(value);
        }

        /// <summary>
        /// Scenario: Test Insert method
        /// Expectation: Result should be 3
        ///</summary>
        [TestMethod]
        public void InsertTestTest()
        {
            //Arrange
            ICollection<string> value = new List<string> { "aA", "bB" };

            //Act
            value.Insert(0, "Cc");

            //Assert
            Assert.AreEqual(3, value.Count);
            Assert.AreEqual("Cc", value.ElementAt(0));
        }


        #endregion

        #region Test Data
        /// <summary>
        /// Gets the null list.
        /// </summary>
        /// <typeparam name="T">Type</typeparam>
        /// <returns>
        /// Returns list
        /// </returns>
        private static ICollection<T> GetNullList<T>()
        {
            return null;
        }

        /// <summary>
        /// Gets the null collection.
        /// </summary>
        /// <returns>
        /// Returns Collection
        /// </returns>
        private static Collection<string> GetNullCollection()
        {
            return null;
        }

        #endregion
    }
}
