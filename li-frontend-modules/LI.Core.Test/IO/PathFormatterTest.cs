using LI.Core.IO;
using LI.Core.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace LI.Core.Test.IO
{
    /// <summary>
    /// Path formatter test class
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class PathFormatterTest : TestBase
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

        #region Methods

        /// <summary>
        /// Scenario: Test RemoveInvalidCharsFromPath with null
        /// Expectation: Result should be empty string.
        /// </summary>
        [TestMethod]
        public void RemoveInvalidCharsFromPathWithNullTest()
        {
           //Act
            var actual = PathFormatter.RemoveInvalidCharsFromPath(null);

            //Assert
            Assert.AreEqual(string.Empty, actual);
        }

        /// <summary>
        /// Scenario: Test RemoveInvalidCharsFromPath
        /// Expectation: Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void RemoveInvalidCharsFromPathTest()
        {
            //Arrange
            const string path = "a\"b<c>d|e:f/g";
            const string expected = "abcde:f/g";

            //Act
            var actual = PathFormatter.RemoveInvalidCharsFromPath(path);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test RemoveInvalidCharsFromFileName with null
        /// Expectation: Result should be empty string.
        /// </summary>
        [TestMethod]
        public void RemoveInvalidCharsFromFileNameWithNullTest()
        {
            //Act
            var actual = PathFormatter.RemoveInvalidCharsFromFileName(null);

            //Assert
            Assert.AreEqual(string.Empty, actual);
        }

        /// <summary>
        /// Scenario: Test RemoveInvalidCharsFromFileName
        /// Expectation: Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void RemoveInvalidCharsFromFileNameTest()
        {
            //Arrange
            const string path = "a\"b<c>d|e:f/g*h?i\\j";
            const string expected = "abcdefghij";

            //Act
            var actual = PathFormatter.RemoveInvalidCharsFromFileName(path);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        #endregion
    }
}
