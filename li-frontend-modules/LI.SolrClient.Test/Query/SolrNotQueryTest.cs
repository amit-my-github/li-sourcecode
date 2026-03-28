using LI.SolrClient.Query;
using LI.SolrClient.Test.Common;
using LI.SolrClient.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace LI.SolrClient.Test.Query
{
    /// <summary>
    /// Solr not query test class
    /// </summary>
    [TestClass]
    public class SolrNotQueryTest : TestBase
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
        /// Scenario: Test for SolrNotQuery Constructor with RawSolrQuery type query
        /// Expectation: Serialize query must match expected query
        ///</summary>
        [TestMethod]
        public void SolrNotQueryConstructorRawSolrQueryTest()
        {
            //Arrange
            const string rawQuery = "ID:22423535";
            const string expectedQuery = "NOT ID:22423535";

            //Act
            var query = new SolrQuery(rawQuery);
            var notQuery = new SolrNotQuery(query);
            var actual = QuerySerializer.Serialize(notQuery);

            //Assert
            Assert.AreEqual(expectedQuery, actual);
        }

        /// <summary>
        /// Scenario: Test for SolrNotQuery Constructor with SolrFieldQuery type query
        /// Expectation: Serialize query must match expected query
        ///</summary>
        [TestMethod]
        public void SolrNotQueryConstructorWithSolrFieldQueryTest()
        {
            //Arrange
            const string fieldField = "Text_Text_2";
            const string fieldValue = "Asser (ad) Algemeen deel**";
            const string expectedQuery = "NOT Text_Text_2:(\"Asser \\(ad\\) Algemeen deel\\*\\*\")";

            //Act
            var query = new SolrFieldQuery(fieldField, fieldValue);
            var notQuery = new SolrNotQuery(query);
            var actual = QuerySerializer.Serialize(notQuery);

            //Assert
            Assert.AreEqual(expectedQuery, actual);
        }

        /// <summary>
        /// Scenario: Test for SolrNotQuery Constructor with SolrHasValueQuery type query
        /// Expectation: Serialize query must match expected query
        ///</summary>
        [TestMethod]
        public void SolrNotQueryConstructorWithSolrHasValueQueryTest()
        {
            //Arrange
            const string fieldField = "ID";
            const string expectedQuery = "NOT ID:[* TO *]";

            //Act
            var notQuery = new SolrNotQuery(new SolrHasValueQuery(fieldField));
            var actual = QuerySerializer.Serialize(notQuery);

            //Assert
            Assert.AreEqual(expectedQuery, actual);
        }

        #endregion
    }
}
