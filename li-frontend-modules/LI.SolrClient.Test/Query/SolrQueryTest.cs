using LI.SolrClient.Query;
using LI.SolrClient.Test.Common;
using LI.SolrClient.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace LI.SolrClient.Test.Query
{
    /// <summary>
    /// Solr query test class
    /// </summary>
    [TestClass]
    public class SolrQueryTest : TestBase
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

        #region Test methods

        /// <summary>
        /// Scenario: Test for SolrQuery Constructor with Empty string
        /// Expectation: Serialize query must match expected query
        ///</summary>
        [TestMethod]
        public void SolrQueryConstructorEmptyStringTest()
        {
            //Arrange
            string rawQuery = string.Empty;
            string expectedQuery = string.Empty;

            //Act
            var query = new SolrQuery(rawQuery);
            var actual = QuerySerializer.Serialize(query);

            //Assert
            Assert.AreEqual(expectedQuery, actual);
        }

        /// <summary>
        /// Scenario: Test for SolrQuery Constructor with Empty string
        /// Expectation: Serialize query must match expected query
        ///</summary>
        [TestMethod]
        public void SolrQueryConstructorWithRawQueryTest()
        {
            //Arrange
            const string rawQuery = "Url:http*";
            const string expectedQuery = "Url:http*";

            //Act
            var query = new SolrQuery(rawQuery);
            var actual = QuerySerializer.Serialize(query);

            //Assert
            Assert.AreEqual(expectedQuery, actual);
        }

        /// <summary>
        /// Scenario: Test for All SolrQuery
        /// Expectation: Serialize query must match expected query
        ///</summary>
        [TestMethod]
        public void AllSolrQueryTest()
        {
            //Arrange
            const string expectedQuery = "*:*";

            //Act
            var query = SolrQuery.All;
            var actual = QuerySerializer.Serialize(query);

            //Assert
            Assert.AreEqual(expectedQuery, actual);
        }

        #endregion
    }
}
