using LI.Model.BusinessModel.AcademicBookshop;

namespace LI.ServiceProxy.AcademicBookshop
{
    /// <summary>
    /// Interface for the order management service proxy.
    /// </summary>
    public interface IOrderManagementServiceProxy : IServiceProxyBase
    {
        #region Methods

        /// <summary>
        /// Pays the order.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns the payment response.
        /// </returns>
        InitializePaymentResponse PayOrder(OrderPaymentRequest request);

        #endregion
    }
}