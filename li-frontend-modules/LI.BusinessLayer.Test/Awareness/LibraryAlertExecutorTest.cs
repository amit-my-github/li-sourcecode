using LI.BusinessLayer.Awareness;
using LI.BusinessLayer.Digibieb;
using LI.BusinessLayer.Search;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Core.Search.Navigation;
using LI.Core.Solr.Field;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Awareness;
using LI.Data.Repository.Company;
using LI.Data.Repository.Dossier;
using LI.Data.Repository.Publisher;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.Digibieb.DigibiebNavigation;
using LI.Model.BusinessModel.Search;
using LI.Model.BusinessModel.SearchV2;
using LI.SolrClient;
using LI.SolrClient.Configuration;
using LI.SolrClient.Results;
using LI.SolrClient.Search;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;

namespace LI.BusinessLayer.Test.Awareness
{
    /// <summary>
    /// Library book searcher test
    /// </summary>
    [TestClass]
    public class LibraryAlertExecutorTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private ISearchExecutor _target;

        /// <summary>
        /// The mock solr document parser
        /// </summary>
        private Mock<ISolrDocumentParser> _mockSolrDocumentParser;

        /// <summary>
        /// The alert executor unit of work
        /// </summary>
        private IAlertExecutorUnitOfWork _alertExecutorUnitOfWork;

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
        /// The mock company access repository
        /// </summary>
        private Mock<ICompanyAccessRepository> _mockCompanyAccessRepository;

        /// <summary>
        /// The mock solr searcher
        /// </summary>
        private Mock<ISolrSearcher> _mockSolrSearcher;

        /// <summary>
        /// The mock awareness sent provider
        /// </summary>
        private Mock<IAwarenessSentProvider> _mockAwarenessSentProvider;

        /// <summary>
        /// The mock book license repository
        /// </summary>
        private Mock<IBookLicenseRepository> _mockBookLicenseRepository;

        /// <summary>
        /// The mock digibieb navigation parser
        /// </summary>
        private Mock<IDigibiebNavigationParser> _mockDigibiebNavigationParser;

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
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            const string subSiteCode = "LI";
            _mockSolrSearcher = new Mock<ISolrSearcher>();
            _mockSolrDocumentParser = new Mock<ISolrDocumentParser>();
            _mockAppUserRepository = new Mock<IAppUserRepository>();
            _mockAlertRepository = new Mock<IAlertRepository>();
            _mockSharedAlertRepository = new Mock<ISharedAlertRepository>();
            _mockUserPreferencesRepository = new Mock<IUserPreferencesRepository>();
            _mockAppUserRoleRepository = new Mock<IAppUserRoleRepository>();
            _mockAwarenessSentRepository = new Mock<IAwarenessSentRepository>();
            _mockDossierRepository = new Mock<IDossierRepository>();
            _mockPublicationTitlesRepository = new Mock<IPublicationTitlesRepository>();
            _mockAwarenessSentProvider = new Mock<IAwarenessSentProvider>();
            _mockBookLicenseRepository = new Mock<IBookLicenseRepository>();
            _mockDigibiebNavigationParser = new Mock<IDigibiebNavigationParser>();
            _mockCompanyAccessRepository = new Mock<ICompanyAccessRepository>();
            _mockUserLevelAccessRepository = new Mock<IUserLevelAccessRepository>();
            _alertExecutorUnitOfWork = new AlertExecutorUnitOfWork(_mockAlertRepository.Object, _mockAppUserRepository.Object, _mockSharedAlertRepository.Object, _mockUserPreferencesRepository.Object, _mockAppUserRoleRepository.Object, _mockAwarenessSentRepository.Object, _mockPublicationTitlesRepository.Object, _mockDossierRepository.Object, _mockBookLicenseRepository.Object, _mockCompanyAccessRepository.Object, _mockUserLevelAccessRepository.Object);
            _target = new LibraryAlertExecutor(subSiteCode, _mockSolrSearcher.Object, _alertExecutorUnitOfWork, _mockSolrDocumentParser.Object, _mockAwarenessSentProvider.Object, _mockDigibiebNavigationParser.Object)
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
        /// Scenario: Test "Execute" method for Selector and library book search.
        /// Expectation: Result should be match with expected result like document count, searchtext. 
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void ExecuteTest()
        {
            //Arrange
            QueryBuilder actualQueryBuilder = null;
            var navigationGroups = new List<DigibiebNavigationGroup>
            {
                new DigibiebNavigationGroup
                {
                    Field = SearchIndex.Publisher,
                    DisplayText = "Publisher",
                    SortingPriority = 2,
                },
                new DigibiebNavigationGroup
                {
                    Field = SearchIndex.LawArea,
                    DisplayText = "LawArea",
                    SortingPriority = 3,
                }
            };
            var navigationResult = new DigibiebNavigationResult();
            navigationResult.NavigationGroups.AddRange(navigationGroups);
            navigationGroups.ElementAt(0).NavigationItems.AddRange(new List<DigibiebNavigationItem>() { new DigibiebNavigationItem() { DisplayText = "Kluwer", Count = 10 } });
            navigationGroups.ElementAt(1).NavigationItems.AddRange(new List<DigibiebNavigationItem>()
            {
                new DigibiebNavigationItem() {DisplayText = "Bouwrecht", Count = 5},
                new DigibiebNavigationItem() {DisplayText = "Mededinging", Count = 5}
            });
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
            _mockAlertRepository.Setup(x => x.GetAlertDetailWithAccessData(It.IsAny<int>(), It.IsAny<int>())).Returns(GetAlertsData);
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Callback((SolrConfiguration configuration, QueryBuilder queryBuilder) => { actualQueryBuilder = queryBuilder; }).Returns(LibrarySolrResult);
            _mockSolrDocumentParser.Setup(x => x.Parse(It.IsAny<ICollection<SolrDocument>>())).Returns(LibraryBookDocuments);
            _mockDigibiebNavigationParser.SetupGet(ex => ex.GroupSortingPriority).Returns(() => new Dictionary<string, int>());
            _mockDigibiebNavigationParser.Setup(x => x.Parse(It.IsAny<SolrResult>())).Returns(navigationResult);

            //Act
            var actual = _target.Execute(request);

            //Assert
            Assert.AreEqual(2, actual.Count);
            Assert.AreEqual(2, actual.Documents.Count);
            Assert.AreEqual("DRUK", request.SearchText);
            Assert.AreEqual(LibrarySortOrder.PublicationDateAsc, request.Sort);
            Assert.AreEqual(2, actual.NavigationGroups.Count, "Navigation group count should be same");
            Assert.IsNotNull(actualQueryBuilder);
            Assert.IsNotNull(actualQueryBuilder.ShardParameters);
            Assert.AreEqual(ShardSeparator.LoadBalance, actualQueryBuilder.ShardParameters.Separator);
            Assert.AreEqual(3, actualQueryBuilder.ShardParameters.Shards.Count);
        }

        /// <summary>
        /// Scenario: Test method is verifying handling of null request parameter.
        /// Expectation: Expected result count should be same. 
        ///</summary>
        [TestMethod]
        public void ExecuteSearchRequestTest()
        {
            //Act
            var actual = _target.Execute(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Documents.Count, "Document Count should be same");
        }

        /// <summary>
        /// Scenario: Test "Execute" method for Selector when alert creation date is bigger than publication date filter.
        /// Expectation: Result should be match with expected result like document count,search text. 
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void ExecuteMinimumPublicationTest()
        {
            //Arrange
            QueryBuilder actualQueryBuilder = null;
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
            _mockAlertRepository.Setup(x => x.GetAlertDetailWithAccessData(It.IsAny<int>(), It.IsAny<int>())).Returns(Alerts);
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Callback((SolrConfiguration configuration, QueryBuilder queryBuilder) => { actualQueryBuilder = queryBuilder; }).Returns(LibrarySolrResult);
            _mockSolrDocumentParser.Setup(x => x.Parse(It.IsAny<ICollection<SolrDocument>>())).Returns(LibraryBookDocuments);
            _mockDigibiebNavigationParser.SetupGet(ex => ex.GroupSortingPriority).Returns(() => GroupSortingPriority);

            //Act
            var actual = _target.Execute(request);

            //Assert
            Assert.AreEqual(2, actual.Count);
            Assert.AreEqual(2, actual.Documents.Count);
            Assert.AreEqual("*", request.SearchText);
            Assert.AreEqual(LibrarySortOrder.PublicationDateAsc, request.Sort);
            Assert.IsNotNull(actualQueryBuilder);
            Assert.IsNotNull(actualQueryBuilder.ShardParameters);
            Assert.AreEqual(ShardSeparator.LoadBalance, actualQueryBuilder.ShardParameters.Separator);
            Assert.AreEqual(3, actualQueryBuilder.ShardParameters.Shards.Count);
        }

        /// <summary>
        /// Scenario: This method is verifying new books.
        /// Expectation: Result should contain new books. 
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void AlertExecutionWithNewTest()
        {
            //Arrange
            var request = new SearchRequest
            {
                UserId = 1,
                AlertSearch = new AlertSearch
                {
                    ExecutionMode = AwarenessExecutionMode.New,
                    AlertId = 1,
                    LastSearchDate = new DateTime(2017, 4, 20, 13, 34, 23)
                }
            };
            QueryBuilder actualQueryBuilder = null;
            _mockAlertRepository.Setup(x => x.GetAlertDetailWithAccessData(It.IsAny<int>(), It.IsAny<int>())).Returns(AlertInfo);
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Callback((SolrConfiguration configuration, QueryBuilder queryBuilder) => { actualQueryBuilder = queryBuilder; }).Returns(LibraryDocuments);
            _mockSolrDocumentParser.Setup(x => x.Parse(It.IsAny<ICollection<SolrDocument>>())).Returns(LibraryV2Documents);
            _mockAlertRepository.Setup(x => x.UpdateLastSearchDate(It.IsAny<int>()));
            _mockDigibiebNavigationParser.SetupGet(ex => ex.GroupSortingPriority).Returns(() => GroupSortingPriority);

            //Act
            var actual = _target.Execute(request);

            //Assert
            Assert.AreEqual(2, actual.Count);
            Assert.AreEqual(2, actual.Documents.Count);
            Assert.AreEqual("*", request.SearchText);
            Assert.AreEqual(LibrarySortOrder.PublicationDateDesc, request.Sort);
            Assert.IsNotNull(actualQueryBuilder);
            Assert.IsNull(actualQueryBuilder.ShardParameters);
        }

        /// <summary>
        /// Scenario: This method is verifying new books with execution mode set as days.
        /// Expectation: Result should be match with expected result like document count,search text. 
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void AlertExecutionWithDaysTest()
        {
            //Arrange
            var request = new SearchRequest
            {
                UserId = 1,
                AlertSearch = new AlertSearch
                {
                    ExecutionMode = AwarenessExecutionMode.Days,
                    AlertId = 1,
                    Days = 1
                }
            };
            request.Filters.Add("Publisher:Ars Aequi");
            QueryBuilder actualQueryBuilder = null;
            _mockAlertRepository.Setup(x => x.GetAlertDetailWithAccessData(It.IsAny<int>(), It.IsAny<int>())).Returns(Alerts);
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Callback((SolrConfiguration configuration, QueryBuilder queryBuilder) => { actualQueryBuilder = queryBuilder; }).Returns(LibrarySolrResult);
            _mockSolrDocumentParser.Setup(x => x.Parse(It.IsAny<ICollection<SolrDocument>>())).Returns(LibraryBookDocuments);
            _mockDigibiebNavigationParser.SetupGet(ex => ex.GroupSortingPriority).Returns(() => GroupSortingPriority);

            //Act
            var actual = _target.Execute(request);

            //Assert
            Assert.AreEqual(2, actual.Count);
            Assert.AreEqual(2, actual.Documents.Count);
            Assert.AreEqual("*", request.SearchText);
            Assert.AreEqual(LibrarySortOrder.PublicationDateAsc, request.Sort);
            Assert.IsNotNull(actualQueryBuilder);
            Assert.IsNull(actualQueryBuilder.ShardParameters);
        }

        /// <summary>
        /// Scenario: This method is verifying new books after last alert sent.
        /// Expectation: Result should be match with expected result like document count,search text. 
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void AlertExecutionWithSinceLastAlertSentTest()
        {
            //Arrange
            var request = new SearchRequest
            {
                UserId = 1,
                AlertSearch = new AlertSearch
                {
                    ExecutionMode = AwarenessExecutionMode.NewSinceLastAlertSent,
                    AlertId = 1,
                    LastSearchDate = new DateTime(2017, 4, 20, 13, 34, 23)
                }
            };
            _mockAlertRepository.Setup(x => x.GetAlertDetailWithAccessData(It.IsAny<int>(), It.IsAny<int>())).Returns(Alerts);
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(LibrarySolrResult);
            _mockSolrDocumentParser.Setup(x => x.Parse(It.IsAny<ICollection<SolrDocument>>())).Returns(LibraryBookDocuments);
            _mockDigibiebNavigationParser.SetupGet(ex => ex.GroupSortingPriority).Returns(() => GroupSortingPriority);

            //Act
            var actual = _target.Execute(request);

            //Assert
            Assert.AreEqual(2, actual.Count);
            Assert.AreEqual(2, actual.Documents.Count);
            Assert.AreEqual("*", request.SearchText);
            Assert.AreEqual(LibrarySortOrder.PublicationDateAsc, request.Sort);
        }

        /// <summary>
        /// Scenario: This method is verifying new books after last alert sent.
        /// Expectation: Result should be match with expected result like document count,search text. 
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void AlertExecutionWithNewSinceLastAlertSentTest()
        {
            //Arrange
            var request = new SearchRequest
            {
                UserId = 1,
                AlertSearch = new AlertSearch
                {
                    ExecutionMode = AwarenessExecutionMode.NewSinceLastAlertSent,
                    AlertId = 1,
                }
            };
            _mockAlertRepository.Setup(x => x.GetAlertDetailWithAccessData(It.IsAny<int>(), It.IsAny<int>())).Returns(AlertNew);
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(LibrarySolrResult);
            _mockSolrDocumentParser.Setup(x => x.Parse(It.IsAny<ICollection<SolrDocument>>())).Returns(LibraryBookDocuments);
            _mockAwarenessSentProvider.Setup(x => x.GetOldAwarenessLastTimeChecked(It.IsAny<int>(), It.IsAny<int>())).Returns((DateTime?)null);
            _mockDigibiebNavigationParser.SetupGet(ex => ex.GroupSortingPriority).Returns(() => GroupSortingPriority);

            //Act
            var actual = _target.Execute(request);

            //Assert
            Assert.AreEqual(2, actual.Count);
            Assert.AreEqual(2, actual.Documents.Count);
            Assert.AreEqual("*", request.SearchText);
            Assert.AreEqual(LibrarySortOrder.SourceTitle, request.Sort);
            _mockAwarenessSentProvider.Verify(x => x.GetOldAwarenessLastTimeChecked(It.IsAny<int>(), It.IsAny<int>()), Times.Once);
        }

        /// <summary>
        /// Scenario: This method is verifying new books after last alert sent with revised alert mechanism.
        /// Expectation: Result should be match with expected result like document count,search text. 
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void AlertExecutionWithNewSinceLastAlertSentWithRevisedAlertMechanismTest()
        {
            //Arrange
            var request = new SearchRequest
            {
                UserId = 1,
                AlertSearch = new AlertSearch
                {
                    ExecutionMode = AwarenessExecutionMode.NewSinceLastAlertSent,
                    AlertId = 1,
                }
            };
            _mockAlertRepository.Setup(x => x.GetAlertDetailWithAccessData(It.IsAny<int>(), It.IsAny<int>())).Returns(AlertNew);
            _mockAwarenessSentProvider.Setup(x => x.GetLatestViewId(It.IsAny<int>(), It.IsAny<int>())).Returns(new AwarenessSentDTO { ViewId = "5e53a88a-1960-4d1d-b5fb-ae715c973c1a", TimeSent = new DateTime(2019, 01, 02, 11, 45, 20) });
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(LibrarySolrResult);
            _mockSolrDocumentParser.Setup(x => x.Parse(It.IsAny<ICollection<SolrDocument>>())).Returns(LibraryBookDocuments);
            _mockAwarenessSentProvider.Setup(x => x.GetAwarenessLastTimeChecked(It.IsAny<string>())).Returns((DateTime?)null);
            _mockDigibiebNavigationParser.SetupGet(ex => ex.GroupSortingPriority).Returns(() => GroupSortingPriority);

            //Act
            var actual = _target.Execute(request);

            //Assert
            Assert.AreEqual(2, actual.Count);
            Assert.AreEqual(2, actual.Documents.Count);
            Assert.AreEqual("*", request.SearchText);
            Assert.AreEqual(LibrarySortOrder.SourceTitle, request.Sort);
            _mockAwarenessSentProvider.Verify(x => x.GetAwarenessLastTimeChecked(It.IsAny<string>()), Times.Once);
        }

        /// <summary>
        /// Scenario: This method is verifying publication date filter
        /// with feature flag.
        /// Expectation: Result should be match with expected result like document count,search text. 
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void AlertExecutionPublicationDateFeatureEnableTest()
        {
            //Arrange
            var request = new SearchRequest
            {
                UserId = 1,
                AlertSearch = new AlertSearch
                {
                    ExecutionMode = AwarenessExecutionMode.NewSinceLastAlertSent,
                    AlertId = 1,
                }
            };
            QueryBuilder actualQueryBuilder = null;
            _mockAlertRepository.Setup(x => x.GetAlertDetailWithAccessData(It.IsAny<int>(), It.IsAny<int>())).Returns(AlertDateCreatedOrModified);
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Callback((SolrConfiguration configuration, QueryBuilder queryBuilder) => { actualQueryBuilder = queryBuilder; }).Returns(LibrarySolrResult);
            _mockSolrDocumentParser.Setup(x => x.Parse(It.IsAny<ICollection<SolrDocument>>())).Returns(LibraryBookDocuments);
            _mockAwarenessSentProvider.Setup(x => x.GetOldAwarenessLastTimeChecked(It.IsAny<int>(), It.IsAny<int>())).Returns((DateTime?)null);
            _mockDigibiebNavigationParser.SetupGet(ex => ex.GroupSortingPriority).Returns(() => GroupSortingPriority);

            //Act
            var actual = _target.Execute(request);

            //Assert
            Assert.AreEqual(2, actual.Count);
            Assert.AreEqual(2, actual.Documents.Count);
            Assert.AreEqual("*", request.SearchText);
            Assert.AreEqual(LibrarySortOrder.SourceTitle, request.Sort);
            Assert.IsNotNull(actualQueryBuilder);
            Assert.IsNull(actualQueryBuilder.ShardParameters);
        }

        /// <summary>
        /// Scenario: Test method is verifying Purchased via shop filter.
        /// Expectation: Expected result has same document count. 
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void AlertSelectorPurchasedFilterTest()
        {
            //Arrange
            QueryBuilder actualQueryBuilder = null;
            var request = new SearchRequest
            {
                UserId = 1,
                AlertSearch = new AlertSearch
                {
                    ExecutionMode = AwarenessExecutionMode.Selector,
                    AlertId = 1
                }
            };
            _mockAlertRepository.Setup(x => x.GetAlertDetailWithAccessData(It.IsAny<int>(), It.IsAny<int>())).Returns(AlertWithPurchasedFilter);
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Callback((SolrConfiguration configuration, QueryBuilder queryBuilder) => { actualQueryBuilder = queryBuilder; }).Returns(PurchasedSolrResult);
            _mockSolrDocumentParser.Setup(x => x.Parse(It.IsAny<ICollection<SolrDocument>>())).Returns(PurchasedParseResult);
            _mockBookLicenseRepository.Setup(x => x.GetPurchasedBookTitlesIds(It.IsAny<int>(), It.IsAny<DateTime?>())).Returns(new List<int?> { 12345, 123456 });
            _mockAwarenessSentProvider.Setup(x => x.GetLastDocumentAddedDate(It.IsAny<int>())).Returns(new DateTime(2020, 12, 31, 01, 59, 59));
            _mockDigibiebNavigationParser.SetupGet(ex => ex.GroupSortingPriority).Returns(() => GroupSortingPriority);

            //Act
            var actual = _target.Execute(request);

            //Assert
            Assert.AreEqual(2, actual.Count);
            Assert.AreEqual(2, actual.Documents.Count);
            Assert.IsNotNull(actualQueryBuilder);
            Assert.IsNotNull(actualQueryBuilder.ShardParameters);
            Assert.AreEqual(ShardSeparator.LoadBalance, actualQueryBuilder.ShardParameters.Separator);
            Assert.AreEqual(3, actualQueryBuilder.ShardParameters.Shards.Count);
        }

        /// <summary>
        /// Scenario: Test method is verifying alert execution mode all option.
        /// Expectation: Expected result should be same. 
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void AlertExecutionAllPurchasedFilterTest()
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
            QueryBuilder actualQueryBuilder = null;
            _mockAlertRepository.Setup(x => x.GetAlertDetailWithAccessData(It.IsAny<int>(), It.IsAny<int>())).Returns(AlertWithPurchasedFilter);
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Callback((SolrConfiguration configuration, QueryBuilder queryBuilder) => { actualQueryBuilder = queryBuilder; }).Returns(PurchasedSolrResult);
            _mockSolrDocumentParser.Setup(x => x.Parse(It.IsAny<ICollection<SolrDocument>>())).Returns(PurchasedParseResult);
            _mockBookLicenseRepository.Setup(x => x.GetPurchasedBookTitlesIds(It.IsAny<int>(), It.IsAny<DateTime?>())).Returns(new List<int?> { 12345, 123456 });
            _mockAwarenessSentProvider.Setup(x => x.GetLastDocumentAddedDate(It.IsAny<int>())).Returns(new DateTime(2020, 12, 31, 01, 59, 59));
            _mockDigibiebNavigationParser.SetupGet(ex => ex.GroupSortingPriority).Returns(() => GroupSortingPriority);

            //Act
            var actual = _target.Execute(request);

            //Assert
            Assert.AreEqual(2, actual.Count);
            Assert.AreEqual(2, actual.Documents.Count);
            Assert.IsNotNull(actualQueryBuilder);
            Assert.IsNull(actualQueryBuilder.ShardParameters);
        }

        /// <summary>
        /// Scenario: Test method is verifying Purchased via shop filter with solr shards.
        /// Expectation: Expected result has same document count. 
        ///</summary>
        [TestMethod]
        public void AlertSelectorPurchasedFilterWithSolrShardsTest()
        {
            //Arrange
            QueryBuilder actualQueryBuilder = null;
            var request = new SearchRequest
            {
                UserId = 1,
                AlertSearch = new AlertSearch
                {
                    ExecutionMode = AwarenessExecutionMode.Selector,
                    AlertId = 1
                }
            };

            _mockAlertRepository.Setup(x => x.GetAlertDetailWithAccessData(It.IsAny<int>(), It.IsAny<int>())).Returns(AlertWithPurchasedFilter);
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Callback((SolrConfiguration configuration, QueryBuilder queryBuilder) => { actualQueryBuilder = queryBuilder; }).Returns(PurchasedSolrResult);
            _mockSolrDocumentParser.Setup(x => x.Parse(It.IsAny<ICollection<SolrDocument>>())).Returns(PurchasedParseResult);
            _mockBookLicenseRepository.Setup(x => x.GetPurchasedBookTitlesIds(It.IsAny<int>(), It.IsAny<DateTime?>())).Returns(new List<int?> { 12345, 123456 });
            _mockAwarenessSentProvider.Setup(x => x.GetLastDocumentAddedDate(It.IsAny<int>())).Returns(new DateTime(2020, 12, 31, 01, 59, 59));
            _mockDigibiebNavigationParser.SetupGet(ex => ex.GroupSortingPriority).Returns(() => GroupSortingPriority);

            //Act
            var actual = _target.Execute(request);

            //Assert
            Assert.AreEqual(2, actual.Count);
            Assert.AreEqual(2, actual.Documents.Count);
            Assert.IsNotNull(actualQueryBuilder);
            Assert.IsNotNull(actualQueryBuilder.ShardParameters);
            Assert.AreEqual(ShardSeparator.LoadBalance, actualQueryBuilder.ShardParameters.Separator);
            Assert.AreEqual(3, actualQueryBuilder.ShardParameters.Shards.Count);
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the library solr result.
        /// </summary>
        /// <value>
        /// The library solr result.
        /// </value>
        private static SolrResult LibrarySolrResult
        {
            get
            {
                return new SolrResult
                {
                    NumberFound = 2,
                    Documents = new List<SolrDocument>
                    {
                        new SolrDocument
                        {
                            Fields = new List<DocumentField>
                            {
                                new DocumentField(SearchIndex.Publisher, "Ars Aequi"),
                                new DocumentField(SearchIndex.LawArea, new[] {"Algemeen"}),
                                new DocumentField(SearchIndex.AccessCode, new[] {"DIGIBIEB_9789013150991"}),
                                new DocumentField(SearchIndex.Authors, new[] {"Boetzelaer van-Gulyas, I.A.M."}),
                                new DocumentField(SearchIndex.Source, new[] {"Basisboek Socialezekerheidsrecht 2018 - druk: onbekend"}),
                                new DocumentField(SearchIndex.IsbnIssn, "9789013150991"),
                                new DocumentField(SearchIndex.TitleText, "Basisboek Socialezekerheidsrecht 2018 - druk: onbekend"),
                                new DocumentField(SearchIndex.SummaryText, "Basisboek Socialezekerheidsrecht 2018 wijst u als student of (rechts)hulpverlener gemakkelijk de weg binnen het lastige rechtsgebied dat socialezekerheidsrecht heet. De belangrijkste onderwerpen in de Nederlandse sociale zekerheid? en de aanpak hiervan door de (decentrale) overheid? komen aan bod. Het gaat dan om: kinderen, ouderdom, overlijden, gezondheid, zorg en ondersteuning, ziekte, arbeidsongeschiktheid, werkloosheid, behoeftigheid, re-integratie en handhaving. Vanuit de praktijkDe wet- en regelgeving in deze jaarlijkse uitgave gaat leven door de rijke casuïstiek. De auteur schreef de teksten vanuit de praktijk? dus met een duidelijk oog voor mogelijk lastige punten in wet- en regelgeving waar u onherroepelijk tegenaan loopt. Elk hoofdstuk is volgens een vast stramien opgebouwd: inleiding, uitvoering en aanvraag, voorwaarden, ingang, hoogte en duur, beëindiging, verplichtingen en jurisprudentie. Het eind van elk hoofdstuk bevat een korte samenvatting, gepresenteerd in overzichtelijke schema?s.Ten opzichte van de editie 2017 is wet- en regelgeving geactualiseerd en recente jurisprudentie toegevoegd, inclusief een aantal voorbeeldbeschikkingen. Met recht een praktisch, helder basisboek wanneer u studie- of beroepsmatig aan de slag wilt (of moet) met socialezekerheidsrecht."),
                                new DocumentField(SearchIndex.BookPrice, 100.00f),
                                new DocumentField(SearchIndex.Timestamp, "2019-05-23T18:30:00.000Z")
                            }
                        },
                        new SolrDocument
                        {
                            Fields = new List<DocumentField>
                            {
                                new DocumentField(SearchIndex.Publisher, "Ars Aequi"),
                                new DocumentField(SearchIndex.LawArea, new[] {"Arbeids/Sociaal Recht"}),
                                new DocumentField(SearchIndex.AccessCode, new[] {"DIGIBIEB_9789013144592"}),
                                new DocumentField(SearchIndex.Authors, new[] {"Haas, F.J.P.M."}),
                                new DocumentField(SearchIndex.Source, new[] {"Bestuurlijke boeten in het belastingrecht - druk: onbekend"}),
                                new DocumentField(SearchIndex.IsbnIssn, "9789013144592"),
                                new DocumentField(SearchIndex.TitleText, "Bestuurlijke boeten in het belastingrecht - druk: onbekend"),
                                new DocumentField(SearchIndex.SummaryText, "Het erfrecht is voortdurend in beweging. Dit maakt het voor u een serieuze uitdaging om continu op de hoogte te blijven. Compendium Erfrecht helpt u daarbij. In deze uitgave vindt u een systematische uitwerking van het actuele erfrecht. Tevens vindt u per onderdeel kort aangegeven hoe de desbetreffende regel onder oud recht luidde. Zo ziet u in een handomdraai wat er is veranderd. Het erfrecht verhelderdDe bundel staat stil bij de nalatenschap als gemeenschap, waaronder de problematiek van de verdeling daarvan. Net als in eerdere drukken van dit compendium wordt ten slotte een hoofdstuk gewijd aan de belasting die geheven wordt ter zake van erfrechtelijke verkrijgingen, te weten de erfbelasting. Verwijzingen naar literatuur en jurisprudentie maken dit compendium een compleet naslagwerk en kunnen tevens het startpunt vormen naar meer gespecialiseerde erfrechtelijke literatuur. Dit maakt de bundel uitermate geschikt voor zowel studie als praktijk."),
                                new DocumentField(SearchIndex.BookPrice, 150f),
                                new DocumentField(SearchIndex.Timestamp, "2019-05-23T18:30:00.000Z")
                            }
                        }
                    }
                };
            }
        }

        /// <summary>
        /// Gets the library solr result.
        /// </summary>
        /// <value>
        /// The library solr result.
        /// </value>
        private static SolrResult LibraryDocuments
        {
            get
            {
                return new SolrResult
                {
                    NumberFound = 2,
                    Documents = new List<SolrDocument>
                    {
                        new SolrDocument
                        {
                            Fields = new List<DocumentField>
                            {
                                new DocumentField(SearchIndex.Publisher, "Ars Aequi"),
                                new DocumentField(SearchIndex.LawArea, new[] {"Algemeen"}),
                                new DocumentField(SearchIndex.AccessCode, new[] {"DIGIBIEB_9789013150991"}),
                                new DocumentField(SearchIndex.Authors, new[] {"Boetzelaer van-Gulyas, I.A.M."}),
                                new DocumentField(SearchIndex.Source, new[] {"Basisboek Socialezekerheidsrecht 2018 - druk: onbekend"}),
                                new DocumentField(SearchIndex.IsbnIssn, "9789013150991"),
                                new DocumentField(SearchIndex.TitleText, "Basisboek Socialezekerheidsrecht 2018 - druk: onbekend"),
                                new DocumentField(SearchIndex.SummaryText, "Basisboek Socialezekerheidsrecht 2018 wijst u als student of (rechts)hulpverlener gemakkelijk de weg binnen het lastige rechtsgebied dat socialezekerheidsrecht heet. De belangrijkste onderwerpen in de Nederlandse sociale zekerheid? en de aanpak hiervan door de (decentrale) overheid? komen aan bod. Het gaat dan om: kinderen, ouderdom, overlijden, gezondheid, zorg en ondersteuning, ziekte, arbeidsongeschiktheid, werkloosheid, behoeftigheid, re-integratie en handhaving. Vanuit de praktijkDe wet- en regelgeving in deze jaarlijkse uitgave gaat leven door de rijke casuïstiek. De auteur schreef de teksten vanuit de praktijk? dus met een duidelijk oog voor mogelijk lastige punten in wet- en regelgeving waar u onherroepelijk tegenaan loopt. Elk hoofdstuk is volgens een vast stramien opgebouwd: inleiding, uitvoering en aanvraag, voorwaarden, ingang, hoogte en duur, beëindiging, verplichtingen en jurisprudentie. Het eind van elk hoofdstuk bevat een korte samenvatting, gepresenteerd in overzichtelijke schema?s.Ten opzichte van de editie 2017 is wet- en regelgeving geactualiseerd en recente jurisprudentie toegevoegd, inclusief een aantal voorbeeldbeschikkingen. Met recht een praktisch, helder basisboek wanneer u studie- of beroepsmatig aan de slag wilt (of moet) met socialezekerheidsrecht."),
                                new DocumentField(SearchIndex.BookPrice, 100.00f),
                                new DocumentField(SearchIndex.Timestamp, "2019-05-23T18:30:00.000Z")
                            }
                        },
                        new SolrDocument
                        {
                            Fields = new List<DocumentField>
                            {
                                new DocumentField(SearchIndex.Publisher, "Kluwer"),
                                new DocumentField(SearchIndex.LawArea, new[] {"Arbeids/Sociaal Recht"}),
                                new DocumentField(SearchIndex.AccessCode, new[] {"DIGIBIEB_9789013144592"}),
                                new DocumentField(SearchIndex.Authors, new[] {"Haas, F.J.P.M."}),
                                new DocumentField(SearchIndex.Source, new[] {"Bestuurlijke boeten in het belastingrecht - druk: onbekend"}),
                                new DocumentField(SearchIndex.IsbnIssn, "9789013144592"),
                                new DocumentField(SearchIndex.TitleText, "Bestuurlijke boeten in het belastingrecht - druk: onbekend"),
                                new DocumentField(SearchIndex.SummaryText, "Het erfrecht is voortdurend in beweging. Dit maakt het voor u een serieuze uitdaging om continu op de hoogte te blijven. Compendium Erfrecht helpt u daarbij. In deze uitgave vindt u een systematische uitwerking van het actuele erfrecht. Tevens vindt u per onderdeel kort aangegeven hoe de desbetreffende regel onder oud recht luidde. Zo ziet u in een handomdraai wat er is veranderd. Het erfrecht verhelderdDe bundel staat stil bij de nalatenschap als gemeenschap, waaronder de problematiek van de verdeling daarvan. Net als in eerdere drukken van dit compendium wordt ten slotte een hoofdstuk gewijd aan de belasting die geheven wordt ter zake van erfrechtelijke verkrijgingen, te weten de erfbelasting. Verwijzingen naar literatuur en jurisprudentie maken dit compendium een compleet naslagwerk en kunnen tevens het startpunt vormen naar meer gespecialiseerde erfrechtelijke literatuur. Dit maakt de bundel uitermate geschikt voor zowel studie als praktijk."),
                                new DocumentField(SearchIndex.BookPrice, 150f),
                                new DocumentField(SearchIndex.Timestamp, "2019-05-23T18:30:00.000Z")
                            }
                        }
                    },
                    FacetFields = new Dictionary<string, ICollection<KeyValuePair<string, int>>>
                    {
                        {
                            SearchIndex.Publisher,
                            new List<KeyValuePair<string, int>>
                            {
                                new KeyValuePair<string, int>("Kluwer", 1), new KeyValuePair<string, int>("Ars Aequi", 1)
                            }
                        },
                        {
                            SearchIndex.LawArea,
                            new List<KeyValuePair<string, int>>
                            {
                                new KeyValuePair<string, int>("Algemeen", 1),new KeyValuePair<string, int>("Arbeids/Sociaal Recht", 1)
                            }
                        }
                    },
                    JsonFacet = new JsonFacetResult
                    {
                        Facets = new Dictionary<string, JsonFacet>
                        {
                            {
                                DigibiebShopFilterType.RecentlyPublishedWeeklyBooks, new JsonFacet {Count = 1}

                            },
                            {
                                DigibiebShopFilterType.RecentlyPublishedMonthlyBooks, new JsonFacet {Count = 1}

                            },
                            {
                                DigibiebShopFilterType.RecentlyAddedWeeklyBooks, new JsonFacet {Count = 1}

                            },
                            {
                                DigibiebShopFilterType.RecentlyAddedMonthlyBooks, new JsonFacet {Count = 1}

                            },
                        }
                    }
                };
            }
        }

        /// <summary>
        /// Gets the library book documents.
        /// </summary>
        /// <value>
        /// The library book documents.
        /// </value>
        private static ICollection<Model.BusinessModel.SearchV2.Document> LibraryBookDocuments
        {
            get
            {
                var documents = new List<Model.BusinessModel.SearchV2.Document>
                {
                    new Model.BusinessModel.SearchV2.Document
                    {
                        Id = "1",
                        DisplayTitle = "Natura 2000-gebied",
                        DisplaySubtitle = "Natura 2000-gebied",
                        Url = "documents/1?srcfrm=basic+search",
                        ResultDocumentType = ResultDocumentType.Default,
                        Sources = new[] {"ABM", "Test"},
                        SearchNumber = "157dehfd",
                        PublicationNumber = "MNieuws",
                        NumericPublicationDate = 20180817,
                        LawArea = new[] {"Arbeids/Sociaal Recht (o.m. BW 7.10)"},
                        Jurisdiction = "Test Jurisdiction",
                        IssuingInstitution = "ACM",
                        DocumentType = "Rechtspraak",
                        NumericDateAdded = 20180821,
                    },
                    new Model.BusinessModel.SearchV2.Document
                    {
                        Id = "2",
                        DisplayTitle = "JNA 2019/74 - Met noot - Meijden van der, D. - Rechtbank Oost-Brabant - 5-7-2019",
                        DisplaySubtitle = "Saldogevende veehouderijen",
                        Url = "documents/2?srcfrm=basic+search",
                        ResultDocumentType = ResultDocumentType.Default,
                        Sources = new[] {"ABM", "Test"},
                        SearchNumber = "157dehfd",
                        PublicationNumber = "MNieuws",
                        NumericPublicationDate = 20180817,
                        LawArea = new[] {"Arbeids/Sociaal Recht (o.m. BW 7.10)"},
                        Jurisdiction = "Test Jurisdiction",
                        IssuingInstitution = "ACM",
                        DocumentType = "Rechtspraak",
                        NumericDateAdded = 20180821
                    }
                };
                return documents;
            }
        }

        /// <summary>
        /// Gets the library v2 documents.
        /// </summary>
        /// <value>
        /// The library v2 documents.
        /// </value>
        private static ICollection<Model.BusinessModel.SearchV2.Document> LibraryV2Documents
        {
            get
            {
                var documents = new List<Model.BusinessModel.SearchV2.Document>
                {
                    new Model.BusinessModel.SearchV2.Document
                    {
                        Id = "1",
                        Publisher = "Ars Aequi",
                        AccessCode = new[]{"DIGIBIEB_9789013150991"},
                        Authors = new[]{"Boetzelaer van-Gulyas, I.A.M."},
                        Sources = new[] {"Basisboek Socialezekerheidsrecht 2018 - druk: onbekend"},
                        Isbn = "9789013150991",
                        Title = "Basisboek Socialezekerheidsrecht 2018 - druk: onbekend",
                        Summary = "Basisboek Socialezekerheidsrecht 2018 wijst u als student of (rechts)hulpverlener gemakkelijk de weg binnen het lastige rechtsgebied dat socialezekerheidsrecht heet. De belangrijkste onderwerpen in de Nederlandse sociale zekerheid? en de aanpak hiervan door de (decentrale) overheid? komen aan bod. Het gaat dan om: kinderen, ouderdom, overlijden, gezondheid, zorg en ondersteuning, ziekte, arbeidsongeschiktheid, werkloosheid, behoeftigheid, re-integratie en handhaving. Vanuit de praktijkDe wet- en regelgeving in deze jaarlijkse uitgave gaat leven door de rijke casuïstiek. De auteur schreef de teksten vanuit de praktijk? dus met een duidelijk oog voor mogelijk lastige punten in wet- en regelgeving waar u onherroepelijk tegenaan loopt. Elk hoofdstuk is volgens een vast stramien opgebouwd: inleiding, uitvoering en aanvraag, voorwaarden, ingang, hoogte en duur, beëindiging, verplichtingen en jurisprudentie. Het eind van elk hoofdstuk bevat een korte samenvatting, gepresenteerd in overzichtelijke schema?s.Ten opzichte van de editie 2017 is wet- en regelgeving geactualiseerd en recente jurisprudentie toegevoegd, inclusief een aantal voorbeeldbeschikkingen. Met recht een praktisch, helder basisboek wanneer u studie- of beroepsmatig aan de slag wilt (of moet) met socialezekerheidsrecht.",
                        LawArea = new[] {"Algemeen"},
                        BookPrice = 100.00f,
                    },
                    new Model.BusinessModel.SearchV2.Document
                    {
                        Id = "2",
                        Publisher = "Kluwer",
                        AccessCode = new[]{"DIGIBIEB_9789013144592"},
                        Authors = new[]{"Haas, F.J.P.M."},
                        Sources = new[] {"Bestuurlijke boeten in het belastingrecht - druk: onbekend"},
                        Isbn = "9789013144592",
                        Title = "Bestuurlijke boeten in het belastingrecht - druk: onbekend",
                        Summary = "Het erfrecht is voortdurend in beweging. Dit maakt het voor u een serieuze uitdaging om continu op de hoogte te blijven. Compendium Erfrecht helpt u daarbij. In deze uitgave vindt u een systematische uitwerking van het actuele erfrecht. Tevens vindt u per onderdeel kort aangegeven hoe de desbetreffende regel onder oud recht luidde. Zo ziet u in een handomdraai wat er is veranderd. Het erfrecht verhelderdDe bundel staat stil bij de nalatenschap als gemeenschap, waaronder de problematiek van de verdeling daarvan. Net als in eerdere drukken van dit compendium wordt ten slotte een hoofdstuk gewijd aan de belasting die geheven wordt ter zake van erfrechtelijke verkrijgingen, te weten de erfbelasting. Verwijzingen naar literatuur en jurisprudentie maken dit compendium een compleet naslagwerk en kunnen tevens het startpunt vormen naar meer gespecialiseerde erfrechtelijke literatuur. Dit maakt de bundel uitermate geschikt voor zowel studie als praktijk.",
                        LawArea = new[] {"Arbeids/Sociaal Recht"},
                        BookPrice = 100.00f,
                    }
                };
                return documents;
            }
        }

        /// <summary>
        /// Gets the get alerts data.
        /// </summary>
        /// <value>
        /// The get alerts data.
        /// </value>
        private static DataSet GetAlertsData
        {
            get
            {
                var data = new DataSet("AlertDataSet")
                {
                    Locale = CultureInfo.InvariantCulture
                };
                var alertTable = new DataTable("AlertDataTable")
                {
                    Locale = CultureInfo.InvariantCulture
                };
                alertTable.Columns.Add("Id", typeof(int));
                alertTable.Columns.Add("UserID", typeof(int));
                alertTable.Columns.Add("Name", typeof(string));
                alertTable.Columns.Add("Remarks", typeof(string));
                alertTable.Columns.Add("SearchType", typeof(string));
                alertTable.Columns.Add("AlertsSent", typeof(int));
                alertTable.Columns.Add("SearchInfo", typeof(string));
                alertTable.Columns.Add("FilterQueries", typeof(string));
                alertTable.Columns.Add("DateCreated", typeof(DateTime));
                alertTable.Columns.Add("SiteID", typeof(int));
                alertTable.Columns.Add("Frequency", typeof(string));
                alertTable.Columns.Add("LastSearchDate", typeof(DateTime));
                var alertRow = alertTable.NewRow();
                alertRow["Id"] = "1";
                alertRow["UserID"] = 11109;
                alertRow["Name"] = "Test Alert";
                alertRow["Remarks"] = "Test remark";
                alertRow["SearchType"] = "Library";
                alertRow["AlertsSent"] = "3";
                alertRow["SearchInfo"] = "<all><searchtext><![CDATA[DRUK]]></searchtext><SortBy>LIBRARY_PUBLICATION_DATE_ASC</SortBy></all>";
                alertRow["FilterQueries"] = "<filterqueries><query><fq><![CDATA[Publisher:Kluwer]]></fq></query></filterqueries>";
                alertRow["DateCreated"] = "2010-01-01 00:00:00.000";
                alertRow["SiteID"] = 1;
                alertRow["Frequency"] = "D";
                alertRow["LastSearchDate"] = new DateTime(2017, 4, 24, 11, 27, 43);
                alertTable.Rows.Add(alertRow);
                data.Tables.Add(alertTable);
                return data;
            }
        }

        /// <summary>
        /// Gets the alerts.
        /// </summary>
        /// <value>
        /// The alerts.
        /// </value>
        private static DataSet Alerts
        {
            get
            {
                var alerts = new DataSet("Alerts")
                {
                    Locale = CultureInfo.InvariantCulture
                };
                var alert = new DataTable("Alert")
                {
                    Locale = CultureInfo.InvariantCulture
                };
                alert.Clear();
                alert.Columns.Add("ID", typeof(int));
                alert.Columns.Add("UserID", typeof(int));
                alert.Columns.Add("SaveDate", typeof(DateTime));
                alert.Columns.Add("CriteriaModifiedOn", typeof(DateTime));
                alert.Columns.Add("SearchType", typeof(string));
                alert.Columns.Add("SearchInfo", typeof(string));
                alert.Columns.Add("Name", typeof(string));
                alert.Columns.Add("Type", typeof(int));
                var dataRow = alert.NewRow();
                dataRow["ID"] = 11520;
                dataRow["UserID"] = 113720;
                dataRow["SaveDate"] = new DateTime(2019, 09, 17, 10, 05, 25);
                dataRow["SearchType"] = "Library";
                dataRow["SearchInfo"] = "<all><searchtext><![CDATA[*]]></searchtext><SortBy>LIBRARY_PUBLICATION_DATE_ASC</SortBy></all>";
                dataRow["Name"] = "a12345";
                dataRow["Type"] = 2501;
                alert.Rows.Add(dataRow);
                alerts.Tables.Add(alert);
                return alerts;
            }
        }

        /// <summary>
        /// Gets the alert information.
        /// </summary>
        /// <value>
        /// The alert information.
        /// </value>
        private static DataSet AlertInfo
        {
            get
            {
                var alerts = new DataSet("Alerts")
                {
                    Locale = CultureInfo.InvariantCulture
                };
                var alert = new DataTable("Alert")
                {
                    Locale = CultureInfo.InvariantCulture
                };
                alert.Clear();
                alert.Columns.Add("ID", typeof(int));
                alert.Columns.Add("UserID", typeof(int));
                alert.Columns.Add("SaveDate", typeof(DateTime));
                alert.Columns.Add("CriteriaModifiedOn", typeof(DateTime));
                alert.Columns.Add("LastSearchDate", typeof(DateTime));
                alert.Columns.Add("SearchType", typeof(string));
                alert.Columns.Add("SearchInfo", typeof(string));
                alert.Columns.Add("Name", typeof(string));
                alert.Columns.Add("Type", typeof(int));
                var dataRow = alert.NewRow();
                dataRow["ID"] = 1;
                dataRow["UserID"] = 113720;
                dataRow["SaveDate"] = new DateTime(2019, 09, 17, 10, 05, 25);
                dataRow["CriteriaModifiedOn"] = new DateTime(2019, 09, 17, 10, 05, 25);
                dataRow["LastSearchDate"] = new DateTime(2019, 09, 17, 10, 05, 25);
                dataRow["SearchType"] = "Library";
                dataRow["SearchInfo"] = "<all><searchtext><![CDATA[*]]></searchtext><SortBy>LIBRARY_PUBLICATION_DATE_DESC</SortBy></all>";
                dataRow["Name"] = "a12345";
                dataRow["Type"] = 2501;
                alert.Rows.Add(dataRow);
                alerts.Tables.Add(alert);
                return alerts;
            }
        }

        /// <summary>
        /// Gets the alert information.
        /// </summary>
        /// <value>
        /// The alert information.
        /// </value>
        private static DataSet AlertNew
        {
            get
            {
                var alerts = new DataSet("Alerts")
                {
                    Locale = CultureInfo.InvariantCulture
                };
                var alert = new DataTable("Alert")
                {
                    Locale = CultureInfo.InvariantCulture
                };
                alert.Clear();
                alert.Columns.Add("ID", typeof(int));
                alert.Columns.Add("UserID", typeof(int));
                alert.Columns.Add("SaveDate", typeof(DateTime));
                alert.Columns.Add("CriteriaModifiedOn", typeof(DateTime));
                alert.Columns.Add("DateCreated", typeof(DateTime));
                alert.Columns.Add("SearchType", typeof(string));
                alert.Columns.Add("SearchInfo", typeof(string));
                alert.Columns.Add("Name", typeof(string));
                alert.Columns.Add("Type", typeof(int));
                var dataRow = alert.NewRow();
                dataRow["ID"] = 11520;
                dataRow["UserID"] = 113720;
                dataRow["SaveDate"] = new DateTime(2019, 09, 17, 10, 05, 25);
                dataRow["CriteriaModifiedOn"] = new DateTime(2019, 09, 17, 10, 05, 25);
                dataRow["DateCreated"] = new DateTime(2019, 08, 17, 10, 05, 25);
                dataRow["SearchType"] = "Library";
                dataRow["SearchInfo"] = "<all><searchtext><![CDATA[*]]></searchtext><SortBy>LIBRARY_SOURCE_TITLE</SortBy></all>";
                dataRow["Name"] = "a12345";
                dataRow["Type"] = 2501;
                alert.Rows.Add(dataRow);
                alerts.Tables.Add(alert);
                return alerts;
            }
        }

        /// <summary>
        /// Gets the alert information.
        /// </summary>
        /// <value>
        /// The alert information.
        /// </value>
        private static DataSet AlertDateCreatedOrModified
        {
            get
            {
                var alerts = new DataSet("Alerts")
                {
                    Locale = CultureInfo.InvariantCulture
                };
                var alert = new DataTable("Alert")
                {
                    Locale = CultureInfo.InvariantCulture
                };
                alert.Clear();
                alert.Columns.Add("ID", typeof(int));
                alert.Columns.Add("UserID", typeof(int));
                alert.Columns.Add("SaveDate", typeof(DateTime));
                alert.Columns.Add("CriteriaModifiedOn", typeof(DateTime));
                alert.Columns.Add("DateCreated", typeof(DateTime));
                alert.Columns.Add("SearchType", typeof(string));
                alert.Columns.Add("SearchInfo", typeof(string));
                alert.Columns.Add("Name", typeof(string));
                alert.Columns.Add("Type", typeof(int));
                var dataRow = alert.NewRow();
                dataRow["ID"] = 11520;
                dataRow["UserID"] = 113720;
                dataRow["SaveDate"] = new DateTime(2020, 01, 01, 00, 00, 00);
                dataRow["CriteriaModifiedOn"] = new DateTime(2020, 01, 01, 00, 00, 00);
                dataRow["DateCreated"] = new DateTime(2020, 01, 01, 00, 00, 00);
                dataRow["SearchType"] = "Library";
                dataRow["SearchInfo"] = "<all><searchtext><![CDATA[*]]></searchtext><SortBy>LIBRARY_SOURCE_TITLE</SortBy></all>";
                dataRow["Name"] = "a12345";
                dataRow["Type"] = 2501;
                alert.Rows.Add(dataRow);
                alerts.Tables.Add(alert);
                return alerts;
            }
        }

        /// <summary>
        /// Gets the alert with purchased filter.
        /// </summary>
        /// <value>
        /// The alert with purchased filter.
        /// </value>
        private static DataSet AlertWithPurchasedFilter
        {
            get
            {
                var alerts = new DataSet("Alerts")
                {
                    Locale = CultureInfo.InvariantCulture
                };
                var alert = new DataTable("Alert")
                {
                    Locale = CultureInfo.InvariantCulture
                };
                alert.Clear();
                alert.Columns.Add("ID", typeof(int));
                alert.Columns.Add("UserID", typeof(int));
                alert.Columns.Add("SearchType", typeof(string));
                alert.Columns.Add("SearchInfo", typeof(string));
                alert.Columns.Add("Name", typeof(string));
                alert.Columns.Add("Type", typeof(int));
                alert.Columns.Add("FilterQueries", typeof(string));
                var dataRow = alert.NewRow();
                dataRow["ID"] = 11520;
                dataRow["UserID"] = 113720;
                dataRow["SearchType"] = "Library";
                dataRow["SearchInfo"] = "<all><searchtext><![CDATA[*]]></searchtext><SortBy>LIBRARY_SOURCE_TITLE</SortBy></all>";
                dataRow["Name"] = "a12345";
                dataRow["Type"] = 2501;
                dataRow["FilterQueries"] = "<filterqueries><query><fq><![CDATA[LibraryFilter:PURCHASED_THROUGH_SHOP]]></fq></query></filterqueries>";
                alert.Rows.Add(dataRow);
                alerts.Tables.Add(alert);
                return alerts;
            }
        }

        /// <summary>
        /// Gets the solr purchased result.
        /// </summary>
        /// <value>
        /// The solr purchased result.
        /// </value>
        private static SolrResult PurchasedSolrResult
        {
            get
            {
                return new SolrResult
                {
                    NumberFound = 2,
                    Documents = new List<SolrDocument>
                    {
                        new SolrDocument
                        {
                            Fields = new List<DocumentField>
                            {

                                new DocumentField(SearchIndex.Id, "2011948"),
                                new DocumentField(SearchIndex.Source, new[] {"Basisboek Socialezekerheidsrecht 2018 - druk: onbekend"})




                            }
                        },
                        new SolrDocument
                        {
                            Fields = new List<DocumentField>
                            {
                                new DocumentField(SearchIndex.Id, "2011949"),
                                new DocumentField(SearchIndex.Source, new[] {"Bestuurlijke boeten in het belastingrecht - druk: onbekend"}),

                            }
                        }
                    }
                };
            }
        }

        /// <summary>
        /// Gets the library purchased documents.
        /// </summary>
        /// <value>
        /// The library purchased documents.
        /// </value>
        private static ICollection<Model.BusinessModel.SearchV2.Document> PurchasedParseResult
        {
            get
            {
                var documents = new List<Model.BusinessModel.SearchV2.Document>
                {
                    new Model.BusinessModel.SearchV2.Document
                    {
                        Id = "2011948",
                        Sources = new[] { "Basisboek Socialezekerheidsrecht 2018 - druk: onbekend"}

                    },
                    new Model.BusinessModel.SearchV2.Document
                    {
                        Id = "2011949",
                        Sources = new[] { "Bestuurlijke boeten in het belastingrecht - druk: onbekend" }
                    }
                };
                return documents;
            }
        }

        /// <summary>
        /// Gets the group sorting priority.
        /// </summary>
        /// <value>
        /// The group sorting priority.
        /// </value>
        private static Dictionary<string, int> GroupSortingPriority
        {
            get
            {
                var dict = new Dictionary<string, int>
                {
                    { DigibiebShopFilterType.PurchasedBooks, 1 },
                    { SearchIndex.Publisher, 2 },
                    { SearchIndex.LawArea, 3},
                    { CustomNavigations.PublicationDate, 4},
                    { DigibiebShopFilterType.RecentlyAdded, 5},
                    { CustomNavigations.PublicationYearGroup, 6},
                    { CustomNavigations.PublicationDateYear, 7}
                };
                return dict;
            }
        }

        #endregion
    }
}