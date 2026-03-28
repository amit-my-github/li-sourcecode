using LI.BusinessLayer.Publisher.Data;

namespace LI.BusinessLayer.Publisher
{
    /// <summary>
    /// Interface for the subscription reader class.
    /// </summary>
    public interface ISubscriptionReader : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Gets user subscription.
        /// </summary>
        /// <param name="customerId">The customer identifier.</param>
        /// <returns>
        /// Return user subscription
        /// </returns>
        Subscription GetSubscription(string customerId);

        #endregion
    }
}