using LI.BusinessLayer.Awareness;
using LI.BusinessLayer.Digibieb;
using LI.BusinessLayer.Logging;
using LI.BusinessLayer.Search;
using LI.BusinessLayer.Search.Awareness;
using LI.BusinessLayer.SubSite;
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
using LI.Model.BusinessModel.Awareness;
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

namespace LI.BusinessLayer.Test.Search.Awareness
{
    /// <summary>
    /// Library Alert Replay Executor Test
    /// </summary>
    [TestClass]
    public class LibraryAlertReplayExecutorTest : TestBase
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
        /// The mock alert replay
        /// </summary>
        private Mock<IAlertReplay> _mockAlertReplay;

        /// <summary>
        /// The mock alert authorization
        /// </summary>
        private Mock<IAlertAuthorization> _mockAlertAuthorization;

        /// <summary>
        /// The mock logger
        /// </summary>
        private Mock<ILogger> _mockLogger;

        /// <summary>
        /// The mock sub site information
        /// </summary>
        private Mock<ISubSiteInformation> _mockSubSiteInformation;

        /// <summary>
        /// The mock solr searcher
        /// </summary>
        private Mock<ISolrSearcher> _mockSolrSearcher;

        /// <summary>
        /// The alert executor unit of work
        /// </summary>
        private IAlertExecutorUnitOfWork _alertExecutorUnitOfWork;

        /// <summary>
        /// The mock alert repository
        /// </summary>
        private Mock<IAlertRepository> _mockAlertRepository;

        /// <summary>
        /// The mock application user repository
        /// </summary>
        private Mock<IAppUserRepository> _mockAppUserRepository;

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
        /// The mock book license repository
        /// </summary>
        private Mock<IBookLicenseRepository> _mockBookLicenseRepository;

        /// <summary>
        /// The mock digibieb navigation parser
        /// </summary>
        private Mock<IDigibiebNavigationParser> _mockDigibiebNavigationParser;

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
        /// Gets or sets the test context which provides information about and functionality for the current test run.
        /// </summary>
        /// <value>
        /// The test context.
        /// </value>
        [CLSCompliant(false)]
        public TestContext TestContext { get; set; }

        #endregion

        #region Additional test attributes

        /// <summary>
        /// The test initialize.
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _mockDossierRepository = new Mock<IDossierRepository>();
            _mockPublicationTitlesRepository = new Mock<IPublicationTitlesRepository>();
            _mockAwarenessSentRepository = new Mock<IAwarenessSentRepository>();
            _mockAppUserRoleRepository = new Mock<IAppUserRoleRepository>();
            _mockUserPreferencesRepository = new Mock<IUserPreferencesRepository>();
            _mockAlertRepository = new Mock<IAlertRepository>();
            _mockAppUserRepository = new Mock<IAppUserRepository>();
            _mockSharedAlertRepository = new Mock<ISharedAlertRepository>();
            _mockSolrDocumentParser = new Mock<ISolrDocumentParser>();
            _mockSolrSearcher = new Mock<ISolrSearcher>();
            _mockAlertReplay = new Mock<IAlertReplay>();
            _mockAlertAuthorization = new Mock<IAlertAuthorization>();
            _mockLogger = new Mock<ILogger>();
            _mockSubSiteInformation = new Mock<ISubSiteInformation>();
            _mockBookLicenseRepository = new Mock<IBookLicenseRepository>();
            _mockDigibiebNavigationParser = new Mock<IDigibiebNavigationParser>();
            _mockCompanyAccessRepository = new Mock<ICompanyAccessRepository>();
            _mockUserLevelAccessRepository = new Mock<IUserLevelAccessRepository>();
            _alertExecutorUnitOfWork = new AlertExecutorUnitOfWork(_mockAlertRepository.Object, _mockAppUserRepository.Object, _mockSharedAlertRepository.Object, _mockUserPreferencesRepository.Object, _mockAppUserRoleRepository.Object, _mockAwarenessSentRepository.Object, _mockPublicationTitlesRepository.Object, _mockDossierRepository.Object, _mockBookLicenseRepository.Object, _mockCompanyAccessRepository.Object, _mockUserLevelAccessRepository.Object);
            _target = new LibraryAlertReplayExecutor(SubSiteCode.LegalIntelligence, _mockSolrDocumentParser.Object, _mockAlertReplay.Object, _mockAlertAuthorization.Object, _alertExecutorUnitOfWork, _mockLogger.Object, _mockSubSiteInformation.Object, _mockSolrSearcher.Object, _mockDigibiebNavigationParser.Object)
            {
                UiCultureCode = CultureCode.DutchNetherlands,
            };
        }

        /// <summary>
        /// The test cleanup.
        /// </summary>
        [TestCleanup]
        public void MyTestCleanup()
        {
            CleanupTest();
        }

        #endregion

        #region Test Methods

        /// <summary>
        /// Scenario: This test is verifying replay library execution when data not exist.
        /// Expectation: Result should contain no document. 
        ///</summary>
        [TestMethod]
        public void ExecuteWithBlankViewIdTest()
        {
            //Act
            var searchRequest = new SearchRequest
            {
                Sort = TextSearchSortOrder.RelevanceDesc,
                UserId = 1,
                AlertSearch = new AlertSearch
                {
                    ViewId = string.Empty
                },
                StartOffset = 0,
                SearchOption = new SearchOption
                {
                    IncludeSearchTypeInUrl = true
                },
                SearchLogging = new SearchLogging
                {
                    SearchAction = "Replay"
                }
            };
            var actual = _target.Execute(searchRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Documents.Count, "Document count should be same");
        }

        /// <summary>
        /// Scenario: This test is verifying library alert execution test .
        /// Expectation: Result should contain solr documents. 
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void ExecuteTest()
        {
            //Arrange 
            var response = new SearchResponse
            {
                Count = 1
            };
            response.Documents.AddRange(LibraryBookDocuments);
            response.Status = ResponseStatus.Success;
            response.AlertDetail = new AlertDetail
            {
                Name = "Alert-1",
                Note = "Note-1"
            };
            var searchRequest = new SearchRequest
            {
                Sort = LibrarySortOrder.PublicationDateDesc,
                UserId = 1,
                AlertSearch = new AlertSearch
                {
                    ViewId = "93042704-4c5b-45a2-9dc0-6103979a2d44"
                },
                StartOffset = 0,
                SearchOption = new SearchOption
                {
                    IncludeSearchTypeInUrl = true
                },
                SearchLogging = new SearchLogging
                {
                    SearchAction = "Replay"
                }
            };
            searchRequest.Filters.Add("Publisher:Kluwer");
            _mockSolrSearcher.SetupSequence(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(DigibiebAccessDocuments).Returns(ImageDocument);
            _mockAlertReplay.Setup(x => x.GetAlertIdByViewId(It.IsAny<string>())).Returns(9445);
            _mockAlertRepository.Setup(x => x.GetAlertDetailForReplay(It.IsAny<int>())).Returns(AlertData);
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(new List<string> { UserRole.LegalIntelligenceAdministrator });
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(new AppUserDTO
            {
                CompID = 4,
                UserID = 1,
                Department = "IT",
                FunctionArea = "IT"

            });
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });
            _mockSolrDocumentParser.Setup(x => x.Parse(It.IsAny<IList<SolrDocument>>())).Returns(Documents);
            _mockAlertReplay.Setup(x => x.GetAwarenessDetail(searchRequest.AlertSearch.ViewId)).Returns(AlertInfo);
            _mockDigibiebNavigationParser.SetupGet(ex => ex.GroupSortingPriority).Returns(() => new Dictionary<string, int>());

            //Act
            var actual = _target.Execute(searchRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.Documents.Count, "Document count should be same");
            Assert.AreEqual("Alert-1", actual.AlertDetail.Name, "Alert name should be same");
            Assert.AreEqual(0, actual.NavigationGroups.Count, "Navigation count should be same");
        }

        /// <summary>
        /// Scenario: This test is verifying library alert replay execution test .
        /// Expectation: Result should contain solr documents. 
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void ReplayResultWithNavigationTest()
        {
            //Arrange 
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
            var response = new SearchResponse
            {
                Count = 1
            };
            response.Documents.AddRange(LibraryBookDocuments);
            response.Status = ResponseStatus.Success;
            response.AlertDetail = new AlertDetail
            {
                Name = "Alert-1",
                Note = "Note-1"
            };
            var searchRequest = new SearchRequest
            {
                Sort = LibrarySortOrder.PublicationDateDesc,
                UserId = 1,
                AlertSearch = new AlertSearch
                {
                    ViewId = "93042704-4c5b-45a2-9dc0-6103979a2d44"
                },
                StartOffset = 0,
                SearchOption = new SearchOption
                {
                    IncludeSearchTypeInUrl = true
                },
                SearchLogging = new SearchLogging
                {
                    SearchAction = "Replay"
                }
            };
            _mockSolrSearcher.SetupSequence(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(BookDocuments).Returns(ImageDocuments);
            _mockAlertReplay.Setup(x => x.GetAlertIdByViewId(It.IsAny<string>())).Returns(9445);
            _mockAlertRepository.Setup(x => x.GetAlertDetailForReplay(It.IsAny<int>())).Returns(AlertData);
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(new List<string> { UserRole.LegalIntelligenceAdministrator });
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(new AppUserDTO
            {
                CompID = 4,
                UserID = 1,
                Department = "IT",
                FunctionArea = "IT"

            });
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });
            _mockSolrDocumentParser.Setup(x => x.Parse(It.IsAny<IList<SolrDocument>>())).Returns(BookSearchV2Documents);
            _mockAlertReplay.Setup(x => x.GetAwarenessDetail(searchRequest.AlertSearch.ViewId)).Returns(AlertInfo);
            _mockDigibiebNavigationParser.SetupGet(ex => ex.GroupSortingPriority).Returns(() => GroupSortingPriority);
            _mockDigibiebNavigationParser.Setup(x => x.Parse(It.IsAny<SolrResult>())).Returns(navigationResult);

            //Act
            var actual = _target.Execute(searchRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(2, actual.Documents.Count, "Document count should be same");
            Assert.AreEqual("Alert-1", actual.AlertDetail.Name, "Alert name should be same");
            Assert.AreEqual(2, actual.NavigationGroups.Count, "Navigation count should be same");
        }

        /// <summary>
        /// Scenario: This test is verifying alert time created and timesent date .
        /// Expectation: Result should contain resulted books. 
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void ReplayExecuteAlertTimeTest()
        {
            //Arrange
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
            var response = new SearchResponse
            {
                Count = 1
            };
            response.Documents.AddRange(LibraryBookDocuments);
            response.Status = ResponseStatus.Success;
            response.AlertDetail = new AlertDetail
            {
                Name = "Alert-1",
                Note = "Note-1"
            };
            var searchRequest = new SearchRequest
            {
                Sort = LibrarySortOrder.PublicationDateDesc,
                UserId = 1,
                AlertSearch = new AlertSearch
                {
                    ViewId = "93042704-4c5b-45a2-9dc0-6103979a2d44"
                },
                StartOffset = 0,
                SearchOption = new SearchOption
                {
                    IncludeSearchTypeInUrl = true
                },
                SearchLogging = new SearchLogging
                {
                    SearchAction = "Replay"
                }
            };
            _mockSolrSearcher.SetupSequence(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(BookDocuments).Returns(ImageDocuments);
            _mockAlertReplay.Setup(x => x.GetAlertIdByViewId(It.IsAny<string>())).Returns(9445);
            _mockAlertRepository.Setup(x => x.GetAlertDetailForReplay(It.IsAny<int>())).Returns(AlertData);
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(new List<string> { UserRole.LegalIntelligenceAdministrator });
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(new AppUserDTO
            {
                CompID = 4,
                UserID = 1,
                Department = "IT",
                FunctionArea = "IT"

            });
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });
            _mockSolrDocumentParser.Setup(x => x.Parse(It.IsAny<IList<SolrDocument>>())).Returns(BookSearchV2Documents);
            _mockAlertReplay.Setup(x => x.GetAwarenessDetail(searchRequest.AlertSearch.ViewId)).Returns(new AlertReplayInfo { TimeCreated = null, TimeSent = null });
            _mockAlertReplay.Setup(x => x.GetLatestAwarenessBoxDocumentTimeCreated(searchRequest.AlertSearch.ViewId)).Returns(new DateTime(2019, 10, 10));
            _mockAwarenessSentRepository.Setup(x => x.GetAwarenessSent(searchRequest.AlertSearch.ViewId)).Returns(new DateTime(2019, 10, 10));
            _mockDigibiebNavigationParser.SetupGet(ex => ex.GroupSortingPriority).Returns(() => GroupSortingPriority);
            _mockDigibiebNavigationParser.Setup(x => x.Parse(It.IsAny<SolrResult>())).Returns(navigationResult);

            //Act
            var actual = _target.Execute(searchRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(2, actual.Documents.Count, "Document count should be same");
            Assert.AreEqual("Alert-1", actual.AlertDetail.Name, "Alert name should be same");
            Assert.AreEqual(2, actual.NavigationGroups.Count, "Navigation count should be same");

        }

        /// <summary>
        /// Scenario: This test is verifying alert details when on pagination.
        /// Expectation: Result should contain resulted books but no alert time deatils. 
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void AlertTimeTest()
        {
            //Arrange 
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
            var response = new SearchResponse
            {
                Count = 1
            };
            response.Documents.AddRange(LibraryBookDocuments);
            response.Status = ResponseStatus.Success;
            response.AlertDetail = new AlertDetail
            {
                Name = "Alert-1",
                Note = "Note-1"
            };
            var searchRequest = new SearchRequest
            {
                Sort = LibrarySortOrder.PublicationDateDesc,
                UserId = 1,
                AlertSearch = new AlertSearch
                {
                    ViewId = "93042704-4c5b-45a2-9dc0-6103979a2d44"
                },
                StartOffset = 50,
                SearchOption = new SearchOption
                {
                    IncludeSearchTypeInUrl = true
                },
                SearchLogging = new SearchLogging
                {
                    SearchAction = "Replay"
                }
            };
            _mockSolrSearcher.SetupSequence(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(BookDocuments).Returns(ImageDocuments);
            _mockAlertReplay.Setup(x => x.GetAlertIdByViewId(It.IsAny<string>())).Returns(9445);
            _mockAlertRepository.Setup(x => x.GetAlertDetailForReplay(It.IsAny<int>())).Returns(AlertData);
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(new List<string> { UserRole.LegalIntelligenceAdministrator });
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(new AppUserDTO
            {
                CompID = 4,
                UserID = 1,
                Department = "IT",
                FunctionArea = "IT"

            });
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });
            _mockSolrDocumentParser.Setup(x => x.Parse(It.IsAny<IList<SolrDocument>>())).Returns(BookSearchV2Documents);
            _mockAlertReplay.Setup(x => x.GetAwarenessDetail(searchRequest.AlertSearch.ViewId)).Returns(new AlertReplayInfo { TimeCreated = null, TimeSent = null });
            _mockAlertReplay.Setup(x => x.GetLatestAwarenessBoxDocumentTimeCreated(searchRequest.AlertSearch.ViewId)).Returns(new DateTime(2019, 10, 10));
            _mockAwarenessSentRepository.Setup(x => x.GetAwarenessSent(searchRequest.AlertSearch.ViewId)).Returns(new DateTime(2019, 10, 10));
            _mockDigibiebNavigationParser.SetupGet(ex => ex.GroupSortingPriority).Returns(() => GroupSortingPriority);
            _mockDigibiebNavigationParser.Setup(x => x.Parse(It.IsAny<SolrResult>())).Returns(navigationResult);

            //Act
            var actual = _target.Execute(searchRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(2, actual.Documents.Count, "Document count should be same");
            Assert.AreEqual(2, actual.NavigationGroups.Count, "Navigation count should be same");

        }

        #endregion

        #region Test Data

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
                        Id = "18309466",
                        Publisher = "Kluwer",
                        Authors = new[]{"Boetzelaer van-Gulyas, I.A.M."},
                        Url = "http://test.legalintelligence.com/documents/digibieb/Kluwer/9789013127706_Staatssteun.pdf",
                        Sources = new[] {"Basisboek Socialezekerheidsrecht 2018 - druk: onbekend"},
                        NumericPublicationDate = 20181009,
                        LawArea = new[] {"Bank- en effectenrecht"},
                        DocumentType = "Rechtspraak",
                        NumericDateAdded = 20190626,
                        BookPrice =  100.00f,
                        Isbn = "9789013150991"
                    }
                };
                return documents;
            }
        }

        /// <summary>
        /// Gets the image documents.
        /// </summary>
        /// <value>
        /// The image documents.
        /// </value>
        private static SolrResult ImageDocument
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
                                new DocumentField(SearchIndex.IsbnIssn, "9789013150991"),
                                new DocumentField(SearchIndex.Id, "18309466")
                            }
                        }


                    }
                };
            }
        }

        /// <summary>
        /// Gets the image documents.
        /// </summary>
        /// <value>
        /// The image documents.
        /// </value>
        private static SolrResult ImageDocuments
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
                                new DocumentField(SearchIndex.IsbnIssn, "9789013150991"),
                                new DocumentField(SearchIndex.Id, "18309466")
                            }
                        },
                        new SolrDocument
                        {
                            Fields = new List<DocumentField>
                            {
                                new DocumentField(SearchIndex.IsbnIssn, "9789013150992"),
                                new DocumentField(SearchIndex.Id, "18309465")
                            }
                        }
                    }
                };
            }
        }

        /// <summary>
        /// Gets the digibieb access documents.
        /// </summary>
        /// <value>
        /// The digibieb access documents.
        /// </value>
        private static SolrResult DigibiebAccessDocuments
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
                                new DocumentField(SearchIndex.LawArea, new[] {"Bank- en effectenrecht"}),
                                new DocumentField(SearchIndex.AccessCode, new[] {"DIGIBIEB_9789013150991"}),
                                new DocumentField(SearchIndex.Authors, new[] {"Boetzelaer van-Gulyas, I.A.M."}),
                                new DocumentField(SearchIndex.Source, new[] {"Basisboek Socialezekerheidsrecht 2018 - druk: onbekend"}),
                                new DocumentField(SearchIndex.IsbnIssn, "9789013150991"),
                                new DocumentField(SearchIndex.TitleText, "Basisboek Socialezekerheidsrecht 2018 - druk: onbekend"),
                                new DocumentField(SearchIndex.SummaryText, "Basisboek Socialezekerheidsrecht 2018 wijst u als student of (rechts)hulpverlener gemakkelijk de weg binnen het lastige rechtsgebied dat socialezekerheidsrecht heet. De belangrijkste onderwerpen in de Nederlandse sociale zekerheid? en de aanpak hiervan door de (decentrale) overheid? komen aan bod. Het gaat dan om: kinderen, ouderdom, overlijden, gezondheid, zorg en ondersteuning, ziekte, arbeidsongeschiktheid, werkloosheid, behoeftigheid, re-integratie en handhaving. Vanuit de praktijkDe wet- en regelgeving in deze jaarlijkse uitgave gaat leven door de rijke casuïstiek. De auteur schreef de teksten vanuit de praktijk? dus met een duidelijk oog voor mogelijk lastige punten in wet- en regelgeving waar u onherroepelijk tegenaan loopt. Elk hoofdstuk is volgens een vast stramien opgebouwd: inleiding, uitvoering en aanvraag, voorwaarden, ingang, hoogte en duur, beëindiging, verplichtingen en jurisprudentie. Het eind van elk hoofdstuk bevat een korte samenvatting, gepresenteerd in overzichtelijke schema?s.Ten opzichte van de editie 2017 is wet- en regelgeving geactualiseerd en recente jurisprudentie toegevoegd, inclusief een aantal voorbeeldbeschikkingen. Met recht een praktisch, helder basisboek wanneer u studie- of beroepsmatig aan de slag wilt (of moet) met socialezekerheidsrecht."),
                                new DocumentField(SearchIndex.BookPrice, 100.00f)

                            }
                        }
                    },
                    FacetFields = new Dictionary<string, ICollection<KeyValuePair<string, int>>> { { SearchIndex.Publisher, new List<KeyValuePair<string, int>> { new KeyValuePair<string, int>("Kluwer", 1) } }, { SearchIndex.LawArea, new List<KeyValuePair<string, int>> { new KeyValuePair<string, int>("Law-1", 1) } } }
                };
            }
        }

        /// <summary>
        /// Gets the book documents.
        /// </summary>
        /// <value>
        /// The book documents.
        /// </value>
        private static SolrResult BookDocuments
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
                                new DocumentField(SearchIndex.LawArea, new[] {"Bank- en effectenrecht"}),
                                new DocumentField(SearchIndex.AccessCode, new[] {"DIGIBIEB_9789013150991"}),
                                new DocumentField(SearchIndex.Authors, new[] {"Boetzelaer van-Gulyas, I.A.M."}),
                                new DocumentField(SearchIndex.Source, new[] {"Basisboek Socialezekerheidsrecht 2018 - druk: onbekend"}),
                                new DocumentField(SearchIndex.IsbnIssn, "9789013150991"),
                                new DocumentField(SearchIndex.TitleText, "Basisboek Socialezekerheidsrecht 2018 - druk: onbekend"),
                                new DocumentField(SearchIndex.SummaryText, "Basisboek Socialezekerheidsrecht 2018 wijst u als student of (rechts)hulpverlener gemakkelijk de weg binnen het lastige rechtsgebied dat socialezekerheidsrecht heet. De belangrijkste onderwerpen in de Nederlandse sociale zekerheid? en de aanpak hiervan door de (decentrale) overheid? komen aan bod. Het gaat dan om: kinderen, ouderdom, overlijden, gezondheid, zorg en ondersteuning, ziekte, arbeidsongeschiktheid, werkloosheid, behoeftigheid, re-integratie en handhaving. Vanuit de praktijkDe wet- en regelgeving in deze jaarlijkse uitgave gaat leven door de rijke casuïstiek. De auteur schreef de teksten vanuit de praktijk? dus met een duidelijk oog voor mogelijk lastige punten in wet- en regelgeving waar u onherroepelijk tegenaan loopt. Elk hoofdstuk is volgens een vast stramien opgebouwd: inleiding, uitvoering en aanvraag, voorwaarden, ingang, hoogte en duur, beëindiging, verplichtingen en jurisprudentie. Het eind van elk hoofdstuk bevat een korte samenvatting, gepresenteerd in overzichtelijke schema?s.Ten opzichte van de editie 2017 is wet- en regelgeving geactualiseerd en recente jurisprudentie toegevoegd, inclusief een aantal voorbeeldbeschikkingen. Met recht een praktisch, helder basisboek wanneer u studie- of beroepsmatig aan de slag wilt (of moet) met socialezekerheidsrecht."),
                                new DocumentField(SearchIndex.BookPrice, 100.00f)

                            }
                        },
                        new SolrDocument
                        {
                            Fields = new List<DocumentField>
                            {
                                new DocumentField(SearchIndex.Publisher, "Kluwer"),
                                new DocumentField(SearchIndex.LawArea, new[] {"Bank- en effectenrecht"}),
                                new DocumentField(SearchIndex.AccessCode, new[] {"DIGIBIEB_9789013150991"}),
                                new DocumentField(SearchIndex.Authors, new[] {"Boetzelaer van-Gulyas, I.A.M."}),
                                new DocumentField(SearchIndex.Source, new[] {"Basisboek Socialezekerheidsrecht 2018 - druk: onbekend"}),
                                new DocumentField(SearchIndex.IsbnIssn, "9789013150991"),
                                new DocumentField(SearchIndex.TitleText, "Basisboek Socialezekerheidsrecht 2018 - druk: onbekend"),
                                new DocumentField(SearchIndex.SummaryText, "Basisboek Socialezekerheidsrecht 2018 wijst u als student of (rechts)hulpverlener gemakkelijk de weg binnen het lastige rechtsgebied dat socialezekerheidsrecht heet. De belangrijkste onderwerpen in de Nederlandse sociale zekerheid? en de aanpak hiervan door de (decentrale) overheid? komen aan bod. Het gaat dan om: kinderen, ouderdom, overlijden, gezondheid, zorg en ondersteuning, ziekte, arbeidsongeschiktheid, werkloosheid, behoeftigheid, re-integratie en handhaving. Vanuit de praktijkDe wet- en regelgeving in deze jaarlijkse uitgave gaat leven door de rijke casuïstiek. De auteur schreef de teksten vanuit de praktijk? dus met een duidelijk oog voor mogelijk lastige punten in wet- en regelgeving waar u onherroepelijk tegenaan loopt. Elk hoofdstuk is volgens een vast stramien opgebouwd: inleiding, uitvoering en aanvraag, voorwaarden, ingang, hoogte en duur, beëindiging, verplichtingen en jurisprudentie. Het eind van elk hoofdstuk bevat een korte samenvatting, gepresenteerd in overzichtelijke schema?s.Ten opzichte van de editie 2017 is wet- en regelgeving geactualiseerd en recente jurisprudentie toegevoegd, inclusief een aantal voorbeeldbeschikkingen. Met recht een praktisch, helder basisboek wanneer u studie- of beroepsmatig aan de slag wilt (of moet) met socialezekerheidsrecht."),
                                new DocumentField(SearchIndex.BookPrice, 100.00f)

                            }
                        }
                    },
                    FacetFields = new Dictionary<string, ICollection<KeyValuePair<string, int>>> { { SearchIndex.Publisher, new List<KeyValuePair<string, int>> { new KeyValuePair<string, int>("Kluwer", 1) } }, { SearchIndex.LawArea, new List<KeyValuePair<string, int>> { new KeyValuePair<string, int>("Law-1", 1) } } }
                };
            }
        }

        /// <summary>
        /// Gets the alert data.
        /// </summary>
        /// <value>
        /// The alert data.
        /// </value>
        private static DataSet AlertData
        {
            get
            {
                var libraryAlertDs = new DataSet("LibraryAlert")
                {
                    Locale = CultureInfo.InvariantCulture
                };
                var alert = new DataTable("Alert")
                {
                    Locale = CultureInfo.InvariantCulture
                };
                alert.Columns.Add("ID", typeof(int));
                alert.Columns.Add("UserID", typeof(int));
                alert.Columns.Add("Name", typeof(string));
                alert.Columns.Add("Remarks", typeof(string));
                alert.Columns.Add("SearchType", typeof(string));
                alert.Columns.Add("SaveDate", typeof(DateTime));
                alert.Columns.Add("SearchInfo", typeof(string));
                alert.Columns.Add("Frequency", typeof(string));
                alert.Columns.Add("CompID", typeof(int));
                alert.Columns.Add("SiteCode", typeof(string));
                var row = alert.NewRow();
                row["ID"] = 9445;
                row["UserID"] = 11109;
                row["Name"] = "Alert-1";
                row["Remarks"] = "Test remark";
                row["SearchType"] = "basic search";
                row["SaveDate"] = new DateTime(2017, 4, 24, 11, 27, 43);
                row["SearchInfo"] = "<all><searchtext><![CDATA[nj]]></searchtext><SortBy>RELEVANCE_DESC</SortBy><BreadCrumb><![CDATA[Alle resultaten > Nederland/Rechtspraak > Tijdschriften > 2010-heden]]></BreadCrumb></all>";
                row["Frequency"] = "W";
                row["CompID"] = 2;
                row["SiteCode"] = "TI";
                alert.Rows.Add(row);
                libraryAlertDs.Tables.Add(alert);
                return libraryAlertDs;
            }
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
        /// Gets the documents.
        /// </summary>
        /// <value>
        /// The documents.
        /// </value>
        private static ICollection<Model.BusinessModel.SearchV2.Document> Documents
        {
            get
            {
                var documents = new List<Model.BusinessModel.SearchV2.Document>
                {
                    new Model.BusinessModel.SearchV2.Document
                    {
                        Id = "1",
                        DisplayTitle = "Basisboek Socialezekerheidsrecht 2018 - druk: onbekend",
                        DisplaySubtitle = "Basisboek Socialezekerheidsrecht 2018 - druk: onbekend",
                        Sources = new[] { "Basisboek Socialezekerheidsrecht 2018 - druk: onbekend"},
                        SearchNumber = "157dehfd",
                        PublicationNumber = "MNieuws",
                        NumericPublicationDate = 20180817,
                        LawArea = new[] {"Arbeids/Sociaal Recht (o.m. BW 7.10)"},
                        Jurisdiction = "Test Jurisdiction",
                        IssuingInstitution = "ACM",
                        DocumentType = ResultDocumentType.DossierNote,
                        NumericDateAdded = 20180821,
                        Isbn = "9789013150991",
                        Publisher = "Kluwer"
                    }
                };
                return documents;
            }
        }

        /// <summary>
        /// Gets the book search v2 documents.
        /// </summary>
        /// <value>
        /// The book search v2 documents.
        /// </value>
        private static ICollection<Model.BusinessModel.SearchV2.Document> BookSearchV2Documents
        {
            get
            {
                var documents = new List<Model.BusinessModel.SearchV2.Document>
                {
                    new Model.BusinessModel.SearchV2.Document
                    {
                        Id = "1",
                        DisplayTitle = "Basisboek Socialezekerheidsrecht 2018 - druk: onbekend",
                        DisplaySubtitle = "Basisboek Socialezekerheidsrecht 2018 - druk: onbekend",
                        Sources = new[] { "Basisboek Socialezekerheidsrecht 2018 - druk: onbekend"},
                        SearchNumber = "157dehfd",
                        PublicationNumber = "MNieuws",
                        NumericPublicationDate = 20180817,
                        LawArea = new[] {"Arbeids/Sociaal Recht (o.m. BW 7.10)"},
                        Jurisdiction = "Test Jurisdiction",
                        IssuingInstitution = "ACM",
                        DocumentType = ResultDocumentType.DossierNote,
                        NumericDateAdded = 20180821,
                        Isbn = "9789013150991",
                        Publisher = "Kluwer"
                    },
                    new Model.BusinessModel.SearchV2.Document
                    {
                        Id = "2",
                        DisplayTitle = "Basisboek Socialezekerheidsrecht 2018 - druk: onbekend",
                        DisplaySubtitle = "Basisboek Socialezekerheidsrecht 2018 - druk: onbekend",
                        Sources = new[] { "Basisboek Socialezekerheidsrecht 2018 - druk: onbekend"},
                        SearchNumber = "157dehfd",
                        PublicationNumber = "MNieuws",
                        NumericPublicationDate = 20180817,
                        LawArea = new[] {"Arbeids/Sociaal Recht (o.m. BW 7.10)"},
                        Jurisdiction = "Test Jurisdiction",
                        IssuingInstitution = "ACM",
                        DocumentType = ResultDocumentType.DossierNote,
                        NumericDateAdded = 20180821,
                        Isbn = "9789013150991",
                        Publisher = "Kluwer"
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
