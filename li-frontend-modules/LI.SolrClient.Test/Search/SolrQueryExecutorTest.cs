using LI.SolrClient.Commands;
using LI.SolrClient.Configuration;
using LI.SolrClient.Core.DataType;
using LI.SolrClient.Exceptions;
using LI.SolrClient.Extensions;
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
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace LI.SolrClient.Test.Search
{
    /// <summary>
    /// Solr query executor test class
    /// </summary>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
    [TestClass]
    public class SolrQueryExecutorTest : TestBase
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
        /// The target
        /// </summary>
        private ISolrQueryExecutor _target;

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
            var querySerializer = new DefaultQuerySerializer(new DefaultFieldSerializer());
            _queryGenerator = new QueryGenerator(querySerializer, new DefaultFacetSerializer(querySerializer, new DefaultFieldSerializer()));
            _solrResultParser = new JsonSolrResultParser(new DefaultResponseParser());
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
        /// Scenario: Test for simple search
        /// Expectation: Result should match with expected data
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void ExecuteSimpleSearchTest()
        {
            //Arrange
            _configuration = new SolrConfiguration("http://192.168.0.1:8080/solr/TST_Default_Master", 5000);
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
            query.SolrCustomFields.Add(SolrField.CreateField("[topresult]", SolrBaseFieldType.BoolField, false));
            _mockSolrSchemaConnection.Setup(x => x.GetContent(It.IsAny<ConnectionData>())).Returns(TestResourceHelper.GetData("schema_search.json"));
            _solrSchemaParser = new SolrSchemaParser(_mockSolrSchemaConnection.Object);
            _mockSolrSearchConnection.Setup(x => x.PostToGetContent(It.IsAny<ConnectionData>(), It.IsAny<string>())).Returns(TestResourceHelper.GetData("search_index_result.json"));

            //Act
            _target = new SolrQueryExecutor(_queryGenerator, _mockSolrSearchConnection.Object, _solrSchemaParser, _solrResultParser);
            var actual = _target.Execute(query, _configuration);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Header);
            Assert.AreEqual(0, actual.Header.Status);
            Assert.AreEqual(81, actual.Header.QueryTime);
            Assert.AreEqual("{\"status\":0,\"QTime\":81}", actual.Header.RawOutput);
            Assert.AreEqual(2601634, actual.NumberFound);
            Assert.AreEqual(1, actual.MaxScore);
            Assert.AreEqual(20, actual.Documents.Count);
            Assert.AreEqual(14, actual.Documents[0].Fields.Count);
            Assert.AreEqual(true, actual.Documents[0].HasField("ID"));
            Assert.AreEqual(new DateTime(2001, 11,05) , actual.Documents[0].GetValue<DateTime?>("DatePublication")?.ToUniversalTime());
            Assert.AreEqual(null, actual.Documents[0].GetValue<string[]>("TopConcepts_DocRef"));
            Assert.AreEqual(true, actual.Documents[0].GetValue<bool?>("[topresult]"));
            Assert.AreEqual(3, actual.FacetQueries.Count);
            Assert.AreEqual(264170, actual.FacetQueries["PublicationDateYear_Group|1"]);
            Assert.AreEqual(2, actual.FacetFields.Count);
            Assert.AreEqual(3, actual.FacetFields["Jurisdiction_HF"].Count);
            Assert.AreEqual("0|010_Nederland", actual.FacetFields["Jurisdiction_HF"].First().Key);
            Assert.AreEqual(640259, actual.FacetFields["Jurisdiction_HF"].First().Value);
            Assert.AreEqual(2, actual.FacetFields["Source"].Count);
            Assert.AreEqual("AB", actual.FacetFields["Source"].First().Key);
            Assert.AreEqual(286117, actual.FacetFields["Source"].First().Value);
        }

        /// <summary>
        /// Scenario: Test for pivot search
        /// Expectation: Result should match with expected data
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void ExecutePivotSearchTest()
        {
            //Arrange
            _configuration = new SolrConfiguration("http://192.168.0.1:8080/solr/TST_Logging_Master", 5000);
            var query = new QueryBuilder(SolrQuery.All)
            {
                Rows = 0,
                Facet = new FacetParameters
                {
                    Facets = new ISolrFacet[]
                                {
                                    new SolrFacetPivot
                                        {
                                            Fields = new List<PivotFieldCollection>
                                                {
                                                    new PivotFieldCollection("Year","Quarter","Month","Week"),
                                                    new PivotFieldCollection("Year","Quarter")
                                                },
                                            MinCount = 1
                                        }
                                },
                    MinCount = 1,
                    Limit = -1
                },
                FilterQueries = new ISolrQuery[]
                    {
                        new SolrHasValueQuery("Year"), 
                        new SolrHasValueQuery("Publisher_Search"), 
                        new SolrHasValueQuery("DocumentSource_Search")
                    }
            };
            _mockSolrSchemaConnection.Setup(x => x.GetContent(It.IsAny<ConnectionData>())).Returns(TestResourceHelper.GetData("schema_logging.json"));
            _solrSchemaParser = new SolrSchemaParser(_mockSolrSchemaConnection.Object);
            _mockSolrSearchConnection.Setup(x => x.PostToGetContent(It.IsAny<ConnectionData>(), It.IsAny<string>())).Returns(TestResourceHelper.GetData("search_result_pivot.json"));

            //Act
            _target = new SolrQueryExecutor(_queryGenerator, _mockSolrSearchConnection.Object, _solrSchemaParser, _solrResultParser);
            var actual = _target.Execute(query, _configuration);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Header);
            Assert.AreEqual(0, actual.Header.Status);
            Assert.AreEqual(36, actual.Header.QueryTime);
            Assert.AreEqual(28220, actual.NumberFound);
            Assert.AreEqual(null, actual.MaxScore);
            Assert.AreEqual(null, actual.Documents);
            Assert.IsNotNull(actual.FacetQueries);
            Assert.AreEqual(0, actual.FacetQueries.Count);
            Assert.AreEqual(0, actual.FacetFields.Count);
            Assert.AreEqual(2, actual.FacetPivots.Count);
            Assert.AreEqual(10, actual.FacetPivots["Year,Quarter,Month,Week"].Count);
            Assert.AreEqual(10, actual.FacetPivots["Year,Quarter"].Count);
            Assert.AreEqual("Year", actual.FacetPivots["Year,Quarter,Month,Week"][0].Field);
            Assert.AreEqual(1, actual.FacetPivots["Year,Quarter,Month,Week"][0].ChildPivots.Count);
            Assert.AreEqual("Quarter", actual.FacetPivots["Year,Quarter,Month,Week"][0].ChildPivots[0].Field);
            Assert.AreEqual(1, actual.FacetPivots["Year,Quarter,Month,Week"][0].ChildPivots[0].ChildPivots.Count);
            Assert.AreEqual("Month", actual.FacetPivots["Year,Quarter,Month,Week"][0].ChildPivots[0].ChildPivots[0].Field);
            Assert.AreEqual(2, actual.FacetPivots["Year,Quarter,Month,Week"][0].ChildPivots[0].ChildPivots[0].ChildPivots.Count);
        }

        /// <summary>
        /// Scenario: Test for search with facet prefix
        /// Expectation: Result should match with expected data
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void ExecuteSearchFacetPrefixTest()
        {
            //Arrange
            _configuration = new SolrConfiguration("http://192.168.0.1:8080/solr/TST_Default_Master", 5000);
            var query = new QueryBuilder(SolrQuery.All)
            {
                Rows = 0,
                Facet = new FacetParameters
                {
                    Facets = new ISolrFacet[]
                                {
                                    new SolrFacetField("Source_HF")
                                        {
                                            Prefix = new List<string>{"0"}
                                        }
                                },
                    MinCount = 1,
                    Sort = FacetSortOrder.Index
                }
            };
            _mockSolrSchemaConnection.Setup(x => x.GetContent(It.IsAny<ConnectionData>())).Returns(TestResourceHelper.GetData("schema_search.json"));
            _solrSchemaParser = new SolrSchemaParser(_mockSolrSchemaConnection.Object);
            _mockSolrSearchConnection.Setup(x => x.PostToGetContent(It.IsAny<ConnectionData>(), It.IsAny<string>())).Returns(TestResourceHelper.GetData("search_result_facet_prefix.json"));

            //Act
            _target = new SolrQueryExecutor(_queryGenerator, _mockSolrSearchConnection.Object, _solrSchemaParser, _solrResultParser);
            var actual = _target.Execute(query, _configuration);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Header);
            Assert.AreEqual(0, actual.Header.Status);
            Assert.AreEqual(40, actual.Header.QueryTime);
            Assert.AreEqual(2601670, actual.NumberFound);
            Assert.AreEqual(null, actual.Documents);
            Assert.IsNotNull(actual.FacetQueries);
            Assert.AreEqual(0, actual.FacetQueries.Count);
            Assert.AreEqual(0, actual.FacetPivots.Count);
            Assert.AreEqual(1, actual.FacetFields.Count);
            Assert.AreEqual(5, actual.FacetFields["Source_HF"].Count);
        }

        /// <summary>
        /// Scenario: Test for search with grouping and simple format
        /// Expectation: Result should match with expected data
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void ExecuteSearchWithGroupingAndSimpleFormatTest()
        {
            //Arrange
            _configuration = new SolrConfiguration("http://192.168.0.1:8080/solr/DEV_Awarenessbox", 5000);
            var query = new QueryBuilder(new SolrRangeQuery<SolrDate?>("TimeSent", new SolrDate(new DateTime(2014, 11, 11, 4, 31, 54, 326)), null))
            {
                Fields = new[] { "UserId", "AwarenessId", "ViewId" },
                FilterQueries = new ISolrQuery[]
                    {
                        new SolrHasValueQuery("ViewId")
                    },
                Grouping = new GroupingParameters
                    {
                        Fields = new[] { "UserId", "AwarenessId" },
                        Limit = 10,
                        OrderBy = new List<SortOrder>
                            {
                                new SortOrder("TimeSent", SortingDirection.Desc)
                            },
                        Ngroups = true,
                        Format = GroupingFormat.Simple
                    }
            };
            _mockSolrSchemaConnection.Setup(x => x.GetContent(It.IsAny<ConnectionData>())).Returns(TestResourceHelper.GetData("schema_awarenessBox.json"));
            _solrSchemaParser = new SolrSchemaParser(_mockSolrSchemaConnection.Object);
            _mockSolrSearchConnection.Setup(x => x.PostToGetContent(It.IsAny<ConnectionData>(), It.IsAny<string>())).Returns(TestResourceHelper.GetData("search_result_grouping_simple.json"));

            //Act
            _target = new SolrQueryExecutor(_queryGenerator, _mockSolrSearchConnection.Object, _solrSchemaParser, _solrResultParser);
            var actual = _target.Execute(query, _configuration);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Header);
            Assert.AreEqual(0, actual.Header.Status);
            Assert.AreEqual(98, actual.Header.QueryTime);
            Assert.AreEqual(null, actual.Documents);
            Assert.AreEqual(null, actual.FacetQueries);
            Assert.AreEqual(null, actual.FacetPivots);
            Assert.AreEqual(null, actual.FacetFields);
            Assert.AreEqual(2, actual.GroupedResults.Count);
            Assert.IsNotNull(actual.GroupedResults["UserId"].FlatResult);
            Assert.AreEqual(207206, actual.GroupedResults["UserId"].Matches);
            Assert.AreEqual(98, actual.GroupedResults["UserId"].Ngroups);
            Assert.IsNotNull(actual.GroupedResults["AwarenessId"].FlatResult);
            Assert.AreEqual(207206, actual.GroupedResults["AwarenessId"].Matches);
            Assert.AreEqual(500, actual.GroupedResults["AwarenessId"].Ngroups);
        }

        /// <summary>
        /// Scenario: Test for search with grouping
        /// Expectation: Result should match with expected data
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void ExecuteSearchWithGroupingTest()
        {
            //Arrange
            _configuration = new SolrConfiguration("http://192.168.0.1:8080/solr/DEV_Awarenessbox", 5000);
            var query = new QueryBuilder(new SolrRangeQuery<SolrDate?>("TimeSent", new SolrDate(new DateTime(2014, 11, 11, 4, 31, 54, 326)), null))
            {
                Fields = new[] { "UserId", "AwarenessId", "ViewId" },
                FilterQueries = new ISolrQuery[]
                    {
                        new SolrHasValueQuery("ViewId")
                    },
                Grouping = new GroupingParameters
                {
                    Fields = new[] { "UserId", "AwarenessId" },
                    Limit = 10,
                    OrderBy = new List<SortOrder>
                            {
                                new SortOrder("TimeSent", SortingDirection.Desc)
                            },
                    Ngroups = true
                }
            };
            _mockSolrSchemaConnection.Setup(x => x.GetContent(It.IsAny<ConnectionData>())).Returns(TestResourceHelper.GetData("schema_awarenessBox.json"));
            _solrSchemaParser = new SolrSchemaParser(_mockSolrSchemaConnection.Object);
            _mockSolrSearchConnection.Setup(x => x.PostToGetContent(It.IsAny<ConnectionData>(), It.IsAny<string>())).Returns(TestResourceHelper.GetData("search_result_grouping.json"));

            //Act
            _target = new SolrQueryExecutor(_queryGenerator, _mockSolrSearchConnection.Object, _solrSchemaParser, _solrResultParser);
            var actual = _target.Execute(query, _configuration);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Header);
            Assert.AreEqual(0, actual.Header.Status);
            Assert.AreEqual(108, actual.Header.QueryTime);
            Assert.AreEqual(null, actual.Documents);
            Assert.AreEqual(null, actual.FacetQueries);
            Assert.AreEqual(null, actual.FacetPivots);
            Assert.AreEqual(null, actual.FacetFields);
            Assert.AreEqual(2, actual.GroupedResults.Count);
            Assert.AreEqual(10, actual.GroupedResults["UserId"].Groups.Count);
            Assert.AreEqual(207206, actual.GroupedResults["UserId"].Matches);
            Assert.AreEqual(98, actual.GroupedResults["UserId"].Ngroups);
            Assert.AreEqual(10, actual.GroupedResults["AwarenessId"].Groups.Count);
            Assert.AreEqual(207206, actual.GroupedResults["AwarenessId"].Matches);
            Assert.AreEqual(500, actual.GroupedResults["AwarenessId"].Ngroups);
        }

        /// <summary>
        /// Scenario: Test for search with debug ON
        /// Expectation: Result should match with expected data
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void ExecuteSearchWithDebugTest()
        {
            //Arrange
            _configuration = new SolrConfiguration("http://192.168.0.115:8080/solr/TST_Default_Master", 5000);
            var query = new QueryBuilder(new SolrFieldQuery("Title_Text", "recht*") { Quoted = false } && new SolrHasValueQuery("DateEnactment"))
            {
                Rows = 10,
                FilterQueries = new ISolrQuery[]
                    {
                        new SolrFieldQuery("ID", "42252522").Not(),
                        new SolrFieldQuery("AccessCode", "AA").Not()
                    },
                ExtraParams = new[]
                    {
                        new KeyValuePair<string, string>("debugQuery","true") 
                    }

            };
            _mockSolrSchemaConnection.Setup(x => x.GetContent(It.IsAny<ConnectionData>())).Returns(TestResourceHelper.GetData("schema_search.json"));
            _solrSchemaParser = new SolrSchemaParser(_mockSolrSchemaConnection.Object);
            _mockSolrSearchConnection.Setup(x => x.PostToGetContent(It.IsAny<ConnectionData>(), It.IsAny<string>())).Returns(TestResourceHelper.GetData("search_result_debug.json"));

            //Act
            _target = new SolrQueryExecutor(_queryGenerator, _mockSolrSearchConnection.Object, _solrSchemaParser, _solrResultParser);
            var actual = _target.Execute(query, _configuration);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Header);
            Assert.AreEqual(0, actual.Header.Status);
            Assert.AreEqual(558, actual.Header.QueryTime);
            Assert.AreEqual("+Title_Text:recht* +DateEnactment:[* TO *]", actual.Debug.ParsedQuery);
            Assert.AreEqual(2, actual.Debug.FilterQueries.Count);
            Assert.AreEqual(2, actual.Debug.ParsedFilterQueries.Count);
        }

        /// <summary>
        /// Scenario: Test for search with empty json result
        /// Expectation: Result should match with expected data
        ///</summary>
        [TestMethod]
        public void ExecuteSearchWithEmptyJsonResultTest()
        {
            //Arrange
            _configuration = new SolrConfiguration("http://192.168.0.115:8080/solr/TST_Default_Master", 5000);
            var query = new QueryBuilder(new SolrFieldQuery("Title_Text", "recht*"))
            {
                Rows = 10
            };
            _mockSolrSchemaConnection.Setup(x => x.GetContent(It.IsAny<ConnectionData>())).Returns(TestResourceHelper.GetData("schema_search.json"));
            _solrSchemaParser = new SolrSchemaParser(_mockSolrSchemaConnection.Object);
            _mockSolrSearchConnection.Setup(x => x.PostToGetContent(It.IsAny<ConnectionData>(), It.IsAny<string>())).Returns(string.Empty);

            //Act
            _target = new SolrQueryExecutor(_queryGenerator, _mockSolrSearchConnection.Object, _solrSchemaParser, _solrResultParser);
            var actual = _target.Execute(query, _configuration);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test for search with no header
        /// Expectation: Result should match with expected data
        ///</summary>
        [TestMethod]
        public void ExecuteSearchWithNoHeaderTest()
        {
            //Arrange
            _configuration = new SolrConfiguration("http://192.168.0.115:8080/solr/TST_Default_Master", 5000);
            var query = new QueryBuilder(new SolrFieldQuery("Title_Text", "recht*"))
            {
                Rows = 10
            };
            _mockSolrSchemaConnection.Setup(x => x.GetContent(It.IsAny<ConnectionData>())).Returns(TestResourceHelper.GetData("schema_search.json"));
            _solrSchemaParser = new SolrSchemaParser(_mockSolrSchemaConnection.Object);
            _mockSolrSearchConnection.Setup(x => x.PostToGetContent(It.IsAny<ConnectionData>(), It.IsAny<string>())).Returns(TestResourceHelper.GetData("search_result_blank.json"));

            //Act
            _target = new SolrQueryExecutor(_queryGenerator, _mockSolrSearchConnection.Object, _solrSchemaParser, _solrResultParser);
            var actual = _target.Execute(query, _configuration);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNull(actual.Header);
        }

        /// <summary>
        /// Scenario: Test for search date type 
        /// Expectation: Result should match with expected data
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void ExecuteSearchForDateTypeCheckTest()
        {
            //Arrange
            _configuration = new SolrConfiguration("http://192.168.0.1:8080/solr/TST_Default_Master", 5000);
            var query = new QueryBuilder(SolrQuery.All)
            {
                Fields = new [] {"ID", "timestamp"},
                Start = 0,
                Rows = 20
                
            };
            _mockSolrSchemaConnection.Setup(x => x.GetContent(It.IsAny<ConnectionData>())).Returns(TestResourceHelper.GetData("schema_search.json"));
            _solrSchemaParser = new SolrSchemaParser(_mockSolrSchemaConnection.Object);
            _mockSolrSearchConnection.Setup(x => x.PostToGetContent(It.IsAny<ConnectionData>(), It.IsAny<string>())).Returns(TestResourceHelper.GetData("search_result_date.json"));

            //Act
            _target = new SolrQueryExecutor(_queryGenerator, _mockSolrSearchConnection.Object, _solrSchemaParser, _solrResultParser);
            var actual = _target.Execute(query, _configuration);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Header);
            Assert.AreEqual(2603611, actual.NumberFound);
            Assert.AreEqual(10, actual.Documents.Count);
            Assert.AreEqual(2, actual.Documents[0].Fields.Count);
            Assert.AreEqual(DateTime.Parse("2008-12-02T01:30:47.468Z", CultureInfo.InvariantCulture).ToLocalTime(), actual.Documents[0].GetValue<DateTime?>("timestamp"));
            Assert.AreEqual(DateTime.Parse("2008-12-02T02:11:02.203Z", CultureInfo.InvariantCulture).ToLocalTime(), actual.Documents[1].GetValue<DateTime?>("timestamp"));
            Assert.AreEqual(DateTime.Parse("2008-12-12T13:45:56.734Z", CultureInfo.InvariantCulture).ToLocalTime(), actual.Documents[2].GetValue<DateTime?>("timestamp"));
        }

        /// <summary>
        /// Scenario: Test for Spellcheck Extended search
        /// Expectation: Result should match with expected data
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void ExecuteSpellcheckExtendedSearchTest()
        {
            //Arrange
            _configuration = new SolrConfiguration("http://192.168.0.1:8080/solr/TST_Default_Master", 5000);
            var query = new QueryBuilder(SolrQuery.All)
            {
                RequestHandler = "LI",
                Start = 0,
                Rows = 0,
                Spellchecking = new SpellcheckParameters
                    {
                        Query = "rechd fieat",
                        Count = 10,
                        Collate = true,
                        ExtendedResults = true,
                        MaxCollations = 4,
                        OnlyMorePopular = true
                    }
            };
            _mockSolrSchemaConnection.Setup(x => x.GetContent(It.IsAny<ConnectionData>())).Returns(TestResourceHelper.GetData("schema_search.json"));
            _solrSchemaParser = new SolrSchemaParser(_mockSolrSchemaConnection.Object);
            _mockSolrSearchConnection.Setup(x => x.PostToGetContent(It.IsAny<ConnectionData>(), It.IsAny<string>())).Returns(TestResourceHelper.GetData("search_result_spellcheck.json"));

            //Act
            _target = new SolrQueryExecutor(_queryGenerator, _mockSolrSearchConnection.Object, _solrSchemaParser, _solrResultParser);
            var actual = _target.Execute(query, _configuration);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Header);
            Assert.AreEqual(0, actual.Header.Status);
            Assert.AreEqual(120, actual.Header.QueryTime);
            Assert.AreEqual(2603612, actual.NumberFound);
            Assert.AreEqual(4, actual.Spellcheck.Collations.Count);
            Assert.AreEqual(2, actual.Spellcheck.SpellcheckSuggestions.Count);
            Assert.AreEqual(10, actual.Spellcheck.SpellcheckSuggestions.First().Suggestions.Count);
            Assert.AreEqual("rechd", actual.Spellcheck.SpellcheckSuggestions.First().QueryTerm);
            Assert.AreEqual("recht firat", actual.Spellcheck.Collations.First());
        }

        /// <summary>
        /// Scenario: Test for Spellcheck simple search
        /// Expectation: Result should match with expected data
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void ExecuteSpellcheckSimpleSearchTest()
        {
            //Arrange
            _configuration = new SolrConfiguration("http://192.168.0.115:8080/solr/TST_Default_Master", 5000);
            var query = new QueryBuilder(SolrQuery.All)
            {
                RequestHandler = "LI",
                Start = 0,
                Rows = 0,
                Spellchecking = new SpellcheckParameters
                {
                    Query = "rechd fieat",
                    Count = 10
                }
            };
            _mockSolrSchemaConnection.Setup(x => x.GetContent(It.IsAny<ConnectionData>())).Returns(TestResourceHelper.GetData("schema_search.json"));
            _solrSchemaParser = new SolrSchemaParser(_mockSolrSchemaConnection.Object);
            _mockSolrSearchConnection.Setup(x => x.PostToGetContent(It.IsAny<ConnectionData>(), It.IsAny<string>())).Returns(TestResourceHelper.GetData("search_result_spellcheck_simple.json"));

            //Act
            _target = new SolrQueryExecutor(_queryGenerator, _mockSolrSearchConnection.Object, _solrSchemaParser, _solrResultParser);
            var actual = _target.Execute(query, _configuration);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Header);
            Assert.AreEqual(0, actual.Header.Status);
            Assert.AreEqual(64, actual.Header.QueryTime);
            Assert.AreEqual(2603612, actual.NumberFound);
            Assert.AreEqual(0, actual.Spellcheck.Collations.Count);
            Assert.AreEqual(2, actual.Spellcheck.SpellcheckSuggestions.Count);
            Assert.AreEqual(10, actual.Spellcheck.SpellcheckSuggestions.First().Suggestions.Count);
            Assert.AreEqual("rechd", actual.Spellcheck.SpellcheckSuggestions.First().QueryTerm);
        }

        /// <summary>
        /// Scenario: Test for json facet search
        /// Expectation: Result should match with expected data
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void ExecuteJsonFacetSearchTest()
        {
            //Arrange
            _configuration = new SolrConfiguration("http://192.168.0.1:8080/solr/TST_Logging_Master", 5000);
            var query = new QueryBuilder(SolrQuery.All)
                {
                    Rows = 0,
                    Facet = new FacetParameters
                        {
                            Facets = new ISolrFacet[]
                                {
                                    new SolrJsonFacet("Year", JsonFacetType.Terms)
                                        {
                                            TermsFacetParameters = new JsonTermsFacetParameters("Year")
                                                {
                                                    Limit = -1,
                                                    SortBy = "index",
                                                    SortingDirection = SortingDirection.Asc
                                                },
                                            SubFacet = new SolrJsonFacet("Month", JsonFacetType.Terms)
                                                {
                                                    TermsFacetParameters = new JsonTermsFacetParameters("Month")
                                                        {
                                                            Limit = -1,
                                                            SortBy = "index",
                                                            SortingDirection = SortingDirection.Asc
                                                        }
                                                }
                                        }
                                }
                        }
                };
            _mockSolrSchemaConnection.Setup(x => x.GetContent(It.IsAny<ConnectionData>())).Returns(TestResourceHelper.GetData("schema_logging.json"));
            _solrSchemaParser = new SolrSchemaParser(_mockSolrSchemaConnection.Object);
            _mockSolrSearchConnection.Setup(x => x.PostToGetContent(It.IsAny<ConnectionData>(), It.IsAny<string>())).Returns(TestResourceHelper.GetData("search_result_jsonfacet.json"));

            //Act
            _target = new SolrQueryExecutor(_queryGenerator, _mockSolrSearchConnection.Object, _solrSchemaParser, _solrResultParser);
            var actual = _target.Execute(query, _configuration);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Header);
            Assert.AreEqual(0, actual.Header.Status);
            Assert.AreEqual(1835, actual.Header.QueryTime);
            Assert.AreEqual(572621, actual.NumberFound);
            Assert.AreEqual(null, actual.MaxScore);
            Assert.AreEqual(null, actual.Documents);
            Assert.AreEqual(null, actual.FacetQueries);
            Assert.AreEqual(null, actual.FacetFields);
            Assert.AreEqual(null, actual.FacetPivots);
            Assert.AreNotEqual(null, actual.JsonFacet);
            Assert.AreEqual(572621, actual.JsonFacet.Count);
            Assert.AreEqual(4, actual.JsonFacet.Facets.Count);
            Assert.AreEqual(true, actual.JsonFacet.Facets["UniqueUsers"].HasSingleValue);
            Assert.AreEqual(4035, actual.JsonFacet.Facets["UniqueUsers"].Value);
            Assert.AreEqual(null, actual.JsonFacet.Facets["UniqueUsers"].Buckets);
            Assert.AreEqual(false, actual.JsonFacet.Facets["Year"].HasSingleValue);
            Assert.AreEqual(2, actual.JsonFacet.Facets["Year"].Buckets.Count);
            Assert.AreEqual(2, actual.JsonFacet.Facets["Year"].NumberOfBuckets);
            Assert.AreEqual(572621, actual.JsonFacet.Facets["Year"].AllBuckets);
            Assert.AreEqual(170402, actual.JsonFacet.Facets["Year"].Buckets[0].Count);
            Assert.AreEqual("2014", actual.JsonFacet.Facets["Year"].Buckets[0].Value);
            Assert.AreEqual(true, actual.JsonFacet.Facets["Year"].Buckets[0].HasSubFacets);
            Assert.AreEqual(3, actual.JsonFacet.Facets["Year"].Buckets[0].SubFacets.Count);
            Assert.AreEqual(false, actual.JsonFacet.Facets["Year"].Buckets[0].SubFacets["Week"].HasSingleValue);
            Assert.AreEqual(17, actual.JsonFacet.Facets["Year"].Buckets[0].SubFacets["Week"].Buckets.Count);
            Assert.AreEqual(4354, actual.JsonFacet.Facets["Year"].Buckets[0].SubFacets["Week"].Buckets[0].Count);
            Assert.AreEqual("37", actual.JsonFacet.Facets["Year"].Buckets[0].SubFacets["Week"].Buckets[0].Value);
            Assert.AreEqual(true, actual.JsonFacet.Facets["Year"].Buckets[0].SubFacets["Week"].Buckets[0].HasSubFacets);
            Assert.AreEqual(2, actual.JsonFacet.Facets["Year"].Buckets[0].SubFacets["Week"].Buckets[0].SubFacets.Count);
            Assert.AreEqual(true, actual.JsonFacet.Facets["Year"].Buckets[0].SubFacets["Week"].Buckets[0].SubFacets["UniqueUsers"].HasSingleValue);
            Assert.AreEqual(528, actual.JsonFacet.Facets["Year"].Buckets[0].SubFacets["Week"].Buckets[0].SubFacets["UniqueUsers"].Value);
            Assert.AreEqual(false, actual.JsonFacet.Facets["Year"].Buckets[0].SubFacets["Week"].Buckets[0].SubFacets["SearchTypeID"].HasSingleValue);
            Assert.AreEqual(4, actual.JsonFacet.Facets["Year"].Buckets[0].SubFacets["Week"].Buckets[0].SubFacets["SearchTypeID"].Buckets.Count);
            Assert.AreEqual(1110, actual.JsonFacet.Facets["Year"].Buckets[0].SubFacets["Week"].Buckets[0].SubFacets["SearchTypeID"].Buckets[0].Count);
            Assert.AreEqual(69, actual.JsonFacet.Facets["Year"].Buckets[0].SubFacets["Week"].Buckets[0].SubFacets["SearchTypeID"].Missing.Count);
            Assert.AreEqual(1, actual.JsonFacet.Facets["Year"].Buckets[0].SubFacets["Week"].Buckets[0].SubFacets["SearchTypeID"].Missing.SubFacets.Count);
            Assert.AreEqual("1", actual.JsonFacet.Facets["Year"].Buckets[0].SubFacets["Week"].Buckets[0].SubFacets["SearchTypeID"].Buckets[0].Value);
            Assert.AreEqual(false, actual.JsonFacet.Facets["Year"].Buckets[0].SubFacets["Week"].Buckets[0].SubFacets["SearchTypeID"].Buckets[0].HasSubFacets);
            Assert.AreEqual(false, actual.JsonFacet.Facets["Quarter"].HasSingleValue);
            Assert.AreEqual(4, actual.JsonFacet.Facets["Quarter"].Buckets.Count);
            Assert.AreEqual(false, actual.JsonFacet.Facets["Month"].HasSingleValue);
            Assert.AreEqual(12, actual.JsonFacet.Facets["Month"].Buckets.Count);
        }

        /// <summary>
        /// Scenario: Test for json query facet search
        /// Expectation: Result should match with expected data
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void ExecuteJsonQueryFacetSearchTest()
        {
            //Arrange
            _configuration = new SolrConfiguration("http://192.168.0.115:8080/solr/TST_Legal_Master", 5000);
            var query = new QueryBuilder(SolrQuery.All)
                {
                    Rows = 0,
                    Facet = new FacetParameters
                        {
                            Facets = new ISolrFacet[]
                                {
                                    new SolrJsonFacet("PublicationYearGroup$2010-heden", JsonFacetType.Query)
                                        {
                                            QueryFacetParameters = new JsonQueryFacetParameters(new SolrRangeQuery<SolrDate?>("DatePublication", new SolrDate(new DateTime(2010, 01, 01), true), null))
                                        },
                                    new SolrJsonFacet("PublicationYearGroup$2000-2009", JsonFacetType.Query)
                                        {
                                            QueryFacetParameters = new JsonQueryFacetParameters(new SolrRangeQuery<SolrDate?>("DatePublication", new SolrDate(new DateTime(2000, 01, 01), true), new SolrDate(new DateTime(2009, 12, 31), true)))
                                        },
                                    new SolrJsonFacet("PublicationYearGroup$1990-1999", JsonFacetType.Query)
                                        {
                                            QueryFacetParameters = new JsonQueryFacetParameters(new SolrRangeQuery<SolrDate?>("DatePublication", new SolrDate(new DateTime(1990, 01, 01), true), new SolrDate(new DateTime(1999, 12, 31), true)))
                                        },
                                    new SolrJsonFacet("PublicationYearGroup$1980-1989", JsonFacetType.Query)
                                        {
                                            QueryFacetParameters = new JsonQueryFacetParameters(new SolrRangeQuery<SolrDate?>("DatePublication", new SolrDate(new DateTime(1980, 01, 01), true), new SolrDate(new DateTime(1989, 12, 31), true)))
                                        },
                                    new SolrJsonFacet("PublicationYearGroup$<1980", JsonFacetType.Query)
                                        {
                                            QueryFacetParameters = new JsonQueryFacetParameters(new SolrRangeQuery<SolrDate?>("DatePublication", null, new SolrDate(new DateTime(1979, 12, 31), true)))
                                        }
                                }
                        }
                };
            _mockSolrSchemaConnection.Setup(x => x.GetContent(It.IsAny<ConnectionData>())).Returns(TestResourceHelper.GetData("schema_search.json"));
            _solrSchemaParser = new SolrSchemaParser(_mockSolrSchemaConnection.Object);
            _mockSolrSearchConnection.Setup(x => x.PostToGetContent(It.IsAny<ConnectionData>(), It.IsAny<string>())).Returns(TestResourceHelper.GetData("search_result_json_query_facet.json"));

            //Act
            _target = new SolrQueryExecutor(_queryGenerator, _mockSolrSearchConnection.Object, _solrSchemaParser, _solrResultParser);
            var actual = _target.Execute(query, _configuration);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Header);
            Assert.AreEqual(0, actual.Header.Status);
            Assert.AreEqual(168, actual.Header.QueryTime);
            Assert.AreEqual(4026176, actual.NumberFound);
            Assert.AreEqual(null, actual.Documents);
            Assert.IsNotNull(actual.FacetQueries);
            Assert.AreEqual(0, actual.FacetQueries.Count);
            Assert.AreEqual(0, actual.FacetFields.Count);
            Assert.AreEqual(0, actual.FacetPivots.Count);
            Assert.AreNotEqual(null, actual.JsonFacet);
            Assert.AreEqual(4026176, actual.JsonFacet.Count);
            Assert.AreEqual(5, actual.JsonFacet.Facets.Count);
            Assert.AreEqual(false, actual.JsonFacet.Facets["PublicationYearGroup$2010-heden"].HasSingleValue);
            Assert.AreEqual(0, actual.JsonFacet.Facets["PublicationYearGroup$2010-heden"].Buckets.Count);
            Assert.AreEqual(null, actual.JsonFacet.Facets["PublicationYearGroup$2010-heden"].NumberOfBuckets);
            Assert.AreEqual(null, actual.JsonFacet.Facets["PublicationYearGroup$2010-heden"].Value);
            Assert.AreEqual(1812607, actual.JsonFacet.Facets["PublicationYearGroup$2010-heden"].Count);
            Assert.AreEqual(false, actual.JsonFacet.Facets["PublicationYearGroup$2000-2009"].HasSingleValue);
            Assert.AreEqual(0, actual.JsonFacet.Facets["PublicationYearGroup$2000-2009"].Buckets.Count);
            Assert.AreEqual(null, actual.JsonFacet.Facets["PublicationYearGroup$2000-2009"].NumberOfBuckets);
            Assert.AreEqual(null, actual.JsonFacet.Facets["PublicationYearGroup$2000-2009"].Value);
            Assert.AreEqual(1018516, actual.JsonFacet.Facets["PublicationYearGroup$2000-2009"].Count);
            Assert.AreEqual(false, actual.JsonFacet.Facets["PublicationYearGroup$1990-1999"].HasSingleValue);
            Assert.AreEqual(0, actual.JsonFacet.Facets["PublicationYearGroup$1990-1999"].Buckets.Count);
            Assert.AreEqual(null, actual.JsonFacet.Facets["PublicationYearGroup$1990-1999"].NumberOfBuckets);
            Assert.AreEqual(null, actual.JsonFacet.Facets["PublicationYearGroup$1990-1999"].Value);
            Assert.AreEqual(545579, actual.JsonFacet.Facets["PublicationYearGroup$1990-1999"].Count);
            Assert.AreEqual(false, actual.JsonFacet.Facets["PublicationYearGroup$1980-1989"].HasSingleValue);
            Assert.AreEqual(0, actual.JsonFacet.Facets["PublicationYearGroup$1980-1989"].Buckets.Count);
            Assert.AreEqual(null, actual.JsonFacet.Facets["PublicationYearGroup$1980-1989"].NumberOfBuckets);
            Assert.AreEqual(null, actual.JsonFacet.Facets["PublicationYearGroup$1980-1989"].Value);
            Assert.AreEqual(108965, actual.JsonFacet.Facets["PublicationYearGroup$1980-1989"].Count);
            Assert.AreEqual(false, actual.JsonFacet.Facets["PublicationYearGroup$<1980"].HasSingleValue);
            Assert.AreEqual(0, actual.JsonFacet.Facets["PublicationYearGroup$<1980"].Buckets.Count);
            Assert.AreEqual(null, actual.JsonFacet.Facets["PublicationYearGroup$<1980"].NumberOfBuckets);
            Assert.AreEqual(null, actual.JsonFacet.Facets["PublicationYearGroup$<1980"].Value);
            Assert.AreEqual(538742, actual.JsonFacet.Facets["PublicationYearGroup$<1980"].Count);
        }

        /// <summary>
        /// Scenario: Test for search with collapse and expand result
        /// Expectation: Result should match with expected data
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void ExecuteSearchWithCollapseAndExpandResultsTest()
        {
            //Arrange
            _configuration = new SolrConfiguration("http://192.168.0.115:8080/solr/TST_Default_Master", 5000);
            var query = new QueryBuilder(new SolrFieldQuery("DocumentVisibility", "SOURCE"))
                {
                    Fields = new[] {"ID", "Title_Text", "Source", "Source_FC", "Sources_GroupName_FC"},
                    FilterQueries = new ISolrQuery[]
                        {
                            new SolrMultipleValueFieldQuery("Source_FC", new[] {"1|500_Naslagwerken|250_Asser Serie", "1|500_Naslagwerken|250_FiscaalTotaal"})
                        },
                    Facet = new FacetParameters
                        {
                            Facets = new ISolrFacet[]
                                {
                                    new SolrFacetField("Publisher")
                                        {
                                            Limit = -1,
                                            MinCount = 1
                                        }
                                }
                        }
                };
            _mockSolrSchemaConnection.Setup(x => x.GetContent(It.IsAny<ConnectionData>())).Returns(TestResourceHelper.GetData("schema_search.json"));
            _solrSchemaParser = new SolrSchemaParser(_mockSolrSchemaConnection.Object);
            _mockSolrSearchConnection.Setup(x => x.PostToGetContent(It.IsAny<ConnectionData>(), It.IsAny<string>())).Returns(TestResourceHelper.GetData("search_result_expanded.json"));

            //Act
            _target = new SolrQueryExecutor(_queryGenerator, _mockSolrSearchConnection.Object, _solrSchemaParser, _solrResultParser);
            var actual = _target.Execute(query, _configuration);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Header);
            Assert.AreEqual(0, actual.Header.Status);
            Assert.AreEqual(267, actual.Header.QueryTime);
            Assert.AreEqual(2, actual.Documents.Count);
            Assert.IsNotNull(actual.FacetQueries);
            Assert.AreEqual(0, actual.FacetQueries.Count);
            Assert.AreEqual(0, actual.FacetPivots.Count);
            Assert.AreEqual(1, actual.FacetFields.Count);
            Assert.AreEqual(null, actual.GroupedResults);
            Assert.AreEqual(2, actual.ExpandedResults.Count);
            Assert.AreEqual("1|500_Naslagwerken|250_Asser Serie", actual.ExpandedResults[0].Name);
            Assert.AreEqual(49, actual.ExpandedResults[0].NumberFound);
            Assert.AreEqual("1|500_Naslagwerken|250_FiscaalTotaal", actual.ExpandedResults[1].Name);
            Assert.AreEqual(38, actual.ExpandedResults[1].NumberFound);
        }

        /// <summary>
        /// Scenario: Test for search with multiple facet prefix
        /// Expectation: Result should match with expected data
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void ExecuteSearchWithMultipleFacetPrefixTest()
        {
            //Arrange
            _configuration = new SolrConfiguration("http://192.168.0.115:8080/solr/TST_Legal_Master", 5000);
            var query = new QueryBuilder(new SolrFieldQuery("DocumentVisibility", "SOURCE"))
                {
                    RequestHandler = "LI",
                    FilterQueries = new ISolrQuery[]
                        {
                            new SolrMultipleValueFieldQuery("Source_FC", new[] {"0|500_Naslagwerken", "0|550_Boeken", "0|800_Websites"})
                        },
                    Facet = new FacetParameters
                        {
                            Facets = new ISolrFacet[]
                                {
                                    new SolrFacetField("Publisher")
                                        {
                                            Limit = -1,
                                            MinCount = 1
                                        },
                                    new SolrFacetField("LawArea")
                                        {
                                            Limit = -1,
                                            MinCount = 1
                                        },
                                    new SolrFacetField("Source_HF")
                                        {
                                            Limit = -1,
                                            MinCount = 1,
                                            Prefix = new[] {"1|500_Naslagwerken|", "1|550_Boeken|", "1|800_Websites|"}
                                        }
                                }
                        }
                };
            _mockSolrSchemaConnection.Setup(x => x.GetContent(It.IsAny<ConnectionData>())).Returns(TestResourceHelper.GetData("schema_search.json"));
            _solrSchemaParser = new SolrSchemaParser(_mockSolrSchemaConnection.Object);
            _mockSolrSearchConnection.Setup(x => x.PostToGetContent(It.IsAny<ConnectionData>(), It.IsAny<string>())).Returns(TestResourceHelper.GetData("facet_with_multiple_prefix.json"));

            //Act
            _target = new SolrQueryExecutor(_queryGenerator, _mockSolrSearchConnection.Object, _solrSchemaParser, _solrResultParser);
            var actual = _target.Execute(query, _configuration);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Header);
            Assert.AreEqual(0, actual.Header.Status);
            Assert.AreEqual(6, actual.Header.QueryTime);
            Assert.AreEqual(10, actual.Documents.Count);
            Assert.IsNotNull(actual.FacetQueries);
            Assert.AreEqual(0, actual.FacetQueries.Count);
            Assert.AreEqual(0, actual.FacetPivots.Count);
            Assert.AreEqual(3, actual.FacetFields.Count);
            Assert.AreEqual(1601, actual.NumberFound);
            Assert.AreEqual(787, actual.FacetFields["Source_HF"].Count);
        }

        /// <summary>
        /// Scenario: Test for search with extended result
        /// Expectation: Result should match with expected data
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void ExecuteSearchWithExtendedResultTest()
        {
            //Arrange
            _configuration = new SolrConfiguration("http://192.168.0.115:8080/solr/TST_Default_Master", 5000);
            var query = new QueryBuilder(new SolrQuery("fiets pg aw kip 2 bla"))
            {
                Rows = 0,
                QueryParser = "lithes"
            };
            _mockSolrSchemaConnection.Setup(x => x.GetContent(It.IsAny<ConnectionData>())).Returns(TestResourceHelper.GetData("schema_search.json"));
            _solrSchemaParser = new SolrSchemaParser(_mockSolrSchemaConnection.Object);
            _mockSolrSearchConnection.Setup(x => x.PostToGetContent(It.IsAny<ConnectionData>(), It.IsAny<string>())).Returns(TestResourceHelper.GetData("li-extended.json"));

            //Act
            _target = new SolrQueryExecutor(_queryGenerator, _mockSolrSearchConnection.Object, _solrSchemaParser, _solrResultParser);
            var actual = _target.Execute(query, _configuration);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.ExtendedResult);
            Assert.AreEqual(2, actual.ExtendedResult.TopResults.Count);
            Assert.AreEqual(0, actual.ExtendedResult.AutoFilters.Count);
            Assert.AreEqual(0, actual.ExtendedResult.PowerFilters.Count);
            Assert.IsNotNull(actual.ExtendedResult.QueryTerms);
            Assert.AreEqual("DocRef/11109", actual.ExtendedResult.TopResults.ElementAt(0).Id);
            Assert.AreEqual("BWBR0001947/2", actual.ExtendedResult.TopResults.ElementAt(0).Value);
            Assert.AreEqual("SearchNumber:BWBR0001947/2", actual.ExtendedResult.TopResults.ElementAt(0).Filter);
            var queryTerms = actual.ExtendedResult.QueryTerms.ToList();
            Assert.AreEqual("DOCREF", queryTerms[0].Id);
            Assert.AreEqual("NUMBER", queryTerms[1].Id);
            Assert.AreEqual("concept", queryTerms[2].Id);
            Assert.AreEqual("word", queryTerms[3].Id);
            Assert.AreEqual(2, queryTerms[0].Concepts.Count);
            Assert.AreEqual(1, queryTerms[1].Concepts.Count);
            Assert.AreEqual(4, queryTerms[2].Concepts.Count);
            Assert.AreEqual(2, queryTerms[3].Concepts.Count);
            Assert.AreEqual("BWBR0001947/2", queryTerms[0].Concepts.ElementAt(0).Term);
            Assert.AreEqual("2", queryTerms[1].Concepts.ElementAt(0).Term);
            Assert.AreEqual("ScenarioSearch/0", queryTerms[2].Concepts.ElementAt(3).Id);
            Assert.AreEqual("Parlementaire geschiedenis", queryTerms[2].Concepts.ElementAt(3).Term);
            var position = queryTerms[2].Concepts.ElementAt(3).Positions.ToList();
            Assert.AreEqual(6, position[0].Start);
            Assert.AreEqual(8, position[0].End);
            Assert.AreEqual(2, position[0].Length);
            Assert.AreEqual(2, queryTerms[2].Concepts.ElementAt(2).NarrowTerms.Count);
            Assert.AreEqual("LITh/799816", queryTerms[2].Concepts.ElementAt(2).NarrowTerms.ElementAt(0).Id);
            Assert.AreEqual("bakfiets", queryTerms[2].Concepts.ElementAt(2).NarrowTerms.ElementAt(0).Term);
            Assert.AreEqual("bla", queryTerms[3].Concepts.ElementAt(0).Term);
            Assert.IsNotNull(queryTerms[2].Concepts.ElementAt(0).Synonyms);
            Assert.AreEqual(1,queryTerms[2].Concepts.ElementAt(0).Synonyms.Count);
            Assert.AreEqual("onrechtmatige daden", queryTerms[2].Concepts.ElementAt(0).Synonyms.ElementAt(0));
        }

        /// <summary>
        /// Scenario: Test for search with power filter
        /// Expectation: Result should match with expected data
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void ExecuteSearchWithPowerFilterTest()
        {
            //Arrange
            _configuration = new SolrConfiguration("http://192.168.0.115:8080/solr/TST_Default_Master", 5000);
            var query = new QueryBuilder(new SolrQuery("AFM NJ 2010"))
            {
                Rows = 0,
                QueryParser = "lithes"
            };
            _mockSolrSchemaConnection.Setup(x => x.GetContent(It.IsAny<ConnectionData>())).Returns(TestResourceHelper.GetData("schema_search.json"));
            _solrSchemaParser = new SolrSchemaParser(_mockSolrSchemaConnection.Object);
            _mockSolrSearchConnection.Setup(x => x.PostToGetContent(It.IsAny<ConnectionData>(), It.IsAny<string>())).Returns(TestResourceHelper.GetData("li-powerfilters.json"));

            //Act
            _target = new SolrQueryExecutor(_queryGenerator, _mockSolrSearchConnection.Object, _solrSchemaParser, _solrResultParser);
            var actual = _target.Execute(query, _configuration);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.ExtendedResult);
            Assert.AreEqual(0, actual.ExtendedResult.TopResults.Count);
            Assert.AreEqual(0, actual.ExtendedResult.AutoFilters.Count);
            Assert.AreEqual(3, actual.ExtendedResult.PowerFilters.Count);
            Assert.IsNotNull(actual.ExtendedResult.QueryTerms);
            Assert.AreEqual("DD_YEAR/4", actual.ExtendedResult.PowerFilters.ElementAt(0).Id);
            Assert.AreEqual("2010", actual.ExtendedResult.PowerFilters.ElementAt(0).Value);
            Assert.AreEqual("DatePublication:[2010-01-01T00:00:00.000Z TO 2010-12-31T00:00:00.000Z] OR DateEnactment:[2010-01-01T00:00:00.000Z TO 2010-12-31T00:00:00.000Z]", actual.ExtendedResult.PowerFilters.ElementAt(0).Filter);
            Assert.AreEqual(null, actual.ExtendedResult.PowerFilters.ElementAt(0).Occur);
            Assert.AreEqual("Source/1", actual.ExtendedResult.PowerFilters.ElementAt(1).Id);
            Assert.AreEqual("NJ", actual.ExtendedResult.PowerFilters.ElementAt(1).Value);
            Assert.AreEqual("-", actual.ExtendedResult.PowerFilters.ElementAt(1).Occur);
            Assert.AreEqual("Source:NJ", actual.ExtendedResult.PowerFilters.ElementAt(1).Filter);
            Assert.AreEqual("Source/481", actual.ExtendedResult.PowerFilters.ElementAt(2).Id);
            Assert.AreEqual("AFM", actual.ExtendedResult.PowerFilters.ElementAt(2).Value);
            Assert.AreEqual("Source:AFM", actual.ExtendedResult.PowerFilters.ElementAt(2).Filter);
            Assert.AreEqual(null, actual.ExtendedResult.PowerFilters.ElementAt(2).Occur);
            var queryTerms = actual.ExtendedResult.QueryTerms.ToList();
            Assert.AreEqual(3, queryTerms[0].Concepts.Count);
        }

        /// <summary>
        /// Scenario: Test for search with auto filter
        /// Expectation: Result should match with expected data
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void ExecuteSearchWithAutoFilterTest()
        {
            //Arrange
            _configuration = new SolrConfiguration("http://192.168.0.115:8080/solr/TST_Default_Master", 5000);
            var query = new QueryBuilder(new SolrQuery("AFM NJ 2010"))
            {
                Rows = 0,
                QueryParser = "lithes"
            };
            _mockSolrSchemaConnection.Setup(x => x.GetContent(It.IsAny<ConnectionData>())).Returns(TestResourceHelper.GetData("schema_search.json"));
            _solrSchemaParser = new SolrSchemaParser(_mockSolrSchemaConnection.Object);
            _mockSolrSearchConnection.Setup(x => x.PostToGetContent(It.IsAny<ConnectionData>(), It.IsAny<string>())).Returns(TestResourceHelper.GetData("li-autofilters.json"));

            //Act
            _target = new SolrQueryExecutor(_queryGenerator, _mockSolrSearchConnection.Object, _solrSchemaParser, _solrResultParser);
            var actual = _target.Execute(query, _configuration);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.ExtendedResult);
            Assert.AreEqual(0, actual.ExtendedResult.TopResults.Count);
            Assert.AreEqual(2, actual.ExtendedResult.AutoFilters.Count);
            Assert.AreEqual(0, actual.ExtendedResult.PowerFilters.Count);
            Assert.IsNotNull(actual.ExtendedResult.QueryTerms);
            Assert.AreEqual("Source/1", actual.ExtendedResult.AutoFilters.ElementAt(0).Id);
            Assert.AreEqual("NJ", actual.ExtendedResult.AutoFilters.ElementAt(0).Value);
            Assert.AreEqual("Source:NJ", actual.ExtendedResult.AutoFilters.ElementAt(0).Filter);
            Assert.AreEqual("-", actual.ExtendedResult.AutoFilters.ElementAt(0).Occur);
            Assert.AreEqual("Source/2", actual.ExtendedResult.AutoFilters.ElementAt(1).Id);
            Assert.AreEqual("NJF", actual.ExtendedResult.AutoFilters.ElementAt(1).Value);
            Assert.AreEqual("Source:NJF", actual.ExtendedResult.AutoFilters.ElementAt(1).Filter);
            Assert.AreEqual(null, actual.ExtendedResult.AutoFilters.ElementAt(1).Occur);
            var queryTerms = actual.ExtendedResult.QueryTerms.ToList();
            Assert.AreEqual(2, queryTerms[0].Concepts.Count);
            Assert.AreEqual("-", queryTerms[0].Concepts.ElementAt(0).Occur);
        }

        /// <summary>
        /// Scenario: Test for search with empty extended result
        /// Expectation: Result should match with expected data
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void ExecuteSearchWithEmptyExtendedResultTest()
        {
            //Arrange
            _configuration = new SolrConfiguration("http://192.168.0.115:8080/solr/TST_Default_Master", 5000);
            var query = new QueryBuilder(new SolrQuery("*"))
            {
                Rows = 0,
                QueryParser = "lithes"
            };
            _mockSolrSchemaConnection.Setup(x => x.GetContent(It.IsAny<ConnectionData>())).Returns(TestResourceHelper.GetData("schema_search.json"));
            _solrSchemaParser = new SolrSchemaParser(_mockSolrSchemaConnection.Object);
            _mockSolrSearchConnection.Setup(x => x.PostToGetContent(It.IsAny<ConnectionData>(), It.IsAny<string>())).Returns(TestResourceHelper.GetData("li-noextendedresult.json"));

            //Act
            _target = new SolrQueryExecutor(_queryGenerator, _mockSolrSearchConnection.Object, _solrSchemaParser, _solrResultParser);
            var actual = _target.Execute(query, _configuration);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.ExtendedResult);
            Assert.AreEqual(0, actual.ExtendedResult.TopResults.Count);
            Assert.AreEqual(0, actual.ExtendedResult.AutoFilters.Count);
            Assert.AreEqual(0, actual.ExtendedResult.PowerFilters.Count);
            Assert.IsNotNull(actual.ExtendedResult.QueryTerms);
            Assert.AreEqual(0, actual.ExtendedResult.QueryTerms.Count);
        }

        /// <summary>
        /// Scenario: Test for search with highlighting
        /// Expectation: Result should match with expected data
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void ExecuteSearchWithHighlightingTest()
        {
            //Arrange
            _configuration = new SolrConfiguration("http://192.168.0.115:8080/solr/TST_Default_Master", 5000);
            var query = new QueryBuilder(new SolrQuery("recht"))
                {
                    RequestHandler = "LI",
                    Start = 0,
                    Rows = 1,
                    Fields = new[] {"ID"},
                    QueryOperator = QueryOperator.And,
                    DefaultField = "Text_Text_2",
                    QueryParser = QueryParser.DisMax,
                    QueryFields = new List<QueryField>
                        {
                            new QueryField("Title_Text_2", 5.0),
                            new QueryField("Text_Text_2")
                        },
                    Highlighting = new HighlightingParameters
                        {
                            Fields = new[] {"Title_Text_2", "Text_Text_2"},
                            FragmentSize = 0,
                            MaxAnalyzedChars = -1,
                            UsePhraseHighlighter = true,
                            HighlightMultipleTerm = true
                        },
                    FilterQueries = new ISolrQuery[]
                        {
                            new SolrNoCacheQuery(new SolrFieldQuery("ID", "24413554"))
                        }
                };
            _mockSolrSchemaConnection.Setup(x => x.GetContent(It.IsAny<ConnectionData>())).Returns(TestResourceHelper.GetData("schema_search.json"));
            _solrSchemaParser = new SolrSchemaParser(_mockSolrSchemaConnection.Object);
            _mockSolrSearchConnection.Setup(x => x.PostToGetContent(It.IsAny<ConnectionData>(), It.IsAny<string>())).Returns(TestResourceHelper.GetData("search_highlighting.json"));

            //Act
            _target = new SolrQueryExecutor(_queryGenerator, _mockSolrSearchConnection.Object, _solrSchemaParser, _solrResultParser);
            var actual = _target.Execute(query, _configuration);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.HighlightedDocuments);
            Assert.AreEqual(1, actual.HighlightedDocuments.Count);
            Assert.AreEqual("15266228", actual.HighlightedDocuments.ElementAt(0).Id);
            Assert.AreEqual(3, actual.HighlightedDocuments.ElementAt(0).Fields.Count);
            Assert.AreEqual(1, actual.HighlightedDocuments.ElementAt(0).Fields["Title_Text_2"].Count);
            Assert.AreEqual("Diefstal en <em>poging</em> diefstal <em>fiets</em>.", actual.HighlightedDocuments.ElementAt(0).Fields["Title_Text_2"].ElementAt(0));
            Assert.AreEqual(1, actual.HighlightedDocuments.ElementAt(0).Fields["Text_Text_2"].Count);
            Assert.AreEqual(1, actual.HighlightedDocuments.ElementAt(0).Fields["Summary_Text_2"].Count);
            Assert.AreEqual("Diefstal en <em>poging</em> diefstal <em>fiets</em>.", actual.HighlightedDocuments.ElementAt(0).Fields["Summary_Text_2"].ElementAt(0));
        }

        /// <summary>
        /// Scenario: Test for search with highlighting and snippets
        /// Expectation: Result should match with expected data
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void ExecuteSearchWithHighlightingAndSnippetsTest()
        {
            //Arrange
            _configuration = new SolrConfiguration("http://192.168.0.115:8080/solr/TST_Default_Master", 5000);
            var query = new QueryBuilder(new SolrQuery("recht"))
            {
                RequestHandler = "LI",
                Start = 0,
                Rows = 1,
                Fields = new[] { "ID" },
                QueryOperator = QueryOperator.And,
                DefaultField = "Text_Text_2",
                QueryParser = QueryParser.DisMax,
                QueryFields = new List<QueryField>
                        {
                            new QueryField("Title_Text_2", 5.0),
                            new QueryField("Text_Text_2")
                        },
                Highlighting = new HighlightingParameters
                {
                    Fields = new[] { "Title_Text_2", "Text_Text_2" },
                    Snippets = 3,
                    FragmentSize = 0,
                    MaxAnalyzedChars = -1,
                    UsePhraseHighlighter = true,
                    HighlightMultipleTerm = true
                },
                FilterQueries = new ISolrQuery[]
                        {
                            new SolrNoCacheQuery(new SolrFieldQuery("ID", "24413554"))
                        }
            };
            _mockSolrSchemaConnection.Setup(x => x.GetContent(It.IsAny<ConnectionData>())).Returns(TestResourceHelper.GetData("schema_search.json"));
            _solrSchemaParser = new SolrSchemaParser(_mockSolrSchemaConnection.Object);
            _mockSolrSearchConnection.Setup(x => x.PostToGetContent(It.IsAny<ConnectionData>(), It.IsAny<string>())).Returns(TestResourceHelper.GetData("search_highlighting_snippets.json"));

            //Act
            _target = new SolrQueryExecutor(_queryGenerator, _mockSolrSearchConnection.Object, _solrSchemaParser, _solrResultParser);
            var actual = _target.Execute(query, _configuration);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.HighlightedDocuments);
            Assert.AreEqual(1, actual.HighlightedDocuments.Count);
            Assert.AreEqual("15266228", actual.HighlightedDocuments.ElementAt(0).Id);
            Assert.AreEqual(3, actual.HighlightedDocuments.ElementAt(0).Fields.Count);
            Assert.AreEqual(1, actual.HighlightedDocuments.ElementAt(0).Fields["Title_Text_2"].Count);
            Assert.AreEqual("Diefstal en <em>poging</em> diefstal <em>fiets</em>.", actual.HighlightedDocuments.ElementAt(0).Fields["Title_Text_2"].ElementAt(0));
            Assert.AreEqual(3, actual.HighlightedDocuments.ElementAt(0).Fields["Text_Text_2"].Count);
            Assert.AreEqual(". Rechtspraak.nl. Uitspraken . ECLI:NL:GHAMS:2016:3414 . Strafrecht . Diefstal en <em>poging</em> diefstal <em>fiets</em>.", actual.HighlightedDocuments.ElementAt(0).Fields["Text_Text_2"].ElementAt(0));
            Assert.AreEqual(" wederrechtelijke toe-eigening heeft weggenomen een <em>fiets</em>, in elk geval enig goed, geheel of ten dele toebehorende", actual.HighlightedDocuments.ElementAt(0).Fields["Text_Text_2"].ElementAt(1));
            Assert.AreEqual(" voorgenomen misdrijf om met het oogmerk van wederrechtelijke toe-eigening weg te nemen een <em>fiets</em>, geheel", actual.HighlightedDocuments.ElementAt(0).Fields["Text_Text_2"].ElementAt(2));
            Assert.AreEqual(1, actual.HighlightedDocuments.ElementAt(0).Fields["Summary_Text_2"].Count);
            Assert.AreEqual("Diefstal en <em>poging</em> diefstal <em>fiets</em>.", actual.HighlightedDocuments.ElementAt(0).Fields["Summary_Text_2"].ElementAt(0));
        }

        /// <summary>
        /// Scenario: Test for search with extended result for article
        /// Expectation: Result should match with expected data
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void ExecuteSearchWithExtendedResultForArticleTest()
        {
            //Arrange
            _configuration = new SolrConfiguration("http://192.168.0.115:8080/solr/TST_Default_Master", 5000);
            var query = new QueryBuilder(new SolrQuery("NJ 2005, 1 aw art. 1 onrechtmatige daad"))
            {
                Rows = 0,
                QueryParser = "lithes"
            };
            _mockSolrSchemaConnection.Setup(x => x.GetContent(It.IsAny<ConnectionData>())).Returns(TestResourceHelper.GetData("schema_search.json"));
            _solrSchemaParser = new SolrSchemaParser(_mockSolrSchemaConnection.Object);
            _mockSolrSearchConnection.Setup(x => x.PostToGetContent(It.IsAny<ConnectionData>(), It.IsAny<string>())).Returns(TestResourceHelper.GetData("li-extended-article.json"));

            //Act
            _target = new SolrQueryExecutor(_queryGenerator, _mockSolrSearchConnection.Object, _solrSchemaParser, _solrResultParser);
            var actual = _target.Execute(query, _configuration);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.ExtendedResult);
            Assert.AreEqual(3, actual.ExtendedResult.TopResults.Count);
            Assert.AreEqual(0, actual.ExtendedResult.AutoFilters.Count);
            Assert.AreEqual(0, actual.ExtendedResult.PowerFilters.Count);
            Assert.IsNotNull(actual.ExtendedResult.QueryTerms);
            Assert.AreEqual("term", actual.ExtendedResult.TopResults.ElementAt(0).Id);
            Assert.AreEqual("NJ/2005/000001", actual.ExtendedResult.TopResults.ElementAt(0).Value);
            Assert.AreEqual("SearchNumber:NJ/2005/000001", actual.ExtendedResult.TopResults.ElementAt(0).Filter);
            var queryTerms = actual.ExtendedResult.QueryTerms.ToList();
            Assert.AreEqual("NUMBER_ART", queryTerms[0].Id);
            Assert.AreEqual("DOCREF", queryTerms[1].Id);
            Assert.AreEqual("concept", queryTerms[2].Id);
            Assert.AreEqual("word", queryTerms[3].Id);
            Assert.AreEqual(1, queryTerms[0].Concepts.Count);
            Assert.AreEqual(3, queryTerms[1].Concepts.Count);
            Assert.AreEqual(3, queryTerms[2].Concepts.Count);
            Assert.AreEqual(1, queryTerms[3].Concepts.Count);
            Assert.AreEqual("1", queryTerms[0].Concepts.ElementAt(0).Term);
            Assert.AreEqual("NJ/2005/000001", queryTerms[1].Concepts.ElementAt(2).Term);
            var njPosition = queryTerms[1].Concepts.ElementAt(2).Positions.ToList();
            Assert.AreEqual(0, njPosition[0].Start);
            Assert.AreEqual(2, njPosition[0].End);
            Assert.AreEqual(2, njPosition[0].Length);
            Assert.AreEqual("onrechtmatige daad", queryTerms[2].Concepts.ElementAt(2).Term);
            Assert.AreEqual(2, queryTerms[2].Concepts.ElementAt(2).Positions.Count);
            Assert.AreEqual("onredelijke benadeling van schuldeisers", queryTerms[2].Concepts.ElementAt(2).NarrowTerms.ElementAt(1).NarrowTerms.ElementAt(4).NarrowTerms.ElementAt(0).Term);
            Assert.AreEqual(5, queryTerms[2].Concepts.ElementAt(2).NarrowTerms.Count);
            Assert.AreEqual("artikel", queryTerms[3].Concepts.ElementAt(0).Term);
            var position = queryTerms[3].Concepts.ElementAt(0).Positions.ToList();
            Assert.AreEqual(14, position[0].Start);
            Assert.AreEqual(17, position[0].End);
            Assert.AreEqual(3, position[0].Length);
        }

        /// <summary>
        /// Scenario: Test for search with extended result for source
        /// Expectation: Result should match with expected data
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void ExecuteSearchWithExtendedResultForSourceTest()
        {
            //Arrange
            _configuration = new SolrConfiguration("http://192.168.0.115:8080/solr/TST_Default_Master", 5000);
            var query = new QueryBuilder(new SolrQuery("Wet IB 2001 efg evrm bw abc"))
            {
                Rows = 0,
                QueryParser = "lithes"
            };
            _mockSolrSchemaConnection.Setup(x => x.GetContent(It.IsAny<ConnectionData>())).Returns(TestResourceHelper.GetData("schema_search.json"));
            _solrSchemaParser = new SolrSchemaParser(_mockSolrSchemaConnection.Object);
            _mockSolrSearchConnection.Setup(x => x.PostToGetContent(It.IsAny<ConnectionData>(), It.IsAny<string>())).Returns(TestResourceHelper.GetData("li-extended-source.json"));

            //Act
            _target = new SolrQueryExecutor(_queryGenerator, _mockSolrSearchConnection.Object, _solrSchemaParser, _solrResultParser);
            var actual = _target.Execute(query, _configuration);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.ExtendedResult);
            Assert.AreEqual(0, actual.ExtendedResult.TopResults.Count);
            Assert.AreEqual(0, actual.ExtendedResult.AutoFilters.Count);
            Assert.AreEqual(2, actual.ExtendedResult.PowerFilters.Count);
            Assert.IsNotNull(actual.ExtendedResult.QueryTerms);
            var queryTerms = actual.ExtendedResult.QueryTerms.ToList();
            Assert.AreEqual("concept", queryTerms[0].Id);
            Assert.AreEqual("word", queryTerms[1].Id);
            Assert.AreEqual(14, queryTerms[0].Concepts.Count);
            Assert.AreEqual(2, queryTerms[1].Concepts.Count);
            Assert.AreEqual("Source/3629", queryTerms[0].Concepts.ElementAt(2).Id);
            Assert.AreEqual("EVRM", queryTerms[0].Concepts.ElementAt(2).Term);
            var sourcePosition = queryTerms[0].Concepts.ElementAt(2).Positions.ToList();
            Assert.AreEqual(16, sourcePosition[0].Start);
            Assert.AreEqual(20, sourcePosition[0].End);
            Assert.AreEqual(4, sourcePosition[0].Length);
            Assert.AreEqual("DocRef/19519", queryTerms[0].Concepts.ElementAt(9).Id);
            Assert.AreEqual("Wet inkomstenbelasting 2001", queryTerms[0].Concepts.ElementAt(9).Term);
            Assert.AreEqual(3, queryTerms[0].Concepts.ElementAt(9).Positions.Count);
            var position = queryTerms[0].Concepts.ElementAt(9).Positions.ToList();
            Assert.AreEqual(0, position[0].Start);
            Assert.AreEqual(3, position[0].End);
            Assert.AreEqual(3, position[0].Length);
            var powerFilters = actual.ExtendedResult.PowerFilters.ToList();
            Assert.AreEqual("Instantie/10169", powerFilters[0].Id);
            Assert.AreEqual("Europees Hof voor de Rechten van de Mens", powerFilters[0].Value);
            Assert.AreEqual("IssuingInstitution:Europees\\ Hof\\ voor\\ de\\ Rechten\\ van\\ de\\ Mens", powerFilters[0].Filter);
            Assert.AreEqual("Source/3629", powerFilters[1].Id);
            Assert.AreEqual("EVRM", powerFilters[1].Value);
            Assert.AreEqual("Source:EVRM", powerFilters[1].Filter);
        }

        /// <summary>
        /// Scenario: Test for search with extended result and invalid format
        /// Expectation: Result should match with expected data
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void ExecuteSearchWithExtendedResultInvalidFormatTest()
        {
            //Arrange
            _configuration = new SolrConfiguration("http://192.168.0.115:8080/solr/TST_Default_Master", 5000);
            var query = new QueryBuilder(new SolrQuery("nj gw"))
            {
                Rows = 0,
                QueryParser = "lithes"
            };
            _mockSolrSchemaConnection.Setup(x => x.GetContent(It.IsAny<ConnectionData>())).Returns(TestResourceHelper.GetData("schema_search.json"));
            _solrSchemaParser = new SolrSchemaParser(_mockSolrSchemaConnection.Object);
            _mockSolrSearchConnection.Setup(x => x.PostToGetContent(It.IsAny<ConnectionData>(), It.IsAny<string>())).Returns(TestResourceHelper.GetData("li-invalid-autofilter-powerfilter-topresult.json"));

            //Act
            _target = new SolrQueryExecutor(_queryGenerator, _mockSolrSearchConnection.Object, _solrSchemaParser, _solrResultParser);
            var actual = _target.Execute(query, _configuration);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.ExtendedResult);
            Assert.AreEqual(0, actual.ExtendedResult.TopResults.Count);
            Assert.AreEqual(0, actual.ExtendedResult.AutoFilters.Count);
            Assert.AreEqual(0, actual.ExtendedResult.PowerFilters.Count);
        }

        /// <summary>
        /// Scenario: Test for search with extended result for invalid json
        /// Expectation: Method should throw exception.
        ///</summary>
        [TestMethod]
        [ExpectedException(typeof(SolrClientParseException))]
        public void ExecuteSearchWithExtendedResultInvalidFormatMissingKeyValueMainNodeTest()
        {
            //Arrange
            _configuration = new SolrConfiguration("http://192.168.0.115:8080/solr/TST_Default_Master", 5000);
            var query = new QueryBuilder(new SolrQuery("fiets pg aw kip 2 bla"))
            {
                Rows = 0,
                QueryParser = "lilu"
            };
            _mockSolrSchemaConnection.Setup(x => x.GetContent(It.IsAny<ConnectionData>())).Returns(TestResourceHelper.GetData("schema_search.json"));
            _solrSchemaParser = new SolrSchemaParser(_mockSolrSchemaConnection.Object);
            _mockSolrSearchConnection.Setup(x => x.PostToGetContent(It.IsAny<ConnectionData>(), It.IsAny<string>())).Returns(TestResourceHelper.GetData("li-extended-invalid1.json"));

            //Act
            _target = new SolrQueryExecutor(_queryGenerator, _mockSolrSearchConnection.Object, _solrSchemaParser, _solrResultParser);
            _target.Execute(query, _configuration);
        }

        /// <summary>
        /// Scenario: Test for search with extended result for invalid json
        /// Expectation: Method should throw exception.
        ///</summary>
        [TestMethod]
        [ExpectedException(typeof(SolrClientParseException))]
        public void ExecuteSearchWithExtendedResultInvalidFormatMissingKeyMainNodeTest()
        {
            //Arrange
            _configuration = new SolrConfiguration("http://192.168.0.115:8080/solr/TST_Default_Master", 5000);
            var query = new QueryBuilder(new SolrQuery("fiets pg aw kip 2 bla"))
            {
                Rows = 0,
                QueryParser = "lilu"
            };
            _mockSolrSchemaConnection.Setup(x => x.GetContent(It.IsAny<ConnectionData>())).Returns(TestResourceHelper.GetData("schema_search.json"));
            _solrSchemaParser = new SolrSchemaParser(_mockSolrSchemaConnection.Object);
            _mockSolrSearchConnection.Setup(x => x.PostToGetContent(It.IsAny<ConnectionData>(), It.IsAny<string>())).Returns(TestResourceHelper.GetData("li-extended-invalid2.json"));

            //Act
            _target = new SolrQueryExecutor(_queryGenerator, _mockSolrSearchConnection.Object, _solrSchemaParser, _solrResultParser);
            _target.Execute(query, _configuration);
        }

        /// <summary>
        /// Scenario: Test for search with extended result for invalid auto filter
        /// Expectation: Method should throw exception.
        ///</summary>
        [TestMethod]
        [ExpectedException(typeof(SolrClientParseException))]
        public void ExecuteSearchWithExtendedResultInvalidAutoFilterFormatTest()
        {
            //Arrange
            _configuration = new SolrConfiguration("http://192.168.0.115:8080/solr/TST_Default_Master", 5000);
            var query = new QueryBuilder(new SolrQuery("fiets pg aw kip 2 bla"))
            {
                Rows = 0,
                QueryParser = "lilu"
            };
            _mockSolrSchemaConnection.Setup(x => x.GetContent(It.IsAny<ConnectionData>())).Returns(TestResourceHelper.GetData("schema_search.json"));
            _solrSchemaParser = new SolrSchemaParser(_mockSolrSchemaConnection.Object);
            _mockSolrSearchConnection.Setup(x => x.PostToGetContent(It.IsAny<ConnectionData>(), It.IsAny<string>())).Returns(TestResourceHelper.GetData("li-extended-invalid3.json"));

            //Act
            _target = new SolrQueryExecutor(_queryGenerator, _mockSolrSearchConnection.Object, _solrSchemaParser, _solrResultParser);
            _target.Execute(query, _configuration);
        }

        /// <summary>
        /// Scenario: Test for search with extended result for invalid concept
        /// Expectation: Method should throw exception.
        ///</summary>
        [TestMethod]
        [ExpectedException(typeof(SolrClientParseException))]
        public void ExecuteSearchWithExtendedResultInvalidFormatMissingKeyValueConceptTest()
        {
            //Arrange
            _configuration = new SolrConfiguration("http://192.168.0.115:8080/solr/TST_Default_Master", 5000);
            var query = new QueryBuilder(new SolrQuery("fiets pg aw kip 2 bla"))
            {
                Rows = 0,
                QueryParser = "lilu"
            };
            _mockSolrSchemaConnection.Setup(x => x.GetContent(It.IsAny<ConnectionData>())).Returns(TestResourceHelper.GetData("schema_search.json"));
            _solrSchemaParser = new SolrSchemaParser(_mockSolrSchemaConnection.Object);
            _mockSolrSearchConnection.Setup(x => x.PostToGetContent(It.IsAny<ConnectionData>(), It.IsAny<string>())).Returns(TestResourceHelper.GetData("li-extended-invalid4.json"));

            //Act
            _target = new SolrQueryExecutor(_queryGenerator, _mockSolrSearchConnection.Object, _solrSchemaParser, _solrResultParser);
            _target.Execute(query, _configuration);
        }

        /// <summary>
        /// Scenario: Test for search with extended result for invalid json
        /// Expectation: Method should throw exception.
        ///</summary>
        [TestMethod]
        [ExpectedException(typeof(SolrClientParseException))]
        public void ExecuteSearchWithExtendedResultInvalidFormatMissingKeyConceptNodeTest()
        {
            //Arrange
            _configuration = new SolrConfiguration("http://192.168.0.115:8080/solr/TST_Default_Master", 5000);
            var query = new QueryBuilder(new SolrQuery("fiets pg aw kip 2 bla"))
            {
                Rows = 0,
                QueryParser = "lilu"
            };
            _mockSolrSchemaConnection.Setup(x => x.GetContent(It.IsAny<ConnectionData>())).Returns(TestResourceHelper.GetData("schema_search.json"));
            _solrSchemaParser = new SolrSchemaParser(_mockSolrSchemaConnection.Object);
            _mockSolrSearchConnection.Setup(x => x.PostToGetContent(It.IsAny<ConnectionData>(), It.IsAny<string>())).Returns(TestResourceHelper.GetData("li-extended-invalid5.json"));

            //Act
            _target = new SolrQueryExecutor(_queryGenerator, _mockSolrSearchConnection.Object, _solrSchemaParser, _solrResultParser);
            _target.Execute(query, _configuration);
        }

        /// <summary>
        /// Scenario: Test for search with extended result for invalid power filter
        /// Expectation: Method should throw exception.
        ///</summary>
        [TestMethod]
        [ExpectedException(typeof(SolrClientParseException))]
        public void ExecuteSearchWithExtendedResultInvalidPowerFilterFormatTest()
        {
            //Arrange
            _configuration = new SolrConfiguration("http://192.168.0.115:8080/solr/TST_Default_Master", 5000);
            var query = new QueryBuilder(new SolrQuery("fiets pg aw kip 2 bla"))
            {
                Rows = 0,
                QueryParser = "lilu"
            };
            _mockSolrSchemaConnection.Setup(x => x.GetContent(It.IsAny<ConnectionData>())).Returns(TestResourceHelper.GetData("schema_search.json"));
            _solrSchemaParser = new SolrSchemaParser(_mockSolrSchemaConnection.Object);
            _mockSolrSearchConnection.Setup(x => x.PostToGetContent(It.IsAny<ConnectionData>(), It.IsAny<string>())).Returns(TestResourceHelper.GetData("li-extended-invalid6.json"));

            //Act
            _target = new SolrQueryExecutor(_queryGenerator, _mockSolrSearchConnection.Object, _solrSchemaParser, _solrResultParser);
            _target.Execute(query, _configuration);
        }

        /// <summary>
        /// Scenario: Test for search with extended result for invalid top filter
        /// Expectation: Method should throw exception.
        ///</summary>
        [TestMethod]
        [ExpectedException(typeof(SolrClientParseException))]
        public void ExecuteSearchWithExtendedResultInvalidTopFilterFormatTest()
        {
            //Arrange
            _configuration = new SolrConfiguration("http://192.168.0.115:8080/solr/TST_Default_Master", 5000);
            var query = new QueryBuilder(new SolrQuery("fiets pg aw kip 2 bla"))
            {
                Rows = 0,
                QueryParser = "lilu"
            };
            _mockSolrSchemaConnection.Setup(x => x.GetContent(It.IsAny<ConnectionData>())).Returns(TestResourceHelper.GetData("schema_search.json"));
            _solrSchemaParser = new SolrSchemaParser(_mockSolrSchemaConnection.Object);
            _mockSolrSearchConnection.Setup(x => x.PostToGetContent(It.IsAny<ConnectionData>(), It.IsAny<string>())).Returns(TestResourceHelper.GetData("li-extended-invalid7.json"));

            //Act
            _target = new SolrQueryExecutor(_queryGenerator, _mockSolrSearchConnection.Object, _solrSchemaParser, _solrResultParser);
            _target.Execute(query, _configuration);
        }

        /// <summary>
        /// Scenario: Test for search with extended result for invalid concept json
        /// Expectation: Method should throw exception.
        ///</summary>
        [TestMethod]
        [ExpectedException(typeof(SolrClientParseException))]
        public void ExecuteSearchWithExtendedResultInvalidFormatMissingKeyValueConceptItemTest()
        {
            //Arrange
            _configuration = new SolrConfiguration("http://192.168.0.115:8080/solr/TST_Default_Master", 5000);
            var query = new QueryBuilder(new SolrQuery("fiets pg aw kip 2 bla"))
            {
                Rows = 0,
                QueryParser = "lilu"
            };
            _mockSolrSchemaConnection.Setup(x => x.GetContent(It.IsAny<ConnectionData>())).Returns(TestResourceHelper.GetData("schema_search.json"));
            _solrSchemaParser = new SolrSchemaParser(_mockSolrSchemaConnection.Object);
            _mockSolrSearchConnection.Setup(x => x.PostToGetContent(It.IsAny<ConnectionData>(), It.IsAny<string>())).Returns(TestResourceHelper.GetData("li-extended-invalid8.json"));

            //Act
            _target = new SolrQueryExecutor(_queryGenerator, _mockSolrSearchConnection.Object, _solrSchemaParser, _solrResultParser);
            _target.Execute(query, _configuration);
        }

        /// <summary>
        /// Scenario: Test for search with extended result for invalid concept json
        /// Expectation: Method should throw exception.
        ///</summary>
        [TestMethod]
        [ExpectedException(typeof(SolrClientParseException))]
        public void ExecuteSearchWithExtendedResultInvalidFormatMissingKeyConceptItemNodeTest()
        {
            //Arrange
            _configuration = new SolrConfiguration("http://192.168.0.115:8080/solr/TST_Default_Master", 5000);
            var query = new QueryBuilder(new SolrQuery("fiets pg aw kip 2 bla"))
            {
                Rows = 0,
                QueryParser = "lilu"
            };
            _mockSolrSchemaConnection.Setup(x => x.GetContent(It.IsAny<ConnectionData>())).Returns(TestResourceHelper.GetData("schema_search.json"));
            _solrSchemaParser = new SolrSchemaParser(_mockSolrSchemaConnection.Object);
            _mockSolrSearchConnection.Setup(x => x.PostToGetContent(It.IsAny<ConnectionData>(), It.IsAny<string>())).Returns(TestResourceHelper.GetData("li-extended-invalid9.json"));

            //Act
            _target = new SolrQueryExecutor(_queryGenerator, _mockSolrSearchConnection.Object, _solrSchemaParser, _solrResultParser);
            _target.Execute(query, _configuration);
        }

        /// <summary>
        /// Scenario: Test for search with extended result for invalid position json
        /// Expectation: Method should throw exception.
        ///</summary>
        [TestMethod]
        [ExpectedException(typeof(SolrClientParseException))]
        public void ExecuteSearchWithExtendedResultInvalidFormatMissingKeyValuePositionTest()
        {
            //Arrange
            _configuration = new SolrConfiguration("http://192.168.0.115:8080/solr/TST_Default_Master", 5000);
            var query = new QueryBuilder(new SolrQuery("fiets pg aw kip 2 bla"))
            {
                Rows = 0,
                QueryParser = "lilu"
            };
            _mockSolrSchemaConnection.Setup(x => x.GetContent(It.IsAny<ConnectionData>())).Returns(TestResourceHelper.GetData("schema_search.json"));
            _solrSchemaParser = new SolrSchemaParser(_mockSolrSchemaConnection.Object);
            _mockSolrSearchConnection.Setup(x => x.PostToGetContent(It.IsAny<ConnectionData>(), It.IsAny<string>())).Returns(TestResourceHelper.GetData("li-extended-invalid10.json"));

            //Act
            _target = new SolrQueryExecutor(_queryGenerator, _mockSolrSearchConnection.Object, _solrSchemaParser, _solrResultParser);
            _target.Execute(query, _configuration);
        }

        /// <summary>
        /// Scenario: Test for search with extended result for invalid position json
        /// Expectation: Method should throw exception.
        ///</summary>
        [TestMethod]
        [ExpectedException(typeof(SolrClientParseException))]
        public void ExecuteSearchWithExtendedResultInvalidFormatMissingKeyPositionNodeTest()
        {
            //Arrange
            _configuration = new SolrConfiguration("http://192.168.0.115:8080/solr/TST_Default_Master", 5000);
            var query = new QueryBuilder(new SolrQuery("fiets pg aw kip 2 bla"))
            {
                Rows = 0,
                QueryParser = "lilu"
            };
            _mockSolrSchemaConnection.Setup(x => x.GetContent(It.IsAny<ConnectionData>())).Returns(TestResourceHelper.GetData("schema_search.json"));
            _solrSchemaParser = new SolrSchemaParser(_mockSolrSchemaConnection.Object);
            _mockSolrSearchConnection.Setup(x => x.PostToGetContent(It.IsAny<ConnectionData>(), It.IsAny<string>())).Returns(TestResourceHelper.GetData("li-extended-invalid11.json"));

            //Act
            _target = new SolrQueryExecutor(_queryGenerator, _mockSolrSearchConnection.Object, _solrSchemaParser, _solrResultParser);
            _target.Execute(query, _configuration);
        }

        /// <summary>
        /// Scenario: Test for MoreLikeThis search
        /// Expectation: Result should match with expected data
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void ExecuteMoreLikeThisSearchTest()
        {
            //Arrange
            _configuration = new SolrConfiguration("http://192.168.0.1:8080/solr/TST_Default_Master", 5000);
            var query = new QueryBuilder(new SolrFieldQuery("ID", "54363653"))
            {
                Handler = Handler.MoreLikeThis,
                Fields = new List<string> {"ID", "Title_Text"},
                MoreLikeThis = new MoreLikeThisParameters
                {
                    MaximumDocumentFrequency = 10000,
                    MinimumDocumentFrequency = 2,
                    MinimumTermFrequency = 1,
                    MinimumWordLength = 2,
                    MaximumWordLength = 25,
                    MaximumNumberOfQueryTerms = 20,
                    IncludeMatch = true,
                    InterestingTerms = MoreLikeThisInterestingTerm.List
                }
            };
            query.MoreLikeThis.Fields.Add("Text_Text_2");

            _mockSolrSchemaConnection.Setup(x => x.GetContent(It.IsAny<ConnectionData>())).Returns(TestResourceHelper.GetData("schema_search.json"));
            _solrSchemaParser = new SolrSchemaParser(_mockSolrSchemaConnection.Object);
            _mockSolrSearchConnection.Setup(x => x.PostToGetContent(It.IsAny<ConnectionData>(), It.IsAny<string>())).Returns(TestResourceHelper.GetData("mlt_include_match.json"));

            //Act
            _target = new SolrQueryExecutor(_queryGenerator, _mockSolrSearchConnection.Object, _solrSchemaParser, _solrResultParser);
            var actual = _target.Execute(query, _configuration);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Header);
            Assert.AreEqual(0, actual.Header.Status);
            Assert.AreEqual(16, actual.Header.QueryTime);
            Assert.AreEqual(19084, actual.NumberFound);
            Assert.AreEqual(17, actual.InterestingTerms.Count);
            Assert.AreEqual(10, actual.Documents.Count);
            Assert.IsNotNull(actual.MoreLikeThisMatch);
            Assert.AreEqual(1, actual.MoreLikeThisMatch.NumberFound);
            Assert.AreEqual(1, actual.MoreLikeThisMatch.Documents.Count);
        }

        /// <summary>
        /// Scenario: Test for MoreLikeThis with details search
        /// Expectation: Result should match with expected data
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void ExecuteMoreLikeThisWithDetailsSearchTest()
        {
            //Arrange
            _configuration = new SolrConfiguration("http://192.168.0.1:8080/solr/TST_Default_Master", 5000);
            var query = new QueryBuilder(new SolrFieldQuery("ID", "54363653"))
            {
                Handler = Handler.MoreLikeThis,
                Fields = new List<string> { "ID", "Title_Text" },
                MoreLikeThis = new MoreLikeThisParameters
                {
                    MaximumDocumentFrequency = 10000,
                    MinimumDocumentFrequency = 2,
                    MinimumTermFrequency = 1,
                    MinimumWordLength = 2,
                    MaximumWordLength = 25,
                    MaximumNumberOfQueryTerms = 20,
                    IncludeMatch = false,
                    Boost = true,
                    InterestingTerms = MoreLikeThisInterestingTerm.Details
                }
            };
            query.MoreLikeThis.Fields.Add("Text_Text_2");

            _mockSolrSchemaConnection.Setup(x => x.GetContent(It.IsAny<ConnectionData>())).Returns(TestResourceHelper.GetData("schema_search.json"));
            _solrSchemaParser = new SolrSchemaParser(_mockSolrSchemaConnection.Object);
            _mockSolrSearchConnection.Setup(x => x.PostToGetContent(It.IsAny<ConnectionData>(), It.IsAny<string>())).Returns(TestResourceHelper.GetData("mlt_interestingterms_details.json"));

            //Act
            _target = new SolrQueryExecutor(_queryGenerator, _mockSolrSearchConnection.Object, _solrSchemaParser, _solrResultParser);
            var actual = _target.Execute(query, _configuration);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Header);
            Assert.AreEqual(0, actual.Header.Status);
            Assert.AreEqual(944, actual.Header.QueryTime);
            Assert.AreEqual(11432, actual.NumberFound);
            Assert.AreEqual(20, actual.InterestingTerms.Count);
            Assert.AreEqual(10, actual.Documents.Count);
        }

        /// <summary>
        /// Scenario: Test Execute with null query
        /// Expectation: Method should throw exception.
        ///</summary>
        [TestMethod]
        [ExpectedException(typeof(ArgumentNullException))]
        public void ExecuteWithNullQueryTest()
        {
            //Arrange
            _configuration = new SolrConfiguration("http://192.168.0.115:8080/solr/TST_Default_Master", 5000);
            _mockSolrSchemaConnection.Setup(x => x.GetContent(It.IsAny<ConnectionData>())).Returns(TestResourceHelper.GetData("schema_search.json"));
            _solrSchemaParser = new SolrSchemaParser(_mockSolrSchemaConnection.Object);
            _mockSolrSearchConnection.Setup(x => x.PostToGetContent(It.IsAny<ConnectionData>(), It.IsAny<string>())).Returns(TestResourceHelper.GetData("li-extended-invalid1.json"));

            //Act
            _target = new SolrQueryExecutor(_queryGenerator, _mockSolrSearchConnection.Object, _solrSchemaParser, _solrResultParser);
            _target.Execute(null, _configuration);
        }

        /// <summary>
        /// Scenario: Test Execute with null Configuration
        /// Expectation: Method should throw exception.
        ///</summary>
        [TestMethod]
        [ExpectedException(typeof(ArgumentNullException))]
        public void ExecuteWithNullConfigurationTest()
        {
            //Arrange
            var query = new QueryBuilder(new SolrQuery("fiets pg aw kip 2 bla"))
            {
                Rows = 0,
                QueryParser = "lilu"
            };
            _mockSolrSchemaConnection.Setup(x => x.GetContent(It.IsAny<ConnectionData>())).Returns(TestResourceHelper.GetData("schema_search.json"));
            _solrSchemaParser = new SolrSchemaParser(_mockSolrSchemaConnection.Object);
            _mockSolrSearchConnection.Setup(x => x.PostToGetContent(It.IsAny<ConnectionData>(), It.IsAny<string>())).Returns(TestResourceHelper.GetData("li-extended-invalid1.json"));

            //Act
            _target = new SolrQueryExecutor(_queryGenerator, _mockSolrSearchConnection.Object, _solrSchemaParser, _solrResultParser);
            _target.Execute(query, null);
        }

        /// <summary>
        /// Scenario: Test for search with top scenario
        /// Expectation: Result should match with expected data
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void ExecuteSearchWithTopScenarioTest()
        {
            //Arrange
            _configuration = new SolrConfiguration("http://192.168.0.115:8080/solr/TST_Default_Master", 5000);
            var query = new QueryBuilder(new SolrQuery("pg gw"))
            {
                Rows = 0,
                QueryParser = "lithes"
            };
            _mockSolrSchemaConnection.Setup(x => x.GetContent(It.IsAny<ConnectionData>())).Returns(TestResourceHelper.GetData("schema_search.json"));
            _solrSchemaParser = new SolrSchemaParser(_mockSolrSchemaConnection.Object);
            _mockSolrSearchConnection.Setup(x => x.PostToGetContent(It.IsAny<ConnectionData>(), It.IsAny<string>())).Returns(TestResourceHelper.GetData("li-topscenarios.json"));

            //Act
            _target = new SolrQueryExecutor(_queryGenerator, _mockSolrSearchConnection.Object, _solrSchemaParser, _solrResultParser);
            var actual = _target.Execute(query, _configuration);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.ExtendedResult);
            Assert.AreEqual(1, actual.ExtendedResult.TopResults.Count);
            Assert.AreEqual(0, actual.ExtendedResult.AutoFilters.Count);
            Assert.AreEqual(0, actual.ExtendedResult.PowerFilters.Count);
            Assert.AreEqual(1, actual.ExtendedResult.TopScenarios.Count);
            Assert.IsNotNull(actual.ExtendedResult.QueryTerms);
            Assert.AreEqual("ScenarioSearch/0", actual.ExtendedResult.TopScenarios.ElementAt(0).Id);
            Assert.AreEqual("Parlementaire geschiedenis", actual.ExtendedResult.TopScenarios.ElementAt(0).Value);
            Assert.AreEqual("LAW_HISTORY", actual.ExtendedResult.TopScenarios.ElementAt(0).Filter);
            Assert.AreEqual("+", actual.ExtendedResult.TopScenarios.ElementAt(0).Occur);
            var queryTerms = actual.ExtendedResult.QueryTerms.ToList();
            Assert.AreEqual(1, queryTerms[0].Concepts.Count);
        }

        /// <summary>
        /// Scenario: Test for search with extended result for invalid TopScenario
        /// Expectation: Method should throw exception.
        ///</summary>
        [TestMethod]
        [ExpectedException(typeof(SolrClientParseException))]
        public void ExecuteSearchWithExtendedResultInvalidTopScenarioFormatTest()
        {
            //Arrange
            _configuration = new SolrConfiguration("http://192.168.0.115:8080/solr/TST_Default_Master", 5000);
            var query = new QueryBuilder(new SolrQuery("pg gw"))
            {
                Rows = 0,
                QueryParser = "lilu"
            };
            _mockSolrSchemaConnection.Setup(x => x.GetContent(It.IsAny<ConnectionData>())).Returns(TestResourceHelper.GetData("schema_search.json"));
            _solrSchemaParser = new SolrSchemaParser(_mockSolrSchemaConnection.Object);
            _mockSolrSearchConnection.Setup(x => x.PostToGetContent(It.IsAny<ConnectionData>(), It.IsAny<string>())).Returns(TestResourceHelper.GetData("li-extended-invalid12.json"));

            //Act
            _target = new SolrQueryExecutor(_queryGenerator, _mockSolrSearchConnection.Object, _solrSchemaParser, _solrResultParser);
            _target.Execute(query, _configuration);
        }

        /// <summary>
        /// Scenario: Test for search with extended result for invalid TopScenario
        /// Expectation: Result should match with expected data
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void ExecuteSearchWithExtendedResultInvalidTopScenarioTest()
        {
            //Arrange
            _configuration = new SolrConfiguration("http://192.168.0.115:8080/solr/TST_Default_Master", 5000);
            var query = new QueryBuilder(new SolrQuery("pg gw"))
            {
                Rows = 0,
                QueryParser = "lithes"
            };
            _mockSolrSchemaConnection.Setup(x => x.GetContent(It.IsAny<ConnectionData>())).Returns(TestResourceHelper.GetData("schema_search.json"));
            _solrSchemaParser = new SolrSchemaParser(_mockSolrSchemaConnection.Object);
            _mockSolrSearchConnection.Setup(x => x.PostToGetContent(It.IsAny<ConnectionData>(), It.IsAny<string>())).Returns(TestResourceHelper.GetData("li-extended-invalid13.json"));

            //Act
            _target = new SolrQueryExecutor(_queryGenerator, _mockSolrSearchConnection.Object, _solrSchemaParser, _solrResultParser);
            var actual = _target.Execute(query, _configuration);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.ExtendedResult);
            Assert.AreEqual(1, actual.ExtendedResult.TopResults.Count);
            Assert.AreEqual(0, actual.ExtendedResult.AutoFilters.Count);
            Assert.AreEqual(0, actual.ExtendedResult.PowerFilters.Count);
            Assert.AreEqual(0, actual.ExtendedResult.TopScenarios.Count);
        }

        /// <summary>
        /// Scenario: Test facet range
        /// Expectation: Result should be same as expected
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void ExecuteSearchFacetRangeTest()
        {
            //Arrange
            _configuration = new SolrConfiguration("http://192.168.0.1:8080/solr/TST_Default_Master", 5000);
            var query = new QueryBuilder(SolrQuery.All)
            {
                Rows = 0,
                Facet = new FacetParameters
                {
                    Facets = new ISolrFacet[]
                    {
                        new SolrFacetRange("DatePublication", new SolrDate(new DateTime(1990, 01, 01), true), new SolrDate(new DateTime(2020, 12, 31), true))
                        {
                            Gap = "+1YEAR",
                            MinCount = 1
                        },
                        new SolrFacetRange("DateEnactment", new SolrDate(new DateTime(2000, 01, 01), true), "NOW")
                        {
                            Gap = "+1YEAR",
                            MinCount = 1
                        }
                    }
                }
            };
            _mockSolrSchemaConnection.Setup(x => x.GetContent(It.IsAny<ConnectionData>())).Returns(TestResourceHelper.GetData("schema_search.json"));
            _solrSchemaParser = new SolrSchemaParser(_mockSolrSchemaConnection.Object);
            _mockSolrSearchConnection.Setup(x => x.PostToGetContent(It.IsAny<ConnectionData>(), It.IsAny<string>())).Returns(TestResourceHelper.GetData("search_result_facetrange.json"));

            //Act
            _target = new SolrQueryExecutor(_queryGenerator, _mockSolrSearchConnection.Object, _solrSchemaParser, _solrResultParser);
            var actual = _target.Execute(query, _configuration);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Header);
            Assert.AreEqual(0, actual.Header.Status);
            Assert.AreEqual(1466827, actual.NumberFound);
            Assert.AreEqual(null, actual.Documents);
            Assert.IsNotNull(actual.FacetQueries);
            Assert.AreEqual(0, actual.FacetQueries.Count);
            Assert.AreEqual(0, actual.FacetFields.Count);
            Assert.AreEqual(0, actual.FacetPivots.Count);
            Assert.AreEqual(2, actual.FacetRanges.Count);
            Assert.AreEqual(31, actual.FacetRanges["DatePublication"].Count);
            Assert.AreEqual(21, actual.FacetRanges["DateEnactment"].Count);
        }

        #endregion
    }
}
