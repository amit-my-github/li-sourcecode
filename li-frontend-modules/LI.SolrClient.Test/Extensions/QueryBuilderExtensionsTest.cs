using LI.SolrClient.Extensions;
using LI.SolrClient.Query;
using LI.SolrClient.Search;
using LI.SolrClient.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace LI.SolrClient.Test.Extensions
{
    /// <summary>
    /// Query builder extensions test class
    /// </summary>
    [TestClass]
    public class QueryBuilderExtensionsTest : TestBase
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
        /// Scenario: Test for ParseQueryString extension method
        /// Expectation: Result should match with expected data
        ///</summary>
        [TestMethod]
        public void ParseQueryStringTest()
        {
            //Arrange
            const string queryString = "qt=LI&echoParams=none&q=*:*&start=0&rows=0&sort=Freq desc&fl=ID, Source&facet.mincount=1&facet.limit=-1";
            var queryBuilder = new QueryBuilder(new SolrHasValueQuery("ID"));

            //Act
            queryBuilder.ParseQueryString(queryString);

            //Assert
            Assert.AreEqual("LI", queryBuilder.RequestHandler);
            Assert.AreEqual(typeof(SolrQuery), queryBuilder.Query.GetType());
            Assert.AreEqual(false, queryBuilder.EchoParams);
            Assert.AreEqual(0, queryBuilder.Start);
            Assert.AreEqual(0, queryBuilder.Rows);
            Assert.AreEqual(1, queryBuilder.OrderBy.Count);
            Assert.AreEqual(2, queryBuilder.Fields.Count);
            Assert.AreEqual(1, queryBuilder.Facet.MinCount);
            Assert.AreEqual(-1, queryBuilder.Facet.Limit);
            Assert.AreEqual(null, queryBuilder.ExtraParams);
        }

        /// <summary>
        /// Scenario: Test for ParseQueryString extension method with unknown parameter
        /// Expectation: Result should match with expected data
        ///</summary>
        [TestMethod]
        public void ParseQueryStringWithUnknownParameterTest()
        {
            //Arrange
            const string queryString = "q.op=AND&qt=LI&df=Text_Text_2&defType=dismax&echoParams=none&lowDateBoostQ=DocumentTypes:Naslagwerken&rechtspraakQ=DocumentType:Rechtspraak";
            var queryBuilder = new QueryBuilder(new SolrHasValueQuery("ID"));

            //Act
            queryBuilder.ParseQueryString(queryString);

            //Assert
            Assert.AreEqual("LI", queryBuilder.RequestHandler);
            Assert.AreEqual(false, queryBuilder.EchoParams);
            Assert.AreEqual(QueryOperator.And, queryBuilder.QueryOperator);
            Assert.AreEqual(2, queryBuilder.ExtraParams.Count);
            Assert.AreEqual("Text_Text_2", queryBuilder.DefaultField);
            Assert.AreEqual(QueryParser.DisMax, queryBuilder.QueryParser);
        }

        /// <summary>
        /// Scenario: Test for ParseQueryString extension method
        /// Expectation: Result should match with expected data
        ///</summary>
        [TestMethod]
        public void ParseQueryStringSimpleTest()
        {
            //Arrange
            const string queryString = "facet.limit=-1";
            var queryBuilder = new QueryBuilder(new SolrHasValueQuery("ID"));

            //Act
            queryBuilder.ParseQueryString(queryString);

            //Assert
            Assert.AreEqual(null, queryBuilder.RequestHandler);
            Assert.AreEqual(false, queryBuilder.EchoParams);
            Assert.AreEqual(null, queryBuilder.Start);
            Assert.AreEqual(null, queryBuilder.Rows);
            Assert.AreEqual(null, queryBuilder.OrderBy);
            Assert.AreEqual(null, queryBuilder.Fields);
            Assert.AreEqual(null, queryBuilder.Facet.MinCount);
            Assert.AreEqual(-1, queryBuilder.Facet.Limit);
        }

        /// <summary>
        /// Scenario: Test ParseQueryString extension method with invalid QueryString
        /// Expectation: Result should match with expected data
        ///</summary>
        [TestMethod]
        public void ParseQueryStringWithInvalidQueryStringTest()
        {
            //Arrange
            const string queryString = "test";
            var queryBuilder = new QueryBuilder(new SolrHasValueQuery("ID"));

            //Act
            queryBuilder.ParseQueryString(queryString);

            //Assert
            Assert.AreEqual(null, queryBuilder.RequestHandler);
            Assert.AreEqual(false, queryBuilder.EchoParams);
            Assert.AreEqual(null, queryBuilder.Start);
            Assert.AreEqual(null, queryBuilder.Rows);
            Assert.AreEqual(null, queryBuilder.OrderBy);
            Assert.AreEqual(null, queryBuilder.Fields);
        }

        /// <summary>
        /// Scenario: Test for ParseQueryString extension method with empty string
        /// Expectation: Result should match with expected data
        ///</summary>
        [TestMethod]
        public void ParseQueryStringWithEmptyStringTest()
        {
            //Arrange
            string queryString = string.Empty;
            var queryBuilder = new QueryBuilder(new SolrHasValueQuery("ID"));

            //Act
            queryBuilder.ParseQueryString(queryString);

            //Assert
            Assert.IsNotNull(queryBuilder);
        }

        /// <summary>
        /// Scenario: Test for ParseSorting extension method
        /// Expectation: Result should match with expected data
        ///</summary>
        [TestMethod]
        public void ParseSortingTest()
        {
            //Arrange
            const string value = "SortNumber asc, DatePublication desc, SearchNumber desc";
            var queryBuilder = new QueryBuilder(new SolrHasValueQuery("ID"));

            //Act
            queryBuilder.ParseSorting(value);

            //Assert
            Assert.AreEqual(3, queryBuilder.OrderBy.Count);
        }

        /// <summary>
        /// Scenario: Test for ParseSorting extension method with empty string
        /// Expectation: Result should match with expected data
        ///</summary>
        [TestMethod]
        public void ParseSortingWithEmptyStringTest()
        {
            //Arrange
            string value = string.Empty;
            var queryBuilder = new QueryBuilder(new SolrHasValueQuery("ID"));

            //Act
            queryBuilder.ParseSorting(value);

            //Assert
            Assert.AreEqual(null, queryBuilder.OrderBy);
        }

        /// <summary>
        /// Scenario: Test for ParseField extension method with empty string
        /// Expectation: Result should match with expected data
        ///</summary>
        [TestMethod]
        public void ParseFieldWithEmptyStringTest()
        {
            //Arrange
            string value = string.Empty;
            var queryBuilder = new QueryBuilder(new SolrHasValueQuery("ID"));

            //Act
            queryBuilder.ParseField(value);

            //Assert
            Assert.AreEqual(null, queryBuilder.OrderBy);
        }

        #endregion
    }
}
