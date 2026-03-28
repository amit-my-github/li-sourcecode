using LI.SolrClient.Core;
using LI.SolrClient.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace LI.SolrClient.Test.Core
{
    /// <summary>
    /// Escape utility test class
    /// </summary>
    [TestClass]
    public class EscapeUtilityTest : TestBase
    {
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

        #region Test methods

        /// <summary>
        /// Scenario: Test with null text
        /// Expectation: Return value must be null
        /// </summary>
        [TestMethod]
        public void EscapeSpecialCharactersNullTest()
        {
            const SpecialCharacterEscapeType escapeType = SpecialCharacterEscapeType.AllCharacters;
            string actual = EscapeUtility.EscapeSpecialCharacters(null, escapeType);
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test with empty text
        /// Expectation: Return value must be null
        /// </summary>
        [TestMethod]
        public void EscapeSpecialCharactersEmptyTextTest()
        {
            string value = string.Empty;
            const SpecialCharacterEscapeType escapeType = SpecialCharacterEscapeType.AllCharacters;
            string expected = string.Empty;
            string actual = EscapeUtility.EscapeSpecialCharacters(value, escapeType);
            Assert.AreEqual(expected, actual);
        }


        /// <summary>
        /// Scenario: Test with AllCharacters mode
        /// Expectation: Return value must match to expected
        /// </summary>
        [TestMethod]
        public void EscapeSpecialCharactersAllCharactersTest()
        {
            const string value = @"abc\+&&||!(12345) AND {}[test]^""~*?:-/xyz";
            const SpecialCharacterEscapeType escapeType = SpecialCharacterEscapeType.AllCharacters;
            const string expected = @"abc\\\+\&&\||\!\(12345\) AND \{\}\[test\]\^\""\~\*\?\:\-\/xyz";
            string actual = EscapeUtility.EscapeSpecialCharacters(value, escapeType);
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test with AllCharactersWithoutMinus mode
        /// Expectation: Return value must match to expected
        /// </summary>
        [TestMethod]
        public void EscapeSpecialCharactersAllCharactersWithoutMinusTest()
        {
            const string value = @"abc\+&&||!(12345) AND {}[test]^""~*?:-/xyz";
            const SpecialCharacterEscapeType escapeType = SpecialCharacterEscapeType.AllCharactersWithoutMinus;
            const string expected = @"abc\\\+\&&\||\!\(12345\) AND \{\}\[test\]\^\""\~\*\?\:-\/xyz";
            string actual = EscapeUtility.EscapeSpecialCharacters(value, escapeType);
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test with BooleanQuery mode
        /// Expectation: Return value must match to expected
        /// </summary>
        [TestMethod]
        public void EscapeSpecialCharactersBooleanQueryTest()
        {
            const string value = @"abc\+&&||!(12345) AND {}[test]^""~*?:-/xyz";
            const SpecialCharacterEscapeType escapeType = SpecialCharacterEscapeType.BooleanQuery;
            const string expected = @"abc\\\+\&&\||\!(12345) AND \{\}\[test\]\^""\~*?\:\-\/xyz";
            string actual = EscapeUtility.EscapeSpecialCharacters(value, escapeType);
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test with BooleanQueryWithSpace mode
        /// Expectation: Return value must match to expected
        /// </summary>
        [TestMethod]
        public void EscapeSpecialCharactersBooleanQueryWithSpaceTest()
        {
            const string value = @"abc\+&&||!(12345) AND {}[test]^""~*?:-/xyz ok*";
            const SpecialCharacterEscapeType escapeType = SpecialCharacterEscapeType.BooleanQueryWithSpace;
            const string expected = @"abc\\\+\&&\||\!(12345)\ AND\ \{\}\[test\]\^""\~*?\:\-\/xyz\ ok*";
            string actual = EscapeUtility.EscapeSpecialCharacters(value, escapeType);
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test with AllCharactersWithSpace mode
        /// Expectation: Return value must match to expected
        /// </summary>
        [TestMethod]
        public void EscapeSpecialCharactersAllCharactersWithSpaceTest()
        {
            const string value = @"abc\+&&||!(12345) AND {}[test]^""~*?:-/xyz";
            const SpecialCharacterEscapeType escapeType = SpecialCharacterEscapeType.AllCharactersWithSpace;
            const string expected = @"abc\\\+\&&\||\!\(12345\)\ AND\ \{\}\[test\]\^\""\~\*\?\:\-\/xyz";
            string actual = EscapeUtility.EscapeSpecialCharacters(value, escapeType);
            Assert.AreEqual(expected, actual);
        }

        #endregion
    }
}
