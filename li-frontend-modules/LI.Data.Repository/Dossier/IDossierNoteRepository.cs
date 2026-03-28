using LI.Data.Entity;
using LI.Data.Entity.DTO;
using System.Collections.Generic;
using System.Data;

namespace LI.Data.Repository.Dossier
{
    /// <summary>
    /// Interface for the dossier note repository.
    /// </summary>
    public interface IDossierNoteRepository
    {
        #region Properties

        /// <summary>
        /// Gets or sets the connection string.
        /// </summary>
        /// <value>
        /// The connection string.
        /// </value>
        string ConnectionString { get; set; }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the dossier note detail.
        /// </summary>
        /// <param name="dossierNoteDocumentIds">The dossier note document ids.</param>
        /// <returns>
        /// Returns note detail
        /// </returns>
        DataSet GetDossierNoteDetail(ICollection<string> dossierNoteDocumentIds);

        /// <summary>
        /// Gets the dossier note detail.
        /// </summary>
        /// <param name="dossierNoteIds">The dossier note ids.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>Returns dossier note detail.</returns>
        DataSet GetDossierNoteDetail(ICollection<long> dossierNoteIds, int userId);

        /// <summary>
        /// Gets the pending document count.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="minimumSortingPriority">The minimum sorting priority.</param>
        /// <param name="maximumSortingPriority">The maximum sorting priority.</param>
        /// <returns>
        /// Returns pending documents count
        /// </returns>
        int GetPendingDocumentCount(long dossierId, int userId, int? minimumSortingPriority, int? maximumSortingPriority);

        /// <summary>
        /// Gets the dossier note data for indexing.
        /// </summary>
        /// <param name="noteIds">The note ids.</param>
        /// <returns>
        /// Returns dossiernote data
        /// </returns>
        List<DossierNoteDTO> GetDossierNoteDataForIndexing(List<long> noteIds);

        /// <summary>
        /// Gets the UUID for pending note.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>
        /// Uuid of pending dossier note
        /// </returns>
        string GetUuidForPendingNote(long id);

        /// <summary>
        /// Gets the UUIDs.
        /// </summary>
        /// <param name="noteIds">The note ids.</param>
        /// <returns>
        /// Uuid of dossier note
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Uuids")]
        Dictionary<long, string> GetUuids(List<long> noteIds);

        /// <summary>
        /// Gets the Uuid.
        /// </summary>
        /// <param name="noteId">The note identifier.</param>
        /// <returns>
        /// Uuid of note
        /// </returns>
        string GetUuid(long noteId);

        /// <summary>
        /// Changes the owner dossier notes for attach notes.
        /// </summary>
        /// <param name="newOwnerId">The new owner identifier.</param>
        /// <param name="dossierIds">The dossier ids.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="changeById">The change by identifier.</param>
        void ChangeOwnerDossierNotesForAttachNotes(int newOwnerId, IList<long> dossierIds, int userId, int changeById);

        /// <summary>
        /// Changes the owner dossier notes for detached notes.
        /// </summary>
        /// <param name="newOwnerId">The new owner identifier.</param>
        /// <param name="dossierIds">The dossier ids.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="changeById">The change by identifier.</param>
        void ChangeOwnerDossierNotesForDetachedNotes(int newOwnerId, IList<long> dossierIds, int userId, int changeById);

        /// <summary>
        /// Gets the document sorting priority by identifier.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>Returns document sorting priority by id</returns>
        int GetDocumentSortingPriorityById(long id);

        /// <summary>
        /// Determines whether the specified attached note identifier is exist.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <returns>
        ///   <c>true</c> if the specified attached note identifier is exist; otherwise, <c>false</c>.
        /// </returns>
        bool IsAttachedNoteExist(long id, long dossierId);

        /// <summary>
        /// Gets the dossier pending notes.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <returns>Returns pending notes of dossier.</returns>
        DataSet GetDossierPendingNotes(long dossierId);

        /// <summary>
        /// Updates the document identifier.
        /// </summary>
        /// <param name="dossierNotes">The dossier notes.</param>
        void UpdateDocumentId(ICollection<DossierNote> dossierNotes);

        /// <summary>
        /// Updates the document id.
        /// </summary>
        /// <param name="oldDocumentId">The old document identifier.</param>
        /// <param name="newDocumentId">The new document identifier.</param>
        void UpdateDocumentId(string oldDocumentId, string newDocumentId);

        /// <summary>
        /// Gets the attached notes.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="documents">The documents.</param>
        /// <param name="isSendNewsletterCall">if set to true, if call from send newsletter.</param>
        /// <returns>
        /// Returns all the attached notes with respect to dossier identifier, user identifier and documents
        /// </returns>
        DataSet GetAttachedNotes(long dossierId, int userId, ICollection<string> documents, bool isSendNewsletterCall);

        /// <summary>
        /// Gets the attached notes.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns all the attached notes.
        /// </returns>
        DataSet GetAttachedNotes(long dossierId, int userId);

        /// <summary>
        /// Deleteds the by company identifier.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        void DeleteByCompanyId(ICollection<int> companyIds);

        /// <summary>
        /// Deletes the by user identifier.
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        void DeleteByUserId(ICollection<int> userIds);

        /// <summary>
        /// Gets the detached notes.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="status">The status.</param>
        /// <param name="documentIds">The document ids.</param>
        /// <returns>
        /// Returns the detached notes.
        /// </returns>
        DataSet GetDetachedNotes(long dossierId, string status, ICollection<string> documentIds);

        /// <summary>
        /// Updates the dossier document identifier by note identifier.
        /// </summary>
        /// <param name="noteId">The note identifier.</param>
        void UpdateDossierDocIdByNoteId(long noteId);

        /// <summary>
        /// Gets the dossier note data.
        /// </summary>
        /// <param name="noteId">The note identifier.</param>
        /// <returns>
        /// Returns dossier note data
        /// </returns>
        DataSet GetDossierNoteData(long noteId);

        /// <summary>
        /// Gets the dossier note data.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="noteIds">The note ids.</param>
        /// <returns>
        /// Returns the dossier note data.
        /// </returns>
        DataSet GetDossierNoteData(long dossierId, ICollection<long> noteIds);

        /// <summary>
        /// Updates the dossier note.
        /// </summary>
        /// <param name="dossierDocId">The dossier document identifier.</param>
        /// <param name="noteId">The note identifier.</param>
        /// <param name="sortingPriority">The sort priority.</param>
        void UpdateDossierNote(long? dossierDocId, long noteId, int sortingPriority);

        /// <summary>
        /// Updates the dossier note.
        /// </summary>
        /// <param name="dossierDocId">The document identifier.</param>
        /// <param name="noteIdInserted">The note identifier inserted.</param>
        void UpdateDossierNote(long dossierDocId, ICollection<long> noteIdInserted);

        /// <summary>
        /// Gets the minimum sorting priority for note.
        /// </summary>
        /// <param name="dossierDocId">The dossier identifier.</param>
        /// <returns>
        /// Returns minimum sorting priority for note
        /// </returns>
        int GetMinimumSortingPriorityForNote(long? dossierDocId);

        /// <summary>
        /// Changes the owner dossier notes for attach notes.
        /// </summary>
        /// <param name="newOwnerId">The new owner identifier.</param>
        /// <param name="dossierId">The dossier ids.</param>
        /// <param name="userId">The user identifier.</param>
        void ChangeOwnerDossierNotes(int newOwnerId, long dossierId, int userId);

        /// <summary>    
        /// Gets the owner information by user identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns User data
        /// </returns>
        DataSet GetUserDataByUserId(int userId);

        /// <summary>
        /// Gets the name of the dossier note.
        /// </summary>
        /// <param name="noteId">The note identifier.</param>
        /// <returns>
        /// Return dossier note name
        /// </returns>
        string GetDossierNoteName(long noteId);

        /// <summary>
        /// Deletes the dossier note by user identifier.
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        void DeleteDossierNoteByUserId(ICollection<int> userIds);

        /// <summary>
        /// Gets the detached note data.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="deleteDossierItemIds">The delete dossier item ids.</param>
        /// <returns>
        /// Returns the detached note data.
        /// </returns>
        DataSet GetDetachedNoteData(long dossierId, ICollection<long> deleteDossierItemIds);

        /// <summary>
        /// Gets the detached note data.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="documentIds">The document ids.</param>
        /// <returns>
        /// Returns collection of detached notes details
        /// </returns>
        ICollection<DossierNoteDTO> GetDetachedNoteData(int userId, long dossierId, ICollection<string> documentIds);

        /// <summary>
        /// Gets the document ids by dossier document identifier.
        /// </summary>
        /// <param name="dossierDocId">The dossier document identifier.</param>
        /// <returns>
        /// Returns the document ids by dossier document identifier.
        /// </returns>
        ICollection<string> GetDocumentIdsByDossierDocId(long dossierDocId);

        /// <summary>
        /// Delete by dossier note ids.
        /// </summary>
        /// <param name="noteIds">The note ids.</param>
        void DeleteByIds(ICollection<long> noteIds);

        /// <summary>
        /// Deletes the dossier attached note reference by user identifier.
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        void DeleteDossierAttachedNoteReferenceByUserId(ICollection<int> userIds);

        /// <summary>
        /// Gets the existing dossier notes.
        /// </summary>
        /// <param name="noteIds">The note ids.</param>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <returns>Return existing dossier note data</returns>
        ICollection<DossierDocDTO> GetExistingDossierNotes(ICollection<long> noteIds, long? dossierId);

        /// <summary>
        /// Gets the attached note data.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="documentIds">The document ids.</param>
        /// <returns>Return attached note data</returns>
        DataSet GetAttachedNoteData(long dossierId, ICollection<string> documentIds);

        /// <summary>
        /// Gets the dossier note owner identifier.
        /// </summary>
        /// <param name="noteId">The note identifier.</param>
        /// <returns>Return dossier note owner id</returns>
        int GetDossierNoteOwnerId(long noteId);

        /// <summary>
        /// Updates the dossier note details.
        /// </summary>
        /// <param name="dossierNoteData">The dossier note data.</param>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <returns>Return the updated note id</returns>
        void UpdateDossierNoteDetails(DossierNote dossierNoteData, long dossierId);

        /// <summary>
        /// Gets the dossier note UUID.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>Return the  uuid</returns>
        string GetDossierNoteUuid(long id);

        /// <summary>
        /// Gets the dossier note document identifier.
        /// </summary>
        /// <param name="noteId">The note identifier.</param>
        /// <returns>Return document id</returns>
        string GetDossierNoteDocumentId(long noteId);

        /// <summary>
        /// Gets the dossier note details.
        /// </summary>
        /// <param name="noteId">The note identifier.</param>
        /// <returns>Return dossier note details</returns>
        DataSet GetDossierNoteDetails(ICollection<long> noteId);

        /// <summary>
        /// Gets the dossier note details.
        /// </summary>
        /// <param name="noteId">The note identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>Returns Data set</returns>
        DataSet GetDossierNoteDetails(long noteId, int userId);

        /// <summary>
        /// Gets the dossier note details.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <returns>
        /// returns the collection of dossier note details.
        /// </returns>
        ICollection<DossierNoteDTO> GetDossierNoteDetails(long dossierId);

        /// <summary>
        /// Saves the dossier note.
        /// </summary>
        /// <param name="dossierNote">The dossier note.</param>
        /// <returns>Return save dossier note Id</returns>
        long SaveDossierNote(DossierNote dossierNote);

        /// <summary>
        /// Gets the separate dossier note for permalink.
        /// </summary>
        /// <param name="uuid">The dossier note UUID</param>
        /// <returns>Return separate dossier note details for permalink.</returns>
        DossierDocDTO GetDossierSeparateNoteDetailsForPermalink(string uuid);

        /// <summary>
        /// Gets the attached dossier note for permalink.
        /// </summary>
        /// <param name="uuid">The dossier note UUID</param>
        /// <returns>Return attached dossier note details for permalink.</returns>
        DossierDocDTO GetDossierAttachedNoteDetailsForPermalink(string uuid);

        /// <summary>
        /// Gets the tags for dossier note preview.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="noteId">The note identifier.</param>
        /// <returns>Returns Tag details</returns>
        ICollection<DossierTagMappingDTO> GetTagsForDossierNotePreview(long dossierId, long noteId);

        /// <summary>
        /// Gets the document identifier by dossier document identifier.
        /// </summary>
        /// <param name="dossierDocId">The dossier document identifier.</param>
        /// <returns>
        /// Returns collection of document ids
        /// </returns>
        ICollection<string> GetDocumentIdByDossierDocId(long dossierDocId);

        /// <summary>
        /// Gets the attached note details.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="documentId">The document identifier.</param>
        /// <returns>
        /// Returns the details of attached note.
        /// </returns>
        ICollection<DossierNoteDTO> GetAttachedNoteDetails(long dossierId, string documentId);

        /// <summary>
        /// Updates the sorting priority.
        /// </summary>
        /// <param name="noteId">The note identifier.</param>
        /// <param name="sortingPriority">The sorting priority.</param>
        void UpdateSortingPriority(long noteId, int sortingPriority);

        /// <summary>
        /// Gets the dossier note details by identifier.
        /// </summary>
        /// <param name="noteId">The note identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="isEnableSharingWithExternalCompany">if set to true,is enable sharing with external company. Otherwise false</param>
        /// <returns>Return the dossier note detail</returns>
        DataSet GetDossierNoteDetailsById(long noteId, int userId, int companyId, long dossierId, bool isEnableSharingWithExternalCompany);

        /// <summary>
        /// Gets the dossier note details for processing.
        /// </summary>
        /// <returns>
        /// Returns dossier details
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        DataSet GetDossierNoteDetailsForProcessing();

        #endregion
    }
}