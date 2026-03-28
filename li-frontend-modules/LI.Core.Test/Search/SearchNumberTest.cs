using LI.Core.Search;
using LI.Core.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace LI.Core.Test.Search
{
    /// <summary>
    /// Search number test class
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class SearchNumberTest : TestBase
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
        /// Scenario: Test "Format" method with Staatsblad
        /// Expectation: Result should be STB/1995/000404
        ///</summary>
        [TestMethod]
        public void FormatTest()
        {
            //Arrange
            const string value = "Stb. 1995, 404";
            const string expected = "STB/1995/000404";

            //Act
            var actual = SearchNumber.Format(value);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test "Format" method with Staatscourant
        /// Expectation: Result should be STCRT/2017/046579
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Staatscourant")]
        [TestMethod]
        public void FormatWithStaatscourantTest()
        {
            //Arrange
            const string value = "Stcrt. 2017, 46579";
            const string expected = "STCRT/2017/046579";

            //Act
            var actual = SearchNumber.Format(value);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test "Format" method with Staatscourant Supplement
        /// Expectation: Result should be STCRT/2001/000214
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Staatscourant")]
        [TestMethod]
        public void FormatWithStaatscourantSupplementTest()
        {
            //Arrange
            const string value = "Stcrt. Suppl. 2001, 214";
            const string expected = "STCRT/2001/000214";

            //Act
            var actual = SearchNumber.Format(value);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test "Format" method with invalid value
        /// Expectation: Result should be empty string
        ///</summary>
        [TestMethod]
        public void FormatWithInvalidValueTest()
        {
            //Arrange
            const string value = "1995, 404";
            var expected = string.Empty;

            //Act
            var actual = SearchNumber.Format(value);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test "Format" method with null
        /// Expectation: Result should be empty string
        ///</summary>
        [TestMethod]
        public void FormatWithNullTest()
        {
            //Arrange
            var expected = string.Empty;

            //Act
            var actual = SearchNumber.Format(null);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        #endregion
    }
}
