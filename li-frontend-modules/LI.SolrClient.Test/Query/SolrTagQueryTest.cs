using LI.SolrClient.Query;
using LI.SolrClient.Test.Common;
using LI.SolrClient.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;

namespace LI.SolrClient.Test.Query
{
    /// <summary>
    /// Solr tag query test class
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class SolrTagQueryTest : TestBase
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
        /// Scenario: Test for SolrTagQuery Constructor
        /// Expectation: Serialize query must match expected query
        ///</summary>
        [TestMethod]
        public void SolrTagQueryConstructorTest()
        {
            //Arrange
            ISolrQuery query = new SolrFieldQuery("Source", "AB");
            var tags = new List<string> {"hf"};
            const string expectedQuery = "{!tag=hf}Source:(\"AB\")";

            //Act
            var tagQuery = new SolrTagQuery(query, tags);
            var actual = QuerySerializer.Serialize(tagQuery);

            //Assert
            Assert.AreEqual(expectedQuery, actual);
        }

        #endregion
    }
}
