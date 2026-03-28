using RollOutRevisedAlertMechanism.Data;
using System.Collections.Generic;

namespace RollOutRevisedAlertMechanism.Support
{
    /// <summary>
    /// Interface for the awareness box data provider.
    /// </summary>
    public interface IAwarenessBoxDataProvider
    {
        #region Methods

        /// <summary>
        /// Gets the user identifiers.
        /// </summary>
        /// <returns>
        /// Returns user identifiers
        /// </returns>
        ICollection<int> GetUserIds();

        /// <summary>
        /// Gets the unsent awareness box documents.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns unsent awareness box documents
        /// </returns>
        ICollection<AwarenessBoxDocument> GetUnsentAwarenessBoxDocuments(int userId);

        #endregion
    }
}