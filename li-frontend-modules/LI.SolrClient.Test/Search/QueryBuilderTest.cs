using LI.SolrClient.Query;
using LI.SolrClient.Search;
using LI.SolrClient.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace LI.SolrClient.Test.Search
{
    /// <summary>
    /// Query builder test class
    /// </summary>
    [TestClass]
    public class QueryBuilderTest : TestBase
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
        /// Scenario: Test for QueryBuilder Constructor
        /// Expectation: Object constructed without error
        ///</summary>
        [TestMethod]
        public void QueryBuilderConstructorTest()
        {
            //Arrange
            ISolrQuery query = new SolrHasValueQuery("ID");

            //Act
            var builder = new QueryBuilder(query);

            //Assert
            Assert.IsNotNull(builder);
            Assert.IsNotNull(builder.Query);
        }

        /// <summary>
        /// Scenario: Test for QueryBuilder Constructor with null query
        /// Expectation: Object constructed without error
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA1806:DoNotIgnoreMethodResults", MessageId = "LI.SolrClient.Search.QueryBuilder")]
        [TestMethod]
        [ExpectedException(typeof(ArgumentNullException))]
        public void QueryBuilderConstructorNullTest()
        {
            //Act            
            _ = new QueryBuilder(null);
        }

        #endregion
    }
}
