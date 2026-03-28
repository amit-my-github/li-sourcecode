using LI.Core.Algorithm;
using LI.Core.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace LI.Core.Test.Algorithm
{
    /// <summary>
    /// Levenshtein distance test class
    /// </summary>
    /// <seealso cref="TestBase" />
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Levenshtein")]
    [TestClass]
    public class LevenshteinDistanceTest : TestBase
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
        /// Scenario: Test Compute method when both strings are null
        /// Expectation: Result should be 0.
        /// </summary>
        [TestMethod]
        public void ComputeWhenBothNullTest()
        {
            //Arrange
            const int expected = 0;

            //Act
            var actual = LevenshteinDistance.Compute(null, null);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test Compute method when first string is null
        /// Expectation: Result should be 4.
        /// </summary>
        [TestMethod]
        public void ComputeWhenFirstNullTest()
        {
            //Arrange
            const string text2 = "test";
            const int expected = 4;

            //Act
            var actual = LevenshteinDistance.Compute(null, text2);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test Compute method when secord string is null
        /// Expectation: Result should be 4.
        /// </summary>
        [TestMethod]
        public void ComputeWhenSecondNullTest()
        {
            //Arrange
            const string text1 = "test";
            const int expected = 4;

            //Act
            var actual = LevenshteinDistance.Compute(text1, null);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test Compute method
        /// Expectation: Result should be 14.
        /// </summary>
        [TestMethod]
        public void ComputeTest()
        {
            //Arrange
            const string text1 = "adviesrecht doorstart";
            const string text2 = "adviesrecht doorstart faillissement";
            const int expected = 14;

            //Act
            var actual = LevenshteinDistance.Compute(text1, text2);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test Compute method
        /// Expectation: Result should be 1.
        /// </summary>
        [TestMethod]
        public void ComputeWithSmallChangeTest()
        {
            //Arrange
            const string text1 = "arrest";
            const string text2 = "arest";
            const int expected = 1;

            //Act
            var actual = LevenshteinDistance.Compute(text1, text2);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        #endregion
    }
}
