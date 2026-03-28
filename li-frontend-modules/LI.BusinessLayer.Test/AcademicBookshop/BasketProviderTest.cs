using LI.BusinessLayer.AcademicBookshop;
using LI.BusinessLayer.AcademicBookshop.Data;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.AcademicBookshop;
using LI.Core.Extensions;
using LI.Data.Repository.AcademicBookshop;
using LI.Data.Repository.User;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;

namespace LI.BusinessLayer.Test.AcademicBookshop
{
    /// <summary>
    /// Basket provider test class
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class BasketProviderTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IBasketProvider _target;

        /// <summary>
        /// The mock intershop service client
        /// </summary>
        private Mock<IIntershopServiceClient> _mockIntershopServiceClient;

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
            _mockBookshopBasketRepository = new Mock<IBookshopBasketRepository>();
            _mockBookshopBasketItemRepository = new Mock<IBookshopBasketItemRepository>();
            _mockBookshopOrderRepository = new Mock<IBookshopOrderRepository>();
            _mockBookshopOrderItemRepository = new Mock<IBookshopOrderItemRepository>();
            _mockAppUserRepository = new Mock<IAppUserRepository>();
            _mockOpenAccessBookRepository = new Mock<IOpenAccessBookRepository>();
            _mockBookshopPaymentCallbackTrackerRepository = new Mock<IBookshopPaymentCallbackTrackerRepository>();
            var bookshopUnitOfWork = new BookshopUnitOfWork(_mockBookshopBasketRepository.Object, _mockBookshopBasketItemRepository.Object, _mockBookshopOrderRepository.Object, _mockBookshopOrderItemRepository.Object, _mockAppUserRepository.Object, _mockBookshopPaymentCallbackTrackerRepository.Object, _mockOpenAccessBookRepository.Object);
            _target = new BasketProvider(SubSiteCode.LegalIntelligence, _mockIntershopServiceClient.Object, bookshopUnitOfWork)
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
        /// Scenario: Test "GetBasket" method.
        /// Expectation: Result should be match with expected result.
        ///</summary>
        [TestMethod]
        public void GetBasketTest()
        {
            //Arrange
            const int userId = 115603;
            _mockIntershopServiceClient.Setup(x => x.GetBasket()).Returns(BookshopBasket);
            _mockBookshopOrderItemRepository.SetupSequence(x => x.GetProductId(It.IsAny<int>(), It.IsAny<string>())).Returns(string.Empty).Returns("9789462366343").Returns(string.Empty);

            //Act
            var actual = _target.GetBasket(userId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(OperationStatus.Success, actual.StatusCode);
            Assert.AreEqual(3.9m, actual.Discount);
            Assert.AreEqual(210.71m, actual.OrderTotal);
            Assert.AreEqual(3, actual.BookshopBasketItems.Count);
            Assert.AreEqual("Vertrouwen in de Omgevingswet", actual.BookshopBasketItems.ElementAt(0).ProductTitle);
            Assert.AreEqual("Wolters Kluwer", actual.BookshopBasketItems.ElementAt(0).Publisher);
            Assert.AreEqual("9789462908529", actual.BookshopBasketItems.ElementAt(0).Isbn);
            Assert.AreEqual("Nieuwenhuis, J.H., Stolker, C.J.J.M., Valk, W.L.", actual.BookshopBasketItems.ElementAt(0).Authors);
            Assert.IsTrue(actual.BookshopBasketItems.ElementAt(1).IsNotAvailableForPurchase);
            _mockBookshopOrderItemRepository.Verify(x => x.GetProductId(It.IsAny<int>(), It.IsAny<string>()), Times.Exactly(3));
        }

        /// <summary>
        /// Scenario: Test "GetBasket" method when basket is empty.
        /// Expectation: Result should be match with expected result.
        ///</summary>
        [TestMethod]
        public void GetBasketWhenBasketIsEmptyTest()
        {
            //Arrange
            const int userId = 115603;
            _mockIntershopServiceClient.Setup(x => x.GetBasket()).Returns(EmptyBasket);

            //Act
            var actual = _target.GetBasket(userId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(OperationStatus.EmptyBasket, actual.StatusCode);
            Assert.AreEqual(0, actual.BookshopBasketItems.Count);
        }

        /// <summary>
        /// Scenario: This test method is verifying the retrieval of basket item count.
        /// Expectation: Result should be same as expected.
        ///</summary>
        [TestMethod]
        public void GetBasketItemCountTest()
        {
            //Arrange
            const int userId = 115603;
            _mockBookshopBasketRepository.Setup(x => x.GetBasketItemCount(It.IsAny<int>())).Returns(1);

            //Act
            var actual = _target.GetBasketItemCount(userId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual, "Basket item count should be same");
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the bookshop basket.
        /// </summary>
        /// <value>
        /// The bookshop basket.
        /// </value>
        private static Basket BookshopBasket
        {
            get
            {
                var basket = new Basket
                {
                    Id = 101,
                    UserId = 115603,
                    IntershopBasketId = "OWh_AAABpRsAAAF_P30IUuTy",
                    ExpiresAt = DateTime.Now.AddHours(5),
                    Token = "encryption0@PBEWithMD5AndTripleDES:KxfJn71Y1xE=|oMyWyKcbm4NonQWjuLn1mL9l2h5P0RUb5nWvlb+t24A6TyLdFAolWg==|s4ea55ee37c844996",
                    Tax = 17.4m,
                    Discount = 3.9m,
                    OrderTotal = 210.71m,
                    OrderCurrency = "€",
                    ServiceStatus = OperationStatus.Success
                };
                basket.Products.AddRange(BookshopBasketItems);
                return basket;
            }
        }

        /// <summary>
        /// Gets the bookshop basket items.
        /// </summary>
        /// <value>
        /// The bookshop basket items.
        /// </value>
        private static ICollection<Product> BookshopBasketItems => new List<Product>
        {
            new Product {ProductId = "9789462908529", ProductName = "Vertrouwen in de Omgevingswet", Publisher = "Wolters Kluwer", Authors = "Nieuwenhuis, J.H., Stolker, C.J.J.M., Valk, W.L.", RegularPrice = 57.34m, ActualPrice = 57.34m, RegularTotalPrice = 62.5m, ActualTotalPrice = 62.5m, TaxPercentage = 9m, Quantity = 1},
            new Product {ProductId = "9789462366343", ProductName = "Handboek Jaarrekening 2021", Publisher = "Wolters Kluwer", Authors = "Mierlo van, A.I.M., Nispen van, C.J.J.C.", RegularPrice = 100.87m, ActualPrice = 100.87m, RegularTotalPrice = 109.95m, ActualTotalPrice = 109.95m, TaxPercentage = 9m, Quantity = 1},
            new Product {ProductId = "9789462366344", ProductName = "Tekst & Commentaar Aanbestedingsrecht", Publisher = "Wolters Kluwer", Authors = "Borgers, M.J., Kamminga, M.T., Kummeling, H.R.B.M.", RegularPrice = 39m, ActualPrice = 35.1m, RegularTotalPrice = 42.51m, ActualTotalPrice = 38.26m, TaxPercentage = 9m, Quantity = 1}
        };

        /// <summary>
        /// Gets the empty basket.
        /// </summary>
        /// <value>
        /// The empty basket.
        /// </value>
        private static Basket EmptyBasket
        {
            get
            {
                var basket = new Basket
                {
                    Id = 101,
                    UserId = 115603,
                    IntershopBasketId = "OWh_AAABpRsAAAF_P30IUuTy",
                    ExpiresAt = DateTime.Now.AddHours(5),
                    Token = "encryption0@PBEWithMD5AndTripleDES:KxfJn71Y1xE=|oMyWyKcbm4NonQWjuLn1mL9l2h5P0RUb5nWvlb+t24A6TyLdFAolWg==|s4ea55ee37c844996",
                    ServiceStatus = OperationStatus.EmptyBasket
                };
                return basket;
            }
        }

        #endregion
    }
}