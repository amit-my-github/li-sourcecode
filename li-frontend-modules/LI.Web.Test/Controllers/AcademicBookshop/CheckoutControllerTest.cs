using LI.Core.Common.Constants.AcademicBookshop;
using LI.Core.Extensions;
using LI.Model.BusinessModel.AcademicBookshop;
using LI.ServiceProxy.AcademicBookshop;
using LI.Web.Controllers.AcademicBookshop;
using LI.Web.Core.General;
using LI.Web.Core.General.WebConstants;
using LI.Web.Core.General.WebEnums;
using LI.Web.Core.Resources;
using LI.Web.Test.TestConfiguration;
using LI.Web.ViewModel.AcademicBookshop;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Rhino.Mocks;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;

namespace LI.Web.Test.Controllers.AcademicBookshop
{
    /// <summary>
    /// Test Class for Checkout Controller 
    /// </summary>
    [TestClass]
    public class CheckoutControllerTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target controller
        /// </summary>
        private CheckoutController _target;

        /// <summary>
        /// The mock basket service proxy
        /// </summary>
        private IBasketServiceProxy _mockBasketServiceProxy;

        /// <summary>
        /// The mock bank provider service proxy
        /// </summary>
        private IBankProviderServiceProxy _mockBankProviderServiceProxy;

        /// <summary>
        /// The mock order management service proxy
        /// </summary>
        private IOrderManagementServiceProxy _mockOrderManagementServiceProxy;

        /// <summary>
        /// The mock checkout service proxy
        /// </summary>
        private ICheckoutServiceProxy _mockCheckoutServiceProxy;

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
            _mockBankProviderServiceProxy = MockRepository.GenerateMock<IBankProviderServiceProxy>();
            _mockOrderManagementServiceProxy = MockRepository.GenerateMock<IOrderManagementServiceProxy>();
            _mockCheckoutServiceProxy = MockRepository.GenerateMock<ICheckoutServiceProxy>();
            _target = new CheckoutController
            {
                BasketServiceProxy = _mockBasketServiceProxy,
                BankProviderServiceProxy = _mockBankProviderServiceProxy,
                OrderManagementServiceProxy = _mockOrderManagementServiceProxy,
                CheckoutServiceProxy = _mockCheckoutServiceProxy
            };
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
        /// Expectation: Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void IndexTest()
        {
            //Arrange
            const int userId = 115603;
            _mockBankProviderServiceProxy.Expect(x => x.GetBanks(userId)).IgnoreArguments().Return(Banks);
            var token = Guid.NewGuid().ToString();
            _target.TempData[GeneralTempDataKeyName.CheckoutPageToken] = token;

            //Act
            var actual = _target.Index(token) as ViewResult;

            //Assert
            Assert.IsNotNull(actual);
            var viewModel = actual.Model as CheckoutViewModel;
            Assert.IsNotNull(viewModel);
            Assert.AreEqual(4, viewModel.Banks.Count);
            Assert.AreEqual("RABONL2U", viewModel.Banks.ElementAt(1).Code);
            Assert.AreEqual("Rabobank", viewModel.Banks.ElementAt(1).Name);
        }

        /// <summary>
        /// Scenario: Test method to test GetBasket method.
        /// Expectation: Result should be same as expected.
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
            var jsonData = actual.Data as CheckoutViewModel;
            Assert.IsNotNull(jsonData);
            Assert.AreEqual(3.9m, jsonData.Discount);
            Assert.AreEqual(210.71m, jsonData.OrderTotal);
            Assert.AreEqual(2, jsonData.ProductCount);
            Assert.AreEqual("€", jsonData.OrderCurrency);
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
        /// Scenario: Test method to test PayOrder method
        /// Expectation: Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void PayOrderTest()
        {
            //Arrange
            const int userId = 115603;
            const string bankCode = "RABONL2U";
            const string providerUrl = "https://testcheckout.buckaroo.nl/html/redirect.ashx?r=27C0B16AB0F648A5A23DA686E85F9631";
            var orderPaymentRequest = new OrderPaymentRequest {UserId = userId, BankCode = bankCode };
            _mockOrderManagementServiceProxy.Expect(x => x.PayOrder(orderPaymentRequest)).IgnoreArguments().Return(PaymentResponse);
            SessionManager.CheckoutSessionTimeout = DateTime.Now.AddMinutes(-15);

            //Act
            var actual = _target.PayOrder(bankCode, true) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            var jsonData = actual.Data as PaymentResponseViewModel;
            Assert.IsNotNull(jsonData);
            Assert.AreEqual(OperationStatus.Success, jsonData.Status);
            Assert.AreEqual(providerUrl, jsonData.ProviderRedirectUrl);
        }

        /// <summary>
        /// Scenario: Test method to test PayOrder method when session timeout.
        /// Expectation: Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void PayOrderWhenSessionTimeoutTest()
        {
            //Arrange
            const string bankCode = "RABONL2U";
            SessionManager.CheckoutSessionTimeout = DateTime.Now.AddMinutes(-31);

            //Act
            var actual = _target.PayOrder(bankCode, true) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            var jsonData = actual.Data as PaymentResponseViewModel;
            Assert.IsNotNull(jsonData);
            Assert.AreEqual(OperationStatus.SessionTimeout, jsonData.Status);
        }

        /// <summary>
        /// Scenario: Test method to test PayOrder method when there is no user consent.
        /// Expectation: Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void PayOrderWhenNoUserConsentTest()
        {
            //Arrange
            const string bankCode = "RABONL2U";
            SessionManager.CheckoutSessionTimeout = DateTime.Now.AddMinutes(-31);

            //Act
            var actual = _target.PayOrder(bankCode, false) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            var jsonData = actual.Data as PaymentResponseViewModel;
            Assert.IsNotNull(jsonData);
            Assert.AreEqual(OperationStatus.NoUserConsent, jsonData.Status);
        }

        /// <summary>
        /// Scenario: Test method to test index method when bad request
        /// Expectation: Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void IndexWhenBadRequestTest()
        {
            //Arrange
            _target.TempData[GeneralTempDataKeyName.CheckoutPageToken] = Guid.NewGuid().ToString();

            //Act
            var actual = _target.Index(null) as ViewResult;

            //Assert
            Assert.IsNotNull(actual);
            var viewModel = actual.Model as CheckoutViewModel;
            Assert.IsNotNull(viewModel);
            Assert.AreEqual(MessageType.Error, viewModel.FrontEndActionMessageViewModel.MessageType);
            Assert.AreEqual(TextResources.CheckoutPageTokenExpiredMessage, viewModel.FrontEndActionMessageViewModel.Message);
        }

        /// <summary>
        /// Scenario: Test method to test GetCheckoutToken method.
        /// Expectation: Response should be same as expected.
        ///</summary>
        [TestMethod]
        public void GetCheckoutTokenTest()
        {
            //Arrange
            const int userId = 115603;
            _mockCheckoutServiceProxy.Expect(x => x.LogCheckoutDetails(userId)).IgnoreArguments();

            //Act
            var actual = _target.GetCheckoutToken() as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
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
                    StatusCode = OperationStatus.Success,
                    ProductCount = 2,
                    OrderCurrency = "€"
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

        /// <summary>
        /// Gets the banks.
        /// </summary>
        /// <value>
        /// The banks.
        /// </value>
        private static ICollection<Bank> Banks => new List<Bank>
        {
            new Bank {Code = "RABONL2U", Name = "Rabobank"},
            new Bank {Code = "SNSBNL2A", Name = "SNS Bank"},
            new Bank {Code = "TRIONL2U", Name = "Triodos Bank"}
        };

        /// <summary>
        /// Gets the payment response.
        /// </summary>
        /// <value>
        /// The payment response.
        /// </value>
        private static InitializePaymentResponse PaymentResponse
        {
            get
            {
                var response = new InitializePaymentResponse
                {
                    ProviderRedirectUrl = "https://testcheckout.buckaroo.nl/html/redirect.ashx?r=27C0B16AB0F648A5A23DA686E85F9631",
                    Status = OperationStatus.Success,
                    BookshopOrderId = 1001
                };
                return response;
            }
        }

        #endregion

    }
}