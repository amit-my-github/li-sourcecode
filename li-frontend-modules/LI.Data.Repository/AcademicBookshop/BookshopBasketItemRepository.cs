using LI.Data.Entity;
using LI.Data.Framework;
using System.Collections.Generic;
using System.Linq;

namespace LI.Data.Repository.AcademicBookshop
{
    /// <summary>
    /// Bookshop basket item repository
    /// </summary>
    /// <seealso cref="RepositoryBase" />
    /// <seealso cref="IBookshopBasketItemRepository" />
    public class BookshopBasketItemRepository : RepositoryBase, IBookshopBasketItemRepository
    {
        #region Methods

        /// <summary>
        /// Gets the bookshop basket items.
        /// </summary>
        /// <param name="bookshopBasketId">The bookshop basket identifier.</param>
        /// <returns>Returns bookshop basket items</returns>
        public ICollection<BookshopBasketItem> GetBookshopBasketItems(long bookshopBasketId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.BookshopBasketItems.Where(x => x.BookshopBasketId == bookshopBasketId).ToList();
            }
        }

        /// <summary>
        /// Gets the bookshop basket items count.
        /// </summary>
        /// <param name="bookshopBasketId">The bookshop basket identifier.</param>
        /// <returns>Returns bookshop basket items count</returns>
        public int GetBookshopBasketItemsCount(long bookshopBasketId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.BookshopBasketItems.Count(x => x.BookshopBasketId == bookshopBasketId);
            }
        }

        /// <summary>
        /// Adds the bookshop basket items.
        /// </summary>
        /// <param name="basketItems">The basket items.</param>
        public void AddBookshopBasketItems(ICollection<BookshopBasketItem> basketItems)
        {
            if (basketItems != null && basketItems.Count > 0)
            {
                using (var ctx = new LegalIntelligenceEntitiesExtended())
                {
                    ctx.BookshopBasketItems.AddRange(basketItems);
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Updates the bookshop basket product information.
        /// </summary>
        /// <param name="basketItem">The basket item.</param>
        public void UpdateBookshopBasketProductInformation(BookshopBasketItem basketItem)
        {
            if (basketItem != null)
            {
                using (var ctx = new LegalIntelligenceEntitiesExtended())
                {
                    var existingBasketItem = ctx.BookshopBasketItems.FirstOrDefault(x => x.Id == basketItem.Id);
                    if (existingBasketItem != null)
                    {
                        existingBasketItem.ProductName = basketItem.ProductName;
                        existingBasketItem.RegularPrice = basketItem.RegularPrice;
                        existingBasketItem.ActualPrice = basketItem.ActualPrice;
                        existingBasketItem.RegularTotalPrice = basketItem.RegularTotalPrice;
                        existingBasketItem.ActualTotalPrice = basketItem.ActualTotalPrice;
                        existingBasketItem.TaxPercentage = basketItem.TaxPercentage;
                        existingBasketItem.Quantity = basketItem.Quantity;
                        ctx.SaveChanges();
                    }
                }
            }
        }

        /// <summary>
        /// Deletes the specified product identifier.
        /// </summary>
        /// <param name="productId">The product identifier.</param>
        /// <param name="bookshopBasketId">The bookshop basket identifier.</param>
        public void Delete(string productId, long bookshopBasketId)
        {
            if (bookshopBasketId > 0 && !string.IsNullOrWhiteSpace(productId))
            {
                using (var ctx = new LegalIntelligenceEntitiesExtended())
                {
                    var basketItem = ctx.BookshopBasketItems.FirstOrDefault(x => x.BookshopBasketId == bookshopBasketId && x.ProductId == productId);
                    if (basketItem != null)
                    {
                        ctx.BookshopBasketItems.Remove(basketItem);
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
                    var basketItems = ctx.BookshopBasketItems.Where(x => x.BookshopBasketId == bookshopBasketId).ToList();
                    if (basketItems.Count > 0)
                    {
                        ctx.BookshopBasketItems.RemoveRange(basketItems);
                        ctx.SaveChanges();
                    }
                }
            }
        }

        /// <summary>
        /// Gets the basket item details.
        /// </summary>
        /// <param name="productId">The product identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns the basket item details.
        /// </returns>
        public BookshopBasketItem GetBasketItemDetails(string productId, int userId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.BookshopBaskets.Join(ctx.BookshopBasketItems, b => b.Id, bi => bi.BookshopBasketId, (b, bi) => new { b, bi }).Where(x => x.b.UserId == userId && x.bi.ProductId == productId).Select(x => x.bi).FirstOrDefault();
            }
        }

        /// <summary>
        /// Gets the bookshop basket product ids.
        /// </summary>
        /// <param name="bookshopBasketId">The bookshop basket identifier.</param>
        /// <returns>Returns the bookshop basket product ids.</returns>
        public ICollection<string> GetBookshopBasketProductIds(long bookshopBasketId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.BookshopBasketItems.Where(x => x.BookshopBasketId == bookshopBasketId).Select(x => x.ProductId).ToList();
            }
        }

        #endregion
    }
}
