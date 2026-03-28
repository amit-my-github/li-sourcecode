using LI.Core.Common.Constants.AcademicBookshop;
using LI.Core.Extensions;
using LI.Model.BusinessModel.AcademicBookshop;
using LI.ServiceProxy.AcademicBookshop;
using LI.Web.Controllers.AcademicBookshop;
using LI.Web.Core.General;
using LI.Web.Test.TestConfiguration;
using LI.Web.ViewModel.AcademicBookshop;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Rhino.Mocks;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;

namespace LI.Web.Test.Controllers.AcademicBookshop
{
    /// <summary>
    /// Test Class for Cart Controller 
    /// </summary>
    [TestClass]
    public class CartControllerTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target controller
        /// </summary>
        private CartController _target;


        /// <summary>
        /// The mock basket service proxy
        /// </summary>
        private IBasketServiceProxy _mockBasketServiceProxy;

        #endregion

        #region Properties

        /// <summary>
        ///Gets or sets the test context which provides information about and functionality for the current test run.
        ///</summary>
        public TestContext TestContext { get; set; }

        #endregion

        #region Additional test attributes

        /// <summary>
        /// Use TestInitialize to run code before running each test
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _mockBasketServiceProxy = MockRepository.GenerateMock<IBasketServiceProxy>();
            _target = new CartController
            {
                BasketServiceProxy = _mockBasketServiceProxy
            };
            CommonFunction.UserSettingService = MockUserSettingServiceProxy;
            InitializeController(_target);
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

        #region Method

        /// <summary>
        /// Scenario: Test method to test index method
        /// Expectation: Result should not be null. 
        /// </summary>
        [TestMethod]
        public void IndexTest()
        {
            //Act
            var actual = _target.Index() as ViewResult;

            //Assert
            Assert.IsNotNull(actual);
            var viewModel = actual.Model as BasketViewModel;
            Assert.IsNotNull(viewModel);
        }

        /// <summary>
        /// Scenario: Test method to test GetBasket method.
        /// Expectation: Response should be same as expected.
        ///</summary>
        [TestMethod]
        public void GetBasketTest()
        {
            //Arrange
            const int userId = 115603;
            _mockBasketServiceProxy.Expect(x => x.GetBasket(userId)).IgnoreArguments().Return(BasketResponse);

            //Act
            var actual = _target.GetBasket() as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            var jsonData = actual.Data as BasketViewModel;
            Assert.IsNotNull(jsonData);
            Assert.AreEqual(3.9m, jsonData.Discount);
            Assert.AreEqual(210.71m, jsonData.OrderTotal);
            var basketItems = jsonData.BookshopBasketItems as List<BasketItemViewModel>;
            Assert.IsNotNull(basketItems);
            Assert.AreEqual(2, basketItems.Count);
            Assert.AreEqual("Vertrouwen in de Omgevingswet", basketItems.ElementAt(0).ProductTitle);
            Assert.AreEqual("Wolters Kluwer", basketItems.ElementAt(0).Publisher);
            Assert.AreEqual("9789462908529", basketItems.ElementAt(0).Isbn);
            Assert.AreEqual("Nieuwenhuis, J.H., Stolker, C.J.J.M., Valk, W.L.", basketItems.ElementAt(0).Authors);
            Assert.AreEqual(57.34m, basketItems.ElementAt(0).ActualPrice);
            Assert.AreEqual(62.5m, basketItems.ElementAt(0).ActualTotalPrice);
            Assert.AreEqual(57.34m, basketItems.ElementAt(0).RegularPrice);
            Assert.AreEqual(62.5m, basketItems.ElementAt(0).RegularTotalPrice);
            Assert.IsFalse(basketItems.ElementAt(0).IsNotAvailableForSale);
        }

        /// <summary>
        /// Scenario: Test method to test RemoveProduct method.
        /// Expectation: Response should be same as expected.
        ///</summary>
        [TestMethod]
        public void RemoveProductTest()
        {
            //Arrange
            const string productId = "9789462908529";
            var deleteBasketItemRequest = new DeleteBasketItemRequest { UserId = 115603, ProductId = productId };
            _mockBasketServiceProxy.Expect(x => x.RemoveProduct(deleteBasketItemRequest)).IgnoreArguments().Return(OperationStatus.Success);

            //Act
            var actual = _target.RemoveProduct(productId) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(OperationStatus.Success, actual.Data);
        }

        /// <summary>
        /// Scenario: Test method to test GetEmailVerificationStatus method
        /// Expectation: Result should be same as expected. 
        /// </summary>
        [TestMethod]
        public void GetEmailVerificationStatusTest()
        {
            //Arrange
            MockUserSettingServiceProxy.Expect(x => x.GetEmailVerificationStatus(1)).IgnoreArguments().Return(true);
            SessionManager.ShouldUseAlternativeUserIdentification = true;
            SessionManager.UserEmailAddress = "User-3@abs.gtu.comx";

            //Act
            var actual = _target.GetEmailVerificationStatus() as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(false, actual.Data);
        }

        /// <summary>
        /// Scenario: Test load user email verification method
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void LoadUserEmailVerificationTest()
        {
            // Act
            var actual = _target.LoadUserEmailVerification() as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual);
            var model = actual.Model as BookshopUserEmailVerificationViewModel;
            Assert.IsNotNull(model);
            Assert.AreEqual(BookshopResponseStatus.UserEmailNotVerified, model.Status);
        }

        /// <summary>
        /// Scenario: This test method is verifying the retrieval of cart items  
        /// Expectation: Expected item count should be same.
        /// </summary>
        [TestMethod]
        public void GetBasketItemCountTest()
        {
            //Arrange 
            SessionManager.CartItemCount = 0;
            CommonFunction.BasketServiceProxy = _mockBasketServiceProxy;
            _mockBasketServiceProxy.Expect(x => x.GetBasketItemCount(1)).IgnoreArguments().Return(1);

            // Act
            var actual = _target.GetBasketItemCount(true) as JsonResult;


            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, SessionManager.CartItemCount, "Cart item count should be same");
            Assert.AreEqual(1, (int)actual.Data, "Cart item count should be same");
        }

        #endregion

        #region TestData

        /// <summary>
        /// Gets the basket response.
        /// </summary>
        /// <value>
        /// The basket response.
        /// </value>
        private static BookshopBasket BasketResponse
        {
            get
            {
                var basket = new BookshopBasket
                {
                    Discount = 3.9m,
                    OrderTotal = 210.71m,
                    StatusCode = OperationStatus.Success
                };
                basket.BookshopBasketItems.AddRange(BasketItems);
                return basket;
            }
        }

        /// <summary>
        /// Gets the basket items.
        /// </summary>
        /// <value>
        /// The basket items.
        /// </value>
        private static ICollection<BookshopBasketItem> BasketItems => new List<BookshopBasketItem>
        {
            new BookshopBasketItem {Isbn = "9789462908529", ProductTitle = "Vertrouwen in de Omgevingswet", Publisher = "Wolters Kluwer", Authors = "Nieuwenhuis, J.H., Stolker, C.J.J.M., Valk, W.L.", RegularPrice = 57.34m, ActualPrice = 57.34m, RegularTotalPrice = 62.5m, ActualTotalPrice = 62.5m},
            new BookshopBasketItem {Isbn = "9789462366343", ProductTitle = "Handboek Jaarrekening 2021", Publisher = "Wolters Kluwer", Authors = "Mierlo van, A.I.M., Nispen van, C.J.J.C.", RegularPrice = 100.87m, ActualPrice = 100.87m, RegularTotalPrice = 109.95m, ActualTotalPrice = 109.95m}
        };

        #endregion

    }
}