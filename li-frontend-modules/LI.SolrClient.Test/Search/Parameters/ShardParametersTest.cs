using LI.Core.Extensions;
using LI.SolrClient.Search;
using LI.SolrClient.Search.Parameters;
using LI.SolrClient.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;

namespace LI.SolrClient.Test.Search.Parameters
{
    /// <summary>
    /// Shard parameters test class
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class ShardParametersTest : TestBase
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
        /// Scenario: Test shard parameters to string method with default separator
        /// Expectation: Result should match the expectation.
        ///</summary>
        [TestMethod]

        public void CreateShardParameterObjectTest()
        {
            //Act
            var actual = new ShardParameters();
            actual.Shards.AddRange(new List<string> { "fe-solr-t01:8983/solr/Legal ", "fe-solr-t02:8983/solr/Legal ", " fe-solr-t03:8983/solr/Legal " });

            //Arrange
            Assert.IsNotNull(actual);
            Assert.AreEqual(ShardSeparator.Combine, actual.Separator);
            Assert.IsNotNull(actual.Shards);
            Assert.AreEqual(3, actual.Shards.Count);
            Assert.AreEqual("fe-solr-t01:8983/solr/Legal,fe-solr-t02:8983/solr/Legal,fe-solr-t03:8983/solr/Legal", actual.ToString());
        }

        /// <summary>
        /// Scenario: Test shard parameters to string method with specific separator
        /// Expectation: Result should match the expectation.
        ///</summary>
        [TestMethod]

        public void CreateShardParameterObjectWithSpecificSeparatorTest()
        {
            //Act
            var actual = new ShardParameters(ShardSeparator.LoadBalance);
            actual.Shards.AddRange(SolrCloudNodes);

            //Arrange
            Assert.IsNotNull(actual);
            Assert.AreEqual(ShardSeparator.LoadBalance, actual.Separator);
            Assert.IsNotNull(actual.Shards);
            Assert.AreEqual(3, actual.Shards.Count);
            Assert.AreEqual("fe-solr-t01:8983/solr/Legal|fe-solr-t02:8983/solr/Legal|fe-solr-t03:8983/solr/Legal", actual.ToString());
        }

        /// <summary>
        /// Scenario: Test shard parameters to string method with specific separator
        /// Expectation: Result should match the expectation.
        ///</summary>
        [TestMethod]

        public void CreateShardParameterObjectWithShardsTest()
        {
            //Act
            var actual = new ShardParameters(ShardSeparator.LoadBalance, SolrCloudNodes);

            //Arrange
            Assert.IsNotNull(actual);
            Assert.AreEqual(ShardSeparator.LoadBalance, actual.Separator);
            Assert.IsNotNull(actual.Shards);
            Assert.AreEqual(3, actual.Shards.Count);
            Assert.AreEqual("fe-solr-t01:8983/solr/Legal|fe-solr-t02:8983/solr/Legal|fe-solr-t03:8983/solr/Legal", actual.ToString());
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the solr cloud nodes.
        /// </summary>
        /// <value>
        /// The solr cloud nodes.
        /// </value>
        private static ICollection<string> SolrCloudNodes => new List<string> { "fe-solr-t01:8983/solr/Legal", "fe-solr-t02:8983/solr/Legal", "fe-solr-t03:8983/solr/Legal" };

        #endregion

    }
}
