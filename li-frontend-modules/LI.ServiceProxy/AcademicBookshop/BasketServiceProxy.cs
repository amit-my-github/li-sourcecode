using LI.Model.BusinessModel.AcademicBookshop;
using System.Collections.Generic;
using System.Globalization;

namespace LI.ServiceProxy.AcademicBookshop
{
    /// <summary>
    /// Basket service proxy class
    /// </summary>
    public class BasketServiceProxy : ServiceProxyBase, IBasketServiceProxy
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="BasketServiceProxy"/> class.
        /// </summary>
        /// <param name="siteCode">The site code.</param>
        public BasketServiceProxy(string siteCode)
        {
            ServiceUrlPrefix = "api/AcademicBookshop/Basket/";
            SubSiteCode = siteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the basket.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns the basket.
        /// </returns>
        public BookshopBasket GetBasket(int userId)
        {
            var queryParam = new Dictionary<string, string>
            {
                {"userId", userId.ToString(CultureInfo.InvariantCulture)}
            };
            return GetRequest<BookshopBasket>("GetBasket", queryParam);
        }

        /// <summary>
        /// Removes the product.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>Returns the status</returns>
        public string RemoveProduct(DeleteBasketItemRequest requestData)
        {
            return MakeRequest<string, DeleteBasketItemRequest>("RemoveProduct", ServiceRequestType.Post, requestData);
        }

        /// <summary>
        /// Gets the basket item count.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns basket item count
        /// </returns>
        public int GetBasketItemCount(int userId)
        {
            var queryParam = new Dictionary<string, string>
            {
                {"userId", userId.ToString(CultureInfo.InvariantCulture)}
            };
            return GetRequest<int>("GetBasketItemCount", queryParam);
        }

        #endregion
    }
}