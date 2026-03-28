using LI.Core.Extensions;
using LI.SolrClient.Core;
using LI.SolrClient.Query;
using LI.SolrClient.Query.FieldSerializers;
using LI.SolrClient.Query.QuerySerializers;
using LI.SolrClient.Search;
using LI.SolrClient.Search.Facet;
using LI.SolrClient.Search.Facet.FacetSerializers;
using LI.SolrClient.Search.Parameters;
using LI.SolrClient.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Linq;

namespace LI.SolrClient.Test.Search
{
    /// <summary>
    /// Query generator test class
    /// </summary>
    [TestClass]
    public class QueryGeneratorTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The query serializer
        /// </summary>
        private ISolrQuerySerializer _querySerializer;

        /// <summary>
        /// The facet serializer
        /// </summary>
        private ISolrFacetSerializer _facetSerializer;

        /// <summary>
        /// The target
        /// </summary>
        private IQueryGenerator _target;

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
            _querySerializer = new DefaultQuerySerializer(new DefaultFieldSerializer());
            _facetSerializer = new DefaultFacetSerializer(_querySerializer, new DefaultFieldSerializer());
            _target = new QueryGenerator(_querySerializer, _facetSerializer);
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
        /// Scenario: Test for GetAllParameters method with q, qt, start, row
        /// Expectation: Actual result should match assert check
        ///</summary>
        [TestMethod]
        public void GetAllParametersSimpleTest()
        {
            //Arrange
            var queryBuilder = new QueryBuilder(SolrQuery.All)
                {
                    RequestHandler = "LI",
                    Start = 10,
                    Rows = 20
                };

            //Act
            IEnumerable<KeyValuePair<string, string>> actual = _target.GetAllParameters(queryBuilder).ToList();

            //Assert
            Assert.AreEqual(5, actual.Count());
            Assert.IsTrue(actual.Contains(KeyValuePairHelper.Create(QueryStringParameter.Query, "*:*")), "Query doesn't match");
            Assert.IsTrue(actual.Contains(KeyValuePairHelper.Create(QueryStringParameter.EchoParams, "none")), "EchoParams doesn't match");
            Assert.IsTrue(actual.Contains(KeyValuePairHelper.Create(QueryStringParameter.RequestHandler, "LI")), "RequestHandler doesn't match");
            Assert.IsTrue(actual.Contains(KeyValuePairHelper.Create(QueryStringParameter.Start, "10")), "Start doesn't match");
            Assert.IsTrue(actual.Contains(KeyValuePairHelper.Create(QueryStringParameter.Rows, "20")), "Rows doesn't match");
        }

        /// <summary>
        /// Scenario: Test for GetAllParameters method with q, qt, start, row
        /// Expectation: Actual result should match assert check
        ///</summary>
        [TestMethod]
        public void GetAllParametersWhenSolrCloudNodesSetTest()
        {
            //Arrange
            var queryBuilder = new QueryBuilder(SolrQuery.All)
            {
                RequestHandler = "LI",
                Start = 10,
                Rows = 20,
                ShardParameters = new ShardParameters(ShardSeparator.LoadBalance, new List<string> { "be-solr-x01:8983/solr/Legal", "be-solr-x02:8983/solr/Legal" })
            };

            //Act
            IEnumerable<KeyValuePair<string, string>> actual = _target.GetAllParameters(queryBuilder).ToList();

            //Assert
            Assert.AreEqual(6, actual.Count());
            Assert.IsTrue(actual.Contains(KeyValuePairHelper.Create(QueryStringParameter.Query, "*:*")), "Query doesn't match");
            Assert.IsTrue(actual.Contains(KeyValuePairHelper.Create(QueryStringParameter.EchoParams, "none")), "EchoParams doesn't match");
            Assert.IsTrue(actual.Contains(KeyValuePairHelper.Create(QueryStringParameter.RequestHandler, "LI")), "RequestHandler doesn't match");
            Assert.IsTrue(actual.Contains(KeyValuePairHelper.Create(QueryStringParameter.Start, "10")), "Start doesn't match");
            Assert.IsTrue(actual.Contains(KeyValuePairHelper.Create(QueryStringParameter.Rows, "20")), "Rows doesn't match");
            Assert.IsTrue(actual.Contains(KeyValuePairHelper.Create(QueryStringParameter.Shards, "be-solr-x01:8983/solr/Legal|be-solr-x02:8983/solr/Legal")), "Shards doesn't match.");
        }

        /// <summary>
        /// Scenario: Test for GetAllParameters method
        /// Expectation: Actual result should match expectation
        ///</summary>
        [TestMethod]
        public void GetAllParametersFullTest()
        {
            //Arrange
            var documents = new[] {"145236", "145237"};
            var sourceExcludeFacetQuery = new SolrFacetQuery(new SolrMultipleValueFieldQuery("ID", documents) {Operator = QueryOperator.Or}, "SOURCE_COLLECTION|4803|LEGI-7348-Bookshelf");
            sourceExcludeFacetQuery.ExcludedTags.Add("fc");
            var queryBuilder = new QueryBuilder(new SolrFieldQuery("Source", "Recht.nl"))
                {
                    RequestHandler = "LI",
                    Start = 10,
                    Rows = 20,
                    OrderBy = new[] { new SortOrder("Publisher"), new SortOrder("Source") },
                    Fields = new[] { "ID", "Publisher", "Source" },
                    QueryOperator = QueryOperator.And,
                    DefaultField = "Text_Text_2",
                    QueryParser = QueryParser.DisMax,
                    QueryFields = new List<QueryField>
                        {
                            new QueryField("Title_Text_2", 5.0),
                            new QueryField("Summary_Text_2", 0.7),
                            new QueryField("Text_Text_2")
                        },
                    Facet = new FacetParameters
                        {
                            Facets = new ISolrFacet[]
                                {
                                    new SolrFacetQuery(new SolrRangeQuery<int>("PublicationYear", 2002, 2010), "PublicationYear|1"),
                                    sourceExcludeFacetQuery,
                                    new SolrFacetField("DocumentTypes"),
                                    new SolrFacetField("Source")
                                        {
                                            Prefix = new List<string>{ "Ass" },
                                            Limit = 1,
                                            Offset = 2,
                                            MinCount = 1,
                                            Sort = FacetSortOrder.Count
                                        }
                                },
                            Limit = 2,
                            Offset = 3,
                            MinCount = 2,
                            Prefix = "NJ",
                            Sort = FacetSortOrder.Index
                        },
                    ShardParameters = new ShardParameters(ShardSeparator.LoadBalance, new List<string> { "be-solr-x01:8983/solr/Legal", "be-solr-x02:8983/solr/Legal" }),
                    FilterQueries = new ISolrQuery[]
                        {
                            new SolrFieldQuery("Source", "AI").Not(),
                            new SolrHasValueQuery("Publisher")
                        },
                    ExtraParams = new[]
                        {
                            new KeyValuePair<string, string>("dummy", "true")
                        }
                };


            //Act
            IEnumerable<KeyValuePair<string, string>> actual = _target.GetAllParameters(queryBuilder).ToList();

            //Assert
            Assert.AreEqual(30, actual.Count());
            Assert.IsTrue(actual.Contains(KeyValuePairHelper.Create(QueryStringParameter.Query, "Source:(\"Recht.nl\")")), "Query doesn't match");
            Assert.IsTrue(actual.Contains(KeyValuePairHelper.Create(QueryStringParameter.EchoParams, "none")), "EchoParams doesn't match");
            Assert.IsTrue(actual.Contains(KeyValuePairHelper.Create(QueryStringParameter.RequestHandler, "LI")), "RequestHandler doesn't match");
            Assert.IsTrue(actual.Contains(KeyValuePairHelper.Create(QueryStringParameter.Start, "10")), "Start doesn't match");
            Assert.IsTrue(actual.Contains(KeyValuePairHelper.Create(QueryStringParameter.Rows, "20")), "Rows doesn't match");
            Assert.IsTrue(actual.Contains(KeyValuePairHelper.Create(QueryStringParameter.QueryOperator, QueryOperator.And)), "QueryOperator doesn't match");
            Assert.IsTrue(actual.Contains(KeyValuePairHelper.Create(QueryStringParameter.DefaultField, "Text_Text_2")), "DefaultField doesn't match");
            Assert.IsTrue(actual.Contains(KeyValuePairHelper.Create(QueryStringParameter.QueryParser, QueryParser.DisMax)), "QueryParser doesn't match");
            Assert.IsTrue(actual.Contains(KeyValuePairHelper.Create(QueryStringParameter.QueryField, "Title_Text_2^5 Summary_Text_2^0.7 Text_Text_2")), "QueryField doesn't match");
            Assert.IsTrue(actual.Contains(KeyValuePairHelper.Create(QueryStringParameter.Sort, "Publisher asc,Source asc")), "Sort doesn't match");
            Assert.IsTrue(actual.Contains(KeyValuePairHelper.Create(QueryStringParameter.Field, "ID,Publisher,Source")), "Field doesn't match");
            Assert.IsTrue(actual.Contains(KeyValuePairHelper.Create(QueryStringParameter.Shards, "be-solr-x01:8983/solr/Legal|be-solr-x02:8983/solr/Legal")), "Shards doesn't match");
            Assert.IsTrue(actual.Contains(KeyValuePairHelper.Create(QueryStringParameter.Filter, "NOT Source:(\"AI\")")), "Filter1 doesn't match");
            Assert.IsTrue(actual.Contains(KeyValuePairHelper.Create(QueryStringParameter.Filter, "Publisher:[* TO *]")), "Filter2 doesn't match");
            Assert.IsTrue(actual.Contains(KeyValuePairHelper.Create(QueryStringParameter.Facet, "true")), "Facet doesn't match");
            Assert.IsTrue(actual.Contains(KeyValuePairHelper.Create(QueryStringParameter.FacetQuery, "{!key=\"PublicationYear|1\"}PublicationYear:[2002 TO 2010]")), "FacetQuery doesn't match");
            Assert.IsTrue(actual.Contains(KeyValuePairHelper.Create(QueryStringParameter.FacetQuery, "{!ex=fc key=\"SOURCE_COLLECTION|4803|LEGI-7348-Bookshelf\"}ID:(\"145236\" OR \"145237\")")), "FacetQuery doesn't match");
            Assert.IsTrue(actual.Contains(KeyValuePairHelper.Create(QueryStringParameter.FacetField, "DocumentTypes")), "FacetField doesn't match");
            Assert.IsTrue(actual.Contains(KeyValuePairHelper.Create(QueryStringParameter.FacetField, "Source")), "FacetField2 doesn't match");
            Assert.IsTrue(actual.Contains(KeyValuePairHelper.Create("f.Source." + QueryStringParameter.FacetLimit, "1")), "f.FacetLimit doesn't match");
            Assert.IsTrue(actual.Contains(KeyValuePairHelper.Create("f.Source." + QueryStringParameter.FacetOffset, "2")), "f.FacetOffset doesn't match");
            Assert.IsTrue(actual.Contains(KeyValuePairHelper.Create("f.Source." + QueryStringParameter.FacetMinimumCount, "1")), "f.FacetMinimumCount doesn't match");
            Assert.IsTrue(actual.Contains(KeyValuePairHelper.Create("f.Source." + QueryStringParameter.FacetPrefix, "Ass")), "f.FacetPrefix doesn't match");
            Assert.IsTrue(actual.Contains(KeyValuePairHelper.Create("f.Source." + QueryStringParameter.FacetSort, FacetSortOrder.Count)), "f.FacetSort doesn't match");
            Assert.IsTrue(actual.Contains(KeyValuePairHelper.Create(QueryStringParameter.FacetLimit, "2")), "FacetLimit doesn't match");
            Assert.IsTrue(actual.Contains(KeyValuePairHelper.Create(QueryStringParameter.FacetOffset, "3")), "FacetOffset doesn't match");
            Assert.IsTrue(actual.Contains(KeyValuePairHelper.Create(QueryStringParameter.FacetMinimumCount, "2")), "FacetMinimumCount doesn't match");
            Assert.IsTrue(actual.Contains(KeyValuePairHelper.Create(QueryStringParameter.FacetPrefix, "NJ")), "FacetPrefix doesn't match");
            Assert.IsTrue(actual.Contains(KeyValuePairHelper.Create(QueryStringParameter.FacetSort, FacetSortOrder.Index)), "FacetSort doesn't match");
            Assert.IsTrue(actual.Contains(KeyValuePairHelper.Create("dummy", "true")), "dummy doesn't match");
        }

        /// <summary>
        /// Scenario: Test for GetAllParameters method with function query
        /// Expectation: Actual result should match expectation
        ///</summary>
        [TestMethod]
        public void GetAllParametersWithFunctionQueryTest()
        {
            //Arrange
            var queryBuilder = new QueryBuilder(new SolrFunctionQuery(SolrQuery.All, "{!func}map(query($highRankQ),0,0,0.00001,100)"))
                {
                    Start = 0,
                    Rows = 10,
                    ExtraQueries = new[]
                        {
                            new KeyValuePair<string, ISolrQuery>("highRankQ", new SolrFieldQuery("SourceType", "JOURNAL") && new SolrHasValueQuery("IssueNumber"))
                        }
                };


            //Act
            IEnumerable<KeyValuePair<string, string>> actual = _target.GetAllParameters(queryBuilder).ToList();

            //Assert
            Assert.AreEqual(5, actual.Count());
            Assert.IsTrue(actual.Contains(KeyValuePairHelper.Create(QueryStringParameter.Query, "*:* _val_:\"{!func}map(query($highRankQ),0,0,0.00001,100)\"")), "Query doesn't match");
            Assert.IsTrue(actual.Contains(KeyValuePairHelper.Create(QueryStringParameter.EchoParams, "none")), "EchoParams doesn't match");
            Assert.IsTrue(actual.Contains(KeyValuePairHelper.Create(QueryStringParameter.Start, "0")), "Start doesn't match");
            Assert.IsTrue(actual.Contains(KeyValuePairHelper.Create(QueryStringParameter.Rows, "10")), "Rows doesn't match");
            Assert.IsTrue(actual.Contains(KeyValuePairHelper.Create("highRankQ", "(SourceType:(\"JOURNAL\") AND IssueNumber:[* TO *])")), "highRankQ doesn't match");
        }

        /// <summary>
        /// Scenario: Test for GetAllParameters method with result collapsing
        /// Expectation: Actual result should match expectation
        ///</summary>
        [TestMethod]
        public void GetAllParametersWithResultCollapsingTest()
        {
            //Arrange
            var queryBuilder = new QueryBuilder(SolrQuery.All)
            {
                Start = 0,
                Rows = 10,
                ResultCollapsing = new ResultCollapsingParameters("Source_FC")
                {
                    NullPolicy = ResultCollapsingNullPolicy.Expand,
                    OrderBy = new[] {new SortOrder("Publisher"), new SortOrder("Source", SortingDirection.Desc)},
                    Hint = "top_fc",
                    Size = 100,
                    Min = "PublicationYear",
                    Max = "PublicationYear"
                }
            };


            //Act
            IEnumerable<KeyValuePair<string, string>> actual = _target.GetAllParameters(queryBuilder).ToList();

            //Assert
            Assert.AreEqual(5, actual.Count());
            Assert.IsTrue(actual.Contains(KeyValuePairHelper.Create(QueryStringParameter.Query, "*:*")), "Query doesn't match");
            Assert.IsTrue(actual.Contains(KeyValuePairHelper.Create(QueryStringParameter.Filter, "{!collapse field=Source_FC min=PublicationYear max=PublicationYear nullPolicy=expand hint=top_fc size=100 sort='Publisher asc,Source desc'}")), "filter doesn't match");
        }

        /// <summary>
        /// Scenario: Test for GetAllParameters method with result expanding
        /// Expectation: Actual result should match expectation
        ///</summary>
        [TestMethod]
        public void GetAllParametersWithResultExpandingTest()
        {
            //Arrange
            var queryBuilder = new QueryBuilder(SolrQuery.All)
            {
                Start = 0,
                Rows = 10,
                ResultCollapsing = new ResultCollapsingParameters("Source_FC")
                {
                    NullPolicy = ResultCollapsingNullPolicy.Expand
                },
                ResultExpanding = new ResultExpandingParameters
                {
                    Rows = 1,
                    Query = new SolrFieldQuery("Source", "NJ"),
                    FilterQueries = new ISolrQuery[]
                    {
                        new SolrFieldQuery("DocumentVisibility", "SOURCE"),
                        new SolrFieldQuery("SourceType", "Book")
                    },
                    OrderBy = new[] {new SortOrder("Publisher"), new SortOrder("Source", SortingDirection.Desc)}
                }
            };
            queryBuilder.ResultCollapsing.Tags.Add("Tag1");

            //Act
            IEnumerable<KeyValuePair<string, string>> actual = _target.GetAllParameters(queryBuilder).ToList();

            //Assert
            Assert.AreEqual(11, actual.Count());
            Assert.IsTrue(actual.Contains(KeyValuePairHelper.Create(QueryStringParameter.Query, "*:*")), "Query doesn't match");
            Assert.IsTrue(actual.Contains(KeyValuePairHelper.Create(QueryStringParameter.Filter, "{!tag=Tag1}{!collapse field=Source_FC nullPolicy=expand}")), "Filter doesn't match");
            Assert.IsTrue(actual.Contains(KeyValuePairHelper.Create(QueryStringParameter.Expand, "true")), "Expand doesn't match");
            Assert.IsTrue(actual.Contains(KeyValuePairHelper.Create(QueryStringParameter.ExpandRows, "1")), "ExpandRows doesn't match");
            Assert.IsTrue(actual.Contains(KeyValuePairHelper.Create(QueryStringParameter.ExpandQuery, "Source:(\"NJ\")")), "ExpandQuery doesn't match");
            Assert.IsTrue(actual.Contains(KeyValuePairHelper.Create(QueryStringParameter.ExpandFilter, "DocumentVisibility:(\"SOURCE\")")), "ExpandFilter doesn't match");
            Assert.IsTrue(actual.Contains(KeyValuePairHelper.Create(QueryStringParameter.ExpandFilter, "SourceType:(\"Book\")")), "ExpandFilter doesn't match");
            Assert.IsTrue(actual.Contains(KeyValuePairHelper.Create(QueryStringParameter.ExpandSort, "Publisher asc,Source desc")), "ExpandSort doesn't match");
        }

        /// <summary>
        /// Scenario: Test for GetAllParameters method with invalid QueryOperator
        /// Expectation: Actual result should match expectation
        ///</summary>
        [TestMethod]
        public void GetAllParametersWithInvalidQueryOperatorTest()
        {
            //Arrange
            var queryBuilder = new QueryBuilder(SolrQuery.All)
            {
                RequestHandler = "LI",
                Start = 10,
                Rows = 20,
                QueryOperator = "DUMMY"
            };

            //Act
            IEnumerable<KeyValuePair<string, string>> actual = _target.GetAllParameters(queryBuilder).ToList();

            //Assert
            Assert.AreEqual(5, actual.Count());
        }

        /// <summary>
        /// Scenario: Test for GetAllParameters method
        /// Expectation: Actual result should match expectation
        ///</summary>
        [TestMethod]
        public void GetAllParametersWithDisMaxAllTest()
        {
            //Arrange
            var queryBuilder = new QueryBuilder(SolrQuery.All)
                {
                    RequestHandler = "LI",
                    Start = 10,
                    Rows = 20,
                    QueryOperator = QueryOperator.And,
                    DefaultField = "Text_Text_2",
                    QueryParser = QueryParser.DisMax,
                    QueryFields = new List<QueryField>
                        {
                            new QueryField("Title_Text_2", 5.0),
                            new QueryField("Summary_Text_2", 0.7),
                            new QueryField("Text_Text_2")
                        },
                    ExcludedFilterQueries = new List<ISolrQuery>
                        {
                            new SolrQuery("Source:NJ")
                        },
                    Caller = "basic-search"
                };


            //Act
            IEnumerable<KeyValuePair<string, string>> actual = _target.GetAllParameters(queryBuilder).ToList();

            //Assert
            Assert.AreEqual(11, actual.Count());
            Assert.IsFalse(actual.Contains(KeyValuePairHelper.Create(QueryStringParameter.Query, "*:*")), "Query doesn't match");
            Assert.IsTrue(actual.Contains(KeyValuePairHelper.Create(QueryStringParameter.AlternativeQuery, "*:*")), "Alternative query doesn't match");
            Assert.IsTrue(actual.Contains(KeyValuePairHelper.Create(QueryStringParameter.EchoParams, "none")), "EchoParams doesn't match");
            Assert.IsTrue(actual.Contains(KeyValuePairHelper.Create(QueryStringParameter.RequestHandler, "LI")), "RequestHandler doesn't match");
            Assert.IsTrue(actual.Contains(KeyValuePairHelper.Create(QueryStringParameter.Start, "10")), "Start doesn't match");
            Assert.IsTrue(actual.Contains(KeyValuePairHelper.Create(QueryStringParameter.Rows, "20")), "Rows doesn't match");
            Assert.IsTrue(actual.Contains(KeyValuePairHelper.Create(QueryStringParameter.QueryOperator, QueryOperator.And)), "QueryOperator doesn't match");
            Assert.IsTrue(actual.Contains(KeyValuePairHelper.Create(QueryStringParameter.DefaultField, "Text_Text_2")), "DefaultField doesn't match");
            Assert.IsTrue(actual.Contains(KeyValuePairHelper.Create(QueryStringParameter.QueryParser, QueryParser.DisMax)), "QueryParser doesn't match");
            Assert.IsTrue(actual.Contains(KeyValuePairHelper.Create(QueryStringParameter.QueryField, "Title_Text_2^5 Summary_Text_2^0.7 Text_Text_2")), "QueryField doesn't match");
            Assert.IsTrue(actual.Contains(KeyValuePairHelper.Create(QueryStringParameter.ExcludedFilter, "Source:NJ")), "ExcludedFilter doesn't match");
            Assert.IsTrue(actual.Contains(KeyValuePairHelper.Create(QueryStringParameter.Caller, "basic-search")), "Caller doesn't match");
        }

        /// <summary>
        /// Scenario: Test for GetAllParameters method with Highlighting
        /// Expectation: Actual result should match expectation
        ///</summary>
        [TestMethod]
        public void GetAllParametersWithHighlightingTest()
        {
            //Arrange
            var queryBuilder = new QueryBuilder(new SolrQuery("recht"))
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
                            Query = new SolrQuery("test"),
                            QueryParser = QueryParser.DisMax,
                            Fields = new[] {"Title_Text_2", "Text_Text_2"},
                            Snippets = 10,
                            FragmentSize = 3535,
                            MergeContiguous = false,
                            RequireFieldMatch = true,
                            MaxAnalyzedChars = 51200,
                            MaxMultivaluedToExamine = 53365,
                            MaxMultivaluedToMatch = 45353,
                            AlternateField = "Summary_Text_2",
                            MaxAlternateFieldLength = 0,
                            HighlightAlternate = true,
                            Formatter = "simple",
                            SimplePreFormatter = "<em>",
                            SimplePostFormatter = "</em>",
                            Fragmenter = "gap",
                            UsePhraseHighlighter = true,
                            HighlightMultipleTerm = true,
                            RegexSlop = 0.6,
                            RegexPattern = "\\d*",
                            RegexMaxAnalyzedChars = 10000,
                            PreserveMultiple = false,
                            UseFastVectorHighlighter = true,
                            TagPre = "<em>",
                            TagPost = "</em>",
                            PhraseLimit = 100,
                            FragListBuilder = "weighted",
                            FragmentsBuilder = "default",
                            TagEllipsis = "...",
                            MultivaluedSeparatorChar = " ",
                            DefaultSummary = true,
                            Encoder = "simple",
                            ScoreK1 = 1.2,
                            ScoreB = 0.75,
                            ScorePivot = 87,
                            BsLanguage = "nl",
                            BsCountry = "nl",
                            BsVariant = ".",
                            BsType = "WORD"
                        },
                    FilterQueries = new ISolrQuery[]
                        {
                            new SolrNoCacheQuery(new SolrFieldQuery("ID", "24413554"))
                        }
                };


            //Act
            IEnumerable<KeyValuePair<string, string>> actual = _target.GetAllParameters(queryBuilder).ToList();

            //Assert
            Assert.AreEqual(51, actual.Count());
            Assert.IsTrue(actual.Contains(KeyValuePairHelper.Create(QueryStringParameter.Query, "recht")), "Query doesn't match");
            Assert.IsTrue(actual.Contains(KeyValuePairHelper.Create(QueryStringParameter.EchoParams, "none")), "EchoParams doesn't match");
            Assert.IsTrue(actual.Contains(KeyValuePairHelper.Create(QueryStringParameter.RequestHandler, "LI")), "RequestHandler doesn't match");
            Assert.IsTrue(actual.Contains(KeyValuePairHelper.Create(QueryStringParameter.Start, "0")), "Start doesn't match");
            Assert.IsTrue(actual.Contains(KeyValuePairHelper.Create(QueryStringParameter.Rows, "1")), "Rows doesn't match");
            Assert.IsTrue(actual.Contains(KeyValuePairHelper.Create(QueryStringParameter.QueryOperator, QueryOperator.And)), "QueryOperator doesn't match");
            Assert.IsTrue(actual.Contains(KeyValuePairHelper.Create(QueryStringParameter.DefaultField, "Text_Text_2")), "DefaultField doesn't match");
            Assert.IsTrue(actual.Contains(KeyValuePairHelper.Create(QueryStringParameter.QueryParser, QueryParser.DisMax)), "QueryParser doesn't match");
            Assert.IsTrue(actual.Contains(KeyValuePairHelper.Create(QueryStringParameter.QueryField, "Title_Text_2^5 Text_Text_2")), "QueryField doesn't match");
            Assert.IsTrue(actual.Contains(KeyValuePairHelper.Create(QueryStringParameter.Filter, "{!cache=false}ID:(\"24413554\")")), "Filter doesn't match");

            Assert.IsTrue(actual.Contains(KeyValuePairHelper.Create(QueryStringParameter.Highlighting, "true")), "Highlighting doesn't match");
            Assert.IsTrue(actual.Contains(KeyValuePairHelper.Create(QueryStringParameter.HighlightingQueryParser, QueryParser.DisMax)), "HighlightingQueryParser doesn't match");
            Assert.IsTrue(actual.Contains(KeyValuePairHelper.Create(QueryStringParameter.HighlightingQuery, "test")), "HighlightingQuery doesn't match");
            Assert.IsTrue(actual.Contains(KeyValuePairHelper.Create(QueryStringParameter.HighlightingFields, "Title_Text_2,Text_Text_2")), "HighlightingFields doesn't match");
            Assert.IsTrue(actual.Contains(KeyValuePairHelper.Create(QueryStringParameter.HighlightingAlternateField, "Summary_Text_2")), "HighlightingAlternateField doesn't match");
            Assert.IsTrue(actual.Contains(KeyValuePairHelper.Create(QueryStringParameter.HighlightAlternate, "true")), "HighlightAlternate doesn't match");
            Assert.IsTrue(actual.Contains(KeyValuePairHelper.Create(QueryStringParameter.HighlightingMaxAnalyzedChars, "51200")), "HighlightingMaxAnalyzedChars doesn't match");
            Assert.IsTrue(actual.Contains(KeyValuePairHelper.Create(QueryStringParameter.HighlightingScoreK1, "1.2")), "HighlightingScoreK1 doesn't match");
        }

        /// <summary>
        /// Scenario: Test for GetAllParameters method with MoreLikeThis
        /// Expectation: Actual result should match expectation
        ///</summary>
        [TestMethod]
        public void GetAllParametersWithMoreLikeThisTest()
        {
            //Arrange
            var queryBuilder = new QueryBuilder(new SolrFieldQuery("ID", "17606576"))
            {
                Handler = Handler.MoreLikeThis,
                Rows = 0,
                Fields = new[] {"ID"},
                MoreLikeThis = new MoreLikeThisParameters
                {
                    MinimumTermFrequency = 1,
                    MinimumDocumentFrequency = 1,
                    MaximumDocumentFrequency = 10,
                    MinimumWordLength = 3,
                    MaximumWordLength = 10,
                    MaximumNumberOfQueryTerms = 5,
                    MaximumNumberOfTokensToParse = 4,
                    Boost = false,
                    IncludeMatch = false,
                    MatchOffset = 1,
                    InterestingTerms = MoreLikeThisInterestingTerm.List
                }
            };
            queryBuilder.MoreLikeThis.Fields.Add("Text_Text_2");
            queryBuilder.MoreLikeThis.QueryFields.Add(new QueryField("Title_Text_2", 5.0));
            
            //Act
            IEnumerable<KeyValuePair<string, string>> actual = _target.GetAllParameters(queryBuilder).ToList();

            //Assert
            Assert.AreEqual(17, actual.Count());
            Assert.IsTrue(actual.Contains(KeyValuePairHelper.Create(QueryStringParameter.EchoParams, "none")));
            Assert.IsTrue(actual.Contains(KeyValuePairHelper.Create(QueryStringParameter.Rows, "0")));
            Assert.IsTrue(actual.Contains(KeyValuePairHelper.Create(QueryStringParameter.Field, "ID")));
            Assert.IsTrue(actual.Contains(KeyValuePairHelper.Create(QueryStringParameter.MoreLikeThisFields, "Text_Text_2")));
            Assert.IsTrue(actual.Contains(KeyValuePairHelper.Create(QueryStringParameter.MoreLikeThisQueryFields, "Title_Text_2^5")));
            Assert.IsTrue(actual.Contains(KeyValuePairHelper.Create(QueryStringParameter.MoreLikeThisMinimumTermFrequency, "1")));
            Assert.IsTrue(actual.Contains(KeyValuePairHelper.Create(QueryStringParameter.MoreLikeThisMinimumDocumentFrequency, "1")));
            Assert.IsTrue(actual.Contains(KeyValuePairHelper.Create(QueryStringParameter.MoreLikeThisMaximumDocumentFrequency, "10")));
            Assert.IsTrue(actual.Contains(KeyValuePairHelper.Create(QueryStringParameter.MoreLikeThisMinimumWordLength, "3")));
            Assert.IsTrue(actual.Contains(KeyValuePairHelper.Create(QueryStringParameter.MoreLikeThisMaximumWordLength, "10")));
            Assert.IsTrue(actual.Contains(KeyValuePairHelper.Create(QueryStringParameter.MoreLikeThisMaximumNumberOfQueryTerms, "5")));
            Assert.IsTrue(actual.Contains(KeyValuePairHelper.Create(QueryStringParameter.MoreLikeThisMaximumNumberOfTokensToParse, "4")));
            Assert.IsTrue(actual.Contains(KeyValuePairHelper.Create(QueryStringParameter.MoreLikeThisBoost, "false")));
            Assert.IsTrue(actual.Contains(KeyValuePairHelper.Create(QueryStringParameter.MoreLikeThisIncludeMatch, "false")));
            Assert.IsTrue(actual.Contains(KeyValuePairHelper.Create(QueryStringParameter.MoreLikeThisMatchOffset, "1")));
            Assert.IsTrue(actual.Contains(KeyValuePairHelper.Create(QueryStringParameter.MoreLikeThisInterestingTerms, MoreLikeThisInterestingTerm.List)));
        }

        #endregion
    }
}
