using LI.BusinessLayer.AccessCode;
using LI.BusinessLayer.Document;
using LI.BusinessLayer.Search;
using LI.BusinessLayer.Search.Source;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Solr.Field;
using LI.Data.Entity;
using LI.Data.Repository.Company;
using LI.Data.Repository.Document;
using LI.Model.BusinessModel.Search.SourceSearch;
using LI.SolrClient.Configuration;
using LI.SolrClient.Results;
using LI.SolrClient.Search;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using FallbackCacheItem = LI.BusinessLayer.Document.FallbackCacheItem;

namespace LI.BusinessLayer.Test.Search.Source
{
    /// <summary>
    /// Source URL provider test class
    /// </summary>
    [TestClass]
    public class SourceUrlProviderTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private ISourceUrlProvider _target;

        /// <summary>
        /// The fallback status provider
        /// </summary>
        private IFallbackStatusProvider _fallbackStatusProvider;

        /// <summary>
        /// The mock document fallback repository
        /// </summary>
        private Mock<IDocumentFallbackRepository> _mockDocumentFallbackRepository;

        /// <summary>
        /// The searcher
        /// </summary>
        private ISolrIndexSearcher _solrIndexSearcher;

        /// <summary>
        /// The mock company repository
        /// </summary>
        private Mock<ICompanyRepository> _mockCompanyRepository;

        /// <summary>
        /// The mock access code filter provider
        /// </summary>
        private Mock<IAccessCodeFilterProvider> _mockAccessCodeFilterProvider;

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
            _mockAccessCodeFilterProvider = new Mock<IAccessCodeFilterProvider>();
            _mockDocumentFallbackRepository = new Mock<IDocumentFallbackRepository>();
            _solrIndexSearcher = new SolrIndexSearcher(SubSiteCode.LegalIntelligence, MockSolrSearcher.Object)
            {
                UiCultureCode = CultureCode.DutchNetherlands
            };
            _mockCompanyRepository = new Mock<ICompanyRepository>();
            _fallbackStatusProvider = new FallbackStatusProvider(SubSiteCode.LegalIntelligence, new FallbackCache(MockCustomCacheClient.Object)
            {
                UiCultureCode = CultureCode.DutchNetherlands
            }, _mockDocumentFallbackRepository.Object)
            {
                UiCultureCode = CultureCode.DutchNetherlands
            };
            _target = new SourceUrlProvider(SubSiteCode.LegalIntelligence, _solrIndexSearcher, _fallbackStatusProvider, _mockAccessCodeFilterProvider.Object, _mockCompanyRepository.Object)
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
        /// Scenario: Test method for "GetSourceUrl" when fallback off.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void GetSourceUrlWhenFallbackOffTest()
        {
            var actual = GetSourceUrlCommonTest(null, "Asser (ad) Algemeen deel*", ResultTestDataForKluwerSource(), null);

            //Assert
            Assert.AreEqual("https://localhost/LIWeb/documents?srcfrm=naslag&publisher=Kluwer&source=Asser+(ad)+Algemeen+deel*&url=https%3a%2f%2fhybrid.kluwer.nl%2fdisplay%3fcip%3dhybrid%26v%3dn%26p%3dCSH-TOC-349&wf=true", actual.Url);
            Assert.AreEqual("Asser (ad) Algemeen deel*", actual.DisplayCode);
            Assert.AreEqual(false, actual.AllowSearch);
        }

        /// <summary>
        /// Scenario: Test method for "GetSourceUrl" when fallback off.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void GetSourceUrlWhenFallbackOnTest()
        {
            var actual = GetSourceUrlCommonTest(null, "Asser (ad) Algemeen deel*", ResultTestDataForKluwerSource(), GetSourceLevelFallbackData());

            //Assert
            Assert.AreEqual("https://localhost/LIWeb/documents?treesource=Asser+(ad)+Algemeen+deel*", actual.Url);
            Assert.AreEqual("Asser (ad) Algemeen deel*", actual.DisplayCode);
            Assert.AreEqual(false, actual.AllowSearch);
        }

        /// <summary>
        /// Scenario: Test method for "GetSourceUrl" with bookmarked url.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void GetSourceUrlForBookmarkedUrlTest()
        {
            var actual = GetSourceUrlCommonTest(430, null, ResultTestDataForUrlWithBookmark(), GetSourceLevelFallbackData());

            //Assert
            Assert.AreEqual("https://localhost/LIWeb/documents?srcfrm=naslag&publisher=SDU&source=Handboek+Aanbestedingsrecht&url=http%3a%2f%2fwww.legalintelligence.com%2fProtectedContent%2fSDU%2fOverige%2fHAAN%2fHAAN%25202009.pdf%23pagemode%3dbookmarks%26view%3dFit#pagemode=bookmarks&view=Fit&wf=true", actual.Url);
            Assert.AreEqual("Handboek Aanbestedingsrecht", actual.DisplayCode);
            Assert.AreEqual(false, actual.AllowSearch);
        }

        /// <summary>
        /// Scenario: Test method for "GetSourceUrl" with search url.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void GetSourceUrlForSearchUrlTest()
        {
            //Arrange
            var request = new SourceUrlRequest
            {
                TitleId = 430,
                CompanyId = 2,
                UserId = 114754
            };
            MockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(ResultTestDataForSearch());
            _mockCompanyRepository.Setup(x => x.GetKluwerStatus(It.IsAny<int>())).Returns(true);
            MockCustomCacheClient.Setup(x => x.GetItem<ICollection<FallbackCacheItem>>(CustomCacheKeys.FallbackCache)).Returns((List<FallbackCacheItem>)null);
            MockCustomCacheClient.Setup(x => x.Put(CustomCacheKeys.FallbackCache, It.IsAny<ICollection<FallbackCacheItem>>(), It.IsAny<DateTime>())).Returns(true);
            _mockDocumentFallbackRepository.Setup(x => x.GetAll()).Returns(GetSourceLevelFallbackData());
            _mockAccessCodeFilterProvider.Setup(x => x.GetAllSubSiteFilterByUser(It.IsAny<int>(), It.IsAny<int>())).Returns("AccessCode:(\"_FREE_\")");
            const string expected = "GST";

            //Act
            var actual = _target.GetSourceUrl(request);

            //Assert
            Assert.AreEqual(null, actual.Url);
            Assert.AreEqual(expected, actual.DisplayCode);
            Assert.AreEqual(true, actual.AllowSearch);
        }

        /// <summary>
        /// Scenario: Test method for "GetSourceUrl" with single document source.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void GetSourceUrlForSingleDocumentSourceTest()
        {
            var actual = GetSourceUrlCommonTest(430, null, ResultTestDataForSingleDocumentSource(), GetSourceLevelFallbackData());

            //Assert
            Assert.AreEqual("https://localhost/LIWeb/documents/12147772", actual.Url);
            Assert.AreEqual("ARBAC", actual.DisplayCode);
            Assert.AreEqual(false, actual.AllowSearch);
        }

        /// <summary>
        /// Scenario: Test method for "GetSourceUrl" with expandable source.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void GetSourceUrlForExpandableSourceTest()
        {
            var actual = GetSourceUrlCommonTest(null, "1|500_Naslagwerken|250_Asser Serie", ResultTestDataForExpandableSource(), GetSourceLevelFallbackData());
            
            //Assert
            Assert.AreEqual("https://localhost/LIWeb/documents?treesource=Asser+(ad)+Algemeen+deel*", actual.Url);
            Assert.AreEqual("Asser (ad) Algemeen deel*", actual.DisplayCode);
            Assert.AreEqual(false, actual.AllowSearch);
        }

        /// <summary>
        /// Gets the source URL common test.
        /// </summary>
        /// <param name="titleId">The title identifier.</param>
        /// <param name="displayCode">The display code.</param>
        /// <param name="solrResult">The solr result.</param>
        /// <param name="documentFallbacks">The document fallbacks.</param>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        public SourceUrlResponse GetSourceUrlCommonTest(int? titleId, string displayCode, SolrResult solrResult, ICollection<DocumentFallback> documentFallbacks)
        {
            //Arrange
            var request = new SourceUrlRequest
            {
                DisplayCode = displayCode,
                TitleId = titleId,
                CompanyId = 2,
                UserId = 114754
            };
            MockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(solrResult);
            _mockCompanyRepository.Setup(x => x.GetKluwerStatus(It.IsAny<int>())).Returns(true);
            MockCustomCacheClient.Setup(x => x.GetItem<ICollection<FallbackCacheItem>>(CustomCacheKeys.FallbackCache)).Returns((List<FallbackCacheItem>)null);
            MockCustomCacheClient.Setup(x => x.Put(CustomCacheKeys.FallbackCache, It.IsAny<ICollection<FallbackCacheItem>>(), It.IsAny<DateTime>())).Returns(true);
            _mockDocumentFallbackRepository.Setup(x => x.GetAll()).Returns(documentFallbacks);
            _mockAccessCodeFilterProvider.Setup(x => x.GetAllSubSiteFilterByUser(It.IsAny<int>(), It.IsAny<int>())).Returns("AccessCode:(\"_FREE_\")");

            //Act
            return _target.GetSourceUrl(request);
        }

        /// <summary>
        /// Scenario: Test method for "GetSourceUrl" with expandable source.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void GetSourceUrlForSourceTypeTest()
        {
            //Arrange
            var request = new SourceUrlRequest
            {
                DisplayCode = "Juridisch Economisch Lexicon Eng-NL",
                CompanyId = 2,
                UserId = 114754
            };
            MockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(ResultTestDataForTool());
            _mockAccessCodeFilterProvider.Setup(x => x.GetAllSubSiteFilterByUser(It.IsAny<int>(), It.IsAny<int>())).Returns("AccessCode:(\"_FREE_\")");
            const string expected = "https://localhost/LIWeb/documents?srcfrm=naslag&publisher=Kluwer&source=Juridisch+Economisch+Lexicon+Eng-NL&url=https%3a%2f%2fjuridischlexicon-eng-nl.kluwer.nl%2flogin.asp%3fusername%3dkluwer%26password%3d19_jel_82&wf=true";

            //Act
            var actual = _target.GetSourceUrl(request);

            //Assert
            Assert.AreEqual(expected, actual.Url);
            Assert.AreEqual("Juridisch Economisch Lexicon Eng-NL", actual.DisplayCode);
            Assert.AreEqual(false, actual.AllowSearch);
        }

        /// <summary>
        /// Scenario: Test method for "GetSourceUrl" with expandable source.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void GetSourceUrlWithSourceExternFeatureTest()
        {
            //Arrange
            var request = new SourceUrlRequest
            {
                DisplayCode = "Koop en verkoop van onroerende zaken",
                CompanyId = 2,
                UserId = 114907
            };
            MockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(ResultTestDataForSourceExternFeature);
            _mockAccessCodeFilterProvider.Setup(x => x.GetAllSubSiteFilterByUser(It.IsAny<int>(), It.IsAny<int>())).Returns("AccessCode:(\"_FREE_\")");
            const string expected = "https://localhost/LIWeb/documents?srcfrm=naslag&publisher=Kluwer&source=Koop+en+verkoop+van+onroerende+zaken&url=https%3a%2f%2fwww.navigator.nl%2f%23%2fpublication%2fWKNL_CSL_1280&wf=true";

            //Act
            var actual = _target.GetSourceUrl(request);

            //Assert
            Assert.AreEqual(expected, actual.Url);
        }

        /// <summary>
        /// Scenario: Test method for "GetSourceUrl" with browse mode parameter.
        /// Expectation: Result should be match with expected result browse mode parameter should be presented. 
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void GetSourceUrlForBrowserModeTest()
        {
            //Arrange
            var request = new SourceUrlRequest
            {
                DisplayCode = "Juridisch Economisch Lexicon Eng-NL",
                CompanyId = 2,
                UserId = 114754,
                IsBrowseMode = true
            };
            _mockCompanyRepository.Setup(x => x.GetKluwerStatus(It.IsAny<int>())).Returns(true);
            MockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(ResultTestDataForBook);
            _mockAccessCodeFilterProvider.Setup(x => x.GetAllSubSiteFilterByUser(It.IsAny<int>(), It.IsAny<int>())).Returns("AccessCode:(\"_FREE_\")");
            const string expected = "https://localhost/LIWeb/documents?treesource=Juridisch+Economisch+Lexicon+Eng-NL&bm=True";

            //Act
            var actual = _target.GetSourceUrl(request);

            //Assert
            Assert.AreEqual(expected, actual.Url);
            Assert.AreEqual("Juridisch Economisch Lexicon Eng-NL", actual.DisplayCode);
            Assert.AreEqual(false, actual.AllowSearch);
        }

        /// <summary>
        /// Scenario: Test method for "GetSourceUrl" for digibieb source.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Digibieb")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void GetSourceUrlForDigibiebTest()
        {
            //Arrange
            var request = new SourceUrlRequest
            {
                DisplayCode = "Sociaal Memo juli 2018",
                CompanyId = 2,
                UserId = 114754,
                PageNumber = 2
            };
            _mockCompanyRepository.Setup(x => x.GetKluwerStatus(It.IsAny<int>())).Returns(true);
            MockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(ResultTestDataForDigibiebSource);
            _mockAccessCodeFilterProvider.Setup(x => x.GetAllSubSiteFilterByUser(It.IsAny<int>(), It.IsAny<int>())).Returns("AccessCode:(\"_FREE_\")");
            const string expected = "https://localhost/LIWeb/documents?treesource=Sociaal+Memo+juli+2018&isdigibieb=1&pn=2";

            //Act
            var actual = _target.GetSourceUrl(request);

            //Assert
            Assert.AreEqual(expected, actual.Url);
            Assert.AreEqual("Sociaal Memo juli 2018", actual.DisplayCode);
            Assert.AreEqual(false, actual.AllowSearch);
        }

        /// <summary>
        /// Scenario: Test method for "GetSourceUrl" for source id.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Digibieb")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void GetSourceUrlForSourceIdTest()
        {
            //Arrange
            var request = new SourceUrlRequest
            {
                SourceId = "source-123",
                CompanyId = 2,
                UserId = 114754,
                PageNumber = 2
            };
            _mockCompanyRepository.Setup(x => x.GetKluwerStatus(It.IsAny<int>())).Returns(true);
            MockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(ResultTestDataForSourceId);
            _mockAccessCodeFilterProvider.Setup(x => x.GetAllSubSiteFilterByUser(It.IsAny<int>(), It.IsAny<int>())).Returns("AccessCode:(\"_FREE_\")");
            
            //Act
            var actual = _target.GetSourceUrl(request);

            //Assert
            Assert.AreEqual(null, actual.Url);
            Assert.AreEqual("TvS&R", actual.DisplayCode);
            Assert.AreEqual(true, actual.AllowSearch);
        }

        /// <summary>
        /// Scenario: Test method for "GetSourceUrl" for document bookmark.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Digibieb")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void GetSourceUrlForDocumentBookmarkTest()
        {
            //Arrange
            const string expected = "https://localhost/LIWeb/documents?treesource=25+jaar+Awb+In+eenheid+en+verscheidenheid+-+druk%3a+1+-+2019&isdigibieb=1&pn=572";
            var request = new SourceUrlRequest
            {
                DisplayCode = "25 jaar Awb In eenheid en verscheidenheid - druk: 1 - 2019",
                CompanyId = 749,
                UserId = 114978,
                PageNumber = 572,
                TitleId = 11165
            };
            _mockAccessCodeFilterProvider.Setup(x => x.GetAllSubSiteFilterByUser(It.IsAny<int>(), It.IsAny<int>())).Returns("AccessCode:(\"_FREE_\")");
            MockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(ResultTestDataForLibraryDocument);
            

            //Act
            var actual = _target.GetSourceUrl(request);

            //Assert
            Assert.AreEqual(expected, actual.Url);
            Assert.AreEqual("25 jaar Awb In eenheid en verscheidenheid - druk: 1 - 2019", actual.DisplayCode);
        }

        /// <summary>
        /// Scenario: Test method for "GetSourceUrl" for document annotation dossier note.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void GetSourceUrlForDocumentAnnotationDossierNoteTest()
        {
            //Arrange
            const string expected = "https://localhost/LIWeb/documents?treesource=25+jaar+Awb+In+eenheid+en+verscheidenheid+-+druk%3a+1+-+2019&isdigibieb=1&pn=572&aid=06cfc278-ec3b-576e-618d-715149161269";
            var request = new SourceUrlRequest
            {
                DisplayCode = "25 jaar Awb In eenheid en verscheidenheid - druk: 1 - 2019",
                CompanyId = 749,
                UserId = 114978,
                PageNumber = 572,
                TitleId = 11165,
                AnnotationId = "06cfc278-ec3b-576e-618d-715149161269"
            };
            _mockAccessCodeFilterProvider.Setup(x => x.GetAllSubSiteFilterByUser(It.IsAny<int>(), It.IsAny<int>())).Returns("AccessCode:(\"_FREE_\")");
            MockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(ResultTestDataForLibraryDocument);

            //Act
            var actual = _target.GetSourceUrl(request);

            //Assert
            Assert.AreEqual(expected, actual.Url);
            Assert.AreEqual("25 jaar Awb In eenheid en verscheidenheid - druk: 1 - 2019", actual.DisplayCode);
        }

        #endregion

        #region Test Data

        /// <summary>
        /// The test data for kluwer source.
        /// </summary>
        /// <returns>
        /// Returns Solr result
        /// </returns>
        private static SolrResult ResultTestDataForKluwerSource()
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
                                            new DocumentField(SearchIndex.Source, new[] {"Asser (ad) Algemeen deel*"}),
                                            new DocumentField(SearchIndex.Publisher, "Kluwer"),
                                            new DocumentField(SearchIndex.Url, "https://hybrid.kluwer.nl/display?cip=hybrid&v=n&p=CSH-TOC-349")
                                        }
                                }
                        }
            };
        }

        /// <summary>
        /// The test data for URL with bookmark.
        /// </summary>
        /// <returns>
        /// Returns Solr result
        /// </returns>
        private static SolrResult ResultTestDataForUrlWithBookmark()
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
                            new DocumentField(SearchIndex.Source, new[] {"Handboek Aanbestedingsrecht"}),
                            new DocumentField(SearchIndex.Publisher, "SDU"),
                            new DocumentField(SearchIndex.Url, "http://www.legalintelligence.com/ProtectedContent/SDU/Overige/HAAN/HAAN%202009.pdf#pagemode=bookmarks&view=Fit")
                        }
                    }
                }
            };
        }

        /// <summary>
        /// The test data for search.
        /// </summary>
        /// <returns>
        /// Returns Solr result
        /// </returns>
        private static SolrResult ResultTestDataForSearch()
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
                            new DocumentField(SearchIndex.Source, new[] {"GST"}),
                            new DocumentField(SearchIndex.Publisher, "Kluwer"),
                            new DocumentField(SearchIndex.Url, "/search?fq=Source_HF%3A1%7C200_Tijdschriften%7C250_GST")
                        }
                    }
                }
            };
        }

        /// <summary>
        /// The test data for single document source.
        /// </summary>
        /// <returns>
        /// Returns Solr result
        /// </returns>
        private static SolrResult ResultTestDataForSingleDocumentSource()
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
                            new DocumentField(SearchIndex.Source, new[] {"ARBAC"}),
                            new DocumentField(SearchIndex.Publisher, "BJu"),
                            new DocumentField(SearchIndex.Url, "/documents/12147772")
                        }
                    }
                }
            };
        }

        /// <summary>
        /// The test data for expandable source.
        /// </summary>
        /// <returns>
        /// Returns Solr result
        /// </returns>
        private static SolrResult ResultTestDataForExpandableSource()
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
                            new DocumentField(SearchIndex.Source, new[] {"Asser (ad) Algemeen deel*"}),
                            new DocumentField(SearchIndex.Publisher, "Kluwer"),
                            new DocumentField(SearchIndex.Url, "/sources?fq=Source_HF%3A2%7C500_Naslagwerken%7C250_Groene%20Serie%20Privaatrecht%7C*"),
                        }
                    }
                }
            };
        }

        /// <summary>
        /// Gets the source level fallback data.
        /// </summary>
        /// <returns>
        /// Returns fallback data
        /// </returns>
        private static ICollection<DocumentFallback> GetSourceLevelFallbackData()
        {
            return new List<DocumentFallback>
            {
                new DocumentFallback
                {
                    Source = "Asser (ad) Algemeen deel*",
                    Publisher = "Kluwer"
                }
            };
        }

        /// <summary>
        /// The test data for kluwer source.
        /// </summary>
        /// <returns>
        /// Returns Solr result
        /// </returns>
        private static SolrResult ResultTestDataForTool()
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
                            new DocumentField(SearchIndex.Source, new[] {"Juridisch Economisch Lexicon Eng-NL"}),
                            new DocumentField(SearchIndex.Publisher, "Kluwer"),
                            new DocumentField(SearchIndex.Url, "https://juridischlexicon-eng-nl.kluwer.nl/login.asp?username=kluwer&password=19_jel_82"),
                            new DocumentField(SearchIndex.SourceType, SourceType.Tool)
                        }
                    }
                }
            };
        }

        /// <summary>
        /// Results the test data for source extern feature.
        /// </summary>
        /// <returns>
        /// Returns Solr result
        /// </returns>
        private static SolrResult ResultTestDataForSourceExternFeature()
        {
            var result = new SolrResult {NumberFound = 1, Documents = new List<SolrDocument>()};
            SourceInformationProviderTest.AddKluwerSourceExternDocument(result);
            return result;
        }

        /// <summary>
        /// Gets the result test data for book.
        /// </summary>
        /// <value>
        /// The result test data for book.
        /// </value>
        private static SolrResult ResultTestDataForBook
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
                                new DocumentField(SearchIndex.Source, new[] {"Juridisch Economisch Lexicon Eng-NL"}),
                                new DocumentField(SearchIndex.Publisher, "Kluwer"),
                                new DocumentField(SearchIndex.Url, "https://juridischlexicon-eng-nl.kluwer.nl/login.asp?username=kluwer&password=19_jel_82"),
                                new DocumentField(SearchIndex.SourceType, SourceType.BookKiosk)
                            }
                        }
                    }
                };
            }
        }

        /// <summary>
        /// Gets the result test data for digibieb source.
        /// </summary>
        /// <value>
        /// The result test data for digibieb source.
        /// </value>
        private static SolrResult ResultTestDataForDigibiebSource => new SolrResult
        {
            NumberFound = 1,
            Documents = new List<SolrDocument>
            {
                new SolrDocument
                {
                    Fields = new List<DocumentField>
                    {
                        new DocumentField(SearchIndex.Source, new[] {"Sociaal Memo juli 2018"}),
                        new DocumentField(SearchIndex.Publisher, "Kluwer"),
                        new DocumentField(SearchIndex.Url, "http://test.legalintelligence.com/documents/digibieb/Kluwer/9789013149432"),
                        new DocumentField(SearchIndex.SourceType, "BOOK")
                    }
                }
            }
        };

        /// <summary>
        /// Gets the result test data for source identifier.
        /// </summary>
        /// <value>
        /// The result test data for source identifier.
        /// </value>
        private static SolrResult ResultTestDataForSourceId => new SolrResult
        {
            NumberFound = 1,
            Documents = new List<SolrDocument>
            {
                new SolrDocument
                {
                    Fields = new List<DocumentField>
                    {
                        new DocumentField(SearchIndex.Source, new[] {"TvS&R"}),
                        new DocumentField(SearchIndex.Publisher, "Paris"),
                        new DocumentField(SearchIndex.Id, "source-123"),
                        new DocumentField(SearchIndex.SourceType, "JOURNAL"),
                        new DocumentField(SearchIndex.Url, "/search?fq=Source_HF%3A1%7C200_Tijdschriften%7C250_TvS%26R")
                    }
                }
            }
        };

        /// <summary>
        /// Gets the result test data for library document.
        /// </summary>
        /// <value>
        /// The result test data for library document.
        /// </value>
        private static SolrResult ResultTestDataForLibraryDocument => new SolrResult
        {
            NumberFound = 1,
            Documents = new List<SolrDocument>
            {
                new SolrDocument
                {
                    Fields = new List<DocumentField>
                    {
                        new DocumentField(SearchIndex.Source, new[] {"25 jaar Awb In eenheid en verscheidenheid - druk: 1 - 2019"}),
                        new DocumentField(SearchIndex.Publisher, "Wolters Kluwer"),
                        new DocumentField(SearchIndex.Url, "http://test.legalintelligence.com/documents/digibieb/Kluwer/9789013149432"),
                        new DocumentField(SearchIndex.SourceType, SourceType.Digibieb)
                    }
                }
            }
        };

        #endregion
    }
}
