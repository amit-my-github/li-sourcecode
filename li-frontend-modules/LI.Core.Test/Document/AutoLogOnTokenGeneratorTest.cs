using LI.Core.Document;
using LI.Core.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace LI.Core.Test.Document
{
    /// <summary>
    /// Auto logon token generator test
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class AutoLogOnTokenGeneratorTest : TestBase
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
        /// Scenario: Test GetToken method with no data
        /// Expectation: Actual should match expectation
        ///</summary>
        [TestMethod]
        public void GetTokenWithNoDataTest()
        {
            //Arrange
            var expected = string.Empty;

            //Act
            var actual = AutoLogOnTokenGenerator.GetToken((AutoLogOnToken)null);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test GetToken method
        /// Expectation: Actual should match expectation
        ///</summary>
        [TestMethod]
        public void GetTokenTest()
        {
            //Arrange
            const string expected = "d7z4wCjdi7PDH2JPtwcbksEGypTKJEPAvnYmWi8TpeEnflKOIPcNZNykR0dRQnpzgA2slDZeJJ62GkJyqFZJlw==";
            var data = new AutoLogOnToken
            {
                UserId = 114907,
                ExpiredOn = new DateTime(2020, 12, 28, 12, 07, 20, 293)
            };

            //Act
            var actual = AutoLogOnTokenGenerator.GetToken(data);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test GetToken method with null token
        /// Expectation: Actual should match expectation
        ///</summary>
        [TestMethod]
        public void GetTokenWithNullTest()
        {
            //Act
            var actual = AutoLogOnTokenGenerator.GetToken((string)null);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test GetToken data method
        /// Expectation: Actual should match expectation
        ///</summary>
        [TestMethod]
        public void GetTokenDataTest()
        {
            //Arrange
            const string token = "d7z4wCjdi7PDH2JPtwcbksEGypTKJEPAvnYmWi8TpeEnflKOIPcNZNykR0dRQnpzgA2slDZeJJ62GkJyqFZJlw==";
            const int expectedUserId = 114907;
            var expiredOn = new DateTime(2020, 12, 28, 12, 07, 20,293);

            //Act
            var actual = AutoLogOnTokenGenerator.GetToken(token);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedUserId, actual.UserId, "User identifiers are not equal");
            Assert.AreEqual(expiredOn, actual.ExpiredOn, "Expired on not equal");
        }

        /// <summary>
        /// Scenario: Test GetToken data method with invalid token
        /// Expectation: It should throw an exception
        ///</summary>
        [TestMethod]
        [ExpectedException(typeof(FormatException))]
        public void GetTokenDataInvalidTokenTest()
        {
            //Arrange
            const string token = "d7z4wCjdi7PDH2JPtwcbkpDomcAw0llUWJPRiMlMrtIv93ao6t7R0cIg2FDco5M2dbTEE36RulnE57IcGyWnJA%3D%3D";

            //Act
            AutoLogOnTokenGenerator.GetToken(token);
        }

        #endregion
    }
}
