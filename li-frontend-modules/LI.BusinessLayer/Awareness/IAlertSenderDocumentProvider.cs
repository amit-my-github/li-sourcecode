using LI.Model.BusinessModel.Awareness;
using System;
using System.Collections.Generic;

namespace LI.BusinessLayer.Awareness
{
    /// <summary>
    /// Interface for the alert sender document provider.
    /// </summary>
    /// <seealso cref="IBusinessBase" />
    public interface IAlertSenderDocumentProvider : IBusinessBase
    {

        #region Method

        /// <summary>
        /// Gets the unsent document count.
        /// </summary>
        /// <param name="awarenessId">The awareness identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="finalCutoffTime">The final cut off time.</param>
        /// <returns>
        /// Returns unsent document count
        /// </returns>
        int GetUnsentDocumentCount(int awarenessId, int userId, DateTime? finalCutoffTime);

        /// <summary>
        /// Gets the documents count for combined.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns document count.
        /// </returns>
        int GetDocumentsCountForCombined(AwarenessSentRequest request);

        /// <summary>
        /// Gets the documents for awareness item.
        /// </summary>
        /// <param name="awarenessBoxRequest">The awareness box request.</param>
        /// <returns>
        /// Returns Awareness box response
        /// </returns>
        AwarenessBoxResponse GetDocumentsForAwarenessItem(AwarenessBoxRequest awarenessBoxRequest);
        
        /// <summary>
        /// Gets the dossier note uuids.
        /// </summary>
        /// <param name="noteIds">The note ids.</param>
        /// <returns>
        /// Returns Uuid of dossier note
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Uuids")]
        Dictionary<long, string> GetDossierNoteUuids(ICollection<long> noteIds);

        /// <summary>
        /// Gets the name of the sub dossier.
        /// </summary>
        /// <param name="subDossierId">The sub dossier identifier.</param>
        /// <returns>
        /// Returns the name of the sub dossier.
        /// </returns>
        string GetSubDossierName(long subDossierId);

        #endregion
    }
}
