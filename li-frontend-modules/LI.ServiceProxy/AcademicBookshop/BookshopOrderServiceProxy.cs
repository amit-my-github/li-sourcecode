using LI.Model.BusinessModel.AcademicBookshop;
using System.Collections.Generic;
using System.Globalization;

namespace LI.ServiceProxy.AcademicBookshop
{
    /// <summary>
    /// Bookshop order service proxy
    /// </summary>
    /// <seealso cref="ServiceProxyBase" />
    /// <seealso cref="IBookshopOrderServiceProxy" />
    /// <seealso cref="ServiceProxyBase" />
    public class BookshopOrderServiceProxy : ServiceProxyBase, IBookshopOrderServiceProxy
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="BookshopOrderServiceProxy"/> class.
        /// </summary>
        /// <param name="siteCode">The site code.</param>
        public BookshopOrderServiceProxy(string siteCode)
        {
            ServiceUrlPrefix = "api/AcademicBookshop/BookshopOrder/";
            SubSiteCode = siteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Validates the order confirmation.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>Return status of order confirmation request</returns>
        public string ValidateOrderConfirmation(OrderConfirmationRequest request)
        {
            return MakeRequest<string, OrderConfirmationRequest>("ValidateOrderConfirmation", ServiceRequestType.Post, request);
        }

        /// <summary>
        /// Confirms the order.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>Return confirmed order information</returns>
        public BookshopOrder ConfirmOrder(OrderConfirmationRequest request)
        {
            return MakeRequest<BookshopOrder, OrderConfirmationRequest>("ConfirmOrder", ServiceRequestType.Post, request);
        }

        /// <summary>
        /// Adds the free product.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns response status free book added successfully or not.
        /// </returns>
        public string AddOpenAccess(ProductRequest request)
        {
            return MakeRequest<string, ProductRequest>("AddOpenAccess", ServiceRequestType.Post, request);
        }


        /// <summary>
        /// Gets the academic book.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="productId">The product identifier.</param>
        /// <returns>Returns status of free product</returns>
        public string GetOpenAccessStatus(int userId, string productId)
        {
            var queryParam = new Dictionary<string, string>
            {
                {"userId", userId.ToString(CultureInfo.CurrentCulture)},
                {"productId", productId}
            };
            return GetRequest<string>("GetOpenAccessStatus", queryParam);
        }

        /// <summary>
        /// Saves the bookshop purchase questionnaire.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns status.
        /// </returns>
        public string SaveBookshopBookPurchaseQuestionnaire(BookshopBookPurchaseQuestionnaireRequest request)
        {
            return MakeRequest<string, BookshopBookPurchaseQuestionnaireRequest>("SaveBookshopBookPurchaseQuestionnaire", ServiceRequestType.Post, request);
        }

        #endregion
    }
}
