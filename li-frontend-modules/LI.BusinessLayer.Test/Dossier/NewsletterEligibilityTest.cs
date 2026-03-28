using LI.BusinessLayer.Dossier;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace LI.BusinessLayer.Test.Dossier
{
    /// <summary>
    /// Newsletter eligibility test class.
    /// </summary>
    [TestClass]
    public class NewsletterEligibilityTest : TestBase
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
        /// Scenario: Test IsSendNewsletter for subscription type none and date is current date.
        /// Expectation: Result should not be null and returns true as expected.
        /// </summary>
        [TestMethod]
        public void IsSendNewsletterSubscriptionTypeNoneCurrentDateTest()
        {
            //Arrange
            const string frequency = NewsletterSubscriptionType.None;
            var subscriptionFrom = new DateTime(2018, 12, 27);
            var currentDate = new DateTime(2018, 12, 27);

            //Act
            var actual = NewsletterEligibility.IsSendNewsletter(currentDate, subscriptionFrom, frequency);

            //Assert
            Assert.AreEqual(true, actual);
        }

        /// <summary>
        /// Scenario: Test IsSendNewsletter for subscription type two weekly and date is of previous date than current date.
        /// Expectation: Result should not be null and returns false as expected.
        /// </summary>
        [TestMethod]
        public void IsSendNewsletterSubscriptionTypeNonePreviousDateTest()
        {
            //Arrange
            const string frequency = NewsletterSubscriptionType.None;
            var subscriptionFrom = new DateTime(2018, 12, 26);
            var currentDate = new DateTime(2018, 12, 27);

            //Act
            var actual = NewsletterEligibility.IsSendNewsletter(currentDate, subscriptionFrom, frequency);

            //Assert
            Assert.AreEqual(false, actual);
        }

        /// <summary>
        /// Scenario: Test IsSendNewsletter for subscription type two weekly and date is of future date than current date.
        /// Expectation: Result should not be null and returns false as expected.
        /// </summary>
        [TestMethod]
        public void IsSendNewsletterSubscriptionTypeNoneFutureDateTest()
        {
            //Arrange
            const string frequency = NewsletterSubscriptionType.None;
            var subscriptionFrom = new DateTime(2018, 12, 28);
            var currentDate = new DateTime(2018, 12, 27);

            //Act
            var actual = NewsletterEligibility.IsSendNewsletter(currentDate, subscriptionFrom, frequency);

            //Assert
            Assert.AreEqual(false, actual);
        }

        /// <summary>
        /// Scenario: Test IsSendNewsletter for subscription type weekly and date is of previous 7 days from current day.
        /// Expectation: Result should not be null and returns true as expected.
        /// </summary>
        [TestMethod]
        public void IsSendNewsletterSubscriptionTypeWeeklyTrueTest()
        {
            //Arrange
            const string frequency = NewsletterSubscriptionType.Week;
            var subscriptionFrom = new DateTime(2018, 12, 20);
            var currentDate = new DateTime(2018, 12, 27);

            //Act
            var actual = NewsletterEligibility.IsSendNewsletter(currentDate, subscriptionFrom, frequency);

            //Assert
            Assert.AreEqual(true, actual);
        }

        /// <summary>
        /// Scenario: Test IsSendNewsletter for subscription type weekly and date is of previous 8 days from current day.
        /// Expectation: Result should not be null and returns false as expected.
        /// </summary>
        [TestMethod]
        public void IsSendNewsletterSubscriptionTypeWeeklyFalseTest()
        {
            //Arrange
            const string frequency = NewsletterSubscriptionType.Week;
            var subscriptionFrom = new DateTime(2018, 12, 19);
            var currentDate = new DateTime(2018, 12, 27);

            //Act
            var actual = NewsletterEligibility.IsSendNewsletter(currentDate, subscriptionFrom, frequency);

            //Assert
            Assert.AreEqual(false, actual);
        }

        /// <summary>
        /// Scenario: Test IsSendNewsletter for subscription type weekly and date is of next 8 days from current day.
        /// Expectation: Result should not be null and returns false as expected.
        /// </summary>
        [TestMethod]
        public void IsSendNewsletterSubscriptionTypeWeeklyWithFutureDateTest()
        {
            //Arrange
            const string frequency = NewsletterSubscriptionType.Week;
            var subscriptionFrom = new DateTime(2019, 01, 05);
            var currentDate = new DateTime(2018, 12, 27);

            //Act
            var actual = NewsletterEligibility.IsSendNewsletter(currentDate, subscriptionFrom, frequency);

            //Assert
            Assert.AreEqual(false, actual);
        }

        /// <summary>
        /// Scenario: Test IsSendNewsletter for subscription type weekly and date is of current date.
        /// Expectation: Result should not be null and returns true as expected.
        /// </summary>
        [TestMethod]
        public void IsSendNewsletterSubscriptionTypeWeeklyCurrentDateTest()
        {
            //Arrange
            const string frequency = NewsletterSubscriptionType.Week;
            var subscriptionFrom = new DateTime(2018, 12, 27);
            var currentDate = new DateTime(2018, 12, 27);

            //Act
            var actual = NewsletterEligibility.IsSendNewsletter(currentDate, subscriptionFrom, frequency);

            //Assert
            Assert.AreEqual(true, actual);
        }

        /// <summary>
        /// Scenario: Test IsSendNewsletter for subscription type two weekly and date is of previous 14 days from current day.
        /// Expectation: Result should not be null and returns true as expected.
        /// </summary>
        [TestMethod]
        public void IsSendNewsletterSubscriptionTypeTwoWeeklyTest()
        {
            //Arrange
            const string frequency = NewsletterSubscriptionType.TwoWeeks;
            var subscriptionFrom = new DateTime(2018, 12, 13);
            var currentDate = new DateTime(2018, 12, 27);

            //Act
            var actual = NewsletterEligibility.IsSendNewsletter(currentDate, subscriptionFrom, frequency);

            //Assert
            Assert.AreEqual(true, actual);
        }

        /// <summary>
        /// Scenario: Test IsSendNewsletter for subscription type two weekly and date is of previous 15 days from current day.
        /// Expectation: Result should not be null and returns false as expected.
        /// </summary>
        [TestMethod]
        public void IsSendNewsletterSubscriptionTypeTwoWeeklyFalseTest()
        {
            //Arrange
            const string frequency = NewsletterSubscriptionType.TwoWeeks;
            var subscriptionFrom = new DateTime(2019, 12, 12);
            var currentDate = new DateTime(2018, 12, 27);

            //Act
            var actual = NewsletterEligibility.IsSendNewsletter(currentDate, subscriptionFrom, frequency);

            //Assert
            Assert.AreEqual(false, actual);
        }

        /// <summary>
        /// Scenario: Test IsSendNewsletter for subscription type two weekly and date is of next 15 days from current day.
        /// Expectation: Result should not be null and returns false as expected.
        /// </summary>
        [TestMethod]
        public void IsSendNewsletterSubscriptionTypeTwoWeeklyFutureDateTest()
        {
            //Arrange
            const string frequency = NewsletterSubscriptionType.TwoWeeks;
            var subscriptionFrom = new DateTime(2019, 01, 11);
            var currentDate = new DateTime(2018, 12, 27);

            //Act
            var actual = NewsletterEligibility.IsSendNewsletter(currentDate, subscriptionFrom, frequency);

            //Assert
            Assert.AreEqual(false, actual);
        }

        /// <summary>
        /// Scenario: Test IsSendNewsletter for subscription type two weekly and date is of current date.
        /// Expectation: Result should not be null and returns true as expected.
        /// </summary>
        [TestMethod]
        public void IsSendNewsletterSubscriptionTypeTwoWeeklyCurrentDateTest()
        {
            //Arrange
            const string frequency = NewsletterSubscriptionType.TwoWeeks;
            var subscriptionFrom = new DateTime(2018, 12, 27);
            var currentDate = new DateTime(2018, 12, 27);

            //Act
            var actual = NewsletterEligibility.IsSendNewsletter(currentDate, subscriptionFrom, frequency);

            //Assert
            Assert.AreEqual(true, actual);
        }

        /// <summary>
        /// Scenario: Test IsSendNewsletter for subscription type monthly and date is of previous 30 days from current day.
        /// Expectation: Result should not be null and returns true as expected.
        /// </summary>
        [TestMethod]
        public void IsSendNewsletterSubscriptionTypeMonthlyTrueTest()
        {
            //Arrange
            const string frequency = NewsletterSubscriptionType.Month;
            var subscriptionFrom = new DateTime(2018, 11, 27);
            var currentDate = new DateTime(2018, 12, 27);

            //Act
            var actual = NewsletterEligibility.IsSendNewsletter(currentDate, subscriptionFrom, frequency);

            //Assert
            Assert.AreEqual(true, actual);
        }

        /// <summary>
        /// Scenario: Test IsSendNewsletter for subscription type monthly and date is of previous 15 days from current day.
        /// Expectation: Result should not be null and returns false as expected.
        /// </summary>
        [TestMethod]
        public void IsSendNewsletterSubscriptionTypeMonthlyFalseTest()
        {
            //Arrange
            const string frequency = NewsletterSubscriptionType.Month;
            var subscriptionFrom = new DateTime(2018, 12, 12);
            var currentDate = new DateTime(2018, 12, 27);

            //Act
            var actual = NewsletterEligibility.IsSendNewsletter(currentDate, subscriptionFrom, frequency);

            //Assert
            Assert.AreEqual(false, actual);
        }

        /// <summary>
        /// Scenario: Test IsSendNewsletter for subscription type monthly and date is of next 15 days from current day.
        /// Expectation: Result should not be null and returns false as expected.
        /// </summary>
        [TestMethod]
        public void IsSendNewsletterSubscriptionTypeMonthlyFutureDateTest()
        {
            //Arrange
            const string frequency = NewsletterSubscriptionType.Month;
            var subscriptionFrom = new DateTime(2019, 01, 12);
            var currentDate = new DateTime(2018, 12, 27);

            //Act
            var actual = NewsletterEligibility.IsSendNewsletter(currentDate, subscriptionFrom, frequency);

            //Assert
            Assert.AreEqual(false, actual);
        }

        /// <summary>
        /// Scenario: Test IsSendNewsletter for subscription type monthly and date is of current date.
        /// Expectation: Result should not be null and returns true as expected.
        /// </summary>
        [TestMethod]
        public void IsSendNewsletterSubscriptionTypeMonthlyCurrentDateTest()
        {
            //Arrange
            const string frequency = NewsletterSubscriptionType.Month;
            var subscriptionFrom = new DateTime(2018, 12, 27);
            var currentDate = new DateTime(2018, 12, 27);

            //Act
            var actual = NewsletterEligibility.IsSendNewsletter(currentDate, subscriptionFrom, frequency);

            //Assert
            Assert.AreEqual(true, actual);
        }

        /// <summary>
        /// Scenario: Test IsSendNewsletter for subscription type unknown and date is of previous 1 day from current day.
        /// Expectation: Result should not be null and returns false as expected.
        /// </summary>
        [TestMethod]
        public void IsSendNewsletterSubscriptionTypeFalseWithUnknownFrequencyTest()
        {
            //Arrange
            const string frequency = "A";
            var subscriptionFrom = new DateTime(2018, 12, 26);
            var currentDate = new DateTime(2018, 12, 27);

            //Act
            var actual = NewsletterEligibility.IsSendNewsletter(currentDate, subscriptionFrom, frequency);

            //Assert
            Assert.AreEqual(false, actual);
        }

        /// <summary>
        /// Scenario: Test IsSendNewsletter for subscription type daily and date is of previous day from current day.
        /// Expectation: Result should not be null and returns false as expected.
        /// </summary>
        [TestMethod]
        public void IsSendNewsletterSubscriptionTypeDailyFalseTest()
        {
            //Arrange
            const string frequency = NewsletterSubscriptionType.Daily;
            var subscriptionFrom = new DateTime(2022, 06, 09);
            var currentDate = new DateTime(2022, 05, 13);

            //Act
            var actual = NewsletterEligibility.IsSendNewsletter(currentDate, subscriptionFrom, frequency);

            //Assert
            Assert.AreEqual(false, actual);
        }

        /// <summary>
        /// Scenario: Test IsSendNewsletter for subscription type daily and date is of next day from current day.
        /// Expectation: Result should not be null and returns false as expected.
        /// </summary>
        [TestMethod]
        public void IsSendNewsletterSubscriptionTypeDailyWithFutureDateTest()
        {
            //Arrange
            const string frequency = NewsletterSubscriptionType.Daily;
            var subscriptionFrom = new DateTime(2022, 06, 13);
            var currentDate = new DateTime(2022, 05, 14);

            //Act
            var actual = NewsletterEligibility.IsSendNewsletter(currentDate, subscriptionFrom, frequency);

            //Assert
            Assert.AreEqual(false, actual);
        }

        /// <summary>
        /// Scenario: Test IsSendNewsletter for subscription type daily and date is of current date.
        /// Expectation: Result should not be null and returns true as expected.
        /// </summary>
        [TestMethod]
        public void IsSendNewsletterSubscriptionTypeDailyCurrentDateTest()
        {
            //Arrange
            const string frequency = NewsletterSubscriptionType.Daily;
            var subscriptionFrom = new DateTime(2022, 05, 12);
            var currentDate = new DateTime(2022, 05, 13);

            //Act
            var actual = NewsletterEligibility.IsSendNewsletter(currentDate, subscriptionFrom, frequency);

            //Assert
            Assert.AreEqual(true, actual);
        }

        #endregion
    }
}