using LI.Core.Extensions;
using LI.Data.Entity;
using LI.Data.Framework;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Text;

namespace LI.Data.Repository.Document
{
    /// <summary>
    /// Document annotation highlighted text repository class
    /// </summary>
    public class DocumentAnnotationHighlightedTextRepository : RepositoryBase, IDocumentAnnotationHighlightedTextRepository
    {
        #region Methods

        /// <summary>
        /// Saves the specified document highlighted annotation.
        /// </summary>
        /// <param name="documentAnnotationHighlightedText">The document highlighted annotation.</param>
        /// <returns>
        /// Returns true if saved; false otherwise.
        /// </returns>
        public bool Save(DocumentAnnotationHighlightedText documentAnnotationHighlightedText)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var documentAnnotations = ctx.DocumentAnnotationHighlightedTexts.FirstOrDefault(x => x.UserId == documentAnnotationHighlightedText.UserId
                && x.SourceId == documentAnnotationHighlightedText.SourceId && x.AnnotationId == documentAnnotationHighlightedText.AnnotationId);
                if (documentAnnotations != null)
                {
                    documentAnnotations.HighlightedText = documentAnnotationHighlightedText.HighlightedText;
                }
                else
                {
                    ctx.DocumentAnnotationHighlightedTexts.Add(new DocumentAnnotationHighlightedText
                    {
                        UserId = documentAnnotationHighlightedText.UserId,
                        SourceId = documentAnnotationHighlightedText.SourceId,
                        PageNumber = documentAnnotationHighlightedText.PageNumber,
                        HighlightedText = documentAnnotationHighlightedText.HighlightedText,
                        AnnotationId = documentAnnotationHighlightedText.AnnotationId,
                        AddedDate = DateTime.Now
                    });
                }
                ctx.SaveChanges();
                return true;
            }
        }

        /// <summary>
        /// Deletes the specified user identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="sourceId">The source identifier.</param>
        /// <param name="annotationId">The annotation identifier.</param>
        public void Delete(int userId, int sourceId, string annotationId)
        {
            if (userId > 0 && sourceId > 0 && !string.IsNullOrWhiteSpace(annotationId))
            {
                using (var ctx = new LegalIntelligenceEntitiesExtended())
                {
                    var documentAnnotationHighlightedText = ctx.DocumentAnnotationHighlightedTexts.FirstOrDefault(x => x.UserId == userId && x.SourceId == sourceId && x.AnnotationId == annotationId);
                    if (documentAnnotationHighlightedText != null)
                    {
                        ctx.DocumentAnnotationHighlightedTexts.Remove(documentAnnotationHighlightedText);
                        ctx.SaveChanges();
                    }
                }
            }
        }

        /// <summary>
        /// Gets the source count by user identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns result set that contain source count which is mapped with source id.
        /// </returns>
        public DataSet GetMappedSourceCountByUserId(int userId)
        {
            var sqlQuery = new StringBuilder();
            sqlQuery.Append("SELECT T.SourceId, T.Counts FROM ( ");
            sqlQuery.Append("SELECT DISTINCT SourceId, MAX(AddedDate) AS CreationDate, COUNT(SourceId) AS Counts FROM DocumentAnnotationHighlightedText ");
            sqlQuery.Append("WHERE UserId=@UserId  GROUP BY SourceId ) ");
            sqlQuery.Append("AS T ORDER BY T.CreationDate DESC;");
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@UserId", userId);
                return objDb.ExecuteDataSet(sqlQuery.ToString());
            }
        }

        /// <summary>
        /// Gets the document highlighted annotation.
        /// </summary>
        /// <param name="sourceId">The source identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="annotationId">The annotation identifier.</param>
        /// <returns>
        /// Returns Document highlighted annotation
        /// </returns>
        public DocumentAnnotationHighlightedText GetDocumentAnnotationHighlightedText(int sourceId, int userId, string annotationId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.DocumentAnnotationHighlightedTexts.FirstOrDefault(x => x.UserId == userId && x.SourceId == sourceId && x.AnnotationId == annotationId);
            }
        }

        /// <summary>
        /// Gets the document annotation highlighted texts.
        /// </summary>
        /// <param name="sourceId">The source identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="searchText">The search text.</param>
        /// <param name="startRow">The start row.</param>
        /// <param name="endRow">The end row.</param>
        /// <returns>
        /// Returns the document annotation highlighted texts.
        /// </returns>
        public DataSet GetDocumentAnnotationHighlightedTexts(int sourceId, int userId, string searchText, int startRow, int endRow)
        {
            var sqlQuery = new StringBuilder();
            sqlQuery.Append(";WITH HighlightedAnnotation_CTE AS ( ");
            sqlQuery.Append("SELECT DHA.Id, DHA.UserId, DHA.SourceId, DHA.PageNumber, DHA.HighlightedText, DHA.AnnotationId, DHA.AddedDate, DAD.DossierNoteId, DN.Text AS DossierNoteText ");
            sqlQuery.Append(",ROW_NUMBER() OVER (ORDER BY DHA.AddedDate DESC) AS RowNumber,COUNT(DHA.Id) OVER() AS TotalRows FROM DocumentAnnotationHighlightedText AS DHA ");
            sqlQuery.Append("LEFT JOIN DocumentAnnotationDossierNoteMapping AS DAD ON DHA.AnnotationId = DAD.AnnotationId LEFT JOIN  DossierNote AS DN ON DN.ID = DAD.DossierNoteId ");
            sqlQuery.Append("WHERE DHA.UserId = @UserId ");
            if (!string.IsNullOrWhiteSpace(searchText))
            {
                sqlQuery.Append("AND (DHA.HighlightedText LIKE @SearchText OR DN.Text LIKE @SearchText OR DN.Title LIKE @SearchText ) ");
            }
            if (sourceId > 0)
            {
                sqlQuery.Append("AND DHA.SourceId = @SourceId ");
            }
            sqlQuery.Append(") ");
            sqlQuery.Append("SELECT Id, UserId, SourceId, PageNumber, HighlightedText, AnnotationId, AddedDate, DossierNoteId, DossierNoteText, TotalRows FROM HighlightedAnnotation_CTE ");
            sqlQuery.Append("Where RowNumber BETWEEN @Start AND @End ORDER BY RowNumber ;");
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                if (startRow >= 0 && endRow > 0)
                {
                    objDb.AddParameter("@Start", startRow);
                    objDb.AddParameter("@End", endRow);
                }
                if (!string.IsNullOrWhiteSpace(searchText))
                {
                    objDb.AddParameter("@SearchText", string.Format(CultureInfo.InvariantCulture, "%{0}%", searchText.Trim().EscapeSqlLikeWildcardCharacter()));
                }
                if (sourceId > 0)
                {
                    objDb.AddParameter("@SourceId", sourceId);
                }
                objDb.AddParameter("@UserId", userId);
                return objDb.ExecuteDataSet(sqlQuery.ToString());
            }
        }

        /// <summary>
        /// Deletes document annotation based on user identifier(s).
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        public void DeleteByUserId(ICollection<int> userIds)
        {
            const string sqlQuery = "DELETE FROM DocumentAnnotationHighlightedText WHERE userId IN ({0})";
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                var param = objDb.AddParameters("c", (List<int>)userIds);
                objDb.ExecuteNonQuery(string.Format(CultureInfo.InvariantCulture, sqlQuery, param));
            }
        }

        #endregion
    }
}
