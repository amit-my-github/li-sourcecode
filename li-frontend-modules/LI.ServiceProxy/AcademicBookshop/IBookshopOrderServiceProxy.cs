using LI.Model.BusinessModel.AcademicBookshop;

namespace LI.ServiceProxy.AcademicBookshop
{
    /// <summary>
    /// Bookshop service proxy base interface
    /// </summary>
    /// <seealso cref="IServiceProxyBase" />
    public interface IBookshopOrderServiceProxy : IServiceProxyBase
    {
        #region Methods

        /// <summary>
        /// Validates the order confirmation.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>Return status of order confirmation request</returns>
        string ValidateOrderConfirmation(OrderConfirmationRequest request);

        /// <summary>
        /// Confirms the order.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>Return confirmed order information</returns>
        BookshopOrder ConfirmOrder(OrderConfirmationRequest request);

        /// <summary>
        /// Adds the free product.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns response status free book added successfully or not.
        /// </returns>
        string AddOpenAccess(ProductRequest request);

        /// <summary>
        /// Gets the open access status.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="productId">The product identifier.</param>
        /// <returns>Returns status of free product</returns>
        string GetOpenAccessStatus(int userId, string productId);

        /// <summary>
        /// Saves the bookshop purchase questionnaire.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns status.
        /// </returns>
        string SaveBookshopBookPurchaseQuestionnaire(BookshopBookPurchaseQuestionnaireRequest request);

        #endregion
    }
}