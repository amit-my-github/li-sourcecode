using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Data.Entity;
using LI.Data.Entity.DTO;
using LI.Data.Framework;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Text;

namespace LI.Data.Repository.Dossier
{
    /// <summary>
    /// Dossier note repository class
    /// </summary>
    public class DossierNoteRepository : RepositoryBase, IDossierNoteRepository
    {
        #region Methods

        /// <summary>
        /// Gets the dossier note detail.
        /// </summary>
        /// <param name="dossierNoteDocumentIds">The dossier note document ids.</param>
        /// <returns>
        /// Returns note detail
        /// </returns>
        public DataSet GetDossierNoteDetail(ICollection<string> dossierNoteDocumentIds)
        {
            DataSet dossierNoteDetails = null;
            if (dossierNoteDocumentIds.HasItem())
            {
                using (var objDb = new DatabaseHelper(ConnectionString))
                {
                    var sqlQuery = "SELECT ISNULL(DossierNote.PublicationDate,DossierNote.DateAdded) AS DateUpdated,DossierNote.ID,DossierNote.UUID,DossierDoc.SortingPrio,DossierNote.DocumentID,DossierNote.Text,DossierNote.URL,DossierDoc.ID AS DossierDocId,ISNULL(DossierNote.DateModified,DossierDoc.DocAddedDate) as DocAddedDate FROM DossierDoc INNER JOIN DossierNote ON DossierDoc.DossierNoteID=DossierNote.ID WHERE DossierNote.DocumentID IN ({0}) AND DossierNote.Status='" + DossierNoteStatus.Processed + "'";
                    var param = objDb.AddParameters("id", dossierNoteDocumentIds.ToList(), DbType.AnsiString);
                    dossierNoteDetails = objDb.ExecuteDataSet(string.Format(CultureInfo.InvariantCulture, sqlQuery, param));
                }
            }
            return dossierNoteDetails;
        }

        /// <summary>
        /// Gets the dossier note information.
        /// </summary>
        /// <param name="dossierNoteIds">The dossier note ids.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns dossier note detail.
        /// </returns>
        public DataSet GetDossierNoteDetail(ICollection<long> dossierNoteIds, int userId)
        {
            DataSet dossierNoteInformation;
            var sqlQuery = "SELECT DN.ID as DossierNoteId,DN.Status, DN.Url, DN.Uuid FROM DossierNote DN WHERE DN.ID IN ({0}) AND ((DN.IsPublic=0 AND DN.UserId=@UserId) OR DN.IsPublic=1)";
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@UserId", userId);
                var param = objDb.AddParameters("n", dossierNoteIds.ToList());
                dossierNoteInformation = objDb.ExecuteDataSet(string.Format(CultureInfo.InvariantCulture, sqlQuery, param));
            }
            return dossierNoteInformation;
        }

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
        public int GetPendingDocumentCount(long dossierId, int userId, int? minimumSortingPriority, int? maximumSortingPriority)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var dossierNoteStatus = DossierNoteStatus.Pending;
                var documents = ctx.DossierDocs.Join(ctx.DossierNotes, dd => dd.DossierNoteID, dn => dn.ID, (dd, dn) => new { DossierDocs = dd, DossierNotes = dn }).Where(item => item.DossierDocs.DossierID == dossierId && item.DossierNotes.Status == dossierNoteStatus && (item.DossierNotes.UserID == userId || item.DossierNotes.IsPublic));
                documents = minimumSortingPriority.HasValue ? documents.Where(item => item.DossierDocs.SortingPrio > minimumSortingPriority.Value) : documents;
                documents = maximumSortingPriority.HasValue ? documents.Where(item => item.DossierDocs.SortingPrio < maximumSortingPriority.Value) : documents;
                return documents.Count();
            }
        }

        /// <summary>
        /// Gets the dossier note data for indexing.
        /// </summary>
        /// <param name="noteIds">The note ids.</param>
        /// <returns>
        /// Returns dossier note data
        /// </returns>
        public List<DossierNoteDTO> GetDossierNoteDataForIndexing(List<long> noteIds)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.DossierNotes.Where(document => noteIds.Contains(document.ID)).Select(document => new DossierNoteDTO { ID = document.ID, Uuid = document.Uuid, DocumentID = document.DocumentID }).ToList();
            }
        }

        /// <summary>
        /// Gets the UUID for pending note.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>
        /// Uuid of pending dossier note
        /// </returns>
        public string GetUuidForPendingNote(long id)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.DossierNotes.Where(item => item.ID == id && item.Status.Equals(DossierNoteStatus.Pending)).Select(item => item.Uuid).FirstOrDefault();
            }
        }

        /// <summary>
        /// Gets the UUIDs.
        /// </summary>
        /// <param name="noteIds">The note ids.</param>
        /// <returns>
        /// Uuid of dossier note
        /// </returns>
        public Dictionary<long, string> GetUuids(List<long> noteIds)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.DossierNotes.Where(document => noteIds.Contains(document.ID)).ToDictionary(item => item.ID, note => note.Uuid);
            }
        }

        /// <summary>
        /// Gets the Uuid.
        /// </summary>
        /// <param name="noteId">The note identifier.</param>
        /// <returns>
        /// Uuid of note
        /// </returns>
        public string GetUuid(long noteId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.DossierNotes.Where(note => note.ID == noteId).Select(note => note.Uuid).FirstOrDefault();
            }
        }

        /// <summary>
        /// Changes the owner dossier notes for attach notes.
        /// </summary>
        /// <param name="newOwnerId">The new owner identifier.</param>
        /// <param name="dossierIds">The dossier ids.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="changeById">The change by identifier.</param>
        public void ChangeOwnerDossierNotesForAttachNotes(int newOwnerId, IList<long> dossierIds, int userId, int changeById)
        {
            var sqlQuery = new StringBuilder();
            sqlQuery.Append("UPDATE DossierNote SET UserID=@NewOwnerID, DateModified=@DateModified WHERE ");
            sqlQuery.Append("DossierDocID IN (SELECT ID FROM DossierDoc WHERE DossierID in ({0})) AND DossierNote.UserID=@OldOUserID and DossierNote.IsPublic=1");
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@NewOwnerID", newOwnerId);
                objDb.AddParameter("@ChangeByID", changeById);
                objDb.AddParameter("@OldOUserID", userId);
                objDb.AddParameter("@DateModified", DateTime.Now);
                var param = objDb.AddParameters("d", dossierIds);
                objDb.ExecuteNonQuery(string.Format(CultureInfo.InvariantCulture, sqlQuery.ToString(), param));
            }
        }

        /// <summary>
        /// Changes the owner dossier notes for detached notes.
        /// </summary>
        /// <param name="newOwnerId">The new owner identifier.</param>
        /// <param name="dossierIds">The dossier ids.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="changeById">The change by identifier.</param>
        public void ChangeOwnerDossierNotesForDetachedNotes(int newOwnerId, IList<long> dossierIds, int userId, int changeById)
        {
            var sqlQuery = new StringBuilder();
            sqlQuery.Append("UPDATE DossierNote SET UserID=@NewOwnerID, DateModified=@DateModified WHERE ");
            sqlQuery.Append("ID IN (SELECT DossierNOteId FROM DossierDoc WHERE DossierID in ({0})) AND DossierNote.UserID=@OldOUserID and DossierNote.IsPublic=1");
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@NewOwnerID", newOwnerId);
                objDb.AddParameter("@ChangeByID", changeById);
                objDb.AddParameter("@OldOUserID", userId);
                objDb.AddParameter("@DateModified", DateTime.Now);
                var param = objDb.AddParameters("d", dossierIds);
                objDb.ExecuteNonQuery(string.Format(CultureInfo.InvariantCulture, sqlQuery.ToString(), param));
            }
        }

        /// <summary>
        /// Gets the document sorting priority by identifier.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>Returns document sorting priority by id</returns>
        public int GetDocumentSortingPriorityById(long id)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.DossierNotes.Join(ctx.DossierDocs, note => note.DossierDocID, doc => doc.ID, (note, doc) => new { DossierNote = note, DossierDocument = doc }).Where(x => x.DossierNote.ID == id).Select(x => x.DossierDocument.SortingPrio ?? 0).FirstOrDefault();
            }
        }

        /// <summary>
        /// Determines whether the specified attached note identifier is exist.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <returns>
        ///   <c>true</c> if the specified attached note identifier is exist; otherwise, <c>false</c>.
        /// </returns>
        public bool IsAttachedNoteExist(long id, long dossierId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.DossierNotes.Join(ctx.DossierDocs, note => note.DossierDocID, doc => doc.ID, (note, doc) => new { DossierNote = note, DossierDocument = doc }).Count(x => x.DossierNote.ID == id && x.DossierDocument.DossierID == dossierId) > 0;
            }
        }

        /// <summary>
        /// Gets the dossier pending notes.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <returns>Returns pending notes of dossier.</returns>
        public DataSet GetDossierPendingNotes(long dossierId)
        {
            var sqlQuery = new StringBuilder();
            sqlQuery.Append(" SELECT DossierNote.UUID FROM Dossier INNER JOIN DossierDoc ON Dossier.ID=DossierDoc.DossierID INNER JOIN DossierNote ON ");
            sqlQuery.Append("DossierDoc.DossierNoteID=DossierNote.ID  WHERE Dossier.ID=@DossierID AND DossierNote.Status=@Status ");
            sqlQuery.Append(" UNION ");
            sqlQuery.Append(" SELECT DossierNote.UUID FROM Dossier INNER JOIN DossierDoc ON Dossier.ID=DossierDoc.DossierID INNER JOIN DossierNote ON ");
            sqlQuery.Append("DossierDoc.ID=DossierNote.DossierDocID  WHERE Dossier.ID=@DossierID AND DossierNote.Status=@Status");
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@DossierID", dossierId);
                objDb.AddParameter("@Status", DossierNoteStatus.Pending, DbType.AnsiString);
                return objDb.ExecuteDataSet(sqlQuery.ToString());
            }
        }

        /// <summary>
        /// Updates the document identifier.
        /// </summary>
        /// <param name="dossierNotes">The dossier notes.</param>
        public void UpdateDocumentId(ICollection<DossierNote> dossierNotes)
        {
            if (dossierNotes != null && dossierNotes.Count > 0)
            {
                var query = new StringBuilder();
                query.Append("UPDATE DossierNote SET DocumentID=@DocumentID,Status=@Status WHERE UUID=@UUID");
                using (var objDd = new DatabaseHelper(ConnectionString))
                {
                    foreach (var dossierNote in dossierNotes)
                    {
                        objDd.AddParameter("@DocumentID", dossierNote.DocumentID, DbType.AnsiString);
                        objDd.AddParameter("@Status", DossierNoteStatus.Processed, DbType.AnsiString);
                        objDd.AddParameter("@UUID", dossierNote.Uuid, DbType.AnsiString);
                        objDd.ExecuteNonQuery(query.ToString());
                    }
                }
            }
        }

        /// <summary>
        /// Updates the document id.
        /// </summary>
        /// <param name="oldDocumentId">The old document identifier.</param>
        /// <param name="newDocumentId">The new document identifier.</param>
        public void UpdateDocumentId(string oldDocumentId, string newDocumentId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var documentData = ctx.DossierNotes.Where(c => c.DocumentID == oldDocumentId).ToList();
                if (documentData.Count > 0)
                {
                    foreach (var data in documentData)
                    {
                        data.DocumentID = newDocumentId;
                    }
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Gets the attached notes.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="documents">The documents.</param>
        /// <param name="isSendNewsletterCall">if set to true, if call from send newsletter.</param>
        /// <returns>Returns all the attached notes with respect to dossier identifier, user identifier and documents</returns>
        public DataSet GetAttachedNotes(long dossierId, int userId, ICollection<string> documents, bool isSendNewsletterCall)
        {
            var sqlQuery = new StringBuilder();
            sqlQuery.Append("SELECT DossierNote.UUID,DossierNote.ID AS DossierNoteID,DossierNote.Status,DossierDoc.DocumentID,ISNULL(DossierNote.DocumentID,DossierNote.UUID) AS DossierNoteDocID, ");
            sqlQuery.Append(" DossierNote.Title,DossierNote.Text,ISNULL(DossierNote.PublicationDate,DossierNote.DateAdded) AS DateUpdated,DossierNote.SortPrio,DossierNote.PublicationDate,DossierNote.Authors,DossierNote.Url ");
            sqlQuery.Append(" FROM Dossier INNER JOIN DossierDoc ON Dossier.ID=DossierDoc.DossierID INNER JOIN DossierNote ");
            sqlQuery.Append(" ON DossierDoc.ID=DossierNote.DossierDocID WHERE Dossier.ID=@DossierID AND ");
            sqlQuery.Append(isSendNewsletterCall ? " DossierNote.IsPublic=1 " : " (DossierNote.IsPublic=1 OR (DossierNote.IsPublic=0 AND DossierNote.UserID=@UserID)) ");
            sqlQuery.Append(" AND DossierDoc.DocumentID IN (" + string.Join(",", documents.Select(x => "'" + x.ToSafeSqlString() + "'")) + ") ORDER BY DossierNote.SortPrio ");
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@DossierID", dossierId);
                objDb.AddParameter("@UserID", userId);
                return objDb.ExecuteDataSet(sqlQuery.ToString());
            }
        }

        /// <summary>
        /// Gets the attached notes.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns all the attached notes.
        /// </returns>
        public DataSet GetAttachedNotes(long dossierId, int userId)
        {
            var sqlQuery = new StringBuilder();
            sqlQuery.Append("SELECT DossierNote.UUID,DossierNote.ID AS DossierNoteId,DossierNote.Status,DossierDoc.DocumentID,ISNULL(DossierNote.DocumentID,DossierNote.UUID) AS DossierNoteDocId, ");
            sqlQuery.Append(" DossierNote.Title,DossierNote.Text,ISNULL(DossierNote.PublicationDate,DossierNote.DateAdded) AS DateUpdated,DossierNote.SortPrio,DossierNote.PublicationDate,DossierNote.Authors,DossierNote.Url ");
            sqlQuery.Append(" FROM Dossier INNER JOIN DossierDoc ON Dossier.ID=DossierDoc.DossierID INNER JOIN DossierNote ");
            sqlQuery.Append(" ON DossierDoc.ID=DossierNote.DossierDocID ");
            sqlQuery.Append(" WHERE Dossier.ID=@DossierId AND (DossierNote.IsPublic=1 OR (DossierNote.IsPublic=0 AND DossierNote.UserID=@UserId)) ");
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@DossierId", dossierId);
                objDb.AddParameter("@UserId", userId);
                return objDb.ExecuteDataSet(sqlQuery.ToString());
            }
        }

        /// <summary>
        /// Deleted the by company id.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        public void DeleteByCompanyId(ICollection<int> companyIds)
        {
            const string sqlDossierDoc = "DELETE FROM DossierNote where DossierDocID IN (select ID from DossierDoc where DossierId IN (select ID from Dossier where userID IN(select UserID from AppUser where CompID IN ({0}))))";
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                var param = objDb.AddParameters("c", (List<int>)companyIds);
                objDb.ExecuteNonQuery(string.Format(CultureInfo.InvariantCulture, sqlDossierDoc, param));
            }
        }

        /// <summary>
        /// Delete the by user id.
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        public void DeleteByUserId(ICollection<int> userIds)
        {
            const string sqlQuery = "DELETE FROM DossierNote where DossierDocID IN (select  ID from DossierDoc where DossierID IN (select ID from Dossier where userID IN ({0})))";
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                var param = objDb.AddParameters("c", userIds);
                objDb.ExecuteNonQuery(string.Format(CultureInfo.InvariantCulture, sqlQuery, param));
            }
        }

        /// <summary>
        /// Gets the detached notes.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="status">The status.</param>
        /// <param name="documentIds">The document ids.</param>
        /// <returns>
        /// Returns the detached notes.
        /// </returns>
        public DataSet GetDetachedNotes(long dossierId, string status, ICollection<string> documentIds)
        {
            var sqlQuery = new StringBuilder();
            var paramDocumentId = string.Empty;
            using (var db = new DatabaseHelper(ConnectionString))
            {
                sqlQuery.Append("SELECT ISNULL(DossierNote.PublicationDate,DossierNote.DateAdded) AS DateUpdated,DossierNote.ID,DossierNote.Title,DossierNote.Text,DossierNote.UUID,DossierDoc.ID as DossierDocId,DossierDoc.SortingPrio,DossierNote.DocumentID,DossierNote.PublicationDate,DossierNote.Authors,DossierNote.Url FROM Dossier INNER JOIN DossierDoc ON Dossier.ID=DossierDoc.DossierID INNER JOIN DossierNote ON ");
                sqlQuery.Append("DossierDoc.DossierNoteID=DossierNote.ID WHERE Dossier.ID=@DossierID AND DossierNote.Status=@Status ");
                if (documentIds.HasItem())
                {
                    sqlQuery.Append("AND DossierNote.DocumentID IN ({0})");
                    paramDocumentId = db.AddParameters("d", documentIds.ToList(), DbType.AnsiString);
                }
                db.AddParameter("@DossierID", dossierId);
                db.AddParameter("@Status", status, DbType.AnsiString);
                return !string.IsNullOrWhiteSpace(paramDocumentId) ? db.ExecuteDataSet(string.Format(CultureInfo.InvariantCulture, sqlQuery.ToString(), paramDocumentId)) : db.ExecuteDataSet(sqlQuery.ToString());
            }
        }

        /// <summary>
        /// Updates the dossier document identifier by note identifier.
        /// </summary>
        /// <param name="noteId">The note identifier.</param>
        public void UpdateDossierDocIdByNoteId(long noteId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var dossierNote = ctx.DossierNotes.FirstOrDefault(x => x.ID == noteId);
                if (dossierNote != null)
                {
                    dossierNote.DossierDocID = null;
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Gets the dossier note data.
        /// </summary>
        /// <param name="noteId">The note identifier.</param>
        /// <returns>
        /// Returns dossier note data
        /// </returns>
        public DataSet GetDossierNoteData(long noteId)
        {
            string sqlQuery = "SELECT DD.ID AS DossierDocumentId,DN.DossierDocID AS AttachedDossierDocumentId ,DN.ID,ISNULL(DN.DocumentID,DN.UUID) as DocumentID,DN.Title,DN.Text,DN.Status,ISNULL(DN.PublicationDate,DN.DateAdded) AS DateUpdated,DN.URL,DN.UUID FROM DossierNote DN INNER JOIN DossierDoc DD ON DD.DossierNoteID=DN.ID OR DN.DossierDocID=DD.ID  WHERE DN.ID=@NoteId";
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@NoteId", noteId);
                return objDb.ExecuteDataSet(sqlQuery);
            }
        }

        /// <summary>
        /// Gets the dossier note data.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="noteIds">The note ids.</param>
        /// <returns>
        /// Returns the dossier note data.
        /// </returns>
        public DataSet GetDossierNoteData(long dossierId, ICollection<long> noteIds)
        {
            DataSet dossierNoteIds = null;
            if (noteIds != null && noteIds.Count > 0)
            {
                const string sqlQuery = "SELECT ID, DocumentID FROM DossierNote WHERE ID IN ({0}) AND (ID IN (Select DossierNoteID FROM DossierDoc WHERE DossierID=@DossierId AND DocType=@DocumentType) OR DossierDocID IN (Select ID FROM DossierDoc WHERE DossierID=@DossierId))";
                using (var objDb = new DatabaseHelper(ConnectionString))
                {
                    objDb.AddParameter("@DossierId", dossierId);
                    objDb.AddParameter("@DocumentType", DossierDocumentType.Note, DbType.AnsiString);
                    var param = objDb.AddParameters("n", noteIds);
                    dossierNoteIds = objDb.ExecuteDataSet(string.Format(CultureInfo.InvariantCulture, sqlQuery, param));
                }
            }
            return dossierNoteIds;
        }

        /// <summary>
        /// Updates the dossier note.
        /// </summary>
        /// <param name="dossierDocId">The dossier document identifier.</param>
        /// <param name="noteId">The note identifier.</param>
        /// <param name="sortingPriority">The sorting priority.</param>
        public void UpdateDossierNote(long? dossierDocId, long noteId, int sortingPriority)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var dossierNote = ctx.DossierNotes.FirstOrDefault(item => item.ID == noteId);
                if (dossierNote != null)
                {
                    dossierNote.DossierDocID = dossierDocId;
                    dossierNote.DateModified = DateTime.Now;
                    dossierNote.SortPrio = sortingPriority;
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Updates the dossier note.
        /// </summary>
        /// <param name="dossierDocId">The document identifier.</param>
        /// <param name="noteIdInserted">The note identifier inserted.</param>
        public void UpdateDossierNote(long dossierDocId, ICollection<long> noteIdInserted)
        {
            const string sql = "UPDATE DossierNote SET DossierDocID=@DossierDocID WHERE ID in ({0})";
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@DossierDocID", dossierDocId);
                objDb.ExecuteNonQuery(string.Format(CultureInfo.InvariantCulture, sql, objDb.AddParameters("n", noteIdInserted)));
            }
        }

        /// <summary>
        /// Gets the minimum sorting priority for note.
        /// </summary>
        /// <param name="dossierDocId">The dossier identifier.</param>
        /// <returns>
        /// Returns minimum sorting priority for note
        /// </returns>
        public int GetMinimumSortingPriorityForNote(long? dossierDocId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.DossierNotes.Where(x => x.DossierDocID == dossierDocId).OrderBy(x => x.SortPrio).Select(x => x.SortPrio).FirstOrDefault();

            }
        }

        /// <summary>
        /// Gets the detached note data.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="deleteDossierItemIds">The delete dossier item ids.</param>
        /// <returns>
        /// Returns the detached note data.
        /// </returns>
        public DataSet GetDetachedNoteData(long dossierId, ICollection<long> deleteDossierItemIds)
        {
            var sqlQuery = new StringBuilder();
            sqlQuery.Append("SELECT DossierNote.DocumentID AS NoteDocId,DossierNote.ID AS NoteId FROM DossierNote ");
            sqlQuery.Append("LEFT OUTER JOIN DossierDoc ON DossierNote.ID=DossierDoc.DossierNoteID ");
            sqlQuery.Append("WHERE DossierNote.ID IN ({0}) AND DossierDoc.DossierID=@DossierId ");
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@DossierId", dossierId);
                var paramDocumentId = objDb.AddParameters("d", deleteDossierItemIds);
                return objDb.ExecuteDataSet(string.Format(CultureInfo.InvariantCulture, sqlQuery.ToString(), paramDocumentId));
            }
        }

        /// <summary>
        /// Gets the detached note data.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="documentIds">The document ids.</param>
        /// <returns>
        /// Returns collection of detached notes details
        /// </returns>
        public ICollection<DossierNoteDTO> GetDetachedNoteData(int userId, long dossierId, ICollection<string> documentIds)
        {
            var noteData = new List<DossierNoteDTO>();
            if (documentIds != null && documentIds.Count > 0)
            {
                using (var ctx = new LegalIntelligenceEntitiesExtended())
                {
                    noteData = ctx.DossierNotes.GroupJoin(ctx.DossierDocs, dn => dn.ID, dd => dd.DossierNoteID, (dn, dd) => new { dn, dd }).SelectMany(x => x.dd.DefaultIfEmpty(), (dossierNote, dossierDoc) => new { dossierNote, dossierDoc }).Where(x => (documentIds.Contains(x.dossierNote.dn.DocumentID) || documentIds.Contains(x.dossierNote.dn.Uuid)) && ((!x.dossierNote.dn.IsPublic && x.dossierNote.dn.UserID == userId) || x.dossierNote.dn.IsPublic) && x.dossierNote.dn.Status == DossierNoteStatus.Processed && x.dossierDoc.DossierID == dossierId).Select(x => new DossierNoteDTO { DocumentID = x.dossierNote.dn.DocumentID, ID = x.dossierNote.dn.ID }).ToList();
                }
            }
            return noteData;
        }

        /// <summary>
        /// Changes the owner dossier notes for attach notes.
        /// </summary>
        /// <param name="newOwnerId">The new owner identifier.</param>
        /// <param name="dossierId">The dossier ids.</param>
        /// <param name="userId">The user identifier.</param>
        public void ChangeOwnerDossierNotes(int newOwnerId, long dossierId, int userId)
        {
            var sqlQuery = new StringBuilder();
            sqlQuery.Append("UPDATE DossierNote SET UserID=@NewOwnerID, DateModified=@DateModified WHERE ");
            sqlQuery.Append("DossierDocID IN (SELECT ID FROM DossierDoc WHERE DossierID=@DossierID) OR ID IN (SELECT DossierNOteId FROM DossierDoc WHERE DossierId=@DossierID) AND DossierNote.UserID=@OldOUserID and DossierNote.IsPublic=1");
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@NewOwnerID", newOwnerId);
                objDb.AddParameter("@OldOUserID", userId);
                objDb.AddParameter("@DateModified", DateTime.Now);
                objDb.AddParameter("@DossierID", dossierId);
                objDb.ExecuteNonQuery(string.Format(CultureInfo.InvariantCulture, sqlQuery.ToString()));
            }
        }

        /// <summary>
        /// Gets the owner information by user identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns User data 
        /// </returns>
        public DataSet GetUserDataByUserId(int userId)
        {
            var sqlQuery = new StringBuilder();
            sqlQuery.Append("SELECT dn.ID AS NoteID, d.ID, d.UserID FROM DossierNote AS dn");
            sqlQuery.Append(" INNER JOIN DossierDoc AS dd ON dn.ID = dd.DossierNoteID OR dn.DossierDocID = dd.ID ");
            sqlQuery.Append(" INNER JOIN Dossier AS d ON d.ID = dd.DossierID ");
            sqlQuery.Append(" WHERE dn.UserID = @UserID AND dn.IsPublic = 1 AND d.UserID <> @UserID");
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@UserID", userId);
                return objDb.ExecuteDataSet(sqlQuery.ToString());
            }
        }

        /// <summary>
        /// Gets the document ids by dossier document identifier.
        /// </summary>
        /// <param name="dossierDocId">The dossier document identifier.</param>
        /// <returns>
        /// Returns the document ids by dossier document identifier.
        /// </returns>
        public ICollection<string> GetDocumentIdsByDossierDocId(long dossierDocId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.DossierNotes.Where(item => item.DossierDocID == dossierDocId).Select(item => item.DocumentID).ToList();
            }
        }

        /// <summary>
        /// Gets the name of the dossier note.
        /// </summary>
        /// <param name="noteId">The note identifier.</param>
        /// <returns>
        /// Returns dossier note name
        /// </returns>
        public string GetDossierNoteName(long noteId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.DossierNotes.Where(note => note.ID == noteId).Select(note => note.Title).FirstOrDefault();
            }
        }

        /// <summary>
        /// Delete by dossier note ids.
        /// </summary>
        /// <param name="noteIds">The note ids.</param>
        public void DeleteByIds(ICollection<long> noteIds)
        {
            if (noteIds != null && noteIds.Count > 0)
            {
                using (var ctx = new LegalIntelligenceEntitiesExtended())
                {
                    var notes = ctx.DossierNotes.Where(c => noteIds.Contains(c.ID)).ToList();
                    if (notes.Count > 0)
                    {
                        ctx.DossierNotes.RemoveRange(notes);
                        ctx.SaveChanges();
                    }
                }
            }
        }

        /// <summary>
        /// Deletes the dossier note by user identifier.
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        public void DeleteDossierNoteByUserId(ICollection<int> userIds)
        {
            const string sqlHomepageTemplateDossier = "DELETE FROM DossierNote WHERE UserID IN ({0})";
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                var param = objDb.AddParameters("c", (List<int>)userIds);
                objDb.ExecuteNonQuery(string.Format(CultureInfo.InvariantCulture, sqlHomepageTemplateDossier, param));
            }
        }

        /// <summary>
        /// Deletes the dossier note reference by user identifier.
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        public void DeleteDossierAttachedNoteReferenceByUserId(ICollection<int> userIds)
        {
            const string sqlHomepageTemplateDossier = "UPDATE DossierDoc set DossierNoteID = null WHERE ID IN (SELECT dd.ID FROM DossierDoc AS dd INNER JOIN DossierNote AS dn ON dd.DossierNoteID = dn.ID OR dd.ID = dn.DossierDocID WHERE dn.UserID IN({0}))";
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                var param = objDb.AddParameters("c", (List<int>)userIds);
                objDb.ExecuteNonQuery(string.Format(CultureInfo.InvariantCulture, sqlHomepageTemplateDossier, param));
            }
        }

        /// <summary>
        /// Gets the existing dossier notes.
        /// </summary>
        /// <param name="noteIds">The note ids.</param>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <returns>Return existing dossier note data</returns>
        public ICollection<DossierDocDTO> GetExistingDossierNotes(ICollection<long> noteIds, long? dossierId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.DossierDocs.Where(f => f.DossierID == dossierId && noteIds.Contains((long)f.DossierNoteID)).Select(f => new DossierDocDTO { ID = f.ID, DossierNoteID = f.DossierNoteID }).ToList();
            }
        }

        /// <summary>
        /// Gets the attached note data.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="documentIds">The document ids.</param>
        /// <returns>Return attached note data</returns>
        public DataSet GetAttachedNoteData(long dossierId, ICollection<string> documentIds)
        {
            string sql = "SELECT DossierNote.ID AS ID,DossierDoc.DocumentID AS DocumentID FROM DossierNote JOIN DossierDoc ON DossierNote.DossierDocID = DossierDoc.ID WHERE DossierID = @DossierId AND DossierDoc.DocumentID IN ('" + string.Join(",", documentIds) + "')";
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@DossierId", dossierId);
                return objDb.ExecuteDataSet(sql);
            }
        }

        /// <summary>
        /// Saves the dossier note.
        /// </summary>
        /// <param name="dossierNote">The dossier note.</param>
        /// <returns>Return save dossier note Id</returns>
        public long SaveDossierNote(DossierNote dossierNote)
        {
            long id = 0;
            if (dossierNote != null)
            {
                using (var ctx = new LegalIntelligenceEntitiesExtended())
                {
                    ctx.DossierNotes.Add(dossierNote);
                    ctx.SaveChanges();
                    id = dossierNote.ID;
                }
            }
            return id;
        }

        /// <summary>
        /// Gets the dossier note owner identifier.
        /// </summary>
        /// <param name="noteId">The note identifier.</param>
        /// <returns>Return dossier note owner id</returns>
        public int GetDossierNoteOwnerId(long noteId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.DossierNotes.Where(d => d.ID.Equals(noteId)).Select(d => d.UserID).FirstOrDefault();
            }
        }

        /// <summary>
        /// Updates the dossier note details.
        /// </summary>
        /// <param name="dossierNoteData">The dossier note data.</param>
        /// <param name="dossierId">The dossier identifier.</param>
        public void UpdateDossierNoteDetails(DossierNote dossierNoteData, long dossierId)
        {
            var sql = "UPDATE DossierNote SET Title=@Title,Text=@Text, ";
            sql += "DateModified=@DateModified,ModifiedByUserID=@ModifiedByUserID,IsPublic=@IsPublic,Url=@Url,Authors=@Authors,PublicationDate=@PublicationDate ";
            sql += "WHERE ID=@ID AND (ID IN (Select DossierNoteID FROM DossierDoc WHERE DossierID=@DossierId AND DocType='" + DossierDocumentType.Note + "') OR DossierDocID IN (Select ID FROM DossierDoc WHERE DossierID=@DossierId ))";
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                if (!string.IsNullOrWhiteSpace(dossierNoteData.Title))
                {
                    objDb.AddParameter("@Title", dossierNoteData.Title);
                }
                else
                {
                    objDb.AddParameter("@Title", DBNull.Value);
                }
                if (!string.IsNullOrWhiteSpace(dossierNoteData.Text))
                {
                    objDb.AddParameter("@Text", dossierNoteData.Text);
                }
                else
                {
                    objDb.AddParameter("@Text", DBNull.Value);
                }
                objDb.AddParameter("@DateModified", dossierNoteData.DateModified);
                objDb.AddParameter("@ModifiedByUserID", dossierNoteData.ModifiedByUserID);
                objDb.AddParameter("@IsPublic", dossierNoteData.IsPublic);
                objDb.AddParameter("@ID", dossierNoteData.ID);
                objDb.AddParameter("@DossierId", dossierId);
                if (!string.IsNullOrWhiteSpace(dossierNoteData.Url))
                {
                    objDb.AddParameter("@Url", dossierNoteData.Url);
                }
                else
                {
                    objDb.AddParameter("@Url", DBNull.Value);
                }
                if (!string.IsNullOrWhiteSpace(dossierNoteData.Authors))
                {
                    objDb.AddParameter("@Authors", dossierNoteData.Authors);
                }
                else
                {
                    objDb.AddParameter("@Authors", DBNull.Value);
                }
                if (dossierNoteData.PublicationDate.HasValue)
                {
                    objDb.AddParameter("@PublicationDate", dossierNoteData.PublicationDate.Value);
                }
                else
                {
                    objDb.AddParameter("@PublicationDate", DBNull.Value);
                }
                objDb.ExecuteNonQuery(sql);
            }
        }

        /// <summary>
        /// Gets the dossier note UUID.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>Return the  uuid</returns>
        public string GetDossierNoteUuid(long id)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.DossierNotes.Where(d => d.ID.Equals(id)).Select(d => d.Uuid).FirstOrDefault();
            }
        }

        /// <summary>
        /// Gets the dossier note document identifier.
        /// </summary>
        /// <param name="noteId">The note identifier.</param>
        /// <returns>Return document id</returns>
        public string GetDossierNoteDocumentId(long noteId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.DossierNotes.Where(f => f.ID.Equals(noteId)).Select(f => f.DocumentID).FirstOrDefault();
            }
        }

        /// <summary>
        /// Gets the dossier note details.
        /// </summary>
        /// <param name="noteId">The note identifier.</param>
        /// <returns>Return dossier note details</returns>
        public DataSet GetDossierNoteDetails(ICollection<long> noteId)
        {
            const string sql = "SELECT UserId, IsPublic, Title, Text, Url, Authors, PublicationDate FROM DossierNote WHERE ID in ({0})";
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                return objDb.ExecuteDataSet(string.Format(CultureInfo.InvariantCulture, sql, objDb.AddParameters("n", noteId)));
            }
        }

        /// <summary>
        /// Gets the dossier note details.
        /// </summary>
        /// <param name="noteId">The note identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns Data set
        /// </returns>
        public DataSet GetDossierNoteDetails(long noteId, int userId)
        {
            var sqlQuery = new StringBuilder();
            sqlQuery.Append("SELECT DN.Text, DN.UserID, DN.IsPublic, DN.Uuid, DD.DocumentID AS DossierDocDocumentID, DN.DateAdded, DN.DateModified, ");
            sqlQuery.Append("(SELECT FullName FROM AppUser WHERE UserId = (SELECT UserId FROM DossierNote WHERE ID = @NoteId)) AS AddedBy, ");
            sqlQuery.Append("(SELECT FullName FROM AppUser WHERE UserId = (SELECT ModifiedByUserId FROM DossierNote WHERE ID = @NoteId)) AS LastModifiedByUser, DD.ID AS DossierDocID, Status, Url ");
            sqlQuery.Append("FROM DossierNote DN LEFT OUTER JOIN DossierDoc DD ON DD.ID = DN.DossierDocID WHERE DN.ID = @NoteId AND ((DN.IsPublic = 0 AND DN.UserId = @UserId) OR DN.IsPublic = 1)");
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@NoteId", noteId);
                objDb.AddParameter("@UserId", userId);
                return objDb.ExecuteDataSet(sqlQuery.ToString());
            }
        }

        /// <summary>
        /// Gets the dossier note details.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <returns>
        /// Returns dossier note details.
        /// </returns>
        public ICollection<DossierNoteDTO> GetDossierNoteDetails(long dossierId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.DossierNotes.Join(ctx.DossierDocs, note => note.ID, doc => doc.DossierNoteID, (note, doc) => new { DossierNote = note, DossierDocument = doc }).Where(x => x.DossierDocument.DossierID == dossierId && x.DossierNote.IsPublic).Select(x => new DossierNoteDTO
                {
                    ID = x.DossierNote.ID,
                    DossierId = x.DossierDocument.DossierID,
                    DocumentID = x.DossierNote.DocumentID,
                    Url = x.DossierNote.Url,
                    Authors = x.DossierNote.Authors,
                    PublicationDate = x.DossierNote.PublicationDate,
                    UserID = x.DossierNote.UserID,
                    Uuid = x.DossierNote.Uuid,
                    Title = x.DossierNote.Title,
                    Text = x.DossierNote.Text,
                    Status = x.DossierNote.Status,
                    IsPublic = x.DossierNote.IsPublic
                }).ToList();
            }
        }

        /// <summary>
        /// Gets the dossier note for permalink.
        /// </summary>
        /// <param name="uuid">The dossier note UUID</param>
        /// <returns>Return dossier note details for permalink.</returns>
        public DossierDocDTO GetDossierSeparateNoteDetailsForPermalink(string uuid)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return (from note in ctx.DossierNotes
                        join document in ctx.DossierDocs on note.ID equals document.DossierNoteID
                        join dossier in ctx.Dossiers on document.DossierID equals dossier.ID
                        where note.Uuid == uuid && !dossier.MarkDeleted
                        select new DossierDocDTO
                        {
                            DossierNoteID = note.ID,
                            DossierID = document.DossierID
                        }).FirstOrDefault();
            }
        }

        /// <summary>
        /// Gets the attached dossier note for permalink.
        /// </summary>
        /// <param name="uuid">The dossier note UUID</param>
        /// <returns>Return attached dossier note details for permalink.</returns>
        public DossierDocDTO GetDossierAttachedNoteDetailsForPermalink(string uuid)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return (from note in ctx.DossierNotes
                        join document in ctx.DossierDocs on note.DossierDocID equals document.ID
                        join dossier in ctx.Dossiers on document.DossierID equals dossier.ID
                        where note.Uuid == uuid && !dossier.MarkDeleted
                        select new DossierDocDTO
                        {
                            DossierNoteID = note.ID,
                            DossierID = document.DossierID
                        }).FirstOrDefault();
            }
        }

        /// <summary>
        /// Gets the tags for dossier note preview.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="noteId">The note identifier.</param>
        /// <returns>
        /// Returns Tag details
        /// </returns>
        public ICollection<DossierTagMappingDTO> GetTagsForDossierNotePreview(long dossierId, long noteId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.DossierDocTags
                    .Join(ctx.Tags, dtg => dtg.TagID, tg => tg.ID, (dtg, tg) => new { DossierDocTags = dtg, Tags = tg })
                    .Join(ctx.DossierDocs, dtg => dtg.DossierDocTags.DossierDocID, dd => dd.ID, (dtg, dd) => new { DossierDocTags = dtg, DossierDocs = dd })
                    .Where(x => x.DossierDocs.DossierNoteID == noteId && x.DossierDocs.DossierID == dossierId)
                    .Select(item => new DossierTagMappingDTO { TagName = item.DossierDocTags.Tags.TagName }).Distinct().ToList();
            }
        }

        /// <summary>
        /// Gets the document identifier by dossier document identifier.
        /// </summary>
        /// <param name="dossierDocId">The dossier document identifier.</param>
        /// <returns>
        /// Returns collection of document ids
        /// </returns>
        public ICollection<string> GetDocumentIdByDossierDocId(long dossierDocId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.DossierNotes.Where(item => item.DossierDocID == dossierDocId && item.Status == DossierNoteStatus.Processed).Select(item => item.DocumentID).ToList();
            }
        }

        /// <summary>
        /// Gets the attached note details.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="documentId">The document identifier.</param>
        /// <returns>
        /// Returns the details of attached note.
        /// </returns>
        public ICollection<DossierNoteDTO> GetAttachedNoteDetails(long dossierId, string documentId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.DossierNotes.Join(ctx.DossierDocs, note => note.DossierDocID, doc => doc.ID, (note, doc) => new { DossierNote = note, DossierDocument = doc }).Where(x => x.DossierDocument.DossierID == dossierId && x.DossierDocument.DocumentID == documentId).OrderBy(x => x.DossierNote.SortPrio).Select(x => new DossierNoteDTO
                {
                    ID = x.DossierNote.ID,
                    DocumentID = x.DossierNote.DocumentID ?? x.DossierNote.Uuid,
                    SortPrio = x.DossierNote.SortPrio
                }).ToList();
            }
        }

        /// <summary>
        /// Updates the sorting priority.
        /// </summary>
        /// <param name="noteId">The note identifier.</param>
        /// <param name="sortingPriority">The sorting priority.</param>
        public void UpdateSortingPriority(long noteId, int sortingPriority)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var dossierNoteData = ctx.DossierNotes.FirstOrDefault(c => c.ID == noteId);
                if (dossierNoteData != null)
                {
                    dossierNoteData.SortPrio = sortingPriority;
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Gets the dossier note details by identifier.
        /// </summary>
        /// <param name="noteId">The note identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="isEnableSharingWithExternalCompany">if set to true,is enable sharing with external company. Otherwise false</param>
        /// <returns>Return the dossier note detail</returns>
        public DataSet GetDossierNoteDetailsById(long noteId, int userId, int companyId, long dossierId, bool isEnableSharingWithExternalCompany)
        {
            var sqlQuery = new StringBuilder();
            sqlQuery.Append("SELECT DossierNote.Uuid,DossierNote.DossierDocID,DossierNote.Title, DossierNote.Text, ");
            sqlQuery.Append("DossierNote.DateModified,AppUser.FullName,DossierNote.IsPublic,DossierNote.DocumentID,DossierNote.DateAdded,Users.FullName UserName,DossierNote.UserID,DossierNote.Url,DossierNote.Authors,DossierNote.PublicationDate ");
            sqlQuery.Append("FROM DossierNote LEFT OUTER JOIN AppUser ON DossierNote.ModifiedByUserID=AppUser.UserID ");
            sqlQuery.Append("LEFT OUTER JOIN AppUser Users ON DossierNote.UserID=Users.UserID WHERE ID=@ID AND ((DossierNote.IsPublic=0 AND DossierNote.UserId=@UserId) OR (IsPublic=1 AND Users.CompId = @CompanyId)) ");
            if (isEnableSharingWithExternalCompany)
            {
                sqlQuery.Append(" UNION ");
                sqlQuery.Append("SELECT DossierNote.Uuid,DossierNote.DossierDocID,DossierNote.Title, DossierNote.Text, ");
                sqlQuery.Append("DossierNote.DateModified,AppUser.FullName,DossierNote.IsPublic,DossierNote.DocumentID,DossierNote.DateAdded,Users.FullName UserName,DossierNote.UserID,DossierNote.Url,DossierNote.Authors,DossierNote.PublicationDate ");
                sqlQuery.Append("FROM DossierNote ");
                sqlQuery.Append("LEFT JOIN DossierDoc ON DossierNote.ID = DossierDoc.DossierNoteId ");
                sqlQuery.Append("LEFT JOIN Dossier ON DossierDoc.DossierId = Dossier.ID ");
                sqlQuery.Append("LEFT JOIN SharedDossiers oN Dossier.ID = SharedDossiers.DossierID AND SharedDossiers.IsInvitationAccepted = 1 ");
                sqlQuery.Append("LEFT OUTER JOIN AppUser ON DossierNote.ModifiedByUserID=AppUser.UserID ");
                sqlQuery.Append("LEFT OUTER JOIN AppUser Users ON DossierNote.UserID=Users.UserID  ");
                sqlQuery.Append("WHERE DossierNote.ID=@ID AND DossierNote.IsPublic=1 AND Dossier.ID = @DossierId AND Dossier.EnableSharingWithExternalCompany = 1 AND SharedDossiers.UserID = @UserId");
            }
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@ID", noteId);
                objDb.AddParameter("@UserId", userId);
                objDb.AddParameter("@CompanyId", companyId);
                if (isEnableSharingWithExternalCompany)
                {
                    objDb.AddParameter("@DossierId", dossierId);
                }
                return objDb.ExecuteDataSet(sqlQuery.ToString());
            }
        }

        /// <summary>
        /// Gets the dossier note details for processing.
        /// </summary>
        /// <returns>
        /// Returns dossier details
        /// </returns>
        public DataSet GetDossierNoteDetailsForProcessing()
        {
            var sqlQuery = new StringBuilder();
            sqlQuery.Append("SELECT DN.ID, D.ID as DossierId, DN.DocumentID AS DossierDocDocumentID, DN.Url, DN.Authors, DN.PublicationDate, DN.UserID, DN.Uuid, DN.Title, DN.Text, DN.Status, DN.IsPublic, Company.Name AS CompanyName FROM Dossier AS D ");
            sqlQuery.Append("INNER JOIN DossierDoc AS DD ON D.ID = DD.DossierID INNER JOIN DossierNote AS DN ON DD.DossierNoteID = DN.ID ");
            sqlQuery.Append("INNER JOIN AppUser on DN.UserID = AppUser.UserID INNER JOIN Company ON Company.CompID = AppUser.CompID ");
            sqlQuery.Append("WHERE AppUser.MarkDeleted <> 'Y' AND Company.MarkDeleted <> 'Y' AND D.MarkDeleted = 0 AND DN.Status=@Status AND D.ParentNewsletterId IS NULL ");
            sqlQuery.Append("UNION ");
            sqlQuery.Append("SELECT DN.ID,D.ID as DossierId, DN.DocumentID AS DossierDocDocumentID, DN.Url, DN.Authors, DN.PublicationDate, DN.UserID, DN.Uuid, DN.Title, DN.Text, DN.Status, DN.IsPublic, Company.Name AS CompanyName FROM Dossier AS D ");
            sqlQuery.Append("INNER JOIN DossierDoc AS DD ON D.ID=DD.DossierID INNER JOIN DossierNote AS DN ON DD.ID=DN.DossierDocID ");
            sqlQuery.Append("INNER JOIN AppUser on DN.UserID = AppUser.UserID INNER JOIN Company ON Company.CompID = AppUser.CompID  ");
            sqlQuery.Append("WHERE AppUser.MarkDeleted <> 'Y' AND Company.MarkDeleted <> 'Y' AND D.MarkDeleted = 0 AND DN.Status=@Status AND D.ParentNewsletterId IS NULL ");
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@Status", DossierNoteStatus.Pending, DbType.AnsiString);
                return objDb.ExecuteDataSet(sqlQuery.ToString());
            }
        }

        #endregion
    }
}