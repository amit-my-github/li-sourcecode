using LI.SolrClient.Query;
using LI.SolrClient.Test.Common;
using LI.SolrClient.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace LI.SolrClient.Test.Query
{
    /// <summary>
    /// Solr no cache query test class
    /// </summary>
    [TestClass]
    public class SolrNoCacheQueryTest : TestBase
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
        /// Scenario: Test for SolrNoCacheQuery Constructor
        /// Expectation: Serialize query must match expected query
        ///</summary>
        [TestMethod]
        public void SolrNoCacheQueryConstructorTest()
        {
            //Arrange
            ISolrQuery query = new SolrFieldQuery("ID", "24542445");
            const string expectedQuery = "{!cache=false}ID:(\"24542445\")";

            //Act
            var target = new SolrNoCacheQuery(query);
            var actual = QuerySerializer.Serialize(target);

            //Assert
            Assert.AreEqual(expectedQuery, actual);
        }

        #endregion
    }
}
