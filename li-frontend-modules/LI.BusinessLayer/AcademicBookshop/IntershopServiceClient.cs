using AutoMapper;
using LI.BusinessLayer.AcademicBookshop.Data;
using LI.BusinessLayer.AcademicBookshop.Data.Intershop.Request;
using LI.BusinessLayer.AcademicBookshop.Data.Intershop.Response;
using LI.BusinessLayer.Configuration;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.AcademicBookshop;
using LI.Core.Extensions;
using LI.Core.Security;
using LI.Data.Entity;
using LI.Data.Repository.AcademicBookshop;
using LI.Model.BusinessModel.AcademicBookshop;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net;
using Basket = LI.BusinessLayer.AcademicBookshop.Data.Intershop.Response.Basket;
using BookshopBasket = LI.Data.Entity.BookshopBasket;
using BookshopBasketItem = LI.Data.Entity.BookshopBasketItem;

namespace LI.BusinessLayer.AcademicBookshop
{
    /// <summary>
    /// Intershop service client class
    /// </summary>
    /// <seealso cref="BusinessBase" />
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Intershop")]
    public class IntershopServiceClient : BusinessBase, IIntershopServiceClient
    {

        #region Member variables
        
        /// <summary>
        /// The intershop service invoker
        /// </summary>
        private readonly IIntershopServiceInvoker _intershopServiceInvoker;
        
        /// <summary>
        /// The bookshop unit of work
        /// </summary>
        private readonly IBookshopUnitOfWork _bookshopUnitOfWork;

        /// <summary>
        /// The book metadata provider
        /// </summary>
        private readonly IBookMetadataProvider _bookMetadataProvider;
        
        /// <summary>
        /// The ideal payment identifier
        /// </summary>
        private const string IdealPaymentIdentifier = "BPS_BUCKAROO_IDEAL";
        
        /// <summary>
        /// The user basket
        /// </summary>
        private Data.Basket _userBasket;

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the user identifier.
        /// </summary>
        /// <value>
        /// The user identifier.
        /// </value>
        public int UserId { get; set; }

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="IntershopServiceClient" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="intershopServiceInvoker">The intershop service invoker.</param>
        /// <param name="bookMetadataProvider">The book metadata provider.</param>
        /// <param name="bookshopUnitOfWork">The bookshop unit of work.</param>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "intershop")]
        public IntershopServiceClient(string subSiteCode, IIntershopServiceInvoker intershopServiceInvoker, IBookMetadataProvider bookMetadataProvider, IBookshopUnitOfWork bookshopUnitOfWork)
        {
            _userBasket = null;
            _intershopServiceInvoker = intershopServiceInvoker;
            _bookMetadataProvider = bookMetadataProvider;
            _bookshopUnitOfWork = bookshopUnitOfWork;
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
            _intershopServiceInvoker.SubSiteCode = subSiteCode;
            _bookMetadataProvider.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _intershopServiceInvoker.UiCultureCode = uiCultureCode;
            _bookMetadataProvider.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Gets the basket.
        /// </summary>
        /// <returns>Return basket details with all products details</returns>
        public Data.Basket GetBasket()
        {
            return GetBasketInformation(true);
        }
        
        /// <summary>
        /// Adds the product.
        /// </summary>
        /// <param name="productId">The product identifier.</param>
        /// <returns>
        /// Return status of add product
        /// </returns>
        public string AddProduct(string productId)
        {
            var status = OperationStatus.InvalidRequest;
            if (!string.IsNullOrWhiteSpace(productId) && UserId > 0)
            {
                var bookInfo = _bookMetadataProvider.GetBooksInformation(new List<string> { productId });
                if (bookInfo != null && bookInfo.Count > 0)
                {
                    SetActiveBasket();
                    if (IsValidProduct(productId, bookInfo.First().Price))
                    {
                        var requestUrl = GetIntershopServiceUrl(IntershopServiceEndpoint.AddProductToBasket);
                        var data = string.Format(CultureInfo.InvariantCulture, IntershopServiceRequestBody.AddItemToBasket, productId);
                        var serviceResponse = _intershopServiceInvoker.Invoke(GetIntershopRequest(requestUrl, false, data, _userBasket.Token));
                        if (IsValidServiceResponse(serviceResponse))
                        {
                            SetBasketInformation(serviceResponse.Response, false, bookInfo);
                            status = _userBasket.Products != null && _userBasket.Products.Any(x => string.Equals(x.ProductId, productId, StringComparison.OrdinalIgnoreCase))
                                ? OperationStatus.Success
                                : OperationStatus.BookNotFound;
                        }
                        else
                        {
                            status = _userBasket.ServiceStatus;
                        }
                    }
                    else
                    {
                        status = _userBasket.ServiceStatus;
                    }
                }
                else
                {
                    status = OperationStatus.BookNotFound;
                }
            }
            return status;
        }

        /// <summary>
        /// Removes the product.
        /// </summary>
        /// <param name="productId">The product identifier.</param>
        /// <returns>Return updated basket information</returns>
        public string RemoveProduct(string productId)
        {
            var status = OperationStatus.InvalidRequest;
            if (UserId > 0 && !string.IsNullOrWhiteSpace(productId))
            {
                status = OperationStatus.InvalidResponse;
                var basketProductsDetails = GetBasketInformation(false);
                if (basketProductsDetails?.Products != null && basketProductsDetails.Products.Count > 0)
                {
                    var product = basketProductsDetails.Products.FirstOrDefault(x => x.ProductId == productId);
                    if (product != null)
                    {
                        if (product.IsNotAvailableInShop)
                        {
                            _bookshopUnitOfWork.BookshopBasketItemRepository.Delete(productId, basketProductsDetails.Id);
                            status = OperationStatus.Success;
                        }
                        else
                        {
                            var requestUrl = GetIntershopServiceUrl(IntershopServiceEndpoint.RemoveProductFromBasket);
                            var data = string.Format(CultureInfo.InvariantCulture, IntershopServiceRequestBody.RemoveItemFromBasket, productId);
                            var serviceResponse = _intershopServiceInvoker.Invoke(GetIntershopRequest(requestUrl, false, data, basketProductsDetails.Token));
                            if (IsValidServiceResponse(serviceResponse))
                            {
                                var basketResponse = JsonConvert.DeserializeObject<Basket>(serviceResponse.Response);
                                if (basketResponse != null && !basketResponse.Products.Any(x => x.ProductMetadata != null && x.ProductMetadata.ProductId == productId))
                                {
                                    _bookshopUnitOfWork.BookshopBasketItemRepository.Delete(productId, basketProductsDetails.Id);
                                    if (basketResponse.PriceInformation != null)
                                    {
                                        _bookshopUnitOfWork.BookshopBasketRepository.UpdateBasketPaymentMetadata(new BookshopBasket {Id = basketProductsDetails.Id, Discount = basketResponse.PriceInformation.Discount, Tax = basketResponse.PriceInformation.Tax, OrderTotal = basketResponse.PriceInformation.OrderTotal, OrderCurrency = basketResponse.OrderCurrency});
                                    }
                                    status = OperationStatus.Success;
                                }
                            }
                            else
                            {
                                status = _userBasket.ServiceStatus;
                            }
                        }
                    }
                    else
                    {
                        status = OperationStatus.BookNotFound;
                    }
                }
            }
            return status;
        }
        
        /// <summary>
        /// Gets the banks.
        /// </summary>
        /// <returns>Returns bank list</returns>
        public ICollection<Bank> GetBanks()
        {
            var paymentProviders = new List<Bank>();
            if (UserId > 0)
            {
                var paymentOptions = GetPaymentOptions();
                if (paymentOptions != null && paymentOptions.PaymentMethods.Count > 0)
                {
                    var idealInformation = paymentOptions.PaymentMethods.FirstOrDefault(x => string.Equals(IdealPaymentIdentifier, x.MethodName, StringComparison.OrdinalIgnoreCase));
                    if (idealInformation != null && idealInformation.Providers.Count > 0)
                    {
                        paymentProviders.AddRange(idealInformation.Providers.Select(x => new Bank
                        {
                            Code = x.ProviderId,
                            Name = x.ProviderName
                        }));
                    }
                }
            }
            return paymentProviders;
        }

        /// <summary>
        /// Pays the order.
        /// </summary>
        /// <param name="bankCode">The bank code.</param>
        /// <returns>
        /// Return order payment response
        /// </returns>
        public InitializePaymentResponse PayOrder(string bankCode)
        {
            var initializePaymentResponse = new InitializePaymentResponse {Status = OperationStatus.InvalidRequest};
            if (UserId > 0 && !string.IsNullOrWhiteSpace(bankCode))
            {
                initializePaymentResponse.Status = OperationStatus.InvalidResponse;
                var paymentOptions = GetPaymentOptions();
                if (paymentOptions != null && paymentOptions.PaymentMethods.Count > 0)
                {
                    var idealInformation = paymentOptions.PaymentMethods.FirstOrDefault(x => string.Equals(IdealPaymentIdentifier, x.MethodName, StringComparison.OrdinalIgnoreCase));
                    if (idealInformation != null && idealInformation.Providers.Count > 0)
                    {
                        var providerInfo = idealInformation.Providers.FirstOrDefault(x => string.Equals(x.ProviderId, bankCode, StringComparison.OrdinalIgnoreCase));
                        if (providerInfo != null)
                        {
                            var paymentRequest = new PaymentRequest {MethodName = idealInformation.MethodName, PaymentId = idealInformation.PaymentId, ProviderInformation = new Data.Intershop.Request.ProviderInformation()};
                            paymentRequest.ProviderInformation.PaymentProvider.Add(new PaymentProvider {ProviderId = providerInfo.ProviderId, ProviderName = providerInfo.ProviderName});
                            var requestData = string.Format(CultureInfo.InvariantCulture, IntershopServiceRequestBody.SetPaymentOption, JsonConvert.SerializeObject(paymentRequest));
                            var requestUrl = GetIntershopServiceUrl(IntershopServiceEndpoint.SetPaymentMethod);
                            var serviceResponse = _intershopServiceInvoker.Invoke(GetIntershopRequest(requestUrl, false, requestData, _userBasket.Token));
                            if (IsValidServiceResponse(serviceResponse))
                            {
                                var response = JsonConvert.DeserializeObject<SetPaymentMethod>(serviceResponse.Response);
                                if (response != null && response.PaymentMethod == idealInformation.PaymentId && string.Equals(response.PaymentInformation.CardType, bankCode, StringComparison.OrdinalIgnoreCase) && response.PriceInformation.OrderTotal == _userBasket.OrderTotal)
                                {
                                    if (SetOrderAddress())
                                    {
                                        initializePaymentResponse = SubmitOrder(paymentRequest.ProviderInformation.PaymentProvider.FirstOrDefault());
                                    }
                                    else
                                    {
                                        initializePaymentResponse.Status = OperationStatus.OrderAddressNotSet;
                                    }
                                }
                            }
                            else
                            {
                                initializePaymentResponse.Status = _userBasket.ServiceStatus;
                            }
                        }
                    }
                }
            }
            return initializePaymentResponse;
        }

        /// <summary>
        /// Gets the orders information.
        /// </summary>
        /// <returns>Return orders information</returns>
        public BookshopOrderStatusInformation GetOrdersInformation(ICollection<string> intershopOrderIds)
        {
            var bookshopOrderStatusInformation = new BookshopOrderStatusInformation{ResponseStatus = OperationStatus.InvalidRequest};
            if (intershopOrderIds != null && intershopOrderIds.Count > 0)
            {
                var count = 0;
                var baseRequestUrl = GetIntershopServiceUrl(IntershopServiceEndpoint.GetOrderStatus);
                var adminToken = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.IntershopOrderStatusServiceAdminToken, SubSiteCode);
                var status = OperationStatus.Success;
                do
                {
                    var orderIds = intershopOrderIds.Skip(count).Take(5).ToList();
                    var requestData = GetOrderStatusRequestQueryValue(orderIds);
                    if (!string.IsNullOrWhiteSpace(requestData))
                    {
                        var finalRequestUrl = string.Format(CultureInfo.InvariantCulture, baseRequestUrl, requestData);
                        var serviceResponse = _intershopServiceInvoker.Invoke(new IntershopServiceRequest {Url = finalRequestUrl, Method = WebRequestMethods.Http.Get, AdminToken = adminToken});
                        if (serviceResponse != null && serviceResponse.HttpStatusCode == HttpStatusCode.OK && !string.IsNullOrWhiteSpace(serviceResponse.Response))
                        {
                            var data = JsonConvert.DeserializeObject<Orders>(serviceResponse.Response);
                            if (data != null && data.OrdersInformation.Count > 0)
                            {
                                bookshopOrderStatusInformation.Orders.AddRange(data.OrdersInformation.Where(x => !string.Equals(IntershopOrderStatus.Pending, x.Status, StringComparison.OrdinalIgnoreCase)).ToList());
                            }
                        }
                        else
                        {
                            status = GetServiceResponseStatus(serviceResponse);
                            break;
                        }
                    }
                    count += orderIds.Count;
                } while (count < intershopOrderIds.Count);
                bookshopOrderStatusInformation.ResponseStatus = status;
            }
            return bookshopOrderStatusInformation;
        }

        /// <summary>
        /// Gets the order status request query value.
        /// </summary>
        /// <param name="intershopOrderIds">The intershop order ids.</param>
        /// <returns>Return orders identifier query string value</returns>
        private static string GetOrderStatusRequestQueryValue(ICollection<string> intershopOrderIds)
        {
            var query = string.Empty;
            var queryCollection = intershopOrderIds.Where(x => !string.IsNullOrWhiteSpace(x)).Select(x => string.Format(CultureInfo.InvariantCulture, IntershopServiceRequestParameter.OrderId, x.Trim())).ToList();
            if (queryCollection.Count > 0)
            {
                query = string.Join(IntershopServiceRequestQueryOperator.Or, queryCollection);
            }
            return query;
        }

        /// <summary>
        /// Gets the basket information.
        /// </summary>
        /// <param name="addProductMetadata">if set to <c>true</c> then add product metadata from solr.</param>
        /// <returns>Return basket details with all products details</returns>
        private Data.Basket GetBasketInformation(bool addProductMetadata)
        {
            if (UserId > 0)
            {
                SetActiveBasket();
                if (_userBasket != null)
                {
                    if (_userBasket.ProductCount > 0)
                    {
                        var requestUrl = GetIntershopServiceUrl(IntershopServiceEndpoint.GetBasketDetail);
                        var serviceResponse = _intershopServiceInvoker.Invoke(GetIntershopRequest(requestUrl, false, IntershopServiceRequestBody.EmptyRequest, _userBasket.Token));
                        if (IsValidServiceResponse(serviceResponse))
                        {
                            SetBasketInformation(serviceResponse.Response, addProductMetadata, null);
                            _userBasket.ServiceStatus = OperationStatus.Success;
                        }
                    }
                    else if (string.IsNullOrWhiteSpace(_userBasket.ServiceStatus))
                    {
                        _userBasket.ServiceStatus = OperationStatus.EmptyBasket;
                    }
                }
            }
            return _userBasket;
        }

        /// <summary>
        /// Sets the order address.
        /// </summary>
        /// <returns>Return true if order address set.</returns>
        private bool SetOrderAddress()
        {
            var requestUrl = GetIntershopServiceUrl(IntershopServiceEndpoint.UpdateOrderAddress);
            var serviceResponse = _intershopServiceInvoker.Invoke(GetIntershopRequest(requestUrl, true, IntershopServiceRequestBody.UpdateOrderAddress, _userBasket.Token));
            return serviceResponse != null && serviceResponse.HttpStatusCode == HttpStatusCode.NoContent;
        }

        /// <summary>
        /// Submits the order.
        /// </summary>
        /// <param name="paymentProvider">The payment provider.</param>
        /// <returns>
        /// Return status of submit order operation
        /// </returns>
        private InitializePaymentResponse SubmitOrder(PaymentProvider paymentProvider)
        {
            var initializePaymentResponse = new InitializePaymentResponse { Status = OperationStatus.InvalidResponse };
            var requestUrl = GetIntershopServiceUrl(IntershopServiceEndpoint.SubmitOrder);
            var serviceResponse = _intershopServiceInvoker.Invoke(GetIntershopRequest(requestUrl, false, IntershopServiceRequestBody.EmptyRequest, _userBasket.Token));
            if (IsValidServiceResponse(serviceResponse))
            {
                var response = JsonConvert.DeserializeObject<SubmitOrder>(serviceResponse.Response);
                if (response != null && !string.IsNullOrWhiteSpace(response.IntershopOrderId) && !string.IsNullOrWhiteSpace(response.CustomerOrderReference) && response.PriceInformation != null && response.PriceInformation.OrderTotal == _userBasket.OrderTotal)
                {
                    _userBasket.IntershopOrderId = response.IntershopOrderId;
                    _userBasket.CustomerOrderReference = response.CustomerOrderReference;
                    SaveBookshopOrderInformation(paymentProvider);
                    initializePaymentResponse = InitializePayment();
                }
            }
            else
            {
                initializePaymentResponse.Status = _userBasket.ServiceStatus;
            }
            return initializePaymentResponse;
        }

        /// <summary>
        /// Saves the bookshop order information.
        /// </summary>
        /// <param name="paymentProvider">The payment provider.</param>
        private void SaveBookshopOrderInformation(PaymentProvider paymentProvider)
        {
            var bookshopOrder = Mapper.Map<Data.Basket, LI.Data.Entity.BookshopOrder>(_userBasket);
            if (bookshopOrder != null)
            {
                bookshopOrder.PaymentProviderId = paymentProvider.ProviderId;
                bookshopOrder.PaymentProviderName = paymentProvider.ProviderName;
                bookshopOrder.Status = BookshopOrderStatus.Pending;
                bookshopOrder.EmailAddress = _bookshopUnitOfWork.AppUserRepository.GetEmailByUserId(UserId);
                bookshopOrder.OrderType = BookshopOrderType.IntershopOrder;
                var userAffiliationData = _bookshopUnitOfWork.AppUserRepository.GetAffiliationTypeOfUser(UserId);
                if (userAffiliationData != null && !string.IsNullOrWhiteSpace(userAffiliationData.AffiliationType))
                {
                    bookshopOrder.UniversityUserType = UniversityUserAffiliationHelper.GetUniversityUserType(userAffiliationData.AffiliationType, userAffiliationData.UniversityEmployeeType);
                }
                var bookshopOrderId = _bookshopUnitOfWork.BookshopOrderRepository.Add(bookshopOrder);
                if (bookshopOrderId > 0)
                {
                    _userBasket.BookshopOrderId = bookshopOrderId;
                    var basketItems = _bookshopUnitOfWork.BookshopBasketItemRepository.GetBookshopBasketItems(_userBasket.Id);
                    if (basketItems.Count > 0)
                    {
                        var bookshopOrderItems = Mapper.Map<ICollection<BookshopBasketItem>, ICollection<LI.Data.Entity.BookshopOrderItem>>(basketItems);
                        if (bookshopOrderItems != null && bookshopOrderItems.Count > 0)
                        {
                            bookshopOrderItems.Each(x => x.BookshopOrderId = bookshopOrderId);
                            _bookshopUnitOfWork.BookshopOrderItemRepository.Add(bookshopOrderItems);
                        }
                    }
                }
            }
        }

        /// <summary>
        /// Initializes the payment.
        /// </summary>
        /// <returns>return status of initialize payment operation</returns>
        private InitializePaymentResponse InitializePayment()
        {
            var initializePaymentResponse = new InitializePaymentResponse {Status = OperationStatus.InvalidResponse };
            var requestUrl = GetIntershopServiceUrl(IntershopServiceEndpoint.InitializePayment);
            var requestData = GetInitializePaymentRequestData();
            var serviceResponse = _intershopServiceInvoker.Invoke(GetIntershopRequest(requestUrl, false, requestData, _userBasket.Token));
            if (IsValidServiceResponse(serviceResponse))
            {
                var response = JsonConvert.DeserializeObject<PaymentRedirection>(serviceResponse.Response);
                if (response != null && !string.IsNullOrWhiteSpace(response.ProviderRedirectUrl))
                {
                    initializePaymentResponse.Status = OperationStatus.Success;
                    initializePaymentResponse.ProviderRedirectUrl = response.ProviderRedirectUrl;
                    initializePaymentResponse.BookshopOrderId = _userBasket.BookshopOrderId;
                }
            }
            else
            {
                initializePaymentResponse.Status = _userBasket.ServiceStatus;
            }
            return initializePaymentResponse;
        }

        /// <summary>
        /// Gets the initialize payment request body.
        /// </summary>
        /// <returns>Return initialize payment request body</returns>
        private string GetInitializePaymentRequestData()
        {
            var requestData = string.Empty;
            var initializePaymentRequestBody = new InitializePayment { OrderConfirmation = new OrderConfirmation { OrderId = _userBasket.IntershopOrderId, OrderConfirmationRedirection = new OrderConfirmationRedirection() } };
            var bookshopOrderConfirmationBaseUrl = $"{ApplicationConfigurationManager.GetKey<string>(ConfigKeys.WebsiteBaseUrl, SubSiteCode).Trim().TrimEnd("/".ToCharArray())}/bookshop/orderconfirmation";
            var orderTrackingId = AddOrderTracking();
            if (!string.IsNullOrWhiteSpace(orderTrackingId))
            {
                initializePaymentRequestBody.OrderConfirmation.OrderConfirmationRedirection.SuccessUrl = GetOrderConfirmationRedirectionUrl(bookshopOrderConfirmationBaseUrl, PaymentGatewayStatus.Success, orderTrackingId);
                initializePaymentRequestBody.OrderConfirmation.OrderConfirmationRedirection.FailUrl = GetOrderConfirmationRedirectionUrl(bookshopOrderConfirmationBaseUrl, PaymentGatewayStatus.Fail, orderTrackingId);
                initializePaymentRequestBody.OrderConfirmation.OrderConfirmationRedirection.CancelUrl = GetOrderConfirmationRedirectionUrl(bookshopOrderConfirmationBaseUrl, PaymentGatewayStatus.Cancel, orderTrackingId);
                requestData = JsonConvert.SerializeObject(initializePaymentRequestBody);
            }
            return requestData;
        }

        /// <summary>
        /// Gets the order confirmation redirection URL.
        /// </summary>
        /// <param name="baseUrl">The base URL.</param>
        /// <param name="status">The status.</param>
        /// <param name="orderTrackingId">The order tracking identifier.</param>
        /// <returns>
        /// Return order confirmation redirection URL
        /// </returns>
        private static string GetOrderConfirmationRedirectionUrl(string baseUrl, string status, string orderTrackingId)
        {
            var parameters = new Dictionary<string, string> {{"s", status}, {"t", orderTrackingId } };
            var key = string.Join(OrderConfirmationRequestQueryString.Separator, status, orderTrackingId, QueryStringValidator.GetChecksum(parameters));
            return $"{baseUrl}?k={key}";
        }

        /// <summary>
        /// Adds the order tracking.
        /// </summary>
        /// <returns>Return order tracking identifier</returns>
        private string AddOrderTracking()
        {
            var trackingId = string.Empty;
            if (_userBasket != null)
            {
                trackingId = Guid.NewGuid().ToString();
                _bookshopUnitOfWork.BookshopPaymentCallbackTrackerRepository.Add(new BookshopPaymentCallbackTracker {UserId = UserId, BookshopOrderId = _userBasket.BookshopOrderId, IntershopBasketId = _userBasket.IntershopBasketId, IntershopOrderId = _userBasket.IntershopOrderId, TrackId = trackingId });
            }
            return trackingId;
        }

        /// <summary>
        /// Sets the basket information.
        /// </summary>
        /// <param name="data">The data.</param>
        /// <param name="addProductMetadata">if set to <c>true</c> then add product metadata from solr.</param>
        /// <param name="basketProductsMetadata">The basket products metadata.</param>
        private void SetBasketInformation(string data, bool addProductMetadata, ICollection<BasketProductMetadata> basketProductsMetadata)
        {
            if (!string.IsNullOrWhiteSpace(data))
            {
                var basketInfo = JsonConvert.DeserializeObject<Basket>(data);
                if (basketInfo != null && !string.IsNullOrWhiteSpace(basketInfo.IntershopBasketId))
                {
                    SetBookshopBasket(basketInfo);
                    SetBookshopBasketItems(basketInfo, basketProductsMetadata);

                    if (addProductMetadata)
                    {
                        AddBasketProductsMetadata();
                    }
                }
            }
        }

        /// <summary>
        /// Sets the bookshop basket.
        /// </summary>
        /// <param name="basketInfo">The basket information.</param>
        private void SetBookshopBasket(Basket basketInfo)
        {
            if (string.IsNullOrWhiteSpace(_userBasket.IntershopBasketId) || !string.Equals(_userBasket.IntershopBasketId, basketInfo.IntershopBasketId, StringComparison.OrdinalIgnoreCase))
            {
                UpdateIntershopBasketIdentifier(_userBasket.Id, basketInfo.IntershopBasketId);
            }

            _userBasket.IntershopBasketId = basketInfo.IntershopBasketId;
            _userBasket.OrderCurrency = basketInfo.OrderCurrency;
            if (basketInfo.PriceInformation != null)
            {
                _userBasket.Tax = basketInfo.PriceInformation.Tax ?? 0;
                _userBasket.Discount = basketInfo.PriceInformation.Discount ?? 0;
                var previousOrderTotal = _userBasket.OrderTotal;
                _userBasket.OrderTotal = basketInfo.PriceInformation.OrderTotal ?? 0;
                if (previousOrderTotal != _userBasket.OrderTotal)
                {
                    _bookshopUnitOfWork.BookshopBasketRepository.UpdateBasketPaymentMetadata(new BookshopBasket { Id = _userBasket.Id, Tax = _userBasket.Tax, Discount = _userBasket.Discount, OrderTotal = _userBasket.OrderTotal, OrderCurrency = _userBasket.OrderCurrency });
                }
            }
        }

        /// <summary>
        /// Sets the bookshop basket items.
        /// </summary>
        /// <param name="basketInfo">The basket information.</param>
        /// <param name="basketProductsMetadata">The basket products metadata.</param>
        private void SetBookshopBasketItems(Basket basketInfo, ICollection<BasketProductMetadata> basketProductsMetadata)
        {
            var existingBasketProducts = _bookshopUnitOfWork.BookshopBasketItemRepository.GetBookshopBasketItems(_userBasket.Id);
            if (basketInfo.Products != null && basketInfo.Products.Count > 0)
            {
                if (existingBasketProducts == null || existingBasketProducts.Count == 0)
                {
                    AddNewProductsInBasket(basketInfo.Products, basketProductsMetadata);
                }
                else
                {
                    var existingProductIds = existingBasketProducts.Select(y => y.ProductId);
                    var addProducts = basketInfo.Products.Where(x => !existingProductIds.Any(y => string.Equals(y, x.ProductMetadata.ProductId, StringComparison.OrdinalIgnoreCase))).ToList();
                    AddNewProductsInBasket(addProducts, basketProductsMetadata);

                    var updateProducts = basketInfo.Products.Except(addProducts).ToList();
                    UpdateBasketProducts(updateProducts, existingBasketProducts);

                    AddInvalidExistingProductInBasket(existingBasketProducts);
                }
            }
            else
            {
                AddInvalidExistingProductInBasket(existingBasketProducts);
            }
        }
        
        /// <summary>
        /// Adds the invalid existing product in basket.
        /// </summary>
        /// <param name="existingBookshopBasketItems">The existing bookshop basket items.</param>
        private void AddInvalidExistingProductInBasket(ICollection<BookshopBasketItem> existingBookshopBasketItems)
        {
            var invalidExistingProducts = existingBookshopBasketItems.Where(x => !_userBasket.Products.Select(y => y.ProductId).Contains(x.ProductId)).ToList();
            if (invalidExistingProducts.Count > 0)
            {
                var invalidProducts = Mapper.Map<ICollection<BookshopBasketItem>, ICollection<Product>>(invalidExistingProducts);
                if (invalidProducts != null && invalidProducts.Count > 0)
                {
                    invalidProducts.Each(x =>
                    {
                        x.IsNotAvailableForSale = true;
                        x.IsNotAvailableInShop = true;
                    });
                    _userBasket.Products.AddRange(invalidProducts);
                }
            }
        }

        /// <summary>
        /// Updates the basket products.
        /// </summary>
        /// <param name="updateProducts">The update products.</param>
        /// <param name="existingBasketProducts">The existing basket products.</param>
        private void UpdateBasketProducts(ICollection<BasketProduct> updateProducts, ICollection<BookshopBasketItem> existingBasketProducts)
        {
            foreach (var product in updateProducts)
            {
                var existingItem = existingBasketProducts.FirstOrDefault(x => string.Equals(x.ProductId, product.ProductMetadata.ProductId, StringComparison.OrdinalIgnoreCase));
                if (existingItem != null)
                {
                    if (!string.Equals(existingItem.ProductName, product.ProductMetadata.ProductName, StringComparison.OrdinalIgnoreCase)
                                                 || existingItem.RegularPrice != product.ProductOrderPriceInformation.RegularPrice
                                                 || existingItem.ActualPrice != product.ProductOrderPriceInformation.ActualPrice
                                                 || existingItem.RegularTotalPrice != product.ProductOrderPriceInformation.RegularTotalPrice
                                                 || existingItem.ActualTotalPrice != product.ProductOrderPriceInformation.ActualTotalPrice
                                                 || existingItem.TaxPercentage != product.ProductOrderPriceInformation.TaxPercentage
                                                 || existingItem.Quantity != product.Quantity)
                    {

                        existingItem.ProductName = product.ProductMetadata.ProductName;
                        existingItem.RegularPrice = product.ProductOrderPriceInformation.RegularPrice;
                        existingItem.ActualPrice = product.ProductOrderPriceInformation.ActualPrice;
                        existingItem.RegularTotalPrice = product.ProductOrderPriceInformation.RegularTotalPrice;
                        existingItem.ActualTotalPrice = product.ProductOrderPriceInformation.ActualTotalPrice;
                        existingItem.TaxPercentage = product.ProductOrderPriceInformation.TaxPercentage;
                        existingItem.Quantity = product.Quantity;
                        
                        _bookshopUnitOfWork.BookshopBasketItemRepository.UpdateBookshopBasketProductInformation(existingItem);
                        AddBookshopItemToUserBasket(existingItem);
                    }
                    else
                    {
                        AddBookshopItemToUserBasket(existingItem);
                    }
                }
            }
        }

        /// <summary>
        /// Adds the bookshop item to user basket.
        /// </summary>
        /// <param name="bookshopBasketItem">The bookshop basket item.</param>
        private void AddBookshopItemToUserBasket(BookshopBasketItem bookshopBasketItem)
        {
            if (bookshopBasketItem != null)
            {
                var product = Mapper.Map<BookshopBasketItem, Product>(bookshopBasketItem);
                if (product != null)
                {
                    _userBasket.Products.Add(product);
                }
            }
        }

        /// <summary>
        /// Adds the new products in basket.
        /// </summary>
        /// <param name="products">The products.</param>
        /// <param name="basketProductsMetadata">The basket products metadata.</param>
        private void AddNewProductsInBasket(ICollection<BasketProduct> products, ICollection<BasketProductMetadata> basketProductsMetadata)
        {
            if (_userBasket?.Id > 0 && products.Count > 0)
            {
                var newProductsMetadata = products.Where(x => x.ProductMetadata != null && x.ProductOrderPriceInformation != null).ToList();
                if (newProductsMetadata.Count > 0)
                {
                    var booksMetadata = basketProductsMetadata != null && basketProductsMetadata.Count == 1 && string.Equals(basketProductsMetadata.FirstOrDefault()?.Isbn, products.FirstOrDefault()?.ProductMetadata.ProductId, StringComparison.OrdinalIgnoreCase) ? basketProductsMetadata : _bookMetadataProvider.GetBooksInformation(newProductsMetadata.Select(x => x.ProductMetadata.ProductId).ToList());
                    var newProducts = new List<Product>();
                    foreach (var product in newProductsMetadata)
                    {
                        var newProduct = new Product
                        {
                            ProductId = product.ProductMetadata.ProductId,
                            ProductName = product.ProductMetadata.ProductName,
                            RegularPrice = product.ProductOrderPriceInformation.RegularPrice,
                            ActualPrice = product.ProductOrderPriceInformation.ActualPrice,
                            RegularTotalPrice = product.ProductOrderPriceInformation.RegularTotalPrice,
                            ActualTotalPrice = product.ProductOrderPriceInformation.ActualTotalPrice,
                            TaxPercentage = product.ProductOrderPriceInformation.TaxPercentage,
                            Quantity = product.Quantity
                        };

                        var bookMetadata = booksMetadata.FirstOrDefault(x => string.Equals(x.Isbn, product.ProductMetadata.ProductId, StringComparison.OrdinalIgnoreCase));
                        if (bookMetadata != null)
                        {
                            newProduct.DocumentId = bookMetadata.DocumentId;
                            newProduct.ProductName = bookMetadata.PrimaryTitle;
                            newProduct.Publisher = bookMetadata.Publisher;
                            newProduct.Authors = bookMetadata.Authors;
                        }
                        newProducts.Add(newProduct);
                    }

                    var bookshopBasketItems = Mapper.Map<ICollection<Product>, ICollection<BookshopBasketItem>>(newProducts);
                    if (bookshopBasketItems != null)
                    {
                        bookshopBasketItems.Each(x =>
                        {
                            x.BookshopBasketId = _userBasket.Id;
                            x.DateAdded = DateTime.Now;
                        });
                        _bookshopUnitOfWork.BookshopBasketItemRepository.AddBookshopBasketItems(bookshopBasketItems);
                    }
                    
                    _userBasket.Products.AddRange(newProducts);
                }
            }
        }

        /// <summary>
        /// Gets the active basket.
        /// </summary>
        /// <returns>Return basket with active token</returns>
        private void SetActiveBasket()
        {
            _userBasket = null;
            var status = string.Empty;
            if (UserId > 0)
            {
                var productCount = 0;
                var userBasket = _bookshopUnitOfWork.BookshopBasketRepository.GetBookshopBasket(UserId);
                if (userBasket == null)
                {
                    var newAnonymousSession = GetAnonymousSession();
                    if (string.Equals(newAnonymousSession.Status, OperationStatus.Success, StringComparison.OrdinalIgnoreCase) && !string.IsNullOrWhiteSpace(newAnonymousSession.TokenValue))
                    {
                        userBasket = new BookshopBasket { UserId = UserId, Token = newAnonymousSession.TokenValue, ExpiresAt = newAnonymousSession.ExpiresAt };
                        var bookshopBasketId = _bookshopUnitOfWork.BookshopBasketRepository.Add(userBasket);
                        if (bookshopBasketId > 0)
                        {
                            userBasket.Id = bookshopBasketId;
                        }
                    }
                    else
                    {
                        status = newAnonymousSession.Status;
                    }
                }
                else if(userBasket.Id > 0 && userBasket.ExpiresAt.AddMinutes(-1 * (IntershopActivity.SessionTimeoutAfterMinute + 1)) < DateTime.Now)
                {
                    var newAnonymousSession = GetAnonymousSession();
                    if (string.Equals(newAnonymousSession.Status, OperationStatus.Success, StringComparison.OrdinalIgnoreCase) && !string.IsNullOrWhiteSpace(newAnonymousSession.TokenValue))
                    {
                        var bookshopBasket = new BookshopBasket {Id = userBasket.Id, Token = newAnonymousSession.TokenValue, ExpiresAt = newAnonymousSession.ExpiresAt};
                        _bookshopUnitOfWork.BookshopBasketRepository.UpdateBasketToken(bookshopBasket);
                        userBasket.Token = newAnonymousSession.TokenValue;
                        userBasket.ExpiresAt = newAnonymousSession.ExpiresAt;
                        var basketItems = _bookshopUnitOfWork.BookshopBasketItemRepository.GetBookshopBasketItems(userBasket.Id);
                        SyncIntershopBasket(basketItems, userBasket);
                        productCount = basketItems?.Count ?? 0;
                    }
                    else
                    {
                        status = newAnonymousSession.Status;
                    }
                }
                else
                {
                    productCount = _bookshopUnitOfWork.BookshopBasketItemRepository.GetBookshopBasketItemsCount(userBasket.Id);
                }

                if (userBasket != null && userBasket.Id > 0)
                {
                    _userBasket = Mapper.Map<BookshopBasket, Data.Basket>(userBasket);
                    _userBasket.ServiceStatus = status;
                    _userBasket.ProductCount = productCount;
                }
                else
                {
                    _userBasket = new Data.Basket { ServiceStatus = status };
                }
            }
        }

        /// <summary>
        /// Synchronizes the intershop basket.
        /// </summary>
        /// <param name="existingUserBasketProducts">The existing user basket products.</param>
        /// <param name="userBasket">The user basket.</param>
        private void SyncIntershopBasket(ICollection<BookshopBasketItem> existingUserBasketProducts, BookshopBasket userBasket)
        {
            var newBasketId = string.Empty;
            if (existingUserBasketProducts.Count > 0)
            {
                var requestUrl = GetIntershopServiceUrl(IntershopServiceEndpoint.AddProductToBasket);
                foreach (var existingProduct in existingUserBasketProducts)
                {
                    var data = string.Format(CultureInfo.InvariantCulture, IntershopServiceRequestBody.AddItemToBasket, existingProduct.ProductId);
                    var serviceResponse = _intershopServiceInvoker.Invoke(GetIntershopRequest(requestUrl, false, data, userBasket.Token));
                    if (string.IsNullOrWhiteSpace(newBasketId) && IsValidServiceResponse(serviceResponse))
                    {
                        var basket = JsonConvert.DeserializeObject<Basket>(serviceResponse.Response);
                        if (basket != null && !string.IsNullOrWhiteSpace(basket.IntershopBasketId))
                        {
                            newBasketId = basket.IntershopBasketId;
                        }
                    }
                }

                if (!string.IsNullOrWhiteSpace(newBasketId))
                {
                    UpdateIntershopBasketIdentifier(userBasket.Id, newBasketId);
                    userBasket.IntershopBasketId = newBasketId;
                }
            }
        }

        /// <summary>
        /// Updates the intershop basket identifier.
        /// </summary>
        /// <param name="bookshopBasketId">The bookshop basket identifier.</param>
        /// <param name="newBasketId">The new basket identifier.</param>
        private void UpdateIntershopBasketIdentifier(long bookshopBasketId, string newBasketId)
        {
            _bookshopUnitOfWork.BookshopBasketRepository.UpdateBasketIdentifier(bookshopBasketId, newBasketId);
        }

        /// <summary>
        /// Gets the payment options.
        /// </summary>
        /// <returns>Return all payment options</returns>
        private PaymentOptions GetPaymentOptions()
        {
            PaymentOptions paymentOptions = null;
            SetActiveBasket();
            if (_userBasket != null && _userBasket.ProductCount > 0)
            {
                var requestUrl = GetIntershopServiceUrl(IntershopServiceEndpoint.GetPaymentMethods);
                var serviceResponse = _intershopServiceInvoker.Invoke(GetIntershopRequest(requestUrl, false, IntershopServiceRequestBody.EmptyRequest, _userBasket.Token));
                if (IsValidServiceResponse(serviceResponse))
                {
                    paymentOptions = JsonConvert.DeserializeObject<PaymentOptions>(serviceResponse.Response);
                }
            }
            return paymentOptions;
        }

        /// <summary>
        /// Gets the anonymous session.
        /// </summary>
        /// <returns>Return anonymous session</returns>
        private AuthenticationToken GetAnonymousSession()
        {
            var newAnonymousSession = new AuthenticationToken {Status = OperationStatus.TokenNotGenerated };
            var requestUrl = GetIntershopServiceUrl(IntershopServiceEndpoint.CreateAnonymousSession);
            var serviceResponse = _intershopServiceInvoker.Invoke(GetIntershopRequest(requestUrl, false, IntershopServiceRequestBody.EmptyRequest, null));
            if (IsValidServiceResponse(serviceResponse))
            {
                var anonymousSession = JsonConvert.DeserializeObject<AnonymousSession>(serviceResponse.Response);
                if (anonymousSession != null && anonymousSession.IsSuccessfullyCreated && anonymousSession.Tokens.Count > 0)
                {
                    var session = anonymousSession.Tokens.First();
                    if (session != null)
                    {
                        newAnonymousSession = new AuthenticationToken { TokenValue = session.TokenValue, ExpiresAt = session.ExpiresAt, Status = OperationStatus.Success };
                    }
                }
            }
            return newAnonymousSession;
        }

        /// <summary>
        /// Gets the intershop service URL.
        /// </summary>
        /// <param name="endpoint">The endpoint.</param>
        /// <returns>Return a complete url of intershop service endpoint</returns>
        private string GetIntershopServiceUrl(string endpoint)
        {
            return $"{IntershopServiceBaseUrl}{endpoint}";
        }

        /// <summary>
        /// Gets the intershop service base URL.
        /// </summary>
        /// <value>
        /// The intershop service base URL.
        /// </value>
        private string IntershopServiceBaseUrl => ApplicationConfigurationManager.GetKey<string>(ConfigKeys.IntershopServiceUrl, SubSiteCode);
        
        /// <summary>
        /// Adds the basket products metadata.
        /// </summary>
        private void AddBasketProductsMetadata()
        {
            if (_userBasket.Products.Count > 0)
            {
                var booksPriceInfo = _bookMetadataProvider.GetBooksInformation(_userBasket.Products.Select(x => x.ProductId).ToList());
                if (booksPriceInfo != null && booksPriceInfo.Count > 0)
                {
                    foreach (var product in _userBasket.Products)
                    {
                        var book = booksPriceInfo.FirstOrDefault(x => string.Equals(x.Isbn, product.ProductId, StringComparison.OrdinalIgnoreCase));
                        if (book == null)
                        {
                            product.IsNotAvailableForSale = true;
                        }
                        else
                        {
                            product.DocumentId = book.DocumentId;
                            product.ProductName = book.PrimaryTitle;
                            product.Publisher = book.Publisher;
                            product.Authors = book.Authors;
                            product.IsNotAvailableForSale = book.Price != product.RegularPrice;
                        }
                    }
                }
                else
                {
                    _userBasket.Products.Each(x => x.IsNotAvailableForSale = true);
                }
            }
        }
        
        /// <summary>
        /// Determines whether service response is valid or not.
        /// </summary>
        /// <param name="serviceResponse">The service response.</param>
        /// <returns>
        ///   <c>true</c> if is valid service response; otherwise, <c>false</c>.
        /// </returns>
        private bool IsValidServiceResponse(ServiceResponse serviceResponse)
        {
            var status = false;
            if (serviceResponse != null)
            {
                status = serviceResponse.HttpStatusCode == HttpStatusCode.OK && !string.IsNullOrWhiteSpace(serviceResponse.Response);
                if (!status && _userBasket != null)
                {
                    _userBasket.ServiceStatus = GetServiceResponseStatus(serviceResponse);
                }
            }
            return status;
        }
        
        /// <summary>
        /// Determines whether requested product is valid at intershop with specified price.
        /// </summary>
        /// <param name="productId">The product identifier.</param>
        /// <param name="bookPrice">The book price.</param>
        /// <returns>
        ///   <c>true</c> if requested product is valid at intershop with specified price; otherwise, <c>false</c>.
        /// </returns>
        private bool IsValidProduct(string productId, decimal bookPrice)
        {
            var isValid = false;
            if (_userBasket != null && !string.IsNullOrWhiteSpace(productId) && bookPrice > 0)
            {
                var baseRequestUrl = GetIntershopServiceUrl(IntershopServiceEndpoint.GetProductInformation);
                var request = new IntershopServiceRequest
                {
                    Url = string.Format(CultureInfo.InvariantCulture, baseRequestUrl, productId),
                    Method = WebRequestMethods.Http.Get
                };
                var serviceResponse = _intershopServiceInvoker.Invoke(request);
                if (IsValidServiceResponse(serviceResponse))
                {
                    _userBasket.ServiceStatus = OperationStatus.BookNotFound;
                    var productInfo = JsonConvert.DeserializeObject<ProductVerification>(serviceResponse.Response);
                    if (productInfo != null && string.Equals(productId, productInfo.ProductId, StringComparison.OrdinalIgnoreCase))
                    {
                        _userBasket.ServiceStatus = OperationStatus.BookPriceNotMatch;
                        if (productInfo.NetPrice != null && bookPrice == productInfo.NetPrice.Price)
                        {
                            _userBasket.ServiceStatus = OperationStatus.Success;
                            isValid = true;
                        }
                    }
                }
            }
            return isValid;
        }

        /// <summary>
        /// Gets the intershop request.
        /// </summary>
        /// <param name="requestUrl">The request URL.</param>
        /// <param name="isUpdateOrderAddressRequest">if set to <c>true</c> [is update order address request].</param>
        /// <param name="bodyData">The body data.</param>
        /// <param name="token">The token.</param>
        /// <returns>Return intershop request</returns>
        private static IntershopServiceRequest GetIntershopRequest(string requestUrl, bool isUpdateOrderAddressRequest, string bodyData, string token)
        {
            return new IntershopServiceRequest
            {
                Url = requestUrl,
                Method = isUpdateOrderAddressRequest ? WebRequestMethods.Http.Put : WebRequestMethods.Http.Post,
                IsUpdateOrderAddressRequest = isUpdateOrderAddressRequest,
                BodyData = bodyData,
                AuthenticationToken = token
            };
        }

        /// <summary>
        /// Gets the service response status.
        /// </summary>
        /// <param name="serviceResponse">The service response.</param>
        /// <returns>Return service response status</returns>
        private static string GetServiceResponseStatus(ServiceResponse serviceResponse)
        {
            var status = OperationStatus.InvalidResponse;
            if (serviceResponse != null)
            {
                if (serviceResponse.HttpStatusCode == HttpStatusCode.NotFound)
                {
                    status = OperationStatus.BookNotFound;
                }
                else if (serviceResponse.HttpStatusCode == HttpStatusCode.BadRequest)
                {
                    status = OperationStatus.InvalidRequest;
                }
                else if (serviceResponse.HttpStatusCode == HttpStatusCode.InternalServerError || serviceResponse.HttpStatusCode == HttpStatusCode.ServiceUnavailable)
                {
                    status = OperationStatus.ServiceNotAvailable;
                }
            }
            return status;
        }

        #endregion
    }
}
