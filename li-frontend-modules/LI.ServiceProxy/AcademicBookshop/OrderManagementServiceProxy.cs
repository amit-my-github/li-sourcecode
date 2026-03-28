using LI.Model.BusinessModel.AcademicBookshop;

namespace LI.ServiceProxy.AcademicBookshop
{
    /// <summary>
    /// Order management service proxy class
    /// </summary>
    public class OrderManagementServiceProxy : ServiceProxyBase, IOrderManagementServiceProxy
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="OrderManagementServiceProxy"/> class.
        /// </summary>
        /// <param name="siteCode">The site code.</param>
        public OrderManagementServiceProxy(string siteCode)
        {
            ServiceUrlPrefix = "api/AcademicBookshop/OrderManagement/";
            SubSiteCode = siteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Pays the order.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns the payment response.
        /// </returns>
        public InitializePaymentResponse PayOrder(OrderPaymentRequest request)
        {
            return MakeRequest<InitializePaymentResponse, OrderPaymentRequest>("PayOrder", ServiceRequestType.Post, request);
        }

        #endregion
    }
}