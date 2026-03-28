using LI.BusinessLayer.AcademicBookshop;
using LI.BusinessLayer.Logging;
using LI.BusinessLayer.Logging.Data;
using LI.BusinessLayer.SubSite;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.AcademicBookshop;
using LI.Core.Solr.Field;
using LI.Data.Entity;
using LI.Data.Entity.DTO;
using LI.Data.Repository.AcademicBookshop;
using LI.Data.Repository.AccessCode;
using LI.Data.Repository.User;
using LI.SolrClient;
using LI.SolrClient.Configuration;
using LI.SolrClient.Results;
using LI.SolrClient.Search;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;

namespace LI.BusinessLayer.Test.AcademicBookshop
{
    /// <summary>
    /// Basket manager test class
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class BasketManagerTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IBasketManager _target;

        /// <summary>
        /// The mock intershop service client
        /// </summary>
        private Mock<IIntershopServiceClient> _mockIntershopServiceClient;

        /// <summary>
        /// The mock bookshop order item repository
        /// </summary>
        private Mock<IBookshopOrderItemRepository> _mockBookshopOrderItemRepository;

        /// <summary>
        /// The mock access code repository
        /// </summary>
        private Mock<IAccessCodeRepository> _mockAccessCodeRepository;

        /// <summary>
        /// The mock solr searcher
        /// </summary>
        private Mock<ISolrSearcher> _mockSolrSearcher;

        /// <summary>
        /// The mock sub site information
        /// </summary>
        private Mock<ISubSiteInformation> _mockSubSiteInformation;

        /// <summary>
        /// The mock application user repository
        /// </summary>
        private Mock<IAppUserRepository> _mockAppUserRepository;

        /// <summary>
        /// The mock bookshop basket item repository
        /// </summary>
        private Mock<IBookshopBasketItemRepository> _mockBookshopBasketItemRepository;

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
            _mockIntershopServiceClient = new Mock<IIntershopServiceClient>();
            _mockBookshopOrderItemRepository = new Mock<IBookshopOrderItemRepository>();
            _mockAccessCodeRepository = new Mock<IAccessCodeRepository>();
            _mockSolrSearcher = new Mock<ISolrSearcher>();
            _mockSubSiteInformation = new Mock<ISubSiteInformation>();
            _mockLogger = new Mock<ILogger>();
            _mockAppUserRepository = new Mock<IAppUserRepository>();
            _mockBookshopBasketItemRepository = new Mock<IBookshopBasketItemRepository>();
            _target = new BasketManager(SubSiteCode.LegalIntelligence, _mockIntershopServiceClient.Object, _mockSolrSearcher.Object, _mockBookshopOrderItemRepository.Object, _mockAccessCodeRepository.Object, _mockSubSiteInformation.Object, _mockBookshopBasketItemRepository.Object, _mockLogger.Object, _mockAppUserRepository.Object)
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
        /// Scenario: Test "RemoveProduct" method.
        /// Expectation: Result should be match with expected result.
        ///</summary>
        [TestMethod]
        public void RemoveProductTest()
        {
            //Arrange
            const int userId = 115603;
            const string productId = "9789462908529";
            var expectedApplicationUsageLog = new List<ApplicationUsageLog>();
            _mockBookshopBasketItemRepository.Setup(x => x.GetBasketItemDetails(It.IsAny<string>(), It.IsAny<int>())).Returns(BookshopBasketItem);
            _mockIntershopServiceClient.Setup(x => x.RemoveProduct(It.IsAny<string>())).Returns(OperationStatus.Success);
            _mockLogger.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>())).Callback((ApplicationUsageLog logData) => { expectedApplicationUsageLog.Add(logData); });
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });

            //Act
            var actual = _target.RemoveProduct(userId, productId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(OperationStatus.Success, actual);
            Assert.IsNotNull(expectedApplicationUsageLog);
            Assert.AreEqual(1, expectedApplicationUsageLog.Count);
            Assert.AreEqual(EventType.ProductRemovedFromCart, expectedApplicationUsageLog.ElementAt(0).EventId);
            _mockLogger.Verify(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>()), Times.Exactly(1));
        }

        /// <summary>
        /// Scenario: Test "RemoveProduct" method when book is not found.
        /// Expectation: Result should be match with expected result.
        ///</summary>
        [TestMethod]
        public void RemoveProductWhenBookNotFoundTest()
        {
            //Arrange
            const int userId = 115603;
            const string productId = "9789462908529";
            _mockBookshopBasketItemRepository.Setup(x => x.GetBasketItemDetails(It.IsAny<string>(), It.IsAny<int>())).Returns((BookshopBasketItem)null);
            _mockIntershopServiceClient.Setup(x => x.RemoveProduct(It.IsAny<string>())).Returns(OperationStatus.BookNotFound);

            //Act
            var actual = _target.RemoveProduct(userId, productId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(OperationStatus.BookNotFound, actual);
            _mockLogger.Verify(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>()), Times.Never());
        }

        /// <summary>
        /// Scenario: Test "AddProduct" method when book successfully added in cart.
        /// Expectation: Result should be match with expected result.
        ///</summary>
        [TestMethod]
        public void AddProductTest()
        {
            //Arrange
            var expectedApplicationUsageLog = new ApplicationUsageLog();
            const int userId = 115603;
            const string productId = "9789462908529";
            _mockIntershopServiceClient.Setup(x => x.AddProduct(It.IsAny<string>())).Returns(OperationStatus.Success);
            _mockBookshopOrderItemRepository.Setup(x => x.GetProductId(It.IsAny<int>(), It.IsAny<string>())).Returns(string.Empty);
            _mockAccessCodeRepository.Setup(x => x.GetAccessCode(It.IsAny<string>())).Returns("DIGIBIEB_9789462908529");
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(AccessCode);
            _mockBookshopBasketItemRepository.Setup(x => x.GetBasketItemDetails(It.IsAny<string>(), It.IsAny<int>())).Returns(BookshopBasketItem);
            _mockLogger.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>())).Callback((ApplicationUsageLog logData) => { expectedApplicationUsageLog = logData; });
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(UserData);
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });

            //Act
            var actual = _target.AddProduct(userId, productId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(OperationStatus.Success, actual);
            Assert.AreEqual(EventType.ProductAddedToCart, expectedApplicationUsageLog.EventId);
            _mockLogger.Verify(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>()), Times.Exactly(1));
        }

        /// <summary>
        /// Scenario: Test "AddProduct" method when book has already been bought.
        /// Expectation: Result should be match with expected result.
        ///</summary>
        [TestMethod]
        public void ProductAlreadyBoughtTest()
        {
            //Arrange
            const int userId = 115603;
            const string productId = "9789462908529";
            _mockBookshopOrderItemRepository.Setup(x => x.GetProductId(It.IsAny<int>(), It.IsAny<string>())).Returns(productId);

            //Act
            var actual = _target.AddProduct(userId, productId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(OperationStatus.BookAlreadyPurchased, actual);
        }

        /// <summary>
        /// Scenario: Test "AddProduct" method when intershop service is not available.
        /// Expectation: Result should be match with expected result.
        ///</summary>
        [TestMethod]
        public void AddProductInvalidResponseTest()
        {
            //Arrange
            var expectedApplicationUsageLog = new ApplicationUsageLog();
            const int userId = 115603;
            const string productId = "9789462908529";
            _mockIntershopServiceClient.Setup(x => x.AddProduct(It.IsAny<string>())).Returns(OperationStatus.ServiceNotAvailable);
            _mockBookshopOrderItemRepository.Setup(x => x.GetProductId(It.IsAny<int>(), It.IsAny<string>())).Returns(string.Empty);
            _mockBookshopBasketItemRepository.Setup(x => x.GetBasketItemDetails(It.IsAny<string>(), It.IsAny<int>())).Returns(BookshopBasketItem);
            _mockLogger.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>())).Callback((ApplicationUsageLog logData) => { expectedApplicationUsageLog = logData; });
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(UserData);
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });

            //Act
            var actual = _target.AddProduct(userId, productId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(OperationStatus.ServiceNotAvailable, actual);
            Assert.AreEqual(EventType.ProductAddedToCart, expectedApplicationUsageLog.EventId);
            _mockLogger.Verify(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>()), Times.Exactly(1));
        }

        /// <summary>
        /// Scenario: Test "AddProduct" method when access code is not exist in database.
        /// Expectation: Result should be match with expected result.
        ///</summary>
        [TestMethod]
        public void AddProductNoAccessCodeInDbTest()
        {
            //Arrange
            var expectedApplicationUsageLog = new ApplicationUsageLog();
            const int userId = 115603;
            const string productId = "9789462908529";
            _mockBookshopOrderItemRepository.Setup(x => x.GetProductId(It.IsAny<int>(), It.IsAny<string>())).Returns(string.Empty);
            _mockAccessCodeRepository.Setup(x => x.GetAccessCode(It.IsAny<string>())).Returns(string.Empty);
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(AccessCode);
            _mockBookshopBasketItemRepository.Setup(x => x.GetBasketItemDetails(It.IsAny<string>(), It.IsAny<int>())).Returns(BookshopBasketItem);
            _mockLogger.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>())).Callback((ApplicationUsageLog logData) => { expectedApplicationUsageLog = logData; });
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(UserData);
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });

            //Act
            var actual = _target.AddProduct(userId, productId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.NoAccessCodeFoundInDatabase, actual);
            Assert.AreEqual(EventType.ProductAddedToCart, expectedApplicationUsageLog.EventId);
            _mockLogger.Verify(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>()), Times.Exactly(1));
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the access code.
        /// </summary>
        /// <value>
        /// The access code.
        /// </value>
        private static SolrResult AccessCode => new SolrResult
        {
            NumberFound = 1,
            Documents = new List<SolrDocument>
            {
                new SolrDocument
                {
                    Fields = new List<DocumentField>
                    {
                        new DocumentField(SearchIndex.AccessCode, new[] {"DIGIBIEB_9789462908529"}),
                    }
                }
            }
        };

        /// <summary>
        /// Gets the bookshop basket item.
        /// </summary>
        /// <value>
        /// The bookshop basket item.
        /// </value>
        private static BookshopBasketItem BookshopBasketItem => new BookshopBasketItem { ProductId = "9789493199156", ProductName = "Circulair bouwen: knelpunten en oplossingen in het goederenrecht - druk: 1 - 2020", Publisher = "Ars Aequi", RegularPrice = new decimal(150.10) };

        private static AppUserDTO UserData => new AppUserDTO { UserID = 1, FullName = "Test", Email = "test@li.comx", CompanyName = "test", CompID = 526 };

        #endregion

    }
}