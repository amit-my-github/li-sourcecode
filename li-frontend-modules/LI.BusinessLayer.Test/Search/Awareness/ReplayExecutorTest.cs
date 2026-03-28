using LI.BusinessLayer.Awareness;
using LI.BusinessLayer.Dossier;
using LI.BusinessLayer.Logging.Data;
using LI.BusinessLayer.PersonalHomepage;
using LI.BusinessLayer.Search;
using LI.BusinessLayer.Search.Awareness;
using LI.BusinessLayer.Search.Data;
using LI.BusinessLayer.Search.Dossier;
using LI.BusinessLayer.Search.Navigation;
using LI.BusinessLayer.Search.Source;
using LI.BusinessLayer.Search.SpecialFeature;
using LI.BusinessLayer.Search.TextSearch;
using LI.BusinessLayer.SubSite;
using LI.BusinessLayer.Test.Search.Dossier;
using LI.BusinessLayer.Test.Search.TextSearch;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Common.Enums;
using LI.Core.Extensions;
using LI.Core.Search.Navigation;
using LI.Core.Solr.Field;
using LI.Data.Entity;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Awareness;
using LI.Data.Repository.Company;
using LI.Data.Repository.Dossier;
using LI.Data.Repository.Publisher;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.Awareness;
using LI.Model.BusinessModel.Search;
using LI.Model.BusinessModel.Search.SourceSearch;
using LI.Model.BusinessModel.SearchV2;
using LI.SolrClient.Extensions;
using LI.SolrClient.Query;
using LI.SolrClient.Search.Facet;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using ILogger = LI.BusinessLayer.Logging.ILogger;
using SearchRequest = LI.Model.BusinessModel.SearchV2.SearchRequest;

namespace LI.BusinessLayer.Test.Search.Awareness
{
    /// <summary>
    /// Replay executor test class
    /// </summary>
    /// <seealso cref="TestBase" />
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
    [TestClass]
    public class ReplayExecutorTest : TestBase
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
        /// The mock alert replay
        /// </summary>
        private Mock<IAlertReplay> _mockAlertReplay;

        /// <summary>
        /// The mock alert authorization
        /// </summary>
        private Mock<IAlertAuthorization> _mockAlertAuthorization;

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
        /// The mock dossier authorization
        /// </summary>
        private Mock<IDossierAuthorization> _mockDossierAuthorization;

        /// <summary>
        /// The mock document searcher
        /// </summary>
        private Mock<IDocumentSearcher> _mockDocumentSearcher;

        /// <summary>
        /// The mock dossier information provider
        /// </summary>
        private Mock<IDossierInformationProvider> _mockDossierInformationProvider;

        /// <summary>
        /// The mock dossier document parser
        /// </summary>
        private Mock<IDossierDocumentParser> _mockDossierDocumentParser;

        /// <summary>
        /// The mock dossier tag navigation provider
        /// </summary>
        private Mock<IDossierTagNavigationProvider> _mockDossierTagNavigationProvider;

        /// <summary>
        /// The mock application usage logger
        /// </summary>
        private Mock<ILogger> _mockApplicationUsageLogger;

        /// <summary>
        /// The mock sub site information
        /// </summary>
        private Mock<ISubSiteInformation> _mockSubSiteInformation;

        /// <summary>
        /// The mock special feature provider
        /// </summary>
        private Mock<ISpecialFeatureProvider> _mockSpecialFeatureProvider;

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
            _mockAppUserRepository = new Mock<IAppUserRepository>();
            _mockAlertReplay = new Mock<IAlertReplay>();
            _mockAlertAuthorization = new Mock<IAlertAuthorization>();
            _mockAwarenessWidgetManager = new Mock<IAwarenessWidgetManager>();
            _mockAlertRepository = new Mock<IAlertRepository>();
            _mockSharedAlertRepository = new Mock<ISharedAlertRepository>();
            _mockUserPreferencesRepository = new Mock<IUserPreferencesRepository>();
            _mockAppUserRoleRepository = new Mock<IAppUserRoleRepository>();
            _mockAwarenessSentRepository = new Mock<IAwarenessSentRepository>();
            _mockSourceInformationProvider = new Mock<ISourceInformationProvider>();
            _mockPublicationTitlesRepository = new Mock<IPublicationTitlesRepository>();
            _mockDossierRepository = new Mock<IDossierRepository>();
            _mockDossierAuthorization = new Mock<IDossierAuthorization>();
            _mockDocumentSearcher = new Mock<IDocumentSearcher>();
            _mockDossierInformationProvider = new Mock<IDossierInformationProvider>();
            _mockDossierDocumentParser = new Mock<IDossierDocumentParser>();
            _mockDossierTagNavigationProvider = new Mock<IDossierTagNavigationProvider>();
            _mockApplicationUsageLogger = new Mock<ILogger>();
            _mockSubSiteInformation = new Mock<ISubSiteInformation>();
            _mockSpecialFeatureProvider = new Mock<ISpecialFeatureProvider>();
            _mockEcliPrimaryDocumentFinder = new Mock<IEcliPrimaryDocumentFinder>();
            _mockBookLicenseRepository = new Mock<IBookLicenseRepository>();
            _mockCompanyAccessRepository = new Mock<ICompanyAccessRepository>();
            _mockUserLevelAccessRepository = new Mock<IUserLevelAccessRepository>();
            _alertExecutorUnitOfWork = new AlertExecutorUnitOfWork(_mockAlertRepository.Object, _mockAppUserRepository.Object, _mockSharedAlertRepository.Object, _mockUserPreferencesRepository.Object, _mockAppUserRoleRepository.Object, _mockAwarenessSentRepository.Object, _mockPublicationTitlesRepository.Object, _mockDossierRepository.Object, _mockBookLicenseRepository.Object, _mockCompanyAccessRepository.Object, _mockUserLevelAccessRepository.Object);
            _target = new ReplayExecutor(subSiteCode, _mockTextSearcher.Object, new SolrDocumentParser(subSiteCode, _mockSpecialFeatureProvider.Object, _mockEcliPrimaryDocumentFinder.Object), new NavigationParser(subSiteCode, _mockAppUserRepository.Object), _mockAlertReplay.Object, _mockAwarenessWidgetManager.Object, _mockAlertAuthorization.Object, _alertExecutorUnitOfWork, _mockSourceInformationProvider.Object, _mockDossierAuthorization.Object, _mockDocumentSearcher.Object, _mockDossierInformationProvider.Object, _mockDossierDocumentParser.Object, _mockDossierTagNavigationProvider.Object, _mockApplicationUsageLogger.Object, _mockSubSiteInformation.Object)
            {
                UiCultureCode = CultureCode.DutchNetherlands
            };
            _mockTextSearcher.SetupGet(x => x.Filters).Returns(new List<ISolrQuery>());
            _mockTextSearcher.SetupGet(x => x.Fields).Returns(new List<string>());
            _mockTextSearcher.SetupGet(x => x.ExtraParams).Returns(new List<KeyValuePair<string, string>>());
            _mockTextSearcher.SetupGet(x => x.FacetQueries).Returns(new List<SolrFacetQuery>());
            _mockTextSearcher.SetupGet(x => x.DossierDocuments).Returns(new List<DossierDocument>());
            _mockTextSearcher.SetupGet(x => x.DocumentHavingAttachedNotes).Returns(new List<DossierDocument>());
            _mockSourceInformationProvider.SetupGet(x => x.Sources).Returns(new List<string>());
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
        /// Scenario: Test "Execute" method.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void ExecuteTest()
        {
            //Arrange
            var request = new SearchRequest
            {
                UserId = 11109,
                AlertSearch = new AlertSearch
                {
                    ViewId = "e81a85c3-8f4d-462d-8643-501dd6bb7779"
                },
                StartOffset = 0,
                SearchOption = new SearchOption
                {
                    IncludeSearchTypeInUrl = true
                },
                Sort = TextSearchSortOrder.RelevanceDesc
            };
            HomepageAwareness expectedHomepageAwareness = null;
            _mockAlertReplay.Setup(x => x.GetAlertIdByViewId(It.IsAny<string>())).Returns(9445);
            _mockAlertRepository.Setup(x => x.GetAlertDetailForReplay(It.IsAny<int>())).Returns(GetAlertData());
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(new AppUserDTO
            {
                CompID = 4
            });
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(new List<string> { UserRole.LegalIntelligenceAdministrator });
            _mockAppUserRepository.Setup(x => x.GetCompanyNameByUser(It.IsAny<int>())).Returns("Test Company");
            _mockTextSearcher.Setup(x => x.Search(It.IsAny<SearchRequest>())).Returns(TextSearcherTest.ResultTestData());
            _mockAlertAuthorization.Setup(x => x.AuthorizeAlertAccess(It.IsAny<int>(), It.IsAny<List<int>>(), It.IsAny<AlertAuthorizationMode>())).Returns(true);
            _mockUserPreferencesRepository.Setup(x => x.GetShowSuggestionPreference(It.IsAny<int>())).Returns(true);
            _mockAwarenessWidgetManager.Setup(x => x.AddUnpinnedAwareness(It.IsAny<HomepageAwareness>(), It.IsAny<bool>())).Callback((HomepageAwareness homepageAwareness, bool isEditAwarenessOnHomepage) => { expectedHomepageAwareness = homepageAwareness; });
            _mockAlertReplay.Setup(x => x.GetAwarenessDetail(It.IsAny<string>())).Returns(new AlertReplayInfo());
            _mockAlertReplay.Setup(x => x.GetLatestAwarenessBoxDocumentTimeCreated(It.IsAny<string>())).Returns(new DateTime(2017, 4, 20, 11, 27, 43));
            _mockAwarenessSentRepository.Setup(x => x.GetAwarenessSent(It.IsAny<string>())).Returns(new DateTime(2017, 4, 21, 11, 27, 43));
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });
            _mockApplicationUsageLogger.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>())).Verifiable();

            //Act
            var actual = _target.Execute(request);

            //Assert
            Assert.AreEqual(100, actual.Count);
            Assert.AreEqual(3, actual.Documents.Count);
            Assert.AreEqual(4, actual.NavigationGroups.Count);
            Assert.AreEqual(TextSearchSortOrder.RelevanceDesc, request.Sort);
            Assert.AreEqual(0, request.Filters.Count);
            Assert.AreEqual(0, request.ExcludedFilters.Count);
            Assert.AreEqual("basic search", request.SearchType);
            Assert.AreEqual(true, request.SearchOption.PreventGrouping);
            Assert.AreEqual(true, request.SearchOption.PreventScenarioSearch);
            Assert.IsNotNull(actual.AlertDetail);
            Assert.AreEqual("NSP - NJ - Exclude + Filters", actual.AlertDetail.Name);
            Assert.AreEqual("Test remark", actual.AlertDetail.Note);
            Assert.AreEqual("basic search", actual.AlertDetail.SearchType);
            Assert.AreEqual("nj", actual.AlertDetail.SearchText);
            Assert.AreEqual(null, actual.AlertDetail.AuthorText);
            Assert.AreEqual(null, actual.AlertDetail.NotText);
            Assert.AreEqual(null, actual.AlertDetail.TitleText);
            Assert.AreEqual(true, actual.AlertDetail.IsAlertCriteriaChanged);
            Assert.AreEqual(true, actual.AlertDetail.IsSiteChanged);
            Assert.AreEqual("20-4-2017 11:27", actual.AlertDetail.FromDate);
            Assert.AreEqual(new DateTime(2017, 4, 21, 11, 27, 43), actual.AlertDetail.AlertSent);
            Assert.IsNotNull(expectedHomepageAwareness);
            Assert.AreEqual(11109, expectedHomepageAwareness.UserId);
            Assert.AreEqual(9445, expectedHomepageAwareness.AwarenessId);
            _mockApplicationUsageLogger.Verify(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test "Execute" method with paging.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void ExecuteWithPagingTest()
        {
            //Arrange
            var request = new SearchRequest
            {
                UserId = 11109,
                AlertSearch = new AlertSearch
                {
                    ViewId = "e81a85c3-8f4d-462d-8643-501dd6bb7779"
                },
                StartOffset = 20
            };
            HomepageAwareness expectedHomepageAwareness = null;
            _mockAlertReplay.Setup(x => x.GetAlertIdByViewId(It.IsAny<string>())).Returns(9445);
            _mockAlertRepository.Setup(x => x.GetAlertDetailForReplay(It.IsAny<int>())).Returns(GetAlertData());
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(new AppUserDTO
            {
                CompID = 4
            });
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(new List<string> { UserRole.LegalIntelligenceAdministrator });
            _mockAppUserRepository.Setup(x => x.GetCompanyNameByUser(It.IsAny<int>())).Returns("Test Company");
            _mockTextSearcher.Setup(x => x.Search(It.IsAny<SearchRequest>())).Returns(TextSearcherTest.ResultTestData());
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });
            _mockApplicationUsageLogger.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>())).Verifiable();

            //Act
            var actual = _target.Execute(request);

            //Assert
            Assert.AreEqual(100, actual.Count);
            Assert.AreEqual(3, actual.Documents.Count);
            Assert.AreEqual(4, actual.NavigationGroups.Count);
            Assert.AreEqual(TextSearchSortOrder.RelevanceDesc, request.Sort);
            Assert.AreEqual(0, request.Filters.Count);
            Assert.AreEqual(0, request.ExcludedFilters.Count);
            Assert.AreEqual("basic search", request.SearchType);
            Assert.AreEqual(true, request.SearchOption.PreventGrouping);
            Assert.AreEqual(true, request.SearchOption.PreventScenarioSearch);
            Assert.IsNull(actual.AlertDetail);
            Assert.IsNull(expectedHomepageAwareness);
            _mockApplicationUsageLogger.Verify(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test "Execute" method with auto click.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void ExecuteWithAutoClickTest()
        {
            //Arrange
            var request = new SearchRequest
            {
                UserId = 11109,
                AlertSearch = new AlertSearch
                {
                    ViewId = "e81a85c3-8f4d-462d-8643-501dd6bb7779"
                },
                StartOffset = 0,
                SearchOption = new SearchOption
                {
                    IncludeSearchTypeInUrl = true
                }
            };
            HomepageAwareness expectedHomepageAwareness = null;
            _mockAlertReplay.Setup(x => x.GetAlertIdByViewId(It.IsAny<string>())).Returns(9445);
            _mockAlertRepository.Setup(x => x.GetAlertDetailForReplay(It.IsAny<int>())).Returns(GetBasicSearchAlertData);
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(new AppUserDTO
            {
                CompID = 4
            });
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(new List<string> { UserRole.LegalIntelligenceAdministrator });
            _mockAppUserRepository.Setup(x => x.GetCompanyNameByUser(It.IsAny<int>())).Returns("Test Company");
            _mockTextSearcher.SetupSequence(x => x.Search(It.IsAny<SearchRequest>())).Returns(TextSearchExecutorTest.AutoClickResultTestData()).Returns(TextSearchExecutorTest.ResultTestData());
            _mockAlertAuthorization.Setup(x => x.AuthorizeAlertAccess(It.IsAny<int>(), It.IsAny<List<int>>(), It.IsAny<AlertAuthorizationMode>())).Returns(false);
            _mockAwarenessWidgetManager.Setup(x => x.AddUnpinnedAwareness(It.IsAny<HomepageAwareness>(), It.IsAny<bool>())).Callback((HomepageAwareness homepageAwareness, bool isEditAwarenessOnHomepage) => { expectedHomepageAwareness = homepageAwareness; });
            _mockAlertReplay.Setup(x => x.GetAwarenessDetail(request.AlertSearch.ViewId)).Returns(AlertInfo);
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });
            _mockApplicationUsageLogger.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>())).Verifiable();

            //Act
            var actual = _target.Execute(request);

            //Assert
            Assert.AreEqual(10, actual.Count);
            Assert.AreEqual(3, actual.Documents.Count);
            Assert.AreEqual(2, actual.NavigationGroups.Count);
            Assert.AreEqual(TextSearchSortOrder.EnactmentDateDesc, request.Sort);
            Assert.AreEqual(0, request.Filters.Count);
            Assert.AreEqual(0, request.ExcludedFilters.Count);
            Assert.AreEqual(Core.Common.Constants.SearchType.Basic, request.SearchType);
            Assert.AreEqual(true, request.SearchOption.PreventGrouping);
            Assert.AreEqual(true, request.SearchOption.PreventScenarioSearch);
            Assert.IsNotNull(actual.AlertDetail);
            Assert.AreEqual("temp", actual.AlertDetail.Name);
            Assert.AreEqual("Test remark", actual.AlertDetail.Note);
            Assert.AreEqual(Core.Common.Constants.SearchType.Basic, actual.AlertDetail.SearchType);
            Assert.AreEqual("recht", actual.AlertDetail.SearchText);
            Assert.AreEqual(null, actual.AlertDetail.AuthorText);
            Assert.AreEqual(null, actual.AlertDetail.NotText);
            Assert.AreEqual(null, actual.AlertDetail.TitleText);
            Assert.AreEqual(null, actual.AlertDetail.IsAlertCriteriaChanged);
            Assert.AreEqual(false, actual.AlertDetail.IsSiteChanged);
            Assert.AreEqual("21-4-2017 11:27", actual.AlertDetail.FromDate);
            Assert.IsNull(expectedHomepageAwareness);
            _mockApplicationUsageLogger.Verify(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test "Execute" method with sources.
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
                AlertSearch = new AlertSearch
                {
                    ViewId = "e81a85c3-8f4d-462d-8643-501dd6bb7779"
                },
                StartOffset = 0,
                SearchOption = new SearchOption
                {
                    IncludeSearchTypeInUrl = true
                }
            };
            HomepageAwareness expectedHomepageAwareness = null;
            _mockAlertReplay.Setup(x => x.GetAlertIdByViewId(It.IsAny<string>())).Returns(9445);
            _mockAlertRepository.Setup(x => x.GetAlertDetailForReplay(It.IsAny<int>())).Returns(GetSourceSearchAlertData());
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(new AppUserDTO
            {
                CompID = 4
            });
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(new List<string> { UserRole.LegalIntelligenceAdministrator });
            _mockAppUserRepository.Setup(x => x.GetCompanyNameByUser(It.IsAny<int>())).Returns("Test Company");
            _mockTextSearcher.SetupSequence(x => x.Search(It.IsAny<SearchRequest>())).Returns(TextSearchExecutorTest.AutoClickResultTestData()).Returns(TextSearchExecutorTest.ResultTestData());
            _mockAlertAuthorization.Setup(x => x.AuthorizeAlertAccess(It.IsAny<int>(), It.IsAny<List<int>>(), It.IsAny<AlertAuthorizationMode>())).Returns(false);
            _mockAwarenessWidgetManager.Setup(x => x.AddUnpinnedAwareness(It.IsAny<HomepageAwareness>(), It.IsAny<bool>())).Callback((HomepageAwareness homepageAwareness, bool isEditAwarenessOnHomepage) => { expectedHomepageAwareness = homepageAwareness; });
            _mockAlertReplay.Setup(x => x.GetAwarenessDetail(request.AlertSearch.ViewId)).Returns(AlertInfo);
            _mockAlertReplay.Setup(x => x.GetSourcesByViewId(request.AlertSearch.ViewId)).Returns(new List<string> { "NJ", "VN" });
            _mockSourceInformationProvider.Setup(x => x.GetSourceInformation()).Returns(SourceItems);
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });
            _mockApplicationUsageLogger.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>())).Verifiable();

            //Act
            var actual = _target.Execute(request);

            //Assert
            Assert.AreEqual(10, actual.Count);
            Assert.AreEqual(3, actual.Documents.Count);
            Assert.AreEqual(2, actual.NavigationGroups.Count);
            Assert.IsNotNull(actual.AlertDetail.SourceDetail);
            Assert.AreEqual(2, actual.AlertDetail.SourceDetail.Count);
            Assert.AreEqual(SourceSearchSortOrder.PublicationDateDesc, request.Sort);
            Assert.IsNull(expectedHomepageAwareness);
            _mockApplicationUsageLogger.Verify(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test "Execute" method with invalid sort option in source search request.
        /// Expectation: Result should be match with expected result. 
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void ExecuteWithSourcesWithInvalidSortTest()
        {
            //Arrange
            var request = new SearchRequest
            {
                UserId = 11109,
                AlertSearch = new AlertSearch
                {
                    ViewId = "e81a85c3-8f4d-462d-8643-501dd6bb7779"
                },
                StartOffset = 0,
                Sort = TextSearchSortOrder.PublicationDateAsc,
                SearchOption = new SearchOption
                {
                    IncludeSearchTypeInUrl = true
                }
            };
            HomepageAwareness expectedHomepageAwareness = null;
            _mockAlertReplay.Setup(x => x.GetAlertIdByViewId(It.IsAny<string>())).Returns(9445);
            _mockAlertRepository.Setup(x => x.GetAlertDetailForReplay(It.IsAny<int>())).Returns(GetSourceSearchAlertData());
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(new AppUserDTO
            {
                CompID = 4
            });
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(new List<string> { UserRole.LegalIntelligenceAdministrator });
            _mockAppUserRepository.Setup(x => x.GetCompanyNameByUser(It.IsAny<int>())).Returns("Test Company");
            _mockTextSearcher.SetupSequence(x => x.Search(It.IsAny<SearchRequest>())).Returns(TextSearchExecutorTest.AutoClickResultTestData()).Returns(TextSearchExecutorTest.ResultTestData());
            _mockAlertAuthorization.Setup(x => x.AuthorizeAlertAccess(It.IsAny<int>(), It.IsAny<List<int>>(), It.IsAny<AlertAuthorizationMode>())).Returns(false);
            _mockAwarenessWidgetManager.Setup(x => x.AddUnpinnedAwareness(It.IsAny<HomepageAwareness>(), It.IsAny<bool>())).Callback((HomepageAwareness homepageAwareness, bool isEditAwarenessOnHomepage) => { expectedHomepageAwareness = homepageAwareness; });
            _mockAlertReplay.Setup(x => x.GetAwarenessDetail(request.AlertSearch.ViewId)).Returns(AlertInfo);
            _mockAlertReplay.Setup(x => x.GetSourcesByViewId(request.AlertSearch.ViewId)).Returns(new List<string> { "NJ", "VN" });
            _mockSourceInformationProvider.Setup(x => x.GetSourceInformation()).Returns(SourceItems);
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });
            _mockApplicationUsageLogger.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>())).Verifiable();

            //Act
            var actual = _target.Execute(request);

            //Assert
            Assert.AreEqual(10, actual.Count);
            Assert.AreEqual(3, actual.Documents.Count);
            Assert.AreEqual(2, actual.NavigationGroups.Count);
            Assert.IsNotNull(actual.AlertDetail.SourceDetail);
            Assert.AreEqual(2, actual.AlertDetail.SourceDetail.Count);
            Assert.AreEqual(SourceSearchSortOrder.PublicationDateDesc, request.Sort);
            Assert.IsNull(expectedHomepageAwareness);
            _mockApplicationUsageLogger.Verify(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test "Execute" method when user doesn't have access.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void ExecuteNoAccessTest()
        {
            //Arrange
            var request = new SearchRequest
            {
                UserId = 11109,
                AlertSearch = new AlertSearch
                {
                    ViewId = "e81a85c3-8f4d-462d-8643-501dd6bb7779"
                },
                StartOffset = 0,
                SearchOption = new SearchOption
                {
                    IncludeSearchTypeInUrl = true
                }
            };
            _mockAlertReplay.Setup(x => x.GetAlertIdByViewId(It.IsAny<string>())).Returns(9445);
            _mockAlertRepository.Setup(x => x.GetAlertDetailForReplay(It.IsAny<int>())).Returns(GetAlertData());
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(new AppUserDTO
            {
                CompID = 4
            });
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns((List<string>)null);
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });

            //Act
            var actual = _target.Execute(request);

            //Assert
            Assert.AreEqual(0, actual.Count);
        }

        /// <summary>
        /// Scenario: When replay execute is for search type dossier alert.
        /// Expectation: Result should not be null and returns the documents according to alert.
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void ExecuteForDossierSearchTypeTest()
        {
            //Arrange
            var request = new SearchRequest
            {
                UserId = 11109,
                AlertSearch = new AlertSearch
                {
                    ViewId = "e81a85c3-8f4d-462d-8643-501dd6bb7779"
                },
                StartOffset = 0,
                SearchOption = new SearchOption
                {
                    IncludeSearchTypeInUrl = true
                },
                Sort = TextSearchSortOrder.RelevanceDesc
            };
            HomepageAwareness expectedHomepageAwareness = null;
            _mockAlertReplay.Setup(x => x.GetAlertIdByViewId(It.IsAny<string>())).Returns(9445);
            _mockAlertRepository.Setup(x => x.GetAlertDetailForReplay(It.IsAny<int>())).Returns(GetDossierAlertData);
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(new AppUserDTO
            {
                CompID = 4
            });
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(new List<string> { UserRole.LegalIntelligenceAdministrator });
            _mockAppUserRepository.Setup(x => x.GetCompanyNameByUser(It.IsAny<int>())).Returns("Test Company");
            _mockTextSearcher.Setup(x => x.Search(It.IsAny<SearchRequest>())).Returns(TextSearcherTest.ResultTestData());
            _mockAlertAuthorization.Setup(x => x.AuthorizeAlertAccess(It.IsAny<int>(), It.IsAny<List<int>>(), It.IsAny<AlertAuthorizationMode>())).Returns(true);
            _mockUserPreferencesRepository.Setup(x => x.GetShowSuggestionPreference(It.IsAny<int>())).Returns(true);
            _mockAwarenessWidgetManager.Setup(x => x.AddUnpinnedAwareness(It.IsAny<HomepageAwareness>(), It.IsAny<bool>())).Callback((HomepageAwareness homepageAwareness, bool isEditAwarenessOnHomepage) => { expectedHomepageAwareness = homepageAwareness; });
            _mockAlertReplay.Setup(x => x.GetAwarenessDetail(It.IsAny<string>())).Returns(new AlertReplayInfo());
            _mockAlertReplay.Setup(x => x.GetLatestAwarenessBoxDocumentTimeCreated(It.IsAny<string>())).Returns(new DateTime(2017, 4, 20, 11, 27, 43));
            _mockAwarenessSentRepository.Setup(x => x.GetAwarenessSent(It.IsAny<string>())).Returns(new DateTime(2017, 4, 21, 11, 27, 43));
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });
            _mockApplicationUsageLogger.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>())).Verifiable();
            _mockDossierAuthorization.Setup(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<ICollection<long>>(), It.IsAny<DossierAuthorizationMode>())).Returns(true);
            _mockDossierInformationProvider.Setup(x => x.DossierData).Returns(DossierSearchExecutorTest.DossierData);
            _mockDossierInformationProvider.Setup(x => x.SubDossierData).Returns(DossierSearchExecutorTest.SubDossierData);
            _mockDossierTagNavigationProvider.Setup(x => x.GetTagNavigations(It.IsAny<DossierTagNavigationRequest>(), It.IsAny<List<long>>())).Returns(DossierSearchExecutorTest.TagNavigation);
            _mockDossierRepository.Setup(x => x.GetDossierType(It.IsAny<long>())).Returns(DossierType.Dossier);
            _mockAlertReplay.Setup(x => x.GetDocumentsForDossier(It.IsAny<int>(), It.IsAny<string>())).Returns(TextSearcherTest.ResultTestData().Documents.Select(x => x.GetValue<string>(SearchIndex.Id)).ToList());
            _mockDocumentSearcher.Setup(x => x.GetDossierDocuments(It.IsAny<DossierDocumentSearchRequest>())).Returns(GetDossierDocuments);
            _mockDossierTagNavigationProvider.Setup(x => x.ParseTagsSelectionFilter(It.IsAny<ICollection<string>>())).Returns(new TagSelection());

            //Act
            var actual = _target.Execute(request);

            //Assert
            Assert.AreEqual(100, actual.Count);
            Assert.AreEqual(3, actual.Documents.Count);
            Assert.AreEqual(5, actual.NavigationGroups.Count);
            Assert.AreEqual(0, request.Filters.Count);
            Assert.AreEqual(0, request.ExcludedFilters.Count);
            Assert.AreEqual("score", request.Sort);
            Assert.AreEqual(Core.Common.Constants.SearchType.Dossier, request.SearchType);
            Assert.AreEqual(DossierSearchExecutorTest.DossierData.Id, request.DossierId);
            Assert.AreEqual(true, request.SearchOption.PreventGrouping);
            Assert.AreEqual(true, request.SearchOption.PreventScenarioSearch);
            Assert.IsNotNull(actual.AlertDetail);
            Assert.AreEqual("NSP - NJ - Exclude + Filters", actual.AlertDetail.Name);
            Assert.AreEqual("Test remark", actual.AlertDetail.Note);
            Assert.AreEqual(Core.Common.Constants.SearchType.Dossier, actual.AlertDetail.SearchType);
            Assert.AreEqual("nj", actual.AlertDetail.SearchText);
            Assert.AreEqual(null, actual.AlertDetail.AuthorText);
            Assert.AreEqual(null, actual.AlertDetail.NotText);
            Assert.AreEqual(null, actual.AlertDetail.TitleText);
            Assert.AreEqual(true, actual.AlertDetail.IsAlertCriteriaChanged);
            Assert.AreEqual(true, actual.AlertDetail.IsSiteChanged);
            Assert.AreEqual("20-4-2017 11:27", actual.AlertDetail.FromDate);
            Assert.AreEqual(new DateTime(2017, 4, 21, 11, 27, 43), actual.AlertDetail.AlertSent);
            Assert.IsNotNull(expectedHomepageAwareness);
            Assert.AreEqual(11109, expectedHomepageAwareness.UserId);
            Assert.AreEqual(9445, expectedHomepageAwareness.AwarenessId);
            Assert.IsNotNull(actual.DossierData);
            _mockApplicationUsageLogger.Verify(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>()), Times.Once);
        }

        /// <summary>
        /// Scenario: When replay execute is for search type dossier alert.
        /// Expectation: Result should not be null and returns the documents according to alert.
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void ExecuteForCollectionDossierTypeTest()
        {
            //Arrange
            var request = new SearchRequest
            {
                UserId = 11109,
                AlertSearch = new AlertSearch
                {
                    ViewId = "e81a85c3-8f4d-462d-8643-501dd6bb7779"
                },
                StartOffset = 0,
                SearchOption = new SearchOption
                {
                    IncludeSearchTypeInUrl = true
                },
                Sort = TextSearchSortOrder.RelevanceDesc
            };
            HomepageAwareness expectedHomepageAwareness = null;
            _mockAlertReplay.Setup(x => x.GetAlertIdByViewId(It.IsAny<string>())).Returns(9445);
            _mockAlertRepository.Setup(x => x.GetAlertDetailForReplay(It.IsAny<int>())).Returns(GetDossierAlertData);
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(new AppUserDTO
            {
                CompID = 4
            });
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(new List<string> { UserRole.LegalIntelligenceAdministrator });
            _mockAppUserRepository.Setup(x => x.GetCompanyNameByUser(It.IsAny<int>())).Returns("Test Company");
            _mockTextSearcher.Setup(x => x.Search(It.IsAny<SearchRequest>())).Returns(TextSearcherTest.ResultTestData());
            _mockAlertAuthorization.Setup(x => x.AuthorizeAlertAccess(It.IsAny<int>(), It.IsAny<List<int>>(), It.IsAny<AlertAuthorizationMode>())).Returns(true);
            _mockUserPreferencesRepository.Setup(x => x.GetShowSuggestionPreference(It.IsAny<int>())).Returns(true);
            _mockAwarenessWidgetManager.Setup(x => x.AddUnpinnedAwareness(It.IsAny<HomepageAwareness>(), It.IsAny<bool>())).Callback((HomepageAwareness homepageAwareness, bool isEditAwarenessOnHomepage) => { expectedHomepageAwareness = homepageAwareness; });
            _mockAlertReplay.Setup(x => x.GetAwarenessDetail(It.IsAny<string>())).Returns(new AlertReplayInfo());
            _mockAlertReplay.Setup(x => x.GetLatestAwarenessBoxDocumentTimeCreated(It.IsAny<string>())).Returns(new DateTime(2017, 4, 20, 11, 27, 43));
            _mockAwarenessSentRepository.Setup(x => x.GetAwarenessSent(It.IsAny<string>())).Returns(new DateTime(2017, 4, 21, 11, 27, 43));
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });
            _mockApplicationUsageLogger.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>())).Verifiable();
            _mockDossierAuthorization.Setup(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<ICollection<long>>(), It.IsAny<DossierAuthorizationMode>())).Returns(true);
            _mockDossierInformationProvider.Setup(x => x.DossierData).Returns(DossierSearchExecutorTest.DossierData);
            _mockDossierInformationProvider.Setup(x => x.SubDossierData).Returns(DossierSearchExecutorTest.SubDossierData);
            _mockDossierRepository.Setup(x => x.GetDossierType(It.IsAny<long>())).Returns(DossierType.Collection);
            _mockAlertReplay.Setup(x => x.GetDocumentsForDossier(It.IsAny<int>(), It.IsAny<string>())).Returns(TextSearcherTest.ResultTestData().Documents.Select(x => x.GetValue<string>(SearchIndex.Id)).ToList());

            //Act
            var actual = _target.Execute(request);

            //Assert
            Assert.AreEqual(100, actual.Count);
            Assert.AreEqual(3, actual.Documents.Count);
            Assert.AreEqual(4, actual.NavigationGroups.Count);
            Assert.AreEqual(0, request.Filters.Count);
            Assert.AreEqual(0, request.ExcludedFilters.Count);
            Assert.AreEqual(SourceSearchSortOrder.PublicationDateDesc, request.Sort);
            Assert.AreEqual(Core.Common.Constants.SearchType.Collection, request.SearchType);
            Assert.AreEqual(true, request.SearchOption.PreventGrouping);
            Assert.AreEqual(true, request.SearchOption.PreventScenarioSearch);
            Assert.IsNotNull(actual.AlertDetail);
            Assert.AreEqual("NSP - NJ - Exclude + Filters", actual.AlertDetail.Name);
            Assert.AreEqual("Test remark", actual.AlertDetail.Note);
            Assert.AreEqual(Core.Common.Constants.SearchType.Dossier, actual.AlertDetail.SearchType);
            Assert.AreEqual("nj", actual.AlertDetail.SearchText);
            Assert.AreEqual(null, actual.AlertDetail.AuthorText);
            Assert.AreEqual(null, actual.AlertDetail.NotText);
            Assert.AreEqual(null, actual.AlertDetail.TitleText);
            Assert.AreEqual(true, actual.AlertDetail.IsAlertCriteriaChanged);
            Assert.AreEqual(true, actual.AlertDetail.IsSiteChanged);
            Assert.AreEqual("20-4-2017 11:27", actual.AlertDetail.FromDate);
            Assert.AreEqual(new DateTime(2017, 4, 21, 11, 27, 43), actual.AlertDetail.AlertSent);
            Assert.IsNotNull(expectedHomepageAwareness);
            Assert.AreEqual(11109, expectedHomepageAwareness.UserId);
            Assert.AreEqual(9445, expectedHomepageAwareness.AwarenessId);
            _mockApplicationUsageLogger.Verify(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test "Execute" method with special feature search.
        /// Expectation: Result should be match with expected result. 
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void ExecuteWithSpecialFeatureSearchTest()
        {
            //Arrange
            var request = new SearchRequest
            {
                UserId = 11109,
                AlertSearch = new AlertSearch
                {
                    ViewId = "e81a85c3-8f4d-462d-8643-501dd6bb7779"
                },
                StartOffset = 0,
                SearchOption = new SearchOption
                {
                    IncludeSearchTypeInUrl = true
                }
            };
            HomepageAwareness expectedHomepageAwareness = null;
            _mockAlertReplay.Setup(x => x.GetAlertIdByViewId(It.IsAny<string>())).Returns(9445);
            _mockAlertRepository.Setup(x => x.GetAlertDetailForReplay(It.IsAny<int>())).Returns(GetSpecialFeatureSearchAlertData());
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(new AppUserDTO
            {
                CompID = 4
            });
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(new List<string> { UserRole.LegalIntelligenceAdministrator });
            _mockAppUserRepository.Setup(x => x.GetCompanyNameByUser(It.IsAny<int>())).Returns("Test Company");
            _mockTextSearcher.SetupSequence(x => x.Search(It.IsAny<SearchRequest>())).Returns(TextSearchExecutorTest.AutoClickResultTestData()).Returns(TextSearchExecutorTest.ResultTestData());
            _mockAlertAuthorization.Setup(x => x.AuthorizeAlertAccess(It.IsAny<int>(), It.IsAny<List<int>>(), It.IsAny<AlertAuthorizationMode>())).Returns(false);
            _mockAwarenessWidgetManager.Setup(x => x.AddUnpinnedAwareness(It.IsAny<HomepageAwareness>(), It.IsAny<bool>())).Callback((HomepageAwareness homepageAwareness, bool isEditAwarenessOnHomepage) => { expectedHomepageAwareness = homepageAwareness; });
            _mockAlertReplay.Setup(x => x.GetAwarenessDetail(request.AlertSearch.ViewId)).Returns(AlertInfo);
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });
            _mockApplicationUsageLogger.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>())).Verifiable();

            //Act
            var actual = _target.Execute(request);

            //Assert
            Assert.AreEqual(10, actual.Count);
            Assert.AreEqual(3, actual.Documents.Count);
            Assert.AreEqual(2, actual.NavigationGroups.Count);
            Assert.AreEqual(SourceSearchSortOrder.PublicationDateDesc, request.Sort);
            Assert.IsNull(expectedHomepageAwareness);
            _mockApplicationUsageLogger.Verify(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test "Execute" method with auto click.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void ExecuteWithAutoClickFilterTest()
        {
            //Arrange
            var request = new SearchRequest
            {
                UserId = 11109,
                AlertSearch = new AlertSearch
                {
                    ViewId = "e81a85c3-8f4d-462d-8643-501dd6bb7779"
                },
                StartOffset = 0,
                SearchOption = new SearchOption
                {
                    IncludeSearchTypeInUrl = true
                }
            };
            HomepageAwareness expectedHomepageAwareness = null;
            _mockAlertReplay.Setup(x => x.GetAlertIdByViewId(It.IsAny<string>())).Returns(9445);
            _mockAlertRepository.Setup(x => x.GetAlertDetailForReplay(It.IsAny<int>())).Returns(GetDossierAlertData);
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(new AppUserDTO
            {
                CompID = 4
            });
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(new List<string> { UserRole.LegalIntelligenceAdministrator });
            _mockAppUserRepository.Setup(x => x.GetCompanyNameByUser(It.IsAny<int>())).Returns("Test Company");
            _mockTextSearcher.SetupSequence(x => x.Search(It.IsAny<SearchRequest>())).Returns(TextSearchExecutorTest.AutoClickResultTestData()).Returns(TextSearchExecutorTest.ResultTestData());
            _mockAlertAuthorization.Setup(x => x.AuthorizeAlertAccess(It.IsAny<int>(), It.IsAny<List<int>>(), It.IsAny<AlertAuthorizationMode>())).Returns(false);
            _mockAwarenessWidgetManager.Setup(x => x.AddUnpinnedAwareness(It.IsAny<HomepageAwareness>(), It.IsAny<bool>())).Callback((HomepageAwareness homepageAwareness, bool isEditAwarenessOnHomepage) => { expectedHomepageAwareness = homepageAwareness; });
            _mockAlertReplay.Setup(x => x.GetAwarenessDetail(request.AlertSearch.ViewId)).Returns(AlertInfo);
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });
            _mockApplicationUsageLogger.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>())).Verifiable();
            _mockAlertReplay.Setup(x => x.GetLatestAwarenessBoxDocumentTimeCreated(It.IsAny<string>())).Returns(new DateTime(2017, 4, 20, 11, 27, 43));
            _mockAwarenessSentRepository.Setup(x => x.GetAwarenessSent(It.IsAny<string>())).Returns(new DateTime(2017, 4, 21, 11, 27, 43));
            _mockDossierAuthorization.Setup(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<ICollection<long>>(), It.IsAny<DossierAuthorizationMode>())).Returns(true);
            _mockDossierInformationProvider.Setup(x => x.DossierData).Returns(DossierSearchExecutorTest.DossierData);
            _mockDossierInformationProvider.Setup(x => x.SubDossierData).Returns(DossierSearchExecutorTest.SubDossierData);
            _mockDossierTagNavigationProvider.Setup(x => x.GetTagNavigations(It.IsAny<DossierTagNavigationRequest>(), It.IsAny<List<long>>())).Returns(DossierSearchExecutorTest.TagNavigation);
            _mockDossierRepository.Setup(x => x.GetDossierType(It.IsAny<long>())).Returns(DossierType.Dossier);
            _mockAlertReplay.Setup(x => x.GetDocumentsForDossier(It.IsAny<int>(), It.IsAny<string>())).Returns(TextSearcherTest.ResultTestData().Documents.Select(x => x.GetValue<string>(SearchIndex.Id)).ToList());
            _mockDocumentSearcher.Setup(x => x.GetDossierDocuments(It.IsAny<DossierDocumentSearchRequest>())).Returns(GetDossierDocuments);
            _mockDossierTagNavigationProvider.Setup(x => x.ParseTagsSelectionFilter(It.IsAny<ICollection<string>>())).Returns(new TagSelection());

            //Act
            var actual = _target.Execute(request);

            //Assert
            Assert.AreEqual(10, actual.Count);
            Assert.AreEqual(3, actual.Documents.Count);
            Assert.AreEqual(3, actual.NavigationGroups.Count);
            Assert.AreEqual(0, request.Filters.Count);
            Assert.AreEqual(0, request.ExcludedFilters.Count);
            Assert.AreEqual(Core.Common.Constants.SearchType.Dossier, request.SearchType);
            Assert.AreEqual(true, request.SearchOption.PreventGrouping);
            Assert.AreEqual(true, request.SearchOption.PreventScenarioSearch);
            Assert.IsNotNull(actual.AlertDetail);
            Assert.AreEqual("NSP - NJ - Exclude + Filters", actual.AlertDetail.Name);
            Assert.AreEqual(Core.Common.Constants.SearchType.Dossier, actual.AlertDetail.SearchType);
            Assert.AreEqual("nj", actual.AlertDetail.SearchText);
            Assert.AreEqual(null, actual.AlertDetail.AuthorText);
            Assert.AreEqual(null, actual.AlertDetail.NotText);
            Assert.AreEqual(null, actual.AlertDetail.TitleText);
            Assert.AreEqual(true, actual.AlertDetail.IsAlertCriteriaChanged);
            Assert.AreEqual(true, actual.AlertDetail.IsSiteChanged);
            Assert.AreEqual("21-4-2017 11:27", actual.AlertDetail.FromDate);
            Assert.IsNull(expectedHomepageAwareness);
            _mockApplicationUsageLogger.Verify(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test "Execute" method without auto click.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void ExecuteWithoutAutoClickFilterTest()
        {
            //Arrange
            var request = new SearchRequest
            {
                UserId = 11109,
                AlertSearch = new AlertSearch
                {
                    ViewId = "e81a85c3-8f4d-462d-8643-501dd6bb7779"
                },
                StartOffset = 0,
                SearchOption = new SearchOption
                {
                    IncludeSearchTypeInUrl = true
                }
            };
            HomepageAwareness expectedHomepageAwareness = null;
            _mockAlertReplay.Setup(x => x.GetAlertIdByViewId(It.IsAny<string>())).Returns(9445);
            _mockAlertRepository.Setup(x => x.GetAlertDetailForReplay(It.IsAny<int>())).Returns(GetBasicSearchAlertData());
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(new AppUserDTO
            {
                CompID = 4
            });
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(new List<string> { UserRole.LegalIntelligenceAdministrator });
            _mockAppUserRepository.Setup(x => x.GetCompanyNameByUser(It.IsAny<int>())).Returns("Test Company");
            _mockTextSearcher.SetupSequence(x => x.Search(It.IsAny<SearchRequest>())).Returns(TextSearchExecutorTest.ResultTestData());
            _mockAlertAuthorization.Setup(x => x.AuthorizeAlertAccess(It.IsAny<int>(), It.IsAny<List<int>>(), It.IsAny<AlertAuthorizationMode>())).Returns(false);
            _mockAwarenessWidgetManager.Setup(x => x.AddUnpinnedAwareness(It.IsAny<HomepageAwareness>(), It.IsAny<bool>())).Callback((HomepageAwareness homepageAwareness, bool isEditAwarenessOnHomepage) => { expectedHomepageAwareness = homepageAwareness; });
            _mockAlertReplay.Setup(x => x.GetAwarenessDetail(request.AlertSearch.ViewId)).Returns(AlertInfo);
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });
            _mockApplicationUsageLogger.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>())).Verifiable();

            //Act
            var actual = _target.Execute(request);

            //Assert
            Assert.AreEqual(10, actual.Count);
            Assert.AreEqual(3, actual.Documents.Count);
            Assert.AreEqual(2, actual.NavigationGroups.Count);
            Assert.AreEqual(TextSearchSortOrder.EnactmentDateDesc, request.Sort);
            Assert.AreEqual(0, request.Filters.Count);
            Assert.AreEqual(0, request.ExcludedFilters.Count);
            Assert.AreEqual(Core.Common.Constants.SearchType.Basic, request.SearchType);
            Assert.AreEqual(true, request.SearchOption.PreventGrouping);
            Assert.AreEqual(true, request.SearchOption.PreventScenarioSearch);
            Assert.IsNotNull(actual.AlertDetail);
            Assert.AreEqual("temp", actual.AlertDetail.Name);
            Assert.AreEqual("Test remark", actual.AlertDetail.Note);
            Assert.AreEqual(Core.Common.Constants.SearchType.Basic, actual.AlertDetail.SearchType);
            Assert.AreEqual("recht", actual.AlertDetail.SearchText);
            Assert.AreEqual(null, actual.AlertDetail.AuthorText);
            Assert.AreEqual(null, actual.AlertDetail.NotText);
            Assert.AreEqual(null, actual.AlertDetail.TitleText);
            Assert.AreEqual(null, actual.AlertDetail.IsAlertCriteriaChanged);
            Assert.AreEqual(false, actual.AlertDetail.IsSiteChanged);
            Assert.AreEqual("21-4-2017 11:27", actual.AlertDetail.FromDate);
            Assert.IsNull(expectedHomepageAwareness);
            _mockApplicationUsageLogger.Verify(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>()), Times.Once);
            _mockTextSearcher.Verify(x => x.Search(It.IsAny<SearchRequest>()), Times.Once);
        }

        /// <summary>
        /// Scenario: When replay execute is for search type dossier alert.
        /// Expectation: Result should not be null and returns the documents according to alert.
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void ExecuteForTagFilterAppliedTest()
        {
            //Arrange
            var tags = new TagSelection
            {
                IncludedTags = { new List<long> { 789, 741 }, new List<long> { 782 } },
                ExcludedTags = { 781 }
            };
            var request = new SearchRequest
            {
                UserId = 11109,
                AlertSearch = new AlertSearch
                {
                    ViewId = "e81a85c3-8f4d-462d-8643-501dd6bb7779"
                },
                StartOffset = 0,
                SearchOption = new SearchOption
                {
                    IncludeSearchTypeInUrl = true
                },
                Sort = TextSearchSortOrder.RelevanceDesc
            };
            request.Filters.AddRange(new List<string> { string.Concat("/*Test Tag1*/", CustomNavigations.DossierTags, ":", "786") });
            HomepageAwareness expectedHomepageAwareness = null;
            _mockAlertReplay.Setup(x => x.GetAlertIdByViewId(It.IsAny<string>())).Returns(9445);
            _mockAlertRepository.Setup(x => x.GetAlertDetailForReplay(It.IsAny<int>())).Returns(GetDossierAlertData);
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(new AppUserDTO
            {
                CompID = 4
            });
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(new List<string> { UserRole.LegalIntelligenceAdministrator });
            _mockAppUserRepository.Setup(x => x.GetCompanyNameByUser(It.IsAny<int>())).Returns("Test Company");
            _mockTextSearcher.Setup(x => x.Search(It.IsAny<SearchRequest>())).Returns(TextSearcherTest.ResultTestData());
            _mockAlertAuthorization.Setup(x => x.AuthorizeAlertAccess(It.IsAny<int>(), It.IsAny<List<int>>(), It.IsAny<AlertAuthorizationMode>())).Returns(true);
            _mockUserPreferencesRepository.Setup(x => x.GetShowSuggestionPreference(It.IsAny<int>())).Returns(true);
            _mockAwarenessWidgetManager.Setup(x => x.AddUnpinnedAwareness(It.IsAny<HomepageAwareness>(), It.IsAny<bool>())).Callback((HomepageAwareness homepageAwareness, bool isEditAwarenessOnHomepage) => { expectedHomepageAwareness = homepageAwareness; });
            _mockAlertReplay.Setup(x => x.GetAwarenessDetail(It.IsAny<string>())).Returns(new AlertReplayInfo());
            _mockAlertReplay.Setup(x => x.GetLatestAwarenessBoxDocumentTimeCreated(It.IsAny<string>())).Returns(new DateTime(2017, 4, 20, 11, 27, 43));
            _mockAwarenessSentRepository.Setup(x => x.GetAwarenessSent(It.IsAny<string>())).Returns(new DateTime(2017, 4, 21, 11, 27, 43));
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });
            _mockApplicationUsageLogger.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>())).Verifiable();
            _mockDossierAuthorization.Setup(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<ICollection<long>>(), It.IsAny<DossierAuthorizationMode>())).Returns(true);
            _mockDossierInformationProvider.Setup(x => x.DossierData).Returns(DossierSearchExecutorTest.DossierData);
            _mockDossierInformationProvider.Setup(x => x.SubDossierData).Returns(DossierSearchExecutorTest.SubDossierData);
            _mockDossierTagNavigationProvider.Setup(x => x.GetTagNavigations(It.IsAny<DossierTagNavigationRequest>(), It.IsAny<List<long>>())).Returns(DossierSearchExecutorTest.TagNavigation);
            _mockDossierRepository.Setup(x => x.GetDossierType(It.IsAny<long>())).Returns(DossierType.Dossier);
            _mockAlertReplay.Setup(x => x.GetDocumentsForDossier(It.IsAny<int>(), It.IsAny<string>())).Returns(TextSearcherTest.ResultTestData().Documents.Select(x => x.GetValue<string>(SearchIndex.Id)).ToList());
            _mockDocumentSearcher.Setup(x => x.GetDossierDocuments(It.IsAny<DossierDocumentSearchRequest>())).Returns(GetDossierDocuments);
            _mockDossierTagNavigationProvider.Setup(x => x.ParseTagsSelectionFilter(It.IsAny<ICollection<string>>())).Returns(tags);

            //Act
            var actual = _target.Execute(request);

            //Assert
            Assert.AreEqual(100, actual.Count);
            Assert.AreEqual(3, actual.Documents.Count);
            Assert.AreEqual(5, actual.NavigationGroups.Count);
            Assert.AreEqual(1, request.Filters.Count);
            Assert.AreEqual(0, request.ExcludedFilters.Count);
            Assert.AreEqual("score", request.Sort);
            Assert.AreEqual(Core.Common.Constants.SearchType.Dossier, request.SearchType);
            Assert.AreEqual(DossierSearchExecutorTest.DossierData.Id, request.DossierId);
            Assert.AreEqual(true, request.SearchOption.PreventGrouping);
            Assert.AreEqual(true, request.SearchOption.PreventScenarioSearch);
            Assert.IsNotNull(actual.AlertDetail);
            Assert.AreEqual("NSP - NJ - Exclude + Filters", actual.AlertDetail.Name);
            Assert.AreEqual("Test remark", actual.AlertDetail.Note);
            Assert.AreEqual(Core.Common.Constants.SearchType.Dossier, actual.AlertDetail.SearchType);
            Assert.AreEqual("nj", actual.AlertDetail.SearchText);
            Assert.AreEqual(null, actual.AlertDetail.AuthorText);
            Assert.AreEqual(null, actual.AlertDetail.NotText);
            Assert.AreEqual(null, actual.AlertDetail.TitleText);
            Assert.AreEqual(true, actual.AlertDetail.IsAlertCriteriaChanged);
            Assert.AreEqual(true, actual.AlertDetail.IsSiteChanged);
            Assert.AreEqual("20-4-2017 11:27", actual.AlertDetail.FromDate);
            Assert.AreEqual(new DateTime(2017, 4, 21, 11, 27, 43), actual.AlertDetail.AlertSent);
            Assert.IsNotNull(expectedHomepageAwareness);
            Assert.AreEqual(11109, expectedHomepageAwareness.UserId);
            Assert.AreEqual(9445, expectedHomepageAwareness.AwarenessId);
            Assert.IsNotNull(actual.DossierData);
            _mockApplicationUsageLogger.Verify(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>()), Times.Once);
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the alert data.
        /// </summary>
        /// <returns>Returns alert data</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        private static DataSet GetAlertData()
        {
            var data = new DataSet
            {
                Locale = CultureInfo.InvariantCulture
            };
            var table = GetAlertStructure();
            var row = table.NewRow();
            row["ID"] = 9445;
            row["UserID"] = 11109;
            row["Name"] = "NSP - NJ - Exclude + Filters";
            row["Remarks"] = "Test remark";
            row["SearchType"] = "basic search";
            row["SaveDate"] = new DateTime(2017, 4, 24, 11, 27, 43);
            row["SearchInfo"] = "<all><searchtext><![CDATA[nj]]></searchtext><SortBy>RELEVANCE_DESC</SortBy><BreadCrumb><![CDATA[Alle resultaten > Nederland/Rechtspraak > Tijdschriften > 2010-heden]]></BreadCrumb></all>";
            row["Frequency"] = "W";
            row["CompID"] = 2;
            row["SiteCode"] = "TI";
            table.Rows.Add(row);
            data.Tables.Add(table);
            return data;
        }

        /// <summary>
        /// Gets the basic search alert data.
        /// </summary>
        /// <returns>Returns alert data</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        private static DataSet GetBasicSearchAlertData()
        {
            var data = new DataSet
            {
                Locale = CultureInfo.InvariantCulture
            };
            var table = GetAlertStructure();
            var row = table.NewRow();
            row["ID"] = 9445;
            row["UserID"] = 11109;
            row["Name"] = "temp";
            row["Remarks"] = "Test remark";
            row["SearchType"] = Core.Common.Constants.SearchType.Basic;
            row["SaveDate"] = new DateTime(2017, 1, 24, 11, 27, 43);
            row["SearchInfo"] = "<all><searchtext><![CDATA[recht]]></searchtext><SortBy>ENACTMENT_DATE_DESC</SortBy><BreadCrumb><![CDATA[Alle resultaten > Nederland/Rechtspraak > Civiel recht]]></BreadCrumb></all>";
            row["Frequency"] = "D";
            row["CompID"] = 2;
            row["SiteCode"] = "LI";
            table.Rows.Add(row);
            data.Tables.Add(table);
            return data;
        }

        /// <summary>
        /// Gets the source search alert data.
        /// </summary>
        /// <returns></returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        private static DataSet GetSourceSearchAlertData()
        {
            var data = new DataSet
            {
                Locale = CultureInfo.InvariantCulture
            };
            var table = GetAlertStructure();
            var row = table.NewRow();
            row["ID"] = 9445;
            row["UserID"] = 11109;
            row["Name"] = "temp";
            row["Remarks"] = "Test remark";
            row["SearchType"] = Core.Common.Constants.SearchType.DocumentBrowserWithBron;
            row["SaveDate"] = new DateTime(2017, 1, 24, 11, 27, 43);
            row["SearchInfo"] = "<all><PBSelectedNodes><![CDATA[1,8]]></PBSelectedNodes><PBBron><![CDATA[ñNJñVNñ]]></PBBron></all>";
            row["Frequency"] = "D";
            row["CompID"] = 2;
            row["SiteCode"] = "LI";
            table.Rows.Add(row);
            data.Tables.Add(table);
            return data;
        }

        /// <summary>
        /// Gets the special feature search alert data.
        /// </summary>
        /// <returns>Returns data</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        private static DataSet GetSpecialFeatureSearchAlertData()
        {
            var data = new DataSet
            {
                Locale = CultureInfo.InvariantCulture
            };
            var table = GetAlertStructure();
            var row = table.NewRow();
            row["ID"] = 9445;
            row["UserID"] = 11109;
            row["Name"] = "temp";
            row["Remarks"] = "Test remark";
            row["SearchType"] = Core.Common.Constants.SearchType.ParliamentHistory;
            row["SaveDate"] = new DateTime(2017, 1, 24, 11, 27, 43);
            row["SearchInfo"] = "<all><SearchText></SearchText><PHSearch><![CDATA[34542 - Voorstel van wet van het lid Veldman tot wijziging van de Gemeentewet en de Wet milieubeheer houdende invoering van het heffen van de rioolheffing en de afvalstoffenheffing van de gebruiker]]></PHSearch><DocID>20920764</DocID><SpecialFeatureName>LAW_HISTORY</SpecialFeatureName></all>";
            row["Frequency"] = "D";
            row["CompID"] = 2;
            row["SiteCode"] = "LI";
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
            var table = new DataTable()
            {
                Locale = CultureInfo.InvariantCulture
            };
            table.Columns.Add("ID", typeof(int));
            table.Columns.Add("UserID", typeof(int));
            table.Columns.Add("Name", typeof(string));
            table.Columns.Add("Remarks", typeof(string));
            table.Columns.Add("SearchType", typeof(string));
            table.Columns.Add("SaveDate", typeof(DateTime));
            table.Columns.Add("SearchInfo", typeof(string));
            table.Columns.Add("Frequency", typeof(string));
            table.Columns.Add("CompID", typeof(int));
            table.Columns.Add("SiteCode", typeof(string));
            return table.Clone();
        }

        /// <summary>
        /// Gets the alert information.
        /// </summary>
        /// <value>
        /// The alert information.
        /// </value>
        private static AlertReplayInfo AlertInfo => new AlertReplayInfo
        {
            TimeSent = new DateTime(2017, 4, 20, 11, 27, 43),
            TimeCreated = new DateTime(2017, 4, 21, 11, 27, 43)
        };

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
            }
        };

        /// <summary>
        /// Gets the get dossier alert data.
        /// </summary>
        /// <value>
        /// The get dossier alert data.
        /// </value>
        private static DataSet GetDossierAlertData
        {
            get
            {
                var data = new DataSet
                {
                    Locale = CultureInfo.InvariantCulture
                };
                var table = GetAlertStructure();
                var row = table.NewRow();
                row["ID"] = 9445;
                row["UserID"] = 11109;
                row["Name"] = "NSP - NJ - Exclude + Filters";
                row["Remarks"] = "Test remark";
                row["SearchType"] = Core.Common.Constants.SearchType.Dossier;
                row["SaveDate"] = new DateTime(2017, 4, 24, 11, 27, 43);
                row["SearchInfo"] = "<all><SearchText><![CDATA[nj]]></SearchText><DossierID>7895</DossierID><ClickedTagIDs><![CDATA[1,6|19]]></ClickedTagIDs><ExcludedTagIDs>145</ExcludedTagIDs><BreadCrumb><![CDATA[Alle dossiers > Check Alert Selector - DNSP > Tag 1 > -Tag 2]]></BreadCrumb></all>";
                row["Frequency"] = "D";
                row["CompID"] = 2;
                row["SiteCode"] = "TI";
                table.Rows.Add(row);
                data.Tables.Add(table);
                return data;
            }
        }

        /// <summary>
        /// Gets or sets the get dossier documents.
        /// </summary>
        /// <value>
        /// The get dossier documents.
        /// </value>
        private static ICollection<DossierDocument> GetDossierDocuments => new List<DossierDocument>
        {
            new DossierDocument {DocumentId = "14340721", SortingPriority = 1},
            new DossierDocument {DocumentId = "13651982", SortingPriority = 2},
            new DossierDocument {DocumentId = "13745137", SortingPriority = 3}
        };

        #endregion
    }
}