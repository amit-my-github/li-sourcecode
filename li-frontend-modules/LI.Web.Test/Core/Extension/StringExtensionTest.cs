using LI.Web.Core.Extension;
using LI.Web.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace LI.Web.Test.Core.Extension
{
    /// <summary>
    /// Test class for string extension
    /// </summary>
    [TestClass]
    public class StringExtensionTest : TestBase
    {
        #region Properties

        /// <summary>
        ///Gets or sets the test context which provides
        ///information about and functionality for the current test run.
        ///</summary>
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
        /// Scenario: Check two string values is equal without case.
        /// Expectation: Return true for equal string.
        /// </summary>
        [TestMethod]
        public void IsEqualWithoutCaseTest()
        {
            //Arrange
            const string value = "SUCCESS";

            //Act
            var actual = value.IsEqualWithoutCase("Success");

            //Assert
            Assert.IsTrue(actual,"Values are not equal");
        }

        /// <summary>
        /// Scenario: Check two string values is equal ignore case with unmatched values.
        /// Expectation: Return false for unmatched string values.
        /// </summary>
        [TestMethod]
        public void IsEqualWithoutCaseUnmatchedValueTest()
        {
            //Arrange
            const string value = "INVALID";

            //Act
            var actual = value.IsEqualWithoutCase("Success");

            //Assert
            Assert.IsFalse(actual, "Values are equal");
        }

        /// <summary>
        /// Scenario: Check two string values is equal ignore case with unmatched values.
        /// Expectation: Return false for unmatched string values.
        /// </summary>
        [TestMethod]
        public void IsEqualWithoutCaseNullValueTest()
        {
            //Arrange
            const string value = "SUCCESS";

            //Act
            var actual = value.IsEqualWithoutCase(null);

            //Assert
            Assert.IsFalse(actual, "Null value not match");
        }

        /// <summary>
        /// Scenario: Get index of specific string.
        /// Expectation: Result should not be null. Index of specific string.
        /// </summary>
        [TestMethod]
        public void GetIndexWithoutCaseTest()
        {
            //Arrange
            const int expectedValue = 24;
            const string value = "https://localhost/LiWeb/?logoff=Y";

            //Act
            var actual = value.GetIndexWithoutCase("?");

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(expectedValue,actual,"Index is not as expected");
        }

        /// <summary>
        /// Scenario: Get index of specific empty string.
        /// Expectation: Result should not be null. Index should be 0.
        /// </summary>
        [TestMethod]
        public void GetIndexWithoutCaseForEmptyStringTest()
        {
            //Arrange
            const int expectedValue = 0;
            const string value = "https://localhost/LiWeb/?logoff=Y ";

            //Act
            var actual = value.GetIndexWithoutCase(string.Empty);

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(expectedValue, actual, "Index should be 0");
        }

        /// <summary>
        /// Scenario: Get formatted display text truncate middle.
        /// Expectation: Result should not be null. Value must be truncate from middle when value length exceeds.
        /// </summary>
        [TestMethod]
        public void GetDisplayTextTruncateMiddleTest()
        {
            //Arrange
            const string expectedValue = "This  [...] nsion";
            const string value = "This is test class for string extension";

            //Act
            var actual = value.GetDisplayText(10,true,4);

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(expectedValue, actual, "String value is not formatted as expected");
        }

        /// <summary>
        /// Scenario: Get formatted display text truncate last.
        /// Expectation: Result should not be null. Value must be truncate from last when value length exceeds.
        /// </summary>
        [TestMethod]
        public void GetDisplayTextTruncateLastTest()
        {
            //Arrange
            const string expectedValue = "This is te[...]";
            const string value = "This is test class for string extension";

            //Act
            var actual = value.GetDisplayText(10, false, 4);

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(expectedValue, actual, "String value is not formatted as expected");
        }

        /// <summary>
        /// Scenario: Get display text when maxlength not exceeds.
        /// Expectation: Result should not be null. Value must be same.
        /// </summary>
        [TestMethod]
        public void GetDisplayTextTest()
        {
            //Arrange
            const string expectedValue = "Test";
            const string value = "Test";

            //Act
            var actual = value.GetDisplayText(4, false, 4);

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(expectedValue, actual, "String value is not formatted as expected");
        }

        /// <summary>
        /// Scenario: Get display text for empty string.
        /// Expectation: Return empty string.
        /// </summary>
        [TestMethod]
        public void GetDisplayTextForEmptyStringTest()
        {
            //Arrange
            string expectedValue = string.Empty;
            string value = string.Empty;

            //Act
            var actual = value.GetDisplayText(4, false, 4);

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(expectedValue, actual, "String value are not empty");
        }

        /// <summary>
        /// Scenario: Escape single quotation from string in javascript.
        /// Expectation: Single quotation should be escape from string.
        /// </summary>
        [TestMethod]
        public void JavaScriptEscapeSingleQuoteTest()
        {
            //Arrange
            const string expectedValue = @"\\\'recht\'";
            const string value = "\\'recht'";

            //Act
            var actual = value.JavaScriptEscapeSingleQuote();

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(expectedValue, actual, "String value are not equal");
        }

        /// <summary>
        /// Scenario: Escape double quotation from string in javascript.
        /// Expectation: Double quotation should be escape from string.
        /// </summary>
        [TestMethod]
        public void JavaScriptEscapeDoubleQuoteTest()
        {
            //Arrange
            const string expectedValue = "\\\\\\\\\\\"recht\\\"";
            const string value = @"\\""recht""";

            //Act
            var actual = value.JavaScriptEscapeDoubleQuote();

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(expectedValue, actual, "String value are not empty");
        }

        /// <summary>
        /// Scenario: Replace new line from string in javascript.
        /// Expectation: new line should be replaced with space from string.
        /// </summary>
        [TestMethod]
        public void JavaScriptReplaceNewLineTest()
        {
            //Arrange
            const string expectedValue = "recht ";
            const string value = "recht\n";

            //Act
            var actual = value.JavaScriptReplaceNewLine();

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(expectedValue, actual, "Invalid String value");
        }

        #endregion
    }
}