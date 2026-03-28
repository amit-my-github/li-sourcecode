using LI.Data.Entity;
using LI.Model.BusinessModel.Dossier;
using System;
using System.Collections.Generic;

namespace LI.BusinessLayer.Dossier
{

    /// <summary>
    /// Dossier document provider interface class
    /// </summary>
    public interface IDossierDocumentProvider : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Gets the new document count.
        /// </summary>
        /// <param name="documents">The documents.</param>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <returns>Return the new document count </returns>
        int GetNewDocumentCount(ICollection<DossierDocument> documents, long dossierId);

        /// <summary>
        /// Gets the minimum sorting priority.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <returns></returns>
        int GetMinSortingPriority(long dossierId);

        /// <summary>
        /// Save note while saving document in dossier
        /// </summary>
        /// <param name="insertedDossierDocumentId"></param>
        /// <param name="requestData"></param>
        /// <returns>Return status</returns>
        string SaveNoteWhileSavingDocumentInDossier(long insertedDossierDocumentId, SaveDocumentInDossierRequest requestData);

        /// <summary>
        /// Saves the dossier document.
        /// </summary>
        /// <param name="dossierData">The dossier data.</param>
        /// <param name="isEdit">if set to <c>true</c> [is edit].</param>
        /// <param name="dossierNotes">The LST doss note data.</param>
        /// <param name="subDossierDocumentId">The sub dossier document identifier.</param>
        /// <param name="documents">The documents.</param>
        /// <returns>Return dossier document id</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures")]
        Tuple<ICollection<DossierNote>, long> SaveDossierDocument(DossierDocumentSaveRequest dossierData, bool isEdit, ICollection<DossierNote> dossierNotes, long? subDossierDocumentId, Stack<string> documents);

        /// <summary>
        /// Crabs the dossier note.
        /// </summary>
        /// <param name="dossierNoteBatchData">The dossier note batch data.</param>
        void CrabDossierNote(ICollection<DossierNoteBatch> dossierNoteBatchData);

        /// <summary>
        /// Save dossier note
        /// </summary>
        /// <param name="request"></param>
        /// <returns>Return save dossier note data</returns>
         SaveDossierNoteResponse SaveDossierNote(DossierNoteRequest request);

        /// <summary>
        /// Moves to sub dossier.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>Return true if move to sub dossier</returns>
        bool MoveToSubDossier(MoveDossierDocumentRequest requestData);
        
        #endregion
    }
}   