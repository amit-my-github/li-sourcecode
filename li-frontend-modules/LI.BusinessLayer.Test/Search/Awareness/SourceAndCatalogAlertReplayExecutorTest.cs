using LI.BusinessLayer.AccessCode;
using LI.BusinessLayer.Awareness;
using LI.BusinessLayer.Document.HighlightedAnnotation;
using LI.BusinessLayer.Logging.Data;
using LI.BusinessLayer.Search.Awareness;
using LI.BusinessLayer.Search.Navigation;
using LI.BusinessLayer.Search.Source;
using LI.BusinessLayer.Settings;
using LI.BusinessLayer.SubSite;
using LI.BusinessLayer.Test.Search.Source;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Awareness;
using LI.Data.Repository.Company;
using LI.Data.Repository.Dossier;
using LI.Data.Repository.Publisher;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.Awareness;
using LI.Model.BusinessModel.Search;
using LI.Model.BusinessModel.SearchV2;
using LI.SolrClient;
using LI.SolrClient.Configuration;
using LI.SolrClient.Search;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using ILogger = LI.BusinessLayer.Logging.ILogger;
using INavigationRequestProcessor = LI.BusinessLayer.Search.Source.INavigationRequestProcessor;

namespace LI.BusinessLayer.Test.Search.Awareness
{
    /// <summary>
    /// Source and catalog alert replay executor test class
    /// </summary>
    /// <seealso cref="TestBase" />
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
    [TestClass]
    public class SourceAndCatalogAlertReplayExecutorTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private ISourceAndCatalogAlertReplayExecutor _target;

        /// <summary>
        /// The alert executor unit of work
        /// </summary>
        private IAlertExecutorUnitOfWork _alertExecutorUnitOfWork;

        /// <summary>
        /// The mock solr searcher
        /// </summary>
        private Mock<ISolrSearcher> _mockSolrSearcher;

        /// <summary>
        /// The mock alert replay
        /// </summary>
        private Mock<IAlertReplay> _mockAlertReplay;

        /// <summary>
        /// The mock application user repository
        /// </summary>
        private Mock<IAppUserRepository> _mockAppUserRepository;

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
        /// The mock publication titles repository
        /// </summary>
        private Mock<IPublicationTitlesRepository> _mockPublicationTitlesRepository;

        /// <summary>
        /// The mock dossier repository
        /// </summary>
        private Mock<IDossierRepository> _mockDossierRepository;

        /// <summary>
        /// The mock application usage logger
        /// </summary>
        private Mock<ILogger> _mockApplicationUsageLogger;

        /// <summary>
        /// The mock sub site information
        /// </summary>
        private Mock<ISubSiteInformation> _mockSubSiteInformation;

        /// <summary>
        /// The mock book license repository
        /// </summary>
        private Mock<IBookLicenseRepository> _mockBookLicenseRepository;

        /// <summary>
        /// The mock company access repository
        /// </summary>
        private Mock<ICompanyAccessRepository> _mockCompanyAccessRepository;

        /// <summary>
        /// The navigation request processor
        /// </summary>
        private INavigationRequestProcessor _navigationRequestProcessor;

        /// <summary>
        /// The result parser
        /// </summary>
        private IResultParser _resultParser;

        /// <summary>
        /// The mock access code filter provider
        /// </summary>
        private Mock<IAccessCodeFilterProvider> _mockAccessCodeFilterProvider;

        /// <summary>
        /// The mock collection filter provider
        /// </summary>
        private Mock<ICollectionFilterProvider> _mockCollectionFilterProvider;

        /// <summary>
        /// The mock user level access repository
        /// </summary>
        private Mock<IUserLevelAccessRepository> _mockUserLevelAccessRepository;

        /// <summary>
        /// The mock feature access provider
        /// </summary>
        private Mock<IFeatureAccessProvider> _mockFeatureAccessProvider;

        /// <summary>
        /// The mock document annotation highlighted text provider
        /// </summary>
        private Mock<IDocumentAnnotationHighlightedTextProvider> _mockDocumentAnnotationHighlightedTextProvider;

        /// <summary>
        /// The mock source provider
        /// </summary>
        private Mock<ISourceProvider> _mockSourceProvider;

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
            _mockAppUserRepository = new Mock<IAppUserRepository>();
            _mockAlertReplay = new Mock<IAlertReplay>();
            _mockAlertRepository = new Mock<IAlertRepository>();
            _mockSharedAlertRepository = new Mock<ISharedAlertRepository>();
            _mockUserPreferencesRepository = new Mock<IUserPreferencesRepository>();
            _mockAppUserRoleRepository = new Mock<IAppUserRoleRepository>();
            _mockAwarenessSentRepository = new Mock<IAwarenessSentRepository>();
            _mockPublicationTitlesRepository = new Mock<IPublicationTitlesRepository>();
            _mockApplicationUsageLogger = new Mock<ILogger>();
            _mockSubSiteInformation = new Mock<ISubSiteInformation>();
            _mockCompanyAccessRepository = new Mock<ICompanyAccessRepository>();
            _mockAccessCodeFilterProvider = new Mock<IAccessCodeFilterProvider>();
            _mockSolrSearcher = new Mock<ISolrSearcher>();
            _mockCollectionFilterProvider = new Mock<ICollectionFilterProvider>();
            _mockDossierRepository = new Mock<IDossierRepository>();
            _mockBookLicenseRepository = new Mock<IBookLicenseRepository>();
            _mockUserLevelAccessRepository = new Mock<IUserLevelAccessRepository>();
            _mockFeatureAccessProvider = new Mock<IFeatureAccessProvider>();
            _mockDocumentAnnotationHighlightedTextProvider = new Mock<IDocumentAnnotationHighlightedTextProvider>();
            _mockSourceProvider = new Mock<ISourceProvider>();
            _navigationRequestProcessor = new NavigationRequestProcessor(subSiteCode, new NavigationSelectionParser(subSiteCode, _mockAppUserRepository.Object, _mockCollectionFilterProvider.Object)
            {
                UiCultureCode = CultureCode.DutchNetherlands
            }, _mockCollectionFilterProvider.Object, _mockFeatureAccessProvider.Object, _mockDocumentAnnotationHighlightedTextProvider.Object)
            {
                UiCultureCode = CultureCode.DutchNetherlands
            };
            _resultParser = new ResultParser(subSiteCode, new NavigationParser(subSiteCode, _mockAppUserRepository.Object)
            {
                UiCultureCode = CultureCode.DutchNetherlands
            }, _mockFeatureAccessProvider.Object, _mockSourceProvider.Object)
            {
                UiCultureCode = CultureCode.DutchNetherlands
            };
            _alertExecutorUnitOfWork = new AlertExecutorUnitOfWork(_mockAlertRepository.Object, _mockAppUserRepository.Object, _mockSharedAlertRepository.Object, _mockUserPreferencesRepository.Object, _mockAppUserRoleRepository.Object, _mockAwarenessSentRepository.Object, _mockPublicationTitlesRepository.Object, _mockDossierRepository.Object, _mockBookLicenseRepository.Object, _mockCompanyAccessRepository.Object, _mockUserLevelAccessRepository.Object);
            _target = new SourceAndCatalogAlertReplayExecutor(subSiteCode, _navigationRequestProcessor, _resultParser, _mockAlertReplay.Object, _alertExecutorUnitOfWork, _mockApplicationUsageLogger.Object, _mockSubSiteInformation.Object, _mockSolrSearcher.Object, _mockAccessCodeFilterProvider.Object)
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
        /// Scenario: Test "Execute" method.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void ExecuteWithSortByPublicationDateTest()
        {
            //Arrange
            var request = new SourceAndCatalogAlertReplayRequest
            {
                UserId = 1,
                AlertSearch = new AlertSearch
                {
                    ViewId = "2c8e2c2a-7fb6-4a2a-ae35-486534caa867"
                },
                StartOffset = 0,
                SearchOption = new SearchOption
                {
                    IncludeSearchTypeInUrl = true
                },
                Sort = SourceSortOrder.PublicationDate,
                SearchText = "Wetten.nl (wetten.nl)"
            };
            _mockAlertReplay.Setup(x => x.GetAlertIdByViewId(It.IsAny<string>())).Returns(1);
            _mockAlertRepository.Setup(x => x.GetAlertDetailForReplay(It.IsAny<int>())).Returns(GetAlertData());
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(new AppUserDTO
            {
                CompID = 4
            });
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(new List<string> { UserRole.LegalIntelligenceAdministrator });
            _mockAppUserRepository.Setup(x => x.GetCompanyNameByUser(It.IsAny<int>())).Returns("Test Company");
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(ResultParserTest.ResultTestForSortedData());
            _mockUserPreferencesRepository.Setup(x => x.GetShowSuggestionPreference(It.IsAny<int>())).Returns(true);
            _mockAlertReplay.Setup(x => x.GetAwarenessDetail(It.IsAny<string>())).Returns(new AlertReplayInfo());
            _mockAlertReplay.Setup(x => x.GetLatestAwarenessBoxDocumentTimeCreated(It.IsAny<string>())).Returns(new DateTime(2017, 4, 20, 11, 27, 43, DateTimeKind.Unspecified));
            _mockAwarenessSentRepository.Setup(x => x.GetAwarenessSent(It.IsAny<string>())).Returns(new DateTime(2017, 4, 21, 11, 27, 43, DateTimeKind.Unspecified));
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });
            _mockAccessCodeFilterProvider.Setup(x => x.GetFilterByUser(It.IsAny<int>(), It.IsAny<int>())).Returns("AccessCode:(\"_FREE_\")");
            _mockApplicationUsageLogger.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>())).Verifiable();

            //Act
            var actual = _target.Execute(request);

            //Assert
            Assert.AreEqual(500, actual.Count);
            Assert.AreEqual(2, actual.Sources.Count);
            Assert.AreEqual(2, actual.Navigation.Count);
            Assert.AreEqual(SourceSortOrder.PublicationDate, request.Sort);
            Assert.AreEqual(0, request.Filters.Count);
            Assert.AreEqual("SOURCE_AND_CATALOG", request.SearchType);
            Assert.AreEqual(true, request.SearchOption.PreventGrouping);
            Assert.IsNotNull(actual.AlertDetail);
            Assert.AreEqual("Source and catalog - Wetten.nl", actual.AlertDetail.Name);
            Assert.AreEqual("Test remark", actual.AlertDetail.Note);
            Assert.AreEqual("SOURCE_AND_CATALOG", actual.AlertDetail.SearchType);
            Assert.AreEqual("Wetten.nl (wetten.nl)", actual.AlertDetail.SearchText);
            Assert.AreEqual(null, actual.AlertDetail.AuthorText);
            Assert.AreEqual(null, actual.AlertDetail.NotText);
            Assert.AreEqual(null, actual.AlertDetail.TitleText);
            Assert.AreEqual(true, actual.AlertDetail.IsAlertCriteriaChanged);
            Assert.AreEqual(true, actual.AlertDetail.IsSiteChanged);
            Assert.AreEqual("20-4-2017 11:27", actual.AlertDetail.FromDate);
            Assert.AreEqual(new DateTime(2017, 4, 21, 11, 27, 43, DateTimeKind.Unspecified), actual.AlertDetail.AlertSent);
            Assert.AreEqual("9789013152944", actual.Sources.ElementAt(0).IsbnIssn);
            _mockApplicationUsageLogger.Verify(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test "Execute" method.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void ExecuteWithSortByCurrentContentTest()
        {
            //Arrange
            var request = new SourceAndCatalogAlertReplayRequest
            {
                UserId = 1,
                AlertSearch = new AlertSearch
                {
                    ViewId = "2c8e2c2a-7fb6-4a2a-ae35-486534caa867"
                },
                StartOffset = 0,
                SearchOption = new SearchOption
                {
                    IncludeSearchTypeInUrl = true
                },
                Sort = SourceSortOrder.CurrentContent,
                SearchText = "Wetten.nl (wetten.nl)"
            };
            request.Filters.AddRange(new List<string>
            {
                "Publisher:Kluwer",
                "Source_HF:0|500_Naslagwerken$$0|600_Boeken"
            });
            _mockAlertReplay.Setup(x => x.GetAlertIdByViewId(It.IsAny<string>())).Returns(1);
            _mockAlertRepository.Setup(x => x.GetAlertDetailForReplay(It.IsAny<int>())).Returns(GetAlertData());
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(new AppUserDTO
            {
                CompID = 4
            });
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(new List<string> { UserRole.LegalIntelligenceAdministrator });
            _mockAppUserRepository.Setup(x => x.GetCompanyNameByUser(It.IsAny<int>())).Returns("Test Company");
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(ResultParserTest.ResultTestForSortedData());
            _mockUserPreferencesRepository.Setup(x => x.GetShowSuggestionPreference(It.IsAny<int>())).Returns(true);
            _mockAlertReplay.Setup(x => x.GetAwarenessDetail(It.IsAny<string>())).Returns(new AlertReplayInfo());
            _mockAlertReplay.Setup(x => x.GetLatestAwarenessBoxDocumentTimeCreated(It.IsAny<string>())).Returns(new DateTime(2017, 4, 20, 11, 27, 43, DateTimeKind.Unspecified));
            _mockAwarenessSentRepository.Setup(x => x.GetAwarenessSent(It.IsAny<string>())).Returns(new DateTime(2017, 4, 21, 11, 27, 43, DateTimeKind.Unspecified));
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });
            _mockAccessCodeFilterProvider.Setup(x => x.GetFilterByUser(It.IsAny<int>(), It.IsAny<int>())).Returns("AccessCode:(\"_FREE_\")");
            _mockApplicationUsageLogger.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>())).Verifiable();

            //Act
            var actual = _target.Execute(request);

            //Assert
            Assert.AreEqual(500, actual.Count);
            Assert.AreEqual(2, actual.Sources.Count);
            Assert.AreEqual(2, actual.Navigation.Count);
            Assert.AreEqual(SourceSortOrder.CurrentContent, request.Sort);
            Assert.AreEqual(2, request.Filters.Count);
            Assert.AreEqual("SOURCE_AND_CATALOG", request.SearchType);
            Assert.AreEqual(true, request.SearchOption.PreventGrouping);
            Assert.IsNotNull(actual.AlertDetail);
            Assert.AreEqual("Source and catalog - Wetten.nl", actual.AlertDetail.Name);
            Assert.AreEqual("Test remark", actual.AlertDetail.Note);
            Assert.AreEqual("SOURCE_AND_CATALOG", actual.AlertDetail.SearchType);
            Assert.AreEqual("Wetten.nl (wetten.nl)", actual.AlertDetail.SearchText);
            Assert.AreEqual(null, actual.AlertDetail.AuthorText);
            Assert.AreEqual(null, actual.AlertDetail.NotText);
            Assert.AreEqual(null, actual.AlertDetail.TitleText);
            Assert.AreEqual(true, actual.AlertDetail.IsAlertCriteriaChanged);
            Assert.AreEqual(true, actual.AlertDetail.IsSiteChanged);
            Assert.AreEqual("20-4-2017 11:27", actual.AlertDetail.FromDate);
            Assert.AreEqual(new DateTime(2017, 4, 21, 11, 27, 43, DateTimeKind.Unspecified), actual.AlertDetail.AlertSent);
            Assert.AreEqual("9789013152944", actual.Sources.ElementAt(0).IsbnIssn);
            _mockApplicationUsageLogger.Verify(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test "Execute" method.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void ExecuteWithSortBySourceTitleTest()
        {
            //Arrange
            var request = new SourceAndCatalogAlertReplayRequest
            {
                UserId = 1,
                AlertSearch = new AlertSearch
                {
                    ViewId = "2c8e2c2a-7fb6-4a2a-ae35-486534caa867"
                },
                StartOffset = 0,
                SearchOption = new SearchOption
                {
                    IncludeSearchTypeInUrl = true
                },
                Sort = SourceSortOrder.Name,
                SearchText = "Wetten.nl (wetten.nl)"
            };
            _mockAlertReplay.Setup(x => x.GetAlertIdByViewId(It.IsAny<string>())).Returns(1);
            _mockAlertRepository.Setup(x => x.GetAlertDetailForReplay(It.IsAny<int>())).Returns(GetAlertData());
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(new AppUserDTO
            {
                CompID = 4
            });
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(new List<string> { UserRole.LegalIntelligenceAdministrator });
            _mockAppUserRepository.Setup(x => x.GetCompanyNameByUser(It.IsAny<int>())).Returns("Test Company");
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(ResultParserTest.ResultTestForSortedData());
            _mockUserPreferencesRepository.Setup(x => x.GetShowSuggestionPreference(It.IsAny<int>())).Returns(true);
            _mockAlertReplay.Setup(x => x.GetAwarenessDetail(It.IsAny<string>())).Returns(new AlertReplayInfo());
            _mockAlertReplay.Setup(x => x.GetLatestAwarenessBoxDocumentTimeCreated(It.IsAny<string>())).Returns(new DateTime(2017, 4, 20, 11, 27, 43, DateTimeKind.Unspecified));
            _mockAwarenessSentRepository.Setup(x => x.GetAwarenessSent(It.IsAny<string>())).Returns(new DateTime(2017, 4, 21, 11, 27, 43, DateTimeKind.Unspecified));
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });
            _mockAccessCodeFilterProvider.Setup(x => x.GetFilterByUser(It.IsAny<int>(), It.IsAny<int>())).Returns("AccessCode:(\"_FREE_\")");
            _mockApplicationUsageLogger.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>())).Verifiable();

            //Act
            var actual = _target.Execute(request);

            //Assert
            Assert.AreEqual(500, actual.Count);
            Assert.AreEqual(2, actual.Sources.Count);
            Assert.AreEqual(2, actual.Navigation.Count);
            Assert.AreEqual(SourceSortOrder.Name, request.Sort);
            Assert.AreEqual(0, request.Filters.Count);
            Assert.AreEqual("SOURCE_AND_CATALOG", request.SearchType);
            Assert.AreEqual(true, request.SearchOption.PreventGrouping);
            Assert.IsNotNull(actual.AlertDetail);
            Assert.AreEqual("Source and catalog - Wetten.nl", actual.AlertDetail.Name);
            Assert.AreEqual("Test remark", actual.AlertDetail.Note);
            Assert.AreEqual("SOURCE_AND_CATALOG", actual.AlertDetail.SearchType);
            Assert.AreEqual("Wetten.nl (wetten.nl)", actual.AlertDetail.SearchText);
            Assert.AreEqual(null, actual.AlertDetail.AuthorText);
            Assert.AreEqual(null, actual.AlertDetail.NotText);
            Assert.AreEqual(null, actual.AlertDetail.TitleText);
            Assert.AreEqual(true, actual.AlertDetail.IsAlertCriteriaChanged);
            Assert.AreEqual(true, actual.AlertDetail.IsSiteChanged);
            Assert.AreEqual("20-4-2017 11:27", actual.AlertDetail.FromDate);
            Assert.AreEqual(new DateTime(2017, 4, 21, 11, 27, 43, DateTimeKind.Unspecified), actual.AlertDetail.AlertSent);
            Assert.AreEqual("9789013152944", actual.Sources.ElementAt(0).IsbnIssn);
            _mockApplicationUsageLogger.Verify(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test "Execute" method.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void ExecuteWithPagingTest()
        {
            //Arrange
            var request = new SourceAndCatalogAlertReplayRequest
            {
                UserId = 1,
                AlertSearch = new AlertSearch
                {
                    ViewId = "2c8e2c2a-7fb6-4a2a-ae35-486534caa867"
                },
                StartOffset = 20,
                SearchOption = new SearchOption
                {
                    IncludeSearchTypeInUrl = true
                },
                Sort = SourceSortOrder.PublicationDate,
                SearchText = "Wetten.nl (wetten.nl)"
            };
            _mockAlertReplay.Setup(x => x.GetAlertIdByViewId(It.IsAny<string>())).Returns(1);
            _mockAlertRepository.Setup(x => x.GetAlertDetailForReplay(It.IsAny<int>())).Returns(GetAlertData());
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(new AppUserDTO
            {
                CompID = 4
            });
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(new List<string> { UserRole.LegalIntelligenceAdministrator });
            _mockAppUserRepository.Setup(x => x.GetCompanyNameByUser(It.IsAny<int>())).Returns("Test Company");
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(ResultParserTest.ResultTestForSortedData());
            _mockUserPreferencesRepository.Setup(x => x.GetShowSuggestionPreference(It.IsAny<int>())).Returns(true);
            _mockAlertReplay.Setup(x => x.GetAwarenessDetail(It.IsAny<string>())).Returns(new AlertReplayInfo());
            _mockAlertReplay.Setup(x => x.GetLatestAwarenessBoxDocumentTimeCreated(It.IsAny<string>())).Returns(new DateTime(2017, 4, 20, 11, 27, 43, DateTimeKind.Unspecified));
            _mockAwarenessSentRepository.Setup(x => x.GetAwarenessSent(It.IsAny<string>())).Returns(new DateTime(2017, 4, 21, 11, 27, 43, DateTimeKind.Unspecified));
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });
            _mockAccessCodeFilterProvider.Setup(x => x.GetFilterByUser(It.IsAny<int>(), It.IsAny<int>())).Returns("AccessCode:(\"_FREE_\")");
            _mockApplicationUsageLogger.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>())).Verifiable();

            //Act
            var actual = _target.Execute(request);

            //Assert
            Assert.AreEqual(500, actual.Count);
            Assert.AreEqual(2, actual.Sources.Count);
            Assert.AreEqual(2, actual.Navigation.Count);
            Assert.AreEqual(SourceSortOrder.PublicationDate, request.Sort);
            Assert.AreEqual(0, request.Filters.Count);
            Assert.AreEqual("SOURCE_AND_CATALOG", request.SearchType);
            Assert.AreEqual(true, request.SearchOption.PreventGrouping);
            Assert.AreEqual("9789013152944", actual.Sources.ElementAt(0).IsbnIssn);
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
            var request = new SourceAndCatalogAlertReplayRequest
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
            _mockAlertReplay.Setup(x => x.GetAlertIdByViewId(It.IsAny<string>())).Returns(2);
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
            Assert.AreEqual(ResponseStatus.NoAccess, actual.Status);
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the alert data.
        /// </summary>
        /// <returns>Returns alert data</returns>
        private static DataSet GetAlertData()
        {
            var data = new DataSet { Locale = CultureInfo.InvariantCulture };
            var table = GetAlertStructure();
            var row = table.NewRow();
            row["ID"] = 1;
            row["UserID"] = 1;
            row["Name"] = "Source and catalog - Wetten.nl";
            row["Remarks"] = "Test remark";
            row["SearchType"] = "SOURCE_AND_CATALOG";
            row["SaveDate"] = new DateTime(2017, 4, 24, 11, 27, 43, DateTimeKind.Unspecified);
            row["SearchInfo"] = "<all><SearchText><![CDATA[Wetten.nl (wetten.nl)]]></SearchText><SortBy><![CDATA[PUBLICATIONDATE]]></SortBy><BreadCrumb><![CDATA[Alle bronnen > zoekterm : Wetten.nl (wetten.nl)]]></BreadCrumb></all>";
            row["Frequency"] = "W";
            row["CompID"] = 2;
            row["SiteCode"] = "TI";
            table.Rows.Add(row);
            data.Tables.Add(table);
            return data;
        }

        /// <summary>
        /// Gets the alert structure.
        /// </summary>
        /// <returns>Returns alert data structure</returns>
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
            table.Columns.Add("Frequency", typeof(string));
            table.Columns.Add("CompID", typeof(int));
            table.Columns.Add("SiteCode", typeof(string));
            return table.Clone();
        }

        #endregion
    }
}