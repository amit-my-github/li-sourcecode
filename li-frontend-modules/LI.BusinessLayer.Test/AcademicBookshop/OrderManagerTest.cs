using AutoMapper;
using LI.BusinessLayer.AcademicBookshop;
using LI.BusinessLayer.AcademicBookshop.Data;
using LI.BusinessLayer.AcademicBookshop.Data.Intershop.Response;
using LI.BusinessLayer.Logging;
using LI.BusinessLayer.Logging.Data;
using LI.BusinessLayer.SubSite;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.AcademicBookshop;
using LI.Data.Entity;
using LI.Data.Entity.DTO;
using LI.Data.Repository.AcademicBookshop;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.AcademicBookshop;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using BookshopOrder = LI.Data.Entity.BookshopOrder;
using BookshopOrderItem = LI.Data.Entity.BookshopOrderItem;

namespace LI.BusinessLayer.Test.AcademicBookshop
{
    /// <summary>
    /// Order manager test class
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class OrderManagerTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IOrderManager _target;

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
        /// The mock bookshop mail sender
        /// </summary>
        private Mock<IBookshopMailSender> _mockBookshopMailSender;

        /// <summary>
        /// The mock sub site information
        /// </summary>
        private Mock<ISubSiteInformation> _mockSubSiteInformation;

        /// <summary>
        /// The mock logger
        /// </summary>
        private Mock<ILogger> _mockLogger;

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
            _mockBookshopOrderRepository = new Mock<IBookshopOrderRepository>();
            _mockBookshopOrderItemRepository = new Mock<IBookshopOrderItemRepository>();
            _mockBookshopMailSender = new Mock<IBookshopMailSender>();
            _mockBookshopBasketRepository = new Mock<IBookshopBasketRepository>();
            _mockBookshopBasketItemRepository = new Mock<IBookshopBasketItemRepository>();
            _mockAppUserRepository = new Mock<IAppUserRepository>();
            _mockUserLevelAccessRightHelper = new Mock<IUserLevelAccessRightsHelper>();
            _mockBookshopPaymentCallbackTrackerRepository = new Mock<IBookshopPaymentCallbackTrackerRepository>();
            _mockSubSiteInformation = new Mock<ISubSiteInformation>();
            _mockLogger = new Mock<ILogger>();
            _mockOpenAccessBookRepository = new Mock<IOpenAccessBookRepository>();
            var bookshopUnitOfWork = new BookshopUnitOfWork(_mockBookshopBasketRepository.Object, _mockBookshopBasketItemRepository.Object, _mockBookshopOrderRepository.Object, _mockBookshopOrderItemRepository.Object, _mockAppUserRepository.Object, _mockBookshopPaymentCallbackTrackerRepository.Object, _mockOpenAccessBookRepository.Object);
            _target = new OrderManager(SubSiteCode.LegalIntelligence, _mockIntershopServiceClient.Object, _mockBookshopMailSender.Object, _mockUserLevelAccessRightHelper.Object, bookshopUnitOfWork, _mockLogger.Object, _mockSubSiteInformation.Object)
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
        /// Scenario: Test "PayOrder" method.
        /// Expectation: Result should be match with expected result.
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void PayOrderTest()
        {
            //Arrange
            const int userId = 115603;
            const string bankCode = "RABONL2U";
            const string expectedRedirectUrl = "https://testcheckout.buckaroo.nl/html/redirect.ashx?r=27C0B16AB0F648A5A23DA686E85F9631";
            const long bookshopOrderId = 1001;
            _mockIntershopServiceClient.Setup(x => x.PayOrder(It.IsAny<string>())).Returns(PaymentResponse);
            _mockBookshopOrderRepository.Setup(x => x.GetOrder(userId, bookshopOrderId)).Returns(BookshopOrder);
            _mockBookshopOrderItemRepository.Setup(x => x.GetOrderItems(bookshopOrderId)).Returns(BookshopOrderItems);
            var expectedApplicationUsageLog = new List<ApplicationUsageLog>();
            _mockLogger.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>())).Callback((ApplicationUsageLog logData) => { expectedApplicationUsageLog.Add(logData); });
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });

            //Act
            var actual = _target.PayOrder(userId, bankCode);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(OperationStatus.Success, actual.Status);
            Assert.AreEqual(expectedRedirectUrl, actual.ProviderRedirectUrl);
            Assert.AreEqual(1001, actual.BookshopOrderId);
            _mockBookshopMailSender.Verify(x => x.SendOrderConfirmationMail(It.IsAny<BookshopOrderDetails>()), Times.Once);
            Assert.IsNotNull(expectedApplicationUsageLog);
            Assert.AreEqual(1, expectedApplicationUsageLog.Count);
            Assert.AreEqual(EventType.OrderPaymentInitiated, expectedApplicationUsageLog.ElementAt(0).EventId);
            _mockLogger.Verify(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>()), Times.Exactly(1));
        }

        /// <summary>
        /// Scenario: Test "PayOrder" method when bank code is empty.
        /// Expectation: Result should be match with expected result.
        ///</summary>
        [TestMethod]
        public void PayOrderWithEmptyBankCodeTest()
        {
            //Arrange
            const int userId = 115603;
            const string bankCode = "";

            //Act
            var actual = _target.PayOrder(userId, bankCode);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(OperationStatus.InvalidRequest, actual.Status);
            _mockLogger.Verify(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test "ConfirmOrder" method when request is not valid
        /// Expectation: Result should be match with expected result.
        ///</summary>
        [TestMethod]
        public void UpdateOrderInvalidRequestTest()
        {
            //Arrange
            var request = new OrderConfirmationRequest { Status = PaymentGatewayStatus.Success };

            //Act
            var actual = _target.ConfirmOrder(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(OperationStatus.InvalidRequest, actual.StatusCode);
        }

        /// <summary>
        /// Scenario: Test "ConfirmOrder" method when order cancelled by user. 
        /// Expectation: Result should be match with expected result.
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void UpdateOrderWhenOrderCanceledByUserTest()
        {
            //Arrange
            var request = new OrderConfirmationRequest { Status = PaymentGatewayStatus.Cancel, UserId = 114907, TrackerId = "e0aa0694-095d-4d44-afd1-9106f456210d" };
            _mockBookshopPaymentCallbackTrackerRepository.Setup(x => x.GetOrderTracking(It.IsAny<int>(), It.IsAny<string>())).Returns(BookshopPaymentCallbackTrackerData);
            _mockBookshopOrderRepository.Setup(x => x.GetOrder(It.IsAny<int>(), It.IsAny<long>())).Returns(BookshopOrderData);
            _mockBookshopOrderItemRepository.Setup(x => x.GetOrderItems(It.IsAny<long>())).Returns(BookshopBasketItems);
            var isOrderStatusUpdateEventLogged = false;
            _mockLogger.Setup(x => x.LogApplicationUsage(It.Is<ApplicationUsageLog>(y => y.EventId == EventType.OrderStatusUpdated))).Callback((ApplicationUsageLog logData) => { isOrderStatusUpdateEventLogged = true; });
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });

            //Act
            var actual = _target.ConfirmOrder(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(OperationStatus.Success, actual.StatusCode);
            Assert.AreEqual(210.71m, actual.OrderTotal);
            Assert.AreEqual("DpZ_AAAB1J8AAAF_YuwIVd7n", actual.IntershopOrderId);
            Assert.AreEqual("NL00018802", actual.CustomerOrderReference);
            Assert.AreEqual("€", actual.OrderCurrency);
            Assert.AreEqual(DateTime.Today.AddHours(5), actual.OrderDate);
            Assert.IsNotNull(actual.BookshopOrderItems);
            Assert.AreEqual(3, actual.BookshopOrderItems.Count);
            Assert.IsTrue(isOrderStatusUpdateEventLogged);
            _mockBookshopOrderRepository.Verify(x => x.UpdateOrderStatus(It.IsAny<int>(), It.IsAny<long>(), BookshopOrderStatus.Cancel, PaymentGatewayStatus.Cancel), Times.Once);
            _mockBookshopBasketRepository.Verify(x => x.ExpireBasket(It.IsAny<int>()), Times.Once);
            _mockBookshopMailSender.Verify(x => x.SendIncompleteOrderMail(It.IsAny<BookshopOrderDetails>()), Times.Once);
            _mockUserLevelAccessRightHelper.Verify(x => x.AddAccessOfBooks(It.IsAny<int>(), It.IsAny<ICollection<string>>(), UserLevelAccessAddedFrom.AcademicBookshop), Times.Never);
        }

        /// <summary>
        /// Scenario: Test "ConfirmOrder" method when order payment process failed. 
        /// Expectation: Result should be match with expected result.
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void UpdateOrderWhenPaymentProcessFailedTest()
        {
            //Arrange
            var request = new OrderConfirmationRequest { Status = PaymentGatewayStatus.Fail, UserId = 114907, TrackerId = "e0aa0694-095d-4d44-afd1-9106f456210d" };
            _mockBookshopPaymentCallbackTrackerRepository.Setup(x => x.GetOrderTracking(It.IsAny<int>(), It.IsAny<string>())).Returns(BookshopPaymentCallbackTrackerData);
            _mockBookshopOrderRepository.Setup(x => x.GetOrder(It.IsAny<int>(), It.IsAny<long>())).Returns(BookshopOrderData);
            _mockBookshopOrderItemRepository.Setup(x => x.GetOrderItems(It.IsAny<long>())).Returns(BookshopBasketItems);
            var isOrderStatusUpdateEventLogged = false;
            _mockLogger.Setup(x => x.LogApplicationUsage(It.Is<ApplicationUsageLog>(y => y.EventId == EventType.OrderStatusUpdated))).Callback((ApplicationUsageLog logData) => { isOrderStatusUpdateEventLogged = true; });
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });

            //Act
            var actual = _target.ConfirmOrder(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(OperationStatus.Success, actual.StatusCode);
            Assert.AreEqual(210.71m, actual.OrderTotal);
            Assert.AreEqual("DpZ_AAAB1J8AAAF_YuwIVd7n", actual.IntershopOrderId);
            Assert.AreEqual("NL00018802", actual.CustomerOrderReference);
            Assert.AreEqual("€", actual.OrderCurrency);
            Assert.AreEqual(DateTime.Today.AddHours(5), actual.OrderDate);
            Assert.IsNotNull(actual.BookshopOrderItems);
            Assert.AreEqual(3, actual.BookshopOrderItems.Count);
            Assert.IsTrue(isOrderStatusUpdateEventLogged);
            _mockBookshopOrderRepository.Verify(x => x.UpdateOrderStatus(It.IsAny<int>(), It.IsAny<long>(), BookshopOrderStatus.Fail, PaymentGatewayStatus.Fail), Times.Once);
            _mockBookshopBasketRepository.Verify(x => x.ExpireBasket(It.IsAny<int>()), Times.Once);
            _mockBookshopMailSender.Verify(x => x.SendIncompleteOrderMail(It.IsAny<BookshopOrderDetails>()), Times.Once);
            _mockUserLevelAccessRightHelper.Verify(x => x.AddAccessOfBooks(It.IsAny<int>(), It.IsAny<ICollection<string>>(), UserLevelAccessAddedFrom.AcademicBookshop), Times.Never);
        }

        /// <summary>
        /// Scenario: Test "ConfirmOrder" method when order payment process successfully completed. 
        /// Expectation: Result should be match with expected result.
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void UpdateOrderWhenPaymentSuccessTest()
        {
            //Arrange
            var actualProductsAccessGiven = new List<string>();
            var request = new OrderConfirmationRequest { Status = PaymentGatewayStatus.Success, UserId = 114907, TrackerId = "e0aa0694-095d-4d44-afd1-9106f456210d" };
            _mockBookshopPaymentCallbackTrackerRepository.Setup(x => x.GetOrderTracking(It.IsAny<int>(), It.IsAny<string>())).Returns(BookshopPaymentCallbackTrackerData);
            _mockBookshopOrderRepository.Setup(x => x.GetOrder(It.IsAny<int>(), It.IsAny<long>())).Returns(BookshopOrderData);
            _mockBookshopOrderItemRepository.Setup(x => x.GetOrderItems(It.IsAny<long>())).Returns(BookshopBasketItems);
            _mockBookshopBasketRepository.Setup(x => x.GetBookshopBasket(It.IsAny<int>())).Returns(IntershopServiceClientTest.BookshopBasket);
            _mockUserLevelAccessRightHelper.Setup(x => x.AddAccessOfBooks(It.IsAny<int>(), It.IsAny<ICollection<string>>(), UserLevelAccessAddedFrom.AcademicBookshop)).Callback((int userId, ICollection<string> products, string requestedFrom) => { actualProductsAccessGiven.AddRange(products); });

            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });
            var actualStatusUpdatedSequence = new List<string>();
            var expectedStatusUpdateSequence = new[] { "SUCCESS_PAYMENT_CONFIRMATION_PENDING", "SUCCESS_PAYMENT_CONFIRMED" };
            _mockLogger.Setup(x => x.LogApplicationUsage(It.Is<ApplicationUsageLog>(y => y.EventId == EventType.OrderStatusUpdated && string.Equals(y.OrderReferenceId, BookshopOrderData.CustomerOrderReference, StringComparison.OrdinalIgnoreCase)))).Callback((ApplicationUsageLog logData) => { actualStatusUpdatedSequence.Add(logData.OrderStatus); });

            var successfullyPlacedOrder = BookshopOrderData;
            successfullyPlacedOrder.Status = BookshopOrderStatus.SuccessWithPaymentConfirmationPending;
            _mockBookshopOrderRepository.Setup(x => x.GetPendingOrders(It.IsAny<ICollection<long>>())).Returns(new List<BookshopOrder> { successfullyPlacedOrder });
            _mockIntershopServiceClient.Setup(x => x.GetOrdersInformation(It.IsAny<ICollection<string>>())).Returns(BookshopOrderStatusInformationWhenOrderPayoutSuccessfully);

            //Act
            var actual = _target.ConfirmOrder(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(OperationStatus.Success, actual.StatusCode);
            Assert.AreEqual(210.71m, actual.OrderTotal);
            Assert.AreEqual("DpZ_AAAB1J8AAAF_YuwIVd7n", actual.IntershopOrderId);
            Assert.AreEqual("NL00018802", actual.CustomerOrderReference);
            Assert.AreEqual("€", actual.OrderCurrency);
            Assert.AreEqual(DateTime.Today.AddHours(5), actual.OrderDate);
            Assert.IsNotNull(actual.BookshopOrderItems);
            Assert.AreEqual(3, actual.BookshopOrderItems.Count);
            Assert.IsTrue(actualProductsAccessGiven.Count == 3);
            Assert.AreEqual(2, actualStatusUpdatedSequence.Count);
            CollectionAssert.AreEqual(expectedStatusUpdateSequence, actualStatusUpdatedSequence.ToArray());
            CollectionAssert.AreEqual(new[] { "9789027131423", "9789027131843", "9789027131546" }, actualProductsAccessGiven.ToArray());
            _mockBookshopBasketItemRepository.Verify(x => x.Delete(IntershopServiceClientTest.BookshopBasket.Id), Times.Once);
            _mockBookshopBasketRepository.Verify(x => x.Delete(IntershopServiceClientTest.BookshopBasket.Id), Times.Once);
            _mockBookshopBasketRepository.Verify(x => x.ExpireBasket(It.IsAny<int>()), Times.Never);
            _mockBookshopOrderRepository.Verify(x => x.UpdateOrderStatus(BookshopPaymentCallbackTrackerData.UserId, BookshopPaymentCallbackTrackerData.BookshopOrderId, BookshopOrderStatus.SuccessWithPaymentConfirmationPending, PaymentGatewayStatus.Success), Times.Once);
            _mockUserLevelAccessRightHelper.Verify(x => x.AddAccessOfBooks(It.IsAny<int>(), It.IsAny<ICollection<string>>(), UserLevelAccessAddedFrom.AcademicBookshop), Times.Once);
            _mockBookshopMailSender.Verify(x => x.SendPaymentConfirmationMail(It.IsAny<BookshopOrderDetails>()), Times.Once);
            _mockLogger.Verify(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>()), Times.Exactly(2));
        }

        /// <summary>
        /// Scenario: Test "ConfirmOrder" method when order payment process successfully completed but later on service provider confirmed it status as failed. 
        /// Expectation: Result should be match with expected result.
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void UpdateOrderWhenServiceProviderConfirmedAsFailedOrderTest()
        {
            //Arrange
            var actualProductsAccessGiven = new List<string>();
            var request = new OrderConfirmationRequest { Status = PaymentGatewayStatus.Success, UserId = 114907, TrackerId = "e0aa0694-095d-4d44-afd1-9106f456210d" };
            _mockBookshopPaymentCallbackTrackerRepository.Setup(x => x.GetOrderTracking(It.IsAny<int>(), It.IsAny<string>())).Returns(BookshopPaymentCallbackTrackerData);
            _mockBookshopOrderRepository.Setup(x => x.GetOrder(It.IsAny<int>(), It.IsAny<long>())).Returns(BookshopOrderData);
            _mockBookshopOrderItemRepository.Setup(x => x.GetOrderItems(It.IsAny<long>())).Returns(BookshopBasketItems);
            _mockBookshopBasketRepository.Setup(x => x.GetBookshopBasket(It.IsAny<int>())).Returns(IntershopServiceClientTest.BookshopBasket);
            _mockUserLevelAccessRightHelper.Setup(x => x.AddAccessOfBooks(It.IsAny<int>(), It.IsAny<ICollection<string>>(), UserLevelAccessAddedFrom.AcademicBookshop)).Callback((int userId, ICollection<string> products, string requestedFrom) => { actualProductsAccessGiven.AddRange(products); });

            var updatedBookshopOrder = BookshopOrderData;
            updatedBookshopOrder.Status = BookshopOrderStatus.SuccessWithPaymentConfirmationPending;
            _mockBookshopOrderRepository.Setup(x => x.GetPendingOrders(It.IsAny<ICollection<long>>())).Returns(new List<BookshopOrder> { updatedBookshopOrder });
            _mockIntershopServiceClient.Setup(x => x.GetOrdersInformation(It.IsAny<ICollection<string>>())).Returns(FailBookshopOrderStatusInformation);
            _mockBookshopOrderRepository.Setup(x => x.GetOrder(It.IsAny<int>(), BookshopOrderData.Id)).Returns(updatedBookshopOrder);

            var orderOneItems = BookshopBasketItems;
            orderOneItems.Each(x => x.BookshopOrderId = BookshopOrderData.Id);
            _mockBookshopOrderItemRepository.Setup(x => x.GetOrderItems(BookshopOrderData.Id)).Returns(orderOneItems);
            _mockBookshopOrderRepository.Setup(x => x.GetOrderStatus(BookshopOrderData.UserId, BookshopOrderData.Id)).Returns(BookshopOrderStatus.Cancel);
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });

            //Act
            var actual = _target.ConfirmOrder(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(OperationStatus.Success, actual.StatusCode);
            Assert.AreEqual(PaymentGatewayStatus.Cancel, actual.OrderStatus);
            Assert.AreEqual(210.71m, actual.OrderTotal);
            Assert.AreEqual("DpZ_AAAB1J8AAAF_YuwIVd7n", actual.IntershopOrderId);
            Assert.AreEqual("NL00018802", actual.CustomerOrderReference);
            Assert.AreEqual("€", actual.OrderCurrency);
            Assert.IsNotNull(actual.BookshopOrderItems);
            Assert.AreEqual(3, actual.BookshopOrderItems.Count);
            Assert.IsTrue(actualProductsAccessGiven.Count == 3);
            CollectionAssert.AreEqual(new[] { "9789027131423", "9789027131843", "9789027131546" }, actualProductsAccessGiven.ToArray());
            _mockBookshopBasketItemRepository.Verify(x => x.Delete(IntershopServiceClientTest.BookshopBasket.Id), Times.Once);
            _mockBookshopBasketRepository.Verify(x => x.Delete(IntershopServiceClientTest.BookshopBasket.Id), Times.Once);
            _mockBookshopBasketRepository.Verify(x => x.ExpireBasket(It.IsAny<int>()), Times.Never);
            _mockBookshopOrderRepository.Verify(x => x.UpdateOrderStatus(BookshopPaymentCallbackTrackerData.UserId, BookshopPaymentCallbackTrackerData.BookshopOrderId, BookshopOrderStatus.SuccessWithPaymentConfirmationPending, PaymentGatewayStatus.Success), Times.Once);
            _mockUserLevelAccessRightHelper.Verify(x => x.AddAccessOfBooks(It.IsAny<int>(), It.IsAny<ICollection<string>>(), UserLevelAccessAddedFrom.AcademicBookshop), Times.Once);
            _mockBookshopMailSender.Verify(x => x.SendPaymentConfirmationMail(It.IsAny<BookshopOrderDetails>()), Times.Once);
            _mockUserLevelAccessRightHelper.Verify(x => x.DeleteAccessOfBooks(BookshopPaymentCallbackTrackerData.UserId, It.IsAny<ICollection<string>>(), UserLevelAccessAddedFrom.AcademicBookshop), Times.Once);
            _mockBookshopMailSender.Verify(x => x.SendPaymentFailedEmail(It.IsAny<BookshopOrderDetails>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test "ConfirmOrder" method when order payment process successfully completed but later on service provider confirmed order with payment canceled. 
        /// Expectation: Result should be match with expected result.
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void UpdateOrderWhenServiceProviderConfirmedAsPaymentCanceledOrderTest()
        {
            //Arrange
            var actualProductsAccessGiven = new List<string>();
            var request = new OrderConfirmationRequest { Status = PaymentGatewayStatus.Success, UserId = 114907, TrackerId = "e0aa0694-095d-4d44-afd1-9106f456210d" };
            _mockBookshopPaymentCallbackTrackerRepository.Setup(x => x.GetOrderTracking(It.IsAny<int>(), It.IsAny<string>())).Returns(BookshopPaymentCallbackTrackerData);
            _mockBookshopOrderRepository.Setup(x => x.GetOrder(It.IsAny<int>(), It.IsAny<long>())).Returns(BookshopOrderData);
            _mockBookshopOrderItemRepository.Setup(x => x.GetOrderItems(It.IsAny<long>())).Returns(BookshopBasketItems);
            _mockBookshopBasketRepository.Setup(x => x.GetBookshopBasket(It.IsAny<int>())).Returns(IntershopServiceClientTest.BookshopBasket);
            _mockUserLevelAccessRightHelper.Setup(x => x.AddAccessOfBooks(It.IsAny<int>(), It.IsAny<ICollection<string>>(), UserLevelAccessAddedFrom.AcademicBookshop)).Callback((int userId, ICollection<string> products, string requestedFrom) => { actualProductsAccessGiven.AddRange(products); });

            var updatedBookshopOrder = BookshopOrderData;
            updatedBookshopOrder.Status = BookshopOrderStatus.SuccessWithPaymentConfirmationPending;
            _mockBookshopOrderRepository.Setup(x => x.GetPendingOrders(It.IsAny<ICollection<long>>())).Returns(new List<BookshopOrder> { updatedBookshopOrder });
            _mockIntershopServiceClient.Setup(x => x.GetOrdersInformation(It.IsAny<ICollection<string>>())).Returns(PaymentCancelBookshopOrderStatusInformation);
            _mockBookshopOrderRepository.Setup(x => x.GetOrder(It.IsAny<int>(), BookshopOrderData.Id)).Returns(updatedBookshopOrder);

            var orderOneItems = BookshopBasketItems;
            orderOneItems.Each(x => x.BookshopOrderId = BookshopOrderData.Id);
            _mockBookshopOrderItemRepository.Setup(x => x.GetOrderItems(BookshopOrderData.Id)).Returns(orderOneItems);
            _mockBookshopOrderRepository.Setup(x => x.GetOrderStatus(BookshopOrderData.UserId, BookshopOrderData.Id)).Returns(BookshopOrderStatus.Cancel);
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });

            //Act
            var actual = _target.ConfirmOrder(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(OperationStatus.Success, actual.StatusCode);
            Assert.AreEqual(PaymentGatewayStatus.Cancel, actual.OrderStatus);
            Assert.AreEqual(210.71m, actual.OrderTotal);
            Assert.AreEqual("DpZ_AAAB1J8AAAF_YuwIVd7n", actual.IntershopOrderId);
            Assert.AreEqual("NL00018802", actual.CustomerOrderReference);
            Assert.AreEqual("€", actual.OrderCurrency);
            Assert.IsNotNull(actual.BookshopOrderItems);
            Assert.AreEqual(3, actual.BookshopOrderItems.Count);
            Assert.IsTrue(actualProductsAccessGiven.Count == 3);
            CollectionAssert.AreEqual(new[] { "9789027131423", "9789027131843", "9789027131546" }, actualProductsAccessGiven.ToArray());
            _mockBookshopBasketItemRepository.Verify(x => x.Delete(IntershopServiceClientTest.BookshopBasket.Id), Times.Once);
            _mockBookshopBasketRepository.Verify(x => x.Delete(IntershopServiceClientTest.BookshopBasket.Id), Times.Once);
            _mockBookshopBasketRepository.Verify(x => x.ExpireBasket(It.IsAny<int>()), Times.Never);
            _mockBookshopOrderRepository.Verify(x => x.UpdateOrderStatus(BookshopPaymentCallbackTrackerData.UserId, BookshopPaymentCallbackTrackerData.BookshopOrderId, BookshopOrderStatus.SuccessWithPaymentConfirmationPending, BookshopPaymentCallbackTrackerData.AcknowledgeStatus), Times.Once);
            _mockUserLevelAccessRightHelper.Verify(x => x.AddAccessOfBooks(It.IsAny<int>(), It.IsAny<ICollection<string>>(), It.IsAny<string>()), Times.Once);
            _mockBookshopMailSender.Verify(x => x.SendPaymentConfirmationMail(It.IsAny<BookshopOrderDetails>()), Times.Once);
            _mockUserLevelAccessRightHelper.Verify(x => x.DeleteAccessOfBooks(BookshopPaymentCallbackTrackerData.UserId, It.IsAny<ICollection<string>>(), It.IsAny<string>()), Times.Once);
            _mockBookshopOrderRepository.Verify(x => x.UpdateOrderStatus(BookshopPaymentCallbackTrackerData.UserId, BookshopPaymentCallbackTrackerData.BookshopOrderId, BookshopOrderStatus.SuccessWithPaymentConfirmationPending, PaymentGatewayStatus.Success), Times.Once);
            _mockUserLevelAccessRightHelper.Verify(x => x.AddAccessOfBooks(It.IsAny<int>(), It.IsAny<ICollection<string>>(), UserLevelAccessAddedFrom.AcademicBookshop), Times.Once);
            _mockBookshopMailSender.Verify(x => x.SendPaymentConfirmationMail(It.IsAny<BookshopOrderDetails>()), Times.Once);
            _mockUserLevelAccessRightHelper.Verify(x => x.DeleteAccessOfBooks(BookshopPaymentCallbackTrackerData.UserId, It.IsAny<ICollection<string>>(), UserLevelAccessAddedFrom.AcademicBookshop), Times.Once);
            _mockBookshopMailSender.Verify(x => x.SendPaymentFailedEmail(It.IsAny<BookshopOrderDetails>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test "UpdateOrderStatus" method without any parameter. 
        /// Expectation: Result should be match with expected result.
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void UpdateOrderStatusTest()
        {
            //Arrange
            _mockBookshopOrderRepository.Setup(x => x.GetPendingOrders(It.IsAny<ICollection<long>>())).Returns(BookshopOrders);
            _mockIntershopServiceClient.Setup(x => x.GetOrdersInformation(It.IsAny<ICollection<string>>())).Returns(BookshopOrderStatusInformation);

            var updatedBookshopOrderOne = BookshopOrders.ElementAt(0);
            updatedBookshopOrderOne.Status = BookshopOrderStatus.SuccessWithPaymentConfirmed;
            _mockBookshopOrderRepository.Setup(x => x.GetOrder(It.IsAny<int>(), updatedBookshopOrderOne.Id)).Returns(updatedBookshopOrderOne);

            var orderOneItems = BookshopBasketItems;
            orderOneItems.Each(x => x.BookshopOrderId = updatedBookshopOrderOne.Id);
            _mockBookshopOrderItemRepository.Setup(x => x.GetOrderItems(updatedBookshopOrderOne.Id)).Returns(orderOneItems);

            var updatedBookshopOrderTwo = BookshopOrders.ElementAt(1);
            updatedBookshopOrderOne.Status = BookshopOrderStatus.SuccessWithPaymentConfirmed;
            _mockBookshopOrderRepository.Setup(x => x.GetOrder(It.IsAny<int>(), updatedBookshopOrderTwo.Id)).Returns(updatedBookshopOrderTwo);

            var orderTwoItems = BookshopBasketItems;
            orderTwoItems.Each(x => x.BookshopOrderId = updatedBookshopOrderTwo.Id);
            _mockBookshopOrderItemRepository.Setup(x => x.GetOrderItems(updatedBookshopOrderTwo.Id)).Returns(orderTwoItems);

            var updatedBookshopOrderThree = BookshopOrders.ElementAt(2);
            updatedBookshopOrderThree.Status = BookshopOrderStatus.Cancel;
            _mockBookshopOrderRepository.Setup(x => x.GetOrder(It.IsAny<int>(), updatedBookshopOrderThree.Id)).Returns(updatedBookshopOrderThree);

            var orderThreeItems = BookshopBasketItems;
            orderThreeItems.Each(x => x.BookshopOrderId = updatedBookshopOrderThree.Id);
            _mockBookshopOrderItemRepository.Setup(x => x.GetOrderItems(updatedBookshopOrderThree.Id)).Returns(orderThreeItems);
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });

            //Act
            var actual = _target.UpdateOrderStatus(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual);
            _mockBookshopOrderRepository.Verify(x => x.UpdateOrderStatus(It.IsAny<long>(), It.IsAny<string>(), It.IsAny<string>(), true), Times.Exactly(2));
            _mockBookshopOrderRepository.Verify(x => x.UpdateOrderStatus(It.IsAny<long>(), It.IsAny<string>(), IntershopOrderStatus.Pending, false), Times.Exactly(1));
            _mockBookshopMailSender.Verify(x => x.SendPaymentConfirmationMail(It.Is<BookshopOrderDetails>(y => string.Equals(y.OrderNumber, "NL00018802", StringComparison.Ordinal))), Times.Once);
            _mockBookshopMailSender.Verify(x => x.SendIncompleteOrderMail(It.Is<BookshopOrderDetails>(y => string.Equals(y.OrderNumber, "NL00018805", StringComparison.Ordinal))), Times.Once);
            _mockBookshopMailSender.Verify(x => x.SendIncompleteOrderMail(It.Is<BookshopOrderDetails>(y => string.Equals(y.OrderNumber, "NL00018803", StringComparison.Ordinal))), Times.Once);
            _mockLogger.Verify(x => x.LogApplicationUsage(It.Is<ApplicationUsageLog>(y => y.EventId == EventType.OrderStatusUpdated)), Times.Exactly(3));
        }

        /// <summary>
        /// Scenario: Test "UpdateOrderStatus" method without any parameter. 
        /// Expectation: Result should be match with expected result.
        ///</summary>
        [TestMethod]
        public void UpdateOrderStatusWhenBadRequestTest()
        {
            //Arrange
            _mockBookshopOrderRepository.Setup(x => x.GetPendingOrders(It.IsAny<ICollection<long>>())).Returns(BookshopOrders);
            _mockIntershopServiceClient.Setup(x => x.GetOrdersInformation(It.IsAny<ICollection<string>>())).Returns(new BookshopOrderStatusInformation { ResponseStatus = OperationStatus.InvalidRequest });

            //Act
            var actual = _target.UpdateOrderStatus(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(OperationStatus.InvalidRequest, actual);
            _mockBookshopOrderRepository.Verify(x => x.UpdateOrderStatus(It.IsAny<long>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<bool>()), Times.Never);
        }

        #endregion

        #region Test Data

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

        /// <summary>
        /// Gets the bookshop payment callback tracker data.
        /// </summary>
        /// <value>
        /// The bookshop payment callback tracker data.
        /// </value>
        private static BookshopPaymentCallbackTracker BookshopPaymentCallbackTrackerData => new BookshopPaymentCallbackTracker { Id = 1, UserId = 114907, BookshopOrderId = 1001, IntershopBasketId = "D85_AAABcooAAAGAfO8ITju7", TrackId = "e0aa0694-095d-4d44-afd1-9106f456210d", IntershopOrderId = "DpZ_AAAB1J8AAAF_YuwIVd7n", CreatedOn = DateTime.Now.AddMinutes(-10), AcknowledgedOn = DateTime.Now, AcknowledgeStatus = PaymentGatewayStatus.Success };

        /// <summary>
        /// Gets the bookshop order.
        /// </summary>
        /// <value>
        /// The bookshop order.
        /// </value>
        private static BookshopOrder BookshopOrderData => new BookshopOrder { Id = 1001, UserId = 114907, EmailAddress = "manish.solanki@legal.comx", IntershopOrderId = "DpZ_AAAB1J8AAAF_YuwIVd7n", CustomerOrderReference = "NL00018802", PaymentProviderId = "INGBNL2A", PaymentProviderName = "ING", Tax = 17.4m, Discount = 3.9m, OrderTotal = 210.71m, OrderCurrency = "€", Status = IntershopOrderStatus.Pending, OrderDate = DateTime.Today.AddHours(5), IsConfirmedByIntershop = false };

        /// <summary>
        /// Sets the bookshop orders.
        /// </summary>
        /// <value>
        /// The bookshop orders.
        /// </value>
        private static ICollection<BookshopOrder> BookshopOrders => new List<BookshopOrder>
        {
            BookshopOrderData,
            new BookshopOrder {Id = 1002, UserId = 114907, EmailAddress = "manish.solanki@legal.comx", IntershopOrderId = "ajV_AAABVPIAAAGACR9jctuf", CustomerOrderReference = "NL00018805", PaymentProviderId = "INGBNL2A", PaymentProviderName = "ING", Tax = 17.4m, Discount = 3.9m, OrderTotal = 210.71m, OrderCurrency = "€", Status = IntershopOrderStatus.Pending, OrderDate = DateTime.Today.AddHours(5), IsConfirmedByIntershop = false},
            OutdatedBookshopOrder
        };

        /// <summary>
        /// Sets the outdated bookshop order.
        /// </summary>
        /// <value>
        /// The outdated bookshop order.
        /// </value>
        private static BookshopOrder OutdatedBookshopOrder => new BookshopOrder { Id = 1003, UserId = 114907, EmailAddress = "manish.solanki@legal.comx", IntershopOrderId = "cYR_AAAB1n0AAAGAizBjcttx", CustomerOrderReference = "NL00018803", PaymentProviderId = "INGBNL2A", PaymentProviderName = "ING", Tax = 17.4m, Discount = 3.9m, OrderTotal = 210.71m, OrderCurrency = "€", Status = IntershopOrderStatus.Pending, OrderDate = DateTime.Today.AddDays(-16), IsConfirmedByIntershop = false };

        /// <summary>
        /// Gets the bookshop order status information.
        /// </summary>
        /// <value>
        /// The bookshop order status information.
        /// </value>
        private static BookshopOrderStatusInformation BookshopOrderStatusInformation
        {
            get
            {
                var bookshopOrderStatusInformation = new BookshopOrderStatusInformation { ResponseStatus = OperationStatus.Success };
                bookshopOrderStatusInformation.Orders.Add(new OrderInformation { IntershopOrderId = "DpZ_AAAB1J8AAAF_YuwIVd7n", Status = IntershopOrderStatus.New });
                bookshopOrderStatusInformation.Orders.Add(new OrderInformation { IntershopOrderId = "ajV_AAABVPIAAAGACR9jctuf", Status = IntershopOrderStatus.ManualInterventionNeeded });
                return bookshopOrderStatusInformation;
            }
        }

        /// <summary>
        /// Gets the fail bookshop order status information.
        /// </summary>
        /// <value>
        /// The fail bookshop order status information.
        /// </value>
        private static BookshopOrderStatusInformation FailBookshopOrderStatusInformation
        {
            get
            {
                var bookshopOrderStatusInformation = new BookshopOrderStatusInformation { ResponseStatus = OperationStatus.Success };
                bookshopOrderStatusInformation.Orders.Add(new OrderInformation { IntershopOrderId = "DpZ_AAAB1J8AAAF_YuwIVd7n", Status = IntershopOrderStatus.ManualInterventionNeeded });
                return bookshopOrderStatusInformation;
            }
        }

        /// <summary>
        /// Gets the payment cancel bookshop order status information.
        /// </summary>
        /// <value>
        /// The payment cancel bookshop order status information.
        /// </value>
        private static BookshopOrderStatusInformation PaymentCancelBookshopOrderStatusInformation
        {
            get
            {
                var bookshopOrderStatusInformation = new BookshopOrderStatusInformation { ResponseStatus = OperationStatus.Success };
                bookshopOrderStatusInformation.Orders.Add(new OrderInformation { IntershopOrderId = "DpZ_AAAB1J8AAAF_YuwIVd7n", Status = IntershopOrderStatus.PaymentCanceled });
                return bookshopOrderStatusInformation;
            }
        }

        /// <summary>
        /// Gets the bookshop order status information when order payout successfully.
        /// </summary>
        /// <value>
        /// The bookshop order status information when order payout successfully.
        /// </value>
        private static BookshopOrderStatusInformation BookshopOrderStatusInformationWhenOrderPayoutSuccessfully
        {
            get
            {
                var bookshopOrderStatusInformation = new BookshopOrderStatusInformation { ResponseStatus = OperationStatus.Success };
                bookshopOrderStatusInformation.Orders.Add(new OrderInformation { IntershopOrderId = "DpZ_AAAB1J8AAAF_YuwIVd7n", Status = IntershopOrderStatus.New });
                return bookshopOrderStatusInformation;
            }
        }

        /// <summary>
        /// Gets the bookshop basket items.
        /// </summary>
        /// <value>
        /// The bookshop basket items.
        /// </value>
        private static ICollection<BookshopOrderItem> BookshopBasketItems => new List<BookshopOrderItem>
        {
            new BookshopOrderItem {Id = 1, BookshopOrderId = BookshopOrderData.Id, DocumentId = "8178369", ProductId = "9789027131423", ProductName = "Tuchtrechtspraak voor advocaten - druk: 1 - 1990", Publisher = "Wolters Kluwer", Authors = "Mols, G.P.M.F., Malherbe, V.", RegularPrice = 57.34m, ActualPrice = 57.34m, RegularTotalPrice = 62.5m, ActualTotalPrice = 62.5m, TaxPercentage = 9m, Quantity = 1},
            new BookshopOrderItem {Id = 2, BookshopOrderId = BookshopOrderData.Id, DocumentId = "8178371", ProductId = "9789027131843", ProductName = "Wettelijke limitering van aansprakelijkheid - druk: 1 - 1990", Publisher = "Wolters Kluwer", Authors = "Vries de, F.J.", RegularPrice = 100.87m, ActualPrice = 100.87m, RegularTotalPrice = 109.95m, ActualTotalPrice = 109.95m, TaxPercentage = 9m, Quantity = 1},
            new BookshopOrderItem {Id = 3, BookshopOrderId = BookshopOrderData.Id, DocumentId = "8178372", ProductId = "9789027131546", ProductName = "Vertegenwoordiging van privaatrechtelijke organisatievormen - druk: 1 - 1990", Publisher = "Wolters Kluwer", Authors = "Baggerman, L., Mulder, S.J.A.", RegularPrice = 39m, ActualPrice = 35.1m, RegularTotalPrice = 42.51m, ActualTotalPrice = 38.26m, TaxPercentage = 9m, Quantity = 1}
        };

        /// <summary>
        /// Sets the bookshop order.
        /// </summary>
        /// <value>
        /// The bookshop order.
        /// </value>
        private static BookshopOrder BookshopOrder
        {
            get
            {
                var response = new BookshopOrder
                {
                    Id = 1001,
                    UserId = 115638,
                    EmailAddress = "test.test@li.comx",
                    IntershopOrderId = "xbN_AAAB2kYAAAGAVMRa_ZPu",
                    Status = OperationStatus.Success,
                    CustomerOrderReference = "NL00019501",
                    PaymentProviderId = "BUNQNL2A",
                    PaymentProviderName = "Bunq",
                    Tax = 23.45m,
                    Discount = 0.00m,
                    OrderTotal = 284.00m,
                    OrderDate = new DateTime(2022, 05, 05, 16, 45, 40, 527),
                    OrderCurrency = "€"
                };
                return response;
            }
        }

        /// <summary>
        /// Gets the bookshop order items.
        /// </summary>
        /// <value>
        /// The bookshop order items.
        /// </value>
        private static ICollection<BookshopOrderItem> BookshopOrderItems => new List<BookshopOrderItem>
        {
            new BookshopOrderItem {Id = 1, BookshopOrderId = 1, DocumentId = "8178369", ProductId = "9789027131423", ProductName = "Tuchtrechtspraak voor advocaten - druk: 1 - 1990", Publisher = "Wolters Kluwer", Authors = "Mols, G.P.M.F., Malherbe, V.", RegularPrice = 57.34m, ActualPrice = 57.34m, RegularTotalPrice = 62.5m, ActualTotalPrice = 62.5m, TaxPercentage = 9m, Quantity = 1},
            new BookshopOrderItem {Id = 2, BookshopOrderId = 1, DocumentId = "8178371", ProductId = "9789027131843", ProductName = "Wettelijke limitering van aansprakelijkheid - druk: 1 - 1990", Publisher = "Wolters Kluwer", Authors = "Vries de, F.J.", RegularPrice = 100.87m, ActualPrice = 100.87m, RegularTotalPrice = 109.95m, ActualTotalPrice = 109.95m, TaxPercentage = 9m, Quantity = 1},
            new BookshopOrderItem {Id = 3, BookshopOrderId = 1, DocumentId = "8178372", ProductId = "9789027131546", ProductName = "Vertegenwoordiging van privaatrechtelijke organisatievormen - druk: 1 - 1990", Publisher = "Wolters Kluwer", Authors = "Baggerman, L., Mulder, S.J.A.", RegularPrice = 39m, ActualPrice = 35.1m, RegularTotalPrice = 42.51m, ActualTotalPrice = 38.26m, TaxPercentage = 9m, Quantity = 1}
        };

        #endregion
    }
}
