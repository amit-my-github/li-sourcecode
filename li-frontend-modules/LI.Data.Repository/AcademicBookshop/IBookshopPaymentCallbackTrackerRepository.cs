using LI.Data.Entity;

namespace LI.Data.Repository.AcademicBookshop
{
    /// <summary>
    /// Interface of bookshop payment callback tracker repository 
    /// </summary>
    public interface IBookshopPaymentCallbackTrackerRepository
    {
        #region Methods
        
        /// <summary>
        /// Gets the order tracking.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="trackId">The track identifier.</param>
        /// <returns>Bookshop payment callback tracking information</returns>
        BookshopPaymentCallbackTracker GetOrderTracking(int userId, string trackId);

        /// <summary>
        /// Adds the specified bookshop payment callback tracker.
        /// </summary>
        /// <param name="bookshopPaymentCallbackTracker">The bookshop payment callback tracker.</param>
        void Add(BookshopPaymentCallbackTracker bookshopPaymentCallbackTracker);

        /// <summary>
        /// Updates the order acknowledgment.
        /// </summary>
        /// <param name="bookshopOrderTrackingId">The bookshop order tracking identifier.</param>
        /// <param name="status">The status.</param>
        void UpdateOrderAcknowledgment(long bookshopOrderTrackingId, string status);

        #endregion
    }
}