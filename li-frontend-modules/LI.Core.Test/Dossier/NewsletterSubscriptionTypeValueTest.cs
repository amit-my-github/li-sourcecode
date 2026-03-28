using LI.Core.Common.Constants;
using LI.Core.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace LI.Core.Test.Dossier
{
    /// <summary>
    /// Newsletter subscription type value test class.
    /// </summary>
    [TestClass]
    public class NewsletterSubscriptionTypeValueTest : TestBase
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
        /// Scenario: Test GetNewsletterSubscriptionTypeValue for subscription type none test.
        /// Expectation: Result should not be null and returns 0 as expected.
        /// </summary>
        [TestMethod]
        public void GetNewsletterSubscriptionTypeValueNoneTest()
        {
            //Arrange
            const string value = NewsletterSubscriptionType.None;
            const int expectedDays = 0;

            //Act
            var actual = NewsletterSubscriptionTypeValue.GetNewsletterSubscriptionTypeValue(value);

            //Assert
            Assert.AreEqual(expectedDays, actual);
        }

        /// <summary>
        /// Scenario: Test GetNewsletterSubscriptionTypeValue for subscription type week test.
        /// Expectation: Result should not be null and returns 7 as expected.
        /// </summary>
        [TestMethod]
        public void GetNewsletterSubscriptionTypeValueWeekTest()
        {
            //Arrange
            const string value = NewsletterSubscriptionType.Week;
            const int expectedDays = 7;

            //Act
            var actual = NewsletterSubscriptionTypeValue.GetNewsletterSubscriptionTypeValue(value);

            //Assert
            Assert.AreEqual(expectedDays, actual);
        }

        /// <summary>
        /// Scenario: Test GetNewsletterSubscriptionTypeValue for subscription type two week test.
        /// Expectation: Result should not be null and returns 14 as expected.
        /// </summary>
        [TestMethod]
        public void GetNewsletterSubscriptionTypeValueTwoWeekTest()
        {
            //Arrange
            const string value = NewsletterSubscriptionType.TwoWeeks;
            const int expectedDays = 14;

            //Act
            var actual = NewsletterSubscriptionTypeValue.GetNewsletterSubscriptionTypeValue(value);

            //Assert
            Assert.AreEqual(expectedDays, actual);
        }

        /// <summary>
        /// Scenario: Test GetNewsletterSubscriptionTypeValue for subscription type monthly test.
        /// Expectation: Result should not be null and returns 30 as expected.
        /// </summary>
        [TestMethod]
        public void GetNewsletterSubscriptionTypeValueMonthlyTest()
        {
            //Arrange
            const string value = NewsletterSubscriptionType.Month;
            const int expectedDays = 30;

            //Act
            var actual = NewsletterSubscriptionTypeValue.GetNewsletterSubscriptionTypeValue(value);

            //Assert
            Assert.AreEqual(expectedDays, actual);
        }

        #endregion
    }
}
