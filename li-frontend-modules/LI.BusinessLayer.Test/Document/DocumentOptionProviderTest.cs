using LI.BusinessLayer.AccessCode;
using LI.BusinessLayer.Document;
using LI.BusinessLayer.Library;
using LI.BusinessLayer.Search;
using LI.BusinessLayer.Search.Source;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Core.Solr.Field;
using LI.Data.Repository.Company;
using LI.Data.Repository.Content;
using LI.Data.Repository.Document;
using LI.Data.Repository.Dossier;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.Documents;
using LI.SolrClient.Configuration;
using LI.SolrClient.Results;
using LI.SolrClient.Search;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;

namespace LI.BusinessLayer.Test.Document
{
    /// <summary>
    /// Document option test class
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class DocumentOptionProviderTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IDocumentOptionProvider _target;

        /// <summary>
        /// The mock fallback status provider
        /// </summary>
        private Mock<IFallbackStatusProvider> _mockFallbackStatusProvider;

        /// <summary>
        /// The mock source information provider
        /// </summary>
        private Mock<ISourceInformationProvider> _mockSourceInformationProvider;

        /// <summary>
        /// The mock access code filter provider
        /// </summary>
        private Mock<IAccessCodeFilterProvider> _mockAccessCodeFilterProvider;

        /// <summary>
        /// The solr index searcher
        /// </summary>
        private ISolrIndexSearcher _solrIndexSearcher;

        /// <summary>
        /// The mock company repository
        /// </summary>
        private Mock<ICompanyRepository> _mockCompanyRepository;

        /// <summary>
        /// The mock dossier repository
        /// </summary>
        private Mock<IDossierRepository> _mockDossierRepository;

        /// <summary>
        /// The mock digibieb external bookmark repository
        /// </summary>
        private Mock<IDocumentBookmarkRepository> _mockDigibiebExternalBookmarkRepository;

        /// <summary>
        /// The mock library catalog provider
        /// </summary>
        private Mock<ILibraryCatalogProvider> _mockLibraryCatalogProvider;

        /// <summary>
        /// The mock application user repository
        /// </summary>
        private Mock<IAppUserRepository> _mockAppUserRepository;

        /// <summary>
        /// The mock internal content repository
        /// </summary>
        private Mock<IInternalContentRepository> _mockInternalContentRepository;

        /// <summary>
        /// The document option unit of work
        /// </summary>
        private IDocumentOptionUnitOfWork _documentOptionUnitOfWork;

        #endregion

        #region Additional test attributes

        /// <summary>
        /// Initializes the test
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            const string subSiteCode = "LI";
            _mockFallbackStatusProvider = new Mock<IFallbackStatusProvider>();
            _mockFallbackStatusProvider.SetupAllProperties();
            _mockSourceInformationProvider = new Mock<ISourceInformationProvider>();
            _mockSourceInformationProvider.SetupAllProperties();
            _mockAccessCodeFilterProvider = new Mock<IAccessCodeFilterProvider>();
            _mockSourceInformationProvider.SetupAllProperties();
            _solrIndexSearcher = new SolrIndexSearcher(subSiteCode, MockSolrSearcher.Object);
            _mockCompanyRepository = new Mock<ICompanyRepository>();
            _mockDossierRepository = new Mock<IDossierRepository>();
            _mockCompanyRepository.SetupAllProperties();
            _mockDigibiebExternalBookmarkRepository = new Mock<IDocumentBookmarkRepository>();
            _mockLibraryCatalogProvider = new Mock<ILibraryCatalogProvider>();
            _mockAppUserRepository = new Mock<IAppUserRepository>();
            _mockInternalContentRepository = new Mock<IInternalContentRepository>();
            _documentOptionUnitOfWork = new DocumentOptionUnitOfWork(_mockCompanyRepository.Object, _mockDossierRepository.Object, _mockDigibiebExternalBookmarkRepository.Object, _mockAppUserRepository.Object, _mockInternalContentRepository.Object);
            _target = new DocumentOptionProvider(SubSiteCode.LegalIntelligence, _mockFallbackStatusProvider.Object, _mockSourceInformationProvider.Object, _mockAccessCodeFilterProvider.Object, _solrIndexSearcher, _mockLibraryCatalogProvider.Object, _documentOptionUnitOfWork)
            {
                UiCultureCode = CultureCode.DutchNetherlands
            };
            _mockFallbackStatusProvider.SetupGet(x => x.Sources).Returns(new List<string>());
        }

        /// <summary>
        /// Clean up the test
        /// </summary>
        [TestCleanup]
        public void MyTestCleanup()
        {
            CleanupTest();
        }

        #endregion

        #region Methods

        /// <summary>
        /// Scenario: When user search for documents and documents options not found.
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void GetDocumentOptionNullTest()
        {
            //Act
            var actual = _target.GetOption(null);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: When user search for documents and documents options found.
        /// Expectation: Result should not be null
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void GetDocumentOptionTest()
        {
            //Arrange
            var documentOptionRequest = DocumentOptionRequest;
            _mockFallbackStatusProvider.Setup(s => s.GetLawBrowserSources()).Returns(new List<string> { "Rechtspraak.nl" });
            _mockAccessCodeFilterProvider.Setup(x => x.GetFilterByUser(documentOptionRequest.UserId, documentOptionRequest.CompanyId)).Returns("_FREE");
            MockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(ResultSourceInformationTestData);
            _mockCompanyRepository.Setup(x => x.GetKluwerStatus(documentOptionRequest.CompanyId)).Returns(true);
            _mockDigibiebExternalBookmarkRepository.Setup(x => x.GetBookmarkCount(It.IsAny<int>(), It.IsAny<int>())).Returns(5);
            _mockDossierRepository.Setup(x => x.GetDocumentsAddedInDossier(It.IsAny<int>(), It.IsAny<ICollection<string>>())).Returns(DocumentsAddedInDossier);
            var data = new DocumentOptionRequestMetadata { IsSourcePreview = true };
            data.Sources.Add("Huurrechtmemo 2018/2019 - druk: 1 - 2018");
            documentOptionRequest.DocumentOptionRequestMetadata.Add(data);
            documentOptionRequest.DocumentOptionRequestMetadata.Add(new DocumentOptionRequestMetadata
            {
                IsEcliGroup = true,
                GroupValue = "ECLI#ECLI:NL:GHARL:2019:9861"
            });
            documentOptionRequest.DocumentOptionRequestMetadata.Add(new DocumentOptionRequestMetadata
            {
                IsEcliGroup = true,
                GroupValue = "ECLI#ECLI:NL:GHARL:2019:9862",
                PrimaryDocumentId = "123456"
            });

            //Act
            var actual = _target.GetOption(documentOptionRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(9, actual.DocumentOptionResponseMetadata.Count);
            Assert.AreEqual("19387950", actual.DocumentOptionResponseMetadata.ElementAt(0).DocumentId);
            Assert.AreEqual("documents/19387950", actual.DocumentOptionResponseMetadata.ElementAt(0).PermalinkUrl);
            Assert.AreEqual("documents/19387950?srcfrm=bs&fb=0", actual.DocumentOptionResponseMetadata.ElementAt(0).WithoutFallbackUrl);
            Assert.AreEqual("documents/19387950?srcfrm=bs&hl=0", actual.DocumentOptionResponseMetadata.ElementAt(0).WithoutHighlightingUrl);
            Assert.AreEqual(true, string.Equals("Aansprakelijkheid in belastingzaken", actual.DocumentOptionResponseMetadata.Where(s => s.ShowInOriginalSource).Select(s => s.Source).FirstOrDefault()));
            Assert.AreEqual(true, actual.DocumentOptionResponseMetadata.ElementAt(0).IsDocument);
            Assert.IsNotNull(actual.DocumentOptionResponseMetadata.ElementAt(3).Source);
            Assert.AreEqual("Aansprakelijkheid in belastingzaken", actual.DocumentOptionResponseMetadata.ElementAt(3).Source);
            Assert.AreEqual(true, actual.DocumentOptionResponseMetadata.ElementAt(3).IsSource);
            Assert.IsNotNull(actual.DocumentOptionResponseMetadata.ElementAt(4).Source);
            Assert.AreEqual("Beroep in cassatie", actual.DocumentOptionResponseMetadata.ElementAt(4).Source);
            Assert.AreEqual(true, actual.DocumentOptionResponseMetadata.ElementAt(4).IsSource);
            Assert.IsNotNull(actual.DocumentOptionResponseMetadata.ElementAt(5).Source);
            Assert.AreEqual("Civiel appel", actual.DocumentOptionResponseMetadata.ElementAt(5).Source);
            Assert.AreEqual(true, actual.DocumentOptionResponseMetadata.ElementAt(5).IsSource);
            Assert.IsNotNull(actual.DocumentOptionResponseMetadata.ElementAt(6).Source);
            Assert.AreEqual("Huurrechtmemo 2018/2019 - druk: 1 - 2018", actual.DocumentOptionResponseMetadata.ElementAt(6).Source);
            Assert.AreEqual(true, actual.DocumentOptionResponseMetadata.ElementAt(6).IsSource);
            Assert.AreEqual(true, actual.DocumentOptionResponseMetadata.ElementAt(6).HasBookmark);
            Assert.AreEqual("search?q=*&fq=Search2_FC%3aECLI%23ECLI%5c%3aNL%5c%3aGHARL%5c%3a2019%5c%3a9861", actual.DocumentOptionResponseMetadata.ElementAt(7).PermalinkUrl);
            Assert.AreEqual("ECLI#ECLI:NL:GHARL:2019:9861", actual.DocumentOptionResponseMetadata.ElementAt(7).GroupValue);
            Assert.AreEqual(true, actual.DocumentOptionResponseMetadata.ElementAt(7).IsEcliGroup);
            Assert.AreEqual("documents/123456", actual.DocumentOptionResponseMetadata.ElementAt(8).PermalinkUrl);
            Assert.AreEqual("ECLI#ECLI:NL:GHARL:2019:9862", actual.DocumentOptionResponseMetadata.ElementAt(8).GroupValue);
            Assert.AreEqual(true, actual.DocumentOptionResponseMetadata.ElementAt(8).IsEcliGroup);
            _mockAccessCodeFilterProvider.Verify(x => x.GetAllSubSiteFilterForDossierByUser(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<long>()), Times.Never);
        }

        /// <summary>
        /// Gets the document option test with fallback off.
        /// </summary>
        [TestMethod]
        public void GetDocumentOptionTestWithFallbackOff()
        {
            //Arrange
            _mockFallbackStatusProvider.Setup(s => s.GetLawBrowserSources()).Returns(new List<string> { "wetten.nl" });
            _mockDossierRepository.Setup(x => x.GetRelatedDossiers(It.IsAny<int>(), It.IsAny<string>())).Returns((DataSet)null);
            _mockDigibiebExternalBookmarkRepository.Setup(x => x.GetBookmarkCount(It.IsAny<int>(), It.IsAny<int>())).Returns(null);

            //Act
            var actual = _target.GetOption(DocumentOptionRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(3, actual.DocumentOptionResponseMetadata.Count);
            Assert.AreEqual(DocumentOptionRequest.DocumentOptionRequestMetadata.First().DocumentId, actual.DocumentOptionResponseMetadata.First().DocumentId);
            Assert.AreEqual(string.Concat("documents/", DocumentOptionRequest.DocumentOptionRequestMetadata.First().DocumentId), actual.DocumentOptionResponseMetadata.First().PermalinkUrl);
            Assert.IsNull(actual.DocumentOptionResponseMetadata.First().WithoutFallbackUrl);
            Assert.AreEqual(string.Concat("documents/", DocumentOptionRequest.DocumentOptionRequestMetadata.First().DocumentId, "?srcfrm=bs&hl=0"), actual.DocumentOptionResponseMetadata.First().WithoutHighlightingUrl);
            Assert.AreEqual(0, actual.DocumentOptionResponseMetadata.First().RelatedDossierCount);
            Assert.AreEqual(false, actual.DocumentOptionResponseMetadata.First().HasBookmark);
        }

        /// <summary>
        /// Scenario: When user add document to dossier and open the dossier and added document appears with options.
        /// Expectation: Result should not be null
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void GetDocumentOptionWhenAddedToDossierTest()
        {
            //Arrange
            var documentOptionRequest = DocumentOptionRequest;
            documentOptionRequest.DossierId = 4542;
            _mockFallbackStatusProvider.Setup(s => s.GetLawBrowserSources()).Returns(new List<string> { "Rechtspraak.nl" });
            _mockAccessCodeFilterProvider.Setup(x => x.GetAllSubSiteFilterForDossierByUser(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<long>())).Returns("_FREE");
            MockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(ResultSourceInformationTestData);
            _mockCompanyRepository.Setup(x => x.GetKluwerStatus(documentOptionRequest.CompanyId)).Returns(true);
            _mockDossierRepository.Setup(x => x.GetDocumentsAddedInDossier(It.IsAny<int>(), It.IsAny<ICollection<string>>())).Returns(DocumentsAddedInDossier);

            //Act
            var actual = _target.GetOption(documentOptionRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(7, actual.DocumentOptionResponseMetadata.Count);
            Assert.AreEqual(documentOptionRequest.DocumentOptionRequestMetadata.First().DocumentId, actual.DocumentOptionResponseMetadata.First().DocumentId);
            Assert.AreEqual(string.Concat("documents/", documentOptionRequest.DocumentOptionRequestMetadata.First().DocumentId), actual.DocumentOptionResponseMetadata.First().PermalinkUrl);
            Assert.AreEqual(string.Concat("documents/", documentOptionRequest.DocumentOptionRequestMetadata.First().DocumentId, "?srcfrm=bs&fb=0"), actual.DocumentOptionResponseMetadata.First().WithoutFallbackUrl);
            Assert.AreEqual(string.Concat("documents/", documentOptionRequest.DocumentOptionRequestMetadata.First().DocumentId, "?srcfrm=bs&hl=0"), actual.DocumentOptionResponseMetadata.First().WithoutHighlightingUrl);
            Assert.AreEqual(true, string.Equals("Aansprakelijkheid in belastingzaken", actual.DocumentOptionResponseMetadata.Where(s => s.ShowInOriginalSource).Select(s => s.Source).FirstOrDefault()));
            Assert.IsNotNull(actual.DocumentOptionResponseMetadata.ElementAt(3).Source);
            Assert.AreEqual("Aansprakelijkheid in belastingzaken", actual.DocumentOptionResponseMetadata.ElementAt(3).Source);
            Assert.IsNotNull(actual.DocumentOptionResponseMetadata.ElementAt(4).Source);
            Assert.AreEqual("Beroep in cassatie", actual.DocumentOptionResponseMetadata.ElementAt(4).Source);
            Assert.IsNotNull(actual.DocumentOptionResponseMetadata.ElementAt(5).Source);
            Assert.AreEqual("Civiel appel", actual.DocumentOptionResponseMetadata.ElementAt(5).Source);
            _mockAccessCodeFilterProvider.Verify(x => x.GetFilterByUser(It.IsAny<int>(), It.IsAny<int>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test to get document option when there are some documents of library catalog and request made from basic search result page.
        /// Expectation: Result should match the expectation.
        /// </summary>
        [TestMethod]
        public void GetDocumentOptionWithLibraryCatalogDocumentRequestedFromSearchResultPageTest()
        {
            //Arrange
            var documentOptionRequest = new DocumentOptionRequest { UserId = 114907, CompanyId = 729, SearchType = SearchType.Basic };
            documentOptionRequest.DocumentOptionRequestMetadata.AddRange(new List<DocumentOptionRequestMetadata>
            {
                new DocumentOptionRequestMetadata{DocumentId = "2001", IsDocument = true},
                new DocumentOptionRequestMetadata{DocumentId = "2002", IsLibraryCatalog = true, IsDocument = true},
                new DocumentOptionRequestMetadata{DocumentId = "2003", IsDocument = true},
                new DocumentOptionRequestMetadata{DocumentId = "2004", IsLibraryCatalog = true, IsDocument = true}
            });
            _mockFallbackStatusProvider.Setup(x => x.GetLawBrowserSources()).Verifiable();
            _mockDossierRepository.Setup(x => x.GetDocumentsAddedInDossier(It.IsAny<int>(), It.IsAny<ICollection<string>>())).Verifiable();
            _mockLibraryCatalogProvider.Setup(x => x.GetDocumentAssociatedCatalogIds(It.IsAny<ICollection<string>>(), It.IsAny<int>())).Verifiable();

            //Act
            var actual = _target.GetOption(documentOptionRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(4, actual.DocumentOptionResponseMetadata.Count);
            Assert.IsTrue(actual.DocumentOptionResponseMetadata.All(x => !string.IsNullOrWhiteSpace(x.PermalinkUrl)));
            _mockFallbackStatusProvider.Verify(x => x.GetLawBrowserSources(), Times.Once);
            _mockDossierRepository.Verify(x => x.GetDocumentsAddedInDossier(It.IsAny<int>(), It.IsAny<ICollection<string>>()), Times.Exactly(1));
            _mockLibraryCatalogProvider.Verify(x => x.GetDocumentAssociatedCatalogIds(It.IsAny<ICollection<string>>(), It.IsAny<int>()), Times.Never());
        }

        /// <summary>
        /// Scenario: Test to get document option when there are documents of library catalog and request made from basic search result page.
        /// Expectation: Result should match the expectation.
        /// </summary>
        [TestMethod]
        public void GetDocumentOptionWithAllLibraryCatalogDocumentRequestedFromSearchResultPageTest()
        {
            //Arrange
            var documentOptionRequest = new DocumentOptionRequest {UserId = 114907, CompanyId = 729, SearchType = SearchType.Basic};
            documentOptionRequest.DocumentOptionRequestMetadata.AddRange(new List<DocumentOptionRequestMetadata>
            {
                new DocumentOptionRequestMetadata{DocumentId = "1001", IsLibraryCatalog = true, IsDocument = true},
                new DocumentOptionRequestMetadata{DocumentId = "1002", IsLibraryCatalog = true, IsDocument = true},
                new DocumentOptionRequestMetadata{DocumentId = "1003", IsLibraryCatalog = true, IsDocument = true},
                new DocumentOptionRequestMetadata{DocumentId = "1004", IsLibraryCatalog = true, IsDocument = true}
            });
            _mockFallbackStatusProvider.Setup(x => x.GetLawBrowserSources()).Verifiable();
            _mockDossierRepository.Setup(x => x.GetRelatedDossiers(It.IsAny<int>(), It.IsAny<string>())).Verifiable();
            _mockDossierRepository.Setup(x => x.GetDocumentsAddedInDossier(It.IsAny<int>(), It.IsAny<ICollection<string>>())).Returns(DocumentsAddedInDossier);
            _mockLibraryCatalogProvider.Setup(x => x.GetDocumentAssociatedCatalogIds(It.IsAny<ICollection<string>>(), It.IsAny<int>())).Verifiable();

            //Act
            var actual = _target.GetOption(documentOptionRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(4, actual.DocumentOptionResponseMetadata.Count);
            Assert.IsTrue(actual.DocumentOptionResponseMetadata.All(x=> !string.IsNullOrWhiteSpace(x.PermalinkUrl)));
            _mockFallbackStatusProvider.Verify(x => x.GetLawBrowserSources(), Times.Never());
            _mockDossierRepository.Verify(x => x.GetDocumentsAddedInDossier(It.IsAny<int>(), It.IsAny<ICollection<string>>()), Times.Exactly(1));
            _mockLibraryCatalogProvider.Verify(x => x.GetDocumentAssociatedCatalogIds(It.IsAny<ICollection<string>>(), It.IsAny<int>()), Times.Never());
        }

        /// <summary>
        /// Scenario: Test to get document option when request made from library catalog search result page.
        /// Expectation: Result should match the expectation.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void GetDocumentOptionFromLibraryCatalogSearchResultPageTest()
        {
            //Arrange
            var documentOptionRequest = new DocumentOptionRequest { UserId = 114907, CompanyId = 729, SearchType = SearchType.LibraryCatalogs };
            documentOptionRequest.DocumentOptionRequestMetadata.AddRange(new List<DocumentOptionRequestMetadata>
            {
                new DocumentOptionRequestMetadata{DocumentId = "3002", IsLibraryCatalog = true, IsDocument = true},
                new DocumentOptionRequestMetadata{DocumentId = "3004", IsLibraryCatalog = true, IsDocument = true},
                new DocumentOptionRequestMetadata{DocumentId = "3005", IsLibraryCatalog = true, IsDocument = true}
            });
            _mockFallbackStatusProvider.Setup(x => x.GetLawBrowserSources()).Verifiable();
            _mockDossierRepository.Setup(x => x.GetDocumentsAddedInDossier(It.IsAny<int>(), It.IsAny<ICollection<string>>())).Returns(DocumentsAddedInDossier);
            _mockLibraryCatalogProvider.Setup(x => x.GetDocumentAssociatedCatalogIds(It.IsAny<ICollection<string>>(), It.IsAny<int>())).Returns(new Dictionary<string, long> {{"3002", 112256}, {"3005", 112285}});
            _mockAppUserRepository.Setup(x => x.GetCompanyId(It.IsAny<int>())).Returns(729);

            //Act
            var actual = _target.GetOption(documentOptionRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(SearchType.LibraryCatalogs, documentOptionRequest.SearchType);
            Assert.IsTrue(documentOptionRequest.DocumentOptionRequestMetadata.All(x => x.IsLibraryCatalog));
            Assert.AreEqual(3, actual.DocumentOptionResponseMetadata.Count);
            Assert.IsTrue(actual.DocumentOptionResponseMetadata.All(x => !string.IsNullOrWhiteSpace(x.PermalinkUrl)));
            Assert.AreEqual(112256, actual.DocumentOptionResponseMetadata.ElementAt(0).LibraryCatalogId);
            Assert.IsNull(actual.DocumentOptionResponseMetadata.ElementAt(1).LibraryCatalogId);
            Assert.AreEqual(112285, actual.DocumentOptionResponseMetadata.ElementAt(2).LibraryCatalogId);
            _mockFallbackStatusProvider.Verify(x => x.GetLawBrowserSources(), Times.Never());
            _mockDossierRepository.Verify(x => x.GetDocumentsAddedInDossier(It.IsAny<int>(), It.IsAny<ICollection<string>>()), Times.Exactly(1));
            _mockLibraryCatalogProvider.Verify(x => x.GetDocumentAssociatedCatalogIds(It.IsAny<ICollection<string>>(), It.IsAny<int>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test to get document options which display on internal content search result page.
        /// Expectation: Result should match the expectation.
        /// </summary>
        [TestMethod]
        public void GetDocumentOptionFromInternalContentResultPageTest()
        {
            //Arrange
            var documentOptionRequest = new DocumentOptionRequest { UserId = 114907, CompanyId = 729, SearchType = SearchType.InternalContents };
            documentOptionRequest.DocumentOptionRequestMetadata.AddRange(new List<DocumentOptionRequestMetadata>
            {
                new DocumentOptionRequestMetadata{DocumentId = "2001", IsDocument = true},
                new DocumentOptionRequestMetadata{DocumentId = "2003", IsDocument = true}
            });
            _mockInternalContentRepository.Setup(x => x.GetInternalContentIds(It.IsAny<ICollection<string>>(), It.IsAny<int>())).Returns(new Dictionary<string, long> { { "2001", 1 }, { "2003", 2 } });
            _mockAppUserRepository.Setup(x => x.GetCompanyId(It.IsAny<int>())).Returns(729);

            //Act
            var actual = _target.GetOption(documentOptionRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(2, actual.DocumentOptionResponseMetadata.Count);
            Assert.IsTrue(actual.DocumentOptionResponseMetadata.All(x => !string.IsNullOrWhiteSpace(x.PermalinkUrl)));
            Assert.IsTrue(actual.DocumentOptionResponseMetadata.All(x => x.InternalContentId > 0));
        }

        #endregion

        #region TestData

        /// <summary>
        /// Gets the document option request.
        /// </summary>
        /// <value>
        /// The document option request.
        /// </value>
        private static DocumentOptionRequest DocumentOptionRequest
        {
            get
            {
                var documentOptionRequest = new DocumentOptionRequest { SearchType = "bs", UserId = 1, CompanyId = 1 };

                var objDocumentOptionRequestMetadata = new DocumentOptionRequestMetadata { DocumentId = "19387950", IsSourcePreview = false, IsDocument = true };
                objDocumentOptionRequestMetadata.Sources.Add("Rechtspraak.nl");
                documentOptionRequest.DocumentOptionRequestMetadata.Add(objDocumentOptionRequestMetadata);

                objDocumentOptionRequestMetadata = new DocumentOptionRequestMetadata { DocumentId = "19393067", IsSourcePreview = false, IsDocument = true };
                objDocumentOptionRequestMetadata.Sources.Add("Rechtspraak.nl");
                documentOptionRequest.DocumentOptionRequestMetadata.Add(objDocumentOptionRequestMetadata);

                objDocumentOptionRequestMetadata = new DocumentOptionRequestMetadata { DocumentId = "19393069", IsSourcePreview = false, IsDocument = true };
                objDocumentOptionRequestMetadata.Sources.Add("Rechtspraak.nl");
                documentOptionRequest.DocumentOptionRequestMetadata.Add(objDocumentOptionRequestMetadata);

                objDocumentOptionRequestMetadata = new DocumentOptionRequestMetadata { DocumentId = null, IsSourcePreview = true };
                objDocumentOptionRequestMetadata.Sources.Add("Aansprakelijkheid in belastingzaken");
                documentOptionRequest.DocumentOptionRequestMetadata.Add(objDocumentOptionRequestMetadata);

                objDocumentOptionRequestMetadata = new DocumentOptionRequestMetadata { DocumentId = null, IsSourcePreview = true };
                objDocumentOptionRequestMetadata.Sources.Add("Beroep in cassatie");
                documentOptionRequest.DocumentOptionRequestMetadata.Add(objDocumentOptionRequestMetadata);

                objDocumentOptionRequestMetadata = new DocumentOptionRequestMetadata { DocumentId = null, IsSourcePreview = true };
                objDocumentOptionRequestMetadata.Sources.Add("Civiel appel");
                documentOptionRequest.DocumentOptionRequestMetadata.Add(objDocumentOptionRequestMetadata);

                return documentOptionRequest;
            }
        }

        /// <summary>
        /// Results the source identifier test data.
        /// </summary>
        /// <returns>
        /// Returns Solr result
        /// </returns>
        public static SolrResult ResultSourceInformationTestData()
        {
            return new SolrResult
            {
                NumberFound = 3,
                Documents = new List<SolrDocument>
                        {
                            new SolrDocument
                                {
                                    Fields = new List<DocumentField>
                                        {
                                            new DocumentField(SearchIndex.Source, new []{"Aansprakelijkheid in belastingzaken"}),
                                            new DocumentField(SearchIndex.Publisher, "Kluwer"),
                                            new DocumentField(SearchIndex.SourceType, "BOOK_KIOSK"),
                                            new DocumentField(SearchIndex.Id, "120015")
                                        }
                                },
                            new SolrDocument
                                {
                                    Fields = new List<DocumentField>
                                        {
                                            new DocumentField(SearchIndex.Source, new []{"Beroep in cassatie"}),
                                            new DocumentField(SearchIndex.Publisher, "Kluwer"),
                                            new DocumentField(SearchIndex.SourceType, "BOOK_KIOSK"),
                                            new DocumentField(SearchIndex.Id, "541150")
                                        }
                                },
                            new SolrDocument
                                {
                                    Fields = new List<DocumentField>
                                        {
                                            new DocumentField(SearchIndex.Source, new []{"Civiel appel"}),
                                            new DocumentField(SearchIndex.Publisher, "Kluwer"),
                                            new DocumentField(SearchIndex.SourceType, "BOOK_KIOSK"),
                                            new DocumentField(SearchIndex.Id, "652015")
                                        }
                                },
                            new SolrDocument
                                {
                                    Fields = new List<DocumentField>
                                        {
                                            new DocumentField(SearchIndex.Source, new []{"Huurrechtmemo 2018/2019 - druk: 1 - 2018"}),
                                            new DocumentField(SearchIndex.Publisher, "Kluwer"),
                                            new DocumentField(SearchIndex.SourceType, "DIGIBIEB"),
                                            new DocumentField(SearchIndex.Id, "21761256")
                                        }
                                }
                        }
            };
        }

        /// <summary>
        /// Gets the documents added in dossier.
        /// </summary>
        /// <value>
        /// The documents added in dossier.
        /// </value>
        private static DataSet DocumentsAddedInDossier
        {
            get
            {
                var relatedDossier = new DataSet("DocumentsAddedInDossier") { Locale = CultureInfo.InvariantCulture };
                using (var dossier = new DataTable("Dossier"))
                {
                    dossier.Locale = CultureInfo.InvariantCulture;
                    dossier.Columns.Add("DocumentID", typeof(string));
                    var row = dossier.NewRow();
                    row["DocumentID"] = "3005";
                    dossier.Rows.Add(row);
                    row = dossier.NewRow();
                    row["DocumentID"] = "3004";
                    dossier.Rows.Add(row);
                    relatedDossier.Tables.Add(dossier);
                }
                return relatedDossier;
            }
        }

        #endregion
    }
}