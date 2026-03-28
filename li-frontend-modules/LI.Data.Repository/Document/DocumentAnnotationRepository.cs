using LI.Data.Entity;
using LI.Data.Entity.DTO;
using LI.Data.Framework;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace LI.Data.Repository.Document
{
    /// <summary>
    /// Document annotation repository class
    /// </summary>
    public class DocumentAnnotationRepository : RepositoryBase, IDocumentAnnotationRepository
    {
        #region Methods

        /// <summary>
        /// Gets the document annotation.
        /// </summary>
        /// <param name="sourceId">The source identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns Document annotation
        /// </returns>
        public DocumentAnnotation GetDocumentAnnotation(int sourceId, int userId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.DocumentAnnotations.FirstOrDefault(x => x.UserId == userId && x.SourceId == sourceId);
            }
        }

        /// <summary>
        /// Saves the specified document annotation.
        /// </summary>
        /// <param name="documentAnnotation">The document annotation.</param>
        /// <returns>
        /// Returns Boolean
        /// </returns>
        public bool Save(DocumentAnnotation documentAnnotation)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var documentAnnotations = ctx.DocumentAnnotations.FirstOrDefault(x => x.UserId == documentAnnotation.UserId && x.SourceId == documentAnnotation.SourceId);
                if (documentAnnotations != null)
                {
                    documentAnnotations.Version = documentAnnotation.Version;
                    documentAnnotations.XFDF = documentAnnotation.XFDF;
                }
                else
                {
                    ctx.DocumentAnnotations.Add(new DocumentAnnotation
                    {
                        UserId = documentAnnotation.UserId,
                        SourceId = documentAnnotation.SourceId,
                        XFDF = documentAnnotation.XFDF,
                        Version = documentAnnotation.Version,
                        DateAdded = DateTime.Now
                    });
                }
                ctx.SaveChanges();
                return true;
            }
        }

        /// <summary>
        /// Deletes document annotation based on user identifier(s).
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        public void DeleteByUserId(ICollection<int> userIds)
        {
            const string sqlQuery = "DELETE FROM DocumentAnnotation WHERE userId IN ({0})";
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                var param = objDb.AddParameters("c", (List<int>)userIds);
                objDb.ExecuteNonQuery(string.Format(CultureInfo.InvariantCulture, sqlQuery, param));
            }
        }

        /// <summary>
        /// Saves the document annotation dossier note mapping.
        /// </summary>
        /// <param name="documentAnnotationDossierNoteMapping">The document annotation dossier note mapping.</param>
        /// <returns>
        /// Returns true, if success; otherwise, false.
        /// </returns>
        public bool SaveDocumentAnnotationDossierNoteMapping(DocumentAnnotationDossierNoteMapping documentAnnotationDossierNoteMapping)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                documentAnnotationDossierNoteMapping.CreatedDate = DateTime.Now;
                ctx.DocumentAnnotationDossierNoteMappings.Add(documentAnnotationDossierNoteMapping);
                ctx.SaveChanges();
                return true;
            }
        }

        /// <summary>
        /// Gets the document annotation dossier note details.
        /// </summary>
        /// <param name="annotationId">The annotation identifier.</param>
        /// <param name="sourceId">The source identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="dossierDocId">The dossier document identifier.</param>
        /// <returns>
        /// Returns Document annotation dossier note mapping dto
        /// </returns>
        public DocumentAnnotationDossierNoteMappingDto GetDocumentAnnotationDossierNoteDetails(string annotationId, int sourceId, int userId, long? dossierDocId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return dossierDocId != null && dossierDocId > 0
                    ? ctx.DocumentAnnotationDossierNoteMappings
                    .Join(ctx.DossierNotes, documentAnnotationDossierNoteMapping => documentAnnotationDossierNoteMapping.DossierNoteId, dossierNote => dossierNote.ID, (documentAnnotationDossierNoteMapping, dossierNote) => new { DocumentAnnotationDossierNoteMapping = documentAnnotationDossierNoteMapping, DossierNote = dossierNote })
                    .Join(ctx.DossierDocs, dossierDocs => dossierDocs.DossierNote.DossierDocID, dossierDoc => dossierDoc.ID, (dossierDocs, dossierDoc) => new { DossierDocs = dossierDocs, DossierDoc = dossierDoc })
                    .Where(x => x.DossierDocs.DocumentAnnotationDossierNoteMapping.UserId == userId && x.DossierDocs.DocumentAnnotationDossierNoteMapping.SourceId == sourceId && x.DossierDocs.DocumentAnnotationDossierNoteMapping.AnnotationId == annotationId)
                    .Select(x => new DocumentAnnotationDossierNoteMappingDto { DossierNoteId = x.DossierDocs.DocumentAnnotationDossierNoteMapping.DossierNoteId, DossierId = x.DossierDoc.DossierID }).FirstOrDefault()
                    : ctx.DocumentAnnotationDossierNoteMappings
                    .Join(ctx.DossierDocs, documentAnnotationDossierNoteMapping => documentAnnotationDossierNoteMapping.DossierNoteId, dossierDoc => dossierDoc.DossierNoteID, (documentAnnotationDossierNoteMapping, dossierDoc) => new { DocumentAnnotationDossierNoteMapping = documentAnnotationDossierNoteMapping, DossierDoc = dossierDoc })
                    .Where(x => x.DocumentAnnotationDossierNoteMapping.UserId == userId && x.DocumentAnnotationDossierNoteMapping.SourceId == sourceId && x.DocumentAnnotationDossierNoteMapping.AnnotationId == annotationId)
                    .Select(x => new DocumentAnnotationDossierNoteMappingDto { DossierNoteId = x.DocumentAnnotationDossierNoteMapping.DossierNoteId, DossierId = x.DossierDoc.DossierID }).FirstOrDefault();
            }
        }

        /// <summary>
        /// Deletes the document annotation dossier note mapping.
        /// </summary>
        /// <param name="annotationId">The annotation identifier.</param>
        /// <param name="sourceId">The source identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns true, if success; otherwise, false.
        /// </returns>
        public bool DeleteDocumentAnnotationDossierNoteMapping(string annotationId, int sourceId, int userId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var documentAnnotationDossierNoteMapping = ctx.DocumentAnnotationDossierNoteMappings.FirstOrDefault(x => x.AnnotationId == annotationId && x.SourceId == sourceId && x.UserId == userId);
                if (documentAnnotationDossierNoteMapping != null)
                {
                    ctx.DocumentAnnotationDossierNoteMappings.Remove(documentAnnotationDossierNoteMapping);
                    ctx.SaveChanges();
                    return true;
                }
                return false;
            }
        }

        /// <summary>
        /// Deletes the document annotation dossier note mapping by note ids.
        /// </summary>
        /// <param name="noteIds">The note ids.</param>
        public void DeleteDocumentAnnotationDossierNoteMappingByNoteIds(ICollection<long> noteIds)
        {
            if (noteIds != null && noteIds.Count > 0)
            {
                using (var ctx = new LegalIntelligenceEntitiesExtended())
                {
                    var documentAnnotationDossierNoteMappings = ctx.DocumentAnnotationDossierNoteMappings.Where(c => noteIds.Contains(c.DossierNoteId)).ToList();
                    if (documentAnnotationDossierNoteMappings.Count > 0)
                    {
                        ctx.DocumentAnnotationDossierNoteMappings.RemoveRange(documentAnnotationDossierNoteMappings);
                        ctx.SaveChanges();
                    }
                }
            }
        }

        /// <summary>
        /// Deletes the document annotation dossier note mapping by user ids.
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        public void DeleteDocumentAnnotationDossierNoteMappingByUserIds(ICollection<int> userIds)
        {
            if (userIds != null && userIds.Count > 0)
            {
                const string sqlQuery = "DELETE FROM DocumentAnnotationDossierNoteMapping WHERE UserId IN ({0})";
                using (var objDb = new DatabaseHelper(ConnectionString))
                {
                    var userIdsParam = objDb.AddParameters("u", (List<int>)userIds);
                    objDb.ExecuteNonQuery(string.Format(CultureInfo.InvariantCulture, sqlQuery, userIdsParam));
                }
            }
        }

        /// <summary>
        /// Gets the dossier document identifier.
        /// </summary>
        /// <param name="annotationId">The annotation identifier.</param>
        /// <param name="sourceId">The source identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns dossier document identifier
        /// </returns>
        public long? GetDossierDocId(string annotationId, int sourceId, int userId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.DocumentAnnotationDossierNoteMappings
                    .Join(ctx.DossierNotes, documentAnnotationDossierNoteMapping => documentAnnotationDossierNoteMapping.DossierNoteId, dossierNote => dossierNote.ID, (documentAnnotationDossierNoteMapping, dossierNote) => new { DocumentAnnotationDossierNoteMapping = documentAnnotationDossierNoteMapping, DossierNote = dossierNote })
                    .Where(x => x.DocumentAnnotationDossierNoteMapping.UserId == userId && x.DocumentAnnotationDossierNoteMapping.SourceId == sourceId && x.DocumentAnnotationDossierNoteMapping.AnnotationId == annotationId)
                    .Select(x => x.DossierNote.DossierDocID).FirstOrDefault();
            }
        }

        #endregion
    }
}
