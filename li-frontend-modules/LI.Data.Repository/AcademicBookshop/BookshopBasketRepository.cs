using LI.Data.Entity;
using LI.Data.Framework;
using System;
using System.Collections.Generic;
using System.Linq;

namespace LI.Data.Repository.AcademicBookshop
{
    /// <summary>
    /// Bookshop basket repository class
    /// </summary>
    /// <seealso cref="RepositoryBase" />
    /// <seealso cref="IBookshopBasketRepository" />
    public class BookshopBasketRepository : RepositoryBase, IBookshopBasketRepository
    {
        #region Methods

        /// <summary>
        /// Gets the bookshop basket.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Return bookshop basket
        /// </returns>
        public BookshopBasket GetBookshopBasket(int userId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.BookshopBaskets.FirstOrDefault(x => x.UserId == userId);
            }
        }

        /// <summary>
        /// Adds the specified bookshop basket.
        /// </summary>
        /// <param name="bookshopBasket">The bookshop basket.</param>
        /// <returns>Return bookshop  basket identifier</returns>
        public long Add(BookshopBasket bookshopBasket)
        {
            var bookshopBasketId = 0L;
            if (bookshopBasket != null)
            {
                using (var ctx = new LegalIntelligenceEntitiesExtended())
                {
                    bookshopBasket.DateCreated = DateTime.Now;
                    ctx.BookshopBaskets.Add(bookshopBasket);
                    ctx.SaveChanges();
                    bookshopBasketId = bookshopBasket.Id;
                }
            }
            return bookshopBasketId;
        }

        /// <summary>
        /// Updates the basket payment metadata.
        /// </summary>
        /// <param name="bookshopBasket">The bookshop basket.</param>
        public void UpdateBasketPaymentMetadata(BookshopBasket bookshopBasket)
        {
            if (bookshopBasket != null)
            {
                using (var ctx = new LegalIntelligenceEntitiesExtended())
                {
                    var basket = ctx.BookshopBaskets.FirstOrDefault(x => x.Id == bookshopBasket.Id);
                    if (basket != null)
                    {
                        basket.Tax = bookshopBasket.Tax;
                        basket.Discount = bookshopBasket.Discount;
                        basket.OrderTotal = bookshopBasket.OrderTotal;
                        basket.OrderCurrency = bookshopBasket.OrderCurrency;
                        basket.DateModified = DateTime.Now;
                        ctx.SaveChanges();
                    }
                }
            }
        }

        /// <summary>
        /// Updates the basket token.
        /// </summary>
        /// <param name="bookshopBasket">The bookshop basket.</param>
        public void UpdateBasketToken(BookshopBasket bookshopBasket)
        {            
            if (bookshopBasket != null)
            {
                using (var ctx = new LegalIntelligenceEntitiesExtended())
                {
                    var basket = ctx.BookshopBaskets.FirstOrDefault(x => x.Id == bookshopBasket.Id);
                    if (basket != null)
                    {
                        basket.Token = bookshopBasket.Token;
                        basket.ExpiresAt = bookshopBasket.ExpiresAt;
                        basket.DateModified = DateTime.Now;
                        ctx.SaveChanges();
                    }
                }
            }
            
        }

        /// <summary>
        /// Updates the basket identifier.
        /// </summary>
        /// <param name="bookshopBasketId">The bookshop basket identifier.</param>
        /// <param name="basketId">The basket identifier.</param>
        public void UpdateBasketIdentifier(long bookshopBasketId, string basketId)
        {
            if (bookshopBasketId > 0 && !string.IsNullOrWhiteSpace(basketId))
            {
                using (var ctx = new LegalIntelligenceEntitiesExtended())
                {
                    var basket = ctx.BookshopBaskets.FirstOrDefault(x => x.Id == bookshopBasketId);
                    if (basket != null)
                    {
                        basket.IntershopBasketId = basketId;
                        basket.DateModified = DateTime.Now;
                        ctx.SaveChanges();
                    }
                }
            }
        }

        /// <summary>
        /// Expires the basket.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        public void ExpireBasket(int userId)
        {
            if (userId > 0)
            {
                using (var ctx = new LegalIntelligenceEntitiesExtended())
                {
                    var basket = ctx.BookshopBaskets.FirstOrDefault(x => x.UserId == userId);
                    if (basket != null)
                    {
                        basket.ExpiresAt = DateTime.Now.AddDays(-1);
                        basket.DateModified = DateTime.Now;
                        ctx.SaveChanges();
                    }
                }
            }
        }

        /// <summary>
        /// Deletes the specified bookshop basket identifier.
        /// </summary>
        /// <param name="bookshopBasketId">The bookshop basket identifier.</param>
        public void Delete(long bookshopBasketId)
        {
            if (bookshopBasketId > 0)
            {
                using (var ctx = new LegalIntelligenceEntitiesExtended())
                {
                    var basket = ctx.BookshopBaskets.FirstOrDefault(x => x.Id == bookshopBasketId);
                    if (basket != null)
                    {
                        ctx.BookshopBaskets.Remove(basket);
                        ctx.SaveChanges();
                    }
                }
            }
        }

        /// <summary>
        /// Gets the bookshop basket item count.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns basket items count
        /// </returns>
        public int GetBasketItemCount(int userId)
        {
            if (userId > 0)
            {
                using (var ctx = new LegalIntelligenceEntitiesExtended())
                {
                    return ctx.BookshopBaskets.Join(ctx.BookshopBasketItems, b => b.Id, bi => bi.BookshopBasketId, (b, bi) => new { b, bi }).Count(x => x.b.UserId == userId);
                }
            }
            return 0;
        }

        /// <summary>
        /// Deletes the by user ids.
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        public void DeleteByUserIds(ICollection<int> userIds)
        {
            if (userIds != null && userIds.Count > 0)
            {
                using (var ctx = new LegalIntelligenceEntitiesExtended())
                {
                    var baskets = ctx.BookshopBaskets.Where(x => userIds.Contains(x.UserId)).Select(x => x).ToList();
                    foreach (var basket in baskets)
                    {
                        var basketItems = ctx.BookshopBasketItems.Where(x => x.BookshopBasketId == basket.Id).Select(x => x).ToList();
                        ctx.BookshopBasketItems.RemoveRange(basketItems);
                        ctx.BookshopBaskets.Remove(basket);
                    }
                    ctx.SaveChanges();
                }
            }
        }

        #endregion
    }
}
