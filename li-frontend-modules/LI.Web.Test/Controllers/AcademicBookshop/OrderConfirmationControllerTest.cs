using LI.Core.Common.Constants.AcademicBookshop;
using LI.Core.Extensions;
using LI.Core.Security;
using LI.Model.BusinessModel.AcademicBookshop;
using LI.ServiceProxy.AcademicBookshop;
using LI.Web.Controllers.AcademicBookshop;
using LI.Web.Core.General.WebConstants;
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
    /// Order confirmation controller.
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class OrderConfirmationControllerTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private OrderConfirmationController _target;

        /// <summary>
        /// The mock bookshop order service proxy
        /// </summary>
        private IBookshopOrderServiceProxy _mockBookshopOrderServiceProxy;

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
            _mockBookshopOrderServiceProxy = MockRepository.GenerateMock<IBookshopOrderServiceProxy>();
            _target = new OrderConfirmationController
            {
                BookshopOrderService = _mockBookshopOrderServiceProxy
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
        /// Scenario: Test method to test index method when required information in request is missing
        /// Expectation: Result should match with all expectations.
        /// </summary>
        [TestMethod]
        public void IndexWhenChecksumIsMissingTest()
        {
            //Act
            var actual = _target.Index($"{PaymentGatewayStatus.Success}{OrderConfirmationRequestQueryString.Separator}b0c689c9-62bd-48c4-b295-d0c4abe22833");

            //Assert
            Assert.IsNotNull(actual);
            var actualRedirectResult = actual as RedirectResult;
            Assert.IsNotNull(actualRedirectResult);
            Assert.AreEqual(string.Concat("/AppError?type=", ErrorCode.OrderConfirmationInvalidRequest), actualRedirectResult.Url);
        }

        /// <summary>
        /// Scenario: Test method to test index method when request is not authentic
        /// Expectation: Result should match with all expectations.
        /// </summary>
        [TestMethod]
        public void IndexWhenRequestIsNotAuthenticTest()
        {
            //Arrange
            var trackerId = "b0c689c9-62bd-48c4-b295-d0c4abe22833";
            var checksum = QueryStringValidator.GetChecksum(new Dictionary<string, string> { { "s", PaymentGatewayStatus.Success }, { "t", trackerId } });
            trackerId = "b0c689c9-62bd-48c4-b295-d0c4abe22834";

            //Act
            var actual = _target.Index($"{PaymentGatewayStatus.Success}{OrderConfirmationRequestQueryString.Separator}{trackerId}{OrderConfirmationRequestQueryString.Separator}{checksum}");

            //Assert
            Assert.IsNotNull(actual);
            var actualRedirectResult = actual as RedirectResult;
            Assert.IsNotNull(actualRedirectResult);
            Assert.AreEqual(string.Concat("/AppError?type=", ErrorCode.OrderConfirmationRequestedDataHasBeenAltered), actualRedirectResult.Url);
        }

        /// <summary>
        /// Scenario: Test method to test index method when request is already acknowledged
        /// Expectation: Result should match with all expectations.
        /// </summary>
        [TestMethod]
        public void IndexWhenRequestAlreadyAcknowledgedTest()
        {
            //Arrange
            const string trackerId = "b0c689c9-62bd-48c4-b295-d0c4abe22833";
            var checksum = QueryStringValidator.GetChecksum(new Dictionary<string, string> { { "s", PaymentGatewayStatus.Success }, { "t", trackerId } });
            _mockBookshopOrderServiceProxy.Expect(x => x.ValidateOrderConfirmation(null)).IgnoreArguments().Return(OperationStatus.OrderAlreadyAcknowledged);

            //Act
            var actual = _target.Index($"{PaymentGatewayStatus.Success}{OrderConfirmationRequestQueryString.Separator}{trackerId}{OrderConfirmationRequestQueryString.Separator}{checksum}") as ViewResult;

            //Assert
            Assert.IsNotNull(actual);
            var viewmodel = actual.Model as OrderConfirmationViewModel;
            Assert.IsNotNull(viewmodel);
            Assert.AreEqual(OperationStatus.OrderAlreadyAcknowledged, viewmodel.StatusCode);
        }

        /// <summary>
        /// Scenario: Test method to test index method when request is expired.
        /// Expectation: Result should match with all expectations.
        /// </summary>
        [TestMethod]
        public void IndexWhenRequestExpiredTest()
        {
            //Arrange
            const string trackerId = "b0c689c9-62bd-48c4-b295-d0c4abe22833";
            var checksum = QueryStringValidator.GetChecksum(new Dictionary<string, string> { { "s", PaymentGatewayStatus.Success }, { "t", trackerId } });
            _mockBookshopOrderServiceProxy.Expect(x => x.ValidateOrderConfirmation(null)).IgnoreArguments().Return(OperationStatus.OrderTrackingTimeExpired);

            //Act
            var actual = _target.Index($"{PaymentGatewayStatus.Success}{OrderConfirmationRequestQueryString.Separator}{trackerId}{OrderConfirmationRequestQueryString.Separator}{checksum}") as ViewResult;

            //Assert
            Assert.IsNotNull(actual);
            var viewmodel = actual.Model as OrderConfirmationViewModel;
            Assert.IsNotNull(viewmodel);
            Assert.AreEqual(OperationStatus.OrderTrackingTimeExpired, viewmodel.StatusCode);
        }
        
        /// <summary>
        /// Scenario: Test method to test index method when there is empty basket.
        /// Expectation: Result should match with all expectations.
        /// </summary>
        [TestMethod]
        public void IndexWhenThereIsNoBasketItemsAvailableTest()
        {
            //Arrange
            const string trackerId = "b0c689c9-62bd-48c4-b295-d0c4abe22833";
            var checksum = QueryStringValidator.GetChecksum(new Dictionary<string, string> {{"s", PaymentGatewayStatus.Success}, {"t", trackerId}});
            _mockBookshopOrderServiceProxy.Expect(x => x.ValidateOrderConfirmation(null)).IgnoreArguments().Return(OperationStatus.Success);
            _mockBookshopOrderServiceProxy.Expect(x => x.ConfirmOrder(null)).IgnoreArguments().Return(new BookshopOrder { StatusCode = OperationStatus.InvalidRequest });

            //Act
            var actual = _target.Index($"{PaymentGatewayStatus.Success}{OrderConfirmationRequestQueryString.Separator}{trackerId}{OrderConfirmationRequestQueryString.Separator}{checksum}") as ViewResult;

            //Assert
            Assert.IsNotNull(actual);
            var viewmodel = actual.Model as OrderConfirmationViewModel;
            Assert.IsNotNull(viewmodel);
            Assert.AreEqual(OperationStatus.InvalidRequest, viewmodel.StatusCode);
        }

        /// <summary>
        /// Scenario: Test method to test index method
        /// Expectation: Result should match with all expectations.
        /// </summary>
        [TestMethod]
        public void IndexTest()
        {
            //Arrange
            const string trackerId = "b0c689c9-62bd-48c4-b295-d0c4abe22833";
            var checksum = QueryStringValidator.GetChecksum(new Dictionary<string, string> { { "s", PaymentGatewayStatus.Success }, { "t", trackerId } });
            _mockBookshopOrderServiceProxy.Expect(x => x.ValidateOrderConfirmation(null)).IgnoreArguments().Return(OperationStatus.Success);
            _mockBookshopOrderServiceProxy.Expect(x => x.ConfirmOrder(null)).IgnoreArguments().Return(GetBookshopOrder());


            //Act
            var actual = _target.Index($"{PaymentGatewayStatus.Success}{OrderConfirmationRequestQueryString.Separator}{trackerId}{OrderConfirmationRequestQueryString.Separator}{checksum}") as ViewResult;

            //Assert
            Assert.IsNotNull(actual);
            var viewmodel = actual.Model as OrderConfirmationViewModel;
            Assert.IsNotNull(viewmodel);
            Assert.AreEqual(OperationStatus.Success, viewmodel.StatusCode);
            Assert.AreEqual(PaymentGatewayStatus.Success,  viewmodel.OrderStatus);
            Assert.AreEqual(3, viewmodel.BookshopOrderItems.Count);
            Assert.AreEqual("NL00018802", viewmodel.CustomerOrderReference);
            Assert.AreEqual(210.71m, viewmodel.OrderTotal);
            Assert.AreEqual(0m, viewmodel.Discount);
            Assert.AreEqual("€", viewmodel.OrderCurrency);
            Assert.IsTrue(viewmodel.OrderDate != DateTime.MinValue);
            Assert.IsNotNull(viewmodel.BookshopOrderItems);
            var product = viewmodel.BookshopOrderItems.FirstOrDefault();
            Assert.IsNotNull(product);
            Assert.AreEqual("8178369", product.DocumentId);
            Assert.AreEqual("9789027131423", product.Isbn);
            Assert.AreEqual("Tuchtrechtspraak voor advocaten - druk: 1 - 1990", product.ProductTitle);
            Assert.AreEqual("Wolters Kluwer", product.Publisher);
            Assert.AreEqual("Mols, G.P.M.F., Malherbe, V.", product.Authors);
            Assert.AreEqual(57.34m, product.RegularPrice);
            Assert.AreEqual(57.34m, product.ActualPrice);
            Assert.AreEqual(62.5m, product.RegularTotalPrice);
            Assert.AreEqual(62.5m, product.ActualTotalPrice);
        }

        /// <summary>
        /// Scenario: Test method to test index method when service provider later on update the order status from success to fail/cancel as considering failed payment.
        /// Expectation: Result should match with all expectations.
        /// </summary>
        [TestMethod]
        public void IndexWhenServiceProviderLaterConfirmedTheOrderWithFailPaymentTest()
        {
            //Arrange
            const string trackerId = "b0c689c9-62bd-48c4-b295-d0c4abe22833";
            var checksum = QueryStringValidator.GetChecksum(new Dictionary<string, string> { { "s", PaymentGatewayStatus.Success }, { "t", trackerId } });
            _mockBookshopOrderServiceProxy.Expect(x => x.ValidateOrderConfirmation(null)).IgnoreArguments().Return(OperationStatus.Success);
            var failedScenarioBookshopOrder = GetBookshopOrder();
            failedScenarioBookshopOrder.OrderStatus = PaymentGatewayStatus.Cancel;
            _mockBookshopOrderServiceProxy.Expect(x => x.ConfirmOrder(null)).IgnoreArguments().Return(failedScenarioBookshopOrder);
            
            //Act
            var actual = _target.Index($"{PaymentGatewayStatus.Success}{OrderConfirmationRequestQueryString.Separator}{trackerId}{OrderConfirmationRequestQueryString.Separator}{checksum}") as ViewResult;

            //Assert
            Assert.IsNotNull(actual);
            var viewmodel = actual.Model as OrderConfirmationViewModel;
            Assert.IsNotNull(viewmodel);
            Assert.AreEqual(OperationStatus.Success, viewmodel.StatusCode);
            Assert.AreEqual(PaymentGatewayStatus.Cancel, viewmodel.OrderStatus);
            Assert.AreEqual("NL00018802", viewmodel.CustomerOrderReference);
        }

        /// <summary>
        /// Scenario: Test method to test index method when request related valid data not found for order.
        /// Expectation: Result should match with all expectations.
        /// </summary>
        [TestMethod]
        public void IndexWhenOrderRelatedValidDataNotFoundTest()
        {
            //Arrange
            const string trackerId = "b0c689c9-62bd-48c4-b295-d0c4abe22833";
            var checksum = QueryStringValidator.GetChecksum(new Dictionary<string, string> { { "s", PaymentGatewayStatus.Success }, { "t", trackerId } });
            _mockBookshopOrderServiceProxy.Expect(x => x.ValidateOrderConfirmation(null)).IgnoreArguments().Return(OperationStatus.InvalidRequest);

            //Act
            var actual = _target.Index($"{PaymentGatewayStatus.Success}{OrderConfirmationRequestQueryString.Separator}{trackerId}{OrderConfirmationRequestQueryString.Separator}{checksum}");

            //Assert
            Assert.IsNotNull(actual);
            var actualRedirectResult = actual as RedirectResult;
            Assert.IsNotNull(actualRedirectResult);
            Assert.AreEqual(string.Concat("/AppError?type=", ErrorCode.OrderConfirmationInvalidRequest), actualRedirectResult.Url);
        }


        #endregion

        #region Test data

        /// <summary>
        /// Gets the bookshop order.
        /// </summary>
        /// <returns>Return order</returns>
        private static BookshopOrder GetBookshopOrder()
        {
            var order = new BookshopOrder { CustomerOrderReference = "NL00018802", Discount = 0m, OrderTotal = 210.71m, OrderCurrency = "€", StatusCode = OperationStatus.Success, OrderDate = DateTime.Now };
            order.BookshopOrderItems.AddRange(new List<BookshopOrderItem>
            {
                new BookshopOrderItem {DocumentId = "8178369", Isbn = "9789027131423", ProductName = "Tuchtrechtspraak voor advocaten - druk: 1 - 1990", Publisher = "Wolters Kluwer", Authors = "Mols, G.P.M.F., Malherbe, V.", RegularPrice = 57.34m, ActualPrice = 57.34m, RegularTotalPrice = 62.5m, ActualTotalPrice = 62.5m},
                new BookshopOrderItem {DocumentId = "8178371", Isbn = "9789027131843", ProductName = "Wettelijke limitering van aansprakelijkheid - druk: 1 - 1990", Publisher = "Wolters Kluwer", Authors = "Vries de, F.J.", RegularPrice = 100.87m, ActualPrice = 100.87m, RegularTotalPrice = 109.95m, ActualTotalPrice = 109.95m},
                new BookshopOrderItem {DocumentId = "8178372", Isbn = "9789027131546", ProductName = "Vertegenwoordiging van privaatrechtelijke organisatievormen - druk: 1 - 1990", Publisher = "Wolters Kluwer", Authors = "Baggerman, L., Mulder, S.J.A.", RegularPrice = 39m, ActualPrice = 35.1m, RegularTotalPrice = 42.51m, ActualTotalPrice = 38.26m}
            });
            return order;
        }


        #endregion

    }
}
