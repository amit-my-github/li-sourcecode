using LI.BusinessLayer.Search;
using LI.BusinessLayer.Test.Common;
using LI.BusinessLayer.Test.Search.Source;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Core.Solr.Field;
using LI.SolrClient.Configuration;
using LI.SolrClient.Search;
using LI.SolrClient.Search.Facet;
using LI.SolrClient.Search.Parameters;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;

namespace LI.BusinessLayer.Test.Search
{
    /// <summary>
    /// Searcher test class
    /// </summary>
    [TestClass]
    public class SolrIndexSearcherTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private ISolrIndexSearcher _target;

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
            const string sunSiteCode = "LI";
            _target = new SolrIndexSearcher(sunSiteCode, MockSolrSearcher.Object)
            {
                UiCultureCode = CultureCode.DutchNetherlands
            };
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

        #region Methods

        /// <summary>
        /// Scenario: Test method for "Execute".
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void ExecuteTest()
        {
            //Arrange
            _target.Start = 0;
            _target.Rows = 20;
            _target.Fields.Clear();
            _target.Fields.AddRange(new[] { SearchIndex.Source, SearchIndex.TitleText, SearchIndex.SourceType, SearchIndex.Url, SearchIndex.SourceId, SearchIndex.IssueNumber, SearchIndex.DatePublication, SearchIndex.Publisher, SearchIndex.SourceHf });
            _target.OrderBy.Clear();
            _target.OrderBy.AddRange(new List<SortOrder>
            {
                new SortOrder(SearchIndex.SortNumber, SortingDirection.Asc)
            });
            _target.Facet = new FacetParameters
                {
                    Facets = new List<ISolrFacet>
                        {
                            new SolrFacetField(SearchIndex.LawArea),
                            new SolrFacetField(SearchIndex.Publisher)
                        }
                };
            _target.SolrFixedParameters = "q.op=AND&echoParams=none";
            MockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(ResultParserTest.ResultTestData());

            //Act
            var actual = _target.Execute();

            //Assert
            Assert.AreNotEqual(null, actual);
            Assert.AreNotEqual(null, actual.Documents);
            Assert.AreNotEqual(null, actual.FacetFields);
        }

        /// <summary>
        /// Scenario: Test method for "Execute" search with shards.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void ExecuteSearchWithSolrShardsTest()
        {
            //Arrange
            QueryBuilder actualQueryBuilder = null;
            _target.ShardParameters = new ShardParameters(ShardSeparator.LoadBalance, TestData.SolrShards);
            _target.Start = 0;
            _target.Rows = 20;
            _target.Fields.Clear();
            _target.Fields.AddRange(new[] { SearchIndex.Source, SearchIndex.TitleText, SearchIndex.SourceType, SearchIndex.Url, SearchIndex.SourceId, SearchIndex.IssueNumber, SearchIndex.DatePublication, SearchIndex.Publisher, SearchIndex.SourceHf });
            _target.OrderBy.Clear();
            _target.OrderBy.AddRange(new List<SortOrder>
            {
                new SortOrder(SearchIndex.SortNumber, SortingDirection.Asc)
            });
            _target.Facet = new FacetParameters
            {
                Facets = new List<ISolrFacet>
                {
                    new SolrFacetField(SearchIndex.LawArea),
                    new SolrFacetField(SearchIndex.Publisher)
                }
            };
            _target.SolrFixedParameters = "q.op=AND&echoParams=none";
            MockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Callback((SolrConfiguration configuration, QueryBuilder queryBuilder) => { actualQueryBuilder = queryBuilder; }).Returns(ResultParserTest.ResultTestData());

            //Act
            var actual = _target.Execute();

            //Assert
            Assert.AreNotEqual(null, actual);
            Assert.AreNotEqual(null, actual.Documents);
            Assert.AreNotEqual(null, actual.FacetFields);
            Assert.IsNotNull(actualQueryBuilder);
            Assert.IsNotNull(actualQueryBuilder.ShardParameters);
            Assert.AreEqual(2, actualQueryBuilder.ShardParameters.Shards.Count);
        }

        #endregion
    }
}
