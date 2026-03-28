using LI.SolrClient.Query;
using LI.SolrClient.Test.Common;
using LI.SolrClient.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace LI.SolrClient.Test.Query
{
    /// <summary>
    /// Solr query boost test class
    /// </summary>
    [TestClass]
    public class SolrQueryBoostTest : TestBase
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
        /// Scenario: Test for SolrQueryBoost Constructor with SolrFieldQuery type query
        /// Expectation: Serialize query must match expected query
        ///</summary>
        [TestMethod]
        public void SolrQueryBoostConstructorTest()
        {
            //Arrange
            ISolrQuery query = new SolrFieldQuery("Title_Text", "recht");
            const double factor = 1.2;
            const string expectedQuery = "(Title_Text:(\"recht\"))^1.2";

            //Act
            var resultQuery = new SolrQueryBoost(query, factor);
            var actual = QuerySerializer.Serialize(resultQuery);

            //Assert
            Assert.AreEqual(expectedQuery, actual);
        }

        #endregion
    }
}
