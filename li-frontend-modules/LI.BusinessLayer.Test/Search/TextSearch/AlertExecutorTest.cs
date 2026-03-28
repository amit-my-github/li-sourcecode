using LI.BusinessLayer.Awareness;
using LI.BusinessLayer.PersonalHomepage;
using LI.BusinessLayer.Search;
using LI.BusinessLayer.Search.CustomFilter;
using LI.BusinessLayer.Search.Data;
using LI.BusinessLayer.Search.Dossier;
using LI.BusinessLayer.Search.Navigation;
using LI.BusinessLayer.Search.Source;
using LI.BusinessLayer.Search.SpecialFeature;
using LI.BusinessLayer.Search.TextSearch;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Core.Search.Navigation;
using LI.Core.Solr.Data;
using LI.Core.Solr.Field;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Awareness;
using LI.Data.Repository.Company;
using LI.Data.Repository.Dossier;
using LI.Data.Repository.Publisher;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.Awareness;
using LI.Model.BusinessModel.Search;
using LI.Model.BusinessModel.Search.Navigation;
using LI.Model.BusinessModel.Search.SourceSearch;
using LI.SolrClient.Core.DataType;
using LI.SolrClient.Query;
using LI.SolrClient.Results;
using LI.SolrClient.Search.Facet;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using NavigationGroup = LI.Model.BusinessModel.Search.Navigation.NavigationGroup;
using SearchRequest = LI.Model.BusinessModel.SearchV2.SearchRequest;

namespace LI.BusinessLayer.Test.Search.TextSearch
{
    /// <summary>
    /// Alert executor test class
    /// </summary>
    /// <seealso cref="TestBase" />
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
    [TestClass]
    public class AlertExecutorTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private ISearchExecutor _target;

        /// <summary>
        /// The alert executor unit of work
        /// </summary>
        private IAlertExecutorUnitOfWork _alertExecutorUnitOfWork;

        /// <summary>
        /// The mock text searcher
        /// </summary>
        private Mock<ITextSearcher> _mockTextSearcher;

        /// <summary>
        /// The mock custom filter request processor
        /// </summary>
        private Mock<ICustomFilterRequestProcessor> _mockCustomFilterRequestProcessor;

        /// <summary>
        /// The mock application user repository
        /// </summary>
        private Mock<IAppUserRepository> _mockAppUserRepository;

        /// <summary>
        /// The mock awareness widget manager
        /// </summary>
        private Mock<IAwarenessWidgetManager> _mockAwarenessWidgetManager;

        /// <summary>
        /// The mock alert repository
        /// </summary>
        private Mock<IAlertRepository> _mockAlertRepository;

        /// <summary>
        /// The mock shared alert repository
        /// </summary>
        private Mock<ISharedAlertRepository> _mockSharedAlertRepository;

        /// <summary>
        /// The mock user preferences repository
        /// </summary>
        private Mock<IUserPreferencesRepository> _mockUserPreferencesRepository;

        /// <summary>
        /// The mock application user role repository
        /// </summary>
        private Mock<IAppUserRoleRepository> _mockAppUserRoleRepository;

        /// <summary>
        /// The mock awareness sent repository
        /// </summary>
        private Mock<IAwarenessSentRepository> _mockAwarenessSentRepository;

        /// <summary>
        /// The mock awareness sent provider
        /// </summary>
        private Mock<IAwarenessSentProvider> _mockAwarenessSentProvider;

        /// <summary>
        /// The mock source information provider
        /// </summary>
        private Mock<ISourceInformationProvider> _mockSourceInformationProvider;

        /// <summary>
        /// The mock publication titles repository
        /// </summary>
        private Mock<IPublicationTitlesRepository> _mockPublicationTitlesRepository;

        /// <summary>
        /// The mock dossier repository
        /// </summary>
        private Mock<IDossierRepository> _mockDossierRepository;

        /// <summary>
        /// The mock alert executor helper
        /// </summary>
        private Mock<IAlertExecutorHelper> _mockAlertExecutorHelper;

        /// <summary>
        /// The mock special feature provider
        /// </summary>
        private Mock<ISpecialFeatureProvider> _mockSpecialFeatureProvider;

        /// <summary>
        /// The mock special feature search helper
        /// </summary>
        private Mock<ISpecialFeatureSearchHelper> _mockSpecialFeatureSearchHelper;

        /// <summary>
        /// The mock ecli primary document finder
        /// </summary>
        private Mock<IEcliPrimaryDocumentFinder> _mockEcliPrimaryDocumentFinder;

        /// <summary>
        /// The mock book license repository
        /// </summary>
        private Mock<IBookLicenseRepository> _mockBookLicenseRepository;

        /// <summary>
        /// The mock company access repository
        /// </summary>
        private Mock<ICompanyAccessRepository> _mockCompanyAccessRepository;

        /// <summary>
        /// The mock user level access repository
        /// </summary>
        private Mock<IUserLevelAccessRepository> _mockUserLevelAccessRepository;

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
            _mockCustomFilterRequestProcessor = new Mock<ICustomFilterRequestProcessor>();
            _mockAppUserRepository = new Mock<IAppUserRepository>();
            _mockAwarenessWidgetManager = new Mock<IAwarenessWidgetManager>();
            _mockAlertRepository = new Mock<IAlertRepository>();
            _mockSharedAlertRepository = new Mock<ISharedAlertRepository>();
            _mockUserPreferencesRepository = new Mock<IUserPreferencesRepository>();
            _mockAppUserRoleRepository = new Mock<IAppUserRoleRepository>();
            _mockAwarenessSentRepository = new Mock<IAwarenessSentRepository>();
            _mockAwarenessSentProvider = new Mock<IAwarenessSentProvider>();
            _mockDossierRepository = new Mock<IDossierRepository>();
            _mockPublicationTitlesRepository = new Mock<IPublicationTitlesRepository>();
            _mockBookLicenseRepository = new Mock<IBookLicenseRepository>();
            _mockCompanyAccessRepository = new Mock<ICompanyAccessRepository>();
            _mockUserLevelAccessRepository = new Mock<IUserLevelAccessRepository>();
            _alertExecutorUnitOfWork = new AlertExecutorUnitOfWork(_mockAlertRepository.Object, _mockAppUserRepository.Object, _mockSharedAlertRepository.Object, _mockUserPreferencesRepository.Object, _mockAppUserRoleRepository.Object, _mockAwarenessSentRepository.Object, _mockPublicationTitlesRepository.Object, _mockDossierRepository.Object, _mockBookLicenseRepository.Object, _mockCompanyAccessRepository.Object, _mockUserLevelAccessRepository.Object);
            _mockSourceInformationProvider = new Mock<ISourceInformationProvider>();
            _mockAlertExecutorHelper = new Mock<IAlertExecutorHelper>();
            _mockSpecialFeatureProvider = new Mock<ISpecialFeatureProvider>();
            _mockSpecialFeatureSearchHelper = new Mock<ISpecialFeatureSearchHelper>();
            _mockEcliPrimaryDocumentFinder = new Mock<IEcliPrimaryDocumentFinder>();
            _target = new AlertExecutor(subSiteCode, _mockTextSearcher.Object, new SolrDocumentParser(subSiteCode, _mockSpecialFeatureProvider.Object, _mockEcliPrimaryDocumentFinder.Object)
            {
                UiCultureCode = CultureCode.DutchNetherlands
            }, _mockCustomFilterRequestProcessor.Object, new NavigationParser(subSiteCode, _mockAppUserRepository.Object)
            {
                UiCultureCode = CultureCode.DutchNetherlands
            }, _alertExecutorUnitOfWork, _mockAwarenessWidgetManager.Object, _mockAwarenessSentProvider.Object, _mockSourceInformationProvider.Object, _mockAlertExecutorHelper.Object, _mockSpecialFeatureSearchHelper.Object)
            {
                UiCultureCode = CultureCode.DutchNetherlands
            };
            _mockTextSearcher.SetupGet(x => x.Filters).Returns(new List<ISolrQuery>());
            _mockTextSearcher.SetupGet(x => x.Fields).Returns(new List<string>());
            _mockTextSearcher.SetupGet(x => x.ExtraParams).Returns(new List<KeyValuePair<string, string>>());
            _mockTextSearcher.SetupGet(x => x.FacetQueries).Returns(new List<SolrFacetQuery>());
            _mockSourceInformationProvider.SetupGet(x => x.Sources).Returns(new List<string>());
            _mockTextSearcher.SetupGet(x => x.DossierDocuments).Returns(new List<DossierDocument>());
            _mockTextSearcher.SetupGet(x => x.DocumentHavingAttachedNotes).Returns(new List<DossierDocument>());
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
        /// Scenario: Test "Execute" method for Selector and basic search.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void ExecuteForSelectorAndBasicSearchTest()
        {
            //Arrange
            var request = new SearchRequest
            {
                UserId = 1,
                AlertSearch = new AlertSearch
                {
                    ExecutionMode = AwarenessExecutionMode.Selector,
                    AlertId = 1,
                    LastCheckDate = new DateTime(2017, 4, 20, 13, 34, 23)
                }
            };
            _mockAlertRepository.Setup(x => x.GetAlertDetailWithAccessData(It.IsAny<int>(), It.IsAny<int>())).Returns(GetBasicSearchAlertData());
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(new AppUserDTO
            {
                CompID = 2
            });
            _mockAppUserRepository.Setup(x => x.GetCompanyNameByUser(It.IsAny<int>())).Returns("Test Company");
            _mockAlertRepository.Setup(x => x.GetPreSelectionProfileForAlert(It.IsAny<List<int>>())).Returns(GetCustomFilterData());
            _mockTextSearcher.Setup(x => x.Search(It.IsAny<SearchRequest>())).Returns(SelectorSolrResponseData());

            //Act
            var actual = _target.Execute(request);

            //Assert
            Assert.AreEqual(2, actual.Count);
            Assert.AreEqual(2, actual.Documents.Count);
            Assert.AreEqual(0, actual.NavigationGroups.Count);
            Assert.AreEqual(0, actual.PowerFilters.Count);
            Assert.AreEqual("nj", request.SearchText);
            Assert.AreEqual(TextSearchSortOrder.RelevanceDesc, request.Sort);
            Assert.AreEqual(4, request.Filters.Count);
            Assert.AreEqual(1, request.ExcludedFilters.Count);
            Assert.AreEqual(SearchType.Basic, request.SearchType);
            Assert.AreEqual(true, request.SearchOption.PreventNavigation);
            Assert.AreEqual(true, request.SearchOption.PreventAlternativePublications);
            Assert.AreEqual(true, request.SearchOption.IncludeSearchTypeInUrl);
            Assert.AreEqual(true, request.SearchOption.PreventDocumentLinks);
            Assert.AreEqual(true, request.SearchOption.PreventGrouping);
            Assert.AreEqual(true, request.SearchOption.PreventCustomTitle);
            Assert.AreEqual(true, request.SearchOption.PreventScenarioSearch);
            _mockTextSearcher.Verify(x => x.SetShardParameter(), Times.Once);
        }

        /// <summary>
        /// Scenario: Test "Execute" method for all and advance search.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void ExecuteForAllAndAdvanceSearchTest()
        {
            //Arrange
            var request = new SearchRequest
            {
                UserId = 11109,
                AlertSearch = new AlertSearch
                {
                    ExecutionMode = AwarenessExecutionMode.All,
                    AlertId = 9445
                }
            };
            _mockAlertRepository.Setup(x => x.GetAlertDetailWithAccessData(It.IsAny<int>(), It.IsAny<int>())).Returns(GetAdvanceSearchAlertData());
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(new AppUserDTO
            {
                CompID = 2
            });
            _mockAppUserRepository.Setup(x => x.GetCompanyNameByUser(It.IsAny<int>())).Returns("Test Company");
            _mockAlertRepository.Setup(x => x.GetPreSelectionProfileForAlert(It.IsAny<List<int>>())).Returns(null as DataSet);
            _mockTextSearcher.Setup(x => x.Search(It.IsAny<SearchRequest>())).Returns(TextSearcherTest.ResultTestData());
            _mockCustomFilterRequestProcessor.Setup(x => x.Process(It.IsAny<string>(), It.IsAny<bool>()));
            _mockCustomFilterRequestProcessor.SetupProperty(x => x.FilterQuery, new SolrQuery("(((((Source:(\"Rechtspraak.nl\")))) AND ((_query_:\"{!lithes qf=$queryFields q.op=$queryOperator_ALERT1 v=$userQuery_ALERT1}\"))) OR AccessCode:(\"Internal_0_NW\"))"));
            _mockCustomFilterRequestProcessor.SetupGet(x => x.QueryParameters).Returns(new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("userQuery_ALERT1", "wet"), new KeyValuePair<string, string>("queryOperator_ALERT1", "AND") });
            _mockUserPreferencesRepository.Setup(x => x.GetShowSuggestionPreference(It.IsAny<int>())).Returns(true);

            //Act
            var actual = _target.Execute(request);

            //Assert
            Assert.AreEqual(100, actual.Count);
            Assert.AreEqual(3, actual.Documents.Count);
            Assert.AreEqual(4, actual.NavigationGroups.Count);
            Assert.AreEqual("test", request.SearchText);
            Assert.AreEqual(TextSearchSortOrder.RelevanceDesc, request.Sort);
            Assert.AreEqual(0, request.Filters.Count);
            Assert.AreEqual(0, request.ExcludedFilters.Count);
            Assert.AreEqual(SearchType.Comprehensive, request.SearchType);
            Assert.AreEqual("title", request.AdvanceSearch.TitleSearchText);
            Assert.AreEqual("recht", request.AdvanceSearch.NotSearchText);
            Assert.AreEqual("van", request.AdvanceSearch.AuthorSearchText);
            Assert.AreEqual("PublicationDate", request.AdvanceSearch.DateFilterField);
            Assert.AreEqual(new DateTime(2017, 04, 14), request.AdvanceSearch.DateFilterStartValue);
            Assert.AreEqual(new DateTime(2017, 04, 19), request.AdvanceSearch.DateFilterEndValue);
            Assert.AreEqual(true, request.AdvanceSearch.IsBooleanWildcardSearch);
            Assert.AreEqual(1, request.AdvanceSearch.AdvanceFilters.Count);
            Assert.AreEqual(QueryOperator.Or, request.AdvanceSearch.QueryOperator);
            Assert.AreEqual(true, request.SearchOption.PreventGrouping);
            Assert.AreEqual(true, request.SearchOption.PreventScenarioSearch);
            Assert.IsNotNull(actual.AlertDetail);
            Assert.AreEqual("NSP - NJ - Exclude + Filters", actual.AlertDetail.Name);
            Assert.AreEqual("Test remark", actual.AlertDetail.Note);
            Assert.AreEqual(SearchType.Comprehensive, actual.AlertDetail.SearchType);
            Assert.AreEqual("test", actual.AlertDetail.SearchText);
            Assert.AreEqual("van", actual.AlertDetail.AuthorText);
            Assert.AreEqual("recht", actual.AlertDetail.NotText);
            Assert.AreEqual("title", actual.AlertDetail.TitleText);
            _mockTextSearcher.Verify(x => x.SetShardParameter(), Times.Never);
        }

        /// <summary>
        /// Scenario: Test "Execute" method for all with source search.
        /// Expectation: Result should be match with expected result. 
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void ExecuteForAllAndSourceSearchTest()
        {
            //Arrange
            var request = new SearchRequest
            {
                UserId = 1,
                AlertSearch = new AlertSearch
                {
                    ExecutionMode = AwarenessExecutionMode.All,
                    AlertId = 1
                }
            };
            _mockAlertRepository.Setup(x => x.GetAlertDetailWithAccessData(It.IsAny<int>(), It.IsAny<int>())).Returns(GetSourceSearchAlertData());
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(new AppUserDTO
            {
                CompID = 2
            });
            _mockAppUserRepository.Setup(x => x.GetCompanyNameByUser(It.IsAny<int>())).Returns("Test Company");
            _mockTextSearcher.Setup(x => x.Search(It.IsAny<SearchRequest>())).Returns(SelectorSolrResponseData());
            _mockSourceInformationProvider.Setup(x => x.GetSourceInformation()).Returns(SourceItems);
            _mockPublicationTitlesRepository.Setup(x => x.GetPublicationDisplayCodes(It.IsAny<List<int>>())).Returns(new List<string> { "NJ", "VN", "Rechtspraak.nl", "Asser (ad) Algemeen deel*", "Fisc.VST - Algemeen deel" });

            //Act
            var actual = _target.Execute(request);

            //Assert
            Assert.AreEqual(2, actual.Count);
            Assert.AreEqual(2, actual.Documents.Count);
            Assert.AreEqual(0, actual.NavigationGroups.Count);
            Assert.AreEqual(0, actual.PowerFilters.Count);
            Assert.IsNull(request.SearchText);
            Assert.AreEqual(0, request.Filters.Count);
            Assert.AreEqual(0, request.ExcludedFilters.Count);
            Assert.AreEqual(SearchType.DocumentBrowserWithBron, request.SearchType);
            Assert.AreEqual(true, request.SearchOption.PreventGrouping);
            Assert.AreEqual(true, request.SearchOption.PreventScenarioSearch);
            Assert.IsNotNull(actual.AlertDetail);
            Assert.IsNotNull(actual.AlertDetail.SourceDetail);
            Assert.AreEqual(5, actual.AlertDetail.SourceDetail.Count);
            _mockTextSearcher.Verify(x => x.SetShardParameter(), Times.Never);
        }

        /// <summary>
        /// Scenario: Test "Execute" method for all with source search.
        /// Expectation: Result should be match with expected result. 
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void ExecuteForCurrentContentSearchTest()
        {
            //Arrange
            var request = new SearchRequest
            {
                UserId = 1,
                AlertSearch = new AlertSearch
                {
                    ExecutionMode = AwarenessExecutionMode.All,
                    AlertId = 1
                }
            };
            _mockAlertRepository.Setup(x => x.GetAlertDetailWithAccessData(It.IsAny<int>(), It.IsAny<int>())).Returns(GetCurrentContentAlertData());
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(new AppUserDTO
            {
                CompID = 2
            });
            _mockAppUserRepository.Setup(x => x.GetCompanyNameByUser(It.IsAny<int>())).Returns("Test Company");
            _mockTextSearcher.Setup(x => x.Search(It.IsAny<SearchRequest>())).Returns(SelectorSolrResponseData());
            _mockSourceInformationProvider.Setup(x => x.GetSourceInformation()).Returns(SourceItems);
            _mockPublicationTitlesRepository.Setup(x => x.GetPublicationTitlesForCurrentContent(It.IsAny<List<int>>())).Returns(new List<string> { "NJ", "VN" });

            //Act
            var actual = _target.Execute(request);

            //Assert
            Assert.AreEqual(2, actual.Count);
            Assert.AreEqual(2, actual.Documents.Count);
            Assert.AreEqual(0, actual.NavigationGroups.Count);
            Assert.AreEqual(0, actual.PowerFilters.Count);
            Assert.IsNull(request.SearchText);
            Assert.AreEqual(0, request.Filters.Count);
            Assert.AreEqual(0, request.ExcludedFilters.Count);
            Assert.AreEqual(SearchType.CurrentContent, request.SearchType);
            Assert.AreEqual(true, request.SearchOption.PreventGrouping);
            Assert.AreEqual(true, request.SearchOption.PreventScenarioSearch);
            Assert.IsNotNull(actual.AlertDetail);
            Assert.IsNotNull(actual.AlertDetail.SourceDetail);
            Assert.AreEqual(5, actual.AlertDetail.SourceDetail.Count);
        }

        /// <summary>
        /// Scenario: Test "Execute" method for new document search.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void ExecuteForNewDocumentSearchTest()
        {
            //Arrange
            var request = new SearchRequest
            {
                UserId = 11109,
                AlertSearch = new AlertSearch
                {
                    ExecutionMode = AwarenessExecutionMode.New,
                    AlertId = 9445
                }
            };
            _mockAlertRepository.Setup(x => x.GetAlertDetailWithAccessData(It.IsAny<int>(), It.IsAny<int>())).Returns(GetBasicSearchAlertData());
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(new AppUserDTO
            {
                CompID = 2
            });
            _mockAppUserRepository.Setup(x => x.GetCompanyNameByUser(It.IsAny<int>())).Returns("Test Company");
            _mockAlertRepository.Setup(x => x.GetPreSelectionProfileForAlert(It.IsAny<List<int>>())).Returns(null as DataSet);
            _mockTextSearcher.SetupSequence(x => x.Search(It.IsAny<SearchRequest>())).Returns(TextSearchExecutorTest.AutoClickResultTestData()).Returns(TextSearchExecutorTest.ResultTestData());
            _mockUserPreferencesRepository.Setup(x => x.GetShowSuggestionPreference(It.IsAny<int>())).Returns(false);

            //Act
            var actual = _target.Execute(request);

            //Assert
            Assert.AreEqual(10, actual.Count);
            Assert.AreEqual(3, actual.Documents.Count);
            Assert.AreEqual(2, actual.NavigationGroups.Count);
            Assert.AreEqual("nj", request.SearchText);
            Assert.AreEqual(TextSearchSortOrder.RelevanceDesc, request.Sort);
            Assert.AreEqual(3, request.Filters.Count);
            Assert.AreEqual(1, request.ExcludedFilters.Count);
            Assert.AreEqual(SearchType.Basic, request.SearchType);
            Assert.AreEqual(true, request.SearchOption.PreventGrouping);
            Assert.AreEqual(true, request.SearchOption.PreventScenarioSearch);
            Assert.IsNotNull(actual.AlertDetail);
            Assert.AreEqual("NSP - NJ - Exclude + Filters", actual.AlertDetail.Name);
            Assert.AreEqual("Test remark", actual.AlertDetail.Note);
            Assert.AreEqual(SearchType.Basic, actual.AlertDetail.SearchType);
            Assert.AreEqual("nj", actual.AlertDetail.SearchText);
            Assert.AreEqual(null, actual.AlertDetail.AuthorText);
            Assert.AreEqual(null, actual.AlertDetail.NotText);
            Assert.AreEqual(null, actual.AlertDetail.TitleText);
            _mockTextSearcher.Verify(x => x.SetShardParameter(), Times.Never);
        }

        /// <summary>
        /// Scenario: Test "Execute" method for new document search with shared alert.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void ExecuteForNewDocumentSearchWithSharedAlertTest()
        {
            //Arrange
            var request = new SearchRequest
            {
                UserId = 11176,
                AlertSearch = new AlertSearch
                {
                    ExecutionMode = AwarenessExecutionMode.New,
                    AlertId = 9445
                }
            };
            request.AlertSearch.IsCallFromPhp = true;
            _mockAlertRepository.Setup(x => x.GetAlertDetailWithAccessData(It.IsAny<int>(), It.IsAny<int>())).Returns(GetBasicSearchAlertData());
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(new AppUserDTO
            {
                CompID = 2
            });
            _mockAppUserRepository.Setup(x => x.GetCompanyNameByUser(It.IsAny<int>())).Returns("Test Company");
            _mockAlertRepository.Setup(x => x.GetPreSelectionProfileForAlert(It.IsAny<List<int>>())).Returns(null as DataSet);
            _mockTextSearcher.Setup(x => x.Search(It.IsAny<SearchRequest>())).Returns(TextSearchExecutorTest.ResultTestData());
            _mockUserPreferencesRepository.Setup(x => x.GetShowSuggestionPreference(It.IsAny<int>())).Returns(false);

            //Act
            var actual = _target.Execute(request);

            //Assert
            Assert.AreEqual(10, actual.Count);
            Assert.AreEqual(3, actual.Documents.Count);
            Assert.AreEqual(2, actual.NavigationGroups.Count);
            Assert.AreEqual("nj", request.SearchText);
            Assert.AreEqual(TextSearchSortOrder.RelevanceDesc, request.Sort);
            Assert.AreEqual(3, request.Filters.Count);
            Assert.AreEqual(1, request.ExcludedFilters.Count);
            Assert.AreEqual(SearchType.Basic, request.SearchType);
            Assert.AreEqual(true, request.SearchOption.PreventGrouping);
            Assert.AreEqual(true, request.SearchOption.PreventScenarioSearch);
            Assert.IsNotNull(actual.AlertDetail);
            Assert.AreEqual("NSP - NJ - Exclude + Filters", actual.AlertDetail.Name);
            Assert.AreEqual("Test remark", actual.AlertDetail.Note);
            Assert.AreEqual(SearchType.Basic, actual.AlertDetail.SearchType);
            Assert.AreEqual("nj", actual.AlertDetail.SearchText);
            Assert.AreEqual(null, actual.AlertDetail.AuthorText);
            Assert.AreEqual(null, actual.AlertDetail.NotText);
            Assert.AreEqual(null, actual.AlertDetail.TitleText);
        }

        /// <summary>
        /// Scenario: Test "Execute" method for last week document search.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void ExecuteForLastWeekDocumentSearchTest()
        {
            //Arrange
            var request = new SearchRequest
            {
                UserId = 11176,
                AlertSearch = new AlertSearch
                {
                    ExecutionMode = AwarenessExecutionMode.Days,
                    AlertId = 9445,
                    Days = 7
                }
            };
            _mockAlertRepository.Setup(x => x.GetAlertDetailWithAccessData(It.IsAny<int>(), It.IsAny<int>())).Returns(GetBasicSearchAlertData());
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(new AppUserDTO
            {
                CompID = 2
            });
            _mockAppUserRepository.Setup(x => x.GetCompanyNameByUser(It.IsAny<int>())).Returns("Test Company");
            _mockAlertRepository.Setup(x => x.GetPreSelectionProfileForAlert(It.IsAny<List<int>>())).Returns(null as DataSet);
            _mockTextSearcher.Setup(x => x.Search(It.IsAny<SearchRequest>())).Returns(TextSearchExecutorTest.ResultTestData());
            _mockUserPreferencesRepository.Setup(x => x.GetShowSuggestionPreference(It.IsAny<int>())).Returns(false);

            //Act
            var actual = _target.Execute(request);

            //Assert
            Assert.AreEqual(10, actual.Count);
            Assert.AreEqual(3, actual.Documents.Count);
            Assert.AreEqual(2, actual.NavigationGroups.Count);
            Assert.AreEqual("nj", request.SearchText);
            Assert.AreEqual(TextSearchSortOrder.RelevanceDesc, request.Sort);
            Assert.AreEqual(3, request.Filters.Count);
            Assert.AreEqual(1, request.ExcludedFilters.Count);
            Assert.AreEqual(SearchType.Basic, request.SearchType);
            Assert.AreEqual(true, request.SearchOption.PreventGrouping);
            Assert.AreEqual(true, request.SearchOption.PreventScenarioSearch);
            Assert.IsNotNull(actual.AlertDetail);
            Assert.AreEqual("NSP - NJ - Exclude + Filters", actual.AlertDetail.Name);
            Assert.AreEqual("Test remark", actual.AlertDetail.Note);
            Assert.AreEqual(SearchType.Basic, actual.AlertDetail.SearchType);
            Assert.AreEqual("nj", actual.AlertDetail.SearchText);
            Assert.AreEqual(null, actual.AlertDetail.AuthorText);
            Assert.AreEqual(null, actual.AlertDetail.NotText);
            Assert.AreEqual(null, actual.AlertDetail.TitleText);
            _mockTextSearcher.Verify(x => x.SetShardParameter(), Times.Never);
        }

        /// <summary>
        /// Scenario: Test "Execute" method for new since last alert sent and old approach.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void ExecuteForNewSinceLastAlertSentAndOldAlertTest()
        {

            //Arrange
            var request = new SearchRequest
            {
                UserId = 11109,
                AlertSearch = new AlertSearch
                {
                    ExecutionMode = AwarenessExecutionMode.NewSinceLastAlertSent,
                    AlertId = 9445,
                    LastCheckDate = new DateTime(2017, 4, 20, 13, 34, 23)
                },
            };
            _mockAlertRepository.Setup(x => x.GetAlertDetailWithAccessData(It.IsAny<int>(), It.IsAny<int>())).Returns(GetBasicSearchAlertData());
            _mockAwarenessSentRepository.Setup(x => x.GetLatestViewId(It.IsAny<int>(), It.IsAny<int>())).Returns(null as AwarenessSentDTO);
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(new AppUserDTO
            {
                CompID = 2
            });
            _mockAppUserRepository.Setup(x => x.GetCompanyNameByUser(It.IsAny<int>())).Returns("Test Company");
            _mockAlertRepository.Setup(x => x.GetPreSelectionProfileForAlert(It.IsAny<List<int>>())).Returns(GetCustomFilterData());
            _mockTextSearcher.Setup(x => x.Search(It.IsAny<SearchRequest>())).Returns(SelectorSolrResponseData());
            _mockAwarenessSentProvider.Setup(x => x.GetOldAwarenessLastTimeChecked(It.IsAny<int>(), It.IsAny<int>())).Returns(new DateTime(2017, 4, 20, 11, 27, 43));

            //Act
            var actual = _target.Execute(request);

            //Assert
            Assert.AreEqual(2, actual.Count);
            Assert.AreEqual(2, actual.Documents.Count);
            Assert.AreEqual(0, actual.NavigationGroups.Count);
            Assert.AreEqual(0, actual.PowerFilters.Count);
            Assert.AreEqual("nj", request.SearchText);
            Assert.AreEqual(TextSearchSortOrder.RelevanceDesc, request.Sort);
            Assert.AreEqual(4, request.Filters.Count);
            Assert.AreEqual(1, request.ExcludedFilters.Count);
            Assert.AreEqual(SearchType.Basic, request.SearchType);
            _mockTextSearcher.Verify(x => x.SetShardParameter(), Times.Never);
        }

        /// <summary>
        /// Scenario: Test "Execute" method for new since last alert sent with revised alert mechanism.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void ExecuteForNewSinceLastAlertSentWithRevisedAlertMechanismTest()
        {

            //Arrange
            var request = new SearchRequest
            {
                UserId = 11109,
                AlertSearch = new AlertSearch
                {
                    ExecutionMode = AwarenessExecutionMode.NewSinceLastAlertSent,
                    AlertId = 9445,
                    LastCheckDate = new DateTime(2017, 4, 20, 13, 34, 23)
                },
            };
            _mockAlertRepository.Setup(x => x.GetAlertDetailWithAccessData(It.IsAny<int>(), It.IsAny<int>())).Returns(GetBasicSearchAlertData());
            _mockAwarenessSentRepository.Setup(x => x.GetLatestViewId(It.IsAny<int>(), It.IsAny<int>())).Returns(new AwarenessSentDTO { ViewId = "427e39d8-7ac8-402a-95fb-e059d281f910" });
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(new AppUserDTO
            {
                CompID = 2
            });
            _mockAppUserRepository.Setup(x => x.GetCompanyNameByUser(It.IsAny<int>())).Returns("Test Company");
            _mockAlertRepository.Setup(x => x.GetPreSelectionProfileForAlert(It.IsAny<List<int>>())).Returns(GetCustomFilterData());
            _mockTextSearcher.Setup(x => x.Search(It.IsAny<SearchRequest>())).Returns(SelectorSolrResponseData());
            _mockAwarenessSentProvider.Setup(x => x.GetAwarenessLastTimeChecked(It.IsAny<string>())).Returns(new DateTime(2017, 4, 20, 11, 27, 43));

            //Act
            var actual = _target.Execute(request);

            //Assert
            Assert.AreEqual(2, actual.Count);
            Assert.AreEqual(2, actual.Documents.Count);
            Assert.AreEqual(0, actual.NavigationGroups.Count);
            Assert.AreEqual(0, actual.PowerFilters.Count);
            Assert.AreEqual("nj", request.SearchText);
            Assert.AreEqual(TextSearchSortOrder.RelevanceDesc, request.Sort);
            Assert.AreEqual(4, request.Filters.Count);
            Assert.AreEqual(1, request.ExcludedFilters.Count);
            Assert.AreEqual(SearchType.Basic, request.SearchType);
            _mockAwarenessSentRepository.Verify(x => x.GetLatestViewId(It.IsAny<int>(), It.IsAny<int>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test "Execute" method for new since last alert sent and old aprroch.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void ExecuteForNewSinceLastAlertSentAndNewAlertTest()
        {

            //Arrange
            var request = new SearchRequest
            {
                UserId = 11109,
                AlertSearch = new AlertSearch
                {
                    ExecutionMode = AwarenessExecutionMode.NewSinceLastAlertSent,
                    AlertId = 9445,
                    LastCheckDate = new DateTime(2017, 4, 20, 13, 34, 23)
                }
            };
            const string viewId = "e466e52a-1b03-4827-b729-ca75625b5c66";
            _mockAlertRepository.Setup(x => x.GetAlertDetailWithAccessData(It.IsAny<int>(), It.IsAny<int>())).Returns(GetBasicSearchAlertData());
            _mockAwarenessSentRepository.Setup(x => x.GetLatestViewId(It.IsAny<int>(), It.IsAny<int>())).Returns(new AwarenessSentDTO { ViewId = viewId, TimeSent = new DateTime(2018, 3, 22, 11, 30, 45) });
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(new AppUserDTO
            {
                CompID = 2
            });
            _mockAppUserRepository.Setup(x => x.GetCompanyNameByUser(It.IsAny<int>())).Returns("Test Company");
            _mockAlertRepository.Setup(x => x.GetPreSelectionProfileForAlert(It.IsAny<List<int>>())).Returns(GetCustomFilterData());
            _mockTextSearcher.Setup(x => x.Search(It.IsAny<SearchRequest>())).Returns(SelectorSolrResponseData());
            _mockAwarenessSentProvider.Setup(x => x.GetOldAwarenessLastTimeChecked(It.IsAny<int>(), It.IsAny<int>())).Returns(new DateTime(2017, 4, 20, 11, 27, 43));

            //Act
            var actual = _target.Execute(request);

            //Assert
            Assert.AreEqual(2, actual.Count);
            Assert.AreEqual(2, actual.Documents.Count);
            Assert.AreEqual(0, actual.NavigationGroups.Count);
            Assert.AreEqual(0, actual.PowerFilters.Count);
            Assert.AreEqual("nj", request.SearchText);
            Assert.AreEqual(TextSearchSortOrder.RelevanceDesc, request.Sort);
            Assert.AreEqual(4, request.Filters.Count);
            Assert.AreEqual(1, request.ExcludedFilters.Count);
            Assert.AreEqual(SearchType.Basic, request.SearchType);
        }

        /// <summary>
        /// Scenario: Test "Execute" method for publication date filter change test.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void ExecutePublicationDateFilterChangeTest()
        {

            //Arrange
            var request = new SearchRequest
            {
                UserId = 1,
                AlertSearch = new AlertSearch
                {
                    ExecutionMode = AwarenessExecutionMode.Selector,
                    AlertId = 1,
                    LastCheckDate = new DateTime(2018, 02, 20, 00, 00, 00)
                }
            };
            _mockAlertRepository.Setup(x => x.GetAlertDetailWithAccessData(It.IsAny<int>(), It.IsAny<int>())).Returns(GetAlertInfo());
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(new AppUserDTO
            {
                CompID = 2
            });
            _mockAppUserRepository.Setup(x => x.GetCompanyNameByUser(It.IsAny<int>())).Returns("Test Company");
            _mockAlertRepository.Setup(x => x.GetPreSelectionProfileForAlert(It.IsAny<List<int>>())).Returns((DataSet)null);
            _mockTextSearcher.Setup(x => x.Search(It.IsAny<SearchRequest>())).Returns(SelectorSolrPublicationDateFilterResponseData());

            //Act
            var actual = _target.Execute(request);

            //Assert
            Assert.AreEqual(2, actual.Count);
            Assert.AreEqual(2, actual.Documents.Count);
            Assert.AreEqual("*", request.SearchText);
            Assert.AreEqual(SearchType.Basic, request.SearchType);
            Assert.AreEqual(2, _mockTextSearcher.Object.Filters.Count);
            _mockTextSearcher.Verify(x => x.SetShardParameter(), Times.Once);
        }

        /// <summary>
        /// Scenario: Test "Execute" method for publication date filter change test.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void ExecutePublicationDateFilterTest()
        {

            //Arrange
            var request = new SearchRequest
            {
                UserId = 1,
                AlertSearch = new AlertSearch
                {
                    ExecutionMode = AwarenessExecutionMode.Selector,
                    AlertId = 1,
                    LastCheckDate = new DateTime(2018, 02, 20, 00, 00, 00)
                }
            };
            var alertInfo = GetAlertInfo();
            DataRow[] dr = alertInfo.Tables[0].Select("ID='1'");
            if (dr.Length > 0)
            {
                dr[0]["SaveDate"] = new DateTime(2018, 01, 11, 00, 00, 00);
            }
            alertInfo.Tables[0].AcceptChanges();
            _mockAlertRepository.Setup(x => x.GetAlertDetailWithAccessData(It.IsAny<int>(), It.IsAny<int>())).Returns(alertInfo);
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(new AppUserDTO
            {
                CompID = 2
            });
            _mockAppUserRepository.Setup(x => x.GetCompanyNameByUser(It.IsAny<int>())).Returns("Test Company");
            _mockAlertRepository.Setup(x => x.GetPreSelectionProfileForAlert(It.IsAny<List<int>>())).Returns((DataSet)null);
            _mockTextSearcher.Setup(x => x.Search(It.IsAny<SearchRequest>())).Returns(SelectorSolrPublicationDateFilterResponseData());

            //Act
            var actual = _target.Execute(request);

            //Assert
            Assert.AreEqual(2, actual.Count);
            Assert.AreEqual(2, actual.Documents.Count);
            Assert.AreEqual("*", request.SearchText);
            Assert.AreEqual(SearchType.Basic, request.SearchType);
            _mockTextSearcher.Verify(x => x.SetShardParameter(), Times.Once);
        }
        /// <summary>
        /// Scenario: Test method for get new documents count after last alert mail sent.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void GetDocumentCountForNewSinceLastAlertSentTest()
        {
            //Arrange
            var request = new SearchRequest
            {
                UserId = 11176,
                AlertSearch = new AlertSearch
                {
                    ExecutionMode = AwarenessExecutionMode.NewSinceLastAlertSent,
                    AlertId = 9445
                }
            };
            var alertInfo = GetBasicSearchAlertData();
            alertInfo.Tables[0].Rows[0]["LastSearchDate"] = new DateTime(2017, 5, 24, 11, 27, 43);
            request.AlertSearch.IsCallFromPhp = true;
            _mockAlertRepository.Setup(x => x.GetAlertDetailWithAccessData(It.IsAny<int>(), It.IsAny<int>())).Returns(alertInfo);
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(new AppUserDTO
            {
                CompID = 2
            });
            _mockAppUserRepository.Setup(x => x.GetCompanyNameByUser(It.IsAny<int>())).Returns("Test Company");
            _mockAlertRepository.Setup(x => x.GetPreSelectionProfileForAlert(It.IsAny<List<int>>())).Returns(null as DataSet);
            _mockTextSearcher.Setup(x => x.Search(It.IsAny<SearchRequest>())).Returns(TextSearchExecutorTest.ResultTestData());
            _mockUserPreferencesRepository.Setup(x => x.GetShowSuggestionPreference(It.IsAny<int>())).Returns(false);

            //Act
            var actual = _target.Execute(request);

            //Assert
            Assert.AreEqual(10, actual.Count);
            Assert.AreEqual(3, actual.Documents.Count);
            Assert.AreEqual(2, actual.NavigationGroups.Count);
            Assert.AreEqual("nj", request.SearchText);
            Assert.AreEqual(TextSearchSortOrder.RelevanceDesc, request.Sort);
            Assert.AreEqual(3, request.Filters.Count);
            Assert.AreEqual(1, request.ExcludedFilters.Count);
            Assert.AreEqual(SearchType.Basic, request.SearchType);
            Assert.AreEqual(true, request.SearchOption.PreventGrouping);
            Assert.AreEqual(true, request.SearchOption.PreventScenarioSearch);
            Assert.IsNotNull(actual.AlertDetail);
            Assert.AreEqual("NSP - NJ - Exclude + Filters", actual.AlertDetail.Name);
            Assert.AreEqual("Test remark", actual.AlertDetail.Note);
            Assert.AreEqual(SearchType.Basic, actual.AlertDetail.SearchType);
            Assert.AreEqual("nj", actual.AlertDetail.SearchText);
            Assert.AreEqual(null, actual.AlertDetail.AuthorText);
            Assert.AreEqual(null, actual.AlertDetail.NotText);
            Assert.AreEqual(null, actual.AlertDetail.TitleText);
        }

        /// <summary>
        /// Scenario: Test method for get new documents after 
        /// user click on alert from nphp 
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void GetDocumentForNewSinceLastAlertSentTest()
        {
            //Arrange
            var request = new SearchRequest
            {
                UserId = 11176,
                AlertSearch = new AlertSearch
                {
                    ExecutionMode = AwarenessExecutionMode.NewSinceLastAlertSent,
                    AlertId = 9445,
                    LastSearchDate = new DateTime(2018, 01, 01, 10, 05, 55)
                }
            };
            var alertInfo = GetBasicSearchAlertData();
            request.AlertSearch.IsCallFromPhp = true;
            _mockAlertRepository.Setup(x => x.GetAlertDetailWithAccessData(It.IsAny<int>(), It.IsAny<int>())).Returns(alertInfo);
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(new AppUserDTO
            {
                CompID = 2
            });
            _mockAppUserRepository.Setup(x => x.GetCompanyNameByUser(It.IsAny<int>())).Returns("Test Company");
            _mockAlertRepository.Setup(x => x.GetPreSelectionProfileForAlert(It.IsAny<List<int>>())).Returns(null as DataSet);
            _mockTextSearcher.Setup(x => x.Search(It.IsAny<SearchRequest>())).Returns(TextSearchExecutorTest.ResultTestData());
            _mockUserPreferencesRepository.Setup(x => x.GetShowSuggestionPreference(It.IsAny<int>())).Returns(false);

            //Act
            var actual = _target.Execute(request);

            //Assert
            Assert.AreEqual(10, actual.Count);
            Assert.AreEqual(3, actual.Documents.Count);
            Assert.AreEqual(2, actual.NavigationGroups.Count);
            Assert.AreEqual("nj", request.SearchText);
            Assert.AreEqual(TextSearchSortOrder.RelevanceDesc, request.Sort);
            Assert.AreEqual(3, request.Filters.Count);
            Assert.AreEqual(1, request.ExcludedFilters.Count);
            Assert.AreEqual(SearchType.Basic, request.SearchType);
            Assert.AreEqual(true, request.SearchOption.PreventGrouping);
            Assert.AreEqual(true, request.SearchOption.PreventScenarioSearch);
            Assert.IsNotNull(actual.AlertDetail);
            Assert.AreEqual("NSP - NJ - Exclude + Filters", actual.AlertDetail.Name);
            Assert.AreEqual("Test remark", actual.AlertDetail.Note);
            Assert.AreEqual(SearchType.Basic, actual.AlertDetail.SearchType);
            Assert.AreEqual("nj", actual.AlertDetail.SearchText);
            Assert.AreEqual(null, actual.AlertDetail.AuthorText);
            Assert.AreEqual(null, actual.AlertDetail.NotText);
            Assert.AreEqual(null, actual.AlertDetail.TitleText);
        }

        /// <summary>
        /// Scenario: Test "AddPublicationDateFilter" method.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void AddPublicationDateFilterTest()
        {
            //Arrange
            var dateCreatedOrModified = new DateTime(2018, 5, 23, 5, 18, 23);
            var currentDate = new DateTime(2018, 5, 28, 3, 4, 55);
            var po = new PrivateObject(_target);

            //Act
            po.Invoke("AddPublicationDateFilter", new object[] { dateCreatedOrModified, currentDate }, CultureInfo.InvariantCulture);

            //Assert
            Assert.AreEqual(1, _mockTextSearcher.Object.Filters.Count);

            var actualPublicationDateNoCacheQuery = _mockTextSearcher.Object.Filters.ElementAt(0) as SolrNoCacheQuery;
            Assert.IsNotNull(actualPublicationDateNoCacheQuery);

            var actualCombinedMultipleCriteria = actualPublicationDateNoCacheQuery.Query as SolrMultipleCriteriaQuery;
            Assert.IsNotNull(actualCombinedMultipleCriteria);
            Assert.AreEqual(2, actualCombinedMultipleCriteria.Queries.Count());
            Assert.AreEqual(QueryOperator.Or, actualCombinedMultipleCriteria.Operator);

            var actualMultiplePublicationDateCriteria = actualCombinedMultipleCriteria.Queries.ElementAt(0) as SolrMultipleCriteriaQuery;
            Assert.IsNotNull(actualMultiplePublicationDateCriteria);
            Assert.AreEqual(2, actualMultiplePublicationDateCriteria.Queries.Count());
            Assert.AreEqual(QueryOperator.And, actualMultiplePublicationDateCriteria.Operator);

            var actualDatePublicationQuery = actualMultiplePublicationDateCriteria.Queries.ElementAt(0) as SolrRangeQuery<SolrDate?>;
            Assert.IsNotNull(actualDatePublicationQuery);
            Assert.AreEqual(SearchIndex.DatePublication, actualDatePublicationQuery.FieldName);
            Assert.AreEqual(new SolrDate(new DateTime(2018, 5, 23).Date, true), actualDatePublicationQuery.From);
            Assert.IsNull(actualDatePublicationQuery.To);

            var actualDateAddedQuery = actualMultiplePublicationDateCriteria.Queries.ElementAt(1) as SolrRangeQuery<SolrDate?>;
            Assert.IsNotNull(actualDateAddedQuery);
            Assert.AreEqual(SearchIndex.DateAdd, actualDateAddedQuery.FieldName);
            Assert.AreEqual(new SolrDate(new DateTime(2018, 5, 23).Date, true), actualDateAddedQuery.From);
            Assert.IsNull(actualDateAddedQuery.To);

            var actualRechtspraakSourceCriteria = actualCombinedMultipleCriteria.Queries.ElementAt(1) as SolrMultipleCriteriaQuery;
            Assert.IsNotNull(actualRechtspraakSourceCriteria);
            Assert.AreEqual(3, actualRechtspraakSourceCriteria.Queries.Count());
            Assert.AreEqual(QueryOperator.And, actualRechtspraakSourceCriteria.Operator);

            var actualSourceFieldQuery = actualRechtspraakSourceCriteria.Queries.ElementAt(0) as SolrFieldQuery;
            Assert.IsNotNull(actualSourceFieldQuery);
            Assert.AreEqual(SearchIndex.Source, actualSourceFieldQuery.FieldName);
            Assert.AreEqual(SourceName.RechtspraakSource, actualSourceFieldQuery.FieldValue);

            var actualSourceDatePublicationQuery = actualRechtspraakSourceCriteria.Queries.ElementAt(1) as SolrRangeQuery<SolrDate?>;
            Assert.IsNotNull(actualSourceDatePublicationQuery);
            Assert.AreEqual(SearchIndex.DatePublication, actualSourceDatePublicationQuery.FieldName);
            Assert.AreEqual(new SolrDate(new DateTime(2018, 5, 23).Date, true), actualSourceDatePublicationQuery.From);
            Assert.IsNull(actualSourceDatePublicationQuery.To);

            var actualSourceFunctionRangeQuery = actualRechtspraakSourceCriteria.Queries.ElementAt(2) as SolrQuery;
            Assert.IsNotNull(actualSourceFunctionRangeQuery);
            Assert.AreEqual("_query_:\"{!frange l=1 u=1}if (lt(DateAdd, DatePublication),1,0)\"", actualSourceFunctionRangeQuery.Query);
        }

        /// <summary>
        /// Scenario: Test "Execute" method for new document search.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void ExecuteForNewDocumentSearchWhenClickFromHomepageTest()
        {
            //Arrange
            var request = new SearchRequest
            {
                UserId = 11109,
                AlertSearch = new AlertSearch
                {
                    ExecutionMode = AwarenessExecutionMode.New,
                    AlertId = 9445,
                    IsCallFromPhp = true,
                    LastSearchDate = new DateTime(2018, 01, 10, 00, 00, 00)
                }
            };
            _mockAlertRepository.Setup(x => x.GetAlertDetailWithAccessData(It.IsAny<int>(), It.IsAny<int>())).Returns(GetBasicSearchAlertData());
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(new AppUserDTO
            {
                CompID = 2
            });
            _mockAppUserRepository.Setup(x => x.GetCompanyNameByUser(It.IsAny<int>())).Returns("Test Company");
            _mockAlertRepository.Setup(x => x.GetPreSelectionProfileForAlert(It.IsAny<List<int>>())).Returns(null as DataSet);
            _mockTextSearcher.SetupSequence(x => x.Search(It.IsAny<SearchRequest>())).Returns(TextSearchExecutorTest.AutoClickResultTestData()).Returns(TextSearchExecutorTest.ResultTestData());
            _mockUserPreferencesRepository.Setup(x => x.GetShowSuggestionPreference(It.IsAny<int>())).Returns(false);

            //Act
            var actual = _target.Execute(request);

            //Assert
            Assert.AreEqual(10, actual.Count);
            Assert.AreEqual(3, actual.Documents.Count);
            Assert.AreEqual(2, actual.NavigationGroups.Count);
            Assert.AreEqual("nj", request.SearchText);
            Assert.AreEqual(TextSearchSortOrder.RelevanceDesc, request.Sort);
            Assert.AreEqual(3, request.Filters.Count);
            Assert.AreEqual(SearchType.Basic, request.SearchType);
            Assert.IsNotNull(actual.AlertDetail);
            Assert.AreEqual("NSP - NJ - Exclude + Filters", actual.AlertDetail.Name);
            Assert.AreEqual("Test remark", actual.AlertDetail.Note);
            Assert.AreEqual(SearchType.Basic, actual.AlertDetail.SearchType);
            Assert.AreEqual("nj", actual.AlertDetail.SearchText);
        }

        /// <summary>
        /// Scenario: Test "Execute" method for new document search.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void AlertSelectorDebuggerExecutionTest()
        {
            //Arrange
            var request = new SearchRequest
            {
                UserId = 11109,
                AlertSearch = new AlertSearch
                {
                    ExecutionMode = AwarenessExecutionMode.Selector,
                    AlertId = 9445,
                    LastSearchDate = new DateTime(2018, 01, 10, 00, 00, 00)
                }
            };
            _mockAlertRepository.Setup(x => x.GetAlertDetailWithAccessData(It.IsAny<int>(), It.IsAny<int>())).Returns(GetBasicSearchAlertData());
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(new AppUserDTO
            {
                CompID = 2
            });
            _mockAppUserRepository.Setup(x => x.GetCompanyNameByUser(It.IsAny<int>())).Returns("Test Company");
            _mockAlertRepository.Setup(x => x.GetPreSelectionProfileForAlert(It.IsAny<List<int>>())).Returns(null as DataSet);
            _mockTextSearcher.SetupSequence(x => x.Search(It.IsAny<SearchRequest>())).Returns(TextSearchExecutorTest.AutoClickResultTestData()).Returns(TextSearchExecutorTest.ResultTestData());
            _mockUserPreferencesRepository.Setup(x => x.GetShowSuggestionPreference(It.IsAny<int>())).Returns(false);

            //Act
            var actual = _target.Execute(request);

            //Assert
            Assert.AreEqual(10, actual.Count);
            Assert.AreEqual(3, actual.Documents.Count);
            Assert.AreEqual(2, actual.NavigationGroups.Count);
            Assert.AreEqual("nj", request.SearchText);
            Assert.AreEqual(TextSearchSortOrder.RelevanceDesc, request.Sort);
            Assert.AreEqual(3, request.Filters.Count);
            Assert.AreEqual(1, request.ExcludedFilters.Count);
            Assert.AreEqual(SearchType.Basic, request.SearchType);
            Assert.AreEqual(true, request.SearchOption.PreventGrouping);
            Assert.AreEqual(true, request.SearchOption.PreventScenarioSearch);
            Assert.IsNull(actual.AlertDetail);
        }

        /// <summary>
        /// Scenario: Test "Execute" method for Selector and basic search.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void ExecuteForSelectorDossierSearchTest()
        {
            //Arrange
            var request = new SearchRequest
            {
                UserId = 1,
                AlertSearch = new AlertSearch
                {
                    ExecutionMode = AwarenessExecutionMode.Selector,
                    AlertId = 1,
                    LastCheckDate = new DateTime(2017, 4, 20, 13, 34, 23)
                }
            };
            _mockAlertRepository.Setup(x => x.GetAlertDetailWithAccessData(It.IsAny<int>(), It.IsAny<int>())).Returns(GetDossierSearchAlertData());
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(new AppUserDTO
            {
                CompID = 2
            });
            _mockAppUserRepository.Setup(x => x.GetCompanyNameByUser(It.IsAny<int>())).Returns("Test Company");
            _mockTextSearcher.Setup(x => x.Search(It.IsAny<SearchRequest>())).Returns(SelectorSolrResponseDataForDossierSearch());
            _mockDossierRepository.Setup(x => x.GetDossierType(It.IsAny<long>())).Returns(DossierType.Dossier);
            _mockAlertExecutorHelper.Setup(x => x.GetDossierInformation(It.IsAny<SearchRequest>(), It.IsAny<Alert>())).Returns(GetDossierInformation());

            //Act
            var actual = _target.Execute(request);

            //Assert
            Assert.AreEqual(2, actual.Count);
            Assert.AreEqual(3, actual.Documents.Count);
            Assert.AreEqual(0, actual.NavigationGroups.Count);
            Assert.AreEqual(0, actual.PowerFilters.Count);
            Assert.AreEqual("recht", request.SearchText);
            Assert.AreEqual(SearchType.Dossier, request.SearchType);
            Assert.AreEqual(4935, request.DossierId);
            Assert.AreEqual(3, request.Filters.Count);
            Assert.AreEqual(0, request.ExcludedFilters.Count);
            Assert.AreEqual(SearchType.Dossier, request.SearchType);
            Assert.AreEqual(true, request.SearchOption.PreventNavigation);
            Assert.AreEqual(true, request.SearchOption.PreventAlternativePublications);
            Assert.AreEqual(true, request.SearchOption.IncludeSearchTypeInUrl);
            Assert.AreEqual(true, request.SearchOption.PreventDocumentLinks);
            Assert.AreEqual(true, request.SearchOption.PreventGrouping);
            Assert.AreEqual(true, request.SearchOption.PreventCustomTitle);
            Assert.AreEqual(true, request.SearchOption.PreventScenarioSearch);
        }

        /// <summary>
        /// Scenario: Test "Execute" method for new document search with shared alert in dossier search.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void ExecuteForNewDocumentSearchForDossierSearch()
        {
            //Arrange
            var request = new SearchRequest
            {
                UserId = 114754,
                AlertSearch = new AlertSearch
                {
                    ExecutionMode = AwarenessExecutionMode.New,
                    AlertId = 9445
                }
            };
            request.AlertSearch.IsCallFromPhp = true;
            _mockAlertRepository.Setup(x => x.GetAlertDetailWithAccessData(It.IsAny<int>(), It.IsAny<int>())).Returns(GetDossierSearchAlertData());
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(new AppUserDTO
            {
                CompID = 2
            });
            _mockAppUserRepository.Setup(x => x.GetCompanyNameByUser(It.IsAny<int>())).Returns("Test Company");
            _mockAlertRepository.Setup(x => x.GetPreSelectionProfileForAlert(It.IsAny<List<int>>())).Returns(null as DataSet);
            _mockTextSearcher.Setup(x => x.Search(It.IsAny<SearchRequest>())).Returns(ResultTestDataForDossierAlert());
            _mockUserPreferencesRepository.Setup(x => x.GetShowSuggestionPreference(It.IsAny<int>())).Returns(false);
            _mockAlertExecutorHelper.Setup(x => x.GetDossierInformation(It.IsAny<SearchRequest>(), It.IsAny<Alert>())).Returns(GetDossierInformation());
            _mockDossierRepository.Setup(x => x.GetDossierType(It.IsAny<long>())).Returns(DossierType.Dossier);

            //Act
            var actual = _target.Execute(request);

            //Assert
            Assert.AreEqual(2, actual.Count);
            Assert.AreEqual(2, actual.Documents.Count);
            Assert.AreEqual(2, actual.NavigationGroups.Count);
            Assert.AreEqual("recht", request.SearchText);
            Assert.AreEqual(3, request.Filters.Count);
            Assert.AreEqual(0, request.ExcludedFilters.Count);
            Assert.AreEqual(SearchType.Dossier, request.SearchType);
            Assert.AreEqual(true, request.SearchOption.PreventGrouping);
            Assert.AreEqual(true, request.SearchOption.PreventScenarioSearch);
            Assert.IsNotNull(actual.AlertDetail);
            Assert.AreEqual("Dossier search alert", actual.AlertDetail.Name);
            Assert.AreEqual("Test remark", actual.AlertDetail.Note);
            Assert.AreEqual(SearchType.Dossier, actual.AlertDetail.SearchType);
            Assert.AreEqual("recht", actual.AlertDetail.SearchText);
            Assert.AreEqual(null, actual.AlertDetail.AuthorText);
            Assert.AreEqual(null, actual.AlertDetail.NotText);
            Assert.AreEqual(null, actual.AlertDetail.TitleText);
        }

        /// <summary>
        /// Scenario: Test "Execute" method for dossier new since last alert sent and old aprroch.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void ExecuteForDossierNewSinceLastAlertSentAndOldAlertTest()
        {

            //Arrange
            var request = new SearchRequest
            {
                UserId = 114754,
                AlertSearch = new AlertSearch
                {
                    ExecutionMode = AwarenessExecutionMode.NewSinceLastAlertSent,
                    AlertId = 9445,
                    LastCheckDate = new DateTime(2017, 4, 20, 13, 34, 23)
                }
            };
            _mockAlertRepository.Setup(x => x.GetAlertDetailWithAccessData(It.IsAny<int>(), It.IsAny<int>())).Returns(GetDossierSearchAlertData());
            _mockAwarenessSentRepository.Setup(x => x.GetLatestViewId(It.IsAny<int>(), It.IsAny<int>())).Returns(null as AwarenessSentDTO);
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(new AppUserDTO
            {
                CompID = 2
            });
            _mockAppUserRepository.Setup(x => x.GetCompanyNameByUser(It.IsAny<int>())).Returns("Test Company");
            _mockTextSearcher.Setup(x => x.Search(It.IsAny<SearchRequest>())).Returns(SelectorSolrResponseData());
            _mockAlertExecutorHelper.Setup(x => x.GetDossierInformation(It.IsAny<SearchRequest>(), It.IsAny<Alert>())).Returns(GetDossierInformation());
            _mockDossierRepository.Setup(x => x.GetDossierType(It.IsAny<long>())).Returns(DossierType.Dossier);

            //Act
            var actual = _target.Execute(request);

            //Assert
            Assert.AreEqual(2, actual.Count);
            Assert.AreEqual(2, actual.Documents.Count);
            Assert.AreEqual(0, actual.NavigationGroups.Count);
            Assert.AreEqual(0, actual.PowerFilters.Count);
            Assert.AreEqual("recht", request.SearchText);
            Assert.AreEqual(3, request.Filters.Count);
            Assert.AreEqual(0, request.ExcludedFilters.Count);
            Assert.AreEqual(SearchType.Dossier, request.SearchType);
        }

        /// <summary>
        /// Scenario: Test "Execute" method for dossier new since last alert sent and old aprroch.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void ExecuteForDossierNewSinceLastAlertSentAndNewAlertTest()
        {

            //Arrange
            var request = new SearchRequest
            {
                UserId = 14754,
                AlertSearch = new AlertSearch
                {
                    ExecutionMode = AwarenessExecutionMode.NewSinceLastAlertSent,
                    AlertId = 9445,
                    LastCheckDate = new DateTime(2017, 4, 20, 13, 34, 23)
                }
            };
            const string viewId = "e466e52a-1b03-4827-b729-ca75625b5c66";
            _mockAlertRepository.Setup(x => x.GetAlertDetailWithAccessData(It.IsAny<int>(), It.IsAny<int>())).Returns(GetDossierSearchAlertData);
            _mockAwarenessSentRepository.Setup(x => x.GetLatestViewId(It.IsAny<int>(), It.IsAny<int>())).Returns(new AwarenessSentDTO { ViewId = viewId, TimeSent = new DateTime(2018, 3, 22, 11, 30, 45) });
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(new AppUserDTO
            {
                CompID = 2
            });
            _mockAppUserRepository.Setup(x => x.GetCompanyNameByUser(It.IsAny<int>())).Returns("Test Company");
            _mockTextSearcher.Setup(x => x.Search(It.IsAny<SearchRequest>())).Returns(SelectorSolrResponseData());
            _mockAlertExecutorHelper.Setup(x => x.GetDossierInformation(It.IsAny<SearchRequest>(), It.IsAny<Alert>())).Returns(GetDossierInformation());
            _mockDossierRepository.Setup(x => x.GetDossierType(It.IsAny<long>())).Returns(DossierType.Dossier);

            //Act
            var actual = _target.Execute(request);

            //Assert
            Assert.AreEqual(2, actual.Count);
            Assert.AreEqual(2, actual.Documents.Count);
            Assert.AreEqual(0, actual.NavigationGroups.Count);
            Assert.AreEqual(0, actual.PowerFilters.Count);
            Assert.AreEqual("recht", request.SearchText);
            Assert.AreEqual(3, request.Filters.Count);
            Assert.AreEqual(0, request.ExcludedFilters.Count);
            Assert.AreEqual(SearchType.Dossier, request.SearchType);
        }

        /// <summary>
        /// Scenario: Test "Execute" method for dossier last week document search.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void ExecuteForDossierLastWeekDocumentSearchTest()
        {
            //Arrange
            var request = new SearchRequest
            {
                UserId = 114754,
                AlertSearch = new AlertSearch
                {
                    ExecutionMode = AwarenessExecutionMode.Days,
                    AlertId = 9445,
                    Days = 7
                }
            };
            _mockAlertRepository.Setup(x => x.GetAlertDetailWithAccessData(It.IsAny<int>(), It.IsAny<int>())).Returns(GetDossierSearchAlertData);
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(new AppUserDTO
            {
                CompID = 2
            });
            _mockAppUserRepository.Setup(x => x.GetCompanyNameByUser(It.IsAny<int>())).Returns("Test Company");
            _mockAlertRepository.Setup(x => x.GetPreSelectionProfileForAlert(It.IsAny<List<int>>())).Returns(null as DataSet);
            _mockTextSearcher.Setup(x => x.Search(It.IsAny<SearchRequest>())).Returns(ResultTestDataForDossierAlert());
            _mockUserPreferencesRepository.Setup(x => x.GetShowSuggestionPreference(It.IsAny<int>())).Returns(false);
            _mockAlertExecutorHelper.Setup(x => x.GetDossierInformation(It.IsAny<SearchRequest>(), It.IsAny<Alert>())).Returns(GetDossierInformation());
            _mockDossierRepository.Setup(x => x.GetDossierType(It.IsAny<long>())).Returns(DossierType.Dossier);

            //Act
            var actual = _target.Execute(request);

            //Assert
            Assert.AreEqual(2, actual.Count);
            Assert.AreEqual(2, actual.Documents.Count);
            Assert.AreEqual(2, actual.NavigationGroups.Count);
            Assert.AreEqual("recht", request.SearchText);
            Assert.AreEqual(3, request.Filters.Count);
            Assert.AreEqual(0, request.ExcludedFilters.Count);
            Assert.AreEqual(SearchType.Dossier, request.SearchType);
            Assert.AreEqual(true, request.SearchOption.PreventGrouping);
            Assert.AreEqual(true, request.SearchOption.PreventScenarioSearch);
            Assert.IsNotNull(actual.AlertDetail);
            Assert.AreEqual("Dossier search alert", actual.AlertDetail.Name);
            Assert.AreEqual("Test remark", actual.AlertDetail.Note);
            Assert.AreEqual(SearchType.Dossier, actual.AlertDetail.SearchType);
            Assert.AreEqual("recht", actual.AlertDetail.SearchText);
            Assert.AreEqual(null, actual.AlertDetail.AuthorText);
            Assert.AreEqual(null, actual.AlertDetail.NotText);
            Assert.AreEqual(null, actual.AlertDetail.TitleText);
        }

        /// <summary>
        /// Scenario: Test method for dossier new document added afer the alert mail sent.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void GetDossierNewDocumentAddedCountForNewSinceLastAlertSentTest()
        {
            //Arrange
            var request = new SearchRequest
            {
                UserId = 114754,
                AlertSearch = new AlertSearch
                {
                    ExecutionMode = AwarenessExecutionMode.NewSinceLastAlertSent,
                    AlertId = 9445
                }
            };
            var alertInfo = GetDossierSearchAlertData();
            alertInfo.Tables[0].Rows[0]["LastSearchDate"] = new DateTime(2017, 5, 24, 11, 27, 43);
            request.AlertSearch.IsCallFromPhp = true;
            _mockAlertRepository.Setup(x => x.GetAlertDetailWithAccessData(It.IsAny<int>(), It.IsAny<int>())).Returns(alertInfo);
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(new AppUserDTO
            {
                CompID = 2
            });
            _mockAppUserRepository.Setup(x => x.GetCompanyNameByUser(It.IsAny<int>())).Returns("Test Company");
            _mockAlertRepository.Setup(x => x.GetPreSelectionProfileForAlert(It.IsAny<List<int>>())).Returns(null as DataSet);
            _mockTextSearcher.Setup(x => x.Search(It.IsAny<SearchRequest>())).Returns(ResultTestDataForDossierAlert());
            _mockUserPreferencesRepository.Setup(x => x.GetShowSuggestionPreference(It.IsAny<int>())).Returns(false);
            _mockAlertExecutorHelper.Setup(x => x.GetDossierInformation(It.IsAny<SearchRequest>(), It.IsAny<Alert>())).Returns(GetDossierInformation());
            _mockDossierRepository.Setup(x => x.GetDossierType(It.IsAny<long>())).Returns(DossierType.Dossier);

            //Act
            var actual = _target.Execute(request);

            //Assert
            Assert.AreEqual(2, actual.Count);
            Assert.AreEqual(2, actual.Documents.Count);
            Assert.AreEqual(2, actual.NavigationGroups.Count);
            Assert.AreEqual("recht", request.SearchText);
            Assert.AreEqual(3, request.Filters.Count);
            Assert.AreEqual(0, request.ExcludedFilters.Count);
            Assert.AreEqual(SearchType.Dossier, request.SearchType);
            Assert.AreEqual(true, request.SearchOption.PreventGrouping);
            Assert.AreEqual(true, request.SearchOption.PreventScenarioSearch);
            Assert.IsNotNull(actual.AlertDetail);
            Assert.AreEqual("Dossier search alert", actual.AlertDetail.Name);
            Assert.AreEqual("Test remark", actual.AlertDetail.Note);
            Assert.AreEqual(SearchType.Dossier, actual.AlertDetail.SearchType);
            Assert.AreEqual("recht", actual.AlertDetail.SearchText);
            Assert.AreEqual(null, actual.AlertDetail.AuthorText);
            Assert.AreEqual(null, actual.AlertDetail.NotText);
            Assert.AreEqual(null, actual.AlertDetail.TitleText);
        }

        /// <summary>
        /// Scenario: Test "Execute" method for dossier new document search/added.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void ExecuteForDossierNewDocumentSearchWhenClickFromHomepageTest()
        {
            //Arrange
            var request = new SearchRequest
            {
                UserId = 114754,
                AlertSearch = new AlertSearch
                {
                    ExecutionMode = AwarenessExecutionMode.New,
                    AlertId = 9445,
                    IsCallFromPhp = true,
                    LastSearchDate = new DateTime(2018, 01, 10, 00, 00, 00)
                }
            };
            _mockAlertRepository.Setup(x => x.GetAlertDetailWithAccessData(It.IsAny<int>(), It.IsAny<int>())).Returns(GetDossierSearchAlertData);
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(new AppUserDTO
            {
                CompID = 2
            });
            _mockAppUserRepository.Setup(x => x.GetCompanyNameByUser(It.IsAny<int>())).Returns("Test Company");
            _mockAlertRepository.Setup(x => x.GetPreSelectionProfileForAlert(It.IsAny<List<int>>())).Returns(null as DataSet);
            _mockTextSearcher.Setup(x => x.Search(It.IsAny<SearchRequest>())).Returns(ResultTestDataForDossierAlert());
            _mockUserPreferencesRepository.Setup(x => x.GetShowSuggestionPreference(It.IsAny<int>())).Returns(false);
            _mockAlertExecutorHelper.Setup(x => x.GetDossierInformation(It.IsAny<SearchRequest>(), It.IsAny<Alert>())).Returns(GetDossierInformation());
            _mockDossierRepository.Setup(x => x.GetDossierType(It.IsAny<long>())).Returns(DossierType.Dossier);

            //Act
            var actual = _target.Execute(request);

            //Assert
            Assert.AreEqual(2, actual.Count);
            Assert.AreEqual(2, actual.Documents.Count);
            Assert.AreEqual(2, actual.NavigationGroups.Count);
            Assert.AreEqual("recht", request.SearchText);
            Assert.AreEqual(3, request.Filters.Count);
            Assert.AreEqual(SearchType.Dossier, request.SearchType);
            Assert.IsNotNull(actual.AlertDetail);
            Assert.AreEqual("Dossier search alert", actual.AlertDetail.Name);
            Assert.AreEqual("Test remark", actual.AlertDetail.Note);
            Assert.AreEqual(SearchType.Dossier, actual.AlertDetail.SearchType);
            Assert.AreEqual("recht", actual.AlertDetail.SearchText);
        }

        /// <summary>
        /// Scenario: Test method for get new documents after user click on dossier alert from nphp 
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void GetDocumentForNewSinceLastAlertSentOfDossierTest()
        {
            //Arrange
            var request = new SearchRequest
            {
                UserId = 11176,
                AlertSearch = new AlertSearch
                {
                    ExecutionMode = AwarenessExecutionMode.NewSinceLastAlertSent,
                    AlertId = 9445,
                    LastSearchDate = new DateTime(2018, 01, 01, 10, 05, 55)
                }
            };
            var alertInfo = GetDossierSearchAlertData();
            request.AlertSearch.IsCallFromPhp = true;
            _mockAlertRepository.Setup(x => x.GetAlertDetailWithAccessData(It.IsAny<int>(), It.IsAny<int>())).Returns(alertInfo);
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(new AppUserDTO
            {
                CompID = 2
            });
            _mockAppUserRepository.Setup(x => x.GetCompanyNameByUser(It.IsAny<int>())).Returns("Test Company");
            _mockAlertRepository.Setup(x => x.GetPreSelectionProfileForAlert(It.IsAny<List<int>>())).Returns(null as DataSet);
            _mockTextSearcher.Setup(x => x.Search(It.IsAny<SearchRequest>())).Returns(ResultTestDataForDossierAlert());
            _mockUserPreferencesRepository.Setup(x => x.GetShowSuggestionPreference(It.IsAny<int>())).Returns(false);
            _mockAlertExecutorHelper.Setup(x => x.GetDossierInformation(It.IsAny<SearchRequest>(), It.IsAny<Alert>())).Returns(GetDossierInformation());
            _mockDossierRepository.Setup(x => x.GetDossierType(It.IsAny<long>())).Returns(DossierType.Dossier);

            //Act
            var actual = _target.Execute(request);

            //Assert
            Assert.AreEqual(2, actual.Count);
            Assert.AreEqual(2, actual.Documents.Count);
            Assert.AreEqual(2, actual.NavigationGroups.Count);
            Assert.AreEqual("recht", request.SearchText);
            Assert.AreEqual(3, request.Filters.Count);
            Assert.AreEqual(0, request.ExcludedFilters.Count);
            Assert.AreEqual(SearchType.Dossier, request.SearchType);
            Assert.AreEqual(true, request.SearchOption.PreventGrouping);
            Assert.AreEqual(true, request.SearchOption.PreventScenarioSearch);
            Assert.IsNotNull(actual.AlertDetail);
            Assert.AreEqual("Dossier search alert", actual.AlertDetail.Name);
            Assert.AreEqual("Test remark", actual.AlertDetail.Note);
            Assert.AreEqual(SearchType.Dossier, actual.AlertDetail.SearchType);
            Assert.AreEqual("recht", actual.AlertDetail.SearchText);
            Assert.AreEqual(null, actual.AlertDetail.AuthorText);
            Assert.AreEqual(null, actual.AlertDetail.NotText);
            Assert.AreEqual(null, actual.AlertDetail.TitleText);
        }

        /// <summary>
        /// Scenario: Test "Execute" method for all and ParliamentHistory search with special features.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void ExecuteForAllAndParliamentHistorySearchWithLawHistorySpecialFeatureTest()
        {
            //Arrange
            var request = new SearchRequest
            {
                UserId = 11109,
                AlertSearch = new AlertSearch
                {
                    ExecutionMode = AwarenessExecutionMode.All,
                    AlertId = 9445
                }
            };
            _mockAlertRepository.Setup(x => x.GetAlertDetailWithAccessData(It.IsAny<int>(), It.IsAny<int>())).Returns(GetParliamentHistorySearchWithLawHistorySpecialFeatureAlertData());
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(new AppUserDTO
            {
                CompID = 2
            });
            _mockAppUserRepository.Setup(x => x.GetCompanyNameByUser(It.IsAny<int>())).Returns("Test Company");
            _mockAlertRepository.Setup(x => x.GetPreSelectionProfileForAlert(It.IsAny<List<int>>())).Returns(null as DataSet);
            _mockTextSearcher.Setup(x => x.Search(It.IsAny<SearchRequest>())).Returns(TextSearcherTest.ResultTestData());
            _mockUserPreferencesRepository.Setup(x => x.GetShowSuggestionPreference(It.IsAny<int>())).Returns(true);
            _mockSpecialFeatureSearchHelper.Setup(x => x.GetSpecialFeatureSearchData(It.IsAny<SearchRequest>(), It.IsAny<int>(), It.IsAny<bool>())).Returns(GetSpecialFeatureSearchData());
            _mockSpecialFeatureSearchHelper.Setup(x => x.GetNavigation(It.IsAny<SpecialFeatureSearchData>(), It.IsAny<ICollection<NavigationGroup>>())).Returns(new List<NavigationGroup>());

            //Act
            var actual = _target.Execute(request);

            //Assert
            Assert.AreEqual(100, actual.Count);
            Assert.AreEqual(3, actual.Documents.Count);
            Assert.AreEqual(0, actual.NavigationGroups.Count);
            Assert.AreEqual("test", request.SearchText);
            Assert.AreEqual(SpecialFeatureSearchSortOrder.DefaultWithScore, request.Sort);
            Assert.AreEqual(SearchType.ParliamentHistory, request.SearchType);
            Assert.AreEqual(true, request.SearchOption.PreventGrouping);
            Assert.AreEqual(true, request.SearchOption.PreventScenarioSearch);
            Assert.IsNotNull(request.SpecialFeatureSearch);
            Assert.AreEqual("20674215", request.SpecialFeatureSearch.DocumentId);
            Assert.AreEqual(SpecialFeatureLinkType.LawHistory, request.SpecialFeatureSearch.SpecialFeatureName);
            Assert.IsNotNull(actual.AlertDetail);
            Assert.AreEqual("PH Alert", actual.AlertDetail.Name);
            Assert.AreEqual("Test remark", actual.AlertDetail.Note);
            Assert.AreEqual(SearchType.ParliamentHistory, actual.AlertDetail.SearchType);
            Assert.AreEqual("test", actual.AlertDetail.SearchText);
        }

        /// <summary>
        /// Scenario: Test "Execute" method for all and ParliamentHistory search with special features.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void ExecuteForAllAndParliamentHistorySearchWithAllSpecialFeaturesTest()
        {
            //Arrange
            var request = new SearchRequest
            {
                UserId = 11109,
                AlertSearch = new AlertSearch
                {
                    ExecutionMode = AwarenessExecutionMode.All,
                    AlertId = 9445
                }
            };
            _mockAlertRepository.Setup(x => x.GetAlertDetailWithAccessData(It.IsAny<int>(), It.IsAny<int>())).Returns(GetParliamentHistorySearchWithAllSpecialFeaturesAlertData());
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(new AppUserDTO
            {
                CompID = 2
            });
            _mockAppUserRepository.Setup(x => x.GetCompanyNameByUser(It.IsAny<int>())).Returns("Test Company");
            _mockAlertRepository.Setup(x => x.GetPreSelectionProfileForAlert(It.IsAny<List<int>>())).Returns(null as DataSet);
            _mockTextSearcher.Setup(x => x.Search(It.IsAny<SearchRequest>())).Returns(TextSearcherTest.ResultTestData());
            _mockUserPreferencesRepository.Setup(x => x.GetShowSuggestionPreference(It.IsAny<int>())).Returns(true);
            _mockSpecialFeatureSearchHelper.Setup(x => x.GetSpecialFeatureSearchData(It.IsAny<SearchRequest>(), It.IsAny<int>(), It.IsAny<bool>())).Returns(GetSpecialFeatureSearchDataWhenUserHadRemovedSpecialFeatureBreadcrumb());
            _mockSpecialFeatureSearchHelper.Setup(x => x.GetNavigation(It.IsAny<SpecialFeatureSearchData>(), It.IsAny<ICollection<NavigationGroup>>())).Returns(new List<NavigationGroup>());

            //Act
            var actual = _target.Execute(request);

            //Assert
            Assert.AreEqual(100, actual.Count);
            Assert.AreEqual(3, actual.Documents.Count);
            Assert.AreEqual(0, actual.NavigationGroups.Count);
            Assert.AreEqual("test", request.SearchText);
            Assert.AreEqual(SpecialFeatureSearchSortOrder.DefaultWithScore, request.Sort);
            Assert.AreEqual(SearchType.ParliamentHistory, request.SearchType);
            Assert.AreEqual(true, request.SearchOption.PreventGrouping);
            Assert.AreEqual(true, request.SearchOption.PreventScenarioSearch);
            Assert.IsNotNull(request.SpecialFeatureSearch);
            Assert.AreEqual("20674215", request.SpecialFeatureSearch.DocumentId);
            Assert.IsNotNull(actual.AlertDetail);
            Assert.AreEqual("PH Alert", actual.AlertDetail.Name);
            Assert.AreEqual("Test remark", actual.AlertDetail.Note);
            Assert.AreEqual(SearchType.ParliamentHistory, actual.AlertDetail.SearchType);
            Assert.AreEqual("test", actual.AlertDetail.SearchText);
        }

        /// <summary>
        /// Scenario: Test "Execute" method for new document search with shared alert in dossier search with tag navigation.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void ExecuteForNewDocumentSearchForDossierSearchTestWithTagNavigation()
        {
            //Arrange
            var request = new SearchRequest
            {
                UserId = 114754,
                AlertSearch = new AlertSearch
                {
                    ExecutionMode = AwarenessExecutionMode.New,
                    AlertId = 9445
                }
            };
            request.AlertSearch.IsCallFromPhp = true;
            _mockAlertRepository.Setup(x => x.GetAlertDetailWithAccessData(It.IsAny<int>(), It.IsAny<int>())).Returns(GetDossierSearchAlertData());
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(new AppUserDTO
            {
                CompID = 2
            });
            _mockAppUserRepository.Setup(x => x.GetCompanyNameByUser(It.IsAny<int>())).Returns("Test Company");
            _mockAlertRepository.Setup(x => x.GetPreSelectionProfileForAlert(It.IsAny<List<int>>())).Returns(null as DataSet);
            _mockTextSearcher.Setup(x => x.Search(It.IsAny<SearchRequest>())).Returns(ResultTestDataForDossierAlert());
            _mockUserPreferencesRepository.Setup(x => x.GetShowSuggestionPreference(It.IsAny<int>())).Returns(false);
            _mockAlertExecutorHelper.Setup(x => x.GetDossierInformation(It.IsAny<SearchRequest>(), It.IsAny<Alert>())).Returns(GetDossierInformation());
            _mockAlertExecutorHelper.Setup(x => x.GetTagNavigation(It.IsAny<SearchRequest>(), It.IsAny<List<string>>(), It.IsAny<Alert>())).Returns(TagNavigation);
            _mockDossierRepository.Setup(x => x.GetDossierType(It.IsAny<long>())).Returns(DossierType.Dossier);

            //Act
            var actual = _target.Execute(request);

            //Assert
            Assert.AreEqual(2, actual.Count);
            Assert.AreEqual(2, actual.Documents.Count);
            Assert.AreEqual(3, actual.NavigationGroups.Count);
            Assert.AreEqual("recht", request.SearchText);
            Assert.AreEqual(3, request.Filters.Count);
            Assert.AreEqual(0, request.ExcludedFilters.Count);
            Assert.AreEqual(SearchType.Dossier, request.SearchType);
            Assert.AreEqual(true, request.SearchOption.PreventGrouping);
            Assert.AreEqual(true, request.SearchOption.PreventScenarioSearch);
            Assert.IsNotNull(actual.AlertDetail);
            Assert.AreEqual("Dossier search alert", actual.AlertDetail.Name);
            Assert.AreEqual("Test remark", actual.AlertDetail.Note);
            Assert.AreEqual(SearchType.Dossier, actual.AlertDetail.SearchType);
            Assert.AreEqual("recht", actual.AlertDetail.SearchText);
            Assert.AreEqual(null, actual.AlertDetail.AuthorText);
            Assert.AreEqual(null, actual.AlertDetail.NotText);
            Assert.AreEqual(null, actual.AlertDetail.TitleText);
            var tagNavigationGroup = actual.NavigationGroups.Where(x => string.Equals(x.Field, CustomNavigations.DossierTags, StringComparison.OrdinalIgnoreCase)).ToList();
            Assert.IsNotNull(tagNavigationGroup);
            Assert.IsNotNull(tagNavigationGroup.ElementAt(0).NavigationItems);
            Assert.AreEqual(2, tagNavigationGroup.ElementAt(0).NavigationItems.Count);
        }

        /// <summary>
        /// Scenario: Test "Execute" method for new document search with shared alert in dossier search and dossier type collection.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void ExecuteForNewDocumentSearchForDossierTypeCollectionSearchTest()
        {
            //Arrange
            var request = new SearchRequest
            {
                UserId = 114754,
                AlertSearch = new AlertSearch
                {
                    ExecutionMode = AwarenessExecutionMode.New,
                    AlertId = 9445
                }
            };
            request.AlertSearch.IsCallFromPhp = true;
            _mockAlertRepository.Setup(x => x.GetAlertDetailWithAccessData(It.IsAny<int>(), It.IsAny<int>())).Returns(GetDossierSearchAlertData());
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(new AppUserDTO
            {
                CompID = 2
            });
            _mockAppUserRepository.Setup(x => x.GetCompanyNameByUser(It.IsAny<int>())).Returns("Test Company");
            _mockAlertRepository.Setup(x => x.GetPreSelectionProfileForAlert(It.IsAny<List<int>>())).Returns(null as DataSet);
            _mockTextSearcher.Setup(x => x.Search(It.IsAny<SearchRequest>())).Returns(ResultTestDataForDossierAlert());
            _mockUserPreferencesRepository.Setup(x => x.GetShowSuggestionPreference(It.IsAny<int>())).Returns(false);
            _mockDossierRepository.Setup(x => x.GetDossierType(It.IsAny<long>())).Returns(DossierType.Collection);
            _mockAlertExecutorHelper.Setup(x => x.GetDossierInformation(It.IsAny<SearchRequest>(), It.IsAny<Alert>())).Returns(GetDossierInformation());

            //Act
            var actual = _target.Execute(request);

            //Assert
            Assert.AreEqual(2, actual.Count);
            Assert.AreEqual(2, actual.Documents.Count);
            Assert.AreEqual(2, actual.NavigationGroups.Count);
            Assert.AreEqual("recht", request.SearchText);
            Assert.AreEqual(3, request.Filters.Count);
            Assert.AreEqual(0, request.ExcludedFilters.Count);
            Assert.AreEqual(SearchType.Collection, request.SearchType);
            Assert.AreEqual(true, request.SearchOption.PreventGrouping);
            Assert.AreEqual(true, request.SearchOption.PreventScenarioSearch);
            Assert.IsNotNull(actual.AlertDetail);
            Assert.AreEqual("Dossier search alert", actual.AlertDetail.Name);
            Assert.AreEqual("Test remark", actual.AlertDetail.Note);
            Assert.AreEqual("recht", actual.AlertDetail.SearchText);
            Assert.AreEqual(null, actual.AlertDetail.AuthorText);
            Assert.AreEqual(null, actual.AlertDetail.NotText);
            Assert.AreEqual(null, actual.AlertDetail.TitleText);
        }

        /// <summary>
        /// Scenario: Test "Execute" method for new document search with shared alert in dossier search and dossier type collection with catalog.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void ExecuteForNewDocumentSearchForDossierTypeCollectionForCatalogSearchTest()
        {
            //Arrange
            var request = new SearchRequest
            {
                UserId = 114754,
                AlertSearch = new AlertSearch
                {
                    ExecutionMode = AwarenessExecutionMode.New,
                    AlertId = 9445
                }
            };
            _mockAlertRepository.Setup(x => x.GetAlertDetailWithAccessData(It.IsAny<int>(), It.IsAny<int>())).Returns(GetDossierSearchAlertData());
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(new AppUserDTO
            {
                CompID = 2
            });
            _mockAppUserRepository.Setup(x => x.GetCompanyNameByUser(It.IsAny<int>())).Returns("Test Company");
            _mockAlertRepository.Setup(x => x.GetPreSelectionProfileForAlert(It.IsAny<List<int>>())).Returns(null as DataSet);
            _mockTextSearcher.Setup(x => x.Search(It.IsAny<SearchRequest>())).Returns(ResultTestDataForDossierAlert());
            _mockUserPreferencesRepository.Setup(x => x.GetShowSuggestionPreference(It.IsAny<int>())).Returns(false);
            _mockDossierRepository.Setup(x => x.GetDossierType(It.IsAny<long>())).Returns(DossierType.Collection);
            _mockAlertExecutorHelper.Setup(x => x.GetDossierInformation(It.IsAny<SearchRequest>(), It.IsAny<Alert>())).Returns(GetDossierInformation());

            //Act
            var actual = _target.Execute(request);

            //Assert
            Assert.AreEqual(2, actual.Count);
            Assert.AreEqual(2, actual.Documents.Count);
            Assert.AreEqual(2, actual.NavigationGroups.Count);
            Assert.AreEqual("recht", request.SearchText);
            Assert.AreEqual(3, request.Filters.Count);
            Assert.AreEqual(0, request.ExcludedFilters.Count);
            Assert.AreEqual(SearchType.Collection, request.SearchType);
            Assert.AreEqual(true, request.SearchOption.PreventGrouping);
            Assert.AreEqual(true, request.SearchOption.PreventScenarioSearch);
            Assert.IsNotNull(actual.AlertDetail);
            Assert.AreEqual("Dossier search alert", actual.AlertDetail.Name);
            Assert.AreEqual("Test remark", actual.AlertDetail.Note);
            Assert.AreEqual("recht", actual.AlertDetail.SearchText);
            Assert.AreEqual(null, actual.AlertDetail.AuthorText);
            Assert.AreEqual(null, actual.AlertDetail.NotText);
            Assert.AreEqual(null, actual.AlertDetail.TitleText);
        }

        /// <summary>
        /// Scenario: Test "GetMinimumDate".
        /// Expectation: Result should be 13-4-2020. 
        ///</summary>
        [TestMethod]
        public void GetMinimumDateTest()
        {
            //Arrange
            var currentDate = new DateTime(2020, 4, 23);
            const int dateLimit = 10;

            //Act
            var actual = AlertExecutor.GetMinimumDate(currentDate, dateLimit);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(13, actual.Value.Day);
            Assert.AreEqual(4, actual.Value.Month);
            Assert.AreEqual(2020, actual.Value.Year);
        }

        /// <summary>
        /// Scenario: Test "GetMinimumDate".
        /// Expectation: Result should be null. 
        ///</summary>
        [TestMethod]
        public void GetMinimumDateWithZeroLimitTest()
        {
            //Arrange
            var currentDate = new DateTime(2020, 4, 23);
            const int dateLimit = 0;

            //Act
            var actual = AlertExecutor.GetMinimumDate(currentDate, dateLimit);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test "GetLatestDate".
        /// Expectation: Result should be same as dateCreatedOrModified. 
        ///</summary>
        [TestMethod]
        public void GetLatestDateTest()
        {
            //Arrange
            var dateCreatedOrModified = new DateTime(2020, 4, 23);
            DateTime? minimumDate = new DateTime(2020, 3, 23);

            //Act
            var actual = AlertExecutor.GetLatestDate(dateCreatedOrModified, minimumDate);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(dateCreatedOrModified, actual.Value);
        }

        /// <summary>
        /// Scenario: Test "GetLatestDate" with old create date.
        /// Expectation: Result should be same as minimumDate. 
        ///</summary>
        [TestMethod]
        public void GetLatestDateWithOldCreateDateTest()
        {
            //Arrange
            var dateCreatedOrModified = new DateTime(2019, 4, 23);
            DateTime? minimumDate = new DateTime(2020, 3, 23);

            //Act
            var actual = AlertExecutor.GetLatestDate(dateCreatedOrModified, minimumDate);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(minimumDate, actual.Value);
        }

        /// <summary>
        /// Scenario: Test "GetLatestDate" with null minimum date.
        /// Expectation: Result should be same as dateCreatedOrModified. 
        ///</summary>
        [TestMethod]
        public void GetLatestDateWithNullMinimumDateTest()
        {
            //Arrange
            var dateCreatedOrModified = new DateTime(2019, 4, 23);

            //Act
            var actual = AlertExecutor.GetLatestDate(dateCreatedOrModified, null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(dateCreatedOrModified, actual.Value);
        }

        /// <summary>
        /// Scenario: Test "GetLatestDate" with create date (min value).
        /// Expectation: Result should be same as minimumDate. 
        ///</summary>
        [TestMethod]
        public void GetLatestDateWithCreateDateMinValueTest()
        {
            //Arrange
            var dateCreatedOrModified = DateTime.MinValue;
            DateTime? minimumDate = new DateTime(2020, 3, 23);

            //Act
            var actual = AlertExecutor.GetLatestDate(dateCreatedOrModified, minimumDate);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(minimumDate, actual.Value);
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the basic search alert data.
        /// </summary>
        /// <returns>Returns alert data</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        private static DataSet GetBasicSearchAlertData()
        {
            var data = new DataSet { Locale = CultureInfo.InvariantCulture };
            var table = GetAlertStructure();
            var row = table.NewRow();
            row["ID"] = 9445;
            row["UserID"] = 11109;
            row["Name"] = "NSP - NJ - Exclude + Filters";
            row["Remarks"] = "Test remark";
            row["SearchType"] = SearchType.Basic;
            row["SaveDate"] = new DateTime(2017, 4, 24, 11, 27, 43);
            row["SearchInfo"] = "<all><searchtext><![CDATA[nj]]></searchtext><SortBy>RELEVANCE_DESC</SortBy><BreadCrumb><![CDATA[Alle resultaten > Nederland/Rechtspraak > Tijdschriften > 2010-heden]]></BreadCrumb></all>";
            row["FilterQueries"] = "<filterqueries><query><fq><![CDATA[Jurisdiction_HF:1|010_Nederland|010_Rechtspraak]]></fq></query><query><fq><![CDATA[PublicationYearGroup:2010-heden]]></fq></query><query><fq><![CDATA[Source_HF:0|200_Tijdschriften]]></fq></query><query><nofq><![CDATA[Source:NJ]]></nofq></query></filterqueries>";
            row["IsExternalPreSelectionProfileUsed"] = false;
            row["SiteID"] = 1;
            row["Frequency"] = "D";
            row["LastSearchDate"] = new DateTime(2017, 4, 24, 11, 27, 43);
            table.Rows.Add(row);
            data.Tables.Add(table);
            return data;
        }

        /// <summary>
        /// Gets the advance search alert data.
        /// </summary>
        /// <returns>Returns alert data</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        private static DataSet GetAdvanceSearchAlertData()
        {
            var data = new DataSet { Locale = CultureInfo.InvariantCulture };
            var table = GetAlertStructure();
            var row = table.NewRow();
            row["ID"] = 9445;
            row["UserID"] = 11119;
            row["Name"] = "NSP - NJ - Exclude + Filters";
            row["Remarks"] = "Test remark";
            row["SearchType"] = SearchType.Comprehensive;
            row["SaveDate"] = new DateTime(2017, 4, 24, 11, 27, 43);
            row["SearchInfo"] = "<all><ComprehensiveSearch><searchtext><![CDATA[test]]></searchtext><DatumPublicatie>PublicationDate</DatumPublicatie><CSFromDate>14-04-2017</CSFromDate><CSToDate>19-04-2017</CSToDate><Nottext><![CDATA[recht]]></Nottext><TitleText><![CDATA[title]]></TitleText><CSAuthorText><![CDATA[van]]></CSAuthorText><IsExtended>True</IsExtended><SortBy>RELEVANCE_DESC</SortBy><CSToDateChecked>1</CSToDateChecked><IsBooleanWildCard>true</IsBooleanWildCard><CSBreadcrumb><![CDATA[[{\"Filters\":[\"Source:NJ\",\"Jurisdiction_HF:1|010_Nederland|010_Rechtspraak\"]}]]]></CSBreadcrumb></ComprehensiveSearch></all>";
            row["FilterQueries"] = "<filterqueries></filterqueries>";
            row["IsExternalPreSelectionProfileUsed"] = true;
            row["PastPreselectionprofileData"] = "<PastProfiles><PreselectionProfileData><MetaFilterData><![CDATA[[{\"Filters\":[\"Jurisdiction_HF:2|010_Nederland|010_Rechtspraak|250_Cassatie\"]},{\"Filters\":[\"IssuingInstitution_HF:1|001_Centrale Nederlandse rechtscolleges|010_Hoge Raad$$1|001_Centrale Nederlandse rechtscolleges|011_Raad van State\"]}]]]></MetaFilterData><TextFilterData><![CDATA[{\"1\":{\"SearchText\":\"wet\",\"NotText\":\"\",\"ThesaurusOption\":\"MET_THESAURUS\",\"IsExtendedSearch\":false}}]]></TextFilterData></PreselectionProfileData></PastProfiles>";
            row["SiteID"] = 1;
            row["Frequency"] = "D";
            row["LastSearchDate"] = new DateTime(2017, 4, 24, 11, 27, 43);
            table.Rows.Add(row);
            data.Tables.Add(table);
            return data;
        }

        /// <summary>
        /// Gets the parliament history search with law history special feature alert data.
        /// </summary>
        /// <returns>Returns alert data</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        private static DataSet GetParliamentHistorySearchWithLawHistorySpecialFeatureAlertData()
        {
            var data = new DataSet { Locale = CultureInfo.InvariantCulture };
            var table = GetAlertStructure();
            var row = table.NewRow();
            row["ID"] = 9445;
            row["UserID"] = 11119;
            row["Name"] = "PH Alert";
            row["Remarks"] = "Test remark";
            row["SearchType"] = SearchType.ParliamentHistory;
            row["SaveDate"] = new DateTime(2017, 4, 24, 11, 27, 43);
            row["SearchInfo"] = "<all><SearchText>test</SearchText><PHSearch><![CDATA[Auteurswet]]></PHSearch><DocID>20674215</DocID><SpecialFeatureName>LAW_HISTORY</SpecialFeatureName><BreadCrumb><![CDATA[Alle resultaten > Geschiedenis]]></BreadCrumb></all>";
            row["SiteID"] = 1;
            row["Frequency"] = "D";
            row["LastSearchDate"] = new DateTime(2017, 4, 24, 11, 27, 43);
            table.Rows.Add(row);
            data.Tables.Add(table);
            return data;
        }

        /// <summary>
        /// Gets the parliament history search with all special features alert data.
        /// </summary>
        /// <returns>Returns alert data</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        private static DataSet GetParliamentHistorySearchWithAllSpecialFeaturesAlertData()
        {
            var data = new DataSet { Locale = CultureInfo.InvariantCulture };
            var table = GetAlertStructure();
            var row = table.NewRow();
            row["ID"] = 9445;
            row["UserID"] = 11119;
            row["Name"] = "PH Alert";
            row["Remarks"] = "Test remark";
            row["SearchType"] = SearchType.ParliamentHistory;
            row["SaveDate"] = new DateTime(2017, 4, 24, 11, 27, 43);
            row["SearchInfo"] = "<all><SearchText>test</SearchText><PHSearch><![CDATA[Auteurswet]]></PHSearch><DocID>20674215</DocID><BreadCrumb><![CDATA[Alle resultaten > Geschiedenis]]></BreadCrumb></all>";
            row["SiteID"] = 1;
            row["Frequency"] = "D";
            row["LastSearchDate"] = new DateTime(2017, 4, 24, 11, 27, 43);
            table.Rows.Add(row);
            data.Tables.Add(table);
            return data;
        }

        /// <summary>
        /// Gets the source search alert data.
        /// </summary>
        /// <returns>Return alert data which related to source search.</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        private static DataSet GetCurrentContentAlertData()
        {
            var data = new DataSet { Locale = CultureInfo.InvariantCulture };
            var table = GetAlertStructure();
            var row = table.NewRow();
            row["ID"] = 9445;
            row["UserID"] = 11119;
            row["Name"] = "NSP - NJ and NJF - Exclude + Filters";
            row["Remarks"] = "Test remark";
            row["SearchType"] = SearchType.CurrentContent;
            row["SaveDate"] = new DateTime(2018, 1, 24, 11, 27, 43);
            row["SearchInfo"] = "<all><PublicationId>1,5</PublicationId><SelectedCC>NJ - Nederlandse Jurisprudentie (2007/09)|NJF - NJ Feitenrechtspraak (2007/09)</SelectedCC><IsExtended>False</IsExtended><IsFPChanged>False</IsFPChanged><SortBy>pubdatedesc</SortBy></all>";
            row["FilterQueries"] = "<filterqueries></filterqueries>";
            row["IsExternalPreSelectionProfileUsed"] = false;
            row["SiteID"] = 1;
            row["Frequency"] = "D";
            row["LastSearchDate"] = new DateTime(2018, 1, 24, 11, 27, 43);
            table.Rows.Add(row);
            data.Tables.Add(table);
            return data;
        }

        /// <summary>
        /// Gets the source search alert data.
        /// </summary>
        /// <returns>Return alert data which related to source search.</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        private static DataSet GetSourceSearchAlertData()
        {
            var data = new DataSet { Locale = CultureInfo.InvariantCulture };
            var table = GetAlertStructure();
            var row = table.NewRow();
            row["ID"] = 9445;
            row["UserID"] = 11119;
            row["Name"] = "NSP - NJ - Exclude + Filters";
            row["Remarks"] = "Test remark";
            row["SearchType"] = SearchType.DocumentBrowserWithBron;
            row["SaveDate"] = new DateTime(2018, 1, 24, 11, 27, 43);
            row["SearchInfo"] = "<all><PBSelectedNodes><![CDATA[1,8,5|100,3|113_561,110_481,1A2,G-101,-101,null]]></PBSelectedNodes><PBBron><![CDATA[ñNJñVNñ]]></PBBron></all>";
            row["FilterQueries"] = "<filterqueries></filterqueries>";
            row["IsExternalPreSelectionProfileUsed"] = true;
            row["SiteID"] = 1;
            row["Frequency"] = "D";
            row["LastSearchDate"] = new DateTime(2018, 1, 24, 11, 27, 43);
            table.Rows.Add(row);
            data.Tables.Add(table);
            return data;
        }

        /// <summary>
        /// Gets the alert structure.
        /// </summary>
        /// <returns>Returns alert data structure</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        private static DataTable GetAlertStructure()
        {
            var table = new DataTable { Locale = CultureInfo.InvariantCulture };
            table.Columns.Add("ID", typeof(int));
            table.Columns.Add("UserID", typeof(int));
            table.Columns.Add("Name", typeof(string));
            table.Columns.Add("Remarks", typeof(string));
            table.Columns.Add("SearchType", typeof(string));
            table.Columns.Add("SaveDate", typeof(DateTime));
            table.Columns.Add("SearchInfo", typeof(string));
            table.Columns.Add("FilterQueries", typeof(string));
            table.Columns.Add("PastPreselectionprofileData", typeof(string));
            table.Columns.Add("IsExternalPreSelectionProfileUsed", typeof(bool));
            table.Columns.Add("SiteID", typeof(int));
            table.Columns.Add("Frequency", typeof(string));
            table.Columns.Add("LastSearchDate", typeof(DateTime));
            table.Columns.Add("CriteriaModifiedOn", typeof(DateTime));
            return table.Clone();
        }

        /// <summary>
        /// Gets the custom filter data.
        /// </summary>
        /// <returns>Returns custom filter data</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        private static DataSet GetCustomFilterData()
        {
            var data = new DataSet { Locale = CultureInfo.InvariantCulture };
            var table = new DataTable { Locale = CultureInfo.InvariantCulture };
            table.Columns.Add("AlertID", typeof(int));
            table.Columns.Add("AlertOwnerID", typeof(int));
            table.Columns.Add("PreSelectionProfileID", typeof(int));
            table.Columns.Add("ProfileOwnerID", typeof(int));
            table.Columns.Add("SharingType", typeof(int));
            var row = table.NewRow();
            row["AlertID"] = 9445;
            row["AlertOwnerID"] = 11109;
            row["PreSelectionProfileID"] = 159;
            row["ProfileOwnerID"] = 11109;
            row["SharingType"] = 2501;
            table.Rows.Add(row);
            data.Tables.Add(table);
            return data;
        }

        /// <summary>
        /// Selectors the solr response data.
        /// </summary>
        /// <returns>Returns solr response data</returns>
        private static SolrResult SelectorSolrResponseData()
        {
            var result = new SolrResult
            {
                NumberFound = 2,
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
                            new DocumentField(SearchIndex.Source, new[] {"Rechtspraak.nl"}),
                            new DocumentField(SearchIndex.Timestamp, new DateTime(2015, 4, 2, 20, 27, 43), typeof (DateTime?)),
                            new DocumentField(SearchIndex.DocumentVisibility, new[] {ResultDocumentType.Default})
                        }
                    },
                    new SolrDocument
                    {
                        Fields = new List<DocumentField>
                        {
                            new DocumentField(SearchIndex.Id, "13651982"),
                            new DocumentField(SearchIndex.Source, new[] {"JOR"}),
                            new DocumentField(SearchIndex.Timestamp, new DateTime(2016, 6, 12, 8, 27, 43), typeof (DateTime?)),
                            new DocumentField(SearchIndex.DocumentVisibility, new[] {ResultDocumentType.Default})
                        }
                    }
                }
            };
            return result;
        }

        /// <summary>
        /// Gets the alert information.
        /// </summary>
        /// <returns>
        /// Returns alert data
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        private static DataSet GetAlertInfo()
        {
            var data = new DataSet { Locale = CultureInfo.InvariantCulture };
            var table = GetAlertStructure();
            var row = table.NewRow();
            row["ID"] = 1;
            row["UserID"] = 1;
            row["Name"] = "NSP - NJ - Exclude + Filters";
            row["Remarks"] = "Test remark";
            row["SearchType"] = SearchType.Basic;
            row["SaveDate"] = new DateTime(2018, 02, 20, 00, 00, 00);
            row["SearchInfo"] = "<all><searchtext><![CDATA[*]]></searchtext><SortBy>score</SortBy></all>";
            row["FilterQueries"] = "<filterqueries><query><fq><![CDATA[Jurisdiction_HF:1|010_Nederland|010_Rechtspraak]]></fq></query></filterqueries>";
            row["IsExternalPreSelectionProfileUsed"] = false;
            row["SiteID"] = 1;
            row["Frequency"] = "D";
            row["LastSearchDate"] = DBNull.Value;
            table.Rows.Add(row);
            data.Tables.Add(table);
            return data;
        }

        /// <summary>
        /// Selectors the solr publication date filter response data.
        /// </summary>
        /// <returns>
        /// Returns Solr result
        /// </returns>
        private static SolrResult SelectorSolrPublicationDateFilterResponseData()
        {
            var result = new SolrResult
            {
                NumberFound = 2,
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
                            new DocumentField(SearchIndex.Source, new[] {"Rechtspraak.nl"}),
                            new DocumentField(SearchIndex.Timestamp, new DateTime(2018, 02, 22, 00, 00, 00), typeof (DateTime?))
                        }
                    },
                    new SolrDocument
                    {
                        Fields = new List<DocumentField>
                        {
                            new DocumentField(SearchIndex.Id, "13651982"),
                            new DocumentField(SearchIndex.Source, new[] {"JOR"}),
                            new DocumentField(SearchIndex.Timestamp, new DateTime(2018, 02, 23, 00, 00, 00), typeof (DateTime?))
                        }
                    }
                }
            };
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
                DisplayCode = "NJ"
            },
            new SourceItem
            {
                Id = 8,
                Title = "Vakstudie Nieuws (VN)",
                DisplayCode = "VN"
            },
            new SourceItem
            {
                Id = 100,
                Title = "Rechtspraak.nl",
                DisplayCode = "Rechtspraak.nl"
            },
            new SourceItem
            {
                Id = 481,
                Title = "Asser (ad) Algemeen deel*",
                DisplayCode = "Asser (ad) Algemeen deel*"
            },
            new SourceItem
            {
                Id = 561,
                Title = "Fisc.VST - Algemeen deel",
                DisplayCode = "Fisc.VST - Algemeen deel"
            }
        };

        /// <summary>
        /// Gets the dossier search alert data.
        /// </summary>
        /// <returns>Returns alert data</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        private static DataSet GetDossierSearchAlertData()
        {
            var data = new DataSet { Locale = CultureInfo.InvariantCulture };
            var table = GetAlertStructure();
            var row = table.NewRow();
            row["ID"] = 9445;
            row["UserID"] = 11109;
            row["Name"] = "Dossier search alert";
            row["Remarks"] = "Test remark";
            row["SearchType"] = "Dossiers";
            row["SaveDate"] = new DateTime(2017, 4, 24, 11, 27, 43);
            row["SearchInfo"] = "<all><SearchText>recht</SearchText><DossierID>4935</DossierID><ClickedTagIDs>789</ClickedTagIDs><ExcludedTagIDs>741</ExcludedTagIDs><BreadCrumb><![CDATA[Alle dossiers > Alert 29 > Nederland/Rechtspraak]]></BreadCrumb></all>";
            row["FilterQueries"] = "<filterqueries><query><fq><![CDATA[Jurisdiction_HF:1|010_Nederland|010_Rechtspraak]]></fq></query><query><fq><![CDATA[PublicationYearGroup:2010-heden]]></fq></query><query><fq><![CDATA[Source_HF:0|200_Tijdschriften]]></fq></query></filterqueries>";
            row["IsExternalPreSelectionProfileUsed"] = false;
            row["SiteID"] = 1;
            row["Frequency"] = "D";
            row["LastSearchDate"] = new DateTime(2017, 4, 24, 11, 27, 43);
            table.Rows.Add(row);
            data.Tables.Add(table);
            return data;
        }


        /// <summary>
        /// Gets the dossier documents.
        /// </summary>
        /// <value>
        /// The dossier documents.
        /// </value>
        private static ICollection<DossierDocument> DossierDocuments => new List<DossierDocument>
        {
            new DossierDocument {DocumentId = "14340721", SortingPriority = 17},
            new DossierDocument {DocumentId = "13651982", SortingPriority = 18},
            new DossierDocument {DocumentId = "13745137", SortingPriority = 19},
            new DossierDocument {DocumentId = "17897224", SortingPriority = 20}
        };

        /// <summary>
        /// Gets the documents having attach notes.
        /// </summary>
        /// <value>
        /// The documents having attach notes.
        /// </value>
        private static ICollection<DossierDocument> DocumentsHavingAttachNotes => new List<DossierDocument>
        {
            new DossierDocument {DocumentId = "14340721", SortingPriority = 17},
            new DossierDocument {DocumentId = "13651982", SortingPriority = 18},
            new DossierDocument {DocumentId = "13745137", SortingPriority = 19},
        };

        /// <summary>
        /// Selectors the solr response data for dossier search.
        /// </summary>
        /// <returns>Returns solr response data</returns>
        private static SolrResult SelectorSolrResponseDataForDossierSearch()
        {
            var result = new SolrResult
            {
                NumberFound = 2,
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
                            new DocumentField(SearchIndex.Source, new[] {"Rechtspraak.nl"}),
                            new DocumentField(SearchIndex.Timestamp, new DateTime(2015, 4, 2, 20, 27, 43), typeof (DateTime?)),
                            new DocumentField(SearchIndex.DocumentVisibility, new[] {ResultDocumentType.Default})
                        }
                    },
                    new SolrDocument
                    {
                        Fields = new List<DocumentField>
                        {
                            new DocumentField(SearchIndex.Id, "13651982"),
                            new DocumentField(SearchIndex.Source, new[] {"13651982"}),
                            new DocumentField(SearchIndex.Timestamp, new DateTime(2016, 6, 12, 8, 27, 43), typeof (DateTime?)),
                            new DocumentField(SearchIndex.DocumentVisibility, new[] {ResultDocumentType.Default})
                        }
                    },
                    new SolrDocument
                    {
                        Fields = new List<DocumentField>
                        {
                            new DocumentField(SearchIndex.Id, "13745137"),
                            new DocumentField(SearchIndex.Source, new[] {"13745137"}),
                            new DocumentField(SearchIndex.Timestamp, new DateTime(2016, 6, 12, 8, 27, 43), typeof (DateTime?)),
                            new DocumentField(SearchIndex.DocumentVisibility, new[] {ResultDocumentType.Default})
                        }
                    }
                }
            };
            return result;
        }

        /// <summary>
        /// Results the test data for dossier alert.
        /// </summary>
        /// <returns>Returns solr result.</returns>
        public static SolrResult ResultTestDataForDossierAlert()
        {
            var result = new SolrResult
            {
                NumberFound = 2,
                Header = new ResponseHeader
                {
                    QueryTime = 100
                },
                Documents = GetDocumentsForDossierTypeAlert(),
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
                }
            };
            return result;
        }

        /// <summary>
        /// Gets the documents.
        /// </summary>
        /// <returns>Returns documents</returns>
        private static List<SolrDocument> GetDocumentsForDossierTypeAlert()
        {
            return new List<SolrDocument>
                {
                    new SolrDocument
                        {
                            Fields = new List<DocumentField>
                                {
                                    new DocumentField(SearchIndex.Id, "14340721"),
                                    new DocumentField(SearchIndex.Url, "http://deeplink.rechtspraak.nl/uitspraak?id=ECLI:NL:RBGEL:2016:3037"),
                                    new DocumentField(SearchIndex.DateAdd, DateTime.SpecifyKind(new DateTime(2016, 06, 07, 00, 00, 00), DateTimeKind.Utc), typeof(DateTime?)),
                                    new DocumentField(SearchIndex.DocumentVisibility, new[] {DocumentVisibility.Default}),
                                    new DocumentField(SearchIndex.JurisdictionHf, new[] {"0|010_Nederland", "1|010_Nederland|010_Rechtspraak"}),
                                    new DocumentField(SearchIndex.Publisher, "Diversen"),
                                    new DocumentField(SearchIndex.Source, new[] {"Rechtspraak.nl"}),
                                    new DocumentField(SearchIndex.LawArea, new[] {"Strafrecht/Strafvordering"}),
                                    new DocumentField(SearchIndex.DateEnactment, DateTime.SpecifyKind(new DateTime(2016, 05, 31, 00, 00, 00), DateTimeKind.Utc), typeof(DateTime?)),
                                    new DocumentField(SearchIndex.DatePublication, DateTime.SpecifyKind(new DateTime(2016, 06, 07, 00, 00, 00), DateTimeKind.Utc), typeof(DateTime?)),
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
                                    new DocumentField(SearchIndex.DateAdd, DateTime.SpecifyKind(new DateTime(2016, 02, 29, 00, 00, 00), DateTimeKind.Utc), typeof(DateTime?)),
                                    new DocumentField(SearchIndex.DocumentVisibility, new[] {DocumentVisibility.Default}),
                                    new DocumentField(SearchIndex.JurisdictionHf, new[] {"0|010_Nederland", "1|010_Nederland|010_Rechtspraak"}),
                                    new DocumentField(SearchIndex.Publisher, "SDU"),
                                    new DocumentField(SearchIndex.IssuingInstitution, "Gerechtshof Amsterdam"),
                                    new DocumentField(SearchIndex.Source, new[] {"JOR"}),
                                    new DocumentField(SearchIndex.LawArea, new[] {"Ondernemingsrecht (BW 2)"}),
                                    new DocumentField(SearchIndex.DatePublication, DateTime.SpecifyKind(new DateTime(2012, 01, 01, 00, 00, 00), DateTimeKind.Utc), typeof(DateTime?)),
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
                };
        }

        /// <summary>
        /// Gets the special feature search data.
        /// </summary>
        /// <returns>Returns special feature search data.</returns>
        private static SpecialFeatureSearchData GetSpecialFeatureSearchData()
        {
            var data = new SpecialFeatureSearchData
            {
                DocumentId = "3342342",
                CurrentSpecialFeatureLink = SpecialFeatureLinkGenerator.Get(SpecialFeatureLinkType.LawHistory, DocumentLinkDisplayType.All, CultureCode.DutchNetherlands),
                DocumentUrl = "documents/3342342?srcfrm=PHResults",
                ShowParliamentDossierNumberNavigation = true,
                ShowParliamentSummaryLink = true,
                ShowLawLink = false,
                ParliamentSummaryLinkLabel = "Overzicht",
                DocumentTitle = "Grondwet"
            };
            data.SpecialFeatureLinks.AddRange(new List<SpecialFeatureLink>
            {
                SpecialFeatureLinkGenerator.Get(SpecialFeatureLinkType.LawHistory, DocumentLinkDisplayType.All, CultureCode.DutchNetherlands),
                SpecialFeatureLinkGenerator.Get(SpecialFeatureLinkType.Ecli, DocumentLinkDisplayType.All, CultureCode.DutchNetherlands)
            });
            data.CurrentSpecialFeatureLink.FilterQuery = "{!simple qf=ParlDossierNumber v=\"27920 32040\"} OR {!simple qf=SearchNumbers v=\"STCRT/2002/000228 STCRT/2000/00129\"}";
            data.Query = new SolrQuery(data.CurrentSpecialFeatureLink.FilterQuery);
            return data;
        }

        /// <summary>
        /// Gets the special feature search data.
        /// </summary>
        /// <returns>Returns special feature search data when user had remove special feature breadcrumb.</returns>
        private static SpecialFeatureSearchData GetSpecialFeatureSearchDataWhenUserHadRemovedSpecialFeatureBreadcrumb()
        {
            var data = new SpecialFeatureSearchData
            {
                DocumentId = "3342342",
                CurrentSpecialFeatureLink = null,
                DocumentUrl = "documents/3342342?srcfrm=PHResults",
                ShowParliamentDossierNumberNavigation = true,
                ShowParliamentSummaryLink = true,
                ShowLawLink = false,
                ParliamentSummaryLinkLabel = "Overzicht",
                DocumentTitle = "Grondwet"
            };
            data.SpecialFeatureLinks.AddRange(new List<SpecialFeatureLink>
            {
                SpecialFeatureLinkGenerator.Get(SpecialFeatureLinkType.LawHistory, DocumentLinkDisplayType.All, CultureCode.DutchNetherlands),
                SpecialFeatureLinkGenerator.Get(SpecialFeatureLinkType.Ecli, DocumentLinkDisplayType.All, CultureCode.DutchNetherlands)
            });
            data.SpecialFeatureLinks.First().FilterQuery = "{!simple qf=ParlDossierNumber v=\"27920 32040\"} OR {!simple qf=SearchNumbers v=\"STCRT/2002/000228 STCRT/2000/00129\"}";
            data.SpecialFeatureLinks.Last().FilterQuery = "SearchNumbers:ECLI\\:NL\\:CRVB\\:2016\\:4969";
            data.Query = new SolrMultipleCriteriaQuery(new List<ISolrQuery> { new SolrQuery(data.SpecialFeatureLinks.First().FilterQuery), new SolrQuery(data.SpecialFeatureLinks.Last().FilterQuery) }, QueryOperator.Or);
            return data;
        }

        /// <summary>
        /// Gets or sets the tag navigation.
        /// </summary>
        /// <value>
        /// The tag navigation.
        /// </value>
        private static NavigationGroup TagNavigation => new NavigationGroup
        {
            DisplayText = CustomNavigations.DossierTags,
            Field = CustomNavigations.DossierTags,
            SortingPriority = -1,
            NavigationItems = new List<NavigationItem>
                    {
                        new NavigationItem
                        {
                            DisplayText = "Tag1", Count = 2, SortingPriority = 1, Value = "789"
                        },
                        new NavigationItem
                        {
                            DisplayText = "Tag2", Count = 1, SortingPriority = 2, Value = "790"
                        }
                    }
        };

        /// <summary>
        /// Gets the dossier information.
        /// </summary>
        /// <returns>
        /// Returns Dossier information
        /// </returns>
        private static DossierInformation GetDossierInformation()
        {
            var dossierInformation = new DossierInformation();
            dossierInformation.Documents.AddRange(DossierDocuments);
            dossierInformation.DocumentHavingAttachedNotes.AddRange(DocumentsHavingAttachNotes);
            return dossierInformation;
        }

        #endregion
    }
}