using LI.Core.Net;
using LI.Core.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Linq;

namespace LI.Core.Test.Net
{
    /// <summary>
    /// Email address utility test class
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class EmailAddressUtilityTest : TestBase
    {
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

        #region TestMethods

        /// <summary>
        /// Scenario: Test GetEmailSuffixVariations with sub domain
        /// Expectation: It should return 2 domains
        /// </summary>
        [TestMethod()]
        public void GetEmailSuffixVariationsWithSubdomainTest()
        {
            //Arrange
            const string emailSuffix = "test.li.com";

            //Act
            var actual = EmailAddressUtility.GetEmailSuffixVariations(emailSuffix);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(2, actual.Count);
            Assert.AreEqual("test.li.com", actual.ElementAt(0));
            Assert.AreEqual("li.com", actual.ElementAt(1));
        }

        /// <summary>
        /// Scenario: Test GetEmailSuffixVariations
        /// Expectation: It should return 1 domain
        /// </summary>
        [TestMethod()]
        public void GetEmailSuffixVariationsTest()
        {
            //Arrange
            const string emailSuffix = "li.com";

            //Act
            var actual = EmailAddressUtility.GetEmailSuffixVariations(emailSuffix);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.Count);
            Assert.AreEqual("li.com", actual.ElementAt(0));
        }

        /// <summary>
        /// Scenario: Test GetEmailSuffixVariations with null
        /// Expectation: It should return empty list
        /// </summary>
        [TestMethod()]
        public void GetEmailSuffixVariationsWithNullTest()
        {
            //Act
            var actual = EmailAddressUtility.GetEmailSuffixVariations(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Count);
        }

        #endregion
    }
}
