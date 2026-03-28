using LI.BusinessLayer.Search.Query;
using LI.BusinessLayer.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace LI.BusinessLayer.Test.Search.Query
{
    /// <summary>
    /// Query term utility test class
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class QueryTermUtilityTest : TestBase
    {
        #region Properties

        /// <summary>
        ///Gets or sets the test context which provides
        ///information about and functionality for the current test run.
        ///</summary>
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
        /// Scenario: Test method for "CleanupTerm" with Null.
        /// Expectation: Result should be null. 
        ///</summary>
        [TestMethod]
        public void CleanupTermNullTest()
        {
            //Act
            var actual = QueryTermUtility.CleanupTerm(null);

            //Assert
            Assert.IsNull(actual);
        }
        
        /// <summary>
        /// Scenario: Test method for "CleanupTerm".
        /// Expectation: Result should be as expected. 
        ///</summary>
        [TestMethod]
        public void CleanupTermTest()
        {
            //Arrange
            const string term = "DOCREF:ParlDossierNumber:32440";
            const string expected = "32440";

            //Act
            var actual = QueryTermUtility.CleanupTerm(term);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test method for "CleanupTerm" for SearchNumbers.
        /// Expectation: Result should be as expected. 
        ///</summary>
        [TestMethod]
        public void CleanupTermForSearchNumbersTest()
        {
            //Arrange
            const string term = "DOCREF:SearchNumbers:JAR/2018/000001";
            const string expected = "JAR/2018/000001";

            //Act
            var actual = QueryTermUtility.CleanupTerm(term);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test method for "CleanupTerm" simple term.
        /// Expectation: Result should be as expected. 
        ///</summary>
        [TestMethod]
        public void CleanupTermWithSimpleTermTest()
        {
            //Arrange
            const string term = "Hoge Raad";
            const string expected = "Hoge Raad";

            //Act
            var actual = QueryTermUtility.CleanupTerm(term);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        #endregion
    }
}