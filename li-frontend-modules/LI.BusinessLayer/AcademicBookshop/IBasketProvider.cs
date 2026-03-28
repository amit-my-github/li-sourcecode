using LI.Model.BusinessModel.AcademicBookshop;

namespace LI.BusinessLayer.AcademicBookshop
{
    /// <summary>
    /// Interface for Basket provider class
    /// </summary>
    /// <seealso cref="IBusinessBase" />
    public interface IBasketProvider : IBusinessBase
    {
        #region Method

        /// <summary>
        /// Gets the basket.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>Return basket details</returns>
        /// <returns>Returns the basket details</returns>
        BookshopBasket GetBasket(int userId);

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