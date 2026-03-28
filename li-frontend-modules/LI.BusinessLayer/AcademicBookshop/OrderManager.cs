using AutoMapper;
using LI.BusinessLayer.AcademicBookshop.Data;
using LI.BusinessLayer.AcademicBookshop.Data.Intershop.Response;
using LI.BusinessLayer.Logging;
using LI.BusinessLayer.Logging.Data;
using LI.BusinessLayer.SubSite;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.AcademicBookshop;
using LI.Core.Extensions;
using LI.Data.Repository.AcademicBookshop;
using LI.Logging.Log4NetLogger;
using LI.Model.BusinessModel.AcademicBookshop;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using BookshopOrder = LI.Model.BusinessModel.AcademicBookshop.BookshopOrder;
using OperationStatus = LI.Core.Common.Constants.AcademicBookshop.OperationStatus;

namespace LI.BusinessLayer.AcademicBookshop
{
    /// <summary>
    /// Order manager class
    /// </summary>
    /// <seealso cref="BusinessBase" />
    public class OrderManager : BusinessBase, IOrderManager
    {
        #region Member variables

        /// <summary>
        /// The intershop service client
        /// </summary>
        private readonly IIntershopServiceClient _intershopServiceClient;

        /// <summary>
        /// The bookshop unit of work
        /// </summary>
        private readonly IBookshopUnitOfWork _bookshopUnitOfWork;

        /// <summary>
        /// The bookshop mail sender
        /// </summary>
        private readonly IBookshopMailSender _bookshopMailSender;

        /// <summary>
        /// The user level access rights helper
        /// </summary>
        private readonly IUserLevelAccessRightsHelper _userLevelAccessRightsHelper;

        /// <summary>
        /// The logger
        /// </summary>
        private readonly ILogger _logger;

        /// <summary>
        /// The sub site information
        /// </summary>
        private readonly ISubSiteInformation _subSiteInformation;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="OrderManager" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="intershopServiceClient">The intershop service client.</param>
        /// <param name="bookshopMailSender">The bookshop mail sender.</param>
        /// <param name="userLevelAccessRightsHelper">The user level access rights helper.</param>
        /// <param name="bookshopUnitOfWork">The bookshop unit of work.</param>
        /// <param name="logger">The logger.</param>
        /// <param name="subSiteInformation">The sub site information.</param>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "intershop")]
        public OrderManager(string subSiteCode, IIntershopServiceClient intershopServiceClient, IBookshopMailSender bookshopMailSender, IUserLevelAccessRightsHelper userLevelAccessRightsHelper, IBookshopUnitOfWork bookshopUnitOfWork, ILogger logger, ISubSiteInformation subSiteInformation)
        {
            _intershopServiceClient = intershopServiceClient;
            _bookshopMailSender = bookshopMailSender;
            _userLevelAccessRightsHelper = userLevelAccessRightsHelper;
            _bookshopUnitOfWork = bookshopUnitOfWork;
            _logger = logger;
            _subSiteInformation = subSiteInformation;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Called when sub site code changed.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        public override void OnSubSiteCodeChange(string subSiteCode)
        {
            base.OnSubSiteCodeChange(subSiteCode);
            _intershopServiceClient.SubSiteCode = subSiteCode;
            _bookshopMailSender.SubSiteCode = subSiteCode;
            _userLevelAccessRightsHelper.SubSiteCode = subSiteCode;
            _logger.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _intershopServiceClient.UiCultureCode = uiCultureCode;
            _bookshopMailSender.UiCultureCode = uiCultureCode;
            _userLevelAccessRightsHelper.UiCultureCode = uiCultureCode;
            _logger.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Pays the order.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="bankCode">The bank code.</param>
        /// <returns>
        /// Returns the payment response.
        /// </returns>
        public InitializePaymentResponse PayOrder(int userId, string bankCode)
        {
            var response = new InitializePaymentResponse { Status = OperationStatus.InvalidRequest };
            if (userId > 0 && !string.IsNullOrWhiteSpace(bankCode))
            {
                _intershopServiceClient.UserId = userId;
                response = _intershopServiceClient.PayOrder(bankCode);
                if (response != null && string.Equals(response.Status, OperationStatus.Success, StringComparison.OrdinalIgnoreCase) && response.BookshopOrderId > 0)
                {
                    var orderDetails = _bookshopUnitOfWork.BookshopOrderRepository.GetOrder(userId, response.BookshopOrderId);
                    if (orderDetails != null)
                    {
                        var bookshopOrderDetails = Mapper.Map<LI.Data.Entity.BookshopOrder, BookshopOrderDetails>(orderDetails);
                        var orderItems = _bookshopUnitOfWork.BookshopOrderItemRepository.GetOrderItems(orderDetails.Id);
                        if (orderItems.HasItem())
                        {
                            bookshopOrderDetails.BookshopOrderItems.AddRange(Mapper.Map<ICollection<LI.Data.Entity.BookshopOrderItem>, ICollection<Data.BookshopOrderItem>>(orderItems));
                        }
                        _bookshopMailSender.SendOrderConfirmationMail(bookshopOrderDetails);
                        LogOrderPaymentDetails(userId, bankCode, orderDetails, orderItems);
                    }
                }
            }
            return response;
        }

        /// <summary>
        /// Confirms the order.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Return order confirmation details
        /// </returns>
        public BookshopOrder ConfirmOrder(OrderConfirmationRequest request)
        {
            var bookshopOrder = new BookshopOrder { StatusCode = OperationStatus.InvalidRequest };
            if (request != null && request.UserId > 0 && !string.IsNullOrWhiteSpace(request.TrackerId) && !string.IsNullOrWhiteSpace(request.Status))
            {
                bookshopOrder.OrderStatus = request.Status;
                var orderTracking = _bookshopUnitOfWork.BookshopPaymentCallbackTrackerRepository.GetOrderTracking(request.UserId, request.TrackerId);
                if (orderTracking != null && orderTracking.AcknowledgedOn.HasValue)
                {
                    bookshopOrder = GetBookshopOrder(orderTracking.BookshopOrderId, request.UserId);
                    if (bookshopOrder?.BookshopOrderItems != null && bookshopOrder.BookshopOrderItems.Count > 0)
                    {
                        UpdateOrderStatus(orderTracking.UserId, orderTracking.BookshopOrderId, request.Status, bookshopOrder.CustomerOrderReference);
                        if (string.Equals(request.Status, PaymentGatewayStatus.Success, StringComparison.OrdinalIgnoreCase))
                        {
                            DeleteBasket(request.UserId);
                            AddAccessOfBooks(request.UserId, bookshopOrder);
                            SendPaymentConfirmationMail(bookshopOrder);
                            UpdateOrderStatusFromServiceProvider(new List<long> { orderTracking.BookshopOrderId });
                            var orderStatus = _bookshopUnitOfWork.BookshopOrderRepository.GetOrderStatus(request.UserId, orderTracking.BookshopOrderId);
                            if (!string.IsNullOrWhiteSpace(orderStatus) && string.Equals(BookshopOrderStatus.Cancel, orderStatus, StringComparison.OrdinalIgnoreCase))
                            {
                                bookshopOrder.OrderStatus = PaymentGatewayStatus.Cancel;
                            }
                        }
                        else
                        {
                            ResetUserBasket(request.UserId);
                            bookshopOrder.OrderStatus = request.Status;
                            SendIncompleteOrderEmail(bookshopOrder);
                        }
                        bookshopOrder.StatusCode = OperationStatus.Success;
                    }
                }
            }
            return bookshopOrder;
        }

        /// <summary>
        /// Updates the orders status by communicating service provider for the latest status of order.
        /// </summary>
        /// <param name="bookshopOrderIds">The bookshop order ids.</param>
        /// <returns>
        /// Return status of updating orders status
        /// </returns>
        public string UpdateOrderStatus(ICollection<long> bookshopOrderIds)
        {
            return UpdateOrderStatusFromServiceProvider(bookshopOrderIds);
        }

        /// <summary>
        /// Updates the order status from service provider.
        /// </summary>
        /// <param name="bookshopOrderIds">The bookshop order ids.</param>
        /// <returns>Return status of updating orders status</returns>
        private string UpdateOrderStatusFromServiceProvider(ICollection<long> bookshopOrderIds)
        {
            var status = ResponseStatus.NoDataFound;
            var pendingBookshopOrders = _bookshopUnitOfWork.BookshopOrderRepository.GetPendingOrders(bookshopOrderIds);
            if (pendingBookshopOrders != null && pendingBookshopOrders.Count > 0)
            {
                var ordersStatusInformation = _intershopServiceClient.GetOrdersInformation(pendingBookshopOrders.Select(x => x.IntershopOrderId).ToList());
                if (ordersStatusInformation != null)
                {
                    if (string.Equals(ordersStatusInformation.ResponseStatus, OperationStatus.Success, StringComparison.OrdinalIgnoreCase))
                    {
                        var successStatues = new[] { IntershopOrderStatus.New, IntershopOrderStatus.InProgress, IntershopOrderStatus.ExportFailed };
                        foreach (var pendingOrder in pendingBookshopOrders)
                        {
                            var intershopOrder = ordersStatusInformation.Orders.FirstOrDefault(x => string.Equals(x.IntershopOrderId, pendingOrder.IntershopOrderId, StringComparison.OrdinalIgnoreCase));
                            if (intershopOrder != null)
                            {
                                SyncNewOrderStatus(successStatues, intershopOrder, pendingOrder);
                            }
                            else if (string.Equals(BookshopOrderStatus.Pending, pendingOrder.Status, StringComparison.OrdinalIgnoreCase) && (DateTime.Today - pendingOrder.OrderDate.Date).TotalDays > 15)
                            {
                                ProcessOutdatedUserOrder(pendingOrder);
                            }
                        }
                        status = ResponseStatus.Success;
                    }
                    else
                    {
                        status = ordersStatusInformation.ResponseStatus;
                        ApplicationLogManager.Logger.Warn(string.Format(CultureInfo.InvariantCulture, "Intershop service status of endpoint to update bookshop order status is {0}.", status));
                    }
                }
            }
            return status;
        }

        /// <summary>
        /// Processes the outdated user order.
        /// </summary>
        /// <param name="pendingOrder">The pending order.</param>
        private void ProcessOutdatedUserOrder(LI.Data.Entity.BookshopOrder pendingOrder)
        {
            UpdateOrderStatus(pendingOrder, BookshopOrderStatus.Fail, IntershopOrderStatus.Pending, false);
            var userBookshopOrder = GetBookshopOrder(pendingOrder.Id, pendingOrder.UserId);
            if (userBookshopOrder?.BookshopOrderItems != null && userBookshopOrder.BookshopOrderItems.Count > 0)
            {
                userBookshopOrder.OrderStatus = PaymentGatewayStatus.Fail;
                SendIncompleteOrderEmail(userBookshopOrder);
            }
        }

        /// <summary>
        /// Synchronizes the new order status.
        /// </summary>
        /// <param name="successStatues">The success statues.</param>
        /// <param name="intershopOrder">The intershop order.</param>
        /// <param name="pendingOrder">The pending order.</param>
        private void SyncNewOrderStatus(ICollection<string> successStatues, OrderInformation intershopOrder, LI.Data.Entity.BookshopOrder pendingOrder)
        {
            var bookshopOrderStatus = string.Empty;
            if (successStatues.ContainsWithoutCase(intershopOrder.Status))
            {
                bookshopOrderStatus = BookshopOrderStatus.SuccessWithPaymentConfirmed;
            }
            else if (string.Equals(intershopOrder.Status, IntershopOrderStatus.PaymentCanceled, StringComparison.OrdinalIgnoreCase) || string.Equals(intershopOrder.Status, IntershopOrderStatus.ManualInterventionNeeded, StringComparison.OrdinalIgnoreCase))
            {
                bookshopOrderStatus = BookshopOrderStatus.Cancel;
            }

            if (!string.IsNullOrWhiteSpace(bookshopOrderStatus))
            {
                UpdateOrderStatus(pendingOrder, bookshopOrderStatus, intershopOrder.Status, true);
                var userBookshopOrder = GetBookshopOrder(pendingOrder.Id, pendingOrder.UserId);
                if (userBookshopOrder?.BookshopOrderItems != null && userBookshopOrder.BookshopOrderItems.Count > 0)
                {
                    if (string.Equals(BookshopOrderStatus.Pending, pendingOrder.Status, StringComparison.OrdinalIgnoreCase))
                    {
                        if (string.Equals(bookshopOrderStatus, BookshopOrderStatus.SuccessWithPaymentConfirmed, StringComparison.OrdinalIgnoreCase))
                        {
                            AddAccessOfBooks(pendingOrder.UserId, userBookshopOrder);
                            SendPaymentConfirmationMail(userBookshopOrder);
                        }
                        else if (string.Equals(bookshopOrderStatus, BookshopOrderStatus.Cancel, StringComparison.OrdinalIgnoreCase))
                        {
                            userBookshopOrder.OrderStatus = PaymentGatewayStatus.Cancel;
                            SendIncompleteOrderEmail(userBookshopOrder);
                        }
                    }
                    else if (string.Equals(BookshopOrderStatus.SuccessWithPaymentConfirmationPending, pendingOrder.Status, StringComparison.OrdinalIgnoreCase) && string.Equals(bookshopOrderStatus, BookshopOrderStatus.Cancel, StringComparison.OrdinalIgnoreCase))
                    {
                        DeleteAccessOfBooks(pendingOrder.UserId, userBookshopOrder);
                        SendPaymentFailedEmail(userBookshopOrder);
                    }
                }
            }
        }

        /// <summary>
        /// Adds the access of books.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="bookshopOrder">The bookshop order.</param>
        private void AddAccessOfBooks(int userId, BookshopOrder bookshopOrder)
        {
            var productIds = bookshopOrder.BookshopOrderItems.Select(x => x.Isbn).ToList();
            if (productIds.Count > 0)
            {
                _userLevelAccessRightsHelper.AddAccessOfBooks(userId, productIds, UserLevelAccessAddedFrom.AcademicBookshop);
            }
        }

        /// <summary>
        /// Delete the access of books.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="bookshopOrder">The bookshop order.</param>
        private void DeleteAccessOfBooks(int userId, BookshopOrder bookshopOrder)
        {
            var productIds = bookshopOrder.BookshopOrderItems.Select(x => x.Isbn).ToList();
            if (productIds.Count > 0)
            {
                _userLevelAccessRightsHelper.DeleteAccessOfBooks(userId, productIds, UserLevelAccessAddedFrom.AcademicBookshop);
            }
        }

        /// <summary>
        /// Resets the user basket.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        private void ResetUserBasket(int userId)
        {
            _bookshopUnitOfWork.BookshopBasketRepository.ExpireBasket(userId);
        }

        /// <summary>
        /// Gets the bookshop order details.
        /// </summary>
        /// <param name="bookshopOrderId">The bookshop order identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Return bookshop order details
        /// </returns>
        private BookshopOrder GetBookshopOrder(long bookshopOrderId, int userId)
        {
            BookshopOrder bookshopOrderDetails = null;
            var orderDetails = _bookshopUnitOfWork.BookshopOrderRepository.GetOrder(userId, bookshopOrderId);
            if (orderDetails != null)
            {
                var orderItems = _bookshopUnitOfWork.BookshopOrderItemRepository.GetOrderItems(orderDetails.Id);
                if (orderItems != null && orderItems.Count > 0)
                {
                    bookshopOrderDetails = Mapper.Map<LI.Data.Entity.BookshopOrder, BookshopOrder>(orderDetails);
                    if (bookshopOrderDetails != null)
                    {
                        var bookshopOrderItems = Mapper.Map<ICollection<LI.Data.Entity.BookshopOrderItem>, ICollection<Model.BusinessModel.AcademicBookshop.BookshopOrderItem>>(orderItems);
                        if (bookshopOrderItems != null && bookshopOrderItems.Count > 0)
                        {
                            bookshopOrderDetails.BookshopOrderItems.AddRange(bookshopOrderItems);
                        }
                    }
                }
            }
            return bookshopOrderDetails;
        }

        /// <summary>
        /// Deletes the basket.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        private void DeleteBasket(int userId)
        {
            var basket = _bookshopUnitOfWork.BookshopBasketRepository.GetBookshopBasket(userId);
            if (basket != null && basket.Id > 0)
            {
                _bookshopUnitOfWork.BookshopBasketItemRepository.Delete(basket.Id);
                _bookshopUnitOfWork.BookshopBasketRepository.Delete(basket.Id);
            }
        }

        /// <summary>
        /// Sends the payment confirmation mail.
        /// </summary>
        /// <param name="bookshopOrder">The bookshop order.</param>
        private void SendPaymentConfirmationMail(BookshopOrder bookshopOrder)
        {
            if (bookshopOrder != null && bookshopOrder.BookshopOrderItems.Count > 0)
            {
                var bookshopOrderDetails = Mapper.Map<BookshopOrder, BookshopOrderDetails>(bookshopOrder);
                if (bookshopOrderDetails != null && bookshopOrderDetails.BookshopOrderItems.Count > 0)
                {
                    _bookshopMailSender.SendPaymentConfirmationMail(bookshopOrderDetails);
                }
            }
        }

        /// <summary>
        /// Updates the order status.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="bookshopOrderId">The bookshop order identifier.</param>
        /// <param name="paymentStatus">The payment status.</param>
        /// <param name="orderNumber">The order number.</param>
        private void UpdateOrderStatus(int userId, long bookshopOrderId, string paymentStatus, string orderNumber)
        {
            var bookshopStatus = string.Empty;
            if (string.Equals(paymentStatus, PaymentGatewayStatus.Success, StringComparison.OrdinalIgnoreCase))
            {
                bookshopStatus = BookshopOrderStatus.SuccessWithPaymentConfirmationPending;
            }
            else if (string.Equals(paymentStatus, PaymentGatewayStatus.Cancel, StringComparison.OrdinalIgnoreCase))
            {
                bookshopStatus = BookshopOrderStatus.Cancel;
            }
            else if (string.Equals(paymentStatus, PaymentGatewayStatus.Fail, StringComparison.OrdinalIgnoreCase))
            {
                bookshopStatus = BookshopOrderStatus.Fail;
            }
            _bookshopUnitOfWork.BookshopOrderRepository.UpdateOrderStatus(userId, bookshopOrderId, bookshopStatus, paymentStatus);
            LogOrderStatusUpdated(userId, bookshopStatus, orderNumber);
        }

        /// <summary>
        /// Updates the order status.
        /// </summary>
        /// <param name="pendingOrder">The pending order.</param>
        /// <param name="bookshopOrderStatus">The bookshop order status.</param>
        /// <param name="intershopOrderStatus">The intershop order status.</param>
        /// <param name="isConfirmedByProvider">if set to <c>true</c> is confirmed by provider.</param>
        private void UpdateOrderStatus(LI.Data.Entity.BookshopOrder pendingOrder, string bookshopOrderStatus, string intershopOrderStatus, bool isConfirmedByProvider)
        {
            _bookshopUnitOfWork.BookshopOrderRepository.UpdateOrderStatus(pendingOrder.Id, bookshopOrderStatus, intershopOrderStatus, isConfirmedByProvider);
            LogOrderStatusUpdated(pendingOrder.UserId, bookshopOrderStatus, pendingOrder.CustomerOrderReference);
        }

        /// <summary>
        /// Sends the incomplete order email.
        /// </summary>
        /// <param name="bookshopOrder">The bookshop order.</param>
        private void SendIncompleteOrderEmail(BookshopOrder bookshopOrder)
        {
            var bookshopOrderDetails = Mapper.Map<BookshopOrder, BookshopOrderDetails>(bookshopOrder);
            _bookshopMailSender.SendIncompleteOrderMail(bookshopOrderDetails);
        }

        /// <summary>
        /// Sends the payment failed email.
        /// </summary>
        /// <param name="bookshopOrder">The bookshop order.</param>
        private void SendPaymentFailedEmail(BookshopOrder bookshopOrder)
        {
            if (bookshopOrder != null && bookshopOrder.BookshopOrderItems.Count > 0)
            {
                var bookshopOrderDetails = Mapper.Map<BookshopOrder, BookshopOrderDetails>(bookshopOrder);
                if (bookshopOrderDetails != null && bookshopOrderDetails.BookshopOrderItems.Count > 0)
                {
                    _bookshopMailSender.SendPaymentFailedEmail(bookshopOrderDetails);
                }
            }
        }

        /// <summary>
        /// Logs the order payment details.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="bankCode">The bank code.</param>
        /// <param name="orderDetails">The order details.</param>
        /// <param name="orderItems">The order items.</param>
        private void LogOrderPaymentDetails(int userId, string bankCode, LI.Data.Entity.BookshopOrder orderDetails, IEnumerable<LI.Data.Entity.BookshopOrderItem> orderItems)
        {
            var productIds = orderItems.Select(x => x.ProductId).ToList();
            var logRequestData = new ApplicationUsageLog
            {
                EventId = EventType.OrderPaymentInitiated,
                Timestamp = DateTime.Now,
                UserId = userId,
                SubSiteId = _subSiteInformation.GetSiteByCode(SubSiteCode).ID,
                LanguageCode = UiCultureCode,
                OrderAmount = (float)orderDetails.OrderTotal,
                PaymentProviderId = bankCode,
                OrderReferenceId = orderDetails.CustomerOrderReference
            };
            logRequestData.IsbnIssn.AddRange(productIds);
            _logger.LogApplicationUsage(logRequestData);
        }

        /// <summary>
        /// Logs the order status updated.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="orderStatus">The order status.</param>
        /// <param name="orderNumber">The order number.</param>
        private void LogOrderStatusUpdated(int userId, string orderStatus, string orderNumber)
        {
            var logRequestData = new ApplicationUsageLog
            {
                EventId = EventType.OrderStatusUpdated,
                Timestamp = DateTime.Now,
                UserId = userId,
                SubSiteId = _subSiteInformation.GetSiteByCode(SubSiteCode).ID,
                LanguageCode = UiCultureCode,
                OrderReferenceId = orderNumber,
                OrderStatus = orderStatus
            };
            _logger.LogApplicationUsage(logRequestData);
        }

        #endregion

    }
}
