using LI.BusinessLayer.AcademicBookshop;
using LI.BusinessLayer.AcademicBookshop.Data;
using LI.BusinessLayer.AcademicBookshop.Data.Intershop.Response;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.AcademicBookshop;
using LI.Core.Solr.Data;
using LI.Core.Solr.Field;
using LI.Data.Entity;
using LI.Data.Entity.DTO;
using LI.Data.Repository.AcademicBookshop;
using LI.Data.Repository.Publisher;
using LI.Data.Repository.User;
using LI.SolrClient.Configuration;
using LI.SolrClient.Results;
using LI.SolrClient.Search;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net;
using BookshopBasket = LI.Data.Entity.BookshopBasket;
using BookshopBasketItem = LI.Data.Entity.BookshopBasketItem;
using BookshopOrderItem = LI.Data.Entity.BookshopOrderItem;

namespace LI.BusinessLayer.Test.AcademicBookshop
{
    /// <summary>
    /// Intershop service client test class
    /// </summary>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Intershop")]
    [TestClass]
    public class IntershopServiceClientTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IIntershopServiceClient _target;

        /// <summary>
        /// The mock intershop service invoker
        /// </summary>
        private Mock<IIntershopServiceInvoker> _mockIntershopServiceInvoker;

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
        /// The mock publisher repository
        /// </summary>
        private Mock<IPublisherRepository> _mockPublisherRepository;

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

        #endregion

        #region Properties

        /// <summary>
        ///Gets or sets the test context which provides
        ///information about and functionality for the current test run.
        ///</summary>
        [CLSCompliant(false)]
        public TestContext TestContext { get; set; }

        /// <summary>
        /// The intershop service URL
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Intershop")]
        public const string IntershopServiceUrl = "https://qa.intershop.comx/ecommerce.svc/";
        
        #endregion

        #region Additional test attributes

        /// <summary>
        /// Use TestInitialize to run code before running each test
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _mockIntershopServiceInvoker = new Mock<IIntershopServiceInvoker>();
            _mockBookshopBasketRepository = new Mock<IBookshopBasketRepository>();
            _mockBookshopBasketItemRepository = new Mock<IBookshopBasketItemRepository>();
            _mockBookshopOrderRepository = new Mock<IBookshopOrderRepository>();
            _mockBookshopOrderItemRepository = new Mock<IBookshopOrderItemRepository>();
            _mockPublisherRepository = new Mock<IPublisherRepository>();
            _mockAppUserRepository = new Mock<IAppUserRepository>();
            _mockOpenAccessBookRepository = new Mock<IOpenAccessBookRepository>();
            _mockBookshopPaymentCallbackTrackerRepository = new Mock<IBookshopPaymentCallbackTrackerRepository>();
            var bookMetadataProvider = new BookMetadataProvider(SubSiteCode.LegalIntelligence, MockSolrSearcher.Object, _mockPublisherRepository.Object);
            var bookshopUnitOfWork = new BookshopUnitOfWork(_mockBookshopBasketRepository.Object, _mockBookshopBasketItemRepository.Object, _mockBookshopOrderRepository.Object, _mockBookshopOrderItemRepository.Object, _mockAppUserRepository.Object, _mockBookshopPaymentCallbackTrackerRepository.Object, _mockOpenAccessBookRepository.Object);
            _target = new IntershopServiceClient(SubSiteCode.LegalIntelligence, _mockIntershopServiceInvoker.Object, bookMetadataProvider, bookshopUnitOfWork)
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
        /// Scenario: Test "GetBasket" when basket is empty
        /// Expectation: Result should be match with expected result.
        ///</summary>
        [TestMethod]
        public void GetBasketTest()
        {
            //Arrange
            _target.UserId = 114907;
            _mockBookshopBasketRepository.Setup(x => x.GetBookshopBasket(It.IsAny<int>())).Returns((BookshopBasket)null);
            _mockIntershopServiceInvoker.Setup(x => x.Invoke(It.Is<IntershopServiceRequest>(y => string.Equals(y.Url, GetIntershopRequestUrl(IntershopServiceEndpoint.CreateAnonymousSession), StringComparison.OrdinalIgnoreCase)))).Returns(new ServiceResponse{HttpStatusCode = HttpStatusCode.OK, Response = Common.TestResourceHelper.GetFileData("ABS-CreateAnonymousSession.json") });
            _mockBookshopBasketRepository.Setup(x => x.Add(It.IsAny<BookshopBasket>())).Returns(101);

            //Act
            var actual = _target.GetBasket();

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.Id > 0);
            Assert.IsNotNull(actual.Token);
            Assert.IsTrue(DateTime.Now < actual.ExpiresAt);
            Assert.AreEqual(OperationStatus.EmptyBasket, actual.ServiceStatus);
            _mockIntershopServiceInvoker.Verify(x => x.Invoke(It.Is<IntershopServiceRequest>(y => string.Equals(y.Url, GetIntershopRequestUrl(IntershopServiceEndpoint.CreateAnonymousSession), StringComparison.OrdinalIgnoreCase))), Times.Once);
        }
        
        /// <summary>
        /// Scenario: Test "GetBasket" when basket is empty and service response with error
        /// Expectation: Result should be match with expected result.
        ///</summary>
        [TestMethod]
        public void GetBasketWhenBasketIsEmptyAndServiceResponseWithErrorTest()
        {
            //Arrange
            _target.UserId = 114907;
            _mockBookshopBasketRepository.Setup(x => x.GetBookshopBasket(It.IsAny<int>())).Returns((BookshopBasket)null);
            _mockIntershopServiceInvoker.Setup(x => x.Invoke(It.Is<IntershopServiceRequest>(y => string.Equals(y.Url, GetIntershopRequestUrl(IntershopServiceEndpoint.CreateAnonymousSession), StringComparison.OrdinalIgnoreCase)))).Returns(new ServiceResponse {HttpStatusCode = HttpStatusCode.BadRequest});

            //Act
            var actual = _target.GetBasket();

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(OperationStatus.TokenNotGenerated, actual.ServiceStatus);
            _mockIntershopServiceInvoker.Verify(x => x.Invoke(It.Is<IntershopServiceRequest>(y => string.Equals(y.Url, GetIntershopRequestUrl(IntershopServiceEndpoint.CreateAnonymousSession), StringComparison.OrdinalIgnoreCase))), Times.Once);
        }

        /// <summary>
        /// Scenario: Test "GetBasket" when basket is empty
        /// Expectation: Result should be match with expected result.
        ///</summary>
        [TestMethod]
        public void GetBasketWhenTokenExpiredAndNewTokenNotGeneratedTest()
        {
            //Arrange
            _target.UserId = 114907;
            var basketInfo = BookshopBasket;
            basketInfo.ExpiresAt = DateTime.Now.AddHours(-1);
            _mockBookshopBasketRepository.Setup(x => x.GetBookshopBasket(It.IsAny<int>())).Returns(basketInfo);
            _mockIntershopServiceInvoker.Setup(x => x.Invoke(It.Is<IntershopServiceRequest>(y => string.Equals(y.Url, GetIntershopRequestUrl(IntershopServiceEndpoint.CreateAnonymousSession), StringComparison.OrdinalIgnoreCase)))).Returns(new ServiceResponse { HttpStatusCode = HttpStatusCode.BadRequest });

            //Act
            var actual = _target.GetBasket();

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(OperationStatus.TokenNotGenerated, actual.ServiceStatus);
            _mockIntershopServiceInvoker.Verify(x => x.Invoke(It.Is<IntershopServiceRequest>(y => string.Equals(y.Url, GetIntershopRequestUrl(IntershopServiceEndpoint.CreateAnonymousSession), StringComparison.OrdinalIgnoreCase))), Times.Once);
        }


        /// <summary>
        /// Scenario: Test "GetBasket" when there is products in basket already and token is expired.
        /// Expectation: Result should be match with expected result.
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void GetBasketTestWhenProductAlreadyAddedTokenExpiredTest()
        {
            //Arrange
            _target.UserId = 114907;
            var basketInfo = BookshopBasket;
            basketInfo.ExpiresAt = DateTime.Now.AddHours(-1);
            _mockBookshopBasketRepository.Setup(x => x.GetBookshopBasket(It.IsAny<int>())).Returns(basketInfo);
            _mockIntershopServiceInvoker.Setup(x => x.Invoke(It.Is<IntershopServiceRequest>(y => string.Equals(y.Url, GetIntershopRequestUrl(IntershopServiceEndpoint.CreateAnonymousSession), StringComparison.OrdinalIgnoreCase)))).Returns(new ServiceResponse { HttpStatusCode = HttpStatusCode.OK, Response = Common.TestResourceHelper.GetFileData("ABS-CreateAnonymousSession.json") });
            _mockBookshopBasketItemRepository.Setup(x => x.GetBookshopBasketItems(101)).Returns(BookshopBasketItems);
            _mockIntershopServiceInvoker.Setup(x => x.Invoke(It.Is<IntershopServiceRequest>(y => string.Equals(y.Url, GetIntershopRequestUrl(IntershopServiceEndpoint.AddProductToBasket), StringComparison.OrdinalIgnoreCase)))).Returns(new ServiceResponse { HttpStatusCode = HttpStatusCode.OK, Response = Common.TestResourceHelper.GetFileData("ABS-Basket.json") });
            _mockIntershopServiceInvoker.Setup(x => x.Invoke(It.Is<IntershopServiceRequest>(y => string.Equals(y.Url, GetIntershopRequestUrl(IntershopServiceEndpoint.GetBasketDetail), StringComparison.OrdinalIgnoreCase)))).Returns(new ServiceResponse { HttpStatusCode = HttpStatusCode.OK, Response = Common.TestResourceHelper.GetFileData("ABS-Basket.json") });
            _mockPublisherRepository.Setup(x => x.GetPublishersForAcademicBookshop()).Returns(new List<string> { "Wolters Kluwer", "SDU" });
            MockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(BookMetadataProviderTest.BookMetadata);

            //Act
            var actual = _target.GetBasket();

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(OperationStatus.Success, actual.ServiceStatus);
            Assert.IsTrue(actual.Id > 0);
            Assert.IsNotNull(actual.Token);
            Assert.IsTrue(DateTime.Now < actual.ExpiresAt);
            Assert.IsTrue(actual.Products.Count == 3);
            Assert.IsTrue(!actual.Products.Any(x => x.IsNotAvailableForSale));
            _mockBookshopBasketRepository.Verify(x => x.UpdateBasketToken(It.IsAny<BookshopBasket>()), Times.Once);
            _mockBookshopBasketRepository.Verify(x => x.UpdateBasketIdentifier(It.IsAny<long>(), It.IsAny<string>()), Times.Once);
            _mockBookshopBasketItemRepository.Verify(x => x.AddBookshopBasketItems(It.IsAny<ICollection<BookshopBasketItem>>()), Times.Never);
            _mockBookshopBasketItemRepository.Verify(x => x.UpdateBookshopBasketProductInformation(It.IsAny<BookshopBasketItem>()), Times.Never);
            _mockIntershopServiceInvoker.Verify(x => x.Invoke(It.Is<IntershopServiceRequest>(y => string.Equals(y.Url, GetIntershopRequestUrl(IntershopServiceEndpoint.CreateAnonymousSession), StringComparison.OrdinalIgnoreCase))), Times.Once);
            _mockIntershopServiceInvoker.Verify(x => x.Invoke(It.Is<IntershopServiceRequest>(y => string.Equals(y.Url, GetIntershopRequestUrl(IntershopServiceEndpoint.AddProductToBasket), StringComparison.OrdinalIgnoreCase))), Times.Exactly(3));
            _mockIntershopServiceInvoker.Verify(x => x.Invoke(It.Is<IntershopServiceRequest>(y => string.Equals(y.Url, GetIntershopRequestUrl(IntershopServiceEndpoint.GetBasketDetail), StringComparison.OrdinalIgnoreCase))), Times.Once);
            MockSolrSearcher.Verify(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>()), Times.Once);
            _mockIntershopServiceInvoker.Verify(x => x.Invoke(It.IsAny<IntershopServiceRequest>()), Times.Exactly(5));
        }

        /// <summary>
        /// Scenario: Test "GetBasket" when there is products in basket already and token is not expired.
        /// Expectation: Result should be match with expected result.
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void GetBasketTestWhenProductAlreadyAddedTest()
        {
            //Arrange
            _target.UserId = 114907;
            _mockBookshopBasketRepository.Setup(x => x.GetBookshopBasket(It.IsAny<int>())).Returns(BookshopBasket);
            _mockBookshopBasketItemRepository.Setup(x => x.GetBookshopBasketItemsCount(101)).Returns(3);
            _mockIntershopServiceInvoker.Setup(x => x.Invoke(It.Is<IntershopServiceRequest>(y => string.Equals(y.Url, GetIntershopRequestUrl(IntershopServiceEndpoint.GetBasketDetail), StringComparison.OrdinalIgnoreCase)))).Returns(new ServiceResponse{HttpStatusCode = HttpStatusCode.OK, Response = Common.TestResourceHelper.GetFileData("ABS-Basket.json") });
            _mockBookshopBasketItemRepository.Setup(x => x.GetBookshopBasketItems(101)).Returns(BookshopBasketItems);
            _mockPublisherRepository.Setup(x => x.GetPublishersForAcademicBookshop()).Returns(new List<string> {"Wolters Kluwer", "SDU" });
            MockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(BookMetadataProviderTest.BookMetadata);

            //Act
            var actual = _target.GetBasket();

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(OperationStatus.Success, actual.ServiceStatus);
            Assert.IsTrue(actual.Id > 0);
            Assert.IsNotNull(actual.Token);
            Assert.IsTrue(DateTime.Now < actual.ExpiresAt);
            Assert.IsTrue(actual.Products.Count == 3);
            Assert.IsTrue(actual.Products.Count(x => x.HasDiscount) == 1);
            Assert.IsTrue(!actual.Products.Any(x => x.IsNotAvailableForSale));
            var actualProductMetadata = actual.Products.ElementAt(0);
            Assert.IsNotNull(actualProductMetadata);
            Assert.AreEqual("8178369", actualProductMetadata.DocumentId);
            Assert.AreEqual("Tuchtrechtspraak voor advocaten - druk: 1 - 1990", actualProductMetadata.ProductName);
            Assert.AreEqual("Wolters Kluwer", actualProductMetadata.Publisher);
            Assert.AreEqual("9789027131423", actualProductMetadata.ProductId);
            Assert.AreEqual(57.34m, actualProductMetadata.RegularPrice);
            Assert.AreEqual(57.34m, actualProductMetadata.ActualPrice);
            Assert.AreEqual(62.5m, actualProductMetadata.RegularTotalPrice);
            Assert.AreEqual(62.5m, actualProductMetadata.ActualTotalPrice);
            _mockBookshopBasketRepository.Verify(x => x.UpdateBasketToken(It.IsAny<BookshopBasket>()), Times.Never);
            _mockBookshopBasketRepository.Verify(x => x.UpdateBasketIdentifier(It.IsAny<long>(), It.IsAny<string>()), Times.Never);
            _mockBookshopBasketItemRepository.Verify(x => x.AddBookshopBasketItems(It.IsAny<ICollection<BookshopBasketItem>>()), Times.Never);
            _mockBookshopBasketItemRepository.Verify(x => x.UpdateBookshopBasketProductInformation(It.IsAny<BookshopBasketItem>()), Times.Never);
            _mockIntershopServiceInvoker.Verify(x => x.Invoke(It.Is<IntershopServiceRequest>(y => string.Equals(y.Url, GetIntershopRequestUrl(IntershopServiceEndpoint.CreateAnonymousSession), StringComparison.OrdinalIgnoreCase))), Times.Never);
            MockSolrSearcher.Verify(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>()), Times.Once);
            _mockIntershopServiceInvoker.Verify(x => x.Invoke(It.Is<IntershopServiceRequest>(y => string.Equals(y.Url, GetIntershopRequestUrl(IntershopServiceEndpoint.GetBasketDetail), StringComparison.OrdinalIgnoreCase))), Times.Once);
            _mockIntershopServiceInvoker.Verify(x => x.Invoke(It.IsAny<IntershopServiceRequest>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test "GetBasket" when there is products in basket already and token is not expired but a single product which is not available in solr.
        /// Expectation: Result should be match with expected result.
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void GetBasketTestWhenOneProductNotAvailableInSolrTest()
        {
            //Arrange
            _target.UserId = 114907;
            _mockBookshopBasketRepository.Setup(x => x.GetBookshopBasket(It.IsAny<int>())).Returns(BookshopBasket);
            _mockBookshopBasketItemRepository.Setup(x => x.GetBookshopBasketItemsCount(101)).Returns(3);
            _mockIntershopServiceInvoker.Setup(x => x.Invoke(It.Is<IntershopServiceRequest>(y => string.Equals(y.Url, GetIntershopRequestUrl(IntershopServiceEndpoint.GetBasketDetail), StringComparison.OrdinalIgnoreCase)))).Returns(new ServiceResponse { HttpStatusCode = HttpStatusCode.OK, Response = Common.TestResourceHelper.GetFileData("ABS-Basket.json") });
            _mockBookshopBasketItemRepository.Setup(x => x.GetBookshopBasketItems(101)).Returns(BookshopBasketItems);
            _mockPublisherRepository.Setup(x => x.GetPublishersForAcademicBookshop()).Returns(new List<string> { "Wolters Kluwer", "SDU" });
            MockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(TwoBooksOfBasket);

            //Act
            var actual = _target.GetBasket();

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(OperationStatus.Success, actual.ServiceStatus);
            Assert.IsTrue(actual.Id > 0);
            Assert.IsNotNull(actual.Token);
            Assert.IsTrue(DateTime.Now < actual.ExpiresAt);
            Assert.IsTrue(actual.Products.Count == 3);
            Assert.IsTrue(actual.Products.Count(x => x.HasDiscount) == 1);
            Assert.IsTrue(actual.Products.Count(x => x.IsNotAvailableForSale) == 1);

            var actualProductMetadata = actual.Products.ElementAt(0);
            Assert.IsNotNull(actualProductMetadata);
            Assert.AreEqual("8178369", actualProductMetadata.DocumentId);
            Assert.AreEqual("Tuchtrechtspraak voor advocaten - druk: 1 - 1990", actualProductMetadata.ProductName);
            Assert.AreEqual("Wolters Kluwer", actualProductMetadata.Publisher);
            Assert.AreEqual("Mols, G.P.M.F., Malherbe, V.", actualProductMetadata.Authors);
            Assert.AreEqual("9789027131423", actualProductMetadata.ProductId);
            Assert.AreEqual(9m, actualProductMetadata.TaxPercentage);
            Assert.AreEqual(57.34m, actualProductMetadata.RegularPrice);
            Assert.AreEqual(57.34m, actualProductMetadata.ActualPrice);
            Assert.AreEqual(62.5m, actualProductMetadata.RegularTotalPrice);
            Assert.AreEqual(62.5m, actualProductMetadata.ActualTotalPrice);
            
            var actualMissingProductInSolr = actual.Products.First(x => string.Equals("9789027131843", x.ProductId, StringComparison.OrdinalIgnoreCase) && x.IsNotAvailableForSale);
            Assert.IsNotNull(actualMissingProductInSolr);
            Assert.AreEqual("Wettelijke limitering van aansprakelijkheid - druk: 1 - 1990", actualMissingProductInSolr.ProductName);
            Assert.AreEqual("Wolters Kluwer", actualMissingProductInSolr.Publisher);
            Assert.AreEqual("Vries de, F.J.", actualMissingProductInSolr.Authors);
            Assert.AreEqual("9789027131843", actualMissingProductInSolr.ProductId);
            Assert.AreEqual(9m, actualMissingProductInSolr.TaxPercentage);
            Assert.AreEqual(100.87m, actualMissingProductInSolr.RegularPrice);
            Assert.AreEqual(100.87m, actualMissingProductInSolr.ActualPrice);
            Assert.AreEqual(109.95m, actualMissingProductInSolr.RegularTotalPrice);
            Assert.AreEqual(109.95m, actualMissingProductInSolr.ActualTotalPrice);

            var actualDiscountedProduct = actual.Products.First(x => string.Equals("9789027131546", x.ProductId, StringComparison.OrdinalIgnoreCase) && x.HasDiscount); 
            Assert.IsNotNull(actualDiscountedProduct);
            Assert.AreEqual("8178372", actualDiscountedProduct.DocumentId);
            Assert.AreEqual("Vertegenwoordiging van privaatrechtelijke organisatievormen - druk: 1 - 1990", actualDiscountedProduct.ProductName);
            Assert.AreEqual("Wolters Kluwer", actualDiscountedProduct.Publisher);
            Assert.AreEqual("Baggerman, L., Mulder, S.J.A.", actualDiscountedProduct.Authors);
            Assert.AreEqual("9789027131546", actualDiscountedProduct.ProductId);
            Assert.AreEqual(9m, actualDiscountedProduct.TaxPercentage);
            Assert.AreEqual(39m, actualDiscountedProduct.RegularPrice);
            Assert.AreEqual(35.1m, actualDiscountedProduct.ActualPrice);
            Assert.AreEqual(42.51m, actualDiscountedProduct.RegularTotalPrice);
            Assert.AreEqual(38.26m, actualDiscountedProduct.ActualTotalPrice);

            _mockBookshopBasketRepository.Verify(x => x.UpdateBasketToken(It.IsAny<BookshopBasket>()), Times.Never);
            _mockBookshopBasketRepository.Verify(x => x.UpdateBasketIdentifier(It.IsAny<long>(), It.IsAny<string>()), Times.Never);
            _mockBookshopBasketItemRepository.Verify(x => x.AddBookshopBasketItems(It.IsAny<ICollection<BookshopBasketItem>>()), Times.Never);
            _mockBookshopBasketItemRepository.Verify(x => x.UpdateBookshopBasketProductInformation(It.IsAny<BookshopBasketItem>()), Times.Never);
            _mockIntershopServiceInvoker.Verify(x => x.Invoke(It.Is<IntershopServiceRequest>(y => string.Equals(y.Url, GetIntershopRequestUrl(IntershopServiceEndpoint.CreateAnonymousSession), StringComparison.OrdinalIgnoreCase))), Times.Never);
            MockSolrSearcher.Verify(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>()), Times.Once);
            _mockIntershopServiceInvoker.Verify(x => x.Invoke(It.Is<IntershopServiceRequest>(y => string.Equals(y.Url, GetIntershopRequestUrl(IntershopServiceEndpoint.GetBasketDetail), StringComparison.OrdinalIgnoreCase))), Times.Once);
            _mockIntershopServiceInvoker.Verify(x => x.Invoke(It.IsAny<IntershopServiceRequest>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test "GetBasket" when all products which were added in basket are no longer valid.
        /// Expectation: Result should be match with expected result.
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void GetBasketTestWhenAllItemsWhichWereAddedAreInvalidTest()
        {
            //Arrange
            _target.UserId = 114907;
            _mockBookshopBasketRepository.Setup(x => x.GetBookshopBasket(It.IsAny<int>())).Returns(BookshopBasket);
            _mockBookshopBasketItemRepository.Setup(x => x.GetBookshopBasketItemsCount(101)).Returns(3);
            _mockIntershopServiceInvoker.Setup(x => x.Invoke(It.Is<IntershopServiceRequest>(y => string.Equals(y.Url, GetIntershopRequestUrl(IntershopServiceEndpoint.GetBasketDetail), StringComparison.OrdinalIgnoreCase)))).Returns(new ServiceResponse { HttpStatusCode = HttpStatusCode.OK, Response = Common.TestResourceHelper.GetFileData("ABS-Empty-Basket.json") });
            _mockBookshopBasketItemRepository.Setup(x => x.GetBookshopBasketItems(101)).Returns(BookshopBasketItems);
            
            //Act
            var actual = _target.GetBasket();

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(OperationStatus.Success, actual.ServiceStatus);
            Assert.IsTrue(actual.Id > 0);
            Assert.IsNotNull(actual.Token);
            Assert.IsTrue(DateTime.Now < actual.ExpiresAt);
            Assert.IsTrue(actual.Products.Count == 3);
            Assert.IsTrue(actual.Products.Count(x => x.HasDiscount) == 1);
            Assert.IsTrue(actual.Products.Count(x => x.IsNotAvailableForSale) == 3);
            _mockBookshopBasketRepository.Verify(x => x.UpdateBasketToken(It.IsAny<BookshopBasket>()), Times.Never);
            _mockBookshopBasketRepository.Verify(x => x.UpdateBasketIdentifier(It.IsAny<long>(), It.IsAny<string>()), Times.Never);
            _mockBookshopBasketItemRepository.Verify(x => x.AddBookshopBasketItems(It.IsAny<ICollection<BookshopBasketItem>>()), Times.Never);
            _mockBookshopBasketItemRepository.Verify(x => x.UpdateBookshopBasketProductInformation(It.IsAny<BookshopBasketItem>()), Times.Never);
            _mockIntershopServiceInvoker.Verify(x => x.Invoke(It.Is<IntershopServiceRequest>(y => string.Equals(y.Url, GetIntershopRequestUrl(IntershopServiceEndpoint.CreateAnonymousSession), StringComparison.OrdinalIgnoreCase))), Times.Never);
            _mockIntershopServiceInvoker.Verify(x => x.Invoke(It.Is<IntershopServiceRequest>(y => string.Equals(y.Url, GetIntershopRequestUrl(IntershopServiceEndpoint.GetBasketDetail), StringComparison.OrdinalIgnoreCase))), Times.Once);
            _mockIntershopServiceInvoker.Verify(x => x.Invoke(It.IsAny<IntershopServiceRequest>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test "GetBasket" when there is products in basket already and token is not expired and a item is not exist in Intershop.
        /// Expectation: Result should be match with expected result.
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Intershop")]
        [TestMethod]
        public void GetBasketTestWhenExistingProductNoExistInIntershopTest()
        {
            //Arrange
            _target.UserId = 114907;
            _mockBookshopBasketRepository.Setup(x => x.GetBookshopBasket(It.IsAny<int>())).Returns(BookshopBasket);
            _mockBookshopBasketItemRepository.Setup(x => x.GetBookshopBasketItemsCount(101)).Returns(3);
            _mockIntershopServiceInvoker.Setup(x => x.Invoke(It.Is<IntershopServiceRequest>(y => string.Equals(y.Url, GetIntershopRequestUrl(IntershopServiceEndpoint.GetBasketDetail), StringComparison.OrdinalIgnoreCase)))).Returns(new ServiceResponse { HttpStatusCode = HttpStatusCode.OK, Response = Common.TestResourceHelper.GetFileData("ABS-Basket.json") });
            var existingBookshopItems = BookshopBasketItems;
            var itemNotAvailableAtIntershop = new BookshopBasketItem {Id = 4, BookshopBasketId = 101, ProductId = "NPTCABSRT-YI21001", ProductName = "Boom Basics Formeel belastingrecht - druk: 1 - 2013", Publisher = "Wolters Kluwer", Authors = "Hamer, M.J., Hartlief, T., Heringa, A.W., Jansen, C.", RegularPrice = 63.3m, ActualPrice = 63.3m, RegularTotalPrice = 69m, ActualTotalPrice = 69m, TaxPercentage = 9m, Quantity = 1};
            existingBookshopItems.Add(itemNotAvailableAtIntershop);
            _mockBookshopBasketItemRepository.Setup(x => x.GetBookshopBasketItems(101)).Returns(existingBookshopItems);
            _mockPublisherRepository.Setup(x => x.GetPublishersForAcademicBookshop()).Returns(new List<string> { "Wolters Kluwer", "SDU" });
            MockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(BookMetadataProviderTest.BookMetadata);

            //Act
            var actual = _target.GetBasket();

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(OperationStatus.Success, actual.ServiceStatus);
            Assert.IsTrue(actual.Id > 0);
            Assert.IsNotNull(actual.Token);
            Assert.IsTrue(DateTime.Now < actual.ExpiresAt);
            Assert.IsTrue(actual.Products.Count == 4);
            Assert.IsTrue(actual.Products.Count(x => x.HasDiscount) == 1);
            Assert.IsTrue(actual.Products.Count(x => x.IsNotAvailableForSale) == 1);
            Assert.IsTrue(actual.Products.Count(x => x.IsNotAvailableInShop) == 1);
            _mockBookshopBasketRepository.Verify(x => x.UpdateBasketToken(It.IsAny<BookshopBasket>()), Times.Never);
            _mockBookshopBasketRepository.Verify(x => x.UpdateBasketIdentifier(It.IsAny<long>(), It.IsAny<string>()), Times.Never);
            _mockBookshopBasketItemRepository.Verify(x => x.AddBookshopBasketItems(It.IsAny<ICollection<BookshopBasketItem>>()), Times.Never);
            _mockBookshopBasketItemRepository.Verify(x => x.UpdateBookshopBasketProductInformation(It.IsAny<BookshopBasketItem>()), Times.Never);
            _mockIntershopServiceInvoker.Verify(x => x.Invoke(It.Is<IntershopServiceRequest>(y => string.Equals(y.Url, GetIntershopRequestUrl(IntershopServiceEndpoint.CreateAnonymousSession), StringComparison.OrdinalIgnoreCase))), Times.Never);
            MockSolrSearcher.Verify(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>()), Times.Once);
            _mockIntershopServiceInvoker.Verify(x => x.Invoke(It.Is<IntershopServiceRequest>(y => string.Equals(y.Url, GetIntershopRequestUrl(IntershopServiceEndpoint.GetBasketDetail), StringComparison.OrdinalIgnoreCase))), Times.Once);
            _mockIntershopServiceInvoker.Verify(x => x.Invoke(It.IsAny<IntershopServiceRequest>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test "GetBasket" when there is products in basket already and token is not expired and one of the product price changed in Solr environment.
        /// Expectation: Result should be match with expected result.
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void GetBasketTestWhenProductPriceChangedAtSolrTest()
        {
            //Arrange
            _target.UserId = 114907;
            _mockBookshopBasketRepository.Setup(x => x.GetBookshopBasket(It.IsAny<int>())).Returns(BookshopBasket);
            _mockBookshopBasketItemRepository.Setup(x => x.GetBookshopBasketItemsCount(101)).Returns(3);
            _mockIntershopServiceInvoker.Setup(x => x.Invoke(It.Is<IntershopServiceRequest>(y => string.Equals(y.Url, GetIntershopRequestUrl(IntershopServiceEndpoint.GetBasketDetail), StringComparison.OrdinalIgnoreCase)))).Returns(new ServiceResponse { HttpStatusCode = HttpStatusCode.OK, Response = Common.TestResourceHelper.GetFileData("ABS-Basket.json") });
            _mockBookshopBasketItemRepository.Setup(x => x.GetBookshopBasketItems(101)).Returns(BookshopBasketItems);
            _mockPublisherRepository.Setup(x => x.GetPublishersForAcademicBookshop()).Returns(new List<string> { "Wolters Kluwer", "SDU" });
            MockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(AllBasketBooksWithPriceChange);

            //Act
            var actual = _target.GetBasket();

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(OperationStatus.Success, actual.ServiceStatus);
            Assert.IsTrue(actual.Id > 0);
            Assert.IsNotNull(actual.Token);
            Assert.IsTrue(DateTime.Now < actual.ExpiresAt);
            Assert.IsTrue(actual.Products.Count == 3);
            Assert.IsTrue(actual.Products.Count(x => x.HasDiscount) == 1);
            Assert.IsTrue(actual.Products.Count(x => x.IsNotAvailableForSale) == 1);
            _mockBookshopBasketRepository.Verify(x => x.UpdateBasketToken(It.IsAny<BookshopBasket>()), Times.Never);
            _mockBookshopBasketRepository.Verify(x => x.UpdateBasketIdentifier(It.IsAny<long>(), It.IsAny<string>()), Times.Never);
            _mockBookshopBasketItemRepository.Verify(x => x.AddBookshopBasketItems(It.IsAny<ICollection<BookshopBasketItem>>()), Times.Never);
            _mockBookshopBasketItemRepository.Verify(x => x.UpdateBookshopBasketProductInformation(It.IsAny<BookshopBasketItem>()), Times.Never);
            _mockIntershopServiceInvoker.Verify(x => x.Invoke(It.Is<IntershopServiceRequest>(y => string.Equals(y.Url, GetIntershopRequestUrl(IntershopServiceEndpoint.CreateAnonymousSession), StringComparison.OrdinalIgnoreCase))), Times.Never);
            MockSolrSearcher.Verify(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>()), Times.Once);
            _mockIntershopServiceInvoker.Verify(x => x.Invoke(It.Is<IntershopServiceRequest>(y => string.Equals(y.Url, GetIntershopRequestUrl(IntershopServiceEndpoint.GetBasketDetail), StringComparison.OrdinalIgnoreCase))), Times.Once);
            _mockIntershopServiceInvoker.Verify(x => x.Invoke(It.IsAny<IntershopServiceRequest>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test "GetBasket" when there is products in basket already and token is not expired and one of the product price changed at intershop environment.
        /// Expectation: Result should be match with expected result.
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Intershop")]
        [TestMethod]
        public void GetBasketTestWhenProductPriceChangedAtIntershopTest()
        {
            //Arrange
            _target.UserId = 114907;
            var oldBookshopBasket = BookshopBasket;
            oldBookshopBasket.OrderTotal = 322.26m;
            _mockBookshopBasketRepository.Setup(x => x.GetBookshopBasket(It.IsAny<int>())).Returns(oldBookshopBasket);
            _mockBookshopBasketItemRepository.Setup(x => x.GetBookshopBasketItemsCount(101)).Returns(3);
            _mockIntershopServiceInvoker.Setup(x => x.Invoke(It.Is<IntershopServiceRequest>(y => string.Equals(y.Url, GetIntershopRequestUrl(IntershopServiceEndpoint.GetBasketDetail), StringComparison.OrdinalIgnoreCase)))).Returns(new ServiceResponse { HttpStatusCode = HttpStatusCode.OK, Response = Common.TestResourceHelper.GetFileData("ABS-Basket.json") });
            var oldBookshopBasketItems = BookshopBasketItems;
            oldBookshopBasketItems.ElementAt(2).RegularPrice = 40m;
            oldBookshopBasketItems.ElementAt(2).ActualPrice = 36m;
            oldBookshopBasketItems.ElementAt(2).RegularTotalPrice = 43.6m;
            oldBookshopBasketItems.ElementAt(2).ActualTotalPrice = 39.24m;
            _mockBookshopBasketItemRepository.Setup(x => x.GetBookshopBasketItems(101)).Returns(oldBookshopBasketItems);
            _mockPublisherRepository.Setup(x => x.GetPublishersForAcademicBookshop()).Returns(new List<string> { "Wolters Kluwer", "SDU" });
            MockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(BookMetadataProviderTest.BookMetadata);

            //Act
            var actual = _target.GetBasket();

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(OperationStatus.Success, actual.ServiceStatus);
            Assert.IsTrue(actual.Id > 0);
            Assert.IsNotNull(actual.Token);
            Assert.IsTrue(DateTime.Now < actual.ExpiresAt);
            Assert.AreEqual(210.71m, actual.OrderTotal);
            Assert.IsTrue(actual.Products.Count == 3);
            Assert.AreEqual(39m, actual.Products.ElementAt(2).RegularPrice);
            Assert.AreEqual(35.10m, actual.Products.ElementAt(2).ActualPrice);
            Assert.AreEqual(42.51m, actual.Products.ElementAt(2).RegularTotalPrice);
            Assert.AreEqual(38.26m, actual.Products.ElementAt(2).ActualTotalPrice);
            Assert.IsTrue(actual.Products.Count(x => x.HasDiscount) == 1);
            Assert.IsTrue(!actual.Products.Any(x => x.IsNotAvailableForSale));
            _mockBookshopBasketRepository.Verify(x => x.UpdateBasketToken(It.IsAny<BookshopBasket>()), Times.Never);
            _mockBookshopBasketRepository.Verify(x => x.UpdateBasketIdentifier(It.IsAny<long>(), It.IsAny<string>()), Times.Never);
            _mockBookshopBasketItemRepository.Verify(x => x.AddBookshopBasketItems(It.IsAny<ICollection<BookshopBasketItem>>()), Times.Never);
            _mockBookshopBasketRepository.Verify(x => x.UpdateBasketPaymentMetadata(It.IsAny<BookshopBasket>()), Times.Once);
            _mockBookshopBasketItemRepository.Verify(x => x.UpdateBookshopBasketProductInformation(It.IsAny<BookshopBasketItem>()), Times.Once);
            _mockIntershopServiceInvoker.Verify(x => x.Invoke(It.Is<IntershopServiceRequest>(y => string.Equals(y.Url, GetIntershopRequestUrl(IntershopServiceEndpoint.CreateAnonymousSession), StringComparison.OrdinalIgnoreCase))), Times.Never);
            MockSolrSearcher.Verify(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>()), Times.Once);
            _mockIntershopServiceInvoker.Verify(x => x.Invoke(It.Is<IntershopServiceRequest>(y => string.Equals(y.Url, GetIntershopRequestUrl(IntershopServiceEndpoint.GetBasketDetail), StringComparison.OrdinalIgnoreCase))), Times.Once);
            _mockIntershopServiceInvoker.Verify(x => x.Invoke(It.IsAny<IntershopServiceRequest>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test "AddProduct" to add product in an empty when basket is empty
        /// Expectation: Result should be match with expected result.
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void AddProductToAnEmptyBasketTest()
        {
            //Arrange
            _target.UserId = 114907;
            const string productId = "9789027131546";
            BookshopBasketItem actualBasketItem = null;
            _mockBookshopBasketRepository.Setup(x => x.GetBookshopBasket(It.IsAny<int>())).Returns((BookshopBasket)null);
            _mockIntershopServiceInvoker.Setup(x => x.Invoke(It.Is<IntershopServiceRequest>(y => string.Equals(y.Url, GetIntershopRequestUrl(IntershopServiceEndpoint.CreateAnonymousSession), StringComparison.OrdinalIgnoreCase)))).Returns(new ServiceResponse { HttpStatusCode = HttpStatusCode.OK, Response = Common.TestResourceHelper.GetFileData("ABS-CreateAnonymousSession.json") });
            _mockIntershopServiceInvoker.Setup(x => x.Invoke(It.Is<IntershopServiceRequest>(y => string.Equals(y.Url, string.Format(CultureInfo.InvariantCulture, GetIntershopRequestUrl(IntershopServiceEndpoint.GetProductInformation), productId), StringComparison.OrdinalIgnoreCase) && string.Equals(WebRequestMethods.Http.Get, y.Method, StringComparison.OrdinalIgnoreCase)))).Returns(new ServiceResponse {HttpStatusCode = HttpStatusCode.OK, Response = "{\"Id\":\"9789027131546\",\"PriceInfo\":{\"RegularPrice\":39.00}}" });
            _mockBookshopBasketRepository.Setup(x => x.Add(It.IsAny<BookshopBasket>())).Returns(101);
            _mockBookshopBasketItemRepository.Setup(x => x.AddBookshopBasketItems(It.IsAny<ICollection<BookshopBasketItem>>())).Callback((ICollection<BookshopBasketItem> basketItems) => { actualBasketItem = basketItems.FirstOrDefault(); });
            _mockPublisherRepository.Setup(x => x.GetPublishersForAcademicBookshop()).Returns(new List<string> { "Wolters Kluwer", "SDU" });
            MockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(SingleDiscountedBookOfBasket);
            _mockIntershopServiceInvoker.Setup(x => x.Invoke(It.Is<IntershopServiceRequest>(y => string.Equals(y.Url, GetIntershopRequestUrl(IntershopServiceEndpoint.AddProductToBasket), StringComparison.OrdinalIgnoreCase)))).Returns(new ServiceResponse { HttpStatusCode = HttpStatusCode.OK, Response = Common.TestResourceHelper.GetFileData("ABS-Basket-SingleProduct.json") });

            //Act
            var actual = _target.AddProduct(productId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(OperationStatus.Success, actual);
            Assert.IsNotNull(actualBasketItem);
            Assert.IsTrue(actualBasketItem.BookshopBasketId == 101);
            Assert.IsTrue(!string.IsNullOrWhiteSpace(actualBasketItem.DocumentId));
            Assert.IsNotNull(actualBasketItem.ProductId);
            Assert.IsNotNull(actualBasketItem.ProductName);
            Assert.IsTrue(!string.IsNullOrWhiteSpace(actualBasketItem.Publisher));
            Assert.IsTrue(!string.IsNullOrWhiteSpace(actualBasketItem.Authors));
            Assert.IsTrue(actualBasketItem.RegularPrice > 0);
            Assert.IsTrue(actualBasketItem.ActualPrice > 0);
            Assert.IsTrue(actualBasketItem.RegularTotalPrice > 0);
            Assert.IsTrue(actualBasketItem.ActualTotalPrice > 0);
            Assert.AreEqual(9, actualBasketItem.TaxPercentage);
            Assert.AreEqual(1, actualBasketItem.Quantity);
            _mockBookshopBasketRepository.Verify(x => x.UpdateBasketToken(It.IsAny<BookshopBasket>()), Times.Never);
            _mockBookshopBasketRepository.Verify(x => x.UpdateBasketIdentifier(It.IsAny<long>(), It.IsAny<string>()), Times.Once);
            _mockBookshopBasketItemRepository.Verify(x => x.AddBookshopBasketItems(It.IsAny<ICollection<BookshopBasketItem>>()), Times.Once);
            MockSolrSearcher.Verify(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>()), Times.Once);
            _mockIntershopServiceInvoker.Verify(x => x.Invoke(It.Is<IntershopServiceRequest>(y => string.Equals(y.Url, GetIntershopRequestUrl(IntershopServiceEndpoint.CreateAnonymousSession), StringComparison.OrdinalIgnoreCase))), Times.Once);
            _mockIntershopServiceInvoker.Verify(x => x.Invoke(It.Is<IntershopServiceRequest>(y => string.Equals(y.Url, string.Format(CultureInfo.InvariantCulture, GetIntershopRequestUrl(IntershopServiceEndpoint.GetProductInformation), productId), StringComparison.OrdinalIgnoreCase) && string.Equals(WebRequestMethods.Http.Get, y.Method, StringComparison.OrdinalIgnoreCase))), Times.Once);
            _mockIntershopServiceInvoker.Verify(x => x.Invoke(It.Is<IntershopServiceRequest>(y => string.Equals(y.Url, GetIntershopRequestUrl(IntershopServiceEndpoint.AddProductToBasket), StringComparison.OrdinalIgnoreCase))), Times.Once);
            _mockIntershopServiceInvoker.Verify(x => x.Invoke(It.IsAny<IntershopServiceRequest>()), Times.Exactly(3));
        }

        /// <summary>
        /// Scenario: Test "AddProduct" to add product in an empty when basket is empty and the item which user wants to add is not available at Intershop
        /// Expectation: Result should be match with expected result.
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Intershop")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void AddProductWhenProductNotExistAtIntershopTest()
        {
            //Arrange
            _target.UserId = 114907;
            const string productId = "9789027131546";
            _mockBookshopBasketRepository.Setup(x => x.GetBookshopBasket(It.IsAny<int>())).Returns((BookshopBasket)null);
            _mockIntershopServiceInvoker.Setup(x => x.Invoke(It.Is<IntershopServiceRequest>(y => string.Equals(y.Url, GetIntershopRequestUrl(IntershopServiceEndpoint.CreateAnonymousSession), StringComparison.OrdinalIgnoreCase)))).Returns(new ServiceResponse { HttpStatusCode = HttpStatusCode.OK, Response = Common.TestResourceHelper.GetFileData("ABS-CreateAnonymousSession.json") });
            _mockBookshopBasketRepository.Setup(x => x.Add(It.IsAny<BookshopBasket>())).Returns(101);
            _mockBookshopBasketItemRepository.Setup(x => x.AddBookshopBasketItems(It.IsAny<ICollection<BookshopBasketItem>>()));
            _mockPublisherRepository.Setup(x => x.GetPublishersForAcademicBookshop()).Returns(new List<string> { "Wolters Kluwer", "SDU" });
            MockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(SingleDiscountedBookOfBasket);
            _mockIntershopServiceInvoker.Setup(x => x.Invoke(It.Is<IntershopServiceRequest>(y => string.Equals(y.Url, string.Format(CultureInfo.InvariantCulture, GetIntershopRequestUrl(IntershopServiceEndpoint.GetProductInformation), productId), StringComparison.OrdinalIgnoreCase) && string.Equals(WebRequestMethods.Http.Get, y.Method, StringComparison.OrdinalIgnoreCase)))).Returns(new ServiceResponse {HttpStatusCode = HttpStatusCode.NotFound});

            //Act
            var actual = _target.AddProduct(productId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(OperationStatus.BookNotFound, actual);
            _mockBookshopBasketRepository.Verify(x => x.UpdateBasketToken(It.IsAny<BookshopBasket>()), Times.Never);
            _mockBookshopBasketRepository.Verify(x => x.UpdateBasketIdentifier(It.IsAny<long>(), It.IsAny<string>()), Times.Never);
            _mockBookshopBasketItemRepository.Verify(x => x.AddBookshopBasketItems(It.IsAny<ICollection<BookshopBasketItem>>()), Times.Never);
            MockSolrSearcher.Verify(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>()), Times.Once);
            _mockIntershopServiceInvoker.Verify(x => x.Invoke(It.Is<IntershopServiceRequest>(y => string.Equals(y.Url, GetIntershopRequestUrl(IntershopServiceEndpoint.CreateAnonymousSession), StringComparison.OrdinalIgnoreCase))), Times.Once);
            _mockIntershopServiceInvoker.Verify(x => x.Invoke(It.Is<IntershopServiceRequest>(y => string.Equals(y.Url, string.Format(CultureInfo.InvariantCulture, GetIntershopRequestUrl(IntershopServiceEndpoint.GetProductInformation), productId), StringComparison.OrdinalIgnoreCase) && string.Equals(WebRequestMethods.Http.Get, y.Method, StringComparison.OrdinalIgnoreCase))), Times.Once);
            _mockIntershopServiceInvoker.Verify(x => x.Invoke(It.IsAny<IntershopServiceRequest>()), Times.Exactly(2));
        }

        /// <summary>
        /// Scenario: Test "AddProduct" to add product when token is expired and product price not match.
        /// Expectation: Result should be match with expected result.
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Intershop")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void AddProductWhenProductPriceNotMatchTest()
        {
            //Arrange
            _target.UserId = 114907;
            const string productId = "9789027131546";
            _mockBookshopBasketRepository.Setup(x => x.GetBookshopBasket(It.IsAny<int>())).Returns((BookshopBasket)null);
            _mockIntershopServiceInvoker.Setup(x => x.Invoke(It.Is<IntershopServiceRequest>(y => string.Equals(y.Url, GetIntershopRequestUrl(IntershopServiceEndpoint.CreateAnonymousSession), StringComparison.OrdinalIgnoreCase)))).Returns(new ServiceResponse { HttpStatusCode = HttpStatusCode.OK, Response = Common.TestResourceHelper.GetFileData("ABS-CreateAnonymousSession.json") });
            _mockBookshopBasketRepository.Setup(x => x.Add(It.IsAny<BookshopBasket>())).Returns(101);
            _mockBookshopBasketItemRepository.Setup(x => x.AddBookshopBasketItems(It.IsAny<ICollection<BookshopBasketItem>>()));
            _mockPublisherRepository.Setup(x => x.GetPublishersForAcademicBookshop()).Returns(new List<string> { "Wolters Kluwer", "SDU" });
            MockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(SingleDiscountedBookOfBasket);
            _mockIntershopServiceInvoker.Setup(x => x.Invoke(It.IsAny<IntershopServiceRequest>())).Returns(new ServiceResponse { HttpStatusCode = HttpStatusCode.OK, Response = "{\"Id\":\"9789027131546\",\"PriceInfo\":{\"RegularPrice\":39.01}}" });

            //Act
            var actual = _target.AddProduct(productId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(OperationStatus.BookPriceNotMatch, actual);
            _mockBookshopBasketRepository.Verify(x => x.UpdateBasketToken(It.IsAny<BookshopBasket>()), Times.Never);
            _mockBookshopBasketRepository.Verify(x => x.UpdateBasketIdentifier(It.IsAny<long>(), It.IsAny<string>()), Times.Never);
            _mockBookshopBasketItemRepository.Verify(x => x.AddBookshopBasketItems(It.IsAny<ICollection<BookshopBasketItem>>()), Times.Never);
            MockSolrSearcher.Verify(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>()), Times.Once);
            _mockIntershopServiceInvoker.Verify(x => x.Invoke(It.Is<IntershopServiceRequest>(y => string.Equals(y.Url, GetIntershopRequestUrl(IntershopServiceEndpoint.CreateAnonymousSession), StringComparison.OrdinalIgnoreCase))), Times.Once);
            _mockIntershopServiceInvoker.Verify(x => x.Invoke(It.Is<IntershopServiceRequest>(y => string.Equals(y.Url, string.Format(CultureInfo.InvariantCulture, GetIntershopRequestUrl(IntershopServiceEndpoint.GetProductInformation), productId), StringComparison.OrdinalIgnoreCase) && string.Equals(WebRequestMethods.Http.Get, y.Method, StringComparison.OrdinalIgnoreCase))), Times.Once);
            _mockIntershopServiceInvoker.Verify(x => x.Invoke(It.IsAny<IntershopServiceRequest>()), Times.Exactly(2));
        }
        
        /// <summary>
        /// Scenario: Test "AddProduct" to add product in an empty when basket is empty and the item which user wants to add is not available at Intershop
        /// Expectation: Result should be match with expected result.
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Intershop")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void AddProductToAnEmptyBasketWhichIsNotExistAtIntershopAfterVerificationTest()
        {
            //Arrange
            _target.UserId = 114907;
            const string productId = "9789027131546";
            _mockBookshopBasketRepository.Setup(x => x.GetBookshopBasket(It.IsAny<int>())).Returns((BookshopBasket)null);
            _mockIntershopServiceInvoker.Setup(x => x.Invoke(It.Is<IntershopServiceRequest>(y => string.Equals(y.Url, GetIntershopRequestUrl(IntershopServiceEndpoint.CreateAnonymousSession), StringComparison.OrdinalIgnoreCase)))).Returns(new ServiceResponse { HttpStatusCode = HttpStatusCode.OK, Response = Common.TestResourceHelper.GetFileData("ABS-CreateAnonymousSession.json") });
            _mockBookshopBasketRepository.Setup(x => x.Add(It.IsAny<BookshopBasket>())).Returns(101);
            _mockBookshopBasketItemRepository.Setup(x => x.AddBookshopBasketItems(It.IsAny<ICollection<BookshopBasketItem>>()));
            _mockPublisherRepository.Setup(x => x.GetPublishersForAcademicBookshop()).Returns(new List<string> { "Wolters Kluwer", "SDU" });
            MockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(SingleDiscountedBookOfBasket);
            _mockIntershopServiceInvoker.Setup(x => x.Invoke(It.Is<IntershopServiceRequest>(y => string.Equals(y.Url, string.Format(CultureInfo.InvariantCulture, GetIntershopRequestUrl(IntershopServiceEndpoint.GetProductInformation), productId), StringComparison.OrdinalIgnoreCase) && string.Equals(WebRequestMethods.Http.Get, y.Method, StringComparison.OrdinalIgnoreCase)))).Returns(new ServiceResponse { HttpStatusCode = HttpStatusCode.OK, Response = "{\"Id\":\"9789027131546\",\"PriceInfo\":{\"RegularPrice\":39.00}}" });
            _mockIntershopServiceInvoker.Setup(x => x.Invoke(It.Is<IntershopServiceRequest>(y => string.Equals(y.Url, GetIntershopRequestUrl(IntershopServiceEndpoint.AddProductToBasket), StringComparison.OrdinalIgnoreCase)))).Returns(new ServiceResponse {HttpStatusCode = HttpStatusCode.NotFound});

            //Act
            var actual = _target.AddProduct(productId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(OperationStatus.BookNotFound, actual);
            _mockBookshopBasketRepository.Verify(x => x.UpdateBasketToken(It.IsAny<BookshopBasket>()), Times.Never);
            _mockBookshopBasketRepository.Verify(x => x.UpdateBasketIdentifier(It.IsAny<long>(), It.IsAny<string>()), Times.Never);
            _mockBookshopBasketItemRepository.Verify(x => x.AddBookshopBasketItems(It.IsAny<ICollection<BookshopBasketItem>>()), Times.Never);
            MockSolrSearcher.Verify(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>()), Times.Once);
            _mockIntershopServiceInvoker.Verify(x => x.Invoke(It.Is<IntershopServiceRequest>(y => string.Equals(y.Url, GetIntershopRequestUrl(IntershopServiceEndpoint.CreateAnonymousSession), StringComparison.OrdinalIgnoreCase))), Times.Once);
            _mockIntershopServiceInvoker.Verify(x => x.Invoke(It.Is<IntershopServiceRequest>(y => string.Equals(y.Url, string.Format(CultureInfo.InvariantCulture, GetIntershopRequestUrl(IntershopServiceEndpoint.GetProductInformation), productId), StringComparison.OrdinalIgnoreCase) && string.Equals(WebRequestMethods.Http.Get, y.Method, StringComparison.OrdinalIgnoreCase))), Times.Once);
            _mockIntershopServiceInvoker.Verify(x => x.Invoke(It.Is<IntershopServiceRequest>(y => string.Equals(y.Url, GetIntershopRequestUrl(IntershopServiceEndpoint.AddProductToBasket), StringComparison.OrdinalIgnoreCase))), Times.Once);
            _mockIntershopServiceInvoker.Verify(x => x.Invoke(It.IsAny<IntershopServiceRequest>()), Times.Exactly(3));
        }

        /// <summary>
        /// Scenario: Test "AddProduct" to add product in an empty when product is not exist in solr.
        /// Expectation: Result should be match with expected result.
        ///</summary>
        [TestMethod]
        public void AddProductWhichDoesNotExistInSolrTest()
        {
            //Arrange
            _target.UserId = 114907;
            _mockPublisherRepository.Setup(x => x.GetPublishersForAcademicBookshop()).Returns(new List<string> { "Wolters Kluwer", "SDU" });
            MockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(new SolrResult{NumberFound = 0, Documents = new List<SolrDocument>()});
            
            //Act
            var actual = _target.AddProduct("9789027131549");

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(OperationStatus.BookNotFound, actual); 
            MockSolrSearcher.Verify(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>()), Times.Once);
            _mockIntershopServiceInvoker.Verify(x => x.Invoke(It.IsAny<IntershopServiceRequest>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test "AddProduct" add product in an empty when basket already have an item and token is not expired.
        /// Expectation: Result should be match with expected result.
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void AddProductToExistingBasketTest()
        {
            //Arrange
            _target.UserId = 114907;
            const string productId = "9789027131546";
            BookshopBasket actualUpdatedBookshopBasket = null;
            BookshopBasketItem actualNewBookshopBasketItem = null;
            BookshopBasketItem actualOldUpdatedBookshopBasketItem = null;
            _mockBookshopBasketRepository.Setup(x => x.GetBookshopBasket(It.IsAny<int>())).Returns(BookshopBasket);
            _mockBookshopBasketRepository.Setup(x => x.Add(It.IsAny<BookshopBasket>())).Returns(101);
            _mockPublisherRepository.Setup(x => x.GetPublishersForAcademicBookshop()).Returns(new List<string> { "Wolters Kluwer", "SDU" });
            MockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(DiscountedBookOfBasket);
            _mockIntershopServiceInvoker.Setup(x => x.Invoke(It.Is<IntershopServiceRequest>(y => string.Equals(y.Url, string.Format(CultureInfo.InvariantCulture, GetIntershopRequestUrl(IntershopServiceEndpoint.GetProductInformation), productId), StringComparison.OrdinalIgnoreCase) && string.Equals(WebRequestMethods.Http.Get, y.Method, StringComparison.OrdinalIgnoreCase)))).Returns(new ServiceResponse { HttpStatusCode = HttpStatusCode.OK, Response = "{\"Id\":\"9789027131546\",\"PriceInfo\":{\"RegularPrice\":97.20}}" });
            _mockIntershopServiceInvoker.Setup(x => x.Invoke(It.Is<IntershopServiceRequest>(y => string.Equals(y.Url, GetIntershopRequestUrl(IntershopServiceEndpoint.AddProductToBasket), StringComparison.OrdinalIgnoreCase)))).Returns(new ServiceResponse { HttpStatusCode = HttpStatusCode.OK, Response = Common.TestResourceHelper.GetFileData("ABS-Basket-TwoProducts.json") });
            _mockBookshopBasketItemRepository.Setup(x => x.GetBookshopBasketItemsCount(101)).Returns(1);
            _mockBookshopBasketItemRepository.Setup(x => x.GetBookshopBasketItems(101)).Returns(new List<BookshopBasketItem>{ BookshopBasketItems.First() });
            _mockBookshopBasketRepository.Setup(x => x.UpdateBasketPaymentMetadata(It.IsAny<BookshopBasket>())).Callback((BookshopBasket bookshopBasket) => { actualUpdatedBookshopBasket = bookshopBasket; });
            _mockBookshopBasketItemRepository.Setup(x => x.AddBookshopBasketItems(It.IsAny<ICollection<BookshopBasketItem>>())).Callback((ICollection<BookshopBasketItem> bookshopBasketItems) => { actualNewBookshopBasketItem = bookshopBasketItems.First(); });
            _mockBookshopBasketItemRepository.Setup(x => x.UpdateBookshopBasketProductInformation(It.IsAny<BookshopBasketItem>())).Callback((BookshopBasketItem bookshopBasketItem) => { actualOldUpdatedBookshopBasketItem = bookshopBasketItem; });

            //Act
            var actual = _target.AddProduct(productId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(OperationStatus.Success, actual);
            Assert.IsNotNull(actualUpdatedBookshopBasket);
            Assert.IsTrue(actualUpdatedBookshopBasket.Discount > 0);
            Assert.IsNotNull(actualNewBookshopBasketItem);
            Assert.IsTrue(actualNewBookshopBasketItem.RegularTotalPrice > actualNewBookshopBasketItem.ActualTotalPrice);
            Assert.IsNotNull(actualOldUpdatedBookshopBasketItem);
            Assert.IsTrue(actualOldUpdatedBookshopBasketItem.RegularTotalPrice > actualOldUpdatedBookshopBasketItem.ActualTotalPrice);
            _mockBookshopBasketRepository.Verify(x => x.UpdateBasketToken(It.IsAny<BookshopBasket>()), Times.Never);
            _mockBookshopBasketRepository.Verify(x => x.UpdateBasketIdentifier(It.IsAny<long>(), It.IsAny<string>()), Times.Never);
            _mockBookshopBasketItemRepository.Verify(x => x.AddBookshopBasketItems(It.IsAny<ICollection<BookshopBasketItem>>()), Times.Once);
            _mockIntershopServiceInvoker.Verify(x => x.Invoke(It.Is<IntershopServiceRequest>(y => string.Equals(y.Url, string.Format(CultureInfo.InvariantCulture, GetIntershopRequestUrl(IntershopServiceEndpoint.GetProductInformation), productId), StringComparison.OrdinalIgnoreCase) && string.Equals(WebRequestMethods.Http.Get, y.Method, StringComparison.OrdinalIgnoreCase))), Times.Once);
            _mockBookshopBasketRepository.Verify(x => x.UpdateBasketPaymentMetadata(It.IsAny<BookshopBasket>()), Times.Once);
            _mockBookshopBasketItemRepository.Verify(x => x.UpdateBookshopBasketProductInformation(It.IsAny<BookshopBasketItem>()), Times.Once);
            _mockIntershopServiceInvoker.Verify(x => x.Invoke(It.IsAny<IntershopServiceRequest>()), Times.Exactly(2));
        }

        /// <summary>
        /// Scenario: Test "AddProduct" add product in an empty when basket already have an item and token is expired.
        /// Expectation: Result should be match with expected result.
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1505:AvoidUnmaintainableCode")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void AddProductToExistingBasketWhenTokenIsExpiredTest()
        {
            //Arrange
            _target.UserId = 114907;
            const string productId = "9789027131546";
            var basketInfo = BookshopBasket;
            basketInfo.ExpiresAt = DateTime.Now.AddHours(-1);
            BookshopBasket actualUpdatedBookshopBasket = null;
            BookshopBasketItem actualNewBookshopBasketItem = null;
            BookshopBasketItem actualOldUpdatedBookshopBasketItem = null;
            _mockBookshopBasketRepository.Setup(x => x.GetBookshopBasket(It.IsAny<int>())).Returns(basketInfo);
            _mockBookshopBasketRepository.Setup(x => x.Add(It.IsAny<BookshopBasket>())).Returns(101);
            _mockIntershopServiceInvoker.Setup(x => x.Invoke(It.Is<IntershopServiceRequest>(y => string.Equals(y.Url, GetIntershopRequestUrl(IntershopServiceEndpoint.CreateAnonymousSession), StringComparison.OrdinalIgnoreCase)))).Returns(new ServiceResponse { HttpStatusCode = HttpStatusCode.OK, Response = Common.TestResourceHelper.GetFileData("ABS-CreateAnonymousSession.json") });
            _mockPublisherRepository.Setup(x => x.GetPublishersForAcademicBookshop()).Returns(new List<string> { "Wolters Kluwer", "SDU" });
            MockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(DiscountedBookOfBasket);
            _mockIntershopServiceInvoker.Setup(x => x.Invoke(It.Is<IntershopServiceRequest>(y => string.Equals(y.Url, string.Format(CultureInfo.InvariantCulture, GetIntershopRequestUrl(IntershopServiceEndpoint.GetProductInformation), productId), StringComparison.OrdinalIgnoreCase) && string.Equals(WebRequestMethods.Http.Get, y.Method, StringComparison.OrdinalIgnoreCase)))).Returns(new ServiceResponse {HttpStatusCode = HttpStatusCode.OK, Response = "{\"Id\":\"9789027131546\",\"PriceInfo\":{\"RegularPrice\":97.20}}" });
            _mockIntershopServiceInvoker.Setup(x => x.Invoke(It.Is<IntershopServiceRequest>(y => string.Equals(y.Url, GetIntershopRequestUrl(IntershopServiceEndpoint.AddProductToBasket), StringComparison.OrdinalIgnoreCase)))).Returns(new ServiceResponse { HttpStatusCode = HttpStatusCode.OK, Response = Common.TestResourceHelper.GetFileData("ABS-Basket-TwoProducts.json") });
            _mockBookshopBasketItemRepository.Setup(x => x.GetBookshopBasketItemsCount(101)).Returns(1);
            _mockBookshopBasketItemRepository.Setup(x => x.GetBookshopBasketItems(101)).Returns(new List<BookshopBasketItem> { BookshopBasketItems.First() });
            _mockBookshopBasketRepository.Setup(x => x.UpdateBasketPaymentMetadata(It.IsAny<BookshopBasket>())).Callback((BookshopBasket bookshopBasket) => { actualUpdatedBookshopBasket = bookshopBasket; });
            _mockBookshopBasketItemRepository.Setup(x => x.AddBookshopBasketItems(It.IsAny<ICollection<BookshopBasketItem>>())).Callback((ICollection<BookshopBasketItem> bookshopBasketItems) => { actualNewBookshopBasketItem = bookshopBasketItems.First(); });
            _mockBookshopBasketItemRepository.Setup(x => x.UpdateBookshopBasketProductInformation(It.IsAny<BookshopBasketItem>())).Callback((BookshopBasketItem bookshopBasketItem) => { actualOldUpdatedBookshopBasketItem = bookshopBasketItem; });

            //Act
            var actual = _target.AddProduct(productId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(OperationStatus.Success, actual);
            Assert.IsNotNull(actualUpdatedBookshopBasket);
            Assert.IsTrue(actualUpdatedBookshopBasket.Discount > 0);
            Assert.IsNotNull(actualNewBookshopBasketItem);
            Assert.IsTrue(actualNewBookshopBasketItem.RegularTotalPrice > actualNewBookshopBasketItem.ActualTotalPrice);
            Assert.IsNotNull(actualOldUpdatedBookshopBasketItem);
            Assert.IsTrue(actualOldUpdatedBookshopBasketItem.RegularTotalPrice > actualOldUpdatedBookshopBasketItem.ActualTotalPrice);
            _mockBookshopBasketRepository.Verify(x => x.UpdateBasketToken(It.IsAny<BookshopBasket>()), Times.Once);
            _mockBookshopBasketRepository.Verify(x => x.UpdateBasketIdentifier(It.IsAny<long>(), It.IsAny<string>()), Times.Once);
            _mockBookshopBasketItemRepository.Verify(x => x.AddBookshopBasketItems(It.IsAny<ICollection<BookshopBasketItem>>()), Times.Once);
            _mockIntershopServiceInvoker.Verify(x => x.Invoke(It.Is<IntershopServiceRequest>(y => string.Equals(y.Url, GetIntershopRequestUrl(IntershopServiceEndpoint.CreateAnonymousSession), StringComparison.OrdinalIgnoreCase))), Times.Once);
            _mockIntershopServiceInvoker.Verify(x => x.Invoke(It.Is<IntershopServiceRequest>(y => string.Equals(y.Url, string.Format(CultureInfo.InvariantCulture, GetIntershopRequestUrl(IntershopServiceEndpoint.GetProductInformation), productId), StringComparison.OrdinalIgnoreCase) && string.Equals(WebRequestMethods.Http.Get, y.Method, StringComparison.OrdinalIgnoreCase))), Times.Once);
            _mockIntershopServiceInvoker.Verify(x => x.Invoke(It.Is<IntershopServiceRequest>(y => string.Equals(y.Url, GetIntershopRequestUrl(IntershopServiceEndpoint.AddProductToBasket), StringComparison.OrdinalIgnoreCase))), Times.Exactly(2));
            MockSolrSearcher.Verify(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>()), Times.Once);
            _mockBookshopBasketRepository.Verify(x => x.UpdateBasketPaymentMetadata(It.IsAny<BookshopBasket>()), Times.Once);
            _mockBookshopBasketItemRepository.Verify(x => x.UpdateBookshopBasketProductInformation(It.IsAny<BookshopBasketItem>()), Times.Once);
            _mockIntershopServiceInvoker.Verify(x => x.Invoke(It.IsAny<IntershopServiceRequest>()), Times.Exactly(4));
        }

        /// <summary>
        /// Scenario: Test "RemoveProduct" remove product when basket already have an item and token is not expired.
        /// Expectation: Result should be match with expected result.
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void RemoveProductFromBasketTest()
        {
            //Assert
            const string productId = "9789027131546";
            _target.UserId = 114907;
            _mockBookshopBasketRepository.Setup(x => x.GetBookshopBasket(It.IsAny<int>())).Returns(BookshopBasket);
            _mockBookshopBasketItemRepository.Setup(x => x.GetBookshopBasketItemsCount(101)).Returns(3);
            _mockIntershopServiceInvoker.Setup(x => x.Invoke(It.Is<IntershopServiceRequest>(y => string.Equals(y.Url, GetIntershopRequestUrl(IntershopServiceEndpoint.GetBasketDetail), StringComparison.OrdinalIgnoreCase)))).Returns(new ServiceResponse { HttpStatusCode = HttpStatusCode.OK, Response = Common.TestResourceHelper.GetFileData("ABS-Basket.json") });
            _mockBookshopBasketItemRepository.Setup(x => x.GetBookshopBasketItems(101)).Returns(BookshopBasketItems);
            _mockIntershopServiceInvoker.Setup(x => x.Invoke(It.Is<IntershopServiceRequest>(y => string.Equals(y.Url, $"{IntershopServiceUrl}{IntershopServiceEndpoint.RemoveProductFromBasket}", StringComparison.OrdinalIgnoreCase)))).Returns(new ServiceResponse { HttpStatusCode = HttpStatusCode.OK, Response = Common.TestResourceHelper.GetFileData("ABS-Basket-After-Remove-Product.json") });
            
            //Act
            var actual = _target.RemoveProduct(productId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(OperationStatus.Success, actual);
            _mockBookshopBasketItemRepository.Verify(x => x.Delete(productId, BookshopBasket.Id), Times.Once);
            _mockIntershopServiceInvoker.Verify(x => x.Invoke(It.Is<IntershopServiceRequest>(y => string.Equals(y.Url, $"{IntershopServiceUrl}{IntershopServiceEndpoint.RemoveProductFromBasket}", StringComparison.OrdinalIgnoreCase))), Times.Once);
            MockSolrSearcher.Verify(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>()), Times.Never);
            _mockIntershopServiceInvoker.Verify(x => x.Invoke(It.IsAny<IntershopServiceRequest>()), Times.Exactly(2));
        }

        /// <summary>
        /// Scenario: Test "RemoveProduct" remove product when basket already have an item and token is not expired but intershop return error.
        /// Expectation: Result should be match with expected result.
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Intershop")]
        [TestMethod]
        public void RemoveProductFromBasketIntershopReturnWithErrorTest()
        {
            //Assert
            const string productId = "9789027131546";
            _target.UserId = 114907;
            _mockBookshopBasketRepository.Setup(x => x.GetBookshopBasket(It.IsAny<int>())).Returns(BookshopBasket);
            _mockBookshopBasketItemRepository.Setup(x => x.GetBookshopBasketItemsCount(101)).Returns(3);
            _mockIntershopServiceInvoker.Setup(x => x.Invoke(It.Is<IntershopServiceRequest>(y => string.Equals(y.Url, GetIntershopRequestUrl(IntershopServiceEndpoint.GetBasketDetail), StringComparison.OrdinalIgnoreCase)))).Returns(new ServiceResponse { HttpStatusCode = HttpStatusCode.OK, Response = Common.TestResourceHelper.GetFileData("ABS-Basket.json") });
            _mockBookshopBasketItemRepository.Setup(x => x.GetBookshopBasketItems(101)).Returns(BookshopBasketItems);
            _mockIntershopServiceInvoker.Setup(x => x.Invoke(It.Is<IntershopServiceRequest>(y => string.Equals(y.Url, $"{IntershopServiceUrl}{IntershopServiceEndpoint.RemoveProductFromBasket}", StringComparison.OrdinalIgnoreCase)))).Returns(new ServiceResponse { HttpStatusCode = HttpStatusCode.BadRequest});
            
            //Act
            var actual = _target.RemoveProduct(productId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(OperationStatus.InvalidRequest, actual);
            _mockBookshopBasketItemRepository.Verify(x => x.Delete(productId, BookshopBasket.Id), Times.Never);
            MockSolrSearcher.Verify(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>()), Times.Never);
            _mockIntershopServiceInvoker.Verify(x => x.Invoke(It.Is<IntershopServiceRequest>(y => string.Equals(y.Url, $"{IntershopServiceUrl}{IntershopServiceEndpoint.RemoveProductFromBasket}", StringComparison.OrdinalIgnoreCase))), Times.Once);
            _mockIntershopServiceInvoker.Verify(x => x.Invoke(It.IsAny<IntershopServiceRequest>()), Times.Exactly(2));
        }

        /// <summary>
        /// Scenario: Test "RemoveProduct" remove product when basket already have an item and token is not expired but product not present at Intershop.
        /// Expectation: Result should be match with expected result.
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Intershop")]
        [TestMethod]
        public void RemoveProductFromBasketWhichNotAvailableAtIntershopTest()
        {
            //Assert
            const string productId = "9789027132628";
            _target.UserId = 114907;
            _mockBookshopBasketRepository.Setup(x => x.GetBookshopBasket(It.IsAny<int>())).Returns(BookshopBasket);
            _mockBookshopBasketItemRepository.Setup(x => x.GetBookshopBasketItemsCount(101)).Returns(3);
            _mockIntershopServiceInvoker.Setup(x => x.Invoke(It.Is<IntershopServiceRequest>(y => string.Equals(y.Url, GetIntershopRequestUrl(IntershopServiceEndpoint.GetBasketDetail), StringComparison.OrdinalIgnoreCase)))).Returns(new ServiceResponse { HttpStatusCode = HttpStatusCode.OK, Response = Common.TestResourceHelper.GetFileData("ABS-Basket.json") });
            var bookshopBasketItem = BookshopBasketItems;
            bookshopBasketItem.Add(new BookshopBasketItem { Id = 3, BookshopBasketId = 101, ProductId = "9789027132628", ProductName = "Vrijwillige of willekeurige sanering van (bedrijfs)terreinen? - druk: 1 - 1990", Publisher = "Wolters Kluwer", Authors = "Luigies, H.H., Graeff de, J.J.", RegularPrice = 10m, ActualPrice = 10m, RegularTotalPrice = 9m, ActualTotalPrice = 9m, TaxPercentage = 9m, Quantity = 1 });
            _mockBookshopBasketItemRepository.Setup(x => x.GetBookshopBasketItems(101)).Returns(bookshopBasketItem);
            

            //Act
            var actual = _target.RemoveProduct(productId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(OperationStatus.Success, actual);
            _mockBookshopBasketItemRepository.Verify(x => x.Delete(productId, BookshopBasket.Id), Times.Once);
            _mockIntershopServiceInvoker.Verify(x => x.Invoke(It.Is<IntershopServiceRequest>(y => string.Equals(y.Url, $"{IntershopServiceUrl}{IntershopServiceEndpoint.RemoveProductFromBasket}", StringComparison.OrdinalIgnoreCase))), Times.Never);
            MockSolrSearcher.Verify(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>()), Times.Never);
            _mockIntershopServiceInvoker.Verify(x => x.Invoke(It.IsAny<IntershopServiceRequest>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test "RemoveProduct" remove product when requested product not exist in basket and token is not expired.
        /// Expectation: Result should be match with expected result.
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void RemoveProductFromBasketWhenProductNotExistInBasketTest()
        {
            //Arrange
            const string productId = "NPTCABSRT-12";
            _target.UserId = 114907;
            _mockBookshopBasketRepository.Setup(x => x.GetBookshopBasket(It.IsAny<int>())).Returns(BookshopBasket);
            _mockBookshopBasketItemRepository.Setup(x => x.GetBookshopBasketItemsCount(101)).Returns(3);
            _mockIntershopServiceInvoker.Setup(x => x.Invoke(It.Is<IntershopServiceRequest>(y => string.Equals(y.Url, GetIntershopRequestUrl(IntershopServiceEndpoint.GetBasketDetail), StringComparison.OrdinalIgnoreCase)))).Returns(new ServiceResponse { HttpStatusCode = HttpStatusCode.OK, Response = Common.TestResourceHelper.GetFileData("ABS-Basket.json") });
            _mockBookshopBasketItemRepository.Setup(x => x.GetBookshopBasketItems(101)).Returns(BookshopBasketItems);

            //Act
            var actual = _target.RemoveProduct(productId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(OperationStatus.BookNotFound, actual);
            _mockBookshopBasketItemRepository.Verify(x => x.Delete(productId, BookshopBasket.Id), Times.Never);
            MockSolrSearcher.Verify(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>()), Times.Never);
            _mockIntershopServiceInvoker.Verify(x => x.Invoke(It.Is<IntershopServiceRequest>(y => string.Equals(y.Url, $"{IntershopServiceUrl}{IntershopServiceEndpoint.RemoveProductFromBasket}", StringComparison.OrdinalIgnoreCase))), Times.Never);
            _mockIntershopServiceInvoker.Verify(x => x.Invoke(It.IsAny<IntershopServiceRequest>()), Times.Once);
        }
        
        /// <summary>
        /// Scenario: Test "GetBanks" get banks list when token is not expired.
        /// Expectation: Result should be match with expected result.
        ///</summary>
        [TestMethod]
        public void GetBanksTest()
        {
            //Arrange
            _target.UserId = 114907;
            _mockBookshopBasketRepository.Setup(x => x.GetBookshopBasket(It.IsAny<int>())).Returns(BookshopBasket);
            _mockBookshopBasketItemRepository.Setup(x => x.GetBookshopBasketItemsCount(101)).Returns(3);
            _mockIntershopServiceInvoker.Setup(x => x.Invoke(It.Is<IntershopServiceRequest>(y => string.Equals(y.Url, $"{IntershopServiceUrl}{IntershopServiceEndpoint.GetPaymentMethods}", StringComparison.OrdinalIgnoreCase)))).Returns(new ServiceResponse { HttpStatusCode = HttpStatusCode.OK, Response = Common.TestResourceHelper.GetFileData("ABS-Payment-Options.json") });

            //Act
            var actual = _target.GetBanks();

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(10, actual.Count);
            _mockIntershopServiceInvoker.Verify(x => x.Invoke(It.IsAny<IntershopServiceRequest>()), Times.Once);

        }

        /// <summary>
        /// Scenario: Test "PayOrder" method for the user basket.
        /// Expectation: Result should be match with expected result.
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void PayOrderTest()
        {
            //Arrange
            BookshopOrder actualBookshopOrder = null;
            var actualBookshopOrderItems = new List<BookshopOrderItem>();
            _target.UserId = 114907;
            var actualOrderTrackingId = string.Empty;
            const string bankCode = "INGBNL2A";
            const string expectedRedirectUrl = "https://testcheckout.buckaroo.nl/html/redirect.ashx?r=27C0B16AB0F648A5A23DA686E85F9631";
            _mockBookshopBasketRepository.Setup(x => x.GetBookshopBasket(It.IsAny<int>())).Returns(BookshopBasket);
            _mockBookshopBasketItemRepository.Setup(x => x.GetBookshopBasketItemsCount(101)).Returns(3);
            _mockBookshopBasketItemRepository.Setup(x => x.GetBookshopBasketItems(101)).Returns(BookshopBasketItems);
            _mockIntershopServiceInvoker.Setup(x => x.Invoke(It.Is<IntershopServiceRequest>(y => string.Equals(y.Url, $"{IntershopServiceUrl}{IntershopServiceEndpoint.GetPaymentMethods}", StringComparison.OrdinalIgnoreCase)))).Returns(new ServiceResponse { HttpStatusCode = HttpStatusCode.OK, Response = Common.TestResourceHelper.GetFileData("ABS-Payment-Options.json") });
            _mockIntershopServiceInvoker.Setup(x => x.Invoke(It.Is<IntershopServiceRequest>(y => string.Equals(y.Url, $"{IntershopServiceUrl}{IntershopServiceEndpoint.SetPaymentMethod}", StringComparison.OrdinalIgnoreCase)))).Returns(new ServiceResponse { HttpStatusCode = HttpStatusCode.OK, Response = Common.TestResourceHelper.GetFileData("ABS-SetPaymentResponse.json") });
            _mockIntershopServiceInvoker.Setup(x => x.Invoke(It.Is<IntershopServiceRequest>(y => string.Equals(y.Url, $"{IntershopServiceUrl}{IntershopServiceEndpoint.UpdateOrderAddress}", StringComparison.OrdinalIgnoreCase) && string.Equals(WebRequestMethods.Http.Put, y.Method, StringComparison.OrdinalIgnoreCase)))).Returns(new ServiceResponse { HttpStatusCode = HttpStatusCode.NoContent});
            _mockIntershopServiceInvoker.Setup(x => x.Invoke(It.Is<IntershopServiceRequest>(y => string.Equals(y.Url, $"{IntershopServiceUrl}{IntershopServiceEndpoint.SubmitOrder}", StringComparison.OrdinalIgnoreCase)))).Returns(new ServiceResponse { HttpStatusCode = HttpStatusCode.OK, Response = Common.TestResourceHelper.GetFileData("ABS-SubmitOrderResponse.json") });
            _mockBookshopOrderRepository.Setup(x => x.Add(It.IsAny<BookshopOrder>())).Callback((BookshopOrder bookshopOrder) => { actualBookshopOrder = bookshopOrder; }).Returns(1001);
            _mockBookshopOrderItemRepository.Setup(x => x.Add(It.IsAny<ICollection<BookshopOrderItem>>())).Callback((ICollection<BookshopOrderItem> bookshopOrderItems) => { actualBookshopOrderItems.AddRange(bookshopOrderItems); });
            _mockBookshopPaymentCallbackTrackerRepository.Setup(x => x.Add(It.IsAny<BookshopPaymentCallbackTracker>())).Callback((BookshopPaymentCallbackTracker bookshopPaymentCallbackTracker) => { actualOrderTrackingId = bookshopPaymentCallbackTracker.TrackId; });
            _mockIntershopServiceInvoker.Setup(x => x.Invoke(It.Is<IntershopServiceRequest>(y => string.Equals(y.Url, $"{IntershopServiceUrl}{IntershopServiceEndpoint.InitializePayment}", StringComparison.OrdinalIgnoreCase)))).Returns(new ServiceResponse { HttpStatusCode = HttpStatusCode.OK, Response = Common.TestResourceHelper.GetFileData("ABS-InitializePaymentResponse.json") });
            _mockAppUserRepository.Setup(x => x.GetAffiliationTypeOfUser(It.IsAny<int>())).Returns(UserAffiliationData);

            //Act
            var actual = _target.PayOrder(bankCode);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(OperationStatus.Success, actual.Status);
            Assert.AreEqual(1001, actual.BookshopOrderId);
            Assert.AreEqual(expectedRedirectUrl, actual.ProviderRedirectUrl);
            Assert.IsNotNull(actualBookshopOrder);
            Assert.AreEqual(BookshopOrderType.IntershopOrder, actualBookshopOrder.OrderType);
            Assert.IsNotNull(actualBookshopOrderItems);
            Assert.IsTrue(actualBookshopOrderItems.Count == 3);
            Assert.IsTrue(!string.IsNullOrWhiteSpace(actualOrderTrackingId));
            _mockIntershopServiceInvoker.Verify(x => x.Invoke(It.IsAny<IntershopServiceRequest>()), Times.Exactly(5));
        }

        /// <summary>
        /// Scenario: Test "PayOrder" method for the user basket but getting error while submitting product.
        /// Expectation: Result should be match with expected result.
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void PayOrderErrorWhileSubmittingOrderTest()
        {
            //Arrange
            _target.UserId = 114907;
            const string bankCode = "INGBNL2A";
            _mockBookshopBasketRepository.Setup(x => x.GetBookshopBasket(It.IsAny<int>())).Returns(BookshopBasket);
            _mockBookshopBasketItemRepository.Setup(x => x.GetBookshopBasketItemsCount(101)).Returns(3);
            _mockBookshopBasketItemRepository.Setup(x => x.GetBookshopBasketItems(101)).Returns(BookshopBasketItems);
            _mockIntershopServiceInvoker.Setup(x => x.Invoke(It.Is<IntershopServiceRequest>(y => string.Equals(y.Url, $"{IntershopServiceUrl}{IntershopServiceEndpoint.GetPaymentMethods}", StringComparison.OrdinalIgnoreCase)))).Returns(new ServiceResponse { HttpStatusCode = HttpStatusCode.OK, Response = Common.TestResourceHelper.GetFileData("ABS-Payment-Options.json") });
            _mockIntershopServiceInvoker.Setup(x => x.Invoke(It.Is<IntershopServiceRequest>(y => string.Equals(y.Url, $"{IntershopServiceUrl}{IntershopServiceEndpoint.SetPaymentMethod}", StringComparison.OrdinalIgnoreCase)))).Returns(new ServiceResponse { HttpStatusCode = HttpStatusCode.OK, Response = Common.TestResourceHelper.GetFileData("ABS-SetPaymentResponse.json") });
            _mockIntershopServiceInvoker.Setup(x => x.Invoke(It.Is<IntershopServiceRequest>(y => string.Equals(y.Url, $"{IntershopServiceUrl}{IntershopServiceEndpoint.UpdateOrderAddress}", StringComparison.OrdinalIgnoreCase) && string.Equals(WebRequestMethods.Http.Put, y.Method, StringComparison.OrdinalIgnoreCase)))).Returns(new ServiceResponse { HttpStatusCode = HttpStatusCode.NoContent });
            _mockIntershopServiceInvoker.Setup(x => x.Invoke(It.Is<IntershopServiceRequest>(y => string.Equals(y.Url, $"{IntershopServiceUrl}{IntershopServiceEndpoint.SubmitOrder}", StringComparison.OrdinalIgnoreCase)))).Returns(new ServiceResponse { HttpStatusCode = HttpStatusCode.BadGateway });
            
            //Act
            var actual = _target.PayOrder(bankCode);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(OperationStatus.InvalidResponse, actual.Status);
            Assert.AreEqual(0, actual.BookshopOrderId);
            Assert.IsNull(actual.ProviderRedirectUrl);
            _mockBookshopOrderRepository.Verify(x => x.Add(It.IsAny<BookshopOrder>()), Times.Never);
            _mockBookshopOrderItemRepository.Verify(x => x.Add(It.IsAny<ICollection<BookshopOrderItem>>()), Times.Never);
            _mockBookshopPaymentCallbackTrackerRepository.Verify(x => x.Add(It.IsAny<BookshopPaymentCallbackTracker>()), Times.Never);
            _mockIntershopServiceInvoker.Verify(x => x.Invoke(It.IsAny<IntershopServiceRequest>()), Times.Exactly(4));
        }

        /// <summary>
        /// Scenario: Test "PayOrder" method for the user basket but getting error while initialize payment.
        /// Expectation: Result should be match with expected result.
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void PayOrderErrorWhileInitializePaymentTest()
        {
            //Arrange
            BookshopOrder actualBookshopOrder = null;
            var actualBookshopOrderItems = new List<BookshopOrderItem>();
            _target.UserId = 114907;
            var actualOrderTrackingId = string.Empty;
            const string bankCode = "INGBNL2A";
            _mockBookshopBasketRepository.Setup(x => x.GetBookshopBasket(It.IsAny<int>())).Returns(BookshopBasket);
            _mockBookshopBasketItemRepository.Setup(x => x.GetBookshopBasketItemsCount(101)).Returns(3);
            _mockBookshopBasketItemRepository.Setup(x => x.GetBookshopBasketItems(101)).Returns(BookshopBasketItems);
            _mockIntershopServiceInvoker.Setup(x => x.Invoke(It.Is<IntershopServiceRequest>(y => string.Equals(y.Url, $"{IntershopServiceUrl}{IntershopServiceEndpoint.GetPaymentMethods}", StringComparison.OrdinalIgnoreCase)))).Returns(new ServiceResponse { HttpStatusCode = HttpStatusCode.OK, Response = Common.TestResourceHelper.GetFileData("ABS-Payment-Options.json") });
            _mockIntershopServiceInvoker.Setup(x => x.Invoke(It.Is<IntershopServiceRequest>(y => string.Equals(y.Url, $"{IntershopServiceUrl}{IntershopServiceEndpoint.SetPaymentMethod}", StringComparison.OrdinalIgnoreCase)))).Returns(new ServiceResponse { HttpStatusCode = HttpStatusCode.OK, Response = Common.TestResourceHelper.GetFileData("ABS-SetPaymentResponse.json") });
            _mockIntershopServiceInvoker.Setup(x => x.Invoke(It.Is<IntershopServiceRequest>(y => string.Equals(y.Url, $"{IntershopServiceUrl}{IntershopServiceEndpoint.UpdateOrderAddress}", StringComparison.OrdinalIgnoreCase) && string.Equals(WebRequestMethods.Http.Put, y.Method, StringComparison.OrdinalIgnoreCase)))).Returns(new ServiceResponse { HttpStatusCode = HttpStatusCode.NoContent });
            _mockIntershopServiceInvoker.Setup(x => x.Invoke(It.Is<IntershopServiceRequest>(y => string.Equals(y.Url, $"{IntershopServiceUrl}{IntershopServiceEndpoint.SubmitOrder}", StringComparison.OrdinalIgnoreCase)))).Returns(new ServiceResponse { HttpStatusCode = HttpStatusCode.OK, Response = Common.TestResourceHelper.GetFileData("ABS-SubmitOrderResponse.json") });
            _mockBookshopOrderRepository.Setup(x => x.Add(It.IsAny<BookshopOrder>())).Callback((BookshopOrder bookshopOrder) => { actualBookshopOrder = bookshopOrder; }).Returns(1001);
            _mockBookshopOrderItemRepository.Setup(x => x.Add(It.IsAny<ICollection<BookshopOrderItem>>())).Callback((ICollection<BookshopOrderItem> bookshopOrderItems) => { actualBookshopOrderItems.AddRange(bookshopOrderItems); });
            _mockBookshopPaymentCallbackTrackerRepository.Setup(x => x.Add(It.IsAny<BookshopPaymentCallbackTracker>())).Callback((BookshopPaymentCallbackTracker bookshopPaymentCallbackTracker) => { actualOrderTrackingId = bookshopPaymentCallbackTracker.TrackId; });
            _mockIntershopServiceInvoker.Setup(x => x.Invoke(It.Is<IntershopServiceRequest>(y => string.Equals(y.Url, $"{IntershopServiceUrl}{IntershopServiceEndpoint.InitializePayment}", StringComparison.OrdinalIgnoreCase)))).Returns(new ServiceResponse {HttpStatusCode = HttpStatusCode.InternalServerError});

            //Act
            var actual = _target.PayOrder(bankCode);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(OperationStatus.ServiceNotAvailable, actual.Status);
            Assert.AreEqual(0, actual.BookshopOrderId);
            Assert.IsNull(actual.ProviderRedirectUrl);
            Assert.IsNotNull(actualBookshopOrder);
            Assert.IsNotNull(actualBookshopOrderItems);
            Assert.AreEqual(BookshopOrderType.IntershopOrder, actualBookshopOrder.OrderType);
            Assert.IsTrue(actualBookshopOrderItems.Count == 3);
            Assert.IsTrue(!string.IsNullOrWhiteSpace(actualOrderTrackingId));
            _mockIntershopServiceInvoker.Verify(x => x.Invoke(It.IsAny<IntershopServiceRequest>()), Times.Exactly(5));
        }

        /// <summary>
        /// Scenario: Test "PayOrder" method for the user basket getting error while setup payments.
        /// Expectation: Result should be match with expected result.
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void PayOrderGotErrorWhileSetPaymentTest()
        {
            //Arrange
            _target.UserId = 114907;
            const string bankCode = "INGBNL2A";
            _mockBookshopBasketRepository.Setup(x => x.GetBookshopBasket(It.IsAny<int>())).Returns(BookshopBasket);
            _mockBookshopBasketItemRepository.Setup(x => x.GetBookshopBasketItemsCount(101)).Returns(3);
            _mockBookshopBasketItemRepository.Setup(x => x.GetBookshopBasketItems(101)).Returns(BookshopBasketItems);
            _mockIntershopServiceInvoker.Setup(x => x.Invoke(It.Is<IntershopServiceRequest>(y => string.Equals(y.Url, $"{IntershopServiceUrl}{IntershopServiceEndpoint.GetPaymentMethods}", StringComparison.OrdinalIgnoreCase)))).Returns(new ServiceResponse { HttpStatusCode = HttpStatusCode.OK, Response = Common.TestResourceHelper.GetFileData("ABS-Payment-Options.json") });
            _mockIntershopServiceInvoker.Setup(x => x.Invoke(It.Is<IntershopServiceRequest>(y => string.Equals(y.Url, $"{IntershopServiceUrl}{IntershopServiceEndpoint.SetPaymentMethod}", StringComparison.OrdinalIgnoreCase)))).Returns(new ServiceResponse {HttpStatusCode = HttpStatusCode.InternalServerError});
            
            //Act
            var actual = _target.PayOrder(bankCode);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(OperationStatus.ServiceNotAvailable, actual.Status);
            _mockIntershopServiceInvoker.Verify(x => x.Invoke(It.Is<IntershopServiceRequest>(y => string.Equals(y.Url, $"{IntershopServiceUrl}{IntershopServiceEndpoint.SubmitOrder}", StringComparison.OrdinalIgnoreCase))), Times.Never);
            _mockBookshopOrderRepository.Verify(x => x.Add(It.IsAny<BookshopOrder>()), Times.Never);
            _mockBookshopOrderItemRepository.Verify(x => x.Add(It.IsAny<ICollection<BookshopOrderItem>>()), Times.Never);
            _mockIntershopServiceInvoker.Verify(x => x.Invoke(It.Is<IntershopServiceRequest>(y => string.Equals(y.Url, $"{IntershopServiceUrl}{IntershopServiceEndpoint.InitializePayment}", StringComparison.OrdinalIgnoreCase))), Times.Never);
            _mockIntershopServiceInvoker.Verify(x => x.Invoke(It.Is<IntershopServiceRequest>(y => string.Equals(y.Url, $"{IntershopServiceUrl}{IntershopServiceEndpoint.UpdateOrderAddress}", StringComparison.OrdinalIgnoreCase) && string.Equals(WebRequestMethods.Http.Put, y.Method, StringComparison.OrdinalIgnoreCase))), Times.Never);
            _mockBookshopPaymentCallbackTrackerRepository.Verify(x => x.Add(It.IsAny<BookshopPaymentCallbackTracker>()), Times.Never);
            _mockIntershopServiceInvoker.Verify(x => x.Invoke(It.IsAny<IntershopServiceRequest>()), Times.Exactly(2));
        }

        /// <summary>
        /// Scenario: Test "PayOrder" method for the user basket getting error while setup order address.
        /// Expectation: Result should be match with expected result.
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void PayOrderGotErrorWhileSetupOrderAddressTest()
        {
            //Arrange
            _target.UserId = 114907;
            const string bankCode = "INGBNL2A";
            _mockBookshopBasketRepository.Setup(x => x.GetBookshopBasket(It.IsAny<int>())).Returns(BookshopBasket);
            _mockBookshopBasketItemRepository.Setup(x => x.GetBookshopBasketItemsCount(101)).Returns(3);
            _mockBookshopBasketItemRepository.Setup(x => x.GetBookshopBasketItems(101)).Returns(BookshopBasketItems);
            _mockIntershopServiceInvoker.Setup(x => x.Invoke(It.Is<IntershopServiceRequest>(y => string.Equals(y.Url, $"{IntershopServiceUrl}{IntershopServiceEndpoint.GetPaymentMethods}", StringComparison.OrdinalIgnoreCase)))).Returns(new ServiceResponse { HttpStatusCode = HttpStatusCode.OK, Response = Common.TestResourceHelper.GetFileData("ABS-Payment-Options.json") });
            _mockIntershopServiceInvoker.Setup(x => x.Invoke(It.Is<IntershopServiceRequest>(y => string.Equals(y.Url, $"{IntershopServiceUrl}{IntershopServiceEndpoint.SetPaymentMethod}", StringComparison.OrdinalIgnoreCase)))).Returns(new ServiceResponse { HttpStatusCode = HttpStatusCode.OK, Response = Common.TestResourceHelper.GetFileData("ABS-SetPaymentResponse.json") });
            _mockIntershopServiceInvoker.Setup(x => x.Invoke(It.Is<IntershopServiceRequest>(y => string.Equals(y.Url, $"{IntershopServiceUrl}{IntershopServiceEndpoint.UpdateOrderAddress}", StringComparison.OrdinalIgnoreCase) && string.Equals(WebRequestMethods.Http.Put, y.Method, StringComparison.OrdinalIgnoreCase)))).Returns(new ServiceResponse { HttpStatusCode = HttpStatusCode.ServiceUnavailable });
            
            //Act
            var actual = _target.PayOrder(bankCode);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(OperationStatus.OrderAddressNotSet, actual.Status);
            _mockIntershopServiceInvoker.Verify(x => x.Invoke(It.Is<IntershopServiceRequest>(y => string.Equals(y.Url, $"{IntershopServiceUrl}{IntershopServiceEndpoint.SubmitOrder}", StringComparison.OrdinalIgnoreCase))), Times.Never);
            _mockBookshopOrderRepository.Verify(x => x.Add(It.IsAny<BookshopOrder>()), Times.Never);
            _mockBookshopOrderItemRepository.Verify(x => x.Add(It.IsAny<ICollection<BookshopOrderItem>>()), Times.Never);
            _mockIntershopServiceInvoker.Verify(x => x.Invoke(It.Is<IntershopServiceRequest>(y => string.Equals(y.Url, $"{IntershopServiceUrl}{IntershopServiceEndpoint.InitializePayment}", StringComparison.OrdinalIgnoreCase))), Times.Never);
            _mockBookshopPaymentCallbackTrackerRepository.Verify(x => x.Add(It.IsAny<BookshopPaymentCallbackTracker>()), Times.Never);
            _mockIntershopServiceInvoker.Verify(x => x.Invoke(It.IsAny<IntershopServiceRequest>()), Times.Exactly(3));
        }

        /// <summary>
        /// Scenario: Test "GetOrdersInformation" method to get status of bookshop orders.
        /// Expectation: Result should be match with expected result.
        ///</summary>
        [TestMethod]
        public void GetOrdersInformationTest()
        {
            //Arrange
            var request = new List<string> {"7r1_AAABu34AAAGAw_5i9fsf", "ajV_AAABVPIAAAGACR9jctuf", "cYR_AAAB1n0AAAGAizBjcttx", "dH9_AAABwyQAAAGB7L1WphmF", "Nml_AAABl.kAAAGAU4kIlO.m", "8vJ_AAABo6kAAAGB_TMWWV0l" };
            _mockIntershopServiceInvoker.SetupSequence(x => x.Invoke(It.IsAny<IntershopServiceRequest>())).Returns(new ServiceResponse { HttpStatusCode = HttpStatusCode.OK, Response = Common.TestResourceHelper.GetFileData("ABS-OrderStatusResponse.json") }).Returns(new ServiceResponse{HttpStatusCode = HttpStatusCode.OK, Response = "{\"odata.metadata\": \"https://qa-wkli-osa-r53.wkgposvc.cloud/Ecommerce.svc/$metadata#Orders&$select=Id,OrderStatus\",\"value\": []}" });

            //Act
            var actual = _target.GetOrdersInformation(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(OperationStatus.Success, actual.ResponseStatus);
            Assert.AreEqual(4, actual.Orders.Count);
            Assert.IsFalse(actual.Orders.Any(x => string.Equals("8vJ_AAABo6kAAAGB_TMWWV0l", x.IntershopOrderId, StringComparison.OrdinalIgnoreCase)));
            CollectionAssert.AreEqual(new[]{ "ajV_AAABVPIAAAGACR9jctuf", "cYR_AAAB1n0AAAGAizBjcttx", "dH9_AAABwyQAAAGB7L1WphmF", "Nml_AAABl.kAAAGAU4kIlO.m" }, actual.Orders.Select(x => x.IntershopOrderId).ToArray());
            _mockIntershopServiceInvoker.Verify(x => x.Invoke(It.IsAny<IntershopServiceRequest>()), Times.Exactly(2));
        }

        /// <summary>
        /// Scenario: Test "GetOrdersInformation" method to get status of bookshop orders but service return with bad request.
        /// Expectation: Result should be match with expected result.
        ///</summary>
        [TestMethod]
        public void GetOrdersInformationWithBadRequestTest()
        {
            //Arrange
            var request = new List<string> { "7r1_AAABu34AAAGAw_5i9fsf", "ajV_AAABVPIAAAGACR9jctuf", "cYR_AAAB1n0AAAGAizBjcttx", "dH9_AAABwyQAAAGB7L1WphmF", "Nml_AAABl.kAAAGAU4kIlO.m", "8vJ_AAABo6kAAAGB_TMWWV0l" };
            _mockIntershopServiceInvoker.Setup(x => x.Invoke(It.IsAny<IntershopServiceRequest>())).Returns(new ServiceResponse {HttpStatusCode = HttpStatusCode.BadRequest});

            //Act
            var actual = _target.GetOrdersInformation(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(OperationStatus.InvalidRequest, actual.ResponseStatus);
            Assert.AreEqual(0, actual.Orders.Count);
            _mockIntershopServiceInvoker.Verify(x => x.Invoke(It.IsAny<IntershopServiceRequest>()), Times.Exactly(1));
        }

        #endregion

        #region Test data

        /// <summary>
        /// Gets the bookshop basket.
        /// </summary>
        /// <value>
        /// The bookshop basket.
        /// </value>
        public static BookshopBasket BookshopBasket => new BookshopBasket { Id = 101, UserId = 114907, IntershopBasketId = "OWh_AAABpRsAAAF_P30IUuTy", ExpiresAt = DateTime.Now.AddHours(5), Token = "encryption0@PBEWithMD5AndTripleDES:KxfJn71Y1xE=|oMyWyKcbm4NonQWjuLn1mL9l2h5P0RUb5nWvlb+t24A6TyLdFAolWg==|s4ea55ee37c844996", Tax = 17.4m, Discount = 3.9m, OrderTotal = 210.71m, OrderCurrency = "€" };

        /// <summary>
        /// Gets the bookshop basket items.
        /// </summary>
        /// <value>
        /// The bookshop basket items.
        /// </value>
        private static ICollection<BookshopBasketItem> BookshopBasketItems => new List<BookshopBasketItem>
        {
            new BookshopBasketItem {Id = 1, BookshopBasketId = 101, DocumentId = "8178369", ProductId = "9789027131423", ProductName = "Tuchtrechtspraak voor advocaten - druk: 1 - 1990", Publisher = "Wolters Kluwer", Authors = "Mols, G.P.M.F., Malherbe, V.", RegularPrice = 57.34m, ActualPrice = 57.34m, RegularTotalPrice = 62.5m, ActualTotalPrice = 62.5m, TaxPercentage = 9m, Quantity = 1},
            new BookshopBasketItem {Id = 2, BookshopBasketId = 101, DocumentId = "8178371", ProductId = "9789027131843", ProductName = "Wettelijke limitering van aansprakelijkheid - druk: 1 - 1990", Publisher = "Wolters Kluwer", Authors = "Vries de, F.J.", RegularPrice = 100.87m, ActualPrice = 100.87m, RegularTotalPrice = 109.95m, ActualTotalPrice = 109.95m, TaxPercentage = 9m, Quantity = 1},
            new BookshopBasketItem {Id = 3, BookshopBasketId = 101, DocumentId = "8178372", ProductId = "9789027131546", ProductName = "Vertegenwoordiging van privaatrechtelijke organisatievormen - druk: 1 - 1990", Publisher = "Wolters Kluwer", Authors = "Baggerman, L., Mulder, S.J.A.", RegularPrice = 39m, ActualPrice = 35.1m, RegularTotalPrice = 42.51m, ActualTotalPrice = 38.26m, TaxPercentage = 9m, Quantity = 1}
        };
        
        /// <summary>
        /// Gets all basket books with price change.
        /// </summary>
        /// <value>
        /// All basket books with price change.
        /// </value>
        private static SolrResult AllBasketBooksWithPriceChange => new SolrResult
        {
            NumberFound = 3,
            Documents = new List<SolrDocument>
            {
                new SolrDocument
                {
                    Fields = new List<DocumentField>
                    {
                        new DocumentField(SearchIndex.Id, "8178369"),
                        new DocumentField(SearchIndex.PrimaryTitle, "Tuchtrechtspraak voor advocaten - druk: 1 - 1990"),
                        new DocumentField(SearchIndex.Publisher, "Wolters Kluwer"),
                        new DocumentField(SearchIndex.Authors, new[] {"Mols, G.P.M.F.", "Malherbe, V."}),
                        new DocumentField(SearchIndex.IsbnIssn, "9789027131423"),
                        new DocumentField(SearchIndex.BookPrice, 60.34f)
                    }
                },
                new SolrDocument
                {
                    Fields = new List<DocumentField>
                    {
                        new DocumentField(SearchIndex.Id, "8178371"),
                        new DocumentField(SearchIndex.PrimaryTitle, "Wettelijke limitering van aansprakelijkheid - druk: 1 - 1990"),
                        new DocumentField(SearchIndex.Publisher, "Wolters Kluwer"),
                        new DocumentField(SearchIndex.Authors, new[] {"Vries de, F.J."}),
                        new DocumentField(SearchIndex.IsbnIssn, "9789027131843"),
                        new DocumentField(SearchIndex.BookPrice, 100.87f)
                    }
                },
                new SolrDocument
                {
                    Fields = new List<DocumentField>
                    {
                        new DocumentField(SearchIndex.Id, "8178372"),
                        new DocumentField(SearchIndex.PrimaryTitle, "Vertegenwoordiging van privaatrechtelijke organisatievormen - druk: 1 - 1990"),
                        new DocumentField(SearchIndex.Publisher, "Wolters Kluwer"),
                        new DocumentField(SearchIndex.Authors, new[] {"Baggerman, L.", "Mulder, S.J.A."}),
                        new DocumentField(SearchIndex.IsbnIssn, "9789027131546"),
                        new DocumentField(SearchIndex.BookPrice, 39f)
                    }
                }
            }
        };

        /// <summary>
        /// Gets the single discounted book of basket.
        /// </summary>
        /// <value>
        /// The single discounted book of basket.
        /// </value>
        private static SolrResult SingleDiscountedBookOfBasket => new SolrResult
        {
            NumberFound = 1,
            Documents = new List<SolrDocument>
            {
                new SolrDocument
                {
                    Fields = new List<DocumentField>
                    {
                        new DocumentField(SearchIndex.Id, "8178372"),
                        new DocumentField(SearchIndex.PrimaryTitle, "Vertegenwoordiging van privaatrechtelijke organisatievormen - druk: 1 - 1990"),
                        new DocumentField(SearchIndex.Publisher, "Wolters Kluwer"),
                        new DocumentField(SearchIndex.Authors, new[] {"Baggerman, L.", "Mulder, S.J.A."}),
                        new DocumentField(SearchIndex.IsbnIssn, "9789027131546"),
                        new DocumentField(SearchIndex.BookPrice, 39f)
                    }
                }
            }
        };

        /// <summary>
        /// Gets the two books of basket.
        /// </summary>
        /// <value>
        /// The two books of basket.
        /// </value>
        private static SolrResult TwoBooksOfBasket => new SolrResult
        {
            NumberFound = 2,
            Documents = new List<SolrDocument>
            {
                new SolrDocument
                {
                    Fields = new List<DocumentField>
                    {
                        new DocumentField(SearchIndex.Id, "8178369"),
                        new DocumentField(SearchIndex.PrimaryTitle, "Tuchtrechtspraak voor advocaten - druk: 1 - 1990"),
                        new DocumentField(SearchIndex.Publisher, "Wolters Kluwer"),
                        new DocumentField(SearchIndex.Authors, new[] {"Mols, G.P.M.F.", "Malherbe, V."}),
                        new DocumentField(SearchIndex.IsbnIssn, "9789027131423"),
                        new DocumentField(SearchIndex.DocumentVisibility, new[]{DocumentVisibility.Source}),
                        new DocumentField(SearchIndex.BookPrice, 57.34f)
                    }
                },
                new SolrDocument
                {
                    Fields = new List<DocumentField>
                    {
                        new DocumentField(SearchIndex.Id, "8178372"),
                        new DocumentField(SearchIndex.PrimaryTitle, "Vertegenwoordiging van privaatrechtelijke organisatievormen - druk: 1 - 1990"),
                        new DocumentField(SearchIndex.Publisher, "Wolters Kluwer"),
                        new DocumentField(SearchIndex.Authors, new[] {"Baggerman, L.", "Mulder, S.J.A."}),
                        new DocumentField(SearchIndex.IsbnIssn, "9789027131546"),
                        new DocumentField(SearchIndex.BookPrice, 39f)
                    }
                }
            }
        };

        /// <summary>
        /// Gets the intershop request URL.
        /// </summary>
        /// <param name="endpoint">The endpoint.</param>
        /// <returns>Return intershop request url</returns>
        private static string GetIntershopRequestUrl(string endpoint)
        {
            return $"{IntershopServiceUrl}{endpoint}";
        }

        /// <summary>
        /// Gets the discounted book of basket.
        /// </summary>
        /// <value>
        /// The discounted book of basket.
        /// </value>
        private static SolrResult DiscountedBookOfBasket => new SolrResult
        {
            NumberFound = 1,
            Documents = new List<SolrDocument>
            {
                new SolrDocument
                {
                    Fields = new List<DocumentField>
                    {
                        new DocumentField(SearchIndex.Id, "8178372"),
                        new DocumentField(SearchIndex.PrimaryTitle, "Vertegenwoordiging van privaatrechtelijke organisatievormen - druk: 1 - 1990"),
                        new DocumentField(SearchIndex.Publisher, "Wolters Kluwer"),
                        new DocumentField(SearchIndex.Authors, new[] {"Baggerman, L.", "Mulder, S.J.A."}),
                        new DocumentField(SearchIndex.IsbnIssn, "9789027131546"),
                        new DocumentField(SearchIndex.BookPrice, 97.2f)
                    }
                }
            }
        };

        /// <summary>
        /// Gets the user affiliation data.
        /// </summary>
        /// <value>
        /// The user affiliation data.
        /// </value>
        private static AppUserDTO UserAffiliationData => new AppUserDTO
        {
            AffiliationType = UniversityAffiliationType.Employee
        };

        #endregion
    }
}
