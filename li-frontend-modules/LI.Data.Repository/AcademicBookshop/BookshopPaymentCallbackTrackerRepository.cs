using LI.Data.Entity;
using LI.Data.Framework;
using System;
using System.Linq;

namespace LI.Data.Repository.AcademicBookshop
{
    /// <summary>
    /// Bookshop order tracking repository
    /// </summary>
    /// <seealso cref="RepositoryBase" />
    /// <seealso cref="IBookshopPaymentCallbackTrackerRepository" />
    public class BookshopPaymentCallbackTrackerRepository : RepositoryBase, IBookshopPaymentCallbackTrackerRepository
    {
        #region Methods

        /// <summary>
        /// Gets the order tracking.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="trackId">The track identifier.</param>
        /// <returns>Bookshop payment callback tracking information</returns>
        public BookshopPaymentCallbackTracker GetOrderTracking(int userId, string trackId)
        {
            BookshopPaymentCallbackTracker bookshopOrderTracking = null;
            if (userId > 0 && !string.IsNullOrWhiteSpace(trackId))
            {
                using (var ctx = new LegalIntelligenceEntitiesExtended())
                {
                    bookshopOrderTracking = ctx.BookshopPaymentCallbackTrackers.FirstOrDefault(x => x.UserId == userId && x.TrackId == trackId);
                }
            }
            return bookshopOrderTracking;
        }

        /// <summary>
        /// Adds the specified bookshop payment callback tracker.
        /// </summary>
        /// <param name="bookshopPaymentCallbackTracker">The bookshop payment callback tracker.</param>
        public void Add(BookshopPaymentCallbackTracker bookshopPaymentCallbackTracker)
        {
            if (bookshopPaymentCallbackTracker != null)
            {
                using (var ctx = new LegalIntelligenceEntitiesExtended())
                {
                    bookshopPaymentCallbackTracker.CreatedOn = DateTime.Now;
                    ctx.BookshopPaymentCallbackTrackers.Add(bookshopPaymentCallbackTracker);
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Updates the order acknowledgment.
        /// </summary>
        /// <param name="bookshopOrderTrackingId">The bookshop order tracking identifier.</param>
        /// <param name="status">The status.</param>
        public void UpdateOrderAcknowledgment(long bookshopOrderTrackingId, string status)
        {
            if (bookshopOrderTrackingId > 0 && !string.IsNullOrWhiteSpace(status))
            {
                using (var ctx = new LegalIntelligenceEntitiesExtended())
                {
                    var bookshopOrderTracking = ctx.BookshopPaymentCallbackTrackers.FirstOrDefault(x => x.Id == bookshopOrderTrackingId);
                    if (bookshopOrderTracking != null)
                    {
                        bookshopOrderTracking.AcknowledgedOn = DateTime.Now;
                        bookshopOrderTracking.AcknowledgeStatus = status;
                        ctx.SaveChanges();
                    }
                }
            }
        }

        #endregion
    }
}
