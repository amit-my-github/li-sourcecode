using LI.BusinessLayer.AccessCode;
using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Search;
using LI.BusinessLayer.Search.Configuration;
using LI.BusinessLayer.Search.CustomFilter;
using LI.BusinessLayer.Search.Data;
using LI.BusinessLayer.Search.Dossier;
using LI.BusinessLayer.Search.Navigation;
using LI.BusinessLayer.Search.SimilarCase;
using LI.BusinessLayer.Search.SimilarCase.Data;
using LI.BusinessLayer.Search.Source;
using LI.BusinessLayer.Search.TextSearch;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.Search;
using LI.Core.Extensions;
using LI.Core.Solr.Data;
using LI.Core.Solr.Field;
using LI.Data.Repository.Library;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.Search;
using LI.Model.BusinessModel.SearchV2;
using LI.SolrClient.Configuration;
using LI.SolrClient.Extensions;
using LI.SolrClient.Query;
using LI.SolrClient.Results;
using LI.SolrClient.Search;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using INavigationRequestProcessor = LI.BusinessLayer.Search.TextSearch.INavigationRequestProcessor;
using NavigationRequestProcessor = LI.BusinessLayer.Search.TextSearch.NavigationRequestProcessor;
using PowerFilter = LI.SolrClient.Results.PowerFilter;
using SearchRequest = LI.Model.BusinessModel.SearchV2.SearchRequest;

namespace LI.BusinessLayer.Test.Search.TextSearch
{
    /// <summary>
    /// Text searcher test class
    /// </summary>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
    [TestClass]
    public class TextSearcherTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private ITextSearcher _target;

        /// <summary>
        /// The searcher
        /// </summary>
        private ISolrIndexSearcher _solrIndexSearcher;

        /// <summary>
        /// The navigation request processor
        /// </summary>
        private INavigationRequestProcessor _navigationRequestProcessor;

        /// <summary>
        /// The mock application user repository
        /// </summary>
        private Mock<IAppUserRepository> _mockAppUserRepository;

        /// <summary>
        /// The mock access code filter provider
        /// </summary>
        private Mock<IAccessCodeFilterProvider> _mockAccessCodeFilterProvider;

        /// <summary>
        /// The mock collection filter provider
        /// </summary>
        private Mock<ICollectionFilterProvider> _mockCollectionFilterProvider;

        /// <summary>
        /// The custom filter request processor
        /// </summary>
        private Mock<ICustomFilterRequestProcessor> _mockCustomFilterRequestProcessor;

        /// <summary>
        /// The mock library catalog information repository
        /// </summary>
        private Mock<ILibraryCatalogInformationRepository> _mockLibraryCatalogInformationRepository;

        /// <summary>
        /// The collection filter request processor
        /// </summary>
        private Mock<ICollectionFilterRequestProcessor> _mockCollectionFilterRequestProcessor;

        /// <summary>
        /// The mock similar case provider
        /// </summary>
        private Mock<ISimilarCaseProvider> _mockSimilarCaseProvider;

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
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            const string subSiteCode = "LI";
            _mockAccessCodeFilterProvider = new Mock<IAccessCodeFilterProvider>();
            _solrIndexSearcher = new SolrIndexSearcher(subSiteCode, MockSolrSearcher.Object)
            {
                UiCultureCode = CultureCode.DutchNetherlands
            };
            _mockAppUserRepository = new Mock<IAppUserRepository>();
            _mockCollectionFilterProvider = new Mock<ICollectionFilterProvider>();
            _navigationRequestProcessor = new NavigationRequestProcessor(subSiteCode, new NavigationSelectionParser(subSiteCode, _mockAppUserRepository.Object, _mockCollectionFilterProvider.Object)
            {
                UiCultureCode = CultureCode.DutchNetherlands
            })
            {
                UiCultureCode = CultureCode.DutchNetherlands
            };
            _mockCustomFilterRequestProcessor = new Mock<ICustomFilterRequestProcessor>();
            _mockLibraryCatalogInformationRepository = new Mock<ILibraryCatalogInformationRepository>();
            _mockCollectionFilterRequestProcessor = new Mock<ICollectionFilterRequestProcessor>();
            _mockSimilarCaseProvider = new Mock<ISimilarCaseProvider>();
            _target = new TextSearcher(subSiteCode, _solrIndexSearcher, _mockAccessCodeFilterProvider.Object, _navigationRequestProcessor, _mockCustomFilterRequestProcessor.Object, _mockLibraryCatalogInformationRepository.Object, _mockCollectionFilterRequestProcessor.Object, _mockSimilarCaseProvider.Object)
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
        /// Scenario: Test method for "Search".
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void SearchTest()
        {
            //Arrange
            var request = new SearchRequest
            {
                StartOffset = 0,
                UserId = 11109,
                SearchText = "recht",
                SearchType = SearchType.Basic,
                Sort = TextSearchSortOrder.RelevanceDesc
            };
            request.Filters.AddRange(new List<string>
            {
                "CustomFilters:1",
                "CollectionFilter:12",
                "Source_HF:0|500_Naslagwerken"
            });
            var appliedCustomFilters = new List<CustomFilterDetail> { new CustomFilterDetail
            {
                Id=1,
                Name ="test custom filter"
            }};
            var appliedCollecionFilters = new List<CollectionFilterDetail> { new CollectionFilterDetail
            {
                Id=1,
                Name ="test custom filter"
            }};
            var fields = SearchField.GetFields(CultureCode.DutchNetherlands);
            _mockCustomFilterRequestProcessor.Setup(x => x.AppliedCustomFilters).Returns(appliedCustomFilters);
            _mockCustomFilterRequestProcessor.Setup(x => x.Process(It.IsAny<string>(), It.IsAny<bool>()));
            _mockCustomFilterRequestProcessor.SetupProperty(x => x.FilterQuery, new SolrQuery("(((((Source:(\"Rechtspraak.nl\")))) AND ((_query_:\"{!lithes qf=$queryFields q.op=$queryOperator_ALERT1 v=$userQuery_ALERT1}\"))) OR AccessCode:(\"Internal_0_NW\"))"));
            _mockCustomFilterRequestProcessor.SetupGet(x => x.QueryParameters).Returns(new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("userQuery_ALERT1", "wet"), new KeyValuePair<string, string>("queryOperator_ALERT1", "AND") });
            _mockCollectionFilterRequestProcessor.Setup(x => x.ProcessCollectionFilter(It.IsAny<int>(), It.IsAny<ICollection<long>>()));
            _mockCollectionFilterRequestProcessor.SetupProperty(x => x.FilterQuery, new SolrQuery("(((((Source:(\"Rechtspraak.nl\")))) AND ((_query_:\"{!lithes qf=$queryFields q.op=$queryOperator_ALERT1 v=$userQuery_ALERT1}\"))) OR AccessCode:(\"Internal_0_NW\"))"));
            _mockCollectionFilterRequestProcessor.Setup(x => x.AppliedCollectionFilters).Returns(appliedCollecionFilters);
            fields.AddRange(new List<string> { SearchIndex.TextQueryWeightDynamicFunction, SearchIndex.DateBoostDynamicFunction, SearchIndex.BibliometricBoostDynamicFunction });
            MockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(ResultTestData());
            _mockAppUserRepository.Setup(x => x.GetCompanyNameByUser(It.IsAny<int>())).Returns("Test Company");
            _mockAccessCodeFilterProvider.Setup(x => x.GetFilterByUser(It.IsAny<int>(), It.IsAny<int>())).Returns("AccessCode:(\"_FREE_\")");
            _mockAccessCodeFilterProvider.Setup(x => x.GetExcludedSourcesSolrFilter()).Returns("NOT SourceId:(\"1422\")");
            var queryConstructor = new QueryConstructor
            {
                Query = "(_query_:\"{!lithes qf=$queryFields q.op=$queryOperator_1 v=$userQuery_1}\" AND _query_:\"{!lucene df=$plainTextField q.op=OR v=$notQuery_1}\")"
            };
            queryConstructor.QueryParameters.Add(new KeyValuePair<string, string>("userQuery_1", "recht"));
            queryConstructor.QueryParameters.Add(new KeyValuePair<string, string>("queryOperator_1", "AND"));
            queryConstructor.QueryParameters.Add(new KeyValuePair<string, string>("notQuery_1", "(*:* NOT (auto))"));
            MockSearchConfigurationManager.SetupSequence(x => x.GetPersonalFilterQuery(It.IsAny<ApplicationParameter>(), It.IsAny<string>(), It.IsAny<string>())).Returns(queryConstructor);

            //Act
            var actual = _target.Search(request);

            //Assert
            Assert.IsNotNull(actual);
            CollectionAssert.AreEqual(fields.ToArray(), _solrIndexSearcher.Fields.ToArray());
            Assert.AreEqual(6, _solrIndexSearcher.FilterQueries.Count);
            Assert.AreEqual(11, _solrIndexSearcher.Facet.Facets.Count);
            Assert.IsNotNull(_solrIndexSearcher.ResultExpanding);
            Assert.IsNotNull(_solrIndexSearcher.ResultCollapsing);
            Assert.AreEqual(SearchIndex.Search2Fc, _solrIndexSearcher.ResultCollapsing.Field);
            Assert.IsNotNull(_target.AppliedCustomFilters);
            Assert.AreEqual(1, _target.AppliedCustomFilters.Count);
            Assert.IsNotNull(_target.AppliedCollectionFilters);
            Assert.AreEqual(1, _target.AppliedCollectionFilters.Count);
        }

        /// <summary>
        /// Scenario: Test method for "Search" - Internal Content.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void SearchInternalContentTest()
        {
            //Arrange
            var request = new SearchRequest
            {
                StartOffset = 0,
                UserId = 11109,
                SearchText = "recht",
                SearchOption = new SearchOption { IsInternalContentSearch = true }
            };
            MockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(ResultTestData());
            _mockAppUserRepository.Setup(x => x.GetCompanyNameByUser(It.IsAny<int>())).Returns("Test Company");
            var queryConstructor = new QueryConstructor
            {
                Query = "(_query_:\"{!lithes qf=$queryFields q.op=$queryOperator_1 v=$userQuery_1}\" AND _query_:\"{!lucene df=$plainTextField q.op=OR v=$notQuery_1}\")"
            };
            queryConstructor.QueryParameters.Add(new KeyValuePair<string, string>("userQuery_1", "recht"));
            queryConstructor.QueryParameters.Add(new KeyValuePair<string, string>("queryOperator_1", "AND"));
            queryConstructor.QueryParameters.Add(new KeyValuePair<string, string>("notQuery_1", "(*:* NOT (auto))"));

            //Act
            _target.CompanyId = 1;
            var actual = _target.Search(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(3, _solrIndexSearcher.FilterQueries.Count);
            Assert.AreEqual(12, _solrIndexSearcher.Facet.Facets.Count);
            var accessCode = _solrIndexSearcher.FilterQueries.ElementAt(1) as SolrFieldQuery;
            Assert.IsNotNull(accessCode);
            Assert.AreEqual("Internal_1_NW", accessCode.FieldValue);
            var specialSearchType = _solrIndexSearcher.FilterQueries.ElementAt(2) as SolrFieldQuery;
            Assert.IsNotNull(specialSearchType);
            Assert.AreEqual(DocumentVisibility.InternalContent, specialSearchType.FieldValue);
        }

        /// <summary>
        /// Scenario: Test method for "Search" - Result expanded after search.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void SearchAfterResultExpandedTest()
        {
            //Arrange
            var request = new SearchRequest
            {
                StartOffset = 0,
                UserId = 11109,
                SearchText = "recht",
                Sort = TextSearchSortOrder.PublicationDateDesc,
                SearchOption = new SearchOption
                {
                    PreventGrouping = true
                }
            };
            request.Filters.AddRange(new List<string>
            {
                "Search2_FC:Lord of the Flies"
            });
            MockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(ResultTestData());
            _mockAppUserRepository.Setup(x => x.GetCompanyNameByUser(It.IsAny<int>())).Returns("Test Company");
            _mockAccessCodeFilterProvider.Setup(x => x.GetFilterByUser(It.IsAny<int>(), It.IsAny<int>())).Returns("AccessCode:(\"_FREE_\")");
            _mockAccessCodeFilterProvider.Setup(x => x.GetExcludedSourcesSolrFilter()).Returns("NOT SourceId:(\"1422\")");

            //Act
            var actual = _target.Search(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(4, _solrIndexSearcher.FilterQueries.Count);
            Assert.AreEqual(12, _solrIndexSearcher.Facet.Facets.Count);
            Assert.IsNull(_solrIndexSearcher.ResultExpanding);
            Assert.IsNull(_solrIndexSearcher.ResultCollapsing);
        }

        /// <summary>
        /// Scenario: Test method for "Search" with null request
        /// Expectation: Result should be zero. 
        ///</summary>
        [TestMethod]
        public void SearchWithNullRequestTest()
        {
            //Act
            var actual = _target.Search(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.NumberFound);
        }

        /// <summary>
        /// Scenario: Test method for "Search" with advance search option.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void SearchWithAdvanceOptionTest()
        {
            //Arrange
            var request = new SearchRequest
            {
                StartOffset = 0,
                UserId = 11109,
                SearchText = "recht*",
                Sort = TextSearchSortOrder.PublicationDateDesc,
                AdvanceSearch = new AdvanceSearch
                {
                    TitleSearchText = "auto",
                    DateFilterField = AdvanceSearchDateFilter.DateAdded,
                    DateFilterEndValue = new DateTime(2017, 3, 13, 00, 00, 00, DateTimeKind.Unspecified),
                    IsBooleanWildcardSearch = true
                },
                SearchType = SearchType.Comprehensive
            };
            var advanceFilter = new AdvanceFilter();
            advanceFilter.Filters.Add("Source:ARO");
            request.AdvanceSearch.AdvanceFilters.Add(advanceFilter);
            MockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(ResultTestData());
            _mockAppUserRepository.Setup(x => x.GetCompanyNameByUser(It.IsAny<int>())).Returns("Test Company");
            _mockAccessCodeFilterProvider.Setup(x => x.GetFilterByUser(It.IsAny<int>(), It.IsAny<int>())).Returns("AccessCode:(\"_FREE_\")");
            _mockAccessCodeFilterProvider.Setup(x => x.GetExcludedSourcesSolrFilter()).Returns("NOT SourceId:(\"1422\")");
            _mockCustomFilterRequestProcessor.Setup(x => x.GetAdvanceFilterQuery(It.IsAny<ICollection<AdvanceFilter>>())).Returns(new SolrMultipleValueFieldQuery(SearchIndex.Source, new List<string> { "ARO" }));

            //Act
            _target.UiCultureCode = CultureCode.DutchBelgium;
            var actual = _target.Search(request);
            _target.UiCultureCode = CultureCode.DutchNetherlands;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(6, _solrIndexSearcher.FilterQueries.Count);
            Assert.AreEqual(12, _solrIndexSearcher.Facet.Facets.Count);
            Assert.IsNotNull(_solrIndexSearcher.ResultExpanding);
            Assert.IsNotNull(_solrIndexSearcher.ResultCollapsing);
            Assert.AreEqual(SearchIndex.Search2Fc, _solrIndexSearcher.ResultCollapsing.Field);
        }

        /// <summary>
        /// Scenario: Test method for "Search" with sources.
        /// Expectation: Result should be match with expected result. 
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void SearchWithSourceTest()
        {
            //Arrange
            var request = new SearchRequest
            {
                StartOffset = 0,
                UserId = 11109,
                Sort = SourceSearchSortOrder.PublicationDateDesc,
                SearchType = SearchType.DocumentBrowserWithBron
            };
            request.Sources.AddRange(new List<string> { "NJ", "VN" });
            MockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(ResultTestData());
            _mockAppUserRepository.Setup(x => x.GetCompanyNameByUser(It.IsAny<int>())).Returns("Test Company");
            _mockAccessCodeFilterProvider.Setup(x => x.GetFilterByUser(It.IsAny<int>(), It.IsAny<int>())).Returns("AccessCode:(\"_FREE_\")");
            _mockAccessCodeFilterProvider.Setup(x => x.GetExcludedSourcesSolrFilter()).Returns("NOT SourceId:(\"1422\")");
            var queryConstructor = new QueryConstructor
            {
                Query = "(_query_:\"{!lithes qf=$queryFields q.op=$queryOperator_1 v=$userQuery_1}\" AND _query_:\"{!lucene df=$plainTextField q.op=OR v=$notQuery_1}\")"
            };
            queryConstructor.QueryParameters.Add(new KeyValuePair<string, string>("userQuery_1", "*:*"));
            queryConstructor.QueryParameters.Add(new KeyValuePair<string, string>("queryOperator_1", "AND"));
            queryConstructor.QueryParameters.Add(new KeyValuePair<string, string>("notQuery_1", "(*:* NOT (auto))"));
            MockSearchConfigurationManager.SetupSequence(x => x.GetPersonalFilterQuery(It.IsAny<ApplicationParameter>(), It.IsAny<string>(), It.IsAny<string>())).Returns(queryConstructor);

            //Act
            var actual = _target.Search(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(4, _solrIndexSearcher.FilterQueries.Count);
            Assert.AreEqual(12, _solrIndexSearcher.Facet.Facets.Count);
            var sources = _solrIndexSearcher.FilterQueries.ElementAt(3) as SolrMultipleValueFieldQuery;
            Assert.IsNotNull(sources);
            Assert.AreEqual(2, sources.FieldValues.Count());
        }

        /// <summary>
        /// Scenario: Test method for "Search" with range date filter.
        /// Expectation: Result should be match with expected result. 
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void SearchWithRangeDateFilterTest()
        {
            //Arrange
            var request = new SearchRequest
            {
                StartOffset = 0,
                UserId = 11109,
                SearchText = "recht",
                Sort = TextSearchSortOrder.PublicationDateDesc,
                DateFilters = new DateFilters()
            };
            request.DateFilters.TimestampFilters.Add(new DateFilter { IsRange = true, From = new DateTime(2018, 12, 16, 10, 34, 23, DateTimeKind.Unspecified) });
            request.DateFilters.DateAddedFilters.Add(new DateFilter { IsRange = true, From = new DateTime(2018, 12, 16, 10, 34, 23, DateTimeKind.Unspecified) });
            MockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(ResultTestData());
            _mockAppUserRepository.Setup(x => x.GetCompanyNameByUser(It.IsAny<int>())).Returns("Test Company");
            _mockAccessCodeFilterProvider.Setup(x => x.GetFilterByUser(It.IsAny<int>(), It.IsAny<int>())).Returns("AccessCode:(\"_FREE_\")");
            _mockAccessCodeFilterProvider.Setup(x => x.GetExcludedSourcesSolrFilter()).Returns("NOT SourceId:(\"1422\")");

            //Act
            var actual = _target.Search(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(5, _solrIndexSearcher.FilterQueries.Count);
        }

        /// <summary>
        /// Scenario: Test method for "Search" with date filter.
        /// Expectation: Result should be match with expected result. 
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void SearchWithDateFilterTest()
        {
            //Arrange
            var request = new SearchRequest
            {
                StartOffset = 0,
                UserId = 11109,
                SearchText = "recht",
                Sort = TextSearchSortOrder.PublicationDateDesc,
                DateFilters = new DateFilters()
            };
            request.DateFilters.TimestampFilters.Add(new DateFilter { From = new DateTime(2018, 12, 16, 10, 34, 23, DateTimeKind.Unspecified) });
            request.DateFilters.DateAddedFilters.Add(new DateFilter { From = new DateTime(2018, 12, 16, 10, 34, 23, DateTimeKind.Unspecified) });
            MockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(ResultTestData());
            _mockAppUserRepository.Setup(x => x.GetCompanyNameByUser(It.IsAny<int>())).Returns("Test Company");
            _mockAccessCodeFilterProvider.Setup(x => x.GetFilterByUser(It.IsAny<int>(), It.IsAny<int>())).Returns("AccessCode:(\"_FREE_\")");
            _mockAccessCodeFilterProvider.Setup(x => x.GetExcludedSourcesSolrFilter()).Returns("NOT SourceId:(\"1422\")");

            //Act
            var actual = _target.Search(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(5, _solrIndexSearcher.FilterQueries.Count);
        }

        /// <summary>
        /// Scenario: When search is from dossier and no document is passed.
        /// Expectation: Result should be match with expected result. 
        /// </summary>
        [TestMethod]
        public void SearchDossierNullTest()
        {
            //Arrange
            var request = new SearchRequest { DossierId = 4254 };

            //Act
            var actual = _target.Search(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.NumberFound);
        }

        /// <summary>
        /// Scenario: When search is from dossier but without search text.
        /// Expectation: Result should be match with expected result. 
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void SearchDossierTest()
        {
            //Arrange
            var request = new SearchRequest { DossierId = 4254, StartOffset = 0, UserId = 11109 };
            _target.DossierDocuments.AddRange(new List<DossierDocument>
            {
                new DossierDocument {DocumentId = "739454", SortingPriority = 10},
                new DossierDocument {DocumentId = "734949", SortingPriority = 11},
                new DossierDocument {DocumentId = "758228", SortingPriority = 41}
            });
            _target.DossierType = DossierType.Dossier;
            _target.Caller = SolrQueryCaller.DossierSearch;
            MockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(DossierSearchResultTestData());
            _mockAccessCodeFilterProvider.Setup(x => x.GetAllSubSiteFilterForDossierByUser(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<long>())).Returns("AccessCode:(\"_FREE_\")");
            _mockAccessCodeFilterProvider.Setup(x => x.GetExcludedSourcesSolrFilter()).Returns("NOT SourceId:(\"1422\")");
            var queryConstructor = new QueryConstructor
            {
                Query = "_query_:{!func}$sortFunc"
            };
            MockSearchConfigurationManager.SetupSequence(x => x.GetPersonalFilterQuery(It.IsAny<ApplicationParameter>(), It.IsAny<string>(), It.IsAny<string>())).Returns(queryConstructor);

            //Act
            var actual = _target.Search(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(3, _solrIndexSearcher.FilterQueries.Count);
            Assert.AreEqual(12, _solrIndexSearcher.Facet.Facets.Count);
            Assert.AreEqual(ConfigurationParameter.PageSizeForSearchResults, _solrIndexSearcher.Rows);
            Assert.AreEqual(SolrQueryCaller.DossierSearch, _solrIndexSearcher.Caller);
            Assert.IsNotNull(_solrIndexSearcher.ResultExpanding);
            Assert.IsNotNull(_solrIndexSearcher.ResultCollapsing);
            Assert.AreEqual(SearchIndex.Search2Fc, _solrIndexSearcher.ResultCollapsing.Field);
            Assert.IsNotNull(_target.AppliedCustomFilters);
            Assert.AreEqual(0, _target.AppliedCustomFilters.Count);
            Assert.IsNotNull(_target.AppliedCollectionFilters);
            Assert.AreEqual(0, _target.AppliedCollectionFilters.Count);
        }

        /// <summary>
        /// Scenario: Search dossier sort test.
        /// Expectation: Result should be match with expected result. 
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void SearchDossierSortTest()
        {
            //Arrange
            var request = new SearchRequest { DossierId = 4254, StartOffset = 0, UserId = 11109, Sort = DossierSortOrder.DateAddedDesc };
            _target.DossierDocuments.AddRange(new List<DossierDocument>
            {
                new DossierDocument {DocumentId = "739454", SortingPriority = 10},
                new DossierDocument {DocumentId = "734949", SortingPriority = 11},
                new DossierDocument {DocumentId = "758228", SortingPriority = 41}
            });
            _target.DossierType = DossierType.Dossier;
            _target.Caller = SolrQueryCaller.DossierSearch;
            MockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(DossierSearchResultTestData());
            _mockAccessCodeFilterProvider.Setup(x => x.GetAllSubSiteFilterForDossierByUser(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<long>())).Returns("AccessCode:(\"_FREE_\")");
            _mockAccessCodeFilterProvider.Setup(x => x.GetExcludedSourcesSolrFilter()).Returns("NOT SourceId:(\"1422\")");
            var queryConstructor = new QueryConstructor
            {
                Query = "_query_:{!func}$sortFunc"
            };
            MockSearchConfigurationManager.SetupSequence(x => x.GetPersonalFilterQuery(It.IsAny<ApplicationParameter>(), It.IsAny<string>(), It.IsAny<string>())).Returns(queryConstructor);

            //Act
            var actual = _target.Search(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(3, _solrIndexSearcher.FilterQueries.Count);
            Assert.AreEqual(12, _solrIndexSearcher.Facet.Facets.Count);
            Assert.AreEqual(ConfigurationParameter.PageSizeForSearchResults, _solrIndexSearcher.Rows);
            Assert.AreEqual(SolrQueryCaller.DossierSearch, _solrIndexSearcher.Caller);
            Assert.IsNotNull(_solrIndexSearcher.ResultExpanding);
            Assert.IsNotNull(_solrIndexSearcher.ResultCollapsing);
            Assert.AreEqual(SearchIndex.Search2Fc, _solrIndexSearcher.ResultCollapsing.Field);
            Assert.IsNotNull(_target.AppliedCustomFilters);
            Assert.AreEqual(0, _target.AppliedCustomFilters.Count);
            Assert.IsNotNull(_target.AppliedCollectionFilters);
            Assert.AreEqual(0, _target.AppliedCollectionFilters.Count);
        }

        /// <summary>
        /// Scenario: When search is from dossier but without search text and documents having attached notes.
        /// Expectation: Result should be match with expected result. 
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void SearchDossierSearchTextWithAttachNotesTest()
        {
            //Arrange
            var request = new SearchRequest { DossierId = 4254, StartOffset = 0, UserId = 11109, SearchText = "recht", SearchOption = new SearchOption { PreventGrouping = true } };
            _target.DossierDocuments.AddRange(new List<DossierDocument>
            {
                new DossierDocument {DocumentId = "739454", SortingPriority = 10},
                new DossierDocument {DocumentId = "734949", SortingPriority = 11},
                new DossierDocument {DocumentId = "758228", SortingPriority = 12}
            });
            _target.DocumentHavingAttachedNotes.AddRange(new List<DossierDocument>
            {
                new DossierDocument {DocumentId = "739454", SortingPriority = 10},
                new DossierDocument {DocumentId = "734949", SortingPriority = 11},
                new DossierDocument {DocumentId = "758228", SortingPriority = 12}
            });
            _target.DossierType = DossierType.Dossier;
            _target.Caller = SolrQueryCaller.DossierSearch;
            MockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(DossierSearchResultTestData());
            _mockAccessCodeFilterProvider.Setup(x => x.GetAllSubSiteFilterForDossierByUser(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<long>())).Returns("AccessCode:(\"_FREE_\")");
            _mockAccessCodeFilterProvider.Setup(x => x.GetExcludedSourcesSolrFilter()).Returns("NOT SourceId:(\"1422\")");
            var queryConstructor = new QueryConstructor
            {
                Query = "(_query_:\"{!lithes v=$userQuery qf=$queryFields boost=0.0}\")"
            };
            MockSearchConfigurationManager.SetupSequence(x => x.GetPersonalFilterQuery(It.IsAny<ApplicationParameter>(), It.IsAny<string>(), It.IsAny<string>())).Returns(queryConstructor);

            //Act
            var actual = _target.Search(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(3, _solrIndexSearcher.FilterQueries.Count);
            Assert.AreEqual(6, _solrIndexSearcher.ExtraParams.Count);
            Assert.AreEqual(12, _solrIndexSearcher.Facet.Facets.Count);
            Assert.AreEqual(ConfigurationParameter.PageSizeForSearchResults, _solrIndexSearcher.Rows);
            Assert.AreEqual(SolrQueryCaller.DossierSearch, _solrIndexSearcher.Caller);
            Assert.IsNotNull(_target.AppliedCustomFilters);
            Assert.AreEqual(0, _target.AppliedCustomFilters.Count);
            Assert.IsNotNull(_target.AppliedCollectionFilters);
            Assert.AreEqual(0, _target.AppliedCollectionFilters.Count);
        }

        /// <summary>
        /// Scenario: When search is from dossier but without search text with no document having attached note.
        /// Expectation: Result should be match with expected result. 
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void SearchDossierSearchTextWithNoAttachedNoteTest()
        {
            //Arrange
            var request = new SearchRequest { DossierId = 4254, StartOffset = 0, UserId = 11109, SearchText = "recht", SearchOption = new SearchOption { PreventGrouping = true } };
            _target.DossierDocuments.AddRange(new List<DossierDocument>
            {
                new DossierDocument {DocumentId = "739454", SortingPriority = 10},
                new DossierDocument {DocumentId = "734949", SortingPriority = 11},
                new DossierDocument {DocumentId = "758228", SortingPriority = 12}
            });
            _target.DossierType = DossierType.Dossier;
            _target.Caller = SolrQueryCaller.DossierSearch;
            MockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(DossierSearchResultTestData());
            _mockAccessCodeFilterProvider.Setup(x => x.GetAllSubSiteFilterForDossierByUser(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<long>())).Returns("AccessCode:(\"_FREE_\")");
            _mockAccessCodeFilterProvider.Setup(x => x.GetExcludedSourcesSolrFilter()).Returns("NOT SourceId:(\"1422\")");
            var queryConstructor = new QueryConstructor
            {
                Query = "(_query_:\"{!lithes v=$userQuery qf=$queryFields boost=0.0}\")"
            };
            MockSearchConfigurationManager.SetupSequence(x => x.GetPersonalFilterQuery(It.IsAny<ApplicationParameter>(), It.IsAny<string>(), It.IsAny<string>())).Returns(queryConstructor);

            //Act
            var actual = _target.Search(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(3, _solrIndexSearcher.FilterQueries.Count);
            Assert.AreEqual(6, _solrIndexSearcher.ExtraParams.Count);
            Assert.AreEqual(12, _solrIndexSearcher.Facet.Facets.Count);
            Assert.AreEqual(ConfigurationParameter.PageSizeForSearchResults, _solrIndexSearcher.Rows);
            Assert.AreEqual(SolrQueryCaller.DossierSearch, _solrIndexSearcher.Caller);
            Assert.IsNotNull(_target.AppliedCustomFilters);
            Assert.AreEqual(0, _target.AppliedCustomFilters.Count);
            Assert.IsNotNull(_target.AppliedCollectionFilters);
            Assert.AreEqual(0, _target.AppliedCollectionFilters.Count);
        }

        /// <summary>
        /// Scenario: When special feature search is performed using query.
        /// Expectation: Result should be match with expected result. 
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void SearchWithQueryTest()
        {
            //Arrange
            var request = new SearchRequest { StartOffset = 0, UserId = 11109, SearchText = "recht" };
            _target.Caller = SolrQueryCaller.ParliamentHistorySearch;
            _target.SpecialFeatureQuery = new SolrFieldQuery(SearchIndex.Id, "364332532");
            MockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(ResultTestData());
            _mockAccessCodeFilterProvider.Setup(x => x.GetFilterByUser(It.IsAny<int>(), It.IsAny<int>())).Returns("AccessCode:(\"_FREE_\")");
            _mockAccessCodeFilterProvider.Setup(x => x.GetExcludedSourcesSolrFilter()).Returns("NOT SourceId:(\"1422\")");
            var queryConstructor = new QueryConstructor
            {
                Query = "_query_:\"{!func}scale(query($scaleQuery),0,35)\" AND _query_:\"{!lithes v=$userQuery qf=$queryFieldsNL pf=$phraseField boost=0.0 q.op=$queryOperator}\""
            };
            queryConstructor.QueryParameters.Add(new KeyValuePair<string, string>("userQuery", "recht"));
            queryConstructor.QueryParameters.Add(new KeyValuePair<string, string>("scaleQuery", "{!lithes v=$userQuery qf=$queryFieldsNL name=NL pf=$phraseField}"));
            MockSearchConfigurationManager.SetupSequence(x => x.GetQueryConstructor(It.IsAny<ApplicationParameter>(), It.IsAny<string>())).Returns(queryConstructor);
            const string expectedVisibilityFilter = ConfigurationParameter.SearchVisibilityFilter;

            //Act
            var actual = _target.Search(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(4, _solrIndexSearcher.FilterQueries.Count);
            Assert.AreEqual(3, _solrIndexSearcher.ExtraParams.Count);
            Assert.AreEqual(12, _solrIndexSearcher.Facet.Facets.Count);
            Assert.AreEqual(ConfigurationParameter.PageSizeForSearchResults, _solrIndexSearcher.Rows);
            Assert.AreEqual(SolrQueryCaller.ParliamentHistorySearch, _solrIndexSearcher.Caller);
            Assert.IsNotNull(_target.AppliedCustomFilters);
            Assert.AreEqual(0, _target.AppliedCustomFilters.Count);
            Assert.IsNotNull(_target.AppliedCollectionFilters);
            Assert.AreEqual(0, _target.AppliedCollectionFilters.Count);
            var actualVisibilityFilter = ((SolrQuery)_solrIndexSearcher.FilterQueries.ElementAt(1)).Query;
            Assert.AreEqual(expectedVisibilityFilter, actualVisibilityFilter);
        }

        /// <summary>
        /// Scenario: When special feature search is performed using ranking query.
        /// Expectation: Result should be match with expected result. 
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void SearchWithRankingQueryTest()
        {
            //Arrange
            var request = new SearchRequest { StartOffset = 0, UserId = 11109, RankingSearchText = "recht" };
            _target.Caller = SolrQueryCaller.ParliamentHistorySearch;
            _target.SpecialFeatureQuery = new SolrFieldQuery(SearchIndex.Id, "364332532");
            MockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(ResultTestData());
            _mockAccessCodeFilterProvider.Setup(x => x.GetFilterByUser(It.IsAny<int>(), It.IsAny<int>())).Returns("AccessCode:(\"_FREE_\")");
            _mockAccessCodeFilterProvider.Setup(x => x.GetExcludedSourcesSolrFilter()).Returns("NOT SourceId:(\"1422\")");
            var queryConstructor = new QueryConstructor
            {
                Query = "_query_:\"{!func}scale(query($scaleQuery),0,35)\""
            };
            queryConstructor.QueryParameters.Add(new KeyValuePair<string, string>("userQuery", "recht"));
            queryConstructor.QueryParameters.Add(new KeyValuePair<string, string>("scaleQuery", "{!lithes v=$userQuery qf=$queryFieldsNL name=NL pf=$phraseField}"));
            MockSearchConfigurationManager.SetupSequence(x => x.GetQueryConstructor(It.IsAny<ApplicationParameter>(), It.IsAny<string>())).Returns(queryConstructor);
            const string expectedVisibilityFilter = ConfigurationParameter.SearchVisibilityFilter;

            //Act
            var actual = _target.Search(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(4, _solrIndexSearcher.FilterQueries.Count);
            Assert.AreEqual(3, _solrIndexSearcher.ExtraParams.Count);
            Assert.AreEqual(12, _solrIndexSearcher.Facet.Facets.Count);
            Assert.AreEqual(ConfigurationParameter.PageSizeForSearchResults, _solrIndexSearcher.Rows);
            Assert.AreEqual(SolrQueryCaller.ParliamentHistorySearch, _solrIndexSearcher.Caller);
            Assert.IsNotNull(_target.AppliedCustomFilters);
            Assert.AreEqual(0, _target.AppliedCustomFilters.Count);
            Assert.IsNotNull(_target.AppliedCollectionFilters);
            Assert.AreEqual(0, _target.AppliedCollectionFilters.Count);
            var actualVisibilityFilter = ((SolrQuery)_solrIndexSearcher.FilterQueries.ElementAt(1)).Query;
            Assert.AreEqual(expectedVisibilityFilter, actualVisibilityFilter);
        }

        /// <summary>
        /// Scenario: Test "Reset" method.
        /// Expectation: Result should be match with expected result. 
        /// </summary>
        [TestMethod]
        public void ResetTest()
        {
            //Arrange
            _target.Caller = SolrQueryCaller.ParliamentHistorySearch;
            _target.SpecialFeatureQuery = new SolrFieldQuery(SearchIndex.Id, "364332532");
            _target.Filters.Add(new SolrFieldQuery(SearchIndex.Id, "364332532"));
            _target.DossierDocuments.AddRange(new List<DossierDocument>
            {
                new DossierDocument {DocumentId = "739454", SortingPriority = 10}
            });
            _target.DocumentHavingAttachedNotes.AddRange(new List<DossierDocument>
            {
                new DossierDocument {DocumentId = "739454", SortingPriority = 10}
            });

            //Act
            _target.Reset();

            //Assert
            Assert.IsNull(_target.SpecialFeatureQuery);
            Assert.IsNull(_target.Caller);
            Assert.AreEqual(0, _target.DossierDocuments.Count);
            Assert.AreEqual(0, _target.DocumentHavingAttachedNotes.Count);
            Assert.AreEqual(0, _target.Filters.Count);
        }

        /// <summary>
        /// Scenario: Test "Search" method for search query with requestid.
        /// Expectation: Result should be match with expected result. 
        /// </summary>
        [TestMethod]
        public void SearchWithRequestIdTest()
        {
            //Arrange
            var request = new SearchRequest { UserId = 11038, SearchText = "recht", SearchRequestId = "d21d4e50-82bc-4a70-8222-c304aa25a984" };
            _target.Caller = SolrQueryCaller.BasicSearch;
            _target.SpecialFeatureQuery = new SolrFieldQuery(SearchIndex.Id, "742652632");
            MockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(ResultTestData());
            _mockAccessCodeFilterProvider.Setup(x => x.GetFilterByUser(It.IsAny<int>(), It.IsAny<int>())).Returns("AccessCode:(\"_FREE_\")");
            _mockAccessCodeFilterProvider.Setup(x => x.GetExcludedSourcesSolrFilter()).Returns("NOT SourceId:(\"1422\")");

            //Act
            var actual = _target.Search(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(3, _solrIndexSearcher.ExtraParams.Count);
            Assert.AreEqual(12, _solrIndexSearcher.Facet.Facets.Count);
            Assert.AreEqual(ConfigurationParameter.PageSizeForSearchResults, _solrIndexSearcher.Rows);
            Assert.AreEqual(SolrQueryCaller.BasicSearch, _solrIndexSearcher.Caller);
        }

        /// <summary>
        /// Scenario: Test method for "Search" - library catalog.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void SearchLibraryCatalogTest()
        {
            //Arrange
            var request = new SearchRequest
            {
                StartOffset = 0,
                UserId = 114907,
                SearchText = "recht",
                SearchOption = new SearchOption { IsLibraryCatalogSearch = true, IsLibraryCatalogBorrowerSearch = true }
            };
            _target.CompanyId = 2;
            MockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(LibraryCatalogResultTestData());
            _mockAppUserRepository.Setup(x => x.GetCompanyNameByUser(It.IsAny<int>())).Returns("Test Company");
            _mockLibraryCatalogInformationRepository.Setup(x => x.GetLibraryCatalogDocumentIds(It.IsAny<string>(), _target.CompanyId)).Returns(new List<string> { "2674740", "2674741" });
            var libraryCatalogAccessCode = string.Format(CultureInfo.InvariantCulture, "LICATALOG_{0}_NW", _target.CompanyId);

            //Act
            var actual = _target.Search(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(4, _solrIndexSearcher.FilterQueries.Count);
            Assert.AreEqual(12, _solrIndexSearcher.Facet.Facets.Count);
            var actualDocumentVisibilityQuery = _solrIndexSearcher.FilterQueries.ElementAt(1) as SolrFieldQuery;
            Assert.IsNotNull(actualDocumentVisibilityQuery);
            Assert.AreEqual(SearchIndex.DocumentVisibility, actualDocumentVisibilityQuery.FieldName);
            Assert.AreEqual(DocumentVisibility.Catalog, actualDocumentVisibilityQuery.FieldValue);
            var accessCode = _solrIndexSearcher.FilterQueries.ElementAt(2) as SolrFieldQuery;
            Assert.IsNotNull(accessCode);
            Assert.AreEqual(SearchIndex.AccessCode, accessCode.FieldName);
            Assert.AreEqual(libraryCatalogAccessCode, accessCode.FieldValue);
            var catalogDocumentIdSolrMultipleValueFieldQuery = _solrIndexSearcher.FilterQueries.ElementAt(3) as SolrMultipleValueFieldQuery;
            Assert.IsNotNull(catalogDocumentIdSolrMultipleValueFieldQuery);
            Assert.AreEqual(SearchIndex.Id, catalogDocumentIdSolrMultipleValueFieldQuery.FieldName);
            Assert.AreEqual(2, catalogDocumentIdSolrMultipleValueFieldQuery.FieldValues.Count());
            Assert.AreEqual("2674740", catalogDocumentIdSolrMultipleValueFieldQuery.FieldValues.ElementAt(0));
            Assert.AreEqual("2674741", catalogDocumentIdSolrMultipleValueFieldQuery.FieldValues.ElementAt(1));
        }

        /// <summary>
        /// Scenario: Test method for "Search" - library catalog.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void SearchLibraryCatalogFromCollectionTest()
        {
            var request = new SearchRequest { DossierId = 4254, StartOffset = 0, UserId = 11109, SearchText = "recht", SearchType = SearchType.Collection, SearchOption = new SearchOption { PreventGrouping = true } };
            _target.DossierDocuments.AddRange(new List<DossierDocument>
            {
                new DossierDocument {DocumentId = "739454", SortingPriority = 10},
                new DossierDocument {DocumentId = "734949", SortingPriority = 11},
                new DossierDocument {DocumentId = "758228", SortingPriority = 12}
            });
            _target.DossierType = DossierType.Dossier;
            _target.Caller = SolrQueryCaller.DossierSearch;
            MockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(DossierSearchResultTestData());
            _mockAccessCodeFilterProvider.Setup(x => x.GetAllSubSiteFilterForDossierByUser(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<long>())).Returns("AccessCode:(\"_FREE_\")");
            _mockAccessCodeFilterProvider.Setup(x => x.GetExcludedSourcesSolrFilter()).Returns("NOT SourceId:(\"1422\")");
            var queryConstructor = new QueryConstructor
            {
                Query = "(_query_:\"{!lithes v=$userQuery qf=$queryFields boost=0.0}\")"
            };
            MockSearchConfigurationManager.SetupSequence(x => x.GetPersonalFilterQuery(It.IsAny<ApplicationParameter>(), It.IsAny<string>(), It.IsAny<string>())).Returns(queryConstructor);

            //Act
            var actual = _target.Search(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(3, _solrIndexSearcher.FilterQueries.Count);
            Assert.AreEqual(6, _solrIndexSearcher.ExtraParams.Count);
            Assert.AreEqual(12, _solrIndexSearcher.Facet.Facets.Count);
            Assert.AreEqual(ConfigurationParameter.PageSizeForSearchResults, _solrIndexSearcher.Rows);
            Assert.AreEqual(SolrQueryCaller.DossierSearch, _solrIndexSearcher.Caller);
            Assert.IsNotNull(_target.AppliedCustomFilters);
            Assert.AreEqual(0, _target.AppliedCustomFilters.Count);
            Assert.IsNotNull(_target.AppliedCollectionFilters);
            Assert.AreEqual(0, _target.AppliedCollectionFilters.Count);
        }

        /// <summary>
        /// Scenario: Test method "SetShardParameter" method.
        /// Expectation: Result should be match with expected result. 
        /// </summary>
        [TestMethod]
        public void SetShardParameterTest()
        {
            //Act
            _target.SetShardParameter();

            //Assert
            Assert.IsNotNull(_solrIndexSearcher.ShardParameters);
            Assert.IsTrue(_solrIndexSearcher.ShardParameters.Shards.Count > 0);
        }

        /// <summary>
        /// Scenario: When search is from citation dossier but without search text.
        /// Expectation: Result should be match with expected result. 
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void SearchDossierWhenTypeIsCitationDossierTest()
        {
            //Arrange
            var request = new SearchRequest { DossierId = 4254, StartOffset = 0, UserId = 11109 };
            _target.DossierDocuments.AddRange(new List<DossierDocument>
            {
                new DossierDocument {DocumentId = "739454", SortingPriority = 10},
                new DossierDocument {DocumentId = "734949", SortingPriority = 11},
                new DossierDocument {DocumentId = "758228", SortingPriority = 41}
            });
            _target.DossierType = DossierType.Citation;
            _target.Caller = SolrQueryCaller.DossierSearch;
            MockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(CitationDossierSearchResultTestData());
            _mockAccessCodeFilterProvider.Setup(x => x.GetAllSubSiteFilterForDossierByUser(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<long>())).Returns("AccessCode:(\"_FREE_\")");
            _mockAccessCodeFilterProvider.Setup(x => x.GetExcludedSourcesSolrFilter()).Returns("NOT SourceId:(\"1422\")");
            var queryConstructor = new QueryConstructor
            {
                Query = "_query_:{!func}$sortFunc"
            };
            MockSearchConfigurationManager.SetupSequence(x => x.GetPersonalFilterQuery(It.IsAny<ApplicationParameter>(), It.IsAny<string>(), It.IsAny<string>())).Returns(queryConstructor);

            //Act
            var actual = _target.Search(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(3, actual.Documents.Count);
            Assert.AreEqual(2, actual.Documents.Count(x => x.GetValue<bool?>(SearchIndex.HasAccess) == true));
            Assert.AreEqual(1, actual.Documents.Count(x => x.GetValue<bool?>(SearchIndex.HasAccess) == false));
            Assert.AreEqual(2, _solrIndexSearcher.FilterQueries.Count);
            Assert.AreEqual(12, _solrIndexSearcher.Facet.Facets.Count);
            Assert.AreEqual(6, _solrIndexSearcher.ExtraParams.Count);
            Assert.IsTrue(_solrIndexSearcher.ExtraParams.Any(x => string.Equals(QueryStringParameter.HasAccessCodes, x.Key, StringComparison.OrdinalIgnoreCase)));
            Assert.AreEqual(35, _solrIndexSearcher.Fields.Count);
            Assert.IsTrue(_solrIndexSearcher.Fields.Any(x => string.Equals(x, string.Format(CultureInfo.InvariantCulture, "{0}:if(gt(query({{!lucene v=${1}}}),0), true,false)", SearchIndex.HasAccess, QueryStringParameter.HasAccessCodes), StringComparison.Ordinal)));
            Assert.AreEqual(ConfigurationParameter.PageSizeForSearchResults, _solrIndexSearcher.Rows);
            Assert.AreEqual(SolrQueryCaller.DossierSearch, _solrIndexSearcher.Caller);
            Assert.IsNotNull(_solrIndexSearcher.ResultExpanding);
            Assert.IsNotNull(_solrIndexSearcher.ResultCollapsing);
            Assert.AreEqual(SearchIndex.Search2Fc, _solrIndexSearcher.ResultCollapsing.Field);
            Assert.IsNotNull(_target.AppliedCustomFilters);
            Assert.AreEqual(0, _target.AppliedCustomFilters.Count);
            Assert.IsNotNull(_target.AppliedCollectionFilters);
            Assert.AreEqual(0, _target.AppliedCollectionFilters.Count);
        }

        /// <summary>
        /// Scenario: Test method for "Search" when search with library catalog title.
        /// Expectation: Result should be same as expected. 
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void SearchLibraryCatalogTitleTest()
        {
            //Arrange
            var request = new SearchRequest
            {
                StartOffset = 0,
                UserId = 114907,
                SearchText = "Practical projects",
                SearchOption = new SearchOption { IsLibraryCatalogSearch = true, IsTitleSearch = true }
            };
            _target.CompanyId = 2;
            MockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(LibraryCatalogResultTestData());
            _mockAppUserRepository.Setup(x => x.GetCompanyNameByUser(It.IsAny<int>())).Returns("Test Company");
            _mockLibraryCatalogInformationRepository.Setup(x => x.GetLibraryCatalogDocumentIds(It.IsAny<string>(), _target.CompanyId)).Returns(new List<string> { "2674740", "2674741" });
            var libraryCatalogAccessCode = string.Format(CultureInfo.InvariantCulture, "LICATALOG_{0}_NW", _target.CompanyId);

            //Act
            var actual = _target.Search(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(3, actual.Documents.Count);
            Assert.AreEqual(3, _solrIndexSearcher.FilterQueries.Count);
            Assert.AreEqual(12, _solrIndexSearcher.Facet.Facets.Count);
            var actualDocumentVisibilityQuery = _solrIndexSearcher.FilterQueries.ElementAt(1) as SolrFieldQuery;
            Assert.IsNotNull(actualDocumentVisibilityQuery);
            Assert.AreEqual(SearchIndex.DocumentVisibility, actualDocumentVisibilityQuery.FieldName);
            Assert.AreEqual(DocumentVisibility.Catalog, actualDocumentVisibilityQuery.FieldValue);
            var accessCode = _solrIndexSearcher.FilterQueries.ElementAt(2) as SolrFieldQuery;
            Assert.IsNotNull(accessCode);
            Assert.AreEqual(SearchIndex.AccessCode, accessCode.FieldName);
            Assert.AreEqual(libraryCatalogAccessCode, accessCode.FieldValue);
        }

        /// <summary>
        /// Scenario: Test method for "Search".
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void SearchForQueryAssistantSearchTest()
        {
            //Arrange
            var request = new SearchRequest
            {
                StartOffset = 0,
                UserId = 11109,
                SearchText = "(\"McDonalds\" OR \"fastfood restaurant\")",
                SearchType = SearchType.QueryAssistantSearch,
                Sort = TextSearchSortOrder.RelevanceDesc
            };
            request.LawAreas.Add("Burgerlijk recht");
            var fields = SearchField.GetFields(CultureCode.DutchNetherlands);
            _mockCustomFilterRequestProcessor.Setup(x => x.AppliedCustomFilters).Returns(new List<CustomFilterDetail>());
            _mockCustomFilterRequestProcessor.Setup(x => x.Process(It.IsAny<string>(), It.IsAny<bool>()));
            _mockCustomFilterRequestProcessor.SetupProperty(x => x.FilterQuery, null);
            _mockCustomFilterRequestProcessor.SetupGet(x => x.QueryParameters).Returns(new List<KeyValuePair<string, string>>());
            _mockCollectionFilterRequestProcessor.Setup(x => x.ProcessCollectionFilter(It.IsAny<int>(), It.IsAny<ICollection<long>>()));
            _mockCollectionFilterRequestProcessor.SetupProperty(x => x.FilterQuery, null);
            _mockCollectionFilterRequestProcessor.Setup(x => x.AppliedCollectionFilters).Returns(new List<CollectionFilterDetail>());
            fields.AddRange(new List<string> { SearchIndex.TextQueryWeightDynamicFunction, SearchIndex.DateBoostDynamicFunction, SearchIndex.BibliometricBoostDynamicFunction });
            MockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(ResultTestData());
            _mockAppUserRepository.Setup(x => x.GetCompanyNameByUser(It.IsAny<int>())).Returns("Test Company");
            _mockAccessCodeFilterProvider.Setup(x => x.GetFilterByUser(It.IsAny<int>(), It.IsAny<int>())).Returns("AccessCode:(\"_FREE_\")");
            _mockAccessCodeFilterProvider.Setup(x => x.GetExcludedSourcesSolrFilter()).Returns("NOT SourceId:(\"1422\")");


            //Act
            var actual = _target.Search(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(4, _solrIndexSearcher.FilterQueries.Count);
            Assert.AreEqual(12, _solrIndexSearcher.Facet.Facets.Count);
        }

        /// <summary>
        /// Scenario: Test method for "Search" with similar document request.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void SearchForSimilarDocumentSearchTest()
        {
            //Arrange
            var request = new SearchRequest
            {
                StartOffset = 0,
                UserId = 11109,
                SimilarCaseSearch = new SimilarCaseSearch
                {
                    SourceDocumentId = "123"
                },
                SearchType = SearchType.Basic,
                Sort = TextSearchSortOrder.RelevanceDesc
            };
            request.SimilarCaseSearch.ChunkIds.Add("1234567");
            var fields = SearchField.GetFields(CultureCode.DutchNetherlands);
            _mockCustomFilterRequestProcessor.Setup(x => x.AppliedCustomFilters).Returns(new List<CustomFilterDetail>());
            _mockCustomFilterRequestProcessor.Setup(x => x.Process(It.IsAny<string>(), It.IsAny<bool>()));
            _mockCustomFilterRequestProcessor.SetupProperty(x => x.FilterQuery, null);
            _mockCustomFilterRequestProcessor.SetupGet(x => x.QueryParameters).Returns(new List<KeyValuePair<string, string>>());
            _mockCollectionFilterRequestProcessor.Setup(x => x.ProcessCollectionFilter(It.IsAny<int>(), It.IsAny<ICollection<long>>()));
            _mockCollectionFilterRequestProcessor.SetupProperty(x => x.FilterQuery, null);
            _mockCollectionFilterRequestProcessor.Setup(x => x.AppliedCollectionFilters).Returns(new List<CollectionFilterDetail>());
            fields.AddRange(new List<string> { SearchIndex.TextQueryWeightDynamicFunction, SearchIndex.DateBoostDynamicFunction, SearchIndex.BibliometricBoostDynamicFunction });
            MockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(ResultTestData());
            _mockAppUserRepository.Setup(x => x.GetCompanyNameByUser(It.IsAny<int>())).Returns("Test Company");
            _mockAccessCodeFilterProvider.Setup(x => x.GetFilterByUser(It.IsAny<int>(), It.IsAny<int>())).Returns("AccessCode:(\"_FREE_\")");
            _mockAccessCodeFilterProvider.Setup(x => x.GetExcludedSourcesSolrFilter()).Returns("NOT SourceId:(\"1422\")");
            var similarCaseServiceResponse = new SimilarCaseServiceResponse { TotalDocuments = 1 };
            similarCaseServiceResponse.DocumentsIds.Add("12345");
            _mockSimilarCaseProvider.Setup(x => x.GetSimilarCases(It.IsAny<SimilarCaseServiceRequest>())).Returns(similarCaseServiceResponse);

            //Act
            var actual = _target.Search(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.NumberFound);
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Dossiers the search result test data.
        /// </summary>
        /// <returns></returns>
        public static SolrResult DossierSearchResultTestData()
        {
            var result = new SolrResult
            {
                NumberFound = 3,
                Header = new ResponseHeader
                {
                    QueryTime = 100
                },
                Documents = new List<SolrDocument>
                {
                    new SolrDocument
                    {
                        Fields = new List<DocumentField>
                        {
                            new DocumentField(SearchIndex.Id, "739454"),
                            new DocumentField(SearchIndex.Url, "http://deeplink.rechtspraak.nl/uitspraak?id=ECLI:NL:RBGEL:2016:3037"),
                            new DocumentField(SearchIndex.DateAdd, DateTime.SpecifyKind(new DateTime(2016, 06, 07, 00, 00, 00, DateTimeKind.Unspecified), DateTimeKind.Utc), typeof(DateTime?)),
                            new DocumentField(SearchIndex.DocumentVisibility, new[] {DocumentVisibility.Default}),
                            new DocumentField(SearchIndex.JurisdictionHf, new[] {"0|010_Nederland", "1|010_Nederland|010_Rechtspraak"}),
                            new DocumentField(SearchIndex.Publisher, "Diversen"),
                            new DocumentField(SearchIndex.Source, new[] {"Rechtspraak.nl"}),
                            new DocumentField(SearchIndex.LawArea, new[] {"Strafrecht/Strafvordering"}),
                            new DocumentField(SearchIndex.DateEnactment, DateTime.SpecifyKind(new DateTime(2016, 05, 31, 00, 00, 00, DateTimeKind.Unspecified), DateTimeKind.Utc), typeof(DateTime?)),
                            new DocumentField(SearchIndex.DatePublication, DateTime.SpecifyKind(new DateTime(2016, 06, 07, 00, 00, 00, DateTimeKind.Unspecified), DateTimeKind.Utc), typeof(DateTime?)),
                            new DocumentField(SearchIndex.PublicationNumber, "ECLI:NL:RBGEL:2016:3037"),
                            new DocumentField(SearchIndex.SearchNumber, "ECLI:NL:RBGEL:2016:3037"),
                            new DocumentField(SearchIndex.CaseNumber, "05/740479-15"),
                            new DocumentField(SearchIndex.Annotated, false, typeof (bool?)),
                            new DocumentField(SearchIndex.TitleText, "De verdachte heeft zich gedurende een lange periode van meerdere jaren schuldig gemaakt aan seksueel misbruik van meerdere (jonge) vrouwen. Verdachte maakte telkens (onder een andere naam en met een profielfoto van een andere en jongere man) contact via diverse datingsites en dwong deze vrouwen vervolgens tot het plegen van ontuchtige handelingen voor de webcam. Verdachte is veroordeeld tot een gevangenisstraf voor de duur van 3 jaar, waarvan 1 jaar voorwaardelijk. Ook moet hij een tweetal slachtoffers immateriële schadevergoedingen betalen."),
                            new DocumentField(SearchIndex.SummaryText, "De verdachte heeft zich gedurende een lange periode van meerdere jaren schuldig gemaakt aan seksueel misbruik van meerdere (jonge) vrouwen. Verdachte maakte telkens (onder een andere naam en met een profielfoto van een andere en jongere man) contact via diverse datingsites en dwong deze vrouwen vervolgens tot het plegen van ontuchtige handelingen voor de webcam. Verdachte is veroordeeld tot een gevangenisstraf voor de duur van 3 jaar, waarvan 1 jaar voorwaardelijk. Ook moet hij een tweetal slachtoffers immateriële schadevergoedingen betalen."),
                            new DocumentField(SearchIndex.Authors, new[] {"Onbekend"}),
                            new DocumentField(SearchIndex.ParlDossierNumber, new[] {"Onbekend"}),
                            new DocumentField(SearchIndex.Score, 3.0869288, typeof (float?))
                        }
                    },
                    new SolrDocument
                    {
                        Fields = new List<DocumentField>
                        {
                            new DocumentField(SearchIndex.Id, "734949"),
                            new DocumentField(SearchIndex.Url, "http://test.legalintelligence.com/ProtectedContent/Repository/View.aspx?publisher=SDU&extSource=JOR&extId=J70716"),
                            new DocumentField(SearchIndex.DateAdd, DateTime.SpecifyKind(new DateTime(2016, 02, 29, 00, 00, 00, DateTimeKind.Unspecified), DateTimeKind.Utc), typeof(DateTime?)),
                            new DocumentField(SearchIndex.DocumentVisibility, new[] {DocumentVisibility.Default}),
                            new DocumentField(SearchIndex.JurisdictionHf, new[] {"0|010_Nederland", "1|010_Nederland|010_Rechtspraak"}),
                            new DocumentField(SearchIndex.Publisher, "SDU"),
                            new DocumentField(SearchIndex.IssuingInstitution, "Gerechtshof Amsterdam"),
                            new DocumentField(SearchIndex.Source, new[] {"JOR"}),
                            new DocumentField(SearchIndex.LawArea, new[] {"Ondernemingsrecht (BW 2)"}),
                            new DocumentField(SearchIndex.DatePublication, DateTime.SpecifyKind(new DateTime(2012, 01, 01, 00, 00, 00, DateTimeKind.Unspecified), DateTimeKind.Utc), typeof(DateTime?)),
                            new DocumentField(SearchIndex.IssueNumber, "JOR/2012/000006"),
                            new DocumentField(SearchIndex.PublicationNumber, "JOR 2012/183"),
                            new DocumentField(SearchIndex.SearchNumber, "JOR/2012/000183"),
                            new DocumentField(SearchIndex.CaseNumber, "23-001973-10"),
                            new DocumentField(SearchIndex.Annotated, true, typeof (bool?)),
                            new DocumentField(SearchIndex.TitleText, "21-03-2012, Gerechtshof Amsterdam, zaaknr. 23-001973-10, LJN BV9945 (annotatie) - Voorwetenschap, Toetsingskader “gebruik maken van”, Verwijzing naar HvJ EU 23 december 2009, «JOR» 2010/70, m.nt. Nelemans (Spector Photo Group), Strafoplegging, Hoger beroep van Rb. Amsterdam 31 maart 2010, «JOR» 2010/232, m.nt. Italianer (Bron: JOR 2012/183)"),
                            new DocumentField(SearchIndex.Authors, new[] {"Italianer, J."}),
                            new DocumentField(SearchIndex.ParlDossierNumber, new[] {"Onbekend"}),
                            new DocumentField(SearchIndex.Score, 5.3389626, typeof (float?))
                        }
                    },
                    new SolrDocument
                    {
                        Fields = new List<DocumentField>
                        {
                            new DocumentField(SearchIndex.Id, "758228"),
                            new DocumentField(SearchIndex.Url, "http://wetten.overheid.nl/BWBR0001840"),
                            new DocumentField(SearchIndex.DateAdd, DateTime.SpecifyKind(new DateTime(2016, 03, 10, 00, 00, 00, DateTimeKind.Unspecified), DateTimeKind.Utc), typeof(DateTime?)),
                            new DocumentField(SearchIndex.DocumentVisibility, new[] {DocumentVisibility.Default}),
                            new DocumentField(SearchIndex.JurisdictionHf, new[] {"0|010_Nederland", "1|010_Nederland|010_Wet- en regelgeving"}),
                            new DocumentField(SearchIndex.Publisher, "Diversen"),
                            new DocumentField(SearchIndex.IssuingInstitution, "Binnenlandse Zaken en Koninkrijksrelaties"),
                            new DocumentField(SearchIndex.Source, new[] {"wetten.nl"}),
                            new DocumentField(SearchIndex.LawArea, new[] {"Overheid, bestuur en koninkrijk", "Staats- en bestuursrecht", "Staatsrecht"}),
                            new DocumentField(SearchIndex.DateEnactment, DateTime.SpecifyKind(new DateTime(1840, 09, 12, 00, 00, 00, DateTimeKind.Unspecified), DateTimeKind.Utc), typeof(DateTime?)),
                            new DocumentField(SearchIndex.DatePublication, DateTime.SpecifyKind(new DateTime(1840, 09, 12, 00, 00, 00, DateTimeKind.Unspecified), DateTimeKind.Utc), typeof(DateTime?)),
                            new DocumentField(SearchIndex.PublicationNumber, "BWBR0001840"),
                            new DocumentField(SearchIndex.SearchNumber, "BWBR0001840"),
                            new DocumentField(SearchIndex.LawDocumentType, LawDocumentType.NLLaw),
                            new DocumentField(SearchIndex.LawId, "BWBR0001840"),
                            new DocumentField(SearchIndex.Annotated, false, typeof (bool?)),
                            new DocumentField(SearchIndex.TitleText, "Grondwet"),
                            new DocumentField(SearchIndex.Authors, new[] {"Onbekend"}),
                            new DocumentField(SearchIndex.ParlDossierNumber, new[] {"Onbekend"}),
                            new DocumentField(SearchIndex.Score, 15.255177, typeof (float?))
                        }
                    }
                },
                JsonFacet = new JsonFacetResult
                {
                    Facets = new Dictionary<string, JsonFacet>
                    {
                        {
                            "Jurisdiction_HF",
                            new JsonFacet
                            {
                                Buckets = new List<JsonFacetBucket>
                                {
                                    new JsonFacetBucket {Value = "1|010_Nederland|010_Rechtspraak", Count = 5},
                                    new JsonFacetBucket {Value = "1|010_Nederland|030_Officiële publicaties", Count = 1},
                                    new JsonFacetBucket {Value = "1|010_Nederland|250_Verdragen", Count = 2},
                                    new JsonFacetBucket {Value = "1|011_Lokaal|000_Regelingen", Count = 50},
                                    new JsonFacetBucket {Value = "1|011_Lokaal|030_Officiële publicaties", Count = 3},
                                    new JsonFacetBucket {Value = "1|015_Europa|000_Internationaal", Count = 1},
                                    new JsonFacetBucket {Value = "1|015_Europa|010_Rechtspraak", Count = 1},
                                    new JsonFacetBucket {Value = "1|015_Europa|060_Verdragen", Count = 1}
                                }
                            }
                        },
                        {
                            "Source_HF",
                            new JsonFacet
                            {
                                Buckets = new List<JsonFacetBucket>
                                {
                                    new JsonFacetBucket {Value = "0|500_Naslagwerken", Count = 3},
                                    new JsonFacetBucket {Value = "0|200_Tijdschriften", Count = 2},
                                    new JsonFacetBucket {Value = "0|600_Boeken", Count = 1},
                                    new JsonFacetBucket {Value = "0|800_Websites", Count = 1},
                                    new JsonFacetBucket {Value = "0|300_Nieuwsbrieven", Count = 2},
                                    new JsonFacetBucket {Value = "1|200_Tijdschriften|250_Contracteren", Count = 1},
                                    new JsonFacetBucket {Value = "0|600_Intern", Count = 3}
                                }
                            }
                        }
                    }
                },
                FacetQueries = new Dictionary<string, int>
                {
                    {"DatePublication:[2010-01-01T00:00:00.000Z TO 2010-12-31T00:00:00.000Z] OR DateEnactment:[2010-01-01T00:00:00.000Z TO 2010-12-31T00:00:00.000Z]", 7}
                }
            };
            return result;
        }

        /// <summary>
        /// Results the test data.
        /// </summary>
        /// <returns>
        /// Returns Solr result
        /// </returns>
        public static SolrResult ResultTestData()
        {
            var result = new SolrResult
            {
                NumberFound = 100,
                Header = new ResponseHeader
                {
                    QueryTime = 100
                },
                Documents = new List<SolrDocument>
                {
                    new SolrDocument
                    {
                        Fields = new List<DocumentField>
                        {
                            new DocumentField(SearchIndex.Id, "14340721"),
                            new DocumentField(SearchIndex.Url, "http://deeplink.rechtspraak.nl/uitspraak?id=ECLI:NL:RBGEL:2016:3037"),
                            new DocumentField(SearchIndex.DateAdd, DateTime.SpecifyKind(new DateTime(2016, 06, 07, 00, 00, 00, DateTimeKind.Unspecified), DateTimeKind.Utc), typeof(DateTime?)),
                            new DocumentField(SearchIndex.DocumentVisibility, new[] {DocumentVisibility.Default}),
                            new DocumentField(SearchIndex.JurisdictionHf, new[] {"0|010_Nederland", "1|010_Nederland|010_Rechtspraak"}),
                            new DocumentField(SearchIndex.Publisher, "Diversen"),
                            new DocumentField(SearchIndex.Source, new[] {"Rechtspraak.nl"}),
                            new DocumentField(SearchIndex.LawArea, new[] {"Strafrecht/Strafvordering"}),
                            new DocumentField(SearchIndex.DateEnactment, DateTime.SpecifyKind(new DateTime(2016, 05, 31, 00, 00, 00, DateTimeKind.Unspecified), DateTimeKind.Utc), typeof(DateTime?)),
                            new DocumentField(SearchIndex.DatePublication, DateTime.SpecifyKind(new DateTime(2016, 06, 07, 00, 00, 00, DateTimeKind.Unspecified), DateTimeKind.Utc), typeof(DateTime?)),
                            new DocumentField(SearchIndex.PublicationNumber, "ECLI:NL:RBGEL:2016:3037"),
                            new DocumentField(SearchIndex.SearchNumber, "ECLI:NL:RBGEL:2016:3037"),
                            new DocumentField(SearchIndex.SearchNumbers, new [] { "ECLI:NL:RBGEL:2016:3037" }),
                            new DocumentField(SearchIndex.SpecialFeatures, new []
                            {
                                "LAW_HISTORY|fq={!simple qf=SearchNumbers v=\"TRB/2018/000223\"}"
                            }),
                            new DocumentField(SearchIndex.CaseNumber, "05/740479-15"),
                            new DocumentField(SearchIndex.Annotated, false, typeof (bool?)),
                            new DocumentField(SearchIndex.TitleText, "De verdachte heeft zich gedurende een lange periode van meerdere jaren schuldig gemaakt aan seksueel misbruik van meerdere (jonge) vrouwen. Verdachte maakte telkens (onder een andere naam en met een profielfoto van een andere en jongere man) contact via diverse datingsites en dwong deze vrouwen vervolgens tot het plegen van ontuchtige handelingen voor de webcam. Verdachte is veroordeeld tot een gevangenisstraf voor de duur van 3 jaar, waarvan 1 jaar voorwaardelijk. Ook moet hij een tweetal slachtoffers immateriële schadevergoedingen betalen."),
                            new DocumentField(SearchIndex.SummaryText, "De verdachte heeft zich gedurende een lange periode van meerdere jaren schuldig gemaakt aan seksueel misbruik van meerdere (jonge) vrouwen. Verdachte maakte telkens (onder een andere naam en met een profielfoto van een andere en jongere man) contact via diverse datingsites en dwong deze vrouwen vervolgens tot het plegen van ontuchtige handelingen voor de webcam. Verdachte is veroordeeld tot een gevangenisstraf voor de duur van 3 jaar, waarvan 1 jaar voorwaardelijk. Ook moet hij een tweetal slachtoffers immateriële schadevergoedingen betalen."),
                            new DocumentField(SearchIndex.Authors, new[] {"Onbekend"}),
                            new DocumentField(SearchIndex.ParlDossierNumber, new[] {"Onbekend"}),
                            new DocumentField(SearchIndex.Score, 3.0869288, typeof (float?))
                        }
                    },
                    new SolrDocument
                    {
                        Fields = new List<DocumentField>
                        {
                            new DocumentField(SearchIndex.Id, "13651982"),
                            new DocumentField(SearchIndex.Url, "http://test.legalintelligence.com/ProtectedContent/Repository/View.aspx?publisher=SDU&extSource=JOR&extId=J70716"),
                            new DocumentField(SearchIndex.DateAdd, DateTime.SpecifyKind(new DateTime(2016, 02, 29, 00, 00, 00, DateTimeKind.Unspecified), DateTimeKind.Utc), typeof(DateTime?)),
                            new DocumentField(SearchIndex.DocumentVisibility, new[] {DocumentVisibility.Default}),
                            new DocumentField(SearchIndex.JurisdictionHf, new[] {"0|010_Nederland", "1|010_Nederland|010_Rechtspraak"}),
                            new DocumentField(SearchIndex.Publisher, "SDU"),
                            new DocumentField(SearchIndex.IssuingInstitution, "Gerechtshof Amsterdam"),
                            new DocumentField(SearchIndex.Source, new[] {"JOR"}),
                            new DocumentField(SearchIndex.LawArea, new[] {"Ondernemingsrecht (BW 2)"}),
                            new DocumentField(SearchIndex.DatePublication, DateTime.SpecifyKind(new DateTime(2012, 01, 01, 00, 00, 00, DateTimeKind.Unspecified), DateTimeKind.Utc), typeof(DateTime?)),
                            new DocumentField(SearchIndex.IssueNumber, "JOR/2012/000006"),
                            new DocumentField(SearchIndex.PublicationNumber, "JOR 2012/183"),
                            new DocumentField(SearchIndex.SearchNumber, "JOR/2012/000183"),
                            new DocumentField(SearchIndex.SearchNumbers, new [] { "JOR/2012/000183" }),
                            new DocumentField(SearchIndex.SpecialFeatures, new []
                            {
                                "LAW_HISTORY|fq={!simple qf=SearchNumbers v=\"TRB/2018/000223\"}",
                                "ECLI|fq=SearchNumbers:ECLI\\:NL\\:CRVB\\:2016\\:4969"
                            }),
                            new DocumentField(SearchIndex.CaseNumber, "23-001973-10"),
                            new DocumentField(SearchIndex.Annotated, true, typeof (bool?)),
                            new DocumentField(SearchIndex.TitleText, "21-03-2012, Gerechtshof Amsterdam, zaaknr. 23-001973-10, LJN BV9945 (annotatie) - Voorwetenschap, Toetsingskader “gebruik maken van”, Verwijzing naar HvJ EU 23 december 2009, «JOR» 2010/70, m.nt. Nelemans (Spector Photo Group), Strafoplegging, Hoger beroep van Rb. Amsterdam 31 maart 2010, «JOR» 2010/232, m.nt. Italianer (Bron: JOR 2012/183)"),
                            new DocumentField(SearchIndex.Authors, new[] {"Italianer, J."}),
                            new DocumentField(SearchIndex.ParlDossierNumber, new[] {"Onbekend"}),
                            new DocumentField(SearchIndex.Score, 5.3389626, typeof (float?))
                        }
                    },
                    new SolrDocument
                    {
                        Fields = new List<DocumentField>
                        {
                            new DocumentField(SearchIndex.Id, "13745137"),
                            new DocumentField(SearchIndex.Url, "http://wetten.overheid.nl/BWBR0001840"),
                            new DocumentField(SearchIndex.DateAdd, DateTime.SpecifyKind(new DateTime(2016, 03, 10, 00, 00, 00, DateTimeKind.Unspecified), DateTimeKind.Utc), typeof(DateTime?)),
                            new DocumentField(SearchIndex.DocumentVisibility, new[] {DocumentVisibility.Default}),
                            new DocumentField(SearchIndex.JurisdictionHf, new[] {"0|010_Nederland", "1|010_Nederland|010_Wet- en regelgeving"}),
                            new DocumentField(SearchIndex.Publisher, "Diversen"),
                            new DocumentField(SearchIndex.IssuingInstitution, "Binnenlandse Zaken en Koninkrijksrelaties"),
                            new DocumentField(SearchIndex.Source, new[] {"wetten.nl"}),
                            new DocumentField(SearchIndex.LawArea, new[] {"Overheid, bestuur en koninkrijk", "Staats- en bestuursrecht", "Staatsrecht"}),
                            new DocumentField(SearchIndex.DateEnactment, DateTime.SpecifyKind(new DateTime(1840, 09, 12, 00, 00, 00, DateTimeKind.Unspecified), DateTimeKind.Utc), typeof(DateTime?)),
                            new DocumentField(SearchIndex.DatePublication, DateTime.SpecifyKind(new DateTime(1840, 09, 12, 00, 00, 00, DateTimeKind.Unspecified), DateTimeKind.Utc), typeof(DateTime?)),
                            new DocumentField(SearchIndex.PublicationNumber, "BWBR0001840"),
                            new DocumentField(SearchIndex.SearchNumber, "BWBR0001840"),
                            new DocumentField(SearchIndex.LawDocumentType, LawDocumentType.NLLaw),
                            new DocumentField(SearchIndex.SearchNumbers, new [] {"BWBR0001840"}),
                            new DocumentField(SearchIndex.SpecialFeatures, new []
                            {
                                "LAW_HISTORY|fq={!simple qf=SearchNumbers v=\"TRB/2018/000223\"}",
                                "MENTIONS|fq={!raw%20f=Text_Text_2}BWBR0001840",
                                "TREATY|link=http://verdragenbank.overheid.nl/verdragen/010974"
                            }),
                            new DocumentField(SearchIndex.LawId, "BWBR0001840"),
                            new DocumentField(SearchIndex.Annotated, false, typeof (bool?)),
                            new DocumentField(SearchIndex.TitleText, "Grondwet"),
                            new DocumentField(SearchIndex.Authors, new[] {"Onbekend"}),
                            new DocumentField(SearchIndex.ParlDossierNumber, new[] {"Onbekend"}),
                            new DocumentField(SearchIndex.Score, 15.255177, typeof (float?))
                        }
                    }
                },
                JsonFacet = new JsonFacetResult
                {
                    Facets = new Dictionary<string, JsonFacet>
                    {
                        {
                            "Jurisdiction_HF",
                            new JsonFacet
                            {
                                Buckets = new List<JsonFacetBucket>
                                {
                                    new JsonFacetBucket {Value = "1|010_Nederland|010_Rechtspraak", Count = 200},
                                    new JsonFacetBucket {Value = "1|010_Nederland|030_Officiële publicaties", Count = 100},
                                    new JsonFacetBucket {Value = "1|010_Nederland|250_Verdragen", Count = 45},
                                    new JsonFacetBucket {Value = "1|011_Lokaal|000_Regelingen", Count = 50},
                                    new JsonFacetBucket {Value = "1|011_Lokaal|030_Officiële publicaties", Count = 50},
                                    new JsonFacetBucket {Value = "1|015_Europa|000_Internationaal", Count = 50},
                                    new JsonFacetBucket {Value = "1|015_Europa|010_Rechtspraak", Count = 25},
                                    new JsonFacetBucket {Value = "1|015_Europa|060_Verdragen", Count = 25}
                                }
                            }
                        },
                        {
                            "Source_HF",
                            new JsonFacet
                            {
                                Buckets = new List<JsonFacetBucket>
                                {
                                    new JsonFacetBucket {Value = "0|500_Naslagwerken", Count = 200},
                                    new JsonFacetBucket {Value = "0|200_Tijdschriften", Count = 150},
                                    new JsonFacetBucket {Value = "0|600_Boeken", Count = 100},
                                    new JsonFacetBucket {Value = "0|800_Websites", Count = 25},
                                    new JsonFacetBucket {Value = "0|300_Nieuwsbrieven", Count = 25},
                                    new JsonFacetBucket {Value = "1|200_Tijdschriften|250_Contracteren", Count = 1},
                                    new JsonFacetBucket {Value = "0|600_Intern", Count = 1}
                                }
                            }
                        }
                    }
                },
                FacetQueries = new Dictionary<string, int>
                {
                    {"DatePublication:[2010-01-01T00:00:00.000Z TO 2010-12-31T00:00:00.000Z] OR DateEnactment:[2010-01-01T00:00:00.000Z TO 2010-12-31T00:00:00.000Z]", 7}
                },
                ExtendedResult = new ExtendedResult()
            };
            result.ExtendedResult.PowerFilters.AddRange(new List<PowerFilter>
            {
                new PowerFilter {Id = "DD_YEAR/4", Value = "2010", Filter = "DatePublication:[2010-01-01T00:00:00.000Z TO 2010-12-31T00:00:00.000Z] OR DateEnactment:[2010-01-01T00:00:00.000Z TO 2010-12-31T00:00:00.000Z]"}
            });
            result.ExtendedResult.TopResults.AddRange(new List<SolrClient.Results.TopResult>
            {
                new SolrClient.Results.TopResult {Id = "term", Value = "ECLI:NL:RBGEL:2016:3037", Filter = "SearchNumber:ECLI:NL:RBGEL:2016:3037"}
            });
            return result;
        }

        /// <summary>
        /// Libraries the catalog result test data.
        /// </summary>
        /// <returns>
        /// Returns Solr result
        /// </returns>
        public static SolrResult LibraryCatalogResultTestData()
        {
            var result = new SolrResult
            {
                NumberFound = 100,
                Header = new ResponseHeader
                {
                    QueryTime = 100
                },
                Documents = new List<SolrDocument>
                {
                    new SolrDocument
                    {
                        Fields = new List<DocumentField>
                        {
                            new DocumentField(SearchIndex.Id, "1424878"),
                            new DocumentField(SearchIndex.Url, "http://li.com/calalogs/1424878"),
                            new DocumentField(SearchIndex.DateAdd, DateTime.SpecifyKind(new DateTime(2019, 12, 19, 00, 00, 00, DateTimeKind.Unspecified), DateTimeKind.Utc), typeof(DateTime?)),
                            new DocumentField(SearchIndex.DocumentVisibility, new[] {DocumentVisibility.Catalog}),
                            new DocumentField(SearchIndex.SourceHf, new[] {"0|100_Intern", "1|100_Intern|250_LI Catalogus", "2|100_Intern|250_LI Catalogus|250_Boek"}),
                            new DocumentField(SearchIndex.Publisher, "Diversen"),
                            new DocumentField(SearchIndex.Source, new[] {"LI Catalogus"}),
                            new DocumentField(SearchIndex.LawArea, new[] {"Belastingrecht"}),
                            new DocumentField(SearchIndex.DatePublication, DateTime.SpecifyKind(new DateTime(2019, 12, 19, 00, 00, 00, DateTimeKind.Unspecified), DateTimeKind.Utc), typeof(DateTime?)),
                            new DocumentField(SearchIndex.TitleText, "Practical projects in legal KM; A year of living knowledgeably"),
                            new DocumentField(SearchIndex.SummaryText, "Practical Projects in Legal KM is essential reading for law firm partners and knowledge professionals. Structured around 12 practical knowledge management (KM) projects, this unique report bridges the gap between theory and practice, and includes multiple checklists and form templates so you can hit the ground running.<BR/>While firms have long realised that the business of law is based on knowledge, market conditions have forced firms to fundamentally re-examine their approach to KM. Current KM is much more than simply sharing knowledge. Value adding KM needs to evolve with the constantly changing demands of your firm's clients, act as a key contributor to business development, and offer unique insight into pricing strategies.<BR/>Practical Projects in Legal KM will help you develop, promote and maintain an innovative knowledge sharing culture that makes a significant contribution to the profitability and efficiency of their firm. It will focus on what clients really need and how KM works internally from a client's perspective."),
                            new DocumentField(SearchIndex.PrimaryTitle, "Practical projects in legal KM; A year of living knowledgeably - Druk:1 - 2016 - LI Catalogus Legal Intelligence"),
                            new DocumentField(SearchIndex.SecondaryTitle, "Boek - Diversen"),
                            new DocumentField(SearchIndex.Authors, new[] {"Russell, H."}),
                            new DocumentField(SearchIndex.AccessCode, new[] {"LICATALOG_2_NW"}),
                            new DocumentField(SearchIndex.Score, 3.0869288, typeof (float?))
                        }
                    },
                    new SolrDocument
                    {
                        Fields = new List<DocumentField>
                        {
                            new DocumentField(SearchIndex.Id, "1424879"),
                            new DocumentField(SearchIndex.Url, "http://li.com/calalogs/1424879"),
                            new DocumentField(SearchIndex.DateAdd, DateTime.SpecifyKind(new DateTime(2019, 12, 20, 00, 00, 00, DateTimeKind.Unspecified), DateTimeKind.Utc), typeof(DateTime?)),
                            new DocumentField(SearchIndex.DocumentVisibility, new[] {DocumentVisibility.Catalog}),
                            new DocumentField(SearchIndex.SourceHf, new[] {"0|100_Intern", "1|100_Intern|250_LI Catalogus", "2|100_Intern|250_LI Catalogus|250_Boek"}),
                            new DocumentField(SearchIndex.Publisher, "Kluwer"),
                            new DocumentField(SearchIndex.Source, new[] {"LI Catalogus"}),
                            new DocumentField(SearchIndex.LawArea, new[] {"Belastingrecht"}),
                            new DocumentField(SearchIndex.DatePublication, DateTime.SpecifyKind(new DateTime(2019, 12, 20, 00, 00, 00, DateTimeKind.Unspecified), DateTimeKind.Utc), typeof(DateTime?)),
                            new DocumentField(SearchIndex.TitleText, "Companies and other legal persons under Netherlands law and Netherlands Antilles law; Volume 1"),
                            new DocumentField(SearchIndex.SummaryText, "A tool of practicular value to legal professionals in the field, \"Companies and Other Legal Persons Under Netherlands and Netherlands Antilles Law\" provides the Dutch and Netherlands Antilles law on legal persons translated into English. For easy use, the Dutch Regulation of legal persons is published in its original text alongside the English translation. Practical components including the following: texts of related company laws (for example, on transfer of the corporate seat and pro forma foreign companies); a cross-reference survey by Professor Pieter Sanders presenting vital distinctions in Dutch law; and a complete index."),
                            new DocumentField(SearchIndex.PrimaryTitle, "Companies and other legal persons under Netherlands law and Netherlands Antilles law; Volume 1 - Druk:onbekend - 2015 - LI Catalogus Legal Intelligence"),
                            new DocumentField(SearchIndex.SecondaryTitle, "Losbladige - Kluwer"),
                            new DocumentField(SearchIndex.Authors, new[] {"Thomas, R.L.", "Warendorf, H.C.S."}),
                            new DocumentField(SearchIndex.AccessCode, new[] {"LICATALOG_2_NW"}),
                            new DocumentField(SearchIndex.Score, 2.0869288, typeof (float?))
                        }
                    },
                    new SolrDocument
                    {
                        Fields = new List<DocumentField>
                        {
                             new DocumentField(SearchIndex.Id, "1424881"),
                            new DocumentField(SearchIndex.Url, "http://li.com/calalogs/1424881"),
                            new DocumentField(SearchIndex.DateAdd, DateTime.SpecifyKind(new DateTime(2019, 12, 21, 00, 00, 00, DateTimeKind.Unspecified), DateTimeKind.Utc), typeof(DateTime?)),
                            new DocumentField(SearchIndex.DocumentVisibility, new[] {DocumentVisibility.Catalog}),
                            new DocumentField(SearchIndex.SourceHf, new[] {"0|100_Intern", "1|100_Intern|250_LI Catalogus", "2|100_Intern|250_LI Catalogus|250_Tijdschrift"}),
                            new DocumentField(SearchIndex.Publisher, "Kluwer"),
                            new DocumentField(SearchIndex.Source, new[] {"LI Catalogus"}),
                            new DocumentField(SearchIndex.LawArea, new[] {"Belastingrecht"}),
                            new DocumentField(SearchIndex.DatePublication, DateTime.SpecifyKind(new DateTime(2019, 12, 21, 00, 00, 00, DateTimeKind.Unspecified), DateTimeKind.Utc), typeof(DateTime?)),
                            new DocumentField(SearchIndex.TitleText, "Infotrading Auteurs-, Media- en Informatierecht [AMI], tijdschrift voor"),
                            new DocumentField(SearchIndex.SummaryText, "Gesloten archief"),
                            new DocumentField(SearchIndex.PrimaryTitle, "Infotrading Auteurs-, Media- en Informatierecht [AMI], tijdschrift voor - Druk:onbekend - 2015 - LI Catalogus Legal Intelligence"),
                            new DocumentField(SearchIndex.SecondaryTitle, "Tijdschrift - Kluwer"),
                            new DocumentField(SearchIndex.Authors, new[] {"Thomas, R.L.", "Warendorf, H.C.S."}),
                            new DocumentField(SearchIndex.AccessCode, new[] {"LICATALOG_2_NW"}),
                            new DocumentField(SearchIndex.Score, 2.0869288, typeof (float?))
                        }
                    }
                }
            };

            return result;
        }

        /// <summary>
        /// Citation dossiers the search result test data.
        /// </summary>
        /// <returns></returns>
        public static SolrResult CitationDossierSearchResultTestData()
        {
            var result = new SolrResult
            {
                NumberFound = 3,
                Header = new ResponseHeader
                {
                    QueryTime = 100
                },
                Documents = new List<SolrDocument>
                {
                    new SolrDocument
                    {
                        Fields = new List<DocumentField>
                        {
                            new DocumentField(SearchIndex.Id, "739454"),
                            new DocumentField(SearchIndex.Url, "http://deeplink.rechtspraak.nl/uitspraak?id=ECLI:NL:RBGEL:2016:3037"),
                            new DocumentField(SearchIndex.DateAdd, DateTime.SpecifyKind(new DateTime(2016, 06, 07, 00, 00, 00, DateTimeKind.Unspecified), DateTimeKind.Utc), typeof(DateTime?)),
                            new DocumentField(SearchIndex.DocumentVisibility, new[] {DocumentVisibility.Default}),
                            new DocumentField(SearchIndex.JurisdictionHf, new[] {"0|010_Nederland", "1|010_Nederland|010_Rechtspraak"}),
                            new DocumentField(SearchIndex.Publisher, "Diversen"),
                            new DocumentField(SearchIndex.Source, new[] {"Rechtspraak.nl"}),
                            new DocumentField(SearchIndex.LawArea, new[] {"Strafrecht/Strafvordering"}),
                            new DocumentField(SearchIndex.DateEnactment, DateTime.SpecifyKind(new DateTime(2016, 05, 31, 00, 00, 00, DateTimeKind.Unspecified), DateTimeKind.Utc), typeof(DateTime?)),
                            new DocumentField(SearchIndex.DatePublication, DateTime.SpecifyKind(new DateTime(2016, 06, 07, 00, 00, 00, DateTimeKind.Unspecified), DateTimeKind.Utc), typeof(DateTime?)),
                            new DocumentField(SearchIndex.PublicationNumber, "ECLI:NL:RBGEL:2016:3037"),
                            new DocumentField(SearchIndex.SearchNumber, "ECLI:NL:RBGEL:2016:3037"),
                            new DocumentField(SearchIndex.CaseNumber, "05/740479-15"),
                            new DocumentField(SearchIndex.Annotated, false, typeof (bool?)),
                            new DocumentField(SearchIndex.TitleText, "De verdachte heeft zich gedurende een lange periode van meerdere jaren schuldig gemaakt aan seksueel misbruik van meerdere (jonge) vrouwen. Verdachte maakte telkens (onder een andere naam en met een profielfoto van een andere en jongere man) contact via diverse datingsites en dwong deze vrouwen vervolgens tot het plegen van ontuchtige handelingen voor de webcam. Verdachte is veroordeeld tot een gevangenisstraf voor de duur van 3 jaar, waarvan 1 jaar voorwaardelijk. Ook moet hij een tweetal slachtoffers immateriële schadevergoedingen betalen."),
                            new DocumentField(SearchIndex.SummaryText, "De verdachte heeft zich gedurende een lange periode van meerdere jaren schuldig gemaakt aan seksueel misbruik van meerdere (jonge) vrouwen. Verdachte maakte telkens (onder een andere naam en met een profielfoto van een andere en jongere man) contact via diverse datingsites en dwong deze vrouwen vervolgens tot het plegen van ontuchtige handelingen voor de webcam. Verdachte is veroordeeld tot een gevangenisstraf voor de duur van 3 jaar, waarvan 1 jaar voorwaardelijk. Ook moet hij een tweetal slachtoffers immateriële schadevergoedingen betalen."),
                            new DocumentField(SearchIndex.Authors, new[] {"Onbekend"}),
                            new DocumentField(SearchIndex.ParlDossierNumber, new[] {"Onbekend"}),
                            new DocumentField(SearchIndex.Score, 3.0869288, typeof (float?)),
                            new DocumentField(SearchIndex.HasAccess, true, typeof (bool?))
                        }
                    },
                    new SolrDocument
                    {
                        Fields = new List<DocumentField>
                        {
                            new DocumentField(SearchIndex.Id, "734949"),
                            new DocumentField(SearchIndex.Url, "http://test.legalintelligence.com/ProtectedContent/Repository/View.aspx?publisher=SDU&extSource=JOR&extId=J70716"),
                            new DocumentField(SearchIndex.DateAdd, DateTime.SpecifyKind(new DateTime(2016, 02, 29, 00, 00, 00, DateTimeKind.Unspecified), DateTimeKind.Utc), typeof(DateTime?)),
                            new DocumentField(SearchIndex.DocumentVisibility, new[] {DocumentVisibility.Default}),
                            new DocumentField(SearchIndex.JurisdictionHf, new[] {"0|010_Nederland", "1|010_Nederland|010_Rechtspraak"}),
                            new DocumentField(SearchIndex.Publisher, "SDU"),
                            new DocumentField(SearchIndex.IssuingInstitution, "Gerechtshof Amsterdam"),
                            new DocumentField(SearchIndex.Source, new[] {"JOR"}),
                            new DocumentField(SearchIndex.LawArea, new[] {"Ondernemingsrecht (BW 2)"}),
                            new DocumentField(SearchIndex.DatePublication, DateTime.SpecifyKind(new DateTime(2012, 01, 01, 00, 00, 00, DateTimeKind.Unspecified), DateTimeKind.Utc), typeof(DateTime?)),
                            new DocumentField(SearchIndex.IssueNumber, "JOR/2012/000006"),
                            new DocumentField(SearchIndex.PublicationNumber, "JOR 2012/183"),
                            new DocumentField(SearchIndex.SearchNumber, "JOR/2012/000183"),
                            new DocumentField(SearchIndex.CaseNumber, "23-001973-10"),
                            new DocumentField(SearchIndex.Annotated, true, typeof (bool?)),
                            new DocumentField(SearchIndex.TitleText, "21-03-2012, Gerechtshof Amsterdam, zaaknr. 23-001973-10, LJN BV9945 (annotatie) - Voorwetenschap, Toetsingskader “gebruik maken van”, Verwijzing naar HvJ EU 23 december 2009, «JOR» 2010/70, m.nt. Nelemans (Spector Photo Group), Strafoplegging, Hoger beroep van Rb. Amsterdam 31 maart 2010, «JOR» 2010/232, m.nt. Italianer (Bron: JOR 2012/183)"),
                            new DocumentField(SearchIndex.Authors, new[] {"Italianer, J."}),
                            new DocumentField(SearchIndex.ParlDossierNumber, new[] {"Onbekend"}),
                            new DocumentField(SearchIndex.Score, 5.3389626, typeof (float?)),
                            new DocumentField(SearchIndex.HasAccess, true, typeof (bool?))
                        }
                    },
                    new SolrDocument
                    {
                        Fields = new List<DocumentField>
                        {
                            new DocumentField(SearchIndex.Id, "758228"),
                            new DocumentField(SearchIndex.Url, "http://wetten.overheid.nl/BWBR0001840"),
                            new DocumentField(SearchIndex.DateAdd, DateTime.SpecifyKind(new DateTime(2016, 03, 10, 00, 00, 00, DateTimeKind.Unspecified), DateTimeKind.Utc), typeof(DateTime?)),
                            new DocumentField(SearchIndex.DocumentVisibility, new[] {DocumentVisibility.Default}),
                            new DocumentField(SearchIndex.JurisdictionHf, new[] {"0|010_Nederland", "1|010_Nederland|010_Wet- en regelgeving"}),
                            new DocumentField(SearchIndex.Publisher, "Diversen"),
                            new DocumentField(SearchIndex.IssuingInstitution, "Binnenlandse Zaken en Koninkrijksrelaties"),
                            new DocumentField(SearchIndex.Source, new[] {"wetten.nl"}),
                            new DocumentField(SearchIndex.LawArea, new[] {"Overheid, bestuur en koninkrijk", "Staats- en bestuursrecht", "Staatsrecht"}),
                            new DocumentField(SearchIndex.DateEnactment, DateTime.SpecifyKind(new DateTime(1840, 09, 12, 00, 00, 00, DateTimeKind.Unspecified), DateTimeKind.Utc), typeof(DateTime?)),
                            new DocumentField(SearchIndex.DatePublication, DateTime.SpecifyKind(new DateTime(1840, 09, 12, 00, 00, 00, DateTimeKind.Unspecified), DateTimeKind.Utc), typeof(DateTime?)),
                            new DocumentField(SearchIndex.PublicationNumber, "BWBR0001840"),
                            new DocumentField(SearchIndex.SearchNumber, "BWBR0001840"),
                            new DocumentField(SearchIndex.LawDocumentType, LawDocumentType.NLLaw),
                            new DocumentField(SearchIndex.LawId, "BWBR0001840"),
                            new DocumentField(SearchIndex.Annotated, false, typeof (bool?)),
                            new DocumentField(SearchIndex.TitleText, "Grondwet"),
                            new DocumentField(SearchIndex.Authors, new[] {"Onbekend"}),
                            new DocumentField(SearchIndex.ParlDossierNumber, new[] {"Onbekend"}),
                            new DocumentField(SearchIndex.Score, 15.255177, typeof (float?)),
                            new DocumentField(SearchIndex.HasAccess, false, typeof (bool?))
                        }
                    }
                },
                JsonFacet = new JsonFacetResult
                {
                    Facets = new Dictionary<string, JsonFacet>
                    {
                        {
                            "Jurisdiction_HF",
                            new JsonFacet
                            {
                                Buckets = new List<JsonFacetBucket>
                                {
                                    new JsonFacetBucket {Value = "1|010_Nederland|010_Rechtspraak", Count = 5},
                                    new JsonFacetBucket {Value = "1|010_Nederland|030_Officiële publicaties", Count = 1},
                                    new JsonFacetBucket {Value = "1|010_Nederland|250_Verdragen", Count = 2},
                                    new JsonFacetBucket {Value = "1|011_Lokaal|000_Regelingen", Count = 50},
                                    new JsonFacetBucket {Value = "1|011_Lokaal|030_Officiële publicaties", Count = 3},
                                    new JsonFacetBucket {Value = "1|015_Europa|000_Internationaal", Count = 1},
                                    new JsonFacetBucket {Value = "1|015_Europa|010_Rechtspraak", Count = 1},
                                    new JsonFacetBucket {Value = "1|015_Europa|060_Verdragen", Count = 1}
                                }
                            }
                        },
                        {
                            "Source_HF",
                            new JsonFacet
                            {
                                Buckets = new List<JsonFacetBucket>
                                {
                                    new JsonFacetBucket {Value = "0|500_Naslagwerken", Count = 3},
                                    new JsonFacetBucket {Value = "0|200_Tijdschriften", Count = 2},
                                    new JsonFacetBucket {Value = "0|600_Boeken", Count = 1},
                                    new JsonFacetBucket {Value = "0|800_Websites", Count = 1},
                                    new JsonFacetBucket {Value = "0|300_Nieuwsbrieven", Count = 2},
                                    new JsonFacetBucket {Value = "1|200_Tijdschriften|250_Contracteren", Count = 1},
                                    new JsonFacetBucket {Value = "0|600_Intern", Count = 3}
                                }
                            }
                        }
                    }
                },
                FacetQueries = new Dictionary<string, int>
                {
                    {"DatePublication:[2010-01-01T00:00:00.000Z TO 2010-12-31T00:00:00.000Z] OR DateEnactment:[2010-01-01T00:00:00.000Z TO 2010-12-31T00:00:00.000Z]", 7}
                }
            };
            return result;
        }

        #endregion
    }
}
