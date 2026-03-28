using LI.Core.Search;
using LI.Core.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace LI.Core.Test.Search
{
    /// <summary>
    /// Case law number test class
    /// </summary>
    [TestClass]
    public class CaseLawNumberTest : TestBase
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
        /// Scenario: Test IsMatch with null caselaw number 
        /// Expectation: Actual output should be false
        /// </summary>
        [TestMethod]
        public void IsMatchWithNullCaseLawNumberTest()
        {
            //Act
            var actual = CaseLawNumber.IsMatch(null);

            //Assert
            Assert.IsFalse(actual);
        }

        /// <summary>
        /// Scenario: Test IsMatch with invalid caselaw number 
        /// Expectation: Actual output should be false
        /// </summary>
        [TestMethod]
        public void IsMatchWithInvalidCaseLawNumberTest()
        {
            //Act
            var actual = CaseLawNumber.IsMatch("BWBR0001840");

            //Assert
            Assert.IsFalse(actual);
        }

        /// <summary>
        /// Scenario: Test IsMatch with valid ecli number 
        /// Expectation: Actual output should be true
        /// </summary>
        [TestMethod]
        public void IsMatchWithValidEcliNumberTest()
        {
            //Act
            var actual = CaseLawNumber.IsMatch("ECLI:NL:RBGEL:2016:3037");

            //Assert
            Assert.IsTrue(actual);
        }

        /// <summary>
        /// Scenario: Test IsMatch with valid vindplaats number 
        /// Expectation: Actual output should be true
        /// </summary>
        [TestMethod]
        public void IsMatchWithValidVindplaatsNumberTest()
        {
            //Act
            var actual = CaseLawNumber.IsMatch("JOR/2012/000006");

            //Assert
            Assert.IsTrue(actual);
        }

        #endregion
    }
}
