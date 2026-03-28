using LI.Model.BusinessModel.Dossier;
using System.Collections.Generic;
using System.Data;

namespace LI.BusinessLayer.Dossier
{
    /// <summary>
    /// Interface for dossier note management.
    /// </summary>
    public interface IDossierNoteManagement : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Gets the UUID for pending note.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>Returns uuid of pending dossier note</returns>
        string GetUuidForPendingNote(long id);

        /// <summary>
        /// Gets the dossier note permalink by note identifier.
        /// </summary>
        /// <param name="dossierNoteId">The dossier note identifier.</param>
        /// <returns>Returns dossier note permalink by note identifier.</returns>
        string GetDossierNotePermalinkByNoteId(long dossierNoteId);

        /// <summary>
        /// Detaches the dossier note.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns Document
        /// </returns>
        Model.BusinessModel.SearchV2.Document DetachDossierNote(DossierNoteRequest requestData);

        /// <summary>
        /// Gets the Detached Dossier Note data
        /// </summary>
        /// <param name="noteId"></param>
        /// <returns></returns>
        Model.BusinessModel.SearchV2.Document GetDetachedDossierNoteData(long noteId);

        /// <summary>
        /// Attaches the dossier note.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns List of data of note attached
        /// </returns>
        IList<Model.BusinessModel.Search.DossierNote> AttachDossierNote(DossierNoteRequest requestData);

        /// <summary>
        /// Gets the attached dossier note data.
        /// </summary>
        /// <param name="noteData"></param>
        /// <returns></returns>
        Model.BusinessModel.Search.DossierNote GetAttachedDossierNoteData(DataSet noteData);

        /// <summary>
        /// Gets the minimum sorting priority for note.
        /// </summary>
        /// <param name="dossierDocId">The dossier document identifier.</param>
        /// <returns>
        /// Returns minimum sorting priority for note.
        /// </returns>
        int GetMinimumSortingPriorityForNote(long? dossierDocId);

        /// <summary>
        /// Gets the permalink for note.
        /// </summary>
        /// <param name="uuid">The dossier note UUID</param>
        /// <returns>
        /// Returns Dossier note details for permalink
        /// </returns>
        DossierNoteDetailsForPermalinkResponse GetDossierNoteDetailsForPermalink(string uuid);

        /// <summary>
        /// Gets the dossier note preview.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>Returns dossier note preview information</returns>
        DossierNotePreviewResponse GetDossierNotePreview(DossierNotePreviewRequest requestData);

        /// <summary>
        /// Moves the attached dossier note.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        ///  Returns true if attached note is moved otherwise false.
        /// </returns>
        bool MoveAttachedDossierNote(MoveDossierNoteRequest requestData);

        #endregion
    }
}
