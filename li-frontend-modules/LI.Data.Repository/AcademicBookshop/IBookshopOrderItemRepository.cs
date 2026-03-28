using LI.Data.Entity;
using System.Collections.Generic;

namespace LI.Data.Repository.AcademicBookshop
{
    /// <summary>
    /// Interface of bookshop order item repository
    /// </summary>
    public interface IBookshopOrderItemRepository
    {
        #region Methods

        /// <summary>
        /// Gets the bookshop order items.
        /// </summary>
        /// <param name="bookshopOrderId">The bookshop order identifier.</param>
        /// <returns>Get bookshop order items</returns>
        ICollection<BookshopOrderItem> GetOrderItems(long bookshopOrderId);

        /// <summary>
        /// Adds the specified bookshop order item.
        /// </summary>
        /// <param name="bookshopOrderItems">The bookshop order items.</param>
        void Add(ICollection<BookshopOrderItem> bookshopOrderItems);


        /// <summary>
        /// Gets the product identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="productId">The product identifier.</param>
        /// <returns>
        /// Returns product item based on product id.
        /// </returns>
        string GetProductId(int userId, string productId);

        /// <summary>
        /// Gets the free product identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="productId">The product identifier.</param>
        /// <returns>Returns product id of requested item.</returns>
        string GetFreeProductId(int userId, string productId);

        #endregion
    }
}