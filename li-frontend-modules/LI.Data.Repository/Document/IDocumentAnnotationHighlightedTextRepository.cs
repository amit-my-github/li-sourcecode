using LI.Data.Entity;
using System.Collections.Generic;
using System.Data;

namespace LI.Data.Repository.Document
{
    /// <summary>
    /// Interface for the document annotation highlighted text repository.
    /// </summary>
    public interface IDocumentAnnotationHighlightedTextRepository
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
        /// Saves the specified document highlighted annotation.
        /// </summary>
        /// <param name="documentAnnotationHighlightedText">The document annotation highlighted text.</param>
        /// <returns>
        /// Returns true if saved; false otherwise.
        /// </returns>
        bool Save(DocumentAnnotationHighlightedText documentAnnotationHighlightedText);

        /// <summary>
        /// Gets the document annotation highlighted text.
        /// </summary>
        /// <param name="sourceId">The source identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="annotationId">The annotation identifier.</param>
        /// <returns>
        /// Returns Document highlighted annotation
        /// </returns>
        DocumentAnnotationHighlightedText GetDocumentAnnotationHighlightedText(int sourceId, int userId, string annotationId);

        /// <summary>
        /// Deletes the by user identifier.
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        void DeleteByUserId(ICollection<int> userIds);

        /// <summary>
        /// Deletes the specified user identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="sourceId">The source identifier.</param>
        /// <param name="annotationId">The annotation identifier.</param>
        void Delete(int userId, int sourceId, string annotationId);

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
        DataSet GetDocumentAnnotationHighlightedTexts(int sourceId, int userId, string searchText, int startRow, int endRow);

        /// <summary>
        /// Gets the source count by user identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns result set that contain source count which is mapped with source id.
        /// </returns>
        DataSet GetMappedSourceCountByUserId(int userId);

        #endregion
    }
}
