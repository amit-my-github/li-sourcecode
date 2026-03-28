using LI.BusinessLayer.Digibieb;
using LI.BusinessLayer.Mail;
using LI.BusinessLayer.Search.Library;
using LI.BusinessLayer.Search.Library.Data;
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
using LI.Model.BusinessModel.Digibieb;
using LI.Model.BusinessModel.Library;
using LI.Model.BusinessModel.Mail;
using LI.SolrClient;
using LI.SolrClient.Configuration;
using LI.SolrClient.Query;
using LI.SolrClient.Results;
using LI.SolrClient.Search;
using LI.SolrClient.Search.Facet;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;

namespace LI.BusinessLayer.Test.Digibieb
{
    /// <summary>
    /// Digibieb publisher books provider test class
    /// </summary>
    [TestClass]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
    public class DigibiebPublisherBooksProviderTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IDigibiebPublisherBooksProvider _target;

        /// <summary>
        /// The digibieb unit of work
        /// </summary>
        private IDigibiebUnitOfWork _digibiebUnitOfWork;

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
        /// The mock digibieb excel generator
        /// </summary>
        private Mock<IDigibiebExcelGenerator> _mockDigibiebExcelGenerator;

        /// <summary>
        /// The mock mail manager
        /// </summary>
        private Mock<IMailManager> _mockMailManager;

        /// <summary>
        /// The mock library credit repository
        /// </summary>
        private Mock<ILibraryCreditRepository> _mockLibraryCreditRepository;

        /// <summary>
        /// The mock book contract repository
        /// </summary>
        private Mock<IBookContractRepository> _mockBookContractRepository;

        /// <summary>
        /// The mock library book title searcher
        /// </summary>
        private Mock<ILibraryBookTitleSearcher> _mockLibraryBookTitleSearcher;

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
            _mockPublisherRepository = new Mock<IPublisherRepository>();
            _mockDigibiebExcelGenerator = new Mock<IDigibiebExcelGenerator>();
            _mockMailManager = new Mock<IMailManager>();
            MockSolrSearcher = new Mock<ISolrSearcher>();
            _mockLibraryCreditRepository = new Mock<ILibraryCreditRepository>();
            _mockBookContractRepository = new Mock<IBookContractRepository>();
            _digibiebUnitOfWork = new DigibiebUnitOfWork(_mockBookLicenseRepository.Object, _mockCompanyAccessRepository.Object, _mockBookReadingLockRepository.Object, _mockAppUserRepository.Object, _mockCompanyRepository.Object, _mockBookPurchaseRepository.Object, _mockCompanySiteAccessRepository.Object, _mockAccessCodeRepository.Object, _mockKnowhowCustomerIntegrationRepository.Object, _mockPublisherRepository.Object, _mockLibraryCreditRepository.Object, _mockBookContractRepository.Object);
            _mockLibraryBookTitleSearcher = new Mock<ILibraryBookTitleSearcher>();
            _target = new DigibiebPublisherBooksProvider(SubSiteCode.LegalIntelligence, _digibiebUnitOfWork, _mockDigibiebExcelGenerator.Object, _mockMailManager.Object, _mockLibraryBookTitleSearcher.Object)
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
        /// Scenario: Test method verify null request parameter. 
        /// Expectation: Result should be not contain any book item. 
        /// </summary>
        [TestMethod]
        public void GetBooksNullRequestTest()
        {
            //Act
            var actual = _target.GetBooks(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Books.Count);
            Assert.AreEqual(0, actual.NavigationGroups.Count);
            Assert.AreEqual(0, actual.TotalCount);
            Assert.IsNull(actual.CompanyName);
        }

        /// <summary>
        /// Scenario: Test method verify publisher data exist in DB or not. 
        /// Expectation: Response  should be not contain any book item's.
        /// </summary>
        [TestMethod]
        public void PublisherDataExistenceTest()
        {
            //Arrange
            var request = new DigibiebPublisherBooksProviderRequest
            {
                CompanyAdminId = 1,
                PageNumber = 1
            };
            _mockPublisherRepository.Setup(x => x.GetPublisherByUserId(It.IsAny<int>())).Returns((PublisherDTO)null);

            //Act
            var actual = _target.GetBooks(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNull(actual.CompanyName);
        }

        /// <summary>
        /// Scenario: Test method verify publisher kluwer.
        /// Expectation: Publisher name should be kluwer.
        /// </summary>
        [TestMethod]
        public void KluwerPublisherExistenceTest()
        {
            //Arrange
            var request = new DigibiebPublisherBooksProviderRequest
            {
                CompanyAdminId = 1,
                PageNumber = 1
            };
            const string expected = "Kluwer";
            _mockPublisherRepository.Setup(x => x.GetPublisherByUserId(It.IsAny<int>())).Returns(PublisherCompanyInfo);

            //Act
            var actual = _target.GetBooks(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expected, actual.CompanyName);
        }

        /// <summary>
        /// Scenario: Test method verify navigation statistic data.
        /// Expectation: Response should contain navigation group objects.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void NavigationStatisticTest()
        {
            //Arrange
            var request = new DigibiebPublisherBooksProviderRequest
            {
                CompanyAdminId = 1,
                PageNumber = 1
            };
            const string expected = "Kluwer";
            _mockPublisherRepository.Setup(x => x.GetPublisherByUserId(It.IsAny<int>())).Returns(PublisherCompanyInfo);
            _mockBookPurchaseRepository.Setup(x => x.GetBookPurchasedStatistic(It.IsAny<string>(), It.IsAny<ICollection<int?>>())).Returns(NavigationStatistic);
            _mockAccessCodeRepository.Setup(x => x.GetDigibiebAccessCodes()).Returns(AccessCodes);
            MockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(DocumentsCount);

            //Act
            var actual = _target.GetBooks(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expected, actual.CompanyName);
            Assert.AreEqual(1, actual.NavigationGroups.Count);
            Assert.AreEqual("Customer", actual.NavigationGroups.ElementAt(0).DisplayText);
            Assert.AreEqual(3, actual.NavigationGroups.ElementAt(0).NavigationItems.Count);
            Assert.AreEqual("Company-X", actual.NavigationGroups.ElementAt(0).NavigationItems.ElementAt(0).DisplayText);
            Assert.AreEqual("Company-Y", actual.NavigationGroups.ElementAt(0).NavigationItems.ElementAt(1).DisplayText);
            Assert.AreEqual("Company-Z", actual.NavigationGroups.ElementAt(0).NavigationItems.ElementAt(2).DisplayText);
            Assert.AreEqual(20, actual.NavigationGroups.ElementAt(0).NavigationItems.ElementAt(0).Count);
            Assert.AreEqual(15, actual.NavigationGroups.ElementAt(0).NavigationItems.ElementAt(1).Count);
            Assert.AreEqual(20, actual.NavigationGroups.ElementAt(0).NavigationItems.ElementAt(2).Count);
        }

        /// <summary>
        /// Scenario: Test method verify books statistic purchased by various companies.
        /// Expectation: Navigation group objects count zero
        /// means specific publisher books were not purchased by any company. 
        /// </summary>
        [TestMethod]
        public void GetBooksTest()
        {
            //Arrange
            var request = new DigibiebPublisherBooksProviderRequest
            {
                CompanyAdminId = 1,
                PageNumber = 1
            };
            const string expected = "Kluwer";
            _mockPublisherRepository.Setup(x => x.GetPublisherByUserId(It.IsAny<int>())).Returns(PublisherCompanyInfo);
            _mockBookPurchaseRepository.Setup(x => x.GetBookPurchasedStatistic(It.IsAny<string>(), It.IsAny<ICollection<int?>>())).Returns(EmptyNavigationStatistic);

            //Act
            var actual = _target.GetBooks(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expected, actual.CompanyName);
            Assert.AreEqual(0, actual.NavigationGroups.Count);
        }

        /// <summary>
        /// Scenario: Get left navigation company wise  + books
        /// Expectation:
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void GetBooksWithNavigationFilterTest()
        {
            //Arrange
            var request = new DigibiebPublisherBooksProviderRequest
            {
                CompanyAdminId = 1,
                PageNumber = 1,
                CompanyId = 11,
                IsCompanySelected = true
            };
            request.NavigationFilters.AddRange(new List<DigibiebNavigationRequest>
            {
                new DigibiebNavigationRequest {Type = DigibiebShopFilterType.Company, Value = "Company-X"},
                new DigibiebNavigationRequest {Type = DigibiebShopFilterType.PurchasedBooks, Value = "Purchased via shop"}
            });
            const string expected = "Kluwer";
            _mockPublisherRepository.Setup(x => x.GetPublisherByUserId(It.IsAny<int>())).Returns(PublisherCompanyInfo);
            _mockBookPurchaseRepository.Setup(x => x.GetBookByCompany(It.IsAny<ICollection<int?>>(), It.IsAny<int?>(), It.IsAny<int?>(), It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<ICollection<int>>(), It.IsAny<bool>())).Returns(DigibiebBookResultSet);
            _mockLibraryBookTitleSearcher.Setup(x => x.GetLibraryBooks(It.IsAny<LibraryBookTitleSearchRequest>(), It.IsAny<string>(), It.IsAny<ICollection<ISolrQuery>>(), It.IsAny<ICollection<ISolrFacet>>(), It.IsAny<bool>())).Returns(SolrResult);
            _mockBookPurchaseRepository.Setup(x => x.GetBookIds(It.IsAny<int>(), It.IsAny<string>())).Returns(new List<int?>()
            {
                12345
            });

            //Act
            var actual = _target.GetBooks(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expected, actual.CompanyName);
            Assert.AreEqual(1, actual.Books.Count);
            Assert.AreEqual(1, actual.TotalCount);
            Assert.AreEqual(1, actual.TotalAllInBook);
            Assert.AreEqual(1, actual.TotalAnnualPackageBook);
            Assert.AreEqual(1, actual.TotalBuyableBook);
            Assert.AreEqual(1, actual.TotalCollectionAccessBook);
            Assert.AreEqual(1, actual.TotalNonBuyableBook);
        }

        /// <summary>
        /// Scenario: Test method for getting export data
        /// Expectation: Result should not be null and should return data for export
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void GetDigibiebBookDataToExportTest()
        {
            //Arrange
            var request = new DigibiebPublisherBooksProviderRequest
            {
                CompanyAdminId = 1,
                PageNumber = 1,
                IsExport = true,
                CompanyId = 11,
                IsSearchTriggered = true
            };
            request.NavigationFilters.AddRange(new List<DigibiebNavigationRequest>
            {
                new DigibiebNavigationRequest {Type = DigibiebShopFilterType.Search, Value = "Dividendbelasting"}
            });
            _mockMailManager.Setup(x => x.SetTemplate()).Verifiable();
            _mockMailManager.Setup(x => x.SendMail(It.IsAny<MailData>())).Verifiable();
            _mockAppUserRepository.Setup(x => x.GetEmailByUserId(It.IsAny<int>())).Returns("admin@li.comx");
            _mockBookPurchaseRepository.Setup(x => x.GetBookPurchasedStatistic(It.IsAny<string>(), It.IsAny<ICollection<int?>>())).Returns(NavigationStatistic);
            _mockBookPurchaseRepository.Setup(x => x.GetBookByCompany(It.IsAny<ICollection<int?>>(), It.IsAny<int?>(), It.IsAny<int?>(), It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<ICollection<int>>(), It.IsAny<bool>())).Returns(DigibiebBookResultSet);
            _mockPublisherRepository.Setup(x => x.GetPublisherByUserId(It.IsAny<int>())).Returns(PublisherCompanyInfo);
            _mockDigibiebExcelGenerator.Setup(x => x.Header).Returns(new Dictionary<string, string>());
            _mockDigibiebExcelGenerator.Setup(x => x.ExcelData).Returns(new List<DigibiebBook>());
            _mockBookPurchaseRepository.Setup(x => x.GetBookIds(It.IsAny<int>(), It.IsAny<string>())).Returns(new List<int?>()
            {
                12345
            });
            _mockLibraryBookTitleSearcher.Setup(x => x.GetLibraryBookTitles(It.IsAny<LibraryBookTitleSearchRequest>(), It.IsAny<string>())).Returns(new List<LibraryBook>()
            {
                new LibraryBook {SourceId = 12345, Source = "xyz"},
            });

            //Act
            var actual = _target.Export(request);

            //Assert
            Assert.IsNotNull(actual);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Exactly(1));
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Exactly(1));
        }

        /// <summary>
        /// Scenario: Test method for verify the export when no data available. 
        /// Expectation: Result should not be null and should return data for export
        /// </summary>
        [TestMethod]
        public void ExportNullableTest()
        {
            //Arrange
            var request = new DigibiebPublisherBooksProviderRequest
            {
                CompanyAdminId = 1,
                PageNumber = 1,
                IsExport = true
            };
            request.NavigationFilters.AddRange(new List<DigibiebNavigationRequest>
            {
                new DigibiebNavigationRequest {Type = DigibiebShopFilterType.Company, Value = "Company-X"},
                new DigibiebNavigationRequest {Type = DigibiebShopFilterType.Search, Value = "Dividendbelasting"}
            });
            _mockMailManager.Setup(x => x.SetTemplate()).Verifiable();
            _mockMailManager.Setup(x => x.SendMail(It.IsAny<MailData>())).Verifiable();
            _mockCompanyAccessRepository.Setup(x => x.GetAssignedDigibiebAccessCodesByCompany(It.IsAny<int>())).Returns(new List<Data.Entity.AccessCode>());


            //Act
            var actual = _target.Export(request);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test method is verifying book transaction history.
        /// Expectation: expected result should be transaction history items
        /// </summary>
        [TestMethod]
        public void GetBookTransactionHistoryTest()
        {
            //Arrange
            _mockBookPurchaseRepository.Setup(x => x.GetBookTransactionHistoryForPublisher(It.IsAny<string>(), It.IsAny<int?>(), It.IsAny<string>(), It.IsAny<int>(), It.IsAny<int>())).Returns(BookTransactionsHistory);
            BookTransactionHistoryRequest request = new BookTransactionHistoryRequest()
            {
                Source = "Aanvullen van subjectieve rechten - druk: 1 - 2019",
                PageNumber = 0
            };
            request.NavigationFilters.AddRange(new List<string> { "PUBLISHER:Kluwer@@SOURCE:Aanvullen van subjectieve rechten - druk: 1 - 2019" });
            _mockLibraryBookTitleSearcher.Setup(x => x.GetLibraryBookTitleIds(It.IsAny<LibraryBookTitleSearchRequest>())).Returns(new List<int?>() { 12345 });

            //Act
            var actual = _target.GetBookTransactionHistoryForPublisher(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(2, actual.TotalCount);
        }

        /// <summary>
        /// Scenario: Test method is verifying book transaction history.
        /// Expectation: expected result should be transaction history items
        /// </summary>
        [TestMethod]
        public void GetBookTransactionHistoryNullTest()
        {
            //Act
            var actual = _target.GetBookTransactionHistoryForPublisher(null);

            //Assert
            Assert.AreEqual(0, actual.TotalCount);
        }

        /// <summary>
        /// Scenario: Test method to get books with library converter navigation filter.
        /// Expectation: Result should be same as expected.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void GetBooksWithLibraryConverterNavigationFilterTest()
        {
            //Arrange
            var request = new DigibiebPublisherBooksProviderRequest
            {
                CompanyAdminId = 1,
                PageNumber = 1,
                CompanyId = 11,
                IsCompanySelected = true
            };
            request.NavigationFilters.AddRange(new List<DigibiebNavigationRequest>
            {
                new DigibiebNavigationRequest {Type = DigibiebShopFilterType.Company, Value = "Company-X"},
                new DigibiebNavigationRequest {Type = DigibiebShopFilterType.NonBuyableBooks, Value = "Library converter"}
            });
            const string expected = "Kluwer";
            _mockPublisherRepository.Setup(x => x.GetPublisherByUserId(It.IsAny<int>())).Returns(PublisherCompanyInfo);
            _mockBookPurchaseRepository.Setup(x => x.GetBookByCompany(It.IsAny<ICollection<int?>>(), It.IsAny<int?>(), It.IsAny<int?>(), It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<ICollection<int>>(), It.IsAny<bool>())).Returns(DigibiebBookResultSet);
            _mockLibraryBookTitleSearcher.Setup(x => x.GetLibraryBooks(It.IsAny<LibraryBookTitleSearchRequest>(), It.IsAny<string>(), It.IsAny<ICollection<ISolrQuery>>(), It.IsAny<ICollection<ISolrFacet>>(), It.IsAny<bool>())).Returns(SolrResult);
            _mockBookPurchaseRepository.Setup(x => x.GetBookIds(It.IsAny<int>(), It.IsAny<string>())).Returns(new List<int?>()
            {
                12345
            });

            //Act
            var actual = _target.GetBooks(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expected, actual.CompanyName);
            Assert.AreEqual(1, actual.Books.Count);
            Assert.AreEqual(1, actual.TotalCount);
            Assert.AreEqual(1, actual.TotalAllInBook);
            Assert.AreEqual(1, actual.TotalAnnualPackageBook);
            Assert.AreEqual(1, actual.TotalBuyableBook);
            Assert.AreEqual(1, actual.TotalCollectionAccessBook);
            Assert.AreEqual(1, actual.TotalNonBuyableBook);
        }

        /// <summary>
        /// Scenario: Test method to get books with Collection access navigation filter.
        /// Expectation: Result should be same as expected.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void GetBooksWithCollectionAccessNavigationFilterTest()
        {
            //Arrange
            var request = new DigibiebPublisherBooksProviderRequest
            {
                CompanyAdminId = 1,
                PageNumber = 1,
                CompanyId = 11,
                IsCompanySelected = true
            };
            request.NavigationFilters.AddRange(new List<DigibiebNavigationRequest>
            {
                new DigibiebNavigationRequest {Type = DigibiebShopFilterType.Company, Value = "Company-X"},
                new DigibiebNavigationRequest {Type = DigibiebShopFilterType.CollectionAccess, Value = "Collection access"}
            });
            const string expected = "Kluwer";
            _mockPublisherRepository.Setup(x => x.GetPublisherByUserId(It.IsAny<int>())).Returns(PublisherCompanyInfo);
            _mockBookPurchaseRepository.Setup(x => x.GetBookByCompany(It.IsAny<ICollection<int?>>(), It.IsAny<int?>(), It.IsAny<int?>(), It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<ICollection<int>>(), It.IsAny<bool>())).Returns(DigibiebBookResultSet);
            _mockLibraryBookTitleSearcher.Setup(x => x.GetLibraryBooks(It.IsAny<LibraryBookTitleSearchRequest>(), It.IsAny<string>(), It.IsAny<ICollection<ISolrQuery>>(), It.IsAny<ICollection<ISolrFacet>>(), It.IsAny<bool>())).Returns(SolrResult);
            _mockBookPurchaseRepository.Setup(x => x.GetBookIds(It.IsAny<int>(), It.IsAny<string>())).Returns(new List<int?>()
            {
                12345
            });

            //Act
            var actual = _target.GetBooks(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expected, actual.CompanyName);
            Assert.AreEqual(1, actual.Books.Count);
            Assert.AreEqual(1, actual.TotalCount);
            Assert.AreEqual(1, actual.TotalAllInBook);
            Assert.AreEqual(1, actual.TotalAnnualPackageBook);
            Assert.AreEqual(1, actual.TotalBuyableBook);
            Assert.AreEqual(1, actual.TotalCollectionAccessBook);
            Assert.AreEqual(1, actual.TotalNonBuyableBook);
        }

        /// <summary>
        /// Scenario: Test method to get books with Annual package navigation filter.
        /// Expectation: Result should be same as expected.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void GetBooksWithAnnualPackageNavigationFilterTest()
        {
            //Arrange
            var request = new DigibiebPublisherBooksProviderRequest
            {
                CompanyAdminId = 1,
                PageNumber = 1,
                CompanyId = 11,
                IsCompanySelected = true
            };
            request.NavigationFilters.AddRange(new List<DigibiebNavigationRequest>
            {
                new DigibiebNavigationRequest {Type = DigibiebShopFilterType.Company, Value = "Company-X"},
                new DigibiebNavigationRequest {Type = DigibiebShopFilterType.AnnualPackageBooks, Value = "Annual package"}
            });
            const string expected = "Kluwer";
            _mockPublisherRepository.Setup(x => x.GetPublisherByUserId(It.IsAny<int>())).Returns(PublisherCompanyInfo);
            _mockBookPurchaseRepository.Setup(x => x.GetBookByCompany(It.IsAny<ICollection<int?>>(), It.IsAny<int?>(), It.IsAny<int?>(), It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<ICollection<int>>(), It.IsAny<bool>())).Returns(DigibiebBookResultSet);
            _mockLibraryBookTitleSearcher.Setup(x => x.GetLibraryBooks(It.IsAny<LibraryBookTitleSearchRequest>(), It.IsAny<string>(), It.IsAny<ICollection<ISolrQuery>>(), It.IsAny<ICollection<ISolrFacet>>(), It.IsAny<bool>())).Returns(SolrResult);
            _mockBookPurchaseRepository.Setup(x => x.GetBookIds(It.IsAny<int>(), It.IsAny<string>())).Returns(new List<int?>()
            {
                12345
            });

            //Act
            var actual = _target.GetBooks(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expected, actual.CompanyName);
            Assert.AreEqual(1, actual.Books.Count);
            Assert.AreEqual(1, actual.TotalCount);
            Assert.AreEqual(1, actual.TotalAllInBook);
            Assert.AreEqual(1, actual.TotalAnnualPackageBook);
            Assert.AreEqual(1, actual.TotalBuyableBook);
            Assert.AreEqual(1, actual.TotalCollectionAccessBook);
            Assert.AreEqual(1, actual.TotalNonBuyableBook);
        }

        /// <summary>
        /// Scenario: Test method to get books with All-in navigation filter.
        /// Expectation: Result should be same as expected.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void GetBooksWithAllInNavigationFilterTest()
        {
            //Arrange
            var request = new DigibiebPublisherBooksProviderRequest
            {
                CompanyAdminId = 1,
                PageNumber = 1,
                CompanyId = 11,
                IsCompanySelected = true
            };
            request.NavigationFilters.AddRange(new List<DigibiebNavigationRequest>
            {
                new DigibiebNavigationRequest {Type = DigibiebShopFilterType.Company, Value = "Company-X"},
                new DigibiebNavigationRequest {Type = DigibiebShopFilterType.AllInBooks, Value = "All-in"},
                new DigibiebNavigationRequest {Type = DigibiebShopFilterType.Search, Value = "Dividendbelasting"}
            });
            const string expected = "Kluwer";
            _mockPublisherRepository.Setup(x => x.GetPublisherByUserId(It.IsAny<int>())).Returns(PublisherCompanyInfo);
            _mockBookPurchaseRepository.Setup(x => x.GetBookByCompany(It.IsAny<ICollection<int?>>(), It.IsAny<int?>(), It.IsAny<int?>(), It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<ICollection<int>>(), It.IsAny<bool>())).Returns(DigibiebBookResultSet);
            _mockLibraryBookTitleSearcher.Setup(x => x.GetLibraryBooks(It.IsAny<LibraryBookTitleSearchRequest>(), It.IsAny<string>(), It.IsAny<ICollection<ISolrQuery>>(), It.IsAny<ICollection<ISolrFacet>>(), It.IsAny<bool>())).Returns(SolrResult);
            _mockBookPurchaseRepository.Setup(x => x.GetBookIds(It.IsAny<int>(), It.IsAny<string>())).Returns(new List<int?>()
            {
                12345
            });

            //Act
            var actual = _target.GetBooks(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expected, actual.CompanyName);
            Assert.AreEqual(1, actual.Books.Count);
            Assert.AreEqual(1, actual.TotalCount);
            Assert.AreEqual(1, actual.TotalAllInBook);
            Assert.AreEqual(1, actual.TotalAnnualPackageBook);
            Assert.AreEqual(1, actual.TotalBuyableBook);
            Assert.AreEqual(1, actual.TotalCollectionAccessBook);
            Assert.AreEqual(1, actual.TotalNonBuyableBook);
        }

        /// <summary>
        /// Scenario: Test method for getting books data
        /// Expectation: Result should be same as expected
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void GetDigibiebBookDataWhenSearchTriggeredTest()
        {
            //Arrange
            var request = new DigibiebPublisherBooksProviderRequest
            {
                CompanyAdminId = 1,
                PageNumber = 1,
                IsExport = false,
                CompanyId = 11,
                IsSearchTriggered = true
            };
            request.NavigationFilters.AddRange(new List<DigibiebNavigationRequest>
            {
                new DigibiebNavigationRequest {Type = DigibiebShopFilterType.Search, Value = "Dividendbelasting"}
            });
            _mockBookPurchaseRepository.Setup(x => x.GetBookPurchasedStatistic(It.IsAny<string>(), It.IsAny<ICollection<int?>>())).Returns(NavigationStatistic);
            _mockBookPurchaseRepository.Setup(x => x.GetBookByCompany(It.IsAny<ICollection<int?>>(), It.IsAny<int?>(), It.IsAny<int?>(), It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<ICollection<int>>(), It.IsAny<bool>())).Returns(DigibiebBookResultSet);
            _mockPublisherRepository.Setup(x => x.GetPublisherByUserId(It.IsAny<int>())).Returns(PublisherCompanyInfo);
            _mockBookPurchaseRepository.Setup(x => x.GetBookIds(It.IsAny<int>(), It.IsAny<string>())).Returns(new List<int?>()
            {
                12345
            });
            _mockLibraryBookTitleSearcher.Setup(x => x.GetLibraryBookTitles(It.IsAny<LibraryBookTitleSearchRequest>(), It.IsAny<string>())).Returns(new List<LibraryBook>()
            {
                new LibraryBook {SourceId = 12345, Source = "xyz"},
            });

            //Act
            var actual = _target.GetBooks(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.NavigationGroups.Count);
            Assert.AreEqual("Customer", actual.NavigationGroups.ElementAt(0).DisplayText);
            Assert.AreEqual(3, actual.NavigationGroups.ElementAt(0).NavigationItems.Count);
            Assert.AreEqual("Company-X", actual.NavigationGroups.ElementAt(0).NavigationItems.ElementAt(0).DisplayText);
            Assert.AreEqual(20, actual.NavigationGroups.ElementAt(0).NavigationItems.ElementAt(0).Count);
        }

        #endregion

        #region TestData

        /// <summary>
        /// Gets the publisher company information.
        /// </summary>
        /// <value>
        /// The publisher company information.
        /// </value>
        private static PublisherDTO PublisherCompanyInfo
        {
            get
            {
                return new PublisherDTO
                {
                    ID = 1,
                    Name = "Kluwer"
                };
            }
        }

        /// <summary>
        /// Gets the navigation statistic.
        /// </summary>
        /// <value>
        /// Total count of book purchased by different companies.
        /// </value>
        private static DataSet NavigationStatistic
        {
            get
            {
                var nonExclude = new DataSet("NavigationStatistic")
                {
                    Locale = CultureInfo.InvariantCulture
                };
                var bookTable = new DataTable("NavigationStatisticTable")
                {
                    Locale = CultureInfo.InvariantCulture
                };
                bookTable.Clear();
                bookTable.Columns.Add("Name", typeof(string));
                bookTable.Columns.Add("CompID", typeof(int));
                bookTable.Columns.Add("BookCount", typeof(int));
                var dataRow = bookTable.NewRow();
                dataRow["Name"] = "Company-X";
                dataRow["CompID"] = 1;
                dataRow["BookCount"] = 20;
                bookTable.Rows.Add(dataRow);
                dataRow = bookTable.NewRow();
                dataRow["Name"] = "Company-Y";
                dataRow["CompID"] = 2;
                dataRow["BookCount"] = 15;
                bookTable.Rows.Add(dataRow);
                dataRow = bookTable.NewRow();
                dataRow["Name"] = "Company-Z";
                dataRow["CompID"] = 3;
                dataRow["BookCount"] = 20;
                bookTable.Rows.Add(dataRow);
                nonExclude.Tables.Add(bookTable);
                return nonExclude;
            }
        }

        /// <summary>
        /// Gets the digibieb book result set.
        /// </summary>
        /// <value>
        /// The digibieb book result set.
        /// </value>
        private static DataSet DigibiebBookResultSet
        {
            get
            {
                var nonExclude = new DataSet("DigibieBook")
                {
                    Locale = CultureInfo.InvariantCulture
                };
                var bookTable = new DataTable("DigibieBookTable")
                {
                    Locale = CultureInfo.InvariantCulture
                };
                bookTable.Clear();
                bookTable.Columns.Add("SourceId", typeof(int));
                bookTable.Columns.Add("License", typeof(int));
                bookTable.Columns.Add("Price", typeof(decimal));
                bookTable.Columns.Add("Name", typeof(string));
                bookTable.Columns.Add("TotalRows", typeof(int));
                bookTable.Columns.Add("AddedFrom", typeof(string));
                var dataRow = bookTable.NewRow();
                dataRow["SourceId"] = 12345;
                dataRow["License"] = 20;
                dataRow["Price"] = 75.00;
                dataRow["Name"] = "Company-X";
                dataRow["TotalRows"] = 5;
                dataRow["AddedFrom"] = DigibiebAddedFromType.Shopping;
                bookTable.Rows.Add(dataRow);

                dataRow = bookTable.NewRow();
                dataRow["SourceId"] = 12345;
                dataRow["License"] = 10;
                dataRow["Price"] = 75.00;
                dataRow["Name"] = "Company-X";
                dataRow["TotalRows"] = 5;
                dataRow["AddedFrom"] = DigibiebAddedFromType.AccessAllIn;
                bookTable.Rows.Add(dataRow);

                dataRow = bookTable.NewRow();
                dataRow["SourceId"] = 12345;
                dataRow["License"] = 5;
                dataRow["Price"] = 0.00;
                dataRow["Name"] = "Company-X";
                dataRow["TotalRows"] = 5;
                dataRow["AddedFrom"] = DigibiebAddedFromType.Access;
                bookTable.Rows.Add(dataRow);

                dataRow = bookTable.NewRow();
                dataRow["SourceId"] = 12345;
                dataRow["License"] = 20;
                dataRow["Price"] = 75.00;
                dataRow["Name"] = "Company-X";
                dataRow["TotalRows"] = 5;
                dataRow["AddedFrom"] = DigibiebAddedFromType.AnnualPackage;
                bookTable.Rows.Add(dataRow);

                dataRow = bookTable.NewRow();
                dataRow["SourceId"] = 12345;
                dataRow["License"] = 20;
                dataRow["Price"] = 75.00;
                dataRow["Name"] = "Company-X";
                dataRow["TotalRows"] = 5;
                dataRow["AddedFrom"] = DigibiebAddedFromType.CollectionAccess;
                bookTable.Rows.Add(dataRow);
                nonExclude.Tables.Add(bookTable);
                return nonExclude;
            }
        }

        /// <summary>
        /// Gets the empty navigation statistic.
        /// </summary>
        /// <value>
        /// The empty navigation statistic.
        /// </value>
        private static DataSet EmptyNavigationStatistic
        {
            get
            {
                var nonExclude = new DataSet("NavigationStatistic")
                {
                    Locale = CultureInfo.InvariantCulture
                };
                var bookTable = new DataTable("NavigationStatisticTable")
                {
                    Locale = CultureInfo.InvariantCulture
                };
                bookTable.Clear();
                bookTable.Columns.Add("Name", typeof(string));
                bookTable.Columns.Add("BookCount", typeof(int));
                nonExclude.Tables.Add(bookTable);
                return nonExclude;
            }
        }

        /// <summary>
        /// Gets the documents count.
        /// </summary>
        /// <value>
        /// The documents count.
        /// </value>
        private static SolrResult DocumentsCount
        {
            get
            {
                return new SolrResult
                {
                    NumberFound = 100
                };
            }
        }

        /// <summary>
        /// Gets the book transactions history.
        /// </summary>
        /// <value>
        /// The book transactions history.
        /// </value>
        private static DataSet BookTransactionsHistory
        {
            get
            {
                var transactionHistory = new DataSet("TransactionHistory");
                transactionHistory.Locale = CultureInfo.InvariantCulture;
                transactionHistory.Tables.Add(TransactionHistoryTable1);
                return transactionHistory;
            }
        }

        /// <summary>
        /// Gets the get transaction history table1.
        /// </summary>
        /// <value>
        /// The get transaction history table1.
        /// </value>
        private static DataTable TransactionHistoryTable1
        {
            get
            {
                var transactionHistoryTable = new DataTable("TransactionHistoryTable1")
                {
                    Locale = CultureInfo.InvariantCulture
                };
                transactionHistoryTable.Clear();
                transactionHistoryTable.Columns.Add("PurchasedDate", typeof(DateTime));
                transactionHistoryTable.Columns.Add("License", typeof(int));
                transactionHistoryTable.Columns.Add("AddedFrom", typeof(string));
                transactionHistoryTable.Columns.Add("FullName", typeof(string));
                transactionHistoryTable.Columns.Add("Email", typeof(string));
                transactionHistoryTable.Columns.Add("Reference", typeof(string));
                transactionHistoryTable.Columns.Add("Price", typeof(decimal));
                transactionHistoryTable.Columns.Add("Name", typeof(string));
                transactionHistoryTable.Columns.Add("TotalRows", typeof(int));
                transactionHistoryTable.Columns.Add("CreditUsed", typeof(decimal));
                var dataRow = transactionHistoryTable.NewRow();
                dataRow["PurchasedDate"] = new DateTime(2019, 06, 17);
                dataRow["License"] = 2;
                dataRow["AddedFrom"] = DigibiebAddedFromType.Access;
                dataRow["FullName"] = "LI Admin";
                dataRow["Email"] = "liadmin@li.comx";
                dataRow["Reference"] = "liadmin";
                dataRow["Price"] = new decimal(50.75);
                dataRow["Name"] = "Company-x";
                dataRow["CreditUsed"] = new decimal(10.10);
                dataRow["TotalRows"] = 2;
                transactionHistoryTable.Rows.Add(dataRow);
                dataRow = transactionHistoryTable.NewRow();
                dataRow["PurchasedDate"] = new DateTime(2019, 06, 18);
                dataRow["License"] = 1;
                dataRow["AddedFrom"] = DigibiebAddedFromType.Shopping;
                dataRow["FullName"] = "LI Admin";
                dataRow["Email"] = "liadmin@li.comx";
                dataRow["Reference"] = "liadmin";
                dataRow["Price"] = new decimal(50.75);
                dataRow["Name"] = "Company-x";
                dataRow["CreditUsed"] = new decimal(10.10);
                dataRow["TotalRows"] = 3;
                transactionHistoryTable.Rows.Add(dataRow);
                return transactionHistoryTable;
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
        /// Gets the solr result.
        /// </summary>
        /// <value>
        /// The solr result.
        /// </value>
        private static SolrResult SolrResult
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
                                new DocumentField(SearchIndex.Source, new[] {"Verbintenissenrecht algemeen - druk: onbekend"}),
                                new DocumentField(SearchIndex.IsbnIssn, "9789013150991"),
                                new DocumentField(SearchIndex.TitleText, "Verbintenissenrecht algemeen - druk: onbekend"),
                                new DocumentField(SearchIndex.Authors, new[] {"Pieterse, L.J.A."}),
                                new DocumentField(SearchIndex.SourceId, 12345)
                            }
                        }
                    },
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

        #endregion
    }
}