using LI.BusinessLayer.AcademicBookshop;
using LI.BusinessLayer.AcademicBookshop.Data;
using LI.BusinessLayer.Logging;
using LI.BusinessLayer.SubSite;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.AcademicBookshop;
using LI.Core.Solr.Field;
using LI.Data.Entity.DTO;
using LI.Data.Repository.AcademicBookshop;
using LI.Data.Repository.AccessCode;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.AcademicBookshop;
using LI.SolrClient.Configuration;
using LI.SolrClient.Results;
using LI.SolrClient.Search;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using BookshopOrderItem = LI.Data.Entity.BookshopOrderItem;

namespace LI.BusinessLayer.Test.AcademicBookshop
{
    /// <summary>
    /// Open Access Book Manager Test Class
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class OpenAccessBookManagerTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IOpenAccessBookManager _target;

        /// <summary>
        /// The mock book metadata provider
        /// </summary>
        private Mock<IBookMetadataProvider> _mockBookMetadataProvider;

        /// <summary>
        /// The mock bookshop basket repository
        /// </summary>
        private Mock<IBookshopBasketRepository> _mockBookshopBasketRepository;

        /// <summary>
        /// The mock bookshop basket item repository
        /// </summary>
        private Mock<IBookshopBasketItemRepository> _mockBookshopBasketItemRepository;

        /// <summary>
        /// The mock bookshop order repository
        /// </summary>
        private Mock<IBookshopOrderRepository> _mockBookshopOrderRepository;

        /// <summary>
        /// The mock bookshop order item repository
        /// </summary>
        private Mock<IBookshopOrderItemRepository> _mockBookshopOrderItemRepository;

        /// <summary>
        /// The mock user level access right helper
        /// </summary>
        private Mock<IUserLevelAccessRightsHelper> _mockUserLevelAccessRightHelper;

        /// <summary>
        /// The mock application user repository
        /// </summary>
        private Mock<IAppUserRepository> _mockAppUserRepository;

        /// <summary>
        /// The mock bookshop payment callback tracker repository
        /// </summary>
        private Mock<IBookshopPaymentCallbackTrackerRepository> _mockBookshopPaymentCallbackTrackerRepository;

        /// <summary>
        /// The mock open access book repository
        /// </summary>
        private Mock<IOpenAccessBookRepository> _mockOpenAccessBookRepository;

        /// <summary>
        /// The mock access code repository
        /// </summary>
        private Mock<IAccessCodeRepository> _mockAccessCodeRepository;

        /// <summary>
        /// The mock sub site information
        /// </summary>
        private Mock<ISubSiteInformation> _mockSubSiteInformation;

        /// <summary>
        /// The mock logger
        /// </summary>
        private Mock<ILogger> _mockLogger;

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
            _mockBookMetadataProvider = new Mock<IBookMetadataProvider>();
            _mockBookshopOrderRepository = new Mock<IBookshopOrderRepository>();
            _mockBookshopOrderItemRepository = new Mock<IBookshopOrderItemRepository>();
            _mockBookshopBasketRepository = new Mock<IBookshopBasketRepository>();
            _mockBookshopBasketItemRepository = new Mock<IBookshopBasketItemRepository>();
            _mockAppUserRepository = new Mock<IAppUserRepository>();
            _mockUserLevelAccessRightHelper = new Mock<IUserLevelAccessRightsHelper>();
            _mockBookshopPaymentCallbackTrackerRepository = new Mock<IBookshopPaymentCallbackTrackerRepository>();
            _mockOpenAccessBookRepository = new Mock<IOpenAccessBookRepository>();
            _mockAccessCodeRepository = new Mock<IAccessCodeRepository>();
            _mockSubSiteInformation = new Mock<ISubSiteInformation>();
            _mockLogger = new Mock<ILogger>();
            var bookshopUnitOfWork = new BookshopUnitOfWork(_mockBookshopBasketRepository.Object, _mockBookshopBasketItemRepository.Object, _mockBookshopOrderRepository.Object, _mockBookshopOrderItemRepository.Object, _mockAppUserRepository.Object, _mockBookshopPaymentCallbackTrackerRepository.Object, _mockOpenAccessBookRepository.Object);
            _target = new OpenAccessBookManager(SubSiteCode.LegalIntelligence, _mockBookMetadataProvider.Object, bookshopUnitOfWork, _mockUserLevelAccessRightHelper.Object, MockSolrSearcher.Object, _mockAccessCodeRepository.Object, _mockSubSiteInformation.Object, _mockLogger.Object)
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
        /// Scenario: This test method is verifying of adding free access book. 
        /// Expectation: Result should be match with expected result.
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void AddFreeProductTest()
        {
            //Arrange
            var request = new ProductRequest()
            {
                UserId = 1,
                ProductId = "9789027131423"
            };
            _mockBookshopOrderItemRepository.Setup(x => x.GetFreeProductId(It.IsAny<int>(), It.IsAny<string>())).Returns(string.Empty);
            _mockOpenAccessBookRepository.Setup(x => x.GetOpenAccessBooks(It.IsAny<string>())).Returns(new List<OpenAccessBookDTO>
            {
                new OpenAccessBookDTO() {AccessType = OpenAccessType.Student, Isbn = "9789027131423"}
            });
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(UserData);
            _mockBookMetadataProvider.Setup(x => x.GetBooksInformation(It.IsAny<List<string>>())).Returns(BookMetaData);
            _mockBookshopOrderRepository.Setup(x => x.Add(It.IsAny<Data.Entity.BookshopOrder>())).Returns(12365);
            _mockBookshopOrderItemRepository.Setup(x => x.Add(It.IsAny<List<BookshopOrderItem>>())).Verifiable();
            _mockUserLevelAccessRightHelper.Setup(x => x.AddAccessOfBooks(It.IsAny<int>(), It.IsAny<List<string>>(), It.IsAny<string>())).Verifiable();
            MockSolrSearcher.SetupSequence(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(BookDocument);
            _mockAccessCodeRepository.Setup(x => x.GetAccessCode(It.IsAny<string>())).Returns("DIGIBIEB_9789013150991");
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });
            _mockAppUserRepository.Setup(x => x.GetAffiliationTypeOfUser(It.IsAny<int>())).Returns(UserAffiliationData);

            //Act
            var actual = _target.AddOpenAccess(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(BookshopResponseStatus.OpenAccessGranted, actual, "Response status should be same");
            _mockUserLevelAccessRightHelper.Verify(x => x.AddAccessOfBooks(It.IsAny<int>(), It.IsAny<List<string>>(), It.IsAny<string>()), Times.Once, "Expected method count should be same");
            _mockBookshopOrderItemRepository.Verify(x => x.Add(It.IsAny<List<BookshopOrderItem>>()), Times.Once, "Expected method count should be same");
        }

        /// <summary>
        /// Scenario: This test method is verifying of adding free access
        /// book when access code in not exist in DB. 
        /// Expectation: Result should be match with expected result.
        ///</summary>
        [TestMethod]
        public void AddFreeProductAccessCodeNotFoundTest()
        {
            //Arrange
            var request = new ProductRequest
            {
                UserId = 1,
                ProductId = "9789027131423",
            };
            _mockBookshopOrderItemRepository.Setup(x => x.GetFreeProductId(It.IsAny<int>(), It.IsAny<string>())).Returns(string.Empty);
            _mockBookMetadataProvider.Setup(x => x.GetBooksInformation(It.IsAny<List<string>>())).Returns(BookMetaData);
            MockSolrSearcher.SetupSequence(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(BookDocument);
            _mockAccessCodeRepository.Setup(x => x.GetAccessCode(It.IsAny<string>())).Returns(string.Empty);


            //Act
            var actual = _target.AddOpenAccess(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.NoAccessCodeFoundInDatabase, actual, "Response status should be same");

        }

        /// <summary>
        /// Scenario: This test method is verifying of adding free access book functionality when their is no access. 
        /// Expectation: Result should be match with expected result.
        ///</summary>
        [TestMethod]
        public void AddFreeProductNoAccessTest()
        {
            //Arrange
            var request = new ProductRequest()
            {
                UserId = 1,
                ProductId = "9789027131423",
            };
            _mockBookshopOrderItemRepository.Setup(x => x.GetFreeProductId(It.IsAny<int>(), It.IsAny<string>())).Returns(string.Empty);
            _mockOpenAccessBookRepository.Setup(x => x.GetOpenAccessBooks(It.IsAny<string>())).Returns(new List<OpenAccessBookDTO>());
            _mockBookMetadataProvider.Setup(x => x.GetBooksInformation(It.IsAny<List<string>>())).Returns(BookMetaData);

            //Act
            var actual = _target.AddOpenAccess(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(BookshopResponseStatus.OpenAccessNotAllowed, actual, "Response status should be same");
        }

        /// <summary>
        /// Scenario: This test method is verifying of adding free access book functionality when user try to add book which he had already bought. 
        /// Expectation: Result should be match with expected result.
        ///</summary>
        [TestMethod]
        public void AddFreeProductDuplicateBookTest()
        {
            //Arrange
            var request = new ProductRequest()
            {
                UserId = 1,
                ProductId = "9789027131423",
            };
            _mockBookshopOrderItemRepository.Setup(x => x.GetFreeProductId(It.IsAny<int>(), It.IsAny<string>())).Returns("9789027131423");
            _mockOpenAccessBookRepository.Setup(x => x.GetOpenAccessBooks(It.IsAny<string>())).Returns(new List<OpenAccessBookDTO>());

            //Act
            var actual = _target.AddOpenAccess(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(BookshopResponseStatus.OpenAccessAlreadyGranted, actual, "Response status should be same");
        }

        /// <summary>
        /// Scenario: This test method is verifying of adding free access book functionality when user try to add book which he had already bought. 
        /// Expectation: Result should be match with expected result.
        ///</summary>
        [TestMethod]
        public void GetOpenAccessStatusTest()
        {
            //Arrange
            var userId = 1;
            var productId = "9789027131423";
            _mockBookshopOrderItemRepository.Setup(x => x.GetFreeProductId(It.IsAny<int>(), It.IsAny<string>())).Returns("9789027131423");

            //Act
            var actual = _target.GetOpenAccessStatus(userId, productId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(BookshopResponseStatus.OpenAccessAlreadyGranted, actual, "Response status should be same");
        }

        /// <summary>
        /// Scenario: This test method is verifying of adding free access book which is not available in SOLR. 
        /// Expectation: Result should be match with expected result.
        ///</summary>
        [TestMethod]
        public void GetOpenAccessStatusBookNotFoundStatusTest()
        {
            //Arrange
            var userId = 1;
            var productId = "9789027131423";
            _mockBookshopOrderItemRepository.Setup(x => x.GetFreeProductId(It.IsAny<int>(), It.IsAny<string>())).Returns(string.Empty);
            _mockBookMetadataProvider.Setup(x => x.GetBooksInformation(It.IsAny<List<string>>())).Returns(new List<BasketProductMetadata>());

            //Act
            var actual = _target.GetOpenAccessStatus(userId, productId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(OperationStatus.BookNotFound, actual, "Response status should be same");
        }

        /// <summary>
        /// Scenario: This test method is verifying of open access book price which is same as 0.01. 
        /// Expectation: Result should be match with expected result.
        ///</summary>
        [TestMethod]
        public void GetOpenAccessStatusWithOkStatusTest()
        {
            //Arrange
            var userId = 1;
            var productId = "9789027131423";
            _mockBookshopOrderItemRepository.Setup(x => x.GetFreeProductId(It.IsAny<int>(), It.IsAny<string>())).Returns(string.Empty);
            _mockBookMetadataProvider.Setup(x => x.GetBooksInformation(It.IsAny<List<string>>())).Returns(new List<BasketProductMetadata>() { new BasketProductMetadata() { Isbn = "9789027131423", Price = (decimal)BookPrice.MinimumAcademicBookshopPrice } });

            //Act
            var actual = _target.GetOpenAccessStatus(userId, productId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(string.Empty, actual, "Response status should be same");
        }

        /// <summary>
        /// Scenario: This test method is verifying of adding free access book functionality when user try to add book which he had already bought. 
        /// Expectation: Result should be match with expected result.
        ///</summary>
        [TestMethod]
        public void GetOpenAccessStatusEmptyStatusTest()
        {
            //Arrange
            var userId = 1;
            var productId = "9789027131423";
            _mockBookshopOrderItemRepository.Setup(x => x.GetFreeProductId(It.IsAny<int>(), It.IsAny<string>())).Returns(string.Empty);
            _mockBookMetadataProvider.Setup(x => x.GetBooksInformation(It.IsAny<List<string>>())).Returns(new List<BasketProductMetadata>() { new BasketProductMetadata() { Isbn = "9789027131423" } });

            //Act
            var actual = _target.GetOpenAccessStatus(userId, productId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(string.Empty, actual, "Response status should be same");
        }

        /// <summary>
        /// Scenario: This test method is verifying of adding free access book functionality when their is no access. 
        /// Expectation: Result should be match with expected result.
        ///</summary>
        [TestMethod]
        public void AddFreeProductRequestParameterTest()
        {
            //Arrange
            var request = new ProductRequest()
            {
                UserId = 0,
                ProductId = "9789027131423",
            };

            //Act
            var actual = _target.AddOpenAccess(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(BookshopResponseStatus.OpenAccessNotAllowed, actual, "Response status should be same");
        }

        /// <summary>
        /// Scenario: This test method to add free access book when book information is not found. 
        /// Expectation: Result should be same as expected.
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void AddOpenAccessWhenNoBookInfoFoundTest()
        {
            //Arrange
            var request = new ProductRequest()
            {
                UserId = 1,
                ProductId = "9789027131423"
            };
            _mockBookshopOrderItemRepository.Setup(x => x.GetFreeProductId(It.IsAny<int>(), It.IsAny<string>())).Returns(string.Empty);
            _mockOpenAccessBookRepository.Setup(x => x.GetOpenAccessBooks(It.IsAny<string>())).Returns(new List<OpenAccessBookDTO>
            {
                new OpenAccessBookDTO() {AccessType = OpenAccessType.Student, Isbn = "9789027131423"}
            });
            _mockBookMetadataProvider.Setup(x => x.GetBooksInformation(It.IsAny<List<string>>())).Returns((ICollection<BasketProductMetadata>)null);
            MockSolrSearcher.SetupSequence(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(BookDocument);
            _mockAccessCodeRepository.Setup(x => x.GetAccessCode(It.IsAny<string>())).Returns("DIGIBIEB_9789013150991");
            _mockAppUserRepository.Setup(x => x.GetAffiliationTypeOfUser(It.IsAny<int>())).Returns(UserAffiliationData);

            //Act
            var actual = _target.AddOpenAccess(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(BookshopResponseStatus.OpenAccessNotAllowed, actual);
            _mockAppUserRepository.Verify(x => x.GetBasicInformation(It.IsAny<int>()), Times.Never);
            _mockUserLevelAccessRightHelper.Verify(x => x.AddAccessOfBooks(It.IsAny<int>(), It.IsAny<List<string>>(), It.IsAny<string>()), Times.Never);
            _mockBookshopOrderRepository.Verify(x => x.Add(It.IsAny<Data.Entity.BookshopOrder>()), Times.Never);
            _mockBookshopOrderItemRepository.Verify(x => x.Add(It.IsAny<List<BookshopOrderItem>>()), Times.Never);
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the book meta data.
        /// </summary>
        /// <value>
        /// The book meta data.
        /// </value>
        private static ICollection<BasketProductMetadata> BookMetaData => new List<BasketProductMetadata>
        {
            new BasketProductMetadata
            {
                DocumentId = "8195156", PrimaryTitle = "De meerwaarde van meervoud - druk: 1 - 2020", Publisher = "Wolters Kluwer", Authors = "Baas, R.P.", Isbn = "9789027131423", Price = new decimal(15.38)
            }

        };

        private static AppUserDTO UserData => new AppUserDTO { UserID = 1, FullName = "Test", Email = "test@li.comx", CompanyName = "test", CompID = 526 };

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
        /// Gets the user affiliation data.
        /// </summary>
        /// <value>
        /// The user affiliation data.
        /// </value>
        private static AppUserDTO UserAffiliationData => new AppUserDTO
        {
            AffiliationType = UniversityAffiliationType.Student,
            CompanyType = CompanyType.University
        };

        #endregion
    }
}