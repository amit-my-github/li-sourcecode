using System.Collections.Generic;
using System.Globalization;
using LI.Model.BusinessModel.AcademicBookshop;

namespace LI.ServiceProxy.AcademicBookshop
{
    /// <summary>
    /// Order History Provider Service Proxy.
    /// </summary>
    public class OrderHistoryProviderServiceProxy : ServiceProxyBase, IOrderHistoryProviderServiceProxy
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="OrderHistoryProviderServiceProxy"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        public OrderHistoryProviderServiceProxy(string subSiteCode)
        {
            ServiceUrlPrefix = "api/AcademicBookshop/OrderHistoryProvider/";
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the orders history.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns orders history information.
        /// </returns>
        public OrderHistoryResponse GetOrdersHistory(OrderHistoryRequest request)
        {
            return MakeRequest<OrderHistoryResponse, OrderHistoryRequest>("GetOrdersHistory", ServiceRequestType.Post, request);
        }

        /// <summary>
        /// Gets the order items.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns order information
        /// </returns>
        public Order GetOrderItems(OrderRequest request)
        {
            return MakeRequest<Order, OrderRequest>("GetOrderItems", ServiceRequestType.Post, request);
        }

        /// <summary>
        /// Gets the order history identifier.
        /// </summary>
        /// <param name="orderId">The order identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns order Id
        /// </returns>
        public long GetOrderHistoryId(long orderId, int userId)
        {
            var queryParam = new Dictionary<string, string>
            {
                {"userId", userId.ToString(CultureInfo.InvariantCulture)},
                {"orderId", orderId.ToString(CultureInfo.InvariantCulture)}
            };
            return GetRequest<long>("GetOrderHistoryId", queryParam);
        }

        #endregion
    }
}