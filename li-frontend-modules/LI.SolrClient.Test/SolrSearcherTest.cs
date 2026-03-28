using LI.SolrClient.Commands;
using LI.SolrClient.Configuration;
using LI.SolrClient.Core.DataType;
using LI.SolrClient.Query;
using LI.SolrClient.Query.FieldSerializers;
using LI.SolrClient.Query.QuerySerializers;
using LI.SolrClient.Results;
using LI.SolrClient.Results.JsonParser;
using LI.SolrClient.Schema;
using LI.SolrClient.Search;
using LI.SolrClient.Search.Facet;
using LI.SolrClient.Search.Facet.FacetSerializers;
using LI.SolrClient.Search.Parameters;
using LI.SolrClient.Test.Common;
using LI.SolrClient.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;

namespace LI.SolrClient.Test
{
    /// <summary>
    /// Solr searcher test class
    /// </summary>
    [TestClass]
    public class SolrSearcherTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The solr connection
        /// </summary>
        private Mock<ISolrConnection> _mockSolrSearchConnection;

        /// <summary>
        /// The mock solr schema connection
        /// </summary>
        private Mock<ISolrConnection> _mockSolrSchemaConnection;

        /// <summary>
        /// The configuration
        /// </summary>
        private SolrConfiguration _configuration;

        /// <summary>
        /// The query generator
        /// </summary>
        private IQueryGenerator _queryGenerator;

        /// <summary>
        /// The solr schema parser
        /// </summary>
        private ISolrSchemaParser _solrSchemaParser;

        /// <summary>
        /// The solr result parser
        /// </summary>
        private ISolrResultParser _solrResultParser;

        /// <summary>
        /// The solr query executor
        /// </summary>
        private ISolrQueryExecutor _solrQueryExecutor;

        /// <summary>
        /// The query serializer
        /// </summary>
        private ISolrQuerySerializer _querySerializer;

        /// <summary>
        /// The target
        /// </summary>
        private ISolrSearcher _target;

        #endregion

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
            _mockSolrSearchConnection = new Mock<ISolrConnection>();
            _mockSolrSchemaConnection = new Mock<ISolrConnection>();
            _querySerializer = new DefaultQuerySerializer(new DefaultFieldSerializer());
            _queryGenerator = new QueryGenerator(_querySerializer, new DefaultFacetSerializer(_querySerializer, new DefaultFieldSerializer()));
            _solrResultParser = new JsonSolrResultParser(new DefaultResponseParser());
            _mockSolrSchemaConnection.Setup(x => x.GetContent(It.IsAny<ConnectionData>())).Returns(TestResourceHelper.GetData("schema_search.json"));
            _solrSchemaParser = new SolrSchemaParser(_mockSolrSchemaConnection.Object);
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
        /// Scenario: Test for Search with null configuration
        /// Expectation: Method must throw exception
        ///</summary>
        [TestMethod]
        [ExpectedException(typeof(ArgumentNullException))]
        public void SearchNullConfigurationTest()
        {
            //Arrange
            _mockSolrSearchConnection.Setup(x => x.PostToGetContent(It.IsAny<ConnectionData>(), It.IsAny<string>())).Returns(TestResourceHelper.GetData("search_index_result.json"));
            _solrQueryExecutor = new SolrQueryExecutor(_queryGenerator, _mockSolrSearchConnection.Object, _solrSchemaParser, _solrResultParser);
            
            //Act
            _target = new SolrSearcher(_solrQueryExecutor, _solrSchemaParser);
            _target.Search(null, new QueryBuilder(SolrQuery.All));
        }

        /// <summary>
        /// Scenario: Test for Search with null QueryBuilder
        /// Expectation: Method must throw exception
        ///</summary>
        [TestMethod]
        [ExpectedException(typeof(ArgumentNullException))]
        public void SearchNullQueryBuilderTest()
        {
            //Arrange
            _configuration = new SolrConfiguration("http://192.168.0.1:8080/solr/TST_Default_Master", 5000);
            _mockSolrSearchConnection.Setup(x => x.PostToGetContent(It.IsAny<ConnectionData>(), It.IsAny<string>())).Returns(TestResourceHelper.GetData("search_index_result.json"));
            _solrQueryExecutor = new SolrQueryExecutor(_queryGenerator, _mockSolrSearchConnection.Object, _solrSchemaParser, _solrResultParser);
            
            //Act
            _target = new SolrSearcher(_solrQueryExecutor, _solrSchemaParser);
            _target.Search(_configuration, null);
        }

        /// <summary>
        /// Scenario: Test for Search method
        /// Expectation: Result should match with expected data
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void SearchTest()
        {
            //Arrange
            _configuration = new SolrConfiguration("http://192.168.0.1:8080/solr/TST_Default_Master", 5000);
            _mockSolrSearchConnection.Setup(x => x.PostToGetContent(It.IsAny<ConnectionData>(), It.IsAny<string>())).Returns(TestResourceHelper.GetData("search_index_result.json"));
            _solrQueryExecutor = new SolrQueryExecutor(_queryGenerator, _mockSolrSearchConnection.Object, _solrSchemaParser, _solrResultParser);

            var query = new QueryBuilder(SolrQuery.All)
            {
                RequestHandler = "LI",
                Start = 0,
                Rows = 20,
                OrderBy = new[] {new SortOrder("score", SortingDirection.Desc)},
                Facet = new FacetParameters
                {
                    Facets = new ISolrFacet[]
                    {
                        new SolrFacetField("Jurisdiction_HF"),
                        new SolrFacetField("Source"),
                        new SolrFacetQuery(new SolrRangeQuery<SolrDate?>("DatePublication", new SolrDate(new DateTime(1990, 01, 01), true), new SolrDate(new DateTime(1999, 12, 31), true)), "PublicationDateYear_Group|1"),
                        new SolrFacetQuery(new SolrRangeQuery<SolrDate?>("DatePublication", new SolrDate(new DateTime(2000, 01, 01), true), new SolrDate(new DateTime(2009, 12, 31), true)), "PublicationDateYear_Group|2"),
                        new SolrFacetQuery(new SolrRangeQuery<SolrDate?>("DatePublication", new SolrDate(new DateTime(2010, 01, 01), true), null), "PublicationDateYear_Group|3")
                    }
                }
            };

            //Act
            _target = new SolrSearcher(_solrQueryExecutor, _solrSchemaParser);
            var actual = _target.Search(_configuration, query);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Header);
            Assert.AreEqual(0, actual.Header.Status);
            Assert.AreEqual(81, actual.Header.QueryTime);
            Assert.AreEqual(2601634, actual.NumberFound);
        }

        /// <summary>
        /// Scenario: Test for GetSchema with null configuration
        /// Expectation: Method must throw exception
        ///</summary>
        [TestMethod]
        [ExpectedException(typeof(ArgumentNullException))]
        public void GetSchemaNullConfigurationTest()
        {
            //Arrange
            _mockSolrSearchConnection.Setup(x => x.PostToGetContent(It.IsAny<ConnectionData>(), It.IsAny<string>())).Returns(TestResourceHelper.GetData("search_index_result.json"));
            _solrQueryExecutor = new SolrQueryExecutor(_queryGenerator, _mockSolrSearchConnection.Object, _solrSchemaParser, _solrResultParser);
            
            //Act
            _target = new SolrSearcher(_solrQueryExecutor, _solrSchemaParser);
            _target.GetSchema(null);
        }

        /// <summary>
        /// Scenario: Test for GetSchema method
        /// Expectation: Result should match with expected data
        ///</summary>
        [TestMethod]
        public void GetSchemaTest()
        {
            //Arrange
            _configuration = new SolrConfiguration("http://192.168.0.1:8080/solr/TST_Default_Master", 5000);
            _solrQueryExecutor = new SolrQueryExecutor(_queryGenerator, _mockSolrSearchConnection.Object, _solrSchemaParser, _solrResultParser);
           
            //Act
            _target = new SolrSearcher(_solrQueryExecutor, _solrSchemaParser);
            var actual = _target.GetSchema(_configuration);

            //Assert
            Assert.IsNotNull(actual);
        }

        #endregion
    }
}
