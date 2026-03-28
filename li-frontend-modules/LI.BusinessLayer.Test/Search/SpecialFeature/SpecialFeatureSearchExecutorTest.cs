using LI.BusinessLayer.Search;
using LI.BusinessLayer.Search.Data;
using LI.BusinessLayer.Search.Navigation;
using LI.BusinessLayer.Search.SpecialFeature;
using LI.BusinessLayer.Search.TextSearch;
using LI.BusinessLayer.Test.Search.TextSearch;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Core.Search.Navigation;
using LI.Core.Solr.Field;
using LI.Data.Entity.DTO;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.Search.Navigation;
using LI.Model.BusinessModel.Search.SpecialFeature;
using LI.Model.BusinessModel.SearchV2;
using LI.SolrClient.Query;
using LI.SolrClient.Results;
using LI.SolrClient.Search.Facet;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using SpecialFeatureLink = LI.Model.BusinessModel.Documents.SpecialFeatureLink;

namespace LI.BusinessLayer.Test.Search.SpecialFeature
{
    /// <summary>
    /// Special feature search executor test class.
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class SpecialFeatureSearchExecutorTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private ISearchExecutor _target;

        /// <summary>
        /// The mock text searcher
        /// </summary>
        private Mock<ITextSearcher> _mockTextSearcher;

        /// <summary>
        /// The mock solr document parser
        /// </summary>
        private Mock<ISolrDocumentParser> _mockSolrDocumentParser;

        /// <summary>
        /// The mock special feature search helper
        /// </summary>
        private Mock<ISpecialFeatureSearchHelper> _mockSpecialFeatureSearchHelper;

        /// <summary>
        /// The mock logger
        /// </summary>
        private Mock<ILogger> _mockLogger;

        /// <summary>
        /// The mock application user repository
        /// </summary>
        private Mock<IAppUserRepository> _mockAppUserRepository;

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
            const string subSiteCode = SubSiteCode.LegalIntelligence;
            _mockSolrDocumentParser = new Mock<ISolrDocumentParser>();
            _mockTextSearcher = new Mock<ITextSearcher>();
            _mockSpecialFeatureSearchHelper = new Mock<ISpecialFeatureSearchHelper>();
            _mockLogger = new Mock<ILogger>();
            _mockAppUserRepository = new Mock<IAppUserRepository>();
            _target = new SpecialFeatureSearchExecutor(subSiteCode, _mockTextSearcher.Object, _mockSolrDocumentParser.Object, _mockSpecialFeatureSearchHelper.Object, _mockLogger.Object, _mockAppUserRepository.Object)
            {
                UiCultureCode = CultureCode.DutchNetherlands
            };
            _mockTextSearcher.SetupGet(x => x.Filters).Returns(new List<ISolrQuery>());
            _mockTextSearcher.SetupGet(x => x.ExtraParams).Returns(new List<KeyValuePair<string, string>>());
            _mockTextSearcher.SetupGet(x => x.Fields).Returns(new List<string>());
            _mockTextSearcher.SetupGet(x => x.FacetQueries).Returns(new List<SolrFacetQuery>());
            _mockLogger.SetupGet(x => x.NavigationFilters).Returns(new List<string>());
            _mockSolrDocumentParser.SetupGet(x => x.ExpandedResults).Returns(new List<ExpandedResult>());
            _mockSolrDocumentParser.SetupGet(x => x.TopResults).Returns(new List<BusinessLayer.Search.Data.TopResult>());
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

        #region Method

        /// <summary>
        /// Scenario: Test "Execute" method when search request is null.
        /// Expectation: Result should be same as expected. 
        ///</summary>
        [TestMethod]
        public void ExecuteWithNullRequestTest()
        {
            //Act
            var actual = _target.Execute(null);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test "Execute" method when special feature object without any document identifier.
        /// Expectation: Result should be same as expected. 
        ///</summary>
        [TestMethod]
        public void ExecuteWithInvalidSpecialFeatureSearchTest()
        {
            //Arrange
            var request = new SearchRequest { UserId = 114907, SpecialFeatureSearch = new SpecialFeatureSearch { SpecialFeatureName = SpecialFeatureLinkType.LawHistory } };

            //Act
            var actual = _target.Execute(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsFalse(actual.Documents.HasItem());
        }

        /// <summary>
        /// Scenario: Test "Execute" method when invalid user request.
        /// Expectation: Result should be same as expected. 
        ///</summary>
        [TestMethod]
        public void ExecuteWithInvalidUserRequestTest()
        {
            //Arrange
            var request = new SearchRequest { UserId = 114907, SpecialFeatureSearch = new SpecialFeatureSearch { SpecialFeatureName = SpecialFeatureLinkType.LawHistory } };
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns((AppUserDTO)null);

            //Act
            var actual = _target.Execute(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsFalse(actual.Documents.HasItem());
        }

        /// <summary>
        /// Scenario: Test "Execute" method when cross reference search performed with non searchable special feature via API.
        /// Expectation: Result should be same as expected. 
        ///</summary>
        [TestMethod]
        public void ExecuteWhenCrossReferenceSearchPerformedWithNonSearchableSpecialFeatureViaApiTest()
        {
            //Arrange
            var request = new SearchRequest {UserId = 114907, SpecialFeatureSearch = new SpecialFeatureSearch {SpecialFeatureName = SpecialFeatureLinkType.Treaty, DocumentId = "2114907"}, SearchLogging = new SearchLogging {ApplicationName = Application.Api}, SearchType = SearchType.ParliamentHistory};
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(new AppUserDTO { CompID = 729 });

            //Act
            var actual = _target.Execute(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsFalse(actual.Documents.HasItem());
        }

        /// <summary>
        /// Scenario: Test "Execute" method when user had requested law history special feature of document.
        /// Expectation: Result should be same as expected. 
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void ExecuteWithLawHistoryTest()
        {
            //Arrange
            const bool expectedPreventBookGrouping = false;
            var actualPreventBookGrouping = true;
            var request = new SearchRequest
            {
                UserId = 11109,
                SearchType = SearchType.ParliamentHistory,
                StartOffset = 0,
                SearchOption = new SearchOption(),
                SearchLogging = new SearchLogging { SearchAction = SearchAction.Search },
                SpecialFeatureSearch = new SpecialFeatureSearch
                {
                    DocumentId = "10001",
                    SpecialFeatureName = SpecialFeatureLinkType.LawHistory
                }
            };
            request.Filters.Add("Source:wetten.nl");
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(new AppUserDTO { CompID = 729 });
            _mockSpecialFeatureSearchHelper.Setup(x => x.GetSpecialFeatureSearchData(It.IsAny<SearchRequest>(), It.IsAny<int>(), It.IsAny<bool>())).Returns(GetSpecialFeatureSearchDataInformation());
            _mockTextSearcher.Setup(x => x.Search(It.IsAny<SearchRequest>())).Callback((SearchRequest searchRequest) =>
            {
                actualPreventBookGrouping = searchRequest.SearchOption?.PreventGrouping ?? false;
            }).Returns(TextSearcherTest.ResultTestData());
            _mockLogger.Setup(x => x.LogUsage());
            _mockSolrDocumentParser.Setup(x => x.Parse(It.IsAny<ICollection<SolrDocument>>())).Returns(GetDocumentsWithSpecialFeatures());
            _mockSpecialFeatureSearchHelper.SetupSequence(x => x.ParseNavigation(It.IsAny<SolrResult>(), It.IsAny<int>())).Returns(GetNavigationGroupsWithOneItem()).Returns(GetNavigationParseResult());
            _mockSpecialFeatureSearchHelper.Setup(x => x.GetNavigation(It.IsAny<SpecialFeatureSearchData>(), It.IsAny<List<NavigationGroup>>())).Returns(GetNavigationGroups());

            //Act
            var actual = _target.Execute(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.Documents.HasItem());
            Assert.IsNotNull(actual.SpecialFeatureMetadata);
            Assert.IsTrue(actual.NavigationGroups.HasItem());
            Assert.AreEqual(2, actual.NavigationGroups.Count);
            Assert.AreEqual(SearchIndex.Publisher, actual.NavigationGroups.First().Field);
            Assert.IsTrue(actual.NavigationGroups.First().NavigationItems.HasItem());
            Assert.AreEqual(1, actual.NavigationGroups.First().NavigationItems.Count);
            Assert.AreEqual(100, actual.NavigationGroups.First().NavigationItems.First().Count);
            Assert.AreEqual(expectedPreventBookGrouping, actualPreventBookGrouping);
            _mockLogger.Verify(x => x.LogUsage(), Times.AtLeastOnce);
        }

        /// <summary>
        /// Scenario: Test "Execute" method when user had requested ecli special feature of document.
        /// Expectation: Result should be same as expected. 
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void ExecuteWithEcliSpecialFeatureTest()
        {
            //Arrange
            var request = new SearchRequest
            {
                UserId = 11109,
                SearchType = SearchType.ParliamentHistory,
                StartOffset = 0,
                SearchOption = new SearchOption(),
                SearchLogging = new SearchLogging { SearchAction = SearchAction.Search },
                SpecialFeatureSearch = new SpecialFeatureSearch
                {
                    DocumentId = "10001",
                    SpecialFeatureName = SpecialFeatureLinkType.Ecli
                }
            };
            var specialFeatureSearchDataInformation = GetSpecialFeatureSearchDataInformationForEcli();
            specialFeatureSearchDataInformation.AlternativePublications.AddRange(new List<string> { "ECLI:NL:GHAMS:2012:BW6586", "RN 2012/75" });
            request.Filters.Add("Source:wetten.nl");
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(new AppUserDTO { CompID = 729 });
            _mockSpecialFeatureSearchHelper.Setup(x => x.GetSpecialFeatureSearchData(It.IsAny<SearchRequest>(), It.IsAny<int>(), It.IsAny<bool>())).Returns(specialFeatureSearchDataInformation);
            _mockTextSearcher.Setup(x => x.Search(It.IsAny<SearchRequest>())).Returns(TextSearcherTest.ResultTestData());
            _mockLogger.Setup(x => x.LogUsage());
            _mockSolrDocumentParser.Setup(x => x.Parse(It.IsAny<ICollection<SolrDocument>>())).Returns(GetDocumentsWithSpecialFeatures());
            _mockSpecialFeatureSearchHelper.SetupSequence(x => x.ParseNavigation(It.IsAny<SolrResult>(), It.IsAny<int>())).Returns(GetNavigationGroupsWithOneItem()).Returns(GetNavigationParseResult());
            _mockSpecialFeatureSearchHelper.Setup(x => x.GetNavigation(It.IsAny<SpecialFeatureSearchData>(), It.IsAny<List<NavigationGroup>>())).Returns(GetNavigationGroups());

            //Act
            var actual = _target.Execute(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.Documents.HasItem());
            Assert.IsNotNull(actual.SpecialFeatureMetadata);
            Assert.IsTrue(actual.SpecialFeatureMetadata.AlternativePublications.HasItem());
            Assert.AreEqual(2, actual.SpecialFeatureMetadata.AlternativePublications.Count);
            Assert.IsTrue(actual.SpecialFeatureMetadata.ShowReferenceMessage);
            Assert.IsTrue(actual.NavigationGroups.HasItem());
            Assert.AreEqual(2, actual.NavigationGroups.Count);
            Assert.AreEqual(SearchIndex.Publisher, actual.NavigationGroups.First().Field);
            Assert.IsTrue(actual.NavigationGroups.First().NavigationItems.HasItem());
            Assert.AreEqual(1, actual.NavigationGroups.First().NavigationItems.Count);
            Assert.AreEqual(100, actual.NavigationGroups.First().NavigationItems.First().Count);
            _mockLogger.Verify(x => x.LogUsage(), Times.AtLeastOnce);
        }

        /// <summary>
        /// Scenario: Test "Execute" method when search option is null.
        /// Expectation: Result should be same as expected. 
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void ExecuteWhenSearchOptionIsNullTest()
        {
            //Arrange
            var request = new SearchRequest
            {
                UserId = 11109,
                SearchType = SearchType.ParliamentHistory,
                StartOffset = 0,
                SearchOption = null,
                SearchLogging = new SearchLogging { SearchAction = SearchAction.Search },
                SpecialFeatureSearch = new SpecialFeatureSearch
                {
                    DocumentId = "10001",
                    SpecialFeatureName = SpecialFeatureLinkType.LawHistory
                }
            };
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(new AppUserDTO { CompID = 729 });
            _mockSpecialFeatureSearchHelper.Setup(x => x.GetSpecialFeatureSearchData(It.IsAny<SearchRequest>(), It.IsAny<int>(), It.IsAny<bool>())).Returns(GetSpecialFeatureSearchDataInformation());
            _mockTextSearcher.Setup(x => x.Search(It.IsAny<SearchRequest>())).Returns(TextSearcherTest.ResultTestData());
            _mockLogger.Setup(x => x.LogUsage());
            _mockSolrDocumentParser.Setup(x => x.Parse(It.IsAny<ICollection<SolrDocument>>())).Returns(GetDocumentsWithSpecialFeatures());
            _mockSpecialFeatureSearchHelper.SetupSequence(x => x.ParseNavigation(It.IsAny<SolrResult>(), It.IsAny<int>())).Returns(GetNavigationGroupsWithOneItem()).Returns(GetNavigationParseResult());
            _mockSpecialFeatureSearchHelper.Setup(x => x.GetNavigation(It.IsAny<SpecialFeatureSearchData>(), It.IsAny<List<NavigationGroup>>())).Returns(GetNavigationGroups());

            //Act
            var actual = _target.Execute(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.Documents.HasItem());
            Assert.IsNotNull(actual.SpecialFeatureMetadata);
            Assert.IsTrue(actual.NavigationGroups.HasItem());
            Assert.AreEqual(2, actual.NavigationGroups.Count);
            Assert.AreEqual(SearchIndex.Publisher, actual.NavigationGroups.First().Field);
            Assert.IsTrue(actual.NavigationGroups.First().NavigationItems.HasItem());
            Assert.AreEqual(1, actual.NavigationGroups.First().NavigationItems.Count);
            Assert.AreEqual(100, actual.NavigationGroups.First().NavigationItems.First().Count);
            _mockLogger.Verify(x => x.LogUsage(), Times.AtLeastOnce);
        }

        /// <summary>
        /// Scenario: Test "Execute" method when user had remove special feature filter from breadcrumb.
        /// Expectation: Result should be same as expected. 
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void ExecuteWhenSpecialFeatureNameIsNotExistTest()
        {
            //Arrange
            var request = new SearchRequest
            {
                UserId = 11109,
                SearchType = SearchType.ParliamentHistory,
                StartOffset = 0,
                SearchOption = null,
                SearchLogging = new SearchLogging { SearchAction = SearchAction.Search },
                SpecialFeatureSearch = new SpecialFeatureSearch
                {
                    DocumentId = "10001"
                }
            };
            var specialFeatureSearchDataInformation = GetSpecialFeatureSearchDataInformation();
            specialFeatureSearchDataInformation.CurrentSpecialFeatureLink = null;
            specialFeatureSearchDataInformation.SpecialFeatureLinks.Last().FilterQuery = "SearchNumbers:ECLI\\:NL\\:CRVB\\:2016\\:3592";
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(new AppUserDTO { CompID = 729 });
            _mockSpecialFeatureSearchHelper.Setup(x => x.GetSpecialFeatureSearchData(It.IsAny<SearchRequest>(), It.IsAny<int>(), It.IsAny<bool>())).Returns(specialFeatureSearchDataInformation);
            _mockTextSearcher.Setup(x => x.Search(It.IsAny<SearchRequest>())).Returns(TextSearcherTest.ResultTestData());
            _mockLogger.Setup(x => x.LogUsage());
            _mockSolrDocumentParser.Setup(x => x.Parse(It.IsAny<ICollection<SolrDocument>>())).Returns(GetDocumentsWithSpecialFeatures());
            _mockSpecialFeatureSearchHelper.SetupSequence(x => x.ParseNavigation(It.IsAny<SolrResult>(), It.IsAny<int>())).Returns(GetNavigationGroupsWithOneItem()).Returns(GetNavigationParseResult());
            _mockSpecialFeatureSearchHelper.Setup(x => x.GetNavigation(It.IsAny<SpecialFeatureSearchData>(), It.IsAny<List<NavigationGroup>>())).Returns(GetNavigationGroupsWithSpecialFeatures());

            //Act
            var actual = _target.Execute(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.Documents.HasItem());
            Assert.IsNotNull(actual.SpecialFeatureMetadata);
            Assert.IsTrue(actual.NavigationGroups.HasItem());
            Assert.AreEqual(3, actual.NavigationGroups.Count);
            Assert.AreEqual(CustomNavigations.DocumentLink, actual.NavigationGroups.First().Field);
            Assert.IsTrue(actual.NavigationGroups.First().NavigationItems.HasItem());
            Assert.AreEqual(2, actual.NavigationGroups.First().NavigationItems.Count);
            Assert.AreEqual(SpecialFeatureLinkType.LawHistory, actual.NavigationGroups.First().NavigationItems.First().Value);
            Assert.AreEqual(SpecialFeatureLinkType.What, actual.NavigationGroups.First().NavigationItems.Last().Value);
            _mockLogger.Verify(x => x.LogUsage(), Times.AtLeastOnce);
        }

        /// <summary>
        /// Scenario: Test "Execute" method with PreventNavigation=true.
        /// Expectation: Result should be same as expected. 
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void ExecuteWithPreventNavigationTest()
        {
            //Arrange
            var request = new SearchRequest
            {
                UserId = 11109,
                SearchType = SearchType.ParliamentHistory,
                StartOffset = 0,
                SearchOption = new SearchOption { PreventNavigation = true },
                SearchLogging = new SearchLogging { SearchAction = SearchAction.Search },
                SpecialFeatureSearch = new SpecialFeatureSearch
                {
                    DocumentId = "10001"
                }
            };
            var specialFeatureSearchDataInformation = GetSpecialFeatureSearchDataInformation();
            specialFeatureSearchDataInformation.CurrentSpecialFeatureLink = null;
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(new AppUserDTO { CompID = 729 });
            _mockSpecialFeatureSearchHelper.Setup(x => x.GetSpecialFeatureSearchData(It.IsAny<SearchRequest>(), It.IsAny<int>(), It.IsAny<bool>())).Returns(GetSpecialFeatureSearchDataInformation());
            _mockTextSearcher.Setup(x => x.Search(It.IsAny<SearchRequest>())).Returns(TextSearcherTest.ResultTestData());
            _mockLogger.Setup(x => x.LogUsage());
            _mockSolrDocumentParser.Setup(x => x.Parse(It.IsAny<ICollection<SolrDocument>>())).Returns(GetDocumentsWithSpecialFeatures());
            _mockSpecialFeatureSearchHelper.SetupSequence(x => x.ParseNavigation(It.IsAny<SolrResult>(), It.IsAny<int>())).Returns((NavigationParseResult)null);

            //Act
            var actual = _target.Execute(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.Documents.HasItem());
            Assert.IsNotNull(actual.SpecialFeatureMetadata);
            Assert.IsFalse(actual.NavigationGroups.HasItem());
            _mockLogger.Verify(x => x.LogUsage(), Times.AtLeastOnce);
            _mockSpecialFeatureSearchHelper.Verify(x => x.GetNavigation(It.IsAny<SpecialFeatureSearchData>(), It.IsAny<List<NavigationGroup>>()), Times.Never);
        }
        
        #endregion

        #region TestData

        /// <summary>
        /// Gets documents with special feature which display on result page.
        /// </summary>
        /// <returns>Returns documents with special feature which display on result page.</returns>
        private static ICollection<Model.BusinessModel.SearchV2.Document> GetDocumentsWithSpecialFeatures()
        {
            var documents = new List<Model.BusinessModel.SearchV2.Document>
            {
                new Model.BusinessModel.SearchV2.Document {Id="14340721"},
                new Model.BusinessModel.SearchV2.Document {Id="13651982"},
                new Model.BusinessModel.SearchV2.Document {Id="13745137"}
            };
            documents.ElementAt(0).SpecialFeatureLinks.Add(new SpecialFeatureLink { Name = SpecialFeatureLinkType.LawHistory, Action = SpecialFeatureLinkAction.Search, DisplayLabel = "Geschiedenis" });
            documents.ElementAt(1).SpecialFeatureLinks.AddRange(new List<SpecialFeatureLink>
            {
                new SpecialFeatureLink { Name = SpecialFeatureLinkType.LawHistory, Action = SpecialFeatureLinkAction.Search, DisplayLabel = "Geschiedenis" },
                new SpecialFeatureLink { Name = SpecialFeatureLinkType.Ecli, Action = SpecialFeatureLinkAction.Search, DisplayLabel = "Ecli" }
            });
            documents.ElementAt(2).SpecialFeatureLinks.AddRange(new List<SpecialFeatureLink>
            {
                new SpecialFeatureLink { Name = SpecialFeatureLinkType.LawHistory, Action = SpecialFeatureLinkAction.Search, DisplayLabel = "Geschiedenis" },
                new SpecialFeatureLink { Name = SpecialFeatureLinkType.Mentions, Action = SpecialFeatureLinkAction.Search, DisplayLabel = "Vermeldingen" },
                new SpecialFeatureLink { Name = SpecialFeatureLinkType.Treaty, Action = SpecialFeatureLinkAction.DirectLink, DisplayLabel = "Vermeldingen" }

            });
            return documents;
        }

        /// <summary>
        /// Gets the special feature search data information.
        /// </summary>
        /// <returns>Returns special feature search data.</returns>
        private static SpecialFeatureSearchData GetSpecialFeatureSearchDataInformation()
        {
            var specialFeatureSearchData = new SpecialFeatureSearchData
            {
                DocumentId = "14340721",
                DocumentTitle = "Document Title",
                DocumentUrl = "documents/14340721?srcfrm=PHResults",
                IsLaw = false,
                ShowLawLink = true,
                DocumentIdOfLaw = "20001",
                SpecialFeatureNameOfLaw = SpecialFeatureLinkType.LawHistory,
                ShowParliamentSummaryLink = true,
                ParliamentSummaryLinkLabel = "Overzicht",
                ParliamentSummarySpecialFeatureName = SpecialFeatureLinkType.What,
                ShowParliamentDossierNumberNavigation = true
            };
            var specialFeatureLawHistory = SpecialFeatureLinkGenerator.Get(SpecialFeatureLinkType.LawHistory, DocumentLinkDisplayType.Result, CultureCode.DutchNetherlands);
            specialFeatureLawHistory.FilterQuery = "fq={!simple qf=SearchNumbers v=\"TRB/2018/000223\"}";
            specialFeatureSearchData.CurrentSpecialFeatureLink = specialFeatureLawHistory;
            specialFeatureSearchData.SpecialFeatureLinks.Add(specialFeatureLawHistory);
            specialFeatureSearchData.SpecialFeatureLinks.Add(SpecialFeatureLinkGenerator.Get(SpecialFeatureLinkType.What, DocumentLinkDisplayType.Result, CultureCode.DutchNetherlands));
            specialFeatureSearchData.SpecialFeatureLinks.Add(SpecialFeatureLinkGenerator.Get(SpecialFeatureLinkType.Ecli, DocumentLinkDisplayType.Result, CultureCode.DutchNetherlands));
            specialFeatureSearchData.Query = new SolrQuery("{!simple qf=SearchNumbers v=\"TRB/2018/000223\"}");
            return specialFeatureSearchData;
        }

        /// <summary>
        /// Gets the special feature search data information.
        /// </summary>
        /// <returns>Returns special feature search data.</returns>
        private static SpecialFeatureSearchData GetSpecialFeatureSearchDataInformationForEcli()
        {
            var specialFeatureSearchData = new SpecialFeatureSearchData
            {
                DocumentId = "14340721",
                DocumentTitle = "Document Title",
                DocumentUrl = "documents/14340721?srcfrm=PHResults",
                SpecialFeatureNameOfLaw = SpecialFeatureLinkType.Ecli,
            };
            var specialFeatureLawHistory = SpecialFeatureLinkGenerator.Get(SpecialFeatureLinkType.Ecli, DocumentLinkDisplayType.Result, CultureCode.DutchNetherlands);
            specialFeatureLawHistory.FilterQuery = "fq=SearchNumbers:ECLI\\:NL\\:GHAMS\\:2012\\:BW6586";
            specialFeatureSearchData.CurrentSpecialFeatureLink = specialFeatureLawHistory;
            specialFeatureSearchData.SpecialFeatureLinks.Add(specialFeatureLawHistory);
            specialFeatureSearchData.SpecialFeatureLinks.Add(SpecialFeatureLinkGenerator.Get(SpecialFeatureLinkType.What, DocumentLinkDisplayType.Result, CultureCode.DutchNetherlands));
            specialFeatureSearchData.SpecialFeatureLinks.Add(SpecialFeatureLinkGenerator.Get(SpecialFeatureLinkType.LawHistory, DocumentLinkDisplayType.Result, CultureCode.DutchNetherlands));
            specialFeatureSearchData.Query = new SolrQuery("SearchNumbers:ECLI\\:NL\\:GHAMS\\:2012\\:BW6586");
            return specialFeatureSearchData;
        }

        /// <summary>
        /// Gets the navigation groups.
        /// </summary>
        /// <returns>Returns navigation groups</returns>
        private static ICollection<NavigationGroup> GetNavigationGroups()
        {
            var groups = new List<NavigationGroup>
            {

                new NavigationGroup
                {
                    Field = SearchIndex.Publisher,
                    SortingPriority = GroupSortingPriority.GetSortingPriority(SearchIndex.Publisher),
                    NavigationItems = new List<NavigationItem>()
                },
                new NavigationGroup
                {
                    Field = SearchIndex.SourceHf,
                    SortingPriority = GroupSortingPriority.GetSortingPriority(SearchIndex.SourceHf),
                    NavigationItems = new List<NavigationItem>()
                }
            };
            groups.ElementAt(0).NavigationItems.Add(new NavigationItem { Count = 100, DisplayText = "Diversen", Value = "Diversen", SortingPriority = 10 });
            groups.ElementAt(1).NavigationItems.Add(new NavigationItem { Count = 10, DisplayText = "Websites", Value = "0|800_Websites", SortingPriority = 10 });
            return groups;
        }

        /// <summary>
        /// Gets the navigation parse result.
        /// </summary>
        /// <returns>
        /// Returns Navigation parse result
        /// </returns>
        private static NavigationParseResult GetNavigationParseResult()
        {
            var parseResult = new NavigationParseResult();
            parseResult.NavigationGroups.AddRange(GetNavigationGroups());
            return parseResult;
        }

        /// <summary>
        /// Gets the navigation groups.
        /// </summary>
        /// <returns>Returns navigation groups</returns>
        private static ICollection<NavigationGroup> GetNavigationGroupsWithSpecialFeatures()
        {
            var groups = new List<NavigationGroup>
            {
                new NavigationGroup
                {
                    Field = CustomNavigations.DocumentLink,
                    DisplayText = "Verwijzingen",
                    SortingPriority = GroupSortingPriority.GetSortingPriority(CustomNavigations.DocumentLink),
                    NavigationItems = new List<NavigationItem>()
                },
                new NavigationGroup
                {
                    Field = SearchIndex.Publisher,
                    SortingPriority = GroupSortingPriority.GetSortingPriority(SearchIndex.Publisher),
                    NavigationItems = new List<NavigationItem>()
                },
                new NavigationGroup
                {
                    Field = SearchIndex.SourceHf,
                    SortingPriority = GroupSortingPriority.GetSortingPriority(SearchIndex.SourceHf),
                    NavigationItems = new List<NavigationItem>()
                }
            };
            groups.ElementAt(0).NavigationItems.AddRange(new List<NavigationItem>
            {
                new NavigationItem {DisplayText = "Geschiedenis", Value = SpecialFeatureLinkType.LawHistory, SortingPriority = 1},
                new NavigationItem { DisplayText = "Overzicht", Value = SpecialFeatureLinkType.What, SortingPriority = 2 }
            });
            groups.ElementAt(1).NavigationItems.Add(new NavigationItem { Count = 12, DisplayText = "Diversen", Value = "Diversen", SortingPriority = 10 });
            groups.ElementAt(2).NavigationItems.Add(new NavigationItem { Count = 10, DisplayText = "Websites", Value = "0|800_Websites", SortingPriority = 10 });
            return groups;
        }

        /// <summary>
        /// Gets the navigation groups with one item.
        /// </summary>
        /// <returns>Returns navigation parse result</returns>
        private static NavigationParseResult GetNavigationGroupsWithOneItem()
        {
            var groups = new List<NavigationGroup>
            {
                new NavigationGroup
                {
                    Field = SearchIndex.SourceHf,
                    SortingPriority = 2,
                    NavigationItems = new List<NavigationItem>()
                }
            };
            groups.ElementAt(0).NavigationItems.Add(new NavigationItem { Count = 100, DisplayText = "Websites", Value = "0|800_Websites", SortingPriority = 10 });
            var parseResult = new NavigationParseResult();
            parseResult.NavigationGroups.AddRange(groups);
            return parseResult;
        }
        
        #endregion
    }
}
