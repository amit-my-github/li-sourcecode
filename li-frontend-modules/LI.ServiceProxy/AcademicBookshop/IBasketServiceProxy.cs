using LI.Model.BusinessModel.AcademicBookshop;

namespace LI.ServiceProxy.AcademicBookshop
{
    /// <summary>
    /// Interface for the basket service proxy.
    /// </summary>
    public interface IBasketServiceProxy : IServiceProxyBase
    {
        #region Methods

        /// <summary>
        /// Gets the basket.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>Returns the basket.</returns>
        BookshopBasket GetBasket(int userId);

        /// <summary>
        /// Removes the product.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>Returns the status</returns>
        string RemoveProduct(DeleteBasketItemRequest requestData);

        /// <summary>
        /// Gets the basket item count.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        ///  Returns basket item count  
        /// </returns>
        int GetBasketItemCount(int userId);

        #endregion
    }
}