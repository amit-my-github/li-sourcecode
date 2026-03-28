using LI.BusinessLayer.AccessCode;
using LI.BusinessLayer.Document.HighlightedAnnotation;
using LI.BusinessLayer.Search;
using LI.BusinessLayer.Search.Navigation;
using LI.BusinessLayer.Search.Source;
using LI.BusinessLayer.Settings;
using LI.BusinessLayer.SubSite;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Core.Solr.Data;
using LI.Core.Solr.Field;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Awareness;
using LI.Data.Repository.Source;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.Awareness;
using LI.Model.BusinessModel.Digibieb;
using LI.Model.BusinessModel.Search;
using LI.Model.BusinessModel.Search.SourceSearch;
using LI.SolrClient.Configuration;
using LI.SolrClient.Core.DataType;
using LI.SolrClient.Query;
using LI.SolrClient.Results;
using LI.SolrClient.Search;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;

namespace LI.BusinessLayer.Test.Search.Source
{
    /// <summary>
    /// Source list searcher test class
    /// </summary>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
    [TestClass]
    public class SourceListSearcherTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private ISourceListSearcher _target;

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
        /// The mock feature access provider
        /// </summary>
        private Mock<IFeatureAccessProvider> _mockFeatureAccessProvider;

        /// <summary>
        /// The mock document annotation highlighted text provider
        /// </summary>
        private Mock<IDocumentAnnotationHighlightedTextProvider> _mockDocumentAnnotationHighlightedTextProvider;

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
            _solrIndexSearcher = new SolrIndexSearcher(subSiteCode, MockSolrSearcher.Object);
            _mockAppUserRepository = new Mock<IAppUserRepository>();
            _mockCollectionFilterProvider = new Mock<ICollectionFilterProvider>();
            _mockAlertRepository = new Mock<IAlertRepository>();
            _mockSharedAlertRepository = new Mock<ISharedAlertRepository>();
            _mockSourceAndCatalogAlertFilterProvider = new Mock<ISourceAndCatalogAlertFilterProvider>();
            _mockFeatureAccessProvider = new Mock<IFeatureAccessProvider>();
            _mockDocumentAnnotationHighlightedTextProvider = new Mock<IDocumentAnnotationHighlightedTextProvider>();
            _navigationRequestProcessor = new NavigationRequestProcessor(subSiteCode, new NavigationSelectionParser(subSiteCode, _mockAppUserRepository.Object, _mockCollectionFilterProvider.Object)
            {
                UiCultureCode = CultureCode.DutchNetherlands
            }, _mockCollectionFilterProvider.Object, _mockFeatureAccessProvider.Object, _mockDocumentAnnotationHighlightedTextProvider.Object)
            {
                UiCultureCode = CultureCode.DutchNetherlands
            };
            _mockAccessCodeFilterProvider = new Mock<IAccessCodeFilterProvider>();
            _mockSubSiteInformation = new Mock<ISubSiteInformation>();
            var sourceListSearcherUnitOfWork = new SourceListSearcherUnitOfWork(_mockAppUserRepository.Object, _mockAlertRepository.Object, _mockSharedAlertRepository.Object);
            _target = new SourceListSearcher(subSiteCode, _solrIndexSearcher, new SourceListFilterGenerator(subSiteCode, _navigationRequestProcessor)
            {
                UiCultureCode = CultureCode.DutchNetherlands
            }, _mockAccessCodeFilterProvider.Object, _mockSubSiteInformation.Object, _mockSourceAndCatalogAlertFilterProvider.Object, sourceListSearcherUnitOfWork)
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
            var request = new SourceListRequest
            {
                StartOffset = 0,
                UserId = 11109,
                SearchTextIndex = 0,
                SortBy = SourceSortOrder.PublicationDate
            };
            request.NavigationFilters.AddRange(new List<string>
            {
                "Publisher:Kluwer",
                "Source_HF:0|500_Naslagwerken$$0|600_Boeken"
            });
            MockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(ResultParserTest.ResultTestData());
            _mockAppUserRepository.Setup(x => x.GetCompanyNameByUser(It.IsAny<int>())).Returns("Test Company");
            _mockAppUserRepository.Setup(x => x.GetCompanyId(It.IsAny<int>())).Returns(2);
            _mockAccessCodeFilterProvider.Setup(x => x.GetFilterByUser(It.IsAny<int>(), It.IsAny<int>())).Returns("AccessCode:(\"_FREE_\")");

            //Act
            var actual = _target.Search(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(2, _target.NavigationBreadcrumb.Count);
            Assert.AreEqual(5, _solrIndexSearcher.FilterQueries.Count);
            Assert.AreEqual(2, _solrIndexSearcher.ExtraParams.Count);
            Assert.AreEqual(1, _solrIndexSearcher.ExcludedFilterQueries.Count);
            CollectionAssert.AreEqual(ExpectedFieldsInQuery, _solrIndexSearcher.Fields.ToArray());
        }

        /// <summary>
        /// Scenario: Test method for "Search" with null.
        /// Expectation: Result should be null. 
        ///</summary>
        [TestMethod]
        public void SearchWithNullTest()
        {
            //Act
            var actual = _target.Search(null);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test method for "GetSources" with null.
        /// Expectation: Result should be null. 
        ///</summary>
        [TestMethod]
        public void GetSourcesWithNullTest()
        {
            //Act
            var actual = _target.GetSources(null);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test method for "GetSources"
        /// Expectation: Result should be same as expected. 
        ///</summary>
        [TestMethod]
        public void GetSourcesTest()
        {
            //Arrange
            var request = new SourceRequest
            {
                StartOffset = 0,
                UserId = 11109,
                SearchText = "abc"
            };
            MockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(ResultParserTest.ResultTestData());
            _mockAccessCodeFilterProvider.Setup(x => x.GetFilterByUser(It.IsAny<int>(), It.IsAny<int>())).Returns("AccessCode:(\"_FREE_\")");
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(new AppUserDTO { CompID = 2 });

            //Act
            var actual = _target.GetSources(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(500, actual.NumberFound);
        }

        /// <summary>
        /// Scenario: Test method for "GetReferenceBooks" with null.
        /// Expectation: Result should be null. 
        ///</summary>
        [TestMethod]
        public void GetReferenceBooksWithNullTest()
        {
            //Act
            var actual = _target.GetReferenceBooks(null);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: When user search for some source from the source list page.
        /// Expectation: Result should not be null and returns all the sources start with A and other than alphabetic letters.
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void SearchWithSearchTextTest()
        {
            //Arrange
            var request = new SourceListRequest
            {
                StartOffset = 0,
                UserId = 11109,
                SearchTextIndex = 0,
                SearchText = "NJ",
                SortBy = SourceSortOrder.Name
            };
            MockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(GetSourceResultAfterFilterApplied());
            _mockAppUserRepository.Setup(x => x.GetCompanyNameByUser(It.IsAny<int>())).Returns("Test Company");
            _mockAppUserRepository.Setup(x => x.GetCompanyId(It.IsAny<int>())).Returns(2);
            _mockAccessCodeFilterProvider.Setup(x => x.GetFilterByUser(It.IsAny<int>(), It.IsAny<int>())).Returns("AccessCode:(\"_FREE_\")");

            //Act
            _target.UiCultureCode = CultureCode.DutchBelgium;
            var actual = _target.Search(request);
            _target.UiCultureCode = CultureCode.DutchNetherlands;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, _target.NavigationBreadcrumb.Count);
            Assert.AreEqual(4, _solrIndexSearcher.FilterQueries.Count);
            Assert.AreEqual(2, _solrIndexSearcher.ExtraParams.Count);
            Assert.AreEqual(1, _solrIndexSearcher.ExcludedFilterQueries.Count);
            Assert.AreEqual(1, _solrIndexSearcher.OrderBy.Count);
            Assert.IsNull(_solrIndexSearcher.ResultExpanding);
            Assert.IsNull(_solrIndexSearcher.ResultCollapsing);
        }

        /// <summary>
        /// Scenario: When user applied alphabetical filter ("A", "#") from the source list page.
        /// Expectation: Result should not be null and returns all the sources start with A and other than alphabetic letters.
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void SearchWithAlphabeticalFilterTest()
        {
            //Arrange
            var request = new SourceListRequest
            {
                StartOffset = 0,
                UserId = 11109,
                SearchTextIndex = 0,
                SortBy = SourceSortOrder.PublicationDate
            };
            request.AlphabeticalFilters.AddRange(new List<string> { AlphabeticalFilter.NonAlphabet, "A" });
            MockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(GetSourceResultAfterFilterApplied());
            _mockAppUserRepository.Setup(x => x.GetCompanyNameByUser(It.IsAny<int>())).Returns("Test Company");
            _mockAppUserRepository.Setup(x => x.GetCompanyId(It.IsAny<int>())).Returns(2);
            _mockAccessCodeFilterProvider.Setup(x => x.GetFilterByUser(It.IsAny<int>(), It.IsAny<int>())).Returns("AccessCode:(\"_FREE_\")");

            //Act
            var actual = _target.Search(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, _target.NavigationBreadcrumb.Count);
            Assert.AreEqual(4, _solrIndexSearcher.FilterQueries.Count);
            Assert.AreEqual(2, _solrIndexSearcher.ExtraParams.Count);
            Assert.AreEqual(1, _solrIndexSearcher.ExcludedFilterQueries.Count);
            Assert.IsNull(_solrIndexSearcher.ResultExpanding);
            Assert.IsNull(_solrIndexSearcher.ResultCollapsing);
        }

        /// <summary>
        /// Scenario: When user applied alphabetical filter ("A", "#") from the source list page.
        /// Expectation: Result should not be null and returns all the sources start with A and other than alphabetic letters.
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void SearchWithCollectionFilterTest()
        {
            //Arrange
            var request = new SourceListRequest
            {
                StartOffset = 0,
                UserId = 11109,
                SearchTextIndex = 0,
                SortBy = SourceSortOrder.PublicationDate
            };
            request.NavigationFilters.Add(string.Concat(Core.Search.Navigation.CustomNavigations.SourceCollection, ":7985"));
            var expectedCollectionFilterName = "Collection-Filter";
            MockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(GetSourceResultAfterFilterApplied());
            _mockAppUserRepository.Setup(x => x.GetCompanyNameByUser(It.IsAny<int>())).Returns("Test Company");
            _mockAppUserRepository.Setup(x => x.GetCompanyId(It.IsAny<int>())).Returns(2);
            _mockAccessCodeFilterProvider.Setup(x => x.GetFilterByUser(It.IsAny<int>(), It.IsAny<int>())).Returns("AccessCode:(\"_FREE_\")");
            _mockCollectionFilterProvider.Setup(x => x.CollectionNames).Returns(new List<string> { "Collection-Filter" });

            //Act
            var actual = _target.Search(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, _target.NavigationBreadcrumb.Count);
            Assert.IsNotNull(_target.NavigationBreadcrumb.FirstOrDefault());
            Assert.AreEqual(expectedCollectionFilterName, _target.NavigationBreadcrumb.FirstOrDefault()?.Text);
            Assert.IsNull(_solrIndexSearcher.ResultExpanding);
            Assert.IsNull(_solrIndexSearcher.ResultCollapsing);
        }

        /// <summary>
        /// Scenario: Test method With null request.  
        /// Expectation: Result should be null.
        ///</summary>
        [TestMethod]
        public void GetLibrarySourcesNullRequestTest()
        {
            //Act 
            var actual = _target.GetLibrarySources(null);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test method for verifying the library source items are not available in db.  
        /// Expectation: Expected response should not contain any the library source items.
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
            Assert.AreEqual(0, actual.NumberFound);
            Assert.IsNull(actual.Documents);
        }

        /// <summary>
        /// Scenario: Test method for verifying the library source data.
        /// Expectation: Expected response should contain the library source documents.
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
            Assert.AreEqual(2, actual.NumberFound);
            Assert.IsNotNull(actual.Documents);
            Assert.AreEqual(2, actual.Documents.Count);
        }

        /// <summary>
        /// Scenario: Test method for verifying the library source based on source searchText value.
        /// Expectation: Expected response should contain the library source documents.
        ///</summary>
        [TestMethod]
        public void GetLibrarySourcesWithSourceSearchTextTest()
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
            Assert.AreEqual(1, actual.NumberFound);
            Assert.IsNotNull(actual.Documents);
            Assert.AreEqual(1, actual.Documents.Count);
        }

        /// <summary>
        /// Scenario: Test method for verifying the source image.
        /// Expectation: Expected response should contain the source image documents.
        ///</summary>

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void SourceImageSearchTest()
        {
            //Arrange
            var request = new SourceListRequest
            {
                StartOffset = 0,
                UserId = 114907,
                SortBy = SourceSortOrder.PublicationDate
            };
            const int companyId = 2;
            MockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(ResultParserTest.LibraryCatalogResultTestData);
            _mockAppUserRepository.Setup(x => x.GetCompanyNameByUser(It.IsAny<int>())).Returns("Test Company");
            _mockAppUserRepository.Setup(x => x.GetCompanyId(It.IsAny<int>())).Returns(companyId);

            //Act
            var actual = _target.Search(request);

            //Assert
            Assert.IsTrue(_solrIndexSearcher.Fields.Any(x => x.Equals(SearchIndex.DocumentVisibility)));
            Assert.AreEqual(2, _solrIndexSearcher.FilterQueries.Count);
            Assert.IsNotNull(actual);
            Assert.AreEqual(2, actual.NumberFound);
            Assert.IsNotNull(actual.Documents);
            Assert.AreEqual(2, actual.Documents.Count);
        }

        /// <summary>
        /// Scenario: Test method for "Search".
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void SearchTestForSourceAndCatalogAlertExecutionModeNew()
        {
            //Arrange
            var request = new SourceListRequest
            {
                StartOffset = 0,
                UserId = 113720,
                SearchTextIndex = 0,
                SortBy = SourceSortOrder.PublicationDate,
                ExecutionMode = AwarenessExecutionMode.New,
                AlertId = 1
            };
            request.NavigationFilters.AddRange(new List<string>
            {
                "Publisher:Kluwer",
                "Source_HF:0|500_Naslagwerken$$0|600_Boeken"
            });
            var filterQueries = new SolrNoCacheQuery(new SolrRangeQuery<SolrDate?>(SearchIndex.DateAdd, new SolrDate(new DateTime(2019, 01, 02, 11, 45, 20), true), null));
            MockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(ResultParserTest.ResultTestData());
            _mockAppUserRepository.Setup(x => x.GetCompanyNameByUser(It.IsAny<int>())).Returns("Test Company");
            _mockAppUserRepository.Setup(x => x.GetCompanyId(It.IsAny<int>())).Returns(2);
            _mockAccessCodeFilterProvider.Setup(x => x.GetFilterByUser(It.IsAny<int>(), It.IsAny<int>())).Returns("AccessCode:(\"_FREE_\")");
            _mockAlertRepository.Setup(x => x.GetAlertDetailWithAccessData(It.IsAny<int>(), It.IsAny<int>())).Returns(AlertDetails);
            _mockSourceAndCatalogAlertFilterProvider.Setup(x => x.GetFilters(It.IsAny<Alert>(), It.IsAny<AlertSearch>(), It.IsAny<int>())).Returns(new List<ISolrQuery> { filterQueries });
            _mockAlertRepository.Setup(x => x.UpdateLastSearchDate(It.IsAny<int>()));

            //Act
            var actual = _target.Search(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(2, _target.NavigationBreadcrumb.Count);
            Assert.AreEqual(2, _solrIndexSearcher.ExtraParams.Count);
            Assert.AreEqual(1, _solrIndexSearcher.ExcludedFilterQueries.Count);
            Assert.AreEqual(6, _solrIndexSearcher.FilterQueries.Count);
            CollectionAssert.AreEqual(ExpectedFieldsInQuery, _solrIndexSearcher.Fields.ToArray());
        }

        /// <summary>
        /// Scenario: Test method for "Search".
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void SearchTestForSourceAndCatalogAlertExecution()
        {
            //Arrange
            var request = new SourceListRequest
            {
                StartOffset = 0,
                UserId = 11109,
                SearchTextIndex = 0,
                SortBy = SourceSortOrder.PublicationDate,
                ExecutionMode = AwarenessExecutionMode.NewSinceLastAlertSent,
                AlertId = 1
            };
            request.NavigationFilters.AddRange(new List<string>
            {
                "Publisher:Kluwer",
                "Source_HF:0|500_Naslagwerken$$0|600_Boeken"
            });
            MockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(ResultParserTest.ResultTestData());
            _mockAppUserRepository.Setup(x => x.GetCompanyNameByUser(It.IsAny<int>())).Returns("Test Company");
            _mockAppUserRepository.Setup(x => x.GetCompanyId(It.IsAny<int>())).Returns(2);
            _mockAccessCodeFilterProvider.Setup(x => x.GetFilterByUser(It.IsAny<int>(), It.IsAny<int>())).Returns("AccessCode:(\"_FREE_\")");
            _mockAlertRepository.Setup(x => x.GetAlertDetailWithAccessData(It.IsAny<int>(), It.IsAny<int>())).Returns(AlertDetails);
            _mockSourceAndCatalogAlertFilterProvider.Setup(x => x.GetFilters(It.IsAny<Alert>(), It.IsAny<AlertSearch>(), It.IsAny<int>())).Returns(new List<ISolrQuery>());

            //Act
            var actual = _target.Search(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(2, _target.NavigationBreadcrumb.Count);
            Assert.AreEqual(2, _solrIndexSearcher.ExtraParams.Count);
            Assert.AreEqual(1, _solrIndexSearcher.ExcludedFilterQueries.Count);
            Assert.AreEqual(5, _solrIndexSearcher.FilterQueries.Count);
            CollectionAssert.AreEqual(ExpectedFieldsInQuery, _solrIndexSearcher.Fields.ToArray());
        }

        /// <summary>
        /// Scenario: Test method for "Search".
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void SearchTestForAlertExecutionSinceLastSearch()
        {
            //Arrange
            var request = new SourceListRequest
            {
                StartOffset = 0,
                UserId = 11109,
                SearchTextIndex = 0,
                SortBy = SourceSortOrder.PublicationDate,
                ExecutionMode = AwarenessExecutionMode.NewSinceLastAlertSent,
                AlertId = 1
            };
            request.NavigationFilters.AddRange(new List<string>
            {
                "Publisher:Kluwer",
                "Source_HF:0|500_Naslagwerken$$0|600_Boeken"
            });
            MockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(ResultParserTest.ResultTestData());
            _mockAppUserRepository.Setup(x => x.GetCompanyNameByUser(It.IsAny<int>())).Returns("Test Company");
            _mockAppUserRepository.Setup(x => x.GetCompanyId(It.IsAny<int>())).Returns(2);
            _mockAccessCodeFilterProvider.Setup(x => x.GetFilterByUser(It.IsAny<int>(), It.IsAny<int>())).Returns("AccessCode:(\"_FREE_\")");
            _mockAlertRepository.Setup(x => x.GetAlertDetailWithAccessData(It.IsAny<int>(), It.IsAny<int>())).Returns(AlertDetail);
            _mockSourceAndCatalogAlertFilterProvider.Setup(x => x.GetFilters(It.IsAny<Alert>(), It.IsAny<AlertSearch>(), It.IsAny<int>())).Returns(new List<ISolrQuery>());

            //Act
            var actual = _target.Search(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(2, _target.NavigationBreadcrumb.Count);
            Assert.AreEqual(2, _solrIndexSearcher.ExtraParams.Count);
            Assert.AreEqual(1, _solrIndexSearcher.ExcludedFilterQueries.Count);
            Assert.AreEqual(5, _solrIndexSearcher.FilterQueries.Count);
            CollectionAssert.AreEqual(ExpectedFieldsInQuery, _solrIndexSearcher.Fields.ToArray());
        }

        /// <summary>
        /// Scenario: Test method for verifying the library source based on isbn searchText value.
        /// Expectation: Expected response should contain the library source documents.
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Isbn")]
        [TestMethod]
        public void GetLibrarySourcesWithIsbnSearchTextTest()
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
            Assert.AreEqual(1, actual.NumberFound);
            Assert.IsNotNull(actual.Documents);
            Assert.AreEqual(1, actual.Documents.Count);
        }

        /// <summary>
        /// Scenario: Test method for verifying the library catalog source.
        /// Expectation: Expected response should contain the library catalog source documents.
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void LibraryCatalogSourceSearchTest()
        {
            //Arrange
            var request = new SourceListRequest
            {
                StartOffset = 0,
                UserId = 114907,
                SortBy = SourceSortOrder.PublicationDate
            };
            const int companyId = 2;
            var libraryCatalogCompanyAccessCode = string.Format(CultureInfo.InvariantCulture, "LICATALOG_{0}_NW", companyId);
            MockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(ResultParserTest.LibraryCatalogResultTestData);
            _mockAppUserRepository.Setup(x => x.GetCompanyNameByUser(It.IsAny<int>())).Returns("Test Company");
            _mockAppUserRepository.Setup(x => x.GetCompanyId(It.IsAny<int>())).Returns(companyId);
            _mockAccessCodeFilterProvider.Setup(x => x.GetFilterByUser(It.IsAny<int>(), It.IsAny<int>())).Returns("AccessCode:(\"_FREE_\" OR \"LICATALOG_2_NW\")");

            //Act
            var actual = _target.Search(request);

            //Assert
            Assert.IsTrue(_solrIndexSearcher.Fields.Any(x => x.Equals(SearchIndex.DocumentVisibility)));
            Assert.AreEqual(3, _solrIndexSearcher.FilterQueries.Count);
            var accessCodes = (SolrQuery)_solrIndexSearcher.FilterQueries.FirstOrDefault();
            Assert.IsNotNull(accessCodes);
            Assert.IsTrue(!string.IsNullOrWhiteSpace(accessCodes.Query));
            Assert.IsTrue(accessCodes.Query.Contains(libraryCatalogCompanyAccessCode), "Catalog access code doesn't exist for company.");
            var documentVisibilityQuery = (SolrMultipleValueFieldQuery)_solrIndexSearcher.FilterQueries.ElementAt(1);
            Assert.IsNotNull(documentVisibilityQuery);
            Assert.AreEqual(SearchIndex.DocumentVisibility, documentVisibilityQuery.FieldName);
            Assert.AreEqual(2, documentVisibilityQuery.FieldValues.Count());
            Assert.AreEqual(DocumentVisibility.Source, documentVisibilityQuery.FieldValues.FirstOrDefault());
            Assert.AreEqual(DocumentVisibility.Catalog, documentVisibilityQuery.FieldValues.LastOrDefault(), "Catalog not included in document visibility filter query.");
            Assert.IsNotNull(actual);
            Assert.AreEqual(2, actual.NumberFound);
            Assert.IsNotNull(actual.Documents);
            Assert.AreEqual(2, actual.Documents.Count);
        }

        #endregion

        #region TestData

        /// <summary>
        /// Gets the source result after filter applied.
        /// </summary>
        /// <returns>
        /// Returns Solr result
        /// </returns>
        private static SolrResult GetSourceResultAfterFilterApplied()
        {
            return new SolrResult
            {
                NumberFound = 10,
                FacetFields = new Dictionary<string, ICollection<KeyValuePair<string, int>>>
                {
                    {
                        "Publisher",
                        new List<KeyValuePair<string, int>>
                        {
                            new KeyValuePair<string, int>("SDU", 5)
                        }
                    },
                    {
                        "Source_HF",
                        new List<KeyValuePair<string, int>>
                        {
                            new KeyValuePair<string, int>("0|600_Boeken", 5)

                        }
                    }
                },
                Documents = new List<SolrDocument>
                {
                    new SolrDocument
                    {
                        Fields = new List<DocumentField>
                        {
                            new DocumentField(SearchIndex.SourceId, 28),
                            new DocumentField(SearchIndex.PrimaryTitle, "Ars Aequi Maandblad - AA"),
                            new DocumentField(SearchIndex.Source, new[] {"AA"}),
                            new DocumentField(SearchIndex.Publisher, "Ars Aequi"),
                            new DocumentField(SearchIndex.SourceType, "JOURNAL"),
                            new DocumentField(SearchIndex.DocumentVisibility, new[] {DocumentVisibility.Source}),
                            new DocumentField(SearchIndex.IssueNumber, "AA/2013/000013"),
                            new DocumentField(SearchIndex.DatePublication, DateTime.SpecifyKind(new DateTime(2013, 12, 20, 00, 00, 00), DateTimeKind.Utc), typeof(DateTime?)),
                            new DocumentField(SearchIndex.SourceHf, new[] {"0|200_Tijdschriften", "1|200_Tijdschriften|250_AA"}),
                            new DocumentField(SearchIndex.Url, "/search?fq=Source_HF:1|200_Tijdschriften|250_AA"),
                            new DocumentField(SearchIndex.DateAdd, DateTime.SpecifyKind(new DateTime(2013, 12, 22, 00, 00, 00), DateTimeKind.Utc), typeof(DateTime?))
                        }
                    },
                    new SolrDocument
                    {
                        Fields = new List<DocumentField>
                        {
                            new DocumentField(SearchIndex.SourceId, 2008),
                            new DocumentField(SearchIndex.PrimaryTitle, "Algemene voorwaarden"),
                            new DocumentField(SearchIndex.Source, new[] {"Algemene voorwaarden"}),
                            new DocumentField(SearchIndex.Publisher, "Berkeley Bridge"),
                            new DocumentField(SearchIndex.DocumentVisibility, new[] {DocumentVisibility.Source}),
                            new DocumentField(SearchIndex.SourceType, "REF_GUIDE"),
                            new DocumentField(SearchIndex.SourceHf, new[] {"0|500_Naslagwerken", "1|500_Naslagwerken|250_Algemene voorwaarden"}),
                            new DocumentField(SearchIndex.Url, "https://bridge-to-knowledge.nl/li/inlog.html")
                        }
                    },
                    new SolrDocument
                    {
                        Fields = new List<DocumentField>
                        {
                            new DocumentField(SearchIndex.SourceId, 2008),
                            new DocumentField(SearchIndex.PrimaryTitle, "Asser (ad) Algemeen deel*"),
                            new DocumentField(SearchIndex.Source, new[] {"Asser (ad) Algemeen deel*"}),
                            new DocumentField(SearchIndex.Publisher, "Kluwer"),
                            new DocumentField(SearchIndex.DocumentVisibility, new[] {DocumentVisibility.Source}),
                            new DocumentField(SearchIndex.SourceType, "REF_GUIDE"),
                            new DocumentField(SearchIndex.SourceHf, new[] {"0|600_Boeken", "1|600_Boeken|250_Asser Serie"}),
                            new DocumentField(SearchIndex.Url, "/search?fq=Source_HF%3A2%7C500_Naslagwerken%7C250_Asser%20Serie%7C250_Asser%20%28ad%29%20Algemeen%20deel*"),
                        }
                    },
                    new SolrDocument
                    {
                        Fields = new List<DocumentField>
                        {
                            new DocumentField(SearchIndex.SourceId, 2264),
                            new DocumentField(SearchIndex.PrimaryTitle, "Academie voor Arbeidsrecht - ARBAC"),
                            new DocumentField(SearchIndex.Source, new[] {"ARBAC"}),
                            new DocumentField(SearchIndex.Publisher, "BJu"),
                            new DocumentField(SearchIndex.SourceType, "JOURNAL"),
                            new DocumentField(SearchIndex.SourceHf, new[] {"0|200_Tijdschriften", "1|200_Tijdschriften|250_ARBAC"}),
                            new DocumentField(SearchIndex.Url, "/documents/12147772"),
                        }
                    }
                },
                ExpandedResults = new List<ExpandedResult>
                {
                    new ExpandedResult
                    {
                        Name = "1|500_Naslagwerken|250_Asser Serie",
                        NumberFound = 50,
                        Documents = new List<SolrDocument>
                        {
                            new SolrDocument
                            {
                                Fields = new List<DocumentField>
                                {
                                    new DocumentField(SearchIndex.SourceId, 20085),
                                    new DocumentField(SearchIndex.PrimaryTitle, "Asser (ad) Algemeen deel**"),
                                    new DocumentField(SearchIndex.Source, new[] {"Asser (ad) Algemeen deel**"}),
                                    new DocumentField(SearchIndex.Publisher, "Kluwer"),
                                    new DocumentField(SearchIndex.SourceType, "REF_GUIDE"),
                                    new DocumentField(SearchIndex.SourceHf, new[] {"0|600_Boeken", "1|600_Boeken|250_Asser Serie"}),
                                    new DocumentField(SearchIndex.Url, "/search?fq=Source_HF%3A2%7C500_Naslagwerken%7C250_Asser%20Serie%7C250_Asser%20%28ad%29%20Algemeen%20deel**"),
                                }
                            }
                        }
                    }
                }
            };
        }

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
                                new DocumentField(SearchIndex.SourceId, 131, typeof (int?))
                            }
                        }
                    }
                };
            }
        }

        /// <summary>
        /// Gets the expected fields in query.
        /// </summary>
        /// <value>
        /// The expected fields in query.
        /// </value>
        private static string[] ExpectedFieldsInQuery => new[] { SearchIndex.Source, SearchIndex.PrimaryTitle, SearchIndex.SourceType, SearchIndex.Url, SearchIndex.SourceId, SearchIndex.IssueNumber, SearchIndex.DatePublication, SearchIndex.Publisher, SearchIndex.SourceHf, SearchIndex.Id, SearchIndex.Authors, SearchIndex.DocumentVisibility, SearchIndex.SpecialFeatures, SearchIndex.IsbnIssn };

        /// <summary>
        /// Gets the alert information.
        /// </summary>
        /// <value>
        /// The alert information.
        /// </value>
        private static DataSet AlertDetails
        {
            get
            {
                var alerts = new DataSet("Alerts") { Locale = CultureInfo.InvariantCulture };
                using (var alert = new DataTable("Alert"))
                {
                    alert.Locale = CultureInfo.InvariantCulture;
                    alert.Clear();
                    alert.Columns.Add("ID", typeof(int));
                    alert.Columns.Add("UserID", typeof(int));
                    alert.Columns.Add("SaveDate", typeof(DateTime));
                    alert.Columns.Add("CriteriaModifiedOn", typeof(DateTime));
                    alert.Columns.Add("DateCreated", typeof(DateTime));
                    alert.Columns.Add("LastSearchDate", typeof(DateTime));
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
                    dataRow["LastSearchDate"] = new DateTime(2020, 01, 01, 00, 00, 00);
                    dataRow["SearchType"] = SearchType.SourceAndCatalog;
                    dataRow["SearchInfo"] = "<all><searchtext><![CDATA[*]]></searchtext><SortBy>RELEVANCE_DESC</SortBy></all>";
                    dataRow["Name"] = "a12345";
                    dataRow["Type"] = 2501;
                    alert.Rows.Add(dataRow);
                    alerts.Tables.Add(alert);
                }
                return alerts;
            }
        }

        /// <summary>
        /// Gets the alert detail.
        /// </summary>
        /// <value>
        /// The alert detail.
        /// </value>
        private static DataSet AlertDetail
        {
            get
            {
                var alerts = new DataSet("Alerts") { Locale = CultureInfo.InvariantCulture };
                using (var alert = new DataTable("Alert"))
                {
                    alert.Locale = CultureInfo.InvariantCulture;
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
                    dataRow["SearchInfo"] = "<all><searchtext><![CDATA[*]]></searchtext><SortBy>RELEVANCE_DESC</SortBy></all>";
                    dataRow["Name"] = "a12345";
                    dataRow["Type"] = 2501;
                    alert.Rows.Add(dataRow);
                    alerts.Tables.Add(alert);
                }
                return alerts;
            }
        }

        #endregion
    }
}
