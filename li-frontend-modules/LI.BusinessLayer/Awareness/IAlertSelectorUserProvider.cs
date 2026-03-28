using System.Collections.Generic;

namespace LI.BusinessLayer.Awareness
{
    /// <summary>
    /// Interface for the alert selector user provider.
    /// </summary>
    /// <seealso cref="IBusinessBase" />
    public interface IAlertSelectorUserProvider : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Gets the subscribed shared users.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        /// <returns>
        /// Returns the subscribed shared users.
        /// </returns>
        ICollection<int> GetSubscribedSharedUsers(int alertId);

        #endregion
    }
}
