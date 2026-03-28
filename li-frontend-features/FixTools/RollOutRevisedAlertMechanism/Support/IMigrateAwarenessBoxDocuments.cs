using RollOutRevisedAlertMechanism.Data;
using System.Collections.Generic;

namespace RollOutRevisedAlertMechanism.Support
{
    /// <summary>
    /// Interface for the migrate awareness box documents.
    /// </summary>
    public interface IMigrateAwarenessBoxDocuments
    {
        #region Methods

        /// <summary>
        /// Migrates the specified unsent documents.
        /// </summary>
        /// <param name="unsentDocuments">The unsent documents.</param>
        /// <param name="userId">The user identifier.</param>
        void Migrate(ICollection<AwarenessBoxDocument> unsentDocuments, int userId);

        /// <summary>
        /// Perform commit for the Solr instance.
        /// </summary>
        void PerformSolrCommit();

        #endregion
    }
}