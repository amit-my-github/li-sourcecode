using LI.SolrClient.Core.DataType;
using LI.SolrClient.Query;
using LI.SolrClient.Search;
using LI.SolrClient.Search.Facet;
using LI.SolrClient.Test.Common;
using LI.SolrClient.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace LI.SolrClient.Test.Search.Facet
{
    /// <summary>
    /// Solr facet query test class
    /// </summary>
    [TestClass]
    public class SolrFacetQueryTest : TestBase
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
        /// Scenario: Test for SolrFacetQuery Constructor
        /// Expectation: facet.query generated with key
        ///</summary>
        [TestMethod]
        public void SolrFacetQueryConstructorTest()
        {
            //Arrange
            const string key = "PublicationDateYear_Group|1";
            var query = new SolrRangeQuery<SolrDate?>("DatePublication", new SolrDate(new DateTime(2010, 01, 01), true), null);
            const string expectedQuery = "{!key=\"PublicationDateYear_Group|1\"}DatePublication:[2010-01-01T00:00:00.000Z TO *]";
            
            //Act
            var facet = new SolrFacetQuery(query, key);
            var queryParams = FacetSerializer.Serialize(facet);

            //Assert
            Assert.AreEqual(1, queryParams.Count);
            Assert.AreEqual(QueryStringParameter.FacetQuery, queryParams[0].Key);
            Assert.AreEqual(expectedQuery, queryParams[0].Value);
        }

        /// <summary>
        /// Scenario: Test for SolrFacetQuery Constructor
        /// Expectation: facet.query generated with key
        ///</summary>
        [TestMethod]
        public void SolrFacetQueryConstructorWithTagTest()
        {
            //Arrange
            var documents = new[] { "145236", "145237" };
            var query = new SolrMultipleValueFieldQuery("ID", documents) { Operator = QueryOperator.Or };
            const string key = "SOURCE_COLLECTION|4803|LEGI-7348-Bookshelf";
            const string expectedQuery = "{!ex=fc key=\"SOURCE_COLLECTION|4803|LEGI-7348-Bookshelf\"}ID:(\"145236\" OR \"145237\")";

            //Act
            var facet = new SolrFacetQuery(query, key);
            facet.ExcludedTags.Add("fc");
            var queryParams = FacetSerializer.Serialize(facet);

            //Assert
            Assert.AreEqual(1, queryParams.Count);
            Assert.AreEqual(QueryStringParameter.FacetQuery, queryParams[0].Key);
            Assert.AreEqual(expectedQuery, queryParams[0].Value);
        }

        /// <summary>
        /// Scenario: Test for SolrFacetQuery Constructor without key
        /// Expectation: facet.query generated with key
        ///</summary>
        [TestMethod]
        public void SolrFacetQueryConstructorWithoutKeyTest()
        {
            //Arrange
            var query = new SolrRangeQuery<SolrDate?>("DatePublication", new SolrDate(new DateTime(2010, 01, 01), true), new SolrDate(new DateTime(2015, 12, 31), true));
            const string expectedQuery = "DatePublication:[2010-01-01T00:00:00.000Z TO 2015-12-31T00:00:00.000Z]";

            //Act
            var facet = new SolrFacetQuery(query, null);
            var queryParams = FacetSerializer.Serialize(facet);

            //Assert
            Assert.AreEqual(1, queryParams.Count);
            Assert.AreEqual(QueryStringParameter.FacetQuery, queryParams[0].Key);
            Assert.AreEqual(expectedQuery, queryParams[0].Value);
        }

        #endregion

    }
}
