using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Model.BusinessModel.AcademicBookshop;
using LI.ServiceProxy.AcademicBookshop;
using LI.ServiceProxy.Extensions;
using LI.ServiceProxy.Ioc;
using LI.Web.Core.Attributes;
using LI.Web.Core.Controllers;
using LI.Web.Core.General;
using LI.Web.Core.General.WebConstants;
using LI.Web.Core.Resources;
using LI.Web.Infrastructure.Attributes;
using LI.Web.Model;
using LI.Web.ViewModel.AcademicBookshop;
using StructureMap;
using System.Net;
using System.Text;
using System.Web.Mvc;
using System.Web.SessionState;

namespace LI.Web.Controllers.AcademicBookshop
{
    /// <summary>
    /// Order Controller Class
    /// </summary>
    [AcademicBookshopAuthorization]
    public class OrderHistoryController : BaseController
    {
        #region Member variables

        /// <summary>
        /// The order history provider service proxy
        /// </summary>
        private IOrderHistoryProviderServiceProxy _orderHistoryProviderServiceProxy;

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the order history provider service proxy.
        /// </summary>
        /// <value>
        /// The order history provider service proxy.
        /// </value>
        public IOrderHistoryProviderServiceProxy OrderHistoryProviderServiceProxy
        {
            get => _orderHistoryProviderServiceProxy ?? (_orderHistoryProviderServiceProxy = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IOrderHistoryProviderServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode }));
            set => _orderHistoryProviderServiceProxy = value;
        }

        #endregion

        #region Actions

        /// <summary>
        /// Indexes the specified request.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns order history view 
        /// </returns>
        [HttpGet]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public ActionResult Index(BookshopOrderHistoryRequest request)
        {
            var orderHistoryViewModel = new BookshopOrderHistoryViewModel();
            if (request != null)
            {
                orderHistoryViewModel.SelectedFilters.AddRange(request.SelectedFilters);
                orderHistoryViewModel.SearchText = CommonFunction.RemoveUnsafeCharacters(request.SearchText);
            }
            return View(orderHistoryViewModel);
        }


        /// <summary>
        /// Gets the order history.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns order history view model. 
        /// </returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public JsonResult GetOrderHistory(BookshopOrderHistoryRequest request)
        {
            var orderHistoryViewModel = new BookshopOrderHistoryViewModel();
            if (request == null) return Json(orderHistoryViewModel, ContentType.ApplicationJson, Encoding.UTF8);
            var libraryBookRequest = new OrderHistoryRequest { PageNumber = request.PageNumber, SearchText = request.SearchText, UserId = SessionManager.UserId ?? 0 };
            if (request.SelectedFilters.HasItem())
            {
                libraryBookRequest.SelectedFilters.AddRange(request.SelectedFilters);
            }
            var response = OrderHistoryProviderServiceProxy.GetOrdersHistory(libraryBookRequest);
            if (response != null)
            {
                if (response.Orders.HasItem())
                {
                    orderHistoryViewModel.Orders.AddRange(response.Orders);
                }
                if (response.Filters.HasItem())
                {
                    orderHistoryViewModel.Filters.AddRange(response.Filters);
                }
                orderHistoryViewModel.TotalCount = response.TotalCount;
            }
            return Json(orderHistoryViewModel, ContentType.ApplicationJson, Encoding.UTF8);
        }

        /// <summary>
        /// Loads order.
        /// </summary>
        /// <param name="orderId">The order identifier.</param>
        /// <returns>
        /// Returns Action result
        /// </returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        public ActionResult LoadOrder(long? orderId)
        {
            var orderHistoryId = OrderHistoryProviderServiceProxy.GetOrderHistoryId(orderId ?? 0, SessionManager.UserId ?? 0);
            if (orderHistoryId > 0)
            {
                var bookshopOrderDetailsViewModel = new BookshopOrderItemsViewModel
                {
                    OrderId = orderId ?? 0
                };
                return PartialView(PartialViewPath.BookshopOrderItems, bookshopOrderDetailsViewModel);
            }
            return new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
        }

        /// <summary>
        /// Gets the order items.
        /// </summary>
        /// <param name="orderId">The order identifier.</param>
        /// <returns>Returns order item details</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "isbn")]
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        public ActionResult GetOrderItems(long orderId)
        {
            var orderVm = new BookshopOrderItemsViewModel();
            var orderHistoryId = OrderHistoryProviderServiceProxy.GetOrderHistoryId(orderId > 0 ? orderId : 0, SessionManager.UserId ?? 0);
            if (orderHistoryId > 0)
            {
                var bookRequest = new OrderRequest { OrderId = orderId, UserId = SessionManager.UserId ?? 0 };
                var response = OrderHistoryProviderServiceProxy.GetOrderItems(bookRequest);
                if (response != null)
                {
                    orderVm.OrderInformation.OrderCurrency = response.OrderCurrency;
                    orderVm.OrderInformation.OrderTotal = response.OrderTotal;
                    orderVm.OrderInformation.CustomerOrderReference = response.CustomerOrderReference;
                    orderVm.OrderInformation.Status = response.Status;
                    orderVm.OrderInformation.OrderDate = response.OrderDate;
                    orderVm.OrderInformation.FormattedOrderTotal = response.FormattedOrderTotal;
                    orderVm.OrderInformation.PaymentProviderName = response.PaymentProviderName;
                    orderVm.OrderInformation.Discount = response.Discount;
                    orderVm.OrderInformation.FormattedDiscount = response.FormattedDiscount;
                    if (response.OrderItems.HasItem())
                    {
                        foreach (var item in response.OrderItems)
                        {
                            orderVm.OrderInformation.OrderItems.Add(new Model.OrderItem
                            {
                                Authors = item.Authors,
                                Publisher = item.Publisher,
                                ProductId = item.ProductId,
                                ProductName = item.ProductName,
                                ActualPrice = item.ActualPrice,
                                FormattedActualPrice = item.FormattedActualPrice,
                                DocumentId = item.DocumentId,
                                RegularPrice = item.RegularPrice,
                                FormattedRegularPrice = item.FormattedRegularPrice,
                                HasDiscount = item.RegularPrice > item.ActualPrice
                            });
                        }
                    }
                }
                return Json(orderVm, ContentType.ApplicationJson, Encoding.UTF8);
            }
            return new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
        }

        #endregion

    }
}