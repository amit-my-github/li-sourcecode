using LI.BusinessLayer.AccessCode;
using LI.BusinessLayer.Document;
using LI.BusinessLayer.Document.HighlightedAnnotation;
using LI.BusinessLayer.Search;
using LI.BusinessLayer.Search.Awareness;
using LI.BusinessLayer.Search.Navigation;
using LI.BusinessLayer.Search.Source;
using LI.BusinessLayer.Settings;
using LI.BusinessLayer.SubSite;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Core.Solr.Field;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Awareness;
using LI.Data.Repository.Source;
using LI.Model.BusinessModel.Digibieb;
using LI.Model.BusinessModel.Logging;
using LI.Model.BusinessModel.Search;
using LI.Model.BusinessModel.Search.Navigation;
using LI.Model.BusinessModel.Search.SourceSearch;
using LI.Model.BusinessModel.SearchV2;
using LI.SolrClient.Configuration;
using LI.SolrClient.Results;
using LI.SolrClient.Search;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using IAppUserRepository = LI.Data.Repository.User.IAppUserRepository;
using SourceListRequest = LI.Model.BusinessModel.Search.SourceSearch.SourceListRequest;

namespace LI.BusinessLayer.Test.Search.Source
{
    /// <summary>
    /// Source list provider test class
    /// </summary>
    [TestClass]
    public class SourceListProviderTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private ISourceListProvider _target;

        /// <summary>
        /// The searcher
        /// </summary>
        private ISolrIndexSearcher _solrIndexSearcher;

        /// <summary>
        /// The navigation request processor
        /// </summary>
        private INavigationRequestProcessor _navigationRequestProcessor;

        /// <summary>
        /// The result parser
        /// </summary>
        private IResultParser _resultParser;

        /// <summary>
        /// The mock application user repository
        /// </summary>
        private Mock<IAppUserRepository> _mockAppUserRepository;

        /// <summary>
        /// The mock collection filter provider
        /// </summary>
        private Mock<ICollectionFilterProvider> _mockCollectionFilterProvider;

        /// <summary>
        /// The mock access code filter provider
        /// </summary>
        private Mock<IAccessCodeFilterProvider> _mockAccessCodeFilterProvider;

        /// <summary>
        /// The mock sub site information
        /// </summary>
        private Mock<ISubSiteInformation> _mockSubSiteInformation;

        /// <summary>
        /// The mock logger
        /// </summary>
        private Mock<BusinessLayer.Logging.ILogger> _mockLoggers;

        /// <summary>
        /// The mock breadcrumb generator
        /// </summary>
        private Mock<IBreadcrumbTextGenerator> _mockBreadcrumbGenerator;

        /// <summary>
        /// The mock alert repository
        /// </summary>
        private Mock<IAlertRepository> _mockAlertRepository;

        /// <summary>
        /// The mock shared alert repository
        /// </summary>
        private Mock<ISharedAlertRepository> _mockSharedAlertRepository;

        /// <summary>
        /// The mock source and catalog alert filter provider
        /// </summary>
        private Mock<ISourceAndCatalogAlertFilterProvider> _mockSourceAndCatalogAlertFilterProvider;

        /// <summary>
        /// The mock source and catalog alert replay executor
        /// </summary>
        private Mock<ISourceAndCatalogAlertReplayExecutor> _mockSourceAndCatalogAlertReplayExecutor;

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
            _solrIndexSearcher = new SolrIndexSearcher(subSiteCode, MockSolrSearcher.Object);
            _mockAppUserRepository = new Mock<IAppUserRepository>();
            _mockCollectionFilterProvider = new Mock<ICollectionFilterProvider>();
            _mockSubSiteInformation = new Mock<ISubSiteInformation>();
            _mockAlertRepository = new Mock<IAlertRepository>();
            _mockSharedAlertRepository = new Mock<ISharedAlertRepository>();
            _mockSourceAndCatalogAlertFilterProvider = new Mock<ISourceAndCatalogAlertFilterProvider>();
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
            _mockLoggers = new Mock<BusinessLayer.Logging.ILogger>();
            _mockBreadcrumbGenerator = new Mock<IBreadcrumbTextGenerator>();
            _mockBreadcrumbGenerator.SetupGet(x => x.Filters).Returns(new List<string>());
            _mockAccessCodeFilterProvider = new Mock<IAccessCodeFilterProvider>();
            _mockSourceAndCatalogAlertReplayExecutor = new Mock<ISourceAndCatalogAlertReplayExecutor>();
            var sourceListSearcherUnitOfWork = new SourceListSearcherUnitOfWork(_mockAppUserRepository.Object, _mockAlertRepository.Object, _mockSharedAlertRepository.Object);
            _target = new SourceListProvider(subSiteCode, new SourceListSearcher(subSiteCode, _solrIndexSearcher, new SourceListFilterGenerator(subSiteCode, _navigationRequestProcessor)
            {
                UiCultureCode = CultureCode.DutchNetherlands
            }, _mockAccessCodeFilterProvider.Object, _mockSubSiteInformation.Object, _mockSourceAndCatalogAlertFilterProvider.Object, sourceListSearcherUnitOfWork)
            {
                UiCultureCode = CultureCode.DutchNetherlands
            }, _resultParser, _mockLoggers.Object, _mockBreadcrumbGenerator.Object, _mockSourceAndCatalogAlertReplayExecutor.Object)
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
        [TestMethod]
        public void SearchTest()
        {
            //Arrange
            var request = new SourceListRequest
            {
                StartOffset = 0,
                UserId = 11109,
                SearchText = "recht",
                SearchTextIndex = 0,
                SortBy = SourceSortOrder.PublicationDate

            };
            request.NavigationFilters.AddRange(new List<string>
            {
                "Publisher:Kluwer",
                "Source_HF:0|500_Naslagwerken$$0|600_Boeken"
            });
            SearchCommonTest(3, 7, ResultParserTest.ResultTestData(), request, Times.Once());
        }

        /// <summary>
        /// Scenario: Test method for "Search" with null request.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void SearchWithNullRequestTest()
        {
            //Act
            var actual = _target.Search(null);

            //Assert
            Assert.AreEqual(ResponseStatus.Success, actual.Status);
            Assert.AreEqual(0, actual.Count);
            Assert.AreEqual(0, actual.Breadcrumb.Count);
            Assert.AreEqual(0, actual.Navigation.Count);
            Assert.AreEqual(0, actual.Sources.Count);
        }

        /// <summary>
        /// Scenario: Test method for "Search" with zero result.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void SearchWithZeroResultTest()
        {
            //Arrange
            var request = new SourceListRequest
            {
                StartOffset = 0,
                UserId = 11109,
                SearchText = "recht -auto \"source test\" -\"india test\"",
                SortBy = SourceSortOrder.CurrentContent,
                SearchAction = SearchAction.Search

            };
            MockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(new SolrResult());
            _mockAppUserRepository.Setup(x => x.GetCompanyNameByUser(It.IsAny<int>())).Returns("Test Company");
            _mockAppUserRepository.Setup(x => x.GetCompanyId(It.IsAny<int>())).Returns(1);
            _mockAccessCodeFilterProvider.Setup(x => x.GetFilterByUser(It.IsAny<int>(), It.IsAny<int>())).Returns("AccessCode:(\"_FREE_\")");

            //Act
            var actual = _target.Search(request);

            //Assert
            Assert.AreEqual(ResponseStatus.Success, actual.Status);
            Assert.AreEqual(0, actual.Count);
            Assert.AreEqual(1, actual.Breadcrumb.Count);
            Assert.AreEqual(0, actual.Navigation.Count);
            Assert.AreEqual(0, actual.Sources.Count);
        }

        /// <summary>
        /// Scenario: Test method for "GetSources" for source usage report
        /// Expectation:Result should be match with expected result.
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void GetSourcesForSourceUsageReportTest()
        {
            //Arrange
            var request = new SourceRequest
            {
                StartOffset = 0,
                CompanyId = 1,
                IsCompanyAccessRequested = true,
                PreventSorting = true,
                PreventFaceting = true,
                SubSiteId = 1
            };
            request.NavigationFilters.AddRange(new List<string>
            {
                "Publisher:Kluwer",
                "Source_HF:0|500_Naslagwerken$$0|600_Boeken"
            });
            MockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(ResultParserTest.ResultTestDataForSourceUsageReport());
            _mockAccessCodeFilterProvider.Setup(x => x.GetFilterByCompany(It.IsAny<int>())).Returns("AccessCode:(\"_FREE_\")");
            _mockSubSiteInformation.Setup(x => x.GetSiteById(It.IsAny<int>())).Returns(new SiteInformationDTO { Code = SubSiteCode.LegalIntelligence });

            //Act
            var actual = _target.GetSources(request);

            //Assert
            Assert.AreEqual(504, actual.Sources.Count);
        }

        /// <summary>
        /// Scenario: Test method for "Search" with filter selected.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void SearchWithFilterActionTest()
        {
            //Arrange
            var request = new SourceListRequest
            {
                StartOffset = 0,
                UserId = 11109,
                SortBy = SourceSortOrder.CurrentContent,
                SearchAction = SearchAction.SimpleNavigation
            };
            request.NavigationFilters.AddRange(new List<string>
            {
                "Publisher:Kluwer",
                "Source_HF:0|500_Naslagwerken$$0|600_Boeken"
            });
            SearchCommonTest(2, 7, ResultParserTest.ResultTestData(), request, Times.Never());
        }

        /// <summary>
        /// Scenario: Test method for "Search" with paging.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void SearchWithPagingTest()
        {
            //Arrange
            var request = new SourceListRequest
            {
                StartOffset = 20,
                UserId = 11109,
                SortBy = SourceSortOrder.CurrentContent,
                SearchAction = SearchAction.Paging
            };
            request.NavigationFilters.AddRange(new List<string>
            {
                "Publisher:Kluwer",
                "Source_HF:0|500_Naslagwerken$$0|600_Boeken"
            });
            SearchCommonTest(2, 2, ResultParserTest.ResultTestForSecondPageData(), request, Times.Never());
        }

        /// <summary>
        /// Scenario: Test method for "Search" with sorting.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void SearchWithSortingTest()
        {
            //Arrange
            var request = new SourceListRequest
            {
                StartOffset = 20,
                UserId = 11109,
                SortBy = SourceSortOrder.Name,
                SearchAction = SearchAction.Sorting
            };
            request.NavigationFilters.AddRange(new List<string>
            {
                "Publisher:Kluwer",
                "Source_HF:0|500_Naslagwerken$$0|600_Boeken"
            });
            MockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(ResultParserTest.ResultTestForSortedData());
            _mockAppUserRepository.Setup(x => x.GetCompanyNameByUser(It.IsAny<int>())).Returns("Test Company");
            _mockAppUserRepository.Setup(x => x.GetCompanyId(It.IsAny<int>())).Returns(1);
            _mockAccessCodeFilterProvider.Setup(x => x.GetFilterByUser(It.IsAny<int>(), It.IsAny<int>())).Returns("AccessCode:(\"_FREE_\")");

            //Act
            var actual = _target.Search(request);

            //Assert
            Assert.AreEqual(ResponseStatus.Success, actual.Status);
            Assert.AreEqual(500, actual.Count);
            Assert.AreEqual(2, actual.Breadcrumb.Count);
            Assert.AreEqual(2, actual.Navigation.Count);
            Assert.AreEqual(2, actual.Sources.Count);
        }

        /// <summary>
        /// Scenario: Test method for "Search" when navigation removed.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void SearchWithRemovedNavigationTest()
        {
            //Arrange
            var request = new SourceListRequest
            {
                StartOffset = 0,
                UserId = 11109,
                SearchText = "recht",
                SearchTextIndex = 0,
                SortBy = SourceSortOrder.PublicationDate,
                SearchAction = SearchAction.RemoveNavigation
            };
            SearchCommonTest(1, 7, ResultParserTest.ResultTestData(), request, Times.Once());
        }

        /// <summary>
        /// Scenario: Test method for "GetBreadcrumb".
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.Model.BusinessModel.Search.SourceSearch.SourceBreadcrumb.set_Text(System.String)")]
        [TestMethod]
        public void GetBreadcrumbTest()
        {
            //Arrange
            var request = new SourceListRequest
            {
                SearchText = "recht",
                SearchTextIndex = 1
            };
            _mockAppUserRepository.Setup(x => x.GetCompanyNameByUser(It.IsAny<int>())).Returns("Test Company");

            //Act
            var po = new PrivateObject(_target);
            po.SetField("_navigationBreadcrumb", new List<SourceBreadcrumb>
                {
                    new SourceBreadcrumb
                        {
                            Index = 1,
                            Text = "Kluwer",
                            Type = BreadcrumbType.Navigation
                        }
                });
            var actual = po.Invoke("GetBreadcrumb", new object[] { request.SearchText, request.SearchTextIndex, null }, CultureInfo.InvariantCulture) as List<SourceBreadcrumb>;

            //Assert
            Assert.AreNotEqual(2, actual);
        }

        /// <summary>
        /// Scenario: Test method for "GetSources".
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void GetSourcesTest()
        {
            //Arrange
            var request = new SourceRequest
            {
                StartOffset = 0,
                UserId = 11109
            };
            request.NavigationFilters.AddRange(new List<string>
            {
                "Publisher:Kluwer",
                "Source_HF:0|500_Naslagwerken$$0|600_Boeken"
            });
            MockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(ResultParserTest.ResultTestData());
            _mockAccessCodeFilterProvider.Setup(x => x.GetFilterByUser(It.IsAny<int>(), It.IsAny<int>())).Returns("AccessCode:(\"_FREE_\")");
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(new AppUserDTO { CompID = 2 });

            //Act
            var actual = _target.GetSources(request);

            //Assert
            Assert.AreEqual(504, actual.Sources.Count);
        }

        /// <summary>
        /// Scenario: Test method for "Search" with sorting.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void GetCatalogSourcesTest()
        {
            //Arrange
            var request = new SourceListRequest
            {
                StartOffset = 20,
                UserId = 11109,
                SortBy = SourceSortOrder.Name
            };
            MockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(ResultParserTest.LibraryCatalogResultTestData);
            _mockAppUserRepository.Setup(x => x.GetCompanyNameByUser(It.IsAny<int>())).Returns("Test Company");
            _mockAppUserRepository.Setup(x => x.GetCompanyId(It.IsAny<int>())).Returns(1);
            _mockAccessCodeFilterProvider.Setup(x => x.GetFilterByUser(It.IsAny<int>(), It.IsAny<int>())).Returns("AccessCode:(\"_FREE_\" OR \"LICATALOG_2_NW\")");
            var firstDocumentPermalinkUrl = DocumentUtility.GetDocumentUrl("114907");

            //Act
            var actual = _target.Search(request);

            //Assert
            Assert.AreEqual(ResponseStatus.Success, actual.Status);
            Assert.AreEqual(2, actual.Count);
            Assert.IsTrue(actual.Sources.HasItem());
            Assert.AreEqual(2, actual.Sources.Count);
            Assert.AreEqual(ResultDocumentType.Catalog, actual.Sources.FirstOrDefault()?.ResultDocumentType);
            Assert.AreEqual(ResultDocumentType.Source, actual.Sources.LastOrDefault()?.ResultDocumentType);
            Assert.AreEqual(firstDocumentPermalinkUrl, actual.Sources.FirstOrDefault()?.PermalinkUrl);
        }

        /// <summary>
        /// Scenario: Test method for "GetSources" for selected company
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void GetSourcesForSelectedCompanyTest()
        {
            //Arrange
            var request = new SourceRequest
            {
                StartOffset = 0,
                UserId = 11109,
                CompanyId = 1,
                IsCompanyAccessRequested = true
            };
            request.NavigationFilters.AddRange(new List<string>
            {
                "Publisher:Kluwer",
                "Source_HF:0|500_Naslagwerken$$0|600_Boeken"
            });
            MockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(ResultParserTest.ResultTestData());
            _mockAccessCodeFilterProvider.Setup(x => x.GetFilterByCompany(It.IsAny<int>())).Returns("AccessCode:(\"_FREE_\")");

            //Act
            var actual = _target.GetSources(request);

            //Assert
            Assert.AreEqual(504, actual.Sources.Count);
        }

        /// <summary>
        /// Scenario: Test method for "GetSources" for zero result test
        /// Expectation: Result should be empty. 
        ///</summary>
        [TestMethod]
        public void GetSourcesForZeroResultTest()
        {
            //Arrange
            var request = new SourceRequest
            {
                StartOffset = 0,
                UserId = 11109
            };
            request.NavigationFilters.AddRange(new List<string>
            {
                "Publisher:Kluwer",
                "Source_HF:0|500_Naslagwerken$$0|600_Boeken"
            });
            MockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>()));
            _mockAccessCodeFilterProvider.Setup(x => x.GetFilterByUser(It.IsAny<int>(), It.IsAny<int>())).Returns("AccessCode:(\"_FREE_\")");
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(new AppUserDTO { CompID = 2 });

            //Act
            var actual = _target.GetSources(request);

            //Assert
            Assert.AreEqual(0, actual.Sources.Count);
        }

        /// <summary>
        /// Scenario: Test method for "GetReferenceBooks".
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void GetReferenceBooksTest()
        {
            //Arrange
            var request = new SourceRequest
            {
                StartOffset = 0,
                UserId = 11109
            };
            MockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(ResultParserTest.ReferenceBookResultTestData());
            _mockAccessCodeFilterProvider.Setup(x => x.GetFilterByUser(It.IsAny<int>(), It.IsAny<int>())).Returns("AccessCode:(\"_FREE_\")");
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(new AppUserDTO { CompID = 2 });

            //Act
            var actual = _target.GetReferenceBooks(request);

            //Assert
            Assert.AreEqual(3, actual.Sources.Count);
        }

        /// <summary>
        /// Scenario: Test method for "GetReferenceBooks" for zero result test
        /// Expectation: Result should be empty. 
        ///</summary>
        [TestMethod]
        public void GetReferenceBooksForZeroResultTest()
        {
            //Arrange
            var request = new SourceRequest
            {
                StartOffset = 0,
                UserId = 11109
            };
            MockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>()));
            _mockAccessCodeFilterProvider.Setup(x => x.GetFilterByUser(It.IsAny<int>(), It.IsAny<int>())).Returns("AccessCode:(\"_FREE_\")");
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(new AppUserDTO { CompID = 2 });

            //Act
            var actual = _target.GetReferenceBooks(request);

            //Assert
            Assert.AreEqual(0, actual.Sources.Count);
        }

        /// <summary>
        /// Searches the common test.
        /// </summary>
        /// <param name="breadcrumbCount">The breadcrumb count.</param>
        /// <param name="sourcesCount">The sources count.</param>
        /// <param name="solrResult">The solr result.</param>
        /// <param name="sourceListRequest">The source list request.</param>
        /// <param name="loggerInvokeCount">The logger invoke count.</param>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        private void SearchCommonTest(int breadcrumbCount, int sourcesCount, SolrResult solrResult, SourceListRequest sourceListRequest, Times loggerInvokeCount)
        {
            //Arrange
            MockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(solrResult);
            _mockAppUserRepository.Setup(x => x.GetCompanyNameByUser(It.IsAny<int>())).Returns("Test Company");
            _mockAppUserRepository.Setup(x => x.GetCompanyId(It.IsAny<int>())).Returns(1);
            _mockAccessCodeFilterProvider.Setup(x => x.GetFilterByUser(It.IsAny<int>(), It.IsAny<int>())).Returns("AccessCode:(\"_FREE_\")");
            _mockLoggers.Setup(x => x.LogApplicationUsage(It.IsAny<AppUsageLogRequest>())).Verifiable();

            //Act
            var actual = _target.Search(sourceListRequest);

            //Assert
            Assert.AreEqual(ResponseStatus.Success, actual.Status);
            Assert.AreEqual(500, actual.Count);
            Assert.AreEqual(breadcrumbCount, actual.Breadcrumb.Count);
            Assert.AreEqual(2, actual.Navigation.Count);
            Assert.AreEqual(sourcesCount, actual.Sources.Count);
            _mockLoggers.Verify(x => x.LogApplicationUsage(It.IsAny<AppUsageLogRequest>()), loggerInvokeCount);
        }

        /// <summary>
        /// Scenario: Test "GetLibrarySources" method With null request.  
        /// Expectation: Result should be empty response.
        ///</summary>
        [TestMethod]
        public void GetLibrarySourcesNullRequestTest()
        {
            //Act 
            var actual = _target.GetLibrarySources(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Count);
        }

        /// <summary>
        /// Scenario: Test "GetLibrarySources" method for the library sources items are not available in the solr but get null response.  
        /// Expectation: Result should be empty response.
        ///</summary>
        [TestMethod]
        public void GetLibrarySourcesNullSolrResponseTest()
        {
            //Arrange
            var request = new LibrarySourceRequest
            {
                UserId = 1,
                Rows = 10,
                StartOffset = 0
            };
            MockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns<SolrResult>(null);

            //Act 
            var actual = _target.GetLibrarySources(request);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test "GetLibrarySources" method for the library sources items are not available in the solr.  
        /// Expectation: Result should be empty response.
        ///</summary>
        [TestMethod]
        public void GetLibrarySourcesNullableTest()
        {
            //Arrange
            var request = new LibrarySourceRequest
            {
                UserId = 1,
                Rows = 10,
                StartOffset = 0
            };
            MockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(new SolrResult());

            //Act 
            var actual = _target.GetLibrarySources(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Count);
        }

        /// <summary>
        /// Scenario: Test "GetLibrarySources" method for the library sources data.
        /// Expectation: Expected response should contain the library sources documents.
        ///</summary>
        [TestMethod]
        public void GetLibrarySourcesTest()
        {
            //Arrange
            var request = new LibrarySourceRequest
            {
                UserId = 1,
                Rows = 10,
                StartOffset = 0
            };
            MockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(LibrarySources);
            _mockAppUserRepository.Setup(x => x.GetCompanyId(It.IsAny<int>())).Returns(1);
            //Act 
            var actual = _target.GetLibrarySources(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(2, actual.Count);
            Assert.AreEqual(LibrarySources.Documents.Count, actual.Sources.Count);
        }

        /// <summary>
        /// Scenario: Test "GetLibrarySources" method for the library sources based on source searchText value.
        /// Expectation: Expected response should contain the library sources documents.
        ///</summary>
        [TestMethod]
        public void GetLibrarySourceWithSourceSearchTextTest()
        {
            //Arrange
            var request = new LibrarySourceRequest
            {
                UserId = 1,
                Rows = 10,
                StartOffset = 0,
                SearchText = "Omtrent verwijzingsinstructies (1915-1952) - druk: 1"
            };
            MockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(LibrarySourcesSearchResult);
            _mockAppUserRepository.Setup(x => x.GetCompanyId(It.IsAny<int>())).Returns(1);

            //Act 
            var actual = _target.GetLibrarySources(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.Count);
            Assert.AreEqual(LibrarySourcesSearchResult.Documents.Count, actual.Sources.Count);
        }

        /// <summary>
        /// Scenario: Test "GetLibrarySources" method for the library sources based on isbn searchText value.
        /// Expectation: Expected response should contain the library sources documents.
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Isbn")]
        [TestMethod]
        public void GetLibrarySourceWithIsbnSearchTextTest()
        {
            var request = new LibrarySourceRequest
            {
                UserId = 1,
                Rows = 10,
                StartOffset = 0,
                SearchText = "9789013150568"
            };
            MockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(LibrarySourcesSearchResult);
            _mockAppUserRepository.Setup(x => x.GetCompanyId(It.IsAny<int>())).Returns(1);

            //Act 
            var actual = _target.GetLibrarySources(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.Count);
            Assert.AreEqual(LibrarySourcesSearchResult.Documents.Count, actual.Sources.Count);
        }

        /// <summary>
        /// Scenario: This test is verifying source and catalog alert replay.
        /// Expectation: Result should contain source and catalog alert replay response. 
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void SourceAndCatalogAlertReplayTest()
        {
            //Arrange 
            var response = new SourceAndCatalogAlertReplayResponse
            {
                Count = 500,
                Status = ResponseStatus.Success,
                AlertDetail = new AlertDetail
                {
                    Name = "Source and catalog - Wetten.nl",
                    Note = "Test",
                    SearchType = SearchType.SourceAndCatalog
                }
            };
            response.Sources.AddRange(SourceItems);
            response.Navigation.Add(new NavigationGroup
            {
                DisplayText = "Publisher Group",
                Field = SearchIndex.Publisher,
                NavigationItems = new List<NavigationItem>()
            });
            response.Navigation.ElementAt(0).NavigationItems.Add(new NavigationItem() { Count = 1, DisplayText = "Kluwer", Value = "Kluwer" });
            var request = new SourceAndCatalogAlertReplayRequest
            {
                Sort = SourceSortOrder.PublicationDate,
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
                SearchText = "Wetten.nl (wetten.nl)"
            };
            request.Filters.AddRange(new List<string>
            {
                "Publisher:Kluwer",
                "Source_HF:0|500_Naslagwerken$$0|600_Boeken"
            });
            _mockSourceAndCatalogAlertReplayExecutor.Setup(x => x.Execute(It.IsAny<SourceAndCatalogAlertReplayRequest>())).Returns(response);

            //Act
            var actual = _target.SourceAndCatalogAlertReplay(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("Source and catalog - Wetten.nl", actual.AlertDetail.Name, "Alert name should be same");
            Assert.AreEqual(SearchType.SourceAndCatalog, actual.AlertDetail.SearchType);
            Assert.AreEqual("Test", actual.AlertDetail.Note);
            Assert.AreEqual(2, actual.Sources.Count);
            Assert.AreEqual(1, actual.Navigation.Count);
            Assert.AreEqual(1, actual.Breadcrumb.Count);
            Assert.AreEqual(ResponseStatus.Success, actual.Status);
            Assert.AreEqual(500, actual.Count);
        }

        /// <summary>
        /// Scenario: This test is verifying source and catalog alert replay.
        /// Expectation: Result should contain source and catalog alert replay response. 
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void SourceAndCatalogAlertReplayWithSearchTermTest()
        {
            //Arrange 
            var response = new SourceAndCatalogAlertReplayResponse
            {
                Count = 500,
                Status = ResponseStatus.Success,
                AlertDetail = new AlertDetail
                {
                    Name = "Source and catalog - Wetten.nl",
                    Note = "Test",
                    SearchType = SearchType.SourceAndCatalog
                }
            };
            response.Sources.AddRange(SourceItems);
            response.Navigation.Add(new NavigationGroup
            {
                DisplayText = "Publisher Group",
                Field = SearchIndex.Publisher,
                NavigationItems = new List<NavigationItem>()
            });
            response.Navigation.ElementAt(0).NavigationItems.Add(new NavigationItem() { Count = 1, DisplayText = "Kluwer", Value = "Kluwer" });
            var request = new SourceAndCatalogAlertReplayRequest
            {
                Sort = SourceSortOrder.PublicationDate,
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
                SearchText = "Wetten.nl (wetten.nl)"
            };
            _mockSourceAndCatalogAlertReplayExecutor.Setup(x => x.Execute(It.IsAny<SourceAndCatalogAlertReplayRequest>())).Returns(response);

            //Act
            var actual = _target.SourceAndCatalogAlertReplay(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("Source and catalog - Wetten.nl", actual.AlertDetail.Name, "Alert name should be same");
            Assert.AreEqual(SearchType.SourceAndCatalog, actual.AlertDetail.SearchType);
            Assert.AreEqual("Test", actual.AlertDetail.Note);
            Assert.AreEqual(2, actual.Sources.Count);
            Assert.AreEqual(1, actual.Navigation.Count);
            Assert.AreEqual(1, actual.Breadcrumb.Count);
            Assert.AreEqual(ResponseStatus.Success, actual.Status);
            Assert.AreEqual(500, actual.Count);
        }

        /// <summary>
        /// Scenario: Test method for "GetBreadcrumb".
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.Model.BusinessModel.Search.SourceSearch.SourceBreadcrumb.set_Text(System.String)")]
        [TestMethod]
        public void GetBreadcrumbForSourceAndCatalogWithSearchTermTest()
        {
            //Arrange
            var request = new SourceAndCatalogAlertReplayRequest
            {
                SearchText = "recht",
                SearchTextIndex = 0
            };
            _mockAppUserRepository.Setup(x => x.GetCompanyNameByUser(It.IsAny<int>())).Returns("Test Company");

            //Act
            var po = new PrivateObject(_target);
            po.SetField("_navigationBreadcrumb", new List<SourceBreadcrumb>
            {
                new SourceBreadcrumb
                {
                    Index = 1,
                    Text = "Kluwer",
                    Type = BreadcrumbType.Navigation
                }
            });
            var actual = po.Invoke("GetBreadcrumb", new object[] { request.SearchText, request.SearchTextIndex, null }, CultureInfo.InvariantCulture) as List<SourceBreadcrumb>;

            //Assert
            Assert.AreNotEqual(2, actual);
        }

        /// <summary>
        /// Scenario: Test method for "GetBreadcrumb".
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.Model.BusinessModel.Search.SourceSearch.SourceBreadcrumb.set_Text(System.String)")]
        [TestMethod]
        public void GetBreadcrumbForSourceAndCatalogWithoutSearchTermAtIndexOneTest()
        {
            //Arrange
            var request = new SourceAndCatalogAlertReplayRequest
            {
                SearchText = "recht",
                SearchTextIndex = 1
            };
            _mockAppUserRepository.Setup(x => x.GetCompanyNameByUser(It.IsAny<int>())).Returns("Test Company");

            //Act
            var po = new PrivateObject(_target);
            po.SetField("_navigationBreadcrumb", new List<SourceBreadcrumb>
            {
                new SourceBreadcrumb
                {
                    Index = 1,
                    Text = "Kluwer",
                    Type = BreadcrumbType.Navigation
                }
            });
            var actual = po.Invoke("GetBreadcrumb", new object[] { request.SearchText, request.SearchTextIndex, null }, CultureInfo.InvariantCulture) as List<SourceBreadcrumb>;

            //Assert
            Assert.AreNotEqual(2, actual);
        }

        /// <summary>
        /// Scenario: This test is verifying source and catalog alert replay.
        /// Expectation: Result should contain source and catalog alert replay response. 
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void SourceAndCatalogAlertReplayWithNoAccessTest()
        {
            //Arrange 
            var response = new SourceAndCatalogAlertReplayResponse
            {
                Count = 0,
                Status = ResponseStatus.NoAccess,
                AlertDetail = new AlertDetail
                {
                    Name = "Source and catalog - Wetten.nl",
                    Note = "Test",
                    SearchType = SearchType.SourceAndCatalog
                }
            };
            var request = new SourceAndCatalogAlertReplayRequest
            {
                Sort = SourceSortOrder.PublicationDate,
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
                SearchText = "Wetten.nl (wetten.nl)"
            };
            _mockSourceAndCatalogAlertReplayExecutor.Setup(x => x.Execute(It.IsAny<SourceAndCatalogAlertReplayRequest>())).Returns(response);

            //Act
            var actual = _target.SourceAndCatalogAlertReplay(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("Source and catalog - Wetten.nl", actual.AlertDetail.Name, "Alert name should be same");
            Assert.AreEqual(SearchType.SourceAndCatalog, actual.AlertDetail.SearchType);
            Assert.AreEqual("Test", actual.AlertDetail.Note);
            Assert.AreEqual(ResponseStatus.NoAccess, actual.Status);
            Assert.AreEqual(0, actual.Count);
        }

        /// <summary>
        /// Scenario: User performed search with search text, alphabetical and navigation filters
        /// Expectation: Result should contain source and catalog alert replay response. 
        ///</summary>
        [TestMethod]
        public void SourceSearchWithAlphabets()
        {
            //Arrange
            var request = new SourceListRequest
            {
                StartOffset = 0,
                UserId = 11109,
                SearchText = "recht",
                SearchTextIndex = 0,
                SortBy = SourceSortOrder.PublicationDate

            };
            request.AlphabeticalFilters.AddRange(new[] { "M", "A", "N", "I", "S", "H" });
            request.NavigationFilters.AddRange(new List<string> { "Publisher:Wolters Kluwer", "Source_HF:0|550_Boeken" });
            AppUsageLogRequest actualLogRequest = null;
            MockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(ResultParserTest.ResultTestData());
            _mockAppUserRepository.Setup(x => x.GetCompanyNameByUser(It.IsAny<int>())).Returns("Test Company");
            _mockAppUserRepository.Setup(x => x.GetCompanyId(It.IsAny<int>())).Returns(1);
            _mockAccessCodeFilterProvider.Setup(x => x.GetFilterByUser(It.IsAny<int>(), It.IsAny<int>())).Returns("AccessCode:(\"_FREE_\")");
            _mockBreadcrumbGenerator.Setup(x => x.GetBreadcrumbText()).Returns("Wolters Kluwer, Boeken");
            _mockLoggers.Setup(x => x.LogApplicationUsage(It.IsAny<AppUsageLogRequest>())).Callback((AppUsageLogRequest log) =>
            {
                actualLogRequest = log;
            });
            var expectedFilterPath = BreadcrumbType.Alphabet + ": " + string.Join(", ", request.AlphabeticalFilters) + ", " + BreadcrumbType.Navigation + ": " + "Wolters Kluwer, Boeken";

            //Act
            var actual = _target.Search(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual.Status);
            Assert.AreEqual(500, actual.Count);
            Assert.AreEqual(4, actual.Breadcrumb.Count);
            Assert.AreEqual(2, actual.Navigation.Count);
            Assert.AreEqual(7, actual.Sources.Count);
            Assert.IsNotNull(actualLogRequest);
            Assert.AreEqual(EventType.LogSourceSearchText, actualLogRequest.EventId);
            Assert.AreEqual("recht", actualLogRequest.SearchText);
            Assert.AreEqual(expectedFilterPath, actualLogRequest.FilterPath);
            _mockLoggers.Verify(x => x.LogApplicationUsage(It.IsAny<AppUsageLogRequest>()), Times.Once);
        }

        #endregion

        #region TestData

        /// <summary>
        /// Gets the library sources.
        /// </summary>
        /// <value>
        /// The library sources.
        /// </value>
        private static SolrResult LibrarySources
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
                                new DocumentField(SearchIndex.Publisher, "Kluwer"),
                                new DocumentField(SearchIndex.DateAdd, DateTime.SpecifyKind(new DateTime(2018, 06, 11, 00, 00, 00), DateTimeKind.Utc), typeof(DateTime?)),
                                new DocumentField(SearchIndex.Source, new[] {"Omtrent verwijzingsinstructies (1915-1952) - druk: 1"}),
                                new DocumentField(SearchIndex.IsbnIssn, "9789013150568"),
                                new DocumentField(SearchIndex.SourceId, 131, typeof (int?))
                            }
                        },
                        new SolrDocument
                        {
                            Fields = new List<DocumentField>
                            {
                                new DocumentField(SearchIndex.Publisher, "Kluwer"),
                                new DocumentField(SearchIndex.DateAdd, DateTime.SpecifyKind(new DateTime(2018, 07, 18, 00, 00, 00), DateTimeKind.Utc), typeof(DateTime?)),
                                new DocumentField(SearchIndex.Source, new[] {"Wegwijzer van Waterwet naar Omgevingswet 2018 - druk: 1"}),
                                new DocumentField(SearchIndex.IsbnIssn, "9789013150995"),
                                new DocumentField(SearchIndex.SourceId, 722, typeof (int?))
                            }
                        }
                    }
                };
            }
        }

        /// <summary>
        /// Gets the library sources search result.
        /// </summary>
        /// <value>
        /// The library sources search result.
        /// </value>
        private static SolrResult LibrarySourcesSearchResult
        {
            get
            {
                return new SolrResult
                {
                    NumberFound = 1,
                    Documents = new List<SolrDocument>
                    {
                        new SolrDocument
                        {
                            Fields = new List<DocumentField>
                            {
                                new DocumentField(SearchIndex.Publisher, "Kluwer"),
                                new DocumentField(SearchIndex.DateAdd, DateTime.SpecifyKind(new DateTime(2018, 06, 11, 00, 00, 00), DateTimeKind.Utc), typeof(DateTime?)),
                                new DocumentField(SearchIndex.Source, new[] {"Omtrent verwijzingsinstructies (1915-1952) - druk: 1"}),
                                new DocumentField(SearchIndex.IsbnIssn, "9789013150568"),
                                new DocumentField(SearchIndex.SourceId, 3911, typeof (int?))
                            }
                        }
                    }
                };
            }
        }

        /// <summary>
        /// Gets the source items.
        /// </summary>
        /// <value>
        /// The source items.
        /// </value>
        private static List<SourceItem> SourceItems
        {
            get
            {
                var sourceItems = new List<SourceItem>();
                var sourceItem = new SourceItem
                {
                    Id = 150,
                    Title = "NJ Feitenrechtspraak",
                    DisplayCode = "NJ"
                };
                sourceItems.Add(sourceItem);
                sourceItem = new SourceItem
                {
                    Id = 170,
                    Title = "Tijds. v. Ambtenarenrecht",
                    DisplayCode = "Tijds"
                };
                sourceItems.Add(sourceItem);
                return sourceItems;
            }
        }

        #endregion
    }
}