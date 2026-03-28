using LI.Model.BusinessModel.AcademicBookshop;

namespace LI.BusinessLayer.AcademicBookshop
{

    /// <summary>
    /// Inter face for Order History Provider 
    /// </summary>
    /// <seealso cref="IBusinessBase" />
    public interface IOrderHistoryProvider : IBusinessBase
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
        /// Gets the order.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        ///  Returns order information
        /// </returns>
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