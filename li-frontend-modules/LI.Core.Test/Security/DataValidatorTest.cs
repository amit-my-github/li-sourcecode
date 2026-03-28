using LI.Core.Security;
using LI.Core.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace LI.Core.Test.Security
{
    /// <summary>
    /// Data validator test class
    /// </summary>
    [TestClass]
    public class DataValidatorTest : TestBase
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
        /// Scenario: Test GetHash method
        /// Expectation: Result should match with expected.
        /// </summary>
        [TestMethod]
        public void GetHashTest()
        {
            //Arrange
            const string value = "76543";
            const string expected = "db4850d24b3bd9b9219c8f03a3a0eab6a803bdb5b80e48a0baedaa05740a71854b1925761f7bb9f34926550e2b67951c2a65e0a718a684d6ce0c83c270511ffe";

            //Act
            var actual = DataValidator.GetHash(value);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test GetHash method with empty
        /// Expectation: Result should match with expected.
        /// </summary>
        [TestMethod]
        public void GetHashWithEmptyTest()
        {
            //Arrange
            var value = string.Empty;
            var expected = string.Empty;

            //Act
            var actual = DataValidator.GetHash(value);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test IsValid method
        /// Expectation: Result should match with expected.
        /// </summary>
        [TestMethod]
        public void IsValidTest()
        {
            //Arrange
            const string value = "84533";
            const string hash = "510a9660a4a5ac8fd83c29c33cecdc901938130b37ff924d4d9b3552432a27ed38f2c4a1e5c9dc1a18a2a825065fd1e6fe6048f84ed129d10644d21ebb698d0a";
            const bool expected = true;

            //Act
            var actual = DataValidator.IsValid(value, hash);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test IsValid method with null value
        /// Expectation: Result should match with expected.
        /// </summary>
        [TestMethod]
        public void IsValidWithNullValueTest()
        {
            //Arrange
            const string hash = "64274246HFDFDET242HR5KU";
            const bool expected = false;

            //Act
            var actual = DataValidator.IsValid(null, hash);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test IsValid method with null hash
        /// Expectation: Result should match with expected.
        /// </summary>
        [TestMethod]
        public void IsValidWithNullHashTest()
        {
            //Arrange
            const string value = "84533";
            const bool expected = false;

            //Act
            var actual = DataValidator.IsValid(value, null);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        #endregion
    }
}
