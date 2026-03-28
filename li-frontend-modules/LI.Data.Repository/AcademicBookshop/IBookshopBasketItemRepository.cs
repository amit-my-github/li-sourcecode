using LI.Data.Entity;
using System.Collections.Generic;

namespace LI.Data.Repository.AcademicBookshop
{
    /// <summary>
    /// Interface of bookshop basket item repository
    /// </summary>
    public interface IBookshopBasketItemRepository
    {
        #region Methods

        /// <summary>
        /// Gets the bookshop basket items.
        /// </summary>
        /// <param name="bookshopBasketId">The bookshop basket identifier.</param>
        /// <returns>Returns bookshop basket items</returns>
        ICollection<BookshopBasketItem> GetBookshopBasketItems(long bookshopBasketId);

        /// <summary>
        /// Gets the bookshop basket items count.
        /// </summary>
        /// <param name="bookshopBasketId">The bookshop basket identifier.</param>
        /// <returns>Returns bookshop basket items count</returns>
        int GetBookshopBasketItemsCount(long bookshopBasketId);

        /// <summary>
        /// Adds the bookshop basket items.
        /// </summary>
        /// <param name="basketItems">The basket items.</param>
        void AddBookshopBasketItems(ICollection<BookshopBasketItem> basketItems);

        /// <summary>
        /// Updates the bookshop basket product information.
        /// </summary>
        /// <param name="basketItem">The basket item.</param>
        void UpdateBookshopBasketProductInformation(BookshopBasketItem basketItem);

        /// <summary>
        /// Deletes the specified product identifier.
        /// </summary>
        /// <param name="productId">The product identifier.</param>
        /// <param name="bookshopBasketId">The bookshop basket identifier.</param>
        void Delete(string productId, long bookshopBasketId);

        /// <summary>
        /// Deletes the specified bookshop basket identifier.
        /// </summary>
        /// <param name="bookshopBasketId">The bookshop basket identifier.</param>
        void Delete(long bookshopBasketId);

        /// <summary>
        /// Gets the basket item details.
        /// </summary>
        /// <param name="productId">The product identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns the basket item details.
        /// </returns>
        BookshopBasketItem GetBasketItemDetails(string productId, int userId);

        /// <summary>
        /// Gets the bookshop basket product ids.
        /// </summary>
        /// <param name="bookshopBasketId">The bookshop basket identifier.</param>
        /// <returns>Returns the bookshop basket product ids.</returns>
        ICollection<string> GetBookshopBasketProductIds(long bookshopBasketId);

        #endregion
    }
}