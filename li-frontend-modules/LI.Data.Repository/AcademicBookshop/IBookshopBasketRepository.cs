using LI.Data.Entity;
using System.Collections.Generic;

namespace LI.Data.Repository.AcademicBookshop
{
    /// <summary>
    /// Interface for Bookshop basket repository
    /// </summary>
    public interface IBookshopBasketRepository
    {
        #region Methods

        /// <summary>
        /// Gets the bookshop basket.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>Return bookshop basket</returns>
        BookshopBasket GetBookshopBasket(int userId);

        /// <summary>
        /// Adds the specified bookshop basket.
        /// </summary>
        /// <param name="bookshopBasket">The bookshop basket.</param>
        /// <returns>Return bookshop  basket identifier</returns>
        long Add(BookshopBasket bookshopBasket);

        /// <summary>
        /// Updates the basket payment metadata.
        /// </summary>
        /// <param name="bookshopBasket">The bookshop basket.</param>
        void UpdateBasketPaymentMetadata(BookshopBasket bookshopBasket);

        /// <summary>
        /// Updates the basket token.
        /// </summary>
        /// <param name="bookshopBasket">The bookshop basket.</param>
        void UpdateBasketToken(BookshopBasket bookshopBasket);

        /// <summary>
        /// Updates the basket identifier.
        /// </summary>
        /// <param name="bookshopBasketId">The bookshop basket identifier.</param>
        /// <param name="basketId">The basket identifier.</param>
        void UpdateBasketIdentifier(long bookshopBasketId, string basketId);

        /// <summary>
        /// Expires the basket.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        void ExpireBasket(int userId);

        /// <summary>
        /// Deletes the specified bookshop basket identifier.
        /// </summary>
        /// <param name="bookshopBasketId">The bookshop basket identifier.</param>
        void Delete(long bookshopBasketId);

        /// <summary>
        /// Gets the bookshop basket item count.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns basket items count
        /// </returns>
        int GetBasketItemCount(int userId);

        /// <summary>
        /// Deletes the by user ids.
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        void DeleteByUserIds(ICollection<int> userIds);

        #endregion
    }
}