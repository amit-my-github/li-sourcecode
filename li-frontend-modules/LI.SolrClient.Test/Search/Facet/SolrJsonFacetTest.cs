using LI.SolrClient.Query;
using LI.SolrClient.Search;
using LI.SolrClient.Search.Facet;
using LI.SolrClient.Search.Parameters;
using LI.SolrClient.Test.Common;
using LI.SolrClient.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace LI.SolrClient.Test.Search.Facet
{
    /// <summary>
    /// Solr json facet test class
    /// </summary>
    [TestClass]
    public class SolrJsonFacetTest : TestBase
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
        /// Scenario: Test SolrJsonFacet with terms
        /// Expectation: Result should match with expected data
        ///</summary>
        [TestMethod]
        public void SolrJsonFacetWithTermsTest()
        {
            //Arrange
            var param = new JsonTermsFacetParameters("Year")
            {
                Limit = -1,
                MinCount = 1,
                AllBuckets = true,
                Missing = false,
                NumberBuckets = true,
                Offset = 0,
                Prefix = "20",
                SortBy = "index",
                SortingDirection = SortingDirection.Asc,
                Domain = new JsonFacetDomainParameters()
            };
            param.Domain.ExcludedTags.Add("hf");
            const string expectedQuery = "{\"Year\":{\"type\":\"terms\",\"field\":\"Year\",\"limit\":-1,\"offset\":0,\"mincount\":1,\"missing\":false,\"numBuckets\":true,\"allBuckets\":true,\"prefix\":\"20\",\"sort\":{\"index\":\"asc\"},\"domain\":{\"excludeTags\":\"hf\"},\"facet\":{\"Month\":{\"type\":\"terms\",\"field\":\"Month\",\"limit\":-1,\"sort\":{\"index\":\"asc\"}}}}}";

            //Act
            var facet = new SolrJsonFacet("Year", JsonFacetType.Terms)
            {
                TermsFacetParameters = param,
                SubFacet = new SolrJsonFacet("Month", JsonFacetType.Terms)
                {
                    TermsFacetParameters = new JsonTermsFacetParameters("Month")
                    {
                        Limit = -1,
                        SortBy = "index",
                        SortingDirection = SortingDirection.Asc
                    }
                }
            };
            var queryParams = FacetSerializer.Serialize(facet);
            
            //Assert
            Assert.AreEqual(1, queryParams.Count);
            Assert.AreEqual(QueryStringParameter.JsonFacet, queryParams[0].Key);
            Assert.AreEqual(expectedQuery, queryParams[0].Value);
        }

        /// <summary>
        /// Scenario: Test SolrJsonFacet with function
        /// Expectation: Result should match with expected data
        ///</summary>
        [TestMethod]
        public void SolrJsonFacetWithFunctionTest()
        {
            //Arrange
            const string expectedQuery = "{\"UniqueUsers\":\"unique(UserID)\"}";

            //Act
            var facet = new SolrJsonFacet("UniqueUsers", JsonFacetType.Function)
            {
                SolrFunction = "unique(UserID)"
            };
            var queryParams = FacetSerializer.Serialize(facet);

            //Assert
            Assert.AreEqual(1, queryParams.Count);
            Assert.AreEqual(QueryStringParameter.JsonFacet, queryParams[0].Key);
            Assert.AreEqual(expectedQuery, queryParams[0].Value);
        }

        /// <summary>
        /// Scenario: Test SolrJsonFacet with query
        /// Expectation: Result should match with expected data
        ///</summary>
        [TestMethod]
        public void SolrJsonFacetWithQueryTest()
        {
            //Arrange
            const string expectedQuery = "{\"high_popularity\":{\"type\":\"query\",\"q\":\"UserID:[10 TO 100]\",\"domain\":{\"excludeTags\":\"hf1,hf2\"},\"facet\":{\"average_price\":\"avg(price)\"}}}";

            //Act
            var facet = new SolrJsonFacet("high_popularity", JsonFacetType.Query)
            {
                QueryFacetParameters = new JsonQueryFacetParameters(new SolrRangeQuery<int?>("UserID", 10, 100))
                {
                    Domain = new JsonFacetDomainParameters()
                },
                SubFacet = new SolrJsonFacet("average_price", JsonFacetType.Function)
                {
                    SolrFunction = "avg(price)"
                }
            };
            facet.QueryFacetParameters.Domain.ExcludedTags.Add("hf1");
            facet.QueryFacetParameters.Domain.ExcludedTags.Add("hf2");
            var queryParams = FacetSerializer.Serialize(facet);

            //Assert
            Assert.AreEqual(1, queryParams.Count);
            Assert.AreEqual(QueryStringParameter.JsonFacet, queryParams[0].Key);
            Assert.AreEqual(expectedQuery, queryParams[0].Value);
        }

        /// <summary>
        /// Scenario: Test SolrJsonFacet with range
        /// Expectation: Result should match with expected data
        ///</summary>
        [TestMethod]
        public void SolrJsonFacetWithRangeTest()
        {
            //Arrange
            const string expectedQuery = "{\"prices\":{\"type\":\"range\",\"field\":\"price\",\"start\":\"10\",\"end\":\"50\",\"gap\":2,\"mincount\":1,\"hardend\":true,\"domain\":{\"excludeTags\":\"hf\"},\"facet\":{\"average_price\":\"avg(price)\"}}}";

            //Act
            var facet = new SolrJsonFacet("prices", JsonFacetType.Range)
            {
                RangeFacetParameters = new JsonRangeFacetParameters("price", 10, 50, 2)
                {
                    MinCount = 1,
                    HardEnd = true,
                    Domain = new JsonFacetDomainParameters()
                },
                SubFacet = new SolrJsonFacet("average_price", JsonFacetType.Function)
                {
                    SolrFunction = "avg(price)"
                }
            };
            facet.RangeFacetParameters.Domain.ExcludedTags.Add("hf");
            var queryParams = FacetSerializer.Serialize(facet);

            //Assert
            Assert.AreEqual(1, queryParams.Count);
            Assert.AreEqual(QueryStringParameter.JsonFacet, queryParams[0].Key);
            Assert.AreEqual(expectedQuery, queryParams[0].Value);
        }

        #endregion
    }
}
