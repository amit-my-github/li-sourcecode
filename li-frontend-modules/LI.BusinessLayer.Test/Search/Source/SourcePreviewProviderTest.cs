using LI.BusinessLayer.AccessCode;
using LI.BusinessLayer.Document;
using LI.BusinessLayer.Dossier;
using LI.BusinessLayer.Search;
using LI.BusinessLayer.Search.Source;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Solr.Data;
using LI.Core.Solr.Field;
using LI.Data.Repository.Company;
using LI.Data.Repository.Dossier;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.Documents;
using LI.SolrClient.Configuration;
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
using SourcePreviewRequest = LI.Model.BusinessModel.Search.SourceSearch.SourcePreviewRequest;
using SourcePreviewResponse = LI.Model.BusinessModel.Search.SourceSearch.SourcePreviewResponse;

namespace LI.BusinessLayer.Test.Search.Source
{
    /// <summary>
    /// Source preview provider test class
    /// </summary>
    [TestClass]
    public class SourcePreviewProviderTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private ISourcePreviewProvider _target;

        /// <summary>
        /// The searcher
        /// </summary>
        private ISolrIndexSearcher _solrIndexSearcher;

        /// <summary>
        /// The preview parser
        /// </summary>
        private IPreviewParser _previewParser;

        /// <summary>
        /// The mock dossier repository
        /// </summary>
        private Mock<IDossierRepository> _mockDossierRepository;

        /// <summary>
        /// The mock company repository
        /// </summary>
        private Mock<ICompanyRepository> _mockCompanyRepository;

        /// <summary>
        /// The mock dossier document tag repository
        /// </summary>
        private Mock<IDossierDocTagRepository> _mockDossierDocTagRepository;

        /// <summary>
        /// The mock dossier document repository
        /// </summary>
        private Mock<IDossierDocRepository> _mockDossierDocRepository;

        /// <summary>
        /// The mock fallback status provider
        /// </summary>
        private Mock<IFallbackStatusProvider> _mockFallbackStatusProvider;

        /// <summary>
        /// The mock access code filter provider
        /// </summary>
        private Mock<IAccessCodeFilterProvider> _mockAccessCodeFilterProvider;

        /// <summary>
        /// The mock application user repository
        /// </summary>
        private Mock<IAppUserRepository> _mockAppUserRepository;

        /// <summary>
        /// The mock highlighting data provider
        /// </summary>
        private Mock<IHighlightingDataProvider> _mockHighlightingDataProvider;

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
            _mockDossierRepository = new Mock<IDossierRepository>();
            _mockCompanyRepository = new Mock<ICompanyRepository>();
            _mockDossierDocTagRepository = new Mock<IDossierDocTagRepository>();
            _mockDossierDocRepository = new Mock<IDossierDocRepository>();
            _mockFallbackStatusProvider = new Mock<IFallbackStatusProvider>();
            _previewParser = new PreviewParser(subSiteCode, _mockCompanyRepository.Object, new DossierUsageProvider(subSiteCode, _mockDossierRepository.Object, _mockDossierDocTagRepository.Object, _mockDossierDocRepository.Object)
            {
                UiCultureCode = CultureCode.DutchNetherlands
            }, _mockFallbackStatusProvider.Object)
            {
                UiCultureCode = CultureCode.DutchNetherlands
            };
            _solrIndexSearcher = new SolrIndexSearcher(subSiteCode, MockSolrSearcher.Object)
            {
                UiCultureCode = CultureCode.DutchNetherlands
            };
            _mockAccessCodeFilterProvider = new Mock<IAccessCodeFilterProvider>();
            _mockAppUserRepository = new Mock<IAppUserRepository>();
            _mockHighlightingDataProvider = new Mock<IHighlightingDataProvider>();
            _target = new SourcePreviewProvider(subSiteCode, _solrIndexSearcher, _previewParser, _mockFallbackStatusProvider.Object, _mockAccessCodeFilterProvider.Object, _mockAppUserRepository.Object, _mockHighlightingDataProvider.Object)
            {
                UiCultureCode = CultureCode.DutchNetherlands
            };
            _mockFallbackStatusProvider.SetupGet(x => x.Sources).Returns(new List<string>());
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
        /// Scenario: Test method of "GetPreviewDetails" with empty source.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void GetPreviewDetailsWithEmptySourceTest()
        {
            //Arrange
            var request = new SourcePreviewRequest
            {
                DisplayCode = string.Empty,
                UserId = 2,
                SourceIndex = 1
            };
            MockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns<SolrResult>(null);

            //Act
            var actual = _target.GetPreviewDetails(request);

            //Assert
            Assert.AreEqual(null, actual);
        }

        /// <summary>
        /// Scenario: Test method of "GetPreviewDetails" for unknown source.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void GetPreviewDetailsForUnknownSourceTest()
        {
            //Arrange
            var request = new SourcePreviewRequest
            {
                DisplayCode = "xyz",
                UserId = 2,
                SourceIndex = 1
            };
            MockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns<SolrResult>(null);
            _mockAppUserRepository.Setup(x => x.GetCompanyId(It.IsAny<int>())).Returns(729);

            //Act
            var actual = _target.GetPreviewDetails(request);

            //Assert
            Assert.AreEqual(null, actual);
        }

        /// <summary>
        /// Scenario: Test method of "GetPreviewDetails" for Journal.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void GetPreviewDetailsForJournalTest()
        {
            //Arrange
            var request = new SourcePreviewRequest
            {
                DisplayCode = "AA",
                UserId = 2,
                SourceIndex = 1
            };
            MockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(ResultTestDataForJournal());
            _mockAppUserRepository.Setup(x => x.GetCompanyId(It.IsAny<int>())).Returns(729);

            //Act
            var actual = _target.GetPreviewDetails(request);

            //Assert
            Assert.AreNotEqual(null, actual);
            Assert.AreEqual("Ars Aequi Maandblad", actual.Title);
            Assert.AreEqual("AA", actual.DisplayCode);
            Assert.AreEqual("Ars Aequi", actual.Publisher);
            Assert.AreEqual("Ars Aequi is Nederlands grootste juridisch vakblad. Het is een onmisbare steun voor iedere jurist en bij de juridische studie. Per jaargang bedraagt het aantal redactionele pagina's inclusief Katern ruim 1.300 pagina's.", actual.Summary);
            Assert.AreEqual(28, actual.Id);
            Assert.AreEqual("2013/13", actual.FormattedIssueNumber);
            Assert.AreEqual("20-12-2013", actual.FormattedPublicationDate);
            Assert.AreEqual("1998", actual.PublicationStart);
            Assert.AreEqual("2000", actual.PublicationEnd);
            Assert.AreEqual(1, actual.LawAreas.Count);
            Assert.AreEqual("Algemeen", actual.LawAreas.ElementAt(0));
            Assert.AreEqual(true, actual.ShowAllResultsLink.HasValue && actual.ShowAllResultsLink.Value);
            Assert.AreEqual(true, actual.ShowAlertLink.HasValue && actual.ShowAlertLink.Value);
            Assert.AreEqual(2, actual.HierarchyBreadcrumb.Count);
        }

        /// <summary>
        /// Scenario: Test method of "GetPreviewDetails" for NonIndex.
        /// Expectation: Result should be match with expected result.
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void GetPreviewDetailsForNonIndexTest()
        {
            //Arrange
            var request = new SourcePreviewRequest
            {
                DisplayCode = "Asser Serie",
                UserId = 2,
                SourceIndex = 1
            };
            _mockCompanyRepository.Setup(x => x.GetKluwerStatus(It.IsAny<int>())).Returns(true);
            MockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(ResultTestDataForNonIndex());
            _mockAppUserRepository.Setup(x => x.GetCompanyId(It.IsAny<int>())).Returns(729);

            //Act
            var actual = _target.GetPreviewDetails(request);

            //Assert
            Assert.AreNotEqual(null, actual);
            Assert.AreEqual("Asser Serie", actual.Title);
            Assert.AreEqual("Asser Serie", actual.DisplayCode);
            Assert.AreEqual("Kluwer", actual.Publisher);
            Assert.AreEqual(110, actual.Id);
            Assert.AreEqual(null, actual.FormattedIssueNumber);
            Assert.AreEqual(null, actual.FormattedPublicationDate);
            Assert.AreEqual(null, actual.PublicationStart);
            Assert.AreEqual(null, actual.PublicationEnd);
            Assert.AreEqual(1, actual.LawAreas.Count);
            Assert.AreEqual("Algemeen", actual.LawAreas.ElementAt(0));
            Assert.AreEqual(false, actual.ShowAllResultsLink.HasValue && actual.ShowAllResultsLink.Value);
            Assert.AreEqual(false, actual.ShowAlertLink.HasValue && actual.ShowAlertLink.Value);
            Assert.AreEqual(2, actual.HierarchyBreadcrumb.Count);
        }

        /// <summary>
        /// Scenario: Test method of "GetPreviewDetails" for Book.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void GetPreviewDetailsForBookTest()
        {
            //Arrange
            var request = new SourcePreviewRequest
            {
                DisplayCode = "Frank en Vrij",
                UserId = 2,
                SourceIndex = 1
            };
            MockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(ResultTestDataForBook());
            _mockDossierRepository.Setup(x => x.GetRelatedDossiers(It.IsAny<int>(), It.IsAny<string>())).Returns(RelatedDossiers());
            _mockAppUserRepository.Setup(x => x.GetCompanyId(It.IsAny<int>())).Returns(729);

            //Act
            var actual = _target.GetPreviewDetails(request);

            //Assert
            Assert.AreNotEqual(null, actual);
            Assert.AreEqual("Frank en Vrij", actual.Title);
            Assert.AreEqual("Frank en Vrij", actual.DisplayCode);
            Assert.AreEqual("IBR", actual.Publisher);
            Assert.AreEqual(3783, actual.Id);
            Assert.AreEqual(null, actual.FormattedIssueNumber);
            Assert.AreEqual(null, actual.FormattedPublicationDate);
            Assert.AreEqual(null, actual.PublicationStart);
            Assert.AreEqual(null, actual.PublicationEnd);
            Assert.AreEqual(1, actual.LawAreas.Count);
            Assert.AreEqual("Onbekend", actual.LawAreas.ElementAt(0));
            Assert.AreEqual(false, actual.ShowAllResultsLink.HasValue && actual.ShowAllResultsLink.Value);
            Assert.AreEqual(false, actual.ShowAlertLink.HasValue && actual.ShowAlertLink.Value);
            Assert.IsNotNull(actual.RelatedCollections);
            Assert.AreEqual(2, actual.RelatedCollections.Count);
            Assert.AreEqual("9789013122008", actual.IsbnIssn);
        }

        /// <summary>
        /// Scenario: Test method of "GetPreviewDetails" for Book on dossier result page.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void GetPreviewDetailsForBookOnDossierResultPageTest()
        {
            //Arrange
            var request = new SourcePreviewRequest
            {
                DisplayCode = "Frank en Vrij",
                UserId = 2,
                SourceIndex = 1,
                DossierId = 2
            };
            MockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(ResultTestDataForBook());
            _mockDossierRepository.Setup(x => x.GetRelatedDossiers(It.IsAny<int>(), It.IsAny<string>())).Returns(RelatedDossiersForDossierResultPage());
            _mockAppUserRepository.Setup(x => x.GetCompanyId(It.IsAny<int>())).Returns(729);

            //Act
            var actual = _target.GetPreviewDetails(request);

            //Assert
            Assert.AreNotEqual(null, actual);
            Assert.AreEqual("Frank en Vrij", actual.Title);
            Assert.AreEqual("Frank en Vrij", actual.DisplayCode);
            Assert.AreEqual("IBR", actual.Publisher);
            Assert.AreEqual(3783, actual.Id);
            Assert.AreEqual(null, actual.FormattedIssueNumber);
            Assert.AreEqual(null, actual.FormattedPublicationDate);
            Assert.AreEqual(null, actual.PublicationStart);
            Assert.AreEqual(null, actual.PublicationEnd);
            Assert.AreEqual(1, actual.LawAreas.Count);
            Assert.AreEqual("Onbekend", actual.LawAreas.ElementAt(0));
            Assert.AreEqual(false, actual.ShowAllResultsLink.HasValue && actual.ShowAllResultsLink.Value);
            Assert.AreEqual(false, actual.ShowAlertLink.HasValue && actual.ShowAlertLink.Value);
            Assert.IsNotNull(actual.RelatedCollections);
            Assert.AreEqual(2, actual.RelatedCollections.Count);
            Assert.IsTrue(actual.RelatedCollections.All(x => x.Id != request.DossierId));
            Assert.AreEqual("9789013122008", actual.IsbnIssn);
        }

        /// <summary>
        /// Scenario: Test method of "GetPreviewDetails" for Website.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void GetPreviewDetailsForWebsiteTest()
        {
            GetPreviewDetailsCommonTest("ACM", ResultTestDataForWebsite(), PreviewDetailsForWebsiteResponse);
        }

        /// <summary>
        /// Scenario: Test method of "GetPreviewDetails" for ReferenceGuide.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void GetPreviewDetailsForReferenceGuideTest()
        {
            GetPreviewDetailsCommonTest("Aanbestedingsbesluit, Tekst en Toelichting", ResultTestDataForReferenceGuide(), PreviewDetailsForReferenceGuideResponse);
        }

        /// <summary>
        /// Scenario: Test method of "GetPreviewDetails" for Internal.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void GetPreviewDetailsForInternalTest()
        {
            GetPreviewDetailsCommonTest("Aura", ResultTestDataForInternal(), PreviewDetailsForInternalResponse);
        }

        /// <summary>
        /// Scenario: Test method of "GetPreviewDetails" without userId.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void GetPreviewDetailsWithoutUserIdTest()
        {
            //Arrange
            var request = new SourcePreviewRequest
            {
                DisplayCode = "AA"
            };
            MockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(ResultTestDataForJournal());

            //Act
            var actual = _target.GetPreviewDetails(request);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test method of "GetPreviewDetails" for group.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void GetPreviewDetailsForGroupTest()
        {
            //Arrange
            var request = new SourcePreviewRequest
            {
                DisplayCode = "1|500_Naslagwerken|250_Asser Serie",
                UserId = 2,
                SourceIndex = 1
            };
            MockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(ResultTestDataForNonIndex());
            _mockAppUserRepository.Setup(x => x.GetCompanyId(It.IsAny<int>())).Returns(729);

            //Act
            var actual = _target.GetPreviewDetails(request);

            //Assert
            Assert.AreNotEqual(null, actual);
            Assert.AreEqual(null, actual.Title);
            Assert.IsNull(actual.DisplayCode);
            Assert.AreEqual("Kluwer", actual.Publisher);
        }

        /// <summary>
        /// Scenario: Test method of "GetPreviewDetails" for digibieb source.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Digibieb")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void GetPreviewDetailsForDigibiebSourceTest()
        {
            //Arrange
            var request = new SourcePreviewRequest
            {
                DisplayCode = "AA",
                UserId = 2,
                SourceIndex = 1
            };
            MockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(ResultTestDataForDigibiebSource);
            _mockAppUserRepository.Setup(x => x.GetCompanyId(It.IsAny<int>())).Returns(729);

            //Act
            var actual = _target.GetPreviewDetails(request);

            //Assert
            Assert.AreNotEqual(null, actual);
            Assert.AreEqual("Ars Aequi Maandblad", actual.Title);
            Assert.AreEqual("AA", actual.DisplayCode);
            Assert.AreEqual("Ars Aequi", actual.Publisher);
            Assert.AreEqual("Ars Aequi is Nederlands grootste juridisch vakblad. Het is een onmisbare steun voor iedere jurist en bij de juridische studie. Per jaargang bedraagt het aantal redactionele pagina's inclusief Katern ruim 1.300 pagina's.", actual.Summary);
            Assert.AreEqual(28, actual.Id);
            Assert.AreEqual("2013/13", actual.FormattedIssueNumber);
            Assert.AreEqual("20-12-2013", actual.FormattedPublicationDate);
            Assert.AreEqual("1998", actual.PublicationStart);
            Assert.AreEqual("2000", actual.PublicationEnd);
            Assert.AreEqual(1, actual.LawAreas.Count);
            Assert.AreEqual("Algemeen", actual.LawAreas.ElementAt(0));
            Assert.AreEqual(true, actual.ShowAllResultsLink.HasValue && actual.ShowAllResultsLink.Value);
            Assert.AreEqual(2, actual.HierarchyBreadcrumb.Count);
        }

        /// <summary>
        /// Scenario: When user open the preview of the source after adding source to a dossier.
        /// Expectation: Result should not be null and relevant properties need to be retrieve for preview . 
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void GetPreviewOfSourceWhenInDossier()
        {
            //Arrange
            var request = new SourcePreviewRequest
            {
                DisplayCode = "AA",
                UserId = 2,
                SourceIndex = 1,
                DossierId = 4542
            };
            MockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(ResultTestDataForJournal());
            _mockAccessCodeFilterProvider.Setup(x => x.GetAllSubSiteFilterForDossierByUser(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<long>())).Returns("_FREE");
            _mockAppUserRepository.Setup(x => x.GetCompanyId(It.IsAny<int>())).Returns(729);

            //Act
            var actual = _target.GetPreviewDetails(request);

            //Assert
            Assert.AreNotEqual(null, actual);
            Assert.AreEqual("Ars Aequi Maandblad", actual.Title);
            Assert.AreEqual("AA", actual.DisplayCode);
            Assert.AreEqual("Ars Aequi", actual.Publisher);
            Assert.AreEqual("Ars Aequi is Nederlands grootste juridisch vakblad. Het is een onmisbare steun voor iedere jurist en bij de juridische studie. Per jaargang bedraagt het aantal redactionele pagina's inclusief Katern ruim 1.300 pagina's.", actual.Summary);
            Assert.AreEqual(28, actual.Id);
            Assert.AreEqual("2013/13", actual.FormattedIssueNumber);
            Assert.AreEqual("20-12-2013", actual.FormattedPublicationDate);
            Assert.AreEqual("1998", actual.PublicationStart);
            Assert.AreEqual("2000", actual.PublicationEnd);
            Assert.AreEqual(1, actual.LawAreas.Count);
            Assert.AreEqual("Algemeen", actual.LawAreas.ElementAt(0));
            Assert.AreEqual(true, actual.ShowAllResultsLink.HasValue && actual.ShowAllResultsLink.Value);
            Assert.AreEqual(true, actual.ShowAlertLink.HasValue && actual.ShowAlertLink.Value);
            Assert.AreEqual(2, actual.HierarchyBreadcrumb.Count);
        }

        /// <summary>
        /// Gets the preview details common test.
        /// </summary>
        /// <param name="displayCode">The display code.</param>
        /// <param name="solrResult">The solr result.</param>
        /// <param name="sourcePreviewResponse">The source preview response.</param>
        private void GetPreviewDetailsCommonTest(string displayCode, SolrResult solrResult, SourcePreviewResponse sourcePreviewResponse)
        {
            //Arrange
            var request = new SourcePreviewRequest
            {
                DisplayCode = displayCode,
                UserId = 2,
                SourceIndex = 1
            };
            MockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(solrResult);
            _mockAppUserRepository.Setup(x => x.GetCompanyId(It.IsAny<int>())).Returns(729);
            _mockAccessCodeFilterProvider.Setup(x => x.GetFilterByUser(It.IsAny<int>(), It.IsAny<int>())).Returns("AccessCode:(\"_FREE_\")");

            //Act
            var actual = _target.GetPreviewDetails(request);

            //Assert

            Assert.AreNotEqual(null, actual);
            Assert.AreEqual(sourcePreviewResponse.Title, actual.Title);
            Assert.AreEqual(sourcePreviewResponse.DisplayCode, actual.DisplayCode);
            Assert.AreEqual(sourcePreviewResponse.Publisher, actual.Publisher);
            Assert.AreEqual(sourcePreviewResponse.Id, actual.Id);
            Assert.AreEqual(sourcePreviewResponse.FormattedIssueNumber, actual.FormattedIssueNumber);
            Assert.AreEqual(sourcePreviewResponse.FormattedPublicationDate, actual.FormattedPublicationDate);
            Assert.AreEqual(sourcePreviewResponse.PublicationStart, actual.PublicationStart);
            Assert.AreEqual(sourcePreviewResponse.PublicationEnd, actual.PublicationEnd);
            Assert.AreEqual(sourcePreviewResponse.LawAreas.Count, actual.LawAreas.Count);
            Assert.AreEqual(sourcePreviewResponse.LawAreas.ElementAt(0), actual.LawAreas.ElementAt(0));
            Assert.AreEqual(sourcePreviewResponse.LawAreas.ElementAt(0), actual.LawAreas.ElementAt(0));
            Assert.AreEqual(sourcePreviewResponse.LawAreas.ElementAt(0), actual.LawAreas.ElementAt(0));
            Assert.AreEqual(sourcePreviewResponse.ShowAllResultsLink, actual.ShowAllResultsLink.HasValue && actual.ShowAllResultsLink.Value);
            Assert.AreEqual(sourcePreviewResponse.ShowAlertLink, actual.ShowAlertLink.HasValue && actual.ShowAlertLink.Value);
        }

        /// <summary>
        /// Scenario: Test method of "GetPreviewDetails" when identifier match with solr data. Most probably it will be from Source overview page when user open preview of source or source API details endpoint.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void GetPreviewDetailsByDocumentIdTest()
        {
            //Arrange
            const string expectedDocumentId = "114907";
            var request = new SourcePreviewRequest
            {
                DisplayCode = expectedDocumentId,
                UserId = 2,
                SourceIndex = 1
            };
            const int companyId = 2;
            var libraryCatalogCompanyAccessCode = string.Format(CultureInfo.InvariantCulture, "LICATALOG_{0}_NW", companyId);
            MockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(ResultTestDataForLibraryCatalog);
            _mockAppUserRepository.Setup(x => x.GetCompanyId(It.IsAny<int>())).Returns(companyId);
            _mockAccessCodeFilterProvider.Setup(x => x.GetFilterByUser(It.IsAny<int>(), It.IsAny<int>())).Returns("AccessCode:(\"_FREE_\" OR \"LICATALOG_2_NW\")");

            //Act
            var actual = _target.GetPreviewDetails(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("9789047002390", actual.IsbnIssn);
            var actualFilters = _solrIndexSearcher.FilterQueries;
            Assert.IsNotNull(actualFilters);
            Assert.AreEqual(2, actualFilters.Count);
            var accessCodeFilter = (SolrQuery)actualFilters.ElementAt(0);
            Assert.IsNotNull(accessCodeFilter);
            Assert.IsTrue(!string.IsNullOrWhiteSpace(accessCodeFilter.Query));
            Assert.IsTrue(accessCodeFilter.Query.Contains(libraryCatalogCompanyAccessCode), "Catalog access code doesn't exist for company.");
            var sourceMultipleCriteriaQuery = (SolrMultipleCriteriaQuery)actualFilters.ElementAt(1);
            Assert.IsNotNull(sourceMultipleCriteriaQuery);
            Assert.AreEqual(2, sourceMultipleCriteriaQuery.Queries.Count());
            Assert.AreEqual(QueryOperator.Or, sourceMultipleCriteriaQuery.Operator);
            var documentIdAsDisplayCodeQuery = (SolrFieldQuery)sourceMultipleCriteriaQuery.Queries.ElementAt(0);
            Assert.IsNotNull(documentIdAsDisplayCodeQuery);
            Assert.AreEqual(SearchIndex.Id, documentIdAsDisplayCodeQuery.FieldName);
            Assert.AreEqual(expectedDocumentId, documentIdAsDisplayCodeQuery.FieldValue);
            var sourceAsDisplayCodeQuery = (SolrMultipleCriteriaQuery)sourceMultipleCriteriaQuery.Queries.ElementAt(1);
            Assert.IsNotNull(sourceAsDisplayCodeQuery);
            Assert.AreEqual(2, sourceAsDisplayCodeQuery.Queries.Count());
            Assert.AreEqual(QueryOperator.And, sourceAsDisplayCodeQuery.Operator);
            var sourceMultipleCriteriaFieldQuery = (SolrMultipleCriteriaQuery)sourceAsDisplayCodeQuery.Queries.ElementAt(0);
            Assert.IsNotNull(sourceMultipleCriteriaFieldQuery);
            Assert.AreEqual(2, sourceMultipleCriteriaFieldQuery.Queries.Count());
            Assert.AreEqual(QueryOperator.Or, sourceMultipleCriteriaFieldQuery.Operator);
            var sourceFieldQuery = (SolrFieldQuery)sourceMultipleCriteriaFieldQuery.Queries.ElementAt(0);
            Assert.IsNotNull(sourceFieldQuery);
            Assert.AreEqual(SearchIndex.Source, sourceFieldQuery.FieldName);
            Assert.AreEqual(expectedDocumentId, sourceFieldQuery.FieldValue);
            var sourceFieldCollapseQuery = (SolrFieldQuery)sourceMultipleCriteriaFieldQuery.Queries.ElementAt(1);
            Assert.IsNotNull(sourceFieldCollapseQuery);
            Assert.AreEqual(expectedDocumentId, sourceFieldCollapseQuery.FieldValue);
            var sourceVisibilityFilterQuery = (SolrFieldQuery)sourceAsDisplayCodeQuery.Queries.ElementAt(1);
            Assert.IsNotNull(sourceVisibilityFilterQuery);
            Assert.AreEqual(SearchIndex.DocumentVisibility, sourceVisibilityFilterQuery.FieldName);
            Assert.AreEqual(DocumentVisibility.Source, sourceVisibilityFilterQuery.FieldValue);
        }

        /// <summary>
        /// Scenario: Test method of "GetPreviewDetails" when identifier match with solr data. Most probably it will be from Source overview page when user open preview of source or source API details endpoint.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void GetPreviewDetailsWithDisplayCodeTest()
        {
            //Arrange
            const string expectedDisplayCode = "LI Catalogus";
            var request = new SourcePreviewRequest
            {
                DisplayCode = expectedDisplayCode,
                UserId = 2,
                SourceIndex = 1
            };
            const int companyId = 2;
            var libraryCatalogCompanyAccessCode = string.Format(CultureInfo.InvariantCulture, "LICATALOG_{0}_NW", companyId);
            MockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(ResultTestDataForLibraryCatalog);
            _mockAppUserRepository.Setup(x => x.GetCompanyId(It.IsAny<int>())).Returns(companyId);
            _mockAccessCodeFilterProvider.Setup(x => x.GetFilterByUser(It.IsAny<int>(), It.IsAny<int>())).Returns("AccessCode:(\"_FREE_\" OR \"LICATALOG_2_NW\")");

            //Act
            var actual = _target.GetPreviewDetails(request);

            //Assert
            Assert.AreNotEqual(null, actual);
            Assert.AreEqual("9789047002390", actual.IsbnIssn);
            Assert.AreEqual(expectedDisplayCode, actual.DisplayCode);
            var actualFilters = _solrIndexSearcher.FilterQueries;
            Assert.IsNotNull(actualFilters);
            Assert.AreEqual(2, actualFilters.Count);
            var accessCodeFilter = (SolrQuery)actualFilters.ElementAt(0);
            Assert.IsNotNull(accessCodeFilter);
            Assert.IsTrue(!string.IsNullOrWhiteSpace(accessCodeFilter.Query));
            Assert.IsTrue(accessCodeFilter.Query.Contains(libraryCatalogCompanyAccessCode), "Catalog access code doesn't exist for company.");
            var sourceMultipleCriteriaQuery = (SolrMultipleCriteriaQuery)actualFilters.ElementAt(1);
            Assert.IsNotNull(sourceMultipleCriteriaQuery);
            Assert.AreEqual(2, sourceMultipleCriteriaQuery.Queries.Count());
            Assert.AreEqual(QueryOperator.Or, sourceMultipleCriteriaQuery.Operator);
            var documentIdAsDisplayCodeQuery = (SolrFieldQuery)sourceMultipleCriteriaQuery.Queries.ElementAt(0);
            Assert.IsNotNull(documentIdAsDisplayCodeQuery);
            Assert.AreEqual(SearchIndex.Id, documentIdAsDisplayCodeQuery.FieldName);
            Assert.AreEqual(expectedDisplayCode, documentIdAsDisplayCodeQuery.FieldValue);
            var sourceAsDisplayCodeQuery = (SolrMultipleCriteriaQuery)sourceMultipleCriteriaQuery.Queries.ElementAt(1);
            Assert.IsNotNull(sourceAsDisplayCodeQuery);
            Assert.AreEqual(2, sourceAsDisplayCodeQuery.Queries.Count());
            Assert.AreEqual(QueryOperator.And, sourceAsDisplayCodeQuery.Operator);
            var sourceMultipleCriteriaFieldQuery = (SolrMultipleCriteriaQuery)sourceAsDisplayCodeQuery.Queries.ElementAt(0);
            Assert.IsNotNull(sourceMultipleCriteriaFieldQuery);
            Assert.AreEqual(2, sourceMultipleCriteriaFieldQuery.Queries.Count());
            Assert.AreEqual(QueryOperator.Or, sourceMultipleCriteriaFieldQuery.Operator);
            var sourceFieldQuery = (SolrFieldQuery)sourceMultipleCriteriaFieldQuery.Queries.ElementAt(0);
            Assert.IsNotNull(sourceFieldQuery);
            Assert.AreEqual(SearchIndex.Source, sourceFieldQuery.FieldName);
            Assert.AreEqual(expectedDisplayCode, sourceFieldQuery.FieldValue);
            var sourceFieldCollapseQuery = (SolrFieldQuery)sourceMultipleCriteriaFieldQuery.Queries.ElementAt(1);
            Assert.IsNotNull(sourceFieldCollapseQuery);
            Assert.AreEqual(expectedDisplayCode, sourceFieldCollapseQuery.FieldValue);
            var sourceVisibilityFilterQuery = (SolrFieldQuery)sourceAsDisplayCodeQuery.Queries.ElementAt(1);
            Assert.IsNotNull(sourceVisibilityFilterQuery);
            Assert.AreEqual(SearchIndex.DocumentVisibility, sourceVisibilityFilterQuery.FieldName);
            Assert.AreEqual(DocumentVisibility.Source, sourceVisibilityFilterQuery.FieldValue);
        }

        /// <summary>
        /// Scenario: This method is verifying the retrieval of snippets for specific source. 
        /// Expectation: Expected result should be contain snippets. 
        ///</summary>
        [TestMethod]
        public void GetPreviewWithSnippetsTest()
        {
            //Arrange
            var request = new SourcePreviewRequest
            {
                DisplayCode = " Omgevingsweb - Werken met het omgevingsplan",
                UserId = 2,
                SourceIndex = 1,
                ShowSnippet = true,
                DocumentIdForSnippet = "8413030"
            };
            request.SearchText = "drut";
            _mockAppUserRepository.Setup(x => x.GetCompanyId(It.IsAny<int>())).Returns(729);
            _mockAccessCodeFilterProvider.Setup(x => x.GetFilterByUser(It.IsAny<int>(), It.IsAny<int>())).Returns("AccessCode:(\"_FREE_\")");
            MockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(new SolrResult
            {
                NumberFound = 1,
                Documents = Documents
            });
            _mockHighlightingDataProvider.Setup(x => x.GetSnippets()).Returns(new List<DocumentSnippet>
            {
                new DocumentSnippet
                {
                    DocumentId = "8413030", Snippets =
                    {
                        "GEMEENTEBLAD Officiële uitgave van de gemeente Raalte BESTUUR & <em>RECHT</em> Uit onderzoek van de gemeente Raalte is gebleken dat onderstaande personen niet meer wonen op het adres waar zij volgens de Basisregistratie Personen (BRP) staan ingeschreven. Het adresonderzoek heeft geen resultaat opgeleverd. Het college van burgemeester en wethouders heeft het voornemen de bijhouding van de persoonslijsten van onderstaande personen op te schorten. Dit betekent dat zij daardoor niet meer als ingezetenen van.",
                        "deze wijze worden gepubliceerd. BESTUUR & <em>RECHT</em> . Gemeenteblad. Overige overheidsinformatie . Websites. Overheid.nl - Lagere overheden . Gmb. 2018, 86382 . Gemeenteblad. Overige overheidsinformatie . Bestuur (Organisatie en beleid) . BESTUUR & <em>RECHT</em>."
                    }
                }
            });

            //Act
            var actual = _target.GetPreviewDetails(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(2, actual.Snippets.Count);
            Assert.AreEqual("GEMEENTEBLAD Officiële uitgave van de gemeente Raalte BESTUUR & <em>RECHT</em> Uit onderzoek van de gemeente Raalte is gebleken dat onderstaande personen niet meer wonen op het adres waar zij volgens de Basisregistratie Personen (BRP) staan ingeschreven. Het adresonderzoek heeft geen resultaat opgeleverd. Het college van burgemeester en wethouders heeft het voornemen de bijhouding van de persoonslijsten van onderstaande personen op te schorten. Dit betekent dat zij daardoor niet meer als ingezetenen van.", actual.Snippets.ElementAt(0));
            Assert.AreEqual("deze wijze worden gepubliceerd. BESTUUR & <em>RECHT</em> . Gemeenteblad. Overige overheidsinformatie . Websites. Overheid.nl - Lagere overheden . Gmb. 2018, 86382 . Gemeenteblad. Overige overheidsinformatie . Bestuur (Organisatie en beleid) . BESTUUR & <em>RECHT</em>.", actual.Snippets.ElementAt(1));
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the document.
        /// </summary>
        /// <returns>
        /// Returns Solr document
        /// </returns>
        private static List<SolrDocument> Documents
        {
            get
            {
                return new List<SolrDocument>
                {
                    new SolrDocument
                    {
                        Fields = new List<DocumentField>
                        {
                            new DocumentField(SearchIndex.Id, "8413030"),
                            new DocumentField(SearchIndex.TitleText, "Aanwijzing aan AEX inzake bestuurders effecteninstelling, aangesloten bij die effectenbeurs; eisen betrouwbaarheid en deskundigheid; geen versnelde behandeling; ontvankelijkheid effecteninstelling en bestuurder: belanghebbende?; besluit; oordeel AEX en eigen verantwoordelijkheid STE; motivering; vordering vergoeding schade."),
                            new DocumentField(SearchIndex.SummaryText, "1 Bij de tot de AEX gerichte aanwijzing zijn de belangen van de persoon of rechtspersoon op wie die aanwijzing betrekking heeft, rechtstreeks betrokken, aangezien voor de AEX uit art. 11 lid 5 Wet toezicht effectenverkeer 1995 de verplichting voortvloeit aan de aanwijzing te voldoen. De aanwijzing heeft niet slechts betrekking op de effecteninstelling, maar evenzeer op de twee bestuurders. Ten aanzien van hen kan niet worden gesproken van een — volgens vaste rechtspraak tot niet-ontvankelijkheid leidende — situatie waarin niet meer dan een afgeleid belang aan de orde is. Appellant sub 2 (directeur) is weliswaar werknemer van de effecteninstelling, maar het besluit richt zich in dezelfde mate tot hem als tot zijn werkgever (appellante sub 1). Het bezwaar van appellant sub 2 is ten onrechte niet-ontvankelijk verklaard. 2 De aanwijzing is gericht op het treffen van maatregelen jegens een betrokkene en daardoor van onmiddellijke betekenis voor diens juridische positie. Aldus is sprake van een besluit in de zin van de Awb . 3 De AEX is niet te beschouwen als de bevoegde autoriteit in de zin van art. 22 Richtlijn 93/22/EEG (diensten beleggingen in effecten). De uiteindelijke verantwoordelijkheid voor de naleving van de regels bedoeld in art. 11 lid 3 Wte 1995 berust bij de STE. De AEX beoordeelt in eerste instantie of de door haar gegeven regels (het Algemeen reglement AEX) worden of zijn overtreden en welk optreden in verband daarmede noodzakelijk is. De eigen verantwoordelijkheid — in communautair en nationaal verband — van de STE maakt dat een toetsing door de STE in voorkomend geval niet marginaal kan zijn. De STE is terecht overgegaan tot een eigen beoordeling. Evenwel wordt uit de aanwijzing noch het bestreden besluit duidelijk op grond van welke elementen van de in de schikking tussen appellant sub 2 en de Securities and Futures Commission te Hong Kong vervatte berisping zou moeten worden geoordeeld dat een smet is geworpen op de deskundigheid dan wel de betrouwbaarheid van appellant sub 2. De STE heeft haar oordeel daaromtrent van een zo beperkte grondslag voorzien dat dit oordeel daarop niet kan steunen. 4 De vordering tot vergoeding van schade wordt afgewezen. Niet is komen vast te staan dat de handhaving van de aanwijzing niet alsnog met een deugdelijke motivering kan worden onderbouwd."),
                            new DocumentField(SearchIndex.SearchNumber, "AB/2000/000180"),
                            new DocumentField(SearchIndex.PublicationNumber, "AB 2000/180"),
                            new DocumentField(SearchIndex.CaseNumber, "AWB97/1572"),
                            new DocumentField(SearchIndex.Source, new[] {"AB", "Module Algemeen Bestuursrecht"}),
                            new DocumentField(SearchIndex.ParlDossierNumber, new[] {"Onbekend"}),
                            new DocumentField(SearchIndex.SourceHf, new[] {"0|500_Naslagwerken", "1|500_Naslagwerken|250_Module Algemeen Bestuursrecht", "2|500_Naslagwerken|250_Module Algemeen Bestuursrecht|002_Jurisprudentie", "3|500_Naslagwerken|250_Module Algemeen Bestuursrecht|002_Jurisprudentie|014_2000", "4|500_Naslagwerken|250_Module Algemeen Bestuursrecht|002_Jurisprudentie|014_2000|019_College van Beroep voor het bedrijfsleven", "0|200_Tijdschriften", "1|200_Tijdschriften|250_AB", "2|200_Tijdschriften|250_AB|250_2000", "3|200_Tijdschriften|250_AB|250_2000|021_21"}),
                            new DocumentField(SearchIndex.JurisdictionHf, new[] {"0|010_Nederland", "1|010_Nederland|010_Rechtspraak", "2|010_Nederland|010_Rechtspraak|250_Conclusie"}),
                            new DocumentField(SearchIndex.Publisher, "Kluwer"),
                            new DocumentField(SearchIndex.DatePublication, DateTime.SpecifyKind(new DateTime(2000, 01, 01, 00, 00, 00), DateTimeKind.Utc), typeof(DateTime?)),
                            new DocumentField(SearchIndex.LawArea, new[] {"Staats- en Bestuursrecht (o.m. Awb)"}),
                            new DocumentField(SearchIndex.IssuingInstitution, "College van Beroep voor het bedrijfsleven"),
                            new DocumentField(SearchIndex.Authors, new[] {"Veen van der, J.H."}),
                            new DocumentField(SearchIndex.DateEnactment, DateTime.SpecifyKind(new DateTime(2000, 01, 11, 00, 00, 00), DateTimeKind.Utc), typeof(DateTime?)),
                            new DocumentField(SearchIndex.IssueNumber, "AB 2000/180"),
                            new DocumentField(SearchIndex.DateAdd, DateTime.SpecifyKind(new DateTime(2012, 09, 18, 00, 00, 00), DateTimeKind.Utc), typeof(DateTime?))
                        }
                    }
                };
            }
        }

        /// <summary>
        /// Results the test data for journal.
        /// </summary>
        /// <returns>
        /// Returns Solr result
        /// </returns>
        private static SolrResult ResultTestDataForJournal()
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
                            new DocumentField(SearchIndex.SourceId, 28),
                            new DocumentField(SearchIndex.TitleText, "Ars Aequi Maandblad"),
                            new DocumentField(SearchIndex.Source, new[] {"AA"}),
                            new DocumentField(SearchIndex.Publisher, "Ars Aequi"),
                            new DocumentField(SearchIndex.SourceType, "JOURNAL"),
                            new DocumentField(SearchIndex.IssueNumber, "AA/2013/000013"),
                            new DocumentField(SearchIndex.DatePublication, DateTime.SpecifyKind(new DateTime(2013, 12, 20, 00, 00, 00), DateTimeKind.Utc), typeof(DateTime?)),
                            new DocumentField(SearchIndex.SourceHf, new[] {"0|200_Tijdschriften", "1|200_Tijdschriften|250_AA"}),
                            new DocumentField(SearchIndex.LawArea, new[] {"Algemeen"}),
                            new DocumentField(SearchIndex.DateCommencement, DateTime.SpecifyKind(new DateTime(1998, 01, 01, 00, 00, 00), DateTimeKind.Utc), typeof(DateTime?)),
                            new DocumentField(SearchIndex.DateWithdrawal, DateTime.SpecifyKind(new DateTime(2000, 01, 01, 00, 00, 00), DateTimeKind.Utc), typeof(DateTime?)),
                            new DocumentField(SearchIndex.Url, "/search?fq=Source_HF:1|200_Tijdschriften|250_AA"),
                            new DocumentField(SearchIndex.SummaryText, "Ars Aequi is Nederlands grootste juridisch vakblad. Het is een onmisbare steun voor iedere jurist en bij de juridische studie. Per jaargang bedraagt het aantal redactionele pagina's inclusief Katern ruim 1.300 pagina's.")
                        }
                    }
                }
            };
        }

        /// <summary>
        /// Results the test data for non index.
        /// </summary>
        /// <returns>
        /// Returns Solr result
        /// </returns>
        private static SolrResult ResultTestDataForNonIndex()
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
                            new DocumentField(SearchIndex.SourceId, 110),
                            new DocumentField(SearchIndex.TitleText, "Asser Serie"),
                            new DocumentField(SearchIndex.Source, new[] {"Asser Serie"}),
                            new DocumentField(SearchIndex.Publisher, "Kluwer"),
                            new DocumentField(SearchIndex.SourceType, "NOT_INDEXED"),
                            new DocumentField(SearchIndex.SourceHf, new[] {"0|600_Boeken", "1|600_Boeken|250_Asser Serie"}),
                            new DocumentField(SearchIndex.Url, "/sources?fq=Source_HF:2|600_Boeken|250_Asser Serie|*"),
                            new DocumentField(SearchIndex.LawArea, new[] {"Algemeen"}),
                        }
                    }
                }
            };
        }

        /// <summary>
        /// Results the test data for book.
        /// </summary>
        /// <returns>
        /// Returns Solr result
        /// </returns>
        private static SolrResult ResultTestDataForBook()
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
                            new DocumentField(SearchIndex.Id, "1234"),
                            new DocumentField(SearchIndex.SourceId, 3783),
                            new DocumentField(SearchIndex.TitleText, "Frank en Vrij"),
                            new DocumentField(SearchIndex.Source, new[] {"Frank en Vrij"}),
                            new DocumentField(SearchIndex.Publisher, "IBR"),
                            new DocumentField(SearchIndex.SourceType, "BOOK"),
                            new DocumentField(SearchIndex.DatePublication, DateTime.SpecifyKind(new DateTime(2009, 09, 01, 00, 00, 00), DateTimeKind.Utc), typeof(DateTime?)),
                            new DocumentField(SearchIndex.SourceHf, new[] {"0|600_Boeken", "1|600_Boeken|250_Frank en Vrij"}),
                            new DocumentField(SearchIndex.Url, "/sources?fq=Source_HF:2|600_Boeken|250_Frank en Vrij|*"),
                            new DocumentField(SearchIndex.LawArea, new[] {"Onbekend"}),
                            new DocumentField(SearchIndex.IsbnIssn, "9789013122008")
                        }
                    }
                }
            };
        }

        /// <summary>
        /// Results the test data for book.
        /// </summary>
        /// <returns>
        /// Returns Solr result
        /// </returns>
        private static SolrResult ResultTestDataForWebsite()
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
                            new DocumentField(SearchIndex.SourceId, 2097),
                            new DocumentField(SearchIndex.TitleText, "Autoriteit Consument & Markt"),
                            new DocumentField(SearchIndex.Source, new[] {"ACM"}),
                            new DocumentField(SearchIndex.Publisher, "Diversen"),
                            new DocumentField(SearchIndex.SourceType, "WEBSITE"),
                            new DocumentField(SearchIndex.DatePublication, DateTime.SpecifyKind(new DateTime(2015, 05, 06, 00, 00, 00), DateTimeKind.Utc), typeof(DateTime?)),
                            new DocumentField(SearchIndex.SourceHf, new[] {"0|800_Websites", "1|800_Websites|250_ACM"}),
                            new DocumentField(SearchIndex.Url, "/search?fq=Source_HF%3A1%7C800_Websites%7C250_ACM"),
                            new DocumentField(SearchIndex.LawArea, new[] {"Onbekend"})
                        }
                    }
                }
            };
        }

        /// <summary>
        /// Results the test data for reference guide.
        /// </summary>
        /// <returns>
        /// Returns Solr result
        /// </returns>
        private static SolrResult ResultTestDataForReferenceGuide()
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
                            new DocumentField(SearchIndex.SourceId, 2202),
                            new DocumentField(SearchIndex.TitleText, "Aanbestedingsbesluit, Tekst en Toelichting"),
                            new DocumentField(SearchIndex.Source, new[] {"Aanbestedingsbesluit, Tekst en Toelichting"}),
                            new DocumentField(SearchIndex.Publisher, "Berghauser Pont"),
                            new DocumentField(SearchIndex.SourceType, "REF_GUIDE"),
                            new DocumentField(SearchIndex.DatePublication, DateTime.SpecifyKind(new DateTime(2013, 06, 19, 00, 00, 00), DateTimeKind.Utc), typeof(DateTime?)),
                            new DocumentField(SearchIndex.SourceHf, new[] {"0|500_Naslagwerken", "1|500_Naslagwerken|250_Aanbestedingsbesluit, Tekst en Toelichting"}),
                            new DocumentField(SearchIndex.Url, "/search?fq=Source_HF%3A1%7C500_Naslagwerken%7C250_Aanbestedingsbesluit%2C%20Tekst%20en%20Toelichting"),
                            new DocumentField(SearchIndex.LawArea, new[] {"Mededinging"})
                        }
                    }
                }
            };
        }

        /// <summary>
        /// Results the test data for internal.
        /// </summary>
        /// <returns>
        /// Returns Solr result
        /// </returns>
        private static SolrResult ResultTestDataForInternal()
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
                            new DocumentField(SearchIndex.SourceId, 3679),
                            new DocumentField(SearchIndex.TitleText, "Aura"),
                            new DocumentField(SearchIndex.Source, new[] {"Aura"}),
                            new DocumentField(SearchIndex.Publisher, "Diversen"),
                            new DocumentField(SearchIndex.SourceType, "INTERNAL"),
                            new DocumentField(SearchIndex.DatePublication, DateTime.SpecifyKind(new DateTime(2015, 02, 23, 00, 00, 00), DateTimeKind.Utc), typeof(DateTime?)),
                            new DocumentField(SearchIndex.SourceHf, new[] {"0|100_Intern", "1|100_Intern|250_Aura"}),
                            new DocumentField(SearchIndex.Url, "/search?fq=Source_HF:1|100_Intern|250_Aura"),
                            new DocumentField(SearchIndex.LawArea, new[] {"Algemeen"})
                        }
                    }
                }
            };
        }

        /// <summary>
        /// Related dossiers.
        /// </summary>
        /// <returns>
        /// Returns Data set
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        private static DataSet RelatedDossiers()
        {
            var data = new DataSet { Locale = CultureInfo.InvariantCulture };
            var table = new DataTable { Locale = CultureInfo.InvariantCulture };
            table.Columns.Add("DossierId", typeof(long));
            table.Columns.Add("DossierName", typeof(string));
            table.Columns.Add("DocumentAddedDate", typeof(DateTime));
            var row = table.NewRow();
            row["DossierId"] = 1;
            row["DossierName"] = "Test1";
            row["DocumentAddedDate"] = new DateTime(2018, 01, 01, 00, 00, 00);
            table.Rows.Add(row);
            row = table.NewRow();
            row["DossierId"] = 2;
            row["DossierName"] = "Test2";
            row["DocumentAddedDate"] = DBNull.Value;
            table.Rows.Add(row);
            data.Tables.Add(table);
            return data;
        }

        /// <summary>
        /// Related dossiers for dossier result page.
        /// </summary>
        /// <returns>returns all the dossier of user.</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        private static DataSet RelatedDossiersForDossierResultPage()
        {
            var data = new DataSet { Locale = CultureInfo.InvariantCulture };
            var table = new DataTable { Locale = CultureInfo.InvariantCulture };
            table.Columns.Add("DossierId", typeof(long));
            table.Columns.Add("DossierName", typeof(string));
            table.Columns.Add("DocumentAddedDate", typeof(DateTime));
            var row = table.NewRow();
            row["DossierId"] = 1;
            row["DossierName"] = "Test1";
            row["DocumentAddedDate"] = new DateTime(2018, 01, 01, 00, 00, 00);
            table.Rows.Add(row);
            row = table.NewRow();
            row["DossierId"] = 2;
            row["DossierName"] = "Test2";
            row["DocumentAddedDate"] = new DateTime(2018, 02, 01, 00, 00, 00);
            table.Rows.Add(row);
            row = table.NewRow();
            row["DossierId"] = 3;
            row["DossierName"] = "Test3";
            row["DocumentAddedDate"] = new DateTime(2018, 03, 01, 00, 00, 00);
            table.Rows.Add(row);
            data.Tables.Add(table);
            return data;
        }

        /// <summary>
        /// Gets the preview details for internal response.
        /// </summary>
        /// <value>
        /// The preview details for internal response.
        /// </value>
        private static SourcePreviewResponse PreviewDetailsForInternalResponse
        {
            get
            {
                return new SourcePreviewResponse
                {
                    Title = "Aura",
                    DisplayCode = "Aura",
                    Publisher = "Diversen",
                    Id = 3679,
                    FormattedIssueNumber = null,
                    FormattedPublicationDate = null,
                    PublicationStart = null,
                    PublicationEnd = null,
                    LawAreas = new List<string> { "Algemeen" },
                    ShowAllResultsLink = true,
                    ShowAlertLink = true
                };
            }
        }

        /// <summary>
        /// Gets the preview details for reference guide response.
        /// </summary>
        /// <value>
        /// The preview details for reference guide response.
        /// </value>
        private static SourcePreviewResponse PreviewDetailsForReferenceGuideResponse
        {
            get
            {
                return new SourcePreviewResponse
                {
                    Title = "Aanbestedingsbesluit, Tekst en Toelichting",
                    DisplayCode = "Aanbestedingsbesluit, Tekst en Toelichting",
                    Publisher = "Berghauser Pont",
                    Id = 2202,
                    FormattedIssueNumber = null,
                    FormattedPublicationDate = null,
                    PublicationStart = null,
                    PublicationEnd = null,
                    LawAreas = new List<string> { "Mededinging" },
                    ShowAllResultsLink = true,
                    ShowAlertLink = true
                };
            }
        }

        /// <summary>
        /// Gets the preview details for website response.
        /// </summary>
        /// <value>
        /// The preview details for website response.
        /// </value>
        private static SourcePreviewResponse PreviewDetailsForWebsiteResponse
        {
            get
            {
                return new SourcePreviewResponse
                {
                    Title = "Autoriteit Consument & Markt",
                    DisplayCode = "ACM",
                    Publisher = "Diversen",
                    Id = 2097,
                    FormattedIssueNumber = null,
                    FormattedPublicationDate = null,
                    PublicationStart = null,
                    PublicationEnd = null,
                    LawAreas = new List<string> { "Onbekend" },
                    ShowAllResultsLink = true,
                    ShowAlertLink = true
                };
            }
        }

        /// <summary>
        /// Results the test data for digibieb source.
        /// </summary>
        /// <returns>
        /// Returns Solr result
        /// </returns>
        private static SolrResult ResultTestDataForDigibiebSource()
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
                            new DocumentField(SearchIndex.SourceId, 28),
                            new DocumentField(SearchIndex.TitleText, "Ars Aequi Maandblad"),
                            new DocumentField(SearchIndex.Source, new[] {"AA"}),
                            new DocumentField(SearchIndex.Publisher, "Ars Aequi"),
                            new DocumentField(SearchIndex.SourceType, "JOURNAL"),
                            new DocumentField(SearchIndex.IssueNumber, "AA/2013/000013"),
                            new DocumentField(SearchIndex.DatePublication, DateTime.SpecifyKind(new DateTime(2013, 12, 20, 00, 00, 00), DateTimeKind.Utc), typeof(DateTime?)),
                            new DocumentField(SearchIndex.SourceHf, new[] {"0|200_Tijdschriften", "1|200_Tijdschriften|250_AA"}),
                            new DocumentField(SearchIndex.LawArea, new[] {"Algemeen"}),
                            new DocumentField(SearchIndex.DateCommencement, DateTime.SpecifyKind(new DateTime(1998, 01, 01, 00, 00, 00), DateTimeKind.Utc), typeof(DateTime?)),
                            new DocumentField(SearchIndex.DateWithdrawal, DateTime.SpecifyKind(new DateTime(2000, 01, 01, 00, 00, 00), DateTimeKind.Utc), typeof(DateTime?)),
                            new DocumentField(SearchIndex.Url, "http://test.legalintelligence.com/documents/digibieb/Kluwer/9789013150049"),
                            new DocumentField(SearchIndex.SummaryText, "Ars Aequi is Nederlands grootste juridisch vakblad. Het is een onmisbare steun voor iedere jurist en bij de juridische studie. Per jaargang bedraagt het aantal redactionele pagina's inclusief Katern ruim 1.300 pagina's.")
                        }
                    }
                }
            };
        }

        /// <summary>
        /// Gets the result test data for library catalog.
        /// </summary>
        /// <value>
        /// The result test data for library catalog.
        /// </value>
        private static SolrResult ResultTestDataForLibraryCatalog => new SolrResult
        {
            NumberFound = 1,
            Documents = new List<SolrDocument>
            {
                new SolrDocument
                {
                    Fields = new List<DocumentField>
                    {
                        new DocumentField(SearchIndex.Id, "114907"),
                        new DocumentField(SearchIndex.PrimaryTitle, "Fiscaal Memo juli 2019 - Druk:3 - 2000 - LI Catalogus Legal Intelligence"),
                        new DocumentField(SearchIndex.Source, new[] {"LI Catalogus"}),
                        new DocumentField(SearchIndex.Publisher, "Kluwer"),
                        new DocumentField(SearchIndex.SourceType, SourceType.Internal),
                        new DocumentField(SearchIndex.TitleText, "Fiscaal Memo juli 2019"),
                        new DocumentField(SearchIndex.DocumentVisibility, new[] {DocumentVisibility.Catalog}),
                        new DocumentField(SearchIndex.DatePublication, DateTime.SpecifyKind(new DateTime(2019, 12, 20, 00, 00, 00), DateTimeKind.Utc), typeof(DateTime?)),
                        new DocumentField(SearchIndex.SourceHf, new[] {"0|100_Intern", "1|100_Intern|250_LI Catalogus", "2|100_Intern|250_LI Catalogus|250_Boek"}),
                        new DocumentField(SearchIndex.Url, "http://legal-intelligence.comx/calalogs/114907"),
                        new DocumentField(SearchIndex.DateAdd, DateTime.SpecifyKind(new DateTime(2013, 12, 22, 00, 00, 00), DateTimeKind.Utc), typeof(DateTime?)),
                        new DocumentField(SearchIndex.SummaryText, "Dit memo voorziet u van alle voornaamste feitelijke gegevens (bedragen, forfaits, drempels, percentages e.d.) die u dagelijks nodig heeft als deskundige op fiscaal, juridisch, sociaal-arbeidsrechtelijk of financieel gebied."),
                        new DocumentField(SearchIndex.IsbnIssn, "9789047002390"),
                    }
                }
            }
        };

        #endregion
    }
}
