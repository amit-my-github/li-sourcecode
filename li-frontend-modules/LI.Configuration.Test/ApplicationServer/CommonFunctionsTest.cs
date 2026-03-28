using LI.Configuration.ApplicationServer;
using LI.Configuration.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;

namespace LI.Configuration.Test.ApplicationServer
{
    /// <summary>
    /// Common functions test class
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class CommonFunctionsTest : TestBase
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
        /// Scenario: Test ReplacePlaceholder.
        /// Expectation: Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void ReplacePlaceholderTest()
        {
            //Arrange
            const string value = "{p1}{p2}";
            var placeholders = new Dictionary<string, string>
            {
                {"p1", "test"}
            };
            var basePlaceholders = new Dictionary<string, string>
            {
                {"p2", "ok"}
            };
            const string expected = "testok";

            //Act
            var actual = CommonFunctions.ReplacePlaceholder(value, placeholders, basePlaceholders);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test GetValue with null.
        /// Expectation: Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void GetValueWithNullValueTest()
        {
            //Arrange
            const int expected = 2;

            //Act
            var actual = CommonFunctions.GetValue(null, 2);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test GetValue with null and default null value.
        /// Expectation: Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void GetValueWithNullValueAndDefaultValueTest()
        {
            //Act
            var actual = CommonFunctions.GetValue<int?>(null, null);

            //Assert
            Assert.IsNull(actual);
        }

        #endregion
    }
}
