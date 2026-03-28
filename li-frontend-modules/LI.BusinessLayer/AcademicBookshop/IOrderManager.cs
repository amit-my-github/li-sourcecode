using LI.Model.BusinessModel.AcademicBookshop;
using System.Collections.Generic;

namespace LI.BusinessLayer.AcademicBookshop
{
    /// <summary>
    /// Interface of order manager class
    /// </summary>
    /// <seealso cref="IBusinessBase" />
    public interface IOrderManager : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Pays the order.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="bankCode">The bank code.</param>
        /// <returns>Returns the payment response.</returns>
        InitializePaymentResponse PayOrder(int userId, string bankCode);

        /// <summary>    
        /// Confirms the order.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>Return order confirmation details</returns>
        BookshopOrder ConfirmOrder(OrderConfirmationRequest request);
        
        /// <summary>
        /// Updates the orders status by communicating service provider for the latest status of order.
        /// </summary>
        /// <param name="bookshopOrderIds">The bookshop order ids.</param>
        /// <returns>
        /// Return status of updating orders status
        /// </returns>
        string UpdateOrderStatus(ICollection<long> bookshopOrderIds);

        #endregion
    }
}