using LI.Data.Entity;
using System.Collections.Generic;

namespace LI.BusinessLayer.Dossier
{
    /// <summary>
    /// Interface for dossier note status updater.
    /// </summary>
    public interface IDossierNoteStatusUpdater : IBusinessBase
    {
        #region Method

        /// <summary>
        /// Updates status of pending notes of the given specified user identifier.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        void Update(long dossierId);

        /// <summary>
        /// Updates the note status.
        /// </summary>
        /// <param name="noteIds">The note ids.</param>
        /// Returns dossier note data
        ICollection<DossierNote> UpdateNoteStatus(ICollection<string> noteIds);

        #endregion
    }
}