using LI.BusinessLayer.AcademicBookshop;
using LI.BusinessLayer.AcademicBookshop.Navigation;
using LI.BusinessLayer.Logging;
using LI.BusinessLayer.Logging.Data;
using LI.BusinessLayer.Search;
using LI.BusinessLayer.SubSite;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.AcademicBookshop;
using LI.Core.Extensions;
using LI.Core.Solr.Field;
using LI.Data.Entity.DTO;
using LI.Data.Repository.AcademicBookshop;
using LI.Data.Repository.Company;
using LI.Data.Repository.Publisher;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.AcademicBookshop;
using LI.Model.BusinessModel.AcademicBookshop.Navigation;
using LI.Resources.Localization;
using LI.SolrClient.Configuration;
using LI.SolrClient.Results;
using LI.SolrClient.Search;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace LI.BusinessLayer.Test.AcademicBookshop
{
    /// <summary>
    /// Books Provider Test Class
    /// </summary>
    [TestClass]
    public class BooksProviderTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IBooksProvider _target;

        /// <summary>
        /// The mock i navigation parser
        /// </summary>
        private Mock<INavigationParser> _mockNavigationParser;

        /// <summary>
        /// The mock solr document parser
        /// </summary>
        private Mock<ISolrDocumentParser> _mockSolrDocumentParser;

        /// <summary>
        /// The mock logger
        /// </summary>
        private Mock<ILogger> _mockLogger;

        /// <summary>
        /// The mock sub site information
        /// </summary>
        private Mock<ISubSiteInformation> _mockSubSiteInformation;

        /// <summary>
        /// The mock open access book repository
        /// </summary>
        private Mock<IOpenAccessBookRepository> _mockOpenAccessBookRepository;

        /// <summary>
        /// The mock publisher repository
        /// </summary>
        private Mock<IPublisherRepository> _mockPublisherRepository;

        /// <summary>
        /// The mock application user repository
        /// </summary>
        private Mock<IAppUserRepository> _mockAppUserRepository;

        /// <summary>
        /// The mock company repository
        /// </summary>
        private Mock<ICompanyRepository> _mockCompanyRepository;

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
            _mockNavigationParser = new Mock<INavigationParser>();
            _mockSolrDocumentParser = new Mock<ISolrDocumentParser>();
            _mockSubSiteInformation = new Mock<ISubSiteInformation>();
            _mockLogger = new Mock<ILogger>();
            _mockOpenAccessBookRepository = new Mock<IOpenAccessBookRepository>();
            _mockPublisherRepository = new Mock<IPublisherRepository>();
            _mockAppUserRepository = new Mock<IAppUserRepository>();
            _mockCompanyRepository = new Mock<ICompanyRepository>();
            var bookshopProviderUnitOfWork = new BookshopProviderUnitOfWork(_mockPublisherRepository.Object, _mockAppUserRepository.Object, _mockOpenAccessBookRepository.Object, _mockCompanyRepository.Object);
            _target = new BooksProvider(SubSiteCode.LegalIntelligence, MockSolrSearcher.Object, _mockNavigationParser.Object, _mockSolrDocumentParser.Object, _mockSubSiteInformation.Object, _mockLogger.Object, bookshopProviderUnitOfWork)
            {
                UiCultureCode = CultureCode.DutchNetherlands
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
        /// Scenario: Test method is verifying null request parameter test. 
        /// Expectation: Response should be null. 
        /// </summary>
        [TestMethod]
        public void GetAcademicBooksNullTest()
        {
            //Act
            var actual = _target.GetAcademicBooks(null);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test method is verifying the retrieval of buy-able books.
        /// Expectation: Result should be contained books items. 
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void GetBooksTest()
        {
            //Arrange
            var expectedLog = new List<ApplicationUsageLog>();
            var navigationGroups = new List<FilterGroup>
            {
                new FilterGroup
                {
                    Field = SearchIndex.Publisher,
                    DisplayText = "Publisher",
                    SortingPriority = 2,
                },
                new FilterGroup
                {
                    Field = SearchIndex.LawArea,
                    DisplayText = "LawArea",
                    SortingPriority = 3,
                }
            };
            var navigationResult = new NavigationResult();
            navigationResult.NavigationGroups.AddRange(navigationGroups);
            navigationGroups[0].NavigationItems.AddRange(new List<FilterItem>() { new FilterItem() { DisplayText = "Kluwer", Count = 10 } });
            navigationGroups[1].NavigationItems.AddRange(new List<FilterItem>()
            {
                new FilterItem() {DisplayText = "Bouwrecht", Count = 5},
                new FilterItem() {DisplayText = "Mededinging", Count = 5}
            });
            var bookshopRequest = new BooksRequest
            {
                StartOffset = 0,
                Sort = BookshopSortOrder.PublicationDateDesc,
                SearchText = "recht",
                Action = BookshopSearchAction.Search
            };
            MockSolrSearcher.SetupSequence(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(SolrBookDocuments).Returns(ImageDocuments);
            _mockNavigationParser.SetupGet(ex => ex.GroupSortingPriority).Returns(() => new Dictionary<string, int>());
            _mockNavigationParser.Setup(x => x.Parse(It.IsAny<SolrResult>())).Returns(navigationResult);
            _mockPublisherRepository.Setup(x => x.GetPublishersForAcademicBookshop()).Returns(new List<string>() { "Wolters Kluwer" });
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });
            _mockLogger.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>())).Callback((ApplicationUsageLog x) => { expectedLog.Add(x); });
            _mockLogger.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>())).Callback((ApplicationUsageLog y) => { expectedLog.Add(y); });
            _mockAppUserRepository.Setup(x => x.GetAffiliationTypeOfUser(It.IsAny<int>())).Returns(UserAffiliationData);
            _mockOpenAccessBookRepository.Setup(x => x.GetOpenAccessBooks(It.IsAny<string>())).Returns(OpenAccessBooks);

            //Act
            var actual = _target.GetAcademicBooks(bookshopRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(3, actual.Books.Count, "Book list count is not same");
            Assert.AreEqual(EventType.PerformSearchFromBookshopOrderPage, expectedLog[0].EventId);
            _mockLogger.Verify(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>()), Times.Exactly(1));
        }

        /// <summary>
        /// Scenario: Test method is verifying the retrieval of academic books with navigation filter.
        /// Expectation: Result should be contained books items. 
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void GetBooksNavigationFiltersTest()
        {
            //Arrange
            var expectedLog = new List<ApplicationUsageLog>();
            var navigationGroups = new List<FilterGroup>
            {
                new FilterGroup
                {
                    Field = SearchIndex.Publisher,
                    DisplayText = "Publisher",
                    SortingPriority = 2,
                },
                new FilterGroup
                {
                    Field = SearchIndex.LawArea,
                    DisplayText = "LawArea",
                    SortingPriority = 3,
                }
            };
            var navigationResult = new NavigationResult();
            navigationResult.NavigationGroups.AddRange(navigationGroups);
            navigationGroups[0].NavigationItems.AddRange(new List<FilterItem>() { new FilterItem() { DisplayText = "Kluwer", Count = 10 } });
            navigationGroups[1].NavigationItems.AddRange(new List<FilterItem>()
            {
                new FilterItem() {DisplayText = "Bouwrecht", Count = 5},
                new FilterItem() {DisplayText = "Mededinging", Count = 5}
            });
            var bookshopRequest = new BooksRequest
            {
                StartOffset = 0,
                Sort = BookshopSortOrder.PublicationDateDesc,
                Action = BookshopSearchAction.AdvanceNavigation
            };
            bookshopRequest.NavigationFilters.AddRange(new List<string> { "Publisher:Wolters Kluwer@@LawArea:Algemeen@@PublicationDateYear:2022" });
            MockSolrSearcher.SetupSequence(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(SolrBookDocuments).Returns(ImageDocuments);
            _mockNavigationParser.SetupGet(ex => ex.GroupSortingPriority).Returns(() => new Dictionary<string, int>());
            _mockNavigationParser.Setup(x => x.Parse(It.IsAny<SolrResult>())).Returns(navigationResult);
            _mockPublisherRepository.Setup(x => x.GetPublishersForAcademicBookshop()).Returns(new List<string>() { "Wolters Kluwer" });
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });
            _mockLogger.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>())).Callback((ApplicationUsageLog x) => { expectedLog.Add(x); });
            _mockLogger.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>())).Callback((ApplicationUsageLog y) => { expectedLog.Add(y); });
            _mockAppUserRepository.Setup(x => x.GetAffiliationTypeOfUser(It.IsAny<int>())).Returns(UserAffiliationData);
            _mockOpenAccessBookRepository.Setup(x => x.GetOpenAccessBooks(It.IsAny<string>())).Returns(OpenAccessBooks);

            //Act
            var actual = _target.GetAcademicBooks(bookshopRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(3, actual.Books.Count, "Book list count is not same");
            Assert.AreEqual(EventType.FilterAppliedFromBookshopOrderPage, expectedLog[0].EventId);
            _mockLogger.Verify(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>()), Times.Exactly(1));
        }

        /// <summary>
        /// Scenario: Test method is verifying the retrieval of book based on isbn search.
        /// Expectation: Result should be contained books items. 
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Isbn")]
        [TestMethod]
        public void IsbnSearchTest()
        {
            //Arrange
            var expectedLog = new List<ApplicationUsageLog>();
            var navigationGroups = new List<FilterGroup>
            {
                new FilterGroup
                {
                    Field = SearchIndex.Publisher,
                    DisplayText = "Publisher",
                    SortingPriority = 2,
                },
                new FilterGroup
                {
                    Field = SearchIndex.LawArea,
                    DisplayText = "LawArea",
                    SortingPriority = 3,
                }
            };
            var navigationResult = new NavigationResult();
            navigationResult.NavigationGroups.AddRange(navigationGroups);
            navigationGroups[0].NavigationItems.AddRange(new List<FilterItem>() { new FilterItem() { DisplayText = "Kluwer", Count = 10 } });
            navigationGroups[1].NavigationItems.AddRange(new List<FilterItem>()
            {
                new FilterItem() {DisplayText = "Bouwrecht", Count = 5},
                new FilterItem() {DisplayText = "Mededinging", Count = 5}
            });
            var bookshopRequest = new BooksRequest
            {
                StartOffset = 0,
                Sort = BookshopSortOrder.PublicationDateDesc,
                SearchText = "9789462511835",
                Action = BookshopSearchAction.Search
            };
            MockSolrSearcher.SetupSequence(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(IsbnBookResult).Returns(ImageDocuments);
            _mockNavigationParser.SetupGet(ex => ex.GroupSortingPriority).Returns(() => new Dictionary<string, int>());
            _mockNavigationParser.Setup(x => x.Parse(It.IsAny<SolrResult>())).Returns(navigationResult);
            _mockPublisherRepository.Setup(x => x.GetPublishersForAcademicBookshop()).Returns(new List<string>() { "Wolters Kluwer" });
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });
            _mockLogger.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>())).Callback((ApplicationUsageLog x) => { expectedLog.Add(x); });
            _mockLogger.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>())).Callback((ApplicationUsageLog y) => { expectedLog.Add(y); });
            _mockAppUserRepository.Setup(x => x.GetAffiliationTypeOfUser(It.IsAny<int>())).Returns(UserAffiliationData);
            _mockOpenAccessBookRepository.Setup(x => x.GetOpenAccessBooks(It.IsAny<string>())).Returns(OpenAccessBooks);

            //Act
            var actual = _target.GetAcademicBooks(bookshopRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.Books.Count, "Book list count is not same");
            Assert.AreEqual(EventType.PerformSearchFromBookshopOrderPage, expectedLog[0].EventId);
            _mockLogger.Verify(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>()), Times.Exactly(1));
        }

        /// <summary>
        /// Scenario: Test method is verifying the retrieval of selected book to add into a cart.
        /// Expectation: Result should be contained selected book. 
        /// </summary>
        [TestMethod]
        public void GetBookTest()
        {
            //Arrange
            MockSolrSearcher.SetupSequence(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(BookDocument);

            //Act
            var actual = _target.GetAcademicBook("9789013157017");

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test method is verifying null parameter.
        /// Expectation: Response returns null. 
        /// </summary>
        [TestMethod]
        public void GetBookNullableTest()
        {
            //Act
            var actual = _target.GetAcademicBook(null);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test method is verifying the retrieval of free teacher books.
        /// Expectation: Result should be contained books items. 
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void GetBookshopFreeTeacherBooksTest()
        {
            //Arrange
            var navigationGroups = new List<FilterGroup>
            {
                new FilterGroup
                {
                    Field = SearchIndex.IsbnIssn,
                    DisplayText = "Free Teacher Books",
                    SortingPriority = 1,
                },
                new FilterGroup
                {
                    Field = SearchIndex.Publisher,
                    DisplayText = "Publisher",
                    SortingPriority = 2,
                },
                new FilterGroup
                {
                    Field = SearchIndex.LawArea,
                    DisplayText = "LawArea",
                    SortingPriority = 3,
                }
            };
            var navigationResult = new NavigationResult();
            navigationResult.NavigationGroups.AddRange(navigationGroups);
            var bookshopRequest = new BooksRequest
            {
                StartOffset = 0,
                UserId = 1,
                Sort = BookshopSortOrder.PublicationDateDesc,
                Action = BookshopSearchAction.Search,
                CompanyId = 1
            };
            MockSolrSearcher.SetupSequence(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(SolrBookDocuments).Returns(ImageDocuments);
            _mockNavigationParser.SetupGet(ex => ex.GroupSortingPriority).Returns(() => new Dictionary<string, int>());
            _mockNavigationParser.Setup(x => x.Parse(It.IsAny<SolrResult>())).Returns(navigationResult);
            _mockPublisherRepository.Setup(x => x.GetPublishersForAcademicBookshop()).Returns(new List<string>() { "Wolters Kluwer" });
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });
            _mockAppUserRepository.Setup(x => x.GetAffiliationTypeOfUser(It.IsAny<int>())).Returns(UserAffiliationData);
            _mockOpenAccessBookRepository.Setup(x => x.GetOpenAccessBooks(It.IsAny<string>())).Returns(OpenAccessBooks);
            _mockCompanyRepository.Setup(x => x.GetCompanyType(It.IsAny<int>())).Returns(CompanyType.University);

            //Act
            var actual = _target.GetAcademicBooks(bookshopRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(3, actual.Books.Count);
            Assert.AreEqual(4, actual.Filters.Count);
            Assert.AreEqual(SearchIndex.IsbnIssn, actual.Filters.ElementAt(0).Field);
            Assert.AreEqual(1, actual.Filters.ElementAt(0).NavigationItems.Count);
        }

        /// <summary>
        /// Scenario: Test method is verifying the retrieval of academic books with free teacher books navigation filter.
        /// Expectation: Result should be contained books items. 
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void GetBooksFreeTeacherBooksNavigationFiltersTest()
        {
            //Arrange
            var navigationGroups = new List<FilterGroup>
            {
                new FilterGroup
                {
                    Field = SearchIndex.IsbnIssn,
                    DisplayText = TextResourceManager.GetResource(TextResourceKeys.BookshopFreeTeacherBooks, CultureCode.DutchNetherlands),
                    SortingPriority = 1,
                },
                new FilterGroup
                {
                    Field = SearchIndex.Publisher,
                    DisplayText = "Publisher",
                    SortingPriority = 2,
                },
                new FilterGroup
                {
                    Field = SearchIndex.LawArea,
                    DisplayText = "LawArea",
                    SortingPriority = 3,
                }
            };
            var navigationResult = new NavigationResult();
            navigationResult.NavigationGroups.AddRange(navigationGroups);
            var bookshopRequest = new BooksRequest
            {
                StartOffset = 0,
                UserId = 1,
                Sort = BookshopSortOrder.PublicationDateAsc,
                Action = BookshopSearchAction.AdvanceNavigation,
                CompanyId = 1
            };
            bookshopRequest.NavigationFilters.Add(string.Format(CultureInfo.InvariantCulture, "{0}:{1}", SearchIndex.IsbnIssn, FilterType.FreeTeacherBooks));
            bookshopRequest.NavigationFilters.AddRange(new List<string> { "Publisher:Wolters Kluwer@@LawArea:Algemeen@@PublicationDateYear:2022" });
            MockSolrSearcher.SetupSequence(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(SolrBookDocuments).Returns(ImageDocuments);
            _mockNavigationParser.SetupGet(ex => ex.GroupSortingPriority).Returns(() => new Dictionary<string, int>());
            _mockNavigationParser.Setup(x => x.Parse(It.IsAny<SolrResult>())).Returns(navigationResult);
            _mockPublisherRepository.Setup(x => x.GetPublishersForAcademicBookshop()).Returns(new List<string>() { "Wolters Kluwer" });
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });
            _mockAppUserRepository.Setup(x => x.GetAffiliationTypeOfUser(It.IsAny<int>())).Returns(UserAffiliationData);
            _mockOpenAccessBookRepository.Setup(x => x.GetOpenAccessBooks(It.IsAny<string>())).Returns(OpenAccessBooks);
            _mockCompanyRepository.Setup(x => x.GetCompanyType(It.IsAny<int>())).Returns(CompanyType.University);

            //Act
            var actual = _target.GetAcademicBooks(bookshopRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(3, actual.Books.Count);
            Assert.AreEqual(3, actual.Filters.Count);
            Assert.AreEqual(SearchIndex.IsbnIssn, actual.Filters.ElementAt(0).Field);
        }

        /// <summary>
        /// Scenario: Test method is verifying the Restricted free teacher books navigation filter for alumni company.
        /// Expectation: Result should be contained books items. 
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void RestrictedFreeTeacherBooksNavigationFiltersForAlumniCompanyTest()
        {
            //Arrange
            var navigationGroups = new List<FilterGroup>
            {
                new FilterGroup
                {
                    Field = SearchIndex.Publisher,
                    DisplayText = "Publisher",
                    SortingPriority = 2,
                },
                new FilterGroup
                {
                    Field = SearchIndex.LawArea,
                    DisplayText = "LawArea",
                    SortingPriority = 3,
                }
            };
            var navigationResult = new NavigationResult();
            navigationResult.NavigationGroups.AddRange(navigationGroups);
            var bookshopRequest = new BooksRequest
            {
                StartOffset = 0,
                UserId = 1,
                Sort = BookshopSortOrder.PublicationDateDesc,
                Action = BookshopSearchAction.AdvanceNavigation,
                CompanyId = 2
            };
            bookshopRequest.NavigationFilters.AddRange(new List<string> { "Publisher:Wolters Kluwer@@LawArea:Algemeen@@PublicationDateYear:2022" });
            MockSolrSearcher.SetupSequence(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(SolrBookDocuments).Returns(ImageDocuments);
            _mockNavigationParser.SetupGet(ex => ex.GroupSortingPriority).Returns(() => new Dictionary<string, int>());
            _mockNavigationParser.Setup(x => x.Parse(It.IsAny<SolrResult>())).Returns(navigationResult);
            _mockPublisherRepository.Setup(x => x.GetPublishersForAcademicBookshop()).Returns(new List<string>() { "Wolters Kluwer" });
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });
            _mockAppUserRepository.Setup(x => x.GetAffiliationTypeOfUser(It.IsAny<int>())).Returns(UserAffiliationData);
            _mockOpenAccessBookRepository.Setup(x => x.GetOpenAccessBooks(It.IsAny<string>())).Returns(OpenAccessBooks);
            _mockCompanyRepository.Setup(x => x.GetCompanyType(It.IsAny<int>())).Returns(CompanyType.Alumni);

            //Act
            var actual = _target.GetAcademicBooks(bookshopRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(3, actual.Books.Count);
            Assert.AreEqual(2, actual.Filters.Count);            
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the digibieb solr paid access documents.
        /// </summary>
        /// <value>
        /// The digibieb solr paid access documents.
        /// </value>
        private static SolrResult IsbnBookResult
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
                                new DocumentField(SearchIndex.Source, new[] {"Basisboek Socialezekerheidsrecht 2018 - druk1: onbekend"}),
                                new DocumentField(SearchIndex.IsbnIssn, "9789013150991"),
                                new DocumentField(SearchIndex.TitleText, "Basisboek Socialezekerheidsrecht 2018 - druk1: onbekend"),
                                new DocumentField(SearchIndex.SummaryText, "Basisboek Socialezekerheidsrecht 2018 wijst u als student of (rechts)hulpverlener gemakkelijk de weg binnen het lastige rechtsgebied dat socialezekerheidsrecht heet. De belangrijkste onderwerpen in de Nederlandse sociale zekerheid? en de aanpak hiervan door de (decentrale) overheid? komen aan bod. Het gaat dan om: kinderen, ouderdom, overlijden, gezondheid, zorg en ondersteuning, ziekte, arbeidsongeschiktheid, werkloosheid, behoeftigheid, re-integratie en handhaving. Vanuit de praktijkDe wet- en regelgeving in deze jaarlijkse uitgave gaat leven door de rijke casuïstiek. De auteur schreef de teksten vanuit de praktijk? dus met een duidelijk oog voor mogelijk lastige punten in wet- en regelgeving waar u onherroepelijk tegenaan loopt. Elk hoofdstuk is volgens een vast stramien opgebouwd: inleiding, uitvoering en aanvraag, voorwaarden, ingang, hoogte en duur, beëindiging, verplichtingen en jurisprudentie. Het eind van elk hoofdstuk bevat een korte samenvatting, gepresenteerd in overzichtelijke schema?s.Ten opzichte van de editie 2017 is wet- en regelgeving geactualiseerd en recente jurisprudentie toegevoegd, inclusief een aantal voorbeeldbeschikkingen. Met recht een praktisch, helder basisboek wanneer u studie- of beroepsmatig aan de slag wilt (of moet) met socialezekerheidsrecht."),
                                new DocumentField(SearchIndex.BookPrice, 100.00f)
                            }
                        }
                    }
                };
            }
        }

        /// <summary>
        /// Gets the solr book documents.
        /// </summary>
        /// <value>
        /// The solr book documents.
        /// </value>
        private static SolrResult SolrBookDocuments
        {
            get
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
                                new DocumentField(SearchIndex.AccessCode, new[] {"DIGIBIEB_9789013144592"}),
                                new DocumentField(SearchIndex.Authors, new[] {"Haas, F.J.P.M."}),
                                new DocumentField(SearchIndex.Source, new[] {"Bestuurlijke boeten in het belastingrecht - druk: onbekend"}),
                                new DocumentField(SearchIndex.IsbnIssn, "9789013144592"),
                                new DocumentField(SearchIndex.TitleText, "Bestuurlijke boeten in het belastingrecht - druk: onbekend"),
                                new DocumentField(SearchIndex.SummaryText, "Het erfrecht is voortdurend in beweging. Dit maakt het voor u een serieuze uitdaging om continu op de hoogte te blijven. Compendium Erfrecht helpt u daarbij. In deze uitgave vindt u een systematische uitwerking van het actuele erfrecht. Tevens vindt u per onderdeel kort aangegeven hoe de desbetreffende regel onder oud recht luidde. Zo ziet u in een handomdraai wat er is veranderd. Het erfrecht verhelderdDe bundel staat stil bij de nalatenschap als gemeenschap, waaronder de problematiek van de verdeling daarvan. Net als in eerdere drukken van dit compendium wordt ten slotte een hoofdstuk gewijd aan de belasting die geheven wordt ter zake van erfrechtelijke verkrijgingen, te weten de erfbelasting. Verwijzingen naar literatuur en jurisprudentie maken dit compendium een compleet naslagwerk en kunnen tevens het startpunt vormen naar meer gespecialiseerde erfrechtelijke literatuur. Dit maakt de bundel uitermate geschikt voor zowel studie als praktijk."),
                                new DocumentField(SearchIndex.BookPrice, 150f)
                            }
                        },
                        new SolrDocument
                        {
                            Fields = new List<DocumentField>
                            {
                                new DocumentField(SearchIndex.Publisher, "Kluwer"),
                                new DocumentField(SearchIndex.LawArea, new[] {"Bank- en effectenrecht"}),
                                new DocumentField(SearchIndex.AccessCode, new[] {"DIGIBIEB_9789013144593"}),
                                new DocumentField(SearchIndex.Authors, new[] {"Haas, F.J.P.M."}),
                                new DocumentField(SearchIndex.Source, new[] {"Bestuurlijke boeten in het belastingrecht - druk: onbekend"}),
                                new DocumentField(SearchIndex.IsbnIssn, "9789013144593"),
                                new DocumentField(SearchIndex.TitleText, "Bestuurlijke boeten in het belastingrecht - druk: onbekend"),
                                new DocumentField(SearchIndex.SummaryText, "Het erfrecht is voortdurend in beweging. Dit maakt het voor u een serieuze uitdaging om continu op de hoogte te blijven. Compendium Erfrecht helpt u daarbij. In deze uitgave vindt u een systematische uitwerking van het actuele erfrecht. Tevens vindt u per onderdeel kort aangegeven hoe de desbetreffende regel onder oud recht luidde. Zo ziet u in een handomdraai wat er is veranderd. Het erfrecht verhelderdDe bundel staat stil bij de nalatenschap als gemeenschap, waaronder de problematiek van de verdeling daarvan. Net als in eerdere drukken van dit compendium wordt ten slotte een hoofdstuk gewijd aan de belasting die geheven wordt ter zake van erfrechtelijke verkrijgingen, te weten de erfbelasting. Verwijzingen naar literatuur en jurisprudentie maken dit compendium een compleet naslagwerk en kunnen tevens het startpunt vormen naar meer gespecialiseerde erfrechtelijke literatuur. Dit maakt de bundel uitermate geschikt voor zowel studie als praktijk."),
                                new DocumentField(SearchIndex.BookPrice, 0.01f)
                            }
                        }
                    },
                    FacetFields = new Dictionary<string, ICollection<KeyValuePair<string, int>>>
                    {
                        {
                            SearchIndex.Publisher,
                            new List<KeyValuePair<string, int>>
                            {
                                new KeyValuePair<string, int>("Kluwer", 5)
                            }
                        },
                        {
                            SearchIndex.LawArea,
                            new List<KeyValuePair<string, int>>
                            {
                                new KeyValuePair<string, int>("Bank- en effectenrecht", 4)
                            }
                        }
                    },
                    JsonFacet = new JsonFacetResult
                    {
                        Facets = new Dictionary<string, JsonFacet>
                        {
                            {
                                "PublicationYearGroup$2010-heden", new JsonFacet {Count = 3}
                            },
                        }
                    }
                };
            }
        }

        /// <summary>
        /// Gets the book document.
        /// </summary>
        /// <value>
        /// The book document.
        /// </value>
        private static SolrResult BookDocument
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
                                new DocumentField(SearchIndex.Source, new[] {"Met recht bevlogen: liber amicorum mr. Eduard van Staden ten Brink - druk: 1 - 2017"}),
                                new DocumentField(SearchIndex.IsbnIssn, "9789013150991"),
                                new DocumentField(SearchIndex.TitleText, "Basisboek Socialezekerheidsrecht 2018 - druk: onbekend"),
                                new DocumentField(SearchIndex.SummaryText, "Basisboek Socialezekerheidsrecht 2018 wijst u als student of (rechts)hulpverlener gemakkelijk de weg binnen het lastige rechtsgebied dat socialezekerheidsrecht heet. De belangrijkste onderwerpen in de Nederlandse sociale zekerheid? en de aanpak hiervan door de (decentrale) overheid? komen aan bod. Het gaat dan om: kinderen, ouderdom, overlijden, gezondheid, zorg en ondersteuning, ziekte, arbeidsongeschiktheid, werkloosheid, behoeftigheid, re-integratie en handhaving. Vanuit de praktijkDe wet- en regelgeving in deze jaarlijkse uitgave gaat leven door de rijke casuïstiek. De auteur schreef de teksten vanuit de praktijk? dus met een duidelijk oog voor mogelijk lastige punten in wet- en regelgeving waar u onherroepelijk tegenaan loopt. Elk hoofdstuk is volgens een vast stramien opgebouwd: inleiding, uitvoering en aanvraag, voorwaarden, ingang, hoogte en duur, beëindiging, verplichtingen en jurisprudentie. Het eind van elk hoofdstuk bevat een korte samenvatting, gepresenteerd in overzichtelijke schema?s.Ten opzichte van de editie 2017 is wet- en regelgeving geactualiseerd en recente jurisprudentie toegevoegd, inclusief een aantal voorbeeldbeschikkingen. Met recht een praktisch, helder basisboek wanneer u studie- of beroepsmatig aan de slag wilt (of moet) met socialezekerheidsrecht."),
                                new DocumentField(SearchIndex.BookPrice, 100.00f)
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
                    NumberFound = 3,
                    Documents = new List<SolrDocument>
                    {
                        new SolrDocument
                        {
                            Fields = new List<DocumentField>
                            {
                                new DocumentField(SearchIndex.IsbnIssn, "9789013150991"),
                                new DocumentField(SearchIndex.Id, "12345")
                            }
                        },
                        new SolrDocument
                        {
                            Fields = new List<DocumentField>
                            {
                                new DocumentField(SearchIndex.IsbnIssn, "9789013144592"),
                                new DocumentField(SearchIndex.Id, "12346")
                            }
                        },
                        new SolrDocument
                        {
                            Fields = new List<DocumentField>
                            {
                                new DocumentField(SearchIndex.IsbnIssn, "9789013144593")
                            }
                        }
                    }
                };
            }
        }

        /// <summary>
        /// Gets the open access books.
        /// </summary>
        /// <value>
        /// The open access books.
        /// </value>
        private static ICollection<OpenAccessBookDTO> OpenAccessBooks
        {
            get
            {
                var openAccessBooks = new List<OpenAccessBookDTO>
                {
                    new OpenAccessBookDTO
                    {
                        Id = 1,
                        Isbn = "9789013164213",
                        AccessType = OpenAccessType.All
                    },
                    new OpenAccessBookDTO
                    {
                        Id = 2,
                        Isbn = "9789012397162",
                        AccessType = OpenAccessType.Student
                    },
                    new OpenAccessBookDTO
                    {
                        Id = 3,
                        Isbn = "9789012399050",
                        AccessType = OpenAccessType.Employee
                    },
                    new OpenAccessBookDTO
                    {
                        Id = 4,
                        Isbn = "9789013150991",
                        AccessType = OpenAccessType.Teacher
                    }
                };
                return openAccessBooks;
            }
        }

        /// <summary>
        /// Gets the user affiliation data.
        /// </summary>
        /// <value>
        /// The user affiliation data.
        /// </value>
        private static AppUserDTO UserAffiliationData => new AppUserDTO
        {
            AffiliationType = UniversityAffiliationType.Employee,
            UniversityEmployeeType = UniversityEmployeeType.Teacher
        };

        #endregion
    }
}
