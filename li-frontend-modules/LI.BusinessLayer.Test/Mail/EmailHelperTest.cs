using LI.BusinessLayer.Mail;
using LI.BusinessLayer.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Linq;

namespace LI.BusinessLayer.Test.Mail
{
    /// <summary>
    /// Email helper test class
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class EmailHelperTest : TestBase
    {
        #region Properties

        /// <summary>
        /// Gets or sets the test context which provides information about and functionality for the current test run.
        /// </summary>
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
        /// Scenario: Test method to get email batch list.
        /// Expectation: Result should not be null and return 3 batches.
        /// </summary>
        [TestMethod]
        public void SeparateEmailBatchesTest()
        {
            //Arrange
            var emails = new List<string>
            {
                "test@test.com",
                "test1@test.com",
                "test2@test.com"
            };

            //Act
            var actual = EmailHelper.SeparateEmailBatches(emails, 1);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(3, actual.Count);
        }

        /// <summary>
        /// Scenario: Test method to get email batch list with 2 max limit.
        /// Expectation: Result should not be null and return 2 batches.
        /// </summary>
        [TestMethod]
        public void SeparateEmailBatchesWithTwoMaxLimitTest()
        {
            //Arrange
            var emails = new List<string>
            {
                "test@test.com",
                "test1@test.com",
                "test2@test.com"
            };

            //Act
            var actual = EmailHelper.SeparateEmailBatches(emails, 2);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(2, actual.Count);
            Assert.AreEqual("test@test.com,test1@test.com", actual.ElementAt(0));
            Assert.AreEqual("test2@test.com", actual.ElementAt(1));
        }

        /// <summary>
        /// Scenario: Test method to get email batch list with one batch.
        /// Expectation: Result should not be null and return 1 batch.
        /// </summary>
        [TestMethod]
        public void SeparateEmailBatchesWithOneBatchTest()
        {
            //Arrange
            var emails = new List<string>
            {
                "test@test.com",
                "test1@test.com",
                "test2@test.com"
            };

            //Act
            var actual = EmailHelper.SeparateEmailBatches(emails, 10);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.Count);
            Assert.AreEqual("test@test.com,test1@test.com,test2@test.com", actual.ElementAt(0));
        }

        #endregion
    }
}
