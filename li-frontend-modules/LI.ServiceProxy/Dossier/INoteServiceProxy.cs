using LI.Model.BusinessModel.Dossier;
using System.Collections.Generic;

namespace LI.ServiceProxy.Dossier
{
    /// <summary>
    /// Interface for the i note service proxy.
    /// </summary>
    public interface INoteServiceProxy : IServiceProxyBase
    {
        /// <summary>
        /// Detaches the dossier note.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns Document
        /// </returns>
        Model.BusinessModel.SearchV2.Document DetachDossierNote(DossierNoteRequest requestData);

        /// <summary>
        /// Attaches the dossier note.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns List of attached note 
        /// </returns>
        ICollection<Model.BusinessModel.Search.DossierNote> AttachDossierNote(DossierNoteRequest requestData);

        /// <summary>
        /// Gets the dossier note details.
        /// </summary>
        /// <param name="request">The company request data.</param>
        /// <returns>
        /// Returns Dossier note response
        /// </returns>
        DossierNoteResponse GetDossierNoteDetails(DossierNoteDetailRequest request);

        /// <summary>
        /// Saves the dossier note.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns Save dossier note response
        /// </returns>
        SaveDossierNoteResponse SaveDossierNote(DossierNoteRequest requestData);

        /// <summary>
        /// Gets the dossier note preview.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Return dossier not preview response model
        /// </returns>
        DossierNotePreviewResponse GetDossierNotePreview(DossierNotePreviewRequest requestData);

        /// <summary>
        /// Moves attached dossier note.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        ///  Returns true if attached note is moved otherwise false.
        /// </returns>
        bool MoveAttachedDossierNote(MoveDossierNoteRequest requestData);

        /// <summary>
        /// Gets the dossier note details for permalink.
        /// </summary>
        /// <param name="uuid">The UUID.</param>
        /// <returns>
        /// Return dossier note details for permalink response class
        /// </returns>
        DossierNoteDetailsForPermalinkResponse GetDossierNoteDetailsForPermalink(string uuid);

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
        /// <returns>
        /// Returns dossier note permalink by note identifier
        /// </returns>
        string GetDossierNotePermalinkByNoteId(long dossierNoteId);

    }
}