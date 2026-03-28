using LI.BusinessLayer.AccessCode;
using LI.BusinessLayer.Awareness;
using LI.BusinessLayer.Dossier;
using LI.BusinessLayer.Search;
using LI.BusinessLayer.Search.Data;
using LI.BusinessLayer.Search.Dossier;
using LI.BusinessLayer.Search.TextSearch;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.Search;
using LI.Core.Common.Enums;
using LI.Core.Solr.Data;
using LI.Core.Solr.Field;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Company;
using LI.Data.Repository.Document;
using LI.Data.Repository.Dossier;
using LI.Data.Repository.PersonalHomepage;
using LI.Data.Repository.PersonalHomepageTemplate;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.Dossier;
using LI.Model.BusinessModel.SearchV2;
using LI.SolrClient.Query;
using LI.SolrClient.Results;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using DossierDocument = LI.BusinessLayer.Search.Data.DossierDocument;

namespace LI.BusinessLayer.Test.Dossier
{
    /// <summary>
    /// Sub dossier 
    /// </summary>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
    [TestClass]
    public class SubDossierInformationProviderTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private ISubDossierInformationProvider _target;

        /// <summary>
        /// The mock text searcher
        /// </summary>
        private Mock<ITextSearcher> _mockTextSearcher;

        /// <summary>
        /// The mock document searcher
        /// </summary>
        private Mock<IDocumentSearcher> _mockDocumentSearcher;

        /// <summary>
        /// The mock dossier information provider
        /// </summary>
        private Mock<IDossierInformationProvider> _mockDossierInformationProvider;

        /// <summary>
        /// The dossier permalink
        /// </summary>
        private Mock<IDossierPermalink> _mockDossierPermalink;

        /// <summary>
        /// The dossier authorization
        /// </summary>
        private Mock<IDossierAuthorization> _mockDossierAuthorization;

        /// <summary>
        /// The alert provider
        /// </summary>
        private Mock<IAlertProvider> _mockAlertProvider;

        /// <summary>
        /// The alert search information parser
        /// </summary>
        private Mock<IAlertSearchInformationParser> _mockAlertSearchInformationParser;

        /// <summary>
        /// The mock sub dossier unit of work
        /// </summary>
        private Mock<IDossierRepository> _mockDossierRepository;

        /// <summary>
        /// The mock dossier document repository
        /// </summary>
        private Mock<IDossierDocRepository> _mockDossierDocRepository;

        /// <summary>
        /// The mock dossier header repository
        /// </summary>
        private Mock<IDossierHeaderRepository> _mockDossierHeaderRepository;

        /// <summary>
        /// The mock dossier header alert mapping repository
        /// </summary>
        private Mock<IDossierHeaderAlertMappingRepository> _mockDossierHeaderAlertMappingRepository;

        /// <summary>
        /// The mock homepage dossier repository
        /// </summary>
        private Mock<IHomepageDossierRepository> _mockHomepageDossierRepository;

        /// <summary>
        /// The mock homepage template dossier repository
        /// </summary>
        private Mock<IHomepageTemplateDossierRepository> _mockHomepageTemplateDossierRepository;

        /// <summary>
        /// The mock dossier note repository
        /// </summary>
        private Mock<IDossierNoteRepository> _mockDossierNoteRepository;

        /// <summary>
        /// The mock dossier document tag repository
        /// </summary>
        private Mock<IDossierDocTagRepository> _mockDossierDocTagRepository;

        /// <summary>
        /// The mock application user repository
        /// </summary>
        private Mock<IAppUserRepository> _mockAppUserRepository;

        /// <summary>
        /// The mock sub dossier unit of work
        /// </summary>
        private ISubDossierUnitOfWork _subDossierUnitOfWork;

        /// <summary>
        /// The dossier tag navigation provider
        /// </summary>
        private Mock<IDossierTagNavigationProvider> _mockDossierTagNavigationProvider;

        /// <summary>
        /// The mock access code filter provider
        /// </summary>
        private Mock<IAccessCodeFilterProvider> _mockAccessCodeFilterProvider;

        /// <summary>
        /// The mock company repository
        /// </summary>
        private Mock<ICompanyRepository> _mockCompanyRepository;

        /// <summary>
        /// The mock solr index searcher
        /// </summary>
        private Mock<ISolrIndexSearcher> _mockSolrIndexSearcher;

        /// <summary>
        /// The mock navigation request processor
        /// </summary>
        private Mock<INavigationRequestProcessor> _mockNavigationRequestProcessor;

        /// <summary>
        /// The mock document annotation repository
        /// </summary>
        private Mock<IDocumentAnnotationRepository> _mockDocumentAnnotationRepository;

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
            _mockTextSearcher = new Mock<ITextSearcher>();
            _mockDocumentSearcher = new Mock<IDocumentSearcher>();
            _mockDossierInformationProvider = new Mock<IDossierInformationProvider>();
            _mockDossierPermalink = new Mock<IDossierPermalink>();
            _mockDossierAuthorization = new Mock<IDossierAuthorization>();
            _mockAlertProvider = new Mock<IAlertProvider>();
            _mockAlertSearchInformationParser = new Mock<IAlertSearchInformationParser>();
            _mockDossierRepository = new Mock<IDossierRepository>();
            _mockDossierDocRepository = new Mock<IDossierDocRepository>();
            _mockDossierHeaderAlertMappingRepository = new Mock<IDossierHeaderAlertMappingRepository>();
            _mockDossierHeaderRepository = new Mock<IDossierHeaderRepository>();
            _mockHomepageDossierRepository = new Mock<IHomepageDossierRepository>();
            _mockHomepageTemplateDossierRepository = new Mock<IHomepageTemplateDossierRepository>();
            _mockDossierNoteRepository = new Mock<IDossierNoteRepository>();
            _mockDossierDocTagRepository = new Mock<IDossierDocTagRepository>();
            _mockAppUserRepository = new Mock<IAppUserRepository>();
            _mockDossierTagNavigationProvider = new Mock<IDossierTagNavigationProvider>();
            _mockAccessCodeFilterProvider = new Mock<IAccessCodeFilterProvider>();
            _mockCompanyRepository = new Mock<ICompanyRepository>();
            _mockSolrIndexSearcher = new Mock<ISolrIndexSearcher>();
            _mockNavigationRequestProcessor = new Mock<INavigationRequestProcessor>();
            _mockDocumentAnnotationRepository = new Mock<IDocumentAnnotationRepository>();
            _subDossierUnitOfWork = new SubDossierUnitOfWork(_mockDossierRepository.Object, _mockDossierDocRepository.Object, _mockDossierHeaderRepository.Object, _mockDossierHeaderAlertMappingRepository.Object, _mockHomepageDossierRepository.Object, _mockHomepageTemplateDossierRepository.Object, _mockDossierNoteRepository.Object, _mockDossierDocTagRepository.Object, _mockAppUserRepository.Object, _mockDocumentAnnotationRepository.Object);
            _target = new SubDossierInformationProvider("LI", _mockTextSearcher.Object, _mockDocumentSearcher.Object, _mockDossierInformationProvider.Object, _mockDossierPermalink.Object, _mockDossierAuthorization.Object, _mockAlertProvider.Object, _mockAlertSearchInformationParser.Object, _subDossierUnitOfWork, _mockDossierTagNavigationProvider.Object, _mockAccessCodeFilterProvider.Object, _mockCompanyRepository.Object, _mockSolrIndexSearcher.Object, _mockNavigationRequestProcessor.Object)
            {
                UiCultureCode = CultureCode.DutchNetherlands
            };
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
        /// Gets the sub dossier preview test.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void GetSubDossierPreviewTest()
        {
            //Assert
            var requestData = new SubDossierPreviewRequest
            {
                UserId = 114754,
                SubDossierDocumentId = 1,
                SearchText = "dossier"
            };
            requestData.Filters.Add("Rechtspraak");
            var userName = "abc";
            _mockDossierRepository.Setup(x => x.GetSubDossierData(It.IsAny<long>())).Returns(SubDossierData);
            _mockDossierAuthorization.Setup(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<ICollection<long>>(), It.IsAny<DossierAuthorizationMode>())).Returns(true);
            _mockDossierPermalink.Setup(x => x.GetSubDossierPermalink(It.IsAny<long>(), It.IsAny<long>()));
            _mockDossierHeaderAlertMappingRepository.Setup(x => x.GetDossierAlertMappingDetail(It.IsAny<long>(), It.IsAny<long>())).Returns(DossierHeaderAlertMappingDetails);
            _mockAlertProvider.Setup(x => x.GetAlerts(It.IsAny<ICollection<int>>())).Returns(ProcessAlerts);
            _mockAlertSearchInformationParser.Setup(x => x.Parse(It.IsAny<string>(), It.IsAny<string>())).Returns(AlertSearchInformation);
            _mockAppUserRepository.Setup(x => x.GetUserName(It.IsAny<int>())).Returns(userName);
            _mockAlertProvider.Setup(x => x.SetAlertDetails(It.IsAny<string>(), It.IsAny<IDictionary<string, ICollection<string>>>(), It.IsAny<string>()));
            _mockSolrIndexSearcher.Setup(x => x.FilterQueries).Returns(new List<ISolrQuery>());
            _mockDossierTagNavigationProvider.Setup(x => x.ParseTagsSelectionFilter(It.IsAny<ICollection<string>>())).Returns(new TagSelection
            {
                IncludedTags = { new List<long> { 789 }, new List<long> { 741 } },
                ExcludedTags = { 781 }
            });
            _mockNavigationRequestProcessor.Setup(x => x.Navigations).Returns(new List<string>());
            _mockDossierHeaderRepository.Setup(x => x.GetNextSubDossierId(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<int>(), It.IsAny<int>())).Returns(112);
            _mockDossierHeaderRepository.Setup(x => x.GetMaxSortingPriority(It.IsAny<long>(), It.IsAny<long>())).Returns(MaxSortingPriority);
            _mockCompanyRepository.Setup(x => x.GetCompanyId(It.IsAny<int>())).Returns(1);
            _mockDossierHeaderRepository.Setup(x => x.GetDocumentsByDossier(It.IsAny<long>(), It.IsAny<ICollection<long>>(), It.IsAny<ICollection<ICollection<long>>>(), It.IsAny<int>(), It.IsAny<int?>(), It.IsAny<int?>(), It.IsAny<ICollection<string>>())).Returns(DossierDocument);
            _mockSolrIndexSearcher.Setup(x => x.Execute()).Returns(DocumentSolrResult);
            _mockAccessCodeFilterProvider.Setup(x => x.GetExcludedSourcesSolrFilter()).Returns("Nj source");
            _mockNavigationRequestProcessor.Setup(x => x.Filters).Returns(new List<ISolrQuery>());
            _mockDossierHeaderRepository.Setup(x => x.GetSubDossierCount(It.IsAny<long>(), It.IsAny<int>(), It.IsAny<int?>())).Returns(1);

            //Act
            var actual = _target.GetSubDossierPreview(requestData);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual.Status);
            Assert.AreEqual(1, actual.DossierId);
            Assert.AreEqual(2, actual.SubDossierId);
            Assert.AreEqual(3, actual.SubDossierDocumentCount);
            Assert.AreEqual(3, actual.SubDossierNoteCount);
            Assert.AreEqual(3, actual.SubDossierSourceCount);
            Assert.AreEqual(3, actual.SubDossierCatalogCount);
            Assert.AreEqual(1, actual.SubDossierCount);
        }

        /// <summary>
        /// Gets the sub dossier preview no authorization test.
        /// </summary>
        [TestMethod]
        public void GetSubDossierPreviewNoAuthorizationTest()
        {
            //Assert
            var requestData = new SubDossierPreviewRequest
            {
                UserId = 114754,
                SubDossierDocumentId = 1
            };
            _mockDossierRepository.Setup(x => x.GetSubDossierData(It.IsAny<long>())).Returns(SubDossierData);
            _mockDossierAuthorization.Setup(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<ICollection<long>>(), It.IsAny<DossierAuthorizationMode>())).Returns(false);

            //Act
            var actual = _target.GetSubDossierPreview(requestData);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.NoAccess, actual.Status);
        }

        /// <summary>
        /// Scenario: Test "GetSubDossierName" method when user has access on dossier
        /// Expectation: It should return sub dossier name.
        /// </summary>
        [TestMethod]
        public void GetSubDossierNameTest()
        {
            //Arrange
            const long subDossierId = 1;
            const long dossierId = 1;
            const int userId = 1;
            const string subDossierName = "Sub dossier test";
            _mockDossierAuthorization.Setup(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<ICollection<long>>(), It.IsAny<DossierAuthorizationMode>())).Returns(true);
            _mockDossierHeaderRepository.Setup(x => x.GetSubDossierName(It.IsAny<long>())).Returns(subDossierName);

            //Act
            var actual = _target.GetSubDossierName(subDossierId, dossierId, userId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(subDossierName, actual);
        }

        /// <summary>
        /// Scenario: Test "GetSubDossierName" method when no access on dossier
        /// Expectation: It should return "NO_ACCESS".
        /// </summary>
        [TestMethod]
        public void GetSubDossierNameWithNoAccessTest()
        {
            //Arrange
            const long subDossierId = 1;
            const long dossierId = 1;
            const int userId = 1;
            _mockDossierAuthorization.Setup(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<ICollection<long>>(), It.IsAny<DossierAuthorizationMode>())).Returns(false);

            //Act
            var actual = _target.GetSubDossierName(subDossierId, dossierId, userId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.NoAccess, actual);
        }

        /// <summary>
        /// Scenario: When sub title of the dossier show count of document and sub dossier in it but passes null or zero dossier id or zero sub dossier id.
        /// Expectation: Returns null if request data is null.
        /// </summary>
        [TestMethod]
        public void GetSubDossierDocumentCountNullTest()
        {
            //Act
            var actual = _target.GetSubDossierDocumentCount(null);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: When sub title of the dossier show count of document and sub dossier in it.
        /// Expectation: Result should not be null and return total number of pending notes, documents and sub dossiers.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void GetSubDossierDocumentCountTest()
        {
            //Assert
            var searchRequest = new SearchRequest
            {
                UserId = 114754,
                DossierId = 114754,
                SubDossierId = 145452,
                SearchText = "recht"
            };
            searchRequest.Filters.Add("notes");
            const int totalPendingNotes = 10;
            _mockDossierRepository.Setup(x => x.GetSubDossierData(It.IsAny<long>())).Returns(SubDossierData);
            _mockDossierNoteRepository.Setup(x => x.GetPendingDocumentCount(It.IsAny<long>(), It.IsAny<int>(), It.IsAny<int?>(), It.IsAny<int?>())).Returns(totalPendingNotes);
            _mockDossierTagNavigationProvider.Setup(x => x.ParseTagsSelectionFilter(It.IsAny<ICollection<string>>())).Returns(new TagSelection
            {
                IncludedTags = { new List<long> { 789, 741 } },
                ExcludedTags = { 781 }
            });
            _mockNavigationRequestProcessor.Setup(x => x.Navigations).Returns(new List<string>());
            _mockDossierHeaderRepository.Setup(x => x.GetNextSubDossierId(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<int>(), It.IsAny<int>())).Returns(1);
            _mockDossierHeaderRepository.Setup(x => x.GetMaxSortingPriority(It.IsAny<long>(), It.IsAny<long>())).Returns(MaxSortingPriority);
            _mockSolrIndexSearcher.Setup(x => x.FilterQueries).Returns(new List<ISolrQuery>());
            _mockCompanyRepository.Setup(x => x.GetCompanyId(It.IsAny<int>())).Returns(1);
            _mockDossierHeaderRepository.Setup(x => x.GetDocumentsByDossier(It.IsAny<long>(), It.IsAny<ICollection<long>>(), It.IsAny<ICollection<ICollection<long>>>(), It.IsAny<int>(), It.IsAny<int?>(), It.IsAny<int?>(), It.IsAny<ICollection<string>>())).Returns(DossierDocument);
            _mockSolrIndexSearcher.Setup(x => x.Execute()).Returns(DocumentSolrResult);
            _mockAccessCodeFilterProvider.Setup(x => x.GetExcludedSourcesSolrFilter()).Returns("Nj source");
            _mockNavigationRequestProcessor.Setup(x => x.Filters).Returns(new List<ISolrQuery>());
            _mockDossierHeaderRepository.Setup(x => x.GetSubDossierCount(It.IsAny<long>(), It.IsAny<int>(), It.IsAny<int?>())).Returns(1);

            //Act
            var actual = _target.GetSubDossierDocumentCount(searchRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(22, actual.DocumentCount);
            Assert.AreEqual(1, actual.SubDossierCount);
            Assert.AreEqual(ResponseStatus.Success, actual.Status);
        }

        /// <summary>
        /// Scenario: When sub title of the dossier show count of document and sub dossier in it.
        /// Expectation: Result should not be null and return total number of pending notes, documents and sub dossiers.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void GetSubDossierDocumentCountWithNoSubDossierTest()
        {
            //Assert
            var searchRequest = new SearchRequest
            {
                UserId = 114754,
                DossierId = 114754,
                SubDossierId = 145452,
                SearchText = "recht"
            };
            searchRequest.Filters.Add("notes");
            const int totalPendingNotes = 10;
            _mockDossierRepository.Setup(x => x.GetSubDossierData(It.IsAny<long>())).Returns(SubDossierData);
            _mockDossierNoteRepository.Setup(x => x.GetPendingDocumentCount(It.IsAny<long>(), It.IsAny<int>(), It.IsAny<int?>(), It.IsAny<int?>())).Returns(totalPendingNotes);
            _mockDossierTagNavigationProvider.Setup(x => x.ParseTagsSelectionFilter(It.IsAny<ICollection<string>>())).Returns(new TagSelection
            {
                IncludedTags = { new List<long> { 789, 741 } },
                ExcludedTags = { 781 }
            });
            _mockNavigationRequestProcessor.Setup(x => x.Navigations).Returns(new List<string>());
            _mockDossierHeaderRepository.Setup(x => x.GetNextSubDossierId(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<int>(), It.IsAny<int>())).Returns(1);
            _mockDossierHeaderRepository.Setup(x => x.GetMaxSortingPriority(It.IsAny<long>(), It.IsAny<long>())).Returns(MaxSortingPriority);
            _mockSolrIndexSearcher.Setup(x => x.FilterQueries).Returns(new List<ISolrQuery>());
            _mockCompanyRepository.Setup(x => x.GetCompanyId(It.IsAny<int>())).Returns(1);
            _mockDossierHeaderRepository.Setup(x => x.GetDocumentsByDossier(It.IsAny<long>(), It.IsAny<ICollection<long>>(), It.IsAny<ICollection<ICollection<long>>>(), It.IsAny<int>(), It.IsAny<int?>(), It.IsAny<int?>(), It.IsAny<ICollection<string>>())).Returns(DossierDocument);
            _mockSolrIndexSearcher.Setup(x => x.Execute()).Returns(DocumentSolrResult);
            _mockAccessCodeFilterProvider.Setup(x => x.GetExcludedSourcesSolrFilter()).Returns("Nj source");
            _mockNavigationRequestProcessor.Setup(x => x.Filters).Returns(new List<ISolrQuery>());

            //Act
            var actual = _target.GetSubDossierDocumentCount(searchRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(22, actual.DocumentCount);
            Assert.AreEqual(0, actual.SubDossierCount);
            Assert.AreEqual(ResponseStatus.Success, actual.Status);
        }

        /// <summary>
        /// Scenario: When sub dossier data returns null.
        /// Expectation: Result should be null.
        /// </summary>
        [TestMethod]
        public void GetSubDossierDocumentCountSubDossierNullCountTest()
        {
            //Assert
            var searchRequest = new SearchRequest
            {
                UserId = 114754,
                DossierId = 114754,
                SubDossierId = 145452,
                SearchText = "recht"
            };
            searchRequest.Filters.Add("notes");
            _mockDossierRepository.Setup(x => x.GetSubDossierData(It.IsAny<long>())).Returns((DossierDocDTO)null);

            //Act
            var actual = _target.GetSubDossierDocumentCount(searchRequest);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test "GetSubDossierName" method when no access on dossier.
        /// Expectation: It should return "NO_ACCESS".
        /// </summary>
        [TestMethod]
        public void GetSubDossiersForSaveAlertTestForNoAccess()
        {
            //Arrange
            _mockDossierAuthorization.Setup(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<ICollection<long>>(), It.IsAny<DossierAuthorizationMode>())).Returns(false);

            //Act
            var actual = _target.GetSubDossiersForSaveAlert(6896, 115639);

            //Assert
            Assert.AreEqual(ResponseStatus.NoAccess, actual.Status);
        }

        /// <summary>
        /// Scenario: Test "GetSubDossierName" method when access on dossier.
        /// Expectation: It should return identifier and name.
        /// </summary>
        [TestMethod]
        public void GetSubDossiersForSaveAlertTest()
        {
            //Arrange
            var dossierName = "sub dossier";
            var dossierId = 2039;
            _mockDossierAuthorization.Setup(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<ICollection<long>>(), It.IsAny<DossierAuthorizationMode>())).Returns(true);
            _mockDossierHeaderRepository.Setup(x => x.GetSubDossiersDetailForSaveAlert(It.IsAny<long>())).Returns(SubDossiersForSaveAlert);

            //Act
            var actual = _target.GetSubDossiersForSaveAlert(6896, 115639);

            //Arrange
            Assert.AreEqual(dossierId, actual.SubDossierDetails.ElementAt(0).Key);
            Assert.AreEqual(dossierName, actual.SubDossierDetails.ElementAt(0).Value);
        }

        #endregion

        #region TestData

        /// <summary>
        /// Gets or sets the document solr result.
        /// </summary>
        /// <value>
        /// The document solr result.
        /// </value>
        private static SolrResult DocumentSolrResult
        {
            get
            {
                var result = new SolrResult
                {
                    NumberFound = 4,
                    Header = new ResponseHeader
                    {
                        QueryTime = 100
                    },
                    Documents = GetDocuments(),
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
                    },
                    ExtendedResult = new ExtendedResult(),
                    FacetFields = new Dictionary<string, ICollection<KeyValuePair<string, int>>>
                    {
                        {
                            "DocumentVisibility",
                            new List<KeyValuePair<string, int>>
                            {
                                new KeyValuePair<string, int>(DocumentVisibility.Default, 3),
                                new KeyValuePair<string, int>(DocumentVisibility.Source, 3),
                                new KeyValuePair<string, int>(DocumentVisibility.DossierNote, 3),
                                new KeyValuePair<string, int>(DocumentVisibility.Catalog, 3)
                            }
                        }
                    }
                };
                return result;
            }
        }

        /// <summary>
        /// Gets the documents.
        /// </summary>
        /// <returns>Returns documents</returns>
        private static List<SolrDocument> GetDocuments()
        {
            return new List<SolrDocument>
            {
                new SolrDocument
                {
                    Fields = new List<DocumentField>
                    {
                        new DocumentField(SearchIndex.Id, "14340721"),
                        new DocumentField(SearchIndex.Url, "http://deeplink.rechtspraak.nl/uitspraak?id=ECLI:NL:RBGEL:2016:3037"),
                        new DocumentField(SearchIndex.DateAdd, DateTime.SpecifyKind(new DateTime(2016, 06, 07, 00, 00, 00, DateTimeKind.Unspecified), DateTimeKind.Utc), typeof(DateTime?)),
                        new DocumentField(SearchIndex.DocumentVisibility, new[] {DocumentVisibility.Default}),
                        new DocumentField(SearchIndex.JurisdictionHf, new[] {"0|010_Nederland", "1|010_Nederland|010_Rechtspraak"}),
                        new DocumentField(SearchIndex.Publisher, "Diversen"),
                        new DocumentField(SearchIndex.Source, new[] {"Rechtspraak.nl"}),
                        new DocumentField(SearchIndex.LawArea, new[] {"Strafrecht/Strafvordering"}),
                        new DocumentField(SearchIndex.DateEnactment, DateTime.SpecifyKind(new DateTime(2016, 05, 31, 00, 00, 00, DateTimeKind.Unspecified), DateTimeKind.Utc), typeof(DateTime?)),
                        new DocumentField(SearchIndex.DatePublication, DateTime.SpecifyKind(new DateTime(2016, 06, 07, 00, 00, 00, DateTimeKind.Unspecified), DateTimeKind.Utc), typeof(DateTime?)),
                        new DocumentField(SearchIndex.PublicationNumber, "ECLI:NL:RBGEL:2016:3037"),
                        new DocumentField(SearchIndex.SearchNumber, "ECLI:NL:RBGEL:2016:3037"),
                        new DocumentField(SearchIndex.CaseNumber, "05/740479-15"),
                        new DocumentField(SearchIndex.Annotated, false, typeof(bool?)),
                        new DocumentField(SearchIndex.TitleText, "De verdachte heeft zich gedurende een lange periode van meerdere jaren schuldig gemaakt aan seksueel misbruik van meerdere (jonge) vrouwen. Verdachte maakte telkens (onder een andere naam en met een profielfoto van een andere en jongere man) contact via diverse datingsites en dwong deze vrouwen vervolgens tot het plegen van ontuchtige handelingen voor de webcam. Verdachte is veroordeeld tot een gevangenisstraf voor de duur van 3 jaar, waarvan 1 jaar voorwaardelijk. Ook moet hij een tweetal slachtoffers immateriële schadevergoedingen betalen."),
                        new DocumentField(SearchIndex.SummaryText, "De verdachte heeft zich gedurende een lange periode van meerdere jaren schuldig gemaakt aan seksueel misbruik van meerdere (jonge) vrouwen. Verdachte maakte telkens (onder een andere naam en met een profielfoto van een andere en jongere man) contact via diverse datingsites en dwong deze vrouwen vervolgens tot het plegen van ontuchtige handelingen voor de webcam. Verdachte is veroordeeld tot een gevangenisstraf voor de duur van 3 jaar, waarvan 1 jaar voorwaardelijk. Ook moet hij een tweetal slachtoffers immateriële schadevergoedingen betalen."),
                        new DocumentField(SearchIndex.Authors, new[] {"Onbekend"}),
                        new DocumentField(SearchIndex.ParlDossierNumber, new[] {"Onbekend"}),
                        new DocumentField(SearchIndex.Score, 3.0869288, typeof(float?))
                    }
                },
                new SolrDocument
                {
                    Fields = new List<DocumentField>
                    {
                        new DocumentField(SearchIndex.Id, "13651982"),
                        new DocumentField(SearchIndex.Url, "http://test.legalintelligence.com/ProtectedContent/Repository/View.aspx?publisher=SDU&extSource=JOR&extId=J70716"),
                        new DocumentField(SearchIndex.DateAdd, DateTime.SpecifyKind(new DateTime(2016, 02, 29, 00, 00, 00, DateTimeKind.Unspecified), DateTimeKind.Utc), typeof(DateTime?)),
                        new DocumentField(SearchIndex.DocumentVisibility, new[] {DocumentVisibility.Default}),
                        new DocumentField(SearchIndex.JurisdictionHf, new[] {"0|010_Nederland", "1|010_Nederland|010_Rechtspraak"}),
                        new DocumentField(SearchIndex.Publisher, "SDU"),
                        new DocumentField(SearchIndex.IssuingInstitution, "Gerechtshof Amsterdam"),
                        new DocumentField(SearchIndex.Source, new[] {"JOR"}),
                        new DocumentField(SearchIndex.LawArea, new[] {"Ondernemingsrecht (BW 2)"}),
                        new DocumentField(SearchIndex.DatePublication, DateTime.SpecifyKind(new DateTime(2012, 01, 01, 00, 00, 00, DateTimeKind.Unspecified), DateTimeKind.Utc), typeof(DateTime?)),
                        new DocumentField(SearchIndex.IssueNumber, "JOR/2012/000006"),
                        new DocumentField(SearchIndex.PublicationNumber, "JOR 2012/183"),
                        new DocumentField(SearchIndex.SearchNumber, "JOR/2012/000183"),
                        new DocumentField(SearchIndex.CaseNumber, "23-001973-10"),
                        new DocumentField(SearchIndex.Annotated, true, typeof(bool?)),
                        new DocumentField(SearchIndex.TitleText, "21-03-2012, Gerechtshof Amsterdam, zaaknr. 23-001973-10, LJN BV9945 (annotatie) - Voorwetenschap, Toetsingskader “gebruik maken van”, Verwijzing naar HvJ EU 23 december 2009, «JOR» 2010/70, m.nt. Nelemans (Spector Photo Group), Strafoplegging, Hoger beroep van Rb. Amsterdam 31 maart 2010, «JOR» 2010/232, m.nt. Italianer (Bron: JOR 2012/183)"),
                        new DocumentField(SearchIndex.Authors, new[] {"Italianer, J."}),
                        new DocumentField(SearchIndex.ParlDossierNumber, new[] {"Onbekend"}),
                        new DocumentField(SearchIndex.Score, 5.3389626, typeof(float?))
                    }
                },
                new SolrDocument
                {
                    Fields = new List<DocumentField>
                    {
                        new DocumentField(SearchIndex.Id, "13745137"),
                        new DocumentField(SearchIndex.Url, "http://wetten.overheid.nl/BWBR0001840"),
                        new DocumentField(SearchIndex.DateAdd, DateTime.SpecifyKind(new DateTime(2016, 03, 10, 00, 00, 00, DateTimeKind.Unspecified), DateTimeKind.Utc), typeof(DateTime?)),
                        new DocumentField(SearchIndex.DocumentVisibility, new[] {DocumentVisibility.Default}),
                        new DocumentField(SearchIndex.JurisdictionHf, new[] {"0|010_Nederland", "1|010_Nederland|010_Wet- en regelgeving"}),
                        new DocumentField(SearchIndex.Publisher, "Diversen"),
                        new DocumentField(SearchIndex.IssuingInstitution, "Binnenlandse Zaken en Koninkrijksrelaties"),
                        new DocumentField(SearchIndex.Source, new[] {"wetten.nl"}),
                        new DocumentField(SearchIndex.LawArea, new[] {"Overheid, bestuur en koninkrijk", "Staats- en bestuursrecht", "Staatsrecht"}),
                        new DocumentField(SearchIndex.DateEnactment, DateTime.SpecifyKind(new DateTime(1840, 09, 12, 00, 00, 00, DateTimeKind.Unspecified), DateTimeKind.Utc), typeof(DateTime?)),
                        new DocumentField(SearchIndex.DatePublication, DateTime.SpecifyKind(new DateTime(1840, 09, 12, 00, 00, 00, DateTimeKind.Unspecified), DateTimeKind.Utc), typeof(DateTime?)),
                        new DocumentField(SearchIndex.PublicationNumber, "BWBR0001840"),
                        new DocumentField(SearchIndex.SearchNumber, "BWBR0001840"),
                        new DocumentField(SearchIndex.LawDocumentType, LawDocumentType.NLLaw),
                        new DocumentField(SearchIndex.LawId, "BWBR0001840"),
                        new DocumentField(SearchIndex.Annotated, false, typeof(bool?)),
                        new DocumentField(SearchIndex.TitleText, "Grondwet"),
                        new DocumentField(SearchIndex.Authors, new[] {"Onbekend"}),
                        new DocumentField(SearchIndex.ParlDossierNumber, new[] {"Onbekend"}),
                        new DocumentField(SearchIndex.Score, 15.255177, typeof(float?))
                    }
                }
            };
        }

        /// <summary>
        /// Subs the dossier data.
        /// </summary>
        /// <returns>
        /// Returns sub dossier data
        /// </returns>
        private static DossierDocDTO SubDossierData()
        {
            return new DossierDocDTO
            {
                DossierID = 1,
                DossierHeaderID = 2,
                Level = 1,
                DocType = "Dossier"
            };
        }

        /// <summary>
        /// Gets the dossier header alert mapping details.
        /// </summary>
        /// <value>
        /// The dossier header alert mapping details.
        /// </value>
        private static ICollection<DossierHeaderAlertMappingDTO> DossierHeaderAlertMappingDetails
        {
            get
            {
                return new List<DossierHeaderAlertMappingDTO>
                {
                    new DossierHeaderAlertMappingDTO{AlertID = 1, LastNewsletterSentOn = DateTime.Now, ConnectedOn = DateTime.Now,NewResults = 1, MappedBy = 1}
                };
            }
        }

        /// <summary>
        /// Gets the process alerts.
        /// </summary>
        /// <value>
        /// The process alerts.
        /// </value>
        private static DataSet ProcessAlerts
        {
            get
            {
                var response = new DataSet("AlertData") { Locale = CultureInfo.InvariantCulture };
                using (var alert = new DataTable("Alert"))
                {
                    alert.Locale = CultureInfo.InvariantCulture;
                    alert.Columns.Add("ID", typeof(int));
                    alert.Columns.Add("SearchType", typeof(string));
                    alert.Columns.Add("SendAlertEmail", typeof(bool));
                    alert.Columns.Add("Name", typeof(string));
                    alert.Columns.Add("IsSeparateCC", typeof(bool));
                    alert.Columns.Add("SiteID", typeof(int));
                    alert.Columns.Add("SiteCode", typeof(string));
                    alert.Columns.Add("Frequency", typeof(string));
                    alert.Columns.Add("CopyTo", typeof(string));
                    alert.Columns.Add("NoAlertToOwner", typeof(bool));
                    alert.Columns.Add("AlertsSent", typeof(bool));
                    alert.Columns.Add("Remarks", typeof(string));
                    alert.Columns.Add("UserID", typeof(int));
                    alert.Columns.Add("Day", typeof(int));
                    alert.Columns.Add("SaveDate", typeof(DateTime));
                    alert.Columns.Add("MarkDeleted", typeof(bool));
                    alert.Columns.Add("FilterQueries", typeof(string));
                    alert.Columns.Add("SearchInfo", typeof(string));
                    alert.Rows.Add(6252, "basic search", true, "Alert-Rechrt", true, 1, "LI", "W", string.Empty, false, 1, string.Empty, 11810, 4, new DateTime(2014, 12, 29, 10, 30, 20, DateTimeKind.Unspecified), false, "<filterqueries><query><fq><![CDATA[Jurisdiction_HF:1|010_Nederland|010_Rechtspraak]]></fq></query></filterqueries>", "<all><searchtext><![CDATA[*]]></searchtext><SortBy>RELEVANCE_DESC</SortBy></all>");
                    response.Tables.Add(alert);
                }
                return response;
            }
        }

        /// <summary>
        /// Gets the alert search information.
        /// </summary>
        /// <value>
        /// The alert search information.
        /// </value>
        private static IDictionary<string, ICollection<string>> AlertSearchInformation
        {
            get
            {
                var searchInformation = new Dictionary<string, ICollection<string>>
                {
                    {
                        Core.Common.Constants.AlertSearchInformation.SearchFor, new List<string> {"recht"}
                    },
                    {
                        Core.Common.Constants.AlertSearchInformation.Criteria, new List<string> { "Search has been done with comprehensive search" }
                    },
                    {
                        Core.Common.Constants.AlertSearchInformation.SearchInTitles, new List<string> {"test"}
                    },
                    {
                        Core.Common.Constants.AlertSearchInformation.Author, new List<string> {"TestAuthor"}
                    }
                };
                return searchInformation;
            }
        }

        /// <summary>
        /// Gets the dossier document.
        /// </summary>
        /// <value>
        /// The dossier document.
        /// </value>
        private static DataSet DossierDocument
        {
            get
            {
                var response = new DataSet("DossierDocument") { Locale = CultureInfo.InvariantCulture };
                using (var dossier = new DataTable("Dossier"))
                {
                    dossier.Locale = CultureInfo.InvariantCulture;
                    dossier.Columns.Add("DocumentID", typeof(string));
                    dossier.Columns.Add("SortingPrio", typeof(int));
                    dossier.Columns.Add("DocAddedDate", typeof(DateTime));
                    dossier.Rows.Add("1153", 10, DateTime.Now);
                    response.Tables.Add(dossier);
                }
                return response;
            }
        }

        /// <summary>
        /// Gets the maximum sorting priority.
        /// </summary>
        /// <value>
        /// The maximum sorting priority.
        /// </value>
        private static DataSet MaxSortingPriority
        {
            get
            {
                var response = new DataSet("MaxSortingPriority") { Locale = CultureInfo.InvariantCulture };
                using (var dossier = new DataTable("Dossier"))
                {
                    dossier.Locale = CultureInfo.InvariantCulture;
                    dossier.Columns.Add("SortingPriority", typeof(int));
                    dossier.Rows.Add(12);
                    response.Tables.Add(dossier);
                }
                return response;
            }
        }

        /// <summary>
        /// Gets the sub dossier for save alert
        /// </summary>
        /// <value>
        /// The sub dossier for save alert
        /// </value>
        private static ICollection<DossierHeaderDTO> SubDossiersForSaveAlert => new List<DossierHeaderDTO>
        {
            new DossierHeaderDTO {ID = 2039, Name = "sub dossier"}
        };

        #endregion
    }
}
