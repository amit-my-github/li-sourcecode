using System.Collections.Generic;

namespace LI.BusinessLayer.Awareness
{
    /// <summary>
    /// Interface for the alert sender alert provider.
    /// </summary>
    public interface IAlertSenderAlertProvider : IBusinessBase
    {
        #region Method

        /// <summary>
        /// Gets the awareness ids.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="alertIds">The alert ids.</param>
        /// <returns>
        /// Returns alert identifier for sender process.
        /// </returns>
        ICollection<int> GetAwarenessIds(int userId, ICollection<int> alertIds);

        #endregion

    }
}