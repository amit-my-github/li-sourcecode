using RollbackRevisedAlertMechanism.Data;
using System.Collections.Generic;

namespace RollbackRevisedAlertMechanism.Support
{
    /// <summary>
    /// Interface for the i migrate awareness box documents.
    /// </summary>
    public interface IMigrateAwarenessBoxDocuments
    {
        #region Methods

        /// <summary>
        /// Migrates the revised mechanism processed alerts.
        /// </summary>
        /// <param name="awarenessSentItems">The awareness sent items.</param>
        void Migrate(ICollection<AwarenessSent> awarenessSentItems);

        #endregion
    }
}