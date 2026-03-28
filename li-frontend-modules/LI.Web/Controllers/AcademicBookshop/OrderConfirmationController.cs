using AutoMapper;
using LI.Core.Common.Constants.AcademicBookshop;
using LI.Core.Security;
using LI.Model.BusinessModel.AcademicBookshop;
using LI.ServiceProxy.AcademicBookshop;
using LI.ServiceProxy.Extensions;
using LI.ServiceProxy.Ioc;
using LI.Web.Core.Attributes;
using LI.Web.Core.Controllers;
using LI.Web.Core.General;
using LI.Web.Core.General.WebConstants;
using LI.Web.ViewModel.AcademicBookshop;
using StructureMap;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Linq;
using System.Web.Mvc;

namespace LI.Web.Controllers.AcademicBookshop
{
    /// <summary>
    /// Order confirmation controller.
    /// </summary>
    [AcademicBookshopAuthorization]
    public class OrderConfirmationController : BaseController
    {
        #region Member variables
        
        /// <summary>
        /// The bookshop order service proxy
        /// </summary>
        private IBookshopOrderServiceProxy _bookshopOrderServiceProxy;

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the bookshop order service.
        /// </summary>
        /// <value>
        /// The bookshop order service.
        /// </value>
        public IBookshopOrderServiceProxy BookshopOrderService
        {
            get => _bookshopOrderServiceProxy ?? (_bookshopOrderServiceProxy = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IBookshopOrderServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode }));
            set => _bookshopOrderServiceProxy = value;
        }

        #endregion

        #region Actions

        /// <summary>
        /// Orders the confirmation.
        /// </summary>
        /// <param name="k">The key which has status, tracker identifier and checksum, all combined with order confirmation query string separator.</param>
        /// <returns>
        /// Return order confirmation result page
        /// </returns>
        [SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "k")]
        public ActionResult Index(string k)
        {
            var request = CreateOrderConfirmationRequest(k);
            var viewmodel = new OrderConfirmationViewModel();
            var status = ValidateOrderConfirmation(request);
            if (string.Equals(status, OperationStatus.Success, StringComparison.OrdinalIgnoreCase))
            {
                var orderConfirmationRequest = Mapper.Map<Model.OrderConfirmationRequest, OrderConfirmationRequest>(request);
                orderConfirmationRequest.UserId = SessionManager.UserId ?? 0;
                var confirmOrderResponse = BookshopOrderService.ConfirmOrder(orderConfirmationRequest);
                if (confirmOrderResponse != null)
                {
                    viewmodel.StatusCode = confirmOrderResponse.StatusCode;
                    if (string.Equals(confirmOrderResponse.StatusCode, OperationStatus.Success, StringComparison.OrdinalIgnoreCase))
                    {
                        var bookshopOrder = Mapper.Map<BookshopOrder, OrderConfirmationViewModel>(confirmOrderResponse);
                        if (bookshopOrder != null)
                        {
                            viewmodel = bookshopOrder;
                            viewmodel.OrderStatus = !string.IsNullOrWhiteSpace(bookshopOrder.OrderStatus) && !string.Equals(bookshopOrder.OrderStatus, request.Status, StringComparison.OrdinalIgnoreCase) ? bookshopOrder.OrderStatus : request.Status;
                        }
                    }
                }
            }
            else if (string.Equals(status, ErrorCode.OrderConfirmationInvalidRequest, StringComparison.OrdinalIgnoreCase) || string.Equals(status, ErrorCode.OrderConfirmationRequestedDataHasBeenAltered, StringComparison.OrdinalIgnoreCase) || string.Equals(status, OperationStatus.InvalidRequest, StringComparison.OrdinalIgnoreCase))
            {
                if (string.Equals(status, OperationStatus.InvalidRequest, StringComparison.OrdinalIgnoreCase))
                {
                    status = ErrorCode.OrderConfirmationInvalidRequest;
                }
                return Redirect(GetApplicationErrorPageUrl(status));
            }
            else
            {
                viewmodel.StatusCode = status;
            }

            return View(viewmodel);
        }

        #endregion

        #region Methods

        /// <summary>
        /// Creates the order confirmation request.
        /// </summary>
        /// <param name="key">The key.</param>
        /// <returns>Order confirmation request</returns>
        private static Model.OrderConfirmationRequest CreateOrderConfirmationRequest(string key)
        {
            Model.OrderConfirmationRequest orderConfirmationRequest = null;
            if (!string.IsNullOrWhiteSpace(key) && key.IndexOf(OrderConfirmationRequestQueryString.Separator, StringComparison.Ordinal) > -1)
            {
                var queryStringParts = key.Split(OrderConfirmationRequestQueryString.Separator.ToCharArray(), StringSplitOptions.RemoveEmptyEntries).ToList();
                if (queryStringParts.Count == 3)
                {
                    orderConfirmationRequest = new Model.OrderConfirmationRequest
                    {
                        Status = queryStringParts[0],
                        TrackerId = queryStringParts[1],
                        Checksum = queryStringParts[2]
                    };
                }
            }
            return orderConfirmationRequest;
        }

        /// <summary>
        /// Validates the order confirmation.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>Return status of order confirmation</returns>
        private string ValidateOrderConfirmation(Model.OrderConfirmationRequest request)
        {
            string status;
            if (request == null || string.IsNullOrWhiteSpace(request.Status) || string.IsNullOrWhiteSpace(request.TrackerId) || string.IsNullOrWhiteSpace(request.Checksum))
            {
                status = ErrorCode.OrderConfirmationInvalidRequest;
            }
            else
            {
                var queryStringDict = new Dictionary<string, string> { { "s", request.Status }, { "t", request.TrackerId } };
                var isValid = QueryStringValidator.IsValid(request.Checksum, queryStringDict);
                if (isValid)
                {
                    var orderTrackingRequest = Mapper.Map<Model.OrderConfirmationRequest, OrderConfirmationRequest>(request);
                    orderTrackingRequest.UserId = SessionManager.UserId ?? 0;
                    status = BookshopOrderService.ValidateOrderConfirmation(orderTrackingRequest);
                }
                else
                {
                    status = ErrorCode.OrderConfirmationRequestedDataHasBeenAltered;
                }
            }
            return status;
        }

        /// <summary>
        /// Gets the application error page URL.
        /// </summary>
        /// <param name="orderConfirmationAction">The order confirmation action.</param>
        /// <returns>
        /// Returns error page url with message
        /// </returns>
        [SuppressMessage("ReSharper", "Html.PathError")]
        private string GetApplicationErrorPageUrl(string orderConfirmationAction)
        {
            return string.Format(CultureInfo.InvariantCulture, "{0}{1}", Url.Content("~/AppError?type="), orderConfirmationAction);
        }

        #endregion

    }
}