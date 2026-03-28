using LI.BusinessLayer.Digibieb;
using LI.BusinessLayer.Logging;
using LI.BusinessLayer.Logging.Data;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.BusinessLayer.User;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.Library;
using LI.Core.Common.RegularExpressions;
using LI.Core.Extensions;
using LI.Core.Search.Navigation;
using LI.Core.Solr.Field;
using LI.Data.Entity.DTO;
using LI.Data.Repository.AccessCode;
using LI.Data.Repository.Company;
using LI.Data.Repository.Document;
using LI.Data.Repository.Publisher;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.Digibieb;
using LI.Model.BusinessModel.Digibieb.DigibiebNavigation;
using LI.SolrClient.Configuration;
using LI.SolrClient.Results;
using LI.SolrClient.Search;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;

namespace LI.BusinessLayer.Test.Digibieb
{

    /// <summary>
    /// Digibieb bookshop provider test class
    /// </summary>
    [SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
    [TestClass]
    public class DigibiebBookshopProviderTest : TestBase
    {

        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IDigibiebBookshopProvider _target;

        /// <summary>
        /// The mock book license repository
        /// </summary>
        private Mock<IBookLicenseRepository> _mockBookLicenseRepository;

        /// <summary>
        /// The mock company access repository
        /// </summary>
        private Mock<ICompanyAccessRepository> _mockCompanyAccessRepository;

        /// <summary>
        /// The mock book reading lock repository
        /// </summary>
        private Mock<IBookReadingLockRepository> _mockBookReadingLockRepository;

        /// <summary>
        /// The mock application user repository
        /// </summary>
        private Mock<IAppUserRepository> _mockAppUserRepository;

        /// <summary>
        /// The mock company repository
        /// </summary>
        private Mock<ICompanyRepository> _mockCompanyRepository;

        /// <summary>
        /// The digibieb unit of work
        /// </summary>
        private IDigibiebUnitOfWork _digibiebUnitOfWork;

        /// <summary>
        /// The book purchase repository
        /// </summary>
        private Mock<IBookPurchaseRepository> _mockBookPurchaseRepository;

        /// <summary>
        /// The mock company site access repository
        /// </summary>
        private Mock<ICompanySiteAccessRepository> _mockCompanySiteAccessRepository;

        /// <summary>
        /// The mock access code repository
        /// </summary>
        private Mock<IAccessCodeRepository> _mockAccessCodeRepository;

        /// <summary>
        /// The mock knowhow customer integration repository
        /// </summary>
        private Mock<IKnowhowCustomerIntegrationRepository> _mockKnowhowCustomerIntegrationRepository;

        /// <summary>
        /// The mock publisher repository
        /// </summary>
        private Mock<IPublisherRepository> _mockPublisherRepository;

        /// <summary>
        /// The mock authorize
        /// </summary>
        private Mock<IAuthorizer> _mockAuthorizer;

        /// <summary>
        /// The mock library credit repository
        /// </summary>
        private Mock<ILibraryCreditRepository> _mockLibraryCreditRepository;

        /// <summary>
        /// The mock book contract repository
        /// </summary>
        private Mock<IBookContractRepository> _mockBookContractRepository;

        /// <summary>
        /// The mock library book parser
        /// </summary>
        private Mock<ILibraryBookParser> _mockLibraryBookParser;

        /// <summary>
        /// The mock logger
        /// </summary>
        private Mock<ILogger> _mockLogger;

        /// <summary>
        /// The mock navigation parser
        /// </summary>
        private Mock<IDigibiebNavigationParser> _mockNavigationParser;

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
            _mockAuthorizer = new Mock<IAuthorizer>();
            _mockBookLicenseRepository = new Mock<IBookLicenseRepository>();
            _mockCompanyAccessRepository = new Mock<ICompanyAccessRepository>();
            _mockBookReadingLockRepository = new Mock<IBookReadingLockRepository>();
            _mockAppUserRepository = new Mock<IAppUserRepository>();
            _mockCompanyRepository = new Mock<ICompanyRepository>();
            _mockBookPurchaseRepository = new Mock<IBookPurchaseRepository>();
            _mockCompanySiteAccessRepository = new Mock<ICompanySiteAccessRepository>();
            _mockAccessCodeRepository = new Mock<IAccessCodeRepository>();
            _mockKnowhowCustomerIntegrationRepository = new Mock<IKnowhowCustomerIntegrationRepository>();
            _mockPublisherRepository = new Mock<IPublisherRepository>();
            _mockLibraryCreditRepository = new Mock<ILibraryCreditRepository>();
            _mockBookContractRepository = new Mock<IBookContractRepository>();
            _mockLibraryBookParser = new Mock<ILibraryBookParser>();
            _mockLogger = new Mock<ILogger>();
            _digibiebUnitOfWork = new DigibiebUnitOfWork(_mockBookLicenseRepository.Object, _mockCompanyAccessRepository.Object, _mockBookReadingLockRepository.Object, _mockAppUserRepository.Object, _mockCompanyRepository.Object, _mockBookPurchaseRepository.Object, _mockCompanySiteAccessRepository.Object, _mockAccessCodeRepository.Object, _mockKnowhowCustomerIntegrationRepository.Object, _mockPublisherRepository.Object, _mockLibraryCreditRepository.Object, _mockBookContractRepository.Object);
            _mockNavigationParser = new Mock<IDigibiebNavigationParser>();
            _target = new DigibiebBookshopProvider(SubSiteCode.LegalIntelligence, _digibiebUnitOfWork, MockSolrSearcher.Object, _mockAuthorizer.Object, _mockLibraryBookParser.Object, _mockLogger.Object, _mockNavigationParser.Object)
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
        /// Scenario: Test method is  verifying null request parameter test. 
        /// Expectation: Result should be not contain any book item. 
        /// </summary>
        [TestMethod]
        public void GetBuyableBooksNullTest()
        {
            //Act
            var actual = _target.GetBooks(null);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test method verify retrieval of purchased books. 
        /// Expectation: Result should be contained purchased book items. 
        /// </summary>
        [SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void GetBooksTest()
        {
            //Arrange
            var digibiebBookshopRequest = new DigibiebBookshopRequest
            {
                CompanyId = 1,
                StartOffset = 0,
                Sort = LibrarySortOrder.PublicationDateDesc
            };
            digibiebBookshopRequest.NavigationFilters.AddRange(new List<string> { "LibraryFilter:*" });
            _mockAccessCodeRepository.Setup(x => x.GetDigibiebAccessCodes()).Returns(AccessCodes);
            _mockCompanyRepository.Setup(x => x.GetCompanyNameById(It.IsAny<int>())).Returns("User Company");
            _mockCompanySiteAccessRepository.Setup(x => x.GetSubSiteAccessByCompany(It.IsAny<int>())).Returns(MultipleSubSiteAccess);
            _mockLibraryBookParser.SetupAllProperties();
            _mockLibraryBookParser.Setup(x => x.Reset());
            _mockLibraryBookParser.Setup(x => x.GetBooks(It.IsAny<int>(), It.IsAny<int>()));
            _mockBookPurchaseRepository.Setup(x => x.GetBookByCompany(It.IsAny<int>(), null)).Returns(BookPurchasedDetails.Clone());
            MockSolrSearcher.SetupSequence(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(DigibiebAccessDocuments).Returns(ImageDocuments);
            _mockCompanyAccessRepository.Setup(x => x.GetAssignedDigibiebAccessCodesByCompany(It.IsAny<int>())).Returns(new List<Data.Entity.AccessCode>());
            _mockLibraryBookParser.Setup(x => x.Parse(It.IsAny<int?>(), It.IsAny<SolrResult>(), It.IsAny<DigibiebBookshopResponse>(), It.IsAny<ICollection<AccessCodesDTO>>(), It.IsAny<ICollection<Data.Entity.AccessCode>>(), It.IsAny<ICollection<Model.BusinessModel.SearchV2.Document>>())).Callback(
                (int? compId, SolrResult solrResult, DigibiebBookshopResponse digibiebResponse, ICollection<AccessCodesDTO> accesscode, ICollection<Data.Entity.AccessCode> assignedAccessCode, ICollection<Model.BusinessModel.SearchV2.Document> documents) => digibiebResponse.Books.AddRange(
                    new List<DigibiebBook>
                    {
                        new DigibiebBook {CoverImageDocumentId = "12345", Publisher = "Kluwer"},
                        new DigibiebBook {CoverImageDocumentId = "12346", Publisher = "SDU", IsCreditExist = true},
                        new DigibiebBook {CoverImageDocumentId = "12345"}
                    }));
            _mockLibraryCreditRepository.Setup(x => x.GetRemainingCreditAmount(It.IsAny<int>())).Returns(RemainingLibraryCredits);
            _mockBookContractRepository.Setup(x => x.IsExist(It.IsAny<int>(), It.IsAny<string>())).Returns(false);
            _mockLibraryCreditRepository.Setup(x => x.IsExistCreditOnOrder(It.IsAny<int>(), It.IsAny<string>())).Returns(true);
            _mockLibraryBookParser.SetupGet(ex => ex.DigibiebAllottedBooks).Returns(() => BookPurchasedDetails.Tables[0].AsEnumerable().Select(x => new BookPurchaseDTO { Reference = x.Field<string>("Reference"), SourceId = x.Field<int?>("SourceId"), Price = x.Field<decimal>("Price"), BookPrice = x.Field<decimal?>("Price"), License = x.Field<int>("License"), PurchaseOn = x.Field<DateTime?>("PurchasedDate"), AddedFrom = x.Field<string>("AddedFrom") }).ToList());
            _mockLibraryBookParser.SetupGet(ex => ex.BooksPurchasedFromShop).Returns(() => new List<int?> { 1, 22 });
            _mockNavigationParser.SetupGet(ex => ex.GroupSortingPriority).Returns(() => new Dictionary<string, int>());
            //Act
            var actual = _target.GetBooks(digibiebBookshopRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(3, actual.Books.Count, "Book list count is not same");

        }

        /// <summary>
        /// Scenario: Test method verify retrieval of purchased books when no access code exist in database. 
        /// Expectation: Result should not contain any book related items.
        /// </summary>
        [SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void GetBooksWhenNoLibraryAccessCodeTest()
        {
            //Arrange
            var digibiebBookshopRequest = new DigibiebBookshopRequest
            {
                CompanyId = 1,
                StartOffset = 0,
                Sort = LibrarySortOrder.PublicationDateAsc
            };
            _mockAccessCodeRepository.Setup(x => x.GetDigibiebAccessCodes()).Returns(new List<AccessCodesDTO>());
            _mockLibraryBookParser.Setup(x => x.Parse(It.IsAny<int?>(), It.IsAny<SolrResult>(), It.IsAny<DigibiebBookshopResponse>(), It.IsAny<ICollection<AccessCodesDTO>>(), It.IsAny<ICollection<Data.Entity.AccessCode>>(), It.IsAny<ICollection<Model.BusinessModel.SearchV2.Document>>())).Callback(
                (int? compId, SolrResult solrResult, DigibiebBookshopResponse digibiebResponse, ICollection<AccessCodesDTO> accessCodes, ICollection<Data.Entity.AccessCode> assignedAccessCode, ICollection<Model.BusinessModel.SearchV2.Document> documents) => digibiebResponse.Books.AddRange(
                    new List<DigibiebBook>()));
            _mockLibraryBookParser.Setup(x => x.Parse(It.IsAny<int?>(), It.IsAny<SolrResult>(), It.IsAny<DigibiebBookshopResponse>(), It.IsAny<ICollection<AccessCodesDTO>>(), It.IsAny<ICollection<Data.Entity.AccessCode>>(), It.IsAny<ICollection<Model.BusinessModel.SearchV2.Document>>())).Callback(
                (int? compId, SolrResult solrResult, DigibiebBookshopResponse digibiebResponse, ICollection<AccessCodesDTO> accessCodes, ICollection<Data.Entity.AccessCode> assignedAccessCode, ICollection<Model.BusinessModel.SearchV2.Document> documents) => digibiebResponse.LibraryCredits.AddRange(
                    new List<LibraryCredit>()));
            _mockNavigationParser.SetupGet(ex => ex.GroupSortingPriority).Returns(() => GroupSortingPriority);
            //Act
            var actual = _target.GetBooks(digibiebBookshopRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Books.Count, "Book list count is not same");
            Assert.AreEqual(0, actual.LibraryCredits.Count);
        }

        /// <summary>
        /// Scenario: Test method verify retrieval of purchased books. 
        /// Expectation: Result should be contained purchased book items. 
        /// </summary>
        [SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void GetPurchasedBooksTest()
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
            _mockLibraryBookParser.SetupAllProperties();
            _mockLibraryBookParser.Setup(x => x.Reset());
            _mockLibraryBookParser.Setup(x => x.GetBooks(It.IsAny<int>(), It.IsAny<int?>()));
            var digibiebBookshopRequest = new DigibiebBookshopRequest
            {
                CompanyId = 1,
                StartOffset = 0,
                Sort = LibrarySortOrder.SourceTitle
            };
            _mockAccessCodeRepository.Setup(x => x.GetDigibiebAccessCodes()).Returns(AccessCodes);
            _mockCompanyRepository.Setup(x => x.GetCompanyNameById(It.IsAny<int>())).Returns("User Company");
            _mockCompanySiteAccessRepository.Setup(x => x.GetSubSiteAccessByCompany(It.IsAny<int>())).Returns(MultipleSubSiteAccess);
            _mockBookPurchaseRepository.Setup(x => x.GetBookByCompany(It.IsAny<int>(), null)).Returns(BookPurchasedDetails);
            MockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(DigibiebSolrPaidAccessDocuments);
            _mockCompanyAccessRepository.Setup(x => x.GetAssignedDigibiebAccessCodesByCompany(It.IsAny<int>())).Returns(new List<Data.Entity.AccessCode>
            {
                new Data.Entity.AccessCode {AccessCode1 = "DIGIBIEB_9789013150991", AccessCodeID = 3957}
            });

            _mockLibraryBookParser.Setup(x => x.Parse(It.IsAny<int?>(), It.IsAny<SolrResult>(), It.IsAny<DigibiebBookshopResponse>(), It.IsAny<ICollection<AccessCodesDTO>>(), It.IsAny<ICollection<Data.Entity.AccessCode>>(), It.IsAny<ICollection<Model.BusinessModel.SearchV2.Document>>())).Callback(
                (int? compId, SolrResult solrResult, DigibiebBookshopResponse digibiebResponse, ICollection<AccessCodesDTO> accessCodes, ICollection<Data.Entity.AccessCode> assignedAccessCode, ICollection<Model.BusinessModel.SearchV2.Document> documents) => digibiebResponse.Books.AddRange(
                    new List<DigibiebBook>
                    {
                        new DigibiebBook {CoverImageDocumentId = "12345", Publisher = "Kluwer"},
                        new DigibiebBook {CoverImageDocumentId = "12346", Publisher = "SDU",IsCreditExist =true},
                        new DigibiebBook {CoverImageDocumentId = "12345"}
                    }));
            _mockNavigationParser.SetupGet(ex => ex.GroupSortingPriority).Returns(() => GroupSortingPriority);
            _mockNavigationParser.Setup(x => x.Parse(It.IsAny<SolrResult>())).Returns(navigationResult);

            //Act
            var actual = _target.GetBooks(digibiebBookshopRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(3, actual.Books.Count, "Book list count is not same");
            Assert.AreEqual(2, actual.NavigationGroup.Count, "Navigation group count is not same");
        }

        /// <summary>
        /// Scenario: Test method for getting digibieb book list of kluwer publisher. 
        /// Expectation: Result should not be null and should return kluwer publisher books. 
        /// </summary>
        [SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void NavigationFilterPublisherNameTest()
        {
            //Arrange
            var digibiebBookshopRequest = new DigibiebBookshopRequest
            {
                CompanyId = 1,
                StartOffset = 0,
                Sort = LibrarySortOrder.PublicationDateDesc
            };
            digibiebBookshopRequest.NavigationFilters.AddRange(new List<string> { "Publisher:Kluwer" });
            _mockAccessCodeRepository.Setup(x => x.GetDigibiebAccessCodes()).Returns(AccessCodes);
            _mockCompanyRepository.Setup(x => x.GetCompanyNameById(It.IsAny<int>())).Returns("User Company");
            _mockCompanySiteAccessRepository.Setup(x => x.GetSubSiteAccessByCompany(It.IsAny<int>())).Returns(MultipleSubSiteAccess);
            _mockBookPurchaseRepository.Setup(x => x.GetBookByCompany(It.IsAny<int>(), null)).Returns(BookPurchasedDetails.Clone());
            MockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(DigibiebAccessDocuments);
            _mockCompanyAccessRepository.Setup(x => x.GetAssignedDigibiebAccessCodesByCompany(It.IsAny<int>())).Returns(new List<Data.Entity.AccessCode>());
            _mockLibraryBookParser.Setup(x => x.Parse(It.IsAny<int?>(), It.IsAny<SolrResult>(), It.IsAny<DigibiebBookshopResponse>(), It.IsAny<ICollection<AccessCodesDTO>>(), It.IsAny<ICollection<Data.Entity.AccessCode>>(), It.IsAny<ICollection<Model.BusinessModel.SearchV2.Document>>())).Callback(
                (int? compId, SolrResult solrResult, DigibiebBookshopResponse digibiebResponse, ICollection<AccessCodesDTO> accessCodes, ICollection<Data.Entity.AccessCode> assignedAccessCode, ICollection<Model.BusinessModel.SearchV2.Document> documents) => digibiebResponse.Books.AddRange(
                    new List<DigibiebBook>
                    {
                        new DigibiebBook {CoverImageDocumentId = "12345", Publisher = "Kluwer"},
                        new DigibiebBook {CoverImageDocumentId = "12346", Publisher = "SDU",IsCreditExist =true},
                        new DigibiebBook {CoverImageDocumentId = "12345"}
                    }));
            _mockNavigationParser.SetupGet(ex => ex.GroupSortingPriority).Returns(() => GroupSortingPriority);
            //Act
            var actual = _target.GetBooks(digibiebBookshopRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(3, actual.Books.Count, "Book list count is not same");
        }

        /// <summary>
        /// Scenario: Test method for getting digibieb book list of Bank- en effectenrecht law. 
        /// Expectation: Result should not be null and should return Bank- en effectenrecht law books. 
        /// </summary>
        [SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void NavigationFilterLawTest()
        {
            //Arrange
            var digibiebBookshopRequest = new DigibiebBookshopRequest
            {
                CompanyId = 1,
                StartOffset = 0,
                Sort = LibrarySortOrder.PublicationDateDesc
            };
            digibiebBookshopRequest.NavigationFilters.AddRange(new List<string> { "LawArea:Bank- en effectenrecht" });
            _mockAccessCodeRepository.Setup(x => x.GetDigibiebAccessCodes()).Returns(AccessCodes);
            _mockCompanyRepository.Setup(x => x.GetCompanyNameById(It.IsAny<int>())).Returns("User Company");
            _mockCompanySiteAccessRepository.Setup(x => x.GetSubSiteAccessByCompany(It.IsAny<int>())).Returns(MultipleSubSiteAccess);
            _mockBookPurchaseRepository.Setup(x => x.GetBookByCompany(It.IsAny<int>(), null)).Returns(BookPurchasedDetails.Clone());
            MockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(DigibiebAccessDocuments);
            _mockCompanyAccessRepository.Setup(x => x.GetAssignedDigibiebAccessCodesByCompany(It.IsAny<int>())).Returns(new List<Data.Entity.AccessCode>());
            _mockLibraryBookParser.Setup(x => x.Parse(It.IsAny<int?>(), It.IsAny<SolrResult>(), It.IsAny<DigibiebBookshopResponse>(), It.IsAny<ICollection<AccessCodesDTO>>(), It.IsAny<ICollection<Data.Entity.AccessCode>>(), It.IsAny<ICollection<Model.BusinessModel.SearchV2.Document>>())).Callback(
                (int? compId, SolrResult solrResult, DigibiebBookshopResponse digibiebResponse, ICollection<AccessCodesDTO> accessCodes, ICollection<Data.Entity.AccessCode> assignedAccessCode, ICollection<Model.BusinessModel.SearchV2.Document> documents) => digibiebResponse.Books.AddRange(
                    new List<DigibiebBook>
                    {
                        new DigibiebBook {CoverImageDocumentId = "12345", Publisher = "Kluwer"},
                        new DigibiebBook {CoverImageDocumentId = "12346", Publisher = "SDU",IsCreditExist =true},
                        new DigibiebBook {CoverImageDocumentId = "12345"}
                    }));
            _mockNavigationParser.SetupGet(ex => ex.GroupSortingPriority).Returns(() => GroupSortingPriority);

            //Act
            var actual = _target.GetBooks(digibiebBookshopRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(3, actual.Books.Count, "Book list count is not same");

        }

        /// <summary>
        /// Scenario: Test method for getting digibieb book list of Boetzelaer search. 
        /// Expectation: Result should not be null and should return Boetzelaer search related books. 
        /// </summary>
        [SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void NavigationFilterSearchTest()
        {
            //Arrange
            var digibiebBookshopRequest = new DigibiebBookshopRequest
            {
                CompanyId = 1,
                StartOffset = 0,
                SearchText = "Boetzelaer",
                Sort = LibrarySortOrder.PublicationDateDesc
            };
            _mockAccessCodeRepository.Setup(x => x.GetDigibiebAccessCodes()).Returns(AccessCodes);
            _mockCompanyRepository.Setup(x => x.GetCompanyNameById(It.IsAny<int>())).Returns("User Company");
            _mockCompanySiteAccessRepository.Setup(x => x.GetSubSiteAccessByCompany(It.IsAny<int>())).Returns(MultipleSubSiteAccess);
            _mockBookPurchaseRepository.Setup(x => x.GetBookByCompany(It.IsAny<int>(), null)).Returns(BookPurchasedDetails.Clone());
            MockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(AuthorSearchDocuments);
            _mockCompanyAccessRepository.Setup(x => x.GetAssignedDigibiebAccessCodesByCompany(It.IsAny<int>())).Returns(new List<Data.Entity.AccessCode>());
            _mockLibraryBookParser.Setup(x => x.Parse(It.IsAny<int?>(), It.IsAny<SolrResult>(), It.IsAny<DigibiebBookshopResponse>(), It.IsAny<ICollection<AccessCodesDTO>>(), It.IsAny<ICollection<Data.Entity.AccessCode>>(), It.IsAny<ICollection<Model.BusinessModel.SearchV2.Document>>())).Callback(
                (int? compId, SolrResult solrResult, DigibiebBookshopResponse digibiebResponse, ICollection<AccessCodesDTO> accessCodes, ICollection<Data.Entity.AccessCode> assignedAccessCode, ICollection<Model.BusinessModel.SearchV2.Document> documents) => digibiebResponse.Books.AddRange(
                    new List<DigibiebBook>
                    {
                        new DigibiebBook {CoverImageDocumentId = "12345", Publisher = "Kluwer"}
                    }));

            _mockLogger.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>())).Verifiable();
            _mockNavigationParser.SetupGet(ex => ex.GroupSortingPriority).Returns(() => GroupSortingPriority);
            //Act
            var actual = _target.GetBooks(digibiebBookshopRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.Books.Count, "Book list count is not same");
            _mockLogger.Verify(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method for getting digibieb book list of kluwer publisher. 
        /// Expectation: Result should not be null and should return kluwer publisher books. 
        /// </summary>
        [SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void NavigationFilterPaidTest()
        {
            //Arrange
            var digibiebBookshopRequest = new DigibiebBookshopRequest
            {
                CompanyId = 1,
                StartOffset = 0,
                Sort = LibrarySortOrder.PublicationDateDesc
            };
            digibiebBookshopRequest.NavigationFilters.AddRange(new List<string> { "LibraryFilter:*" });
            _mockAccessCodeRepository.Setup(x => x.GetDigibiebAccessCodes()).Returns(AccessCodes);
            _mockCompanyRepository.Setup(x => x.GetCompanyNameById(It.IsAny<int>())).Returns("User Company");
            _mockCompanySiteAccessRepository.Setup(x => x.GetSubSiteAccessByCompany(It.IsAny<int>())).Returns(MultipleSubSiteAccess);
            _mockBookPurchaseRepository.Setup(x => x.GetBookByCompany(It.IsAny<int>(), null)).Returns(BookPurchasedDetails);
            MockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(DigibiebPaidAccessDocuments);
            _mockCompanyAccessRepository.Setup(x => x.GetAssignedDigibiebAccessCodesByCompany(It.IsAny<int>())).Returns(new List<Data.Entity.AccessCode>
            {
                new Data.Entity.AccessCode {AccessCode1 = "DIGIBIEB_9789013150991", AccessCodeID = 3957}
            });
            _mockLibraryBookParser.Setup(x => x.Parse(It.IsAny<int?>(), It.IsAny<SolrResult>(), It.IsAny<DigibiebBookshopResponse>(), It.IsAny<ICollection<AccessCodesDTO>>(), It.IsAny<ICollection<Data.Entity.AccessCode>>(), It.IsAny<ICollection<Model.BusinessModel.SearchV2.Document>>())).Callback(
                (int? compId, SolrResult solrResult, DigibiebBookshopResponse digibiebResponse, ICollection<AccessCodesDTO> accessCodes, ICollection<Data.Entity.AccessCode> assignedAccessCode, ICollection<Model.BusinessModel.SearchV2.Document> documents) => digibiebResponse.Books.AddRange(
                    new List<DigibiebBook>
                    {
                        new DigibiebBook {CoverImageDocumentId = "12345", Publisher = "Kluwer"}
                    }));
            _mockNavigationParser.SetupGet(ex => ex.GroupSortingPriority).Returns(() => GroupSortingPriority);
            //Act
            var actual = _target.GetBooks(digibiebBookshopRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.Books.Count, "Book list count is not same");

        }

        /// <summary>
        /// Scenario: Test method is getting digibieb book list of kluwer publisher. 
        /// Expectation: Result should not be null and should return kluwer publisher books. 
        /// </summary>
        [SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void NavigationFilterWeeklyTest()
        {
            //Arrange
            var digibiebBookshopRequest = new DigibiebBookshopRequest
            {
                CompanyId = 1,
                StartOffset = 0,
                Sort = LibrarySortOrder.PublicationDateDesc
            };
            digibiebBookshopRequest.NavigationFilters.AddRange(new List<string> { DigibiebShopFilterType.RecentlyAdded + NavigationSeparator.FieldValueSeparator + DigibiebShopFilterType.RecentlyAddedWeeklyBooks });
            _mockAccessCodeRepository.Setup(x => x.GetDigibiebAccessCodes()).Returns(AccessCodes);
            _mockCompanyRepository.Setup(x => x.GetCompanyNameById(It.IsAny<int>())).Returns("User Company");
            _mockCompanySiteAccessRepository.Setup(x => x.GetSubSiteAccessByCompany(It.IsAny<int>())).Returns(MultipleSubSiteAccess);
            _mockBookPurchaseRepository.Setup(x => x.GetBookByCompany(It.IsAny<int>(), null)).Returns(BookPurchasedDetails.Clone());
            MockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(NewelyWeeklyBooks);
            _mockCompanyAccessRepository.Setup(x => x.GetAssignedDigibiebAccessCodesByCompany(It.IsAny<int>())).Returns(new List<Data.Entity.AccessCode>
            {
                new Data.Entity.AccessCode {AccessCode1 = "DIGIBIEB_9789013150991", AccessCodeID = 3957}
            });
            _mockLibraryBookParser.Setup(x => x.Parse(It.IsAny<int?>(), It.IsAny<SolrResult>(), It.IsAny<DigibiebBookshopResponse>(), It.IsAny<ICollection<AccessCodesDTO>>(), It.IsAny<ICollection<Data.Entity.AccessCode>>(), It.IsAny<ICollection<Model.BusinessModel.SearchV2.Document>>())).Callback(
                (int? compId, SolrResult solrResult, DigibiebBookshopResponse digibiebResponse, ICollection<AccessCodesDTO> accessCodes, ICollection<Data.Entity.AccessCode> assignedAccessCode, ICollection<Model.BusinessModel.SearchV2.Document> documents) => digibiebResponse.Books.AddRange(
                    new List<DigibiebBook>
                    {
                        new DigibiebBook {CoverImageDocumentId = "12345", Publisher = "Kluwer"}
                    }));
            _mockNavigationParser.SetupGet(ex => ex.GroupSortingPriority).Returns(() => GroupSortingPriority);
            //Act
            var actual = _target.GetBooks(digibiebBookshopRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.Books.Count, "Book list count is not same");
        }

        /// <summary>
        /// Scenario: Test method is verifying recently added book within month (based on publicationDate).
        /// Expectation: Result should not be null and should return kluwer publisher books.
        /// </summary>
        [SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void NavigationFilterMonthlyTest()
        {
            //Arrange
            var digibiebBookshopRequest = new DigibiebBookshopRequest
            {
                CompanyId = 1,
                StartOffset = 0,
                Sort = LibrarySortOrder.PublicationDateDesc
            };
            digibiebBookshopRequest.NavigationFilters.AddRange(new List<string> { DigibiebShopFilterType.RecentlyAdded + NavigationSeparator.FieldValueSeparator + DigibiebShopFilterType.RecentlyAddedMonthlyBooks });
            _mockAccessCodeRepository.Setup(x => x.GetDigibiebAccessCodes()).Returns(AccessCodes);
            _mockCompanyRepository.Setup(x => x.GetCompanyNameById(It.IsAny<int>())).Returns("User Company");
            _mockCompanySiteAccessRepository.Setup(x => x.GetSubSiteAccessByCompany(It.IsAny<int>())).Returns(MultipleSubSiteAccess);
            _mockBookPurchaseRepository.Setup(x => x.GetBookByCompany(It.IsAny<int>(), null)).Returns(BookPurchasedDetails.Clone());
            MockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(NewelyMonthlyBooks);
            _mockCompanyAccessRepository.Setup(x => x.GetAssignedDigibiebAccessCodesByCompany(It.IsAny<int>())).Returns(new List<Data.Entity.AccessCode>
            {
                new Data.Entity.AccessCode {AccessCode1 = "DIGIBIEB_9789013150991", AccessCodeID = 3957}
            });
            _mockLibraryBookParser.Setup(x => x.Parse(It.IsAny<int?>(), It.IsAny<SolrResult>(), It.IsAny<DigibiebBookshopResponse>(), It.IsAny<ICollection<AccessCodesDTO>>(), It.IsAny<ICollection<Data.Entity.AccessCode>>(), It.IsAny<ICollection<Model.BusinessModel.SearchV2.Document>>())).Callback(
                (int? compId, SolrResult solrResult, DigibiebBookshopResponse digibiebResponse, ICollection<AccessCodesDTO> accessCodes, ICollection<Data.Entity.AccessCode> assignedAccessCode, ICollection<Model.BusinessModel.SearchV2.Document> documents) => digibiebResponse.Books.AddRange(
                    new List<DigibiebBook>
                    {
                        new DigibiebBook {CoverImageDocumentId = "12345", Publisher = "Kluwer"}
                    }));
            _mockNavigationParser.SetupGet(ex => ex.GroupSortingPriority).Returns(() => GroupSortingPriority);
            //Act
            var actual = _target.GetBooks(digibiebBookshopRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.Books.Count, "Book list count is not same");
        }

        /// <summary>
        /// Scenario: Test method is verifying multi filter criteria.  
        /// Expectation: Result should not be null and should return paid books. 
        /// </summary>
        [SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void MultipleNavigationFilterTest()
        {
            //Arrange
            var digibiebBookshopRequest = new DigibiebBookshopRequest
            {
                CompanyId = 1,
                StartOffset = 0,
                Sort = LibrarySortOrder.PublicationDateDesc
            };
            digibiebBookshopRequest.NavigationFilters.AddRange(new List<string> { "LawArea:Algemeen$$Arbeids/Sociaal Recht@@Publisher:Ars Aequi@@RecentlyAdded:2019-05-19T18:30:00.000Z|2019-05-27T18:30:00.000Z$$2019-04-30T18:30:00.000Z|2019-05-24T07:25:33.048Z@@LibraryFilter:*@@Publisher:Kluwer" });
            _mockAccessCodeRepository.Setup(x => x.GetDigibiebAccessCodes()).Returns(AccessCodes);
            _mockCompanyRepository.Setup(x => x.GetCompanyNameById(It.IsAny<int>())).Returns("User Company");
            _mockCompanySiteAccessRepository.Setup(x => x.GetSubSiteAccessByCompany(It.IsAny<int>())).Returns(MultipleSubSiteAccess);
            _mockBookPurchaseRepository.Setup(x => x.GetBookByCompany(It.IsAny<int>(), null)).Returns(BookPurchasedDetails);
            MockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(MultiFilterSolrResult);
            _mockCompanyAccessRepository.Setup(x => x.GetAssignedDigibiebAccessCodesByCompany(It.IsAny<int>())).Returns(new List<Data.Entity.AccessCode>());
            _mockLibraryBookParser.Setup(x => x.Parse(It.IsAny<int?>(), It.IsAny<SolrResult>(), It.IsAny<DigibiebBookshopResponse>(), It.IsAny<ICollection<AccessCodesDTO>>(), It.IsAny<ICollection<Data.Entity.AccessCode>>(), It.IsAny<ICollection<Model.BusinessModel.SearchV2.Document>>())).Callback(
                (int? compId, SolrResult solrResult, DigibiebBookshopResponse digibiebResponse, ICollection<AccessCodesDTO> accessCodes, ICollection<Data.Entity.AccessCode> assignedAccessCode, ICollection<Model.BusinessModel.SearchV2.Document> documents) => digibiebResponse.Books.AddRange(
                    new List<DigibiebBook>
                    {
                        new DigibiebBook {CoverImageDocumentId = "12345", Publisher = "Kluwer"},
                        new DigibiebBook {CoverImageDocumentId = "12346", Publisher = "SDU",IsCreditExist =true},
                        new DigibiebBook {CoverImageDocumentId = "12345"}
                    }));
            _mockNavigationParser.SetupGet(ex => ex.GroupSortingPriority).Returns(() => GroupSortingPriority);
            //Act
            var actual = _target.GetBooks(digibiebBookshopRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(3, actual.Books.Count, "Book list count is not same");

        }

        /// <summary>
        /// Scenario: Test method is verifying null request parameter for extend library functionality. 
        /// Expectation: Result should be not contain any book item. 
        /// </summary>
        [TestMethod]
        public void GetBookNullTest()
        {
            //Act
            var actual = _target.GetBook(string.Empty, 1, 1);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test method is verifying unauthorized access request. 
        /// Expectation: Response status should be no access. 
        /// </summary>
        [TestMethod]
        public void AuthorizedAccessTest()
        {
            //Arrange 
            _mockAuthorizer.Setup(x => x.AuthorizeShopOwnerAccess(It.IsAny<int>(), It.IsAny<int>())).Returns(false);

            //Act
            var actual = _target.GetBook("9789013150991", 1, 1);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(AccessRightResponseStatus.NoAccess, actual.Status, "Response status should be same");
        }

        /// <summary>
        /// Scenario: Test method is verifying extend library functionality. 
        /// Expectation: Result contain single book info. 
        /// </summary>
        [SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void GetBookTest()
        {
            //Arrange
            _mockAccessCodeRepository.Setup(x => x.GetDigibiebAccessCodes()).Returns(AccessCodes);
            _mockCompanyRepository.Setup(x => x.GetCompanyNameById(It.IsAny<int>())).Returns("User Company");
            _mockCompanySiteAccessRepository.Setup(x => x.GetSubSiteAccessByCompany(It.IsAny<int>())).Returns(MultipleSubSiteAccess);
            _mockBookPurchaseRepository.Setup(x => x.GetBookByCompany(It.IsAny<int>(), null)).Returns(BookPurchasedDetails.Clone());
            MockSolrSearcher.SetupSequence(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(BookDocument).Returns(BookImageDocument);
            _mockCompanyAccessRepository.Setup(x => x.GetAssignedDigibiebAccessCodesByCompany(It.IsAny<int>())).Returns(new List<Data.Entity.AccessCode>());
            _mockAuthorizer.Setup(x => x.AuthorizeShopOwnerAccess(It.IsAny<int>(), It.IsAny<int>())).Returns(true);

            //Act
            var actual = _target.GetBook("9789013150991", 1, 1);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.TotalCount, "Total book count is not equal");
        }

        /// <summary>
        /// Scenario: Test method is verifying extend library functionality. 
        /// Expectation: Result contain single book info. 
        /// </summary>
        [SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void GetBookFromSolrTest()
        {
            //Arrange
            _mockAccessCodeRepository.Setup(x => x.GetDigibiebAccessCodes()).Returns(AccessCodes);
            _mockCompanyRepository.Setup(x => x.GetCompanyNameById(It.IsAny<int>())).Returns("User Company");
            _mockCompanySiteAccessRepository.Setup(x => x.GetSubSiteAccessByCompany(It.IsAny<int>())).Returns(MultipleSubSiteAccess);
            _mockBookPurchaseRepository.Setup(x => x.GetBookByCompany(It.IsAny<int>(), null)).Returns(BookPurchasedDetails.Clone());
            MockSolrSearcher.SetupSequence(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(BookDocument).Returns(BookImageDocument);
            _mockCompanyAccessRepository.Setup(x => x.GetAssignedDigibiebAccessCodesByCompany(It.IsAny<int>())).Returns(new List<Data.Entity.AccessCode>());
            _mockAuthorizer.Setup(x => x.AuthorizeShopOwnerAccess(It.IsAny<int>(), It.IsAny<int>())).Returns(true);

            //Act
            var actual = _target.GetBook("9789013150991", 1, 1);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.TotalCount, "Total book count is not equal");
        }

        /// <summary>
        /// Scenario: Test method is verifying one condition when access code is missing in Database.
        /// Book is visible on shopping page with error message. 
        /// Expectation: Response status should be same as AccessCodeNotAvailable. 
        /// </summary>
        [SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void AccessCodeNotAvailableTest()
        {
            //Arrange
            _mockAccessCodeRepository.Setup(x => x.GetDigibiebAccessCodes()).Returns(AccessCodes);
            _mockCompanyRepository.Setup(x => x.GetCompanyNameById(It.IsAny<int>())).Returns("User Company");
            _mockCompanySiteAccessRepository.Setup(x => x.GetSubSiteAccessByCompany(It.IsAny<int>())).Returns(MultipleSubSiteAccess);
            _mockBookPurchaseRepository.Setup(x => x.GetBookByCompany(It.IsAny<int>(), null)).Returns(BookPurchasedDetails.Clone());
            MockSolrSearcher.SetupSequence(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(LibraryBook).Returns(BookImageDocument);
            _mockCompanyAccessRepository.Setup(x => x.GetAssignedDigibiebAccessCodesByCompany(It.IsAny<int>())).Returns(new List<Data.Entity.AccessCode>());
            _mockAuthorizer.Setup(x => x.AuthorizeShopOwnerAccess(It.IsAny<int>(), It.IsAny<int>())).Returns(true);
            _mockLibraryBookParser.Setup(x => x.Parse(It.IsAny<int?>(), It.IsAny<SolrResult>(), It.IsAny<DigibiebBookshopResponse>(), It.IsAny<ICollection<AccessCodesDTO>>(), It.IsAny<ICollection<Data.Entity.AccessCode>>(), It.IsAny<ICollection<Model.BusinessModel.SearchV2.Document>>())).Callback(
                (int? compId, SolrResult solrResult, DigibiebBookshopResponse digibiebResponse, ICollection<AccessCodesDTO> accessCodes, ICollection<Data.Entity.AccessCode> assignedAccessCode, ICollection<Model.BusinessModel.SearchV2.Document> documents) => digibiebResponse.Books.Add(new DigibiebBook { AccessCodeId = 1234 }));
            _mockLibraryBookParser.Setup(x => x.Parse(It.IsAny<int?>(), It.IsAny<SolrResult>(), It.IsAny<DigibiebBookshopResponse>(), It.IsAny<ICollection<AccessCodesDTO>>(), It.IsAny<ICollection<Data.Entity.AccessCode>>(), It.IsAny<ICollection<Model.BusinessModel.SearchV2.Document>>())).Callback(
                (int? compId, SolrResult solrResult, DigibiebBookshopResponse digibiebResponse, ICollection<AccessCodesDTO> accessCodes, ICollection<Data.Entity.AccessCode> assignedAccessCode, ICollection<Model.BusinessModel.SearchV2.Document> documents) => digibiebResponse.Status = LibraryBookResponseStatus.AccessCodeNotAvailable);

            //Act
            var actual = _target.GetBook("9789013150992", 1, 1);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.TotalCount, "Total book count is not equal");
            Assert.AreEqual(LibraryBookResponseStatus.AccessCodeNotAvailable, actual.Status, "Response status should be same");
        }

        /// <summary>
        /// Scenario: Test method is verifying searching of a book using isbn number. 
        /// Expectation: Result should contain expected isbn number book. 
        /// </summary>
        [SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Isbn")]
        [TestMethod]
        public void IsbnSearchTest()
        {
            //Arrange
            var digibiebBookshopRequest = new DigibiebBookshopRequest
            {
                CompanyId = 1,
                StartOffset = 0,
                SearchText = "9789013150991",
                Sort = LibrarySortOrder.SourceTitle
            };
            _mockAccessCodeRepository.Setup(x => x.GetDigibiebAccessCodes()).Returns(AccessCodes);
            _mockCompanyRepository.Setup(x => x.GetCompanyNameById(It.IsAny<int>())).Returns("User Company");
            _mockCompanySiteAccessRepository.Setup(x => x.GetSubSiteAccessByCompany(It.IsAny<int>())).Returns(MultipleSubSiteAccess);
            _mockBookPurchaseRepository.Setup(x => x.GetBookByCompany(It.IsAny<int>(), null)).Returns(BookPurchasedDetails.Clone());
            MockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(IsbnBookResult);
            _mockCompanyAccessRepository.Setup(x => x.GetAssignedDigibiebAccessCodesByCompany(It.IsAny<int>())).Returns(new List<Data.Entity.AccessCode>());
            _mockLibraryBookParser.Setup(x => x.Parse(It.IsAny<int?>(), It.IsAny<SolrResult>(), It.IsAny<DigibiebBookshopResponse>(), It.IsAny<ICollection<AccessCodesDTO>>(), It.IsAny<ICollection<Data.Entity.AccessCode>>(), It.IsAny<ICollection<Model.BusinessModel.SearchV2.Document>>())).Callback(
                (int? compId, SolrResult solrResult, DigibiebBookshopResponse digibiebResponse, ICollection<AccessCodesDTO> accessCodes, ICollection<Data.Entity.AccessCode> assignedAccessCode, ICollection<Model.BusinessModel.SearchV2.Document> documents) => digibiebResponse.Books.AddRange(
                    new List<DigibiebBook>
                    {
                        new DigibiebBook {CoverImageDocumentId = "12345", Publisher = "Kluwer", Isbn = "9789013150991"}
                    }));
            _mockNavigationParser.SetupGet(ex => ex.GroupSortingPriority).Returns(() => GroupSortingPriority);
            //Act
            var actual = _target.GetBooks(digibiebBookshopRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.Books.Count, "Book count is not same");
            Assert.AreEqual("9789013150991", actual.Books.ElementAt(0).Isbn, "Isbn number should be same");
        }

        /// <summary>
        /// Scenario: Test method is verifying 13 digit isbn number. 
        /// Expectation: Expected result should be same. 
        /// </summary>
        [SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Isbn")]
        [TestMethod]
        public void IsbnRegexTest()
        {
            //Act
            var r = new Regex(NumericRegex.IsbnNumber, RegexOptions.None, TimeSpan.FromSeconds(60));

            //Assert
            Assert.IsTrue(r.IsMatch("1234567890123"));
            Assert.IsFalse(r.IsMatch("xxxxxxxxxxxxx"));
            Assert.IsFalse(r.IsMatch("12345678901234"));
            Assert.IsFalse(r.IsMatch("123456789X"));
            Assert.IsFalse(r.IsMatch("ISBN: 978-0615-856-73-5"));
            Assert.IsFalse(r.IsMatch("979-1235-16 16 11"));
            Assert.IsTrue(r.IsMatch("9789013123784"));
            Assert.IsTrue(r.IsMatch("9789013135336"));
            Assert.IsFalse(r.IsMatch("978901141542"));

        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the multiple sub site access.
        /// </summary>
        /// <value>
        /// The multiple sub site access.
        /// </value>
        private static DataSet MultipleSubSiteAccess
        {
            get
            {
                var subSiteInformation = new DataSet("SubSiteInformation")
                {
                    Locale = CultureInfo.InvariantCulture
                };
                var subSite = new DataTable("SubSite")
                {
                    Locale = CultureInfo.InvariantCulture
                };
                subSite.Clear();
                subSite.Columns.Add("Code", typeof(string));
                subSite.Columns.Add("SiteID", typeof(int));
                var subSiteDataRow = subSite.NewRow();
                subSiteDataRow["Code"] = "LI";
                subSiteDataRow["SiteID"] = 1;
                subSite.Rows.Add(subSiteDataRow);
                subSiteDataRow = subSite.NewRow();
                subSiteDataRow["Code"] = "PI";
                subSiteDataRow["SiteID"] = 3;
                subSite.Rows.Add(subSiteDataRow);
                subSiteDataRow = subSite.NewRow();
                subSiteDataRow["Code"] = "TI";
                subSiteDataRow["SiteID"] = 2;
                subSite.Rows.Add(subSiteDataRow);
                subSiteInformation.Tables.Add(subSite);
                return subSiteInformation;
            }
        }

        /// <summary>
        /// Gets the access codes.
        /// </summary>
        /// <value>
        /// The access codes.
        /// </value>
        private static ICollection<AccessCodesDTO> AccessCodes
        {
            get
            {
                return new List<AccessCodesDTO>
                {
                    new AccessCodesDTO {AccessCode1 = "DIGIBIEB_9789013150991", AccessCodeID = 3957},
                    new AccessCodesDTO {AccessCode1 = "DIGIBIEB_9789013144592", AccessCodeID = 3958},
                    new AccessCodesDTO {AccessCode1 = "DIGIBIEB_9789013144593", AccessCodeID = 3959}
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
                                new DocumentField(SearchIndex.BookPrice, 200f)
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
                                DigibiebShopFilterType.RecentlyPublishedMonthlyBooks, new JsonFacet {Count = 3}
                            },
                            {
                                DigibiebShopFilterType.RecentlyPublishedWeeklyBooks, new JsonFacet {Count = 3}
                            },
                            {
                                DigibiebShopFilterType.RecentlyAddedMonthlyBooks, new JsonFacet {Count = 3}
                            },
                            {
                                DigibiebShopFilterType.RecentlyAddedWeeklyBooks, new JsonFacet {Count = 3}
                            }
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
        /// Gets the library book.
        /// </summary>
        /// <value>
        /// The library book.
        /// </value>
        private static SolrResult LibraryBook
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
                                new DocumentField(SearchIndex.AccessCode, new[] {"DIGIBIEB_9789013150992"}),
                                new DocumentField(SearchIndex.Authors, new[] {"Boetzelaer van-Gulyas, I.A.M."}),
                                new DocumentField(SearchIndex.Source, new[] {"Met recht bevlogen: liber amicorum mr. Eduard van Staden ten Brink - druk: 1 - 2017"}),
                                new DocumentField(SearchIndex.IsbnIssn, "9789013150992"),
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
        /// Gets the multi filter solr result.
        /// </summary>
        /// <value>
        /// The multi filter solr result.
        /// </value>
        private static SolrResult MultiFilterSolrResult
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
                                new DocumentField(SearchIndex.BookPrice, 200f),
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
                                new KeyValuePair<string, int>("Kluwer", 3)
                            }
                        },
                        {
                            SearchIndex.LawArea,
                            new List<KeyValuePair<string, int>>
                            {
                                new KeyValuePair<string, int>("Bank- en effectenrecht", 3)
                            }
                        }
                    },
                    JsonFacet = new JsonFacetResult
                    {
                        Facets = new Dictionary<string, JsonFacet>
                        {
                            {
                                DigibiebShopFilterType.RecentlyAddedMonthlyBooks, new JsonFacet {Count = 3}
                            },
                            {
                                DigibiebShopFilterType.RecentlyAddedWeeklyBooks, new JsonFacet {Count = 3}
                            }
                        }
                    }
                };
            }
        }

        /// <summary>
        /// Gets the author search documents.
        /// </summary>
        /// <value>
        /// The author search documents.
        /// </value>
        private static SolrResult AuthorSearchDocuments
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
                    FacetFields = new Dictionary<string, ICollection<KeyValuePair<string, int>>>
                    {
                        {
                            SearchIndex.Publisher,
                            new List<KeyValuePair<string, int>>
                            {
                                new KeyValuePair<string, int>("Kluwer", 1)
                            }
                        },
                        {
                            SearchIndex.LawArea,
                            new List<KeyValuePair<string, int>>
                            {
                                new KeyValuePair<string, int>("Bank- en effectenrecht", 1)
                            }
                        }
                    }
                };
            }
        }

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
        /// Gets the digibieb solr paid access documents.
        /// </summary>
        /// <value>
        /// The digibieb solr paid access documents.
        /// </value>
        private static SolrResult DigibiebSolrPaidAccessDocuments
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
                                new DocumentField(SearchIndex.Source, new[] {"Basisboek Socialezekerheidsrecht 2018 - druk1: onbekend"}),
                                new DocumentField(SearchIndex.IsbnIssn, "9789013150991"),
                                new DocumentField(SearchIndex.TitleText, "Basisboek Socialezekerheidsrecht 2018 - druk1: onbekend"),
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
                                new DocumentField(SearchIndex.Source, new[] {"Bestuurlijke boeten in het belastingrecht - druk2: onbekend"}),
                                new DocumentField(SearchIndex.IsbnIssn, "9789013144592"),
                                new DocumentField(SearchIndex.TitleText, "Bestuurlijke boeten in het belastingrecht - druk2: onbekend"),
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
                                new DocumentField(SearchIndex.Source, new[] {"Bestuurlijke boeten in het belastingrecht - druk3: onbekend"}),
                                new DocumentField(SearchIndex.IsbnIssn, "9789013144593"),
                                new DocumentField(SearchIndex.TitleText, "Bestuurlijke boeten in het belastingrecht - druk3: onbekend"),
                                new DocumentField(SearchIndex.SummaryText, "Het erfrecht is voortdurend in beweging. Dit maakt het voor u een serieuze uitdaging om continu op de hoogte te blijven. Compendium Erfrecht helpt u daarbij. In deze uitgave vindt u een systematische uitwerking van het actuele erfrecht. Tevens vindt u per onderdeel kort aangegeven hoe de desbetreffende regel onder oud recht luidde. Zo ziet u in een handomdraai wat er is veranderd. Het erfrecht verhelderdDe bundel staat stil bij de nalatenschap als gemeenschap, waaronder de problematiek van de verdeling daarvan. Net als in eerdere drukken van dit compendium wordt ten slotte een hoofdstuk gewijd aan de belasting die geheven wordt ter zake van erfrechtelijke verkrijgingen, te weten de erfbelasting. Verwijzingen naar literatuur en jurisprudentie maken dit compendium een compleet naslagwerk en kunnen tevens het startpunt vormen naar meer gespecialiseerde erfrechtelijke literatuur. Dit maakt de bundel uitermate geschikt voor zowel studie als praktijk."),
                                new DocumentField(SearchIndex.BookPrice, 200f)
                            }
                        }
                    },
                    FacetFields = new Dictionary<string, ICollection<KeyValuePair<string, int>>>
                    {
                        {
                            SearchIndex.Publisher,
                            new List<KeyValuePair<string, int>>
                            {
                                new KeyValuePair<string, int>("Kluwer", 3)
                            }
                        },
                        {
                            SearchIndex.LawArea,
                            new List<KeyValuePair<string, int>>
                            {
                                new KeyValuePair<string, int>("Bank- en effectenrecht", 3)
                            }
                        }
                    },
                    JsonFacet = new JsonFacetResult
                    {
                        Count = 3,
                        Facets = new Dictionary<string, JsonFacet>
                        {

                            {
                                DigibiebShopFilterType.RecentlyPublishedMonthlyBooks, new JsonFacet {Count = 3}
                            },
                            {
                                DigibiebShopFilterType.RecentlyPublishedWeeklyBooks, new JsonFacet {Count = 3}
                            },
                            {
                                DigibiebShopFilterType.PurchasedBooks, new JsonFacet {Count = 1}
                            }
                        }
                    }
                };
            }
        }

        /// <summary>
        /// Gets the digibieb paid access documents.
        /// </summary>
        /// <value>
        /// The digibieb paid access documents.
        /// </value>
        private static SolrResult DigibiebPaidAccessDocuments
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
                    },
                    FacetFields = new Dictionary<string, ICollection<KeyValuePair<string, int>>>
                    {
                        {
                            SearchIndex.Publisher,
                            new List<KeyValuePair<string, int>>
                            {
                                new KeyValuePair<string, int>("Kluwer", 1)
                            }
                        },
                        {
                            SearchIndex.LawArea,
                            new List<KeyValuePair<string, int>>
                            {
                                new KeyValuePair<string, int>("Bank- en effectenrecht", 1)
                            }
                        }
                    },
                    JsonFacet = new JsonFacetResult
                    {
                        Count = 1,
                        Facets = new Dictionary<string, JsonFacet>
                        {
                            {
                                DigibiebShopFilterType.RecentlyPublishedMonthlyBooks, new JsonFacet {Count = 1}
                            }
                        }
                    }
                };
            }
        }

        /// <summary>
        /// Gets the newely weekly books.
        /// </summary>
        /// <value>
        /// The newely weekly books.
        /// </value>
        private static SolrResult NewelyWeeklyBooks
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
                                new DocumentField(SearchIndex.BookPrice, 100.00f),
                                new DocumentField(SearchIndex.Timestamp, "2019-05-27T18:30:00.000Z")
                            }
                        }
                    },
                    FacetFields = new Dictionary<string, ICollection<KeyValuePair<string, int>>>
                    {
                        {
                            SearchIndex.Publisher,
                            new List<KeyValuePair<string, int>>
                            {
                                new KeyValuePair<string, int>("Kluwer", 1)
                            }
                        },
                        {
                            SearchIndex.LawArea,
                            new List<KeyValuePair<string, int>>
                            {
                                new KeyValuePair<string, int>("Bank- en effectenrecht", 1)
                            }
                        }
                    },
                    JsonFacet = new JsonFacetResult
                    {
                        Count = 1,
                        Facets = new Dictionary<string, JsonFacet>
                        {
                            {
                                DigibiebShopFilterType.RecentlyPublishedWeeklyBooks, new JsonFacet {Count = 1}
                            }
                        }
                    }
                };
            }
        }

        /// <summary>
        /// Gets the newely monthly books.
        /// </summary>
        /// <value>
        /// The newely monthly books.
        /// </value>
        private static SolrResult NewelyMonthlyBooks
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
                                new DocumentField(SearchIndex.BookPrice, 100.00f),
                                new DocumentField(SearchIndex.Timestamp, "2019-05-05T18:30:00.000Z")

                            }
                        }
                    },
                    FacetFields = new Dictionary<string, ICollection<KeyValuePair<string, int>>>
                    {
                        {
                            SearchIndex.Publisher,
                            new List<KeyValuePair<string, int>>
                            {
                                new KeyValuePair<string, int>("Kluwer", 1)
                            }
                        },
                        {
                            SearchIndex.LawArea,
                            new List<KeyValuePair<string, int>>
                            {
                                new KeyValuePair<string, int>("Bank- en effectenrecht", 1)
                            }
                        }
                    },
                    JsonFacet = new JsonFacetResult
                    {
                        Facets = new Dictionary<string, JsonFacet>
                        {
                            {
                                DigibiebShopFilterType.RecentlyPublishedMonthlyBooks, new JsonFacet {Count = 1}
                            }
                        }
                    }
                };
            }
        }

        /// <summary>
        /// Gets the book purchased details.
        /// </summary>
        /// <value>
        /// The book purchased details.
        /// </value>
        private static DataSet BookPurchasedDetails
        {
            get
            {
                var purchaseDetails = new DataSet("PurchasedDetails")
                {
                    Locale = CultureInfo.InvariantCulture
                };
                var purchasedBookCount = new DataTable("PurchasedDetailsTable")
                {
                    Locale = CultureInfo.InvariantCulture
                };
                purchasedBookCount.Clear();
                purchasedBookCount.Columns.Add("SourceId", typeof(int));
                purchasedBookCount.Columns.Add("Price", typeof(decimal));
                purchasedBookCount.Columns.Add("PurchasedDate", typeof(DateTime));
                purchasedBookCount.Columns.Add("License", typeof(int));
                purchasedBookCount.Columns.Add("AddedFrom", typeof(string));
                purchasedBookCount.Columns.Add("Reference", typeof(string));
                var dataRow = purchasedBookCount.NewRow();
                dataRow["SourceId"] = 1234;
                dataRow["Price"] = 100.00;
                dataRow["PurchasedDate"] = DateTime.Now.AddDays(-90);
                dataRow["License"] = 3;
                dataRow["AddedFrom"] = DigibiebAddedFromType.Shopping;
                dataRow["Reference"] = string.Empty;
                purchasedBookCount.Rows.Add(dataRow);
                purchaseDetails.Tables.Add(purchasedBookCount);
                return purchaseDetails;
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
        /// Gets the book image document.
        /// </summary>
        /// <value>
        /// The book image document.
        /// </value>
        private static SolrResult BookImageDocument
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
                                new DocumentField(SearchIndex.Id, "12345")
                            }
                        }
                    }
                };
            }
        }

        /// <summary>
        /// Gets the remaining library credits.
        /// </summary>
        /// <value>
        /// The remaining library credits.
        /// </value>
        private static DataSet RemainingLibraryCredits
        {
            get
            {
                var libraryCredit = new DataSet("LibraryCredit")
                {
                    Locale = CultureInfo.InvariantCulture
                };
                var credit = new DataTable("Credit")
                {
                    Locale = CultureInfo.InvariantCulture
                };
                credit.Clear();
                credit.Columns.Add("Publisher", typeof(string));
                credit.Columns.Add("Amount", typeof(decimal));
                var subSiteDataRow = credit.NewRow();
                subSiteDataRow["Publisher"] = "Kluwer";
                subSiteDataRow["Amount"] = 100.50;
                credit.Rows.Add(subSiteDataRow);
                subSiteDataRow = credit.NewRow();
                subSiteDataRow["Publisher"] = "SDU";
                subSiteDataRow["Amount"] = 200;
                credit.Rows.Add(subSiteDataRow);
                libraryCredit.Tables.Add(credit);
                return libraryCredit;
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