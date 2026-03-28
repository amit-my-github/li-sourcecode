using LI.BusinessLayer.Search;
using LI.BusinessLayer.Search.CustomFilter;
using LI.BusinessLayer.Search.Navigation;
using LI.BusinessLayer.Search.Query;
using LI.BusinessLayer.Search.ScenarioSearch;
using LI.BusinessLayer.Search.Source;
using LI.BusinessLayer.Search.SpecialFeature;
using LI.BusinessLayer.Search.TextSearch;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.Search;
using LI.Core.Extensions;
using LI.Core.Solr.Data;
using LI.Core.Solr.Field;
using LI.Data.Entity.DTO;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.Search;
using LI.Model.BusinessModel.Search.SourceSearch;
using LI.Model.BusinessModel.SearchV2;
using LI.SolrClient.Query;
using LI.SolrClient.Results;
using LI.SolrClient.Search.Facet;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using Concept = LI.SolrClient.Results.Concept;
using NavigationGroup = LI.Model.BusinessModel.Search.Navigation.NavigationGroup;
using SearchRequest = LI.Model.BusinessModel.SearchV2.SearchRequest;

namespace LI.BusinessLayer.Test.Search.TextSearch
{
    /// <summary>
    /// Text search executor test class
    /// </summary>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
    [TestClass]
    public class TextSearchExecutorTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private ISearchExecutor _target;

        /// <summary>
        /// The mock application user repository
        /// </summary>
        private Mock<IAppUserRepository> _mockAppUserRepository;

        /// <summary>
        /// The mock text searcher
        /// </summary>
        private Mock<ITextSearcher> _mockTextSearcher;

        /// <summary>
        /// The mock logger
        /// </summary>
        private Mock<ILogger> _mockLogger;

        /// <summary>
        /// The mock custom filter provider
        /// </summary>
        private Mock<ICustomFilterProvider> _mockCustomFilterProvider;

        /// <summary>
        /// The mock scenario search analyzer
        /// </summary>
        private Mock<IScenarioSearchAnalyzer> _mockScenarioSearchAnalyzer;

        /// <summary>
        /// The mock source information provider
        /// </summary>
        private Mock<ISourceInformationProvider> _mockSourceInformationProvider;

        /// <summary>
        /// The mock special feature provider
        /// </summary>
        private Mock<ISpecialFeatureProvider> _mockSpecialFeatureProvider;

        /// <summary>
        /// The mock ecli primary document finder
        /// </summary>
        private Mock<IEcliPrimaryDocumentFinder> _mockEcliPrimaryDocumentFinder;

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
            _mockTextSearcher = new Mock<ITextSearcher>();
            _mockAppUserRepository = new Mock<IAppUserRepository>();
            _mockLogger = new Mock<ILogger>();
            _mockCustomFilterProvider = new Mock<ICustomFilterProvider>();
            _mockScenarioSearchAnalyzer = new Mock<IScenarioSearchAnalyzer>();
            _mockSourceInformationProvider = new Mock<ISourceInformationProvider>();
            _mockSpecialFeatureProvider = new Mock<ISpecialFeatureProvider>();
            _mockEcliPrimaryDocumentFinder = new Mock<IEcliPrimaryDocumentFinder>();
            _target = new TextSearchExecutor(subSiteCode, _mockTextSearcher.Object, new SolrDocumentParser(subSiteCode, _mockSpecialFeatureProvider.Object, _mockEcliPrimaryDocumentFinder.Object)
            {
                UiCultureCode = CultureCode.DutchNetherlands
            }, new NavigationParser(subSiteCode, _mockAppUserRepository.Object)
            {
                UiCultureCode = CultureCode.DutchNetherlands
            }, new PowerFilterGenerator(subSiteCode)
            {
                UiCultureCode = CultureCode.DutchNetherlands
            }, _mockAppUserRepository.Object, _mockLogger.Object, _mockCustomFilterProvider.Object, _mockScenarioSearchAnalyzer.Object, _mockSourceInformationProvider.Object)
            {
                UiCultureCode = CultureCode.DutchNetherlands
            };
            _mockTextSearcher.SetupGet(x => x.AutoClickNavigations).Returns(new List<string>());
            _mockTextSearcher.SetupGet(x => x.Filters).Returns(new List<ISolrQuery>());
            _mockTextSearcher.SetupGet(x => x.ExtraParams).Returns(new List<KeyValuePair<string, string>>());
            _mockTextSearcher.SetupGet(x => x.Fields).Returns(new List<string>());
            _mockTextSearcher.SetupGet(x => x.FacetQueries).Returns(new List<SolrFacetQuery>());
            _mockLogger.SetupGet(x => x.NavigationFilters).Returns(new List<string>());
            _mockLogger.SetupGet(x => x.LawAreas).Returns(new List<string>());
            _mockSourceInformationProvider.SetupGet(x => x.Sources).Returns(new List<string>());
            _mockTextSearcher.SetupGet(x => x.Transactions).Returns(new List<TransactionInformation>());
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
            var request = new SearchRequest
            {
                SearchText = "recht",
                UserId = 11109,
                SearchOption = new SearchOption(),
                SearchType = SearchType.Basic,
                ShowTransactionInformation = true
            };
            _mockAppUserRepository.Setup(x => x.GetCompanyNameByUser(It.IsAny<int>())).Returns("Test Company");
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(new AppUserDTO
            {
                CompID = 2
            });
            _mockTextSearcher.Setup(x => x.Search(It.IsAny<SearchRequest>())).Returns(TextSearcherTest.ResultTestData());
            _mockTextSearcher.SetupGet(x => x.AppliedCustomFilters).Returns(AppliedCustomFilters);
            _mockTextSearcher.SetupGet(x => x.AppliedCollectionFilters).Returns(AppliedCollectionFilters);
            _mockLogger.Setup(x => x.LogResponse(It.IsAny<SolrResult>()));

            //Act
            var actual = _target.Execute(request);

            //Assert
            Assert.AreEqual(100, actual.Count);
            Assert.AreEqual(3, actual.Documents.Count);
            Assert.AreEqual(4, actual.NavigationGroups.Count);
            Assert.AreEqual(1, actual.PowerFilters.Count);
            Assert.AreEqual(2, actual.AppliedCustomFilters.Count);
            Assert.AreEqual(2, actual.AppliedCollectionFilters.Count);
        }

        /// <summary>
        /// Scenario: Test method for "Execute" with auto click.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void ExecuteWithAutoClickTest()
        {
            //Arrange
            var request = new SearchRequest
            {
                SearchText = "recht",
                UserId = 11109,
                SearchOption = new SearchOption(),
                SearchLogging = new SearchLogging
                {
                    SearchAction = SearchAction.Search
                },
                SearchType = SearchType.Basic
            };
            _mockAppUserRepository.Setup(x => x.GetCompanyNameByUser(It.IsAny<int>())).Returns("Test Company");
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(new AppUserDTO
            {
                CompID = 2
            });
            _mockTextSearcher.SetupSequence(x => x.Search(It.IsAny<SearchRequest>())).Returns(AutoClickResultTestData()).Returns(ResultTestData());
            _mockLogger.Setup(x => x.LogResponse(It.IsAny<SolrResult>()));

            //Act
            var actual = _target.Execute(request);

            //Assert
            Assert.AreEqual(10, actual.Count);
            Assert.AreEqual(3, actual.Documents.Count);
            Assert.AreEqual(2, actual.NavigationGroups.Count);
            Assert.AreEqual(1, ((List<NavigationGroup>)actual.NavigationGroups)[0].NavigationItems.Count);
            Assert.AreEqual(1, ((List<NavigationGroup>)actual.NavigationGroups)[1].NavigationItems.Count);
            Assert.AreEqual(2, actual.AutoFilters.Count);
            Assert.AreEqual("NJ", actual.AutoFilters.ElementAt(0).DisplayText);
            Assert.AreEqual("Source:NJ", actual.AutoFilters.ElementAt(0).Filter);
        }

        /// <summary>
        /// Scenario: Test method for "Execute" when parliamentary dossier filter was applied in request.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void ExecuteWhenParliamentaryDossierFilterAppliedWithAutoClickTest()
        {
            //Arrange
            var request = new SearchRequest
            {
                SearchText = "recht",
                UserId = 11109,
                SearchOption = new SearchOption(),
                SearchLogging = new SearchLogging
                {
                    SearchAction = SearchAction.Search
                },
                SearchType = SearchType.Basic
            };
            request.Filters.Add(SolrQueryComment.PrependComment("ParlDossierNumber:32440", "32440"));
            _mockAppUserRepository.Setup(x => x.GetCompanyNameByUser(It.IsAny<int>())).Returns("Test Company");
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(new AppUserDTO
            {
                CompID = 2
            });
            _mockTextSearcher.SetupSequence(x => x.Search(It.IsAny<SearchRequest>())).Returns(ParliamentaryDossierAutoClickResultTestData()).Returns(FirstAutoClickResultOfParliamentaryDossier()).Returns(SecondAutoClickResultOfParliamentaryDossier());
            _mockLogger.Setup(x => x.LogResponse(It.IsAny<SolrResult>()));

            //Act
            var actual = _target.Execute(request);

            //Assert
            Assert.AreEqual(24, actual.Count);
            Assert.IsNotNull(actual.NavigationGroups);
            Assert.AreEqual(4, actual.NavigationGroups.Count);
            Assert.AreEqual(5, actual.NavigationGroups.ElementAt(0).NavigationItems.Count);
            Assert.AreEqual(3, actual.NavigationGroups.ElementAt(1).NavigationItems.Count);
            Assert.AreEqual(3, actual.NavigationGroups.ElementAt(2).NavigationItems.Count);
            Assert.AreEqual(3, actual.NavigationGroups.ElementAt(3).NavigationItems.Count);
            Assert.IsTrue(!actual.NavigationGroups.Any(x => x.NavigationItems.Count == actual.Count));
            _mockTextSearcher.Verify(x => x.Search(It.IsAny<SearchRequest>()), Times.Exactly(3));
        }

        /// <summary>
        /// Scenario: Test method for "Execute" log.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void ExecuteLogTest()
        {
            //Arrange
            var request = new SearchRequest
            {
                SearchText = "recht",
                UserId = 11109,
                SearchLogging = new SearchLogging
                {
                    SearchAction = SearchAction.Search
                },
                SearchType = SearchType.Basic
            };
            request.Filters.AddRange(new List<string>
            {
                "Source:AB"
            });
            _mockAppUserRepository.Setup(x => x.GetCompanyNameByUser(It.IsAny<int>())).Returns("Test Company");
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(new AppUserDTO
            {
                CompID = 2
            });
            _mockTextSearcher.Setup(x => x.Search(It.IsAny<SearchRequest>())).Returns(TextSearcherTest.ResultTestData());
            _mockLogger.Setup(x => x.LogUsage());
            _mockLogger.Setup(x => x.LogResponse(It.IsAny<SolrResult>()));

            //Act
            var actual = _target.Execute(request);

            //Assert
            Assert.AreEqual(100, actual.Count);
            Assert.AreEqual(3, actual.Documents.Count);
            Assert.AreEqual(4, actual.NavigationGroups.Count);
            Assert.AreEqual(1, actual.PowerFilters.Count);
        }

        /// <summary>
        /// Scenario: Test method "Execute" for scenario search.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void ExecuteForScenarioSearchTest()
        {
            //Arrange
            var request = new SearchRequest
            {
                SearchText = "pg gw",
                UserId = 11109,
                StartOffset = 0,
                SearchType = SearchType.Basic
            };
            _mockAppUserRepository.Setup(x => x.GetCompanyNameByUser(It.IsAny<int>())).Returns("Test Company");
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(new AppUserDTO
            {
                CompID = 2
            });
            _mockTextSearcher.Setup(x => x.Search(It.IsAny<SearchRequest>())).Returns(ResultTestDataForScenarioSearch);
            _mockScenarioSearchAnalyzer.Setup(x => x.Analyze(It.IsAny<ICollection<QueryTerm>>(), It.IsAny<ICollection<TopScenario>>())).Returns(new Model.BusinessModel.Search.ScenarioSearch { SpecialFeature = "LAW_HISTORY", DocumentId = "13745137", ScenarioFeedbackText = "\"pg\" gw" });
            _mockScenarioSearchAnalyzer.SetupGet(x => x.TopResults).Returns(new List<BusinessLayer.Search.Data.TopResult> { new BusinessLayer.Search.Data.TopResult("SearchNumber:BWBR0001840") { Id = "DocRef/23471" } });
            _mockLogger.Setup(x => x.LogResponse(It.IsAny<SolrResult>()));
            const string expectedSpecialFeatureLinkName = "LAW_HISTORY";

            //Act
            var actual = _target.Execute(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.ScenarioSearch);
            Assert.AreEqual("13745137", actual.ScenarioSearch.DocumentId);
            Assert.AreEqual(expectedSpecialFeatureLinkName, actual.ScenarioSearch.SpecialFeature);
        }

        /// <summary>
        /// Scenario: Test method "Execute" for scenario search prevent document links.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void ExecuteForScenarioSearchPreventDocumentLinksTest()
        {
            //Arrange
            var request = new SearchRequest
            {
                SearchText = "pg gw",
                UserId = 11109,
                SearchOption = new SearchOption { PreventDocumentLinks = true },
                SearchType = SearchType.Basic
            };
            _mockAppUserRepository.Setup(x => x.GetCompanyNameByUser(It.IsAny<int>())).Returns("Test Company");
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(new AppUserDTO
            {
                CompID = 2
            });
            _mockTextSearcher.Setup(x => x.Search(It.IsAny<SearchRequest>())).Returns(ResultTestDataForScenarioSearch);
            _mockScenarioSearchAnalyzer.Setup(x => x.Analyze(It.IsAny<ICollection<QueryTerm>>(), It.IsAny<ICollection<TopScenario>>())).Returns(new Model.BusinessModel.Search.ScenarioSearch { SpecialFeature = "LAW_HISTORY", DocumentId = "13745137", ScenarioFeedbackText = "\"pg\" gw" });
            _mockLogger.Setup(x => x.LogResponse(It.IsAny<SolrResult>()));

            //Act
            var actual = _target.Execute(request);

            //Assert
            Assert.IsNotNull(actual);
            _mockScenarioSearchAnalyzer.Verify(x => x.Analyze(It.IsAny<ICollection<QueryTerm>>(), It.IsAny<ICollection<TopScenario>>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test method "Execute" for scenario search when paging.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void ExecuteForScenarioSearchPagingTest()
        {
            //Arrange
            var request = new SearchRequest
            {
                SearchText = "pg gw",
                UserId = 11109,
                SearchOption = new SearchOption { PreventDocumentLinks = true },
                StartOffset = 20,
                SearchType = SearchType.Basic
            };
            _mockAppUserRepository.Setup(x => x.GetCompanyNameByUser(It.IsAny<int>())).Returns("Test Company");
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(new AppUserDTO
            {
                CompID = 2
            });
            _mockTextSearcher.Setup(x => x.Search(It.IsAny<SearchRequest>())).Returns(ResultTestDataForScenarioSearch);
            _mockScenarioSearchAnalyzer.Setup(x => x.Analyze(It.IsAny<ICollection<QueryTerm>>(), It.IsAny<ICollection<TopScenario>>())).Returns(new Model.BusinessModel.Search.ScenarioSearch { SpecialFeature = "LAW_HISTORY", DocumentId = "13745137", ScenarioFeedbackText = "\"pg\" gw" });
            _mockLogger.Setup(x => x.LogResponse(It.IsAny<SolrResult>()));

            //Act
            var actual = _target.Execute(request);

            //Assert
            Assert.IsNotNull(actual);
            _mockScenarioSearchAnalyzer.Verify(x => x.Analyze(It.IsAny<ICollection<QueryTerm>>(), It.IsAny<ICollection<TopScenario>>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test method for "Execute" when auto filter has zero result.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void ExecuteWhenAutoFilterHasZeroResultTest()
        {
            //Arrange
            var request = new SearchRequest
            {
                SearchText = "recht",
                UserId = 11109,
                SearchOption = new SearchOption(),
                SearchType = SearchType.Basic
            };
            _mockAppUserRepository.Setup(x => x.GetCompanyNameByUser(It.IsAny<int>())).Returns("Test Company");
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(new AppUserDTO
            {
                CompID = 2
            });
            _mockTextSearcher.SetupSequence(x => x.Search(It.IsAny<SearchRequest>())).Returns(ZeroResultWithAutoFilterTestData()).Returns(TextSearcherTest.ResultTestData());
            _mockTextSearcher.SetupGet(x => x.AppliedCustomFilters).Returns(AppliedCustomFilters);
            _mockTextSearcher.SetupGet(x => x.AppliedCollectionFilters).Returns(AppliedCollectionFilters);
            _mockLogger.Setup(x => x.LogResponse(It.IsAny<SolrResult>()));

            //Act
            var actual = _target.Execute(request);

            //Assert
            Assert.AreEqual(100, actual.Count);
            Assert.AreEqual(3, actual.Documents.Count);
            Assert.AreEqual(4, actual.NavigationGroups.Count);
            Assert.AreEqual(1, actual.PowerFilters.Count);
            Assert.AreEqual(2, actual.AppliedCustomFilters.Count);
            Assert.AreEqual(2, actual.AppliedCollectionFilters.Count);
            Assert.AreEqual(1, actual.ExcludedFilters.Count);
        }

        /// <summary>
        /// Scenario: Test method for "Execute" when sources are supplied.
        /// Expectation: Result should be match with expected result. 
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void ExecuteWithSourcesTest()
        {
            //Arrange
            var request = new SearchRequest
            {
                UserId = 11109,
                SearchOption = new SearchOption(),
                SearchType = SearchType.DocumentBrowserWithBron
            };
            request.Sources.AddRange(new List<string> { "NJ", "VN" });
            _mockAppUserRepository.Setup(x => x.GetCompanyNameByUser(It.IsAny<int>())).Returns("Test Company");
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(new AppUserDTO
            {
                CompID = 2
            });
            _mockTextSearcher.Setup(x => x.Search(It.IsAny<SearchRequest>())).Returns(TextSearcherTest.ResultTestData());
            _mockSourceInformationProvider.Setup(x => x.GetSourceInformation()).Returns(SourceItems);

            //Act
            var actual = _target.Execute(request);

            //Assert
            Assert.AreEqual(100, actual.Count);
            Assert.AreEqual(3, actual.Documents.Count);
            Assert.AreEqual(4, actual.NavigationGroups.Count);
            Assert.AreEqual(1, actual.PowerFilters.Count);
            Assert.AreEqual(2, actual.SourceDetails.Count);
        }

        /// <summary>
        /// Scenario: Test method for "Execute" with null.
        /// Expectation: Result should be zero. 
        ///</summary>
        [TestMethod]
        public void ExecuteWithNullTest()
        {
            //Act
            var actual = _target.Execute(null);

            //Assert
            Assert.AreEqual(0, actual.Count);
        }

        /// <summary>
        /// Scenario: Test "Execute" method for pass request id for logging.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void ExecuteWithRequestIdTest()
        {
            //Arrange
            var request = new SearchRequest
            {
                SearchText = "recht",
                UserId = 11038,
                SearchOption = new SearchOption(),
                SearchRequestId = "d21d4e50-82bc-4a70-8222-c304aa25a984",
                SearchType = SearchType.Basic,
                AdvanceSearch = new AdvanceSearch
                {
                    TitleSearchText = "test"
                }
            };
            _mockAppUserRepository.Setup(x => x.GetCompanyNameByUser(It.IsAny<int>())).Returns("Test Company");
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(new AppUserDTO
            {
                CompID = 1
            });
            _mockTextSearcher.Setup(x => x.Search(It.IsAny<SearchRequest>())).Returns(TextSearcherTest.ResultTestData());
            _mockLogger.Setup(x => x.LogResponse(It.IsAny<SolrResult>()));

            //Act
            var actual = _target.Execute(request);

            //Assert
            Assert.AreEqual(100, actual.Count);
            Assert.AreEqual(3, actual.Documents.Count);
            Assert.AreEqual(4, actual.NavigationGroups.Count);
            Assert.AreEqual(1, actual.PowerFilters.Count);
            Assert.AreEqual("d21d4e50-82bc-4a70-8222-c304aa25a984", actual.SearchRequestId);
        }

        /// <summary>
        /// Scenario: Test method for "Execute" when search type is library catalog.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void ExecuteWhenSearchTypeLibraryCatalogTest()
        {
            //Arrange
            var request = new SearchRequest
            {
                SearchText = "recht",
                UserId = 11109,
                SearchOption = new SearchOption(),
                SearchType = SearchType.LibraryCatalogs,
                ShowTransactionInformation = true
            };
            _mockAppUserRepository.Setup(x => x.GetCompanyNameByUser(It.IsAny<int>())).Returns("Test Company");
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(new AppUserDTO
            {
                CompID = 2
            });
            _mockTextSearcher.Setup(x => x.Search(It.IsAny<SearchRequest>())).Returns(TextSearcherTest.LibraryCatalogResultTestData());

            //Act
            var actual = _target.Execute(request);

            //Assert
            Assert.AreEqual(100, actual.Count);
            Assert.AreEqual(3, actual.Documents.Count);
            Assert.AreEqual("Diversen", actual.Documents.ElementAt(0).Publisher);
            Assert.AreEqual(ResultDocumentType.Catalog, actual.Documents.ElementAt(0).ResultDocumentType);
            Assert.AreEqual("1424878", actual.Documents.ElementAt(0).Id);
            Assert.AreEqual("Practical projects in legal KM; A year of living knowledgeably", actual.Documents.ElementAt(0).Title);
            _mockTextSearcher.Verify(x => x.Search(It.IsAny<SearchRequest>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method for "Execute" when search type is library catalog with auto-click.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void ExecuteLibraryCatalogSearchWithAutoClickTest()
        {
            //Arrange
            var request = new SearchRequest
            {
                SearchText = "recht",
                UserId = 11109,
                SearchOption = new SearchOption(),
                SearchType = SearchType.LibraryCatalogs,
                ShowTransactionInformation = true
            };
            _mockAppUserRepository.Setup(x => x.GetCompanyNameByUser(It.IsAny<int>())).Returns("Test Company");
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(new AppUserDTO
            {
                CompID = 2
            });
            _mockTextSearcher.SetupSequence(x => x.Search(It.IsAny<SearchRequest>())).Returns(LibraryCatalogResultTestData).Returns(FirstAutoClickLibraryCatalogResultTestData);

            //Act
            var actual = _target.Execute(request);

            //Assert
            Assert.AreEqual(132, actual.Count);
            Assert.IsNotNull(actual.NavigationGroups);
            Assert.AreEqual(5, actual.NavigationGroups.Count);
            Assert.AreEqual(10, actual.NavigationGroups.ElementAt(0).NavigationItems.Count);
            Assert.AreEqual(11, actual.NavigationGroups.ElementAt(1).NavigationItems.Count);
            Assert.AreEqual(6, actual.NavigationGroups.ElementAt(2).NavigationItems.Count);
            Assert.AreEqual(5, actual.NavigationGroups.ElementAt(3).NavigationItems.Count);
            Assert.AreEqual(4, actual.NavigationGroups.ElementAt(4).NavigationItems.Count);
            Assert.IsTrue(!actual.NavigationGroups.Any(x => x.NavigationItems.Count == actual.Count));
            _mockTextSearcher.Verify(x => x.Search(It.IsAny<SearchRequest>()), Times.Exactly(2));
        }

        /// <summary>
        /// Scenario: Test method for "Execute" when internal content search performed without auto-click.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void ExecuteForInternalContentSearchWithoutAutoClickTest()
        {
            //Arrange
            var request = new SearchRequest
            {
                UserId = 114907,
                SearchOption = new SearchOption(),
                SearchLogging = new SearchLogging
                {
                    SearchAction = SearchAction.Search
                },
                SearchType = SearchType.InternalContents
            };
            _mockAppUserRepository.Setup(x => x.GetCompanyNameByUser(It.IsAny<int>())).Returns("Test Company");
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(new AppUserDTO { CompID = 729 });
            _mockTextSearcher.Setup(x => x.Search(It.IsAny<SearchRequest>())).Returns(InternalContentResultNoAutoClickTestData);

            //Act
            var actual = _target.Execute(request);

            //Assert
            Assert.AreEqual(17, actual.Count);
            Assert.IsNotNull(actual.NavigationGroups);
            Assert.AreEqual(3, actual.NavigationGroups.Count);
            Assert.AreEqual(1, actual.NavigationGroups.ElementAt(0).NavigationItems.Count);
            Assert.AreEqual(1, actual.NavigationGroups.ElementAt(1).NavigationItems.Count);
            Assert.AreEqual(11, actual.NavigationGroups.ElementAt(2).NavigationItems.Count);
            Assert.IsTrue(!actual.NavigationGroups.Any(x => x.NavigationItems.Count == actual.Count));
            _mockTextSearcher.Verify(x => x.Search(It.IsAny<SearchRequest>()), Times.Exactly(1));
        }

        /// <summary>
        /// Scenario: Test method for "Execute" when internal content search performed with auto-click.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void ExecuteForInternalContentSearchWithAutoClickTest()
        {
            //Arrange
            var request = new SearchRequest
            {                
                UserId = 114907,
                SearchOption = new SearchOption(),
                SearchLogging = new SearchLogging
                {
                    SearchAction = SearchAction.Search
                },
                SearchType = SearchType.InternalContents
            };
            _mockAppUserRepository.Setup(x => x.GetCompanyNameByUser(It.IsAny<int>())).Returns("Test Company");
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(new AppUserDTO { CompID = 729 });
            _mockTextSearcher.SetupSequence(x => x.Search(It.IsAny<SearchRequest>())).Returns(InternalContentResultAutoClickTestData).Returns(FirstAutoClickResultOfInternalContentResultTestData);
            
            //Act
            var actual = _target.Execute(request);

            //Assert
            Assert.AreEqual(17, actual.Count);
            Assert.IsNotNull(actual.NavigationGroups);
            Assert.AreEqual(5, actual.NavigationGroups.Count);
            Assert.AreEqual(1, actual.NavigationGroups.ElementAt(0).NavigationItems.Count);
            Assert.AreEqual(1, actual.NavigationGroups.ElementAt(1).NavigationItems.Count);
            Assert.AreEqual(4, actual.NavigationGroups.ElementAt(2).NavigationItems.Count);
            Assert.AreEqual(11, actual.NavigationGroups.ElementAt(3).NavigationItems.Count);
            Assert.AreEqual(6, actual.NavigationGroups.ElementAt(4).NavigationItems.Count);
            Assert.IsTrue(!actual.NavigationGroups.Any(x => x.NavigationItems.Count == actual.Count));
            _mockTextSearcher.Verify(x => x.Search(It.IsAny<SearchRequest>()), Times.Exactly(2));
        }

        /// <summary>
        /// Scenario: Test method for "Execute" query assistant search.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void ExecuteForQueryAssistantSearchTest()
        {
            //Arrange
            var request = new SearchRequest
            {
                SearchText = "(\"McDonalds\" OR \"fastfood restaurant\")",
                UserId = 11109,
                SearchOption = new SearchOption(),
                SearchType = SearchType.QueryAssistantSearch,
                ShowTransactionInformation = true,
                SearchRequestId = Guid.NewGuid().ToString()
            };
            request.LawAreas.Add("Burgerlijk recht");
            _mockAppUserRepository.Setup(x => x.GetCompanyNameByUser(It.IsAny<int>())).Returns("Test Company");
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(new AppUserDTO
            {
                CompID = 2
            });
            _mockTextSearcher.Setup(x => x.Search(It.IsAny<SearchRequest>())).Returns(TextSearcherTest.ResultTestData());
            _mockTextSearcher.SetupGet(x => x.AppliedCustomFilters).Returns(new List<CustomFilterDetail>());
            _mockTextSearcher.SetupGet(x => x.AppliedCollectionFilters).Returns(new List<CollectionFilterDetail>());
            _mockLogger.Setup(x => x.LogResponse(It.IsAny<SolrResult>()));

            //Act
            var actual = _target.Execute(request);

            //Assert
            Assert.AreEqual(100, actual.Count);
            Assert.AreEqual(3, actual.Documents.Count);
            Assert.AreEqual(4, actual.NavigationGroups.Count);
            Assert.AreEqual(1, actual.PowerFilters.Count);
            Assert.AreEqual(0, actual.AppliedCustomFilters.Count);
            Assert.AreEqual(0, actual.AppliedCollectionFilters.Count);
        }

        #endregion

        #region Test Data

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
                NumberFound = 10,
                Header = new ResponseHeader
                {
                    QueryTime = 100
                },
                Documents = GetDocuments(),
                JsonFacet = new JsonFacetResult
                {
                    Facets = new Dictionary<string, JsonFacet>
                    {
                        {
                            "Jurisdiction_HF@0",
                            new JsonFacet
                            {
                                Buckets = new List<JsonFacetBucket>
                                {
                                    new JsonFacetBucket {Value = "2|010_Nederland|010_Rechtspraak|250_Uitspraak", Count = 6},
                                    new JsonFacetBucket {Value = "2|010_Nederland|010_Rechtspraak|250_Verstek", Count = 4}
                                }
                            }
                        },
                        {
                            "Source_HF",
                            new JsonFacet
                            {
                                Buckets = new List<JsonFacetBucket>
                                {
                                    new JsonFacetBucket {Value = "1|500_Naslagwerken|250_AM Magazine (PDF)", Count = 5},
                                    new JsonFacetBucket {Value = "1|500_Naslagwerken|250_Aansprakelijkheid", Count = 5}
                                }
                            }
                        }
                    }
                },
                ExtendedResult = new ExtendedResult()
            };
            result.ExtendedResult.AutoFilters.AddRange(new List<SolrClient.Results.AutoFilter> { new SolrClient.Results.AutoFilter { Id = "Source/1", Value = "NJ", Filter = "Source:NJ" }, new SolrClient.Results.AutoFilter { Id = "Source/50", Value = "AB", Filter = "Source:AB" } });
            return result;
        }

        /// <summary>
        /// Test data for zero result with automatic filter.
        /// </summary>
        /// <returns>Returns Solr result</returns>
        private static SolrResult ZeroResultWithAutoFilterTestData()
        {
            var result = new SolrResult
            {
                NumberFound = 0,
                Header = new ResponseHeader
                {
                    QueryTime = 100
                },
                ExtendedResult = new ExtendedResult()
            };
            result.ExtendedResult.AutoFilters.AddRange(new List<SolrClient.Results.AutoFilter> { new SolrClient.Results.AutoFilter { Id = "Source/1", Value = "DD", Filter = "Source:DD" } });
            return result;
        }

        /// <summary>
        /// Auto click result test data.
        /// </summary>
        /// <returns>
        /// Returns Solr result
        /// </returns>
        public static SolrResult AutoClickResultTestData()
        {
            var result = new SolrResult
            {
                NumberFound = 10,
                Header = new ResponseHeader
                {
                    QueryTime = 100
                },
                Documents = GetDocuments(),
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
                                    new JsonFacetBucket {Value = "1|010_Nederland|010_Rechtspraak", Count = 10}
                                }
                            }
                        },
                        {
                            "Source_HF",
                            new JsonFacet
                            {
                                Buckets = new List<JsonFacetBucket>
                                {
                                    new JsonFacetBucket {Value = "0|500_Naslagwerken", Count = 10}
                                }
                            }
                        }
                    }
                },
                ExtendedResult = new ExtendedResult()
            };
            result.ExtendedResult.AutoFilters.AddRange(new List<SolrClient.Results.AutoFilter> { new SolrClient.Results.AutoFilter { Id = "Source/1", Value = "NJ", Filter = "Source:NJ" }, new SolrClient.Results.AutoFilter { Id = "Source/50", Value = "AB", Filter = "Source:AB" } });
            return result;
        }

        /// <summary>
        /// Gets the documents.
        /// </summary>
        /// <returns>Returns documents</returns>
        private static List<SolrDocument> GetDocuments()
        {
            return new List<SolrDocument>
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
                                    new DocumentField(SearchIndex.LawId, "BWBR0001840"),
                                    new DocumentField(SearchIndex.Annotated, false, typeof (bool?)),
                                    new DocumentField(SearchIndex.TitleText, "Grondwet"),
                                    new DocumentField(SearchIndex.Authors, new[] {"Onbekend"}),
                                    new DocumentField(SearchIndex.ParlDossierNumber, new[] {"Onbekend"}),
                                    new DocumentField(SearchIndex.Score, 15.255177, typeof (float?))
                                }
                        }
                };
        }

        /// <summary>
        /// Gets the applied custom filters.
        /// </summary>
        /// <value>
        /// The applied custom filters.
        /// </value>
        private static ICollection<CustomFilterDetail> AppliedCustomFilters
        {
            get
            {
                return new List<CustomFilterDetail>
                {
                    new CustomFilterDetail {Id = 1, Name = "CustomFilter1"},
                    new CustomFilterDetail {Id = 2, Name = "CustomFilter2"}
                };
            }
        }

        /// <summary>
        /// Results the test data for scenario search.
        /// </summary>
        /// <returns>
        /// Returns Solr result
        /// </returns>
        public static SolrResult ResultTestDataForScenarioSearch()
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
                                            new DocumentField(SearchIndex.Id, "13745137"),
                                            new DocumentField(SearchIndex.Url, "http://wetten.overheid.nl/BWBR0001840"),
                                            new DocumentField(SearchIndex.DateAdd, DateTime.SpecifyKind(new DateTime(2016, 03, 10, 00, 00, 00, DateTimeKind.Unspecified), DateTimeKind.Utc), typeof(DateTime?)),
                                            new DocumentField(SearchIndex.DocumentVisibility, new[] {DocumentVisibility.Default}),
                                            new DocumentField(SearchIndex.JurisdictionHf, new[] {"0|010_Nederland", "1|010_Nederland|020_Wet- en regelgeving"}),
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
                                            new DocumentField(SearchIndex.CaseNumber, "23-001973-10"),
                                            new DocumentField(SearchIndex.Annotated, true, typeof (bool?)),
                                            new DocumentField(SearchIndex.TitleText, "21-03-2012, Gerechtshof Amsterdam, zaaknr. 23-001973-10, LJN BV9945 (annotatie) - Voorwetenschap, Toetsingskader “gebruik maken van”, Verwijzing naar HvJ EU 23 december 2009, «JOR» 2010/70, m.nt. Nelemans (Spector Photo Group), Strafoplegging, Hoger beroep van Rb. Amsterdam 31 maart 2010, «JOR» 2010/232, m.nt. Italianer (Bron: JOR 2012/183)"),
                                            new DocumentField(SearchIndex.Authors, new[] {"Italianer, J."}),
                                            new DocumentField(SearchIndex.ParlDossierNumber, new[] {"Onbekend"}),
                                            new DocumentField(SearchIndex.Score, 5.3389626, typeof (float?))
                                        }
                                }
                        },
                ExtendedResult = new ExtendedResult()
            };
            result.ExtendedResult.QueryTerms.AddRange(new List<QueryTerm> { new QueryTerm() });
            result.ExtendedResult.QueryTerms.First().Id = "concept";
            result.ExtendedResult.QueryTerms.First().Concepts.AddRange(new List<Concept>
            {
                new Concept {Id = "ScenarioSearch/0", Term = "Parlementaire geschiedenis"}
            });
            return result;
        }

        /// <summary>
        /// Gets the source items.
        /// </summary>
        /// <value>
        /// The source items.
        /// </value>
        private static List<SourceItem> SourceItems => new List<SourceItem> {
            new SourceItem
            {
                Id = 1,
                Title = "Ned. Jurisprudentie (NJ)",
                DisplayCode = "NJ",
                IssueNumber = "NJ/2018/000004",
                FormattedIssueNumber = "2018/02",
                PublicationDate = DateTime.Now
            },
            new SourceItem
            {
                Id = 8,
                Title = "Vakstudie Nieuws (VN)",
                DisplayCode = "VN",
                IssueNumber = "VN/2018/000005",
                FormattedIssueNumber = "2018/05",
                PublicationDate = DateTime.Now
            }
        };

        /// <summary>
        /// Parliamentary the dossier automatic click result test data.
        /// </summary>
        /// <returns>
        /// Returns Solr result
        /// </returns>
        public static SolrResult ParliamentaryDossierAutoClickResultTestData()
        {
            var result = new SolrResult
            {
                NumberFound = 24,
                Header = new ResponseHeader
                {
                    QueryTime = 100
                },
                Documents = GetDocuments(),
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
                                    new JsonFacetBucket {Value = "1|010_Nederland|030_Officiële publicaties", Count = 24}
                                }
                            }
                        },
                        {
                            "Source_HF",
                            new JsonFacet
                            {
                                Buckets = new List<JsonFacetBucket>
                                {
                                    new JsonFacetBucket {Value = "0|450_Overheidspublicaties", Count = 24}
                                }
                            }
                        }
                    }
                }
            };
            return result;
        }

        /// <summary>
        /// Results of first auto-click performed on parliamentary dossier filter search.
        /// </summary>
        /// <returns>
        /// Returns Solr result
        /// </returns>
        public static SolrResult FirstAutoClickResultOfParliamentaryDossier()
        {
            var result = new SolrResult
            {
                NumberFound = 24,
                Header = new ResponseHeader
                {
                    QueryTime = 100
                },
                Documents = GetDocuments(),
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
                                    new JsonFacetBucket {Value = "2|010_Nederland|030_Officiële publicaties|100_Agenda's Eerste en Tweede Kamer", Count = 3},
                                    new JsonFacetBucket {Value = "2|010_Nederland|030_Officiële publicaties|100_Handelingen", Count = 2},
                                    new JsonFacetBucket {Value = "2|010_Nederland|030_Officiële publicaties|100_Kamerstukken", Count = 15},
                                    new JsonFacetBucket {Value = "2|010_Nederland|030_Officiële publicaties|100_Staatsblad", Count = 1},
                                    new JsonFacetBucket {Value = "2|010_Nederland|030_Officiële publicaties|100_Staatscourant", Count = 3}
                                }
                            }
                        },
                        {
                            "IssuingInstitution_HF",
                            new JsonFacet
                            {
                                Buckets = new List<JsonFacetBucket>
                                {
                                    new JsonFacetBucket{Value = "0|005_Rijksoverheid", Count = 24}
                                }
                            }
                        },
                        {
                            "Source_HF",
                            new JsonFacet
                            {
                                Buckets = new List<JsonFacetBucket>
                                {
                                    new JsonFacetBucket {Value = "1|450_Overheidspublicaties|250_Overheid.nl", Count = 24}
                                }
                            }
                        }
                    }
                }
            };
            return result;
        }

        /// <summary>
        /// Results of second auto-click performed on parliamentary dossier filter search.
        /// </summary>
        /// <returns>
        /// Returns Solr result
        /// </returns>
        public static SolrResult SecondAutoClickResultOfParliamentaryDossier()
        {
            var result = new SolrResult
            {
                NumberFound = 24,
                Header = new ResponseHeader
                {
                    QueryTime = 100
                },
                Documents = GetDocuments(),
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
                                    new JsonFacetBucket {Value = "2|010_Nederland|030_Officiële publicaties|100_Agenda's Eerste en Tweede Kamer", Count = 3},
                                    new JsonFacetBucket {Value = "2|010_Nederland|030_Officiële publicaties|100_Handelingen", Count = 2},
                                    new JsonFacetBucket {Value = "2|010_Nederland|030_Officiële publicaties|100_Kamerstukken", Count = 15},
                                    new JsonFacetBucket {Value = "2|010_Nederland|030_Officiële publicaties|100_Staatsblad", Count = 1},
                                    new JsonFacetBucket {Value = "2|010_Nederland|030_Officiële publicaties|100_Staatscourant", Count = 3}
                                }
                            }
                        },
                        {
                            "IssuingInstitution_HF",
                            new JsonFacet
                            {
                                Buckets = new List<JsonFacetBucket>
                                {
                                    new JsonFacetBucket{Value = "1|005_Rijksoverheid|000_Eerste Kamer", Count = 7},
                                    new JsonFacetBucket{Value = "1|005_Rijksoverheid|000_Justitie", Count = 4},
                                    new JsonFacetBucket{Value = "1|005_Rijksoverheid|000_Tweede Kamer", Count = 13}
                                }
                            }
                        },
                        {
                            "Categories_HF",
                            new JsonFacet
                            {
                                Buckets = new List<JsonFacetBucket>
                                {
                                    new JsonFacetBucket {Value = "0|250_Bestuur", Count = 2},
                                    new JsonFacetBucket {Value = "0|250_Internationaal", Count = 1},
                                    new JsonFacetBucket {Value = "0|250_Recht", Count = 10}
                                }
                            }
                        },
                        {
                            "Status",
                            new JsonFacet
                            {
                                Buckets = new List<JsonFacetBucket>
                                {
                                    new JsonFacetBucket {Value = "Bijlage", Count = 6},
                                    new JsonFacetBucket {Value = "Onopgemaakt", Count = 2},
                                    new JsonFacetBucket {Value = "Opgemaakt", Count = 16},

                                }
                            }
                        }
                    }
                }
            };
            return result;
        }

        /// <summary>
        /// Gets the applied custom filters.
        /// </summary>
        /// <value>
        /// The applied custom filters.
        /// </value>
        private static ICollection<CollectionFilterDetail> AppliedCollectionFilters
        {
            get
            {
                return new List<CollectionFilterDetail>
                {
                    new CollectionFilterDetail {Id = 1, Name = "CollectionFilter1"},
                    new CollectionFilterDetail {Id = 2, Name = "CollectionFilter2"}
                };
            }
        }

        /// <summary>
        /// Gets the internal content result test data which will not perform auto-click.
        /// </summary>
        /// <returns>
        /// Returns Solr result
        /// </returns>
        public static SolrResult InternalContentResultNoAutoClickTestData
        {
            get
            {
                var result = new SolrResult
                {
                    NumberFound = 17,
                    Header = new ResponseHeader
                    {
                        QueryTime = 100
                    },
                    Documents = GetDocuments(),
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
                                    new JsonFacetBucket {Value = "1|010_Nederland|010_Rechtspraak", Count = 6},
                                    new JsonFacetBucket {Value = "1|020_Internationaal|010_Rechtspraak", Count = 1}
                                }
                            }
                        },
                        {
                            "LawArea",
                            new JsonFacet
                            {
                                Buckets = new List<JsonFacetBucket>
                                {
                                    new JsonFacetBucket {Value = "Arbeids/Sociaal Recht", Count = 8},
                                    new JsonFacetBucket {Value = "Algemeen", Count = 5},
                                    new JsonFacetBucket {Value = "Bouwrecht", Count = 3},
                                    new JsonFacetBucket {Value = "Bank- en effectenrecht", Count = 2},
                                    new JsonFacetBucket {Value = "Buitenlands Recht/Religieus recht", Count = 2},
                                    new JsonFacetBucket {Value = "Burgerlijke rechtsvordering", Count = 2},
                                    new JsonFacetBucket {Value = "Belastingrecht", Count = 1},
                                    new JsonFacetBucket {Value = "Burgerlijk recht", Count = 1},
                                    new JsonFacetBucket {Value = "Gezondheidsrecht", Count = 1},
                                    new JsonFacetBucket {Value = "Internationaal Privaatrecht/IPR", Count = 1},
                                    new JsonFacetBucket {Value = "Mededinging", Count = 1}
                                }
                            }
                        }
                    }
                    }
                };
                return result;
            }
        }

        /// <summary>
        /// Gets the internal content result test data which will perform auto-click.
        /// </summary>
        /// <returns>
        /// Returns Solr result
        /// </returns>
        public static SolrResult InternalContentResultAutoClickTestData
        {
            get
            {
                var result = new SolrResult
                {
                    NumberFound = 17,
                    Header = new ResponseHeader
                    {
                        QueryTime = 100
                    },
                    Documents = GetDocuments(),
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
                                    new JsonFacetBucket {Value = "1|010_Nederland|010_Rechtspraak", Count = 6},
                                    new JsonFacetBucket {Value = "1|020_Internationaal|010_Rechtspraak", Count = 1}
                                }
                            }
                        },
                        {
                            "Source_HF",
                            new JsonFacet
                            {
                                Buckets = new List<JsonFacetBucket>
                                {
                                    new JsonFacetBucket {Value = "0|100_Intern", Count = 17}
                                }
                            }
                        },
                        {
                            "Source_HF@Internal",
                            new JsonFacet
                            {
                                Buckets = new List<JsonFacetBucket>
                                {
                                    new JsonFacetBucket {Value = "1|100_Intern|250_Bestanden", Count = 17}
                                }
                            }
                        },
                        {
                            "LawArea",
                            new JsonFacet
                            {
                                Buckets = new List<JsonFacetBucket>
                                {
                                    new JsonFacetBucket {Value = "Arbeids/Sociaal Recht", Count = 8},
                                    new JsonFacetBucket {Value = "Algemeen", Count = 5},
                                    new JsonFacetBucket {Value = "Bouwrecht", Count = 3},
                                    new JsonFacetBucket {Value = "Bank- en effectenrecht", Count = 2},
                                    new JsonFacetBucket {Value = "Buitenlands Recht/Religieus recht", Count = 2},
                                    new JsonFacetBucket {Value = "Burgerlijke rechtsvordering", Count = 2},
                                    new JsonFacetBucket {Value = "Belastingrecht", Count = 1},
                                    new JsonFacetBucket {Value = "Burgerlijk recht", Count = 1},
                                    new JsonFacetBucket {Value = "Gezondheidsrecht", Count = 1},
                                    new JsonFacetBucket {Value = "Internationaal Privaatrecht/IPR", Count = 1},
                                    new JsonFacetBucket {Value = "Mededinging", Count = 1}
                                }
                            }
                        }
                    }
                    }
                };
                return result;
            }
        }

        /// <summary>
        /// Gets the first automatic click result of internal content result test data.
        /// </summary>
        /// <returns>
        /// Returns Solr result
        /// </returns>
        public static SolrResult FirstAutoClickResultOfInternalContentResultTestData
        {
            get
            {
                var result = new SolrResult
                {
                    NumberFound = 17,
                    Header = new ResponseHeader
                    {
                        QueryTime = 100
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
                                    new JsonFacetBucket {Value = "1|010_Nederland|010_Rechtspraak", Count = 6},
                                    new JsonFacetBucket {Value = "1|020_Internationaal|010_Rechtspraak", Count = 1}
                                }
                            }
                        },
                        {
                            "Source_HF",
                            new JsonFacet
                            {
                                Buckets = new List<JsonFacetBucket>
                                {
                                    new JsonFacetBucket {Value = "2|100_Intern|250_Bestanden|250_MS", Count = 7},
                                    new JsonFacetBucket {Value = "2|100_Intern|250_Bestanden|250_Microsoft", Count = 4},
                                    new JsonFacetBucket {Value = "2|100_Intern|250_Bestanden|250_Microsoft C# Version", Count = 2},
                                    new JsonFacetBucket {Value = "2|100_Intern|250_Bestanden|250_Demo-KnowHowLight-2.0", Count = 1}
                                }
                            }
                        },
                        {
                            "Topic",
                            new JsonFacet
                            {
                                Buckets = new List<JsonFacetBucket>
                                {
                                    new JsonFacetBucket {Value = "EF Core 7.0", Count = 8},
                                    new JsonFacetBucket {Value = "Data Security", Count = 2},
                                    new JsonFacetBucket {Value = "Algemeen", Count = 1},
                                    new JsonFacetBucket {Value = "C# 10", Count = 1},
                                    new JsonFacetBucket {Value = "C# 11", Count = 1},
                                    new JsonFacetBucket {Value = "Research", Count = 1}
                                }
                            }
                        },
                        {
                            "LawArea",
                            new JsonFacet
                            {
                                Buckets = new List<JsonFacetBucket>
                                {
                                    new JsonFacetBucket {Value = "Arbeids/Sociaal Recht", Count = 8},
                                    new JsonFacetBucket {Value = "Algemeen", Count = 5},
                                    new JsonFacetBucket {Value = "Bouwrecht", Count = 3},
                                    new JsonFacetBucket {Value = "Bank- en effectenrecht", Count = 2},
                                    new JsonFacetBucket {Value = "Buitenlands Recht/Religieus recht", Count = 2},
                                    new JsonFacetBucket {Value = "Burgerlijke rechtsvordering", Count = 2},
                                    new JsonFacetBucket {Value = "Belastingrecht", Count = 1},
                                    new JsonFacetBucket {Value = "Burgerlijk recht", Count = 1},
                                    new JsonFacetBucket {Value = "Gezondheidsrecht", Count = 1},
                                    new JsonFacetBucket {Value = "Internationaal Privaatrecht/IPR", Count = 1},
                                    new JsonFacetBucket {Value = "Mededinging", Count = 1}
                                }
                            }
                        }
                    }
                    }
                };
                return result;
            }
        }

        /// <summary>
        /// Gets the library catalog result test data.
        /// </summary>
        /// <returns>
        /// Returns Solr result
        /// </returns>
        public static SolrResult LibraryCatalogResultTestData
        {
            get
            {
                var result = new SolrResult
                {
                    NumberFound = 132,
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
                },
                    JsonFacet = new JsonFacetResult
                    {
                        Facets = new Dictionary<string, JsonFacet>
                    {
                        {
                            "Source_HF",
                            new JsonFacet
                            {
                                Buckets = new List<JsonFacetBucket>
                                {
                                    new JsonFacetBucket {Value = "0|100_Intern", Count = 132},
                                    new JsonFacetBucket {Value = "0|550_Boeken", Count = 30},
                                    new JsonFacetBucket {Value = "0|750_Blogs", Count = 30},
                                    new JsonFacetBucket {Value = "0|600_Commentaar", Count = 9},
                                    new JsonFacetBucket {Value = "0|650_Modellen", Count = 7},
                                    new JsonFacetBucket {Value = "0|500_Naslagwerken", Count = 3},
                                    new JsonFacetBucket {Value = "0|200_Tijdschriften", Count = 2},
                                    new JsonFacetBucket {Value = "0|300_Nieuwsbrieven", Count = 2},
                                    new JsonFacetBucket {Value = "0|250_Bakelsinstituut", Count = 1},
                                    new JsonFacetBucket {Value = "0|250_Boom Basics", Count = 1},
                                    new JsonFacetBucket {Value = "0|800_Websites", Count = 1}
                                }
                            }
                        },
                        {
                            "Source_HF@Internal",
                            new JsonFacet
                            {
                                Buckets = new List<JsonFacetBucket>
                                {
                                    new JsonFacetBucket {Value = "1|100_Intern|250_LI Bibliotheekcatalogus", Count = 132}
                                }
                            }
                        },
                        {
                            "LawArea",
                            new JsonFacet
                            {
                                Buckets = new List<JsonFacetBucket>
                                {
                                    new JsonFacetBucket {Value = "Arbeids/Sociaal Recht", Count = 8},
                                    new JsonFacetBucket {Value = "Algemeen", Count = 5},
                                    new JsonFacetBucket {Value = "Bouwrecht", Count = 3},
                                    new JsonFacetBucket {Value = "Bank- en effectenrecht", Count = 2},
                                    new JsonFacetBucket {Value = "Buitenlands Recht/Religieus recht", Count = 2},
                                    new JsonFacetBucket {Value = "Burgerlijke rechtsvordering", Count = 2},
                                    new JsonFacetBucket {Value = "Belastingrecht", Count = 1},
                                    new JsonFacetBucket {Value = "Burgerlijk recht", Count = 1},
                                    new JsonFacetBucket {Value = "Gezondheidsrecht", Count = 1},
                                    new JsonFacetBucket {Value = "Internationaal Privaatrecht/IPR", Count = 1},
                                    new JsonFacetBucket {Value = "Mededinging", Count = 1}
                                }
                            }
                        },
                        {
                            "Publisher",
                            new JsonFacet
                            {
                                Buckets = new List<JsonFacetBucket>
                                {
                                    new JsonFacetBucket {Value = "BJu", Count = 29},
                                    new JsonFacetBucket {Value = "Ars Aequi", Count = 27},
                                    new JsonFacetBucket {Value = "Wolters Kluwer", Count = 33},
                                    new JsonFacetBucket {Value = "Berghauser Pont", Count = 6},
                                    new JsonFacetBucket {Value = "Diversen", Count = 10}
                                }
                            }
                        },
                        {
                            "PublicationYearGroup$2010-heden",
                            new JsonFacet
                            {
                                Count = 3
                            }
                        },
                        {
                            "PublicationYearGroup$2000-2009",
                            new JsonFacet
                            {
                                Count = 15
                            }
                        },
                        {
                            "PublicationYearGroup$1990-1999",
                            new JsonFacet
                            {
                                Count = 16
                            }
                        },
                        {
                            "PublicationYearGroup$<1980",
                            new JsonFacet
                            {
                                Count = 98
                            }
                        }
                    }
                    }
                };

                return result;
            }
        }

        /// <summary>
        /// Gets the first automatic click library catalog result test data.
        /// </summary>
        /// <returns>
        /// Returns Solr result
        /// </returns>
        public static SolrResult FirstAutoClickLibraryCatalogResultTestData
        {
            get
            {
                var result = new SolrResult
                {
                    NumberFound = 132,
                    JsonFacet = new JsonFacetResult
                    {
                        Facets = new Dictionary<string, JsonFacet>
                    {
                        {
                            "Source_HF",
                            new JsonFacet
                            {
                                Buckets = new List<JsonFacetBucket>
                                {
                                    new JsonFacetBucket {Value = "0|550_Boeken", Count = 30},
                                    new JsonFacetBucket {Value = "0|750_Blogs", Count = 30},
                                    new JsonFacetBucket {Value = "0|600_Commentaar", Count = 9},
                                    new JsonFacetBucket {Value = "0|650_Modellen", Count = 7},
                                    new JsonFacetBucket {Value = "0|500_Naslagwerken", Count = 3},
                                    new JsonFacetBucket {Value = "0|200_Tijdschriften", Count = 2},
                                    new JsonFacetBucket {Value = "0|300_Nieuwsbrieven", Count = 2},
                                    new JsonFacetBucket {Value = "0|250_Bakelsinstituut", Count = 1},
                                    new JsonFacetBucket {Value = "0|250_Boom Basics", Count = 1},
                                    new JsonFacetBucket {Value = "0|800_Websites", Count = 1}
                                }
                            }
                        },
                        {
                            "Topic",
                            new JsonFacet
                            {
                                Buckets = new List<JsonFacetBucket>
                                {
                                    new JsonFacetBucket {Value = "EF Core 7.0", Count = 8},
                                    new JsonFacetBucket {Value = "Data Security", Count = 2},
                                    new JsonFacetBucket {Value = "Algemeen", Count = 1},
                                    new JsonFacetBucket {Value = "C# 10", Count = 1},
                                    new JsonFacetBucket {Value = "C# 11", Count = 1},
                                    new JsonFacetBucket {Value = "Research", Count = 1}
                                }
                            }
                        },
                        {
                            "LawArea",
                            new JsonFacet
                            {
                                Buckets = new List<JsonFacetBucket>
                                {
                                    new JsonFacetBucket {Value = "Arbeids/Sociaal Recht", Count = 8},
                                    new JsonFacetBucket {Value = "Algemeen", Count = 5},
                                    new JsonFacetBucket {Value = "Bouwrecht", Count = 3},
                                    new JsonFacetBucket {Value = "Bank- en effectenrecht", Count = 2},
                                    new JsonFacetBucket {Value = "Buitenlands Recht/Religieus recht", Count = 2},
                                    new JsonFacetBucket {Value = "Burgerlijke rechtsvordering", Count = 2},
                                    new JsonFacetBucket {Value = "Belastingrecht", Count = 1},
                                    new JsonFacetBucket {Value = "Burgerlijk recht", Count = 1},
                                    new JsonFacetBucket {Value = "Gezondheidsrecht", Count = 1},
                                    new JsonFacetBucket {Value = "Internationaal Privaatrecht/IPR", Count = 1},
                                    new JsonFacetBucket {Value = "Mededinging", Count = 1}
                                }
                            }
                        },
                        {
                            "Publisher",
                            new JsonFacet
                            {
                                Buckets = new List<JsonFacetBucket>
                                {
                                    new JsonFacetBucket {Value = "BJu", Count = 29},
                                    new JsonFacetBucket {Value = "Ars Aequi", Count = 27},
                                    new JsonFacetBucket {Value = "Wolters Kluwer", Count = 33},
                                    new JsonFacetBucket {Value = "Berghauser Pont", Count = 6},
                                    new JsonFacetBucket {Value = "Diversen", Count = 10}
                                }
                            }
                        },
                        {
                            "PublicationYearGroup$2010-heden",
                            new JsonFacet
                            {
                                Count = 3
                            }
                        },
                        {
                            "PublicationYearGroup$2000-2009",
                            new JsonFacet
                            {
                                Count = 15
                            }
                        },
                        {
                            "PublicationYearGroup$1990-1999",
                            new JsonFacet
                            {
                                Count = 16
                            }
                        },
                        {
                            "PublicationYearGroup$<1980",
                            new JsonFacet
                            {
                                Count = 98
                            }
                        }
                    }
                    }
                };

                return result;
            }
        }

        #endregion
    }
}
