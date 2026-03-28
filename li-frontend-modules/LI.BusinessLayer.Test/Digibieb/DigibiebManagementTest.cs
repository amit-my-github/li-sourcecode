using LI.BusinessLayer.AccessRights;
using LI.BusinessLayer.Digibieb;
using LI.BusinessLayer.Logging;
using LI.BusinessLayer.Search.Library;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Core.Solr.Field;
using LI.Data.Entity.DTO;
using LI.Data.Repository.AccessCode;
using LI.Data.Repository.Company;
using LI.Data.Repository.Document;
using LI.Data.Repository.Publisher;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.AccessRights;
using LI.Model.BusinessModel.Digibieb;
using LI.Model.BusinessModel.Library;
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
using System.Text;
using LibraryBook = LI.BusinessLayer.Search.Library.Data.LibraryBook;

namespace LI.BusinessLayer.Test.Digibieb
{
    /// <summary>
    /// Digibieb management test class
    /// </summary>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
    [TestClass]
    public class DigibiebManagementTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IDigibiebManagement _target;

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
        /// The mock digibieb access rights management
        /// </summary>
        private Mock<IDigibiebAccessRightsManagement> _mockDigibiebAccessRightsManagement;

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
        /// The mock library credit repository
        /// </summary>
        private Mock<ILibraryCreditRepository> _mockLibraryCreditRepository;

        /// <summary>
        /// The mock book contract repository
        /// </summary>
        private Mock<IBookContractRepository> _mockBookContractRepository;

        /// <summary>
        /// The mock logger
        /// </summary>
        private Mock<ILogger> _mockLogger;

        /// <summary>
        /// The mock library book title searcher
        /// </summary>
        private Mock<ILibraryBookTitleSearcher> _mockLibraryBookTitleSearcher;

        /// <summary>
        /// The mock digibieb book exporter
        /// </summary>
        private Mock<IDigibiebBookExporter> _mockDigibiebBookExporter;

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
            MockSolrSearcher = new Mock<ISolrSearcher>();
            _mockBookLicenseRepository = new Mock<IBookLicenseRepository>();
            _mockCompanyAccessRepository = new Mock<ICompanyAccessRepository>();
            _mockBookReadingLockRepository = new Mock<IBookReadingLockRepository>();
            _mockAppUserRepository = new Mock<IAppUserRepository>();
            _mockCompanyRepository = new Mock<ICompanyRepository>();
            _mockDigibiebAccessRightsManagement = new Mock<IDigibiebAccessRightsManagement>();
            _mockBookPurchaseRepository = new Mock<IBookPurchaseRepository>();
            _mockCompanySiteAccessRepository = new Mock<ICompanySiteAccessRepository>();
            _mockAccessCodeRepository = new Mock<IAccessCodeRepository>();
            _mockKnowhowCustomerIntegrationRepository = new Mock<IKnowhowCustomerIntegrationRepository>();
            _mockPublisherRepository = new Mock<IPublisherRepository>();
            _mockLibraryCreditRepository = new Mock<ILibraryCreditRepository>();
            _mockBookContractRepository = new Mock<IBookContractRepository>();
            _mockLogger = new Mock<ILogger>();
            _mockLibraryBookTitleSearcher = new Mock<ILibraryBookTitleSearcher>();
            _mockDigibiebBookExporter = new Mock<IDigibiebBookExporter>();
            _digibiebUnitOfWork = new DigibiebUnitOfWork(_mockBookLicenseRepository.Object, _mockCompanyAccessRepository.Object, _mockBookReadingLockRepository.Object, _mockAppUserRepository.Object, _mockCompanyRepository.Object, _mockBookPurchaseRepository.Object, _mockCompanySiteAccessRepository.Object, _mockAccessCodeRepository.Object, _mockKnowhowCustomerIntegrationRepository.Object, _mockPublisherRepository.Object, _mockLibraryCreditRepository.Object, _mockBookContractRepository.Object);
            _target = new DigibiebManagement(SubSiteCode.LegalIntelligence, _digibiebUnitOfWork, MockSolrSearcher.Object, _mockDigibiebAccessRightsManagement.Object, _mockLogger.Object, _mockLibraryBookTitleSearcher.Object, _mockDigibiebBookExporter.Object)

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

        #region Methods

        /// <summary>
        /// Scenario: Test "GetUsersOfLockedBook" method to get user data whose used that book.
        /// Expectation: It should return users data.
        /// </summary>
        [TestMethod]
        public void GetUsersOfLockedBookTest()
        {
            //Arrange
            _mockBookReadingLockRepository.Setup(x => x.GetLockedBookUsers(It.IsAny<int?>(), It.IsAny<int>(), It.IsAny<DateTime>())).Returns(Users);

            //Act
            var actual = _target.GetUsersOfLockedBook(12345, 1);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(2, actual.Count);
            Assert.AreEqual(1, actual.ElementAt(0).UserId);
            Assert.AreEqual("harshad@gtl.com", actual.ElementAt(0).Email);
            Assert.AreEqual(2, actual.ElementAt(1).UserId);
            Assert.AreEqual("rathod@gtl.com", actual.ElementAt(1).Email);
        }

        /// <summary>
        /// Scenario: Test "GetUsersOfLockedBook" method to get user data when source is null.
        /// Expectation: It should return Empty.
        /// </summary>
        [TestMethod]
        public void GetUsersOfLockedBookWithEmptySourceTest()
        {
            //Act
            var actual = _target.GetUsersOfLockedBook(null, 1);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Count);
            _mockBookReadingLockRepository.Verify(x => x.GetLockedBookUsers(It.IsAny<int?>(), It.IsAny<int>(), It.IsAny<DateTime>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test "ReleaseBookUserLock" method to release book lock user data.
        /// Expectation: It should run delete method at least one-time.
        /// </summary>
        [TestMethod]
        public void ReleaseBookUserLockTest()
        {
            //Arrange
            _mockBookReadingLockRepository.Setup(x => x.UnlockBooks(It.IsAny<ICollection<int>>(), It.IsAny<int?>(), It.IsAny<int>())).Verifiable();
            var releaseBookUserLock = new ReleaseBookUserLock
            {
                CompanyId = 1,
                SourceId = 12345
            };
            releaseBookUserLock.UserIds.AddRange(new List<int> { 1, 2 });

            //Act
            _target.ReleaseLock(releaseBookUserLock);

            //Assert
            _mockBookReadingLockRepository.Verify(x => x.UnlockBooks(It.IsAny<ICollection<int>>(), It.IsAny<int?>(), It.IsAny<int>()), Times.AtLeastOnce);
        }


        /// <summary>
        /// Scenario: Test method for getting digibieb book list of kluwer publisher 
        /// Expectation: Result should not be null and should return kluwer publisher books 
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void GetBooksWithFilterAppliedOnPublisherTest()
        {
            //Arrange
            var digibiebBooklistRequest = new DigibiebBookListRequest
            {
                CompanyId = 1,
                PageNumber = 1
            };
            digibiebBooklistRequest.NavigationRequest.AddRange(new List<DigibiebNavigationRequest> { new DigibiebNavigationRequest { Type = DigibiebShopFilterType.PurchasedBooks, Value = "Kluwer" } });
            _mockCompanyAccessRepository.Setup(x => x.GetLibraryBookAccessCodesByCompany(It.IsAny<int>())).Returns(DigibiebAccessCodes);
            _mockBookReadingLockRepository.Setup(x => x.GetLockedBookByCompany(It.IsAny<int>(), It.IsAny<DateTime>())).Returns(SourceIds);
            MockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(DigibiebAccessDocument);
            _mockBookPurchaseRepository.Setup(x => x.GetBooksLicense(It.IsAny<int>(),null)).Returns(GetPaidBooksData);

            //Act
            var actual = _target.GetBooks(digibiebBooklistRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.Books.Count, "Should not be zero");
            Assert.AreEqual(3957, actual.Books.ElementAt(0).AccessCodeId, "Id should be same");
            Assert.AreEqual("Omtrent verwijzingsinstructies (1915-1952) - druk: 1", actual.Books.ElementAt(0).Title, "Title should be same");
            Assert.AreEqual("Pieterse, L.J.A.", actual.Books.ElementAt(0).Author, "Author should be same");
            Assert.AreEqual("9789013150568", actual.Books.ElementAt(0).Isbn, "Isbn should be same");
            Assert.AreEqual("Kluwer", actual.Books.ElementAt(0).Publisher, "Publisher should be same");
            Assert.AreEqual(BookStatus.Locked, actual.Books.ElementAt(0).LockStatus, "Status should be same");
            Assert.AreEqual(2, actual.Books.ElementAt(0).License, "License should be same");
            Assert.AreEqual("Omtrent verwijzingsinstructies (1915-1952) - druk: 1", actual.Books.ElementAt(0).Source, "Source should be same");
            Assert.AreEqual(1, actual.TotalLockedBook);
        }

        /// <summary>
        /// Scenario: Test method for getting digibieb book list of kluwer publisher 
        /// Expectation: Result should not be null and should return kluwer publisher books 
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void NavigationFilterTest()
        {
            //Arrange
            var digibiebBooklistRequest = new DigibiebBookListRequest
            {
                CompanyId = 1,
                PageNumber = 1
            };
            _mockCompanyAccessRepository.Setup(x => x.GetLibraryBookAccessCodesByCompany(It.IsAny<int>())).Returns(DigibiebAccessCodes);
            _mockBookReadingLockRepository.Setup(x => x.GetLockedBookByCompany(It.IsAny<int>(), It.IsAny<DateTime>())).Returns(SourceIds);
            MockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(DigibiebAccessDocument);
            _mockBookPurchaseRepository.Setup(x => x.GetBooksLicense(It.IsAny<int>(),null)).Returns(GetPaidBooksData);

            //Act
            var actual = _target.GetBooks(digibiebBooklistRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.Books.Count, "Should not be zero");
            Assert.AreEqual(3957, actual.Books.ElementAt(0).AccessCodeId, "Id should be same");
            Assert.AreEqual("Omtrent verwijzingsinstructies (1915-1952) - druk: 1", actual.Books.ElementAt(0).Title, "Title should be same");
            Assert.AreEqual("Pieterse, L.J.A.", actual.Books.ElementAt(0).Author, "Author should be same");
            Assert.AreEqual("9789013150568", actual.Books.ElementAt(0).Isbn, "Isbn should be same");
            Assert.AreEqual("Kluwer", actual.Books.ElementAt(0).Publisher, "Publisher should be same");
            Assert.AreEqual(BookStatus.Locked, actual.Books.ElementAt(0).LockStatus, "Status should be same");
            Assert.AreEqual(2, actual.Books.ElementAt(0).License, "License should be same");
            Assert.AreEqual("Omtrent verwijzingsinstructies (1915-1952) - druk: 1", actual.Books.ElementAt(0).Source, "Source should be same");
            Assert.AreEqual(1, actual.TotalLockedBook);
        }

        /// <summary>
        /// Scenario: Test method verify the search on publication title 
        /// Expectation: Result should not be null and should return specific book on title
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void GetBooksWithSearchTest()
        {
            //Arrange
            var digibiebBooklistRequest = new DigibiebBookListRequest
            {
                CompanyId = 1,
                PageNumber = 1
            };
            digibiebBooklistRequest.NavigationRequest.AddRange(new List<DigibiebNavigationRequest> { new DigibiebNavigationRequest { Type = DigibiebShopFilterType.Search, Value = "druk" } });
            var accessCodes = new List<AccessCodesDTO>
            {
                new AccessCodesDTO {AccessCode1 = "DIGIBIEB_9789013123784", AccessCodeID = 1, CompID = 615},
                new AccessCodesDTO {AccessCode1 = "DIGIBIEB_9789013141542", AccessCodeID = 2, CompID = 615},
                new AccessCodesDTO {AccessCode1 = "DIGIBIEB_9789013142181", AccessCodeID = 3, CompID = 615}
            };
            _mockCompanyAccessRepository.Setup(x => x.GetLibraryBookAccessCodesByCompany(It.IsAny<int>())).Returns(accessCodes);
            _mockBookReadingLockRepository.Setup(x => x.GetLockedBookByCompany(It.IsAny<int>(), It.IsAny<DateTime>())).Returns(new List<int?>());
            MockSolrSearcher.SetupSequence(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(DigibiebSourceDocuments);
            _mockBookPurchaseRepository.Setup(x => x.GetBooksLicense(It.IsAny<int>(),null)).Returns(GetDigibiebDrukSourceData);

            //Act
            var actual = _target.GetBooks(digibiebBooklistRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(3, actual.Books.Count, "Should not be zero");
        }

        /// <summary>
        /// Scenario: Test method getting buyable books list 
        /// Expectation: Result should not be null and should return specific book on title
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void GetBuyableBooksTest()
        {
            //Arrange
            var digibiebBooklistRequest = new DigibiebBookListRequest
            {
                CompanyId = 1,
                PageNumber = 1
            };
            digibiebBooklistRequest.NavigationRequest.AddRange(new List<DigibiebNavigationRequest> { new DigibiebNavigationRequest { Type = DigibiebShopFilterType.PurchasedBooks, Value = string.Empty } });
            var accessCodes = new List<AccessCodesDTO>
            {
                new AccessCodesDTO {AccessCode1 = "DIGIBIEB_9789013123784", AccessCodeID = 1, CompID = 615},
                new AccessCodesDTO {AccessCode1 = "DIGIBIEB_9789013141542", AccessCodeID = 2, CompID = 615}
            };
            _mockCompanyAccessRepository.Setup(x => x.GetLibraryBookAccessCodesByCompany(It.IsAny<int>())).Returns(accessCodes);
            _mockBookReadingLockRepository.Setup(x => x.GetLockedBookByCompany(It.IsAny<int>(), It.IsAny<DateTime>())).Returns(new List<int?>());
            MockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(DigibiebBuyableBookDocument);
            _mockBookPurchaseRepository.Setup(x => x.GetBooksLicense(It.IsAny<int>(),null)).Returns(GetBuyableBookData);

            //Act
            var actual = _target.GetBooks(digibiebBooklistRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(2, actual.Books.Count, "Should not be zero");
        }


        /// <summary>
        /// Scenario: This test method is verifying search functionality based on of isbn number 
        /// Expectation: Result should contain single book based on isbn number.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Isbn")]
        [TestMethod]
        public void IsbnSearchTest()
        {
            //Arrange
            var digibiebBooklistRequest = new DigibiebBookListRequest
            {
                CompanyId = 1,
                PageNumber = 1
            };
            digibiebBooklistRequest.NavigationRequest.AddRange(new List<DigibiebNavigationRequest> { new DigibiebNavigationRequest { Type = DigibiebShopFilterType.Search, Value = "9789013150991" } });
            var accessCodes = new List<AccessCodesDTO>
            {
                new AccessCodesDTO {AccessCode1 = "DIGIBIEB_9789013150991", AccessCodeID = 1, CompID = 615},
                new AccessCodesDTO {AccessCode1 = "DIGIBIEB_9789013141542", AccessCodeID = 2, CompID = 615}
            };
            _mockCompanyAccessRepository.Setup(x => x.GetLibraryBookAccessCodesByCompany(It.IsAny<int>())).Returns(accessCodes);
            MockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(BookResult);

            //Act
            var actual = _target.GetBooks(digibiebBooklistRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.Books.Count, "Should not be zero");
            Assert.AreEqual("9789013150991", actual.Books.ElementAt(0).Isbn, "Book isbn should be ok");
        }

        /// <summary>
        /// Scenario: Test method getting all library and buy able books list 
        /// Expectation: Result should not be null and should return specific book on title
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void GetBooksTest()
        {
            //Arrange
            var digibiebBooklistRequest = new DigibiebBookListRequest
            {
                CompanyId = 1,
                PageNumber = 1
            };
            var accessCodes = new List<AccessCodesDTO>
            {
                new AccessCodesDTO {AccessCode1 = "DIGIBIEB_9000000000001", AccessCodeID = 3001, CompID = 1},
                new AccessCodesDTO {AccessCode1 = "DIGIBIEB_9000000000002", AccessCodeID = 3002, CompID = 1},
            };
            _mockCompanyAccessRepository.Setup(x => x.GetLibraryBookAccessCodesByCompany(It.IsAny<int>())).Returns(accessCodes);
            _mockBookReadingLockRepository.Setup(x => x.GetLockedBookByCompany(It.IsAny<int>(), It.IsAny<DateTime>())).Returns(new List<int?>());
            MockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(DigibiebBooksDocument);
            _mockBookPurchaseRepository.Setup(x => x.GetBooksLicense(It.IsAny<int>(),null)).Returns(GetDigibiebBooksData);

            //Act
            var actual = _target.GetBooks(digibiebBooklistRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(2, actual.Books.Count, "Should not be zero");
            Assert.AreEqual(0, actual.TotalBuyableBook);
            Assert.AreEqual(0, actual.TotalNonBuyableBook);
            Assert.AreEqual(0, actual.TotalAnnualPackageBook);
            Assert.AreEqual(0, actual.TotalAllInBook);
            Assert.AreEqual(0, actual.TotalCollectionAccessBook);
        }

        /// <summary>
        /// Scenario: Test method getting all library and buyable books list based on navigation request  
        /// Expectation: Result should not be null and should return specific book on title
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void NavigationTest()
        {
            //Arrange
            var digibiebBooklistRequest = new DigibiebBookListRequest
            {
                CompanyId = 1,
                PageNumber = 1
            };
            digibiebBooklistRequest.NavigationRequest.AddRange(new List<DigibiebNavigationRequest>
            {
                new DigibiebNavigationRequest {Type = DigibiebShopFilterType.Publisher, Value = "Kluwer"},
                new DigibiebNavigationRequest {Type = DigibiebShopFilterType.LockedBooks},
                new DigibiebNavigationRequest {Type = DigibiebShopFilterType.NonBuyableBooks},
                new DigibiebNavigationRequest {Type = DigibiebShopFilterType.AnnualPackageBooks},
                new DigibiebNavigationRequest {Type = DigibiebShopFilterType.AllInBooks},
                new DigibiebNavigationRequest {Type = DigibiebShopFilterType.CollectionAccess}
            });
            var solrResult = new SolrResult()
            {
                NumberFound = 2,
                Documents = new List<SolrDocument>
                {
                    new SolrDocument
                    {Fields = new List<DocumentField> {new DocumentField(SearchIndex.Publisher, "Kluwer"), new DocumentField(SearchIndex.AccessCode, new[] {"DIGIBIEB_9000000000001"}), new DocumentField(SearchIndex.Source, new[] {"Omtrent verwijzingsinstructies (1915-1952) - druk: 1"}), new DocumentField(SearchIndex.IsbnIssn, "9000000000001"), new DocumentField(SearchIndex.TitleText, "Omtrent verwijzingsinstructies (1915-1952) - druk: 1"), new DocumentField(SearchIndex.Authors, new[] {"Pieterse, L.J.A."}), new DocumentField(SearchIndex.BookPrice, 0.0f)}}
                }
            };
            var accessCodes = new List<AccessCodesDTO> { new AccessCodesDTO { AccessCode1 = "DIGIBIEB_9000000000001", AccessCodeID = 3001, CompID = 1 } };
            _mockCompanyAccessRepository.Setup(x => x.GetLibraryBookAccessCodesByCompany(It.IsAny<int>())).Returns(accessCodes);
            _mockBookReadingLockRepository.Setup(x => x.GetLockedBookByCompany(It.IsAny<int>(), It.IsAny<DateTime>())).Returns(SourceIds);
            MockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(solrResult);
            _mockBookPurchaseRepository.Setup(x => x.GetBooksLicense(It.IsAny<int>(),null)).Returns(GetNavigationData);

            //Act
            var actual = _target.GetBooks(digibiebBooklistRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.Books.Count, "Should not be zero");
        }

        /// <summary>
        /// Scenario: Test method for removal of access code by shop admin.
        /// Expectation: Response should be successful
        /// </summary>
        [TestMethod]
        public void RemoveAccessCodesTest()
        {
            //Arrange
            var publisherChange = PublishersChangeEffects(AccessCodesItems);
            var digibiebBooklistRequest = new RemoveDigibiebAccessCodeRequest
            {
                CompanyId = 1,
            };
            digibiebBooklistRequest.AccessCodes.AddRange(AccessCodesItems);
            digibiebBooklistRequest.SourceIds.AddRange(new List<int?> { 1234, 12345, 123456 });
            _mockCompanyAccessRepository.Setup(x => x.GetLibraryBookAccessCodesByCompany(It.IsAny<int>())).Returns(DigibiebAccessCodes);
            _mockAppUserRepository.Setup(x => x.GetNameAndCompanyNameById(It.IsAny<int>())).Returns(LoginUserData);
            _mockCompanyRepository.Setup(x => x.GetCompanyNameById(It.IsAny<int>())).Returns("User Company");
            _mockDigibiebAccessRightsManagement.Setup(x => x.RemoveDigibiebAccessCodes(It.IsAny<ICollection<CompanyAccessCode>>())).Returns(publisherChange);
            _mockDigibiebAccessRightsManagement.Setup(x => x.ExpireAccessCodeByCompany(It.IsAny<int>())).Verifiable();

            //Act
            var actual = _target.RemoveAccessCodes(digibiebBooklistRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual, "Status should be same");
            _mockDigibiebAccessRightsManagement.Verify(x => x.ExpireAccessCodeByCompany(It.IsAny<int>()), Times.Exactly(1));

        }

        /// <summary>
        /// Scenario: Test method for temp of removal the unassigned access code by shop admin.
        /// Expectation: Response should be no access
        /// </summary>
        [TestMethod]
        public void AuthorizedAccessCodeTest()
        {
            //Arrange
            var digibiebBooklistRequest = new RemoveDigibiebAccessCodeRequest
            {
                CompanyId = 1
            };
            digibiebBooklistRequest.AccessCodes.AddRange(AccessCodesItems);
            digibiebBooklistRequest.SourceIds.AddRange(new List<int?> { 12345, 12346, 12347 });
            digibiebBooklistRequest.AccessCodes.Add(new CompanyAccessCode { Id = 1111, CompanyId = 1, SubSiteId = 0, PublicationTitleName = "Omtrent verwijzingsinstructies (1915-1952) - druk: 1", PublisherName = "Kluwer" });
            _mockCompanyAccessRepository.Setup(x => x.GetLibraryBookAccessCodesByCompany(It.IsAny<int>())).Returns(DigibiebAccessCodes);

            //Act
            var actual = _target.RemoveAccessCodes(digibiebBooklistRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.NoAccess, actual, "Status should be same");
        }

        /// <summary>
        /// Scenario: Test method is verifying book transaction history.
        /// Expectation: expected result should be transaction history items
        /// </summary>
        [TestMethod]
        public void GetLibraryConvertBookTransactionHistoryTest()
        {
            //Arrange
            _mockBookPurchaseRepository.Setup(x => x.GetBookTransactionHistory(It.IsAny<int>(), It.IsAny<int?>(), It.IsAny<int>(), It.IsAny<int>())).Returns(GetLibraryConvertTransactionsHistory);
            _mockLibraryBookTitleSearcher.Setup(x => x.GetLibraryBookTitles(It.IsAny<LibraryBookTitleSearchRequest>(), It.IsAny<string>())).Returns(new List<LibraryBook>() { new LibraryBook() { Source = "xyz", SourceId = 123456 } });

            //Act
            var actual = _target.GetBookTransactionHistory(12345, 615, 0, 50);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(17, actual.TotalCount, "Book transaction count should be same");

            Assert.AreEqual(2, actual.TransactionHistories.ElementAt(0).License);
            Assert.AreEqual(DigibiebAddedFromType.Access, actual.TransactionHistories.ElementAt(0).AddedFrom);
            Assert.AreEqual(0, actual.TransactionHistories.ElementAt(0).BookPrice);
            Assert.AreEqual(0, actual.TransactionHistories.ElementAt(0).TotalAmount);
            Assert.AreEqual(0, actual.TransactionHistories.ElementAt(0).CreditUsed);
            Assert.AreEqual(0, actual.TransactionHistories.ElementAt(0).NetAmount);
            Assert.AreEqual("xyz", actual.Source, "Source name should be same");
        }

        /// <summary>
        /// Scenario: Test method is verifying book transaction history.
        /// Expectation: expected result should be transaction history items
        /// </summary>
        [TestMethod]
        public void GetBookTransactionHistoryTest()
        {
            //Arrange

            _mockBookPurchaseRepository.Setup(x => x.GetBookTransactionHistory(It.IsAny<int>(), It.IsAny<int?>(), It.IsAny<int>(), It.IsAny<int>())).Returns(GetBookTransactionsHistory);
            _mockLibraryBookTitleSearcher.Setup(x => x.GetLibraryBookTitles(It.IsAny<LibraryBookTitleSearchRequest>(), It.IsAny<string>())).Returns(new List<LibraryBook>() { new LibraryBook() { Source = "xyz", SourceId = 123456 } });

            //Act
            var actual = _target.GetBookTransactionHistory(12346, 615, 0, 50);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(17, actual.TotalCount, "Book transaction count should be same");
            Assert.AreEqual(DigibiebAddedFromType.Shopping, actual.TransactionHistories.ElementAt(0).AddedFrom);
            Assert.AreEqual(new decimal(50.75), actual.TransactionHistories.ElementAt(0).BookPrice);
            Assert.AreEqual(new decimal(152.25), actual.TransactionHistories.ElementAt(0).TotalAmount);
            Assert.AreEqual(new decimal(5.75), actual.TransactionHistories.ElementAt(0).CreditUsed);
            Assert.AreEqual(new decimal(146.50), actual.TransactionHistories.ElementAt(0).NetAmount);
            Assert.AreEqual("xyz", actual.Source, "Source name should be same");
        }


        /// <summary>
        /// Scenario: Test method GetBooks for Li library admin with company filter
        /// Expectation: Result should not be null and should return list of books for the specific company
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void GetBooksForLIAdminWithFilterCompanyTest()
        {
            //Arrange
            var digibiebBookListRequest = new DigibiebBookListRequest
            {
                CompanyId = 1,
                IsLiAdmin = true
            };
            digibiebBookListRequest.NavigationRequest.AddRange(new List<DigibiebNavigationRequest>
            {
                new DigibiebNavigationRequest {Type = DigibiebShopFilterType.Company, Value = "Legal Intelligence"}
            });
            var accessCodes = new List<AccessCodesDTO>
            {
                new AccessCodesDTO {AccessCode1 = "DIGIBIEB_9000000000001", AccessCodeID = 3001, CompID = 1},
                new AccessCodesDTO {AccessCode1 = "DIGIBIEB_9000000000002", AccessCodeID = 3002, CompID = 1},
            };
            _mockCompanyAccessRepository.Setup(x => x.GetLibraryBookAccessCodesByCompany(It.IsAny<int>())).Returns(accessCodes);
            _mockBookReadingLockRepository.Setup(x => x.GetLockedBookByCompany(It.IsAny<int>(), It.IsAny<DateTime>())).Returns(new List<int?>());
            MockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(DigibiebBooksDocument);
            _mockBookPurchaseRepository.Setup(x => x.GetBooksLicense(It.IsAny<int>(),null)).Returns(GetDigibiebBooksData);

            //Act
            var actual = _target.GetBooks(digibiebBookListRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(2, actual.Books.Count, "Should not be zero");
            Assert.AreEqual(0, actual.TotalBuyableBook);
            Assert.AreEqual(0, actual.TotalNonBuyableBook);
            Assert.AreEqual(0, actual.TotalAnnualPackageBook);
            Assert.AreEqual(0, actual.TotalAllInBook);
            Assert.AreEqual(0, actual.TotalCollectionAccessBook);
        }

        /// <summary>
        /// Scenario: Test method verify the search on publication title
        /// Expectation: Result should not be null and  should return list of books
        /// </summary>
        [TestMethod]
        public void GetBooksForLIAdminWithFilterSearchByTitleBookTest()
        {
            //Arrange
            var digibiebBooklistRequest = new DigibiebBookListRequest
            {
                CompanyId = 1,
                PageNumber = 1,
                IsLiAdmin = true,
                IsHideData = true,
                IsSearchTriggered = true

            };
            digibiebBooklistRequest.NavigationRequest.AddRange(new List<DigibiebNavigationRequest>
            {
                new DigibiebNavigationRequest {Type = DigibiebShopFilterType.Search, Value = "druk"},
            });

            _mockLibraryBookTitleSearcher.Setup(x => x.GetLibraryBookTitles(It.IsAny<LibraryBookTitleSearchRequest>(), It.IsAny<string>())).Returns(new List<LibraryBook>() { new LibraryBook() { Source = "Erfpacht - druk: 1 - 2020 [9789493199149]", SourceId = 12345, Author = "Kemp, B.", Publisher = "Wolters Kluwer", Isbn = "9789493199149", Title = "Erfpacht - druk: 1 - 2020" } });
            _mockBookPurchaseRepository.Setup(x => x.GetCompanyStatistic(It.IsAny<ICollection<int?>>())).Returns(GetNavigationStatistic);
            _mockBookPurchaseRepository.Setup(x => x.GetBookByCompany(It.IsAny<ICollection<int?>>(), It.IsAny<int?>(), It.IsAny<int?>(), It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<ICollection<int>>(), It.IsAny<bool>())).Returns(GetDigibiebBookResultSet);
            _mockBookPurchaseRepository.Setup(x => x.GetBooksLicense(It.IsAny<int>(),null)).Returns(GetBuyableBookData);
            _mockBookReadingLockRepository.Setup(x => x.GetLockedBookByCompany(It.IsAny<int>(), It.IsAny<DateTime>())).Returns(SourceIds);

            //Act
            var actual = _target.GetBooks(digibiebBooklistRequest);
            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.Books.Count, "Should not be zero");

        }

        /// <summary>
        /// Scenario: Test method verify the search on Isbn
        /// Expectation: Result should not be null and should return list of books
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Isbn")]
        [TestMethod]
        public void GetBooksForLIAdminWithFilterSearchByIsbnBookTest()
        {
            //Arrange
            var digibiebBooklistRequest = new DigibiebBookListRequest
            {
                CompanyId = 1,
                PageNumber = 1,
                IsLiAdmin = true,
                IsHideData = true,
                IsSearchTriggered = true

            };
            digibiebBooklistRequest.NavigationRequest.AddRange(new List<DigibiebNavigationRequest>
            {
                new DigibiebNavigationRequest {Type = DigibiebShopFilterType.Search, Value = "9789493199149"},
            });

            _mockLibraryBookTitleSearcher.Setup(x => x.GetLibraryBookTitles(It.IsAny<LibraryBookTitleSearchRequest>(), It.IsAny<string>())).Returns(new List<LibraryBook>() { new LibraryBook() { Source = "Erfpacht - druk: 1 - 2020 [9789493199149]", SourceId = 12345, Author = "Kemp, B.", Publisher = "Wolters Kluwer", Isbn = "9789493199149", Title = "Erfpacht - druk: 1 - 2020" } });
            _mockBookPurchaseRepository.Setup(x => x.GetCompanyStatistic(It.IsAny<ICollection<int?>>())).Returns(GetNavigationStatistic);
            _mockBookPurchaseRepository.Setup(x => x.GetBookByCompany(It.IsAny<ICollection<int?>>(), It.IsAny<int?>(), It.IsAny<int?>(), It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<ICollection<int>>(), It.IsAny<bool>())).Returns(GetDigibiebBookResultSet);
            _mockBookPurchaseRepository.Setup(x => x.GetBooksLicense(It.IsAny<int>(),null)).Returns(GetBuyableBookData);
            _mockBookReadingLockRepository.Setup(x => x.GetLockedBookByCompany(It.IsAny<int>(), It.IsAny<DateTime>())).Returns(SourceIds);

            //Act
            var actual = _target.GetBooks(digibiebBooklistRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.Books.Count, "Should not be zero");

        }

        /// <summary>
        /// Scenario: Test method verify the search on Author
        /// Expectation: Result should not be null and  should return list of books
        /// </summary>
        [TestMethod]
        public void GetBooksForLIAdminWithFilterSearchByAuthorBookTest()
        {
            //Arrange
            var digibiebBooklistRequest = new DigibiebBookListRequest
            {
                CompanyId = 1,
                PageNumber = 1,
                IsLiAdmin = true,
                IsHideData = true,
                IsSearchTriggered = true

            };
            digibiebBooklistRequest.NavigationRequest.AddRange(new List<DigibiebNavigationRequest>
            {
                new DigibiebNavigationRequest {Type = DigibiebShopFilterType.Search, Value = "Kemp"},
            });

            _mockLibraryBookTitleSearcher.Setup(x => x.GetLibraryBookTitles(It.IsAny<LibraryBookTitleSearchRequest>(), It.IsAny<string>())).Returns(new List<LibraryBook>() { new LibraryBook() { Source = "Erfpacht - druk: 1 - 2020 [9789493199149]", SourceId = 12345, Author = "Kemp, B.", Publisher = "Wolters Kluwer", Isbn = "9789493199149", Title = "Erfpacht - druk: 1 - 2020" } });
            _mockBookPurchaseRepository.Setup(x => x.GetCompanyStatistic(It.IsAny<ICollection<int?>>())).Returns(GetNavigationStatistic);
            _mockBookPurchaseRepository.Setup(x => x.GetBookByCompany(It.IsAny<ICollection<int?>>(), It.IsAny<int?>(), It.IsAny<int?>(), It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<ICollection<int>>(), It.IsAny<bool>())).Returns(GetDigibiebBookResultSet);
            _mockBookPurchaseRepository.Setup(x => x.GetBooksLicense(It.IsAny<int>(),null)).Returns(GetBuyableBookData);
            _mockBookReadingLockRepository.Setup(x => x.GetLockedBookByCompany(It.IsAny<int>(), It.IsAny<DateTime>())).Returns(SourceIds);

            //Act
            var actual = _target.GetBooks(digibiebBooklistRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.Books.Count, "Should not be zero");

        }

        /// <summary>
        /// Scenario: Test method GetBooks for Li library admin
        /// Expectation: Result should not be null and should return zero book
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void GetBooksForLIAdminTest()
        {
            //Arrange
            var digibiebBookListRequest = new DigibiebBookListRequest
            {
                CompanyId = 1,
                PageNumber = 1,
                IsLiAdmin = true,
                IsHideData = true
            };
            _mockBookPurchaseRepository.Setup(x => x.GetCompanyStatistic(It.IsAny<ICollection<int?>>())).Returns(GetNavigationStatistic);

            //Act
            var actual = _target.GetBooks(digibiebBookListRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.NavigationGroup.Count);
            Assert.AreEqual(DigibiebShopFilterType.Company, actual.NavigationGroup.ElementAt(0).Field);
            Assert.AreEqual(2, actual.NavigationGroup.ElementAt(0).NavigationItems.Count);
        }

        /// <summary>
        /// Scenario: Test method verify the search on publication title
        /// Expectation: Result should not be null and should return zero book
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void GetBooksForLIAdminWithFilterSearchBookTest()
        {
            //Arrange
            var digibiebBookListRequest = new DigibiebBookListRequest
            {
                CompanyId = 1,
                PageNumber = 1,
                IsLiAdmin = true,
                IsHideData = true
            };
            digibiebBookListRequest.NavigationRequest.AddRange(new List<DigibiebNavigationRequest>
            {
                new DigibiebNavigationRequest {Type = DigibiebShopFilterType.Search, Value = "druk"},
                new DigibiebNavigationRequest {Type = DigibiebShopFilterType.Company, Value = "Legal Intelligence"}
            });
            _mockBookPurchaseRepository.Setup(x => x.GetCompanyStatistic(It.IsAny<ICollection<int?>>())).Returns(GetNavigationStatistic);
            _mockLibraryBookTitleSearcher.Setup(x => x.GetLibraryBookTitles(It.IsAny<LibraryBookTitleSearchRequest>(), It.IsAny<string>())).Returns(new List<LibraryBook>() { new LibraryBook() { Source = "Erfpacht - druk: 1 - 2020 [9789493199149]", SourceId = 123456 } });

            //Act
            var actual = _target.GetBooks(digibiebBookListRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.NavigationGroup.Count);
            Assert.AreEqual(DigibiebShopFilterType.Company, actual.NavigationGroup.ElementAt(0).Field);
            Assert.AreEqual(2, actual.NavigationGroup.ElementAt(0).NavigationItems.Count);
        }

        /// <summary>
        /// Scenario: Test method getting buy able books list 
        /// Expectation: Result should not be null and should return list of books
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void GetBooksForLIAdminWithFilterBuyableBooksTest()
        {
            //Arrange
            var digibiebBookListRequest = new DigibiebBookListRequest
            {
                CompanyId = 1,
                PageNumber = 1,
                IsLiAdmin = true
            };
            digibiebBookListRequest.NavigationRequest.AddRange(new List<DigibiebNavigationRequest>
            {
                new DigibiebNavigationRequest {Type = DigibiebShopFilterType.PurchasedBooks, Value = string.Empty},
                new DigibiebNavigationRequest {Type = DigibiebShopFilterType.Publisher, Value = "Kluwer"}
            });
            var solrResult = new SolrResult()
            {
                NumberFound = 1,
                Documents = new List<SolrDocument>
                {
                    new SolrDocument
                        {Fields = new List<DocumentField> {new DocumentField(SearchIndex.Publisher, "Kluwer"), new DocumentField(SearchIndex.AccessCode, new[] { "DIGIBIEB_9789013123784" }), new DocumentField(SearchIndex.Source, new[] {"Omtrent verwijzingsinstructies (1915-1952) - druk: 1"}), new DocumentField(SearchIndex.IsbnIssn, "9000000000001"), new DocumentField(SearchIndex.TitleText, "Omtrent verwijzingsinstructies (1915-1952) - druk: 1"), new DocumentField(SearchIndex.Authors, new[] {"Pieterse, L.J.A."}), new DocumentField(SearchIndex.BookPrice, 0.0f)}}
                }
            };
            var accessCodes = new List<AccessCodesDTO>
            {
                new AccessCodesDTO {AccessCode1 = "DIGIBIEB_9789013123784", AccessCodeID = 1, CompID = 1},
                new AccessCodesDTO {AccessCode1 = "DIGIBIEB_9789013141542", AccessCodeID = 2, CompID = 1}
            };
            _mockCompanyAccessRepository.Setup(x => x.GetLibraryBookAccessCodesByCompany(It.IsAny<int>())).Returns(accessCodes);
            _mockBookReadingLockRepository.Setup(x => x.GetLockedBookByCompany(It.IsAny<int>(), It.IsAny<DateTime>())).Returns(new List<int?>());
            MockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(solrResult);
            _mockBookPurchaseRepository.Setup(x => x.GetBooksLicense(It.IsAny<int>(),null)).Returns(GetBuyableBookData);

            //Act
            var actual = _target.GetBooks(digibiebBookListRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.Books.Count, "Should not be zero");
        }

        /// <summary>
        /// Scenario: Test method getting non buy able books list 
        /// Expectation: Result should not be null and should return list of books
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void GetBooksForLIAdminWithFilterNonBuyableBooksTest()
        {
            //Arrange
            var digibiebBookListRequest = new DigibiebBookListRequest
            {
                CompanyId = 1,
                PageNumber = 1,
                IsLiAdmin = true
            };
            digibiebBookListRequest.NavigationRequest.AddRange(new List<DigibiebNavigationRequest>
            {
                new DigibiebNavigationRequest {Type = DigibiebShopFilterType.NonBuyableBooks, Value = string.Empty},
                new DigibiebNavigationRequest {Type = DigibiebShopFilterType.Publisher, Value = "Kluwer"}
            });
            var solrResult = new SolrResult()
            {
                NumberFound = 1,
                Documents = new List<SolrDocument>
                {
                    new SolrDocument
                        {Fields = new List<DocumentField> {new DocumentField(SearchIndex.Publisher, "Kluwer"), new DocumentField(SearchIndex.AccessCode, new[] { "DIGIBIEB_9789013123784" }), new DocumentField(SearchIndex.Source, new[] {"Omtrent verwijzingsinstructies (1915-1952) - druk: 1"}), new DocumentField(SearchIndex.IsbnIssn, "9000000000001"), new DocumentField(SearchIndex.TitleText, "Omtrent verwijzingsinstructies (1915-1952) - druk: 1"), new DocumentField(SearchIndex.Authors, new[] {"Pieterse, L.J.A."}), new DocumentField(SearchIndex.BookPrice, 0.0f)}}
                }
            };

            var accessCodes = new List<AccessCodesDTO>
            {
                new AccessCodesDTO {AccessCode1 = "DIGIBIEB_9789013123784", AccessCodeID = 1, CompID = 1},
                new AccessCodesDTO {AccessCode1 = "DIGIBIEB_9789013141542", AccessCodeID = 2, CompID = 1}
            };
            _mockCompanyAccessRepository.Setup(x => x.GetLibraryBookAccessCodesByCompany(It.IsAny<int>())).Returns(accessCodes);
            _mockBookReadingLockRepository.Setup(x => x.GetLockedBookByCompany(It.IsAny<int>(), It.IsAny<DateTime>())).Returns(new List<int?>());
            MockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(solrResult);
            _mockBookPurchaseRepository.Setup(x => x.GetBooksLicense(It.IsAny<int>(),null)).Returns(GetNavigationData);

            //Act
            var actual = _target.GetBooks(digibiebBookListRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.Books.Count, "Should not be zero");
        }

        /// <summary>
        /// Scenario: Test method getting annual books list 
        /// Expectation: Result should not be null and should return list of books
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void GetBooksForLIAdminWithFilterAnnualBooksTest()
        {
            //Arrange
            var digibiebBookListRequest = new DigibiebBookListRequest
            {
                CompanyId = 1,
                PageNumber = 1,
                IsLiAdmin = true
            };
            digibiebBookListRequest.NavigationRequest.AddRange(new List<DigibiebNavigationRequest>
            {
                new DigibiebNavigationRequest {Type = DigibiebShopFilterType.AnnualPackageBooks, Value = string.Empty},
                new DigibiebNavigationRequest {Type = DigibiebShopFilterType.Publisher, Value = "Kluwer"},
                new DigibiebNavigationRequest {Type = DigibiebShopFilterType.LockedBooks }
            });
            var solrResult = new SolrResult
            {
                NumberFound = 1,
                Documents = new List<SolrDocument>
                {
                    new SolrDocument
                        {Fields = new List<DocumentField> {new DocumentField(SearchIndex.Publisher, "Kluwer"), new DocumentField(SearchIndex.AccessCode, new[] { "DIGIBIEB_9789013123784" }), new DocumentField(SearchIndex.Source, new[] {"Omtrent verwijzingsinstructies (1915-1952) - druk: 1"}), new DocumentField(SearchIndex.IsbnIssn, "9000000000001"), new DocumentField(SearchIndex.TitleText, "Omtrent verwijzingsinstructies (1915-1952) - druk: 1"), new DocumentField(SearchIndex.Authors, new[] {"Pieterse, L.J.A."}), new DocumentField(SearchIndex.BookPrice, 0.0f)}}
                }
            };

            var accessCodes = new List<AccessCodesDTO>
            {
                new AccessCodesDTO {AccessCode1 = "DIGIBIEB_9789013123784", AccessCodeID = 1, CompID = 1},
                new AccessCodesDTO {AccessCode1 = "DIGIBIEB_9789013141542", AccessCodeID = 2, CompID = 1}
            };
            _mockCompanyAccessRepository.Setup(x => x.GetLibraryBookAccessCodesByCompany(It.IsAny<int>())).Returns(accessCodes);
            _mockBookReadingLockRepository.Setup(x => x.GetLockedBookByCompany(It.IsAny<int>(), It.IsAny<DateTime>())).Returns(new List<int?>());
            MockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(solrResult);
            _mockBookPurchaseRepository.Setup(x => x.GetBooksLicense(It.IsAny<int>(),null)).Returns(GetNavigationData);

            //Act
            var actual = _target.GetBooks(digibiebBookListRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.Books.Count);
        }

        /// <summary>
        /// Scenario: Test method getting all in books list 
        /// Expectation: Result should not be null and should return list of books
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void GetBooksForLIAdminWithFilterAllInBooksTest()
        {
            //Arrange
            var digibiebBookListRequest = new DigibiebBookListRequest
            {
                CompanyId = 1,
                PageNumber = 1,
                IsLiAdmin = true
            };
            digibiebBookListRequest.NavigationRequest.AddRange(new List<DigibiebNavigationRequest>
            {
                new DigibiebNavigationRequest {Type = DigibiebShopFilterType.AllInBooks, Value = string.Empty},
                new DigibiebNavigationRequest {Type = DigibiebShopFilterType.Publisher, Value = "Kluwer"},
                new DigibiebNavigationRequest {Type = DigibiebShopFilterType.LockedBooks }
            });
            var solrResult = new SolrResult
            {
                NumberFound = 1,
                Documents = new List<SolrDocument>
                {
                    new SolrDocument
                        {Fields = new List<DocumentField> {new DocumentField(SearchIndex.Publisher, "Kluwer"), new DocumentField(SearchIndex.AccessCode, new[] { "DIGIBIEB_9789013123784" }), new DocumentField(SearchIndex.Source, new[] {"Omtrent verwijzingsinstructies (1915-1952) - druk: 1"}), new DocumentField(SearchIndex.IsbnIssn, "9000000000001"), new DocumentField(SearchIndex.TitleText, "Omtrent verwijzingsinstructies (1915-1952) - druk: 1"), new DocumentField(SearchIndex.Authors, new[] {"Pieterse, L.J.A."}), new DocumentField(SearchIndex.BookPrice, 0.0f)}}
                }
            };

            var accessCodes = new List<AccessCodesDTO>
            {
                new AccessCodesDTO {AccessCode1 = "DIGIBIEB_9789013123784", AccessCodeID = 1, CompID = 1},
                new AccessCodesDTO {AccessCode1 = "DIGIBIEB_9789013141542", AccessCodeID = 2, CompID = 1}
            };
            _mockCompanyAccessRepository.Setup(x => x.GetLibraryBookAccessCodesByCompany(It.IsAny<int>())).Returns(accessCodes);
            _mockBookReadingLockRepository.Setup(x => x.GetLockedBookByCompany(It.IsAny<int>(), It.IsAny<DateTime>())).Returns(new List<int?>());
            MockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(solrResult);
            _mockBookPurchaseRepository.Setup(x => x.GetBooksLicense(It.IsAny<int>(),null)).Returns(GetNavigationData);

            //Act
            var actual = _target.GetBooks(digibiebBookListRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.Books.Count);
        }

        /// <summary>
        /// Scenario: Test method getting collection access books list 
        /// Expectation: Result should not be null and should return list of books
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void GetBooksForLIAdminWithFilterCollectionAccessBooksTest()
        {
            //Arrange
            var digibiebBookListRequest = new DigibiebBookListRequest
            {
                CompanyId = 1,
                PageNumber = 1,
                IsLiAdmin = true
            };
            digibiebBookListRequest.NavigationRequest.AddRange(new List<DigibiebNavigationRequest>
            {
                new DigibiebNavigationRequest {Type = DigibiebShopFilterType.CollectionAccess, Value = string.Empty},
                new DigibiebNavigationRequest {Type = DigibiebShopFilterType.Publisher, Value = "Kluwer"},
                new DigibiebNavigationRequest {Type = DigibiebShopFilterType.LockedBooks }
            });
            var solrResult = new SolrResult
            {
                NumberFound = 1,
                Documents = new List<SolrDocument>
                {
                    new SolrDocument
                        {Fields = new List<DocumentField> {new DocumentField(SearchIndex.Publisher, "Kluwer"), new DocumentField(SearchIndex.AccessCode, new[] { "DIGIBIEB_9789013123784" }), new DocumentField(SearchIndex.Source, new[] {"Omtrent verwijzingsinstructies (1915-1952) - druk: 1"}), new DocumentField(SearchIndex.IsbnIssn, "9000000000001"), new DocumentField(SearchIndex.TitleText, "Omtrent verwijzingsinstructies (1915-1952) - druk: 1"), new DocumentField(SearchIndex.Authors, new[] {"Pieterse, L.J.A."}), new DocumentField(SearchIndex.BookPrice, 0.0f)}}
                }
            };

            var accessCodes = new List<AccessCodesDTO>
            {
                new AccessCodesDTO {AccessCode1 = "DIGIBIEB_9789013123784", AccessCodeID = 1, CompID = 1},
                new AccessCodesDTO {AccessCode1 = "DIGIBIEB_9789013141542", AccessCodeID = 2, CompID = 1}
            };
            _mockCompanyAccessRepository.Setup(x => x.GetLibraryBookAccessCodesByCompany(It.IsAny<int>())).Returns(accessCodes);
            _mockBookReadingLockRepository.Setup(x => x.GetLockedBookByCompany(It.IsAny<int>(), It.IsAny<DateTime>())).Returns(new List<int?>());
            MockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(solrResult);
            _mockBookPurchaseRepository.Setup(x => x.GetBooksLicense(It.IsAny<int>(),null)).Returns(GetNavigationData);

            //Act
            var actual = _target.GetBooks(digibiebBookListRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.Books.Count);
        }

        /// <summary>
        /// Scenario: Test method GetBooks
        /// Expectation: Result should not be null and should return zero book
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void GetBooksForLIAdminWithNoBooksFoundTest()
        {
            //Arrange
            var digibiebBookListRequest = new DigibiebBookListRequest
            {
                CompanyId = 1,
                PageNumber = 1,
                IsLiAdmin = true
            };
            digibiebBookListRequest.NavigationRequest.AddRange(new List<DigibiebNavigationRequest>
            {
                new DigibiebNavigationRequest {Type = DigibiebShopFilterType.AnnualPackageBooks, Value = string.Empty},
                new DigibiebNavigationRequest {Type = DigibiebShopFilterType.Publisher, Value = "Kluwer"},
                new DigibiebNavigationRequest {Type = DigibiebShopFilterType.LockedBooks }
            });
            var solrResult = new SolrResult
            {
                NumberFound = 0,
                Documents = null
            };

            var accessCodes = new List<AccessCodesDTO>
            {
                new AccessCodesDTO {AccessCode1 = "DIGIBIEB_9789013123784", AccessCodeID = 1, CompID = 1},
                new AccessCodesDTO {AccessCode1 = "DIGIBIEB_9789013141542", AccessCodeID = 2, CompID = 1}
            };
            _mockCompanyAccessRepository.Setup(x => x.GetLibraryBookAccessCodesByCompany(It.IsAny<int>())).Returns(accessCodes);
            _mockBookReadingLockRepository.Setup(x => x.GetLockedBookByCompany(It.IsAny<int>(), It.IsAny<DateTime>())).Returns(new List<int?>());
            MockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(solrResult);
            _mockBookPurchaseRepository.Setup(x => x.GetBooksLicense(It.IsAny<int>(),null)).Returns(GetNavigationData);

            //Act
            var actual = _target.GetBooks(digibiebBookListRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Books.Count);
        }

        /// <summary>
        /// Scenario: Test method verify the search on publication title
        /// Expectation: Result should not be null and should return zero book
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void GetBooksForLIAdminWithFilterSearchNoBookTest()
        {
            //Arrange
            var digibiebBookListRequest = new DigibiebBookListRequest
            {
                CompanyId = 1,
                PageNumber = 1,
                IsLiAdmin = true,
                IsHideData = true
            };
            digibiebBookListRequest.NavigationRequest.AddRange(new List<DigibiebNavigationRequest>
            {
                new DigibiebNavigationRequest {Type = DigibiebShopFilterType.Search, Value = "druk"},
                new DigibiebNavigationRequest {Type = DigibiebShopFilterType.Company, Value = "Legal Intelligence"}
            });
            _mockBookPurchaseRepository.Setup(x => x.GetCompanyStatistic(It.IsAny<ICollection<int?>>())).Returns(GetNavigationStatistic);
            _mockLibraryBookTitleSearcher.Setup(x => x.GetLibraryBookTitles(It.IsAny<LibraryBookTitleSearchRequest>(), It.IsAny<string>())).Returns((ICollection<LibraryBook>)null);

            //Act
            var actual = _target.GetBooks(digibiebBookListRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.NavigationGroup.Count);
        }

        /// <summary>
        /// Scenario: Test method getting all library and buy able books list 
        /// Expectation: Result should not be null and should return specific book on title
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void GetLibraryShopFilterCountTest()
        {
            //Arrange
            var digibiebBooklistRequest = new DigibiebBookListRequest
            {
                CompanyId = 1,
                PageNumber = 1,

            };
            var accessCodes = new List<AccessCodesDTO>
            {
                new AccessCodesDTO {AccessCode1 = "DIGIBIEB_9000000000001", AccessCodeID = 3001, CompID = 1},
                new AccessCodesDTO {AccessCode1 = "DIGIBIEB_9000000000002", AccessCodeID = 3002, CompID = 1},
            };
            _mockCompanyAccessRepository.Setup(x => x.GetLibraryBookAccessCodesByCompany(It.IsAny<int>())).Returns(accessCodes);
            _mockBookReadingLockRepository.Setup(x => x.GetLockedBookByCompany(It.IsAny<int>(), It.IsAny<DateTime>())).Returns(new List<int?>());
            MockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(DigibiebShopFilterSolrResult);
            _mockBookPurchaseRepository.Setup(x => x.GetBooksLicenseSourceIdsByCompanyId(It.IsAny<int>())).Returns(GetLibraryShopData);

            //Act
            var actual = _target.GetLibraryShopFilterCount(digibiebBooklistRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.TotalBuyableBook);
            Assert.AreEqual(1, actual.TotalNonBuyableBook);
            Assert.AreEqual(1, actual.TotalAnnualPackageBook);
            Assert.AreEqual(1, actual.TotalAllInBook);
            Assert.AreEqual(1, actual.TotalCollectionAccessBook);
            Assert.AreEqual(0, actual.Books.Count);
        }

        /// <summary>
        /// Scenario: Test method for getting export data
        /// Expectation: Result should not be null and should return data for export
        /// </summary>
        [TestMethod]
        public void ExportTest()
        {
            //Arrange
            var digibiebBookListRequest = new DigibiebBookListRequest
            {
                CompanyId = 1,
                IsExport = true
            };
            _mockDigibiebBookExporter.Setup(x => x.Export(It.IsAny<DigibiebBookListRequest>())).Returns(ExcelData);

            //Act
            var actual = _target.Export(digibiebBookListRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.Length > 0);
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the access code changes for company.
        /// </summary>
        /// <param name="accessCodes">The access codes.</param>
        /// <returns>
        /// Returns publisher 
        /// </returns>
        private static string PublishersChangeEffects(ICollection<CompanyAccessCode> accessCodes)
        {
            var changeMade = new StringBuilder();
            if (accessCodes.HasItem())
            {
                foreach (var item in accessCodes)
                {

                    changeMade.Append(AuditTrail.PublisherName + item.PublisherName + ", ");
                    changeMade.Append(AuditTrail.PublicationTitleName + item.PublicationTitleName + ", ");
                }
            }
            return changeMade.ToString();
        }

        /// <summary>
        /// Gets the users.
        /// </summary>
        /// <value>
        /// The users.
        /// </value>
        private static ICollection<AppUserDTO> Users => new List<AppUserDTO>
        {
            new AppUserDTO {UserID = 1, Email = "harshad@gtl.com"},
            new AppUserDTO {UserID = 2, Email = "rathod@gtl.com"}
        };

        /// <summary>
        /// Gets the digibieb access codes.
        /// </summary>
        /// <value>
        /// The digibieb access codes.
        /// </value>
        private static ICollection<AccessCodesDTO> DigibiebAccessCodes
        {
            get
            {
                return new List<AccessCodesDTO>
                {
                    new AccessCodesDTO {AccessCode1 = "DIGIBIEB_9789013150568", AccessCodeID = 3957, CompID = 615},
                    new AccessCodesDTO {AccessCode1 = "DIGIBIEB_9789013150995", AccessCodeID = 3958, CompID = 615},
                    new AccessCodesDTO {AccessCode1 = "DIGIBIEB_9789013144536", AccessCodeID = 3959, CompID = 615}
                };
            }
        }

        /// <summary>
        /// Gets the source ids.
        /// </summary>
        /// <value>
        /// The source ids.
        /// </value>
        private static ICollection<int?> SourceIds => new List<int?> { 12345, 12345 };

        /// <summary>
        /// Gets the digibieb access document.
        /// </summary>
        /// <value>
        /// The digibieb access document.
        /// </value>
        private static SolrResult DigibiebAccessDocument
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
                                new DocumentField(SearchIndex.AccessCode, new[] {"DIGIBIEB_9789013150568"}),
                                new DocumentField(SearchIndex.Source, new[] {"Omtrent verwijzingsinstructies (1915-1952) - druk: 1"}),
                                new DocumentField(SearchIndex.IsbnIssn, "9789013150568"),
                                new DocumentField(SearchIndex.TitleText, "Omtrent verwijzingsinstructies (1915-1952) - druk: 1"),
                                new DocumentField(SearchIndex.Authors, new[] {"Pieterse, L.J.A."}),
                                new DocumentField(SearchIndex.BookPrice, 10.0f),
                                new DocumentField(SearchIndex.SourceId, 12345)
                            }
                        },
                        new SolrDocument
                        {
                            Fields = new List<DocumentField>
                            {
                                new DocumentField(SearchIndex.Publisher, "Kluwer"),
                                new DocumentField(SearchIndex.AccessCode, new[] {"DIGIBIEB_9789013150578"}),
                                new DocumentField(SearchIndex.Source, new[] {"Omtrent verwijzingsinstruct (1915-1952) - druk: 1"}),
                                new DocumentField(SearchIndex.IsbnIssn, "9789013150578"),
                                new DocumentField(SearchIndex.TitleText, "Omtrent verwijzingsinstruct (1915-1952) - druk: 1"),
                                new DocumentField(SearchIndex.Authors, new[] {"Pieterse, L.J.A."}),
                                new DocumentField(SearchIndex.BookPrice, 0.0f),
                                new DocumentField(SearchIndex.SourceId, 12345)
                            }
                        }
                    }
                };
            }
        }

        /// <summary>
        /// Gets the digibieb access document.
        /// </summary>
        /// <value>
        /// The digibieb access document.
        /// </value>
        private static SolrResult DigibiebBuyableBookDocument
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
                                new DocumentField(SearchIndex.AccessCode, new[] {"DIGIBIEB_9789013123784"}),
                                new DocumentField(SearchIndex.Source, new[] {"Verbintenissenrecht algemeen - druk: onbekend"}),
                                new DocumentField(SearchIndex.IsbnIssn, "9789013150568"),
                                new DocumentField(SearchIndex.TitleText, "Verbintenissenrecht algemeen - druk: onbekend"),
                                new DocumentField(SearchIndex.Authors, new[] {"Pieterse, L.J.A."}),
                                new DocumentField(SearchIndex.BookPrice, 25.5f),
                                new DocumentField(SearchIndex.SourceId, 12345)
                            },

                        },
                        new SolrDocument
                        {
                            Fields = new List<DocumentField>
                            {
                                new DocumentField(SearchIndex.Publisher, "Kluwer"),
                                new DocumentField(SearchIndex.AccessCode, new[] {"DIGIBIEB_9789013141542"}),
                                new DocumentField(SearchIndex.Source, new[] {"Horeca Memo 2018 - druk: onbekend"}),
                                new DocumentField(SearchIndex.IsbnIssn, "9789013150561"),
                                new DocumentField(SearchIndex.TitleText, "Horeca Memo 2018 - druk: onbekend"),
                                new DocumentField(SearchIndex.Authors, new[] {"Pieterse, L.J.A."}),
                                new DocumentField(SearchIndex.BookPrice, 50.5f),
                                new DocumentField(SearchIndex.SourceId, 12346)
                            }
                        }
                    }
                };
            }
        }

        /// <summary>
        /// Gets the book result.
        /// </summary>
        /// <value>
        /// The book result.
        /// </value>
        private static SolrResult BookResult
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
                                new DocumentField(SearchIndex.AccessCode, new[] {"DIGIBIEB_9789013150991"}),
                                new DocumentField(SearchIndex.Source, new[] {"Verbintenissenrecht algemeen - druk: onbekend"}),
                                new DocumentField(SearchIndex.IsbnIssn, "9789013150991"),
                                new DocumentField(SearchIndex.TitleText, "Verbintenissenrecht algemeen - druk: onbekend"),
                                new DocumentField(SearchIndex.Authors, new[] {"Pieterse, L.J.A."}),
                                new DocumentField(SearchIndex.BookPrice, 25.5f),
                                new DocumentField(SearchIndex.SourceId, 12345)
                            }
                        }
                    }
                };
            }
        }

        /// <summary>
        /// Gets the digibieb books document.
        /// </summary>
        /// <value>
        /// The digibieb books document.
        /// </value>
        private static SolrResult DigibiebBooksDocument
        {
            get
            {
                return new SolrResult
                {
                    NumberFound = 2,
                    Documents = new List<SolrDocument>
                    {
                        new SolrDocument
                        {Fields = new List<DocumentField> {new DocumentField(SearchIndex.Publisher, "Kluwer"), new DocumentField(SearchIndex.AccessCode, new[] {"DIGIBIEB_9000000000001"}), new DocumentField(SearchIndex.Source, new[] {"Omtrent verwijzingsinstructies (1915-1952) - druk: 1"}), new DocumentField(SearchIndex.IsbnIssn, "9000000000001"), new DocumentField(SearchIndex.TitleText, "Omtrent verwijzingsinstructies (1915-1952) - druk: 1"), new DocumentField(SearchIndex.Authors, new[] {"Pieterse, L.J.A."}), new DocumentField(SearchIndex.BookPrice, 0.0f)}},
                        new SolrDocument
                        {Fields = new List<DocumentField> {new DocumentField(SearchIndex.Publisher, "Kluwer"), new DocumentField(SearchIndex.AccessCode, new[] {"DIGIBIEB_9000000000002"}), new DocumentField(SearchIndex.Source, new[] {"Wegwijzer van Waterwet naar Omgevingswet 2018 - druk: 1"}), new DocumentField(SearchIndex.IsbnIssn, "9000000000002"), new DocumentField(SearchIndex.TitleText, "Wegwijzer van Waterwet naar Omgevingswet 2018 - druk: 1"), new DocumentField(SearchIndex.Authors, new[] {"Rijkom van, E.P."}), new DocumentField(SearchIndex.BookPrice, 50.5f)}}
                    },
                    FacetFields = new Dictionary<string, ICollection<KeyValuePair<string, int>>> { { SearchIndex.Publisher, new List<KeyValuePair<string, int>> { new KeyValuePair<string, int>("Kluwer", 2) } } }
                };
            }
        }

        /// <summary>
        /// Gets the digibieb source documents.
        /// </summary>
        /// <value>
        /// The digibieb source documents.
        /// </value>
        private static SolrResult DigibiebSourceDocuments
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
                                new DocumentField(SearchIndex.AccessCode, new[] {"DIGIBIEB_9789013123784"}),
                                new DocumentField(SearchIndex.Source, new[] {"Dividendbelasting - druk: 26"}),
                                new DocumentField(SearchIndex.IsbnIssn, "9789013123784"),
                                new DocumentField(SearchIndex.TitleText, "Dividendbelasting - druk: 26"),
                                new DocumentField(SearchIndex.Authors, new[] {"Douma, S.C.W."})
                            }
                        },
                        new SolrDocument
                        {
                            Fields = new List<DocumentField>
                            {
                                new DocumentField(SearchIndex.Publisher, "Kluwer"),
                                new DocumentField(SearchIndex.AccessCode, new[] {"DIGIBIEB_9789013141542"}),
                                new DocumentField(SearchIndex.Source, new[] {"Verbintenissenrecht algemeen - druk: onbekend"}),
                                new DocumentField(SearchIndex.IsbnIssn, "9789013141542"),
                                new DocumentField(SearchIndex.TitleText, "Verbintenissenrecht algemeen - druk: onbekend"),
                                new DocumentField(SearchIndex.Authors, new[] {"Jong de, G.T."})
                            }
                        },
                        new SolrDocument
                        {
                            Fields = new List<DocumentField>
                            {
                                new DocumentField(SearchIndex.Publisher, "Kluwer"),
                                new DocumentField(SearchIndex.AccessCode, new[] {"DIGIBIEB_9789013142181"}),
                                new DocumentField(SearchIndex.Source, new[] {"Horeca Memo 2018 - druk: onbekend"}),
                                new DocumentField(SearchIndex.IsbnIssn, "9789013142181"),
                                new DocumentField(SearchIndex.TitleText, "Horeca Memo 2018 - druk: onbekend"),
                                new DocumentField(SearchIndex.Authors, new[] {"Rijkom van, E.P."})
                            }
                        }
                    }
                };
            }
        }

        /// <summary>
        /// Gets the user detail.
        /// </summary>
        /// <value>
        /// The user detail.
        /// </value>
        private static AppUserDTO LoginUserData
        {
            get
            {
                return new AppUserDTO
                {
                    FullName = "Admin User",
                    CompanyName = "Admin Company"
                };
            }
        }

        /// <summary>
        /// Gets the access codes items.
        /// </summary>
        /// <value>
        /// The access codes items.
        /// </value>
        private static List<CompanyAccessCode> AccessCodesItems
        {
            get
            {
                return new List<CompanyAccessCode>
                {
                    new CompanyAccessCode {Id = 3957, CompanyId = 1, SubSiteId = 0, PublicationTitleName = "Omtrent verwijzingsinstructies (1915-1952) - druk: 1", PublisherName = "Kluwer"},
                    new CompanyAccessCode {Id = 3958, CompanyId = 1, SubSiteId = 0, PublicationTitleName = "Wegwijzer van Waterwet naar Omgevingswet 2018 - druk: 1", PublisherName = "Kluwer"},
                    new CompanyAccessCode {Id = 3959, CompanyId = 1, SubSiteId = 0, PublicationTitleName = "Belastingwetten - pocketeditie 2018 - druk: 1", PublisherName = "Kluwer"}
                };
            }
        }

        /// <summary>
        /// Gets the paid books data.
        /// </summary>
        /// <returns>
        /// Returns paid books data
        /// </returns>
        private static DataSet GetPaidBooksData()
        {
            var paidBooksData = new DataSet { Locale = CultureInfo.InvariantCulture };
            var paidBooksTable = new DataTable { Locale = CultureInfo.InvariantCulture };
            paidBooksTable.Clear();
            paidBooksTable.Columns.Add("License", typeof(int));
            paidBooksTable.Columns.Add("AddedFrom", typeof(string));
            paidBooksTable.Columns.Add("FullName", typeof(string));
            paidBooksTable.Columns.Add("Email", typeof(string));
            paidBooksTable.Columns.Add("Price", typeof(decimal));
            paidBooksTable.Columns.Add("SourceId", typeof(int));
            paidBooksTable.Columns.Add("Reference", typeof(string));
            paidBooksTable.Columns.Add("CompanyId", typeof(int));
            paidBooksTable.Columns.Add("DateModified", typeof(DateTime));
            var dataRow = paidBooksTable.NewRow();
            dataRow["License"] = 2;
            dataRow["AddedFrom"] = DigibiebAddedFromType.Shopping;
            dataRow["FullName"] = "User-x";
            dataRow["Email"] = "Userx@xyz.com";
            dataRow["Price"] = new decimal(40.50);
            dataRow["SourceId"] = 12345;
            dataRow["CompanyId"] = 1;
            paidBooksTable.Rows.Add(dataRow);
            paidBooksData.Tables.Add(paidBooksTable);
            return paidBooksData;
        }

        /// <summary>
        /// Gets the library convert transactions history.
        /// </summary>
        /// <returns>
        /// Returns library convert transactions history
        /// </returns>
        private static DataSet GetLibraryConvertTransactionsHistory()
        {
            var transactionHistory = new DataSet { Locale = CultureInfo.InvariantCulture };
            var transactionHistoryTable = new DataTable { Locale = CultureInfo.InvariantCulture };
            transactionHistoryTable.Clear();
            transactionHistoryTable.Columns.Add("PurchasedDate", typeof(DateTime));
            transactionHistoryTable.Columns.Add("License", typeof(int));
            transactionHistoryTable.Columns.Add("AddedFrom", typeof(string));
            transactionHistoryTable.Columns.Add("FullName", typeof(string));
            transactionHistoryTable.Columns.Add("Email", typeof(string));
            transactionHistoryTable.Columns.Add("Reference", typeof(string));
            transactionHistoryTable.Columns.Add("Price", typeof(decimal));
            transactionHistoryTable.Columns.Add("TotalRows", typeof(int));
            transactionHistoryTable.Columns.Add("CreditUsed", typeof(decimal));
            var dataRow = transactionHistoryTable.NewRow();
            dataRow["PurchasedDate"] = new DateTime(2019, 06, 17);
            dataRow["License"] = 2;
            dataRow["AddedFrom"] = DigibiebAddedFromType.Access;
            dataRow["FullName"] = "LI Admin";
            dataRow["Email"] = "liadmin@li.comx";
            dataRow["Reference"] = "order-number-123";
            dataRow["Price"] = new decimal(0);
            dataRow["TotalRows"] = 17;
            dataRow["CreditUsed"] = 0;
            transactionHistoryTable.Rows.Add(dataRow);
            transactionHistory.Tables.Add(transactionHistoryTable);
            return transactionHistory;
        }

        /// <summary>
        /// Gets the book transactions history.
        /// </summary>
        /// <returns>
        /// Returns book transactions history
        /// </returns>
        private static DataSet GetBookTransactionsHistory()
        {
            var transactionHistory = new DataSet { Locale = CultureInfo.InvariantCulture };
            transactionHistory.Tables.Add(GetTransactionHistoryTable());
            return transactionHistory;
        }

        /// <summary>
        /// Gets the transaction history table.
        /// </summary>
        /// <returns>
        /// Returns transaction history table
        /// </returns>
        private static DataTable GetTransactionHistoryTable()
        {
            var transactionHistoryTable = new DataTable { Locale = CultureInfo.InvariantCulture };
            transactionHistoryTable.Columns.Add("PurchasedDate", typeof(DateTime));
            transactionHistoryTable.Columns.Add("License", typeof(int));
            transactionHistoryTable.Columns.Add("AddedFrom", typeof(string));
            transactionHistoryTable.Columns.Add("FullName", typeof(string));
            transactionHistoryTable.Columns.Add("Email", typeof(string));
            transactionHistoryTable.Columns.Add("Reference", typeof(string));
            transactionHistoryTable.Columns.Add("Price", typeof(decimal));
            transactionHistoryTable.Columns.Add("TotalRows", typeof(int));
            transactionHistoryTable.Columns.Add("CreditUsed", typeof(decimal));
            var dataRow = transactionHistoryTable.NewRow();
            dataRow["PurchasedDate"] = new DateTime(2019, 06, 18);
            dataRow["License"] = 3;
            dataRow["AddedFrom"] = DigibiebAddedFromType.Shopping;
            dataRow["FullName"] = "LI Admin";
            dataRow["Email"] = "liadmin@li.comx";
            dataRow["Reference"] = "order-number-123";
            dataRow["Price"] = new decimal(50.75);
            dataRow["TotalRows"] = 17;
            dataRow["CreditUsed"] = new decimal(5.75);
            transactionHistoryTable.Rows.Add(dataRow);
            return transactionHistoryTable;
        }

        /// <summary>
        /// Gets the digibieb druk source data.
        /// </summary>
        /// <returns>
        /// Returns digibieb druk source data
        /// </returns>
        private static DataSet GetDigibiebDrukSourceData()
        {
            var digibiebDrukSourceData = new DataSet { Locale = CultureInfo.InvariantCulture };
            var digibiebDrukSourceTable = new DataTable { Locale = CultureInfo.InvariantCulture };
            digibiebDrukSourceTable.Clear();
            digibiebDrukSourceTable.Columns.Add("License", typeof(int));
            digibiebDrukSourceTable.Columns.Add("AddedFrom", typeof(string));
            digibiebDrukSourceTable.Columns.Add("FullName", typeof(string));
            digibiebDrukSourceTable.Columns.Add("Email", typeof(string));
            digibiebDrukSourceTable.Columns.Add("SourceId", typeof(int));
            digibiebDrukSourceTable.Columns.Add("CompanyId", typeof(int));
            digibiebDrukSourceTable.Columns.Add("CreditUsed", typeof(decimal));
            digibiebDrukSourceTable.Columns.Add("Reference", typeof(string));
            digibiebDrukSourceTable.Columns.Add("DateModified", typeof(DateTime));
            digibiebDrukSourceTable.Columns.Add("Price", typeof(decimal));
            var dataRow = digibiebDrukSourceTable.NewRow();
            dataRow["License"] = 2;
            dataRow["AddedFrom"] = DigibiebAddedFromType.Access;
            dataRow["FullName"] = "User-x";
            dataRow["Email"] = "Userx@xyz.com";
            dataRow["SourceId"] = 12345;
            dataRow["CompanyId"] = 1;
            digibiebDrukSourceTable.Rows.Add(dataRow);
            dataRow = digibiebDrukSourceTable.NewRow();
            dataRow["License"] = 10;
            dataRow["AddedFrom"] = DigibiebAddedFromType.Access;
            dataRow["FullName"] = "User-x";
            dataRow["Email"] = "Userx@xyz.com";
            dataRow["SourceId"] = 12346;
            dataRow["CompanyId"] = 1;
            digibiebDrukSourceTable.Rows.Add(dataRow);
            dataRow = digibiebDrukSourceTable.NewRow();
            dataRow["License"] = 2;
            dataRow["AddedFrom"] = DigibiebAddedFromType.Access;
            dataRow["FullName"] = "User-x";
            dataRow["Email"] = "Userx@xyz.com";
            dataRow["SourceId"] = 12347;
            dataRow["CompanyId"] = 1;
            digibiebDrukSourceTable.Rows.Add(dataRow);
            digibiebDrukSourceData.Tables.Add(digibiebDrukSourceTable);
            return digibiebDrukSourceData;
        }

        /// <summary>
        /// Gets the buyable book data.
        /// </summary>
        /// <returns>
        /// Returns buyable book data
        /// </returns>
        private static DataSet GetBuyableBookData()
        {
            var buyableBookData = new DataSet { Locale = CultureInfo.InvariantCulture };
            var buyableBookTable = new DataTable { Locale = CultureInfo.InvariantCulture };
            buyableBookTable.Clear();
            buyableBookTable.Columns.Add("DateModified", typeof(DateTime));
            buyableBookTable.Columns.Add("License", typeof(int));
            buyableBookTable.Columns.Add("AddedFrom", typeof(string));
            buyableBookTable.Columns.Add("FullName", typeof(string));
            buyableBookTable.Columns.Add("Email", typeof(string));
            buyableBookTable.Columns.Add("Price", typeof(decimal));
            buyableBookTable.Columns.Add("SourceId", typeof(int));
            buyableBookTable.Columns.Add("CompanyId", typeof(int));
            buyableBookTable.Columns.Add("Reference", typeof(string));
            var dataRow = buyableBookTable.NewRow();
            dataRow["DateModified"] = new DateTime(2018, 10, 5);
            dataRow["License"] = 1;
            dataRow["AddedFrom"] = DigibiebAddedFromType.Access;
            dataRow["FullName"] = "User-x";
            dataRow["Email"] = "Userx@xyz.com";
            dataRow["Price"] = new decimal(25.50);
            dataRow["SourceId"] = 12345;
            dataRow["CompanyId"] = 1;
            buyableBookTable.Rows.Add(dataRow);
            dataRow = buyableBookTable.NewRow();
            dataRow["DateModified"] = new DateTime(2018, 1, 5);
            dataRow["License"] = 10;
            dataRow["AddedFrom"] = DigibiebAddedFromType.Shopping;
            dataRow["FullName"] = "User-x";
            dataRow["Email"] = "Userx@xyz.com";
            dataRow["Price"] = new decimal(50.50);
            dataRow["SourceId"] = 12346;
            dataRow["CompanyId"] = 1;
            buyableBookTable.Rows.Add(dataRow);
            dataRow = buyableBookTable.NewRow();
            dataRow["DateModified"] = new DateTime(2018, 1, 5);
            dataRow["License"] = 10;
            dataRow["AddedFrom"] = DigibiebAddedFromType.AccessAllIn;
            dataRow["FullName"] = "User-x";
            dataRow["Email"] = "Userx@xyz.com";
            dataRow["Price"] = new decimal(50.50);
            dataRow["SourceId"] = 12345;
            dataRow["CompanyId"] = 742;
            buyableBookTable.Rows.Add(dataRow);
            buyableBookData.Tables.Add(buyableBookTable);
            return buyableBookData;
        }

        /// <summary>
        /// Gets the digibieb books data.
        /// </summary>
        /// <returns>
        /// Returns digibieb books data
        /// </returns>
        private static DataSet GetDigibiebBooksData()
        {
            var digibiebBooksData = new DataSet { Locale = CultureInfo.InvariantCulture };
            var digibiebBooksTable = new DataTable { Locale = CultureInfo.InvariantCulture };
            digibiebBooksTable.Clear();
            digibiebBooksTable.Columns.Add("DateModified", typeof(DateTime));
            digibiebBooksTable.Columns.Add("License", typeof(int));
            digibiebBooksTable.Columns.Add("AddedFrom", typeof(string));
            digibiebBooksTable.Columns.Add("FullName", typeof(string));
            digibiebBooksTable.Columns.Add("Email", typeof(string));
            digibiebBooksTable.Columns.Add("Price", typeof(decimal));
            digibiebBooksTable.Columns.Add("SourceId", typeof(int));
            digibiebBooksTable.Columns.Add("Reference", typeof(string));
            digibiebBooksTable.Columns.Add("CompanyId", typeof(int));
            var dataRow = digibiebBooksTable.NewRow();
            dataRow["DateModified"] = new DateTime(2018, 10, 5);
            dataRow["License"] = 1;
            dataRow["AddedFrom"] = DigibiebAddedFromType.AnnualPackage;
            dataRow["FullName"] = "User-x";
            dataRow["Email"] = "Userx@xyz.com";
            dataRow["Price"] = new decimal(0.0);
            dataRow["SourceId"] = 12345;
            dataRow["CompanyId"] = 1;
            digibiebBooksTable.Rows.Add(dataRow);
            dataRow = digibiebBooksTable.NewRow();
            dataRow["DateModified"] = new DateTime(2018, 1, 5);
            dataRow["License"] = 2;
            dataRow["AddedFrom"] = DigibiebAddedFromType.Access;
            dataRow["FullName"] = "User-x";
            dataRow["Email"] = "Userx@xyz.com";
            dataRow["Price"] = new decimal(50.50);
            dataRow["SourceId"] = 12346;
            dataRow["CompanyId"] = 1;
            digibiebBooksTable.Rows.Add(dataRow);
            dataRow = digibiebBooksTable.NewRow();
            dataRow["DateModified"] = new DateTime(2021, 12, 27);
            dataRow["License"] = 3;
            dataRow["AddedFrom"] = DigibiebAddedFromType.AccessAllIn;
            dataRow["FullName"] = "User-x";
            dataRow["Email"] = "Userx@xyz.com";
            dataRow["Price"] = new decimal(40.50);
            dataRow["SourceId"] = 12347;
            dataRow["CompanyId"] = 1;
            digibiebBooksTable.Rows.Add(dataRow);
            dataRow = digibiebBooksTable.NewRow();
            dataRow["DateModified"] = new DateTime(2021, 12, 27);
            dataRow["License"] = 2;
            dataRow["AddedFrom"] = DigibiebAddedFromType.CollectionAccess;
            dataRow["FullName"] = "User-x";
            dataRow["Email"] = "Userx@xyz.com";
            dataRow["Price"] = new decimal(80.50);
            dataRow["SourceId"] = 12348;
            dataRow["CompanyId"] = 1;
            digibiebBooksTable.Rows.Add(dataRow);
            dataRow = digibiebBooksTable.NewRow();
            dataRow["DateModified"] = new DateTime(2021, 12, 27);
            dataRow["License"] = 2;
            dataRow["AddedFrom"] = DigibiebAddedFromType.Shopping;
            dataRow["FullName"] = "User-x";
            dataRow["Email"] = "Userx@xyz.com";
            dataRow["Price"] = new decimal(80.50);
            dataRow["SourceId"] = 12348;
            dataRow["CompanyId"] = 1;
            digibiebBooksTable.Rows.Add(dataRow);
            dataRow = digibiebBooksTable.NewRow();
            dataRow["DateModified"] = new DateTime(2021, 12, 27);
            dataRow["License"] = 2;
            dataRow["AddedFrom"] = DigibiebAddedFromType.ShoppingCredit;
            dataRow["FullName"] = "User-x";
            dataRow["Email"] = "Userx@xyz.com";
            dataRow["Price"] = new decimal(80.50);
            dataRow["SourceId"] = 12348;
            dataRow["CompanyId"] = 1;
            digibiebBooksTable.Rows.Add(dataRow);
            digibiebBooksData.Tables.Add(digibiebBooksTable);
            return digibiebBooksData;
        }

        /// <summary>
        /// Gets the navigation data.
        /// </summary>
        /// <returns>
        /// Returns navigation data
        /// </returns>
        private static DataSet GetNavigationData()
        {
            var navigationData = new DataSet { Locale = CultureInfo.InvariantCulture };
            var navigationTable = new DataTable { Locale = CultureInfo.InvariantCulture };
            navigationTable.Clear();
            navigationTable.Columns.Add("DateModified", typeof(DateTime));
            navigationTable.Columns.Add("License", typeof(int));
            navigationTable.Columns.Add("AddedFrom", typeof(string));
            navigationTable.Columns.Add("FullName", typeof(string));
            navigationTable.Columns.Add("Email", typeof(string));
            navigationTable.Columns.Add("Price", typeof(decimal));
            navigationTable.Columns.Add("SourceId", typeof(int));
            navigationTable.Columns.Add("CompanyId", typeof(int));
            navigationTable.Columns.Add("Reference", typeof(string));
            var dataRow = navigationTable.NewRow();
            dataRow["DateModified"] = new DateTime(2018, 10, 5);
            dataRow["License"] = 1;
            dataRow["AddedFrom"] = DigibiebAddedFromType.AnnualPackage;
            dataRow["FullName"] = "User-x";
            dataRow["Email"] = "Userx@xyz.com";
            dataRow["Price"] = new decimal(0.0);
            dataRow["SourceId"] = 12345;
            dataRow["CompanyId"] = 1;
            navigationTable.Rows.Add(dataRow);
            dataRow = navigationTable.NewRow();
            dataRow["DateModified"] = new DateTime(2018, 1, 5);
            dataRow["License"] = 2;
            dataRow["AddedFrom"] = DigibiebAddedFromType.Access;
            dataRow["FullName"] = "User-x";
            dataRow["Email"] = "Userx@xyz.com";
            dataRow["Price"] = new decimal(50.50);
            dataRow["SourceId"] = 12346;
            dataRow["CompanyId"] = 1;
            navigationTable.Rows.Add(dataRow);
            dataRow = navigationTable.NewRow();
            dataRow["DateModified"] = new DateTime(2021, 12, 27);
            dataRow["License"] = 3;
            dataRow["AddedFrom"] = DigibiebAddedFromType.AccessAllIn;
            dataRow["FullName"] = "User-x";
            dataRow["Email"] = "Userx@xyz.com";
            dataRow["Price"] = new decimal(40.50);
            dataRow["SourceId"] = 12347;
            dataRow["CompanyId"] = 1;
            navigationTable.Rows.Add(dataRow);
            dataRow = navigationTable.NewRow();
            dataRow["DateModified"] = new DateTime(2021, 12, 27);
            dataRow["License"] = 2;
            dataRow["AddedFrom"] = DigibiebAddedFromType.CollectionAccess;
            dataRow["FullName"] = "User-x";
            dataRow["Email"] = "Userx@xyz.com";
            dataRow["Price"] = new decimal(80.50);
            dataRow["SourceId"] = 12348;
            dataRow["CompanyId"] = 1;
            navigationTable.Rows.Add(dataRow);
            dataRow = navigationTable.NewRow();
            dataRow["DateModified"] = new DateTime(2021, 12, 27);
            dataRow["License"] = 2;
            dataRow["AddedFrom"] = DigibiebAddedFromType.AnnualPackage;
            dataRow["FullName"] = "User-x";
            dataRow["Email"] = "Userx@xyz.com";
            dataRow["Price"] = new decimal(30.50);
            dataRow["SourceId"] = 12349;
            dataRow["CompanyId"] = 1;
            navigationTable.Rows.Add(dataRow);
            navigationData.Tables.Add(navigationTable);
            return navigationData;
        }

        /// <summary>
        /// Gets the navigation statistic.
        /// </summary>
        /// <returns>
        /// Returns navigation statistic
        /// </returns>
        private static DataSet GetNavigationStatistic()
        {
            var nonExclude = new DataSet { Locale = CultureInfo.InvariantCulture };
            var bookTable = new DataTable { Locale = CultureInfo.InvariantCulture };
            bookTable.Clear();
            bookTable.Columns.Add("Name", typeof(string));
            bookTable.Columns.Add("CompID", typeof(int));
            bookTable.Columns.Add("BookCount", typeof(int));
            var dataRow = bookTable.NewRow();
            dataRow["Name"] = "Legal Intelligence";
            dataRow["CompID"] = 1;
            dataRow["BookCount"] = 4;
            bookTable.Rows.Add(dataRow);
            dataRow = bookTable.NewRow();
            dataRow["Name"] = "Moon Company";
            dataRow["CompID"] = 742;
            dataRow["BookCount"] = 1;
            bookTable.Rows.Add(dataRow);
            nonExclude.Tables.Add(bookTable);
            return nonExclude;
        }

        /// <summary>
        /// Gets the digibieb book result set.
        /// </summary>
        /// <returns>
        /// Returns digibieb book result set
        /// </returns>
        private static DataSet GetDigibiebBookResultSet()
        {
            var nonExclude = new DataSet { Locale = CultureInfo.InvariantCulture };
            var bookTable = new DataTable { Locale = CultureInfo.InvariantCulture };
            bookTable.Clear();
            bookTable.Columns.Add("SourceId", typeof(int));
            bookTable.Columns.Add("License", typeof(int));
            bookTable.Columns.Add("Price", typeof(decimal));
            bookTable.Columns.Add("Name", typeof(string));
            bookTable.Columns.Add("CompId", typeof(int));
            bookTable.Columns.Add("TotalRows", typeof(int));
            var dataRow = bookTable.NewRow();
            dataRow["SourceId"] = 12345;
            dataRow["License"] = 20;
            dataRow["Price"] = 75.00;
            dataRow["Name"] = "Company-X";
            dataRow["CompId"] = "742";
            dataRow["TotalRows"] = 55;
            bookTable.Rows.Add(dataRow);
            nonExclude.Tables.Add(bookTable);
            return nonExclude;
        }

        /// <summary>
        /// Gets the digibieb shop filter solr result.
        /// </summary>
        /// <value>
        /// The digibieb shop filter solr result.
        /// </value>
        private static SolrResult DigibiebShopFilterSolrResult
        {
            get
            {
                return new SolrResult
                {
                    NumberFound = 0,
                    JsonFacet = new JsonFacetResult
                    {
                        Facets = new Dictionary<string, JsonFacet>
                        {
                            {
                                DigibiebShopFilterType.PurchasedBooks, new JsonFacet{Count = 1}
                            },
                            {
                                DigibiebShopFilterType.NonBuyableBooks, new JsonFacet{Count = 1}
                            },
                            {
                                DigibiebShopFilterType.AnnualPackageBooks, new JsonFacet{Count = 1}
                            },
                            {
                                DigibiebShopFilterType.AllInBooks, new JsonFacet{Count = 1}
                            },
                            {
                                DigibiebShopFilterType.CollectionAccess, new JsonFacet{Count = 1}
                            }
                        }
                    }
                };
            }
        }

        /// <summary>
        /// Gets the library shop data.
        /// </summary>
        /// <returns>
        /// Returns library shop data
        /// </returns>
        private static DataSet GetLibraryShopData()
        {
            var digibiebBooksData = new DataSet { Locale = CultureInfo.InvariantCulture };
            var digibiebBooksTable = new DataTable { Locale = CultureInfo.InvariantCulture };
            digibiebBooksTable.Clear();
            digibiebBooksTable.Columns.Add("AddedFrom", typeof(string));
            digibiebBooksTable.Columns.Add("SourceId", typeof(int));
            var dataRow = digibiebBooksTable.NewRow();
            dataRow["AddedFrom"] = DigibiebAddedFromType.AnnualPackage;
            dataRow["SourceId"] = 12345;
            digibiebBooksTable.Rows.Add(dataRow);
            dataRow = digibiebBooksTable.NewRow();
            dataRow["AddedFrom"] = DigibiebAddedFromType.Access;
            dataRow["SourceId"] = 12346;
            digibiebBooksTable.Rows.Add(dataRow);
            dataRow = digibiebBooksTable.NewRow();
            dataRow["AddedFrom"] = DigibiebAddedFromType.AccessAllIn;
            dataRow["SourceId"] = 12347;
            digibiebBooksTable.Rows.Add(dataRow);
            dataRow = digibiebBooksTable.NewRow();
            dataRow["AddedFrom"] = DigibiebAddedFromType.CollectionAccess;
            dataRow["SourceId"] = 12348;
            digibiebBooksTable.Rows.Add(dataRow);
            dataRow = digibiebBooksTable.NewRow();
            dataRow["AddedFrom"] = DigibiebAddedFromType.Shopping;
            dataRow["SourceId"] = 12348;
            digibiebBooksTable.Rows.Add(dataRow);
            dataRow = digibiebBooksTable.NewRow();
            dataRow["AddedFrom"] = DigibiebAddedFromType.ShoppingCredit;
            dataRow["SourceId"] = 12348;
            digibiebBooksTable.Rows.Add(dataRow);
            digibiebBooksData.Tables.Add(digibiebBooksTable);
            return digibiebBooksData;
        }

        /// <summary>
        /// Gets the excel data.
        /// </summary>
        /// <value>
        /// The excel data.
        /// </value>
        private static byte[] ExcelData
        {
            get
            {
                const string excelData = "R0lGODlhAQABAIAAAAAAAAAAACH5BAAAAAAALAAAAAABAAEAAAICTAEAOw==";
                return Convert.FromBase64String(excelData);
            }
        }

        #endregion
    }
}