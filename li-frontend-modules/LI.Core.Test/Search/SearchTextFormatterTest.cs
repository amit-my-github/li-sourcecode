using LI.Core.Search;
using LI.Core.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Diagnostics.CodeAnalysis;

namespace LI.Core.Test.Search
{
    /// <summary>
    /// Search text formatter test class
    /// </summary>
    [TestClass]
    public class SearchTextFormatterTest : TestBase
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
        /// Scenario: Pass special characters in search text
        /// Expectation: Special characters should replaced with normal characters
        ///</summary>
        [SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.Core.Search.SearchTextFormatter.ReplaceSpecialCharacters(System.String)")]
        [TestMethod]
        public void ReplaceSpecialCharactersTest()
        {
            //Arrange 
            const string text = "—“auto”\"'-";
            const string expected = "-\"auto\"\"'-";

            //Act
            var actual = SearchTextFormatter.ReplaceSpecialCharacters(text);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test "RemoveMultipleSpaces" method with text contain multiple spaces.
        /// Expectation: Multiple spaces should be replaced with single space. 
        ///</summary>
        [SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.Core.Search.SearchTextFormatter.RemoveMultipleSpaces(System.String)")]
        [TestMethod]
        public void RemoveMultipleSpacesTest()
        {
            //Assert
            const string text = "india    auto    space test   ";
            const string expected = "india auto space test ";

            //Act
            var actual = SearchTextFormatter.RemoveMultipleSpaces(text);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test "RemoveMultipleSpaces" method with null.
        /// Expectation: Expected value should be empty string. 
        ///</summary>
        [TestMethod]
        public void RemoveMultipleSpacesWithNullTest()
        {
            //Assert
            const string text = null;
            var expected = string.Empty;

            //Act
            var actual = SearchTextFormatter.RemoveMultipleSpaces(text);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test "RemoveSpecialCharactersFromWordBoundary" method with null text.
        /// Expectation: Expected value should be empty string. 
        ///</summary>
        [TestMethod]
        public void RemoveSpecialCharactersFromWordBoundaryWithNullTest()
        {
            //Assert
            const string text = null;
            var expected = string.Empty;

            //Act
            var actual = SearchTextFormatter.RemoveSpecialCharactersFromWordBoundary(text);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test "RemoveSpecialCharactersFromWordBoundary" method.
        /// Expectation: Result should be same expected result. 
        ///</summary>
        [SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.Core.Search.SearchTextFormatter.RemoveSpecialCharactersFromWordBoundary(System.String)")]
        [SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "com-domeinnaam"), SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "fiets")]
        [TestMethod]
        public void RemoveSpecialCharactersFromWordBoundaryTest()
        {
            //Assert
            const string text = "F.T.E. .com-domeinnaam fiets (()) test--case.";
            const string expected = "F.T.E com-domeinnaam fiets test--case";

            //Act
            var actual = SearchTextFormatter.RemoveSpecialCharactersFromWordBoundary(text);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test "RemoveSpecialCharacterWord" method with null text.
        /// Expectation: Expected value should be empty string. 
        ///</summary>
        [TestMethod]
        public void RemoveSpecialCharacterWordWithNullTest()
        {
            //Assert
            const string text = null;
            var expected = string.Empty;

            //Act
            var actual = SearchTextFormatter.RemoveSpecialCharacterWord(text);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test "RemoveSpecialCharacterWord" method.
        /// Expectation: Result should be same expected result. 
        ///</summary>
        [SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.Core.Search.SearchTextFormatter.RemoveSpecialCharacterWord(System.String)")]
        [SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "recht")]
        [TestMethod]
        public void RemoveSpecialCharacterWordTest()
        {
            //Assert
            const string text = "recht . \"\" auto . (()) test--case";
            const string expected = "recht auto test--case";

            //Act
            var actual = SearchTextFormatter.RemoveSpecialCharacterWord(text);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        #endregion
    }
}
