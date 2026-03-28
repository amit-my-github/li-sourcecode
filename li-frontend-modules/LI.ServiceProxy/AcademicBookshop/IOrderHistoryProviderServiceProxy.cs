using LI.Model.BusinessModel.AcademicBookshop;

namespace LI.ServiceProxy.AcademicBookshop
{
    /// <summary>
    /// Interface for Order History Provider Service Proxy.
    /// </summary>
    public interface IOrderHistoryProviderServiceProxy : IServiceProxyBase
    {
        #region Methods

        /// <summary>
        /// Gets the orders history.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns orders history information.
        /// </returns>
        OrderHistoryResponse GetOrdersHistory(OrderHistoryRequest request);

        /// <summary>
        /// Gets the order items.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>Returns order information</returns>
        Order GetOrderItems(OrderRequest request);

        /// <summary>
        /// Gets the order history identifier.
        /// </summary>
        /// <param name="orderId">The order identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>Returns order Id</returns>
        long GetOrderHistoryId(long orderId, int userId);

        #endregion
    }
}