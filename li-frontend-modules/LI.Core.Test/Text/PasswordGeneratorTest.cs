using LI.Core.Test.TestConfiguration;
using LI.Core.Text;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace LI.Core.Test.Text
{
    /// <summary>
    /// Password Generator Test class.
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class PasswordGeneratorTest : TestBase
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
        /// Use Test Initialize to run code before running each test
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
        /// Scenario: Test Generate Password method.
        /// Expectation: Result should not be null and return random string of password.
        /// </summary>
        [TestMethod]
        public void GeneratePasswordTest()
        {
            //Arrange
            const int passwordLength = 12;

            //Act
            var actual = PasswordGenerator.GeneratePassword();

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(passwordLength, actual.Length);
        }

        #endregion
    }
}
