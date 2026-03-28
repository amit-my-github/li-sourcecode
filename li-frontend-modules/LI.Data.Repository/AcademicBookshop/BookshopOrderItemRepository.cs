using LI.Data.Entity;
using LI.Data.Framework;
using System.Collections.Generic;
using System.Linq;
using LI.Core.Common.Constants.AcademicBookshop;

namespace LI.Data.Repository.AcademicBookshop
{
    /// <summary>
    /// Bookshop order item repository
    /// </summary>
    /// <seealso cref="RepositoryBase" />
    /// <seealso cref="IBookshopOrderItemRepository" />
    public class BookshopOrderItemRepository : RepositoryBase, IBookshopOrderItemRepository
    {
        #region Methods

        /// <summary>
        /// Gets the bookshop order items.
        /// </summary>
        /// <param name="bookshopOrderId">The bookshop order identifier.</param>
        /// <returns>Get bookshop order items</returns>
        public ICollection<BookshopOrderItem> GetOrderItems(long bookshopOrderId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.BookshopOrderItems.Where(x => x.BookshopOrderId == bookshopOrderId).ToList();
            }
        }

        /// <summary>
        /// Adds the specified bookshop order item.
        /// </summary>
        /// <param name="bookshopOrderItems">The bookshop order items.</param>
        public void Add(ICollection<BookshopOrderItem> bookshopOrderItems)
        {
            if (bookshopOrderItems != null && bookshopOrderItems.Count > 0)
            {
                using (var ctx = new LegalIntelligenceEntitiesExtended())
                {
                    ctx.BookshopOrderItems.AddRange(bookshopOrderItems);
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Gets the product identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="productId">The product identifier.</param>
        /// <returns>
        /// Returns product id of requested item.
        /// </returns>
        public string GetProductId(int userId, string productId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return (from bs in ctx.BookshopOrders
                        join itm in ctx.BookshopOrderItems on bs.Id equals itm.BookshopOrderId
                        where bs.UserId == userId && itm.ProductId == productId && !(bs.Status == BookshopOrderStatus.Fail || bs.Status == BookshopOrderStatus.Cancel || bs.Status == BookshopOrderStatus.AccessRevoked)
                        select itm.ProductId).FirstOrDefault();
            }
        }

        /// <summary>
        /// Gets the free product identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="productId">The product identifier.</param>
        /// <returns>Returns product id of requested item.</returns>
        public string GetFreeProductId(int userId, string productId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return (from bs in ctx.BookshopOrders
                    join itm in ctx.BookshopOrderItems on bs.Id equals itm.BookshopOrderId
                    where bs.UserId == userId && itm.ProductId == productId && bs.Status == BookshopOrderStatus.SuccessWithFreeAccess
                    select itm.ProductId).FirstOrDefault();
            }
        }

        #endregion
    }
}
