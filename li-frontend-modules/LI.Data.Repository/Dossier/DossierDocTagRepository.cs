using LI.Core.Extensions;
using LI.Data.Framework;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Text;

namespace LI.Data.Repository.Dossier
{
    /// <summary>
    /// Dossier document tag repository class
    /// </summary>
    public class DossierDocTagRepository : RepositoryBase, IDossierDocTagRepository
    {
        #region Methods

        /// <summary>
        /// Gets the associated tags.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="documentId">The document identifier.</param>
        /// <returns>
        /// Returns tags
        /// </returns>
        public DataSet GetAssociatedTags(long dossierId, string documentId)
        {
            var sqlQuery = new StringBuilder();
            sqlQuery.Append("SELECT TagName FROM DossierDocTag INNER JOIN Tag ON Tag.ID=DossierDocTag.TagID INNER JOIN DossierDoc ON DossierDoc.ID=DossierDocTag.DossierDocID ");
            sqlQuery.Append("WHERE DossierDoc.DocumentID=@DocumentId AND DossierDoc.DossierID=@DossierId");
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@DocumentId", documentId, DbType.AnsiString);
                objDb.AddParameter("@DossierId", dossierId);
                return objDb.ExecuteDataSet(sqlQuery.ToString());
            }
        }

        /// <summary>
        /// Gets the document tags.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="clickedTagIds">The clicked tag ids.</param>
        /// <param name="documentIds">The document ids.</param>
        /// <param name="pendingNoteIds">The pending note ids.</param>
        /// <param name="isTextSearch">True, if is text search otherwise false.</param>
        /// <returns>Returns the document tags of documents.</returns>
        public DataSet GetDocumentTags(long dossierId, ICollection<long> clickedTagIds, ICollection<string> documentIds, ICollection<string> pendingNoteIds, bool isTextSearch)
        {
            var sqlQuery = new StringBuilder();
            sqlQuery.Append("SELECT Tag.ID,Tag.TagName,COUNT(*) as TagCounts FROM DossierDoc INNER JOIN DossierDocTag ON DossierDoc.ID = DossierDocTag.DossierDocID ");
            sqlQuery.Append(" INNER JOIN Tag ON DossierDocTag.TagID = Tag.ID LEFT OUTER JOIN DossierNote ON DossierDoc.DossierNoteID=DossierNote.ID ");
            sqlQuery.Append(" WHERE DossierDoc.DossierID=@DossierId ");
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                if (clickedTagIds != null && clickedTagIds.Count > 0)
                {
                    var tagsParameter = objDb.AddParameters("t", clickedTagIds.ToList());
                    sqlQuery.Append(" AND Tag.ID NOT IN (" + tagsParameter + ") ");
                }
                var innerSql = new StringBuilder();
                if (documentIds != null && documentIds.Count > 0)
                {
                    var documentFilter = string.Join(",", documentIds.Select(x => "'" + x.ToSafeSqlString() + "'"));
                    innerSql.Append("DossierDoc.DocumentID IN (" + documentFilter + ") OR DossierNote.DocumentID IN (" + documentFilter + ") OR DossierNote.UUID IN (" + documentFilter + ")");
                }
                if (!isTextSearch && pendingNoteIds != null && pendingNoteIds.Count > 0)
                {
                    if (!string.IsNullOrWhiteSpace(innerSql.ToString()))
                    {
                        innerSql.Append(" OR ");
                    }
                    var noteParameter = objDb.AddParameters("n", pendingNoteIds.ToList());
                    sqlQuery.Append("DossierDoc.DossierNoteID IN (" + noteParameter + ")");
                }
                if (!string.IsNullOrWhiteSpace(innerSql.ToString()))
                {
                    sqlQuery.Append(" AND (" + innerSql + ")");
                }
                sqlQuery.Append(" GROUP BY Tag.ID,Tag.TagName ");
                sqlQuery.Append(" ORDER BY Tag.TagName ");
                objDb.AddParameter("@DossierId", dossierId);
                return objDb.ExecuteDataSet(sqlQuery.ToString());
            }
        }

        /// <summary>
        /// Deletes the by company identifier.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        public void DeleteByCompanyId(ICollection<int> companyIds)
        {
            const string sqlDossierDoc = "DELETE FROM DossierDocTag where DossierDocID in (select ID from DossierDoc where DossierId in (select ID from Dossier where userID in(select UserID from AppUser where CompID IN ({0}))))";
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                var param = objDb.AddParameters("c", (List<int>)companyIds);
                objDb.ExecuteNonQuery(string.Format(CultureInfo.InvariantCulture, sqlDossierDoc, param));
            }
        }

        /// <summary>
        /// Deletes the by user identifier.
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        public void DeleteByUserId(ICollection<int> userIds)
        {
            const string sqlHomepageTemplateDossier = "DELETE FROM DossierDocTag where DossierDocID in (select  ID from DossierDoc where DossierID in (select ID from Dossier where userID IN ({0})))";
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                var param = objDb.AddParameters("c", (List<int>)userIds);
                objDb.ExecuteNonQuery(string.Format(CultureInfo.InvariantCulture, sqlHomepageTemplateDossier, param));
            }
        }

        /// <summary>
        /// Deletes the tags attached with note.
        /// </summary>
        /// <param name="noteId">The note identifier.</param>
        /// <param name="dossierId">The dossier identifier.</param>
        public void DeleteByDossierDocId(long noteId, long dossierId)
        {
            const string sql = "DELETE FROM DossierDocTag WHERE DossierDocID=(SELECT ID FROM DossierDoc WHERE DossierNoteID=@NoteID AND DossierID=@DossierID)";
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@NoteID", noteId);
                objDb.AddParameter("@DossierID", dossierId);
                objDb.ExecuteNonQuery(sql);

            }
        }

        /// <summary>
        /// Deletes the by dossier note ids.
        /// </summary>
        /// <param name="noteIds">The note ids.</param>
        /// <param name="dossierId">The dossier identifier.</param>
        public void DeleteByDossierNoteIds(ICollection<long> noteIds, long dossierId)
        {
            if (noteIds != null && noteIds.Count > 0)
            {
                const string sql = "DELETE FROM DossierDocTag WHERE DossierDocID IN(SELECT ID FROM DossierDoc WHERE DossierNoteID IN ({0}) AND DossierID=@DossierId)";
                using (var objDb = new DatabaseHelper(ConnectionString))
                {
                    objDb.AddParameter("@DossierId", dossierId);
                    var param = objDb.AddParameters("n", noteIds);
                    objDb.ExecuteNonQuery(string.Format(CultureInfo.InvariantCulture, sql, param));
                }
            }
        }

        /// <summary>
        /// Delete by document ids.
        /// </summary>
        /// <param name="documentIds">The document ids.</param>
        /// <param name="dossierId">The dossier identifier.</param>
        public void DeleteByDocumentIds(ICollection<string> documentIds, long dossierId)
        {
            if (documentIds != null && documentIds.Count > 0)
            {
                const string sql = "DELETE FROM DossierDocTag WHERE DossierDocId IN (Select ID FROM DossierDoc WHERE DossierId=@DossierId and DocumentId IN ({0}))";
                using (var objDb = new DatabaseHelper(ConnectionString))
                {
                    objDb.AddParameter("@DossierId", dossierId);
                    var param = objDb.AddParameters("d", documentIds, DbType.AnsiString);
                    objDb.ExecuteNonQuery(string.Format(CultureInfo.InvariantCulture, sql, param));
                }
            }
        }

        #endregion
    }
}
