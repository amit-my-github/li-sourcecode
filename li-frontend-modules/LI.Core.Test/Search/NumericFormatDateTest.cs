using LI.Core.Search;
using LI.Core.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace LI.Core.Test.Search
{
    /// <summary>
    /// Numeric format date test class
    /// </summary>
    [TestClass]
    public class NumericFormatDateTest : TestBase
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
        /// Scenario: Test "IsValid" method with valid date
        /// Expectation: Validation should success
        ///</summary>
        [TestMethod]
        public void IsValidTest()
        {
            //Arrange 
            const int date = 20100423;

            //Act
            var actual = NumericFormatDate.IsValid(date);

            //Assert
            Assert.AreEqual(true, actual);
        }

        /// <summary>
        /// Scenario: Test "IsValid" method with zero
        /// Expectation: Validation should fail
        ///</summary>
        [TestMethod]
        public void IsValidWithZeroTest()
        {
            //Arrange 
            const int date = 0;

            //Act
            var actual = NumericFormatDate.IsValid(date);

            //Assert
            Assert.AreEqual(false, actual);
        }

        /// <summary>
        /// Scenario: Test "IsValid" method with only year
        /// Expectation: Validation should fail
        ///</summary>
        [TestMethod]
        public void IsValidWithOnlyYearTest()
        {
            //Arrange 
            const int date = 20100000;

            //Act
            var actual = NumericFormatDate.IsValid(date);

            //Assert
            Assert.AreEqual(false, actual);
        }

        /// <summary>
        /// Scenario: Test "IsValid" method with invalid date
        /// Expectation: Validation should fail
        ///</summary>
        [TestMethod]
        public void IsValidInvalidDateTest()
        {
            //Arrange 
            const int date = 20110631;

            //Act
            var actual = NumericFormatDate.IsValid(date);

            //Assert
            Assert.AreEqual(false, actual);
        }

        /// <summary>
        /// Scenario: Test "IsValid" method with invalid date
        /// Expectation: Validation should fail
        ///</summary>
        [TestMethod]
        public void IsValidInvalidMonthInDateTest()
        {
            //Arrange 
            const int date = 20111320;

            //Act
            var actual = NumericFormatDate.IsValid(date);

            //Assert
            Assert.AreEqual(false, actual);
        }

        #endregion
    }
}
