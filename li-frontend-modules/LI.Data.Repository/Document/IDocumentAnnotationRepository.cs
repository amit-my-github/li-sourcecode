using LI.Data.Entity;
using LI.Data.Entity.DTO;
using System.Collections.Generic;

namespace LI.Data.Repository.Document
{
    /// <summary>
    /// Interface for the document annotation repository.
    /// </summary>
    public interface IDocumentAnnotationRepository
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
        /// Saves the specified document annotation.
        /// </summary>
        /// <param name="documentAnnotation">The document annotation.</param>
        /// <returns>
        /// Returns Boolean
        /// </returns>
        bool Save(DocumentAnnotation documentAnnotation);

        /// <summary>
        /// Gets the document annotation.
        /// </summary>
        /// <param name="sourceId">The source identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns Document annotation
        /// </returns>
        DocumentAnnotation GetDocumentAnnotation(int sourceId, int userId);

        /// <summary>
        /// Deletes the by user identifier.
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        void DeleteByUserId(ICollection<int> userIds);

        /// <summary>
        /// Saves the document annotation dossier note mapping.
        /// </summary>
        /// <param name="documentAnnotationDossierNoteMapping">The document annotation dossier note mapping.</param>
        /// <returns>
        /// Returns true, if success; otherwise, false.
        /// </returns>
        bool SaveDocumentAnnotationDossierNoteMapping(DocumentAnnotationDossierNoteMapping documentAnnotationDossierNoteMapping);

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
        DocumentAnnotationDossierNoteMappingDto GetDocumentAnnotationDossierNoteDetails(string annotationId, int sourceId, int userId, long? dossierDocId);

        /// <summary>
        /// Deletes the document annotation dossier note mapping.
        /// </summary>
        /// <param name="annotationId">The annotation identifier.</param>
        /// <param name="sourceId">The source identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns true, if success; otherwise, false.
        /// </returns>
        bool DeleteDocumentAnnotationDossierNoteMapping(string annotationId, int sourceId, int userId);

        /// <summary>
        /// Deletes the document annotation dossier note mapping by note ids.
        /// </summary>
        /// <param name="noteIds">The note ids.</param>
        void DeleteDocumentAnnotationDossierNoteMappingByNoteIds(ICollection<long> noteIds);

        /// <summary>
        /// Deletes the document annotation dossier note mapping by user ids.
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        void DeleteDocumentAnnotationDossierNoteMappingByUserIds(ICollection<int> userIds);

        /// <summary>
        /// Gets the dossier document identifier.
        /// </summary>
        /// <param name="annotationId">The annotation identifier.</param>
        /// <param name="sourceId">The source identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns dossier document identifier
        /// </returns>
        long? GetDossierDocId(string annotationId, int sourceId, int userId);

        #endregion
    }
}
