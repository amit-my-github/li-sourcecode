using System.Collections.Generic;
using System.Globalization;

namespace LI.ServiceProxy.AcademicBookshop
{
    /// <summary>
    /// Checkout service proxy class
    /// </summary>
    public class CheckoutServiceProxy : ServiceProxyBase, ICheckoutServiceProxy
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="CheckoutServiceProxy"/> class.
        /// </summary>
        /// <param name="siteCode">The site code.</param>
        public CheckoutServiceProxy(string siteCode)
        {
            ServiceUrlPrefix = "api/AcademicBookshop/Checkout/";
            SubSiteCode = siteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Logs the checkout details.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        public void LogCheckoutDetails(int userId)
        {
            var queryParam = new Dictionary<string, string>
            {
                {"userId", userId.ToString(CultureInfo.InvariantCulture)}
            };
            GetRequest<object>("LogCheckoutDetails", queryParam);
        }

        #endregion
    }
}