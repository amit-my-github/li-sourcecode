using LI.Core.Extensions.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;

namespace LI.Core.Extensions.Test
{
    /// <summary>
    /// List extensions test class
    /// </summary>
    [TestClass]
    public class ListExtensionsTest : TestBase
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
            var value = new List<string> { null, "def", "ghi" };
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
            var value = new List<long> { 1, 2 };
            const string separator = ",";
            const string expected = "1,2";

            //Act
            var actual = value.ToSeparateString(separator);

            //Assert
            Assert.AreEqual(expected, actual);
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
            var value = new List<string> { "aA", "bB" };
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
            var value = new List<string> { "aA", "bB" };
            const string checkValue = "xa";
            const bool expected = false;

            //Act
            var actual = value.ContainsWithoutCase(checkValue);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test ContainsAnyWithoutCase method with null list
        /// Expectation: Result should be false
        ///</summary>
        [TestMethod]
        public void ContainsAnyWithoutCaseNullListTest()
        {
            //Arrange
            var value = GetNullList<string>();
            var checkValue = new List<string> { "aA", "bB" };
            const bool expected = false;

            //Act
            var actual = value.ContainsAnyWithoutCase(checkValue);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test ContainsAnyWithoutCase method with null lookup list
        /// Expectation: Result should be false
        ///</summary>
        [TestMethod]
        public void ContainsAnyWithoutCaseNullLookupListTest()
        {
            //Arrange
            var value = new List<string> { "aA", "bB" };
            var checkValue = GetNullList<string>();
            const bool expected = false;

            //Act
            var actual = value.ContainsAnyWithoutCase(checkValue);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test ContainsAnyWithoutCase method
        /// Expectation: Result should be true
        ///</summary>
        [TestMethod]
        public void ContainsAnyWithoutCaseTest()
        {
            //Arrange
            var value = new List<string> { "aA", "bB" };
            var checkValue = new List<string> { "", "AA", "xB" };
            const bool expected = true;

            //Act
            var actual = value.ContainsAnyWithoutCase(checkValue);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test ContainsAnyWithoutCase method when no match
        /// Expectation: Result should be false
        ///</summary>
        [TestMethod]
        public void ContainsAnyWithoutCaseWhenNoMatchTest()
        {
            //Arrange
            var value = new List<string> { "aA", "bB" };
            var checkValue = new List<string> { "", "jA", "xB" };
            const bool expected = false;

            //Act
            var actual = value.ContainsAnyWithoutCase(checkValue);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test ContainsAny method with null list
        /// Expectation: Result should be false
        ///</summary>
        [TestMethod]
        public void ContainsAnyNullListTest()
        {
            //Arrange
            var value = GetNullList<string>();
            var checkValue = new List<string> { "aA", "bB" };
            const bool expected = false;

            //Act
            var actual = value.ContainsAny(checkValue);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test ContainsAny method with null lookup list
        /// Expectation: Result should be false
        ///</summary>
        [TestMethod]
        public void ContainsAnyNullLookupListTest()
        {
            //Arrange
            var value = new List<string> { "aA", "bB" };
            var checkValue = GetNullList<string>();
            const bool expected = false;

            //Act
            var actual = value.ContainsAny(checkValue);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test ContainsAny method
        /// Expectation: Result should be true
        ///</summary>
        [TestMethod]
        public void ContainsAnyTest()
        {
            //Arrange
            var value = new List<string> { "aA", "bB" };
            var checkValue = new List<string> { "", "aA", "xB" };
            const bool expected = true;

            //Act
            var actual = value.ContainsAny(checkValue);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test ContainsAnyWithoutCase method when no match
        /// Expectation: Result should be false
        ///</summary>
        [TestMethod]
        public void ContainsAnyWhenNoMatchTest()
        {
            //Arrange
            var value = new List<string> { "aA", "bB" };
            var checkValue = new List<string> { "", "AA", "xB" };
            const bool expected = false;

            //Act
            var actual = value.ContainsAny(checkValue);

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
            var value = new List<string> { "aA", "bB" };
            const bool expected = true;

            //Act
            var actual = value.HasItem();

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test Merge method with integer type
        /// Expectation: Result should be merged list
        ///</summary>
        [TestMethod]
        public void MergeWithIntegerTypeTest()
        {
            //Arrange
            var value = new List<int> { 1, 2 };
            var items = new List<int> { 3, 4 };

            //Act
            var actual = value.Merge(items);

            //Assert
            Assert.AreEqual(4, actual.Count);
        }

        /// <summary>
        /// Scenario: Test Merge method with long type
        /// Expectation: Result should be merged list
        ///</summary>
        [TestMethod]
        public void MergeWithLongTypeTest()
        {
            //Arrange
            var value = new List<long> { 36854775807, 26854775802 };
            var items = new List<long> { 26854775802, 76954775807 };
            
            //Act
            var actual = value.Merge(items);

            //Assert
            Assert.AreEqual(3, actual.Count);
        }

        /// <summary>
        /// Scenario: Test Merge method with string type
        /// Expectation: Result should be merged list
        ///</summary>
        [TestMethod]
        public void MergeWithStringTypeTest()
        {
            //Arrange
            var value = GetNullList<string>();
            var items = new List<string> { "User 3", "User 4" };

            //Act
            var actual = value.Merge(items);

            //Assert
            Assert.AreEqual(2, actual.Count);
        }

        /// <summary>
        /// Scenario: Test to get single quoted string sql parameters test
        /// Expectation: Result should be match with expectation
        ///</summary>
        [TestMethod]
        public void ToSingleQuotedSqlParametersTest()
        {
            //Arrange
            var items = new List<string>{"123","456","678"};

            //Act
            var actual = items.ToSingleQuotedSqlParameters();

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("'123','456','678'", actual);
        }

        /// <summary>
        /// Gets the null list.
        /// </summary>
        /// <typeparam name="T">Type</typeparam>
        /// <returns>
        /// Returns list
        /// </returns>
        private static IList<T> GetNullList<T>()
        {
            return null;
        }

        #endregion
    }
}
