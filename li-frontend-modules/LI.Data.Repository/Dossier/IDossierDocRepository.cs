using LI.Data.Entity;
using LI.Data.Entity.DTO;
using System.Collections.Generic;
using System.Data;

namespace LI.Data.Repository.Dossier
{
    /// <summary>
    /// Interface for the dossier document repository.
    /// </summary>
    public interface IDossierDocRepository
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
        /// Gets the dossier document count.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <returns>
        /// Returns document count
        /// </returns>
        int GetDossierDocumentCount(long dossierId);

        /// <summary>
        /// Gets the total sub dossier count.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns total sub dossier count.
        /// </returns>
        int GetTotalSubDossierCount(int userId);

        /// <summary>
        /// Gets the minimum sorting priority.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <returns>
        /// Returns minimum sorting priority
        /// </returns>
        int? GetMinimumSortingPriorityForDossier(long dossierId);

        /// <summary>
        /// Shifts the dossier document sorting priority.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="sortingPriority">The sorting prio.</param>
        void ShiftDossierDocumentSortingPriority(long dossierId, int sortingPriority);

        /// <summary>
        /// Adds the dossier document.
        /// </summary>
        /// <param name="dossierDocument">The dossier document.</param>
        void AddDossierDocument(DossierDoc dossierDocument);

        /// <summary>
        /// Adds the dossier document.
        /// </summary>
        /// <param name="dossierDocuments">The dossier documents.</param>
        void AddDossierDocument(ICollection<DossierDoc> dossierDocuments);

        /// <summary>
        /// Gets the documents by dossier.
        /// </summary>
        /// <param name="dossierDocumentCriteria">The dossier document criteria.</param>
        /// <param name="excludedTagIds">The excluded tag ids.</param>
        /// <param name="includedTagIds">The included tag ids.</param>
        /// <returns>
        /// Returns all documents of given dossier after applying filters.
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures")]
        DataSet GetDocumentsByDossier(DossierDocumentCriteria dossierDocumentCriteria, ICollection<long> excludedTagIds, ICollection<ICollection<long>> includedTagIds);

        /// <summary>
        /// Gets the documents having attached notes.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns dossier document
        /// </returns>
        DataSet GetDocumentsHavingAttachedNotes(long dossierId, int userId);

        /// <summary>
        /// Gets the dossier document detail.
        /// </summary>
        /// <param name="documentIds">The document ids.</param>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <returns>
        /// Returns dossier document details
        /// </returns>
        ICollection<DossierDocDTO> GetDossierDocDetail(ICollection<string> documentIds, long dossierId);

        /// <summary>
        /// Gets the unassigned documents maximum sorting priority.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <returns>
        /// Returns sorting priority
        /// </returns>
        int? GetUnassignedDocumentsMaximumSortingPriority(long dossierId);

        /// <summary>
        /// Gets the next sub dossiers sorting priority.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="subDossierId">The sub dossier identifier.</param>
        /// <returns>
        /// Returns sorting priority
        /// </returns>
        DataSet GetNextSubDossiersSortingPriority(long dossierId, long subDossierId);

        /// <summary>
        /// Moves to archive dossier.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="archiveDossierId">The archive dossier identifier.</param>
        void MoveToArchiveDossier(long dossierId, long archiveDossierId);

        /// <summary>
        /// Gets the document identifier.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="documentType">Type of the document.</param>
        /// <returns>
        /// Returns list of documents Ids based on doc type value
        /// </returns>
        ICollection<string> GetDocumentIds(long dossierId, string documentType);

        /// <summary>
        /// Gets the document ids.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <returns>
        /// Returns the document ids.
        /// </returns>
        ICollection<string> GetDocumentIds(long dossierId);

        /// <summary>
        /// Gets the document ids.
        /// </summary>
        /// <param name="dossierIds">The dossier ids.</param>
        /// <returns>
        /// Returns document ids.
        /// </returns>
        ICollection<string> GetDocumentIds(ICollection<long> dossierIds);

        /// <summary>
        /// Gets the sub dossier identifier.
        /// </summary>
        /// <param name="documentId">The document identifier.</param>
        /// <returns>
        /// Returns subdossier id
        /// </returns>
        long GetSubDossierId(long documentId);

        /// <summary>
        /// Gets the identifier by document identifier.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="documentId">The document identifier.</param>
        /// <returns>
        /// Returns identifier
        /// </returns>
        long? GetIdByDocumentId(long dossierId, string documentId);

        /// <summary>
        /// Determines whether the specified dossier note identifier is exist in dossier.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="noteId">The note identifier.</param>
        /// <returns>
        ///   <c>true</c> if the specified dossier note identifier is exist in dossier; otherwise, <c>false</c>.
        /// </returns>
        bool IsNoteExist(long dossierId, long noteId);

        /// <summary>
        /// Determines whether the specified identifier is exist as sub dossier.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <returns>
        ///   <c>true</c> if the specified identifier is exist as sub dossier; otherwise, <c>false</c>.
        /// </returns>
        bool IsSubDossierExist(long id, long dossierId);

        /// <summary>
        /// Gets the sub dossiers.
        /// </summary>
        /// <param name="dossierDocId">The dossier document identifier.</param>
        /// <returns>
        /// Returns sub dossiers.
        /// </returns>
        DataSet GetSubDossiers(long dossierDocId);

        /// <summary>
        /// Determines whether private note exist to the specified dossier identifier.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <returns>
        /// True, if private note exist to the specified dossier identifier; otherwise, false.
        /// </returns>
        bool IsPrivateNoteExist(long dossierId);

        /// <summary>
        /// Gets the documents by dossier identifier.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <returns>
        /// Returns the documents by dossier identifier.
        /// </returns>
        DataSet GetDocumentsByDossierId(long dossierId);

        /// <summary>
        /// Updates the dossier sorting priority.
        /// </summary>
        /// <param name="dossierDocuments">The dossier documents.</param>
        void UpdateDossierSortingPriority(ICollection<DossierDoc> dossierDocuments);

        /// <summary>
        /// Deleteds the by company identifier.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        void DeleteByCompanyId(ICollection<int> companyIds);

        /// <summary>
        /// Deletes the archive by company identifier.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        void DeleteArchiveByCompanyId(ICollection<int> companyIds);

        /// <summary>
        /// Deletes the by user identifier.
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        void DeleteByUserId(ICollection<int> userIds);

        /// <summary>
        /// Deletes the archive by user identifier.
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        void DeleteArchiveByUserId(ICollection<int> userIds);

        /// <summary>
        /// Gets the dossier document detail.
        /// </summary>
        /// <param name="documentIds">The document ids.</param>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <returns>
        /// Returns the dossier document detail.
        /// </returns>
        ICollection<DossierDocDTO> GetDossierDocumentDetail(ICollection<string> documentIds, long dossierId);

        /// <summary>
        /// Gets the dossier document detail.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <returns>Return dossier document detail</returns>
        DataSet GetDossierDocumentDetail(long dossierId);

        /// <summary>
        /// Gets the public pending notes title.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <returns>
        /// Returns i collection
        /// </returns>
        ICollection<string> GetPublicPendingNotesTitle(long dossierId);

        /// <summary>
        /// Deletes the by archive created by.
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        void DeleteByArchiveCreatedBy(ICollection<int> userIds);

        /// <summary>
        /// Updates the dossier sorting priority by document identifier.
        /// </summary>
        /// <param name="dossierDocuments">The dossier documents.</param>
        void UpdateDossierSortingPriorityByDocumentId(ICollection<DossierDoc> dossierDocuments);

        /// <summary>
        /// Updates the dossier sorting priority by dossier note identifier.
        /// </summary>
        /// <param name="dossierDocuments">The dossier documents.</param>
        void UpdateDossierSortingPriorityByDossierNoteId(ICollection<DossierDoc> dossierDocuments);

        /// <summary>
        /// Gets the dossier header identifier.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>
        /// Returns the dossier header identifier.
        /// </returns>
        long? GetDossierHeaderId(long id);

        /// <summary>
        /// Update by identifier.
        /// </summary>
        /// <param name="dossierDocument">The dossier document.</param>
        void UpdateById(DossierDoc dossierDocument);

        /// <summary>
        /// Adds the specified dossier document.
        /// </summary>
        /// <param name="dossierDocument">The dossier document.</param>
        /// <returns>
        /// Returns the identifier of the inserted record. 
        /// </returns>
        long? Add(DossierDoc dossierDocument);

        /// <summary>
        /// Deletes the detached note record.
        /// </summary>
        /// <param name="dossierNoteId">The dossier note identifier.</param>
        /// <param name="dossierId">The dossier identifier.</param>
        void DeleteByNoteId(long dossierNoteId, long dossierId);

        /// <summary>
        /// Deletes the dossier document by identifier.
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        void DeleteDossierDocByUserId(ICollection<int> userIds);

        /// <summary>
        /// Deletes the dossier header by identifier.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="dossierDocumentId">The dossier document identifier.</param>
        void DeleteDossierHeaderById(long dossierId, long dossierDocumentId);

        /// <summary>
        /// Gets the attached note data.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="deleteDossierItemIds">The delete dossier item ids.</param>
        /// <returns>
        /// Returns the attached note data.
        /// </returns>
        ICollection<DossierDocDTO> GetAttachedNoteData(long dossierId, ICollection<string> deleteDossierItemIds);

        /// <summary>
        /// Delete by dossier note ids.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="noteIds">The note ids.</param>
        void DeleteByDossierNoteIds(long dossierId, ICollection<long> noteIds);

        /// <summary>
        /// Delete by document ids.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="documentIds">The document ids.</param>
        void DeleteByDocumentIds(long dossierId, ICollection<string> documentIds);

        /// <summary>
        /// Deletes the dossier document tag reference by user identifier.
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        void DeleteDossierDocTagReferenceByUserId(ICollection<int> userIds);

        /// <summary>
        /// Deletes the dossier standalone note reference by user identifier.
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        void DeleteDossierStandaloneNoteReferenceByUserId(ICollection<int> userIds);

        /// <summary>
        /// Gets the existing dossier documents.
        /// </summary>
        /// <param name="documentIds">The document ids.</param>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <returns>Return dossier doc collection.</returns>
        ICollection<DossierDocDTO> GetExistingDossierDocuments(ICollection<string> documentIds, long? dossierId);

        /// <summary>
        /// Gets the existing dossier notes.
        /// </summary>
        /// <param name="noteIds">The note ids.</param>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <returns>Return dossier doc collection.</returns>
        ICollection<DossierDocDTO> GetExistingDossierNotes(ICollection<long> noteIds, long dossierId);

        /// <summary>
        /// Gets the dossier document count by note identifier.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="noteId">The note identifier.</param>
        /// <returns>Dossier count</returns>
        int GetDossierDocumentCountByNoteId(long dossierId, ICollection<long> noteId);

        /// <summary>
        /// Gets the dossier document count by document identifier.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="documentId">The document identifier.</param>
        /// <returns>Return dossier count</returns>
        int GetDossierDocumentCountByDocumentId(long dossierId, ICollection<string> documentId);

        /// <summary>
        /// Gets the sorting Priority.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <returns></returns>
        DataSet GetSortingPriority(long dossierId);

        /// <summary>
        /// Gets the sorting priority of document section.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <returns>Return sorting priority</returns>
        int GetSortingPriorityOfDocumentSection(long dossierId);

        /// <summary>
        /// Changes the sorting priority.
        /// </summary>
        /// <param name="dossierId">The dossierId identifier.</param>
        /// <param name="selectedSectionPriority">The selected section priority.</param>
        void ChangeSortingPriority(long dossierId, int selectedSectionPriority);

        /// <summary>
        /// Saves the dossier document.
        /// </summary>
        /// <param name="dossierDoc">The dossierDoc request.</param>
        /// <returns>Return the save dossier doc id</returns>
        long? SaveDossierDocument(DossierDoc dossierDoc);

        /// <summary>
        /// Checks the null and get document identifier.
        /// </summary>
        /// <param name="dossierDocId">The dossierDocId identifier.</param>
        /// <returns>Return document Id</returns>
        string CheckNullAndGetDocumentId(long dossierDocId);

        /// <summary>
        /// Gets the document identifier for move header.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <returns>Return the dossier header details</returns>
        DataSet GetDocumentIdForMoveHeader(long dossierId);

        /// <summary>
        /// Updates the sorting priority.
        /// </summary>
        /// <param name="dataTable">The data table.</param>
        void UpdateSortingPriority(DataTable dataTable);

        /// <summary>
        /// Updates the sorting priority.
        /// </summary>
        /// <param name="sortingPriority">The sorting priority.</param>
        /// <param name="dossierDocId">The dossier document identifier.</param>
        void UpdateSortingPriority(int sortingPriority, long dossierDocId);

        /// <summary>
        /// Copies to archive dossier.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="archiveDossierId">The archive dossier identifier.</param>
        void CopyToArchiveDossier(long dossierId, long archiveDossierId);

        /// <summary>
        /// Changes the public dossier note.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        void ChangePublicDossierNote(long dossierId);

        /// <summary>
        /// Updates the document id.
        /// </summary>
        /// <param name="oldDocumentId">The old document identifier.</param>
        /// <param name="newDocumentId">The new document identifier.</param>
        void UpdateDocumentId(string oldDocumentId, string newDocumentId);

        /// <summary>
        /// Gets the attached note detail.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="deleteDossierItemIds">The delete dossier item ids.</param>
        /// <returns>
        /// Returns collection of attached note detail
        /// </returns>
        ICollection<DossierDocDTO> GetAttachedNoteDetail(long dossierId, ICollection<string> deleteDossierItemIds);

        /// <summary>
        /// Gets the sorting priority of child sub dossier.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="level">The level.</param>
        /// <param name="sortingPriority">The sorting priority.</param>
        /// <returns>
        /// Return child Sub-dossier priority
        /// </returns>
        int? GetSortingPriorityOfChildSubDossier(long dossierId, int level, int sortingPriority);

        /// <summary>
        /// Determines whether has any catalog document.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <returns>
        ///   <c>true</c> if dossier has catalog document; otherwise, <c>false</c>.
        /// </returns>
        bool HasCatalogDocument(long dossierId);

        /// <summary>
        /// Gets the dossier ids with private note.
        /// </summary>
        /// <param name="dossierIds">The dossier ids.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns dossier ids
        /// </returns>
        DataSet GetDossierIdsWithPrivateNote(ICollection<long> dossierIds, int userId);

        /// <summary>
        /// Gets the dossier documents.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <returns>
        /// Returns collection of dossier documents.
        /// </returns>
        ICollection<DossierDocDTO> GetDossierDocuments(long dossierId);

        #endregion
    }
}